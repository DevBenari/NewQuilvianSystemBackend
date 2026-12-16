# CRM Membership — Arsitektur Domain

## A. Identitas Arsitektur

| Field | Nilai |
|---|---|
| Blueprint ID | `crm-membership` |
| Revision arsitektur | `1` |
| Status | `draft` (belum disetujui owner) |
| Tanggal | 2026-10-13 |
| Scope | Slice `S1a`, `S1b`, `S3`, `S4`, `S5` dari `02-requirement-completeness-assessment.md` revisi 1a. Slice `S2` hanya sebagai kontrak masuk/keluar |
| Kesiapan requirement | `PARTIALLY_READY` (S2 `BUSINESS_DECISION_REQUIRED`) |
| Keputusan yang dipakai | `CRM-DEC-001` s.d. `CRM-DEC-028` (approved, Yoga Aji Pratama, 2026-10-13) |
| Keputusan terbuka | `DEC-CRM-001` (tagihan iuran di billing) |
| Bukti keadaan saat ini | `01-existing-capability-map.md`: audit BE `36422a4d` / FE `9aba9929d`, impact scan BE `1aecf642` / FE `f1e5e273a` |
| Baseline rujukan | Tidak dipakai |
| **Kesiapan arsitektur** | **`DOMAIN_ARCHITECTURE_PARTIAL`** (lihat bagian N) |
| Revisi 2 | 2026-12-15, **`approved`** oleh Yoga Aji Pratama (`CRM-DEC-080`). Perluasan modul CRM (slice `S7`–`S14`, keputusan `CRM-DEC-054` s.d. `077`), context baru `BC-CRM`, konsep `DC-17` s.d. `DC-38`. Kesiapan revisi 2: **`DOMAIN_ARCHITECTURE_READY`** (bagian 2-N) |
| Revisi 1b | 2026-12-03, `draft`. Menambah slice `S6` (Rekap Iuran Membership) dan sisi CRM dari `S2a`/`S2b`/`S2c` dari gerbang revisi 1b. Keputusan `CRM-DEC-029` s.d. `050`. Bukti BE `06e5707c` / FE `f1e568ec1`. Kesiapan tetap `DOMAIN_ARCHITECTURE_PARTIAL` (lihat bagian akhir) |

> Dokumen ini memodelkan **makna bisnis dan kepemilikan**, bukan tabel atau endpoint. Nama
> seperti `MstPatientMembership` disebut hanya untuk menunjuk bukti keadaan saat ini. Bentuk
> fisiknya ditetapkan di `/design-business-module`.

## B. Bahasa Bersama (Ubiquitous Language)

| Istilah | Arti tunggal di modul ini | Bukan |
|---|---|---|
| Membership | Satu periode keanggotaan berbayar milik satu pasien pada satu tingkat | Bukan status pasien. Satu pasien bisa punya banyak membership sepanjang waktu |
| Tingkat (tier) | Silver, Gold, Platinum, atau Executive, beserta persen diskon dan nominal iurannya | "Reguler" bukan tingkat, melainkan ketiadaan membership aktif (`CRM-DEC-006`) |
| Periode | Rentang tanggal kalender WIB, dari tanggal mulai sampai tanggal akhir (inklusif) | Bukan jam UTC |
| Member aktif | Pasien yang pada suatu tanggal WIB punya membership berstatus Aktif dan tanggal itu masuk periodenya | Bukan penanda `IsMember` yang diketik manual |
| Iuran | Uang yang dibayar untuk satu periode membership | Bukan cara bayar tagihan layanan (`CRM-DEC-008`) |
| Manfaat | Diskon per kelompok item dan perlakuan prioritas non-klinis | Tidak pernah mengubah urutan medis (`CRM-DEC-007`) |
| Snapshot tingkat | Tingkat member yang dicatat saat kunjungan didaftarkan dan dipakai sepanjang kunjungan itu | Bukan status member hari ini (`CRM-DEC-005`) |
| Perpanjangan | Membership baru pada pasien yang sama, disambung setelah periode lama (`CRM-DEC-024`) | Bukan pengubahan tanggal akhir membership lama |
| Upgrade | Membership baru pada tingkat lebih tinggi yang langsung mulai saat lunas (`CRM-DEC-012`) | Bukan pengubahan tingkat membership lama |
| Salah input | Pembatalan karena kesalahan petugas, dengan refund bila manfaat belum terpakai (`CRM-DEC-013`) | Bukan berhenti atas permintaan pasien |

## C. Peta Context

| ID | Context | Tanggung jawab | Konsep yang dimiliki | Hubungan |
|---|---|---|---|---|
| `BC-MBR` | **Patient Membership** (Health Services / Patient Management) | Siklus hidup membership, aturan "member aktif", nomor member, riwayat status | `DC-01` s.d. `DC-05`, `DC-08` | Hulu bagi `BC-REG`, `BC-BIL`, `BC-KSK`. Hilir dari `BC-PAT`, `BC-TIER`. Mitra `BC-BIL` untuk iuran (S2) |
| `BC-PAT` | Patient Identity (Patient Management) | Identitas pasien dan No. RM | `DC-06` | Hulu bagi `BC-MBR` |
| `BC-TIER` | Master Tingkat (Administrator / Master Data) | Definisi tingkat, persen diskon, nominal iuran, pengaturan antrean per tingkat | `DC-07` | Hulu bagi `BC-MBR`, `BC-BIL`, `BC-REG` |
| `BC-REG` | Registration & Queue | Pendaftaran kunjungan, antrean, dan snapshot tingkat saat kunjungan didaftarkan | `DC-09` | Hilir dari `BC-MBR` (membaca status) |
| `BC-BIL` | Billing & Cashier | Penerapan diskon pada tagihan. Tagihan, pelunasan, dan refund iuran (menunggu `DEC-CRM-001`) | Diskon terapan, tagihan iuran | Hilir dari `BC-MBR` untuk diskon, hulu bagi `BC-MBR` untuk kabar lunas |
| `BC-KSK` | Kiosk | Pencarian pasien lewat nomor member (baca saja) | — | Hilir dari `BC-MBR` |
| `BC-AUTH` | Platform Authorization | Izin per departemen-posisi | — | Pendukung semua context |

Keputusan ownership: `BC-MBR` tetap berada di Patient Management dengan prefix yang sudah
`ACTIVE` (`CRM-DEC-017`). "CRM" hanya pengelompokan menu di frontend, bukan context tersendiri.

## D. Katalog Konsep Domain

| ID | Nama | Klasifikasi | Pemilik | Ownership | Identitas | Peran / invariant utama | Bukti |
|---|---|---|---|---|---|---|---|
| `DC-01` | Membership | `AGGREGATE_ROOT` | `BC-MBR` | **Extend** (`MstPatientMembership`) | Id internal + nomor member unik buatan sistem | Seluruh siklus hidup. `INV-01` s.d. `INV-11` | `CRM-DEC-003`, `004`, `012`, `017`, `022`, `023`; `CRM-CAP-002` |
| `DC-02` | Periode | `VALUE_OBJECT` | `BC-MBR` | Extend (kini `JoinDate`/`ExpiredDate` bebas isi) | — | Tanggal mulai ≤ tanggal akhir, keduanya tanggal kalender WIB. Ditetapkan sistem, tidak diketik petugas | `CRM-DEC-005`, `024`; `CRM-GAP-008` |
| `DC-03` | Status membership | `REFERENCE_DATA` | `BC-MBR` | **Extend** (`MembershipStatus`) | — | Tambah Menunggu Pembayaran, Terjadwal, Perlu Verifikasi. Suspended/Downgraded tidak dipakai di MVP (`CRM-OQ-002`) | `CRM-DEC-004`, `021`, `024`; `CRM-FACT-004` |
| `DC-04` | Riwayat status | `ENTITY` (di dalam `DC-01`) | `BC-MBR` | **New** | Urutan per membership | Setiap perpindahan status tercatat: dari, ke, pelaku, waktu, alasan, sumber (petugas/sistem/kasir) | `CRM-DEC-013`, `021`, `022`; `CRM-CONF-008` |
| `DC-05` | Alasan pembatalan | `VALUE_OBJECT` | `BC-MBR` | New | — | Kategori: permintaan pasien, salah input, tidak dibayar, digantikan upgrade (untuk Terjadwal), ditambah teks alasan wajib untuk aksi petugas | `CRM-DEC-013`, `014`, `025` |
| `DC-06` | Pasien | `REFERENCE_DATA` (lintas modul) | `BC-PAT` | **Existing** (`MstPatient`) | No. RM | Membership hanya untuk pasien aktif ber-No. RM | `CRM-DEC-003` |
| `DC-07` | Tingkat | `REFERENCE_DATA` | `BC-TIER` | **Extend** (`MstMembershipTier`): tambah nominal iuran | Kode tingkat | Hanya Silver/Gold/Platinum/Executive yang boleh dipilih saat pendaftaran | `CRM-DEC-006`, `015`, `027`; `CRM-CAP-001` |
| `DC-08` | Penentu member aktif | Aturan domain (layanan baca) | `BC-MBR` | **New** sebagai satu-satunya aturan | — | Satu aturan dipakai semua konsumen (lihat bagian J) | `CRM-CAP-004`, `CRM-CAP-016`; `CRM-DEC-005` |
| `DC-09` | Snapshot tingkat kunjungan | `VALUE_OBJECT` milik kunjungan | `BC-REG` | **Existing** untuk antrean RJ (`RegQueue.*Snapshot`). Lokasi untuk IGD/rawat inap ditetapkan saat desain (`AG-01`) | — | Ditulis sekali saat kunjungan didaftarkan, tidak ikut berubah bila status member berubah | `CRM-DEC-005`, `028` |
| `DC-10` | Proyeksi status di pasien | `Adapter/View` | `BC-MBR` (menulis), `BC-PAT` (menyimpan) | **Adapter/View** (`MstPatient.IsMember`, `DefaultMembershipTierId`, `ActivePatientMembershipId`) | — | Bukan sumber kebenaran. Hanya boleh diisi dari `DC-08` dan tidak boleh diketik lewat formulir pasien | `CRM-CAP-004` |
| `DC-11` | Tagihan iuran | `EXTERNAL_CONTRACT` | `BC-BIL` | Menunggu `DEC-CRM-001` | — | Satu tagihan iuran per membership yang Menunggu Pembayaran | `CRM-DEC-019` |
| `DC-12` | Kejadian domain membership | `DOMAIN_EVENT` | `BC-MBR` | New | — | Lihat bagian E | — |

Tidak dimodelkan sebagai konsep terpisah: "kartu member" (`CRM-OQ-004`, ditunda), wallet
(`CRM-DEC-009`), poin dan total belanja (tidak ada keputusan, sehingga kolom yang sudah ada
dibiarkan dan tidak dipakai aturan).

## E. Model Aggregate — `DC-01` Membership

**Batas aggregate:** satu membership beserta periode, status, alasan, dan riwayat statusnya.
Aturan yang melibatkan **beberapa membership milik satu pasien** (`INV-01` s.d. `INV-03`)
dijaga pada tingkat pasien. Konsekuensinya, desain harus menyediakan penguncian per pasien
atau batasan unik bersyarat, agar dua petugas yang menyimpan bersamaan tidak lolos keduanya.

### Invariant

