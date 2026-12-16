# CRM Membership — Peta Kemampuan yang Sudah Ada

| Field | Nilai |
|---|---|
| Blueprint ID | `crm-membership` |
| Revision | `1` |
| Status | `draft` |
| Masukan | `00-interview-decisions.md` revision 1 (scope pass 2026-10-13, `CRM-DEC-001` s.d. `CRM-DEC-016`) |
| Backend SHA | `36422a4d` (branch `yoga`, working tree bersih kecuali folder blueprint ini) |
| Frontend SHA | `9aba9929d` |
| Contract version | Belum ada (blueprint belum punya kontrak target) |
| Tanggal audit | 2026-10-13 |
| Impact scan | 2026-10-13 terhadap BE `1aecf642` / FE `f1e5e273a`; 2026-12-03 (pass 5 rekap iuran) terhadap BE `06e5707c` / FE `f1e568ec1`; 2026-12-15 (pass 6 perluasan modul CRM) terhadap BE `120cceed` / FE `e822eaef3` (lihat bagian akhir) |
| Sifat | Read-only. Tidak ada source, database, atau runtime yang diubah atau dijalankan |

## Batas Audit

Audit hanya mencakup kemampuan yang disentuh 16 keputusan scope pass:

1. Master tingkat keanggotaan.
2. Data keanggotaan per pasien (siapa member, tingkat apa, kapan berlaku).
3. Pencarian pasien lewat No. RM, NIK, dan No. Telp.
4. Hak akses (izin per departemen-posisi).
5. Penagihan iuran tanpa kunjungan (`CRM-OQ-005`).
6. Titik sentuh diskon, antrean prioritas, dan cara bayar membership di billing.

Yang **tidak** diaudit: alur reservasi RJ, antrean kelipatan 5, IGD, dan rawat inap. Semuanya
di luar scope (`CRM-DEC-001`). Runtime dan database tidak diperiksa, sehingga isi data nyata
(misalnya berapa baris membership di DB dev) berstatus `Unknown`.

## Ringkasan untuk Pembaca Umum

- **Sudah ada lebih banyak dari dugaan awal.** Sistem sudah punya tabel membership per pasien
  (`MstPatientMembership`) beserta halaman daftar, tambah, ubah, dan detail di frontend. Fakta
  `CRM-FACT-005` di decision log ("belum ditemukan") **keliru** dan sudah dikoreksi.
- **Namun perilakunya belum sesuai keputusan.** Sistem sekarang memperlakukan membership
  sebagai data isian bebas. Petugas mengetik sendiri status, tanggal berlaku, dan nomor member.
  Tidak ada aturan "aktif setelah lunas", tidak ada kedaluwarsa otomatis, dan satu pasien boleh
  punya beberapa membership aktif sekaligus.
- **Kasir belum bisa menagih iuran.** Setiap tagihan kasir wajib terikat pada satu kunjungan
  pasien. Iuran membership tidak punya kunjungan, sehingga belum ada wadahnya.
- **Diskon member belum dipakai billing.** Persen diskon per tingkat sudah tersimpan di master,
  tetapi tidak ada kode billing yang membacanya.

## Peta Kemampuan

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CRM-CAP-001` | Master tingkat (Silver/Gold/Platinum/Executive) dengan persen diskon dan masa berlaku | Administrator / Master Data | BE `Areas/Administrator/MasterData/Models/MstMembershipTier.cs#MstMembershipTier@36422a4d`. Controller `MembershipTierController.cs:26,36`. FE `src/app/administrator/master-data/membership-tiers/` dan menu "Tingkat Keanggotaan" (`src/utils/menu-sidebar/menu-items.jsx:117`) @`9aba9929d` | Reuse with adapter | Belum ada kolom **nominal iuran** (`CRM-DEC-004`). Enum `MembershipTierType` memuat Corporate/Family/Other yang tidak dipakai (`CRM-DEC-006`), sehingga pilihan saat pendaftaran perlu dibatasi | Rendah |
| `CRM-CAP-002` | Data membership per pasien | PatientManagement (`Pat`/`Mst`) | BE `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatientMembership.cs#MstPatientMembership@36422a4d`, kolom `PatientId`, `MembershipTierId`, `MemberNumber`, `MembershipStatus`, `JoinDate`, `ExpiredDate`, `IsPrimary`, `IsActive`, `IsCreatedByMarketing` | Extend | Tidak ada status **Menunggu Pembayaran** di enum `MembershipStatus`. Tidak ada tautan ke tagihan iuran. Tidak ada alasan pembatalan | Sedang |
| `CRM-CAP-003` | Aturan siklus hidup: aktif setelah lunas, batal otomatis 7 hari, kedaluwarsa otomatis, upgrade menutup yang lama, pembatalan wajib alasan | PatientManagement | `PatientMembershipController.cs#CreatePatientMembership` (baris 377), `#UpdatePatientMembership` (506), `#UpdatePatientMembershipStatus` (648), `#ValidateRequestAsync` (930) | Conflict | Lihat `CRM-CONF-003` s.d. `CRM-CONF-006`. Status, tanggal, dan nomor member diketik bebas lewat request. Tidak ada proses terjadwal untuk kedaluwarsa atau batas bayar | Tinggi |
| `CRM-CAP-004` | Status member pasien yang dibaca layanan lain | PatientManagement | `MstPatient.cs:84-88` (`IsMember`, `DefaultMembershipTierId`, `ActivePatientMembershipId`). Diisi oleh `PatientMembershipController#SyncPatientMembershipReferenceAsync` / `#RecalculatePatientMembershipReferenceAsync` (1065, 1087). Dibaca `NurseStationQueueController.cs:1234-1236`, FE `PatientInformationTab.jsx:50-57`, `emergency-registration.utils.js:923-926` | Repair | Penentu "member aktif" hanya `IsActive && IsPrimary`, tanpa melihat `ExpiredDate` maupun `MembershipStatus`. `IsMember` juga bisa diketik langsung saat membuat/mengubah pasien (`PatientController.cs:546,848`), dan default model `true` (`MstPatient.cs:84`) | Tinggi |
| `CRM-CAP-005` | Pencarian pasien lewat No. RM / NIK / No. Telp yang menampilkan semua hasil | PatientManagement | `PatientController.cs:1987-1992`: kata kunci dicocokkan ke `MedicalRecordNumber`, `IdentityNumber`, `PhoneNumber` dengan `Contains` | Reuse with adapter | Pencarian berbentuk "mengandung", bukan "sama persis", sehingga semua pasien bernomor serupa ikut tampil. Sudah memenuhi `CRM-DEC-010` (tampilkan semua, pilih satu). Status member perlu ikut ditampilkan di hasil | Rendah |
| `CRM-CAP-006` | Hak akses: hanya CRM/Marketing yang boleh mendaftar, upgrade, membatalkan | Platform Authorization | `PatientMembershipController.cs:365-377`: `POST /` dan `POST /kiosk` hanya memakai policy `KioskRead`. `POST /admin` memakai `[AccessPermission("PatientMembership","Create")]` (485-486). `KioskRead` = role SuperAdmin/Administrator/Kiosk atau klaim perangkat kiosk (`Program.cs:1083-1100`) | Conflict | Lihat `CRM-CONF-007` | Tinggi |
| `CRM-CAP-007` | Halaman Pendaftaran Membership dan Daftar Membership | Frontend PatientManagement | FE `src/app/health-services/patient-management/master-data/patient-memberships/` (daftar, create, detail, update). Slice `master-data-patient-membership-slice.jsx:4`. Masuk dari detail pasien (`use-master-data-patient-detail.jsx:402`) | Extend | **Tidak ada di menu sidebar** dan tidak ada bagian "CRM" (`CRM-FE-001`). Formulir memuat isian yang menurut keputusan seharusnya diisi sistem: `membershipStatus`, `joinDate`, `expiredDate`, `pointBalance`, `totalSpendAmount` (`patient-membership-editor-utils.jsx`) | Sedang |
| `CRM-CAP-008` | Tagihan iuran membership tanpa kunjungan (`CRM-OQ-005`) | Billing-Kasir | `Areas/HealthServices/BillingManagement/Billing/Models/BilInvoice.cs:11`: `EncounterId` wajib (`Guid`, bukan nullable). `FinNonPatientReceivable` hanya untuk sewa parkir/tenant dan sengaja dipisah dari billing (`FinNonPatientReceivable.cs:1-25,61-65`) | Missing | Kasir tidak punya wadah tagihan selain per kunjungan. Perlu amendment `billing-kasir` | Tinggi |
| `CRM-CAP-009` | Diskon per tingkat diterapkan pada kunjungan pribadi | Billing-Kasir | Kolom `*DiscountPercent` di `MstMembershipTier` tidak dibaca kode mana pun di luar master (`rg` tanpa hasil). Diskon billing (`BillingDiscountService.cs#ApplyAsync`) hanya mengenal `PROMO_TOTAL`, `PROMO_ITEM`, `DOCTOR` (`DiscountPolicyDtos.cs:7-17`) dan diterapkan manual pada invoice | Missing | Perlu amendment `billing-kasir`. Catatan: diskon billing saat ini diterapkan pada invoice, padahal `CRM-DEC-008` menuntut potongan sebelum pembagian penjamin. Urutan ini perlu dipastikan di modul billing | Sedang |
| `CRM-CAP-010` | Membership bukan cara bayar | Billing-Kasir | `BillingSettlementService.cs:1178-1187`: metode bayar `IsMembership` ditolak sebagai tender pasien ("Metode penjamin tidak dapat digunakan sebagai tender pasien") | Ready to reuse | Sudah sejalan dengan `CRM-DEC-008`. Tidak perlu diubah | Rendah |
| `CRM-CAP-011` | Antrean prioritas untuk member | RegistrationManagement (titik sentuh) | `TrxQueue.cs:103` `IsPriorityQueue` dibaca untuk urutan (`NurseStationQueueController.cs:607`, `QueueDisplayRuntimeController.cs:154`), tetapi **tidak ada kode yang mengisinya `true`**. `MstMembershipTier.PriorityQueue` tidak dibaca di luar master | Missing | Di luar scope CRM, diteruskan ke amendment `rawat-jalan`/`kiosk`. CRM cukup menyediakan status member yang benar (`CRM-CAP-004`) | Sedang |
| `CRM-CAP-012` | Pencarian kiosk lewat nomor member | RegistrationManagement | `KioskPatientLookupService.cs:195-207` mencocokkan `MemberNumber` pada membership `IsActive` | Reuse with adapter | Ikut membaca membership yang sudah lewat tanggal berlaku (masalah sama dengan `CRM-CAP-004`) | Rendah |
| `CRM-CAP-013` | Registrasi modul pemilik | Engineering governance | `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md:24`: `PatientManagement operational`, prefix `Pat`, `ACTIVE`. Tidak ada entri CRM | Unknown | Bila desain membuat entity baru di bawah folder CRM baru, registrasi prefix wajib lebih dulu (`QBE-MOD-002`/`QBE-MOD-003`). Bila memperluas `MstPatientMembership` di PatientManagement, registrasi baru tidak diperlukan. Ini keputusan desain | Sedang |
| `CRM-CAP-014` | Uji otomatis | — | Tidak ada project test yang menyebut `PatientMembership` (`Tests/` hanya Pharmacy, OperatingRoom, Nutrition, dan lain-lain) | Missing | Aturan siklus hidup baru butuh uji | Sedang |
| `CRM-CAP-015` | Isi data nyata tabel membership dan tier di DB dev | — | Tidak diperiksa (tanpa izin eksekusi DB) | Unknown | Menentukan apakah perubahan aturan perlu pembersihan data lama | Sedang |

