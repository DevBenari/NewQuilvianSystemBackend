# Laporan Perubahan Frontend — `FE-LAB-60`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-60` |
| Judul | Setelan Disiplin: aktivasi penyerahan hasil dan daftar pemeriksaan sensitif |
| Slice | `S17` penyerahan hasil kepada pasien — gelombang `MVP-17d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-17`* — `FE-LAB-60` |
| Trace | `FR-22.10`, `FR-22.11`, `FR-22.14`; `LAB-DEC-294`..`296`; F-1 (a) |
| Contract version | `LAB-API-v1` **`r51`** 46.3 — **`approved` 2026-11-27**; `LAB-PERM-v1` rev 19 (`LabPatientDeliverySetting : Read/Update`); `VAL-178`, `VAL-179` |
| Wewenang UI | `DEV_DISCRETION`: letak bagian di bawah tabel disiplin, kartu per disiplin, warna lencana, teks bantuan. **Bukan** `DEV_DISCRETION` (dipatuhi): izin tersendiri, aktivasi beralasan, centang daftar sensitif saat mengaktifkan, *Aktifkan* nonaktif beralasan bila alamat verifikasi QR kosong, cabut beralasan |
| Dependency | Kontrak `r51` (approved). Backend `BE-LAB-104` ✅ selesai pada kode; migration belum diterapkan ke devYoga (langkah rilis `MVP-17e` no. 1) |
| Klasifikasi | `MEDIUM` — repository 0, berkas diperiksa ±20, berkas diubah 2 + 5 baru, logika 1 (aturan murni), kontrak API 1 (lima panggilan baru), database 0, keamanan 1 (izin tersendiri), UI 1 (satu bagian) |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` — bagian baru pada halaman Setelan Disiplin, service, aturan, hook, gaya, uji; laporan, roadmap, dan traceability modul. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`) + working tree |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`) + working tree `BE-LAB-104`..`107`, `BE-LAB-41` |
| Tanggal | 2026-12-01 |
| Status | ✅ **Selesai pada kode** — lint bersih, uji unit baru 12/12, **e2e 8/8** terhadap API tiruan `r51` 46.3 (tiga run berturut lulus). Verifikasi peramban dengan data asli **belum** — menunggu langkah rilis `MVP-17e` no. 1 dan 3 |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti |
| --- | --- |
| Halaman *Setelan Disiplin* hanya memuat tabel tiga disiplin (sebutan konsultan, bentuk nomor cetak) dan disimpan lewat `PUT lab-discipline-settings` | `master-data-lab-discipline-setting-view.jsx` |
| Belum ada service, konstanta alamat, atau layar untuk `lab-patient-delivery-settings` | `laboratory-constants.jsx`, `lib/services/health-services/laboratory-management/` |
| Backend `BE-LAB-104` menyediakan lima endpoint 46.3 yang dijaga `LabPatientDeliverySetting`, bentuk DTO = sumber API tiruan | `LabPatientDeliverySettingController.cs`, `LabPatientResultDtos.cs`; [`BE-LAB-104.md`](../backend/BE-LAB-104.md) |
| Komponen yang dipakai ulang: `ConfirmModal` (alasan wajib menonaktifkan tombol), `ResourceFilterSelect` (cari sisi server), `ToastStack`, `usePermission`, `formatRescheduleTime` (format WIB) | Pola `FE-LAB-57`/`58` |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** Kepala Instalasi Laboratorium (pemegang `LabPatientDeliverySetting : Read`/`Update`).

1. Kepala Instalasi membuka **Data Master → Pengaturan Disiplin Laboratorium**. Di bawah tabel disiplin kini ada
   bagian **Penyerahan hasil ke pasien** dengan dua kartu: *Patologi Klinik* dan *Mikrobiologi*. Setiap kartu
   menampilkan lencana *Aktif*/*Nonaktif* dan perubahan terakhir (waktu WIB, pelaku, alasan) atau *Belum pernah
   diaktifkan*.
2. **Mengaktifkan:** menekan **Aktifkan** membuka dialog. Kepala Instalasi menulis alasan dan mencentang *Daftar
   pemeriksaan sensitif sudah ditetapkan (n pemeriksaan)*. Tombol **Aktifkan** di dialog baru aktif bila keduanya
   terisi. Sesudah tersimpan, toast *Penyerahan Diaktifkan* muncul dan keadaan serta riwayat dimuat ulang.
3. **Menonaktifkan:** **Nonaktifkan** membuka dialog dengan alasan wajib, tanpa centang.
4. **Riwayat:** **Lihat Riwayat** memuat jejak aktivasi disiplin itu saat dibuka (bukan saat halaman dimuat).
5. **Pemeriksaan sensitif:** memilih jenis pemeriksaan dari katalog Lab (cari nama/kode), menulis catatan opsional,
   lalu **Tandai Sensitif**. Tiap baris daftar punya **Cabut** yang meminta alasan.

**Jalur tidak normal.**

| Keadaan | Yang terjadi |
| --- | --- |
| Alamat verifikasi QR belum dikonfigurasi (`verificationBaseUrlConfigured = false`) | **Aktifkan** tampil **nonaktif** dengan keterangan *Alamat verifikasi QR belum dikonfigurasi; hubungi admin platform.* — *Nonaktifkan* tetap bisa |
| Pemegang `Read` tanpa `Update` | Keadaan, daftar sensitif, dan riwayat tampil; tombol Aktifkan/Nonaktifkan/Tandai Sensitif/Cabut **tersembunyi** |
| Pemegang `LabDisciplineSetting` tanpa `LabPatientDeliverySetting : Read` | Bagian **tidak tampil sama sekali**; tabel disiplin tetap seperti biasa. Bila daftar izin belum termuat dan backend menjawab `403`, bagian juga disembunyikan |
| Server menolak (mis. `409` `NoChange` *Penyerahan Patologi Klinik sudah aktif.*) | Pesan server ditampilkan **apa adanya** di dialog; `409` memuat ulang keadaan karena server berbeda dari layar |
| Pemeriksaan yang sudah ada di daftar sensitif dipilih lagi | Ditolak di layar (*Pemeriksaan ini sudah ada di daftar sensitif.*), tidak dikirim |
| Patologi Anatomi | Tidak punya kartu (`LAB-DEC-288`) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Roadmap `FE-LAB-60`; kontrak `r51` 46.3; `LabPatientDeliverySettingController.cs`, `LabPatientDeliverySettingService.cs`,
`LabPatientResultDtos.cs`; halaman dan view Setelan Disiplin; `use-master-data-lab-discipline-setting.jsx`;
`laboratory-constants.jsx`; `lab-reschedule-dialog.jsx`, `lab-reschedule-rules.js`, `use-lab-order-detail.jsx`;
`confirm-modal.jsx`, `filter-select.jsx`, `resource-filter-select.jsx`, `use-select-resource.jsx`,
`base-form-control.jsx`, `base-text-field.jsx`, `base-button.jsx`, `use-permission.jsx`; spec `lab-reschedule-order-detail`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/laboratory-management/laboratory-constants.jsx` | `LABORATORY_API.labPatientDeliverySettings`, `labCatalogExaminations` |
| `src/lib/services/health-services/laboratory-management/lab-patient-delivery-setting.service.js` | **Baru** — lima panggilan 46.3: `GET /`, `PUT /{discipline}/activation`, `GET /{discipline}/activation-history`, `POST /sensitive-procedures`, `DELETE /sensitive-procedures/{id}` (alasan sebagai body) |
| `src/lib/hooks/health-services/laboratory-management/lab-patient-delivery-setting-rules.js` | **Baru** — aturan murni: normalisasi (disiplin tak dikirim = nonaktif, `INV-80`), tombol aktivasi (`VAL-178`), validasi dan payload aktivasi (`sensitiveListConfirmed` hanya `true` saat mengaktifkan), payload tambah/cabut (`VAL-179`), penolakan server apa adanya, sumber pemilih katalog |
| `src/lib/hooks/health-services/laboratory-management/use-lab-patient-delivery-setting.jsx` | **Baru** — pengendali: izin `Read`/`Update`, muat, riwayat saat dibuka, dialog aktivasi, tambah, cabut, toast |
| `src/components/view/health-services/laboratory-management/master-data/lab-discipline-setting/lab-patient-delivery-setting-section.jsx` | **Baru** — bagian *Penyerahan hasil ke pasien* |
| `src/components/view/health-services/laboratory-management/master-data/lab-discipline-setting/master-data-lab-discipline-setting-view.jsx` | Memasang bagian di bawah tabel disiplin (+9 baris). Simpan setelan disiplin tidak berubah |
| `src/style/health-services/laboratory-management/master-data/lab-patient-delivery-setting.module.css` | **Baru** — tata letak kartu dan daftar |
| `tests/unit/lab-patient-delivery-setting-rules.test.mjs` | **Baru** — 12 uji |
| `tests/e2e/lab-patient-delivery-setting.spec.mjs` | **Baru** — 8 skenario terhadap API tiruan berkeadaan |

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → service`; aturan bisnis layar di modul murni yang diuji unit. Aktivasi disimpan sebagai peristiwa
tersendiri lewat `lab-patient-delivery-settings` dan **tidak** ikut `PUT lab-discipline-settings` (jebakan (a)). Izin
dibaca dari `LabPatientDeliverySetting`, bukan `LabDisciplineSetting` (jebakan (b)). Nol thunk/slice Redux baru —
keadaan bagian lokal di hook, seperti dialog jadwal ulang `FE-LAB-57`/`58`.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Kartu menunggu data; tombol *Muat Ulang* tersedia |
| Kosong | *Belum pernah diaktifkan*; riwayat kosong *Belum ada riwayat aktivasi.*; daftar sensitif kosong dengan keterangan bahwa daftar kosong yang sengaja ditetapkan berarti tidak ada pemeriksaan sensitif |
| Gagal | Pesan server di bagian (muat) atau di dialog (simpan); toast sukses hanya sesudah server menerima |
| Tanpa hak akses | Tanpa `Read`: bagian tidak dirender. Tanpa `Update`: tombol ubah tersembunyi |

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Laboratory Management / Lab Patient Delivery Setting

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/laboratory-management/lab-patient-delivery-settings` | Keadaan PK/Mikro, daftar sensitif, `verificationBaseUrlConfigured` | `LabPatientDeliverySetting : Read` |
| `PUT` | `…/lab-patient-delivery-settings/{discipline}/activation` | Aktifkan/nonaktifkan beralasan `{ enabled, reason, sensitiveListConfirmed }` | `: Update` |
| `GET` | `…/lab-patient-delivery-settings/{discipline}/activation-history` | Riwayat aktivasi, dimuat saat dibuka | `: Read` |
| `POST` | `…/lab-patient-delivery-settings/sensitive-procedures` | Tandai sensitif `{ procedureId, note }` | `: Update` |
| `DELETE` | `…/lab-patient-delivery-settings/sensitive-procedures/{id}` | Cabut beralasan, body `{ reason }` | `: Update` |
| `GET` | `/v1/health-services/laboratory-management/lab-catalog/examinations` | Pemilih jenis pemeriksaan (cari sisi server) | Endpoint katalog yang ada |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 8 berkas task | 0 error, 0 peringatan | `PASS` | Keluaran eslint |
| Uji unit `lab-patient-delivery-setting-rules` | **12/12** — urutan dan default nonaktif; respons kosong; riwayat; tombol tersembunyi tanpa `Update`; *Aktifkan* nonaktif beralasan tanpa alamat QR; *Nonaktifkan* tak bergantung alamat; alasan wajib/maks 500/centang wajib saat mengaktifkan; payload; catatan kosong → `null`; sudah sensitif; pesan server apa adanya, `409` muat ulang; pemilih katalog bernilai `procedureId` | `PASS` | Keluaran uji |
| Uji unit seluruh frontend | 5.690 lulus, **158 gagal dari 5.848**. Daftar nama gagal **identik** dengan baseline 2026-12-01 (158 dari 5.836, sebelum task ini; `comm` atas baris `not ok`) — nol gagal baru; +12 = uji baru. Yang berbau Lab hanya `lab-menu-br137` lama | `PASS` / `EXISTING` | `unit-all.log`, `fail60.txt` |
| E2E `lab-patient-delivery-setting.spec.mjs` | **8/8**, tiga run berturut (21,7–27,0 dtk): (1) jebakan (b) — tanpa `Read` bagian tak ada, tabel disiplin tetap; (2) `Read` saja — keadaan, daftar, riwayat dimuat saat dibuka, nol tombol ubah; (3) `VAL-178` *Aktifkan* nonaktif beralasan; (4) mengaktifkan — Simpan nonaktif tanpa alasan/centang, payload tepat, keadaan & riwayat termuat ulang, **0** panggilan ke `lab-discipline-settings` (jebakan (a)); (5) menonaktifkan tanpa centang, `sensitiveListConfirmed = false`; (6) `409` `NoChange` apa adanya + muat ulang; (7) tambah dari katalog, payload, daftar termuat ulang, yang sudah ada ditolak di layar; (8) cabut — alasan wajib, `DELETE` berbody alasan, daftar termuat ulang | `PASS` | `e2e60b.log`, `e2e60c.log` |
| Pemeriksaan visual (bingkai trace Chromium) | Bagian di bawah tabel; dua kartu dengan lencana; dialog aktivasi dengan centang + alasan, tombol nonaktif sebelum dicentang; toast sukses; baris tambah sensitif sejajar | `PASS` | `vis/…/f75.jpeg`, `vis2/f75.jpeg` |
| `npm run build` | Tidak dijalankan — server dev 3710 sedang dipakai sesi lain dan backend 7184 hidup (aturan: matikan server sebelum build). Seluruh berkas dikompilasi Turbopack dev tanpa galat | `NOT RUN` | Log dev |
| `test-results/`, `playwright-report/` ter-track | Tidak berubah (`--output` ke scratchpad, `--reporter=line`) | `PASS` | — |