| ID | Invariant | Contoh pelanggaran yang harus ditolak | Dasar |
|---|---|---|---|
| `INV-01` | Paling banyak **satu** membership Aktif per pasien | Silver dan Gold aktif bersamaan | `CRM-DEC-012` |
| `INV-02` | Paling banyak **satu** membership Terjadwal per pasien. Hanya boleh ada bila ada membership Aktif, dan tanggal mulainya = tanggal akhir yang Aktif + 1 hari | Terjadwal mulai 20 Okt padahal Aktif berakhir 12 Okt | `CRM-DEC-024` |
| `INV-03` | Paling banyak **satu** membership Menunggu Pembayaran per pasien (baru, perpanjangan, atau upgrade) | Dua pendaftaran Gold menunggu bayar untuk pasien yang sama | `CRM-DEC-012`; `CRM-GAP-009` |
| `INV-04` | Setelah Aktif atau Terjadwal: pasien, tingkat, dan periode tidak berubah. Hanya catatan yang boleh diubah | Memindahkan Gold dari Dika ke Ibu Sari | `CRM-DEC-022` |
| `INV-05` | Tingkat harus tingkat berbayar yang aktif dan boleh dipilih | Mendaftarkan "Corporate" atau "Regular" | `CRM-DEC-006` |
| `INV-06` | Pasien harus aktif dan ber-No. RM | Pasien yang sudah dihapus | `CRM-DEC-003` |
| `INV-07` | Nomor member dibuat sistem, unik, dan tidak dipakai ulang | Petugas mengetik nomor sendiri | `CRM-DEC-023` |
| `INV-08` | Status hanya berpindah sesuai tabel G | Kedaluwarsa kembali menjadi Aktif | Semua keputusan status |
| `INV-09` | Pembatalan oleh petugas wajib beralasan. Refund hanya untuk salah input tanpa manfaat terpakai, atau untuk Terjadwal | Refund atas permintaan pasien saat Aktif | `CRM-DEC-013`, `025` |
| `INV-10` | Perpanjangan hanya dalam jendela N hari sebelum tanggal akhir (N bawaan 30, dapat diatur) | Perpanjangan 40 hari sebelum habis | `CRM-DEC-024` |
| `INV-11` | Penentuan "aktif pada tanggal X" memakai tanggal kalender WIB | Pukul 23.30 WIB di hari terakhir dianggap sudah habis | `CRM-DEC-005`; `CRM-GAP-008` |

### Tindakan bisnis dan kejadian yang diterbitkan

| Tindakan | Pelaku | Hasil | Kejadian |
|---|---|---|---|
| Daftarkan membership baru | Petugas CRM | Menunggu Pembayaran, nomor member dibuat | `MembershipRegistered` → meminta tagihan iuran (S2) |
| Daftarkan perpanjangan | Petugas CRM | Menunggu Pembayaran (jenis: perpanjangan) | `MembershipRenewalRegistered` |
| Daftarkan upgrade | Petugas CRM | Menunggu Pembayaran (jenis: upgrade) | `MembershipUpgradeRegistered` |
| Terima kabar iuran lunas | Billing (S2) | Baru/upgrade: Aktif. Perpanjangan: Terjadwal | `MembershipActivated` / `MembershipScheduled` (+ `MembershipUpgraded` untuk yang lama, dan pembatalan Terjadwal bila ada) |
| Batal otomatis tidak dibayar | Sistem | Cancelled (tidak dibayar) | `MembershipPaymentExpired` → meminta pembatalan tagihan (S2) |
| Mulai periode Terjadwal | Sistem | Aktif | `MembershipActivated` |
| Kedaluwarsa | Sistem | Kedaluwarsa | `MembershipExpired` |
| Batalkan (permintaan pasien) | Petugas CRM | Cancelled tanpa refund | `MembershipCancelled` |
| Batalkan (salah input) | Petugas CRM | Cancelled, refund bila manfaat belum terpakai | `MembershipCancelled` → meminta refund (S2) |
| Tandai data lama | Sistem (sekali, saat aturan dipasang) | Perlu Verifikasi | `MembershipVerificationRequired` |
| Akui / batalkan data lama | Petugas CRM | Aktif dengan periode sah, atau Cancelled | `MembershipVerified` / `MembershipCancelled` |

Setiap kejadian di atas juga menulis satu baris riwayat status (`DC-04`).

## F. Model Relasi

| Sumber | Tujuan | Makna | Kardinalitas | Wajib? | Arah ownership | Hapus/arsip |
|---|---|---|---|---|---|---|
| Membership | Pasien | Membership dimiliki satu pasien | N : 1 | Wajib | `BC-MBR` merujuk `BC-PAT` | Membership tidak pernah dihapus fisik. Pasien yang dinonaktifkan tidak menghapus riwayat |
| Membership | Tingkat | Membership berada pada satu tingkat | N : 1 | Wajib | `BC-MBR` merujuk `BC-TIER` | Tingkat yang dinonaktifkan tidak mengubah membership yang sudah ada |
| Membership | Membership (yang digantikan) | Upgrade/perpanjangan menunjuk membership sebelumnya | 0..1 : 0..1 | Opsional | Di dalam `BC-MBR` | Rujukan bersifat historis |
| Membership | Riwayat status | Jejak perpindahan status | 1 : N | Minimal satu baris | Bagian dari aggregate | Ikut tersimpan selamanya |
| Membership | Tagihan iuran | Iuran untuk membership ini | 1 : 0..1 aktif | Wajib sebelum Aktif/Terjadwal (kecuali hasil verifikasi data lama) | `BC-BIL` merujuk `BC-MBR` | Mengikuti aturan billing (S2) |
| Kunjungan | Membership | Snapshot tingkat saat kunjungan didaftarkan | N : 0..1 | Opsional (Reguler = kosong) | `BC-REG` merujuk `BC-MBR` | Snapshot tidak berubah |
| Pasien (proyeksi) | Membership aktif | Penunjuk cepat ke membership aktif | 1 : 0..1 | Opsional | Ditulis `BC-MBR` | Diperbarui setiap perpindahan status |

## G. Model Lifecycle / Status

Status awal: **Menunggu Pembayaran**, atau **Perlu Verifikasi** khusus data lama.
Status akhir: **Kedaluwarsa**, **Upgraded**, **Cancelled**.

| Dari | Tindakan | Ke | Wewenang | Prasyarat / invariant | Audit |
|---|---|---|---|---|---|
| — | Daftar baru | Menunggu Pembayaran | Petugas CRM | `INV-03`, `INV-05`, `INV-06`. Pasien tidak punya Aktif (baru) | Riwayat + pelaku |
| — | Daftar perpanjangan | Menunggu Pembayaran | Petugas CRM | Ada Aktif, dalam jendela `INV-10`, belum ada Terjadwal | Riwayat |
| — | Daftar upgrade | Menunggu Pembayaran | Petugas CRM | Ada Aktif, tingkat baru lebih tinggi (urutan tingkat: lihat `AG-04`) | Riwayat |
| Menunggu Pembayaran | Iuran lunas (baru/upgrade) | Aktif | Kabar lunas dari billing | Periode = tanggal lunas s.d. +12 bulan − 1 hari | Riwayat + rujukan tagihan |
| Menunggu Pembayaran | Iuran lunas (perpanjangan) | Terjadwal | Kabar lunas dari billing | `INV-02` | Riwayat + rujukan tagihan |
| Menunggu Pembayaran | 7 hari tanpa lunas | Cancelled (tidak dibayar) | Sistem | — | Riwayat, sumber = sistem |
| Aktif | Tanggal akhir lewat | Kedaluwarsa | Sistem | — | Riwayat |
| Aktif | Upgrade lunas | Upgraded | Kabar lunas dari billing | Bersamaan dengan Aktif yang baru | Riwayat + rujukan pengganti |
| Aktif | Berhenti (pasien) | Cancelled | Petugas CRM | Alasan wajib, tanpa refund | Riwayat + alasan |
| Aktif | Salah input | Cancelled | Petugas CRM | Alasan wajib. Refund hanya bila manfaat belum terpakai (cek ke billing) | Riwayat + alasan + rujukan refund |
| Terjadwal | Periode lama berakhir | Aktif | Sistem | — | Riwayat |
| Terjadwal | Upgrade lunas / berhenti / salah input | Cancelled, refund penuh | Sistem (upgrade) / Petugas CRM | Alasan wajib untuk aksi petugas | Riwayat + rujukan refund |
| Perlu Verifikasi | Diakui | Aktif | Petugas CRM | Periode sah diisi, tidak melanggar `INV-01` | Riwayat + alasan |
| Perlu Verifikasi | Ditolak | Cancelled | Petugas CRM | Alasan wajib | Riwayat + alasan |

Perpindahan yang tidak ada di tabel ditolak, misalnya Kedaluwarsa ke Aktif atau Cancelled ke
Aktif. Pembukaan ulang (reopen) tidak ada. Yang ada adalah pendaftaran baru.

**Contoh perjalanan lengkap:** Ibu Sari didaftarkan Gold pada 13 Okt 2026 dan berstatus
Menunggu Pembayaran. Iuran lunas di hari yang sama, sehingga Aktif 13 Okt 2026 s.d. 12 Okt
2027. Pada 1 Okt 2027 ia memperpanjang dan lunas, sehingga perpanjangan berstatus Terjadwal
untuk 13 Okt 2027 s.d. 12 Okt 2028. Pada 13 Okt 2027 pukul 00.00 WIB, Gold lama menjadi
Kedaluwarsa dan yang Terjadwal menjadi Aktif.

## H. Tanggung Jawab Authorization

| Tindakan | Siapa | Dasar |
|---|---|---|
| Mendaftarkan (baru, perpanjangan, upgrade), membatalkan, memverifikasi data lama, mengubah catatan | Petugas CRM/Marketing dengan izin membership yang sesuai, diberikan lewat Role Access per departemen-posisi | `CRM-DEC-011`, `018`; `CRM-GAP-011` |
| Melihat daftar dan detail membership | Petugas CRM | `CRM-DEC-011` |
| Melihat status member pasien (baca saja) | Admisi RJ/IGD, nurse station, dokter, kasir, sesuai izin modul masing-masing | `CRM-DEC-011` |
| Mencari pasien lewat nomor member | Akun kiosk (baca saja) | `CRM-DEC-018` |
| Membuat membership dari kiosk | **Tidak ada yang boleh** | `CRM-DEC-018` |
| Mengaktifkan setelah lunas | Hanya lewat kabar lunas billing, bukan tombol petugas | `CRM-DEC-004`, `019` |
| Kedaluwarsa, batal otomatis, mulai Terjadwal | Sistem terjadwal | `CRM-DEC-005`, `014`, `024` |
| Menyetujui refund iuran | **Belum diputuskan** (pertanyaan 4 di permintaan billing) | `DEC-CRM-001` |

String izin persisnya ditetapkan di desain. Arsitektur ini tidak menetapkan departemen atau
posisi tertentu.

## I. Model Audit / Histori

| Kejadian | Yang harus tercatat | Dasar |
|---|---|---|
| Setiap perpindahan status | Status lama, status baru, pelaku (pengguna atau "sistem"), waktu, alasan, sumber (petugas/kasir/sistem), rujukan tagihan atau refund bila ada | `CRM-DEC-013`, `022` |
| Perubahan catatan | Nilai lama, nilai baru, pelaku, waktu | `CRM-DEC-022` |
| Verifikasi data lama | Keputusan (diakui/ditolak), periode yang diakui, alasan, pelaku | `CRM-DEC-021` |
| Diskon dicabut atau diterapkan karena penjamin berubah | Dicatat oleh billing: penjamin lama dan baru, nilai diskon, waktu | `CRM-DEC-026` (milik `BC-BIL`) |

Catatan keadaan saat ini: logger aplikasi tidak menyimpan objek data tambahan. Jejak audit
yang wajib harus berupa data riwayat (`DC-04`), bukan log.

## J. Model Integrasi

### J1. Satu aturan "member aktif" (menutup `CRM-CAP-016`)

| Aspek | Ketentuan |
|---|---|
| Pemilik aturan | `BC-MBR` (`DC-08`) |
| Isi aturan | Pada tanggal WIB `X`, pasien adalah member aktif bila ada membership berstatus Aktif dengan `mulai ≤ X ≤ akhir` dan tingkatnya aktif. Selain itu, pasien adalah Reguler |
| Konsumen | Pendaftaran RJ/IGD/rawat inap (snapshot), klasifikasi antrean RJ (`OutpatientQueueClassificationService`), nurse station, kiosk, billing |
| Keadaan saat ini | Dua aturan berbeda: proyeksi pasien (`IsActive && IsPrimary`) dan klasifikasi antrean (status + tanggal). Keduanya diselaraskan ke aturan tunggal ini. Klasifikasi antrean menjadi konsumen, bukan pemilik aturan |
| Proyeksi di pasien (`DC-10`) | Boleh dipertahankan untuk tampilan cepat, tetapi hanya ditulis oleh `BC-MBR` saat status berubah dan oleh proses terjadwal harian. Tidak boleh diketik lewat formulir pasien |
| Contoh | Gold berakhir 12 Okt 2027. Pada 13 Okt 2027, semua konsumen menjawab "Reguler". Tidak ada lagi nurse station yang masih menampilkan Gold |

