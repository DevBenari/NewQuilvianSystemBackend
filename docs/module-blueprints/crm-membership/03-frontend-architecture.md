# CRM Membership — Arsitektur Frontend

| Field | Nilai |
|---|---|
| Revision | `1`, status `approved` (2026-10-13, `CRM-DEC-030`) |
| Owner | Yoga Aji Pratama (product). Wewenang UI di bawah ini |
| Frontend SHA | `f1e5e273a` |
| Masukan | `CRM-FE-001` s.d. `CRM-FE-005`, `contracts/api-contract.md` v2 |

Dokumen ini memuat kontrak fungsional, bukan tata letak. Hierarki wewenang:
keamanan/privasi/invariant → keputusan owner (`CRM-FE-*`) → konvensi project → `DEV_DISCRETION`.

## 1. Kebutuhan Layar

| Kebutuhan | Dasar | Yang sudah ada | Perubahan |
|---|---|---|---|
| Bagian menu **CRM** dengan satu menu **Daftar Membership** (diubah 2026-10-16, `CRM-DEC-033`; semula juga menu Pendaftaran Membership) | `CRM-FE-001` | Tidak ada di sidebar (`src/utils/menu-sidebar/menu-items.jsx`) | Tambah. Posisi di sidebar `DEV_DISCRETION` mengikuti konvensi menu |
| Daftar Membership | `CRM-FE-005` | `src/app/health-services/patient-management/master-data/patient-memberships/` | Dipakai ulang. Kolom status baru, filter status, tanggal akhir, dan nomor member. Memuat tombol **+ Pendaftaran Membership** bagi pemegang `PatientMembership : Create`, satu-satunya pintu ke formulir pendaftaran |
| Pendaftaran Membership | `CRM-FE-004`, `CRM-DEC-033` | Halaman `create` dengan isian bebas | Diubah: cari pasien (lookup) → pilih satu → pilih tingkat → catatan → simpan. Isian status, tanggal, nomor, poin, dan belanja dihapus |
| Detail membership | — | Halaman `[slug]` | Tambah riwayat status, tombol Perpanjang, Upgrade, Batalkan, Verifikasi (sesuai status dan izin), serta ubah catatan |
| Halaman ubah (`[slug]/update`) | `CRM-DEC-022` | Ada | Dihapus atau dialihkan ke detail, karena ubah penuh tidak lagi diizinkan |

## 2. Aksi per Peran

| Aksi | Petugas CRM | Admisi | Kasir | Kiosk |
|---|:---:|:---:|:---:|:---:|
| Lihat daftar dan detail | Ya | Tidak (cukup status di layar pendaftaran sendiri) | Tidak | Tidak |
| Daftar baru / perpanjang / upgrade | Ya | Tidak | Tidak | Tidak |
| Batalkan, verifikasi data lama, ubah catatan | Ya | Tidak | Tidak | Tidak |
| Lihat status member pasien | Ya | Ya | Ya | Lewat pencarian nomor member |

Tombol hanya tampil bila izin dan status mengizinkan. Backend tetap menjadi penjaga akhir
(403/409).

## 3. Data dan Status yang Dikonsumsi

| Data | Endpoint | Catatan |
|---|---|---|
| Daftar dan detail | `GET /admin`, `GET /admin/{id}` | **Ganti** dari rute ber-policy kiosk (`GET /`) ke rute `/admin` (`CRM-DEC-018`) |
| Riwayat | `GET /admin/{id}/status-histories` | Urut terbaru di atas |
| Cari pasien | `GET /admin/patient-lookup?keyword=` | Tampilkan semua hasil beserta status member. Tidak ada pilihan otomatis (`CRM-DEC-010`) |
| Perintah | `POST /admin`, `/renewals`, `/upgrades`, `/cancel`, `/verify`, `PATCH /notes` | Kirim `expectedRowVersion` dari data yang sedang ditampilkan |
| Pilihan tingkat | `GET /v1/administrator/master-data/membership-tiers/options` | Hanya empat tingkat berbayar. **Hapus** percobaan rute `/v1/health-services/master-data/membership-tiers` yang selalu gagal (`01-existing-capability-map.md`) |

Label status (Bahasa Indonesia): Menunggu Pembayaran, Aktif, Terjadwal, Kedaluwarsa, Di-upgrade,
Dibatalkan, Perlu Verifikasi. Warna label `DEV_DISCRETION` mengikuti komponen status yang ada.