## Conflict

| ID | Keputusan | Perilaku source saat ini | Contoh dampak |
|---|---|---|---|
| `CRM-CONF-003` | `CRM-DEC-004`: aktif hanya setelah iuran lunas | `CreatePatientMembership` menerima `MembershipStatus` dari request, dengan default `Active` (`PatientMembershipDtos.cs:160`). Membership langsung terbaca aktif saat disimpan | Petugas menyimpan Gold pukul 09.00, dan pasien langsung mendapat perlakuan Gold walaupun belum membayar |
| `CRM-CONF-004` | `CRM-DEC-005`: kedaluwarsa otomatis menjadi Reguler | `ExpiredDate` hanya disimpan. Penentu status (`RecalculatePatientMembershipReferenceAsync`) tidak memeriksanya, dan tidak ada proses terjadwal | Gold berakhir 12 Okt 2027, tetapi pada 1 Jan 2028 pasien masih terbaca Gold di nurse station dan kiosk |
| `CRM-CONF-005` | `CRM-DEC-012`: satu membership aktif per pasien; upgrade menutup yang lama | Validasi hanya melarang **tingkat yang sama** dua kali (`ValidateRequestAsync`, baris 1023-1034). Silver dan Gold boleh aktif bersamaan, yang dibedakan hanya `IsPrimary` | Pasien bisa punya Silver dan Gold aktif sekaligus. Status yang tampil tergantung mana yang `IsPrimary` |
| `CRM-CONF-006` | `CRM-DEC-005`: perpanjangan membuat periode baru (bisa pada tingkat yang sama) | Larangan "Pasien sudah memiliki membership tier tersebut" berlaku juga untuk membership lama yang sudah tidak aktif atau kedaluwarsa (hanya `IsDelete` yang dikecualikan) | Pasien Gold yang memperpanjang ke Gold periode berikutnya ditolak dengan kode 400 |
| `CRM-CONF-007` | `CRM-DEC-011`: hanya CRM/Marketing yang boleh mendaftar, upgrade, membatalkan | (a) `POST /` dan `POST /kiosk` dibuka untuk akun perangkat kiosk. Kiosk bisa membuat membership aktif tanpa izin `PatientMembership : Create`. (b) Frontend memanggil `GET /` dan `POST /` (policy `KioskRead`), bukan rute `/admin`. Petugas Marketing tanpa role Administrator akan ditolak (kode 403), meskipun izin `PatientMembership` sudah diberikan lewat Role Access | (a) Perangkat kiosk menjadi celah pemberian diskon. (b) Petugas CRM tidak bisa memakai halaman yang sudah ada |
| `CRM-CONF-008` | `CRM-DEC-013`: pembatalan wajib alasan dan riwayat utuh | `PATCH /{id}/status` hanya membalik `IsActive` tanpa alasan. `PUT /{id}` boleh mengganti `PatientId`, tingkat, dan tanggal pada data lama (riwayat tertimpa). `DELETE` menghapus lunak dengan alasan opsional | Membership Gold milik Ibu Sari bisa "dipindah" ke pasien lain lewat ubah data, tanpa jejak periode lama |

## Kontrak As-Is

### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/filters/metadata`, `/kiosk/filters/metadata` | Pilihan filter dan enum | Policy `KioskRead` | - | `PatientMembershipFilterMetadataResponse` |
| `GET` | `/admin/filters/metadata` | Sama, untuk petugas | `PatientMembership : Read` | - | sama |
| `GET` | `/summary`, `/admin/summary` | Jumlah membership per kategori | `PatientMembership : Read` | - | `PatientMembershipSummaryResponse` |
| `GET` | `/`, `/kiosk` | Daftar membership | Policy `KioskRead` | query filter/paging | `PagedResult<PatientMembershipResponse>` |
| `GET` | `/admin` | Daftar membership untuk petugas | `PatientMembership : Read` | query filter/paging | sama |
| `GET` | `/options`, `/kiosk/options`, `/admin/options` | Pilihan dropdown | `KioskRead` / `PatientMembership : Read` | query | daftar `PatientMembershipOptionResponse` |
| `GET` | `/{id}`, `/admin/{id}` | Detail satu membership | `PatientMembership : Read` | - | `PatientMembershipDetailResponse` |
| `POST` | `/`, `/kiosk` | Membuat membership | Policy `KioskRead` (**tanpa** izin Create) | `CreatePatientMembershipRequest` | `PatientMembershipCreateResponse` |
| `POST` | `/admin` | Membuat membership | `PatientMembership : Create` | `CreatePatientMembershipRequest` | sama |
| `PUT` | `/{id}`, `/admin/{id}` | Mengubah seluruh isi membership | `PatientMembership : Update` | `UpdatePatientMembershipRequest` | `object` |
| `PATCH` | `/{id}/status`, `/admin/{id}/status` | Mengaktifkan/menonaktifkan | `PatientMembership : Update` | `UpdatePatientMembershipStatusRequest` (`IsActive`) | `object` |
| `DELETE` | `/{id}`, `/admin/{id}` | Hapus lunak | `PatientMembership : Delete` | `DeletePatientMembershipRequest` (alasan opsional) | `object` |

Kode status yang muncul:

- **400:** isian tidak valid. Contoh: "Nomor member sudah digunakan." atau "Pasien sudah memiliki membership tier tersebut."
- **403:** pengguna tidak punya izin, atau bukan akun kiosk/administrator pada rute ber-policy `KioskRead`.
- **404:** membership tidak ditemukan atau sudah dihapus.
- **500:** kesalahan server saat menyimpan.

### Administrator / Master Data / Membership Tier

Base URL: `api/v1/administrator/master-data/membership-tiers`. Menyediakan metadata filter,
ringkasan, daftar, pilihan, detail, tambah, ubah, dan ubah status tingkat
(`MembershipTierController.cs:64-604`).

> Catatan frontend: slice membership mencoba `/v1/health-services/master-data/membership-tiers`
> lebih dulu, lalu jatuh ke rute administrator (`master-data-patient-membership-slice.jsx:6-7`).
> Rute pertama tidak ditemukan di backend, sehingga setiap pemanggilan diawali satu permintaan
> gagal. Tidak memblokir.

## Jawaban atas Blocker Desain

| Open question | Jawaban berbasis bukti | Dampak |
|---|---|---|
| `CRM-OQ-005`: apakah kasir bisa menagih iuran yang tidak terikat kunjungan? | **Tidak.** `BilInvoice.EncounterId` wajib, dan piutang non-pasien hanya untuk parkir/tenant. Status `CRM-CAP-008` = `Missing` | Aktivasi setelah lunas (`CRM-DEC-004`) butuh amendment `billing-kasir` untuk tagihan non-kunjungan. Pilihan bentuknya diputuskan di desain bersama owner billing |
| `CRM-OQ-006`: apakah data membership per pasien sudah ada? | **Sudah**, di BE (`MstPatientMembership`) dan FE (halaman patient-memberships), tetapi aturannya bertentangan dengan 6 keputusan (`CRM-CONF-003` s.d. `CRM-CONF-008`) | Arah yang wajar: memperluas dan memperbaiki milik PatientManagement, bukan membuat tabel baru. Keputusan akhir ada di tahap desain |

## Pertanyaan Penutup untuk Owner

1. **Pemilik tabel membership.** `MstPatientMembership` milik PatientManagement. Apakah CRM
   memperluas tabel itu (tanpa registrasi prefix baru), atau CRM menjadi modul tersendiri dengan
   prefix baru yang harus didaftarkan lebih dulu? (`CRM-CAP-013`)