### J2. Snapshot tingkat saat kunjungan didaftarkan

| Aspek | Ketentuan |
|---|---|
| Produsen | `BC-MBR` (aturan J1) |
| Konsumen dan pemilik snapshot | `BC-REG`, saat kunjungan RJ, IGD, atau rawat inap didaftarkan |
| Arah | Baca sinkron saat pendaftaran |
| Kegagalan | Bila penentuan status gagal, kunjungan tetap didaftarkan sebagai Reguler dan kejadian itu tercatat. Pelayanan pasien tidak boleh tertahan oleh membership |
| Celah desain | `AG-01`: snapshot RJ sudah ada di antrean. Lokasi snapshot untuk IGD dan rawat inap belum ada |

### J3. Manfaat diskon ke billing (S4)

| Aspek | Ketentuan |
|---|---|
| Produsen aturan manfaat | `BC-TIER` (persen per kelompok) + `BC-MBR` (snapshot dan aturan) |
| Pelaksana | `BC-BIL` |
| Aturan yang wajib diterapkan billing | Hanya kunjungan pribadi sepenuhnya (`CRM-DEC-016`), semua jenis kunjungan (`CRM-DEC-028`), dihitung ulang mengikuti penjamin saat final (`CRM-DEC-026`), kelompok mengikuti asal item (`CRM-DEC-027`), tingkat dari snapshot kunjungan (`CRM-DEC-005`) |
| Kebutuhan balik | `BC-MBR` perlu tahu apakah manfaat sebuah membership **sudah terpakai** (ada diskon pada tagihan final) untuk aturan refund salah input (`INV-09`) |
| Ketergantungan | Persetujuan owner billing (pertanyaan 5 di permintaan amendment) |

### J4. Iuran (S2, kontrak saja, menunggu `DEC-CRM-001`)

| Arah | Kontrak logis | Idempotency / kegagalan |
|---|---|---|
| `BC-MBR` → `BC-BIL` | "Buat tagihan iuran" untuk satu membership Menunggu Pembayaran | Satu membership paling banyak satu tagihan aktif. Permintaan ulang tidak membuat tagihan kedua |
| `BC-BIL` → `BC-MBR` | "Iuran lunas" (rujukan membership, rujukan tagihan, waktu lunas) | Kabar yang sama diterima dua kali tidak mengaktifkan dua kali. Kabar untuk membership yang sudah batal (lewat 7 hari) ditolak dan dikembalikan ke billing untuk diproses sebagai pengembalian |
| `BC-MBR` → `BC-BIL` | "Batalkan tagihan iuran" saat batal otomatis | Batal yang sudah terjadi tidak diulang |
| `BC-MBR` → `BC-BIL` | "Minta refund iuran" (salah input tanpa manfaat terpakai, atau Terjadwal dibatalkan) | Satu refund per membership |
| Rekonsiliasi | Membership Menunggu Pembayaran yang tagihannya sudah lunas, atau sebaliknya, harus dapat dideteksi | Bentuknya ditetapkan setelah `DEC-CRM-001` |

### J5. Waktu (proses terjadwal)

Tiga pekerjaan berbasis tanggal WIB: kedaluwarsa, mulai periode Terjadwal, dan batal otomatis
7 hari. Ketiganya harus aman bila dijalankan ulang (tidak menggandakan riwayat), dan harus
dapat mengejar ketertinggalan bila server mati semalam.

## K. Dampak Billing

Klasifikasi: **berdampak pada charge**, dengan satu **dependency billing yang belum
terselesaikan**.

| Area | Status |
|---|---|
| Diskon member pada tagihan layanan | Aturan lengkap dan dikonfirmasi (`CRM-DEC-008`, `016`, `026`, `027`, `028`). Pelaksanaannya milik `BC-BIL` dan menunggu persetujuan owner billing |
| Membership bukan cara bayar | Sudah sesuai di source (`CRM-CAP-010`) |
| Tagihan, pelunasan, dan refund iuran | `DEC-CRM-001` terbuka: bentuk tagihan, perlakuan akuntansi (termasuk iuran dibayar di muka hingga 30 hari), dan penyetuju refund |

Arsitektur ini tidak menetapkan tarif, jurnal, atau perlakuan pendapatan.

## L. Dampak Keselamatan Klinis

Klasifikasi: **non-klinis**, dengan satu batasan keselamatan yang mengikat konsumen.

`CRM-DEC-007`: status member tidak boleh dipakai untuk mengurutkan penanganan medis (triage
IGD, urutan tindakan). Antrean RJ boleh memakai status member hanya untuk antrean
administratif, tidak untuk menggeser prioritas klinis. Penentuan "member aktif" (J1) tidak
membawa informasi klinis apa pun.

## M. Celah Arsitektur dan Keputusan Terbuka

| ID | Isu | Jenis | Memblokir |
|---|---|---|---|
| `DEC-CRM-001` | Tagihan iuran, akuntansi, penyetuju refund, dan persetujuan penerapan diskon di billing | Keputusan bisnis (owner billing + Finance) | Slice S2. S4 hanya untuk pelaksanaan di billing |
| `AG-01` | Lokasi snapshot tingkat untuk kunjungan IGD dan rawat inap (`DC-09`) | Desain, wewenang `BC-REG` | Tidak memblokir arsitektur. Diputuskan di `/design-business-module` bersama owner pendaftaran |
| `AG-02` | Cara `BC-MBR` mengetahui "manfaat sudah terpakai" (J3) | Desain kontrak dengan billing | Hanya refund salah input, ikut menunggu S2 |
| `AG-03` | Penyelarasan `OutpatientQueueClassificationService` (milik rawat jalan) ke aturan tunggal J1 | Amendment lintas modul (`rawat-jalan`) | Tidak memblokir. Perilakunya saat ini sudah dekat dengan aturan target |
| `AG-04` | Urutan "lebih tinggi" antar tingkat untuk upgrade. Usulan (`PROPOSED`): Silver < Gold < Platinum < Executive mengikuti `PriorityLevel` di master. Turun tingkat di tengah periode tidak tersedia (`CRM-OQ-002`) | **Ditutup** oleh `CRM-DEC-029` | — |
| `CRM-OQ-010` | Pengenalan item biaya pendaftaran untuk kelompok diskon pendaftaran | Fakta source | Tidak memblokir |

## N. Kesiapan Arsitektur

**`DOMAIN_ARCHITECTURE_PARTIAL`**

| Slice | Kesiapan | Boleh ke `/design-business-module`? |
|---|---|---|
| `S1a` siklus hidup | Siap | Ya. Aktivasi dirancang sebagai penerima kontrak "iuran lunas" (J4) |
| `S1b` perpanjangan Terjadwal | Siap | Ya. Refund Terjadwal ikut S2 |
| `S3` aturan member aktif dan pencarian | Siap | Ya |
| `S4` aturan manfaat diskon | Siap di sisi membership (J3) | Ya, untuk kontrak manfaat dan snapshot. Pelaksanaan di billing menunggu owner billing |
| `S5` otorisasi | Siap | Ya |
| `S2` tagihan iuran | **Terblokir** (`DEC-CRM-001`) | Tidak. Hanya kontrak logis J4 yang dibawa |

Slice siap tidak bergantung pada bentuk teknis S2: membership tetap Menunggu Pembayaran sampai
kontrak "iuran lunas" diterima, apa pun bentuk tagihannya nanti. Karena itu kelima slice
boleh lanjut tanpa menunggu S2.

---

# Revisi 1b — Rekap Iuran dan Sisi CRM dari Tagihan Iuran (2026-12-03)

Bagian ini **menambah**, bukan mengganti, bagian A–N di atas. Bila ada perbedaan, bagian ini
yang berlaku untuk slice yang disebut di sini.

## 1b-A. Scope dan Jejak

| Field | Nilai |
|---|---|
| Slice | `S6` (siap penuh), `S2a` sisi CRM, `S2b` sisi CRM, `S2c` sisi CRM (dua kasus tepi `DEC-CRM-008` dimodelkan sejak pass 5b) |
| Kesiapan requirement | `02-requirement-completeness-assessment.md` revisi 1b |
| Tidak dimodelkan | Pembatalan tagihan berdana dan eksekusi refund di Billing/Finance (`DEC-CRM-006`), pengirim kabar pembalikan di Billing (`DEC-CRM-007`), dan penerimaan resmi serta akuntansi di Finance (`DEC-CRM-009`, `010`) |
| Bukti keadaan saat ini | Impact scan 2026-12-03 (`CRM-CAP-017` s.d. `033`) |
| Baseline rujukan | Tidak dipakai |

## 1b-B. Bahasa Bersama Tambahan

| Istilah | Arti di modul ini | Bukan |
|---|---|---|
| Rekap Iuran Membership | Tampilan baca atas pendaftaran beriuran beserta keadaan tagihannya, untuk operasional CRM | Bukan laporan keuangan dan bukan sumber angka Finance (`CRM-DEC-035`) |
| Status Bayar | Keadaan tagihan iuran menurut Billing: Belum Dibayar, Dibayar Sebagian, Lunas, Dibatalkan | Bukan status membership |
| Dana bersih | Jumlah yang diterima untuk satu tagihan setelah dikurangi pembalikan | Bukan jumlah tender yang dicoba |
| Perlu Refund | Membership sudah Batal, tetapi dana bersih tagihannya masih lebih dari nol dan belum dikembalikan | Bukan status membership tersendiri, dan bukan status tagihan |
| Pembayaran Dibalik | Tagihan yang pernah lunas kehilangan sebagian atau seluruh dananya karena tender dibalik kasir | Bukan pembatalan membership |
| Tanda ketidaksesuaian | Peringatan bila Status Bayar dan status membership tidak sejalan (`CRM-DEC-039`) | Bukan perbaikan otomatis |

## 1b-C. Peta Context — Perubahan

| Context | Perubahan |
|---|---|
| `BC-BIL` | Kini **memiliki** tagihan iuran (`DC-11`, Existing di source, menunggu ratifikasi `DEC-CRM-001` sisa). Juga memiliki dana, alokasi, dan pembalikannya |
| `BC-MBR` | **Mendefinisikan** port `IMembershipFeeChargePort` sebagai lapisan penerjemah (anti-corruption layer) ke `BC-BIL`. `BC-BIL` yang mengimplementasikannya. Rekap (`DC-13`) dimiliki `BC-MBR` sebagai tampilan |
| `BC-FIN` (baru disebut) | Finance Management. Pemilik penerimaan resmi, refund pasien (`FinPatientRefundRequest`), dan laporan shift kasir. Hanya titik sentuh. Seluruh perubahannya terblokir (`DEC-CRM-006`, `009`) |
| `BC-ACC` (baru disebut) | Accounting. Pemilik pengakuan pendapatan dan jurnal. Terblokir (`DEC-CRM-010`) |

Arah ketergantungan yang dipertahankan: **CRM tidak membaca tabel Billing secara langsung, dan
tidak menulis ke Billing.** Semua lewat port. Keadaan saat ini sebaliknya juga terjadi: Billing
membaca tabel membership secara langsung (`BillingMembershipFeeService#QueryRows`). Itu dicatat
sebagai `AG-06`, tidak diperluas, dan tidak dirapikan diam-diam.

## 1b-D. Katalog Konsep — Tambahan dan Perubahan

