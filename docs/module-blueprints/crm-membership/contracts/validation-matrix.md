# Matriks Validasi — CRM Membership

| Field | Nilai |
|---|---|
| Contract version | `v1`, status `approved` (Yoga Aji Pratama, 2026-10-13) |
| Owner | Yoga Aji Pratama |
| Masukan | `CRM-DEC-003` s.d. `CRM-DEC-028`, `03-domain-architecture.md` `INV-01` s.d. `INV-11` |

| ID | Aturan | Berlaku pada | Kondisi gagal | Pesan bagi pengguna | Kode |
|---|---|---|---|---|---|
| `VAL-01` | Pasien wajib ada, aktif, dan ber-No. RM (`CRM-DEC-003`) | Daftar baru | Pasien tidak ditemukan/nonaktif | "Pasien tidak ditemukan atau tidak aktif. Daftarkan pasien lebih dulu." | 404 |
| `VAL-02` | Tingkat wajib aktif dan bertipe Silver/Gold/Platinum/Executive (`CRM-DEC-006`) | Daftar baru, upgrade | Tingkat Regular/Corporate/Family/Other atau nonaktif | "Tingkat ini tidak bisa dipilih untuk pendaftaran membership." | 400 |
| `VAL-03` | Nominal iuran tingkat harus lebih dari 0 | Daftar baru, perpanjangan, upgrade | `AnnualFeeAmount = 0` | "Nominal iuran tingkat Gold belum diisi. Hubungi admin master data." | 409 |
| `VAL-04` | Pasien tidak boleh punya membership Aktif saat daftar baru (`INV-01`) | Daftar baru | Sudah ada Aktif | "Pasien sudah member Gold sampai 12 Okt 2027. Gunakan perpanjangan atau upgrade." | 409 |
| `VAL-05` | Paling banyak satu Menunggu Pembayaran (`INV-03`) | Daftar baru, perpanjangan, upgrade | Sudah ada Menunggu | "Pasien ini sudah punya pendaftaran yang menunggu pembayaran (MBR-2610-000123)." | 409 |
| `VAL-06` | Nomor member dari sistem (`CRM-DEC-023`) | Daftar baru, perpanjangan, upgrade | Request membawa `memberNumber` | Field diabaikan, tidak ada pesan | — |
| `VAL-07` | Perpanjangan hanya dalam jendela 30 hari (`CRM-DEC-024`) | Perpanjangan | Hari ini < tanggal akhir − 30 | "Perpanjangan baru bisa mulai 12 Sep 2027." | 409 |
| `VAL-08` | Belum ada Terjadwal (`INV-02`) | Perpanjangan | Sudah ada Terjadwal | "Perpanjangan untuk periode berikutnya sudah dibayar." | 409 |
| `VAL-09` | Upgrade hanya ke `PriorityLevel` lebih tinggi (`AG-04`) | Upgrade | Tingkat sama/lebih rendah | "Upgrade hanya ke tingkat yang lebih tinggi dari Gold." | 409 |
| `VAL-10` | Alasan pembatalan wajib 10–500 karakter (`CRM-DEC-013`) | Batal | Kosong/terlalu pendek | "Tulis alasan pembatalan minimal 10 karakter." | 400 |
| `VAL-11` | Kategori batal hanya `PatientRequest` atau `InputError` dari petugas | Batal | Kategori lain | "Pilih alasan: permintaan pasien atau salah input." | 400 |
| `VAL-12` | Refund salah input hanya bila manfaat belum terpakai (`CRM-DEC-013`) | Batal `InputError` | Diskon sudah dipakai | "Diskon membership ini sudah dipakai pada kunjungan 14 Okt 2026, sehingga pembatalan salah input dengan refund tidak tersedia." | 409 |
| `VAL-13` | Verifikasi hanya untuk status Perlu Verifikasi | Verifikasi | Status lain | "Membership ini tidak sedang menunggu verifikasi." | 409 |
| `VAL-14` | Diakui wajib dengan periode sah: mulai ≤ akhir, panjang ≤ `ValidityMonths` | Verifikasi `Accept` | Periode kosong/terbalik/terlalu panjang | "Periode yang diakui tidak sah. Tanggal mulai harus sebelum tanggal akhir dan maksimal 12 bulan." | 400 |
| `VAL-15` | Diakui tidak boleh bertabrakan dengan Aktif lain milik pasien (`INV-01`) | Verifikasi `Accept` | Sudah ada Aktif | "Pasien sudah punya membership aktif. Tolak data lama ini atau batalkan yang aktif lebih dulu." | 409 |
| `VAL-16` | Catatan maks 250 karakter, tidak untuk status akhir | Ubah catatan | Terlalu panjang/status akhir | "Catatan maksimal 250 karakter." / "Membership yang sudah berakhir tidak bisa diubah." | 400 / 409 |
| `VAL-17` | `expectedRowVersion` harus sama dengan data terkini | Semua perintah ubah | Berbeda | "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi." | 409 |
| `VAL-18` | Pasien, tingkat, periode tidak bisa diubah (`CRM-DEC-022`) | Semua | Klien lama memanggil `PUT` | "Fitur ubah membership sudah tidak tersedia. Gunakan upgrade atau pembatalan." | 410 |
| `VAL-19` | Kiosk tidak boleh membuat (`CRM-DEC-018`) | `POST /`, `/kiosk` | Dipanggil | Rute tidak ada | 404 |
| `VAL-20` | Iuran lunas setelah `PaymentDueAt` ditolak (`CRM-DEC-014`) | `ConfirmFeePaidAsync` | Lewat batas | "Pendaftaran sudah batal karena tidak dibayar 7 hari. Proses sebagai pengembalian." (ke billing) | 409 |
| `VAL-21` | Kabar lunas ganda tidak mengaktifkan dua kali | `ConfirmFeePaidAsync` | `chargeReferenceId` sama sudah diproses | Dianggap berhasil tanpa perubahan | 200 |
| `VAL-22` | Pencarian minimal 3 karakter | `GET /admin/patient-lookup` | Kata kunci < 3 | "Ketik minimal 3 karakter No. RM, NIK, atau No. Telp." | 400 |