2. **Rute kiosk untuk membuat membership** (`POST /kiosk`). Apakah kiosk memang pernah boleh
   mendaftarkan membership? Bila tidak, rute itu harus ditutup agar `CRM-DEC-011` terpenuhi.
   Keputusan ini menyentuh modul kiosk.
3. **Data lama.** Membership yang sudah tersimpan (bila ada) berstatus Aktif tanpa bukti bayar.
   Apakah diakui apa adanya, atau diverifikasi ulang? Perlu pengecekan DB dengan izin terpisah
   (`CRM-CAP-015`).
4. **Owner billing untuk tagihan iuran.** Siapa di `billing-kasir` yang menyetujui tagihan
   non-kunjungan? (`CRM-CAP-008`)

## Pemicu Impact Scan

Peta ini dianggap basi dan perlu impact scan terbatas bila salah satu berikut berubah setelah
`36422a4d` (BE) / `9aba9929d` (FE):

- `Areas/HealthServices/PatientManagement/MasterData/**/PatientMembership*`, `MstPatient.cs`, `PatientController.cs`;
- `Areas/Administrator/MasterData/**/MembershipTier*`, `Enums/Membership*`;
- `Areas/HealthServices/BillingManagement/Billing/Models/BilInvoice.cs`, `BillingDiscountService.cs`, `BillingSettlementService.cs`;
- `Program.cs` (policy `KioskRead`), `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`;
- FE `src/app/health-services/patient-management/master-data/patient-memberships/**`, slice membership, `src/utils/menu-sidebar/menu-items.jsx`.

## Impact Scan 2026-10-13 (BE `36422a4d` → `1aecf642`, FE `9aba9929d` → `f1e5e273a`)

Ada 78 commit backend di antaranya. Pemeriksaan dibatasi pada daftar pemicu di atas.

| Area | Berubah? | Dampak |
|---|---|---|
| `PatientMembershipController`, `MstPatientMembership`, `MstPatient` | Tidak | `CRM-CONF-003` s.d. `CRM-CONF-008` tetap berlaku |
| `PatientController` | Ya (pilot rekonsiliasi MRN RSMMC dan pemindaian kartu asuransi) | Pencarian pasien (`CRM-CAP-005`) tidak terdampak |
| `MstMembershipTier` | Ya, commit `77caf434` | Kolom baru `QueueAudience` (Regular/Member, bawaan Member) dan `PublicDisplayMode` (Default/FullName/MaskedName/QueueNumberOnly), milik keputusan rawat jalan `RJ-DOC-DEC-055`/`057` |
| Billing (`BilInvoice`, diskon, settlement) | Tidak relevan (hanya deposit dan AR handoff) | `CRM-CAP-008` s.d. `CRM-CAP-010` tetap |
| `Program.cs` | Ya, tetapi tidak menyentuh policy `KioskRead` | `CRM-CONF-007` tetap |
| FE patient-memberships dan slice | Tidak | `CRM-CAP-007` tetap. Menu sidebar dirombak tanpa entri membership atau CRM |

### Perubahan status kemampuan

| ID | Sebelum | Sesudah | Bukti |
|---|---|---|---|
| `CRM-CAP-011` antrean prioritas | Missing | **Reuse with adapter** (milik rawat jalan) | `Areas/HealthServices/RegistrationManagement/Services/OutpatientQueueClassificationService.cs:55-104@1aecf642` mengisi `IsPriorityQueue`, `PriorityLevel`, dan `QueueAudienceSnapshot` dari membership aktif |
| `CRM-CAP-016` (baru) | — | **Conflict** | Ada **dua definisi "member aktif"**. (1) `MstPatient.ActivePatientMembershipId`/`IsMember` yang dihitung dari `IsActive && IsPrimary` saja (`CRM-CAP-004`). (2) `OutpatientQueueClassificationService` yang memeriksa `MembershipStatus == Active`, `JoinDate`, `ExpiredDate` per tanggal kunjungan, dan tier aktif. Definisi kedua lebih dekat ke `CRM-DEC-005`. Keduanya bisa memberi jawaban berbeda untuk pasien yang sama |

Contoh dampak `CRM-CAP-016`: Gold milik pasien X berakhir 12 Okt 2027. Pada 1 Jan 2028,
antrean RJ menganggapnya Reguler (benar), tetapi nurse station masih menampilkan "Pasien
Membership Gold" (salah).

Catatan untuk desain (slice S3):

- Penentuan "member aktif" perlu satu sumber milik membership yang dipakai semua konsumen, termasuk antrean RJ.
- `OutpatientQueueClassificationService` membandingkan `ExpiredDate.Value.Date` dengan tanggal kunjungan. Bila tanggal disimpan UTC, ada risiko meleset 7 jam terhadap batas tanggal WIB (`CRM-GAP-008`).
- Status baru Menunggu Pembayaran dan Perlu Verifikasi otomatis tidak terbaca sebagai member oleh layanan ini, karena hanya `Active` yang lolos. Ini sudah sesuai `CRM-DEC-004` dan `CRM-DEC-021`.
- `QueueAudience` per tier bertumpang dengan `CRM-DEC-015` (manfaat antrean sama untuk semua tingkat berbayar). Tidak bertentangan selama keempat tier diisi `Member` dan `PriorityQueue = true`. Itu urusan isian master, bukan keputusan baru.

## Impact Scan 2026-12-03 — Pass 5 Rekap Iuran (BE `1aecf642` → `06e5707c`, FE `f1e5e273a` → `f1e568ec1`)

| Field | Nilai |
|---|---|
| Masukan | `00-interview-decisions.md` pass 5 (`CRM-DEC-034` s.d. `CRM-DEC-044`), SHA-256 awal `fc48c131ddff` sebelum pass 5 |
| Backend | `06e5707c`, branch `yoga`. Ada 838 commit sejak `1aecf642` |
| Frontend | `f1e568ec1` (merge `QuilvianIntegrationFrontend` ke `YogaV2`) |
| Contract version | API `v2`, state/validasi/integrasi/izin `v1` (belum memuat rekap) |
| Sifat | Read-only. Source, database, dan runtime tidak diubah atau dijalankan |

### Batas audit

Audit ini hanya mencakup yang disentuh keputusan pass 5:

1. tagihan iuran dan status bayarnya;
2. aktivasi setelah lunas;
3. bayar sebagian, pembalikan, dan refund;
4. penerusan uang iuran ke Finance;
5. data, izin, menu, dan unduhan yang dibutuhkan rekap;
6. status `EPIC CRM-08` terhadap roadmap (`CRM-OQ-014`).

Diskon member (`EPIC CRM-09`), antrean, IGD, dan rawat inap tidak diaudit ulang. Isi data devYoga tidak diperiksa (`Unknown`).

### Ringkasan untuk pembaca umum

- **Sebagian besar bahan rekap sudah ada di Billing.** Tagihan iuran menyimpan nominal, jumlah
  dibayar, sisa, batas bayar, tanggal lunas, dan riwayat pembayaran per tender. Billing juga sudah
  bisa mendeteksi kejanggalan, misalnya "lunas tapi belum aktif" atau "aktif tapi tagihan tidak
  lunas". Rekap CRM tidak perlu menghitung ulang uang. Rekap cukup membaca data Billing.
- **Aktivasi setelah lunas sudah berjalan.** Begitu tagihan lunas, membership diaktifkan
  otomatis, dan kegagalan sesaat diulang otomatis. Kesenjangan `GAP-01` di roadmap sebenarnya
  sudah tertutup di source, tetapi dokumennya belum diperbarui.
- **Dua aturan baru bertentangan dengan source.** (1) Bila uang sudah masuk sebagian, sistem
  sekarang **menunda** pembatalan 7 hari tanpa batas, padahal `CRM-DEC-040` meminta tetap batal
  dan uangnya dikembalikan. (2) Bila pembayaran dibalik setelah aktif, membership **tetap
  Aktif** dan hanya diberi tanda tinjau di Billing, padahal `CRM-DEC-042` meminta kembali ke
  Menunggu Pembayaran.
- **Finance hanya melihat uang iuran di laporan shift kasir, tanpa label.** Uang tunai iuran masuk
  ke kas shift dan laporan pendapatan shift Finance. Di sana uang itu tercampur dengan pembayaran
  tagihan kunjungan, dan tidak pernah menjadi penerimaan resmi Finance (`FinReceipt`) maupun jurnal.
  Wadah surat penerimaan Billing ke Finance wajib menunjuk tagihan kunjungan, jadi iuran belum
  punya jalan masuk.
- **Tagihan iuran dibangun di luar roadmap.** Kode tagihan iuran ditulis 19 Okt 2026 oleh
  `yasmina04`, tanpa task di roadmap CRM maupun billing. Permintaan amendment billing juga masih
  berstatus `draft`.

