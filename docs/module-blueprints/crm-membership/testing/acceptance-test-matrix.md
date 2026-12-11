# Matriks Uji Penerimaan — CRM Membership

| Field | Nilai |
|---|---|
| Revision | `1`, status `draft` |
| Masukan | Acceptance criteria 1–22 di `00-interview-decisions.md`, `contracts/*` v1 |

Jenis uji: **Unit** = service dengan harness InMemory, **Integrasi** = endpoint + Npgsql lokal,
**E2E** = browser terhadap frontend, **Manual** = UAT petugas.

| ID | Requirement | Skenario | Jalur | Jenis | Bukti yang diharapkan |
|---|---|---|---|---|---|
| `AT-01` | AC-1, `VAL-01` | Daftar membership untuk pasien yang tidak ada | Gagal | Integrasi | 404, tidak ada baris baru |
| `AT-02` | AC-2 | Daftar Gold untuk pasien ber-RM | Berhasil | Integrasi | Status `PendingPayment`, nomor member terbit, `PaymentDueAt` = simpan + 7 hari, riwayat `REGISTERED` |
| `AT-03` | AC-2, J1 | Pasien dengan membership Menunggu Pembayaran dicek resolver | Berhasil | Unit | Resolver menjawab Reguler |
| `AT-04` | AC-3 | `ConfirmFeePaidAsync` pada membership Menunggu | Berhasil | Unit | Aktif, periode = tanggal lunas s.d. +12 bulan − 1 hari, proyeksi pasien terisi |
| `AT-05` | `VAL-21` | Kabar lunas yang sama dikirim dua kali | Gagal (diabaikan) | Unit | Satu baris riwayat `FEE_PAID` saja |
| `AT-06` | AC-4 | Waktu digeser melewati `PaymentDueAt`, proses terjadwal jalan | Berhasil | Unit | `Cancelled` (`Unpaid`), riwayat sumber `System` |
| `AT-07` | `VAL-20` | Kabar lunas datang setelah batal otomatis | Gagal | Unit | 409, status tetap `Cancelled` |
| `AT-08` | AC-5 | Hari setelah tanggal akhir, proses terjadwal jalan | Berhasil | Unit | `Expired`, resolver menjawab Reguler, proyeksi pasien kosong |
| `AT-09` | AC-5, `INV-11` | Pukul 23.30 WIB di hari terakhir | Berhasil | Unit | Resolver masih menjawab Aktif |
| `AT-10` | AC-5, `CRM-DEC-005` | Kunjungan terdaftar sebelum kedaluwarsa, dilayani sesudahnya | Berhasil | Integrasi | Snapshot kunjungan tetap tingkat lama |
| `AT-11` | AC-6, `VAL-04` | Daftar baru untuk pasien yang masih Aktif | Gagal | Integrasi | 409 dengan pesan menyarankan perpanjangan/upgrade |
| `AT-12` | `INV-03` | Dua permintaan daftar bersamaan untuk pasien yang sama | Gagal (satu) | Integrasi (Npgsql) | Satu sukses, satu 409. Tepat satu baris Menunggu |
| `AT-13` | AC-7 | Upgrade Silver ke Gold, lalu iuran lunas | Berhasil | Unit | Silver `Upgraded`, Gold Aktif mulai tanggal lunas |
| `AT-14` | `VAL-09` | Upgrade Gold ke Silver | Gagal | Integrasi | 409 |
| `AT-15` | AC-8, `VAL-10` | Batal tanpa alasan | Gagal | Integrasi | 400 |
| `AT-16` | AC-8 | Batal permintaan pasien | Berhasil | Integrasi | `Cancelled` (`PatientRequest`), tanpa permintaan refund |
| `AT-17` | `VAL-12` | Batal salah input setelah diskon terpakai | Gagal | Integrasi (setelah S2) | 409 |
| `AT-18` | AC-9 | Lookup No. Telp yang dipakai dua pasien | Berhasil | Integrasi | Dua baris dengan status masing-masing, tanpa pilihan otomatis |
| `AT-19` | AC-10 | Akun admisi tanpa `PatientMembership : Create` memanggil `POST /admin` | Gagal | Integrasi | 403 |
| `AT-20` | AC-11, `VAL-02` | Daftar dengan tingkat Corporate | Gagal | Integrasi | 400 |
| `AT-21` | AC-12, AC-21 | Kunjungan pribadi member Gold lalu asuransi ditambahkan sebelum final | Berhasil | Integrasi (billing, setelah persetujuan) | Diskon dicabut, riwayat diskon tercatat |
| `AT-22` | AC-13 | Akun kiosk memanggil `POST /kiosk` | Gagal | Integrasi | 404 |
| `AT-23` | AC-13 | Kiosk mencari nomor member Aktif | Berhasil | Integrasi | Pasien ditemukan |
| `AT-24` | AC-14 | Petugas CRM (bukan Administrator) dengan izin Create membuka daftar dan mendaftar | Berhasil | E2E | Halaman tampil dan pendaftaran sukses |
| `AT-25` | AC-15, `VAL-18` | Klien lama memanggil `PUT /admin/{id}` | Gagal | Integrasi | 410 |
| `AT-26` | AC-16 | Request daftar membawa `memberNumber` "ABC" | Berhasil (diabaikan) | Integrasi | Nomor member dari sistem, bukan "ABC" |
| `AT-27` | AC-17 | Migration data lama | Berhasil | Integrasi (lokal) | Semua baris lama `NeedsVerification`, proyeksi pasien kosong, riwayat `LEGACY_FLAGGED` |
| `AT-28` | `VAL-15` | Akui data lama untuk pasien yang sudah punya Aktif | Gagal | Integrasi | 409 |
| `AT-29` | AC-18 | Perpanjangan Gold setelah kedaluwarsa (daftar baru tingkat sama) | Berhasil | Integrasi | Diterima. Tidak ada penolakan "tier yang sama" |
| `AT-30` | AC-19, `VAL-07` | Perpanjangan 40 hari sebelum habis | Gagal | Integrasi | 409 dengan tanggal buka jendela |
| `AT-31` | AC-19 | Perpanjangan 11 hari sebelum habis lalu lunas | Berhasil | Unit | `Scheduled` dengan periode tersambung, lalu Aktif otomatis pada hari H |
| `AT-32` | AC-20 | Upgrade saat ada Terjadwal | Berhasil | Unit | Terjadwal `Cancelled` (`SupersededByUpgrade`) + permintaan refund |
| `AT-33` | AC-22 | Tagihan pribadi member Gold berisi konsultasi, obat, item ad-hoc | Berhasil | Integrasi (billing) | Diskon hanya pada konsultasi dan obat |
| `AT-34` | `CRM-DEC-028` | Rawat inap pribadi member Gold berisi obat dan kamar | Berhasil | Integrasi (billing) | Obat didiskon, kamar tidak |
| `AT-35` | `VAL-17` | Dua petugas membatalkan membership yang sama hampir bersamaan | Gagal (satu) | Integrasi | Satu sukses, satu 409 "baru saja diubah" |
| `AT-36` | `CRM-CAP-016` | Pasien kedaluwarsa dilihat di nurse station dan antrean RJ | Berhasil | Integrasi | Keduanya menampilkan Reguler |
| `AT-37` | `CRM-DEC-007` | Pasien Platinum triage Hijau dan pasien Reguler triage Merah di IGD | Berhasil | Manual | Urutan IGD tetap Merah lebih dulu |

