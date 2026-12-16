# CRM Membership — Penilaian Kelengkapan Requirement

| Field | Nilai |
|---|---|
| Blueprint ID | `crm-membership` |
| Revision | `1` |
| Status | `draft` |
| Tanggal | 2026-10-13 |
| Masukan | `00-interview-decisions.md` (`CRM-DEC-001` s.d. `CRM-DEC-023`), `01-existing-capability-map.md` revision 1, `approval-requests/bkc-amendment-tagihan-iuran-membership.md` (`draft`), PDF "Pendaftaran membership pasien prioritas" dan PDF "Pendaftaran pasien prioritas IGD" (12 Okt 2026) |
| Backend SHA | `36422a4d` |
| Frontend SHA | `9aba9929d` |
| Baseline rujukan | Tidak dipakai. `indonesia-hospital-domain-reference` tidak dipanggil karena keputusan owner sudah menjawab pertanyaan inti. Ketiadaan baseline bukan bukti bahwa requirement tidak ada |
| Kesimpulan | **`PARTIALLY_READY`**. Revisi 1a (amendment pass 3): S1a, S1b, S3, S4 (aturan manfaat), dan S5 siap. Hanya S2 yang menunggu `DEC-CRM-001`. **Revisi 1b (2026-12-03, pass 5/5a):** S2 dipecah menjadi S2a–S2d, dan slice baru S6 (Rekap Iuran Membership) ditambahkan. S6, S2a, serta sisi CRM dari S2b dan S2c siap. Sisi Billing/Finance dari S2b, S2c, dan seluruh S2d menunggu owner lain. Lihat bagian akhir |
| Masukan revisi 1b | `00-interview-decisions.md` pass 5/5a (`CRM-DEC-034` s.d. `050`, `CRM-ASM-001` s.d. `004`), `01-existing-capability-map.md` impact scan 2026-12-03 (`CRM-CAP-017` s.d. `033`), `approval-requests/2026-12-03-bkc-ratifikasi-dan-amendment-iuran-membership.md` (`CRM-DECREQ-002`, `draft`), `approval-requests/2026-12-03-fin-penerimaan-dan-refund-iuran-membership.md` (`CRM-DECREQ-003`, `draft`). BE `06e5707c`, FE `f1e568ec1` |

## 1. Scope Penilaian

Modul yang dinilai: `crm-membership` (Health Services / Patient Management, `CRM-DEC-017`).
Batas modul mengikuti `CRM-DEC-001`. Alur reservasi RJ, antrean kelipatan 5, IGD, kamar
rawat inap, dan wallet berada di luar penilaian ini.

| Slice | Isi | Kesiapan |
|---|---|---|
| `S1a` | Siklus hidup membership: daftar, Menunggu Pembayaran, Aktif, Kedaluwarsa, upgrade, batal (atas permintaan pasien dan salah input), Perlu Verifikasi untuk data lama, nomor member otomatis, koreksi terbatas | `READY_FOR_DOMAIN_DESIGN`, dengan dependency ke `S2` untuk pemicu aktivasi |
| `S1b` | Perpanjangan **sebelum** masa berlaku habis | `BUSINESS_DECISION_REQUIRED` (`DEC-CRM-004`) |
| `S2` | Tagihan iuran di kasir, kabar lunas, pembatalan tagihan, refund salah input | `BUSINESS_DECISION_REQUIRED` (`DEC-CRM-001`) |
| `S3` | Pembacaan status member oleh modul lain dan pencarian pasien (No. RM/NIK/No. Telp) | `READY_FOR_DOMAIN_DESIGN` |
| `S4` | Penerapan diskon per tingkat pada kunjungan pribadi | `BUSINESS_DECISION_REQUIRED` (`DEC-CRM-002`, `DEC-CRM-003`) |
| `S5` | Hak akses membership (CRM, admisi, kiosk) | `READY_FOR_DOMAIN_DESIGN` |

## 2. Bukti yang Dipakai

| Sumber | Wewenang | Menjawab |
|---|---|---|
| Keputusan owner `CRM-DEC-001` s.d. `CRM-DEC-023`, Yoga Aji Pratama, 2026-10-13 | 1, requirement eksplisit terkini | Apa yang harus dibangun |
| Dua PDF sumber | 1, requirement eksplisit (lebih tua dan diperhalus oleh keputusan) | Latar kebutuhan |
| `01-existing-capability-map.md` @ `36422a4d`/`9aba9929d` | 6, implementasi V2 terverifikasi | Apa yang ada sekarang |
| `rawat-jalan/00-interview-decisions.md:201,216` | Keputusan approved modul lain | Batas diskon sebagai potongan harga |
| Permintaan amendment billing (`draft`) | Belum berwenang, menunggu owner billing | Sisi pembayaran iuran |

Pertentangan antara PDF dan keputusan sudah diselesaikan owner: diskon bukan cara bayar
(`CRM-DEC-008`), dan daftar tingkat mengikuti PDF (`CRM-DEC-006`). Pertentangan antara
keputusan dan source (`CRM-CONF-003` s.d. `CRM-CONF-008`) adalah gap implementasi, bukan
pertentangan requirement. Requirement target mengikuti keputusan owner.

## 3. Temuan per Dimensi

Keterangan: **C** = `CONFIRMED`, **P** = `PROPOSED`, **M** = `MISSING`, **X** = `CONFLICT`,
**—** = tidak berlaku secara material (alasan di catatan).

| No | Dimensi | S1a | S1b | S2 | S3 | S4 | S5 | Catatan dan bukti |
|---|---|---|---|---|---|---|---|---|
| 01 | Tujuan | C | C | C | C | C | C | `CRM-DEC-001`, PDF poin 1 dan 2 |
| 02 | Aktor | C | C | P | C | C | C | Aktor S2 di sisi billing (siapa penyetuju refund) belum diputuskan, lihat `DEC-CRM-001` |
| 03 | Pemicu / Prasyarat | C | C | C | C | C | C | No. RM wajib (`CRM-DEC-003`), iuran lunas (`CRM-DEC-004`) |
| 04 | Alur utama | C | M | P | C | P | C | S1b: tanggal mulai periode baru belum ditetapkan. S2: bentuk tagihan menunggu billing. S4: lihat `DEC-CRM-002` |
| 05 | Alur alternatif / exception | C | M | P | C | M | C | S4: penjamin berubah setelah diskon diterapkan belum diputuskan |
| 06 | Data minimum | P | C | M | C | M | C | S1a: nominal iuran per tingkat belum diisi (`CRM-OQ-001`). S2: perlakuan akuntansi iuran. S4: pemetaan kelompok diskon ke kategori tagihan |
| 07 | Aturan bisnis / validation | C | M | C | C | C | C | `CRM-DEC-004`, `005`, `010`, `012` s.d. `016`, `022`, `023` |
| 08 | Status / perubahan status | C | M | C | — | — | — | Tabel status di decision log. S3/S4/S5 tidak punya status sendiri |
| 09 | Peran / authorization | C | C | M | C | C | C | `CRM-DEC-011`, `018`. S2: penyetuju refund |
| 10 | Dependency antarmodul | C | C | C | C | C | C | Tabel amendment di decision log |
| 11 | Integrasi internal / eksternal | C | — | P | C | P | — | Internal saja. Tidak ada integrasi eksternal di MVP (WA ditunda, `CRM-OQ-003`) |
| 12 | Hasil akhir | C | C | C | C | C | C | Status member terbaca benar di semua titik layanan |
| 13 | Pembatalan / koreksi | C | M | P | — | M | C | `CRM-DEC-013`, `022`. S4: membatalkan diskon saat penjamin berubah |
| 14 | Audit / histori | C | C | C | — | C | C | Alasan wajib dan riwayat tidak ditimpa (`CRM-DEC-013`, `022`) |
| 15 | Notifikasi | — | — | — | — | — | — | Pengingat WA ditunda (`CRM-OQ-003`). Tidak ada notifikasi yang wajib di MVP |
| 16 | Dampak billing / charge | C | M | M | — | M | — | Iuran dan diskon berdampak uang. S1b: nilai iuran untuk sisa masa yang bertumpuk |
| 17 | Dampak keselamatan klinis | C | — | — | C | — | — | `CRM-DEC-007`: membership tidak pernah mengubah urutan medis. Berlaku sebagai batasan bagi konsumen status (S3) |
| 18 | Pelaporan / traceability | C | C | M | C | C | C | Daftar Membership dan ringkasan sudah ada (`CRM-CAP-007`). Laporan pendapatan iuran milik billing |

