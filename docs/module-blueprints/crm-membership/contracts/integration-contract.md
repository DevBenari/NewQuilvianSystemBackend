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