| ID | Nama | Klasifikasi | Pemilik | Ownership | Peran / invariant | Bukti |
|---|---|---|---|---|---|---|
| `DC-11` | Tagihan iuran | `EXTERNAL_CONTRACT` | `BC-BIL` | **Existing** (`BilMembershipFeeCharge`, `BilMembershipFeeAllocation`). Sebelumnya "menunggu `DEC-CRM-001`" | Satu tagihan per membership. Dana append-only, pembalikan sebagai baris baru | `CRM-DEC-045`; `CRM-CAP-017` |
| `DC-13` | Rekap Iuran Membership | `Adapter/View` (model baca) | `BC-MBR` | **New**, sebagai tampilan. **Tidak dipersistensi** dan tanpa tabel baru | Satu baris per membership beriuran (Baru, Perpanjangan, Upgrade). Identitas baris = identitas membership. `INV-15` | `CRM-DEC-034`, `036`, `037` |
| `DC-14` | Ringkasan tagihan | `VALUE_OBJECT` dari `BC-BIL` | `BC-BIL` (isi), `BC-MBR` (bentuk port) | **Extend** (`MembershipFeeChargeSummary` sudah ada) | Nominal, dana bersih, sisa, Status Bayar, batas bayar, tanggal lunas, penanda pernah dibalik. Dibaca apa adanya (`CRM-DEC-039`) | `CRM-CAP-018` |
| `DC-15` | Rincian pembayaran | `VALUE_OBJECT` dari `BC-BIL` | `BC-BIL` | **Existing** (`MembershipFeePaymentItem`) | Tanggal, cara bayar, nominal, nomor kwitansi, status termasuk dibalik. **Tanpa** nama kasir (`CRM-DEC-048`) | `CRM-CAP-021` |
| `DC-16` | Aturan tanda rekap | Aturan domain (layanan baca) | `BC-MBR` | **New** | Menurunkan tiga tanda dari `DC-01` + `DC-14`: ketidaksesuaian (a)/(b), Perlu Refund, dan Pembayaran Dibalik. Lihat `1b-F` | `CRM-DEC-039`, `040`, `042`, `046` |
| `DC-04` | Riwayat status | `ENTITY` | `BC-MBR` | **Extend** | Sumber `Billing` (sudah ada) dipakai juga untuk pembalikan. Riwayat membawa rujukan settlement yang dibalik | `CRM-DEC-042`, `047` |
| `DC-12` | Kejadian domain | `DOMAIN_EVENT` | `BC-MBR` | Extend | Tambah: pembayaran iuran dibalik diterima, membership lama dipulihkan, membership batal dengan dana | `CRM-DEC-042`, `046`, `049` |

Sengaja **tidak** dibuat:

- **Tabel atau entity rekap.** Semua isinya sudah tersimpan di `DC-01` dan `DC-11`, dan
  salinannya akan basi saat ada pembalikan.
- **Status membership "Perlu Refund".** Uangnya milik Billing (`CRM-DEC-046`). Menyimpan
  penanda di CRM akan membuat dua sumber kebenaran atas satu kewajiban uang.
- **Salinan jumlah dana di membership.**
- **Kategori batal baru.** Batal berdana memakai kategori yang ada: `Unpaid` untuk batal
  otomatis, dan kategori petugas (`PatientRequest`/`InputError`) untuk batal manual.

## 1b-E. Invariant Tambahan

| ID | Invariant | Contoh |
|---|---|---|
| `INV-12` | `BC-MBR` tidak pernah menghapus, mengubah, atau menghitung ulang uang. Dana milik `BC-BIL`. Membership Batal dengan dana bersih > 0 yang belum pernah Aktif, atau dibatalkan karena salah input, terbaca "Perlu Refund" sampai `BC-BIL`/`BC-FIN` mencatat refund (`1b-F`) | Gold batal 20 Okt dengan dana Rp 1.000.000 tetap "Perlu Refund" walaupun CRM tidak menyimpan angka itu |
| `INV-13` | Kabar pembalikan diproses **paling banyak sekali** per pembalikan. Membership hanya turun bila, saat diperiksa ulang di bawah kunci pasien, tagihan memang tidak lagi lunas | Kabar yang sama terkirim dua kali → riwayat tetap satu baris |
| `INV-14` | Pemulihan hanya untuk membership `Upgraded` yang ditutup oleh membership baru yang pembayarannya dibalik. Rujukannya lewat `PreviousPatientMembershipId` yang sudah ada | Silver dipulihkan karena Gold yang menggantikannya dibalik, bukan karena Silver lain milik pasien yang sama |
| `INV-15` | Rekap tidak mengubah data apa pun. Unduhan hanya menambah catatan audit | Membuka atau mengunduh rekap tidak memicu aktivasi, pembatalan, atau sinkronisasi |
| `INV-01` (ditegaskan) | Satu Aktif per pasien tetap berlaku setelah pemulihan, karena membership baru kembali ke Menunggu Pembayaran pada transaksi yang sama | Gold → Menunggu Pembayaran dan Silver → Aktif terjadi bersamaan |

## 1b-F. Aturan Tanda Rekap (`DC-16`)

| Tanda | Kondisi | Dasar |
|---|---|---|
| Ketidaksesuaian (a) | Status Bayar Lunas, tetapi membership Menunggu Pembayaran, atau Batal dengan kategori `Unpaid` | `CRM-DEC-039` |
| Ketidaksesuaian (b) | Membership Aktif atau Terjadwal dari jenis Baru/Perpanjangan/Upgrade, tetapi Status Bayar bukan Lunas | `CRM-DEC-039` |
| Perlu Refund | Membership Batal, dana bersih > 0, **dan** belum pernah Aktif atau dibatalkan karena salah input. Membership Aktif yang dibatalkan atas permintaan pasien tidak bertanda, karena pembatalan itu tanpa refund | `CRM-DEC-013`, `040`, `046`, `053` (`DSN-CRM-02`), `INV-12` |
| Pembayaran Dibalik | Tagihan punya minimal satu alokasi pembalik | `CRM-DEC-042` |

Sebelum kabar pembalikan tersedia (`DEC-CRM-007`), kondisi (b) dan "Pembayaran Dibalik" sudah
**menampakkan** kasus `CRM-CONF-010` di rekap: membership tetap Aktif tetapi tagihan tidak lunas.
Rekap tidak memperbaikinya.

Logika serupa sudah ada di Billing (`EvaluateReview`, `GetReconciliationAsync`; `CRM-CAP-022`).
Pemilik aturan rekap tetap `BC-MBR`. Desain boleh memakai keluaran Billing lewat port selama
artinya sama dengan tabel di atas.

## 1b-G. Lifecycle — Transisi Tambahan

| Dari | Tindakan | Ke | Wewenang | Prasyarat / invariant | Audit |
|---|---|---|---|---|---|
| Menunggu Pembayaran (dana bersih > 0) | 7 hari lewat | Cancelled (`Unpaid`) | Sistem | `INV-12`. Tagihan tidak dibatalkan oleh CRM, dan tetap tidak dapat dibayar karena membership bukan lagi Menunggu Pembayaran | Riwayat, sumber sistem, catatan "dana perlu refund" |
| Menunggu Pembayaran (dana bersih > 0) | Batal oleh petugas | Cancelled | Petugas CRM | Alasan wajib (`CRM-ASM-001`). `INV-12` | Riwayat + alasan |
| Aktif (Baru, atau Upgrade tanpa membership lama yang dapat dipulihkan) | Kabar "pembayaran dibalik" | Menunggu Pembayaran | Kabar dari `BC-BIL` (J6) | `INV-13`. Batas bayar = waktu pembalikan + 7 hari. Periode dikosongkan dan dihitung ulang dari tanggal lunas berikutnya (`CRM-DEC-004`). Proyeksi pasien (`DC-10`) diperbarui | Riwayat, sumber `Billing`, rujukan settlement |
| Aktif (hasil upgrade) | Kabar "pembayaran dibalik" | Menunggu Pembayaran, **dan** membership lama `Upgraded` → Aktif (atau Kedaluwarsa bila akhir asli sudah lewat) | Kabar dari `BC-BIL` | `INV-13`, `INV-14`, `INV-01`. Satu transaksi | Dua baris riwayat dengan rujukan silang |
| Terjadwal | Kabar "pembayaran dibalik" sebelum periode mulai | Menunggu Pembayaran | Kabar dari `BC-BIL` | `INV-13`. Periode Aktif yang berjalan tidak tersentuh (`CRM-DEC-050`) | Riwayat, sumber `Billing` |
| Menunggu Pembayaran (setelah dibalik) | Iuran lunas lagi | Aktif / Terjadwal | Kabar lunas (J4) | Seperti transisi lunas biasa. Untuk upgrade: membership lama ditutup `Upgraded` lagi | Riwayat |

**Perubahan atas bagian G:** `Upgraded` tidak lagi status akhir mutlak. Status itu dapat kembali
ke Aktif **hanya** lewat pemulihan `INV-14`. Larangan "Cancelled ke Aktif" dan "Kedaluwarsa ke
Aktif" tetap berlaku.

**Ditutup pass 5b (`DEC-CRM-008`, `DSN-CRM-01`):**

| Dari | Tindakan | Ke | Wewenang | Prasyarat / invariant | Audit |
|---|---|---|---|---|---|
| Aktif (perpanjangan yang sudah berjalan) | Kabar "pembayaran dibalik" | Menunggu Pembayaran, batas pembalikan + 7 hari | Kabar dari `BC-BIL` | `INV-13`. Periode lama sudah berakhir, jadi tidak ada yang dipulihkan. Lunas ulang: periode mulai tanggal lunas (`CRM-DEC-052`, `CRM-ASM-004`) | Riwayat, sumber `Billing` |
| Menunggu Pembayaran atau Terjadwal (pendaftaran turunan dari Aktif yang dibalik) | Ikut pembalikan induk | Cancelled ("Induk dibalik") | Sistem, satu transaksi dengan pembalikan induk | `INV-01`, `INV-03`, `INV-12`. Dana yang masuk tercatat Perlu Refund (`CRM-DEC-051`) | Riwayat batal ber-rujukan membership induk |
| Cancelled (dibatalkan oleh upgrade) | Upgrade itu dibalik | Tetap Cancelled | — | Status akhir. Dana tetap di jalur refund (`CRM-ASM-003`) | Tanpa riwayat baru |

Terjadwal yang dibalik lalu dilunasi ulang setelah periode lama habis juga mulai pada tanggal
lunas (`CRM-ASM-004`). Satu kasus tetap fail-closed: perpanjangan Terjadwal dibalik saat pasien
punya pendaftaran Menunggu Pembayaran lain yang **bukan** turunannya (misalnya upgrade yang
didaftarkan dari Aktif yang masih berjalan). Kasus ini tidak diubah dan tampak di rekap
(`DSN-CRM-05`, `02-backend-architecture.md` bagian 20).

**Contoh perjalanan:** Silver Ibu Sari aktif s.d. 30 Apr 2027. Upgrade Gold lunas lewat transfer
2 Des 2026, sehingga Silver `Upgraded` dan Gold Aktif. Pada 4 Des transfer dibalik. Billing
mengabari CRM, lalu dalam satu transaksi Gold menjadi Menunggu Pembayaran (batas 11 Des) dan
Silver kembali Aktif s.d. 30 Apr 2027. Kunjungan baru 5 Des tercatat Silver. Pada 6 Des Gold
dilunasi tunai, sehingga Silver `Upgraded` lagi dan Gold Aktif 6 Des 2026 s.d. 5 Des 2027.

## 1b-H. Authorization — Tambahan

| Tindakan | Siapa | Dasar |
|---|---|---|
| Melihat rekap dan rincian pembayaran | Pemegang izin rekap. Izin ini terpisah dari izin Daftar Membership, dan dapat diberikan ke petugas CRM, supervisor, atau staf Finance | `CRM-DEC-041` |
| Mengunduh rekap | Pemegang izin rekap yang sama (`PROPOSED`, `AG-07`) | `CRM-DEC-044` |
| Membatalkan pendaftaran berdana | Petugas CRM dengan izin batal membership yang sudah ada | `CRM-ASM-001` |
| Menurunkan atau memulihkan status karena pembalikan | Tidak ada petugas. Hanya kabar dari `BC-BIL` | `CRM-DEC-047` |
| Identitas pasien di rekap | Nama dan No. RM saja (`PROPOSED`, `S6-G-04`) | Prinsip data minimum |