## 4. Butir Requirement Material

### CONFIRMED

Seluruh `CRM-DEC-001` s.d. `CRM-DEC-023` berstatus `CONFIRMED` dengan bukti persetujuan owner
pada 2026-10-13. Yang paling menentukan desain:

| Butir | Bukti |
|---|---|
| Satu membership aktif per pasien, menempel pada No. RM | `CRM-DEC-003`, `CRM-DEC-012` |
| Aktif setelah iuran lunas, batal otomatis 7 hari, kedaluwarsa otomatis tanpa tenggang | `CRM-DEC-004`, `CRM-DEC-005`, `CRM-DEC-014` |
| Upgrade: periode baru, iuran penuh, lama `Upgraded` saat iuran baru lunas | `CRM-DEC-012` |
| Data tetap di `MstPatientMembership` (PatientManagement) | `CRM-DEC-017` |
| Kiosk tidak boleh membuat, CRM via izin `PatientMembership : Create` | `CRM-DEC-011`, `CRM-DEC-018` |
| Tidak boleh mengubah pasien/tingkat/tanggal setelah Aktif | `CRM-DEC-022` |
| Diskon = potongan harga, hanya kunjungan pribadi sepenuhnya | `CRM-DEC-008`, `CRM-DEC-016` |
| Membership tidak mengubah triage | `CRM-DEC-007` |

### PROPOSED, MISSING, dan CONFLICT

| ID | Butir | Status | Dampak | Slice | Alasan dampak |
|---|---|---|---|---|---|
| `CRM-GAP-001` | Tagihan iuran non-kunjungan, kabar lunas, dan pembatalan tagihan di billing | `PROPOSED` (kebutuhan CRM `CONFIRMED`, sisi billing belum disetujui) | `BLOCKING` | S2 | Mengubah model data billing dan konsekuensi uang. Lihat `DEC-CRM-001` |
| `CRM-GAP-002` | Perlakuan akuntansi iuran (pendapatan di muka yang diakui selama 12 bulan, atau pendapatan langsung) | `MISSING` | `BLOCKING` | S2 | Konsekuensi finansial dan jurnal. Bagian `DEC-CRM-001` |
| `CRM-GAP-003` | Penyetuju refund iuran salah input | `MISSING` | `BLOCKING` | S2 (refund saja) | Wewenang persetujuan uang keluar. Bagian `DEC-CRM-001` |
| `CRM-GAP-004` | Kunjungan pribadi yang sudah didiskon lalu ditambah asuransi/penjamin, atau sebaliknya | `MISSING` | `BLOCKING` | S4 | Mengubah tagihan dan lifecycle diskon. Lihat `DEC-CRM-002` |
| `CRM-GAP-005` | Pemetaan enam kelompok diskon di master tier (pendaftaran, konsultasi, tindakan, lab, radiologi, farmasi) ke kategori item tagihan billing | `MISSING` | `BLOCKING` | S4 | Menentukan nominal diskon setiap tagihan. Lihat `DEC-CRM-003` |
| `CRM-GAP-006` | Perpanjangan sebelum masa berlaku habis: periode baru mulai saat lunas (sisa hari hangus) atau mulai sehari setelah periode lama berakhir (perlu status "terjadwal") | `MISSING` | `BLOCKING` | S1b | Mengubah state machine. Lihat `DEC-CRM-004` |
| `CRM-GAP-007` | Nominal iuran dan persen diskon per tingkat | `MISSING` | `CONFIGURABLE_DEFAULT` | S1a, S4 | Nilai master yang wajar berbeda antar rumah sakit dan dapat diubah tanpa rilis (`CRM-OQ-001`) |
| `CRM-GAP-008` | Batas hari berakhir mengikuti tanggal kalender WIB. Contoh: berakhir 12 Okt 2027, sehingga pukul 23.59 WIB masih Aktif dan 13 Okt 00.00 WIB sudah Kedaluwarsa | `PROPOSED` | `NON_BLOCKING_STANDARD` | S1a | Standar tanggal kalender lokal. Mencegah jebakan selisih 7 jam UTC |
| `CRM-GAP-009` | Dua petugas CRM mendaftarkan pasien yang sama hampir bersamaan: pendaftaran kedua ditolak karena sudah ada yang Aktif atau Menunggu Pembayaran | `PROPOSED` | `NON_BLOCKING_STANDARD` | S1a | Turunan langsung `CRM-DEC-012` |
| `CRM-GAP-010` | Pasien meninggal atau digabung (merge) saat masih member: CRM membatalkan manual dengan alasan. Sistem tidak memindahkan membership otomatis | `PROPOSED` | `NON_BLOCKING_STANDARD` | S1a | Penggabungan pasien di V2 hanya penandaan (`RM-CAP-007`). Kasus jarang dan bisa ditangani lewat pembatalan |
| `CRM-GAP-011` | Departemen-posisi mana yang mendapat izin `PatientMembership : Create/Update` | `MISSING` | `CONFIGURABLE_DEFAULT` | S5 | Diatur lewat Role Access (`SysAccessPolicies`) per rumah sakit |
| `CRM-GAP-012` | Format nomor member | `MISSING` | `CONFIGURABLE_DEFAULT` | S1a | `CRM-DEC-023` mengunci "otomatis dan unik". Formatnya boleh dikonfigurasi |
| `CRM-GAP-013` | Jumlah dan kondisi membership lama di database | `MISSING` | `NON_BLOCKING_STANDARD` | S1a | Aturannya sudah ada (`CRM-DEC-021`). Jumlah hanya memengaruhi beban verifikasi, bukan desain (`CRM-CAP-015`) |

Tidak ada `CONFLICT` requirement yang tersisa. Urutan diskon di billing (diterapkan pada
invoice) dibanding `CRM-DEC-008` (sebelum pembagian penjamin) tidak lagi material. Sebab
`CRM-DEC-016` membatasi diskon hanya untuk kunjungan pribadi sepenuhnya, sehingga porsi pasien
sama dengan seluruh tagihan.

## 5. Decision Log Pemblokir

### `DEC-CRM-001` — Tagihan iuran di billing-kasir

| Field | Isi |
|---|---|
| Pertanyaan | Apakah billing-kasir menyediakan tagihan non-kunjungan untuk iuran membership? Bila ya, bagaimana bentuk penyimpanan, perlakuan akuntansi, dan siapa penyetuju refund salah input? |
| Kemampuan terdampak | S2 (aktivasi setelah lunas, pembatalan tagihan, refund) |
| Bukti saat ini | Kebutuhan CRM `CONFIRMED` (`CRM-DEC-019`). `BilInvoice.EncounterId` wajib (`CRM-CAP-008`). Permintaan amendment masih `draft` |
| Usulan baseline | Tagihan iuran yang berdiri sendiri. Iuran diakui sebagai pendapatan di muka yang diamortisasi selama masa berlaku. Refund disetujui kepala kasir atau supervisor billing |
| Dampak | Model data billing, jurnal akuntansi, wewenang uang keluar, pemicu aktivasi membership |
| Pemilik | Owner `billing-kasir` (nama belum tercatat) dan Finance/Accounting untuk perlakuan akuntansi |
| Status | `OPEN` (`CRM-OQ-005`) |
| Dampak domain | S2 berhenti. S1a boleh dirancang dengan pemicu aktivasi berupa kontrak "iuran lunas" yang sumbernya menunggu keputusan ini |

