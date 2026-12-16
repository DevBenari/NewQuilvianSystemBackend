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

---

# Revisi `v3` — Modul Customer Relationship Management (2026-12-15)

| Field | Nilai |
|---|---|
| Contract version | `v3`, status **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). `v1`, `v2` tetap berlaku untuk membership |
| Owner | Yoga Aji Pratama. `approved_by` — / `approved_at` — |
| Masukan | `03-domain-architecture.md` revisi 2 bagian 2-G; `CRM-DEC-058` s.d. `077`, `CRM-ASM-006` |

Perpindahan yang tidak tercantum di tabel "sah" ditolak **409** dengan pesan sesuai `VAL-42`, `51`, `52`,
`54`, atau `61`. Setiap perpindahan sah menulis riwayat. Pengaduan menulis ke
`CrmServiceComplaintEvent`, dan aggregate lain menulis ke `CrmStatusHistory`.

## Pengaduan (`CrmComplaintStatus`)

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| (baru) | Catat | Diterima | `CrmServiceComplaint : Create` | `VAL-33` s.d. `39` | 400/409 |
| Diterima | Teruskan | Diteruskan | `CrmServiceComplaint : Update` | Satu departemen aktif | 400 |
| Diteruskan | Alihkan unit | Diteruskan (departemen lain) | `CrmServiceComplaint : Update` | Unit belum menjawab, alasan (`VAL-43`, `44`) | 409 |
| Diteruskan | Unit menjawab | Dijawab | `CrmServiceComplaintUnit : Respond`, departemen sendiri | `VAL-65` | 404/409 |
| Dijawab | Kembalikan jawaban | Diteruskan | `CrmServiceComplaint : Update` | Alasan (`VAL-44`) | 400 |
| Dijawab | Terima jawaban | Dijawab (jawaban Diterima) | `CrmServiceComplaint : Update` | — | — |
| Dijawab | Tutup | Selesai (`Resolved`) | `CrmServiceComplaint : Close` | Jawaban Diterima, dan hasil disampaikan atau keterangan anonim (`VAL-41`) | 409 |
| Diterima, Diteruskan, Dijawab | Tutup sebagai duplikat | Selesai (`Duplicate`) | `CrmServiceComplaint : Close` | Menunjuk induk lain yang bukan dirinya | 400 |

Tindakan berikut **tidak mengubah status** dan sah pada Diterima, Diteruskan, maupun Dijawab:

- ubah tingkat (`VAL-40`, `44`);
- pasang atau lepas Diduga IKP: memasangnya memaksa Merah;
- catat rujukan IKP;
- catat tanggapan awal;
- catat penyampaian hasil;
- koreksi isi.

| Perpindahan tidak sah | Pesan | Kode |
|---|---|---|
| Selesai → status apa pun, termasuk ubah tingkat, koreksi, IKP | `VAL-42` | 409 |
| Diterima → Dijawab (unit menjawab sebelum diteruskan) | "Pengaduan belum diteruskan ke unit Anda." | 404 |
| Diteruskan → Selesai tanpa jawaban unit | "Tunggu jawaban unit sebelum menutup, atau tutup sebagai duplikat." | 409 |
| Unit menutup pengaduan | Tidak ada endpoint | 404 |
| Merah + IKP → tingkat lebih rendah | `VAL-40` | 409 |

## Undangan survei (`CrmSurveyInvitationStatus`)

| Dari | Tindakan | Ke | Siapa | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| (baru) | Bentuk dari kedatangan | Menunggu | Sistem | Bagian 26.1 `02-backend-architecture.md`, `DC-21` | Tidak dibentuk |
| Menunggu | Email terkirim | Terkirim | Sistem | `ScheduledSendAt` lewat, email ada, `DC-21` lolos | Tetap Menunggu; percobaan Gagal tercatat |
| Menunggu, Terkirim | Isi (email, tablet, QR) | Diisi | Pasien; tablet dibuka petugas `OpenOnTablet` | `VAL-45` s.d. `47` | 404/409/400 |
| Menunggu, Terkirim | Lewat `ExpiresAt` | Kedaluwarsa | Sistem | — | — |
| Menunggu, Terkirim | Subjek tidak boleh dihubungi | Dibatalkan | Sistem | Jangan dihubungi, `IsDeceased`, anonimisasi | — |
| Terkirim | Kirim ulang | Terkirim (token baru) | `CrmSurvey : Read` | Belum kedaluwarsa | 409 |

Tidak sah: Diisi, Kedaluwarsa, atau Dibatalkan → status apa pun (409/404, `VAL-45`). Undangan
Menunggu tanpa email tetap dapat diisi lewat tablet.

## Pengingat (`CrmFollowUpTaskStatus`)

| Dari | Tindakan | Ke | Siapa | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| (baru) | Buat otomatis | Terbuka | Sistem | `TriggerKey` belum ada (`INV-CRM-16`) | Diabaikan tanpa galat |
| (baru) | Buat manual | Terbuka | `CrmFollowUpTask : Create` | Subjek boleh dihubungi | 409 |
| Terbuka | Ambil | Diambil | `CrmFollowUpTask : Update` | — | 409 bila sudah diambil |
| Terbuka, Diambil | Pindahkan | Diambil (pengambil baru) | `CrmFollowUpTask : Reassign` | Alasan | 400 |
| Terbuka, Diambil | Selesaikan | Selesai | Pengambil, atau pemegang `Reassign`; tugas Terbuka diambil otomatis | Hasil (`VAL-52`) | 400/409 |
| Terbuka, Diambil | Batalkan | Dibatalkan | Seperti di atas | Alasan (`VAL-52`) | 400 |
| Terbuka, Diambil | Batal otomatis | Dibatalkan (`IsCancelledBySystem`) | Sistem | Penyebab hilang (`DSN-CRM-08`) | — |

