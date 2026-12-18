# Roadmap Delivery Backend — Modul Laboratorium

| Field | Value |
|---|---|
| `blueprint_id` | `LAB-BP-001` |
| Roadmap revision | `161` — 2026-12-18: **`BE-LAB-126` ✅ Selesai** — `LabResultCorrectionService` + `LabResultCorrectionController` (enam endpoint `r55` 50.2: `filters/metadata`, daftar, rincian, `by-order`, ajukan, tarik); urutan 38.5 *Ajukan* langkah 1–11 dengan disiplin dari sasaran, index unik → `409` `VAL-207`; daftar tanpa kolom sensitif (38.11); `allowedActions`; ruas `correction` pada GET hasil PK/MB/PA; harness 29/29, mutasi disiplin-dari-body + daftar memuat snapshot → 4 gagal, uji ulang 29/29; regresi S117/S118/S119/S120/S4e/S124/S125 lulus; tanpa migration. Delta: `resultVersion` pada ringkasan, `disciplineName` pada daftar, pesan `VAL-211` dari resolver. *Selesai* 126 → **127**; `BE-LAB-127`, `130`, `133` kini *Siap dikerjakan*. Sebelumnya `160` — 2026-12-17: **`BE-LAB-125` ✅ Selesai** — `LabResultContentCodec` (potret, JSON skema 1, `AreEqual` tak peka urutan, `ValidateAsync` `VAL-209`, `ApplyAsync` tanpa menyentuh fakta isian/validasi/rilis/batas nilai/status/tagih); aturan isi PK/MB/PA dipisah dari jalur simpan menjadi satu salinan, penjaga keadaan tetap di simpan biasa (`INV-101`); harness 24/24, mutasi `ReleasedAt` + `AreEqual` peka urutan → 5 gagal, uji ulang 24/24; regresi S117/S118/S119/S120/S4e lulus. Delta: `resultQualifier` PK wajib kosong, kualifikasi MB bukan isi koreksi (`LAB-DEC-171`), `VAL-120` tidak ditegakkan codec. `159` — 2026-12-17: **`BE-LAB-124` ✅ Selesai** — `LabResultCorrectionSettingService` + `LabResultCorrectionSettingController` (tiga endpoint `r55` 50.5, `VAL-219`, kunci advisori per disiplin, `openCorrectionCount`); harness 30/30, dua mutasi (service + CHECK) → 7 gagal, uji ulang 30/30; Swagger lulus, tiga rute `401`; startup devYoga (diizinkan pemilik modul) — seeder memberi `LabResultCorrectionSetting : Read/Update` kepada Kepala Instalasi Laboratorium, nol baris aktivasi; tanpa migration. *Selesai* 124 → **125**. Sebelumnya `158` — 2026-12-17: **`BE-LAB-123` ✅ Selesai** — `LabFourEyesExceptionPolicy` (kelas statis) diangkat dari `LabResultValidationService` tanpa perubahan perilaku; karakterisasi 44 baris identik sebelum/sesudah, harness 60/60, regresi `S4e` 19/19 + `S118`/`S119`/`S120` 24/32/18, kontrol negatif (alasan nonaktif diterima) 7 gagal; tanpa migration. *Selesai* 123 → **124**. Sebelumnya `157` — 2026-12-17: **`BE-LAB-122` ✅ Selesai** — skema `S6-1` (4 tabel, 4 kolom, index kejadian kritis per (sumber, versi)), enum, 4 `DbSet`, `LabResultCorrectionPermissionSeeder`; migration `20261217023600_AddLabResultCorrection` dibuat dan diterapkan ke devYoga atas izin pemilik modul (uji kering `ROLLBACK` lebih dulu; riwayat 469 → 470; 9 migration modul lain yang tertunda tidak ikut); harness 14/14, dua kontrol negatif tertangkap, uji ulang sesudah pemulihan 14/14. *Selesai* 122 → **123**; `BE-LAB-123`, `124`, `125` kini *Siap dikerjakan*. Sebelumnya `156` — 2026-12-16: **gelombang `MVP-21` (`S6-1` koreksi ganti nilai sesudah rilis) direncanakan** — `BE-LAB-122`..`BE-LAB-133` (bagian 6ba), 139 nomor task; kontrak `r55`/`r26`/`r16`/rev 23/`r10` `approved` 2026-12-16 (manifest rev 161); BE `ba0e9b75` (selisih dari `120cceed` diperiksa: Lab hanya pekerjaan `S5` yang di-commit; migration CRM `20261216031855` baru); migration `AddLabResultCorrection` belum diizinkan. `155` — 2026-12-16: **batas verifikasi `S5` ditutup** — `BE-LAB-113`, `115`, `116`, `117`, `118`, `119` naik ke ✅ *Selesai*: Swagger grup Health Services (38 operasi S5 tanpa `summary`, 21 pemeriksaan ruas DTO sesuai kontrak `r53`), rute tanpa login 38/38 `401`, baca-saja skema devYoga (migration S5 tercatat, 13 index unik valid, 3 CHECK), uji kering bentrok `ROLLBACK` di PostgreSQL devYoga 18/18 atas izin pemilik modul (dua pengusul serentak, dua perilis serentak, dua pelapor serentak, `NULLS NOT DISTINCT`, CHECK). Perbaikan kode atas instruksi pemilik modul: `LabSafetyProposalRules.IsUniqueViolation` mengenali bentrok lewat `SqlState 23505`, bukan teks pesan yang ikut `lc_messages`; salinan di `LabCriticalSlaService` dihapus; harness S115 37/37 + kontrol negatif, regresi S116 26/26, S114 17/17. *Selesai* 116 → **122**, *Selesai — batas verifikasi* 6 → **0**. Sebelumnya `154` — 2026-12-15: `BE-LAB-120` naik ke *Selesai* sesudah UAT devYoga dengan pekerja hidup (LAB-RSMMC-000038/000039: tingkat 1 dan 2 tercatat dan terkirim, berhenti saat tuntas, batas Kalium terjadwal diterapkan). Sebelumnya `153` — 2026-12-15: `BE-LAB-116`/`117`/`118` mendapat bukti HTTP MB dan PA dari UAT layar `FE-LAB-68` (LAB-RSMMC-000035 MB, LAB-RSMMC-000036 PA); status tetap (Swagger belum). Sebelumnya `152` — 2026-12-15: `BE-LAB-119` mendapat bukti HTTP WhatsApp (`whatsapp-preparation` `200`, `whatsapp-attempts` `201`, `VAL-203` di layar) dan `BE-LAB-118`/`119` keadaan `Overdue` dihitung saat kueri, dari UAT layar pesanan LAB-RSMMC-000034; status tetap (Swagger belum). Sebelumnya `151` — 2026-12-15: **bukti HTTP devYoga untuk `BE-LAB-117`..`BE-LAB-119`** dari UAT layar S5 2026-12-15 (`FE-LAB-68`..`71`, pesanan LAB-RSMMC-000002, backend lokal `Runtime__Role=Web`). Status tidak berubah: Swagger belum, dan pekerja pengirim/eskalasi `BE-LAB-120` tidak dijalankan. Sebelumnya `150` — 2026-12-14: **`BE-LAB-121` naik ✅ `SELESAI`** — HTTP devYoga lewat UAT layar `FE-LAB-73` dengan akun asli: `recipient-options` `200` untuk `kind=Position`/`User` dan pencarian (`search=kepala instalasi` → 2 butir, `search=bima` → 1 butir). **`BE-LAB-115`** mendapat bukti HTTP dua akun (ajukan `201` → setujui `200` → rekap; tarik `200`), batas tersisa Swagger, rute `401`, dan index unik serentak. Izin DPJP Lab +`LabCriticalSla` Read/Update (23 → 25). *Selesai* 114 → **115**, *Selesai — batas verifikasi* 8 → **7**. Sebelumnya `149` — 2026-12-14: **`BE-LAB-121` ditambahkan dan dikerjakan** (6az.8a) — `GET …/lab-critical-sla-versions/recipient-options` milik Laboratorium (`LAB-DEC-339`, kontrak `r54` bagian 49 `approved` 2026-12-14 — *"Endpoint pilihan Lab (Recommended)"*), karena `FE-LAB-73` tidak punya pilihan penerima berizin yang dapat dipakai pengusul; build + harness 12/12 + empat kontrol negatif; tanpa migration, tanpa izin baru. Nomor task 126 → **127**, *Selesai — batas verifikasi* 7 → **8**. Sebelumnya `148` — 2026-12-14: **`BE-LAB-114` naik ✅ `SELESAI`** — uji HTTP dua akun yang tersisa dijalankan lewat layar `FE-LAB-72` di devYoga: dr. Nabila (DPJP Lab) mengajukan pengesahan Kalium berlaku mulai 15 Des 2026 07.00 (`POST …/critical-change-requests` `200`; tanggal lampau ditolak layar), dr. Bima (Kepala Instalasi) menyetujui (`POST …/approve` `200`), rincian `Scheduled`; baris DB `EffectiveFrom` 2026-12-15 00.00 UTC, pengaju ≠ penyetuju, kolom tetap. Izin `LabCriticalBound`/`LabValueBound` ditambahkan ke kedua jabatan lewat *Role Access*. *Selesai* 113 → **114**, *Selesai — batas verifikasi* 8 → **7**. Sebelumnya `147` — 2026-12-14: **`BE-LAB-120` dikerjakan** — `LabCriticalNotificationDispatcher` (kirim berkelompok lewat `IHrdNotificationService`, kirim ulang 1/2/4/8 lalu *GaveUp*, eskalasi berurutan berhenti saat tuntas, terapkan batas kritis terjadwal) + `LabCriticalEventWorker` (1 menit, `runBackgroundJobs`); harness 18/18, tiga kontrol negatif tertangkap (termasuk *eskalasi tanpa cek tuntas*), regresi `BE-LAB-114`..`119`; tanpa migration. Batas verifikasi 7 → **8**; siap dikerjakan 1 → **0** — seluruh task backend `MVP-20` selesai pada kode. `146` — 2026-12-10: **`BE-LAB-113` dikerjakan** — 11 tabel, 18 kolom, 7 enum, seeder izin, migration `AddLabCriticalEventReporting` **dibuat, belum diterapkan** (izin penerapan ke devYoga belum diberikan); harness S5 7/7. `145` — 2026-12-10: **gelombang `MVP-20` (`S5` nilai kritis) direncanakan** — `BE-LAB-113`..`BE-LAB-120` (6az), kontrak `r53` `approved` 2026-12-10, migration belum diizinkan; angka pokok 118 → 126. `144` — 2026-12-10: **UAT `T-S4E-06` dan `T-S4E-08` pada order PA baru `LAB-RSMMC-000033`** (6ay.6) — `BE-LAB-108`, `110`, `112` naik ✅ `SELESAI`; batas verifikasi 3 → **0**; angka pokok tetap 118; aktivasi penyerahan PA uji dikembalikan nonaktif. Sebelumnya `143` — 2026-12-10: **UAT langkah rilis `MVP-19e` no. 6 di devYoga** (6ay.6) — UAT `T-S4E-01`..`05`, `07`, `09` di devYoga 2026-12-10 pada `LAB-RSMMC-000009` dengan akun asli dr. Citra Maharani, Sp.PA (penulis + pemvalidasi), dr. Rina Kusuma, Sp.PA (perilis), dan Gilang (analis); `BE-LAB-109` dan `BE-LAB-111` naik ✅ `SELESAI`; batas verifikasi 5 → **3** (`108`, `110`, `112`); angka pokok tetap 118. Sebelumnya `142` — 2026-12-10: **gelombang `MVP-19` (6ay, `S4e` validasi dan rilis Patologi Anatomi) selesai pada kode** — `BE-LAB-108`..`112` ✅ `SELESAI — BATAS VERIFIKASI` (harness S4e 19/19; kontrol negatif: empat mata, stempel, cito laporan, `Kinds` rekam medis, penjaga PA eksplisit); migration `AddLabPathologyReportSignOff` diterapkan ke devYoga (riwayat 466). Angka pokok 113 → **118**; batas verifikasi 0 → 5. Sisa: HTTP/UAT dua akun Sp.PA (`MVP-19e`). Sebelumnya `141` — 2026-12-08: **kolom *Menunggu* langkah rilis 6ak.10 (`MVP-9d`) dan 6al.5 (`MVP-10c`) disegarkan** sesudah closure pass putaran 39 (decision log rev 152, `LAB-DEC-310`..`317`, `BR-159`): langkah kode menunggu `LAB-REQ-027`; nama pemegang kedua dan konfirmasi klinis menunggu `LAB-REQ-028`; `LAB-OPEN-044`/`UNK-P14-03` diganti aturan perilis sementara `LAB-DEC-314`; `DEC-LAB-017`/`LAB-OPEN-045` dijawab `LAB-DEC-316`/`315` bersyarat konfirmasi; pernyataan go-live `LAB-DEC-317`. Baris ringkasan di bawah kedua judul diperbarui, dan catatan *Diperbarui 2026-12-08* ditambahkan. Status kedua langkah tetap `BLOCKED` untuk go-live; nol perubahan task atau angka pokok (113). `140` — 2026-12-08: status `FE-EXT-01`/`02` dicatat — 0.4 butir baru (bukan task backend, tidak dihitung di 0.1, nol perubahan backend bila disetujui; `BLOCKED` menunggu `LAB-REQ-026`), 6ax baris Task diberi status per 2026-12-08. **Susulan keempat 2026-12-08, tanpa kenaikan revision:** satu baris ringkasan status ditambahkan di bawah judul 6ak.10 (`MVP-9d`) dan 6al.5 (`MVP-10c`) — `BLOCKED` untuk go-live, uji dev lulus 2026-10-06, penahan tersisa `LAB-COORD-016`, validator kedua, `LAB-OPEN-044`/`045`, `DEC-LAB-017`; nol perubahan status task, langkah rilis, atau angka pokok (113). **Susulan ketiga 2026-12-08, tanpa kenaikan revision:** butir `MVP-18` di 0.4 mencatat pemeriksaan ulang laporan kesiapan `S21-1` — verdict tetap `NOT_READY`, `B1`..`B4` belum tertutup (`B3` pemegang `Patient : Create` dan `B4` bukti `403` akun nyata, keduanya sisi backend, tidak berubah), nol bukti basi; nol perubahan status task atau angka pokok (113). **Susulan kedua 2026-12-08, tanpa kenaikan revision:** baris Keputusan 6ax merujuk decision log rev 150–151 (pembukuan tanpa keputusan baru; rev 151 mencatat "nol task backend" sebagai Fact) — nol perubahan status task atau angka pokok; revision tidak dinaikkan agar baris Daftar artefak manifest (rev 140) tidak basi. **Susulan 2026-12-08, tanpa kenaikan revision:** kolom *Manifest* di kepala dokumen ini menjadi rujukan tanpa nomor ("Lihat `revision` di `blueprint-manifest.md`"); nilai lama `31` dan nomor terakhir `141` tetap di sel itu. Revision tidak dinaikkan agar baris Daftar artefak manifest (rev 140) tidak basi; pencatatannya ada di manifest rev 142. `139` — 2026-12-08: **bagian 0 disegarkan** per 2026-12-08 — angka pokok tetap 113 (`MVP-18` nol task backend, 6ax); catatan *Siap dikerjakan* menyebut `MVP-18`; 0.4: butir batas verifikasi `BE-LAB-67`/`91`/`92`/`93` dicoret (ditutup 2026-10-21), daftar langkah rilis dilengkapi `MVP-15e`..`MVP-18c`, butir `MVP-18` (`LAB-REQ-026`, laporan kesiapan `S21-1`) ditambahkan. `138` — 2026-12-08: **bagian 6ax — gelombang `MVP-18` (`S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan): nol task backend**; pekerjaan di `frontend-roadmap.md`. `137` — 2026-12-03: **`BE-LAB-105` dan `BE-LAB-107` naik ✅ `SELESAI`** — `105`: tampilan diterima pemilik modul apa adanya 2026-12-03 — ke-13 butir pilihan tampilan laporan bagian 6 tetap seperti sekarang; `107`: jalur sensitif dijalankan di devYoga dengan akun asli dr. Bima dan Gilang (6aw.6 *Susulan*), lalu dipulihkan. Nol perubahan kode. Sebelumnya `136` — 2026-12-02: **langkah rilis `MVP-17e` tuntas** (6aw.6) — migration `AddLabPatientResultDelivery` diterapkan ke devYoga (riwayat 446), seeder `Print`/`Send` terbukti, Role Access Kepala Instalasi 46 → 48, UAT 34.4 lulus dengan akun asli dr. Bima dan Gilang, PK dinonaktifkan kembali; `BE-LAB-104`, `106`, `41` naik ✅ `SELESAI`; `BE-LAB-105` (tampilan vs `LAB-EVD-005`) dan `BE-LAB-107` (jalur sensitif tanpa data nyata) tetap batas verifikasi. Sebelumnya `135` — 2026-12-01: `BE-LAB-107` ✅ `SELESAI — BATAS VERIFIKASI` (harness 40/40; kontrol negatif 2/2 — perilis pemeriksaan non-sensitif menyetujui, `VAL-177` dilepas); **backend `MVP-17` selesai pada kode**; nol task backend siap dikerjakan. Sebelumnya `134` — 2026-12-01: `BE-LAB-41` ✅ `SELESAI — BATAS VERIFIKASI` (harness 78/78; kontrol negatif 3/3 — id ganda sesudah gerbang, salinan tanpa sandi, normalisasi `62…`; HTTP devYoga menunggu migration `BE-LAB-104`); penahan lama sudah dibuka putaran 34–36, grill-me ulang tidak diperlukan; `BE-LAB-107` siap dikerjakan. Sebelumnya `133` — 2026-12-01: `BE-LAB-106` ✅ `SELESAI — BATAS VERIFIKASI` (harness 68/68; kontrol negatif 2/2 — mutan yang melewatkan aktivasi dan mutan berkas yang melewati gerbang tertangkap; HTTP devYoga menunggu migration `BE-LAB-104`); `BE-LAB-41` siap dikerjakan. Sebelumnya `132` — 2026-11-30: `BE-LAB-105` ✅ `SELESAI — BATAS VERIFIKASI` (harness 61/61; contoh PDF *Preview* PK dan Mikrobiologi terlampir; kecocokan tampilan dengan `LAB-EVD-005` menunggu pemeriksaan pemilik modul); `BE-LAB-106` siap dikerjakan. Sebelumnya `131` — 2026-11-27: `BE-LAB-104` ✅ `SELESAI — BATAS VERIFIKASI` (harness 54/54; migration di working tree, belum diterapkan). Sebelumnya `130` — 2026-11-27: **gelombang `MVP-17` (6aw)** — `EPIC-LAB-22` penyerahan hasil kepada pasien: `BE-LAB-104`..`107` baru dan **`BE-LAB-41` dibuka** (penahan `LAB-COORD-011`/`DEC-LAB-011` diselesaikan putaran 34–36); kontrak `r51`/rev 19/`r23`/`r13` `approved` 2026-11-27. Sebelumnya `129` — 2026-11-26: `BE-LAB-103` ✅ `SELESAI` (harness 126/126, karakterisasi 23/23, kontrol negatif 5/5); backend `MVP-16` selesai pada kode, bagian 0 dan 6av.3. Sebelumnya `128` — 2026-11-26: `BE-LAB-102` ✅ `SELESAI` (harness 144/144, kontrol negatif 4/4); `BE-LAB-103` naik `SIAP DIKERJAKAN`, bagian 0 dan 6av.2–6av.3. Sebelumnya `127` — 2026-11-25: gelombang `MVP-16` — `EPIC-LAB-21` penjadwalan ulang pemeriksaan (`S20-1`), `BE-LAB-101`..`103` dan langkah rilis `MVP-16e` (bagian 6av); kontrak `r50` `approved`. Sebelumnya `126` — **nol task batas verifikasi**: `BE-LAB-67`, `91`, `92`, `93` naik ✅ — `403`/jalur `200` diamati di runtime dengan akun asli (Bayu, dr. Bima, Gilang); baris status `BE-LAB-66` yang tertinggal dirapikan, 2026-10-21. `125` — langkah rilis `MVP-15e` tuntas: data uji dibuat, verifikasi peramban dengan akun asli dr. Bima dan Gilang, izin jabatan manajemen ditunda atas keputusan pemilik modul; `LAB-DEC-250` (label status berkas = layar) diterapkan di `LabFilterMetadataFactory`, 2026-10-21. `124` — `BE-LAB-98`..`100` selesai penuh: migration index diterapkan, `403` terbukti dengan akun dr. Bima, 2026-10-20. `123` — `BE-LAB-100` selesai (batas verifikasi); `MVP-15` backend selesai pada kode, 2026-10-20. `122` — `BE-LAB-99` selesai (batas verifikasi) 2026-10-20. `121` — `BE-LAB-98` selesai (batas verifikasi) 2026-10-20. `120` — `BE-LAB-97` selesai 2026-10-20. `119` — `BE-LAB-96` selesai 2026-10-20. `118` — gelombang `MVP-15` (`EPIC-LAB-20`, Laporan Pembatalan dan Statistik Pesanan) ditambahkan di bagian 6au: `BE-LAB-96`..`BE-LAB-100`, kontrak `r49`/PERM 17/VAL `r21`/STATE `r11` `approved` 2026-10-20. Sebelumnya `117` — verifikasi HTTP `r47`/`r48` dengan akun asli dr. Bima dan Gilang dicatat di bagian 0.3, 2026-10-14. Sebelumnya `116` — kontrak `r48` `approved` susulan lewat `LAB-REQ-025` (`api-contract.md` bagian 43); baris `r48` di bagian 0.3 naik menjadi **Selesai**, 2026-10-14. Sebelumnya `115` — bagian **0** *Ringkasan Task Backend dan Status* ditambahkan per 2026-10-14: 101 nomor task — 91 selesai, 4 selesai dengan batas verifikasi, 1 selesai dengan temuan, 1 tertahan, 2 dilebur, 2 dibatalkan — beserta pekerjaan tanpa nomor task (`r42`, `r43`, `r47`, `r48`). Sebelumnya `114` — `BE-LAB-94` naik ✅ `SELESAI` sesudah cek layar `MVP-14c` langkah 5 di devYoga, 2026-10-09. Sebelumnya `113` — `BE-LAB-95` ✅ `SELESAI` (harness 24/24); `MVP-14a` beserta susulannya selesai pada kode, 2026-10-09, bagian 6at. Sebelumnya `112` — `BE-LAB-95` ⏳ `SIAP DIKERJAKAN` (rencana ulang sesudah wadah dibatalkan, `r46` `approved`), 2026-10-09, bagian 6at.4. Sebelumnya `111` — `BE-LAB-94` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `MVP-14a` selesai pada kode, 2026-10-09, bagian 6at. Sebelumnya `110` — gelombang `MVP-14` (CITO dari pemesanan sampai ke pemeriksaan, putaran 28): `BE-LAB-94` ⏳ `SIAP DIKERJAKAN`, langkah rilis `MVP-14c`, 2026-10-09, bagian 6at. Sebelumnya `109` — `BE-LAB-93` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `MVP-13a` selesai pada kode, 2026-10-08, bagian 6as. Sebelumnya `108` — `BE-LAB-92` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-93` siap dikerjakan, 2026-10-08, bagian 6as. Sebelumnya `107` — gelombang `MVP-13` (`EPIC-LAB-19` Beranda Lab, BR-140): `BE-LAB-92` ⏳, `BE-LAB-93` ⏳, langkah rilis `MVP-13c`, 2026-10-08, bagian 6as. Sebelumnya `106` — `BE-LAB-91` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`, 2026-10-07, bagian 6ar.4. Sebelumnya `105` — `MVP-12` diperluas: `BE-LAB-91` ⏳ (daftar dokter pemeriksa, jejak konfirmasi rincian, `r41`); langkah rilis 6ar.2 menjadi serempak, 2026-10-07, bagian 6ar.4. Sebelumnya `104` — `BE-LAB-90` naik ✅; langkah rilis `MVP-12c` langkah 2 terlaksana di dev; dua temuan (T1 respons detail, T2 pemilih dokter), 2026-10-07, bagian 6ar.1–6ar.2. Sebelumnya `103` — `BE-LAB-90` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`, 2026-10-07, bagian 6ar.1. Sebelumnya `102` — gelombang `MVP-12` (`EPIC-LAB-18`, urutan Konfirmasi v1) ditambahkan 2026-10-07, bagian 6ar: `BE-LAB-90` ⏳ melebur `BE-LAB-89` ❌; langkah rilis `MVP-12c`. Sebelumnya `101` — `BE-LAB-89` ditambahkan ⏳ (penolakan `start-process` ke `409`, tidak memblokir), 2026-10-07, bagian 6aq. Sebelumnya `100` — `BE-LAB-73`, `74`, `75` naik ✅ dengan bukti HTTP asli di devYoga, 2026-10-06. Sebelumnya `99` — `BE-LAB-78` naik ✅ (HTTP asli + baris `S4` Mikrobiologi pada harness), 2026-10-06. Sebelumnya `98` — Mikrobiologi lulus uji nyata di dev (6al.5), 2026-10-06. Sebelumnya `97` — temuan uji: langkah rilis 4 `MVP-9d`/`MVP-10c` wajib memuat `LabOrder : Read` dan `LabExamination : Read`; PK lulus uji nyata di dev, 2026-10-06. Sebelumnya `96` — setup uji langkah rilis `MVP-9d`/`MVP-10c` di devYoga (langkah 1–4 disetujui pemilik modul); temuan katalog HR untuk `LAB-COORD-016`, 2026-10-06. Sebelumnya `95` — `BE-LAB-88` ✅ `SELESAI` (Spesifik Specimen pada respons specimen, `r39`), 2026-10-06, bagian 6ap. Sebelumnya `94` — `BE-LAB-88` ditambahkan ✅ `SIAP DIKERJAKAN` (Spesifik Specimen pada respons specimen, `r39`, `LAB-DEC-167`), 2026-10-06, bagian 6ap. Sebelumnya `93` — `BE-LAB-87` ✅ `SELESAI` (identitas pasien pada rincian order, `r38`), 2026-10-01, bagian 6ao. Sebelumnya `92` — langkah rilis `MVP-8a` 6aj.5 langkah 1 dan 3 terlaksana di dev, 2026-10-01. Sebelumnya `91` — `AC-221` `BE-LAB-67` terbukti dengan akun analis asli; 22 migration tertunda modul lain diterapkan ke `QuilvianNewDevYoga`, 2026-10-01, bagian 6aj.1. Sebelumnya `90` — langkah rilis `MVP-11c` langkah 1 dan 3 terlaksana di dev, 2026-09-30, bagian 6an.7. Sebelumnya `89` — `BE-LAB-80` ✅ `SELESAI`; **`MVP-10a` selesai pada kode**, 2026-09-30, bagian 6al.3. Sebelumnya `88` — `BE-LAB-79` ✅ `SELESAI`, 2026-09-30, bagian 6al.2. Sebelumnya `87` — `BE-LAB-78` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-79` dan `BE-LAB-80` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6al.1-6al.3. Sebelumnya `86` — `BE-LAB-86` ✅ `SELESAI`; **`MVP-11a` selesai pada kode**, 2026-09-30, bagian 6an.5. Sebelumnya `85` — `BE-LAB-85` ✅ `SELESAI`; `BE-LAB-86` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6an.4-6an.5. Sebelumnya `84` — `BE-LAB-84` ✅ `SELESAI`, migration `AddLabSpecimenDecidedAtIndex` diterapkan ke database dev; `BE-LAB-85` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6an.3-6an.4. Sebelumnya `83` — `BE-LAB-83` ✅ `SELESAI`; `BE-LAB-84` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6an.2-6an.3. Sebelumnya `82` — `BE-LAB-82` ✅ `SELESAI`; `BE-LAB-83` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6an.1-6an.2. Sebelumnya `81` — `BE-LAB-81` ✅ `SELESAI`; gelombang `MVP-9e` selesai pada kode, 2026-09-30, bagian 6am.1-6am.2. Sebelumnya `80` — `BE-LAB-77` ✅ `SELESAI`; `BE-LAB-78` dan `BE-LAB-82` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30, bagian 6ak.8, 6al.1, dan 6an.1. Sebelumnya `79` — `BE-LAB-76` ✅ `SELESAI`; `BE-LAB-77` dan `BE-LAB-81` naik menjadi `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.7-6ak.8 dan 6am.1. Sebelumnya `78` — `BE-LAB-75` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-76` naik menjadi `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.6-6ak.7. Sebelumnya `77` — `BE-LAB-74` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-75` naik menjadi `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.5-6ak.6. Sebelumnya `76` — `BE-LAB-73` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-74` naik menjadi `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.4-6ak.5. Sebelumnya `75` — `BE-LAB-72` ✅ `SELESAI`; `BE-LAB-73` naik menjadi `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.3-6ak.4. Sebelumnya `74` — verifikasi runtime susulan 2026-09-29 sore: migration Hemodialisa dan `BE-LAB-70` diterapkan ke database dev atas instruksi pemilik modul; `BE-LAB-68`..`71` ✅ `SELESAI`; `BE-LAB-67` tetap ⚠ dengan batas tinggal `AC-221`/`AC-222`; kedua daftar alasan terisi, bagian 6aj.1-6aj.3 dan 6ak.1-6ak.2. Sebelumnya `73` — `BE-LAB-71` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `BE-LAB-73` kini hanya menunggu `BE-LAB-72`, 2026-09-29, bagian 6ak.2 dan 6ak.4. Sebelumnya `72` — `BE-LAB-70` ⚠ `SELESAI SEBAGIAN` (migration belum diterapkan); `LaboratoryResult = 15`; `BE-LAB-71` dan `BE-LAB-72` `SIAP DIKERJAKAN`, 2026-09-29, bagian 6ak.1-6ak.3. Sebelumnya `71` — `BE-LAB-69` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; backend `MVP-8` berdiri pada kode; `BE-LAB-70` `SIAP DIKERJAKAN`, 2026-09-29, bagian 6aj.3 dan 6ak.1. Sebelumnya `70` — `BE-LAB-68` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` dan `BE-LAB-69` `SIAP DIKERJAKAN`, 2026-09-29, bagian 6aj.2-6aj.3. Sebelumnya `69` — `BE-LAB-67` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` dan `BE-LAB-68` `SIAP DIKERJAKAN`, 2026-09-29, bagian 6aj.1-6aj.2. Sebelumnya `68` — gelombang `MVP-11` (`EPIC-LAB-17`, tiga laporan operasional) ditambahkan 2026-09-28, bagian 6an: `BE-LAB-82`..`BE-LAB-86` dan langkah rilis `MVP-11c`. Sebelumnya `67` — `r36`/`r14`/`r7` disetujui; `BE-LAB-81` direncanakan sebagai gelombang `MVP-9e`, 2026-09-25, bagian 6am.0. Sebelumnya `66` — keputusan `LAB-DEC-154`..`156` diturunkan 2026-09-25 malam, bagian 6am; `BE-LAB-81` `BLOCKED`. Sebelumnya `65` — gelombang `MVP-10` ditambahkan 2026-09-25, bagian 6al. Sebelumnya `64` — gelombang `MVP-9` ditambahkan 2026-09-25, bagian 6ak; `BE-LAB-68` diperluas. Sebelumnya `63` — gelombang `MVP-8` ditambahkan 2026-09-24, bagian 6aj. *Baris ini sempat tertinggal di `57` sementara riwayat sudah sampai `62`; dirapikan 2026-09-24* |
| Status | `DRAFT` |
| Ringkasan status task | **Bagian 0** — per 2026-12-18 |
| Bentuk blueprint | `SINGLE` |
| Ditulis oleh | `plan-module-delivery` |
| Tanggal | 2026-09-02; **gelombang `MVP-5a` ditambahkan 2026-09-14** |
| Manifest | Lihat `revision` di [`blueprint-manifest.md`](../blueprint-manifest.md) — sengaja tanpa nomor sejak 2026-12-08 agar tidak tertinggal setiap kali manifest naik revisi. Nomor terakhir yang tercatat di sini: `141` (2026-12-08); sebelumnya `31` |
| Backend SHA | `e2152709` (revision 32). Revision 15-31 ditulis pada `466a7127` lalu `9067fa73`; kedelapan berkas yang menjadi dasar amandemen putaran 4 diverifikasi tidak berubah di antara ketiganya. Revision 1-14 ditulis pada `c87d9c0` |
| Frontend SHA | `9cd4cd03f` (revision 1-14 ditulis pada `688daff90`) |
| Contract version | `LAB-API-v1` **r12**, `LAB-STATE-v1` **r3**, `LAB-VAL-v1` **r6**, `LAB-INT-v1` r3, `LAB-PERM-v1` **rev 5** — seluruhnya `approved`. r3 dan sebelumnya dikunci 2026-09-02; amandemen `MVP-5a` disetujui pemilik modul 2026-09-14; amandemen `MVP-5b` — `r10`, `VAL-v1` `r5`, `PERM-v1` rev 5 — disetujui 2026-09-15; ruas `clinicalNote` **dicabut** lewat `r11`, disetujui pemilik modul 2026-09-15 | **Amandemen `MVP-5c` — `r12`, `STATE r3`, `VAL r6` — disetujui pemilik modul 2026-09-15.**
| Masukan | Decisions rev `32`; capability map rev `3`; `LAB-RCG-001` rev 5; `LAB-DA-001` rev 4 |
| Input hash | `sha256:6504b18a327b9966526bd1df8f3cb878d7f6d6519dacc1f7df16b1066729ae82` (decisions), dihitung 2026-09-02 |
| Slice tambahan | `EPIC-LAB-12` lewat gelombang `MVP-5c`, ditambahkan 2026-09-15 |
| Slice in scope | `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15` |

> **Dokumen ini bukan izin menulis kode.** Ia daftar pekerjaan beserta syaratnya. Satu task baru
> boleh dikerjakan setelah disetujui satu per satu, lewat
> `quilvian-engineering-skills:build-module-backend`.

---

## 0. Ringkasan Task Backend dan Status — per 2026-12-08

> **Mulai baca status dari sini.** Bagian ini menggantikan papan **6ag** (per 2026-09-23, sampai
> `BE-LAB-66`) dan tabel **7** (per 2026-09-17) sebagai tempat membaca status. Kedua bagian lama
> tetap ada sebagai riwayat. Status diambil dari laporan di [`task/report/backend/`](../task/report/backend/)
> lalu dicocokkan dengan baris **Status** pada blok task di dokumen ini. Rinciannya tetap ada pada
> blok task dan laporannya.

**Arti status:**

| Status | Arti |
|---|---|
| **Selesai** | Kode selesai dan seluruh DoD terbukti |
| **Selesai — batas verifikasi** | Kode, uji, dan build selesai. Satu butir pembuktian masih menunggu akun, data, atau izin. Kodenya tidak perlu disentuh lagi |
| **Selesai — dengan temuan** | Pekerjaan selesai. Sebagian AC terbantah, dan itu dicatat sebagai temuan |
| **Tertahan** | Belum dikerjakan. Penahannya keputusan atau pengadaan di luar tim rekayasa |
| **Dilebur** | Cakupannya masuk ke task lain. Nomornya tidak dipakai ulang |
| **Dibatalkan** | Dicabut keputusan. Tidak ada kode yang ditulis |

### 0.1 Angka pokok

| Golongan | Jumlah | Task |
|---|---:|---|
| Nomor task backend | **139** | `BE-LAB-01`..`BE-LAB-133` (133) dan `BE-EXT-01`, `02`, `03`, `04`, `04b`, `05` (6) |
| **Selesai** | **127** | Seluruh nomor lain |
| Selesai — batas verifikasi | **0** | **Nol sejak 2026-12-16**: `BE-LAB-113`, `115`, `116`, `117`, `118`, `119` naik ke *Selesai* sesudah Swagger (38 operasi S5 tanpa `summary` + 21 pemeriksaan ruas DTO), rute `401` (38/38, kontrol rute palsu `404`), baca-saja skema devYoga (13 index unik valid, 3 CHECK), dan uji kering bentrok `ROLLBACK` di PostgreSQL devYoga (18/18, izin pemilik modul); pengenal bentrok `LabSafetyProposalRules.IsUniqueViolation` diperbaiki ke `SqlState 23505` (S115 37/37 + kontrol negatif, regresi S116 26/26, S114 17/17). Sebelumnya **6**: `BE-LAB-120` naik ke *Selesai* 2026-12-15 (UAT devYoga dengan pekerja hidup, laporan 5.1). `BE-LAB-121` naik ke *Selesai* 2026-12-14 (HTTP devYoga lewat UAT layar `FE-LAB-73`). `BE-LAB-113` — kode dan migration selesai, harness 7/7; migration **diterapkan** ke devYoga 2026-12-11 sesudah uji kering `ROLLBACK` (riwayat 467). `BE-LAB-114` naik ke *Selesai* 2026-12-14 (uji HTTP dua akun lewat layar `FE-LAB-72` di devYoga). `BE-LAB-115` (2026-12-11) — build + harness 34/34 + enam kontrol negatif; startup backend dan HTTP dua akun di devYoga lulus 2026-12-14 lewat UAT `FE-LAB-73` (ajukan, setujui terjadwal, tarik); Swagger, rute `401`, dan index unik serentak belum. `BE-LAB-116` (2026-12-11) — build + harness 26/26 + enam kontrol negatif; regresi 114/115; startup backend dan HTTP devYoga belum dijalankan. `BE-LAB-117` (2026-12-11) — build + harness 29/29 + delapan kontrol negatif (termasuk penilai yang mengabaikan `ApprovedByUserId`); regresi 114/115/116; HTTP devYoga 2026-12-15 lewat UAT layar S5 (akun analis + Kepala Instalasi, LAB-RSMMC-000002): Kalium 7,2 terhadap batas kritis yang disetujui dan berlaku 15 Des → `isCritical: true`, Antrean Validasi kritis lebih dulu; MB dan kondisi PA belum lewat HTTP; Swagger belum. `BE-LAB-118` (2026-12-11) — build + harness 24/24 + enam kontrol negatif (termasuk penjaga order dan pembuka di luar transaksi); regresi 114..117; HTTP devYoga 2026-12-15 lewat UAT layar S5: rilis membuka kejadian ber-SLA (dua tingkat) dengan pemberitahuan aplikasi ke dokter pemesan; `PUT …/complete` `409` `CriticalEventUnreported` + `VAL-202`, lalu `200` sesudah laporan; Swagger belum. `BE-LAB-119` (2026-12-11) — build + harness 32/32 + empat kontrol negatif (termasuk menerima `readBackConfirmed=false`); regresi 114..118; HTTP devYoga 2026-12-15 lewat UAT layar S5: `filters/metadata`, `summary`, daftar per keadaan (`Unresolved`/`Open`/`Overdue`/`Resolved`), `by-order`, `recipient-options`, `read-back-report` `200` → *Tuntas*, `addenda` `201`, `whatsapp-preparation` `200` + `whatsapp-attempts` `201` (LAB-RSMMC-000034), keadaan `Overdue` sesudah batas waktu; Swagger belum. Sebelumnya nol sejak 2026-12-10: `BE-LAB-109`, `111` naik ke *Selesai* sesudah UAT dua akun Sp.PA pada `LAB-RSMMC-000009`; `BE-LAB-108`, `110`, `112` sesudah UAT lanjutan pada `LAB-RSMMC-000033` (6ay.6). Sebelumnya nol sejak `BE-LAB-105` dan `BE-LAB-107` naik ke *Selesai* 2026-12-03 |
| Selesai — dengan temuan | **1** | `BE-LAB-49` |
| Tertahan | **0** | — `BE-LAB-41` dibuka 2026-11-27 (6aw.4) |
| Dilebur | **2** | `BE-LAB-45` → `BE-LAB-53`; `BE-LAB-89` → `BE-LAB-90` |
| Dibatalkan | **2** | `BE-LAB-23`, `BE-LAB-46` |
| **Siap dikerjakan** | **3** | `BE-LAB-127`, `BE-LAB-130`, `BE-LAB-133` — `BE-LAB-126` selesai 2026-12-18. Sebelumnya **1** — `BE-LAB-126` — `BE-LAB-125` selesai 2026-12-17. Sebelumnya **1** — `BE-LAB-125` — `BE-LAB-124` selesai 2026-12-17. Sebelumnya **2** — `BE-LAB-124`, `BE-LAB-125` — `BE-LAB-123` selesai 2026-12-17. Sebelumnya **3** — `BE-LAB-123`, `BE-LAB-124`, `BE-LAB-125` — terbuka 2026-12-17 sesudah `BE-LAB-122` selesai (skema dan migration `AddLabResultCorrection` sudah di devYoga). Sebelumnya **1** — `BE-LAB-122` (gelombang `MVP-21a`, 6ba, ditambahkan 2026-12-16). Sebelumnya **0** — `BE-LAB-121` ditambahkan dan dikerjakan 2026-12-14 (susulan `FE-LAB-73`, `LAB-DEC-339`). `BE-LAB-120` dikerjakan 2026-12-14; seluruh task backend `MVP-20` (6az) selesai pada kode. Sebelumnya `BE-LAB-120` — gelombang `MVP-20` (6az), berurutan menurut dependency; migration `BE-LAB-113` sudah diterapkan ke devYoga 2026-12-11. Sebelumnya: gelombang `MVP-19` (6ay) selesai pada kode 2026-12-10. Sebelumnya gelombang `MVP-18` (2026-12-08) tidak membawa task backend (6ax). Sebelumnya backend `MVP-17` selesai; langkah rilis `MVP-17e` tuntas 2026-12-02 (6aw.6) |
| Belum dikerjakan — menunggu dependency | **4** | `BE-LAB-128`, `BE-LAB-129`, `BE-LAB-131`, `BE-LAB-132` (gelombang `MVP-21`, 6ba, ditambahkan 2026-12-16) — urutan di diagram 6ba. Sebelumnya **7** (`BE-LAB-127`..`133`); sebelumnya **8** (`BE-LAB-126`..`133`); sebelumnya **11** (`BE-LAB-123`..`133`) |

127 + 0 + 1 + 0 + 2 + 2 + 3 + 4 = **139**.

Gelombang `MVP-18` (`S21-1`, 2026-12-08) **tidak menambah nomor task backend**: jalur simpan berizin
`POST …/patients/admin` dan pencarian `patient-search` Laboratorium dipakai apa adanya (6ax). Seluruh pekerjaannya ada di
`frontend-roadmap.md` *Gelombang `MVP-18`*.

### 0.2 Seluruh task menurut gelombang

| Task | Judul | Gelombang | Status | Catatan |
|---|---|---|---|---|
| `BE-LAB-01` | Kolom disiplin pada pesanan laboratorium | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-01.md) |
| `BE-LAB-02` | Tabel batas nilai dan pilihan hasil | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-02.md) |
| `BE-LAB-03` | Riwayat dan pengajuan perubahan batas kritis | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-03.md) |
| `BE-LAB-04` | Endpoint pengelolaan batas nilai | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-04.md) |
| `BE-LAB-05` | Endpoint pengajuan dan persetujuan batas kritis | `MVP-0` | **Selesai** | Peran penyetuju `LabCriticalBound : Approve` belum ditetapkan manajemen |
| `BE-LAB-06` | Pengelolaan alasan penolakan sampel | `MVP-0` | **Selesai** | Pemegang `LabRejectionReason : SystemFlag` belum ditetapkan manajemen |
| `BE-LAB-07` | Katalog, harga, dan cakupan penjamin — baca saja | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-07.md) |
| `BE-EXT-01` | [Master Data] Kolom disiplin pada `MstProcedure` | `MVP-0` | **Selesai** | Nilai per katalog menunggu daftar penggolongan dari pihak klinis |
| `BE-LAB-17` | Metadata penyaring dan rekap untuk kelima grup | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-17.md) |
| `BE-LAB-18` | Penyaring, pengurutan, dan pagination daftar pesanan | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-18.md) |
| `BE-LAB-19` | `LEGACY MIGRATION`: normalisasi dua tabel `Trx*` | `MVP-0` | **Selesai** | [laporan](../task/report/backend/BE-LAB-19.md) |
| `BE-EXT-02` | [Master Data] Dua data induk perujuk | `MVP-1` | **Selesai** | [laporan](../task/report/backend/BE-EXT-02.md) |
| `BE-EXT-03` | [Registrasi] Penunjuk perujuk pada kunjungan dan kontrak pemanggilan | `MVP-1` | **Selesai** | Pelaksana `INT-05` dibangun bersama `BE-LAB-08` |
| `BE-LAB-08` | Endpoint pendaftaran pasien laboratorium | `MVP-1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-08.md) |
| `BE-LAB-09` | Entity pemeriksaan terpesan | `MVP-1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-09.md) |
| `BE-LAB-16` | Endpoint pemeriksaan terpesan | `MVP-1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-16.md) |
| `BE-LAB-10` | Penanda cito dan duplo per pemeriksaan | `MVP-1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-10.md) |
| `BE-LAB-11` | Migration pemisahan wadah dan pemeriksaan | `MVP-2` | **Selesai** | [laporan](../task/report/backend/BE-LAB-11.md) |
| `BE-LAB-12` | Endpoint wadah: rencana, layak, tolak | `MVP-2` | **Selesai** | [laporan](../task/report/backend/BE-LAB-12.md) |
| `BE-LAB-13` | Fakta kelayakan tagih per pemeriksaan | `MVP-2` | **Selesai** | [laporan](../task/report/backend/BE-LAB-13.md) |
| `BE-LAB-14` | Daftar kerja dan pemantauan keterlambatan cito | `MVP-3` | **Selesai** | [laporan](../task/report/backend/BE-LAB-14.md) |
| `BE-LAB-15` | Monitoring tiga disiplin | `MVP-3` | **Selesai** | [laporan](../task/report/backend/BE-LAB-15.md) |
| `BE-LAB-20` | Data induk jenis specimen | `MVP-5a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-20.md) |
| `BE-LAB-21` | Jenis dan volume pada wadah | `MVP-5a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-21.md) |
| `BE-LAB-22` | Waktu penerimaan fisik | `MVP-5a` | **Selesai** | Laporannya masih menulis *sebagian*; ditutup penuh 2026-09-17 oleh `BE-LAB-37` |
| `BE-LAB-23` | Jumlah pemeriksaan memperbanyak baris | `MVP-5a` | **Dibatalkan** | `LAB-DEC-038` dicabut `LAB-DEC-050`, 2026-09-14 |
| `BE-LAB-24` | Penguncian daftar pemeriksaan pada jalur hapus | `MVP-5a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-24.md) |
| `BE-LAB-25` | Daftar pantau pemakaian `Lainnya` | `MVP-5a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-25.md) |
| `BE-LAB-26` | Tabel pemeriksaan terpesan | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-26.md) |
| `BE-LAB-27` | Endpoint pemesanan per disiplin | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-27.md) |
| `BE-LAB-28` | Wadah hanya memuat yang dipesan | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-28.md) |
| `BE-LAB-29` | Disiplin diturunkan pada endpoint pesanan lama | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-29.md) |
| `BE-EXT-04` | [Registrasi] Kiosk mengetahui tujuan layanan | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-EXT-04.md) |
| `BE-EXT-04b` | [Registrasi] Jalur tulis tujuan layanan pada sesi kiosk | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-EXT-04b.md) |
| `BE-EXT-05` | [Registrasi] Kunjungan dari kiosk dan penutupan otomatisnya | `MVP-5b` | **Selesai** | [laporan](../task/report/backend/BE-EXT-05.md) |
| `BE-LAB-30` | Status `Confirmed` dan tiga kolomnya | `MVP-5c` | **Selesai** | [laporan](../task/report/backend/BE-LAB-30.md) |
| `BE-LAB-31` | Endpoint konfirmasi pesanan | `MVP-5c` | **Selesai** | [laporan](../task/report/backend/BE-LAB-31.md) |
| `BE-LAB-32` | Pembatalan pesanan wajib beralasan | `MVP-5c` | **Selesai** | [laporan](../task/report/backend/BE-LAB-32.md) |
| `BE-LAB-33` | Ruas respons konfirmasi pada daftar dan detail pesanan | `MVP-5d` | **Selesai** | [laporan](../task/report/backend/BE-LAB-33.md) |
| `BE-LAB-34` | Ruas konfirmasi pada daftar pantau | `MVP-5d` | **Selesai** | [laporan](../task/report/backend/BE-LAB-34.md) |
| `BE-LAB-35` | Daftar pemeriksaan terpesan pada detail pesanan | `MVP-5e` | **Selesai** | [laporan](../task/report/backend/BE-LAB-35.md) |
| `BE-LAB-36` | Kolom nomor order beserta layanan alokasinya | `MVP-5f` | **Selesai** | [laporan](../task/report/backend/BE-LAB-36.md) |
| `BE-LAB-37` | `r16`: nomor order terbaca dan waktu pengambilan | `MVP-5g` | **Selesai** | [laporan](../task/report/backend/BE-LAB-37.md) |
| `BE-LAB-38` | `r17`: daftar penerimaan lintas pesanan | `MVP-5g` | **Selesai** | [laporan](../task/report/backend/BE-LAB-38.md) |
| `BE-LAB-39` | Penyaring NIK dan Kategori Periode (`r18`) | `BR-50` | **Selesai** | Dilaporkan bersama `FE-LAB-20` — [laporan](../task/report/backend/BE-LAB-39.md) |
| `BE-LAB-40` | Ikon gender pada kolom Pasien (`r19`) | `BR-50` | **Selesai** | Laporannya di dalam `BE-LAB-39.md` bagian 6 |
| `BE-LAB-41` | Penyimpanan pengiriman hasil ke pasien: persiapan dan salinan WhatsApp, catat kirim, angka daftar pantau | `MVP-17c` | **Selesai** | Penahan lama dibuka putaran 34–36; harness 78/78, kontrol negatif 3/3; UAT `MVP-17e` 2026-12-02 (6aw.6): salinan bersandi, `wa.me`, *Terkirim* ×2, klik ganda satu catatan, *Gagal* angka tetap — [laporan](../task/report/backend/BE-LAB-41.md) |
| `BE-LAB-42` | Label Lab dan Label Goldar (`r20`) | `BR-50` | **Selesai** | Laporannya di dalam `BE-LAB-39.md` |
| `BE-LAB-43` | Pengisian hasil pemeriksaan (`S4a`) | `S4a` | **Selesai** | Dilaporkan bersama `FE-LAB-23` — [laporan](../task/report/backend/BE-LAB-43.md) |
| `BE-LAB-44` | Dua data induk: `LabOrganism` dan `LabAntibiotic` | `MVP-6` | **Selesai** | [laporan](../task/report/backend/BE-LAB-44.md) |
| `BE-LAB-45` | Perluasan bentuk hasil dan empat kolom `LabExamination` | `MVP-6` | **Dilebur** | Masuk `BE-LAB-53`, 2026-09-21 — bagian 6m |
| `BE-LAB-46` | Jalur pengisian hasil Patologi Anatomi (rancangan lama) | `MVP-6` | **Dibatalkan** | Digantikan `BE-LAB-50`..`52`, 2026-09-18 |
| `BE-LAB-47` | Dua tabel Mikrobiologi beserta index parsialnya | `MVP-6` | **Selesai** | [laporan](../task/report/backend/BE-LAB-47.md) |
| `BE-LAB-48` | Jalur pengisian hasil Mikrobiologi | `MVP-6` | **Selesai** | [laporan](../task/report/backend/BE-LAB-48.md) |
| `BE-LAB-49` | Pembuktian index parsial: hapus lalu pilih ulang | `MVP-6` | **Selesai — dengan temuan** | `AC-115` terbukti separuh; temuannya (`LAB-CONFLICT-011`) ditutup 2026-09-22 — bagian 6aa |
| `BE-LAB-50` | Empat data induk Patologi Anatomi | `MVP-6b1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-50.md) |
| `BE-LAB-51` | Laporan Patologi Anatomi dan konteks klinis | `MVP-6b1` | **Selesai** | [laporan](../task/report/backend/BE-LAB-51.md) |
| `BE-LAB-52` | Jalur laporan Patologi Anatomi | `MVP-6b2` | **Selesai** | [laporan](../task/report/backend/BE-LAB-52.md) |
| `BE-LAB-53` | Enam kolom `LabExamination` dan enum status temuan | `MVP-7` | **Selesai** | Termasuk cakupan `BE-LAB-45` — [laporan](../task/report/backend/BE-LAB-53.md) |
| `BE-LAB-54` | `finalize`, `reopen`, dan `consultation` | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-54.md) |
| `BE-LAB-55` | Data induk Spesifik Specimen | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-55.md) |
| `BE-LAB-56` | Aturan kritis dan evaluatornya | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-56.md) |
| `BE-LAB-57` | `LabFieldChangeLog` dan koreksi specimen | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-57.md) |
| `BE-LAB-58` | Ruas turunan pada jalur baca hasil | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-58.md) |
| `BE-LAB-59` | Pilihan dokter konfirmator beserta jalur jatuhnya | `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-59.md) |
| `BE-LAB-60` | Data induk breakpoint dan kandungan cakram | `MVP-7b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-60.md) |
| `BE-LAB-61` | Penghitung interpretasi dan penimpaannya | `MVP-7b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-61.md) |
| `BE-LAB-62` | Profil Mikrobiologi katalog | `MVP-7b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-62.md) |
| `BE-LAB-63` | Pengaturan disiplin dan nomor cetak | `MVP-7b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-63.md) |
| `BE-LAB-64` | Permukaan baseline dua data induk Mikrobiologi (prasyarat `FE-LAB-34`) | susulan `MVP-7b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-64.md) |
| `BE-LAB-65` | Permukaan baseline `LabOrganism` dan `LabAntibiotic` (prasyarat `FE-LAB-24`) | susulan `MVP-6` | **Selesai** | [laporan](../task/report/backend/BE-LAB-65.md) |
| `BE-LAB-66` | Permukaan baseline tiga data induk Patologi Anatomi | susulan `MVP-6b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-66.md) |
| `BE-LAB-67` | Izin hasil tersendiri dan route netral disiplin | `MVP-8a` | **Selesai** | `AC-222` dan `PUT /urgency` `200` terbukti 2026-10-21 — [laporan](../task/report/backend/BE-LAB-67.md) |
| `BE-LAB-68` | Penjaga hasil Final | `MVP-8a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-68.md) |
| `BE-LAB-69` | Jalur baca per order dan penanda rujukan | `MVP-8b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-69.md) |
| `BE-LAB-70` | Skema validasi dan rilis | `MVP-9a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-70.md) |
| `BE-LAB-71` | Dua data induk alasan | `MVP-9a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-71.md) |
| `BE-LAB-72` | Pembaca kewenangan dari kredensial Human Resource | `MVP-9a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-72.md) |
| `BE-LAB-73` | Validasi hasil dan penjaga Reopen | `MVP-9b` | **Selesai** | Terbukti lewat HTTP asli 2026-10-06 — [laporan](../task/report/backend/BE-LAB-73.md) |
| `BE-LAB-74` | Rilis, pendaftaran rekam medis, dan penjaga batal | `MVP-9b` | **Selesai** | Terbukti lewat HTTP asli 2026-10-06 — [laporan](../task/report/backend/BE-LAB-74.md) |
| `BE-LAB-75` | *Kembalikan ke analis* | `MVP-9b` | **Selesai** | Terbukti lewat HTTP asli 2026-10-06 — [laporan](../task/report/backend/BE-LAB-75.md) |
| `BE-LAB-76` | Ruas baca: pengesah, keadaan hasil, label order | `MVP-9b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-76.md) |
| `BE-LAB-77` | Antrean validasi dan Daftar Kerja | `MVP-9b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-77.md) |
| `BE-LAB-81` | Penjaga penyelesaian order | `MVP-9e` | **Selesai** | [laporan](../task/report/backend/BE-LAB-81.md) |
| `BE-LAB-78` | Validasi, rilis, dan pengembalian menerima Mikrobiologi | `MVP-10a` | **Selesai** | Terbukti lewat HTTP asli 2026-10-06 — [laporan](../task/report/backend/BE-LAB-78.md) |
| `BE-LAB-79` | Pengesah pada respons hasil Mikrobiologi dan label order Mikrobiologi | `MVP-10a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-79.md) |
| `BE-LAB-80` | Antrean validasi dua disiplin | `MVP-10a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-80.md) |
| `BE-LAB-82` | Batas waktu cito dan disiplin yang dapat dirilis di satu tempat | `MVP-11a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-82.md) |
| `BE-LAB-83` | Laporan jumlah pemeriksaan, penyaring periode, dan izin laporan | `MVP-11a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-83.md) |
| `BE-LAB-84` | Laporan penolakan wadah dan index waktu keputusan | `MVP-11a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-84.md) |
| `BE-LAB-85` | Laporan waktu penyelesaian | `MVP-11a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-85.md) |
| `BE-LAB-86` | Unduhan CSV ketiga laporan dan pencatatannya | `MVP-11a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-86.md) |
| `BE-LAB-87` | Identitas pasien pada rincian order (`LAB-DEC-166`) | susulan `MVP-8c` | **Selesai** | [laporan](../task/report/backend/BE-LAB-87.md) |
| `BE-LAB-88` | Spesifik Specimen pada respons specimen (`LAB-DEC-167`) | susulan `MVP-7` | **Selesai** | [laporan](../task/report/backend/BE-LAB-88.md) |
| `BE-LAB-89` | `start-process` menolak status selain `Accepted` dengan `409` | susulan putaran 22 | **Dilebur** | Masuk `BE-LAB-90`, 2026-10-07 (`LAB-REQ-016` butir 3) |
| `BE-LAB-90` | Konfirmasi pada pesanan yang wadahnya layak, Proses wajib terkonfirmasi, izin Konfirmasi tersendiri | `MVP-12a` | **Selesai** | Termasuk cakupan `BE-LAB-89` — [laporan](../task/report/backend/BE-LAB-90.md) |
| `BE-LAB-91` | Daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian | `MVP-12a` | **Selesai** | `403` runtime terbukti 2026-10-21 (dr. Bima, Bayu) — [laporan](../task/report/backend/BE-LAB-91.md) |
| `BE-LAB-92` | Ringkasan hari ini dan pesanan terbaru Beranda | `MVP-13a` | **Selesai** | `403` runtime terbukti 2026-10-21 (Bayu) — [laporan](../task/report/backend/BE-LAB-92.md) |
| `BE-LAB-93` | Ringkasan tahunan Beranda dan `VAL-154` | `MVP-13a` | **Selesai** | `403` runtime terbukti 2026-10-21 (Bayu) — [laporan](../task/report/backend/BE-LAB-93.md) |
| `BE-LAB-94` | Pemeriksaan mewarisi CITO saat wadah direncanakan dan diambil ulang, beserta perbaikan data lama | `MVP-14a` | **Selesai** | Migration data diterapkan ke devYoga; cek layar 2026-10-09 — [laporan](../task/report/backend/BE-LAB-94.md) |
| `BE-LAB-95` | Rencana ulang sesudah wadah dibatalkan dan pendahulu tanpa penanda | `MVP-14a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-95.md) |
| `BE-LAB-96` | Definisi hitung Beranda dipindah ke `LabOrderDemandQuery` | `MVP-15a` | **Selesai** | [laporan](../task/report/backend/BE-LAB-96.md) |
| `BE-LAB-97` | Alasan wajib batal pemeriksaan dan wadah (`VAL-155`) | `MVP-15b` | **Selesai** | [laporan](../task/report/backend/BE-LAB-97.md) |
| `BE-LAB-98` | Statistik Pesanan, `.xlsx`, pencatat cetak, izin | `MVP-15c` | **Selesai** | `403` terbukti dengan akun dr. Bima 2026-10-20 — [laporan](../task/report/backend/BE-LAB-98.md) |
| `BE-LAB-99` | Laporan Pembatalan: daftar, detail, penyaring, index, jejak baca | `MVP-15d` | **Selesai** | Migration diterapkan dan `403` terbukti 2026-10-20 — [laporan](../task/report/backend/BE-LAB-99.md) |
| `BE-LAB-100` | Laporan Pembatalan: unduhan `.xlsx` dan pencatat cetak | `MVP-15d` | **Selesai** | `403` bagi `Read` tanpa `Export` terbukti 2026-10-20 — [laporan](../task/report/backend/BE-LAB-100.md) |
| `BE-LAB-101` | Tanggal rencana pada pesanan, tabel riwayat, migration | `MVP-16a` | **Selesai** | Migration diterapkan ke devYoga 2026-11-26; UAT `MVP-16e` lulus 2026-11-27 (6av.4) — [laporan](../task/report/backend/BE-LAB-101.md) |
| `BE-LAB-102` | Aksi jadwal ulang, aturan kelayakan, riwayat, izin, seeder | `MVP-16b` | **Selesai** | HTTP akun asli terbukti 2026-11-27 (Gilang, dr. Bima `200`; dr. Nabila `403`); susulan label status Indonesia `VAL-160` — [laporan](../task/report/backend/BE-LAB-102.md) |
| `BE-LAB-103` | Penanda kelayakan, *Terlewat*, daftar pantau, kiosk | `MVP-16c` | **Selesai** | Daftar, detail, dan kiosk terbukti terhadap devYoga 2026-11-27 (6av.4) — [laporan](../task/report/backend/BE-LAB-103.md) |
| `BE-LAB-104` | Skema penyerahan hasil, aktivasi, daftar sensitif, izin, seeder | `MVP-17a` | **Selesai** | Harness 54/54; migration diterapkan ke devYoga 2026-12-01 (riwayat 446); seeder dan Role Access terbukti (6aw.6 no. 2–3) — [laporan](../task/report/backend/BE-LAB-104.md) |
| `BE-LAB-105` | Isi dokumen hasil pasien, templat PDF, *Preview* | `MVP-17b` | **Selesai** | Harness 61/61; contoh PDF terlampir; *Preview* HTTP devYoga lulus 2026-12-02; tampilan diterima pemilik modul apa adanya 2026-12-03 — ke-13 butir pilihan tampilan laporan bagian 6 tetap seperti sekarang — [laporan](../task/report/backend/BE-LAB-105.md) |
| `BE-LAB-106` | Terbit versi, arsip privat, gerbang, ringkasan, cetak dan unduh | `MVP-17b` | **Selesai** | Harness 68/68, kontrol negatif 2/2; UAT `MVP-17e` 2026-12-02 (6aw.6): terbit V1, arsip privat (`404` lewat jalur publik), cetak/unduh, `409` saat nonaktif — [laporan](../task/report/backend/BE-LAB-106.md) |
| `BE-LAB-107` | Persetujuan kedua penyerahan hasil sensitif | `MVP-17c` | **Selesai** | Harness 40/40, kontrol negatif 2/2; uji devYoga 2026-12-03 (6aw.6, *Susulan*): Kalium `000028` ditandai sensitif sementara dan PK aktif → `SensitiveApprovalPending`, cetak/persiapan WhatsApp `409`; dr. Bima tanpa `Approve` `403`; Gilang (izin `Approve` sementara, bukan perilis) tolak tanpa alasan `422`, keputusan asing `422`, versi 9 `404`, tolak beralasan `201` → `SensitiveApprovalRejected`, setujui `201` → gerbang terbuka, setujui/tolak lagi `409` `AlreadyApproved`, cetak `200`, persiapan WhatsApp `200`; keadaan dipulihkan — [laporan](../task/report/backend/BE-LAB-107.md) |
| `BE-LAB-108` | Skema pengesahan laporan PA, kode PA, PA dapat dirilis | `MVP-19a` | **Selesai** | Harness `AC392` + kontrol negatif penjaga eksplisit; migration diterapkan ke devYoga (riwayat 466); `422` per pemeriksaan PA terbukti lewat HTTP 2026-12-10 — [laporan](../task/report/backend/BE-LAB-108.md) |
| `BE-LAB-109` | Validasi, rilis, *Kembalikan* laporan PA; penjaga; stempel rilis | `MVP-19a` | **Selesai** | Harness `AC393`..`397`, `VAL188`; kontrol negatif empat mata + stempel; UAT dua Sp.PA asli 2026-12-10 (6ay.6) — [laporan](../task/report/backend/BE-LAB-109.md) |
| `BE-LAB-110` | Antrean berbutir laporan PA, Beranda, penyelesaian order PA | `MVP-19b` | **Selesai** | Harness `AC399` ×2 + kontrol negatif cito; antrean berbutir laporan dan penjaga penyelesaian order PA terbukti lewat HTTP 2026-12-10 — [laporan](../task/report/backend/BE-LAB-110.md) |
| `BE-LAB-111` | Pembaca berkas rekam medis laporan PA | `MVP-19b` | **Selesai** | Harness `AC398` + kontrol negatif; uji rekam medis 19/19; linimasa devYoga memuat laporan rilis 2026-12-10 — [laporan](../task/report/backend/BE-LAB-111.md) |
| `BE-LAB-112` | Penyerahan hasil PA kepada pasien | `MVP-19c` | **Selesai** | Harness `AC400` ×2, `AC401` (PdfPig); `T-S4E-08` lulus di devYoga 2026-12-10 — [laporan](../task/report/backend/BE-LAB-112.md) |
| `BE-LAB-113` | Skema `S5`, enum, izin, seeder | `MVP-20a` | ✅ **Selesai** 2026-12-16 | Build + harness 7/7 (DDL PostgreSQL, seeder + kontrol negatif); migration dibuat 2026-12-10, **diterapkan** ke devYoga 2026-12-11 (riwayat 467); 13 index unik + 3 CHECK menolak bentrok di PostgreSQL devYoga (uji kering `ROLLBACK` 18/18, 2026-12-16) — [laporan](../task/report/backend/BE-LAB-113.md) |
| `BE-LAB-114` | Batas kritis PK: berlaku mulai, pengesahan nilai lama, keadaan persetujuan | `MVP-20b` | **Selesai** | Build + harness 17/17 + kontrol negatif (terapkan-terjadwal-seketika tertangkap); Swagger sesuai; uji HTTP dua akun di devYoga lulus 2026-12-14 lewat layar `FE-LAB-72` — [laporan](../task/report/backend/BE-LAB-114.md) |
| `BE-LAB-115` | Aturan pengajuan bersama dan setelan batas waktu kritis | `MVP-20b` | ✅ **Selesai** 2026-12-16 | Build + harness 34/34 + enam kontrol negatif (terjadwal-seketika tertangkap); regresi `BE-LAB-114` 17/17; HTTP dua akun devYoga lulus 2026-12-14 lewat UAT `FE-LAB-73`; Swagger, rute `401`, dan dua pengusul serentak di PostgreSQL devYoga 2026-12-16; pengenal bentrok diperbaiki ke `SqlState 23505` (harness 37/37 + kontrol negatif) — [laporan](../task/report/backend/BE-LAB-115.md) |
| `BE-LAB-116` | Aturan kritis Mikrobiologi dan kondisi kritis PA berpengajuan | `MVP-20b` | ✅ **Selesai** 2026-12-16 | Build + harness 26/26 + enam kontrol negatif (berlaku-sebelum-waktunya, tanpa pengakhiran, `VAL-200` MB/PA, pemisahan isolat, `/options`); regresi 17/17 dan 34/34; HTTP devYoga 2026-12-15 (aturan MB dan kondisi PA diajukan dan disetujui, `/options` dipakai layar PA); Swagger, rute `401`, dan dua pengusul serentak di PostgreSQL devYoga 2026-12-16 — [laporan](../task/report/backend/BE-LAB-116.md) |
| `BE-LAB-117` | Penilai penanda kritis, kondisi PA pada laporan, urutan antrean | `MVP-20c` | ✅ **Selesai** 2026-12-16 | Build + harness 29/29 + delapan kontrol negatif (penilai mengabaikan `ApprovedByUserId`, kolom batas tak disetujui, isolat *hanya kuman*, penjaga rilis, pembacaan MB pada waktu baca, `VAL-201` simpan/final, urutan antrean); regresi 114/115/116; HTTP devYoga PK, MB, PA lulus 2026-12-15 (UAT S5); Swagger sesuai 2026-12-16 — [laporan](../task/report/backend/BE-LAB-117.md) |
| `BE-LAB-118` | Kejadian kritis saat rilis, penentu penerima, penjaga penyelesaian | `MVP-20d` | ✅ **Selesai** 2026-12-16 | Build + harness 24/24 + enam kontrol negatif (penjaga order `VAL-202`, pembuka di luar transaksi, idempotensi, `DueAt` kumulatif, dedup akun, urutan dokter pemesan); regresi 114..117; HTTP devYoga lulus 2026-12-15 (UAT S5: kejadian saat rilis PK/MB/PA, `409` → `200`); Swagger dan pemetaan `23505` pada PostgreSQL asli 2026-12-16 — [laporan](../task/report/backend/BE-LAB-118.md) |
| `BE-LAB-119` | `lab-critical-events`: daftar pantau, laporan baca ulang, catatan tambahan, WhatsApp | `MVP-20d` | ✅ **Selesai** 2026-12-16 | Build + harness 32/32 + empat kontrol negatif (`readBackConfirmed=false` diterima, `Version` tidak naik, cek sepesanan dicabut, `VAL-191` dicabut); regresi 114..118; HTTP devYoga lulus 2026-12-15 (UAT S5, termasuk WhatsApp); Swagger, rute `401`, dan pemetaan `23505` pada PostgreSQL asli 2026-12-16 — [laporan](../task/report/backend/BE-LAB-119.md) |
| `BE-LAB-120` | Pekerja latar: kirim pemberitahuan, eskalasi, terapkan terjadwal | `MVP-20e` | ✅ **Selesai** 2026-12-15 | Build + harness 18/18 + tiga kontrol negatif; UAT devYoga pekerja hidup: tingkat 1/2 tercatat dan *Sent*, berhenti saat tuntas, batas terjadwal diterapkan — [laporan](../task/report/backend/BE-LAB-120.md) |
| `BE-LAB-121` | Pilihan penerima setelan batas waktu kritis (`recipient-options`) | `MVP-20b` | **Selesai** | Build + harness 12/12 (setiap opsi lolos `ProposeAsync` dengan nama identik) + empat kontrol negatif (saring departemen, pengguna nonaktif, format nama, jenis wajib); tanpa migration; HTTP devYoga lulus 2026-12-14 lewat UAT `FE-LAB-73` (kedua jenis dan pencarian `200`) — [laporan](../task/report/backend/BE-LAB-121.md) |
| `BE-LAB-122` | Skema `S6-1`, enum, izin, seeder, migration `AddLabResultCorrection` | `MVP-21a` | ✅ **Selesai** 2026-12-17 | Build + harness 14/14 + dua kontrol negatif (saring pengajuan terbuka, `Approve` ke pemegang `Validate`); migration `20261217023600_AddLabResultCorrection` diterapkan ke devYoga sesudah uji kering `ROLLBACK` (riwayat 470) — [laporan](../task/report/backend/BE-LAB-122.md) |
| `BE-LAB-123` | `LabFourEyesExceptionPolicy` diangkat tanpa perubahan perilaku | `MVP-21a` | ✅ **Selesai** 2026-12-17 | Karakterisasi empat mata PK/MB 44 baris identik sebelum/sesudah (pengganti harness `S4`/`S4d-1` yang sudah tidak ada); harness 60/60; regresi `S4e` 19/19, `S118`/`S119`/`S120` 24/32/18; kontrol negatif tertangkap — [laporan](../task/report/backend/BE-LAB-123.md) |
| `BE-LAB-124` | Aktivasi koreksi per disiplin | `MVP-21b` | ✅ **Selesai** 2026-12-17 | Harness 30/30 + dua kontrol negatif (service dan CHECK); Swagger dan tiga rute `401` lulus; seeder izin bekerja di devYoga, nol aktivasi — [laporan](../task/report/backend/BE-LAB-124.md) |
| `BE-LAB-125` | `LabResultContentCodec`: potret, bandingkan, sahkan, terapkan isi hasil | `MVP-21c` | ✅ **Selesai** 2026-12-17 ([laporan](../task/report/backend/BE-LAB-125.md)) | **Tinggi** — `ApplyAsync` tidak menyentuh fakta rilis (`INV-108`) — 6ba |
| `BE-LAB-126` | Ajukan, tarik, daftar *Koreksi Menunggu*, rincian, riwayat per order, ruas `correction` | `MVP-21c` | ✅ **Selesai** 2026-12-18 ([laporan](../task/report/backend/BE-LAB-126.md)) | `VAL-205`..`211`, `214`, `216`, `217`, `222` — 6ba |
| `BE-LAB-127` | Setujui dan tolak: versi hasil, rangkap PK/MB, PA dua orang | `MVP-21d` | **Siap dikerjakan** (`BE-LAB-123`, `BE-LAB-126` ✅) | **Tinggi** — tidak ada disiplin yang boleh diaktifkan sebelum `BE-LAB-128` — 6ba |
| `BE-LAB-128` | Kritis pada versi koreksi, kejadian per versi, *digantikan koreksi* | `MVP-21d` | Belum — menunggu `BE-LAB-127` | **Tinggi** — `INV-110`; satu pengertian *aktif* di seluruh pembaca — 6ba |
| `BE-LAB-129` | Pekerja latar langkah ke-4: lonceng koreksi | `MVP-21e` | Belum — menunggu `BE-LAB-128` | `INT-12`; kirim ulang 5× lalu `GaveUp` — 6ba |
| `BE-LAB-130` | Penjaga penyelesaian dan gerbang penyerahan `CorrectionPending` | `MVP-21e` | **Siap dikerjakan** (`BE-LAB-126` ✅) | **Tinggi** — `VAL-220`, `VAL-221`; seluruh order ditahan — 6ba |
| `BE-LAB-131` | Dokumen pasien versi berikutnya dan PDF *Hasil revisi* | `MVP-21e` | Belum — menunggu `BE-LAB-127`, `130` | `INV-112`, `INV-113` — 6ba |
| `BE-LAB-132` | Pembaca rekam medis `IsCorrected` | `MVP-21e` | Belum — menunggu `BE-LAB-127` | Go-live menunggu `RM-DEC` (`LAB-COORD-027`) — 6ba |
| `BE-LAB-133` | Kartu Beranda *Koreksi menunggu persetujuan* | `MVP-21e` | **Siap dikerjakan** (`BE-LAB-126` ✅) | `AC-429`; tiga keadaan — 6ba |

### 0.3 Pekerjaan backend tanpa nomor task

Pekerjaan berikut sudah ada di kode tetapi tidak punya nomor `BE-LAB-*` maupun laporan di
`task/report/backend/`. Bukti diambil dari commit dan manifest.

| Pekerjaan | Kontrak | Tanggal / commit | Status | Catatan |
|---|---|---|---|---|
| Alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141, `LAB-EVD-013`): `kiosk/pending-by-patient`, `kiosk-encounters`, ruas respons baru, dua `409` `start-process`, perbaikan status `Confirmed` di kiosk | `r42` (`LAB-REQ-019`) | 2026-10-08, `6564e04d` | **Selesai** | Kode ada di `LabOrderController` dan `LabPatientRegistrationController` |
| Lingkup kunci Lunas: `paymentStatus` `Deferred`, `start-process` lolos bagi Rawat Inap dan IGD | `r43` (`LAB-REQ-020`) | 2026-10-08 | **Selesai** | Harness InMemory 11/11 (manifest rev 108); `LabPaymentClearanceRules` |
| Kolom tabel v1 pada daftar pantau: delapan ruas baca baru pada `LabMonitoringItemResponse` | `r47` (`LAB-REQ-024`) | 2026-10-13, `36422a4d` | **Selesai** | Kontrak di `api-contract.md` bagian 42. Uji 2026-10-14 dengan akun asli dr. Bima (Kepala Instalasi) dan Gilang (Analis), baca-saja (penjaga tulis: nol permintaan tulis): HTTP `200` dengan kedelapan ruas pada ketiga disiplin (PK 11, PA 4, Mikro 7 pesanan) untuk Gilang; dr. Bima `403` — jabatannya tanpa `LabMonitoring : Read`, sesuai |
| Kartu *Informasi Pasien*/*Informasi Pemeriksaan* halaman hasil v1: delapan ruas pada rincian order (poli, kamar, kelas, jenis bayar, penjamin, dokter perujuk/DPJP, tanggal sampling, tanggal pemeriksaan), serta `resultEnteredByName` | `r48` ([`LAB-REQ-025`](../approval-requests/2026-10-14-permintaan-kartu-info-halaman-hasil-v1.md)) | 2026-10-13, `36422a4d` | **Selesai** | Kontrak `approved` susulan 2026-10-14, `api-contract.md` bagian 43. Kode tidak berubah. Uji 2026-10-14 dengan akun asli dr. Bima (Kepala Instalasi) dan Gilang (Analis), baca-saja (penjaga tulis: nol permintaan tulis): `GET /lab-orders/{id}` 8/8 ruas pada `LAB-RSMMC-000001`, `000009`, `000014`, `000024` untuk kedua akun; `resultEnteredByName` = *Vina Aprilianti* pada `000001` |
| Deskripsi `<summary>` Swagger dicabut dari controller Lab | — | 2026-10-13, `bf5e98b5` | **Selesai** | Kerapian, tanpa perubahan perilaku |

### 0.4 Yang masih terbuka di luar task bernomor

- ~~**`BE-LAB-41`** tetap tertahan oleh `LAB-COORD-011` dan `DEC-LAB-011`.~~ **Dibuka 2026-11-27** — putaran 34–36 menyelesaikan kedua penahannya (kirim manual berbantu; `DEC-LAB-011` sudah tertutup); task kini 6aw.4, gelombang `MVP-17`.
- ~~**Batas verifikasi** `BE-LAB-67`, `91`, `92`, `93` dapat ditutup tanpa mengubah kode~~ — **ditutup 2026-10-21**:
  keempatnya kini *Selesai* (bagian 0.1 dan 0.2).
- ~~Kontrak `r48` perlu disetujui dan ditulis~~ — **ditutup 2026-10-14**: `LAB-REQ-025` disetujui, `api-contract.md` bagian 43.
- **Langkah rilis** (`MVP-8a`, `9d`, `10c`, `11c`, `12c`, `13c`, `14c`, `15e`, `16e`, `17e`) bukan task programmer. Statusnya tetap
  dibaca pada bagian masing-masing: 6aj.5, 6ak.10, 6al.5, 6an.7, 6ar.2, 6as.3, 6at.2, 6au.6, 6av.4, 6aw.6. Langkah rilis
  `MVP-18c` ada di `frontend-roadmap.md` *Gelombang `MVP-18`*.
- **`MVP-18` (`S21-1`) belum dapat dirilis**, walau backend tidak berubah — laporan kesiapan
  [`testing/readiness-report-s21-1.md`](../testing/readiness-report-s21-1.md) `NOT_READY` (2026-12-08; diperiksa ulang hari
  yang sama sesudah decision log rev 152, traceability rev 192, dan manifest rev 147 — verdict tetap, nol bukti basi). Sisi backend yang
  ikut menentukan rilis: (1) jabatan mana yang memegang `Patient : Create` di devYoga dan produksi — tidak ada seeder yang
  memberikannya, diberikan lewat Role Access (langkah rilis `MVP-18c` no. 2); (2) bukti `403` `POST …/patients/admin` dengan
  akun nyata (`T-S21-08`). Keduanya menunggu `FE-EXT-01`, yang menunggu jawaban pemegang Manajemen Pasien atas
  [`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md).
- **`FE-EXT-01` dan `FE-EXT-02` bukan task backend** dan tidak dihitung di 0.1. Keduanya task frontend Manajemen Pasien yang
  bernomor di `frontend-roadmap.md` (rev 101 bagian 0: dihitung seperti `BE-EXT-*` di sini, 2 dari 66 task, `BLOCKED`), belum
  dikerjakan dan belum berlaporan, menunggu jawaban atas `LAB-REQ-026` butir 1 dan 2. Bila disetujui, keduanya **tidak
  membutuhkan perubahan backend**: `FE-EXT-01` memakai `POST …/patients/admin` apa adanya
  (`[AccessPermission("Patient","Create")]`, meneruskan ke penangan `CreatePatient` yang sama — 6ax), dan `FE-EXT-02` hanya
  menyusun alamat kembali dari `Id` dan `MedicalRecordNumber` pada jawaban simpan yang sudah ada.
- **Langkah rilis `MVP-21g`** (6ba.13) bukan task programmer: dua izin migration, Role Access, `RM-DEC` (`LAB-COORD-027`, menahan go-live seluruh disiplin), `LAB-OPEN-061`, penunjukan kedua `LAB-REL-PK`/`-MB`, aktivasi PA lalu PK/MB sesudah `LAB-SIGN-002`, pekerja hidup, UAT `T-S6-*`.

---

## 1. Gerbang yang Berlaku untuk Seluruh Task

Empat penghambat berikut dulu menghalangi **eksekusi** roadmap ini. **Keempatnya ditutup pada
2026-09-02.** Yang tersisa hanya `LAB-OPEN-018b`, sebuah utang pemeliharaan yang tidak menahan
satu task pun.

| ID | Isi | Siapa yang mencabut | Yang tertahan |
|---|---|---|---|
| ~~`LAB-OPEN-018`~~ | ~~Rules root runtime tidak memuat `GLOBAL_RULES.md` maupun `rules/backend/engineering/`~~ | ✅ **Ditutup 2026-09-02** | Rules root runtime kini memuat **32 berkas**, naik dari 13. Gerbang `AGENTS.md` tidak lagi aktif |
| `LAB-OPEN-018b` | Marketplace `quilvian` masih terdaftar ke `MHamzah1/QuilvianEngineeringSkillsClaude` | **Muhammad Hamzah** atau pemilik mesin | **Tidak menahan implementasi.** Tetapi `/plugin update` berikutnya akan mengembalikan rules root ke 13 berkas dan menghidupkan lagi gerbangnya |
| ~~`LAB-OPEN-019`~~ | ~~Lifecycle registry masih `PLANNED`~~ | ✅ **Ditutup 2026-09-02** oleh Muhammad Hamzah | Baris registry kini `ACTIVE`. Entity `Lab*` dan migration tidak lagi tertahan `QBE-MOD-002` |
| ~~`LAB-OPEN-020`~~ | ~~Checker QBE gagal `TOOL ERROR`~~ | ✅ **Ditutup 2026-09-02** atas persetujuan Andry Zain | Empat rujukan `agents/rules/engineering/` diganti `docs/engineering/`. Checker dijalankan ulang: `Final result: PASS`, exit 0 |
| ~~`LAB-OPEN-021`~~ | ~~Prefix dua tabel batas nilai~~ | ✅ **Ditutup 2026-09-02** oleh Muhammad Hamzah | Ditetapkan `Lab`. Kedua tabel bernama `LabValueBound` dan `LabValueOption` |

**Keempat gerbang eksekusi sudah terbuka.** Task backend kini boleh dikerjakan satu per satu
lewat `quilvian-engineering-skills:build-module-backend`, dengan approval per task.

> **Cara `LAB-OPEN-018` ditutup, dan utang yang menyertainya.** Marketplace `quilvian` yang
> terpasang menunjuk `MHamzah1/QuilvianEngineeringSkillsClaude` — repo dua commit yang **tidak
> pernah** memuat `rules/backend/engineering/` maupun `GLOBAL_RULES.md` di commit mana pun. Jadi
> `/plugin update` memang tidak akan menolong.
>
> Atas persetujuan pilihan **B**, rules root runtime disegarkan langsung dari sumber canonical
> `DevBenari/QuilvianEngineeringSkills` yang ada sebagai clone lokal. Hasilnya 32 berkas, naik
> dari 13, termasuk `GLOBAL_RULES.md`, kedua dokumen tata kelola, `rule-output/bentuk-blueprint.md`,
> dan 10 rules frontend yang sebelumnya hilang.
>
> **Ini penyegaran manual, bukan pemasangan ulang.** Pendaftaran marketplace belum berubah,
> sehingga `/plugin update` berikutnya akan menimpanya kembali menjadi 13 berkas. Perbaikan
> tetapnya dicatat sebagai `LAB-OPEN-018b`: daftarkan ulang marketplace ke sumber canonical.

**Yang tetap perlu diperhatikan sebelum mengeksekusi task:** `CLAUDE.md` backend mewajibkan
setiap implementasi berjalan lewat `build-module-backend`, dan **pembuatan maupun eksekusi
migration memerlukan konfirmasi terpisah** untuk masing-masing tindakan.

### Catatan wajib pada setiap handoff implementasi

QBE preflight dan kesesuaian engineering **diselesaikan pada waktu eksekusi**, dibaca dari
`AGENTS.md` repository backend target beserta dokumen engineering canonical — bukan dari roadmap
ini. Roadmap tidak menetapkan Area, prefix, maupun applicability; ia hanya menyebut apa yang
sudah diketahui saat perencanaan.

---

## 2. Urutan Gelombang

| Gelombang | Task backend | Slice | Kenapa urutannya begini |
|---|---|---|---|
| `MVP-0` | `BE-LAB-01` .. `BE-LAB-07`, `BE-EXT-01` | `S3`, `S11`, `S14` | Murni penambahan dan penyajian. Tidak menyentuh satu baris pun perilaku yang sudah berjalan |
| `MVP-1` | `BE-LAB-08` .. `BE-LAB-10`, `BE-LAB-16`, `BE-EXT-02`, `BE-EXT-03` | `S13a`, `S13b`, `S1a` | Pendaftaran adalah hulu alur; penanda cito melekat pada pemeriksaan yang dibuat di situ |
| `MVP-2` | `BE-LAB-11` .. `BE-LAB-13` | `S2`, `S10` | Satu perubahan struktural yang tidak dapat dipecah; fakta tagih mengikuti satuan barunya |
| `MVP-3` | `BE-LAB-14`, `BE-LAB-15` | `S7`, `S15` | Membutuhkan penanda cito dari `MVP-1` dan satuan pekerjaan dari `MVP-2` |
| `MVP-5b` | `BE-LAB-26` ✅, `BE-LAB-27` ✅, `BE-LAB-28` ✅, `BE-LAB-29` ✅, `BE-EXT-04` ✅, `BE-EXT-04b` ✅, `BE-EXT-05` ✅ | `EPIC-LAB-11` | **Ditambahkan 2026-09-15.** Pemesanan per disiplin dan pendaftaran lewat kiosk, di bawah `LAB-REQ-006`. Berdiri sesudah `MVP-5a` karena `BE-LAB-28` mengetatkan jalur wadah yang baru selesai dibangun `BE-LAB-21`. Lihat bagian 6c |
| `MVP-5c` | `BE-LAB-30` ✅, `BE-LAB-31` ✅, `BE-LAB-32` ✅ | `EPIC-LAB-12` | **Ditambahkan 2026-09-15.** Konfirmasi pesanan dan pembatalan beralasan, menurunkan `LAB-DEC-061` dan `LAB-DEC-063` dari rekonsiliasi bukti putaran 2. Berdiri sesudah `MVP-5b` karena `BE-LAB-32` mengetatkan pembatalan pesanan. Lihat bagian 6d |
| `MVP-5d` | `BE-LAB-33` ✅, `BE-LAB-34` ✅ | `EPIC-LAB-12` | **Ditambahkan 2026-09-16.** Ruas respons konfirmasi, menurunkan `LAB-API-v1` `r13`. Berdiri sesudah `MVP-5c` karena celahnya baru terlihat ketika `BE-LAB-31` rampung: nilainya sudah tersimpan tetapi tidak punya jalan keluar. Lihat bagian 6e |
| `MVP-5g` | `BE-LAB-37` ✅, `BE-LAB-38` ✅ | `EPIC-LAB-11` | **Ditambahkan 2026-09-17.** Melaksanakan `r16` dan `r17` yang disetujui pemilik modul hari itu. `BE-LAB-37` membuka nomor order agar terbaca dan menegakkan `VAL-59` penuh; `BE-LAB-38` mendirikan daftar penerimaan lintas pesanan yang menahan `FE-LAB-12`. Lihat bagian 6h |
| `MVP-5f` | `BE-LAB-36` ✅ | `EPIC-LAB-11` | **Ditambahkan 2026-09-17.** Nomor order yang dapat disebut manusia, menurunkan `LAB-DEC-072`. Berdiri sendiri: **nol dependency**, dan ketiga penahan modul nol menyentuhnya. Perancangannya ditulis lebih dulu di bagian 6g, sebagaimana diminta rekonsiliasi bukti putaran 3. Lihat bagian 6g |
| `MVP-5e` | `BE-LAB-35` ✅ | `EPIC-LAB-12` | **Ditambahkan 2026-09-16.** Daftar pemeriksaan terpesan dapat dibaca, menurunkan usul `LAB-API-v1` `r15`. Berdiri sesudah `MVP-5d` karena celahnya baru terlihat ketika `FE-LAB-17` hendak dimulai — pola yang **sama persis** dengan `MVP-5d`: nilainya sudah tersimpan sejak `BE-LAB-27` tetapi tidak punya jalan keluar. Lihat bagian 6f |
| `MVP-5a` | `BE-LAB-20` ✅, `BE-LAB-21` ✅, `BE-LAB-22` ◐, `BE-LAB-23` ⛔ dibatalkan, `BE-LAB-24` ✅, `BE-LAB-25` ✅ | `EPIC-LAB-11` | **Ditambahkan 2026-09-14.** Berdiri sebagai gelombang tersendiri agar penahan `LAB-REQ-005` tidak menular ke gelombang yang sudah siap jalan. Lihat bagian 6b |

**Perubahan terhadap urutan pada `04-prd-to-mvp.md` bagian 14.** PRD menempatkan seluruh layar
pada `MVP-4`. Sejak kontrak dikunci 2026-09-02, `plan-module-delivery` langkah 2 mengizinkan
kerja backend dan frontend berjalan **paralel** untuk kontrak yang sudah `approved` dan
versioned. Karena itu task frontend dipasangkan ke gelombang backendnya masing-masing pada
`frontend-roadmap.md`, dan `MVP-4` tidak lagi berdiri sebagai gelombang tersendiri.

---

## 3. Task Gelombang `MVP-0`

### `BE-LAB-01` — Kolom disiplin pada pesanan laboratorium

> **Status: `SELESAI` — 2026-09-02.** Seluruh butir DoD terpenuhi. Source, test, pembuatan
> migration, dan eksekusi migration ke `QuilvianNewDevYoga` selesai dan terverifikasi; jalur
> `Down` ikut dibuktikan. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-01.md`](../task/report/backend/BE-LAB-01.md).
>
> Dua butir yang berada **di luar** DoD task ini tetap perlu keputusan pemilik, dicatat pada
> laporan bagian 3.3 dan 6.2: ruas `discipline` pada `CreateLabOrderRequest` sengaja dibuat
> **tidak wajib** agar `LAB-API-v1` r3 tidak dilanggar, sehingga `INV-21` bagian "wajib memiliki
> tepat satu disiplin" belum tegak penuh; dan `AC-41` baru terpenuhi separuh karena daftar pantau
> per disiplin adalah cakupan `BE-LAB-15`.

| Butir | Isi |
|---|---|
| **Outcome** | Setiap pesanan laboratorium menyimpan disiplinnya — Patologi Klinik, Patologi Anatomi, atau Mikrobiologi — dan disiplin itu tidak dapat berpindah setelah pesanan dibuat |
| **Requirement/decision** | `FR-10.3`, `LAB-DEC-025` |
| **Kontrak** | `LAB-API-v1` r3 — `LabOrderDetailResponse` bertambah ruas `discipline` |
| **Reuse** | `CAP-01` `Extend`. `LabOrder` sudah ada beserta migrationnya |
| **Cakupan** | Satu kolom `Discipline` bertipe enum pada `LabOrder`, satu migration penambahan kolom, penyesuaian DTO respons |
| **Dependency** | — |
| **Acceptance criteria** | `AC-11`, `AC-41`; disiplin tidak dapat diubah setelah pesanan dibuat |
| **Verifikasi** | Uji integrasi: buat pesanan berdisiplin Mikrobiologi, pastikan `discipline` terisi pada respons detail dan upaya mengubahnya ditolak |
| **Risiko/pemilik** | Rendah. Penambahan kolom pada tabel berisi data — kolom boleh kosong untuk baris lama. Pemilik: Laboratorium |
| **DoD** | Kolom ada, migration jalan maju dan mundur, DTO respons memuat `discipline`, uji integrasi hijau, tidak ada endpoint lain yang berubah perilakunya |

### `BE-LAB-02` — Tabel batas nilai dan pilihan hasil

> **Status: `SELESAI` — 2026-09-02.** Seluruh butir DoD terpenuhi. Source, test, pembuatan
> migration, dan eksekusi migration ke `QuilvianNewDevYoga` selesai dan terverifikasi; jalur
> `Down` ikut dibuktikan, dan index unik `VAL-21` diuji langsung menolak baris duplikat. Laporan
> lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-02.md`](../task/report/backend/BE-LAB-02.md).
>
> **Kedua temuan yang semula terbuka sudah ditutup 2026-09-02** atas persetujuan pemilik, lewat
> migration `20260902091736_AmendLabValueBoundUniquenessAndSortOrder`. Celah `NULL` pada index
> unik `VAL-21` ditutup di database dengan `NULLS NOT DISTINCT` — dua baris batas "semua umur"
> untuk kombinasi yang sama kini ditolak, dan itu diuji ulang terhadap `QuilvianNewDevYoga`.
> `LabValueBound.SortOrder` dibuang karena melanggar QBE-ENT-003; `LabValueOption.SortOrder`
> dipertahankan karena di sana urutan menyatakan tingkatan skala ordinal hasil, bukan tampilan.
> Rinciannya pada laporan bagian 10.

| Butir | Isi |
|---|---|
| **Outcome** | Satu jenis pemeriksaan dapat memiliki beberapa baris batas nilai menurut jenis kelamin dan kelompok umur, dalam dua bentuk hasil: angka dan pilihan terbatas |
| **Requirement/decision** | `FR-03.1`, `FR-03.2`, `FR-03.6`, `LAB-DEC-006`, `LAB-DEC-018`, `LAB-DEC-021` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Value Bound; `LAB-VAL-v1` r3 `VAL-21` .. `VAL-24` |
| **Reuse** | `CAP-07` `Missing`. Menunjuk `MstProcedure` dan `MstAgeCategory` yang sudah ada |
| **Cakupan** | Dua entity beserta configuration, DbSet, dan migration. **`MstProcedure` tidak bertambah satu kolom pun** (`FR-03.6`) |
| **Dependency** | — (`LAB-OPEN-021` sudah dijawab 2026-09-02: prefix `Lab`) |
| **Acceptance criteria** | `AC-24`, `AC-25`, `AC-28`, `AC-49` |
| **Verifikasi** | Uji integrasi: tiga baris batas Hemoglobin — pria dewasa, wanita dewasa, anak — tersimpan berdampingan; baris keempat berkombinasi sama ditolak `409` dengan pesan `VAL-21`. Uji unit `AC-25`: telusuri skema `MstProcedure` setelah seluruh migration, pastikan nol kolom baru |
| **Risiko/pemilik** | Sedang. Nama tabelnya **sudah ditetapkan** `LabValueBound` dan `LabValueOption` lewat `LAB-OPEN-021` pada 2026-09-02; memakai `Mst` sekarang justru melanggar keputusan itu dan akan dilaporkan checker sebagai pelanggaran `QBE-MOD-002`. Pemilik: Laboratorium |
| **DoD** | Nama tabel sesuai jawaban registry, dua entity ada beserta configuration di `Repositories/Configurations/HealthServices/LaboratoryManagement/`, migration jalan dua arah, `AC-25` terbukti, checker QBE lolos |

### `BE-LAB-03` — Riwayat dan pengajuan perubahan batas kritis

> **Status: `SELESAI` — 2026-09-02.** Seluruh butir DoD terpenuhi. Source, test, pembuatan
> migration, dan eksekusi migration ke `QuilvianNewDevYoga` selesai dan terverifikasi; jalur
> `Down` ikut dibuktikan. Terhadap database sungguhan juga dibuktikan bahwa pengajuan berstatus
> `Submitted` **tidak menggerakkan** batas kritis yang berlaku, dan bahwa batas nilai yang masih
> punya pengajuan tidak dapat dihapus. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-03.md`](../task/report/backend/BE-LAB-03.md).
>
> Dua tambahan di luar daftar kolom `erd/data-dictionary.md` dicatat pada laporan bagian 3.3,
> keduanya penambahan dan bukan pengurangan: kolom `Version` pada `LabValueBoundChangeRequest`
> mengikuti baris **Reuse** task ini yang menunjuk `CAP-17`, dan delapan kolom fakta
> `LabValueBoundHistory` dipasangi tolak-ubah supaya "riwayat permanen" ditegakkan lapisan
> penyimpanan, bukan hanya oleh ketiadaan endpoint yang mengubahnya.

| Butir | Isi |
|---|---|
| **Outcome** | Setiap perubahan batas menghasilkan riwayat permanen, dan batas kritis hanya berubah lewat pengajuan yang disetujui pihak klinis |
| **Requirement/decision** | `FR-03.4`, `FR-03.5`, `LAB-DEC-023` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Critical Bound Approval; `LAB-STATE-v1` r2 daur hidup pengajuan |
| **Reuse** | `CAP-04` sebagai pola riwayat; `CAP-17` `Version` sebagai pola perlindungan konkurensi |
| **Cakupan** | Entity `LabValueBoundChangeRequest` dan `LabValueBoundHistory` beserta configuration, DbSet, dan migration |
| **Dependency** | `BE-LAB-02` |
| **Acceptance criteria** | `AC-33`, `AC-34` |
| **Verifikasi** | Uji integrasi: perubahan batas normal langsung berlaku dan menerbitkan satu baris riwayat tanpa penyetuju; pengajuan perubahan batas kritis berstatus `Submitted` sementara batas lama **tidak berubah** |
| **Risiko/pemilik** | Sedang. Kedua entity ini paling mudah keliru dibuat berawalan `Trx*` — `QBE-NAM-001` melarangnya untuk kode baru, dan rancangan revision 1 memang sempat keliru di sini. Pemilik: Laboratorium |
| **DoD** | Kedua entity ada dengan nama benar, riwayat memuat kolom, nilai lama, nilai baru, pelaku, waktu, dan alasan; `AC-34` terbukti |

### `BE-LAB-04` — Endpoint pengelolaan batas nilai

> **Status: `SELESAI` — 2026-09-02.** Seluruh butir DoD terpenuhi. Enam endpoint tersedia dengan
> route, verb, dan `[AccessPermission]` yang cocok satu per satu dengan `LAB-API-v1` r3, dan
> keempat jalur gagal yang diwajibkan — `VAL-22`, `VAL-23`, `VAL-24`, `VAL-28` — seluruhnya
> terbukti. Task ini **tidak menyentuh schema**, sehingga tidak ada migration dan tidak ada
> perintah database yang dijalankan. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-04.md`](../task/report/backend/BE-LAB-04.md).
>
> Validasi yang diimplementasikan **sepuluh**, bukan empat: `VAL-21` sampai `VAL-30`, karena
> `contracts/validation-matrix.md` menempelkan seluruhnya pada tindakan membuat, mengubah, dan
> menonaktifkan batas nilai — persis keenam endpoint ini.
>
> **Yang perlu diketahui sebelum dipakai:** `VAL-28` kini menolak setiap perubahan batas kritis,
> sementara jalur penggantinya baru ada di `BE-LAB-05`. Sampai task itu selesai, batas kritis
> hanya dapat diubah lewat perintah database langsung. Ini disengaja — lebih baik tertutup rapat
> daripada terbuka diam-diam.

| Butir | Isi |
|---|---|
| **Outcome** | Kepala instalasi dapat membuat, mengubah, menonaktifkan, dan menelusuri riwayat batas nilai lewat enam endpoint |
| **Requirement/decision** | `FR-03.1` .. `FR-03.3`, `FR-03.5` |
| **Kontrak** | `LAB-API-v1` r3, base `api/v1/health-services/laboratory-management/lab-value-bounds` |
| **Reuse** | `CAP-13` kewenangan per aksi, `CAP-14` pendaftaran permission otomatis lewat `AccessMenuSeeder` |
| **Cakupan** | `GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `PUT /{id}/deactivate`, `GET /{id}/history`. Hak akses `LabValueBound : Read`, `: Create`, `: Update` |
| **Dependency** | `BE-LAB-02`, `BE-LAB-03` |
| **Acceptance criteria** | `AC-24`, `AC-28`, `AC-33` jalur tolak, `AC-34` |
| **Verifikasi** | Uji integrasi per endpoint. Jalur gagal wajib diuji: batas angka tanpa satuan ditolak `422` `VAL-22`; batas pilihan tanpa satu pun pilihan ditolak `422` `VAL-23`; batas angka disertai daftar pilihan ditolak `422` `VAL-24`; **upaya mengubah batas kritis lewat `PUT /{id}` biasa ditolak `422` `VAL-28`** |
| **Risiko/pemilik** | Sedang. `VAL-28` adalah pengaman keselamatan — tanpa itu batas kritis dapat diubah diam-diam lewat jalur ubah biasa. Nama resource permission mengikuti jawaban `LAB-OPEN-021`. Pemilik: Laboratorium |
| **DoD** | Enam endpoint tersedia dan terdokumentasi Swagger, `[AccessPermission]` terpasang sehingga permissionnya terdaftar sendiri, seluruh jalur gagal di atas terbukti |

### `BE-LAB-05` — Endpoint pengajuan dan persetujuan batas kritis

> **Status: `SELESAI` — 2026-09-03.** Seluruh butir DoD terpenuhi. Lima endpoint tersedia,
> `VAL-31` sampai `VAL-35` ditegakkan di service, dan larangan menyetujui pengajuan sendiri ada
> sebagai kode — bukan konfigurasi permission, sesuai temuan `CAP-16`. Task ini tidak menyentuh
> schema, sehingga tidak ada migration. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-05.md`](../task/report/backend/BE-LAB-05.md).
>
> Enam perbaikan lahir dari audit adversarial atas implementasinya, dicatat pada laporan bagian
> 5.1. Yang terpenting: token konkurensi `Version` semula tidak pernah dinaikkan, sehingga
> penjaga `CAP-17` terlihat terpasang padahal tidak pernah menyala sama sekali.
>
> **Peran penyetuju tetap terbuka.** Siapa pemegang `LabCriticalBound : Approve` belum
> ditetapkan manajemen rumah sakit. Selama itu belum terjadi, tidak ada akun yang dapat
> menyetujui, sehingga batas kritis tetap tidak dapat diubah lewat aplikasi. Ini keputusan
> organisasi, bukan cacat teknik.

| Butir | Isi |
|---|---|
| **Outcome** | Perubahan batas kritis menempuh jalur pengajuan: diajukan kepala instalasi, diputuskan pihak berwenang, dan tidak dapat disetujui oleh pengajunya sendiri |
| **Requirement/decision** | `FR-03.4`, `LAB-DEC-023` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Critical Bound Approval; `LAB-PERM-v1` r3 |
| **Reuse** | `CAP-13`, `CAP-15` identitas pelaku lewat `IHttpContextAccessor`, `CAP-17` konkurensi |
| **Cakupan** | `GET /`, `POST /`, `POST /{requestId}/approve`, `POST /{requestId}/reject`, `POST /{requestId}/withdraw`. Hak akses `LabCriticalBound : Read`, `: Approve`, dan `LabValueBound : Update` |
| **Dependency** | `BE-LAB-03`, `BE-LAB-04` |
| **Acceptance criteria** | `AC-33` seluruh jalur |
| **Verifikasi** | Uji integrasi: penyetujuan mengubah batas kritis dan mengisi penyetuju pada riwayat; **pengaju menyetujui pengajuannya sendiri ditolak `403` `VAL-33`**; pengajuan kedua saat yang pertama belum diputuskan ditolak `409` `VAL-32` |
| **Risiko/pemilik** | **Tinggi.** Larangan menyetujui pengajuan sendiri adalah invariant keselamatan, dan `CAP-16` sudah membuktikan sistem permission yang ada **tidak dapat** menegakkannya: `AccessPermissionService.HasAccessAsync` hanya menjawab boleh atau tidak, tidak pernah membandingkan pelaku sebelumnya. Aturan ini wajib ditulis di dalam service. Pemilik: Laboratorium |
| **DoD** | Lima endpoint tersedia, `VAL-32` dan `VAL-33` terbukti lewat uji, larangan menyetujui sendiri ada sebagai kode di service dan bukan sekadar konfigurasi permission |

> **Terbuka, dan bukan wewenang roadmap.** Siapa pemegang `LabCriticalBound : Approve` di rumah
> sakit ini belum ditetapkan — lihat `04-prd-to-mvp.md` bagian 15. Task ini dapat dibangun,
> tetapi tidak dapat dinyatakan siap pakai sebelum peran itu ditetapkan manajemen rumah sakit.

### `BE-LAB-06` — Pengelolaan alasan penolakan sampel

> **Status: `SELESAI` — 2026-09-03.** Seluruh butir DoD terpenuhi. Lima endpoint tersedia dengan
> route, verb, dan `[AccessPermission]` yang cocok satu per satu dengan `LAB-API-v1` r3;
> `VAL-36`, `VAL-37`, dan `VAL-38` masing-masing punya ujinya; dan seeder data awal terdaftar
> pada `Program.cs`. Task ini **tidak menyentuh schema**, sehingga tidak ada migration dan tidak
> ada perintah database yang dijalankan. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-06.md`](../task/report/backend/BE-LAB-06.md).
>
> Seeder sengaja **hanya menambah kode yang belum ada** dan tidak pernah menimpa baris yang
> sudah tersimpan. Nama, urutan, status aktif, dan kedua penanda terkunci adalah keputusan
> pengguna; menimpanya setiap kali server menyala berarti membatalkan keputusan itu diam-diam.
>
> **Peran penyetel penanda biaya tetap terbuka.** Siapa pemegang
> `LabRejectionReason : SystemFlag` belum ditetapkan manajemen rumah sakit. Selama itu belum
> terjadi, setiap alasan baru yang ditambahkan kepala instalasi akan selalu bernilai "bukan
> kesalahan internal" — artinya pengambilan ulang untuk alasan itu **dapat ditagihkan kepada
> pasien**. Ini keadaan yang perlu diketahui Billing, bukan cacat teknik, dan bentuknya sejenis
> dengan peran penyetuju yang masih terbuka pada `BE-LAB-05`.

| Butir | Isi |
|---|---|
| **Outcome** | Kepala instalasi dapat menambah, mengubah, mengurutkan, dan menonaktifkan alasan penolakan; penanda kesalahan internal hanya dapat disetel administrator sistem |
| **Requirement/decision** | `FR-06.1` .. `FR-06.3`, `LAB-DEC-019` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Rejection Reason; `LAB-PERM-v1` r3 `LabRejectionReason : SystemFlag` |
| **Reuse** | `CAP-05` `Reuse with adapter`. `MstLabRejectionReason` sudah ada tetapi hanya punya jalur baca dan tidak punya seeder |
| **Cakupan** | Lima endpoint: `GET /`, `POST /`, `PUT /{id}`, `PUT /{id}/activation`, `PUT /{id}/system-flags`. Ditambah satu seeder data awal, dan pemisahan tegas antara kolom yang boleh diubah kepala instalasi dan kolom yang terkunci. `GET /lab-specimens/rejection-reasons` yang sudah ada **tetap dipertahankan** sebagai jalur baca saat menolak sampel |
| **Dependency** | — |
| **Acceptance criteria** | `AC-26` seluruh jalur |
| **Verifikasi** | Uji integrasi: kepala instalasi menambah alasan "Sampel tidak diberi label" dan langsung dapat memakainya. Jalur gagal: **kepala instalasi mengubah penanda kesalahan internal ditolak `403` `VAL-37`**; kode ganda ditolak `409` `VAL-36`; menonaktifkan alasan aktif terakhir ditolak `422` `VAL-38` |
| **Risiko/pemilik** | Sedang. Penanda kesalahan internal menentukan **siapa menanggung biaya** ambil ulang — itulah sebabnya ia terkunci dari kepala instalasi. Bila tabel kosong di lingkungan baru, petugas tidak bisa menolak sampel sama sekali; karena itu seeder masuk cakupan. Pemilik: Laboratorium |
| **DoD** | Lima endpoint tersedia, seeder mengisi data awal, `VAL-36` sampai `VAL-38` terbukti, jalur baca lama tidak berubah perilakunya |

### `BE-LAB-07` — Katalog, harga, dan cakupan penjamin — baca saja

> **Status: `SELESAI` — 2026-09-04.** Ketiga endpoint tersedia dan seluruhnya baca saja,
> `AC-43`, `AC-47`, `AC-48`, dan `AC-51` terbukti, dan `INV-22` ditegakkan pada jalur
> menambah pemeriksaan. Laporan lengkap:
> [`task/report/backend/BE-LAB-07.md`](../task/report/backend/BE-LAB-07.md).
>
> **`VAL-50` tidak butuh penjaga.** Tarif tidak dapat diubah lewat modul Laboratorium bukan
> karena ada kode yang menolaknya, melainkan karena jalurnya memang tidak pernah dibuat. Ada uji
> yang menjaga ketiadaan itu: nol `POST`, `PUT`, `DELETE`, dan `PATCH` pada grup ini.
>
> **`INV-22` ditegakkan hanya ketika kedua disiplin diketahui.** Pesanan peninggalan sebelum
> kolom disiplin ada, dan katalog yang belum digolongkan, keduanya bernilai kosong. Menolaknya
> akan mematikan pemesanan pada rumah sakit yang data induknya belum lengkap — padahal yang
> belum lengkap adalah data induknya, bukan permintaannya.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat katalog pemeriksaan tersaring per disiplin beserta harga satuan dan status cakupan penjamin, tanpa satu pun jalur ubah |
| **Requirement/decision** | `FR-09.1` .. `FR-09.5`, `LAB-DEC-033`, `LAB-DEC-036` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Catalog; `LAB-INT-v1` r3 `INT-06` |
| **Reuse** | `CAP-06` `MstProcedure`, `CAP-10` `MstTariff` beserta pola salinan tarif, dan `MstInsuranceTariff`. **Nol tabel baru** |
| **Cakupan** | `GET /examinations`, `GET /examinations/{procedureId}/price`, `GET /tariffs`. Ditambah penegakan `INV-22`: pemeriksaan yang disiplinnya tidak sesuai pesanan ditolak |
| **Dependency** | `BE-LAB-01`, `BE-EXT-01` |
| **Acceptance criteria** | `AC-43`, `AC-47`, `AC-48`, `AC-51` |
| **Verifikasi** | Uji integrasi: memilih tiga pemeriksaan menampilkan harga satuan, subtotal, dan total, **tanpa** satu baris tagihan pun terbentuk. Uji unit `AC-47`: telusuri seluruh tabel milik Laboratorium, pastikan tidak ada tabel tarif. Jalur gagal: menambahkan Hemoglobin ke pesanan berdisiplin Mikrobiologi ditolak `422` `VAL-46`; upaya mengubah tarif lewat endpoint Laboratorium ditolak `403` `VAL-50` |
| **Risiko/pemilik** | Rendah untuk penyajian harga, **sedang** untuk `INV-22` — penegakannya bergantung pada `BE-EXT-01` yang bukan milik Laboratorium. Pemilik: Laboratorium |
| **DoD** | Tiga endpoint tersedia dan seluruhnya baca saja **(terpenuhi)**; `AC-47` **(terpenuhi)** dan `AC-48` **(terpenuhi)**; `VAL-46` terbukti setelah `BE-EXT-01` selesai **(terpenuhi — `BE-EXT-01` selesai pada hari yang sama)** |

### `BE-EXT-01` — [Master Data] Kolom disiplin pada `MstProcedure`

> **Status: `SELESAI` — 2026-09-04**, dikerjakan atas instruksi pemilik modul yang juga
> kontributor `master-data`. Kolom `LabDiscipline` ada beserta index bersyaratnya, dan
> migration jalan dua arah pada dev pemilik. Laporan lengkap:
> [`task/report/backend/BE-EXT-01.md`](../task/report/backend/BE-EXT-01.md).
>
> **Pengisian nilainya belum dilakukan, dan itu disengaja.** Menggolongkan setiap pemeriksaan
> yang sudah ada ke Patologi Klinik, Patologi Anatomi, atau Mikrobiologi adalah keputusan
> klinis, bukan turunan teknis. Menebaknya akan menghasilkan katalog yang tampak lengkap
> tetapi salah golong, dan `INV-22` kemudian menolak pesanan yang sebenarnya sah.
>
> **Penahannya ternyata bukan hanya penggolongan klinis — jalur pengisiannya pun tidak ada.
> Dibangun 2026-09-08.** Kolom `LabDiscipline` memang bertambah pada model dan tabel, tetapi
> tidak pernah dibuka pada `ProcedureDtos.cs` maupun `ProcedureController.cs`. Telusur seluruh
> backend menemukan nol jalur tulis: bukan lewat API, bukan lewat layar, bukan lewat seeder.
> Artinya seandainya daftar penggolongan dari pihak klinis sudah ada sejak 2026-09-04, nilainya
> tetap **tidak dapat dimasukkan**. Butir DoD *"nilainya terisi"* karena itu tidak pernah dapat
> dipenuhi siapa pun, dan alasan yang tercatat selama ini hanya menyebut separuh sebabnya.
>
> Yang dibangun: `labDiscipline` diterima `POST` dan `PUT`, terbit pada respons daftar, detail,
> dan opsi beserta `labDisciplineName` siap baca, masuk ke `filters/metadata` sebagai
> `labDisciplineOptions` dan sebagai ruas form bernomor urut 11, serta muncul sebagai pilihan
> **Disiplin Laboratorium** pada layar Master Data → Prosedur. Daftar disiplin yang sah diambil
> dari `Enum.GetNames<LabDiscipline>()`, bukan konstanta teks tersendiri, supaya controller ini
> tidak dapat menerima golongan yang tidak dikenali Laboratorium. Dua aturan ditegakkan:
> golongan pada tindakan non-laboratorium **ditolak** alih-alih dikosongkan diam-diam, dan
> mengirimnya kosong mencabut golongan sehingga penanda `IsLaboratory` tidak pernah mati
> sambil meninggalkan golongan yatim. Delapan uji menjaganya
> (`ProcedureLabDisciplineTests`), enam uji lagi di sisi layar.
>
> **Yang masih menahan tinggal satu: daftar penggolongannya.** Itu tetap keputusan klinis, dan
> tetap tidak boleh ditebak.

| Butir | Isi |
|---|---|
| **Outcome** | `MstProcedure` memiliki satu kolom klasifikasi disiplin, terisi untuk pemeriksaan berpenanda `IsLaboratory` yang sudah ada |
| **Requirement/decision** | `LAB-DEC-036`, `LAB-COORD-005` — **disetujui** 2026-09-01 |
| **Kontrak** | `erd/data-dictionary.md` bagian 9b.1 |
| **Reuse** | `MstProcedure` sudah punya `IsLaboratory`, `IsRadiology`, `IsSurgery`, dan `IsTherapy` — kolom ini sejenis dengan keempatnya |
| **Cakupan** | Kolom `LabDiscipline` bertipe enum boleh kosong, satu index, dan pengisian nilai untuk data yang sudah ada |
| **Dependency** | **Bukan milik Laboratorium.** Dikerjakan pemilik `master-data` |
| **Acceptance criteria** | `AC-51` bergantung padanya |
| **Verifikasi** | Kolom ada, terisi untuk seluruh pemeriksaan berpenanda `IsLaboratory`, dan `BE-LAB-07` dapat menyaring dengannya |
| **Risiko/pemilik** | Dependency eksternal. Persetujuannya sudah ada; pelaksanaannya belum dijadwalkan. Pemilik: pemilik `master-data` |
| **DoD** | Kolom ada **(terpenuhi)**, nilainya terisi **(belum — jalur pengisiannya sudah ada sejak 2026-09-08; yang tersisa daftar penggolongan dari pihak klinis)**, penyaringan katalog per disiplin terbukti bekerja **(terpenuhi lewat uji)** |

---

### `BE-LAB-19` — `LEGACY MIGRATION`: normalisasi dua tabel `Trx*` Laboratorium

> **Status: `SELESAI` — 2026-09-03.** `TrxLabSpecimen` menjadi `LabSpecimen` dan
> `TrxLabTransitionHistory` menjadi `LabTransitionHistory` — class, berkas, configuration,
> DbSet, seluruh rujukan, **dan tabel fisiknya** dinormalkan bersama, sebagaimana dituntut
> `QBE-NAM-003`. Migration `20260903094528_RenameLaboratoryTrxTablesToLabPrefix` terbukti jalan
> dua arah terhadap `QuilvianNewDevYoga`. Laporan lengkap:
> [`task/report/backend/BE-LAB-19.md`](../task/report/backend/BE-LAB-19.md).
>
> **Tidak ada DROP+CREATE.** EF sendiri menghasilkan DROP+CREATE untuk perubahan ini dan
> memperingatkan *"may result in the loss of data"*; badan migrationnya diganti dengan skrip
> `ALTER ... RENAME` berbasis katalog Postgres, mengikuti preseden
> `20260831000000_RenameMedicalRecordTrxTablesToMrcPrefix` dan menghormati `QBE-DB-002`.
>
> **`MstLabRejectionReason` tidak ikut.** Ia master, dan catatan registry 2026-09-02
> menetapkannya diperlakukan legacy dan tidak dinamai ulang. `TrxPatientEncounter` juga tidak:
> ia milik modul Registration.

| Butir | Isi |
|---|---|
| **Outcome** | Seluruh entity operasional Laboratorium berprefix `Lab`, sehingga nama class, berkas, configuration, DbSet, dan tabel menjadi satu paket yang konsisten |
| **Requirement/decision** | Instruksi pemilik modul 2026-09-03; `QBE-NAM-001`, `QBE-NAM-003`, `QBE-DB-001`, `QBE-DB-002` |
| **Kontrak** | Tidak ada kontrak API yang berubah — kedua entity tidak pernah diekspos sebagai DTO |
| **Reuse** | Skrip rename berbasis katalog dari migration Rekam Medis, dipakai ulang apa adanya |
| **Cakupan** | Dua model, dua configuration, dua DbSet, 18 berkas source dan uji, dan satu migration yang menamai ulang 2 tabel, 2 PK, 8 FK, dan 9 index. **Nol perubahan kolom** |
| **Dependency** | `BE-LAB-16` — **`SELESAI`** |
| **Acceptance criteria** | Tidak ada `AC` blueprint yang menuntutnya |
| **Verifikasi** | Audit katalog sebelum rename; build solution; seluruh uji; checker QBE; migration `Up` lalu `Down` lalu `Up` terhadap dev pemilik |
| **Risiko/pemilik** | **Rendah, dan itu bukan kebetulan.** `LAB-OPEN-012` dijawab lebih dulu: `SELECT COUNT(*) FROM public."TrxLabSpecimen"` pada `QuilvianNewDevYoga` menghasilkan **0**, sehingga tidak ada data yang berpindah. Skripnya tetap memakai `RENAME` dan bukan DROP+CREATE, supaya lingkungan lain yang datanya tidak nol tetap aman. Pemilik: Laboratorium |
| **DoD** | Nol `Trx*` tersisa pada modul Laboratorium, tabel fisik ikut dinamai ulang, migration jalan dua arah, checker QBE lolos, registry mencatat wewenangnya |

---

### `BE-LAB-17` — Metadata penyaring dan rekap untuk kelima grup

> **Status: `SELESAI` — 2026-09-03.** Sepuluh endpoint baca tersedia: `GET /filters/metadata`
> dan `GET /summary` pada Lab Order, Lab Specimen, Lab Value Bound, Lab Critical Bound Approval,
> dan Lab Rejection Reason. Task ini **tidak menyentuh schema**, sehingga tanpa migration.
> Laporan lengkap: [`task/report/backend/BE-LAB-17.md`](../task/report/backend/BE-LAB-17.md).
>
> **Asal-usulnya bukan dari perencanaan ini.** Task ditambahkan atas instruksi langsung pemilik
> modul pada 2026-09-03, dan membawa amandemen `LAB-API-v1` dari `r3` menjadi `r4`.
> Amandemennya **aditif sepenuhnya** — tidak satu pun endpoint, ruas, atau nilai enum `r3` yang
> berubah, berganti nama, atau hilang.
>
> **Satu temuan dicatat.** `GET /lab-orders` dan daftar wadah belum menerima parameter query
> apa pun. Metadata keduanya menyatakan itu terbuka lewat `SupportsServerSideFiltering` bernilai
> salah dan daftar parameter kosong, bukan mengarang penyaring yang tidak ada penegakannya.
> Menambahkan penyaringan sungguhan pada kedua daftar itu adalah pekerjaan tersendiri yang
> belum berpemilik task.

| Butir | Isi |
|---|---|
| **Outcome** | Setiap layar Laboratorium dapat merender penyaring, label enum, dan kartu ringkasan tanpa menanamkan daftar nilai di dalam frontend |
| **Requirement/decision** | Instruksi pemilik modul 2026-09-03; `rules/backend/master-data-endpoint-standard.md` bagian 1 dan 2.2 |
| **Kontrak** | `LAB-API-v1` `r4` — amandemen aditif atas `r3` |
| **Reuse** | Pola `filters/metadata` dan `summary` milik modul Rekam Medis dipakai ulang, tidak disalin mentah: bentuk `EnumOption`, `SortOption`, dan `QueryParameterInfo` diadaptasi menjadi milik Laboratorium |
| **Cakupan** | Sepuluh endpoint baca, lima belas DTO baru, satu factory metadata, dan sepuluh method service. **Nol** perubahan schema |
| **Dependency** | `BE-LAB-01` .. `BE-LAB-06` — seluruhnya `SELESAI` |
| **Acceptance criteria** | Tidak ada `AC` blueprint yang menuntutnya; task lahir dari instruksi pemilik modul |
| **Verifikasi** | Uji: kesepuluh endpoint punya route, verb, dan hak akses yang benar; metadata memuat seluruh nilai enum; metadata menyatakan kemampuan penyaringan apa adanya; setiap rekap menghitung angka yang benar dan mengabaikan baris terhapus |
| **Risiko/pemilik** | Rendah. Seluruhnya baca saja dan aditif. Risiko terbesarnya adalah metadata yang menjanjikan penyaring yang tidak diproses — ditutup oleh dua uji yang membandingkan isi metadata dengan parameter endpoint yang sesungguhnya. Pemilik: Laboratorium |
| **DoD** | Sepuluh endpoint tersedia, kontrak dinaikkan ke `r4`, seluruh uji lulus, checker QBE lolos |

---

### `BE-LAB-18` — Penyaring, pengurutan, dan pagination pada daftar pesanan

> **Status: `SELESAI` — 2026-09-03.** `GET /lab-orders` kini menerima `encounterId`,
> `orderStatus`, `discipline`, `startDate`, `endDate`, `search`, `sortBy`, `sortDirection`,
> `pageNumber`, dan `pageSize`. Task ini **tidak menyentuh schema**, sehingga tanpa migration.
> Laporan lengkap: [`task/report/backend/BE-LAB-18.md`](../task/report/backend/BE-LAB-18.md).
>
> **Ini satu-satunya perubahan breaking pada modul Laboratorium sejauh ini.** Bentuk respons
> berubah dari `ApiResponse<List<LabOrderListResponse>>` menjadi
> `ApiResponse<PagedResult<LabOrderListResponse>>`, dan kontrak naik ke `r5`. Satu-satunya
> konsumen yang ditemukan — modul IGD — **tidak putus** karena pembungkusnya sudah menangani
> kedua bentuk, tetapi perilakunya berubah: ia perlu mengirim `?encounterId=` agar tidak
> kehilangan pesanan yang berada di luar halaman pertama.
>
> **Menutup `IGD-DEC-105`.** Modul IGD sebelumnya menarik seluruh pesanan rumah sakit lalu
> menyaringnya di dalam browser, sehingga pesanan pasien lain ikut terkirim ke sana. Komentar
> pada `emergency-assessment-slice.jsx` sudah menyebut perbaikannya milik Laboratorium; inilah
> perbaikan itu.

| Butir | Isi |
|---|---|
| **Outcome** | Layar yang hanya butuh pesanan satu pasien tidak lagi menerima pesanan pasien lain, dan daftar pesanan tidak lagi menarik seluruh tabel |
| **Requirement/decision** | Instruksi pemilik modul 2026-09-03; `IGD-DEC-105` sebagai temuan yang ditutup |
| **Kontrak** | `LAB-API-v1` `r5` — **breaking** pada `GET /lab-orders` |
| **Reuse** | Bentuk `PagedResult<T>` dan pola paging yang sudah dipakai `LabValueBound` serta `LabRejectionReason` |
| **Cakupan** | `LabOrderPagedQuery`, penyaringan/pengurutan/pagination pada `LabOrderService.GetListAsync`, dan penyesuaian metadata Lab Order agar tetap jujur. **Nol** perubahan schema |
| **Dependency** | `BE-LAB-17` — **`SELESAI`** |
| **Acceptance criteria** | Tidak ada `AC` blueprint yang menuntutnya |
| **Verifikasi** | Uji: penyaringan per kunjungan, per status, dan per disiplin; bentuk paging; batas ukuran halaman; pengurutan bawaan dan menaik; kolom urutan tak dikenal kembali ke bawaan; baris terhapus tidak tampil; metadata mengaku menyaring dan seluruh parameternya nyata |
| **Risiko/pemilik** | **Sedang** — satu-satunya perubahan breaking modul ini. Diturunkan oleh penilaian dampak konsumen yang membuktikan IGD tidak putus. Pemilik: Laboratorium |
| **DoD** | Sepuluh parameter diterima dan diproses, kontrak naik ke `r5`, dampak konsumen dinilai dan dilaporkan, seluruh uji lulus, checker QBE lolos |

---

## 4. Task Gelombang `MVP-1`

### `BE-EXT-02` — [Master Data] Dua data induk perujuk

> **Status: `SELESAI` — 2026-09-04.** `MstReferralInstitution` dan `MstReferralDoctor` ada,
> dokter tertaut ke instansinya dengan `Restrict`, kode instansi unik, dan migration jalan dua
> arah pada dev pemilik. Laporan lengkap:
> [`task/report/backend/BE-EXT-02.md`](../task/report/backend/BE-EXT-02.md).
>
> **Satu gerbang tata kelola ikut tercabut.** Checker QBE menolak kedua entity dengan
> `QBE-MOD-002`: baris registry `Master / Reference` tidak pernah cocok dengan folder
> `Areas/HealthServices/MasterData`, dan `Category`-nya bukan `BUSINESS DOMAIN`. Akibatnya
> **tidak ada** modul yang berwenang membuat satu pun data induk baru. Registry diperbaiki dan
> keputusannya dicatat bertanggal — lihat `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`.
>
> **Butir Verifikasi ini sempat tidak terpenuhi selama tiga hari, dan baru ketahuan 2026-09-07.**
> Bunyinya *"kedua data induk dapat dipilih dari daftar"*, sementara task ini **tidak membuat
> satu pun endpoint** — laporannya menyatakan itu apa adanya. Selama endpointnya tidak ada,
> tidak ada layar mana pun yang dapat menawarkan daftarnya, sehingga satu-satunya cara mengisi
> perujuk adalah mengetiknya — persis yang dilarang `LAB-DEC-035` dan `AC-50`. Celah itu tidak
> terlihat sampai konsumen pertamanya dibangun.
>
> **Ditutup 2026-09-07 lewat `FE-LAB-05`.** Dua endpoint baca ditambahkan —
> `GET /master-data/referral-institutions/options` dan
> `GET /master-data/referral-doctors/options` — beserta service, DTO, dan delapan ujinya.
> Keduanya **baca saja**; penambahan dan penyuntingan data induk perujuk tetap pekerjaan modul
> Data Induk. Bukti: [`FE-LAB-05.md`](../task/report/frontend/FE-LAB-05.md) bagian 1.2 dan 3.3.
>
> **Yang masih tersisa dan bukan pekerjaan kode:** kedua tabel itu **masih kosong**. Selama
> belum diisi, formulir pendaftaran rujukan luar tidak dapat dipakai walaupun layar dan
> endpointnya sudah benar.

| Butir | Isi |
|---|---|
| **Outcome** | Instansi perujuk dan dokter perujuk menjadi data induk global, bukan teks bebas |
| **Requirement/decision** | `LAB-DEC-035`, `LAB-COORD-004` — **disetujui** 2026-09-01 |
| **Kontrak** | `erd/data-dictionary.md` bagian 9b.2 dan 9b.3 |
| **Reuse** | Kunjungan pasien sudah punya penanda `IsReferral` sejak awal; Rawat Jalan dan IGD juga menerima pasien rujukan |
| **Cakupan** | `MstReferralInstitution` dan `MstReferralDoctor` beserta relasi antar keduanya dan penanda aktif |
| **Dependency** | **Bukan milik Laboratorium.** Dikerjakan pemilik `master-data` |
| **Acceptance criteria** | `AC-46`, `AC-50` bergantung padanya |
| **Verifikasi** | Kedua data induk dapat dipilih dari daftar; `AC-50` membuktikan teks bebas ditolak |
| **Risiko/pemilik** | Dependency eksternal. Tanpa ini, "Klinik Sehat Sentosa", "Kl. Sehat Sentosa", dan "sehat sentosa" terhitung tiga institusi berbeda, dan laporan dokter pengirim tidak akan pernah dapat dipercaya. Pemilik: pemilik `master-data` |
| **DoD** | Kedua tabel ada **(terpenuhi)**, dokter tertaut ke instansinya **(terpenuhi)**, keduanya dapat dibaca modul mana pun **(terpenuhi — `DbSet` pada `ApplicationDbContext`)** |

### `BE-EXT-03` — [Registrasi] Penunjuk perujuk pada kunjungan dan kontrak pemanggilan

> **Status: `SELESAI` untuk kolom dan kontrak — 2026-09-04.** `ReferralInstitutionId` dan
> `ReferralDoctorId` ada pada `TrxPatientEncounter`, keduanya boleh kosong dan bertaut
> `Restrict`, dan migration jalan dua arah pada dev pemilik. Bentuk teknis `INT-05` ditulis
> pada `contracts/integration-contract.md` bagian 2b. Laporan lengkap:
> [`task/report/backend/BE-EXT-03.md`](../task/report/backend/BE-EXT-03.md).
>
> **Endpoint pelaksananya menyusul 2026-09-07, lewat `BE-LAB-08`.** Jalur pemanggilan Registrasi
> beserta penyimpanan kunci idempotensinya kini ada sebagai `EncounterIntakeService` di
> `Areas/HealthServices/RegistrationManagement/Services/`, dengan kunci disimpan pada
> `TrxPatientEncounter.RegistrationIdempotencyKey` ber-unique index tersaring. Dengan itu butir
> DoD *"idempotensi terbukti lewat uji"* yang semula belum terpenuhi **kini terpenuhi** —
> buktinya ada pada [`BE-LAB-08.md`](../task/report/backend/BE-LAB-08.md), bukan pada laporan
> task ini. **Kartu ini dengan demikian `SELESAI` seluruhnya.**

| Butir | Isi |
|---|---|
| **Outcome** | Kunjungan menyimpan penunjuk instansi dan dokter perujuk, dan Registrasi menyediakan jalur pemanggilan idempoten bagi Laboratorium |
| **Requirement/decision** | `LAB-DEC-032`, `LAB-DEC-035`, `LAB-COORD-003`, `LAB-COORD-004` — **disetujui** 2026-09-01 |
| **Kontrak** | `LAB-INT-v1` r3 `INT-05` |
| **Reuse** | Registrasi **sudah punya** `EncounterRegistrationSource.WalkIn`, `IsWalkIn`, `IsReferral`, `ReferralNumber`, `IsReferralRequired`, `IsReferralVerified`, dan `PatientEncounterController` yang menangani pembuatan kunjungan datang langsung |
| **Cakupan** | Dua kolom penunjuk pada `TrxPatientEncounter`, ditambah kesepakatan bentuk permintaan dan jawaban beserta perilaku idempotensi dan penolakan |
| **Dependency** | `BE-EXT-02`. **Bukan milik Laboratorium.** Dikerjakan pemilik `registration-management` |
| **Acceptance criteria** | `AC-44`, `AC-45`, `AC-46` bergantung padanya |
| **Verifikasi** | Menekan Simpan dua kali tidak menghasilkan dua kunjungan untuk satu pasien pada hari yang sama; penolakan Registrasi diteruskan apa adanya tanpa data setengah jadi |
| **Risiko/pemilik** | Dependency eksternal, tetapi **sebagian besar sudah ada**. Yang belum hanya dua kolom dan kesepakatan bentuk pemanggilannya. Pemilik: pemilik `registration-management` |
| **DoD** | Dua kolom ada **(terpenuhi)**, kontrak `INT-05` disepakati tertulis **(terpenuhi)**, idempotensi terbukti lewat uji **(terpenuhi 2026-09-07 lewat `BE-LAB-08`; buktinya pada [`BE-LAB-08.md`](../task/report/backend/BE-LAB-08.md) bagian 5)** |

### `BE-LAB-08` — Endpoint pendaftaran pasien laboratorium

> **Status: `SELESAI` — 2026-09-07.** Seluruh butir DoD terpenuhi. Ketiga endpoint tersedia
> dengan route, verb, dan `[AccessPermission]` yang cocok satu per satu dengan `LAB-API-v1` r3.
> Laporan lengkap: [`task/report/backend/BE-LAB-08.md`](../task/report/backend/BE-LAB-08.md).
>
> **Penahannya dicabut pada sesi yang sama.** Pelaksana `INT-05` yang selama ini belum ada kini
> dibangun **di sisi Registrasi** sebagai `EncounterIntakeService`, atas instruksi eksplisit
> pemilik modul dan di bawah persetujuan `LAB-REQ-003` bagian 3b yang memang sudah mencakup
> idempotensi sebagai bukti selesai. Laboratorium tidak menulis satu baris pun ke tabel
> kunjungan.
>
> **`AC-45` dibuktikan dua kali, dengan cara yang berbeda.** Pertama lewat telusur seluruh
> source modul Laboratorium — nol pembentukan maupun pengubahan kunjungan dan data induk
> pasien. Kedua lewat perilaku: Laboratorium dan Registrasi diberi **dua penyimpanan terpisah**,
> lalu satu pendaftaran dijalankan; kunjungan hanya muncul pada penyimpanan milik Registrasi.
>
> **Idempotensi bersandar pada basis data, bukan pada kode.** Kolom
> `TrxPatientEncounter.RegistrationIdempotencyKey` ber-unique index tersaring; migration
> `20260907072413_AddRegistrationIdempotencyKeyToPatientEncounter` **terbukti jalan dua arah**
> terhadap `QuilvianNewDevYoga`: `Up`, lalu `Down`, lalu `Up` kembali.
>
> **Satu selisih dibuka.** `VAL-42` ditulis untuk pemanggilan jarak jauh, sementara `INT-05`
> dilaksanakan sejalur proses. Pemetaannya dijelaskan pada laporan bagian 3.3. Ditambah satu
> hal yang sengaja tidak diikutkan: kunjungan dari jalur ini **tidak** membawa snapshot kategori
> umur seperti jalur loket — lihat Risiko tersisa pada laporan.

| Butir | Isi |
|---|---|
| **Outcome** | Pasien yang datang langsung ke laboratorium dapat dilayani tanpa mengantre lebih dulu di loket pendaftaran |
| **Requirement/decision** | `FR-08.1` .. `FR-08.5`, `LAB-DEC-032`, `LAB-DEC-035` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Patient Registration; `LAB-INT-v1` r3 `INT-05` |
| **Reuse** | `CAP-08` kunjungan, `CAP-09` identitas pasien dan dokter. Laboratorium **tidak menulis** ke tabel kunjungan maupun tabel pasien |
| **Cakupan** | `GET /patient-search`, `POST /walk-in`, `POST /external-referral`. Ketiganya meneruskan isian ke Registrasi, menunggu jawabannya, lalu mengembalikan penunjuk kunjungan |
| **Dependency** | `BE-EXT-02`, `BE-EXT-03` |
| **Acceptance criteria** | `AC-44`, `AC-45`, `AC-46`, `AC-50` |
| **Verifikasi** | Uji integrasi: pendaftaran datang langsung membentuk kunjungan ber-`IsWalkIn` benar; rujukan luar menyimpan penunjuk instansi, penunjuk dokter, dan nomor surat rujukan. **Uji unit `AC-45`: telusuri seluruh kode Laboratorium, pastikan nol penulisan ke tabel kunjungan maupun tabel pasien.** Jalur gagal: mengetik nama instansi perujuk sebagai teks bebas ditolak `422` `VAL-43` |
| **Risiko/pemilik** | **Tinggi.** Ini titik yang paling mudah dilanggar — batas kewenangan menggoda untuk ditembus demi kemudahan implementasi. `AC-45` adalah penjaganya. Pemilik: Laboratorium |
| **DoD** | Tiga endpoint tersedia, `AC-45` terbukti lewat uji unit, idempotensi terbukti, penolakan Registrasi diteruskan tanpa menyimpan data setengah jadi |

### `BE-LAB-09` — Entity pemeriksaan terpesan

> **Status: `SELESAI` — 2026-09-03.** Seluruh butir DoD terpenuhi. Entity bernama
> `LabExamination` — bukan `TrxLabExamination` — beserta configuration di folder submodul,
> DbSet, dan migration `20260903071535_AddLabExamination`. Migration **terbukti jalan dua
> arah** terhadap `QuilvianNewDevYoga`: `Up`, lalu `Down`, lalu `Up` kembali. Checker QBE
> `PASS` tanpa satu pun violation. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-09.md`](../task/report/backend/BE-LAB-09.md).
>
> **Yang perlu diketahui sebelum `BE-LAB-16` dikerjakan.** Keenam kolom yang menurut kamus data
> harus pindah dari `TrxLabSpecimen` **belum dipindahkan** — pemindahannya milik `BE-LAB-11`
> yang masih `BLOCKED` oleh `LAB-OPEN-012`. Selama itu, `ProcedureId` dan salinan tarif ada di
> dua tempat sekaligus. Risikonya belum aktif karena belum ada kode yang menulis ke
> `LabExamination`, tetapi ia menjadi aktif begitu `BE-LAB-16` dibangun mendahului `BE-LAB-11`.
>
> **Satu selisih dokumen ditemukan.** `erd/data-dictionary.md` bagian 4 menyatakan
> `TrxLabTransitionHistory` bertambah kolom `LabExaminationId`, sementara bagian 8.3 roadmap ini
> menyatakan tabel itu dipakai apa adanya tanpa pekerjaan struktur. Task mengikuti roadmap;
> penyelarasan kedua dokumen menjadi utang pemilik blueprint.

| Butir | Isi |
|---|---|
| **Outcome** | Pemeriksaan terpesan menjadi satuan tersendiri, terpisah dari wadah fisik yang menopangnya |
| **Requirement/decision** | `FR-02.1`, `LAB-DEC-024`, `LAB-DEC-026` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Examination; `02-backend-architecture.md` bagian 4.3 |
| **Reuse** | `CAP-02` `Extend`. Menunjuk `LabOrder`, `TrxLabSpecimen`, dan `MstProcedure` |
| **Cakupan** | Entity `LabExamination` beserta configuration, DbSet, dan migration. Memuat salinan tarif, penanda kesegeraan, dan penanda duplo |
| **Dependency** | `BE-LAB-01` |
| **Acceptance criteria** | `AC-35`, `AC-40` |
| **Verifikasi** | Uji integrasi: satu wadah menopang dua pemeriksaan, keduanya tersimpan sebagai baris tersendiri dengan salinan tarifnya masing-masing |
| **Risiko/pemilik** | Sedang. Namanya **wajib** `LabExamination`, bukan `TrxLabExamination` — `QBE-NAM-001` melarang `Trx*` untuk kode baru, dan rancangan revision 1 sempat keliru di sini sebelum dikoreksi. Pemilik: Laboratorium |
| **DoD** | Entity ada dengan nama benar, configuration berada di folder submodul, migration jalan dua arah, checker QBE lolos |

### `BE-LAB-16` — Endpoint pemeriksaan terpesan

> **Status: `SELESAI` — 2026-09-03.** Empat endpoint tersedia dengan route, verb, dan
> `[AccessPermission]` yang cocok satu per satu dengan `LAB-API-v1` r3. Task ini **tidak
> menyentuh schema**, sehingga tanpa migration. Laporan lengkap:
> [`task/report/backend/BE-LAB-16.md`](../task/report/backend/BE-LAB-16.md).
>
> **Kartu ini pernah keliru, dan sudah diselaraskan 2026-09-03.** Butir Verifikasi dan DoD-nya
> semula menyebut `VAL-05` dan `VAL-07`, padahal bagian 8.2 dokumen ini menempatkan `VAL-05` ..
> `VAL-16` pada `BE-LAB-12` dan `VAL-17` .. `VAL-20` pada `BE-LAB-16`. Keduanya kini berbunyi
> `VAL-17` sampai `VAL-20`, sesuai bagian 8.2. Alasannya: `VAL-05` — *wadah tanpa satu pun
> pemeriksaan* — melekat pada endpoint perencanaan wadah yang **tidak dimiliki** task ini,
> sehingga tidak pernah dapat ditegakkan dari sini. Inti `VAL-07` — larangan jenis pemeriksaan
> yang sama dua kali pada satu wadah — tetap ditegakkan, karena jalur tambah pemeriksaan memang
> dapat melanggarnya; ia disebut apa adanya pada Verifikasi tanpa mengklaim nomor aturan milik
> `BE-LAB-12`.

> **Kenapa nomornya melompat.** Task ini ditemukan 2026-09-02 lewat audit cakupan endpoint,
> setelah `BE-LAB-01` sampai `BE-LAB-15` sudah bernomor. Nomor task adalah identitas tetap, bukan
> urutan kerja — jadi ia diberi nomor berikutnya dan diletakkan pada gelombang yang benar.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas dapat melihat pemeriksaan apa saja yang ada pada satu pesanan dan pada satu wadah, menambah pemeriksaan terpesan, dan membatalkan satu pemeriksaan tanpa menyentuh yang lain |
| **Requirement/decision** | `FR-02.1`, `FR-02.2`, `LAB-DEC-024`, `LAB-DEC-026` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Examination, base `api/v1/health-services/laboratory-management/lab-examinations` |
| **Reuse** | `CAP-02` `Extend`; `CAP-13` kewenangan per aksi; `CAP-17` `Version` untuk konkurensi |
| **Cakupan** | Empat endpoint: `GET /by-order/{labOrderId}`, `GET /by-specimen/{specimenId}`, `POST /by-order/{labOrderId}`, `POST /{id}/cancel`. Hak akses `LabExamination : Read` dan `: Create` dan `: Update` |
| **Dependency** | `BE-LAB-09` |
| **Acceptance criteria** | `AC-35`, `AC-36` |
| **Verifikasi** | Uji integrasi: menambah dua pemeriksaan pada satu wadah menghasilkan dua baris yang dapat dibaca lewat `GET /by-specimen/{specimenId}` dengan satu barcode yang sama. Jalur gagal: jenis pemeriksaan bukan laboratorium ditolak `422` `VAL-17`; wadah yang sudah dinyatakan layak atau ditolak menolak pemeriksaan baru `409` `VAL-18`; membatalkan pemeriksaan yang sudah gugur bersama wadahnya ditolak `409` `VAL-19`; tarif yang belum diatur ditolak `422` `VAL-20`. Ditambah larangan jenis pemeriksaan yang sama dua kali pada satu wadah, ditolak `409` |
| **Risiko/pemilik** | Sedang. `POST /{id}/cancel` membatalkan **satu** pemeriksaan dan **tidak** boleh disalahartikan sebagai penolakan wadah — penolakan wadah menggugurkan seluruh isinya dan ditangani `BE-LAB-12`. Mencampur keduanya melanggar `VAL-13`. Pemilik: Laboratorium |
| **DoD** | Empat endpoint tersedia dan terdokumentasi Swagger, `VAL-17` sampai `VAL-20` terbukti, pembatalan satu pemeriksaan tidak mengubah status pemeriksaan lain pada wadah yang sama |

### `BE-LAB-10` — Penanda cito dan duplo per pemeriksaan

> **Status: `SELESAI` — 2026-09-04.** Kedua endpoint tersedia, `VAL-03` dan `VAL-04` terbukti,
> dan setiap penandaan menghasilkan satu baris riwayat berlingkup `LabExamination`. Laporan
> lengkap: [`task/report/backend/BE-LAB-10.md`](../task/report/backend/BE-LAB-10.md).
>
> **Satu pertentangan dokumen diselesaikan.** Riwayat berlingkup `LabExamination` tidak dapat
> ditulis tanpa kolom penunjuknya. `erd/data-dictionary.md` bagian 4 dan bagian 6 roadmap ini
> sama-sama menuntut `LabTransitionHistory` bertambah `LabExaminationId`, sementara bagian 8.3
> menyatakan tabel itu tanpa pekerjaan struktur. Pertentangan itu sudah dicatat terbuka sejak
> `BE-LAB-09`. Yang dipakai adalah kamus data dan bagian 6; bagian 8.3 diperbaiki mengikutinya,
> dan kolomnya ditambahkan lewat migration aditif `AddLabExaminationIdToLabTransitionHistory`.
>
> **`AC-40` dijaga dua arah.** Selain membuktikan penanda duplo hanya mengenai baris yang
> ditandai, ada satu uji yang membuktikan grup `Lab Order` **tidak memiliki** endpoint
> kesegeraan sama sekali — endpoint yang dibatalkan `LAB-DEC-026` mudah dipasang kembali oleh
> siapa pun yang mengira ia hilang karena kelupaan.

| Butir | Isi |
|---|---|
| **Outcome** | Kesegeraan melekat pada **pemeriksaan**, bukan pada pesanan, sehingga satu pesanan dapat memuat Kalium cito dan Kolesterol biasa sekaligus |
| **Requirement/decision** | `FR-01.1` .. `FR-01.4`, `LAB-DEC-013`, `LAB-DEC-026` |
| **Kontrak** | `LAB-API-v1` r3 — `PUT /lab-examinations/{id}/urgency` dan `PUT /lab-examinations/{id}/duplo` |
| **Reuse** | `CAP-04` riwayat perpindahan status, `CAP-15` identitas pelaku |
| **Cakupan** | Dua endpoint. `LabExaminationResponse` memuat `urgency`, `urgencyMarkedAt`, `urgencyMarkedByUserName`, dan `isDuplo` |
| **Dependency** | `BE-LAB-09` |
| **Acceptance criteria** | `AC-18`, `AC-39`, `AC-40` |
| **Verifikasi** | Uji integrasi: penandaan menyimpan waktu dan pelaku serta menerbitkan satu baris riwayat; mengembalikan menjadi biasa menambah satu baris riwayat lagi. Jalur gagal: **dokter lain menandai cito pesanan yang bukan miliknya ditolak `403` `VAL-03`**; menandai pesanan berstatus `Completed` ditolak `409` `VAL-04`. `AC-40` membuktikan **tidak ada** endpoint kesegeraan pada tingkat pesanan |
| **Risiko/pemilik** | Sedang. `PUT /lab-orders/{id}/urgency` dari kontrak revision 1 **dibatalkan** oleh `LAB-DEC-026`; memasangnya kembali melanggar keputusan itu. Pemilik: Laboratorium |
| **DoD** | Dua endpoint tersedia **(terpenuhi)**, `VAL-03` dan `VAL-04` terbukti **(terpenuhi)**, `AC-40` terbukti **(terpenuhi)**, riwayat terbentuk pada setiap penandaan **(terpenuhi)** |

---

## 5. Task Gelombang `MVP-2`

### `BE-LAB-11` — Migration pemisahan wadah dan pemeriksaan

> **Status: `SELESAI` — 2026-09-04.** Keenam kolom lepas dari `LabSpecimen` dan utuh pada
> `LabExamination`. Migration `SplitLabSpecimenIntoExamination` **dijalankan dua arah** terhadap
> `QuilvianNewDevYoga` atas instruksi pemilik modul — maju, mundur, lalu maju lagi — dan database
> ditinggalkan pada keadaan target. Eksekusi ke lingkungan di luar dev pemilik tetap wewenang
> terpisah. Laporan lengkap:
> [`task/report/backend/BE-LAB-11.md`](../task/report/backend/BE-LAB-11.md).
>
> **Kode ternyata masih membacanya di lima tempat.** Laporan `BE-LAB-13` menyatakan tidak ada
> lagi yang membaca keenam kolom itu. Itu benar untuk **muatan fakta**, tetapi tidak untuk
> selebihnya: `CreateSpecimenAsync` masih menuliskannya, pengambilan ulang masih membaca
> `ProcedureId` wadah, dan `GetByOrderAsync` beserta `MapResponse` masih memproyeksikannya ke
> jawaban API. Kelimanya dilepas pada task ini.
>
> **Prasyarat mutlaknya ditulis sebagai kode, dan penjaganya sekaligus menjadi alat ukur.**
> Migration diawali penjaga yang menolak berjalan bila tabel `LabSpecimen` masih memuat baris.
> Penjaga itu lolos **dua kali** pada dev pemilik, sehingga jawaban `0` atas `LAB-OPEN-012`
> terverifikasi ulang oleh mesin, bukan oleh ingatan. Pada basis data yang masih berisi ia
> berhenti **sebelum** satu kolom pun dihapus.
>
> **Penahannya dicabut 2026-09-03, dan risikonya ikut runtuh.** `LAB-OPEN-012` menanyakan satu
> angka: berapa baris wadah yang sudah terisi. Pemilik modul menjalankan
> `SELECT COUNT(*) FROM public."TrxLabSpecimen"` pada `QuilvianNewDevYoga` dan hasilnya **0**.
> Dugaan blueprint terbukti — tidak ada data yang perlu dipindahkan, sehingga seluruh kerumitan
> pemindahan gugur dan yang tersisa hanya migration penghapusan kolom biasa.
>
> **Yang belum tertutup.** `QuilvianNewDevYoga` adalah basis data **pengembangan** pemilik
> modul, bukan produksi. Bila produksi adalah instance lain, angkanya perlu diambil di sana
> sebelum migration ini dijalankan ke lingkungan tersebut. Wewenang menjalankan migration di
> luar dev pemilik tetap terpisah.
>
> **Namanya sudah berubah.** Sejak `BE-LAB-19`, tabelnya bernama `LabSpecimen`. Kolom yang akan
> dihapus tetap keenam kolom yang sama.

| Butir | Isi |
|---|---|
| **Outcome** | Salinan tarif dan penunjuk pemeriksaan berpindah dari wadah ke baris pemeriksaan, tanpa memutus tautan tagihan yang sudah ada |
| **Requirement/decision** | `FR-02.4`, `FR-02.6`, `LAB-DEC-024` |
| **Kontrak** | `erd/data-dictionary.md`; `02-backend-architecture.md` bagian 6 |
| **Reuse** | `CAP-10` — pola salinan tarif yang sudah benar tinggal dipindahkan satuannya |
| **Cakupan** | Migration menghapus `ProcedureId`, `ProcedureCodeSnapshot`, `ProcedureNameSnapshot`, `TariffId`, `TariffCodeSnapshot`, dan `UnitPriceSnapshot` dari `LabSpecimen` — nama tabelnya sejak `BE-LAB-19` — setelah memindahkan isinya ke `LabExamination`. Termasuk melepas relasi ke `MstProcedure` beserta index-nya, dan melepas empat ruas dari `LabSpecimenResponse` |
| **Dependency** | `BE-LAB-09`. **`LAB-OPEN-012` wajib dijawab lebih dulu** |
| **Acceptance criteria** | `AC-35`, `AC-38` |
| **Verifikasi** | Perhitungan baris sebelum dan sesudah wajib cocok; tidak ada fakta kelayakan tagih yang kehilangan sumbernya |
| **Risiko/pemilik** | **Sedang.** Ini satu-satunya perubahan struktural yang menghapus kolom berisi data, dan jumlah baris di produksi masih belum diketahui. Sejak 2026-09-04 risiko itu tidak lagi bergantung pada ketelitian pelaksana: migration menolak berjalan pada tabel yang masih berisi. Pemilik eksekusi: pemilik repository backend atau DBA |
| **DoD** | Jumlah baris produksi diketahui **(belum — ditegakkan penjaga migration sebagai gantinya)**, rencana pemindahan disusun sesuai angka itu **(terpenuhi)**, migration jalan dua arah **(terbukti pada tingkat skrip; eksekusi belum)**, tidak ada tautan tagihan yang putus **(terpenuhi)** |

### `BE-LAB-12` — Endpoint wadah: rencana, layak, tolak

> **Status: `SELESAI` — 2026-09-03.** Ketiga endpoint berperilaku baru, dan `VAL-05` sampai
> `VAL-15` masing-masing punya ujinya. Task ini **tidak menyentuh schema**, sehingga tanpa
> migration. Laporan lengkap:
> [`task/report/backend/BE-LAB-12.md`](../task/report/backend/BE-LAB-12.md).
>
> **Urutan dibalik terhadap yang tertulis.** Kartu ini menyebut dependency `BE-LAB-11`, tetapi
> keenam kolom yang hendak dihapus `BE-LAB-11` masih dipakai `LabSpecimenService` di delapan
> tempat — termasuk muatan fakta tagihan. Menghapusnya lebih dulu akan mematahkan build
> sekaligus jalur tagihan. Karena itu `BE-LAB-12` dikerjakan lebih dulu supaya kode berhenti
> memakai kolom itu, dan `BE-LAB-11` menyusul menghapus kolom yang sudah mati. Setiap langkah
> tetap dapat dibangun dan diuji sendiri.
>
> **`VAL-09` ditulis sebagai kode.** Aturan empat mata pada tingkat wadah ditegakkan di dalam
> service, bukan lewat konfigurasi permission — `CAP-16` sudah membuktikan
> `AccessPermissionService.HasAccessAsync` tidak pernah membandingkan pelaku sebelumnya.
>
> **Kode status berubah.** Sebelumnya seluruh pelanggaran menjadi `400`. Kini mengikuti matriks:
> `422` untuk pelanggaran isi, `409` untuk bentrokan keadaan, `403` untuk `VAL-09`.
>
> **Yang belum: penerbitan fakta per pemeriksaan.** Penetapan layak masih menerbitkan satu fakta
> per wadah. Memecahnya menjadi satu fakta per pemeriksaan adalah cakupan `BE-LAB-13`.

| Butir | Isi |
|---|---|
| **Outcome** | Keputusan layak atau tolak diambil atas **wadah**, dan menolak wadah menggugurkan seluruh pemeriksaan yang ditopangnya |
| **Requirement/decision** | `FR-02.1` .. `FR-02.3`, `FR-02.5`, `LAB-DEC-024` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Specimen — **breaking**; `LAB-STATE-v1` r2 |
| **Reuse** | `CAP-02` `Ready to reuse` sebagai dasar, `CAP-17` `Version` untuk konkurensi |
| **Cakupan** | Tiga endpoint berubah bentuk: `POST /by-order/{labOrderId}`, `POST /{id}/accept`, `POST /{id}/reject`. Sembilan endpoint sampel lainnya tetap apa adanya |
| **Dependency** | `BE-LAB-11` |
| **Acceptance criteria** | `AC-35`, `AC-36`, `AC-37`, `AC-38` |
| **Verifikasi** | Uji integrasi: menolak wadah dua pemeriksaan menjadikan **kedua** pemeriksaan `Voided` dan tidak menerbitkan fakta apa pun; ambil ulang membentuk wadah baru yang menampung seluruh pemeriksaan wadah lama. Jalur gagal: **menolak satu pemeriksaan saja pada wadah berisi dua ditolak `422` `VAL-13`**; merencanakan wadah tanpa pemeriksaan ditolak `422` `VAL-05`; jenis pemeriksaan sama dua kali pada satu wadah ditolak `422` `VAL-07`; menyatakan layak wadah yang belum pernah diterima ditolak `409` `VAL-08`; ambil ulang tanpa mengisi sebab ditolak `422` `VAL-14` |
| **Risiko/pemilik** | **Tinggi**, karena dua hal. **(a)** Perubahan ini `breaking` — bentuk permintaan dan jawaban ketiga endpoint berubah, sehingga pemakai lama wajib diidentifikasi lebih dulu. **(b)** `VAL-09` mensyaratkan penolakan bila petugas yang menyatakan wadah layak adalah orang yang sama dengan yang mengambil sampelnya. Itu aturan **empat mata pada tingkat wadah**, dan `CAP-16` sudah membuktikan sistem permission tidak dapat menegakkannya — `AccessPermissionService.HasAccessAsync` tidak pernah membandingkan pelaku sebelumnya. Aturan ini wajib ditulis di dalam service. Pemilik: Laboratorium |
| **DoD** | Tiga endpoint berperilaku baru, `VAL-05`, `VAL-07`, `VAL-08`, `VAL-13`, dan `VAL-14` terbukti, sembilan endpoint lain tidak berubah perilakunya, dampak breaking tercatat pada `contracts/api-contract.md` bagian 3 |

### `BE-LAB-13` — Fakta kelayakan tagih per pemeriksaan

> **Status: `SELESAI` — 2026-09-03, ditutup 2026-09-04.** Fakta kini terbit satu per
> pemeriksaan, dan idempotensinya terbukti. Keempat butir DoD terpenuhi. Dua di antaranya
> sempat dilaporkan terhalang `QUILVIAN_BILLING_TEST_DB`; **laporan itu keliru** —
> `LaboratoryAuthorityTests` tidak memakai database sama sekali, dan yang menghalanginya adalah
> project ujinya yang tidak dapat dikompilasi sesudah tipe kembalian berubah. Sesudah sebelas
> baris diperbaiki, uji itu lulus 18 dari 18. Laporan lengkap:
> [`task/report/backend/BE-LAB-13.md`](../task/report/backend/BE-LAB-13.md).
>
> **Dependency melingkar diselesaikan.** Kartu ini menyebut dependency `BE-LAB-11`, sementara
> `BE-LAB-11` tidak dapat menghapus keenam kolom selama muatan fakta masih membacanya. Keduanya
> saling menunggu. Urutan yang dipakai: **pembaca dulu, schema terakhir** — `BE-LAB-13`
> memindahkan sumber muatan ke `LabExamination`, lalu `BE-LAB-11` menghapus kolom yang sudah
> tidak dibaca siapa pun. Penyelarasan kedua kartu menjadi utang pemilik blueprint.
>
> **Yang berubah hanya satuannya.** `SourceItemId` menunjuk `LabExamination.Id`, bukan
> `LabSpecimen.Id`. Producer, enum, dan jalur dispatch tidak disentuh sama sekali — sesuai
> `CAP-11` yang menyatakan seluruhnya `Ready to reuse`.

| Butir | Isi |
|---|---|
| **Outcome** | Satu wadah yang dinyatakan layak menerbitkan fakta sebanyak pemeriksaan yang ditopangnya, masing-masing dengan salinan tarifnya sendiri |
| **Requirement/decision** | `FR-05.1` .. `FR-05.4`, `LAB-INH-013` |
| **Kontrak** | `LAB-INT-v1` r3 `INT-01` |
| **Reuse** | `CAP-11` `Ready to reuse` — `ClinicalMilestoneFactProducer`, `EmitChargeEligibilityAsync`, `EmitClinicalCancellationAsync`, dan enum `ClinicalMilestoneKind` seluruhnya sudah terpasang, terhubung, dan teruji. Hanya **satuannya** yang berubah |
| **Cakupan** | Penyesuaian pemanggilan agar `SourceItemId` menunjuk identitas pemeriksaan, bukan wadah |
| **Dependency** | `BE-LAB-11`, `BE-LAB-12` |
| **Acceptance criteria** | `AC-12`, `AC-13`, `AC-37` |
| **Verifikasi** | Uji integrasi: wadah dua pemeriksaan bertarif Rp150.000 dan Rp120.000 menerbitkan dua fakta dengan salinan tarif masing-masing, total rujukan Rp270.000; menekan tombol layak dua kali tetap menghasilkan dua fakta, bukan empat; wadah ditolak tidak menerbitkan fakta apa pun; waktu fakta sama dengan waktu perpindahan ke `Accepted`. **Uji unit `AC-13`: telusuri seluruh model dan service Laboratorium, pastikan nol properti dan nol method finansial** |
| **Risiko/pemilik** | Sedang. `CAP-12` sudah menjaga `AC-13` lewat pengujian otomatis yang ada di `LaboratoryAuthorityTests.cs`; pengujian itu **wajib tetap hijau** setelah perubahan ini. Pemilik: Laboratorium |
| **DoD** | Fakta terbit per pemeriksaan, idempotensi terbukti, `LaboratoryAuthorityTests.cs` tetap hijau, `AC-13` terbukti |

---

## 6. Task Gelombang `MVP-3`

### `BE-LAB-14` — Daftar kerja dan pemantauan keterlambatan cito

> **Status: `SELESAI` — 2026-09-04.** Kedua endpoint tersedia, urutan cito terbukti, dan
> keterlambatan terbukti pada kedua jalur. **Tidak ada tabel daftar kerja yang dibuat**, dan ada
> uji yang menjaganya tetap begitu. Laporan lengkap:
> [`task/report/backend/BE-LAB-14.md`](../task/report/backend/BE-LAB-14.md).
>
> **Satu turunan dicatat.** `LabValueBound` dipecah menurut jenis kelamin dan kelompok umur untuk
> keperluan batas nilai, sementara batas waktu cito adalah janji layanan yang tidak bergantung
> pada keduanya. Blueprint tidak menyebut baris mana yang berlaku. Yang dipakai adalah baris umum
> — `All` tanpa kelompok umur — dan bila baris itu tidak mengisinya, nilai terkecil di antara
> baris aktif lainnya. Menegaskannya adalah utang pemilik blueprint.
>
> **`AC-17` menutup sisa `FR-01.4`.** Kolom `CitoTurnaroundMinutes` sudah ada sejak `BE-LAB-02`,
> tetapi belum pernah dipakai menghitung apa pun. Sejak task ini ia benar-benar menentukan.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat pekerjaan yang belum selesai dengan cito di urutan atas, dan kepala instalasi melihat pesanan cito yang melewati batas waktunya |
| **Requirement/decision** | `FR-04.1` .. `FR-04.4`, `LAB-DEC-013` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Worklist |
| **Reuse** | Diturunkan dari data yang sudah ada. **Tidak ada tabel daftar kerja** (`FR-04.4`) |
| **Cakupan** | `GET /pending` dan `GET /cito-overdue`. Keterlambatan dihitung sejak wadah dinyatakan layak |
| **Dependency** | `BE-LAB-10`, `BE-LAB-12`, dan batas waktu cito dari `BE-LAB-02` |
| **Acceptance criteria** | `AC-10`, `AC-17`, `AC-39` |
| **Verifikasi** | Uji integrasi: 14 pesanan biasa pukul 10.00 dan satu cito pukul 10.05 — yang cito berada di urutan pertama; dua pesanan cito berbeda waktu masuk sama-sama di atas yang biasa, di antara keduanya urut menurut waktu masuk. Kalium cito berbatas 60 menit, wadah layak pukul 09.00, belum dirilis sampai 10.20 → muncul di daftar pantau dengan kelebihan 20 menit; bila selesai pukul 09.45 → **tidak** muncul. `AC-39`: pada satu pesanan berisi Kalium cito dan Kolesterol biasa, hanya Kalium naik ke urutan atas |
| **Risiko/pemilik** | Sedang. Godaan terbesarnya menyimpan daftar kerja sebagai tabel demi kecepatan — `FR-04.4` melarangnya. Pemilik: Laboratorium |
| **DoD** | Dua endpoint tersedia **(terpenuhi)**, urutan cito terbukti **(terpenuhi)**, perhitungan keterlambatan terbukti pada kedua jalur **(terpenuhi)**, tidak ada tabel daftar kerja yang dibuat **(terpenuhi, beserta ujinya)** |

### `BE-LAB-15` — Monitoring tiga disiplin

> **Status: `SELESAI` — 2026-09-04.** Ketiga endpoint tersedia beserta
> `GET /lab-orders/by-discipline/{discipline}`, dan `AC-41` serta `AC-42` terbukti. Laporan
> lengkap: [`task/report/backend/BE-LAB-15.md`](../task/report/backend/BE-LAB-15.md).
>
> **Tiga jalur, satu perilaku.** Yang tiga adalah jalurnya di controller; penyaring, proyeksi,
> dan pengurutannya ditulis satu kali dan dipakai bertiga. Dengan begitu "penyaring identik"
> pada DoD benar-benar identik, bukan tiga salinan yang lambat laun menyimpang.
>
> **Disiplin bukan penyaring.** `LabMonitoringQuery` sengaja **tidak** memiliki ruas disiplin —
> ia ditentukan jalur yang dipanggil. Ada uji yang menjaganya, karena begitu disiplin menjadi
> ruas biasa, tiga menu terpisah kehilangan alasan keberadaannya.
>
> **Satu ruas kontrak tidak dapat dipenuhi.** Penyaring "nomor pesanan" menuntut kolom yang
> tidak ada: `LabOrder` tidak memiliki nomor pesanan sama sekali. Yang tersedia dan dipakai
> adalah nomor kunjungan. Menambah nomor pesanan adalah perubahan kontrak dan schema tersendiri.

| Butir | Isi |
|---|---|
| **Outcome** | Tiga daftar pantau sejajar — Patologi Klinik, Patologi Anatomi, Mikrobiologi — masing-masing sebagai jalur tersendiri |
| **Requirement/decision** | `FR-10.1` .. `FR-10.3`, `LAB-DEC-025` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Monitoring, ditambah `GET /lab-orders/by-discipline/{discipline}` |
| **Reuse** | `CAP-01`, `CAP-08`. Seluruhnya diturunkan dari `LabOrder.Discipline` |
| **Cakupan** | Tiga endpoint monitoring — `GET /clinical-pathology`, `GET /anatomic-pathology`, `GET /microbiology` — ditambah `GET /lab-orders/by-discipline/{discipline}`. Seluruhnya memakai penyaring yang sama: pasien, nomor rekam medis, nomor pesanan, periode, jenis kunjungan, unit atau ruangan, penjamin, status pesanan, status wadah, dan penanda cito |
| **Dependency** | `BE-LAB-01`, `BE-LAB-14` |
| **Acceptance criteria** | `AC-41`, `AC-42`, `AC-19` |
| **Verifikasi** | Uji integrasi: ketiga daftar dibuka dengan data campuran, masing-masing hanya menampilkan pesanan berdisiplin sesuai jalurnya. **Uji unit `AC-42`: telusuri seluruh endpoint dan tabel Laboratorium, pastikan tidak ada satu pun yang melayani Bank Darah** |
| **Risiko/pemilik** | Rendah. Tiga jalur terpisah adalah keputusan sadar, bukan duplikasi — bukti lapangan menunjukkan laboratorium memakai tiga daftar sejajar sebagai tiga menu berbeda karena petugasnya pun berbeda. Pemilik: Laboratorium |
| **DoD** | Tiga endpoint tersedia dengan penyaring identik **(terpenuhi)**, `AC-41` **(terpenuhi)** dan `AC-42` **(terpenuhi, sekaligus `AC-19`)** |

---

## 6b. Task Gelombang `MVP-5a` — Penerimaan Sampling/Specimen

Ditambahkan 2026-09-14. Menurunkan `EPIC-LAB-11` `FR-11.1` sampai `FR-11.8` dari
`04-prd-to-mvp.md` revision 4 bagian 16.

> **`FR-11.9` dan `FR-11.10` tidak punya task di sini.** Keduanya berstatus `OPEN DECISION`,
> tertahan `LAB-COORD-006` dan `LAB-COORD-007` yang diajukan sebagai `LAB-REQ-005`. Kontrak PRD
> melarang epic berstatus itu masuk gelombang pengiriman mana pun, sehingga keduanya **tidak
> diberi ID task** — bukan diberi ID lalu ditandai `BLOCKED`. ID task yang sudah ada cenderung
> ikut masuk rencana kapasitas walaupun bertanda tertahan.

**Gerbang prefix sudah terbuka.** `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 21 mencatat
`LaboratoryManagement / Laboratory` berprefix `Lab` dan berlifecycle `ACTIVE` sejak 2026-09-02.
`QBE-MOD-002` **tidak** menahan pembuatan entity `Lab*` maupun migration modul ini.

### Grafik urutan dependency — `MVP-5a`

```text
{DATA-MST-MEASUREMENT} ─┐
                        ├──> BE-LAB-21 ─┬──> BE-LAB-22
BE-LAB-20 ✅ ───────────┘               │
                                        └──> BE-LAB-25

BE-LAB-23 ⛔ (dibatalkan)

BE-LAB-24 ✅
```

Legenda:

- `{DATA-MST-MEASUREMENT}` — gerbang **data**, bukan gerbang kode: lima baris `MstMeasurement`
  ber-`IsForLaboratory` yang diisi Master Data. Ia menahan **verifikasi** volume pada
  `BE-LAB-21`, bukan penulisan kodenya. Tidak diberi nomor gelombang.
- `BE-LAB-23` ⛔ **dibatalkan** `LAB-DEC-050`; pekerjaannya sudah tidak ada. `BE-LAB-24` berdiri sendiri dan **terbuka kembali** setelah `LAB-DEC-049` mempersempit cakupannya.

| Gelombang eksekusi | Task | Kenapa di sini |
|---:|---|---|
| 1 | `BE-LAB-20` ✅, `BE-LAB-23` ⛔ dibatalkan, `BE-LAB-24` ✅ | Ketiganya tanpa prasyarat. `BE-LAB-23` **dibatalkan** `LAB-DEC-050`; `BE-LAB-24` terbuka kembali setelah `LAB-DEC-049` dan tinggal menulis penjaga jalur tambah |
| 2 | `BE-LAB-21` ✅ | Memerlukan tabel jenis specimen dari `BE-LAB-20`. **Selesai 2026-09-15**; migration diterapkan ke `QuilvianNewDevYoga`, `T-M2` dan `T-M4` terbukti |
| 3 | `BE-LAB-22` ◐, `BE-LAB-25` ✅ | `BE-LAB-22` menyerialkan migration pada tabel yang sama — **selesai sebagian 2026-09-15**, `VAL-59` tertahan kontrak. `BE-LAB-25` memerlukan kolom keterangan beserta datanya, dan kolomnya sudah ada pada source sejak `BE-LAB-21` |

**Tidak ada siklus.** Setiap task muncul tepat satu kali, dan jumlah pasangan prasyarat→task
pada grafik sama dengan isi kolom **Dependency** pada keenam task di bawah.

> **Batas yang dilaporkan apa adanya.** Grafik di atas mencakup **`MVP-5a` saja**. Gelombang
> `MVP-0` sampai `MVP-3` ditulis sebelum grafik urutan dependency menjadi kewajiban, dan
> roadmap ini tidak memilikinya untuk kesembilan belas task lamanya. Menurunkan grafik itu
> sekarang berarti menyimpulkan ulang dependency sembilan belas task dari ingatan dokumen —
> pekerjaan tersendiri yang berisiko keliru, dan berada di luar cakupan amandemen ini.
> Dicatat sebagai gap, bukan dikerjakan diam-diam.

### `BE-LAB-20` ✅ — Data induk jenis specimen

> **Status: ✅ `SELESAI` — 2026-09-14.** Source, kedua migration, dan eksekusi database selesai; `dotnet build
> -p:RunAnalyzers=False` **0 Error, 0 Warning**, tanpa satu pun warning dari berkas baru task
> ini. Delapan endpoint berdiri — tujuh dari `r7` dikurangi `GET /other-usage` yang ditunda ke
> `BE-LAB-25` karena membaca kolom milik `BE-LAB-21`, ditambah `GET /filters/metadata` dan
> `GET /summary` sebagai permukaan baseline master data.
>
> **Eksekusi database selesai 2026-09-14** atas wewenang pemilik modul yang menyebut targetnya
> secara tegas: `QuilvianNewDevYoga` di `160.22.250.77`. Terbukti terhadap database: **7 baris
> baseline** terisi, kedua index unik parsial terbaca dari `pg_indexes` beserta filternya,
> **`T-M3`** dan **`VAL-61`** ditolak `23505` pada constraint yang benar, dan **jalur `Down`
> lalu `Up` lagi** dibuktikan dengan verifikasi ulang yang tetap lulus. Nol baris uji
> tertinggal.
>
> **Dua butir tetap belum dibuktikan runtime, dan dicatat apa adanya:** `T-M4` menunggu foreign
> key yang baru dibuat `BE-LAB-21`, dan `VAL-63` adalah aturan tingkat service yang terverifikasi
> lewat source. `AC-58` terpenuhi sebagian — penolakan teks bebas saat mencatat wadah adalah
> cakupan `BE-LAB-21`; `AC-60` cakupan `BE-LAB-25`.
>
> Kontrak sudah dinaikkan ke **`r8`** mencatat dua endpoint baseline yang ditambahkan.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-20.md`](../task/report/backend/BE-LAB-20.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ `SELESAI` — 2026-09-14. Migration diterapkan ke `QuilvianNewDevYoga`; `T-M3`, `VAL-61`, dan jalur `Down` terbukti |
| **Outcome** | Kepala instalasi dapat melihat dan mengelola daftar jenis specimen; petugas penerimaan dapat memilih dari daftar itu |
| **Requirement/decision** | `FR-11.1`, `LAB-DEC-040`, BR-35 |
| **Kontrak** | `LAB-API-v1` `r7` grup Lab Specimen Type; `LAB-VAL-v1` `r4` `VAL-61`..`VAL-63`; `LAB-PERM-v1` rev 4 resource `LabSpecimenType` |
| **Reuse** | `Missing`. Pola mengikuti `MstLabRejectionReason` yang sudah ada — tabel data induk beserta enam endkoint kelola dan pilihan |
| **Cakupan** | Entity `LabSpecimenType` di `Areas/HealthServices/LaboratoryManagement/Models/`, configuration di `Repositories/Configurations/HealthServices/LaboratoryManagement/`, DbSet, migration tabel, migration seed tujuh baris, service, controller, DTO |
| **Dependency** | — |
| **Acceptance criteria** | `AC-58`, `AC-60` |
| **Verifikasi** | QBE preflight dan conformance; review diff/scope; `dotnet restore` dan `dotnet build`; verifikasi kontrak API terhadap `r7`; verifikasi proses bisnis: tujuh baris terisi, `Lainnya` ada dan aktif, baris `Lainnya` kedua ditolak `VAL-62`, menonaktifkan satu-satunya `Lainnya` ditolak `VAL-63` |
| **Risiko/pemilik** | Rendah. Tabel baru tanpa yang menunjuk padanya. **Prefix `Lab`, bukan `Mst`** — memakai `Mst` melanggar baris riwayat registry 2026-09-02 dan akan dilaporkan checker. Pemilik: Laboratorium |
| **DoD** | Tabel berdiri beserta unique parsial `Lainnya`; tujuh baris terisi; ketujuh endpoint menjawab sesuai `r7`; `VAL-61`..`VAL-63` menolak dengan pesan yang tertulis di matriks; migration jalan maju dan mundur; tidak ada endpoint lama yang berubah perilakunya |

**Kenapa unique parsial `Lainnya` ditegakkan di basis data, bukan hanya di service.** Aturan
yang hanya dijaga service akan bocor lewat seeder, skrip perbaikan data, atau migration
berikutnya — dan bocornya diam-diam. `T-M3` menguji penjagaan itu langsung di basis data.

### `BE-LAB-21` — Jenis dan volume pada wadah

> **Status: ✅ `SELESAI` — 2026-09-15.** Source, configuration, migration, **dan eksekusi ke
> `QuilvianNewDevYoga`** selesai dan terverifikasi; jalur `Down` ikut dibuktikan.
> `dotnet build -p:RunAnalyzers=False --no-incremental` **0 Error**, dan nol dari 191 warning
> repository berasal dari kelima berkas task ini.
>
> **Terbukti terhadap database:** keempat kolom ada — `VolumeAmount` sebagai `numeric(12,3)` —
> kedua foreign key ber-`delete_rule = RESTRICT`, kedua index terbaca dari `pg_indexes`,
> **`T-M2`** lulus dengan 5 baris lama utuh beserta 4 keterangan lamanya, dan **`T-M4`** ditolak
> `23503` pada constraint yang benar. Inilah foreign key yang ditunggu `BE-LAB-20`. **Jalur
> `Down` lalu `Up`** dibuktikan dengan verifikasi ulang yang tetap lulus seluruhnya. Nol baris
> uji tertinggal — percobaan `T-M4` dijalankan di dalam transaksi yang selalu di-`ROLLBACK`.
>
> **`T-63c` terbukti.** Seluruh rujukan `VolumeAmount` pada source ditelusuri: tidak ada satu pun
> `<`, `>`, `<=`, maupun `>=` yang mengenainya. `RULE-021` tegak.
>
> **`DATA-MST-MEASUREMENT` terbantah sebagian oleh data sebenarnya.** Dugaan bahwa
> `MstMeasurement` kosong **keliru**: 17 satuan ber-`IsForLaboratory` yang aktif sudah ada, dan
> **`mL` serta `gram` termasuk di dalamnya**. Volume bersatuan mililiter dan gram karena itu
> **dapat dipakai sekarang juga**. Yang masih tertahan hanya **tiga** satuan — `µL`, `blok`, dan
> `slide` — sehingga `AC-64` terpenuhi sebagian, bukan nol. Permintaan ke `master-data` perlu
> **ditulis ulang**: tiga baris, bukan lima, dan tanpa mendikte kode karena `MstMeasurement`
> memakai seri tergenerasi `STN`.
>
> **Konsekuensi penerapan yang sudah diterima pemilik modul.** `specimenTypeId` kini **wajib**
> sesuai `r7`, dan layar wadah yang sudah berjalan belum mengirimnya — sehingga
> `lab-orders/{slug}/specimens` pada `QuilvianNewDevYoga` **kini menjawab `422`** sampai
> `FE-LAB-11` selesai. Backend tidak dilonggarkan untuk menutupinya; melonggarkannya akan
> membatalkan `AC-58`.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-21.md`](../task/report/backend/BE-LAB-21.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. Migration diterapkan ke `QuilvianNewDevYoga`; `T-M2`, `T-M4`, dan jalur `Down` terbukti. `mL` dan `gram` tersedia; `µL`/`blok`/`slide` menunggu Master Data |
| **Outcome** | Petugas mencatat wadah beserta jenis specimennya dan volumenya, dan volume itu selalu membawa satuannya |
| **Requirement/decision** | `FR-11.1`, `FR-11.3`, `FR-11.4`, `LAB-DEC-040`, `LAB-DEC-041`, BR-35, BR-36 |
| **Kontrak** | `LAB-API-v1` `r7` perluasan `POST /lab-specimens/by-order/{labOrderId}`; `LAB-VAL-v1` `r4` `VAL-51`..`VAL-57` |
| **Reuse** | `LabSpecimen` `Extend`. **`MstMeasurement` `Ready to reuse`** — penanda `IsForLaboratory` sudah ada; Laboratorium tidak membuat daftar satuan sendiri |
| **Cakupan** | Empat kolom nullable pada `LabSpecimen` (`SpecimenTypeId`, `SpecimenTypeOtherNote`, `VolumeAmount`, `VolumeUnitId`), dua FK `Restrict`, dua index, satu migration, penyesuaian `PlanLabSpecimenRequest` dan `LabSpecimenResponse` |
| **Dependency** | `BE-LAB-20`. **Gerbang data:** lima baris `MstMeasurement` ber-`IsForLaboratory` |
| **Acceptance criteria** | `AC-58`, `AC-59`, `AC-61`, `AC-62`, `AC-63`, `AC-64` |
| **Verifikasi** | QBE preflight; review diff/scope; build; verifikasi kontrak terhadap `r7`; verifikasi proses bisnis: wadah `Blood` `3` `mL` tersimpan; `Lainnya` tanpa keterangan ditolak `VAL-53`; **`Lainnya` berketerangan tersimpan tanpa penolakan**; volume tanpa satuan ditolak `VAL-56`; satuan bukan laboratorium ditolak `VAL-57`; baris `LabSpecimen` lama tetap terbaca dengan kolom baru kosong |
| **Risiko/pemilik** | Sedang. Mengubah tabel yang sudah berisi data — seluruh kolom nullable sehingga migration tidak menulis ulang satu baris pun. Pemilik: Laboratorium |
| **DoD** | Keempat kolom ada; kedua FK `Restrict`; `VAL-51`..`VAL-57` menolak sesuai matriks; **tidak ada satu pun jalur kode yang membandingkan volume terhadap batas minimum**; data lama utuh; migration jalan maju dan mundur |

> **Batas yang perlu ditulis terang: task ini `SELESAI` secara kode sebelum verifikasi
> volumenya dapat dijalankan.** Lima baris satuan `MstMeasurement` ber-`IsForLaboratory`
> (`mL`, `µL`, `gram`, `blok`, `slide`) adalah pekerjaan **Master Data**, bukan Laboratorium —
> mengisinya dari seeder Laboratorium akan mengulang `LAB-DEBT-001`.
>
> Selama kelima baris itu kosong, kolom volume **tidak dapat dipakai** walaupun kodenya benar.
> Ini pola yang sudah pernah terjadi di modul ini: `FE-LAB-05` selesai 2026-09-07 dan delapan
> skenario verifikasi manualnya masih menunggu sampai hari ini karena daftar perujuk kosong.
> Statusnya **menunggu data, bukan menunggu kode**, dan wajib ditulis begitu pada laporannya.

**Butir DoD yang bentuknya ketiadaan aturan.** `RULE-021` menyatakan tidak ada batas minimum
maupun maksimum volume, dan `LAB-DEC-041` menerimanya apa adanya. Butir "tidak ada satu pun
jalur kode yang membandingkan volume terhadap batas minimum" ada justru karena keputusan
semacam ini paling mudah dilanggar tanpa sengaja — seorang implementer yang bermaksud baik
menambahkan peringatan "volume terlalu sedikit", dan aturannya hilang tanpa seorang pun
memutuskannya.

### `BE-LAB-22` — Waktu penerimaan fisik

> **Status: `SELESAI SEBAGIAN` — 2026-09-15, DITUTUP PENUH 2026-09-17 oleh `BE-LAB-37`.** Uraian di bawah adalah keadaan saat ia ditulis dan sengaja dibiarkan sebagai jejak. Kolom `PhysicallyReceivedAt` beserta indexnya
> berdiri, migration dibuat, dan `dotnet build -p:RunAnalyzers=False --no-incremental`
> **0 Error** tanpa satu pun warning dari berkas task ini.
>
> **Tiga AC terpenuhi, satu terpenuhi separuh.** `AC-65` terbukti **secara struktural**: nol ruas
> permintaan bernama `ReceivedAt` pada seluruh DTO Laboratorium, dan satu-satunya jalur tulisnya
> diisi server. `AC-67` terpenuhi — rekap penerimaan beralih ke waktu nyata dengan cadangan
> `CreateDateTime`, dan selisih kedua waktu tercatat pada jejak audit. **`AC-17` terbukti dua
> kali**: nol rujukan `PhysicallyReceivedAt` pada `LabWorklistService`, dan nol diff pada ketiga
> berkas perhitungan cito.
>
> **`VAL-59` tidak dapat ditegakkan pada kontrak `r7` sebagaimana disetujui, dan itu temuan
> bukan kelalaian.** Aturannya membandingkan waktu penerimaan fisik terhadap **waktu
> pengambilan** — tetapi satu-satunya permintaan yang membawa waktu penerimaan fisik adalah
> `PlanLabSpecimenRequest`, dan pada saat wadah direncanakan `CollectedAt` masih kosong karena
> diisi server nanti. Menegakkannya pada tindakan pengambilan **justru menolak skenario yang
> menjadi alasan `LAB-DEC-042` dibuat**: wadah tiba Senin 21.10, diregistrasi Selasa 08.05.
> `AC-66` karena itu terpenuhi separuh — `VAL-58` tegak penuh. Tiga pilihan disiapkan untuk
> pemilik modul pada laporan bagian 6; **tidak satu pun dipilih sendiri**.
>
> Migration **belum diterapkan**. Dua migration kini menunggu pada tabel yang sama dan dapat
> diterapkan dalam satu jendela wewenang.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-22.md`](../task/report/backend/BE-LAB-22.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — **ditutup PENUH 2026-09-17** oleh `BE-LAB-37` yang melaksanakan `r16`; `VAL-59` kini menyala dan `AC-66` terpenuhi penuh. *(status diperbaiki 2026-09-22; blok ini tertinggal `SELESAI SEBAGIAN` sejak 2026-09-15, padahal penutupannya sudah tercatat pada tabel gelombang)* |
| **Outcome** | Wadah yang datang setelah jam operasional tercatat pada hari kedatangannya, sementara jejak kapan datanya masuk sistem tetap utuh |
| **Requirement/decision** | `FR-11.5`, `LAB-DEC-042`, BR-37 |
| **Kontrak** | `LAB-API-v1` `r7`; `LAB-VAL-v1` `r4` `VAL-58`, `VAL-59` |
| **Reuse** | `LabSpecimen` `Extend`. `ReceivedAt` yang sudah ada **tidak disentuh** |
| **Cakupan** | Satu kolom `PhysicallyReceivedAt` nullable beserta index, satu migration, penyesuaian DTO, dan jejak audit yang mencatat kedua waktu berdampingan |
| **Dependency** | `BE-LAB-21` — menyerialkan migration pada tabel yang sama |
| **Acceptance criteria** | `AC-65`, `AC-66`, `AC-67`, dan `AC-17` sebagai regresi |
| **Verifikasi** | QBE preflight; build; verifikasi proses bisnis: wadah diterima Senin 21.10 dan dicatat Selasa 08.05 muncul pada laporan penerimaan **hari Senin**; waktu di masa depan ditolak `VAL-58`; waktu mendahului pengambilan ditolak `VAL-59`; mengirim `ReceivedAt` dari luar **diabaikan**; perhitungan keterlambatan cito **tidak berubah** |
| **Risiko/pemilik** | Rendah untuk kodenya, **sedang untuk maknanya**. Bila laporan keliru memakai `ReceivedAt`, seluruh gunanya hilang tanpa satu pun kesalahan yang terlihat. Pemilik: Laboratorium |
| **DoD** | Kolom ada; `ReceivedAt` tidak dapat diubah endpoint mana pun; tidak ada ruas permintaan bernama `ReceivedAt` pada DTO mana pun; laporan penerimaan memakai waktu nyata; selisih kedua waktu tercatat pada jejak audit; `AC-17` terbukti tidak berubah |

### `BE-LAB-23` ⛔ — Jumlah pemeriksaan memperbanyak baris

> **Status: `TERBLOKIR` — 2026-09-14.** Nol baris source diubah. `LAB-DEC-038` **tidak dapat
> dilaksanakan** seperti tertulis.
>
> `LabExamination` punya **index unik di tingkat database** atas `(SpecimenId, ProcedureId)`,
> dipasang atas dasar `BR-20` dan `AC-35` pada 2026-09-01. `Quantity` 3 untuk satu jenis
> pemeriksaan pada satu wadah karena itu mustahil — baris kedua dan ketiga ditolak service, dan
> bila lolos, ditolak database.
>
> Contoh pada `BR-33` sendiri keliru: Glukosa Puasa dan Glukosa 2 Jam PP adalah **dua
> `MstProcedure` berbeda**, sehingga petugas memilih dua butir katalog dan Qty tidak diperlukan.
>
> **Ditutup hari yang sama.** Pemilik modul memilih mencabut `LAB-DEC-038` lewat `LAB-DEC-050`:
> **kolom Jumlah tidak dibuat sama sekali.** Petugas memilih dua butir katalog berbeda bila
> memang perlu dua pemeriksaan. `BR-20`, `AC-35`, dan index uniknya tetap utuh.
>
> **Task ini karena itu dibatalkan, bukan ditunda** — pekerjaannya sudah tidak ada. `AC-52`
> sampai `AC-54` dicabut, `VAL-60` dicabut, dan ruas `Quantity` dicabut dari kontrak lewat
> `LAB-API-v1` `r9` sebelum sempat dibangun. `POST /lab-examinations` tidak berubah sama sekali
> dari `r6`.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-23.md`](../task/report/backend/BE-LAB-23.md).

| Butir | Isi |
|---|---|
| **Status** | ⛔ `DIBATALKAN` — 2026-09-14 oleh `LAB-DEC-050`. Nol baris source diubah, dan tidak akan ada |
| **Outcome** | Petugas mengisi jumlah satu kali, dan sistem membuat sebanyak itu baris pemeriksaan yang masing-masing dapat diisi hasil berbeda |
| **Requirement/decision** | `FR-11.6`, `LAB-DEC-038`, BR-33 |
| **Kontrak** | `LAB-API-v1` `r7` perluasan `POST /lab-examinations`; `LAB-VAL-v1` `r4` `VAL-60` |
| **Reuse** | `LabExamination` `Ready to reuse`. **Tabelnya tidak berubah sama sekali** |
| **Cakupan** | Satu ruas `Quantity` bernilai bawaan `1` pada `CreateLabExaminationRequest`, dan perubahan `LabExaminationService` agar memperbanyak baris. **Nol migration** |
| **Dependency** | — |
| **Acceptance criteria** | `AC-52`, `AC-53`, `AC-54` |
| **Verifikasi** | Build; verifikasi kontrak terhadap `r7`; verifikasi proses bisnis: Glukosa ber-jumlah 2 menghasilkan **dua baris** yang dapat diisi `96` dan `143` tanpa saling menimpa; wadah layak yang menopang tiga baris menerbitkan **tiga** fakta kelayakan tagih; permintaan **tanpa** ruas `Quantity` berperilaku persis seperti sebelum `r7` |
| **Risiko/pemilik** | Rendah pada kode, **perlu ketelitian pada uang**. Satu kesalahan di sini menagihkan tiga kali lipat atau sepertiga. Pemilik: Laboratorium |
| **DoD** | Tidak ada satu pun properti bernama `Qty` atau `Quantity` pada model Laboratorium mana pun; jumlah `3` menghasilkan tiga baris bertarif masing-masing; `VAL-60` menolak jumlah nol atau kurang; **konsumen lama tanpa ruas `Quantity` tidak berubah perilakunya**; `IsDuplo` tetap ada dan tidak digantikan |

**Kenapa "konsumen lama tidak berubah perilakunya" masuk DoD.** Perluasan yang diklaim aditif
dapat diam-diam mengubah perilaku pemanggil lama. Tanpa butir ini, klaim aditif pada `r7` tidak
pernah benar-benar diperiksa.

### `BE-LAB-24` ✅ — Penguncian daftar pemeriksaan pada jalur hapus

> **Status: ✅ `SELESAI` — 2026-09-14.** Nol baris source diubah, **dan memang tidak perlu**.
> Riwayat lengkapnya ditulis apa adanya di bawah, termasuk tahap ketika task ini sempat terblokir.
>
> Pemeriksaan menemukan tiga hal. Jalur tambah **sudah terjaga** `VAL-18` sesuai dugaan. Jalur
> hapus **bukan `DELETE`** melainkan `POST /{id}/cancel`. Dan ketiadaan penjagaan di sana
> **disengaja**: `VAL-18` pada matriks bertuliskan "Berlaku pada: Menambah pemeriksaan",
> `LAB-INH-001` memuat `Cancelled` sebagai pengecualian sah, `LAB-INH-006` mengatur jalur
> pengajuan pembatalan, dan `LAB-INH-010` menyerahkan koreksi tagihan kepada Billing.
>
> **`AC-55` dan `AC-57` yang ditulis amandemen kemarin bertentangan dengan rancangan warisan
> itu.** Menambahkan penjagaannya berarti mengubah kebijakan pembatalan, bukan menambal
> kelalaian — di luar wewenang task ini. `AC-56` terpenuhi.
>
> **Ditutup hari yang sama oleh `LAB-DEC-049`.** Pemilik modul memilih **mempersempit
> `AC-55`/`AC-57` ke penambahan saja**: pembatalan tetap terbuka sesudah kelayakan, dan koreksi
> tagihannya wewenang Billing. `RJ-BIL-GATE-DEC-003` tidak tersentuh.
>
> **Cakupan task ini karena itu menyusut drastis.** Jalur tambah **sudah terjaga** `VAL-18`,
> yang tidak boleh dikunci memang tidak terkunci. Keempat AC terverifikasi terhadap source, dan
> automated test tidak dibuat sesuai `rules/backend/TEST_POLICY.md`.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-24.md`](../task/report/backend/BE-LAB-24.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ `SELESAI` — 2026-09-14. Keempat AC terpenuhi oleh kode yang sudah berjalan; **nol baris source diubah, dan memang tidak perlu** |
| **Outcome** | Setelah kelayakan wadah ditetapkan, daftar pemeriksaan tidak dapat ditambah **maupun dihapus** |
| **Requirement/decision** | `FR-11.7`, `LAB-DEC-039`, BR-34 |
| **Kontrak** | `LAB-VAL-v1` `r3` `VAL-18` — **tidak berubah** |
| **Reuse** | **`Ready to reuse`.** `LabExaminationService.cs:120-127@466a7127` sudah menolak penambahan pada wadah `Accepted` atau `Rejected` |
| **Cakupan** | **Pemeriksaan, bukan pembangunan.** Telusuri jalur hapus baris pemeriksaan dan pastikan memakai penjagaan `VAL-18` yang sama. Bila ternyata belum, tambahkan penjagaannya. Tulis pengujian penjaga `T-55d` |
| **Dependency** | — |
| **Acceptance criteria** | `AC-55`, `AC-56`, `AC-57` |
| **Verifikasi** | Review diff/scope; verifikasi proses bisnis: menambah dan menghapus baris **berhasil** selama kelayakan belum ditetapkan; menambah pada wadah `Accepted` ditolak `409`; menambah pada wadah `Rejected` ditolak `409`; **menghapus** pada wadah yang sudah diputuskan ditolak; telusuri seluruh controller Laboratorium dan pastikan tidak ada route bernama `process` atau sejenisnya |
| **Risiko/pemilik** | Rendah dalam ukuran, **tinggi dalam akibat**. Bila jalur hapus ternyata longgar, pemeriksaan yang sudah terbit kelayakan tagihnya dapat hilang sementara tagihannya tetap berjalan. Pemilik: Laboratorium |
| **DoD** | Jalur tambah dan jalur hapus memakai penjagaan yang sama; `T-55d` hijau; **tidak ada aksi `Pemeriksaan Diproses` tersendiri yang dibuat**; `VAL-18` tidak berubah bunyinya |

> **Task ini boleh gagal pada percobaan pertama, dan itu memang gunanya.** `LAB-DEC-039`
> menaikkan perilaku yang sudah berjalan menjadi keputusan. Yang belum diperiksa adalah jalur
> hapus. Bila ternyata sudah terjaga, task ini selesai dengan menambah pengujian penjaganya
> saja — dan itu hasil yang sah, bukan task yang sia-sia.

### `BE-LAB-25` ✅ — Daftar pantau pemakaian `Lainnya`

> **Status: ✅ `SELESAI` — 2026-09-15.** Endpoint `GET /other-usage` berdiri, `dotnet build`
> **0 Error** tanpa satu pun warning dari berkas task ini, dan **verifikasi proses bisnisnya
> dijalankan terhadap `QuilvianNewDevYoga`**, bukan sekadar ditelusuri pada source.
>
> **`T-60d` terbukti persis seperti butir Verifikasi:** tiga wadah berketerangan `cairan kista`
> muncul sebagai **satu baris berjumlah tiga** beserta waktu pemakaian terakhirnya yang benar.
> Satu wadah berketerangan `Cairan Kista` sengaja ikut disisipkan dan **tetap berdiri sebagai
> baris tersendiri** — membuktikan ejaan tidak digabung diam-diam, yang justru menjadi alasan
> layar ini dibuat. Seluruhnya di dalam transaksi yang di-`ROLLBACK`; nol baris uji tertinggal.
>
> **Pemeriksaan yang tidak dapat ditangkap `dotnet build` ikut dijalankan.** `ToQueryString()`
> membuktikan pengelompokannya diterjemahkan menjadi **satu pernyataan `GROUP BY` penuh di
> PostgreSQL** — nol evaluasi sisi klien, sehingga tabel `LabSpecimen` tidak pernah ditarik ke
> memori. Waktu efektifnya `COALESCE(PhysicallyReceivedAt, CreateDateTime)`, **sama persis**
> dengan rekap penerimaan `BE-LAB-22`.
>
> **Nol tabel, nol migration, nol permission baru.** `AC-60` — AC terakhir `LAB-DEC-040` yang
> masih terbuka sejak `BE-LAB-20` — kini terpenuhi.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-25.md`](../task/report/backend/BE-LAB-25.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. `AC-60` terpenuhi dan terbukti terhadap database; nol tabel ringkasan |
| **Outcome** | Kepala instalasi melihat keterangan `Lainnya` yang sering muncul, lalu menaikkannya menjadi jenis tetap |
| **Requirement/decision** | `FR-11.2`, `LAB-DEC-040` butir 4-5, BR-35 |
| **Kontrak** | `LAB-API-v1` `r7` `GET /lab-specimen-types/other-usage` |
| **Reuse** | `Missing`. **Tanpa tabel baru** — rekapnya diturunkan dari `LabSpecimen` |
| **Cakupan** | Satu endpoint baca beserta DTO responsnya dan pengelompokan pada service |
| **Dependency** | `BE-LAB-21` — memerlukan kolom keterangan `Lainnya` beserta datanya |
| **Acceptance criteria** | `AC-60` |
| **Verifikasi** | Build; verifikasi kontrak terhadap `r7`; verifikasi proses bisnis: tiga wadah berketerangan "cairan kista" muncul sebagai satu baris berjumlah tiga beserta waktu pemakaian terakhirnya |
| **Risiko/pemilik** | Rendah. Baca saja, nol tabel, nol migration. Pemilik: Laboratorium |
| **DoD** | Endpoint menjawab sesuai `r7`; **tidak ada tabel ringkasan yang dibuat**; rekapnya berubah seketika ketika wadah baru dicatat |

**Kenapa tanpa tabel ringkasan.** Tabel ringkasan adalah salinan yang bisa basi tanpa menambah
satu pun jawaban baru. Yang ditanyakan kepala instalasi — keterangan apa yang sering muncul —
sudah seluruhnya ada pada `LabSpecimen`.

## 6c. Task Gelombang `MVP-5b` — Pemesanan per Disiplin dan Pendaftaran Kiosk

Ditambahkan 2026-09-15. Menurunkan `LAB-DEC-051` sampai `LAB-DEC-058` dari decision log
revision 30, di bawah persetujuan lintas modul
[`LAB-REQ-006`](../approval-requests/2026-09-15-persetujuan-bagian-lab-di-kiosk.md).

**Kontrak yang berlaku:** `LAB-API-v1` **`r10`**, `LAB-VAL-v1` **`r5`**, `LAB-PERM-v1` **rev 5** —
seluruhnya `approved` 2026-09-15.

### Grafik urutan dependency — `MVP-5b`

```text
BE-LAB-26 ──> BE-LAB-27 ──> BE-LAB-28
                  │
                  └──────────────┐
BE-EXT-04 ──> BE-EXT-05          ├──> FE-LAB-14
     │                           │
     └──> FE-LAB-13 ─────────────┘

BE-LAB-29  (berdiri sendiri)
```

| Gelombang eksekusi | Task | Kenapa di sini |
|---:|---|---|
| 1 | `BE-LAB-26` ✅, `BE-LAB-29` ✅, `BE-EXT-04` ✅ | **Gelombang 1 selesai 2026-09-15.** Ketiganya tanpa prasyarat. `BE-LAB-29` menutup `LAB-CONFLICT-007` dan tidak bergantung pada apa pun di gelombang ini |
| 2 | `BE-LAB-27` ✅, `BE-EXT-05` | `BE-LAB-27` memerlukan tabelnya; `BE-EXT-05` memerlukan ruas tujuan layanan |
| 3 | `BE-LAB-28` ✅, `FE-LAB-13`, `FE-LAB-14` | Penjagaan wadah memerlukan daftar terpesan; kedua layar memerlukan endpointnya |

**Tidak ada siklus.** Setiap task muncul tepat satu kali, dan jumlah pasangan prasyarat-ke-task
pada grafik sama dengan isi kolom **Dependency** pada keenam task di bawah.

> **Dua task berawalan `BE-EXT` menyentuh milik `registration-management`.** Polanya mengikuti
> `BE-EXT-01` sampai `BE-EXT-03`: task berada pada roadmap ini, dikerjakan atas wewenang
> `LAB-REQ-006`, **bukan** atas asumsi kepemilikan. Bila pemilik modul itu menghendaki
> pengerjaannya di repo atau urutan lain, itu keputusannya.

### `BE-LAB-26` ✅ — Tabel pemeriksaan terpesan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. Diterapkan ke `QuilvianNewDevYoga`; unique parsial, `Restrict`, dan jalur `Down` terbukti |
| **Outcome** | Pemeriksaan yang dipilih petugas saat pendaftaran punya tempat tinggal, sebelum wadah fisiknya ada |
| **Requirement/decision** | `FR-11.2` turunan; `LAB-DEC-057` |
| **Kontrak** | Tidak ada endpoint. Struktur saja |
| **Reuse** | `Missing`. Pola mengikuti `LabExamination` untuk salinan kode dan nama, tanpa kolom tarif |
| **Cakupan** | Entity `LabOrderedProcedure`, enum `LabOrderedProcedureStatus`, configuration, DbSet, satu migration |
| **Dependency** | — |
| **Acceptance criteria** | `AC-91` |
| **Verifikasi** | QBE preflight; review diff/scope; `dotnet build`; verifikasi bentuk SQL migration; unique `(LabOrderId, ProcedureId)` menolak baris kembar di tingkat database |
| **Risiko/pemilik** | Rendah. Tabel baru tanpa yang menunjuk padanya. Pemilik: Laboratorium |
| **DoD** | Tabel berdiri beserta unique parsial dan ketiga FK `Restrict`; migration jalan maju dan mundur; **`LabExamination` tidak berubah satu baris pun** |

**Kenapa `LabExamination` disebut eksplisit pada DoD.** Seluruh alasan tabel ini ada adalah agar
`LabExamination` tidak disentuh. Bila task ini berakhir dengan `SpecimenId` menjadi nullable,
ia gagal walaupun tabelnya berdiri.

### `BE-LAB-27` ✅ — Endpoint pemesanan per disiplin

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. Pemecahan terbukti terhadap database; satu ruas kontrak dilaporkan tidak dibangun |
| **Outcome** | Petugas memilih pemeriksaan sekali, dan pasien muncul di menu Pemeriksaan yang benar — berapa pun disiplin yang terlibat |
| **Requirement/decision** | `FR-11.2`; `LAB-DEC-055`, `LAB-DEC-056` |
| **Kontrak** | `LAB-API-v1` `r10` `POST /lab-orders/by-examinations`; `LAB-VAL-v1` `r5` `VAL-64`..`VAL-67` |
| **Reuse** | `LabOrderService` `Extend`. `CreateAsync` yang sudah ada **tidak disentuh** |
| **Cakupan** | Satu DTO permintaan, satu method service yang memecah per disiplin, satu endpoint. Nol migration |
| **Dependency** | `BE-LAB-26` |
| **Acceptance criteria** | `AC-86`, `AC-87`, `AC-88` |
| **Verifikasi** | QBE preflight; build; verifikasi kontrak terhadap `r10`; verifikasi proses bisnis: Hemoglobin ditambah kultur darah menghasilkan **dua** pesanan berdisiplin tunggal dan keduanya muncul di menunya masing-masing; tiga pemeriksaan sedisiplin menghasilkan **satu** pesanan; pemeriksaan belum digolongkan berkumpul jadi satu pesanan tanpa disiplin; **`POST /lab-orders` lama dipanggil dengan muatan lama tetap mengembalikan tepat satu pesanan** |
| **Risiko/pemilik** | Sedang pada maknanya. Satu tindakan petugas menghasilkan lebih dari satu objek bisnis — bila pemecahannya keliru, pasien hilang dari menu tanpa pesan kesalahan. Pemilik: Laboratorium |
| **DoD** | Endpoint menjawab sesuai `r10`; `VAL-64`..`VAL-67` menolak sesuai matriks; pemecahan benar untuk lintas disiplin, sedisiplin, dan tanpa disiplin; **satu pemeriksaan ditolak berarti nol pesanan terbentuk**; endpoint lama terbukti tidak berubah |

### `BE-LAB-28` ✅ — Wadah hanya memuat yang dipesan

> **Status: ✅ `SELESAI` — 2026-09-15.** `AC-91` ditutup. Satu berkas source, nol migration, nol
> endpoint baru, nol permission baru. `dotnet build -p:RunAnalyzers=False --no-incremental`
> **0 Error**, nol warning dari berkas task ini.
>
> **Dijalankan terhadap `QuilvianNewDevYoga`, bukan ditelusuri pada source:** `VAL-68` menolak
> `422` dan `VAL-69` menolak `409`, keduanya dengan pesan yang dibandingkan **kata demi kata**
> terhadap matriks. Permintaan yang sudah berwadah ditandai `Fulfilled` beserta tautan ke baris
> pemeriksaan yang mengerjakannya; yang belum terbaca `Ordered` — **menunggu wadah, bukan hilang**.
>
> **Butir DoD yang paling mudah dilewatkan dibuktikan beserta baris kontrolnya:** pesanan lama
> tanpa baris terpesan **menerima wadah seperti sebelumnya**, dan permintaan yang **sama persis**
> ditolak pada pesanan yang punya baris terpesan. Tanpa baris kontrol itu, "pesanan lama tidak
> tersentuh" bisa lulus hanya karena penjagaannya tidak pernah berjalan.
>
> **Satu jebakan ditemukan sebelum ditulis, bukan sesudah:** membatalkan wadah **tidak**
> membatalkan pemeriksaan di dalamnya. Menegakkan `VAL-69` dari penanda `Fulfilled` akan mengunci
> permintaan yang wadahnya dibatalkan — sah, tetapi tidak akan pernah bisa diwadahi ulang.
> Penjagaannya membaca keadaan yang sebenarnya, sehingga pulih sendiri; pelepasan penanda saat
> wadah dibatalkan ditambahkan pada satu tempat dan **dilaporkan sebagai tambahan cakupan**.
>
> **Satu batas sengaja tidak dilewati:** pembatalan **pesanan** tidak menyentuh baris terpesan —
> menutupnya menuntut keputusan yang belum pernah diambil.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-28.md`](../task/report/backend/BE-LAB-28.md).


| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. Kedua penjagaan berdiri dan terbukti terhadap database; `AC-91` ditutup. Satu tambahan cakupan dilaporkan: pelepasan penanda saat wadah dibatalkan |
| **Outcome** | Pemeriksaan yang masuk wadah selalu berasal dari yang benar-benar dipesan, dan yang belum berwadah terlihat sebagai menunggu |
| **Requirement/decision** | `LAB-DEC-057` |
| **Kontrak** | `LAB-VAL-v1` `r5` `VAL-68`, `VAL-69` |
| **Reuse** | `LabSpecimenService` `Extend` |
| **Cakupan** | Penjagaan pada jalur rencana wadah, penandaan `Fulfilled` beserta tautan ke baris pemeriksaannya. Nol migration |
| **Dependency** | `BE-LAB-27` |
| **Acceptance criteria** | `AC-91` |
| **Verifikasi** | Build; verifikasi proses bisnis: pemeriksaan di luar daftar terpesan ditolak `422` `VAL-68`; pemeriksaan terpesan yang sudah berwadah ditolak `409` `VAL-69`; **pesanan lama tanpa baris terpesan tetap menerima wadah apa pun seperti sebelumnya** |
| **Risiko/pemilik** | Sedang. Mengetatkan endpoint yang sedang dipakai. Pemilik: Laboratorium |
| **DoD** | `VAL-68` dan `VAL-69` menolak sesuai matriks; **keduanya terbukti tidak menyentuh pesanan yang tidak punya baris terpesan**; baris terpesan tertaut ke pemeriksaan yang memenuhinya |

**Butir DoD yang paling mudah dilewatkan.** "Terbukti tidak menyentuh pesanan lama" adalah
pengujian yang membuktikan **ketiadaan perubahan**. Tanpanya, klaim aditif pada task ini tidak
pernah benar-benar diperiksa — dan `BE-LAB-21` baru saja menunjukkan harganya.

### `BE-LAB-29` ✅ — Disiplin diturunkan pada endpoint pesanan lama

> **Status: ✅ `SELESAI` — 2026-09-15.** Satu ekspresi diubah, `LAB-CONFLICT-007` ditutup.
> `dotnet build --no-incremental` **0 Error**, nol warning dari modul Laboratorium.
>
> **Penutupan lubangnya dibuktikan dengan pencarian, bukan dengan kepercayaan:** penelusuran
> `new LabOrder` dan `LabOrders.Add` di seluruh aplikasi menemukan **tepat satu** jalur tulis,
> dan itulah yang diubah. Tidak ada seeder, service lain, maupun controller yang membuat pesanan
> sendiri.
>
> **Bukti terhadap database yang paling berbicara:** kedua pesanan tanpa disiplin ternyata atas
> pemeriksaan yang **katalognya sudah tahu disiplinnya** — Glukosa Darah Sewaktu berdisiplin
> Patologi Klinik, Sitologi FNAB berdisiplin Patologi Anatomi. Informasinya selalu ada; yang
> hilang hanya penyalinannya. Katalog lab **10 dari 10 tergolong**, sehingga setiap pesanan baru
> mulai sekarang akan berdisiplin apa pun jalur pemanggilnya.
>
> **Dua temuan gate ditutup lebih dulu, keduanya kelalaian pembukuan sesi ini sendiri:** `AC-83`
> **tidak punya satu pun baris uji** sejak ditulis 2026-09-14 — itu sebab teknis mengapa
> pelanggarannya bertahan tanpa disadari — dan kepala roadmap ini masih menyebut manifest
> revision `26` beserta SHA `466a7127`.
>
> **Dua baris data lama sengaja tidak diperbaiki.** Mengisinya perubahan data, bukan perubahan
> kode, dan memerlukan wewenang tersendiri.
>
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-29.md`](../task/report/backend/BE-LAB-29.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. `LAB-CONFLICT-007` ditutup; dua baris data lama di luar cakupan |
| **Outcome** | Pesanan tidak lagi dapat tersimpan tanpa disiplin ketika pemeriksaannya sudah digolongkan, dari jalur mana pun — bukan hanya dari layar |
| **Requirement/decision** | `LAB-DEC-048` butir 6; `AC-83` sebagaimana diamandemen `LAB-DEC-055` |
| **Kontrak** | Tidak ada perubahan kontrak. Perilaku yang dikoreksi, bukan bentuk |
| **Reuse** | `LabOrderService.CreateAsync` `Extend` |
| **Cakupan** | Bila permintaan tidak membawa disiplin, turunkan dari `MstProcedure.LabDiscipline` milik `ProcedureId`-nya. Nol migration |
| **Dependency** | — |
| **Acceptance criteria** | `AC-83` |
| **Verifikasi** | Build; verifikasi proses bisnis: pesanan yang dibuat tanpa ruas disiplin **kini berdisiplin** dan muncul di menu yang benar; pesanan atas pemeriksaan yang belum digolongkan tetap tersimpan tanpa disiplin (`AC-85`); **permintaan yang memang membawa disiplin tetap dihormati apa adanya** |
| **Risiko/pemilik** | Rendah. Menutup lubang tanpa menolak satu pun permintaan yang sebelumnya diterima. Pemilik: Laboratorium |
| **DoD** | Tidak ada jalur kode yang menyimpan pesanan tanpa disiplin ketika prosedurnya digolongkan; **nol permintaan yang sebelumnya berhasil menjadi gagal**; `LAB-CONFLICT-007` ditutup |

> **Dua baris data lama di luar cakupan.** Dua pesanan tanpa disiplin yang sudah ada pada
> `QuilvianNewDevYoga` **tidak** diperbaiki task ini. Mengisinya adalah perubahan data, bukan
> perubahan kode, dan memerlukan wewenang tersendiri. Dicatat, bukan dikerjakan diam-diam.

### `BE-EXT-04` ✅ — [Registrasi] Kiosk mengetahui tujuan layanan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15. Diterapkan ke `QuilvianNewDevYoga`; 16 sesi lama terbukti utuh |
| **Outcome** | Pasien memilih Laboratorium sendiri di kiosk, dan petugas lab dapat melihat sesi yang menunggu |
| **Requirement/decision** | `LAB-DEC-051`, `LAB-DEC-052`; wewenang `LAB-REQ-006` |
| **Kontrak** | Dikontrakkan di sisi `registration-management`. `LAB-API-v1` tidak bertambah endpoint |
| **Reuse** | `TrxKioskScanSession` `Extend`, milik `registration-management` |
| **Cakupan** | Dua ruas nullable — tujuan layanan dan jalur permintaan dokter — beserta satu jalur baca sesi bertujuan Laboratorium yang belum diproses. Satu migration |
| **Dependency** | — |
| **Acceptance criteria** | `AC-93` |
| **Verifikasi** | QBE preflight; build; verifikasi proses bisnis: **16 sesi yang sudah tersimpan tetap terbaca** dengan kedua ruas baru kosong; sesi baru bertujuan Laboratorium muncul pada jalur bacanya; migration jalan maju dan mundur |
| **Risiko/pemilik** | Sedang. Menyentuh tabel milik modul lain yang sudah berisi data nyata. Pemilik: `registration-management`, dikerjakan atas wewenang `LAB-REQ-006` |
| **DoD** | Kedua ruas nullable; **nol perilaku sesi kiosk yang sudah ada berubah**; data lama utuh; migration jalan maju dan mundur |

### `BE-EXT-04b` ✅ — [Registrasi] Jalur tulis tujuan layanan pada sesi kiosk

> **Status: ✅ `SELESAI` — 2026-09-15.** Susulan atas `BE-EXT-04`, lahir dari pemeriksaan
> pra-implementasi `BE-EXT-05`.
>
> **Kenapa task ini ada.** `BE-EXT-04` mendirikan `TargetService` dan `HasPhysicianRequest`
> beserta penyaring bacanya, tetapi **jalur tulisnya tidak ikut dibuka** —
> `CreateKioskScanSessionRequest` nol memuat keduanya. Kolomnya berdiri tanpa satu pun cara
> mengisinya, dan datanya membenarkan: **16 dari 16 sesi bernilai `null`**, termasuk yang dibuat
> sesudah kolomnya ada. Dua task tertahan karenanya: `BE-EXT-05` tidak punya pemicu, dan
> `FE-LAB-14` akan selalu menerima daftar kosong.
>
> **Dibuktikan dengan memanggil controller yang sebenarnya:** `TargetService=Laboratory`
> tersimpan dan terbaca kembali; penyaring `GET /options` menemukan **1** sesi dari sebelumnya
> selalu **0**; nilai di luar daftar ditolak `400`; dan **muatan lama tetap diterima** dengan
> kedua ruas tetap `null`. Nol migration — kolomnya sudah ada.
>
> **Cara pembersihannya berbeda dan itu dicatat:** controller membuka transaksinya sendiri,
> sehingga `ROLLBACK` dari luar mustahil. Dua baris uji benar-benar tersimpan lalu dihapus
> permanen, dan kebersihannya dibuktikan dengan hitungan ulang dari koneksi baru — 16/0 sebelum
> dan sesudah.
>
> Laporan: [`task/report/backend/BE-EXT-04b.md`](../task/report/backend/BE-EXT-04b.md).

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-15 |
| **Outcome** | Kiosk dapat menyatakan layanan yang dituju pasien, sehingga kolom `BE-EXT-04` berhenti menjadi kolom yang mustahil terisi |
| **Requirement/decision** | `LAB-DEC-052`; wewenang `LAB-REQ-006` §1.1 |
| **Kontrak** | Dikontrakkan di sisi `registration-management`; bentuknya ditetapkan `LAB-REQ-006` §1.1 |
| **Reuse** | `KioskScanSessionController` `Extend`. Endpoint `POST /scan-result` tidak berubah bentuk maupun perilakunya bagi pemanggil lama |
| **Cakupan** | Dua ruas opsional pada DTO permintaan, satu pemeriksaan nilai enum, dua penyalinan ke entity. Nol migration |
| **Dependency** | `BE-EXT-04` ✅ |
| **Verifikasi** | Build; controller sebenarnya dipanggil: tersimpan, terbaca penyaring, nilai di luar daftar `400`, **muatan lama tetap diterima** |
| **Risiko/pemilik** | Rendah. Aditif dan terbukti tidak mengetatkan pemanggil lama. Pemilik: `registration-management` |
| **DoD** | Kedua ruas dapat diisi; penyaring `BE-EXT-04` terbukti menemukan sesi; pemanggil lama tidak ikut diketatkan |

**Yang sengaja tidak dibangun.** Jalur **ubah** sesi kiosk. Kedua ruas hanya dapat dikirim saat
sesi dibuat, karena itulah satu-satunya jalur tulis yang ada. Bila di lapangan pasien memilih
layanan **sesudah** kartunya dipindai, diperlukan satu jalur ubah tersendiri — dan yang
menentukannya adalah alur layar kiosk milik `registration-management`, bukan tebakan dari sini.

### `BE-EXT-05` ✅ — [Registrasi] Kunjungan dari kiosk dan penutupan otomatisnya

> **Status: ✅ `SELESAI` — 2026-09-17**, dikerjakan atas wewenang pemilik modul
> `registration-management` **Andry Zain**, pilihan **A** pada `LAB-REQ-012` bagian 3.3.
> Laporan: [`task/report/backend/BE-EXT-05.md`](../task/report/backend/BE-EXT-05.md).
>
> **Kedua penahannya terbantah, dan keduanya salah dengan cara yang sama: menyebut nama yang
> benar pada jalur yang salah.**
>
> `LAB-OPEN-025` menunjuk `EncounterIntakeService.RegisterAsync` yang memang menuntut
> `PatientEncounter:Create` — tetapi **bukan itu yang dipakai kiosk.** Kiosk menempuh
> `POST /patient-encounters/kiosk`, yang dijaga **hanya** `[Authorize(Policy = KioskReadPolicy)]`
> dan **nol** memikul `[AccessPermission]`. Route itu **sudah ada sebelum task ini**, dan sudah
> mengerjakan hampir seluruh butir 3 `BR-46`: menerima `KioskScanSessionId`, menandai
> `IsFromKiosk`, membentuk nomor antrean, menandai sesi terpakai, dan menolak Penjamin
> Perusahaan. **Pilihan A yang disetujui Andry karena itu sudah berdiri di source.**
>
> `LAB-OPEN-026` menunjuk `IsAvailableForKiosk` — kolom yang **nol disebut** oleh
> `PatientEncounterController` maupun `EncounterIntakeService`. Yang benar-benar dituntut jalur
> pembentukan kunjungan adalah **`IsAvailableForRegistration`**, dan pada `SU-LAB-001` nilainya
> **`true`**. Pertanyaannya tidak gugur, tetapi sifatnya berubah: **bukan penahan**, melainkan
> syarat agar Laboratorium tampil pada daftar pilihan layar kiosk. Tetap milik `master-data`.
>
> **Sisa yang benar-benar belum ada karena itu satu hal:** butir 4 `BR-46` — penutupan otomatis
> pada akhir hari layanan. Empat berkas baru di Registrasi, satu di Laboratorium, nol migration,
> nol kolom baru, nol endpoint baru.
>
> **Penyaringnya dibangun agar tidak mungkin melebar, bukan sekadar ditulis sempit.** Sasaran
> diambil dari `IEncounterContinuationProbe.TargetService`, bukan dari konfigurasi; **nol
> penjawab terdaftar berarti nol kunjungan ditutup.** Mencabut pendaftaran penjawab membuat unit
> itu berhenti ikut ditutup — bukan ditutup membabi buta. Arah ketergantungan antar modul
> terjaga dan **diukur**: `RegistrationManagement` tetap **nol** menyebut `LaboratoryManagement`
> dalam kode — nol `using`, nol tipe, nol pemanggilan. Satu-satunya kemunculan namanya ada di
> dalam komentar yang menjelaskan mengapa arahnya dijaga.
>
> **Selektivitasnya diukur terhadap `QuilvianNewDevYoga`, bukan diperkirakan** — nol baris
> diubah: penyaring sebagaimana ditulis cocok **0** kunjungan; tanpa klausa tujuan **14**; tanpa
> klausa kiosk **157**, yang **91** di antaranya `WaitingForNurse` — pasien poliklinik yang
> sedang menunggu dipanggil.
>
> **Empat cabang dibuktikan lewat aplikasi yang benar-benar menyala** — satu kunjungan yang harus
> tertutup dan **tiga yang harus tetap utuh** (sudah punya `LabOrder`; bertujuan poliklinik; sudah
> `CheckedInAt`). Ketiganya bertahan; yang pertama berpindah `5 → 11` beserta antreannya `4 → 8`.
> 15 kunjungan kiosk nyata dan 91 `WaitingForNurse` **tidak bergeser satu pun**; idempotensi
> terbukti pada putaran kedua; nol baris uji tertinggal, dihitung ulang dari koneksi baru. Pukul
> batasnya diturunkan lewat **variabel lingkungan**, yang sekaligus membuktikan tuntutan
> `LAB-DEC-059` bahwa angkanya dapat diubah tanpa rilis ulang.
>
> **Uji itulah yang menemukan satu cacat, dan cacatnya persis kelas yang paling berbahaya pada
> modul ini.** Putaran pertama **gagal seluruhnya**: `NoShowByUserId` ber-foreign key ke
> `AspNetUsers`, dan aktor sistem default `Guid.Empty` menunjuk pengguna yang tidak ada.
> Transaksinya ter-rollback dengan benar dan penjadwalnya mencoba lagi — **tidak ada satu pun
> yang tampak rusak dari luar**, sementara penutupan otomatis tidak akan pernah terjadi, setiap
> malam, tanpa tanda apa pun kecuali baris log. Perbaikannya bukan GUID karangan melainkan nilai
> yang jujur: kedua kolom itu **nullable**, dan `null` memang artinya — penutupan ini tidak
> dilakukan orang. Aktor yang disetel tetapi tidak ada pun **tidak menghentikan** penutupan; ia
> dicatat dan penutupannya jalan terus.
>
> **Dua hal diserahkan ke luar, ditulis supaya tidak hilang:** `EncounterStatus` kunjungan
> laboratorium menjadi `WaitingForDoctor` walaupun unitnya ber-`IsDoctorRequired = false`
> (`PatientEncounterController.cs:671` hanya memeriksa screening) — **tidak diperbaiki**, karena
> cabang itu berlaku bagi seluruh unit ber-`IsScreeningRequired = false`; dan pukul 21:00 masih
> angka yang belum dikonfirmasi terhadap jam operasional resmi.

<details>
<summary>Catatan penahan 2026-09-15, disimpan sebagai riwayat — <b>kedua penahannya terbantah 2026-09-17</b></summary>

> **Status: ⛔ `TERTAHAN` — dihentikan 2026-09-15 sebelum satu baris pun ditulis.**
>
> **Bukan kehati-hatian umum; penahannya konkret.** Pemeriksaan pra-implementasi menemukan
> `TargetService` — sinyal yang menjadi pemicu seluruh task ini — **tidak dapat diisi oleh siapa
> pun**: jalur tulis sesi kiosk nol memuatnya, dan 16 dari 16 sesi bernilai `null`. Penahan itu
> **sudah ditutup** `BE-EXT-04b`.
>
> **Bahaya yang dihindari terukur, bukan diperkirakan.** Penyaring penutupan otomatis yang aman
> (`TargetService = Laboratory`) hari ini cocok **nol baris**. Penyaring yang lebih longgar akan
> menyapu **15 kunjungan kiosk nyata**, dan 91 kunjungan pada database berstatus
> `WaitingForNurse` — pasien poliklinik yang sedang menunggu dipanggil. Itu persis kegagalan yang
> ditulis pada baris risiko task ini, dan ia akan terjadi pada hari pertama.
>
> **Dua penahan tersisa, keduanya milik `registration-management`:**
>
> | Penahan | Isi |
> |---|---|
> | `LAB-OPEN-025` | Apakah prinsipal kiosk boleh membentuk kunjungan. Kiosk berjalan di bawah `KioskReadPolicy`; `EncounterIntakeService.RegisterAsync` menuntut `PatientEncounter:Create`. Bila tidak dipegang, setiap pasien kiosk gagal didaftarkan — dan gagalnya tidak terlihat sebagai galat sistem |
> | `LAB-OPEN-026` | Unit `SU-LAB-001 Laboratorium Klinik` ber-`IsAvailableForKiosk = false`. Perubahan data induk, wewenangnya terpisah |
>
> **Satu ketentuan yang selama ini tidak bernilai kini ada:** `LAB-DEC-059` — hari layanan
> berakhir **21:00 WIB**, ditulis sebagai konfigurasi. `LAB-DEC-058` menetapkan *kapan* tetapi
> tidak pernah *pukul berapa*. Angkanya **belum dikonfirmasi** terhadap jam operasional resmi
> maupun terhadap pemilik `registration-management`.
>
> **Satu butir DoD ternyata sudah terpenuhi tanpa kode apa pun.** "Biaya pendaftaran gugur":
> Registrasi **nol** menerbitkan fakta kelayakan tagih — penerbitnya hanya Klinis, Laboratorium,
> Farmasi, dan Radiologi — dan `DefaultRegistrationFee` hanya hidup sebagai data induk. Tidak ada
> tagihan yang perlu digugurkan karena tidak pernah ada yang terbit. Ini perlu diketahui sebelum
> task ini dilanjutkan, supaya tidak ada yang menulis kode pembatalan tagihan yang tidak pernah
> punya sasaran.

</details>

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-17. `LAB-OPEN-025` dan `LAB-OPEN-026` **terbantah**, bukan dijawab: keduanya menyebut jalur yang tidak dipakai kiosk. Empat berkas baru di Registrasi, satu di Laboratorium; nol migration, nol kolom baru, nol endpoint baru. **Seluruh butir DoD terpenuhi**, dan satu cacat ditemukan ujinya lalu diperbaiki |
| **Outcome** | Pasien yang selesai di kiosk langsung punya kunjungan; yang pergi tanpa diperiksa tidak meninggalkan kunjungan menggantung maupun tagihan |
| **Requirement/decision** | `LAB-DEC-053`, `LAB-DEC-054`, `LAB-DEC-058`; wewenang `LAB-REQ-006` |
| **Kontrak** | Dikontrakkan di sisi `registration-management` |
| **Reuse** | `EncounterIntakeService` `Extend` — pelaksana `INT-05` yang dibangun `BE-LAB-08` |
| **Cakupan** | Pembentukan kunjungan dari sesi kiosk, dan penutupan otomatis pada akhir hari layanan dengan sebab tidak dilanjutkan beserta pengguguran biaya pendaftarannya |
| **Dependency** | `BE-EXT-04` |
| **Acceptance criteria** | `AC-92` |
| **Verifikasi** | Build **0 error**, nol peringatan dari kelima berkas baru. **Selektivitas penyaring diukur terhadap `QuilvianNewDevYoga`, nol baris diubah:** sebagaimana ditulis cocok **0**; tanpa klausa tujuan **14**; tanpa klausa kiosk **157**, yang **91** di antaranya `WaitingForNurse`. **Empat cabang dijalankan lewat aplikasi yang benar-benar menyala:** satu ditutup (`5 → 11`, antrean `4 → 8`), **tiga bertahan** — punya `LabOrder`, bertujuan poliklinik, sudah `CheckedInAt`. Pagar data nyata tidak bergeser (15 dan 91); idempotensi terbukti; nol baris uji tertinggal dari koneksi baru. **Satu cacat ditemukan uji ini dan diperbaiki** — FK `NoShowByUserId` terhadap aktor `Guid.Empty` |
| **Risiko/pemilik** | **Tinggi pada maknanya.** Penutupan otomatis yang terlalu rakus akan menutup kunjungan pasien yang sedang antre. Dijawab dengan bentuk kode, bukan dengan kehati-hatian: sasaran diambil dari penjawab unit, dan **nol penjawab berarti nol penutupan**. Pemilik: `registration-management` |
| **DoD** | ✅ Kunjungan terbentuk dari sesi kiosk — **sudah berdiri sebelum task ini**, diverifikasi dari source; ✅ penutupan otomatis hanya mengenai yang **tidak pernah dilanjutkan**, dibuktikan empat cabang; ✅ biaya pendaftaran gugur tanpa kode, alasannya kini tertulis di dalam source; ✅ **`AC-45` tetap tegak** — berkas Laboratorium satu-satunya hanya **membaca** `LabOrder`; ✅ verifikasi proses bisnis dengan baris nyata **terpenuhi**, dan nol baris uji tertinggal |

**Kenapa risikonya ditulis tinggi padahal kodenya sederhana.** Kesalahan di sini tidak muncul
sebagai galat. Ia muncul sebagai pasien yang pendaftarannya hilang saat ia sedang duduk menunggu
dipanggil — dan yang pertama mengetahuinya adalah pasien itu, bukan sistem.

---

## 6d. Gelombang `MVP-5c` — Konfirmasi Pesanan dan Pembatalan Beralasan

**Ditambahkan 2026-09-15**, menurunkan `LAB-DEC-061` dan `LAB-DEC-063` dari rekonsiliasi bukti
putaran 2. Kontrak `LAB-STATE-v1` `r3`, `LAB-VAL-v1` `r6`, dan `LAB-API-v1` `r12` seluruhnya
`approved` pada tanggal yang sama.

**Urutan dependency:**

```
BE-LAB-30 ──> BE-LAB-31 ──> FE-LAB-15
          └─> BE-LAB-32 ──> FE-LAB-16
FE-LAB-17  (berdiri sendiri)
```

### `BE-LAB-30` ✅ — Status `Confirmed` dan tiga kolomnya

> **Status: `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi. Source, configuration,
> pembuatan migration, dan eksekusi migration ke `QuilvianNewDevYoga` selesai dan terverifikasi;
> jalur `Down` lalu `Up` ikut dibuktikan. Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-30.md`](../task/report/backend/BE-LAB-30.md).
>
> **Nilai enumnya `Confirmed = 9`, bukan `3`.** `LAB-STATE-v1` menempatkan `Confirmed` *antara*
> `Requested` dan `Accepted` pada **alur kerja**; itu bukan urutan angka. Nilai `LabOrderStatus`
> dipersistensi sebagai `integer`, sehingga menyisipkannya sebagai `3` akan menggeser seluruh
> nilai sesudahnya — dua pesanan `Accepted` akan terbaca `Confirmed` dan satu pesanan `InProcess`
> akan terbaca `Accepted`, tanpa satu baris pun berubah isinya. Urutan alur kerja tetap dijaga
> matriks transisi.
>
> **Butir "nol perilaku berubah" pada baris risiko terpenuhi dengan satu pengecualian yang
> dilaporkan:** daftar pilihan penyaring status pada `GET /lab-orders/filters/metadata` kini
> memuat **9** pilihan, bukan 8 — karena `LabFilterMetadataFactory` menelusuri seluruh nilai enum.
> Labelnya ditambahkan pada berkas yang sama supaya berbunyi `Dikonfirmasi`, bukan `Confirmed`.
> Bentuk pesannya tidak berubah, dan `LAB-API-v1` tidak perlu dinaikkan revisinya.
>
> **Satu temuan di luar DoD yang perlu diketahui `BE-LAB-31`:** `LabOrderService.GetSummaryAsync`
> mencacah pesanan ke delapan ember status yang **tetap**, sementara `TotalPesanan` mencacah
> seluruhnya. Begitu konfirmasi dapat dijalankan, jumlah kedelapan ember itu tidak akan lagi sama
> dengan `TotalPesanan`. Menambah embernya adalah perubahan `LAB-API-v1`, dan itu bukan wewenang
> task ini.

| Butir | Isi |
|---|---|
| **Outcome** | Sistem punya tempat menyimpan siapa yang mengonfirmasi, kapan, dan dokter pemeriksa mana yang dipilih |
| **Requirement/decision** | `LAB-DEC-061` |
| **Kontrak** | `LAB-STATE-v1` `r3` bagian 1a |
| **Reuse** | `LabOrder` `Extend`; `LabOrderStatus` bertambah satu nilai |
| **Cakupan** | Satu nilai enum `Confirmed`, tiga kolom nullable pada `LabOrder`, satu migration, satu configuration |
| **Dependency** | — |
| **Acceptance criteria** | Prasyarat `AC-94`, `AC-95` |
| **Verifikasi** | Build; migration diterapkan; **jalur `Down` lalu `Up` dibuktikan**; seluruh pesanan yang sudah ada terbukti utuh dan ketiga kolom barunya `null` |
| **Risiko/pemilik** | Rendah. Ketiganya nullable dan nol perilaku berubah. Pemilik: Laboratorium |
| **DoD** | Ketiga kolom berdiri; nilai enum `Confirmed` ada; **nol pesanan lama berubah nilainya**; `Down` terbukti |

> **Kenapa ketiganya nullable.** Seluruh pesanan yang sudah ada tidak pernah dikonfirmasi. Kolom
> wajib akan menggagalkan migrationnya atau memaksa pengisian tebakan atas pesanan yang benar-benar
> sudah terjadi — pelajaran yang sama dengan `BE-EXT-04`.

### `BE-LAB-31` ✅ — Endpoint konfirmasi pesanan

> **Status: `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi. `VAL-70` sampai `VAL-73`
> keempatnya terbukti menolak sesuai matriks — pesan dan kodenya dibandingkan kata demi kata —
> dan `T-97c` dibuktikan dari database, bukan ditelusuri pada source. Laporan lengkap beserta
> buktinya: [`task/report/backend/BE-LAB-31.md`](../task/report/backend/BE-LAB-31.md).
>
> **Satu celah gelombang ini ditutup di sini, dan ia tidak dimiliki task mana pun.**
> `LAB-STATE-v1` `r3` bagian 1a menuliskan `Confirmed` → `Accepted` sebagai turunan otomatis
> sistem, tetapi tidak satu pun dari `BE-LAB-30`, `BE-LAB-31`, maupun `BE-LAB-32` menyebutnya pada
> cakupannya. Tanpa turunan itu **mengonfirmasi pesanan justru membuatnya tidak dapat dikerjakan**:
> `StartProcessAsync` hanya menerima `Accepted`, sehingga pesanan berhenti selamanya di
> `Confirmed`. Jebakannya dibuktikan, bukan diperkirakan — pesanan `Confirmed` ditolak
> `StartProcessAsync` dengan pesannya sendiri. Satu kondisi pada `LabSpecimenService` ditambah
> `Confirmed`; penambahannya aditif, dan nol pesanan lama berstatus itu.
>
> **Dua acceptance criteria terpenuhi sebagian, dan penyebabnya bukan pekerjaan yang kurang.**
> `AC-94` bagian "terbaca pada daftar" dan `AC-95` bagian "tampil pada daftar serta ringkasan
> cetak" **belum** terpenuhi karena `LAB-API-v1` `r12` §7.1 hanya mendefinisikan badan permintaan
> dan **tidak menambah satu pun ruas respons**. Akibatnya `confirmedByName`, `confirmedAt`, dan
> `examinerDoctorName` tidak dikembalikan endpoint mana pun, sehingga **`FE-LAB-15` tertahan** —
> layarnya diwajibkan menampilkan tepat ketiga nilai itu. Usul `r13` berisi lima ruas sudah
> ditulis lengkap pada laporan bagian 7.2, tinggal disetujui atau ditolak pemilik modul.
>
> **Satu kegagalan uji yang justru membuktikan aturan bisnis bekerja:** rantai wadah gagal
> `VAL-09` — petugas yang mengambil sampel tidak boleh menyatakan kelayakannya. Yang salah adalah
> harnessnya, yang memakai satu aktor untuk seluruh langkah; ia diperbaiki memakai dua aktor.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas mengonfirmasi pesanan sekali, memilih dokter pemeriksa, dan namanya tercatat sebagai konfirmator |
| **Requirement/decision** | `LAB-DEC-061` |
| **Kontrak** | `LAB-API-v1` `r12` §7.1 `POST /lab-orders/{id}/confirm`; `LAB-VAL-v1` `r6` `VAL-70`..`VAL-73` |
| **Reuse** | `LabOrderService` `Extend`. `CreateAsync` dan `CreateByExaminationsAsync` **tidak disentuh** |
| **Cakupan** | Satu DTO permintaan, satu method service, satu endpoint. Nol migration |
| **Dependency** | `BE-LAB-30` |
| **Acceptance criteria** | `AC-94`, `AC-95` |
| **Baris uji** | `T-94a`, `T-94b`, `T-94c`, `T-95a`, `T-95b`, **`T-97c`** |
| **Verifikasi** | Build; verifikasi kontrak terhadap `r12`; `VAL-70`..`VAL-73` menolak sesuai matriks; **jalur `Requested` → `Accepted` tanpa konfirmasi terbukti masih berjalan** |
| **Risiko/pemilik** | Sedang. Menambah tahap pada alur yang sedang dipakai. Pemilik: Laboratorium |
| **DoD** | Endpoint menjawab sesuai `r12`; konfirmator dan waktu **diturunkan server**, tidak dari badan permintaan; konfirmasi kedua ditolak; **`T-97c` membuktikan jalur lama tidak tertutup** |

### `BE-LAB-32` ✅ — Pembatalan pesanan wajib beralasan

> **Status: `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi. `VAL-74` menolak `422` dan
> `VAL-75` menolak `409`, pesannya dibandingkan kata demi kata terhadap matriks; alasan terbaca
> kembali dari jejak audit; dan **`T-97b` membuktikan jalur yang sah tidak ikut tertutup**.
> Laporan lengkap beserta buktinya:
> [`task/report/backend/BE-LAB-32.md`](../task/report/backend/BE-LAB-32.md).
>
> **Butir "wajib dikerjakan lebih dulu" benar-benar dikerjakan lebih dulu**, sebelum satu baris
> pun diubah:
>
> | Yang diukur | Hasil |
> |---|---|
> | Pesanan kehilangan jalur pembatalan | **3** — `Accepted` 2, `InProcess` 1, `OnHold` 0 |
> | Pesanan yang tetap dapat dibatalkan | 2 — keduanya `Requested` |
> | Pembatalan pesanan yang **pernah terjadi** | **0** — nol baris `Order.Cancel` pada seluruh jejak audit |
> | Pemanggil backend | **1** — hanya `LabOrderController.Cancel` |
> | Layar frontend yang memanggilnya | **0** — 12 berkas modul Laboratorium diperiksa read-only |
>
> **Artinya pengetatan ini mengenai jalur yang belum pernah dipakai satu kali pun.** Risiko
> `Tinggi` yang ditulis roadmap adalah kehati-hatian yang benar; pengukurannya menunjukkan
> ledakannya hari ini **nol**, dengan **3 pesanan** sebagai biaya di masa depan. Angka itu tidak
> diperkecil: bila salah satunya perlu dibatalkan besok, tidak ada jalur tersisa sampai aturan
> koreksi diputuskan (`LAB-P0-003`).
>
> **Satu penjaga digantikan tiga, dan itu diminta `T-97a`.** Dua penjaga lama — "sudah
> dibatalkan" dan "sudah selesai", keduanya `400` — digantikan satu penjaga `VAL-75` yang menutup
> tujuh status sekaligus dengan `409`. Akibatnya dilaporkan apa adanya: pesanan yang sudah
> dibatalkan kini dijawab "Pesanan yang sudah diproses tidak dapat dibatalkan.", kalimat yang
> kurang tepat untuk keadaan itu. Pesannya diambil kata demi kata dari matriks; memperbaikinya
> adalah perubahan `LAB-VAL-v1` tersendiri.
>
> **Nol kolom baru, seperti dijanjikan.** Alasannya tetap disimpan sebagai `ReasonNote` pada
> `LabTransitionHistory`, dan terbukti **dirapikan sebelum disimpan** — spasi di awal dan akhir
> dibuang, sehingga alasan yang sama tidak terbaca sebagai dua alasan berbeda.

| Butir | Isi |
|---|---|
| **Outcome** | Pesanan yang dibatalkan selalu punya alasan yang dapat ditelusuri, dan pesanan yang sudah dikerjakan tidak lagi dapat dibatalkan diam-diam |
| **Requirement/decision** | `LAB-DEC-063` |
| **Kontrak** | `LAB-API-v1` `r12` §7.2; `LAB-VAL-v1` `r6` `VAL-74`, `VAL-75` |
| **Reuse** | `LabOrderService.CancelAsync` `Extend`. **Nol kolom baru** — alasannya sudah tersimpan sebagai `ReasonNote` pada `LabTransitionHistory` |
| **Cakupan** | Dua aturan validasi pada method yang sudah ada. Nol migration |
| **Dependency** | `BE-LAB-30` |
| **Acceptance criteria** | `AC-96`, `AC-97` |
| **Baris uji** | `T-96a`, `T-97a`, **`T-97b`** |
| **Verifikasi** | Build; `VAL-74` `422` dan `VAL-75` `409` sesuai matriks; alasan terbaca kembali dari jejak audit; **pesanan `Requested` dan `Confirmed` terbukti tetap dapat dibatalkan** |
| **Risiko/pemilik** | **Tinggi.** Ini satu-satunya pengetatan pada gelombang ini, dan ia mengenai endpoint yang sedang dipakai. Pemilik: Laboratorium |
| **DoD** | Kedua aturan menolak sesuai matriks; **`T-97b` membuktikan jalur yang sah tidak ikut tertutup**; hitungan pesanan berstatus `Accepted`/`InProcess`/`OnHold` dilaporkan sebelum aturan ditegakkan |

> **Butir yang wajib dikerjakan lebih dulu, bukan sesudah.** Sebelum `VAL-75` ditegakkan,
> hitung berapa pesanan hari ini berstatus `Accepted`, `InProcess`, atau `OnHold`, dan periksa
> apakah ada pemanggil yang masih membatalkannya. Mereka kehilangan jalur pembatalannya begitu
> aturan ini hidup — dan `BE-LAB-21` sudah menunjukkan bahwa pengetatan yang tidak dihitung
> dampaknya lebih mahal daripada pengetatan yang ditunda.

### `FE-LAB-15` — Kolom Konfirmasi dan pop-up konfirmasi

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat mana yang belum terkonfirmasi, dan mengonfirmasi lewat satu pop-up berisi ringkasan pasien serta pilihan dokter pemeriksa |
| **Kontrak** | `LAB-API-v1` `r12` §7.1 |
| **Dependency** | `BE-LAB-31` |
| **Kewenangan UI** | Kolom Konfirmasi berisi `Belum Terkonfirmasi` sebelum konfirmasi, lalu **nama konfirmator beserta tanggal dan waktu** — tanpa label `Terkonfirmasi` tambahan. Tombol Konfirmasi **nonaktif** sesudah berhasil sekali. Nol kotak isian konfirmator: namanya datang dari server |
| **Acceptance criteria** | `AC-94`, `AC-95` |
| **DoD** | Pop-up menampilkan ringkasan, konfirmator, dan pemilih dokter; tombol nonaktif sesudah konfirmasi; kolom menampilkan nama dan waktu |

### `FE-LAB-16` — Pop-up pembatalan beralasan dan alert konfirmasi akhir

| Butir | Isi |
|---|---|
| **Outcome** | Petugas tidak dapat membatalkan pesanan tanpa menuliskan alasannya, dan tidak dapat membatalkan karena salah klik |
| **Kontrak** | `LAB-API-v1` `r12` §7.2 |
| **Dependency** | `BE-LAB-32` |
| **Kewenangan UI** | Pop-up **Batalkan Pemeriksaan** memuat isian Alasan Pembatalan wajib dan tombol `Lanjut Pembatalan`; sesudahnya muncul **alert konfirmasi akhir** sebelum permintaan dikirim. **Label tombol di dalam alert belum ditetapkan** dan tidak boleh direkayasa — tanyakan pemilik modul |
| **Acceptance criteria** | `AC-96`, `AC-97` |
| **DoD** | Alasan wajib ditegakkan di layar **dan** ditegakkan backend; aksi Batalkan tidak tampil pada pesanan yang sudah diproses |

### `FE-LAB-17` — Print membuka preview lebih dulu

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat ringkasan order sebelum kertas keluar |
| **Requirement/decision** | `REC2-NEW-006` — kewenangan UI, nol kontrak backend |
| **Dependency** | — |
| **Kewenangan UI** | Tombol Print membuka preview; pencetakan dilakukan dari preview. Tanda tangan pembuat order, konfirmator, dan dokter pemeriksa tetap tampil |
| **DoD** | Print tidak lagi langsung mencetak; preview dapat dicetak |

### Yang **tidak** masuk gelombang ini

| Hal | Sebab |
|---|---|
| Status pembayaran mengunci tombol Proses (`LAB-DEC-062`) | Tertahan **`LAB-COORD-010`** — jalur baca milik Billing belum ada. Menulisnya sekarang berarti mengunci tombol berdasarkan nilai yang tidak dapat dibaca |
| Konfirmasi menjadi **wajib** sebelum `Accepted` | Tertahan **`LAB-OPEN-027`** — menuntut perlakuan atas pesanan yang sedang berjalan |
| Alert order baru 10 detik (`REC2-NEW-007`) | Kewenangan UI murni; belum diprioritaskan pemilik modul |

---

## 6e. Gelombang `MVP-5d` — Ruas Respons Konfirmasi

**Ditambahkan 2026-09-16**, menurunkan amandemen `LAB-API-v1` `r13` yang disetujui pemilik modul
pada tanggal yang sama.

**Kenapa gelombang ini ada, dan kenapa ia tidak diramalkan sebelumnya.** `BE-LAB-30` mendirikan
tiga kolom konfirmasi dan `BE-LAB-31` mengisinya; keduanya selesai dan terbukti. Yang tidak
terlihat sampai `BE-LAB-31` rampung adalah bahwa `r12` §7.1 mendefinisikan **badan permintaan**
saja — nilai yang sudah tersimpan tidak punya jalan keluar. Dua layar tertahan karenanya, dan
`AC-94` serta `AC-95` berhenti pada "terpenuhi sebagian".

**Satu task, seluruhnya aditif, nol migration.**

### `BE-LAB-33` ✅ — Ruas respons konfirmasi pada daftar dan detail pesanan

> **Status: `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi. Kelima ruas terbaca dari
> database pada jalur daftar maupun detail, dan pesanan yang belum dikonfirmasi terbukti
> mengembalikan kelimanya `null`. Sepuluh pemeriksaan, sepuluh `PASS`. Laporan lengkap:
> [`task/report/backend/BE-LAB-33.md`](../task/report/backend/BE-LAB-33.md).
>
> **Tiga jalur pembangun respons disentuh, dan isinya sengaja berbeda.** `ProyeksikanDaftarAsync`
> mengisi ketiga ruas daftar; `GetDetailAsync` mengisi kelimanya; `MapDetailResponse` mengisi
> ketiga ruas dari entity tetapi **membiarkan kedua namanya kosong** — mapper itu hanya dipakai
> tepat sesudah pesanan dibuat, dan pesanan yang baru lahir belum mungkin dikonfirmasi.
> Menerjemahkan dua penunjuk yang pasti kosong berarti dua perjalanan ke database untuk
> menghasilkan `null`. Alasannya ditulis sebagai komentar pada source.
>
> **Satu method berhenti menjadi `static`.** `ProyeksikanDaftarAsync` kini membutuhkan
> `DbContext` untuk menerjemahkan kedua nama **di dalam proyeksi yang sama**. Menerjemahkannya
> per baris sesudah proyeksi akan mengubah daftar 25 pesanan menjadi **51 perjalanan** ke
> database. Method itu privat, sehingga nol pemanggil di luar kelasnya terpengaruh.
>
> **Satu warning muncul dan diperbaiki, bukan dibiarkan:** komentar merujuk `RequestedByName`
> sebagai `cref` dari kelas **dasar**, padahal ruas itu tinggal di kelas turunannya. Build
> sempat 208 warning, lalu kembali ke baseline 207.
>
> **Satu pemeriksaan sengaja menguji ketiadaan:** baris lain pada daftar yang sama dipastikan
> **tidak** ikut terisi nama konfirmator. Tanpa itu, sub-query yang keliru mengikat dapat mengisi
> setiap baris dengan nama yang sama dan tetap terlihat benar pada baris pertama.

| Butir | Isi |
|---|---|
| **Outcome** | Nama konfirmator, waktu konfirmasi, dan dokter pemeriksa dapat dibaca layar — bukan hanya tersimpan di database |
| **Requirement/decision** | `LAB-DEC-061`; celah ditemukan `BE-LAB-31` |
| **Kontrak** | `LAB-API-v1` `r13` bagian 8 |
| **Reuse** | `LabOrderService.MapDetailResponse` dan `ResolveUserNameAsync` `Extend`. Pola `RequestedByName` diikuti apa adanya |
| **Cakupan** | Lima ruas DTO, satu penyusunan nama dokter, penyesuaian pemetaan. **Nol migration, nol endpoint baru, nol permission baru** |
| **Dependency** | `BE-LAB-30` ✅, `BE-LAB-31` ✅ |
| **Acceptance criteria** | Melengkapi `AC-94` dan `AC-95` — bagian "terbaca pada daftar" dan "tampil pada daftar serta ringkasan cetak" |
| **Verifikasi** | Build; kelima ruas terbaca dari database pada pesanan yang sudah dikonfirmasi; **pesanan yang belum dikonfirmasi mengembalikan kelimanya `null`**; nama konfirmator memakai jalur yang sama dengan `RequestedByName` |
| **Risiko/pemilik** | **Rendah.** Seluruhnya penambahan ruas; pembaca lama tidak terpengaruh. Pemilik: Laboratorium |
| **DoD** | Kelima ruas ada pada respons sesuai `r13`; nama siap tampil, bukan penunjuk; pesanan lama mengembalikan `null` tanpa galat; nol endpoint yang sudah ada berubah perilakunya |

> **Kenapa nama dan penunjuk dipisah tempatnya.** Nama ada di daftar karena layar tidak boleh
> menampilkan penunjuk (`no-uuid-display`), dan daftar yang hanya membawa penunjuk memaksa layar
> memanggil endpoint kedua per baris hanya untuk menerjemahkannya. Penunjuk ada di detail karena
> aksi lanjutan membutuhkan nilai yang dapat dikirim balik. Pembagian yang sama sudah berlaku
> untuk `RequestedByUserId` dan `RequestedByName` sejak `r3`.

**Yang dibuka task ini:** bagian tanda tangan `FE-LAB-17` ⛔, dan **sebagian** `FE-LAB-15` —
pop-up konfirmasinya, bukan kolomnya. Lihat `BE-LAB-34`.

### `BE-LAB-34` ✅ — Ruas konfirmasi pada daftar pantau

> **Status: `SELESAI` — 2026-09-16.** Ketiga ruas terbaca dari database lewat endpoint daftar
> pantau yang sebenarnya dipakai ketiga menu pemeriksaan; pesanan yang belum dikonfirmasi
> terbukti mengembalikan ketiganya `null`. Lima belas pemeriksaan, lima belas `PASS` — sebelas di
> antaranya pemeriksaan `BE-LAB-33` yang dijalankan ulang untuk memastikan jalur `r13` tidak
> tersentuh. Laporan: [`task/report/backend/BE-LAB-34.md`](../task/report/backend/BE-LAB-34.md).
>
> **`FE-LAB-15` kini nol penahan.**

| Butir | Isi |
|---|---|
| **Outcome** | Kolom Konfirmasi pada ketiga menu pemeriksaan punya nilai yang ditampilkannya |
| **Requirement/decision** | `LAB-DEC-061`; koreksi atas cakupan `BE-LAB-33` |
| **Kontrak** | `LAB-API-v1` `r14` bagian 9 |
| **Reuse** | Proyeksi `LabMonitoringService` `Extend`. Jalur terjemahan nama yang sama dengan `BE-LAB-33` |
| **Cakupan** | Tiga ruas DTO pada `LabMonitoringItemResponse` beserta pengisiannya. **Nol migration, nol endpoint baru, nol permission baru** |
| **Dependency** | `BE-LAB-30` ✅, `BE-LAB-31` ✅ |
| **Acceptance criteria** | Melengkapi `AC-94` dan `AC-95` bagian "terbaca pada daftar" |
| **Verifikasi** | Build; ketiga ruas terbaca dari database lewat endpoint daftar pantau; **pesanan yang belum dikonfirmasi mengembalikan ketiganya `null`**; nol ruas daftar pantau yang sudah ada berubah |
| **Risiko/pemilik** | **Rendah.** Penambahan ruas pada layar baca. Pemilik: Laboratorium |
| **DoD** | Ketiga ruas ada pada respons daftar pantau sesuai `r14`; nama siap tampil, bukan penunjuk; pesanan lama mengembalikan `null`; nol ruas lama berubah |

> **Kenapa task ini ada, dan ia pantas dibaca sebagai koreksi.** `BE-LAB-33` benar terhadap
> `r13` — dan `r13` menyebut DTO yang keliru. Usulnya disusun dengan membaca **apa yang
> dibutuhkan layar**, tetapi tanpa memeriksa **endpoint mana yang layar itu benar-benar panggil**.
> Ketiga menu pemeriksaan membaca grup `Lab Monitoring`, sedangkan
> `GET /lab-orders/by-discipline/{discipline}` yang menerima kelima ruas `r13` **nol dipakai
> frontend**. Pelajarannya dicatat pada kontrak bagian 9.6.

**Yang dibuka task ini:** `FE-LAB-15` sepenuhnya.

## 6f. Gelombang `MVP-5e` — Isi Pesanan yang Dapat Dibaca

Ditambahkan 2026-09-16. Satu task, menurunkan usul `LAB-API-v1` `r15`. Berdiri sesudah `MVP-5d`
karena celahnya baru terlihat ketika `FE-LAB-17` hendak dimulai: tabelnya berdiri sejak
`BE-LAB-26` dan terisi sejak `BE-LAB-27`, tetapi isinya tidak pernah dapat dibaca siapa pun di
luar backend.

### `BE-LAB-35` ✅ — Daftar pemeriksaan terpesan pada detail pesanan

> **Status: ✅ `SELESAI` — 2026-09-16.** `LAB-API-v1` `r15` disetujui dan dilaksanakan pada hari
> yang sama ia diusulkan. Kelima butir DoD terpenuhi dan **terbukti dari database**: 12
> pemeriksaan, 12 `PASS`. Laporan:
> [`task/report/backend/BE-LAB-35.md`](../task/report/backend/BE-LAB-35.md).
>
> **Empat pemeriksaan sengaja menguji ketiadaan, bukan keberadaan.** Baris ber-`IsDelete` tidak
> ikut terbaca; pesanan lama mengembalikan array **kosong** dan bukan `null`; daftar terpesan
> tidak ikut menimpa ruas wakil; dan DTO-nya **nol memuat penunjuk**, diperiksa lewat refleksi.
> Tanpa yang ketiga, proyeksi yang keliru mengikat dapat menimpa `ProcedureName` wakil dan tetap
> terlihat benar pada pandangan pertama.
>
> **Satu pemeriksaan dirancang agar gagal bila implementasinya salah:** nama snapshot baris uji
> sengaja dibuat berbeda dari nama katalognya. Proyeksi yang menoleh ke `MstProcedure` akan
> mengembalikan nama katalog, dan pemeriksaan itu akan menangkapnya.
>
> **Satu temuan yang wajib diketahui `FE-LAB-17` sebelum dimulai:** `LabOrderedProcedure` berisi
> **0 baris** pada database. Seluruh 5 pesanan nyata hari ini karena itu menempuh jalur **array
> kosong**, dan layar cetak wajib menangani jalur itu dengan benar — bukan memperlakukannya
> sebagai data rusak.
>
> **Kenapa task ini ada.** `BR-47` menetapkan pemeriksaan sedisiplin **berkumpul pada satu
> pesanan**, dan `LabOrderedProcedure` menyimpan daftarnya sejak `BE-LAB-26`. Yang tidak pernah
> dikerjakan adalah mengembalikannya: **nol DTO dan nol endpoint** memuat daftar itu — pencarian
> `ProcedureNameSnapshot` pada seluruh area `LaboratoryManagement` menghasilkan nol kemunculan.
> Sementara itu `LabOrder.ProcedureId` hanyalah **penunjuk wakil**, dinyatakan oleh komentar
> kodenya sendiri.
>
> **Kenapa celah itu tidak memutus apa pun selama dua hari.** Ketiga menu pemeriksaan adalah
> layar **antrean** dan memang tidak menampilkan isi pesanan; sedangkan `VAL-68` dan `VAL-69`
> membaca tabel itu **di dalam backend**, sehingga kedua aturan tetap tegak tanpa satu pun ruas
> respons. Yang pertama membutuhkannya adalah konsumen yang **mencetak**.
>
> **Yang ditahan olehnya:** `FE-LAB-17`. Pemilik modul memilih **menunda** layar itu sampai
> amandemen ini jalan, bukan menurunkannya menjadi versi sebagian — karena versi sebagian berarti
> dokumen resmi yang menyebut satu pemeriksaan padahal pesanannya memuat beberapa.

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-16 |
| **Outcome** | Konsumen dapat mengetahui pemeriksaan apa saja yang benar-benar dipesan pada sebuah pesanan |
| **Requirement/decision** | `BR-47`, `LAB-DEC-055`; keputusan pemilik modul 2026-09-16 atas cakupan `FE-LAB-17` |
| **Kontrak** | `LAB-API-v1` `r15` bagian 10 — **`approved` 2026-09-16** |
| **Reuse** | `LabOrderService.GetDetailAsync` `Extend`. Tabel, keempat kolom snapshot, dan endpointnya sudah ada |
| **Cakupan** | Satu DTO baru `LabOrderedProcedureResponse` berisi empat ruas snapshot, satu ruas `orderedProcedures` pada `LabOrderDetailResponse`, dan proyeksinya. **Nol migration, nol endpoint baru, nol permission baru** |
| **Dependency** | `BE-LAB-26` ✅, `BE-LAB-27` ✅, persetujuan `r15` ✅ — **nol penahan tersisa** |
| **Acceptance criteria** | Melengkapi prasyarat `FE-LAB-17`; tidak menambah AC baru |
| **Verifikasi** | Build; daftar terbaca **dari database** untuk pesanan berpemeriksaan jamak, dan urutannya sesuai penyimpanan; **pesanan lama tanpa baris terpesan mengembalikan array kosong, bukan galat**; nol ruas `LabOrderDetailResponse` yang sudah ada berubah; nol `procedureId` dikirim |
| **Risiko/pemilik** | **Rendah.** Penambahan ruas baca pada endpoint yang sudah dipakai. Pemilik: Laboratorium |
| **DoD** | `orderedProcedures` ada pada detail sesuai `r15`; keempat ruasnya dibaca dari kolom **snapshot**, bukan katalog hari ini; pesanan lama mengembalikan array kosong; nol penunjuk dikirim; nol ruas lama berubah |

**Yang akan dibuka task ini:** `FE-LAB-17`, yang sesudahnya nol penahan.

---

## 6g. Gelombang `MVP-5f` — Nomor Order yang Dapat Disebut Manusia

Ditambahkan 2026-09-17. Menurunkan `LAB-DEC-072`, yang menutup `LAB-OPEN-033` pada 2026-09-16
tetapi **sengaja tidak langsung diturunkan menjadi task** — rekonsiliasi bukti putaran 3 mencatat
bahwa perancangannya belum ada, dan bahwa meniru pola acuannya tanpa meniru kelemahannya adalah
pekerjaan perancangan, bukan detail implementasi.

Perancangan itu dikerjakan pada 2026-09-17 dan hasilnya ada di bawah.

> **Kenapa gelombang ini boleh berjalan sementara `S17` tertahan.** `LAB-DEC-072` sudah
> `approved`, dan kolom nomor order **tidak** bergantung pada hasil pemeriksaan. Ketiga penahan
> modul — `LAB-SIGN-001`, `LAB-REQ-007`, `LAB-COORD-010` — seluruhnya mengunci `S4` dan `S17`,
> dan **nol menyentuh** pekerjaan ini. Yang tertahan adalah **pemakaian** nomor itu pada Menu
> Hasil dan Label Lab, bukan keberadaannya.

### Perancangan — empat keputusan sebelum satu baris kode ditulis

#### 1. Bentuk nomornya

`LAB-RSMMC-000001`, mengikuti pola `ENC-RSMMC-00001` milik `PatientEncounterNumberService`:
awalan tetap, nomor urut berpadding.

**Enam digit, bukan lima.** Pola acuannya memakai lima, cukup untuk 99.999 kunjungan. Pesanan
laboratorium bertambah jauh lebih cepat daripada kunjungan — satu kunjungan dapat melahirkan
beberapa pesanan sekaligus sejak `BR-47` memecah per disiplin. Lima digit adalah utang yang
jatuh temponya tidak terlihat sampai ia jatuh.

#### 2. Nomor yang sudah terpakai **tidak pernah** dipakai ulang

Inilah selisih paling penting terhadap pola acuannya, dan alasannya bukan performa.

`AllocateEncounterNumberAsync` memuat seluruh nomor terpakai ke memori lalu **memindai celah
pertama** — artinya nomor bekas baris yang hilang akan diberikan kepada baris baru. Untuk nomor
yang **dicetak pada amplop hasil pasien**, perilaku itu berbahaya: amplop lama bernomor
`LAB-RSMMC-000042` dapat berada di tangan pasien A, sementara nomor yang sama diberikan kepada
pasien B. Dua benda fisik, satu nomor, dan tidak ada yang melihat kesalahannya.

Alokasi karena itu memakai **`MAX + 1`**, bukan pemindaian celah. Celah **dibiarkan ada** dan itu
disengaja.

> **Batas jaminannya dikoreksi 2026-09-17, sesudah diuji.** Perancangan ini semula menyatakan
> nomor "tidak pernah dipakai ulang". Pernyataan itu **terlalu kuat**. `MAX + 1` menjamin nomor
> tidak kembali **selama barisnya tetap ada di tabel** — termasuk baris ber-`IsDelete`, yang tetap
> terbaca agregatnya. Penghapusan **fisik** atas baris bernomor tertinggi mengembalikan nomornya,
> dan itu dibuktikan saat `BE-LAB-36` diuji: empat pesanan uji dihapus lewat SQL, lalu pesanan
> berikutnya memperoleh `LAB-RSMMC-000009` kembali.
>
> **Dalam pemakaian aplikasi, keadaan itu tidak terjadi.** Penelusuran seluruh area Laboratorium
> menghasilkan **nol** `Remove`, **nol** endpoint `DELETE` pada `LabOrderController`, dan
> pembatalan hanya memindahkan status. Yang dapat mengembalikan sebuah nomor hanyalah penghapusan
> fisik dari luar aplikasi. Dicatat sebagai batas yang diketahui, bukan sebagai jaminan yang
> dilebihkan.

#### 3. Biayanya satu agregat, bukan seluruh tabel

| | Pola acuan | Yang dipakai di sini |
|---|---|---|
| Baris yang dimuat ke memori | **Seluruhnya** | **Nol** |
| Bentuk kueri | `SELECT` seluruh kode, lalu `HashSet` dan pemindaian di aplikasi | Satu `SELECT MAX(...)` |
| Biaya seiring pertumbuhan | Tumbuh linear | Tetap, dan dapat diindeks |

Bagian angkanya diambil dengan `SUBSTRING` lalu di-`CAST` ke `BIGINT`, dan barisnya disaring
`~ '^LAB-RSMMC-[0-9]+$'` lebih dulu. Penyaring itu bukan hiasan: tanpanya, satu baris berformat
lain membuat `CAST` gagal dan **seluruh** pembuatan pesanan berhenti.

> **Satu alternatif yang ditolak dan alasannya dicatat.** `MAX` atas kolom teksnya langsung lebih
> murah dan tetap benar selama lebarnya seragam — tetapi ia **pecah diam-diam** pada digit ke-7:
> `LAB-RSMMC-1000000` berurutan **sebelum** `LAB-RSMMC-999999` secara leksikografis, sehingga
> nomor berikutnya akan mundur dan bertabrakan. Kegagalannya tidak menimbulkan galat pada hari ia
> terjadi; ia hanya mulai memberi nomor yang salah.

#### 4. Alokasi **berblok**, bukan satu per satu

Ini temuan perancangan yang paling mudah terlewat, dan akibatnya senyap.

`POST /lab-orders/by-examinations` membentuk **beberapa pesanan sekaligus** dalam satu
`SaveChangesAsync`. Entity yang belum tersimpan **tidak terlihat** oleh kueri SQL mentah, sehingga
memanggil alokasi satu per satu di dalam transaksi yang sama akan mengembalikan **nomor yang sama
berulang kali** — lalu ditolak index unik, dan seluruh permintaan gagal.

Layanannya karena itu menyediakan `AllocateAsync(count)` yang mengembalikan `count` nomor
berurutan sekaligus.

#### 5. Kunci konkurensinya hanya berarti di dalam transaksi

`pg_advisory_xact_lock` dilepas saat transaksi berakhir. Bila alokasi dipanggil di luar transaksi
eksplisit, ia memperoleh dan melepas kuncinya **seketika**, dan kuncinya tidak menjaga apa pun.

Pemanggil pola acuannya sudah benar — `PatientEncounterController` membungkusnya
`BeginTransactionAsync`. `LabOrderService` **tidak punya transaksi eksplisit** pada kedua jalur
pembuatannya hari ini, sehingga keduanya wajib dibungkus.

**Index unik tetap menjadi jaring pengaman terakhir.** Kunci mengurangi tabrakan; index yang
membuatnya mustahil.

### `BE-LAB-36` ✅ — Kolom nomor order beserta layanan alokasinya

> **Status: ✅ `SELESAI` — 2026-09-17.** Seluruh butir DoD terpenuhi dan **terbukti terhadap
> database**: 9 pemeriksaan, seluruhnya `PASS`. Laporan:
> [`task/report/backend/BE-LAB-36.md`](../task/report/backend/BE-LAB-36.md).
>
> **Pemeriksaan yang paling menentukan dirancang agar gagal bila implementasinya salah.**
> `POST /by-examinations` lintas tiga disiplin memperoleh `000010`, `000011`, `000012` — tiga
> nomor **berbeda dan berurutan** dari satu panggilan. Alokasi per pesanan, bentuk yang paling
> wajar ditulis orang, akan memberi nomor yang sama tiga kali lalu ditolak index unik.
>
> **Jalur `Down` lalu `Up` membuktikan lebih dari sekadar dapat dibalik:** penomorannya
> **identik** pada penjalanan kedua. Tanpa pemecah seri `Id`, tiga baris berwaktu identik akan
> memperoleh nomor berbeda setiap kali.
>
> **Satu klaim perancangan dikoreksi sesudah diuji, dan koreksinya dibawa ke kode maupun
> roadmap.** Lihat catatan batas jaminan pada bagian perancangan di atas.
>
> **Database kembali persis seperti semula** — 8 pesanan, `000001`..`000008`, nol baris uji
> tersisa, diperiksa dari koneksi baru.

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-17 |
| **Outcome** | Setiap pesanan laboratorium punya nomor yang dapat dibaca, dicetak, dan **disebut lewat telepon** |
| **Requirement/decision** | `LAB-DEC-072` (`approved` 2026-09-16); menutup `LAB-OPEN-033` |
| **Kontrak** | **Nol perubahan kontrak pada task ini.** Menampilkan nomornya menuntut `LAB-API-v1` `r16`, yang diusulkan pada laporan task ini dan **belum disetujui** |
| **Cakupan** | Satu kolom `OrderNumber` pada `LabOrder`; satu `LabOrderNumberService`; satu index unik; satu migration yang **mengisi 5 pesanan lama** lalu menjadikan kolomnya `NOT NULL`; kedua jalur pembuatan dibungkus transaksi eksplisit |
| **Dependency** | Nol. Tidak menunggu task mana pun |
| **Acceptance criteria** | Tidak menambah AC baru; melengkapi prasyarat Label Lab dan kolom `No. Order` pada `BR-50` |
| **Verifikasi** | Migration jalan **maju dan mundur**; seluruh pesanan lama memperoleh nomor berurutan menurut `CreateDateTime`; pesanan baru memperoleh nomor berikutnya; `POST /by-examinations` yang membentuk 3 pesanan memperoleh **3 nomor berbeda dan berurutan**; index unik menolak duplikat; **nol baris dimuat ke memori** dibuktikan dari bentuk kuerinya |
| **Risiko/pemilik** | **Sedang.** Kolom `NOT NULL` pada tabel yang sudah berisi, dan dua jalur tulis yang dibungkus transaksi. Pemilik: Laboratorium |
| **DoD** | Kolom berdiri `NOT NULL` dan unik; seluruh pesanan lama terisi; kedua jalur pembuatan mengalokasikan nomor; alokasi berblok terbukti pada jalur `by-examinations`; celah **tidak** diisi ulang, beserta batas jaminannya yang dilaporkan apa adanya; jalur `Down` terbukti; usul `r16` ditulis lengkap pada laporan |

> **Kenapa `NOT NULL`, padahal `BE-LAB-30` memilih `nullable`.** Ketiga kolom konfirmasi memang
> boleh kosong — pesanan yang belum dikonfirmasi tidak punya konfirmator. Nomor order **tidak**
> punya keadaan "belum": setiap pesanan punya satu sejak lahir. Kolom `nullable` di sini hanya
> akan menyembunyikan jalur tulis yang lupa mengalokasikan, dan modul ini sudah tiga kali
> tertimpa kelas kesalahan yang sama — sesuatu yang berdiri tanpa terisi dan tidak menimbulkan
> galat apa pun sampai seseorang membutuhkannya. **Jalur tulis `LabOrder` terbukti tepat dua**,
> keduanya di `LabOrderService`, dan keduanya disentuh task ini.

**Yang akan dibuka task ini:** Label Lab dan kolom `No. Order` pada `BR-50` — keduanya tetap
tertahan `LAB-SIGN-001` untuk sebab lain, tetapi **bahan nomornya tidak lagi menjadi penahan**.

---

## 6h. Gelombang `MVP-5g` — `r16` dan `r17` dilaksanakan

Ditambahkan 2026-09-17, sesudah pemilik modul menyetujui kedua amandemen pada hari yang sama.

### `BE-LAB-37` ✅ — `r16`: nomor order terbaca dan waktu pengambilan yang dinyatakan

> **Status: ✅ `SELESAI` — 2026-09-17.** 5 pemeriksaan runtime, seluruhnya sesuai. Laporan:
> [`task/report/backend/BE-LAB-37.md`](../task/report/backend/BE-LAB-37.md).
>
> **Temuan yang menghemat pekerjaan:** `VAL-59` **sudah terimplementasi dengan benar** pada
> `ResolvePhysicalReceipt` sejak `BE-LAB-22`; yang kurang hanya pembandingnya, yang diteruskan
> sebagai `collectedAt: null` secara harfiah. Aturannya ada, kodenya benar, datanya yang tidak
> pernah datang.
>
> **Satu batas dilaporkan:** `collectedAt` dipakai sebagai **pembanding**, belum disimpan.
> Menyimpannya ke `LabSpecimen.CollectedAt` akan **ditimpa** tindakan pengambilan — justru
> menghapus data yang hendak diselamatkan. Tiga pilihan jalan keluarnya ada pada laporan §6.

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-17 |
| **Outcome** | Nomor order dapat dibaca konsumen mana pun, dan `VAL-59` dapat ditegakkan penuh |
| **Requirement/decision** | `LAB-DEC-072`; **`LAB-CONFLICT-006` pilihan A**, diputuskan 2026-09-16 |
| **Kontrak** | `LAB-API-v1` **`r16`** bagian 11 — **`approved` 2026-09-17** |
| **Reuse** | Proyeksi `LabOrderService` dan `LabMonitoringService` yang sudah ada — `Extend`, bukan jalur baru |
| **Cakupan** | Ruas `orderNumber` pada `LabOrderListResponse` dan `LabMonitoringItemResponse`; ruas `collectedAt` opsional pada `PlanLabSpecimenRequest` beserta penegakan `VAL-59`. **Nol migration, nol endpoint baru, nol permission baru** |
| **Dependency** | `BE-LAB-36` ✅ — kolomnya sudah berdiri |
| **Acceptance criteria** | `AC-66` menjadi terpenuhi **penuh**; melengkapi prasyarat `FE-LAB-12` |
| **Verifikasi** | `orderNumber` terbaca **dari database** pada kedua jalur; `collectedAt` yang dikirim tersimpan dan `VAL-59` terbukti menolak sesuai matriks; **pemanggil lama yang tidak mengirim `collectedAt` terbukti tetap diterima**; nol ruas lama berubah |
| **Risiko/pemilik** | **Rendah.** Seluruhnya aditif. Pemilik: Laboratorium |
| **DoD** | Kedua ruas respons terbaca dari database; `collectedAt` tersimpan; `VAL-59` tegak beserta pesannya yang dibandingkan kata demi kata terhadap matriks; muatan lama tetap diterima |

> **Satu hal yang wajib diperiksa, bukan diasumsikan.** `VAL-59` membandingkan waktu penerimaan
> fisik terhadap waktu pengambilan. Sesudah `r16`, pembandingnya ada — tetapi **hanya ketika
> pemanggil mengirimnya**. Ketika `collectedAt` kosong, aturannya **tidak menyala**, dan itu sah:
> yang dilarang adalah membandingkan terhadap cap waktu server yang justru lebih akhir. Perilaku
> "tidak menyala" itu wajib **dibuktikan sengaja**, bukan tertinggal sebagai cabang yang tidak
> pernah diuji.

### `BE-LAB-38` ✅ — `r17`: daftar penerimaan lintas pesanan

> **Status: ✅ `SELESAI` — 2026-09-17.** 6 pemeriksaan runtime, 6 `PASS`. Laporan:
> [`task/report/backend/BE-LAB-38.md`](../task/report/backend/BE-LAB-38.md).
>
> **Butir DoD yang ditebalkan dibuktikan DUA ARAH atas satu wadah yang sama:** wadah yang tiba
> 15 Sep dan dicatat 17 Sep **muncul** pada rentang 15 Sep, dan **tidak muncul** pada rentang
> 17 Sep. Implementasi yang keliru memakai `CreateDateTime` akan memberi hasil terbalik persis,
> dan implementasi yang menyaring pada kedua kolom sekaligus akan lolos tanpa pemeriksaan kedua.
>
> **Jalur cadangan ikut teruji:** kelima wadah lama ber-`PhysicallyReceivedAt` `null` terbaca
> pada rentang tanggal pencatatannya.

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-17 |
| **Outcome** | Petugas dapat menelusuri penerimaan yang sudah dicatat, lintas pesanan, menurut waktu kedatangan sebenarnya |
| **Requirement/decision** | `FR-11.5`, `LAB-DEC-042`; `AC-67` |
| **Kontrak** | `LAB-API-v1` **`r17`** bagian 12 — **`approved` 2026-09-17** |
| **Reuse** | Bentuk `LabOrderPagedQuery` beserta proyeksi pagingnya yang sudah berjalan sejak `r5`; penyaring rentang **disalin polanya dari `GetSummaryAsync`** |
| **Cakupan** | Satu endpoint `GET /lab-specimens`, satu query DTO, satu response DTO, satu proyeksi. **Nol migration, nol permission baru** |
| **Dependency** | `BE-LAB-37` — ruas `orderNumber` pada responsnya berasal dari sana |
| **Acceptance criteria** | `AC-67` pada sisi daftar; melengkapi prasyarat `FE-LAB-12` |
| **Verifikasi** | **Wadah yang tiba Senin malam dan dicatat Selasa pagi terbukti muncul pada rentang hari Senin**; `createDateTime` ikut terbaca sehingga selisihnya dapat dihitung; paging dan penyaring status terbukti; baris ber-`IsDelete` tidak ikut |
| **Risiko/pemilik** | **Rendah pada kode, tinggi bila penyaringnya keliru.** Pemilik: Laboratorium |
| **DoD** | Endpoint berdiri sesuai `r17`; **rentang disaring pada `PhysicallyReceivedAt ?? CreateDateTime`, dibuktikan dengan wadah yang kedua waktunya berbeda hari**; kelima ruas tambahan terbaca; nol endpoint lama berubah |

> **Butir DoD yang ditebalkan itu adalah seluruh isi task ini.** Bila penyaringnya keliru memakai
> `CreateDateTime` saja, endpointnya tetap berjalan, tetap mengembalikan baris, dan tetap terlihat
> benar — hanya tanggalnya yang salah. Kegagalan yang tidak menimbulkan galat tidak akan
> ditemukan siapa pun sampai ada yang membandingkannya dengan kertas.

**Yang akan dibuka gelombang ini:** `FE-LAB-12`, dan dengan itu `MVP-5a` tuntas.

---

## 6h-B. `BE-LAB-41` ⛔ — Penyimpanan pengiriman hasil ke pasien

> **Dibuka 2026-11-27.** Penahan di bawah sudah diselesaikan: `LAB-COORD-011` sisi PDF tersedia (QuestPDF) dan sisi
> WhatsApp diganti kirim manual berbantu (`LAB-DEC-279`); `DEC-LAB-011` tertutup sebagai kebijakan (`LAB-DEC-150`, `152`).
> Rancangannya diganti `02-backend-architecture.md` bagian 34; task berlaku: **6aw.4**. Bagian ini dibiarkan sebagai jejak.

> **Dinomori ulang 2026-09-22.** Bagian ini sebelumnya bernomor `6h`, sama dengan gelombang
> `MVP-5g` di atasnya — dua bagian bernomor sama pada satu dokumen 3.800 baris. Ditemukan oleh
> audit kesiapan. **Yang diubah hanya bagian ini**, sebab ketiga rujukan silang yang ada
> (`backend-roadmap` baris 81, laporan `BE-LAB-37`, laporan `BE-LAB-38`) seluruhnya menunjuk
> `6h` yang pertama; bagian ini nol dirujuk siapa pun.

> **Status: ⛔ `TERTAHAN` — dirancang 2026-09-17, sengaja belum dilaksanakan.**
>
> **Rancangannya lengkap** dan ada pada
> [`02-backend-architecture.md`](../02-backend-architecture.md) bagian 13. Yang menahannya bukan
> perancangan, melainkan **dua sisi yang sama-sama kosong**.
>
> **Kenapa tidak dikerjakan sekarang, walaupun kodenya kecil.** Tabel ini hari ini **nol punya
> penulis** — pengirimannya tertahan `LAB-COORD-011`, gerbang pesan dan pembangkit PDF keduanya
> nol pada platform — **dan nol punya pembaca**, karena kolom `Terkirim ke Pasien` adalah kolom
> Datatable Hasil, yaitu `S17`, yang berdiri di atas hasil yang **sudah dirilis**. `LAB-SIGN-001`
> yang dahulu menahannya ditutup 2026-09-17, tetapi `S4` baru boleh **dirancang** — nol hasil
> dirilis hari ini, sehingga pembacanya tetap nol.
>
> **Modul ini sudah membayar harga persis kesalahan itu.** `BE-EXT-04` mendirikan dua kolom
> tanpa jalur tulisnya; 16 dari 16 sesi bernilai `null`, dan `BE-EXT-04b` harus dibuat menyusul
> untuk menutupnya sementara dua task tertahan. Mendirikan tabel ini sekarang mengulangnya
> dengan **kedua sisi** kosong sekaligus — yang tertinggal hanya satu tabel kosong beserta
> migration yang perlu dirawat, untuk kemampuan yang nol dapat dipakai siapa pun.
>
> **Tiga keputusan perancangan yang sudah diambil dan tidak perlu diulang:** counter adalah
> **turunan** dari log, bukan kolom — sehingga angkanya tidak dapat melenceng, dan kegagalan
> tetap meninggalkan jejak walaupun tidak menambah angka; nomor tujuan disimpan sebagai
> **snapshot**, karena nomor pasien yang berubah akan mengubah arti catatan lama tanpa satu pun
> baris disunting; dan **status ketiga sengaja tidak dirancang**, karena ada-tidaknya `Queued`
> ditentukan bentuk gerbang yang belum ada.

| Butir | Isi |
|---|---|
| **Status** | ⛔ **`TERTAHAN`** — rancangan selesai 2026-09-17; nol baris source, nol migration |
| **Outcome** | Setiap pengiriman hasil ke pasien terekam beserta pelaku, waktu, nomor tujuan, dan sebab kegagalannya; angka `Terkirim ke Pasien` diturunkan darinya |
| **Requirement/decision** | `LAB-DEC-066`, `LAB-DEC-067`; `BR-50` butir 6; `RULE-014`, `RULE-016` |
| **Kontrak** | Belum. Ruas counter pada respons dan jalur kirim lahir bersama endpointnya |
| **Reuse** | Pola sub-query pencacahan `SpecimenCount`/`AcceptedSpecimenCount`; pola snapshot `ProcedureNameSnapshot` |
| **Cakupan** | Satu entity `LabResultDelivery`, dua enum, satu configuration, satu migration. **Tanpa** endpoint dan **tanpa** pengirim |
| **Dependency** | **`LAB-COORD-011`** (penulis) dan **`S17`** (pembaca). **Diperbarui 2026-09-17:** `LAB-SIGN-001` yang dahulu menahan `S17` sudah **ditutup** (`LAB-DEC-079`), tetapi sisi pembacanya **belum bergerak** — `S17` menampilkan hasil yang dirilis, dan `S4` baru boleh **dirancang**, belum dibangun. Penahan penulisnya pun utuh. **Alasan menundanya karena itu tidak berubah sedikit pun** |
| **Acceptance criteria** | Diturunkan dari `BR-50` butir 6 ketika slice dibuka |
| **Risiko/pemilik** | Rendah pada kodenya. **Sedang pada waktunya** — dibangun terlalu dini ia mengulang `BE-EXT-04` |
| **DoD** | Log terisi dari jalur kirim yang **benar-benar ada**; counter terbukti cocok dengan isi log; `RequestedByUserId` menulis `null` bukan `Guid.Empty` (peringatan `BE-EXT-05`) |

**Satu peringatan dibawa dari `BE-EXT-05`.** `RequestedByUserId` ber-foreign key ke `AspNetUsers`
dan nullable. Pelaksananya wajib menulis **`null`** ketika pelakunya bukan orang — `Guid.Empty`
melanggar FK, dan kegagalannya **tidak terlihat dari mana pun kecuali log**.

---

## 6i. Gelombang `MVP-6` — Pengisian hasil Mikrobiologi dan Patologi Anatomi

Menurunkan `EPIC-LAB-13` pada [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) bagian 18, dan
[`02-backend-architecture.md`](../02-backend-architecture.md) bagian 14.

| Field | Nilai |
|---|---|
| Kontrak yang berlaku | `LAB-API-v1` **`r24`**, `LAB-VAL-v1` **`r7`**, `LAB-PERM-v1` **rev 6** — ketiganya `approved` 2026-09-18 |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001-r7`) |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` rev 6) |
| Backend SHA saat direncanakan | `5ee03294` |

**Urutan gelombang sudah diputuskan dan berbasis risiko, bukan abjad:**

```text
MVP-6a  BE-LAB-44  data induk        ──┐
        BE-LAB-45  enum + kolom      ──┼── keduanya prasyarat
                                       │
MVP-6b  BE-LAB-46  hasil PA          ←─┘   (butuh BE-LAB-45 saja)
                                       
MVP-6c  BE-LAB-47  tabel Mikro       ←─┘   (butuh BE-LAB-44 + BE-LAB-45)
        BE-LAB-48  jalur hasil Mikro
        BE-LAB-49  pembuktian index parsial
```

> **`MVP-6b` sengaja mendahului `MVP-6c`.** Patologi Anatomi nol bergantung pada data induk mana
> pun, sehingga ia dapat selesai penuh tanpa menunggu siapa pun mengisi daftar organisme.
> Mikrobiologi tidak bisa — layar yang jadi tetapi daftarnya kosong adalah layar yang **tidak
> dapat dipakai**, dan itu keadaan yang sudah dua kali terjadi di modul ini lewat
> `LAB-COORD-006` dan `MST-POS-WRITE`.

> **Dua penahan dibawa ke seluruh task gelombang ini, dan keduanya bukan pekerjaan pelaksana:**
> `LAB-SRC-UNCOMMITTED` — `S4a` yang menjadi pola acuan **nol ada pada commit mana pun**,
> sehingga pelaksana wajib membaca polanya dari working tree, bukan dari Git; dan `LAB-RDY-C04` —
> bukti uji backend tidak dapat dijalankan ulang dari repository, sehingga verifikasi setiap task
> di bawah **wajib berupa pemeriksaan sungguhan terhadap database**, bukan berkas uji yang tidak
> dapat diperiksa siapa pun.

### 6i.1 `BE-LAB-44` — Dua data induk: `LabOrganism` dan `LabAntibiotic`

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-18 — gelombang `MVP-6a`. Dua tabel berdiri, delapan endpoint berjalan, migration **diterapkan**. `AC-98`..`AC-100` terbukti pada database **dan** terhadap aplikasi yang berjalan. **Satu selisih cakupan dilaporkan**: roadmap menulis "tanpa service", tetapi `BACKEND_ENGINEERING_CONTRACT.md` menetapkan Controller → Module Service → DbContext dan berada di atas roadmap pada urutan wewenang. Lihat [`BE-LAB-44.md`](../task/report/backend/BE-LAB-44.md) |
| **Outcome** | Kepala instalasi dapat menambah, mengubah, dan menonaktifkan organisme serta antibiotik lewat aplikasi — **bukan lewat SQL langsung** |
| **Requirement/decision** | `FR-13.6`, `FR-13.7`; `LAB-DEC-084`; `LAB-DC-041`, `LAB-DC-042` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.4; `LAB-PERM-v1` rev 6 bagian 8.2; `LAB-VAL-v1` `r7` (`VAL-91`) |
| **Reuse** | Pola `LabSpecimenType` sepenuhnya — prefix `Lab`, di dalam submodul, `IsActive` bukan hapus, unique parsial pada kode |
| **Cakupan** | Dua model, dua configuration, satu migration, dua controller (8 endpoint). CRUD sederhana memakai `ApplicationDbContext` langsung sesuai konvensi — **tanpa** service |
| **Dependency** | Nol. Ini task paling hulu gelombang ini |
| **Acceptance criteria** | `AC-98` kode organisme dan antibiotik unik dan ditolak bila berulang (`VAL-91`); `AC-99` baris dinonaktifkan **tidak hilang** dan tetap terbaca; `AC-100` **nol endpoint `DELETE`** tersedia pada kedua resource |
| **Verifikasi** | Pemeriksaan sungguhan terhadap database: dua tabel berdiri, index unik parsial pada kedua kode, dan `POST` berulang dengan kode sama menjawab `409` |
| **Risiko/pemilik** | **Rendah pada kodenya, sedang pada kelanjutannya.** Tabel berdiri tidak berarti terisi — lihat 6i.7 |
| **DoD** | Kedua tabel berdiri; kedelapan endpoint berjalan; `AC-98`..`AC-100` terbukti; **nol `DELETE`** |

### 6i.2 `BE-LAB-45` — Perluasan bentuk hasil dan empat kolom `LabExamination`

| Butir | Isi |
|---|---|
| **Status** | ⛔ **`DILEBUR`** ke `BE-LAB-53` pada 2026-09-21 — digantikan, bukan dibatalkan. Lihat bagian 6m. *(status diperbaiki 2026-09-22; blok ini sempat tertinggal `SIAP DIKERJAKAN` sesudah peleburannya)* |
| **Outcome** | Sistem mengenal empat bentuk hasil, dan `LabExamination` punya tempat bagi status temuan serta ketiga ruas narasi Patologi Anatomi |
| **Requirement/decision** | `LAB-DEC-027` (BR-23); `LAB-DEC-080`; `LAB-DC-040` |
| **Kontrak** | `LAB-API-v1` `r24`; `02-backend-architecture.md` bagian 14.9 dan 14.10 |
| **Reuse** | Pola kolom hasil `S4a` pada entity yang sama |
| **Cakupan** | ⚠ **DIPERSEMPIT 2026-09-18 sore.** `LabResultForm` bertambah dua nilai; dua enum baru (`LabMicrobiologyFinding`, `LabSusceptibilityResult`); **SATU** kolom nullable pada `LabExamination` — `MicrobiologyFinding` saja; satu migration. **Ketiga kolom `Pathology*` DICABUT** oleh `LAB-DEC-085` yang memindahkan hasil PA ke tingkat pesanan — lihat `02-backend-architecture.md` bagian 15.1. **Pencabutan ini nol biaya karena task belum dikerjakan**; bila sudah, yang tertinggal tiga kolom `varchar(4000)` tanpa penulis dan tanpa pembaca, persis `BE-EXT-04` |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-101` `Numeric = 1` dan `Choice = 2` **tidak bergeser**, sehingga baris `LabValueBound` yang sudah ada nol terdampak; `AC-102` keempat kolom nullable dan migration berjalan pada tabel berisi data **tanpa menulis ulang satu baris pun**; `AC-103` **nol kolom status hasil bertambah** pada `LabExaminationStatus` |
| **Verifikasi** | Pemeriksaan database: nilai enum lama utuh, keempat kolom ada dan nullable, `LabExaminationStatus` masih berisi **empat** nilai |
| **Risiko/pemilik** | Rendah. Seluruhnya aditif |
| **DoD** | Migration berjalan dan dapat dimundurkan; `AC-101`..`AC-103` terbukti |

> **`AC-103` berbentuk ketiadaan, dan itu disengaja.** Menambahkan `Validated`/`Released` ke
> `LabExaminationStatus` adalah hal yang paling mungkin dilakukan pelaksana dengan niat baik —
> enum itu terasa belum lengkap. `LAB-DEC-080` menolaknya, dan `INV-29` menegakkannya.

### 6i.3 `BE-LAB-46` — Jalur pengisian hasil Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | ❌ **`DIBATALKAN` 2026-09-18** — *(dikoreksi 2026-09-23; blok ini tertinggal `DIBEKUKAN`)*. Ia sempat dibekukan rekonsiliasi bukti putaran 4 (`LAB-EVD-003`) pagi itu, lalu **dibatalkan pada hari yang sama** dan digantikan `BE-LAB-50`, `BE-LAB-51`, `BE-LAB-52` — lihat bagian 6i.6b, yang sudah menuliskannya sejak 2026-09-18. **Blok ini yang tertinggal, bukan keputusannya.** Akibatnya nyata: sapuan status 6ab pada 2026-09-22 membaca blok ini dan mencatat `BE-LAB-46` sebagai satu dari dua task yang "benar-benar masih terbuka", padahal ia nol terbuka sejak empat hari sebelumnya |
| **Outcome** | Patolog dapat menyimpan laporan makroskopik, mikroskopik, dan kesimpulan, lalu membacanya ulang utuh |
| **Requirement/decision** | `FR-13.5`; `LAB-DEC-027` (BR-23 butir 3); `LAB-DC-038` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.3; `LAB-VAL-v1` `r7` (`VAL-83`, `VAL-84`, `VAL-88`, `VAL-89`) |
| **Reuse** | `PUT /lab-examinations/{id}/result` dari `BE-LAB-43` — bentuk permintaan, penurunan waktu dan pelaku dari sesi, dan pola respons |
| **Cakupan** | Dua endpoint, dua DTO, perluasan `LabExaminationService`. **Nol tabel baru, nol migration** |
| **Dependency** | `BE-LAB-45` |
| **Acceptance criteria** | `AC-104` laporan dengan salah satu dari tiga ruas kosong atau hanya spasi **ditolak** `422` (`VAL-88`); `AC-105` jalur `/pathology` pada pemeriksaan berbentuk `Numeric` ditolak `422` (`VAL-84`); `AC-106` `examinedAt` di masa depan ditolak `422` (`VAL-89`); `AC-107` **nol jalur simpan sebagian** — tidak ada endpoint draft |
| **Verifikasi** | Pemeriksaan sungguhan: simpan lalu baca ulang, dan ketiga penolakan di atas benar-benar terjadi |
| **Risiko/pemilik** | Rendah |
| **DoD** | Kedua endpoint berjalan; `AC-104`..`AC-107` terbukti; ketiga ruas narasi **tidak muncul** pada payload logger |

> ### 🧊 DIBEKUKAN 2026-09-18 — jangan dikerjakan sebelum tiga pertentangan diputuskan
>
> Artifact `LAB-EVD-003` *Detail Hasil Patologi Anatomi* dilampirkan pemilik modul pada
> 2026-09-18 dan membantah **tiga hal sekaligus** yang menjadi dasar task ini. Rinciannya pada
> [`05-evidence-reconciliation.md`](../05-evidence-reconciliation.md) bagian 12.
>
> | ID | Yang dibantah |
> |---|---|
> | `REC4-CONF-002` | **Bentuk hasil PA bukan tiga ruas.** Ia bergantung kategori: Histologi/Sitologi Non-Ginekologi 3 ruas, Sitologi Ginekologi 3 ruas berbeda, dan **IHK 10 ruas**. BR-23 hanya mengenal satu bentuk |
> | `REC4-CONF-003` | **Hasil mungkin melekat pada ORDER, bukan pada PEMERIKSAAN.** `RULE-014` artifact: satu order punya **satu hasil terintegrasi** |
> | `REC4-CONF-001` | **Draft / Final / Reopen adalah status hasil**, dan `LAB-DEC-080` yang berumur satu hari menetapkan nol status hasil |
>
> **Nol baris kode sudah ditulis, dan itu satu-satunya sebab temuan ini masih murah.** Mengerjakan
> task ini sekarang berarti mendirikan tiga kolom yang bentuknya, tempatnya, dan siklus hidupnya
> sedang dipertanyakan sekaligus.
>
> **`BE-LAB-45` TIDAK ikut dibekukan**: keempat kolomnya tidak terbantah, yang terbantah
> kecukupannya. Menambah kolom kemudian lebih murah daripada menunda seluruh gelombang.
>
> ---
>
> ### Diperbarui 2026-09-18 sore — ketiga pertentangan SUDAH diputuskan, dan task ini berubah
>
> Amendment pass putaran 8 menutup ketujuh pertentangan `LAB-EVD-003`. **Task ini tetap
> dibekukan, tetapi sebabnya berubah:** bukan lagi menunggu keputusan, melainkan karena
> **keputusannya mengubah rancangannya**.
>
> | Keputusan | Akibat pada task ini |
> |---|---|
> | `LAB-DEC-085` | Hasil PA melekat pada **order**, bukan pemeriksaan. Path endpoint **salah alamat** |
> | `LAB-DEC-086` | Ruas hasil bukan tiga kolom, melainkan **nilai per parameter** dari data induk — **15** parameter |
> | `LAB-DEC-087` | Butuh **data induk pemetaan** `procedure → kategori PA` |
> | `LAB-DEC-088` | Bertambah `FinalizedAt`/`FinalizedByUserId` dan jalur `Reopen`; **bukan** status |
> | `LAB-DEC-090` | Pengisinya **Dokter Lab**, bukan analis |
>
> **Empat kolom `LabExamination` pada `BE-LAB-45` yang menampung narasi PA kini nol dipakai
> Patologi Anatomi.** `MicrobiologyFinding` tetap terpakai. Ketiga kolom narasi perlu ditinjau
> ulang saat `BE-LAB-46` dirancang ulang — **jangan dibangun sebelum itu**.
>
> **Urutan yang wajib dilalui sebelum task ini hidup lagi:** `hospital-domain-architect`
> merancang ulang `S4c` → amandemen `LAB-API-v1` `r25` → `plan-module-delivery` memecah task ini
> menjadi bentuknya yang baru. `r24` bagian 19.3 sudah ditandai `superseded`.

### 6i.4 `BE-LAB-47` — Dua tabel Mikrobiologi beserta index parsialnya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6o dan [`BE-LAB-47.md`](../task/report/backend/BE-LAB-47.md). *(status diperbaiki 2026-09-22; blok ini sempat tertinggal `SIAP DIKERJAKAN`)* |
| **Outcome** | Isolat dan kepekaan antibiotik punya tempat tersimpan, beserta penjaga yang mencegah satu antibiotik diuji dua kali pada isolat yang sama |
| **Requirement/decision** | `FR-13.2`, `FR-13.3`; `LAB-DC-036`, `LAB-DC-037`; `INV-27`, `INV-30`, `INV-31` |
| **Kontrak** | `02-backend-architecture.md` bagian 14.7, 14.8, 14.11; `erd/data-dictionary.md` bagian 14.3, 14.4 |
| **Reuse** | Pola snapshot `ProcedureNameSnapshot`; pola index unik parsial `LabOrderedProcedure` |
| **Cakupan** | Dua model, dua configuration, satu migration. **Tanpa** endpoint |
| **Dependency** | `BE-LAB-44` (FK ke kedua data induk), `BE-LAB-45` |
| **Acceptance criteria** | `AC-108` seluruh FK ber-`DeleteBehavior.Restrict`; `AC-109` index unik `(LabMicrobiologyIsolateId, LabAntibioticId)` **berbentuk parsial** dengan pembatas `IsDelete = false`; `AC-110` snapshot nama organisme dan antibiotik wajib terisi saat baris dibuat |
| **Verifikasi** | Pemeriksaan sungguhan terhadap definisi index di database — **bukan** terhadap kode configuration-nya |
| **Risiko/pemilik** | **Sedang.** Lihat peringatan di bawah |
| **DoD** | Kedua tabel berdiri; `AC-108`..`AC-110` terbukti pada database |

> ### ⚠ `AC-109` adalah butir paling mudah dilewatkan pada seluruh gelombang ini
>
> Penghapusan di sistem ini bersifat **penandaan** (`IsDelete`), bukan penghapusan baris. Index
> unik biasa akan membuat baris yang sudah ditandai hapus **tetap menempati kuncinya** —
> sehingga analis yang salah memilih antibiotik, menghapusnya, lalu memilih antibiotik yang
> **sama** lagi akan ditolak basis data tanpa sebab yang masuk akal baginya.
>
> **Modul ini sudah pernah membayar persis kesalahan ini** lewat `LAB-CONFLICT-005` pada index
> `(SpecimenId, ProcedureId)`. Pembuktiannya dipisahkan menjadi `BE-LAB-49` justru supaya tidak
> ikut tertelan "migration sudah jalan, berarti beres".

### 6i.5 `BE-LAB-48` — Jalur pengisian hasil Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6r dan [`BE-LAB-48.md`](../task/report/backend/BE-LAB-48.md). *(status diperbaiki 2026-09-22; blok ini sempat tertinggal `SIAP DIKERJAKAN`)* |
| **Outcome** | Analis dapat menyimpan status temuan beserta seluruh isolat dan kepekaannya dalam satu tindakan, lalu membacanya ulang utuh |
| **Requirement/decision** | `FR-13.1`..`FR-13.4`, `FR-13.7`, `FR-13.8` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.2; `LAB-VAL-v1` `r7` (`VAL-83`..`VAL-87`, `VAL-89`, `VAL-90`) |
| **Reuse** | Pola transaksi `LabExaminationService`; pola idempoten `PUT` dari `BE-LAB-43` |
| **Cakupan** | Dua endpoint, enam DTO, perluasan `LabExaminationService`. **Nol migration** |
| **Dependency** | `BE-LAB-47` |
| **Acceptance criteria** | `AC-111` permintaan dengan `isolates` **kosong diterima** sebagai hasil yang sah (`FR-13.4`); `AC-112` satu antibiotik dua kali pada isolat yang sama ditolak `422` dan **nol baris tersimpan sebagian** (`VAL-87`); `AC-113` organisme atau antibiotik nonaktif ditolak pada baris **baru**, tetapi hasil lama yang menunjuknya **tetap terbaca utuh** (`VAL-85`, `VAL-86`, `INV-31`); `AC-114` `PUT` berulang **mengganti** seluruh isi, bukan menambah |
| **Verifikasi** | Pemeriksaan sungguhan terhadap database untuk keempatnya, termasuk membuktikan `AC-112` **tidak** meninggalkan baris separuh |
| **Risiko/pemilik** | **Sedang.** `AC-113` menuntut dua perlakuan berbeda untuk data yang sama menurut umurnya, dan itu mudah disederhanakan keliru menjadi satu aturan |
| **DoD** | Kedua endpoint berjalan; `AC-111`..`AC-114` terbukti; payload logger **nol** memuat nama organisme maupun pola resistensi |

### 6i.6 `BE-LAB-49` — Pembuktian index parsial: hapus lalu pilih ulang

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 — lihat bagian 6z dan [`BE-LAB-49.md`](../task/report/backend/BE-LAB-49.md). `AC-115` sempat terbukti separuh; **`LAB-CONFLICT-011` ditutup pemilik modul lewat jalan B pada hari yang sama**, dan AC-nya dipersempit sehingga kini terbukti utuh |
| **Outcome** | Terbukti bahwa analis dapat menghapus satu baris kepekaan lalu memilih antibiotik yang **sama** lagi tanpa ditolak basis data |
| **Requirement/decision** | `INV-27`; `LAB-CONFLICT-005` sebagai pelajaran |
| **Kontrak** | `LAB-VAL-v1` `r7` (`VAL-87`) |
| **Reuse** | — |
| **Cakupan** | **Nol source baru.** Task ini seluruhnya verifikasi berbukti |
| **Dependency** | `BE-LAB-47`, `BE-LAB-48` |
| **Acceptance criteria** | `AC-115` **(dipersempit 2026-09-22, `LAB-CONFLICT-011` jalan B)** urutan **simpan → hapus baris → simpan lagi dengan antibiotik yang sama** berhasil. ~~dan baris lama tetap ada bertanda `IsDelete = true`~~ — **klausa itu DICABUT**: koleksi anak pada tabel ini memang diganti utuh secara fisik, dan jejak perubahannya milik `LabFieldChangeLog` (`LAB-DEC-112`), bukan baris nisan |
| **Verifikasi** | Dijalankan terhadap database sungguhan, dan **hasilnya dilampirkan pada laporan task** |
| **Risiko/pemilik** | **Rendah pada kodenya, tinggi pada akibat bila dilewatkan.** Kegagalannya tidak terlihat sampai analis pertama mengalaminya di meja kerja |
| **DoD** | `AC-115` terbukti dengan bukti yang dapat dibaca ulang |

> **Kenapa ini task tersendiri, bukan satu baris acceptance di dalam `BE-LAB-47`.** Ia memang
> diminta berdiri sendiri — tetapi **bukan** sebagai migration terpisah. Memisahkan index dari
> tabelnya akan meninggalkan jendela waktu ketika duplikat dapat tertulis, dan itu lebih
> berbahaya daripada yang hendak dicegah. Yang dipisahkan adalah **pembuktiannya**, sehingga ia
> tidak dapat ikut tertelan anggapan "migration sudah jalan, berarti beres".

### 6i.6b `BE-LAB-46` ❌ **DIBATALKAN** — digantikan `BE-LAB-50`, `BE-LAB-51`, `BE-LAB-52`

> **`BE-LAB-46` tidak dibekukan lagi; ia dibatalkan.** Rancangannya — dua endpoint atas tiga
> kolom `LabExamination` — **tidak lagi punya dasar**: `LAB-DEC-085` memindahkan hasil PA ke
> tingkat pesanan, dan `LAB-DEC-086` mengganti tiga kolom dengan data induk parameter.
>
> **Nol baris kode terbuang**, sebab nol baris pernah ditulis.

### 6i.6c Gelombang `MVP-6b1` dan `MVP-6b2` — Patologi Anatomi sesudah dirancang ulang

Menurunkan `04-prd-to-mvp.md` bagian 19 dan `02-backend-architecture.md` bagian 15.
Kontrak: **`LAB-API-v1` `r25`**, **`LAB-VAL-v1` `r8`**, **`LAB-PERM-v1` rev 7** —
**ketiganya `approved` 2026-09-18** oleh Yoga Aji Pratama selaku pemilik modul.

> **Gerbang kontrak terbuka; urutannya tetap tidak boleh ditukar.** `BE-LAB-50` kini `SIAP
> DIKERJAKAN`. `BE-LAB-51` dan `BE-LAB-52` **tidak lagi menunggu kontrak** — keduanya menunggu
> **pendahulunya**, dan itu penahan yang berbeda jenis. `MVP-6b1` (data induk) mendahului
> `MVP-6b2` (laporan) karena laporan menunjuk parameter; membalik urutannya berarti mendirikan
> tabel nilai yang menunjuk data induk yang belum ada.

> **Yang TIDAK ikut terbuka oleh persetujuan ini.** `S4e` — memvalidasi dan merilis laporan —
> tetap tertahan `DEC-LAB-011` (`LAB-REQ-013`, dr. Bima Prasetya). Penyimpanan **gambar** PA
> tetap tertahan `DEC-LAB-016`. Ruas sumber HL7 tertahan `LAB-COORD-012`, dan cetak laporan
> bahasa Inggris tertahan `LAB-COORD-013`. **Keempatnya BAGIAN, bukan slice**, dan **nol di
> antaranya menahan `BE-LAB-50`, `BE-LAB-51`, atau `BE-LAB-52`**.

#### `BE-LAB-50` — Empat data induk Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-18 — gelombang `MVP-6b1`. Build hijau 0 error; migration **diterapkan** dan seeder **dijalankan** atas wewenang eksplisit pemilik modul. **`AC-128`..`AC-131` keempatnya terbukti pada database sungguhan**: 4 tabel, 4 index unik yang seluruhnya berpredikat `("IsDelete" = false)`, isi 4 / 15 / **19**, dan pemetaan `0` yang memang disengaja. Lihat [`BE-LAB-50.md`](../task/report/backend/BE-LAB-50.md) |
| **Outcome** | Kepala instalasi dapat mengelola parameter, kategori, keberlakuan, dan **pemetaan jenis pemeriksaan ke kategori PA** lewat aplikasi |
| **Requirement/decision** | `FR-13.11`; `LAB-DEC-086`, `LAB-DEC-087`; `LAB-DC-045`..`048` |
| **Kontrak** | `r25` bagian 20.3; `r8` (`VAL-101`); `rev 7` bagian 9.2 |
| **Reuse** | Pola `LabSpecimenType` dan `BE-LAB-44` sepenuhnya |
| **Cakupan** | Empat model, empat configuration, satu migration, dua controller, **satu seeder untuk tiga data induk tetap**, dan `GET /suggestions` |
| **Dependency** | ✅ Terpenuhi — kontrak `r25`/`r8`/`rev 7` disetujui 2026-09-18 |
| **Acceptance criteria** | `AC-128` keempat index unik **berbentuk parsial**; `AC-129` seeder mengisi kategori 4 baris, parameter 15 baris, keberlakuan **19 pasangan** — dengan **empat** parameter dipakai **dua** kategori; `AC-130` **nol endpoint `DELETE`**; `AC-131` `GET /suggestions` **mengusulkan**, bukan menyimpan sendiri |
| **Verifikasi** | Pemeriksaan sungguhan pada database: keempat tabel, keempat index parsial, dan **isi ketiga data induk tetap** |
| **Risiko/pemilik** | **Sedang.** `AC-129` mudah dibaca sebagai 15 pasangan, bukan 19 — dan selisihnya justru parameter yang dipakai dua kategori |

> ### ⚠ `AC-129` DIKOREKSI 2026-09-18 — dari `21` menjadi `19`, disetujui pemilik modul
>
> **Angka 21 keliru, dan rinciannya sendiri yang membuktikannya.** Baris ini dan
> `02-backend-architecture.md` bagian 15.12 sama-sama membawa rincian *"Histologi 3, Sitologi
> Non-Gin 3, Sitologi Gin 3, IHK 10"* — dan ketiganya ditambah sepuluh berjumlah **19**.
> `LAB-EVD-003` bagian 5.6, satu-satunya bukti sumbernya, juga menghasilkan 19.
>
> **Selisih 19 terhadap 15 ruas adalah EMPAT, bukan enam.** Yang dipakai dua kategori bukan hanya
> `Anjuran` (Sitologi Ginekologi + Imunohistokimia) melainkan juga `Makroskopik`, `Mikroskopik`,
> dan `Kesimpulan` — ketiganya dipakai Histologi **dan** Sitologi Non-Ginekologi. Karena itu
> 15 + 4 = **19**. Catatan risiko di atas benar arahnya sejak semula dan salah angkanya.
>
> Ditemukan `BE-LAB-50` sebelum satu baris seeder ditulis, dilaporkan alih-alih ditambal, dan
> **nol pasangan dikarang** agar cocok dengan 21 — mengarang keberlakuan berarti memunculkan ruas
> pada formulir diagnostik yang nol pernah diminta siapa pun. Lihat
> [`BE-LAB-50.md`](../task/report/backend/BE-LAB-50.md) bagian 2.
| **DoD** | Keempat tabel berdiri dan **tiga di antaranya terisi**; `AC-128`..`AC-131` terbukti |

#### `BE-LAB-51` — Laporan Patologi Anatomi dan konteks klinis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-18 — gelombang `MVP-6b2`. Build hijau 0 error; migration `AddLabPathologyReport` **diterapkan**. **`AC-132`..`AC-135` terbukti pada database sungguhan, dan `AC-133`/`AC-134`/`AC-135` dibuktikan TERBALIK**: nol `IssuedAt`/`EffectiveAt`/status lifecycle, nol kolom `Pathology*` pada `LabExamination`, nol kolom konteks pada `LabOrder`, nol FK menyentuh kolom pelaku. Lihat [`BE-LAB-51.md`](../task/report/backend/BE-LAB-51.md) |
| **Outcome** | Laporan PA per pesanan, nilai per parameter, dan konteks klinis punya tempat tersimpan |
| **Requirement/decision** | `FR-13.10`, `FR-13.12`; `LAB-DEC-085`, `LAB-DEC-088`, `LAB-DEC-091`..`094` |
| **Kontrak** | `02-backend-architecture.md` bagian 15.5-15.7; `erd/data-dictionary.md` bagian 15 |
| **Reuse** | Pola snapshot `ProcedureNameSnapshot`; pola pelaku nullable tanpa FK |
| **Cakupan** | Tiga model, tiga configuration, satu enum, satu migration. **Tanpa** endpoint |
| **Dependency** | ✅ Terpenuhi — `BE-LAB-50` selesai dan migration-nya terterap 2026-09-18 |
| **Acceptance criteria** | `AC-132` ketiga index unik **parsial**; `AC-133` **nol kolom status hasil**, **nol `IssuedAt`/`EffectiveAt`**; `AC-134` **nol `ALTER TABLE`** pada tabel yang sudah berisi data — termasuk `LabOrder` dan `LabExamination`; `AC-135` `AnalystUserId` dan `FinalizedByUserId` **nullable tanpa foreign key**, dan penulisnya menulis `null` bukan `Guid.Empty` |
| **Verifikasi** | Pemeriksaan database; `AC-133` dan `AC-134` dibuktikan **terbalik** |
| **Risiko/pemilik** | Sedang. `AC-135` membawa peringatan `REG-ACTOR-FK` dan `BE-EXT-05` |
| **DoD** | Ketiga tabel berdiri; `AC-132`..`AC-135` terbukti |

#### `BE-LAB-52` — Jalur laporan Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-18 — gelombang `MVP-6b2`. Enam endpoint berjalan; **`AC-136`..`AC-142` ketujuhnya terbukti terhadap aplikasi yang berjalan**, dan DoD logger terbukti **nol** memuat isi laporan maupun konteks klinis. **`AC-136` dibuktikan pada pesanan EMPAT golongan**, bukan dua: 19 pasangan → **15 ruas**, 4 di antaranya bergolongan ganda. **Dua cacat ditemukan pengujian dan diperbaiki**: usulan menggolongkan Imunohistokimia ke Histologi, dan `reopen` tanpa alasan menjawab `400` alih-alih `422`. Lihat [`BE-LAB-52.md`](../task/report/backend/BE-LAB-52.md) |
| **Outcome** | Patolog dapat membaca formulir sesuai kategori, menyimpan, menyelesaikan, dan membuka kembali laporan; dokter pemesan dapat menulis konteks klinis |
| **Requirement/decision** | `FR-13.10`, `FR-13.12`..`FR-13.17` |
| **Kontrak** | `r25` bagian 20.2; `r8` (`VAL-92`..`VAL-100`, `VAL-102`); `rev 7` bagian 9.1 dan 9.3 |
| **Reuse** | Pola transaksi `LabExaminationService`; pola `PUT` idempoten |
| **Cakupan** | Enam endpoint, delapan DTO, satu service baru. **Nol migration** |
| **Dependency** | ✅ Terpenuhi — `BE-LAB-51` selesai dan migration-nya terterap 2026-09-18 |
| **Acceptance criteria** | `AC-136` `GET` mengembalikan **hanya parameter yang berlaku**, dan `Anjuran` muncul **sekali** walau dua kategori memakainya; `AC-137` `finalize` ditolak `422` **beserta daftar ruas yang kosong** (`VAL-95`); `AC-138` `PUT` ditolak `409` ketika sudah final; `AC-139` `reopen` menuntut alasan dan **menaikkan `ReopenCount`** serta meninggalkan jejak; `AC-140` `issuedAt`/`effectiveAt` **hanya keluar sebagai turunan** dan **ditolak bila dikirim pemanggil**; `AC-141` konteks klinis memakai `LabOrder : Update`, **bukan** `LabExamination : Update`; `AC-142` pesanan tanpa pemetaan menjawab daftar parameter kosong **beserta sebabnya** (`VAL-100`) |
| **Verifikasi** | Pemeriksaan sungguhan untuk ketujuhnya, termasuk membuktikan `AC-136` pada pesanan **lintas kategori** — dikerjakan dengan **empat** golongan sekaligus |
| **Risiko/pemilik** | **Sedang-tinggi.** `AC-136` adalah inti `LAB-DEC-086`, dan satu-satunya cara membuktikannya adalah menyiapkan pesanan lintas golongan yang sungguhan |

> ### ⚠ Pasangan golongan pada baris Risiko DIKOREKSI 2026-09-18
>
> Baris itu semula menyebut **"pesanan Histologi + IHK"**, dan pasangan itu **nol membuktikan
> apa pun**: Histologi memakai `{Makroskopik, Mikroskopik, Kesimpulan}`, Imunohistokimia memakai
> sepuluh ruas termasuk `Anjuran`, dan **keduanya nol beririsan**.
>
> Yang benar-benar beririsan ada dua pasang: **Histologi ↔ Sitologi Non-Ginekologi** berbagi
> ketiga ruasnya, dan **Sitologi Ginekologi ↔ IHK** berbagi `Anjuran`. `BE-LAB-52` karena itu
> mengujinya dengan pesanan **empat golongan sekaligus**, yang membuktikan seluruh irisannya
> dalam satu pemeriksaan: **19 pasangan keberlakuan menghasilkan 15 ruas**, empat di antaranya
> bergolongan ganda. Lihat [`BE-LAB-52.md`](../task/report/backend/BE-LAB-52.md) bagian 3.1.
| **DoD** | Keenam endpoint berjalan; `AC-136`..`AC-142` terbukti; **payload logger nol memuat isi laporan maupun konteks klinis** |

### 6i.7 Satu pekerjaan yang bukan pekerjaan programmer, dan ia memblokir `MVP-6c`

| Butir | Isi |
|---|---|
| **Yang dibutuhkan** | Daftar organisme dan panel antibiotik **terisi** |
| **Pemilik** | Kepala instalasi laboratorium bersama `DR-LAB-002` |
| **Kenapa memblokir** | Layar pengisian hasil Mikrobiologi dengan daftar organisme kosong **tidak dapat dipakai sama sekali**, dan tidak dapat diuji selain pada keadaan kosongnya |
| **Kenapa dicatat di roadmap** | `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan tabel data induk yang berdiri tanpa terisi adalah kegagalan yang **sudah berulang dua kali** di modul ini. Menyerahkannya pada "nanti diisi" adalah cara ketiganya terjadi |

**`BE-LAB-44` menyediakan jalannya; ia tidak menyediakan isinya.** Keduanya berbeda, dan hanya
yang pertama dapat diselesaikan pelaksana task.

### 6i.8 Yang sengaja **tidak** menjadi task

| Yang dipertimbangkan | Kenapa tidak |
|---|---|
| Endpoint validasi dan rilis hasil | `S4`, `S4d`, `S4e` tertahan `DEC-LAB-011` |
| Kolom atau enum status hasil | `LAB-DEC-080`, `INV-29`. Ditolak **eksplisit** |
| Penanda `Definitif` pada hasil Mikrobiologi | `LAB-DEC-081` mengeluarkannya dari Rilis 1 |
| Penilaian kritis otomatis | `INV-28`. Percabangannya milik `S5` |
| Tabel dan endpoint lampiran gambar Patologi Anatomi | `DEC-LAB-016` belum dijawab |
| Penomoran blok parafin dan slide Patologi Anatomi | `S2b` belum siap |
| Endpoint antibiogram | Ia **laporan**, dan datanya baru terkumpul sesudah gelombang ini berjalan |

---


---

## 6j. Gelombang `MVP-7` — `S4b` sesudah putaran 9 dan 10

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 16** dan
[`erd/laboratory-operations.md`](../erd/laboratory-operations.md) amandemen 2026-09-21.

| Field | Nilai |
|---|---|
| Kontrak yang berlaku | `LAB-API-v1` **`r26`**, `LAB-VAL-v1` **`r9`**, `LAB-PERM-v1` **rev 8** — ketiganya `approved` 2026-09-21 |
| Masukan | decisions **rev 50**; capability map **rev 4** |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` rev 6) |
| Backend SHA saat direncanakan | `981e002c` |
| Slice | **`S4b` saja.** `S4d` nol task — tertahan `DEC-LAB-011` |

**Urutan gelombang berbasis risiko:**

```text
MVP-7a  BE-LAB-53  enam kolom LabExamination + enum   ──┐  prasyarat semua
                                                        │
MVP-7b  BE-LAB-54  finalize / reopen / consultation   ←─┘
                                                        
MVP-7c  BE-LAB-55  data induk Spesifik Specimen       ──┐
        BE-LAB-56  aturan kritis + evaluator          ──┼── saling bebas
        BE-LAB-57  LabFieldChangeLog + koreksi        ──┘
                                                        
MVP-7d  BE-LAB-58  ruas turunan pada jalur baca       ← butuh 54, 56
        BE-LAB-59  pilihan dokter konfirmator         ← bebas
```

> **`BE-LAB-53` sendirian di gelombang pertama, dan itu disengaja.** Enam kolom dan satu enum
> adalah satu migration yang menyentuh tabel **berisi data**. Menggabungkannya dengan pekerjaan
> lain membuat kegagalan migration menyeret task yang sebenarnya tidak bersalah.

> **Tiga penahan dibawa seluruh gelombang ini, dan nol di antaranya pekerjaan pelaksana:**
> `LAB-OPEN-040` dan `LAB-OPEN-041` menahan **pengisian** dua data induk — tabelnya tetap
> dibangun; `LAB-COORD-014` menahan ketepatan daftar dokter jaga — kolomnya tetap dibangun
> karena jalur jatuhnya sudah dirancang; dan `LAB-RDY-C04` tetap berlaku, sehingga verifikasi
> setiap task **wajib pemeriksaan sungguhan terhadap database**.

### 6j.1 `BE-LAB-53` — Enam kolom `LabExamination` dan enum status temuan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6m dan [`BE-LAB-53.md`](../task/report/backend/BE-LAB-53.md). Cakupannya bertambah oleh peleburan `BE-LAB-45`. *(status diperbaiki 2026-09-22; blok ini tertinggal `SIAP DIKERJAKAN`)* |
| **Outcome** | Hasil Mikrobiologi punya tempat menyatakan dirinya selesai ditulis, dan punya tempat mencatat fakta konsultasi |
| **Requirement/decision** | `LAB-DEC-097`, `LAB-DEC-106`, `LAB-DEC-113`; menutup `ARCH-GAP-LAB-04` |
| **Kontrak** | `LAB-API-v1` `r26` bagian 21.2 |
| **Reuse** | Pola `LabPathologyReport.FinalizedAt`/`FinalizedByUserId`/`ReopenCount` yang **sudah berdiri** — disalin apa adanya, nol bentuk baru ditemukan |
| **Cakupan** | Enam kolom pada `LabExamination`; enum `LabMicrobiologyFinding` (`Normal`/`Positive`/`Negative`); satu migration `AddLabMicrobiologyResultCompletion` |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-158` `FinalizedAt` terisi saat finalize; `AC-176` enum menawarkan tepat tiga nilai dan **tidak** memuat `NeedsAttention` maupun `Critical` |
| **Verifikasi** | Pemeriksaan database: keenam kolom berdiri, `ReopenCount` berdefault `0`, dan migration berjalan pada tabel berisi data **tanpa menulis ulang satu baris pun** |
| **Risiko/pemilik** | **Sedang.** `LabExamination` sudah berisi data produksi; kolom wajib tanpa default akan menolak migration |
| **DoD** | Migration diterapkan; keenam kolom nullable kecuali `ReopenCount`; enum terpisah dari `LabPathologyFindingStatus`; `AC-158` dan `AC-176` terbukti |

### 6j.2 `BE-LAB-54` — `finalize`, `reopen`, dan `consultation`

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6n dan [`BE-LAB-54.md`](../task/report/backend/BE-LAB-54.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | Analis dapat menyatakan penulisan selesai, membukanya kembali sebelum rilis, dan mencatat konsultasi |
| **Requirement/decision** | `LAB-DEC-097`, `LAB-DEC-106` |
| **Kontrak** | `r26` bagian 21.2; `LAB-VAL-v1` `r9` (`VAL-107`, `VAL-108`); `LAB-PERM-v1` rev 8 bagian 10.1 |
| **Reuse** | `LabExamination : Update` dipakai ulang — **nol resource permission baru** |
| **Cakupan** | Tiga endpoint pada `LabExaminationController`; tiga metode pada `LabExaminationService`; dua DTO request |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-158` hasil Final **tetap ditolak** ketika dicoba dikirim, dengan sebab menyebut belum dirilis; `AC-159` reopen mengosongkan `FinalizedAt` dan **nol** baris `S6` tercipta; `AC-169` konsultasi menyimpan tiga fakta dan **nol** tombol pengiriman berubah keadaan |
| **Verifikasi** | Pemeriksaan database dan panggilan sungguhan: `reopen` pada hasil yang belum pernah `finalize` menjawab `422` (`VAL-107`); `consultedAt` masa depan menjawab `422` (`VAL-108`) |
| **Risiko/pemilik** | **Sedang, dan bukan pada kodenya.** Godaan terbesar adalah memperlakukan `Simpan Final` sebagai rilis. `AC-158` sengaja menguji **penolakan pengirimannya**, bukan hanya terisinya kolom |
| **DoD** | Ketiga endpoint berjalan; `consultedByUserId` dan `finalizedByUserId` **diturunkan dari sesi**, bukan dari request; `AC-158`, `AC-159`, `AC-169` terbukti |

### 6j.3 `BE-LAB-55` — Data induk Spesifik Specimen

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6t dan [`BE-LAB-55.md`](../task/report/backend/BE-LAB-55.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | Kepala instalasi dapat mengelola rincian specimen, dan satu specimen dapat menunjuk lebih dari satu rincian |
| **Requirement/decision** | `LAB-DEC-098`, `LAB-DEC-099`; menegakkan `LAB-DEC-040` |
| **Kontrak** | `r26` bagian 21.5; `LAB-VAL-v1` `r9` (`VAL-104`, `VAL-105`, `VAL-111`); `LAB-PERM-v1` rev 8 |
| **Reuse** | Pola `LabSpecimenTypeService` sepenuhnya — `master-data-endpoint-standard`, `IsActive` bukan hapus, unique **parsial** pada kode |
| **Cakupan** | `LabSpecimenDetailType` + `LabSpecimenDetail`; dua configuration; satu service; satu controller (8 endpoint) |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-160` satu specimen menunjuk lebih dari satu rincian dan nilai ketikan bebas ditolak; `AC-161` `Lainnya` **tidak** membuat nilai tetap baru — nol baris `LabSpecimenDetailType` bertambah |
| **Verifikasi** | Pemeriksaan database: index unik **parsial** pada `DetailTypeCode` dan pada `(LabSpecimenId, LabSpecimenDetailTypeId)`; `POST` berulang dengan kode sama menjawab `409` |
| **Risiko/pemilik** | **Rendah pada kodenya, sedang pada kelanjutannya.** Tabel berdiri tidak berarti terisi — `LAB-OPEN-040` menahan isinya, dan datasetnya belum pernah dibaca blueprint |
| **DoD** | Kedua tabel berdiri; kedelapan endpoint berjalan; **nol** endpoint yang membuat baris dari halaman hasil; `AC-160` dan `AC-161` terbukti |

### 6j.4 `BE-LAB-56` — Aturan kritis dan evaluatornya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6u dan [`BE-LAB-56.md`](../task/report/backend/BE-LAB-56.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | `DR-LAB-002` dapat menetapkan kombinasi yang kritis, dan penanda menyala tanpa satu angka pun dihardcode |
| **Requirement/decision** | `LAB-DEC-103`; mempersempit `INV-28` |
| **Kontrak** | `r26` bagian 21.6; `LAB-VAL-v1` `r9` (`VAL-106`); `LAB-PERM-v1` rev 8 bagian 10.2 |
| **Reuse** | Pola data induk `LabOrganism`; **tetapi hak aksesnya berbeda** — tulisnya dipegang wewenang klinis, bukan kepala instalasi |
| **Cakupan** | `LabMicrobiologyCriticalRule`; satu configuration; `LabMicrobiologyCriticalRuleService` termasuk `EvaluateAsync`; satu controller (5 endpoint) |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-166` penanda **tidak menyala** saat aturan kosong **dan** `criticalRuleAvailable` bernilai salah; `AC-167` `R` yang tidak cocok aturan **tidak** menyalakan penanda |
| **Verifikasi** | Pemeriksaan database dan panggilan sungguhan: baris beraturan ketiga ruas kosong menjawab `422` (`VAL-106`); dengan nol baris aturan, respons hasil memuat `criticalRuleAvailable` bernilai salah |
| **Risiko/pemilik** | **Tinggi, dan bukan teknis.** Ini permukaan keselamatan pasien. Dua kesalahan yang paling mungkin: menyimpan `IsCritical` sebagai kolom, dan membiarkan layar diam ketika aturan kosong. Keduanya diuji langsung |
| **DoD** | Tabel berdiri; kelima endpoint berjalan; hak tulis pada wewenang klinis; **`IsCritical` nol disimpan** — dihitung `EvaluateAsync`; `AC-166` dan `AC-167` terbukti |

### 6j.5 `BE-LAB-57` — `LabFieldChangeLog` dan koreksi specimen

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6v dan [`BE-LAB-57.md`](../task/report/backend/BE-LAB-57.md) |
| **Outcome** | Petugas dapat mengoreksi specimen dari halaman hasil, dan nilai lamanya tetap terbaca |
| **Requirement/decision** | `LAB-DEC-107`, `LAB-DEC-112` |
| **Kontrak** | `r26` bagian 21.4; `LAB-VAL-v1` `r9` (`VAL-109`, `VAL-110`); `LAB-PERM-v1` rev 8 bagian 10.3 |
| **Reuse** | `LabSpecimen : Update` dipakai ulang — nol resource baru |
| **Cakupan** | `LabFieldChangeLog` + configuration; `LabFieldChangeRecorder`; `ApplyCorrectionAsync` pada `LabSpecimenService`; dua endpoint — **dikerjakan pada `LabSpecimenCorrectionService` tersendiri, lihat 6v** |
| **Dependency** | `BE-LAB-53`, `BE-LAB-55` — `detailTypeIds` pada request menunjuk tabel yang dibangun `BE-LAB-55` |
| **Acceptance criteria** | `AC-170` koreksi berjejak dan sesudah Final menjadi baca-saja; `AC-175` satu koreksi menambah **satu** baris jejak ruas dan **nol** baris `LabTransitionHistory` |
| **Verifikasi** | Pemeriksaan database: sesudah mengubah jenis specimen, `LabFieldChangeLog` bertambah satu baris bernilai lama, dan `LabTransitionHistory` **tidak bertambah**; koreksi pada hasil yang sudah Final menjawab `422` (`VAL-109`) |
| **Risiko/pemilik** | **Sedang.** `PATCH` sebagian mudah keliru diterapkan sebagai `PUT` penuh, yang akan menghapus ruas yang tidak dikirim |
| **DoD** | Tabel berdiri tanpa cascade dari mana pun; kedua endpoint berjalan; **hanya ruas yang benar-benar berubah** yang tercatat; `AC-170` dan `AC-175` terbukti |

### 6j.6 `BE-LAB-58` — Ruas turunan pada jalur baca hasil

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 — lihat bagian 6y dan [`BE-LAB-58.md`](../task/report/backend/BE-LAB-58.md). **`AC-183` tetap terbuka**, tertahan `DEC-LAB-011` |
| **Outcome** | Layar hasil memperoleh waktu, nama analis, keadaan kelengkapan, dan penanda kritis tanpa menghitung sendiri |
| **Requirement/decision** | `LAB-DEC-096`, `LAB-DEC-097`, `LAB-DEC-103`, `LAB-DEC-105`, `LAB-DEC-106` |
| **Kontrak** | `r26` bagian 21.3 |
| **Reuse** | `GET /{id}/result/microbiology` yang sudah dikontrakkan `r24`; amandemen ini **memperluas responsnya**, bukan membuat jalur baru |
| **Cakupan** | Delapan ruas turunan pada `LabMicrobiologyResultResponse`; pemanggilan `EvaluateAsync` per baris kepekaan |
| **Dependency** | `BE-LAB-54` (`FinalizedAt`), `BE-LAB-56` (`EvaluateAsync`) |
| **Acceptance criteria** | `AC-157` kedua waktu **tidak dapat diketik** — dikirim pada request pun diabaikan; `AC-168` `analystName` sama dengan penyimpan dan `analystUserId` palsu diabaikan |
| **Verifikasi** | Panggilan sungguhan: kirim `effectiveAt`, `issuedAt`, dan `analystUserId` palsu pada `PUT`, lalu baca ulang — ketiganya **tidak berubah** |
| **Risiko/pemilik** | **Rendah pada bentuknya, sedang pada kinerjanya.** Setiap pembacaan ikut membaca tabel aturan; tabelnya kecil dan boleh di-cache per permintaan |
| **DoD** | Kedelapan ruas tersaji; nol di antaranya diterima pada request mana pun; `AC-157` dan `AC-168` terbukti |

> **Cakupan task ini BERTAMBAH sesudah roadmap ditulis, dan itu perlu dibaca sebelum
> dikerjakan.** `r27` bagian 22.3 menambahkan ruas turunan di luar delapan milik `r26` 21.3:
> `labReportNumber`, `printReceivedAt`, `printCompletedAt`, `consultantLabel`,
> `consultantName`, `standingNote`, `authorizingOfficerName`, `validatedByName`,
> `usesSusceptibilitySet`, `breakpointAvailable`, beserta lima ruas snapshot pada setiap baris
> kepekaan. Seluruh **sumbernya sudah berdiri** — `BE-LAB-60`..`63` membangunnya.
>
> **Dua AC ikut pindah ke sini** (dikoreksi 2026-09-22): `AC-181` tanggal cetak
> (`LAB-DEC-118`) dan `AC-183` petugas otorisasi (`LAB-DEC-120`). Traceability sempat mencatat
> keduanya milik `BE-LAB-63`, padahal 63 hanya menyediakan sumbernya.
>
> **`AC-183` tidak dapat ditutup task ini.** `authorizingOfficerName` diisi **perilis**, dan
> rilis milik `S4d` yang tertahan `DEC-LAB-011`. Ruasnya dibangun sekarang dan **tampil
> kosong** — itu memang yang diminta `LAB-DEC-120`.

### 6j.7 `BE-LAB-59` — Pilihan dokter konfirmator beserta jalur jatuhnya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 — lihat bagian 6x dan [`BE-LAB-59.md`](../task/report/backend/BE-LAB-59.md) |
| **Outcome** | Petugas dapat memilih dokter konfirmator **walaupun** jadwal jaga belum pernah diisi siapa pun |
| **Requirement/decision** | `LAB-DEC-111`; menggantikan butir 2 `LAB-DEC-108` |
| **Kontrak** | `r26` bagian 21.7 |
| **Reuse** | `TrxOnCallAssignment` → `MstDoctor.WorkforceProfileId` → `MstDoctor` — **rantainya sudah lengkap** pada satu `ApplicationDbContext`. Nol tabel baru, nol jembatan baru |
| **Cakupan** | `LabConfirmingDoctorResolver`; satu endpoint baca; satu DTO response |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-173` ketika jadwal jaga terisi, hanya dokter itu ditawarkan beserta nomor WhatsApp-nya; `AC-174` ketika jadwal jaga **kosong**, pemilih tetap dapat dipakai dan `onDutyScheduleAvailable` bernilai salah |
| **Verifikasi** | Panggilan sungguhan pada **dua keadaan**: dengan satu baris `TrxOnCallAssignment` aktif, dan dengan nol baris |
| **Risiko/pemilik** | **Sedang, dan risikonya pengujian — bukan kode.** `AC-174` adalah keadaan yang **pasti terjadi lebih dulu** karena `TrxOnCallAssignment` nol punya endpoint pengisi (`LAB-COORD-014`). Menguji hanya keadaan "jadwal terisi" akan meloloskan slice yang tidak dapat dipakai pada hari pertama |
| **DoD** | Endpoint berjalan; **nol** baris disalin ke tabel Laboratorium; kedua keadaan terbukti lewat `AC-173` dan `AC-174` |

### 6j.8 Data induk awal gelombang ini

| Data induk | Isi awal | Pengisi | Penahan |
|---|---|---|---|
| `MstMeasurement` | **Enam baris** bertanda `IsForLaboratory`: `swab`, `preparat`, `potong`, `item`, `isolat`, `vial` | Seeder Laboratorium | Nol. `MeasurementController` punya `POST`/`PUT`/`DELETE` lengkap |
| `LabSpecimenDetailType` | **Nol baris** | Kepala instalasi | `LAB-OPEN-040` — dataset belum diserahkan |
| `LabMicrobiologyCriticalRule` | **Nol baris** | `DR-LAB-002` | `LAB-OPEN-041` — penilaian klinis |

> **Dua dari tiga kosong, dan itu bukan pekerjaan yang terlupa.** Keduanya memuat penilaian.
> Mengisinya dengan tebakan pelaksana berarti menaruh keputusan klinis di dalam seeder.
> `AC-166` ada justru untuk memastikan layar menyatakan kekosongan itu dengan jujur.

### 6j.9 Yang TIDAK menjadi task gelombang ini

| Yang dikecualikan | Alasan |
|---|---|
| Validasi dan rilis Mikrobiologi | `S4d`, tertahan `DEC-LAB-011` |
| Pengiriman hasil dan pembangkit PDF | `LAB-COORD-011` |
| Ruas dan endpoint `HL7` | `LAB-DEC-109` |
| Cetak dwibahasa | `LAB-COORD-013` |
| Endpoint tulis `TrxOnCallAssignment` | `LAB-COORD-014`, milik `human-resource` |
| Aturan isolat pada status temuan `Negatif` | `LAB-OPEN-042` — usulan arsitektur, bukan keputusan pemilik modul |

---

## 6k. Gelombang `MVP-7b` — `S4b` sesudah bukti cetak

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 17**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r27`**, `LAB-VAL-v1` **`r10`**, `LAB-PERM-v1` **rev 9** — ketiganya `approved` 2026-09-21 |
| Masukan | decisions **rev 52**; `LAB-EVD-005`, `LAB-EVD-006` |
| Backend SHA | `981e002c` |

### ⚠ `BE-LAB-53` BERUBAH CAKUPAN — baca sebelum mengerjakannya

`BE-LAB-53` pada gelombang `MVP-7a` ditulis sebelum bukti cetak datang. Cakupannya **bertambah
tiga kolom dan tiga enum**:

| Semula (`MVP-7a`) | Bertambah (`MVP-7b`) |
|---|---|
| `FinalizedAt`, `FinalizedByUserId`, `ReopenCount` | `ResultQualifier` |
| `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt` | `CultureType` |
| Enum `LabMicrobiologyFinding` | `SusceptibilityMethod` |
| — | Enum `LabResultQualifier`, `LabCultureType`, `LabSusceptibilityMethod` |

**Ketiga kolom baru nullable**, dan itu disengaja — lihat bagian 17.7. Migration-nya tetap
satu, `AddLabMicrobiologyResultCompletion`. AC-nya bertambah `AC-177`.

### Urutan gelombang

```text
MVP-7b-1  BE-LAB-60  breakpoint + DiscContentUg   ──┐
                                                    │
MVP-7b-2  BE-LAB-61  interpreter                  ←─┘  (butuh 60)
MVP-7b-3  BE-LAB-62  profil katalog Mikrobiologi     (bebas)
          BE-LAB-63  pengaturan disiplin + no. cetak (bebas)
```

### 6k.1 `BE-LAB-60` — Data induk breakpoint dan kandungan cakram

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6p dan [`BE-LAB-60.md`](../task/report/backend/BE-LAB-60.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | `DR-LAB-002` dapat menetapkan rentang breakpoint, dan panel antibiotik membawa kandungan cakramnya |
| **Requirement/decision** | `LAB-DEC-122` |
| **Kontrak** | `r27` bagian 22.5; `LAB-VAL-v1` `r10` (`VAL-115`, `VAL-119`); `LAB-PERM-v1` rev 9 |
| **Reuse** | Pola `LabOrganism`; hak tulis mengikuti pola aturan kritis `BE-LAB-56` — **wewenang klinis, bukan kepala instalasi** |
| **Cakupan** | `LabSusceptibilityBreakpoint` + configuration; kolom `DiscContentUg` pada `LabAntibiotic`; satu service; satu controller (5 endpoint); migration `AddLabMicrobiologyPrintAndBreakpoint` |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-185` mengubah breakpoint di data induk **tidak mengubah** baris hasil lama yang sudah ber-snapshot |
| **Verifikasi** | Pemeriksaan database: index unik **parsial** atas `(LabOrganismId, LabAntibioticId)`; `lowerMm > upperMm` menjawab `422`; pasangan berulang menjawab `409` |
| **Risiko/pemilik** | **Tinggi, dan bukan teknis.** Angka breakpoint menentukan pasien mendapat antibiotik yang benar. Menggeser batas bawah dari `13` ke `12` mengubah sebagian hasil dari `R` menjadi `I` **tanpa satu pun hasil disunting** |
| **DoD** | Tabel dan kolom berdiri; kelima endpoint berjalan; hak tulis pada wewenang klinis; `AC-185` terbukti |

### 6k.2 `BE-LAB-61` — Penghitung interpretasi dan penimpaannya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6q dan [`BE-LAB-61.md`](../task/report/backend/BE-LAB-61.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | Analis tidak lagi mengetik `S`/`I`/`R`; sistem menghitungnya, dan penimpaan tercatat beserta alasannya |
| **Requirement/decision** | `LAB-DEC-123`, `LAB-DEC-115`, `LAB-DEC-128` |
| **Kontrak** | `r27` bagian 22.2 dan 22.4; `LAB-VAL-v1` `r10` (`VAL-112`, `VAL-113`, `VAL-114`, `VAL-116`) |
| **Cakupan** | `LabSusceptibilityInterpreter`; tujuh kolom pada `LabIsolateSusceptibility`; perluasan `LabExaminationService`; ruas turunan `breakpointAvailable` |
| **Dependency** | `BE-LAB-60` |
| **Acceptance criteria** | `AC-186` ketiga batas terbukti — zona 11 pada 12-16 → `R`, 13 pada 12-15 → `I`, 32 pada 13-16 → `S`; `AC-187` penimpaan tanpa alasan ditolak dan `ComputedResult` asli tetap tersimpan; `AC-191` zona `0` menghasilkan `R`, zona kosong **nol** menghasilkan interpretasi |
| **Verifikasi** | Pengujian unit atas ketiga batas **beserta batas tepatnya** — zona persis sama dengan `lowerMm` dan persis sama dengan `upperMm`; lalu panggilan sungguhan dengan breakpoint **nol baris** yang memaksa `result` wajib (`VAL-114`) |
| **Risiko/pemilik** | **Tertinggi pada gelombang ini.** Tiga jebakan: salah tanda pada batas (`<` versus `<=`), memperlakukan zona `0` sebagai kosong, dan lupa menyimpan `ComputedResult` sehingga penimpaan kehilangan pembandingnya |
| **DoD** | Ketiga AC terbukti; `ComputedResult` tersimpan berdampingan dengan `Result`; **`result` diterima tetapi tidak wajib** kecuali breakpoint kosong |

### 6k.3 `BE-LAB-62` — Profil Mikrobiologi katalog

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-21 — lihat bagian 6s dan [`BE-LAB-62.md`](../task/report/backend/BE-LAB-62.md). *(status diperbaiki 2026-09-22; blok ini tertinggal `MENUNGGU PENDAHULU`)* |
| **Outcome** | Kepala instalasi menentukan pemeriksaan mana memakai set bakteri |
| **Requirement/decision** | `LAB-DEC-125` |
| **Kontrak** | `r27` bagian 22.6; `LAB-VAL-v1` `r10` (`VAL-118`) |
| **Reuse** | Pola `LabProcedurePathologyCategory` **sepenuhnya** — termasuk menunjuk `MstProcedure` dari sisi Laboratorium |
| **Cakupan** | `LabProcedureMicrobiologyProfile` + configuration; satu service; satu controller (5 endpoint) |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-189` pemeriksaan tanpa profil set bakteri **nol menampilkan** bagian isolat, dan mengirimnya menjawab `422` |
| **Risiko/pemilik** | **Rendah pada kodenya, sedang pada kelanjutannya.** Tabel berdiri tidak berarti terpetakan — selama kosong, **nol pemeriksaan** akan menampilkan set bakteri |
| **DoD** | Tabel berdiri; kelima endpoint berjalan; **nol kolom ditambahkan ke `MstProcedure`**; `AC-189` terbukti |

### 6k.4 `BE-LAB-63` — Pengaturan disiplin dan nomor cetak

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 — lihat bagian 6w dan [`BE-LAB-63.md`](../task/report/backend/BE-LAB-63.md). **Satu batas diketahui: `LAB-OPEN-043`** |
| **Outcome** | Footer cetak tiap disiplin punya sumbernya, dan setiap pesanan punya nomor yang dipakai laboratorium hari ini |
| **Requirement/decision** | `LAB-DEC-117`, `LAB-DEC-119`, `LAB-DEC-127` |
| **Kontrak** | `r27` bagian 22.3 dan 22.7 |
| **Reuse** | `LabOrderNumberService` sebagai pola alokasi — **dengan satu perbedaan:** penghitungnya per disiplin per tahun, bukan global |
| **Cakupan** | `LabDisciplineSetting` + configuration + seeder tiga baris; kolom `LabReportNumber` pada `LabOrder`; `LabReportNumberService`; satu controller (4 endpoint, **nol `POST`, nol `DELETE`**) |
| **Dependency** | `BE-LAB-53` |
| **Acceptance criteria** | `AC-180` dua nomor berbeda pada satu pesanan dan keduanya terbaca; `AC-182` mengubah nama konsultan mengubah footer tetapi **tidak** mengubah pemegang wewenang klinis |
| **Verifikasi** | Pemeriksaan database: index unik parsial atas `(Discipline, Tahun, Nomor)`; `OrderNumber` **tetap utuh** dan tetap menjadi sumber barcode |
| **Risiko/pemilik** | **Sedang.** Godaan terbesar mengubah `OrderNumber` menjadi format cetak. `LAB-DEC-117` menolaknya — layanan alokasi, index, dan barcode sudah berjalan di atasnya |
| **DoD** | Tiga baris pengaturan ter-seed dari `LAB-EVD-005`; nomor cetak teralokasi per disiplin per tahun; `AC-180` dan `AC-182` terbukti |

### 6k.5 Data induk awal gelombang ini

| Data induk | Isi awal | Penahan |
|---|---|---|
| `LabDisciplineSetting` | **Tiga baris di-seed** — label dan nama konsultan terbaca langsung dari `LAB-EVD-005`, bukan tebakan | Nol |
| `MstMeasurement` | Dua baris: `ug/mL`, `mg/L` | Nol |
| `LabAntibiotic.DiscContentUg` | **Nol diisi** — angka pada `LAB-EVD-006` contoh, bukan daftar resmi | Butuh daftar panel resmi |
| `LabSusceptibilityBreakpoint` | **Nol baris** | `DR-LAB-002` |
| `LabProcedureMicrobiologyProfile` | **Nol baris** | Butuh daftar pemeriksaan ber-set-bakteri |

### 6k.6 Yang TIDAK menjadi task

Susunan cetak dua isolat berantibiogram, kalimat hasil nol pertumbuhan, pengulangan kop
halaman kedua, dan kategori Patologi Anatomi lain — **keempatnya belum pernah terlihat**
(`LAB-OPEN-039`). Menebaknya mengulang persis kesalahan `LAB-DEC-116`.
## 7. Ringkasan Status Task

> **Riwayat per 2026-09-17.** Status terkini ada di bagian **0** (per 2026-10-14).

| Task | Gelombang | Slice | Status rencana | Penahan spesifik |
|---|---|---|---|---|
| `BE-LAB-26` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Tabel berdiri dan diterapkan ke `QuilvianNewDevYoga`; unique parsial ditolak `23505`, `Restrict` ditolak `23503` **terisolasi beserta langkah kontrolnya**; jalur `Down` lalu `Up` terbukti — [laporan](../task/report/backend/BE-LAB-26.md) | Tidak ada. `LabExamination` terbukti tidak berubah satu baris pun |
| `BE-LAB-27` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Endpoint berdiri; pemecahan **dijalankan sungguhan**: 4 pemeriksaan lintas 3 disiplin → 3 pesanan, sedisiplin berkumpul, cito melekat per pemeriksaan; `VAL-64`..`67` keempatnya `422`; `T-88a` endpoint lama terbukti tidak berubah — [laporan](../task/report/backend/BE-LAB-27.md) | Ruas `clinicalNote` **ditutup 2026-09-15**: **dicabut** dari kontrak lewat `r11` atas keputusan pemilik modul, bukan diberi kolom. Dasarnya nol peminta — `FE-LAB-14`, satu-satunya layar yang memanggil endpoint ini, tidak memuat kotak catatan klinis. Nol dampak kode: `ClinicalNote` nol kemunculan di modul Laboratorium. Task ini **tidak perlu dikerjakan ulang** |
| `BE-LAB-28` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. `VAL-68` menolak `422` dan `VAL-69` menolak `409`, keduanya dibandingkan kata demi kata terhadap matriks; permintaan yang berwadah ditandai `Fulfilled` beserta tautannya, yang belum terbaca menunggu. **Pesanan lama terbukti tidak tersentuh, beserta baris kontrolnya** — [laporan](../task/report/backend/BE-LAB-28.md) | Pembatalan **pesanan** tidak menyentuh baris terpesan — batas yang sengaja tidak dilewati, menuntut keputusan yang belum diambil. Satu penafsiran dilaporkan: permintaan yang sudah dibatalkan diperlakukan tidak ada pada daftar terpesan |
| `BE-LAB-29` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Satu ekspresi diubah; jalur tulis `LabOrder` terbukti **tepat satu** di seluruh aplikasi; katalog 10 dari 10 tergolong — [laporan](../task/report/backend/BE-LAB-29.md) | Tidak ada. `LAB-CONFLICT-007` **ditutup**. Dua baris data lama sengaja tidak diperbaiki — perubahan data, wewenangnya terpisah |
| `BE-EXT-04` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Dua kolom nullable berdiri dan diterapkan; **`T-93a` terbukti: 16 sesi kiosk utuh, 15 masih cocok ke pasien, nol kolom baru terisi**; jalur `Down` terbukti — [laporan](../task/report/backend/BE-EXT-04.md) | Tidak ada. **Jalur baca baru tidak jadi dibuat** — `GET /options` yang sudah ada tinggal ditambah penyaring tujuan |
| `BE-LAB-30` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Ketiga kolom berdiri dan **diterapkan ke `QuilvianNewDevYoga`**; ketiganya `nullable` tanpa nilai bawaan; foreign key `Restrict` ke `MstDoctor` beserta indexnya berdiri; jalur `Down` lalu `Up` terbukti; **5 pesanan lama utuh dan ketiga kolom barunya `null`** — [laporan](../task/report/backend/BE-LAB-30.md) | Tidak ada. Nilai enum sengaja `Confirmed = 9`, bukan `3`, supaya tiga dari lima pesanan yang sudah tersimpan tidak berubah artinya. Satu baris di luar cakupan: label `Dikonfirmasi` pada `LabFilterMetadataFactory`, supaya pilihan penyaring tidak berbahasa Inggris |
| `BE-LAB-31` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Endpoint `POST /lab-orders/{id}/confirm` berdiri sesuai `r12`; `VAL-70`..`VAL-73` **keempatnya terbukti menolak** sesuai matriks; konfirmator dan waktu **diturunkan server** dan ruasnya memang tidak ada pada DTO; `T-97c` terbukti dari database — [laporan](../task/report/backend/BE-LAB-31.md) | **`AC-94` dan `AC-95` terpenuhi sebagian** — bagian "terbaca/tampil pada daftar" tertahan celah kontrak: `r12` tidak menambah ruas respons, sehingga **`FE-LAB-15` belum dapat dimulai**. Usul `r13` berisi lima ruas ada pada laporan bagian 7.2. Satu celah gelombang ditutup di sini: turunan `Confirmed` → `Accepted` yang tidak dimiliki task mana pun |
| `BE-LAB-32` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. `VAL-74` menolak `422` dan `VAL-75` menolak `409` sesuai matriks; alasan terbaca kembali dari jejak audit dan terbukti dirapikan; **`T-97b` membuktikan `Requested` dan `Confirmed` tetap dapat dibatalkan**. Nol kolom baru — [laporan](../task/report/backend/BE-LAB-32.md) | **Hitungan dampak dilaporkan sebelum aturan ditegakkan**, sebagaimana diwajibkan DoD: **3 pesanan** kehilangan jalur pembatalan (`Accepted` 2, `InProcess` 1, `OnHold` 0), tetapi **0 pembatalan pernah terjadi**, **0 layar frontend memanggilnya**, dan hanya **1 pemanggil backend**. Sisa risiko: ketiga pesanan itu tidak punya jalur apa pun sampai aturan koreksi `LAB-P0-003` diputuskan; dan database selain `QuilvianNewDevYoga` **belum diperiksa** |
| `BE-LAB-33` ✅ | `MVP-5d` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Kelima ruas `r13` terbaca dari database pada jalur daftar maupun detail; pesanan yang belum dikonfirmasi terbukti mengembalikan kelimanya `null`; nama konfirmator terbukti memakai jalur yang **sama** dengan `RequestedByName`. Sepuluh pemeriksaan, sepuluh `PASS` — [laporan](../task/report/backend/BE-LAB-33.md) | Nol migration, nol endpoint baru, nol permission baru. **`FE-LAB-15` kini terbuka sepenuhnya.** `FE-LAB-17` **tetap tertahan** — `r13` hanya menutup penahan tanda tangannya. Sisa risiko: kedua sub-query terjemahan nama belum diukur pada daftar besar (database uji hanya 5 pesanan) |
| `BE-LAB-34` ✅ | `MVP-5d` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Tiga ruas `r14` terbaca dari database lewat endpoint daftar pantau yang **benar-benar dipakai** ketiga menu pemeriksaan; pesanan belum dikonfirmasi mengembalikan ketiganya `null`; ruas lama terbukti tidak berubah. 15 pemeriksaan, 15 `PASS` — [laporan](../task/report/backend/BE-LAB-34.md) | **Koreksi atas sasaran `r13`.** `BE-LAB-33` benar terhadap kontraknya; kontraknya yang menyebut DTO keliru — ketiga menu membaca grup `Lab Monitoring`, bukan `LabOrderListResponse`. **`FE-LAB-15` kini nol penahan.** Sisa risiko: ruas `r13` pada `GET /lab-orders/by-discipline/{discipline}` belum punya pembaca |
| `BE-LAB-35` ✅ | `MVP-5e` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Ruas `orderedProcedures` terbaca **dari database**: daftar terpesan lengkap dan urut, nama dari **snapshot** bukan katalog, baris `Cancelled` ikut beserta statusnya, baris terhapus tidak ikut, dan pesanan lama mengembalikan array **kosong** bukan `null`. 12 pemeriksaan, 12 `PASS`; nol migration — [laporan](../task/report/backend/BE-LAB-35.md) | Tidak ada. **`FE-LAB-17` kini nol penahan.** Satu temuan dicatat untuk layar itu: `LabOrderedProcedure` berisi **0 baris** pada database, sehingga seluruh 5 pesanan nyata menempuh jalur array kosong |
| `BE-LAB-36` ✅ | `MVP-5f` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-17. Kolom `OrderNumber` berdiri `NOT NULL` dan unik, **diterapkan ke `QuilvianNewDevYoga`**; kedelapan pesanan lama terisi `LAB-RSMMC-000001`..`000008` urut menurut `CreateDateTime`; `23505` menolak duplikat; **`POST /by-examinations` lintas 3 disiplin memperoleh 3 nomor berbeda dan berurutan**; jalur `Down` lalu `Up` menghasilkan penomoran **identik**. 9 pemeriksaan, 9 `PASS`; database kembali persis seperti semula — [laporan](../task/report/backend/BE-LAB-36.md) | Tidak ada penahan. **Satu klaim perancangan dikoreksi sesudah diuji:** `MAX + 1` menjamin nomor tidak kembali **selama barisnya tetap ada di tabel**; penghapusan **fisik** baris tertinggi mengembalikan nomornya. Aplikasi nol pernah menghapus `LabOrder` secara fisik — nol `Remove`, nol endpoint `DELETE`. **Nomornya belum dapat dibaca siapa pun di luar backend:** usul `r16` ditulis lengkap pada laporan bagian 7 dan **menunggu persetujuan pemilik modul**. **`QBE-CODE-006` tidak terpenuhi** — nol provider alokasi bersama dan nol retry `23505`; disebut apa adanya |
| `BE-LAB-37` ✅ | `MVP-5g` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-17. `r16` dilaksanakan: `orderNumber` terbaca pada `GET /lab-orders` **dan** daftar pantau — jalur yang benar-benar dipakai ketiga menu; `collectedAt` opsional membuat `VAL-59` dapat menyala. 5 pemeriksaan runtime: `422` kata demi kata sesuai matriks, rentang sah diterima, dan **muatan lama tanpa `collectedAt` terbukti tetap diterima** — [laporan](../task/report/backend/BE-LAB-37.md) | **Temuan yang menghemat pekerjaan:** `VAL-59` sudah terimplementasi benar sejak `BE-LAB-22`; yang kurang hanya pembandingnya, diteruskan sebagai `collectedAt: null` secara harfiah. **Batas dilaporkan:** `collectedAt` dipakai sebagai pembanding dan **belum disimpan** — menyimpannya ke `LabSpecimen.CollectedAt` akan ditimpa tindakan pengambilan. Tiga pilihan menunggu keputusan pemilik modul |
| `BE-LAB-38` ✅ | `MVP-5g` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-17. `r17` dilaksanakan: `GET /lab-specimens` berdiri berpaging, berpenyaring status dan pencarian. **Butir penentunya dibuktikan DUA ARAH atas satu wadah yang sama** — tiba 15 Sep, dicatat 17 Sep: muncul pada rentang 15 Sep, **tidak muncul** pada rentang 17 Sep. 6 pemeriksaan, 6 `PASS` — [laporan](../task/report/backend/BE-LAB-38.md) | **`FE-LAB-12` terbuka karenanya.** Sisa: pencarian bebas menjangkau barcode dan nomor order; nama pasien dan No. RM **ditampilkan tetapi belum ikut dicari** — menuntut `join` yang belum diukur pada daftar besar |
| `BE-EXT-04b` ✅ | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Susulan atas `BE-EXT-04`: jalur **tulis** kedua ruas kiosk dibuka. Controller sebenarnya dipanggil — `TargetService=Laboratory` tersimpan dan terbaca kembali, penyaring `GET /options` menemukan **1** sesi dari sebelumnya selalu **0**, nilai di luar daftar ditolak `400`, dan **muatan lama terbukti tetap diterima** — [laporan](../task/report/backend/BE-EXT-04b.md) | Tidak ada jalur **ubah** sesi kiosk; bila kiosk menanyakan layanan sesudah kartu dipindai, diperlukan satu jalur tersendiri milik `registration-management` |
| `BE-EXT-05` | `MVP-5b` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-17, atas wewenang Andry Zain (pilihan A `LAB-REQ-012`). Kedua penahan **terbantah**: `LAB-OPEN-025` menyebut `EncounterIntakeService` yang bukan jalur kiosk — `POST /patient-encounters/kiosk` sudah ada dan nol memikul `AccessPermission`; `LAB-OPEN-026` menyebut `IsAvailableForKiosk` yang nol dibaca jalur pembentukan kunjungan, sedangkan `IsAvailableForRegistration` pada `SU-LAB-001` bernilai `true`. Yang benar-benar dibangun hanya butir 4 `BR-46` — penutupan otomatis 21:00 WIB | **Satu butir DoD belum terbukti** — pembuktian empat cabang dengan baris nyata ditolak penjaga izin sesi (database bersama). Selektivitas penyaring **sudah** diukur: 0 / 14 / 157 (91 `WaitingForNurse`). Sisa di luar modul: `IsAvailableForKiosk` milik `master-data`, dan pukul 21:00 belum dikonfirmasi |
| `BE-LAB-20` ✅ | `MVP-5a` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-14. Build 0 Error 0 Warning; 8 endpoint berdiri; migration diterapkan ke `QuilvianNewDevYoga`; 7 baris terisi; `T-M3` dan `VAL-61` terbukti `23505`; jalur `Down` lalu `Up` dibuktikan — [laporan](../task/report/backend/BE-LAB-20.md) | Tidak ada. `T-M4` menunggu foreign key dari `BE-LAB-21`; `VAL-63` terverifikasi source, pembuktian runtime menunggu aplikasi dijalankan |
| `BE-LAB-21` ✅ | `MVP-5a` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Build 0 Error; migration diterapkan ke `QuilvianNewDevYoga`; `T-M2`, `T-M4` (`23503`), dan jalur `Down` lalu `Up` terbukti; `T-63c` terbukti nol pembandingan volume — [laporan](../task/report/backend/BE-LAB-21.md) | Tidak ada penahan kode. `µL`, `blok`, dan `slide` menunggu Master Data — `mL` dan `gram` **sudah ada**. Layar wadah menjawab `422` sampai `FE-LAB-11` selesai, dan itu konsekuensi `r7` yang sudah diterima |
| `BE-LAB-22` ✅ | `MVP-5a` | `EPIC-LAB-11` | **`SELESAI`** — bagian terakhirnya ditutup 2026-09-17 oleh `BE-LAB-37`. Semula 2026-09-15: build 0 Error; migration diterapkan dan jalur `Down` terbukti; `AC-65`, `AC-67`, dan `AC-17` terbukti — [laporan](../task/report/backend/BE-LAB-22.md) | **`VAL-59` tidak dapat ditegakkan** pada kontrak `r7`: pembandingnya, waktu pengambilan, belum ada saat wadah direncanakan. `AC-66` terpenuhi separuh dan **menunggu keputusan pemilik modul** — `LAB-CONFLICT-006`. **DITUTUP 2026-09-17:** keputusannya turun 2026-09-16 (pilihan A), amandemennya ditulis sebagai `r16`, dan `BE-LAB-37` melaksanakannya — `VAL-59` kini menyala dan terbukti menolak `422`. **`AC-66` terpenuhi PENUH**, dan `BE-LAB-22` tidak lagi `SELESAI SEBAGIAN` |
| `BE-LAB-23` ⛔ | `MVP-5a` | `EPIC-LAB-11` | **`DIBATALKAN`** — 2026-09-14 oleh `LAB-DEC-050`; nol baris source diubah dan tidak akan ada — [laporan](../task/report/backend/BE-LAB-23.md) | Tidak ada. Pekerjaannya dicabut bersama kolom Jumlah |
| `BE-LAB-24` ✅ | `MVP-5a` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-14, keempat AC terpenuhi kode yang sudah berjalan; nol baris source diubah — [laporan](../task/report/backend/BE-LAB-24.md) | Tidak ada |
| `BE-LAB-25` ✅ | `MVP-5a` | `EPIC-LAB-11` | **`SELESAI`** — 2026-09-15. Build 0 Error; `GET /other-usage` berdiri; `T-60d` terbukti terhadap database — tiga wadah `cairan kista` menjadi satu baris berjumlah tiga, dan `Cairan Kista` tetap baris tersendiri — [laporan](../task/report/backend/BE-LAB-25.md) | Tidak ada. Nol tabel, nol migration, nol permission baru |
| `BE-LAB-01` | `MVP-0` | `S15` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-01.md) | Tidak ada |
| `BE-LAB-02` | `MVP-0` | `S3` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-02.md) | Tidak ada |
| `BE-LAB-03` | `MVP-0` | `S3` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-03.md) | Tidak ada |
| `BE-LAB-04` | `MVP-0` | `S3` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-04.md) | Tidak ada |
| `BE-LAB-05` | `MVP-0` | `S3` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-05.md) | Dibangun; belum dapat dipakai sampai peran penyetuju ditetapkan manajemen |
| `BE-LAB-06` | `MVP-0` | `S11` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-06.md) | Dibangun; penanda biaya belum dapat disetel sampai pemegang `LabRejectionReason : SystemFlag` ditetapkan manajemen |
| `BE-LAB-07` | `MVP-0` | `S14` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-07.md) | Tidak ada |
| `BE-LAB-17` | `MVP-0` | `S3`, `S11` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-17.md) | Tidak ada |
| `BE-LAB-18` | `MVP-0` | `S3` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-18.md) | Tidak ada |
| `BE-LAB-19` | `MVP-0` | `S2` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-19.md) | Tidak ada |
| `BE-EXT-01` | `MVP-0` | `S14` | **`SELESAI`** — [laporan](../task/report/backend/BE-EXT-01.md) | Jalur pengisian dibangun 2026-09-08. Nilainya menunggu daftar penggolongan dari pihak klinis |
| `BE-EXT-02` | `MVP-1` | `S13b` | **`SELESAI`** — [laporan](../task/report/backend/BE-EXT-02.md) | Tidak ada |
| `BE-EXT-03` | `MVP-1` | `S13a`, `S13b` | **`SELESAI`** — [laporan](../task/report/backend/BE-EXT-03.md) | Tidak ada. Pelaksana `INT-05` menyusul 2026-09-07 lewat `BE-LAB-08` |
| `BE-LAB-08` | `MVP-1` | `S13a`, `S13b` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-08.md) | Tidak ada. Pelaksana `INT-05` dibangun di sisi Registrasi pada sesi yang sama; migration terbukti dua arah pada dev pemilik |
| `BE-LAB-09` | `MVP-1` | `S2` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-09.md) | Tidak ada |
| `BE-LAB-16` | `MVP-1` | `S2` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-16.md) | Tidak ada |
| `BE-LAB-10` | `MVP-1` | `S1a` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-10.md) | Tidak ada |
| `BE-LAB-11` | `MVP-2` | `S2` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-11.md) | Tidak ada. Migration terbukti dua arah pada dev pemilik |
| `BE-LAB-12` | `MVP-2` | `S2` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-12.md) | Tidak ada |
| `BE-LAB-13` | `MVP-2` | `S10` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-13.md) | Tidak ada. `AC-13` terbukti 2026-09-04 |
| `BE-LAB-14` | `MVP-3` | `S7` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-14.md) | Tidak ada |
| `BE-LAB-15` | `MVP-3` | `S15` | **`SELESAI`** — [laporan](../task/report/backend/BE-LAB-15.md) | Tidak ada |

**Dua puluh dua dari dua puluh dua task backend selesai per 2026-09-07.** Ketiga dependency
eksternal — `BE-EXT-01` sampai `BE-EXT-03` — dikerjakan atas instruksi pemilik modul yang
juga kontributor `master-data`; persetujuannya sudah ada sejak 2026-09-01 lewat `LAB-REQ-001`,
yang belum ada hanya pelaksanaannya.

Butir terakhir yang menggantung, **pelaksana `INT-05`**, ditutup bersamaan dengan `BE-LAB-08`
pada 2026-09-07. Ia dibangun di sisi Registrasi sebagai `EncounterIntakeService`, sehingga butir
DoD `BE-EXT-03` *"idempotensi terbukti lewat uji"* yang semula belum terpenuhi kini **terpenuhi**
— buktinya ada pada [`BE-LAB-08.md`](../task/report/backend/BE-LAB-08.md) bagian 5.

| Task | Keadaan |
|---|---|
| `BE-LAB-08` | **Selesai.** Ketiga endpoint tersedia, `AC-45` terbukti dua kali, idempotensi bersandar pada unique index tersaring, dan penolakan Registrasi diteruskan tanpa data setengah jadi |

Di luar itu tersisa satu penahan lingkungan yang berlaku untuk seluruh repository: 52 uji pada
`IntegrationTests.Postgres` menunggu database test tersendiri. Akun aplikasi tidak memiliki hak
`CREATEDB`, sehingga penyediaannya wewenang DBA. Tidak satu pun penahan itu dapat dicabut oleh
modul Laboratorium sendiri.

---

## 8. Cakupan

Lima dimensi diperiksa terpisah. Cakupan `FR` dan `AC` yang penuh **tidak** menjamin keempat
dimensi lain ikut penuh — pelajaran dari lubang endpoint yang ditemukan revision 2.

### 8.1 Endpoint

Ditambahkan revision 2 setelah audit menemukan satu grup endpoint tanpa pemilik task. Tabel ini
memastikan **setiap** endpoint To-Be pada `contracts/api-contract.md` punya task yang
mengerjakannya.

| Grup endpoint | Jumlah | Task pemilik |
|---|---:|---|
| Lab Order — `GET /by-discipline/{discipline}` | 1 | `BE-LAB-15` |
| Lab Examination — `GET /by-order`, `GET /by-specimen`, `POST /by-order`, `POST /{id}/cancel` | 4 | `BE-LAB-16` |
| Lab Examination — `PUT /{id}/urgency`, `PUT /{id}/duplo` | 2 | `BE-LAB-10` |
| Lab Specimen — `POST /by-order`, `POST /{id}/accept`, `POST /{id}/reject` | 3 | `BE-LAB-12` |
| Lab Value Bound | 6 | `BE-LAB-04` |
| Lab Critical Bound Approval | 5 | `BE-LAB-05` |
| Lab Worklist | 2 | `BE-LAB-14` |
| Lab Rejection Reason | 5 | `BE-LAB-06` |
| Lab Patient Registration | 3 | `BE-LAB-08` |
| Lab Catalog | 3 | `BE-LAB-07` |
| Lab Monitoring | 3 | `BE-LAB-15` |
| **Total** | **37** | **Seluruhnya terpetakan** |

**Lubang yang ditemukan audit ini.** Empat endpoint grup Lab Examination — membaca pemeriksaan
pada satu pesanan, membaca pemeriksaan pada satu wadah, menambah pemeriksaan, dan membatalkan
satu pemeriksaan — semula tidak dimiliki task mana pun. `BE-LAB-09` hanya mencakup entity-nya,
`BE-LAB-10` hanya penanda cito dan duplo. `BE-LAB-16` menutup lubang itu.

**Kenapa lubangnya sempat lolos.** Cakupan `FR` dan `AC` sudah lengkap 45 dari 45 dan 30 dari
30, sehingga terlihat aman. Endpoint adalah dimensi ketiga yang tidak ikut terperiksa oleh
kedua hitungan itu — sebuah `FR` dapat dianggap tercakup walaupun sebagian endpoint yang
melayaninya belum ada pemiliknya.

### 8.2 Aturan validasi

Kelima puluh aturan pada `contracts/validation-matrix.md` terbagi rapi per bagian, dan setiap
bagian jatuh utuh ke satu task. **Tidak ada aturan yang tanpa pemilik.**

| Bagian matriks validasi | Aturan | Task pemilik |
|---|---|---|
| 1. Pesanan dan Kesegeraan | `VAL-01` .. `VAL-04` | `BE-LAB-01` untuk `VAL-01`; `BE-LAB-10` untuk `VAL-02` .. `VAL-04` |
| 2. Wadah Fisik | `VAL-05` .. `VAL-16` | `BE-LAB-12` |
| 3. Pemeriksaan Terpesan | `VAL-17` .. `VAL-20` | `BE-LAB-16` |
| 4. Batas Nilai | `VAL-21` .. `VAL-30` | `BE-LAB-04`, dengan `BE-LAB-02` untuk yang menyangkut struktur |
| 5. Pengajuan Perubahan Batas Kritis | `VAL-31` .. `VAL-35` | `BE-LAB-05` |
| 6. Alasan Penolakan Sampel | `VAL-36` .. `VAL-38` | `BE-LAB-06` |
| 6b. Pendaftaran Pasien | `VAL-40` .. `VAL-45` | `BE-LAB-08` |
| 6c. Katalog, Harga, Cakupan | `VAL-46` .. `VAL-50` | `BE-LAB-07` |
| 7. Daftar Kerja | `VAL-39` | `BE-LAB-14` |

**Satu aturan keselamatan yang sempat tidak tersebut di mana pun.** `VAL-09` — *menyatakan
wadah layak sementara petugasnya orang yang sama dengan yang mengambil sampel* — adalah aturan
empat mata pada tingkat wadah. Ia semula tidak dikutip satu task pun, padahal `CAP-16` sudah
membuktikan sistem permission yang ada **tidak dapat** menegakkan aturan per orang atas satu
baris data. Sekarang ia dibebankan tegas ke `BE-LAB-12` dan disebut pada catatan risikonya.

### 8.3 Entity

| Entity | Task pemilik | Sifat |
|---|---|---|
| `LabOrder` | `BE-LAB-01` | Diperbarui — tambah kolom `Discipline` |
| `TrxLabSpecimen` | `BE-LAB-11`, `BE-LAB-12` | Diperbarui — enam kolom pindah ke pemeriksaan |
| `LabExamination` | `BE-LAB-09` | Baru |
| `LabValueBound`, `LabValueOption` | `BE-LAB-02` | Baru — penamaan ditetapkan `Lab` pada 2026-09-02 |
| `LabValueBoundChangeRequest`, `LabValueBoundHistory` | `BE-LAB-03` | Baru |
| `MstLabRejectionReason` | `BE-LAB-06` | Sudah ada — hanya bertambah jalur pengelolaan |
| `LabTransitionHistory` | `BE-LAB-10` | Sudah ada dan dipakai apa adanya (`CAP-04`), **kecuali satu kolom aditif** `LabExaminationId` yang dibutuhkan riwayat berlingkup pemeriksaan. Baris ini sebelumnya menyatakan tidak ada pekerjaan struktur dan bertentangan dengan kamus data bagian 4 serta bagian 6 di atas; diperbaiki 2026-09-04 |

Sembilan entity, seluruhnya berpemilik.

### 8.4 Kewenangan

Dua puluh sembilan pasangan `resource : action` pada `contracts/permission-audit-matrix.md`
seluruhnya berpemilik. Yang **baru** dan karena itu perlu `[AccessPermission]` dipasang agar
`AccessMenuSeeder` mendaftarkannya sendiri (`CAP-14`):

| Resource | Action | Task |
|---|---|---|
| `LabExamination` | `Read`, `Create`, `Update` | `BE-LAB-16`, `BE-LAB-10` |
| `LabValueBound` | `Read`, `Create`, `Update` | `BE-LAB-04` |
| `LabCriticalBound` | `Read`, `Approve` | `BE-LAB-05` |
| `LabRejectionReason` | `Read`, `Create`, `Update`, `SystemFlag` | `BE-LAB-06` |
| `LabPatientRegistration` | `Read`, `Create` | `BE-LAB-08` |
| `LabCatalog` | `Read` | `BE-LAB-07` |
| `LabWorklist` | `Read` | `BE-LAB-14` |
| `LabMonitoring` | `Read` | `BE-LAB-15` |

Sisanya — `LabOrder :` dan `LabSpecimen :` — sudah terdaftar pada `c87d9c0` dan dipakai apa
adanya.

### 8.5 Integrasi

| ID | Arah | Keadaan | Task |
|---|---|---|---|
| `INT-01` | Laboratorium → Billing | Sudah ada, **satuannya berubah** | `BE-LAB-13` |
| `INT-02` | Laboratorium → Registrasi, pembacaan langsung | Sudah ada, tidak berubah | — |
| `INT-03` | Laboratorium → Data Induk, baca dan salin sesaat | Sudah ada, tidak berubah | — |
| `INT-04` | Laboratorium → Platform, pemeriksaan kewenangan | Sudah ada, tidak berubah | — |
| `INT-05` | Laboratorium → Registrasi, minta buat kunjungan | **Baru** | `BE-EXT-03`, `BE-LAB-08` |
| `INT-06` | Laboratorium → Data Induk, katalog dan harga | **Baru** | `BE-LAB-07` |

`INT-02` sampai `INT-04` sengaja tanpa task: ketiganya integrasi yang **sudah berjalan** dan
tidak disentuh Rilis 1. Dicatat di sini supaya ketiadaannya terbaca sebagai keputusan, bukan
kelalaian.

---

## 9. Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 126 | 2026-10-21 | **Nol task batas verifikasi.** `BE-LAB-67`, `91`, `92`, `93` naik ✅ dengan akun asli (Bayu — Radiografer tanpa izin Lab, dr. Bima, Gilang); baris status `BE-LAB-66` yang tertinggal ⚠ dirapikan mengikuti laporannya | `DRAFT` |
| 125 | 2026-10-21 | **Langkah rilis `MVP-15e` tuntas** (6au.6): data uji butir 3, verifikasi butir 4 dengan akun asli dr. Bima dan Gilang; butir 2 manajemen ditunda (keputusan pemilik modul). **`LAB-DEC-250`**: `LabFilterMetadataFactory.LabelOrderStatus`/`LabelStatusPemeriksaan` mengikuti label layar Lab; build lulus, harness `BE-LAB-100` 31/31 ([`BE-LAB-100.md`](../task/report/backend/BE-LAB-100.md) bagian 9) | `DRAFT` |
| 124 | 2026-10-20 | **`BE-LAB-98`, `99`, `100` naik menjadi ✅ `SELESAI`**: migration index diterapkan ke devYoga (riwayat 342) dan `403` terbukti dengan akun dr. Bima secara bertahap; jabatan Kepala Instalasi memegang keempat izin laporan `S16b` (`MVP-15e` butir 1; butir 2 dan 4 sebagian) | `DRAFT` |
| 123 | 2026-10-20 | **`BE-LAB-100` ✅ `SELESAI` — batas verifikasi** ([`BE-LAB-100.md`](../task/report/backend/BE-LAB-100.md)): unduhan `.xlsx` dan print-log Laporan Pembatalan; harness 31/31; **gelombang `MVP-15` backend selesai pada kode** — tersisa `MVP-15e` dan `403` non-superadmin | `DRAFT` |
| 122 | 2026-10-20 | **`BE-LAB-99` ✅ `SELESAI` — batas verifikasi** ([`BE-LAB-99.md`](../task/report/backend/BE-LAB-99.md)): Laporan Pembatalan (daftar, detail, penyaring, log baca), resource `LabCancellationReport : Read`; migration index disiapkan tanpa diterapkan; harness 19/19 | `DRAFT` |
| 121 | 2026-10-20 | **`BE-LAB-98` ✅ `SELESAI` — batas verifikasi** ([`BE-LAB-98.md`](../task/report/backend/BE-LAB-98.md)): Statistik Pesanan, `.xlsx`, pencatat cetak, resource `LabOrderStatisticsReport`; harness 29/29; angka sama dengan Beranda di devYoga; `403` non-superadmin belum diamati | `DRAFT` |
| 120 | 2026-10-20 | **`BE-LAB-97` ✅ `SELESAI`** ([`BE-LAB-97.md`](../task/report/backend/BE-LAB-97.md)): `VAL-155` alasan wajib pada batal pemeriksaan dan wadah, sesudah penjaga keadaan; harness 15/15; HTTP `422` dengan nol tulis | `DRAFT` |
| 119 | 2026-10-20 | **`BE-LAB-96` ✅ `SELESAI`** ([`BE-LAB-96.md`](../task/report/backend/BE-LAB-96.md)): definisi hitung Beranda dipindah ke `LabOrderDemandQuery`; uji karakterisasi byte-identik; build lulus; Beranda terbaca | `DRAFT` |
| 118 | 2026-10-20 | **Gelombang `MVP-15` direncanakan** (bagian 6au): `EPIC-LAB-20` Laporan Pembatalan dan Statistik Pesanan. Lima task `BE-LAB-96`..`BE-LAB-100` beserta langkah rilis `MVP-15e` (migration index atas instruksi, pemberian izin, data uji berizin tulis). Kontrak `approved` 2026-10-20 oleh Yoga Aji Pratama. BE `4d3e4f98` | `DRAFT` |
| 117 | 2026-10-14 | **Verifikasi HTTP `r47` dan `r48` dengan akun asli** (dr. Bima, Gilang), baca-saja di backend lokal terhadap devYoga: daftar pantau 8 ruas `r47` pada tiga disiplin (Gilang `200`; dr. Bima `403` sesuai izin jabatannya); rincian order 8/8 ruas `r48` pada empat pesanan dan `resultEnteredByName` terisi, untuk kedua akun. Jalur `by-order/{id}/results` menjawab `422` untuk Mikro/PA — sesuai, jalur itu khusus Patologi Klinik. Nol permintaan tulis | `DRAFT` |
| 116 | 2026-10-14 | **Kontrak `r48` dibukukan.** Pemilik modul menyetujui `LAB-REQ-025` (kartu informasi halaman hasil v1, persetujuan susulan atas kode 2026-10-13); `api-contract.md` bagian 43 ditulis. Bagian 0.3: baris `r48` naik dari *Selesai pada kode — kontrak belum dibukukan* menjadi **Selesai**. Bagian 0.4: butir `r48` ditutup | `DRAFT` |
| 115 | 2026-10-14 | **Bagian 0 *Ringkasan Task Backend dan Status* ditambahkan** di awal dokumen. Status seluruh 101 nomor task (`BE-LAB-01`..`95`, `BE-EXT-01`..`05`) diambil dari laporan dan baris Status blok task: 91 selesai, 4 selesai dengan batas verifikasi (`BE-LAB-67`, `91`, `92`, `93`), 1 selesai dengan temuan (`BE-LAB-49`), 1 tertahan (`BE-LAB-41`), 2 dilebur (`BE-LAB-45`, `89`), 2 dibatalkan (`BE-LAB-23`, `46`). Bagian 0.3 mencatat pekerjaan tanpa nomor task: `r42` dan `r43` (2026-10-08), `r47` dan `r48` (2026-10-13, commit `36422a4d`). **`r48` ada di kode tetapi belum dibukukan di `api-contract.md`.** Papan 6ag dan tabel 7 ditandai riwayat | `DRAFT` |
| 114 | 2026-10-09 | **`BE-LAB-94` naik ✅ `SELESAI`** — **Cek layar 2026-10-09 (MVP-14c langkah 5, izin pemilik)**: satu pesanan uji `LAB-RSMMC-000024` (superadmin, kunjungan `ENC-RSMMC-00177`, Hemoglobin CITO + Leukosit biasa), *Terima Sampling* oleh analis **Gilang** sampai *Received* (plan `201`, collect `200`, receive `200`; tanpa Layak, tanpa tagihan). Daftar Pasien PK: Kesegeraan *Biasa* → **Memuat CITO**; saringan *Cito* memuatnya; Nota tercetak *Hemoglobin CITO* / *Leukosit Biasa*; Daftar Kerja: Hemoglobin CITO baris 2, Leukosit baris 9; *Hanya Cito* memuat Hemoglobin saja; API: Hemoglobin `Cito` penanda `null`. `AC-319` sisi layar tetap bukti harness (tanpa Layak atas pilihan pemilik) | `DRAFT` |
| 113 | 2026-10-09 | **`BE-LAB-95` ✅ `SELESAI`** ([`BE-LAB-95.md`](../task/report/backend/BE-LAB-95.md)): rencana ulang sesudah wadah dibatalkan mewarisi pendahulu berpenanda; pendahulu tanpa penanda (rencana ulang dan ambil ulang) membaca permintaan. Harness 24/24 (6 baru + 18 regresi `BE-LAB-94`), build 0 error, nol migration. Temuan T1 tertutup pada kode | `DRAFT` |
| 112 | 2026-10-09 | **`BE-LAB-95` ditambahkan — bagian 6at.4** dari `02-backend-architecture.md` bagian 30 atas `LAB-API-v1` `r46` **`approved` 2026-10-09** (`LAB-REQ-023`, *"setuju kelima butir"*). Menutup temuan T1 `BE-LAB-94`. Nol migration, nol task frontend | `DRAFT` |
| 111 | 2026-10-09 | **`BE-LAB-94` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`BE-LAB-94.md`](../task/report/backend/BE-LAB-94.md)): harness InMemory **18/18**; SQL migration di PostgreSQL 15 devYoga dalam transaksi `ROLLBACK` **13/13** (langkah 1–3, rantai A→B→C, idempoten, `Down` berpenanda; nol perubahan tersimpan terbukti); build 0 error; EF mengenali migration sebagai yang terbaru; snapshot tidak berubah; regresi HTTP baca-saja normal. **Batas:** `AC-318`/`AC-319` sisi layar menunggu pesanan uji (izin tidak diberikan) → langkah rilis `MVP-14c` langkah 5. **Temuan T1:** jalur wadah dibatalkan lalu direncanakan ulang membaca permintaan, bukan keadaan terakhir — sesuai rancangan, menunggu keputusan pemilik bila ingin disamakan | `DRAFT` |
| 110 | 2026-10-09 | **Gelombang `MVP-14` disusun — bagian 6at** dari `02-backend-architecture.md` bagian 29 dan `04-prd-to-mvp.md` bagian 30, atas `LAB-API-v1` `r45` **`approved` 2026-10-09** (`LAB-REQ-022`, *"setuju keenam butir"*). Satu task `BE-LAB-94` ⏳ `SIAP DIKERJAKAN` — kesegeraan diwarisi saat rencana wadah dan ambil ulang, migration data `BackfillLabExaminationUrgencyFromOrderedProcedure` (langkah 1–3, `Down` berpenanda). Langkah rilis `MVP-14c`: hitung kering → deploy → `database update` atas instruksi → hitung kering ulang 0. Nol task frontend | `DRAFT` |
| 109 | 2026-10-08 | **`BE-LAB-93` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`BE-LAB-93.md`](../task/report/backend/BE-LAB-93.md)). `GET /lab-orders/dashboard/yearly` dan `VAL-154` (`LabDashboardValidationException` → `422`). Harness 56/56, HTTP baca-saja 16/16, lama kueri 132–315 ms (butir 10 `LAB-REQ-021`: tanpa index), validator lolos. **`MVP-13a` selesai pada kode**; langkah rilis `MVP-13c` menunggu `MVP-13b` | `DRAFT` |
| 108 | 2026-10-08 | **`BE-LAB-92` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`BE-LAB-92.md`](../task/report/backend/BE-LAB-92.md)). `GET /lab-orders/dashboard/today` dan `/dashboard/recent-orders`; `LabDashboardService` baru; kueri dasar antrean validasi diangkat ke `ValidationQueueSource` tanpa perubahan bunyi, `CountAwaitingValidationAsync` baru. Harness 34/34, HTTP baca-saja 18/18, validator lolos, build 0 error; `403` runtime belum diamati. Nol migration. `BE-LAB-93` kini siap | `DRAFT` |
| 107 | 2026-10-08 | **Gelombang `MVP-13` disusun — bagian 6as** dari `02-backend-architecture.md` bagian 28 dan `04-prd-to-mvp.md` bagian 29, atas kontrak `r44`/`r20`/revision 16 **`approved` 2026-10-08** (`LAB-REQ-021`, *"Setuju 11 butir"*). `BE-LAB-92` (ringkasan hari ini, pesanan terbaru, kueri antrean validasi diangkat tanpa perubahan perilaku) ⏳ `SIAP DIKERJAKAN`; `BE-LAB-93` (ringkasan tahunan, `VAL-154`) ⏳ menunggu `BE-LAB-92`. Langkah rilis `MVP-13c`: backend boleh lebih dulu. Nol migration. Cacat CITO 28.8 sengaja bukan task | `DRAFT` |
| 106 | 2026-10-07 | **`BE-LAB-91` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`BE-LAB-91.md`](../task/report/backend/BE-LAB-91.md)). `GET /lab-orders/examiner-doctor-options` dijaga `LabOrder : Confirm` (empat ruas, dokter aktif, pencarian, halaman dijepit); lima ruas jejak konfirmasi pada `GetDetailAsync`; satu predikat dokter-dapat-dipilih bersama `VAL-73`. Harness 47/47, HTTP baca-saja 10/10, nol tulis. Batas: `403` runtime. Berikutnya `FE-LAB-51`, lalu `MVP-12c` serempak | `DRAFT` |
| 105 | 2026-10-07 | **`MVP-12` diperluas — bagian 6ar.4** dari `02-backend-architecture.md` bagian 25 dan `04-prd-to-mvp.md` bagian 26, atas kontrak `r41`/revision 14 yang **`approved` 2026-10-07** (`LAB-REQ-017`, *"Setuju kelima butir"*). **`BE-LAB-91`** ⏳: `GET /lab-orders/examiner-doctor-options` dijaga `LabOrder : Confirm` (empat ruas, dokter aktif), lima ruas jejak konfirmasi pada `GetDetailAsync`, satu predikat dokter-dapat-dipilih bersama `VAL-73`. **Langkah rilis 6ar.2 serempak** (`LAB-DEC-202`): `BE-LAB-90`+`BE-LAB-91` → izin Analis → `FE-LAB-50`+`FE-LAB-51` dalam satu jendela rilis | `DRAFT` |
| 104 | 2026-10-07 | **`BE-LAB-90` naik ✅ `SELESAI`** sesudah verifikasi `FE-LAB-50`: `confirm` `200` pada `Accepted` (status tetap) dan `start-process` `200` sesudahnya dengan akun analis asli (`LAB-RSMMC-000003`); analis `403` untuk `cancel` dan `pathology-context`. **Langkah rilis 6ar.2 langkah 2 terlaksana di dev** — lewat `POST …/policies` sesudah memastikan 0 kebijakan tersembunyi (31 → 32, hilang 0). **Temuan:** T1 — jawaban detail pesanan (`GetDetailAsync`) tidak membawa `confirmedAt`/`confirmedByName`/`examinerDoctorName`/`confirmedByUserId`/`examinerDoctorId` yang dijanjikan `r13` (usul task backend); T2 — pemilih dokter pemeriksa memanggil `doctors/options` yang dijaga `KioskRead` → `403` bagi analis (perlu keputusan sebelum langkah 3) | `DRAFT` |
| 103 | 2026-10-07 | **`BE-LAB-90` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`BE-LAB-90.md`](../task/report/backend/BE-LAB-90.md)). Konfirmasi sah pada `Accepted` tanpa memindahkan status; `start-process` menolak status salah dengan `409` dan pesanan belum dikonfirmasi dengan `VAL-151`; Konfirmasi dijaga `LabOrder : Confirm`. Harness 30/30; tiga penolakan HTTP asli tanpa tulis; aksi `Confirm` terdaftar di dev oleh seeder. Batas: `200` HTTP dan `403` per izin. Berikutnya `FE-LAB-50`, lalu `MVP-12c` | `DRAFT` |
| 102 | 2026-10-07 | **Gelombang `MVP-12` ditambahkan — bagian 6ar** dari `02-backend-architecture.md` bagian 24 dan `04-prd-to-mvp.md` bagian 25, atas kontrak `r40`/`r8`/`r17`/revision 13 yang **`approved` 2026-10-07** (`LAB-REQ-016`). **`BE-LAB-90`** ⏳: Konfirmasi juga pada `Accepted` (status tetap), `start-process` wajib terkonfirmasi (`VAL-151`) dan menolak status salah dengan `409`, Konfirmasi dijaga `LabOrder : Confirm`. **`BE-LAB-89` ❌ dilebur** ke `BE-LAB-90`. Langkah rilis `MVP-12c`: deploy → segera beri `Confirm` kepada Analis → deploy frontend. Backend SHA `f17cb984` | `DRAFT` |
| 101 | 2026-10-07 | **Bagian 6aq ditambahkan — `BE-LAB-89`** ⏳ (`start-process` menolak status selain `Accepted` dengan `409`, mengikuti `LAB-STATE-v1` `r7` bagian 1; capability map rev 7 `CAP-P22-03`). Atas jawaban pemilik 2026-10-07 `Q-P22-02`: **tidak memblokir** `FE-LAB-46`..`FE-LAB-49`. Nol kontrak, migration, maupun izin baru. Backend SHA `171dc314` | `DRAFT` |
| 100 | 2026-10-06 | **`BE-LAB-73`, `BE-LAB-74`, `BE-LAB-75` naik ✅ `SELESAI`** (bagian 6ak, laporan masing-masing bagian 8). Batas HTTP ketiganya tertutup di devYoga dengan akun asli: validasi, rilis bertanda tangan rekam medis, dan pengembalian oleh dr. Bima; analis `403` (`AC-238`); `VAL-136` `409`; balapan dua validasi `200`/`409` dengan tepat satu baris riwayat. Tulis hanya pada pesanan uji `LAB-RSMMC-000001`. Nol perubahan kode | `DRAFT` |
| 99 | 2026-10-06 | **`BE-LAB-78` naik ✅ `SELESAI`** (bagian 6al.1, [`BE-LAB-78.md`](../task/report/backend/BE-LAB-78.md) bagian 8). Batas HTTP tertutup oleh uji nyata dr. Nabila dan dr. Bima di devYoga; baris amandemen `S4` (empat mata `VAL-129`/`131`/`132`, `AC-02`, dan tiga balapan konkurensi) diuji khusus Mikrobiologi — harness 37/37, ke-29 skenario lama utuh. Nol perubahan kode. `LAB-COORD-016` tetap koordinasi rilis `MVP-10c` | `DRAFT` |
| 98 | 2026-10-06 | **Mikrobiologi lulus uji nyata di dev:** validasi, pengembalian, dan rilis BTA `LAB-RSMMC-000014` oleh dr. Nabila (akun asli), tercatat di rekam medis (6al.5). Langkah rilis `MVP-9d`/`MVP-10c` terbukti di dev untuk kedua disiplin | `DRAFT` |
| 97 | 2026-10-06 | **Temuan uji langkah rilis 4:** jabatan dokter berizin `Validate` tanpa `LabOrder : Read`/`LabExamination : Read` tidak dapat membuka Halaman Hasil; kedua izin baca ditambahkan di dev atas persetujuan, lalu validasi, pengembalian, dan rilis PK lulus uji nyata (6ak.10) | `DRAFT` |
| 96 | 2026-10-06 | **Setup uji langkah rilis `MVP-9d`/`MVP-10c` di devYoga** atas persetujuan pemilik modul (6ak.10, 6al.5): empat kode kewenangan Lab di katalog HR (lewat SQL — API HR tidak dapat menetapkan kode), kredensial dr. Bima (PK) dan dr. Nabila (Mikrobiologi) lewat API HR, `Validate`/`Release`/`Return` + `LabWorklist : Read` kepada dua jabatan dokter lewat API Akses Role (set lama utuh, nol analis), Hemoglobin `LAB-RSMMC-000001` Final. **Bukan rilis sungguhan** — penetapan nama pemegang kedua dan kesepakatan kode dengan HR tetap terbuka | `DRAFT` |
| 95 | 2026-10-06 | **`BE-LAB-88` dikerjakan — ✅ `SELESAI`** (bagian 6ap, [`BE-LAB-88.md`](../task/report/backend/BE-LAB-88.md)). Ketujuh AC terbukti di harness (20/20); terjemahan SQL dan data asli specimen uji `14e5794d…` dibuktikan baca-saja ke PostgreSQL dev. Nol migration, nol izin, nol endpoint baru. **Temuan lingkungan:** aplikasi tidak dapat start di dev sejak merge `6924b689` — `IcdDiagnosisGroupSeeder` menuntut `MstDiagnosisGroup`; atas instruksi user **hanya** migration `20261001043557_AddMstDiagnosisGroup` diterapkan (uji kering naik/turun dengan `ROLLBACK` dulu; riwayat 275 → 276), lalu HTTP 5/5. 15 migration modul lain tetap tertunda | `DRAFT` |
| 94 | 2026-10-06 | **`BE-LAB-88` ditambahkan — ✅ `SIAP DIKERJAKAN`** (bagian 6ap) atas persetujuan [`LAB-REQ-015`](../approval-requests/2026-10-06-permintaan-spesifik-specimen-pada-respons-specimen.md): `LAB-DEC-167`, `LAB-API-v1` `r39` bagian 34, `LAB-VAL-v1` `r16` `VAL-150`. Respons `by-order` membawa `specimenDetails`; koreksi mengganti Spesifik Specimen berdasar selisih. Penutup `FE-LAB-32` | `DRAFT` |
| 93 | 2026-10-01 | **`BE-LAB-87` dikerjakan — ✅ `SELESAI`** (bagian 6ao, [`BE-LAB-87.md`](../task/report/backend/BE-LAB-87.md)). `LAB-DEC-166`, kontrak `r38` bagian 33: delapan ruas identitas pasien pada `GET /lab-orders/{id}`, dibaca lewat jalur daftar pantau; build 0 error; HTTP pada order PK, Mikrobiologi, dan PA — seluruh ruas terisi, identik dengan daftar pantau. Laporan Patologi Anatomi ikut terisi. Nol migration, nol izin baru | `DRAFT` |
| 92 | 2026-10-01 | **Langkah rilis `MVP-8a` 6aj.5 langkah 1 dan 3 terlaksana di dev** atas instruksi pemilik modul. Pemegang `LabExamination : Update` = *Dokter Umum* dan *Analis Laboratorium*; `LabExaminationResult : Update` diberikan **hanya** kepada *Analis Laboratorium* (28 → 31 kebijakan, 28 lama identik), bersama `Measurement : Read` dan `PatientEncounter : Read` untuk layar Laboratorium dan dashboard. Kedua akun analis lolos penjaga izin (nol data berubah). Empat sumber dashboard berkebijakan Identity `KioskRead` tidak dapat dibuka lewat Akses Role. Deploy dan langkah 4 (`AC-223`) belum | `DRAFT` |
| 91 | 2026-10-01 | **`AC-221` `BE-LAB-67` terbukti dengan dua akun analis asli** (bagian 6aj.1, [`BE-LAB-67.md`](../task/report/backend/BE-LAB-67.md) bagian 9): `PUT /result/microbiology`, `POST /result/finalize`, `PUT /result/consultation`, `PUT /result`, `POST /result/reopen` → `403`; isi hasil identik. **Database:** merge `origin/QuilvianIntegrationBackend` (`55b032b0`) gagal start karena migration modul lain tertunda; atas instruksi pemilik modul **22 migration** diterapkan ke `QuilvianNewDevYoga` — skrip idempoten dibaca, diuji kering di transaksi yang di-rollback, lalu dijalankan satu transaksi (riwayat 253 → 275); nol migration Lab. **Temuan rilis:** jabatan analis tidak memegang `LabExaminationResult : Update` — 6aj.5 wajib di jendela rilis `MVP-8a`. `BE-LAB-67` tetap ⚠, tersisa `AC-222` | `DRAFT` |
| 90 | 2026-09-30 | **Langkah rilis `MVP-11c` langkah 1 dan 3 terlaksana di dev** (bagian 6an.7), atas instruksi pemilik modul. Jabatan Kepala Instalasi Laboratorium menerima `LabOperationalReport : Read` dan `: Export` (33 → 35 kebijakan; 33 lama identik; dua ID aksi eksplisit, tidak disalin). Akun dr. Bima: `403` ×5 sebelum, `200` pada metadata, tiga laporan, dan tiga unduhan sesudah; 367 hari `422`; log unduhan 0 → 3 berpelaku dr. Bima, baca nol log. Deploy (langkah 0) dan jabatan manajemen (langkah 2) belum | `DRAFT` |
| 89 | 2026-09-30 | **`BE-LAB-80` dikerjakan — ✅ `SELESAI`; gelombang `MVP-10a` selesai pada kode** (bagian 6al.3, [`BE-LAB-80.md`](../task/report/backend/BE-LAB-80.md)). Antrean validasi membaca `discipline`: kosong = PK dan Mikrobiologi (dari `LabReleasableDisciplines`), satu nama = disiplin itu, PA, angka, atau nilai tak dikenal → `422` `VAL-145`; disiplin dibaca seperti `VAL-126`; hasil `Sementara` dikeluarkan dari kedua tahap, kualifikasi kosong tetap masuk; item + `discipline`, `resultQualifier`. `TerapkanPenyaringBersama` sengaja tidak dipakai (disiplin order saja). Harness 17/17; HTTP terhadap PostgreSQL — BTA Final dev kini muncul, keempat `422` terbukti. Lima baris harness `BE-LAB-77` berbalik arah secara disengaja, satu sebab | `DRAFT` |
| 88 | 2026-09-30 | **`BE-LAB-79` dikerjakan — ✅ `SELESAI`** (bagian 6al.2, [`BE-LAB-79.md`](../task/report/backend/BE-LAB-79.md)). Respons hasil Mikrobiologi membawa pengesah sebenarnya dan ruas `r35` 30.3; nama pelaku satu kueri; `resultProgress` Mikrobiologi pada daftar dan detail order lewat `LabReleasableDisciplines`; `orderStatus` tak tersentuh. Harness 13/13 dengan tindakan sungguhan; HTTP terhadap PostgreSQL pada keempat jalur baca | `DRAFT` |
| 87 | 2026-09-30 | **`BE-LAB-78` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6al.1, [`BE-LAB-78.md`](../task/report/backend/BE-LAB-78.md)). Validasi, rilis, dan *Kembalikan* menerima Mikrobiologi dengan kode **Mikrobiologi** (`LAB-VAL-MB`/`LAB-REL-MB`, usulan `LAB-COORD-016`) dipilih dari disiplin pemeriksaan; `VAL-126` bunyi `r13` (PA saja); `VAL-144` menolak hasil Sementara pada validasi dan rilis, sebelum kewenangan. Mikrobiologi masuk `LabReleasableDisciplines` — laporan `MVP-11` kini menghitungnya. Cacat log `BE-LAB-73`..`75` (pelaku tertimpa id pemeriksaan) diperbaiki. Harness 29/29 dengan `AC-241` pertama; HTTP pada jalur penolakan tanpa penulisan. Batas HTTP jalur berhasil sama dengan `BE-LAB-73`..`75`. **`BE-LAB-79` dan `BE-LAB-80` naik menjadi `SIAP DIKERJAKAN`** (6al.2, 6al.3) | `DRAFT` |
| 86 | 2026-09-30 | **`BE-LAB-86` dikerjakan — ✅ `SELESAI`; gelombang `MVP-11a` selesai pada kode** (bagian 6an.5, [`BE-LAB-86.md`](../task/report/backend/BE-LAB-86.md)). Tiga unduhan CSV ber-izin `LabOperationalReport : Export` (registri 1577), berkas dari respons layar yang sama, satu log `LabOperationalReport.Export` per unduhan dengan isi 14.5 dan nol data pasien. Temuan platform: `LoggerService` mengabaikan objek payload — isi log ditulis di teks pesan. **Terbukti** lewat harness 19/19 dan HTTP terhadap PostgreSQL (BOM, `20,0`, tepat tiga log, nol log baca, `403`). Berikutnya langkah rilis `MVP-11c` (6an.7) | `DRAFT` |
| 85 | 2026-09-30 | **`BE-LAB-85` dikerjakan — ✅ `SELESAI`** (bagian 6an.4, [`BE-LAB-85.md`](../task/report/backend/BE-LAB-85.md)). `GET /turnaround-time` — TAT dari wadah layak sampai rilis; batas cito hanya lewat `LabCitoTurnaroundPolicy`, perbandingan *terlambat* sama dengan daftar pantau (`INV-57`). **`AC-252` terbukti dua arah** terhadap `LabWorklistService.GetCitoOverdueAsync`, termasuk pergantian batas 60 → 90 yang mengubah keduanya bersamaan. Harness 21/21; HTTP seluruh kode status; nol migration. Seluruh endpoint baca grup laporan berdiri. **`BE-LAB-86` naik menjadi `SIAP DIKERJAKAN`** (6an.5) | `DRAFT` |
| 84 | 2026-09-30 | **`BE-LAB-84` dikerjakan — ✅ `SELESAI`** (bagian 6an.3, [`BE-LAB-84.md`](../task/report/backend/BE-LAB-84.md)). `GET /specimen-rejection` dari keputusan kelayakan (bukan status hari ini), ketiga disiplin, angka kosong bila nol keputusan. **Migration satu-satunya gelombang, `20260930032822_AddLabSpecimenDecidedAtIndex`, dibuat dan diterapkan ke `QuilvianNewDevYoga`** atas izin eksplisit pemilik modul — lewat skrip satu migration, bukan `database update`; `Down` dibuktikan di dalam transaksi yang di-*rollback*; nol baris data berubah. HTTP terhadap data sungguhan cocok dengan SQL independen. Snapshot dibangkitkan di atas `7ff35b8c` (merge `origin/QuilvianIntegrationBackend`); 13 migration modul lain tetap tertunda di dev. **`BE-LAB-85` naik menjadi `SIAP DIKERJAKAN`** (6an.4) | `DRAFT` |
| 83 | 2026-09-30 | **`BE-LAB-83` dikerjakan — ✅ `SELESAI`** (bagian 6an.2, [`BE-LAB-83.md`](../task/report/backend/BE-LAB-83.md)). Grup `lab-operational-reports` berdiri dengan `GET /filters/metadata` dan `GET /examination-count`; resource izin baru `LabOperationalReport : Read` (registri 1575 → 1576), **nol kebijakan diberikan**. Jumlah pemeriksaan dirilis per disiplin order dan per jenis, tanggal rilis WIB, satu kueri `GROUP BY` di PostgreSQL; PA dan Mikrobiologi *belum dapat dihitung*; order tanpa disiplin *Belum tergolong*. `VAL-147`..`VAL-149` di satu `ResolvePeriod`. **Terbukti:** harness 25/25; SQL dan parameter WIB pada sesi read-only PostgreSQL; HTTP seluruh kode status kontrak. **`BE-LAB-84` naik menjadi `SIAP DIKERJAKAN`** (6an.3) — dengan catatan: migration-nya butuh izin membuat dan izin menerapkan yang tersendiri | `DRAFT` |
| 82 | 2026-09-30 | **`BE-LAB-82` dikerjakan — ✅ `SELESAI`** (bagian 6an.1, [`BE-LAB-82.md`](../task/report/backend/BE-LAB-82.md)). Batas waktu cito dipindah apa adanya ke `LabCitoTurnaroundPolicy.GetLimitsAsync`, disiplin yang dapat dirilis ke `LabReleasableDisciplines` (Patologi Klinik); fungsi lama dihapus, penjaga `VAL-126` membaca himpunan bersama. **Nol perubahan perilaku** — uji karakterisasi lulus pada kode lama lalu dijalankan ulang tanpa disunting (identik, 48 baris), dan HTTP terhadap PostgreSQL sebelum dan sesudah identik. Nol endpoint, nol migration, nol aksi. **`BE-LAB-83` naik menjadi `SIAP DIKERJAKAN`** (6an.2); `BE-LAB-85` kini hanya menunggu `BE-LAB-84`; catatan urutan `BE-LAB-78` (6al.1) diperbarui — Mikrobiologi masuk lewat `LabReleasableDisciplines` | `DRAFT` |
| 81 | 2026-09-30 | **`BE-LAB-81` dikerjakan — ✅ `SELESAI`** (bagian 6am.1, [`BE-LAB-81.md`](../task/report/backend/BE-LAB-81.md)). `PUT /lab-orders/{id}/complete` kini: order bukan `InProcess` → `409` (sebelumnya `400`, bunyi pesan tetap); seluruh pemeriksaan tidak batal yang belum dirilis dikumpulkan → `409` `VAL-146` dengan `errors.code = LAB_ORDER_COMPLETION_BLOCKED` dan rincian berlabel `LAB-DEC-156`; order tanpa pemeriksaan tidak batal diterima. Definisi *dihitung* dari `LabOrderResultProgressRules.Counted`, keadaan dari `DeriveResultStatus` — PA dari laporan PA order; `MoveOrderStatusAsync` tidak disentuh. **Terbukti:** build 0 error tanpa warning baru; harness 25/25; regresi `69`, `72`..`77` utuh; **HTTP terhadap PostgreSQL** pada jalur penolakan tanpa satu penulisan pun; kueri terbalik `AC-244` = 0. Syarat *"`BE-LAB-81` terpasang sebelum langkah 4 `MVP-9d`"* terpenuhi pada kode (6am.2). Satu selisih kontrak dicatat: pesan `404` 31.2 berbeda dari kode — diusulkan kontraknya diselaraskan | `DRAFT` |
| 80 | 2026-09-30 | **`BE-LAB-77` dikerjakan — ✅ `SELESAI`** (bagian 6ak.8, [`BE-LAB-77.md`](../task/report/backend/BE-LAB-77.md)). `GET /lab-worklists/validation-queue` — `stage` wajib (`VAL-139`, nama tahap saja; angka ditolak), Patologi Klinik saja dengan pembacaan disiplin yang sama dengan tindakan validasi, cito lalu paling lama menunggu, ruas persis `r34` 29.4; tahap disaring `LabExaminationService.HasResultStatus` (cermin `DeriveResultStatus`) dan `referenceFlag` dari penghitung halaman hasil. `BelumSelesai()` mengeluarkan pemeriksaan dirilis (`r34` 29.8, `AC-17`). Order yang ditandai selesai manual tetap masuk antrean. Nol aksi baru; registri tetap 1575. **Terbukti:** build 0 error tanpa warning baru; harness 21/21 (`VAL-139`, isi dan urutan kedua tahap, 6/6 baris identik dengan `GET /{id}/result`, 6 kueri per halaman berapa pun barisnya, `AC-17`); regresi `BE-LAB-69` 31/31 dan `72`..`76` utuh; **HTTP terhadap PostgreSQL:** `422`, `200`, `401`, dan `403` yang sama dengan `/pending` dan `/cito-overdue`; satu-satunya hasil Final di dev (Mikrobiologi) tidak masuk antrean. **`BE-LAB-78` dan `BE-LAB-82` naik menjadi `SIAP DIKERJAKAN`** (6al.1, 6an.1) — dengan aturan yang sama dengan naiknya `BE-LAB-74` sesudah `BE-LAB-73` ⚠; batas ⚠ `BE-LAB-73`..`75` dicatat pada `BE-LAB-78`. `BE-LAB-80` dan `BE-LAB-85` kini tidak lagi menunggu `BE-LAB-77` | `DRAFT` |
| 79 | 2026-09-29 | **`BE-LAB-76` dikerjakan — ✅ `SELESAI`** (bagian 6ak.7, [`BE-LAB-76.md`](../task/report/backend/BE-LAB-76.md)). Lima belas ruas pada `LabExaminationResultFormResponse` — `resultStatus`, `resultEnteredByUserId`, ruas validasi dan rilis, kedua penanda, `deliveryBlockedReason` — terbaca pada lembar per order dan `GET /{id}/result`; nama pelaku satu kueri untuk seluruh baris; penanda, `resultStatus`, dan teks *belum dirilis* dari pembantu bersama yang juga dipakai `BuildCompletionResponse`. `resultProgress` pada `GET /lab-monitoring/clinical-pathology` dan `GET /lab-orders/{id}` lewat `LabOrderResultProgressRules` — pemeriksaan yang dihitung: tidak terhapus, tidak gugur, tidak batal. Nol kolom tersimpan; **`orderStatus` tak tersentuh**. **Terbukti:** build 0 error; harness 16/16 (5 = 5 kueri untuk 18 dan 4 baris; `AC-08`/`198`/`199`; gugur tidak menahan); regresi `BE-LAB-69` 31/31 dengan lembar tetap 8 kueri, dan `73`/`74`/`75` utuh; **HTTP terhadap PostgreSQL** pada kelima jalur baca, `orderStatus` identik sebelum dan sesudah. **`BE-LAB-77` dan `BE-LAB-81` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 78 | 2026-09-29 | **`BE-LAB-75` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6ak.6, [`BE-LAB-75.md`](../task/report/backend/BE-LAB-75.md)). `ReturnToAnalystAsync`: `VAL-126`/`127`, `VAL-134` (`422` belum divalidasi, `409` sudah dirilis), lapis orang `VAL-138` — kode validasi **atau** rilis, diperiksa di service karena satu atribut tidak dapat menyatakan "atau" — lalu `VAL-135`. Hasil kembali Draft; `ReopenCount` tetap; `Version` naik; satu riwayat `ReturnResultToAnalyst` berkode alasan; baris `ValidateResult` lama **tidak disentuh**. Endpoint `POST /{id}/result/return` (registri 1575, nol pemegang). `AddHistory` digeneralisasi. **Terbukti:** build 0 error; harness 20/20, termasuk riwayat validasi lama identik per ruas; regresi 38/38 dan 28/28; HTTP lima penolakan. **Belum:** pengembalian berhasil lewat HTTP. **Ketiga tindakan `S4` — validasi, rilis, *Kembalikan* — kini berdiri pada kode. `BE-LAB-76` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 77 | 2026-09-29 | **`BE-LAB-74` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6ak.5, [`BE-LAB-74.md`](../task/report/backend/BE-LAB-74.md)). `ReleaseAsync`: `VAL-126`/`127`, `VAL-133`, lapis orang dengan kode **rilis**, `VAL-131`/`132`, lalu `RegisterSignedAsync(LaboratoryResult, …)` **sebelum** tujuh kolom rilis dan riwayat `ReleaseResult` — seluruhnya satu `SaveChangesAsync`; `InvalidOperationException` → `422` `VAL-137` dengan `DbContext` bersih; bentrok `Version` dan index unik rekam medis → `409`. Pasien dari kunjungan order; perilis = penulis = penanda tangan; perangkat dan alamat jaringan tercatat. Endpoint `POST /{id}/result/release` (registri 1574, nol pemegang). `CancelAsync`: `VAL-143`. `isReleased` kini dari `ReleasedAt`. Aturan empat mata dan pembantu lain diekstrak supaya validasi dan rilis tidak bercabang. **Nol baris berkas Rekam Medis berubah.** **Terbukti:** build 0 error; startup; harness 28/28 dan regresi 38/38; HTTP lima penolakan; rekonsiliasi `INT-08` dev 0 = 0. **Belum:** rilis berhasil lewat HTTP — dev nol punya hasil tervalidasi. **`BE-LAB-75` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 76 | 2026-09-29 | **`BE-LAB-73` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6ak.4, [`BE-LAB-73.md`](../task/report/backend/BE-LAB-73.md)). `LabResultValidationService.ValidateAsync` dengan urutan persis 20.4 — `VAL-126`, `VAL-127`, `VAL-124`/`125`, lapis orang `VAL-128` (`403` bersebab, `503` bila tidak terbaca), `VAL-130`, `VAL-129`/`132` — lalu tujuh kolom, snapshot jabatan dari penempatan yang memegang aksi, satu riwayat `ValidateResult`, `Version` naik, bentrok `409`. Endpoint `POST /{id}/result/validate` (`LabExaminationResult : Validate`; registri 1572 → **1573**, **nol pemegang**). Reopen: `VAL-136` dan kini menaikkan `Version` — balapan 20.1 tertutup. `BuildCompletionResponse` menjadi satu penyusun bersama, bertambah ruas validasi, `resultStatus`, dan penanda berbunyi persis 20.10 butir 5. **Terbukti:** build 0 error; startup; harness **38/38**, termasuk jebakan urutan dan tiga balapan; HTTP tujuh penolakan tanpa menulis data. **Belum:** HTTP jalur berhasil, lapis orang, `VAL-136`, dan balapan sungguhan — butuh izin, penunjukan, dan hasil PK Final di database bersama; atomik riwayat saat balapan bergantung pada transaksi PostgreSQL (InMemory menyimpan riwayat pihak yang kalah). **`BE-LAB-74` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 75 | 2026-09-29 | **`BE-LAB-72` dikerjakan — ✅ `SELESAI`** (bagian 6ak.3, [`BE-LAB-72.md`](../task/report/backend/BE-LAB-72.md)). `LabClinicalPrivilegeResolver` — lapis orang kewenangan validasi dan rilis, baca saja, tanpa cache: `ResolveAsync(userId, discipline, kind, at)` menilai `WfpClinicalPrivilege` berkode sama persis, hanya baris yang berlaku pada **hari WIB** tindakan dengan tanggal akhir inklusif; satu baris `Revoked`/`Suspended`/`IsClinicalServiceBlocked` menolak; satu `Active` menerima beserta `PrivilegeId`. `ResolveActingPositionAsync` memilih penempatan yang **memegang** aksi, dengan syarat kelayakan disalin dari `AccessPermissionService`. `LabClinicalPrivilegeCodes` — usulan `LAB-VAL-PK`/`LAB-REL-PK` dan `For(disiplin, jenis)`. **Temuan yang menentukan aturan tanggal:** Human Resource menyimpan tanggal sebagai tanggal kalender berlabel tengah malam UTC — membandingkan jam akan menutup penunjukan 17 jam terlalu cepat. **Terbukti:** build 0 error, warning tetap 230; harness EF InMemory **43/43** — delapan sebab dan delapan pesan berbeda, batas 23.50/00.05 WIB, tiga jalur fail-closed, `AC-232`, `AC-239`. **Belum:** terjemahan SQL di PostgreSQL. **Temuan untuk pemilik Human Resource:** layar kredensialnya menghitung "hari ini" dengan tanggal UTC. **`BE-LAB-73` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 74 | 2026-09-29 | **Verifikasi runtime susulan — penahan Hemodialisa ditutup atas instruksi eksplisit pemilik modul.** Database dev ternyata tertinggal **14** migration dari sebelas modul, bukan dua. `database update` karena itu **tidak dipakai**: `AddHemodialysisManagement` lalu `AddLabResultValidationAndRelease` diterapkan lewat skrip per migration yang dibaca lebih dulu, dan **dua belas milik modul lain tetap tertunda**. `BE-LAB-70` naik → turun → naik terbukti; startup lolos seluruh seeder dengan registri 1572. **Naik menjadi ✅ `SELESAI`:** `BE-LAB-68` (`409` `VAL-120`/`121` lewat HTTP, nol baris berubah), `BE-LAB-69` (`200`/`422`/`404` jalur per order), `BE-LAB-70`, dan `BE-LAB-71` (18 endpoint dengan akun Kepala Instalasi sungguhan; `system-flags` `403` baginya). **`BE-LAB-67` tetap ⚠**: `VAL-122` `422` dan nol route lama kini terbukti, tetapi `AC-221`/`AC-222` menunggu langkah rilis 6aj.5. **Langkah rilis 20.7 butir 3 terlaksana:** izin kedua daftar diberikan lewat Akses Role — Kepala Instalasi `Read`/`Create`/`Update`, System Administrator `Read`/`SystemFlag` — dan kedua daftar terisi nilai usulan 20.8 atas nama kepala instalasi: `SAMPEL-TERTUKAR`, `SALAH-KETIK`, `SHIFT-TUNGGAL`. **Temuan:** belum ada akun pemegang jabatan System Administrator di dev | `DRAFT` |
| 73 | 2026-09-29 | **`BE-LAB-71` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6ak.2, [`BE-LAB-71.md`](../task/report/backend/BE-LAB-71.md)). `LabResultCorrectionReasonController` dan `LabFourEyesExceptionReasonController`, sembilan endpoint masing-masing, **nol `DELETE`**, `[AccessAction]` + `[AccessPermission]` berpasangan; dua service kembar dengan aturan `VAL-140`..`142` ditulis sekali (`LabResultReasonRules`); satu set DTO — `UpdateRequest` tanpa `IsActive`, `CreateRequest` tanpa `RequiresNote`; metadata tanpa `SortOptions` palsu; dua registrasi DI; nol seeder. **Satu tambahan di luar teks kontrak:** `UpdateRequest` menerima `reasonCode` opsional — tanpanya `VAL-142` yang dituntut AC tidak dapat terjadi. **Kode berhuruf kecil ditolak, tidak dinormalkan**, sesuai `r34` 29.6 — berbeda dari pola Organisme. **Terbukti:** registri 1564 → 1572; 18 endpoint di bawah dua tag persis; harness 33/33 pada kedua data induk, termasuk jebakan `isActive` pada `PUT`. **Belum:** HTTP — tabelnya menunggu migration `BE-LAB-70`; pencarian `ILike` tidak teruji di InMemory. **`BE-LAB-73` kini hanya menunggu `BE-LAB-72`** | `DRAFT` |
| 72 | 2026-09-29 | **`BE-LAB-70` dikerjakan — ⚠ `SELESAI SEBAGIAN`** (bagian 6ak.1, [`BE-LAB-70.md`](../task/report/backend/BE-LAB-70.md)). Dua model data induk alasan beserta configuration-nya (index unik **parsial** `IsDelete = false`); 14 kolom nullable, dua FK `Restrict`, dan dua index pada `LabExamination`; dua `DbSet`; lima enum; komentar `LabExamination.cs` diperbarui; migration `20260929041709_AddLabResultValidationAndRelease`. **Koreksi yang disetujui pemilik modul:** `ClinicalDocumentKind.LaboratoryResult = 15`, **bukan 14** — angka 14 sudah diambil `HemodialysisSession` (commit `89028993`), yang masuk sesudah rancangan diaudit pada `ddeb5ed8`. Dikoreksi juga pada rancangan 20.3-20.4, `INT-08`, dan kamus data 17.4 dan 18; `JenisYangDitegakkan` tidak disentuh. **Terbukti:** build 0 error; model identik dengan snapshot sebelum dan sesudah; skrip SQL maju-mundur dibaca — 14 kolom tanpa `DEFAULT`, kedua index unik `WHERE "IsDelete" = false`, kedua FK `ON DELETE RESTRICT`; registri tetap 1564; regresi `BE-LAB-68`/`69` 19/19 dan 31/31. **Diff snapshot besar tetapi netral:** blok duplikat sisa merge pada empat entity Farmasi dinormalkan EF — dibuktikan per blok dan per baris. **Belum:** migration **belum diterapkan** — database pengembangan dipakai bersama dan tertinggal `AddHemodialysisManagement`, sehingga penerapan berurutan akan ikut menjalankan migration modul lain; tidak ada PostgreSQL lokal. **`BE-LAB-71` dan `BE-LAB-72` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 71 | 2026-09-29 | **`BE-LAB-69` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6aj.3, [`BE-LAB-69.md`](../task/report/backend/BE-LAB-69.md)). `GET /by-order/{labOrderId}/results` dengan `VAL-123`; enum `LabReferenceFlag` tanpa `Critical`; sembilan ruas pada `LabExaminationResultFormResponse`; `referenceFlag` pada `PUT /result` dengan `IsOutOfNormalRange` tetap dikirim. `GET /{id}/result` dan jalur per order melewati **satu** penyusun, dan setiap baris lembar terbukti identik dengan jawaban tunggalnya. **Temuan yang mengubah cara kerja, bukan kontraknya:** batas nilai disunting **di baris yang sama** (`LabValueBoundService.cs:470-471`), sehingga `ResultValueBoundId` saja tidak membekukan rentang. Rentang saat hasil disimpan direkonstruksi dari `LabValueBoundHistory` — nilai lama pada perubahan pertama sesudah `ResultEnteredAt`. Nol migration. **Harness EF InMemory 31/31:** 18 baris dari 19; `High`/`Low`/`OutOfReference`; hasil lama tetap `High` sesudah dua perubahan batas; **8 kueri** untuk 18 maupun 4 baris, dibandingkan 62 kueri bila dipanggil per baris. Regresi `BE-LAB-68` 19/19. **Belum terbukti lewat HTTP** — penahan Hemodialisa. **Perlu keputusan pemilik sebelum cetakan:** rentang yang tampil adalah batas hari ini, sedangkan penanda memakai batas saat disimpan. **Backend `MVP-8` seluruhnya berdiri pada kode; `BE-LAB-70` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 70 | 2026-09-29 | **`BE-LAB-68` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6aj.2, [`BE-LAB-68.md`](../task/report/backend/BE-LAB-68.md)). `VAL-120` pada simpan Patologi Klinik dan Mikrobiologi — pada Mikrobiologi **sebelum** transaksi dan sebelum isolat lama ditandai hapus — dan `VAL-121` pada konsultasi. Keduanya satu salinan aturan (`EnsureResultNotFinalized`). **Keempat penulisan — simpan PK, simpan Mikrobiologi, Final, konsultasi — kini menaikkan `Version`**, dan `DbUpdateConcurrencyException` dijawab `409` *"Hasil ini baru saja diubah orang lain. Muat ulang lalu ulangi."* Temuan 20.1/20.12 tertutup. Reopen sengaja tidak disentuh (milik `BE-LAB-73`). Tiga berkas, nol migration — `Version` sudah token konkurensi. **Terbukti pada harness EF InMemory di luar repository, 19/19:** jalur setengah jalan tetap 1 isolat dan 12 baris; dua Final bersamaan `200` + `409` dengan `Version` 7 → 8; `+1` pada tiap penulisan yang berhasil; `AC-227` lengkap. **Belum terbukti lewat HTTP** — startup masih berhenti di seeder Hemodialisa, dicoba ulang sesudah merge `017d1819`. **Satu temuan dilaporkan, bukan ditambal:** batal, cito, dan duplo tetap `500` saat bentrok karena `SaveAsync` tidak menangkap `DbUpdateConcurrencyException`; kelas galat itu sudah ada sebelumnya. **`BE-LAB-69` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 69 | 2026-09-29 | **`BE-LAB-67` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (bagian 6aj.1, [`BE-LAB-67.md`](../task/report/backend/BE-LAB-67.md)). Kelima tindakan hasil kini `LabExaminationResult : Update`; cito, batal, dan duplo tetap `LabExamination : Update`; tiga route `/result/microbiology/*` diganti route netral **tanpa alias**; penjaga `VAL-122` di ketiga method; aksi riwayat Reopen `LabExamination.ReopenResult` untuk baris baru saja. Dua berkas source, nol migration, nol seeder kebijakan. **Terbukti dari DLL hasil build:** build 0 error; `PermissionRegistryValidator` lolos (1541 kunci), dijalankan lewat harness di luar repository; nol route lama di seluruh aplikasi. **Belum terbukti: seluruh kode status HTTP.** Startup Development berhenti di `HemodialysisMasterDataSeeder` (`42P01`, `HmdChecklistItem`) — migration `AddHemodialysisManagement` belum diterapkan di database dev bersama. Penahan itu milik modul Hemodialisa dan tidak disentuh. Uji dua akun `AC-221`/`AC-222` juga menunggu pemberian izin uji yang belum diinstruksikan. **`BE-LAB-68` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 68 | 2026-09-28 | **Gelombang `MVP-11` diturunkan dari `EPIC-LAB-17` — lima task backend `BE-LAB-82`..`BE-LAB-86`** (bagian 6an), di atas `LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, dan `LAB-PERM-v1` revision 12 yang disetujui pemilik modul pada hari yang sama beserta kedelapan butir 23.10. `BE-LAB-82` **tersendiri dan pertama**: memindah batas waktu cito dan himpunan disiplin yang dapat dirilis ke satu tempat, dengan uji karakterisasi sebelum dan sesudah — nol perubahan perilaku. `BE-LAB-83`..`85` satu laporan per task; `BE-LAB-84` membawa **satu-satunya migration** (`AddLabSpecimenDecidedAtIndex`). `BE-LAB-86` unduhan CSV dan pencatatan. **Prasyarat gelombang `MVP-9b` selesai**, termasuk `BE-LAB-77`. Langkah rilis `MVP-11c` (6an.7): langkah 2 `BLOCKED` sampai jabatan *manajemen* ditetapkan. **Impact scan:** BE `84383f64` → `4a94628a`, nol source. Catatan urutan dipasang juga pada `BE-LAB-78`. Hash masukan pada `traceability.md` bagian *Traceability gelombang `MVP-11`* | `DRAFT` |
| 67 | 2026-09-25 | **`LAB-API-v1` `r36`, `LAB-VAL-v1` `r14`, `LAB-STATE-v1` `r7` disetujui pemilik modul beserta keempat butir `02-backend-architecture.md` 22.7; `BE-LAB-81` direncanakan** sebagai gelombang tersendiri **`MVP-9e`** (bagian 6am.0-6am.1). Status `BLOCKED` → `MENUNGGU PENDAHULU` — `BE-LAB-76`. Batas waktunya: terpasang sebelum langkah 4 `MVP-9d`. Boleh sejajar dengan `BE-LAB-77`; jangan bersamaan dengan `BE-LAB-79` karena keduanya menyunting `LabOrderService.cs`. **Nol migration, nol permission.** Hash masukan pada `traceability.md` bagian *Traceability gelombang `MVP-9e`* | `DRAFT` |
| 66 | 2026-09-25 | **Keputusan pemilik modul `LAB-EVD-011` diturunkan** (bagian 6am). **`LAB-DEC-154`** menutup `LAB-CONFLICT-014` dan melahirkan **`BE-LAB-81` — penjaga penyelesaian order**, dicatat **`BLOCKED`** sebab kontrak `r36`/`r14`/`r7` masih `draft`; batas waktunya pasti: terpasang sebelum langkah 4 `MVP-9d`. **`LAB-DEC-155`** dan **`LAB-DEC-156`** melahirkan **nol task backend**. Penahan `MVP-9d` (6ak.10) dan `MVP-10c` (6al.5) diperbarui: `LAB-CONFLICT-014` dan pertanyaan pemakaian sebelum `S6` terjawab, `LAB-OPEN-045` diusulkan menahan. Nol task yang sudah ada berubah cakupan | `DRAFT` |
| 65 | 2026-09-25 | **Gelombang `MVP-10` diturunkan dari `EPIC-LAB-16` — tiga task backend `BE-LAB-78`..`BE-LAB-80`** (bagian 6al), di atas `LAB-API-v1` `r35`, `LAB-VAL-v1` `r13`, `LAB-STATE-v1` `r6`, dan `LAB-INT-v1` `r5` yang disetujui pemilik modul pada hari yang sama beserta kelima butir `02-backend-architecture.md` 21.10 dan **perubahan bunyi `VAL-126`**; `LAB-PERM-v1` rev 11 apa adanya. **Seluruhnya `MENUNGGU PENDAHULU`**: pemilik modul menegaskan gelombang ini baru dikerjakan **sesudah `MVP-9b` selesai**. **Nol migration.** **`BE-LAB-78` adalah penjaga keselamatan gelombang ini**: penjaga disiplin dan pemilihan kode per disiplin wajib berubah dalam satu task, sebab membuka yang pertama tanpa yang kedua membuat pemegang kode Patologi Klinik dapat memvalidasi Mikrobiologi tanpa satu galat. `BE-LAB-73` tetap menegakkan bunyi `VAL-126` `r12`; bunyi `r13` dipasang `BE-LAB-78`. **Langkah rilis `MVP-10c` `BLOCKED`** oleh `LAB-COORD-016`, penetapan pemegang kedua validasi Mikrobiologi, `LAB-OPEN-044`, `UNK-P14-03` diperluas, dan `DEC-LAB-017` sejenis (6al.5). Backend SHA disegarkan ke `cfafad8d` sesudah impact scan: nol berkas source berubah | `DRAFT` |
| 64 | 2026-09-25 | **Gelombang `MVP-9` diturunkan dari `EPIC-LAB-15` — delapan task backend `BE-LAB-70`..`BE-LAB-77`** (bagian 6ak), di atas `LAB-API-v1` `r34`, `LAB-VAL-v1` `r12`, `LAB-PERM-v1` rev 11, `LAB-STATE-v1` `r5`, dan `LAB-INT-v1` `r4` yang disetujui pemilik modul pada hari yang sama beserta kesepuluh butir `02-backend-architecture.md` 20.10. **Seluruhnya `MENUNGGU PENDAHULU`**: gelombang ini dimulai sesudah `MVP-8`. Satu migration, milik `BE-LAB-70`. **`BE-LAB-72` — pembaca kredensial Human Resource — adalah penjaga keselamatan utama epic ini** dan sengaja **tidak** meniru keputusan `OperatingRoomCredentialResolver`, yang mengizinkan data kosong. **Langkah rilis `MVP-9d` `BLOCKED`** oleh `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016`, dan `UNK-P14-03` (6ak.10) — dan karena resolver fail-closed, deploy kode sebelum itu **tidak membuka** pemakaian. **`BE-LAB-68` diperluas** dengan temuan desain 20.1: keempat penulisan hasil kini menaikkan `Version` dan menjawab `409` saat bentrok — janji `r33` 28.2 yang belum benar pada kode. `BE-LAB-67`..`69` belum mulai dikerjakan, jadi perluasan ini nol membongkar pekerjaan | `DRAFT` |
| 63 | 2026-09-24 | **Gelombang `MVP-8` diturunkan dari `EPIC-LAB-14` — tiga task backend `BE-LAB-67`..`BE-LAB-69`** (bagian 6aj), di atas `LAB-API-v1` `r33`, `LAB-VAL-v1` `r11`, `LAB-PERM-v1` rev 10, dan `LAB-STATE-v1` `r4` yang disetujui pemilik modul pada hari yang sama. `BE-LAB-67` **SIAP DIKERJAKAN**; `BE-LAB-68` dan `BE-LAB-69` menunggu pendahulunya — ketiganya menyentuh `LabExaminationService`, sehingga dikerjakan berurutan. **Nol migration pada seluruh gelombang.** Yang paling perlu dijaga: `BE-LAB-67` membuat **nol analis** dapat menulis hasil sampai admin memberi izin baru, sehingga **langkah rilis 6aj.5 wajib** dan `FE-LAB-35` wajib dirilis bersama. `FR-14.9` sengaja nol task. `S4` validasi dan rilis nol task — belum lolos gerbang. **Pembukuan:** header dokumen tertinggal di `57` sejak revision 58 dan dirapikan | `DRAFT` |
| 62 | 2026-09-23 | **Celah izin `FE-LAB-27` DITUTUP, dan `BE-LAB-66` naik menjadi ✅ `SELESAI`** (bagian 6ai). Enam pasangan izin diberikan bagi jabatan Kepala Instalasi lewat API role-access. **Satu jebakan dihindari lebih dulu dan pantas diingat: endpoint itu memakai `overwriteTarget: true` — ia MENGGANTI seluruh set, sehingga mengirim hanya enam pasangan baru akan menghapus 21 izin yang sudah ada.** Set lama dibaca dan dikirim ulang utuh; `totalAllowed` 21 → 27. **Grup pemetaan sengaja nol diberi izin sendiri** sebab `[AccessPermission]`-nya menunjuk `LabPathologyCategory`, persis yang `LAB-PERM-v1` rev 7 minta — kodenya benar, dan baris registry `LabProcedurePathologyCategory` yang lahir dari `[AccessController]` justru **nol pernah dibaca siapa pun**. **`AC-192` dan `AC-193` terbukti penuh**: `GET /{id}` dua arah pada ketiga grup, dan `PATCH status` dibuktikan dari tiga sisi — keluar dari `/options`, tetap pada `GET /`, ringkasan `15→14` — lalu **dipulihkan persis**. **`AC-194` terbukti separuh, dan batasnya disebut apa adanya:** `10/4/6` cocok persis dengan kenyataan yang sudah tercatat roadmap frontend, tetapi penurunannya nol diuji sebab grup pemetaan **nol punya `DELETE`** sehingga pemetaan uji nol dapat dibatalkan pada database bersama. **Alur pendaftaran lab lewat kiosk BERJALAN** — sesi `KSC-RSMMC-00018` terbentuk dengan `targetService: 2` dan `hasPhysicianRequest: true`, dan keduanya **terbaca utuh** oleh panel sesi `FE-LAB-14`; satu baris uji beridentitas `ZZTEST9999999999` tertinggal dan didaftar terbuka. **Sapuan superadmin atas 331 route: 256 `200`, 58 `404` yang benar, 10 `405`, 6 `400` yang keenamnya tepat, dan SATU `500`** — `finance-management/master-data/bank-accounts`, akarnya proyeksi `ValueTuple` yang nol dapat diterjemahkan EF Core; **milik Finance Management, nol disentuh** sebab di luar cakupan. **Modul Laboratorium: 23 dari 23 jalur `200`, nol galat.** Satu butir menunggu keputusan pemilik: matriks memberi `Read` kepada Dokter Lab dan Petugas Lab, bukan kepada kepala instalasi, padahal layar kelola wajib memuat daftar sebelum dapat mengubah | `DRAFT` |
| 61 | 2026-09-23 | **Modul Laboratorium diperiksa dengan akun sungguhan, dan pemeriksaan itu membantah penahan yang sudah lima kali disalin** (bagian 6ah). Alamat `LAB-REQ-013` **dikoreksi**: Kepala Instalasi Laboratorium adalah **dr. Bima Prasetya, Sp.PK**, bukan dr. Arya Wicaksana, Sp.Rad — beliau Radiologi, dan manifest sendiri sudah mencatatnya begitu. **Nama yang benar bahkan sudah ada di dua dokumen lain** — `testing/readiness-report.md` dan laporan `FE-LAB-34` — sehingga yang keliru hanyalah rantai nota `DEC-LAB-011`. **Itu menjelaskan kenapa nota tak berjawab lima hari: ia di tangan yang bukan pemiliknya.** Koreksi ini juga **menjawab satu dari dua hal terbuka pada nota** — yang dipimpin adalah Instalasi Laboratorium — dan **menajamkan** yang kedua, sebab `Sp.PK` adalah satu dari tiga disiplin, sehingga menetapkan bagi Mikrobiologi dan Patologi Anatomi berarti menetapkan di luar disiplin beliau sendiri. **`Jwt:Key` NOL pernah menjadi penahan:** kuncinya sudah ada di `appsettings.Development.json`, dan aplikasi hidup pada percobaan pertama — lima laporan menandai `NOT RUN` dengan alasan yang salah, dan bentuk kesalahannya adalah penahan yang dicatat sekali lalu **disalin lima kali tanpa dicoba ulang**. **Hasil sapuan 22 jalur baca: NOL `500`** — 8 grup `200`, 11 `403`, 5 `404` yang memang benar sebab controller-nya nol punya `GET /`. **Kesebelas endpoint `BE-LAB-66` terbukti terdaftar dan ter-routing**, dibedakan dari `404` jalur yang memang tak ada. **SATU CELAH NYATA DITEMUKAN, DAN IA MENAHAN `FE-LAB-27`:** akun Kepala Instalasi ditolak `403` pada ketiga grup Patologi Anatomi padahal `LAB-PERM-v1` rev 7 menugaskannya kepada beliau; hak akses datang dari `SysAccessPolicies` per `(DepartmentId, PositionId)` dan **nol baris** ada bagi pasangan jabatan ini. **Ketiga layar dapat dibangun, tetapi orang yang layar itu dibuat untuknya nol dapat membukanya** — dan itu nol akan terlihat dari uji unit maupun build. Satu pertanyaan ikut diangkat: matriks memberi `Read` kepada Dokter Lab dan Petugas Lab, bukan kepada kepala instalasi, padahal layar kelola wajib memuat daftar sebelum dapat mengubah. **Catatan kesiapan ikut diperbarui** — `Kepala Instalasi Laboratorium` nol lagi 0 pengguna. Nol baris source disentuh; pemeriksaan **baca-saja**, nol data dev tersentuh | `DRAFT` |
| 60 | 2026-09-23 | **Papan kendali status seluruh task backend ditambahkan (bagian 6ag), dan ketiga penahan non-kode diverifikasi ulang.** **72 task pernah ada: 68 selesai** (4 berkatatan), **1 tertahan**, **3 dibatalkan/dilebur**, dan **NOL siap dikerjakan**. Angkanya diturunkan dari **laporan task** — artefak yang lahir bersama pekerjaannya — lalu dicocokkan terhadap blok roadmap, bukan sebaliknya, dan cara memperolehnya dituliskan supaya dapat diperiksa ulang. **Pemeriksaan itu menemukan sapuan 6ab memuat DUA kekeliruan, bukan nol:** `BE-LAB-46` dicatat 🧊 `DIBEKUKAN` padahal dibatalkan empat hari sebelumnya *(sudah dikoreksi revision 59)*, dan `BE-LAB-23` dicatat ✅ *"selesai, berlaporan sendiri"* padahal laporannya berisi **pembatalan**. **Keduanya lahir dari cara yang sama — menyimpulkan status dari keberadaan artefak, bukan dari isinya** — dan sapuan itu sendiri sudah menuliskan peringatan atas kelas ini sebelum jatuh ke dalamnya pada kedua tabel terakhirnya. **Ketiga penahan non-kode diverifikasi ulang terhadap bukti hari ini, dan ketiganya masih hidup — nol yang basi:** `LAB-COORD-011` masih nol gerbang pesan dan nol pustaka PDF, tujuh hari sejak verifikasi 2026-09-16 dan nol bergerak; `LAB-OPEN-039` masih nol berkas gambar berformat apa pun di seluruh folder blueprint, `evidence/` memuat empat berkas `.md` berisi uraian; `DEC-LAB-011` masih belum dijawab, lima hari sejak diajukan lewat `LAB-REQ-013`. **Ketiganya nol dapat ditutup dari sisi rekayasa, dan itu dinyatakan apa adanya** — yang ditanyakan `DEC-LAB-011` adalah siapa berwenang menilai kompetensi seseorang menyatakan angka hasil laboratorium benar, `LAB-COORD-011` adalah pengadaan milik pemilik platform, dan `LAB-OPEN-039` adalah penyerahan berkas. **Kesimpulan yang pantas dibaca dari entri ini: yang menghalangi modul ini maju bukan lagi backend.** Nol baris source disentuh pada revisi ini | `DRAFT` |
| 59 | 2026-09-23 | **`BE-LAB-66` selesai pada hari yang sama ia dibuka — ketiga grup Patologi Anatomi mencapai permukaan penuh, dan penahan `FE-LAB-27` hilang** (bagian 6af). `r32` disetujui pemilik modul lebih dulu; tanpa itu task ini berhenti pada langkah pertama, sebab kontrak yang masih draft adalah gerbang keras. Sebelas endpoint pada sembilan berkas source, **nol migration, nol entity, nol permission baru**. **Satu jalur sengaja NOL ditulis ulang:** `GetByIdAsync` grup pemetaan sudah ada sejak `BE-LAB-50` sebagai pembantu internal, dan bentuk maupun penolakan `404`-nya sudah persis yang dituntut baseline — yang berubah hanya pengubah aksesnya, sebab menulis jalur kedua untuk bentuk yang sama melahirkan dua kebenaran yang pasti bercabang. **SATU SELISIH `BE-LAB-65` DITEMUKAN DAN SENGAJA NOL DITAMBAL, dan ini butir yang paling pantas dibaca:** `LabFilterMetadataFactory.LabOrganism()` beserta kembarannya mengirim `SortOptions` berisi tiga pilihan urutan, padahal kedua query DTO-nya **nol punya ruas `SortBy`** dan daftarnya diurutkan tetap di dalam service — layar yang merendernya menampilkan kendali yang **nol mengubah satu baris pun**, dan kepala instalasi akan menyimpulkan urutannya sudah diatur. Ketiga grup PA karena itu mengirim `SortOptions` **kosong**; kedua grup Mikrobiologi nol disentuh sebab memperbaikinya menyentuh cakupan task lain **dan** menambah ruas sort pada endpoint daftar yang sudah berjalan bertentangan dengan `r32` bagian 27.6 yang baru saja disetujui. **Risiko `AccessMenuSeeder` 6ac.5 diperiksa:** `LabPathologyCategoryController` kini memuat enam method bernama `Read`, tetapi `DisplayName` dan `SortOrder` sudah seragam sejak `BE-LAB-50`; hanya `Description` yang diseragamkan di sini. **BATAS VERIFIKASI DISEBUT APA ADANYA:** kesebelas endpoint **nol pernah dipanggil** — aplikasi gagal start karena `Jwt:Key` belum dikonfigurasi, nilainya rahasia pemilik dan nol ditebak; `AC-192`..`AC-194` karena itu `NOT RUN`, bukan disimpulkan dari kode yang terbaca benar. **Satu koreksi pembukuan ikut ditutup:** blok task 6i.3 tertinggal menandai `BE-LAB-46` 🧊 `DIBEKUKAN` padahal bagian 6i.6b membatalkannya 2026-09-18 — dan sapuan status 6ab pada 2026-09-22 membaca blok itu lalu mencatatnya sebagai satu dari dua task "yang benar-benar masih terbuka". **Sapuan yang dibuat untuk menutup status stale jatuh ke dalam kelas yang sama pada baris terakhirnya.** Yang benar-benar terbuka per hari ini **satu**: `BE-LAB-41` | `DRAFT` |
| 58 | 2026-09-23 | **`BE-LAB-66` DIBUKA atas instruksi pemilik modul — permukaan baseline tiga data induk Patologi Anatomi** (bagian 6ae). Ia menutup selisih yang `BE-LAB-65` bagian 6ad.1 **sengaja catat alih-alih tambal**, supaya `FE-LAB-27` nol tersandung pada hal yang sudah diketahui — dan ini kali ketiga bentuk kegagalan yang sama muncul pada modul ini: permukaan yang nol pernah dijadikan task oleh siapa pun, sehingga sapuan yang menyisir daftar task nol akan menemukannya. Selisihnya **diperiksa ulang terhadap source hari ini**, bukan disalin dari catatan, dan pemeriksaan itu **mengoreksi catatan 6ad.1**: grup pemetaan tercatat *"kurang kelimanya"*, padahal `LabProcedurePathologyCategory` **nol punya `IsActive`** — ia baris pemetaan, bukan data induk berstatus — sehingga `PATCH /{id}/status` nol berlaku dan `GET /options` nol punya pembaca. Yang benar-benar kurang di sana **tiga**, bukan lima; totalnya **sebelas endpoint**, bukan tiga belas. **Satu ruas ringkasan diusulkan karena ia menjawab penahan yang bukan kode:** `unmappedProcedure` memberi kepala instalasi angka jenis pemeriksaan Patologi Anatomi yang belum digolongkan — pekerjaan yang `FE-LAB-28` tunggu dan yang sampai sekarang nol punya cara dihitung selain membuka daftar satu per satu. **Risiko `AccessMenuSeeder` dari 6ac.5 diperiksa dan separuh sudah tertutup:** `DisplayName` dan `SortOrder` ketiga controller sudah seragam per nama aksi, `Description` belum. **Penahannya tunggal dan bukan teknis** — amandemen `LAB-API-v1` `r32` belum disetujui; `BE-LAB-50` sudah selesai sejak 2026-09-18. Nol baris kode disentuh pada revisi ini. *(Catatan pembukuan: tabel ini melompat dari revision 57 bertanggal 2026-09-18 ke sini; pekerjaan 2026-09-21 dan 2026-09-22 tercatat sebagai bagian 6s–6ad, bukan sebagai baris revisi. Selisih itu **dicatat, tidak dibackfill** — menyimpulkan ulang urutan kejadian dari ingatan dokumen adalah persis yang dilarang catatan serupa pada roadmap frontend revision 22.)* | `DRAFT` |
| 57 | 2026-09-18 | **`BE-LAB-44` selesai — gelombang `MVP-6a` dibuka, dan cara mengisi data induk Mikrobiologi berdiri sejak hari pertama.** Dua model, dua configuration, dua service, dua controller (8 endpoint), satu migration yang **diterapkan**. **`AC-98`** kode unik: `POST` berulang `409`, dan normalisasi terbukti — `  zZtEsT-oRg  ` ditolak sama dengan `ZZTEST-ORG`. **`AC-99`** baris nonaktif **tidak hilang**: `IsActive=false` dengan `IsDelete=false`, terbaca pada layar kelola (1) dan lenyap dari pilihan analis (0) — pemisahan dua audiens yang tanpanya analis dapat memilih kuman yang sudah ditarik, **atau** kepala instalasi nol dapat mengaktifkannya kembali. **`AC-100`** nol `DELETE`: `405` pada kedua resource. Index unik pada kedua kode **berbentuk parsial**, diverifikasi pada database. **SATU SELISIH CAKUPAN DILAPORKAN, DIPUTUS LEWAT URUTAN WEWENANG:** roadmap menulis *"CRUD memakai `ApplicationDbContext` langsung — tanpa service"*, sedangkan `BACKEND_ENGINEERING_CONTRACT.md` menetapkan **Controller → Module Service → DbContext** dan `AGENTS.md` menyatakan controller yang mengakses DbContext langsung **nol memberi wewenang** pada `NEW CODE`; baris **Reuse** pada roadmap yang sama juga mengandaikan service, sebab `LabSpecimenType` punya satu. Kedua service **sengaja tidak diabstraksikan** menjadi satu: nama kolomnya berbeda, dan antarmuka bersama membuat query EF nol dapat diterjemahkan. **Dua baris uji berawalan `ZZTEST-` tertinggal dalam keadaan NONAKTIF** dan didaftar pada laporannya. **Penahan `MVP-6c` yang tersisa bukan kode**: daftar organisme dan antibiotik yang sebenarnya milik kepala instalasi bersama `DR-LAB-002` | `DRAFT` |
| 56 | 2026-09-18 | **`BE-LAB-52` selesai — gelombang `MVP-6b2` tuntas, dan DUA CACAT DITEMUKAN PENGUJIAN, bukan pembacaan.** Enam endpoint, tujuh DTO, satu service, nol migration. **`AC-136`..`AC-142` ketujuhnya terbukti terhadap aplikasi yang berjalan**, dan DoD logger terbukti **nol** memuat isi laporan maupun konteks klinis — lima kata uji dicari pada log aplikasi, nol kemunculan. **CACAT PERTAMA: `GET /suggestions` menggolongkan Imunohistokimia ke Histologi**, sebab kata kunci `HISTO` termuat di dalam kata "Imuno**histo**kimia" dan pencocokannya hanya berjalan pada nama; diperbaiki dengan mencocokkan **kode dan nama**, sehingga `LAB-IHK-ER` tertangkap `IHK` lebih dulu. Cacat itu lahir dari `BE-LAB-50` dan diperbaiki di sini karena di sinilah ia terbukti. **CACAT KEDUA: `reopen` tanpa alasan menjawab `400` dengan pesan kosong**, sedangkan `VAL-97` menetapkan `422` beserta kalimatnya bagi pengguna — `[Required]` pada DTO menembak lebih dulu sehingga aturan bisnisnya **nol pernah tercapai**, kelas kesalahan yang sama dengan penjaga `VAL-76` yang dicabut pada `r18`. **`AC-136` DIBUKTIKAN PADA PESANAN EMPAT GOLONGAN**, dan pasangan "Histologi + IHK" pada baris Risiko **dikoreksi** karena keduanya nol beririsan; hasilnya **19 pasangan keberlakuan → 15 ruas**, empat bergolongan ganda. **SATU SELISIH CAKUPAN DILAPORKAN:** rencana menulis delapan DTO, yang lahir **tujuh** — DTO kedelapan tidak didirikan hanya demi cocok dengan angka, sebab bentuk tanpa pembaca adalah pola `BE-EXT-04` yang sudah pernah dibayar modul ini. **DATA UJI TERTINGGAL DI DEV dan didaftar satu per satu** pada laporannya: empat pemetaan golongan yang **perlu ditinjau kepala instalasi**, satu pesanan `LAB-RSMMC-000009`, satu laporan berisi teks jelas-jelas palsu, satu konteks klinis, dan satu wadah | `DRAFT` |
| 55 | 2026-09-18 | **`BE-LAB-51` selesai — tiga tabel laporan berdiri, dan tiga dari empat AC-nya dibuktikan TERBALIK.** `LabPathologyReport`, `LabPathologyReportValue`, dan `LabPathologyOrderContext` beserta enum `LabPathologyFindingStatus`; migration `AddLabPathologyReport` diterapkan. **`AC-132`** ketiga index unik parsial (3/3). **`AC-133`** dibuktikan dua arah: kolom `LabPathologyReport` berjumlah tujuh dan seluruhnya dikenali, sementara pencarian terbalik `IssuedAt`/`EffectiveAt`/status lifecycle menghasilkan **0 baris**. **`AC-134`** dibuktikan terbalik: `LabExamination` nol punya kolom `Pathology*` dan `LabOrder` nol punya kolom konteks klinis — **nol `ALTER TABLE` pada tabel berisi data**. **`AC-135`** dibuktikan terbalik: `LabPathologyReport` punya tepat **satu** FK (`LabOrderId`), dan nol FK menyentuh `AnalystUserId` maupun `FinalizedByUserId`. **Yang paling dijaga: nol kolom status lifecycle** — sebab bila `Final` diperlakukan sebagai rilis, `LAB-DEC-003` bertabrakan dengan `LAB-DEC-090` pada orang yang sama. **DUA TEMUAN DIBAWA KELUAR:** (1) `LabResultForm` **nol punya nilai `AnatomicPathologyNarrative`** yang diandaikan arsitektur bagian 15.9 — ia milik `BE-LAB-45` yang belum dibangun, dan nol menahan task ini; (2) **separuh `AC-135` belum dapat diuji** sebab task ini nol punya penulis — kewajiban menulis `null` alih-alih `Guid.Empty` diwariskan ke `BE-LAB-52`, dan tanpa FK, `Guid.Empty` **nol akan ditolak database**. `BE-LAB-52` naik `SIAP DIKERJAKAN` | `DRAFT` |
| 54 | 2026-09-18 | **`BE-LAB-50` dikerjakan sampai batas wewenangnya, dan dua selisih dibawa keluar alih-alih ditambal.** Empat tabel data induk berdiri beserta migration `AddLabPathologyMasterData`; **empat index unik SELURUHNYA parsial** (`AC-128` 4/4), **nol endpoint `DELETE`** pada ketiga controller (`AC-130`), dan `GET /suggestions` terbukti **nol menyimpan** (`AC-131` — satu-satunya `Add(` dan `SaveChangesAsync` berada di luar jalurnya). Build hijau 0 error; nol warning berasal dari berkas baru. **Selisih pertama, `AC-129`:** ia menulis **21** pasangan, sedangkan rinciannya sendiri berjumlah **19** — dan `LAB-EVD-003` bagian 5.6 juga menghasilkan 19. Selisih 19 terhadap 15 ruas adalah **empat** ruas yang dipakai dua golongan, bukan enam; catatan risiko benar arahnya dan salah angkanya. Seeder diisi 19 sesuai bukti, dan **nol pasangan dikarang** agar cocok dengan 21 — mengarang keberlakuan berarti memunculkan ruas pada formulir diagnostik yang nol pernah diminta siapa pun. **Selisih kedua, cakupan:** ia menulis "dua controller" sedangkan kontrak `r25` bagian 20.3 menetapkan **tiga base URL**; kontrak yang diikuti. **Satu temuan untuk frontend:** ketiga resource **nol punya `GET /{id}`** — kelas kesalahan yang sudah dibayar modul ini lewat `r6`; diusulkan sebagai `r26` bila dikehendaki, tidak ditambal sepihak. **`AC-129` DIKOREKSI menjadi 19 dan disetujui pemilik modul**, pada roadmap ini dan pada `02-backend-architecture.md` bagian 15.12 sekaligus. **MIGRATION DITERAPKAN dan seeder DIJALANKAN atas wewenang eksplisit pemilik modul**, terhadap dev miliknya sendiri; nol reset database, nol perubahan credential. **Keempat AC terbukti pada database sungguhan:** empat tabel berdiri, keempat index unik berpredikat `("IsDelete" = false)`, isi 4 / 15 / **19** dengan pecahan 3/3/3/10, dan pemetaan `0` yang memang disengaja beserta peringatan penyalaannya. **Database membuktikan aritmetikanya sendiri:** empat ruas — `MAKROSKOPIK`, `MIKROSKOPIK`, `KESIMPULAN`, `ANJURAN` — terbukti dipakai dua golongan, sehingga 15 + 4 = 19. `BE-LAB-51` naik menjadi `SIAP DIKERJAKAN` | `DRAFT` |
| 53 | 2026-09-18 | **Gerbang kontrak `MVP-6b1`/`MVP-6b2` TERBUKA.** `LAB-API-v1` `r25`, `LAB-VAL-v1` `r8`, dan `LAB-PERM-v1` rev 7 **disetujui** pemilik modul pada 2026-09-18 sore. `BE-LAB-50` naik dari ⛔ `MENUNGGU PERSETUJUAN KONTRAK` menjadi ✅ `SIAP DIKERJAKAN`. **`BE-LAB-51` dan `BE-LAB-52` nol berubah statusnya dan itu bukan kelalaian** — keduanya memang tidak pernah tertahan kontrak saja; penahan mereka adalah **pendahulunya**, dan penahan itu masih berdiri. Urutan `MVP-6b1` → `MVP-6b2` **tetap tidak boleh ditukar**. **Nol acceptance criteria, nol cakupan, dan nol dependency task yang berubah** — yang berubah hanya gerbangnya. Dicatat juga apa yang **tidak** ikut terbuka: `S4e` tetap tertahan `DEC-LAB-011`, gambar PA tetap `DEC-LAB-016`, ruas HL7 tetap `LAB-COORD-012`, cetak bahasa Inggris tetap `LAB-COORD-013` — keempatnya **BAGIAN, bukan slice**, dan nol menahan ketiga task ini | `DRAFT` |
| 52 | 2026-09-18 | **Bagian Patologi Anatomi diturunkan ulang sesudah `S4c` dirancang ulang.** `BE-LAB-46` **dibatalkan**, digantikan `BE-LAB-50`, `BE-LAB-51`, dan `BE-LAB-52`; gelombang `MVP-6b` dipecah menjadi `MVP-6b1` data induk dan `MVP-6b2` laporan. **Nol baris kode terbuang, sebab nol baris pernah ditulis** — dan itu satu-satunya sebab pembatalan ini murah. **`BE-LAB-45` DIPERSEMPIT**: ketiga kolom `Pathology*` dicabut dari cakupannya, tersisa `MicrobiologyFinding` saja. Bila task itu sudah dikerjakan, yang tertinggal tiga kolom `varchar(4000)` tanpa penulis dan tanpa pembaca — **persis `BE-EXT-04`**. **Lima belas acceptance criteria baru, `AC-128`..`AC-142`, dan lima di antaranya berbentuk ketiadaan** — nol `DELETE`, nol kolom status hasil, nol `IssuedAt`/`EffectiveAt`, nol `ALTER TABLE` pada tabel berisi data, nol tombol rilis. **`AC-129` diberi peringatan risiko tersendiri**: keberlakuan parameter berisi **21 pasangan**, bukan 15 — selisihnya justru parameter yang dipakai dua kategori, dan `Anjuran` adalah buktinya. **`AC-136` inti seluruh gelombang ini**: satu pesanan Histologi + IHK wajib menampilkan `Anjuran` **sekali**, dan satu-satunya cara membuktikannya adalah menyiapkan pesanan dua kategori yang sungguhan. **Ketiga task `MENUNGGU PERSETUJUAN KONTRAK`** — `r25`, `r8`, dan rev 7 belum disetujui | `DRAFT` |
| 51 | 2026-09-18 | **Gelombang `MVP-6` diturunkan dari `EPIC-LAB-13` — enam task backend, `BE-LAB-44` sampai `BE-LAB-49`** (bagian 6i). Seluruhnya `SIAP DIKERJAKAN`; kontrak `LAB-API-v1` `r24`, `LAB-VAL-v1` `r7`, dan `LAB-PERM-v1` rev 6 sudah `approved` 2026-09-18, sehingga nol task berstatus `TERTAHAN` oleh kontrak. **Urutan gelombang berbasis risiko, bukan abjad:** `MVP-6b` Patologi Anatomi mendahului `MVP-6c` Mikrobiologi karena PA nol bergantung pada data induk mana pun, sedangkan layar Mikrobiologi dengan daftar organisme kosong adalah layar yang **tidak dapat dipakai sama sekali**. **`BE-LAB-49` berdiri sendiri dan itu keputusan yang saya jelaskan alasannya**: ia membuktikan index unik parsial benar-benar mengizinkan hapus-lalu-pilih-ulang. Yang dipisahkan **pembuktiannya**, bukan migration-nya — memisahkan index dari tabelnya akan meninggalkan jendela waktu ketika duplikat dapat tertulis, dan itu lebih berbahaya daripada yang hendak dicegah. Modul ini sudah membayar kelas kesalahan itu lewat `LAB-CONFLICT-005`. **Tiga acceptance criteria sengaja berbentuk ketiadaan** — `AC-100` nol `DELETE`, `AC-103` nol status hasil bertambah, `AC-107` nol jalur simpan sebagian — sebab ketiganya hal yang paling mungkin ditambahkan pelaksana dengan niat baik. **Satu pekerjaan yang bukan pekerjaan programmer dicatat sebagai penahan `MVP-6c`** (bagian 6i.7): daftar organisme dan antibiotik **terisi**. `BE-LAB-44` menyediakan jalannya, bukan isinya — dan `LAB-COORD-006` serta `MST-POS-WRITE` membuktikan menyerahkannya pada "nanti diisi" adalah cara ketiganya terjadi. **Dua penahan dibawa ke seluruh gelombang:** `LAB-SRC-UNCOMMITTED` memaksa pelaksana membaca pola `S4a` dari working tree sebab ia nol ada pada commit mana pun, dan `LAB-RDY-C04` memaksa verifikasi berupa pemeriksaan sungguhan terhadap database | `DRAFT` |
| 50 | 2026-09-17 | **Utang pemeriksaan cacat tanggal ditutup, dan hasilnya lebih besar daripada yang diperkirakan.** `r18` sempat mencatat *"grup `Lab Order` dan `Lab Specimen` belum diperiksa"*; pemeriksaan itu dijalankan dan menemukan **lima endpoint** terkena, bukan dua yang diduga — daftar dan rekap pesanan, daftar dan rekap wadah, serta pantau pemakaian jenis Lainnya, seluruhnya menjawab **`500`** untuk tanggal polos `YYYY-MM-DD`. **Satu negatif palsu dicatat supaya caranya tidak ditiru:** putaran pertama menyimpulkan `lab-specimen-types` selamat, padahal yang diprobe adalah `/summary` — endpoint yang **nol menerima** ruas tanggal, sehingga parameternya diabaikan dan jawabannya `200` tanpa membuktikan apa pun. **Probe yang `200` karena tidak membaca masukannya terlihat persis sama dengan probe yang benar-benar lulus.** Aturannya dipindah ke `LabQueryDateRange` — satu tempat, enam pemanggil — karena enam salinan aturan yang sama pasti bercabang, dan cabangnya nol menimbulkan galat, hanya tanggal yang salah pada satu layar dan benar pada layar lain. Dibuktikan isinya, bukan hanya kode statusnya: pencarian satu hari pada `lab-orders` mengembalikan 3+2+3 = **8**, yaitu seluruh pesanan aktif. **Satu batas ditulis jujur:** bentuk polos dan bentuk `...Z` **bukan rentang yang identik** — yang pertama hari kalender WIB, yang kedua UTC apa adanya; keduanya sama pada data ini karena barisnya jauh dari batas hari. **`BE-LAB-41` ditambahkan sebagai task tertahan yang rancangannya sudah lengkap** (`02-backend-architecture.md` bagian 13), menurunkan `LAB-DEC-066`. **Counter telanjang ditolak dengan alasan terukur:** aturan "kegagalan tidak menambah angka" berarti kegagalan nol meninggalkan jejak, sehingga `0` tidak dapat dibedakan dari "sudah tiga kali gagal" — padahal keputusannya sendiri menyediakan tombol kirim ulang khusus untuk keadaan itu. Gantinya log dengan counter sebagai **turunan**. **Migration-nya sengaja tidak dibuat**, dan itu butir terpenting: tabelnya nol punya penulis **dan** nol punya pembaca, sehingga mendirikannya sekarang mengulang `BE-EXT-04` dengan kedua sisi kosong sekaligus | `DRAFT` |
| 49 | 2026-09-17 | **`BE-EXT-05` selesai, dan dengan itu seluruh task backend modul Laboratorium tuntas. Tetapi yang paling pantas dibaca dari entri ini bukan tasknya — melainkan bahwa kedua penahannya tidak pernah ada.** Dikerjakan atas wewenang pemilik `registration-management` **Andry Zain**, pilihan **A** pada `LAB-REQ-012`. **Kedua penahan terbantah dalam satu jam pemeriksaan, dan keduanya salah dengan cara yang persis sama: menyebut nama yang benar pada jalur yang salah.** `LAB-OPEN-025` menunjuk `EncounterIntakeService.RegisterAsync` yang memang menuntut `PatientEncounter:Create` — tetapi itu jalur **layar pendaftaran pasien lab** (`BE-LAB-08`), bukan jalur kiosk. Kiosk menempuh **`POST /patient-encounters/kiosk`**, yang **sudah ada**, dijaga hanya `[Authorize(Policy = KioskReadPolicy)]`, dan **nol** memikul `[AccessPermission]`. Route itu bahkan sudah mengerjakan hampir seluruh butir 3 `BR-46`: menerima `KioskScanSessionId`, menandai `IsFromKiosk`, membentuk nomor antrean, menandai sesi terpakai, dan menolak Penjamin Perusahaan. **Pilihan A yang baru disetujui itu sudah berdiri di source sejak sebelum diusulkan.** Ketiadaan `[AccessPermission]` diperiksa benar berarti nol pemeriksaan izin: ia `TypeFilterAttribute` yang menjalankan filter, sedangkan `AccessActionAttribute` yang dipikul route kiosk hanyalah `Attribute` metadata katalog — dan `Program.cs` nol mendaftarkan filter global. `LAB-OPEN-026` menunjuk `IsAvailableForKiosk`, kolom yang **nol disebut** `PatientEncounterController` maupun `EncounterIntakeService`; yang benar-benar dituntut adalah **`IsAvailableForRegistration`**, dan pada `SU-LAB-001` nilainya **`true`**. **Sisa yang benar-benar belum ada karena itu satu hal:** butir 4 `BR-46` — penutupan otomatis akhir hari layanan. Empat berkas baru di Registrasi, satu di Laboratorium; **nol migration, nol kolom baru, nol endpoint baru** — ketiga kolom `NoShow*` pada `RegPatientEncounter` dan `TrxQueue` ternyata sudah ada. **Penyaringnya dibangun agar tidak mungkin melebar, bukan sekadar ditulis sempit,** dan itu keputusan perancangan yang paling menentukan pada task ini: sasaran diambil dari `IEncounterContinuationProbe.TargetService` — bukan dari konfigurasi, bukan dari konstanta — sehingga **nol penjawab terdaftar berarti nol kunjungan ditutup**, dan mencabut pendaftaran penjawab membuat unit itu **berhenti** ikut ditutup alih-alih ditutup membabi buta. Antarmuka itu juga menjaga arah ketergantungan tetap satu jalan, dan itu **diukur**: `LaboratoryManagement` menyebut `RegistrationManagement` pada 6 berkas (kini 7), sebaliknya **0 dalam kode** — nol `using`, nol tipe, nol pemanggilan — dan tetap 0 sesudah task ini; satu-satunya kemunculan namanya ada di dalam komentar yang menjelaskan mengapa arahnya dijaga. **Selektivitasnya diukur terhadap `QuilvianNewDevYoga`, bukan diperkirakan, dan nol baris diubah untuk mengukurnya:** penyaring sebagaimana ditulis cocok **0** kunjungan; tanpa klausa tujuan **14**; tanpa klausa kiosk **157**, yang **91** di antaranya `WaitingForNurse` — pasien poliklinik yang sedang duduk menunggu dipanggil. Itulah harga satu klausa yang hilang, dan itulah alasan bentuk kodenya. **Empat cabang kemudian dibuktikan lewat aplikasi yang benar-benar menyala** — satu yang harus tertutup dan **tiga yang harus tetap utuh**; ketiganya bertahan, yang pertama berpindah `5 → 11` beserta antreannya, 15 kunjungan kiosk nyata dan 91 `WaitingForNurse` tidak bergeser satu pun, idempotensi terbukti, nol baris uji tertinggal. Pukul batasnya diturunkan lewat **variabel lingkungan**, sekaligus membuktikan tuntutan `LAB-DEC-059` bahwa angkanya dapat diubah tanpa rilis ulang. **Dan uji itulah yang menemukan satu cacat — persis kelas yang paling berbahaya pada modul ini.** Putaran pertama **gagal seluruhnya**: `NoShowByUserId` ber-foreign key ke `AspNetUsers`, dan aktor sistem default `Guid.Empty` menunjuk pengguna yang tidak ada. Transaksinya ter-rollback dengan benar dan penjadwalnya mencoba lagi — **nol yang tampak rusak dari luar**, sementara penutupan otomatis tidak akan pernah terjadi satu malam pun kecuali sebagai baris log yang tidak dibaca siapa pun. Perbaikannya bukan GUID karangan melainkan nilai yang jujur: kedua kolom itu **nullable**, dan `null` memang artinya. Aktor yang disetel tetapi tidak ada pun tidak menghentikan penutupan; ia dicatat dan penutupannya jalan terus, supaya satu baris konfigurasi keliru tidak mematikan seluruh fitur. **Satu peringatan sejenis dilaporkan tanpa diperbaiki:** `CancelledByUserId` juga ber-FK dan nullable, dan lolos hari ini hanya karena satu-satunya penulisnya selalu berjalan di bawah pengguna yang sedang login — ia akan muncul pada penulis berikutnya yang berjalan tanpa pengguna. **Dua hal diserahkan ke luar, ditulis supaya tidak hilang:** `PatientEncounterController.cs:671` menetapkan status kunjungan hanya dari **screening** dan tidak pernah melihat `IsDoctorRequired`, sehingga setiap kunjungan laboratorium berstatus **"Menunggu Dokter"** pada unit yang nol punya dokter — **tidak diperbaiki**, karena cabang itu berlaku bagi seluruh unit ber-`IsScreeningRequired = false` dan itu kelas pengetatan diam-diam yang mahal harganya pada `BE-LAB-21`; dan `IsAvailableForKiosk` tetap perlu dijawab `master-data`, kini **bukan sebagai penahan** melainkan sebagai syarat agar Laboratorium tampil pada daftar pilihan layar kiosk. **Pelajaran yang menguat untuk keempat kalinya dalam dua hari:** catatan penahan pada modul ini tidak pernah diverifikasi ulang terhadap source sebelum dipakai menghentikan pekerjaan — sesudah `LAB-COORD-010` dan `DATA-MST-MEASUREMENT` yang disangka sedang ditunggu padahal belum pernah diajukan, kini dua penahan yang menghentikan satu task selama dua hari ternyata **tidak ada** | `DRAFT` |
| 48 | 2026-09-16 | **`r15` disetujui dan `BE-LAB-35` selesai pada hari yang sama ia diusulkan. `FE-LAB-17` kini nol penahan, dan dengan itu seluruh backend modul Laboratorium tuntas kecuali `BE-EXT-05` yang milik modul lain.** Ruas `orderedProcedures` berdiri pada `LabOrderDetailResponse` dan **terbukti dari database**: 12 pemeriksaan, 12 `PASS`. **Empat di antaranya sengaja menguji ketiadaan, bukan keberadaan** — baris ber-`IsDelete` tidak ikut terbaca; pesanan lama mengembalikan array **kosong** dan bukan `null`; daftar terpesan tidak ikut menimpa ruas wakil; dan DTO-nya **nol memuat penunjuk**, diperiksa lewat refleksi atas propertinya. Yang ketiga pantas dicatat alasannya: proyeksi yang keliru mengikat dapat menimpa `ProcedureName` wakil dengan nama snapshot dan tetap terlihat benar pada pandangan pertama. **Satu pemeriksaan dirancang agar gagal bila implementasinya salah:** nama snapshot baris uji sengaja dibuat berbeda dari nama katalognya, sehingga proyeksi yang menoleh ke `MstProcedure` akan tertangkap. **Tiga keputusan implementasi dicatat:** dibaca dari kolom snapshot bukan katalog hari ini, supaya nama yang kelak diganti tidak mengubah dokumen yang sudah dicetak; nol penunjuk dikirim mengikuti alasan `r14` bagian 9.3; dan proyeksinya memakai sub-query, **bukan** navigation property baru — menambah navigation berarti menyentuh entity dan configuration untuk kebutuhan yang murni pembacaan. **Satu temuan diserahkan ke `FE-LAB-17` sebagai peringatan, bukan disimpan:** `LabOrderedProcedure` berisi **0 baris** pada database, sehingga seluruh 5 pesanan nyata hari ini menempuh jalur array kosong — layar cetak wajib menangani jalur itu dengan benar dan tidak memperlakukannya sebagai data rusak. Nol migration dibuat dan nol dijalankan; dua pesanan uji dihapus permanen dan hitungannya diulang dari koneksi baru — `LabOrder` 5→5, `LabOrderedProcedure` 0→0 | `DRAFT` |
| 47 | 2026-09-16 | **Gelombang `MVP-5e` ditambahkan berisi satu task tertahan, `BE-LAB-35`, dan penyebabnya adalah pola yang kini muncul untuk ketiga kalinya pada modul ini.** Pemeriksaan pra-implementasi `FE-LAB-17` menemukan bahwa **daftar pemeriksaan yang benar-benar dipesan tidak dapat dibaca siapa pun di luar backend**: `LabOrderedProcedure` berdiri sejak `BE-LAB-26`, terisi sejak `BE-LAB-27`, dan menegakkan `VAL-68` serta `VAL-69` dengan benar — tetapi **nol DTO dan nol endpoint mengembalikannya**; pencarian `ProcedureNameSnapshot` pada seluruh area `LaboratoryManagement` menghasilkan nol kemunculan. Sementara itu `LabOrder.ProcedureId` hanyalah **penunjuk wakil**, dan komentar kodenya sendiri menyatakan demikian. **Kenapa celah itu tidak memutus apa pun selama dua hari:** ketiga menu pemeriksaan adalah layar antrean yang memang tidak menampilkan isi pesanan, dan kedua aturan validasi membacanya **di dalam** backend. Yang pertama membutuhkannya adalah konsumen yang **mencetak**. **Usul `LAB-API-v1` `r15` ditulis** — satu ruas `orderedProcedures` pada `LabOrderDetailResponse`, keempat ruasnya dibaca dari kolom **snapshot** supaya nama katalog yang kelak diganti tidak mengubah dokumen yang sudah dicetak, **nol penunjuk dikirim** mengikuti alasan `r14` bagian 9.3, dan pesanan lama mengembalikan **array kosong** karena jalur `POST /lab-orders` memang tidak menghasilkan baris terpesan. **Statusnya `usulan`, belum disetujui**, dan `BE-LAB-35` sengaja ditandai ⛔ karena itu — bukan karena hambatan teknis; bahan teknisnya justru lengkap. **Keputusan pemilik modul dicatat:** `FE-LAB-17` **ditunda** sampai amandemen ini jalan, bukan diturunkan menjadi versi sebagian, karena versi sebagian berarti dokumen resmi yang menyebut satu pemeriksaan padahal pesanannya memuat beberapa — kelas bahaya yang sama dengan alasan task itu ditolak pertama kali. **Pelajarannya dicatat pada kontrak bagian 10.9:** tabel yang ditulis tanpa pembacanya tidak menghasilkan galat apa pun sampai seseorang membutuhkannya, dan task yang menghasilkan dokumen resmi wajib menelusuri setiap ruas dokumennya sampai ke sumbernya **sebelum** dimulai — karena dokumen yang salah tidak menimbulkan galat, ia hanya dipercaya orang | `DRAFT` |
| 46 | 2026-09-16 | **`BE-LAB-34` menutup celah yang ditinggalkan `r13`, dan entri ini ditulis sebagai koreksi karena memang itu adanya.** `BE-LAB-33` benar terhadap `r13`; **`r13`-nya yang menyebut DTO keliru.** Usul itu disusun dengan membaca **apa yang dibutuhkan layar**, tetapi tanpa memeriksa **endpoint mana yang layar itu benar-benar panggil** — dua pertanyaan berbeda, dan hanya yang kedua dapat dijawab dari source. Ketiga menu pemeriksaan membaca grup **`Lab Monitoring`**; `GET /lab-orders/by-discipline/{discipline}` yang menerima kelima ruas `r13` ternyata **nol dipakai frontend**. Celahnya ketahuan saat `FE-LAB-15` hendak dimulai — bukan oleh build, bukan oleh uji, bukan oleh tinjauan kontrak. **`LAB-API-v1` `r14` disetujui pemilik modul** menambahkan tiga ruas tampil pada `LabMonitoringItemResponse`, dan `BE-LAB-34` melaksanakannya: aditif, nol migration, nol permission baru. **Nol penunjuk dikirim, dan itu disengaja** — daftar pantau adalah layar baca; penunjuk hanya dibutuhkan aksi, dan aksi berjalan lewat detail pesanan yang sudah membawanya sejak `r13`. **15 pemeriksaan, 15 `PASS`**, sebelas di antaranya pemeriksaan `BE-LAB-33` yang dijalankan ulang untuk memastikan jalur `r13` tidak tersentuh. **Pelajarannya dicatat pada kontrak bagian 9.6 supaya tidak terulang:** amandemen yang menambah ruas respons wajib menyebut **endpoint dan DTO yang diverifikasi dari source konsumennya**, bukan DTO yang paling masuk akal namanya. **Yang tidak terbuang dari `BE-LAB-33`:** detail pesanan dan setiap jawaban aksi — termasuk `POST /confirm` — membawa kelima ruasnya, dan pop-up `FE-LAB-15` memakainya untuk menampilkan hasil seketika tanpa memuat ulang daftar. **`FE-LAB-15` kini nol penahan** | `DRAFT` |
| 45 | 2026-09-16 | **Bukti pelaksanaan `BE-LAB-33`. Gelombang `MVP-5d` selesai, dan `FE-LAB-15` terbuka sepenuhnya.** Kelima ruas `r13` terbaca dari database pada jalur daftar maupun detail; pesanan yang belum dikonfirmasi terbukti mengembalikan kelimanya `null` tanpa galat; dan nama konfirmator terbukti memakai **jalur yang sama** dengan `RequestedByName`, sehingga satu orang tidak terbaca dengan dua nama berbeda antar layar. Sepuluh pemeriksaan dijalankan sungguhan terhadap `QuilvianNewDevYoga`, seluruhnya `PASS`. **Aktornya sengaja pengguna nyata, bukan GUID karangan** — nama diterjemahkan dari tabel `Users`, dan aktor karangan hanya akan menghasilkan `null` yang tidak membuktikan apa pun. **Tiga jalur pembangun respons disentuh dengan isi yang sengaja berbeda,** dan alasannya ditulis pada source supaya tidak terbaca sebagai kelalaian: `MapDetailResponse` membiarkan kedua namanya kosong karena ia hanya dipakai tepat sesudah pesanan dibuat, dan pesanan yang baru lahir belum mungkin dikonfirmasi. **Satu method berhenti menjadi `static`:** `ProyeksikanDaftarAsync` kini membutuhkan `DbContext` untuk menerjemahkan kedua nama **di dalam proyeksi yang sama** — menerjemahkannya per baris akan mengubah daftar 25 pesanan menjadi 51 perjalanan ke database. **Satu warning muncul dan diperbaiki, bukan dibiarkan:** komentar merujuk `RequestedByName` sebagai `cref` dari kelas dasar, padahal ruas itu tinggal di kelas turunannya; build sempat 208 lalu kembali ke baseline 207. **Satu pemeriksaan sengaja menguji ketiadaan** — baris lain pada daftar yang sama dipastikan tidak ikut terisi nama konfirmator, karena sub-query yang keliru mengikat dapat mengisi setiap baris dengan nama yang sama dan tetap terlihat benar pada baris pertama. **Satu kejadian proses dicatat jujur:** berkas roadmap ini kembali rusak encodingnya oleh perintah penyuntingan berpola — kali ini satu lapis dan struktur barisnya utuh — lalu dipulihkan penuh dan diverifikasi baris demi baris terhadap `HEAD` sebelum pekerjaan dilanjutkan; nol pekerjaan sesi sebelumnya hilang | `DRAFT` |
| 44 | 2026-09-16 | **Gelombang `MVP-5d` ditambahkan — satu task, menurunkan `LAB-API-v1` `r13` yang disetujui pemilik modul hari ini.** `BE-LAB-33` menambahkan lima ruas respons konfirmasi: `confirmedAt`, `confirmedByName`, dan `examinerDoctorName` pada `LabOrderListResponse`; `confirmedByUserId` dan `examinerDoctorId` pada `LabOrderDetailResponse`. **Seluruhnya aditif** — nol endpoint baru, nol permission baru, nol migration, dan nol endpoint yang sudah ada berubah perilakunya. **Kenapa gelombang ini tidak diramalkan sebelumnya, dan itu pantas dicatat jujur:** `BE-LAB-30` mendirikan ketiga kolomnya dan `BE-LAB-31` mengisinya — keduanya selesai dan terbukti — tetapi baru ketika `BE-LAB-31` rampung terlihat bahwa `r12` §7.1 mendefinisikan **badan permintaan saja**, sehingga nilai yang sudah tersimpan **tidak punya jalan keluar**. Dua layar tertahan karenanya, dan `AC-94` serta `AC-95` berhenti pada "terpenuhi sebagian". Celah ini **tidak** ditemukan oleh build, uji, maupun tinjauan kontrak; ia ditemukan dengan membaca apa yang dibutuhkan layar konsumennya. **Keputusan penempatan ruasnya ditulis supaya tidak diperdebatkan ulang:** nama siap tampil ada di **daftar** karena layar tidak boleh menampilkan penunjuk (`no-uuid-display`) dan daftar yang hanya membawa penunjuk memaksa layar memanggil endpoint kedua per baris; penunjuknya ada di **detail** karena aksi lanjutan membutuhkan nilai yang dapat dikirim balik. Pembagian yang sama sudah berlaku untuk `RequestedByUserId` dan `RequestedByName` sejak `r3` — nol pola baru diperkenalkan. **Yang dibuka task ini:** `FE-LAB-15` ⛔ sepenuhnya, dan bagian tanda tangan `FE-LAB-17` ⛔ — task terakhir itu **tetap tertahan** oleh penahan lain yang tidak tersentuh `r13` | `DRAFT` |
| 43 | 2026-09-16 | **Bukti pelaksanaan `BE-LAB-32`, ditulis `build-module-backend`. Seluruh backend gelombang `MVP-5c` selesai.** `BE-LAB-32` berpindah menjadi **✅ `SELESAI`**: `VAL-74` menolak `422` dan `VAL-75` menolak `409`, pesannya dibandingkan **kata demi kata** terhadap matriks. **Dua puluh tiga pemeriksaan dijalankan sungguhan terhadap `QuilvianNewDevYoga`, seluruhnya `PASS`.** **Butir DoD "wajib dikerjakan lebih dulu" benar-benar dikerjakan lebih dulu**, sebelum satu baris pun diubah, dan angkanya mengubah penilaian risikonya: **3 pesanan** kehilangan jalur pembatalan — `Accepted` 2, `InProcess` 1, `OnHold` 0 — tetapi **nol pembatalan pesanan pernah terjadi** pada seluruh jejak audit, **nol layar frontend memanggil endpointnya** (12 berkas modul Laboratorium diperiksa read-only), dan hanya **satu pemanggil backend**. Pengetatan ini karena itu mengenai jalur yang **belum pernah dipakai satu kali pun**; risiko `Tinggi` yang ditulis roadmap adalah kehati-hatian yang benar, dan pengukurannya menunjukkan ledakannya hari ini nol. Angka 3 itu tidak diperkecil: ketiganya tidak punya jalur apa pun sampai aturan koreksi `LAB-P0-003` diputuskan. **Satu penjaga digantikan tiga, dan itu diminta `T-97a`:** dua penjaga lama yang menjawab `400` digantikan satu penjaga `VAL-75` yang menutup tujuh status dengan `409`. **Akibatnya dilaporkan apa adanya, bukan didiamkan:** pesanan yang sudah dibatalkan kini dijawab "Pesanan yang sudah diproses tidak dapat dibatalkan." — kalimat yang kurang tepat untuk keadaan itu, tetapi diambil kata demi kata dari matriks yang disetujui; memperbaikinya adalah perubahan `LAB-VAL-v1` tersendiri. **Nol kolom baru, seperti dijanjikan** — alasannya tetap `ReasonNote` pada `LabTransitionHistory`, dan terbukti **dirapikan sebelum disimpan**. **Empat bentuk alasan kosong diuji, bukan satu**, ditambah badan permintaan yang tidak dikirim sama sekali — bentuk yang akan dipakai pemanggil lama. **Setiap penolakan diikuti pemeriksaan bahwa pesanannya tidak ikut berubah**, dan kelima status tetap persis seperti semula. Tiga belas pesanan uji dibuat lalu dihapus; kebersihannya diperiksa **terpisah dari harness**. **Satu jalur kode dicatat sebagai praktis tidak lagi tercapai dan sengaja tidak dibongkar:** penyerahan fakta pembatalan ke Billing, yang tetap dipakai pembatalan tingkat wadah dan akan dibutuhkan ketika `LAB-P0-003` dijawab | `DRAFT` |
| 42 | 2026-09-16 | **Bukti pelaksanaan `BE-LAB-31`, ditulis `build-module-backend`.** `BE-LAB-31` berpindah menjadi **✅ `SELESAI`**. Endpoint `POST /lab-orders/{id}/confirm` berdiri persis seperti `LAB-API-v1` `r12` §7.1, memakai ulang hak akses `LabOrder : Update` tanpa resource permission baru. **Dua puluh pemeriksaan dijalankan sungguhan terhadap `QuilvianNewDevYoga` lewat service yang sebenarnya, seluruhnya `PASS`:** `VAL-70` dan `VAL-71` menolak `409`, `VAL-72` dan `VAL-73` menolak `422` — pesan dan kodenya dibandingkan **kata demi kata** terhadap matriks — konfirmator dan waktu terbukti diturunkan server, dan bentuk DTO permintaan terbukti hanya memuat satu ruas sehingga keduanya **tidak dapat dikirim pemanggil**. Cabang "dokter tidak aktif" pada `VAL-73` benar-benar teruji memakai dokter ber-`IsActive = false` yang ada di database, bukan dilewati. Tujuh pesanan uji dibuat lalu dihapus seluruhnya; keadaan akhir database diperiksa **terpisah dari harness** dan terbukti kembali persis: 5 pesanan, sebaran status identik, nol baris uji tersisa. **Satu celah gelombang ditutup, dan ia tidak dimiliki task mana pun.** `LAB-STATE-v1` `r3` bagian 1a menuliskan `Confirmed` → `Accepted` sebagai turunan otomatis, tetapi `BE-LAB-30`, `BE-LAB-31`, dan `BE-LAB-32` tidak satu pun menyebutnya pada cakupannya — ia jatuh di antara ketiganya. Tanpa turunan itu **mengonfirmasi pesanan justru membuatnya tidak dapat dikerjakan**, karena `StartProcessAsync` hanya menerima `Accepted`. Jebakannya **dibuktikan**: pesanan `Confirmed` ditolak `StartProcessAsync` dengan pesannya sendiri. Satu kondisi pada `LabSpecimenService` ditambah `Confirmed`, dan kedua turunan — dari `Requested` maupun dari `Confirmed` — dibuktikan lewat rantai wadah yang sesungguhnya tanpa menulis satu pun fakta tagihan. **Seluruh sepuluh tempat yang mengenumerasi status pesanan ditinjau satu per satu dan hasilnya ditulis apa adanya** pada laporan bagian 3.5; hanya satu yang perlu diubah. **Satu penahan baru dilaporkan, dan ia menahan pekerjaan orang lain:** `LAB-API-v1` `r12` §7.1 hanya mendefinisikan badan permintaan dan **tidak menambah satu pun ruas respons**, sehingga `confirmedByName`, `confirmedAt`, dan `examinerDoctorName` tidak dikembalikan endpoint mana pun — padahal `FE-LAB-15` diwajibkan menampilkan tepat ketiga nilai itu. `AC-94` dan `AC-95` karena itu **terpenuhi sebagian**, dan usul `r13` berisi lima ruas ditulis lengkap pada laporan bagian 7.2 supaya tinggal disetujui atau ditolak. **Satu kegagalan uji yang justru membuktikan aturan bisnis bekerja dicatat:** rantai wadah gagal `VAL-09` — petugas yang mengambil sampel tidak boleh menyatakan kelayakannya — dan yang salah adalah harnessnya, yang memakai satu aktor untuk seluruh langkah | `DRAFT` |
| 41 | 2026-09-16 | **Bukti pelaksanaan `BE-LAB-30`, ditulis `build-module-backend`.** `BE-LAB-30` berpindah menjadi **✅ `SELESAI`**. Tiga kolom `ConfirmedByUserId`, `ConfirmedAt`, dan `ExaminerDoctorId` berdiri pada `public."LabOrder"` dan **diterapkan ke `QuilvianNewDevYoga`**: ketiganya `is_nullable = YES` dengan `column_default = NULL`, ditambah index `IX_LabOrder_ExaminerDoctorId` dan foreign key `ON DELETE RESTRICT` ke `MstDoctor`. Jalur `Down` lalu `Up` dibuktikan, dan **5 pesanan lama utuh di keempat titik pemeriksaan** dengan sebaran status yang identik — `Requested` 2, `Accepted` 2, `InProcess` 1 — serta ketiga kolom barunya `null` pada seluruh 5 baris. Tepat satu migration `Pending` sebelum penerapan, sehingga nol migration modul lain ikut terbawa; pelajaran `BE-LAB-26` dipakai sebagai pemeriksaan **sebelum** eksekusi, bukan sesudahnya. **Satu keputusan teknis yang pantas dibaca ulang kelak:** nilai enumnya `Confirmed = 9`, bukan `3`. Kontrak menempatkan `Confirmed` *antara* `Requested` dan `Accepted` pada **alur kerja**, dan menafsirkannya sebagai urutan angka akan menggeser seluruh nilai sesudahnya — tiga dari lima pesanan yang sudah tersimpan akan berubah artinya tanpa satu baris pun berubah isinya. **Satu baris di luar daftar cakupan, dilaporkan apa adanya:** label `Dikonfirmasi` ditambahkan pada `LabFilterMetadataFactory`, karena factory itu menelusuri seluruh nilai enum — tanpa labelnya, daftar pilihan penyaring akan memunculkan satu pilihan berbahasa Inggris di tengah delapan pilihan berbahasa Indonesia. Akibatnya `GET /lab-orders/filters/metadata` kini mengembalikan 9 pilihan status, bukan 8; bentuk pesannya tidak berubah. **Satu temuan diserahkan ke `BE-LAB-31`:** `GetSummaryAsync` mencacah ke delapan ember status yang tetap sementara `TotalPesanan` mencacah seluruhnya, sehingga begitu konfirmasi dapat dijalankan, jumlah ember tidak akan lagi sama dengan totalnya. **Angka dampak `BE-LAB-32` sekalian dihitung dan dicatat pada barisnya:** `Accepted` 2, `InProcess` 1, `OnHold` 0 — 3 pesanan akan kehilangan kemampuan dibatalkan begitu `VAL-75` ditegakkan. **Satu kejadian proses dicatat jujur:** berkas roadmap ini sempat rusak oleh perintah penyuntingan baris yang salah pola dan menimpa seluruh 1786 barisnya; isinya dipulihkan penuh dan diverifikasi baris demi baris terhadap `HEAD` sebelum pekerjaan dilanjutkan, dan nol pekerjaan sesi sebelumnya hilang | `DRAFT` |
| 40 | 2026-09-15 | **Gelombang `MVP-5c` ditambahkan** — tiga task backend dan tiga task frontend menurunkan `LAB-DEC-061` dan `LAB-DEC-063` dari rekonsiliasi bukti putaran 2 atas artifact "Module Artifact - Laboratorium". Kontrak `LAB-STATE-v1` `r3`, `LAB-VAL-v1` `r6`, dan `LAB-API-v1` `r12` disetujui pemilik modul 2026-09-15, sehingga backend dan frontend boleh berjalan paralel. **`BE-LAB-30`** mendirikan status `Confirmed` beserta tiga kolom nullable — konfirmator, waktu konfirmasi, dokter pemeriksa; **`BE-LAB-31`** membangun `POST /lab-orders/{id}/confirm` dengan `VAL-70`..`VAL-73`; **`BE-LAB-32`** mewajibkan alasan pembatalan dan mempersempit statusnya lewat `VAL-74` dan `VAL-75`. **`EPIC-LAB-12` didefinisikan** pada `04-prd-to-mvp.md` bagian 17 — ia sempat dirujuk sebelum ada, dan itu ditutup pada revisi ini juga. **Yang menutup `LAB-P0-002` sebagian:** posisi `Confirmed` akhirnya ditetapkan — antara `Requested` dan `Accepted` — sesudah terbuka sejak 2026-09-01. **Satu temuan saat menulis kontrak mengurangi pekerjaan, dan ia mengoreksi catatan sesi ini sendiri:** `LAB-DEC-063` semula menuntut kolom alasan pembatalan pada `LabOrder`, padahal `LabOrderService.CancelAsync` **sudah menyimpan alasannya** sebagai `ReasonNote` pada `LabTransitionHistory` — jejak audit, tempat yang memang seharusnya — dan artifact pun tidak menampilkan alasan pembatalan pada satu pun dari 14 kolomnya. Migration turun dari empat kolom menjadi **tiga**. **Satu selisih kontrak lama ikut dikoreksi:** `r11` menulis badan permintaan `PUT /lab-orders/{id}/cancel` sebagai `—`, padahal source menerima `CancelLabSpecimenRequest?` opsional sejak jalur itu dibangun; kontraknya yang tertinggal, bukan sourcenya. **Satu-satunya pengetatan gelombang ini adalah `VAL-75`**, dan `BE-LAB-32` ditulis berisiko tinggi karenanya: pembatalan dari `Accepted`, `InProcess`, dan `OnHold` berhenti sah, sehingga hitungan pesanan pada ketiga status itu **wajib dilaporkan sebelum aturannya ditegakkan**. Dua butir DoD sengaja berbentuk ketiadaan perubahan — `T-97c` membuktikan jalur `Requested` → `Accepted` tanpa konfirmasi masih berjalan, dan `T-97b` membuktikan pembatalan yang sah tidak ikut tertutup. **Dua hal sengaja tidak masuk gelombang ini:** penguncian tombol Proses oleh status pembayaran, tertahan `LAB-COORD-010` karena jalur baca milik Billing belum ada; dan konfirmasi menjadi **wajib** sebelum `Accepted`, tertahan `LAB-OPEN-027` karena menuntut perlakuan atas pesanan yang sedang berjalan | `DRAFT` |
| 39 | 2026-09-15 | **`BE-EXT-05` dihentikan sebelum satu baris pun ditulis, dan penahannya ditutup sebagian lewat task susulan `BE-EXT-04b`.** Pemeriksaan pra-implementasi menemukan bahwa **kedua kolom yang didirikan `BE-EXT-04` tidak dapat diisi oleh siapa pun**: `CreateKioskScanSessionRequest` — satu-satunya jalur tulis sesi kiosk — nol memuat `TargetService` maupun `HasPhysicianRequest`, dan datanya membenarkan itu: **16 dari 16 sesi bernilai `null`**, termasuk yang dibuat sesudah kolomnya berdiri. Akibatnya berantai: pemicu `BE-EXT-05` "pasien selesai di kiosk bertujuan Laboratorium" tidak akan pernah menyala, dan `FE-LAB-14` akan selalu menerima daftar kosong. **Yang paling berbahaya bila diteruskan tanpa pemeriksaan ini:** penyaring penutupan otomatis yang aman (`TargetService = Laboratory`) cocok **nol baris**, sedangkan penyaring yang lebih longgar akan menyapu **15 kunjungan kiosk nyata** yang 91 di antaranya berstatus `WaitingForNurse` — pasien poliklinik yang sedang menunggu dipanggil. Itu persis kegagalan yang risiko task ini sendiri tuliskan, dan ia akan terjadi pada hari pertama, bukan sebagai kemungkinan. **`BE-EXT-04b` menutup penahan itu:** dua ruas opsional pada jalur tulis, satu pemeriksaan nilai enum, dua penyalinan ke entity. Controller yang sebenarnya dipanggil — `TargetService=Laboratory` tersimpan dan terbaca kembali, penyaring `GET /options` menemukan **1** sesi dari sebelumnya selalu **0**, nilai di luar daftar ditolak `400`, dan **muatan lama terbukti tetap diterima dengan kedua ruas tetap `null`**. Nol migration, nol baris uji tertinggal — dengan catatan cara pembersihannya berbeda: controller membuka transaksinya sendiri sehingga `ROLLBACK` dari luar mustahil, dan dua baris uji dihapus permanen lalu kebersihannya dibuktikan dengan hitungan ulang. **Satu hal yang ternyata sudah benar tanpa kode apa pun:** butir DoD "biaya pendaftaran gugur" terpenuhi dengan sendirinya — Registrasi **nol** menerbitkan fakta kelayakan tagih (penerbitnya hanya Klinis, Laboratorium, Farmasi, Radiologi), dan `DefaultRegistrationFee` hanya hidup sebagai data induk. Tidak ada tagihan yang perlu digugurkan karena tidak pernah ada yang terbit. **Dua penahan `BE-EXT-05` yang tersisa dicatat bernomor:** `LAB-OPEN-025` — apakah prinsipal kiosk yang berjalan di bawah `KioskReadPolicy` boleh membentuk kunjungan, sedangkan `EncounterIntakeService.RegisterAsync` menuntut `PatientEncounter:Create`; dan `LAB-OPEN-026` — unit `SU-LAB-001 Laboratorium Klinik` ber-`IsAvailableForKiosk = false`. **Satu ketentuan yang selama ini tidak bernilai kini ditetapkan:** `LAB-DEC-059` — hari layanan berakhir **21:00 WIB**, sebagai konfigurasi. `LAB-DEC-058` menetapkan *kapan* tetapi tidak pernah menetapkan *pukul berapa*. Angkanya ditetapkan pemilik modul Laboratorium dan **belum dikonfirmasi** terhadap jam operasional resmi maupun terhadap pemilik `registration-management`; itu ditulis terang supaya tidak terbaca sebagai SOP | `DRAFT` |
| 38 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-28` berpindah menjadi **✅ `SELESAI`**, dan `AC-91` ditutup. Wadah kini hanya memuat pemeriksaan yang memang dipesan: `VAL-68` menolak `422` dan `VAL-69` menolak `409`, keduanya **dijalankan terhadap `QuilvianNewDevYoga`** dengan pesan yang dibandingkan **kata demi kata** terhadap matriks, bukan dinilai mirip. Permintaan yang memperoleh wadahnya ditandai `Fulfilled` beserta **tautan ke baris pemeriksaan yang mengerjakannya**; yang belum berwadah terbaca `Ordered` — menunggu wadah, bukan hilang. Satu berkas source, nol migration, nol endpoint baru, nol permission baru, nol baris uji tertinggal. **Butir DoD yang paling mudah dilewatkan dibuktikan beserta baris kontrolnya:** pesanan lama tanpa baris terpesan menerima wadah persis seperti sebelumnya, dan permintaan yang **sama persis** ditolak pada pesanan yang punya baris terpesan. Tanpa baris kontrol itu, pembuktian ketiadaan perubahan bisa lulus semata-mata karena penjagaannya tidak pernah berjalan. **Satu jebakan ditemukan saat membaca kode, sebelum penjagaannya ditulis:** `CancelSpecimenInMemory` membatalkan wadah **tanpa** membatalkan pemeriksaan di dalamnya, sehingga menegakkan `VAL-69` dari penanda `Fulfilled` akan mengunci permintaan yang wadahnya dibatalkan — permintaan dokter yang masih sah, terkunci selamanya oleh penjagaan yang dipasang untuk melindunginya. Penjagaannya dibangun membaca **keadaan yang sebenarnya** — adakah baris pemeriksaan yang masih hidup pada wadah yang masih hidup — sehingga pulih sendiri. **Satu tambahan cakupan disengaja dan dilaporkan apa adanya:** pelepasan penanda saat wadah dibatalkan tidak tertulis pada cakupan task, tetapi tanpanya penjagaan dan penanda akan menyatakan dua hal berbeda tentang permintaan yang sama. **Satu batas sengaja tidak dilewati:** pembatalan **pesanan** tidak menyentuh baris terpesan, karena menutupnya menuntut keputusan yang belum pernah diambil — apakah permintaan pada pesanan yang dibatalkan menjadi `Cancelled`. **Satu penafsiran dicatat untuk pemilik modul:** permintaan yang sudah dibatalkan diperlakukan sebagai tidak ada pada daftar terpesan, sehingga memasukkannya ke wadah ditolak `VAL-68`; matriks tidak menyebutkannya, dan penafsiran sebaliknya berarti permintaan yang sudah dicabut hidup kembali lewat pintu wadah | `DRAFT` |
| 37 | 2026-09-15 | **Keputusan pemilik modul atas satu selisih kontrak, bukan pembaruan bukti pelaksanaan.** Ruas `clinicalNote` pada `POST /lab-orders/by-examinations` **dicabut** lewat `LAB-API-v1` `r11`, menutup satu-satunya butir terbuka yang ditinggalkan `BE-LAB-27`. Dua jalan keluar diajukan — dicabut, atau diberi task tersendiri berisi satu kolom beserta migration — dan pemilik modul memilih mencabut. **Dasar yang menentukan pilihan itu ditemukan saat memeriksa, bukan saat mengusulkan:** `FE-LAB-14`, satu-satunya layar yang memanggil endpoint ini, **tidak menyebut catatan klinis sama sekali** dan tidak memuat kotak isian untuknya. Ruas itu masuk saat `r10` dirancang, tanpa peminta. **Pencabutan ini menghapus janji, bukan perilaku:** penelusuran `ClinicalNote` di seluruh modul Laboratorium menemukan **nol kemunculan**, sehingga nol baris kode berubah, nol migration, dan nol permintaan yang sebelumnya berhasil menjadi gagal. Pola ini sama persis dengan `r9` yang mencabut `Quantity` sebelum sempat dibangun — kontrak yang menjanjikan sesuatu yang tidak punya tempat disimpan lebih murah dicabut daripada dipenuhi. **Satu kelalaian pembukuan ikut ditutup:** `LAB-CONFLICT-007` masih duduk di `active_blockers` pada manifest padahal `BE-LAB-29` menutupnya pada 2026-09-15; baris itu dipindahkan ke `closed_blockers` beserta buktinya, dan manifest naik ke revision `30` | `DRAFT` |
| 36 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-27` berpindah menjadi **✅ `SELESAI`** — inti permintaan pemilik modul kini berdiri. `POST /lab-orders/by-examinations` menerima daftar pemeriksaan lalu memecahnya menjadi satu pesanan per disiplin. **Pemecahannya dijalankan sungguhan terhadap `QuilvianNewDevYoga`**, memanggil `LabOrderService` yang sebenarnya, bukan tiruan logikanya: empat pemeriksaan lintas tiga disiplin menghasilkan **tiga** pesanan; Hemoglobin dan Kalium yang sedisiplin **berkumpul menjadi satu**, membuktikan pemecahan terjadi per disiplin dan bukan per pemeriksaan; dan penanda cito melekat **hanya pada Pewarnaan BTA**, tidak menular ke isi pesanan lain (`LAB-DEC-026`). `VAL-64` sampai `VAL-67` keempatnya menolak `422` dengan pesan yang dibandingkan kata demi kata terhadap matriks. **`T-88a` terbukti:** endpoint lama tetap mengembalikan **tepat satu** `LabOrderDetailResponse` — bukan List — dan **nol baris** `LabOrderedProcedure` ikut terbentuk. Nol migration, nol permission baru, nol baris uji tertinggal. **Satu ruas kontrak sengaja tidak dibangun dan dilaporkan apa adanya:** `clinicalNote` pada `r10` tidak dapat disimpan karena `LabOrder` **tidak memiliki kolom catatan**, sedangkan cakupan task ini nol migration. Menerima ruas itu lalu membuangnya diam-diam ditolak — pemanggil akan mengira catatannya tersimpan dan baru tahu tidak ketika seseorang mencarinya. **Ini selisih pada kontrak yang ditulis sesi ini sendiri saat merancang `r10`**, bukan temuan pada pekerjaan orang lain, dan perlu keputusan pemilik modul: dicabut, atau diberi task tersendiri. **Satu hal yang ikut terlihat:** pesanan dari endpoint lama kini berdisiplin walaupun permintaannya tidak menyebutnya — `BE-LAB-29` sedang bekerja, dan kedua task saling menguatkan tanpa saling menyentuh | `DRAFT` |
| 35 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`. Gelombang 1 `MVP-5b` selesai.** `BE-EXT-04` berpindah menjadi **✅ `SELESAI`**: dua kolom nullable `TargetService` dan `HasPhysicianRequest` berdiri pada `TrxKioskScanSession` milik `registration-management`, diterapkan ke `QuilvianNewDevYoga` atas wewenang `LAB-REQ-006`. **`T-93a` terbukti:** ke-16 sesi kiosk yang sudah tersimpan tetap terbaca, **15 masih cocok ke pasien**, dan nol kolom baru terisi. Keduanya **tanpa nilai bawaan** — berbeda dari `ScanSource` dan `ScanStatus` pada tabel yang sama yang memang punya, karena sesi yang sudah terjadi memang tidak menyatakannya dan `column_default = NULL` adalah cara menuliskan kenyataan itu. Jalur `Down` lalu `Up` dibuktikan. **Separuh pekerjaan kartu task ternyata tidak perlu dikerjakan:** jalur baca sesi yang belum diproses **sudah ada** sebagai `GET /options?onlyUsableForRegistration=true`, lengkap dengan kolom `IsUsedForRegistration` pada modelnya. Yang ditambahkan hanya satu penyaring `targetService`; endpoint kedua sengaja tidak dibuat karena akan melahirkan **dua definisi "belum diproses"** yang dapat menyimpang diam-diam. **Satu kesalahan nyaris lolos dan pantas dicatat:** menyisipkan parameter di tengah tanda tangan memutus pemanggil yang memakai **argumen posisional**, dan yang menangkapnya hanya kebetulan ketidakcocokan tipe — seandainya tipenya sama, pemanggilan itu tetap terkompilasi sambil diam-diam mengirim nilai ke parameter yang salah. Diperbaiki menjadi argumen bernama. **Penamaan diputuskan tanpa spesifikasi pemilik modul** dan dicatat agar dapat diubah selagi murah: hari ini nol baris mengisinya. **Dua temuan gate ditutup lebih dulu:** `AC-92` dan `AC-93` tidak punya baris uji — **kejadian kedua berturut-turut** setelah `AC-83`, sehingga dicatat sebagai celah proses, bukan kelalaian sekali | `DRAFT` |
| 34 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-26` berpindah menjadi **✅ `SELESAI`**. Tabel `LabOrderedProcedure` berdiri dan **diterapkan ke `QuilvianNewDevYoga`**: 19 kolom, 3 foreign key ber-`delete_rule = RESTRICT`, 5 index. Unique parsial `(LabOrderId, ProcedureId)` **ditolak `23505`** pada index yang benar, dan `Restrict` **ditolak `23503`** pada `FK_LabOrderedProcedure_LabOrder_LabOrderId`. Jalur `Down` lalu `Up` dibuktikan tanpa menyentuh migration modul lain, dan data lama utuh sesudahnya: 5 pesanan, 5 wadah, 7 jenis specimen. Nol baris uji tertinggal. Butir DoD **`LabExamination` tidak berubah satu baris pun** terpenuhi — berkas itu tidak muncul pada `git status`, dan unique index `(SpecimenId, ProcedureId)` yang sudah membatalkan `BE-LAB-23` tidak disentuh. **Satu penahan ditemukan saat eksekusi dan dilaporkan sebelum dilanjutkan:** `migrations list` menunjukkan **tujuh** migration `Pending`, bukan satu — enam di antaranya milik `accounting`, `rawat-inap`, dan `billing`, masuk lewat merge `origin/QuilvianIntegrationBackend` yang terjadi sesudah eksekusi database pagi ini. Karena EF menerapkan migration berurutan menurut timestamp dan milik task ini paling akhir, tidak ada cara menerapkannya tanpa menyapu keenam lainnya. Pekerjaan dihentikan; pemilik modul kemudian menyatakan **izin sudah diperoleh dari ketiga pemilik modul itu**, dan ketujuhnya diterapkan tanpa galat. **Pembukuan yang harus jujur:** izin itu disampaikan lisan dan diteruskan pemilik modul Laboratorium, sama seperti `LAB-REQ-006`. **Pelajaran pengujian dicatat:** pembuktian `Restrict` **gagal dua kali dengan cara yang terlihat seperti lulus** — pertama `25P02` karena transaksi sudah abort oleh uji unique sebelumnya, kedua `23503` tetapi pada `FK_LabSpecimen_LabOrder_LabOrderId` milik wadah, bukan milik tabel ini. Yang menyelamatkannya adalah membaca **nama constraint**, bukan hanya kode galatnya, lalu menambahkan **langkah kontrol** yang membuktikan penghapusan memang berhasil ketika baris ujinya tidak ada | `DRAFT` |
| 33 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-29` berpindah menjadi **✅ `SELESAI`**, menutup `LAB-CONFLICT-007` dengan **satu ekspresi**: `Discipline = request.Discipline` menjadi `request.Discipline ?? procedure.LabDiscipline`. Katalognya sudah dimuat beberapa baris di atas untuk validasi, sehingga perubahan ini **tidak menambah satu query pun**. **Penutupan lubangnya dibuktikan dengan pencarian:** penelusuran `new LabOrder` dan `LabOrders.Add` di seluruh `Areas/`, `Services/`, `Controllers/`, dan `Seeders/` menemukan **tepat satu** jalur tulis — klaim "tidak ada lagi jalan menyimpan pesanan tanpa disiplin" hanya bermakna bila jalurnya memang tunggal, dan itu diperiksa, bukan diandaikan. **Bukti database yang paling berbicara:** kedua pesanan tanpa disiplin ternyata atas pemeriksaan yang **katalognya sudah tahu disiplinnya** — Glukosa Darah Sewaktu Patologi Klinik, Sitologi FNAB Patologi Anatomi. Informasinya selalu ada; yang hilang hanya penyalinannya. Katalog lab **10 dari 10 tergolong**, sehingga setiap pesanan baru akan berdisiplin apa pun jalur pemanggilnya. **Dua temuan gate ditutup lebih dulu, dan keduanya kelalaian pembukuan sesi ini sendiri:** `AC-83` **tidak punya satu pun baris uji** sejak ditulis 2026-09-14 — itulah sebab teknis mengapa pelanggarannya bertahan tanpa disadari, dan `T-83a`..`T-83d` ditambahkan untuk menutupnya; serta kepala dokumen ini yang masih menyebut manifest revision `26`, SHA `466a7127`, `LAB-VAL-v1` `r4`, dan Decisions rev `21` — seluruhnya disegarkan. **Nol permintaan yang sebelumnya berhasil menjadi gagal**: penurunan ini memperluas apa yang berhasil dengan benar, bukan memperketat apa yang ditolak, dan `AC-85` tidak dicabut. **Dua baris data lama sengaja tidak diperbaiki** — perubahan data, wewenangnya terpisah. **Pelajaran proses dicatat:** acceptance criteria tanpa baris uji adalah janji tanpa cara menagihnya | `DRAFT` |
| 32 | 2026-09-15 | **Gelombang `MVP-5b` ditambahkan** — enam task menurunkan `LAB-DEC-051` sampai `LAB-DEC-058` di bawah persetujuan lintas modul `LAB-REQ-006`. Kontrak `LAB-API-v1` `r10`, `LAB-VAL-v1` `r5`, dan `LAB-PERM-v1` rev 5 disetujui pemilik modul 2026-09-15, sehingga backend dan frontend boleh berjalan paralel. Empat task Laboratorium: `BE-LAB-26` tabel `LabOrderedProcedure` yang memisahkan **apa yang dipesan** dari **apa yang dikerjakan dari sebuah wadah**; `BE-LAB-27` endpoint pemesanan yang memecah pesanan per disiplin; `BE-LAB-28` penjagaan agar wadah hanya memuat yang dipesan; dan `BE-LAB-29` yang menutup `LAB-CONFLICT-007` dengan menurunkan disiplin pada endpoint pesanan **yang sudah ada** — lubang yang selama ini hanya ditambal frontend, dan terbukti nyata pada data: 2 dari 5 pesanan tanpa disiplin, hilang dari ketiga menu. Dua task berawalan `BE-EXT` menyentuh milik `registration-management` mengikuti pola `BE-EXT-01`..`BE-EXT-03`: `BE-EXT-04` menambahkan tujuan layanan dan jalur permintaan dokter pada `TrxKioskScanSession` secara **aditif** — 16 sesi nyata sudah tersimpan di tabel itu — dan `BE-EXT-05` membentuk kunjungan dari sesi kiosk beserta penutupan otomatisnya pada akhir hari layanan. **Risiko `BE-EXT-05` ditulis tinggi walaupun kodenya sederhana**, karena kesalahannya tidak muncul sebagai galat melainkan sebagai pasien yang pendaftarannya hilang saat ia sedang menunggu dipanggil. **Tiga butir DoD sengaja berbentuk ketiadaan perubahan** — `LabExamination` tidak disentuh, endpoint pesanan lama tidak berubah, dan pesanan tanpa baris terpesan tidak ikut diketatkan — karena `BE-LAB-21` baru saja menunjukkan berapa mahal harga pengetatan diam-diam pada endpoint yang sedang dipakai. Grafik urutan dependency ditulis; tidak ada siklus. **Satu hal dicatat di luar cakupan:** dua pesanan tanpa disiplin yang sudah ada pada `QuilvianNewDevYoga` tidak diperbaiki `BE-LAB-29`, karena mengisinya adalah perubahan data yang memerlukan wewenang tersendiri | `DRAFT` |
| 31 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-25` berpindah menjadi **✅ `SELESAI`**, dan dengan itu **keenam task backend `MVP-5a` selesai atau ditutup**. `GET /lab-specimen-types/other-usage` berdiri sebagai satu endpoint baca dengan dua DTO dan satu method service; **nol entity, nol migration, nol tabel ringkasan, nol permission baru**. `AC-60` — acceptance criteria terakhir `LAB-DEC-040` yang masih terbuka sejak `BE-LAB-20` menandainya "belum" pada 2026-09-14 — kini **terpenuhi dan terbukti terhadap database**. **`T-60d` dijalankan terhadap `QuilvianNewDevYoga`, bukan ditelusuri pada source**: tiga wadah berketerangan `cairan kista` muncul sebagai satu baris berjumlah tiga dengan waktu pemakaian terakhir yang benar, dan satu wadah berketerangan `Cairan Kista` yang sengaja ikut disisipkan **tetap berdiri sebagai baris tersendiri** — membuktikan ejaan tidak digabung diam-diam, yang justru menjadi alasan layar ini dibuat. Seluruhnya di dalam transaksi yang di-`ROLLBACK`; nol baris uji tertinggal. **Satu pemeriksaan dijalankan yang `dotnet build` tidak akan pernah menangkapnya:** `ToQueryString()` membuktikan pengelompokannya diterjemahkan menjadi **satu pernyataan `GROUP BY` penuh di PostgreSQL** — pencacahan, nilai terbesar dan terkecil, serta pengurutannya seluruhnya di database, sehingga tabel `LabSpecimen` tidak pernah ditarik ke memori. LINQ pengelompokan yang tidak dapat diterjemahkan tetap lolos kompilasi lalu gagal saat dipanggil, dan itu sebabnya pemeriksaan ini tidak dilewati. Waktu efektifnya `COALESCE(PhysicallyReceivedAt, CreateDateTime)`, **sama persis** dengan rekap penerimaan yang ditetapkan `BE-LAB-22`, supaya dua layar tentang wadah yang sama tidak memakai batas hari yang berbeda. Satu ruas aditif `firstUsedAt` ditambahkan di luar kontrak dan dilaporkan apa adanya: keterangan berjumlah 12 yang tersebar tiga bulan berbeda maknanya dari yang terkumpul dalam satu minggu. Status `GET /other-usage` pada `contracts/api-contract.md` dikoreksi dari `Rencana (belum tersedia)` menjadi **Tersedia**; **tidak ada revisi kontrak baru**. **`FE-LAB-10` tidak lagi tertahan** — kedua prasyaratnya, `BE-LAB-20` dan `BE-LAB-25`, kini selesai | `DRAFT` |
| 30 | 2026-09-15 | **Eksekusi database `MVP-5a` putaran kedua, ditulis `build-module-backend`.** Kedua migration yang tertunda diterapkan ke **`QuilvianNewDevYoga`** dalam satu jendela atas wewenang pemilik modul yang menyebut targetnya secara tegas, sesudah `migrations list` memastikan hanya kedua migration itu yang `Pending`. **`BE-LAB-21` naik menjadi ✅ `SELESAI`**: keempat kolom terbaca dari `information_schema` — `VolumeAmount` sebagai `numeric(12,3)` — kedua foreign key ber-`delete_rule = RESTRICT`, ketiga index terbaca dari `pg_indexes`, **`T-M2`** lulus dengan 5 baris lama utuh beserta 4 keterangan lamanya, dan **`T-M4`** ditolak `23503` pada constraint yang benar — menutup butir yang digantung `BE-LAB-20` sejak 2026-09-14. **Jalur `Down` lalu `Up` dibuktikan** dengan verifikasi ulang yang tetap lulus seluruhnya; nol baris uji tertinggal karena percobaan `T-M4` dijalankan di dalam transaksi yang selalu di-`ROLLBACK`. `BE-LAB-22` tetap `SELESAI SEBAGIAN` dengan penahan yang sama, `LAB-CONFLICT-006`. **Satu dugaan blueprint terbantah oleh data sebenarnya, dan dikoreksi terang-terangan:** `DATA-MST-MEASUREMENT` mengandaikan `MstMeasurement` kosong dari satuan laboratorium, padahal **17 baris ber-`IsForLaboratory` yang aktif sudah ada** dan **`mL` serta `gram` termasuk di dalamnya**. Volume bersatuan mililiter dan gram karena itu dapat dipakai sekarang juga; yang tertahan hanya **tiga** satuan — `µL`, `blok`, `slide` — sehingga `AC-64` terpenuhi sebagian, bukan nol. Permintaan ke `master-data` **perlu ditulis ulang**: tiga baris bukan lima, dan tanpa mendikte kode karena `MstMeasurement` memakai seri tergenerasi `STN`, bukan kode buatan sendiri seperti `ML` atau `BLOK`. **Dua temuan sampingan dilaporkan, tidak diperbaiki diam-diam:** penanda `IsForLaboratory` jauh lebih longgar daripada yang diandaikan rancangan — `GALON`, `M3`, `KG`, dan `Liter/Jam` ikut membawanya, sehingga galon sah dipilih sebagai satuan volume sebuah tabung darah — dan ada **dua baris gram bersimbol sama**. `VAL-57` sengaja **tidak** dipersempit untuk menutupinya, karena penyaring tambahan berarti mengarang aturan yang tidak pernah diputuskan siapa pun dan justru akan menolak `blok` dan `slide` yang diminta `AC-64`. **Konsekuensi yang sudah diterima pemilik modul sebelum penerapan:** layar wadah pada `QuilvianNewDevYoga` kini menjawab `422` sampai `FE-LAB-11` selesai | `DRAFT` |
| 29 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-22` berpindah menjadi **`SELESAI SEBAGIAN`**. Kolom `PhysicallyReceivedAt` beserta indexnya berdiri, migration dibuat, build bersih **0 Error** tanpa satu pun warning dari berkas task ini. **Tiga acceptance criteria terpenuhi dan dua di antaranya terbukti tanpa menunggu apa pun.** `AC-65` terbukti **secara struktural** — nol ruas permintaan bernama `ReceivedAt` pada seluruh DTO Laboratorium, dan satu-satunya jalur tulisnya diisi server; pembuktian seperti ini lebih kuat daripada satu percobaan runtime. `AC-17` terbukti **dua kali**: nol rujukan `PhysicallyReceivedAt` pada `LabWorklistService`, `LabMonitoringService`, dan `LabExaminationService`, serta nol diff pada ketiganya. `AC-67` terpenuhi pada source — rekap penerimaan beralih ke waktu nyata dengan cadangan `CreateDateTime` supaya wadah lama tidak berubah perilakunya, dan selisih kedua waktu tercatat pada jejak audit berdampingan dengan `OccurredAt` yang menjadi pembandingnya. **Satu butir tidak terpenuhi, dan sebabnya bukan pada implementasi.** `VAL-59` membandingkan waktu penerimaan fisik terhadap **waktu pengambilan**, tetapi satu-satunya permintaan yang membawa waktu penerimaan fisik adalah `PlanLabSpecimenRequest`, dan pada saat wadah direncanakan `CollectedAt` masih kosong karena diisi server pada tindakan pengambilan. Pembandingnya belum ada. Menegakkannya pada tindakan pengambilan **justru menolak skenario yang menjadi alasan `LAB-DEC-042` dibuat** — wadah tiba Senin 21.10, diregistrasi Selasa 08.05 — karena `CollectedAt` di sana adalah waktu petugas menekan tombol di laboratorium, hampir selalu lebih akhir daripada waktu kedatangan. `AC-66` karena itu **terpenuhi separuh**; `VAL-58` tegak penuh. Aturannya tetap ditulis utuh di dalam `ResolvePhysicalReceipt` dan akan langsung menyala begitu kontrak memberi jalan bagi waktu pengambilan yang dinyatakan petugas. Tiga pilihan disiapkan untuk pemilik modul — tambah ruas lewat `r10`, persempit, atau cabut seperti `VAL-60` — dan **tidak satu pun dipilih sendiri**. **Ini temuan ketiga dengan pola yang sama** setelah `BE-LAB-23` dan `BE-LAB-24`: acceptance criteria dari amandemen `LAB-EVD-001` yang lolos sampai tahap implementasi tanpa pernah diadu dengan model data yang sudah berjalan | `DRAFT` |
| 28 | 2026-09-15 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-21` berpindah menjadi **`SELESAI SECARA KODE`**. Empat kolom nullable berdiri pada `LabSpecimen` — `SpecimenTypeId`, `SpecimenTypeOtherNote`, `VolumeAmount` bertipe `numeric(12,3)`, dan `VolumeUnitId` — beserta dua foreign key `RESTRICT` ke `LabSpecimenType` dan `MstMeasurement` dan dua index. `VAL-51` sampai `VAL-57` ditegakkan `ResolveSpecimenMaterialAsync` dengan pesan yang dibandingkan kata demi kata terhadap `LAB-VAL-v1` `r4`. **`T-63c` terbukti dengan pencarian yang tidak menemukan apa-apa:** nol `<`, `>`, `<=`, maupun `>=` mengenai `VolumeAmount` pada seluruh source aplikasi, sehingga `RULE-021` tegak. Build bersih penuh **0 Error**, dan nol dari 191 warning repository berasal dari kelima berkas task ini. **Tiga batas ditulis apa adanya.** Pertama, migration **dibuat tetapi belum diterapkan** — wewenang eksekusi adalah keputusan terpisah yang belum diminta, sehingga butir DoD *"migration jalan maju dan mundur"* belum terpenuhi dan `T-M2`, `T-M4`, `T-58c`, `T-59c`, `T-61a` ikut menunggu. Kedua, verifikasi volume tetap tertahan `DATA-MST-MEASUREMENT`: selama lima baris `MstMeasurement` ber-`IsForLaboratory` kosong, setiap upaya mengisi volume ditolak `VAL-57` karena tidak ada satuan laboratorium yang dapat dipilih — **menunggu data, bukan menunggu kode**. Ketiga, `specimenTypeId` kini **wajib** sesuai `r7`, sehingga layar wadah yang sudah berjalan akan menjawab `422` begitu migration diterapkan; urutannya perlu dikoordinasikan dengan `FE-LAB-11`, bukan ditutupi dengan melonggarkan backend. **Satu pembacaan kontrak dilaporkan, bukan diputuskan diam-diam:** hanya `specimenTypeId` yang dibuat wajib, karena `LAB-VAL-v1` `r4` tidak memiliki satu pun aturan yang menolak volume yang tidak diisi — `VAL-56` hanya menolak volume **tanpa satuan**. **Satu koreksi pembukuan:** ruas `Roadmap revision` pada kepala dokumen ini tertinggal pada `15` padahal bagian 9 sudah mencapai `27`; keduanya diselaraskan pada revisi ini | `DRAFT` |
| 27 | 2026-09-14 | **Gelombang `MVP-5a` ditambahkan** — `EPIC-LAB-11` Penerimaan Sampling/Specimen, enam task `BE-LAB-20` sampai `BE-LAB-25`. Kontrak `LAB-API-v1` `r7`, `LAB-VAL-v1` `r4`, dan `LAB-PERM-v1` rev 4 disetujui pemilik modul hari yang sama, sehingga backend dan frontend boleh berjalan paralel. Satu tabel baru `LabSpecimenType` berprefix `Lab`; lima kolom nullable pada `LabSpecimen`; **`LabExamination` tidak berubah sama sekali** karena Qty memperbanyak baris di lapisan service. `BE-LAB-24` berdisposisi `EXISTING / REUSE` — `VAL-18` sudah berjalan pada `LabExaminationService.cs:123@466a7127`, pekerjaannya memeriksa jalur hapus dan menulis penjaganya. `BE-LAB-21` dicatat **menunggu data, bukan menunggu kode**: lima baris `MstMeasurement` ber-`IsForLaboratory` adalah pekerjaan `master-data`, dan tanpa itu verifikasi volumenya tidak dapat dijalankan. Grafik urutan dependency ditulis untuk `MVP-5a`; ketiadaannya pada `MVP-0`..`MVP-3` dicatat sebagai gap, tidak diturunkan ulang dari tebakan. `FR-11.9` dan `FR-11.10` **tidak diberi ID task sama sekali** karena berstatus `OPEN DECISION` | `DRAFT` |
| 26 | 2026-09-08 | **Amandemen `LAB-API-v1` `r6` disetujui pemilik modul dan dikerjakan.** Satu endpoint baca ditambahkan: `GET /lab-rejection-reasons/{id}`. Grup ini semula satu-satunya grup Laboratorium tanpa jalur detail, sehingga formulir ubah `FE-LAB-03` memuat barisnya dari halaman daftar yang sedang terbuka — bekerja selama barisnya masih ada di halaman itu, dan **diam-diam gagal** pada tautan langsung, muat ulang halaman, atau sesudah petugas berpindah halaman daftar; formulirnya terbuka kosong tanpa satu pun pesan. Amandemennya **aditif**: tidak satu pun endpoint, ruas, atau nilai enum yang berubah, berganti nama, atau hilang. Empat berkas berubah bersamaan supaya kontrak, penjaga, dan source tidak dapat menyimpang — kontrak naik ke `r6` dengan barisnya, penjaga `ControllerPengelolaan_MemakaiBaseRouteYangDikunciKontrak` naik 7 → 8 dengan komentar menyebut `r6` sebagai sumbernya, service memperoleh `GetByIdAsync` yang baca-saja dan tanpa penelusuran, dan controller memperoleh action-nya dengan hak akses `LabRejectionReason : Read` yang sama dengan daftarnya. Lima uji menjaganya: detail membawa kedua penanda sistem, penunjuk tak dikenal ditolak `404`, alasan terhapus tidak terbaca, alasan **nonaktif tetap terbaca** karena masih menempel pada riwayat penolakan yang tersimpan, dan jalur baca tidak meninggalkan entity terlacak. **Nomornya `r6`, bukan `r5`** seperti tertulis pada persetujuan lisan: `r5` sudah terpakai `BE-LAB-18`. Klasifikasi `TOUCHED LEGACY`; tanpa entity baru, tanpa migration, tanpa nomor bisnis | `DRAFT` |
| 25 | 2026-09-08 | **Koreksi pembukuan kontrak, ditulis manual atas instruksi pemilik modul. Bukan amandemen.** Dua selisih fakta ditutup. Pertama, `contracts/api-contract.md` masih menandai **16 endpoint** sebagai `Rencana (belum tersedia)` padahal seluruhnya sudah ada sejak `BE-LAB-04`, `BE-LAB-05`, dan `BE-LAB-06` selesai — 6 pada Lab Value Bound, 5 pada Lab Critical Bound Approval, 5 pada Lab Rejection Reason; keenam belasnya diverifikasi langsung dari controller sebelum dikoreksi. Selisih ini dicatat `FE-LAB-02` pada 2026-09-04 dan tidak pernah ditindaklanjuti. Kedua, `blueprint-manifest.md` masih mencatat `LAB-API-v1` pada **revision 3**, tertinggal dua amandemen dari dokumen kontraknya yang sudah **revision 5** — kekeliruan yang berakibat nyata, karena pembaca manifest akan mengira `GET /lab-orders` masih mengembalikan larik padahal `r5` mengubahnya menjadi `PagedResult`. **Tidak ada endpoint yang ditambah, dihapus, atau berubah bentuk**; `LAB-API-v1` tetap `r5` dan tetap terkunci. **Satu pekerjaan dihentikan pada revisi ini:** penambahan `GET /{id}` pada grup Lab Rejection Reason diimplementasikan lalu **dikembalikan**, karena uji `ControllerPengelolaan_MemakaiBaseRouteYangDikunciKontrak` mengunci jumlah endpoint grup itu pada tujuh sesuai kontrak. Menaikkan angka penjaga itu sama dengan mengamandemen kontrak terkunci lewat penyuntingan penjaganya sendiri, dan itu memerlukan persetujuan pemilik modul yang belum ada. Grup itu tetap tanpa jalur detail | `DRAFT` |
| 24 | 2026-09-08 | **Koreksi penahan `BE-EXT-01`, ditulis manual atas instruksi pemilik modul.** Penahan pengisian disiplin selama ini tercatat sebagai *"menunggu penggolongan dari pihak klinis"* saja. Telusur backend menemukan sebab kedua yang tidak pernah tercatat dan lebih menentukan: `MstProcedure.LabDiscipline` **tidak muncul pada satu pun DTO, service, maupun controller Master Data**, sehingga tidak ada jalur tulis apa pun — bukan API, bukan layar, bukan seeder. Butir DoD *"nilainya terisi"* karena itu tidak pernah dapat dipenuhi siapa pun, bahkan seandainya daftar penggolongannya sudah tersedia. Jalur pengisiannya dibangun pada revisi ini: `labDiscipline` diterima `POST` dan `PUT`, terbit pada respons daftar, detail, dan opsi beserta labelnya, masuk ke `filters/metadata`, dan muncul sebagai pilihan **Disiplin Laboratorium** pada layar Master Data → Prosedur. Daftar disiplin yang sah diturunkan dari enum `LabDiscipline`, bukan disalin, supaya Master Data tidak dapat menerima golongan yang tidak dikenali Laboratorium. Golongan pada tindakan non-laboratorium ditolak, bukan dikosongkan diam-diam. Delapan uji backend dan enam uji frontend menjaganya; `dotnet build` 0 error, 424 uji backend dan 539 uji frontend lolos. **Satu kekeliruan pembacaan ikut diluruskan:** mengisi `MstProcedure.LabDiscipline` membuat **penyaring katalog** berisi, bukan ketiga layar monitoring — `LabMonitoringService` menyaring `LabOrder.Discipline`, dan `LabOrderService` menyalinnya apa adanya dari permintaan tanpa pernah menurunkannya dari prosedur yang dipilih. Karena ruas Disiplin pada layar Buat Pesanan tidak wajib, setiap pesanan yang dibuat tanpa memilihnya tidak muncul di satu pun layar monitoring. Penurunan disiplin pesanan dari pemeriksaannya belum berpemilik task dan dicatat sebagai temuan terbuka | `DRAFT` |
| 1 | 2026-09-02 | Roadmap backend pertama. 15 task Laboratorium dan 3 task dependency eksternal disusun untuk empat gelombang. Diterbitkan setelah kelima kontrak dikunci dan penanda `STALE` pada capability map dicabut | `DRAFT` |
| 3 | 2026-09-02 | Audit diperluas ke empat dimensi lain: aturan validasi, entity, kewenangan, dan integrasi. Seluruhnya berpemilik, tetapi kutipannya jauh dari lengkap — 30 dari 50 aturan validasi tidak pernah disebut task mana pun. Yang paling berarti: `VAL-09`, aturan empat mata pada tingkat wadah, sempat tidak tersebut sama sekali dan kini dibebankan tegas ke `BE-LAB-12`. Bagian 8 diperluas menjadi lima sub-cakupan | `DRAFT` |
| 2 | 2026-09-02 | Audit cakupan endpoint dijalankan. Empat endpoint grup Lab Examination ternyata tanpa pemilik task; `BE-LAB-16` ditambahkan. Daftar endpoint pada `BE-LAB-06` dan `BE-LAB-15` ditulis eksplisit agar lubang sejenis tidak tersembunyi lagi. Bagian 8 Cakupan Endpoint ditambahkan | `DRAFT` |
| 23 | 2026-09-07 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-08` berpindah menjadi **`SELESAI`**, dan dengan itu **seluruh 22 task backend Laboratorium selesai**. Ketiga endpoint grup Lab Patient Registration tersedia: `GET /patient-search`, `POST /walk-in`, dan `POST /external-referral`. Penahannya — pelaksana `INT-05` yang selama ini belum berpemilik — dicabut pada sesi yang sama dengan membangunnya **di sisi Registrasi** sebagai `EncounterIntakeService`, atas instruksi eksplisit pemilik modul dan di bawah persetujuan `LAB-REQ-003` bagian 3b yang memang sudah mencakup idempotensi sebagai bukti selesai. `AC-45` terbukti **dua kali dengan cara berbeda**: telusur seluruh source modul Laboratorium menemukan nol pembentukan maupun pengubahan kunjungan dan data induk pasien, dan uji perilaku dengan **dua penyimpanan terpisah** menunjukkan kunjungan hanya muncul di penyimpanan milik Registrasi. `AC-44`, `AC-46`, `AC-50`, serta `VAL-41` sampai `VAL-45` terbukti lewat 18 uji. Idempotensi bersandar pada unique index tersaring `TrxPatientEncounter.RegistrationIdempotencyKey`, bukan pada kode aplikasi; migration `20260907072413_AddRegistrationIdempotencyKeyToPatientEncounter` terbukti jalan dua arah terhadap `QuilvianNewDevYoga`. Butir DoD `BE-EXT-03` *"idempotensi terbukti lewat uji"* yang semula menggantung ikut **terpenuhi**, sehingga kartu itu kini `SELESAI` seluruhnya. Dua selisih dibuka: `VAL-42` ditulis untuk pemanggilan jarak jauh sementara `INT-05` dilaksanakan sejalur proses, dan kunjungan dari jalur ini tidak membawa snapshot kategori umur seperti jalur loket | `DRAFT` |
| 22 | 2026-09-04 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-07` berpindah menjadi **`SELESAI`**: `GET /lab-catalog/examinations`, `/examinations/{procedureId}/price`, dan `/tariffs` tersedia, seluruhnya baca saja. `AC-43` terbukti — tiga pemeriksaan menampilkan harga satuan 35.000, 30.000, dan 40.000 dengan total 105.000, dan **nol** baris tagihan, fakta klinis, maupun pemeriksaan terbentuk karenanya. `AC-47` terbukti: Laboratorium tidak memiliki satu pun entity tarif; yang ada hanya penunjuk `TariffId` dan salinan `*Snapshot`. `AC-48` dan `VAL-50` terbukti lewat ketiadaan jalur ubah. `AC-51` dan `VAL-46` terbukti: menambahkan Hemoglobin ke pesanan Mikrobiologi ditolak `422`, sementara pesanan atau katalog yang belum berdisiplin tidak ikut tertolak. **Dengan ini 21 dari 22 task backend selesai**; yang tersisa hanya `BE-LAB-08`, yang menunggu endpoint `INT-05` milik `registration-management` | `DRAFT` |
| 21 | 2026-09-04 | **Dependency eksternal dikerjakan atas instruksi pemilik modul, ditulis `build-module-backend`.** `BE-EXT-01` dan `BE-EXT-02` menjadi **`SELESAI`**, `BE-EXT-03` **`SELESAI` untuk kolom dan kontrak**. Ketiganya sudah lama disetujui `andryzainhome` dan `sukmagp` lewat `LAB-REQ-001` pada 2026-09-01; yang belum ada hanya pelaksanaannya. Kolom `LabDiscipline` masuk ke `MstProcedure`, dua data induk perujuk dibuat, dan dua penunjuk perujuk masuk ke `TrxPatientEncounter`. Dua migration jalan dua arah pada dev pemilik. **Dua cacat tata kelola ikut ditemukan dan diperbaiki.** Pertama, `QBE-MOD-002` memblokir seluruh entity `Mst*` baru karena baris registry `Master / Reference` tidak cocok dengan folder `MasterData` dan `Category`-nya bukan `BUSINESS DOMAIN`; registry diperbaiki dan keputusannya dicatat. Kedua, `QuilvianSystemBackend.csproj` mengeluarkan `Migrations/**/*.Designer.cs` dan `ApplicationDbContextModelSnapshot.cs` dari kompilasi, sehingga EF hanya mengenali 7 dari 127 migration dan sempat menghasilkan satu migration ber-70.815 baris; kedua pengecualian dinonaktifkan. Penahan `BE-LAB-07` dicabut | `DRAFT` |
| 20 | 2026-09-04 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-15` berpindah menjadi **`SELESAI`**: tiga daftar pantau sejajar tersedia beserta `GET /lab-orders/by-discipline/{discipline}`. `AC-41` terbukti dengan data campuran — tidak ada satu baris pun yang menyeberang ke daftar tetangganya, dan pesanan tanpa disiplin tidak muncul di ketiganya. `AC-42` terbukti sekaligus dengan `AC-19` lewat empat uji penelusuran: nol tipe, anggota, entity, dan route Laboratorium yang menyentuh Bank Darah maupun stok reagen. Penyaingnya ditulis satu kali dan dipakai bertiga, dan `LabMonitoringQuery` sengaja tanpa ruas disiplin. **Satu ruas kontrak dicatat tidak dapat dipenuhi**: penyaring nomor pesanan menuntut kolom yang tidak ada pada `LabOrder` | `DRAFT` |
| 19 | 2026-09-04 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-14` berpindah menjadi **`SELESAI`**: `GET /lab-worklists/pending` dan `GET /lab-worklists/cito-overdue` tersedia. `AC-10` terbukti pada kedua bentuknya — satu cito pukul 10.05 berada di atas empat belas pesanan biasa pukul 10.00, dan dua cito di antara mereka sendiri urut menurut waktu masuk. `AC-17` terbukti pada kedua jalurnya, termasuk yang **tidak** muncul karena sudah selesai, dan `AC-39` terbukti pada daftar kerja. `VAL-39` berperilaku sebagaimana disepakati: cito tanpa batas waktu tetap ditampilkan tetapi tidak dianggap terlambat, dan diletakkan di bawah keterlambatan yang sesungguhnya. `FR-04.4` dijaga uji struktur: nol entity ber-nama `Worklist` dan nol jalur tulis pada grup ini. Satu turunan dicatat sebagai utang pemilik blueprint — baris `LabValueBound` mana yang menentukan batas waktu cito | `DRAFT` |
| 18 | 2026-09-04 | **Penutupan jejak audit atas instruksi pemilik modul, ditulis `build-module-backend`.** Dua baris audit untuk penandaan cito dan duplo ditambahkan ke `contracts/permission-audit-matrix.md` bagian 4. Sekaligus ditemukan lubang yang lebih besar: **keempat kejadian berlingkup pemeriksaan yang sudah tertulis pada matriks itu — `Examination.Add`, `Examination.ChargeEligible`, `Examination.Void`, dan `Examination.Cancel` — tidak satu pun pernah menulis baris riwayat**, karena kolom penunjuk dan nilai enum lingkupnya baru ada sejak `BE-LAB-10`. Keempatnya ditutup: `AddAsync` dan `CancelAsync` menulis barisnya sendiri, dan `MoveExaminationsAsync` menulis satu baris per pemeriksaan yang benar-benar berpindah. Enam uji baru menjaganya. Satu selisih dicatat terbuka: matriks menandai alasan pembatalan pemeriksaan sebagai wajib, sementara tidak ada `VAL-*` yang menuntutnya | `DRAFT` |
| 17 | 2026-09-04 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-10` berpindah menjadi **`SELESAI`**: `PUT /lab-examinations/{id}/urgency` dan `PUT /lab-examinations/{id}/duplo` tersedia, `VAL-03` menjawab `403` dan `VAL-04` menjawab `409`, `AC-18`, `AC-39`, dan `AC-40` terbukti, dan setiap penandaan menghasilkan satu baris `LabTransitionHistory` berlingkup `LabExamination`. **Pertentangan dokumen yang terbuka sejak `BE-LAB-09` diselesaikan**: bagian 8.3 yang menyatakan `LabTransitionHistory` tanpa pekerjaan struktur bertentangan dengan kamus data bagian 4 dan bagian 6 roadmap ini; kamus data yang dipakai, dan kolom `LabExaminationId` ditambahkan lewat migration aditif `AddLabExaminationIdToLabTransitionHistory` yang juga terbukti dua arah pada dev pemilik. `LabTransitionScope` bertambah nilai `LabExamination = 3`. Satu kawat pemicu dari `BE-LAB-16` ikut menyala dan diperbarui: jumlah endpoint grup pemeriksaan naik dari empat menjadi enam | `DRAFT` |
| 16 | 2026-09-04 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-11` berpindah menjadi **`SELESAI` untuk source dan migration**: `ProcedureId` beserta lima kolom salinan tarif lepas dari `LabSpecimen`, relasi ke `MstProcedure` dan index-nya ikut lepas, dan migration `SplitLabSpecimenIntoExamination` berikut skrip maju dan mundurnya dibuat. **Klaim `BE-LAB-13` bahwa tidak ada lagi yang membaca keenam kolom itu terbukti hanya separuh benar** — kolomnya masih ditulis `CreateSpecimenAsync`, masih dibaca jalur pengambilan ulang, dan masih diproyeksikan `GetByOrderAsync` beserta `MapResponse`; kelimanya dilepas pada task ini. `LabSpecimenResponse` kehilangan empat ruas sesuai `contracts/api-contract.md` bagian 3 yang sudah menyebutnya **breaking**. Prasyarat `LAB-OPEN-012` ditegakkan penjaga di dalam migration. **Migration dijalankan dua arah** terhadap `QuilvianNewDevYoga` atas instruksi pemilik modul — maju, mundur, lalu maju lagi — dan penjaganya lolos dua kali, sehingga jawaban `0` atas `LAB-OPEN-012` terverifikasi ulang oleh mesin. Eksekusi ke luar dev pemilik tetap wewenang terpisah | `DRAFT` |
| 15 | 2026-09-04 | **Penutupan bukti, ditulis manual.** `BE-LAB-13` berpindah dari `SELESAI` sebagian terverifikasi menjadi **`SELESAI`**. Kedua butir DoD yang tertunda ternyata **tidak pernah bergantung pada `QUILVIAN_BILLING_TEST_DB`**: `LaboratoryAuthorityTests` bekerja lewat refleksi tanpa satu pun koneksi database. Penghalang sesungguhnya adalah project `IntegrationTests.Postgres` yang gagal build dengan 11 `CS1061`, karena `LaboratorySpecimenLifecycleTests.cs` masih memanggil `Kind`, `MilestoneFactId`, dan `MilestoneFactVersion` langsung pada `Handoff` sesudah `BE-LAB-13` mengubah tipe kembaliannya menjadi `LabFactEmission`. Sesudah diperbaiki: `AC-13` **terbukti**, 18 dari 18. Pengisian `QUILVIAN_BILLING_TEST_DB` tetap dicoba dan **ditolak server** — akun aplikasi tidak memiliki hak `CREATEDB` (`42501`), sehingga 52 uji berbasis database tetap terhalang dan penyediaannya menjadi wewenang DBA. Tujuh assertion satuan lama pada `LaboratorySpecimenLifecycleTests.cs` dicatat terbuka | `DRAFT` |
| 14 | 2026-09-03 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-13` menjadi **`SELESAI` sebagian terverifikasi**: fakta kelayakan tagih kini terbit satu per pemeriksaan, bukan satu per wadah, dan idempotensinya terbukti. Satu wadah dua pemeriksaan yang sebelumnya hanya menagihkan satu tarif kini menagihkan keduanya. **Dua butir DoD belum terpenuhi** — `LaboratoryAuthorityTests.cs` dan `AC-13` terhalang `QUILVIAN_BILLING_TEST_DB` yang belum diisi. Dependency melingkar `BE-LAB-11` ↔ `BE-LAB-13` diselesaikan dengan urutan pembaca-dulu-schema-terakhir; penyelarasan kedua kartu menjadi utang pemilik blueprint. `AC-38` pada `BE-LAB-12` yang sempat tertinggal separuh ikut dituntaskan | `DRAFT` |
| 13 | 2026-09-03 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-12` berpindah menjadi **`SELESAI`**: ketiga endpoint wadah berperilaku baru, `VAL-05` sampai `VAL-15` masing-masing punya ujinya, dan `VAL-09` — aturan empat mata — ditulis sebagai kode di dalam service sesuai temuan `CAP-16`. `AC-36` terbukti: menolak wadah menggugurkan seluruh pemeriksaan yang ditopangnya. Kode status disesuaikan matriks: `422`, `409`, dan `403` menggantikan `400` yang seragam. **Urutan terhadap `BE-LAB-11` dibalik** karena keenam kolomnya masih dipakai service di delapan tempat; `BE-LAB-12` lebih dulu supaya kode berhenti memakainya, `BE-LAB-11` menyusul menghapus kolom mati. Penerbitan fakta per pemeriksaan tetap milik `BE-LAB-13` | `DRAFT` |
| 12 | 2026-09-03 | **`LEGACY MIGRATION` atas instruksi pemilik modul, ditulis `build-module-backend`.** `BE-LAB-19` ditambahkan dan langsung **`SELESAI`**: `TrxLabSpecimen` menjadi `LabSpecimen` dan `TrxLabTransitionHistory` menjadi `LabTransitionHistory`, lengkap dengan tabel fisiknya. Nol `Trx*` tersisa pada modul Laboratorium. **`LAB-OPEN-012` dijawab lebih dulu** — jumlah baris `TrxLabSpecimen` pada `QuilvianNewDevYoga` adalah **0** — sehingga tidak ada data yang berpindah; kartu `BE-LAB-11` diperbarui mengikutinya. Kartu `BE-LAB-16` juga diselaraskan: Verifikasi dan DoD-nya kini berbunyi `VAL-17` .. `VAL-20` sesuai bagian 8.2. Total task backend menjadi 22 | `DRAFT` |
| 11 | 2026-09-03 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-16` berpindah dari `Siap direncanakan` menjadi **`SELESAI`**: empat endpoint pemeriksaan terpesan tersedia, dan `VAL-17` sampai `VAL-20` masing-masing punya ujinya. Tanpa migration. Satu selisih penulisan dicatat: kartu `BE-LAB-16` menyebut `VAL-05` dan `VAL-07` pada Verifikasi dan DoD-nya, padahal bagian 8.2 menempatkan keduanya pada `BE-LAB-12`; yang dikerjakan adalah `VAL-17` .. `VAL-20` sesuai bagian 8.2, dengan larangan jenis pemeriksaan ganda per wadah tetap ditegakkan. Penyelarasan kartu itu menjadi utang pemilik blueprint | `DRAFT` |
| 10 | 2026-09-03 | **Task baru atas instruksi pemilik modul, ditulis `build-module-backend`.** `BE-LAB-18` ditambahkan dan langsung **`SELESAI`**: `GET /lab-orders` memperoleh penyaring, pengurutan, dan pagination di sisi server. `LAB-API-v1` naik ke `r5`, dan ini **satu-satunya perubahan breaking** pada modul Laboratorium sejauh ini — bentuk respons berubah dari `List<T>` menjadi `PagedResult<T>`. Dampak konsumen dinilai: satu-satunya konsumen yang ditemukan, modul IGD, tidak putus karena pembungkusnya sudah menangani kedua bentuk, tetapi perlu mengirim `?encounterId=` agar tidak kehilangan pesanan di luar halaman pertama. Perubahan ini sekaligus menutup `IGD-DEC-105`. Dua deskripsi endpoint Swagger terakhir pada `LabSpecimenController` juga dihapus, sehingga seluruh grup Laboratorium kini bersih. Total task backend menjadi 21 | `DRAFT` |
| 9 | 2026-09-03 | **Task baru atas instruksi pemilik modul, ditulis `build-module-backend`.** `BE-LAB-17` ditambahkan dan langsung **`SELESAI`**: sepuluh endpoint `filters/metadata` dan `summary` pada kelima grup Laboratorium, menyamakan bentuknya dengan modul Rekam Medis. `LAB-API-v1` dinaikkan dari `r3` ke `r4`; amandemennya aditif sepenuhnya. Total task backend menjadi 20. Satu temuan dicatat: `GET /lab-orders` dan daftar wadah belum menerima parameter query apa pun, dan metadata keduanya menyatakan itu apa adanya alih-alih mengarang penyaring — menambahkan penyaringan sungguhan belum berpemilik task. Di luar task, empat deskripsi endpoint Swagger dihapus atas permintaan pemilik modul: tiga pada `LabOrderController` dan satu pada `MedicalRecordAccessLogController` | `DRAFT` |
| 8 | 2026-09-03 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-09` berpindah dari `Siap direncanakan` menjadi **`SELESAI`**, sekaligus mencabut penahan `BE-LAB-16` dan `BE-LAB-10`. Entity `LabExamination` ada dengan nama yang benar, dan migration `20260903071535_AddLabExamination` terbukti jalan dua arah terhadap `QuilvianNewDevYoga`. Dua hal dicatat terbuka: keenam kolom yang harus pindah dari `TrxLabSpecimen` **belum dipindahkan** karena `BE-LAB-11` masih `BLOCKED`, sehingga salinan tarif untuk sementara ada di dua tempat; dan `erd/data-dictionary.md` bagian 4 bertentangan dengan bagian 8.3 roadmap ini soal `TrxLabTransitionHistory`. Di luar task, atas permintaan pemilik modul, komentar XML pada method action ketiga controller Laboratorium dihapus agar tidak lagi tampil sebagai deskripsi endpoint di Swagger | `DRAFT` |
| 7 | 2026-09-03 | **Pembaruan bukti pelaksanaan, ditulis `build-module-backend`.** `BE-LAB-06` berpindah dari `Siap direncanakan` menjadi **`SELESAI`**: lima endpoint grup Lab Rejection Reason tersedia, seeder data awal terdaftar, dan `VAL-36` sampai `VAL-38` terbukti lewat 34 uji. Task ini tidak menyentuh schema sehingga tanpa migration. Satu risiko organisasi dibuka: pemegang `LabRejectionReason : SystemFlag` belum ditetapkan, sehingga penanda biaya belum dapat disetel lewat aplikasi. Tujuh selisih terhadap `master-data-endpoint-standard.md` dan `LAB-API-v1` r3 dicatat terbuka pada laporan bagian 3.4 — yang terpenting: grup ini sengaja lima endpoint, bukan sembilan, karena kontraknya mengunci demikian dan `FE-LAB-03` tidak mengonsumsi sisanya | `DRAFT` |

---

## 6l. `BE-LAB-55` BERUBAH CAKUPAN untuk ketiga kalinya — 2026-09-21

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 18** dan
`LAB-API-v1` `r28`.

| Putaran | Cakupan `BE-LAB-55` |
|---|---|
| `MVP-7` semula | Dua tabel, delapan endpoint, **nol data awal** (`LAB-OPEN-040` menahannya) |
| Sesudah `LAB-EVD-007` | Dua tabel, delapan endpoint, **plus tiga kolom dan satu seeder 1.767 baris** |

### Yang bertambah

1. **`LabSpecimenType` di-seed ulang** dari 7 menjadi **31** nilai — GUID ketujuh baris lama
   **dipertahankan**, hanya namanya diselaraskan.
2. **Tiga kolom** pada `LabSpecimenDetailType`: `SubTypeName`, `SnomedCode`, dan
   `DetailTypeNameId` dilonggarkan menjadi nullable.
3. **`LabSpecimenDetailTypeSeeder`** membaca berkas CSV **tertanam** berisi 1.767 baris —
   1.601 aktif, 166 nonaktif.
4. **Empat penyaring** pada endpoint daftar, termasuk `untranslatedOnly`.

### ⚠ Dua hal yang wajib dibaca pelaksana

> **Seeder ini NOL BOLEH memperbarui baris yang sudah ada.** Ia hanya menyisipkan yang kodenya
> belum ada. Seeder yang "menyegarkan" isinya setiap kali aplikasi menyala akan **menghapus
> seluruh pekerjaan penerjemahan** kepala instalasi setiap restart. Ini kesalahan yang nol
> menimbulkan galat dan baru ketahuan berminggu-minggu kemudian.

> **Berkas CSV tertanam adalah pola PERTAMA di repository ini.** Ia dinyatakan terbuka pada
> bagian 18.2 beserta alasannya, bukan diselundupkan. Bila pemilik modul menolak polanya,
> jalan keluarnya `InsertData` pada migration — dan itu lebih buruk, sebab 1.767 baris masuk
> ke berkas yang nol boleh disunting lagi sesudah diterapkan.

### Acceptance criteria yang bertambah

`AC-192` penyaringan Spesifik Specimen per kelompok beserta `subjenis` yang ikut tersimpan;
`AC-193` 1.601 aktif dan 166 nonaktif sesudah impor; `AC-194` baris tanpa nama Indonesia tampil
berbahasa Inggris dan muncul pada penyaring belum-diterjemahkan; `AC-195` baris `Lainnya`
tersimpan dengan `SnomedCode` kosong dan tetap sah.

### Verifikasi

Pemeriksaan sungguhan terhadap database: jumlah baris **tepat 1.767**, yang aktif **tepat
1.601**; menjalankan aplikasi **dua kali** menghasilkan jumlah yang **sama** dan nama Indonesia
yang sudah diisi **tidak berubah**; index unik `SnomedCode` **parsial** sehingga dua baris
berkode SNOMED kosong tetap diterima.

---

## 6m. `BE-LAB-45` DILEBUR ke `BE-LAB-53`, dan `BE-LAB-53` DIKERJAKAN — 2026-09-21

### Kenapa dilebur

Gate `BE-LAB-53` **gagal** pada percobaan pertama, dan temuannya nyata:

| Masalah | Bukti pada `981e002c` |
|---|---|
| Enum `LabMicrobiologyFinding` diklaim **dua task** | Bagian 16.2 menaruhnya di `BE-LAB-53`; `BE-LAB-45` sudah memilikinya |
| Dependency `BE-LAB-53` tertulis **"Nol"**, dan itu salah | Ia menambah ruas hasil Mikrobiologi ke `LabExamination` yang **belum punya** `MicrobiologyFinding` |
| Dua migration pada tabel yang sama | Nol urutan ditetapkan di antara keduanya |

Kelas kesalahan yang sama dengan `BE-EXT-04` dan `DEC-LAB-013`: **satu sisi berdiri tanpa
sisi lainnya**. Pemilik modul memutuskan **melebur keduanya** pada 2026-09-21.

`BE-LAB-45` berstatus **`DILEBUR`** — digantikan `BE-LAB-53`, bukan dibatalkan. Cakupannya
pindah utuh.

### `BE-LAB-53` — cakupan gabungan dan hasilnya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI SEBAGIAN`** 2026-09-21 — source dan migration berdiri; **migration BELUM diterapkan** |
| **Cakupan terlaksana** | `LabResultForm` 2 → **4** nilai; **lima** enum baru; **sepuluh** kolom `LabExamination`; satu configuration; satu migration |
| **Berkas tersentuh** | `Enums/LaboratoryEnums.cs`, `Models/LabExamination.cs`, `Repositories/Configurations/.../LabExaminationConfiguration.cs`, `Migrations/20260921033917_AddLabMicrobiologyResultCompletion.cs` + snapshot |
| **Build** | `dotnet build -p:RunAnalyzers=False` → **0 error**, 216 warning **seluruhnya pre-existing di modul lain** |

**Lima enum:** `LabMicrobiologyFinding`, `LabSusceptibilityResult`, `LabResultQualifier`,
`LabCultureType`, `LabSusceptibilityMethod`.

**Sepuluh kolom:** `MicrobiologyFinding`, `ResultQualifier`, `CultureType`,
`SusceptibilityMethod`, `FinalizedAt`, `FinalizedByUserId`, `ReopenCount`,
`ConsultedByUserId`, `ConsultedToName`, `ConsultedAt`.

### Bukti yang sudah terkumpul

| AC | Hasil | Cara |
|---|---|---|
| `AC-101` | ✅ `Numeric = 1`, `Choice = 2` **tidak bergeser**; dua nilai baru menempati 3 dan 4 | Pembacaan enum |
| `AC-103` | ✅ `LabExaminationStatus` masih **tepat empat** nilai | Pembacaan enum |
| `AC-176` | ✅ `LabMicrobiologyFinding` **tepat tiga** nilai, nol `NeedsAttention`/`Critical` | Pembacaan enum |
| `AC-102` sebagian | ✅ Sembilan kolom `nullable: true`; `ReopenCount` `nullable: false` berdefault `0`; migration menyentuh **hanya** `LabExamination`; `Down` lengkap — 10 `DropColumn` + 1 `DropIndex` | Pembacaan migration |

### ⛔ Yang BELUM terbukti, dan kenapa

| Butir | Penahan |
|---|---|
| `AC-102` bagian **"migration berjalan pada tabel berisi data tanpa menulis ulang satu baris pun"** | Migration **belum diterapkan**. Database dev berada pada host **remote** `160.22.250.77`, bukan lokal, dan aturan task melarang menerapkan migration ke database non-lokal |
| `AC-158` | Menuntut endpoint `finalize` — itu **`BE-LAB-54`**, bukan task ini |

**Task ini belum dapat ditandai `SELESAI` penuh.** Yang dibutuhkan: izin eksplisit pemilik
modul untuk menjalankan `dotnet ef database update` terhadap `QuilvianNewDevYoga`, lalu
pemeriksaan sungguhan bahwa kesepuluh kolom berdiri dan jumlah baris `LabExamination` **tidak
berubah** (`LAB-RDY-C04`).

### 6m.1 Migration DITERAPKAN dan terverifikasi — 2026-09-21

Izin eksplisit pemilik modul. **`dotnet ef migrations list` dijalankan lebih dulu:** tepat
**satu** migration berstatus `(Pending)` — milik task ini. Ke-209 lainnya sudah diterapkan,
sehingga `database update` **nol** membawa perubahan orang lain.

Target `QuilvianNewDevYoga` pada `160.22.250.77`.

| Ukuran | Sebelum | Sesudah |
|---|---:|---:|
| Baris `LabExamination` | 8 | **8 — tidak berubah** |
| Kolom | 33 | **43** |
| Migration diterapkan | 209 | **210** |
| `ReopenCount` `NULL` | — | **0** |
| `ReopenCount` = `0` | — | **8** |

Kesepuluh kolom berdiri dengan tipe dan nullability yang benar; `ReopenCount` `NOT NULL`
berdefault `0`; `ConsultedToName` `character varying(200)`; index
`IX_LabExamination_FinalizedAt` berdiri.

**`BE-LAB-53` berstatus ✅ `SELESAI`.** `AC-101`, `AC-102`, `AC-103`, dan `AC-176` seluruhnya
terbukti terhadap database sungguhan sesuai `LAB-RDY-C04`. `AC-158` tetap milik `BE-LAB-54`.

**Yang terbuka sekarang:** `BE-LAB-54`, `BE-LAB-55`, `BE-LAB-56`, `BE-LAB-57`, `BE-LAB-60`,
`BE-LAB-62`, dan `BE-LAB-63` — seluruhnya berpendahulu `BE-LAB-53` yang kini selesai.
`BE-LAB-47` juga terbuka, sebab prasyarat `BE-LAB-45` sudah dilebur dan terlaksana di sini.

---

## 6n. `BE-LAB-54` SELESAI — 2026-09-21

Tiga endpoint berjalan: `POST /{id}/result/microbiology/finalize`,
`POST /{id}/result/microbiology/reopen`, `PUT /{id}/result/microbiology/consultation`.
Laporan lengkap: [`BE-LAB-54.md`](../task/report/backend/BE-LAB-54.md).

### Satu cacat ditemukan pengujian, bukan pembacaan

`reopen` pada jalur sah menjawab **`500`** — `Npgsql 23503`, pelanggaran foreign key saat
menyisipkan `LabTransitionHistory`. Sebabnya kueri nol meng-`Include` `LabOrder`, sehingga
`EncounterId` jatuh ke `Guid.Empty`.

> **Jebakan yang didokumentasikan entity ini sendiri, dengan arah bahaya terbalik.** Komentar
> pada `ResultEnteredByUserId` memperingatkan kolom **tanpa** foreign key menerima
> `Guid.Empty` **diam-diam**. `EncounterId` **punya** foreign key, sehingga ia berteriak.
> Jalan mundur `?? Guid.Empty` **dihapus** bersama perbaikannya — jalan mundur itulah yang
> menyembunyikan kesalahan sejenis.

Kegagalan itu sekaligus **membuktikan rollback**: sesudah `500`, `FinalizedAt` masih terisi
dan `ReopenCount` masih `0`. Nol perubahan sebagian tersimpan.

### Delapan skenario diuji terhadap aplikasi yang berjalan

Tiga penjaga (`422`), satu konflik (`409`), tiga jalur sah (`200`), dan satu cacat yang
diperbaiki lalu lulus.

| AC | Hasil |
|---|---|
| `AC-159` | ✅ `reopen` mengosongkan `FinalizedAt`, `ReopenCount` naik ke `1`, **nol** baris koreksi `S6` |
| `AC-169` | ✅ Tiga fakta konsultasi tersimpan; pelaku **diturunkan dari sesi**; `isReleased` tetap salah |
| `AC-158` | 🟡 **Sebagian.** Bagian "ditolak ketika dicoba dikirim" **nol dapat diuji** — nol jalur pengiriman ada di kode (`LAB-COORD-011`) |

**Yang disediakan sebagai gantinya:** respons membawa `isReleased` dan
`deliveryBlockedReason`, sehingga jalur pengiriman kelak **tidak perlu menyimpulkan** bahwa
Final sama dengan rilis — kesimpulan yang justru ditolak `LAB-DEC-097`.

### Yang terbuka sekarang

`BE-LAB-47` (tabel isolat dan antibiogram), `BE-LAB-55`, `BE-LAB-56`, `BE-LAB-57`,
`BE-LAB-60`, `BE-LAB-62`, `BE-LAB-63`.

---

## 6o. `BE-LAB-47` SELESAI — 2026-09-21

Dua tabel berdiri: `LabMicrobiologyIsolate` dan `LabIsolateSusceptibility`. Migration
`20260921041046_AddLabMicrobiologyIsolateAndSusceptibility` **diterapkan** ke
`QuilvianNewDevYoga`. Laporan: [`BE-LAB-47.md`](../task/report/backend/BE-LAB-47.md).

### ⚠ Cakupan task ini BASI dan diperbarui saat dikerjakan

Roadmap 6i.4 menunjuk `02-backend-architecture.md` bagian 14.7/14.8/14.11 — rancangan `r24`
dari 2026-09-18. Empat keputusan yang disetujui 2026-09-21 sudah menyusulnya, menambah
**tujuh kolom**: `ConcentrationUnitId` (`LAB-DEC-115`); `DiscContentUgSnapshot` beserta dua
snapshot breakpoint (`LAB-DEC-122`); `ComputedResult`, `IsResultOverridden`,
`ResultOverrideReason` (`LAB-DEC-123`); dan `IsSusceptibilityTested` (`LAB-DEC-126`).

Tabel dibangun mengikuti **ERD amandemen 2026-09-21**, bukan bagian 14.

### Bukti terhadap database

| AC | Hasil |
|---|---|
| `AC-108` | ✅ Empat FK **RESTRICT**; satu **CASCADE** (isolat → baris kepekaan) sesuai rancangan |
| `AC-109` | ✅ **Kedua** index unik membawa `WHERE ("IsDelete" = false)` — benar-benar parsial |
| `AC-110` | ✅ `OrganismNameSnapshot` dan `AntibioticNameSnapshot` keduanya `NOT NULL`, panjang 200 |

Diperiksa terhadap `information_schema` dan `pg_indexes` — **bukan** terhadap kode
configuration-nya, sesuai yang diminta task.

### Yang terbuka sekarang

`BE-LAB-48` (jalur pengisian hasil Mikrobiologi — kini punya tabelnya), `BE-LAB-55`,
`BE-LAB-56`, `BE-LAB-57`, `BE-LAB-60`, `BE-LAB-62`, `BE-LAB-63`.

---

## 6p. `BE-LAB-60` SELESAI, dan urutan gelombang dikoreksi — 2026-09-21

Laporan: [`BE-LAB-60.md`](../task/report/backend/BE-LAB-60.md).

### ⚠ `BE-LAB-48` DITUNDA — gate menolaknya

Task berikutnya menurut urutan roadmap adalah `BE-LAB-48`. **Gate menolaknya.**

`BE-LAB-48` berkontrak `r24` bagian 19.2 dengan dependency hanya `BE-LAB-47`. Di bawah `r27`,
endpoint pengisian hasil wajib **menyalin snapshot kandungan cakram dan rentang breakpoint**
lalu **menghitung interpretasi** — ketiganya milik `BE-LAB-60` dan `BE-LAB-61`.

**Urutan yang benar: `BE-LAB-60` → `BE-LAB-61` → `BE-LAB-48`.** Membangun `48` lebih dulu
berarti menulisnya dua kali.

### Hasil `BE-LAB-60`

Tabel `LabSusceptibilityBreakpoint` berdiri, kolom `LabAntibiotic.DiscContentUg` bertambah,
lima endpoint berjalan. Migration `20260921042352_AddLabSusceptibilityBreakpoint`
**diterapkan**.

| Pemeriksaan | Hasil |
|---|---|
| Index unik | ✅ **parsial** — `WHERE ("IsDelete" = false)` |
| Kedua FK | ✅ **RESTRICT** |
| Baris `LabAntibiotic` lama | ✅ tidak berubah |
| `VAL-115` rentang terbalik | ✅ `400` |
| `VAL-119` pasangan duplikat | ✅ `409` |
| Kelima endpoint | ✅ berjalan |
| `DELETE` menonaktifkan bukan menghapus | ✅ `IsActive=False`, `IsDelete=False` |

**`AC-185` belum terbukti:** ia menuntut hasil lama ber-snapshot untuk dibandingkan, dan nol
baris kepekaan ada sampai `BE-LAB-48` selesai.

### Catatan kebersihan data

Baris uji tertinggal di dev: organisme `BRANH-CAT`, antibiotik `AMPI`, dan satu rentang
breakpoint nonaktif. **Bukan data resmi** — pengisian sesungguhnya milik `DR-LAB-002`
(`LAB-DEC-122`).

### Berikutnya

`BE-LAB-61` — penghitung interpretasi, task berisiko tertinggi pada gelombang ini.

---

## 6q. `BE-LAB-61` SELESAI — 2026-09-21

Satu berkas: `Services/LabSusceptibilityInterpreter.cs`. Laporan:
[`BE-LAB-61.md`](../task/report/backend/BE-LAB-61.md).

**Nol migration dibutuhkan** — ketujuh kolom sudah berdiri pada `BE-LAB-47`, sebab tabelnya
dibangun mengikuti ERD `r27` sejak awal.

### 16 dari 16 skenario lulus

Diuji lewat harness di scratchpad yang mereferensikan DLL hasil build — nol berkas tambahan
masuk ke repository, dan nol database dibutuhkan sebab `Compute` dibuat **fungsi murni**.

| Kelompok | Hasil |
|---|---|
| `AC-186` tiga contoh `LAB-EVD-006` | ✅ 3/3 |
| **Batas tepat** `<` versus `<=` | ✅ 4/4 |
| `AC-191` zona nol versus kosong | ✅ 3/3 |
| `AC-187` penimpaan dan `VAL-113`/`VAL-114` | ✅ 6/6 |

### Ketiga jebakan yang diperingatkan 6k.2 — seluruhnya diuji

> **Batas tepat adalah yang paling berbahaya.** Zona `12` pada rentang `12-15` menghasilkan
> `Intermediate`, **bukan** `Resistant`; zona `15` menghasilkan `Intermediate`, **bukan**
> `Sensitive`. Bila tandanya keliru, sebagian hasil bergeser dari `I` menjadi `R` dan **nol
> galat muncul**. Bukti lapangannya Netilmicin zona `13` pada `12-15`, dilaporkan `I`.

Zona `0` terbukti **dihitung** menjadi `Resistant`, sedangkan ruas kosong menghasilkan `null`.
`ComputedResult` terbukti tetap tersimpan meski ditimpa.

### Berikutnya

`BE-LAB-48` — jalur pengisian hasil Mikrobiologi. **Kini seluruh pendahulunya siap:** tabel
(`BE-LAB-47`), breakpoint (`BE-LAB-60`), dan penghitung (`BE-LAB-61`). Ia yang akan
membuktikan `AC-185`, `AC-111`, dan `AC-112`.

---

## 6r. `BE-LAB-48` SELESAI — halaman hasil Mikrobiologi kini punya jalurnya, 2026-09-21

Dua endpoint: `PUT` dan `GET /{id}/result/microbiology`. **Nol migration** — kolomnya sudah
berdiri pada `BE-LAB-47`. Laporan: [`BE-LAB-48.md`](../task/report/backend/BE-LAB-48.md).

### Lima acceptance criteria terbukti, dan satu di antaranya menutup utang lama

| AC | Hasil |
|---|---|
| `AC-111` | ✅ Kultur steril — `isolates: []` diterima `200` |
| `AC-112` | ✅ Antibiotik ganda ditolak `422`, **keadaan sebelumnya utuh** |
| `AC-113` | ✅ Dua arah: hasil lama tetap terbaca, baris baru ditolak `422` |
| `AC-114` | ✅ `PUT` berulang mengganti, nol menumpuk |
| **`AC-185`** | ✅ **Menutup utang `BE-LAB-60`** |

### `AC-185` — uji paling menentukan pada gelombang ini

Breakpoint diubah `13-17` → `5-8`, lalu hasil lama dibaca ulang:

```text
breakpointLowerMm=13  breakpointUpperMm=17
zoneDiameterMm=10  computedResult=1 (Resistant)  result=1
```

**Tidak berubah.** Bila sistem menghitung ulang dengan rentang baru, zona `10` berada di atas
batas atas `8` dan hasilnya menjadi **`Sensitive`** — kebalikan total dari yang dilaporkan
kepada dokter. Snapshot mencegahnya.

### ⛔ Satu aturan belum dapat ditegakkan

`VAL-118` — bagian isolat harus ditolak pada pemeriksaan yang profilnya menyatakan tidak
memakai set bakteri. `LabProcedureMicrobiologyProfile` adalah **`BE-LAB-62`** dan belum
dibangun, sehingga hari ini jalur ini menerima hasil Mikrobiologi untuk pemeriksaan apa pun.
`VAL-84` juga menunggu data induk batas nilai berbentuk `MicrobiologyStructured`.

### Keadaan slice `S4b`

| Task | Status |
|---|---|
| `BE-LAB-53` tiang kolom dan enum | ✅ |
| `BE-LAB-54` finalize/reopen/consultation | ✅ |
| `BE-LAB-47` tabel isolat dan antibiogram | ✅ |
| `BE-LAB-60` data induk breakpoint | ✅ |
| `BE-LAB-61` penghitung interpretasi | ✅ |
| `BE-LAB-48` jalur pengisian hasil | ✅ |
| `BE-LAB-55`, `56`, `57`, `62`, `63` | 🔲 terbuka |

**Inti `S4b` berdiri.** Yang tersisa: Spesifik Specimen (`55`), aturan kritis (`56`), jejak
koreksi specimen (`57`), profil katalog (`62`), dan pengaturan cetak (`63`).

---

## 6s. `BE-LAB-62` SELESAI — `VAL-118` kini ditegakkan, 2026-09-21

Laporan: [`BE-LAB-62.md`](../task/report/backend/BE-LAB-62.md).

### Kenapa task ini didahulukan

`BE-LAB-48` menutup laporannya dengan `VAL-118` yang **belum dapat ditegakkan**. Menumpuk
aturan yang tidak berlaku adalah cara paling mudah kehilangan jejak mana yang sudah jalan —
dan aturan yang tercatat tetapi tidak berlaku **lebih berbahaya daripada aturan yang belum
ada**, sebab ia terlihat sudah selesai.

`VAL-118` **sengaja ikut disambungkan** ke jalur hasil pada task ini. Tabel yang nol pernah
dibaca tidak menegakkan apa pun.

### Keputusan perilaku: pemeriksaan yang belum diprofilkan tetap diterima

Tabel pemetaan dimulai kosong. Menolak seluruh pengisian sampai kepala instalasi selesai
memetakan berarti halaman hasil **lahir dalam keadaan tidak dapat dipakai**. Yang ditolak
hanya pemeriksaan yang **sudah diprofilkan tegas** sebagai tidak memakai set bakteri — alasan
yang sama dengan jalur jatuh `LAB-DEC-111`.

### `VAL-118` diuji pada empat keadaan

| Keadaan | Hasil |
|---|---|
| Belum diprofilkan, kirim isolat | ✅ `200` |
| Diprofilkan `false`, kirim isolat | ✅ `422` |
| Diprofilkan `false`, **tanpa** isolat | ✅ `200` — hasil tetap boleh disimpan |
| Diubah menjadi `true`, kirim isolat | ✅ `200` |

Index unik **parsial** dan FK `RESTRICT` terverifikasi terhadap database.

### Keadaan slice `S4b`

Tujuh selesai: `53`, `54`, `47`, `60`, `61`, `48`, `62`. **Tersisa tiga:** `BE-LAB-55`
(Spesifik Specimen), `BE-LAB-56` (aturan kritis), `BE-LAB-57` (jejak koreksi specimen), dan
`BE-LAB-63` (pengaturan disiplin dan nomor cetak).

> **`BE-LAB-55` punya penahan yang belum dijawab:** seeder 1.767 baris membutuhkan berkas CSV
> di dalam repository, dan memasukkannya adalah penulisan ke source yang **belum diizinkan
> pemilik modul**.

---

## 6t. `BE-LAB-55` SELESAI — 1.767 baris ter-seed, 2026-09-21

Laporan: [`BE-LAB-55.md`](../task/report/backend/BE-LAB-55.md).

### Penahan `LAB-OPEN-040` dibuka pemilik modul

Berkas dataset masuk ke repository sebagai **CSV tertanam** —
`Seeders/Data/lab-specimen-detail-types.csv`, 1.767 baris, 172 KB, di dalam DLL.

### Hasil seeder

| Jalan ke | Jenis | Rincian | Aktif | Nonaktif |
|---|---:|---:|---:|---:|
| Pertama | 31 | **1.767** | **1.601** | **166** |
| Kedua | 31 | 1.767 | 1.601 | 166 |
| Ketiga | 31 | 1.767 | 1.601 | 166 |

Angkanya cocok persis dengan `LAB-DEC-130`.

### ⭐ Jebakan terbesar yang 6l peringatkan — terbukti tidak terjadi

Baris `SP-122552005` diberi nama Indonesia `Darah arteri`, lalu aplikasi **dimatikan dan
dinyalakan ulang**. Sesudah seeder berjalan untuk ketiga kalinya:

```text
rincian = 1767 | terjemahan = Darah arteri
```

**Bertahan.** Seeder hanya menyisipkan yang kodenya belum ada — ia nol memperbarui baris yang
sudah ada, sehingga pekerjaan penerjemahan kepala instalasi aman.

### Perluasan 7 → 31 aman, dan diperiksa bukan diasumsikan

**GUID ketujuh baris lama dipertahankan**; ketujuhnya punya padanan di antara 31 kelompok,
sehingga `LabSpecimen.SpecimenTypeId` yang sudah menunjuk ketujuhnya nol perlu dipetakan ulang.

### Tujuh endpoint dan empat penyaring terbukti

`untranslatedOnly` turun `1601 → 1600` sesudah satu terjemahan diisi; `includeInactive`
menampilkan 1.767; pencarian menerima **kedua bahasa**; `options` per kelompok memberi **54**
untuk BLOOD dan **434** untuk TISSUE — cocok persis dengan sebaran `LAB-EVD-007`.

Index unik `SnomedCode` memakai **dua pembatas** — `IsDelete = false` **dan**
`SnomedCode IS NOT NULL` — supaya baris lokal kedua yang berkode SNOMED kosong tidak ditolak.

### Keadaan slice `S4b`

Delapan selesai: `53`, `54`, `47`, `60`, `61`, `48`, `62`, `55`. **Tersisa dua:** `BE-LAB-56`
(aturan kritis) dan `BE-LAB-57` (jejak koreksi specimen), ditambah `BE-LAB-63` (pengaturan
disiplin dan nomor cetak).

---

## 6u. `BE-LAB-56` SELESAI — penanda kritis Mikrobiologi hidup, 2026-09-21

Laporan: [`BE-LAB-56.md`](../task/report/backend/BE-LAB-56.md). Penilainya **disambungkan ke
pembacaan hasil** pada task ini — tabel yang nol pernah dibaca tidak menegakkan apa pun.

### Tiga keadaan diuji, dan dua di antaranya terlihat sama

| Keadaan | `criticalRuleAvailable` | `isCritical` |
|---|---|---|
| **Nol aturan** (`AC-166`) | **false** | false |
| Aturan ada, **tidak cocok** (`AC-167`) | **true** | false |
| Aturan ada, **cocok** | true | **true** |

> **Dua baris pertama sama-sama berpenanda mati, dan itu bahayanya.** Tanpa
> `criticalRuleAvailable`, layar bersih terbaca sebagai *"hasil aman"* padahal yang terjadi
> adalah `DR-LAB-002` belum mengisi satu pun baris aturan. Ruas itulah yang membedakannya.

`VAL-106` terbukti: aturan yang ketiga ruas penilainya kosong ditolak `400` — ia berarti
seluruh hasil kritis, dan alarm yang berbunyi terus-menerus berhenti dibaca orang.

Ruas organisme yang **dikosongkan** terbukti berarti "apa saja": aturan *"kuman apa saja ×
Ampicillin × Resistant"* menyalakan penanda pada *Branhamella catarrhalis*.

### Satu keputusan yang tampak bertentangan tetapi tidak

**Sengaja nol index unik** atas kombinasi aturan — berbeda dari breakpoint. Dua aturan
tumpang tindih bukan kesalahan sebab penilaian bersifat **cukup satu cocok**; sedangkan dua
breakpoint atas pasangan yang sama membuat hitungan bergantung baris mana yang terbaca lebih
dulu.

Demikian pula `IsCritical` **dihitung saat dibaca** sedangkan `ComputedResult` **disimpan**:
yang pertama pertanyaan masa kini atas aturan yang boleh berubah, yang kedua fakta masa lalu.

### ⚠ Dua baris uji WAJIB dihapus sebelum dipakai sungguhan

*"Branhamella catarrhalis × Ampicillin × Sensitive"* dan *"kuman apa saja × Ampicillin ×
Resistant"*. Yang kedua **terlalu luas** untuk dibiarkan hidup. Pengisian sesungguhnya milik
`DR-LAB-002` (`LAB-DEC-103` butir 4).

### Keadaan slice `S4b`

Sembilan selesai: `53`, `54`, `47`, `60`, `61`, `48`, `62`, `55`, `56`. **Tersisa dua:**
`BE-LAB-57` (jejak koreksi specimen) dan `BE-LAB-63` (pengaturan disiplin dan nomor cetak).

---

## 6v. `BE-LAB-57` SELESAI — koreksi specimen kini berjejak, 2026-09-21

Laporan: [`BE-LAB-57.md`](../task/report/backend/BE-LAB-57.md).

### `AC-175` terbukti lewat dua cacah, bukan lewat satu

| Cacah | Sebelum sepuluh koreksi | Sesudah |
|---|---|---|
| `LabFieldChangeLog` | 0 | **9** |
| `LabTransitionHistory` | 58 | **58** |

Satu baris `LabTransitionHistory` yang bertambah setelahnya berasal dari `reopen`, bukan dari
koreksi. **Itulah inti `LAB-DEC-112`:** perpindahan keadaan dan perubahan isi adalah dua sumbu,
dan menumpuknya pada satu tabel memaksa `FromStatus`/`ToStatus` diisi nilai palsu setiap kali
sebuah keterangan diperbaiki.

### `AC-170` diuji sebagai satu siklus penuh, bukan satu tolakan

Koreksi → `finalize` → koreksi ditolak `422` → `reopen` → koreksi diterima kembali. Menguji
hanya tolakannya akan meloloskan pintu yang **terkunci selamanya** — padahal `LAB-DEC-097`
menyatakan Final bukan rilis dan karenanya masih boleh dibuka.

### Satu cacat ditemukan oleh pengujiannya sendiri

Kolom `VolumeAmount` bertipe `numeric(12,3)`, sehingga 5 yang tersimpan terbaca kembali sebagai
`5.000`. Dibandingkan apa adanya sebagai teks, **mengirim ulang volume yang sama mencatat
perubahan yang tidak pernah terjadi** — melanggar DoD task ini sendiri. Diperbaiki pada
pembentuk nilainya, bukan dengan pengecualian khusus pada pembandingnya.

Uji ulang: `"Nol ruas yang berubah."`, `ruasBerubah: 0`.

### Dua penyimpangan dari cakupan yang ditulis roadmap

| Ditulis roadmap | Yang dikerjakan | Alasan |
|---|---|---|
| `ApplyCorrectionAsync` pada `LabSpecimenService` | `LabSpecimenCorrectionService` tersendiri | Berkas asalnya sudah lebih dari 2.100 baris; **permukaan controller tetap satu**, kontrak nol berubah |
| Kontrak `r26` bagian 21.4 | `r27` bagian 21.4 | `r26` sudah diamandemen sebelum task ini dikerjakan |

### ⚠ Baris uji tertinggal di dev

Sembilan baris `LabFieldChangeLog`, **termasuk satu yang menyesatkan**: `VolumeAmount 5.000 → 5`
dari build sebelum perbaikan di atas — perubahan itu tidak pernah benar-benar terjadi.

### Keadaan slice `S4b`

Sepuluh selesai: `53`, `54`, `47`, `60`, `61`, `48`, `62`, `55`, `56`, `57`. **Tersisa satu:**
`BE-LAB-63` (pengaturan disiplin dan nomor cetak).

---

## 6w. `BE-LAB-63` SELESAI — gelombang `MVP-7b` tuntas, slice `S4b` belum, 2026-09-22

Laporan: [`BE-LAB-63.md`](../task/report/backend/BE-LAB-63.md).

### `AC-180` terbukti lewat empat pesanan, bukan satu

| `OrderNumber` | Disiplin | `LabReportNumber` |
|---|---|---|
| `LAB-RSMMC-000010` | Mikrobiologi | **`26-0001`** |
| `LAB-RSMMC-000011` | Mikrobiologi | **`26-0002`** |
| `LAB-RSMMC-000012` | Patologi Anatomi | **`26-0001`** |
| `LAB-RSMMC-000013` | Patologi Klinik | **`26-0001`** |

Satu pesanan saja hanya membuktikan kolomnya terisi. **Empat membuktikan penghitungnya memang
terpisah:** `26-0001` muncul tiga kali, sekali per disiplin, sementara `OrderNumber` tetap
berderet global. `LAB-DEC-072` utuh — nol satu pun dibongkar menjadi format cetak.

### `AC-182` dibuktikan dengan sidik jari, bukan dengan pengamatan

Nama konsultan Mikrobiologi diubah, lalu dua tabel dibandingkan sebelum dan sesudah:

| Yang diperiksa | Hasil |
|---|---|
| `LabDisciplineSetting` | **berubah** ✅ |
| `SysAccessPolicy` md5 | **identik** ✅ |
| `MstDoctor` md5, 17 baris | **identik** ✅ |

Mengamati bahwa "sepertinya tidak ada yang berubah" bukan bukti. Sidik jari seluruh baris
adalah bukti.

### Pengujian yang paling penting justru bukan salah satu AC

Sesudah nama diubah manual, aplikasi **dimatikan lalu dinyalakan ulang**, dan nama hasil
suntingan **bertahan**. Seeder yang menyegarkan isinya setiap aplikasi menyala akan
mengembalikan nama pejabat lama pada setiap penempatan ulang — pada dokumen yang dipegang
pasien.

### Satu penambahan di luar cakupan roadmap, dan alasannya

Roadmap berhenti pada tabel, kolom, layanan, dan controller. Alokasinya **ikut disambungkan ke
kedua jalur pembuatan pesanan**, sebab `AC-180` menuntut satu pesanan benar-benar memiliki dua
nomor — dan itu mustahil dibuktikan oleh kolom yang nol pernah diisi siapa pun.

### ⚠ Satu batas diketahui diangkat, bukan ditutup diam-diam

**`LAB-OPEN-043`.** Ketiga disiplin memakai bentuk nomor yang berbeda — `26-1129`, `26.0919`,
dan `25039254` — sedangkan `r27` bagian 22.7 hanya menyetujui satu ruas awalan, yang tidak
dapat menyatakan pemisah maupun lebar. Yang dibangun cocok dengan Mikrobiologi dan **tidak**
dengan dua lainnya. Nol memblokir `S4b`; memblokir cetakan dua disiplin lain ketika layarnya
dibangun.

### ⚠ Baris uji tertinggal di dev

Empat pesanan `LAB-RSMMC-000010`..`000013` pada encounter `d6fdf9f0-…`. Pengaturan disiplin
sudah dikembalikan ke nilai `LAB-EVD-005`.

### Keadaan slice `S4b` — dan satu koreksi atas pernyataan yang keliru

**Gelombang `MVP-7b` (bagian 6k) tuntas:** keempat tasknya — `60`, `61`, `62`, `63` — selesai.

**Tetapi slice `S4b` BELUM selesai, dan pernyataan pertama bagian ini sempat mengatakan
sebaliknya.** Gelombang `MVP-7` (bagian 6j) berisi **tujuh** task, dan dua di antaranya masih
terbuka:

| Task | Keadaan |
|---|---|
| `BE-LAB-58` — ruas turunan pada jalur baca hasil | 🔲 **kini SIAP** — kedua pendahulunya (`BE-LAB-54`, `BE-LAB-56`) selesai |
| `BE-LAB-59` — pilihan dokter konfirmator | 🔲 **SIAP**, bebas pendahulu sejak awal |

Selesai sejauh ini: `53`, `54`, `47`, `55`, `56`, `57`, `60`, `61`, `48`, `62`, `63` —
**sebelas task, tetapi bukan sebelas dari sebelas.** Menghitung hanya gelombang terakhir lalu
menyebut slice-nya tuntas adalah cara paling mudah kehilangan dua task yang justru menyuplai
layar hasil.

Sesudah keduanya, sisa `S4b` milik frontend (`FE-LAB-30`..`FE-LAB-33`) dan penahan di luar
modul — `DEC-LAB-011` untuk `S4d`, `LAB-OPEN-029`, `LAB-OPEN-039`, `LAB-OPEN-041`,
`LAB-OPEN-042`, `LAB-OPEN-043`, serta `LAB-COORD-011`..`014`.

---

## 6x. `BE-LAB-59` SELESAI — dan tiga kerusakan merge ditemukan di jalannya, 2026-09-22

Laporan: [`BE-LAB-59.md`](../task/report/backend/BE-LAB-59.md). **Nol tabel baru, nol
migration** — rantai `TrxOnCallAssignment` → `WorkforceProfileId` → `MstDoctor` memang sudah
lengkap, persis seperti temuan `LAB-DEC-111`.

### Keadaan yang pasti terjadi lebih dulu terbukti pada keadaan sesungguhnya

`TrxOnCallAssignment` benar-benar **nol baris** saat `AC-174` diuji — bukan dikosongkan untuk
pengujian. Itulah yang diramalkan `LAB-DEC-111`, dan jalur jatuhnya menyala: seluruh dokter
aktif tampil beserta nomor WhatsApp dan keterangan bahwa jadwal jaga belum tersedia.

`AC-173` dibuktikan sesudahnya dengan satu penugasan aktif yang disisipkan atas izin pemilik
modul: **tepat satu** dokter tampil, dan jalur jatuh **padam sendiri**.

### Dua pembuktian yang tidak diminta AC mana pun, tetapi tanpanya slice ini rapuh

| Yang diuji | Kenapa perlu |
|---|---|
| Jendela jaga digeser ke **masa lalu** | Menguji hanya "ada baris" akan meloloskan resolver yang **mengabaikan jam**. Digeser lewat, `onDutyScheduleAvailable` kembali `false` |
| `attendingDoctor` pada kunjungan **berdokter** | Seluruh pemeriksaan yang ada bernaung pada kunjungan tanpa dokter, sehingga ruas ini selalu kosong — **terlihat sama** dengan ruas yang tidak pernah bekerja |

Pada pembuktian kedua, satu respons memuat `dr. Rendy Pangalila` sebagai DPJP dan
`dr. Nabila Rahmawati` sebagai dokter jaga: **dua dokter berbeda dari dua sumber berbeda**,
persis *"dua cara memilih, bukan dua jabatan"*.

### ⚠ Merge 4ba789b2 meninggalkan HEAD tidak dapat dibuild maupun dinyalakan

Ditemukan berurutan saat mencoba menguji task ini, dan **ketiganya bukan berasal dari task
ini**:

| # | Kerusakan | Perbaikan |
|---|---|---|
| 1 | `Program.cs` memanggil `LabDummyDataSeeder` yang berkasnya **nol ada pada kedua sisi merge** | Pemanggilnya dicabut ulang |
| 2 | Blok DI Billing/Finance cabang integrasi **nol pernah dipanggil** — aplikasi gagal pada validasi DI, bukan saat dibuild | `AddBillingManagement()` disambungkan |
| 3 | **Foreign key `LabOrder.ExaminerDoctorId` → `MstDoctor` hilang** dari konfigurasi | Dipulihkan beserta index-nya |

> **Yang ketiga hampir lolos, dan itu bagian yang perlu diingat.** Ia menampakkan diri sebagai
> `PendingModelChangesWarning`. Membangkitkan migration dari drift itu — langkah yang paling
> wajar diambil — akan **MENGHAPUS foreign key-nya dari database**, mencabut integritas
> referensial atas dokter pemeriksa tanpa seorang pun memutuskannya.

**Satu kerusakan sengaja dibiarkan:** `ApplicationDbContextModelSnapshot` terbawa dari sisi
`yoga` dan nol memuat perubahan model 21 migration cabang lain, sehingga setiap
`database update` tanpa target eksplisit menolak jalan dengan drift setebal 182 KB. Ke-21
migration diterapkan dengan menyebut target secara tegas. Menyegarkan snapshot menyentuh model
seluruh modul — **milik yang melakukan merge, bukan milik task ini.**

### Keadaan slice `S4b`

Dua belas selesai: `53`, `54`, `47`, `55`, `56`, `57`, `59`, `60`, `61`, `48`, `62`, `63`.
**Tersisa satu task backend:** `BE-LAB-58` (ruas turunan pada jalur baca hasil), yang kini
bebas pendahulu dan cakupannya sudah bertambah oleh `r27` bagian 22.3.

---

## 6y. `BE-LAB-58` SELESAI — backend slice `S4b` TUNTAS, 2026-09-22

Laporan: [`BE-LAB-58.md`](../task/report/backend/BE-LAB-58.md). **Nol tabel, nol kolom, nol
migration** — seluruh sumber ruas turunan sudah berdiri lebih dulu.

### Cakupan roadmap ternyata salah di dua arah sekaligus

| Arah | Kenyataan |
|---|---|
| **Terlalu banyak** | Lima dari delapan ruas `r26` 21.3 **sudah berdiri**, dibangun `BE-LAB-48`, `61`, `62` sebagai bagian pekerjaannya sendiri |
| **Terlalu sedikit** | `r27` bagian 22.3 menambah **sembilan ruas lagi** sesudah roadmap ditulis |

Keduanya ditulis apa adanya di laporan, bukan dirapikan menjadi "sesuai rencana".

### `AC-157` dan `AC-168`: sembilan nilai palsu dikirim, nol diterima

Satu `PUT` memuat `effectiveAt` 1999, `analystName` *"dr. Palsu Sekali"*, `reopenCount` 999,
`isFinalized` true, `labReportNumber` 99-9999, dan `authorizingOfficerName`
*"dr. Pengesah Palsu"*. Permintaannya **berhasil `200`** — dan pembacaan ulang mengembalikan
**kesembilan nilai aslinya**.

Berhasil, bukan ditolak, memang yang diminta: *"dikirim pada request pun diabaikan"*.
Bentuknya ditegakkan pada DTO, yang nol memuat satu pun ruas tersebut.

### `AC-181`: tiga tanggal, dan ketiganya berbeda

Satu pemeriksaan dibawa melewati siklus penuh — collect → receive → koreksi waktu terima →
isi hasil → finalize:

| Ruas | Nilai |
|---|---|
| `effectiveAt` | `04:40:41` — pengambilan |
| `printReceivedAt` | `04:40:48` — penerimaan fisik |
| `issuedAt` = `printCompletedAt` | `04:40:49` — `FinalizedAt` |

**`effectiveAt` ≠ `printReceivedAt` adalah inti `LAB-DEC-118`.** Menyamakannya membuat bahan
yang diambil Senin dan diterima Rabu tercatat efektif hari Rabu. Nilai berbeda pada pembacaan
nyata itulah buktinya — bukan komentar di kode.

### Footer terbukti per disiplin, bukan tetapan

Pesanan Patologi Klinik menjawab `Konsultan` / `Prof.Dr.Riadi Wirawan SpPK(K)` tanpa kalimat
baku; pesanan Mikrobiologi menjawab `Konsultan Mikrobiologi Klinik` /
`Usman Chatib Warsa, PhD, SpMK-K, Prof. dr.` beserta kalimat bakunya. Satu ruas yang selalu
bernilai sama nol membuktikan pencariannya bekerja.

### ⚠ `AC-183` TIDAK ditandai tertutup

`authorizingOfficerName` dan `validatedByName` tetap kosong **bahkan sesudah `finalize`
berhasil** — dan itu memang yang diminta `LAB-DEC-120`. Tetapi sisi positifnya, nama perilis
benar-benar muncul, **nol dapat diuji sampai `S4d` dibuka `DEC-LAB-011`**.

### Keadaan slice `S4b`

**Tiga belas dari tiga belas task backend selesai:** `47`, `48`, `53`, `54`, `55`, `56`, `57`,
`58`, `59`, `60`, `61`, `62`, `63`. **Backend `S4b` tuntas.**

Yang tersisa pada slice ini seluruhnya di luar backend: `FE-LAB-30`..`FE-LAB-34`, dan penahan
`DEC-LAB-011` (`S4d`), `LAB-OPEN-029`, `LAB-OPEN-039`, `LAB-OPEN-041`, `LAB-OPEN-042`,
`LAB-OPEN-043`, serta `LAB-COORD-011`..`014`.

---

## 6z. `BE-LAB-49` SELESAI DENGAN TEMUAN, dan audit kesiapan memberi `NOT_READY` — 2026-09-22

Laporan: [`BE-LAB-49.md`](../task/report/backend/BE-LAB-49.md).
Audit: [`readiness-report.md`](../testing/readiness-report.md).

### Task ini ditemukan oleh audit, bukan oleh perencanaan

Bagian 6y menyebut *"tiga belas dari tiga belas selesai"* dan **nol memuat `BE-LAB-49`** — ia
hidup di gelombang `MVP-6c`, berdependency `BE-LAB-47` dan `BE-LAB-48` yang baru selesai
2026-09-21.

Roadmap sudah memperingatkan hal ini pada task-nya sendiri: pembuktian dipisahkan **justru
supaya tidak ikut tertelan anggapan _"migration sudah jalan, berarti beres"_**. Ia lalu
tertelan anggapan yang berbeda — perhitungan gelombang yang tidak memuatnya.

### `AC-115` punya dua bagian, dan keduanya berbeda nasib

| Bagian | Hasil |
|---|---|
| Hapus baris kepekaan → pilih **antibiotik yang sama** lagi → berhasil | ✅ **TERBUKTI** `200`, baris baru zona 14 → `Intermediate` |
| Baris lama **tetap ada** bertanda `IsDelete = true` | ⛔ **TERBANTAH** — lenyap fisik, `0` baris bertanda terhapus |

Outcome yang diminta task ini terbukti. Yang terbantah adalah **mekanisme yang diasumsikan**
menghasilkannya.

### `LAB-CONFLICT-011` — komentar index menyatakan premis yang kodenya bantah

`LabIsolateSusceptibilityConfiguration` menulis *"penghapusan berupa penandaan (IsDelete)"*,
sedangkan `LabMicrobiologyResultService` memakai `RemoveRange`/`Remove` dan **nol tempat di
codebase** mengubah `EntityState.Deleted` menjadi penandaan. Filter parsial pada index itu
karena itu **nol pernah teruji**.

Modul ini memang memakai dua gaya hapus dan keduanya disengaja — penandaan untuk data induk,
hapus fisik untuk koleksi anak yang diganti utuh. **Yang salah bukan kodenya, melainkan
komentar index beserta `AC-115` — atau sebaliknya.** Keputusannya milik pemilik modul; task
verifikasi nol berwenang memilih.

### ⚠ Audit kesiapan: `NOT_READY`

Tiga blocker, dan **nol di antaranya soal mutu kode backend**:

| # | Blocker |
|---|---|
| B1 | **Nol hak akses diberikan** untuk lima controller baru — `SysAccessPolicy` mencatat `0` kebijakan diizinkan bagi `LabDisciplineSetting`, `LabMicrobiologyCriticalRule`, `LabProcedureMicrobiologyProfile`, `LabSpecimenDetailType`, `LabSusceptibilityBreakpoint`. Seluruh pengujian memakai `superadmin`, sehingga ini nol pernah menampakkan diri |
| B2 | **Nol layar** — penelusuran frontend atas delapan penanda endpoint baru menemukan nol berkas |
| B3 | **Data induk praktis kosong** — organisme 2, antibiotik 2, breakpoint 1, profil 1, aturan kritis 2, dan **seluruhnya baris uji** |

**B1 memblokir B3:** kepala instalasi dan `DR-LAB-002` nol dapat mengisi satu baris pun sebelum
hak aksesnya ada.

### Satu laporan sebelumnya dikoreksi

Bagian 6x menyebut snapshot EF rusak sehingga `database update` menolak jalan. **Itu tidak
lagi benar.** `has-pending-model-changes` bersih, `database update` menyatakan database sudah
mutakhir, dan snapshot sama dengan commit. Pemulihan foreign key `ExaminerDoctorId` menutup
drift itu; angka 182 KB yang sempat disebut diukur terhadap snapshot yang sudah lebih dulu
ditulis ulang oleh siklus `migrations add`/`remove` itu sendiri.

### Keadaan slice `S4b`

**Empat belas task backend selesai** — `47`, `48`, `49`, `53`..`63`. Backend tuntas, **slice
tidak**. Jalan menuju `READY` ada pada bagian 7 laporan audit.

---

## 6aa. `LAB-CONFLICT-011` dan `LAB-OPEN-043` DITUTUP pemilik modul — 2026-09-22

Keduanya diputuskan pada hari yang sama, dan **keduanya memilih rekomendasi**.

### `LAB-CONFLICT-011` → jalan **B**: dokumennya yang salah, bukan kodenya

`AC-115` dipersempit menjadi *"pilih ulang antibiotik yang sama berhasil"*; klausa *"baris lama
tetap ada bertanda `IsDelete = true`"* **dicabut**. Komentar index diperbaiki agar menyatakan
kebenarannya: **filternya jaring pengaman, bukan kebutuhan** — hapus pada tabel ini memang
fisik, dan `BE-LAB-49` sudah membuktikannya.

**Filter parsialnya TETAP dipertahankan.** Bila gaya hapus tabel ini kelak berubah menjadi
penandaan, index penuh akan mulai menolak antibiotik yang sama dipilih ulang — dan
kegagalannya muncul di tangan analis, bukan di pipeline.

Jalan A ditolak karena menyimpan generasi baris mati membuat **dua tempat menjawab pertanyaan
riwayat**; `LAB-DEC-080` dan `LAB-DEC-112` sudah menolak pola itu dua kali, dan jejak
perubahan sudah punya rumahnya sendiri di `LabFieldChangeLog`.

### `LAB-OPEN-043` → jalan **A**: dua kolom, bukan satu template

`LAB-API-v1` `r29` bagian 24, `approved` hari yang sama, **aditif penuh**.
Migration `20260922064824_AddLabReportNumberShape`.

| Disiplin | Pemisah | Lebar | Nomor nyata yang dialokasikan |
|---|---|---|---|
| Mikrobiologi | `-` | 4 | **`26-0004`** |
| Patologi Anatomi | `.` | 4 | **`26.0001`** |
| Patologi Klinik | **kosong** | **6** | **`26000001`** |

Ketiganya cocok dengan `LAB-EVD-005`. Sebelumnya ketiganya dipaksa `-` dan empat digit.

**`null` dan teks kosong sengaja dibedakan** — "tanpa pemisah" adalah jawaban yang sah bagi
Patologi Klinik, bukan pertanyaan yang belum dijawab. `LabDisciplineSettingService` karena itu
**tidak** menormalkan ruas ini menjadi `null` seperti ruas teks lainnya.

### ⚠ Satu akibat yang ditemukan pengujiannya sendiri

**Mengubah bentuk nomor MENGULANG penghitung dari satu.** Nomor urut dicari lewat pencocokan
awalan tetap; mengubah pemisah mengubah awalan itu, sehingga nomor lama nol ditemukan.
Terbukti: Patologi Anatomi yang sudah punya `26-0001` memperoleh **`26.0001`**, bukan `26.0002`.

Index unik tetap menjaga nol ada dua lembar bernomor sama, tetapi **urutannya patah** dan itu
terbaca siapa pun yang mengarsipkan lembar per nomor. **Anjuran: ubah bentuk nomor hanya pada
pergantian tahun.** Ditulis pada kontrak bagian 24.5, bukan hanya di sini.

### Migration ikut mengisi sekali jalan, dan itu disengaja

Tanpa itu, ketiga baris yang sudah ada memakai bawaan `-` dan 4 digit — benar bagi Mikrobiologi,
**salah bagi dua lainnya** — dan seeder **nol akan memperbaikinya**, sebab ia hanya menyisipkan.
Pengisian ini **bukan** pelanggaran prinsip tersebut: kedua kolomnya baru lahir pada migration
yang sama, sehingga nol mungkin ada manusia yang pernah menyetelnya. Syarat
`ReportNumberSeparator IS NULL` ditulis agar ia tetap aman pada database yang sudah disetel
lebih dulu.

---

## 6ab. Sapuan status seluruh task backend — 2026-09-22

Dijalankan atas permintaan pemilik modul: *"ada task yang tertinggal di BE, cek apalagi"*.

### Delapan blok status ternyata stale, bukan tiga

Bagian 6z sempat menyebut **tiga** blok stale (`BE-LAB-45`, `47`, `48`). Sapuan menyeluruh
menemukan **delapan**, dan kelima tambahannya luput karena perbaikan sebelumnya hanya
menyisir gelombang `MVP-6` — **kesalahan yang persis sama dengan yang membuat `BE-LAB-49`
terlewat**: menyisir sebagian lalu menyimpulkan keseluruhan.

| Task | Tertulis | Sebenarnya |
|---|---|---|
| `BE-LAB-22` | `SELESAI SEBAGIAN` sejak 2026-09-15 | **Ditutup penuh 2026-09-17** oleh `BE-LAB-37`; `VAL-59` menyala, `AC-66` penuh |
| `BE-LAB-53` | `SIAP DIKERJAKAN` | ✅ bagian 6m |
| `BE-LAB-54` | `MENUNGGU PENDAHULU` | ✅ bagian 6n |
| `BE-LAB-55` | `MENUNGGU PENDAHULU` | ✅ bagian 6t |
| `BE-LAB-56` | `MENUNGGU PENDAHULU` | ✅ bagian 6u |
| `BE-LAB-60` | `MENUNGGU PENDAHULU` | ✅ bagian 6p |
| `BE-LAB-61` | `MENUNGGU PENDAHULU` | ✅ bagian 6q |
| `BE-LAB-62` | `MENUNGGU PENDAHULU` | ✅ bagian 6s |

Seluruh penyelesaiannya **sudah tercatat** pada bagian naratif masing-masing; yang tertinggal
hanya blok status di tabel task. Pembaca yang membuka tabel — bukan narasi — akan mengambil
pekerjaan yang sudah selesai. Kedelapannya kini diperbaiki dan **masing-masing bertanda kapan
diperbaiki**, supaya jejaknya tidak hilang.

### Nomor yang bolong sudah ditelusuri, dan bukan lubang

| Task | Keadaan |
|---|---|
| `BE-LAB-23`, `39`, `43` | ✅ selesai, berlaporan sendiri |
| `BE-LAB-40`, `42` | ✅ selesai — **dilaporkan bersama di dalam `BE-LAB-39.md`**, ditandai ✅ pada traceability. Nol laporan terpisah, dan itu disengaja |

### Yang benar-benar masih terbuka: dua, dan keduanya di luar `S4b`

| Task | Status | Penahan |
|---|---|---|
| `BE-LAB-41` | ⛔ `TERTAHAN` | Penyimpanan pengiriman hasil ke pasien — milik `S5`/`S6` |
| ~~`BE-LAB-46`~~ | ~~🧊 `DIBEKUKAN` 2026-09-18~~ | ~~Jalur pengisian hasil Patologi Anatomi — milik `S4e`, dibekukan rekonsiliasi bukti putaran 4~~ |

`BE-LAB-45` berstatus `DILEBUR`, bukan terbuka.

> **Koreksi 2026-09-23 — baris `BE-LAB-46` di atas KELIRU, dan sebabnya layak dibaca.** Ia nol
> dibekukan; ia **dibatalkan** 2026-09-18 dan digantikan `BE-LAB-50`/`51`/`52`, sebagaimana sudah
> tertulis pada bagian 6i.6b sejak hari itu. Sapuan ini membaca **blok task 6i.3** yang tertinggal
> `DIBEKUKAN`, lalu menyimpulkan dari blok itu.
>
> **Ini persis kelas kesalahan yang sapuan ini sendiri dibuat untuk menutupnya** — bagian atas
> halaman ini menulis *"Pembaca yang membuka tabel — bukan narasi — akan mengambil pekerjaan yang
> sudah selesai"*, lalu sapuan itu sendiri jatuh ke dalamnya pada baris terakhirnya. Kali ini
> yang tertinggal bukan delapan blok status, melainkan **satu blok yang dibaca sapuan sebagai
> sumber**. Blok 6i.3 dikoreksi 2026-09-23.
>
> **Yang benar-benar masih terbuka per 2026-09-23 karena itu satu, bukan dua:** `BE-LAB-41`.

**Kesimpulan: nol task backend `S4b` yang tertinggal.** Tujuh belas blok task kini seluruhnya
`SELESAI` kecuali yang di atas, dan mereka memang bukan milik slice ini.

---

## 6ac. `BE-LAB-64` SELESAI — permukaan baseline dua data induk Mikrobiologi, 2026-09-22

Dikerjakan atas keputusan pemilik modul **"A. Lengkapi backend dahulu"**, diambil ketika
`FE-LAB-34` hendak dimulai dan ternyata nol dapat dibangun sesuai standar.

### 6ac.1 Bagaimana selisihnya ditemukan

`FE-LAB-34` membangun tiga layar data induk Mikrobiologi. Standar frontend
`rules/frontend/master-data-feature-standard.md` menuntut setiap layar data induk memuat kartu
ringkasan, penyaring yang bentuknya **dibaca dari server**, dan sakelar aktif per baris —
ketiganya bersandar pada `GET /summary`, `GET /filters/metadata`, dan `PATCH /{id}/status`.

Nol satu pun dari ketiganya ada.

| Grup | Dibangun | Dituntut standar |
|---|---|---|
| `lab-susceptibility-breakpoints` | 5 | 9 |
| `lab-procedure-microbiology-profiles` | 5 | 9 |
| `lab-discipline-settings` | 4 | 4 — **varian sah**, lihat 6ac.4 |

### 6ac.2 Ini kelalaian pengerjaan `BE-LAB-60` dan `BE-LAB-62`, bukan temuan pada pekerjaan orang lain

Kedua task itu dibangun **ke kontrak `r27`** dan berhenti di situ. `r27` menyebut lima endpoint,
dan lima endpoint itulah yang dibuat. `rules/backend/master-data-endpoint-standard.md`
**nol dibaca** saat keduanya dikerjakan — padahal standar itulah yang menentukan berapa
endpoint yang wajib ada, dan kontrak hanya mencatat hasilnya.

Akibatnya selisih ini melewati dua task, satu audit kesiapan, dan sapuan status bagian `6ab`
tanpa terlihat. **Bagian `6ab` menyimpulkan "nol task backend `S4b` yang tertinggal", dan itu
tetap benar** — tidak ada task yang tertinggal. Yang tertinggal adalah permukaan yang nol
pernah dijadikan task oleh siapa pun. Sapuan yang menyisir daftar task nol akan menemukannya;
yang menemukannya adalah upaya membangun layar di atasnya.

### 6ac.3 Yang dikerjakan

| Berkas | Perubahan |
|---|---|
| `DTOs/LabSusceptibilityBreakpointDtos.cs` | `SummaryResponse`, `OptionResponse`, `StatusRequest` |
| `DTOs/LabFilterAndSummaryDtos.cs` | Empat DTO profil dan satu metadata breakpoint |
| `Services/LabFilterMetadataFactory.cs` | Dua pabrik metadata baru |
| `Services/LabSusceptibilityBreakpointService.cs` | `GetSummaryAsync`, `GetOptionsAsync`, `SetStatusAsync` |
| `Services/LabProcedureMicrobiologyProfileService.cs` | Ketiganya, sama |
| `Controllers/LabSusceptibilityBreakpointController.cs` | Empat endpoint; 5 → **9** |
| `Controllers/LabProcedureMicrobiologyProfileController.cs` | Empat endpoint; 5 → **9** |

Nol migration, nol kolom, nol permission baru.

### 6ac.4 `lab-discipline-settings` sengaja TIDAK disentuh

`rules/backend/master-data-endpoint-standard.md` menyebut varian sah **"master data pengaturan
tunggal"**: entity yang hanya memuat satu baris konfigurasi cukup `GET /` dan `PUT /{id}`,
sebab *"metadata, summary, options, dan delete tidak berlaku karena tidak ada koleksi data"*.

`LabDisciplineSetting` memuat **tiga baris tetap**, satu per disiplin, yang nol pernah
bertambah maupun berkurang. Menambahkan `summary` di atasnya berarti melaporkan "3 dari 3
aktif" selamanya, dan `DELETE` di atasnya berarti membuka jalan menghapus disiplin yang
dipakai penghitung nomor cetak `r29`.

### 6ac.5 Satu cacat pendaftaran hak akses ikut ditutup

`AccessMenuSeeder` memakai kunci **`(controller, ActionName)`** — satu baris `SysActionAccess`
per nama aksi, bukan per endpoint. Kedua controller sudah memuat dua method bernama `"Read"`
dengan `DisplayName`, `Description`, dan `SortOrder` **berbeda**, sehingga baris yang tersimpan
bergantung pada urutan refleksi menemukan method-nya.

Empat endpoint baru menaikkan taruhannya dari dua menjadi **lima** pesaing untuk satu baris
`Read`. Seluruh atribut `Read` dan `Update` pada kedua controller karena itu diseragamkan,
mengikuti `LabOrganismController` dan `LabAntibioticController` yang memang sudah menuliskan
`DisplayName` dan `SortOrder` identik untuk nama aksi yang sama.

Dibuktikan atas database: kedua controller kini memiliki **tepat empat** baris
`SysActionAccess` — `Read`, `Create`, `Update`, `Delete` — dengan `DisplayName` dan `SortOrder`
yang nol lagi bergantung urutan.

> `RoutePath` pada baris `Read` menunjuk `/options`, yakni method yang terakhir ditemukan.
> **Itu perilaku repo yang sudah ada, bukan cacat baru**: baris `Read` milik `LabOrganism` dan
> `LabAntibiotic` menunjuk `/options` dengan cara yang sama persis. Kolom itu keterangan pada
> layar Akses Role; yang menjaga gerbang adalah `[AccessPermission]`, dan ia berkunci pada
> `(resource, action)`.

### 6ac.6 Verifikasi

| Perintah | Hasil |
|---|---|
| `dotnet build -p:RunAnalyzers=False` | **0 error** |
| Kedelapan endpoint baru lewat HTTP | **`200`** |
| Kelima endpoint lama kedua grup | **`200`** — sekaligus mengoreksi status `r27` 22.5 |
| `PATCH` → `false` lalu `true` | Ringkasan dan `options` bergerak sesuai, data dev **pulih seperti semula** |
| `PATCH` penunjuk asing | **`404`** |
| Baris `SysActionAccess` sesudah seeder | **4 per controller**, deterministik |

Bukti lengkap: kontrak bagian **25.6**, dan [`BE-LAB-64.md`](../task/report/backend/BE-LAB-64.md).

### 6ac.7 Akibatnya bagi `FE-LAB-34`

**Penahannya hilang.** Ketiga layar kini berdiri di atas sembilan endpoint penuh dan dapat
dibangun persis sesuai `master-data-feature-standard.md`, tanpa satu pun permukaan yang
dipalsukan di sisi layar.

### 6ac.8 Status

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 |
| Kontrak | `LAB-API-v1` **`r30`** — `approved` 2026-09-22 |
| Sifat | Aditif; nol migration, nol permission baru |
| Batas diketahui | Nol |

---

## 6ad. `BE-LAB-65` SELESAI — dan sapuan menyeluruh menemukan gapnya SISTEMIK, 2026-09-22

Dikerjakan sebagai prasyarat `FE-LAB-24`, mengikuti keputusan pemilik modul yang sama dengan
`BE-LAB-64`: **lengkapi backend dahulu, baru bangun layarnya.**

### 6ad.1 Kali ini disapu SELURUHNYA, bukan ditambal saat tersandung

`BE-LAB-64` menutup dua controller karena `FE-LAB-34` tersandung padanya. Alih-alih menunggu
task berikutnya tersandung lagi, **kedua puluh dua controller Laboratorium diperiksa sekaligus**
terhadap baseline sembilan endpoint.

Gapnya ternyata **sistemik**:

| Grup | Http | Kurang | Menahan |
|---|---|---|---|
| `LabOrganism` | 4 | metadata, summary, `GET /{id}`, `PATCH` | **`FE-LAB-24`** — ditutup di sini |
| `LabAntibiotic` | 4 | keempatnya | **`FE-LAB-24`** — ditutup di sini |
| `LabPathologyCategory` | 6 | keempatnya | `FE-LAB-27` — **masih terbuka** |
| `LabPathologyParameter` | 4 | keempatnya | `FE-LAB-27` — **masih terbuka** |
| `LabProcedurePathologyCategory` | 4 | kelimanya | `FE-LAB-27` — **masih terbuka** |
| `LabDisciplineSetting` | 4 | — | Varian sah "pengaturan tunggal" |

**Ketiga grup Patologi Anatomi sengaja nol disentuh** — mereka milik `FE-LAB-27`, dan
mengerjakannya di sini berarti dua task dalam satu pemanggilan. Gapnya **dicatat**, bukan
ditambal diam-diam, supaya `FE-LAB-27` nol tersandung pada hal yang sudah diketahui.

### 6ad.2 `GET /{id}` — kelas kesalahan yang sudah pernah dibayar modul ini

Tanpa jalur detail, formulir ubah yang dibuka lewat tautan langsung atau sesudah halaman
disegarkan nol punya cara memuat barisnya, dan **gagalnya diam** — layarnya sekadar tampak
kosong. `r6` menutup persis kelas ini sesudah `FE-LAB-03` diam-diam gagal di luar halaman
daftar. Roadmap frontend revision 33 sudah menuliskannya sebagai peringatan bagi `FE-LAB-27`.

### 6ad.3 Satu kolom yang nol punya jalan diisi

`LabAntibiotic.DiscContentUg` sudah ada di tabel sejak `BE-LAB-60`, tetapi **nol satu pun DTO
membawanya**. Akibatnya `missingDiscContent` — angka yang baru dibangun `BE-LAB-64` sehari
sebelumnya — melaporkan pekerjaan yang tersisa **tanpa menyediakan jalan mengerjakannya**.

Ruasnya dibuka pada respons, create, dan update antibiotik. Dibuktikan menutup lingkarnya:
menyetel `discContentUg` menjadi `10` menurunkan `missingDiscContent` dari `1` menjadi `0` pada
**kedua** ringkasan, dan mengisi kolom `UG` pada daftar breakpoint.

### 6ad.4 `DELETE` tetap nol disediakan

`r24` 19.4 menolaknya atas alasan klinis: isolat yang sudah tercatat menunjuk ke baris ini.
`AC-117` menuntut layarnya nol menampilkan tombol Hapus. Kedua grup berhenti di **delapan**
endpoint, dan `filters/metadata` menyatakannya lewat `isDeletable: false` — supaya layar
membacanya alih-alih menyimpulkan dari ada-tidaknya endpoint.

Dibuktikan pada database: **3 baris `SysActionAccess` per controller** — `Read`, `Create`,
`Update` — dan **nol baris `Delete`**.

### 6ad.5 Dua cacat ditemukan saat menguji, dan diperbaiki

**`withBreakpoint` membantah dirinya sendiri.** Versi pertama menghitung breakpoint aktif tanpa
memeriksa apakah organismenya sendiri masih aktif, sehingga ringkasannya berbunyi *"nol organisme
aktif, tetapi satu tercakup"*. Kini kedua syarat diperiksa.

**Pesan jawaban `PATCH` berbahasa Inggris** — *"Lab Organism dinonaktifkan."*, nama teknis
controller. Diganti menjadi *"Organisme dinonaktifkan."*

### 6ad.6 Verifikasi

| Yang diuji | Hasil |
|---|---|
| `dotnet build -p:RunAnalyzers=False` | **0 error** |
| Kedelapan endpoint baru | `200` |
| Keempat endpoint lama kedua grup | `200` — sekaligus mengoreksi status `r24` 19.4 |
| `GET /{id}` dan `PATCH` penunjuk asing | `404` |
| `missingDiscContent` sesudah `discContentUg` diisi | 1 → **0** pada **kedua** ringkasan |
| `PATCH` → `false`: `options` / `GET /` | `0` / `1` — `VAL-85` dan `AC-118` tegak bersamaan |
| Data dev sesudah seluruh uji | **Pulih seperti semula** |

Bukti lengkap: kontrak bagian **26.6**, dan [`BE-LAB-65.md`](../task/report/backend/BE-LAB-65.md).

### 6ad.7 Status

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 |
| Kontrak | `LAB-API-v1` **`r31`** — `approved` 2026-09-22 |
| Sifat | Aditif; nol migration, nol permission baru |
| Batas diketahui | Nol pada cakupannya. **Tiga grup Patologi Anatomi tetap kurang** — `FE-LAB-27`, bagian 6ad.1. **Ditindaklanjuti `BE-LAB-66`**, bagian 6ae |

---

## 6ae. `BE-LAB-66` DIBUKA — permukaan baseline tiga data induk Patologi Anatomi, 2026-09-23

Dibuka atas instruksi pemilik modul, mengikuti keputusan yang sama yang melahirkan `BE-LAB-64`
dan `BE-LAB-65`: **lengkapi backend dahulu, baru bangun layarnya.**

**Ia menutup selisih yang sudah dicatat, bukan yang baru ditemukan.** `BE-LAB-65` bagian 6ad.1
menyapu kedua puluh dua controller Laboratorium terhadap baseline sembilan endpoint, menemukan
ketiga grup Patologi Anatomi kurang, dan **sengaja nol menyentuhnya** — mengerjakannya di sana
berarti dua task dalam satu pemanggilan. Gapnya dituliskan supaya `FE-LAB-27` nol tersandung
pada hal yang sudah diketahui. Task ini adalah tindak lanjut yang dijanjikan catatan itu.

### 6ae.1 Selisihnya diperiksa ulang terhadap source, bukan disalin dari catatan

Dibaca 2026-09-23 dari ketiga controller di
`Areas/HealthServices/LaboratoryManagement/Controllers/`:

| Grup | Yang ada sekarang | Kurang |
|---|---|---|
| `lab-pathology-parameters` | `GET /`, `GET /options`, `POST`, `PUT /{id}` — **4** | `filters/metadata`, `summary`, `GET /{id}`, `PATCH /{id}/status` |
| `lab-pathology-categories` | `GET /`, `GET /options`, `GET /{id}/parameters`, `PUT /{id}/parameters`, `POST`, `PUT /{id}` — **6** | keempat yang sama |
| `lab-procedure-pathology-categories` | `GET /`, `GET /suggestions`, `POST`, `PUT /{id}` — **4** | `filters/metadata`, `summary`, `GET /{id}` — **dan hanya ketiganya**, lihat 6ae.4 |

Kedua endpoint tambahan di luar baseline — `{id}/parameters` pada golongan dan `suggestions`
pada pemetaan — **nol disentuh**. Keduanya sah menurut
`rules/backend/master-data-endpoint-standard.md` bagian 3, dan keduanya sudah terpakai rancangan
`FE-LAB-27`.

### 6ae.2 Kenapa ini menahan `FE-LAB-27`, dan kenapa penahannya nol terlihat dari daftar task

`rules/frontend/master-data-feature-standard.md` menuntut setiap layar data induk memuat kartu
ringkasan, penyaring yang bentuknya **dibaca dari server**, dan sakelar aktif per baris —
ketiganya bersandar pada `GET /summary`, `GET /filters/metadata`, dan `PATCH /{id}/status`.
Bagian 3 memetakan sembilan endpoint ke sembilan thunk, satu lawan satu.

**`GET /{id}` yang paling mahal di antara keempatnya.** Tanpa jalur detail, formulir ubah yang
dibuka lewat tautan langsung atau sesudah halaman disegarkan nol punya cara memuat barisnya, dan
**gagalnya diam** — layarnya sekadar tampak kosong. `LAB-API-v1` `r6` lahir menutup persis kelas
ini sesudah `FE-LAB-03` diam-diam gagal di luar halaman daftar.

Penahan ini **nol akan ditemukan oleh sapuan yang menyisir daftar task**, sebab tidak ada task
yang tertinggal — yang tertinggal adalah permukaan yang nol pernah dijadikan task oleh siapa pun.
Itu kesimpulan yang sama dengan 6ac.2, dan ini kali ketiga bentuknya muncul pada modul ini.

### 6ae.3 Yang dibangun

**`lab-pathology-parameters`** dan **`lab-pathology-categories`** — masing-masing empat endpoint,
4 → 8 dan 6 → 10:

| Method | Path | Hak akses |
|---|---|---|
| `GET` | `/filters/metadata` | `<grup> : Read` |
| `GET` | `/summary` | `<grup> : Read` |
| `GET` | `/{id}` | `<grup> : Read` |
| `PATCH` | `/{id}/status` | `<grup> : Update` |

**`lab-procedure-pathology-categories`** — tiga endpoint, 4 → 7: `filters/metadata`, `summary`,
dan `GET /{id}`, seluruhnya menumpang `LabPathologyCategory : Read` seperti keempat endpoint yang
sudah ada di controller itu.

Bentuk `summary` yang diusulkan:

| Grup | Ruas |
|---|---|
| Parameter | `totalParameter`, `activeParameter`, `inactiveParameter`, `usedInCategory` |
| Golongan | `totalCategory`, `activeCategory`, `inactiveCategory`, `withParameter` |
| Pemetaan | `totalProcedure`, `mappedProcedure`, **`unmappedProcedure`** |

**`unmappedProcedure` bukan hiasan.** Ia angka yang menjawab pertanyaan yang menahan `FE-LAB-28`
— berapa jenis pemeriksaan Patologi Anatomi yang belum digolongkan — dan `AC-152` menuntut
layar laporan menyebut **apa** yang belum diatur ketika pesanan nol terpetakan. Tanpa angka ini,
kepala instalasi nol punya cara mengetahui pekerjaannya tersisa berapa selain membuka daftar dan
menghitungnya sendiri.

### 6ae.4 Dua hal yang sengaja TIDAK dibangun, dan keduanya varian sah

**`PATCH /{id}/status` nol berlaku bagi `lab-procedure-pathology-categories`.**
`LabProcedurePathologyCategory` **nol punya `IsActive`** — dibaca dari
`Models/LabProcedurePathologyCategory.cs`, ia hanya memuat `Id`, `ProcedureId`,
`LabPathologyCategoryId`, dan dua navigasi di atas `IdentityModel`. Ia baris pemetaan, bukan
baris data induk berstatus. Menambahkan kolom status di atasnya berarti **migration**, dan itu
keluar dari sifat aditif task ini. Memindahkan penggolongan satu pemeriksaan dilakukan lewat
`PUT /{id}` yang sudah ada.

**`GET /options` nol dibangun bagi grup pemetaan.** Nol satu pun layar memilih sebuah *pemetaan*
dari dropdown — yang dipilih adalah jenis pemeriksaan dan golongannya, dan keduanya sudah punya
`/options` sendiri. Membangunnya berarti mengulang pola `BE-LAB-26`: sesuatu yang berdiri tanpa
pembaca lalu nol menghasilkan galat apa pun sampai seseorang membutuhkannya.

> **Catatan koreksi terhadap 6ad.1.** Tabel di sana mencatat grup pemetaan *"kurang kelimanya"*.
> Pembacaan entity pada 6ae.4 menunjukkan **tiga** yang benar-benar berlaku. Angka di sana
> diturunkan dari baseline sembilan tanpa memeriksa entity-nya; ini koreksinya, bukan pengurangan
> cakupan.

**`DELETE` tetap nol disediakan pada ketiganya.** Alasannya sama dengan `r24` 19.4 dan `r31`
26.4, dan di sini lebih tajam: parameter yang dihapus menarik ruas dari laporan pasien yang sudah
tersimpan, dan golongan yang dihapus membuat pesanan lama nol punya bentuk formulir. `AC-143`
menuntut layarnya nol menampilkan tombol Hapus. `filters/metadata` menyatakannya lewat
`isDeletable: false`, supaya layar membacanya alih-alih menyimpulkan dari ada-tidaknya endpoint.

### 6ae.5 Satu risiko yang sudah pernah menggigit `BE-LAB-64`, dan di sini separuh sudah tertutup

`AccessMenuSeeder` memakai kunci **`(controller, ActionName)`** — satu baris `SysActionAccess`
per nama aksi, bukan per endpoint. `LabPathologyCategoryController` sudah memuat **tiga** method
bernama `"Read"`; tiga endpoint baru menjadikannya **enam** pesaing untuk satu baris.

Diperiksa 2026-09-23: `DisplayName` dan `SortOrder` pada ketiga controller **sudah seragam** per
nama aksi — `Read`/1, `Create`/2, `Update`/3 — sehingga bagian paling berbahaya dari 6ac.5 nol
berlaku di sini. Yang **belum** seragam adalah `Description`, sehingga keterangan yang tersimpan
masih bergantung urutan refleksi. Task ini menyeragamkannya mengikuti pola `BE-LAB-64`, dan
membuktikannya atas database: **tepat tiga baris** `SysActionAccess` per controller pada kedua
grup berstatus, dan **dua** pada grup pemetaan yang nol punya `Create`.

### 6ae.6 Kontrak — amandemen `r32`, BELUM disetujui

| Butir | Isi |
|---|---|
| Usul | `LAB-API-v1` **`r32`** — permukaan baseline tiga data induk Patologi Anatomi |
| Status | ✅ **`approved` 2026-09-23** oleh pemilik modul, atas pilihan **"Setujui penuh — 11 endpoint"**. Tercatat sebagai contract bagian **27** |
| Sifat | **ADITIF.** Sebelas endpoint ditambahkan; nol endpoint berubah route, verb, bentuk, atau hak akses |
| Migration | **Nol.** Keempat tabel berdiri sejak `BE-LAB-50`; yang kurang hanya jalan keluarnya |
| Permission baru | **Nol.** Kesebelasnya menumpang `Read` dan `Update` yang sudah ada |
| Preseden | `r30` bagian 25 (`BE-LAB-64`) dan `r31` bagian 26 (`BE-LAB-65`) — amandemen sebangun, keduanya disetujui pada hari yang sama ia diusulkan |

### 6ae.7 Acceptance criteria

Melanjutkan `AC-191` milik `MVP-7b`; nol nomor lama disentuh.

| AC | Bunyi |
|---|---|
| `AC-192` | Ketiga grup menjawab `GET /{id}` dengan baris utuh bagi penunjuk yang ada, dan **`404`** bagi penunjuk asing — dibuktikan pada ketiganya, bukan pada satu sebagai wakil |
| `AC-193` | `PATCH /{id}/status` → `false` mengeluarkan baris dari `GET /options` dan **tetap menampilkannya** pada `GET /` bertanda nonaktif; data dev pulih seperti semula sesudah diuji |
| `AC-194` | `unmappedProcedure` pada ringkasan pemetaan **turun tepat satu** ketika satu penggolongan disimpan, dan kembali naik ketika dibatalkan |

`AC-192` dan `AC-193` dibuktikan **pada ketiga grup**. `AC-193` nol berlaku bagi grup pemetaan —
ketiadaan `PATCH` di sana adalah keputusan 6ae.4, dan dibuktikan **terbalik**: nol endpoint status
terdaftar pada controller itu.

### 6ae.8 Dependency, verifikasi, dan DoD

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-23 — `r32` disetujui dan kesebelas endpoint dibangun pada hari yang sama task ini dibuka; terbukti berjalan terhadap database sungguhan pada hari itu juga. Lihat bagian **6af** dan [`BE-LAB-66.md`](../task/report/backend/BE-LAB-66.md) *(baris ini tertinggal ⚠ dan dirapikan 2026-10-21 mengikuti laporan dan tabel 0.2)* |
| Dependency | ✅ `BE-LAB-50` selesai 2026-09-18 — keempat tabel berdiri, migration terterap, seeder dijalankan |
| Menahan | **`FE-LAB-27`**, dan lewat `FE-LAB-27` ikut menahan pengisian pemetaan yang `FE-LAB-28` tunggu |
| Klasifikasi | `MEDIUM` — sebelas endpoint, tiga controller, nol migration, nol permission baru |
| Verifikasi | `dotnet build -p:RunAnalyzers=False` **0 error**; kesebelas endpoint baru dan kesepuluh endpoint lama dipanggil lewat HTTP; `AC-192`..`AC-194` dibuktikan terhadap database; baris `SysActionAccess` dihitung sesudah seeder |
| DoD | Ketiga grup mencapai permukaan yang dinyatakan 6ae.3; kedua pengecualian 6ae.4 **dibuktikan terbalik**; `AC-192`..`AC-194` terbukti; data dev pulih seperti semula; **nol** endpoint lama berubah bentuk |
| Risiko | **Rendah pada kodenya, sedang pada pembukuannya.** Polanya sudah dua kali dijalankan lewat `BE-LAB-64` dan `BE-LAB-65`; yang perlu dijaga adalah `Description` seragam pada 6ae.5 dan godaan membangun `PATCH` serta `/options` pada grup pemetaan "sekalian supaya genap sembilan" |

---

## 6af. `BE-LAB-66` SELESAI DENGAN BATAS VERIFIKASI — dan satu selisih `BE-LAB-65` ikut ditemukan, 2026-09-23

Dibuka dan dikerjakan pada hari yang sama. `r32` disetujui pemilik modul lebih dulu; tanpa itu
task ini berhenti pada langkah pertama, sebab kontrak yang masih draft adalah gerbang keras.

Laporan: [`BE-LAB-66.md`](../task/report/backend/BE-LAB-66.md).

### 6af.1 Yang dibangun

| Grup | Semula | Sesudah | Ditambahkan |
|---|---:|---:|---|
| `lab-pathology-parameters` | 4 | **8** | `filters/metadata`, `summary`, `GET /{id}`, `PATCH {id}/status` |
| `lab-pathology-categories` | 6 | **10** | keempat yang sama |
| `lab-procedure-pathology-categories` | 4 | **7** | `filters/metadata`, `summary`, `GET /{id}` |

Sembilan berkas source, seluruhnya di dalam `Areas/HealthServices/LaboratoryManagement/`. Nol
migration, nol entity, nol permission baru.

### 6af.2 `GetByIdAsync` grup pemetaan nol ditulis ulang

Ia **sudah ada sejak `BE-LAB-50`** sebagai pembantu internal — ia yang menyusun jawaban
`CreateAsync` dan `UpdateAsync` — dan bentuk maupun penolakan `404`-nya sudah persis yang dituntut
baseline. Yang berubah hanya pengubah aksesnya, dari `private` menjadi `public`.

Menulis jalur kedua untuk bentuk yang sama akan melahirkan **dua kebenaran** atas satu pertanyaan,
dan keduanya pasti bercabang pada perubahan berikutnya.

### 6af.3 Satu selisih `BE-LAB-65` ditemukan, dan sengaja NOL ditambal

`LabFilterMetadataFactory.LabOrganism()` dan `LabAntibiotic()` mengirim `SortOptions` berisi tiga
pilihan urutan. **Kedua query DTO-nya nol punya ruas `SortBy` maupun `SortDirection`**, dan
daftarnya diurutkan tetap di dalam service. Layar yang merender pemilih urutan dari metadata itu
menampilkan kendali yang **nol mengubah satu baris pun** — dan kepala instalasi akan menyimpulkan
urutannya sudah diatur.

Ketiga grup Patologi Anatomi karena itu mengirim `SortOptions` **kosong**, jujur terhadap
keadaannya, beserta komentar yang menjelaskan kenapa ia berbeda dari kedua kembarannya.

**Kedua grup Mikrobiologi sengaja nol disentuh**, dua alasan: memperbaikinya berarti menyentuh
cakupan `BE-LAB-65`, dan menambahkan ruas sort pada endpoint daftar yang sudah berjalan
**bertentangan dengan `r32` bagian 27.6** yang baru saja disetujui — ia menyatakan kesepuluh
endpoint lama nol berubah bentuk. Selisihnya **dilaporkan**, dan keputusannya milik pemilik modul.

### 6af.4 Satu cacat ditangkap sebelum dikirim — kelas yang sama dengan `withBreakpoint`

Versi pertama `usedInCategory` dan `withParameter` menghitung keberlakuan yang hidup **tanpa
memeriksa apakah parameter atau golongannya sendiri masih hidup**. Bila suatu saat satu baris data
induk ditandai terhapus sementara keberlakuannya tertinggal, ringkasannya melaporkan angka
terpakai yang **lebih besar daripada totalnya**.

Ini bentuk yang sama persis dengan cacat `withBreakpoint` pada 6ad.5 — *"nol organisme aktif,
tetapi satu tercakup"*. Kedua penghitung kini memeriksa **kedua syarat**.

> Hari ini ia nol dapat menyala, sebab ketiga grup nol punya `DELETE`. Diperbaiki bukan karena
> sedang merusak, melainkan karena penghitung yang benar hanya selama jalur perusaknya belum ada
> adalah penghitung yang sedang menunggu.

### 6af.5 Risiko `AccessMenuSeeder` diperiksa, dan ternyata separuh sudah tertutup

`LabPathologyCategoryController` kini memuat **enam** method bernama `"Read"`. `DisplayName` dan
`SortOrder` ketiga controller sudah seragam sejak `BE-LAB-50`, sehingga bagian paling berbahaya
dari 6ac.5 nol berlaku. Yang belum seragam adalah `Description`; ketiganya diseragamkan pada task
ini mengikuti pola `LabOrganismController`.

### 6af.6 Verifikasi — dan batasnya disebut apa adanya

| Yang diuji | Hasil |
|---|---|
| `dotnet build -p:RunAnalyzers=False` | **0 error** |
| Rebuild penuh, peringatan disaring pada berkas yang disentuh | **Nol peringatan baru** |
| `git status --short` | 13 berkas — 9 source, 4 dokumen. Nol berkas lain |
| Kesebelas endpoint lewat HTTP | ⚠ **NOL dipanggil** |
| `AC-192`..`AC-194` | ⚠ **NOL dibuktikan** |

**Penyebabnya tunggal dan bukan kode:** aplikasi nol dapat distart karena `Jwt:Key` belum
dikonfigurasi di environment ini, dan nilainya rahasia milik pemilik — nol ditebak maupun diisi
dari task ini. Batas yang sama sudah dicatat `FE-LAB-24` dan `FE-LAB-34`.

### 6af.7 Akibatnya bagi `FE-LAB-27`

**Penahannya hilang.** Ketiga layar kini berdiri di atas permukaan penuh dan dapat dibangun persis
sesuai `master-data-feature-standard`, tanpa satu pun permukaan yang dipalsukan di sisi layar.
Dua ketiadaan yang disengaja pada grup pemetaan **dinyatakan pada metadata** lewat
`supportsStatusToggle` dan `hasOptionsEndpoint`, sehingga layar membacanya alih-alih menyimpulkan
dari endpoint yang menjawab `404`.

### 6af.8 Status

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-23 — lihat [`BE-LAB-66.md`](../task/report/backend/BE-LAB-66.md) *(dirapikan 2026-10-21; baris "Batas diketahui" di bawah adalah keadaan sebelum pembuktian hari itu)* |
| Kontrak | `LAB-API-v1` **`r32`** — `approved` 2026-09-23, bagian 27 |
| Sifat | Aditif; nol migration, nol permission baru |
| Batas diketahui | Kesebelas endpoint **nol pernah dipanggil**. Yang paling patut diperiksa lebih dulu: `unmappedProcedure` — satu-satunya angka baru yang dihitung dari dua tabel, dan satu-satunya yang salahnya nol menimbulkan galat |

---

## 6ag. Papan kendali status task backend — 2026-09-23

> **Riwayat per 2026-09-23.** Sejak 2026-10-14 status dibaca di bagian **0**, yang mencakup `BE-LAB-01`..`BE-LAB-95`.

> **Bagian ini dimaksudkan sebagai SATU tempat membaca status, dan sengaja menggantikan kebiasaan
> menyimpulkan status dari blok task.** Sapuan 6ab sudah membuktikan blok task dapat tertinggal;
> pemeriksaan hari ini menemukan sapuan itu sendiri memuat **dua** kekeliruan. Papan ini
> diturunkan dari **laporan task**, yaitu artefak yang lahir bersama pekerjaannya, lalu
> dicocokkan terhadap blok roadmap — bukan sebaliknya.

### 6ag.1 Angka pokok

| Golongan | Jumlah |
|---|---:|
| Task backend yang pernah ada | **72** |
| ✅ Selesai dan terbukti | **65** *(naik dari 64 pada 2026-09-23 — `BE-LAB-66` terbukti runtime, bagian 6ai)* |
| ⚠ Selesai dengan catatan | **3** |
| ⛔ Tertahan | **1** |
| ❌ Dibatalkan / dilebur | **3** |
| 🟢 **Siap dikerjakan** | **NOL** |

**Cara angkanya diperoleh, supaya dapat diperiksa ulang.** `BE-LAB-01`..`BE-LAB-66` adalah 66 ID,
ditambah `BE-EXT-01`, `02`, `03`, `04`, `04b`, `05` menjadi **72**. Folder laporan memuat **67**
berkas; satu di antaranya — `BE-LAB-23.md` — berisi **pembatalan**, bukan penyelesaian, sehingga
66 laporan mewakili pekerjaan selesai. Ditambah `BE-LAB-40` dan `BE-LAB-42` yang **sengaja**
berlaporan di dalam `BE-LAB-39.md`, jumlah task selesai menjadi **68**, empat di antaranya
berkatatan. Sisanya: 1 tertahan, 3 dibatalkan/dilebur. 68 + 1 + 3 = **72**.

### 6ag.2 Selesai dan terbukti — 64 task

| Kelompok | Task |
|---|---|
| Penunjang lintas modul | `BE-EXT-01`, `BE-EXT-02`, `BE-EXT-04`, `BE-EXT-04b`, `BE-EXT-05` |
| Fondasi dan data induk | `BE-LAB-01` .. `BE-LAB-21` |
| Penerimaan specimen, kiosk, konfirmasi | `BE-LAB-24` .. `BE-LAB-39`, `BE-LAB-40`, `BE-LAB-42`, `BE-LAB-43` |
| Data induk Mikrobiologi | `BE-LAB-44`, `BE-LAB-47`, `BE-LAB-48` |
| Patologi Anatomi | `BE-LAB-50`, `BE-LAB-51`, `BE-LAB-52` |
| Slice `S4b` hasil Mikrobiologi | `BE-LAB-53` .. `BE-LAB-63` |
| Permukaan baseline data induk | `BE-LAB-64`, `BE-LAB-65` |

Masing-masing punya laporan sendiri di [`task/report/backend/`](../task/report/backend/), kecuali
`BE-LAB-40` dan `BE-LAB-42` yang **sengaja** dilaporkan di dalam `BE-LAB-39.md`.

### 6ag.3 Selesai dengan catatan — 4 task

| Task | Catatan | Yang tersisa |
|---|---|---|
| `BE-EXT-03` | `SELESAI` untuk kolom dan kontrak | Endpoint pemanggilan `INT-05` **milik `registration-management`**, bukan Laboratorium |
| `BE-LAB-22` | Laporannya menulis `SELESAI SEBAGIAN` (2026-09-15) | **Sudah ditutup penuh** 2026-09-17 oleh `BE-LAB-37`; `VAL-59` menyala, `AC-66` penuh. Laporannya yang tertinggal, bukan pekerjaannya |
| `BE-LAB-49` | ⚠ `SELESAI DENGAN TEMUAN` | `AC-115` terbukti **separuh**; separuh lainnya **terbantah**, dan itu temuan nyata bukan kegagalan pengujian |
| ~~`BE-LAB-66`~~ | ✅ **Naik menjadi `SELESAI` 2026-09-23** | Kesebelas endpoint terbukti `200`; `AC-192` dan `AC-193` terbukti penuh, `AC-194` separuh. Bagian 6ai |

### 6ag.4 Tertahan — 1 task

| Task | Penahan | Sifat penahan |
|---|---|---|
| `BE-LAB-41` penyimpanan pengiriman hasil | **`LAB-COORD-011`** (sisi penulis) dan **`DEC-LAB-011`** lewat `S17` (sisi pembaca) | **Nol satu pun berupa kode.** Keduanya keputusan/pengadaan milik pihak di luar rekayasa |

**Rancangannya lengkap** (`02-backend-architecture.md` bagian 13) dan kodenya kecil. Ia tetap nol
dikerjakan **dengan sengaja**: tabelnya hari ini nol punya penulis **dan** nol punya pembaca.
`BE-EXT-04` sudah membuktikan ongkos membangun lebih dini — 16 dari 16 sesi bernilai `null`, dan
`BE-EXT-04b` harus dibuat menyusul. Membangunnya sekarang mengulangnya dengan **kedua** sisi
kosong.

### 6ag.5 Dibatalkan dan dilebur — 3 task

| Task | Status | Sebab |
|---|---|---|
| `BE-LAB-23` | ⛔ `DIBATALKAN` | `LAB-DEC-038` dicabut `LAB-DEC-050` pada hari yang sama. Nol baris source pernah ditulis |
| `BE-LAB-45` | `DILEBUR` | Cakupannya dipersempit lalu diserap task lain |
| `BE-LAB-46` | ❌ `DIBATALKAN` 2026-09-18 | Digantikan `BE-LAB-50`/`51`/`52` sesudah `S4c` dirancang ulang |

### 6ag.6 Dua kekeliruan sapuan 6ab, dan kenapa papan ini ada

| Yang ditulis 6ab | Yang sebenarnya | Akibatnya |
|---|---|---|
| `BE-LAB-46` 🧊 `DIBEKUKAN` — satu dari dua yang "benar-benar masih terbuka" | ❌ **Dibatalkan** 2026-09-18, empat hari sebelum sapuan | Pembaca menyimpulkan ada dua task terbuka; sebenarnya satu |
| `BE-LAB-23` ✅ "selesai, berlaporan sendiri" | ⛔ **Dibatalkan**. Laporannya memang ada — isinya **pembatalan**, bukan penyelesaian | "Punya laporan" dibaca sebagai "selesai" |

**Keduanya lahir dari cara yang sama:** menyimpulkan status dari keberadaan artefak, bukan dari
isinya. Sapuan itu sendiri menulis *"Pembaca yang membuka tabel — bukan narasi — akan mengambil
pekerjaan yang sudah selesai"*, lalu jatuh ke dalamnya pada kedua tabel terakhirnya.

### 6ag.7 Nol task backend yang siap dikerjakan, dan itu keadaan yang sehat

Seluruh pekerjaan backend yang punya dasar **sudah dikerjakan**. Satu-satunya yang tersisa
tertahan oleh hal yang bukan kode.

**Yang menghalangi modul ini maju bukan lagi backend.** Ia tiga hal milik orang:

| Penahan | Milik | Yang dibutuhkan | Membuka |
|---|---|---|---|
| **`DEC-LAB-011`** | Kepala instalasi + manajemen RS | Siapa berwenang menetapkan pemegang kewenangan validasi, dan sanggupkah RS menjamin **dua per shift** | `S4`, `S4d`, `S4e`; `AC-183`; sisi pembaca `BE-LAB-41`; layar `S5`/`S6` |
| **`LAB-COORD-011`** | Pemilik platform + pemilik modul | Pengadaan gerbang pesan dan pembangkit PDF. **Diverifikasi ulang 2026-09-23: masih nol keduanya** | Sisi penulis `BE-LAB-41`; seluruh `CAP-009`/`CAP-010` |
| **`LAB-OPEN-039`** | Pemilik modul | **Penyerahan berkas gambar** template cetak. Diperiksa 2026-09-23: nol berkas gambar di seluruh folder blueprint | Bentuk akhir cetak; `AC-177`, `AC-179` |

**`Jwt:Key` bukan penahan task, tetapi ia menahan pembuktian enam task sekaligus** —
`BE-LAB-66`, `FE-LAB-24`, `FE-LAB-31`, `FE-LAB-32`, `FE-LAB-33`, `FE-LAB-34`. Ia yang paling
murah di antara seluruh penahan yang tercatat.

> **Dikoreksi 2026-09-23 — `Jwt:Key` NOL pernah menjadi penahan.** Kuncinya sudah ada di
> `appsettings.Development.json`; yang kurang hanya menjalankan aplikasi dengan
> `ASPNETCORE_ENVIRONMENT=Development`. Lihat bagian **6ah**. Penahan verifikasi yang sebenarnya
> berbeda, dan baru terlihat ketika aplikasinya benar-benar dijalankan.

---

## 6ah. Modul Laboratorium diperiksa dengan akun sungguhan — 2026-09-23

Dijalankan atas permintaan pemilik modul memakai akun **`Kepala Instalasi Laboratorium`**.
Aplikasi dijalankan lokal terhadap database dev bersama, dan pemeriksaannya **dibatasi pada
permintaan baca** — nol `POST`, `PUT`, maupun `PATCH` — supaya data bersama nol tersentuh.

### 6ah.1 Penahan verifikasi yang selama ini dicatat ternyata KELIRU

Lima laporan task — `BE-LAB-66`, `FE-LAB-24`, `FE-LAB-31`..`FE-LAB-34` — menandai pembuktian
runtime `NOT RUN` dengan alasan *"backend gagal start karena `Jwt:Key` belum dikonfigurasi, dan
nilainya rahasia pemilik"*.

**Kuncinya sudah ada sejak awal**, di `appsettings.Development.json`. Yang kurang hanya
environment saat dijalankan. Aplikasi hidup pada percobaan pertama dan menjawab `/health` `200`.

**Yang pantas diambil dari ini bukan kunci yang terlewat, melainkan bentuk kesalahannya:** sebuah
penahan dicatat sekali, lalu **disalin lima kali** tanpa dicoba ulang. Ia kelas yang sama dengan
blok status stale pada 6ab — keterangan yang benar pada hari ditulis, lalu diperlakukan sebagai
fakta permanen.

### 6ah.2 Nol `500` di seluruh modul Laboratorium

Dua puluh dua jalur baca diperiksa. Sebarannya:

| Jawaban | Jumlah | Arti |
|---|---:|---|
| `200` | **8 grup** | Berjalan dan mengembalikan data |
| `403` | **11 jalur** | Route ditemukan, izin ditolak |
| `404` | **5 jalur** | Controller-nya memang nol punya `GET /` — perilaku benar |
| **`500`** | **NOL** | — |

Grup yang menjawab `200`: `lab-specimen-types`, `lab-specimen-detail-types`, `lab-organisms`,
`lab-antibiotics`, `lab-discipline-settings`, `lab-microbiology-critical-rules`,
`lab-procedure-microbiology-profiles`, `lab-susceptibility-breakpoints`.

**Kesebelas endpoint `BE-LAB-66` terbukti terdaftar dan ter-routing.** Perbedaannya dapat
dibedakan dengan jelas: jalur yang memang tidak ada menjawab `404`, sedangkan kesebelas jalur baru
menjawab `403` — jawaban filter izin yang berjalan **sesudah** route ditemukan.

### 6ah.3 Celah izin yang menahan `FE-LAB-27`, dan ia bukan kode

Akun Kepala Instalasi ditolak `403` pada **ketiga** grup Patologi Anatomi, padahal
`LAB-PERM-v1` rev 7 menugaskan keduanya kepadanya:

| Baris matriks | Isi |
|---|---|
| 415 | `LabPathologyParameter` `Create`, `Update` → **Kepala instalasi** |
| 417 | `LabPathologyCategory` `Create`, `Update` → **Kepala instalasi**, termasuk keberlakuan dan pemetaan |

Hak akses berasal dari `SysAccessPolicies` yang dijoinkan per **`(DepartmentId, PositionId)`** —
bukan dari role Identity, sehingga `"roles":[]` pada respons login adalah keadaan normal dan bukan
tanda akun rusak. **Nol baris kebijakan** ada bagi pasangan departemen-posisi jabatan ini terhadap
ketiga controller Patologi Anatomi. Akun yang sama menjawab `200` pada delapan grup lain.

**Akibatnya bagi `FE-LAB-27` langsung:** ketiga layar dapat dibangun, tetapi **orang yang layar itu
dibuat untuknya nol dapat membukanya**. Ia nol akan terlihat dari uji unit maupun dari build.

**Satu hal ikut terlihat dan pantas diperiksa pemilik modul.** Matriks yang sama memberi `Read`
kepada **Dokter Lab dan Petugas Lab**, bukan kepada kepala instalasi — padahal layar kelola wajib
memuat daftarnya lebih dulu sebelum dapat mengubah. Entah barisnya yang kurang, entah kepala
instalasi memang diandaikan memegang `Read` lewat jalur lain; keduanya perlu dinyatakan.

### 6ah.4 Jalur lain yang ditolak bagi jabatan ini

Selain trio Patologi Anatomi: `lab-orders`, `lab-rejection-reasons`, `lab-value-bounds`,
`lab-specimens`, ketiga `lab-monitoring`, kedua `lab-worklists`, dan kedua `lab-catalog`.

**Sebagiannya mungkin memang disengaja** — kepala instalasi bukan pelaksana harian pesanan dan
wadah. Yang **tidak** dapat dibenarkan dari blueprint hanyalah trio Patologi Anatomi, sebab
matriks izin menugaskannya secara eksplisit. Sisanya dicatat sebagai **pertanyaan**, bukan sebagai
cacat.

### 6ah.5 Satu catatan kesiapan ikut basi

[`testing/readiness-report.md`](../testing/readiness-report.md) baris 64 dan 342 mencatat
`Kepala Instalasi Laboratorium` **0 pengguna aktif**, dan *"dr. Bima Prasetya, Sp.PK ada sebagai
`MstDoctor` tetapi nol punya akun"*. **Akunnya kini ada dan berhasil login.** Butir `2b`/`B3`
karena itu sudah bergerak, walau izinnya belum lengkap.

---

## 6ai. Izin `FE-LAB-27` ditutup, dan tiga alur diuji dengan akun sungguhan — 2026-09-23

Dijalankan atas permintaan pemilik modul, memakai tiga akun: **Kepala Instalasi**, **kiosk**, dan
**superadmin**. Aplikasi dijalankan lokal terhadap database dev bersama.

### 6ai.1 Izin diberikan — dan satu jebakan dihindari lebih dulu

Enam pasangan diberikan lewat `POST /administrator/setting/role-access/policies`:
`LabPathologyParameter` dan `LabPathologyCategory`, masing-masing `Read`, `Create`, `Update`.

> **Endpoint itu memakai `overwriteTarget: true` — ia MENGGANTI seluruh set, bukan menambah.**
> Mengirim hanya enam pasangan baru akan **menghapus 21 izin yang sudah dimiliki jabatan ini**.
> Set lama karena itu dibaca lebih dulu dan dikirim ulang utuh. `totalAllowed` 21 → **27**.

**Grup pemetaan sengaja nol diberi izin sendiri.** `[AccessPermission]` pada
`LabProcedurePathologyCategoryController` menunjuk `LabPathologyCategory`, dan argumen pertama
atribut itulah yang dibaca filter — persis yang `LAB-PERM-v1` rev 7 minta: *"keberlakuan dan
pemetaan ikut `LabPathologyCategory : Update`, bukan resource sendiri"*. **Kodenya benar.** Baris
registry `LabProcedurePathologyCategory` yang lahir dari `[AccessController]` karena itu **nol
pernah dibaca siapa pun** — dicatat, bukan ditambal.

**Satu butir tetap perlu keputusan pemilik modul.** Matriks memberi `Read` kepada Dokter Lab dan
Petugas Lab, **bukan** kepada kepala instalasi — padahal layar kelola wajib memuat daftar sebelum
dapat mengubah, dan `GET /{id}` adalah jalur membuka formulir ubahnya. `Read` diberikan atas dasar
itu. Bila yang benar justru matriksnya, izin ini yang perlu dicabut.

### 6ai.2 `BE-LAB-66` naik menjadi ✅ `SELESAI`

Sesudah izinnya ada, kesebelas endpoint menjawab `200` dan acceptance criteria-nya dibuktikan:

| AC | Hasil |
|---|---|
| `AC-192` | ✅ **Dua arah, ketiga grup.** `200` berisi `MAKROSKOPIK`, `HISTO` (`parameterCount 3`), `Histopatologi Biopsi Besar`; penunjuk asing **`404`** pada ketiganya |
| `AC-193` | ✅ **Tiga sisi sekaligus.** `false`: keluar dari `/options` (1→0), **tetap** pada `GET /`, ringkasan `15→14`. Dikembalikan `true`: **pulih persis**. Penunjuk asing `404` |
| `AC-193` terbalik | ✅ Nol endpoint status pada grup pemetaan |
| `AC-194` | ⚠ **Separuh.** `10 / 4 / 6` **cocok persis** dengan *"empat dari sepuluh sudah dipetakan, enam sisanya belum"* pada roadmap frontend. Penurunannya nol diuji: grup pemetaan **nol punya `DELETE`**, sehingga satu pemetaan uji nol dapat dibatalkan pada database bersama |

Ketiga `summary` cocok dengan angka seeder `BE-LAB-50`: parameter `15/15/0/15`, golongan `4/4/0/4`.

### 6ai.3 Alur pendaftaran lab lewat kiosk — BERJALAN

Diuji dengan akun kiosk `Kiosk Lobby Utama`:

| Langkah | Hasil |
|---|---|
| Validasi perangkat | ✅ `200`, `isLoginEnabled: true` |
| Sesi kiosk lewat `Auth/login` | ✅ `isKioskAccount: true`, geofence **dilewati** sesuai rancangan |
| `POST kiosk/scan-result` dengan `targetService: 2` (Laboratorium) dan `hasPhysicianRequest: true` | ✅ `200`, sesi **`KSC-RSMMC-00018`** terbentuk |
| Panel sesi kiosk membaca balik | ✅ `targetService: 2` dan `hasPhysicianRequest: true` **terbaca utuh** pada `/options` |

**Satu hal yang sempat tampak seperti cacat, dan ternyata bukan.** Kedua ruas itu **nol muncul**
pada jawaban detail maupun daftar — ia hanya ada pada `KioskScanSessionOptionResponse`. Itu
**endpoint yang memang dipakai** panel sesi kiosk `FE-LAB-14`, sehingga pembacanya ada. Bukan
pola `BE-EXT-04`.

**Akun kiosk ditolak `403` pada seluruh endpoint Laboratorium**, dan itu **benar**: kiosk hanya
menghasilkan sesi scan; pemilihan pemeriksaan dan pembuatan pesanan milik petugas pendaftaran.

> **Satu baris uji tertinggal dan didaftar terbuka:** sesi `KSC-RSMMC-00018`, identitas
> `ZZTEST9999999999`, `isPatientFound: false` — sengaja memakai identitas yang nol cocok supaya
> **nol pasien sungguhan tersentuh**.

### 6ai.4 Sapuan superadmin — 331 route, satu `500`

| Jawaban | Jumlah |
|---|---:|
| `200` | **256** |
| `404` | 58 — controller nol punya `GET /` |
| `405` | 10 — jalur `POST` saja |
| `400` | 6 — **keenamnya benar** |
| **`500`** | **1** |

Keenam `400` diperiksa satu per satu: dua menuntut parameter wajib (`EncounterId`,
`PrescriptionCompoundId`), empat menolak sebab superadmin **nol punya workforce profile**.
Keempatnya jawaban yang tepat, bukan cacat.

**Modul Laboratorium: 23 dari 23 jalur `200`. Nol galat.**

### 6ai.5 Satu `500` ditemukan, dan ia DI LUAR modul ini

`GET api/v1/corporate/finance-management/master-data/bank-accounts` → **`500`**.

Akarnya `System.InvalidOperationException` dari EF Core:
`BankAccountService` memproyeksikan hasil join ke `ValueTuple<MstBankAccount, MstBank>`
(baris 177), lalu mengurutkannya lewat `x.Entity.AccountName` (baris 45-48). EF menerjemahkannya
menjadi `ValueTuple.Item1.AccountName` dan **nol dapat menerjemahkannya ke SQL**.

**Milik Finance Management, bukan Laboratorium.** Dicatat di sini semata karena ditemukan oleh
sapuan ini — **nol disentuh**, sebab memperbaikinya berada di luar cakupan dan wewenang tulis
pekerjaan Laboratorium.

**Satu galat intermiten ikut tercatat:** penjadwal absensi (`Attendance scheduler`) gagal
menyimpan pada percobaan menjalankan yang pertama, dan **nol terulang** pada percobaan kedua.
Disebut apa adanya sebagai intermiten, bukan sebagai cacat yang sudah dipastikan.

---

## 6aj. Gelombang `MVP-8` — `EPIC-LAB-14` perluasan hasil Patologi Klinik dan perbaikan `S4b`, 2026-09-24

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 19** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 20**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r33`**, `LAB-VAL-v1` **`r11`**, `LAB-PERM-v1` **rev 10**, `LAB-STATE-v1` **`r4`** — keempatnya **`approved` 2026-09-24**, termasuk pencabutan tiga route `/result/microbiology/*` |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-24 |
| Masukan | decisions **rev 72**; capability map **rev 5**; `02-backend-architecture.md` rev 9; `04-prd-to-mvp.md` rev 7 |
| Backend SHA | `ddeb5ed8` (branch `yoga`) |
| Frontend SHA | `72607a087` (branch `YogaV2`) |
| Hash masukan (sha256, LF) | Delapan nilai penuh pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-8`* — tidak diulang di sini supaya hanya ada satu salinan |
| Gelombang | `MVP-8a` perbaikan yang sudah berdiri — **backend dan frontend dirilis bersama**; `MVP-8b` backend perluasan Patologi Klinik |
| Nomor task | `BE-LAB-67`..`BE-LAB-69` |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan
**pada waktu eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`,
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`). Roadmap ini tidak menggantikannya.

**Nol migration pada seluruh gelombang ini.** Bila sebuah task ternyata membutuhkan migration,
itu tanda cakupannya melenceng dari bagian 19 — berhenti dan laporkan.

### 6aj.1 `BE-LAB-67` — Izin hasil tersendiri dan route netral disiplin

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`BE-LAB-67.md`](../task/report/backend/BE-LAB-67.md) bagian 10. Semula ⚠ (sisa `AC-222` dan `PUT /urgency` `200`). `AC-222` per izin dengan akun asli: Gilang (izin hasil) mengisi hasil `200`; dr. Bima (tanpa `LabExamination : Update`) `PUT urgency`/`duplo`/`POST cancel` `403`. `PUT /urgency` `200` oleh pembuat pesanan (Leukosit `000001` Rutin→Cito→Rutin, bersih nol); `409` pada pesanan selesai dan `403` bagi bukan pembuat teramati |
| **Gelombang** | `MVP-8a` |
| **Outcome** | Hanya pemegang izin hasil yang dapat menulis hasil; dokter pemesan tetap dapat menandai cito tetapi ditolak saat menulis hasil. Final, Reopen, dan konsultasi berjalan di route netral untuk Patologi Klinik dan Mikrobiologi |
| **Requirement/decision** | `FR-14.1`, `FR-14.2`, `FR-14.5`, `FR-14.6`; `LAB-DEC-146`, `LAB-DEC-135`, `LAB-DEC-141` |
| **Kontrak** | `r33` bagian 28.2 dan 28.4; `LAB-PERM-v1` rev 10 bagian 12.2-12.3; `LAB-VAL-v1` `r11` `VAL-122`; `LAB-STATE-v1` `r4` bagian 6.3 |
| **Reuse** | `FinalizeMicrobiologyResultAsync`, `ReopenMicrobiologyResultAsync`, `RecordConsultationAsync` — logikanya dipakai apa adanya, hanya diganti nama (capability map rev 5 `CAP-P14-03`, `CAP-P14-08`); mekanisme resource turunan registri (`PermissionRegistryDescriptor.cs:496-504`) |
| **Cakupan** | `LabExaminationController`: lima tindakan hasil memakai `[AccessPermission("LabExaminationResult", "Update")]` berpasangan `[AccessAction]`; tiga route `/result/microbiology/finalize\|reopen\|consultation` diganti `/result/finalize\|reopen\|consultation`. `LabExaminationService`: tiga method diganti nama menjadi netral, ditambah penjaga disiplin `VAL-122`; nama aksi riwayat Reopen menjadi `LabExamination.ReopenResult` untuk baris **baru** saja |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-221`, `AC-222`, `AC-224`; `VAL-122` — Final atas baris pemeriksaan Patologi Anatomi menjawab `422` dengan pesan yang mengarah ke laporan PA |
| **Verifikasi** | Startup Development **lolos** `PermissionRegistryValidator`; Swagger **nol memuat** `/result/microbiology/finalize`, `/reopen`, `/consultation`; panggilan sungguhan dengan dua akun — satu hanya `LabExamination : Update`, satu hanya `LabExaminationResult : Update` — membuktikan pembagiannya pada kelima tindakan dan tiga tindakan lama. Kode status dibuktikan terhadap aplikasi yang berjalan, bukan dari pembacaan kode |
| **Risiko/pemilik** | **Tinggi pada rilisnya, rendah pada kodenya.** Sesudah task ini dirilis, **tidak ada satu pun analis** yang dapat menulis hasil sampai admin memberi `LabExaminationResult : Update` (6aj.5). Frontend `FE-LAB-35` **wajib dirilis bersama** — tanpa itu halaman Mikrobiologi memanggil route yang sudah dicabut. Pemilik: implementer backend; langkah rilis milik admin sistem |
| **DoD** | Kelima tindakan beralih izin; ketiga tindakan lama tidak berubah; route lama **tidak ada lagi**; `VAL-122` ditegakkan; **nol seeder atau migration kebijakan**; laporan task pada `task/report/backend/BE-LAB-67.md` |

### 6aj.2 `BE-LAB-68` — Penjaga hasil Final

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29 sore. **`409` `VAL-120` dan `VAL-121` terbukti lewat HTTP** pada hasil Mikrobiologi Final, dengan nol baris berubah. Harness EF InMemory 19/19 — jalur setengah jalan (tetap 1 isolat dan 12 baris antibiogram) dan dua Final bersamaan (`200` + `409`, `Version` naik tepat satu). Jalur Patologi Klinik memakai aturan yang sama dan terbukti pada harness: dev nol punya hasil PK Final. *Semula `SELESAI DENGAN BATAS VERIFIKASI` 2026-09-29.* Lihat [`BE-LAB-68.md`](../task/report/backend/BE-LAB-68.md) bagian 8 |
| **Gelombang** | `MVP-8a` |
| **Outcome** | Hasil yang sudah Final — Patologi Klinik maupun Mikrobiologi — tidak dapat berubah tanpa Reopen |
| **Requirement/decision** | `FR-14.3`, `FR-14.4`; `LAB-DEC-147` |
| **Kontrak** | `LAB-VAL-v1` `r11` `VAL-120`, `VAL-121`; `LAB-STATE-v1` `r4` bagian 6.3 |
| **Reuse** | Pola penjaga `VAL-109` pada `LabSpecimenCorrectionService.cs:63-67` dan `VAL-96` milik laporan Patologi Anatomi |
| **Cakupan** | `LabExaminationService.SetResultAsync` dan `LabMicrobiologyResultService.SetResultAsync` menolak `409` bila `FinalizedAt` terisi — pada Mikrobiologi **sebelum** satu pun baris isolat disentuh; `RecordConsultationAsync` menolak `409` bila Final. **Ditambah 2026-09-25 — temuan `02-backend-architecture.md` 20.1/20.12:** keempat penulisan — simpan hasil Patologi Klinik, simpan hasil Mikrobiologi, Final, dan konsultasi — **menaikkan `LabExamination.Version`**, dan `DbUpdateConcurrencyException` diterjemahkan menjadi `409` *"Hasil ini baru saja diubah orang lain. Muat ulang lalu ulangi."* Tanpanya token `Version` tidak pernah bentrok, dan janji `r33` 28.2 — `409` bila *baris baru saja diubah orang lain* — belum benar pada kode. Reopen **tidak** di sini; ia diperbaiki `BE-LAB-73` bersama penjaga `VAL-136` |
| **Dependency** | `BE-LAB-67` — keduanya menyentuh `LabExaminationService`, dan method yang diganti nama harus berdiri lebih dulu |
| **Acceptance criteria** | `AC-225` termasuk jalur setengah jalan, `AC-226`, `AC-227` |
| **Verifikasi** | Hasil Mikrobiologi Final dengan satu isolat dan dua belas baris antibiogram disimpan ulang dengan isolat pengganti → `409` dan basis data **tetap** satu isolat dan dua belas baris; Reopen beralasan → simpan diterima, `ReopenCount` naik satu, `FinalizedAt` baru sesudah Final ulang. **Ditambah 2026-09-25:** dua permintaan Final bersamaan atas hasil yang sama → satu `200`, satu `409`; `Version` naik tepat satu per penulisan yang berhasil |
| **Risiko/pemilik** | **Sedang.** Jebakannya letak penjaga: bila diletakkan sesudah penghapusan isolat lama, permintaan yang ditolak tetap meninggalkan kerusakan. Pemilik: implementer backend |
| **DoD** | `VAL-120` dan `VAL-121` ditegakkan pada ketiga jalur; jalur setengah jalan terbukti **nol** mengubah data; **keempat penulisan menaikkan `Version` dan bentrokannya `409`** (ditambah 2026-09-25); laporan `BE-LAB-68.md` |

### 6aj.3 `BE-LAB-69` — Jalur baca per order dan penanda rujukan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29 sore; semula ⚠ `SELESAI DENGAN BATAS VERIFIKASI` 2026-09-29. Kode lengkap dan build 0 error; **31 dari 31 skenario lolos** pada harness EF InMemory: 18 baris dari 19 pemeriksaan, `High`/`Low`/`OutOfReference`, penanda hasil lama tidak bergeser sesudah batas diubah dua kali, dan **8 kueri tetap** untuk 18 maupun 4 baris. **Selisih dari kontrak dicatat:** batas nilai disunting di baris yang sama, sehingga rentang saat hasil disimpan direkonstruksi dari `LabValueBoundHistory`. **Naik menjadi ✅ `SELESAI` 2026-09-29 sore:** kode status terbukti lewat HTTP tanpa menulis data — order PK `200`, `VAL-123` `422` pada order PA dan Mikrobiologi, order asing `404`, sembilan ruas baru terbaca. Lihat [`BE-LAB-69.md`](../task/report/backend/BE-LAB-69.md) bagian 8 |
| **Gelombang** | `MVP-8b` |
| **Outcome** | Halaman Patologi Klinik per order memuat seluruh pemeriksaannya dalam satu panggilan, lengkap dengan penanda `L`/`H`, keadaan Final, dan konsultasi |
| **Requirement/decision** | `FR-14.7`, `FR-14.8`, `FR-14.5` bagi Patologi Klinik; `LAB-DEC-149`, `LAB-FE-015`, `LAB-DEC-135`, `LAB-DEC-141` |
| **Kontrak** | `r33` bagian 28.2-28.3; `LAB-VAL-v1` `r11` `VAL-123` |
| **Reuse** | `GetResultFormAsync` dan `ResolveOutOfNormalRange` sebagai pola; `ResultValueBoundId` sebagai snapshot batas nilai; kolom Final dan konsultasi yang sudah berdiri pada `LabExamination` |
| **Cakupan** | Enum `LabReferenceFlag` (`Normal`, `Low`, `High`, `OutOfReference`) pada `LaboratoryEnums.cs`; `ResolveReferenceFlag` dari batas **snapshot**; `GET /by-order/{labOrderId}/results` beserta `GetResultSheetByOrderAsync` — **satu** kueri `AsNoTracking`, batas nilai dimuat berkelompok; sembilan ruas tambahan pada `LabExaminationResultFormResponse`; `referenceFlag` pada `LabExaminationResultResponse`; `VAL-123` |
| **Dependency** | `BE-LAB-68` |
| **Acceptance criteria** | `AC-234` bagian backend — 19 pemeriksaan, satu dibatalkan, jawaban **18** baris; `VAL-123` pada order Mikrobiologi; `AC-219` bagian backend — `High`, `Low`, `OutOfReference` pada ketiga contoh; `AC-196`, `AC-197`, `AC-214`, `AC-236` pada pemeriksaan **Patologi Klinik** lewat route netral `BE-LAB-67` |
| **Verifikasi** | Log kueri membuktikan **satu** kueri untuk seluruh baris, bukan satu per baris; mengubah batas normal sesudah hasil disimpan **tidak** mengubah `referenceFlag` hasil lama; nol nilai `Critical` muncul di jawaban mana pun |
| **Risiko/pemilik** | **Sedang.** Dua jebakan: menghitung penanda dari batas yang berlaku hari ini, bukan snapshot; dan memuat batas per baris sehingga halaman 19 baris menjadi 19 kueri. Pemilik: implementer backend |
| **DoD** | Jalur baru berjalan; ruas tambahan terisi; `IsOutOfNormalRange` **tetap** dikirim; nol `Critical`; nol migration; laporan `BE-LAB-69.md` |

### 6aj.4 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| `FR-14.9` teks penanda hasil pilihan | `OPEN DECISION` — backend sudah mengirim `OutOfReference`; yang belum disetujui hanya teks tampilnya |
| Validasi, rilis, antrean validasi, *Kembalikan ke analis*, pembaca kredensial Human Resource | `S4` belum lolos gerbang requirement dan arsitektur domain — lihat `02-requirement-completeness-assessment.md`. **Sejak 2026-09-25 menjadi gelombang `MVP-9`, bagian 6ak** |
| Penanda `KRITIS` Patologi Klinik | `S5` |

### 6aj.5 Langkah rilis `MVP-8a` — bukan task programmer

Mengikuti `02-backend-architecture.md` 19.7. **Wajib dijalankan di jendela rilis yang sama**
dengan `BE-LAB-67`, `BE-LAB-68`, dan `FE-LAB-35`.

| Langkah | Pemilik | Bukti |
|---:|---|---|
| 1 | Admin sistem membaca jabatan yang kini memegang `LabExamination : Update` dan menandai mana yang **analis** — menutup `UNK-P14-01` | Daftar jabatan tertulis sebelum rilis |
| 2 | Deploy backend dan frontend bersama | Versi keduanya tercatat |
| 3 | Admin memberi `LabExaminationResult : Update` kepada **jabatan analis saja** lewat layar Akses Role | Layar Akses Role; **dokter pemesan tidak ada di daftar** |
| 4 | Satu analis mengisi satu hasil uji; satu dokter pemesan menandai cito lalu dicoba menulis hasil | `AC-223` dan `AC-221` terbukti |

**Larangan:** menyalin kebijakan `LabExamination : Update` ke `LabExaminationResult : Update`
secara otomatis — itu membuka kembali `LAB-CONFLICT-012`.

**Pelaksanaan di lingkungan dev (`QuilvianNewDevYoga`) — 2026-10-01**, atas instruksi pemilik modul
(*"izinkan analis lab terhadap 3 hal keputusan yang kamu sebutkan"*):

- **Langkah 1** — pemegang `LabExamination : Update` hanya dua jabatan: *Medis / Dokter Umum* (2 pengguna,
  dokter pemesan) dan *Penunjang Medis / Analis Laboratorium* (2 pengguna). Yang analis: jabatan kedua.
  `UNK-P14-01` terjawab untuk dev.
- **Langkah 3** — `LabExaminationResult : Update` diberikan **hanya** kepada *Analis Laboratorium*, lewat
  `POST …/role-access/policies` sebagai superadmin, bukan penyalinan. Set jabatan 28 → 31: 28 lama identik
  per `ActionAccessId` (nol tersembunyi sebelum dikirim), ditambah `LabExaminationResult : Update` dan dua izin
  pendukung layar Laboratorium yang diminta bersamaan — `Measurement : Read` (pilihan *Satuan* pada
  Informasi Specimen dan kadar antibiogram) dan `PatientEncounter : Read` (data kunjungan dashboard). Sesudahnya
  pemegang izin hasil = 1 jabatan; *Dokter Umum* tidak termasuk.
- **Bukti** — kedua akun analis: izin baru terbaca; `measurements/options` dan `patient-encounters` `200`;
  simpan, Final, dan konsultasi atas hasil Final `409`, Buka Kembali atas hasil belum Final `422` `VAL-107` —
  lolos penjaga izin, nol data berubah; layar hasil Mikrobiologi kini menampilkan kontrol tulis.
- **Belum:** langkah 2 (deploy) dan langkah 4 (`AC-223` — menulis data klinis). Empat sumber dashboard lain
  (`patients/options`, `doctors/kiosk/options`, `clinics/kiosk/options`, `doctor-schedules`) dijaga kebijakan
  Identity `KioskRead` (role `SuperAdmin`/`Administrator`/`Kiosk`), **bukan** `SysAccessPolicies` — tidak dapat
  dibuka lewat Akses Role; perlu perubahan kode pemilik modul masing-masing.

## 6ak. Gelombang `MVP-9` — `EPIC-LAB-15` validasi dan rilis hasil Patologi Klinik, 2026-09-25

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 20** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 21**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r34`**, `LAB-VAL-v1` **`r12`**, `LAB-PERM-v1` **rev 11**, `LAB-STATE-v1` **`r5`**, `LAB-INT-v1` **`r4`** — kelimanya **`approved` 2026-09-25**, beserta kesepuluh butir `02-backend-architecture.md` 20.10 |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-25 — *"Setujui kelima kontrak beserta 10 butir itu dan lanjut ke /quilvian-engineering-skills:plan-module-delivery"* |
| Masukan | decisions **rev 74**; capability map **rev 5**; `LAB-DA-001` **rev 8** bagian A5; `02-backend-architecture.md` **rev 10**; `04-prd-to-mvp.md` **rev 8** |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk desain — **pemakaian nyata tertahan** (6ak.10) |
| Backend SHA | `ddeb5ed8` (branch `yoga`) — diperiksa ulang 2026-09-25, tidak bergeser |
| Frontend SHA | `72607a087` (branch `YogaV2`) |
| Hash masukan (sha256, LF) | Dua belas nilai penuh pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-9`* |
| Gelombang | `MVP-9a` fondasi — `BE-LAB-70`..`72`; `MVP-9b` tindakan — `BE-LAB-73`..`77`; `MVP-9d` langkah rilis — **`BLOCKED`** (6ak.10). `MVP-9c` milik frontend |
| Prasyarat gelombang | **`MVP-8` selesai** (`04-prd-to-mvp.md` 21.6): resource `LabExaminationResult`, route netral Final/Reopen, dan jalur baca per order dibangun `BE-LAB-67`..`69` |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan
**pada waktu eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`,
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`). Roadmap ini tidak menggantikannya.

**Satu migration pada seluruh gelombang, milik `BE-LAB-70`.** Task lain yang ternyata membutuhkan
migration berarti cakupannya melenceng dari bagian 20 — berhenti dan laporkan.

**Build lokal** memakai `-p:RunAnalyzers=False`; build penuh dengan analyzer melewati batas waktu.

**Kenapa `MVP-9a`..`MVP-9b` boleh dikerjakan sebelum penahan pemakaian terjawab.** Jawaban
`DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, dan `LAB-COORD-016` menentukan **siapa** dan
**kapan**, bukan **bentuk** (gerbang 0C.5). Resolver fail-closed membuat kode yang sudah dideploy
**tidak membuka** pemakaian sedikit pun sampai kebijakan dan penunjukan diberikan pada `MVP-9d`.

### 6ak.1 `BE-LAB-70` — Skema validasi dan rilis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29 sore. Atas instruksi eksplisit pemilik modul, migration `20260929041709_AddLabResultValidationAndRelease` diterapkan ke `QuilvianNewDevYoga` sesudah `AddHemodialysisManagement`, lewat skrip per migration yang dibaca lebih dulu — **bukan** `database update`, karena ternyata 14 migration tertunda dan dua belas milik modul lain. **Naik → turun → naik terbukti**; kesepuluh baris lama kosong pada ke-14 kolom; startup lolos. *Semula `SELESAI SEBAGIAN`: source dan migration berdiri, skrip dibaca, migration belum diterapkan.* **`LaboratoryResult = 15`, bukan 14** — angka 14 sudah diambil `HemodialysisSession`; dikoreksi pemilik modul. Lihat [`BE-LAB-70.md`](../task/report/backend/BE-LAB-70.md) |
| **Gelombang** | `MVP-9a` |
| **Outcome** | Seluruh tempat menyimpan fakta validasi dan rilis sudah berdiri, **tanpa satu pun perilaku berubah** — nol endpoint, nol aturan |
| **Requirement/decision** | Fondasi `FR-15.1`..`FR-15.13`; `LAB-DEC-080`, `LAB-DEC-150` butir 4, `LAB-DEC-017` |
| **Kontrak** | `02-backend-architecture.md` 20.4-20.7; `erd/data-dictionary.md` bagian 17 |
| **Reuse** | Pola model dan configuration `LabOrganism` — index unik **parsial** `IsDelete = false`; pola kolom pengguna tanpa FK `ResultEnteredByUserId` |
| **Cakupan** | (1) Model `LabResultCorrectionReason` dan `LabFourEyesExceptionReason` beserta configuration-nya. (2) **14 kolom nullable** pada `LabExamination`, dua FK `Restrict` ke `LabFourEyesExceptionReason`, index `(FinalizedAt, ValidatedAt)` dan `(ReleasedAt)` pada `LabExaminationConfiguration.cs`. (3) Dua `DbSet` pada `ApplicationDbContext.cs`. (4) Lima enum baru pada `LaboratoryEnums.cs` (`LabPrivilegeKind`, `LabPrivilegeDenial`, `LabResultStatus`, `LabOrderResultProgress`, `LabValidationQueueStage`). (5) **`ClinicalDocumentKind.LaboratoryResult = 15`** — enum milik Rekam Medis, disepakati `LAB-COORD-002`; **hanya** menambah nilai. *(Semula `14`; angka itu sudah diambil `HemodialysisSession`, dikoreksi pemilik modul 2026-09-29.)* (6) Migration `AddLabResultValidationAndRelease`. (7) Komentar `LabExamination.cs:107-120` dan `:188-201` yang menyatakan *"nol ValidatedAt maupun ReleasedAt"* diperbarui |
| **Dependency** | `MVP-8` selesai |
| **Acceptance criteria** | Bentuk skema sama dengan DDL kamus data 17.6; seluruh baris `LabExamination` yang sudah ada bernilai **kosong** pada ke-14 kolom — nol pengisian data lama; `LabExaminationStatus` **tetap empat nilai** (`LAB-DEC-080`) |
| **Verifikasi** | Skrip SQL migration dibaca sebelum dijalankan: kolom nullable tanpa nilai bawaan, kedua index unik memuat `WHERE "IsDelete" = false`, kedua FK `ON DELETE RESTRICT`. Migration diterapkan ke basis data pengembangan, lalu `Down` diuji **sebelum** ada data validasi. Aplikasi start tanpa galat |
| **Risiko/pemilik** | **Sedang.** Dua jebakan: index unik **tanpa** pembatas `IsDelete` — pelajaran `LAB-CONFLICT-005` yang sudah dua kali dibayar modul ini; dan menyentuh `JenisYangDitegakkan` milik Rekam Medis saat menambah nilai enum — **dilarang** (`02-backend-architecture.md` 20.9). Pemilik: implementer backend |
| **DoD** | Migration berjalan maju dan mundur; nol endpoint baru; nol perubahan perilaku; laporan `task/report/backend/BE-LAB-70.md` |

### 6ak.2 `BE-LAB-71` — Dua data induk alasan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29 sore. **Ke-18 endpoint terbukti lewat HTTP** dengan akun sungguhan Kepala Instalasi Laboratorium — `VAL-140` `409`, `VAL-141`/`142` `422`, `system-flags` **`403`** bagi kepala instalasi, `ILike` PostgreSQL berjalan; Swagger 18 endpoint, nol `DELETE`. **Langkah rilis 20.7 butir 3 terlaksana:** izin diberikan (Kepala Instalasi `Read`/`Create`/`Update`; System Administrator `Read`/`SystemFlag`), dan kedua daftar terisi nilai usulan 20.8 atas nama kepala instalasi — `SAMPEL-TERTUKAR`, `SALAH-KETIK`, `SHIFT-TUNGGAL`. *Semula `SELESAI DENGAN BATAS VERIFIKASI`: harness 33/33, HTTP tertahan migration.* Lihat [`BE-LAB-71.md`](../task/report/backend/BE-LAB-71.md) bagian 8 |
| **Gelombang** | `MVP-9a` |
| **Outcome** | Kepala instalasi dapat mengisi dan mengelola daftar alasan pengembalian dan daftar alasan pengecualian; admin sistem sendirian yang menyetel *wajib catatan* |
| **Requirement/decision** | `FR-15.12`; `LAB-DEC-082`, `LAB-DEC-138`, `LAB-DEC-003`, `LAB-DEC-019`; 20.10 butir 4 |
| **Kontrak** | `r34` bagian 29.6; `LAB-VAL-v1` `r12` `VAL-140`..`VAL-142`; `LAB-PERM-v1` rev 11 bagian 13.2-13.3 |
| **Reuse** | Permukaan baseline `LabOrganismController` (`r31`) dan `LabOrganismService` di `LabMicrobiologyMasterDataService.cs`; aksi `SystemFlag` dan `PUT /{id}/system-flags` dari `LabRejectionReasonController` |
| **Cakupan** | `LabResultCorrectionReasonController.cs` dan `LabFourEyesExceptionReasonController.cs` — **sembilan endpoint masing-masing**, nol `DELETE`, setiap endpoint dengan `[AccessAction]` dan `[AccessPermission]` berpasangan; dua service di `LabResultReasonMasterDataService.cs`; satu set DTO di `LabResultReasonMasterDataDtos.cs` — **`UpdateRequest` tanpa `IsActive`**, `CreateRequest` tanpa `requiresNote`; `GET /options` hanya alasan aktif; registrasi DI di `Program.cs`. **Nol seeder** |
| **Dependency** | `BE-LAB-70` |
| **Acceptance criteria** | `VAL-140` kode ganda `409`; `VAL-141` kode berhuruf kecil `422`; `VAL-142` mengubah kode `422`; `requiresNote` pada `POST` diabaikan; `system-flags` oleh pengguna tanpa `SystemFlag` → `403`; alasan nonaktif **tidak** muncul pada `/options` |
| **Verifikasi** | Startup Development lolos `PermissionRegistryValidator`; Swagger memuat **18** endpoint di bawah dua tag `r34` 29.6 dan **nol** `DELETE`; panggilan sungguhan dengan akun kepala instalasi dan akun admin |
| **Risiko/pemilik** | **Rendah-sedang.** Jebakannya menyalin `IsActive` pada `UpdateRequest` dari pola Organisme — jebakan yang ditemukan `FE-LAB-24` dan sengaja ditutup desain. Pemilik: implementer backend |
| **DoD** | 18 endpoint berjalan; `VAL-140`..`VAL-142` ditegakkan; nol hapus; nol seeder; laporan `BE-LAB-71.md` |

### 6ak.3 `BE-LAB-72` — Pembaca kewenangan dari kredensial Human Resource

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29. `LabClinicalPrivilegeResolver` dan `LabClinicalPrivilegeCodes` berdiri; build 0 error tanpa warning baru; **43 dari 43 skenario lolos** pada harness EF InMemory — delapan sebab dengan delapan pesan berbeda, tanggal WIB inklusif (23.50 WIB tanggal 30 diterima, 00.05 WIB tanggal 1 ditolak), fail-closed pada tiga jalur, nol tulisan ke Human Resource, dan `AC-239` dua penempatan. **Temuan yang menentukan aturan tanggal:** Human Resource menyimpan tanggal sebagai tanggal kalender berlabel tengah malam UTC, sehingga yang dibandingkan adalah tanggal, bukan jam. `For(disiplin, jenis)` sudah dibuat sekarang supaya resolver **nol perubahan** saat Mikrobiologi masuk. Terjemahan SQL belum teramati di PostgreSQL — pemakainya `BE-LAB-73`. Lihat [`BE-LAB-72.md`](../task/report/backend/BE-LAB-72.md) |
| **Gelombang** | `MVP-9a` |
| **Outcome** | Satu tempat yang menjawab *"apakah orang ini ditunjuk memvalidasi atau merilis hasil Patologi Klinik hari ini, dan bila tidak, kenapa"* — **selalu menolak** bila datanya kosong atau tidak terbaca |
| **Requirement/decision** | `FR-15.4`, `FR-15.5`; `LAB-DEC-142`, `LAB-DEC-143`, `LAB-DEC-148`, `LAB-DEC-150`; 20.10 butir 7-8 |
| **Kontrak** | `LAB-INT-v1` `r4` `INT-07`; `LAB-VAL-v1` `r12` `VAL-128` dan 14.2; `02-backend-architecture.md` 20.4 `LabClinicalPrivilegeResolver` |
| **Reuse** | **Pola membaca** `OperatingRoomCredentialResolver.cs:15-42` — `WfpClinicalPrivilege` `AsNoTracking`, status, dan masa berlaku. **Pola memutuskannya tidak ditiru**: resolver itu tidak memfilter kode dan tidak memblokir data kosong. Syarat kelayakan penempatan dari `AccessPermissionService.cs:144-176` |
| **Cakupan** | `LabClinicalPrivilegeResolver.cs` — `ResolveAsync(userId, discipline, kind, at)` dan `ResolveActingPositionAsync(userId, action)`; `Constants/LabClinicalPrivilegeCodes.cs` berisi **usulan** `LAB-VAL-PK` dan `LAB-REL-PK`. Aturan: cocok kode, `IsDelete = false`, `IsActive = true`; hanya baris yang masa berlakunya mencakup **hari tindakan menurut zona waktu rumah sakit, tanggal akhir inklusif**; satu baris `Suspended`, `Revoked`, atau `IsClinicalServiceBlocked` → tolak; satu `Active` → terima beserta `PrivilegeId`; selebihnya satu dari delapan `LabPrivilegeDenial`. Galat pembacaan dilempar sebagai pengecualian tersendiri yang **dipetakan `503` oleh pemanggil**. Registrasi DI |
| **Dependency** | `BE-LAB-70` |
| **Acceptance criteria** | `AC-229`, `AC-230`, `AC-233` pada tingkat resolver; `AC-232`; `VAL-128` tanggal inklusif, pembacaan gagal, dan kode belum ada di katalog; `AC-239` dua penempatan — **`testing/acceptance-test-matrix.md` amandemen 2026-09-25** |
| **Verifikasi** | Uji per keadaan dengan data penunjukan dari tabel *Data uji tambahan* pada matriks uji: delapan sebab penolakan menghasilkan delapan sebab berbeda; penunjukan berakhir 30 September diterima pukul 23.50 WIB tanggal 30 dan ditolak pukul 00.05 WIB tanggal 1. **Kode pada test memakai konstanta**, tidak ditulis ulang. Tinjauan kode: nol `Add`/`Update`/`Remove` pada entity Human Resource |
| **Risiko/pemilik** | **Tinggi — inilah penjaga keselamatan utama epic ini.** Tiga jebakan: menyalin keputusan `NotAvailable` Kamar Operasi yang **mengizinkan** data kosong; membandingkan tanggal sebagai jam UTC sehingga penunjukan habis tujuh belas jam terlalu cepat; dan menyimpan salinan atau cache penunjukan. **Nilai konstanta kode belum final** sampai `LAB-COORD-016` — hanya konstanta yang berubah. Pemilik: implementer backend; nilai kode: pemilik `human-resource` |
| **DoD** | Delapan sebab teruji; fail-closed terbukti pada tiga jalur (akun tanpa tenaga kerja, nol baris, pembacaan gagal); nol tulisan ke Human Resource; laporan `BE-LAB-72.md` |

### 6ak.4 `BE-LAB-73` — Validasi hasil dan penjaga Reopen

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-10-06: validasi berhasil, penolakan lapis orang, `AC-238`, `VAL-136`, dan balapan dua validasi (`200`/`409`, tepat satu riwayat) teramati lewat HTTP asli terhadap PostgreSQL devYoga. Lihat [`BE-LAB-73.md`](../task/report/backend/BE-LAB-73.md) bagian 8. *Sebelumnya ⚠ `SELESAI DENGAN BATAS VERIFIKASI` —* 2026-09-29 — `LabResultValidationService.ValidateAsync`, `POST /{id}/result/validate` (`Validate`), penjaga Reopen `VAL-136` dengan `Version` naik, dan tujuh ruas validasi pada respons kelengkapan. Build 0 error tanpa warning baru; startup lolos, registri **1573**; **38/38** pada harness EF InMemory — urutan 20.4 (Draft tanpa kewenangan membaca *"belum Final"*, bukan `403`), lapis orang `403`/`503`, empat mata, penanda berbunyi persis 20.10 butir 5, `AC-239`, dan tiga balapan selalu satu `200` + satu `409`; tujuh panggilan HTTP penolakan lolos tanpa menulis data. **Belum lewat HTTP:** jalur berhasil, lapis orang, `VAL-136`, dan balapan sungguhan — butuh aksi `Validate` diberikan, penunjukan Human Resource, dan hasil PK Final, yang seluruhnya menulis ke database bersama. Lihat [`BE-LAB-73.md`](../task/report/backend/BE-LAB-73.md) |
| **Gelombang** | `MVP-9b` |
| **Outcome** | Dokter berkewenangan laboratorium yang ditunjuk dapat memvalidasi hasil Patologi Klinik yang Final; analis tidak dapat lagi Reopen sesudah validasi; dua tindakan bersamaan tidak dapat sama-sama berhasil |
| **Requirement/decision** | `FR-15.1`, `FR-15.3` bagian validasi, `FR-15.5`, `FR-15.7`, `FR-15.15`; `LAB-DEC-003`, `LAB-DEC-135`, `LAB-DEC-142`, `LAB-DEC-150` |
| **Kontrak** | `r34` 29.2-29.3; `LAB-VAL-v1` `r12` `VAL-124`..`VAL-130`, `VAL-132`, `VAL-136`; `LAB-PERM-v1` rev 11 bagian 13.2-13.6; `LAB-STATE-v1` `r5` 7.2-7.3 |
| **Reuse** | `BuildCompletionResponse` dan pola Final/Reopen `LabExaminationService`; pola riwayat `LabTransitionHistory` pada Reopen (`LabExaminationService.cs:1076-1088`) — termasuk **wajib `Include(LabOrder)`** supaya `EncounterId` tidak jatuh ke `Guid.Empty` |
| **Cakupan** | `LabResultValidationService.cs` baru dengan `ValidateAsync` — urutan pemeriksaan persis `02-backend-architecture.md` 20.4; tujuh kolom validasi, snapshot jabatan dari `ResolveActingPositionAsync`, `ValidatedByPrivilegeId`, satu baris riwayat `ValidateResult`; `Version` naik; `DbUpdateConcurrencyException` → `409`. Endpoint `POST /{id}/result/validate` dengan `[AccessAction("Validate", ...)]` dan `[AccessPermission("LabExaminationResult", "Validate")]`. `ReopenResultAsync`: `VAL-136`, `Version` naik, bentrokan → `409`. `BuildCompletionResponse`: ruas validasi dan `validationExceptionMarker` **berbunyi persis** 20.10 butir 5. Registrasi DI |
| **Dependency** | `BE-LAB-71`, `BE-LAB-72`, `BE-LAB-67` |
| **Acceptance criteria** | `AC-196`, `AC-197`, `AC-01`, `AC-215`, `AC-216`, `AC-229`, `AC-230`, `AC-233`, `AC-238`, `AC-239`; `VAL-125`, `VAL-126`, `VAL-127`, `VAL-130`, `VAL-132`; **konkurensi Reopen lawan Validasi** |
| **Verifikasi** | Panggilan sungguhan terhadap aplikasi berjalan dengan akun analis, dokter A, dan akun tanpa `WorkforceProfileId`; uji konkurensi berpasangan membuktikan satu `200` dan satu `409`, dan **nol** baris dengan `ValidatedAt` terisi sementara `FinalizedAt` kosong |
| **Risiko/pemilik** | **Tinggi.** Tiga jebakan: memeriksa kewenangan **sebelum** keadaan hasil sehingga pesan menyesatkan; lupa menaikkan `Version` pada Reopen sehingga balapan 20.1 tetap terbuka; dan menyusun bunyi penanda sendiri berbeda dari yang disetujui. Pemilik: implementer backend |
| **DoD** | Validasi berjalan; aturan-aturannya ditegakkan; Reopen terjaga; laporan `BE-LAB-73.md` |

### 6ak.5 `BE-LAB-74` — Rilis, pendaftaran rekam medis, dan penjaga batal

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-10-06: rilis berhasil lewat HTTP asli (Hemoglobin oleh dr. Bima, alasan pengecualian) dengan tepat satu `MrcClinicalDocumentIntegrity` tertanda tangan dan terkunci. Lihat [`BE-LAB-74.md`](../task/report/backend/BE-LAB-74.md) bagian 8. *Sebelumnya ⚠ `SELESAI DENGAN BATAS VERIFIKASI` —* 2026-09-29 — `ReleaseAsync`, `POST /{id}/result/release` (`Release`; registri **1574**, nol pemegang), `VAL-143` pada `CancelAsync`, dan lima ruas rilis. **Rilis atomik:** dokumen rekam medis didaftarkan **sebelum** kolom rilis diubah, lalu satu `SaveChangesAsync`; kegagalan pendaftaran meninggalkan `DbContext` bersih — nol `ReleasedAt`, nol riwayat, nol dokumen. Pasien dari kunjungan order; `JenisYangDitegakkan` tidak disentuh. Build 0 error tanpa warning baru; harness **28/28** (tepat satu dokumen `Signed`/`LockedAt` = waktu rilis, `VAL-137`, kunjungan tertutup, `AC-02`, balapan dua rilis, rekonsiliasi `INT-08`) dan regresi `BE-LAB-73` **38/38**; lima penolakan HTTP tanpa menulis data. **Belum lewat HTTP:** rilis yang berhasil dan baris rekam medisnya di PostgreSQL — dev nol punya hasil tervalidasi. Lihat [`BE-LAB-74.md`](../task/report/backend/BE-LAB-74.md) |
| **Gelombang** | `MVP-9b` |
| **Outcome** | Hasil tervalidasi dapat dirilis oleh orang kedua yang ditunjuk, dan pada detik yang sama menjadi dokumen tertanda tangan dan terkunci di rekam medis pasien — **atau tidak sama sekali** |
| **Requirement/decision** | `FR-15.2`, `FR-15.3` bagian rilis, `FR-15.5` bagian perilis, `FR-15.8`, `FR-15.13`; `LAB-INH-007`, `LAB-DEC-017`, `LAB-DEC-120`; 20.10 butir 1, 3, 6, 10 |
| **Kontrak** | `r34` 29.2, 29.3, 29.7; `LAB-VAL-v1` `r12` `VAL-131`, `VAL-133`, `VAL-137`, `VAL-143`; `LAB-INT-v1` `r4` `INT-08` |
| **Reuse** | `ClinicalDocumentIntegrityService.RegisterSignedAsync` (`ClinicalDocumentIntegrityService.cs:200-234`) **apa adanya**; penanganan gagal-pendaftaran `ConsultationFinalizationService.cs:180-203` milik Farmasi |
| **Cakupan** | `ReleaseAsync`: tujuh kolom rilis, satu baris riwayat `ReleaseResult`, lalu `RegisterSignedAsync(LaboratoryResult, examination.Id, PatientId dari kunjungan order, LabOrder.EncounterId, perilis sebagai penulis dan penanda tangan, perangkat, alamat jaringan, waktu rilis)` — **seluruhnya satu `SaveChangesAsync`**. `InvalidOperationException` pendaftaran → `422` `VAL-137`, nol yang tersimpan; pelanggaran unik → `409`. Endpoint `POST /{id}/result/release` (`Release`). `BuildCompletionResponse`: `IsReleased` dari `ReleasedAt` bagi Patologi Klinik, `DeliveryBlockedReason` kosong bila dirilis, `releaseExceptionMarker`. `CancelAsync`: `VAL-143` |
| **Dependency** | `BE-LAB-73` |
| **Acceptance criteria** | `AC-217` bagian rilis, `AC-198` bagian backend, `AC-231`; `VAL-131`, `VAL-133`, `VAL-143`; ketiga skenario `INT-08` — berhasil, gagal, kunjungan tertutup; konkurensi dua rilis |
| **Verifikasi** | Rilis satu hasil → **tepat satu** baris `MrcClinicalDocumentIntegrity` `LaboratoryResult`, `Signed`, `LockedAt` = waktu rilis, penulis = perilis. Rilis dengan kunjungan tidak sah → basis data **tidak berubah sama sekali**. Rekonsiliasi `INT-08`: jumlah pemeriksaan ber-`ReleasedAt` sama dengan jumlah baris `LaboratoryResult` |
| **Risiko/pemilik** | **Tinggi.** Tiga jebakan: memanggil `SaveChangesAsync` **sebelum** pendaftaran sehingga rilis tersimpan tanpa dokumen; mengambil `PatientId` dari tempat selain kunjungan order; dan menambah `LaboratoryResult` ke `JenisYangDitegakkan` milik Rekam Medis. Pemilik: implementer backend; perilaku Rekam Medis: pemilik `rekam-medis` |
| **DoD** | Rilis atomik terbukti pada jalur gagal; penjaga batal berjalan; laporan `BE-LAB-74.md` |

### 6ak.6 `BE-LAB-75` — *Kembalikan ke analis*

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-10-06: pengembalian berhasil lewat HTTP asli (Leukosit oleh dr. Bima, BTA oleh dr. Nabila); riwayat validasi lama utuh di `LabTransitionHistory`. Lihat [`BE-LAB-75.md`](../task/report/backend/BE-LAB-75.md) bagian 8. *Sebelumnya ⚠ `SELESAI DENGAN BATAS VERIFIKASI` —* 2026-09-29 — `ReturnToAnalystAsync` dan `POST /{id}/result/return` (`Return`; registri **1575**, nol pemegang). Urutan `VAL-126` → `127` → `134` → lapis orang `VAL-138` (kode validasi **atau** rilis) → `VAL-135`. Kolom validasi dan `FinalizedAt` dikosongkan, `ReopenCount` tetap, `Version` naik, satu riwayat `ReturnResultToAnalyst` berkode alasan; **baris `ValidateResult` lama utuh sampai ke setiap ruasnya** — service hanya menambah riwayat. Build 0 error tanpa warning baru; harness **20/20**; regresi `BE-LAB-73` 38/38 dan `BE-LAB-74` 28/28; lima penolakan HTTP tanpa menulis data. **Belum lewat HTTP:** pengembalian yang berhasil — dev nol punya hasil tervalidasi. Lihat [`BE-LAB-75.md`](../task/report/backend/BE-LAB-75.md) |
| **Gelombang** | `MVP-9b` |
| **Outcome** | Hasil tervalidasi yang ternyata keliru sebelum dirilis dapat dikembalikan beralasan tanpa menghapus jejak siapa yang pernah memvalidasinya |
| **Requirement/decision** | `FR-15.6`; `LAB-DEC-138` |
| **Kontrak** | `r34` 29.2-29.3; `LAB-VAL-v1` `r12` `VAL-134`, `VAL-135`, `VAL-138`; `LAB-STATE-v1` `r5` 7.2 |
| **Reuse** | `LabResultValidationService` (`BE-LAB-73`); pola `ReasonCode` riwayat penolakan wadah |
| **Cakupan** | `ReturnToAnalystAsync`: kolom validasi dan `FinalizedAt`/`FinalizedByUserId` dikosongkan, `ReopenCount` **tidak** naik, satu baris riwayat `ReturnResultToAnalyst` dengan `ReasonCode` = kode alasan dan `ReasonNote` bila wajib; baris `ValidateResult` **tidak disentuh**; lapis orang: kode validasi **atau** rilis; `Version` naik. Endpoint `POST /{id}/result/return` (`Return`) |
| **Dependency** | `BE-LAB-74` — jalur `409` untuk hasil yang sudah dirilis membutuhkan rilis berdiri |
| **Acceptance criteria** | `AC-205`, `AC-206`, `AC-207`; `VAL-138` |
| **Verifikasi** | Sesudah pengembalian, riwayat memuat baris validasi lama **dan** baris pengembalian; nol pemberitahuan; nol versi bernomor |
| **Risiko/pemilik** | **Sedang.** Jebakannya menghapus atau mengubah baris riwayat validasi supaya riwayat "bersih". Pemilik: implementer backend |
| **DoD** | Pengembalian berjalan; riwayat utuh; laporan `BE-LAB-75.md` |

### 6ak.7 `BE-LAB-76` — Ruas baca: pengesah, keadaan hasil, label order

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29. Ruas pengesah, `resultStatus`, kedua penanda, `deliveryBlockedReason`, dan `resultEnteredByUserId` pada lembar hasil dan `GET /{id}/result` — nama pelaku **satu kueri** untuk seluruh baris (18 dan 4 baris sama-sama 5 kueri), penanda dan `resultStatus` dari **penyusun yang sama** dengan respons tindakan. `resultProgress` pada daftar Pemeriksaan Patologi Klinik dan detail order lewat `LabOrderResultProgressRules` — satu definisi *pemeriksaan yang dihitung* (tidak terhapus, tidak gugur, tidak batal; rancangan 22 langkah 3), satu kueri per halaman. **`orderStatus` tak tersentuh.** Harness **16/16**; regresi `BE-LAB-69` 31/31 (lembar tetap 8 kueri), `73`/`74`/`75` utuh; seluruh jalur baca terbukti **lewat HTTP terhadap PostgreSQL**. Lihat [`BE-LAB-76.md`](../task/report/backend/BE-LAB-76.md) |
| **Gelombang** | `MVP-9b` |
| **Outcome** | Halaman hasil dan daftar Pemeriksaan dapat menampilkan siapa yang mengesahkan, keadaan setiap hasil, dan label order — tanpa layar menyimpulkan apa pun sendiri |
| **Requirement/decision** | `FR-15.10`, `FR-15.14`; `LAB-DEC-008`, `LAB-DEC-080`, `LAB-DEC-120`, `LAB-DEC-135` |
| **Kontrak** | `r34` 29.3 dan 29.5 |
| **Reuse** | `GetResultFormAsync`, `GetResultSheetByOrderAsync` (`BE-LAB-69`); daftar Pemeriksaan `LabMonitoringService`; detail order `LabOrderService` |
| **Cakupan** | Ruas `resultStatus`, validasi, rilis, dan kedua penanda pada `LabExaminationResultFormResponse` dan jalur baca per order, ditambah `resultEnteredByUserId`; nama pelaku dibaca **berkelompok dalam satu kueri** untuk seluruh baris; `resultProgress` pada `GET /lab-monitoring/clinical-pathology` dan `GET /lab-orders/{id}` — **nol kolom tersimpan** |
| **Dependency** | `BE-LAB-75`, `BE-LAB-69` |
| **Acceptance criteria** | `AC-08`, `AC-198`, `AC-199`; bagian baca `AC-02` dan `AC-239` |
| **Verifikasi** | Log kueri: nama pelaku satu kueri untuk 18 baris; order dengan satu pemeriksaan batal dan sisanya dirilis → `AllReleased`; `orderStatus` **tidak berubah** oleh rilis mana pun |
| **Risiko/pemilik** | **Sedang.** Dua jebakan: satu kueri nama per baris; dan menyetel `LabOrderStatus.Completed` saat seluruh pemeriksaan dirilis — itu `LAB-CONFLICT-014` yang **belum diputuskan**. Pemilik: implementer backend |
| **DoD** | Ruas terisi; `resultProgress` benar pada tiga keadaan; `orderStatus` tak tersentuh; laporan `BE-LAB-76.md` |

### 6ak.8 `BE-LAB-77` — Antrean validasi dan Daftar Kerja

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-29, laporan ditutup 2026-09-30. `GET /lab-worklists/validation-queue` dengan `stage` wajib (`VAL-139`), Patologi Klinik saja — disiplin dibaca sama dengan tindakan validasi (order, lalu katalog pemeriksaan) — cito lalu paling lama menunggu; tahap disaring **`HasResultStatus`**, cermin `DeriveResultStatus`, dan `referenceFlag` dari penghitung halaman hasil — **6/6 baris identik** dengan `GET /{id}/result`; 6 kueri per halaman berapa pun barisnya. `BelumSelesai()` mengeluarkan `ReleasedAt != null` — `AC-17` terbukti pada harness. Order yang ditandai selesai manual **tetap** masuk antrean. Nol aksi baru; registri tetap 1575. Harness **21/21**; regresi `69`/`72`..`76` utuh; **HTTP terhadap PostgreSQL:** `VAL-139` `422`, kedua tahap `200`, `401`, dan `403` yang sama pada ketiga daftar bagi jabatan tanpa `LabWorklist : Read`. Antrean berisi dan `AC-17` lewat HTTP belum teramati — dev nol punya hasil PK Final maupun hasil dirilis. Lihat [`BE-LAB-77.md`](../task/report/backend/BE-LAB-77.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-29* |
| **Gelombang** | `MVP-9b` |
| **Outcome** | Pemvalidasi dan perilis melihat hasil yang menunggu mereka, cito lebih dulu; pemeriksaan yang sudah dirilis tidak lagi tercatat terlambat |
| **Requirement/decision** | `FR-15.9`, `FR-15.11`; `LAB-DEC-135` butir 2; `AC-17` |
| **Kontrak** | `r34` 29.4, 29.8; `LAB-VAL-v1` `r12` `VAL-139` |
| **Reuse** | `LabWorklistService` — `TerapkanPenyaringBersama`, pola `GET /cito-overdue` |
| **Cakupan** | `GET /lab-worklists/validation-queue` dengan `LabValidationQueueQuery` (`stage` wajib) dan `LabValidationQueueItemResponse`; disiplin selalu Patologi Klinik; urutan cito lalu paling lama menunggu; `VAL-139`. `BelumSelesai()` mengeluarkan `ReleasedAt != null` |
| **Dependency** | `BE-LAB-76` — memakai turunan `resultStatus` yang sama |
| **Acceptance criteria** | `AC-196` bagian antrean, `AC-17`; `VAL-139` |
| **Verifikasi** | Kalium cito terlambat lalu dirilis → hilang dari `/cito-overdue` dan `/pending`; hasil Mikrobiologi Final **tidak** muncul di antrean |
| **Risiko/pemilik** | **Rendah.** Jebakannya menurunkan keadaan antrean dengan rumus berbeda dari `resultStatus`. Pemilik: implementer backend |
| **DoD** | Antrean berjalan; Daftar Kerja menyesuaikan; laporan `BE-LAB-77.md` |

### 6ak.9 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Validasi dan rilis Mikrobiologi dan Patologi Anatomi | `S4d`, `S4e` — pemegangnya belum ditetapkan (`DEC-LAB-011` sisa) |
| Penanda `KRITIS`, formulir pelaporan | `S5` |
| Koreksi sesudah rilis | `S6` — `DEC-LAB-014`, `DEC-LAB-019` |
| Cetakan *Validasi oleh* dan *Otorisasi oleh* | `S17` |
| Peringatan satu pemegang per shift | Ditunda — `02-backend-architecture.md` 20.9 |
| Mengubah `PUT /lab-orders/{id}/complete` | `LAB-CONFLICT-014` belum diputuskan |
| Endpoint *"kewenangan saya"*, tombol validasi massal | Ditolak desain 20.9 |

*Diperbarui 2026-09-25 malam:* baris *Mengubah `PUT /lab-orders/{id}/complete`* di atas kini
diputuskan `LAB-DEC-154` dan menjadi **`BE-LAB-81`** (6am.1), gelombang `MVP-9e` — kontraknya disetujui
2026-09-25.

### 6ak.10 Langkah rilis `MVP-9d` — **`BLOCKED`**, bukan task programmer

> **Ringkasan 2026-12-08:** `BLOCKED` untuk go-live; uji dev lulus 2026-10-06 (Hemoglobin `000001`, dr. Bima); penahan tersisa sesudah closure pass putaran 39 (`LAB-DEC-310`..`317`, `BR-159`): jawaban **`LAB-REQ-027`** (kode di katalog Human Resource, `LAB-COORD-016`) dan **`LAB-REQ-028`** (nama pemegang validasi kedua; konfirmasi klinis prosedur hasil keliru dan buku nilai kritis). Kedua naskah ditulis 2026-12-08, belum dikirim. `LAB-OPEN-044`/`UNK-P14-03` tidak lagi menahan (`LAB-DEC-314`); go-live per disiplin dinyatakan Kepala Instalasi (`LAB-DEC-317`).

Mengikuti `02-backend-architecture.md` 20.7. **Kode `MVP-9a`/`MVP-9b` boleh sudah dideploy** —
tanpa langkah di bawah, resolver menolak setiap validasi dan rilis.

| Langkah | Pemilik | Menunggu | Bukti |
|---:|---|---|---|
| 1 | Kepala instalasi mengisi kedua daftar alasan lewat layarnya — sekurang-kurangnya satu baris aktif masing-masing, dari usulan `02-backend-architecture.md` 20.8 | Konfirmasi isi awal oleh kepala instalasi | Layar data induk |
| 2 | Pemilik Human Resource menambah dua kode Patologi Klinik ke katalog — **nilainya sama persis** dengan `LabClinicalPrivilegeCodes` | **`LAB-COORD-016`** — diajukan lewat **`LAB-REQ-027`** (`LAB-DEC-311`; naskah ditulis 2026-12-08, belum dikirim); dipasang lewat jalur milik Human Resource | Katalog Human Resource |
| 3 | Penunjukan dicatat pada kredensial Human Resource: dr. Bima Prasetya, Sp.PK untuk validasi; **sekurang-kurangnya satu pemegang validasi Patologi Klinik lain** (`LAB-DEC-152`); pemegang rilis — dokter **atau** pejabat non-dokter (`LAB-DEC-153`) | ~~`DEC-LAB-018`, `DEC-LAB-011` sisa~~ — ✅ tertutup 2026-09-25. Kini menunggu **penetapan nama** oleh dr. Bima lewat **`LAB-REQ-028`** butir 1 (`LAB-DEC-313`). Perilis: ~~`LAB-OPEN-044`~~ tidak lagi menahan — sementara kode rilis hanya dicatat pada dokter pemegang kode validasi PK (`LAB-DEC-314`) | Layar kredensial Human Resource; **dua** pemegang validasi PK tercatat |
| 4 | Admin membaca jabatan dokter berkewenangan laboratorium dan jabatan calon perilis, lalu memberi `Validate`, `Release`, `Return`, `LabWorklist : Read`, dan hak baca kedua daftar alasan — **hanya** kepada jabatan itu | ~~`UNK-P14-03`~~, ~~`LAB-OPEN-044`~~ — sementara dijawab `LAB-DEC-314` (jabatan dokter pemegang kode validasi PK); ~~`DEC-LAB-017`~~ dan ~~`LAB-OPEN-045`~~ — dijawab `LAB-DEC-316` dan `LAB-DEC-315`, berlaku sesudah konfirmasi tertulis `DR-LAB-001` (**`LAB-REQ-028`** butir 3–4). Izin juga memuat `LabOrder : Read` dan `LabExamination : Read` (temuan 2026-10-06) | Layar Akses Role; **nol analis** di daftar `Validate` |
| 5 | Satu hasil uji divalidasi, dirilis, dan diperiksa baris rekam medisnya | Langkah 1-4; go-live dinyatakan dr. Bima selaku Kepala Instalasi sesudah Yoga memeriksa daftar periksa `BR-159` (`LAB-DEC-317`) | Laporan rilis |

**Wajib terjawab sebelum langkah 4:** `LAB-CONFLICT-014` — supaya layar tidak menampilkan dua
*Selesai* berbeda arti; dan — **diusulkan** — pertanyaan klinis *bolehkah `S4` dipakai sebelum
koreksi `S6` berdiri* (`04-prd-to-mvp.md` 21.7), yang belum ber-Decision ID.

> **Diperbarui 2026-09-25 malam (6am).** `LAB-CONFLICT-014` **terjawab** `LAB-DEC-154`; yang kini
> wajib ada sebelum langkah 4 adalah **`BE-LAB-81` terpasang**. Pertanyaan pemakaian sebelum `S6`
> terjawab `LAB-DEC-155` — **boleh**, hasil resmi = Tervalidasi dan Dirilis; sisanya
> **`LAB-OPEN-045`**, diusulkan menahan langkah 4.
>
> **Diperbarui 2026-12-08 (closure pass putaran 39, decision log rev 152).** `LAB-OPEN-045` dijawab `LAB-DEC-315`
> (prosedur manual hasil keliru) dan `DEC-LAB-017` dijawab `LAB-DEC-316` (buku pelaporan nilai kritis manual); keduanya
> **berlaku sesudah konfirmasi tertulis `DR-LAB-001`** dan menjadi syarat langkah 4. `LAB-OPEN-044` tidak lagi menahan
> (`LAB-DEC-314`). Daftar periksa go-live lengkap: `BR-159`.

**Larangan:** kebijakan `Validate`, `Release`, `Return` **tidak boleh disalin** dari pemegang
`LabExaminationResult : Update` — itu memberi analis kewenangan validasi tanpa satu pun galat.

> **Setup uji di devYoga 2026-10-06** (disetujui pemilik modul; **bukan** rilis sungguhan). Langkah 2: empat kode
> `LAB-VAL-PK`, `LAB-REL-PK`, `LAB-VAL-MB`, `LAB-REL-MB` ditambahkan ke `MstClinicalPrivilegeCatalog` **lewat SQL bertransaksi**
> (uji kering dulu) — **API katalog HR tidak dapat menetapkan kode**: `GenerateCodeAsync` selalu membangkitkan
> `CPC-RSMMC-#####`, sehingga *"nilainya sama persis"* mustahil lewat layar HR. **Temuan untuk `LAB-COORD-016`:** HR perlu
> menerima kode manual, atau Lab mengikuti kode bangkitan. Langkah 3: kredensial lewat API HR — dr. Bima `LAB-VAL-PK`/`LAB-REL-PK`,
> dr. Nabila `LAB-VAL-MB`/`LAB-REL-MB`, aktif sejak 2026-10-01; **pemegang kedua belum ditetapkan** (`LAB-DEC-152`). Langkah 4:
> `Validate`/`Release`/`Return` dan `LabWorklist : Read` (+ baca kedua daftar alasan) lewat API Akses Role kepada **Kepala Instalasi
> Laboratorium** (35 → 39) dan **Dokter Penanggung Jawab Laboratorium** (10 → 16; dr. Nabila, dr. Aditya Sp.PK, dr. Citra Sp.PA) — set lama
> dikirim ulang utuh, nol kebijakan tersembunyi; **nol analis** di daftar `Validate`. Satu hasil uji: Hemoglobin `LAB-RSMMC-000001` Final.
> Langkah terakhir (validasi dan rilis sungguhan lewat layar) menunggu sandi akun dokter.
>
> **Temuan uji 2026-10-06 — langkah 4 kurang dua izin baca.** Dokter berizin `Validate` tetap *Akses Ditolak* di Halaman Hasil
> karena jabatannya tidak memegang `LabOrder : Read` dan `LabExamination : Read`. Keduanya ditambahkan di dev atas persetujuan
> pemilik modul (41 dan 18 kebijakan), lalu Patologi Klinik **lulus uji nyata**: validasi, pengembalian, dan rilis Hemoglobin
> `LAB-RSMMC-000001` oleh dr. Bima, tercatat di `MrcClinicalDocumentIntegrity` (`FE-LAB-39.md` bagian 9). **Langkah 4 di sini
> wajib memuat kedua izin baca itu.**

## 6al. Gelombang `MVP-10` — `EPIC-LAB-16` validasi dan rilis hasil Mikrobiologi (`S4d-1`), 2026-09-25

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 21** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 22**. Gelombang ini **memperluas** `MVP-9`;
ia tidak merancang ulang apa pun. Seluruh yang dibangun `BE-LAB-70`..`BE-LAB-77` — tiga
tindakan, pembaca kewenangan, empat mata, batas transaksi, konkurensi, pendaftaran rekam medis,
dua daftar alasan — berlaku bagi Mikrobiologi **apa adanya**. Task di bawah hanya memuat yang
berubah.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r35`**, `LAB-VAL-v1` **`r13`**, `LAB-STATE-v1` **`r6`**, `LAB-INT-v1` **`r5`** — keempatnya **`approved` 2026-09-25**, beserta kelima butir `02-backend-architecture.md` 21.10 dan **perubahan bunyi `VAL-126`**. `LAB-PERM-v1` **rev 11** berlaku apa adanya — nol string hak akses baru |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-25 — *"Setujui keempat kontrak beserta lima butir di atas, termasuk perubahan bunyi VAL-126, lalu jalankan /plan-module-delivery untuk MVP-10a sampai MVP-10c. Gelombang ini baru bisa dikerjakan setelah MVP-9b selesai."* |
| Masukan | decisions **rev 76**; capability map **rev 5**; `LAB-RCG-001-r9` bagian 0D; `LAB-DA-001` **rev 9** bagian A6; `02-backend-architecture.md` **rev 11**; `04-prd-to-mvp.md` **rev 9** |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk desain — **pemakaian nyata tertahan** (6al.5) |
| Backend SHA | **`cfafad8d`** (branch `yoga`) — bergeser dari `31b12f07`. **Impact scan dijalankan:** 4 commit; yang berubah hanya `.github/workflows/integration-to-dev.yml` dan dokumen blueprint Laboratorium. **Nol berkas source** — rancangan bagian 21 tetap sahih |
| Frontend SHA | `0bcd15724` (branch `YogaV2`) — tidak bergeser |
| Hash masukan (sha256, LF) | Nilai penuh pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-10`* |
| Gelombang | `MVP-10a` backend — `BE-LAB-78`..`BE-LAB-80`; `MVP-10b` milik frontend (`FE-LAB-41`..`FE-LAB-43`); `MVP-10c` langkah rilis — **`BLOCKED`** (6al.5) |
| Prasyarat gelombang | **`MVP-9b` selesai** — ditegaskan pemilik modul saat menyetujui. Seluruh berkas yang disunting gelombang ini **dibuat atau diubah** `BE-LAB-72`..`BE-LAB-77`; mengerjakannya lebih dulu berarti menyunting berkas yang belum ada |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan
**pada waktu eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`,
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`). Roadmap ini tidak menggantikannya.

**Nol migration pada seluruh gelombang.** Ke-14 kolom `BE-LAB-70` sudah melayani setiap disiplin
per pemeriksaan. Task yang ternyata membutuhkan migration berarti cakupannya melenceng dari
bagian 21 — berhenti dan laporkan.

**Build lokal** memakai `-p:RunAnalyzers=False`; build penuh dengan analyzer melewati batas waktu.

**Data uji.** Pembuktian `BE-LAB-78` membutuhkan penunjukan kewenangan Mikrobiologi dan order
Mikrobiologi berkualifikasi `Definitif`, `Sementara`, dan kosong (tabel *Data uji tambahan*
matriks uji amandemen `S4d-1`). **Basis data pengembangan dipakai bersama** — menulis baris uji
ke sana butuh wewenang tersendiri dari pemilik modul pada saat task dikerjakan, bukan izin yang
diberikan roadmap ini.

**Kenapa `MVP-10a` boleh dikerjakan sebelum penahan pemakaian terjawab.** Alasannya sama dengan
`MVP-9` (6ak): penahannya menjawab **siapa** dan **kapan**, bukan **bentuk**. Resolver
fail-closed menolak setiap validasi Mikrobiologi `NotAppointed` selama kedua kode belum ada di
katalog Human Resource, sehingga deploy **tidak membuka** pemakaian sedikit pun.

**Satu perilaku berubah seketika sesudah deploy, dan itu disengaja** (21.7): `VAL-126` berhenti
menolak Mikrobiologi dengan pesan *"belum tersedia"*; penolakannya berganti menjadi `403` bersebab
dari lapis orang. Petugas yang mencoba memvalidasi hasil Mikrobiologi sebelum `MVP-10c` membaca
*"Anda belum ditunjuk sebagai pemegang kewenangan validasi Mikrobiologi"* — bukan lagi *"belum
tersedia"*.

**Satu temuan desain bagian 21 yang berlaku bagi `MVP-9a`, bukan gelombang ini:** migration Gizi
dan Farmasi menggeser `ApplicationDbContextModelSnapshot.cs`, sehingga migration `BE-LAB-70`
wajib dibangkitkan **di atas snapshot terbaru** pada saat task itu dikerjakan.

### 6al.1 `BE-LAB-78` — Validasi, rilis, dan pengembalian menerima Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-10-06: jalur berhasil lewat HTTP asli (dr. Nabila memvalidasi, mengembalikan, dan merilis BTA `LAB-RSMMC-000014`; dr. Bima pemegang kode PK ditolak `403` berkata *Mikrobiologi*; satu dokumen rekam medis) dan baris `S4` empat mata + konkurensi khusus Mikrobiologi pada harness **37/37**. Lihat [`BE-LAB-78.md`](../task/report/backend/BE-LAB-78.md) bagian 8. *Sebelumnya ⚠ `SELESAI DENGAN BATAS VERIFIKASI` —* 2026-09-30. `LAB-VAL-MB`/`LAB-REL-MB` (usulan) di `LabClinicalPrivilegeCodes.For`; Mikrobiologi masuk `LabReleasableDisciplines`; `EnsureReleasableAndRunning` mengembalikan disiplin pemeriksaan dan ketiga tindakan memakai kodenya (`AC-241`); `VAL-126` bunyi `r13`; `VAL-144` sesudah `VAL-127`, sebelum keadaan hasil dan kewenangan, pada validasi dan rilis saja. **Cacat log `BE-LAB-73`..`75` diperbaiki:** payload `Id` menimpa `UserId` pelaku di `LoggerService`. Harness **29/29** (`AC-241` pertama; `VAL-144` beserta urutan dan jalur Reopen; kosong diterima; `INV-53`; `INT-08` satu dokumen, nol untuk isolat); **HTTP terhadap PostgreSQL** pada jalur penolakan tanpa penulisan — PA `422` bunyi baru, BTA Final berkualifikasi kosong lolos sampai lapis orang. Enam baris harness lama berubah secara disengaja (`VAL-126` Mikrobiologi → `403`; laporan kini menghitung Mikrobiologi). **Batas:** jalur berhasil lewat HTTP menunggu `LAB-COORD-016`, penunjukan, dan kebijakan jabatan (`MVP-10c`). Lihat [`BE-LAB-78.md`](../task/report/backend/BE-LAB-78.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30; `MVP-9b` (`BE-LAB-73`..`77`) seluruhnya berdiri pada kode dan `BE-LAB-72` ✅. Batas yang ikut terwarisi:* `BE-LAB-73`..`75` ⚠ — jalur berhasil validasi, rilis, dan *Kembalikan* belum teramati lewat HTTP (menunggu izin, penunjukan Human Resource, dan hasil Final di dev); pembuktian Mikrobiologi lewat HTTP akan membentur penahan yang sama. Aturan naiknya sama dengan `BE-LAB-74` sesudah `BE-LAB-73` ⚠. **`BE-LAB-82` ✅ datang lebih dulu (2026-09-30):** penjaga disiplin kini membaca `Constants/LabReleasableDisciplines.cs` — Mikrobiologi ditambahkan **di sana**, dan baris `VAL-126` `S4d-1` pada *Matriks — pemindahan tanpa perubahan perilaku* dibuktikan pada task ini. *Semula `MENUNGGU PENDAHULU` — `MVP-9b` selesai: `BE-LAB-73` (`LabResultValidationService`), `BE-LAB-74` (rilis dan pendaftaran rekam medis), `BE-LAB-75` (*Kembalikan*), serta `BE-LAB-72` (`LabClinicalPrivilegeCodes`, resolver)* |
| **Gelombang** | `MVP-10a` |
| **Outcome** | Dokter yang ditunjuk validasi **Mikrobiologi** dapat memvalidasi hasil Mikrobiologi yang Final; orang kedua yang ditunjuk rilis Mikrobiologi dapat merilisnya, dan pada saat yang sama **satu** dokumen tercatat di rekam medis pasien. Pemegang kode Patologi Klinik **ditolak**. Hasil `Sementara` **ditolak** dengan sebab yang terbaca |
| **Requirement/decision** | `FR-16.1`, `FR-16.2`, `FR-16.3`, `FR-16.5`; `LAB-DEC-085` (`INV-53`), `LAB-DEC-097`, `LAB-DEC-114` (`INV-52`), `LAB-DEC-143`, `LAB-DEC-148`, `LAB-DEC-152`, `LAB-DEC-153`; 21.10 butir 1, 2, 5 |
| **Kontrak** | `r35` 30.2; `LAB-VAL-v1` `r13` `VAL-126` bunyi baru dan `VAL-144`; `LAB-STATE-v1` `r6` 8.2-8.3; `LAB-INT-v1` `r5` 9.1-9.2 |
| **Reuse** | `LabResultValidationService` hasil `BE-LAB-73`..`75` — urutan pemeriksaan, empat mata, satu `SaveChangesAsync`, `Version`, pendaftaran `RegisterSignedAsync` — **apa adanya**. `LabClinicalPrivilegeResolver` (`BE-LAB-72`) **nol perubahan**: ia menerima disiplin sejak semula. Penjaga Final `VAL-120` (`BE-LAB-68`) sudah menolak simpan isolat dan antibiogram selama `FinalizedAt` terisi, sehingga `INV-53` **tidak butuh kode baru** |
| **Cakupan** | (1) `Constants/LabClinicalPrivilegeCodes.cs`: dua konstanta **usulan** `LAB-VAL-MB` dan `LAB-REL-MB`, dan fungsi `For(disiplin, jenis)` yang **tidak mengembalikan kode apa pun** bagi Patologi Anatomi. Ketiga tindakan mengambil kode lewat `For(disiplin order pemeriksaan, jenis tindakan)` — **nol literal kode** tersisa di luar berkas konstanta. (2) Penjaga disiplin **menerima** Patologi Klinik dan Mikrobiologi; Patologi Anatomi → `422` dengan bunyi `VAL-126` **kata per kata**: *"Validasi dan rilis hasil Patologi Anatomi belum tersedia."* (3) Penjaga `Sementara`: Mikrobiologi dengan `ResultQualifier = Preliminary` → `422` `VAL-144` pada **validasi dan rilis**, diperiksa **sesudah** `VAL-127` dan **sebelum** `VAL-124`; kualifikasi **kosong diterima**; *Kembalikan* **tidak** diberi penjaga ini. (4) `LabExaminationService.BuildCompletionResponse`: `IsReleased` dari `ReleasedAt` **juga** bagi Mikrobiologi, dan `DeliveryBlockedReason` kosong bila dirilis — catatan *"Mikrobiologi tetap `false` sampai `S4d`"* diperbarui |
| **Dependency** | `BE-LAB-72`..`BE-LAB-75`. **Catatan urutan 2026-09-28:** bila `BE-LAB-82` (`MVP-11a`, 6an.1) selesai lebih dulu, penjaga disiplin sudah membaca `Constants/LabReleasableDisciplines.cs` — Mikrobiologi ditambahkan **di sana**, bukan pada penjaga di service. Satu himpunan, satu tempat |
| **Acceptance criteria** | `AC-241`, `AC-218`; `VAL-126` bunyi baru; `VAL-144` beserta jalur Reopen; `ARCH-GAP-LAB-10` (kualifikasi kosong → `200`); kedua baris `INV-53`; `INT-08` Mikrobiologi — seluruhnya baris matriks uji amandemen `S4d-1`. **Seluruh baris amandemen `S4` ikut berlaku bagi Mikrobiologi**: empat mata, dua lapis, konkurensi |
| **Verifikasi** | Panggilan sungguhan terhadap aplikasi berjalan (environment `Development`) dengan tiga akun samaran: dr. Nabila pemegang `LAB-VAL-MB`, dokter pemegang `LAB-VAL-PK` **saja**, dan perilis pemegang `LAB-REL-MB`. Urutan: dokter PK memvalidasi kultur urin → `403` berkata *Mikrobiologi*; dr. Nabila → `200`; hasil `Sementara` → `422` dan **nol kolom berubah**; rilis → **tepat satu** baris `MrcClinicalDocumentIntegrity` `LaboratoryResult` untuk pemeriksaan itu dan **nol** untuk isolatnya; tambah isolat sesudah validasi → `409` `VAL-120`. Tinjauan kode: `grep` literal `LAB-VAL-`/`LAB-REL-` hanya muncul di `LabClinicalPrivilegeCodes.cs` dan berkas uji |
| **Risiko/pemilik** | **Tinggi — ini penjaga keselamatan epic ini.** Empat jebakan: (a) **membuka penjaga disiplin tanpa memilih kode per disiplin** — pemegang kode Patologi Klinik lalu dapat memvalidasi Mikrobiologi tanpa satu galat pun, melanggar `LAB-DEC-152`; kedua perubahan wajib masuk **satu** task dan `AC-241` diuji **pertama**; (b) memilih kode dari jabatan pelaku, bukan dari disiplin order; (c) memeriksa `VAL-144` **sesudah** `VAL-128`, sehingga dokter membaca penolakan kewenangan alih-alih sebab sebenarnya; (d) memperlakukan kualifikasi kosong sebagai `Sementara` — membalik butir 2 yang disetujui. **Nilai kedua konstanta belum final** sampai `LAB-COORD-016`; hanya konstanta yang berubah. Pemilik: implementer backend; nilai kode: pemilik `human-resource` |
| **DoD** | Tiga tindakan menerima Mikrobiologi dengan kode Mikrobiologi; `VAL-126` bunyi baru dan `VAL-144` ditegakkan; nol migration; nol string hak akses baru; laporan `task/report/backend/BE-LAB-78.md` |

### 6al.2 `BE-LAB-79` — Pengesah pada respons hasil Mikrobiologi dan label order Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `GET /{id}/result/microbiology`: pengesah dari `ValidatedByUserId`/`ReleasedByUserId` (bukan pencetak atau penulis — `LAB-DEC-120`), `isReleased` dari `ReleasedAt`, sembilan ruas `r35` 30.3 dari turunan dan pembantu `BE-LAB-76`; nama analis, pemvalidasi, dan perilis **satu kueri** (`ReadActorNamesAsync`). `resultProgress` pada daftar dan detail order bagi disiplin `LabReleasableDisciplines` — kini PK dan Mikrobiologi; `orderStatus` tak tersentuh. Harness **13/13** — tiga titik baca lewat validasi dan rilis sungguhan, 6 = 6 = 6 kueri, `AC-199` Mikrobiologi; **HTTP terhadap PostgreSQL** keempat jalur baca (`AC-183`, LAB-RSMMC-000014 `InProgress`, PA kosong, PK tak berubah). Dua baris harness `BE-LAB-76` berubah secara disengaja (Mikrobiologi kini berlabel). Lihat [`BE-LAB-79.md`](../task/report/backend/BE-LAB-79.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30; semula pula `MENUNGGU PENDAHULU` — `BE-LAB-78` (pembuktian ruas sesudah rilis membutuhkan rilis Mikrobiologi yang berjalan); `BE-LAB-76` (bentuk ruas `r34` 29.3 dan rumus `resultStatus`/`resultProgress`)* |
| **Gelombang** | `MVP-10a` |
| **Outcome** | Halaman Hasil Mikrobiologi dan daftar Pemeriksaan Mikrobiologi dapat menampilkan **siapa yang memvalidasi dan merilis**, keadaan setiap hasil, dan label order — tanpa layar menyimpulkan apa pun sendiri |
| **Requirement/decision** | `FR-16.4`, `FR-16.7`; `LAB-DEC-097`, `LAB-DEC-120`, `LAB-DEC-135` |
| **Kontrak** | `r35` 30.3 dan 30.5; bentuk ruas `r34` 29.3 dan 29.5 |
| **Reuse** | `LabMicrobiologyResultService.GetResultAsync` dan `ReadAnalystNameAsync` (`LabMicrobiologyResultService.cs:448`); pembacaan nama pelaku **berkelompok** dan rumus `resultStatus`/`resultProgress` dari `BE-LAB-76`; daftar `LabMonitoringService`; detail `LabOrderService` |
| **Cakupan** | (1) `LabMicrobiologyResultResponse` (`LabMicrobiologyResultDtos.cs`): `validatedByName` = nama pemvalidasi, `authorizingOfficerName` = nama **perilis**, `isReleased` dari `releasedAt` — ketiganya hari ini **sengaja** `null`/`false` (`LabMicrobiologyResultService.cs:372-381`); ditambah `resultStatus`, `validatedAt`, `validatedByUserId`, `validatedByPositionName`, `validationExceptionMarker`, `releasedAt`, `releasedByUserId`, `releasedByPositionName`, `releaseExceptionMarker`, `resultEnteredByUserId` — **bentuk dan arti sama persis** dengan `r34` 29.3. Nama analis, pemvalidasi, dan perilis dibaca **dalam satu kueri**. Komentar `:372-381` diperbarui. (2) `resultProgress` pada setiap item `GET /lab-monitoring/microbiology` dan pada `GET /lab-orders/{id}` bagi order Mikrobiologi. **Nol kolom tersimpan** |
| **Dependency** | `BE-LAB-78`, `BE-LAB-76` |
| **Acceptance criteria** | `AC-183` (kedua ruas **kosong sebelum** pengesahan); baris *30.3 — ruas pengesah* matriks uji pada tiga titik baca; `AC-199` Mikrobiologi — kultur urin dirilis dan kultur darah `Sementara` → `resultProgress = InProgress` |
| **Verifikasi** | Baca `GET /{id}/result/microbiology` sebelum validasi (keduanya kosong), sesudah validasi (`validatedByName` terisi, `authorizingOfficerName` kosong), sesudah rilis (keduanya terisi, `isReleased = true`). Log kueri: nama pelaku **satu** kueri. `orderStatus` **tidak berubah** oleh rilis mana pun |
| **Risiko/pemilik** | **Sedang.** Tiga jebakan: mengisi pengesah dari pencetak atau penulis hasil — **dilarang** `LAB-DEC-120`; satu kueri nama per ruas; dan menyetel `LabOrderStatus.Completed` saat seluruh pemeriksaan dirilis — `LAB-DEC-154` mempertahankan `Completed` sebagai tindakan manual lewat `PUT complete` (`BE-LAB-81`). Pemilik: implementer backend |
| **DoD** | Ruas pengesah terisi dari pengesah sebenarnya; `resultProgress` Mikrobiologi benar pada tiga keadaan; `orderStatus` tak tersentuh; laporan `BE-LAB-79.md` |

### 6al.3 `BE-LAB-80` — Antrean validasi dua disiplin

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30; **`MVP-10a` selesai pada kode**. `ResolveQueueDisciplines`: kosong/spasi = disiplin `LabReleasableDisciplines` (PK dan Mikrobiologi), satu nama (tanpa peka huruf besar-kecil) = disiplin itu, Patologi Anatomi, angka, atau nilai tak dikenal → `422` `VAL-145` kata per kata, sesudah `VAL-139`. Disiplin dibaca seperti `VAL-126` (order, lalu katalog); `ResultQualifier != Preliminary` pada kedua tahap; tahap tetap `HasResultStatus`; item + `discipline`, `resultQualifier`. **`TerapkanPenyaringBersama` tidak dipakai** — ia menyaring disiplin order saja dan akan menghilangkan order lama yang diterima `VAL-126`. Harness **17/17** (urutan lintas disiplin, `Sementara` absen pada kedua tahap, kosong masuk, `resultStatus` 7/7 identik dengan halaman hasil disiplinnya); **HTTP terhadap PostgreSQL:** BTA Final dev — satu-satunya hasil Final di database — kini muncul (`Microbiology`, kualifikasi kosong); `AnatomicalPathology`, `Hematology`, `3` → `422`. **Lima baris harness `BE-LAB-77` berbalik arah — disengaja, satu sebab:** Kultur urin Final kini masuk. Nol migration; registri tetap 1577. Lihat [`BE-LAB-80.md`](../task/report/backend/BE-LAB-80.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30; `BE-LAB-78` ⚠ (ketiga tindakan menerima Mikrobiologi pada kode). Semula pula `MENUNGGU PENDAHULU` — `BE-LAB-78` (baris Mikrobiologi di antrean hanya bermakna bila tindakannya diterima).* `BE-LAB-77` (antrean itu sendiri) ✅ 2026-09-29: `GetValidationQueueAsync`, `TerapkanPencarian` (pencarian tanpa penyaring disiplin — `TerapkanPenyaringBersama` menyaring disiplin **order** saja, tidak jatuh ke katalog pemeriksaan), dan `LabExaminationService.HasResultStatus`. **Boleh sejajar** dengan `BE-LAB-79` — berkasnya tidak bersinggungan |
| **Gelombang** | `MVP-10a` |
| **Outcome** | Pemvalidasi dan perilis Mikrobiologi menemukan hasil yang menunggu mereka; hasil `Sementara` **tidak** mengisi antrean dengan baris yang pasti ditolak |
| **Requirement/decision** | `FR-16.6`; `LAB-DEC-135` butir 2; 21.10 butir 3 dan 4 |
| **Kontrak** | `r35` 30.4; `LAB-VAL-v1` `r13` `VAL-145` |
| **Reuse** | `LabWorklistService.GetValidationQueueAsync` (`BE-LAB-77`), `TerapkanPenyaringBersama`; rumus tahap dari `resultStatus` `BE-LAB-76` |
| **Cakupan** | `LabValidationQueueQuery.discipline` kini **dibaca**: `ClinicalPathology`, `Microbiology`, atau kosong = **keduanya**; `AnatomicalPathology` **atau nilai tak dikenal** → `422` `VAL-145` berbunyi *"Antrean validasi hanya tersedia untuk Patologi Klinik dan Mikrobiologi."* Hasil Mikrobiologi berkualifikasi `Sementara` **dikeluarkan** dari tahap mana pun. `LabValidationQueueItemResponse` bertambah `discipline` (string) dan `resultQualifier` (string, boleh kosong). Urutan cito lalu paling lama menunggu berlaku **lintas disiplin** |
| **Dependency** | `BE-LAB-78`, `BE-LAB-77` |
| **Acceptance criteria** | `AC-196` bagian antrean bagi Mikrobiologi; `VAL-145`; baris *Antrean dua disiplin* matriks uji |
| **Verifikasi** | Antrean tanpa `discipline` memuat kedua disiplin; `discipline = Microbiology` hanya Mikrobiologi; hasil `Sementara` **tidak ada** di keduanya; `AnatomicalPathology` dan `Hematology` → `422`. **Satu bukti `BE-LAB-77` berbalik arah, dan itu disengaja:** *"hasil Mikrobiologi Final tidak muncul di antrean"* kini **muncul**. Laporan `BE-LAB-80` wajib menyebutnya sebagai perubahan yang disetujui, bukan regresi |
| **Risiko/pemilik** | **Rendah-sedang.** Tiga jebakan: menampilkan hasil `Sementara` bertanda — membalik butir 4 yang disetujui; memperlakukan nilai `discipline` tak dikenal sebagai kosong sehingga diam-diam mengembalikan kedua disiplin; dan menurunkan tahap Mikrobiologi dengan rumus berbeda dari `resultStatus`. Pemilik: implementer backend |
| **DoD** | Antrean dua disiplin berjalan; `VAL-145` ditegakkan; hasil `Sementara` absen; laporan `BE-LAB-80.md` |

### 6al.4 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Validasi dan rilis hasil Mikrobiologi `Sementara`, beserta penggantiannya oleh `Definitif` | `S4d-2` — `DEC-LAB-020` belum dijawab `DR-LAB-002` |
| Validasi dan rilis Patologi Anatomi | `S4e` — `DEC-LAB-021` |
| Validasi atau rilis per isolat | `INV-53`; `02-backend-architecture.md` 21.9 |
| Resource hak akses per disiplin | 21.9 — pembagian per disiplin ditegakkan lapis orang |
| Pemvalidasi mengubah kualifikasi saat memvalidasi | Kualifikasi milik analis; jalurnya Reopen (21.4) |
| Rilis kedua atau versi hasil Mikrobiologi | `S4d-2`, `S6` |
| Cetakan Mikrobiologi berisi pengesah | Belum ada komponen cetak Mikrobiologi — `S17` |
| Penanda dan pelaporan kritis Mikrobiologi | `S5` |
| Mengubah `PUT /lab-orders/{id}/complete` | ~~`LAB-CONFLICT-014` belum diputuskan~~ — diputuskan `LAB-DEC-154` 2026-09-25 malam; dibangun **`BE-LAB-81`** (6am.1), bukan task gelombang ini |

### 6al.5 Langkah rilis `MVP-10c` — **`BLOCKED`**, bukan task programmer

> **Ringkasan 2026-12-08:** `BLOCKED` untuk go-live; uji dev lulus 2026-10-06 (BTA `000014`, dr. Nabila); penahan tersisa sesudah closure pass putaran 39 (`LAB-DEC-310`..`317`, `BR-159`): jawaban **`LAB-REQ-027`** (kode di katalog Human Resource, `LAB-COORD-016`) dan **`LAB-REQ-028`** (nama pemegang validasi kedua; konfirmasi klinis prosedur hasil keliru dan buku nilai kritis). Kedua naskah ditulis 2026-12-08, belum dikirim. `LAB-OPEN-044`/`UNK-P14-03` tidak lagi menahan (`LAB-DEC-314`); go-live per disiplin dinyatakan Kepala Instalasi (`LAB-DEC-317`).

Mengikuti `02-backend-architecture.md` 21.7. **Kode `MVP-10a` boleh sudah dideploy** — tanpa
langkah di bawah, resolver menolak setiap validasi dan rilis Mikrobiologi.

| Langkah | Pemilik | Menunggu | Bukti |
|---:|---|---|---|
| 0 | Langkah 1 `MVP-9d` — isi awal kedua daftar alasan — **sudah dilakukan**. Daftarnya **dipakai bersama** Patologi Klinik dan Mikrobiologi (21.8) | `MVP-9d` langkah 1 | Layar data induk |
| 1 | Pemilik Human Resource menambah **dua kode Mikrobiologi** ke katalog — **nilainya sama persis** dengan `LabClinicalPrivilegeCodes` | **`LAB-COORD-016`** — diajukan lewat **`LAB-REQ-027`** (`LAB-DEC-311`; naskah ditulis 2026-12-08, belum dikirim); dipasang lewat jalur milik Human Resource | Katalog Human Resource |
| 2 | Penunjukan validasi Mikrobiologi dicatat pada kredensial Human Resource: dr. Nabila Rahmawati, Sp.MK, **dan sekurang-kurangnya satu pemegang lain** (`LAB-DEC-152`); pemegang rilis Mikrobiologi — dokter **atau** pejabat non-dokter (`LAB-DEC-153`) | **Penetapan nama** pemegang kedua lewat **`LAB-REQ-028`** butir 1 (`LAB-DEC-313`). Perilis: ~~`LAB-OPEN-044`~~ tidak lagi menahan — sementara kode rilis hanya dicatat pada dokter pemegang kode validasi Mikrobiologi (`LAB-DEC-314`) | Layar kredensial Human Resource; **dua** pemegang validasi Mikrobiologi tercatat |
| 3 | Admin memberi `Validate`, `Release`, `Return`, dan `LabWorklist : Read` kepada jabatan dokter berkewenangan Mikrobiologi dan jabatan calon perilis — **hanya** bila jabatannya berbeda dari yang sudah diberi pada `MVP-9d` | ~~`UNK-P14-03`~~, ~~`LAB-OPEN-044`~~ — sementara dijawab `LAB-DEC-314`; ~~`DEC-LAB-017` sejenis~~ dan ~~`LAB-OPEN-045`~~ — dijawab `LAB-DEC-316` dan `LAB-DEC-315`, berlaku sesudah konfirmasi tertulis `DR-LAB-002` (**`LAB-REQ-028`** butir 3–4) | Layar Akses Role; **nol analis** di daftar `Validate` |
| 4 | Satu hasil uji Mikrobiologi `Definitif` divalidasi, dirilis, dan diperiksa baris rekam medisnya | Langkah 0-3; go-live dinyatakan dr. Bima dengan masukan dr. Nabila (`LAB-DEC-317`) | Laporan rilis |

**Wajib ada sebelum langkah 3**, sama dengan `MVP-9d`: **`BE-LAB-81` terpasang** (`LAB-DEC-154`
menutup `LAB-CONFLICT-014`), dan — **diusulkan** — jawaban **`LAB-OPEN-045`**, prosedur bila hasil
yang sudah dirilis ternyata keliru sebelum `S6` ada. Pertanyaan *bolehkah dipakai sebelum `S6`*
sendiri sudah dijawab `LAB-DEC-155`: **boleh**.

> **Diperbarui 2026-12-08 (closure pass putaran 39, decision log rev 152).** `LAB-OPEN-045` dijawab `LAB-DEC-315` dan
> `DEC-LAB-017` sejenis bagi Mikrobiologi dijawab `LAB-DEC-316`; keduanya **berlaku sesudah konfirmasi tertulis
> `DR-LAB-002`** dan menjadi syarat langkah 3. Mikrobiologi go-live sendiri, tanpa menunggu Patologi Klinik
> (`LAB-DEC-313`). Daftar periksa go-live lengkap: `BR-159`.

**`DEC-LAB-020` tidak menahan langkah mana pun di sini.** Selama ia terbuka, hasil `Sementara`
disampaikan di luar sistem seperti hari ini — nol kemunduran (`04-prd-to-mvp.md` 22.2).

**Larangan**, sama dengan `MVP-9d`: kebijakan `Validate`, `Release`, dan `Return` **tidak boleh
disalin** dari pemegang `LabExaminationResult : Update` — itu memberi analis kewenangan validasi
tanpa satu pun galat.

> **Setup uji di devYoga 2026-10-06** (disetujui pemilik modul; **bukan** rilis sungguhan). Langkah 2: empat kode
> `LAB-VAL-PK`, `LAB-REL-PK`, `LAB-VAL-MB`, `LAB-REL-MB` ditambahkan ke `MstClinicalPrivilegeCatalog` **lewat SQL bertransaksi**
> (uji kering dulu) — **API katalog HR tidak dapat menetapkan kode**: `GenerateCodeAsync` selalu membangkitkan
> `CPC-RSMMC-#####`, sehingga *"nilainya sama persis"* mustahil lewat layar HR. **Temuan untuk `LAB-COORD-016`:** HR perlu
> menerima kode manual, atau Lab mengikuti kode bangkitan. Langkah 3: kredensial lewat API HR — dr. Bima `LAB-VAL-PK`/`LAB-REL-PK`,
> dr. Nabila `LAB-VAL-MB`/`LAB-REL-MB`, aktif sejak 2026-10-01; **pemegang kedua belum ditetapkan** (`LAB-DEC-152`). Langkah 3:
> `Validate`/`Release`/`Return` dan `LabWorklist : Read` (+ baca kedua daftar alasan) lewat API Akses Role kepada **Kepala Instalasi
> Laboratorium** (35 → 39) dan **Dokter Penanggung Jawab Laboratorium** (10 → 16; dr. Nabila, dr. Aditya Sp.PK, dr. Citra Sp.PA) — set lama
> dikirim ulang utuh, nol kebijakan tersembunyi; **nol analis** di daftar `Validate`. Satu hasil uji: Hemoglobin `LAB-RSMMC-000001` Final.
> Langkah terakhir (validasi dan rilis sungguhan lewat layar) menunggu sandi akun dokter.
>
> **Lulus uji nyata 2026-10-06 (Mikrobiologi).** dr. Nabila (akun asli, `LAB-VAL-MB`/`LAB-REL-MB`) memvalidasi BTA `LAB-RSMMC-000014`,
> mengembalikannya ke analis, lalu — sesudah Vina menyelesaikannya ulang — memvalidasi lagi dan merilisnya dengan alasan pengecualian
> empat mata; tercatat di `MrcClinicalDocumentIntegrity` (`FE-LAB-41.md` bagian 10). Langkah 4 memuat kedua izin baca (6ak.10).

## 6am. Keputusan 2026-09-25 malam — penyelesaian order, hasil resmi, dan label keadaan

Menurunkan decisions **rev 77** — `LAB-DEC-154`, `LAB-DEC-155`, `LAB-DEC-156` dari bukti
`LAB-EVD-011` — beserta [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 22**
dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 23**.

| Keputusan | Akibat pada backend |
|---|---|
| `LAB-DEC-154` — order `Completed` hanya bila seluruh pemeriksaan tidak batal sudah dirilis | **Satu task baru**, `BE-LAB-81` (6am.1), gelombang `MVP-9e` — sempat `BLOCKED`, **kontraknya disetujui 2026-09-25** |
| `LAB-DEC-155` — hasil resmi = Tervalidasi dan Dirilis; boleh dipakai sebelum `S6` | **Nol task.** Backend sudah menahan hasil yang belum dirilis (`IsReleased`, `DeliveryBlockedReason`; dokumen rekam medis lahir saat rilis). Menghapus satu usulan penahan `MVP-9d`/`MVP-10c`, dan membuka `LAB-OPEN-045` |
| `LAB-DEC-156` — label keadaan pemeriksaan | **Nol task backend.** `resultStatus` tidak berubah; labelnya milik layar. Satu-satunya pemakaian label di backend adalah ruas `status` pada rincian `BE-LAB-81` |

**Task yang sudah ada tidak berubah cakupan.** Bunyi risiko `BE-LAB-79` diselaraskan: larangan
menyetel `Completed` otomatis kini bersandar pada `LAB-DEC-154`, bukan pada konflik yang terbuka.

### 6am.0 Gelombang `MVP-9e` — penjaga penyelesaian order

**Direncanakan 2026-09-25 sesudah kontrak disetujui.** Satu task, satu tujuan: status *Selesai*
order tidak lagi berbeda arti dari label hasil *Selesai* sebelum pemakaian nyata dimulai.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r36`** bagian 31, `LAB-VAL-v1` **`r14`** `VAL-146`, `LAB-STATE-v1` **`r7`** bagian 9 — ketiganya **`approved` 2026-09-25**, beserta keempat butir `02-backend-architecture.md` 22.7. `LAB-PERM-v1` rev 11 dan `LAB-INT-v1` `r5` apa adanya |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-25 — *"Setujui r36, r14, r7 beserta empat butir 22.7, lalu rencanakan BE-LAB-81"* |
| Masukan | decisions **rev 77**; `02-backend-architecture.md` **rev 12** bagian 22; `04-prd-to-mvp.md` **rev 10** bagian 23; matriks uji **rev 9** |
| Backend SHA | `cfafad8d` (branch `yoga`) — diperiksa ulang, tidak bergeser |
| Frontend SHA | `0bcd15724` (branch `YogaV2`) — nol task frontend pada gelombang ini |
| Hash masukan | Nilai penuh pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-9e`* |
| Prasyarat | **`BE-LAB-76`** — `ReleasedAt` dan turunan `resultStatus` |
| Batas waktu | **Terpasang sebelum langkah 4 `MVP-9d`** — dan karena itu juga sebelum langkah 3 `MVP-10c` |
| Hubungan dengan gelombang lain | **Boleh sejajar** dengan `BE-LAB-77` — berkasnya tidak bersinggungan. **Jangan bersamaan** dengan `BE-LAB-79`: keduanya menyunting `LabOrderService.cs`. **Tidak** menunda `MVP-10`, dan **tidak** ikut batas *"sesudah `MVP-9b`"* yang ditetapkan pemilik modul bagi `MVP-10` |

### 6am.1 `BE-LAB-81` — Penjaga penyelesaian order

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `CompleteAsync` menolak order bukan `InProcess` dengan `409` (bunyi pesan lama), lalu mengumpulkan **seluruh** pemeriksaan `LabOrderResultProgressRules.Counted` yang belum dirilis → `409` `VAL-146` dengan `errors: { code, details }` persis 31.3; tanpa penahan → `MoveOrderStatusAsync` **apa adanya**. Keadaan setiap disiplin dari `DeriveResultStatus` — Patologi Anatomi diberi waktu laporan PA order — sehingga nol rumus kedua; turunan itu ternyata sudah netral disiplin dan tidak perlu dipindah. Nol migration, nol aksi baru; registri tetap 1575. Harness **25/25** (`AC-243`..`245`, 22.7 butir 3 dan 4, 2 kueri berapa pun penahannya); regresi `69`, `72`..`77` utuh; **HTTP terhadap PostgreSQL:** `VAL-146` dengan rincian sungguhan, `409` bagi `Accepted`/`Requested`/`Confirmed`, `404`, `401` — **nol penulisan**, dibuktikan kueri sebelum-sesudah; kueri terbalik `AC-244` = 0. Penyelesaian yang diterima lewat HTTP belum dijalankan — dev nol punya order yang memenuhi syaratnya. Lihat [`BE-LAB-81.md`](../task/report/backend/BE-LAB-81.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-29* |
| **Gelombang** | **`MVP-9e`** — terpasang **sebelum langkah 4 `MVP-9d`** |
| **Outcome** | Petugas tidak dapat lagi menandai order *Selesai* selama masih ada pemeriksaan tidak batal yang belum dirilis; bila ditolak, ia membaca **pemeriksaan mana** yang menahan dan keadaannya |
| **Requirement/decision** | `FR-15.17`; `LAB-DEC-154` (menutup `LAB-CONFLICT-014`), `LAB-DEC-156`; `LAB-DEC-135`, `AC-199` |
| **Kontrak** | `r36` bagian 31; `LAB-VAL-v1` `r14` `VAL-146`; `LAB-STATE-v1` `r7` bagian 9 — **`approved`** 2026-09-25 |
| **Reuse** | `LabOrderService.CompleteAsync` (`LabOrderService.cs:1051-1059`) dan `MoveOrderStatusAsync` untuk penulisan; turunan `resultStatus` dari `BE-LAB-76`; pola `errors` Farmasi `DrugReturnController.cs:153`; `LabOrderConflictException` (`LabOrderService.cs:1477`) |
| **Cakupan** | (1) `CompleteAsync`: order bukan `InProcess` → `LabOrderConflictException` (`409`, pesan hari ini dipertahankan); baca seluruh pemeriksaan order yang tidak terhapus, kecualikan `Voided`/`Cancelled`; tanpa sisa → diterima; sisa yang `ReleasedAt` kosong dikumpulkan **seluruhnya** → `LabOrderCompletionBlockedException`. (2) Exception baru dengan `Code = "LAB_ORDER_COMPLETION_BLOCKED"` dan rincian. (3) `LabOrderCompletionBlockedItem` di `LabOrderDtos.cs`: `examinationId`, `procedureName`, `resultStatus`, `status` berlabel `LAB-DEC-156`; Patologi Anatomi dari laporan PA order. (4) `LabOrderController.ExecuteAsync`: satu `catch` → `409` dengan `errors: { code, details }`, **sebelum** `catch (InvalidOperationException)`. `MoveOrderStatusAsync` **tidak diubah** |
| **Dependency** | `BE-LAB-76`. Bila turunan `resultStatus` hasil `BE-LAB-76` diletakkan khusus Patologi Klinik, `BE-LAB-81` memindahkannya ke satu fungsi bersama **tanpa mengubah hasilnya** — rumus kedua dilarang |
| **Acceptance criteria** | `AC-243`, `AC-244`, `AC-245`; `VAL-146`; 22.7 butir 3 dan 4 — seluruhnya baris matriks uji amandemen 2026-09-25 (ketiga) |
| **Verifikasi** | Panggilan sungguhan terhadap aplikasi berjalan: order empat keadaan + satu batal → `409` dengan **dua** baris rincian yang tepat, order tetap `InProcess`, `Version` tidak naik; sesudah seluruhnya dirilis → `200` dan satu baris riwayat `Order.Complete`; order `Accepted` → `409`, bukan `400`; order yang seluruh pemeriksaannya batal → `200`. Kueri terbalik: nol order `Completed` yang memuat pemeriksaan tidak batal belum dirilis |
| **Risiko/pemilik** | **Sedang.** Tiga jebakan: berhenti pada pemeriksaan **pertama** yang menahan sehingga petugas harus mencoba berulang kali; menghitung ulang keadaan dengan rumus sendiri alih-alih turunan `BE-LAB-76`; dan mengubah `MoveOrderStatusAsync` sehingga tindakan lain ikut berubah kode statusnya. **Risiko yang disadari, tidak ditutup task ini:** pemeriksaan yang ditambahkan pada detik yang sama dengan penyelesaian lolos, sebab jalur tambah pemeriksaan tidak menaikkan `Version` order (22.6). Pemilik: implementer backend |
| **DoD** | Penjaga berjalan dengan rincian lengkap; `400` → `409` bagi order bukan `InProcess`; nol migration; nol permission baru; laporan `task/report/backend/BE-LAB-81.md` |

**Untuk task ini pun:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan **pada waktu
eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical.

### 6am.2 Penahan langkah rilis yang berubah

| Penahan | Sebelum | Sesudah |
|---|---|---|
| `LAB-CONFLICT-014` | Wajib dijawab sebelum langkah 4 `MVP-9d` / langkah 3 `MVP-10c` | ✅ Dijawab `LAB-DEC-154` — kini **`BE-LAB-81` terpasang** yang wajib. **Terpasang pada kode 2026-09-30** (`BE-LAB-81` ✅); deploy tetap wewenang terpisah |
| Pemakaian sebelum koreksi `S6` | *(usulan)* menahan langkah 4 `MVP-9d` | ✅ Dijawab `LAB-DEC-155` — **boleh** |
| `LAB-OPEN-045` — prosedur hasil terrilis yang keliru sebelum `S6` | — | **Baru.** *(usulan)* menahan langkah 4 `MVP-9d` dan langkah 3 `MVP-10c` |

## 6an. Gelombang `MVP-11` — `EPIC-LAB-17` tiga laporan operasional (`S16a`), 2026-09-28

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 23** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 24**. Tiga laporan untuk kepala instalasi dan
manajemen — **jumlah pemeriksaan**, **angka penolakan wadah**, **waktu penyelesaian (TAT)** — beserta
unduhannya. Seluruh laporan **membaca** fakta yang sudah ada; **nol tabel, nol kolom, satu index**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r37`** bagian 32, `LAB-VAL-v1` **`r15`** bagian 17 (`VAL-147`..`VAL-149`), `LAB-PERM-v1` **revision 12** bagian 14 — ketiganya **`approved` 2026-09-28**, beserta kedelapan butir `02-backend-architecture.md` 23.10. `LAB-STATE-v1` `r7` dan `LAB-INT-v1` `r5` apa adanya — laporan tanpa status dan tanpa integrasi |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-28 — *"saya setujui semuanya yaa sebagai pemilik modul lab atas nama yoga aji pratama"* |
| Masukan | decisions **rev 81**; capability map **rev 6**; `LAB-RCG-001-r11` bagian 0F; `LAB-DA-001` **rev 10** bagian A7; `02-backend-architecture.md` **rev 13**; `04-prd-to-mvp.md` **rev 11**; matriks uji **rev 10** |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` |
| Backend SHA | **`4a94628a`** (branch `yoga`) — bergeser dari `84383f64` sesudah desain. **Impact scan dijalankan:** 9 commit; di luar `docs/` hanya `.github/release/*`. **Nol berkas source** — rancangan bagian 23 tetap sahih |
| Frontend SHA | **`696a906a6`** (branch `YogaV2`) — lihat gelombang `MVP-11` pada `frontend-roadmap.md` |
| Hash masukan (sha256, LF) | Nilai penuh pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-11`* |
| Gelombang | `MVP-11a` backend — `BE-LAB-82`..`BE-LAB-86`; `MVP-11b` milik frontend (`FE-LAB-44`, `FE-LAB-45`); `MVP-11c` langkah rilis (6an.7) |
| Prasyarat gelombang | **`MVP-9b` selesai** — `BE-LAB-70` (`ReleasedAt` beserta index-nya), `BE-LAB-73` (penjaga disiplin yang akan dipindah), dan `BE-LAB-77` (`BelumSelesai()` mengeluarkan pemeriksaan dirilis dari daftar pantau). Alasan terakhir: tanpa `BE-LAB-77`, cito yang dirilis tepat waktu tetap tampil *terlambat* di daftar pantau selama ordernya terbuka, dan laporan berbeda pendapat dengannya (`04-prd-to-mvp.md` 24.6) |
| Hubungan dengan gelombang lain | **Boleh sebelum atau sesudah `MVP-10a`.** Keduanya menyentuh himpunan disiplin yang dapat dirilis; yang datang kedua menyesuaikan (catatan pada `BE-LAB-82` dan `BE-LAB-78`). **Tidak** menunda `MVP-9e` maupun `MVP-10` |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan
**pada waktu eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`,
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`). Roadmap ini tidak menggantikannya.

**Satu migration pada seluruh gelombang** — `AddLabSpecimenDecidedAtIndex` di `BE-LAB-84`. Task lain
yang ternyata membutuhkan migration berarti cakupannya melenceng dari bagian 23 — berhenti dan laporkan.
**Nol tabel ringkasan, nol job terjadwal** (A7.5).

**Build lokal** memakai `-p:RunAnalyzers=False`; build penuh dengan analyzer melewati batas waktu.
Aplikasi dijalankan dengan `ASPNETCORE_ENVIRONMENT=Development`.

**Uji otomatis.** `Tests/` dikecualikan `.gitignore` (`LAB-RDY-C04`), dan daftar pantau cito **belum
punya** uji otomatis. Bukti setiap task karena itu **panggilan sungguhan terhadap aplikasi berjalan**,
dengan keluarannya dicantumkan pada laporan task.

**Data uji.** Pembuktian butuh pemeriksaan **dirilis** — ada hanya sesudah `MVP-9b` — dan data
sekitar pergantian hari WIB/UTC (tabel *Data uji tambahan* matriks uji amandemen 2026-09-28). **Basis
data pengembangan dipakai bersama** — menulis baris uji ke sana butuh wewenang tersendiri dari pemilik
modul pada saat task dikerjakan, bukan izin yang diberikan roadmap ini.

**Deploy aman sebelum `MVP-11c`.** Tanpa kebijakan bagi `LabOperationalReport`, setiap pengguna menerima
`403` — laporan tidak terbuka bagi siapa pun sampai admin memberinya (`LAB-PERM-v1` 14.6).

### 6an.1 `BE-LAB-82` — Batas waktu cito dan disiplin yang dapat dirilis di satu tempat

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `Services/LabCitoTurnaroundPolicy.cs` (`GetLimitsAsync`, isi `BatasWaktuCitoAsync` apa adanya, terdaftar DI) dan `Constants/LabReleasableDisciplines.cs` (`Contains`, isi: Patologi Klinik) berdiri; `LabWorklistService` memanggil kebijakan dan fungsi lamanya **dihapus**; penjaga `VAL-126` membaca himpunan bersama dengan pesan yang sama. **Nol perubahan perilaku, dua bukti:** uji karakterisasi ditulis dan lulus pada kode lama (12/12, 48 baris pengamatan), dijalankan ulang **tanpa disunting** (SHA-256 sama) → **identik**; HTTP terhadap PostgreSQL — `/cito-overdue` dan enam `422` `VAL-126` — sebelum dan sesudah **identik**. Uji unit 13/13; regresi `69`, `72`..`77`, `81` utuh; registri tetap 1575. `grep CitoTurnaroundMinutes` menyisakan satu pengisian ruas DTO di `LabWorklistService.Baris` — nol pembaca batas di luar kebijakan. Lihat [`BE-LAB-82.md`](../task/report/backend/BE-LAB-82.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30* |
| **Gelombang** | `MVP-11a` — **task pertama, tersendiri** |
| **Outcome** | Laporan dan daftar pantau cito memakai **satu** fungsi batas waktu cito; penjaga validasi dan laporan memakai **satu** himpunan disiplin yang dapat dirilis. **Nol perilaku berubah** bagi pengguna mana pun |
| **Requirement/decision** | `FR-17.4`, `FR-17.5`; `INV-57`; `ARCH-GAP-LAB-11`; 23.10 butir 5 |
| **Kontrak** | `r37` 32.4 baris ketiga (*"nol perubahan perilaku"*); bagian 23.4 |
| **Reuse** | `LabWorklistService.BatasWaktuCitoAsync` (`LabWorklistService.cs:240`) — **dipindah, tidak ditulis ulang**, termasuk aturan pemilihannya: baris umum (`All`, tanpa kelompok umur); bila kosong, nilai terkecil di antara baris aktif lain. Himpunan disiplin dari penjaga `VAL-126` di `LabResultValidationService` (`BE-LAB-73`). Folder `Constants/` sudah berdiri sejak `BE-LAB-72` |
| **Cakupan** | (1) `Services/LabCitoTurnaroundPolicy.cs` baru dengan `GetLimitsAsync(procedureIds, ct)` — isi `BatasWaktuCitoAsync` apa adanya; didaftarkan di `Program.cs`. `LabWorklistService` memanggilnya; fungsi privat lama **dihapus**. (2) `Constants/LabReleasableDisciplines.cs` baru dengan `Contains(LabDiscipline)`; penjaga disiplin `LabResultValidationService` membacanya. **Isinya mengikuti keadaan saat task dikerjakan:** sebelum `BE-LAB-78` — Patologi Klinik; sesudah `BE-LAB-78` — Patologi Klinik dan Mikrobiologi. Pesan `VAL-126` **tidak** berubah. (3) **Uji karakterisasi ditulis dan dijalankan SEBELUM langkah 1 dan 2**, lalu dijalankan ulang tanpa disunting |
| **Dependency** | `BE-LAB-73`, `BE-LAB-77` |
| **Acceptance criteria** | Matriks uji amandemen 2026-09-28, *Matriks — pemindahan tanpa perubahan perilaku*: `AC-17` sesudah pemindahan, batas cito bertingkat, `VAL-126` sesudah pemindahan |
| **Verifikasi** | Pada data dan jam yang sama, sebelum dan sesudah: `GET /lab-worklists/cito-overdue` — **himpunan `examinationId`, batas waktu, dan tenggat setiap baris identik** (kelebihan menit bergantung jam dinding, sehingga dibandingkan hanya bila dipanggil dengan `asOf` yang sama lewat service); baris *"Batas waktu cito … belum diatur"* tetap muncul. Validasi pemeriksaan Patologi Anatomi → `422` dengan bunyi `VAL-126` **kata per kata** sebelum dan sesudah. Tinjauan kode: `grep` `CitoTurnaroundMinutes` di luar `LabCitoTurnaroundPolicy.cs`, `LabValueBound*`, dan DTO → **nol** |
| **Risiko/pemilik** | **Sedang — seluruh gelombang bersandar pada kebenaran task ini.** Tiga jebakan: (a) *merapikan* aturan pemilihan batas saat memindah — itu perubahan perilaku daftar pantau yang tidak disetujui; (b) meninggalkan salinan fungsi lama *"untuk jaga-jaga"* — dua rumus, persis yang dilarang `INV-57`; (c) **urutan terhadap `BE-LAB-78`**: bila `BE-LAB-78` datang sesudah task ini, Mikrobiologi wajib ditambahkan pada `LabReleasableDisciplines`, **bukan** pada penjaga di service — catatan yang sama dipasang pada `BE-LAB-78` (6al.1). Pemilik: implementer backend |
| **DoD** | Dua kelas bersama berdiri; nol salinan; uji karakterisasi lulus sebelum dan sesudah tanpa disunting; nol migration; nol endpoint; laporan `task/report/backend/BE-LAB-82.md` memuat keluaran kedua putaran |

### 6an.2 `BE-LAB-83` — Laporan jumlah pemeriksaan, penyaring periode, dan izin laporan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `LabOperationalReportController` (`GET /filters/metadata`, `GET /examination-count`; resource `LabOperationalReport : Read`, `Export` belum dipasang), `LabOperationalReportService` (satu kueri `GROUP BY` di PostgreSQL; `ResolvePeriod` untuk `VAL-147`..`VAL-149`, dipakai bersama laporan berikutnya), DTO persis 23.4, metadata di `LabFilterMetadataFactory`, konstanta pesan `VAL-148` di `LabQueryDateRange`. Periode dibaca WIB — parameter September ke PostgreSQL `2026-08-31T17:00Z`..`2026-09-30T16:59:59.9999999Z`; disiplin di luar `LabReleasableDisciplines` *belum dapat dihitung* (kosong, bukan 0); order tanpa disiplin *Belum tergolong*. Harness **25/25**; regresi `69`, `72`..`77`, `81`, `82` utuh; **HTTP terhadap PostgreSQL:** `200`, `VAL-147` ×3, `VAL-148` sama persis dengan daftar Pemeriksaan, 366 → `200`, 367 → `422`, disiplin tak dikenal `400`, `403` bagi akun tanpa izin, `401`; registri **1575 → 1576**. Angka berisi dan persona `AC-253` persisnya belum lewat HTTP. Lihat [`BE-LAB-83.md`](../task/report/backend/BE-LAB-83.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30* |
| **Gelombang** | `MVP-11a` |
| **Outcome** | Kepala instalasi dapat meminta *berapa hasil yang keluar* pada periode apa pun sampai 366 hari, per disiplin dan per jenis pemeriksaan, menurut **tanggal rilis WIB**. Pengguna tanpa izin laporan **ditolak** |
| **Requirement/decision** | `FR-17.1`, `FR-17.5`, `FR-17.6`, `FR-17.7`, `FR-17.9`; `LAB-DEC-159` butir 2, `LAB-DEC-155`, `LAB-DEC-160`, `LAB-DEC-071`; `INV-55`; 23.10 butir 2-4 dan 6 |
| **Kontrak** | `r37` 32.2 (`GET /filters/metadata`, `GET /examination-count`), 32.3; `LAB-VAL-v1` `r15` `VAL-147`..`VAL-149`; `LAB-PERM-v1` rev 12 14.2-14.3 |
| **Reuse** | `LabQueryDateRange.Normalize` (tanggal polos dibaca WIB, akhir rentang dinaikkan ke penghabisan hari); `LabFilterMetadataFactory`; pola `[AccessController]`/`[AccessAction]`/`[AccessPermission]` `LabWorklistController`; `ApiResponse<T>`; `LabReleasableDisciplines` (`BE-LAB-82`); pesan `VAL-148` yang **sudah dipakai** endpoint Laboratorium lain — dipakai ulang, tidak ditulis ulang |
| **Cakupan** | (1) `Controllers/LabOperationalReportController.cs` — route `api/v1/health-services/laboratory-management/lab-operational-reports`, `[Tags("Health Services / Laboratory Management / Lab Operational Report")]`, `[AccessController]` resource `LabOperationalReport`; `GET /filters/metadata` dan `GET /examination-count` dengan `[AccessPermission("LabOperationalReport", "Read")]` beserta `[AccessAction("Read", …, AccessType = AccessTypes.Read)]`. **Aksi `Export` belum dipasang di task ini** — lahir di `BE-LAB-86`. (2) `DTOs/LabOperationalReportDtos.cs` — `LabOperationalReportQuery`, `LabReportPeriodResponse`, `LabExaminationCountReportResponse`, `LabExaminationCountRow` persis 23.4. (3) `Services/LabOperationalReportService.cs` — `GetExaminationCountAsync`: pemeriksaan `ReleasedAt` dalam periode, `AsNoTracking`, pengelompokan di basis data per `LabOrder.Discipline` lalu `ProcedureId` dengan `ProcedureNameSnapshot`; disiplin di luar `LabReleasableDisciplines` → `isCountable = false` beserta `notCountableReason`, **bukan** 0; order berdisiplin kosong → *Belum tergolong*. (4) `VAL-147` (`400`), `VAL-148` (`400`), `VAL-149` (`422`, 366 hari inklusif). (5) `LabFilterMetadataFactory.LabOperationalReport()`. (6) Registrasi DI di `Program.cs` |
| **Dependency** | `BE-LAB-82`, `BE-LAB-70` |
| **Acceptance criteria** | `AC-250` beserta empat barisnya (batas akhir, batas awal, tervalidasi belum dirilis, nama tersimpan); `ARCH-GAP-LAB-11` jumlah; order tanpa disiplin; penyaring disiplin; `VAL-147`..`VAL-149`; disiplin tak dikenal; `AC-253` untuk dua endpoint ini; `PermissionRegistryValidator`; privasi respons — seluruhnya baris matriks uji amandemen 2026-09-28 |
| **Verifikasi** | Panggilan sungguhan: Kalium dirilis 1 Oktober 06.30 WIB masuk **Oktober**, bukan September; dirilis 1 September 00.10 WIB masuk **September**; periode 366 hari `200`, 367 hari `422`; urutan terbalik → `400` dengan pesan **sama persis** dengan daftar Pemeriksaan; akun dengan `LabExamination : Read` saja → `403`; aplikasi menyala dan `PermissionRegistryValidator` menerima resource baru. Log kueri: pengelompokan terjadi di SQL, bukan di memori |
| **Risiko/pemilik** | **Sedang.** Empat jebakan: membandingkan `ReleasedAt` dengan tanggal UTC mentah — pemeriksaan pukul 00.00-06.59 WIB jatuh ke hari sebelumnya tanpa satu galat pun; menulis 0 bagi disiplin yang belum dapat dihitung; membuang order berdisiplin kosong diam-diam; menghitung dari `FinalizedAt` atau status alih-alih `ReleasedAt` (`LAB-DEC-155`). Pemilik: implementer backend |
| **DoD** | Dua endpoint berjalan; tiga aturan periode ditegakkan; resource `LabOperationalReport : Read` terdaftar; nol migration; laporan `BE-LAB-83.md` |

### 6an.3 `BE-LAB-84` — Laporan penolakan wadah dan index waktu keputusan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `GET /lab-operational-reports/specimen-rejection` — diputuskan = `DecidedAt` dalam periode WIB, ditolak = `RejectionReasonCode` terisi, ketiga disiplin, angka kosong bila nol keputusan, rincian per alasan; satu kueri `GROUP BY`. Migration **`20260930032822_AddLabSpecimenDecidedAtIndex`** dibangkitkan di atas snapshot `7ff35b8c` (sesudah merge; diff snapshot satu baris) dan — atas izin eksplisit pemilik modul untuk **membuat dan menerapkan** — **diterapkan ke `QuilvianNewDevYoga`** lewat skrip satu migration (32 ms): index ada, nol baris berubah; `Down` dibuktikan di dalam transaksi yang di-*rollback*. Perencana memakai index baru saat seq scan dimatikan. Harness **15/15**; regresi `69`, `72`..`77`, `81`..`83` utuh; **HTTP terhadap data sungguhan**: PK September 5 diputuskan, 1 ditolak, 20 — cocok dengan SQL independen; registri tetap 1576. Lihat [`BE-LAB-84.md`](../task/report/backend/BE-LAB-84.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30* |
| **Gelombang** | `MVP-11a` |
| **Outcome** | Kepala instalasi melihat **seberapa sering sampel ditolak dan karena apa**, per disiplin, menurut tanggal keputusan — sejak hari pertama, karena keputusan kelayakan sudah tercatat sejak `S2` |
| **Requirement/decision** | `FR-17.2`; `LAB-DEC-159` butir 3; `INV-56` |
| **Kontrak** | `r37` 32.2 (`GET /specimen-rejection`), 32.3; `erd/data-dictionary.md` bagian 19.2 |
| **Reuse** | Service, controller, dan DTO `BE-LAB-83`; `LabSpecimen.DecidedAt`, `RejectionReasonCode`, `RejectionReasonId`; `MstLabRejectionReason` untuk nama alasan; `LabQueryDateRange` |
| **Cakupan** | (1) `GetSpecimenRejectionAsync`: wadah dengan `DecidedAt` dalam periode; tidak layak = `RejectionReasonCode` terisi; per disiplin `decidedCount`, `rejectedCount`, `rejectionRatePercent` (satu desimal, **kosong** bila pembagi nol); `reasons[]` per disiplin dan alasan. **Berlaku bagi ketiga disiplin** — tidak memakai `LabReleasableDisciplines`. (2) `LabSpecimenRejectionReportResponse`. (3) `GET /specimen-rejection`, `Read`. (4) `LabSpecimenConfiguration.cs`: `HasIndex(x => x.DecidedAt)` beserta komentar alasannya, sejajar index `PhysicallyReceivedAt`. (5) Migration **`AddLabSpecimenDecidedAtIndex`** — dibangkitkan **di atas snapshot terbaru**, sesudah migration `BE-LAB-70`; `Up` hanya membuat index, `Down` hanya menghapusnya |
| **Dependency** | `BE-LAB-83`. **Jangan bersamaan dengan `BE-LAB-85`** — berkas service, controller, dan DTO yang sama |
| **Acceptance criteria** | `AC-251`; `INV-56` wadah pengganti; `INV-56` tanggal keputusan; `AC-251` nol keputusan; `ARCH-GAP-LAB-11` penolakan (PA **terhitung**); baris *Migration* — seluruhnya matriks uji amandemen 2026-09-28 |
| **Verifikasi** | Panggilan sungguhan: 400 keputusan dan 12 penolakan → `3.0` dan rincian 8 *hemolisis* + 4 *volume kurang*; tabung ditolak lalu pengganti diterima → dua keputusan, satu penolakan; keputusan 1 Oktober 07.00 WIB masuk Oktober. Migration: `Up` → index ada; `Down` → index hilang; **nol baris berubah** pada keduanya. Rencana eksekusi kueri laporan memakai index baru |
| **Risiko/pemilik** | **Rendah-sedang.** Tiga jebakan: menghitung dari `SpecimenStatus` hari ini alih-alih keputusan — wadah yang sesudahnya berpindah status hilang dari hitungan; menulis `0` saat nol wadah diputuskan; membangkitkan migration di atas snapshot lama sehingga menyeret perubahan modul lain. **Membuat index mengunci tulis `LabSpecimen` sesaat** — tabelnya kecil; dijalankan di luar jam sibuk bila tabel produksi ternyata besar. Pemilik: implementer backend |
| **DoD** | Endpoint berjalan; migration naik-turun terbukti; laporan `BE-LAB-84.md` |

### 6an.4 `BE-LAB-85` — Laporan waktu penyelesaian

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30. `GET /lab-operational-reports/turnaround-time` — selang `ChargeEligibleAt` → `ReleasedAt`, per disiplin × kesegeraan; batas cito **hanya** dari `LabCitoTurnaroundPolicy` (nol `LabValueBound` di service laporan) dan *terlambat* = `dirilis > layak + batas`, bentuk yang sama dengan daftar pantau; cito tanpa batas → `withoutLimitCount`; disiplin di luar `LabReleasableDisciplines` *belum dapat dihitung*. Harness **21/21** — **`AC-252` dua arah terhadap daftar pantau sungguhan**, batas persis, rutin, cito tanpa batas, pengambilan ulang 40 menit, dan batas 60 → 90 yang mengubah laporan dan daftar pantau bersamaan; regresi `69`, `72`..`77`, `81`..`84` utuh; **HTTP terhadap PostgreSQL** seluruh kode status kontrak; registri tetap 1576; nol migration. Angka berisi lewat HTTP menunggu rilis pertama di dev. Lihat [`BE-LAB-85.md`](../task/report/backend/BE-LAB-85.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30* |
| **Gelombang** | `MVP-11a` |
| **Outcome** | Kepala instalasi melihat **seberapa cepat hasil keluar** — rata-rata, jumlah, dan jumlah cito yang terlambat — dan pemeriksaan cito yang terlambat menurut laporan **sama** dengan yang tampil terlambat di daftar pantau |
| **Requirement/decision** | `FR-17.3`, `FR-17.4`, `FR-17.5`; `LAB-DEC-159` butir 4; `AC-17`; `INV-57`; `ARCH-GAP-LAB-13`; 23.10 butir 5 |
| **Kontrak** | `r37` 32.2 (`GET /turnaround-time`), 32.3 beserta contoh respons |
| **Reuse** | `LabCitoTurnaroundPolicy.GetLimitsAsync` (`BE-LAB-82`) — **satu-satunya** sumber batas; `LabReleasableDisciplines`; `LabExamination.ChargeEligibleAt`, `Urgency`, `ReleasedAt` (index `ChargeEligibleAt` dan `Urgency` sudah ada, `LabExaminationConfiguration.cs:46-47`) |
| **Cakupan** | (1) `GetTurnaroundTimeAsync`: pemeriksaan `ReleasedAt` dalam periode **dan** `ChargeEligibleAt` terisi; selang dalam menit; per disiplin × kesegeraan: `releasedCount`, `averageMinutes` (satu desimal, kosong bila nol), `overdueCount` dan `withoutLimitCount` **hanya pada baris cito**. *Terlambat* = selang **melebihi** batas — perbandingan yang **sama** dengan daftar pantau (`sekarang > tenggat`); tepat di batas **tidak** terlambat. Cito tanpa batas → `withoutLimitCount`, tetap masuk rata-rata. Disiplin di luar `LabReleasableDisciplines` → `isCountable = false`. (2) `LabTurnaroundTimeReportResponse`. (3) `GET /turnaround-time`, `Read`. Bila selisih waktu tidak dapat diterjemahkan Npgsql, pasangan `ChargeEligibleAt`/`ReleasedAt` diproyeksikan lalu dihitung di memori — aman karena `VAL-149` |
| **Dependency** | `BE-LAB-84`, `BE-LAB-82`, `BE-LAB-77` |
| **Acceptance criteria** | `AC-252` beserta batas persis, *dan sebaliknya*, rutin, cito tanpa batas; `INV-57` pengambilan ulang; batas cito satu sumber; `ARCH-GAP-LAB-11` TAT — seluruhnya matriks uji amandemen 2026-09-28 |
| **Verifikasi** | Panggilan sungguhan: Kalium cito layak 08.00, rilis 09.10, batas 60 → **70** menit, terlambat; rilis 09.00 → tidak terlambat; Kalium kedua dirilis 08.55 dengan order masih terbuka → **tidak** tampil di daftar pantau pukul 09.05 **dan** tidak terlambat di laporan; ubah batas 60 → 90 → laporan dan daftar pantau **sama-sama** memakai 90; pengambilan ulang → TAT dari wadah pengganti (40 menit). Tinjauan kode: nol pembacaan `LabValueBounds` di `LabOperationalReportService` |
| **Risiko/pemilik** | **Sedang.** Tiga jebakan: membaca `LabValueBound` langsung di laporan — rumus kedua (`INV-57`); memakai `>=` untuk *terlambat* sehingga berbeda satu menit dengan daftar pantau; memulai TAT dari `CollectedAt` atau `RequestedAt` — TAT membengkak oleh waktu yang bukan milik laboratorium, bertentangan dengan `LAB-DEC-159`. Pemilik: implementer backend |
| **DoD** | Endpoint berjalan; `AC-252` terbukti dua arah; nol pembacaan batas di luar kebijakan bersama; laporan `BE-LAB-85.md` |

### 6an.5 `BE-LAB-86` — Unduhan CSV ketiga laporan dan pencatatannya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-09-30; **`MVP-11a` selesai pada kode**. `LabReportCsvWriter` (tanpa pustaka baru: BOM UTF-8, `;`, desimal koma, periode dan judul Indonesia, escape) dan tiga `GET …/export` ber-`[AccessPermission("LabOperationalReport", "Export")]` — berkas dari fungsi service yang sama dengan layar, penjaga periode yang sama, satu `AuditAsync` `LabOperationalReport.Export` per unduhan berhasil. **Temuan platform:** `LoggerService` tidak menulis objek payload, sehingga isi 14.5 ditulis di teks pesan. Harness **19/19**; **HTTP terhadap PostgreSQL:** `200 text/csv` dengan BOM `ef bb bf`, *Patologi Klinik;5;1;20,0*; tiga unduhan → **tepat tiga** log tanpa data pasien; membuka laporan dan penolakan periode → nol log tambahan; `403` bagi akun tanpa izin; registri **1576 → 1577**. Dibuka di Excel berbahasa Indonesia dan persona *`Read` tanpa `Export`* belum dijalankan. Lihat [`BE-LAB-86.md`](../task/report/backend/BE-LAB-86.md). *Semula `SIAP DIKERJAKAN` sejak 2026-09-30* |
| **Gelombang** | `MVP-11a` |
| **Outcome** | Pemegang izin unduh mendapatkan berkas yang **terbuka benar di Excel berbahasa Indonesia**; setiap unduhan tercatat siapa, kapan, dan apa — tanpa data pasien. Pemegang izin lihat saja **tidak** dapat mengunduh |
| **Requirement/decision** | `FR-17.7`, `FR-17.8`, `FR-17.9`; `LAB-DEC-160`; A7.9; 23.10 butir 1, 2, 7 |
| **Kontrak** | `r37` 32.2 (tiga `GET …/export`), 32.3 (bentuk CSV); `LAB-PERM-v1` rev 12 14.2, 14.3, 14.5 |
| **Reuse** | Ketiga fungsi service `BE-LAB-83`..`85` — **berkas dibentuk dari respons yang sama**, bukan kueri kedua; `LoggerService.AuditAsync` dengan `LogCategory` Laboratorium (pola `LabDisciplineSettingService.cs:117`); `File(...)` pada controller |
| **Cakupan** | (1) `Services/LabReportCsvWriter.cs` — **tanpa pustaka baru**: UTF-8 dengan BOM, pemisah `;`, desimal koma, baris pertama `Periode;…`, judul kolom Bahasa Indonesia; nilai kosong ditulis kosong; nilai berisi `;` atau tanda kutip di-escape. (2) Tiga endpoint `GET /examination-count/export`, `/specimen-rejection/export`, `/turnaround-time/export` dengan `[AccessPermission("LabOperationalReport", "Export")]` beserta `[AccessAction("Export", …, AccessType = AccessTypes.Read)]`; penjaga periode yang sama; respons `text/csv` dengan nama berkas memuat jenis laporan dan periode. (3) Satu `AuditAsync` per unduhan, aksi `LabOperationalReport.Export`, data `{ jenis laporan, startDate, endDate, discipline, jumlah baris }` — pelaku dan waktu dari pencatat. **Dilarang** di payload: isi berkas, nama pasien, No. RM, nilai hasil. (4) Registrasi DI |
| **Dependency** | `BE-LAB-83`, `BE-LAB-84`, `BE-LAB-85` |
| **Acceptance criteria** | `AC-253` `Read` tanpa `Export`; format CSV; log unduhan; log baca (nol baris); privasi — seluruhnya matriks uji amandemen 2026-09-28 |
| **Verifikasi** | Panggilan sungguhan: tiga byte pertama berkas `EF BB BF`; berkas penolakan dibuka di Excel berbahasa Indonesia → kolom terpisah, angka *3,0*; pemegang `Read` saja → tiga unduhan `403`; tiga unduhan → **tepat tiga** baris log dengan payload tanpa data pasien; membuka ketiga laporan → nol baris log. Aplikasi menyala dan `PermissionRegistryValidator` menerima aksi `Export` |
| **Risiko/pemilik** | **Sedang — ini satu-satunya jalur data keluar sistem.** Tiga jebakan: membentuk berkas dari kueri terpisah sehingga isi unduhan berbeda dari layar; memasang `Read` pada endpoint unduh — membuka unduhan bagi setiap pembaca, membalik butir 2; mencatat seluruh respons sebagai payload log. **`AccessType` `Export` bernilai `Read`** — `AccessTypes` hanya mengenal empat nilai; itu bukan izin baca, melainkan jenisnya. Pemilik: implementer backend |
| **DoD** | Tiga unduhan berjalan; aksi `Export` terdaftar; log sesuai 14.5; nol pustaka baru; laporan `BE-LAB-86.md` |

### 6an.6 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Delapan laporan lain — tagihan, penjamin, kelompok penyakit, dan lainnya | `S16b` — `DEC-LAB-025` |
| Tabel ringkasan per hari atau per bulan; job penyusun ringkasan | A7.5 — angka tersimpan dapat basi |
| Unduhan Excel `.xlsx` | Butuh pustaka baru — 23.10 butir 1 memilih CSV |
| Daftar pasien di balik angka | A7.12 — laporan agregat |
| Menilai *terlambat* dengan batas historis (`LabValueBoundHistory`) | 23.10 butir 5 — satu rumus dengan daftar pantau |
| Aturan hitung sesudah koreksi hasil | `S6` belum ada — `ARCH-GAP-LAB-12` |
| Angka jumlah dan TAT Patologi Anatomi | Rilis PA belum ada — `S4e`; laporan menulis *"belum dapat dihitung"* |
| Mencatat pembukaan laporan | 23.10 butir 7 — konvensi `GET` |

### 6an.7 Langkah rilis `MVP-11c` — bukan task programmer

Mengikuti `02-backend-architecture.md` 23.7 dan `LAB-PERM-v1` 14.4-14.6. Hak akses diberikan per
**departemen dan jabatan** lewat `SysAccessPolicies`, bukan lewat role Identity.

| Langkah | Pemilik | Menunggu | Bukti |
|---:|---|---|---|
| 0 | Deploy `MVP-11a`; migration `AddLabSpecimenDecidedAtIndex` diterapkan | `BE-LAB-82`..`86` selesai | Riwayat migration basis data |
| 1 | Admin memberi `LabOperationalReport : Read` dan `: Export` kepada jabatan **kepala instalasi laboratorium** | Langkah 0 | Layar Akses Role |
| 2 | Admin memberi kedua aksi kepada jabatan **manajemen** | **`BLOCKED` — admin dan pemilik modul menetapkan jabatan mana yang disebut *manajemen*** (`LAB-DA-001` A7.8; `04-prd-to-mvp.md` 24.7). Bukan keputusan arsitektur; tidak menahan langkah 1 | Layar Akses Role |
| 3 | Pemeriksaan: kepala instalasi membuka ketiga laporan dan mengunduh satu; satu analis mencoba membuka | Langkah 1 | Laporan rilis: analis `403`; **tepat satu** baris log `LabOperationalReport.Export` |

**Pelaksanaan di lingkungan dev — 2026-09-30**, atas instruksi pemilik modul (*"MVP-11c langkah 1+3 di dev"*):

| Langkah | Keadaan | Bukti |
|---:|---|---|
| 0 | **Sebagian.** Migration `AddLabSpecimenDecidedAtIndex` sudah diterapkan ke database dev (`BE-LAB-84`). **Deploy ke dev bersama belum** — pemeriksaan di bawah memakai backend lokal terhadap database dev | [`BE-LAB-84.md`](../task/report/backend/BE-LAB-84.md) |
| 1 | ✅ **Terlaksana di dev** — jabatan Kepala Instalasi Laboratorium (dept `e9141f03…`, pos `aa861abe…`; satu-satunya pemegang: dr. Bima) menerima `LabOperationalReport : Read` dan `: Export` lewat `POST /administrator/setting/role-access/policies`. Karena penyimpanan menimpa seluruh set, payload dibentuk dari 33 kebijakan yang ada (nol yang tersembunyi dari layar) ditambah **dua ID aksi laporan secara eksplisit** — tidak disalin dari pemegang `LabExamination`/`LabWorklist` (larangan di bawah dipatuhi) | Set 33 → **35**; sidik ke-33 kebijakan lama **identik** sebelum dan sesudah; tepat **satu** jabatan memegang izin laporan |
| 2 | `BLOCKED` — tidak berubah | — |
| 3 | ✅ **Terlaksana lewat HTTP** dengan akun dr. Bima | **Sebelum** langkah 1: metadata, tiga laporan, dan unduhan → `403` ×5. **Sesudah:** metadata dan tiga laporan `200`; tiga unduhan `200 text/csv` berawalan BOM `EF BB BF`; unduhan 367 hari `422`. Log `LabOperationalReport.Export` 0 → **3** — satu per unduhan, pelaku `bima.kepala.lab@quilvian.local`, isi jenis/periode/disiplin/jumlah baris saja; membaca **nol** log |

**Batas yang tersisa:** *analis `403`* dibuktikan pada akun yang sama **sebelum** izin diberikan — belum ada
sandi akun analis untuk diuji sesudahnya. Pembukaan layar (`FE-LAB-44`/`45`) dengan akun ini menunggu deploy
(langkah 0): build frontend mengarah ke API dev bersama. Berkas jumlah dan waktu penyelesaian kini memuat
Mikrobiologi sebagai angka — akibat `BE-LAB-78` yang datang sesudah `BE-LAB-86`, bukan cacat.

**Larangan:** kebijakan laporan **tidak boleh disalin** dari pemegang `LabExamination : Read` atau
`LabWorklist : Read` — itu membuka laporan bagi setiap analis (`LAB-PERM-v1` 14.6).

**Angka jumlah dan TAT tetap kosong sampai rilis dipakai sungguhan** (langkah 4 `MVP-9d`). Itu **bukan**
penahan `MVP-11c`: laporan penolakan sudah bermakna sejak hari pertama.

## 6ao. Susulan 2026-10-01 — identitas pasien pada rincian order (`LAB-DEC-166`)

Menurunkan keputusan pemilik modul sesudah `FE-LAB-36`: Halaman Hasil Patologi Klinik per order wajib
menampilkan *Informasi pasien* (`03-frontend-architecture.md` amandemen 2026-09-24), tetapi rincian order —
sumber yang ditetapkan arsitektur — tidak membawa satu pun ruas pasien. Kontrak `LAB-API-v1` **`r38`**
bagian 33, `approved` 2026-10-01. **Nol migration, nol izin baru, nol endpoint baru.**

### 6ao.1 `BE-LAB-87` — Identitas pasien pada rincian order

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-01. Delapan ruas aditif pada `LabOrderDetailResponse`; build 0 error; lewat HTTP pada order PK, Mikrobiologi, dan PA — seluruh ruas terisi dan **identik** dengan daftar pantau. Lihat [`BE-LAB-87.md`](../task/report/backend/BE-LAB-87.md) |
| **Gelombang** | Susulan `MVP-8c` (dipakai `FE-LAB-36`) |
| **Outcome** | Rincian order menyebut siapa pasiennya, sehingga halaman hasil per order — dan laporan Patologi Anatomi — menampilkan identitas pasien |
| **Requirement/decision** | `LAB-DEC-166`; bagian *Informasi pasien* `03-frontend-architecture.md` amandemen 2026-09-24 |
| **Kontrak** | `r38` 33.1-33.3 |
| **Reuse** | Jalur baca pasien `LabMonitoringService` (sub-query `MstPatient` lewat `Encounter.PatientId`) — **bukan** navigation property baru |
| **Cakupan** | `DTOs/LabOrderDtos.cs` (`PatientId`, `PatientName`, `MedicalRecordNumber`, `Gender`, `BirthDate`, `EncounterNumber`, `EncounterType`, `ServiceUnitName`); proyeksi `LabOrderService.GetDetailAsync`. Respons tindakan tulis (`MapDetailResponse`) sengaja tidak diubah — 33.2 |
| **Dependency** | — |
| **Acceptance criteria** | Rincian order PK dan Mikrobiologi membawa kedelapan ruas; nilai bersama sama dengan daftar pantau; konsumen lama tidak berubah |
| **Verifikasi** | `GET /lab-orders/{id}` pada `LAB-RSMMC-000001` (PK), `-000014` (Mikrobiologi), `-000015` (PA) dengan akun analis |
| **Risiko/pemilik** | **Rendah** — aditif. Jebakannya: membaca pasien lewat jalur lain sehingga nama di rincian berbeda dari daftar pantau. Pemilik: implementer backend |
| **DoD** | Kedelapan ruas terisi; build hijau; laporan `BE-LAB-87.md` |

## 6ap. Susulan 2026-10-06 — Spesifik Specimen pada respons specimen (`LAB-DEC-167`)

Menurunkan keputusan pemilik modul atas [`LAB-REQ-015`](../approval-requests/2026-10-06-permintaan-spesifik-specimen-pada-respons-specimen.md), yang lahir dari verifikasi
`FE-LAB-32` di peramban: formulir koreksi Informasi Specimen selalu mulai kosong karena respons specimen
tidak pernah menyebut Spesifik Specimen yang tercatat, sementara koreksi **menggantikan seluruh** pilihan.
Kontrak `LAB-API-v1` **`r39`** bagian 34 dan `LAB-VAL-v1` **`r16`** (`VAL-150`), `approved` 2026-10-06.
**Nol migration, nol izin baru, nol endpoint baru.**

### 6ap.1 `BE-LAB-88` — Spesifik Specimen pada respons specimen dan penggantian berdasar selisih

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-06. `by-order` membawa `specimenDetails` (snapshot, `isActive`); koreksi mengganti Spesifik Specimen berdasar selisih dengan `VAL-150`. Harness **20/20**; baca-saja langsung ke PostgreSQL dev 3/3 (satu perintah SQL, `LEFT JOIN` subkueri); **HTTP 5/5**; build 0 error; nol migration milik task ini. Startup dev sempat terhalang migration modul lain — atas instruksi user hanya `20261001043557_AddMstDiagnosisGroup` diterapkan ke devYoga (riwayat 275 → 276; 15 lainnya tetap tertunda). Lihat [`BE-LAB-88.md`](../task/report/backend/BE-LAB-88.md). *(Sebelumnya `SIAP DIKERJAKAN`.)* |
| **Gelombang** | Susulan `MVP-7` (penutup `FE-LAB-32`) |
| **Outcome** | Respons specimen menyebut Spesifik Specimen yang tercatat; koreksi tidak lagi merusak pilihan lama |
| **Requirement/decision** | `LAB-DEC-167`; `LAB-DEC-098`, `LAB-DEC-107`, `LAB-DEC-112` |
| **Kontrak** | `r39` 34.1–34.3; `LAB-VAL-v1` `r16` `VAL-150` |
| **Reuse** | Tabel `LabSpecimenDetail` beserta indeks unik `IX_LabSpecimenDetail_SpecimenId_DetailTypeId` dan navigasi `LabSpecimenDetailType` yang sudah ada; pencatat jejak `LabFieldChangeRecorder` |
| **Cakupan** | (1) `DTOs/LabSpecimenDtos.cs`: kelas `LabSpecimenDetailItem` (`LabSpecimenDetailTypeId`, `DetailName`, `IsActive`) dan ruas `SpecimenDetails` (`List<LabSpecimenDetailItem>?`) pada `LabSpecimenResponse`. (2) `LabSpecimenService.GetByOrderAsync`: proyeksi sub-koleksi `LabSpecimenDetails` per wadah (`!IsDelete`), urut `DetailNameSnapshot`, `IsActive` dari `LabSpecimenDetailType`. (3) `LabSpecimenCorrectionService.ApplyDetailsAsync`: penggantian berdasar selisih dan `VAL-150` menggantikan penolakan lama tanpa kode. (4) `MapResponse` (respons siklus hidup) dan daftar berhalaman **tidak** diubah — ruasnya `null` |
| **Dependency** | — |
| **Acceptance criteria** | (a) `by-order` memuat `specimenDetails` sama persis dengan baris `LabSpecimenDetail` wadah itu, nama = snapshot. (b) Wadah tanpa rincian → `[]`. (c) Koreksi volume dengan `detailTypeIds` = himpunan yang sama → nol baris jejak Spesifik Specimen; baris dan snapshot tidak berubah. (d) Rincian tercatat yang kemudian dinonaktifkan **tetap dapat dikirim ulang** — koreksi berhasil. (e) Menambah rincian nonaktif → `422` `VAL-150`. (f) Melepas satu dari dua → satu baris jejak berisi nama lama dan baru. (g) Respons siklus hidup tidak berubah bentuk selain ruas `null` |
| **Verifikasi** | Lewat HTTP pada specimen uji `14e5794d…` (`LAB-RSMMC-000014`; dua Spesifik Specimen tercatat 2026-10-02). Butir (d)–(e) lewat harness — **tidak** dengan menonaktifkan data induk dev bersama tanpa izin |
| **Risiko/pemilik** | **Rendah.** Jebakan: memproyeksikan nama dari data induk alih-alih snapshot, dan menyamakan `null` dengan `[]`. Pemilik: implementer backend |
| **DoD** | Ketujuh AC terbukti; build hijau (`-p:RunAnalyzers=False`); laporan `BE-LAB-88.md`; kolom *Status* 34.1 diperbarui |

## 6aq. Susulan 2026-10-07 — penolakan `start-process` diselaraskan ke `409` (putaran 22, tidak memblokir)

Menurunkan capability map **revision 7** `CAP-P22-03` dan jawaban pemilik modul atas **`Q-P22-02`**
(2026-10-07, *"langsung ke plan-module-delivery memakai rekomendasi di atas"*): layar `FE-LAB-47` menampung
`400` maupun `409` sekarang, dan backend diselaraskan **menyusul** lewat satu task kecil yang **tidak
memblokir** task frontend mana pun.

**Kontrak tidak berubah.** `LAB-STATE-v1` **`r7`** bagian 1 sudah menulis *"`409` bila status bukan
`Accepted`"* untuk `Accepted` → `InProcess`; `LAB-API-v1` `r39` tidak menyebut kode galat `start-process`.
Task ini membuat kode **mengikuti** kontrak yang sudah `approved`. **Nol migration, nol izin baru, nol
endpoint baru.** Backend SHA saat direncanakan: `171dc314` (branch `yoga`).

**Kenapa terpisah dari `BE-LAB-81`.** `BE-LAB-81` sengaja tidak menyentuh `MoveOrderStatusAsync` karena
tindakan lain memakainya, dan mencatat `start-process` tetap `400` sebagai non-regresi. Task ini tidak
membuka kembali keputusan itu: penjaga status `start-process` dipindahkan **sebelum** memanggil
`MoveOrderStatusAsync`, persis cara `CompleteAsync` melakukannya.

### 6aq.1 `BE-LAB-89` — `start-process` menolak status selain `Accepted` dengan `409`

| Butir | Isi |
|---|---|
| **Status** | ❌ **`DILEBUR` ke `BE-LAB-90`** 2026-10-07 (`LAB-REQ-016` butir 3) — keduanya menyunting `StartProcessAsync`. Seluruh AC di bawah menjadi bagian AC `BE-LAB-90`; nomor ini tidak dipakai ulang. *(Sebelumnya ⏳ `SIAP DIKERJAKAN`.)* |
| **Gelombang** | Susulan putaran 22 |
| **Outcome** | Petugas yang menekan *Proses Pemeriksaan* pada pesanan yang baru saja diproses orang lain menerima `409` — *keadaan pesanan sudah berubah* — sama seperti Konfirmasi, Batalkan, dan Selesaikan, bukan `400` yang berarti *isian salah* |
| **Requirement/decision** | `CAP-P22-03` (`Repair`); `Q-P22-02` 2026-10-07; BR-136 butir 4; `LAB-DEC-189` |
| **Kontrak** | `LAB-STATE-v1` `r7` bagian 1 baris `Accepted` → `InProcess`; `LAB-API-v1` `r39` bagian 7 `PUT /lab-orders/{id}/start-process` (`LabOrder : Process`) |
| **Reuse** | `LabOrderConflictException` dan pemetaannya ke `409` di `LabOrderController.ExecuteAsync`; pola penjaga `CompleteAsync` (`LabOrderService.cs:1129`) — periksa status lebih dulu, lalu `MoveOrderStatusAsync` |
| **Cakupan** | (1) `LabOrderService.StartProcessAsync`: muat pesanan; status bukan `Accepted` → `LabOrderConflictException` dengan **bunyi pesan yang sama** dengan hari ini (*"Pesanan berstatus {status} tidak dapat dipindahkan ke InProcess."*). (2) `MoveOrderStatusAsync` **tidak disentuh** — `hold`/`resume` dan tindakan lain tetap menjawab seperti sebelumnya. (3) Komentar `ProducesResponseType` `400` pada `StartProcess` dibiarkan bila masih ada jalan `400` lain; bila tidak ada, dibetulkan. Nol perubahan DTO |
| **Dependency** | Nol |
| **Acceptance criteria** | (a) `start-process` pada `Requested`, `Confirmed`, `InProcess`, `Completed`, `Cancelled`, `OnHold` → `409`, bunyi pesan sama dengan sebelumnya, pesanan tidak berubah, nol riwayat baru. (b) Pada `Accepted` → `200`, `InProcess`, riwayat `Order.StartProcess`. (c) Pesanan tidak ada → `404`. (d) `hold` dan `resume` pada status yang salah tetap `400` (non-regresi). (e) Bentrok `Version` tetap `409` |
| **Verifikasi** | Harness InMemory untuk (a)–(e) — **tidak** menulis ke DB dev bersama. HTTP baca-saja tidak mungkin karena endpoint menulis; jalur `409` dapat diuji lewat HTTP pada pesanan uji yang sudah `InProcess` **tanpa** mengubahnya, hanya bila pemilik mengizinkan pemanggilannya. Build `-p:RunAnalyzers=False` hijau. QBE preflight dan kesesuaian engineering diselesaikan **pada waktu eksekusi** dari `AGENTS.md` backend dan dokumen engineering canonical |
| **Risiko/pemilik** | **Rendah.** Perubahan kode status adalah perubahan perilaku bagi pemanggil. Pemanggil hari ini: **nol**; pemanggil berikutnya `FE-LAB-47` sudah menampung keduanya. Jebakan: mengubah `MoveOrderStatusAsync` sehingga `hold`/`resume` ikut berpindah ke `409` tanpa keputusan. Pemilik: implementer backend |
| **DoD** | Kelima AC terbukti; build hijau; laporan `task/report/backend/BE-LAB-89.md`; kolom *Status* baris ini diperbarui |

### 6aq.2 Yang sengaja tidak menjadi task backend putaran 22

| Yang tidak dijadikan task | Alasan |
|---|---|
| Endpoint penerimaan sampel atomik | `LAB-DEC-191` — kelak amandemen `LAB-API-v1` |
| Jalur baca status Lunas | Milik Billing — `LAB-COORD-010`, `LAB-REQ-008` |
| `hold`/`resume` ke `409` | Tidak diminta; tetap tanpa pemanggil (`LAB-DEC-190`) |
| Penjaga pembatalan pemeriksaan pada pesanan `InProcess` | `LAB-CONFLICT-017` ditutup di layar (`Q-P22-01`), bukan dengan melarang pembatalan |
| Penjaga *hasil hanya sesudah pesanan diterima* | `UNK-P22-03`, di luar `LAB-DEC-188` |
| Mengembalikan `LabOrder : Update` analis | Data izin — `Q-P22-03` |

## 6ar. Gelombang `MVP-12` — `EPIC-LAB-18` urutan Konfirmasi v1 (BR-138), 2026-10-07

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 24** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 25**. Kontrak **`approved` 2026-10-07** lewat
[`LAB-REQ-016`](../approval-requests/2026-10-07-permintaan-urutan-konfirmasi-v1.md) — Yoga Aji Pratama:
*"saya setujui kelima butir di atas, lanjutkan"*. **Nol migration, nol tabel, nol endpoint baru; satu aksi izin.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r40`** bagian 35; `LAB-STATE-v1` **`r8`** bagian 10; `LAB-VAL-v1` **`r17`** bagian 19 (`VAL-71`, `VAL-151`); `LAB-PERM-v1` **revision 13** bagian 15 |
| Keputusan | `LAB-DEC-193`..`LAB-DEC-197`, `LAB-DEC-199`; decisions rev 88 |
| Backend SHA | `f17cb984` (branch `yoga`) — source Laboratorium identik dengan `171dc314` |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-12`* |
| Nomor task | `BE-LAB-90` — **melebur `BE-LAB-89`** (butir 3 `LAB-REQ-016`); `BE-LAB-89` ditandai ❌ `DILEBUR`, nomornya tidak dipakai ulang |
| Gelombang | `MVP-12a`; langkah rilis `MVP-12c` (6ar.2) |

### 6ar.1 `BE-LAB-90` — Konfirmasi pada pesanan yang wadahnya layak, Proses wajib terkonfirmasi, dan izin Konfirmasi tersendiri

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-10-07 sesudah verifikasi `FE-LAB-50`: jalur `200` HTTP (`confirm` pada `Accepted`, lalu `start-process`, `LAB-RSMMC-000003`, akun analis asli) dan `403` per izin (analis: `cancel`, `pathology-context`) terbukti. Temuan di luar task: jawaban detail pesanan (`GetDetailAsync`) tidak membawa `confirmedAt`/`confirmedByName`/`examinerDoctorName`/`confirmedByUserId`/`examinerDoctorId` yang dijanjikan `r13` (T1 [`FE-LAB-50.md`](../task/report/frontend/FE-LAB-50.md)). Semula ⚠ — [`BE-LAB-90.md`](../task/report/backend/BE-LAB-90.md). Harness InMemory **30/30** (`AC-283`..`AC-286`, urutan penjaga, `BE-LAB-89` `400`→`409`, non-regresi `hold`, metadata dan registrasi izin); HTTP asli tiga penolakan sebelum menulis (`VAL-71`, status `409`, `VAL-151`) dengan versi dan riwayat pesanan uji tidak berubah; `LabOrder : Confirm` terdaftar di `SysActionAccess` dev saat startup. Build 0 error. **Batas:** jalur `200` HTTP (menulis) dan `403` per izin (butuh akun pemegang `Confirm` sesudah `MVP-12c`) belum dijalankan |
| **Gelombang** | `MVP-12a` |
| **Outcome** | Analis dapat mengonfirmasi pesanan sesudah sampelnya diterima (urutan v1) tanpa status mundur; tidak ada pesanan yang masuk *Sedang Dikerjakan* sebelum dikonfirmasi; Konfirmasi dijaga izin tersendiri yang tidak membuka Batalkan maupun konteks klinis |
| **Requirement/decision** | `FR-18.1`, `FR-18.2`, `FR-18.3`, `FR-18.4`, `FR-18.5`; `LAB-DEC-193`..`LAB-DEC-197`, `LAB-DEC-199`; `CAP-P22-03` |
| **Kontrak** | `r40` 35.1–35.2; `LAB-STATE-v1` `r8` 10.1–10.3; `LAB-VAL-v1` `r17` 19.1; `LAB-PERM-v1` rev 13 15.2–15.3 |
| **Reuse** | `LabOrderConflictException` → `409` di `LabOrderController.ExecuteAsync`; pola penjaga `CompleteAsync` (periksa dulu, lalu `MoveOrderStatusAsync`); kolom `ConfirmedAt`/`ConfirmedByUserId`/`ExaminerDoctorId` (`BE-LAB-31`); `AppendHistory` riwayat transisi; registrasi aksi otomatis `AccessMenuSeeder` + `PermissionRegistryValidator` |
| **Cakupan** | (1) `LabOrderController.Confirm`: `[AccessAction("Confirm", "Confirm Lab Order", Description = …, AccessType = AccessTypes.Update, SortOrder = 3)]` + `[AccessPermission("LabOrder", "Confirm")]` menggantikan pasangan `Update`. (2) `LabOrderService.ConfirmAsync`: `VAL-71` menerima `Requested` **dan** `Accepted`; status hanya berpindah ke `Confirmed` bila asalnya `Requested`; pada `Accepted` status tetap, jejak konfirmasi terisi, `Version++`, satu riwayat `Order.Confirm` `Accepted`→`Accepted`. `VAL-70`, `VAL-72`, `VAL-73` tidak berubah. (3) `LabOrderService.StartProcessAsync`: muat pesanan → status bukan `Accepted` → `LabOrderConflictException` dengan **bunyi pesan lama** (`409`, dahulu `400`) → `ConfirmedAt` kosong → `LabOrderConflictException` `VAL-151` (`409`) → `MoveOrderStatusAsync` **tanpa perubahan**. (4) `ProducesResponseType(400)` `StartProcess` dicabut bila tidak ada jalan `400` tersisa. **Tidak disentuh:** `MoveOrderStatusAsync`, `CompleteAsync`, `HoldAsync`, `ResumeAsync`, `cancel`, `pathology-context`, DTO, model, migration |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-283`, `AC-284`, `AC-285` (termasuk urutan: `InProcess` tanpa konfirmasi → `409` status, bukan `VAL-151`), `AC-286`, `AC-288` (sisi backend: `Confirm` tanpa `Update` → `confirm` `200`, `cancel` `403`, `pathology-context` `403`; `Update` tanpa `Confirm` → `confirm` `403`). Non-regresi: `hold`/`resume` status salah tetap `400`; `complete` tidak berubah. Registrasi: aplikasi menyala, `PermissionRegistryValidator` lolos, `LabOrder : Confirm` ada di `SysActionAccess` |
| **Verifikasi** | Harness InMemory untuk seluruh AC — **tidak** menulis ke DB dev bersama. HTTP sesudah aplikasi menyala: penolakan yang **pasti ditolak sebelum menulis** boleh dipanggil ke pesanan uji (`confirm` pada `LAB-RSMMC-000002` `InProcess` → `409`; `start-process` pada `000002` → `409` status) — nol tulis. Jalur `200` (`confirm` pada `Accepted`, `start-process` sesudahnya) **menulis**: hanya pada pesanan uji `Accepted` (mis. `LAB-RSMMC-000003`) dengan izin pemilik sesi itu. Baca-saja `SysActionAccess` untuk registrasi. Build `-p:RunAnalyzers=False`. QBE preflight dan kesesuaian engineering diselesaikan **pada waktu eksekusi** dari `AGENTS.md` backend dan dokumen engineering canonical |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) mengubah `MoveOrderStatusAsync` sehingga `hold`/`resume` ikut `409` tanpa keputusan; (b) memeriksa konfirmasi dari **status** `Confirmed` — pesanan yang dikonfirmasi sebelum wadah layak berstatus `Accepted` dan akan ditolak keliru; (c) memindahkan status `Accepted` → `Confirmed` saat konfirmasi terlambat (status mundur, `LAB-DEC-195`); (d) **perubahan hak akses breaking**: sejak deploy, pemegang `Update` saja tidak dapat Konfirmasi — wajib langkah rilis 6ar.2 tanpa jeda. Pemilik: implementer backend |
| **DoD** | Seluruh AC terbukti (harness + HTTP sejauh diizinkan); build hijau; validator lolos; laporan `task/report/backend/BE-LAB-90.md`; kolom *Status* `r40` 35.1 diperbarui |

### 6ar.2 Langkah rilis `MVP-12c` — bukan task programmer

| Langkah | Isi | Pelaksana | Bukti |
|---:|---|---|---|
| 1 | Deploy backend `BE-LAB-90` **bersama** `BE-LAB-91` — satu deploy (`LAB-DEC-202`) | DevOps | `LabOrder : Confirm` ada di `SysActionAccess` (baca-saja); `GET …/lab-orders/examiner-doctor-options` menjawab `200` bagi akun analis |
| 2 | **Segera** beri `LabOrder : Confirm` kepada *Penunjang Medis / Analis Laboratorium* — lewat `POST …/role-access/policies/copy` `overwriteTarget: false` atau penambahan yang **tidak menimpa** set jabatan; **bukan** `POST …/policies` | Superadmin, atas instruksi pemilik modul | Set kebijakan jabatan itu sebelum = sesudah + 1 aksi; akun analis: `confirm` `200`, `cancel` `403`. **Dev: terlaksana 2026-10-07** (izin pemilik modul) — lihat catatan di bawah |
| 3 | Deploy frontend `FE-LAB-50` **bersama** `FE-LAB-51`, dalam **jendela rilis yang sama** dengan langkah 1 | DevOps | Analis memilih dokter pemeriksa dan mengonfirmasi pesanan *Diterima*; baris langsung terbaca dikonfirmasi tanpa muat ulang (`AC-293`) |

**Pelaksanaan langkah 2 di dev (2026-10-07).** `policies/copy` tidak dapat dipakai karena belum ada jabatan sumber yang memegang `Confirm`. Dipakai `POST …/policies` dengan set utuh + `Confirm` **sesudah** kueri baca-saja memastikan jabatan itu punya **0 kebijakan tersembunyi** dari 31 — satu-satunya yang akan terhapus oleh penimpaan. Hasil: 31 → 32, hilang 0, tambahan tepat `LabOrder : Confirm`; analis `confirm` `200`, `cancel` `403`. **Di produksi:** ulangi pra-cek jumlah kebijakan tersembunyi; bila tidak nol, jangan memakai `POST …/policies`.

**Jalur dokter pemeriksa — diputuskan 2026-10-07** (`LAB-DEC-201`, `LAB-DEC-202`, `LAB-REQ-017`). Pemilih dokter dialog Konfirmasi semula memanggil `doctors/options` yang dijaga `KioskRead` dan menjawab `403` bagi analis (T2 [`FE-LAB-50.md`](../task/report/frontend/FE-LAB-50.md)). Penggantinya daftar milik Lab (`BE-LAB-91`, `FE-LAB-51`). **Ketiga langkah dijalankan dalam satu jendela rilis** — tidak boleh ada lingkungan dengan `VAL-151` aktif tanpa daftar dokter Lab, dan tidak ada Konfirmasi sementara lewat akun admin.

**Jeda langkah 1 → 2:** analis tidak dapat mengonfirmasi, sehingga pesanan yang belum dikonfirmasi tidak dapat
diproses. **Larangan:** memberi `LabOrder : Update` kepada analis sebagai jalan pintas (`LAB-PERM-v1` rev 13 15.6).

### 6ar.3 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Status baru, kolom baru, migration | `LAB-DEC-195`; `ConfirmedAt` sudah membedakan |
| Konfirmasi pada `InProcess`; syarat konfirmasi pada `complete` | `LAB-DEC-196` |
| Izin Batalkan bagi analis | `LAB-OPEN-052` |
| Endpoint *konfirmasi + proses* | Opsi *langsung proses* tetap ditunda `LAB-DEC-188` |

### 6ar.4 `MVP-12` diperluas — BR-139 (dokter pemeriksa bagi pengonfirmasi, jejak konfirmasi rincian), 2026-10-07

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 25** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 26**. Kontrak **`approved` 2026-10-07** lewat
[`LAB-REQ-017`](../approval-requests/2026-10-07-permintaan-daftar-dokter-pemeriksa.md) — Yoga Aji Pratama:
*"Setuju kelima butir"*. **Nol migration, nol tabel, nol aksi izin; satu endpoint baca baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r41`** bagian 36; `LAB-PERM-v1` **revision 14** bagian 16. `LAB-STATE-v1` `r8` dan `LAB-VAL-v1` `r17` tidak berubah |
| Keputusan | `LAB-DEC-200`..`LAB-DEC-203` (BR-139); decisions rev 89 (sha256 `27e83fac…77ea104`) |
| Backend SHA | `f17cb984` (branch `yoga`) + working tree `BE-LAB-90` (`LabOrderController.cs`, `LabOrderService.cs` belum di-commit) |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-12` diperluas — BR-139* |
| Nomor task | `BE-LAB-91` |
| Gelombang | `MVP-12a`; langkah rilis `MVP-12c` (6ar.2, **serempak** sejak `LAB-DEC-202`) |

#### `BE-LAB-91` — Daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian pesanan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`BE-LAB-91.md`](../task/report/backend/BE-LAB-91.md) bagian 8. Semula ⚠ (harness 47/47, HTTP baca-saja 10/10; `403` belum diamati). `GET examiner-doctor-options`: dr. Bima tanpa `Confirm` `403`, Bayu `403`, Gilang `200`; dipakai Konfirmasi sungguhan `LAB-RSMMC-000028` |
| **Gelombang** | `MVP-12a` |
| **Outcome** | Analis pemegang `LabOrder : Confirm` dapat memuat daftar dokter aktif untuk dipilih sebagai dokter pemeriksa **tanpa** izin master dokter SDM; sesudah Konfirmasi, jawaban server langsung membawa siapa, kapan, dan dokter mana — sehingga layar tidak perlu muat ulang |
| **Requirement/decision** | `FR-18.8`, `FR-18.9`, `FR-18.10`; `LAB-DEC-200`, `LAB-DEC-201`, `LAB-DEC-203`; T1/T2 [`FE-LAB-50.md`](../task/report/frontend/FE-LAB-50.md) |
| **Kontrak** | `r41` 36.2–36.4; PERM rev 14 16.3 |
| **Reuse** | Pola kueri `MstDoctor` milik Lab di `LabConfirmingDoctorResolver` (BR-65); bentuk `PagedResult<T>` dan endpoint `options` Lab (`LabOrganismController.GetOptions`); sub-kueri nama konfirmator dan dokter pemeriksa di `LabMonitoringService`; aksi `LabOrder : Confirm` yang sudah terdaftar (`BE-LAB-90`) |
| **Cakupan** | (1) `LabOrderDtos.cs`: `LabExaminerDoctorOptionQuery` (`Search` maks 100, `PageNumber` bawaan 1, `PageSize` bawaan 25 maks 50) dan `LabExaminerDoctorOptionResponse` (`Id`, `DoctorCode`, `FullName`, `SpecialistName`) — **tepat empat ruas**. (2) `LabOrderService`: predikat statis privat dokter-dapat-dipilih (`!IsDelete && IsActive`) dipakai **bersama** oleh `VAL-73` di `ConfirmAsync` dan daftar baru — perilaku `VAL-73` tidak berubah; `GetExaminerDoctorOptionsAsync` (baca, tanpa transaksi, `ILike` pada nama/kode/spesialisasi, urut nama lalu kode, jepit halaman). (3) `GetDetailAsync`: isi `ConfirmedAt`, `ConfirmedByUserId`, `ConfirmedByName`, `ExaminerDoctorId`, `ExaminerDoctorName` — ekspresi sama dengan `LabMonitoringService`; `MapDetailResponse` (jalur pembuatan) **tidak** diubah. (4) `LabOrderController`: `[HttpGet("examiner-doctor-options")]`, `[AccessAction("Confirm", "Confirm Lab Order", Description = "Melihat pilihan dokter pemeriksa untuk konfirmasi pesanan", AccessType = AccessTypes.Update, SortOrder = 3)]`, `[AccessPermission("LabOrder", "Confirm")]`, `ProducesResponseType` `200`/`403`; **tanpa** `<summary>` XML pada action. (5) Kolom *Status* `r41` 36.2 diperbarui |
| **Dependency** | `BE-LAB-90` ✅ (working tree) |
| **Acceptance criteria** | `AC-289` (dokter aktif saja; nonaktif dan terhapus tidak muncul; pencarian; urutan; jepit halaman), `AC-290` (`403` tanpa `Confirm` — termasuk pemegang `Read` saja dan `Update` saja; tepat empat ruas, nol data kontak/pribadi), `AC-292` (jawaban `confirm` dan `GET /{id}` membawa lima ruas terisi; pesanan belum dikonfirmasi → lima ruas `null`). Tambahan: dokter yang ada di daftar lolos `VAL-73`; `PermissionRegistryValidator` lolos dan nol aksi baru di `SysActionAccess` |
| **Verifikasi** | Harness InMemory untuk seluruh AC termasuk dokter nonaktif/terhapus buatan — **tidak** menulis ke DB dev bersama. HTTP baca-saja ke backend lokal: daftar dengan akun analis (`200`) dan dengan akun tanpa `Confirm` (`403`); `GET /{id}` `LAB-RSMMC-000003` (sudah dikonfirmasi) → lima ruas terisi. Nol tulis dibutuhkan |
| **Risiko/pemilik** | **Rendah–sedang.** Jebakan: (a) menulis syarat aktif dua kali sehingga daftar dan `VAL-73` kelak menyimpang; (b) memproyeksikan entitas `MstDoctor` utuh lalu memangkasnya di memori — data pribadi ikut terbaca dan berisiko terserialisasi; proyeksikan empat ruas langsung di kueri; (c) lupa jalur aksi lain yang memakai `GetDetailOrThrowAsync` — memang diinginkan ikut membawa ruas; (d) mendeklarasikan `AccessType` berbeda dari aksi `Confirm` yang sudah ada — registrasi aksi bentrok. Pemilik: implementer backend. QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical |
| **DoD** | Seluruh AC terbukti (harness + HTTP baca-saja); build hijau (`-p:RunAnalyzers=False`); validator lolos; laporan `task/report/backend/BE-LAB-91.md`; kolom *Status* `r41` 36.2 diperbarui |

#### Yang sengaja tidak menjadi task backend BR-139

| Yang tidak dijadikan task | Alasan |
|---|---|
| Perubahan `KioskRead` atau `DoctorController` | Milik SDM — `LAB-DEC-201` |
| Penyaring dokter lab/spesialisasi/jadwal jaga | `LAB-DEC-200` |
| Aksi izin baca tersendiri | `LAB-DEC-201`, butir 3 `LAB-REQ-017` |
| Perubahan `MapDetailResponse` | Butir 5 `LAB-REQ-017` — pesanan baru belum pernah dikonfirmasi |

## 6as. Gelombang `MVP-13` — `EPIC-LAB-19` Beranda Lab mengikuti susunan v1 (BR-140), 2026-10-08

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 28** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 29**. Kontrak **`approved` 2026-10-08** lewat
[`LAB-REQ-021`](../approval-requests/2026-10-08-permintaan-kontrak-beranda.md) — Yoga Aji Pratama: *"Setuju 11 butir"*.
**Nol tabel, nol kolom, nol index, nol migration, nol aksi izin; tiga endpoint baca baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r44`** bagian 39; `LAB-VAL-v1` **`r20`** bagian 22 (`VAL-154`); `LAB-PERM-v1` **revision 16** bagian 18. `LAB-STATE-v1` `r10` dan `LAB-INT-v1` `r6` tidak berubah |
| Keputusan | `LAB-DEC-204`..`LAB-DEC-211` (BR-140), `LAB-FE-035`; decisions rev 92 (sha256 `66e759a8…f55399f`) |
| Backend SHA | `38c8a4f4` (branch `yoga`) — satu commit sesudah snapshot manifest `f4e79c4e`; nol berkas yang disentuh gelombang ini berubah perilakunya |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-13` — BR-140 Beranda* |
| Nomor task | `BE-LAB-92`, `BE-LAB-93` |
| Gelombang | `MVP-13a`; langkah rilis `MVP-13c` (6as.3) |

**Kenapa dua task.** Masing-masing dapat diverifikasi sendiri lewat satu permukaan layar: `BE-LAB-92` memberi kartu dan
tabel terbaru (dipakai `FE-LAB-52`), `BE-LAB-93` memberi grafik (dipakai `FE-LAB-53`). Keduanya menyentuh berkas
service dan DTO yang sama, sehingga dikerjakan **berurutan**, bukan sejajar.

### 6as.1 `BE-LAB-92` — Ringkasan hari ini dan pesanan terbaru Beranda

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`BE-LAB-92.md`](../task/report/backend/BE-LAB-92.md) bagian 8. Semula ⚠ (harness 34/34; `403` belum diamati). `dashboard/today` dan `dashboard/recent-orders`: Bayu tanpa `LabOrder : Read` `403`, dr. Bima `200` |
| **Gelombang** | `MVP-13a` |
| **Outcome** | Pemegang `LabOrder : Read` memperoleh angka kartu *hari ini* dan *fokus operasional* (kecuali *Jenis laboratorium*) serta 10 pesanan terakhir dari server, dengan hari dibaca WIB dan angka *menunggu validasi* yang sama persis dengan Antrean Validasi |
| **Requirement/decision** | `FR-19.2`, `FR-19.3`, `FR-19.6`, `FR-19.8`, `FR-19.9`; `LAB-DEC-205`, `LAB-DEC-208`, `LAB-DEC-209`, `LAB-DEC-211`; `LAB-REQ-021` butir 1–6, 9, 10 |
| **Kontrak** | `r44` 39.2, 39.3, 39.5, 39.6, 39.7; PERM rev 16 18.2 |
| **Reuse** | `AppDateTimeHelper.OperationalDate()`/`OperationalDateToUtc()` (batas hari WIB); kueri antrean validasi `LabWorklistService.GetValidationQueueAsync` (`HasResultStatus(Final)`, `LabReleasableDisciplines`, pengecualian *Sementara*); sub-kueri nama pasien dan No. RM di `LabMonitoringService`; urutan `RequestedAt ?? CreateDateTime` daftar pantau; atribut akses `GetSummary` |
| **Cakupan** | (1) `DTOs/LabDashboardDtos.cs` **baru**: `LabDashboardTodayResponse` (sembilan ruas 39.3) dan `LabDashboardRecentOrderResponse` (delapan ruas 39.5). (2) `LabWorklistService`: syarat `Where` dasar `GetValidationQueueAsync` (sebelum `onlyCito` dan pencarian) **diangkat** ke method privat `ValidationQueueSource(stage, disciplines)` — antrean memakainya, **perilaku tidak berubah**; method publik baru `CountAwaitingValidationAsync(CancellationToken)`. (3) `Services/LabDashboardService.cs` **baru**: `GetTodayAsync(DateTime? asOf, CancellationToken)` dan `GetRecentOrdersAsync(CancellationToken)` — `AsNoTracking`, proyeksi, tanpa transaksi; rumus 28.3 (*Menunggu* tanpa batal, persentase `MidpointRounding.AwayFromZero` dan 0 saat 0, CITO dua sumber 28.2 bahan 1, total sepanjang waktu); `procedureNames` dari `LabOrderedProcedure` tidak dibatalkan urut `CreateDateTime`, jatuh ke `Procedure.ProcedureName`. (4) `LabOrderController`: `[HttpGet("dashboard/today")]` dan `[HttpGet("dashboard/recent-orders")]`, `[AccessAction("Read", "Read Lab Order", Description = …, AccessType = AccessTypes.Read, SortOrder = 1)]` dengan bunyi PERM rev 16 18.2, `[AccessPermission("LabOrder", "Read")]`, `ProducesResponseType` `200`/`403`; **tanpa** `<summary>` XML pada action; pesan sukses 39.3/39.5. (5) `Program.cs`: `AddScoped<LabDashboardService>()` dekat `LabWorklistService`. (6) Kolom *Status* dua baris `r44` 39.2 diperbarui |
| **Dependency** | Nol task pendahulu. `MVP-12` dan putaran 27 sudah di HEAD `38c8a4f4` |
| **Acceptance criteria** | `AC-295` — data 28.3: 12/8/3/25%/2; pesanan 23.30 WIB kemarin dan 00.00 WIB besok tidak terhitung, 06.30 WIB hari ini terhitung; CITO yang hanya ada pada permintaan tanpa wadah terhitung, juga yang hanya lewat *Tandai Cito*. `AC-296` — `awaitingValidationCount` = `totalData` antrean tahap *Menunggu Validasi* pada data yang sama; *Sementara* dan PA tidak terhitung; nol kueri ke tabel pengguna/SDM di jalur `today`. `AC-299` — maks. 10 baris, urutan 39.5, termasuk *Dibatalkan*, `procedureNames` dan jatuhannya. `AC-301` — `403` tanpa `LabOrder : Read`. Tambahan: 0 pesanan → `completionPercent` 0; regresi antrean (isi, urutan, `totalData` sama sebelum-sesudah pengangkatan); `PermissionRegistryValidator` lolos, nol aksi baru di `SysActionAccess` |
| **Verifikasi** | Harness InMemory (memori: uji yang menulis di harness, **bukan** DB dev bersama) untuk seluruh AC dengan `asOf` tetap. HTTP baca-saja ke backend lokal dengan akun analis: kedua endpoint `200`; `awaitingValidationCount` dibandingkan `totalData` `GET /lab-worklists/validation-queue?stage=AwaitingValidation` pada saat yang sama; akun tanpa `LabOrder : Read` → `403` bila tersedia. Build `-p:RunAnalyzers=False`, server lokal dimatikan dulu. Nol tulis dibutuhkan |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) membandingkan tanggal UTC mentah — pesanan 00.00–06.59 WIB jatuh ke hari lalu; (b) menyalin rumus antrean alih-alih mengangkatnya — dua rumus akan bercabang; (c) mengubah urutan atau penyaring antrean saat mengangkat — regresi diam-diam pada `FE-LAB-42`; (d) CITO hanya dari `LabExamination` seperti `hasCito` — kartu pagi hari 0; (e) **memperbaiki cacat 28.8 (salin kesegeraan saat wadah dibuat) di task ini** — dilarang, menunggu keputusan `/grill-me`; (f) memuat entitas `MstPatient` utuh — proyeksikan dua ruas saja. Pemilik: implementer backend. QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical |
| **DoD** | Seluruh AC terbukti (harness + HTTP baca-saja); build hijau; validator lolos; laporan `task/report/backend/BE-LAB-92.md`; kolom *Status* `r44` 39.2 diperbarui |

### 6as.2 `BE-LAB-93` — Ringkasan tahunan Beranda dan `VAL-154`

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`BE-LAB-93.md`](../task/report/backend/BE-LAB-93.md) bagian 8. Semula ⚠ (harness 56/56; `403` belum diamati). `dashboard/yearly`: Bayu tanpa `LabOrder : Read` `403`, dr. Bima `200` |
| **Gelombang** | `MVP-13a` |
| **Outcome** | Pemegang `LabOrder : Read` memperoleh hitungan pemeriksaan per disiplin, jumlah disiplin aktif, dan tren pesanan 12 bulan untuk tahun terpilih dan tahun sebelumnya; tahun di luar 2000 sampai tahun berjalan WIB ditolak dengan pesan yang jelas |
| **Requirement/decision** | `FR-19.3` (*Jenis laboratorium*), `FR-19.4`, `FR-19.5`, `FR-19.8`; `LAB-DEC-206`, `LAB-DEC-207`, `LAB-DEC-211`; `LAB-REQ-021` butir 2, 7, 8, 10 |
| **Kontrak** | `r44` 39.2, 39.4, 39.8; VAL `r20` 22.1 (`VAL-154`); PERM rev 16 18.2 |
| **Reuse** | `LabDashboardService` dan `LabDashboardDtos.cs` dari `BE-LAB-92`; batas WIB `AppDateTimeHelper`; disiplin jatuhan ke katalog seperti `VAL-126`; pola penolakan `422` laporan operasional (`VAL-149`) |
| **Cakupan** | (1) `LabDashboardDtos.cs`: `LabDashboardYearlyQuery` (`Year` `int?`), `LabDashboardYearlyResponse`, `LabDashboardDisciplineCountResponse`, `LabDashboardMonthlyOrderResponse` (39.4). (2) `LabDashboardService.GetYearlyAsync(int? year, DateTime? asOf, CancellationToken)`: rentang tahun WIB; hitungan pemeriksaan 39.8 (pemeriksaan bukan `Voided`/`Cancelled` + permintaan `Ordered`, pesanan tidak `Cancelled`) dikelompokkan per disiplin di SQL; `disciplines` **selalu tiga butir** urutan tetap; `unclassifiedExaminationCount`; `activeDisciplineCount`; tren: tarik **satu kolom** waktu acuan pesanan bukan `Cancelled`/`Draft` untuk dua tahun, ubah ke WIB, kelompokkan per bulan **di memori**; **selalu 12 butir**. (3) `VAL-154` di controller atau service: di luar 2000..tahun berjalan WIB → `422` *"Tahun tidak sah. Pilih tahun 2000 sampai tahun berjalan."*; kosong → tahun berjalan WIB. (4) `LabOrderController`: `[HttpGet("dashboard/yearly")]`, `[FromQuery] LabDashboardYearlyQuery`, atribut akses PERM rev 16 18.2, `ProducesResponseType` `200`/`400`/`403`/`422`; tanpa `<summary>` XML. (5) Kolom *Status* baris `yearly` `r44` 39.2 diperbarui |
| **Dependency** | `BE-LAB-92` |
| **Acceptance criteria** | `AC-297` — pesanan *Dibatalkan* yang pemeriksaannya tidak dibatalkan **tidak** terhitung; permintaan belum masuk wadah terhitung; permintaan `Fulfilled` tidak terhitung dua kali; pemeriksaan `Voided` tidak terhitung; disiplin kosong jatuh ke katalog; tak tergolong terpisah; tahun berbeda → angka berbeda. `AC-298` — 12 bulan dua seri; *Dibatalkan*/*Draft* tidak terhitung; pesanan 2026-01-31 23.30 WIB masuk Januari, 2026-12-31 23.30 WIB masuk Desember 2026 (bukan Januari 2027 UTC-nya). `VAL-154` — 1999 → `422`, tahun depan → `422`, kosong → tahun berjalan, batas pergantian tahun WIB (2026-12-31 17.30 UTC = 2027); `year=duaribu` → `400`. `AC-301` — `403` tanpa izin |
| **Verifikasi** | Harness InMemory dengan `asOf` tetap. HTTP baca-saja: `year=2026` dan tanpa `year` → `200`, 3 butir disiplin dan 12 bulan; `year=1999` → `422`. Build `-p:RunAnalyzers=False`. Catat lama kueri tahunan pada DB dev (`LAB-REQ-021` butir 10 — index hanya bila > 1 detik). Nol tulis |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) mengelompokkan bulan dengan aritmetika tanggal di SQL — berbeda antar-provider, juga di harness; (b) menarik entitas pesanan utuh untuk tren — tarik satu kolom; (c) menghitung `LabOrderedProcedure` `Fulfilled` beserta pemeriksaannya — hitungan ganda; (d) membiarkan disiplin tanpa data hilang dari `disciplines` — layar mengandalkan tiga butir tetap; (e) membaca "tahun berjalan" dari `DateTime.UtcNow.Year`. Pemilik: implementer backend. QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical |
| **DoD** | Seluruh AC dan `VAL-154` terbukti (harness + HTTP baca-saja); lama kueri tahunan tercatat; build hijau; laporan `task/report/backend/BE-LAB-93.md`; kolom *Status* `r44` 39.2 diperbarui |

### 6as.3 Langkah rilis `MVP-13c` — bukan task programmer

| Urutan | Langkah | Syarat |
|---:|---|---|
| 1 | Deploy backend `BE-LAB-92` + `BE-LAB-93` | Aditif — frontend lama tidak memanggil endpoint baru; **boleh lebih dulu** (`02-backend-architecture.md` 28.7) |
| 2 | Deploy frontend `FE-LAB-52` + `FE-LAB-53` | Langkah 1 sudah berjalan di lingkungan yang sama — tanpa itu Beranda baru menampilkan galat di setiap bagian baru |
| 3 | Pemeriksaan sesudah rilis | Akun analis membuka Beranda; angka *Hasil menunggu validasi* = jumlah di Antrean Validasi |

Nol migration, nol pemberian izin.

### 6as.4 Yang sengaja tidak menjadi task backend BR-140

| Yang tidak dijadikan task | Alasan |
|---|---|
| Perbaikan CITO hilang saat wadah dibuat (usulan `LAB-CONFLICT-019`) | Belum diputuskan — `02-backend-architecture.md` 28.8; `/grill-me` |
| Rumus CITO baru pada daftar pantau | Sama — menunggu 28.8 |
| Index `RequestedAt`/`CreateDateTime` | `LAB-REQ-021` butir 10 — hanya bila terukur lambat, task tersendiri |
| Perubahan `GET /lab-orders/summary` | `LAB-REQ-021` butir 1 |
| Siaran SignalR | `LAB-DEC-210` — `POST-MVP` |

## 6at. Gelombang `MVP-14` — CITO dari pemesanan sampai ke pemeriksaan (putaran 28, `LAB-CONFLICT-019`), 2026-10-09

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 29** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 30**. Kontrak **`approved` 2026-10-09** lewat
[`LAB-REQ-022`](../approval-requests/2026-10-09-permintaan-kontrak-cito-wadah.md) — Yoga Aji Pratama: *"setuju keenam
butir"*. **Nol tabel, nol kolom, nol index, nol endpoint, nol aksi izin; satu migration data saja.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r45`** bagian 40. `LAB-STATE-v1` `r10`, `LAB-VAL-v1` `r20`, `LAB-PERM-v1` revision 16, `LAB-INT-v1` `r6` tidak berubah |
| Keputusan | `LAB-DEC-225`..`LAB-DEC-228` (`LAB-DEC-228` diperluas `LAB-REQ-022` butir 4); decisions rev 93 |
| Backend SHA | `e6c0e451` (branch `yoga`) — berkas yang disentuh (`LabSpecimenService.cs`) tidak berubah sejak fakta F28 dibaca |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-14` — CITO dari pemesanan* |
| Nomor task | `BE-LAB-94` |
| Gelombang | `MVP-14a`; langkah rilis `MVP-14c` (6at.2) |

**Kenapa satu task.** Perubahan kode dan migration data menjawab satu pertanyaan petugas — *"apakah pasien CITO ini
didahulukan?"* — dan diverifikasi lewat permukaan yang sama (`GET /lab-examinations/by-order/{id}`, daftar pantau).
Kode tanpa migration membiarkan antrean hari rilis tetap salah; migration tanpa kode membiarkan wadah berikutnya salah
lagi. Keduanya kecil dan menyentuh satu service.

### 6at.1 `BE-LAB-94` — Pemeriksaan mewarisi CITO saat wadah direncanakan dan diambil ulang, beserta perbaikan data lama

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — cek layar 2026-10-09 dengan analis Gilang pada pesanan uji `LAB-RSMMC-000024` (lencana, saringan, Nota, Daftar Kerja). Semula ⚠ — 2026-10-09, [`BE-LAB-94.md`](../task/report/backend/BE-LAB-94.md). harness InMemory **18/18**; SQL migration di PostgreSQL 15 devYoga dalam transaksi `ROLLBACK` **13/13** (langkah 1–3, rantai A→B→C, idempoten, `Down` berpenanda; nol perubahan tersimpan terbukti); build 0 error; EF mengenali migration sebagai yang terbaru; snapshot tidak berubah; regresi HTTP baca-saja normal. **Batas:** `AC-318`/`AC-319` sisi layar belum diamati (dev tanpa pesanan CITO dari pemesanan; izin tulis data uji tidak diberikan). Temuan T1 di laporan |
| **Gelombang** | `MVP-14a` |
| **Outcome** | Pemeriksaan yang lahir dari permintaan CITO langsung CITO; wadah pengganti tidak lagi menghapus CITO; pekerjaan yang masih berjalan saat rilis ikut dipulihkan sekali, dengan jejak riwayat dan dapat dibalik |
| **Requirement/decision** | `LAB-DEC-226`, `LAB-DEC-227`, `LAB-DEC-228` (+ `LAB-REQ-022` butir 4); `LAB-REQ-022` butir 1–6; `EPIC-LAB-01`, `EPIC-LAB-02` (PRD bagian 30) |
| **Kontrak** | `r45` 40.2, 40.3, 40.4 |
| **Reuse** | `PlanAsync` → `CreateExaminationsAsync` → `MarkOrderedProceduresFulfilledAsync` yang sudah ada; kueri `pemeriksaanLama` di `RequestRecollectionAsync`; aksi riwayat `Examination.SetUrgency` dan `LabTransitionHistory`; pola migration data `20260921032943_BackfillEmergencyDoctorAssignment` (penanda dapat dikenali, `Down` berpenanda, cap sistem `Guid.Empty`) |
| **Cakupan** | (1) `LabSpecimenService.cs`: record privat `LabExaminationPlan(MstProcedure Procedure, LabExaminationUrgency Urgency, DateTime? UrgencyMarkedAt, Guid? UrgencyMarkedByUserId)`; `CreateExaminationsAsync` menerima `IReadOnlyList<LabExaminationPlan>` dan menulis ketiga ruas kesegeraan dari rencana — selain itu tidak berubah. (2) `PlanAsync`: baca `LabOrderedProcedures` pesanan itu (bukan `Cancelled`, bukan terhapus) → peta `ProcedureId → Urgency`; bila lebih dari satu permintaan aktif untuk prosedur yang sama, **`Cito` bila salah satunya `Cito`** (turunan `LAB-DEC-226`: keduanya dipenuhi pemeriksaan yang sama lewat `MarkOrderedProceduresFulfilledAsync`); tanpa permintaan → `Routine`; penanda **kosong**. Boleh memakai ulang bacaan permintaan penjagaan `VAL-68`/`VAL-69` bila ada di jalur yang sama. (3) `RequestRecollectionAsync`: rencana dari `pemeriksaanLama` — `Urgency`, `UrgencyMarkedAt`, `UrgencyMarkedByUserId` disalin apa adanya. (4) `AddAsync` (`LabExaminationService`) dan `SetUrgencyAsync` **tidak disentuh**. (5) Migration `<timestamp>_BackfillLabExaminationUrgencyFromOrderedProcedure`, **data saja** — `ApplicationDbContextModelSnapshot` tidak berubah: langkah 1–2 (permintaan CITO, `LAB-DEC-228`) lalu langkah 3 (wadah pengganti, butir 4, CTE rekursif sepanjang `SupersededSpecimenId`), persis `02-backend-architecture.md` 29.6; satu baris `LabTransitionHistory` per pemeriksaan (`ReasonCode = 'LAB-CONFLICT-019'`, `ActorUserId`/`CreateBy` `Guid.Empty`), `Version + 1`; `Down` membalik hanya baris berpenanda. (6) Kueri hitung kering (`SELECT count(*)`, predikat sama untuk langkah 1–2 dan langkah 3) ditulis di laporan task untuk dipakai langkah rilis 6at.2 |
| **Dependency** | Nol task pendahulu. `MVP-13` sudah di HEAD |
| **Acceptance criteria** | `AC-318` sisi backend — permintaan Hemoglobin `Cito` + Leukosit `Routine` → rencana wadah → `urgency` `Cito`/`Routine`, `urgencyMarkedAt` `null` keduanya; daftar pantau `hasCito = true`; daftar kerja `onlyCito` memuat Hemoglobin. `AC-319` sisi backend — sesudah `ChargeEligibleAt` + batas waktu prosedur, Hemoglobin muncul di `cito-overdue`. `AC-320` — pengganti dari: `Cito` lahir (penanda kosong → kosong), `Cito` lewat *Tandai Cito* (penanda tersalin), cito dicabut (`Routine` berpenanda). `AC-321` — langkah 1–2: memenuhi predikat → `Cito` + tepat satu riwayat + `Version + 1`; pesanan *Selesai*/*Dibatalkan*, pemeriksaan *Gugur*/*Dibatalkan*, penanda terisi → tidak berubah; langkah 3 termasuk rantai A → B → C; jalan kedua 0 baris; `Down` membalik hanya baris berpenanda. `AC-322` — pesanan tanpa permintaan → `Routine`; kartu CITO Beranda sama sebelum-sesudah. Tambahan: dua permintaan aktif prosedur sama (satu `Cito`) → `Cito`; tambah manual tetap `Routine` |
| **Verifikasi** | Harness InMemory untuk (1)–(3) dan `AC-318`..`AC-320`, `AC-322` (uji yang menulis **di harness**, bukan DB dev bersama). SQL migration (`AC-321`) diuji pada PostgreSQL **non-bersama** bila tersedia; bila tidak, dijalankan di DB dev **di dalam transaksi yang di-`ROLLBACK`** — hanya dengan izin pemilik modul per sesi. Hitung kering baca-saja di DB dev dicatat (2026-10-09: 0 dan 0). Build `-p:RunAnalyzers=False`, server lokal dimatikan dulu. HTTP/peramban dengan pesanan uji ber-CITO dari pemesanan **menulis** (rencana wadah) — izin pemilik per sesi; dev belum punya pesanan seperti itu |
| **Risiko/pemilik** | **Sedang** (keselamatan klinis: prioritas cito; data sungguhan diubah migration). Jebakan: (a) mengisi penanda pada wadah pertama — melanggar `LAB-DEC-226`; (b) membaca permintaan pada jalur ambil ulang — menghapus pencabutan dokter (`LAB-DEC-227`); (c) melupakan pesanan lama tanpa permintaan — harus tetap `Routine`; (d) mengubah `AddAsync` — di luar scope (`LAB-REQ-022` butir 3); (e) migration ikut mengubah snapshot/skema; (f) langkah 3 sebelum langkah 1–2 — riwayat ganda; (g) rantai A → B → C hanya dibaca satu tingkat — C tidak pulih; (h) `Version` tidak dinaikkan; (i) `database update` ke DB dev tanpa instruksi (memori: hanya atas instruksi); (j) `Guid.Empty` sebagai `ActorUserId` — pastikan kolom tanpa FK ke `AspNetUsers` sebelum dipakai (preseden IGD memakai `CreateBy`, bukan pelaku). Pemilik: implementer backend. QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical |
| **DoD** | `AC-318`..`AC-322` sisi backend terbukti (harness + SQL migration); hitung kering dev tercatat; build hijau; migration tanpa perubahan snapshot; laporan `task/report/backend/BE-LAB-94.md` berisi kueri hitung kering |

### 6at.2 Langkah rilis `MVP-14c` — bukan task programmer

| Urutan | Langkah | Syarat |
|---:|---|---|
| 1 | **Hitung kering** di lingkungan tujuan — kueri baca-saja dari laporan `BE-LAB-94`; catat jumlah baris langkah 1–2 dan langkah 3 | Sebelum apa pun. Angka besar yang tak terduga → berhenti, tanyakan pemilik modul |
| 2 | Deploy backend `BE-LAB-94` | Urutan terhadap langkah 3 tidak penting (`02-backend-architecture.md` 29.6) |
| 3 | `database update` — menerapkan `BackfillLabExaminationUrgencyFromOrderedProcedure` | **Atas instruksi pemilik** per lingkungan. Tanpa downtime |
| 4 | Hitung kering ulang → **0** | Bukti idempoten di lingkungan sungguhan |
| 5 | Pemeriksaan sesudah rilis | Pemeriksaan yang dipulihkan berlencana CITO di Daftar Pasien Lab dan naik di Daftar Kerja |

> **Kemajuan devYoga 2026-10-09** (instruksi pemilik modul): langkah 1 ✅ (0 dan 0); langkah 2 — backend lokal sudah memuat
> `BE-LAB-94`, deploy server dev **belum** (milik pemilik); langkah 3 ✅ lewat skrip khusus migration ini — **bukan**
> `database update`, karena `20261006150000_AddInvoiceDateAndTermsToFinReceivableInvoiceBatch` (Keuangan) juga tertunda dan
> tidak disetujui; riwayat 296 → 297, data tidak berubah; langkah 4 ✅ (0); langkah 5 ✅ 2026-10-09 — pesanan uji `LAB-RSMMC-000024`, analis Gilang (lihat laporan `BE-LAB-94`). **Di lingkungan lain**,
> periksa `migrations list` dulu — bila ada migration lain tertunda, pakai `migrations script <sebelumnya> <ini>` seperti di sini.

Nol deploy frontend, nol pemberian izin. **Mundur:** `database update` ke migration sebelumnya (menjalankan `Down`), lalu
kembalikan biner.

### 6at.3 Yang sengaja tidak menjadi task

| Yang tidak dijadikan task | Alasan |
|---|---|
| Task frontend | Nol berkas berubah — kelima layar membaca `LabExamination.Urgency` (29.7). Teks *"dari pemesanan"* pengganti `-` di rincian pesanan: `DEV_DISCRETION`, opsional, belum diminta |
| Tambah pemeriksaan manual mencari permintaan | `LAB-REQ-022` butir 3 |
| Kolom `UrgencySource` | 29.8 — ditolak |
| Perbaikan pesanan *Selesai*/*Dibatalkan* | `LAB-DEC-228`, sejalan `VAL-04` |

### 6at.4 `BE-LAB-95` — Rencana ulang sesudah wadah dibatalkan dan pendahulu tanpa penanda (putaran 29)

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-09, [`BE-LAB-95.md`](../task/report/backend/BE-LAB-95.md). Harness InMemory 24/24 (`AC-323`..`AC-325`, butir 3, batas pesanan lain, + 18 regresi `BE-LAB-94`); build 0 error; nol migration |
| **Gelombang** | `MVP-14a` (susulan) |
| **Outcome** | Keputusan dokter (*Tandai Cito* atau pencabutannya) tidak hilang saat wadah dibatalkan lalu direncanakan ulang; pemeriksaan lama tanpa penanda tidak lagi menurunkan "biasa" palsu ke wadah baru |
| **Requirement/decision** | `LAB-DEC-229`; `LAB-REQ-023` butir 1–5 |
| **Kontrak** | `r46` bagian 41 |
| **Reuse** | `LabExaminationPlan`, `ResolveOrderedUrgencyAsync`, `CreateExaminationsAsync` dari `BE-LAB-94` |
| **Cakupan** | (1) `PlanAsync`: kueri proyeksi pemeriksaan pesanan itu untuk prosedur yang direncanakan (tidak terhapus) → per prosedur pilih `CreateDateTime` terbaru; bila **berpenanda**, rencana menyalin `Urgency` + penanda; selain itu kesegeraan permintaan seperti `BE-LAB-94`. (2) `RequestRecollectionAsync`: pemeriksaan lama berpenanda → salin (tidak berubah); tanpa penanda → `ResolveOrderedUrgencyAsync` atas prosedur yang disalin. (3) Nol perubahan migration, controller, DTO |
| **Dependency** | `BE-LAB-94` ⚠ (berkas yang sama, working tree) |
| **Acceptance criteria** | `AC-323` — pendahulu Cito berpenanda → salin. `AC-324` — pencabutan berpenanda → `Routine` berpenanda walau permintaan Cito. `AC-325` — pendahulu tanpa penanda + permintaan Cito → `Cito` kosong; tanpa pendahulu → permintaan. Butir 3 — ambil ulang dengan pemeriksaan lama `Routine` tanpa penanda + permintaan Cito → `Cito`. Regresi seluruh harness `BE-LAB-94` |
| **Verifikasi** | Harness InMemory (perluas `be94harness`). Build `-p:RunAnalyzers=False` dengan server lokal dimatikan dulu. Nol tulis ke DB bersama |
| **Risiko/pemilik** | **Rendah.** Jebakan: (a) memilih pendahulu dari pesanan lain; (b) memakai pendahulu tanpa penanda — menghidupkan cacat `LAB-CONFLICT-019`; (c) memilih pemeriksaan **baru** yang sedang dibuat sebagai pendahulunya sendiri — kueri dijalankan sebelum `CreateExaminationsAsync`. Pemilik: implementer backend. QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical |
| **DoD** | `AC-323`..`AC-325` + butir 3 terbukti; regresi `BE-LAB-94` hijau; build hijau; laporan `task/report/backend/BE-LAB-95.md` |

## 6au. Gelombang `MVP-15` — `EPIC-LAB-20` Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`), 2026-10-20

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 32** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 32**. Kontrak **`approved` 2026-10-20** — Yoga Aji Pratama: *"Setuju
keenam butir (Direkomendasikan)"* atas keempat kontrak dan keenam butir 32.10. **Nol tabel, nol kolom; satu index; dua
resource izin baru; satu aturan validasi baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r49`** bagian 44; `LAB-PERM-v1` **revision 17** bagian 19; `LAB-VAL-v1` **`r21`** bagian 23 (`VAL-155`); `LAB-STATE-v1` **`r11`** bagian 13 — keempatnya **`approved` 2026-10-20**. `LAB-INT-v1` `r6` tidak berubah |
| Keputusan | `LAB-DEC-230`..`LAB-DEC-249`; decisions rev 115 |
| Gerbang | `LAB-RCG-001` rev 13 0H `READY_FOR_DOMAIN_DESIGN`; `LAB-DA-001` rev 11 A8 `DOMAIN_ARCHITECTURE_READY` |
| Backend SHA | **`4d3e4f98`** (branch `yoga`) — capability map rev 9 dipindai pada SHA yang sama |
| Frontend SHA | **`7fb1e1d3e`** (branch `YogaV2`) |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-15`* |
| Nomor task | `BE-LAB-96`..`BE-LAB-100` |
| Gelombang | `MVP-15a` (`BE-LAB-96`), `MVP-15b` (`BE-LAB-97`), `MVP-15c` (`BE-LAB-98`), `MVP-15d` (`BE-LAB-99`, `BE-LAB-100`); langkah rilis `MVP-15e` (6au.6) |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan **pada waktu
eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`). Roadmap
ini tidak menggantikannya.

**Build lokal** memakai `-p:RunAnalyzers=False`, **sesudah server lokal BE dan FE dimatikan**. Aplikasi dijalankan dengan
`ASPNETCORE_ENVIRONMENT=Development`. **Uji yang menulis** memakai harness InMemory (`Tests/` diabaikan `.gitignore`;
uji baru butuh `git add -f`). **Basis data pengembangan dipakai bersama** — menulis baris uji atau menerapkan migration ke
devYoga butuh instruksi pemilik modul pada saat task dikerjakan, bukan izin dari roadmap ini.

**Urutan.** `BE-LAB-96` dan `BE-LAB-97` saling lepas dan boleh sejajar. `BE-LAB-98` butuh `BE-LAB-96`. `BE-LAB-99` butuh
`BE-LAB-98` (pencatat bersama dan berkas `LabFilterMetadataFactory.cs`/`Program.cs` yang sama) dan dianjurkan sesudah
`BE-LAB-97` (pembatalan baru selalu beralasan). `BE-LAB-100` butuh `BE-LAB-99`.

### 6au.1 `BE-LAB-96` — Definisi hitung Beranda dipindah ke satu tempat bersama

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-20, [`BE-LAB-96.md`](../task/report/backend/BE-LAB-96.md). Uji karakterisasi harness InMemory **byte-identik** sebelum dan sesudah (berkas harness tidak disunting); build lulus; aplikasi menyala; Beranda Lab dan `GET /dashboard/yearly` diperiksa dengan superadmin (tren 2026 = 23 pesanan, cocok dengan basis data). Nol migration |
| **Gelombang** | `MVP-15a` — task pertama, tersendiri |
| **Outcome** | Beranda dan Statistik Pesanan kelak menghitung pesanan dan pemeriksaan dengan **satu** definisi. **Nol perilaku berubah** bagi pengguna mana pun |
| **Requirement/decision** | `FR-20.6`; `LAB-DEC-242`, `LAB-DEC-246`; `INV-59`; `ARCH-GAP-LAB-15` |
| **Kontrak** | `r49` 44.5 baris `GET /lab-orders/dashboard/yearly` (*nol perubahan perilaku*) |
| **Reuse** | Isi `LabDashboardService.GetYearlyAsync` (`LabDashboardService.cs:227-290`) — **dipindah, tidak ditulis ulang**, termasuk penyaringan `Draft` yang tidak simetris (`ARCH-GAP-LAB-15`) dan disiplin order → katalog (`VAL-126`) |
| **Cakupan** | (1) `Services/LabOrderDemandQuery.cs` baru — `CountedOrders`, `CountedExaminations`, `PendingOrderedProcedures` atas rentang UTC; `AddScoped` di `Program.cs`. (2) `LabDashboardService` memanggilnya; salinan kueri lama **dihapus** |
| **Dependency** | Nol |
| **Acceptance criteria** | `T-S16B-13` — `GET /lab-orders/dashboard/yearly` identik sebelum dan sesudah pada data uji yang sama (seluruh disiplin, `UnclassifiedExaminationCount`, dua belas bulan dua tahun) |
| **Verifikasi** | Uji karakterisasi harness InMemory **ditulis dan lulus sebelum** pemindahan, lalu lulus **tanpa disunting** sesudahnya; build hijau |
| **Risiko/pemilik** | **Sedang** — seluruh angka Statistik Pesanan bersandar padanya. Jebakan: (a) *merapikan* `Draft` saat memindah — perubahan perilaku Beranda yang tidak disetujui; (b) meninggalkan salinan lama *"untuk jaga-jaga"* — melanggar `INV-59`. Pemilik: implementer backend |
| **DoD** | Satu class bersama; nol salinan; uji karakterisasi hijau dua putaran; nol migration; laporan `task/report/backend/BE-LAB-96.md` |

### 6au.2 `BE-LAB-97` — Alasan wajib pada batal pemeriksaan dan batal wadah (`VAL-155`)

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-20, [`BE-LAB-97.md`](../task/report/backend/BE-LAB-97.md). Harness InMemory **15/15**; build lulus; HTTP pada aplikasi berjalan: batal pemeriksaan dan wadah beralasan kosong → `422` *"Alasan pembatalan wajib diisi."*, status dibaca ulang tetap (nol tulis). Nol migration |
| **Gelombang** | `MVP-15b` |
| **Outcome** | Setiap pembatalan pemeriksaan dan wadah — dari pemanggil mana pun — beralasan; yang kosong ditolak `422` tanpa menulis apa pun |
| **Requirement/decision** | `FR-20.10`; `LAB-DEC-237`, `LAB-DEC-247`; `INV-60`; BR-148, BR-154 |
| **Kontrak** | `r49` 44.5; `LAB-VAL-v1` `r21` `VAL-155`; `LAB-STATE-v1` `r11` 13.1 |
| **Reuse** | Bunyi pesan `VAL-74` (`LabOrderService.cs:1707`); `LabExaminationValidationException` dan `LabSpecimenValidationException` yang sudah dipetakan ke `422` |
| **Cakupan** | (1) `Constants/LabCancellationReason.cs` baru — `Require`, `MissingMessage`. (2) `LabExaminationService.CancelAsync` (`:259`): penjaga alasan **sesudah** `Voided`, `Cancelled`, `ReleasedAt`. (3) `LabSpecimenService.CancelAsync` (`:1201`): penjaga alasan **sesudah** *sudah dibatalkan*. (4) Jalur `CancelAllForOrderInMemoryAsync` **tidak** disentuh. (5) `ProducesResponseType` `422` pada kedua endpoint bila belum ada |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-326`, `AC-327` — `T-S16B-01`, `T-S16B-02`, `T-S16B-03` |
| **Verifikasi** | Harness InMemory: alasan `null`, `""`, `"  "`, `"\n"` → `422` pesan sama, status tetap, **nol** baris `LabTransitionHistory`; pemeriksaan dirilis tanpa alasan → pesan rilis; batal order beralasan → wadah ikut batal tanpa ditolak. Regresi uji batal yang sudah ada hijau |
| **Risiko/pemilik** | **Rendah.** Jebakan: memasang penjaga **sebelum** penjaga keadaan — pemeriksaan dirilis lalu menjawab pesan alasan, melanggar `AC-327`; memasang penjaga pada jalur ikut-order — pembatalan order beralasan ikut gagal |
| **DoD** | `AC-326`, `AC-327` terbukti; nol migration; laporan `BE-LAB-97.md` |

### 6au.3 `BE-LAB-98` — Statistik Pesanan beserta unduhan `.xlsx`, pencatat cetak, dan izinnya

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-20, [`BE-LAB-98.md`](../task/report/backend/BE-LAB-98.md). Harness **29/29**; regresi Beranda identik; registri izin valid (1755); HTTP superadmin di devYoga: total pesanan Sep–Okt 23 = tren Beranda, PK/PA/MB setahun = Beranda, `.xlsx` sah, print-log `200`, log aplikasi lengkap tanpa pasien. **`403` terbukti** dengan akun dr. Bima (`AC-330`, laporan bagian 8). Temuan uji HTTP diperbaiki: konverter enum teks pada isi JSON print-log |
| **Gelombang** | `MVP-15c` |
| **Outcome** | Pemegang `LabOrderStatisticsReport : Read` melihat beban permintaan per jenis kunjungan → unit → disiplin dengan angka yang sama dengan Beranda; pemegang `Export` mengunduh `.xlsx` dan mencatat cetak |
| **Requirement/decision** | `FR-20.5`..`FR-20.9`; `LAB-DEC-231`, `233`, `241`..`246`, `248`; `INV-59` |
| **Kontrak** | `r49` 44.3, 44.4; `LAB-PERM-v1` rev 17 19.2, 19.3, 19.5; `VAL-147`..`149` (`r21` 23.2) |
| **Reuse** | `LabOrderDemandQuery` (`BE-LAB-96`); `LabOperationalReportService.ResolvePeriod`; pola controller, `[AccessController]`, `[AccessAction]`/`[AccessPermission]`, dan `UnduhAsync` `LabOperationalReportController`; `LabFilterMetadataFactory.LabOperationalReport()` (`:685`); jalur baca `Encounter.ServiceUnit`/`EncounterType` (`LabMonitoringService.cs:157`); pola `XLWorkbook` `FinanceReceivableAgingReportService.cs:255-372` |
| **Cakupan** | (1) `Controllers/LabOrderStatisticsReportController.cs` — route `api/v1/health-services/laboratory-management/lab-order-statistics-reports`, `[Tags("Health Services / Laboratory Management / Lab Order Statistics Report")]`, resource `LabOrderStatisticsReport`; `GET /filters/metadata`, `GET /` (`Read`); `GET /export`, `POST /print-log` (`Export`). (2) `Services/LabOrderStatisticsReportService.cs` — `GetAsync`, `GetFilterMetadataAsync` (unit layanan dari `MstServiceUnit` aktif). (3) `DTOs/LabOrderStatisticsReportDtos.cs` — persis 32.4. (4) **`Services/LabReportXlsxWriter.cs`** dan **`Services/LabReportOutputLogger.cs`** baru — dipakai juga `BE-LAB-100`. (5) `LabFilterMetadataFactory.LabOrderStatisticsReport()`. (6) `AddScoped` empat class di `Program.cs` |
| **Dependency** | `BE-LAB-96` |
| **Acceptance criteria** | `AC-333`, `AC-334`, `AC-335`, `AC-336`, `AC-337` (bagian Statistik), `AC-330` (bagian Statistik) — `T-S16B-06`, `09`, `10`, `11`, `12`, `14` |
| **Verifikasi** | Harness: angka sama dengan `GET /dashboard/yearly` pada data yang sama; gugur dan batal tidak dihitung; *Belum terklasifikasi*; *Unit tidak tercatat*; respons dan `.xlsx` **tanpa** No. RM/nama (cari string). HTTP lokal: `403` bagi `LabOrder : Read` saja dan bagi `LabOperationalReport : Read` saja; `Read` tanpa `Export` → `/export` dan `/print-log` `403`. Aplikasi menyala dan `PermissionRegistryValidator` menerima resource baru. `app.log`: satu baris `.Export` dan satu `.Print` dengan isi di teks pesan |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) rumus hitung kedua di service laporan (`INV-59`); (b) payload log berisi `Id`/`Name`; (c) membaca unit layanan lewat endpoint `service-units/options` (`403` bagi Analis) alih-alih di dalam metadata laporan; (d) `.xlsx` dibentuk dari kueri kedua, bukan dari respons layar |
| **DoD** | Empat endpoint berjalan; dua aksi izin terdaftar; `.xlsx` terbuka di Excel dengan angka sebagai angka; log sesuai 19.5; laporan `BE-LAB-98.md` |

### 6au.4 `BE-LAB-99` — Laporan Pembatalan: daftar, detail, penyaring, index, dan jejak baca

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-20, [`BE-LAB-99.md`](../task/report/backend/BE-LAB-99.md). Harness **19/19**; regresi `BE-LAB-98` 29/29 dan Beranda identik; registri izin valid (1756); HTTP devYoga: dua peristiwa nyata tampil benar, detail, `404`, log baca tanpa pasien. Migration `20261020084310_AddLabTransitionHistoryActionOccurredAtIndex` **diterapkan ke devYoga** 2026-10-20 (`MVP-15e` butir 1; riwayat 342). **`403` terbukti** dengan akun dr. Bima |
| **Gelombang** | `MVP-15d` |
| **Outcome** | Pemegang `LabCancellationReport : Read` melihat siapa membatalkan apa, kapan, dan mengapa — satu baris per peristiwa, total yang sama di setiap halaman — dan membuka detailnya; setiap pembukaan daftar tercatat tanpa identitas pasien |
| **Requirement/decision** | `FR-20.1`..`FR-20.4`, `FR-20.7`, `FR-20.11`; `LAB-DEC-232`, `237`..`240`; 32.10 no. 1, 3, 4, 5; `INV-58` |
| **Kontrak** | `r49` 44.2 (lima endpoint baca), 44.4; `LAB-PERM-v1` rev 17 19.2–19.5; `VAL-147`..`149` |
| **Reuse** | `ResolvePeriod`; sub-kueri `MstPatient` lewat `Encounter.PatientId` **persis** `LabOrderService.cs:502-520`; kamus nama pelaku `LabExaminationService.cs:1054-1061`; paging `Math.Clamp(PageSize, 1, 100)` (`LabOrderService.cs:150`); `LabReportOutputLogger` (`BE-LAB-98`) bagi log `.Read` |
| **Cakupan** | (1) `Controllers/LabCancellationReportController.cs` — route `.../lab-cancellation-reports`, resource `LabCancellationReport`; `GET /filters/metadata`, `GET /cancelled-by-options`, `GET /`, `GET /{historyId}` (`Read`). (2) `Services/LabCancellationReportService.cs` — `GetListAsync`, `GetDetailAsync`, `GetCancelledByOptionsAsync`, `GetFilterMetadataAsync`. (3) `DTOs/LabCancellationReportDtos.cs` dan enum `LabCancellationKind`. (4) `LabFilterMetadataFactory.LabCancellationReport()`. (5) Index `(Action, OccurredAt)` di `LabTransitionHistoryConfiguration.cs` dan migration **`AddLabTransitionHistoryActionOccurredAtIndex`**, dibangkitkan di atas snapshot terkini. (6) Log `LabCancellationReport.Read` per `GET /` |
| **Dependency** | `BE-LAB-98` (pencatat bersama, `LabFilterMetadataFactory`, `Program.cs`); `BE-LAB-97` (dianjurkan) |
| **Acceptance criteria** | `AC-328`, `AC-329`, `AC-330` (bagian Pembatalan), `AC-331`, `AC-332` (total) — `T-S16B-04`..`07`, `T-S16B-08` (total), `T-S16B-15` |
| **Verifikasi** | Harness: order lima pemeriksaan dibatalkan + satu pemeriksaan dibatalkan sendiri → dua baris; detail memuat kelima pemeriksaan dan wadah; `ReasonNote` kosong → `isReasonRecorded = false`, tetap terhitung; batas WIB 1 Oktober 06.30; `totals` sama di halaman 1–3 dengan `pageSize` 10; `Specimen.Cancel` bukan baris. HTTP lokal: izin seperti `BE-LAB-98`; `404` bagi `historyId` yang bukan peristiwa batal. Migration: `Up` → index ada, `Down` → hilang, **nol baris berubah**. `app.log`: baris `.Read` **tanpa** No. RM, nama, maupun alasan |
| **Risiko/pemilik** | **Sedang — satu-satunya layar Lab yang membuka identitas banyak pasien sekaligus.** Jebakan: (a) membaca status pemeriksaan alih-alih peristiwa (F30-18) — pemeriksaan di order batal hilang atau ganda; (b) menyalin identitas atau alasan ke log; (c) total dihitung dari halaman; (d) migration menyeret perubahan modul lain dari snapshot lama |
| **DoD** | Empat endpoint berjalan; index naik-turun terbukti; log `.Read` sesuai 19.5; laporan `BE-LAB-99.md` |

### 6au.5 `BE-LAB-100` — Laporan Pembatalan: unduhan `.xlsx` dan pencatat cetak

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-20, [`BE-LAB-100.md`](../task/report/backend/BE-LAB-100.md). Harness **31/31** (termasuk regresi `BE-LAB-99`); regresi `BE-LAB-98` dan Beranda lulus; registri 1757; HTTP devYoga: unduhan berisi seluruh baris (paging diabaikan), print-log `200`, log tanpa pasien. **`403` bagi `Read` tanpa `Export` terbukti** dengan akun dr. Bima |
| **Gelombang** | `MVP-15d` |
| **Outcome** | Pemegang `LabCancellationReport : Export` mengunduh seluruh baris hasil penyaring sebagai `.xlsx` dan mencatat cetak; isi berkas sama dengan layar; log tanpa identitas pasien dan alasan |
| **Requirement/decision** | `FR-20.3`, `FR-20.8`, `FR-20.9`; `LAB-DEC-233`, `LAB-DEC-248` |
| **Kontrak** | `r49` 44.2 (`GET /export`, `POST /print-log`), 44.4 (berkas); `LAB-PERM-v1` rev 17 19.3, 19.5 |
| **Reuse** | `LabReportXlsxWriter`, `LabReportOutputLogger` (`BE-LAB-98`); `GetAllForExportAsync` dibentuk dari fungsi yang sama dengan `GetListAsync` (`BE-LAB-99`) |
| **Cakupan** | (1) `LabCancellationReportService.GetAllForExportAsync` — baris yang sama tanpa paging. (2) `LabReportXlsxWriter.Write(LabCancellationReportExport)`. (3) `GET /export` dan `POST /print-log` dengan `[AccessPermission("LabCancellationReport", "Export")]` |
| **Dependency** | `BE-LAB-99`, `BE-LAB-98` |
| **Acceptance criteria** | `AC-332`, `AC-337` (bagian Pembatalan) — `T-S16B-08`, `T-S16B-12` |
| **Verifikasi** | Penyaring 21 baris → berkas **21** baris data, kolom sama dengan layar, *Alasan tidak dicatat* tertulis; `Read` saja → `403`; `app.log`: satu `.Export`, satu `.Print`, isi di teks pesan, **tanpa** No. RM/nama/alasan |
| **Risiko/pemilik** | **Sedang — jalur data pasien keluar sistem.** Jebakan: memasang `Read` pada endpoint keluaran; kueri ekspor terpisah yang berbeda dari layar |
| **DoD** | Dua endpoint berjalan; log sesuai; laporan `BE-LAB-100.md` |

### 6au.6 Langkah rilis `MVP-15e`

| Langkah | Isi | Wewenang |
|---:|---|---|
| 1 | Terapkan `AddLabTransitionHistoryActionOccurredAtIndex` ke devYoga lewat skrip per migration — cek `migrations list` dulu; bila ada migration lain tertunda, pakai skrip khusus. ✅ **2026-10-20** — satu-satunya yang tertunda; uji kering lalu `COMMIT`, riwayat 342 | **Instruksi pemilik modul** saat itu |
| 2 | Admin memberi `LabOrderStatisticsReport : Read`/`Export` dan `LabCancellationReport : Read`/`Export` kepada jabatan pembaca (Kepala Instalasi, manajemen). POST Role Access **menimpa seluruh set** — baca dulu, kirim ulang utuh. ✅ **Kepala Instalasi 2026-10-20** (set 41 → 45, bertahap `Read` lalu `Export`, nol izin hilang). **Manajemen: ditunda** — keputusan pemilik modul 2026-10-21: master jabatan devYoga belum punya jabatan manajemen pelayanan (hanya *Manajer Finance*, *Manajer HR*), dan laporan berisi data pasien tidak diberikan kepada keduanya; admin memberikannya begitu jabatannya dibuat | Admin / pemilik modul |
| 3 | Data uji: satu order per jenis kunjungan Rawat Inap, IGD, unit Kamar Bersalin; satu pembatalan lama tanpa alasan; satu pemeriksaan gugur; satu pemeriksaan tanpa disiplin (`T-S16B-16`). ✅ **2026-10-21** lewat API (superadmin): kunjungan Rawat Inap/unit Rawat Inap, IGD/unit Kamar Bersalin, IGD/unit IGD (pasien uji 00-00-00-15..17); pesanan `LAB-RSMMC-000025` (Rawat Inap), `000026` (prosedur katalog uji tanpa disiplin, prosedurnya lalu dinonaktifkan), `000027` (Kamar Bersalin), `000028` (IGD), `000029` (lima pemeriksaan, dibatalkan beralasan), `000030` (dibatalkan; alasan dikosongkan lewat **satu `UPDATE` SQL** bertransaksi untuk meniru data lama). Pemeriksaan gugur sudah ada (`000001`, September) | **Izin tulis** pemilik modul 2026-10-21 |
| 4 | Verifikasi HTTP dan peramban dengan akun asli dr. Bima (Kepala Instalasi) dan Gilang (Analis — wajib `403`). ✅ **HTTP dr. Bima 2026-10-20**; ✅ **HTTP Gilang 2026-10-21** (kesepuluh endpoint `S16b` `403`, kontrol positif `200`); ✅ **peramban dr. Bima 2026-10-21** — `FE-LAB-54` 51/51, `FE-LAB-55` 73/73, `FE-LAB-56` 32/32, data uji 12/12 (`T-S16B-04`, `05`, `11`, `16`; isi `.xlsx`); Gilang tanpa menu dan *Akses Ditolak* | Baca-saja |

### 6au.7 Yang sengaja tidak menjadi task backend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Delapan laporan `S16b-3` | Kesebelas butir belum diserahkan (`LAB-DEC-181`) |
| Rincian per kategori | `LAB-COORD-021` |
| Asal *via kiosk*, kamar perawatan | `LAB-OPEN-055` |
| Status `Cancelled` pada pemeriksaan saat order dibatalkan | A8.5 — perilaku lama dipertahankan |
| PDF cetak dari server | `LAB-DEC-248` memilih cetak dari layar |

## 6av. Gelombang `MVP-16` — `EPIC-LAB-21` Penjadwalan ulang pemeriksaan (`S20-1`), 2026-11-25

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 33** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 33**. Kontrak **`approved` 2026-11-25** — Yoga Aji Pratama: *"setuju
semua sesuai rekomendasi, lanjut plan-module-delivery"* atas keempat kontrak dan keenam butir 33.10. **Satu kolom
(`LabOrder.PlannedDate`), satu tabel (`LabOrderReschedule`), satu migration, satu aksi izin + seeder, sebelas aturan
validasi, nol status baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r50`** bagian 45; `LAB-PERM-v1` **revision 18** bagian 20; `LAB-VAL-v1` **`r22`** bagian 24 (`VAL-156`..`VAL-166`); `LAB-STATE-v1` **`r12`** bagian 14 — keempatnya **`approved` 2026-11-25**. `LAB-INT-v1` `r6` tidak berubah |
| Keputusan | `LAB-DEC-251`..`LAB-DEC-277` (tanpa `LAB-DEC-255`, superseded); decisions rev 143 |
| Gerbang | `LAB-RCG-001` rev 14 0I `READY_FOR_DOMAIN_DESIGN`; `LAB-DA-001` rev 12 A9 `DOMAIN_ARCHITECTURE_READY` |
| Backend SHA | **`4d2c0162`** (branch `yoga`) — capability map rev 10 dipindai pada SHA yang sama |
| Frontend SHA | **`004524f4c`** (branch `YogaV2`) |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-16`* |
| Nomor task | `BE-LAB-101`..`BE-LAB-103` |
| Gelombang | `MVP-16a` (`BE-LAB-101`), `MVP-16b` (`BE-LAB-102`), `MVP-16c` (`BE-LAB-103`); frontend `MVP-16d`; langkah rilis `MVP-16e` (6av.4) |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan **pada waktu
eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` — prefix `Lab`
`ACTIVE`). Roadmap ini tidak menggantikannya.

**Build lokal** memakai `-p:RunAnalyzers=False`, **sesudah server lokal BE dan FE dimatikan**. Aplikasi dijalankan dengan
`ASPNETCORE_ENVIRONMENT=Development`. **Uji yang menulis** memakai harness InMemory (`Tests/` diabaikan `.gitignore`;
uji baru butuh `git add -f`). **Basis data pengembangan dipakai bersama** — menerapkan migration atau menulis baris uji ke
devYoga butuh instruksi pemilik modul pada saat task dikerjakan, bukan izin dari roadmap ini.

**Urutan.** Berantai: `BE-LAB-101` → `BE-LAB-102` → `BE-LAB-103`. `BE-LAB-102` dan `BE-LAB-103` menyentuh
`LabOrderService.cs` dan `LabOrderDtos.cs` yang sama — **jangan sejajar**.

**Peringatan rilis (33.7).** Kolom `PlannedDate` wajib. Migration yang diterapkan **tanpa** kode `BE-LAB-101` membuat setiap
pembuatan pesanan gagal. Migration dan kode `BE-LAB-101` diterapkan **bersama**, ke devYoga hanya atas instruksi.

### 6av.1 `BE-LAB-101` — Tanggal rencana pada pesanan, tabel riwayat, dan migration

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-11-25, [`BE-LAB-101.md`](../task/report/backend/BE-LAB-101.md). Build lulus; harness SQLite **25/25**; SQL migration dibuktikan di PostgreSQL 15.15 sungguhan (isi awal WIB lintas tengah malam, NOT NULL, FK `Restrict`, turun–naik bersih). Migration **belum** diterapkan ke devYoga — langkah rilis 6av.4 no. 1; HTTP aplikasi berjalan menunggu langkah itu |
| **Gelombang** | `MVP-16a` — task pertama |
| **Outcome** | Setiap pesanan Lab — baru maupun lama — punya tanggal rencana WIB. Pesanan baru bertanggal hari ini kecuali pemanggil mengirim tanggal ke depan; tanggal lampau ditolak. Tabel riwayat jadwal ulang siap dipakai `BE-LAB-102`. **Nol perubahan perilaku** bagi pemanggil yang tidak mengirim tanggal |
| **Requirement/decision** | `FR-21.1`; `LAB-DEC-252`, `253`, `263`, `269`; 33.10 no. 1 (tabel tersendiri), no. 5 (isi awal bukan peristiwa); `INV-68` |
| **Kontrak** | `r50` 45.3 (ruas `plannedDate` detail), 45.4; `LAB-VAL-v1` `r22` `VAL-166` |
| **Reuse** | `AppDateTimeHelper.OperationalDate()` + pola `DateOnly` MCU (`McuExaminationService.cs:1574`, `McuOrderComponent.ScheduledDate`); `CreateAsync` (`LabOrderService.cs:913`) dan `CreateByExaminationsCoreAsync` (`:1196`) — termasuk jalur `CreateForMcuAsync` yang lewat inti yang sama; pemetaan `LabOrderValidationException` → `422` yang ada |
| **Cakupan** | (1) `Models/LabOrder.cs`: `DateOnly PlannedDate`; navigasi `Reschedules`. (2) `Models/LabOrderReschedule.cs` **baru** (data dictionary 24.3). (3) `Repositories/Configurations/HealthServices/LabOrderConfiguration.cs` (**biarkan di akar** — utang teknis 33.4): `HasColumnType("date")`, wajib, `IX_LabOrder_PlannedDate`. (4) `Repositories/Configurations/HealthServices/LaboratoryManagement/LabOrderRescheduleConfiguration.cs` **baru**: FK `Restrict`, `varchar(1000)`, index `(LabOrderId, OccurredAt)`. (5) `ApplicationDbContext`: `DbSet<LabOrderReschedule> LabOrderReschedules`. (6) Migration **`AddLabOrderPlannedDateAndReschedule`** + Designer + snapshot, lima langkah 33.7 — kolom nullable → `UPDATE` WIB → NOT NULL → index → tabel; `Down` lengkap. (7) DTO: `CreateLabOrderRequest.PlannedDate`, `CreateLabOrderByExaminationsRequest.PlannedDate` (`DateOnly?`); `LabOrderDetailResponse.PlannedDate`. (8) Pembuatan pesanan: kosong → hari ini WIB; lampau → `422` `VAL-166` **sebelum** pesanan apa pun ditulis; berlaku bagi setiap pesanan hasil pemecahan disiplin |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-339` — `T-S20-01`, `T-S20-02` |
| **Verifikasi** | Harness InMemory: pembuatan tanpa tanggal = hari ini WIB (termasuk 00.30 WIB = 17.30 UTC hari sebelumnya); dengan tanggal ke depan tersimpan; kemarin → `422`, nol pesanan. **SQL isi awal** dibuktikan pada PostgreSQL 15 portabel port 55432 (harness SQLite tidak mengenal `AT TIME ZONE`): baris `18:30 UTC` → tanggal WIB keesokannya; nol baris `PlannedDate IS NULL`; `Down` lalu `Up` bersih. Build hijau; aplikasi menyala |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) memakai `DateTime.UtcNow.Date` sebagai *hari ini* — salah tujuh jam setiap malam; (b) memetakan `PlannedDate` sebagai `DateTime` tengah malam UTC; (c) menulis baris `LabOrderReschedule` saat isi awal — melanggar 33.10 no. 5; (d) memindah `LabOrderConfiguration.cs` sambil lalu. Pemilik: implementer backend; penerapan migration ke devYoga: Yoga Aji Pratama |
| **DoD** | `AC-339` terbukti; migration + Designer + snapshot di working tree, **tidak** diterapkan otomatis; laporan `task/report/backend/BE-LAB-101.md` |

### 6av.2 `BE-LAB-102` — Aksi jadwal ulang, aturan kelayakan, riwayat, izin, dan seeder

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-11-26, [`BE-LAB-102.md`](../task/report/backend/BE-LAB-102.md). Build lulus; harness SQLite **144/144** (`T-S20-03`..`11`, `14`, `15`, uji urutan, uji murni `Evaluate`/`IsOverdue`, filter izin + validator startup, seeder sekali jalan); kontrol negatif 4/4 mutan tertangkap (jebakan a, b, c, f). Nol migration. HTTP `403`/`200` dengan akun asli menunggu langkah rilis 6av.4 no. 1–2 |
| **Gelombang** | `MVP-16b` |
| **Outcome** | Pemegang `LabOrder : Reschedule` memindahkan tanggal rencana pesanan yang masih sebelum sampel diambil; sistem menolak pesanan yang sampelnya diambil/ditolak, kunjungannya selesai, ber-CITO aktif, atau bertaut MCU — dengan pesan yang **sama** dengan penanda layar. Setiap jadwal ulang tercatat; riwayat terbaca pemegang `LabOrder : Read`. Analis memperoleh izin otomatis lewat seeder |
| **Requirement/decision** | `FR-21.2`..`FR-21.7`, `FR-21.9`, `FR-21.13`; `LAB-DEC-252`, `254`, `256`, `257`, `261`, `262`, `264`, `268`, `270`..`276`; 33.10 no. 2, 3, 4; `INV-61`..`INV-67`, `INV-69` |
| **Kontrak** | `r50` 45.2; `LAB-PERM-v1` rev 18 bagian 20; `LAB-VAL-v1` `r22` `VAL-156`..`VAL-165`; `LAB-STATE-v1` `r12` 14.1 |
| **Reuse** | Token `LabOrder.Version` dan tangkapan `DbUpdateConcurrencyException` (`LabOrderService.cs:821-832`); pola alasan `VAL-74` (`:1915-1920`); penjaga kunjungan `VAL-67` (`:1233-1240`); `StatusBeforeHold` pesanan dan wadah; `TerminalSpecimenStatuses` (`LabSpecimenService.cs:52-56`); pemetaan galat `Cancel` di controller; jalur nama pelaku `r48`; pola `OperatingRoomHandoverPermissionSeeder` + baris `Program.cs:2930`; `_loggerService.InfoAsync` (isi di **teks pesan** — payload diabaikan) |
| **Cakupan** | (1) `Services/LabRescheduleEligibility.cs` **baru** — `Evaluate` dan `IsOverdue` statis atas potret, urutan penilaian 33.4 (MCU → status → wadah efektif → kunjungan → CITO). (2) `LabOrderService.RescheduleAsync`: muat → `version` (`VAL-165`) → potret + `Evaluate` (`409`) → isi (`VAL-157`..`159`, `422`) → ubah `PlannedDate`, `Version++`, sisip `LabOrderReschedule` → **satu** `SaveChangesAsync` → log tanpa alasan/identitas pasien. (3) `GetRescheduleHistoryAsync`. (4) `LabOrderController`: `PUT {id}/reschedule` (`[AccessAction("Reschedule", "Reschedule Lab Order", AccessType = AccessTypes.Update)]`, `[AccessPermission("LabOrder", "Reschedule")]`), `GET {id}/reschedules` (`LabOrder : Read`); `ProducesResponseType` `200/400/403/404/409/422`. (5) DTO `RescheduleLabOrderRequest` (`[MaxLength(1000)] Reason` tanpa `[Required]`, `DateOnly PlannedDate`, `int? Version`), `LabOrderRescheduleResponse`. (6) `Seeders/LabOrderReschedulePermissionSeeder.cs` **baru** + satu baris `Program.cs` sesudah `AccessMenuSeeder` |
| **Dependency** | `BE-LAB-101` |
| **Acceptance criteria** | `AC-338`, `AC-340`..`AC-343`, `AC-347`..`AC-350`, `AC-352`, `AC-354`, `AC-355` — `T-S20-03`..`T-S20-11`, `T-S20-14`, `T-S20-15` |
| **Verifikasi** | Harness InMemory per kasus `T-S20-03`..`09`, `14` — termasuk **nol** baris riwayat dan tanggal tetap pada setiap penolakan; uji urutan: pesanan `Accepted` tanpa alasan → `409` (bukan `422`). Uji `Evaluate` murni tanpa basis data untuk setiap cabang. Validator izin startup lulus dengan aksi baru. Seeder: startup pertama memberi pemegang `Hold`; cabut lalu startup ulang → tidak diberikan lagi (`T-S20-11`). Laporan Pembatalan periode yang sama tidak memuat jadwal ulang (`T-S20-15`). Build hijau; HTTP `403` dengan akun tanpa izin (sandi minta ke pemilik) |
| **Risiko/pemilik** | **Sedang-tinggi** — keselamatan klinis (CITO, sampel). Jebakan: (a) CITO hanya dibaca dari pemeriksaan — CITO **permintaan** terlewat (`VAL-163`); (b) penanda MCU hanya `CoveringMcuOrderId` — komponen di luar paket lolos (`VAL-164`, `LAB-DEC-272`); (c) wadah `RecollectionRequired` ikut menolak (`LAB-DEC-276`); (d) penjaga isi sebelum penjaga keadaan; (e) dua `SaveChanges` — melanggar `INV-69`; (f) alasan ikut dicatat di log. Pemilik: implementer backend |
| **DoD** | Seluruh AC di atas terbukti; nol migration baru; laporan `task/report/backend/BE-LAB-102.md` |

### 6av.3 `BE-LAB-103` — Penanda kelayakan, *Terlewat*, daftar pantau, dan kiosk

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-11-26, [`BE-LAB-103.md`](../task/report/backend/BE-LAB-103.md). Build lulus; harness SQLite **126/126** (`T-S20-12`, `13`, `16`, `17`, 19 kasus kesetaraan penyaring SQL ↔ rumus, N+1 7 = 7 perintah); karakterisasi daftar pantau/detail/kiosk **23/23 identik** di luar ruas `r50`; regresi `BE-LAB-102` 144/144; kontrol negatif 5/5. Pembaca potret bersama `LabRescheduleSnapshotReader` (berkas baru). Nol migration. **Backend `MVP-16` selesai pada kode** |
| **Gelombang** | `MVP-16c` |
| **Outcome** | Detail pesanan, Daftar Pasien Lab, dan kiosk membawa tanggal rencana; detail dan daftar membawa penanda kelayakan + alasan (dari rumus yang **sama** dengan `BE-LAB-102`) dan penanda *Terlewat*; daftar pantau dapat disaring menurut tanggal rencana dan memuat pesanan terlewat |
| **Requirement/decision** | `FR-21.7`, `FR-21.8`, `FR-21.10`, `FR-21.11`; `LAB-DEC-258`, `259`, `260`, `266`, `273`, `277`; 33.10 no. 6; `INV-67`, `INV-68` |
| **Kontrak** | `r50` 45.3, 45.5, 45.6 |
| **Reuse** | `LabRescheduleEligibility` (`BE-LAB-102`) — **tidak** ditulis ulang; penyaring `DateCategory` (`LabMonitoringService.cs:321-378`); proyeksi baris daftar pantau dan `GetKioskPendingByPatientAsync` (`LabOrderService.cs:278-292`) |
| **Cakupan** | (1) `Enums/LabDateCategory.cs`: `PlannedDate = 4`; kosong tetap `OrderDate`. (2) `LabMonitoringQuery.IncludeOverdue` (`bool`, bawaan `false`; hanya bersama `PlannedDate`). (3) `LabMonitoringItemResponse` + `PlannedDate`, `IsOverdue`, `OverdueDays`, `CanReschedule`, `RescheduleBlockReasonCode`, `RescheduleBlockReason`. (4) `LabOrderDetailResponse` + `RescheduleCount`, `IsOverdue`, `OverdueDays`, `CanReschedule`, alasan. (5) `LabKioskPendingOrderItemResponse` + `PlannedDate`, `IsEarly`, `IsOverdue` — **tanpa** alasan. (6) Potret kelayakan disusun dengan **proyeksi** per halaman, bukan memuat seluruh wadah satu per satu |
| **Dependency** | `BE-LAB-102` |
| **Acceptance criteria** | `AC-344`..`AC-346`, `AC-351`, `AC-353`, `AC-356` — `T-S20-12`, `T-S20-13`, `T-S20-16`, `T-S20-17` |
| **Verifikasi** | Harness: untuk setiap kasus `T-S20-04`..`08`, `canReschedule`/alasan detail **dan** baris = hasil `PUT` (`T-S20-12`); daftar `PlannedDate` + `includeOverdue` memuat terlewat dengan `overdueDays` benar; tanpa `dateCategory` = perilaku `OrderDate` byte-identik dengan sebelum task (uji karakterisasi); kiosk tanpa alasan; wadah boleh direncanakan/diambil sebelum tanggal rencana (`T-S20-17`). Jumlah kueri per halaman daftar tidak bertambah per baris (log `CommandExecuted`) |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) menghitung kelayakan dengan rumus kedua di proyeksi — melanggar `INV-67`; (b) mengubah bawaan API `DateCategory` — Hasil dan Riwayat ikut berubah (`LAB-DEC-277`); (c) N+1 kueri per baris; (d) *Terlewat* ikut menyaring MCU/CITO — `IsOverdue` hanya memakai syarat status dan wadah (33.4). Pemilik: implementer backend |
| **DoD** | AC di atas terbukti; nol migration; laporan `task/report/backend/BE-LAB-103.md` |

### 6av.4 Langkah rilis `MVP-16e` — bukan task bernomor

| Langkah | Isi | Pelaku | Syarat |
|---:|---|---|---|
| 1 | Terapkan `AddLabOrderPlannedDateAndReschedule` ke devYoga lewat skrip per migration (`--idempotent` rentang tunggal), **bersama** kode `BE-LAB-101` | Atas instruksi Yoga Aji Pratama | Preflight hitung baris + uji kering `ROLLBACK` |
| 2 | Startup: seeder memberi `LabOrder : Reschedule` kepada pemegang `LabOrder : Hold` | Otomatis | `BE-LAB-102` |
| 3 | Beri *Kepala Instalasi Laboratorium* `LabOrder : Reschedule` lewat Role Access — **baca set jabatan lebih dulu** (POST menimpa seluruh set); periksa kebijakan tersembunyi | Atas instruksi pemilik | — |
| 4 | Data uji: pesanan `Confirmed` berwadah `Planned` bertanggal lampau; pesanan komponen MCU di luar paket; pesanan CITO belum berwadah; wadah `Rejected` lalu ambil ulang | Atas izin tulis pemilik | — |
| 5 | UAT `04-prd-to-mvp.md` 33.4 dengan akun Analis (Gilang) dan Kepala Instalasi (dr. Bima) — sandi diminta, tidak disimpan | Pemilik + implementer | `FE-LAB-57`..`59` |

**Pelaksanaan di devYoga (2026-11-27, atas instruksi Yoga Aji Pratama).** Backend lokal (assembly 2026-11-26 12:41, memuat
`BE-LAB-101`..`103`) + `next dev` 3000 → devYoga.

| Langkah | Hasil |
|---:|---|
| 1 | ✅ Sudah diterapkan 2026-11-26 bersama 15 migration lain (riwayat 445); `migrations list` 2026-11-27: nol `(Pending)` |
| 2 | ✅ Seeder berjalan 2026-11-26 05:53 UTC: *Penunjang Medis / Analis Laboratorium* (satu-satunya pemegang `Hold`) memperoleh `Reschedule`; startup berikutnya tidak menyalin ulang |
| 3 | ✅ *Kepala Instalasi Laboratorium*: set dibaca lalu dikirim ulang utuh — 45 → 46, bertambah tepat `LabOrder : Reschedule`, nol hilang, nol kebijakan tersembunyi; dicocokkan dengan `SysAccessPolicy` |
| 4 | ✅ Pilihan **minimal**: wadah darah `Planned` pada `LAB-RSMMC-000013` (`Confirmed`, rencana 22-09, *Terlewat* 66 hari); pesanan baru `LAB-RSMMC-000031` (Leukosit, kunjungan `ENC-RSMMC-00174`, rencana 2026-12-02) untuk kiosk. Kasus MCU, CITO, dan kunjungan selesai tidak dibuat — bersandar pada harness `BE-LAB-103` |
| 5 | ✅ **Lengkap 2026-11-27.** Gilang (peramban): daftar bawaan `PlannedDate` hari ini + `includeOverdue`; `000013` *Terlewat 66 Hari*, aksi aktif; dialog (kemarin nonaktif di kalender, Simpan nonaktif sampai alasan terisi); **jadwal ulang sungguhan** `000013` 22-09 → 28-11 *pasien belum puasa* → `200`, muatan `version: 1`, hilang dari daftar hari ini, riwayat satu baris (pelaku Gilang). Gilang (API): `000009` → `409` *Sampel sudah diambil…*; kemarin → `422`; alasan kosong → `422`; tanggal sama → `422`; versi basi → `409` — DB identik sebelum/sesudah. Log `LabOrder.Reschedule` tanpa alasan dan identitas pasien. Kiosk (sesi superadmin ditandai kiosk, `kiosk-scan-sessions` ditiru): *Rencana 2 Desember 2026 (lebih awal)*, Konfirmasi aktif, nol tulis. dr. Bima (Kepala Instalasi, peramban detail): ringkasan *Dijadwalkan ulang 1 kali*, tombol aktif, riwayat dimuat **saat dibuka** (0 → 1 permintaan) ber-WIB; `000001` tombol nonaktif *Pesanan berstatus Sedang Dikerjakan …*; **jadwal ulang sungguhan** `000013` 28-11 → 30-11 → `200`, `version: 2`, *Dijadwalkan ulang 2 kali*, riwayat terbuka dimuat ulang (baris terbaru di atas, pelaku dr. Bima). dr. Nabila (DPJP, tanpa `Reschedule`): tombol tidak tampil, riwayat terbaca; `PUT` paksa → `403`, DB identik |

Temuan: alasan `StatusNotEligible` menampilkan nama enum Inggris (*Pesanan berstatus InProcess …*). **Diperbaiki 2026-11-27**
atas instruksi pemilik: `{status}` kini label `LAB-DEC-250` (*Sedang Dikerjakan*, *Selesai*, …) — susulan
[`BE-LAB-102.md`](../task/report/backend/BE-LAB-102.md); harness 150/150 dan `BE-LAB-103` 126/126; devYoga `000001` →
*Pesanan berstatus Sedang Dikerjakan …*. Penyegaran teks `VAL-160` dicatat untuk pass blueprint.

## 6aw. Gelombang `MVP-17` — `EPIC-LAB-22` Penyerahan hasil kepada pasien (`S17-1`), 2026-11-27

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 34** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 34**. Kontrak **`approved` 2026-11-27** — Yoga Aji Pratama: *"Setujui
semua (Recommended)"* atas keempat kontrak, kedua belas butir 34.10, dan F-1 (a)/F-2 (a). **Enam tabel baru, nol kolom pada
tabel lama, satu migration, lima aksi izin + seeder, empat belas aturan validasi, nol status pesanan baru.** Gelombang ini
**membuka penahan `BE-LAB-41`** (bagian 6h-B): nomor itu dipakai untuk cakupan aslinya — penyimpanan pengiriman hasil.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r51`** bagian 46; `LAB-PERM-v1` **revision 19** bagian 21; `LAB-VAL-v1` **`r23`** bagian 25 (`VAL-167`..`VAL-180`); `LAB-STATE-v1` **`r13`** bagian 15 — keempatnya **`approved` 2026-11-27**. `LAB-INT-v1` `r6` tidak berubah |
| Keputusan | `LAB-DEC-278`..`LAB-DEC-298`; decisions rev 147 |
| Gerbang | `LAB-RCG-001` rev 16 0J `READY_FOR_DOMAIN_DESIGN`; `LAB-DA-001` rev 13 A10 `DOMAIN_ARCHITECTURE_READY` |
| Backend SHA | **`693941d5`** (branch `yoga`) — capability map rev 11 dipindai pada `cce1dbf5`, pergeseran diperiksa terbatas (closure pass putaran 35) |
| Frontend SHA | **`48680f6de`** (branch `YogaV2`) |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-17`* |
| Nomor task | `BE-LAB-104`, `BE-LAB-105`, `BE-LAB-106`, `BE-LAB-41`, `BE-LAB-107` |
| Gelombang | `MVP-17a` (`BE-LAB-104`), `MVP-17b` (`BE-LAB-105`, `BE-LAB-106`), `MVP-17c` (`BE-LAB-41`, `BE-LAB-107`); frontend `MVP-17d`; langkah rilis `MVP-17e` (6aw.6) |

**Untuk setiap task backend di bawah:** pemeriksaan awal QBE dan kesesuaian rekayasa diselesaikan **pada waktu
eksekusi**, dari `AGENTS.md` backend dan dokumen engineering canonical
(`docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` — prefix `Lab`
`ACTIVE`). Roadmap ini tidak menggantikannya.

**Build lokal** memakai `-p:RunAnalyzers=False`, **sesudah server lokal BE dan FE dimatikan**. Aplikasi dijalankan dengan
`ASPNETCORE_ENVIRONMENT=Development`. **Uji yang menulis** memakai harness (salinan scratchpad; `Tests/` diabaikan
`.gitignore`). Harness SQLite **mencabut indeks unik tersaring** — uji bentrok (satu dokumen per order, versi ganda,
`clientRequestId`) wajib menegakkan kunci unik sendiri atau dibuktikan di PostgreSQL portabel. **Basis data pengembangan
dipakai bersama** — menerapkan migration atau menulis baris uji ke devYoga butuh instruksi pemilik modul pada saat task
dikerjakan.

**Urutan.** Berantai: `BE-LAB-104` → `BE-LAB-105` → `BE-LAB-106` → `BE-LAB-41` → `BE-LAB-107`. `BE-LAB-106`, `BE-LAB-41`,
dan `BE-LAB-107` menyentuh `LabPatientResultDocumentService.cs` dan `LabPatientResultController.cs` yang sama — **jangan
sejajar**.

**Peringatan rilis.** Migration hanya menambah tabel — aman diterapkan sebelum kode. **Aktivasi nyata bukan bagian
gelombang ini**: sampai nota `LAB-OPEN-057` dijawab, gerbang tertutup bagi seluruh disiplin, dan itu keadaan yang benar.

### 6aw.1 `BE-LAB-104` — Skema penyerahan hasil, setelan aktivasi dan daftar sensitif, izin, dan seeder

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat langkah rilis `MVP-17e` (6aw.6): migration diterapkan, seeder dan Role Access terbukti di devYoga, aktivasi diuji dengan akun Kepala Instalasi. Semula `SELESAI — BATAS VERIFIKASI` — 2026-11-27, [`BE-LAB-104.md`](../task/report/backend/BE-LAB-104.md). Build lulus; harness SQLite **54/54** (`T-S17-10`..`12`, atribut, registry, skema); SQL migration ditinjau (6 `CREATE TABLE`, 9 FK `RESTRICT`, 5 index unik tersaring, nol `ALTER`/`DROP`). Migration **belum** diterapkan ke devYoga (`MVP-17e` no. 1). Aksi `LabPatientResult : Send/Print/Approve` terdaftar saat endpointnya lahir (`BE-LAB-105`..`107`, `41`). **Temuan:** model Farmasi `PhmStockOpname`/`Line` tanpa migration — dibuang dari migration ini, migration berikutnya akan membawanya |
| **Gelombang** | `MVP-17a` — task pertama |
| **Outcome** | Enam tabel `AGG-LAB-04` + setelan berdiri; Kepala Instalasi (sesudah langkah rilis) dapat melihat, mengaktifkan/menonaktifkan penyerahan per disiplin beserta jejaknya, dan mengelola daftar pemeriksaan sensitif; Analis memperoleh `Send`/`Print` lewat seeder. **Nol** perilaku penyerahan — belum ada dokumen |
| **Requirement/decision** | `FR-22.10`, `FR-22.11`, `FR-22.12`; `LAB-DEC-294`..`296`; 34.10 no. 2, 3, 8, 12; `INV-80` |
| **Kontrak** | `r51` 46.3; `LAB-PERM-v1` rev 19 21.2–21.4; `LAB-VAL-v1` `r23` `VAL-178`, `VAL-179`; `LAB-STATE-v1` `r13` 15.2 (aktivasi) |
| **Reuse** | Pola atribut `[AccessAction]` + `[AccessPermission]` + `PermissionRegistryValidator`; seeder sekali jalan `LabOrderReschedulePermissionSeeder` (`CAP-P34-15`); `LabDiscipline` enum; pola konfigurasi index unik tersaring Lab |
| **Cakupan** | (1) Enam model + `LabPatientResultEnums.cs` (data dictionary 25.1–25.6; enum 34.6). (2) Enam konfigurasi di `Repositories/Configurations/HealthServices/LaboratoryManagement/` — FK `Restrict`, index unik **tersaring** `IsDelete = false`. (3) `ApplicationDbContext`: enam `DbSet`. (4) Migration `AddLabPatientResultDelivery` — enam `CreateTable`, **nol** pengisian data. (5) `LabPatientDeliverySettingService` + `LabPatientDeliverySettingController` — lima endpoint 46.3; keadaan kini = baris aktivasi terbaru per disiplin, tanpa baris = nonaktif. (6) `appsettings.json`: `LabPatientResult:VerificationBaseUrl` kosong; `verificationBaseUrlConfigured` di respons. (7) Lima aksi izin (21.2). (8) `LabPatientResultPermissionSeeder` + baris `RunStartupSeederAsync` sesudah `AccessMenuSeeder` |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-370`..`AC-372` (sisi setelan), `AC-364` (seeder) — `T-S17-10`, `T-S17-11`, `T-S17-12` |
| **Verifikasi** | Harness: aktivasi tanpa centang/tanpa alasan → `422`; URL kosong → `409` `VerificationUrlMissing`; keadaan sama → `409` `NoChange`; aktif lalu nonaktif → dua baris jejak; PA → `422`; daftar sensitif tambah/ganda (`409`)/cabut tanpa alasan (`422`)/tandai ulang = baris baru; `403` tanpa izin; seeder memberi pemegang `Hold` `Send`+`Print`, bukan `Approve`, dan tidak menyalin ulang sesudah dicabut; validator izin startup lulus. SQL migration di PostgreSQL portabel: index unik tersaring dan FK |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) index unik tanpa saringan `IsDelete` (`LAB-CONFLICT-005`); (b) menyimpan aktivasi sebagai kolom `LabDisciplineSetting` (34.10 no. 2 ditolak); (c) seeder memberi `Approve`; (d) `ChangedByUserId` `Guid.Empty` (13.7). Pemilik: implementer backend; penerapan migration ke devYoga: Yoga Aji Pratama |
| **DoD** | `T-S17-10`..`12` lulus; migration + Designer + snapshot di working tree, **tidak** diterapkan otomatis; laporan `task/report/backend/BE-LAB-104.md` |

### 6aw.2 `BE-LAB-105` — Isi dokumen hasil pasien, templat PDF, dan *Preview*

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-03: tampilan diterima pemilik modul apa adanya 2026-12-03 — ke-13 butir pilihan tampilan laporan bagian 6 tetap seperti sekarang (pilihan *Terima apa adanya*). Sebelumnya `SELESAI — BATAS VERIFIKASI`: *Preview* HTTP devYoga lulus 2026-12-02 (6aw.6); batas tinggal = tampilan vs `LAB-EVD-005` oleh pemilik modul. Semula 2026-11-30, [`BE-LAB-105.md`](../task/report/backend/BE-LAB-105.md). Build lulus (0 error, nol warning baru); harness SQLite **61/61** (`T-S17-03`, isi PK/Mikrobiologi, final ber-QR, `LockForEditing`, tanpa N+1, dua halaman, registry, filter izin sungguhan). Contoh PDF di [`BE-LAB-105-lampiran/`](../task/report/backend/BE-LAB-105-lampiran/). **Sisa:** kecocokan tampilan dengan `LAB-EVD-005` oleh pemilik modul; HTTP devYoga. **Temuan:** opsi 256-bit publik QuestPDF tidak mematikan izin *ubah* — `LockForEditing` memanggil job qpdf QuestPDF dengan `modify: none` (laporan bagian 7) |
| **Gelombang** | `MVP-17b` |
| **Outcome** | Petugas pemegang hak baca hasil dapat membuka *Preview* PDF satu order PK/Mikrobiologi — isi sama dengan lembar hasil untuk pasien (`LAB-EVD-005`), bertanda air *BELUM FINAL — bukan untuk pasien*, tanpa QR. Pembangkit PDF final dan pengunci pengeditan siap dipakai `BE-LAB-106` |
| **Requirement/decision** | `FR-22.3`; `LAB-DEC-284`, `287`, `288`; `LAB-DC-082` |
| **Kontrak** | `r51` 46.2 (`GET …/preview`); `LAB-VAL-v1` `r23` `VAL-180` |
| **Reuse** | `QuestPDF` (`CAP-P34-01`); pembaca hasil dirilis `LabMedicalRecordDocumentSource` + proyeksi formulir hasil `LabExaminationService` (`CAP-P34-03`); `EncryptPdf` Payroll disalin sebagai `LockForEditing` (`CAP-P34-02`); `QRCoder` (`CAP-P34-10`); bukti cetak `evidence/2026-09-21-cetakan-tiga-disiplin.md` |
| **Cakupan** | (1) `LabPatientResultContentReader` — satu kueri per order, hanya hasil **dirilis**, PK dan Mikrobiologi. (2) `LabPatientResultPdfRenderer`: `RenderFinal(content, version)` (nomor dokumen, QR dari `VerificationBaseUrl/{token}`), `RenderPreview(content)`, `LockForEditing(pdf, userPassword?)`. (3) `LabPatientResultDocumentService.GetPreviewAsync` + `LabPatientResultController` endpoint `preview` (`LabExamination : Read`). (4) DI di `Program.cs` |
| **Dependency** | `BE-LAB-104` (model, DI dasar controller) |
| **Acceptance criteria** | `AC-358` — `T-S17-03` |
| **Verifikasi** | Harness: order sebagian dirilis → PDF berisi hanya hasil dirilis + tanda air; nol rilis → `409` `NothingReleased`; PA → `409`; tanpa izin `403`. Uji berkas: `LockForEditing` tanpa sandi terbuka dan menolak penyuntingan; dengan sandi menolak dibuka tanpa sandi. Pemeriksaan visual PDF terhadap `LAB-EVD-005` dicatat di laporan |
| **Risiko/pemilik** | **Tinggi — kerja terbesar gelombang** (`CAP-P34-04`, templat dari nol). Jebakan: (a) memuat hasil belum dirilis; (b) N+1 per pemeriksaan; (c) berkas temporer enkripsi tidak dihapus `finally`; (d) memasukkan QR pada *Preview*. Pemilik: implementer backend; kecocokan tampilan dengan lembar lapangan: Yoga Aji Pratama |
| **DoD** | `T-S17-03` lulus; contoh PDF *Preview* PK dan Mikrobiologi dilampirkan pada laporan `task/report/backend/BE-LAB-105.md` |

### 6aw.3 `BE-LAB-106` — Terbit versi dokumen, arsip privat, gerbang, ringkasan, cetak dan unduh

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat UAT `MVP-17e` (6aw.6): terbit V1, arsip privat, cetak/unduh, gerbang `409` dengan akun asli. Semula `SELESAI — BATAS VERIFIKASI` — 2026-12-01, [`BE-LAB-106.md`](../task/report/backend/BE-LAB-106.md). Build lulus (0 error); harness SQLite **68/68** (`T-S17-01` 23, `T-S17-02` 12, `T-S17-04` 13, `T-S17-05` 13, atribut/registry/seeder 7) termasuk bentrok bersamaan dengan kunci unik ditegakkan manual, commit gagal → berkas dihapus, folder privat di dalam folder publik ditolak, filter izin sungguhan (`403` tanpa `Print`). **Kontrol negatif 2/2:** mutan yang melewatkan syarat aktivasi (4 gagal) dan mutan berkas yang melewati gerbang 4–5 (5 gagal) tertangkap; berkas dipulihkan, hash sama, 68/68 lagi. Aksi `LabPatientResult : Print` lahir. **Sisa:** HTTP devYoga sesudah migration `BE-LAB-104` (`MVP-17e` no. 1) dan `PrivateRootPath` server (no. 4); index unik PostgreSQL belum diuji dengan dua permintaan nyata |
| **Gelombang** | `MVP-17b` |
| **Outcome** | Order PK/Mikrobiologi yang *Selesai* memperoleh dokumen versi 1 terarsip (sesudah `complete` atau saat pertama dibuka); ringkasan per order menampilkan versi dan gerbang beralasan; pemegang `Print` mencetak/mengunduh PDF tanpa sandi yang tidak dapat diedit — **hanya** bila gerbang terbuka. Hari ini gerbang tertutup *belum diaktifkan* |
| **Requirement/decision** | `FR-22.1`, `FR-22.2`, `FR-22.4`, `FR-22.5`; `LAB-DEC-139`, `140`, `185`, `284`, `289`, `291`, `293`..`297`; 34.10 no. 1, 5, 6, 7, 10; `INV-70`..`INV-73`, `INV-79`, `INV-81` |
| **Kontrak** | `r51` 46.2 (ringkasan, `file`); `LAB-VAL-v1` `r23` `VAL-167`, `VAL-170`; `LAB-STATE-v1` `r13` 15.2 (versi); `LAB-PERM-v1` rev 19 21.3 (log cetak/unduh) |
| **Reuse** | `RadOrderImageService.TryResolvePrivateRoot` (`CAP-P34-11`) disalin ke `LabPatientResultFileStore`; `LabOrderService.CompleteAsync` (`CAP-P34-05`); `LabReportOutputLogger` (pola log cetak); `LabDisciplineSetting` (kepala dokumen); `LabReportNumber` |
| **Cakupan** | (1) `LabPatientResultFileStore` (jalur relatif `lab-patient-results/{yyyy}/{MM}/{guid}.pdf`, SHA-256, ukuran; berkas dihapus bila commit gagal). (2) `LabPatientDeliveryGate` + `LabPatientDeliveryVerdict` — lima kode, urutan 34.4, disiplin kosong fail-closed. (3) `TryIssueFirstVersionAsync`/`EnsureIssuedAsync` — idempoten, token 32 byte acak, nomor `{nomor cetak}-V{n}` cadangan `{OrderNumber}-V{n}`. (4) `CompleteAsync` memanggil terbit **sesudah** commit; kegagalan dicatat, respons `complete` tidak berubah. (5) `GetSummaryAsync` + endpoint ringkasan (nomor tersamar, token tidak dikirim). (6) `GetVersionFileAsync` + endpoint `file?purpose=` (`Print`), `Cache-Control: no-store`, log tanpa data pasien |
| **Dependency** | `BE-LAB-105` (renderer, content reader) |
| **Acceptance criteria** | `AC-357`, `AC-365`, `AC-366`, `AC-368`, `AC-370` (sisi gerbang) — `T-S17-01`, `T-S17-02`, `T-S17-04`, `T-S17-05` |
| **Verifikasi** | Harness: `complete` → satu versi; dua pembacaan → tetap satu (kunci unik ditegakkan); PDF dipaksa gagal → `complete` `200`, ringkasan `DocumentNotReady`, pembacaan berikut menerbitkan; order lama *Selesai* → versi 1 saat dibuka; kelima kode gerbang dari ringkasan **sama** dengan `409` berkas; daftar sensitif yang ditambah sesudah terbit menahan; `purpose` kosong `422`; tanpa `Print` `403`; token tidak muncul di respons maupun log. Kontrol negatif: mutan yang melewatkan syarat aktivasi tertangkap |
| **Risiko/pemilik** | **Tinggi.** Jebakan: (a) menerbitkan di dalam transaksi `complete` (34.10 no. 1 ditolak); (b) gerbang dihitung dua tempat; (c) membekukan *memuat sensitif* pada versi; (d) jalur berkas absolut atau di dalam folder publik; (e) mencatat token. Pemilik: implementer backend |
| **DoD** | `T-S17-01`, `02`, `04`, `05` lulus; laporan `task/report/backend/BE-LAB-106.md` |

### 6aw.4 `BE-LAB-41` — Penyimpanan pengiriman hasil ke pasien: persiapan dan salinan WhatsApp, catat kirim, angka di daftar pantau

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat UAT `MVP-17e` (6aw.6): persiapan WhatsApp, salinan bersandi, catat *Terkirim*/*Gagal*, angka daftar pantau dengan akun Gilang. Semula `SELESAI — BATAS VERIFIKASI` — 2026-12-01, [`BE-LAB-41.md`](../task/report/backend/BE-LAB-41.md). Penahan lama (`LAB-COORD-011`, `DEC-LAB-011`) dibuka putaran 34–36 (6h-B); tidak ada keputusan baru selama implementasi. Build lulus; harness SQLite **78/78** (normalisasi 2, `T-S17-06` 15, `T-S17-07` 12, `T-S17-08` 31, `T-S17-13` 6, atribut/registry/seeder/izin 12) termasuk klik ganda bersamaan dengan kunci unik ditegakkan manual dan daftar pantau tanpa N+1 (8 kueri untuk 3 maupun 9 baris). **Kontrol negatif 3/3:** id ganda dinilai sesudah gerbang, salinan WhatsApp tanpa sandi, normalisasi menerima `62…` — tertangkap; berkas dipulihkan, hash sama, 78/78 lagi. Aksi `LabPatientResult : Send` lahir. Ruas daftar pantau memakai pola potret `BE-LAB-103` (satu kueri per halaman) agar rumus gerbang tidak tersalin ke SQL — laporan bagian 3.3. **Sisa:** HTTP devYoga (`MVP-17e` no. 1, 5) |
| **Gelombang** | `MVP-17c` |
| **Outcome** | Pemegang `Send` memperoleh nomor WhatsApp pasien ternormalkan + teks pesan + salinan PDF bersandi tanggal lahir, lalu mencatat *Terkirim* atau *Gagal* beralasan; klik ganda tidak menggandakan catatan; kolom *Terkirim ke Pasien* dan *Perlu kirim ulang* di daftar pantau berisi angka sebenarnya |
| **Requirement/decision** | `FR-22.6`, `FR-22.7`, `FR-22.8`, `FR-22.13`; `LAB-DEC-066`, `279`, `281`..`283`, `285`, `290`, `292`, `298`; 34.10 no. 4, 9, 10; `INV-75`..`INV-78` |
| **Kontrak** | `r51` 46.2 (`whatsapp-preparation`, `whatsapp-file`, `deliveries`), 46.4; `LAB-VAL-v1` `r23` `VAL-167`..`VAL-172`; `LAB-PERM-v1` rev 19 |
| **Reuse** | `normalizeWhatsAppPhone` FE sebagai acuan aturan (`CAP-P34-12`); `LockForEditing` dengan sandi `BirthDate.ToString("ddMMyyyy")` fail-closed (`CAP-P34-02`); rancangan bagian 13 (log + angka turunan + snapshot); proyeksi daftar pantau (`BE-LAB-33` — satu proyeksi) |
| **Cakupan** | (1) `LabWhatsAppNumberNormalizer`. (2) `GetWhatsAppPreparationAsync` + endpoint (teks 34.10 no. 9, tanpa nama pasien). (3) `GetWhatsAppFileAsync` + endpoint — dibangkitkan dari arsip, tidak disimpan. (4) `RecordDeliveryAsync` + endpoint `POST deliveries` — urutan penilaian `VAL` 25.1, `clientRequestId` idempoten. (5) `LabMonitoringDtos`/`LabMonitoringService`: lima ruas 46.4 di dalam proyeksi yang sama. (6) Ringkasan `BE-LAB-106` memakai catatan nyata |
| **Dependency** | `BE-LAB-106` |
| **Acceptance criteria** | `AC-359`..`AC-363` (`AC-363` sebatas penanda; versi 2 menunggu `S6`), `AC-367`, `AC-369`, `AC-376` — `T-S17-06`, `T-S17-07`, `T-S17-08`, `T-S17-13` |
| **Verifikasi** | Harness: tabel normalisasi `LAB-DEC-292`; nomor kosong/tidak valid/tanggal lahir kosong → `409` berkode; salinan bersandi terbuka dengan `HHBBTTTT`, nol berkas baru di penyimpanan; `T-S17-08` lengkap (id ganda → satu baris, isi beda → `409`, ke-4 diterima); angka = jumlah `Sent`; *Perlu kirim ulang* diuji dengan versi 2 buatan harness; daftar pantau tanpa tambahan perjalanan basis data per baris. Log tanpa nomor, tanggal lahir, keterangan |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) angka disimpan sebagai kolom; (b) nomor dinormalkan di FE; (c) sandi dicatat atau dikirim ke layar; (d) `RecordedByUserId` `Guid.Empty`; (e) id ganda dinilai sesudah gerbang (urutan 25.1). Pemilik: implementer backend |
| **DoD** | `T-S17-06`, `07`, `08`, `13` lulus; laporan `task/report/backend/BE-LAB-41.md` |

### 6aw.5 `BE-LAB-107` — Persetujuan kedua penyerahan hasil sensitif

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-03 lewat uji devYoga 2026-12-03 (6aw.6, *Susulan*): Kalium `000028` ditandai sensitif sementara dan PK aktif → `SensitiveApprovalPending`, cetak/persiapan WhatsApp `409`; dr. Bima tanpa `Approve` `403`; Gilang (izin `Approve` sementara, bukan perilis) tolak tanpa alasan `422`, keputusan asing `422`, versi 9 `404`, tolak beralasan `201` → `SensitiveApprovalRejected`, setujui `201` → gerbang terbuka, setujui/tolak lagi `409` `AlreadyApproved`, cetak `200`, persiapan WhatsApp `200`; keadaan dipulihkan. Sebelumnya `SELESAI — BATAS VERIFIKASI` sesudah UAT `MVP-17e` 2026-12-02: jalur sensitif tidak dijalankan di devYoga (daftar sensitif kosong; dr. Bima perilis `000028`; penyetuju bukan-perilis belum ditunjuk — `LAB-OPEN-048`). Semula 2026-12-01, [`BE-LAB-107.md`](../task/report/backend/BE-LAB-107.md). Build lulus; harness SQLite **40/40** (`T-S17-09` + log/pelaku/ringkasan 25, `AC-373`..`375` 7, daftar pantau 1, atribut/registry/seeder/izin 7). **Kontrol negatif 2/2:** mutan yang hanya menolak perilis pemeriksaan **sensitif** (jebakan di atas) dan mutan tanpa `VAL-177` tertangkap; berkas dipulihkan, hash sama, 40/40 lagi. Aksi `LabPatientResult : Approve` lahir; seeder tidak memberikannya. Urutan penilaian persetujuan (tidak tertulis di kontrak) dicatat di laporan bagian 2 untuk pass blueprint. **Sisa:** HTTP devYoga (`MVP-17e` no. 1); `AC-375` sebatas versi buatan harness sampai `S6` |
| **Gelombang** | `MVP-17c` |
| **Outcome** | Pemegang `Approve` yang bukan perilis order menyetujui atau menolak (beralasan) penyerahan versi yang memuat pemeriksaan sensitif; gerbang terbuka sesudah *Disetujui*; versi yang sudah disetujui tidak dapat diputuskan ulang |
| **Requirement/decision** | `FR-22.9`; `LAB-DEC-182`, `293`, `294`, `297`; 34.10 no. 11; `INV-74` |
| **Kontrak** | `r51` 46.2 (`approvals`); `LAB-VAL-v1` `r23` `VAL-170`, `VAL-173`..`VAL-177`; `LAB-STATE-v1` `r13` 15.2 (persetujuan) |
| **Reuse** | `LabExamination.ReleasedByUserId` (penyetuju ≠ perilis); gerbang `BE-LAB-106` |
| **Cakupan** | `DecideApprovalAsync` + endpoint `POST …/versions/{n}/approvals` (`Approve`); ringkasan memuat riwayat persetujuan; gerbang membaca keputusan terbaru per versi |
| **Dependency** | `BE-LAB-41` (berkas service/controller yang sama) |
| **Acceptance criteria** | `AC-373`..`AC-375` (`AC-375` sebatas versi buatan harness) — `T-S17-09` |
| **Verifikasi** | Harness `T-S17-09` lengkap; mutan yang membolehkan perilis menyetujui tertangkap |
| **Risiko/pemilik** | **Rendah.** Jebakan: memeriksa hanya perilis satu pemeriksaan, bukan seluruh pemeriksaan order. Pemilik: implementer backend |
| **DoD** | `T-S17-09` lulus; laporan `task/report/backend/BE-LAB-107.md` |

### 6aw.6 Langkah rilis `MVP-17e` — bukan task bernomor

| Langkah | Isi | Pelaku | Syarat |
|---:|---|---|---|
| 1 | Terapkan `AddLabPatientResultDelivery` ke devYoga lewat skrip per migration | Atas instruksi Yoga Aji Pratama | Preflight; `migrations list` |
| 2 | Startup: seeder memberi `LabPatientResult : Send/Print` kepada pemegang `LabOrder : Hold` | Otomatis | `BE-LAB-104` |
| 3 | Beri *Kepala Instalasi Laboratorium* `LabPatientDeliverySetting : Read/Update` lewat Role Access — **baca set jabatan lebih dulu**, POST menimpa seluruh set; periksa kebijakan tersembunyi | Atas instruksi pemilik | `BE-LAB-104` |
| 4 | Pastikan `FileStorage:PrivateRootPath` server menunjuk folder di luar folder publik | Pemilik platform / implementer | `BE-LAB-106` |
| 5 | Data uji: order PK *Selesai* (pasien `+62…` dan `08…`), pasien tanpa nomor, order Mikrobiologi `Sementara`, order PA; untuk UAT gerbang terbuka: `VerificationBaseUrl` uji dan aktivasi PK **di devYoga saja** | Atas izin tulis pemilik | `BE-LAB-41` |
| 6 | UAT `04-prd-to-mvp.md` 34.4 dengan akun Analis (Gilang) dan Kepala Instalasi (dr. Bima) — sandi diminta, tidak disimpan | Pemilik + implementer | `FE-LAB-60`..`62` |
| 7 | **Bukan bagian `MVP-17e`:** aktivasi nyata — nota `LAB-OPEN-057` (konfirmasi `LAB-SIGN-002`, daftar sensitif `LAB-OPEN-048`, penunjukan penyetuju), `VerificationBaseUrl` produksi, lalu aktivasi oleh Kepala Instalasi | dr. Bima; pemilik platform | `POST-MVP` |

**Pelaksanaan di devYoga (2026-12-01 dan 2026-12-02, atas instruksi Yoga Aji Pratama).** Backend lokal (assembly 2026-12-02
09:25, memuat `BE-LAB-104`..`107` dan `41`; `Seeders__ContinueOnFailure` karena migration Pengadaan tertunda) + `next dev`
3710 → devYoga. Sandi akun UAT dipakai lewat variabel lingkungan sekali jalan dan tidak disimpan.

| Langkah | Hasil |
|---:|---|
| 1 | ✅ 2026-12-01, hanya migration Lab (pilihan pemilik; Keuangan ×1 dan Pengadaan ×3 milik modul lain tetap tertunda). Preflight lulus: hanya `CREATE`, nol `DROP`/`ALTER`/`UPDATE`, tabel rujukan `LabOrder` dan `MstProcedure` ada. Uji kering naik → turun → `ROLLBACK` bersih; `COMMIT`: riwayat 445 → 446, 6 tabel, 9 FK |
| 2 | ✅ Seeder memberi *Analis Laboratorium* (satu-satunya pemegang `LabOrder : Hold`) `LabPatientResult : Print` dan `: Send`; `Approve` tidak diberikan — dicocokkan dengan `SysAccessPolicy` |
| 3 | ✅ *Kepala Instalasi Laboratorium*: set dibaca dan dicadangkan lalu dikirim ulang utuh — 46 → 48, bertambah tepat `LabPatientDeliverySetting : Read`/`Update`, nol hilang, nol kebijakan tersembunyi |
| 4 | ✅ Lokal: `FileStorage:PrivateRootPath` = `Storage/private`, terpisah dari `UploadRootPath` `Storage/uploads` yang disajikan di `/uploads`; arsip `lab-patient-results/2026/12/….pdf` → `404` lewat lima jalur publik (termasuk `..` dan `%2e%2e`). Nilai di server bersama belum diperiksa — tanggung jawab pemilik platform saat deploy |
| 5 | ✅ Pilihan **minimal**: `LAB-RSMMC-000028` (PK *Selesai*, pasien bernomor `08…`, tanggal lahir ada); `VerificationBaseUrl` uji lewat variabel lingkungan proses lokal (tidak ditulis ke berkas); aktivasi PK oleh dr. Bima saat UAT. Pasien `+62…`, pasien tanpa nomor, Mikrobiologi `Sementara`, dan PA tidak dibuat — bersandar pada harness `BE-LAB-41`/`106` |
| 6 | ✅ **Lengkap 2026-12-02** (peramban Playwright; tulis hanya yang direncanakan, selebihnya diblokir skrip). **dr. Bima:** bagian *Penyerahan hasil ke pasien* tampil, Simpan nonaktif sebelum centang, *Aktifkan* beralasan → PK *Aktif* (jejak 0 → 1). **Gilang:** bagian tidak tampil; `PUT` aktivasi paksa → `403`; halaman hasil `000028` menerbitkan **V1 `26000009-V1`**, gerbang *Dapat Diserahkan*, *Preview*/*Print*/*Unduh* aktif, unduhan bernama `26000009-V1.pdf`; Hasil dan Riwayat *Terkirim ke Pasien* `0` → salinan diunduh, `wa.me/6281****011` dengan teks tanpa nama pasien, **Terkirim** → `1`; kirim kedua dengan klik ganda *Simpan Catatan* → satu `POST`, `2`; **Gagal** + *Lainnya* tanpa keterangan → Simpan nonaktif, lalu *Nomor tidak terdaftar di WhatsApp* → catatan tercatat, angka tetap `2`. Berkas: arsip, cetak, dan unduhan terbuka tanpa sandi; salinan WhatsApp ditolak tanpa sandi dan terbuka dengan tanggal lahir `HHBBTTTT`; semuanya `/P -1340` (bit ubah mati). **dr. Bima (akhir):** ringkasan *Terkirim* `2`, riwayat aktivasi bertanda *daftar sensitif ditegaskan*, *Nonaktifkan* beralasan → PK *Nonaktif* (jejak 2, sesuai keputusan pemilik). **Gilang sesudah nonaktif** (API, hanya `GET`): gerbang `DeliveryNotActivated` *Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Klinik.*; *Preview* `200`; `file` (`print`, `download`), `whatsapp-preparation`, `whatsapp-file` → `409`. Log backend dan dev selama UAT: nol nomor WhatsApp, tanggal lahir, dan token verifikasi |

Tidak dijalankan di UAT dan tetap bersandar pada harness: jalur sensitif `BE-LAB-107` (daftar sensitif devYoga kosong; dr. Bima
adalah perilis `000028`; penyetuju bukan-perilis belum ditunjuk — `LAB-OPEN-048`), nomor `0215…` dan pasien tanpa nomor,
Mikrobiologi belum aktif, dr. Nabila tanpa `Send` (`403`), *Lainnya* dipaksa `422`.

**Susulan 2026-12-03 — jalur sensitif `BE-LAB-107` di devYoga (atas instruksi Yoga Aji Pratama).** Backend lokal (assembly
2026-12-02 13:38, branch `yoga` `6f5ff207`; `VerificationBaseUrl` uji lewat env) → devYoga, API dengan akun asli; sandi lewat
variabel lingkungan sekali jalan, tidak disimpan. Penyetuju uji dipilih pemilik modul: jabatan *Analis Laboratorium* (Gilang) —
**bukan** penunjukan nyata `LAB-OPEN-057`.

| Langkah | Hasil |
|---:|---|
| Siapkan | Role Access *Analis Laboratorium* dibaca dan dicadangkan (35 kebijakan, nol tersembunyi — dicek baca-saja di `SysAccessPolicy`), dikirim ulang utuh + `LabPatientResult : Approve` → 36; dr. Bima menandai *Kalium* (satu-satunya pemeriksaan `000028`, perilis dr. Bima) sensitif `201` dan mengaktifkan PK beralasan `200` |
| Tertahan | Ringkasan `requiresSensitiveApproval: true`, gerbang `SensitiveApprovalPending` *Menunggu persetujuan penyerahan hasil sensitif.*; `file?purpose=print` dan `whatsapp-preparation` → `409` kode sama |
| Penolakan | dr. Bima (tanpa `Approve`) → `403`; Gilang: `Rejected` alasan kosong → `422` *Tuliskan alasan penolakan.*; keputusan `Maybe` → `422`; versi 9 → `404`; `Rejected` beralasan → `201` → gerbang `SensitiveApprovalRejected` *Penyerahan hasil sensitif ditolak: …* dan cetak tetap `409` |
| Persetujuan | Gilang `Approved` → `201`; gerbang `canDeliver: true`; ringkasan memuat kedua keputusan (terbaru di atas, pelaku Gilang Mahendra); `Approved`/`Rejected` lagi → `409` `AlreadyApproved`; cetak `200`, persiapan WhatsApp `200` (catatan kirim **tidak** ditulis — angka *Terkirim* tetap 2) |
| Pulihkan | Penanda *Kalium* dicabut beralasan `200`, PK dinonaktifkan beralasan `200`, Role Access Analis dikirim ulang dari cadangan → 35, identik per `actionAccessId`; ringkasan kembali `DeliveryNotActivated` |
| Log | Dua baris audit `LabPatientResult.Approve`; nol alasan dan nol nomor WhatsApp di log backend |

Yang **tetap** di harness: `409` `ApproverIsReleaser` (butuh perilis yang memegang `Approve`), `ApprovalNotRequired` untuk
sensitif batal, `VersionSuperseded`. Jejak di devYoga: dua keputusan persetujuan pada V1 `26000009-V1` (sisip saja, tidak
dihapus), satu baris jejak tanda/cabut sensitif, dua baris jejak aktivasi PK.

Catatan:

- Nomor dokumen `26000009-V1` mengikuti `{nomor cetak}-V{n}` (34.10 no. 7) dengan nomor cetak PK berbentuk `YY` + urut
  (BR-71); `PK-26-000123-V1` pada `04-prd-to-mvp.md` 34.4 hanya contoh.
- Kepala Instalasi tidak memegang `LabPatientResult : Print`, sehingga *Print*/*Unduh* tidak tampil baginya — sesuai PERM
  rev 19 (seeder hanya memberi pemegang `Hold`).
- Temuan lingkungan, bukan cacat kode Lab: (a) `appsettings.Development.json` menimpa `Cors:AllowedOrigins` per indeks
  sehingga `localhost:3710` dari `appsettings.json` hilang — UAT memakai `Cors__AllowedOrigins__7` pada proses lokal;
  (b) form login (komponen auth bersama) tanpa `method`, sehingga klik sebelum hidrasi mengirim email dan sandi sebagai
  query string `GET /login?…` yang tercatat di log dev — dilaporkan ke pemilik modul; skrip UAT kini menunggu hidrasi dan
  memblokir `/login?…`.

### 6aw.7 Yang sengaja tidak menjadi task backend

| Hal | Alasan |
|---|---|
| Halaman verifikasi QR publik, tautan aman | `S17-2`, `LAB-COORD-015` |
| Gerbang WhatsApp otomatis, status `Pending`/`Delivered` | `LAB-COORD-011`; `LAB-DEC-283`, `298` |
| Pemicu versi 2 | Koreksi `S6` (`LAB-COORD-018`) |
| Penyerahan Patologi Anatomi | `LAB-DEC-288` |
| Layanan penyimpanan bersama platform | `LAB-COORD-019` — dipakai pola per area (34.10 no. 6) |
| Antrean persetujuan tersendiri | F-2 (b) tidak dipilih |

## 6ax. Gelombang `MVP-18` — `EPIC-LAB-23` Jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`), 2026-12-08

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 35** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 35**. Desain dan kontrak `LAB-INT-v1` `r7` / `LAB-PERM-v1` revision 20
**`approved` 2026-12-08** oleh Yoga Aji Pratama.

**Nol task backend.** Tidak ada tabel, kolom, migration, endpoint, DTO, izin, maupun seeder baru — di Laboratorium maupun
Manajemen Pasien. Jalur simpan berizin `POST /api/v1/health-services/patient-management/master-data/patients/admin` sudah
ada dan meneruskan ke penangan `CreatePatient` yang sama (35.4); pencarian `patient-search` Laboratorium dipakai apa adanya.

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-299`..`LAB-DEC-309`; decisions rev 149. Rev 150 dan 151 pembukuan tanpa keputusan baru: rev 150 mencatat pengajuan `LAB-REQ-026`; rev 151 mencatat status pelaksanaan `MVP-18` sebagai **Fact** (sub-bagian sesudah Closure Pass Putaran 38), termasuk **nol task backend** |
| Backend SHA | **`1a112875`** |
| Task | **Tidak ada.** Pekerjaan ada di `frontend-roadmap.md` *Gelombang `MVP-18`* (`FE-EXT-01`, `FE-EXT-02`, `FE-LAB-63`, `FE-LAB-64`) dan langkah rilis `MVP-18c`. Status 2026-12-08 (`frontend-roadmap.md` rev 101 bagian 0): `FE-EXT-01`/`02` **`BLOCKED`** — menunggu `LAB-REQ-026`, belum dikerjakan; `FE-LAB-63`/`64` *Selesai pada kode*; `MVP-18c` belum dimulai |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-18`* |

### 6ax.1 Yang sengaja tidak menjadi task backend

| Hal | Alasan |
|---|---|
| Endpoint Laboratorium untuk membuat atau membaca pasien per ID | `INV-23`, `AC-45`, `LAB-DEC-308` (`02-backend-architecture.md` 35.9) |
| `[AccessPermission("Patient","Create")]` pada jalur kiosk `POST /patients` | Mematahkan kiosk pasien baru; jalur `/admin` sudah ada |
| Feature flag rilis jalan pintas | `F21-4` — urutan penggabungan |
| Uji backend baru | Bukti backend lewat `T-S21-08` (akun nyata) dan `T-S21-09` (statis) |

## 6ay. Gelombang `MVP-19` — `EPIC-LAB-24` Validasi dan rilis Patologi Anatomi (`S4e`), 2026-12-10

Dasar: decisions rev 154 (`LAB-DEC-318`..`325`, BR-160); `02-backend-architecture.md` bagian 36 (`approved`); kontrak
`LAB-API-v1` `r52` 47, `LAB-VAL-v1` `r24` 26, `LAB-STATE-v1` `r14` 16, `LAB-PERM-v1` rev 21 bagian 23, `LAB-INT-v1` `r8`
bagian 12 — seluruhnya `approved` 2026-12-10. Migration diizinkan dibuat dan diterapkan ke devYoga (persetujuan yang sama).

```mermaid
flowchart LR
  B108[BE-LAB-108 skema + kode PA] --> B109[BE-LAB-109 validasi/rilis/kembalikan]
  B109 --> B110[BE-LAB-110 antrean, Beranda, penyelesaian]
  B109 --> B111[BE-LAB-111 rekam medis PA]
  B109 --> B112[BE-LAB-112 penyerahan hasil PA]
  B110 --> F[FE-LAB-65..67]
  B112 --> F
```

### 6ay.1 `BE-LAB-108` — Skema pengesahan laporan PA, kode kewenangan PA, dan PA sebagai disiplin yang dapat dirilis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-10 — [`BE-LAB-108.md`](../task/report/backend/BE-LAB-108.md). Build lulus; harness `AC392`; kontrol negatif: penjaga PA eksplisit dicabut → `AC392` gagal; migration diterapkan ke devYoga sesudah uji kering `ROLLBACK` (riwayat 465 → 466); HTTP: validasi/rilis per pemeriksaan PA `422`, kredensial `LAB-VAL-PA`/`LAB-REL-PA` tercap pada laporan (6ay.6) |
| **Gelombang** | `MVP-19a` |
| **Outcome** | `LabPathologyReport` memuat fakta validasi dan rilis beserta token `Version`; `LabClinicalPrivilegeCodes.For()` memetakan PA; `LabReleasableDisciplines` memuat PA; endpoint per pemeriksaan tetap menolak PA dengan bunyi `VAL-126` `r24` |
| **Requirement/decision** | `FR-24.7`; `LAB-DEC-318`, `322`; 36.6, 36.10 butir 6 |
| **Kontrak** | `r52` 47.5; `LAB-VAL-v1` `r24` 26.2 (`VAL-126`, `VAL-145`) |
| **Cakupan** | Model + konfigurasi (36.6); migration `AddLabPathologyReportSignOff`; dua konstanta kode; `LabReleasableDisciplines`; penjaga PA eksplisit di `LabResultValidationService`; pesan `VAL-145` |
| **Dependency** | — |
| **Acceptance criteria** | `AC-392` |
| **Verifikasi** | Build; harness: validasi per pemeriksaan PA → `422` bunyi baru; migration diterapkan ke devYoga (uji kering `ROLLBACK` lebih dulu) |
| **Risiko** | **Sedang.** Menambah PA ke `LabReleasableDisciplines` **membuka** endpoint per pemeriksaan bila penjaga eksplisit terlupa — wajib kontrol negatif |
| **DoD** | Laporan `task/report/backend/BE-LAB-108.md` |

### 6ay.2 `BE-LAB-109` — Validasi, rilis, dan *Kembalikan* laporan PA; penjaga simpan dan buka kembali; stempel rilis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-10 — [`BE-LAB-109.md`](../task/report/backend/BE-LAB-109.md). Harness `AC393`..`397`, `VAL188`; kontrol negatif empat mata dan stempel tertangkap. UAT HTTP dua akun Sp.PA asli lulus (6ay.6): penulis memvalidasi `200`, penulis merilis `422`, analis `403`, *Kembalikan* → Draft, perilis kedua `200` |
| **Gelombang** | `MVP-19a` |
| **Outcome** | Tiga endpoint `r52` 47.2 berperilaku BR-160 butir 2–6; respons laporan membawa ruas 47.3 |
| **Requirement/decision** | `FR-24.1`..`24.4`; `LAB-DEC-174`, `319`, `320`, `324`; 36.5, 36.10 butir 1, 3, 4, 5, 8 |
| **Kontrak** | `r52` 47.2–47.3; `VAL-181`..`VAL-188`; `LAB-STATE-v1` `r14` 16; `LAB-PERM-v1` rev 21 |
| **Cakupan** | `LabPathologyReportSignOffService`; tiga action controller; penjaga `VAL-181`/`182` di `LabPathologyReportService`; stempel pemeriksaan terhitung + riwayat; pendaftaran `PathologyAnatomyResult` (`INT-08` `r8`); `VAL-188` pada jalur yang menambah pemeriksaan |
| **Dependency** | `BE-LAB-108` |
| **Acceptance criteria** | `AC-393`..`AC-397` |
| **Verifikasi** | Harness seluruh urutan 36.5; kontrol negatif: mutasi empat mata (perilis = penulis lolos) dan mutasi stempel (pemeriksaan tidak distempel) wajib tertangkap |
| **Risiko** | **Tinggi** — empat mata dan atomisitas rilis |
| **DoD** | Laporan `task/report/backend/BE-LAB-109.md` |

### 6ay.3 `BE-LAB-110` — Antrean validasi berbutir laporan PA, kartu Beranda, dan penjaga penyelesaian order PA

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-10 — [`BE-LAB-110.md`](../task/report/backend/BE-LAB-110.md). Harness `AC399` ×2; kontrol negatif cito laporan tertangkap; HTTP: antrean memuat satu baris per laporan PA dan berpindah tahap, *complete* sebelum rilis `409` lalu `200` sesudah rilis (6ay.6). Kartu Beranda tidak diamati terpisah — sumbernya sama dengan antrean (harness `AC399` *beranda sama*) |
| **Gelombang** | `MVP-19b` |
| **Outcome** | Antrean memuat satu butir per laporan PA pada tahap yang benar; kartu Beranda = `totalData` tahap *Menunggu Validasi*; rincian `VAL-146` baris PA membaca *Tervalidasi* |
| **Requirement/decision** | `FR-24.5`; `LAB-DEC-322`; 36.10 butir 2 |
| **Kontrak** | `r52` 47.4, 47.5 |
| **Dependency** | `BE-LAB-109` |
| **Acceptance criteria** | `AC-399` |
| **Verifikasi** | Harness: antrean campuran, urutan cito lalu menunggu terlama, penyaring `AnatomicalPathology`, `examinationId` kosong + `pathologyReportId` terisi |
| **DoD** | Laporan `task/report/backend/BE-LAB-110.md` |

### 6ay.4 `BE-LAB-111` — Pembaca berkas rekam medis untuk laporan PA terrilis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-10 — [`BE-LAB-111.md`](../task/report/backend/BE-LAB-111.md). Harness `AC398`; kontrol negatif `Kinds` tanpa PA tertangkap; uji rekam medis 19/19 sesudah dua asersi `RM-DEC-058` disesuaikan; linimasa rekam medis devYoga memuat laporan PA rilis (6ay.6) |
| **Gelombang** | `MVP-19b` |
| **Outcome** | `LabMedicalRecordDocumentSource` mengaku `PathologyAnatomyResult`; daftar dan rincian dari laporan terrilis (36.10 butir 9) |
| **Requirement/decision** | `FR-24.6`; `LAB-DEC-321`; `LAB-COORD-025` |
| **Kontrak** | `LAB-INT-v1` `r8` bagian 12 |
| **Dependency** | `BE-LAB-109` |
| **Acceptance criteria** | `AC-398` |
| **DoD** | Laporan `task/report/backend/BE-LAB-111.md` |

### 6ay.5 `BE-LAB-112` — Penyerahan hasil PA kepada pasien: disiplin, isi dokumen, templat PDF

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-10 — [`BE-LAB-112.md`](../task/report/backend/BE-LAB-112.md). Harness `AC400` ×2, `AC401` (PDF dibaca PdfPig, tanpa tingkat temuan); `T-S4E-08` lulus di devYoga — versi V1 terbit, aktivasi oleh Kepala Instalasi, *Print* `200` (6ay.6) |
| **Gelombang** | `MVP-19c` |
| **Outcome** | Setelan memuat PA (bawaan nonaktif); ringkasan, *Preview*, cetak/unduh, WhatsApp melayani order PA; PDF PA sesuai 36.10 butir 7 — tingkat temuan **tidak** dicetak (`LAB-DEC-325`) |
| **Requirement/decision** | `FR-24.8`; `LAB-DEC-323`, `325` |
| **Kontrak** | `r52` 47.5; `VAL-178`, `VAL-180` `r24` 26.2 |
| **Dependency** | `BE-LAB-109` |
| **Acceptance criteria** | `AC-400`, `AC-401` |
| **Verifikasi** | Harness: aktivasi PA, terbit versi 1 order PA, PDF memuat isian urut formulir tanpa tingkat temuan (PdfPig) |
| **DoD** | Laporan `task/report/backend/BE-LAB-112.md` |

### 6ay.6 Langkah rilis `MVP-19e` — bukan task bernomor

1. Role Access: `LabExaminationResult : Validate/Release/Return` hanya bagi jabatan Sp.PA (`LAB-REQ-028`); nol analis.
2. Kode `LAB-VAL-PA`/`LAB-REL-PA` di katalog HR produksi (`LAB-REQ-027`); dua Sp.PA berbeda memegang kode validasi PA.
3. Tanda tangan `DR-LAB-003` atas `LAB-DEC-174` (`LAB-SIGN-002`).
4. Pengangkatan `RM-DEC-058` dicatat pada blueprint `rekam-medis` (`LAB-COORD-025`).
5. Aktivasi penyerahan PA oleh Kepala Instalasi bila dikehendaki.
6. UAT `T-S4E-01`..`09` dengan dua akun Sp.PA.

**Diperbarui 2026-12-10 — langkah 1 dan 2 dipasang di devYoga (bukan produksi), atas instruksi Yoga Aji Pratama.** Jabatan baru *Penunjang Medis / Dokter Spesialis Patologi Anatomi* (`POS-RSMMC-00004`) dengan 10 hak: `LabExaminationResult : Validate/Release/Return`, `LabExamination : Read/Update`, `LabOrder`, `LabSpecimen`, `LabMonitoring`, `LabWorklist`, `LabResultCorrectionReason : Read`; nol analis. dr. Citra Maharani, Sp.PA dipindah dari *Dokter Penanggung Jawab Laboratorium* ke jabatan ini (penempatan lama dinonaktifkan, proyeksi hak lama tertutup). Akun uji kedua dr. Rina Kusuma, Sp.PA (`DOC-RSMMC-00021`) dibuat di jabatan yang sama. Kode `LAB-VAL-PA`/`LAB-REL-PA` disisipkan lewat SQL (katalog + kredensial kedua dokter, uji kering `ROLLBACK` lebih dulu) — data uji; katalog HR produksi tetap menunggu `LAB-REQ-027`, penetapan jabatan produksi menunggu `LAB-REQ-028`. Verifikasi akun dr. Rina: 10 izin, laporan PA/antrean/daftar pasien PA `200`, Role Access `403`. Langkah 3–6 belum.

**Diperbarui 2026-12-10 — langkah 6 (UAT) dijalankan di devYoga pada `LAB-RSMMC-000009`** dengan akun asli, login lewat layar (peramban Playwright, geolokasi dalam geofence), sandi tidak dicatat:

| Kasus | Langkah | Hasil |
|---|---|---|
| Persiapan | dr. Citra *Buka Kembali* (beralasan) lalu *Selesaikan* — penulis berpindah dari Vina ke dr. Citra | `reopen` `200`, `finalize` `200`; panel *Ditulis oleh* dr. Citra |
| `T-S4E-01` | dr. Citra memvalidasi laporan tulisannya sendiri | `validate` `200`; *Tervalidasi*, baris *Divalidasi oleh* memuat jabatan Sp.PA; *Rilis* tampil nonaktif beralasan |
| `T-S4E-02` | dr. Citra memanggil `release` langsung lewat API | **`422`** "Laporan ini Anda tulis atau validasi sendiri; rilis harus oleh Sp.PA lain." |
| `T-S4E-05` | Gilang (analis) memanggil `validate` dan `release` lewat API | **`403`** keduanya (lapis jabatan) |
| `T-S4E-04` | dr. Rina *Kembalikan ke penulis*, alasan `SAMPEL-TERTUKAR` + catatan | `return` `200`; laporan Draft; riwayat `LabTransitionHistory` tetap memuat baris `PathologyReport.Validate` sebelumnya beserta pelaku |
| — | dr. Citra *Selesaikan* + *Validasi* ulang | `200` / `200` |
| `T-S4E-03` | dr. Rina *Rilis* | `release` `200`; panel memuat tiga pelaku; seluruh tombol pengesahan hilang; `LabPathologyReport` dan satu `LabExamination` tercap `Released*` (pelaku dr. Rina, jabatan Sp.PA, `ReleasedByPrivilegeId` terisi); **satu** baris `MrcClinicalDocumentIntegrity` (jenis 44, *Ditandatangani*) untuk laporan ini |
| `T-S4E-09` | Superadmin membaca linimasa rekam medis pasien | `200`; entri *Hasil Patologi Anatomi — Histopatologi Biopsi Besar* (`LAB-RSMMC-000009`) tampil; `unavailableKinds` kosong |
| `T-S4E-07` | Laporan operasional Desember 2026, disiplin PA | Jumlah pemeriksaan PA **1** ✅. Waktu tunggu `releasedCount` 0 — **sesuai rancangan**: selang dihitung dari `ChargeEligibleAt`, dan wadah order uji belum pernah dinyatakan layak (`ChargeEligibleAt` kosong) |
| `T-S4E-06` | Gilang `PUT …/complete` | **`409`** "Pesanan berstatus Requested tidak dapat dipindahkan ke Completed." — order uji belum *InProcess*; penjaga penyelesaian PA belum teruji lewat HTTP (`BE-LAB-110` tetap batas verifikasi) |
| `T-S4E-08` | Aktivasi penyerahan PA + PDF | Tidak dijalankan (langkah 5 belum; `BE-LAB-112` tetap batas verifikasi) |

Jejak audit berkas log memuat ketujuh peristiwa berurutan (Reopen, Finalize, Validate, Return beralasan, Finalize, Validate, Release "1 pemeriksaan distempel"). **Catatan untuk pemilik modul (bukan task baru):** rilis PA diterima pada order berstatus *Requested* yang wadahnya belum pernah dinyatakan layak — layanan rilis hanya menolak order *Cancelled*, sesuai kontrak `r52`. Hasilnya, laporan resmi terbit tanpa jejak waktu tunggu. Langkah 3–5 belum.

**Diperbarui 2026-12-10 — `T-S4E-06` dan `T-S4E-08` pada order PA baru.** UAT lanjutan di devYoga 2026-12-10 pada order PA baru `LAB-RSMMC-000033` (kunjungan berpenjamin asuransi `ENC-RSMMC-00168`) dengan akun asli dr. Rina (penulis + pemvalidasi), dr. Citra (perilis), Gilang (analis), dan dr. Bima (Kepala Instalasi). Order dibuat superadmin lewat `POST lab-orders/by-examinations` (Histopatologi Biopsi Besar); wadah *Biopsi* direncanakan, diambil, dan diterima superadmin, dinyatakan layak Gilang (pengambil sampel ditolak `403` — empat mata wadah), dikonfirmasi Gilang dengan dokter pemeriksa dr. Citra, lalu *start-process*. Order pertama `LAB-RSMMC-000032` di kunjungan tunai `ENC-RSMMC-00174` tertahan *Accepted* oleh aturan lunas sebelum diproses (`VAL-152`) dan dibiarkan tanpa transaksi kasir. Backend lokal dijalankan dengan `LabPatientResult__VerificationBaseUrl` uji lewat variabel lingkungan (tidak ditulis ke berkas), sama dengan `MVP-17e`.

| Kasus | Langkah | Hasil |
|---|---|---|
| `T-S4E-06` (penjaga) | Gilang `complete` sebelum laporan dirilis | **`409`** `LAB_ORDER_COMPLETION_BLOCKED` — rincian: *Histopatologi Biopsi Besar* belum dirilis |
| `AC392` | dr. Citra `lab-examinations/{id}/result/validate` dan `/release` atas pemeriksaan PA | **`422`** "Hasil Patologi Anatomi divalidasi dan dirilis lewat laporan Patologi Anatomi." |
| `AC399` | Antrean `validation-queue` saat Final, sesudah validasi, sesudah rilis | Satu baris berbutir laporan (`pathologyReportId` terisi, `examinationId` kosong) di *AwaitingValidation* → pindah ke *AwaitingRelease* → keluar sesudah rilis |
| Empat mata (arah dibalik) | dr. Rina menulis + memvalidasi lalu mencoba merilis; dr. Citra merilis | **`422`** lalu **`200`** |
| `T-S4E-06` | Gilang `complete` sesudah rilis | **`200`**; versi V1 `26.0003-V1` terbit otomatis |
| `T-S4E-08` (sebelum aktivasi) | Gerbang ringkasan; *Preview*; *Print* | Gerbang `DeliveryNotActivated` ("belum diaktifkan untuk Patologi Anatomi"); *Preview* `200` PDF; *Print* **`409`** |
| `T-S4E-08` (aktivasi) | Gilang mencoba mengaktifkan; dr. Bima mengaktifkan PA | **`403`** / **`200`** (alasan: aktivasi uji, bukan aktivasi nyata `LAB-OPEN-057`) |
| `T-S4E-08` | Gilang *Preview* dan *Print* V1 | `200` / `200`. PDF *Print* (dibaca PdfPig): *HASIL PEMERIKSAAN PATOLOGI ANATOMI*, ketiga isian laporan, "Validasi oleh: dr. Rina Kusuma, Sp.PA", "Otorisasi oleh: dr. Citra Maharani, Sp.PA", nomor dokumen `26.0003-V1`, kalimat kode QR, tanpa tanda air, tanpa tingkat temuan, terenkripsi |
| Pemulihan | dr. Bima menonaktifkan PA kembali; Gilang *Print* | `200`; *Print* kembali **`409`** — penyerahan PA nonaktif seperti sebelum uji |

*Tanggal Terima* pada PDF bernilai "-" karena data uji tidak mengisi waktu penerimaan fisik (`PhysicallyReceivedAt`, `LAB-DEC-118`) — bukan cacat. Langkah 3–4 dan aktivasi nyata (`LAB-OPEN-057`) belum.

**Susulan 2026-12-10, tanpa kenaikan revision — uji layar `FE-LAB-66`/`67`** (peramban Playwright, login di layar): dr. Rina menulis dan menyelesaikan laporan PA `LAB-RSMMC-000032` agar ada butir di antrean (laporan dibiarkan *Menunggu Validasi*; order tetap *Accepted* belum lunas). Antrean Validasi dr. Citra memuat butir itu, penyaring *Patologi Anatomi* mengirim `discipline=AnatomicalPathology`, *Buka Hasil* membuka laporan PA order yang benar. Pada `LAB-RSMMC-000033` (Gilang) panel *Dokumen Hasil untuk Pasien* memuat V1 `26.0003-V1`, alasan gerbang dari server, tanpa *Tingkat temuan* dan tanpa *belum tersedia*; PA nonaktif → *Unduh*/*Print* nonaktif bertitle alasan, *Preview* `200`; dr. Bima mengaktifkan PA sementara → *Preview*, *Print* (`purpose=print`), *Unduh* (`26.0003-V1.pdf`) `200`; dr. Bima menonaktifkan kembali (aktivasi PA kini 4 baris jejak, keadaan akhir nonaktif). Rincian: `frontend-roadmap.md` rev 106, laporan `FE-LAB-66`/`67` bagian 4.


## 6az. Gelombang `MVP-20` — `EPIC-LAB-25` Nilai kritis dan pelaporannya (`S5`), 2026-12-10

Dasar: decisions rev 156 (`LAB-DEC-326`..`338`, BR-161 + amandemen putaran 42, `AC-402`..`416`);
`02-backend-architecture.md` bagian 37 (`approved`); kontrak `LAB-API-v1` `r53` 48, `LAB-VAL-v1` `r25` 27,
`LAB-STATE-v1` `r15` 17, `LAB-PERM-v1` rev 22 bagian 24, `LAB-INT-v1` `r9` bagian 13 — seluruhnya **`approved`
2026-12-10** (*"setujui semua, lanjut plan-module-delivery"*). Source: BE `b1bc9449` + working tree `S4e`.

**Migration belum diizinkan.** Persetujuan kontrak tidak mencakup pembuatan maupun penerapan
`AddLabCriticalEventReporting`; `BE-LAB-113` meminta keduanya kepada pemilik modul **sebagai dua konfirmasi terpisah** saat
eksekusi (aturan repository). Task sesudahnya bergantung pada skema itu. QBE preflight dan kesesuaian engineering
diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical — tidak diulang di sini.

```mermaid
flowchart LR
  B113[BE-LAB-113 skema + izin] --> B114[BE-LAB-114 batas kritis PK]
  B113 --> B115[BE-LAB-115 setelan batas waktu]
  B115 --> B116[BE-LAB-116 aturan MB + kondisi PA]
  B114 --> B117[BE-LAB-117 penilai penanda + antrean]
  B116 --> B117
  B115 --> B118[BE-LAB-118 kejadian saat rilis + penjaga order]
  B117 --> B118
  B118 --> B119[BE-LAB-119 lab-critical-events]
  B118 --> B120[BE-LAB-120 pekerja latar]
  B115 --> B121[BE-LAB-121 pilihan penerima]
  B121 --> F
  B114 --> B120
  B119 --> F[FE-LAB-68..74]
```

### 6az.1 `BE-LAB-113` — Skema `S5`, enum, izin, dan seeder

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-10) — izin membuat migration diberikan (*"ya, kerjakan BE-LAB-113 dan buat migration-nya"*); `20261210074632_AddLabCriticalEventReporting` dibuat, **belum diterapkan**. Laporan: [`task/report/backend/BE-LAB-113.md`](../task/report/backend/BE-LAB-113.md) |
| **Gelombang** | `MVP-20a` |
| **Outcome** | Sebelas tabel baru dan delapan belas kolom (37.6) berdiri lewat satu migration `AddLabCriticalEventReporting`, lengkap dengan pengisian data lama; enum 37.4; `DbSet`; tiga resource izin dan `LabCriticalEventPermissionSeeder` |
| **Requirement/decision** | `FR-25.14`; `LAB-DEC-327`, `332`, `334`; 37.10 butir 1, 2, 3 |
| **Kontrak** | `erd/data-dictionary.md` 26; `LAB-PERM-v1` rev 22 bagian 24 |
| **Kemampuan dipakai ulang** | Pola seeder `LabPatientResultPermissionSeeder`; enum `LabBoundChangeStatus` |
| **Cakupan** | 11 model + configuration (index unik tersaring, CHECK satu sumber, CHECK baca ulang, CHECK jenis penerima); kolom `LabExamination`, `LabValueBoundChangeRequest`, `LabValueBoundHistory`, `LabMicrobiologyCriticalRule`; `Up` berisi pengisian `EffectiveAt` riwayat disetujui dan konversi aturan MB lama menjadi pengajuan (pengusul = pembuat, nonaktif → `Withdrawn`); seeder sesudah `AccessMenuSeeder` |
| **Dependency** | Izin migration |
| **Acceptance criteria** | Bagian skema `AC-404`, `AC-409` (index unik), `AC-412` (data lama *belum disetujui*) |
| **Verifikasi** | Build (`-p:RunAnalyzers=False`); harness `EnsureCreated` (cabut `btrim` bila perlu) + `TegakkanKunciUnikAsync` untuk tiga index unik tersaring; uji kering migration dengan `ROLLBACK` sebelum diterapkan; `migrations list` sesudahnya; seeder: jabatan pemegang sumber menerima aksi baru, idempoten pada start kedua |
| **Risiko** | **Sedang** — pengisian data aturan MB lama mengubah perilaku penanda MB yang ada; kontrol negatif: tanpa konversi, aturan lama masih menandai |
| **DoD** | Laporan `task/report/backend/BE-LAB-113.md`; riwayat migration devYoga dicatat |

### 6az.2 `BE-LAB-114` — Batas kritis PK: tanpa isian saat buat, berlaku mulai, pengesahan nilai lama, keadaan persetujuan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-14 — build 0 error (634 warning, sama dengan sebelum perubahan); harness 17/17; kontrol negatif tertangkap, termasuk mutasi terapkan-terjadwal-seketika; rute backlog `401` tanpa login dan bentuk Swagger sesuai. Tanpa migration baru. Uji HTTP dua akun (pengusul ≠ penyetuju) di devYoga lulus 2026-12-14 lewat layar `FE-LAB-72`: pengajuan pengesahan Kalium berlaku mulai 15 Des 2026 07.00 oleh dr. Nabila, persetujuan oleh dr. Bima, rincian `Scheduled`, `AppliedAt` kosong sampai tanggalnya. Laporan: [`task/report/backend/BE-LAB-114.md`](../task/report/backend/BE-LAB-114.md) |
| **Gelombang** | `MVP-20b` |
| **Outcome** | `POST /lab-value-bounds` menolak batas kritis (`VAL-189`); pengajuan membawa `effectiveFrom` (`VAL-190`); pengajuan bernilai sama diterima bila nilainya *belum disetujui*; persetujuan menulis riwayat ber-`EffectiveAt` dan menerapkan seketika atau menjadwalkan; rincian membawa `criticalApprovalState`; `GET /lab-value-bounds/critical-approval-backlog` |
| **Requirement/decision** | `FR-25.11`; `LAB-DEC-334`, `335`; 37.10 butir 3 |
| **Kontrak** | `r53` 48.6; `VAL-189`, `VAL-190`; `VAL-31`..`35` `r25` 27.2 |
| **Kemampuan dipakai ulang** | `LabCriticalBoundApprovalService`, `LabValueBoundService`, controller yang ada |
| **Dependency** | `BE-LAB-113` |
| **Acceptance criteria** | `AC-412`, `AC-413` (bagian pengajuan) |
| **Verifikasi** | Harness: buat dengan batas kritis `422`; pengesahan nilai sama menulis riwayat; berlaku mulai lampau `422`; ke depan → `Scheduled`, kolom batas belum berubah; pengusul menyetujui sendiri `403`. Kontrol negatif: mutasi yang menerapkan nilai terjadwal seketika wajib tertangkap |
| **Risiko** | Sedang — mengubah endpoint yang sudah dipakai layar batas nilai (`FE-LAB-72` menyusul) |
| **DoD** | Laporan `BE-LAB-114.md` |

### 6az.3 `BE-LAB-115` — Aturan pengajuan bersama dan setelan batas waktu pelaporan kritis

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) — build 0 error (634 warning, sama dengan baseline); harness 34/34; kontrol negatif tertangkap, termasuk mutasi terjadwal-dipakai-seketika; aturan `BE-LAB-114` dipindah ke `LabSafetyProposalRules` (regresi 17/17). Tanpa migration baru. **HTTP dua akun lulus 2026-12-14** lewat UAT layar `FE-LAB-73` (dr. Nabila mengajukan PK `201`, dr. Bima menyetujui terjadwal `200`, rekap/daftar `200`; Bima mengajukan MB lalu menarik `200`). Batas tersisa: Swagger, rute `401`, index unik tersaring dengan dua pengusul serentak. Laporan: [`task/report/backend/BE-LAB-115.md`](../task/report/backend/BE-LAB-115.md) |
| **Gelombang** | `MVP-20b` |
| **Outcome** | `LabSafetyProposalRules` (pengusul ≠ penyetuju, berlaku mulai, waktu efektif); `LabCriticalSlaService` + `LabCriticalSlaController` (delapan endpoint `r53` 48.3); `GetInForceAsync(discipline, at)` untuk opener |
| **Requirement/decision** | `FR-25.12`; `LAB-DEC-327`, `329`, `335`; 37.10 butir 1, 10 |
| **Kontrak** | `r53` 48.3; `VAL-190`, `VAL-198`, `VAL-199`; `LAB-STATE-v1` `r15` 17.4 |
| **Dependency** | `BE-LAB-113` |
| **Acceptance criteria** | `AC-410`, `AC-413` (setelan) |
| **Verifikasi** | Harness: ajukan → `Submitted`; pengajuan kedua satu disiplin `409`; tingkat tidak berurutan/menit 0/tanpa penerima `422`; setujui ke depan → versi lama berlaku sampai waktu efektif lalu `EffectiveUntil`; pensiun → disiplin tanpa setelan. `filters/metadata` dan `summary` tepat sesudah konstruktor; tanpa `<summary>` XML action |
| **DoD** | Laporan `BE-LAB-115.md` |

### 6az.4 `BE-LAB-116` — Aturan kritis Mikrobiologi dan kondisi kritis PA sebagai pengajuan berversi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) — build 0 error (634 warning, sama dengan baseline); harness 26/26; enam kontrol negatif tertangkap; regresi `BE-LAB-114` 17/17 dan `BE-LAB-115` 34/34. Tanpa migration baru. Aturan MB lama hasil migration `BE-LAB-113` berhenti menandai sampai disetujui ulang. HTTP devYoga 2026-12-15 lewat persiapan UAT `FE-LAB-68`: aturan MB *Branhamella catarrhalis* + Ampicillin R diajukan dr. Nabila (DPJP Laboratorium) dan disetujui dr. Bima; kondisi PA `UJI-UAT-68` diajukan dr. Bima dan disetujui superadmin; `GET …/lab-pathology-critical-conditions/options` `200` memuat kondisi itu di layar PA. Batas: Swagger. Laporan: [`task/report/backend/BE-LAB-116.md`](../task/report/backend/BE-LAB-116.md) |
| **Gelombang** | `MVP-20b` |
| **Outcome** | Tulis aturan MB menjadi pengajuan `Add`/`Replace`/`Retire` + approve/reject/withdraw; `IsCritical(…, at)` dan `IsIsolateCritical(organism, at)` hanya membaca baris disetujui yang berlaku; `LabPathologyCriticalConditionService` + controller (48.5) termasuk `GET /options` |
| **Requirement/decision** | `FR-25.13`, `FR-25.2` (data induk); `LAB-DEC-103`, `327`, `336` |
| **Kontrak** | `r53` 48.4, 48.5; `VAL-106` (cakupan baru), `VAL-199`, `VAL-200` |
| **Dependency** | `BE-LAB-115` |
| **Acceptance criteria** | `AC-410`, `AC-414` (penilaian aturan) |
| **Verifikasi** | Harness: aturan berlaku pada *t* (sebelum/sesudah waktu efektif, sesudah pensiun); kombinasi ganda `409`; kode kondisi ganda `409`; `DELETE` mengembalikan pengajuan, bukan menghapus |
| **Risiko** | Sedang — mengubah arti `POST`/`PUT`/`DELETE` yang ada (nol konsumen layar, `CAP-P41-07`) |
| **DoD** | Laporan `BE-LAB-116.md` |

### 6az.5 `BE-LAB-117` — Penilai penanda kritis, kondisi PA pada laporan, dan urutan antrean

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) — build 0 error (634 warning, sama dengan baseline); harness 29/29; delapan kontrol negatif tertangkap, termasuk kontrol wajib *penilai yang mengabaikan `ApprovedByUserId`*; regresi `BE-LAB-114`, `115`, `116`. Tanpa migration baru. Delta: `criticalEvent?`/`criticalEvents[]`/`VAL-202` tetap di `BE-LAB-118`; `LoadCriticalBoundsAtAsync` di `LabCriticalFlagEvaluator`; hasil MB sebelum `S5` tanpa penanda isolat/baris. HTTP devYoga 2026-12-15 lewat UAT layar S5 (akun analis + Kepala Instalasi, LAB-RSMMC-000002): Kalium 7,2 terhadap batas kritis yang disetujui dan berlaku 15 Des → `isCritical: true`, Antrean Validasi kritis lebih dulu. Lanjutan LAB-RSMMC-000035 (MB): `PUT …/result/microbiology` menandai baris Ampicillin R kritis menurut aturan uji, isolat tidak (aturan berantibiotik), antrean MB kritis lebih dulu. LAB-RSMMC-000036 (PA): `PUT …/pathology-report` tingkat Kritis tanpa kondisi `422` `VAL-201`, dengan `UJI-UAT-68` `200` + `criticalConditions[]`. Batas: Swagger. Laporan: [`task/report/backend/BE-LAB-117.md`](../task/report/backend/BE-LAB-117.md) |
| **Gelombang** | `MVP-20c` |
| **Outcome** | `LabCriticalFlagEvaluator` dipanggil saat simpan PK dan MB; `LoadCriticalBoundsAtAsync`; penanda dibekukan sesudah rilis; respons hasil membawa ruas penanda; MB per isolat dan per baris dinilai pada `CriticalEvaluatedAt`; laporan PA `criticalConditionIds` + `VAL-201`; antrean `isCritical` dan urutan kritis → cito → menunggu |
| **Requirement/decision** | `FR-25.1`..`25.3`; `LAB-DEC-331`, `334`, `335`, `336`; 37.10 butir 4, 6 |
| **Kontrak** | `r53` 48.7; `VAL-201`; `LAB-STATE-v1` `r15` 17.1 |
| **Kemampuan dipakai ulang** | Mesin batas saat simpan (`LoadNormalRangesAtResultAsync`, `CAP-P41-02`); `LabWorklistService` |
| **Dependency** | `BE-LAB-114`, `BE-LAB-116` |
| **Acceptance criteria** | `AC-403`, `AC-412` (hasil), `AC-413` (hasil sebelum/sesudah berlaku), `AC-414` |
| **Verifikasi** | Harness (awas desimal-teks SQLite): angka di luar batas disetujui → kritis; batas *belum disetujui* → tidak; pilihan kritis; isolat *hanya kuman* tanpa kepekaan → kritis; aturan berantibiotik tanpa baris cocok → tidak; penanda tidak berubah sesudah rilis walau batas berubah. Kontrol negatif: penilai yang mengabaikan `ApprovedByUserId` wajib tertangkap |
| **Risiko** | **Tinggi** — keselamatan pasien; salah tanda = hasil kritis tak dikabarkan |
| **DoD** | Laporan `BE-LAB-117.md` |

### 6az.6 `BE-LAB-118` — Kejadian kritis saat rilis, penentu penerima, dan penjaga penyelesaian order

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) — build 0 error (634 warning, sama dengan baseline); harness 24/24; enam kontrol negatif tertangkap, termasuk kedua kontrol wajib (*penjaga order* dan *pembuka di luar transaksi*); regresi `BE-LAB-114`..`117`. Tanpa migration baru. Delta: `examinationId` butir kritis PA = pemeriksaan PA pertama pesanan; penginput-dokter lewat `WorkforceProfileId`; pemetaan `23505` → `VAL-204` hanya terbukti statis. Peringatan: sesudah versi ini, order dengan kejadian kritis tertahan sampai `BE-LAB-119` mencatat laporan baca ulang. HTTP devYoga 2026-12-15 lewat UAT layar S5: rilis membuka kejadian ber-SLA (dua tingkat) dengan pemberitahuan aplikasi ke dokter pemesan; `PUT …/complete` `409` `CriticalEventUnreported` + `VAL-202`, lalu `200` sesudah laporan. Lanjutan: rilis MB 000035 membuka kejadian *hasil uji kepekaan kritis*; rilis PA 000036 (empat mata) membuka kejadian *temuan Kritis: Keganasan tak terduga (uji UAT 68)*, `complete` `409` lalu `200`; keduanya tanpa setelan batas waktu. Batas: Swagger. Laporan: [`task/report/backend/BE-LAB-118.md`](../task/report/backend/BE-LAB-118.md) |
| **Gelombang** | `MVP-20d` |
| **Outcome** | `LabCriticalEventOpener` di `LabResultValidationService` dan `LabPathologyReportSignOffService`, satu transaksi dengan rilis; salinan tingkat dari setelan berlaku saat rilis; `LabCriticalRecipientResolver` (`LAB-DEC-338`; `INT-13` + `LAB-OPEN-060` 37.10 butir 7) menulis percobaan *Pending*/*NoAccount*; `ReadCompletionBlockersAsync` + `CriticalEventUnreported` (`VAL-202`); ringkas kejadian pada order dan hasil |
| **Requirement/decision** | `FR-25.4`, `FR-25.10`; `LAB-DEC-330`, `338`; BR-161 butir 2, 7, 10 |
| **Kontrak** | `r53` 48.7; `VAL-202`, `VAL-204`; `LAB-INT-v1` `r9` 13.2; `LAB-STATE-v1` `r15` 17.2 |
| **Kemampuan dipakai ulang** | Kedua titik rilis (`CAP-P41-11`); `InpAdmissionSourceReader` (pola); `WorkforceProfileId` dokter → akun |
| **Dependency** | `BE-LAB-115`, `BE-LAB-117` |
| **Acceptance criteria** | `AC-402`, `AC-404`, `AC-416`; bagian pencatatan `AC-405` |
| **Verifikasi** | Harness: rilis kritis → satu kejadian; rilis ulang/panggilan ganda → tetap satu; non-kritis → nol; tanpa setelan → nol tingkat; urutan dokter pemesan (instruksi → penginput dokter → kunjungan → perujuk); rujukan luar → `NoAccount`; DPJP aktif episode rawat inap; complete `409` lalu `200` sesudah laporan. Kontrol negatif: mutasi penjaga order dan mutasi opener di luar transaksi |
| **Risiko** | **Tinggi** — atomisitas rilis (`INV-89`) |
| **DoD** | Laporan `BE-LAB-118.md` |

### 6az.7 `BE-LAB-119` — `lab-critical-events`: daftar pantau, rincian, laporan baca ulang, catatan tambahan, WhatsApp manual

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-12-16 — Swagger, rute `401`, dan bentrok index unik di PostgreSQL devYoga terbukti (bagian 0.1; laporan bagian 4a/5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) — build 0 error (634 warning, sama dengan baseline); harness 32/32; empat kontrol negatif tertangkap, termasuk kontrol wajib (*menerima `readBackConfirmed=false`*); regresi `BE-LAB-114`..`118`. Tanpa migration baru. Sepuluh endpoint 48.2; order dengan kejadian kritis kini dapat diselesaikan sesudah laporan baca ulang. Delta: `page` dan `pageNumber` sama-sama diterima; bentuk ringkasan/metadata/pilihan penerima ditetapkan saat implementasi; `channel`/`outcome` teks; `by-order` pesanan tak ada `404`; pemetaan `23505` laporan → `VAL-204` hanya terbukti statis. HTTP devYoga 2026-12-15 lewat UAT layar S5: `filters/metadata`, `summary`, daftar per keadaan (`Unresolved`/`Open`/`Overdue`/`Resolved`), `by-order`, `recipient-options`, `read-back-report` `200` → *Tuntas*, `addenda` `201`, `whatsapp-preparation` `200` + `whatsapp-attempts` `201` (LAB-RSMMC-000034). Batas: Swagger. Laporan: [`task/report/backend/BE-LAB-119.md`](../task/report/backend/BE-LAB-119.md) |
| **Gelombang** | `MVP-20d` |
| **Outcome** | `LabCriticalEventService` + `LabCriticalEventController` sepuluh endpoint `r53` 48.2; laporan berkelompok sepesanan (37.10 butir 5); teks WhatsApp 37.10 butir 9; `isRead`/`readAt` dari `HrdNotification` |
| **Requirement/decision** | `FR-25.7`..`25.9`; `LAB-DEC-177`, `332`, `333`, `137`, `328` |
| **Kontrak** | `r53` 48.2; `VAL-191`..`VAL-197`, `VAL-203`, `VAL-204`; `LAB-PERM-v1` rev 22 |
| **Kemampuan dipakai ulang** | `LabConfirmingDoctorResolver` (pilihan penerima, nomor WhatsApp); pola WhatsApp `S17-1`; pola daftar pantau cito |
| **Dependency** | `BE-LAB-118` |
| **Acceptance criteria** | `AC-405` (WhatsApp), `AC-407`, `AC-408`, `AC-409`, `AC-411` |
| **Verifikasi** | Harness seluruh urutan 37.5 laporan baca ulang; pelapor di body diabaikan; laporan kedua `409`; catatan tambahan sebelum tuntas `409`; kelompok lintas pesanan `422`; teks WhatsApp tanpa nama pasien/pemeriksaan/nilai; daftar pantau tanpa nilai. Kontrol negatif: mutasi yang menerima `readBackConfirmed=false` |
| **DoD** | Laporan `BE-LAB-119.md` |

### 6az.8 `BE-LAB-120` — Pekerja latar: kirim pemberitahuan, eskalasi, terapkan batas terjadwal

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-15) — UAT devYoga 2026-12-15 dengan pekerja hidup (`Runtime__Role=All`): LAB-RSMMC-000038/000039 (Kalium 7,5/7,6) → tingkat 1 tercatat 14.38.14 (jatuh tempo 14.37.4x) ke pemegang jabatan Kepala Instalasi Laboratorium (dr. Bima), pemberitahuan *Sent* 14.39.14; 000038 dilaporkan 14.39 → tanpa tingkat 2 (`INV-94`); 000039 tingkat 2 15.08.14 → *Sent* 15.09.14 → dilaporkan; pengesahan Kalium terjadwal diterapkan 14.07.14; pemberitahuan tertunda 000002 terkirim saat start. Sebelumnya *Selesai — batas verifikasi* (2026-12-14): build 0 error; harness 18/18 dengan `HrdNotificationService` asli dan jam tiruan; tiga kontrol negatif tertangkap; regresi `BE-LAB-114`..`119`; tanpa migration. Laporan: [`task/report/backend/BE-LAB-120.md`](../task/report/backend/BE-LAB-120.md) |
| **Gelombang** | `MVP-20e` |
| **Outcome** | `LabCriticalEventWorker` (1 menit, `runBackgroundJobs`) + `LabCriticalNotificationDispatcher`: kirim berkelompok lewat `IHrdNotificationService` (`INT-12`), kirim ulang 1/2/4/8 menit lalu `GaveUp`; eskalasi satu per tingkat, berhenti saat tuntas; terapkan batas kritis terjadwal (`AppliedAt`) |
| **Requirement/decision** | `FR-25.5`, `FR-25.6`; `LAB-DEC-328`, `329`, `337`; 37.10 butir 8, 9, 11, 12 |
| **Kontrak** | `LAB-INT-v1` `r9` 13.1; `LAB-STATE-v1` `r15` 17.2–17.3 |
| **Kemampuan dipakai ulang** | Pola `CliTransfusionReactionNoticeWorker`; `IHrdNotificationService` (bukan gerbang bawaan) |
| **Dependency** | `BE-LAB-114`, `BE-LAB-118` |
| **Acceptance criteria** | `AC-405`, `AC-406`, `AC-407`, `AC-415`, `AC-413` (terapkan terjadwal) |
| **Verifikasi** | Harness jam tiruan + `IHrdNotificationService` tiruan gagal dua kali: *Failed* → *Sent*; lima gagal → *GaveUp*; dua putaran tidak menggandakan eskalasi; laporan tercatat → nol eskalasi; `DedupKey` sama pada panggilan ulang. HTTP devYoga dengan pekerja hidup. Kontrol negatif: eskalasi tanpa cek tuntas wajib tertangkap |
| **Risiko** | **Tinggi** — pemberitahuan senyap; `IHrdNotificationService` menyimpan sendiri (jangan dipanggil di dalam transaksi Lab) |
| **DoD** | Laporan `BE-LAB-120.md` |

### 6az.8a `BE-LAB-121` — Pilihan penerima setelan batas waktu kritis

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-14) — build 0 error; harness 12/12; empat kontrol negatif tertangkap (9 uji gagal saat terpasang); source dipulihkan identik. Tanpa migration. HTTP devYoga lulus lewat UAT layar `FE-LAB-73` dengan akun asli: `kind=Position`/`User` `200`, `search=kepala instalasi` → 2 butir, `search=bima` → 1 butir; penerima tersimpan dengan nama identik. Laporan: [`task/report/backend/BE-LAB-121.md`](../task/report/backend/BE-LAB-121.md) |
| **Gelombang** | `MVP-20b` (susulan, ditambahkan 2026-12-14 saat `FE-LAB-73`) |
| **Outcome** | `GET …/lab-critical-sla-versions/recipient-options?kind=Position\|User&search=…`: jabatan aktif di departemen aktif (`Departemen — Jabatan`) atau akun aktif (nama tampilan, cadangan nama pengguna), berhalaman, nama identik dengan salinan saat pengajuan |
| **Requirement/decision** | `FR-25.12`; `F23-6`; `LAB-DEC-339` (decisions rev 157), `LAB-DEC-327` |
| **Kontrak** | `LAB-API-v1` `r54` bagian 49 (aditif); `LAB-PERM-v1` rev 22 tidak berubah |
| **Kemampuan dipakai ulang** | Pemeriksaan keberadaan penerima `ProposeAsync` (`VAL-198`) sebagai aturan saring; `PagedResult` |
| **Dependency** | `BE-LAB-115` |
| **Acceptance criteria** | `AC-410` (sisi pilihan penerima) |
| **Verifikasi** | Harness: saring aktif, cari tanpa beda huruf, `kind` wajib `422`, setiap opsi lolos `ProposeAsync`, atribut izin `LabCriticalSla : Update`. Kontrol negatif: saring departemen dicabut wajib tertangkap |
| **Risiko** | Rendah — baca saja; daftar pengguna mencakup seluruh akun aktif (sesuai `PenerimaUser` 48.3) |
| **DoD** | Laporan `BE-LAB-121.md` |

### 6az.9 Langkah rilis `MVP-20g` — bukan task bernomor

1. Izin pembuatan dan penerapan migration `AddLabCriticalEventReporting` (pemilik modul, dua konfirmasi).
2. Role Access: `LabCriticalBound : Approve` (dan `Read`) kepada Kepala Instalasi atau delegasinya; periksa hasil seeder.
3. Isi klinis lewat layar `MVP-20f` dengan persetujuan: aturan MB (`LAB-OPEN-041`, `DR-LAB-002`), kondisi PA
   (`LAB-OPEN-046`, `DR-LAB-003`), setelan batas waktu dan penerima per disiplin (`LAB-OPEN-047`, Kepala Instalasi).
4. Pengesahan batas kritis PK lama lewat daftar *belum disetujui*; sampai itu buku manual `LAB-DEC-316`.
5. Tanda tangan `LAB-SIGN-002` (termasuk `LAB-DEC-336` oleh `DR-LAB-002`).
6. `runBackgroundJobs` hidup di lingkungan tujuan.
7. UAT `T-S5-01`..`18` dengan akun asli (pengusul dan penyetuju berbeda).
8. **`POST-MVP`** — lonceng terbaca dokter: `LAB-COORD-026` (Human Resource).

---

## 6ba. Gelombang `MVP-21` — `EPIC-LAB-26` Koreksi ganti nilai sesudah rilis (`S6-1`), 2026-12-16

Dasar: decisions rev 159 (`LAB-DEC-340`..`353`, BR-162 beserta amandemen putaran 44, `AC-417`..`430`); capability map
rev 14 (`CAP-P43-01`..`28`); `LAB-DA-001` rev 16–17 bagian A13 (`AGG-LAB-06`, `INV-102`..`116`);
`02-backend-architecture.md` rev 32 bagian 38 (`approved`); `04-prd-to-mvp.md` rev 26 bagian 38 (`FR-26.1`..`26.14`,
gelombang `MVP-21a`..`g`). Kontrak `LAB-API-v1` `r55` bagian 50, `LAB-VAL-v1` `r26` bagian 28 (`VAL-205`..`222`),
`LAB-STATE-v1` `r16` bagian 18, `LAB-PERM-v1` rev 23 bagian 25, `LAB-INT-v1` `r10` bagian 14 (sisi Lab) — seluruhnya
**`approved` 2026-12-16** (*"saya setujui lanjutkan"*, manifest rev 161).

Source saat direncanakan: BE `ba0e9b75`, FE `141e53632`. Rancangan ditulis pada BE `120cceed` / FE `e822eaef3`
beserta working tree; selisihnya sudah diperiksa 2026-12-16: perubahan Lab hanyalah pekerjaan `S5` yang saat itu ada
di working tree lalu di-commit (pengenal `23505` lewat `SqlState`, `FE-LAB-70`/`71`). Nol berkas sasaran `S6-1`
berubah arti. **Satu hal baru:** migration CRM `20261216031855_AddCrmFoundationComplaintSurvey` masuk sesudah
rancangan, sehingga `AddLabResultCorrection` berada sesudahnya dan snapshot model memuat tabel CRM.

**Migration belum diizinkan.** Persetujuan kontrak tidak mencakup pembuatan maupun penerapan `AddLabResultCorrection`;
`BE-LAB-122` meminta keduanya kepada pemilik modul **sebagai dua konfirmasi terpisah** saat eksekusi (aturan
repository). Task sesudahnya bergantung pada skema itu. QBE preflight dan kesesuaian engineering diselesaikan pada
waktu eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical — tidak diulang di sini.

**Pemakaian nyata tertahan** walau seluruh task selesai: koreksi tiap disiplin **nonaktif** sampai diaktifkan pada
langkah rilis `MVP-21g` (6ba.13). Selama `BE-LAB-128` belum selesai, **tidak satu disiplin pun boleh diaktifkan**,
juga di devYoga, kecuali untuk uji harness: persetujuan tanpa penanganan kejadian kritis melanggar `INV-110`.

```mermaid
flowchart LR
  B122[BE-LAB-122 skema + izin] --> B123[BE-LAB-123 kebijakan empat mata diangkat]
  B122 --> B124[BE-LAB-124 aktivasi per disiplin]
  B122 --> B125[BE-LAB-125 penyandi isi hasil]
  B124 --> B126[BE-LAB-126 ajukan, tarik, daftar]
  B125 --> B126
  B123 --> B127[BE-LAB-127 setujui, tolak, versi]
  B126 --> B127
  B127 --> B128[BE-LAB-128 kritis per versi]
  B128 --> B129[BE-LAB-129 pekerja lonceng]
  B126 --> B130[BE-LAB-130 penjaga order + gerbang]
  B127 --> B131[BE-LAB-131 dokumen pasien n+1]
  B130 --> B131
  B127 --> B132[BE-LAB-132 rekam medis IsCorrected]
  B126 --> B133[BE-LAB-133 kartu Beranda]
  B124 --> F[FE-LAB-75..82]
  B126 --> F
  B128 --> F
  B130 --> F
  B133 --> F
```

**Aturan yang mengikat seluruh task gelombang ini** (tidak diulang per task):

| Aturan | Sumber |
|---|---|
| Controller baru: `filters/metadata` dideklarasikan **tepat sesudah konstruktor**; **tanpa** `<summary>` XML pada action; keterangan perilaku hanya lewat `<summary>` properti DTO | `no-swagger-endpoint-descriptions` |
| Log audit lewat `LoggerService`: isi ditulis di **teks pesan** (objek `data` diabaikan); tanpa nilai hasil, nama pasien, maupun nama pemeriksaan | 38.11; `loggerservice-abaikan-payload`; `INV-97` |
| Bentrok index unik dikenali dari `SqlState` `23505` (`PostgresErrorCodes.UniqueViolation`), bukan teks pesan | Perbaikan 2026-12-16 (`LabSafetyProposalRules.IsUniqueViolation`) |
| Enum dikirim dan diterima sebagai **angka** (tanpa konverter enum string global) | `enum-lab-dikirim-angka` |
| Build `-p:RunAnalyzers=False`; hentikan server lokal BE/FE sebelum build; periksa proses `dotnet` sesi lain lebih dulu | `build-backend-tanpa-analyzer`, `matikan-server-sebelum-build`, `build-bersamaan-sesi-lain` |
| Harness InMemory/SQLite: `TegakkanKunciUnikAsync` untuk setiap index unik tersaring yang diuji; `btrim` dicabut; nilai PK desimal-teks | `harness-optik-cabut-indeks-unik-tersaring`, `harness-sqlite-cabut-check-btrim`, `harness-sqlite-desimal-teks` |
| Setiap task: minimal satu **kontrol negatif** (mutasi yang wajib tertangkap), source dipulihkan dengan `writeFileSync`/`touch` lalu build + uji ulang | `pulihkan-mutasi-perbarui-mtime` |
| Tanpa `git commit`/`push`; perubahan dibiarkan di working tree | `user-commit-sendiri` |

### 6ba.1 `BE-LAB-122` — Skema `S6-1`, enum, izin, seeder, dan migration `AddLabResultCorrection`

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-17) — izin membuat dan menerapkan migration diberikan pemilik modul 2026-12-17; build 0 error; harness 14/14; dua kontrol negatif tertangkap, source dipulihkan identik lalu uji ulang 14/14. Migration `20261217023600_AddLabResultCorrection` diterapkan ke devYoga sesudah preflight baca-saja dan uji kering `ROLLBACK` (riwayat 469 → 470; data lama identik; 7 kejadian lama `ResultVersionNumber = 1`). Tanpa endpoint — Swagger dan rute `401` tidak berlaku. [Laporan](../task/report/backend/BE-LAB-122.md) |
| **Gelombang** | `MVP-21a` |
| **Outcome** | Empat tabel baru (`LabResultCorrectionRequest`, `LabResultVersion`, `LabResultCorrectionActivation`, `LabResultCorrectionNotificationAttempt`), tiga kolom `LabCriticalEvent` + satu kolom `LabPatientResultVersion`, dua index unik kejadian diganti per (sumber, versi), enum 38.4, empat `DbSet`, dua resource izin + `LabResultCorrectionPermissionSeeder` |
| **Requirement/decision** | `FR-26.12` (bagian izin), `FR-26.13` (index kueri laporan); `LAB-DEC-348`, `350`; 38.10 butir 1, 2, 3, 14, 15 |
| **Kontrak** | `erd/data-dictionary.md` bagian 27; `LAB-PERM-v1` rev 23 bagian 25; `r55` 50.3 (`ContentSchemaVersion = 1`) |
| **Kemampuan dipakai ulang** | Enum `LabBoundChangeStatus`, `LabCriticalRecipientRole`, `LabCriticalNotificationOutcome` (+`Superseded = 5`); pola seeder `LabCriticalEventPermissionSeeder`; pola aktivasi `LabPatientDeliveryActivation` (bentuk, bukan tabelnya — 38.9) |
| **Cakupan** | 4 model + configuration (index unik tersaring `INV-103`, `INV-107`, `DedupKey`, satu lonceng per penerima; CHECK tepat satu sasaran ×2, CHECK `IsSelfApproval` → alasan, CHECK `Origin = Correction` ↔ pengajuan, CHECK PK/MB aktif → teken, CHECK `SupersededAt` ↔ `SupersededByCorrectionRequestId`); `DeleteBehavior.Restrict` pada setiap FK; index `(Discipline, RequestStatus, ProposedAt)`, `LabOrderId`, `(RequestStatus, DecidedAt)`, `(Outcome, NextAttemptAt)`, `(Discipline, ChangedAt)`; `DROP` lalu `CREATE` index kejadian di satu transaksi migration; `ResultVersionNumber` bawaan `1`; nol pengisian data selain nilai bawaan (38.6). Seeder menyalin sekali per aksi: `Read` ← `LabExaminationResult : Validate` atau `Release`; `Submit` ← `Validate`; `Approve` ← `Release`; `LabResultCorrectionSetting : Read/Update` ← `LabPatientDeliverySetting : Read/Update`; dipasang sesudah `AccessMenuSeeder` |
| **Dependency** | Kontrak `approved` (terpenuhi); izin membuat migration; izin terpisah menerapkannya |
| **Acceptance criteria** | Bagian skema `AC-421` (satu pengajuan terbuka), `AC-425` (satu versi berlaku), `AC-418` (kejadian per versi), `AC-427` (nol baris aktivasi = nonaktif), `AC-424` (index kueri) |
| **Verifikasi** | Build; harness `EnsureCreated` + `TegakkanKunciUnikAsync` untuk index tersaring baru dan index kejadian per (sumber, versi) — dua kejadian versi 1 untuk satu sumber ditolak, versi 1 dan 2 diterima; seeder: jabatan pemegang sumber menerima aksi baru, idempoten pada start kedua, jabatan tanpa sumber tidak menerima; `migrations script --idempotent` + uji kering `ROLLBACK` di devYoga sebelum diterapkan (preflight: `migrations list` — migration modul lain yang tertunda, termasuk CRM `20261216031855`, dicatat dan **tidak** ikut diterapkan); sesudah diterapkan: `migrations list`, baca-saja index dan CHECK (`pg_indexes`, `pg_constraint`) |
| **Kontrol negatif** | Konfigurasi tanpa saring `"RequestStatus" = 1` pada index pengajuan terbuka wajib membuat uji *pengajuan kedua sesudah ditolak* gagal; seeder yang memberi `Approve` kepada pemegang `Validate` wajib tertangkap |
| **Risiko** | **Sedang** — `Down` gagal bila sudah ada dua kejadian untuk satu sumber (38.7); sesudah go-live mundur = rilis kode perbaikan. Migration CRM yang tertunda di devYoga dapat menggagalkan seeder saat start (`validator-registri-tanpa-startup` → `Seeders__ContinueOnFailure=true` hanya untuk uji) |
| **DoD** | Laporan `task/report/backend/BE-LAB-122.md`; riwayat migration devYoga dicatat |

### 6ba.2 `BE-LAB-123` — `LabFourEyesExceptionPolicy` diangkat tanpa perubahan perilaku

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-17) — `LabFourEyesExceptionPolicy.ResolveAsync` (statis, menerima `ApplicationDbContext`; konstruktor `LabResultValidationService` tidak berubah); pengesahan PA tidak memakai jalur ini sehingga tidak disentuh. Build 0 error; karakterisasi validasi/rilis PK/MB 44 baris lulus pada kode lama dan identik sesudah pemindahan; 16 uji kebijakan langsung; regresi `S4e` 19/19 (salinan diperbaiki hanya argumen konstruktor yang bertambah sejak `S5`), `S118` 24/24, `S119` 32/32, `S120` 18/18; kontrol negatif alasan nonaktif → 7 gagal termasuk rilis rangkap PK/MB; dipulihkan identik, uji ulang 60/60. [Laporan](../task/report/backend/BE-LAB-123.md) |
| **Gelombang** | `MVP-21a` |
| **Outcome** | Isi `ResolveFourEyesExceptionAsync` (hari ini `private` di `LabResultValidationService`, ±baris 585) pindah ke `LM/Services/LabFourEyesExceptionPolicy.cs`; validasi dan rilis PK/MB serta pengesahan PA (`LabPathologyReportSignOffService`, bila memakai jalur yang sama) memanggilnya. Nol perubahan perilaku, pesan, dan kode status |
| **Requirement/decision** | `FR-26.12`; `CAP-P43-04`; `LAB-DEC-346` (dipakai ulang oleh koreksi) |
| **Kontrak** | `r55` 50.7 baris *`ResolveFourEyesExceptionAsync` diangkat* |
| **Dependency** | `BE-LAB-122` (hanya urutan; tidak memakai tabel baru) |
| **Acceptance criteria** | `T-S6-22` bagian empat mata |
| **Verifikasi** | Harness uji `S4` (`BE-LAB-73`/`78`), `S4d-1`, `S4e` yang ada tetap lulus apa adanya; uji baru langsung ke kebijakan (alasan aktif, alasan nonaktif, `RequiresNote` tanpa catatan) |
| **Kontrol negatif** | Mutasi yang menerima alasan nonaktif wajib membuat uji rilis rangkap `S4` lama gagal |
| **Risiko** | Rendah — pemindahan murni; perubahan tak sengaja langsung terlihat di regresi |
| **DoD** | Laporan `BE-LAB-123.md` |

### 6ba.3 `BE-LAB-124` — Aktivasi koreksi per disiplin

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-17) — service (`IsActiveAsync`, `GetAsync` + `openCorrectionCount`, `ChangeAsync` dalam transaksi berkunci `pg_advisory_xact_lock` per disiplin, riwayat) dan controller tiga endpoint `r55` 50.5. Build 0 error; harness 30/30; dua mutasi (service hanya menuntut teken MB + CHECK `IN (3)`) → 7 gagal, dipulihkan identik, uji ulang 30/30. Startup backend lokal ke devYoga 2026-12-17 (izin pemilik modul): `/health` `200`, Swagger 3 operasi tanpa `summary`, tiga rute `401` (rute palsu `404`); `LabResultCorrectionPermissionSeeder` memberi `LabResultCorrectionSetting : Read/Update` kepada Penunjang Medis / Kepala Instalasi Laboratorium; aktivasi tetap nol baris. Delta aditif: `disciplineName`, `id`/`discipline`/`clinicalSignOffConfirmed` pada riwayat. [Laporan](../task/report/backend/BE-LAB-124.md) |
| **Gelombang** | `MVP-21b` |
| **Outcome** | `LabResultCorrectionSettingService` (`IsActiveAsync(discipline)`, `ChangeAsync`, riwayat) + `LabResultCorrectionSettingController` tiga endpoint `r55` 50.5; `openCorrectionCount` per disiplin |
| **Requirement/decision** | `FR-26.1`; `LAB-DEC-350`; 38.10 butir 2, 12 |
| **Kontrak** | `r55` 50.5; `VAL-219`; `LAB-STATE-v1` `r16` bagian 18 (aktivasi); `LAB-PERM-v1` rev 23 (`LabResultCorrectionSetting : Read/Update`) |
| **Kemampuan dipakai ulang** | Pola `LabPatientDeliverySettingService` (baris terbaru per disiplin dibaca di dalam transaksi, berhistori) |
| **Dependency** | `BE-LAB-122` |
| **Acceptance criteria** | `AC-427` |
| **Verifikasi** | Harness: tanpa baris → nonaktif; aktifkan PA tanpa teken `200`; aktifkan PK/MB tanpa `clinicalSignOffConfirmed`/rujukan `422` `VAL-219`; alasan kosong `422`; keadaan sama `409`; riwayat berurutan; menonaktifkan tidak menyentuh pengajuan terbuka (38.10 butir 12). Rute tanpa login `401`; atribut izin per action |
| **Kontrol negatif** | Mutasi yang mengizinkan PK aktif tanpa teken wajib tertangkap (uji layanan **dan** CHECK basis data) |
| **Risiko** | Rendah |
| **DoD** | Laporan `BE-LAB-124.md` |

### 6ba.4 `BE-LAB-125` — `LabResultContentCodec`: potret, bandingkan, sahkan, dan terapkan isi hasil per disiplin

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-17) — `LabResultContentCodec` (`CaptureCurrentAsync`, `Serialize`/`Deserialize` skema 1, `WithoutServerFields`, `AreEqual`, `ValidateAsync`, `ApplyAsync` tanpa menyimpan) + DTO `LabResultContent`. Aturan isi dipisah dari jalur simpan dan dipakai bersama: PK `CheckResultAgainstBoundAsync`, MB `EnsureFindingAndProfileAsync` + `PrepareIsolatesAsync` (isolat disahkan sebelum isolat lama dicabut), PA `CheckReportContentAsync` + `WriteReportContentAsync` + `EnsureRequiredFieldsFilled`; penjaga keadaan (`VAL-120`, `VAL-181`/`182`, `VAL-96`) tetap hanya di simpan biasa. Harness 24/24 (33 fakta pemeriksaan dan 15 fakta laporan terjaga; batas nilai asli PK); mutasi `ApplyAsync` menimpa `ReleasedAt` (4 gagal) dan `AreEqual` peka urutan isolat (1 gagal), dipulihkan identik, uji ulang 24/24; regresi S117 29, S118 24, S119 32, S120 18, S4e 19 lulus. Delta: `resultQualifier` PK wajib kosong; kualifikasi MB bukan isi koreksi (`LAB-DEC-171`); `VAL-120` tidak ditegakkan codec (penjaga keadaan); PA `findingStatus` wajib + `VAL-95`/`VAL-100`. [Laporan](../task/report/backend/BE-LAB-125.md) |
| **Gelombang** | `MVP-21c` |
| **Outcome** | `LabResultContentCodec`: `CaptureCurrent` (PK nilai angka **atau** pilihan + kualifier; MB temuan + seluruh isolat dan kepekaannya; PA seluruh isian + tingkat temuan + kondisi kritis) menjadi `LabResultContent` JSON skema 1; `AreEqual` (`VAL-210`); `Validate` memakai aturan simpan hasil disiplinnya (`VAL-209`); `ApplyAsync` mengganti kolom hasil lewat jalur simpan yang ada (`LabExaminationService`, `LabMicrobiologyResultService.ReplaceIsolatesAsync`, `LabPathologyReportService`) **tanpa** menyentuh fakta isi pertama, validasi, rilis, `ResultValueBoundId`, status, dan tagihan |
| **Requirement/decision** | `FR-26.2` (bentuk isi), `FR-26.4` (penerapan); `LAB-DEC-340`; 38.10 butir 4, 6, 7, 11, 14; `ARCH-GAP-LAB-39`, `43` |
| **Kontrak** | `r55` 50.3; `VAL-209`, `VAL-210`; `INV-108` |
| **Kemampuan dipakai ulang** | Aturan simpan PK (batas angka, pilihan batas nilai yang sama), MB (`VAL-83`..`91`, `VAL-120`), PA (`VAL-92`..`102`, `VAL-201`); `ReplaceIsolatesAsync` |
| **Dependency** | `BE-LAB-122` |
| **Acceptance criteria** | `AC-425` (isi lengkap, fakta rilis tidak berubah) |
| **Verifikasi** | Harness per disiplin: potret → JSON → baca ulang identik; isi sama → `AreEqual` benar (urutan isolat/isian tidak memengaruhi); isi tak sah per aturan simpan → rincian `VAL-209`; `ApplyAsync` lalu baca: kolom hasil berganti, `ResultEnteredAt`/`ValidatedAt`/`ReleasedAt` beserta pelakunya, pengecualian rilis, `ResultValueBoundId`, `ExaminationStatus` **tetap**; skema JSON tidak memuat ruas di luar 50.3 |
| **Kontrol negatif** | Mutasi `ApplyAsync` yang menimpa `ReleasedAt` (kontrol wajib 38.12) dan mutasi `AreEqual` yang peka urutan isolat wajib tertangkap |
| **Risiko** | **Tinggi** — jalur simpan yang dipakai ulang punya penjaga *sudah dirilis*; `ApplyAsync` harus melewatinya **tanpa** melemahkan penjaga itu bagi jalur simpan biasa (`INV-101`) |
| **DoD** | Laporan `BE-LAB-125.md` |

### 6ba.5 `BE-LAB-126` — Ajukan, tarik, daftar *Koreksi Menunggu*, rincian, riwayat per order, dan ruas `correction`

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** (2026-12-18) — `LabResultCorrectionService` (`SubmitAsync`, `WithdrawAsync`, `ReadQueueAsync`, `ReadDetailAsync`, `ReadByOrderAsync`, ringkasan per pemeriksaan/laporan) + `LabResultCorrectionController` (`filters/metadata`, `GET /`, `GET /{id}`, `GET /by-order/{labOrderId}`, `POST /` `201`, `POST /{id}/withdraw`); ruas `correction` pada `result-form`, `result-sheet` per order, hasil MB, dan laporan PA. Urutan 38.5 *Ajukan* 1–11 dengan disiplin dari sasaran; balapan → index unik → `409` `VAL-207`; tarik `VAL-214`/`216`/`217`; daftar bawaan `Submitted` paling lama di atas, tanpa nilai dan tanpa kolom sensitif; `allowedActions` (PA tanpa swa-setuju). Harness 29/29; mutasi disiplin-dari-body (2 gagal) dan daftar memuat `ProposedContentSnapshot` (2 gagal), dipulihkan identik, uji ulang 29/29; regresi S117 29, S118 24, S119 32, S120 18, S4e 19, S124 30, S125 24 lulus. Delta: `resultVersion` pada `LabResultCorrectionSummary`, `disciplineName` pada daftar, pesan `VAL-211` dari resolver, `VAL-222` berpesan per sebab. Swagger/HTTP devYoga belum dijalankan. [Laporan](../task/report/backend/BE-LAB-126.md) |
| **Gelombang** | `MVP-21c` |
| **Outcome** | `LabResultCorrectionService` (`SubmitAsync`, `WithdrawAsync`, `ReadQueueAsync`, rincian, `ReadByOrderAsync`) + `LabResultCorrectionController`: `filters/metadata` (termasuk `reasonOptions[]` dan `exceptionReasonOptions[]`), `GET /`, `GET /{id}`, `GET /by-order/{labOrderId}`, `POST /`, `POST /{id}/withdraw`. Respons hasil PK/MB/PA membawa `correction` (`LabResultCorrectionSummary`: `currentVersionNumber`, `isCorrected`, `lastRevisedAt?`, `openCorrectionId?`, `canSubmit`, `submitBlockedReason?`). Rincian membawa `allowedActions` |
| **Requirement/decision** | `FR-26.2`, `FR-26.11` (bagian backend), `FR-26.13`; `LAB-DEC-340`, `345`, `178`, `179`, `082`; 38.10 butir 8, 10, 12 |
| **Kontrak** | `r55` 50.2 (enam dari delapan endpoint), 50.4, 50.6 baris pertama; `VAL-205`..`211`, `VAL-214`, `VAL-216`, `VAL-217`, `VAL-222`; urutan pemeriksaan 38.5 *Ajukan* langkah 1–11 |
| **Kemampuan dipakai ulang** | `LabClinicalPrivilegeResolver` (`LAB-VAL-*`, gagal baca → `503`); `LabResultCorrectionReason`; pola daftar berhalaman `LabCriticalEventService` |
| **Dependency** | `BE-LAB-124`, `BE-LAB-125` |
| **Acceptance criteria** | `AC-425`, `AC-427` (penolakan saat nonaktif), `AC-421` (daftar), `AC-424` |
| **Verifikasi** | Harness seluruh urutan 38.5 *Ajukan*: disiplin nonaktif `409` `VAL-205` + nol baris; belum dirilis `409` `VAL-206`; tanpa `LAB-VAL-*` `403` `VAL-211`; resolver gagal `503`; alasan `RequiresNote` tanpa catatan `422`; token basi `409` `VAL-217`; isi sama `422` `VAL-210`; pengajuan kedua `409` `VAL-207` termasuk balapan lewat `23505`. Tarik: bukan pengaju `403` `VAL-216`, sudah diputus `409` `VAL-214`. Daftar: tanpa nilai dan tanpa kolom sensitif (38.11), bawaan `Submitted` paling lama di atas, `VAL-222`; kueri per rentang `DecidedAt` + disiplin memuat seluruh isian `LAB-DEC-348` (`T-S6-21`). `canSubmit` palsu dengan alasan berhuruf untuk tiap sebab. Log audit tanpa nilai (`T-S6-20` bagian ajukan) |
| **Kontrol negatif** | Mutasi yang membaca disiplin dari body (bukan dari sasaran), dan mutasi daftar yang memuat `ProposedContentSnapshot`, wajib tertangkap |
| **Risiko** | Sedang — kolom sensitif; respons `403`/`409` tidak boleh membocorkan isi hasil |
| **DoD** | Laporan `BE-LAB-126.md` |

### 6ba.6 `BE-LAB-127` — Setujui dan tolak: versi hasil, isi diganti, rangkap PK/MB, PA dua orang

| Butir | Isi |
|---|---|
| **Status** | **Siap dikerjakan** (2026-12-18 — `BE-LAB-123`, `BE-LAB-126` ✅) |
| **Gelombang** | `MVP-21d` |
| **Outcome** | `ApproveAsync`/`RejectAsync` + `POST /{id}/approve`, `POST /{id}/reject`. Persetujuan dalam **satu** `SaveChangesAsync`: versi 1 disalin dari kolom hasil bila belum ada (`Origin = FirstRelease`, `EffectiveAt = ReleasedAt`), versi berlaku → `Superseded`, `LabResultContentCodec.ApplyAsync`, versi baru `Current`, token `Version` pemeriksaan PA order ikut naik (`INV-115`), `LabTransitionHistory` `CorrectResult` per pemeriksaan sasaran, pengajuan `Approved` + `ResultingVersionNumber`. Isi usulan disahkan ulang terhadap data induk saat ini (38.10 butir 11). Penolakan beralasan; pengaju tidak dapat menolak usulannya sendiri |
| **Requirement/decision** | `FR-26.3`, `FR-26.4`; `LAB-DEC-346`, `349`; 38.10 butir 1, 8, 11, 12 |
| **Kontrak** | `r55` 50.2 (dua endpoint sisanya), 50.4; `VAL-205`, `VAL-209`, `VAL-212`..`VAL-215`, `VAL-216` (tolak), `VAL-217`; `LAB-STATE-v1` `r16` bagian 18; urutan 38.5 *Setujui* langkah 1–8, 10, 13–16 dan *Tolak* |
| **Kemampuan dipakai ulang** | `LabFourEyesExceptionPolicy` (`BE-LAB-123`); `LabClinicalPrivilegeResolver` (`LAB-REL-*`); pola riwayat transisi rilis laporan `S4e` |
| **Dependency** | `BE-LAB-123`, `BE-LAB-126` |
| **Acceptance criteria** | `AC-421`, `AC-422`, `AC-425` |
| **Verifikasi** | Harness per disiplin: orang kedua menyetujui → versi 2 berlaku, versi 1 tersalin utuh dan *Digantikan*, `ReleasedAt` tetap (`T-S6-07`); koreksi kedua → versi 3, tetap satu `Current` (`TegakkanKunciUnikAsync`); PK/MB rangkap tanpa alasan `422` `VAL-213`, dengan alasan `200` `isSelfApproval` (`T-S6-11`); PA rangkap `409` `VAL-213` (`T-S6-12`); tanpa `LAB-REL-*` `403` `VAL-212` (`T-S6-13`); disiplin dinonaktifkan sesudah pengajuan → setujui `409` `VAL-205`, tolak/tarik tetap boleh; data induk dinonaktifkan selama menunggu → `422` `VAL-209`; tolak tanpa alasan `422` `VAL-215`, oleh pengaju `409` `VAL-216` (`T-S6-14`); MB isolat diganti utuh dan PA isian + tingkat temuan (`T-S6-17`) |
| **Kontrol negatif** | Mutasi rangkap PA yang diterima (kontrol wajib 38.12) dan mutasi yang tidak menyalin versi 1 sebelum mengganti kolom hasil wajib tertangkap |
| **Risiko** | **Tinggi** — keselamatan pasien; persetujuan mengubah hasil yang sudah dibaca dokter. **Sampai `BE-LAB-128` selesai, tidak ada disiplin yang boleh diaktifkan** (penilaian kritis belum menyertai persetujuan) |
| **DoD** | Laporan `BE-LAB-127.md` |

### 6ba.7 `BE-LAB-128` — Kritis pada versi koreksi: penanda, kejadian per versi, *digantikan koreksi*, satu pengertian *aktif*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-127` |
| **Gelombang** | `MVP-21d` |
| **Outcome** | Di dalam transaksi persetujuan: `LabCriticalFlagEvaluator.EvaluateForCorrection(content, now)` menulis penanda pada kolom hasil **dan** versi baru; kejadian aktif sumber itu → `SupersededAt` + `SupersededByCorrectionRequestId`, percobaannya `Pending`/`Failed` → `Superseded`; versi baru kritis → `LabCriticalEventOpener.OpenForCorrectionAsync(sumber, versi, now)` dengan setelan berlaku pada `now`; tidak kritis → satu `LabResultCorrectionNotificationAttempt` *Pending* per penerima unik (`NoAccount` bernama tersalin). `LabCriticalEventActivity` (`ReadBackReport == null && SupersededAt == null`) dipakai di **seluruh** pembaca: `LabCriticalEventReader` (versi berlaku, bukan tertua), daftar pantau `Unresolved` dan ringkasan, penjaga penyelesaian `CriticalEventUnreported`, eskalasi dan kirim di `LabCriticalNotificationDispatcher`. Laporan baca ulang atas kejadian digantikan `409` `VAL-218`; keadaan respons `SupersededByCorrection` |
| **Requirement/decision** | `FR-26.5`, `FR-26.6` (penulisan percobaan); `LAB-DEC-342`, `343`, `338`; 38.10 butir 15 |
| **Kontrak** | `r55` 50.6 baris kejadian kritis dan `read-back-report`; `VAL-218`; `LAB-STATE-v1` `r16` bagian 18 (kejadian); `LAB-INT-v1` `r10` 14 (`INT-12`); urutan 38.5 *Setujui* langkah 9, 11, 12 |
| **Kemampuan dipakai ulang** | `LabCriticalFlagEvaluator`, `LabCriticalEventOpener`, `LabCriticalRecipientResolver` (dokter pemesan `LAB-DEC-338`, DPJP `INT-13`), `LabCriticalSlaService.GetInForceAsync` |
| **Dependency** | `BE-LAB-127` |
| **Acceptance criteria** | `AC-418`, `AC-419` (penulisan), `AC-404` (rilis ulang versi 1 tetap nol kejadian kedua) |
| **Verifikasi** | Harness: koreksi kritis → normal dengan kejadian belum dilaporkan → *digantikan*, order tidak lagi tertahan, satu percobaan lonceng *Pending* per penerima (`T-S6-08`); normal → kritis → kejadian baru versi 2, jam batas waktu mulai saat persetujuan (`T-S6-09`); kritis → kritis → kejadian versi 1 digantikan dan kejadian versi 2 dibuka; kejadian tuntas tidak disentuh; laporan atas kejadian digantikan `409` `VAL-218` (`T-S6-10`); daftar pantau `Unresolved` dan hitungan mengecualikannya; eskalasi tidak berjalan atas kejadian digantikan; rilis ulang versi 1 tetap satu kejadian (`T-S6-22`); penanda versi koreksi memakai aturan yang berlaku **saat persetujuan**, sedangkan penjaga *tidak menilai sesudah rilis* tetap berlaku bagi jalur simpan biasa (`INV-101`). Regresi harness `BE-LAB-117`..`120` |
| **Kontrol negatif** | Mutasi pembaca kejadian yang lupa `SupersededAt` (kontrol wajib 38.12) — diuji pada **tiap** pembaca: penjaga order, daftar pantau, dispatcher eskalasi |
| **Risiko** | **Tinggi** — keselamatan pasien (`INV-110`); kejadian lama yang tetap menahan order, atau versi kritis tanpa kejadian, tidak boleh terjadi walau sesaat |
| **DoD** | Laporan `BE-LAB-128.md` |

### 6ba.8 `BE-LAB-129` — Pekerja latar langkah ke-4: lonceng koreksi tidak kritis

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-128` |
| **Gelombang** | `MVP-21e` |
| **Outcome** | `LabCriticalNotificationDispatcher.SendCorrectionDueAsync` dipanggil `LabCriticalEventWorker` pada putaran 1 menit yang sama: ≤ 50 percobaan *Pending*/*Failed* jatuh tempo, `FOR UPDATE SKIP LOCKED`, satu `HrdNotificationRequest` per percobaan (`DedupKey = LAB-CORR:{id}`, kategori `LAB_CORRECTION`, prioritas `Normal`, judul dan isi 38.10 butir 9 tanpa nilai, tautan sama dengan `S5`), kirim ulang 1/2/4/8 menit lalu `GaveUp` |
| **Requirement/decision** | `FR-26.6`; `LAB-DEC-343`; 38.10 butir 9 |
| **Kontrak** | `LAB-INT-v1` `r10` 14 (`INT-12`); `LAB-STATE-v1` `r16` bagian 18 (percobaan) |
| **Kemampuan dipakai ulang** | `LabCriticalEventWorker`, pola `SendDueAsync` `S5`, `IHrdNotificationService` (di luar transaksi Lab) |
| **Dependency** | `BE-LAB-128` |
| **Acceptance criteria** | `AC-419` |
| **Verifikasi** | Harness jam tiruan + `IHrdNotificationService` tiruan gagal dua kali: *Failed* → *Sent*; lima gagal → *GaveUp*; `DedupKey` sama pada panggilan ulang; dua putaran bersamaan tidak menggandakan; isi tanpa nilai, nama pasien, nama pemeriksaan (`T-S6-20` bagian lonceng). HTTP devYoga dengan pekerja hidup (`Runtime__Role=All`) sesudah migration diterapkan |
| **Kontrol negatif** | Mutasi yang memasukkan nilai hasil ke isi lonceng, dan mutasi tanpa batas lima percobaan, wajib tertangkap |
| **Risiko** | Sedang — pemberitahuan senyap; lonceng terbaca dokter tetap `LAB-COORD-026` (`POST-MVP`) |
| **DoD** | Laporan `BE-LAB-129.md` |

### 6ba.9 `BE-LAB-130` — Penjaga penyelesaian dan gerbang penyerahan `CorrectionPending`

| Butir | Isi |
|---|---|
| **Status** | **Siap dikerjakan** (2026-12-18 — `BE-LAB-126` ✅) |
| **Gelombang** | `MVP-21e` |
| **Outcome** | `LabOrderService.ReadCompletionBlockersAsync` + butir `kind = CorrectionPending` per pengajuan *Submitted* pesanan itu (`VAL-220`); `LabPatientDeliveryGate` urutan baru `DisciplineNotSupported` → `OrderNotCompleted` → **`CorrectionPending`** (pesan menyebut nama pemeriksaan) → `DocumentNotReady` (juga bila `IssuedAt` versi dokumen berlaku < `DecidedAt` koreksi disetujui terakhir pada pesanan) → `DeliveryNotActivated` → `Sensitive*`; satu rumus bagi ringkasan, daftar pantau, cetak, unduh, salinan bersandi, catat kirim, persetujuan sensitif |
| **Requirement/decision** | `FR-26.7`, `FR-26.8`; `LAB-DEC-341`, `344`, `353`; 38.10 butir 5, 13 |
| **Kontrak** | `r55` 50.6 baris `complete` dan `lab-patient-results`; `VAL-220`, `VAL-221`; `INV-109` |
| **Kemampuan dipakai ulang** | Penjaga order `S5` (`CriticalEventUnreported`), `LabPatientDeliveryGate` |
| **Dependency** | `BE-LAB-126` (pengajuan); bagian `DocumentNotReady` sesudah koreksi diuji ulang bersama `BE-LAB-131` |
| **Acceptance criteria** | `AC-417`, `AC-420`, `AC-430` |
| **Verifikasi** | Harness: pengajuan terbuka → `complete` `409` butir `CorrectionPending` bersama butir lain (`T-S6-06`); order *Selesai* dengan pengajuan terbuka tetap *Selesai*; cetak dokumen order lewat pemeriksaan **lain** di order yang sama `409` `CorrectionPending` menyebut nama pemeriksaan yang dikoreksi (`T-S6-05`); ditarik/ditolak → penahanan lepas tanpa versi baru (`T-S6-14`); setiap tindakan penyerahan memakai rumus yang sama |
| **Kontrol negatif** | Mutasi gerbang yang mengabaikan pengajuan terbuka (kontrol wajib 38.12) dan mutasi yang hanya menahan pemeriksaan sasaran (bukan seluruh order, `LAB-DEC-353`) wajib tertangkap |
| **Risiko** | **Tinggi** — penyerahan dokumen lama yang sedang dikoreksi kepada pasien |
| **DoD** | Laporan `BE-LAB-130.md` |

### 6ba.10 `BE-LAB-131` — Dokumen pasien versi berikutnya dan isi PDF *Hasil revisi*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-127`, `BE-LAB-130` |
| **Gelombang** | `MVP-21e` |
| **Outcome** | `LabPatientResultDocumentService.EnsureIssuedAsync` menerbitkan versi n+1 (bukan tetap `1`) bila koreksi disetujui sesudah versi berlaku terbit: versi lama `Superseded` + `TokenRevokedAt` dalam satu simpan, `LabResultCorrectionRequestId` terisi; dipanggil sesudah persetujuan tersimpan bila order *Selesai* dan dokumen sudah ada (galat ditelan dan dicatat, gerbang tetap `DocumentNotReady`). `LabPatientResultContentReader`: per hasil versi ≥ 2 → *Hasil revisi* + tanggal-jam `EffectiveAt`; kepala dokumen *Menggantikan dokumen {nomor}* bila ada versi sebelumnya; ringkasan `supersededDocumentNumber?`; nilai lama tidak dicetak |
| **Requirement/decision** | `FR-26.9`; `LAB-DEC-347`, `351`; `INV-112`, `INV-113` |
| **Kontrak** | `r55` 50.6 baris PDF dan ringkasan; `VAL-221` |
| **Kemampuan dipakai ulang** | Jalur terbit, gerbang, dan PDF `S17-1` (`BE-LAB-105`, `106`), kirim ulang *Perlu kirim ulang* (`BE-LAB-41`) |
| **Dependency** | `BE-LAB-127`, `BE-LAB-130` |
| **Acceptance criteria** | `AC-423`, `AC-428` |
| **Verifikasi** | Harness: order *Selesai* yang dokumennya sudah dikirim → dikoreksi → versi dokumen 2, token versi 1 dicabut, *Perlu kirim ulang*, PDF memuat *Hasil revisi* + *Menggantikan* (PdfPig) (`T-S6-15`); order belum *Selesai* dikoreksi lalu diselesaikan → dokumen versi 1 bertanda *Hasil revisi* **tanpa** *Menggantikan* (`T-S6-16`); `EnsureIssuedAsync` gagal → gerbang `DocumentNotReady`, tidak pernah menyerahkan versi lama; panggilan ulang idempoten |
| **Kontrol negatif** | Mutasi yang tetap memakai nomor versi `1`, dan mutasi yang mencetak nilai lama, wajib tertangkap |
| **Risiko** | Sedang — PDF terkunci (`questpdf-encrypt-tidak-kunci-ubah`: job qpdf `modify: none` tetap dipakai) |
| **DoD** | Laporan `BE-LAB-131.md` |

### 6ba.11 `BE-LAB-132` — Pembaca rekam medis: `IsCorrected` dan isi versi berlaku

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-127` |
| **Gelombang** | `MVP-21e` |
| **Outcome** | `LabMedicalRecordDocumentSource`: `IsCorrected = true` bila versi berlaku ≥ 2 (empat tempat `LaboratoryResult`/`PathologyAnatomyResult`); isi tetap dibaca dari kolom hasil (= versi berlaku); keutuhan rekam medis tidak didaftarkan ulang per versi (`INV-114`). Riwayat versi di berkas pasien **tidak** dikerjakan (`FR-26.15`, `RM-DEC`) |
| **Requirement/decision** | `FR-26.10`; `LAB-DEC-349`; 38.10 butir 16 |
| **Kontrak** | `r55` 50.6 baris rekam medis; `LAB-INT-v1` `r10` 14 (`INT-08`, sisi Lab) |
| **Kemampuan dipakai ulang** | `LabMedicalRecordDocumentSource` (`BE-LAB-111`) |
| **Dependency** | `BE-LAB-127` |
| **Acceptance criteria** | `AC-426` bagian Lab |
| **Verifikasi** | Harness: sebelum koreksi `IsCorrected = false`; sesudah → `true` + nilai versi berlaku (`T-S6-19`); hasil yang tidak pernah dikoreksi tetap `false` tanpa baris versi; uji rekam medis yang ada tetap lulus |
| **Kontrol negatif** | Mutasi `IsCorrected` yang dihitung dari keberadaan pengajuan (bukan versi berlaku ≥ 2) wajib tertangkap |
| **Risiko** | Rendah pada kode; **go-live menunggu `RM-DEC`** (`LAB-COORD-027`, `INV-114`) — task ini boleh selesai, aktivasi tidak |
| **DoD** | Laporan `BE-LAB-132.md` |

### 6ba.12 `BE-LAB-133` — Kartu Beranda *Koreksi menunggu persetujuan*

| Butir | Isi |
|---|---|
| **Status** | **Siap dikerjakan** (2026-12-18 — `BE-LAB-126` ✅) |
| **Gelombang** | `MVP-21e` |
| **Outcome** | `LabDashboardService` + `awaitingCorrection { status, count?, disciplines[] }` pada `GET lab-orders/dashboard/today`: kode `LAB-REL-*` pengguna berlaku hari ini → nol kode `NoReleaseAuthority` + `count = null`; gagal baca `Unavailable` + `count = null`; selain itu `Available` + jumlah pengajuan *Submitted* pada disiplin itu. `awaitingValidationCount` tidak berubah |
| **Requirement/decision** | `FR-26.11` (kartu); `LAB-DEC-352`; 38.10 butir 10 |
| **Kontrak** | `r55` 50.6 baris `dashboard/today` |
| **Kemampuan dipakai ulang** | `LabClinicalPrivilegeResolver`, `LabResultCorrectionService.CountAwaitingForUserAsync` |
| **Dependency** | `BE-LAB-126` |
| **Acceptance criteria** | `AC-429` |
| **Verifikasi** | Harness: pemegang `LAB-REL-PK` saja → hitungan PK saja; tanpa kode rilis → `NoReleaseAuthority`; resolver melempar → `Unavailable` (bukan `0`) (`T-S6-18`) |
| **Kontrol negatif** | Mutasi yang menghitung seluruh disiplin tanpa saring kode, dan mutasi yang memberi `0` saat gagal baca, wajib tertangkap |
| **Risiko** | Rendah |
| **DoD** | Laporan `BE-LAB-133.md` |

### 6ba.13 Langkah rilis `MVP-21g` — bukan task bernomor

1. Izin pembuatan dan penerapan migration `AddLabResultCorrection` (pemilik modul, dua konfirmasi) — bagian dari
   `BE-LAB-122`.
2. Role Access: periksa hasil seeder `LabResultCorrection : Read/Submit/Approve` dan `LabResultCorrectionSetting :
   Read/Update` per jabatan; tambahkan lewat Role Access bila perlu (POST menimpa set utuh — baca lalu kirim ulang,
   `izin-lab-per-departemen-posisi`).
3. `RM-DEC` pemilik modul Rekam Medis atas koreksi sebagai versi, `IsCorrected`, riwayat versi, penolakan addendum
   (`LAB-COORD-027`) — **menahan go-live seluruh disiplin** (`INV-114`).
4. `LAB-OPEN-061` — isi daftar alasan koreksi, termasuk nasib `SAMPEL-TERTUKAR` (wilayah `S6-2`, 38.8).
5. Penunjukan kedua `LAB-REL-PK` dan `LAB-REL-MB` (sekarang satu pemegang tiap disiplin, `CAP-P43-05`) — dibutuhkan UAT
   dua orang (`T-S6-07`) dan pemakaian harian tanpa rangkap.
6. Aktivasi **PA lebih dulu** (`LAB-DEC-350`) lewat layar `F24-7` oleh Kepala Instalasi; **PK/MB** hanya sesudah
   `LAB-SIGN-002` diteken (`DR-LAB-001`, `DR-LAB-002`) dan rujukannya dicatat pada baris aktivasi.
7. `runBackgroundJobs` hidup di lingkungan tujuan (lonceng koreksi).
8. UAT `T-S6-01`..`T-S6-23` dengan akun asli, dua pemegang kode rilis, pekerja hidup.
9. **`POST-MVP`** — riwayat versi di layar Rekam Medis (`FR-26.15`, `RM-DEC`); laporan jumlah dan alasan koreksi
   (`LAB-DEC-348`, keputusan baru); lonceng terbaca dokter (`LAB-COORD-026`).