### `DEC-CRM-002` — Penjamin berubah setelah diskon

| Field | Isi |
|---|---|
| Pertanyaan | Kunjungan pribadi member Gold sudah mendapat diskon 10%, lalu di tengah kunjungan ditambah asuransi. Apakah diskon dicabut otomatis, dicabut manual oleh kasir, atau dipertahankan? Sebaliknya, bila asuransi dilepas dan kunjungan menjadi pribadi, apakah diskon diterapkan? |
| Kemampuan terdampak | S4 |
| Bukti saat ini | `CRM-DEC-016` hanya mengatur keadaan akhir (pribadi = diskon, berpenjamin = tanpa diskon), belum mengatur perubahan di tengah kunjungan |
| Usulan baseline | Diskon dihitung ulang mengikuti penjamin pada saat tagihan difinalkan, dengan jejak perubahan |
| Contoh | Konsultasi Rp 500.000. Pribadi: diskon Rp 50.000, tagihan Rp 450.000. Asuransi ditambahkan sebelum final: diskon dicabut, tagihan ke asuransi Rp 500.000 |
| Dampak | Konsekuensi billing dan lifecycle diskon |
| Pemilik | Yoga Aji Pratama (aturan manfaat), dengan titik sentuh owner `billing-kasir` |
| Status | `OPEN` |
| Dampak domain | S4 berhenti. S1a, S3, dan S5 tidak terdampak |

### `DEC-CRM-003` — Pemetaan kelompok diskon ke tagihan

| Field | Isi |
|---|---|
| Pertanyaan | Master tier punya enam persen diskon: pendaftaran, konsultasi, tindakan, laboratorium, radiologi, farmasi. Item tagihan mana masuk kelompok mana? Bagaimana dengan item di luar enam kelompok (kamar, bahan habis pakai, biaya administrasi)? |
| Kemampuan terdampak | S4 |
| Bukti saat ini | Kolom diskon ada (`CRM-CAP-001`), tetapi tidak ada pemetaan ke kategori item billing (`CRM-CAP-009`) |
| Usulan baseline | Pemetaan per kategori item billing disimpan sebagai master, dan item tanpa pemetaan tidak didiskon |
| Contoh | Tagihan: konsultasi Rp 300.000 (diskon konsultasi 10% = Rp 30.000), obat Rp 200.000 (diskon farmasi 5% = Rp 10.000), biaya administrasi Rp 25.000 (tanpa diskon). Total diskon Rp 40.000 |
| Dampak | Nominal diskon setiap tagihan |
| Pemilik | Yoga Aji Pratama, dengan titik sentuh owner `billing-kasir` |
| Status | `OPEN` |
| Dampak domain | S4 berhenti |

### `DEC-CRM-004` — Perpanjangan sebelum habis

| Field | Isi |
|---|---|
| Pertanyaan | Member Gold yang berlaku s.d. 12 Okt 2027 memperpanjang dan membayar pada 1 Okt 2027. Periode baru mulai kapan? |
| Kemampuan terdampak | S1b |
| Bukti saat ini | `CRM-DEC-005` hanya mengatur perpanjangan **sesudah** kedaluwarsa. `CRM-DEC-012` mengatur upgrade (mulai saat lunas, sisa hangus) |
| Opsi | (a) Mulai saat lunas seperti upgrade: periode baru 1 Okt 2027 s.d. 30 Sep 2028, dan 12 hari sisa hangus. Paling sederhana, tanpa status baru. (b) Mulai 13 Okt 2027: periode baru s.d. 12 Okt 2028, sehingga butuh status "Terjadwal" dan dua baris membership sekaligus. (c) Perpanjangan hanya boleh setelah kedaluwarsa |
| Dampak | State machine dan aturan "satu membership aktif" |
| Pemilik | Yoga Aji Pratama |
| Status | `OPEN` |
| Dampak domain | S1b berhenti. S1a tetap jalan, dan perpanjangan setelah kedaluwarsa sudah tercakup |

## 6. Apa yang Boleh Berjalan

Diteruskan ke `hospital-domain-architect`:

| Slice | Yang diteruskan | Dependency yang harus tetap terlihat |
|---|---|---|
| `S1a` | Siklus hidup membership di `MstPatientMembership`, termasuk Perlu Verifikasi, nomor otomatis, koreksi terbatas, kedaluwarsa dan batal otomatis | Pemicu Menunggu Pembayaran ke Aktif dimodelkan sebagai kontrak masuk "iuran lunas", sedangkan sumbernya menunggu `DEC-CRM-001`. Gap `CRM-GAP-007` s.d. `010`, `012`, `013` dibawa sebagai usulan atau konfigurasi |
| `S3` | Penentuan "member aktif" yang dibaca pendaftaran, kiosk, nurse station, dan antrean, serta pencarian pasien dengan status member | Batasan keselamatan `CRM-DEC-007` bagi semua konsumen |
| `S5` | Otorisasi: rute berizin untuk CRM, kiosk hanya membaca, admisi hanya melihat | `CRM-GAP-011` sebagai konfigurasi Role Access |

## 7. Apa yang Harus Berhenti

| Slice | Berhenti sampai | Pemilik |
|---|---|---|
| `S1b` | `DEC-CRM-004` diputuskan | Yoga Aji Pratama |
| `S2` | `DEC-CRM-001` disetujui | Owner `billing-kasir`, Finance/Accounting |
| `S4` | `DEC-CRM-002` dan `DEC-CRM-003` diputuskan | Yoga Aji Pratama, titik sentuh `billing-kasir` |

## 8. Langkah Berikutnya

1. `/grill-me` Amendment pass untuk `DEC-CRM-002`, `DEC-CRM-003`, dan `DEC-CRM-004`. Ketiganya
   wewenang owner CRM dan bisa dijawab di sesi ini.
2. Owner billing menjawab `DEC-CRM-001` lewat permintaan amendment yang sudah diajukan.
3. `/hospital-domain-architect` untuk `S1a`, `S3`, dan `S5`, bisa berjalan sekarang. Slice
   lain menyusul setelah keputusannya tertutup.

## Revisi 1a — Setelah Amendment Pass 3 (2026-10-13)

| Decision gate | Ditutup oleh | Akibat |
|---|---|---|
| `DEC-CRM-004` perpanjangan sebelum habis | `CRM-DEC-024` (disambung, status Terjadwal, jendela 30 hari), `CRM-DEC-025` (Terjadwal dibatalkan dengan refund penuh saat upgrade/berhenti) | **S1b → `READY_FOR_DOMAIN_DESIGN`**. Refund periode Terjadwal ikut bergantung pada S2 |
| `DEC-CRM-002` penjamin berubah | `CRM-DEC-026` (dihitung ulang saat final, tercatat) | Gap `CRM-GAP-004` → `CONFIRMED` |
| `DEC-CRM-003` pemetaan kelompok diskon | `CRM-DEC-027` (ikut asal item, sisanya tanpa diskon) | Gap `CRM-GAP-005` → `CONFIRMED`. **S4 → `READY_FOR_DOMAIN_DESIGN`** untuk aturan manfaat. Penerapan di billing menunggu persetujuan owner billing (pertanyaan 5 permintaan amendment) |
| `DEC-CRM-001` tagihan iuran di billing | Belum | **S2 tetap `BUSINESS_DECISION_REQUIRED`** |

Temuan impact scan yang dibawa ke arsitektur domain: `CRM-CAP-016`. Ada dua definisi "member
aktif" (referensi pasien vs klasifikasi antrean RJ). Slice S3 harus menetapkan satu sumber.

Diteruskan ke `hospital-domain-architect`: **S1a, S1b, S3, S4 (aturan manfaat), S5**. S2
dimodelkan sebagai kontrak masuk "iuran lunas" dan kontrak keluar "batalkan tagihan" atau
"minta refund", yang sumbernya menunggu `DEC-CRM-001`.