## 4. Penanganan Keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Indikator muat standar project |
| Kosong | Daftar: "Belum ada membership." Lookup: "Pasien tidak ditemukan. Daftarkan pasien lebih dulu di Master Pasien." |
| Gagal | Tampilkan pesan dari `ApiResponse` dan tombol coba lagi |
| 409 `RowVersion` | Pesan "Data ini baru saja diubah petugas lain", lalu muat ulang detail |
| 409 aturan bisnis | Tampilkan pesan backend apa adanya (sudah berbahasa pengguna, lihat `validation-matrix.md`) |
| Kirim ganda | Tombol simpan dikunci selama permintaan berjalan |
| Data basi | Detail dimuat ulang setelah setiap perintah berhasil |
| Batas pembayaran | Detail Menunggu Pembayaran menampilkan "Batas bayar: 20 Okt 2026 09.00" |

## 5. Privasi dan Aksesibilitas

- NIK dan No. Telp di hasil lookup ditampilkan tersamar sebagian (misalnya `3174********0001`),
  mengikuti pola tampilan pasien yang sudah ada. Bila belum ada polanya: `DEV_DISCRETION`.
- Alasan pembatalan dan catatan tidak ditampilkan di daftar, hanya di detail.
- Formulir dapat dipakai dengan papan ketik, dan label isian terbaca pembaca layar.

## 6. Matriks Wewenang UI

| ID | Area | Owner | Status | Ruang | Bukti |
|---|---|---|---|---|---|
| `CRM-FE-001` | Nama bagian dan menu | Yoga Aji Pratama | `approved` | CRM → Daftar Membership. Pendaftaran lewat tombol di daftar, tanpa menu sendiri (diubah 2026-10-16) | PDF poin 1; `CRM-DEC-033` |
| `CRM-FE-002` | Hak tampil menu | Yoga Aji Pratama | `approved` | Hanya pemegang `PatientMembership : Read` | `CRM-DEC-011` |
| `CRM-FE-003` | Route, tata letak, kolom, filter, halaman vs modal | — | `DEV_DISCRETION` | Ikuti konvensi | — |
| `CRM-FE-004` | Isian formulir | Yoga Aji Pratama | `approved` | Pasien, tingkat, catatan | `CRM-DEC-022`, `023` |
| `CRM-FE-005` | Pakai ulang halaman yang ada | Yoga Aji Pratama | `approved` | Diperluas, bukan dibuat ulang | `CRM-DEC-017` |
| `CRM-FE-006` | Bentuk dialog batal/verifikasi/upgrade | — | `DEV_DISCRETION` | Wajib memuat alasan (batal/verifikasi) dan tingkat tujuan (upgrade) | `VAL-10`, `VAL-14` |

## 7. Ketergantungan Uji

Uji E2E memakai server frontend standalone yang menunjuk backend lokal dengan migration
`ExtendPatientMembershipLifecycle` sudah diterapkan, serta akun dengan izin
`PatientMembership : *` tanpa role Administrator (`AT-24`). Aktivasi end-to-end menunggu S2.
Sampai saat itu, uji status Aktif memakai jalur verifikasi data lama (`AT-27`, `AT-28`).

---

# Revisi 1b — Rekap Iuran Membership (2026-12-03, `approved`)

