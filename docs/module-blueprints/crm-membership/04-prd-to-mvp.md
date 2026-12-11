# CRM Membership — PRD ke MVP

## 1. Identitas Dokumen

| Field | Nilai |
|---|---|
| Produk | Quilvian V2 |
| Modul | CRM Membership (kode `CRM`), di bawah Health Services / Patient Management |
| Status | `approved` oleh Yoga Aji Pratama, 2026-10-13 (`CRM-DEC-030`), untuk `MVP-0` s.d. `MVP-2`. `EPIC CRM-08`/`09` tetap `OPEN DECISION` |
| Owner | Yoga Aji Pratama |
| Repository target | `NewQuilvianSystemBackend` (`1aecf642`), `QuilvianSystemFrontendDev` (`f1e5e273a`) |
| Input | `02-backend-architecture.md` r1, `03-frontend-architecture.md` r1, `03-domain-architecture.md` r1 (`DOMAIN_ARCHITECTURE_PARTIAL`), `contracts/*` v1/v2, `erd/*` r1 |
| Cakupan | Pendaftaran, siklus hidup, dan status member pasien prioritas yang dibaca seluruh titik layanan |

## 2. Ringkasan Eksekutif

Rumah sakit menjual membership Silver, Gold, Platinum, dan Executive. Petugas CRM perlu
mendaftarkan member, melihat daftarnya, dan memastikan setiap titik layanan mengenali pasien
itu sebagai member **hanya selama** iurannya lunas dan masa berlakunya berjalan. Rilis pertama
memperbaiki data membership yang sudah ada agar aturannya benar, menambah pendaftaran yang
terkendali, dan membuat status member konsisten di seluruh aplikasi.

## 3. Masalah Produk

| Kondisi sekarang | Bukti |
|---|---|
| Data membership per pasien sudah ada, tetapi status dan tanggal diketik bebas | `CRM-CAP-002`, `CRM-CAP-003` |
| Membership tidak pernah kedaluwarsa, dan satu pasien bisa punya dua yang aktif | `CRM-CONF-004`, `CRM-CONF-005` |
| Akun kiosk bisa membuat membership. Petugas Marketing justru ditolak | `CRM-CONF-007` |
| Dua aturan "member aktif" yang berbeda (nurse station vs antrean RJ) | `CRM-CAP-016` |
| Kasir tidak bisa menagih iuran karena setiap tagihan wajib terikat kunjungan | `CRM-CAP-008` |
| Persen diskon per tingkat tersimpan tetapi tidak dipakai billing | `CRM-CAP-009` |
| Tidak ada menu CRM | `CRM-CAP-007` |

## 4. Visi Produk

1. Petugas CRM mencari pasien lewat No. RM, NIK, atau No. Telp, lalu memilih satu orang.
2. Petugas memilih tingkat. Sistem membuat nomor member dan pendaftaran Menunggu Pembayaran.
3. Pasien membayar iuran di kasir, dan membership Aktif selama 12 bulan.
4. Saat pasien berkunjung, pendaftaran mencatat tingkatnya. Antrean, nurse station, dan kasir membaca jawaban yang sama.
5. Tagihan kunjungan pribadi mendapat diskon sesuai tingkat.
6. Mendekati akhir, pasien memperpanjang dan periodenya tersambung tanpa jeda.
7. Hari setelah berakhir, pasien otomatis kembali Reguler.

## 5. Batas MVP

**Titik mulai:**

1. Pasien sudah terdaftar di master pasien (ber-No. RM).
2. Master tingkat berisi empat tingkat berbayar lengkap dengan nominal iuran dan persen diskon.
3. Petugas CRM punya izin `PatientMembership : *`.

**Titik akhir:**

1. Membership tercatat dengan status benar dan riwayat lengkap, dari pendaftaran sampai Kedaluwarsa, Di-upgrade, atau Dibatalkan.
2. Status member pasien terbaca sama di antrean RJ, nurse station, kiosk, dan layar CRM.
3. Membership lama sudah diverifikasi CRM.
4. *(Bergantung `DEC-CRM-001`)* Iuran dibayar di kasir dan membership aktif otomatis.
5. *(Bergantung persetujuan billing)* Diskon member diterapkan pada tagihan pribadi.

## 6. Pelaku Sasaran

| Pelaku | Tanggung jawab di MVP |
|---|---|
| Petugas CRM/Marketing | Mendaftarkan, memperpanjang, upgrade, membatalkan, memverifikasi data lama |
| Kasir | Menerima iuran (setelah `DEC-CRM-001`) |
| Admisi RJ/IGD | Melihat status member saat mendaftarkan kunjungan |
| Perawat nurse station | Melihat status member yang benar |
| Sistem terjadwal | Kedaluwarsa, mulai Terjadwal, batal tidak dibayar |

## 7. Pemilihan Kemampuan MVP

| Kemampuan | ID kemampuan asal | Keputusan MVP |
|---|---|---|
| Data membership dengan siklus hidup benar | `CRM-CAP-002`, `CRM-CAP-003` | Wajib. Tanpa ini status member salah |
| Satu aturan member aktif + proyeksi | `CRM-CAP-004`, `CRM-CAP-016` | Wajib. Tanpa ini layanan berbeda jawaban |
| Pencarian pasien dengan status member | `CRM-CAP-005` | Wajib. Langkah pertama pendaftaran |
| Otorisasi CRM dan penutupan pembuatan via kiosk | `CRM-CAP-006` | Wajib. Celah diskon |
| Halaman CRM | `CRM-CAP-007` | Wajib. Tanpa layar tidak ada yang mendaftar |
| Master tingkat dengan iuran | `CRM-CAP-001` | Wajib. Pendaftaran ditolak tanpa iuran |
| Tagihan iuran dan aktivasi | `CRM-CAP-008` | Wajib, tetapi **`OPEN DECISION`** (`DEC-CRM-001`). Tanpa ini membership baru tidak pernah Aktif, dan tidak ada jalan sementara yang diizinkan (`CRM-DEC-019` melarang bukti bayar manual) |
| Diskon di billing | `CRM-CAP-009` | Wajib, tetapi **`OPEN DECISION`** (persetujuan owner billing) |

## 8. Kemampuan yang Ditunda