Tidak sah: Selesai atau Dibatalkan → apa pun (409).

## Calon pasien (`CrmLeadStatus`)

| Dari | Tindakan | Ke | Siapa | Syarat |
|---|---|---|---|---|
| (baru) | Catat; atau peserta kampanye tanpa No. RM | Baru | `CrmLead : Create`, atau `CrmCampaign : Update` | `VAL-50` |
| Baru | Interaksi pertama tercatat | Dihubungi | Sistem saat interaksi dicatat | — |
| Baru, Dihubungi | Tandai tertarik | Tertarik | `CrmLead : Update` | — |
| Baru, Dihubungi, Tertarik | Tautkan pasien | Menjadi Pasien | `CrmLead : Update` | `VAL-49` |
| Baru, Dihubungi, Tertarik | Tidak berminat | Tidak Berminat | `CrmLead : Update` | Alasan (`VAL-51`) |

Tidak sah: Menjadi Pasien atau Tidak Berminat → apa pun (409, `VAL-51`), dan tertarik → Baru.
Anonimisasi tidak mengubah status.

## Kampanye (`CrmCampaignStatus`)

| Dari | Tindakan | Ke | Siapa | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| (baru) | Susun | Draf | `CrmCampaign : Create` | `VAL-55`, `57`, `58` | 400 |
| Draf | Ajukan | Diajukan | `CrmCampaign : Update` | Pratinjau dihitung | 400 |
| Diajukan | Setujui | Disetujui | `CrmCampaign : Approve`, bukan penyusun | `VAL-53` | 403 |
| Diajukan | Tolak | Ditolak | `CrmCampaign : Approve`, bukan penyusun | Alasan | 400/403 |
| Ditolak | Ubah | Draf | `CrmCampaign : Update` | — | — |
| Disetujui | Mulai | Berjalan | `CrmCampaign : Update` | Penerima dibentuk | — |
| Berjalan | Selesaikan | Selesai | `CrmCampaign : Update` | — | — |
| Draf, Diajukan, Disetujui, Berjalan | Batalkan | Dibatalkan | `CrmCampaign : Update` | Alasan; penerima Menunggu menjadi Dikeluarkan | 400 |

Tidak sah:

- mengubah isi atau segmen sejak Diajukan (`VAL-54`);
- Selesai atau Dibatalkan → apa pun;
- Draf → Disetujui tanpa diajukan.

Ketiganya ditolak 409.

**Penerima kampanye** (`CrmCampaignRecipientStatus`):

- Menunggu → Terkirim (email), Gagal (email), Terkirim manual (WA, `VAL-56`), atau Dikeluarkan (`DC-21`
  gagal, atau kampanye batal);
- Gagal → Terkirim atau Gagal lewat coba ulang;
- Terkirim, Terkirim manual, dan Dikeluarkan adalah status akhir.

## Kuesioner (`CrmQuestionnaireStatus`)

Draf → Aktif (aktivasi; versi Aktif lama → Digantikan dalam transaksi yang sama, `INV-CRM-27`). Tidak sah:
- Aktif → Draf;
- Digantikan → Aktif;
- mengubah versi yang punya jawaban (`VAL-48`).

## Permintaan hapus (`CrmErasureStatus`)

Dicatat → Diproses (`CrmDataErasure : Process`, `VAL-61`), atau Dicatat → Ditolak (alasan). Diproses dan
Ditolak adalah status akhir. Anonimisasi tidak dapat dibatalkan (`INV-CRM-24`).

## Tanda profil kontak

| Tanda | Pasang | Lepas | Tidak sah |
|---|---|---|---|
| Jangan dihubungi | `CrmContactProfile : Update` + alasan; atau sistem lewat permintaan hapus (permanen) | `CrmContactProfile : Update` + alasan, hanya bila tidak permanen | Melepas tanda permanen (`VAL-60`, 409) |
| Perlu Pembaruan | `CrmContactProfile : Update` + catatan (hanya pasien) | Otomatis saat kontak master berubah (`INV-CRM-06`), atau ditutup petugas dengan alasan | Memasang pada calon pasien (400) |

## Contoh berurutan — pengaduan lanjutan

1. 14 Des 09.00: petugas mencatat `PGD-000020` "AC kamar 305 rusak", Kuning, status Diterima. Target
   selesai: Kamis 17 Des 23.59.
2. 14 Des 09.10: pengaduan diteruskan ke departemen Teknik, sehingga statusnya Diteruskan.
3. 14 Des 13.00: Teknik menjawab "AC sudah diperbaiki", sehingga statusnya Dijawab.
4. 14 Des 15.00: CRM menerima jawaban, menelepon pelapor, lalu mencatat penyampaian hasil. Pengaduan
   ditutup Selesai dan tercatat **tepat waktu**.
5. 16 Des 08.00: pelapor mengeluh lagi. Petugas mencoba mengubah `PGD-000020` dan ditolak `VAL-42`.
6. Petugas membuat `PGD-000031` dengan induk `PGD-000020`. Target baru dihitung dari 16 Des. Sejak saat
   itu, `PGD-000020` menampilkan "ada keluhan lanjutan".
