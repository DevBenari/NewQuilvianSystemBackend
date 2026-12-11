# Laporan Perubahan Frontend — `FE-CRM-012`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-CRM-012` |
| Judul | Halaman Rekap Iuran Membership |
| Slice | `MVP-3`, `EPIC CRM-10` Rekap Iuran Membership |
| Roadmap | `roadmap/frontend-roadmap.md` bagian "Revisi 1b — `MVP-3` dan `MVP-4`", rincian `FE-CRM-012` |
| Trace | `FR-CRM-101` s.d. `FR-CRM-106`, `FR-CRM-108`; `CRM-DEC-036` s.d. `040`, `042`, `044`, `046`, `048`; `CRM-FE-006`, `CRM-FE-007`; `NFR-008`; `03-frontend-architecture.md` revisi 1b bagian 1b.2 s.d. 1b.5 |
| Contract version | API `v3`, `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Wewenang UI | `CRM-FE-006` (`approved`): kolom wajib, dua status + tanda, filter Jenis dan dasar tanggal, unduh Excel. `CRM-FE-007` (`DEV_DISCRETION`): rute, tata letak, urutan kolom, filter tambahan, bentuk rincian, warna label |
| Dependency | `FE-CRM-010` (selesai). Endpoint backend `BE-CRM-031` dan `BE-CRM-032` **belum dibangun**, jadi bukti layar memakai API tiruan Playwright |
| Klasifikasi | `STANDARD`: halaman baru (rute, view, kolom, modal, hook, util, CSS), tanpa mengubah layar yang ada |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` (source dan uji). Lintas repository hanya laporan ini, roadmap, dan `requirement-traceability.md` modul `crm-membership` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `f1e568ec1` (branch `YogaV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `06e5707c` (branch `yoga`) |
| Tanggal | 2026-12-03 |
| Status | Layar selesai dan terbukti dengan API tiruan. 2026-12-04 terbukti terhadap backend lokal dengan akun asli, termasuk tanda "Batal – Perlu Refund" pada data asli. Tanda "Tidak Sesuai" dan "Pembayaran Dibalik" pada data asli **terhalang**: tidak dapat dibuat lewat aplikasi (lihat pembaruan terakhir) |

---

## 1. Keadaan yang ditemukan di awal

- Lapisan data rekap (`FE-CRM-010`) sudah ada: slice `masterDataPatientMembershipFeeRecap`, service
  unduh, dan util parameter/nama berkas. Belum ada halaman maupun menu.
- Halaman Daftar Membership (`master-data-patient-memberships-view.jsx`) dipakai sebagai rujukan
  komposisi: `Hero` → `SummaryGrid` → `DataFilter` → `DataTable` + `RegionPagination`, dengan
  `AccessDeniedGate`. Modal tagihan iuran di Kasir (`membership-fee-receipt-modal.jsx`) dipakai
  sebagai rujukan bentuk rincian.
- Uji menu `FE-CRM-002` mewajibkan setiap entri menu CRM menunjuk halaman yang sudah ada. Karena
  itu halaman ini dikerjakan **sebelum** `FE-CRM-011` (menu), meski nomornya lebih besar.
- **Delta kontrak:** API `v3` menyebut isi `PatientMembershipFeeRecapMetadataResponse` ("pilihan
  jenis, dasar tanggal, Status Bayar, status membership, tanda, tingkat, bawaan filter, batas
  rentang unduhan") tetapi **tidak merinci nama ruasnya**. Nilai Jenis, dasar tanggal, Status
  Bayar, dan Tanda sudah dikunci kontrak lewat `PatientMembershipFeeRecapQuery`, jadi pilihannya
  dipasang sebagai konstanta frontend. Pilihan Tingkat hanya ada di metadata, sehingga dibaca
  dengan nama yang sama seperti metadata Daftar Membership (`membershipTierOptions`) beserta
  varian lazim. Bila tidak ada, filter Tingkat disembunyikan. Rekomendasi: kunci nama ruas ini
  saat `BE-CRM-031` dibangun.

---

## 2. Proses bisnis dari sisi pengguna

1. Petugas CRM, supervisor, atau staf Finance yang memegang `PatientMembership : ReadFeeRecap`
   membuka `/health-services/patient-management/membership-fee-recap`.
2. Halaman langsung memuat rekap dengan bawaan **Jenis Baru, dasar Tanggal Daftar, bulan berjalan
   WIB** (misalnya 1–31 Desember 2026). Contoh: bulan ini ada 3 pendaftaran Baru dan 1
   Perpanjangan, maka tabel berisi 3 baris.
3. Di atas tabel tampil ringkasan dari `totals` (seluruh baris yang cocok filter, bukan hanya
   halaman ini), misalnya "3 pendaftaran · Nominal Rp 7.200.000 · Sudah dibayar Rp 1.000.000 ·
   Sisa Rp 4.800.000 · Perlu refund 1 (Rp 1.000.000)". Kalimat "Rekap operasional CRM, bukan
   laporan keuangan resmi." tampil di dekat tombol Unduh.
4. Petugas memilih **Semua Jenis**: tabel memuat ulang dan baris Perpanjangan ikut tampil.
   Memilih dasar **Tanggal Lunas** menampilkan hanya pendaftaran yang sudah lunas pada rentang itu.
5. Setiap baris menampilkan **Status Bayar** dan **Status Membership** berdampingan, plus tanda
   sebagai teks: "Tidak Sesuai" (keterangan "Lunas tetapi membership belum aktif" atau "Membership
   berjalan tetapi iuran tidak lunas"), "Batal – Perlu Refund Rp 1.000.000", "Pembayaran Dibalik".
6. Klik dua kali (atau Enter) pada baris membuka **Rincian Pembayaran**: waktu, cara bayar,
   nominal, nomor kwitansi, dan status (Berhasil / Sedang diproses / Dibalik beserta waktu
   pembalikannya). Nama kasir tidak tampil.
7. Petugas menekan **Unduh Excel**. Tombol terkunci sampai unduhan selesai, lalu berkas
   `rekap-iuran-membership_lunas_20261201-20261231.xlsx` tersimpan dengan filter yang sama.
8. Pemegang `PatientMembership : Read` dapat mengklik nomor membership untuk membuka detailnya.
   Staf Finance yang hanya punya izin rekap melihat nomor sebagai teks biasa.

Jalur tidak normal:

- **Rentang unduhan lebih dari 12 bulan:** backend menolak 400; pesannya tampil apa adanya di
  notifikasi dan tabel tetap utuh.
- **Rekap gagal (misalnya tanggal awal setelah tanggal akhir):** pesan backend tampil dengan tombol
  Coba Lagi.
- **Tanpa izin rekap:** halaman tidak berizin standar ("Ups! Akses Ditolak").
- **Rincian gagal:** pesan dan Coba Lagi hanya di dalam rincian; tabel tidak ikut gagal.
- **Pencarian 1–2 huruf:** belum dikirim, karena backend menolaknya (`VAL-26`). Pencarian berjalan
  mulai 3 huruf atau saat dikosongkan.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `src/components/view/.../patient-memberships/master-data-patient-memberships-view.jsx` dan `patient-membership-table-columns.jsx` | Rujukan komposisi halaman dan sel kolom |
| `src/components/view/health-services/billing-management/membership-fee-charges/membership-fee-receipt-modal.jsx` | Rujukan bentuk modal rincian |
| `src/components/features/base-features/` (`data-table`, `data-filter`, `filter-select`, `filter-date-picker`, `summary-grid`, `information-alert`, `toast-stack`, `access-denied-gate`, `base-button`) | Prop yang tersedia; `InformationAlert` mengganti pesan dengan `children`; baris `DataTable` menangkap Enter |
| `src/utils/access-denied-utils.js` | 403 dan pesan "tidak memiliki izin" membuka halaman tidak berizin |
| `src/utils/.../patient-membership-display-utils.jsx`, `patient-membership-table-filter-utils.jsx` | Pemformat, label status, token rute detail, cara membaca pilihan metadata |
| `contracts/api-contract.md` bagian Revisi v3, `02-backend-architecture.md` (`MismatchReason`) | Ruas item, rincian, kode status; `mismatchReason` berisi kalimat Indonesia dari backend |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/app/health-services/patient-management/membership-fee-recap/page.jsx` | Baru | Rute, judul tab "Rekap Iuran Membership" |
| `src/app/health-services/patient-management/membership-fee-recap/membership-fee-recap-client.jsx` | Baru | Pembungkus `"use client"` |
| `src/components/view/health-services/patient-management/membership-fee-recap/membership-fee-recap-view.jsx` | Baru | Halaman: ringkasan, filter, kalimat bukan laporan resmi, galat + Coba Lagi, tabel, modal, toast |
| `.../membership-fee-recap/membership-fee-recap-table-columns.jsx` | Baru | 15 kolom (No + 14 kolom wajib), tautan detail bersyarat izin, tanda sebagai daftar teks |
| `.../membership-fee-recap/membership-fee-payments-modal.jsx` | Baru | Rincian pembayaran: ringkasan baris, tabel baris bayar, galat di dalam modal |
| `.../membership-fee-recap/membership-fee-recap.module.css` | Baru | Gaya lokal, hanya token warna/jarak |
| `src/lib/hooks/health-services/patient-management/membership-fee-recap/use-patient-membership-fee-recap.jsx` | Baru | State filter, muat ulang per filter, reset saat buka/tutup halaman, rincian, unduh, toast |
| `src/utils/.../patient-membership/patient-membership-fee-recap-display-utils.js` | Baru | Bawaan filter, penjaga pencarian, label/tone Status Bayar, tanda, teks dan kartu total, kalimat kosong, status baris bayar, pilihan Tingkat |
| `src/lib/constants/.../patient-membership-fee-recap-constants.jsx` | Diperbarui | Pilihan filter (nilai dari kontrak), label baris bayar, teks halaman |
| `tests/unit/crm-membership-fee-recap-display.test.mjs` | Baru | 10 uji pemformat |
| `tests/e2e/crm-membership-fee-recap-screen.spec.mjs` | Baru | 11 skenario layar dengan API tiruan |

### 3.3 Kepatuhan arsitektur frontend

| Aturan | Hasil |
| --- | --- |
| Komposisi standar | `Hero`, `SummaryGrid`, `DataFilter`, `InformationAlert`, `DataTable` + `RegionPagination`, `ToastStack`, `AccessDeniedGate` |
| Kolom di berkas terpisah, kolom pertama `No` | Ya (`membership-fee-recap-table-columns.jsx`) |
| Tanpa tombol mentah dan warna hex | Ya: `BaseButton`, `StatusBadge`, token CSS |
| Data lewat Redux + `InstanceAxios`; `Blob` di luar Redux | Ya (lapisan `FE-CRM-010`) |
| Tidak memanggil endpoint master tingkat | Ya, dibuktikan E2E (tidak ada permintaan `/membership-tiers`) |
| Rute di luar `.../patient-memberships/` | Ya, sesuai saran `CRM-FE-007` agar penyorotan menu tidak salah |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Kerangka kartu ringkasan, indikator tabel "Mengambil rekap iuran membership...". Filter tetap dapat diubah |
| Kosong | "Tidak ada pendaftaran pada rentang ini." Pada dasar Tanggal Lunas ditambah "Pendaftaran yang belum lunas tidak ikut pada dasar tanggal lunas." |
| Gagal | Pesan backend apa adanya dan tombol Coba Lagi |
| Tanpa hak akses | Halaman tidak berizin standar |
| Unduh berjalan | Tombol berubah "Mengunduh..." dan terkunci; klik kedua tidak mengirim permintaan |
| Unduh ditolak | Notifikasi berisi pesan backend; tabel tetap |
| Rincian | Memuat, kosong "Belum ada pembayaran.", gagal + Coba Lagi di dalam rincian. Dimuat ulang setiap dibuka |
| Data basi | Rekap tidak di-cache: state dikosongkan saat halaman dibuka dan ditutup, dimuat ulang setiap filter berubah; respons lama diabaikan (`requestId`) |
| Privasi | Hanya nama dan No. RM. NIK, No. Telp, alamat, nama/catatan kasir, dan referensi penyedia tidak dirender walau ikut terkirim (dibuktikan E2E) |
| Aksesibilitas | Tanda berupa teks dengan keterangan tersembunyi untuk pembaca layar; baris dapat dibuka dengan Enter; Enter pada tautan nomor tidak ikut membuka rincian |
| Layar 390 px | Filter bertumpuk, tabel bergulir di dalam kartunya, halaman tidak bergeser menyamping |

---

## 5. Endpoint yang dikonsumsi

Seluruh endpoint di bawah berstatus **Rencana (belum tersedia)** di backend `06e5707c`.

#### Health Services / Patient Management / Master Data / Patient Membership

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/filters/metadata` | Pilihan Tingkat | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap` | Tabel dan ringkasan | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/{membershipId}/payments` | Rincian pembayaran | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/export` | Unduh Excel | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/auth/permissions` (sudah ada) | Menentukan tautan nomor membership (`PatientMembership : Read`) | Pengguna masuk |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/crm-membership-fee-recap-display.test.mjs tests/unit/crm-membership-fee-recap-data.test.mjs` | 19 dari 19 lulus (10 baru + 9 `FE-CRM-010`) | `PASS` | Keluaran perintah |
| Kontrol negatif: syarat "perlu refund > 0" dan batas 3 huruf pencarian diubah sementara | 2 uji gagal, lalu 10/10 lulus setelah dipulihkan | `PASS` | Keluaran perintah |
| `npx eslint --quiet` atas berkas task | Tanpa error | `PASS` | Keluaran perintah |
| `npm run build` (dua kali: awal dan sesudah perbaikan tampilan) | Berhasil termasuk standalone; rute `○ /health-services/patient-management/membership-fee-recap` terbangun | `PASS` | Log build |
| E2E `tests/e2e/crm-membership-fee-recap-screen.spec.mjs` (standalone `localhost:3710`, API tiruan) | 11 dari 11 lulus | `PASS` | Keluaran Playwright, tangkapan layar |
| Pemeriksaan visual tangkapan layar putaran pertama | **3 cacat ditemukan**: label kartu ringkasan pecah per huruf karena nilai rupiah lebar; tabel rincian menampilkan paginasi "0 sampai 0 dari 0 data"; kolom Status rincian terpotong. Diperbaiki (kartu `layout="stacked"` lebar minimal 200, `pagination={false}`, modal `xl`), build + E2E ulang 11/11, tangkapan layar bersih | `PASS` | Tangkapan layar sebelum/sesudah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/` | 6.131 uji, 5.972 lulus, 159 gagal, sama dengan baseline. Satu-satunya kegagalan CRM adalah uji menu `FE-CRM-002` (sudah gagal sebelumnya, ditangani `FE-CRM-011`) | `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |

Skenario E2E (seluruhnya API tiruan):

| Skenario | Yang dibuktikan |
| --- | --- |
| `UAT-16` | Permintaan pertama `registrationType=New`, `dateBasis=Registration`, rentang bulan berjalan, `pageSize=25`; 3 baris; 14 judul kolom wajib; ringkasan; Semua Jenis → `All`, 4 baris |
| `UAT-17` | Tanggal Lunas → `dateBasis=Paid`, kosong dengan kalimat tambahan; Semua Jenis → baris Perpanjangan daftar 30 Nov lunas 2 Des tampil |
| `UAT-18` | Label "Tidak Sesuai" (+ keterangan) dan "Pembayaran Dibalik"; "Batal – Perlu Refund Rp 1.000.000"; rincian dimuat saat dibuka saja, status "Dibalik", tanpa nama/catatan kasir dan referensi penyedia; Enter membuka rincian, dibuka ulang = dimuat ulang |
| Rincian gagal | Pesan di modal, tabel tetap 3 baris, Coba Lagi → "Belum ada pembayaran." |
| `UAT-21` | Satu permintaan `/export` dengan parameter sama dengan rekap tanpa paging; tombol terkunci selama berjalan (klik kedua tidak mengirim); nama `rekap-iuran-membership_lunas_<yyyyMMdd>-<yyyyMMdd>.xlsx` |
| `UAT-22` | Unduh 400 → pesan backend apa adanya, tabel tetap |
| Rekap gagal 400 | Pesan + Coba Lagi memuat ulang |
| 403 | "Ups! Akses Ditolak", tanpa tombol Unduh |
| Tautan detail | Pemegang `Read`: nomor bertautan ke `.../patient-memberships/<token>`. Izin rekap saja: teks, dan tidak ada permintaan ke `/membership-tiers` |
| 390 px | `scrollWidth` ≤ 390, tombol Unduh terlihat |

AUTOMATED TEST: npm run test:unit — FAIL (159 gagal sama dengan baseline, di luar task ini; 10 uji baru lulus)

Uji manual: dilakukan lewat Playwright pada build standalone dengan API tiruan, termasuk
pemilihan filter (Jenis, dasar tanggal), rincian (dobel klik, Enter,
tutup, buka ulang, Coba Lagi), unduhan, dan lebar 390 px; tangkapan layar diperiksa. **Uji
terhadap backend lokal dengan akun asli: `NOT FEASIBLE`**, karena `BE-CRM-031` dan `BE-CRM-032`
belum dibangun dan akun uji `BE-CRM-035` belum dipasang.

**Tidak dijalankan:** pemilihan tanggal lewat kalender di E2E (rentang dibuktikan lewat parameter
bawaan); filter Status Bayar/Status Membership/Tingkat/Tanda dan paginasi lewat UI (`NOT RUN`,
ditunda ke uji dengan backend nyata yang menyaring sungguhan).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `UAT-16`, `UAT-17`, `UAT-18`, `UAT-21`, `UAT-22` lulus lewat UI | **Sebagian**: sisi layar terbukti dengan API tiruan; hasil bisnis (baris yang cocok, total, tanda, audit unduhan, isi berkas) menunggu backend | E2E bagian 6 |
| Tidak ada NIK, No. Telp, alamat, atau nama kasir di layar | Terpenuhi (sisi layar) | E2E `UAT-16` dan `UAT-18` dengan ruas bocor sengaja dikirim tiruan |
| Tanpa izin `Read`, nomor membership tampil sebagai teks | Terpenuhi | E2E "pemegang izin rekap saja" |
| Uji unit pemformat tanda dan total | Terpenuhi | 10 uji + kontrol negatif |
| Pemeriksaan lebar 390 px | Terpenuhi | E2E + tangkapan layar |
| E2E terhadap backend lokal dengan akun asli | **Belum** | Menunggu `BE-CRM-031`, `BE-CRM-032`, `BE-CRM-035`, dan data uji 1b.7 |
| DoD: kriteria terbukti dan laporan task tertulis | **Belum penuh** | Laporan tertulis; bukti nyata menyusul |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | Pada tangkapan layar halaman penuh, footer tetap aplikasi ("Privacy Policy … Version 2.2.0") menutupi baris tabel pertama. Ini perilaku tata letak bersama di seluruh halaman saat tangkapan layar halaman penuh, bukan halaman ini, dan tidak diubah |
| Delta kontrak | Nama ruas metadata tidak dirinci API `v3`; pilihan Tingkat dibaca dari `membershipTierOptions` (dan varian). Kunci nama ruas di `BE-CRM-031` |
| Dependency backend | `BE-CRM-031` (metadata, rekap, rincian), `BE-CRM-032` (unduh), `BE-CRM-035` (akun uji) belum dibangun |
| Perubahan sampingan | `NONE`. Mutasi uji dipulihkan dan diuji ulang. Hasil Playwright ditulis ke scratchpad, bukan `test-results/` |
| Interupsi | `NONE` |
| Status Git | `M src/lib/state/store.jsx` (dari `FE-CRM-010`); `??` berkas baru `FE-CRM-010` dan `FE-CRM-012` (rute, view, hook, util tampilan, uji unit, spec E2E). Tidak di-commit |
| Langkah berikutnya | `FE-CRM-011` (menu Rekap + perbaikan uji menu `FE-CRM-002`); uji nyata halaman ini setelah `BE-CRM-031`/`032` |

## Pembaruan 2026-12-04 — uji terhadap backend lokal dengan akun asli

Frontend `next dev` di `http://localhost:3000` (`.env.local` → backend lokal `https://localhost:7184`, devYoga, build berisi `BE-CRM-031` s.d. `041`). Login lewat layar dengan akun asli; penjaga tulis Playwright memblokir setiap permintaan API selain `GET` dan login (tercatat: nol diblokir). Skrip `scratchpad\uatfe035.mjs`, tangkapan layar `scratchpad\uatfe035\`, hasil 16 dari 16 lulus.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Filter "Semua Jenis" + tanggal awal 1 Jan 2026 lewat kalender | `gilang.mahendra`, `citra.amelia` | Permintaan rekap `200`; 4 baris data asli (MBR-000001 s.d. 000004) |
| Ringkasan dan total | `citra.amelia` | "4 pendaftaran · Nominal Rp 11.000.000 · Sudah dibayar Rp 0 · Sisa Rp 11.000.000", sama dengan respons backend |
| Kolom status | `citra.amelia` | "Belum Ada Tagihan", "Dibatalkan", kategori "Salah input" pada MBR-000001 |
| Nomor membership | `gilang.mahendra` / `citra.amelia` | Teks tanpa tautan bagi pemegang rekap saja; tautan ke detail bagi pemegang `Read` |
| Rincian pembayaran (klik ganda baris) | `gilang.mahendra` | Dialog "Rincian Pembayaran — MBR-000004", status "Belum Ada Tagihan" |
| Unduh Excel | `gilang.mahendra` | Berkas `rekap-iuran-membership_daftar_20260101-20261231.xlsx` dan pesan "Rekap iuran berhasil diunduh." |

| Kriteria | Status baru |
| --- | --- |
| Uji terhadap backend lokal dengan akun asli | **Terpenuhi** untuk filter, total, kolom, tautan, rincian, dan unduh |
| Tanda "Tidak Sesuai", "Batal – Perlu Refund", "Pembayaran Dibalik" pada data asli | **Belum**: devYoga tidak punya pendaftaran berdana yang dibatalkan maupun tender dibalik. Butuh alur Kasir (`AT-64`, `UAT-25`), yang menulis data devYoga dan belum diizinkan. Tanda terbukti dengan API tiruan dan harness backend |

## Pembaruan 2026-12-04 (lanjutan) — tanda pada data asli sesudah alur Kasir

Penulisan data devYoga lewat aplikasi diizinkan Yoga Aji Pratama. Dua pendaftaran Silver pasien Indra
Gunawan (`MBR-000005`, `MBR-000006`) dibayar sebagian di Kasir lalu dibatalkan (rincian di laporan
backend `BE-CRM-033` bagian 8). Skrip `C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\uatfe033.mjs`,
tangkapan layar di folder `uatfe033\` di sebelahnya, 9 dari 9 lulus. Penjaga tulis hanya meloloskan
satu `POST /cancel` (uji `FE-CRM-013`); nol permintaan lain yang diblokir.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Rekap bawaan (Baru, Des 2026), baris `MBR-000005` | `citra.amelia` | "Dibayar Sebagian", "Dibatalkan", "Permintaan pasien", tanda "Batal – Perlu Refund Rp 200.000" dengan keterangan |
| Baris `MBR-000006` sebelum dibatalkan | `citra.amelia` | "Dibayar Sebagian", "Menunggu Pembayaran", tanpa tanda (kontrol negatif) |
| Filter tanda "Batal – Perlu Refund" | `gilang.mahendra` | Permintaan berisi `flag=RefundPending`; 2 baris (`MBR-000005` Rp 200.000, `MBR-000006` Rp 100.000); ringkasan "2 pendaftaran · Nominal Rp 1.000.000 · Sudah dibayar Rp 300.000 · Sisa Rp 700.000 · Perlu refund 2 (Rp 300.000)"; kartu Perlu Refund 2 / Rp 300.000 |

| Kriteria | Status baru |
| --- | --- |
| Tanda "Batal – Perlu Refund" pada data asli | **Terpenuhi** |
| Tanda "Tidak Sesuai" dan "Pembayaran Dibalik" pada data asli | **Terhalang**, tidak dapat dibuat lewat aplikasi. "Pembayaran Dibalik" dan "Tidak Sesuai" (b) butuh tender `REVERSED`; Billing belum punya jalur pembalikan (tidak ada adapter, webhook, atau endpoint Kasir yang menghasilkannya; laporan `BE-CRM-031`). "Tidak Sesuai" (a) butuh kabar lunas ke CRM yang gagal, yang tidak dapat dipicu dari layar. Keduanya tetap terbukti dengan API tiruan dan harness backend. Dicatat sebagai temuan tanpa kartu task |