| Kemampuan | ID asal | Alasan bersebab | Pengganti selama MVP |
|---|---|---|---|
| Wallet / prepaid | — | Uang titipan pasien butuh aturan akuntansi Finance (`CRM-DEC-009`) | Cara bayar biasa di kasir |
| Pengingat WA | — | Pemilik layanan WhatsApp belum diketahui (`CRM-OQ-003`) | CRM melihat filter "berakhir 30 hari lagi" di Daftar Membership |
| Kartu member | — | Bentuk cetak/digital belum diputuskan (`CRM-OQ-004`) | Nomor member di detail dan lookup |
| Suspended / turun tingkat | — | Belum ada keputusan (`CRM-OQ-002`) | Batal lalu daftar baru pada tingkat lain |
| Member keluarga / perusahaan | — | Di luar `CRM-DEC-006` | Daftar per pasien |
| Antrean kelipatan 5, reservasi tanpa poli, link konfirmasi | — | Milik rawat jalan/kiosk (`CRM-DEC-001`) | Antrean prioritas yang sudah ada (`CRM-CAP-011`) |

## 9. Alur Bisnis Target — `FLOW-CRM-MVP-001`

1. Petugas CRM membuka CRM → Daftar Membership, menekan **+ Pendaftaran Membership** (`CRM-DEC-033`), lalu mengetik No. Telp `0812-xxxx`.
2. Sistem menampilkan Ibu Sari (Reguler) dan Dika (Reguler). Petugas memilih Ibu Sari.
3. Petugas memilih Gold. Sistem menampilkan iuran Rp 2.400.000 (angka samaran).
4. Petugas menyimpan. Status Menunggu Pembayaran, nomor `MBR-2610-000123`, batas bayar 20 Okt 2026 09.00.
5. *(S2)* Kasir menerima iuran. Membership Aktif 13 Okt 2026 s.d. 12 Okt 2027.
6. Ibu Sari berobat RJ pada 14 Okt 2026. Pendaftaran mencatat snapshot Gold, dan antrean menandainya prioritas.
7. *(Persetujuan billing)* Tagihan pribadi mendapat diskon konsultasi dan farmasi Gold.
8. Pada 1 Okt 2027 Ibu Sari memperpanjang. Setelah lunas, statusnya Terjadwal 13 Okt 2027 s.d. 12 Okt 2028.
9. Pada 13 Okt 2027 pukul 00.05 WIB, Gold lama Kedaluwarsa dan perpanjangan menjadi Aktif.

## 10. Epic dan Functional Requirement

### EPIC CRM-01 — Fondasi data — `EXTEND`

| FR | Requirement yang dapat diuji |
|---|---|
| `FR-CRM-001` | Folder `PatientManagement/Membership` terdaftar di registry sebelum model `PatMembershipStatusHistory` dibuat |
| `FR-CRM-002` | Migration menambah 10 kolom `MstPatientMembership`, `AnnualFeeAmount` tingkat, dan tabel riwayat. Contoh: setelah migration, membership baru tanpa status eksplisit tersimpan `PendingPayment` (7) |
| `FR-CRM-003` | Semua membership lama menjadi Perlu Verifikasi dengan satu riwayat `LEGACY_FLAGGED`, dan proyeksi pasiennya kosong |
| `FR-CRM-004` | Tiga index unik bersyarat menolak baris kedua Aktif/Terjadwal/Menunggu untuk pasien yang sama |

### EPIC CRM-02 — Pendaftaran — `EXTEND`

| FR | Requirement |
|---|---|
| `FR-CRM-010` | `POST /admin` membuat membership Menunggu Pembayaran dengan nomor dari `NumberSeriesAllocator`, `FeeAmountSnapshot` dari tingkat, dan `PaymentDueAt` = simpan + 7 hari |
| `FR-CRM-011` | Pendaftaran ditolak untuk pasien tanpa RM (404), tingkat non-berbayar (400), iuran 0 (409), pasien yang masih Aktif (409), atau yang punya Menunggu (409) |
| `FR-CRM-012` | Perpanjangan diterima hanya bila hari ini ≥ tanggal akhir − 30 hari. Contoh: berakhir 12 Okt 2027, sehingga 11 Sep ditolak dan 12 Sep diterima |
| `FR-CRM-013` | Upgrade hanya ke `PriorityLevel` lebih tinggi |
| `FR-CRM-014` | `GET /admin/patient-lookup` mengembalikan semua pasien yang cocok dengan No. RM/NIK/No. Telp beserta status member, minimal 3 karakter |

### EPIC CRM-03 — Siklus otomatis — `MISSING / NEW`

| FR | Requirement |
|---|---|
| `FR-CRM-020` | Pada 00.05 WIB dan saat aplikasi mulai, Aktif yang tanggal akhirnya < hari ini menjadi Kedaluwarsa |
| `FR-CRM-021` | Terjadwal yang tanggal mulainya ≤ hari ini menjadi Aktif dalam transaksi yang sama dengan kedaluwarsanya periode lama |
| `FR-CRM-022` | Menunggu Pembayaran yang lewat `PaymentDueAt` menjadi Cancelled (`Unpaid`) |
| `FR-CRM-023` | Menjalankan ulang proses pada hari yang sama tidak menambah riwayat. Server mati 2 hari: putaran berikutnya memproses semua yang tertinggal |

### EPIC CRM-04 — Batal, verifikasi, catatan, riwayat — `EXTEND`

| FR | Requirement |
|---|---|
| `FR-CRM-030` | Batal wajib kategori dan alasan 10–500 karakter. Permintaan pasien tanpa refund |
| `FR-CRM-031` | Membatalkan Aktif yang punya Terjadwal ikut membatalkan Terjadwal dengan permintaan refund |
| `FR-CRM-032` | Verifikasi data lama: diakui dengan periode sah (Aktif, atau Kedaluwarsa bila sudah lewat) atau ditolak dengan alasan |
| `FR-CRM-033` | Hanya catatan yang bisa diubah, dan perubahan tercatat nilai lama-baru |
| `FR-CRM-034` | Setiap perubahan status menulis satu riwayat berisi pelaku, sumber, waktu, alasan |
| `FR-CRM-035` | Perintah dengan `expectedRowVersion` usang ditolak 409 |

### EPIC CRM-05 — Satu aturan member aktif — `EXTEND` (memperbaiki `CRM-CAP-004`)

| FR | Requirement |
|---|---|
| `FR-CRM-040` | `PatientMembershipStatusResolver` menjawab Aktif hanya bila status Aktif dan tanggal WIB masuk periode. Contoh: pukul 23.30 WIB di hari terakhir masih Aktif |
| `FR-CRM-041` | Proyeksi `MstPatient` hanya ditulis resolver. Formulir pasien tidak lagi mengubah `IsMember` |
| `FR-CRM-042` | Antrean RJ memakai resolver (`AG-03`, amendment rawat-jalan) |
| `FR-CRM-043` | Kiosk `/options` dan pencarian nomor member hanya mengembalikan membership Aktif |

