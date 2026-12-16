# Kontrak Integrasi — CRM Membership

| Field | Nilai |
|---|---|
| Contract version | `v1`, status `approved` (Yoga Aji Pratama, 2026-10-13) |
| Owner | Yoga Aji Pratama. Titik sentuh: owner `billing-kasir`, owner Registration/rawat jalan |
| Masukan | `03-domain-architecture.md` J1 s.d. J5 |

Semua integrasi bersifat **internal** (satu aplikasi, satu basis data). Tidak ada sistem luar
pada MVP. Notifikasi WhatsApp ditunda (`CRM-OQ-003`).

| ID | Produsen → Konsumen | Tujuan | Bentuk | Sinkron? | Idempotency | Kegagalan | Status |
|---|---|---|---|---|---|---|---|
| `INT-01` | `PatientMembershipStatusResolver` → pendaftaran RJ/IGD/rawat inap | Snapshot tingkat saat kunjungan didaftarkan (`CRM-DEC-005`) | Panggilan service dalam proses | Ya | Baca saja | Gagal baca: kunjungan tetap terdaftar sebagai Reguler, dan kejadiannya dicatat log. Pelayanan tidak boleh tertahan | RJ: **Reuse with adapter** (antrean). IGD/rawat inap: **Rencana**, perlu persetujuan owner Registration (`AG-01`) |
| `INT-02` | Resolver → `OutpatientQueueClassificationService` | Satu aturan member aktif (`CRM-CAP-016`) | Klasifikasi antrean memanggil resolver, bukan query sendiri | Ya | Baca saja | Sama dengan `INT-01` | **Rencana**, amendment ke `rawat-jalan` (`AG-03`) |
| `INT-03` | Resolver → nurse station, kiosk, layar pasien | Tampilan status member | Membaca proyeksi `MstPatient` yang ditulis resolver | Ya | — | Proyeksi disegarkan setiap perpindahan status dan setiap pukul 00.05 WIB | **Rencana** |
| `INT-04` | Membership → Billing | Manfaat diskon (`CRM-DEC-016`, `026`, `027`, `028`) | Billing membaca snapshot kunjungan + persen tingkat, lalu menerapkan diskon saat tagihan difinalkan | Ya | Dihitung ulang sampai final | Snapshot kosong berarti tanpa diskon | **Menunggu persetujuan owner billing** (pertanyaan 5) |
| `INT-05` | Billing → Membership | Kabar iuran lunas | `ConfirmFeePaidAsync(membershipId, chargeReferenceId, paidAt)` | Ya, dalam transaksi pelunasan atau lewat outbox billing | Kunci `chargeReferenceId` unik (`VAL-21`) | Lewat batas 7 hari: ditolak (`VAL-20`), billing memproses pengembalian | **OPEN DECISION** `DEC-CRM-001` |
| `INT-06` | Membership → Billing | Buat / batalkan tagihan iuran, minta refund | Bentuk menunggu billing | — | Satu tagihan aktif dan satu refund per membership | Rekonsiliasi harian membandingkan status membership dengan status tagihan | **OPEN DECISION** `DEC-CRM-001` |
| `INT-07` | Billing → Membership | Apakah manfaat sudah terpakai (`AG-02`) | Kueri: adakah tagihan final berdiskon yang memakai snapshot membership ini | Ya | Baca saja | Bila tidak dapat dipastikan, refund salah input ditolak (fail-closed) | **OPEN DECISION** `DEC-CRM-001` |
| `INT-08` | Waktu → `PatientMembershipLifecycleHostedService` | Kedaluwarsa, mulai Terjadwal, batal tidak dibayar | Hosted service saat start + harian 00.05 WIB | Tidak | Memeriksa status terkini sebelum mengubah. Dijalankan ulang tidak menggandakan riwayat | Satu membership gagal tidak menahan yang lain. Kegagalan dicatat log, dan akan dicoba lagi pada putaran berikutnya | **Rencana** |

## Rekonsiliasi

Sampai `DEC-CRM-001` diputuskan, tidak ada rekonsiliasi dengan billing. Setelah itu, laporan
harian wajib menampilkan dua kelompok: (1) membership Menunggu Pembayaran yang tagihannya sudah
lunas, dan (2) membership Aktif atau Terjadwal tanpa tagihan lunas, kecuali `LegacyImport`.

---

# Revisi `v2` — Port Tagihan Iuran, Rekap, dan Kabar Pembalikan (2026-12-03)