### Peta kemampuan pass 5

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CRM-CAP-017` | Tagihan iuran per pendaftaran beserta status bayar (`CRM-DEC-037`, `039`) | Billing-Kasir | BE `Billing/Models/BilMembershipFeeCharge.cs#BilMembershipFeeCharge@06e5707c` (`FeeAmount`, `PaidAmount`, `Status`, `PaymentDueAt`, `SettledAt`, `MembershipConfirmedAt`, `CancelledAt`). Satu tagihan per membership (unique index). Migration `20261019090000_AddMembershipFeeCharge`. DI `BillingManagementServiceCollectionExtensions.cs` | Ready to reuse | Rekap membaca, tidak menulis. Status bayar diambil apa adanya (`CRM-DEC-039`) | Rendah |
| `CRM-CAP-018` | Ringkasan tagihan di data membership CRM | PatientManagement lewat port | BE `PatientManagement/Membership/Services/IMembershipFeeChargePort.cs#MembershipFeeChargeSummary@06e5707c` (nomor tagihan, nominal, dibayar, sisa, status, batas bayar, tanggal lunas, cara bayar dan kwitansi terakhir, `NeedsSync`, `RequiresReview`, `ReviewReason`). Diisi `BillingMembershipFeeService#GetSummariesAsync` (515). Dibawa `PatientMembershipDtos.cs:92,98` | Reuse with adapter | Arah ketergantungan sudah benar (CRM → port, Billing yang mengimplementasi). Belum ada kueri rekap: filter Jenis, dasar tanggal lunas, dan unduhan belum ada | Rendah |
| `CRM-CAP-019` | Daftar tagihan iuran dengan filter dan paging | Billing-Kasir | BE `Billing/Controllers/BillingMembershipFeeChargesController.cs` `GET /api/v1/health-services/billing-management/billing/membership-fee-charges` (`BillingMembershipFeeCharges : Read`). Query `MembershipFeeChargeQuery`: `Search`, `Status`, `PayableOnly`, paging maksimal 100 | Reuse with adapter | Belum ada filter tanggal daftar/lunas maupun Jenis. Izinnya milik Billing, bukan izin rekap CRM (`CRM-DEC-041`). Respons sudah memuat `RegistrationType`, `SettledAt`, `CreatedAt`, `IsOverdue`, `RequiresReview` | Sedang |
| `CRM-CAP-020` | Daftar Membership CRM (titik awal rekap) | PatientManagement | BE `PatientMembershipController` `GET /admin` (`PatientMembership : Read`). Filter: rentang tanggal buat, pasien, tingkat, `IsActive`, `Search`, sort, paging (`PatientMembershipDtos.cs:140-152`). FE `patient-membership-table-columns.jsx@f1e568ec1` | Extend | Belum ada filter Jenis pendaftaran, dasar tanggal lunas, status bayar, dan unduhan. Kolom FE belum menampilkan dibayar, sisa, tanggal lunas, maupun tanda | Sedang |
| `CRM-CAP-021` | Rincian pembayaran per tagihan (`CRM-DEC-037`) | Billing-Kasir | BE `GET .../membership-fee-charges/{id}/payments` → `MembershipFeePaymentItem` (tender, settlement, kwitansi, metode, nominal, status termasuk `REVERSED`, referensi, waktu) | Reuse with adapter | Tidak ada **nama kasir** per pembayaran. Perlu join `BilTender.CreateBy`/shift ke user, atau kolom "kasir" dikeluarkan dari rekap | Rendah |
| `CRM-CAP-022` | Tanda ketidaksesuaian status bayar dan status membership (`CRM-DEC-039`) | Billing-Kasir | BE `BillingMembershipFeeService#EvaluateReview` (1171) dan `#GetReconciliationAsync` (554): `PaidButNotActivated`, `ActivatedWithoutPaidCharge` (tanpa `LegacyImport`), `NeedsReview` (termasuk `MembershipConfirmedAt` terisi tetapi tagihan tidak lagi `PAID` = pembalikan setelah aktif). `GET .../reconciliation` dijaga `BillingMembershipFeeCharges : Reconcile`, dibatasi 200 baris | Reuse with adapter | Logikanya cocok dengan `CRM-DEC-039` (a) dan (b). Perlu diekspos per baris rekap dengan izin rekap CRM, bukan izin Reconcile Billing | Rendah |
| `CRM-CAP-023` | Aktivasi setelah lunas (`CRM-DEC-004`, `GAP-01`) | PatientManagement + Billing | BE `PatientMembershipFeeLinkService#ConfirmFeePaidAsync` (149), dipanggil `BillingMembershipFeeService#ConfirmChargeAsync` (810) setelah commit. Retry `#RetryUnconfirmedAsync` (858) untuk lunas sebelum batas bayar. `MembershipConfirmedAt` sebagai penanda | Ready to reuse | Roadmap masih menyebut `EPIC CRM-08` "tidak direncanakan" (`CRM-CAP-031`) | Rendah |
| `CRM-CAP-024` | Bayar sebagian dan batal 7 hari dengan dana masuk (`CRM-DEC-040`) | PatientManagement + Billing | BE `BillingMembershipFeeService.AllowPartialPayment = false` (31): settlement baru wajib sebesar sisa tagihan (642). Settlement terbuka masih boleh menerima tender lain (`BillingSettlementService.cs:381-401`), sehingga `PARTIALLY_PAID` tetap mungkin. `#CancelChargeAsync` (890) mengembalikan `PaymentReceived` bila `PaidAmount > 0`. Penyapu harian `PatientMembershipService.cs:911-920` lalu **menunda** pembatalan dan membiarkan Menunggu Pembayaran. Pembatalan manual ditolak 409 (`PatientMembershipService.cs:313-319`) | Conflict | Lihat `CRM-CONF-009` | Tinggi |
| `CRM-CAP-025` | Pembalikan pembayaran setelah aktif (`CRM-DEC-042`) | Billing + PatientManagement | BE `BillingMembershipFeeService#ReconcileSettlementAsync` (666): alokasi pembalik append-only, status kembali `UNPAID`/`PARTIALLY_PAID`, `SettledAt = null`, tetapi `MembershipConfirmedAt` tetap. Port CRM hanya punya `ConfirmFeePaidAsync`, tanpa kabar pembalikan. `#ValidatePayableAsync` (980) menolak pembayaran ulang karena membership bukan `PendingPayment` | Conflict | Lihat `CRM-CONF-010` | Tinggi |
| `CRM-CAP-026` | Refund dana iuran (`CRM-DEC-013`, `025`, `040`) | Billing-Kasir | Tidak ada jalur refund di `BillingMembershipFeeService`. Komentar 912-914: "tidak ada refund otomatis … kebijakan penyetuju refund belum ditetapkan". Batal salah input ditolak 409 (`PatientMembershipService.cs:305-307`). **Jalur refund pasien sudah ada di Finance:** `Areas/Corporate/FinanceManagement/PatientRefund/Models/FinPatientRefundRequest.cs@06e5707c` (ajukan → `APPROVED` → `PAID`, tunai/transfer, `RejectionReason`, idempotensi), tetapi `InvoiceId` dan `RefundableCreditId` wajib. Sumber kreditnya, `BilRefundableCredit` (`Billing/Models/BilRefundableCredit.cs:11`), juga wajib `InvoiceId` | Reuse with adapter | Refund iuran dapat memakai jalur Finance bila Billing dapat menerbitkan kredit dapat-dikembalikan untuk tagihan iuran, tanpa invoice. Butuh amendment `billing-kasir` dan `finance-management` (`CRM-OQ-013`). Status "Batal – Perlu Refund" di rekap tetap dapat dihitung dari tagihan `CANCELLED`/membership `Cancelled` dengan `PaidAmount > 0`. (Status awal di impact scan ini `Missing`, dikoreksi pada hari yang sama) | Sedang |
| `CRM-CAP-027` | Penerimaan iuran resmi di Finance (surat penerimaan → `FinReceipt` → jurnal) (`CRM-DEC-035`) | Billing → Finance | BE `BilConsumerHandoffService#PublishForTenderAsync` (42) keluar `null` bila settlement tanpa `InvoiceId` (62-67). Model `BilCollectionHandoff.InvoiceId` bertipe `Guid` wajib dengan navigasi `BilInvoice` (`BilCollectionHandoff.cs:26,88`). `FinanceBillingIntakeService` hanya mengenal AR, Collection, deposit, refundable credit, refund case, cash variance, dan adjustment | Missing | Butuh perubahan struktur di Billing (handoff tanpa invoice atau jenis handoff baru) dan jenis penerimaan baru di Finance. Wewenang owner `billing-kasir` dan `finance-management` | Tinggi |
| `CRM-CAP-028` | Laporan pendapatan shift kasir di Finance | Finance | BE `FinanceManagement/CashManagement/Services/CashierShiftRevenueReportService.cs@06e5707c` membaca semua `BilTender` `SUCCEEDED` per shift (331) tanpa memilah `Purpose`. Rincian transaksi hanya membedakan deposit/bukan deposit (`IsDeposit`, 681). Kas tunai iuran masuk `SystemCash` shift lewat `CashierShiftService#ApplyCashReceiptAsync` (`BillingSettlementService.cs:773-792`). Izin `FinanceCashierShiftReport : Read` | Reuse with adapter | Iuran **sudah terhitung** di total shift, tetapi tanpa label dan tanpa nomor membership. Ini mengoreksi `CRM-FACT-011` ("tidak ada rujukan di Finance"). Kas fisik dan kas sistem shift tetap seimbang, tetapi penerimaan resmi dan jurnal tidak terbentuk (`CRM-CAP-027`) | Sedang |
| `CRM-CAP-029` | Izin rekap terpisah (`CRM-DEC-041`) | Platform Authorization | Pola `[AccessController]`/`[AccessAction]`/`[AccessPermission(resource, action)]` per endpoint (contoh `BillingMembershipFeeChargesController.cs:21-23,91-93`). Izin per departemen-posisi (`SysAccessPolicies`). Resource `PatientMembership` hanya punya Read/Create/Update/Delete | Extend | Aksi baru (usulan `ReadFeeRecap`) perlu dipasang ke jabatan lewat Role Access. Ingat POST Role Access menimpa seluruh set | Rendah |
| `CRM-CAP-030` | Menu Rekap di bagian CRM (`CRM-DEC-043`) | Frontend | FE `src/utils/menu-sidebar/menu-items.jsx:4899-4912@f1e568ec1`: grup `healthServicesCrm` dengan satu anak berizin `PatientMembership : Read`. Grup hilang bila semua anak tersembunyi (`filterMenuItemsByPermission`). Halaman kasir ada di menu Billing "Tagihan Iuran Membership" (`BillingMembershipFeeCharges : Read`, 5956-5965) | Extend | Tambah satu anak berizin rekap. Pola sudah mendukung pemegang izin rekap saja | Rendah |
| `CRM-CAP-031` | Unduh Excel dengan audit (`CRM-DEC-044`) | Backend + Frontend | BE `ClosedXML` 0.105.1 (`QuilvianSystemBackend.csproj:257`), dipakai `FinanceReceiptService`, `FinanceBillingArReportService`, `CashierShiftRevenueReportService`. FE pola unduh ada di `src/lib/constants/finance/...` | Reuse with adapter | Pola tersedia. Keterangan "bukan laporan keuangan resmi" dan audit unduhan perlu ditambahkan. `LoggerService.AuditAsync` tidak menyimpan payload, jadi filter wajib ditulis di teks pesan | Rendah |
| `CRM-CAP-032` | Traceability tagihan iuran (`CRM-OQ-014`) | Governance blueprint | Commit `252fb56a9` dan `f14a8f4ad` (`yasmina04`, 2026-10-19). Roadmap CRM (`backend-roadmap.md:9,302`) dan manifest masih menyebut `EPIC CRM-08` terkunci `DEC-CRM-001`. `approval-requests/bkc-amendment-tagihan-iuran-membership.md` berstatus `draft`. Satu-satunya jejak di blueprint billing: amendment FE revisi 2.8 (`billing-kasir/03-frontend-architecture.md:2430-2483`) dan laporan `BE-BKC-FIX-025`/`FE-BKC-FIX-015`. Kemungkinan dipicu `IGD-REQ-005` (2026-10-18) | Conflict | Kode berjalan tanpa keputusan billing yang tercatat dan tanpa task. Sebelum rekap dirancang, owner perlu menetapkan apakah implementasi ini diakui sebagai `EPIC CRM-08` | Sedang |
| `CRM-CAP-033` | Uji otomatis jalur iuran | — | `Tests/QuilvianSystemBackend.PatientManagementTests/Infrastructure/TiruanPortTagihanIuran.cs` (port tiruan) dan `MembershipRegisterPostgresSungguhanTests.cs`. Tidak ada project uji Billing untuk `BillingMembershipFeeService` | Extend | Proyek PatientManagementTests pernah gagal kompilasi di luar membership. Kondisi terkini tidak diperiksa dalam audit ini | Sedang |