## 1b-I. Audit / Histori — Tambahan

| Kejadian | Yang tercatat | Dasar |
|---|---|---|
| Unduhan rekap | Pelaku, waktu, dan seluruh filter, **ditulis dalam teks pesan audit**, karena logger aplikasi tidak menyimpan objek data | `CRM-DEC-044`; `CRM-CAP-031` |
| Pembalikan diterima | Riwayat status (`DC-04`): dari, ke, sumber `Billing`, rujukan settlement dan tagihan, waktu pembalikan | `CRM-DEC-042` |
| Pemulihan setelah upgrade dibalik | Riwayat pada kedua membership, saling merujuk | `CRM-DEC-049` |
| Batal dengan dana | Riwayat batal ditambah catatan bahwa dana perlu dikembalikan (tanpa nominal di CRM) | `CRM-DEC-046` |

## 1b-J. Integrasi — Tambahan dan Perubahan

### J4 (diperbarui). Iuran

| Kontrak | Keadaan |
|---|---|
| "Buat tagihan iuran" (`BC-MBR` → `BC-BIL`) | **Sudah ada** (`EnsureChargeAsync`) |
| "Iuran lunas" (`BC-BIL` → `BC-MBR`) | **Sudah ada** (`ConfirmFeePaidAsync`, dengan percobaan ulang) |
| "Batalkan tagihan iuran" | Sudah ada untuk tagihan tanpa dana. Tagihan berdana: `BC-MBR` tetap membatalkan membership, dan hasil `PaymentReceived` **tidak lagi menghalangi** pembatalan (`CRM-DEC-046`). Pembatalan tagihan berdana di Billing menunggu `DEC-CRM-006` |
| "Minta refund iuran" | Menunggu `DEC-CRM-006` |

### J6. Kabar pembalikan pembayaran (`BC-BIL` → `BC-MBR`)

| Aspek | Ketentuan |
|---|---|
| Penerima | `BC-MBR`, **siap dirancang** |
| Pengirim | `BC-BIL`, **terblokir `DEC-CRM-007`** |
| Isi minimum | Rujukan membership, rujukan tagihan, rujukan settlement yang dibalik, waktu pembalikan, dan Status Bayar setelah pembalikan |
| Idempotency | `INV-13`. Kunci = tagihan + settlement + waktu pembalikan |
| Urutan | Dijalankan setelah transaksi pembalikan di Billing tersimpan. Kabar lunas yang datang belakangan setelah pembalikan diproses seperti biasa |
| Kegagalan | Percobaan ulang otomatis oleh pengirim. Selama belum terproses, rekap menampakkan kasusnya lewat tanda (`1b-F`) |
| Batas bayar tagihan | Mengikuti batas baru membership. Ini kewajiban pengirim (`DEC-CRM-007`) |

### J7. Bacaan rekap (`BC-MBR` membaca `BC-BIL` lewat port)

| Aspek | Ketentuan |
|---|---|
| Kebutuhan | Saring berdasarkan jenis pendaftaran, dasar tanggal (daftar atau lunas, batas hari WIB), Status Bayar, status membership, dan pencarian. Paging, ringkasan per baris (`DC-14`), dan rincian pembayaran per tagihan (`DC-15`) |
| Keadaan saat ini | Port sudah memberi ringkasan per membership (`GetSummariesAsync`). Belum ada saringan tanggal lunas, Status Bayar, maupun penanda pembalikan |
| Celah desain | `AG-05`: bagaimana menyaring dan mem-paging bersama data dua context tanpa melanggar arah ketergantungan |

### J8. Penerimaan iuran di Finance (S2d)

Terblokir `DEC-CRM-009` dan `DEC-CRM-010`. Satu-satunya tanggung jawab `BC-MBR`: identitas yang
dibawa ke Finance (nomor membership, tingkat, jenis pendaftaran) tersedia lewat port, dan nomor
membership tidak pernah berubah setelah dibuat (`CRM-DEC-023`).

## 1b-K. Dampak Billing

- **S6:** tidak ada. Rekap tidak membuat, mengubah, atau membalik apa pun (`INV-15`).
- **S2b sisi CRM:** membership batal walaupun ada dana. Tagihan dibiarkan terbuka tetapi tidak
  dapat dibayar. Penanda tinjau Billing (`EvaluateReview`) hanya menangkap tagihan **Lunas** yang
  membership-nya batal. Tagihan **Dibayar Sebagian** yang membership-nya batal tidak ditandai
  Billing (`AG-09`), sehingga untuk sementara satu-satunya tempat kasus ini tampak adalah tanda
  "Perlu Refund" di rekap (`1b-F`). Kewajiban uang tetap di Billing sampai `DEC-CRM-006`.
- **S2c sisi CRM:** pasien yang membership-nya turun menjadi Reguler (atau Silver) tidak mendapat
  diskon tingkat lama pada kunjungan baru. Kunjungan yang sudah terdaftar memakai snapshot
  (`CRM-DEC-005`).

## 1b-L. Dampak Keselamatan Klinis

Tidak ada. Pembalikan hanya mengubah perlakuan administratif untuk kunjungan baru. `CRM-DEC-007`
tetap mengikat: status member tidak mengubah urutan penanganan medis.

## 1b-M. Celah Arsitektur dan Keputusan Terbuka — Tambahan

| ID | Isu | Jenis | Memblokir |
|---|---|---|---|
| `AG-05` | Strategi kueri rekap lintas dua context dengan saringan dan paging. Dua kandidat: (1) port menyediakan pencarian rekap yang diimplementasikan Billing; (2) CRM menyaring datanya sendiri lalu meminta ringkasan per halaman, tetapi saringan Status Bayar/tanggal lunas tidak dapat di-paging dengan benar | Desain | Tidak. Diputuskan di `/design-business-module`. Kandidat (1) lebih aman untuk paging |
| `AG-06` | Billing membaca tabel membership secara langsung (`QueryRows`) | Utang teknis, keadaan saat ini | Tidak. Jangan diperluas |
| `AG-07` | Unduhan memakai izin rekap yang sama | `PROPOSED` | Tidak |
| `AG-08` | Penanda "pernah dibalik" belum ada di ringkasan port | Desain (Extend `DC-14`) | Tidak |
| `AG-09` | Penanda tinjau Billing tidak mencakup tagihan Dibayar Sebagian dengan membership Batal (`BillingMembershipFeeService#EvaluateReview`, 1171) | Celah di `BC-BIL`, ikut `DEC-CRM-006` | Tidak bagi CRM. Rekap tetap menampakkannya lewat "Perlu Refund" |
| `S6-G-01` s.d. `05` | Usulan dari gerbang revisi 1b | `PROPOSED`/`CONFIGURABLE_DEFAULT` | Tidak |
| `DEC-CRM-006`, `007`, `009`, `010` | Lihat gerbang revisi 1b | Keputusan bisnis | Bagian yang disebut di `1b-A` |
| `DEC-CRM-008` | Ditutup pass 5b (`CRM-ASM-003`, `004`, `CRM-DEC-051`, `052`) | Keputusan bisnis | Tidak lagi |
| `DSN-CRM-05` | Perpanjangan Terjadwal dibalik saat ada Menunggu lain yang bukan turunannya | Desain, fail-closed | Tidak. Sangat jarang, tampak di rekap |

## 1b-N. Kesiapan Arsitektur

**`DOMAIN_ARCHITECTURE_PARTIAL`** (tidak berubah secara keseluruhan)

| Slice | Kesiapan | Boleh ke `/design-business-module`? |
|---|---|---|
| `S6` Rekap Iuran Membership | Siap | **Ya** |
| `S2a` sisi CRM (port, kabar lunas) | Siap | **Ya**, sebagai kontrak port dan perluasan `DC-14` |
| `S2b` sisi CRM (batal berdana) | Siap | **Ya** |
| `S2c` sisi CRM (penerima kabar pembalikan, transisi, pemulihan upgrade, Terjadwal, pendaftaran turunan) | Siap penuh sejak pass 5b | **Ya**, sebagai penerima. Pengujian ujung-ke-ujung menunggu `DEC-CRM-007` |
| `S2b`/`S2c` sisi Billing/Finance, `S2d` | Terblokir | Tidak |

Slice yang siap berdiri sendiri. S6 hanya membaca. Batal berdana tidak membutuhkan perubahan
Billing (tagihan otomatis tidak dapat dibayar). Penerima J6 dapat dibangun dan diuji dengan
pengirim tiruan sebelum Billing menyetujui `DEC-CRM-007`.

# Revisi 2 — Perluasan Modul CRM (Pass 6, 2026-12-15)

> Bagian ini menambah, tidak mengganti, revisi 1 dan 1b. Konsep membership (`BC-MBR`, `DC-01` s.d.
> `DC-16`) tidak berubah. Nama kelas yang disebut hanya menunjuk bukti keadaan saat ini. Nama fisik,
> tabel, dan endpoint ditetapkan di `/design-business-module`.

## 2-A. Identitas Arsitektur

| Field | Nilai |
|---|---|
| Revision arsitektur | `2`, **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). Usulan `DSN-CRM-06` s.d. `13` ikut disetujui |
| Scope | Slice `S7`–`S14` dari `02-requirement-completeness-assessment.md` revisi 2 (R2.1) |
| Kesiapan requirement | Seluruh slice `READY_FOR_DOMAIN_DESIGN` (R2.8, sesudah closure pass 6d) |
| Keputusan yang dipakai | `CRM-DEC-054` s.d. `077`, `CRM-ASM-005` s.d. `007` (seluruhnya `approved`, Yoga Aji Pratama, 2026-12-15); AC `AC-P6-01` s.d. `21` |
| Usulan yang dibawa (`PROPOSED`) | `G-03` s.d. `G-10` dari gerbang revisi 2, ditambah usulan desain baru `DSN-CRM-06` s.d. `13` (bagian 2-M). Tidak satu pun dinyatakan sebagai kebijakan terkonfirmasi |
| Bukti keadaan saat ini | `01-existing-capability-map.md` audit 2026-12-15 (`CRM-CAP-034` s.d. `061`, BE `120cceed`, FE `e822eaef3`) ditambah satu fakta: kunjungan rawat inap hasil transfer menyimpan `RegPatientEncounter.SourceEncounterId` yang menunjuk kunjungan IGD asal (`RegPatientEncounter.cs` L211-215 @`120cceed`) |
| Baseline rujukan | Tidak dipakai (`indonesia-hospital-domain-reference` tidak dipanggil) |
| **Kesiapan arsitektur** | **`DOMAIN_ARCHITECTURE_READY`** untuk `S7`–`S14` (bagian 2-N) |

## 2-B. Bahasa Bersama Tambahan

