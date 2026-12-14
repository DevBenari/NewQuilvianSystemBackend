# Laporan Perubahan Frontend — `FE-MDF-ACC-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-MDF-ACC-01` (ID ad-hoc; **tidak ada** di roadmap Medical Fee, sehingga roadmap dan traceability tidak diubah) |
| Judul | Layar Review Draf Jasa (dokter) dan Monitoring ACC Dokter (petugas) |
| Pasangan backend | `BE-MDF-ACC-01` — kontrak diambil dari source backend di working tree (belum dikompilasi) |
| Task mode | `FRONTEND` (perintah pemilik: "boleh lakukan perubahan dan perbaikan be atau fe") |
| Tanggal | 14 Desember 2026 |
| Branch | `yasmina` |
| Status | 🟡 **Sebagian** — source selesai; `npm run build` **NOT RUN**; tampilan **belum dilihat** (`VISUAL CHECK: NOT FEASIBLE` — tanpa dev server/peramban dan backend belum berjalan); UAT **PENDING** |

---

## 1. Yang dibuat

### Layar

| Layar | Route | Izin sidebar | Isi |
| --- | --- | --- | --- |
| **Review Draf Jasa** (dokter) | `/health-services/medical-fee/my-reviews` | `MedicalFeeDoctorReviews` / `ViewMine` | Daftar review milik dokter yang login; detail (nilai, rincian, riwayat); **Setujui**; **Sanggah** (alasan 10–1000 karakter); butir menunggu perhitungan |
| **Monitoring ACC Dokter** (petugas) | `/health-services/medical-fee/doctor-reviews` | `MedicalFeeDoctorReviews` / `Monitor` | Pilih periode; status gerbang dan penolaknya; pengaturan wajib ACC + batas waktu; **Minta Review**; daftar review (badge Terlambat / Versi Berubah); daftar sanggahan; **Selesaikan Sanggahan**; **Beri Pengecualian**; riwayat |

Kedua layar masuk sidebar pada submenu **Jasa Medis**, sesudah "Penyerahan ke Finance" (`src/utils/menu-sidebar/menu-items.jsx`, +20 baris, hanya penambahan). Tombol aksi disembunyikan bila izin (`Respond`, `ManageSetting`, `ResolveDispute`, `GrantException`) tidak ada.

**Contoh:** dr. Sari membuka *Review Draf Jasa*; baris Nov 2026 berstatus **Menunggu ACC** dengan batas 20 Des. Ia membuka detail, memeriksa rincian, menekan **Setujui**. Bila ia menekan **Sanggah**, ia wajib menulis alasan; petugas lalu melihat badge **Disanggah** di Monitoring ACC dan periode tidak bisa diverifikasi sampai sanggahan diselesaikan.

### Berkas (di bawah `src/`)

| Lapisan | Berkas |
| --- | --- |
| Konstanta | `lib/constants/health-services/medical-fee/doctor-review/doctor-review-constants.js` |
| Service | `lib/services/health-services/medical-fee/doctor-review-service.js` |
| Utilitas | `utils/health-services/medical-fee/doctor-review/doctor-review-utils.js` |
| Hook | `lib/hooks/health-services/medical-fee/doctor-review/use-doctor-review-portal.js`, `use-doctor-review-monitor.js` |
| Gaya | `style/health-services/medical-fee/doctor-review/doctor-review.module.css` |
| Komponen | `components/view/health-services/medical-fee/doctor-review/` — `doctor-review-shared`, `-portal-columns`, `-detail-modal`, `-response-modals`, `-portal-view`, `-monitor-columns`, `-monitor-modals`, `-monitor-view` |
| Route | `app/health-services/medical-fee/my-reviews/{page,my-reviews-client}.jsx`, `app/health-services/medical-fee/doctor-reviews/{page,doctor-reviews-client}.jsx` |
| Menu | `utils/menu-sidebar/menu-items.jsx` (diubah) |
| Tes | `tests/unit/medical-fee-doctor-review.test.mjs` |

## 2. Keputusan komponen dasar

| Elemen | Status | Dasar |
| --- | --- | --- |
| Tabel | `REUSE` `DataTable` (`data` + `column.render`) | prop lain diabaikan diam-diam (lihat memori proyek) |
| Filter | `REUSE` `DataFilter` | `searchKeyword`, `onReset` |
| Modal | `REUSE` `ConfirmModal` (`confirmProps.disabled` untuk syarat simpan) | `disabled` mengunci tombol Batal |
| Badge / pilihan periode | `REUSE` `StatusBadge`, `ResourceFilterSelect` | pengguna tidak melihat UUID |
| Gaya | satu CSS Module domain, seluruhnya `var(--…)` | tanpa Tailwind; modul rujukan: `exit-clearance.module.css` |

