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

---

# Revisi 2 — Perluasan Modul CRM: 8 Menu Baru di Perusahaan (2026-12-15, `approved` `CRM-DEC-080`)

Bagian 1–20 (`MVP-0` s.d. `MVP-2`) dan revisi 1b (`MVP-3`, `MVP-4`) tetap berlaku dan tidak diubah.
Revisi ini menambah gelombang `MVP-5` s.d. `MVP-8`.

## R2.1 Identitas Dokumen

| Field | Nilai |
|---|---|
| Produk | Quilvian SIMRS |
| Modul | `crm-membership`, diperluas menjadi modul CRM 10 menu di bagian Perusahaan |
| Status | **`approved`**. Owner: Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-12-15 (`CRM-DEC-080`) |
| Repository target | `NewQuilvianSystemBackend` (`120cceed`, branch `yoga`), `QuilvianSystemFrontendDev` (`e822eaef3`, branch `YogaV2`) |
| Input | `00-interview-decisions.md` `CRM-DEC-054` s.d. `079` (`078`/`079` dari closure pass 6g), `CRM-ASM-005` s.d. `007`, `AC-P6-01` s.d. `23`, `CRM-FE-007`/`008`; `01-existing-capability-map.md` `CRM-CAP-034` s.d. `061`; `02-requirement-completeness-assessment.md` R2 (`G-03` s.d. `G-10` `PROPOSED`); `03-domain-architecture.md` revisi 2 (`DOMAIN_ARCHITECTURE_READY`, slice `S7`–`S14`); `02-backend-architecture.md` bagian 21–30; `03-frontend-architecture.md` revisi 2; kontrak API `v4`, state/validasi/integrasi/izin `v3` (semuanya `draft`); `erd/customer-relationship.md`; `testing/acceptance-test-matrix.md` `AT-71` s.d. `AT-133` |
| Cakupan | Pemindahan grup CRM ke Perusahaan, lalu Pengaduan, Survei, Pengingat, Calon Pasien & Interaksi, Profil & Hubungan Pasien, Kampanye, Dashboard, dan Laporan CRM |

## R2.2 Ringkasan Eksekutif

Rumah sakit butuh satu tempat untuk mengelola hubungan dengan pasien di luar pelayanan klinis.
Tempat itu dipakai untuk mencatat dan menuntaskan pengaduan tepat waktu, mengukur kepuasan
(IKM dan NPS), menghubungi pasien pada saat yang tepat, mengelola calon pasien, serta menjalankan
kampanye kesehatan. Semua itu dikerjakan tanpa membuka isi klinis dan tanpa mengirim promosi
kepada orang yang tidak setuju.

Revisi ini memindahkan grup CRM ke bagian Perusahaan dan menambah delapan menu dalam empat gelombang.
Urutannya mengikuti `CRM-DEC-069`: kewajiban regulasi lebih dulu (pengaduan dan survei), lalu
kontak pasien, kampanye, dan terakhir dashboard dan laporan. Daftar Membership dan Rekap Iuran tidak
dibangun ulang dan cukup ikut pindah.

## R2.3 Masalah Produk

| Kondisi sekarang | Bukti |
|---|---|
| Grup CRM ada di Pelayanan Kesehatan dan hanya berisi dua menu membership | `CRM-CAP-035`; `menu-items.jsx` L5795–5826 |
| Tidak ada tempat mencatat pengaduan, target waktu, penerusan ke unit, atau pemberitahuan Diduga IKP | `CRM-CAP-041`, `CRM-CAP-054` (Mutu/PMKP belum ada) |
| Tidak ada survei kepuasan tertaut kunjungan maupun nilai IKM | `CRM-CAP-042`, `CRM-CAP-048` |
| Tidak ada calon pasien, catatan interaksi, pengingat, persetujuan promosi, atau kampanye | `CRM-CAP-038` s.d. `040`, `043`, `044` |
| Belum ada gerbang WA/SMS otomatis. Email SMTP dan notifikasi staf HR sudah ada | `CRM-CAP-051`, `CRM-CAP-052` |
| Data yang dibutuhkan sudah ada di modul lain: identitas pasien, kunjungan, kepulangan rawat inap, departemen, kalender kerja | `CRM-CAP-045` s.d. `050`, `055`, `056` |
| Belum ada folder, prefix, dan registry modul CRM di Corporate | `CRM-CAP-060` (`CRM-OQ-016`) |

## R2.4 Visi Produk

1. Pasien selesai dilayani di rawat jalan, IGD, rawat inap, atau MCU.
2. CRM menerima tanda kedatangan selesai, lalu mengundang pasien mengisi survei lewat email atau
   tablet di unit.
3. Skor rendah dan kepulangan rawat inap menjadi pengingat bagi petugas CRM.
4. Keluhan pasien atau keluarga dicatat sebagai pengaduan, diteruskan ke departemen terkait, dijawab,
   lalu ditutup setelah hasilnya disampaikan. Keterlambatan dan dugaan IKP terlihat oleh atasan dan
   Tim Mutu.
5. Orang yang belum menjadi pasien dicatat sebagai calon pasien, dihubungi, lalu ditautkan ke No. RM
   setelah mendaftar.
6. Kampanye promosi hanya dikirim kepada orang yang setuju, setelah disetujui orang kedua.
7. Dashboard dan laporan merangkum semua itu tanpa nama pasien.

## R2.5 Batas MVP

**Titik mulai:**

1. `MVP-0` s.d. `MVP-4` tetap seperti roadmap revisi 1b. Revisi 2 tidak menunggu `MVP-4` selesai,
   karena tidak menyentuh aggregate membership (`CRM-DEC-055`).
2. Registry memuat baris modul CRM beserta prefix-nya (`CRM-OQ-016`).
3. Data izin rumah sakit dipasang lewat Role Access (`CRM-OQ-019`, `CRM-OQ-021`).

**Titik akhir:**

1. Pengguna berizin melihat grup CRM di Perusahaan dengan menu sesuai gelombang yang sudah dirilis.
2. Satu pengaduan berjalan dari dicatat, diteruskan, dijawab unit, hasil disampaikan, sampai Selesai.
   Pada jalan itu tanda Terlambat dan Diduga IKP memberi tahu penerima yang benar.
3. Satu kedatangan selesai menghasilkan satu undangan survei. Jawaban masuk ke nilai IKM dan NPS unit,
   dan skor rendah menjadi pengingat.
4. Pengingat otomatis dan manual dikerjakan dari antrean bersama sampai Selesai atau Dibatalkan.
5. Calon pasien dicatat, dihubungi, lalu ditautkan ke pasien. Profil pasien menampilkan riwayat
   hubungan tanpa isi klinis.
6. Kampanye disusun, disetujui orang lain, dikirim lewat email dan daftar kerja WA kepada penerima
   yang setuju, lalu pesertanya dicatat.
7. Dashboard dan delapan laporan menampilkan angka gabungan. Unduhan Excel tercatat di audit.

## R2.6 Pelaku Sasaran

