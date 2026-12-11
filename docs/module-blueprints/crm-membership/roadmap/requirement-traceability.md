# Traceability Requirement — CRM Membership

| Field | Nilai |
|---|---|
| Revision | `1`, status `approved` (Yoga Aji Pratama, 2026-10-13) |
| Roadmap | `CRM-RM-BE-001` r1, `CRM-RM-FE-001` r1. Revisi 1b `approved` (Yoga Aji Pratama, 2026-12-03) di bagian akhir |
| Blueprint | `crm-membership` r1 `approved` |
| SHA | BE `1aecf642`, FE `f1e5e273a` |
| Kontrak | API `v2`, state/validasi/integrasi/izin `v1` |
| Input hash | Lihat `blueprint-manifest.md` (`artifact_hashes`, `input_hashes`) |

## Requirement → Task → Bukti

| Requirement | Keputusan | Desain | Kontrak | Task BE | Task FE | Bukti | Status |
|---|---|---|---|---|---|---|---|
| `FR-CRM-001` | `CRM-DEC-017` | BE §7 langkah 0 | — | `BE-CRM-000` ✅, `BE-CRM-001` ✅ | — | Baris registry (2026-10-13); QBE checker PASS atas model di folder baru | Selesai |
| `FR-CRM-002` | `CRM-DEC-004`, `012`, `023`, `024` | BE §6 | Kamus data r1 | `BE-CRM-001` ✅ | `FE-CRM-006` ✅ | Skrip SQL offline sesuai DDL ([laporan](../task/report/backend/BE-CRM-001.md)); isian Nominal Iuran di form tingkat, uji unit dan E2E lulus ([laporan](../task/report/frontend/FE-CRM-006.md)) | Selesai, diterapkan ke devYoga; isian FE selesai |
| `FR-CRM-003` | `CRM-DEC-021` | BE §7 langkah 2 | State `v1` | `BE-CRM-002` ✅ | `FE-CRM-004` ✅ | `AT-27`, `UAT-01` lewat uji kering bersemai ([laporan](../task/report/backend/BE-CRM-002.md) §8); filter Perlu Verifikasi lulus E2E dengan API tiruan ([laporan](../task/report/frontend/FE-CRM-004.md)) dan terhadap backend lokal 2026-10-14 atas data lama yang disemai ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-004` | `INV-01` s.d. `03` | ERD | State `v1` | `BE-CRM-002` ✅, `BE-CRM-011` ✅ | — | `UAT-02` di devYoga (23505). `AT-12` jalur service lulus 2026-11-11 di PostgreSQL 15 sekali pakai: dua daftar bersamaan → satu 200, satu 409, tepat satu Menunggu ([laporan](../task/report/backend/BE-CRM-011.md) §8) | Index aktif; kunci per pasien terbukti |
| `FR-CRM-010` | `CRM-DEC-004`, `023` | BE §4.5 | API `v2` | `BE-CRM-011` ✅ | `FE-CRM-003` ✅ | `AT-02` lulus; `UAT-03` lulus lewat UI terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-011` | `CRM-DEC-003`, `006`, `012` | — | Validasi `VAL-01` s.d. `05` | `BE-CRM-011` ✅, `BE-CRM-003` ✅ | `FE-CRM-003` ✅ | `AT-01`, `AT-11`, `AT-20` lulus; `UAT-04` lulus lewat UI terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-012` | `CRM-DEC-024` | — | `VAL-07`, `VAL-08` | `BE-CRM-012` ✅ | `FE-CRM-005` ✅ | `AT-30`, `AT-29` lulus; `UAT-05` lulus E2E dengan API tiruan dan terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-013` | `CRM-DEC-012`, `029` | — | `VAL-09` | `BE-CRM-012` ✅ | `FE-CRM-005` ✅ | `AT-14` lulus; pilihan upgrade hanya tingkat lebih tinggi lulus uji unit dan E2E ([laporan](../task/report/frontend/FE-CRM-005.md)) | Backend selesai; layar detail selesai |
| `FR-CRM-014` | `CRM-DEC-010` | — | `VAL-22` | `BE-CRM-014` ✅ | `FE-CRM-003` ✅ | `AT-18` lulus ([laporan](../task/report/backend/BE-CRM-014.md)); cari pasien lewat No. RM dipakai sungguhan pada `UAT-03`/`UAT-04` terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-020` | `CRM-DEC-005` | BE §4.7 | `INT-08` | `BE-CRM-020` ✅ | — | `AT-08` lulus; `UAT-06` menunggu FE | Backend selesai |
| `FR-CRM-021` | `CRM-DEC-024` | BE §4.7 | `INT-08` | `BE-CRM-020` ✅ | — | Uji data Terjadwal buatan lulus | Backend selesai (Terjadwal lahir dari pelunasan, lihat `GAP-03`) |
| `FR-CRM-022` | `CRM-DEC-014` | BE §4.7 | `INT-08` | `BE-CRM-020` ✅ | — | `AT-06` lulus | Backend selesai |
| `FR-CRM-023` | — | BE §4.7 | `INT-08` | `BE-CRM-020` ✅ | — | Uji idempotensi + kejar ketertinggalan lulus | Backend selesai |
| `FR-CRM-030` | `CRM-DEC-013` | — | `VAL-10`, `VAL-11` | `BE-CRM-013` ✅ | `FE-CRM-005` ✅ | `AT-15`, `AT-16` lulus; `UAT-09` lulus E2E dengan API tiruan dan terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-031` | `CRM-DEC-025` | — | State `v1` | `BE-CRM-013` ✅ | `FE-CRM-005` ✅ | Uji Terjadwal ikut batal lulus; dialog batal menjelaskan akibatnya per status ([laporan](../task/report/frontend/FE-CRM-005.md)) | Backend selesai (refund menunggu S2); layar detail selesai |
| `FR-CRM-032` | `CRM-DEC-021`, `029` | — | `VAL-13` s.d. `15` | `BE-CRM-013` ✅ | `FE-CRM-005` ✅ | `AT-28` lulus; `UAT-08` lulus E2E dengan API tiruan dan terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-033` | `CRM-DEC-022` | — | `VAL-16` | `BE-CRM-013` ✅ | `FE-CRM-005` ✅ | Uji catatan lulus; ubah catatan lewat `PATCH /notes` lulus E2E ([laporan](../task/report/frontend/FE-CRM-005.md)) | Backend selesai; layar detail selesai |
| `FR-CRM-034` | `CRM-DEC-013` | BE §4.3 | Izin `v1` | `BE-CRM-011`, `012`, `013`, `020` | `FE-CRM-005` ✅ | Baris riwayat di setiap AT; tabel Riwayat Status di detail lulus uji unit dan E2E ([laporan](../task/report/frontend/FE-CRM-005.md)) | Layar riwayat selesai |
| `FR-CRM-035` | — | — | `VAL-17` | `BE-CRM-013` ✅ | `FE-CRM-005` ✅ | `AT-35` lulus; `UAT-15` lulus E2E dengan API tiruan dan terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-040` | `CRM-DEC-005` | J1 | `INT-01` | `BE-CRM-010` ✅ | — | `AT-03`, `AT-09` lulus ([laporan](../task/report/backend/BE-CRM-010.md)) | Selesai backend |
| `FR-CRM-041` | — | BE §4.4 | `INT-03` | `BE-CRM-010` ✅, `BE-CRM-015` ✅ | `FE-CRM-007` ✅ | Penulis proyeksi diuji; formulir pasien mengabaikan proyeksi; insert pasien baru `IsMember = false`; formulir master pasien dan pasien baru (IGD/Rawat Jalan/Rawat Inap) tidak lagi memuat maupun mengirim status member, `UAT-11` lulus E2E dengan API tiruan ([laporan](../task/report/frontend/FE-CRM-007.md)) dan terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Backend selesai (rilis bersama `FE-CRM-001`); formulir selesai |
| `FR-CRM-042` | `AG-03` | J1 | `INT-02` | `BE-CRM-022` ✅ (dipenuhi `BE-RJP-002`, roadmap rawat-jalan) | — | `AT-36` | ✅ 2026-10-16 — runtime 8/8 PASS, [laporan](../../rawat-jalan/task/report/backend/BE-RJP-002.md) |
| `FR-CRM-043` | `CRM-DEC-018` | — | `INT-03` | `BE-CRM-021` ✅ | — | `AT-23` lulus ([laporan](../task/report/backend/BE-CRM-021.md)) | Backend selesai |
| `FR-CRM-050` | `CRM-DEC-018` | — | API `v2` | `BE-CRM-015` ✅ | — | `AT-22` lulus; `UAT-13` menunggu rilis | Backend selesai |
| `FR-CRM-051` | `CRM-DEC-011` | — | Izin `v1` | `BE-CRM-011` ✅, `013` ✅ | — | `AT-19` lulus 2026-11-11: akun asli tanpa izin `Create` → 403 lewat HTTP nyata, tanpa tulis ([laporan](../task/report/backend/BE-CRM-015.md) §8) | Selesai |
| `FR-CRM-052` | `CRM-DEC-022` | — | `VAL-18` | `BE-CRM-015` ✅ | — | `AT-25` lulus | Backend selesai |
| `FR-CRM-060` | `CRM-FE-001`, `002`; `CRM-DEC-033` | FE §1 | Izin `v1` | — | `FE-CRM-002` ✅ | Uji unit menu dan penyaringan izin lulus; E2E dua peran (izin disuapkan) lulus ([laporan](../task/report/frontend/FE-CRM-002.md)); menu CRM tampil bagi akun Customer Service sungguhan 2026-10-14 ([AT-24](../task/report/frontend/FE-CRM-001.md#61-at-24--uat-14-dengan-akun-petugas-crm-sungguhan-2026-10-14)) | Selesai |
| `FR-CRM-061` | `CRM-FE-004` | FE §1 | API `v2` | — | `FE-CRM-003` ✅ | Uji unit dan E2E lulus dengan API tiruan, termasuk `UAT-03`/`UAT-04` ([laporan](../task/report/frontend/FE-CRM-003.md)); `UAT-03`/`UAT-04` juga lulus terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-062` | — | FE §1 | API `v2` | — | `FE-CRM-005` ✅ | Uji unit dan E2E lulus dengan API tiruan, termasuk `UAT-08`/`UAT-15`; halaman ubah lama dialihkan ([laporan](../task/report/frontend/FE-CRM-005.md)); `UAT-08`/`UAT-15` juga lulus terhadap backend lokal 2026-10-14 ([UAT](../task/report/frontend/FE-CRM-005.md#61-uat-terhadap-backend-lokal-2026-10-14)) | Selesai |
| `FR-CRM-063` | `CRM-DEC-018` | FE §3 | API `v2` | — | `FE-CRM-001` ✅ | Uji unit rute `/admin` lulus ([laporan](../task/report/frontend/FE-CRM-001.md)); `AT-24`, `UAT-14` lulus di layar 2026-10-14 dengan akun Customer Service non-administrator ([AT-24](../task/report/frontend/FE-CRM-001.md#61-at-24--uat-14-dengan-akun-petugas-crm-sungguhan-2026-10-14)) | Selesai (rilis bersama `BE-CRM-015`) |
| `FR-CRM-070`, `FR-CRM-071` | `DEC-CRM-001` | BE §10 | `INT-05`, `INT-06` | — | — | — | **Tidak direncanakan** (`EPIC CRM-08`) |
| `FR-CRM-080`, `FR-CRM-081` | `DEC-CRM-001`, `AG-01` | J3 | `INT-04` | — | — | — | **Tidak direncanakan** (`EPIC CRM-09`) |

## Coverage Gap (requirement atau uji yang belum tercakup task)

| ID | Yang belum tercakup | Sebab | Kapan tertutup |
|---|---|---|---|
| `GAP-01` | `AT-04`, `AT-05`, `AT-07`, `UAT-07`: aktivasi dan kabar lunas | `ConfirmFeePaidAsync` milik `EPIC CRM-08` | Setelah `DEC-CRM-001` |
| `GAP-02` | `AT-13`: upgrade selesai (lama `Upgraded`, baru Aktif) | Butuh pelunasan | Setelah `DEC-CRM-001` |
| `GAP-03` | `AT-31`, `AT-32`: perpanjangan menjadi Terjadwal lalu Aktif, dan upgrade saat ada Terjadwal | Status Terjadwal hanya lahir dari pelunasan. `BE-CRM-020` hanya bisa diuji dengan data sisipan uji | Setelah `DEC-CRM-001` |
| `GAP-04` | `AT-17`: refund salah input ditolak bila manfaat terpakai | `INT-07` menunggu billing. Selama MVP, refund salah input ditolak fail-closed | Setelah `DEC-CRM-001` |
| `GAP-05` | `AT-21`, `AT-33`, `AT-34`: diskon di billing | `EPIC CRM-09` | Setelah persetujuan billing dan `AG-01` |
| `GAP-06` | `AT-10`: snapshot kunjungan IGD/rawat inap | `AG-01` belum disetujui. RJ tercakup lewat snapshot antrean yang sudah ada | Setelah owner Registration menyetujui |
| `GAP-07` | `AT-36` penuh | `BE-CRM-022` ✅ | Ditutup 2026-10-16 oleh `BE-RJP-002` ([laporan](../../rawat-jalan/task/report/backend/BE-RJP-002.md)) |
| `GAP-08` | `AT-37`: triage IGD tidak terpengaruh | Uji manual, tidak ada task karena modul ini tidak menyentuh triage | UAT manual saat go-live |

## Catatan Operasional

Selama `EPIC CRM-08` belum ada, setiap pendaftaran baru akan batal otomatis setelah 7 hari
karena tidak ada jalan untuk melunasinya. Owner sudah menerima konsekuensi ini (`CRM-DEC-030`).
Saran: izin `PatientMembership : Create` tidak diberikan ke petugas di produksi sampai
`EPIC CRM-08` siap. Sejak `CRM-DEC-033` (2026-10-16) pendaftaran tidak punya menu sendiri,
dan izin itulah yang memunculkan tombol **+ Pendaftaran Membership** di Daftar Membership.
Yang dipakai di produksi cukup Daftar Membership dan verifikasi data lama.
Keputusan pemberian izin tetap di tangan owner.

---

# Revisi 1b — `MVP-3` dan `MVP-4` (2026-12-03, `approved`)

| Field | Nilai |
|---|---|
| Revision | `1b`, status `approved` (Yoga Aji Pratama, 2026-12-03) |
| Roadmap | `CRM-RM-BE-001` revisi 1b, `CRM-RM-FE-001` revisi 1b |
| Blueprint | `crm-membership` revisi 1b `approved` (Yoga Aji Pratama, 2026-12-03, `CRM-DEC-053`) |
| SHA | BE `06e5707c`, FE `f1e568ec1` |
| Kontrak | API `v3`, state/validasi/integrasi/izin `v2`, semua `approved` |
| Input hash | `blueprint-manifest.md` bagian revisi 1b |

## Requirement → Task → Bukti (revisi 1b)

| Requirement | Keputusan | Desain | Kontrak | Task BE | Task FE | Bukti yang diharapkan | Status |
|---|---|---|---|---|---|---|---|
| `FR-CRM-070` | `CRM-DEC-045` | `EPIC CRM-08` `EXISTING / REUSE` | `INT-05` | — (sudah dibangun 19 Okt 2026, `CRM-CAP-023`) | — | Bukti `AT-04`, `AT-05`, `AT-07` belum dikumpulkan di roadmap CRM (`GAP-01`) | Kode ada, diakui |
| `FR-CRM-071` | `CRM-DEC-045`, `DEC-CRM-006` | `EPIC CRM-08` | `INT-06` | — | — | Batal tanpa dana: kode ada. Refund: `GAP-04` | Sebagian diakui; refund terkunci |
| `FR-CRM-100` | `AG-05`, `AG-08` | BE §15.1–15.2 | API `v3` | `BE-CRM-030` ✅ | — | `AT-40`, `AT-41`, `AT-56` (bagian port): rincian dua tender satu dibalik, tender bukan pembayaran disaring, tanpa data kasir, dana rekap = ringkasan kasir, uji harness atas Billing sungguhan ([laporan](../task/report/backend/BE-CRM-030.md)) | Port BE selesai |
| `FR-CRM-101` | `CRM-DEC-036`, `037` | BE §15.3 | API `v3`, `VAL-23` | `BE-CRM-031` ⚠ | `FE-CRM-010` ✅, `FE-CRM-012` ⚠ | `AT-38`, `AT-39`, `UAT-16`. Lapisan data: filter terkirim apa adanya, uji unit lulus ([laporan](../task/report/frontend/FE-CRM-010.md)). Layar: bawaan Baru/Tanggal Daftar/bulan berjalan dan Semua Jenis terbukti E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT38`/`AT39` lulus ([laporan BE](../task/report/backend/BE-CRM-031.md)); 2026-12-04 rekap bawaan dan Semua Jenis lulus lewat HTTP dan layar dengan akun asli |
| `FR-CRM-102` | `CRM-DEC-038`, `CRM-ASM-002` | BE §15.3 | API `v3`, `VAL-24` | `BE-CRM-031` ⚠ | `FE-CRM-012` ⚠ | `AT-42`, `AT-43`, `UAT-17`. Layar: `dateBasis=Paid` terkirim, kalimat kosong tambahan tampil, E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT42`/`AT43` dan validasi `VAL-24` lulus ([laporan BE](../task/report/backend/BE-CRM-031.md)) |
| `FR-CRM-103` | `CRM-DEC-037` | BE §15.1 | API `v3` | `BE-CRM-030` ✅, `BE-CRM-031` ⚠ | `FE-CRM-012` ⚠ | `AT-41`. Layar: 14 kolom wajib tampil, E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT41` lulus atas Billing sungguhan ([laporan BE](../task/report/backend/BE-CRM-031.md)) |
| `FR-CRM-104` | `CRM-DEC-039`, `040`, `042`, `046`, `053` | BE §15.3, domain `1b-F` | API `v3` | `BE-CRM-031` ⚠ | `FE-CRM-012` ⚠ | `AT-44`, `AT-45`, `AT-46`, `AT-64`, `UAT-18`. Layar: tanda sebagai teks dengan keterangan, uji unit + E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT44`–`AT46` dan `AT64` (data tender dibalik) lulus + mutasi ([laporan BE](../task/report/backend/BE-CRM-031.md)); 2026-12-04 tanda Perlu Refund tampil pada data asli (2 baris, Rp 300.000); `AT-64` pada data asli terhalang: Billing belum punya jalur pembalikan tender (temuan, tanpa kartu task) |
| `FR-CRM-105` | `CRM-DEC-037` | BE §15.3 | API `v3` (`totals`) | `BE-CRM-031` ⚠ | `FE-CRM-012` ⚠ | `AT-38` (total), `UAT-16`. Layar: ringkasan dari `totals`, uji unit + E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: total atas seluruh baris terbukti harness + SQL Npgsql tanpa `LIMIT` ([laporan BE](../task/report/backend/BE-CRM-031.md)) |
| `FR-CRM-106` | `CRM-DEC-048` | BE §15.1 | API `v3`, izin `v2` | `BE-CRM-030` ✅, `BE-CRM-031` ⚠ | `FE-CRM-010` ✅, `FE-CRM-012` ⚠ | `AT-40`, `AT-56`, `UAT-18`. Lapisan data: rincian dimuat per baris, galat rincian terpisah dari tabel ([laporan](../task/report/frontend/FE-CRM-010.md)). Layar: rincian tanpa nama/catatan kasir, E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT40`/`AT56` lulus ([laporan BE](../task/report/backend/BE-CRM-031.md)) |
| `FR-CRM-107` | `CRM-DEC-041` | BE §15.7 | Izin `v2` | `BE-CRM-031` ⚠, `BE-CRM-032` ✅, `BE-CRM-035` ✅ | — | `AT-52`, `AT-53` | BE: lulus lewat HTTP dengan akun asli 2026-12-04 — pemegang `ReadFeeRecap` saja membuka rekap/rincian/unduh dan ditolak `403` di `GET /admin`; akun tanpa izin ditolak `403` di semua endpoint rekap ([laporan BE-CRM-031](../task/report/backend/BE-CRM-031.md), [BE-CRM-035](../task/report/backend/BE-CRM-035.md)) |
| `FR-CRM-108` | `CRM-DEC-044`, `S6-G-03` | BE §15.4 | API `v3`, `VAL-25`, audit `v2` | `BE-CRM-032` ✅ | `FE-CRM-010` ✅, `FE-CRM-012` ⚠ | `AT-54`, `AT-55`, `UAT-21`, `UAT-22`. Lapisan data: unduhan blob tanpa paging, nama cadangan format server, pesan 400 diteruskan ([laporan](../task/report/frontend/FE-CRM-010.md)). Layar: tombol terkunci selama unduh, pesan 400 tampil, E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-012.md)) | Layar FE selesai dengan API tiruan; BE: harness `AT54`/`AT55` + audit tersamar lulus, mutasi tertangkap; HTTP lokal dengan akun asli 2026-12-04: 366 hari `200`, 367 hari `400`, unduhan 12 bulan 1,5 detik ([laporan BE](../task/report/backend/BE-CRM-032.md)) |
| `FR-CRM-109` | `CRM-DEC-043`, `CRM-FE-001` | FE 1b.1 | Izin `v2` | `BE-CRM-035` ✅ | `FE-CRM-011` ✅ | `AT-52`, `AT-53`, `UAT-19`, `UAT-20`. Menu: penyaringan per izin dan penyorotan terbukti uji unit + E2E izin tiruan, lalu dengan akun asli 2026-12-04: rekap saja → grup CRM berisi Rekap saja, Daftar Membership "Akses Ditolak"; tanpa izin → rekap "Akses Ditolak", menu tidak tampil ([laporan](../task/report/frontend/FE-CRM-011.md)) | Selesai (BE dan FE, akun asli) |
| `FR-CRM-110` | `CRM-DEC-040`, `046` | BE §15.5 | State `v2`, `VAL-28` | `BE-CRM-033` ✅ | — | `AT-47`, `UAT-23`. Harness: port tiruan dan Billing sungguhan + rekap Perlu Refund ([laporan BE](../task/report/backend/BE-CRM-033.md)) | BE: `AT-47` terbukti di harness; `UAT-23` hanya di harness dengan jam tetap (batas bayar data uji devYoga belum lewat) |
| `FR-CRM-111` | `CRM-ASM-001` | BE §15.5 | API `v3`, `VAL-10` | `BE-CRM-033` ✅ | `FE-CRM-013` ⚠ | `AT-49`, `AT-50`, `UAT-24`. Layar: batal tanpa alasan ditolak, body batal tetap, pesan 200/409 backend apa adanya, E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-013.md)). BE: service, controller, dan Billing sungguhan di harness ([laporan BE](../task/report/backend/BE-CRM-033.md)) | Selesai dengan akun asli 2026-12-04: tanpa alasan ditolak di layar, alasan 7 karakter `400` lewat HTTP, batal berdana `200` dengan pesan bernominal lewat HTTP dan layar ([laporan BE](../task/report/backend/BE-CRM-033.md) bagian 8, [laporan FE](../task/report/frontend/FE-CRM-013.md)) |
| `FR-CRM-112` | `VAL-27` | BE §15.5 | State `v2` | `BE-CRM-033` ✅ | — | `AT-48`. Harness: petugas 409 `VAL-27`, proses harian melewati ([laporan BE](../task/report/backend/BE-CRM-033.md)) | BE: terbukti di harness |
| `FR-CRM-113` | `CRM-DEC-046` | FE 1b.1 | API `v3` | — | `FE-CRM-013` ⚠ | `AT-49` lewat UI. Peringatan dana hanya untuk Dibayar Sebagian (kontrol negatif Belum Dibayar), uji unit + E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-013.md)) | Selesai dengan akun asli 2026-12-04: peringatan "Dana Rp 100.000 sudah diterima…" pada `MBR-000006`, lalu batal lewat layar ([laporan](../task/report/frontend/FE-CRM-013.md)) |
| (pendukung) `hasReversal` di detail | `CRM-DEC-042` | FE 1b.1 | API `v3` | `BE-CRM-030` ✅ | `FE-CRM-013` ⚠ | Label "Pembayaran Dibalik" di detail, uji unit + E2E API tiruan ([laporan](../task/report/frontend/FE-CRM-013.md)) | Layar FE selesai dengan API tiruan; BE selesai (`BE-CRM-030`). Pada data asli terhalang: Billing belum punya jalur pembalikan tender |
| (pendukung) `INV-12` dana tidak hilang | `CRM-DEC-046` | Domain `1b-E` | State `v2` | `BE-CRM-033` ✅ | — | `AT-51`, `UAT-25`. Harness: tagihan tetap Dibayar Sebagian, pemeriksaan bayar Billing menolak, dana tidak berubah ([laporan BE](../task/report/backend/BE-CRM-033.md)) | Selesai: harness dan alur Kasir sungguhan 2026-12-04, sisa Rp 300.000 ditolak `422` (tender dan settlement baru), tagihan tetap Dibayar Sebagian, kas shift selisih 0 ([laporan BE](../task/report/backend/BE-CRM-033.md) bagian 8) |
| `FR-CRM-120` | `CRM-DEC-042`, `050` | BE §17 | `INT-09`, state `v2` | `BE-CRM-040` ✅ | — | `AT-57`, `AT-62`. Harness port tiruan + jam tiruan ([laporan BE](../task/report/backend/BE-CRM-040.md)) | Penerima selesai; pengirim menunggu `DEC-CRM-007` |
| `FR-CRM-121` | `CRM-DEC-049`, `INV-14` | BE §17 langkah 7 | State `v2` | `BE-CRM-040` ✅ | — | `AT-60`, `AT-61`, `UAT-26` (harness pengirim tiruan), lunas ulang lewat `ConfirmFeePaidAsync`, index satu Aktif dipasang ulang di SQLite ([laporan BE](../task/report/backend/BE-CRM-040.md)) | Penerima selesai |
| `FR-CRM-122` | `INV-13`, `VAL-29`, `VAL-30` | BE §17 langkah 3–4 | `INT-09` | `BE-CRM-040` ✅ | — | `AT-58`, `AT-59`, `UAT-27` (harness); `VAL-30` juga terhadap Billing sungguhan lewat DI aplikasi ([laporan BE](../task/report/backend/BE-CRM-040.md)) | Penerima selesai |
| `FR-CRM-123` | `DSN-CRM-05`, `VAL-31` | BE §17 langkah 6, §20 | State `v2` | `BE-CRM-041` ✅ | — | `AT-63` di harness: `NeedsReview`, log peringatan, tanpa riwayat dan tanpa pembatalan tagihan ([laporan BE](../task/report/backend/BE-CRM-041.md)) | Penerima selesai |
| `FR-CRM-124` | `DEC-CRM-007` | BE §20 | `INT-09` (pengirim) | — | — | — | **Tidak direncanakan** (`OPEN DECISION`, milik Billing) |
| `FR-CRM-125` | `CRM-DEC-052`, `CRM-ASM-004` | BE §17 langkah 5 | State `v2` | `BE-CRM-040` ✅ | — | `AT-68`, `AT-69`. Pembalikan lalu lunas ulang lewat `ConfirmFeePaidAsync` dan proses harian di harness ([laporan BE](../task/report/backend/BE-CRM-040.md)) | Penerima selesai |
| `FR-CRM-126` | `CRM-DEC-051` | BE §17 langkah 6 | State `v2`, `VAL-31` | `BE-CRM-041` ✅ | `FE-CRM-014` ✅ | `AT-70` di harness dengan index unik per status, dan dengan Billing + Rekap Iuran sungguhan ("Batal – Perlu Refund" Rp 500.000, kategori "Induk dibalik") ([laporan BE](../task/report/backend/BE-CRM-041.md)). Label kategori 5 "Induk dibalik" terbukti uji unit + E2E API tiruan ([laporan FE](../task/report/frontend/FE-CRM-014.md)) | BE dan FE selesai; pengirim menunggu `DEC-CRM-007` |
| `FR-CRM-127` | `CRM-ASM-003` | BE §17 langkah 6 | State `v2` | `BE-CRM-040` ✅ | — | `AT-67` di harness ([laporan BE](../task/report/backend/BE-CRM-040.md)) | Penerima selesai |
| `FR-CRM-130` | `DEC-CRM-006` | BE §20 | — | — | — | — | **Tidak direncanakan** (`EPIC CRM-13`) |
| `FR-CRM-131` | `DEC-CRM-009`, `010` | BE §20 | — | — | — | — | **Tidak direncanakan** (`EPIC CRM-13`) |
| `NFR-008` s.d. `NFR-012` | `S6-G-04`, `CRM-DEC-044`, `INV-15` | PRD 1b.13 | Izin `v2` | `BE-CRM-031` ⚠, `032` ✅, `040` | `FE-CRM-012` | `AT-65`, `AT-66`, ukuran waktu di laporan `BE-CRM-031`/`032` | `AT-65`/`AT-66` lulus harness untuk rekap dan unduhan ([laporan BE 031](../task/report/backend/BE-CRM-031.md), [laporan BE](../task/report/backend/BE-CRM-032.md)); audit unduhan tanpa nama pasien (`NFR-009`); `NFR-011` terukur 2026-12-04 pada data devYoga (72–153 ms, volume kecil) |