### EPIC CRM-06 — Otorisasi — `EXTEND`

| FR | Requirement |
|---|---|
| `FR-CRM-050` | `POST /` dan `POST /kiosk` tidak ada lagi (404) |
| `FR-CRM-051` | Aksi baru memakai `Create`, `Update`, `Cancel`, `Verify`, `Read` pada resource `PatientMembership` |
| `FR-CRM-052` | `PUT`, `PATCH status`, dan `DELETE` lama mengembalikan 410 dengan petunjuk pengganti |

### EPIC CRM-07 — Halaman CRM — `EXTEND`

| FR | Requirement |
|---|---|
| `FR-CRM-060` | Menu CRM tampil bagi pemegang `PatientMembership : Read` |
| `FR-CRM-061` | Formulir hanya memuat cari pasien, tingkat, dan catatan |
| `FR-CRM-062` | Detail menampilkan riwayat dan tombol aksi sesuai status dan izin |
| `FR-CRM-063` | Semua pemanggilan memakai rute `/admin` |

### EPIC CRM-08 — Iuran dan aktivasi — `OPEN DECISION` (`DEC-CRM-001`)

| FR | Requirement |
|---|---|
| `FR-CRM-070` | Iuran lunas mengaktifkan (baru/upgrade) atau menjadwalkan (perpanjangan) lewat `ConfirmFeePaidAsync` |
| `FR-CRM-071` | Batal otomatis membatalkan tagihan iuran. Batal salah input atau Terjadwal meminta refund |

### EPIC CRM-09 — Diskon di billing dan snapshot IGD/rawat inap — `OPEN DECISION`

| FR | Requirement |
|---|---|
| `FR-CRM-080` | Diskon per kelompok asal item untuk kunjungan pribadi semua jenis, dihitung ulang mengikuti penjamin saat final |
| `FR-CRM-081` | Snapshot tingkat dicatat pada kunjungan IGD dan rawat inap (`AG-01`) |

## 11. Model Status yang Diusulkan

Menunggu Pembayaran → Aktif / Terjadwal → Kedaluwarsa. Status akhir lainnya: Di-upgrade,
Dibatalkan. Perlu Verifikasi khusus data lama. Invariant utama: per pasien paling banyak satu
Aktif, satu Terjadwal, dan satu Menunggu. Detail lengkap di
`contracts/state-transition-matrix.md`.

## 12. Sasaran Arsitektur

| Dipakai ulang | Diperluas | Baru |
|---|---|---|
| `MstPatient`, `NumberSeriesAllocator`, `RegQueue` snapshot, halaman patient-memberships | `MstPatientMembership`, `MstMembershipTier`, `MembershipStatus`, `PatientMembershipController`, `PatientController`, `OutpatientQueueClassificationService` | `PatMembershipStatusHistory`, `PatientMembershipService`, `PatientMembershipStatusResolver`, `PatientMembershipLifecycleHostedService`, tiga enum |

## 13. Sasaran Kemampuan API

### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/admin` | Daftar baru | `PatientMembership : Create` | `RegisterPatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `EPIC CRM-02` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/renewals` | Perpanjangan | `PatientMembership : Create` | `RenewPatientMembershipRequest` | sama | `EPIC CRM-02` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/upgrades` | Upgrade | `PatientMembership : Create` | `UpgradePatientMembershipRequest` | sama | `EPIC CRM-02` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/cancel` | Batal | `PatientMembership : Cancel` | `CancelPatientMembershipRequest` | sama | `EPIC CRM-04` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/verify` | Verifikasi data lama | `PatientMembership : Verify` | `VerifyLegacyPatientMembershipRequest` | sama | `EPIC CRM-04` | **Rencana (belum tersedia)** |
| `PATCH` | `/admin/{id}/notes` | Ubah catatan | `PatientMembership : Update` | `UpdatePatientMembershipNotesRequest` | sama | `EPIC CRM-04` | **Rencana (belum tersedia)** |
| `GET` | `/admin/{id}/status-histories` | Riwayat | `PatientMembership : Read` | - | `ApiResponse<List<PatientMembershipStatusHistoryResponse>>` | `EPIC CRM-04` | **Rencana (belum tersedia)** |
| `GET` | `/admin/patient-lookup` | Cari pasien + status | `PatientMembership : Read` | `PatientMembershipLookupQuery` | `ApiResponse<PagedResult<PatientMembershipLookupResponse>>` | `EPIC CRM-02` | **Rencana (belum tersedia)** |
| `GET` | `/admin/patients/{patientId}/active` | Status aktif pasien | `PatientMembership : Read` | `date?` | `ApiResponse<PatientActiveMembershipResponse>` | `EPIC CRM-05` | **Rencana (belum tersedia)** |

## 14. Matriks Kewenangan

| Peran | String izin |
|---|---|
| Petugas CRM/Marketing | `[AccessPermission("PatientMembership", "Read")]`, `[AccessPermission("PatientMembership", "Create")]`, `[AccessPermission("PatientMembership", "Update")]`, `[AccessPermission("PatientMembership", "Cancel")]`, `[AccessPermission("PatientMembership", "Verify")]` |
| Admisi, kasir | `[AccessPermission("PatientMembership", "Read")]` |
| Kiosk | `[Authorize(Policy = "KioskRead")]` untuk baca saja |

## 15. Batas Integrasi dan Billing

Modul ini **MUST NOT**: membuat tagihan atau tender sendiri, mencatat bukti bayar manual,
menerapkan diskon di luar billing, membuat tabel tagihan iuran sendiri, atau menyimpan saldo
wallet. Semua itu milik billing-kasir (`INT-04` s.d. `INT-07`).

## 16. Guardrail Regulasi

- NIK dan No. Telp adalah data pribadi pasien: tersamar di tampilan dan tidak masuk log.
- Status member tidak boleh memengaruhi urutan penanganan medis (`CRM-DEC-007`). Ini syarat keselamatan pasien dan keadilan layanan.
- Riwayat membership tidak dihapus (penandaan saja).

## 17. Kebutuhan Non-Fungsional