### Conflict baru

| ID | Keputusan | Perilaku source saat ini | Contoh dampak |
|---|---|---|---|
| `CRM-CONF-009` | `CRM-DEC-040`: batal tetap pada hari ke-7 walau dana masuk sebagian, dana menjadi kewajiban refund | Pembatalan otomatis **dilewati** bila `PaidAmount > 0`, dan membership tetap Menunggu Pembayaran tanpa batas. Tagihan tidak dibatalkan. Pembatalan manual ditolak 409. Pembayaran lanjutan juga ditolak karena batas bayar sudah lewat. Akibatnya pendaftaran tergantung | Gold Rp 2.400.000 dibayar Rp 1.000.000 lewat satu tender pada settlement penuh, lalu tender kedua tidak jadi. Sesudah 20 Okt membership tetap "Menunggu Pembayaran", tidak bisa dibayar dan tidak bisa dibatalkan |
| `CRM-CONF-010` | `CRM-DEC-042`: pembalikan setelah aktif mengembalikan ke Menunggu Pembayaran dengan batas 7 hari baru | Tagihan kembali `UNPAID`, tetapi membership tetap Aktif, pasien tetap mendapat manfaat, dan pembayaran ulang ditolak karena membership bukan Menunggu Pembayaran. Yang muncul hanya `RequiresReview` di Billing | Transfer Gold dibalik 4 Des. Pasien tetap Gold, dan kasir tidak dapat menagih ulang |
| `CRM-CONF-011` | `CRM-DEC-035`: setiap pembayaran iuran dan pembaliknya diteruskan ke Finance sebagai penerimaan berlabel iuran | Penerbitan surat penerimaan dilewati. Iuran hanya terlihat sebagai tender tanpa label di laporan shift kasir Finance | Laporan penerimaan Finance Desember tidak memuat Rp 2.400.000 iuran Ibu Sari, padahal setoran shift kasir pagi 2 Des memuatnya |

### Kontrak as-is tambahan

#### Health Services / Billing Management / Billing / Membership Fee Charges

Base URL: `api/v1/health-services/billing-management/billing/membership-fee-charges`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar tagihan iuran | `BillingMembershipFeeCharges : Read` | `MembershipFeeChargeQuery` (`search`, `status`, `payableOnly`, `pageNumber`, `pageSize` ≤ 100) | `PagedResult<MembershipFeeChargeResponse>` |
| `GET` | `/{id}` | Detail tagihan | `BillingMembershipFeeCharges : Read` | - | `MembershipFeeChargeDetailResponse` |
| `GET` | `/by-membership/{membershipId}` | Tagihan milik satu membership | `BillingMembershipFeeCharges : Read` | - | `MembershipFeeChargeDetailResponse` |
| `GET` | `/{id}/payments` | Riwayat pembayaran per tender | `BillingMembershipFeeCharges : Read` | - | daftar `MembershipFeePaymentItem` |
| `POST` | `/` | Memastikan tagihan untuk satu membership (idempotent) | `BillingMembershipFeeCharges : Create` | `EnsureMembershipFeeChargeRequest` | `MembershipFeeChargeDetailResponse` |
| `POST` | `/{id}/cancel` | Batalkan tagihan, hanya bila membership sudah Cancelled | `BillingMembershipFeeCharges : Cancel` | - | `MembershipFeeChargeDetailResponse` |
| `POST` | `/{id}/reconcile` | Ulang konfirmasi pelunasan ke CRM | `BillingMembershipFeeCharges : Reconcile` | - | hasil konfirmasi |
| `GET` | `/reconciliation` | Daftar kejanggalan (maksimal 200 per kelompok) | `BillingMembershipFeeCharges : Reconcile` | - | `MembershipFeeReconciliationResponse` |
| `POST` | `/backfill` | Buat tagihan untuk membership Menunggu Pembayaran yang belum bertagihan | `BillingMembershipFeeCharges : Backfill` | `BillingMembershipFeeBackfillDtos` | ringkasan backfill |

Kode status yang muncul:

- **400:** contoh "Iuran membership harus dibayar penuh sebesar Rp 2.400.000; pembayaran sebagian tidak diperbolehkan." atau "Batas pembayaran iuran sudah lewat".
- **403:** tanpa izin `BillingMembershipFeeCharges` yang sesuai.
- **404:** tagihan atau membership tidak ditemukan.
- **409:** contoh "Tagihan hanya dapat dibatalkan setelah membership-nya dibatalkan di CRM" atau "Uang untuk tagihan ini sudah diterima; pembatalan memerlukan proses refund kasir yang disetujui".

Settlement iuran memakai endpoint settlement Billing yang sudah ada dengan
`purpose = MEMBERSHIP_FEE` dan `membershipFeeChargeId`. Tepat satu target per settlement
(`BillingSettlementService.cs:2040-2058`).

### Catatan kepemilikan data

- `BillingMembershipFeeService#QueryRows` (1008) membaca tabel `MstPatientMembership` milik
  PatientManagement secara langsung (join), di samping lewat port. Untuk rekap, arah yang konsisten
  adalah CRM membaca Billing lewat port `IMembershipFeeChargePort`, bukan sebaliknya.
- `PatientMembershipFeeLinkService` adalah satu-satunya jalur Billing untuk mengubah status
  membership.

### Pertanyaan penutup untuk owner

1. **`CRM-OQ-014` / `CRM-CAP-032`:** apakah implementasi tagihan iuran 19 Okt diakui sebagai
   `EPIC CRM-08`, sehingga roadmap dan manifest diperbarui dan `GAP-01` dinyatakan tertutup?
   Siapa owner `billing-kasir` yang menyetujuinya?
2. **`CRM-CONF-009`:** `CRM-DEC-040` mengubah perilaku "uang masuk menunda pembatalan". Sebelum
   refund tersedia (`CRM-CAP-026`), apakah boleh dibatalkan dengan status "Perlu Refund"
   sementara uangnya belum bisa dikembalikan lewat sistem?
3. **`CRM-CONF-010`:** apakah jalur pembalikan `CRM-DEC-042` cukup dikerjakan di sisi CRM
   (membaca tanda `RequiresReview` dari Billing lewat port), atau Billing wajib memberi kabar
   aktif? Bentuknya keputusan desain bersama owner billing.
4. **Kolom kasir (`CRM-CAP-021`):** apakah nama kasir per pembayaran wajib di rincian rekap?

### Pemicu impact scan berikutnya

- `Areas/HealthServices/BillingManagement/Billing/**/*MembershipFee*`, `BilSettlement.cs`, `BilCollectionHandoff.cs`, `BilConsumerHandoffService.cs`, `BillingSettlementService.cs`;
- `Areas/HealthServices/PatientManagement/Membership/**`, `PatientMembershipController.cs`, `PatientMembershipDtos.cs`;
- `Areas/Corporate/FinanceManagement/BillingIntake/**`, `CashManagement/Services/CashierShiftRevenueReportService.cs`;
- FE `src/utils/menu-sidebar/menu-items.jsx`, `patient-memberships/**`, `billing-management/membership-fee-charges/**`.

