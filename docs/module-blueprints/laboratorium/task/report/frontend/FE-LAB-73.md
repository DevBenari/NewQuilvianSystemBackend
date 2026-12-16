# Laporan Perubahan Frontend — `FE-LAB-73`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-73` |
| Judul | Halaman data induk *Setelan Batas Waktu Kritis* |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-73` |
| Trace | `FR-25.12`; `F23-6`; `LAB-DEC-327`, `LAB-DEC-329`, `LAB-DEC-335`, `LAB-DEC-339` |
| Contract version | `LAB-API-v1` **`r53`** 48.3 dan **`r54`** bagian 49; `VAL-190`, `VAL-198`, `VAL-199`, `VAL-33` |
| Dependency | `BE-LAB-115` (delapan endpoint setelan) dan `BE-LAB-121` (pilihan penerima) — keduanya *Selesai — batas verifikasi* di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9d5a242a5` + working tree (belum di-commit) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** — unit 10/10, E2E 7/7 API tiruan (dan 14/14 dengan dua ulangan), empat kontrol mutasi tertangkap, lint nol galat, build lulus; UAT layar devYoga 2026-12-14 dengan akun asli (pengusul dr. Nabila, penyetuju dr. Bima) lulus (bagian 5) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| **Baru** `lab-critical-sla-constants.jsx` | Konfigurasi endpoint/rute/izin, batas isian (`1..5` tingkat, menit `1..1440`, alasan 500), urutan disiplin PK/MB/PA, label status dan jenis perubahan, jenis penerima, salinan layar dan dialog Setujui/Tolak/Tarik |
| **Baru** `lab-critical-sla-utils.jsx` | Ringkasan per disiplin (selalu tiga kartu), teks tingkat (*Tingkat 2 · 15 menit (45 menit sejak rilis) — …*), teks keberlakuan (*Saat disetujui*/*Diminta mulai*/*Terjadwal mulai*/*Berlaku sejak*), formulir (isi awal dari versi berlaku, tambah/hapus tingkat dan penerima, tolak penerima ganda), `validateSlaForm` (`VAL-198` sisi layar + `VAL-190` dari utils batas nilai), `buildProposePayload` (nomor tingkat dari urutan; `Position` → `departmentId`+`positionId`, `User` → `userId`; pensiun → `levels: []`), alasan nonaktif Setujui/Tolak (`VAL-33`, tanpa izin) |
| **Baru** `master-data-lab-critical-sla-slice.jsx` + `store.jsx` (CRLF dipertahankan) | Thunk ringkasan, riwayat, ajukan, setujui/tolak (`decisionNote`), tarik; galat `{message, statusCode}` |
| **Baru** `use-master-data-lab-critical-sla.jsx` | Izin `LabCriticalSla : Update` (ajukan) dan `LabCriticalBound : Approve` (putuskan); `409` → toast + tutup formulir + muat ulang; `422` → pesan formulir; `403` → pesan akses; toast persetujuan terjadwal *Setelan baru terjadwal mulai …* |
| **Baru** `master-data-lab-critical-sla-view.jsx`, `lab-critical-sla-form.jsx` | Kartu per disiplin (berlaku, terjadwal, diajukan; *Tanpa batas waktu*); formulir tingkat dengan pemilih penerima Jabatan/Pengguna; riwayat versi dengan penyaring disiplin/status; dialog keputusan dengan catatan opsional; gerbang akses |
| **Baru** `lab-critical-sla.module.css` | Hanya token desain |
| **Baru** `app/…/master-data/lab-critical-sla/page.jsx`, `lab-critical-sla-client.jsx` | Rute `master-data/lab-critical-sla` |
| `health-service-select-resources.js` (CRLF) | Registri `labCriticalSlaPositionRecipients` dan `labCriticalSlaUserRecipients` → `GET …/recipient-options` (`BE-LAB-121`) |
| `menu-items.jsx` (CRLF) | Submenu *Setelan Batas Waktu Kritis* sesudah *Batas Kritis Belum Disetujui*, `requiredPermission` `LabCriticalSla : Read` |
| **Baru** `tests/unit/lab-critical-sla-utils.test.mjs` | 10 uji |
| **Baru** `tests/e2e/lab-critical-sla.spec.mjs` | 7 uji terhadap API tiruan berbentuk DTO `BE-LAB-115`/`BE-LAB-121` |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-critical-sla-utils` | **10/10** |
| E2E `lab-critical-sla.spec.mjs` (dev 3711, API tiruan) | **7/7**; diulang `--repeat-each=2` **14/14** — kartu: berlaku, *Terjadwal mulai 21 Des 2026* berlabel (kartu dan riwayat), *Tanpa batas waktu*, pengajuan terbuka menyembunyikan tombol ajukan; ajukan PK: formulir terisi dari versi berlaku, tingkat 2 dengan penerima Jabatan dan Pengguna dari `recipient-options` (`kind` terkirim), *Berlaku mulai* kemarin ditolak tanpa `POST`, badan `POST` persis (tingkat, penerima, `effectiveFrom` ISO); `VAL-198` layar (1441 menit, tingkat tanpa penerima) tanpa `POST`; **pengajuan kedua `409`** — pesan server tampil, formulir tertutup; **pengusul tidak dapat menyetujui** — Setujui/Tolak nonaktif dengan alasan, Tarik terkirim; penyetuju lain — catatan keputusan terkirim, toast terjadwal; tanpa `Approve` tombol nonaktif beralasan, tanpa `Update` tombol ajukan tidak ada, tanpa `Read` gerbang *Akses Ditolak* |
| Kontrol mutasi (HMR, satu per satu) | M1 kunci pemilih penerima dicabut → E2E ajukan gagal (jabatan bocor ke daftar Pengguna); M2 `validateSlaForm` selalu lolos → E2E `VAL-198` gagal; M3 alasan pengusul dikosongkan → E2E `VAL-33` gagal (Setujui aktif); M4 catatan keputusan dibuang → E2E penyetuju gagal. Dipulihkan dengan `writeFileSync` (`cmp` identik), E2E lulus ulang 7/7 |
| Regresi unit seluruh frontend | 6.390 uji, 162 gagal — sama dengan baseline 162 dari 6.380, seluruhnya modul lain; +10 uji baru lulus |
| Lint berkas baru/berubah | Nol galat, nol peringatan |
| Build `next build` | Lulus (exit 0, *Compiled successfully*); rute `/health-services/laboratory-management/master-data/lab-critical-sla` statis terdaftar |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| Sumber pilihan penerima | `r53` 48.3 meminta pilihan admin berizin yang sudah ada; tidak ada yang dapat dipakai pengusul (HR dijaga `Organization : Read`, tidak ada pilihan id akun). Pemilik modul memilih endpoint milik Lab (`LAB-DEC-339`, `r54` bagian 49, `BE-LAB-121`) |
| **Temuan E2E — penerima bocor antarjenis** | `FilterSelect` mengingat opsi terakhir yang dipilih dan menyisipkannya ke daftar. Pemilih penerima hanya untuk menambah (nilai selalu kosong), sehingga jabatan yang baru ditambahkan ikut tampil di daftar *Pengguna*. Diperbaiki: pemilih dipasang ulang (`key`) tiap jenis berganti atau penerima ditambahkan; dijaga E2E dan kontrol M1 |
| Menu portal menutup saat digulir | Perilaku bawaan `FilterSelect` + `scroll-behavior: smooth` bootstrap membuat guliran otomatis Playwright menutup menu. Artefak uji, bukan cacat layar: helper E2E memusatkan pemilih seketika sebelum membuka |
| Penempatan menu | Grup Master Data Laboratorium tidak urut abjad; submenu ditaruh sesudah *Batas Kritis Belum Disetujui* (sama-sama `S5`) |
| `noValidate` | Formulir `noValidate` agar pesan `VAL-190` layar tampil, bukan gelembung peramban (pola `FE-LAB-72`) |

## 4. Di luar cakupan

- Isi klinis setelan (angka menit dan penerima per disiplin) — langkah rilis `MVP-20g` no. 3 (`LAB-OPEN-047`, Kepala Instalasi).
- Tidak ada migration atau eksekusi database. Perubahan backend hanya `BE-LAB-121`.

## 5. UAT layar devYoga 2026-12-14

FE dev 3000 dan backend lokal `Runtime__Role=Web` (pekerja Lab mati; `Seeders__ContinueOnFailure=true` karena seeder
Pengadaan gagal `42P01` — bukan Lab). Izin DPJP Lab ditambah `LabCriticalSla` Read dan Update lewat *Role Access*
(23 → 25, nol izin hilang) atas persetujuan pemilik modul. Akun asli; sandi tidak disimpan.

| Langkah | Hasil |
| --- | --- |
| dr. Nabila (DPJP Lab) membuka halaman | Ketiga kartu *Tanpa Batas Waktu*, tombol *Ajukan Setelan* |
| Ajukan PK: tingkat 1 30 menit → jabatan *Penunjang Medis — Kepala Instalasi Laboratorium*; tingkat 2 30 menit → pengguna *dr. Bima Prasetya, Sp.PK* | Pilihan dari `recipient-options` `200`; pencarian server `search=kepala instalasi` → 2 butir, `search=bima` → 1 butir |
| *Berlaku mulai* kemarin | Pesan `VAL-190` tampil, nol `POST` |
| *Berlaku mulai* 15 Des 2026 07.00 | `POST` `201`, toast *Pengajuan Terkirim*; blok *Diajukan — Diminta mulai 15 Des 2026, 07.00*, ringkasan *Tingkat 2 · 30 menit (60 menit sejak rilis)*; Setujui/Tolak nonaktif *Anda tidak memiliki izin menyetujui…*; Tarik tampil; tombol ajukan PK hilang |
| dr. Bima (Kepala Instalasi) membuka halaman | Setujui aktif, Tarik tidak tampil (bukan pengusul) |
| Setujui dengan catatan | `POST …/approve` `200`, toast *Setelan Disetujui*; blok PK *Terjadwal mulai 15 Des 2026, 07.00* |
| Bima mengajukan setelan MB sendiri | `POST` `201`; Setujui dan Tolak nonaktif *Pengusul tidak boleh menyetujui atau menolak pengajuannya sendiri.* (`VAL-33`) |
| Tarik | `POST …/withdraw` `200`, toast *Pengajuan Ditarik*; riwayat: PK *Terjadwal*, MB *Ditarik* |
| DB (baca saja) | PK versi 1 `Approved`, `EffectiveFrom` 2026-12-15 00.00 UTC, pengusul ≠ penyetuju, catatan tersimpan; tingkat 30/30; penerima jabatan (`DepartmentId`+`PositionId`) dan pengguna (`UserId`), nama sama dengan opsi; MB `Withdrawn` |

**Data yang tertinggal di devYoga:** setelan PK versi 1 terjadwal berlaku 15 Des 2026 07.00 (eskalasi ke Kepala Instalasi
lalu dr. Bima), dan versi MB yang ditarik. Isi klinis sebenarnya tetap langkah rilis `MVP-20g` no. 3. Pengajuan pengganti
atau penghapusan setelan uji ini dapat dibuat lewat halaman yang sama.