| ID | Kebutuhan |
|---|---|
| `NFR-001` | Setiap perintah atomik: status, riwayat, dan proyeksi tersimpan bersama atau tidak sama sekali |
| `NFR-002` | Kunci per pasien + index unik bersyarat mencegah dua Aktif/Terjadwal/Menunggu |
| `NFR-003` | `RowVersion` mencegah dua petugas menimpa perubahan satu sama lain |
| `NFR-004` | Semua perpindahan status tercatat di riwayat, bukan hanya di log |
| `NFR-005` | Semua aturan tanggal memakai kalender WIB |
| `NFR-006` | Proses terjadwal idempoten dan mengejar ketertinggalan |
| `NFR-007` | Gagal membaca status member tidak menahan pendaftaran kunjungan |

## 18. Skenario UAT

| ID | Epic | Jalur | Kondisi awal | Langkah | Hasil yang diharapkan |
|---|---|---|---|---|---|
| `UAT-01` | CRM-01 | Berhasil | Ada 3 membership lama | Jalankan migration | Ketiganya Perlu Verifikasi. Pasiennya terbaca Reguler |
| `UAT-02` | CRM-01 | Gagal | Membership Menunggu untuk pasien X | Coba sisipkan Menunggu kedua lewat basis data | Ditolak index unik |
| `UAT-03` | CRM-02 | Berhasil | Pasien ber-RM, Gold beriuran | Daftar Gold | Menunggu Pembayaran, nomor terbit, batas bayar 7 hari |
| `UAT-04` | CRM-02 | Gagal | Pasien masih Gold Aktif | Daftar baru Silver | Pesan menyarankan perpanjangan/upgrade (409) |
| `UAT-05` | CRM-02 | Gagal | Gold berakhir 12 Okt 2027, hari ini 1 Sep 2027 | Perpanjang | "Perpanjangan baru bisa mulai 12 Sep 2027" |
| `UAT-06` | CRM-03 | Berhasil | Aktif berakhir kemarin | Tunggu 00.05 WIB | Kedaluwarsa, nurse station menampilkan Reguler |
| `UAT-07` | CRM-03 | Gagal | Menunggu dengan batas bayar lewat | Kasir mencoba melunasi (setelah S2) | Ditolak, pendaftaran sudah batal |
| `UAT-08` | CRM-04 | Berhasil | Data lama Perlu Verifikasi | CRM mengakui dengan periode sah | Aktif, riwayat `LEGACY_ACCEPTED` |
| `UAT-09` | CRM-04 | Gagal | Membership Aktif | Batal tanpa alasan | Ditolak, minta alasan |
| `UAT-10` | CRM-05 | Berhasil | Pasien kedaluwarsa | Buka nurse station dan daftar antrean RJ | Keduanya Reguler |
| `UAT-11` | CRM-05 | Gagal | Admisi membuka formulir pasien | Mencentang "Member" | Tidak berpengaruh, status tetap dari membership |
| `UAT-12` | CRM-06 | Berhasil | Akun kiosk | Cari nomor member aktif | Pasien ditemukan |
| `UAT-13` | CRM-06 | Gagal | Akun kiosk | Mencoba membuat membership | Ditolak (404) |
| `UAT-14` | CRM-07 | Berhasil | Petugas CRM bukan Administrator | Buka menu CRM dan daftar | Berhasil |
| `UAT-15` | CRM-07 | Gagal | Dua petugas membuka detail yang sama | Keduanya membatalkan | Satu berhasil, satu mendapat "baru saja diubah petugas lain" |

## 19. Definition of Done

| Butir | Bukti |
|---|---|
| Registry folder `PatientManagement/Membership` disetujui sebelum model dibuat | Baris registry + `FR-CRM-001` |
| Migration diterapkan di lokal tanpa galat, dan data lama menjadi Perlu Verifikasi | `UAT-01`, `AT-27` |
| Tidak mungkin ada dua Aktif/Terjadwal/Menunggu untuk satu pasien | `UAT-02`, `AT-12` |
| Pendaftaran baru, perpanjangan, upgrade mengikuti aturan | `UAT-03` s.d. `UAT-05`, `AT-11`, `AT-13`, `AT-14`, `AT-30`, `AT-31` |
| Kedaluwarsa, mulai Terjadwal, dan batal tidak dibayar berjalan otomatis | `UAT-06`, `AT-06`, `AT-08`, `AT-31` |
| Status member sama di semua layanan | `UAT-10`, `AT-36` |
| Kiosk tidak bisa membuat, petugas CRM bisa | `UAT-13`, `UAT-14` |
| Master tingkat berisi empat tingkat beriuran | Rencana data master awal (`02-backend-architecture.md` §8) |
| Iuran mengaktifkan membership | **Belum** dapat dijawab. Menunggu `DEC-CRM-001` (`FR-CRM-070`) |
| Diskon diterapkan billing | **Belum** dapat dijawab. Menunggu persetujuan billing (`FR-CRM-080`) |

## 20. Urutan Pengiriman dan Pertanyaan Terbuka

| Gelombang | Isi | Syarat mulai |
|---|---|---|
| `MVP-0` | `EPIC CRM-01` | Blueprint disetujui, registry folder disetujui |
| `MVP-1` | `EPIC CRM-02`, `EPIC CRM-04`, `EPIC CRM-06` | `MVP-0` selesai |
| `MVP-2` | `EPIC CRM-03`, `EPIC CRM-05`, `EPIC CRM-07` | `MVP-1` selesai. `FR-CRM-042` menunggu persetujuan owner rawat-jalan |
| — | `EPIC CRM-08`, `EPIC CRM-09` | **Tidak masuk gelombang mana pun** sampai keputusannya turun |
| `POST-MVP` | Kemampuan di bagian 8 | Di luar rilis pertama |

| Pertanyaan | Siapa yang menjawab | Dampak bila belum dijawab | Memblokir |
|---|---|---|:---:|
| `DEC-CRM-001`: tagihan iuran non-kunjungan, akuntansi, penyetuju refund, penerapan diskon | Owner billing-kasir + Finance | Membership baru tidak bisa Aktif. `EPIC CRM-08`/`09` tidak dapat dimulai | **Ya** |
| `AG-01`: snapshot pada kunjungan IGD/rawat inap | Owner Registration | Diskon IGD/rawat inap tidak dapat diterapkan | Ya (untuk `EPIC CRM-09`) |
| `AG-03`: antrean RJ memakai resolver | Owner rawat-jalan | `FR-CRM-042` tertunda. Antrean RJ tetap memakai aturannya sendiri yang sudah mendekati benar | Tidak |
| `CRM-OQ-001`: nominal iuran dan persen diskon | Yoga Aji Pratama / Marketing | Pendaftaran ditolak (`VAL-03`) | Tidak untuk development, ya untuk go-live |