| Field | Nilai |
|---|---|
| Status | **`approved` oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`)**. Revision 1 di atas tetap berlaku |
| Frontend SHA | `f1e568ec1` |
| Masukan | `CRM-FE-001` (diubah `CRM-DEC-043`), `CRM-FE-006` (rekap), `CRM-DEC-036` s.d. `050`, `contracts/api-contract.md` `v3` |

Catatan penomoran: decision log memakai `CRM-FE-006` untuk Rekap Iuran Membership. Matriks
revision 1 di atas juga memakai `CRM-FE-006` untuk bentuk dialog. Di revisi ini bentuk dialog
disebut `CRM-FE-006 (dialog, rev 1)`, dan `CRM-FE-006` tanpa keterangan berarti rekap.
Penomoran ulang dirapikan pada pass blueprint berikutnya.

## 1b.1 Kebutuhan Layar

| Kebutuhan | Dasar | Yang sudah ada | Perubahan |
|---|---|---|---|
| Menu **Rekap Iuran Membership** di grup CRM | `CRM-FE-001`, `CRM-DEC-043` | Grup `healthServicesCrm` dengan satu anak (`menu-items.jsx:4899-4912`) | Tambah anak kedua bersyarat `{ resource: "PatientMembership", action: "ReadFeeRecap" }`. Pemegang izin rekap saja tetap melihat grup CRM berisi satu menu (`filterMenuItemsByPermission` sudah mendukung). Urutan: sesudah Daftar Membership (`CRM-FE-001` menyebut urutan itu) |
| Halaman Rekap Iuran Membership | `CRM-FE-006` | Tidak ada. Halaman kasir "Tagihan Iuran Membership" milik Billing **tidak** dipakai karena izinnya milik Billing | Baru. Satu baris per pendaftaran |
| Rincian pembayaran per baris | `CRM-DEC-037`, `048` | Pola rincian di halaman tagihan kasir | Baru. Bentuknya (baris dibuka, drawer, atau modal) `DEV_DISCRETION` |
| Unduh Excel | `CRM-DEC-044` | Pola unduh di layar Finance | Baru |
| Dialog batal di detail membership | `CRM-ASM-001`, `CRM-DEC-046` | `patient-membership-action-dialog.jsx` | Untuk Menunggu Pembayaran yang sudah dibayar sebagian: tampilkan peringatan "Dana Rp 1.000.000 sudah diterima. Setelah dibatalkan, dana tercatat Perlu Refund dan dikembalikan lewat Kasir." Nominal dari ringkasan tagihan di detail |
| Bagian tagihan di detail membership | `CRM-DEC-042` | `patient-membership-fee-charge-section.jsx` | Tampilkan label "Pembayaran Dibalik" bila `feeCharge.hasReversal` |

## 1b.2 Isi Halaman Rekap

**Filter wajib** (`CRM-FE-006`):

| Filter | Bawaan | Pilihan |
|---|---|---|
| Jenis | **Baru** | Baru, Perpanjangan, Upgrade, Semua Jenis |
| Dasar tanggal | **Tanggal Daftar** | Tanggal Daftar, Tanggal Lunas |
| Rentang tanggal | Bulan berjalan (WIB) | Rentang bebas |

**Filter tambahan** (`DEV_DISCRETION` untuk tampil atau tidak): Status Bayar (termasuk "Belum Ada
Tagihan"), Status Membership, Tingkat, Tanda (Ketidaksesuaian, Perlu Refund, Pembayaran Dibalik),
dan pencarian. Pilihan diambil dari `GET /admin/fee-recap/filters/metadata`, termasuk daftar
tingkat. Halaman **MUST NOT** memanggil endpoint master tingkat, karena staf Finance dengan izin
rekap saja tidak punya izinnya.

**Kolom wajib** (`CRM-DEC-037`, `039`, `048`): No. Membership, No. Tagihan, Pasien (nama + No. RM),
Tingkat, Jenis, Tanggal Daftar, Nominal, Sudah Dibayar, Sisa, Batas Bayar, Tanggal Lunas,
**Status Bayar**, **Status Membership**, dan Tanda. Urutan kolom, lebar, dan warna `DEV_DISCRETION`.
Nama kasir **tidak** ditampilkan.

**Tanda** ditampilkan sebagai label teks, tidak hanya warna:

| Tanda | Label | Contoh keterangan saat diarahkan kursor / dibaca pembaca layar |
|---|---|---|
| `isMismatch` (a) | "Tidak Sesuai" | "Lunas tetapi membership belum aktif" |
| `isMismatch` (b) | "Tidak Sesuai" | "Membership berjalan tetapi iuran tidak lunas" |
| `isRefundPending` | "Batal – Perlu Refund Rp 1.000.000" | — |
| `hasReversal` | "Pembayaran Dibalik" | — |

**Ringkasan total** di atas atau bawah tabel memakai `totals` dari respons (seluruh baris yang
cocok filter, bukan hanya halaman). Contoh: "15 pendaftaran · Nominal Rp 36.000.000 · Sudah
dibayar Rp 31.200.000 · Perlu refund 1 (Rp 1.000.000)".

**Tautan ke detail membership** hanya aktif bagi pemegang `PatientMembership : Read`. Bagi
pemegang izin rekap saja, nomor membership tampil sebagai teks biasa, supaya tidak berakhir
di halaman 403.

## 1b.3 Data yang Dikonsumsi

| Data | Endpoint | Catatan |
|---|---|---|
| Pilihan filter dan bawaan | `GET /admin/fee-recap/filters/metadata` | Dimuat sekali saat halaman dibuka |
| Rekap | `GET /admin/fee-recap` | Kirim filter apa adanya. Tanggal sebagai `yyyy-MM-dd` tanpa jam, karena backend menafsirkan sebagai WIB |
| Rincian | `GET /admin/fee-recap/{membershipId}/payments` | Dimuat saat baris dibuka, tidak di depan |
| Unduh | `GET /admin/fee-recap/export` | `responseType: blob`. Nama berkas: `Content-Disposition` tidak terbaca lintas origin, jadi pakai nama cadangan berformat sama dengan server: `rekap-iuran-membership_<daftar|lunas>_<yyyyMMdd>-<yyyyMMdd>.xlsx` |

## 1b.4 Penanganan Keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Indikator muat standar. Filter tetap dapat diubah |
| Kosong | "Tidak ada pendaftaran pada rentang ini." Dengan dasar Tanggal Lunas tambahkan: "Pendaftaran yang belum lunas tidak ikut pada dasar tanggal lunas." |
| Gagal | Pesan dari `ApiResponse` dan tombol Coba Lagi |
| 403 | Halaman tidak berizin standar project |
| Unduh 400 (rentang > 12 bulan) | Tampilkan pesan backend apa adanya |
| Unduh berjalan | Tombol Unduh dikunci sampai selesai (cegah unduhan ganda) |
| Data basi | Rekap tidak menyimpan cache lintas kunjungan halaman. Muat ulang setiap kali filter berubah atau halaman dibuka |
| Rincian gagal | Pesan di dalam rincian saja. Tabel tidak ikut gagal |

## 1b.5 Privasi dan Aksesibilitas

- Rekap hanya menampilkan nama dan No. RM (`S6-G-04`). NIK, No. Telp, dan alamat tidak diminta
  dan tidak ditampilkan.
- Berkas unduhan memuat keterangan "Rekap operasional CRM, bukan laporan keuangan resmi" dari
  server. Halaman juga menampilkan kalimat yang sama di dekat tombol Unduh.
- Label status dan tanda berupa teks, sehingga terbaca pembaca layar dan tetap jelas pada
  tampilan tanpa warna.

## 1b.6 Matriks Wewenang UI — Tambahan

| ID | Area | Owner | Status | Ruang | Bukti |
|---|---|---|---|---|---|
| `CRM-FE-001` | Menu CRM | Yoga Aji Pratama | `approved` | Daftar Membership dan Rekap Iuran Membership | `CRM-DEC-043` |
| `CRM-FE-006` | Rekap Iuran Membership | Yoga Aji Pratama | `approved` | Kolom wajib, dua status + tanda, filter Jenis (bawaan Baru) dan dasar tanggal (bawaan daftar), unduh Excel | `CRM-DEC-036` s.d. `044`, `048` |
| `CRM-FE-007` | Rute halaman rekap, tata letak, urutan kolom, filter tambahan, bentuk rincian, warna label | — | `DEV_DISCRETION` | Ikuti konvensi. Saran: rute di luar `.../patient-memberships/` (misalnya `/health-services/patient-management/membership-fee-recap`), karena penyorotan menu memakai awalan path dan dapat menyorot Daftar Membership | `CRM-FE-006` menyerahkan tata letak ke pengembang |

## 1b.7 Ketergantungan Uji

- Akun uji tanpa role Administrator dengan izin `ReadFeeRecap` saja (meniru staf Finance), dan
  akun dengan `Read` + `ReadFeeRecap` (petugas CRM). Pasang lewat Role Access dengan membaca set
  izin lebih dulu, karena POST menimpa seluruh set.
- Data uji: satu pendaftaran tiap kombinasi Belum Dibayar, Dibayar Sebagian, Lunas, Batal
  berdana, dan satu tender dibalik. Tender dibalik dapat dibuat lewat alur pembalikan kasir yang
  sudah ada.
- Uji tanda (b) untuk pembalikan dapat dilakukan sebelum `DEC-CRM-007`, karena membership tetap
  Aktif setelah tender dibalik (`CRM-CONF-010`).