| Field | Nilai |
|---|---|
| Contract version | `v2`, status **`approved`** oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`) untuk sisi CRM. Butir pengirim tetap menunggu owner `billing-kasir` (`DEC-CRM-007`) |
| Owner | Yoga Aji Pratama. Titik sentuh: owner `billing-kasir` (`CRM-DECREQ-002`), Yasmin untuk Finance (`CRM-DECREQ-003`) |
| Masukan | `03-domain-architecture.md` `1b-J`, `02-backend-architecture.md` bagian 12, 15, 17, 20; `CRM-DEC-035`, `042`, `045`, `047` |
| Perubahan atas `v1` | `INT-05` dan sebagian `INT-06` kini **sudah ada di source** (dibangun 19 Okt 2026, diakui `CRM-DEC-045`, ratifikasi billing menunggu `DEC-CRM-001` sisa). `INT-09` s.d. `INT-11` baru |

| ID | Produsen → Konsumen | Tujuan | Bentuk | Sinkron? | Idempotency | Kegagalan | Status |
|---|---|---|---|---|---|---|---|
| `INT-05` (diperbarui) | Billing → Membership | Kabar iuran lunas | `PatientMembershipFeeLinkService.ConfirmFeePaidAsync(membershipId, chargeId, paidAt, actor)`, dipanggil Billing setelah commit pelunasan | Ya, sesudah commit | Riwayat `FEE_PAID` per tagihan (`VAL-21`) | Diulang `RetryUnconfirmedAsync` untuk tagihan lunas sebelum batas bayar | **Sudah ada** (`CRM-CAP-023`) |
| `INT-06` (diperbarui) | Membership → Billing | Buat dan batalkan tagihan iuran | `EnsureChargeAsync`, `CancelChargeAsync` lewat port | Ya, dalam transaksi pendaftaran / batal | Satu tagihan per membership (unik `MembershipId`) | Batal berdana: hasil `PaymentReceived` + Status Bayar Dibayar Sebagian **tidak lagi menghalangi** pembatalan membership. Tagihannya tetap terbuka (`CRM-DEC-046`) | Buat dan batal tanpa dana: **Sudah ada**. Batal berdana sisi CRM: **Rencana**. Pembatalan tagihan berdana di Billing dan refund: **OPEN DECISION** `DEC-CRM-006` |
| `INT-09` | Billing → Membership | Kabar pembayaran iuran dibalik (`J6`) | `ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice)` dalam proses, setelah transaksi pembalikan tersimpan | Ya, sesudah commit | Kunci = `ReversedTenderId` (riwayat `FEE_PAYMENT_REVERSED`, `VAL-29`). Pemeriksaan ulang Status Bayar di bawah kunci pasien (`VAL-30`) | Pengirim mengulang otomatis bila gagal. Pendaftaran turunan ikut batal dalam transaksi yang sama (`CRM-DEC-051`). `NeedsReview` (hanya `DSN-CRM-05`) tidak diulang dan tampak di rekap | Penerima: **Rencana**. Pengirim: **OPEN DECISION** `DEC-CRM-007` |
| `INT-10` | Membership membaca Billing | Rekap iuran (`J7`) | `QueryChargeRecapRows()` (kueri baca yang dapat digabung) dan `GetPaymentLinesAsync(chargeId)` lewat port | Ya | Baca saja | Gagal baca: endpoint rekap 500. Tidak ada salinan, sehingga tidak ada data basi | **Rencana** (perubahan tambahan baca saja di `BillingMembershipFeeService`, diberitahukan lewat `CRM-DECREQ-002` butir F) |
| `INT-11` | Billing → Finance | Surat penerimaan iuran dan pembaliknya (`J8`) | Ditetapkan owner Billing dan Finance | — | Satu penerimaan per tender berhasil, satu pembalik per pembalikan | — | **OPEN DECISION** `DEC-CRM-009`. CRM hanya menjamin nomor membership tidak berubah (`CRM-DEC-023`) |

## Isi `MembershipFeeReversalNotice` (`INT-09`)

| Field | Tipe | Wajib | Isi | Contoh |
|---|---|:---:|---|---|
| `MembershipId` | `uuid` | Ya | Membership pemilik tagihan | — |
| `ChargeId` | `uuid` | Ya | Harus sama dengan `FeeChargeReferenceId` | — |
| `ReversedTenderId` | `uuid` | Ya | Tender yang dibalik. Kunci idempotency | — |
| `SettlementId` | `uuid` | Ya | Settlement tender itu | — |
| `KwitansiNumber` | `string?` | Tidak | Untuk teks riwayat | `KW-2612-000311` |
| `ReversedAt` | `datetimeoffset` | Ya | Waktu pembalikan tersimpan. Dasar batas bayar baru | `2026-12-04T14:00:00+07:00` |

Hasil `MembershipFeeReversalResult.NewPaymentDueAt` wajib dipakai pengirim untuk menyamakan
batas bayar tagihan, supaya kasir dapat menagih ulang (`CRM-DEC-042`).

## Kewajiban pengirim (untuk `DEC-CRM-007`, bukan dibangun CRM)

1. Memanggil setelah transaksi pembalikan tersimpan, dengan pola seperti
   `ConfirmPaidChargeForSettlementAsync`.
2. Mengosongkan `MembershipConfirmedAt` tagihan saat pembalikan membuat tagihan tidak lagi lunas.
   Tanpa ini, pelunasan ulang tidak pernah mengabari CRM karena `ConfirmChargeAsync` melewati
   tagihan yang sudah bertanda konfirmasi.
3. Mengulang otomatis kabar yang gagal.
4. Menyamakan `PaymentDueAt` tagihan dengan `NewPaymentDueAt`.

## Rekonsiliasi — perubahan

Rekonsiliasi kini tersedia di dua tempat dengan pemilik berbeda: daftar kejanggalan Billing
(`GET .../membership-fee-charges/reconciliation`, izin Billing) dan tanda di Rekap Iuran
Membership (izin `ReadFeeRecap`). Arti tanda di rekap mengikuti `02-backend-architecture.md`
bagian 15.3.

---

# Revisi `v3` — Integrasi Modul Customer Relationship Management (2026-12-15)

| Field | Nilai |
|---|---|
| Contract version | `v3`, status **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). `v1`, `v2` tetap berlaku untuk membership |
| Owner | Yoga Aji Pratama. `approved_by` — / `approved_at` — |
| Masukan | `03-domain-architecture.md` revisi 2 bagian 2-J (`J9` s.d. `J17`); `CRM-CAP-046` s.d. `053`, `055`, `056`, `058` |
| Perubahan atas `v2` | Menambah `INT-12` s.d. `INT-20`. Tidak ada integrasi membership yang berubah |

Semua integrasi di bawah **Rencana (belum tersedia)**. CRM tidak mengubah tabel, event, atau endpoint
modul lain. Semua yang dibutuhkan dari modul lain dibaca dari tabel pemiliknya lewat
`ApplicationDbContext` yang sama, tanpa salinan.

| ID | Arah | Isi (`J`) | Cara | Sinkron | Idempotensi | Kegagalan dan pemulihan | Status |
|---|---|---|---|---|---|---|---|
| `INT-12` | Registration, Inpatient → CRM | Kedatangan selesai (`J9`) | `CrmArrivalReader` membaca `RegPatientEncounter` (`Completed`, `CompletedAt`, `SourceEncounterId`) dan `InpEpisode` (`PhysicallyLeftAt`, `DischargeType`) sejak `CrmJobCheckpoint.LastProcessedAt − 10 menit` | Asinkron, tiap putaran scheduler (bawaan 5 menit) | Index unik `EncounterId`/`InpatientEpisodeId` pada undangan, dan `TriggerKey` pada pengingat | Putaran gagal tidak memajukan checkpoint, sehingga putaran berikutnya membaca ulang. IGD baru dinilai sesudah `ScheduledSendAt`, agar kunjungan rawat inap hasil transfer sempat terbentuk | **Rencana** |
| `INT-13` | Membership → CRM | Membership berakhir (`J10`) | Membaca `MstPatientMembership` Aktif dengan `ExpiredDate` ≤ hari ini + 30, tanpa pendaftaran Menunggu Pembayaran/Terjadwal berikutnya | Asinkron, harian (putaran pertama sesudah 06.00 WIB) | `TriggerKey` `mbr:{id}:{ExpiredDate}` | Sama | **Rencana** |
| `INT-14` | CRM → Notifikasi staf (HR) | IKP, Terlambat, eskalasi Merah, pengajuan kampanye, peringatan tanpa penerima (`J11`) | `CrmRecipientResolver` → `HrdNotificationService.NotifyUsersAsync(userIds, request)` dengan `Category = "CRM"`, `SourceModule = "CRM"`, `ReferenceType`, `ReferenceId`, dan `DedupKey` | Asinkron, **sesudah commit** | `DedupKey` `crm-{jenis}:{id}[:{varian}]` per penerima | Notifikasi gagal tidak membatalkan perubahan CRM. Kejadian ditandai `RecipientCount = 0` dan dicoba ulang putaran berikutnya. Nol pemegang izin IKP memasang `IncidentRecipientMissing` dan memberi tahu `Supervise` (`CRM-DEC-074`) | **Rencana** |
| `INT-15` | CRM → Email (Platform) | Undangan survei dan pesan kampanye (`J12`) | `CrmEmailDispatcher` → `SmtpEmailSender.SendAsync(EmailMessage)` | Asinkron, scheduler | Satu `CrmEmailAttempt` per percobaan. Undangan hanya dikirim saat Menunggu; penerima kampanye hanya saat Menunggu atau Gagal | `Failed` → undangan tetap Menunggu (dicoba ulang paling banyak 3 kali), penerima menjadi Gagal (coba ulang manual). `Disabled` → tidak dicoba ulang; halaman pengaturan menampilkan "Email dimatikan" | **Rencana** |
| `INT-16` | CRM → WA manual | Daftar kerja `wa.me` (`J13`) | Backend membangun `https://wa.me/{62nomor}?text={teks disetujui, URL-encoded}` setelah `DC-21` lolos | Sinkron, saat petugas menekan | Penerima pindah ke Terkirim manual sekali | `DC-21` gagal → Dikeluarkan, tanpa tautan | **Rencana** |
| `INT-17` | Publik → CRM | Halaman survei bertoken (`J14`) | `CrmSurveyPublicController`, token 32 byte acak (256 bit) dalam Base64Url; disimpan hash SHA-256 | Sinkron | `INV-CRM-14` dijaga index unik `InvitationId` pada jawaban | Batas laju per IP. Path tidak tercatat di log. Jawaban kedua 404 | **Rencana** |
| `INT-18` | Patient Management → CRM | Identitas, kontak, `IsDeceased`, pencarian (`J15`) | `CrmPatientReadService` (kueri sendiri meniru `LookupPatientsAsync`, ditambah `WhatsAppNumber`) | Sinkron baca | — | — | **Rencana** |
| `INT-19` | HR master → CRM | Departemen, unit organisasi, penempatan, kalender, libur (`J16`) | `CrmDepartmentScopeService`, `CrmWorkingDayCalculator` | Sinkron baca | — | Kalender bawaan tidak ada → hanya Sabtu-Minggu yang dikecualikan, dengan peringatan di pengaturan (`DSN-CRM-17`) | **Rencana** |
| `INT-20` | CRM → modul lain | Amendment tanpa blokir (`J17`): QR survei di kuitansi dan lembar pulang (`billing-kasir`, `rawat-inap`); cara pulang meninggal (`rawat-inap`); `IsDeceased` otomatis dan tanda Perlu Pembaruan di pendaftaran (`patient-management`); gerbang WA (`platform-notification`) | Dicatat sebagai amendment di blueprint modul pemilik | — | — | Selama belum ada: tablet untuk survei di unit, tugas Periksa cara pulang, `DC-21` menyaring `IsDeceased` manual, daftar kerja WA | **Bukan pekerjaan CRM** |