## Revisi 1b — Rekap Iuran dan Penilaian Ulang S2 (2026-12-03)

### 1b.1 Scope

Permintaan owner pada 2026-12-03 adalah rekap transaksi pendaftaran membership beserta status
pembayarannya, yang dapat terhubung ke Finance untuk pelaporan. Wawancara pass 5/5a
menghasilkan `CRM-DEC-034` s.d. `050`. Impact scan menunjukkan tagihan iuran sudah dibangun di
Billing pada 19 Okt 2026 (`CRM-CAP-017`, `023`). Karena itu S2 tidak lagi satu blok "belum
diputuskan", melainkan empat bagian dengan kesiapan berbeda.

| Slice | Isi | Kesiapan |
|---|---|---|
| `S2a` | Tagihan iuran non-kunjungan, pembayaran penuh per settlement, aktivasi setelah lunas, pembatalan tagihan tanpa dana | **`READY_FOR_DOMAIN_DESIGN`** (sisi CRM). Ratifikasi billing (`DEC-CRM-001` sisa) tidak memblokir desain CRM |
| `S2b` | Pembatalan pendaftaran yang sudah menerima dana dan refund iuran (`CRM-DEC-013`, `025`, `040`, `046`, `CRM-ASM-001`) | **`PARTIALLY_READY`**. Sisi CRM (membership Batal, dana ditandai "Perlu Refund") siap. Pembatalan tagihan berdana di Billing dan eksekusi refund di Finance terblokir `DEC-CRM-006` |
| `S2c` | Pembalikan pembayaran setelah lunas (`CRM-DEC-042`, `047`, `049`, `050`) | **`PARTIALLY_READY`**. Transisi status di CRM dan kontrak penerima kabar siap. Pengirim kabar di Billing terblokir `DEC-CRM-007`. Dua kasus tepi ~~terblokir `DEC-CRM-008`~~ siap sejak pass 5b |
| `S2d` | Penerimaan resmi iuran di Finance dan pengakuan pendapatan (`CRM-DEC-035`) | **`BUSINESS_DECISION_REQUIRED`** (`DEC-CRM-009`, `DEC-CRM-010`). Seluruhnya di luar domain CRM. CRM hanya menyediakan identitas data |
| `S6` | Rekap Iuran Membership: baca saja, satu baris per pendaftaran, filter Jenis dan dasar tanggal, dua status + tanda, izin terpisah, menu, unduh Excel (`CRM-DEC-034` s.d. `044`, `048`, `CRM-ASM-002`) | **`READY_FOR_DOMAIN_DESIGN`** |

### 1b.2 Bukti yang dipakai

| Sumber | Wewenang | Menjawab |
|---|---|---|
| `CRM-DEC-034` s.d. `050`, `CRM-ASM-001`/`002` (Yoga Aji Pratama, 2026-12-03) | 1, requirement eksplisit terkini dari owner poin 1 PDF (`CRM-DEC-031`) | Apa yang harus dibangun di CRM |
| Impact scan `01-existing-capability-map.md` @`06e5707c`/`f1e568ec1` | 6, implementasi V2 terverifikasi | Apa yang ada: tagihan iuran, aktivasi, deteksi kejanggalan, refund pasien Finance, laporan shift |
| `CRM-DECREQ-002`, `CRM-DECREQ-003` | Belum berwenang (`draft`, belum dikirim) | Sisi Billing, Finance, dan Accounting |
| `billing-kasir/03-frontend-architecture.md` revisi 2.8 | Dokumen billing, tanpa keputusan owner billing atas iuran | Bukti bahwa layar kasir iuran sudah dipakai |

Baseline `indonesia-hospital-domain-reference` tidak dipanggil. Rekap ini laporan operasional
internal tanpa makna klinis, dan pertanyaan pengakuan pendapatan sengaja diserahkan ke
Accounting, bukan dijawab dengan baseline.

### 1b.3 Temuan per dimensi — S6 Rekap Iuran Membership

| ID | Dimensi | Status | Isi dan bukti |
|---|---|---|---|
| 01 | Tujuan | `CONFIRMED` | Petugas CRM memantau pendaftaran beriuran dan status bayarnya. Angka resmi tetap milik Finance (`CRM-DEC-034`, `035`) |
| 02 | Aktor | `CONFIRMED` | Petugas CRM, supervisor, dan staf Finance yang diberi izin rekap (`CRM-DEC-041`) |
| 03 | Pemicu / Prasyarat | `CONFIRMED` | Pendaftaran Baru/Perpanjangan/Upgrade yang punya tagihan iuran. Data Lama tidak ikut (`CRM-DEC-036`) |
| 04 | Alur Utama | `CONFIRMED` | Buka menu Rekap → filter Jenis (bawaan Baru) dan dasar tanggal → lihat baris → buka rincian pembayaran → unduh Excel (`CRM-DEC-036` s.d. `038`, `044`) |
| 05 | Alur Alternatif | `CONFIRMED` | Lunas tapi belum aktif, atau aktif tapi tidak lunas (tanda, `CRM-DEC-039`). "Batal – Perlu Refund" (`CRM-DEC-040`, `046`). "Pembayaran Dibalik" (`CRM-DEC-042`). Tanpa izin → ditolak (`CRM-DEC-041`) |
| 06 | Data Minimum | `CONFIRMED` + `PROPOSED` | Kolom baris dan rincian ditetapkan `CRM-DEC-037` dan `048`. Identitas pasien yang tampil belum dirinci, lihat `S6-G-04` |
| 07 | Aturan Bisnis | `CONFIRMED` | Status Bayar dari Billing apa adanya, dua kondisi tanda, filter tanggal lunas mengecualikan yang belum lunas, batas hari WIB (`CRM-DEC-038`, `039`, `CRM-ASM-002`) |
| 08 | Status | `CONFIRMED` | Rekap tidak punya status sendiri. Ia memproyeksikan status tagihan (Billing) dan status membership (CRM) |
| 09 | Peran / Authorization | `CONFIRMED` + `PROPOSED` | Izin baca terpisah dari `PatientMembership : Read` (`CRM-DEC-041`). Nama aksi final belum ditetapkan, lihat `S6-G-01` |
| 10 | Dependency Antarmodul | `CONFIRMED` | Billing sebagai sumber status bayar lewat port `IMembershipFeeChargePort` (`CRM-CAP-018`). Ratifikasi billing tidak mengubah kebutuhan rekap atas port ini |
| 11 | Integrasi | `CONFIRMED` | Internal saja. Tanpa pihak eksternal |
| 12 | Hasil Akhir | `CONFIRMED` | Petugas melihat dan mengunduh rekap yang totalnya dapat dicocokkan dengan Finance (AC 23–27, 29, 30, 38, 39) |
| 13 | Pembatalan / Koreksi | Tidak berlaku | Rekap baca saja, tanpa tindakan yang mengubah data |
| 14 | Audit / Histori | `CONFIRMED` | Setiap unduhan dicatat (siapa, kapan, filter) (`CRM-DEC-044`). Pembacaan layar tidak diaudit, karena tidak diminta owner |
| 15 | Notifikasi | Tidak berlaku | Owner tidak meminta notifikasi rekap |
| 16 | Dampak Billing | Tidak berlaku | Rekap tidak membuat, mengubah, atau membalik konsekuensi finansial |
| 17 | Keselamatan Klinis | Tidak berlaku | Membership tidak memengaruhi urutan penanganan (`CRM-DEC-007`), dan rekap tidak dibaca alur klinis |
| 18 | Pelaporan / Traceability | `CONFIRMED` | Rekap operasional berketerangan "bukan laporan keuangan resmi". Pencocokan bulanan dengan Finance (AC 32) baru dapat diuji setelah S2d |

#### Gap S6