**Uji peramban dengan data asli: `BLOCKED`** — migration `AddLabPatientResultDelivery` belum diterapkan ke devYoga
(`MVP-17e` no. 1) dan *Kepala Instalasi* belum memegang `LabPatientDeliverySetting : Read/Update` (no. 3). Keduanya
butuh instruksi pemilik; tidak dijalankan.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-370` / `T-S17-10` sisi layar — aktivasi beralasan, centang saat mengaktifkan, `VAL-178` | Terpenuhi (API tiruan) | E2E 3–6, uji unit |
| `AC-371` sisi layar — bagian hanya bagi `Read`, tombol hanya bagi `Update` | Terpenuhi (API tiruan) | E2E 1–2 |
| `AC-372` sisi layar — riwayat aktivasi | Terpenuhi (API tiruan) | E2E 2, 4 |
| `T-S17-11` sisi layar — daftar sensitif tambah/cabut beralasan (`VAL-179`) | Terpenuhi (API tiruan) | E2E 7–8 |
| `T-S17-14` — `FR-22.14` bagian Setelan Disiplin | Sebagian — `FE-LAB-61`, `62` belum | — |
| Jebakan (a) menggabungkan simpan aktivasi dengan simpan disiplin | Terhindar | E2E 4: 0 panggilan non-GET ke `lab-discipline-settings` |
| Jebakan (b) bagian tampil bagi pemegang `LabDisciplineSetting` tanpa `Read` | Terhindar | E2E 1 |
| Peramban data asli dengan akun Kepala Instalasi | **Belum** | Menunggu `MVP-17e` no. 1 dan 3 |
| DoD — layar berjalan, uji unit dan e2e hijau, laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Selama migration belum diterapkan, endpoint 46.3 di devYoga belum ada — bagian akan menampilkan galat muat bagi pemegang izin, dan tidak tampil bagi selainnya. Saat ini belum ada jabatan yang memegang izin ini |
| Masalah yang diketahui | `NONE` dalam scope |
| Dependency backend | `BE-LAB-104` selesai pada kode; langkah rilis `MVP-17e` no. 1 (migration) dan no. 3 (Role Access Kepala Instalasi) sebelum verifikasi data asli |
| Perubahan sampingan | `NONE`. Perubahan SDM/self-service di working tree (`src/app/hr/*`, `src/components/view/hr/*`, `self-services/*`, menu) milik sesi lain — tidak disentuh |
| Interupsi dan temuan | Sesi pertama terhenti batas pemakaian saat e2e 0/8: halaman macet di *Memverifikasi sesi pengguna...*. Penyebab **lingkungan**, bukan kode: Next 16.2 memblokir chunk/HMR dev yang diminta dari origin `127.0.0.1` (log dev: *Blocked cross-origin… allowedDevOrigins*), sehingga halaman tak pernah hidrasi — spec `FE-LAB-58` yang sebelumnya lulus ikut gagal sebagai kontrol. Dengan `UAT_BASE_URL=http://localhost:3710` halaman hidup dan e2e menemukan **bug nyata**: isian catatan memakai `BaseTextField` versi react-hook-form (`base-text-field`, wajib `FormProvider`) sehingga seluruh halaman runtuh — diganti ke `BaseTextField` dari `base-form-control` (pola layar Lab). Pemeriksaan visual menemukan label mentah *sensitiveNote*; diberi `label: ""` |
| Status Git | Berkas task: ` M` `laboratory-constants.jsx`, `master-data-lab-discipline-setting-view.jsx`; `??` service, aturan, hook, section, CSS. Uji unit dan e2e baru di `tests/`. Tanpa stage/commit |
| Langkah berikutnya | `FE-LAB-61` (API tiruan, sejajar). Sesudah langkah rilis `MVP-17e` no. 1 dan 3: uji peramban dengan akun dr. Bima |
