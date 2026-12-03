# Matriks Perpindahan Status — CRM Membership

| Field | Nilai |
|---|---|
| Contract version | `v1`, status `approved` (Yoga Aji Pratama, 2026-10-13) |
| Owner | Yoga Aji Pratama |
| Masukan | `03-domain-architecture.md` G, `CRM-DEC-004`, `005`, `012`, `013`, `014`, `021`, `024`, `025` |

Nilai enum `MembershipStatus`: `Active = 1`, `Expired = 2`, `Cancelled = 4`, `Upgraded = 5`,
`PendingPayment = 7`, `Scheduled = 8`, `NeedsVerification = 9`. Nilai `Suspended = 3` dan
`Downgraded = 6` tidak dipakai di MVP (`CRM-OQ-002`). Semua perintah yang menuju status itu
ditolak.

## Perpindahan yang sah

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Daftar baru | `PendingPayment` | Petugas CRM (`PatientMembership : Create`) | Pasien aktif, tidak punya Aktif/Menunggu, tingkat berbayar dengan iuran > 0 | 400/409 sesuai `validation-matrix.md` |
| — | Daftar perpanjangan | `PendingPayment` (`Renewal`) | Petugas CRM | Ada Aktif, tidak ada Terjadwal/Menunggu, hari ini ≥ tanggal akhir − 30 hari | 409 "Perpanjangan baru bisa mulai 12 Sep 2027" |
| — | Daftar upgrade | `PendingPayment` (`Upgrade`) | Petugas CRM | Ada Aktif, tidak ada Menunggu, `PriorityLevel` tingkat baru > tingkat Aktif | 409 |
| `PendingPayment` (`New`/`Upgrade`) | Iuran lunas | `Active` | Billing (S2) lewat `ConfirmFeePaidAsync` | Belum lewat `PaymentDueAt`. Periode = tanggal lunas WIB s.d. + `ValidityMonths` − 1 hari | Ditolak dan dikembalikan ke billing sebagai pengembalian |
| `Active` (lama, saat upgrade lunas) | Upgrade lunas | `Upgraded` | Sistem, dalam transaksi yang sama | — | — |
| `Scheduled` (saat upgrade lunas) | Upgrade lunas | `Cancelled` (`SupersededByUpgrade`), minta refund | Sistem, dalam transaksi yang sama | — | — |
| `PendingPayment` (`Renewal`) | Iuran lunas | `Scheduled` | Billing (S2) | Periode = tanggal akhir Aktif + 1 s.d. + `ValidityMonths` − 1 hari | — |
| `PendingPayment` | Lewat `PaymentDueAt` | `Cancelled` (`Unpaid`) | Sistem terjadwal | — | — |
| `Active` | Tanggal akhir lewat (hari WIB berikutnya) | `Expired` | Sistem terjadwal | — | — |
| `Scheduled` | Tanggal mulai tiba | `Active` | Sistem terjadwal | Diproses setelah yang lama `Expired`, dalam satu transaksi | — |
| `Active` | Batal permintaan pasien | `Cancelled` (`PatientRequest`) | Petugas CRM (`PatientMembership : Cancel`) | Alasan wajib. Tanpa refund. Terjadwal milik pasien ikut dibatalkan dengan refund (`CRM-DEC-025`) | 400 |
| `Active` | Batal salah input | `Cancelled` (`InputError`) | Petugas CRM | Alasan wajib. Refund hanya bila manfaat belum terpakai (`AG-02`, menunggu S2) | 409 bila manfaat sudah terpakai: "Diskon membership ini sudah dipakai, refund tidak tersedia" |
| `Scheduled` | Batal (pasien/salah input) | `Cancelled`, refund penuh | Petugas CRM | Alasan wajib | 400 |
| `PendingPayment` | Batal oleh petugas (`CRM-DEC-029`) | `Cancelled` (kategori yang dipilih) | Petugas CRM | Alasan wajib. Tagihan iuran dibatalkan | 400 |
| `NeedsVerification` | Diakui | `Active` | Petugas CRM (`PatientMembership : Verify`) | Periode sah, tanggal akhir ≥ hari ini, tidak bertabrakan dengan Aktif lain | 409 |
| `NeedsVerification` | Diakui dengan tanggal akhir sudah lewat | `Expired` | Petugas CRM | Periode sah | — |
| `NeedsVerification` | Ditolak | `Cancelled` | Petugas CRM | Alasan wajib | 400 |
| (status apa pun) | Ubah catatan | (tetap) | Petugas CRM (`PatientMembership : Update`) | Bukan status akhir | 409 untuk status akhir |