| ID | Butir | Status | Dampak | Usulan |
|---|---|---|---|---|
| `S6-G-01` | Nama aksi izin rekap | `PROPOSED` | `NON_BLOCKING_STANDARD` | `PatientMembership : ReadFeeRecap` (usulan `CRM-DEC-041`). Ditetapkan saat desain |
| `S6-G-02` | Arti "tanggal daftar" | `PROPOSED` | `NON_BLOCKING_STANDARD` | Waktu pendaftaran membership disimpan, bukan waktu tagihan dibuat. Keduanya hampir selalu sama, tetapi tagihan hasil backfill bisa lebih lambat |
| `S6-G-03` | Batas unduhan Excel (rentang tanggal atau jumlah baris maksimum) | `MISSING` | `CONFIGURABLE_DEFAULT` | Rentang paling lama 12 bulan per unduhan, disimpan sebagai pengaturan. Mencegah unduhan raksasa tanpa mengubah aturan bisnis |
| `S6-G-04` | Identitas pasien yang tampil kepada pemegang izin rekap (termasuk staf Finance) | `PROPOSED` | `NON_BLOCKING_STANDARD` | Nama dan No. RM saja, tanpa NIK, No. Telp, dan alamat. Prinsip data minimum. Bila owner meminta lebih, itu keputusan privasi tersendiri |
| `S6-G-05` | Status "Sudah Dikembalikan" setelah refund | `MISSING` | `NON_BLOCKING_STANDARD` | Selama S2b sisi Finance belum ada, rekap hanya menampilkan "Perlu Refund". Status lanjutan menyusul bersama S2b |

### 1b.4 Temuan S2a–S2d

| ID | Butir | Status | Dampak | Bukti / catatan |
|---|---|---|---|---|
| `S2-R-01` | Tagihan iuran non-kunjungan, pembayaran penuh, aktivasi setelah lunas | `CONFIRMED` (sisi CRM) | — | `CRM-DEC-019`, `045`; source `CRM-CAP-017`, `023` |
| `S2-R-02` | Ratifikasi owner billing atas A1–A7 | `MISSING` | `NON_BLOCKING_STANDARD` bagi desain CRM | `CRM-DECREQ-002` pertanyaan 1. CRM hanya bergantung pada port yang ia definisikan sendiri. Penolakan billing berarti perubahan di Billing yang tetap wajib memenuhi port |
| `S2-R-03` | Membership batal walau sudah ada dana, dan dana ditandai "Perlu Refund" | `CONFIRMED` | — | `CRM-DEC-040`, `046`, `CRM-ASM-001`. Dapat dijalankan di CRM tanpa perubahan Billing: tagihan tetap terbuka, tetapi tidak dapat dibayar karena membership tidak lagi Menunggu Pembayaran (`ValidatePayableAsync`) |
| `S2-R-04` | Pembatalan tagihan berdana di Billing dan refund lewat Finance | `MISSING` | **`BLOCKING`** (konsekuensi uang keluar, wewenang persetujuan) | `DEC-CRM-006` |
| `S2-R-05` | Transisi status CRM saat pembayaran dibalik, termasuk pemulihan setelah upgrade dan Terjadwal | `CONFIRMED` | — | `CRM-DEC-042`, `049`, `050` |
| `S2-R-06` | Billing mengirim kabar pembalikan secara aktif dan memperbarui batas bayar | `MISSING` | **`BLOCKING`** (kontrak integrasi lintas modul) | `DEC-CRM-007`. Kontrak penerima di CRM dapat dirancang lebih dulu, seperti J4 di revisi 1 |
| `S2-R-07` | Kasus tepi pembalikan: Terjadwal yang dibatalkan oleh upgrade, dan perpanjangan dilunasi ulang setelah periode lama berakhir | `CONFIRMED` (pass 5b) | — | `CRM-ASM-003`, `004` `approved`, dilengkapi `CRM-DEC-051`, `052`. `DEC-CRM-008` ditutup |
| `S2-R-08` | Surat penerimaan iuran ke Finance dan penerimaan resmi | `MISSING` | **`BLOCKING`** untuk S2d | `DEC-CRM-009` |
| `S2-R-09` | Pengakuan pendapatan iuran, akun dana "Perlu Refund", dan jurnal pembalikan | `MISSING` | **`BLOCKING`** untuk S2d | `DEC-CRM-010` (`CRM-OQ-011`) |
| `S2-R-10` | Perilaku source bertentangan dengan keputusan (`CRM-CONF-009` s.d. `011`) | `CONFLICT` antara implementasi dan requirement | Bukan pemblokir | Untuk pertanyaan "apa yang harus dibangun", keputusan owner yang berlaku. Conflict menjadi pekerjaan perbaikan, bukan keputusan terbuka |

### 1b.5 Decision Log pemblokir baru

| Decision ID | Pertanyaan | Slice terdampak | Pemilik | Status | Penutupan |
|---|---|---|---|---|---|
| `DEC-CRM-001` | (Sisa) Apakah owner billing meratifikasi tagihan iuran yang sudah dibangun? | S2a (keabsahan sisi billing) | Owner `billing-kasir` | `PARTIALLY_CLOSED`. Sisi CRM ditutup `CRM-DEC-045`. Bagian refund dipindah ke `DEC-CRM-006`, bagian akuntansi ke `DEC-CRM-010` | `CRM-DECREQ-002` pertanyaan 1 |
| `DEC-CRM-006` | Billing boleh membatalkan tagihan berdana dan menerbitkan kredit dapat-dikembalikan untuk iuran? Finance memproses refund-nya lewat refund pasien? Siapa penyetujunya? | S2b sisi Billing/Finance | Owner `billing-kasir`, Yasmin | `OPEN` | `CRM-DECREQ-002` pertanyaan 2–3; `CRM-DECREQ-003` pertanyaan 3 |
| `DEC-CRM-007` | Billing mengirim kabar pembalikan aktif ke CRM dan mengikuti batas bayar baru? | S2c sisi Billing | Owner `billing-kasir` | `OPEN` | `CRM-DECREQ-002` pertanyaan 4 |
| `DEC-CRM-008` | Konfirmasi `CRM-ASM-003` dan `CRM-ASM-004` | S2c, dua kasus tepi | Yoga Aji Pratama | **`CLOSED`** 2026-12-03 | `/grill-me` pass 5b: `CRM-ASM-003`, `004`, `CRM-DEC-051`, `052` |
| `DEC-CRM-009` | Surat penerimaan iuran dari Billing dan jenis penerimaan iuran di Finance | S2d | Owner `billing-kasir`, Yasmin | `OPEN` | `CRM-DECREQ-002` pertanyaan 5; `CRM-DECREQ-003` pertanyaan 1–2 |
| `DEC-CRM-010` | Pengakuan pendapatan iuran dan jurnalnya | S2d | Owner `accounting` dengan Finance | `OPEN` | `CRM-DECREQ-003` pertanyaan 4 |

### 1b.6 Apa yang boleh berjalan dan apa yang berhenti

**Boleh diteruskan ke `hospital-domain-architect`:**

- **S6** seluruhnya, dengan `S6-G-01` s.d. `05` dibawa sebagai usulan yang terlihat;
- **S2a** sisi CRM, yaitu port `IMembershipFeeChargePort` sebagai kontrak baca dan penerima kabar lunas;
- **S2b** sisi CRM, yaitu transisi Menunggu Pembayaran (berdana) → Batal dengan penanda dana;
- **S2c** sisi CRM, yaitu transisi pembalikan dan kontrak penerima kabar pembalikan, tanpa dua kasus `DEC-CRM-008`.

**Berhenti sampai keputusan ditutup:**

- pembatalan tagihan berdana dan refund di Billing/Finance (`DEC-CRM-006`);
- pengirim kabar pembalikan di Billing (`DEC-CRM-007`);
- dua kasus tepi pembalikan (`DEC-CRM-008`);
- seluruh S2d (`DEC-CRM-009`, `010`).