---

## Revisi 1b — Rekap Iuran dan Sisi CRM Tagihan Iuran (2026-12-03, `approved`, `CRM-DEC-053`)

Masukan: acceptance criteria 23–42 di `00-interview-decisions.md`, `contracts/*` revisi 1b.
AC 32 diuji di Finance setelah `DEC-CRM-009`, sehingga tidak masuk matriks ini. AC 28 dan 31
diuji sisi CRM saja di sini. Bukti sisi Billing/Finance menyusul keputusannya.

| ID | Requirement | Skenario | Jalur | Jenis | Bukti yang diharapkan |
|---|---|---|---|---|---|
| `AT-38` | AC 23, `VAL-23` | Ada Baru, Perpanjangan, Upgrade, dan Data Lama. Rekap dibuka tanpa filter | Berhasil | Integrasi | Hanya jenis Baru. Dengan `registrationType=All`: tiga jenis, tanpa `LegacyImport` |
| `AT-39` | AC 23, `VAL-23` | `registrationType=LegacyImport` | Gagal | Integrasi | 400 |
| `AT-40` | AC 24 | Satu pendaftaran dibayar dua tender, satu dibalik | Berhasil | Integrasi | Satu baris rekap. Rincian berisi dua pembayaran, satu berstatus "Dibalik" |
| `AT-41` | AC 25 | Gold Rp 2.400.000, tender Rp 2.400.000 berhasil lalu dibalik, tender tunai Rp 2.400.000 berhasil | Berhasil | Integrasi | "Sudah Dibayar" = Rp 2.400.000, sama dengan `GET .../membership-fee-charges/{id}` |
| `AT-42` | AC 26, `CRM-ASM-002` | Daftar 30 Nov 16.00 WIB, lunas 2 Des | Berhasil | Integrasi | Muncul di rekap November dengan dasar Tanggal Daftar, dan Desember dengan dasar Tanggal Lunas. Pendaftaran belum lunas tidak muncul pada dasar Tanggal Lunas |
| `AT-43` | AC 39 | Lunas 1 Des 2026 23.30 WIB | Berhasil | Integrasi | Muncul pada filter Tanggal Lunas 1 Des, tidak pada 2 Des |
| `AT-44` | AC 27 (a) | Tagihan Lunas, kabar lunas gagal (port tiruan), membership Menunggu | Berhasil | Unit | `isMismatch` = true, alasan "Lunas tetapi membership belum aktif" |
| `AT-45` | AC 27 (b) | Membership Aktif jenis Baru, tagihan tidak Lunas | Berhasil | Unit | `isMismatch` = true |
| `AT-46` | AC 27, `CRM-DEC-039` | Membership Lunas yang kemudian Kedaluwarsa, Upgraded, atau dibatalkan permintaan pasien saat Aktif | Gagal (tidak bertanda) | Unit | `isMismatch` = false dan `isRefundPending` = false untuk ketiganya |
| `AT-47` | AC 28, `CRM-DEC-040`, `VAL-28` | Gold dibayar Rp 1.000.000, waktu digeser melewati batas, proses terjadwal jalan | Berhasil | Unit | Membership `Cancelled` (`Unpaid`). Riwayat `UNPAID_CANCELLED` + `REFUND_REQUESTED`. Tagihan tetap Dibayar Sebagian Rp 1.000.000. Rekap "Batal – Perlu Refund Rp 1.000.000" |
| `AT-48` | `VAL-27` | Tagihan Lunas, membership masih Menunggu, batas terlewati | Gagal (dilewati) | Unit | Membership tetap Menunggu. Tidak ada riwayat batal |
| `AT-49` | AC 33, `CRM-ASM-001` | Petugas membatalkan Menunggu yang sudah dibayar Rp 500.000 dengan alasan | Berhasil | Integrasi | 200, membership Dibatalkan, rekap "Perlu Refund Rp 500.000" |
| `AT-50` | AC 33, `VAL-10` | Sama, tanpa alasan | Gagal | Integrasi | 400 |
| `AT-51` | AC 34, `INV-12` | Setelah `AT-47`, coba bayar tagihan itu di kasir | Gagal | Integrasi | Ditolak "Membership tidak lagi menunggu pembayaran". `PaidAmount` tagihan tetap Rp 1.000.000 |
| `AT-52` | AC 29 | Akun tanpa `ReadFeeRecap` memanggil `GET /admin/fee-recap` dan membuka aplikasi | Gagal | Integrasi + E2E | 403. Menu Rekap tidak tampil |
| `AT-53` | AC 29, `CRM-DEC-041` | Akun `ReadFeeRecap` saja membuka rekap, lalu memanggil `GET /admin` | Berhasil lalu Gagal | Integrasi + E2E | Rekap tampil dan grup CRM berisi satu menu. `GET /admin` 403. Nomor membership tidak bertautan |
| `AT-54` | AC 30, `CRM-DEC-044` | Unduh dengan filter Tanggal Lunas 1–31 Des, jenis Semua | Berhasil | Integrasi | Isi berkas = baris rekap untuk filter yang sama. Baris 2 berisi keterangan "bukan laporan keuangan resmi". Satu baris audit berisi filter dan jumlah baris, tanpa nama pasien |
| `AT-55` | `VAL-25` | Unduh rentang 396 hari | Gagal | Integrasi | 400 |
| `AT-56` | AC 38 | Buka rincian pembayaran | Berhasil | Integrasi | Respons tanpa nama kasir, catatan kasir, dan referensi penyedia |
| `AT-57` | AC 31, `CRM-DEC-042` | Kabar pembalikan untuk Gold `New` Aktif (pengirim tiruan) | Berhasil | Unit | `PendingPayment`, batas = pembalikan + 7 hari, periode dan `ActivatedAt` kosong, proyeksi pasien Reguler, riwayat `FEE_PAYMENT_REVERSED` dengan nomor kwitansi |
| `AT-58` | AC 35, `VAL-29` | Kabar yang sama dikirim dua kali | Gagal (diabaikan) | Unit | `AlreadyApplied`, satu baris riwayat |
| `AT-59` | `VAL-30` | Kabar datang saat tagihan sudah Lunas lagi | Gagal (diabaikan) | Unit | `ChargeStillPaid`, tanpa perubahan |
| `AT-60` | AC 36, `CRM-DEC-049` | Upgrade Silver → Gold lunas, lalu dibalik. Silver akhir 30 Apr 2027 | Berhasil | Unit | Gold `PendingPayment`, Silver `Active`, dua riwayat saling merujuk. Lunas ulang: Silver `Upgraded`, Gold Aktif dari tanggal lunas ulang |
| `AT-61` | AC 36 | Sama, tetapi akhir Silver sudah lewat saat dibalik | Berhasil | Unit | Silver `Expired` |
| `AT-62` | AC 37, `CRM-DEC-050` | Perpanjangan `Scheduled` dibalik sebelum mulai | Berhasil | Unit | Perpanjangan `PendingPayment`, Gold Aktif yang berjalan tidak berubah |
| `AT-63` | `DSN-CRM-05`, `VAL-31` | Gold Aktif s.d. 12 Okt 2027, perpanjangan Terjadwal lunas 1 Okt, upgrade Platinum didaftarkan 2 Okt (Menunggu), transfer perpanjangan dibalik 3 Okt | Gagal (tanpa perubahan) | Unit | `NeedsReview`, log peringatan, tanpa riwayat baru. Rekap menandai (b) untuk perpanjangan itu |
| `AT-64` | `CRM-CONF-010` sebelum `DEC-CRM-007` | Tender dibalik lewat alur kasir yang ada, tanpa kabar ke CRM | Berhasil | Integrasi | Rekap menandai "Tidak Sesuai" (b) dan "Pembayaran Dibalik". Rekap tidak mengubah data (`INV-15`) |
| `AT-65` | `INV-15` | Buka dan unduh rekap | Berhasil | Integrasi | Tidak ada perubahan di `MstPatientMembership`, `PatMembershipStatusHistory`, maupun tagihan |
| `AT-66` | `S6-G-04` | Respons rekap dan berkas unduhan | Berhasil | Integrasi | Tidak memuat NIK, No. Telp, maupun alamat |
| `AT-67` | AC 40, `CRM-ASM-003` | Gold Aktif punya perpanjangan Terjadwal lunas. Upgrade Platinum lunas membatalkan perpanjangan (`SupersededByUpgrade`). Pembayaran Platinum dibalik | Berhasil | Unit | Platinum `PendingPayment`, Gold `Active` lagi. Perpanjangan tetap `Cancelled`, tetap bertanda Perlu Refund, tanpa riwayat baru |
| `AT-68` | AC 41, `CRM-DEC-052` | Perpanjangan Gold Aktif sejak 13 Okt 2027, dibalik 20 Okt, lunas ulang 22 Okt | Berhasil | Unit | Setelah dibalik: `PendingPayment`, batas 27 Okt, periode dan `ActivatedAt` kosong, pasien Reguler. Setelah lunas: periode 22 Okt 2027 s.d. 21 Okt 2028 |
| `AT-69` | AC 41, `CRM-ASM-004` | Perpanjangan Terjadwal (mulai 13 Okt 2027) dibalik 10 Okt, lunas ulang 15 Okt | Berhasil | Unit | Periode baru 15 Okt 2027 s.d. 14 Okt 2028. Pasien Reguler 13–14 Okt |
| `AT-70` | AC 42, `CRM-DEC-051`, `VAL-31` | Gold hasil upgrade Aktif, pasien punya perpanjangan Gold Menunggu yang sudah dibayar Rp 500.000. Pembayaran Gold dibalik 12 Nov 2027 | Berhasil | Unit | Dalam satu transaksi: perpanjangan `Cancelled` (`SupersededByReversal`) + riwayat `CANCELLED` dan `REFUND_REQUESTED` ber-`ReferenceId` Gold; Gold `PendingPayment` s.d. 19 Nov 2027; Silver lama dipulihkan bila belum lewat. Rekap: perpanjangan "Batal – Perlu Refund Rp 500.000". Hanya satu Menunggu Pembayaran per pasien |