| Pelaku | Tanggung jawab di MVP |
|---|---|
| Petugas CRM | Mencatat dan mengoordinasikan pengaduan, mengerjakan pengingat, mengelola calon pasien, profil, dan persetujuan promosi, menyusun kampanye |
| Kepala CRM | Mengawasi Terlambat, memindahkan pengingat, mengelola kuesioner dan pengaturan, memproses permintaan hapus |
| Kepala unit/departemen | Menjawab pengaduan yang diteruskan ke departemennya |
| Petugas unit (pendaftaran/perawat) | Membuka mode survei tablet untuk kedatangan hari ini |
| Pasien/keluarga | Mengisi survei lewat tautan email atau tablet, menyampaikan pengaduan |
| Penyetuju kampanye (`CRM-OQ-019`) | Menyetujui atau menolak kampanye orang lain |
| Tim Mutu/PMKP (`CRM-OQ-021`) | Menerima pemberitahuan Diduga IKP dan mencatat nomor laporan IKP |
| Manajemen | Menerima eskalasi Merah, membaca dashboard dan laporan |
| Sistem terjadwal | Membentuk undangan, pengingat, tanda Terlambat, dan pengiriman email |

## R2.7 Pemilihan Kemampuan MVP

| Kemampuan | ID kemampuan asal | Keputusan MVP |
|---|---|---|
| Pemindahan grup menu dan tautan lama tetap hidup | `CRM-CAP-035` s.d. `037` | Wajib; permintaan owner (`CRM-DEC-067`) |
| Pengaduan, tingkat, target, penerusan unit, penutupan | `CRM-CAP-041`, `055`, `056` | Wajib; kewajiban regulasi (`CRM-DEC-069` gelombang 1) |
| Diduga IKP dan pemberitahuan Tim Mutu | `CRM-CAP-054`, `051` | Wajib; invariant keselamatan `CRM-DEC-061`, `074` |
| Survei berversi, undangan per kedatangan, tablet, halaman publik, IKM/NPS | `CRM-CAP-042`, `048`, `053` | Wajib; kewajiban IKM (`CRM-DEC-062`, `071`, `076`) |
| Pengaman pasien meninggal dan Jangan dihubungi | `CRM-CAP-050` | Wajib sejak survei pertama dikirim (`CRM-DEC-072`) |
| Pengingat dan antrean bersama | `CRM-CAP-040`, `049` | Wajib; tindak lanjut skor rendah dan pasca pulang (`CRM-DEC-063`, `073`) |
| Calon pasien, interaksi, tautan pasien | `CRM-CAP-038`, `039`, `047` | Wajib di `MVP-6` (`CRM-DEC-058`) |
| Profil baca-saja, persetujuan promosi, Perlu Pembaruan | `CRM-CAP-044`, `045`, `046` | Wajib di `MVP-6` (`CRM-DEC-057`, `065`) |
| Permintaan hapus data | — (baru, `CRM-DEC-077`) | Wajib sebelum data kontak calon pasien dikumpulkan (UU 27/2022) |
| Kampanye empat mata dan pengiriman | `CRM-CAP-043`, `052` | Wajib di `MVP-7` (`CRM-DEC-064`, `070`) |
| Dashboard dan laporan beraudit | `CRM-CAP-059`, `061` | Wajib di `MVP-8` (`CRM-DEC-066`) |
| Izin per menu/aksi dan pekerjaan terjadwal | `CRM-CAP-057`, `058` | Fondasi; tanpa ini tidak satu menu pun berjalan aman |

## R2.8 Kemampuan yang Ditunda

| Kemampuan | ID kemampuan asal | Alasan bersebab | Pengganti selama MVP |
|---|---|---|---|
| Kirim WA/SMS otomatis | `CRM-CAP-052` | Gerbang WA/SMS belum ada di platform dan butuh kontrak penyedia (`CRM-DEC-070`, `J17`) | Email otomatis untuk survei dan kampanye. WA lewat daftar kerja `wa.me` yang dibuka petugas |
| QR survei tercetak di kuitansi dan lembar pulang | `CRM-CAP-053` | Dokumen cetak milik `billing-kasir` dan `rawat-inap` (`J17`) | Tablet di unit dan tautan email |
| Modul pelaporan IKP Mutu/PMKP | `CRM-CAP-054` | Modul Mutu belum ada | Notifikasi Diduga IKP dan nomor laporan IKP yang dicatat manual |
| Cara pulang "meninggal" dan `IsDeceased` otomatis | `CRM-CAP-049`, `050` | Milik `rawat-inap` dan `patient-management` (`J17`) | Tugas Periksa cara pulang untuk cara pulang `Unknown` dan Jangan dihubungi manual (`CRM-DEC-072`) |
| Pengingat kontrol ulang dan reservasi | — | Bukan milik CRM (`CRM-DEC-063`) | Tetap di modul pendaftaran dan reservasi |
| Ubah kontak pasien dari CRM | `CRM-CAP-045` | Data induk milik PatientManagement (`CRM-DEC-065`) | Tanda Perlu Pembaruan yang diteruskan ke petugas pendaftaran |

## R2.9 Alur Bisnis Target — `FLOW-CRM-MVP-003`

1. Kunjungan rawat jalan Poli Anak pasien samaran "An. Bima" selesai Senin 14 Des 10.40 WIB.
2. Pukul 11.40 scheduler membentuk undangan survei. Email terkirim, dan tautan berlaku 7 hari.
3. Ibu pasien mengisi survei dari ponsel. Nilai NPS 3, dan unsur waktu tunggu bernilai 1.
4. Sistem membuat pengingat "Skor survei rendah" di antrean CRM. Petugas CRM mengambilnya lalu
   menelepon.
5. Dalam telepon itu ibu pasien mengeluh menunggu dua jam. Petugas mencatat pengaduan Kuning, kategori
   Waktu tunggu, dan menyelesaikan pengingat dengan hasil "Dicatat sebagai pengaduan PGD-000014".
6. Petugas meneruskan pengaduan ke departemen Rawat Jalan. Kepala departemen menjawab penyebab,
   tindakan, dan penyelesaian.
7. Petugas menerima jawaban, menyampaikan hasilnya lewat telepon, lalu menutup pengaduan Kamis 17 Des,
   tepat waktu.
8. Dua minggu kemudian ibu pasien mendaftar sebagai calon peserta kampanye "Skrining tumbuh kembang".
   Ia setuju menerima promosi lewat WA, dan persetujuannya tercatat beserta buktinya.
9. Kampanye disetujui kepala CRM, dan petugas membuka daftar kerja WA untuk mengirim pesan.
10. Dashboard menampilkan satu pengaduan Kuning tepat waktu di Rawat Jalan, IKM unit, dan satu
    peserta kampanye, tanpa nama.

## R2.10 Epic dan Functional Requirement

### EPIC CRM-14 — Grup menu CRM di Perusahaan — `EXTEND`