Langkah berikutnya: `hospital-domain-architect` untuk slice yang boleh berjalan.
`DEC-CRM-008` dapat ditutup kapan saja lewat `/grill-me` singkat. `DEC-CRM-006`, `007`, `009`,
dan `010` menunggu jawaban atas surat `CRM-DECREQ-002`/`003`.

### 1b.7 Pembaruan pass 5b (2026-12-03)

`DEC-CRM-008` **ditutup**. Owner mengonfirmasi `CRM-ASM-003` (perpanjangan Terjadwal yang dibatalkan
upgrade tetap batal saat upgrade dibalik) dan `CRM-ASM-004`, dilengkapi `CRM-DEC-052` (perpanjangan
yang dibalik, baik Terjadwal maupun sudah Aktif, kembali Menunggu Pembayaran 7 hari, dan periode
baru mulai tanggal lunas). `CRM-DEC-051` menambah aturan pendaftaran turunan yang ikut batal saat
pembayaran induknya dibalik. Butir `S2-R-07` kini `CONFIRMED`.

| Slice | Kesiapan setelah pass 5b |
|---|---|
| `S2c` sisi CRM | **`READY_FOR_DOMAIN_DESIGN`** penuh, termasuk dua kasus tepi |
| `S2c` sisi Billing | Tetap terblokir `DEC-CRM-007` |
| `S2b` sisi Billing/Finance, `S2d` | Tetap terblokir `DEC-CRM-006`, `009`, `010` |

Tidak ada keputusan pemblokir milik owner CRM yang tersisa. Sisa pemblokir seluruhnya milik owner
lain dan menunggu surat `CRM-DECREQ-002`/`003`.

## Revisi 2 (draft) — Perluasan Modul CRM, Pass 6 (2026-12-15)

| Field | Nilai |
|---|---|
| Modul | `crm-membership`, perluasan menjadi modul CRM 10 menu di bagian Perusahaan (`CRM-DEC-054`, `CRM-ASM-005`: revisi 2 di blueprint yang sama) |
| Masukan | `00-interview-decisions.md` pass 6, 6a, 6b (`CRM-DEC-054` s.d. `074`, `CRM-ASM-005` s.d. `007`, `AC-P6-01` s.d. `18`); `01-existing-capability-map.md` audit 2026-12-15 (`CRM-CAP-034` s.d. `061`, BE `120cceed`, FE `e822eaef3`); task ClickUp "Modul CRM" (bukti bisnis, bukan sumber teknis) |
| Baseline rujukan | `indonesia-hospital-domain-reference` **tidak dipanggil**. Usulan berstatus `PROPOSED` di bawah berasal dari agent dan regulasi yang sudah dirujuk keputusan owner (UU 27/2022, Permenkes 4/2018, PMK 11/2017, Permenpan RB 14/2017, Permenkes 1787/2010). Tidak ada usulan yang dinaikkan menjadi `CONFIRMED` |
| Status | `draft`. Penilaian, bukan keputusan |

### R2.1 Scope penilaian

Slice dinilai per menu dan dikelompokkan menurut gelombang `CRM-DEC-069`. Slice membership `S1`–`S6`
tidak dinilai ulang. Impact scan menyatakan tidak ada perubahan di luar roadmap revisi 1b (`CRM-CAP-034`).

| Slice | Kemampuan | Gelombang |
|---|---|---|
| `S7` | Pemindahan grup menu CRM ke Perusahaan dan penataan 10 menu | 1 |
| `S8` | Pengaduan Pasien: terima, tingkat, target waktu, terusan ke unit, jawaban unit, tutup, Diduga IKP | 1 |
| `S9` | Survei Kepuasan Pasien: kuesioner berversi, pemicu per kunjungan, pengisian lewat tautan email, QR/tablet, skor rendah | 1 |
| `S10` | Calon Pasien & Interaksi: data calon pasien, status, sumber, interaksi, tautan ke No. RM | 2 |
| `S11` | Profil & Hubungan Pasien: tampilan administratif, preferensi kontak, persetujuan promosi, label segmen, Perlu Pembaruan, Jangan dihubungi | 2 |
| `S12` | Pengingat (Follow Up): pemicu otomatis, pengingat manual, Periksa cara pulang, penutupan | 2 |
| `S13` | Program & Kampanye Kesehatan: susun, setujui, kirim (email + daftar kerja WA), peserta, hasil | 3 |
| `S14` | Dashboard CRM dan Laporan & Analisis CRM | 4 |

### R2.2 Temuan per dimensi

Kode: **C** = `CONFIRMED`, **P** = `PROPOSED`, **M** = `MISSING`, **–** = tidak berlaku secara material
(alasan di bawah tabel). Rujukan di sel adalah bukti utama.

| Dimensi | `S7` Menu | `S8` Pengaduan | `S9` Survei | `S10` Calon pasien | `S11` Profil | `S12` Pengingat | `S13` Kampanye | `S14` Dashboard/Laporan |
|---|---|---|---|---|---|---|---|---|
| 01 Tujuan | C `054`, `067` | C `054`, `059` | C `062` | C `058` | C `056` | C `063` | C `064` | C `066` |
| 02 Aktor | C `067` | C `060`, `068` | C `062` | C `058` | C `065` | C `063`; **P** pembagian tugas antarpetugas (G-07) | C `064` | C `066` |
| 03 Pemicu/prasyarat | C | C `068` (saluran) | C `071` | C `058`, `ASM-006` | C | C `063`, `072`, `073` | C `064` | C |
| 04 Alur utama | C `067` | C `060` | C `062`, `070`, `071`; **M** cara QR/tablet mengenali kunjungan (G-02) | C `058` | C | C `063` | C `064`, `070` | C `066` |
| 05 Alternatif/exception | C tautan lama `067` | C kembali ke unit, anonim, IKP; **M** buka ulang setelah ditutup (G-01); **P** salah unit dan duplikat (G-04) | C sekali isi, IGD lanjut RI, meninggal `071`, `072`; **P** tautan kedaluwarsa (G-05) | **P** calon pasien ganda (G-08) | C `072` | C `072`, `073` | C cabut persetujuan, ditolak, batal `064`, `070` | – |
| 06 Data minimum | – | C pelapor, saluran, tingkat `059`, `068`; **P** daftar kategori (G-06) | C IKM + NPS `062` | **P** isian minimum (G-08) | C `056`, `065` | C `063` | C `064` | C `056` |
| 07 Aturan bisnis/validation | C | C `059`, `060`, `061` | C `062`, `071`, `ASM-007` | C `058` | C `057`, `065` | C | C `057`, `064`, `070` | C `056`, `066` |
| 08 Status | – | C alur `060`; **M** status sesudah Selesai (G-01) | C | C `ASM-006` | C | C `063` | C `064` | – |
| 09 Peran/authorization | C `067` | C `060`, `074`; **P** penerima eskalasi Merah dan Terlambat (G-03) | C `062` | C `058` | C `065` | C | C `064` | C `066` |
| 10 Dependency antarmodul | C `CAP-036` | C `CAP-055`, `056`, `051` | C `CAP-048`, `049`, `053` | C `CAP-047` | C `CAP-045`, `046` | C `CAP-049`, `050`, `058` | C `CAP-052` | C `CAP-061` |
| 11 Integrasi | – | C notifikasi in-app `074` | C email SMTP `070` | – | – | – | C email + WA manual `070` | C Excel `CAP-059` |
| 12 Hasil akhir | C | C tutup `060`, `068` | C jawaban + pengingat skor rendah | C *Menjadi Pasien* | C | C Selesai/Dibatalkan | C Selesai + hasil | C |
| 13 Batal/koreksi | C | C ubah tingkat `059`; **M** buka ulang (G-01); **P** koreksi isi (G-04) | – | C Tidak Berminat | C cabut persetujuan `057` | C `063` | C Ditolak/Dibatalkan `064` | – |
| 14 Audit/histori | C | C `059`, `061` | C versi kuesioner `062` | **P** riwayat status (G-08) | C `057`, `072` | C `063` | C `070` | C unduh `066` |
| 15 Notifikasi | – | C `059`, `061`, `074` | – | – | – | – | C ke penyetuju (`064`); **P** cara pemberitahuan (G-03) | – |
| 16 Billing | – | – | – | – | – | – | – | – |
| 17 Keselamatan klinis | – | C `056`, `061`, `074` | C `072` | – | C `056` | C `072`, `073` | C `072` | C `056` |
| 18 Pelaporan/traceability | C | C ketepatan waktu `059` | C IKM per unit `062`; **P** rumus IKM (G-09) | C konversi `058` | – | – | C hasil kampanye | **P** daftar laporan (G-10) |
| Lintas slice: data pribadi | – | – | – | **M** permintaan hapus/tarik data (G-11) | **M** idem (G-11) | – | – | – |