## Impact Scan dan Audit 2026-12-15 — Pass 6 Perluasan Modul CRM (BE `06e5707c` → `120cceed`, FE `f1e568ec1` → `e822eaef3`)

| Field | Nilai |
|---|---|
| Masukan | `00-interview-decisions.md` amendment pass 6 (`CRM-DEC-054` s.d. `069`, `CRM-ASM-005` s.d. `007`, bagian "Bahan audit untuk `/trace-existing-capabilities`" butir 1–10) |
| Backend SHA | `120cceed` (branch `yoga`). Working tree: hanya dokumen blueprint (CRM dan Laboratorium) yang berubah, tidak ada source |
| Frontend SHA | `e822eaef3` (branch `YogaV2`). Working tree: 5 berkas Laboratorium belum di-commit, tidak satu pun dipakai sebagai bukti |
| Jenis | Impact scan membership (158 commit BE, 125 commit FE sejak audit lalu) + audit pertama untuk 8 menu baru |
| Sifat | Read-only. Tidak ada source, database, atau runtime yang diubah atau dijalankan. **Database tidak diperiksa**, sehingga isi data (jabatan yang ada, jumlah pasien ber-WA, jumlah pasien bertanda meninggal) berstatus `Unknown` |
| Contract version | Revisi 1b: API `v3`, kontrak lain `v2` (semuanya `approved`). Perluasan pass 6 belum punya kontrak |

Singkatan bukti: `BE` = `NewQuilvianSystemBackend`, `FE` = `QuilvianSystemFrontendDev`. Tanpa SHA berarti
SHA pada tabel di atas.

### Ringkasan untuk pembaca umum

1. **Membership aman.** Semua perubahan membership sejak audit lalu berasal dari task roadmap revisi 1b
   (rekap iuran, batal berdana, pembalikan pembayaran). Tidak ada perubahan yang bertentangan dengan
   keputusan pass 6. Yang terdampak pemindahan menu hanya letak menu, satu uji unit yang mengunci
   letak lama, dan sekitar 15 tautan di dalam aplikasi.
2. **Delapan menu baru memang belum ada.** Tidak ada data, endpoint, atau halaman untuk calon pasien,
   interaksi, pengingat CRM, pengaduan pasien, survei kepuasan, kampanye, maupun persetujuan promosi.
   Kata "Complaint" di source berarti **keluhan utama pasien saat diperiksa** (isi klinis), bukan
   pengaduan. Nama ini perlu dihindari agar tidak tertukar.
3. **Banyak bahan yang bisa dipakai ulang.** Pencarian pasien lewat NIK/telepon, riwayat kunjungan,
   tanda kunjungan selesai, tanggal pulang rawat inap, kalender hari libur, unit organisasi dan atasan,
   notifikasi dalam aplikasi untuk staf, pola tautan publik bertoken (cocok untuk survei), pola izin,
   pola pekerjaan terjadwal, dan pola unduh Excel beraudit.
4. **Belum ada gerbang WhatsApp/SMS otomatis.** Yang ada hanya email (SMTP) dan pola "WhatsApp manual
   berbantu": sistem menyiapkan tautan `wa.me`, lalu petugas menekan kirim sendiri. Ini berbenturan
   dengan rencana kirim otomatis untuk survei dan kampanye (`CRM-CONF-012`).
5. **Belum ada modul Mutu/PMKP maupun pelaporan IKP.** Penerima tanda "Diduga IKP" harus berupa jabatan
   yang ditunjuk, dan dikirim lewat notifikasi dalam aplikasi (menjawab sebagian `CRM-OQ-017`).
6. **Tiga hal butuh keputusan owner:** kanal kirim pesan, kapan survei dikirim untuk kunjungan IGD yang
   lanjut rawat inap (`CRM-CONF-013`), dan perlakuan pasien yang sudah meninggal (`CRM-CONF-014`).

### Peta kemampuan pass 6 — impact scan membership

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CRM-CAP-034` | Membership revisi 1b tetap seperti keputusan | PatientManagement / Membership | BE commit `41cd2f7e` (batal berdana), `75091952` (rekap FE); `PatientMembershipFeeRecapService.cs`, `PatientMembershipFeeLinkService.cs`, `MembershipCancellationCategory.cs`; roadmap `BE-CRM-030` s.d. `041` ✅/⚠ | Ready to reuse | Tidak ada perubahan di luar roadmap revisi 1b. Data membership tetap di tempatnya (`CRM-DEC-055`) | Rendah |
| `CRM-CAP-035` | Grup menu CRM pindah ke Perusahaan | FE menu | `FE/src/utils/menu-sidebar/menu-items.jsx:5795-5826` (`healthServicesCrm` di bawah `label-health-services` `:5250`); bagian Perusahaan `label-corporate` `:231` | Extend | Pindahkan blok grup ke bagian Perusahaan dan tambah 8 menu. `FE/tests/unit/crm-membership-menu.test.mjs` mengunci letak lama (grup setelah "Manajemen Pasien", sebelum "Rekam Medis") sehingga wajib diperbarui | Sedang: uji merah bila lupa |
| `CRM-CAP-036` | Tautan lama dua halaman membership tetap berfungsi | FE | `FE/next.config.js#redirects (L419)`, contoh `getPayrollRouteRedirects (L327)`, `getPurchasingRouteRedirects (L359)`; halaman `redirect()` di `src/app/ess/payslips/page.jsx:13` | Ready to reuse | Hanya perlu bila URL halaman ikut pindah (`CRM-FE-008` `DEV_DISCRETION`) | Rendah |
| `CRM-CAP-037` | Tautan dalam aplikasi ke halaman membership | FE | ±15 berkas memuat path `patient-management/master-data/patient-memberships` atau `membership-fee-recap`, termasuk `emergency-pre-arrival-constant.jsx` (IGD), `use-master-data-patient-detail.jsx`, 3 spec E2E CRM. Sebagian adalah path API yang sama segmennya | Extend | Bila URL halaman dipindah, tautan halaman (bukan path API) wajib diganti. Bila URL dipertahankan, tidak ada perubahan | Sedang: tautan path API tidak boleh ikut diganti |