## Perpindahan yang tidak sah (ditolak dengan 409)

| Dari | Upaya | Alasan penolakan |
|---|---|---|
| `Expired`, `Upgraded`, `Cancelled` | Perintah apa pun selain baca | Status akhir. Gunakan pendaftaran baru |
| `Active`, `Scheduled` | Mengubah pasien, tingkat, atau periode | `CRM-DEC-022` |
| (siapa pun selain billing) | `PendingPayment` → `Active`/`Scheduled` | Aktivasi hanya dari pelunasan (`CRM-DEC-004`, `019`) |
| `Active` | Upgrade ke tingkat sama atau lebih rendah | `AG-04`. Turun tingkat tidak tersedia di MVP |
| `Active` | Perpanjangan kedua saat sudah ada Terjadwal | `INV-02` |
| (apa pun) | Menuju `Suspended` atau `Downgraded` | Tidak dipakai di MVP |
| `PendingPayment` | Iuran lunas setelah lewat `PaymentDueAt` | `CRM-DEC-014`: pasien daftar ulang |

## Contoh berurutan

| Waktu (WIB) | Kejadian | Gold #1 | Gold #2 |
|---|---|---|---|
| 13 Okt 2026 09.00 | CRM mendaftarkan | `PendingPayment` | — |
| 13 Okt 2026 10.15 | Iuran lunas | `Active` 13 Okt 2026 s.d. 12 Okt 2027 | — |
| 1 Okt 2027 08.00 | CRM mendaftarkan perpanjangan | `Active` | `PendingPayment` (`Renewal`) |
| 1 Okt 2027 08.30 | Iuran lunas | `Active` | `Scheduled` 13 Okt 2027 s.d. 12 Okt 2028 |
| 13 Okt 2027 00.05 | Proses terjadwal | `Expired` | `Active` |

---

# Revisi `v2` — Batal Berdana dan Pembalikan Pembayaran (2026-12-03)

| Field | Nilai |
|---|---|
| Contract version | `v2`, status **`approved`** (`v1` tetap berlaku) |
| Owner | Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-12-03 (`CRM-DEC-053`) |
| Masukan | `03-domain-architecture.md` `1b-G`, `CRM-DEC-040`, `042`, `046`, `047`, `049` s.d. `052`, `CRM-ASM-001`, `003`, `004`; `02-backend-architecture.md` bagian 15.5, 15.6, 17 |
| Dampak kompatibilitas | `Upgraded` tidak lagi status akhir mutlak. Status itu hanya dapat kembali ke `Active`/`Expired` lewat pemulihan `INV-14` |