Semua pembandingan tanggal memakai tanggal kalender WIB (`INV-11`). Contoh `VAL-07`: tanggal
akhir 12 Okt 2027, jendela 30 hari, sehingga perpanjangan diterima mulai 12 Sep 2027 00.00 WIB.

---

# Revisi `v2` — Rekap Iuran dan Sisi CRM Tagihan Iuran (2026-12-03)

| Field | Nilai |
|---|---|
| Contract version | `v2`, status **`approved`** (`v1` tetap berlaku) |
| Owner | Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-12-03 (`CRM-DEC-053`) |
| Masukan | `CRM-DEC-036` s.d. `053`, `S6-G-03`, `S6-G-04`, `02-backend-architecture.md` revisi 1b |

| ID | Aturan | Berlaku pada | Kondisi gagal | Pesan bagi pengguna | Kode |
|---|---|---|---|---|---|
| `VAL-23` | Jenis pendaftaran rekap hanya Baru, Perpanjangan, Upgrade, atau Semua (`CRM-DEC-036`) | `GET /admin/fee-recap`, `/export` | Nilai lain, termasuk `LegacyImport` | "Jenis pendaftaran tidak dikenal. Pilih Baru, Perpanjangan, Upgrade, atau Semua." | 400 |
| `VAL-24` | Tanggal awal tidak boleh setelah tanggal akhir | Rekap dan unduhan | `startDate` > `endDate` | "Tanggal awal harus sebelum atau sama dengan tanggal akhir." | 400 |
| `VAL-25` | Rentang unduhan paling lama `FeeRecapExportMaxDays` (bawaan 366 hari) (`S6-G-03`) | `GET /admin/fee-recap/export` | Rentang lebih panjang | "Rentang unduhan paling lama 12 bulan. Persempit tanggal lalu unduh lagi." | 400 |
| `VAL-26` | Kata kunci pencarian 3–100 karakter | Rekap dan unduhan | Kurang dari 3 atau lebih dari 100 | "Ketik minimal 3 karakter nomor membership, nomor tagihan, No. RM, atau nama pasien." | 400 |
| `VAL-27` | Batal ditolak bila tagihan sudah Lunas tetapi membership masih Menunggu Pembayaran (aktivasi tertunda) | `POST /admin/{id}/cancel`, batal otomatis (dilewati) | Status tagihan Lunas | "Iuran sudah lunas dan aktivasi sedang disinkronkan. Pembatalan tidak dapat diteruskan." | 409 |
| `VAL-28` | Batal berdana sebagian **diizinkan**. Dana tetap di tagihan Billing dan tercatat Perlu Refund (`CRM-DEC-046`, `CRM-ASM-001`). Menggantikan penolakan 409 lama untuk keadaan ini | `POST /admin/{id}/cancel`, batal otomatis | — | "Membership dibatalkan. Dana Rp 1.000.000 yang sudah diterima tercatat Perlu Refund di Kasir." | 200 |
| `VAL-29` | Kabar pembalikan yang sama diproses paling banyak sekali (`INV-13`) | `ApplyFeePaymentReversedAsync` | Riwayat `FEE_PAYMENT_REVERSED` dengan tender yang sama sudah ada | Dianggap berhasil tanpa perubahan (`AlreadyApplied`) | — |
| `VAL-30` | Membership hanya turun bila tagihan **saat diperiksa ulang** tidak lagi Lunas (`INV-13`) | `ApplyFeePaymentReversedAsync` | Tagihan masih Lunas | Tanpa perubahan (`ChargeStillPaid`) | — |
| `VAL-31` | Pembalikan tidak boleh menghasilkan dua Menunggu Pembayaran atau dua Terjadwal (`INV-03`). Pendaftaran turunan dari membership Aktif yang dibalik dibatalkan lebih dulu (`CRM-DEC-051`) | `ApplyFeePaymentReversedAsync` | Perpanjangan Terjadwal dibalik saat ada Menunggu lain yang bukan turunannya | Tanpa perubahan (`NeedsReview`), dicatat log peringatan (`DSN-CRM-05`) | — |
| `VAL-32` | Identitas pasien di rekap hanya nama dan No. RM (`S6-G-04`) | Rekap, rincian, unduhan | — | — | — |