| Istilah | Arti tunggal di modul CRM | Bukan |
|---|---|---|
| Subjek CRM | Orang yang dilayani CRM: **pasien** (punya No. RM) atau **calon pasien** (belum punya No. RM). Selalu tepat salah satu | Bukan karyawan, bukan penjamin |
| Calon pasien | Orang yang menunjukkan minat pada layanan RS tetapi belum punya No. RM (`CRM-DEC-058`) | Bukan pasien baru yang sudah terdaftar |
| Interaksi | Catatan kontak antara petugas CRM dan subjek: telepon, WA, tatap muka, email, beserta isinya | Bukan pesan otomatis sistem; bukan catatan klinis |
| Pesan layanan | Pesan terkait layanan yang sedang atau pernah diterima: pengingat, undangan survei, kabar pengaduan (`CRM-DEC-057`) | Bukan promosi |
| Pesan promosi | Pesan kampanye. Hanya untuk subjek yang setuju pada saluran itu | Bukan pesan layanan |
| Boleh dihubungi | Hasil satu aturan yang menilai subjek, jenis pesan, saluran, dan waktu (`DC-21`) | Bukan sekadar "ada nomor telepon" |
| Jangan dihubungi | Tanda milik CRM yang menghentikan semua pesan dan pengingat CRM ke seorang pasien (`CRM-DEC-072`) | Bukan `IsDeceased` milik master pasien |
| Pengaduan | Keluhan atau ketidakpuasan pasien, keluarga, pengunjung, atau anonim tentang layanan RS (`CRM-DEC-059`, `068`) | **Bukan** "keluhan utama" (*chief complaint*) yang dicatat dokter/perawat (`CRM-CAP-041`). Nama fisik tidak boleh memakai kata `Complaint` polos |
| Tingkat pengaduan | Hijau, Kuning, atau Merah, beserta target waktunya | Bukan level triage IGD |
| Unit penanggung jawab | Satu unit organisasi tempat pengaduan diteruskan untuk dijawab (`CRM-DEC-060`) | Bukan unit petugas CRM |
| Pengaduan lanjutan | Pengaduan baru yang menunjuk satu pengaduan induk yang sudah Selesai (`CRM-DEC-075`) | Bukan pembukaan ulang |
| Diduga IKP | Penanda bahwa pengaduan mungkin insiden keselamatan pasien dan harus diketahui Tim Mutu (`CRM-DEC-061`) | Bukan laporan IKP itu sendiri. Laporan IKP di luar CRM |
| Kedatangan | Satu rangkaian pelayanan yang berakhir dengan pasien pulang: kunjungan RJ, kunjungan IGD yang tidak dilanjutkan ke rawat inap, episode rawat inap, atau kunjungan MCU (`CRM-DEC-071`) | Bukan setiap baris kunjungan. Kunjungan IGD yang dilanjutkan ke rawat inap menjadi bagian dari kedatangan rawat inap |
| Undangan survei | Hak satu kedatangan untuk diisi survei satu kali, lewat saluran apa pun | Bukan pesan email. Email hanya salah satu cara menyampaikan undangan |
| Mode survei | Keadaan tablet yang hanya menampilkan formulir survei satu kedatangan (`CRM-DEC-076`) | Bukan login pasien |
| Pengingat | Tugas tindak lanjut bagi petugas CRM, dengan jatuh tempo (`CRM-DEC-063`) | Bukan notifikasi ke staf lain |
| Kampanye | Kegiatan bertanggal beserta pesan promosi, segmen, penyetuju, dan peserta (`CRM-DEC-064`) | Bukan paket tarif. Tarif milik Billing |
| Segmen | Kriteria administratif untuk memilih subjek sasaran (`CRM-DEC-056`) | Tidak pernah memuat diagnosis, tindakan, resep, hasil, atau nilai tagihan |
| Anonimisasi | Penggantian data pengenal milik CRM secara permanen atas permintaan subjek, sementara angka statistiknya tetap (`CRM-DEC-077`) | Bukan penghapusan baris, bukan perubahan data modul lain |

## 2-C. Peta Context — Tambahan

| ID | Context | Tanggung jawab | Konsep yang dimiliki | Hubungan |
|---|---|---|---|---|
| `BC-CRM` | **Customer Relationship** (Corporate / CRM, prefix baru menunggu `CRM-OQ-016`) | Calon pasien, interaksi, profil kontak dan persetujuan, pengingat, pengaduan, survei, kampanye, permintaan hapus, model baca dashboard/laporan | `DC-17` s.d. `DC-38` | Hilir dari `BC-PAT`, `BC-REG`, `BC-INP`, `BC-MBR`, `BC-ORG`. Memakai `BC-NTF`, `BC-MAIL`, `BC-AUTH`. Tidak menjadi hulu bagi context klinis mana pun |
| `BC-MBR` | Patient Membership (tidak berubah) | Seperti revisi 1/1b | `DC-01` s.d. `DC-16` | Kini juga hulu bagi `BC-CRM` (masa berlaku, ringkasan). Menunya dipindah ke grup CRM (`S7`) tanpa perubahan kepemilikan (`CRM-DEC-055`) |
| `BC-INP` (baru disebut) | Inpatient (Rawat Inap) | Episode rawat inap, waktu keluar fisik, cara pulang | — | Hulu bagi `BC-CRM` (baca saja) |
| `BC-ORG` (baru disebut) | Organisasi dan kalender kerja (HR master, WorkforceCore) | Unit organisasi/departemen, atasan, hari libur | — | Hulu bagi `BC-CRM` (baca saja) |
| `BC-NTF` (baru disebut) | Notifikasi dalam aplikasi (kini milik HR; blueprint `platform-notification` masih `draft`) | Kotak masuk staf, SignalR | — | Dipakai `BC-CRM` lewat gerbang yang ada (`CRM-CAP-051`) |
| `BC-MAIL` (baru disebut) | Pengirim email SMTP (Platform) | Kirim email | — | Dipakai `BC-CRM` (`CRM-CAP-052`) |
| `BC-QMS` (disebut, belum ada) | Mutu dan Keselamatan Pasien | Investigasi dan laporan IKP | — | Hilir dari `BC-CRM` hanya lewat notifikasi ke manusia. Belum ada di sistem (`CRM-CAP-054`) |

**Alasan satu context `BC-CRM`, bukan satu context per menu.** Semua konsep CRM memakai satu pengertian
"subjek" dan satu aturan "boleh dihubungi" (`DC-21`), serta dikelola satu kelompok petugas. Memecahnya
per menu akan menggandakan aturan kontak. Di dalam `BC-CRM`, setiap menu tetap menjadi aggregate
terpisah dengan batas konsistensinya sendiri (bagian 2-E).

## 2-D. Katalog Konsep — Tambahan

| ID | Nama | Klasifikasi | Ownership | Identitas | Peran / invariant utama | Bukti |
|---|---|---|---|---|---|---|
| `DC-17` | Calon pasien | `AGGREGATE_ROOT` | **New** | Nomor calon pasien buatan sistem | Status `ASM-006`. *Menjadi Pasien* hanya lewat tautan manual ke tepat satu pasien | `CRM-DEC-058`, `ASM-006`; `CRM-CAP-038` |
| `DC-18` | Subjek CRM | `VALUE_OBJECT` | New | Rujukan pasien **atau** calon pasien, tepat satu | Dipakai interaksi, profil, pengingat, peserta, dan penerima kampanye | `CRM-DEC-058` |
| `DC-19` | Profil kontak | `AGGREGATE_ROOT` | **New** | Satu per subjek | Preferensi saluran dan jam, label segmen, Jangan dihubungi (pasien), Perlu Pembaruan (pasien), status anonim. **Tidak menyimpan nomor atau email pasien**; dibaca dari `DC-06` | `CRM-DEC-065`, `072`, `077` |
| `DC-20` | Riwayat persetujuan promosi | `ENTITY` (di dalam `DC-19`) | New | Urutan per subjek dan saluran | Hanya bertambah. Keadaan terkini = catatan terakhir per saluran. Tidak ikut dianonimkan | `CRM-DEC-057`, `077`; `CRM-CAP-044` |
| `DC-21` | Penentu boleh dihubungi | Aturan domain (layanan baca) | **New**, satu-satunya aturan | — | Input: subjek, jenis pesan, saluran, waktu. Menolak bila `IsDeceased`, Jangan dihubungi, anonim, atau promosi tanpa persetujuan saluran itu. Dipanggil saat tugas/pesan dibuat **dan** saat dikirim | `CRM-DEC-057`, `070`, `072` |
| `DC-22` | Interaksi | `AGGREGATE_ROOT` (kecil, hanya bertambah) | **New** | Id internal | Satu subjek, satu waktu, satu saluran, petugas, isi. Koreksi = catatan baru yang menunjuk catatan lama. Isi dapat dianonimkan | `CRM-DEC-058`, `077`; `CRM-CAP-039` |
| `DC-23` | Pengaduan | `AGGREGATE_ROOT` | **New** | Nomor pengaduan buatan sistem | Lihat `AGG-CRM-03` | `CRM-DEC-059` s.d. `061`, `068`, `075`; `CRM-CAP-041` |
| `DC-24` | Pelapor | `VALUE_OBJECT` (di dalam `DC-23`) | New | — | Jenis: pasien, keluarga/pengunjung, anonim. Keluarga membawa nama, hubungan, kontak, dan rujukan pasien bila ada | `CRM-DEC-068` |
| `DC-25` | Kategori pengaduan; pengaturan target waktu | `REFERENCE_DATA` | New, dapat diubah | Kode | Kategori = usulan `G-06`. Target per tingkat = `CRM-DEC-059` | `G-06` `PROPOSED` |
| `DC-26` | Penghitung hari kerja | Aturan domain (adapter) | **Adapter/View** atas `MstHoliday`/`MstWorkCalendar` | — | Menghitung jatuh tempo "N hari kerja". Satu tempat hitung untuk CRM | `CRM-CAP-055` |
| `DC-27` | Kuesioner survei | `AGGREGATE_ROOT` | **New** | Kode + nomor versi | Versi yang pernah dipakai tidak dapat diubah. Satu versi aktif per jenis kedatangan | `CRM-DEC-062`, `071`; `CRM-CAP-042` |
| `DC-28` | Kedatangan | `VALUE_OBJECT` | **Adapter/View** atas `RegPatientEncounter`/`InpEpisode` | Jenis + rujukan kunjungan atau episode | Lihat `J9` | `CRM-DEC-071`; `CRM-CAP-048`, `049` |
| `DC-29` | Undangan survei | `AGGREGATE_ROOT` | **New** | Satu per kedatangan; token acak per undangan | Lihat `AGG-CRM-04` | `CRM-DEC-062`, `071`, `072`, `076` |
| `DC-30` | Jawaban survei | `ENTITY` (di dalam `DC-29`, paling banyak satu) | New | — | Menyimpan versi kuesioner, saluran pengisian, waktu, skor. Tautan ke pasien dapat dilepas (`CRM-DEC-077`) | `CRM-DEC-062`, `077` |
| `DC-31` | Pengingat | `AGGREGATE_ROOT` | **New** | Id internal + kunci kejadian unik untuk pengingat otomatis | Lihat `AGG-CRM-05` | `CRM-DEC-063`, `072`, `073` |
| `DC-32` | Kampanye | `AGGREGATE_ROOT` | **New** | Nomor kampanye | Lihat `AGG-CRM-06` | `CRM-DEC-064`, `070` |
| `DC-33` | Kriteria segmen | `VALUE_OBJECT` (di dalam `DC-32`) | New | — | Hanya kriteria administratif: umur, jenis kelamin, poli yang pernah dikunjungi beserta rentang waktu, tingkat member, wilayah, sumber calon pasien, label | `CRM-DEC-056`, `064` |
| `DC-34` | Permintaan hapus data | `AGGREGATE_ROOT` | **New** | Nomor permintaan | Lihat `AGG-CRM-07` | `CRM-DEC-077` |
| `DC-35` | Riwayat kunjungan administratif | **Adapter/View** atas `BC-REG`/`BC-INP` | — | — | Hanya tanggal, jenis, unit/poli, dokter, penjamin, status. **Tidak pernah** membawa `ChiefComplaint`, `Notes`, atau isi klinis | `CRM-DEC-056`; `CRM-CAP-046` |
| `DC-36` | Model baca dashboard dan laporan | **Adapter/View** | — | — | Angka gabungan dari `DC-17` s.d. `DC-34` dan `BC-MBR`. Rincian bernama hanya bila pengguna punya izin baca menu sumber | `CRM-DEC-066`; `G-10` |
| `DC-37` | Penerima berbasis izin | Aturan domain | New | — | Menyelesaikan "pemegang izin X" menjadi daftar pengguna aktif, untuk penerima IKP, eskalasi, dan penyetuju | `CRM-DEC-074`; `G-03` `PROPOSED` |
| `DC-38` | Kejadian domain CRM | `DOMAIN_EVENT` | New | — | Lihat kolom kejadian di 2-E | — |
| `DC-06` | Pasien | `REFERENCE_DATA` | **Existing** | No. RM | Dibaca: identitas, kontak, `IsDeceased`. Tidak diubah CRM (`CRM-DEC-065`) | `CRM-CAP-045`, `050` |