## Perpindahan sah — tambahan

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar | Kode riwayat |
|---|---|---|---|---|---|---|
| `PendingPayment` (tagihan Dibayar Sebagian) | Lewat `PaymentDueAt` | `Cancelled` (`Unpaid`) | Sistem terjadwal | Tagihan **bukan** Lunas dan tidak ada pembayaran yang sedang diproses. Dana dibiarkan di tagihan | Tagihan Lunas atau ada pembayaran berjalan: dilewati, dicoba lagi pada putaran berikutnya | `UNPAID_CANCELLED` + `REFUND_REQUESTED` |
| `PendingPayment` (tagihan Dibayar Sebagian) | Batal oleh petugas | `Cancelled` (kategori yang dipilih) | Petugas CRM (`PatientMembership : Cancel`) | Alasan wajib 10–500 karakter (`VAL-10`) | Tagihan Lunas: 409 `VAL-27`. Pembayaran berjalan: 409 | `CANCELLED` + `REFUND_REQUESTED` |
| `Active` (`New`) | Kabar pembayaran dibalik | `PendingPayment` | Billing lewat `ApplyFeePaymentReversedAsync` | Tagihan tidak lagi Lunas saat diperiksa ulang (`INV-13`). Pendaftaran turunan milik pasien dibatalkan lebih dulu (`CRM-DEC-051`, baris turunan di bawah) | Tagihan Lunas lagi: tanpa perubahan (`ChargeStillPaid`) | `FEE_PAYMENT_REVERSED` |
| `Active` (`Upgrade`) | Kabar pembayaran dibalik | `PendingPayment` | Billing | Sama. Perpanjangan Terjadwal yang dulu dibatalkan upgrade ini tetap Batal (`CRM-ASM-003`) | — | `FEE_PAYMENT_REVERSED` |
| `Active` (`Renewal`, perpanjangan yang sudah berjalan) | Kabar pembayaran dibalik | `PendingPayment` | Billing | Sama seperti `New`. Tidak ada yang dipulihkan. Lunas ulang: periode mulai tanggal lunas (`CRM-DEC-052`, `CRM-ASM-004`) | — | `FEE_PAYMENT_REVERSED` |
| `PendingPayment` atau `Scheduled` (pendaftaran turunan dari membership `Active` yang dibalik) | Ikut pembalikan induk | `Cancelled` (`SupersededByReversal`) | Sistem, satu transaksi dengan pembalikan induk | Dana yang sudah masuk tercatat Perlu Refund (`CRM-DEC-051`) | — | `CANCELLED` (+ `REFUND_REQUESTED` bila berdana) |
| `Upgraded` (membership lama, ditutup oleh upgrade di atas) | Ikut pemulihan | `Active` bila `ExpiredDate` ≥ hari ini WIB, selain itu `Expired` | Sistem, satu transaksi dengan baris di atas | `INV-14`: riwayat `UPGRADED` terbaru merujuk membership upgrade itu | Tidak dirujuk: tidak dipulihkan | `UPGRADE_REVERTED` |
| `Scheduled` (`Renewal`) | Kabar pembayaran dibalik sebelum periode mulai | `PendingPayment` | Billing | Tagihan tidak lagi Lunas. Periode Aktif yang berjalan tidak disentuh (`CRM-DEC-050`). Bila dilunasi ulang setelah periode lama habis, periode mulai tanggal lunas (`CRM-ASM-004`) | `NeedsReview` bila ada Menunggu lain (`DSN-CRM-05`) | `FEE_PAYMENT_REVERSED` |
| `PendingPayment` (setelah dibalik) | Iuran lunas lagi | `Active` / `Scheduled` | Billing lewat `ConfirmFeePaidAsync` | Belum lewat batas bayar **baru**. Untuk upgrade, membership lama ditutup `Upgraded` lagi | Lewat batas baru: `VAL-20` | `FEE_PAID` + `ACTIVATED`/`SCHEDULED` |

Pada setiap pembalikan: `PaymentDueAt` = waktu pembalikan + 7 hari, periode dan `ActivatedAt`
dikosongkan, dan proyeksi pasien disegarkan dalam transaksi yang sama.

## Perpindahan tidak sah — tambahan dan perubahan

| Dari | Upaya | Alasan penolakan / perlakuan |
|---|---|---|
| `Upgraded` | Kembali ke `Active` lewat jalur selain pemulihan `INV-14` | Tetap status akhir untuk semua perintah petugas dan proses terjadwal |
| `Cancelled` (`SupersededByUpgrade`) | Dipulihkan saat upgrade yang membatalkannya dibalik | Tetap status akhir. Dana tetap di jalur refund (`CRM-ASM-003`) |
| `Cancelled`, `Expired`, `PendingPayment`, `NeedsVerification` | Kabar pembayaran dibalik | `NotApplicable`. Contoh: membership sudah Kedaluwarsa, manfaat sudah selesai |
| (petugas mana pun) | Menurunkan atau memulihkan status karena pembalikan | Hanya kabar dari Billing (`CRM-DEC-047`). Tidak ada endpoint |
| `PendingPayment` (tagihan Lunas, aktivasi tertunda) | Batal oleh petugas atau otomatis | Ditolak / dilewati. Aktivasi diselesaikan lewat kabar lunas atau percobaan ulang |

## Contoh berurutan — upgrade dibalik

| Waktu (WIB) | Kejadian | Silver #1 | Gold #2 |
|---|---|---|---|
| 1 Mei 2026 | Silver lunas | `Active` s.d. 30 Apr 2027 | — |
| 1 Des 2026 09.00 | CRM mendaftarkan upgrade | `Active` | `PendingPayment` (`Upgrade`) |
| 2 Des 2026 10.00 | Transfer lunas | `Upgraded` | `Active` 2 Des 2026 s.d. 1 Des 2027 |
| 4 Des 2026 14.00 | Transfer dibalik, kabar diterima | `Active` s.d. 30 Apr 2027 | `PendingPayment`, batas 11 Des 14.00 |
| 6 Des 2026 11.00 | Lunas tunai | `Upgraded` | `Active` 6 Des 2026 s.d. 5 Des 2027 |