Contoh `VAL-25`: unduh 1 Jan–31 Des 2026 (365 hari) diterima. Unduh 1 Des 2025–31 Des 2026
(396 hari) ditolak 400.

---

# Revisi `v3` — Modul Customer Relationship Management (2026-12-15)

| Field | Nilai |
|---|---|
| Contract version | `v3`, status **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). `v1`, `v2` tetap berlaku untuk membership |
| Owner | Yoga Aji Pratama. `approved_by` — / `approved_at` — |
| Masukan | `CRM-DEC-056` s.d. `077`, `CRM-ASM-006`, `007`, `03-domain-architecture.md` `INV-CRM-01` s.d. `27`, `G-04` s.d. `G-08` (`PROPOSED`) |

`VAL-17` (`expectedRowVersion`) berlaku juga untuk seluruh perintah ubah revisi 2. Semua pembandingan
tanggal memakai kalender WIB.

| ID | Aturan | Berlaku pada | Kondisi gagal | Pesan bagi pengguna | Kode |
|---|---|---|---|---|---|
| `VAL-33` | Pelapor Pasien wajib menunjuk pasien yang ada (`CRM-DEC-068`) | Catat pengaduan | `patientId` kosong atau tidak ditemukan | "Pilih pasien pelapor dari pencarian No. RM, NIK, atau telepon." | 400 |
| `VAL-34` | Pelapor Keluarga/pengunjung wajib nama, hubungan, dan kontak. Pelapor anonim tidak boleh membawa identitas | Catat pengaduan | Isian kosong, atau anonim berisi nama | "Isi nama, hubungan dengan pasien, dan kontak pelapor." / "Pengaduan anonim tidak boleh berisi nama atau kontak pelapor." | 400 |
| `VAL-35` | Uraian pengaduan 10–4000 karakter | Catat, koreksi | Terlalu pendek atau panjang | "Tulis uraian pengaduan minimal 10 karakter." | 400 |
| `VAL-36` | Saluran Media sosial wajib tautan unggahan | Catat pengaduan | Tautan kosong | "Cantumkan tautan unggahan media sosial." | 400 |
| `VAL-37` | Waktu diterima tidak di masa depan dan paling lama 7 hari ke belakang | Catat pengaduan | Di luar rentang | "Waktu diterima harus antara 7 Des 2026 dan sekarang." | 400 |
| `VAL-38` | Kategori wajib aktif | Catat, koreksi | Kategori nonaktif | "Kategori ini sudah tidak dipakai. Pilih kategori lain." | 400 |
| `VAL-39` | Pengaduan lanjutan menunjuk satu induk berstatus Selesai (`INV-CRM-11`) | Catat pengaduan | Induk belum Selesai | "Pengaduan PGD-000010 belum selesai. Lanjutkan penanganannya, jangan buat pengaduan lanjutan." | 409 |
| `VAL-40` | Tingkat tidak dapat diturunkan dari Merah selama Diduga IKP terpasang (`INV-CRM-08`) | Ubah tingkat | Penurunan saat IKP | "Pengaduan bertanda Diduga IKP harus tetap Merah. Lepas tanda IKP lebih dulu bila memang bukan insiden." | 409 |
| `VAL-41` | Pengaduan bernama hanya dapat Selesai setelah penyampaian hasil tercatat. Pengaduan anonim wajib keterangan penutupan (`INV-CRM-09`, `CRM-DEC-068`) | Tutup | Hasil belum disampaikan, atau keterangan anonim kosong | "Catat cara dan waktu penyampaian hasil ke pelapor sebelum menutup." / "Isi keterangan penutupan pengaduan anonim." | 409 / 400 |
| `VAL-42` | Pengaduan Selesai tidak dapat diubah (`INV-CRM-11`) | Semua perintah atas pengaduan Selesai | Status Selesai | "Pengaduan ini sudah selesai. Bila pelapor mengeluh lagi, buat pengaduan lanjutan." | 409 |
| `VAL-43` | Pengalihan unit hanya sebelum unit menjawab (`G-04`) | Alihkan | Sudah ada jawaban unit yang menunggu atau diterima | "Unit sudah menjawab. Kembalikan jawaban bila perlu, jangan alihkan unit." | 409 |
| `VAL-44` | Alasan wajib 10–1000 karakter: ubah tingkat, alihkan, kembalikan jawaban, pasang/lepas IKP, koreksi isi | Perintah terkait | Alasan kosong atau pendek | "Tulis alasan minimal 10 karakter." | 400 |
| `VAL-45` | Satu kedatangan satu jawaban (`INV-CRM-14`). Undangan Diisi, Kedaluwarsa, atau Dibatalkan tidak dapat diisi | Buka di tablet, kirim jawaban | Sudah diisi atau tidak berlaku | Tablet: "Kunjungan ini sudah disurvei." (409). Publik: "Tautan survei tidak berlaku. Terima kasih atas waktu Anda." (404) | 409 / 404 |
| `VAL-46` | Semua pertanyaan wajib terisi | Kirim jawaban | Ada yang kosong | "Mohon jawab semua pertanyaan bertanda bintang." | 400 |
| `VAL-47` | Nilai dalam rentang: skala 1–4, NPS 0–10, teks ≤ 2000 | Kirim jawaban | Di luar rentang | "Nilai jawaban tidak sah." | 400 |
| `VAL-48` | Kuesioner yang sudah punya jawaban tidak dapat diubah. Aktivasi hanya untuk Draf yang punya pertanyaan, dengan nomor unsur IKM yang unik (`INV-CRM-26`) | Ubah, aktifkan kuesioner | Melanggar | "Kuesioner ini sudah dipakai. Buat versi baru untuk perubahan." | 409 |
| `VAL-49` | Calon pasien ditautkan ke tepat satu pasien yang ada, dan hanya bila belum berstatus akhir (`INV-CRM-01`, `02`) | Tautkan | Sudah tertaut, berstatus akhir, atau pasien tidak ada | "Calon pasien ini sudah tertaut ke pasien RM 00-12-34." | 409 |
| `VAL-50` | Calon pasien wajib nama, satu kontak, dan sumber. Kontak yang dipakai calon pasien lain atau pasien hanya menghasilkan peringatan (`G-08`) | Catat, ubah | Isian minimum kosong | "Isi nama, sedikitnya satu kontak, dan sumber." Peringatan: "Nomor ini juga dipakai calon pasien CPS-000031." | 400 / 201 + peringatan |
| `VAL-51` | Tidak Berminat wajib alasan. Status akhir tidak dapat diubah | Ubah status | Alasan kosong, atau status akhir | "Tulis alasan calon pasien tidak berminat." / "Status calon pasien ini sudah final." | 400 / 409 |
| `VAL-52` | Pengingat Selesai wajib hasil, Dibatalkan wajib alasan. Hanya Terbuka yang dapat diambil. Hanya pengambil (atau pemegang `Reassign`) yang menyelesaikan tugas berstatus Diambil. Status akhir tidak dapat diubah (`INV-CRM-17`) | Perintah pengingat | Melanggar | "Tulis hasil tindak lanjut." / "Tugas ini sudah diambil Rina." / "Tugas ini sudah selesai." | 400 / 409 |
| `VAL-53` | Penyusun tidak boleh menyetujui atau menolak kampanyenya sendiri (`INV-CRM-19`) | Setujui, tolak | Pelaku = penyusun | "Kampanye yang Anda susun harus disetujui orang lain." | 403 |
| `VAL-54` | Isi pesan dan segmen hanya dapat diubah saat Draf atau Ditolak (`INV-CRM-20`) | Ubah kampanye | Status lain | "Kampanye yang sudah diajukan tidak dapat diubah. Minta penyetuju menolaknya lebih dulu." | 409 |
| `VAL-55` | Kampanye memakai sedikitnya satu saluran berisi. Tanggal selesai kegiatan ≥ tanggal mulai | Simpan, ajukan | Tanpa saluran, teks kosong, atau tanggal terbalik | "Isi teks email atau WA untuk saluran yang dipilih." | 400 |
| `VAL-56` | Tautan WA hanya untuk penerima Menunggu yang masih boleh dihubungi saat itu (`INV-CRM-21`) | Buka WA | Tidak Menunggu, atau gagal `DC-21` | "Penerima ini sudah tidak menyetujui promosi WA dan dikeluarkan dari daftar." | 409 |
| `VAL-57` | Kriteria segmen hanya memuat field administratif yang dikenal (`INV-CRM-23`) | Simpan kampanye, pratinjau | Ada field lain | "Kriteria segmen tidak dikenal: diagnosis." | 400 |
| `VAL-58` | Label profil dan teks kriteria tidak memuat kata pada daftar larangan klinis di pengaturan (`CRM-DEC-056`) | Ubah label, simpan kampanye | Mengandung kata terlarang | "Label tidak boleh berisi istilah klinis seperti 'diabetes'. Gunakan label administratif." | 400 |
| `VAL-59` | Catatan persetujuan promosi wajib diisi bukti cara memperoleh, 5–200 karakter | Beri/cabut persetujuan | Kosong | "Catat cara persetujuan diperoleh, misalnya 'telepon 1 Des'." | 400 |
| `VAL-60` | Jangan dihubungi wajib alasan. Tanda permanen tidak dapat dilepas (`INV-CRM-05`) | Pasang, lepas | Alasan kosong, atau tanda permanen | "Tanda ini dipasang karena permintaan hapus data dan tidak dapat dilepas." | 400 / 409 |
| `VAL-61` | Pemrosesan permintaan hapus wajib konfirmasi nomor permintaan, hanya untuk status Dicatat, dan tidak dapat diulang (`INV-CRM-24`) | Proses, tolak | Teks konfirmasi salah, atau status bukan Dicatat | "Ketik nomor permintaan PHD-0003 untuk memastikan." / "Permintaan ini sudah diproses." | 400 / 409 |
| `VAL-62` | Tablet hanya membuka kedatangan hari ini di departemen petugas (`DSN-CRM-13`) | Daftar dan buka di tablet | Kedatangan unit lain atau hari lain | Tidak tampil di daftar; dibuka langsung: "Kunjungan tidak ditemukan." | 404 |
| `VAL-63` | Periode dashboard dan laporan paling panjang 12 bulan; tanggal awal ≤ akhir | Dashboard, laporan, unduhan | Melanggar | "Pilih periode paling panjang 12 bulan." | 400 |
| `VAL-64` | Pengaturan dalam rentang yang diizinkan (kamus data `MstCrmSetting`). Jam mulai jendela kirim sebelum jam akhir | Ubah pengaturan | Di luar rentang | "Masa berlaku tautan survei harus 1–30 hari." | 400 |
| `VAL-65` | Unit menjawab hanya pengaduan Diteruskan milik departemennya. Penyebab, tindakan, dan penyelesaian masing-masing 10–2000 karakter | Jawab unit | Departemen lain (404), status lain (409), isian pendek (400) | "Pengaduan ini sedang ditinjau CRM dan belum dapat dijawab ulang." | 404 / 409 / 400 |

Contoh `VAL-37`: petugas membuka kotak saran pada Senin 14 Des 2026 dan mencatat surat yang masuk Jumat
11 Des. `receivedAt` 11 Des diterima, dan target dihitung dari 11 Des. Surat bertanggal 1 Des ditolak.
Petugas mencatatnya dengan waktu diterima 14 Des dan menulis tanggal surat di uraian.