## Isi pemberitahuan staf (`INT-14`)

| Jenis | Judul | Isi | Tautan |
|---|---|---|---|
| Diduga IKP | "Pengaduan Diduga IKP: PGD-000012" | Unit, waktu kejadian menurut pelapor, uraian pelapor (dipotong 300 karakter). **Tanpa** nama atau kontak pelapor | Halaman daftar Diduga IKP |
| Tanpa penerima IKP | "Belum ada penerima IKP" | "Pengaduan PGD-000012 ditandai Diduga IKP, tetapi tidak ada pemegang izin penerima. Pasang izin di Role Access." | Detail pengaduan |
| Terlambat | "Pengaduan terlambat: PGD-000012" | Tingkat, unit, target yang dilanggar | Daftar pengawasan |
| Eskalasi Merah | "Pengaduan Merah: PGD-000012" | Kategori, unit, target selesai | Daftar eskalasi |
| Kampanye diajukan | "Kampanye menunggu persetujuan: KMP-0004" | Judul, jumlah sasaran, penyusun | Detail kampanye |

Pemberitahuan tidak pernah memuat diagnosis, nama pasien, maupun nomor kontak.

## Rekonsiliasi — revisi 2

| Pemeriksaan | Cara | Tindakan bila selisih |
|---|---|---|
| Kedatangan selesai tanpa undangan | Laporan pengaturan: kedatangan `Completed`/`PhysicallyLeftAt` 7 hari terakhir tanpa undangan, yang bukan pengecualian `CRM-DEC-071`/`072` | Putaran scheduler berikutnya membentuk undangan. Bila tetap tidak terbentuk, periksa `CrmJobCheckpoint` |
| Pemberitahuan IKP tanpa penerima | Daftar `IncidentRecipientMissing = true` di `/service-complaints/supervision` | Pasang izin `ReceiveSuspectedIncident` lalu pasang ulang tanda (`DedupKey` mencegah kiriman ganda ke penerima lama) |
| Email gagal | `CrmEmailAttempt.Outcome = Failed` per hari | Coba ulang manual atau periksa konfigurasi SMTP |