**Development lock:** terbatas. Owner mengizinkan perencanaan `MVP-0` s.d. `MVP-2` dan menerima
bahwa rilis ini belum bisa mengaktifkan member baru (`CRM-DEC-030`). `AG-04` dan dua usulan
perilaku sudah disetujui (`CRM-DEC-029`). `EPIC CRM-08`/`09` tetap tidak masuk gelombang mana
pun sampai `DEC-CRM-001` diputuskan.

---

# Revisi 1b — Rekap Iuran Membership dan Sisi CRM Tagihan Iuran (2026-12-03)

## 1b.1 Identitas Dokumen

| Field | Nilai |
|---|---|
| Status | **`approved` oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`)**. Bagian 1–20 di atas tetap berlaku untuk `MVP-0` s.d. `MVP-2` |
| Owner | Yoga Aji Pratama |
| Repository target | `NewQuilvianSystemBackend` (`06e5707c`), `QuilvianSystemFrontendDev` (`f1e568ec1`) |
| Input | `02-backend-architecture.md` revisi 1b (bagian 11–20), `03-frontend-architecture.md` revisi 1b, `03-domain-architecture.md` revisi 1b (`DOMAIN_ARCHITECTURE_PARTIAL`, slice siap independen), `02-requirement-completeness-assessment.md` revisi 1b, `contracts/*` (API `v3`, state/validasi/integrasi/izin `v2`, semuanya `approved`), `00-interview-decisions.md` `CRM-DEC-051` s.d. `053`, `erd/*` revisi 1b, `testing/acceptance-test-matrix.md` `AT-38` s.d. `AT-66` |
| Cakupan | Rekap iuran membership untuk operasional CRM, batal berdana, dan penerima kabar pembalikan pembayaran |

## 1b.2 Ringkasan Eksekutif

Sejak 19 Oktober 2026 kasir sudah menerima iuran membership, dan membership aktif otomatis saat
lunas. Petugas CRM belum punya satu tempat untuk melihat siapa yang mendaftar, berapa yang sudah
dibayar, dan mana yang bermasalah. Revisi ini menambah **Rekap Iuran Membership**: satu baris per
pendaftaran dengan Status Bayar dari Billing dan status membership dari CRM, beserta tanda
peringatan dan unduhan Excel. Revisi ini juga memperbaiki dua kebuntuan di CRM. Pendaftaran yang
dibayar sebagian kini bisa batal dengan dana tercatat "Perlu Refund". Pembayaran yang dibalik
kasir akan menurunkan membership begitu Billing mengirim kabarnya.

Angka resmi iuran tetap milik Finance (`CRM-DEC-035`). Rekap ini rekap operasional.

## 1b.3 Masalah Produk

| Kondisi sekarang | Bukti |
|---|---|
| Tidak ada rekap pendaftaran beserta status bayarnya di CRM. Halaman tagihan iuran ada di Billing dengan izin Billing | `CRM-CAP-019`, `CRM-CAP-020` |
| Pendaftaran yang dibayar sebagian tergantung: tidak bisa dibayar dan tidak bisa dibatalkan | `CRM-CONF-009` |
| Pembayaran yang dibalik setelah aktif membuat pasien tetap member tanpa membayar | `CRM-CONF-010` |
| Uang iuran belum tercatat sebagai penerimaan resmi Finance | `CRM-CONF-011` (di luar CRM) |

## 1b.4 Batas Rilis Revisi 1b

**Titik mulai:**

1. `MVP-0` s.d. `MVP-2` sudah terkirim, dan tagihan iuran sudah berjalan (`CRM-CAP-017`, `023`).
2. Aksi `PatientMembership : ReadFeeRecap` sudah dipasang ke jabatan pemakai lewat Role Access.

**Titik akhir:**

1. Pemegang izin rekap membuka menu CRM → Rekap Iuran Membership, menyaring jenis dan tanggal,
   melihat Status Bayar, status membership, tanda, total, dan rincian pembayaran, lalu
   mengunduh Excel berketerangan "bukan laporan keuangan resmi".
2. Pendaftaran yang dibayar sebagian batal pada hari ke-7 atau oleh petugas, dan tampil "Batal –
   Perlu Refund" beserta jumlahnya.
3. CRM siap menerima kabar pembalikan: membership turun ke Menunggu Pembayaran, atau membership
   lama dipulihkan untuk upgrade. Efeknya di produksi baru terasa setelah Billing mengirim kabar
   (`DEC-CRM-007`).

## 1b.5 Pelaku Sasaran

| Pelaku | Tanggung jawab |
|---|---|
| Petugas CRM/Marketing | Membaca rekap, menindaklanjuti tanda, membatalkan pendaftaran berdana dengan alasan |
| Supervisor CRM | Membaca dan mengunduh rekap |
| Staf Finance (bila diberi izin) | Membaca rekap untuk pencocokan, tanpa akses kelola membership |
| Sistem terjadwal | Membatalkan pendaftaran berdana yang lewat batas bayar |
| Billing (sistem) | Mengirim kabar pembalikan, setelah `DEC-CRM-007` |

## 1b.6 Kemampuan `MUST HAVE`

| Kemampuan | ID kemampuan asal | Alasan wajib |
|---|---|---|
| Rekap satu baris per pendaftaran dengan Status Bayar | `CRM-CAP-017`, `CRM-CAP-018`, `CRM-CAP-020` | Inti permintaan owner |
| Rincian pembayaran tanpa nama kasir | `CRM-CAP-021` | `CRM-DEC-037`, `048` |
| Tanda ketidaksesuaian, Perlu Refund, Pembayaran Dibalik | `CRM-CAP-022` | Tanpa tanda, kasus `CRM-CONF-009`/`010` tidak terlihat |
| Izin rekap terpisah dan menu Rekap | `CRM-CAP-029`, `CRM-CAP-030` | Staf Finance butuh akses baca saja |
| Unduh Excel dengan audit | `CRM-CAP-031` | `CRM-DEC-044` |
| Batal berdana sisi CRM | `CRM-CAP-024` | Mengakhiri pendaftaran yang tergantung (`CRM-CONF-009`) |
| Penerima kabar pembalikan | `CRM-CAP-025` | Prasyarat penyelesaian `CRM-CONF-010` |

## 1b.7 Kemampuan yang Ditunda

| Kemampuan | ID asal | Alasan bersebab | Pengganti selama menunggu |
|---|---|---|---|
| Pengembalian dana iuran dan status "Sudah Dikembalikan" | `CRM-CAP-026` | Uang keluar butuh keputusan Billing dan Finance (`DEC-CRM-006`) | Rekap menampilkan daftar kerja "Perlu Refund". Dana tetap tercatat di tagihan. Uang **tidak** dikembalikan di luar sistem (`CRM-DEC-046`) |
| Pengirim kabar pembalikan di Billing | `CRM-CAP-025` | Kontrak integrasi milik Billing (`DEC-CRM-007`) | Rekap menandai "Tidak Sesuai" dan "Pembayaran Dibalik" untuk membership Aktif yang tagihannya tidak lagi lunas. Petugas CRM melapor ke kasir |
| Penerimaan iuran resmi di Finance dan jurnal | `CRM-CAP-027`, `CRM-CAP-028` | `DEC-CRM-009`, `010` | Iuran tetap terhitung di laporan shift kasir. Rekap CRM dapat dibuka staf Finance untuk pencocokan sementara |

## 1b.8 Alur Bisnis Target — `FLOW-CRM-MVP-002`

1. Petugas CRM membuka CRM → Rekap Iuran Membership. Rekap terbuka dengan Jenis = Baru, dasar
   Tanggal Daftar, bulan berjalan.
2. Petugas melihat 10 pendaftaran Baru Desember. Ringkasan: nominal Rp 24.000.000, sudah dibayar
   Rp 19.000.000.
3. Satu baris bertanda "Batal – Perlu Refund Rp 1.000.000" dan satu baris "Tidak Sesuai" serta
   "Pembayaran Dibalik". Petugas membuka rincian baris kedua dan melihat transfer berstatus
   "Dibalik" dengan nomor kwitansinya.
4. Petugas mengganti dasar tanggal ke Tanggal Lunas, Jenis = Semua, lalu mengunduh Excel untuk
   dicocokkan dengan Finance.
5. Pada 20 Okt 00.05 WIB, pendaftaran Gold yang baru dibayar Rp 1.000.000 batal otomatis dan masuk
   daftar Perlu Refund.
6. *(Setelah `DEC-CRM-007`)* Kasir membalik transfer Gold. Dalam hitungan detik membership kembali
   Menunggu Pembayaran dengan batas 7 hari, dan kunjungan baru tercatat Reguler.

## 1b.9 Epic dan Functional Requirement

### EPIC CRM-08 — Iuran dan aktivasi — `EXISTING / REUSE` (diakui `CRM-DEC-045`)

Status `OPEN DECISION` di bagian 10 diganti untuk sisi CRM. Kode sudah ada sejak 19 Okt 2026.
Ratifikasi owner billing (`DEC-CRM-001` sisa) tidak memblokir CRM (`S2-R-02`).

| FR | Requirement | Disposisi |
|---|---|---|
| `FR-CRM-070` | Iuran lunas mengaktifkan (baru/upgrade) atau menjadwalkan (perpanjangan) lewat `ConfirmFeePaidAsync` | `EXISTING / REUSE` (`CRM-CAP-023`) |
| `FR-CRM-071` | Batal tanpa dana membatalkan tagihan iuran. Refund salah input dan Terjadwal | Batal tanpa dana: `EXISTING / REUSE`. Refund: `OPEN DECISION` (`DEC-CRM-006`) |

### EPIC CRM-10 — Rekap Iuran Membership — `MISSING / NEW`

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-100` | Port `IMembershipFeeChargePort` menambah `QueryChargeRecapRows()` dan `GetPaymentLinesAsync()`. Implementasi Billing hanya membaca tabel Billing | `EXTEND` |
| `FR-CRM-101` | `GET /admin/fee-recap` mengembalikan satu baris per pendaftaran Baru/Perpanjangan/Upgrade. Bawaan Jenis Baru, dasar Tanggal Daftar, bulan berjalan WIB. Contoh: 10 Baru + 4 Perpanjangan + 1 Upgrade → 10 baris bawaan, 15 dengan Semua Jenis | `MISSING / NEW` |
| `FR-CRM-102` | Dasar Tanggal Lunas menyaring waktu lunas dengan batas hari WIB, dan pendaftaran belum lunas tidak ikut | `MISSING / NEW` |
| `FR-CRM-103` | "Sudah Dibayar" adalah dana bersih Billing dan sama dengan halaman tagihan kasir | `MISSING / NEW` |
| `FR-CRM-104` | Tanda ketidaksesuaian (a)/(b), Perlu Refund, dan Pembayaran Dibalik sesuai `02-backend-architecture.md` bagian 15.3 | `MISSING / NEW` |
| `FR-CRM-105` | Total dihitung atas seluruh baris yang cocok filter | `MISSING / NEW` |
| `FR-CRM-106` | Rincian pembayaran tanpa nama kasir, catatan kasir, dan referensi penyedia | `MISSING / NEW` |
| `FR-CRM-107` | Seluruh endpoint rekap memakai `PatientMembership : ReadFeeRecap` | `EXTEND` |
| `FR-CRM-108` | Unduh Excel sesuai filter, berketerangan "Rekap operasional CRM, bukan laporan keuangan resmi", rentang ≤ 366 hari, dan tercatat di audit tanpa nama pasien | `MISSING / NEW` |
| `FR-CRM-109` | Menu Rekap di grup CRM bagi pemegang `ReadFeeRecap`. Pemegang izin rekap saja melihat grup CRM berisi satu menu | `EXTEND` |

### EPIC CRM-11 — Batal berdana sisi CRM — `EXTEND`

| FR | Requirement | Disposisi |
|---|---|---|
| `FR-CRM-110` | Menunggu Pembayaran dengan tagihan Dibayar Sebagian dibatalkan otomatis pada batas bayar (kategori `Unpaid`). Dana tetap di tagihan | `EXTEND` (memperbaiki `CRM-CONF-009`) |
| `FR-CRM-111` | Petugas dapat membatalkan pendaftaran yang sama dengan alasan wajib | `EXTEND` |
| `FR-CRM-112` | Tagihan Lunas dengan membership Menunggu tidak dibatalkan (aktivasi tertunda) | `EXISTING / REUSE` (dipertahankan) |
| `FR-CRM-113` | Dialog batal menampilkan peringatan dana yang akan tercatat Perlu Refund | `EXTEND` |

### EPIC CRM-12 — Penerima kabar pembalikan — `MISSING / NEW`

| FR | Requirement | Disposisi |
|---|---|---|
| `FR-CRM-120` | `ApplyFeePaymentReversedAsync` mengembalikan Aktif (`New`/`Upgrade`) atau Terjadwal (`Renewal`) ke Menunggu Pembayaran dengan batas pembalikan + 7 hari | `MISSING / NEW` |
| `FR-CRM-121` | Upgrade yang dibalik memulihkan membership lama sampai tanggal akhir aslinya, atau Kedaluwarsa bila sudah lewat | `MISSING / NEW` |
| `FR-CRM-122` | Kabar ganda dan kabar untuk tagihan yang sudah Lunas lagi tidak mengubah apa pun | `MISSING / NEW` |
| `FR-CRM-123` | Perpanjangan Terjadwal yang dibalik saat pasien punya pendaftaran Menunggu Pembayaran lain yang bukan turunannya menjawab `NeedsReview` tanpa perubahan (`DSN-CRM-05`) | `MISSING / NEW` |
| `FR-CRM-125` | Perpanjangan yang sudah Aktif lalu dibalik kembali ke Menunggu Pembayaran 7 hari tanpa memulihkan apa pun. Lunas ulang: periode mulai tanggal lunas (`CRM-DEC-052`, `CRM-ASM-004`) | `MISSING / NEW` |
| `FR-CRM-126` | Pendaftaran turunan (perpanjangan/upgrade Menunggu Pembayaran, perpanjangan Terjadwal) dari membership Aktif yang dibalik dibatalkan sistem dalam transaksi yang sama, kategori "Induk dibalik", dan dananya bertanda Perlu Refund (`CRM-DEC-051`) | `MISSING / NEW` |
| `FR-CRM-127` | Perpanjangan Terjadwal yang dulu dibatalkan oleh upgrade tetap Batal saat upgrade itu dibalik (`CRM-ASM-003`) | `MISSING / NEW` |
| `FR-CRM-124` | Pengirim di Billing | `OPEN DECISION` (`DEC-CRM-007`). **Tidak** termasuk epic ini |

### EPIC CRM-13 — Refund iuran, pembatalan tagihan berdana, dan penerimaan Finance — `OPEN DECISION`

| FR | Requirement | Disposisi |
|---|---|---|
| `FR-CRM-130` | Tagihan berdana dibatalkan, kredit dapat-dikembalikan terbit, refund lewat `FinPatientRefundRequest`, rekap "Sudah Dikembalikan" | `OPEN DECISION` (`DEC-CRM-006`) |
| `FR-CRM-131` | Penerimaan iuran dan pembaliknya di Finance, pencocokan AC 32 | `OPEN DECISION` (`DEC-CRM-009`, `010`) |

## 1b.10 Sasaran Kemampuan API

### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/admin/fee-recap/filters/metadata` | Pilihan filter | `PatientMembership : ReadFeeRecap` | - | `ApiResponse<PatientMembershipFeeRecapMetadataResponse>` | `EPIC CRM-10` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap` | Rekap | `PatientMembership : ReadFeeRecap` | `PatientMembershipFeeRecapQuery` | `ApiResponse<PatientMembershipFeeRecapPageResponse>` | `EPIC CRM-10` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap/{membershipId}/payments` | Rincian pembayaran | `PatientMembership : ReadFeeRecap` | - | `ApiResponse<List<PatientMembershipFeePaymentResponse>>` | `EPIC CRM-10` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap/export` | Unduh Excel | `PatientMembership : ReadFeeRecap` | `PatientMembershipFeeRecapQuery` | Berkas `.xlsx` | `EPIC CRM-10` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/cancel` | Batal (perilaku berdana diubah) | `PatientMembership : Cancel` | `CancelPatientMembershipRequest` | tetap | `EPIC CRM-11` | **Perilaku diubah (belum tersedia)** |

## 1b.11 Matriks Kewenangan — Tambahan

| Peran | String izin |
|---|---|
| Petugas CRM/Marketing, Supervisor CRM | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` (ditambah izin yang sudah dimiliki) |
| Staf Finance (bila owner menghendaki) | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` saja |

## 1b.12 Batas Integrasi dan Billing

Modul ini **MUST NOT**: menulis ke tabel Billing atau Finance, membatalkan tagihan berdana,
menerbitkan refund, menyimpan jumlah dana di membership, membuat tabel rekap, atau menurunkan
membership karena pembalikan tanpa kabar dari Billing. Perubahan di `BillingMembershipFeeService`
terbatas pada implementasi baca port (`FR-CRM-100`) dan diberitahukan ke owner billing lewat
`CRM-DECREQ-002` butir F.

## 1b.13 Guardrail Regulasi dan Non-Fungsional

| ID | Kebutuhan |
|---|---|
| `NFR-008` | Rekap hanya menampilkan nama dan No. RM. NIK, No. Telp, dan alamat tidak dibaca |
| `NFR-009` | Audit unduhan tanpa nama pasien. Kata kunci pencarian ditulis tersamar |
| `NFR-010` | Rekap dan unduhan tidak mengubah data apa pun (`INV-15`) |
| `NFR-011` | Rekap satu bulan (± 300 baris) tampil dalam 2 detik pada data dev. Unduhan 12 bulan selesai dalam 15 detik |
| `NFR-012` | Penerima kabar pembalikan idempoten dan berjalan dalam satu transaksi di bawah kunci pasien |

## 1b.14 Skenario UAT

| ID | Epic | Jalur | Kondisi awal | Langkah | Hasil yang diharapkan |
|---|---|---|---|---|---|
| `UAT-16` | CRM-10 | Berhasil | 3 Baru, 1 Perpanjangan bulan ini | Buka Rekap | 3 baris Baru. Pilih Semua Jenis: 4 baris |
| `UAT-17` | CRM-10 | Berhasil | Daftar 30 Nov, lunas 2 Des | Dasar Tanggal Daftar November, lalu Tanggal Lunas Desember | Muncul di keduanya |
| `UAT-18` | CRM-10 | Berhasil | Satu tender transfer dibalik di kasir | Buka Rekap | Baris bertanda "Tidak Sesuai" dan "Pembayaran Dibalik". Rincian menunjukkan "Dibalik" tanpa nama kasir |
| `UAT-19` | CRM-10 | Berhasil | Staf Finance dengan izin rekap saja | Buka aplikasi | Grup CRM hanya berisi Rekap. Rekap terbuka |
| `UAT-20` | CRM-10 | Gagal | Staf Finance yang sama | Buka alamat Daftar Membership langsung | Ditolak (403) |
| `UAT-21` | CRM-10 | Berhasil | Filter Tanggal Lunas Desember, Semua Jenis | Unduh | Berkas berisi baris yang sama, dengan keterangan "bukan laporan keuangan resmi". Audit mencatat unduhan |
| `UAT-22` | CRM-10 | Gagal | — | Unduh rentang 1 Des 2025 s.d. 31 Des 2026 | Pesan rentang paling lama 12 bulan |
| `UAT-23` | CRM-11 | Berhasil | Gold dibayar Rp 1.000.000 lewat satu tender, batas bayar lewat | Tunggu proses 00.05 WIB | Membership Dibatalkan. Rekap "Batal – Perlu Refund Rp 1.000.000" |
| `UAT-24` | CRM-11 | Gagal | Pendaftaran yang sama sebelum batas | Petugas membatalkan tanpa alasan | Ditolak, minta alasan |
| `UAT-25` | CRM-11 | Gagal | Pendaftaran batal berdana | Kasir mencoba menerima sisa pembayaran | Ditolak, membership tidak lagi menunggu pembayaran |
| `UAT-26` | CRM-12 | Berhasil | Upgrade Silver → Gold lunas | Kabar pembalikan dikirim lewat pengirim tiruan di lingkungan uji | Gold Menunggu Pembayaran (batas 7 hari), Silver Aktif kembali |
| `UAT-27` | CRM-12 | Gagal | Kabar yang sama | Kirim ulang | Tidak ada perubahan atau riwayat tambahan |

`UAT-26` dan `UAT-27` dijalankan lewat harness uji dengan pengirim tiruan, bukan lewat layar,
karena penerima tidak punya endpoint (`CRM-DEC-047`). UAT lewat layar kasir menyusul setelah
`DEC-CRM-007` disetujui dan dibangun.

## 1b.15 Definition of Done

| Butir | Bukti |
|---|---|
| Rekap menampilkan satu baris per pendaftaran dengan dua status dan tanda yang benar | `AT-38` s.d. `AT-46`, `UAT-16` s.d. `UAT-18` |
| Izin rekap terpisah berjalan, termasuk pemegang izin rekap saja | `AT-52`, `AT-53`, `UAT-19`, `UAT-20` |
| Unduhan sesuai filter, berketerangan, dan teraudit tanpa data pasien | `AT-54`, `AT-55`, `UAT-21`, `UAT-22` |
| Rincian tanpa nama kasir | `AT-56` |
| Rekap tidak mengubah data dan tidak menampilkan NIK/No. Telp | `AT-65`, `AT-66` |
| Batal berdana berjalan otomatis dan oleh petugas, dan dana tidak hilang | `AT-47` s.d. `AT-51`, `UAT-23` s.d. `UAT-25` |
| Penerima pembalikan lulus seluruh uji unit, termasuk idempotency, pembatalan turunan, dan kasus `NeedsReview` (`DSN-CRM-05`) | `AT-57` s.d. `AT-63`, `AT-67` s.d. `AT-70`, `UAT-26`, `UAT-27` |
| Aksi `ReadFeeRecap` terpasang di Role Access jabatan uji | Tangkapan Role Access + `AT-53` |
| Pembalikan menurunkan membership di produksi | **Belum** dapat dijawab. Menunggu `DEC-CRM-007` |
| Refund iuran dan penerimaan resmi Finance | **Belum** dapat dijawab. Menunggu `DEC-CRM-006`, `009`, `010` |

## 1b.16 Urutan Pengiriman dan Pertanyaan Terbuka

| Gelombang | Isi | Syarat mulai |
|---|---|---|
| `MVP-3` | `EPIC CRM-10`, `EPIC CRM-11` | Revisi 1b disetujui owner (**terpenuhi**, `CRM-DEC-053`). Owner billing diberi tahu butir F (tidak menunggu jawabannya) |
| `MVP-4` | `EPIC CRM-12` | `MVP-3` selesai. Dapat dikirim sebelum `DEC-CRM-007`, karena tanpa pemanggil di produksi |
| — | `EPIC CRM-13` | **Tidak masuk gelombang mana pun** sampai `DEC-CRM-006`, `009`, `010` diputuskan |

| Pertanyaan | Siapa yang menjawab | Dampak bila belum dijawab | Memblokir |
|---|---|---|:---:|
| `DEC-CRM-006`: pembatalan tagihan berdana dan refund iuran | Owner `billing-kasir`, Yasmin | Daftar "Perlu Refund" bertambah tanpa jalan keluar | Ya, untuk `EPIC CRM-13` saja |
| `DEC-CRM-007`: pengirim kabar pembalikan | Owner `billing-kasir` | `EPIC CRM-12` tidak berefek di produksi. Kasus tetap tampak di rekap | Tidak untuk pengiriman `MVP-4`. Ya untuk efek produksi |
| ~~`DEC-CRM-008`: dua kasus tepi pembalikan~~ | Yoga Aji Pratama | **Ditutup** pass 5b (`CRM-ASM-003`, `004`, `CRM-DEC-052`) | — |
| `DEC-CRM-009`, `010`: penerimaan Finance dan akuntansi | Owner `billing-kasir`, Yasmin, owner `accounting` | Rekap belum dapat dicocokkan resmi dengan Finance | Ya, untuk `FR-CRM-131` saja |
| ~~`DSN-CRM-01`: pembalikan saat ada Menunggu/Terjadwal lain~~ | Yoga Aji Pratama | **Ditutup** oleh `CRM-DEC-051` (turunan ikut batal) | — |
| ~~`DSN-CRM-02`: penajaman aturan Perlu Refund ke `1b-F`~~ | Yoga Aji Pratama | **Ditutup**: disetujui `CRM-DEC-053`, `1b-F` diselaraskan | — |
| `DSN-CRM-05`: perpanjangan Terjadwal dibalik saat ada Menunggu lain yang bukan turunannya | Yoga Aji Pratama, bila kasusnya muncul | Dijawab `NeedsReview` (fail-closed), tampak di rekap | Tidak |
| `DSN-CRM-04`: pembalikan lintas bulan dalam pencocokan AC 32 | Yasmin, saat `DEC-CRM-009` | Selisih penjelasan antara rekap dan Finance | Tidak bagi CRM |
| Ratifikasi tagihan iuran (`DEC-CRM-001` sisa) | Owner `billing-kasir` | Keabsahan sisi billing belum tertulis | Tidak bagi CRM (`S2-R-02`) |

**Development lock:** terbuka untuk `MVP-3` dan `MVP-4`. Revisi 1b disetujui Yoga Aji Pratama
2026-12-03 (`CRM-DEC-053`), dan tidak ada pertanyaan memblokir untuk keduanya, sehingga keduanya
boleh diteruskan ke `/plan-module-delivery`. `EPIC CRM-13` tetap di luar gelombang.