Tujuan: menempatkan modul CRM di Perusahaan dengan 10 menu (`CRM-DEC-067`, `CRM-FE-007`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-140` | Grup CRM berada di bawah Perusahaan dengan urutan menu sesuai `CRM-DEC-067`. Tidak ada grup CRM di Pelayanan Kesehatan | `EXTEND` (`CRM-CAP-035`) |
| `FR-CRM-141` | Menu tampil per izin bacanya. Grup hilang bila pengguna tidak memegang satu pun izin. Contoh: pemegang `ReadFeeRecap` saja melihat satu menu | `EXTEND` |
| `FR-CRM-142` | Menu yang gelombangnya belum dirilis tidak tampil, dan tidak memakai halaman "Coming soon" | `EXTEND` |
| `FR-CRM-143` | Tautan lama Daftar Membership dan Rekap Iuran tetap membuka halaman yang sama | `EXISTING / REUSE` (`CRM-CAP-036`) |
| `FR-CRM-144` | `tests/unit/crm-membership-menu.test.mjs` mengunci letak dan urutan baru | `EXTEND` |

### EPIC CRM-23 — Fondasi modul CRM — `MISSING / NEW`

Tujuan: menyediakan kerangka yang dipakai semua menu baru. Dikirim bersama `EPIC CRM-15` di `MVP-5`.

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-240` | Modul `Areas/Corporate/CustomerRelationshipManagement` terdaftar lewat `AddCustomerRelationshipManagement` dengan prefix dari registry | `MISSING / NEW` (`CRM-CAP-060`) |
| `FR-CRM-241` | Master kategori, target tingkat, dan pengaturan terisi seeder hanya bila belum ada. Perubahan admin tidak tertimpa saat aplikasi dinyalakan ulang | `MISSING / NEW` |
| `FR-CRM-242` | Penghitung hari kerja memakai Senin–Jumat dikurangi libur kalender bawaan (`DSN-CRM-17`). Contoh: Kuning diterima Kamis sebelum Jumat libur melompati Jumat dan akhir pekan | `MISSING / NEW` (`CRM-CAP-055`) |
| `FR-CRM-243` | `CrmRecipientResolver` menemukan pemegang izin lewat penempatan utama **dan** sekunder yang aktif | `MISSING / NEW` (`CRM-CAP-051`) |
| `FR-CRM-244` | Pekerjaan terjadwal berjalan hanya pada `Runtime:Role` `All`/`Worker`, mencatat titik terakhir di `CrmJobCheckpoint`, dan aman dijalankan ulang | `MISSING / NEW` (`CRM-CAP-058`) |
| `FR-CRM-245` | Nomor dokumen terbit lewat `NumberSeriesAllocator` (`PGD-`, `CPS-`, `KMP-`, `PHD-`) | `EXISTING / REUSE` |
| `FR-CRM-246` | Tidak ada DTO respons atau unduhan CRM yang memuat isi klinis atau nilai tagihan pasien | `MISSING / NEW` (`CRM-DEC-056`) |

### EPIC CRM-15 — Pengaduan Pasien — `MISSING / NEW`

Tujuan: mencatat dan menuntaskan pengaduan tepat waktu (`CRM-DEC-059` s.d. `061`, `068`, `074`, `075`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-150` | Petugas mencatat pengaduan dari pasien (tertaut No. RM), keluarga/pengunjung (nama, hubungan, kontak), atau anonim (tanpa identitas). Nomor `PGD-` terbit | `MISSING / NEW` |
| `FR-CRM-151` | Tingkat Hijau/Kuning/Merah dengan target dari master. Contoh: Kuning diterima Senin 14 Des 10.00 jatuh tempo Kamis 17 Des 23.59 WIB | `MISSING / NEW` |
| `FR-CRM-152` | Menaikkan tingkat tidak mereset waktu mulai. Contoh: Kuning 14 Des dinaikkan Merah 15 Des jatuh tempo Rabu 23 Des 23.59 WIB | `MISSING / NEW` |
| `FR-CRM-153` | Petugas meneruskan ke satu departemen dan boleh mengalihkannya dengan alasan selama unit belum menjawab | `MISSING / NEW` (`G-04`) |
| `FR-CRM-154` | Akun unit hanya membaca dan menjawab pengaduan departemennya. Pengaduan departemen lain 404, dan menutup 403 | `MISSING / NEW` (`DSN-CRM-07`) |
| `FR-CRM-155` | Petugas menerima atau mengembalikan jawaban unit dengan alasan. Riwayat jawaban tersimpan | `MISSING / NEW` |
| `FR-CRM-156` | Pengaduan bernama Selesai hanya setelah penyampaian hasil tercatat. Pengaduan anonim wajib keterangan penutupan | `MISSING / NEW` |
| `FR-CRM-157` | Pengaduan ganda ditutup sebagai Duplikat dengan rujukan induk | `MISSING / NEW` (`G-04`) |
| `FR-CRM-158` | Status Selesai bersifat akhir. Keluhan lanjutan dicatat sebagai pengaduan baru bertaut induk, dan ketepatan waktu induk tidak berubah | `MISSING / NEW` (`CRM-DEC-075`) |
| `FR-CRM-159` | Tanda Terlambat (tanggapan awal dan selesai) dihitung backend. Pemegang `Supervise` menerima satu notifikasi per keterlambatan walau scheduler berjalan ulang | `MISSING / NEW` |
| `FR-CRM-160` | Merah memberi tahu pemegang `ReceiveEscalation` tanpa identitas pelapor | `MISSING / NEW` (`G-03`) |
| `FR-CRM-161` | Diduga IKP menaikkan tingkat ke Merah, menolak penurunan selama terpasang, dan memberi tahu setiap pemegang `ReceiveSuspectedIncident` satu kali. Isinya tanpa identitas pelapor dan tanpa penilaian klinis | `MISSING / NEW` |
| `FR-CRM-162` | Tanpa penerima IKP, pengaduan bertanda `IncidentRecipientMissing` dan pemegang `Supervise` menerima peringatan | `MISSING / NEW` (`CRM-DEC-074`) |
| `FR-CRM-163` | Nomor laporan IKP dari Tim Mutu dapat dicatat | `MISSING / NEW` |
| `FR-CRM-164` | Koreksi isi pengaduan menyimpan versi lama beserta alasan | `MISSING / NEW` (`G-04`) |
| `FR-CRM-165` | Kategori, target, dan warna tingkat dapat diubah pemegang `CrmMasterData : Update` | `MISSING / NEW` (`G-06`) |
| `FR-CRM-166` | Dua perubahan bersamaan atas pengaduan yang sama: satu berhasil, satu 409 | `MISSING / NEW` |

### EPIC CRM-16 — Survei Kepuasan Pasien — `MISSING / NEW`

Tujuan: mengukur kepuasan per kedatangan (`CRM-DEC-062`, `070`, `071`, `076`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-170` | Kedatangan RJ/IGD/rawat inap/MCU yang selesai menghasilkan tepat satu undangan. Telemedicine, batal, tidak hadir, dan IGD yang berlanjut rawat inap tidak diundang | `MISSING / NEW` (`CRM-CAP-048`) |
| `FR-CRM-171` | Pasien `IsDeceased`, bertanda Jangan dihubungi, atau rawat inap dengan cara pulang `Unknown` tidak diundang | `MISSING / NEW` (`CRM-DEC-072`) |
| `FR-CRM-172` | Email dikirim ≥ 60 menit setelah selesai dalam jendela 08.00–20.00 WIB, dan tautan berlaku 7 hari. Contoh: selesai 19.30 → kirim 08.00 esok | `MISSING / NEW` (`G-05`) |
| `FR-CRM-173` | Halaman publik bertoken tanpa login dan tanpa nama pasien. Token salah, kedaluwarsa, atau terpakai memberi pesan yang sama. Batas laju 10 per menit per IP | `MISSING / NEW` (`CRM-CAP-053`) |
| `FR-CRM-174` | Mode tablet menampilkan kedatangan hari ini di departemen petugas. Petugas membuka formulir, pasien mengisi, dan tablet kembali ke layar terima kasih | `MISSING / NEW` (`CRM-DEC-076`) |
| `FR-CRM-175` | Satu kedatangan satu jawaban, lewat email atau tablet | `MISSING / NEW` |
| `FR-CRM-176` | Kuesioner berversi per jenis kedatangan. Versi yang sudah dijawab tidak dapat diubah | `MISSING / NEW` |
| `FR-CRM-177` | IKM = rata-rata unsur × 25 dengan kategori A–D, beserta NPS per unit/periode/jenis. Contoh: rata-rata 3,25 → 81,25, kategori B | `MISSING / NEW` (`G-09`) |
| `FR-CRM-178` | Jawaban NPS ≤ 6 atau unsur ≤ 2 membuat satu pengingat skor rendah | `MISSING / NEW` (butuh `EPIC CRM-17`) |
| `FR-CRM-179` | Petugas dapat mengirim ulang email dengan token baru, dan tautan lama mati | `MISSING / NEW` (`DSN-CRM-19`) |

### EPIC CRM-17 — Pengingat (Follow Up) — `MISSING / NEW`

Tujuan: antrean tugas hubungi pasien (`CRM-DEC-063`, `073`). Dikirim di `MVP-5` (`CRM-DEC-078`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-180` | Pemicu otomatis: skor survei rendah, membership berakhir 30 hari lagi, pasca pulang rawat inap (`DoctorApproved`, `AgainstMedicalAdvice` bertanda APS) hari ke-3, calon pasien belum dihubungi 3 hari. Pemicu calon pasien aktif sejak `MVP-6` (`CRM-DEC-078`) | `MISSING / NEW` |
| `FR-CRM-181` | Satu kejadian paling banyak satu pengingat walau pemicunya berjalan ulang | `MISSING / NEW` |
| `FR-CRM-182` | Rawat inap dengan cara pulang `Unknown` membuat tugas "Periksa cara pulang", diselesaikan dengan "lanjutkan" atau "Jangan dihubungi" | `MISSING / NEW` (`CRM-DEC-072`) |
| `FR-CRM-183` | Petugas membuat pengingat manual, mengambil, menyelesaikan dengan hasil wajib, atau membatalkan dengan alasan | `MISSING / NEW` |
| `FR-CRM-184` | Kepala CRM memindahkan tugas ke petugas lain dengan alasan | `MISSING / NEW` (`G-07`) |
| `FR-CRM-185` | Pengingat otomatis dibatalkan sistem bila penyebabnya hilang, misalnya membership sudah diperpanjang atau subjek Jangan dihubungi | `MISSING / NEW` (`DSN-CRM-08`) |
| `FR-CRM-186` | Detail pengingat tidak memuat isi klinis | `MISSING / NEW` |

### EPIC CRM-18 — Calon Pasien & Interaksi — `MISSING / NEW`

Tujuan: mengelola orang yang belum punya No. RM (`CRM-DEC-058`, `CRM-ASM-006`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-190` | Calon pasien wajib nama, satu kontak, dan sumber. Kontak yang sama dengan calon pasien atau pasien lain hanya memberi peringatan | `MISSING / NEW` (`G-08`) |
| `FR-CRM-191` | Status Baru → Dihubungi → Tertarik → Menjadi Pasien, atau Tidak Berminat dengan alasan. Status akhir tidak dapat diubah | `MISSING / NEW` |
| `FR-CRM-192` | Saran pasien menampilkan semua pasien dengan NIK, telepon, atau nomor WA yang cocok, tanpa menautkan otomatis | `MISSING / NEW` (`CRM-CAP-047`) |
| `FR-CRM-193` | Tautan manual ke tepat satu pasien mengubah status menjadi Menjadi Pasien. Tautan kedua ditolak 409 | `MISSING / NEW` |
| `FR-CRM-194` | Interaksi (saluran, arah, ringkasan, hasil) dicatat untuk calon pasien dan pasien. Koreksi dicatat sebagai baris baru | `MISSING / NEW` (`CRM-CAP-039`) |
| `FR-CRM-195` | Persetujuan promosi per saluran dapat diberi atau dicabut dengan bukti. Riwayatnya tidak dapat diubah | `MISSING / NEW` (`CRM-DEC-057`) |

### EPIC CRM-19 — Profil, Persetujuan, dan Hapus Data — `MISSING / NEW`

Tujuan: satu tampilan hubungan pasien tanpa isi klinis (`CRM-DEC-056`, `057`, `065`, `072`, `077`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-200` | Profil menampilkan identitas dan kontak **baca-saja** dari master pasien, ringkasan membership, kunjungan administratif, interaksi, pengaduan, survei, dan pengingat | `MISSING / NEW` (`CRM-CAP-045`, `046`) |
| `FR-CRM-201` | Tidak ada rute CRM yang menulis `MstPatient` | `MISSING / NEW` |
| `FR-CRM-202` | Tanda Perlu Pembaruan dapat dipasang dan ditutup dengan alasan, dan hilang otomatis bila kontak di master pasien berubah | `MISSING / NEW` |
| `FR-CRM-203` | Jangan dihubungi menghentikan survei, pengingat, dan kampanye bagi pasien itu, dan membatalkan pengingat terbukanya. **Dikirim di `MVP-5` (`CRM-DEC-078`)** | `MISSING / NEW` |
| `FR-CRM-204` | Preferensi saluran dan jam, serta label non-klinis. Label yang memuat kata pada daftar larangan klinis ditolak | `MISSING / NEW` |
| `FR-CRM-205` | Permintaan hapus dicatat, lalu diproses sekali dengan mengetik nomornya, atau ditolak dengan alasan | `MISSING / NEW` (`CRM-DEC-077`, `DSN-CRM-12`) |
| `FR-CRM-206` | Pemrosesan menganonimkan data milik CRM, memasang Jangan dihubungi permanen, dan mempertahankan angka statistik. Pengaduan tetap utuh | `MISSING / NEW` (`DSN-CRM-11`) |
| `FR-CRM-207` | Di `MVP-5`, pemegang `CrmContactProfile : Update` memasang dan melepas Jangan dihubungi dari detail pengingat, rincian jawaban survei, dan detail pengaduan berpelapor pasien, dengan alasan wajib dan tanpa menu Profil. Profil kontak dibuat saat tanda pertama dipasang. Pengingat manual tidak dibatalkan sistem. Contoh: keluarga menelepon bahwa pasien sudah meninggal; petugas membuat pengingat manual, memasang tanda, lalu menyelesaikan pengingat itu. Pengingat skor rendah pasien tersebut Dibatalkan sistem pada putaran berikutnya | `MISSING / NEW` (`CRM-DEC-079`, `02-backend-architecture.md` 26.6) |

### EPIC CRM-20 — Program & Kampanye Kesehatan — `MISSING / NEW`

Tujuan: kampanye beraturan empat mata (`CRM-DEC-064`, `070`).

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-210` | Kampanye Draf memuat jenis kegiatan, tanggal, teks email/WA, dan kriteria segmen administratif. Kriteria klinis ditolak | `MISSING / NEW` |
| `FR-CRM-211` | Pratinjau menampilkan jumlah sasaran per saluran tanpa nama | `MISSING / NEW` |
| `FR-CRM-212` | Draf → Diajukan → Disetujui/Ditolak. Penyusun tidak dapat menyetujui kampanyenya sendiri. Penyetuju menerima notifikasi | `MISSING / NEW` |
| `FR-CRM-213` | Isi dan segmen terkunci setelah Disetujui | `MISSING / NEW` |
| `FR-CRM-214` | Mulai membentuk penerima. Hanya orang yang setuju pada saluran itu yang ikut, dan pasien meninggal atau Jangan dihubungi dikeluarkan | `MISSING / NEW` |
| `FR-CRM-215` | Email terkirim bertahap. Persetujuan dinilai ulang tepat sebelum setiap kirim | `MISSING / NEW` |
| `FR-CRM-216` | Daftar kerja WA: Buka WA menilai ulang persetujuan, mencatat terkirim manual, dan mengembalikan tautan `wa.me` berisi teks yang disetujui persis | `MISSING / NEW` |
| `FR-CRM-217` | Membatalkan kampanye Berjalan mengeluarkan penerima Menunggu | `MISSING / NEW` |
| `FR-CRM-218` | Peserta dicatat. Peserta tanpa No. RM menjadi calon pasien bersumber kampanye | `MISSING / NEW` |
| `FR-CRM-219` | Jenis kegiatan kampanye adalah master yang dapat diubah | `MISSING / NEW` (`DSN-CRM-15`) |

### EPIC CRM-21 — Dashboard CRM — `MISSING / NEW`

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-220` | Kartu angka pengaduan, survei, calon pasien, pengingat, kampanye, dan membership per periode ≤ 12 bulan, tanpa nama | `MISSING / NEW` (`CRM-CAP-061`) |
| `FR-CRM-221` | Setiap angka bertautan ke daftar di menu sumber dengan filter, dan menu sumber memeriksa izinnya sendiri | `MISSING / NEW` (`DSN-CRM-18`) |

### EPIC CRM-22 — Laporan & Analisis CRM — `MISSING / NEW`

| FR | Requirement yang dapat diuji | Disposisi |
|---|---|---|
| `FR-CRM-230` | Katalog delapan laporan sesuai `G-10`: pengaduan per tingkat/unit/kategori, ketepatan waktu, pengaduan berulang, IKM dan NPS per unit/periode, konversi calon pasien per sumber, hasil kampanye, pergerakan membership, dan penyelesaian pengingat | `MISSING / NEW` |
| `FR-CRM-231` | Laporan berisi angka gabungan tanpa nama | `MISSING / NEW` |
| `FR-CRM-232` | Unduhan Excel membawa baris keterangan filter dan tercatat di audit. Tanpa `CrmReport : Export` ditolak 403 | `MISSING / NEW` (`CRM-CAP-059`) |

## R2.11 Model Status yang Diusulkan

Rincian dan transisi terlarang ada di `contracts/state-transition-matrix.md` `v3`.

| Objek | Status | Invariant utama |
|---|---|---|
| Pengaduan | Diterima → Diteruskan → Dijawab → Selesai (`Resolved` / `Duplicate`) | Selesai bersifat akhir (`INV-CRM-11`). Diduga IKP mengunci Merah (`INV-CRM-08`) |
| Undangan survei | Menunggu → Terkirim → Diisi; Kedaluwarsa; Dibatalkan | Satu kedatangan satu jawaban (`INV-CRM-14`) |
| Kuesioner | Draf → Aktif → Digantikan | Versi yang dijawab tidak berubah (`INV-CRM-26`, `27`) |
| Pengingat | Terbuka → Diambil → Selesai; Dibatalkan | Satu kejadian satu pengingat (`INV-CRM-16`) |
| Calon pasien | Baru → Dihubungi → Tertarik → Menjadi Pasien; Tidak Berminat | Tautan ke tepat satu pasien (`INV-CRM-01`) |
| Kampanye | Draf → Diajukan → Disetujui/Ditolak → Berjalan → Selesai; Dibatalkan | Empat mata (`INV-CRM-19`). Isi terkunci (`INV-CRM-20`) |
| Permintaan hapus | Dicatat → Diproses / Ditolak | Sekali dan tidak dapat dibatalkan (`INV-CRM-24`) |

## R2.12 Sasaran Arsitektur

| Jenis | Isi |
|---|---|
| Dipakai ulang | `MstPatient`, `RegPatientEncounter`, `InpEpisode`, `MstPatientMembership`, departemen/unit/penempatan HR, kalender kerja dan libur, `HrdNotificationService`, `SmtpEmailSender`, `NumberSeriesAllocator`, `SysAccessPolicies`, `[AccessPermission]`, `LoggerService` |
| Diperluas | Menu sidebar FE (`EPIC CRM-14`). Tidak ada tabel milik modul lain yang diubah (`02-backend-architecture.md` 28.1) |
| Baru | 26 tabel CRM di `Areas/Corporate/CustomerRelationshipManagement` dalam tiga migration (`AddCrmFoundationComplaintSurvey`, `AddCrmLeadAndProfile`, `AddCrmCampaign`), 14 controller, `CrmRecipientResolver`, `CrmWorkingDayCalculator`, scheduler CRM, rate limiter `CrmSurveyPublic` |

## R2.13 Sasaran Kemampuan API

Base URL: `api/v1/corporate/customer-relationship-management`. Seluruh endpoint di bawah **Rencana
(belum tersedia)**. Daftar lengkap ada di `contracts/api-contract.md` `v4`. Tabel ini berisi endpoint
yang membuktikan FR utama.

### Corporate / Customer Relationship Management / Service Complaint

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/service-complaints` | Catat pengaduan | `CrmServiceComplaint : Create` | `CreateCrmComplaintRequest` | `ApiResponse<CrmComplaintDetailResponse>` | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `GET` | `/service-complaints` | Daftar | `CrmServiceComplaint : Read` | `CrmComplaintListQuery` | `ApiResponse<PagedResult<CrmComplaintListItemResponse>>` | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/service-complaints/{id}/level` | Ubah tingkat | `CrmServiceComplaint : Update` | `ChangeCrmComplaintLevelRequest` | detail | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/service-complaints/{id}/forward` | Teruskan | `CrmServiceComplaint : Update` | `ForwardCrmComplaintRequest` | detail | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/service-complaints/{id}/suspected-incident` | Diduga IKP | `CrmServiceComplaint : FlagSuspectedIncident` | `SetCrmSuspectedIncidentRequest` | detail | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/service-complaints/{id}/close` | Tutup | `CrmServiceComplaint : Close` | `CloseCrmComplaintRequest` | detail | `EPIC CRM-15` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Service Complaint Unit Inbox

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/service-complaint-inbox` | Pengaduan departemen sendiri | `CrmServiceComplaintUnit : Read` | `status[]`, `level[]`, paging | `ApiResponse<PagedResult<CrmUnitComplaintListItemResponse>>` | `EPIC CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/service-complaint-inbox/{id}/responses` | Jawaban unit | `CrmServiceComplaintUnit : Respond` | `SubmitCrmUnitResponseRequest` | `ApiResponse<CrmUnitComplaintDetailResponse>` | `EPIC CRM-15` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Survey Tablet

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/survey-tablet/arrivals` | Kedatangan hari ini | `CrmSurvey : OpenOnTablet` | `keyword?` | `ApiResponse<List<CrmTabletArrivalResponse>>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |
| `POST` | `/survey-tablet/arrivals/{invitationId}/open` | Buka formulir | `CrmSurvey : OpenOnTablet` | - | `ApiResponse<CrmSurveyFormResponse>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |
| `POST` | `/survey-tablet/sessions/{formSessionId}/responses` | Kirim jawaban | `CrmSurvey : OpenOnTablet` | `SubmitCrmSurveyRequest` | `ApiResponse<CrmSurveySubmittedResponse>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Survey Public

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/public/surveys/{token}` | Formulir | Token | - | `ApiResponse<CrmSurveyFormResponse>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |
| `POST` | `/public/surveys/{token}/responses` | Kirim jawaban | Token | `SubmitCrmSurveyRequest` | `ApiResponse<CrmSurveySubmittedResponse>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Survey Result

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/survey-results/summary` | IKM, NPS | `CrmSurvey : Read` | `CrmSurveyResultQuery` | `ApiResponse<CrmSurveySummaryResponse>` | `EPIC CRM-16` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Follow Up Task

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/follow-up-tasks` | Antrean | `CrmFollowUpTask : Read` | filter, paging | `ApiResponse<PagedResult<…>>` | `EPIC CRM-17` | **Rencana (belum tersedia)** |
| `POST` | `/follow-up-tasks/{id}/complete` | Selesaikan | `CrmFollowUpTask : Update` | `CompleteCrmFollowUpTaskRequest` | detail | `EPIC CRM-17` | **Rencana (belum tersedia)** |
| `POST` | `/follow-up-tasks/{id}/resolve-discharge-check` | Periksa cara pulang | `CrmFollowUpTask : Update` | `ResolveCrmDischargeCheckRequest` | detail | `EPIC CRM-17` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Lead

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/leads` | Catat calon pasien | `CrmLead : Create` | `CreateCrmLeadRequest` | `ApiResponse<CrmLeadDetailResponse>` + `warnings[]` | `EPIC CRM-18` | **Rencana (belum tersedia)** |
| `GET` | `/leads/{id}/patient-suggestions` | Saran pasien | `CrmLead : Update` | - | `ApiResponse<List<CrmPatientSummaryResponse>>` | `EPIC CRM-18` | **Rencana (belum tersedia)** |
| `POST` | `/leads/{id}/link-patient` | Tautkan | `CrmLead : Update` | `LinkCrmLeadPatientRequest` | detail | `EPIC CRM-18` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Contact Profile

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/contact-profiles/patients/{patientId}` | Profil | `CrmContactProfile : Read` | - | `ApiResponse<CrmPatientProfileResponse>` | `EPIC CRM-19` | **Rencana (belum tersedia)** |
| `POST` | `/contact-profiles/patients/{patientId}/consents` | Persetujuan | `CrmContactProfile : Update` | `RecordCrmConsentRequest` | `ApiResponse<CrmConsentStateResponse>` | `EPIC CRM-19` | **Rencana (belum tersedia)** |
| `POST` | `/contact-profiles/patients/{patientId}/do-not-contact` | Jangan dihubungi | `CrmContactProfile : Update` | `SetCrmDoNotContactRequest` | `ApiResponse<CrmContactFlagsResponse>` | `EPIC CRM-19` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Data Erasure Request

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/data-erasure-requests/{id}/process` | Proses anonimisasi | `CrmDataErasure : Process` | `ProcessCrmErasureRequest` | detail | `EPIC CRM-19` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Campaign

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/campaigns/{id}/approve` | Setujui | `CrmCampaign : Approve` | `RowVersionRequest` | detail | `EPIC CRM-20` | **Rencana (belum tersedia)** |
| `POST` | `/campaigns/{id}/start` | Mulai | `CrmCampaign : Update` | `RowVersionRequest` | detail | `EPIC CRM-20` | **Rencana (belum tersedia)** |
| `POST` | `/campaigns/{id}/recipients/{recipientId}/whatsapp-opened` | Buka WA | `CrmCampaign : Update` | - | `ApiResponse<CrmWhatsAppLinkResponse>` | `EPIC CRM-20` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Dashboard

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/dashboard/summary` | Kartu angka | `CrmDashboard : Read` | `periodFrom`, `periodTo` | `ApiResponse<CrmDashboardSummaryResponse>` | `EPIC CRM-21` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Report

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/reports/{reportCode}` | Data laporan | `CrmReport : Read` | `CrmReportQuery` | `ApiResponse<CrmReportResultResponse>` | `EPIC CRM-22` | **Rencana (belum tersedia)** |
| `GET` | `/reports/{reportCode}/export` | Unduh Excel | `CrmReport : Export` | `CrmReportQuery` | Berkas `.xlsx` | `EPIC CRM-22` | **Rencana (belum tersedia)** |

## R2.14 Matriks Kewenangan

Daftar lengkap ada di `contracts/permission-audit-matrix.md` `v3`. Pemasangan izin ke jabatan adalah
data rumah sakit lewat Role Access.

| Peran (usulan) | String izin |
|---|---|
| Petugas CRM | `[AccessPermission("CrmServiceComplaint", "Read" / "Create" / "Update" / "Close" / "FlagSuspectedIncident")]`, `[AccessPermission("CrmSurvey", "Read")]`, `[AccessPermission("CrmFollowUpTask", "Read" / "Create" / "Update")]`, `[AccessPermission("CrmLead", …)]`, `[AccessPermission("CrmContactProfile", …)]`, `[AccessPermission("CrmCampaign", "Read" / "Create" / "Update")]`, `[AccessPermission("CrmDataErasure", "Read" / "Create")]` |
| Kepala CRM | Seperti petugas, ditambah `("CrmServiceComplaint", "Supervise")`, `("CrmFollowUpTask", "Reassign")`, `("CrmSurvey", "ManageQuestionnaire")`, `("CrmMasterData", "Read" / "Update")`, `("CrmDashboard", "Read")`, `("CrmReport", "Read" / "Export")`, `("CrmDataErasure", "Process")` |
| Kepala unit | `("CrmServiceComplaintUnit", "Read" / "Respond")` |
| Petugas unit untuk tablet | `("CrmSurvey", "OpenOnTablet")` |
| Penyetuju kampanye | `("CrmCampaign", "Read" / "Approve")` |
| Tim Mutu/PMKP | `("CrmServiceComplaint", "ReceiveSuspectedIncident")` |
| Manajemen | `("CrmServiceComplaint", "ReceiveEscalation")`, `("CrmDashboard", "Read")`, `("CrmReport", "Read")` |

## R2.15 Batas Integrasi dan Billing

Modul CRM **MUST NOT**:

- menulis ke `MstPatient`, `RegPatientEncounter`, `InpEpisode`, `MstPatientMembership`, atau tabel HR;
- membaca atau menampilkan isi klinis maupun nilai tagihan;
- membuat tagihan atau tarif. Kampanye tidak menjual layanan;
- mengirim WA/SMS lewat penyedia sendiri;
- menyusun tautan `wa.me` di frontend;
- menjadi sistem pelaporan IKP.

Integrasi masuk dan keluar tercantum di `contracts/integration-contract.md` `v3` (`INT-12` s.d. `INT-20`).
Amendment `J17` kepada modul lain tidak memblokir MVP ini.

## R2.16 Guardrail Regulasi

| Kewajiban | Penerapan |
|---|---|
| UU 27/2022 Pelindungan Data Pribadi | Persetujuan promosi per saluran beserta bukti (`CRM-DEC-057`). Permintaan hapus (`CRM-DEC-077`). Data sensitif tidak masuk logger |
| Rahasia rekam medis (UU 17/2023, Permenkes 24/2022) | CRM tanpa isi klinis (`CRM-DEC-056`). Riwayat kunjungan hanya data administratif |
| Survei kepuasan masyarakat (Permenpan RB 14/2017) | 9 unsur IKM dan kategori A–D (`G-09`) |
| Keselamatan pasien (Permenkes 11/2017) | Diduga IKP dilaporkan ke Tim Mutu tanpa penilaian klinis dari CRM (`CRM-DEC-061`) |
| Pengelolaan pengaduan pelayanan publik | Target waktu per tingkat, penyampaian hasil ke pelapor, dan laporan ketepatan waktu |

## R2.17 Kebutuhan Non-Fungsional

| ID | Kebutuhan |
|---|---|
| `NFR-013` | Perintah yang mengubah aggregate memakai `expectedRowVersion` (`Guid`). Perubahan bersamaan menghasilkan 409, tanpa data campur (`VAL-17`) |
| `NFR-014` | Pekerjaan terjadwal idempoten: dijalankan dua kali tidak menghasilkan undangan, pengingat, notifikasi, atau email ganda |
| `NFR-015` | Seluruh waktu disimpan UTC dan dihitung dalam WIB untuk batas hari, jendela kirim, dan target |
| `NFR-016` | Dashboard periode satu bulan tampil ≤ 3 detik, dan laporan 12 bulan ≤ 10 detik pada data dev. Bila terlampaui, tabel ringkasan ditimbang ulang (`02-backend-architecture.md` 30.1) |
| `NFR-017` | Audit memakai `LoggerService` dengan isi di teks pesan. Uraian pengaduan, komentar survei, catatan interaksi, token, dan kontak tidak dicatat |
| `NFR-018` | Halaman survei publik dibatasi 10 permintaan per menit per IP, dan path bertoken disamarkan di log |
| `NFR-019` | Unit tanpa pemetaan departemen dan penerima izin kosong ditangani aman-tertutup, lalu ditampilkan sebagai peringatan |

## R2.18 Skenario UAT

| ID | Epic | Jalur | Kondisi awal | Langkah | Hasil yang diharapkan |
|---|---|---|---|---|---|
| `UAT-28` | CRM-14 | Berhasil | Akun dengan seluruh izin CRM | Buka aplikasi | Grup CRM di Perusahaan. Menu tampil sesuai gelombang yang dirilis, berurutan |
| `UAT-29` | CRM-14 | Gagal | Akun tanpa izin CRM | Buka aplikasi | Grup CRM tidak ada |
| `UAT-30` | CRM-15 | Berhasil | Akun petugas CRM dan kepala unit Rawat Jalan | Catat Kuning, teruskan, unit menjawab, petugas menerima, sampaikan hasil, tutup | Selesai tepat waktu, dan riwayat lengkap |
| `UAT-31` | CRM-15 | Gagal | Pengaduan bernama Dijawab | Tutup tanpa penyampaian hasil | Ditolak dengan pesan |
| `UAT-32` | CRM-15 | Gagal | Akun kepala unit Rawat Jalan | Buka pengaduan departemen Kebersihan lewat alamat langsung | "Pengaduan tidak ditemukan" |
| `UAT-33` | CRM-15 | Berhasil | Satu akun Tim Mutu berizin IKP | Pasang Diduga IKP pada pengaduan Hijau | Tingkat Merah. Tim Mutu menerima satu notifikasi tanpa nama pelapor |
| `UAT-34` | CRM-15 | Gagal | Pengaduan bertanda Diduga IKP | Turunkan ke Kuning | Ditolak |
| `UAT-35` | CRM-15 | Gagal | Pengaduan Selesai | Ubah tingkat | Ditolak. Pengaduan lanjutan dapat dibuat dengan induk itu |
| `UAT-36` | CRM-16 | Berhasil | Kunjungan RJ selesai hari ini di Poli Anak | Petugas Poli Anak membuka tablet, pasien mengisi | Layar terima kasih tanpa menu. Jawaban masuk ke IKM Poli Anak |
| `UAT-37` | CRM-16 | Gagal | Jawaban yang sama sudah masuk lewat email | Buka kedatangan itu di tablet | Kedatangan tidak muncul |
| `UAT-38` | CRM-16 | Gagal | Tautan email kedaluwarsa | Buka tautan | Pesan netral "survei tidak berlaku" |
| `UAT-39` | CRM-16 | Gagal | Pasien bertanda meninggal dengan kunjungan selesai | Tunggu scheduler | Tidak ada undangan |
| `UAT-40` | CRM-17 | Berhasil | Jawaban NPS 3 | Tunggu scheduler, ambil, selesaikan dengan hasil | Satu pengingat, dan Selesai beserta hasilnya |
| `UAT-41` | CRM-17 | Gagal | Pengingat Diambil | Selesaikan tanpa hasil | Ditolak |
| `UAT-42` | CRM-17 | Berhasil | Rawat inap pulang dengan cara pulang `Unknown` | Selesaikan tugas Periksa cara pulang dengan "Jangan dihubungi" | Profil bertanda, dan pengingat terbuka pasien itu Dibatalkan |
| `UAT-43` | CRM-18 | Berhasil | Calon pasien dengan nomor yang sama dengan dua pasien | Buka saran, tautkan ke satu | Status Menjadi Pasien |
| `UAT-44` | CRM-18 | Gagal | Calon pasien sudah tertaut | Tautkan ke pasien lain | Ditolak |
| `UAT-45` | CRM-19 | Berhasil | Profil pasien | Pasang Perlu Pembaruan, lalu petugas pendaftaran mengubah nomor WA | Tanda hilang otomatis |
| `UAT-46` | CRM-19 | Gagal | Profil pasien | Cari tombol ubah kontak | Tidak ada. Kontak baca-saja |
| `UAT-47` | CRM-19 | Berhasil | Permintaan hapus calon pasien | Proses dengan mengetik nomornya | Nama terganti "Data dihapus atas permintaan", dan angka laporan tidak berubah |
| `UAT-48` | CRM-19 | Gagal | Permintaan sudah diproses | Proses ulang | Ditolak |
| `UAT-49` | CRM-20 | Berhasil | Kampanye 3 email dan 2 WA disetujui orang lain | Mulai, buka daftar kerja WA, tekan Buka WA | 3 email terkirim. WA terbuka dengan teks yang disetujui |
| `UAT-50` | CRM-20 | Gagal | Kampanye susunan sendiri | Setujui | Ditolak |
| `UAT-51` | CRM-20 | Gagal | Penerima WA mencabut persetujuan setelah daftar kerja terbentuk | Tekan Buka WA | Ditolak. Penerima dikeluarkan |
| `UAT-52` | CRM-21 | Berhasil | Akun manajemen | Buka dashboard bulan ini | Kartu angka tanpa nama |
| `UAT-53` | CRM-21 | Gagal | Akun dashboard saja | Klik angka pengaduan | Daftar ditolak dengan pesan izin |
| `UAT-54` | CRM-22 | Berhasil | Akun kepala CRM | Unduh laporan ketepatan waktu | Berkas berisi baris filter. Audit tercatat |
| `UAT-55` | CRM-22 | Gagal | Akun `CrmReport : Read` tanpa `Export` | Unduh | Ditolak |
| `UAT-56` | CRM-19 | Berhasil | Rilis `MVP-5`. Keluarga pasien menelepon bahwa pasien sudah meninggal. Pasien punya pengingat skor rendah terbuka | Petugas membuat pengingat manual untuk pasien itu, memasang Jangan dihubungi dengan alasan, lalu menyelesaikan pengingat manual | Pengingat manual Selesai. Setelah putaran scheduler, pengingat skor rendah Dibatalkan sistem. Kunjungan berikutnya tidak menghasilkan undangan survei |
| `UAT-57` | CRM-19 | Gagal | Akun petugas dengan `CrmSurvey : Read` tanpa `CrmContactProfile : Update` | Buka rincian jawaban survei bernama | Tombol Jangan dihubungi tidak tampil. Panggilan langsung ke endpoint ditolak (403) |
| `UAT-58` | CRM-17 | Berhasil | Rilis `MVP-5` dengan akun petugas CRM | Buka grup CRM | Menu Pengingat tampil. Menu Calon Pasien & Interaksi serta Profil & Hubungan Pasien belum tampil |

## R2.19 Definition of Done

| Butir | Bukti |
|---|---|
| Grup CRM di Perusahaan, tampil per izin, dan tautan lama hidup | `AT-71` s.d. `74`, `UAT-28`, `UAT-29` |
| Tidak ada isi klinis di respons maupun unduhan CRM | `AT-75` s.d. `77`, `AT-104` |
| Pengaduan berjalan dari dicatat sampai Selesai dengan target hari kerja benar | `AT-83` s.d. `87`, `AT-90`, `UAT-30`, `UAT-31` |
| Unit hanya melihat departemennya dan tidak dapat menutup | `AT-88`, `AT-89`, `UAT-32` |
| Diduga IKP dan eskalasi sampai ke penerima yang benar satu kali, termasuk lewat penempatan sekunder | `AT-91` s.d. `94`, `UAT-33`, `UAT-34` |
| Selesai bersifat akhir dan lanjutan bertaut | `AT-119` s.d. `121`, `UAT-35` |
| Satu kedatangan satu undangan dan satu jawaban, dengan pengecualian yang benar | `AT-95`, `AT-112` s.d. `116`, `UAT-36` s.d. `39` |
| Tablet terbatas departemen dan halaman publik aman | `AT-122`, `AT-123`, `AT-127`, `AT-128` |
| IKM dan jadwal kirim benar | `AT-129`, `AT-130` |
| Pengingat idempoten dan tertutup dengan hasil atau alasan | `AT-96`, `AT-98` s.d. `100`, `AT-118`, `UAT-40` s.d. `42` |
| Calon pasien tertaut manual ke satu pasien | `AT-80` s.d. `82`, `AT-132`, `UAT-43`, `UAT-44` |
| Persetujuan promosi berlaku saat kirim dan riwayatnya tidak dapat diubah | `AT-78`, `AT-79`, `AT-110` |
| Kontak baca-saja dan Perlu Pembaruan hilang otomatis | `AT-104`, `AT-105`, `UAT-45`, `UAT-46` |
| Rilis `MVP-5` memuat menu Pengingat beserta pemicunya | `AT-133`, `UAT-58` |
| Jangan dihubungi dapat dipasang dan dilepas di `MVP-5` tanpa menu Profil, dan hanya oleh pemegang izinnya | `AT-134` s.d. `AT-136`, `UAT-56`, `UAT-57` |
| Permintaan hapus sekali, terarah, dan statistik tetap | `AT-124` s.d. `126`, `UAT-47`, `UAT-48` |
| Kampanye empat mata, isi terkunci, dan pembatalan menghentikan kirim | `AT-101` s.d. `103`, `AT-109` s.d. `111`, `UAT-49` s.d. `51` |
| Dashboard dan laporan tanpa nama, rincian lewat izin sumber, unduhan teraudit | `AT-106` s.d. `108`, `UAT-52` s.d. `55` |
| Concurrency 409 | `AT-131` |
| Master awal terisi tanpa menimpa perubahan admin | Rencana data master awal di `02-backend-architecture.md` 28.3 + uji seeder |
| Izin terpasang di Role Access jabatan uji, termasuk penerima IKP | Tangkapan Role Access (`CRM-OQ-021`) |
| Registry memuat modul CRM | Baris registry (`CRM-OQ-016`). **Belum** dapat dijawab sampai Muhammad Hamzah menambahkannya |

## R2.20 Urutan Pengiriman dan Pertanyaan Terbuka

| Gelombang | Isi | Syarat mulai |
|---|---|---|
| `MVP-5` | `EPIC CRM-14`, `EPIC CRM-23`, `EPIC CRM-15`, `EPIC CRM-16`, `EPIC CRM-17` (tanpa pemicu calon pasien), serta `FR-CRM-203` dan `FR-CRM-207` dari `EPIC CRM-19` (`CRM-DEC-078`, `079`) | Revisi 2 disetujui owner dan `CRM-OQ-016` terjawab |
| `MVP-6` | `EPIC CRM-18` beserta pemicu calon pasien belum dihubungi (`FR-CRM-180`), dan sisa `EPIC CRM-19` termasuk menu Profil & Hubungan Pasien | `MVP-5` selesai |
| `MVP-7` | `EPIC CRM-20` | `MVP-6` selesai (persetujuan promosi dan calon pasien wajib ada). `CRM-OQ-019` terjawab sebelum dipakai |
| `MVP-8` | `EPIC CRM-21`, `EPIC CRM-22` | `MVP-7` selesai |
| `POST-MVP` | Seluruh R2.8: WA/SMS otomatis, QR cetak, modul IKP Mutu, cara pulang meninggal dan `IsDeceased` otomatis | Pemilik modul masing-masing (`J17`) |

Tidak ada epic revisi 2 berstatus `OPEN DECISION`. `EPIC CRM-13` (revisi 1b) tetap di luar gelombang.

`DSN-CRM-16` disetujui sebagai `CRM-DEC-078` (2026-12-15). Di `MVP-5`, Jangan dihubungi dipasang dari
detail pengingat, rincian jawaban survei, dan detail pengaduan berpelapor pasien (`CRM-DEC-079`).
Menu Profil & Hubungan Pasien baru tampil di `MVP-6`.

| Pertanyaan | Siapa yang menjawab | Dampak bila belum dijawab | Memblokir |
|---|---|---|:---:|
| ~~`DSN-CRM-16`: Pengingat dan Jangan dihubungi ikut gelombang 1~~ | Yoga Aji Pratama | **Ditutup** oleh `CRM-DEC-078` dan `079` (2026-12-15) | — |
| `CRM-OQ-016`: baris registry dan prefix `Crm` | Muhammad Hamzah | Model pertama tidak dapat dibuat | **Ya**, untuk implementasi `MVP-5` (tidak memblokir perencanaan) |
| `CRM-OQ-021`: jabatan penerima Diduga IKP | Yoga Aji Pratama | Pengaman `CRM-DEC-074` aktif, dan kepala CRM menerima peringatan | Tidak untuk pengiriman. Ya untuk pemakaian produksi `MVP-5` |
| `CRM-OQ-019`: jabatan penyetuju kampanye | Yoga Aji Pratama | Kampanye tidak dapat disetujui | Tidak untuk `MVP-5`/`6`. Ya untuk pemakaian `MVP-7` |
| `G-03` s.d. `G-10` (`PROPOSED`) | Yoga Aji Pratama | Nilai bawaan usulan dipakai | Tidak. Semuanya dapat diubah lewat master/pengaturan atau usulan standar |
| `DSN-CRM-06` s.d. `15`, `17` s.d. `20` (`PROPOSED`) | Yoga Aji Pratama | Desain memakai usulan | Tidak. Penolakan mengubah aturan kecil (`02-backend-architecture.md` 30.2) |
| Pemetaan unit layanan → departemen | Admin master | Unit tanpa pemetaan tidak muncul di tablet | Tidak (aman-tertutup) |

**Development lock:** terbuka untuk perencanaan `MVP-5` s.d. `MVP-8`. Revisi 2 disetujui Yoga Aji Pratama
2026-12-15 (`CRM-DEC-080`), dan `DSN-CRM-16` sudah diputuskan (`CRM-DEC-078`). Implementasi `MVP-5` tetap
menunggu `CRM-OQ-016` (registry).
