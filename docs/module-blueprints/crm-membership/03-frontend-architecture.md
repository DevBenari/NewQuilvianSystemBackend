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

---

# Revisi 2 — Perluasan Modul CRM (2026-12-15, `approved` `CRM-DEC-080`)

| Field | Nilai |
|---|---|
| Revisi | `2`, **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`) |
| Masukan | `CRM-DEC-054` s.d. `077`, `CRM-FE-007` (`approved`), `CRM-FE-008` (`DEV_DISCRETION`), `CRM-CAP-035` s.d. `037`, kontrak API `v4` |
| Frontend SHA | `e822eaef3` (branch `YogaV2`) |
| Repository target | `QuilvianSystemFrontendDev`. Perubahan frontend hanya dikerjakan bila prompter memintanya |

Dokumen ini adalah kontrak fungsional, bukan desain tampilan.

## R2.1 Hierarki wewenang UI

```text
security/privacy/invariant (CRM-DEC-056, 057, 066, 072, 077; INV-CRM-*)
  -> approved product/UI brief (CRM-FE-007: letak dan urutan menu)
  -> konvensi frontend project (pola daftar/detail, BaseTextField, FilterSelect, ConfirmModal)
  -> DEV_DISCRETION (CRM-FE-008)
```

Batas keras yang tidak boleh dilanggar keputusan pengembang:

1. Tidak ada isi klinis yang tampil, disaring, atau diekspor (`CRM-DEC-056`).
2. Menu tampil per izin baca. Grup CRM hilang bila tidak ada satu pun izin (`CRM-DEC-067`).
3. Tautan lama dua halaman membership tetap berfungsi (`CRM-FE-008`).
4. Rincian bernama dari dashboard dibuka di menu sumber, sehingga backend menu sumber yang memeriksa izin
   (`DSN-CRM-18`).
5. Mode survei di tablet tidak menampilkan navigasi staf (`CRM-DEC-076`).

## R2.2 Menu (`CRM-FE-007`, `EPIC CRM-14`)

| Urutan | Menu | `requiredPermission` | Gelombang |
|---|---|---|---|
| 1 | Dashboard CRM | `CrmDashboard : Read` | `MVP-8` |
| 2 | Profil & Hubungan Pasien | `CrmContactProfile : Read` | `MVP-6` |
| 3 | Calon Pasien & Interaksi | `CrmLead : Read` | `MVP-6` |
| 4 | Pengingat (Follow Up) | `CrmFollowUpTask : Read` | `MVP-5` (`CRM-DEC-078`) |
| 5 | Pengaduan Pasien | Salah satu: `CrmServiceComplaint : Read`, `CrmServiceComplaintUnit : Read`, `ReceiveSuspectedIncident`, `ReceiveEscalation`, `Supervise` | `MVP-5` |
| 6 | Survei Kepuasan Pasien | Salah satu: `CrmSurvey : Read`, `ManageQuestionnaire`, `OpenOnTablet` | `MVP-5` |
| 7 | Daftar Membership | `PatientMembership : Read` (tetap) | Sudah ada, pindah di `MVP-5` |
| 8 | Rekap Iuran Membership | `PatientMembership : ReadFeeRecap` (tetap) | Sudah ada, pindah di `MVP-5` |
| 9 | Program & Kampanye Kesehatan | `CrmCampaign : Read` | `MVP-7` |
| 10 | Laporan & Analisis CRM | `CrmReport : Read` | `MVP-8` |

Menu yang gelombangnya belum dirilis **tidak ditampilkan**, dan tidak memakai halaman "Coming soon".
Pengaturan CRM (kategori, target, kuesioner, jenis kegiatan) ditempatkan sesuai `DEV_DISCRETION`,
misalnya sebagai tab di menu terkait, dengan izin `CrmMasterData : Read`.

Perubahan teknis yang diketahui (`CRM-CAP-035` s.d. `037`):

- Blok `healthServicesCrm` di `src/utils/menu-sidebar/menu-items.jsx` (L5795–5826) dipindah ke bawah
  `label-corporate` (L231).
- `tests/unit/crm-membership-menu.test.mjs` diperbarui. Uji itu sekarang mengunci letak lama.
- Bila URL dua halaman membership ikut dipindah ke `/corporate/...` (`DEV_DISCRETION`), pengalihan
  ditambahkan di `next.config.js` `redirects()`. Sekitar 15 tautan **halaman** diganti, sedangkan path
  **API** yang memiliki segmen sama tidak diganti.
- **Usulan:** pertahankan URL lama dua halaman membership di `MVP-5`. Pilihan ini paling kecil risikonya
  dan tidak butuh pengalihan.

## R2.3 Kebutuhan layar

| Menu | Layar | Isi utama | Aksi | Izin aksi |
|---|---|---|---|---|
| Pengaduan Pasien | Daftar | Nomor, diterima, pelapor (atau "Anonim"), kategori, tingkat berwarna dari master, status, unit, target, tanda Terlambat/IKP/lanjutan | Filter, cari, buat | `Read`, `Create` |
| | Formulir catat | Saluran, jenis pelapor (pasien lewat pencarian; keluarga: nama, hubungan, kontak; anonim: tanpa identitas), uraian, kategori, tingkat, induk lanjutan, Diduga IKP | Simpan | `Create`; IKP butuh `FlagSuspectedIncident` |
| | Detail | Data, linimasa riwayat, jawaban unit, tanggapan awal, penyampaian hasil, induk dan lanjutan | Ubah tingkat, teruskan, alihkan, terima/kembalikan jawaban, tanggapan awal, IKP, rujukan IKP, penyampaian hasil, tutup, tutup duplikat, koreksi isi, buat lanjutan, pasang/lepas Jangan dihubungi bila pelapor pasien (`CRM-DEC-079`) | Per aksi (`permission-audit-matrix.md` `v3`); Jangan dihubungi butuh `CrmContactProfile : Update` |
| | Kotak masuk unit | Pengaduan departemen sendiri, tanpa kontak pelapor | Jawab | `CrmServiceComplaintUnit : Read/Respond` |
| | Daftar Diduga IKP / Eskalasi / Pengawasan | Tanpa identitas pelapor (IKP, eskalasi) | Buka detail bila juga punya `Read` | Izin khusus masing-masing |
| Survei Kepuasan Pasien | Hasil | IKM dan kategori mutu, NPS, jumlah undangan/jawaban per unit/periode/jenis kedatangan | Filter | `CrmSurvey : Read` |
| | Daftar jawaban | Nama pasien, unit, tanggal, skor, tanda skor rendah, tanda Jangan dihubungi | Buka rincian. Di rincian: pasang/lepas Jangan dihubungi (`CRM-DEC-079`) | `CrmSurvey : Read`; Jangan dihubungi butuh `CrmContactProfile : Update` |
| | Undangan | Status, percobaan email | Kirim ulang email | `CrmSurvey : Read` |
| | Kuesioner | Versi per jenis kedatangan | Buat versi, ubah Draf, aktifkan | `ManageQuestionnaire` |
| | Mode tablet | Daftar kedatangan hari ini di unit → "Buka Survei" → formulir layar penuh → "Terima kasih" terkunci | Buka, kirim, keluar (konfirmasi kata sandi petugas, `DSN-CRM-20`) | `OpenOnTablet` |
| | Halaman publik | Formulir dari tautan email, tanpa login, tanpa nama pasien | Kirim | Token |
| Pengingat | Antrean | Jenis, subjek, jatuh tempo, pengambil, tanda APS, status; filter "Milik saya / Belum diambil" | Ambil, selesaikan (dengan interaksi), batalkan, pindahkan, buat manual, selesaikan Periksa cara pulang, pasang/lepas Jangan dihubungi dari detail tugas berpasien (`CRM-DEC-079`) | `CrmFollowUpTask : *`; Jangan dihubungi butuh `CrmContactProfile : Update` |
| Calon Pasien & Interaksi | Daftar dan detail | Data calon pasien, riwayat status, interaksi, persetujuan promosi | Catat (dengan peringatan kontak ganda), ubah, ubah status, Tidak Berminat, saran pasien → tautkan, catat interaksi/koreksi, persetujuan | `CrmLead : *` |
| Profil & Hubungan Pasien | Cari pasien → profil | Identitas dan kontak **baca-saja**, ringkasan membership, kunjungan administratif, interaksi, pengaduan, survei, pengingat, preferensi, label, persetujuan, tanda | Ubah preferensi/label, persetujuan, Jangan dihubungi, Perlu Pembaruan | `CrmContactProfile : *` |
| | Permintaan hapus data | Daftar dan detail beserta pratinjau dampak | Catat, proses (ketik nomor), tolak | `CrmDataErasure : *` |
| Program & Kampanye | Daftar, formulir, detail | Jenis, tanggal, teks email/WA, kriteria segmen, pratinjau jumlah, status, angka penerima/peserta | Simpan, ajukan, setujui/tolak, mulai, selesaikan, batalkan, daftar kerja WA, catat peserta | `CrmCampaign : *` |
| Dashboard CRM | Kartu angka | Per sumber, setiap angka bertautan ke menu sumber dengan filter | Pilih periode | `CrmDashboard : Read` |
| Laporan & Analisis CRM | Katalog dan laporan | Tabel angka per laporan | Filter, unduh Excel | `CrmReport : Read/Export` |

Bentuk formulir (halaman, modal, drawer), kolom, filter tambahan, dan URL baru: `DEV_DISCRETION`
(`CRM-FE-008`).

### Jangan dihubungi di gelombang 1 (`CRM-DEC-079`)

- Detail pengingat, rincian jawaban survei, dan detail pengaduan berpelapor pasien menampilkan label
  "Jangan dihubungi" (beserta "permanen" bila berlaku) dari `patientContactFlags`.
- Tombol "Pasang Jangan dihubungi" atau "Lepas" hanya tampil bagi pemegang `CrmContactProfile : Update`.
  Backend tetap menolak 403 bila tombol dipanggil langsung.
- Pemasangan dan pelepasan memakai dialog konfirmasi dengan alasan wajib. Tanda permanen tidak punya
  tombol Lepas.
- Setelah berhasil, detail dimuat ulang. Pengingat otomatis dan undangan pasien itu baru berubah
  menjadi Dibatalkan setelah putaran scheduler berikutnya. Layar menampilkan "Pengingat dan survei
  yang tertunda untuk pasien ini akan dibatalkan sistem".
- Letak tombol di ketiga layar: `DEV_DISCRETION` (`CRM-FE-008`).

## R2.4 Data dan status yang dikonsumsi

| Hal | Sumber | Aturan tampilan |
|---|---|---|
| Warna dan nama tingkat | `/service-complaints/form-options` (`MstCrmComplaintLevelTarget`) | **MUST NOT** di-hardcode |
| Tanda Terlambat | `isInitialResponseLate`, `isResolutionLate` dari backend | Tidak dihitung ulang di frontend |
| Enum | Dikirim backend sebagai **angka** (tidak ada konverter enum string global) | API tiruan di uji E2E wajib mengirim angka, seperti pada kasus FE-LAB-74 |
| Tautan WA | Diterima dari `POST .../whatsapp-opened`, lalu dibuka di tab baru | Frontend tidak menyusun tautan `wa.me` sendiri (`INV-CRM-22`) |
| Persetujuan per saluran | `CrmConsentStateResponse` | Menampilkan keadaan terkini dan riwayat |
| Identitas pasien | `CrmPatientProfileResponse` | Baca-saja; tidak ada tombol ubah kontak (`AC-P6-12`) |
| Tanda Jangan dihubungi | `patientContactFlags` di tiga detail gelombang 1; `CrmContactFlagsResponse` dari endpoint pasang/lepas | Tidak menampilkan alasan di layar asal. Kirim `rowVersion` dari ringkasan sebagai `expectedRowVersion` |

## R2.5 Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Kerangka daftar atau indikator; tombol aksi nonaktif |
| Kosong | Pesan per menu, misalnya "Belum ada pengaduan pada periode ini." |
| Galat 400 | Pesan backend di dekat isian |
| Galat 403 | "Anda tidak memiliki izin untuk tindakan ini." Untuk rincian dari dashboard: "Anda hanya dapat melihat angka. Minta izin baca menu Pengaduan untuk melihat daftarnya." |
| Galat 404 di kotak masuk unit | "Pengaduan tidak ditemukan." Tidak menyebut departemen lain |
| Galat 409 | Pesan backend, lalu muat ulang detail. Untuk `VAL-17`: "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi." |
| Kirim ganda | Tombol simpan nonaktif selama permintaan berjalan, terutama pada simpan pengaduan, kirim survei, Buka WA, dan proses permintaan hapus |
| Data basi | Detail pengaduan dan antrean pengingat dimuat ulang setelah setiap aksi. Daftar kerja WA dimuat ulang setelah setiap Buka WA |
| Survei publik tidak berlaku | Satu pesan netral untuk semua keadaan token |
| Konfirmasi | Tutup pengaduan, pasang IKP, setujui kampanye, mulai kampanye, batalkan, proses permintaan hapus (mengetik nomor), dan Jangan dihubungi memakai dialog konfirmasi |

## R2.6 Privasi, aksesibilitas, responsif

- Tidak ada isi klinis di layar CRM. Riwayat kunjungan hanya memuat tanggal, jenis, unit/poli, dokter,
  penjamin, dan status.
- Uraian pengaduan, catatan interaksi, dan komentar survei tidak boleh dikirim ke log browser atau
  analitik.
- Mode tablet:
  - huruf besar dan target sentuh ≥ 44 px;
  - bekerja pada layar 768 px ke atas;
  - tanpa navigasi samping;
  - tombol kembali browser tidak keluar dari mode survei.
- Halaman survei publik ramah ponsel (≥ 360 px) dan dapat dibaca pembaca layar: label pada setiap skala,
  dan nilai NPS dapat dipilih dengan papan ketik.
- Warna tingkat selalu disertai teks (Hijau/Kuning/Merah), tidak hanya warna.

## R2.7 Matriks wewenang UI — revisi 2

| Hal | Status | Pemilik |
|---|---|---|
| Letak dan urutan menu CRM | `approved` (`CRM-FE-007`) | Yoga Aji Pratama |
| Menu Pengingat dan tindakan Jangan dihubungi di gelombang 1 | `approved` (`CRM-DEC-078`) | Yoga Aji Pratama |
| Jangan dihubungi di gelombang 1 dari detail pengingat, rincian jawaban survei, dan detail pengaduan berpelapor pasien, tanpa menu Profil | `approved` (`CRM-DEC-079`) | Yoga Aji Pratama |
| Keluar mode tablet dengan kata sandi petugas | `PROPOSED` (`DSN-CRM-20`) | Yoga Aji Pratama |
| URL halaman baru dan lama, bentuk formulir, kolom, filter, sub-menu laporan, letak pengaturan | `DEV_DISCRETION` (`CRM-FE-008`) | Pengembang |
| Warna tingkat | Dari master (`MstCrmComplaintLevelTarget`), nilai awal usulan | Admin CRM |

## R2.8 Ketergantungan uji

| Uji | Butuh |
|---|---|
| Unit menu (`AT-71` s.d. `73`) | `crm-membership-menu.test.mjs` diperbarui |
| E2E pengaduan, survei, pengingat | Backend lokal dengan worker (`Runtime:Role` `All`) atau API tiruan yang mengirim enum sebagai angka; akun dengan izin per peran |
| E2E tablet (`AT-122`) | Akun dengan `OpenOnTablet` di departemen yang dipetakan dari unit layanan, dan kedatangan Completed hari ini |
| E2E dashboard (`AT-106`) | Akun dengan `CrmDashboard : Read` tanpa `CrmServiceComplaint : Read` |
| E2E Jangan dihubungi gelombang 1 (`AT-134`, `AT-135`) | Dua akun: satu dengan `CrmSurvey : Read` dan `CrmContactProfile : Update`, satu dengan `CrmSurvey : Read` saja; jawaban survei bernama |