**Dimensi yang tidak berlaku, beserta alasannya:**
- **16 Billing** tidak berlaku di semua slice. Kampanye hanya merujuk paket dan tarif (`CRM-DEC-054`), dan iuran membership tetap di revisi 1b.
- **11 Integrasi** tidak berlaku di `S10`–`S12`. Pengingat dikerjakan petugas, dan sumber datanya modul internal (dimensi 10).
- **15 Notifikasi** tidak berlaku di `S9`–`S12`. Pengingat sendiri adalah daftar kerja, bukan pemberitahuan ke pihak lain.
- **17 Keselamatan klinis** tidak berlaku di `S7` dan `S10`. Calon pasien belum menerima layanan.

### R2.3 Gap material dan dampaknya

| Gap | Slice | Status | Dampak | Uraian | Usulan (bukan keputusan) |
|---|---|---|---|---|---|
| `G-01` | `S8` | `MISSING` | `BLOCKING` → `DEC-CRM-011` | Apa yang terjadi bila pelapor tidak puas atau masalah terulang **sesudah** pengaduan ditutup? Jawabannya menentukan apakah status Selesai bersifat akhir, dan bagaimana ketepatan waktu dihitung | Lihat `DEC-CRM-011` |
| `G-02` | `S9` | `MISSING` | `BLOCKING` → `DEC-CRM-012` | Survei lewat QR/tablet wajib tertaut ke satu kunjungan dan hanya sekali diisi (`CRM-DEC-062`). QR yang ditempel di dinding unit tidak tahu kunjungan mana yang dinilai | Lihat `DEC-CRM-012` |
| `G-11` | `S10`, `S11` | `MISSING` | `BLOCKING` → `DEC-CRM-013` | UU 27/2022 memberi hak kepada orang untuk meminta datanya dihapus atau berhenti diproses. Belum diputuskan perlakuannya untuk data milik CRM (calon pasien, interaksi, preferensi, label) | Lihat `DEC-CRM-013` |
| `G-03` | `S8`, `S13` | `PROPOSED` | `NON_BLOCKING_STANDARD` | "Atasan penanggung jawab" (Terlambat) dan "manajemen" (eskalasi Merah) belum disebut orangnya | Penerima ditentukan lewat izin khusus di Role Access, sama seperti penerima IKP (`CRM-DEC-074`), dengan pengaman bila tidak ada pemegang izin. Pemberitahuan ke penyetuju kampanye juga dalam aplikasi |
| `G-04` | `S8` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Salah meneruskan unit, pengaduan ganda, dan koreksi isi | Petugas CRM boleh mengalihkan unit dengan alasan selama unit belum menjawab; target waktu tidak direset. Pengaduan ganda ditautkan ke pengaduan induk lalu ditutup sebagai duplikat. Isi boleh dikoreksi dengan riwayat versi |
| `G-05` | `S9` | `PROPOSED` | `CONFIGURABLE_DEFAULT` | Masa berlaku tautan survei dan jeda kirim setelah kunjungan selesai | Tautan berlaku 7 hari. Dikirim paling cepat 1 jam setelah selesai, pada pukul 08.00–20.00 WIB |
| `G-06` | `S8` | `PROPOSED` | `CONFIGURABLE_DEFAULT` | Daftar kategori pengaduan | Master kategori yang dapat diubah, misalnya pelayanan petugas, waktu tunggu, fasilitas/kebersihan, biaya/tagihan, informasi, keselamatan, lainnya |
| `G-07` | `S12` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Siapa yang mengerjakan pengingat otomatis | Masuk antrean bersama petugas CRM. Petugas mengambil tugas, lalu nama pengambil tercatat. Kepala CRM dapat memindahkan tugas |
| `G-08` | `S10` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Isian minimum calon pasien dan calon pasien ganda | Wajib: nama, satu kontak, sumber. Opsional: layanan yang diminati dan catatan. Nomor yang sudah dipakai calon pasien lain memunculkan peringatan, bukan penolakan. Perubahan status tercatat riwayatnya |
| `G-09` | `S9` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Rumus nilai IKM | Mengikuti Permenpan RB 14/2017: rata-rata tertimbang 9 unsur dikali 25, dengan kategori mutu A–D |
| `G-10` | `S14` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Daftar laporan wajib | Pengaduan per tingkat/unit/kategori beserta ketepatan waktu; IKM dan NPS per unit/periode; konversi calon pasien per sumber; hasil kampanye (terkirim, peserta, calon pasien baru, konversi); membership aktif/baru/perpanjangan/habis; penyelesaian pengingat. Daftar dapat bertambah tanpa mengubah model |

### R2.4 Decision Log pemblokir baru

#### `DEC-CRM-011` — Pengaduan yang sudah ditutup

| Field | Isi |
|---|---|
| Pertanyaan | Bila pelapor menyatakan belum puas, atau masalah yang sama terulang setelah pengaduan ditutup, apakah pengaduan lama dibuka ulang atau dibuat pengaduan baru yang ditautkan? |
| Kemampuan terdampak | `S8` siklus hidup pengaduan, laporan ketepatan waktu (`AC-P6-05`, `06`) |
| Bukti saat ini | `CRM-DEC-060` menetapkan penutupan oleh petugas CRM, tetapi tidak mengatur kejadian sesudah ditutup |
| Usulan baseline | Status Selesai bersifat akhir. Keluhan lanjutan dicatat sebagai pengaduan baru yang ditautkan ke pengaduan lama, dengan target waktu sendiri. Contoh: pengaduan "AC kamar rusak" ditutup 14 Des, lalu pasien mengeluh lagi 16 Des. Dibuat pengaduan baru yang menunjuk ke pengaduan 14 Des |
| Dampak | Siklus hidup, perhitungan ketepatan waktu, dan laporan |
| Pemilik | Yoga Aji Pratama |
| Status | `OPEN` |
| Dampak domain | Siklus hidup `S8` terblokir. Penerimaan, tingkat, dan penerusan ke unit tidak berubah apa pun jawabannya |

#### `DEC-CRM-012` — Survei lewat QR/tablet mengenali kunjungan

| Field | Isi |
|---|---|
| Pertanyaan | Bagaimana survei yang diisi lewat QR atau tablet di unit diikat ke satu kunjungan, sesuai `CRM-DEC-062` (tertaut kunjungan, sekali isi)? |
| Kemampuan terdampak | `S9` jalur QR/tablet. Ini satu-satunya jalur bagi pasien tanpa email sampai gerbang WA ada (`CRM-DEC-070`) |
| Bukti saat ini | Pola tautan bertoken per orang sudah ada (`CRM-CAP-053`). Belum ada cetakan yang memuat kode per kunjungan |
| Usulan baseline | (a) QR unik per kunjungan dicetak di bukti yang diterima pasien di akhir layanan, misalnya kuitansi kasir atau lembar pulang. Butuh titik sentuh ke modul pencetak (`billing-kasir` atau `rawat-inap`). (b) Di tablet, petugas memilih kunjungan pasien lalu menyerahkan tablet kepada pasien. (c) QR umum di dinding sebagai survei tak tertaut. Opsi (c) bertentangan dengan `CRM-DEC-062`, sehingga hanya sah bila keputusan itu diubah |
| Dampak | Integrasi dengan modul pencetak, integritas data (satu jawaban per kunjungan), dan cakupan survei |
| Pemilik | Yoga Aji Pratama; owner modul pencetak bila opsi (a) |
| Status | `OPEN` |
| Dampak domain | Jalur QR/tablet `S9` terblokir. Kuesioner berversi, pemicu, tautan email, dan pengingat skor rendah tidak bergantung pada keputusan ini |