Setiap `AT-38` s.d. `AT-70` kini punya task pemilik, kecuali yang disebut di coverage gap di bawah.

## Coverage Gap — Revisi 1b

| ID | Yang belum tercakup | Sebab | Kapan tertutup |
|---|---|---|---|
| `GAP-01` s.d. `GAP-03` (diperbarui) | `AT-04`, `AT-05`, `AT-07`, `AT-13`, `AT-31`, `AT-32`, `UAT-07` | Kode pelunasan sudah ada sejak 19 Okt 2026 (`CRM-DEC-045`, `CRM-CAP-023`), tetapi bukti AT-nya belum dikumpulkan di roadmap CRM. Tidak dibuat task baru karena bukan bagian `MVP-3`/`MVP-4` | Saat `verify-module-readiness` atau atas permintaan owner |
| `GAP-04` (tetap) | `AT-17`, refund iuran | `DEC-CRM-006` | Setelah `CRM-DECREQ-002`/`003` dijawab |
| `GAP-09` | UAT pembalikan lewat layar kasir, dan efek pembalikan di produksi | Pengirim di Billing `OPEN DECISION` (`DEC-CRM-007`). `UAT-26`/`27` hanya lewat harness | Setelah `DEC-CRM-007` disetujui dan dibangun Billing |
| `GAP-10` | AC 32 (pencocokan bulanan rekap dengan Finance) | Penerimaan resmi Finance `DEC-CRM-009`, `010`. Lihat juga `DSN-CRM-04` | Setelah `EPIC CRM-13` dibuka |
| `GAP-11` | Status "Sudah Dikembalikan" di rekap (`S6-G-05`) | Ikut `DEC-CRM-006` | Bersama `EPIC CRM-13` |
| `GAP-12` | Index `(RegistrationType, JoinDate)` (`DSN-CRM-03`) | Hanya bila ukuran waktu di `BE-CRM-031` melampaui 2 detik | Task + migration terpisah dengan persetujuan |

## Catatan Operasional — Revisi 1b

- Rekap baru terlihat oleh petugas setelah `BE-CRM-035` memasang aksi `ReadFeeRecap` di Role
  Access. Untuk produksi, pemasangan ke jabatan nyata (termasuk staf Finance) adalah keputusan
  owner rumah sakit (`CRM-DEC-041`).
- `MVP-4` dapat dirilis tanpa efek di produksi. Selama `DEC-CRM-007` belum dibangun, pembalikan
  tetap terlihat lewat tanda "Tidak Sesuai" dan "Pembayaran Dibalik" di rekap (`AT-64`), dan
  petugas CRM melapor ke kasir.
- Surat `CRM-DECREQ-002` (butir F wajib terkirim sebelum `BE-CRM-030`) dan `CRM-DECREQ-003` belum
  dikirim per 2026-12-03. Per 2026-12-04 butir F disetujui pemilik billing, Yasmina (dikabarkan
  Yoga Aji Pratama); keputusan butir lain `CRM-DECREQ-002` dan surat `CRM-DECREQ-003` belum tercatat.