Tidak ada komponen baru di luar komposisi di atas; tidak ada keputusan `NEW` yang menunggu pemilik.

## 3. Validasi (jujur)

| Validasi | Hasil |
| --- | --- |
| Tes unit baru `medical-fee-doctor-review.test.mjs` | **PASS 16/16** (`node --import ./tests/helpers/register.mjs --test …`) |
| ESLint pada berkas baru + `menu-items.jsx` | **0 error, 8 peringatan** `react-hooks/set-state-in-effect` — pola yang sama dengan hook Payroll yang sudah ada |
| `check-css-usage.mjs` pada 8 berkas view | **0 temuan** |
| Tes terkait Medical Fee + menu/sidebar (225 tes) | 221 lulus, **4 gagal — bukan akibat perubahan ini** (lihat bagian 4) |
| `npm run build` | **NOT RUN** (dilarang pemilik) |
| Pemeriksaan tampilan di peramban | **NOT FEASIBLE** — dev server dilarang pada task ini; backend belum dikompilasi |
| Tes alamat API vs `[Route]` controller | Alamat service dicocokkan manual dengan `[Route]` dan atribut di `MedicalFeeDoctorReviewsController`; **tidak** ada tes otomatis lintas repo |

## 4. Empat tes yang gagal — bukan regresi dari task ini

Perubahan saya pada `menu-items.jsx` hanya **menambah** dua butir (`git diff`: 20 baris tambah, 0 hapus). Keempat kegagalan menyangkut butir lain:

| Tes | Penyebab yang terlihat | Berkaitan dengan perubahan ini? |
| --- | --- | --- |
| `hemodialysis-sidebar-navigation` — 2 tes (menu "Kesiapan Unit" tampil untuk Staf Bangsal / tanpa izin) | Butir Hemodialisa "Kesiapan Unit" tidak tersaring | Tidak |
| `hr-scheduling-attendance-menu` — "tidak ada dua entri sidebar beralamat identik" | Duplikat `/hr/master-data/competency` dan `/corporate/hrd/learning/certificates` | Tidak (bukan path saya) |
| `menu-permission-filter` — "tiga butir Setup Bank Darah" | `undefined.map` — submenu Setup Bank Darah tidak ditemukan | Tidak |

Saya **tidak** menjalankan pembanding pada commit bersih (tanpa `git stash`), sehingga "sudah gagal sebelumnya" belum dibuktikan dengan menjalankannya; dasarnya adalah isi kegagalan dan diff. Semuanya di modul lain dan tidak saya perbaiki (di luar lingkup).

## 5. Temuan dan batasan

1. **Tampilan Finance AP** (`finance-payment-ap-view.jsx`) dikembalikan ke versi `fcc1a4e69^2` atas pilihan pemilik ("Cukup versi sekarang"). Berkas sisa yang tidak dipakai lagi: `payment-deduction-editor.jsx`, `use-payment-deduction-editor.jsx`, `payment-deduction-utils.js`, `payment-deduction-constants.js`. Tidak dihapus tanpa persetujuan.
2. **Tampilan "Jasa Saya" lama** memakai prop yang diabaikan `DataTable` (sudah ada sebelum task ini; tidak disentuh).
3. Pengguna dengan **hanya `Monitor`** yang juga terhubung ke payee dokter akan ditolak backend (403) di layar petugas; pisahkan role.
4. Pesan galat backend memuat awalan kode (`MDF_XXX:`); layar membuangnya lewat `stripErrorCode` dan menampilkan kalimatnya saja.
5. Status "Terlambat" dihitung di sisi baca; tidak ada pengiriman notifikasi (keputusan pemilik no. 2).

## 6. Dependency dan urutan deploy

Bergantung pada `BE-MDF-ACC-01` yang **belum dibuild** dan tabelnya **belum ada**. Urutan: DDL/migration → backend → frontend → izin di Akses Role (`MedicalFeeDoctorReviews`: `Read`, `ViewMine`, `Respond`, `Monitor`, `ManageSetting`, `ResolveDispute`, `GrantException`) → aktifkan ACC per periode.

## 7. Berikutnya

Setelah backend terbangun dan DDL terapkan: build FE, buka kedua layar untuk pemeriksaan visual (screenshot), jalankan UAT jalur sukses dan gagal (setuju; sanggah → koreksi → versi baru; pengecualian; verifikasi periode ditolak; lewat batas = Terlambat), lalu naikkan status.