#### `DEC-CRM-013` — Permintaan hapus atau berhenti diproses atas data pribadi di CRM

| Field | Isi |
|---|---|
| Pertanyaan | Bila calon pasien atau pasien meminta datanya dihapus atau tidak diproses lagi (UU 27/2022), apa yang dilakukan pada data milik CRM? |
| Kemampuan terdampak | `S10`, `S11`; dampak tidak langsung ke `S13` (peserta kampanye) dan `S14` (angka laporan) |
| Bukti saat ini | `CRM-DEC-057` hanya mengatur pencabutan persetujuan promosi. `CRM-DEC-072` (Jangan dihubungi) menghentikan pesan, tetapi tidak menghapus data. Rekam medis berada di luar CRM dan tunduk pada aturan retensi rekam medis |
| Usulan baseline | Calon pasien yang belum menjadi pasien: identitas dan kontak dianonimkan (diganti "Data dihapus atas permintaan"), sementara angka statistik tetap terhitung. Pasien: tanda Jangan dihubungi dipasang permanen, dan preferensi, label, serta isi interaksi milik CRM dianonimkan. Pengaduan tidak dianonimkan karena menjadi bukti penanganan dan akreditasi. Permintaan dicatat beserta waktu, petugas, dan dasar permintaannya. Contoh: Budi (calon pasien dari pameran) meminta datanya dihapus 20 Des. Namanya berubah menjadi "Data dihapus", nomornya kosong, dan angka "calon pasien dari pameran: 35" tidak berubah |
| Dampak | Model data (penanda anonim), integritas laporan, kepatuhan hukum |
| Pemilik | Yoga Aji Pratama; konfirmasi kebijakan privasi RS bila ada pejabat perlindungan data |
| Status | `OPEN` |
| Dampak domain | Penanganan permintaan hapus di `S10`/`S11` terblokir. Fungsi inti calon pasien dan profil tetap dapat dirancang, asalkan model menyisakan tempat untuk anonimisasi |

### R2.5 Kesiapan per slice

| Slice | Kesiapan | Catatan |
|---|---|---|
| `S7` Menu | `READY_FOR_DOMAIN_DESIGN` | Tanpa gap |
| `S8` Pengaduan | `BUSINESS_DECISION_REQUIRED` | `DEC-CRM-011`. `G-03`, `G-04`, `G-06` cukup sebagai usulan standar dan konfigurasi |
| `S9` Survei | `PARTIALLY_READY` | Boleh: kuesioner, pemicu, tautan email, skor rendah, laporan IKM. Berhenti: jalur QR/tablet (`DEC-CRM-012`) |
| `S10` Calon pasien | `PARTIALLY_READY` | Boleh: data, status, interaksi, tautan No. RM. Berhenti: penanganan permintaan hapus (`DEC-CRM-013`) |
| `S11` Profil | `PARTIALLY_READY` | Boleh: tampilan administratif, preferensi, persetujuan promosi, Perlu Pembaruan, Jangan dihubungi. Berhenti: penanganan permintaan hapus (`DEC-CRM-013`) |
| `S12` Pengingat | `READY_FOR_DOMAIN_DESIGN` | `G-07` sebagai usulan standar |
| `S13` Kampanye | `READY_FOR_DOMAIN_DESIGN` | Bergantung pada data persetujuan dari `S11` (sudah boleh). Dampak tidak langsung `DEC-CRM-013` tidak mengubah alur kampanye |
| `S14` Dashboard/Laporan | `READY_FOR_DOMAIN_DESIGN` | `G-10` daftar laporan sebagai usulan standar yang perlu dikonfirmasi owner saat review desain |

**Kesiapan keseluruhan pass 6: `PARTIALLY_READY`.** Tiga keputusan owner (`DEC-CRM-011`, `012`, `013`)
menahan bagian kecil dari `S8`, `S9`, `S10`, dan `S11`.

### R2.6 Apa yang boleh berjalan dan apa yang berhenti

**Boleh ke `hospital-domain-architect` sekarang:** `S7`, `S12`, `S13`, `S14`, beserta bagian yang
disebut "boleh" pada `S9`, `S10`, `S11`. Usulan `G-03` s.d. `G-10` dibawa sebagai `PROPOSED`, bukan
kebijakan terkonfirmasi.

**Berhenti sampai diputuskan owner:**
- seluruh siklus hidup `S8` (`DEC-CRM-011`);
- jalur QR/tablet `S9` (`DEC-CRM-012`);
- penanganan permintaan hapus `S10`/`S11` (`DEC-CRM-013`).

Karena `S8` termasuk gelombang 1, arsitektur domain sebaiknya menunggu `DEC-CRM-011` agar gelombang 1
dirancang utuh. Ketiga keputusan dapat ditutup dalam satu sesi `grill-me` singkat.

**Prasyarat implementasi (bukan blocker desain):** `CRM-OQ-016` (registry prefix), `CRM-OQ-019`
(penyetuju kampanye), dan `CRM-OQ-021` (penerima IKP).

### R2.7 Langkah berikutnya

1. `grill-me` closure untuk `DEC-CRM-011`, `012`, `013`. Bila dipilih, sekaligus konfirmasi usulan
   `G-03` s.d. `G-10`.
2. `hospital-domain-architect` untuk `S7`–`S14` setelah butir 1.
3. `design-business-module` untuk blueprint revisi 2.

### R2.8 Pembaruan closure pass 6d (2026-12-15)

`DEC-CRM-011`, `012`, dan `013` ditutup Yoga Aji Pratama lewat `CRM-DEC-075`, `076`, dan `077`
(`00-interview-decisions.md`). Kesiapan diperbarui:

| Slice | Kesiapan sebelumnya | Kesiapan sekarang |
|---|---|---|
| `S8` Pengaduan | `BUSINESS_DECISION_REQUIRED` | `READY_FOR_DOMAIN_DESIGN` (`CRM-DEC-075`) |
| `S9` Survei | `PARTIALLY_READY` | `READY_FOR_DOMAIN_DESIGN` (`CRM-DEC-076`; QR cetak per kunjungan menjadi amendment ke `billing-kasir` dan `rawat-inap`, tidak memblokir) |
| `S10` Calon pasien | `PARTIALLY_READY` | `READY_FOR_DOMAIN_DESIGN` (`CRM-DEC-077`) |
| `S11` Profil | `PARTIALLY_READY` | `READY_FOR_DOMAIN_DESIGN` (`CRM-DEC-077`) |
| `S7`, `S12`, `S13`, `S14` | `READY_FOR_DOMAIN_DESIGN` | Tidak berubah |

**Kesiapan keseluruhan pass 6: `READY_FOR_DOMAIN_DESIGN`** untuk `S7`–`S14`. Usulan `G-03` s.d. `G-10`
**tetap `PROPOSED`**. Usulan itu dibawa ke arsitektur domain sebagai usulan standar atau bawaan yang dapat
dikonfigurasi, dan wajib terlihat jelas saat review desain agar dapat dikonfirmasi atau diubah owner.
Prasyarat implementasi (`CRM-OQ-016`, `019`, `021`) tidak berubah.

Langkah berikutnya: `hospital-domain-architect` untuk `S7`–`S14`, lalu `design-business-module` untuk
blueprint revisi 2.