### Peta kemampuan pass 6 — delapan menu baru

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CRM-CAP-038` | Data calon pasien dan status konversinya (`CRM-DEC-058`, `CRM-ASM-006`) | CRM (baru) | Tidak ada kelas `Lead`/`Prospect` di `BE/Areas`, `Models`. Tidak ada halaman di `FE/src/app`. Yang ada: `PatientRegistrationSource.Marketing = 5` (`BE/Areas/HealthServices/MasterData/Enums/PatientRegistrationSource.cs`) | Missing | Entitas baru di modul CRM. `Marketing` pada sumber pendaftaran pasien dapat menjadi petunjuk saran tautan, bukan pengganti tautan manual | Rendah |
| `CRM-CAP-039` | Catatan interaksi per pasien/calon pasien | CRM (baru) | Tidak ada kelas `Interaction` di BE | Missing | Entitas baru | Rendah |
| `CRM-CAP-040` | Pengingat dan pemicunya (`CRM-DEC-063`) | CRM (baru) | Tidak ada entitas pengingat CRM. `AstStockTakeFollowUp` milik Aset dan menu tindak lanjut kinerja HR tidak berhubungan | Missing | Entitas baru. Pemicu memakai pola pekerjaan terjadwal (`CRM-CAP-058`) | Sedang: pemicu wajib idempoten (`AC-P6-10`) |
| `CRM-CAP-041` | Pengaduan pasien, tingkat, target waktu, penerusan ke unit (`CRM-DEC-059` s.d. `061`, `068`) | CRM (baru) | Tidak ada entitas pengaduan pasien. `Complaint` di BE = keluhan klinis: `RegPatientEncounter.ChiefComplaint (L93)`, `TrxDoctorConsultation`, `TrxPatientAssessment`, `EmgVisit`. Pengaduan **staf** ada di HR: `EmployeeGrievanceService.cs`, `WhistleblowerCaseService.cs`; FE menu `menu-items.jsx:2412,2430` | Missing | Entitas baru. Pengaduan staf HR bukan bahan pakai ulang (aktor dan kerahasiaan berbeda, `CRM-DEC-054`) | Sedang: **jangan memakai nama `Complaint` polos** agar tidak tertukar dengan keluhan klinis |
| `CRM-CAP-042` | Kuesioner survei berversi, jawaban per kunjungan (`CRM-DEC-062`) | CRM (baru) | Tidak ada `Survey`/`Questionnaire`/`Satisfaction`/`Nps`/`Ikm` sebagai entitas. `ClinicalInstrumentDefinitionEngine.cs` adalah instrumen klinis | Missing | Entitas baru. Mesin instrumen klinis **tidak** dipakai ulang karena milik ClinicalManagement dan berisi data klinis (`CRM-DEC-056`) | Rendah |
| `CRM-CAP-043` | Kampanye, segmen, persetujuan empat mata, peserta (`CRM-DEC-064`) | CRM (baru) | Tidak ada `Campaign`. Kata "kampanye" di BE hanya "kampanye migrasi RSMMC" (`RsmmcIdentifierReservationProfile.cs:71`) | Missing | Entitas baru | Rendah |
| `CRM-CAP-044` | Persetujuan promosi per orang beserta riwayat (`CRM-DEC-057`) | CRM (baru) | `MstPatient` hanya punya `PhoneNumber (L58)`, `WhatsAppNumber (L61)`, `Email (L64)`. Tidak ada kolom persetujuan promosi. `consent` di BE adalah persetujuan medis/admisi (rawat inap, billing) | Missing | Disimpan di modul CRM (`CRM-DEC-065`: data milik CRM), bukan di `MstPatient` | Sedang: hukum PDP |
| `CRM-CAP-045` | Profil pasien: identitas dan kontak baca-saja (`CRM-DEC-056`, `065`) | PatientManagement | `BE/Areas/HealthServices/PatientManagement/MasterData/Models/MstPatient.cs`; preseden area Corporate merujuk pasien: `FinPatientRefundRequest.PatientId (L18)`, `FinanceReceivableBillingDataService.cs` | Reuse with adapter | Kueri baca CRM dengan izin CRM sendiri, hanya kolom identitas dan kontak | Rendah |
| `CRM-CAP-046` | Riwayat kunjungan administratif tanpa isi klinis (`CRM-DEC-056`) | RegistrationManagement | `RegPatientEncounter`: `EncounterDate (L81)`, `EncounterType (L83)`, `ServiceUnitId (L29)`, `ClinicId (L31)`, `DoctorId (L40)`, `PaymentType (L102)`, `EncounterStatus (L90)`, `CompletedAt (L169)`, **tetapi juga `ChiefComplaint (L93)` dan `Notes (L186)`**. Endpoint yang ada `GET .../patient-encounters/admin` dijaga `PatientEncounter : Read` (`PatientEncounterController.cs:309-312`) | Reuse with adapter | Proyeksi baca CRM sendiri yang hanya memilih kolom administratif. Endpoint kunjungan yang ada tidak boleh dipakai langsung oleh layar CRM | **Tinggi** bila proyeksi lalai: keluhan utama bocor ke petugas non-klinis |
| `CRM-CAP-047` | Saran pasien cocok lewat NIK/telepon untuk tautan calon pasien (`CRM-DEC-058`) | PatientManagement / Membership | `PatientMembershipService.LookupPatientsAsync` (`PatientMembershipService.cs:735-746`) mencari `MedicalRecordNumber`, `IdentityNumber`, `PhoneNumber` dengan `Contains`; endpoint `GET .../patient-memberships/admin/patient-lookup` dijaga `PatientMembership : Read` (`PatientMembershipController.cs:561`) | Reuse with adapter | Pakai ulang logika pencarian di balik izin CRM. `WhatsAppNumber` belum ikut dicari; calon pasien yang mencatat nomor WA tidak tercocokkan bila nomor itu hanya ada di `WhatsAppNumber` | Sedang |
| `CRM-CAP-048` | Tanda "kunjungan selesai" untuk survei (`CRM-OQ-018`) | Registration / Billing / IGD | `EncounterStatus.Completed = 9` + `CompletedAt`. Ditulis oleh: `BillingFinalizationService.cs:906-907` (RJ, saat tagihan final), `EmergencyVisitService.cs:678` (IGD), `EmergencyDispositionService.AdmissionRequest.cs:1599-1600` (**IGD yang lanjut rawat inap juga ditandai Completed**), `EmergencyEncounterReconciliation.cs:188`, `PatientEncounterController.cs:1916` (ubah status manual). `KioskEncounterClosureService.cs:246` menandai `NoShow`, bukan Completed. Jenis kunjungan: `Outpatient`, `Emergency`, `Inpatient`, `MedicalCheckup`, `Telemedicine` (`EncounterType`) | Reuse with adapter | Tidak ada event "kunjungan selesai". CRM membaca `CompletedAt` lewat pekerjaan terjadwal. Kunjungan IGD yang lanjut rawat inap perlu dibedakan (`CRM-CONF-013`) | Sedang |
| `CRM-CAP-049` | Tanggal pulang rawat inap untuk telepon pasca pulang (`CRM-DEC-063`) | InPatientManagement | `InpEpisode.PhysicallyLeftAt (L40)`, `ClosedAt (L135)`, `EpisodeStatus` (`Draft`, `Admitted`, `DischargePending`, `Closed`, `Cancelled`), `DischargeType` (`DoctorApproved`, `AgainstMedicalAdvice`, `Referred`; **nilai 4 dan 5 untuk meninggal dan kabur sengaja belum ada**, `InpDischargeType.cs:3`) | Reuse with adapter | Kueri baca tanggal keluar dan cara pulang saja | **Tinggi**: pulang meninggal belum tercatat sebagai cara pulang (`CRM-CONF-014`) |
| `CRM-CAP-050` | Mengecualikan pasien yang sudah meninggal dari survei, pengingat, dan kampanye | PatientManagement | `MstPatient.IsDeceased (L127)`, `DeceasedDate (L129)`. Hanya diisi lewat ubah data pasien (`PatientController.cs:1050`) dan migrasi data lama (`RsmmcBulkPatientMapper.cs:168`); tidak ada proses yang mengisinya otomatis saat pasien meninggal di RS | Reuse with adapter | CRM dapat menyaring `IsDeceased`, tetapi tanda ini bergantung pada petugas yang ingat mengubahnya | **Tinggi** (`CRM-CONF-014`) |
| `CRM-CAP-051` | Notifikasi dalam aplikasi untuk atasan, kepala unit, penyetuju kampanye, dan Tim Mutu | HR (Platform belum ada) | `UnifiedNotificationGatewayService.SendInstantNotificationToUserAsync (L98)` dengan `dedupKey`; tabel `HrdNotification` (kanal `InApp`, SignalR `/hubs/notifications`, `HrdNotification.cs:15-60`). Konsumen di luar HR: `LabCriticalNotificationDispatcher.cs` | Reuse with adapter | Penerima harus diselesaikan menjadi `UserId` oleh CRM (atasan, kepala unit, jabatan Tim Mutu). Tabel milik HR, dan blueprint `platform-notification` masih `draft` | Sedang: ketergantungan ke modul HR |
| `CRM-CAP-052` | Kirim pesan ke pasien: WA, SMS, email (`CRM-DEC-057`, `062`, `063`, `064`) | Platform (belum ada) | **Tidak ada gerbang WA/SMS** di BE (`platform-notification/01-existing-capability-map.md` `NTF-CAP-18` Missing; tetap tidak ditemukan @`120cceed`). Ada: `Services/Notification/SmtpEmailSender.cs` (dipakai `OnlineRegistrationPublicService.cs:86`); pola WA manual berbantu `https://wa.me/{nomor}?text=…` di `LabCriticalEventService.cs:577`, `OutpatientPriorityReservationService`, dan FE `lab-patient-delivery-rules.js`, `priority-reservation.utils.js`; Lab menamai kanalnya `WhatsAppManual` (`LabPatientResultEnums.cs:21-26`) | Conflict | Lihat `CRM-CONF-012`. Email dapat dipakai lewat adapter. WA hanya manual per orang | **Tinggi** untuk kampanye massal |
| `CRM-CAP-053` | Tautan survei publik tanpa login, sekali pakai (`CRM-DEC-062`) | Registration (preseden) | `PriorityReservationArrivalController.cs:11-30`: `[AllowAnonymous]`, kode acak 256 bit di path, `[EnableRateLimiting]` per IP, log path disamarkan; `Program.cs:2221 AddRateLimiter`. Halaman publik FE: `src/app/online-registration`, `src/app/verify` | Reuse with adapter | Controller publik survei baru meniru pola ini. Satu kunjungan satu jawaban ditegakkan di BE | Sedang: kode di path wajib tidak tercatat di log |
| `CRM-CAP-054` | Penerima dan pelaporan IKP (`CRM-DEC-061`, `CRM-OQ-017`) | Mutu/PMKP (belum ada) | Tidak ada modul, entitas, menu, atau blueprint Mutu/PMKP/IKP di BE, FE, dan `docs/module-blueprints`. "Insiden" yang ada milik HR K3 (`menu-items.jsx:2626,2644`; `HrdDisciplinaryIncidentReport`). `hemodialisa` hanya mencatat rencana `FEAT-034` (Phase 2) | Missing | CRM hanya mengirim pemberitahuan lewat `CRM-CAP-051` ke jabatan yang ditunjuk dan menyimpan nomor rujukan teks bebas. Apakah jabatan Tim Mutu sudah ada di data: `Unknown` (database tidak diperiksa) | Sedang |
| `CRM-CAP-055` | Hitung "N hari kerja" untuk target pengaduan (`CRM-DEC-059`) | HR master | `MstHoliday.cs`, `MstWorkCalendar.cs` (`Areas/Corporate/HumanResource/MasterData/AttendanceAndSchedule/Models`), endpoint `HolidayController`, `WorkCalendarController`. Konsumen hanya `AttendanceScheduleResolverService.cs` dan `HrdWorkforceDataReadinessService.cs`. Tidak ada fungsi bersama "tambah N hari kerja" | Reuse with adapter | CRM butuh penghitung hari kerja yang membaca master libur HR. Kalender mana yang dipakai bila ada lebih dari satu kalender kerja: ditetapkan saat desain | Sedang: salah hitung = tanda Terlambat keliru |
| `CRM-CAP-056` | Unit penanggung jawab pengaduan dan kepala unitnya (`CRM-DEC-060`) | HR master / WorkforceCore | `MstOrganizationUnit.cs`, `MstDepartment.cs` (`Areas/Corporate/HumanResource/MasterData/Organization/Models`); atasan: `WfpManagerAssignment` (`OrganizationUnitId`, `DepartmentId`, `ManagerPositionId`, `IsPrimaryManager`, `CanApproveRequests`, masa berlaku). Hak akses per `(DepartmentId, PositionId)` (`SysAccessPolicies`) | Reuse with adapter | Pilihan "unit" = Department atau Organization Unit ditetapkan saat desain. Department selaras dengan pola izin, sehingga "unit hanya melihat pengaduan unitnya" dapat ditegakkan dari departemen pengguna | Sedang: akun tanpa `WfpManagerAssignment` tidak punya atasan untuk eskalasi |
| `CRM-CAP-057` | Izin baru CRM per menu/aksi, termasuk izin unit, penyetuju kampanye, dashboard, laporan | Platform authorization | Pola `[AccessAction("…", …, AccessType = …)]` + `[AccessPermission("Resource","Action")]` (`PatientMembershipController.cs:64-74`); filter `AccessPermissionAttribute` (`BE/Attributes/AccessPermissionAttribute.cs:31`); FE `requiredPermission` + `filter-menu-items-by-permission.jsx` (grup hilang bila tidak ada anak yang lolos) | Ready to reuse | Resource baru (misalnya `CrmComplaint`) dan aksinya muncul di Role Access setelah dibangun | Rendah |
| `CRM-CAP-058` | Pekerjaan terjadwal: pemicu pengingat, tanda Terlambat, pengiriman survei | Platform (pola) | `PatientMembershipLifecycleHostedService.cs:25`, `LabCriticalEventWorker.cs:15`, `EmployeeBenefitCardSyncSchedulerHostedService.cs:21` (`BackgroundService`) | Ready to reuse | Worker tidak berjalan pada proses ber-`Runtime__Role=Web` (catatan uji Lab), sehingga uji wajib memakai peran yang menjalankan worker | Rendah |
| `CRM-CAP-059` | Unduh Excel laporan beraudit (`CRM-DEC-066`) | CRM Membership (pola) | `PatientMembershipFeeRecapWorkbook.cs`, endpoint `GET .../admin/fee-recap/export` (`PatientMembershipController.cs:662`), `BE-CRM-032` ✅ | Ready to reuse | `LoggerService.AuditAsync` tidak menyimpan objek payload, sehingga filter wajib ditulis di teks pesan audit | Rendah |
| `CRM-CAP-060` | Folder modul CRM di area Corporate dan prefix baru (`CRM-DEC-055`, `CRM-OQ-016`) | Registry | `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`: tidak ada baris CRM atau prefix `Crm`, dan tidak ada prefix lain bernama `Crm` | Missing | Baris registry baru wajib disetujui Muhammad Hamzah sebelum model pertama (`QBE-MOD-002/003`) | Rendah |
| `CRM-CAP-061` | Angka membership untuk Dashboard CRM | CRM Membership | `GET .../patient-memberships/admin/summary` (`PatientMembershipController.cs:168`) dan rekap iuran (`:602`) | Reuse with adapter | Dashboard memanggil ringkasan yang ada. Rincian bernama tetap dijaga izin membership (`CRM-DEC-066`) | Rendah |