## 2-E. Model Aggregate dan Invariant

| Aggregate | Batas | Invariant | Tindakan bisnis | Kejadian |
|---|---|---|---|---|
| `AGG-CRM-01` Calon pasien (`DC-17`) | Data calon pasien, status, sumber, minat, tautan pasien | `INV-CRM-01`: *Menjadi Pasien* hanya lewat tautan manual; satu calon pasien tertaut ke paling banyak satu pasien. `INV-CRM-02`: *Menjadi Pasien* dan *Tidak Berminat* adalah status akhir. `INV-CRM-03`: setelah dianonimkan, data pengenal tidak dapat dipulihkan | Catat, ubah status, tautkan ke pasien, tandai Tidak Berminat (alasan wajib), anonimkan | `CalonPasienDicatat`, `CalonPasienDitautkan` |
| `AGG-CRM-02` Profil kontak (`DC-19` + `DC-20`) | Preferensi, label, persetujuan, tanda | `INV-CRM-04`: riwayat persetujuan hanya bertambah. `INV-CRM-05`: Jangan dihubungi yang dipasang karena permintaan hapus tidak dapat dilepas. `INV-CRM-06`: Perlu Pembaruan hilang otomatis saat kontak di master pasien berubah | Ubah preferensi/label, beri/cabut persetujuan, pasang/lepas Jangan dihubungi (alasan wajib), tandai/tutup Perlu Pembaruan | `PersetujuanDicabut`, `JanganDihubungiDipasang` |
| `AGG-CRM-03` Pengaduan (`DC-23`) | Pelapor, saluran, kategori, tingkat beserta riwayat, unit, jawaban unit, Diduga IKP, rujukan IKP, induk, penyampaian hasil, status | `INV-CRM-07`: target waktu dihitung dari waktu diterima dan tidak direset oleh perubahan tingkat atau pengalihan unit. `INV-CRM-08`: selama Diduga IKP terpasang, tingkat = Merah. `INV-CRM-09`: pengaduan bernama tidak dapat Selesai sebelum penyampaian hasil tercatat. `INV-CRM-10`: hanya petugas CRM yang menutup. `INV-CRM-11`: Selesai adalah status akhir; keluhan lanjutan = pengaduan baru dengan satu induk berstatus Selesai. `INV-CRM-12`: satu unit penanggung jawab pada satu waktu | Terima, ubah tingkat, teruskan, alihkan unit (`G-04`), jawab (unit), kembalikan ke unit, pasang/lepas Diduga IKP, catat rujukan IKP, catat tanggapan awal, catat penyampaian hasil, tutup, tutup sebagai duplikat (`G-04`), buat lanjutan | `PengaduanDiterima`, `PengaduanTerlambat`, `DugaanIkpDipasang`, `PengaduanSelesai` |
| `AGG-CRM-04` Undangan survei (`DC-29` + `DC-30`) | Kedatangan, token, status, jawaban | `INV-CRM-13`: satu undangan per kedatangan. `INV-CRM-14`: paling banyak satu jawaban, dari saluran mana pun. `INV-CRM-15`: undangan tidak dibuat untuk kedatangan yang tidak memenuhi `CRM-DEC-071` atau subjek yang tidak boleh dihubungi (`DC-21`) | Buat (sistem), kirim email, buka di tablet (petugas berizin), isi, kedaluwarsa (`G-05`), batalkan | `SurveiDiisi`, `SkorSurveiRendah` |
| `AGG-CRM-05` Pengingat (`DC-31`) | Jenis, subjek, kunci kejadian, jatuh tempo, pengambil, status, hasil | `INV-CRM-16`: satu kunci kejadian menghasilkan paling banyak satu pengingat otomatis. `INV-CRM-17`: Selesai wajib hasil, Dibatalkan wajib alasan. `INV-CRM-18`: pengingat pasca pulang hanya untuk `DoctorApproved`/`AgainstMedicalAdvice`; cara pulang `Unknown` menghasilkan jenis *Periksa cara pulang* | Buat (sistem/petugas), ambil (`G-07`), pindahkan (kepala CRM), selesaikan, batalkan | `PengingatDibuat`, `PengingatSelesai` |
| `AGG-CRM-06` Kampanye (`DC-32`, `DC-33`, penerima, peserta) | Kegiatan, isi pesan per saluran, segmen, status, penyusun, penyetuju, penerima, peserta | `INV-CRM-19`: penyusun ≠ penyetuju. `INV-CRM-20`: isi dan segmen terkunci sejak Disetujui. `INV-CRM-21`: penerima dinilai ulang dengan `DC-21` tepat saat dikirim, termasuk saat petugas menekan tautan WA. `INV-CRM-22`: teks tautan WA = teks yang disetujui. `INV-CRM-23`: segmen tanpa kriteria klinis | Susun, ajukan, setujui, tolak, mulai, kirim email, kerjakan daftar WA, catat peserta, selesaikan, batalkan | `KampanyeDisetujui`, `PesanKampanyeTerkirim` |
| `AGG-CRM-07` Permintaan hapus (`DC-34`) | Subjek, tanggal diterima, cara masuk, pemroses, status | `INV-CRM-24`: diproses sekali dan tidak dapat dibatalkan. `INV-CRM-25`: hanya data milik CRM yang disentuh; pengaduan dan riwayat persetujuan dipertahankan | Catat, proses (konfirmasi ulang), tolak (`DSN-CRM-12`) | `DataSubjekDianonimkan` |
| `AGG-CRM-08` Kuesioner (`DC-27`) | Versi, pertanyaan, jenis kedatangan | `INV-CRM-26`: versi yang sudah punya jawaban tidak dapat diubah. `INV-CRM-27`: satu versi aktif per jenis kedatangan | Susun versi, aktifkan, gantikan | — |

Interaksi (`DC-22`) sengaja menjadi aggregate kecil yang hanya bertambah. Interaksi tidak ditaruh di
dalam calon pasien atau profil, karena interaksi tidak menjaga invariant keduanya dan jumlahnya terus
tumbuh.

## 2-F. Model Relasi

| Sumber | Tujuan | Makna | Kardinalitas | Wajib? | Catatan hapus/arsip |
|---|---|---|---|---|---|
| Calon pasien | Pasien (`DC-06`) | Calon pasien menjadi pasien ini | 0..1 ke 1; satu pasien dapat menerima beberapa calon pasien lama | Opsional | Tautan tetap saat dianonimkan |
| Profil kontak | Subjek | Profil milik subjek | 1 ke 1 | Wajib | Dibuat saat pertama diperlukan |
| Interaksi | Subjek | Kontak dengan subjek | banyak ke 1 | Wajib | Isi dapat dianonimkan, baris tetap |
| Interaksi | Interaksi | Koreksi atas catatan lama | 0..1 | Opsional | — |
| Pengaduan | Pasien | Pengaduan menyangkut pasien ini | 0..1 | Opsional (anonim/pengunjung) | Tidak dianonimkan (`CRM-DEC-077`) |
| Pengaduan | Unit organisasi (`BC-ORG`) | Unit penanggung jawab saat ini | banyak ke 1, berganti dengan riwayat | Wajib sejak diteruskan | — |
| Pengaduan | Pengaduan | Lanjutan dari induk | 0..1 induk, banyak anak | Opsional | Induk wajib Selesai |
| Pengaduan | Pengaduan | Duplikat dari induk (`G-04`) | 0..1 | Opsional | — |
| Undangan survei | Kedatangan (`DC-28`) | Survei untuk kedatangan ini | 1 ke 1 | Wajib | Dilepas saat anonimisasi; unit, tanggal, jenis tetap (`DSN-CRM-11`) |
| Jawaban | Kuesioner versi | Dijawab dengan versi ini | banyak ke 1 | Wajib | — |
| Pengingat | Subjek | Tugas tentang subjek ini | banyak ke 1 | Wajib | Pengingat terbuka dibatalkan sistem saat Jangan dihubungi dipasang |
| Pengingat | Sumber kejadian (membership, survei, pengaduan, calon pasien, kedatangan) | Penyebab otomatis | 0..1 | Opsional (manual tanpa sumber) | — |
| Penerima kampanye | Subjek | Sasaran pesan per saluran | banyak ke 1 | Wajib | — |
| Peserta kampanye | Subjek | Hadir di kegiatan | banyak ke 1 | Wajib; peserta tanpa No. RM menjadi calon pasien bersumber kampanye | — |
| Permintaan hapus | Subjek | Permintaan atas data subjek | banyak ke 1 | Wajib | Tidak dihapus |

## 2-G. Lifecycle / Status

**Calon pasien** (`ASM-006`)

| Dari | Ke | Aktor | Syarat |
|---|---|---|---|
| (baru) | Baru | Petugas CRM, atau sistem (peserta kampanye) | Nama, satu kontak, sumber (`G-08`) |
| Baru | Dihubungi | Petugas CRM | Ada interaksi tercatat |
| Baru, Dihubungi | Tertarik | Petugas CRM | — |
| Baru, Dihubungi, Tertarik | Menjadi Pasien | Petugas CRM | Tautan ke satu pasien (`INV-CRM-01`) |
| Baru, Dihubungi, Tertarik | Tidak Berminat | Petugas CRM | Alasan wajib |
| Status apa pun | (tanda) Dianonimkan | Pemegang izin hapus | `AGG-CRM-07` |

Status akhir: Menjadi Pasien dan Tidak Berminat. Orang yang kembali tertarik dicatat sebagai calon
pasien baru dengan peringatan kontak ganda (`DSN-CRM-06`).

**Pengaduan**

| Dari | Ke | Aktor | Syarat / catatan |
|---|---|---|---|
| (baru) | Diterima | Petugas CRM | Pelapor, saluran, kategori, tingkat. Jam target mulai |
| Diterima | Diteruskan | Petugas CRM | Satu unit |
| Diteruskan | Diteruskan (unit lain) | Petugas CRM | Alasan; hanya sebelum unit menjawab (`G-04`); target tidak direset |
| Diteruskan | Dijawab | Unit penanggung jawab | Penyebab, tindakan, penyelesaian |
| Dijawab | Diteruskan | Petugas CRM | Dikembalikan dengan alasan (`CRM-DEC-060`) |
| Dijawab | Selesai | Petugas CRM | Penyampaian hasil tercatat, atau keterangan anonim (`INV-CRM-09`) |
| Diterima, Diteruskan, Dijawab | Selesai (duplikat) | Petugas CRM | Menunjuk induk (`G-04`) |

Tanda di samping status: tingkat (berganti dengan riwayat), Diduga IKP, Terlambat (diturunkan dari
waktu; pemberitahuan dikirim sekali per pelanggaran target), tanggapan awal (waktu tercatat), ada
keluhan lanjutan. Selesai adalah status akhir (`CRM-DEC-075`).

**Undangan survei**

| Dari | Ke | Aktor | Syarat |
|---|---|---|---|
| (baru) | Menunggu | Sistem | Kedatangan memenuhi syarat dan subjek boleh dihubungi |
| Menunggu | Terkirim | Sistem | Email terkirim (`CRM-DEC-070`) |
| Menunggu, Terkirim | Diisi | Pasien lewat email, QR (kelak), atau tablet | Jawaban pertama (`INV-CRM-14`) |
| Menunggu, Terkirim | Kedaluwarsa | Sistem | Lewat masa berlaku (`G-05`) |
| Menunggu, Terkirim | Dibatalkan | Sistem | Subjek menjadi tidak boleh dihubungi |

Status akhir: Diisi, Kedaluwarsa, dan Dibatalkan. Kegagalan kirim email tidak mengubah status. Kegagalan
itu dicatat sebagai percobaan kirim, dan tablet tetap dapat dipakai.

**Pengingat**: Terbuka → Diambil → Selesai; Terbuka/Diambil → Dibatalkan (petugas dengan alasan, atau
sistem bila penyebabnya hilang, `DSN-CRM-08`). Status akhir: Selesai dan Dibatalkan.