### Conflict baru

| ID | Konflik | Bukti | Pemilik keputusan | Memblokir |
|---|---|---|---|---|
| `CRM-CONF-012` | `CRM-DEC-057`, `062`, `063`, `064` mengandaikan pesan ke pasien dikirim lewat platform notifikasi. Sistem belum punya gerbang WA/SMS, hanya email SMTP dan WA manual berbantu (petugas menekan kirim per orang). Survei sudah punya jalan keluar (QR/tablet dulu, `CRM-DEC-062`). Pengingat tidak terdampak karena dikerjakan petugas. **Kampanye massal (gelombang 3) tidak bisa dikirim lewat WA** tanpa gerbang. Contoh: kampanye ke 430 orang berarti petugas menekan tautan `wa.me` 430 kali | `CRM-CAP-052` | Yoga Aji Pratama (sisi CRM); pemilik `platform-notification` (gerbang) | `DESIGN` gelombang 3 (kampanye) dan pengiriman otomatis survei |
| `CRM-CONF-013` | "Kunjungan selesai" (`CRM-DEC-062`) di source juga mencakup **kunjungan IGD yang dilanjutkan ke rawat inap**: `EmergencyDispositionService` menandainya `Completed` saat pasien dipindah. Bila dipakai apa adanya, pasien menerima survei IGD ketika masih dirawat. Jenis `MedicalCheckup` dan `Telemedicine` juga memakai status yang sama | `CRM-CAP-048` | Yoga Aji Pratama | `DESIGN` slice survei |
| `CRM-CONF-014` | Survei, telepon pasca pulang, dan kampanye bisa sampai ke **keluarga pasien yang sudah meninggal**. Cara pulang "meninggal" belum ada di rawat inap (nilai 4 sengaja kosong), dan `MstPatient.IsDeceased` hanya diisi manual. Contoh: pasien meninggal di ICU 10 Des, cara pulang tercatat `Unknown`, `IsDeceased` belum diubah, lalu 13 Des sistem membuat pengingat "telepon pasca pulang" | `CRM-CAP-049`, `CRM-CAP-050` | Yoga Aji Pratama (aturan CRM); pemilik `rawat-inap` dan `patient-management` (penanda) | `DESIGN` slice pengingat pasca pulang, survei, kampanye |

### Kontrak as-is tambahan

Tidak ada kontrak as-is baru untuk 8 menu karena semuanya `Missing`. Endpoint yang ada dan akan dipakai
ulang lewat adapter:

```text
GET /api/v1/health-services/patient-management/master-data/patient-memberships/admin/patient-lookup
  Izin   : PatientMembership : Read
  Query  : PatientMembershipLookupQuery (No. RM, NIK, atau No. Telp; minimal 3 karakter)
  200    : ApiResponse<PagedResult<PatientMembershipLookupResponse>>
           (Id, MedicalRecordNumber, FullName, BirthDate, IdentityNumber, PhoneNumber, status member)
  400    : "Ketik minimal 3 karakter No. RM, NIK, atau No. Telp."
  Catatan: tidak mencari WhatsAppNumber.

GET /api/v1/health-services/patient-management/master-data/patient-memberships/admin/summary
  Izin   : PatientMembership : Read

GET /api/v1/health-services/registration-management/patient-encounters/admin
  Izin   : PatientEncounter : Read
  Catatan: entitas sumbernya membawa ChiefComplaint dan Notes. Tidak dipakai langsung oleh layar CRM.
```

### Jawaban atas bahan audit pass 6

| No. | Pertanyaan | Jawaban | Bukti |
|---|---|---|---|
| 1 | Impact scan membership | Aman, hanya pekerjaan roadmap revisi 1b | `CRM-CAP-034` |
| 2 | Apakah 8 menu sudah ada | Belum. Semuanya `Missing` | `CRM-CAP-038` s.d. `044` |
| 3 | Arti kunjungan selesai dan tanggal pulang (`CRM-OQ-018`) | `EncounterStatus.Completed` + `CompletedAt` untuk RJ/IGD; `InpEpisode.PhysicallyLeftAt` untuk rawat inap. Perlu keputusan untuk IGD yang lanjut rawat inap | `CRM-CAP-048`, `049`, `CRM-CONF-013` |
| 4 | Modul Mutu/PMKP dan IKP (`CRM-OQ-017`) | Tidak ada. Penerima = jabatan yang ditunjuk owner | `CRM-CAP-054` |
| 5 | Kemampuan platform notifikasi | In-app untuk staf dan email SMTP. WA/SMS otomatis tidak ada | `CRM-CAP-051`, `052`, `CRM-CONF-012` |
| 6 | Kalender hari kerja | Master libur HR ada, penghitung bersama belum ada | `CRM-CAP-055` |
| 7 | Unit organisasi dan kepala unit | Ada di master HR dan `WfpManagerAssignment` | `CRM-CAP-056` |
| 8 | Pola izin, atasan, worker, ekspor beraudit | Semua ada dan siap dipakai ulang | `CRM-CAP-057` s.d. `059` |
| 9 | Pencarian pasien NIK/telepon | Ada di membership, perlu adapter izin dan `WhatsAppNumber` | `CRM-CAP-047` |
| 10 | Tautan lama setelah menu pindah | Pola `redirects()` di `next.config.js` | `CRM-CAP-036`, `037` |

### Pertanyaan penutup untuk owner

1. **`CRM-CONF-012`:** sebelum gerbang WA/SMS ada, pesan kampanye dikirim lewat apa? Contoh pilihan:
   email otomatis ditambah WA manual per orang, menunggu gerbang, atau kampanye gelombang 3 hanya
   mencatat kegiatan dan peserta.
2. **`CRM-CONF-013`:** kunjungan IGD yang lanjut rawat inap dikirimi survei IGD, atau cukup survei
   rawat inap saat pulang? Apakah MCU dan Telemedicine ikut disurvei?
3. **`CRM-CONF-014`:** bagaimana CRM melindungi keluarga pasien yang meninggal? Misalnya selalu
   menyaring `IsDeceased`, menahan pengingat pasca pulang bila cara pulang `Unknown`, dan meminta
   `rawat-inap` menambah cara pulang meninggal.
4. **`CRM-OQ-017`:** jabatan mana yang menerima pemberitahuan Diduga IKP?
5. Telepon pasca pulang (`CRM-DEC-063`) juga untuk pasien pulang atas permintaan sendiri (APS) dan
   yang dirujuk keluar?

### Pemicu impact scan berikutnya

- Ada commit yang menyentuh `RegPatientEncounter`, `EncounterStatus`, `InpEpisode`/`InpDischargeType`,
  `MstPatient` (kontak atau `IsDeceased`), `HrdNotification`/`UnifiedNotificationGatewayService`,
  `MstHoliday`/`MstWorkCalendar`, `WfpManagerAssignment`, atau grup `healthServicesCrm` di FE.
- Gerbang WA/SMS atau blueprint `platform-notification` disetujui.
- Modul Mutu/PMKP mulai dirancang.
- Baris registry CRM disetujui (`CRM-OQ-016`).