**Kampanye**: Draf → Diajukan → Disetujui → Berjalan → Selesai; Diajukan → Ditolak → Draf;
Draf/Diajukan/Disetujui/Berjalan → Dibatalkan. Status akhir: Selesai dan Dibatalkan. Penerima per
saluran: Menunggu → Terkirim (email), Terkirim manual (WA), Gagal (email), atau Dikeluarkan (tidak lagi
boleh dihubungi).

**Permintaan hapus**: Dicatat → Diproses, atau Dicatat → Ditolak (`DSN-CRM-12`). Keduanya status akhir.

**Kuesioner**: Draf → Aktif → Digantikan.

## 2-H. Tanggung Jawab Authorization

Nama izin final ditetapkan saat desain, dan peran tidak dikarang. Setiap kelompok di bawah adalah izin
terpisah yang dipasang di Role Access per departemen-posisi (`CRM-CAP-057`).

| Kelompok izin | Isi wewenang | Dasar |
|---|---|---|
| Petugas CRM per menu | Baca/kelola calon pasien, interaksi, profil, pengingat, pengaduan, kuesioner survei, kampanye (menyusun) | `CRM-DEC-060`, `064` |
| Unit pengaduan | Baca dan jawab pengaduan yang diteruskan ke **departemen pengguna sendiri** (`DSN-CRM-07`). Tidak dapat menutup | `CRM-DEC-060`; `AC-P6-07` |
| Penyetuju kampanye | Setujui/tolak kampanye, kecuali susunan sendiri | `CRM-DEC-064`; `CRM-OQ-019` |
| Penerima Diduga IKP | Menerima notifikasi IKP | `CRM-DEC-074`; `CRM-OQ-021` |
| Kepala CRM | Memindahkan pengingat; menerima peringatan tanpa penerima IKP dan pemberitahuan Terlambat (`G-03`) | `CRM-DEC-074`; `G-03` `PROPOSED` |
| Eskalasi Merah (manajemen) | Menerima pemberitahuan pengaduan Merah | `CRM-DEC-059`; `G-03` `PROPOSED` |
| Petugas survei unit | Membuka mode survei di tablet untuk kedatangan unitnya | `CRM-DEC-076` |
| Pemroses permintaan hapus | Memproses atau menolak permintaan hapus | `CRM-DEC-077` |
| Dashboard; Laporan | Melihat angka gabungan; mengunduh laporan. Rincian bernama hanya dengan izin baca menu sumber, diperiksa di backend | `CRM-DEC-066` |
| Membership | Tidak berubah (`PatientMembership : …`) | `CRM-DEC-055` |

Akun kiosk dan halaman publik tidak memegang izin CRM. Halaman survei publik hanya dijaga token dan
batas laju (`CRM-CAP-053`).

## 2-I. Audit / Histori

| Kejadian | Yang dicatat |
|---|---|
| Perubahan status calon pasien, pengaduan, pengingat, kampanye, permintaan hapus | Pelaku, waktu, dari-ke, alasan bila wajib |
| Tingkat pengaduan, pengalihan unit, pengembalian ke unit, Diduga IKP pasang/lepas | Pelaku, waktu, nilai lama-baru, alasan |
| Persetujuan promosi, Jangan dihubungi, Perlu Pembaruan | Pelaku, waktu, saluran, alasan; hanya bertambah |
| Pengiriman pesan | Per penerima: saluran, waktu, hasil (terkirim, gagal, terkirim manual oleh siapa) |
| Pembukaan mode survei di tablet | Petugas, waktu, kedatangan |
| Anonimisasi | Pemroses, waktu, subjek, cara permintaan masuk. **Tanpa menyalin data yang dihapus** |
| Unduhan laporan | Pelaku, waktu, laporan, filter (di teks pesan audit, `CRM-CAP-059`) |

## 2-J. Model Integrasi

| ID | Produsen → konsumen | Isi dan tujuan | Sinkron/asinkron | Idempotensi dan kegagalan |
|---|---|---|---|---|
| `J9` | `BC-REG`, `BC-INP` → `BC-CRM` | Kedatangan selesai. RJ/MCU = `EncounterStatus.Completed` + `CompletedAt`. IGD = sama, **kecuali** ada kunjungan lain yang `SourceEncounterId`-nya menunjuk kunjungan IGD itu (transfer ke rawat inap). Rawat inap = `PhysicallyLeftAt` + `DischargeType` | Asinkron: pekerjaan terjadwal CRM membaca dengan penanda waktu terakhir. Tidak ada event di produsen (`CRM-CAP-048`) | Kunci = jenis + id kunjungan/episode. Pemeriksaan transfer IGD dilakukan setelah jeda kirim (`G-05`), karena kunjungan rawat inap bisa terbentuk sesaat sesudah IGD Selesai |
| `J10` | `BC-MBR` → `BC-CRM` | Membership Aktif yang berakhir dalam N hari tanpa perpanjangan | Asinkron, terjadwal | Kunci = id membership + tanggal akhir |
| `J11` | `BC-CRM` → `BC-NTF` | Notifikasi staf: IKP, Terlambat, eskalasi Merah, pengajuan kampanye | Asinkron sesudah commit | `dedupKey` per kejadian (`CRM-CAP-051`). Tanpa penerima → peringatan di data CRM (`CRM-DEC-074`) |
| `J12` | `BC-CRM` → `BC-MAIL` | Email undangan survei dan kampanye | Asinkron sesudah commit | Satu percobaan kirim per penerima per pesan. Gagal → status Gagal dan dapat dicoba ulang |
| `J13` | `BC-CRM` → WA manual | Tautan `wa.me` dengan teks yang disetujui | Ditekan petugas | Tercatat "terkirim manual" saat tautan dibuka dari daftar kerja. `DC-21` dinilai ulang saat itu |
| `J14` | Publik → `BC-CRM` | Halaman survei lewat token | Sinkron | Token acak 256 bit, batas laju, path tidak dicatat di log (`CRM-CAP-053`). Isian kedua ditolak |
| `J15` | `BC-PAT` → `BC-CRM` | Identitas, kontak, `IsDeceased`; saran pasien cocok lewat NIK, telepon, **dan** nomor WA | Sinkron baca | Adapter atas pencarian yang ada (`CRM-CAP-047`) dengan izin CRM |
| `J16` | `BC-ORG` → `BC-CRM` | Daftar unit, atasan, hari libur | Sinkron baca | — |
| `J17` | `BC-CRM` → modul lain | Amendment tanpa blokir: QR per kunjungan di cetakan (`billing-kasir`, `rawat-inap`); cara pulang meninggal (`rawat-inap`); `IsDeceased` otomatis dan tanda Perlu Pembaruan di pendaftaran (`patient-management`); gerbang WA (`platform-notification`) | — | Dicatat sebagai amendment |

Pengirim WA/SMS otomatis **tidak** dibuat di `BC-CRM` (`CRM-DEC-054`, `070`).

## 2-K. Dampak Billing

**Tidak ada dampak charge yang diketahui** untuk `S7`–`S14`. Kampanye hanya merujuk paket atau tarif
sebagai teks dan tidak membuat, mengubah, atau membatalkan tagihan. Rekap iuran tetap seperti revisi 1b.
Dashboard tidak menampilkan nilai tagihan pasien (`CRM-DEC-056`).

## 2-L. Dampak Keselamatan Klinis

| Slice | Klasifikasi | Penjelasan |
|---|---|---|
| `S8` Pengaduan | **Relevan terhadap keselamatan** | Penanda Diduga IKP wajib sampai ke penerima (`INV-CRM-08`, `J11`, `CRM-DEC-074`). CRM tidak menilai isi klinis. Investigasi milik `BC-QMS` (belum ada) |
| `S9`, `S12`, `S13` | Non-klinis, dengan perlindungan keluarga pasien meninggal | `DC-21` dan `INV-CRM-18` mencegah kontak ke keluarga pasien yang meninggal (`CRM-DEC-072`) |
| `S7`, `S10`, `S11`, `S14` | Non-klinis | Tanpa isi klinis (`CRM-DEC-056`). `DC-35` adalah satu-satunya jalan baca riwayat kunjungan |

Tidak ada keputusan keselamatan klinis yang terbuka.

## 2-M. Celah Arsitektur dan Usulan Desain

Seluruh butir di bawah **tidak memblokir**. Butir berstatus `PROPOSED` wajib tampil saat review desain
agar dikonfirmasi atau diubah owner.

| ID | Isi | Status |
|---|---|---|
| `DSN-CRM-06` | Calon pasien *Tidak Berminat* tetap status akhir. Orang yang kembali tertarik dicatat sebagai calon pasien baru dengan peringatan kontak ganda (`G-08`) | `PROPOSED` |
| `DSN-CRM-07` | "Unit penanggung jawab" = **Departemen**, karena hak akses dipasang per departemen-posisi, sehingga unit hanya melihat pengaduan departemennya sendiri (`CRM-CAP-056`) | `PROPOSED` |
| `DSN-CRM-08` | Pengingat otomatis dibatalkan sistem bila penyebabnya hilang sebelum dikerjakan, misalnya membership sudah diperpanjang, pengaduan sudah Selesai, atau subjek Jangan dihubungi | `PROPOSED` |
| `DSN-CRM-09` | Tanggapan awal 1×24 jam (`CRM-DEC-059`) **tidak berlaku** untuk pengaduan anonim, karena pelapor tidak dapat dihubungi, dan tidak dihitung di laporan tanggapan awal | `PROPOSED` |
| `DSN-CRM-10` | Kalender kerja yang dipakai penghitung hari kerja (`DC-26`): kalender kerja utama RS bila `MstWorkCalendar` memuat lebih dari satu | `PROPOSED`, dipastikan saat desain dari data |
| `DSN-CRM-11` | Anonimisasi jawaban survei melepas rujukan pasien **dan** kedatangan, tetapi mempertahankan unit, tanggal, jenis kedatangan, versi kuesioner, dan skor. Rujukan kedatangan saja sudah cukup untuk mengenali orangnya | `PROPOSED` |
| `DSN-CRM-12` | Permintaan hapus boleh *Ditolak* dengan alasan, misalnya identitas peminta tidak dapat dipastikan | `PROPOSED` |
| `DSN-CRM-13` | Mode survei di tablet hanya untuk kedatangan yang selesai pada hari yang sama di unit petugas. Undangan yang sudah Kedaluwarsa tidak dapat dibuka di tablet | `PROPOSED` |
| `G-03` s.d. `G-10` | Dari gerbang revisi 2 | `PROPOSED` |
| `CRM-OQ-016`, `019`, `021` | Registry prefix, jabatan penyetuju kampanye, jabatan penerima IKP | Prasyarat implementasi |

## 2-N. Kesiapan Arsitektur

**`DOMAIN_ARCHITECTURE_READY`** untuk revisi 2 (`S7`–`S14`).

| Slice | Kesiapan | Ke `/design-business-module`? |
|---|---|---|
| `S7` Menu | Siap. Tidak ada konsep domain baru, hanya perubahan menu dan pengalihan tautan (`CRM-CAP-035` s.d. `037`) | Ya |
| `S8` Pengaduan | Siap (`AGG-CRM-03`) | Ya |
| `S9` Survei | Siap (`AGG-CRM-04`, `AGG-CRM-08`, `J9`, `J12`, `J14`) | Ya |
| `S10` Calon pasien | Siap (`AGG-CRM-01`, `DC-22`) | Ya |
| `S11` Profil | Siap (`AGG-CRM-02`, `DC-21`, `DC-35`) | Ya |
| `S12` Pengingat | Siap (`AGG-CRM-05`, `J9`, `J10`) | Ya |
| `S13` Kampanye | Siap (`AGG-CRM-06`, `J12`, `J13`) | Ya |
| `S14` Dashboard/Laporan | Siap (`DC-36`) | Ya |

Kesiapan revisi 1/1b untuk membership tidak berubah (bagian N dan 1b-N). Revisi 2 tidak bergantung pada
slice membership yang terblokir (`S2b`/`S2c` sisi Billing, `S2d`).
