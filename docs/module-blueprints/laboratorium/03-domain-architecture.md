# Laboratorium — Arsitektur Domain Rumah Sakit

## A. Identitas Arsitektur

| Field | Value |
|---|---|
| Blueprint ID | `laboratorium` |
| Architecture ID | `LAB-DA-001` |
| Revision | `17` — 2026-12-16, pembukuan saja: usulan `ARCH-GAP-LAB-37`/`38`/`39`/`42`/`43` disetujui pemilik modul bersama `02-backend-architecture.md` 38.10 (catatan di A13, tanpa perubahan model). `16` — bagian **A13**, 2026-12-16: `S6-1` koreksi ganti nilai sesudah rilis; aggregate baru `AGG-LAB-06` Pengajuan Koreksi Hasil; Versi Hasil anggota `AGG-LAB-01`; `LAB-DC-100`..`105`; `INV-102`..`INV-116`; `INT-08` diperluas. Sebelumnya `15` — bagian **A12**, 2026-12-10: `S5` nilai kritis dan pelaporannya; aggregate baru `AGG-LAB-05` Kejadian Kritis; `LAB-DC-088`..`099`; `INV-89`..`INV-101`; `INT-12`, `INT-13`. Sebelumnya `14` — bagian **A11**, 2026-12-10: `S4e` validasi dan rilis Patologi Anatomi; `LAB-DC-084`..`087`; `INV-82`..`INV-88`; nol aksi izin baru. Sebelumnya `13` — bagian **A10**, 2026-11-27: `S17-1` penyerahan hasil kepada pasien; aggregate baru `AGG-LAB-04` Dokumen Hasil untuk Pasien (`LAB-DC-071`..`083`); `INV-70`..`INV-81`; nol status baru pada pesanan/pemeriksaan. Sebelumnya `12` — bagian **A9**, 2026-11-25: `S20-1` penjadwalan ulang pemeriksaan; `AGG-LAB-01` diperluas (`LAB-DC-066`..`069`), rujukan baca pertama ke `BC-MCU` (`LAB-DC-070`); `INV-61`..`INV-69`; nol status baru. Sebelumnya `11` — bagian **A8**, 2026-10-20: `S16b-1` Laporan Pembatalan dan `S16b-2` Statistik Pesanan; hubungan baca pertama laporan ke `BC-REG`; `INV-58`..`INV-60`. Sebelumnya `10` — bagian **A7**, 2026-09-25: `S16a` tiga laporan operasional; `INV-54` dibukukan. Sebelumnya `9` — bagian **A6**, 2026-09-25: `S4d-1` validasi dan rilis Mikrobiologi. Sebelumnya `8` — bagian **A5**, 2026-09-24: `S4` validasi dan rilis Patologi Klinik |
| Status | `draft` |
| **Kesiapan arsitektur** | **Revision 16: `S6-1` ditambahkan `DOMAIN_ARCHITECTURE_READY` — satu aggregate baru, lima belas invariant, nol gap memblokir desain; go-live tertahan `RM-DEC` (`LAB-COORD-027`), `LAB-SIGN-002` bagi PK/MB, `LAB-OPEN-061`, dan `LAB-COORD-026`. Lihat A13.14.** **Revision 15: `S5` ditambahkan `DOMAIN_ARCHITECTURE_READY` — satu aggregate baru, tiga belas invariant, nol gap memblokir; go-live tertahan isi klinis dan `LAB-COORD-026`. Lihat A12.14.** **Revision 13: `S17-1` ditambahkan `DOMAIN_ARCHITECTURE_READY` — satu aggregate baru, dua belas invariant `INV-70`..`INV-81`, nol gap memblokir; `S17-2` tidak dirancang. Lihat A10.15.** **Revision 12: `S20-1` ditambahkan `DOMAIN_ARCHITECTURE_READY` — nol status baru, sembilan invariant `INV-61`..`INV-69`, nol gap memblokir. Lihat A9.15.** **Revision 11: `S16b-1` dan `S16b-2` ditambahkan `DOMAIN_ARCHITECTURE_READY` — nol konsep tersimpan, tiga invariant `INV-58`..`INV-60`, nol gap memblokir. Lihat A8.14.** **Revision 10: `S16a` ditambahkan `DOMAIN_ARCHITECTURE_READY` — nol konsep tersimpan, tiga invariant arti `INV-55`..`INV-57`, nol gap memblokir. Lihat A7.14.** **Revision 9: `S4d-1` ditambahkan `DOMAIN_ARCHITECTURE_READY` untuk desain saja; `S4d-2` dan `S4e` tidak dirancang (`DEC-LAB-020`, `DEC-LAB-021`). Lihat A6.14.** **Revision 8: `S4` ditambahkan `DOMAIN_ARCHITECTURE_READY` untuk desain saja — pemakaian nyatanya tertahan `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016`. Lihat A5.14.** Sebelumnya: **`DOMAIN_ARCHITECTURE_READY`** — **12 slice siap.** `S4c` **dirancang ulang revision 7** sesudah bukti `LAB-EVD-003`; bentuk lamanya pada A3 dicabut, bentuk barunya pada **A4**. Jumlah slice tidak berubah; yang berubah isinya. **12 slice siap.** Sepuluh slice revision 2-4 tetap `READY`; revision 5 menambahkan `S4b` dan `S4c` ke dalam scope, dan revision 6 menaikkan `S4b` menjadi `READY` sesudah `LAB-DEC-084` menutup `DEC-LAB-015`. **Satu bagian dikecualikan, bukan satu slice:** gambar hasil Patologi Anatomi menunggu `DEC-LAB-016`. Lihat A3.16 |
| Scope yang dinilai | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11` (rev 2); `S13a`, `S13b`, `S14`, `S15` (rev 3); **`S4b` dan `S4c` (rev 5-6)**; **`S4` (rev 8)**; **`S4d-1` (rev 9)**; **`S16a` (rev 10)**; **`S16b-1`, `S16b-2` (rev 11)**; **`S20-1` (rev 12)**; **`S17-1` (rev 13)**; **`S4e` (rev 14)**; **`S5` (rev 15)**; **`S6-1` (rev 16)** |
| Kesiapan requirement | `PARTIALLY_READY` dari `LAB-RCG-001` revision 4; seluruh slice dikirim sebagai slice siap yang berdiri sendiri |
| Product/domain owner | Yoga Aji Pratama (`yogaaji452@gmail.com`) |
| Backend SHA | `c87d9c0` |
| Frontend SHA | `688daff90` |
| Rujukan bukti | `00-interview-decisions.md` rev 14; `01-existing-capability-map.md` rev 1; `02-requirement-completeness-assessment.md` rev 2 |
| Baseline rujukan | **Tidak dipakai.** `indonesia-hospital-domain-reference` tidak dipanggil pada sesi ini |
| Sifat | **Read-only** terhadap repository aplikasi |

### Decision ID yang mengikat scope ini

| Decision ID | Isi ringkas | Slice |
|---|---|---|
| `LAB-DEC-013` | Cito ditandai dokter pemesan, batas waktu per jenis pemeriksaan, ada daftar pantau keterlambatan | `S1a`, `S7` |
| `LAB-DEC-009` | Melayani Rawat Jalan, Rawat Inap, dan IGD sekaligus | `S1a` |
| `LAB-INH-002` | Alur sampel `Planned → Collected → Received → Accepted` beserta pengecualiannya | `S2` |
| `LAB-INH-005` | Satu pesanan boleh punya banyak sampel; ambil ulang membuat identitas baru dan menyimpan tautan sebabnya | `S2` |
| `LAB-INH-008` | Sampel sampai di lab tidak sama dengan sampel dinyatakan layak | `S2` |
| `LAB-INH-009` sampai `LAB-INH-012` | Titik kelayakan tagih, Laboratorium hanya mengirim fakta, tanpa wewenang finansial | `S10` |
| `LAB-DEC-006`, `LAB-DEC-018` | Tabel batas nilai milik Laboratorium, menunjuk ke jenis pemeriksaan, banyak baris per pemeriksaan | `S3` |
| `LAB-DEC-021` | Hasil punya dua bentuk: angka dan pilihan terbatas | `S3` |
| `LAB-DEC-023` | Batas normal bebas; batas kritis memerlukan persetujuan klinis; semua perubahan berriwayat | `S3` |
| `LAB-DEC-019` | Alasan penolakan dikelola kepala instalasi, kecuali dua kolom yang terkunci | `S11` |

### Decision ID yang belum selesai dan tidak menyentuh scope ini

`LAB-SIGN-001`, `LAB-AMD-001`, `LAB-COORD-001`, `LAB-COORD-002`. Keempatnya mengikat slice
`S1b`, `S4`, `S5`, `S6`, `S8`, dan `S9` yang **tidak** dirancang di dokumen ini.

> **Cara membaca dokumen ini.**
> Dokumen ini menetapkan **makna bisnis** — konsep apa yang ada di laboratorium, siapa
> pemiliknya, bagaimana perjalanannya, dan aturan apa yang tidak boleh dilanggar. Ia **bukan**
> rancangan tabel, bukan rancangan endpoint, dan bukan rancangan layar. Ketiganya baru
> ditentukan pada tahap berikutnya.
>
> Sebuah konsep di sini tidak otomatis menjadi satu tabel database.

---

## A2. Perluasan Revision 3 — Slice `S13`, `S14`, `S15`

| Field | Value |
|---|---|
| Revision | `4` |
| Scope tambahan | `S13a`, `S13b`, `S14`, `S15` |
| Kesiapan requirement | `LAB-RCG-001` rev 4 — ketiganya `READY_FOR_DOMAIN_DESIGN`, `S14` hanya bagian penyajian |
| Decision ID yang mengikat | `LAB-DEC-025`, `LAB-DEC-028`, `LAB-DEC-029`, `LAB-DEC-032`, `LAB-DEC-033` |
| Kesiapan arsitektur bagian ini | **`DOMAIN_ARCHITECTURE_PARTIAL`** — `S13a`, `S14`, `S15` siap; `S13b` terblokir |

`S13` dipecah menjadi dua karena keduanya punya kebutuhan data yang berbeda:

| Slice | Isi |
|---|---|
| `S13a` | Pendaftaran **pasien datang langsung** yang tidak membawa rujukan |
| `S13b` | Pendaftaran **pasien rujukan luar** yang membawa surat rujukan dari dokter atau institusi lain |

---

### A2.1 Bahasa yang ditambahkan

| Istilah | Makna bisnis tunggal |
|---|---|
| **Pasien Datang Langsung** | Pasien yang datang sendiri ke laboratorium tanpa melewati loket pendaftaran dan tanpa membawa rujukan |
| **Pasien Rujukan Luar** | Pasien yang dikirim dokter atau institusi di luar rumah sakit ini, membawa surat rujukan |
| **Sumber Rujukan** | Dokter atau institusi yang mengirim pasien, beserta kontaknya |
| **Katalog Pemeriksaan Laboratorium** | Daftar jenis pemeriksaan yang dapat dipesan, disaring dari katalog tindakan rumah sakit |
| **Harga Berlaku** | Harga sebuah pemeriksaan pada tanggal kejadian, menurut unit layanan dan kelas pasien |
| **Cakupan Penjamin** | Keterangan apakah sebuah pemeriksaan ditanggung penjamin pasien, dan dengan harga kontrak berapa |
| **Daftar Pantau per Disiplin** | Susunan pesanan yang disaring menurut disiplin: Patologi Klinik, Patologi Anatomi, atau Mikrobiologi |

**Perbedaan makna yang wajib dipertahankan:**

| Pasangan | Kenapa tidak boleh disatukan |
|---|---|
| **Harga Berlaku** vs **Cakupan Penjamin** | Yang pertama harga rumah sakit, yang kedua harga kontrak dengan penjamin. Keduanya dapat berbeda, dan yang menentukan tagihan tetap Billing |
| **Pasien Datang Langsung** vs **Pasien Rujukan Luar** | Yang pertama tidak membawa dokumen apa pun; yang kedua membawa surat rujukan yang perlu disimpan dan ditelusuri |

---

### A2.2 Hubungan antarcontext yang berubah

| Dari | Ke | Sebelum | Sesudah |
|---|---|---|---|
| `BC-LAB` | `BC-REG` | Hanya membaca kunjungan | **Membaca dan meminta pembuatan** kunjungan (`LAB-DEC-032`) |
| `BC-LAB` | `BC-MD` | Membaca jenis pemeriksaan dan tarif | Ditambah membaca **cakupan penjamin** |

**Yang tidak berubah.** `BC-REG` tetap **pemilik** kunjungan, dan `BC-MD` tetap **pemilik**
katalog serta tarif. `BC-LAB` tidak menulis satu baris pun ke tabel milik keduanya.

---

### A2.3 Konsep domain yang ditambahkan

| ID | Nama bisnis | Klasifikasi | Pemilik | Ownership | Bukti |
|---|---|---|---|---|---|
| `LAB-DC-030` | Permintaan Pembuatan Kunjungan | `EXTERNAL_CONTRACT` | `BC-REG` melaksanakan, `BC-LAB` meminta | `Existing` — memakai kemampuan yang sudah ada | `EncounterRegistrationSource.WalkIn`, `TrxPatientEncounter.IsWalkIn`, `PatientEncounterController@c87d9c0` |
| `LAB-DC-031` | Sumber Rujukan — instansi dan dokter perujuk | `REFERENCE_DATA` | `BC-MD` Data Induk | `New` di `BC-MD`, dirujuk `BC-LAB` (`LAB-DEC-035`) | Belum ada di `c87d9c0`; kunjungan hanya punya `IsReferral` dan `ReferralNumber` |
| `LAB-DC-032` | Katalog Pemeriksaan Laboratorium | `ADAPTER/VIEW` | `BC-MD` pemilik, `BC-LAB` menyajikan | `Adapter/View` | `MstProcedure.IsLaboratory@c87d9c0` |
| `LAB-DC-033` | Harga Berlaku | `ADAPTER/VIEW` | `BC-MD` pemilik, `BC-LAB` menyajikan | `Adapter/View` | `MstTariff@c87d9c0` beserta `EffectiveStartDate` dan `EffectiveEndDate` |
| `LAB-DC-034` | Cakupan Penjamin | `ADAPTER/VIEW` | `BC-MD` pemilik, `BC-LAB` menyajikan | `Adapter/View` | `MstInsuranceTariff@c87d9c0` |
| `LAB-DC-035` | Daftar Pantau per Disiplin | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` | Diturunkan dari `LabOrder.Discipline` |

**Temuan pokok bagian ini.** Dari enam konsep yang ditambahkan, **lima tidak memerlukan satu
pun tabel baru**. Empat berupa penyajian data milik modul lain, satu berupa kontrak pemanggilan.
Hanya `LAB-DC-031` yang berpotensi memerlukan tempat penyimpanan baru, dan justru itulah yang
belum diputuskan.

#### Kenapa katalog, harga, dan cakupan tidak menjadi entity baru

| Yang dibutuhkan layar pemesanan | Sudah tersedia di | Perlu tabel baru? |
|---|---|---|
| Daftar pemeriksaan yang dapat dipesan | `MstProcedure` dengan penanda `IsLaboratory` | **Tidak** |
| Harga satuan pada tanggal kejadian | `MstTariff` dengan `ProcedureId`, `ServiceUnitId`, `PatientClassId`, dan masa berlaku | **Tidak** |
| Apakah ditanggung penjamin | `MstInsuranceTariff` dengan `InsuranceProviderId`, `TariffId`, `ContractPrice`, `IsUsingContractPrice`, `BenefitPlanCode` | **Tidak** |
| Penanda bawaan tercakup atau tidak | `MstProcedure.IsCoveredByInsuranceDefault` | **Tidak** |

Menurut `LAB-DEC-033`, seluruhnya disajikan **baca saja** oleh Laboratorium.

---

### A2.4 Model aggregate

Bagian ini **tidak menambah aggregate baru**. Alasannya jelas: tidak ada invariant baru yang
perlu dilindungi batas konsistensi milik Laboratorium.

| Kemampuan | Aggregate yang melindunginya |
|---|---|
| Pendaftaran pasien datang langsung | `AGG-REG-*` milik Registrasi. Laboratorium hanya meminta |
| Katalog, harga, cakupan | Aggregate data induk milik `BC-MD`. Laboratorium hanya membaca |
| Daftar pantau per disiplin | Tidak ada — seluruhnya diturunkan dari `AGG-LAB-01` |

**Invariant yang ditambahkan pada `AGG-LAB-01`:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-21` | Sebuah pesanan wajib memiliki tepat satu disiplin, dan disiplin itu tidak berubah setelah pesanan dibuat | `LAB-DEC-025` |
| `INV-22` | Jenis pemeriksaan pada sebuah pesanan wajib sesuai disiplin pesanan itu | `LAB-DEC-025` |
| `INV-23` | Laboratorium tidak boleh menulis ke tabel kunjungan, pasien, katalog, tarif, maupun cakupan penjamin | `LAB-DEC-032`, `LAB-DEC-033` |

**Contoh `INV-22`:** pesanan berdisiplin Mikrobiologi tidak boleh memuat pemeriksaan
Hemoglobin, karena Hemoglobin adalah pemeriksaan Patologi Klinik. Bagaimana penanda disiplin
melekat pada jenis pemeriksaan **belum diputuskan** — `MstProcedure` hanya punya penanda
`IsLaboratory` tanpa pembeda disiplin. Dicatat sebagai `DEC-LAB-010`.

---

### A2.5 Lifecycle yang ditambahkan

Bagian ini **tidak menambah lifecycle baru** bagi Laboratorium.

| Kemampuan | Lifecycle-nya milik siapa |
|---|---|
| Pendaftaran pasien datang langsung | Kunjungan mengikuti lifecycle milik Registrasi |
| Katalog, harga, cakupan | Data induk; lifecycle-nya aktif atau nonaktif, milik `BC-MD` |
| Daftar pantau per disiplin | Tidak punya lifecycle; ia adalah tampilan atas keadaan terkini |

---

### A2.6 Tanggung jawab authorization yang ditambahkan

| Kemampuan | Boleh melakukan | Tidak boleh |
|---|---|---|
| Mendaftarkan pasien datang langsung dari layar Laboratorium | Mengisi identitas dan menyimpan, yang memicu permintaan ke Registrasi | Mengubah kunjungan yang sudah ada, atau menutupnya |
| Melihat katalog, harga, dan cakupan | Membaca dan menyaring | Mengubah apa pun |
| Melihat daftar pantau per disiplin | Membaca dan menyaring | — |

**Yang tetap milik Registrasi.** Apakah petugas laboratorium berhak membuat kunjungan adalah
kebijakan milik Registrasi, bukan Laboratorium. Bila Registrasi menolak permintaan karena
kewenangan, Laboratorium **menampilkan penolakan itu apa adanya** dan tidak mencari jalan lain.

---

### A2.7 Audit yang ditambahkan

| Kejadian | Dicatat di mana |
|---|---|
| Permintaan pembuatan kunjungan dari Laboratorium | Jejak audit **milik Registrasi**, dengan sumber pendaftaran bernilai datang langsung |
| Pesanan yang lahir dari kunjungan itu | `TrxLabTransitionHistory` seperti biasa |
| Pembacaan katalog, harga, dan cakupan | **Tidak dicatat.** Sesuai konvensi, pembacaan tidak masuk logger |

---

### A2.8 Batas integrasi yang ditambahkan

#### `INT-05` — Laboratorium meminta Registrasi membuat kunjungan

| Aspek | Isi |
|---|---|
| Peminta | `BC-LAB` |
| Pelaksana | `BC-REG` |
| Tujuan bisnis | Memberi kunjungan kepada pasien yang datang langsung ke laboratorium |
| Sumber kebenaran | `BC-REG` — Laboratorium hanya menyimpan penunjuk hasilnya |
| Arah | Permintaan dan jawaban, satu kali jalan |
| Sinkron atau asinkron | **Sinkron.** Pesanan tidak dapat dibuat sebelum kunjungan ada |
| Idempotensi | **Wajib.** Petugas yang menekan simpan dua kali tidak boleh menghasilkan dua kunjungan untuk pasien yang sama |
| Perilaku saat gagal | Pendaftaran gagal seluruhnya. Tidak ada pesanan yang terbentuk, dan tidak ada data setengah jadi yang disimpan Laboratorium |
| Rekonsiliasi | Tidak diperlukan, karena sifatnya sinkron dan gagal berarti batal |

**Yang belum disepakati:** bentuk permintaan, bentuk jawaban, dan perilaku saat Registrasi
menolak. Dicatat sebagai `LAB-COORD-003`.

#### `INT-06` — Laboratorium membaca cakupan penjamin

| Aspek | Isi |
|---|---|
| Pembaca | `BC-LAB` |
| Pemilik | `BC-MD` |
| Yang dibaca | `MstInsuranceTariff` menurut penjamin pasien dan tarif pemeriksaan |
| Sifat | Baca saja, tanpa penyalinan |
| Bila tidak ditemukan | Pemeriksaan ditampilkan sebagai **tidak tercakup**, bukan sebagai kesalahan |

**Batas yang tegas.** Laboratorium **menampilkan** cakupan; ia tidak menghitung selisih, tidak
menentukan siapa membayar, dan tidak menyimpan keputusan cakupan. Aturan cakupan yang lebih
rinci tertahan `LAB-P0-007`.

---

### A2.9 Dampak billing

**Klasifikasi: tidak menambah dampak charge baru.**

Katalog, harga, dan cakupan hanya **ditampilkan**. Tidak ada fakta baru yang diterbitkan ke
Billing, dan titik kelayakan tagih tetap satu-satunya: wadah dinyatakan layak.

**Satu hal yang perlu diwaspadai.** Menampilkan total harga di layar pemesanan mudah disalahpahami
sebagai tagihan. Tampilan itu **wajib** diberi keterangan bahwa angkanya adalah perkiraan
biaya, bukan tagihan resmi.

---

### A2.10 Dampak keselamatan klinis

**Klasifikasi: klinis, tetapi tidak ada perpindahan yang kritis bagi keselamatan.**

| Aspek | Penilaian |
|---|---|
| Pendaftaran pasien datang langsung | Risiko utamanya adalah **identitas pasien ganda** — pasien yang sebenarnya sudah terdaftar didaftarkan lagi sebagai pasien baru. Pencegahannya berada di Registrasi, bukan Laboratorium |
| Katalog dan harga | Tidak ada dampak keselamatan |
| Cakupan penjamin | Tidak ada dampak keselamatan langsung. Dampak tidak langsungnya adalah pasien menolak pemeriksaan karena biaya |
| Daftar pantau per disiplin | Tidak ada dampak keselamatan |

---

### A2.11 Gap arsitektur bagian ini

#### `DEC-LAB-009` — Di mana identitas dokter dan instansi perujuk disimpan?

| Field | Isi |
|---|---|
| Status bukti | `MISSING` saat ditemukan, kini **`CONFIRMED`** |
| Dampak | `BLOCKING` saat ditemukan, kini **tertutup** `LAB-DEC-035` |
| Pemilik keputusan | Yoga Aji Pratama + pemilik `registration-management` |
| Diarahkan ke | `grill-me` |

**Bukti keadaan saat ini.** `TrxPatientEncounter@c87d9c0` hanya menyimpan **penanda dan nomor**
rujukan:

| Kolom yang ada | Kolom yang **tidak** ada |
|---|---|
| `IsReferral` | Nama dokter perujuk |
| `ReferralNumber` | Nama instansi perujuk |
| `IsReferralRequired` | Alamat dan telepon instansi perujuk |
| `IsReferralVerified` | — |

Tidak ditemukan pula data induk untuk instansi perujuk. `MstHospitalSite` adalah lokasi milik
rumah sakit ini sendiri, bukan institusi luar.

**Kenapa ini memblokir.** Bukti lapangan menunjukkan laboratorium mencatat "dokter perujuk,
instansi perujuk, telepon dan alamat instansi, surat rujukan". Tanpa tempat penyimpanan, data
itu akan hilang atau dipaksakan masuk kolom keterangan bebas — sehingga tidak dapat dicari,
tidak dapat dilaporkan, dan laporan "dokter pengirim" yang terlihat pada bukti tidak akan
pernah bisa dibuat.

**Contoh yang harus bisa dijawab.**

> Klinik Sehat Sentosa mengirim rata-rata 40 pasien per bulan ke laboratorium. Manajemen ingin
> tahu klinik mana saja yang paling banyak merujuk, untuk keperluan kerja sama.
>
> Bila nama klinik hanya diketik bebas, "Klinik Sehat Sentosa", "Kl. Sehat Sentosa", dan
> "sehat sentosa" akan terhitung sebagai tiga institusi berbeda.

**Tiga arah yang mungkin, seluruhnya `PROPOSED` dan bukan keputusan:**

| Arah | Konsekuensi |
|---|---|
| Data induk instansi perujuk milik Master Data, dirujuk Laboratorium | Paling rapi dan dapat dilaporkan; perlu kesepakatan lintas modul dan pengisian data awal |
| Kolom tambahan pada kunjungan milik Registrasi | Terpusat pada kunjungan; mengubah tabel milik modul lain |
| Laboratorium menyimpan sumber rujukan sendiri | Paling cepat; berisiko menjadi data induk tandingan bila modul lain kelak menerima rujukan juga |

#### `DEC-LAB-010` — Bagaimana disiplin melekat pada jenis pemeriksaan?

| Field | Isi |
|---|---|
| Status bukti | `MISSING` saat ditemukan, kini **`CONFIRMED`** |
| Dampak | Kini **tertutup** `LAB-DEC-036`; `INV-22` dapat ditegakkan |
| Pemilik keputusan | Yoga Aji Pratama + pemilik `master-data` |

**Bukti keadaan saat ini.** `MstProcedure@c87d9c0` punya penanda `IsLaboratory`, `IsRadiology`,
`IsSurgery`, `IsTherapy` — tetapi **tidak ada pembeda antara Patologi Klinik, Patologi Anatomi,
dan Mikrobiologi**. Ada `ProcedureGroupName` dan `ProcedureCategoryName` berupa teks bebas,
yang tidak dapat diandalkan sebagai penanda.

**Akibatnya.** `LabOrder.Discipline` dapat diisi petugas, sehingga daftar pantau per disiplin
(`S15`) tetap berjalan. Tetapi sistem **tidak dapat memeriksa** apakah pemeriksaan yang dipilih
memang sesuai disiplin pesanannya. `INV-22` menjadi aturan tertulis tanpa penegak.

---

### A2.12 Kesiapan arsitektur bagian ini

**`DOMAIN_ARCHITECTURE_PARTIAL`**

| Slice | Kesiapan | Keterangan |
|---|---|---|
| `S13a` pendaftaran pasien datang langsung | **`DOMAIN_ARCHITECTURE_READY`** | Seluruh kemampuannya sudah ada di Registrasi; Laboratorium hanya memanggil |
| `S13b` pendaftaran pasien rujukan luar | **`DOMAIN_ARCHITECTURE_READY`** | Dibuka `LAB-DEC-035` — instansi dan dokter perujuk menjadi data induk global milik Master Data |
| `S14` katalog, harga, cakupan — bagian penyajian | **`DOMAIN_ARCHITECTURE_READY`** | Nol entity baru; seluruhnya penyajian data milik `BC-MD` |
| `S15` monitoring per disiplin | **`DOMAIN_ARCHITECTURE_READY`** | Diturunkan dari `LabOrder.Discipline`. `INV-22` belum dapat ditegakkan sampai `DEC-LAB-010` ditutup |

**Yang boleh diserahkan ke `design-business-module`:** `S13a`, `S13b`, `S14`, dan `S15`, dinyatakan
berdiri sendiri.

**Yang harus berhenti:** tidak ada pada scope ini.

---

## A3. Perluasan Revision 5 — Slice `S4b` dan `S4c`

### A3.1 Identitas dan gerbang masuk

| Field | Value |
|---|---|
| Revision arsitektur | `LAB-DA-001` revision `5` |
| Scope yang dinilai | `S4b` pengisian hasil Mikrobiologi; `S4c` pengisian hasil Patologi Anatomi |
| Kesiapan requirement | `PARTIALLY_READY` dari `LAB-RCG-001-r7`; **kedua slice dikirim sebagai slice siap yang berdiri sendiri** (bagian 0B.5) |
| Tanggal | 2026-09-18 |
| Backend SHA | `13665452` |
| Baseline rujukan | **Tidak dipakai.** `indonesia-hospital-domain-reference` tidak dipanggil |
| Sifat | **Read-only.** Nol migration, endpoint, repository, service, UI, atau task diturunkan di sini |

**Batas scope yang wajib dihormati, dan ia sempit:**

| Yang dirancang | Yang **TIDAK** dirancang |
|---|---|
| Pencatatan hasil Mikrobiologi dan Patologi Anatomi | **Validasi dan rilis** — itu `S4d` dan `S4e`, tertahan `DEC-LAB-011` dan `LAB-OPEN-034` |
| Bentuk dan makna datanya | **Status hasil dalam bentuk apa pun** — `LAB-DEC-080` menetapkan validasi/rilis dicatat sebagai fakta, nol status |
| Siapa mencatat, kapan dikerjakan | **Penanda `Definitif`** — `LAB-DEC-081` mengeluarkannya dari Rilis 1 |
| — | **Penilaian kritis otomatis** — BR-23 menyatakan kedua bentuk ini tidak dapat dinilai lewat perbandingan angka; percabangannya milik `S5` yang tertahan |

### A3.2 Decision ID yang mengikat scope ini

| Decision ID | Isi ringkas | Slice |
|---|---|---|
| `LAB-DEC-027` (BR-23) | Hasil punya **empat** bentuk; Mikrobiologi berstruktur dan narasi Patologi Anatomi adalah dua di antaranya | `S4b`, `S4c` |
| `LAB-DEC-005` | Hasil Rilis 1 **diketik manual analis**; struktur data Rilis 1 tidak menyediakan tempat bagi hasil dari alat | `S4b`, `S4c` |
| `LAB-DEC-079` | Aturan keselamatan ditandatangani **per disiplin** — `DR-LAB-002` untuk Mikrobiologi, `DR-LAB-003` untuk Patologi Anatomi | `S4b`, `S4c` |
| `LAB-DEC-080` | Validasi dan rilis dicatat sebagai **fakta**, bukan status | Mengikat sebagai **larangan** di sini |
| `LAB-DEC-081` | Penanda `Definitif` di luar Rilis 1 | `S4b` |
| `LAB-DEC-083` | Validasi/rilis kedua disiplin menjadi `S4d` dan `S4e` — **di luar scope ini** | `S4b`, `S4c` |

### A3.3 Ubiquitous language — istilah yang ditambahkan

| Istilah | Makna bisnis tunggal |
|---|---|
| **Isolat** | Satu organisme yang **ditemukan tumbuh** pada satu pemeriksaan mikrobiologi. Bukan "jenis kuman" secara umum — melainkan temuan pada pemeriksaan ini, pasien ini |
| **Kepekaan antibiotik** | Hasil pengujian satu antibiotik terhadap **satu isolat**: kadarnya, lebar zona hambat dalam milimeter, dan kesimpulan `R`/`I`/`S` |
| **`R` / `I` / `S`** | *Resistent* — kebal; *Intermediate* — di antara, perlu pertimbangan dosis; *Sensitive* — peka, antibiotik diperkirakan bekerja (BR-23) |
| **Makroskopik** | Uraian jaringan sebagaimana **terlihat mata telanjang** |
| **Mikroskopik** | Uraian jaringan sebagaimana **terlihat di bawah mikroskop** |
| **Kesimpulan** | Pernyataan diagnosis patolog atas kedua uraian di atas |
| **Status temuan** `Normal`/`Positif`/`Negatif` | **Nilai hasil**, bukan status lifecycle. Lihat peringatan A3.4 |

> ### A3.4 Satu kata yang paling mudah disalahartikan di seluruh dokumen ini
>
> BR-23 menyebut *"status `Normal`/`Positif`/`Negatif`"* pada bentuk Mikrobiologi berstruktur.
> **Itu bukan status lifecycle**, dan ia **tidak** bertentangan dengan `LAB-DEC-080`.
>
> | Yang dilarang `LAB-DEC-080` | Yang dimaksud BR-23 |
> |---|---|
> | Status **perjalanan** hasil: sudah divalidasi, sudah dirilis — janji tentang apa yang boleh terjadi berikutnya | **Isi** hasilnya: apa yang ditemukan pada biakan — fakta tentang pasien |
>
> Keduanya kebetulan memakai kata "status" dalam bahasa sehari-hari. Arsitektur ini memisahkan
> keduanya dengan menamai yang kedua **status temuan**, dan menempatkannya sebagai **nilai**,
> sederajat dengan `ResultNumeric` pada Patologi Klinik.

### A3.5 Peta bounded context — perubahan

**Nol bounded context baru.** Kedua slice sepenuhnya di dalam `BC-LAB`.

Dua data induk **baru**, dan `LAB-DEC-084` menempatkan keduanya **di dalam `BC-LAB`** — bukan
sebagai ketergantungan hilir ke `BC-MD`:

| Data induk | Untuk apa | Pemilik |
|---|---|---|
| **Organisme** | Nama kuman yang ditemukan | `BC-LAB`, berprefix `Lab` (`LAB-DEC-084`) |
| **Antibiotik** | Antibiotik yang diuji kepekaannya | `BC-LAB`, berprefix `Lab` (`LAB-DEC-084`) |

> **Ini bukan pelanggaran aturan "jangan menduplikasi data induk bersama", dan alasannya dua.**
> Pertama, **nol pemilik tandingan yang diduplikasi**: penelusuran menemukan sistem belum punya
> data induk organisme maupun antibiotik di mana pun, sehingga tidak ada sumber kebenaran yang
> disaingi. Kedua, keduanya memang **milik laboratorium secara domain** — panel antibiotik yang
> diuji kepekaannya adalah keputusan laboratorium tentang pekerjaannya sendiri, dan ia bukan
> formularium farmasi. Bila kelak farmasi mendirikan formularium, hubungannya adalah pemetaan
> antardua konsep yang berbeda, bukan penggabungan.

### A3.6 Katalog konsep domain — yang ditambahkan

| ID | Nama bisnis | Klasifikasi | Pemilik | Ownership | Identitas | Invariant penting | Bukti |
|---|---|---|---|---|---|---|---|
| `LAB-DC-036` | **Isolat Mikrobiologi** | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri di dalam satu pemeriksaan | Satu isolat milik tepat satu pemeriksaan; dapat ditambah dan dikurangi selama hasil belum dirilis | BR-23 aturan turunan butir 1 |
| `LAB-DC-037` | **Kepekaan Antibiotik** | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri di dalam satu isolat | Satu baris = satu antibiotik terhadap satu isolat; `R`/`I`/`S` wajib terisi | BR-23 |
| `LAB-DC-038` | **Laporan Patologi Anatomi** | `VALUE_OBJECT` | `BC-LAB` | `New` | **Tidak punya identitas sendiri** — melekat pada pemeriksaan | Makroskopik, mikroskopik, dan kesimpulan **ketiganya wajib**, dan berubah bersama-sama | BR-23 aturan turunan butir 3 |
| `LAB-DC-039` | **Gambar Hasil** | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri | Melekat pada tepat satu pemeriksaan; ukuran dibatasi | BR-23 aturan turunan butir 2 |
| `LAB-DC-040` | **Bentuk Hasil** | `REFERENCE_DATA` | `BC-LAB` | `Extend` | Nilai terbatas | Bertambah dua: *Mikrobiologi berstruktur* dan *Narasi Patologi Anatomi* | `LAB-DEC-027`; keadaan lama `LabResultForm@13665452` |
| `LAB-DC-041` | **Organisme** | `REFERENCE_DATA` | `BC-LAB` | `New` — berprefix `Lab` | Kode organisme yang unik | Kode unik; organisme nonaktif tidak dapat dipakai pada isolat baru | `LAB-DEC-084`; pola `LAB-OPEN-021` |
| `LAB-DC-042` | **Antibiotik** | `REFERENCE_DATA` | `BC-LAB` | `New` — berprefix `Lab` | Kode antibiotik yang unik | Kode unik; antibiotik nonaktif tidak dapat dipakai pada baris kepekaan baru | `LAB-DEC-084`; pola `LAB-OPEN-021` |

#### Kenapa `LAB-DC-038` sebuah `VALUE_OBJECT`, bukan `ENTITY`

Tiga alasan, dan ketiganya berasal dari BR-23 sendiri:

1. **Ketiga bagiannya wajib terisi.** Tidak ada keadaan sah di mana makroskopik ada tetapi
   kesimpulan tidak. Sesuatu yang selalu utuh tidak membutuhkan identitas untuk bagiannya.
2. **Tidak ada yang menunjuk kepadanya.** Nol konsep lain perlu berkata *"laporan PA nomor
   sekian"*; yang ditunjuk selalu **pemeriksaannya**.
3. **Ia berubah sebagai satu kesatuan.** Patolog menyunting laporannya, bukan menyunting
   mikroskopik secara terpisah dari kesimpulan.

Sebaliknya `LAB-DC-036` dan `LAB-DC-039` **memang** entity: barisnya ditambah dan dikurangi satu
per satu, masing-masing berdiri sendiri, dan hilangnya satu baris bukan berarti laporan berubah
bentuk.

#### Yang sengaja **tidak** dijadikan konsep

| Yang ditolak | Alasan |
|---|---|
| Konsep "Hasil Mikrobiologi" dan "Hasil Patologi Anatomi" sebagai dua aggregate root sendiri | Hasil adalah **bagian dari perjalanan sebuah pemeriksaan**, bukan benda yang berdiri sendiri. Memisahkannya menciptakan dua sumber kebenaran atas satu kejadian yang sama, persis yang sudah dihindari `S4a` |
| Konsep "Antibiogram" sebagai entity | Antibiogram adalah **cara menyajikan** kumpulan kepekaan antibiotik, bukan benda tersimpan. Sama seperti Daftar Kerja pada revision 1 |
| Satu konsep per bagian narasi — "Makroskopik", "Mikroskopik", "Kesimpulan" | Tiga form pada satu layar bukan tiga konsep. Melanggar aturan arsitektur secara langsung |
| Konsep "Status Temuan" sebagai entity | Ia sebuah **nilai**, sederajat dengan angka hasil. Lihat A3.4 |

### A3.7 Model aggregate

**Nol aggregate baru.** Keempat konsep baru masuk ke dalam `AGG-LAB-01` Pesanan Laboratorium,
melalui `LAB-DC-002` Pemeriksaan Terpesan.

| Pertanyaan | Jawaban |
|---|---|
| Kenapa tidak menjadi aggregate sendiri? | Batas konsistensi yang dilindungi tetap **pesanan**: membatalkan pesanan wajib membatalkan seluruh isinya serentak (`INV-03`), dan hasil termasuk isinya |
| Apakah batasnya tidak menjadi terlalu besar? | Ia memang membesar, dan itu dicatat sebagai gap `ARCH-GAP-LAB-05` — bukan disembunyikan. Selama validasi dan rilis di luar scope, pertumbuhannya belum menimbulkan pertentangan invariant |

**Invariant yang ditambahkan:**

| ID | Invariant | Slice | Bukti |
|---|---|---|---|
| `INV-24` | Sebuah pemeriksaan memiliki **tepat satu** bentuk hasil, dan bentuk itu ditentukan katalog batas nilainya — bukan dipilih pengisi | `S4b`, `S4c` | `LAB-DEC-027`; pola berjalan `LabValueBound.ResultForm@13665452` |
| `INV-25` | Pemeriksaan berbentuk **narasi Patologi Anatomi** tidak sah bila salah satu dari makroskopik, mikroskopik, atau kesimpulan kosong | `S4c` | BR-23 aturan turunan butir 3 |
| `INV-26` | Pemeriksaan berbentuk **Mikrobiologi berstruktur** menyimpan status temuan; isolat hanya boleh ada bila status temuannya memungkinkan pertumbuhan | `S4b` | BR-23 — **usulan arsitektur**; bentuk penegakannya menyusul saat blueprint disusun |
| `INV-30` | Isolat wajib menunjuk organisme yang dikenal, dan baris kepekaan wajib menunjuk antibiotik yang dikenal. **Pengetikan bebas ditolak pada kedua ruas itu** | `S4b` | `LAB-DEC-084` |
| `INV-31` | Organisme atau antibiotik yang dinonaktifkan **tidak dapat dipakai pada baris baru**, tetapi **tidak menghapus maupun mengubah** baris lama yang sudah menunjuknya | `S4b` | `LAB-DEC-084`; pola yang sama dengan penunjuk batas nilai pada `S4a` — hasil yang sudah terjadi tidak boleh berubah karena data induknya diperbarui |
| `INV-27` | Satu kepekaan antibiotik melekat pada **tepat satu** isolat, dan tidak dapat berpindah isolat | `S4b` | BR-23 |
| `INV-28` | Nol penilaian kritis otomatis dijalankan atas hasil Mikrobiologi maupun narasi Patologi Anatomi | `S4b`, `S4c` | BR-23 catatan penilaian kritis |
| `INV-29` | Nol status hasil disimpan oleh kedua bentuk ini | `S4b`, `S4c` | `LAB-DEC-080` |

**Tindakan bisnis yang ditambahkan:**

| Tindakan | Wewenang | Menerbitkan fakta? |
|---|---|---|
| Mencatat status temuan mikrobiologi | Petugas berwenang mengisi hasil | Tidak |
| Menambah, menyunting, dan menghapus isolat | Petugas berwenang mengisi hasil | Tidak |
| Menambah, menyunting, dan menghapus baris kepekaan antibiotik | Petugas berwenang mengisi hasil | Tidak |
| Mencatat dan menyunting laporan Patologi Anatomi | Petugas berwenang mengisi hasil | Tidak |
| Melampirkan dan melepas gambar hasil | Petugas berwenang mengisi hasil | Tidak |

> **Nol di antaranya menerbitkan fakta ke Billing, dan itu bukan kebetulan.** Titik kelayakan
> tagih sudah ditetapkan pada **penerimaan sampel** (`LAB-INH-009` sampai `LAB-INH-012`, slice
> `S10`), bukan pada hasil. Pengisian hasil karena itu **nol dampak charge**.

### A3.8 Model relasi

| Sumber | Tujuan | Makna | Kardinalitas | Wajib? | Lifecycle |
|---|---|---|---|---|---|
| `LAB-DC-002` Pemeriksaan | `LAB-DC-036` Isolat | Pemeriksaan mikrobiologi menemukan sejumlah organisme | 1 : 0..n | Opsional — nol isolat adalah hasil yang sah (tidak ada pertumbuhan) | Isolat mati bersama pemeriksaannya |
| `LAB-DC-036` Isolat | `LAB-DC-037` Kepekaan | Satu organisme diuji terhadap sejumlah antibiotik | 1 : 0..n | Opsional | Kepekaan mati bersama isolatnya |
| `LAB-DC-002` Pemeriksaan | `LAB-DC-038` Laporan PA | Pemeriksaan patologi anatomi menghasilkan satu laporan | 1 : 0..1 | Wajib begitu hasil diisi | Melekat; tidak punya umur sendiri |
| `LAB-DC-002` Pemeriksaan | `LAB-DC-039` Gambar | Laporan disertai gambar contoh | 1 : 0..n | Opsional | Gambar dapat dilepas tanpa mengubah laporan |
| `LAB-DC-036` Isolat | `LAB-DC-041` Organisme | Isolat **menunjuk** organisme yang dikenal | n : 1 | **Wajib** — pengetikan bebas tidak diterima | Data induk hidup lebih lama daripada isolat; nonaktif tidak menghapus isolat lama |
| `LAB-DC-037` Kepekaan | `LAB-DC-042` Antibiotik | Baris kepekaan **menunjuk** antibiotik yang dikenal | n : 1 | **Wajib** — pengetikan bebas tidak diterima | Sama seperti di atas |

**Dua pola `S4a` yang wajib diwarisi kedua slice ini**, dan alasannya sudah terbukti:

| Pola | Kenapa tetap berlaku |
|---|---|
| Menyimpan **penunjuk batas nilai yang berlaku saat hasil diisi** | Tanpa itu, hasil lama berubah artinya ketika data induknya diperbarui. Berlaku sama bagi organisme dan antibiotik: nama yang diperbarui tidak boleh berlaku surut pada hasil yang sudah tercetak |
| Memisahkan **kapan dikerjakan** dari **kapan diketik** | `ExaminedAt` dan `ResultEnteredAt` sudah ada pada `LabExamination@13665452` dan berlaku apa adanya untuk kedua bentuk baru. Nol ruas waktu baru dibutuhkan |

### A3.9 Model lifecycle dan status

**Nol status baru.** Ini konsekuensi langsung `LAB-DEC-080` dan `INV-29`.

| Pertanyaan bisnis | Bagaimana dijawab **tanpa** status |
|---|---|
| Apakah hasilnya sudah diisi? | `ResultEnteredAt != null` — pola yang sudah berjalan sejak `S4a` |
| Kapan pemeriksaannya dikerjakan? | `ExaminedAt` |
| Siapa yang mengetiknya? | Pelaku pengisian, sebagaimana `S4a` |
| Apakah hasilnya sudah **lengkap**? | **Tidak terjawab.** Lihat `ARCH-GAP-LAB-04` — dan ini gap yang nyata |

### A3.10 Tanggung jawab authorization

| Tanggung jawab | Keadaan |
|---|---|
| Siapa boleh **mengisi** hasil | Mengikuti model `resource : action` yang sudah berjalan, sebagaimana `S4a`. **Nol peran baru dikarang** |
| Siapa boleh **memvalidasi dan merilis** | **Di luar scope.** `S4d`/`S4e`, tertahan `DEC-LAB-011` |
| Apakah kewenangan mengisi berbeda antardisiplin | **Belum dinyatakan.** Bertaut `LAB-OPEN-034`, yang menanyakan hal serupa untuk validasi. **Tidak diputuskan di sini** |

### A3.11 Model audit dan histori

| Yang wajib terlacak | Alasan |
|---|---|
| Siapa mengisi, kapan diketik, kapan dikerjakan | Sama seperti `S4a` |
| Penambahan dan **penghapusan** baris isolat maupun kepekaan | **Inilah yang berbeda dari `S4a`.** Hasil Patologi Klinik berubah dengan ditimpa; hasil mikrobiologi berubah dengan **baris hilang** — dan baris yang hilang tanpa jejak adalah temuan yang lenyap tanpa ada yang tahu |
| Pelepasan gambar | Alasan yang sama |

> **Catatan jujur:** bentuk jejaknya — riwayat per baris, atau penandaan *soft delete* — **tidak
> ditetapkan di sini**; ia keputusan perancangan blueprint, bukan keputusan domain. Yang sudah
> pasti sejak `LAB-DEC-084`: baris yang hilang **menunjuk data induk**, bukan memuat teks bebas,
> sehingga jejaknya dapat menyimpan penunjuk dan tetap terbaca bertahun kemudian.

### A3.12 Model integrasi

| Batas | Keadaan |
|---|---|
| Alat laboratorium | **Nol.** `LAB-DEC-005` menetapkan hasil Rilis 1 diketik manual, dan struktur datanya sengaja tidak menyediakan tempat bagi hasil dari alat |
| Penyimpanan berkas gambar | **Ada polanya, belum ada pemiliknya.** Penelusuran 2026-09-18 menemukan unggahan berkas sudah berjalan di beberapa area — `WfpDocumentController`, `ProfileController`, `LeaveRequestController` — tetapi masing-masing memakai `SaveFileAsync` privatnya sendiri di atas `IWebHostEnvironment`. **Nol layanan penyimpanan bersama.** Lihat `DEC-LAB-016` |
| Billing | **Nol.** Pengisian hasil bukan titik kelayakan tagih |
| Rekam medis | **Di luar scope.** Pendaftaran hasil ke rekam medis adalah `S9` |

### A3.13 Dampak billing

**Tidak ada dampak charge yang diketahui.** Kelayakan tagih ditetapkan pada penerimaan sampel
(`S10`), bukan pada hasil. `INV-09` tetap berlaku penuh: nol kolom maupun tindakan finansial di
dalam aggregate ini.

### A3.14 Dampak keselamatan klinis

**Klinis, relevan terhadap keselamatan — tetapi perpindahan kritisnya berada di luar scope ini.**

| Aspek | Keadaan |
|---|---|
| Aturan keselamatannya | ✅ Sudah **ditandatangani** pihak klinis per disiplin (`LAB-DEC-079`) |
| Perpindahan yang kritis bagi keselamatan | Validasi, rilis, nilai kritis, koreksi — **seluruhnya di luar scope ini** |
| Penilaian kritis otomatis | **Sengaja nol** (`INV-28`). BR-23 menyatakan bakteri resisten dan kesimpulan patologi yang mengkhawatirkan adalah **penilaian klinis**, bukan perbandingan angka |
| Akibat yang perlu disadari | Hasil kedua disiplin ini akan **tersimpan tanpa dapat dirilis**, sama seperti Patologi Klinik sejak 2026-09-17. Tumpukannya bertambah sampai `DEC-LAB-011` dijawab |

### A3.15 Gap arsitektur

| ID | Gap | Dampak | Pemilik |
|---|---|---|---|
| ~~`DEC-LAB-015`~~ | ✅ **Ditutup 2026-09-18** oleh `LAB-DEC-084` — keduanya menjadi data induk terkendali **milik `BC-LAB`**, berprefix `Lab`. `S4b` naik `DOMAIN_ARCHITECTURE_READY`. **Dua pekerjaan lahir dari penutupan ini dan perlu dibawa ke blueprint:** dua data induk baru beserta cara mengisinya — dan "cara mengisinya" ditulis tegas justru karena `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan data induk tanpa endpoint tulis adalah kegagalan yang berulang. Isi aslinya: **Apakah organisme dan antibiotik merupakan data induk terkendali, dan siapa pemiliknya?** Bila teks bebas, satu kuman yang sama akan tertulis sebagai `E. coli`, `E.coli`, `Escherichia coli`, dan `eschericia coli` — empat tulisan, satu kuman — dan **antibiogram rumah sakit menjadi mustahil disusun**. Ini alasan yang **sama persis** dengan yang dipakai pemilik modul menutup `LAB-DEC-082` pada alasan koreksi. Pemiliknya juga belum jelas: panel antibiotik uji kepekaan **bukan** formularium farmasi | **`BLOCKING` bagi `S4b`** — ia menentukan identitas, invariant, bentuk jejak audit, dan mungkin-tidaknya pelaporan | Yoga Aji Pratama + pemilik `master-data`; panel antibiotiknya kemungkinan `DR-LAB-002` |
| `DEC-LAB-016` | **Di mana gambar hasil Patologi Anatomi disimpan, dan bolehkah ia terlayani web?** Polanya sudah ada di platform, tetapi berupa `SaveFileAsync` privat per area di atas `IWebHostEnvironment` — nol layanan bersama. Gambar patologi adalah **data klinis yang dapat mengidentifikasi pasien**; menyimpannya di bawah direktori yang dilayani web adalah keputusan privasi, bukan keputusan teknis. Sekelas dengan penandaan `LAB-DEC-030` atas pengiriman hasil ke kanal pihak ketiga | **`BLOCKING` bagi bagian gambar `S4c`**; **tidak** memblokir laporan narasinya | Pemilik platform + Yoga Aji Pratama |
| `ARCH-GAP-LAB-04` | **Hasil mikrobiologi tidak punya cara menyatakan dirinya lengkap.** Pada Patologi Klinik, `ResultEnteredAt != null` cukup — satu angka, sekali isi. Pada mikrobiologi, biakan dibaca **bertahap selama berhari-hari**: satu isolat tercatat hari ini tidak berarti pekerjaannya selesai. **Inilah biaya `LAB-DEC-081` yang baru terlihat pada meja arsitektur** — penanda `Definitif` justru yang menjawab pertanyaan ini | **Tidak memblokir `S4b`** selama rilis di luar scope, sebab nol pihak hilir bergantung pada "lengkap". **Menjadi memblokir ketika `S4d` dibuka** | Yoga Aji Pratama, lewat `LAB-OPEN-017` |
| `ARCH-GAP-LAB-05` | **`AGG-LAB-01` membesar.** Satu pesanan kini dapat memuat pemeriksaan, wadah, isolat, kepekaan antibiotik, dan gambar sekaligus. Dicatat agar tidak ditemukan belakangan | Belum menimbulkan pertentangan invariant selama validasi/rilis di luar scope. **Perlu ditinjau ulang saat `S4d`/`S4e` dirancang** | Tim pembangun sistem |

### A3.16 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY` untuk kedua slice — diperbarui revision 6.**

| Slice | Kesiapan | Alasan |
|---|---|---|
| `S4c` pengisian hasil Patologi Anatomi | ✅ **`DOMAIN_ARCHITECTURE_READY`**, dinyatakan **berdiri sendiri** | Bentuk hasilnya terkunci penuh BR-23, invariantnya dapat dinyatakan, ownership-nya jelas, nol data induk baru dibutuhkan. **Bagian gambarnya dikecualikan** sampai `DEC-LAB-016` dijawab — dan itu sah dikecualikan sebab BR-23 mewajibkan **tiga** bagian narasinya, **tidak** mewajibkan gambarnya |
| `S4b` pengisian hasil Mikrobiologi | ✅ **`DOMAIN_ARCHITECTURE_READY`** — **naik revision 6** | `DEC-LAB-015` ditutup `LAB-DEC-084`: organisme dan antibiotik menjadi data induk terkendali milik `BC-LAB`. Identitas konsep intinya kini ditetapkan, bukan ditebak |

> ### Riwayat penilaian slice ini, dipertahankan karena urutannya bermakna
>
> Revision 5 menyatakan `S4b` **`DOMAIN_ARCHITECTURE_BLOCKED`**, dan itu adalah **koreksi ketiga
> atas gerbang `LAB-RCG-001-r7`**: gerbang menyatakannya siap dengan nol penahan, sedangkan BR-23
> menyebut *"organisme per bakteri, antibiotik"* tanpa pernah menyatakan **apakah keduanya data
> induk**. Gerbang membacanya sebagai bentuk hasil yang sudah lengkap; arsitektur menemukan dua
> konsep intinya belum punya pemilik.
>
> Penahan itu **ditutup pada hari yang sama** lewat satu pertanyaan kepada pemilik modul. Yang
> perlu disimpan dari urutan ini bukan bahwa ia cepat selesai, melainkan bahwa **ia sempat ada**:
> gerbang menilai kelengkapan **keputusan**, dan sebagian gap hanya muncul ketika konsepnya
> benar-benar **dimodelkan**. Menghapus jejaknya akan membuat pelajaran itu ikut hilang.
>
> `S4c` tidak pernah terkena hal yang sama, dan sebabnya sederhana: **narasi tidak menunjuk data
> induk apa pun.**

### A3.17 Handoff

**Ke `design-business-module`:** **`S4b` dan `S4c`** — keduanya pengisian hasil, `S4c` **tanpa**
bagian gambar.

| Field | Nilai |
|---|---|
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` dari `LAB-RCG-001-r7` bagian 0B.5 dan 0B.6 |
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY` untuk keduanya |
| Konsep yang dibawa | `LAB-DC-036` Isolat, `LAB-DC-037` Kepekaan Antibiotik, `LAB-DC-038` Laporan Patologi Anatomi (`VALUE_OBJECT`), `LAB-DC-040` Bentuk Hasil (`Extend`), `LAB-DC-041` Organisme, `LAB-DC-042` Antibiotik |
| Invariant yang dibawa | `INV-24` sampai `INV-31`, kecuali `INV-27` yang hanya berlaku `S4b` |
| Pekerjaan yang **wajib ikut direncanakan** | Dua data induk baru **beserta cara mengisinya**. Ditulis tegas karena `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan data induk tanpa endpoint tulis adalah kegagalan yang **sudah berulang dua kali** di modul ini |
| Yang **tidak boleh** muncul | Status hasil apa pun; jalur validasi/rilis; penilaian kritis otomatis; penanda `Definitif`; skema penomoran wadah Patologi Anatomi (`S2b` belum siap) |
| Yang dikecualikan | `LAB-DC-039` Gambar Hasil — menunggu `DEC-LAB-016` |

**Ke `grill-me`:** `DEC-LAB-016` saja. `DEC-LAB-015` sudah ditutup `LAB-DEC-084`.

**Yang harus berhenti:** hanya bagian **gambar** `S4c`. Nol slice berhenti seluruhnya.

---

## A4. Revision 7 — `S4c` DIRANCANG ULANG sesudah `LAB-EVD-003`

> **Bagian ini MENGGANTI seluruh bagian A3 sejauh menyangkut `S4c`.** Bagian A3 untuk `S4b`
> Mikrobiologi, `LAB-DC-036`, `LAB-DC-037`, `LAB-DC-040` sampai `LAB-DC-042`, dan `INV-24`,
> `INV-26`, `INV-27`, `INV-28`, `INV-29`, `INV-30`, `INV-31` **tetap berlaku apa adanya**.
>
> **Yang dicabut:** `LAB-DC-038` Laporan Patologi Anatomi sebagai `VALUE_OBJECT`, dan `INV-25`.
> Keduanya benar terhadap BR-23; BR-23 sendiri yang ternyata **tidak lengkap**.

### A4.1 Identitas dan gerbang masuk

| Field | Nilai |
|---|---|
| Revision arsitektur | `LAB-DA-001` revision `7` |
| Scope yang dinilai | **`S4c` saja** — pengisian hasil Patologi Anatomi |
| Pemicu | Bukti `LAB-EVD-003`, direkonsiliasi `PARTIALLY_RECONCILED` putaran 4; amendment pass putaran 8 menutup 7 pertentangan dan 4 butir terbuka |
| Keputusan yang mengikat | `LAB-DEC-085` sampai `LAB-DEC-094` |
| Kesiapan requirement | Slice siap yang **berdiri sendiri**; nol keputusan pemblokir milik pemilik modul tersisa |
| Tanggal | 2026-09-18 |
| Backend SHA | `5ee03294` |
| Baseline rujukan | Tidak dipakai |

### A4.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Makna bisnis tunggal |
|---|---|
| **Laporan Patologi Anatomi** | Satu laporan diagnostik atas **satu pesanan** PA. Bukan per pemeriksaan — sebab beberapa pemeriksaan pada satu pesanan lazimnya mengerjakan **satu jaringan yang sama** |
| **Parameter** | Satu ruas isian pada laporan PA, misalnya *Makroskopik* atau *Reseptor Estrogen*. Punya **identitas**, sehingga ruas yang sama pada dua kategori tetap **satu** ruas |
| **Kategori Patologi Anatomi** | Histologi, Sitologi Ginekologi, Sitologi Non-Ginekologi, atau Imunohistokimia. Melekat pada **jenis pemeriksaan**, bukan pada namanya |
| **Keberlakuan parameter** | Pernyataan bahwa sebuah parameter dipakai oleh sebuah kategori, dan wajib atau tidak di sana |
| **Konteks klinis pesanan** | Diagnosa Awal, Riwayat Penyakit Relevan, Masa Terakhir Haid, dan Keterangan Klinis — **milik pesanan**, ditulis dokter pemesan |
| **Final** | Patolog menyatakan tulisannya selesai. **Bukan rilis.** Lihat peringatan A4.3 |
| **Status temuan PA** | Normal / Perlu Perhatian / Kritis — sebuah **nilai**, sederajat status temuan Mikrobiologi |

> ### A4.3 Satu kata yang paling berbahaya pada seluruh dokumen ini
>
> **`Final` di sini BUKAN rilis.** Ia berarti patolog selesai menulis, dan tidak lebih.
>
> | Yang `Final` berarti | Yang `Final` TIDAK berarti |
> |---|---|
> | Tulisan patolog selesai dan terkunci dari penyuntingan biasa | Hasil sudah sah untuk dikirim ke dokter pemesan maupun pasien |
> | Dicatat sebagai **fakta**: `FinalizedAt`, `FinalizedByUserId` | Sebuah **status** pada siklus hidup hasil |
>
> **Kenapa ini dijaga sekeras itu.** `LAB-DEC-003` — ditandatangani `DR-LAB-003` pada 2026-09-17 —
> melarang pengisi hasil memvalidasi dan merilis hasil yang sama. `LAB-DEC-090` menetapkan
> pengisi hasil PA adalah Dokter Lab. **Bila `Final` diartikan rilis, keduanya bertabrakan pada
> orang yang sama.** Rilis Patologi Anatomi tetap `S4e`, dan `S4e` tertahan `DEC-LAB-011`.

### A4.4 Katalog konsep domain — `S4c` sesudah dirancang ulang

| ID | Nama bisnis | Klasifikasi | Pemilik | Ownership | Identitas | Invariant penting | Bukti |
|---|---|---|---|---|---|---|---|
| ~~`LAB-DC-038`~~ | ~~Laporan PA sebagai `VALUE_OBJECT`~~ | **DICABUT** | — | — | — | — | Benar terhadap BR-23; BR-23 tidak lengkap |
| `LAB-DC-043` | **Laporan Patologi Anatomi** | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri; **tepat satu per pesanan PA** | Tidak dapat difinalkan bila parameter wajibnya belum lengkap | `LAB-DEC-085`, `LAB-DEC-088` |
| `LAB-DC-044` | **Nilai Parameter Laporan** | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri di dalam laporan | Satu parameter muncul **sekali** per laporan | `LAB-DEC-086` |
| `LAB-DC-045` | **Parameter Patologi Anatomi** | `REFERENCE_DATA` | `BC-LAB` | `New` — berprefix `Lab` | Kode parameter yang unik | Kode unik; nonaktif tidak dapat dipakai pada nilai baru | `LAB-DEC-086` |
| `LAB-DC-046` | **Kategori Patologi Anatomi** | `REFERENCE_DATA` | `BC-LAB` | `New` — berprefix `Lab` | Kode kategori yang unik | Empat baris awal; kategori kelima cukup menambah data | `LAB-DEC-086`, `LAB-DEC-087` |
| `LAB-DC-047` | **Keberlakuan Parameter per Kategori** | `ENTITY` | `BC-LAB` | `New` | Pasangan parameter + kategori | Satu pasangan tidak berulang; membawa penanda **wajib** | `LAB-DEC-086` |
| `LAB-DC-048` | **Pemetaan Jenis Pemeriksaan ke Kategori PA** | `ENTITY` | `BC-LAB` | `New` | Satu jenis pemeriksaan menunjuk satu kategori | Pemeriksaan tanpa pemetaan **nol menyumbang parameter** | `LAB-DEC-087` |
| `LAB-DC-049` | **Konteks Klinis Pesanan PA** | `ENTITY` | `BC-LAB` | `New` | Tepat satu per pesanan PA | Ditulis **dokter pemesan**, bukan patolog | `LAB-DEC-091` |
| `LAB-DC-050` | **Penanggung Jawab Analis** | — | `BC-PLAT` / tenaga kerja | `Existing` — **dirujuk saja** | Milik data induk tenaga kerja | Nol data induk baru; nol salinan | `LAB-DEC-093` |

#### Kenapa `LAB-DC-043` kini `ENTITY`, bukan `VALUE_OBJECT`

Revision 6 menilainya `VALUE_OBJECT` atas tiga alasan, dan **ketiganya gugur** oleh bukti baru:

| Alasan revision 6 | Kenapa gugur |
|---|---|
| Ketiga bagiannya selalu utuh | Ruasnya **bukan tiga**, melainkan sampai lima belas, dan **mana yang wajib bergantung kategori** |
| Nol konsep lain menunjuk kepadanya | Kini **nilai parameter** menunjuk kepadanya, dan nilai itu ditambah serta dikurangi satu per satu |
| Ia berubah sebagai satu kesatuan | Kini ia punya **lifecycle sendiri**: difinalkan, dibuka kembali, difinalkan lagi — dan tiap perpindahan meninggalkan jejak |

**Sesuatu yang punya lifecycle dan punya yang menunjuk kepadanya adalah entity.** Penilaian
revision 6 benar terhadap bukti yang ada saat itu; buktinya yang bertambah.

#### Yang sengaja **tidak** dijadikan konsep

| Yang ditolak | Alasan |
|---|---|
| Konsep terpisah per kategori — `LaporanHistologi`, `LaporanIHK` | Satu pesanan dapat memuat beberapa kategori sekaligus, dan `RULE-013` menuntut penggabungan tanpa duplikasi. Tiga konsep akan membuat penggabungan itu menjadi penggabungan lintas konsep — bagian tersulitnya, tanpa imbalan |
| Konsep "Status Hasil PA" sebagai entity | Ia sebuah **nilai** pada laporan, sederajat status temuan Mikrobiologi (`LAB-DEC-094`) |
| Konsep "Waktu Issued" dan "Waktu Efektif" | **Nol disimpan.** Keduanya diturunkan (`LAB-DEC-092`) |
| Konsep "Draft" dan "Final" sebagai status | `LAB-DEC-080`, `LAB-DEC-088`. Keduanya dibaca dari `FinalizedAt` |
| Data induk penanggung jawab analis milik Laboratorium | Duplikasi data induk tenaga kerja. Dilarang tegas |

### A4.5 Model aggregate

**Nol aggregate baru.** Ketujuh konsep transaksionalnya masuk `AGG-LAB-01` Pesanan Laboratorium.

| Pertanyaan | Jawaban |
|---|---|
| Kenapa laporan PA tidak menjadi aggregate sendiri? | Membatalkan pesanan wajib membatalkan isinya serentak (`INV-03`), dan laporan termasuk isinya. Laporan **nol bermakna** tanpa pesanannya |
| Apakah batasnya menjadi terlalu besar? | **Ya, dan itu dicatat.** `ARCH-GAP-LAB-05` sudah menandainya pada revision 5; revision ini **memperbesarnya lagi**. Lihat `ARCH-GAP-LAB-06` |

**Invariant yang ditambahkan:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-32` | Satu pesanan Patologi Anatomi memiliki **paling banyak satu** laporan | `LAB-DEC-085` |
| `INV-33` | Sebuah nilai parameter hanya sah bila parameternya **berlaku bagi sekurang-kurangnya satu kategori** yang melekat pada pesanan itu | `LAB-DEC-086`, `LAB-DEC-087` |
| `INV-34` | Laporan **tidak dapat difinalkan** selama masih ada parameter wajib yang kosong. Himpunan wajibnya adalah **gabungan** dari seluruh kategori pesanan, **tanpa duplikasi** | `LAB-DEC-086`; `RULE-010`, `RULE-013` |
| `INV-35` | `FinalizedAt` terisi berarti laporan **terkunci dari penyuntingan biasa**; pengosongannya hanya lewat `Reopen`, dan setiap `Reopen` meninggalkan jejak | `LAB-DEC-088` |
| `INV-36` | **Nol status lifecycle** disimpan pada laporan PA | `LAB-DEC-080`, menggantikan `INV-29` pada scope ini |
| `INV-37` | Parameter atau kategori yang **dinonaktifkan** tidak dapat dipakai pada nilai baru, tetapi **tidak mengubah** laporan lama yang sudah menunjuknya | `LAB-DEC-086`; pola `INV-31` |
| `INV-38` | **Waktu Issued dan Waktu Efektif nol disimpan.** Keduanya diturunkan dari `FinalizedAt` dan `LabSpecimen.CollectedAt` | `LAB-DEC-092` |
| `INV-39` | Jenis pemeriksaan **tanpa pemetaan kategori** nol menyumbang parameter, dan sistem **nol menebak** kategorinya | `LAB-DEC-087`; `RULE-036` |
| `INV-40` | Konteks klinis pesanan ditulis **dokter pemesan**; patolog membacanya dan **tidak menulisnya** | `LAB-DEC-091` |

**Tindakan bisnis yang ditambahkan:**

| Tindakan | Wewenang | Menerbitkan fakta? |
|---|---|---|
| Menulis konteks klinis pesanan PA | Dokter pemesan | Tidak |
| Mengisi dan menyunting nilai parameter laporan | **Dokter Lab** (`LAB-DEC-090`) | Tidak |
| Menetapkan status temuan PA | Dokter Lab | Tidak |
| Menunjuk penanggung jawab analis | Dokter Lab | Tidak |
| **Memfinalkan** laporan | Dokter Lab | Tidak — **dan ini yang paling mudah salah dikira menerbitkan sesuatu** |
| **Membuka kembali** laporan yang sudah final | Dokter Lab | Tidak |

> **Nol di antaranya menerbitkan fakta ke Billing.** Titik kelayakan tagih tetap pada penerimaan
> wadah (`LAB-INH-009`..`012`). Memfinalkan laporan **nol** mengubah uang.

### A4.6 Model relasi

| Sumber | Tujuan | Makna | Kardinalitas | Wajib? | Lifecycle |
|---|---|---|---|---|---|
| `LAB-DC-001` Pesanan | `LAB-DC-043` Laporan PA | Satu pesanan PA menghasilkan satu laporan | 1 : 0..1 | Opsional sampai diisi | Laporan mati bersama pesanannya |
| `LAB-DC-001` Pesanan | `LAB-DC-049` Konteks Klinis | Konteks klinis melekat pada pesanan | 1 : 0..1 | Opsional pada penyimpanan; **wajib dibaca** patolog | Mati bersama pesanannya |
| `LAB-DC-043` Laporan | `LAB-DC-044` Nilai Parameter | Laporan berisi sejumlah nilai | 1 : 0..n | — | Nilai mati bersama laporannya |
| `LAB-DC-044` Nilai | `LAB-DC-045` Parameter | Nilai **menunjuk** parameter yang dikenal | n : 1 | **Wajib** | Data induk hidup lebih lama |
| `LAB-DC-045` Parameter | `LAB-DC-047` Keberlakuan | Parameter berlaku bagi sejumlah kategori | 1 : 1..n | Wajib — parameter tanpa kategori nol dapat dipakai | — |
| `LAB-DC-046` Kategori | `LAB-DC-047` Keberlakuan | Kategori memakai sejumlah parameter | 1 : 1..n | Wajib | — |
| `LAB-DC-021` Jenis Pemeriksaan | `LAB-DC-048` Pemetaan | Jenis pemeriksaan menunjuk satu kategori PA | 1 : 0..1 | **Opsional** — dan ketiadaannya bermakna (`INV-39`) | `BC-MD` pemilik katalog; pemetaannya milik `BC-LAB` |
| `LAB-DC-043` Laporan | `LAB-DC-050` Penanggung Jawab Analis | Laporan menyebut analis yang menyiapkan jaringan | n : 1 | Opsional | Dirujuk saja |

**Dua pola `S4a` yang tetap diwarisi**, dan alasannya tidak berubah: **penunjuk beserta
snapshot** disimpan berdampingan — penunjuk untuk menghitung, snapshot untuk membaca ulang
bertahun kemudian; dan **kapan dikerjakan** tetap terpisah dari **kapan diketik**.

### A4.7 Model lifecycle

**Nol status.** Seluruh pertanyaan dijawab dari fakta:

| Pertanyaan bisnis | Dijawab dari |
|---|---|
| Apakah laporannya sudah mulai diisi? | Ada sekurang-kurangnya satu nilai parameter |
| Apakah patolog sudah menyatakan selesai? | `FinalizedAt != null` |
| Apakah pernah dibuka kembali? | `ReopenCount > 0`, beserta jejak tiap kejadiannya |
| Kapan laporan diterbitkan? | **Diturunkan** dari `FinalizedAt` (`INV-38`) |
| Kapan bahannya diambil? | **Diturunkan** dari `LabSpecimen.CollectedAt` (`INV-38`) |
| Apakah laporannya **sah dikirim**? | **Tidak terjawab, dan memang belum boleh.** Itu rilis — `S4e`, tertahan `DEC-LAB-011` |

**Perpindahan yang dikenali:**

| Dari | Tindakan | Ke | Wewenang | Syarat | Jejak |
|---|---|---|---|---|---|
| Belum final | Mengisi dan menyunting nilai | Belum final | Dokter Lab | — | Perubahan nilai |
| Belum final | **Memfinalkan** | Final | Dokter Lab | Seluruh parameter wajib terisi (`INV-34`) | `FinalizedAt`, `FinalizedByUserId` |
| Final | Menyunting nilai | **ditolak** | — | — | — |
| Final | **Membuka kembali** | Belum final | Dokter Lab | — | `ReopenedAt`, pelaku, **alasan** |

> **`Reopen` di sini bukan koreksi hasil terrilis.** Selama laporan belum dirilis, membukanya
> kembali adalah penyuntingan biasa — dan itulah sebab `REC4-CONF-006` larut tanpa perlu
> diputuskan. Koreksi **sesudah rilis** tetap `S6`, dan `DEC-LAB-014` tetap terbuka di sana.

### A4.8 Tanggung jawab authorization

| Tanggung jawab | Pemegang | Bukti |
|---|---|---|
| Menulis konteks klinis pesanan | **Dokter pemesan** | `LAB-DEC-091`, `INV-40` |
| Mengisi, memfinalkan, membuka kembali laporan | **Dokter Lab** | `LAB-DEC-090` |
| Membaca dan mencetak | Dokter Lab **dan** Petugas Lab | `LAB-DEC-090` |
| Mengelola data induk parameter, kategori, dan pemetaan | Kepala instalasi | Pola `LabSpecimenType` |
| **Memvalidasi dan merilis** | **Di luar scope** — `S4e`, tertahan `DEC-LAB-011` | `LAB-DEC-088` |

> **`LAB-DEC-068` tetap utuh dan tidak bertabrakan dengan baris pertama tabel ini.** Ia mengatur
> tombol pada **menu Hasil** — Nota Lab, Label, Kirim ke Pasien — dan itu tetap dipegang Petugas
> Lab dan/atau Admin. Halaman **Detail Hasil** adalah layar yang berbeda.

### A4.9 Model audit dan histori

| Yang wajib terlacak | Alasan |
|---|---|
| Siapa memfinalkan, dan kapan | Ia pernyataan profesional seorang patolog atas diagnosis |
| **Setiap `Reopen` beserta alasannya** | Membuka kembali laporan yang sudah dinyatakan selesai adalah tindakan yang perlu dapat dijelaskan. `ReopenCount` saja **tidak cukup** — yang dibutuhkan riwayat per kejadian |
| Perubahan nilai parameter sesudah `Reopen` | Yang berubah sesudah dibuka kembali adalah **diagnosis**, bukan catatan operasional |
| Siapa menulis konteks klinis, dan kapan | Ia masukan dokter pemesan yang menjadi dasar penafsiran patolog |

> **Bentuk jejaknya sengaja tidak ditetapkan di sini** — riwayat per baris atau penandaan versi
> adalah keputusan perancangan blueprint. Yang **ditetapkan** adalah bahwa `Reopen` dan perubahan
> nilai sesudahnya **wajib dapat ditelusuri per kejadian**, bukan hanya dihitung.

### A4.10 Model integrasi

| Batas | Keadaan |
|---|---|
| Data induk tenaga kerja | **Dirujuk**, untuk penanggung jawab analis. Nol salinan |
| Katalog jenis pemeriksaan (`BC-MD`) | **Dirujuk** oleh pemetaan kategori. Katalognya nol disentuh dari `BC-LAB` |
| `HL7` | **Di luar scope** — `LAB-COORD-012`, dan `HL7` nol kemunculan di seluruh backend |
| Layanan terjemahan otomatis | **Di luar scope** — `LAB-COORD-013`, beserta izin privasinya |
| Alat laboratorium | **Nol** — `LAB-DEC-005` |
| Billing | **Nol** |

### A4.11 Dampak billing

**Tidak ada dampak charge yang diketahui.** `INV-09` tetap berlaku penuh.

### A4.12 Dampak keselamatan klinis

**Klinis, relevan terhadap keselamatan — dan satu perpindahannya kini berada di dalam scope.**

| Aspek | Keadaan |
|---|---|
| Aturan keselamatannya | ✅ Ditandatangani `DR-LAB-003` (`LAB-DEC-079`) |
| **Memfinalkan laporan** | **Di dalam scope**, dan ia pernyataan profesional atas sebuah diagnosis. Karena itu `INV-34` menolak finalisasi yang belum lengkap, dan jejaknya wajib |
| Validasi, rilis, nilai kritis, koreksi terrilis | **Di luar scope** |
| Penilaian kritis otomatis | **Nol** (`INV-28`). Status temuan PA dipilih **manual** (`LAB-DEC-094`) |
| Akibat yang perlu disadari | Laporan PA yang sudah **Final** tetap **belum dapat dirilis** sampai `DEC-LAB-011` dijawab. Tumpukannya bertambah, sama seperti Patologi Klinik sejak 2026-09-17 |

### A4.13 Gap arsitektur

| ID | Gap | Dampak | Pemilik |
|---|---|---|---|
| `ARCH-GAP-LAB-06` | **`AGG-LAB-01` membesar lagi.** Satu pesanan kini dapat memuat pemeriksaan, wadah, isolat, kepekaan antibiotik, konteks klinis, laporan PA, dan nilai parameternya sekaligus. `ARCH-GAP-LAB-05` sudah menandainya pada revision 5; revision ini menambah **empat** konsep transaksional lagi | Belum menimbulkan pertentangan invariant. **Wajib ditinjau saat `S4d`/`S4e` dirancang** | Tim pembangun sistem |
| `ARCH-GAP-LAB-07` | **Konteks klinis menyentuh alur pemesanan yang SUDAH BERJALAN.** `LAB-DEC-091` menetapkan keempat ruas diisi dokter pemesan — dan layar pemesanan beserta `POST /lab-orders/by-examinations` sudah dibangun dan dipakai. Menambahkannya berarti menyentuh jalur yang sedang hidup | **Bukan penahan**, tetapi biayanya nyata dan **tidak boleh ditemukan saat implementasi**. Ruasnya opsional pada penyimpanan, sehingga pesanan lama nol terdampak | Tim pembangun sistem |
| `DEC-LAB-016` | Lampiran gambar laporan PA | **`BLOCKING`** bagi bagian gambar; nol memblokir laporan narasinya | Platform + pemilik modul |
| `LAB-COORD-012` | Sumber data `HL7` | **`BLOCKING`** bagi ruas HL7 saja | Platform |
| `LAB-COORD-013` | Terjemahan otomatis + izin privasi | **`BLOCKING`** bagi cetak bilingual saja | Platform + pemilik modul |
| `S2b` | Atribut wadah khas PA — lokasi, pola, metode pengambilan | **`BLOCKING`** bagi bagian Informasi Specimen halaman ini; nol memblokir laporannya | Yoga Aji Pratama |

### A4.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY` untuk `S4c`**, dinyatakan **berdiri sendiri**.

| Yang dikirim | Yang dikecualikan |
|---|---|
| Laporan PA per pesanan beserta nilai parameternya, ketiga data induknya, pemetaan kategori, konteks klinis pesanan, status temuan, penanggung jawab analis, serta finalisasi dan pembukaan kembali | Lampiran gambar (`DEC-LAB-016`); ruas HL7 (`LAB-COORD-012`); cetak bilingual (`LAB-COORD-013`); Informasi Specimen lokasi/pola/metode (`S2b`); seluruh jalur validasi dan rilis (`S4e`) |

> **Keempat pengecualian itu bagian, bukan slice.** Laporan Patologi Anatomi tetap utuh dan dapat
> dipakai patolog tanpa satu pun di antaranya — ia menulis, menyatakan selesai, dan laporannya
> terbaca. Yang belum ada adalah **jalan keluarnya**, dan itu memang `S4e`.

### A4.15 Handoff

**Ke `design-business-module`:** `S4c` dengan bentuk barunya.

| Field | Nilai |
|---|---|
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY`, berdiri sendiri |
| Revision arsitektur | `LAB-DA-001` rev 7 |
| Konsep yang dibawa | `LAB-DC-043` sampai `LAB-DC-050` |
| Invariant yang dibawa | `INV-32` sampai `INV-40`; ditambah `INV-24`, `INV-28`, `INV-37` dari revision 5-6 |
| Yang **wajib** ikut direncanakan | **Tiga data induk beserta cara mengisinya** — parameter, kategori, dan keberlakuan; ditambah **pemetaan jenis pemeriksaan**, yang tanpa isinya nol pemeriksaan PA punya kategori dan **nol parameter akan muncul di layar** |
| Yang **wajib** dinyatakan sebagai biaya | `ARCH-GAP-LAB-07` — alur pemesanan yang sudah berjalan ikut tersentuh |
| Yang **tidak boleh** muncul | Status hasil lifecycle; tombol Rilis; penilaian kritis otomatis; ruas Waktu Issued/Efektif yang dapat diketik; lampiran gambar; ruas HL7; cetak bilingual |
| Kontrak yang wajib diamandemen | `LAB-API-v1` **`r25`** — `r24` bagian 19.3 sudah ditandai `superseded` |

**Ke `grill-me`:** nol butir tersisa untuk `S4c` yang dapat ditutup pemilik modul.

---

## A5. Revision 8 — Slice `S4` validasi dan rilis hasil Patologi Klinik (2026-09-24)

### A5.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S4`** — validasi dan rilis hasil **Patologi Klinik** saja, dipersempit `LAB-DEC-076`. `S4d`, `S4e`, `S5`, dan `S6` **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001-r8` bagian 0C: **`READY_FOR_DOMAIN_DESIGN` untuk desain saja** |
| Penahan pemakaian yang dibawa serta | `DEC-LAB-011` sisa (pemvalidasi kedua per shift), `DEC-LAB-017` (pemakaian sebelum `S5`), `DEC-LAB-018` (pemegang rilis), `LAB-COORD-016` (kode kewenangan di katalog Human Resource) |
| Bukti | Decisions rev 73; capability map rev 5; kontrak `LAB-API-v1` `r33`, `LAB-PERM-v1` rev 10, `LAB-STATE-v1` `r4` (approved 2026-09-24) |
| Snapshot kode | BE `ddeb5ed8`, FE `72607a087` |
| Baseline rujukan | **Tidak dipakai** — seluruh butir bersumber keputusan modul ini |

**Decision ID yang mengikat:** `LAB-DEC-003` empat mata, `LAB-DEC-017` hasil terdaftar di rekam
medis, `LAB-DEC-080` fakta bukan status, `LAB-DEC-120` perilis ≠ pemvalidasi, `LAB-DEC-135`
Draft/Final, `LAB-DEC-138` Kembalikan ke analis, `LAB-DEC-142`/`143` dua lapis per disiplin,
`LAB-DEC-146` izin hasil, `LAB-DEC-148` kredensial Human Resource, `LAB-DEC-150` hanya dokter.

### A5.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Validasi** | Pernyataan dokter berkewenangan laboratorium bahwa angka hasil **benar** — sesudah diperiksa terhadap gambaran klinis dan data pasien |
| **Rilis** (tercetak: *Otorisasi*) | Pernyataan orang kedua yang berwenang bahwa hasil yang sudah divalidasi **boleh dibaca** dokter pemesan dan menjadi dokumen klinis pasien |
| **Pemvalidasi** / **Perilis** | Orang yang melakukan kedua tindakan di atas. Pada hasil yang sama, keduanya **tidak boleh** orang yang sama |
| **Penunjukan kewenangan** | Kewenangan klinis per orang, per disiplin, per jenis tindakan, bermasa berlaku — **dicatat di Human Resource**, dibaca Laboratorium |
| **Dasar kewenangan** | Penunjukan mana yang berlaku saat seseorang memvalidasi atau merilis |
| **Snapshot peran** | Jabatan orang itu **pada saat** bertindak, disimpan bersama tindakannya supaya tidak ikut berubah kemudian |
| **Kembalikan ke analis** | Membatalkan validasi atas hasil yang **belum dirilis** sehingga hasil kembali Draft — berbeda dari *koreksi*, yang hanya berlaku sesudah rilis |
| **Antrean validasi** | **Cara menyajikan** hasil Final yang belum divalidasi — **bukan** konsep tersimpan |

### A5.3 Peta bounded context — perubahan

| ID | Nama | Tanggung jawab bagi `S4` | Hubungan |
|---|---|---|---|
| `BC-LAB` | Laboratorium | Pemilik tunggal fakta validasi, rilis, dan pengembalian | — |
| `BC-HR` | Human Resource — Credentialing | **Pemilik** penunjukan kewenangan dan katalog kodenya (`WfpClinicalPrivilege`, `MstClinicalPrivilegeCatalog`) | **Upstream** bagi `BC-LAB`; `BC-LAB` **hanya membaca** (`LAB-DEC-148`) — sejalan preseden Kamar Operasi |
| `BC-MRC` | Rekam Medis | **Pemilik** catatan keutuhan dokumen klinis (`MrcClinicalDocumentIntegrity`) | **Downstream** bagi `BC-LAB`: menerima pendaftaran dokumen hasil saat rilis (`LAB-DEC-017`, `LAB-COORD-002` disetujui) |
| `BC-PLAT` | Platform | Hak akses per aksi | Sudah ada; tidak berubah |

**Dua context baru disebut di dokumen ini, dan nol yang baru dibuat:** `BC-HR` dan `BC-MRC`
sudah berdiri di aplikasi. Yang baru hanya **hubungannya** dengan `BC-LAB`.

### A5.4 Katalog konsep domain — yang ditambahkan

| ID | Nama bisnis | Klasifikasi | Pemilik | Ownership | Invariant penting | Bukti |
|---|---|---|---|---|---|---|
| `LAB-DC-051` | **Validasi Hasil** | `VALUE_OBJECT` pada `LAB-DC-002` Pemeriksaan | `BC-LAB` | `Extend` | Pelaku, waktu, snapshot peran, dan — bila pelaku juga pengisi — alasan dari `LAB-DC-058`; **paling banyak satu yang berlaku** pada satu saat | `LAB-DEC-080`, `LAB-DEC-150` |
| `LAB-DC-052` | **Rilis Hasil** | `VALUE_OBJECT` pada `LAB-DC-002` | `BC-LAB` | `Extend` | Pelaku, waktu, snapshot peran; hanya sesudah validasi; pelaku ≠ pemvalidasi, **kecuali** pengecualian beralasan dari `LAB-DC-058` dengan penanda permanen | `LAB-DEC-080`, `LAB-DEC-120` |
| `LAB-DC-053` | **Pengembalian ke Analis** | `DOMAIN_EVENT` yang tercatat di riwayat | `BC-LAB` | `Extend` riwayat perpindahan | Hanya sebelum rilis; wajib beralasan dari daftar terkendali; **validasi yang dibatalkan tetap terbaca** di riwayat | `LAB-DEC-138` |
| `LAB-DC-054` | **Alasan Koreksi dan Pengembalian** | `REFERENCE_DATA` | `BC-LAB` | `New` | Daftar **satu** untuk pengembalian sebelum rilis dan koreksi sesudah rilis; kode unik; nonaktif tidak dipakai baris baru | `LAB-DEC-082`, `LAB-DEC-138`; pola `MstLabRejectionReason` |
| `LAB-DC-055` | **Penunjukan Kewenangan Klinis** | `EXTERNAL_CONTRACT` | **`BC-HR`** | `Adapter/View` | Berlaku hanya bila kodenya sesuai, statusnya aktif, dan tanggalnya dalam masa berlaku | `LAB-DEC-148`; `CAP-P14-09` |
| `LAB-DC-056` | **Kode Kewenangan Laboratorium** | `REFERENCE_DATA` | **`BC-HR`** | `Extend` pada katalog Human Resource — lewat `LAB-COORD-016` | Enam kode: validasi dan rilis × tiga disiplin. `S4` hanya memakai **dua** — validasi dan rilis Patologi Klinik | `LAB-DEC-143`, `LAB-DEC-148` |
| `LAB-DC-057` | **Dokumen Hasil Laboratorium** di rekam medis | `EXTERNAL_CONTRACT` | **`BC-MRC`** | `Extend` jenis dokumen — sudah disepakati `LAB-COORD-002` | **Tepat satu** pendaftaran per rilis; angka hasil **tidak** disalin | `LAB-DEC-017` |
| `LAB-DC-058` | **Alasan Pengecualian Empat Mata** | `REFERENCE_DATA` | `BC-LAB` | `New` | Daftar terkendali alasan ketika satu orang memegang dua peran pada hasil yang sama — misalnya *"Shift tunggal, tidak ada dokter lain bertugas"*. **Terpisah dari `LAB-DC-054`**: yang satu menjelaskan *kenapa kewenangan dirangkap*, yang lain *kenapa hasil diubah* — dua pertanyaan pelaporan yang berbeda | `LAB-DEC-003` butir 1; `LAB-DEC-120` butir 2 |
| `LAB-EV-01` | **Hasil Divalidasi** | `DOMAIN_EVENT` | `BC-LAB` | `New` | Terbit sekali per validasi yang berlaku | — |
| `LAB-EV-02` | **Hasil Dirilis** | `DOMAIN_EVENT` | `BC-LAB` | `New` | Memicu pendaftaran `LAB-DC-057` | — |
| `LAB-EV-03` | **Hasil Dikembalikan** | `DOMAIN_EVENT` | `BC-LAB` | `New` | Sama dengan `LAB-DC-053` | — |

#### Yang sengaja **tidak** dijadikan konsep

| Yang ditolak | Alasan |
|---|---|
| Status `Validated` dan `Released` pada lifecycle pemeriksaan | `LAB-DEC-080` — fakta, bukan status |
| Antrean validasi sebagai entity | Ia **penyajian** hasil Final yang belum divalidasi |
| Daftar pantau pengecualian sebagai entity | Ia **penyajian** validasi atau rilis yang berpenanda pengecualian — contoh BR-01: kepala instalasi memeriksanya keesokan pagi. Penandanya sudah tersimpan pada tindakannya; daftar tersendiri hanya menjadi salinan kedua yang bisa berselisih |
| Daftar penunjukan milik Laboratorium | `LAB-DEC-148` — dua sumber penunjukan pasti suatu hari berbeda |
| Aggregate "Validasi" tersendiri | Validasi adalah **bagian dari perjalanan pemeriksaan**; memisahkannya menciptakan dua sumber kebenaran atas satu kejadian — alasan yang sama dengan A3.6 |

### A5.5 Model aggregate — dan tinjauan ulang `ARCH-GAP-LAB-05`

**Nol aggregate baru.** Validasi dan rilis masuk `AGG-LAB-01` lewat `LAB-DC-002` Pemeriksaan.

`ARCH-GAP-LAB-05` meminta aggregate ini **ditinjau ulang saat validasi dan rilis dirancang**.
Jawaban tinjauannya:

| Pertanyaan | Jawaban |
|---|---|
| Apakah validasi satu pemeriksaan perlu mengunci seluruh pesanan? | **Tidak.** Setiap tindakan mengubah **satu** pemeriksaan, dan konsistensinya cukup dijaga per pemeriksaan |
| Invariant lintas pesanan apa yang tetap ada? | **Satu:** pemeriksaan pada pesanan atau wadah yang **dibatalkan atau gugur** tidak dapat divalidasi maupun dirilis (`INV-51`). Ia cukup diperiksa pada saat tindakan, di dalam transaksi yang sama |
| Apakah gap-nya ditutup? | **Menyempit, belum ditutup.** Pertumbuhan aggregate belum menimbulkan pertentangan invariant; tinjauan berikutnya saat `S6` dirancang, sebab koreksi sesudah rilis menyentuh versi hasil |

**Invariant yang ditambahkan:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-41` | Hanya hasil **Final** yang dapat divalidasi | `LAB-DEC-135` |
| `INV-42` | Pemvalidasi **bukan** pengisi hasil, kecuali pengecualian tercatat beserta alasan dan penanda permanen | `LAB-DEC-003` |
| `INV-43` | Perilis **bukan** pemvalidasi, kecuali pengecualian `LAB-DEC-003` tercatat beserta alasan dari `LAB-DC-058` dan penanda permanen yang **ikut tercetak**. **Inilah jalur pengecualian yang nyata pada Patologi Klinik** — pengisi (analis) dan pemvalidasi (dokter) tidak mungkin orang yang sama, tetapi pemvalidasi dan perilis mungkin: dokter tunggal pada malam hari | `LAB-DEC-120` butir 2, `LAB-DEC-003` |
| `INV-44` | Hanya hasil **tervalidasi** yang dapat dirilis | `LAB-INH-007` |
| `INV-45` | Pemvalidasi wajib **dokter berkewenangan laboratorium** (lapis jabatan) **dan** memegang penunjukan *validasi Patologi Klinik* yang aktif dalam masa berlakunya. Perilis wajib memegang penunjukan *rilis Patologi Klinik* | `LAB-DEC-142`, `143`, `148`, `150` |
| `INV-46` | Setiap validasi dan rilis menyimpan **snapshot peran** pelakunya pada saat itu | `LAB-DEC-150` butir 4 — validator `CONFIRMED`; perilis **`PROPOSED`**, lihat `ARCH-GAP-LAB-08` |
| `INV-47` | *Kembalikan ke analis* hanya sebelum rilis; hasil kembali Draft; validasi yang dibatalkan **tetap terbaca** di riwayat | `LAB-DEC-138` |
| `INV-48` | Reopen oleh analis **ditolak** sesudah hasil divalidasi | `LAB-DEC-135` butir 3 |
| `INV-49` | Hasil yang sudah **dirilis** tidak berubah kecuali lewat koreksi `S6` | `LAB-DEC-007` |
| `INV-50` | Setiap rilis mendaftarkan **tepat satu** dokumen hasil ke rekam medis | `LAB-DEC-017` |
| `INV-51` | Pemeriksaan pada pesanan atau wadah yang dibatalkan atau gugur tidak dapat divalidasi maupun dirilis | `INV-03` diperluas |

**Tindakan bisnis yang ditambahkan:**

| Tindakan | Wewenang | Menerbitkan |
|---|---|---|
| Memvalidasi | Pemegang penunjukan *validasi PK* yang lolos lapis jabatan | `LAB-EV-01` |
| Merilis | Pemegang penunjukan *rilis PK* | `LAB-EV-02` → pendaftaran rekam medis |
| Mengembalikan ke analis | Pemegang penunjukan validasi **atau** rilis PK | `LAB-EV-03` |

### A5.6 Model relasi

| Sumber | Tujuan | Makna | Kardinalitas | Lifecycle |
|---|---|---|---|---|
| `LAB-DC-002` Pemeriksaan | `LAB-DC-051` Validasi | Pemeriksaan divalidasi | 1 : 0..1 yang **berlaku**; validasi yang dibatalkan tinggal di riwayat | Hilang dari pemeriksaan saat dikembalikan, **tidak** dari riwayat |
| `LAB-DC-002` Pemeriksaan | `LAB-DC-052` Rilis | Pemeriksaan dirilis | 1 : 0..1 | Tetap selamanya pada rilis ini; koreksi `S6` menambah versi, bukan menghapus |
| `LAB-DC-051`/`052` | `LAB-DC-055` Penunjukan | Tindakan didasari satu penunjukan | n : 1 | **Snapshot** — penunjukan yang kemudian dicabut **tidak** mengubah validasi lama |
| `LAB-DC-052` Rilis | `LAB-DC-057` Dokumen rekam medis | Rilis menjadi dokumen klinis | 1 : 1 | Dokumen dikunci aturan rekam medis; koreksi memakai addendum (`LAB-DEC-020`) |
| `LAB-DC-053` Pengembalian | `LAB-DC-054` Alasan | Pengembalian beralasan | n : 1 | Alasan nonaktif tidak menghapus pengembalian lama |
| `LAB-DC-051`/`052` | `LAB-DC-058` Alasan pengecualian | Tindakan yang merangkap peran beralasan | n : 0..1 — terisi **hanya** bila pelaku merangkap | Alasan nonaktif tidak menghapus tindakan lama; penandanya tetap tercetak |

### A5.7 Model lifecycle — keadaan turunan, bukan status

| Dari | Tindakan | Ke | Siapa | Syarat |
|---|---|---|---|---|
| Final | Validasi | **Tervalidasi** | Pemvalidasi | `INV-41`, `42`, `45`, `51` |
| Tervalidasi | Rilis | **Dirilis** | Perilis | `INV-43`, `44`, `45`, `50`, `51` |
| Tervalidasi | Kembalikan ke analis | Draft | Pemvalidasi atau perilis | Alasan dari `LAB-DC-054`; `INV-47` |
| Final | Reopen | Draft | Analis | **Hanya sebelum validasi** — `INV-48` |
| Dirilis | Koreksi | — | — | **`S6`**, di luar slice ini |

**Tindakan tidak sah:** memvalidasi Draft; merilis tanpa validasi; memvalidasi hasil yang diisi
sendiri tanpa pengecualian; merilis hasil yang divalidasi sendiri tanpa pengecualian; Reopen
sesudah validasi; mengembalikan hasil yang sudah dirilis; bertindak atas pemeriksaan yang batal
atau gugur; bertindak dengan penunjukan yang ditangguhkan, dicabut, atau kedaluwarsa.

Label order *Dalam Pemeriksaan* dan *Selesai* (`LAB-DEC-135`) kini dapat diturunkan: *Selesai*
bila seluruh pemeriksaan yang tidak batal berada pada keadaan **Dirilis**.

### A5.8 Tanggung jawab authorization

| Tanggung jawab | Pemegang | Status bukti |
|---|---|---|
| Mengisi dan menyelesaikan hasil | Jabatan analis | `CONFIRMED` — `LAB-DEC-134`, `146` |
| Memvalidasi | Dokter berkewenangan laboratorium yang ditunjuk | `CONFIRMED` bentuknya; **isinya** dr. Bima sebagai pemegang pertama; pemegang kedua **`MISSING`** (`DEC-LAB-011`) |
| Merilis | Pemegang penunjukan rilis | **`MISSING`** — `DEC-LAB-018`. Arsitektur **tidak** menetapkan apakah wajib dokter |
| Menetapkan pemegang | dr. Bima, lewat kredensial Human Resource | `CONFIRMED` sebagai jawaban sebagian — `LAB-DEC-150` butir 2; konfirmasi tertulis diminta `LAB-REQ-014` |

### A5.9 Model audit dan histori

| Yang wajib terlacak | Alasan |
|---|---|
| Pemvalidasi, waktu, snapshot peran, alasan pengecualian bila ada | `LAB-DEC-150` butir 4, `LAB-DEC-003` |
| Perilis, waktu, snapshot peran, dan — bila ia juga pemvalidasi — alasan dari `LAB-DC-058` beserta penanda permanen | Baris *Otorisasi oleh* pada cetakan (`LAB-DEC-120`); penanda ikut tercetak dan tersimpan di riwayat yang tidak bisa diubah (BR-01 butir 2–3) |
| **Dasar kewenangan** — penunjukan mana yang berlaku saat bertindak | **`PROPOSED`.** Tanpanya, auditor yang bertanya *"atas dasar apa dr. X memvalidasi pada tanggal itu"* harus merangkai sendiri riwayat Human Resource yang bisa sudah berubah |
| Pengembalian: pelaku, waktu, alasan, **dan validasi yang dibatalkan** | `LAB-DEC-138` |

### A5.10 Model integrasi

| Batas | Produsen → konsumen | Sumber kebenaran | Sifat | Saat gagal |
|---|---|---|---|---|
| Penunjukan kewenangan | `BC-HR` → `BC-LAB` | `BC-HR` | Dibaca **saat tindakan**, tanpa salinan tetap | **Fail-closed:** data kewenangan tidak terbaca atau kosong → tindakan **ditolak** dengan alasan terbaca. Nol jalur pintas |
| Dokumen hasil | `BC-LAB` → `BC-MRC` | `BC-LAB` atas angka hasil; `BC-MRC` atas keutuhan dokumen | Keduanya pada basis data yang sama | **`PROPOSED`: atomik** — rilis dan pendaftarannya berhasil bersama atau gagal bersama. Lihat `ARCH-GAP-LAB-08` |
| Hak akses per aksi | `BC-PLAT` → `BC-LAB` | `BC-PLAT` | Sudah berjalan | Sudah berjalan |

**Idempotency.** Validasi atau rilis yang dikirim dua kali atas hasil yang sama ditolak pada
kiriman kedua; pendaftaran rekam medis **tepat satu** per rilis (`INV-50`).

### A5.11 Dampak billing

**Tidak ada dampak charge yang diketahui.** Kelayakan tagih terbit saat wadah dinyatakan layak
(`LAB-INH-009`), bukan saat validasi maupun rilis.

### A5.12 Dampak keselamatan klinis

**Relevan terhadap keselamatan.** Batas yang dibuat eksplisit:

| Risiko | Penjaga dalam arsitektur | Yang tetap di luar arsitektur |
|---|---|---|
| Salah ketik lolos | Empat mata `INV-42`; perilis ketiga `INV-43` | — |
| Orang tanpa kompetensi mengesahkan hasil | Dua lapis `INV-45`; fail-closed pada data kewenangan | Isi daftar pemegang — `DEC-LAB-011`, `DEC-LAB-018` |
| Hasil kritis dirilis tanpa jaring pelaporan | — | **`DEC-LAB-017`** — keputusan klinis, bukan arsitektur |
| Hasil kritis malam hari tanpa pemvalidasi | — | **`DEC-LAB-011` sisa** |

### A5.13 Gap arsitektur

| ID | Gap | Dampak | Pemilik |
|---|---|---|---|
| `ARCH-GAP-LAB-05` | Aggregate pesanan membesar — **ditinjau ulang** A5.5 | Menyempit; tinjau lagi saat `S6` | Tim pembangun sistem |
| `ARCH-GAP-LAB-08` | **Lima** usulan arsitektur yang belum dikonfirmasi: (1) snapshot peran **perilis**; (2) penyimpanan **dasar kewenangan**; (3) rilis-plus-pendaftaran rekam medis yang **atomik**; (4) **pengelola** daftar `LAB-DC-058` — *usulan:* kepala instalasi lewat layar pengelolaan dan data awal disiapkan pada rilis, mengikuti pola `LAB-DEC-019` seperti yang **ditetapkan** `LAB-DEC-082` bagi `LAB-DC-054`; `LAB-DEC-003` sendiri hanya menyebut *"alasan terkendali"*; (5) **bunyi penanda** saat pemvalidasi juga merilis — `LAB-DEC-003` hanya merumuskan *"divalidasi oleh pengisi sendiri"*, yang menggambarkan pasangan pengisi–pemvalidasi; *usulan:* *"Dirilis oleh pemvalidasi sendiri"* | `NON_BLOCKING_STANDARD` — kelimanya dapat ditetapkan desain dan disetujui lewat kontrak. Butir 5 **tercetak pada dokumen klinis**, sehingga persetujuan kontraknya wajib menyebut bunyinya kata per kata. **✅ Ditutup 2026-09-25:** kelimanya ditetapkan `02-backend-architecture.md` 20.10 butir 1-5 dan **disetujui** Yoga Aji Pratama bersama kontrak `EPIC-LAB-15` — butir 5 kata per kata | Desain `S4` + persetujuan kontrak |
| `ARCH-GAP-LAB-09` | **Pembatalan pemeriksaan sesudah rilis.** Arsitektur **menolaknya** — dan penolakan ini **diturunkan**, bukan dipilih: `LAB-DEC-138` menyatakan hasil yang sudah dirilis *"tetap hanya lewat koreksi"*, `LAB-DEC-007` menetapkan siapa yang mengoreksi, dan `LAB-DEC-063` sudah menolak pembatalan **pesanan** pada `InProcess` dan `Completed`. **Yang tetap terbuka dan wajib terlihat:** `LAB-DEC-049` membiarkan pembatalan **pemeriksaan** terbuka *"sesudah kelayakan ditetapkan"* tanpa menyebut batas atasnya — ditulis sebelum rilis dirancang. Contoh yang belum terjawab: pemeriksaan salah pasien yang **sudah dirilis** — ditarik sebagai koreksi `S6`, atau dibatalkan? *(Revision 8 semula merujuk `DEC-LAB-014`; rujukan itu keliru — `DEC-LAB-014` hanya memuat tiga pertanyaan klinis tentang koreksi)* | Tidak memblokir `S4`: arah yang aman sudah berlaku. Wajib dijawab **sebelum `S6` dirancang** — dicatat sebagai **`DEC-LAB-019`** (decisions rev 74) | Yoga Aji Pratama, lewat `grill-me` saat `S6` dibuka |

### A5.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY` untuk `S4` — desain saja.** Ownership jelas (`BC-LAB` pemilik
fakta, `BC-HR` dan `BC-MRC` dibaca dan diberi), lifecycle dan invariant terwakili, dampak billing
nol, dampak keselamatan eksplisit, dan lima usulan yang tersisa (`ARCH-GAP-LAB-08`) tidak memblokir
bentuk.

**Pemakaian nyata tetap tertahan:** `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`,
`LAB-COORD-016`. Desain dan roadmap `S4` **wajib** membawanya ke Definition of Done dan menandai
task rilisnya `BLOCKED`.

### A5.15 Handoff

**Ke `design-business-module`:**

| Field | Nilai |
|---|---|
| Slice | `S4` validasi dan rilis hasil Patologi Klinik |
| Kesiapan | `DOMAIN_ARCHITECTURE_READY` — desain saja |
| Revision arsitektur | `LAB-DA-001` rev 8 |
| Konsep | `LAB-DC-051`..`LAB-DC-058`, `LAB-EV-01`..`LAB-EV-03` |
| Invariant | `INV-41`..`INV-51` |
| Usulan yang wajib ditandai usulan | `ARCH-GAP-LAB-08` kelima butirnya — butir 5 (bunyi penanda) disetujui kata per kata |
| Yang **wajib ditolak** tanpa diputuskan ulang | Pembatalan pemeriksaan sesudah rilis — `ARCH-GAP-LAB-09` |
| Yang **tidak boleh** muncul | Status hasil baru; analis sebagai pemvalidasi; daftar penunjukan milik Laboratorium; jalur pintas saat data kewenangan kosong; formulir pelaporan kritis (`S5`); koreksi sesudah rilis (`S6`) |
| Yang **wajib** ikut direncanakan | Data induk `LAB-DC-054` dan `LAB-DC-058` **beserta pengisiannya** — tanpa isi, *Kembalikan ke analis* dan jalur pengecualian malam hari tidak dapat dipakai sama sekali |

---

## A6. Revision 9 — Slice `S4d-1` validasi dan rilis hasil Mikrobiologi (2026-09-25)

**A6 memperluas A5, bukan menggantikannya.** Seluruh konsep, invariant, lifecycle, integrasi,
dan batas `BC-HR`/`BC-MRC` pada A5 berlaku **apa adanya** bagi Mikrobiologi; yang ditulis di bawah
hanya yang **berbeda** atau **bertambah**. Menyalin ulang A5 akan membuat dua salinan yang pasti
suatu hari berselisih.

### A6.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S4d-1`** — validasi dan rilis hasil **Mikrobiologi** yang **tidak** berkualifikasi `Sementara`. `S4d-2` (hasil `Sementara`) dan `S4e` **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001-r9` bagian 0D: **`READY_FOR_DOMAIN_DESIGN`**, dinyatakan **independen** dari `S4d-2` |
| Penahan pemakaian yang dibawa serta | `DEC-LAB-017` sejenis (pemilik `DR-LAB-002`); dua pemegang validasi Mikrobiologi tercatat (`LAB-DEC-152`); `LAB-COORD-016`; `LAB-OPEN-044` |
| Bukti | Decisions rev 76; `LAB-EVD-010`; capability map rev 5; `LAB-DA-001` rev 8 bagian A5; rancangan `S4` yang sudah disetujui (`02-backend-architecture.md` bagian 20) |
| Snapshot kode | BE `ddeb5ed8`, FE `72607a087` |
| Baseline rujukan | **Tidak dipakai** |

**Decision ID yang mengikat, di luar yang mengikat A5:** `LAB-DEC-085` hasil Mikrobiologi **per
pemeriksaan**, `LAB-DEC-097` Final bukan rilis, `LAB-DEC-106` konsultasi adalah fakta, `LAB-DEC-114`
kualifikasi dicetak, `LAB-DEC-120` baris cetak *Petugas Otorisasi* dan *Validasi oleh*,
`LAB-DEC-146` pengisi hasil Mikrobiologi adalah analis, `LAB-DEC-152` pemegang dan larangan lintas
disiplin, `LAB-DEC-153` perilis tidak wajib dokter.

### A6.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Hasil Mikrobiologi berstruktur** | Satu kesatuan: status temuan, isolat beserta organismenya, dan antibiogram. **Divalidasi dan dirilis sebagai satu hasil**, bukan per isolat |
| **Kualifikasi hasil** | Nilai yang dicetak pada baris *HASIL YANG DIPEROLEH* — `Definitif` atau `Sementara` (`LAB-DEC-114`). **Boleh kosong** (`LAB-VAL-v1` `r10` 12.2) |
| **Konsultan** | Pihak yang diajak berkonsultasi atas hasil (`LAB-DEC-106`, `LAB-DEC-119`). **Bukan** pemvalidasi dan **bukan** perilis |

**Perbedaan makna yang wajib dijaga:** *Definitif* adalah **kualifikasi isi hasil**; *Tervalidasi*
dan *Dirilis* adalah **pengesahan**. Hasil `Definitif` yang belum divalidasi **belum sah**; hasil
tervalidasi tidak otomatis `Definitif`.

### A6.3 Peta bounded context — perubahan

**Nol.** `BC-LAB`, `BC-HR`, dan `BC-MRC` dengan hubungan A5.3. Yang bertambah hanya **dua kode**
Mikrobiologi di katalog Human Resource — bagian dari keenam kode `LAB-DC-056` yang sudah dirancang.

### A6.4 Katalog konsep domain

**Nol konsep baru.** `LAB-DC-051`..`LAB-DC-058` dan `LAB-EV-01`..`LAB-EV-03` dipakai apa adanya:

| Konsep | Yang berbeda pada Mikrobiologi |
|---|---|
| `LAB-DC-051` Validasi, `LAB-DC-052` Rilis | Melekat pada `LAB-DC-002` Pemeriksaan Mikrobiologi — per pemeriksaan (`LAB-DEC-085`) — dan mencakup **seluruh** hasil berstruktur |
| `LAB-DC-055` Penunjukan, `LAB-DC-056` Kode | Dua kode **Mikrobiologi**; kode Patologi Klinik **tidak berlaku** (`LAB-DEC-152`) |
| `LAB-DC-057` Dokumen rekam medis | Satu dokumen per pemeriksaan Mikrobiologi yang dirilis |
| `LAB-DC-054`, `LAB-DC-058` Daftar alasan | **Daftar yang sama** — bukan daftar per disiplin. *Sampel tertukar* adalah kejadian yang sama di mana pun |

**Yang sengaja tidak dijadikan konsep:**

| Yang ditolak | Alasan |
|---|---|
| Validasi per isolat atau per baris antibiogram | Hasil Mikrobiologi melekat **per pemeriksaan** (`LAB-DEC-085`); dokter memvalidasi satu kesimpulan biakan, bukan potongannya. Validasi per isolat membuat hasil *setengah sah* |
| Status `Definitif` sebagai tahap lifecycle | `LAB-DEC-114` — ia nilai isi hasil, bukan status (`LAB-DEC-080`) |
| Persetujuan konsultan sebagai syarat validasi | `LAB-DEC-106` — konsultasi adalah fakta opsional, bukan izin |
| Menyamakan rilis dengan persetujuan pengiriman ke pasien | Pengiriman ke pasien bergerbang sendiri (`LAB-DEC-139`) dan persetujuan Profesornya masih `LAB-OPEN-029`. **Rilis membuat hasil terbaca dokter pemesan dan menjadi dokumen rekam medis; ia tidak mengirim apa pun kepada pasien** |

### A6.5 Model aggregate

**Nol aggregate baru.** Mikrobiologi tetap di `AGG-LAB-01` lewat `LAB-DC-002`, seperti A5.5.
`ARCH-GAP-LAB-05` dan `ARCH-GAP-LAB-06` **tidak memburuk**: validasi dan rilis tetap menyentuh
**satu** pemeriksaan per tindakan, dan isolat serta antibiogram sudah menjadi bagian aggregate yang
sama sejak `S4b`.

**Invariant yang ditambahkan:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-52` | Hasil Mikrobiologi berkualifikasi **`Sementara`** **tidak dapat** divalidasi maupun dirilis — sampai `DEC-LAB-020` dijawab | `LAB-RCG-001-r9` bagian 0D.5 |
| `INV-53` | Validasi dan rilis Mikrobiologi mencakup **seluruh** hasil berstruktur sebagai satu kesatuan; isolat dan antibiogram hasil yang tervalidasi atau dirilis **tidak berubah** kecuali lewat *Kembalikan* sebelum rilis atau koreksi `S6` sesudahnya | `LAB-DEC-085`; `VAL-120` sudah menolak simpan hasil selama `FinalizedAt` terisi |

**Invariant A5 yang berlaku dengan pembacaan per disiplin:** `INV-45` — pemvalidasi wajib dokter
berkewenangan laboratorium **dan** memegang kode validasi **Mikrobiologi**; perilis memegang kode
rilis **Mikrobiologi**. `INV-42` — pengisi hasil Mikrobiologi adalah analis (`LAB-DEC-146`),
sehingga seperti Patologi Klinik, jalur pengecualian yang nyata ada pada **rilis** oleh pemvalidasi
yang sama (`INV-43`).

### A6.6 Model relasi

**Nol relasi baru.** A5.6 berlaku. Satu penegasan: isolat dan baris kepekaan antibiotik **tidak**
punya relasi sendiri ke validasi maupun rilis — mereka disahkan **lewat** pemeriksaannya.

### A6.7 Model lifecycle

A5.7 berlaku, dengan **satu syarat tambahan** pada kedua perpindahan:

| Dari | Tindakan | Ke | Syarat tambahan bagi Mikrobiologi |
|---|---|---|---|
| Final | Validasi | Tervalidasi | Kualifikasi **bukan** `Sementara` (`INV-52`) |
| Tervalidasi | Rilis | Dirilis | Sama |

**Hasil `Sementara` yang ingin disahkan** hari ini hanya punya satu jalan: analis membuka kembali
(Reopen), mengubah kualifikasinya menjadi `Definitif` **bila memang sudah definitif**, lalu Final
ulang. **Tidak ada jalan untuk mengesahkan hasil yang benar-benar masih sementara** — itulah
`DEC-LAB-020`.

**Contoh:**

> Senin hasil kultur urin Final dengan kualifikasi `Sementara`: *tumbuh kuman batang Gram negatif,
> identifikasi menyusul*. dr. Contoh menekan Validasi dan ditolak: *"Hasil Mikrobiologi sementara
> belum dapat divalidasi."* Rabu identifikasinya selesai — *Escherichia coli*, lengkap dengan
> antibiogram. Analis membuka kembali, mengisi isolat dan antibiogram, mengubah kualifikasi menjadi
> `Definitif`, dan Final ulang. dr. Contoh memvalidasi; perilis merilis. **Yang tercatat di rekam
> medis hanya hasil Rabu** — hasil Senin tidak pernah keluar dari laboratorium lewat sistem.

**Label order** (`resultProgress`, A5.7): order Mikrobiologi *Selesai* bila seluruh pemeriksaan
tidak batalnya dirilis. Pemeriksaan yang masih `Sementara` **menahan** label itu — dan memang
seharusnya, sebab hasilnya belum akhir.

### A6.8 Tanggung jawab authorization

| Tanggung jawab | Pemegang | Status bukti |
|---|---|---|
| Mengisi hasil, Final, Reopen | Jabatan analis (`LAB-DEC-146`) | `CONFIRMED` — sudah berjalan sejak `S4b` |
| Memvalidasi | Dokter berkewenangan laboratorium yang ditunjuk validasi **Mikrobiologi**: dr. Nabila Rahmawati, Sp.MK, dan pemegang tambahan yang ditetapkan | `CONFIRMED` — `LAB-DEC-152` |
| Merilis | Pemegang kode rilis Mikrobiologi — dokter **atau** pejabat non-dokter | `CONFIRMED` bentuknya — `LAB-DEC-153`; jabatan calonnya `LAB-OPEN-044` |
| Mencatat konsultasi | Pemegang izin hasil (`LAB-DEC-106`) | `CONFIRMED` — **bukan** tindakan pengesahan |
| Melintas disiplin | **Dilarang** — pemegang Patologi Klinik tidak memvalidasi Mikrobiologi | `CONFIRMED` — `LAB-DEC-152`, `AC-241` |

### A6.9 Model audit dan histori

A5.9 berlaku apa adanya. **Satu tambahan:** kualifikasi hasil pada saat validasi dan rilis
**sudah** terkunci bersama hasil (`VAL-120`), sehingga tidak dibutuhkan salinan kualifikasi
tersendiri pada catatan validasi.

### A6.10 Model integrasi

| Batas | Yang berbeda dari A5.10 |
|---|---|
| Penunjukan kewenangan (`BC-HR`) | Kode **Mikrobiologi**; aturan menilai baris dan fail-closed **sama persis** |
| Dokumen hasil (`BC-MRC`) | Satu dokumen per **pemeriksaan** Mikrobiologi yang dirilis; atomik dengan rilisnya. **Tepat satu** — rilis kedua atas pemeriksaan yang sama tidak ada pada `S4d-1` |
| Cetakan Mikrobiologi | Ruas *Petugas Otorisasi* dan *Validasi oleh* yang hari ini **sengaja kosong** (`LAB-DEC-120`; `LabMicrobiologyResultService.cs:372-381`) **terisi** dari fakta rilis dan validasi. `IsReleased` pada respons Mikrobiologi kini bernilai sebenarnya — **`Extend`**, bukan konsep baru |

### A6.11 Dampak billing

**Tidak ada dampak charge yang diketahui** — sama dengan A5.11.

### A6.12 Dampak keselamatan klinis

**Relevan terhadap keselamatan.**

| Risiko | Penjaga dalam arsitektur | Yang tetap di luar arsitektur |
|---|---|---|
| Hasil sementara disahkan seolah akhir | `INV-52` — ditolak, fail-closed | Apakah hasil sementara **boleh** keluar — `DEC-LAB-020` |
| Hasil **tanpa** kualifikasi disahkan padahal sebenarnya sementara | Pemvalidasi dokter Sp.MK membaca hasilnya sebelum mengesahkan | **`ARCH-GAP-LAB-10`** |
| Pemvalidasi tanpa kompetensi Mikrobiologi | `INV-45` per disiplin; `AC-241` | Isi daftar pemegang tambahan — data |
| Hasil kritis Mikrobiologi dirilis tanpa pelaporan tercatat | — | **`DEC-LAB-017` sejenis.** Penanda kritis Mikrobiologi **sudah** menyala di layar hari ini (`CAP-P14-12`), sedangkan formulir pelaporannya `S5` |
| Antibiotik empiris tanpa dasar tertulis karena hasil hari pertama tidak dapat keluar | — | `DEC-LAB-020`. **Nol kemunduran** — hari ini tidak satu pun hasil Mikrobiologi dapat dirilis |

### A6.13 Gap arsitektur

| ID | Gap | Dampak | Pemilik |
|---|---|---|---|
| `ARCH-GAP-LAB-10` | **Hasil Mikrobiologi tanpa kualifikasi** — `resultQualifier` kosong — diperlakukan **bukan `Sementara`**, sehingga **dapat** divalidasi dan dirilis. Mengikuti batas gerbang 0D (*"tidak berkualifikasi `Sementara`"*) dan alasan `r10` 12.2 membiarkan ruas itu opsional: ada bentuk cetak yang belum pernah terlihat, yang mungkin memang tidak memuat baris kualifikasi. **Tafsiran sebaliknya** — kosong dianggap sementara — akan membuat setiap hasil tanpa kualifikasi tidak pernah dapat dirilis | `PROPOSED`, `NON_BLOCKING_STANDARD` — bila dibalik, yang berubah satu aturan (`bukan Sementara` → `Definitif`), bukan bentuk data | **Disarankan ikut ditanyakan bersama `DEC-LAB-020`** kepada `DR-LAB-002` |
| `ARCH-GAP-LAB-05`, `ARCH-GAP-LAB-06` | Aggregate pesanan membesar | Tidak memburuk (A6.5) | Tim pembangun sistem |

### A6.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY` untuk `S4d-1` — desain saja.** Nol konsep, nol aggregate, nol
relasi baru; dua invariant bertambah (`INV-52`, `INV-53`); satu usulan yang wajib ditandai usulan
(`ARCH-GAP-LAB-10`). Dampak billing nol; dampak keselamatan eksplisit.

**Tetap tertahan:** `S4d-2` (`DEC-LAB-020`) dan `S4e` (`DEC-LAB-021`) — **tidak** dirancang.
**Pemakaian nyata `S4d-1`** tertahan `DEC-LAB-017` sejenis, dua pemegang validasi Mikrobiologi
tercatat, `LAB-COORD-016`, dan `LAB-OPEN-044`.

### A6.15 Handoff

**Ke `design-business-module`:**

| Field | Nilai |
|---|---|
| Slice | `S4d-1` validasi dan rilis hasil Mikrobiologi yang bukan `Sementara` |
| Kesiapan | `DOMAIN_ARCHITECTURE_READY` — desain saja |
| Revision arsitektur | `LAB-DA-001` rev 9 |
| Cara merancang | **Perluas bagian 20 `02-backend-architecture.md` dan kontrak `r34`/`r12`/rev 11/`r5`/`INT r4`**, jangan merancang ulang. Yang berubah pada `r34`: `VAL-126` tidak lagi menolak Mikrobiologi; antrean validasi menerima disiplin Mikrobiologi; `resultProgress` berlaku juga pada daftar Pemeriksaan Mikrobiologi |
| Konsep | `LAB-DC-051`..`LAB-DC-058`, `LAB-EV-01`..`LAB-EV-03` — nol baru |
| Invariant | `INV-41`..`INV-53` |
| Usulan yang wajib ditandai usulan | `ARCH-GAP-LAB-10` |
| Yang **tidak boleh** muncul | Validasi atau rilis hasil `Sementara`; rilis kedua atas pemeriksaan yang sama; validasi per isolat; konsultasi sebagai syarat validasi; rilis yang mengirim ke pasien; pemvalidasi lintas disiplin; daftar alasan terpisah per disiplin |
| Yang **wajib** ikut direncanakan | Dua kode Mikrobiologi di katalog Human Resource (`LAB-COORD-016`) dan ruas cetak *Petugas Otorisasi*/*Validasi oleh* Mikrobiologi |

---

## A7. Revision 10 — `S16a` tiga laporan operasional (2026-09-25)

**Bagian ini tidak menambah satu pun konsep yang tersimpan.** Ketiga laporan adalah **pandangan baca**
atas fakta yang sudah dimiliki `BC-LAB`. Yang dirancang di sini adalah **arti** setiap angka — dari
fakta mana ia dihitung dan pada tanggal apa — supaya angka yang sama tidak pernah dihitung dua cara.

### A7.0 Pembukuan yang tertunda — `INV-54`

`02-backend-architecture.md` 22.0 mengusulkan invariant penyelesaian order dicatat pada revisi
arsitektur berikutnya. Dicatat di sini, tanpa mengubah rancangannya:

| Invariant | Isi | Dasar |
|---|---|---|
| `INV-54` | Pesanan tidak boleh `Completed` selama masih ada pemeriksaan yang tidak batal dan tidak gugur yang **belum dirilis**. Pemeriksaan tanpa jalur validasi menahan pesanan | `LAB-DEC-154`; kontrak `r36`/`r14`/`r7` **approved**; `BE-LAB-81` |

### A7.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S16a`** — jumlah pemeriksaan, angka penolakan sampel, waktu penyelesaian (TAT). **`S16b`** (delapan laporan lain) **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001-r11` bagian 0F: **`READY_FOR_DOMAIN_DESIGN`**, independen dari `S16b` |
| Decision ID yang mengikat | `LAB-DEC-159` (tiga definisi), `LAB-DEC-160` (pembaca), `LAB-DEC-155` (hasil resmi = Tervalidasi dan Dirilis), `LAB-DEC-071` (rentang tanggal inklusif), `LAB-DEC-080` (fakta, bukan status); `AC-17`, `AC-250`..`AC-253` |
| Bukti | Decisions rev 81; capability map rev 6; kode dibaca pada **BE `84383f64`**, **FE `2083ff36a`** |
| Impact scan | **Dijalankan** karena kedua SHA bergeser dari `cfafad8d`/`0bcd15724`. Backend 73 commit dan frontend 38 commit: **nol berkas source Laboratorium**; `Program.cs` dan `ApplicationDbContext` tidak memuat baris Laboratorium yang berubah. Commit `334a69aa` hanya dokumen blueprint |
| Baseline rujukan | **Tidak dipakai** — ketiga definisi sudah diputuskan pemilik modul |

### A7.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Tanggal operasional** | Tanggal menurut jam dinding rumah sakit — **WIB** (`Asia/Jakarta`) — bukan tanggal UTC. Hasil yang dirilis 1 Oktober pukul 06.30 WIB tercatat 30 September pukul 23.30 UTC, tetapi **masuk hitungan 1 Oktober** |
| **Periode laporan** | Rentang tanggal operasional dengan **awal dan akhir inklusif** (`LAB-DEC-071`). Periode 1-30 September memuat seluruh kejadian 1 September 00.00 WIB sampai 30 September 23.59 WIB |
| **Keputusan kelayakan** | Satu keputusan atas satu wadah — **layak** atau **tidak layak** — pada satu waktu. Ditandai waktunya dan, bila tidak layak, alasannya |
| **Waktu penyelesaian (TAT)** | Selang dari **saat wadah yang melayani pemeriksaan dinyatakan layak** sampai **hasil pemeriksaan itu dirilis** |

**Perbedaan makna yang wajib dijaga:** *jumlah pemeriksaan* pada laporan ini menghitung **hasil
resmi**, sedangkan Billing menagih pada saat **layak tagih**. Pemeriksaan yang layak tagih 30 September
dan dirilis 1 Oktober masuk tagihan September **dan** laporan Oktober — dua angka yang sengaja
berbeda, bukan selisih yang harus direkonsiliasi.

### A7.3 Peta bounded context — perubahan

**Nol.** Seluruh data milik `BC-LAB`. `BC-PLAT` hanya menyediakan pemeriksaan hak akses. **Nol** baca
dari `BC-BIL`, `BC-REG`, `BC-MRC`, maupun modul klinis — itulah yang membedakan `S16a` dari `S16b`.

### A7.4 Katalog konsep domain

| ID | Nama | Klasifikasi | Context | Ownership | Identitas | Peran | Bukti |
|---|---|---|---|---|---|---|---|
| `LAB-DC-059` | **Periode Laporan** | `VALUE_OBJECT` | `BC-LAB` | `Existing` — penentu rentang yang sudah ada | Tanpa identitas; sama bila awal dan akhirnya sama | Batas setiap laporan | `LabQueryDateRange.cs` (inklusif, `LAB-DEC-071`); `Helpers/AppDateTimeHelper.cs#ToUtc` membaca tanggal polos sebagai **WIB** |
| `LAB-DC-060` | **Laporan Jumlah Pemeriksaan** | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` atas `LAB-DC-002` dan `LAB-DC-052` | Tanpa identitas; dihitung saat diminta | Angka volume | `LAB-DEC-159` butir 2 |
| `LAB-DC-061` | **Laporan Penolakan Wadah** | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` atas `LAB-DC-003` dan `LAB-DC-005` | Sama | Angka mutu pra-analitik | `LAB-DEC-159` butir 3 |
| `LAB-DC-062` | **Laporan Waktu Penyelesaian** | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` atas `LAB-DC-002` dan `LAB-DC-052` | Sama | Angka kecepatan | `LAB-DEC-159` butir 4; `AC-17` |

**Fakta yang dibaca — seluruhnya sudah ada atau sudah dirancang, nol yang dibuat untuk laporan:**

| Fakta | Milik konsep | Keadaan pada `84383f64` |
|---|---|---|
| Waktu rilis | `LAB-DC-052` Rilis Hasil | **Dirancang, belum dibangun** — kolom `ReleasedAt`, `BE-LAB-70` |
| Status pemeriksaan (batal, gugur) | `LAB-DC-002` | Ada — `LabExaminationStatus` |
| Saat wadah pemeriksaan dinyatakan layak | `LAB-DC-002` | Ada — `LabExamination.ChargeEligibleAt`, diisi **dengan nilai waktu yang sama** dengan `DecidedAt` wadahnya ketika wadah diterima (`LabSpecimenService.cs:603`, `:611-619` lewat `MoveExaminationsAsync:442`) |
| Kesegeraan cito/rutin per pemeriksaan | `LAB-DC-002` | Ada — `LabExamination.Urgency` (`S1a`) |
| Disiplin | `LAB-DC-001` | Ada — diturunkan dari katalog (`LAB-DEC-048`) |
| Waktu dan hasil keputusan kelayakan | `LAB-DC-003` | Ada — `DecidedAt` diisi saat diterima **dan** saat ditolak (`LabSpecimenService.cs:603`, `:746`); `RejectionReasonId`/`RejectionReasonCode` hanya terisi saat ditolak |
| Alasan penolakan | `LAB-DC-005` | Ada — `MstLabRejectionReason` (`S11`) |

### A7.5 Invariant

Laporan tidak menulis apa pun, sehingga **nol aggregate baru** dan nol batas konsistensi. Yang dijaga
adalah **arti angkanya**:

| Invariant | Isi | Contoh |
|---|---|---|
| `INV-55` | Sebuah pemeriksaan dihitung **tepat sekali**, pada **tanggal operasional rilisnya**, dan hanya bila ia punya rilis. Pemeriksaan batal atau gugur tidak pernah dihitung — mereka tidak pernah dirilis, dan rilis tidak dapat dibatalkan (`VAL-143`) | Kalium dipesan 30 September, dirilis 1 Oktober 06.30 WIB → hitungan **Oktober** |
| `INV-56` | Angka penolakan = keputusan **tidak layak** ÷ **seluruh keputusan kelayakan**, keduanya menurut **tanggal operasional keputusan**. Wadah pengganti adalah wadah **baru** dengan keputusannya sendiri | Satu tabung hemolisis ditolak, penggantinya diterima → **dua** keputusan, **satu** penolakan. Rincian per alasan: *hemolisis* 1 |
| `INV-57` | TAT dihitung dari `ChargeEligibleAt` pemeriksaan sampai rilisnya — **titik mulai yang sama** dengan daftar pantau keterlambatan cito hari ini (`LabWorklistService.cs`: tenggat = `ChargeEligibleAt` + batas waktu). **Satu rumus dipakai bersama**; laporan tidak boleh punya rumus kedua | Kalium cito layak 08.00, dirilis 09.10 → **70 menit**. Batas cito 60 menit → terlambat **baik** di laporan **maupun** di daftar pantau |

**Akibat `INV-57` pada pengambilan ulang, dan kenapa itu sesuai keputusan.** Pengambilan ulang
**membuat pemeriksaan baru** pada wadah pengganti (`LabSpecimenService.cs` `RequestRecollectionAsync`),
dan pemeriksaan lama digugurkan. TAT pemeriksaan baru mulai dari **wadah pengganti dinyatakan layak**.
Waktu yang hilang karena penolakan **tidak** masuk TAT — ia terlihat pada laporan penolakan. Itu persis
bunyi `LAB-DEC-159`: *dari wadah dinyatakan layak*.

**Yang tidak boleh muncul:** ringkasan yang **disimpan** — angka per hari atau per bulan dalam tabel
sendiri. Seluruh angka dihitung dari fakta saat laporan dibuka, sehingga tidak pernah basi (preseden:
`02-backend-architecture.md` menolak tabel rekap pemakaian `Lainnya` dengan alasan yang sama).

### A7.6 Model relasi

| Dari | Ke | Arti | Kardinalitas |
|---|---|---|---|
| Laporan Jumlah Pemeriksaan | Pemeriksaan (`LAB-DC-002`) yang punya Rilis (`LAB-DC-052`) | Menghitung | Satu periode ↔ nol atau banyak pemeriksaan |
| Laporan Penolakan Wadah | Wadah (`LAB-DC-003`) yang punya keputusan kelayakan; Alasan (`LAB-DC-005`) | Menghitung dan merinci | Satu periode ↔ nol atau banyak wadah; satu wadah ↔ nol atau satu alasan |
| Laporan Waktu Penyelesaian | Pemeriksaan yang punya `ChargeEligibleAt` **dan** Rilis | Mengukur selang | Satu periode ↔ nol atau banyak pemeriksaan |

Seluruh relasi **hanya membaca**. Nol relasi ke luar `BC-LAB`.

### A7.7 Model lifecycle

**Tidak ada lifecycle.** Laporan tidak punya status dan tidak dapat dibatalkan atau dikoreksi.
Kestabilan angkanya bersandar pada lifecycle fakta yang dibacanya: rilis tidak dapat dibatalkan
(`VAL-143`), dan keputusan kelayakan tidak dapat diubah sesudah dibuat. **Satu-satunya pengubah
kelak adalah koreksi `S6`** — lihat `ARCH-GAP-LAB-12`.

### A7.8 Tanggung jawab authorization

| Tindakan | Siapa | Dasar |
|---|---|---|
| Membuka dan mengunduh ketiga laporan | Jabatan yang diberi **izin laporan tersendiri** oleh admin — kepala instalasi dan manajemen | `LAB-DEC-160` |
| Memberi izin | Admin, lewat pengaturan hak akses yang sudah ada | `LAB-DEC-160`; `SysAccessPolicies` per departemen–jabatan |

Hak baca daftar Laboratorium **tidak** mencakup laporan. **Jabatan mana yang disebut *manajemen***
adalah data yang diisi admin saat rilis, bukan keputusan arsitektur.

### A7.9 Model audit dan histori

| Kejadian | Dicatat? | Status |
|---|---|---|
| Membuka laporan | Tidak — konvensi proyek tidak mencatat `GET` | `CONFIRMED` |
| Mengunduh laporan | **Ya** — pelaku, waktu, periode, disiplin | `PROPOSED` (`LAB-RCG-001-r11` 0F.3 dimensi 14). **✅ Disetujui 2026-09-28** bersama kontrak `EPIC-LAB-17` — `02-backend-architecture.md` 23.10 butir 7 |

### A7.10 Model integrasi

**Nol integrasi.** Tidak ada produsen maupun konsumen di luar Laboratorium, tidak ada sinkronisasi,
tidak ada kebutuhan idempotensi.

### A7.11 Dampak billing

**Tidak ada dampak charge yang diketahui.** Laporan membaca, tidak menagih. Perbedaan dengan angka
Billing adalah **arti yang berbeda** (A7.2), bukan selisih.

### A7.12 Dampak keselamatan klinis

**Non-klinis.** Angka agregat untuk manajemen; tidak ada keputusan klinis yang diambil darinya. Laporan
**tidak** memuat identitas pasien (`PROPOSED`, 0F.3 dimensi 18). **✅ Disetujui 2026-09-28** bersama
kontrak `EPIC-LAB-17` — `02-backend-architecture.md` 23.10 butir 6.

### A7.13 Gap arsitektur

| ID | Isi | Status | Dampak |
|---|---|---|---|
| `ARCH-GAP-LAB-11` | **Disiplin tanpa jalur rilis** — Patologi Anatomi sampai `S4e`, Mikrobiologi sampai `MVP-10` dipakai — ditulis ***"belum dapat dihitung"***, bukan angka 0. Tanpa itu, laporan menyatakan *nol pemeriksaan PA* padahal puluhan laporan PA sudah Final | `PROPOSED`, `NON_BLOCKING_STANDARD`. **✅ Ditutup 2026-09-28:** disetujui Yoga Aji Pratama bersama kontrak `EPIC-LAB-17` (`02-backend-architecture.md` 23.10 butir 6) | Tampilan |
| `ARCH-GAP-LAB-12` | **Koreksi `S6` kelak.** Hasil terkoreksi tetap **satu** pemeriksaan: jumlah dan TAT memakai **rilis pertama**, bukan rilis koreksi — kalau tidak, koreksi memperpanjang TAT dan menggandakan hitungan. Diputuskan saat `S6` dirancang | `PROPOSED`, `NON_BLOCKING_STANDARD`. **✅ Ditutup 2026-12-16** oleh `INV-108` (A13, `LAB-DEC-344`): jumlah dan waktu tunggu memakai rilis pertama | Tidak ada sampai `S6` |
| `ARCH-GAP-LAB-13` | **Bentuk sajian TAT:** rata-rata, jumlah pemeriksaan, dan jumlah yang **terlambat**. *Terlambat* hanya bermakna bagi pemeriksaan cito yang batas waktunya diatur (`VAL-39`); rutin tidak punya batas, sehingga tidak ada *terlambat* rutin | `PROPOSED`, `NON_BLOCKING_STANDARD`. **✅ Ditutup 2026-09-28:** disetujui Yoga Aji Pratama bersama kontrak `EPIC-LAB-17` (`02-backend-architecture.md` 23.10 butir 6) | Tampilan |

**Nol gap `BLOCKING`.**

### A7.14 Kesiapan arsitektur

**`S16a`: `DOMAIN_ARCHITECTURE_READY`.** Nol konsep tersimpan, nol aggregate, nol relasi ke luar
`BC-LAB`; tiga invariant arti (`INV-55`..`INV-57`); satu kebutuhan kewenangan; nol dampak billing dan
klinis; tiga usulan tidak memblokir yang wajib tetap ditandai usulan.

**Dependency data, bukan penahan desain:** `ReleasedAt` (`BE-LAB-70`). Angka Mikrobiologi dan Patologi
Anatomi bergantung `MVP-10` dan `S4e`.

### A7.15 Handoff ke `design-business-module`

| Field | Nilai |
|---|---|
| Slice | `S16a` |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001-r11`) |
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` revision 10) |
| Snapshot | BE `84383f64`, FE `2083ff36a`; decisions rev 81; capability map rev 6 |
| Konsep | `LAB-DC-059`..`LAB-DC-062` — **nol tabel baru** |
| Invariant | `INV-55`, `INV-56`, `INV-57` |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-11`..`13`; audit unduhan (A7.9); tanpa identitas pasien (A7.12). **Sejak 2026-09-28 tinggal `ARCH-GAP-LAB-12`** — keempat lainnya disetujui bersama kontrak `EPIC-LAB-17` (penunjuk ditambahkan; revision tetap 10) |
| Yang wajib dipakai ulang | `LabQueryDateRange` dan `AppDateTimeHelper` untuk periode; titik mulai `ChargeEligibleAt` yang **sama** dengan daftar pantau cito |
| Yang **tidak boleh** muncul | Ringkasan tersimpan; rumus TAT kedua; daftar pasien pada laporan; baca data Billing, Registrasi, atau diagnosis |

---

## A8. Revision 11 — `S16b-1` Laporan Pembatalan dan `S16b-2` Statistik Pesanan (2026-10-20)

**Bagian ini memperluas A7, tidak merancang ulang.** Kedua laporan tetap **pandangan baca** tanpa konsep tersimpan.
Yang baru dibanding `S16a` ada tiga: Laporan Pembatalan **menampilkan identitas pasien dan petugas**, Statistik Pesanan
**membaca kunjungan milik Registrasi**, dan keduanya punya **keluaran cetak** yang wajib tercatat. Satu aturan validasi
pada alur batal yang sudah ada ikut dirancang di sini, sebab laporan bergantung padanya.

### A8.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S16b-1`** Laporan Pembatalan Order & Pemeriksaan; **`S16b-2`** Statistik Pesanan Laboratorium; aturan **alasan wajib** pembatalan pemeriksaan dan wadah (`LAB-DEC-237`). **`S16b-3`** (sisa katalog) **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001` **revision 13** bagian 0H: kedua slice **`READY_FOR_DOMAIN_DESIGN`**, masing-masing independen dari `S16b-3` dan dari satu sama lain |
| Decision ID yang mengikat | `LAB-DEC-230`..`LAB-DEC-249` (BR-142..BR-156); diwarisi `LAB-DEC-159`, `LAB-DEC-160`, `LAB-DEC-166`, `LAB-DEC-181`, `LAB-DEC-205`..`207`, `LAB-DEC-071`; `AC-326`..`AC-337` |
| Bukti | Decisions **rev 115**; `LAB-EVD-014`; capability map **rev 9** (`CAP-P30-01`..`17`); kode dibaca pada **BE `4d3e4f98`**, **FE `7fb1e1d3e`** = `HEAD`; 19 kueri baca-saja devYoga (18 pada capability map rev 9 + status order di A8.13) |
| Impact scan | Tidak perlu lagi — capability map rev 9 dipindai pada `HEAD` yang sama |
| Baseline rujukan | **Tidak dipakai** — kedua definisi diputuskan pemilik modul |

### A8.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Peristiwa pembatalan** | Satu baris riwayat perpindahan (`LAB-DC-007`) beraksi `Order.Cancel` atau `Examination.Cancel` — **satu keputusan membatalkan** oleh satu petugas pada satu waktu. Bukan status hari ini: pemeriksaan di dalam order yang dibatalkan **tidak** berstatus batal (F30-18), tetapi pembatalannya tetap terbaca lewat peristiwa order |
| **Waktu diminta** | `RequestedAt` pesanan, atau waktu pesanan dibuat bila `RequestedAt` kosong; dibaca sebagai **tanggal operasional WIB** (A7.2) |
| **Beban permintaan** | Berapa pesanan dan pemeriksaan yang **diminta** dalam suatu periode — berbeda dari *jumlah pemeriksaan* `S16a` yang menghitung **hasil keluar** pada tanggal rilis. Dua arti, dua angka, bukan selisih |
| **Keluaran laporan** | Isi laporan yang meninggalkan layar: **unduhan** berkas atau **cetakan** lewat tombol Cetak. Cetak lewat menu peramban (Ctrl+P) berada di luar jangkauan aplikasi (`LAB-DEC-248` butir 4) |

### A8.3 Peta bounded context — perubahan

**Satu hubungan baca baru untuk laporan, nol context baru bagi Laboratorium.**

| Dari | Ke | Sifat | Dipakai oleh | Arah kebenaran |
|---|---|---|---|---|
| `BC-LAB` | `BC-REG` | **Baca, conformist** — jenis kunjungan dan unit layanan kunjungan dibaca apa adanya | `S16b-2` (pengelompokan); `S16b-1` (kolom unit) | `BC-REG` pemilik. Laboratorium **tidak** menyalin, menafsir ulang, atau memetakan jenis kunjungan (*LABOR* tampil sebagai nama unit dari data induk, `LAB-DEC-243`) |
| `BC-LAB` | `BC-MD` | Baca — nama unit layanan | Kedua laporan | `BC-MD` pemilik |
| `BC-LAB` | **Data induk pasien** (modul `patient-management`) | Baca — No. RM dan nama pasien lewat kunjungan | `S16b-1` | Pemilik pasien. Jalur baca **sudah dipakai** rincian order sejak `LAB-DEC-166`; laporan memakai jalur yang sama, tidak membuka jalur kedua |

**Mengamandemen kalimat A7.3** *"nol baca dari `BC-REG` … itulah yang membedakan `S16a` dari `S16b`"* — kalimat itu
tetap benar bagi `S16a`; `S16b-1` dan `S16b-2` adalah laporan pertama yang membaca `BC-REG`. **Nol baca** dari
`BC-BIL`, `BC-MRC`, maupun modul klinis — itu yang kini membedakan `S16b-1`/`S16b-2` dari `S16b-3`.

**Aturan yang dipertahankan:** hubungan baru ini **hanya membaca**, pada saat laporan dibuka, dan tidak menyimpan
salinan kunjungan, unit, atau pasien.

### A8.4 Katalog konsep domain

| ID | Nama | Klasifikasi | Context | Ownership | Identitas | Peran | Bukti |
|---|---|---|---|---|---|---|---|
| `LAB-DC-063` | **Laporan Pembatalan Order & Pemeriksaan** | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` atas `LAB-DC-007`, `LAB-DC-001`, `LAB-DC-002`; membaca `LAB-DC-020` | Tanpa identitas; dihitung saat diminta | Audit pembatalan | `LAB-DEC-240` (BR-151) |
| `LAB-DC-064` | **Statistik Pesanan Laboratorium** | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` atas `LAB-DC-001`, `LAB-DC-002`, `LAB-DC-065`; membaca `LAB-DC-020` | Sama | Beban permintaan | `LAB-DEC-245` (BR-152), `LAB-DEC-246` |
| `LAB-DC-065` | **Permintaan Pemeriksaan** | `ENTITY` | `BC-LAB` | `Existing` — **dibukukan di sini, tidak dibuat**; bagian dari aggregate `LAB-DC-001` | Identitas sendiri di dalam pesanan | Jenis pemeriksaan yang diminta sebelum direncanakan ke wadah | `LabOrderedProcedure` (`OrderedStatus`, `Urgency`); dihitung Beranda (`LabDashboardService.cs:247-255`) |

**Fakta yang dibaca — seluruhnya sudah ada, nol yang dibuat untuk laporan:**

| Fakta | Milik konsep | Keadaan pada `4d3e4f98` |
|---|---|---|
| Peristiwa batal order/pemeriksaan: aksi, status sebelum, alasan, pelaku, waktu | `LAB-DC-007` | Ada — `LabTransitionHistory` (`CAP-P30-06`); baris tidak pernah diubah |
| Waktu diminta, status order, disiplin | `LAB-DC-001` | Ada — `RequestedAt`, `CreateDateTime`, `OrderStatus`, `Discipline` |
| Status pemeriksaan (batal, gugur), disiplin katalog | `LAB-DC-002`, `LAB-DC-021` | Ada |
| Status permintaan | `LAB-DC-065` | Ada — `OrderedStatus` |
| Jenis kunjungan, unit layanan | `LAB-DC-020` | Ada — `EncounterType`, `ServiceUnitId` **wajib** (`CAP-P30-08`) |
| No. RM, nama pasien | Data induk pasien | Ada — jalur rincian order (`LAB-DEC-166`) |

### A8.5 Invariant

| Invariant | Isi | Contoh |
|---|---|---|
| `INV-58` | Laporan Pembatalan memuat **satu baris per peristiwa** `Order.Cancel` atau `Examination.Cancel`, pada **tanggal operasional** peristiwa itu. Pembatalan wadah **tidak** menjadi baris. Karena riwayat tidak pernah diubah, laporan atas periode yang sudah lewat **tidak berubah** ketika dibuka ulang | Order berisi lima pemeriksaan dibatalkan 1 Oktober 06.30 WIB → **satu** baris *Order* pada Oktober; detailnya memuat kelima pemeriksaan. Dibuka lagi bulan depan → baris yang sama |
| `INV-59` | Statistik Pesanan dan Beranda memakai **satu definisi hitung bersama** — pola `INV-57`. *Pesanan* = order bukan `Cancelled`/`Draft` menurut waktu diminta; *pemeriksaan* = pemeriksaan bukan `Voided`/`Cancelled` ditambah permintaan `Ordered` yang belum masuk wadah, keduanya pada order bukan `Cancelled`. **Laporan tidak boleh punya rumus kedua** | Pada data dan periode yang sama, Patologi Klinik Oktober menurut Statistik Pesanan = menurut grafik Beranda. Satu pemeriksaan gugur ditambahkan → **kedua** angka tidak berubah |
| `INV-60` | Sejak `LAB-DEC-237` berlaku, **setiap** peristiwa pembatalan — order, pemeriksaan, maupun wadah — membawa **alasan yang tidak kosong**, dari pemanggil mana pun (layar, integrasi, alat). Peristiwa yang lebih lama **tidak diisi surut** | Integrasi membatalkan Kolesterol tanpa alasan → ditolak; tidak ada baris riwayat tertulis. Pembatalan 3 September tanpa alasan tetap tersimpan apa adanya dan tampil *Alasan tidak dicatat* |

**Yang tidak boleh muncul:** ringkasan tersimpan (A7.5 berlaku); status *batal* yang dituliskan ke pemeriksaan
hanya demi laporan — membatalkan order tidak mengubah status pemeriksaan, dan perilaku itu **tidak** diubah slice ini.

### A8.6 Model relasi

| Dari | Ke | Arti | Kardinalitas |
|---|---|---|---|
| Laporan Pembatalan | Peristiwa batal (`LAB-DC-007`) | Satu baris per peristiwa | Satu periode ↔ nol atau banyak peristiwa |
| Peristiwa batal order | Pesanan (`LAB-DC-001`) → Pemeriksaan (`LAB-DC-002`), Wadah (`LAB-DC-003`) | Detail baris | Satu peristiwa ↔ satu pesanan ↔ nol atau banyak pemeriksaan dan wadah |
| Peristiwa batal pemeriksaan | Pemeriksaan (`LAB-DC-002`) | Detail baris | Satu ↔ satu |
| Pesanan | Kunjungan (`LAB-DC-020`, `BC-REG`) → unit layanan (`BC-MD`), pasien | Kolom unit dan identitas | Satu pesanan ↔ tepat satu kunjungan |
| Statistik Pesanan | Pesanan, Pemeriksaan, Permintaan (`LAB-DC-065`) melalui Kunjungan | Menghitung per jenis kunjungan × unit × disiplin | Satu periode ↔ nol atau banyak pesanan |

Seluruh relasi **hanya membaca**.

### A8.7 Model lifecycle

**Tidak ada lifecycle laporan.** `LAB-DEC-237` menambah **syarat** pada transisi batal pemeriksaan dan wadah yang sudah
ada (`LAB-STATE-v1`) — **tidak** menambah status maupun transisi. Urutannya tetap: penjaga keadaan lebih dulu (pemeriksaan
dirilis, sudah batal, sudah gugur), baru penjaga alasan (BR-148 butir 2).

### A8.8 Tanggung jawab authorization

| Tindakan | Siapa | Dasar |
|---|---|---|
| Membuka Laporan Pembatalan / Statistik Pesanan | Pemegang **izin lihat laporan itu** — satu kewenangan **per laporan** | `LAB-DEC-231`, `LAB-DEC-239`, `LAB-DEC-245` |
| Mengunduh **dan** mencetak laporan itu | Pemegang **izin keluaran** laporan itu — terpisah dari izin lihat; **cetak memakai izin yang sama dengan unduh** | `LAB-DEC-233`, `LAB-DEC-248` |
| Memberi izin | Admin, per departemen–jabatan (`SysAccessPolicies`). **Bawaan:** tidak ada kebijakan tersemai — laporan tertutup bagi siapa pun sampai diberikan (pola `S16a`) | `CONFIGURABLE_DEFAULT`, `LAB-RCG-001-r13` 0H.2 dimensi 09 |
| Membatalkan pemeriksaan / wadah lewat API | Tidak berubah — kewenangan yang sudah ada; slice ini hanya menambah syarat alasan | `LAB-DEC-247` |

Hak baca daftar Laboratorium **tidak** mencakup laporan. Izin **ditegakkan di server**, termasuk untuk cetak — menyembunyikan
tombol hanyalah kenyamanan (`LAB-DEC-248` butir 3).

### A8.9 Model audit dan histori

| Kejadian | Dicatat? | Status |
|---|---|---|
| Mengunduh salah satu laporan | **Ya** — pelaku, waktu, laporan, periode, penyaring; **tanpa** data pasien | `CONFIRMED` (`LAB-DEC-233`) |
| Mencetak lewat tombol Cetak | **Ya** — dicatat **sebelum** dialog cetak terbuka, dengan isi yang sama dengan unduhan; gagal dicatat → cetak tidak dibuka | `CONFIRMED` (`LAB-DEC-248`) |
| Membuka Statistik Pesanan | Tidak — konvensi `GET`; agregat tanpa pasien | `PROPOSED`, `NON_BLOCKING_STANDARD` |
| Membuka Laporan Pembatalan | **Tidak** menurut konvensi `GET` — padahal laporan ini menampilkan No. RM dan nama pasien | `PROPOSED`, `NON_BLOCKING_STANDARD` — **`ARCH-GAP-LAB-14`**, wajib diputuskan pemilik modul saat menyetujui kontrak |
| Membatalkan tanpa alasan | Tidak ada yang tercatat — ditolak sebelum riwayat ditulis (`INV-60`) | `CONFIRMED` |

### A8.10 Model integrasi

**Nol integrasi.** Tidak ada produsen maupun konsumen di luar Laboratorium; hubungan `BC-REG`/`BC-MD`/data pasien adalah
**baca di tempat** saat laporan dibuka, bukan sinkronisasi. Pencatatan cetak adalah panggilan dari layar Laboratorium ke
backend Laboratorium sendiri — **idempoten tidak diperlukan**: dua kali menekan Cetak memang dua cetakan dan dua baris log.

### A8.11 Dampak billing

**Tidak ada dampak charge.** Kolom *Sudah layak tagih* pada Laporan Pembatalan hanya membaca status sebelum batal.
Penyerahan pembatalan ke Billing sudah ada di alur batal dan **tidak** disentuh `LAB-DEC-237` — penolakan karena alasan
kosong terjadi **sebelum** apa pun diserahkan.

### A8.12 Dampak keselamatan klinis dan privasi

**Non-klinis.** Tidak ada keputusan klinis yang diambil dari kedua laporan; aksi batal per pemeriksaan tetap **tidak**
ada di layar (`VAL-13`, `LAB-DEC-247`).

**Privasi — berbeda dari `S16a`:** Laporan Pembatalan memuat **No. RM dan nama pasien** per baris (`LAB-DEC-240`, pilihan
pemilik modul atas paket Q11, bukan varian *tanpa nama pasien*). Batas yang dirancang:

1. Identitas dibaca **saat dibuka**, tidak disalin ke laporan maupun ke log.
2. Log unduhan dan cetak **tidak** memuat identitas pasien (A8.9).
3. Izin bawaan tertutup; pembaca selain kepala instalasi dan manajemen diberikan **sadar** oleh admin (`LAB-DEC-239`).
4. Jejak *membuka* — `ARCH-GAP-LAB-14`.

Statistik Pesanan **tidak** memuat identitas pasien (`AC-335`).

### A8.13 Gap arsitektur

| ID | Isi | Status | Dampak |
|---|---|---|---|
| `ARCH-GAP-LAB-14` | **Jejak membuka Laporan Pembatalan.** Konvensi proyek tidak mencatat `GET`; laporan ini menampilkan identitas pasien. Pilihan: (a) ikuti konvensi — tidak dicatat; (b) catat pembuka, waktu, dan periode, tanpa identitas pasien. Arsitektur **tidak** memilih atas nama pemilik | `PROPOSED`, `NON_BLOCKING_STANDARD`. **✅ Ditutup 2026-10-20:** pemilik modul memilih **(b) dicatat** — `02-backend-architecture.md` 32.10 no. 1 | Menambah atau tidak satu panggilan log — tidak mengubah konsep, relasi, maupun lifecycle. Diputuskan saat kontrak disetujui, pola persetujuan 23.10 `S16a` |
| `ARCH-GAP-LAB-15` | **`Draft` pada dua hitungan Beranda.** Hitungan pemeriksaan Beranda mengecualikan order `Cancelled` saja, hitungan pesanan mengecualikan `Cancelled` **dan** `Draft`. **Nol jalur kode yang menulis `Draft`** dan **nol** order `Draft` di devYoga (19 kueri) — selisih teoretis. `INV-59` menutupnya dengan satu definisi bersama | `PROPOSED`, `NON_BLOCKING_STANDARD` | Tidak ada sampai `Draft` dipakai |
| `ARCH-GAP-LAB-16` | **Permintaan pada order yang dibatalkan tetap `Ordered`** (F30-18, `CAP-P30-05`). Perilaku yang sudah berjalan dan disengaja; setiap pembaca **wajib** mensyaratkan status order sendiri. Slice ini **tidak** mengubahnya | `CONFIRMED` (fakta), `NON_BLOCKING_STANDARD` | Risiko bagi pembaca baru yang lupa syarat itu — dijaga `INV-59` |

**Nol gap `BLOCKING`.**

### A8.14 Kesiapan arsitektur

**`S16b-1`: `DOMAIN_ARCHITECTURE_READY`. `S16b-2`: `DOMAIN_ARCHITECTURE_READY`.** Nol konsep tersimpan; satu konsep
existing dibukukan (`LAB-DC-065`); dua pandangan baca (`LAB-DC-063`, `LAB-DC-064`); satu hubungan baca baru ke `BC-REG`;
tiga invariant (`INV-58`..`INV-60`); kewenangan per laporan dengan keluaran terpisah; nol dampak billing dan klinis; satu
batas privasi; tiga gap tidak memblokir. **Independen** dari `S16b-3` dan dari satu sama lain.

### A8.15 Handoff ke `design-business-module`

| Field | Nilai |
|---|---|
| Slice | `S16b-1`, `S16b-2` |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001` revision 13, 0H) |
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` revision 11) |
| Snapshot | BE `4d3e4f98`, FE `7fb1e1d3e`; decisions rev 115; capability map rev 9 |
| Konsep | `LAB-DC-063`, `LAB-DC-064` (pandangan baca), `LAB-DC-065` (dibukukan) — **nol tabel baru** |
| Invariant | `INV-58`, `INV-59`, `INV-60`; diwarisi `INV-57` (satu rumus) |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-14`, `ARCH-GAP-LAB-15`; jejak membuka Statistik Pesanan (A8.9) |
| Yang wajib dipakai ulang | Penentu periode `S16a` (`ResolvePeriod`, `LabQueryDateRange`, `AppDateTimeHelper`); jalur baca kunjungan/pasien rincian order (`LAB-DEC-166`); **definisi hitung Beranda** — dipindah ke satu tempat bersama, bukan disalin (`INV-59`); pola izin dan unduhan `LabOperationalReport`; `ClosedXML`; `react-to-print` |
| Yang **tidak boleh** muncul | Ringkasan tersimpan; rumus hitung kedua; salinan kunjungan/unit/pasien; identitas pasien di log; kolom uang, penjamin, atau fee; aksi batal per pemeriksaan di layar; perubahan status pemeriksaan saat order dibatalkan |

---

## A9. Revision 12 — `S20-1` penjadwalan ulang pemeriksaan, sisi Laboratorium (2026-11-25)

**Bagian ini memperluas `AGG-LAB-01` Pesanan Laboratorium, tidak merancang ulang.** Pesanan memperoleh satu atribut baru
(tanggal rencana pemeriksaan) dan satu tindakan bisnis baru (menjadwalkan ulang) yang meninggalkan jejak. **Nol status
baru, nol context baru milik Laboratorium.** Yang baru di luar Laboratorium hanya satu hubungan **baca** ke MCU.

*Penjadwalan ulang* memindahkan tanggal rencana pemeriksaan ke hari lain tanpa membatalkan pesanan. Contoh: Gula Darah
Puasa direncanakan Senin 2 Desember; Senin pagi pasien belum puasa; Gilang (Analis) memindahkannya ke Selasa 3 Desember
dengan alasan *pasien belum puasa*. Nomor order, kunjungan, pemeriksaan, dan tagihannya tetap.

### A9.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S20-1`** — tanggal rencana pada pesanan, tindakan jadwal ulang dan riwayatnya, kelayakan jadwal ulang, penanda *Terlewat*, tampilan pada Daftar Pasien Lab dan kiosk, kewenangan. **`S20-2`** (pilihan tanggal pada layar pemesan dokter) **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001` **revision 14** bagian 0I: **`READY_FOR_DOMAIN_DESIGN`**, independen dari `S20-2` dan dari `S1b` |
| Decision ID yang mengikat | `LAB-DEC-251`..`LAB-DEC-277` (BR-157) tanpa `LAB-DEC-255` (superseded oleh `LAB-DEC-270`); diwarisi `LAB-DEC-213` (kiosk nol tulis), `LAB-DEC-226`/`227` (CITO pemeriksaan), `LAB-DEC-237`/`VAL-74` (alasan), `VAL-67` (kunjungan selesai); `AC-338`..`AC-356` |
| Bukti | Decisions **rev 143**; capability map **rev 10** (`CAP-P32-01`..`15`); kode dibaca pada **BE `4d2c0162`**, **FE `004524f4c`** = `HEAD`; 2 kueri baca-saja devYoga |
| Impact scan | Tidak perlu lagi — capability map rev 10 dipindai pada `HEAD` yang sama |
| Baseline rujukan | **Tidak dipakai** — seluruh aturan diputuskan pemilik modul |

### A9.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Tanggal rencana pemeriksaan** | Hari kalender (WIB) pemeriksaan sebuah pesanan **direncanakan** dikerjakan. Tanpa jam dan sesi. **Penanda kerja, bukan janji temu dan bukan penghalang**: pengerjaan pada hari lain tetap sah (`LAB-DEC-259`, `263`) |
| **Jadwal ulang** | Satu keputusan petugas yang mengganti tanggal rencana sebuah pesanan dengan tanggal lain, beralasan. **Bukan** pembatalan, **bukan** penyuntingan isi pesanan (`S1b`), **bukan** perpindahan status (`LAB-DEC-252`, `257`, `268`) |
| **Kelayakan jadwal ulang** | Jawaban *boleh / tidak boleh beserta alasannya* atas pertanyaan "bolehkah pesanan ini dijadwalkan ulang sekarang?", dihitung dari keadaan pesanan, wadah, permintaan, pemeriksaan, kunjungan, dan tautan MCU pada saat ditanya (`LAB-DEC-273`) |
| **Terlewat** | Pesanan yang tanggal rencananya sudah lewat (WIB) tetapi masih layak dijadwalkan ulang dan belum ada sampel diambil. **Penanda yang dihitung saat dibaca, bukan status** (`LAB-DEC-260`) |
| **Lebih awal** | Pada kiosk: tanggal rencana pesanan > hari ini. Hanya informasi; tidak menolak (`LAB-DEC-266`) |
| **CITO aktif** | Permintaan pemeriksaan berstatus `Ordered` yang kesegeraannya CITO, **atau** pemeriksaan ber-CITO yang tidak gugur dan tidak batal (`LAB-DEC-271`) |
| **Pesanan bertaut MCU** | Pesanan Laboratorium yang dirujuk komponen order MCU, berpaket maupun tambahan di luar paket (`LAB-DEC-272`) |

### A9.3 Peta bounded context — perubahan

**Satu hubungan baca baru, nol context baru milik Laboratorium.**

| Dari | Ke | Sifat | Dipakai oleh | Arah kebenaran |
|---|---|---|---|---|
| `BC-LAB` | **`BC-MCU`** Medical Check-Up (modul `mcu`) — **baru dicatat di dokumen ini** | **Baca, conformist** — ada atau tidaknya komponen order MCU yang merujuk pesanan | Kelayakan jadwal ulang (`INV-65`) | `BC-MCU` pemilik tautan komponen → pesanan Lab. Laboratorium **tidak** menulis ke MCU, tidak menyalin tautan, dan tidak menggeser jadwal komponen (`LAB-DEC-272`) |
| `BC-LAB` | `BC-REG` | Baca — **status** kunjungan (sudah dipakai `VAL-67`) | Kelayakan jadwal ulang (`INV-64`) | `BC-REG` pemilik. Hubungan baca yang sudah ada (A8.3) diperluas dari jenis/unit ke status |
| `BC-LAB` | `BC-PLAT` | Hilir — satu aksi kewenangan baru dan pemberian bawaannya | Tindakan jadwal ulang | `BC-PLAT` pemilik registri kewenangan |
| `BC-MCU` | `BC-LAB` | **Tidak berubah** — MCU tetap memesan Lab lewat jalur yang ada; pesanannya memperoleh tanggal rencana *hari ini* | — | MCU sendiri **menolak** menjadwal ulang komponen yang sudah dipesan ke Lab (`CAP-P32-09`), sehingga tidak ada dua sumber tanggal |

**Yang tidak dibuat:** hubungan tulis ke `BC-REG` atau `BC-MCU`; sinkronisasi tanggal; context *janji temu*. Laboratorium
**tidak** memiliki konsep janji temu pasien — tanggal rencana adalah atribut kerja pesanan.

### A9.4 Katalog konsep domain

| ID | Nama | Klasifikasi | Context | Ownership | Identitas | Peran | Bukti |
|---|---|---|---|---|---|---|---|
| `LAB-DC-001` | Pesanan Laboratorium | `AGGREGATE_ROOT` | `BC-LAB` | **`Extend`** — memperoleh tanggal rencana dan tindakan jadwal ulang | Tetap | Pemilik tanggal rencana dan riwayatnya | `LAB-DEC-252` |
| `LAB-DC-066` | **Tanggal Rencana Pemeriksaan** | `VALUE_OBJECT` | `BC-LAB` | **`New`** di dalam `LAB-DC-001` | Tanpa identitas; satu per pesanan, selalu terisi | Penanda hari kerja; diganti hanya lewat jadwal ulang (sesudah pesanan lahir) | `LAB-DEC-253`, `263` |
| `LAB-DC-067` | **Peristiwa Jadwal Ulang** | `ENTITY` (riwayat) | `BC-LAB` | **`New`** di dalam `LAB-DC-001` — penempatan fisiknya `ARCH-GAP-LAB-17` | Identitas sendiri; tidak pernah diubah atau dihapus | Jejak: tanggal lama, tanggal baru, alasan, pelaku, waktu | `LAB-DEC-252`, `256`, `268` |
| `LAB-DC-068` | **Kelayakan Jadwal Ulang** | `ADAPTER/VIEW` (aturan turunan) | `BC-LAB` | **`New`** — dihitung, tidak disimpan | Tanpa identitas | Satu jawaban dipakai penjaga tindakan **dan** penanda per pesanan | `LAB-DEC-273` |
| `LAB-DC-069` | **Penanda Terlewat** | `ADAPTER/VIEW` | `BC-LAB` | **`New`** — dihitung saat dibaca | Tanpa identitas | Menampilkan pesanan tidak datang pada daftar kerja | `LAB-DEC-260` |
| `LAB-DC-020` | Kunjungan Pasien | `EXTERNAL_CONTRACT` | `BC-REG` | `Existing` — **status** dibaca | Milik Registrasi | Penjaga `INV-64` | `VAL-67`, `LAB-DEC-261` |
| `LAB-DC-070` | **Komponen Order MCU** (rujukan) | `EXTERNAL_CONTRACT` | `BC-MCU` | `Existing` milik MCU — **dibaca** ada/tidaknya tautan ke pesanan | Milik MCU | Penjaga `INV-65` | `McuOrderComponent.LabOrderId` (`CAP-P32-09`), `LAB-DEC-272` |
| `LAB-DC-065` | Permintaan Pemeriksaan | `ENTITY` | `BC-LAB` | `Existing` | Tetap | Sumber CITO permintaan bagi `INV-63` | A8.4, `CAP-P32-08` |
| `LAB-DC-002` | Pemeriksaan | `ENTITY` | `BC-LAB` | `Existing` | Tetap | Sumber CITO pemeriksaan bagi `INV-63` | `LAB-DEC-262` |
| `LAB-DC-003` | Wadah Fisik | `ENTITY` | `BC-LAB` | `Existing` | Tetap | Syarat *sebelum sampel diambil* bagi `INV-62` | `LAB-DEC-270`, `275`, `276` |

**Fakta yang dibaca — seluruhnya sudah ada:** status pesanan dan status sebelum ditahan (`CAP-P32-04`); status wadah dan
status wadah sebelum ditahan; kesegeraan permintaan dan pemeriksaan (`CAP-P32-08`); status kunjungan (`CAP-P32-07`);
tautan komponen MCU (`CAP-P32-09`); waktu diminta (isi awal tanggal rencana, `CAP-P32-01`).

### A9.5 Invariant

| Invariant | Isi | Contoh |
|---|---|---|
| `INV-61` | Jadwal ulang **hanya** mengganti tanggal rencana dan menambah satu peristiwa. Status pesanan, status sebelum ditahan, status wadah dan pemeriksaan, kunjungan, kesegeraan, dan fakta kelayakan tagih **tidak berubah** (`LAB-DEC-252`, `257`) | Pesanan `OnHold` (ditahan dari `Confirmed`) dipindah ke Selasa → tetap `OnHold`, status sebelum ditahan tetap `Confirmed` |
| `INV-62` | Jadwal ulang hanya sah **sebelum sampel diambil**: pesanan `Requested` atau `Confirmed`, atau `OnHold` yang status sebelum ditahannya salah satu dari keduanya; **dan** setiap wadah yang dinilai masih `Planned`. Wadah `Cancelled` dan `RecollectionRequired` tidak dinilai; wadah `OnHold` dinilai menurut status sebelum ditahan; wadah `Rejected` menolak (`LAB-DEC-270`, `275`, `276`) | Wadah A `RecollectionRequired` + pengganti B `Planned` → sah. Wadah `OnHold` dari `Collected` → ditolak |
| `INV-63` | Jadwal ulang ditolak selama ada **CITO aktif**. CITO pemeriksaan dicabut dokter pemesan lewat jalur yang ada; CITO permintaan **tidak** dapat dicabut — jalan keluarnya batal lalu pesan ulang (`LAB-DEC-262`, `271`) | Troponin CITO belum berwadah → ditolak, selamanya, selama permintaan itu ada |
| `INV-64` | Jadwal ulang ditolak bila kunjungan pesanan `Completed`, `Cancelled`, atau `NoShow` (`LAB-DEC-261`) | Pasien rawat inap pulang Selasa → pesanannya tidak dapat dipindah Rabu |
| `INV-65` | Jadwal ulang ditolak bila pesanan **bertaut MCU**, berpaket maupun tambahan (`LAB-DEC-272`) | HbA1c tambahan MCU PT PLN → ditolak, arahkan ke petugas MCU |
| `INV-66` | Tanggal baru ≥ hari ini (WIB) dan ≠ tanggal rencana saat ini; alasan tidak kosong. Tanpa batas jumlah maupun jarak (`LAB-DEC-253`, `256`, `264`) | Rabu → Rabu ditolak; ke 2 Maret 2027 diterima; ke-5 kalinya diterima |
| `INV-67` | **Satu rumus kelayakan** (`LAB-DC-068`) dipakai penjaga tindakan **dan** penanda per pesanan pada daftar/detail — pola `INV-57`/`INV-59`. Penanda bukan izin: tindakan tetap diperiksa ulang saat dijalankan (`LAB-DEC-273`) | Penanda *boleh* saat daftar dimuat, wadah diambil sebelum Simpan → tindakan ditolak dengan alasan yang sama dengan penanda |
| `INV-68` | Tanggal rencana adalah **tanggal kalender WIB tanpa jam**, selalu terisi: bawaan hari pesanan dibuat; pesanan lama = tanggal waktu diminta WIB. Tanggal rencana **tidak** pernah menghalangi perencanaan, pengambilan, penerimaan, atau pengerjaan (`LAB-DEC-253`, `259`, `263`) | Pesanan dibuat 2 Desember 00.30 WIB → tanggal rencana 2 Desember, bukan 1 Desember. Sampel diambil Jumat untuk rencana Senin → sah |
| `INV-69` | Jadwal ulang **utuh atau tidak sama sekali**: tanggal berganti **dan** tepat satu peristiwa tertulis, atau keduanya tidak terjadi | Penolakan apa pun → tanggal lama tetap, nol peristiwa |

**Yang tidak boleh muncul:** status *Dijadwalkan Ulang*; job atau pembatalan otomatis pesanan terlewat (A7.5);
penghalang pengerjaan menurut tanggal; jam atau sesi; tulis ke MCU atau Registrasi; pencabutan CITO permintaan.

### A9.6 Model aggregate

`AGG-LAB-01` **tetap** batas konsistensinya — tanggal rencana dan peristiwa jadwal ulang berada **di dalam** pesanan,
sebab penjaga `INV-62`/`INV-63` membaca wadah, permintaan, dan pemeriksaan milik pesanan yang sama.

| Tindakan bisnis baru | Wewenang | Invariant yang diperiksa | Menerbitkan fakta? |
|---|---|---|---|
| **Menjadwalkan ulang pesanan** | Pemegang kewenangan jadwal ulang (A9.9) | `INV-61`..`INV-67`, `INV-69` | **Tidak** — nol fakta ke Billing, Registrasi, atau MCU |
| Menetapkan tanggal rencana saat pesanan lahir | Pemesan (dokter, petugas Lab, MCU) — opsional; kosong = hari ini | `INV-66` (≥ hari ini), `INV-68` | Tidak |

Penjaga lintas context (`INV-64`, `INV-65`) **membaca** keadaan `BC-REG` dan `BC-MCU` pada saat tindakan dijalankan;
keduanya tidak menjadi bagian aggregate dan tidak dikunci bersama pesanan.

### A9.7 Model relasi

| Dari | Ke | Arti | Kardinalitas | Wajib / opsional | Hapus / arsip |
|---|---|---|---|---|---|
| Pesanan (`LAB-DC-001`) | Tanggal rencana (`LAB-DC-066`) | Hari rencana pesanan | 1 : 1 | **Wajib** sejak isi awal | Mengikuti pesanan |
| Pesanan | Peristiwa jadwal ulang (`LAB-DC-067`) | Jejak setiap perpindahan | 1 : 0..n, berurutan waktu | Opsional | **Tidak pernah dihapus**; ikut terbaca selama pesanan ada |
| Komponen order MCU (`LAB-DC-070`, `BC-MCU`) | Pesanan | MCU memesan Lab | 0..n : 0..1 dibaca dari sisi MCU | — | Milik MCU |
| Pesanan | Kunjungan (`LAB-DC-020`) | Tetap tepat satu (`INV-01`) — jadwal ulang **tidak** memindah kunjungan | 1 : 1 | Wajib | Milik Registrasi |

### A9.8 Model lifecycle

**Tidak ada status atau transisi baru** pada `LAB-STATE-v1` (`LAB-DEC-257`). Jadwal ulang adalah **tindakan di dalam**
status `Requested`, `Confirmed`, dan `OnHold`-yang-memenuhi-syarat; status sesudahnya sama dengan sebelumnya.

| Keadaan pesanan | Jadwal ulang | Akibat |
|---|---|---|
| `Requested`, `Confirmed` | Sah bila `INV-62`..`INV-66` terpenuhi | Status tetap; tanggal berganti; satu peristiwa |
| `OnHold` dengan status sebelum ditahan `Requested`/`Confirmed` | Sah dengan syarat yang sama | Tetap `OnHold`; *Lanjutkan* tetap kewenangan penahan |
| `OnHold` dari status lain, `Accepted`, `InProcess`, `Completed`, `CancelRequested`, `Cancelled`, `Draft` | **Ditolak** | Nol perubahan |

**Koreksi:** jadwal ulang yang keliru dikoreksi dengan jadwal ulang berikutnya (tanpa batas, `INV-66`); peristiwa lama
tetap. **Pembatalan:** jadwal ulang bukan pembatalan dan tidak membatalkan apa pun. **Terlewat** bukan status: penanda
hilang begitu tanggal rencana ≥ hari ini **atau** pesanan keluar dari jendela `INV-62` (misalnya sampel diambil).

### A9.9 Tanggung jawab authorization

| Tindakan | Siapa | Dasar |
|---|---|---|
| Menjadwalkan ulang | Pemegang **kewenangan jadwal ulang pesanan Laboratorium** — kewenangan tersendiri, bukan bagian dari mengubah, menahan, atau membatalkan pesanan | `LAB-DEC-254` |
| Pemberian bawaan | Sekali jalan: setiap departemen–jabatan pemegang kewenangan **menahan** pesanan memperoleh kewenangan jadwal ulang; **Kepala Instalasi Laboratorium** diberikan sebagai langkah rilis. Pencabutan admin tidak dipulihkan otomatis | `LAB-DEC-274` |
| Membaca tanggal rencana dan riwayat jadwal ulang | Setiap pemegang hak baca pesanan Laboratorium | `LAB-DEC-268` |
| Mencabut CITO pemeriksaan | **Dokter pemesan** — kewenangan yang sudah ada; tidak diperluas | `LAB-DEC-262`, `VAL-03` |
| Menjadwalkan ulang pesanan bertaut MCU | **Tidak seorang pun dari Laboratorium**; perpindahan hari ditempuh petugas MCU di modulnya | `LAB-DEC-272` |

Kewenangan **ditegakkan di server**. Penanda kelayakan dan penyembunyian tombol hanyalah kenyamanan (`INV-67`).

### A9.10 Model audit dan histori

| Kejadian | Dicatat | Status |
|---|---|---|
| Jadwal ulang berhasil | **Ya** — tanggal lama, tanggal baru, alasan, pelaku, waktu; tidak pernah diubah | `CONFIRMED` (`LAB-DEC-252`) |
| Jadwal ulang ditolak | Tidak ada peristiwa (`INV-69`) | `CONFIRMED` |
| Isi awal tanggal rencana pesanan lama | **Bukan** peristiwa jadwal ulang — nilai awal diturunkan dari waktu diminta, tanpa baris riwayat | `PROPOSED`, `NON_BLOCKING_STANDARD` — riwayat hanya untuk keputusan manusia |
| Tanggal rencana yang dipilih saat pesanan lahir | Bagian dari pembuatan pesanan, bukan peristiwa jadwal ulang | `PROPOSED`, `NON_BLOCKING_STANDARD` |
| Pencatatan teknis (log) | Pelaku, pesanan, tanggal lama/baru; **tanpa** identitas pasien | `PROPOSED`, `NON_BLOCKING_STANDARD` — pola pencatat Lab yang ada |

Peristiwa jadwal ulang **tidak** menjadi baris Laporan Pembatalan (`INV-58` tetap: hanya `Order.Cancel` dan
`Examination.Cancel`).

### A9.11 Model integrasi

**Nol integrasi baru, nol sinkronisasi.** Penjaga `BC-REG` dan `BC-MCU` adalah **baca di tempat** saat tindakan dan
saat penanda dihitung. Kiosk membaca tanggal rencana lewat jalur kiosk Laboratorium yang ada, nol tulis (`LAB-DEC-266`).

| Pemanggil pembuatan pesanan | Perubahan | Kompatibilitas |
|---|---|---|
| Layar antrean dokter poli, IGD, Rawat Inap; MCU; layar Lab sendiri | Boleh mengirim tanggal rencana; **tidak mengirim = hari ini** | Pemanggil lama tidak berubah perilaku. Pemakaian di layar dokter = `S20-2` (`LAB-COORD-023`) |

**Idempotensi:** mengirim jadwal ulang yang sama dua kali tidak menghasilkan dua peristiwa — kiriman kedua berisi tanggal
yang sudah sama dengan tanggal rencana, sehingga ditolak `INV-66`. **Konkurensi:** dua petugas bersamaan → satu berhasil
lewat penjaga konkurensi pesanan yang ada (`CAP-P32-06`); deteksi layar basi = `ARCH-GAP-LAB-18`.

### A9.12 Dampak billing

**Tidak ada dampak charge yang diketahui.** Jadwal ulang tidak membuat, mengubah, membalik, atau memindah tagihan;
kelayakan tagih tetap lahir dari wadah (`INV-61`). Penolakan pada kunjungan selesai (`INV-64`) justru mencegah pekerjaan
menyusul ke kunjungan yang sudah ditutup Billing. Jalan keluar *batal lalu pesan ulang* (`INV-63`, `INV-65`) memakai alur
batal yang sudah ada dan penyerahannya ke Billing yang tidak disentuh.

### A9.13 Dampak keselamatan klinis

**Relevan terhadap keselamatan.** Batas yang dibuat eksplisit:

| Risiko | Batas | Wewenang |
|---|---|---|
| Pemeriksaan mendesak tertunda tanpa keputusan dokter | `INV-63` — CITO aktif menolak; hanya dokter pemesan yang mencabut CITO pemeriksaan | Dokter pemesan |
| Sampel yang sudah diambil menunggu ke hari lain (stabilitas spesimen) | `INV-62` — sesudah sampel diambil, hanya batal wadah/ambil ulang yang ada | Petugas berwenang |
| Pasien diperiksa padahal belum siap (mis. belum puasa) | Tanggal rencana **tidak** menghalangi (`INV-68`); penilaian kesiapan tetap pada petugas, **tidak berubah** dari sekarang | Petugas Lab |
| Pesanan tidak datang terlupakan | Penanda *Terlewat* pada daftar bawaan (`LAB-DC-069`); tanpa pembatalan otomatis | Petugas Lab |

Sumber kebenaran tanggal rencana: **pesanan Laboratorium**. Koreksi: jadwal ulang berikutnya. Audit: `LAB-DC-067`.

### A9.14 Gap arsitektur

| ID | Isi | Status | Dampak |
|---|---|---|---|
| `ARCH-GAP-LAB-17` | **Penempatan fisik peristiwa jadwal ulang.** Riwayat perpindahan yang ada (`LAB-DC-007`) mencatat perpindahan status dan tidak punya ruas tanggal lama/baru (`CAP-P32-02`). Pilihan: memperluas riwayat perpindahan dengan ruas tanggal, atau tempat riwayat tersendiri di dalam pesanan. Makna bisnisnya sama; arsitektur **tidak** memilih bentuk fisik | `PROPOSED`, `NON_BLOCKING_STANDARD` — **diputuskan di `design-business-module`** | Bentuk penyimpanan saja. Syarat apa pun pilihannya: `INV-58` (laporan pembatalan) tidak boleh menghitung jadwal ulang, dan `INV-69` |
| `ARCH-GAP-LAB-18` | **Layar basi.** Tindakan pesanan tidak membawa versi dari layar; penjaga konkurensi hanya menangkap balapan di server (`CAP-P32-06`). Karena `INV-67` memeriksa ulang kelayakan saat tindakan, layar basi tidak dapat melanggar invariant — paling buruk petugas menimpa tanggal yang baru saja dipindah rekannya, dan keduanya tercatat | `PROPOSED`, `NON_BLOCKING_STANDARD` (`LAB-RCG-001-r14` 0I.4) | Tidak mengubah konsep. `design-business-module` boleh menimbang membawa versi |
| `ARCH-GAP-LAB-19` | **`POST /lab-orders` tanpa `VAL-67`** (`LAB-OPEN-056`). Di luar `S20-1`; dicatat karena `INV-64` berbagi aturan kunjungan yang sama | `MISSING` (keputusan perbaikan) — **di luar scope** | Nol bagi `S20-1` |

**Nol gap `BLOCKING`.** `S20-2` tertahan di luar Laboratorium (`LAB-COORD-023`) dan tidak dirancang.

### A9.15 Kesiapan arsitektur

**`S20-1`: `DOMAIN_ARCHITECTURE_READY`.** `AGG-LAB-01` diperluas dengan satu value object (`LAB-DC-066`) dan satu entity
riwayat (`LAB-DC-067`); dua pandangan turunan (`LAB-DC-068`, `LAB-DC-069`); satu rujukan baru ke `BC-MCU` (`LAB-DC-070`);
sembilan invariant (`INV-61`..`INV-69`); nol status baru; satu kewenangan baru; nol dampak billing; batas keselamatan
eksplisit; tiga gap tidak memblokir. **Independen** dari `S20-2` dan `S1b`.

### A9.16 Handoff ke `design-business-module`

| Field | Nilai |
|---|---|
| Slice | `S20-1` |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001` revision 14, 0I) |
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` revision 12) |
| Snapshot | BE `4d2c0162`, FE `004524f4c`; decisions rev 143; capability map rev 10 |
| Konsep | `LAB-DC-001` (`Extend`), `LAB-DC-066`, `LAB-DC-067` (`New`, di dalam pesanan), `LAB-DC-068`, `LAB-DC-069` (turunan), `LAB-DC-070` (rujukan `BC-MCU`) |
| Invariant | `INV-61`..`INV-69`; diwarisi `INV-01`, `INV-58`, `INV-57` (pola satu rumus) |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-17`, `ARCH-GAP-LAB-18`; tiga baris `PROPOSED` A9.10 |
| Yang wajib dipakai ulang | Penjaga konkurensi pesanan; pola alasan `VAL-74`; penjaga kunjungan `VAL-67`; status sebelum ditahan pesanan dan wadah; tanggal operasional WIB (`AppDateTimeHelper`) dan pola tanggal murni MCU; pola atribut kewenangan + `PermissionRegistryValidator`; preseden seeder salin-kewenangan sekali jalan; nilai kategori periode daftar pantau dan prop `mode`; jalur kiosk Laboratorium; dialog beralasan pola Batal pesanan |
| Yang **tidak boleh** muncul | Status baru; job/pembatalan otomatis; batas jumlah/jarak; penghalang pengerjaan; jam/sesi; tulis ke MCU/Registrasi; endpoint pencabutan CITO permintaan; laporan jadwal ulang; peristiwa jadwal ulang di Laporan Pembatalan; perubahan bawaan kategori periode di API |

---

## A10. Revision 13 — `S17-1` penyerahan hasil Laboratorium kepada pasien (2026-11-27)

**Bagian ini menambah satu aggregate baru milik Laboratorium, `AGG-LAB-04` Dokumen Hasil untuk Pasien**, dan dua data
setelan Laboratorium yang menjaga gerbangnya. `AGG-LAB-01` Pesanan **tidak** diperluas: pesanan hanya **dibaca** (status
*Selesai*, disiplin, pemeriksaan dan perilisnya). **Nol status baru pada pesanan maupun pemeriksaan.**

*Penyerahan hasil kepada pasien* berarti dokumen hasil final satu nomor order sampai ke tangan pasien — dikirim lewat
WhatsApp oleh petugas, dicetak di loket, atau diunduh. Contoh yang dipakai sepanjang bagian ini: order
`LAB-RSMMC-000040` (Darah Lengkap + Gula Darah Puasa, Patologi Klinik) dirilis lengkap Senin 2 Desember 10.05 oleh
dr. Aditya; terbit dokumen versi 1. Patologi Klinik sudah diaktifkan Kepala Instalasi. Pukul 10.20 Gilang (Analis)
memilih *Kirim Hasil ke Pasien*, WhatsApp terbuka ke `6281234567890`, ia melampirkan PDF bersandi, mengirim dari
WhatsApp resmi rumah sakit, lalu memilih **Terkirim**. Kolom *Terkirim ke Pasien* menjadi `1`.

### A10.1 Identitas dan gerbang masuk

| Butir | Isi |
|---|---|
| Scope | **`S17-1`** — dokumen hasil final berversi per order dan arsipnya; *Preview* petugas; gerbang penyerahan (satu rumus untuk kirim, cetak, unduh); aktivasi penyerahan per disiplin; daftar pemeriksaan sensitif dan persetujuan kedua; kirim manual berbantu dan catatan pengirimannya; angka *Terkirim ke Pasien* dan penanda *Perlu kirim ulang*; kewenangan. **`S17-2`** (halaman verifikasi QR publik, tautan aman) **tidak** dirancang |
| Kesiapan requirement | `LAB-RCG-001` **revision 16** bagian 0J.8 + 0J.9: **`S17-1` utuh `READY_FOR_DOMAIN_DESIGN`**, independen dari `S17-2` |
| Decision ID yang mengikat | `LAB-DEC-278`..`LAB-DEC-298`; diwarisi `LAB-DEC-066`..`068`, `LAB-DEC-139`, `LAB-DEC-140`, `LAB-DEC-150`, `152`, `172`, `LAB-DEC-182` (ditegaskan `293`), `LAB-DEC-183` (diamandemen `279`, `284`), `LAB-DEC-184`, `LAB-DEC-185`; `LAB-DEC-280` hanya bagian *Dokter Lab*; `LAB-DEC-180` tanpa butir antrean. `AC-357`..`AC-376` |
| Bukti | Decisions **rev 147**; capability map **rev 11** (`CAP-P34-01`..`18`) pada BE `cce1dbf5` / FE `11b3aaece`; pergeseran ke BE `693941d5` / FE `48680f6de` diperiksa terbatas (putaran 35) — nol perubahan pada butir ini |
| Baseline rujukan | **Tidak dipakai** — seluruh aturan diputuskan pemilik modul; isi klinis (daftar sensitif, penyetuju) menunggu Kepala Instalasi |

### A10.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti |
|---|---|
| **Dokumen Hasil untuk Pasien** | Satu dokumen per nomor order PK/Mikrobiologi yang **seluruh** pemeriksaannya dirilis; isinya sama dengan lembar hasil untuk pasien (`LAB-EVD-005`). **Berbeda** dari dokumen hasil di rekam medis (`LAB-DC-057`, satu per pemeriksaan yang dirilis, milik `BC-MRC`) — keduanya tidak saling menggantikan |
| **Versi dokumen** | Satu terbitan dokumen yang dibekukan: nomor versi, waktu terbit, perilis, token QR, berkas arsip. Versi 1 terbit saat order *Selesai*; versi berikutnya hanya dari koreksi `S6` (`LAB-DEC-289`). Statusnya *berlaku* atau *sudah digantikan* |
| **Penyerahan** | Satu dari tiga jalur dokumen sampai ke pasien: **kirim WhatsApp**, **cetak** (*Print Hasil*), **unduh**. Ketiganya lewat **satu gerbang** (`LAB-DEC-139`) |
| **Gerbang penyerahan** | Jawaban *terbuka / tertutup beserta alasannya* bagi satu versi dokumen, dari tiga syarat: order *Selesai*, disiplin **diaktifkan**, dan — bila memuat pemeriksaan sensitif — versi itu **disetujui** |
| **Aktivasi penyerahan** | Setelan per disiplin (PK, Mikrobiologi), bawaan **nonaktif**, yang dinyalakan Kepala Instalasi sesudah konfirmasi klinis `LAB-SIGN-002` (`LAB-DEC-295`) |
| **Pemeriksaan sensitif** | Jenis pemeriksaan yang ditetapkan Kepala Instalasi (`LAB-OPEN-048`) sehingga hasilnya butuh **orang kedua** sebelum diserahkan (`LAB-DEC-182`, `294`). Contoh ilustratif — isinya belum ditetapkan: *Anti-HIV* |
| **Persetujuan penyerahan** | Keputusan *disetujui* atau *ditolak beralasan* oleh penyetuju kedua atas **satu versi** dokumen yang memuat pemeriksaan sensitif (`LAB-DEC-297`) |
| **Kirim manual berbantu** | Sistem membuka WhatsApp ke nomor pasien dan menyediakan salinan PDF; **petugas** mengirim dari WhatsApp resmi rumah sakit lalu menyatakan hasilnya. *Terkirim* = pernyataan petugas, bukan bukti gerbang pesan (`LAB-DEC-279`) |
| **Catatan pengiriman** | Satu baris per upaya kirim, *Terkirim* atau *Gagal* beralasan; tidak pernah diubah (`LAB-DEC-283`) |
| **Salinan WhatsApp** | Versi dokumen yang dikunci sandi pembuka = tanggal lahir pasien `HHBBTTTT`, dibuat saat diminta dan **tidak** diarsip (`LAB-DEC-290`) |
| **Preview** | Tampilan petugas sebelum/sesudah gerbang, bertanda air *BELUM FINAL — bukan untuk pasien*; **bukan** versi dokumen dan tidak dapat diserahkan (`LAB-DEC-287`) |
| **Perlu kirim ulang** | Penanda: pasien pernah dikirimi versi lama, versi berlaku belum pernah tercatat *Terkirim* (`LAB-DEC-285`, `298`) |

### A10.3 Peta bounded context — perubahan

**Nol context baru milik Laboratorium.** Satu hubungan baca baru ke data induk pasien untuk dua ruas; sisanya hubungan
yang sudah ada.

| Dari | Ke | Sifat | Dipakai oleh | Arah kebenaran |
|---|---|---|---|---|
| `BC-LAB` | **Data induk pasien** (modul `patient-management`) | **Baca, conformist** — **nomor WhatsApp** dan **tanggal lahir** pasien, lewat kunjungan order. Hubungan baca No. RM/nama yang sudah ada (A8.3) diperluas | Nomor tujuan (`INV-77`), sandi salinan WhatsApp (`INV-78`), isi dokumen | Data induk pasien pemiliknya. Laboratorium **tidak** menulis, tidak menormalkan di data induk, dan tidak menyediakan isian nomor lain (`LAB-DEC-282`, `292`) |
| `BC-LAB` | `BC-PLAT` | Hilir — pembangkit PDF (`QuestPDF`, `CAP-P34-01`), registri kewenangan (tiga aksi baru, A10.9), penyimpanan berkas privat | Terbit versi, arsip, salinan WhatsApp | `BC-PLAT` penyedia. Penyimpanan bersama belum ada (`LAB-COORD-019`) — `ARCH-GAP-LAB-24` |
| `BC-LAB` | `BC-MD` | Baca — jenis pemeriksaan | Daftar pemeriksaan sensitif **merujuk** jenis pemeriksaan | `BC-MD` pemilik katalog. Penanda *sensitif* **milik Laboratorium**, tidak ditulis ke katalog `BC-MD` |
| `BC-LAB` | `BC-MRC` | **Tidak berubah** — pendaftaran dokumen per rilis (`LAB-DC-057`) tetap | — | Dokumen untuk pasien **tidak** didaftarkan ke rekam medis sebagai dokumen kedua |
| `BC-LAB` | Gerbang WhatsApp platform | **Tidak ada** pada `S17-1` — jalur manual (`LAB-DEC-279`); kelak `LAB-COORD-011` | — | — |

**Yang tidak dibuat:** hubungan tulis ke data induk pasien; endpoint tanpa login; integrasi penyedia pesan; pendaftaran
dokumen pasien ke `BC-MRC`.

### A10.4 Katalog konsep domain

| ID | Nama | Klasifikasi | Context | Ownership | Identitas | Peran | Bukti |
|---|---|---|---|---|---|---|---|
| `LAB-DC-071` | **Dokumen Hasil untuk Pasien** | `AGGREGATE_ROOT` (`AGG-LAB-04`) | `BC-LAB` | **`New`** | Satu per nomor order (`LAB-DEC-067`); dirujuk lewat order | Pemilik versi, persetujuan, dan catatan pengiriman | `LAB-DEC-067`, `284` |
| `LAB-DC-072` | **Versi Dokumen** | `ENTITY` di dalam `AGG-LAB-04` | `BC-LAB` | **`New`** | Nomor versi berurutan dari 1 per dokumen; dibekukan sesudah terbit | Nomor dokumen, waktu terbit, perilis, status *berlaku*/*sudah digantikan*, token, berkas arsip | `LAB-DEC-140`, `183` butir 1, `284`, `289` |
| `LAB-DC-073` | **Token Verifikasi** | `VALUE_OBJECT` pada `LAB-DC-072` | `BC-LAB` | **`New`** | Acak per versi; dapat dicabut | Isi kode QR; tidak memuat identitas pasien atau nomor order | `LAB-DEC-140`, `184`, `291` |
| `LAB-DC-074` | **Berkas Arsip Versi** | `VALUE_OBJECT` (rujukan berkas) pada `LAB-DC-072` | `BC-LAB` (isi), `BC-PLAT` (penyimpanan) | **`New`** | Satu per versi; tidak dihapus | PDF tanpa sandi, dikunci dari pengeditan, di penyimpanan privat | `LAB-DEC-185`, `284` |
| `LAB-DC-075` | **Persetujuan Penyerahan** | `ENTITY` di dalam `AGG-LAB-04` | `BC-LAB` | **`New`** | Identitas sendiri; menempel pada satu versi; tidak diubah | *Disetujui* / *ditolak* + alasan, penyetuju, waktu | `LAB-DEC-182`, `294`, `297` |
| `LAB-DC-076` | **Catatan Pengiriman** | `ENTITY` di dalam `AGG-LAB-04` | `BC-LAB` | **`New`** — menggantikan rancangan bagian 13 arsitektur backend (`LabResultDelivery`), yang belum dibangun | Identitas sendiri; tidak diubah atau dihapus | Pelaku, waktu, nomor tujuan snapshot, saluran *WhatsApp manual*, versi, *Terkirim*/*Gagal*, alasan | `LAB-DEC-066`, `281`..`283` |
| `LAB-DC-077` | **Gerbang Penyerahan** | `ADAPTER/VIEW` (aturan turunan) | `BC-LAB` | **`New`** — dihitung, tidak disimpan | Tanpa identitas | Satu jawaban bagi kirim, cetak, unduh, dan penanda layar | `LAB-DEC-139`, `287`, `293`..`297` |
| `LAB-DC-078` | **Angka Terkirim dan Perlu Kirim Ulang** | `ADAPTER/VIEW` | `BC-LAB` | **`New`** — dihitung dari `LAB-DC-072` + `LAB-DC-076` | Tanpa identitas | Kolom *Terkirim ke Pasien* dan penanda di Hasil dan Riwayat | `LAB-DEC-066`, `283`, `285`, `298` |
| `LAB-DC-079` | **Aktivasi Penyerahan per Disiplin** | `ENTITY` (setelan berhistori) | `BC-LAB` | **`Extend`/`New`** — penempatan fisiknya `ARCH-GAP-LAB-21` | Satu per disiplin PK/Mikrobiologi | Aktif/nonaktif + jejak perubahan (siapa, kapan, alasan) | `LAB-DEC-295`, `296` |
| `LAB-DC-080` | **Daftar Pemeriksaan Sensitif** | `REFERENCE_DATA` | `BC-LAB` | **`New`** — merujuk jenis pemeriksaan `BC-MD` | Satu baris per jenis pemeriksaan yang ditandai | Syarat persetujuan kedua; isinya `LAB-OPEN-048` | `LAB-DEC-182`, `294` |
| `LAB-DC-081` | **Salinan WhatsApp Bersandi** | `ADAPTER/VIEW` (berkas turunan) | `BC-LAB` | **`New`** — dibuat dari `LAB-DC-074` saat diminta, tidak disimpan | Tanpa identitas | Berkas yang dilampirkan petugas | `LAB-DEC-290` |
| `LAB-DC-082` | **Preview Belum Final** | `ADAPTER/VIEW` | `BC-LAB` | **`New`** — dibuat saat diminta | Tanpa identitas | Pemeriksaan isi oleh petugas; bertanda air | `LAB-DEC-287` |
| `LAB-DC-083` | **Kontak dan identitas pasien** (rujukan) | `EXTERNAL_CONTRACT` | Data induk pasien | `Existing` — **dibaca**: nomor WhatsApp, tanggal lahir, No. RM, nama | Milik Manajemen Pasien | Nomor tujuan, sandi, isi dokumen | `CAP-P34-12`, F34-7 |
| `LAB-DC-001` | Pesanan Laboratorium | `AGGREGATE_ROOT` (`AGG-LAB-01`) | `BC-LAB` | `Existing` — **dibaca** | Tetap | Status *Selesai*, disiplin, nomor cetak | `LAB-DEC-139`, `172`; `CAP-P34-05` |
| `LAB-DC-052` | Rilis Hasil | `VALUE_OBJECT` pada `LAB-DC-002` | `BC-LAB` | `Existing` — **dibaca** | Tetap | Isi dokumen; daftar perilis bagi `INV-74` | `LAB-DEC-150`, `152`; `CAP-P34-03` |

**Fakta yang dibaca — seluruhnya sudah ada:** status pesanan *Selesai* turunan rilis seluruh pemeriksaan (`CAP-P34-05`);
hasil dan pelaku rilis per pemeriksaan (`CAP-P34-03`); nomor cetak per disiplin (`LAB-DEC-117`, `170`); nomor WhatsApp
dan tanggal lahir pasien (`CAP-P34-12`).

### A10.5 Invariant

| Invariant | Isi | Contoh |
|---|---|---|
| `INV-70` | **Satu dokumen per order**; versinya bernomor berurutan mulai 1; **tepat satu** versi *berlaku* pada satu waktu sesudah versi 1 terbit (`LAB-DEC-067`, `140`) | `LAB-RSMMC-000040` punya dokumen dengan versi 1 *berlaku*; tidak ada dokumen kedua untuk order yang sama |
| `INV-71` | Versi 1 terbit **hanya** bila order PK/Mikrobiologi *Selesai* — seluruh pemeriksaan tak-batal dirilis, Mikrobiologi tidak `Sementara`. **Patologi Anatomi tidak pernah** menerbitkan dokumen pada slice ini. Terbit versi **tidak** bergantung pada gerbang (`LAB-DEC-139`, `172`, `284`, `288`) | Mikrobiologi dirilis `Sementara` → tidak ada versi; dirilis `Definitif` → versi 1 terbit walau disiplin belum diaktifkan |
| `INV-72` | Versi n+1 lahir **hanya** dari koreksi hasil sesudah rilis (`S6`) — hari ini tidak ada pemicunya. Saat lahir, versi n menjadi *sudah digantikan* dan tokennya dicabut, dalam satu kejadian (`LAB-DEC-140`, `180`, `289`) | Hari ini: setiap dokumen hanya punya versi 1 |
| `INV-73` | **Satu rumus gerbang** (`LAB-DC-077`) bagi satu versi: *berlaku* **dan** order *Selesai* **dan** disiplin **aktif** **dan** (tidak memuat pemeriksaan sensitif tak-batal **atau** versi itu **disetujui**). Dipakai kirim, cetak, unduh, **dan** penanda layar; diperiksa ulang saat tindakan dijalankan. *Preview* tidak melewati gerbang (`LAB-DEC-139`, `287`, `293`..`297`; pola `INV-57`/`INV-67`) | PK belum aktif → tertutup *Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Klinik*; Anti-HIV belum disetujui → tertutup *Menunggu persetujuan penyerahan hasil sensitif* |
| `INV-74` | Persetujuan penyerahan diberikan pemegang kewenangan penyetuju yang **bukan perilis** pemeriksaan mana pun pada order; menempel pada **satu versi**; catatan tidak pernah diubah; penolakan **tidak final** — versi yang sama dapat disetujui kemudian, kedua catatan tetap. Persetujuan diminta hanya bila versi memuat pemeriksaan sensitif (`LAB-DEC-182`, `294`, `297`) | dr. Aditya merilis GDP → tidak dapat menyetujui order itu; dr. Bima menyetujui versi 1 → tidak berlaku bagi versi 2 kelak |
| `INV-75` | Catatan pengiriman **hanya** boleh dibuat untuk versi *berlaku* yang gerbangnya **terbuka** saat dicatat; hasilnya *Terkirim* atau *Gagal*; *Gagal* wajib alasan (*Nomor tidak terdaftar di WhatsApp*, *Pasien menolak dikirim*, *Lainnya* + keterangan wajib); tidak pernah diubah atau dihapus; tanpa batas jumlah (`LAB-DEC-281`, `283`) | Kiriman ke-4 diterima; *Lainnya* tanpa keterangan ditolak; salah pilih *Terkirim* dikoreksi dengan baris *Gagal* berketerangan |
| `INV-76` | **Angka *Terkirim ke Pasien*** = jumlah catatan *Terkirim* untuk dokumen order itu (seluruh versi); **tidak pernah disimpan**. **Perlu kirim ulang** = ada catatan *Terkirim* atas versi lama **dan** nol catatan *Terkirim* atas versi berlaku (`LAB-DEC-066`, `283`, `285`, `298`) | Dua *Terkirim* versi 1, lalu versi 2 terbit → angka `2`, *Perlu kirim ulang*; satu *Terkirim* versi 2 → angka `3`, penanda hilang |
| `INV-77` | Nomor tujuan **hanya** nomor WhatsApp data induk pasien, dinormalkan (buang selain angka; awalan `0`/`8` → `62`; wajib `628…`, 10–15 angka) **saat** tindakan; kosong atau gagal → tindakan kirim ditolak beralasan; nomor ternormalkan disalin ke catatan sebagai **snapshot** (`LAB-DEC-282`, `292`) | `+62 812-3456-7890` → snapshot `6281234567890`; `0215551234` → *Nomor WhatsApp pasien tidak valid — perbarui di data pasien*; nomor diubah sesudahnya → catatan lama tetap |
| `INV-78` | Arsip versi dan *Print Hasil* **tanpa sandi**; salinan WhatsApp = arsip yang sama yang dikunci **sandi pembuka tanggal lahir `HHBBTTTT`**; ketiganya dikunci dari pengeditan; salinan **tidak** disimpan. Tanggal lahir kosong → tindakan kirim ditolak beralasan (`LAB-DEC-284`, `290`) | Pasien lahir 4 Maret 1978 → sandi `04031978` |
| `INV-79` | Token verifikasi **acak per versi**, tidak dapat diturunkan dari nomor cetak, No. RM, maupun identitas order; QR tidak memuat data pasien; **nol** jalur tanpa login pada `S17-1` (`LAB-DEC-140`, `184`, `291`) | Dua versi → dua token berbeda; memindai QR hari ini tidak menampilkan apa pun dari rumah sakit |
| `INV-80` | Aktivasi per disiplin bawaan **nonaktif**; setiap perubahan tercatat (pelaku, waktu, alasan) dan dapat dibalik; menonaktifkan tidak mengubah versi, arsip, persetujuan, maupun catatan pengiriman (`LAB-DEC-295`, `296`) | Kepala Instalasi menonaktifkan PK karena insiden → seluruh gerbang PK tertutup; angka *Terkirim* tidak berubah |
| `INV-81` | Berkas arsip tinggal di **penyimpanan privat**; dibuka hanya lewat jalur terautentikasi berkewenangan; setiap cetak dan unduh **teraudit** (`LAB-DEC-185`) | Unduh versi 1 oleh Gilang tercatat siapa dan kapan |

**Yang tidak boleh muncul:** status `Pending`/`Delivered` pada jalur manual; kolom angka tersimpan; isian nomor tujuan
lain; batas jumlah kirim; jalur tanpa login; syarat Profesor bergelar; persetujuan oleh perilis order; persetujuan lintas
versi; gerbang terbuka tanpa aktivasi; dokumen Patologi Anatomi; tulis ke data induk pasien atau katalog `BC-MD`.

### A10.6 Model aggregate

**`AGG-LAB-04` Dokumen Hasil untuk Pasien — baru.** Ia tidak dimasukkan ke `AGG-LAB-01` karena lifecycle-nya dimulai
**sesudah** pesanan *Selesai* dan berlanjut lama sesudahnya (kirim ulang, versi koreksi, persetujuan), sedangkan pesanan
sudah membesar (`ARCH-GAP-LAB-05`, `06`). Penjaga yang membaca pesanan (`INV-71`, `INV-73`, `INV-74`) membaca keadaan
pesanan pada saat tindakan; pesanan tidak dikunci bersama dokumen.

| Tindakan bisnis | Wewenang | Invariant yang diperiksa | Menerbitkan fakta? |
|---|---|---|---|
| **Menerbitkan versi 1** | Sistem, ketika order menjadi *Selesai* (`ARCH-GAP-LAB-20`) | `INV-70`, `INV-71`, `INV-79` | Tidak keluar `BC-LAB` |
| Menerbitkan versi berikutnya | Sistem, dari koreksi `S6` — **belum ada pemicu** | `INV-70`, `INV-72`, `INV-79` | Tidak |
| **Menyetujui / menolak penyerahan** | Penyetuju kedua (A10.9) | `INV-74` | Tidak |
| **Mencatat pengiriman** (*Terkirim*/*Gagal*) | Pemegang kewenangan kirim | `INV-73`, `INV-75`, `INV-77`, `INV-78` | Tidak |
| Menyediakan salinan WhatsApp | Pemegang kewenangan kirim | `INV-73`, `INV-77`, `INV-78` | Tidak — tanpa catatan sampai petugas menyatakan hasil |
| Mencetak / mengunduh versi | Pemegang kewenangan cetak/unduh (`ARCH-GAP-LAB-23`) | `INV-73`, `INV-81` | Tidak — teraudit, tidak menambah angka |
| Membuka *Preview* | Pemegang hak baca hasil | — (tanpa gerbang) | Tidak |

**Di luar aggregate (setelan Laboratorium):**

| Tindakan | Wewenang | Invariant |
|---|---|---|
| **Mengaktifkan / menonaktifkan penyerahan per disiplin** | Pemegang kewenangan aktivasi (bawaan Kepala Instalasi) | `INV-80` |
| Mengubah daftar pemeriksaan sensitif | Usulan: kewenangan aktivasi yang sama (`ARCH-GAP-LAB-21`) | — |

### A10.7 Model relasi

| Dari | Ke | Arti | Kardinalitas | Wajib / opsional | Hapus / arsip |
|---|---|---|---|---|---|
| Pesanan (`LAB-DC-001`) | Dokumen (`LAB-DC-071`) | Dokumen hasil order | 1 : 0..1 — ada sesudah *Selesai* | Opsional | **Tidak dihapus**; pesanan tidak dihapus sesudah *Selesai* |
| Dokumen | Versi (`LAB-DC-072`) | Terbitan berurutan | 1 : 1..n | Wajib ≥ 1 | Tidak dihapus; versi lama *sudah digantikan* |
| Versi | Token (`LAB-DC-073`), Berkas arsip (`LAB-DC-074`) | Isi QR, PDF beku | 1 : 1 masing-masing | Wajib | Token dicabut, berkas tidak dihapus |
| Versi | Persetujuan (`LAB-DC-075`) | Keputusan penyetuju kedua | 1 : 0..n, berurutan waktu | Opsional — hanya versi bersensitif | Tidak dihapus |
| Versi | Catatan pengiriman (`LAB-DC-076`) | Upaya kirim atas versi itu | 1 : 0..n | Opsional | Tidak dihapus |
| Disiplin (PK, Mikrobiologi) | Aktivasi (`LAB-DC-079`) | Keadaan gerbang per disiplin + jejak | 1 : 1 keadaan, 1 : 0..n perubahan | Wajib — bawaan nonaktif | Jejak tidak dihapus |
| Jenis pemeriksaan (`BC-MD`) | Daftar sensitif (`LAB-DC-080`) | Penanda milik Lab | 1 : 0..1 | Opsional | Penandaan dicabut, jejak tetap |
| Catatan pengiriman | Kontak pasien (`LAB-DC-083`) | Nomor saat dikirim | Snapshot nilai, **bukan** rujukan | Wajib pada catatan | Tidak ikut berubah |

### A10.8 Model lifecycle

**Nol status baru pada pesanan maupun pemeriksaan.** Lifecycle baru hanya milik konsep baru:

| Konsep | Keadaan | Transisi | Pemicu | Ilegal |
|---|---|---|---|---|
| Versi dokumen | *Berlaku* → *Sudah digantikan* | Satu arah | Terbit versi berikutnya (`S6`) | Kembali *berlaku*; dua versi *berlaku* |
| Persetujuan per versi | *Belum diputuskan* → *Disetujui* / *Ditolak*; *Ditolak* → *Disetujui* | Catatan bertambah, tidak diubah | Penyetuju kedua | Disetujui oleh perilis; persetujuan berpindah versi |
| Catatan pengiriman | Lahir *Terkirim* atau *Gagal* — **tanpa transisi** | — | Petugas | `Pending`/`Delivered` pada jalur manual; mengubah *Gagal* menjadi *Terkirim* |
| Aktivasi per disiplin | *Nonaktif* ↔ *Aktif* | Dapat dibalik, tercatat | Kepala Instalasi | Aktif tanpa jejak |

**Koreksi:** catatan pengiriman yang keliru dikoreksi dengan catatan baru; hasil yang keliru dikoreksi lewat `S6`
(versi baru). **Pembatalan:** order *Selesai* tidak dibatalkan; menonaktifkan disiplin menutup gerbang tanpa menghapus apa
pun. **Reopen:** pembukaan kembali hasil sesudah rilis tidak ada (`VAL-143`); bila kelak ada, ia lewat `S6`.

### A10.9 Tanggung jawab authorization

| Tindakan | Siapa | Dasar |
|---|---|---|
| Mencatat pengiriman, menyediakan salinan WhatsApp | Pemegang **kewenangan kirim hasil ke pasien** — tersendiri, bawaan Analis Laboratorium; jabatan lain lewat Role Access | `LAB-DEC-286` |
| Menyetujui / menolak penyerahan sensitif | Pemegang **kewenangan penyetuju penyerahan** (`LabResultPatientDeliveryApprover`), ditunjuk Kepala Instalasi lewat Role Access; **bukan perilis** order itu | `LAB-DEC-182`, `297` |
| Mengaktifkan / menonaktifkan penyerahan per disiplin | Pemegang **kewenangan aktivasi** — tersendiri, bawaan **hanya** Kepala Instalasi; `LabDisciplineSetting : Update` tidak cukup | `LAB-DEC-296` |
| Mengubah daftar pemeriksaan sensitif | `PROPOSED`: kewenangan aktivasi yang sama | `LAB-DEC-294` — `ARCH-GAP-LAB-21` |
| Mencetak / mengunduh versi | `PROPOSED` — ditetapkan desain | `ARCH-GAP-LAB-23` |
| Membuka *Preview*, membaca riwayat pengiriman dan persetujuan | Pemegang hak baca hasil Laboratorium | `LAB-DEC-286`, `287` |
| Kiosk, pasien, pengguna tanpa login | **Tidak ada** | `LAB-DEC-291` |

Kewenangan **ditegakkan di server**. Penanda gerbang dan penyembunyian tombol hanyalah kenyamanan (`INV-73`). Gerbang dan
kewenangan adalah dua pemeriksaan terpisah: berwenang tetapi gerbang tertutup → nonaktif beralasan; tidak berwenang →
tidak tampil / `403`.

### A10.10 Model audit dan histori

| Kejadian | Dicatat | Status |
|---|---|---|
| Versi terbit, versi digantikan, token dicabut | **Ya** — pada versi: waktu, perilis, sebab | `CONFIRMED` (`LAB-DEC-140`, `183`) |
| Persetujuan dan penolakan | **Ya** — penyetuju, waktu, versi, alasan; tidak diubah | `CONFIRMED` (`LAB-DEC-297`) |
| Upaya kirim | **Ya** — catatan pengiriman lengkap; tidak diubah | `CONFIRMED` (`LAB-DEC-283`) |
| Aktivasi dan penonaktifan | **Ya** — pelaku, waktu, alasan | `CONFIRMED` (`LAB-DEC-295`) |
| Perubahan daftar sensitif | Jejak penandaan dan pencabutan | `PROPOSED`, `NON_BLOCKING_STANDARD` |
| Cetak dan unduh versi | Teraudit — pelaku, waktu, versi; **tidak** menambah angka | `CONFIRMED` sifatnya (`LAB-DEC-185`); bentuknya `ARCH-GAP-LAB-23` |
| Salinan WhatsApp disediakan tanpa catatan hasil | Pencatatan teknis saja | `PROPOSED`, `NON_BLOCKING_STANDARD` |
| *Preview* dibuka | Tidak dicatat | `PROPOSED`, `NON_BLOCKING_STANDARD` — bukan penyerahan |
| Pencatatan teknis (log) | Pelaku, nomor order, versi, hasil; **tanpa** nomor WhatsApp, tanggal lahir, nilai hasil, maupun alasan bebas | `PROPOSED`, `NON_BLOCKING_STANDARD` — pola Lab (bagian 33.10 butir 4 arsitektur backend) |

### A10.11 Model integrasi

**Nol integrasi otomatis keluar rumah sakit.** WhatsApp dibuka di perangkat petugas lewat tautan `wa.me` berisi nomor dan
teks pesan (pola Registrasi, `CAP-P34-13`); berkas dilampirkan manusia. Hasil kirim adalah **pernyataan petugas**.

| Titik | Perilaku | Kegagalan | Idempotensi |
|---|---|---|---|
| Terbit versi saat order *Selesai* | Sinkron atau tertunda — `ARCH-GAP-LAB-20` | Kegagalan membangkitkan PDF **tidak** membatalkan *Selesai* maupun rilis (`LAB-DEC-183` butir 5); versi diterbitkan ulang sampai berhasil | Unik per (dokumen, nomor versi) — terbit dua kali tidak melahirkan dua versi 1 |
| Penyimpanan arsip | Penyimpanan privat per area (`ARCH-GAP-LAB-24`) | Berkas gagal tersimpan → versi tidak dianggap terbit | Satu berkas per versi |
| Salinan WhatsApp | Dibangkitkan dari arsip saat diminta | Gagal → tindakan ditolak, nol catatan | Tanpa efek tersimpan |
| Mencatat hasil kirim | Satu tindakan petugas | — | **Klik ganda** dapat melahirkan dua catatan dan angka ganda — `ARCH-GAP-LAB-22` |
| Gerbang WhatsApp platform kelak | `LAB-COORD-011`; status `Pending`/`Delivered` dan antrean versi koreksi hidup di sana (`LAB-DEC-283`, `298`) | — | — |

**Konkurensi:** dua penyetuju bersamaan → keduanya tercatat (catatan bertambah, `INV-74`); terbit versi berbarengan dengan
koreksi kelak → dijaga keunikan nomor versi (`INV-70`).

### A10.12 Dampak billing

**Tidak ada dampak charge yang diketahui.** Terbit, persetujuan, kirim, cetak, dan unduh tidak membuat, mengubah, atau
membalik tagihan; gerbang **tidak** memeriksa pelunasan — tidak ada keputusan yang memintanya. Bila kelak rumah sakit
ingin menahan hasil sampai lunas, itu keputusan baru (`grill-me`), bukan tafsiran desain.

### A10.13 Dampak keselamatan klinis

**Relevan terhadap keselamatan dan privasi.** Batas yang dibuat eksplisit:

| Risiko | Batas | Wewenang |
|---|---|---|
| Pasien menerima hasil yang belum diverifikasi | `INV-71`, `INV-73` — hanya order yang seluruhnya dirilis empat mata; *Preview* bertanda air dan tidak dapat diserahkan | Dokter berkewenangan rilis |
| Hasil sensitif sampai ke pasien tanpa pendampingan | `INV-73`, `INV-74` — orang kedua yang bukan perilis, per versi | Penyetuju kedua; daftar oleh Kepala Instalasi |
| Penyerahan dimulai sebelum rumah sakit siap | `INV-80` — bawaan nonaktif per disiplin; dibuka Kepala Instalasi sesudah `LAB-SIGN-002` | Kepala Instalasi |
| Hasil terkirim ke orang yang salah | `INV-77` (hanya nomor data induk, ternormalkan) + `INV-78` (sandi tanggal lahir) | Petugas; data induk oleh Manajemen Pasien |
| Pasien memegang versi yang sudah dikoreksi | `INV-72`, `INV-76` — versi lama *sudah digantikan*; penanda *Perlu kirim ulang* | Petugas kirim; koreksi oleh `S6` |
| Kebocoran lewat QR atau log | `INV-79`, A10.10 — token acak tanpa data pasien; log tanpa nomor, tanggal lahir, dan nilai hasil | — |

Sumber kebenaran isi: **rilis hasil** (`LAB-DC-052`); dokumen adalah **bekuan** isi itu per versi. Koreksi: `S6`.
Audit: A10.10.

### A10.14 Gap arsitektur

| ID | Isi | Status | Dampak |
|---|---|---|---|
| `ARCH-GAP-LAB-20` | **Saat terbit versi 1:** di dalam penyelesaian order (sinkron) atau tertunda sesudahnya (mis. saat pertama diminta / proses latar). Syarat apa pun pilihannya: kegagalan PDF tidak membatalkan *Selesai*; isi diambil dari hasil yang sudah dirilis dan terkunci (`VAL-143`), sehingga isinya sama kapan pun dibangkitkan; nomor versi unik | `PROPOSED`, `NON_BLOCKING_STANDARD` — **diputuskan di `design-business-module`** | Bentuk eksekusi saja |
| `ARCH-GAP-LAB-21` | **Penempatan fisik aktivasi dan daftar sensitif.** Lab sudah punya setelan per disiplin (`LabDisciplineSetting`); aktivasi dapat menjadi ruasnya dengan jejak perubahan tersendiri, atau setelan tersendiri. Daftar sensitif: penanda milik Lab yang merujuk jenis pemeriksaan. Kewenangan mengubah daftar sensitif belum ditanyakan — usulan: kewenangan aktivasi | `PROPOSED`, `NON_BLOCKING_STANDARD` | Kewenangan daftar sensitif dapat ditanyakan pada persetujuan kontrak |
| `ARCH-GAP-LAB-22` | **Klik ganda pada *Terkirim*.** Setiap catatan adalah upaya kirim, sehingga dua catatan dari satu tindakan menggandakan angka. Pilihan: kunci idempotensi dari layar, atau penjaga versi dokumen | `PROPOSED`, `NON_BLOCKING_STANDARD` | Integritas angka; diputuskan desain |
| `ARCH-GAP-LAB-23` | **Kewenangan dan jejak cetak/unduh.** `LAB-DEC-286` memisahkan kirim dari cetak, tetapi kewenangan cetak hasil untuk pasien belum ada di kode (tombol *Print Hasil* nonaktif, `CAP-P34-17`) | `PROPOSED`, `NON_BLOCKING_STANDARD` | Ditetapkan desain bersama kontrak izin; persetujuan kontrak dapat menanyakannya |
| `ARCH-GAP-LAB-24` | **Penyimpanan privat.** Layanan bersama belum ada (`LAB-COORD-019`); pola per area Radiologi (`FileStorage:PrivateRootPath`, `CAP-P34-11`) memenuhi `LAB-DEC-185`. Masa simpan dan kapasitas `LAB-OPEN-058` | `PROPOSED`, `NON_BLOCKING_STANDARD` bagi desain | **Implementasi** menunggu penerimaan pola per area oleh pemilik platform atau pemilik modul |
| `ARCH-GAP-LAB-25` | **Bentuk nomor dokumen:** nomor cetak per disiplin (`LAB-DEC-117`, `170`) + versi (usulan `LAB-RCG-001-r12` 0G.10) | `PROPOSED`, `NON_BLOCKING_STANDARD` | Bunyi nomor pada dokumen |
| `ARCH-GAP-LAB-26` | **Lisensi `QuestPDF` *Community*** (`UNK-P34-01`) | `MISSING` (platform) | Risiko produksi bersama 16 layanan; tidak mengubah arsitektur |

**Nol gap `BLOCKING`.** Penahan **aktivasi** (bukan arsitektur): `LAB-SIGN-002`, isi `LAB-OPEN-048`, penunjukan penyetuju
— lewat nota `LAB-OPEN-057`.

### A10.15 Kesiapan arsitektur

**`S17-1`: `DOMAIN_ARCHITECTURE_READY`.** Satu aggregate baru `AGG-LAB-04` (`LAB-DC-071`) dengan tiga entity
(`LAB-DC-072`, `075`, `076`) dan dua value object (`LAB-DC-073`, `074`); empat pandangan turunan (`LAB-DC-077`, `078`, `081`,
`082`); satu setelan berhistori (`LAB-DC-079`) dan satu data rujukan (`LAB-DC-080`) milik Laboratorium; satu rujukan baca
yang diperluas ke data induk pasien (`LAB-DC-083`); dua belas invariant (`INV-70`..`INV-81`); nol status baru pada pesanan
dan pemeriksaan; tiga kewenangan baru; nol dampak billing; batas keselamatan dan privasi eksplisit; tujuh gap tidak
memblokir. **Independen** dari `S17-2`.

### A10.16 Handoff ke `design-business-module`

| Field | Nilai |
|---|---|
| Slice | `S17-1` (`BE-LAB-41` dan pasangan frontend) |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001` revision 16, 0J.8–0J.9) |
| Kesiapan arsitektur | `DOMAIN_ARCHITECTURE_READY` (`LAB-DA-001` revision 13) |
| Snapshot | BE `693941d5`, FE `48680f6de`; decisions rev 147; capability map rev 11 |
| Konsep | `LAB-DC-071`..`LAB-DC-083`; dibaca `LAB-DC-001`, `LAB-DC-052` |
| Invariant | `INV-70`..`INV-81`; diwarisi `INV-57`/`INV-67` (pola satu rumus) |
| Rancangan yang digantikan | Arsitektur backend bagian 13 (`LabResultDelivery`, 2026-09-17): log + angka turunan + snapshot nomor **dipertahankan**; ditambah rujukan versi, saluran *WhatsApp manual*, alasan gagal pilihan, dan penempatan di dalam `AGG-LAB-04` |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-20`..`25`; baris `PROPOSED` A10.9 dan A10.10 |
| Yang wajib dipakai ulang | `QuestPDF` + pola kunci PDF slip gaji (`CAP-P34-02`); pola penyimpanan privat Radiologi (`CAP-P34-11`); `normalizeWhatsAppPhone`/`buildWhatsAppUrl` sebagai acuan aturan (`CAP-P34-12`, `13`); kolom *Terkirim ke Pasien* dan tombol yang ada di Hasil dan Riwayat (`CAP-P34-16`, `17`); ruas `deliveryBlockedReason` (`CAP-P34-06`); status *Selesai* turunan (`CAP-P34-05`); pola atribut kewenangan + `PermissionRegistryValidator`; setelan per disiplin yang ada; tanggal operasional WIB |
| Yang **tidak boleh** muncul | Seluruh daftar *yang tidak boleh muncul* A10.5; tabel `LabResultDelivery` di luar `AGG-LAB-04`; dokumen kedua di `BC-MRC`; perubahan status pesanan/pemeriksaan |

---

## A11. Revision 14 — Slice `S4e` validasi dan rilis Patologi Anatomi (2026-12-10)

### A11.1 Identitas dan gerbang masuk

| Field | Value |
|---|---|
| Scope | **`S4e`** — validasi, rilis, dan *Kembalikan ke penulis* atas **laporan** Patologi Anatomi, beserta akibatnya pada antrean, penyelesaian order, rekam medis, laporan, Beranda, dan penyerahan hasil ke pasien |
| Masukan | decisions **rev 153** (amendment pass putaran 40: `LAB-DEC-318`..`323`, BR-160; `LAB-DEC-174` sebagaimana ditajamkan `LAB-DEC-319`); `LAB-RCG-001` rev 12 bagian 0G (`S4e` `READY_FOR_DOMAIN_DESIGN`) |
| Dibangun di atas | A4 (laporan PA per pesanan, `INV-32`..`INV-40`), A5/A6 (validasi dan rilis PK/Mikro, `INV-41`..`INV-52`), A10 (dokumen hasil untuk pasien, `INV-70`..`INV-81`) |
| Kesiapan | **`DOMAIN_ARCHITECTURE_READY`** — nol konsep tersimpan baru di luar kolom fakta laporan; nol gap memblokir. Pemakaian nyata tetap tertahan `LAB-SIGN-002`, `LAB-REQ-027`, `LAB-REQ-028` |

**A11 memperluas A5/A6, tidak menyalinnya.** Lapis jabatan, lapis orang (kredensial Human Resource), daftar alasan
pengembalian, dan pendaftaran rekam medis dipakai ulang apa adanya. Yang berbeda hanya **satuannya** — laporan per
pesanan, bukan pemeriksaan — dan **aturan empat matanya** (`LAB-DEC-174`, `LAB-DEC-319`).

### A11.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti | Bukan |
|---|---|---|
| **Penulis laporan PA** | Pengguna yang **memfinalkan** laporan (`FinalizedByUserId`) | Penanggung jawab analis (`AnalystUserId`) — itu peran lain pada laporan yang sama |
| **Validasi laporan PA** | Sp.PA berkode validasi PA menyatakan laporan yang sudah Final benar | Final — Final berarti penulis selesai menulis (`LAB-DEC-088`) |
| **Rilis laporan PA** | Sp.PA lain berkode rilis PA menjadikan laporan dokumen klinis pasien | Kirim ke pasien — itu `S17-1`, dengan gerbangnya sendiri |
| ***Kembalikan ke penulis*** | Membatalkan validasi laporan yang belum dirilis, beralasan; laporan kembali Draft | Buka kembali (`Reopen`) — itu tindakan penulis atas laporan Final yang **belum** divalidasi |

### A11.3 Peta bounded context — perubahan

Nol context baru. `Laboratory Operations` memegang seluruh aturan. `Medical Record` (`rekam-medis`) menerima satu jenis
dokumen yang **sudah ada** (`PathologyAnatomyResult`) lewat `INT-08` yang sama; pembacanya ditulis di modul
Laboratorium (`RM-DEC-063`). `Workforce` (Human Resource) menyediakan dua kode kewenangan baru lewat pembaca yang sama
(`LAB-DC-055`).

### A11.4 Katalog konsep domain

| ID | Konsep | Jenis | Pemilik | Status | Isi |
|---|---|---|---|---|---|
| `LAB-DC-084` | **Pengesahan Laporan PA** | `VALUE_OBJECT` pada `LabPathologyReport` | Laboratorium | `EXTENSION` | Fakta validasi (waktu, pelaku, jabatan saat itu, penunjukan) dan fakta rilis (sama), plus token versi. **Fakta, bukan status** — keadaan laporan tetap diturunkan (`INV-36` dipertahankan) |
| `LAB-DC-085` | **Stempel Rilis Pemeriksaan PA** | Turunan tersimpan pada `LabExamination` | Laboratorium | `EXTENSION` | Saat laporan dirilis, setiap pemeriksaan terhitung pesanan itu menerima fakta validasi dan rilis yang **sama** dengan laporan. Ada supaya seluruh pembaca `ReleasedAt` yang sudah berdiri (`F40-4`) tidak bercabang per disiplin |
| `LAB-DC-086` | **Butir Antrean Laporan PA** | `ADAPTER/VIEW` | Laboratorium | `NEW` | Satu baris antrean validasi per laporan PA, berdampingan dengan baris per pemeriksaan PK/Mikro |
| `LAB-DC-087` | **Isi Dokumen Hasil PA** | `ADAPTER/VIEW` | Laboratorium | `EXTENSION` (`LAB-DC-072`) | Isian laporan menurut urutan formulir kategori PA, nomor laporan PA, pemvalidasi, dan perilis — bahan templat PDF PA |

### A11.5 Model aggregate

`AGG-LAB-01` (Pesanan Laboratorium) **tidak bertambah entity**: laporan PA sudah anggotanya (A4). Yang bertambah adalah
**invariant lintas anggota** `INV-87` — laporan dan pemeriksaan pesanan yang sama berubah dalam satu transaksi. Ini
menambah beban `ARCH-GAP-LAB-06` (aggregate membesar) tanpa pertentangan baru.

`AGG-LAB-04` (Dokumen Hasil untuk Pasien) **tidak berubah bentuk**; ia kini juga melayani order PA (`LAB-DEC-323`).

### A11.6 Model relasi

Nol relasi baru. Dokumen rekam medis `PathologyAnatomyResult` menunjuk laporan lewat `DocumentId` = id laporan
(satu per laporan, index unik `(DocumentKind, DocumentId)` milik rekam medis).

### A11.7 Model lifecycle

| Keadaan laporan (turunan) | Syarat | Tindakan yang sah | Oleh |
|---|---|---|---|
| *Menunggu Hasil* | Belum ada laporan | Simpan | Penulis |
| *Draft* | Laporan ada, `FinalizedAt` kosong | Simpan, Final | Penulis |
| *Menunggu Validasi* | `FinalizedAt` terisi, `ValidatedAt` kosong | Buka kembali (beralasan), **Validasi** | Penulis; pemegang kode validasi PA |
| *Tervalidasi* | `ValidatedAt` terisi, `ReleasedAt` kosong | **Rilis**, ***Kembalikan*** | Pemegang kode rilis PA (bukan penulis, bukan pemvalidasi); pemegang kode validasi atau rilis PA |
| *Dirilis* | `ReleasedAt` terisi | — (koreksi milik `S6`) | — |

**Invariant baru:**

| ID | Invariant |
|---|---|
| `INV-82` | Validasi, rilis, dan *Kembalikan* hasil PA **hanya** atas laporan per pesanan; tindakan yang sama atas baris pemeriksaan PA ditolak |
| `INV-83` | Perilis laporan PA ≠ penulis **dan** ≠ pemvalidasi; **tidak ada** jalur pengecualian. Laporan tanpa penulis tercatat tidak dapat dirilis |
| `INV-84` | Pemvalidasi laporan PA boleh penulisnya sendiri; tidak ada penanda pengecualian yang dicatat bagi PA |
| `INV-85` | Laporan *Tervalidasi* tidak dapat disimpan maupun dibuka kembali; kembali *Draft* hanya lewat *Kembalikan* beralasan |
| `INV-86` | Laporan *Dirilis* terkunci: simpan, buka kembali, dan *Kembalikan* ditolak sampai `S6` |
| `INV-87` | Rilis laporan, stempel rilis setiap pemeriksaan terhitung pesanan itu, satu baris riwayat per pemeriksaan, dan satu dokumen rekam medis tersimpan **bersama atau tidak sama sekali** |
| `INV-88` | Pemeriksaan baru tidak dapat ditambahkan pada pesanan PA yang laporannya sudah dirilis (arah sementara `LAB-OPEN-058`) |

### A11.8 Tanggung jawab authorization

| Tindakan | Lapis jabatan | Lapis orang |
|---|---|---|
| Validasi laporan PA | `LabExaminationResult : Validate` | Kode validasi PA aktif (`LAB-VAL-PA`, usulan — final lewat `LAB-REQ-027`) |
| Rilis laporan PA | `LabExaminationResult : Release` | Kode rilis PA aktif (`LAB-REL-PA`, usulan) |
| *Kembalikan* laporan PA | `LabExaminationResult : Return` | Kode validasi **atau** rilis PA |

Nol aksi izin baru: lapis jabatan memakai ulang tiga aksi `S4`. Disiplin dibedakan di lapis orang — pemegang kode PK
tidak dapat memvalidasi PA, dan sebaliknya (`INV-45` per disiplin). Analis tidak memegang kode PA (`LAB-DEC-314`).

### A11.9 Model audit dan histori

Setiap tindakan menulis baris `LabTransitionHistory` berlingkup **order** (laporan) — `PathologyReport.Validate`,
`PathologyReport.Release`, `PathologyReport.Return` — ditambah, saat rilis, satu baris berlingkup pemeriksaan per
pemeriksaan yang distempel (`LabExamination.ReleaseByPathologyReport`). Baris lama tidak pernah diubah (`INV-47`). Log
audit tanpa isi laporan, tanpa catatan pengembalian, tanpa nama pasien.

### A11.10 Model integrasi

| Integrasi | Arah | Perubahan |
|---|---|---|
| `INT-08` rekam medis — pendaftaran dokumen | Lab → RM | Jenis `PathologyAnatomyResult`, satu per laporan, penanda tangan = perilis |
| Pembaca berkas rekam medis (`INT-RM-10a`) | RM ← Lab | Pembaca Lab mengaku memiliki `PathologyAnatomyResult` dan membaca laporan terrilis — mengangkat `RM-DEC-058` (`LAB-COORD-025`) |
| Kredensial Human Resource (`LAB-DC-055`) | Lab ← HR | Dua kode PA |
| Billing | — | Tidak berubah: fakta kelayakan tagih sudah terbit saat wadah layak (`S10`) |

### A11.11 Dampak billing

Nol. Rilis tidak menerbitkan fakta tagihan (sama dengan `S4`, `r34` 29.7).

### A11.12 Dampak keselamatan klinis

| Risiko | Kendali |
|---|---|
| Laporan PA keluar tanpa orang kedua | `INV-83`: rilis wajib Sp.PA lain; rilis PA butuh ≥ dua Sp.PA berkewenangan (`LAB-DEC-174` butir 5) |
| Analis menyahkan diagnosis histopatologi | Kode PA hanya pada Sp.PA (`LAB-DEC-314`); lapis orang fail-closed |
| Laporan diubah sesudah sampai ke rekam medis | `INV-86`: terkunci sampai `S6`; inilah yang mengangkat sebab `RM-DEC-058` |
| Hasil keliru sesudah rilis sebelum `S6` | Prosedur manual `LAB-DEC-315`, diperluas ke PA saat `LAB-REQ-028` dijawab `DR-LAB-003` |

### A11.13 Gap arsitektur

| ID | Gap | Akibat | Memblokir |
|---|---|---|---|
| `ARCH-GAP-LAB-27` | **Dua tempat fakta rilis PA** — laporan dan stempel pemeriksaan (`LAB-DC-085`) | Aman selama rilis tak dapat dibatalkan; **`S6` wajib mengubah keduanya bersama**. **✅ Ditutup 2026-12-16** oleh `INV-115` (A13) | Tidak |
| `ARCH-GAP-LAB-28` | **Antrean validasi berbutir campuran** — pemeriksaan (PK/Mikro) dan laporan (PA) | `examinationId` butir PA kosong; pembaca antrean wajib membaca `labOrderId` | Tidak |
| `ARCH-GAP-LAB-29` | Pemeriksaan ditambahkan sesudah laporan dirilis (`LAB-OPEN-058`) | Ditolak sementara (`INV-88`) | Tidak |

### A11.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY`** untuk `S4e`. Nol gap memblokir. Pemakaian nyata tertahan `LAB-SIGN-002`, `LAB-REQ-027`,
`LAB-REQ-028`; pengangkatan `RM-DEC-058` tercatat `LAB-COORD-025`.

### A11.15 Handoff

Diturunkan ke `02-backend-architecture.md` bagian 36, `03-frontend-architecture.md` bagian `S4e`, `04-prd-to-mvp.md`
bagian 36, dan kontrak `LAB-API-v1` `r52`, `LAB-STATE-v1`, `LAB-VAL-v1` (`VAL-181`..`VAL-188`), `LAB-PERM-v1`
revision 21, `LAB-INT-v1`.

---

## A12. Revision 15 — Slice `S5` nilai kritis dan pelaporannya (2026-12-10)

### A12.1 Identitas dan gerbang masuk

| Field | Value |
|---|---|
| Scope | **`S5`** — penanda kritis per disiplin, kejadian kritis yang dibuka saat rilis, pemberitahuan, laporan baca ulang dan catatan tambahannya, eskalasi, daftar pantau, setelan batas waktu dan penerima eskalasi, pengajuan nilai keselamatan berpenyetuju dan bertanggal berlaku, penjaga penyelesaian order |
| Masukan | decisions **rev 156**: amendment pass putaran 41 (`LAB-DEC-326`..`333`, BR-161, `AC-402`..`411`) dan closure pass putaran 42 (`LAB-DEC-334`..`338`, amandemen BR-161, `AC-412`..`416`); keputusan pengikat `LAB-DEC-004`, `103`, `136`, `137`, `151`, `175`, `176`, `177`, `183`; `LAB-RCG-001` rev 12 bagian 0G.8 (`S5` `READY_FOR_DOMAIN_DESIGN`) |
| Bukti keadaan saat ini | `01-existing-capability-map.md` **revision 13** (`CAP-P41-01`..`25`), BE `b1bc9449` / FE `ca4d2335e` beserta working tree `S4e` |
| Dibangun di atas | A2/G.3 (batas nilai dan pengajuan batas kritis, `INV-13`), A3/A4 (hasil Mikrobiologi dan laporan PA), A5/A6/A11 (validasi dan rilis tiga disiplin), A10 (dokumen hasil untuk pasien) |
| Baseline rujukan | **Tidak dipakai.** `indonesia-hospital-domain-reference` tidak dipanggil |
| Kesiapan | **`DOMAIN_ARCHITECTURE_READY`** — satu aggregate baru, nol gap memblokir. Go-live tertahan isi klinis (`LAB-OPEN-041`, `046`, `047`), `LAB-SIGN-002`, dan bagian lonceng oleh `LAB-COORD-026` |

**A12 menjawab dua catatan lama.** Katalog D menyatakan *"Nilai kritis adalah penilaian atas sebuah hasil, bukan benda
tersendiri; perancangannya menunggu `S5`"*. Pernyataan itu **tetap benar** bagi *nilai kritis*: ia menjadi **penanda**
pada hasil (`LAB-DC-088`). Yang menjadi benda tersendiri adalah **kejadiannya** — sesuatu yang terbuka, dikabarkan,
dieskalasi, lalu dituntaskan (`LAB-DC-089`). `INV-28` (*nol penilaian kritis otomatis atas Mikrobiologi dan PA*)
**digantikan sejauh Mikrobiologi** oleh `LAB-DEC-103`/`176`/`336`; bagi PA tetap benar — penandanya dipilih patolog.

**Alur bisnis dalam satu paragraf.** Analis mengisi hasil; bila hasil memenuhi aturan kritis yang **berlaku dan sudah
disetujui**, hasil langsung bertanda KRITIS dan naik ke atas Antrean Validasi. Saat hasil dirilis, **satu kejadian
kritis** dibuka dalam transaksi rilis yang sama, membawa batas waktu dari setelan disiplin yang berlaku saat itu.
Sesudah rilis tersimpan, pekerja latar mengirim pemberitahuan tanpa nilai kepada dokter pemesan dan DPJP. Petugas lab
menelepon, dokter membacakan ulang, petugas mencatat **laporan baca ulang** lima isian — kejadian tuntas. Bila batas
waktu lewat sebelum itu, pekerja latar mencatat **eskalasi** dan memberi tahu penerima tingkat berikutnya. Order tidak
dapat diselesaikan selama ada kejadian yang belum tuntas.

### A12.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti | Bukan |
|---|---|---|
| **Penanda kritis** | Penilaian bahwa satu hasil memenuhi aturan kritis disiplinnya, dihitung saat hasil **disimpan** dan dibekukan saat **rilis** | Kejadian kritis — penanda boleh ada tanpa kejadian (hasil belum dirilis) |
| **Kejadian kritis** | Kewajiban mengabarkan satu hasil kritis yang sudah dirilis, dari saat rilis sampai laporan baca ulang tercatat | Status pemeriksaan — pemeriksaan tetap *Dirilis* (`LAB-DEC-080`) |
| **Laporan baca ulang** | Catatan lima isian `LAB-DEC-004`: pelapor, penerima, waktu, sarana, bukti baca ulang. Satu-satunya yang menuntaskan kejadian (`LAB-DEC-177`) | Tanda *dibaca* di lonceng, balasan WhatsApp — keduanya hanya bukti komunikasi |
| **Catatan tambahan** | Perbaikan atas laporan baca ulang yang salah isi; ditambahkan, tidak menimpa | Koreksi hasil (`S6`) |
| **Percobaan pemberitahuan** | Satu upaya mengabarkan kejadian kepada satu penerima lewat satu saluran, beserta hasilnya | Pelaporan — percobaan tidak menuntaskan apa pun |
| **Eskalasi** | Catatan bahwa batas waktu satu tingkat terlewati tanpa laporan baca ulang, beserta penerima tingkat itu | Teguran, sanksi — eskalasi hanya memperluas lingkar orang yang dikabari |
| **Setelan batas waktu pelaporan kritis** (*Critical Notification SLA*) | Per disiplin: urutan tingkat, masing-masing berisi menit batas waktu dan penerima (jabatan atau pengguna) | Batas waktu cito (`S7`) — itu jarak permintaan ke rilis, bukan rilis ke pelaporan |
| **Nilai keselamatan** | Batas kritis PK, aturan kritis Mikrobiologi, kondisi kritis PA, dan setelan batas waktu — nilai yang bila dilonggarkan membahayakan pasien | Batas normal (`LAB-DEC-023`) — bebas diubah |
| **Berlaku mulai** | Tanggal-jam sebuah nilai keselamatan yang disetujui mulai dipakai | Waktu persetujuan — boleh sama, boleh lebih lambat, tidak boleh lebih awal |
| **Dokter pemesan** | Dokter pemberi instruksi → penginput yang akunnya dokter → dokter kunjungan → dokter perujuk (`LAB-DEC-338`) | *Dokter Pengirim* pada cetakan — dibiarkan apa adanya |
| **Daftar pantau kritis** | Daftar kejadian yang belum tuntas per disiplin | Antrean Validasi — itu daftar hasil yang belum dirilis |

### A12.3 Peta bounded context — perubahan

Nol context baru di Laboratorium. Dua hubungan baru, dua hubungan baca diperluas.

| Hulu | Hilir | Hubungan | Untuk | Catatan |
|---|---|---|---|---|
| `BC-HR` — pusat pemberitahuan (`HrdNotification`) | `BC-LAB` | **Customer–supplier, baru** (`INT-12`) | Mengirim pemberitahuan per dokter/pengguna; membaca balik tanda *dibaca* | `BC-HR` pemilik kotak pemberitahuan dan lonceng; izin pakai dan celah pembacaan `LAB-COORD-026` (`LAB-DEC-337`) |
| **Rawat Inap** (modul `rawat-inap`, `InpEpisode`/`InpDoctorAssignment`) | `BC-LAB` | **Baca, conformist, baru** (`INT-13`) | DPJP aktif episode pesanan | Aturan baca disalin dari `InpAdmissionSourceReader`; Lab tidak menulis |
| `BC-REG` | `BC-LAB` | Baca, diperluas | Status kunjungan dan dokter kunjungan/perujuk | Arti *episode aktif* `LAB-OPEN-060` |
| `BC-HR` — tenaga kerja | `BC-LAB` | Baca, diperluas | Dokter → akun (`WorkforceProfileId`); pemegang jabatan (departemen + jabatan) untuk penerima eskalasi | Sudah dipakai `LabConfirmingDoctorResolver` |
| `BC-PLAT` | `BC-LAB` | Hilir — sumber daya izin baru | Pelaporan kritis dan setelan | Pola atribut kewenangan |

### A12.4 Katalog konsep domain

| ID | Konsep | Jenis | Pemilik | Status | Isi |
|---|---|---|---|---|---|
| `LAB-DC-088` | **Penanda Kritis Hasil** | `VALUE_OBJECT` tersimpan pada hasil | `BC-LAB` | `EXTENSION` | Kritis ya/tidak, sumber penilaian (batas PK, aturan MB beserta isolatnya, tingkat temuan PA + kondisi), saat dinilai. Disimpan saat hasil disimpan agar antrean dapat mengurutkan (`CAP-P41-10`); dibekukan saat rilis (`INV-101`) |
| `LAB-DC-089` | **Kejadian Kritis** | `ENTITY`, akar `AGG-LAB-05` | `BC-LAB` | `NEW` | Identitas sendiri. Sumber (pemeriksaan PK/MB atau laporan PA), pesanan, pasien, disiplin, saat dibuka (= rilis), ringkasan nilai/temuan kritis yang dibekukan, **salinan tingkat batas waktu** dari setelan yang berlaku saat rilis, penerima utama yang ditetapkan saat dibuka |
| `LAB-DC-090` | **Percobaan Pemberitahuan** | `ENTITY` anggota `AGG-LAB-05` | `BC-LAB` | `NEW` | Penerima (jenis: dokter pemesan / DPJP / tingkat eskalasi *n* / tujuan WhatsApp manual), saluran (*kotak pemberitahuan* / *WhatsApp manual*), waktu, hasil (*terkirim*, *tidak terkirim — tanpa akun*, *gagal*), jumlah coba, rujukan pemberitahuan HR untuk membaca tanda *dibaca* |
| `LAB-DC-091` | **Laporan Baca Ulang** | `ENTITY` anggota `AGG-LAB-05` | `BC-LAB` | `NEW` | Pelapor (akun login), penerima (dokter/tenaga kesehatan terpilih **atau** nama + peran ketikan), waktu pelaporan, sarana (*Telepon*/*Langsung*/*Lainnya* + keterangan), centang baca ulang, teks yang dibacakan, saat dicatat. Paling banyak satu per kejadian; tidak dapat diubah |
| `LAB-DC-092` | **Catatan Tambahan Laporan** | `ENTITY` anggota `AGG-LAB-05` | `BC-LAB` | `NEW` | Isi, alasan, pelaku, waktu. Hanya ditambahkan |
| `LAB-DC-093` | **Eskalasi** | `ENTITY` anggota `AGG-LAB-05` | `BC-LAB` | `NEW` | Tingkat, batas waktu yang terlewati, saat dicatat, penerima tingkat itu yang terurai saat dicatat (pengguna pemegang jabatan pada saat itu) |
| `LAB-DC-094` | **Setelan Batas Waktu Pelaporan Kritis** | `REFERENCE_DATA` berversi per disiplin | `BC-LAB` | `NEW` (`CAP-P41-22`) | Versi berisi tingkat 1..*n*: menit dari tingkat sebelumnya (tingkat 1 dari rilis) dan penerima (pasangan departemen + jabatan, atau pengguna). Setiap versi bertanggal *berlaku mulai*; versi berlaku = yang terbaru yang sudah berlaku |
| `LAB-DC-095` | **Pengajuan Perubahan Nilai Keselamatan** | `ENTITY` (pola) | `BC-LAB` | `EXTENSION` dari `LAB-DC-012` | Pola usul–setujui–tolak–tarik `LAB-DC-012` diperluas: (1) membawa **berlaku mulai** (`LAB-DEC-335`); (2) dipakai juga oleh setelan batas waktu, aturan kritis MB, dan kondisi kritis PA (`LAB-DEC-327`). Apakah satu tabel bersama atau satu per sasaran adalah keputusan `design-business-module` — **makna bisnisnya satu** |
| `LAB-DC-096` | **Kondisi Kritis PA** | `REFERENCE_DATA` | `BC-LAB` | `NEW` (`CAP-P41-09`) | Daftar kondisi yang dipilih patolog bila tingkat temuan = Kritis. Berpengajuan. Isi `LAB-OPEN-046` |
| `LAB-DC-097` | **Keadaan Persetujuan Batas Kritis** | `VALUE_OBJECT` pada batas nilai | `BC-LAB` | `EXTENSION` (`CAP-P41-03`) | *Belum disetujui* / *disetujui* / *terjadwal* (disetujui, belum berlaku). Batas kritis tersimpan sebelum `S5` bermula *belum disetujui* (`LAB-DEC-334`) |
| `LAB-DC-098` | **Penentu Penerima Utama** | `ADAPTER/VIEW` | `BC-LAB` | `NEW` | Dokter pemesan menurut urutan `LAB-DEC-338` (`CAP-P41-17`) dan DPJP episode aktif (`CAP-P41-18`), diurai ke akun lewat `WorkforceProfileId` (`CAP-P41-16`) |
| `LAB-DC-099` | **Daftar Pantau Kritis** | `ADAPTER/VIEW` | `BC-LAB` | `NEW` | Kejadian belum tuntas per disiplin: menit sejak rilis, tingkat eskalasi terakhir, *lewat batas waktu*, *batas waktu belum disetel*. Bentuknya meniru daftar cito lewat batas (`CAP-P41-23`) |

**Yang sengaja bukan konsep tersimpan.** *Lewat batas waktu* (turunan dari waktu dan salinan tingkat), *keadaan
kejadian* (turunan, A12.7), *penerima eskalasi terhitung* sebelum eskalasi dicatat, dan *dokter pemesan* (dihitung saat
kejadian dibuka lalu dicatat pada percobaan, tidak disimpan sebagai kolom kejadian tersendiri).

### A12.5 Model aggregate

**`AGG-LAB-05` Kejadian Kritis — baru.**

| Aspek | Isi |
|---|---|
| Akar | `LAB-DC-089` Kejadian Kritis |
| Anggota | `LAB-DC-090` Percobaan Pemberitahuan, `LAB-DC-091` Laporan Baca Ulang, `LAB-DC-092` Catatan Tambahan, `LAB-DC-093` Eskalasi |
| Alasan batas | Tiga invariant hanya dapat dijaga bersama: *tuntas hanya oleh laporan lengkap*, *eskalasi satu per tingkat dan berhenti saat tuntas*, *catatan lama tidak pernah berubah*. Pekerja latar (eskalasi) dan petugas (laporan) dapat bertindak pada detik yang sama — keduanya harus bertemu pada satu kunci |
| Rujukan keluar | Pesanan dan pemeriksaan/laporan (`AGG-LAB-01`) **lewat identitas**, bukan anggota — kejadian tidak boleh membesarkan `AGG-LAB-01` yang sudah berat (`ARCH-GAP-LAB-06`) |
| Konkurensi | Laporan baca ulang dan eskalasi mengunci akar kejadian yang sama; yang kalah membaca ulang lalu mematuhi `INV-92`/`INV-94` |
| Idempotensi | Kejadian unik per sumber (`INV-89`); eskalasi unik per (kejadian, tingkat) (`INV-94`); pemberitahuan HR berkunci anti-duplikat per (kejadian, penerima, tingkat) (`INV-96`) |

**`AGG-LAB-01` Pesanan Laboratorium — diperluas tanpa anggota baru.** Penanda kritis (`LAB-DC-088`) melekat pada hasil
pemeriksaan dan laporan PA yang sudah anggotanya. Penjaga penyelesaian order (`INV-95`) **membaca** `AGG-LAB-05` lewat
identitas pesanan — pembacaan lintas aggregate di saat tindakan, bukan keanggotaan.

**Batas nilai (`LAB-DC-006`), pengajuan (`LAB-DC-012`), dan riwayatnya (`LAB-DC-013`) — diperluas** dengan `LAB-DC-097` dan *berlaku mulai*.

### A12.6 Model relasi

| Dari | Ke | Kardinalitas | Catatan |
|---|---|---|---|
| Kejadian Kritis | Pemeriksaan PK/MB terrilis | 0..1 kejadian per pemeriksaan | Sumber PK/MB |
| Kejadian Kritis | Laporan PA terrilis | 0..1 kejadian per laporan | Sumber PA — satu laporan per pesanan (`LAB-DEC-085`), maka satu kejadian PA per pesanan |
| Kejadian Kritis | Pesanan | *n* per pesanan | Pesanan dengan Kalium dan Natrium kritis punya dua kejadian |
| Kejadian Kritis | Percobaan / Eskalasi / Catatan Tambahan | 1 : 0..*n* | — |
| Kejadian Kritis | Laporan Baca Ulang | 1 : 0..1 | `INV-93` |
| Setelan Batas Waktu (versi) | Disiplin | *n* versi per disiplin, satu berlaku pada satu saat | `LAB-DC-094` |
| Kondisi Kritis PA | Laporan PA | 0..*n* kondisi terpilih per laporan bertingkat Kritis | `LAB-DC-096` |
| Penerima laporan | Dokter/tenaga kesehatan | 0..1 rujukan **atau** teks nama + peran | Tidak membuat data induk orang baru |

### A12.7 Model lifecycle

**Penanda kritis** (pada hasil): *dinilai ulang* setiap kali hasil disimpan selama belum dirilis → **dibekukan** saat
rilis. *Kembalikan ke analis* membuka penilaian ulang lagi; rilis berikutnya membekukan nilai yang baru.

**Kejadian kritis** — keadaan **diturunkan dari fakta**, mengikuti pola laporan PA (`INV-36`), bukan kolom status:

| Keadaan (turunan) | Syarat | Tindakan yang sah | Oleh |
|---|---|---|---|
| *Terbuka* | Ada kejadian; belum ada laporan baca ulang; belum ada eskalasi | Catat laporan baca ulang; catat percobaan WhatsApp manual | Pemegang izin pelaporan kritis |
| *Terbuka — lewat batas waktu* | Seperti di atas, dan batas waktu tingkat berjalan sudah lewat | Sama; pekerja latar mencatat eskalasi pada putaran berikutnya | Petugas; pekerja latar |
| *Tereskalasi tingkat n* | Ada eskalasi; belum ada laporan baca ulang | Catat laporan baca ulang; eskalasi tingkat *n+1* bila batas waktunya lewat | Petugas; pekerja latar |
| *Tuntas* | Laporan baca ulang tercatat | Tambah catatan tambahan | Pemegang izin pelaporan kritis |
| *Tanpa batas waktu* | Saat rilis tidak ada setelan yang berlaku bagi disiplin itu | Catat laporan baca ulang; **nol** eskalasi | Petugas |
| *(kelak) Ditutup — dikoreksi* | Hasil sumber dikoreksi lewat `S6` | — | `S6`, **di luar `S5`** (RCG 0G.8 dimensi 05) |

**Nilai keselamatan (pengajuan):** *Diajukan* → *Disetujui* (berlaku mulai ≥ saat disetujui) → *berlaku* ketika jamnya
tiba; atau *Ditolak*/*Ditarik*. Sama dengan G.3 ditambah satu keadaan turunan *terjadwal*.

**Invariant baru:**

| ID | Invariant |
|---|---|
| `INV-89` | Satu hasil kritis yang dirilis membuka **tepat satu** kejadian: PK/MB per pemeriksaan, PA per laporan. Kejadian, stempel rilis, riwayat, dan dokumen rekam medis tersimpan **bersama atau tidak sama sekali** |
| `INV-90` | Tidak ada kejadian sebelum rilis; penanda saja tidak membuka kejadian dan tidak menjalankan jam |
| `INV-91` | Tingkat batas waktu kejadian adalah **salinan** setelan yang berlaku saat rilis; perubahan setelan sesudahnya tidak mengubah kejadian yang sudah terbuka. Tanpa setelan berlaku → kejadian *tanpa batas waktu* dan nol eskalasi |
| `INV-92` | Kejadian tuntas **hanya** oleh laporan baca ulang lengkap — lima isian, centang baca ulang dan teks yang dibacakan terisi, pelapor = akun yang login dan memegang izin pelaporan. Tanda *dibaca* dan balasan WhatsApp tidak menuntaskan |
| `INV-93` | Paling banyak **satu** laporan baca ulang per kejadian. Laporan, percobaan, dan eskalasi tidak pernah diubah atau dihapus; perbaikan hanya lewat catatan tambahan, yang tidak membuka ulang kejadian |
| `INV-94` | Eskalasi paling banyak satu per (kejadian, tingkat); tingkat *n+1* hanya sesudah tingkat *n* tercatat dan batas waktunya lewat; tidak ada eskalasi sesudah kejadian tuntas |
| `INV-95` | Pesanan tidak dapat diselesaikan selama memiliki kejadian yang belum tuntas |
| `INV-96` | Pemberitahuan dikirim **sesudah** rilis tersimpan, tidak di dalam transaksinya; kegagalan kirim tidak membatalkan rilis maupun kejadian, dicatat sebagai percobaan *gagal*, dan dicoba ulang. Satu (kejadian, penerima, tingkat) menghasilkan paling banyak satu pemberitahuan |
| `INV-97` | Isi pemberitahuan dan teks WhatsApp **tanpa** nilai, nama pemeriksaan, maupun diagnosis (`LAB-DEC-137`) |
| `INV-98` | Penanda PK hanya dari batas kritis yang **disetujui dan sudah berlaku saat hasil disimpan**; batas *belum disetujui* atau *terjadwal* tidak memicu |
| `INV-99` | Setiap pengajuan nilai keselamatan: pengusul ≠ penyetuju; berlaku mulai ≥ saat disetujui; nilai tidak dipakai sebelum berlaku mulai |
| `INV-100` | Penanda Mikrobiologi: aturan *hanya kuman* (antibiotik dan interpretasi kosong) menilai **isolat**; aturan lain menilai baris kepekaan; aturan yang dipakai = yang berlaku saat hasil disimpan |
| `INV-101` | Penanda yang dibekukan saat rilis tidak berubah oleh perubahan batas, aturan, atau kondisi sesudahnya |

`INV-28` **digantikan sejauh Mikrobiologi** oleh `INV-100`. `INV-13` tetap; `INV-98`/`INV-99` menajamkannya.

### A12.8 Tanggung jawab authorization

| Tindakan | Lapis jabatan | Lapis orang |
|---|---|---|
| Melihat penanda kritis pada hasil dan antrean | Izin baca hasil/antrean yang sudah ada | — |
| Membaca daftar pantau dan kejadian | **Baca kejadian kritis** — sumber daya izin baru | — |
| Mencatat laporan baca ulang, catatan tambahan, percobaan WhatsApp manual | **Lapor kejadian kritis** — aksi baru; jabatan Analis dan Dokter Lab (`LAB-DEC-332`) | Pelapor = akun yang login; tidak dapat diisi atas nama orang lain |
| Mengajukan nilai keselamatan | Izin ubah data induk yang bersangkutan (pola `LabValueBound : Update`) | — |
| Menyetujui/menolak nilai keselamatan | **Satu** aksi penyetuju bagi keempat sasaran — Kepala Instalasi atau delegasi resminya (`LAB-DEC-175`, `327`); pemakaian ulang `LabCriticalBound : Approve` atau aksi baru adalah pilihan kontrak | Pengusul ≠ penyetuju (`INV-99`) |
| Menerima pemberitahuan | **Tidak butuh** izin Laboratorium | Membacanya butuh `HrdNotification : ViewOwn` milik `BC-HR` (`LAB-COORD-026`) |
| Pekerja latar (eskalasi, kirim ulang) | Pelaku sistem, bukan pengguna | — |

**Catatan data uji.** `LabCriticalBound : Read/Approve` dipegang nol jabatan di devYoga (`CAP-P41-24`) — pemberian izin
adalah langkah data uji, bukan arsitektur.

### A12.9 Model audit dan histori

Kejadian dan seluruh anggotanya **adalah** riwayatnya sendiri: hanya ditambahkan, tidak pernah diubah (`INV-93`).
Rilis yang membuka kejadian tetap menulis `LabTransitionHistory` seperti sekarang; pembukaan kejadian tidak menulis baris
riwayat order tersendiri. Pengajuan nilai keselamatan menulis riwayat batas/aturan/setelan dengan **berlaku mulai**
sebagai waktu efektif — pembaca *batas saat hasil disimpan* (`CAP-P41-02`) wajib memakai waktu efektif itu, bukan waktu
persetujuan. Log audit (`LoggerService`) menyebut jenis tindakan, identitas kejadian, dan pelaku — **tanpa** nilai,
nama pasien, maupun isi laporan baca ulang.

### A12.10 Model integrasi

**`INT-12` — Laboratorium ke pusat pemberitahuan Human Resource (baru).**

| Aspek | Isi |
|---|---|
| Produsen / konsumen | `BC-LAB` → `BC-HR` |
| Tujuan bisnis | Mengabarkan bahwa ada hasil kritis bagi pasien penerima, dan siapa yang tereskalasi |
| Sumber kebenaran | `BC-LAB` atas kejadian dan percobaan; `BC-HR` atas kotak pemberitahuan dan tanda *dibaca* |
| Pemicu | Kejadian dibuka (penerima utama); eskalasi dicatat (penerima tingkat) |
| Isi | Judul dan isi tanpa data klinis (`INV-97`), prioritas tinggi, tautan, modul sumber Laboratorium, rujukan kejadian, kunci anti-duplikat |
| Cara kirim | Pekerja latar Lab di cakupan sendiri, sesudah rilis tersimpan; per dokter lewat tenaga kerja, per pengguna untuk penerima jabatan yang sudah diurai (`CAP-P41-14`) |
| Perilaku saat gagal | Percobaan *gagal*, dicoba ulang pada putaran berikutnya; nol akun → *tidak terkirim — tanpa akun*, tidak dicoba ulang |
| Arah balik | Lab **membaca** tanda *dibaca* pemberitahuannya sebagai bukti komunikasi — baca-saja, conformist |
| Kesepakatan | `LAB-COORD-026` (diperluas `LAB-DEC-337`) |

**`INT-13` — Laboratorium membaca DPJP Rawat Inap (baru).** Baca-saja: penugasan berperan DPJP, belum berakhir, tidak
terhapus, urutan terbaru, pada episode yang masih berjalan. Arti *aktif* bagi kunjungan non-rawat inap mengikuti
`LAB-OPEN-060`.

**Integrasi yang tidak berubah:** `INT-01` Billing (nol fakta baru), `INT-08` rekam medis (dokumen hasil tetap satu;
kejadian kritis **tidak** didaftarkan sebagai dokumen klinis), `S17-1` (penyerahan ke pasien tertahan lewat `INV-95`
karena gerbangnya menuntut order *Selesai*).

**WhatsApp manual berbantu** bukan integrasi: tautan dibuka di perangkat petugas, lalu petugas mencatat hasilnya sebagai
percobaan (`LAB-DEC-183`, pola `S17-1`).

### A12.11 Dampak billing

Nol. Kejadian, pemberitahuan, dan eskalasi tidak menerbitkan fakta tagihan. `INV-95` menahan penyelesaian order, bukan
tagihan — kelayakan tagih sudah terbit saat wadah layak (`S10`).

### A12.12 Dampak keselamatan klinis

| Risiko | Kendali |
|---|---|
| Hasil kritis antre di belakang hasil biasa sebelum rilis | Penanda sejak hasil diisi + urutan antrean (`LAB-DEC-331`) |
| Hasil kritis dirilis tanpa dikabarkan | `INV-89` kejadian dibuka bersama rilis; `INV-95` order tertahan; daftar pantau |
| Dokter tidak membuka aplikasi | Pelaporan lisan tetap wajib; eskalasi berjalan menurut jam; lonceng hanya pengantar |
| Lonceng tidak terbaca sampai `LAB-COORD-026` | Bagian lonceng tidak di-go-live-kan; telepon, WhatsApp manual, daftar pantau, dan eskalasi tetap berjalan (`LAB-DEC-337`) |
| Satu orang melonggarkan batas/aturan/batas waktu | `INV-99` pengusul ≠ penyetuju; berlaku mulai tidak boleh mundur |
| Batas kritis lama tanpa pemeriksa kedua | `LAB-DEC-334`: tidak memicu sampai disetujui; selama itu buku manual `LAB-DEC-316` |
| Isi klinis kosong (aturan MB, kondisi PA, angka batas waktu) | Penahan go-live `LAB-OPEN-041`, `046`, `047`; *tanpa batas waktu* tampil jujur di daftar pantau (`AC-411`) |
| Data klinis bocor lewat WhatsApp/lonceng | `INV-97` |
| Laporan diubah sesudah kejadian untuk menutupi keterlambatan | `INV-93` hanya catatan tambahan |
| Penerima di luar sistem (perujuk luar, perawat ruangan) | Penerima ketikan nama + peran (`LAB-DEC-332`) — menjawab catatan *dokter perujuk luar* BR-124 |

### A12.13 Gap arsitektur

| ID | Gap | Akibat / usulan | Memblokir |
|---|---|---|---|
| `ARCH-GAP-LAB-30` | **Lonceng tidak terbaca** — izin baca nol jabatan, lonceng FE tanpa sumber data (`CAP-P41-15`) | `LAB-COORD-026`; go-live bagian lonceng menunggu | Tidak (desain); go-live lonceng |
| `ARCH-GAP-LAB-31` | **Beberapa kejadian dalam satu pesanan** — Kalium dan Natrium kritis pada rilis yang sama menjadi dua kejadian | **Usulan** (`PROPOSED`): (1) pemberitahuan dikelompokkan per (pesanan, penerima, saat rilis) — satu lonceng untuk dua kejadian; (2) satu kali pencatatan boleh menuntaskan beberapa kejadian pesanan yang sama kepada penerima yang sama, tetap **satu laporan per kejadian** dengan isi yang sama. Dikonfirmasi pemilik modul saat persetujuan kontrak | Tidak |
| `ARCH-GAP-LAB-32` | **Tujuan tautan pemberitahuan** bagi dokter yang tidak memegang izin layar Lab | **Usulan:** tautan ke tampilan hasil pasien yang sudah dapat dibuka dokter (berkas rekam medis/hasil pasien), bukan layar kerja Lab. Dikunci di kontrak | Tidak |
| `ARCH-GAP-LAB-33` | **Arti *episode aktif*** bagi kunjungan non-rawat inap (`LAB-OPEN-060`) | Arah sementara dipakai desain | Tidak (kontrak) |
| `ARCH-GAP-LAB-34` | **Riwayat batas tanpa waktu efektif** — riwayat hari ini bertanggal saat perubahan, bukan *berlaku mulai*; batas lama perlu ditandai *belum disetujui* | Perluasan riwayat + penanda awal pada data yang ada (pekerjaan data saat migrasi, butuh izin terpisah) | Tidak |
| `ARCH-GAP-LAB-35` | **Hasil kritis keliru sebelum `S6`** — kejadian tetap menuntut laporan baca ulang walau nilainya ternyata salah | Sesuai: dokter tetap harus tahu; perbaikannya prosedur manual `LAB-DEC-315`. `S6` kelak menutup kejadian bertanda *dikoreksi*. **✅ Ditutup 2026-12-16** oleh `INV-110` (A13): kejadian belum dilaporkan ditutup *digantikan koreksi* | Tidak |
| `ARCH-GAP-LAB-36` | **Rilis bertahap Mikrobiologi (`S4d-2`)** belum ada | Bila kelak ada rilis *Sementara*, kejadian dibuka pada rilis pertama yang kritis (`INV-89` per pemeriksaan); diputus bersama `DEC-LAB-031`/`032` | Tidak |

### A12.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY`** untuk `S5`. Satu aggregate baru (`AGG-LAB-05`), dua belas konsep (`LAB-DC-088`..`099`),
tiga belas invariant (`INV-89`..`INV-101`), dua integrasi baru (`INT-12`, `INT-13`), nol gap memblokir. Yang tertahan
adalah **go-live**: isi klinis `LAB-OPEN-041`/`046`/`047`, konfirmasi `LAB-SIGN-002` (termasuk `LAB-DEC-336` oleh
`DR-LAB-002`), dan bagian lonceng `LAB-COORD-026`.

### A12.15 Handoff

| Untuk `design-business-module` | Isi |
|---|---|
| Wajib diturunkan | `AGG-LAB-05` beserta `INV-89`..`INV-101`; perluasan `AGG-LAB-01` (penanda, penjaga order); `LAB-DC-094`..`097`; `INT-12`, `INT-13`; amandemen BR-161 putaran 42 |
| Wajib dipakai ulang | Mesin penanda rujukan dan riwayat batas (`CAP-P41-02`); `LabCriticalBoundApprovalService` sebagai pola pengajuan (`VAL-31`..`35`); `LabMicrobiologyCriticalRuleService`; kedua titik rilis (`CAP-P41-11`); `ReadCompletionBlockersAsync`; `IHrdNotificationService` (bukan gerbang bawaan); `LabConfirmingDoctorResolver`; pola WhatsApp `S17-1`; pola pekerja transfusi dengan bendera `runBackgroundJobs`; tombol v1 *Konfirmasi DPJP* sebagai pintu *Lapor Kritis* |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-31`, `ARCH-GAP-LAB-32`; bentuk tabel pengajuan bersama vs per sasaran |
| Dikunci di kontrak | `LAB-OPEN-060`; pilihan aksi penyetuju (pakai ulang vs baru); nama sumber daya izin |
| Yang **tidak boleh** muncul | Status *Kritis* pada pemeriksaan atau order; kotak pemberitahuan milik Lab; pengiriman pemberitahuan di dalam transaksi rilis; WhatsApp otomatis; penyuntingan atau penghapusan laporan baca ulang; batas kritis yang berlaku tanpa persetujuan; jadwal jaga HR sebagai penerima eskalasi |

## A13. Revision 16 — Slice `S6-1` koreksi ganti nilai sesudah rilis (2026-12-16)

### A13.1 Identitas dan gerbang masuk

| Field | Value |
|---|---|
| Scope | **`S6-1`** — koreksi **ganti nilai** atas hasil yang sudah dirilis, bagi ketiga disiplin (PK dan Mikrobiologi per pemeriksaan, PA per laporan): pengajuan, persetujuan, penolakan, penarikan; versi hasil bernomor; penilaian ulang kritis; penahanan penyerahan dan penyelesaian; pemberitahuan; dokumen pasien versi berikutnya; tampilan rekam medis; aktivasi per disiplin; data koreksi untuk laporan kelak |
| Bukan scope | Tarik hasil karena salah pasien (`S6-2`, `DEC-LAB-034`); desain penuh `S4d-2`; laporan jumlah koreksi (`LAB-DEC-348`); aturan internal Rekam Medis; tagihan |
| Masukan | decisions **rev 159**: amendment pass putaran 43 (`LAB-DEC-340`..`348`, BR-162, `AC-417`..`425`) dan closure pass putaran 44 (`LAB-DEC-349`..`353`, amandemen BR-162, `AC-426`..`430`); keputusan pengikat `LAB-DEC-007`, `080`, `082`, `138`, `171`, `178` (diamandemen `346`), `179`, `180`, `298`, `315`, `338`; `LAB-DEC-020` **`superseded`** oleh `LAB-DEC-349`; `LAB-RCG-001` rev 12 bagian 0G.9 (`S6-1` `READY_FOR_DOMAIN_DESIGN`) |
| Bukti keadaan saat ini | `01-existing-capability-map.md` **revision 14** (`CAP-P43-01`..`28`), BE `120cceed` / FE `e822eaef3`; kontrak `LAB-STATE-v1` `r15` bagian 15 dan 17.2 yang sudah memesan tempat bagi `S6` |
| Dibangun di atas | A5/A6/A11 (validasi dan rilis tiga disiplin, `INV-49`, `INV-53`, `INV-86`), A10 (dokumen pasien berversi, `INV-72`), A12 (kejadian kritis, `INV-89`..`INV-101`) |
| Baseline rujukan | **Tidak dipakai.** `indonesia-hospital-domain-reference` tidak dipanggil |
| Kesiapan | **`DOMAIN_ARCHITECTURE_READY`** — satu aggregate baru, nol gap memblokir desain. Go-live tertahan `RM-DEC` (`LAB-COORD-027`, `RM-DEC-057`), `LAB-SIGN-002` bagi PK/MB, isi `LAB-OPEN-061`, dan bagian lonceng `LAB-COORD-026` |

**A13 mengisi tempat yang sudah dipesan.** `INV-49` (*hasil dirilis tidak berubah kecuali lewat koreksi `S6`*), `INV-53`
(isolat dan antibiogram), `INV-72` (*versi dokumen n+1 lahir hanya dari koreksi `S6`*), `INV-86` (laporan PA terkunci
*sampai `S6`*), keadaan *Ditutup — dikoreksi* pada A12.7, serta `ARCH-GAP-LAB-12`, `27`, dan `35` — seluruhnya menunggu
slice ini. A13 tidak melonggarkan satu pun penjaga yang ada: jalur koreksi berdiri **di samping** penjaga, bukan
menembusnya (`CAP-P43-08`).

**Alur bisnis dalam satu paragraf.** Pemegang kode **validasi** disiplin menemukan hasil terrilis yang keliru dan
mengajukan **koreksi**: nilai baru lengkap, alasan dari daftar terkendali. Sejak itu hasil lama tetap berlaku dan
terlihat bertanda *sedang diajukan koreksi*, tetapi dokumen seluruh order tidak dapat dicetak, diunduh, atau dikirim,
dan order yang belum Selesai tidak dapat diselesaikan. Pemegang kode **rilis** disiplin menyetujui — orang lain, kecuali
PK/Mikrobiologi yang boleh merangkap beralasan sesudah `LAB-SIGN-002`. Saat disetujui, **versi hasil** baru berlaku dan
versi lama *digantikan* tetapi tetap terbaca; versi baru dinilai ulang terhadap aturan kritis yang berlaku saat itu —
bila kritis, kejadian kritis baru dibuka; kejadian lama yang belum dilaporkan ditutup *digantikan koreksi*. Sesudah
tersimpan, dokter pemesan dan DPJP menerima lonceng, dokumen pasien versi berikutnya terbit bila order sudah Selesai,
dan berkas rekam medis menampilkan versi berlaku bertanda *pernah diralat*. Pengajuan yang ditolak atau ditarik
melepas seluruh penahanan tanpa mengubah apa pun.

### A13.2 Ubiquitous language — istilah yang ditambahkan

| Istilah | Arti | Bukan |
|---|---|---|
| **Koreksi ganti nilai** | Mengganti angka atau temuan pada hasil yang **sudah dirilis** lewat pengajuan berpenyetuju; hasil lama tidak dihapus | *Kembalikan ke analis* (`LAB-DEC-138`) — itu sebelum rilis; *Tarik hasil* (`S6-2`) — itu salah pasien; tahap *Definitif* (`LAB-DEC-171`) — itu kelanjutan, bukan perbaikan; *Koreksi Informasi Specimen* — itu data sampel |
| **Pengajuan koreksi** | Satu permintaan mengganti hasil satu pemeriksaan (PK/MB) atau satu laporan (PA), dari diajukan sampai disetujui, ditolak, atau ditarik | Versi hasil — pengajuan yang ditolak tidak pernah menjadi versi |
| **Versi hasil** | Satu isi hasil yang pernah **berlaku** bagi satu pemeriksaan atau laporan, bernomor urut. Versi 1 = isi saat rilis pertama | **Versi dokumen** (`S17-1`, `LAB-DC` A10) — itu bekuan PDF **per order**; satu koreksi hasil melahirkan satu versi hasil dan, bila order Selesai, satu versi dokumen |
| **Versi berlaku** | Versi hasil yang dibaca layar, dokumen pasien, rekam medis, dan kejadian kritis | Versi terbaru yang diajukan — usulan belum berlaku |
| **Versi digantikan** (`Superseded`) | Versi hasil yang sudah diganti versi berikutnya; tetap tersimpan dan terlihat pada riwayat | Versi terhapus — tidak ada |
| **Rangkap persetujuan** | Pengaju menyetujui pengajuannya sendiri dengan alasan pengecualian empat mata; hanya PK/MB, sesudah aktivasi (`LAB-DEC-346`, `350`) | Rangkap rilis (`LAB-DEC-003`) — pola yang sama, tindakan lain |
| **Aktivasi koreksi** | Setelan per disiplin yang membuka penerimaan pengajuan koreksi; bawaan nonaktif | Aktivasi penyerahan (`LAB-DC-079`) — setelan lain, pola sama |
| **Tanda *Hasil revisi*** | Keterangan pada dokumen pasien bahwa hasil itu pernah dikoreksi sesudah rilis, beserta tanggal revisi terakhir; melekat pada **hasil** (`LAB-DEC-351`) | Nomor versi dokumen |
| ***Pernah diralat*** | Penanda pada berkas rekam medis bahwa dokumen hasil Lab punya versi koreksi yang disetujui (`RM-DEC-057`, `LAB-DEC-349`) | Addendum rekam medis — tidak dipakai bagi hasil Lab |
| **Digantikan koreksi** | Akhir kejadian kritis yang belum dilaporkan karena hasil sumbernya diganti koreksi (`LAB-DEC-342`) | *Tuntas* — tuntas hanya oleh laporan baca ulang (`INV-92`) |

### A13.3 Peta bounded context — perubahan

Nol context baru. Satu hubungan diperluas secara material, dua dipakai ulang.

| Hulu | Hilir | Hubungan | Untuk | Catatan |
|---|---|---|---|---|
| `BC-LAB` | `BC-MRC` Rekam Medis | **Diperluas** (`INT-08`) | Berkas pasien menampilkan versi berlaku bertanda *pernah diralat*; riwayat versi dibaca dari Lab; addendum **koreksi** atas dokumen Lab ditolak | Butuh keputusan `RM-DEC` milik `BC-MRC` (`LAB-COORD-027`); pola sama dengan dokumen Optik (`RM-DEC-084`). Pendaftaran keutuhan tetap **satu per hasil**, tidak didaftarkan ulang per versi |
| `BC-HR` — pusat pemberitahuan | `BC-LAB` | Dipakai ulang (`INT-12`) | Lonceng koreksi tidak kritis | Celah pembacaan `LAB-COORD-026` berlaku sama |
| `BC-HR` — Credentialing | `BC-LAB` | Dipakai ulang | Kode `LAB-VAL-*` (pengaju) dan `LAB-REL-*` (penyetuju; saringan kartu Beranda) | Pemilik penunjukan tetap `BC-HR` |
| `BC-PLAT` | `BC-LAB` | Hilir — sumber daya izin baru | Ajukan, setujui/tolak, baca koreksi; aktivasi | Pola atribut kewenangan |

### A13.4 Katalog konsep domain

| ID | Konsep | Jenis | Pemilik | Status | Isi |
|---|---|---|---|---|---|
| `LAB-DC-100` | **Pengajuan Koreksi Hasil** | `ENTITY`, akar `AGG-LAB-06` | `BC-LAB` | `NEW` | Identitas sendiri. Sasaran (pemeriksaan PK/MB **atau** laporan PA — tepat satu), pesanan, disiplin, **isi usulan lengkap** (bentuknya mengikuti disiplin, `LAB-DC-101`), nomor versi yang hendak diganti, kode alasan (`LabResultCorrectionReason`) + catatan, pengaju + waktu, keputusan (*disetujui*/*ditolak*/*ditarik*) + pelaku + waktu, alasan penolakan, penanda rangkap + kode alasan pengecualian, nomor versi yang lahir. Seluruh isian `LAB-DEC-348` ada di sini |
| `LAB-DC-101` | **Versi Hasil** | `ENTITY` anggota `AGG-LAB-01` | `BC-LAB` | `NEW` (`CAP-P43-06`, `07`) | Nomor urut per hasil; keadaan *berlaku*/*digantikan*; **isi beku**: PK — nilai angka atau pilihan, satuan, batas nilai acuan, kualifier; Mikrobiologi — temuan beserta **himpunan** isolat dan baris kepekaannya; PA — isian laporan, tingkat temuan, kondisi kritis terpilih. Penanda kritis versi itu (`LAB-DC-088`). Asal: *rilis pertama* (versi 1) atau pengajuan koreksi yang disetujui (versi ≥ 2), beserta pengesahnya dan saat berlaku |
| `LAB-DC-102` | **Keterangan Revisi Hasil** | `ADAPTER/VIEW` | `BC-LAB` | `NEW` | Turunan dari versi hasil: *pernah dikoreksi* ya/tidak, saat revisi terakhir, nomor versi berlaku, ada-tidaknya pengajuan terbuka. Dibaca dokumen pasien (*Hasil revisi*, `LAB-DEC-351`), rekam medis (*pernah diralat*, `LAB-DEC-349`), layar Lab (tanda *sedang diajukan koreksi*), dan gerbang penyerahan. **Tidak disimpan** sebagai kolom tersendiri |
| `LAB-DC-103` | **Aktivasi Koreksi per Disiplin** | `ENTITY` (setelan berhistori) | `BC-LAB` | `NEW`, pola `LAB-DC-079` | Satu per disiplin PK, Mikrobiologi, PA; bawaan nonaktif; aktif/nonaktif + jejak (siapa, kapan, alasan). PK/MB hanya boleh diaktifkan sesudah `LAB-SIGN-002` (`LAB-DEC-350`). Satu setelan bersama `LAB-DC-079` atau terpisah — keputusan `design-business-module` (`ARCH-GAP-LAB-38`) |
| `LAB-DC-104` | **Percobaan Pemberitahuan Koreksi** | `ENTITY` anggota `AGG-LAB-06` | `BC-LAB` | `NEW`, pola `LAB-DC-090` | Penerima (dokter pemesan / DPJP, urutan `LAB-DEC-338` lewat `LAB-DC-098`), saluran kotak pemberitahuan, waktu, hasil (*terkirim* / *tidak terkirim — tanpa akun* / *gagal*), jumlah coba. Hanya bagi koreksi yang versi barunya **tidak** kritis — yang kritis memakai `AGG-LAB-05` |
| `LAB-DC-105` | **Daftar Koreksi Menunggu** | `ADAPTER/VIEW` | `BC-LAB` | `NEW` (`CAP-P43-26`) | Pengajuan terbuka per disiplin beserta lama menunggu; kartu Beranda menghitungnya **hanya** atas disiplin yang kode rilisnya dipegang pengguna (`LAB-DEC-352`) |
| `LAB-DC-088` | Penanda Kritis Hasil | — | `BC-LAB` | **Diperluas** | Melekat pada **versi hasil**. Versi koreksi dinilai dengan aturan yang **berlaku saat persetujuan** (`LAB-DEC-342`) — bukan saat hasil asli disimpan; versi lama tetap beku (`INV-101`) |
| `LAB-DC-089` | Kejadian Kritis | — | `BC-LAB` | **Diperluas** | Menunjuk **versi hasil** sumbernya; fakta penutupan *digantikan koreksi* (saat, pengajuan koreksi yang menutup) |
| A10 *Versi dokumen* | Versi Dokumen Hasil Pasien | — | `BC-LAB` | **Diperluas** | Pemicu versi n+1 kini ada: pengajuan koreksi yang disetujui atas order *Selesai* (`INV-72`) |
| `LAB-DC-057` | Dokumen Hasil Laboratorium di rekam medis | `EXTERNAL_CONTRACT` | `BC-MRC` | **Diperluas** | Tetap satu pendaftaran per hasil; isi dan *pernah diralat* dibaca dari versi berlaku (`LAB-DEC-349`) |

**Yang sengaja bukan konsep tersimpan.** *Sedang diajukan koreksi* (turunan: ada pengajuan terbuka), *pernah
diralat* dan *Hasil revisi* (turunan dari versi), *penahanan penyerahan* (satu alasan baru pada gerbang yang sama,
`CAP-P43-17`), *penahanan penyelesaian* (satu jenis penahan baru pada daftar yang sama, `CAP-P43-16`). **Tidak ada
status hasil baru** pada pemeriksaan maupun laporan: hasil tetap *Dirilis* (`LAB-DEC-080`); yang berganti adalah versi
berlakunya.

### A13.5 Model aggregate

**`AGG-LAB-06` Pengajuan Koreksi Hasil — baru.**

| Aspek | Isi |
|---|---|
| Akar | `LAB-DC-100` Pengajuan Koreksi Hasil |
| Anggota | `LAB-DC-104` Percobaan Pemberitahuan Koreksi |
| Alasan batas | Pengajuan punya identitas, lifecycle, wewenang, dan riwayat sendiri yang berbeda dari hasil: ia dapat ditolak atau ditarik tanpa pernah menyentuh hasil, dan ia membawa data laporan mutu (`LAB-DEC-348`). Menjadikannya anggota `AGG-LAB-01` akan membesarkan aggregate yang sudah berat (`ARCH-GAP-LAB-05`) |
| Rujukan keluar | Pemeriksaan/laporan dan pesanan (`AGG-LAB-01`), kejadian kritis (`AGG-LAB-05`) — **lewat identitas** |
| Perintah | Ajukan; Setujui (termasuk rangkap beralasan); Tolak (beralasan); Tarik (oleh pengaju) |
| Domain event | `KoreksiDiajukan`; `KoreksiDisetujui` (memicu pemberitahuan, dokumen pasien versi berikutnya); `KoreksiDitolak`; `KoreksiDitarik` — dua terakhir melepas penahanan |
| Konkurensi | Setujui/Tolak/Tarik pada pengajuan yang sama mengunci akar pengajuan; yang kalah membaca ulang dan ditolak `409` |
| Idempotensi | Satu pengajuan terbuka per hasil (`INV-103`); persetujuan ganda ditolak oleh keadaan akar; pemberitahuan berkunci anti-duplikat per (pengajuan, penerima) |

**`AGG-LAB-01` Pesanan Laboratorium — diperluas dengan anggota Versi Hasil (`LAB-DC-101`).** Versi melekat pada hasil
pemeriksaan dan laporan PA yang sudah anggotanya, karena invariant *tepat satu versi berlaku per hasil* dan *isi
berlaku = isi yang dibaca semua pembaca* hanya dapat dijaga bersama hasilnya. Penjaga penyelesaian (`INV-109`)
**membaca** `AGG-LAB-06` lewat identitas pesanan — pola `INV-95`.

**Persetujuan menyentuh tiga aggregate dalam satu unit kerja** — `AGG-LAB-06` (keputusan), `AGG-LAB-01` (versi baru,
versi lama digantikan, penanda), `AGG-LAB-05` (kejadian baru atau penutupan). Ini **disengaja** dan sejalan dengan
`INV-89`: versi koreksi yang kritis tanpa kejadiannya, atau kejadian lama yang tetap menahan order sesudah nilainya
diganti, sama-sama tidak boleh terjadi walau sesaat. Pemberitahuan, dokumen pasien, dan audit log berjalan **sesudah**
unit kerja tersimpan (pola `INV-96`, `LAB-DEC-183` butir 5).

### A13.6 Model relasi

| Dari | Ke | Kardinalitas | Catatan |
|---|---|---|---|
| Pemeriksaan PK/MB terrilis | Versi Hasil | 1 : 1..*n* | Versi 1 = rilis pertama |
| Laporan PA terrilis | Versi Hasil | 1 : 1..*n* | Satu laporan per pesanan (`LAB-DEC-085`) |
| Hasil (pemeriksaan/laporan) | Versi berlaku | 1 : tepat 1 | `INV-107` |
| Hasil | Pengajuan Koreksi | 1 : 0..*n*; **terbuka 0..1** | `INV-103` |
| Pengajuan Koreksi disetujui | Versi Hasil | 1 : tepat 1 versi yang lahir | Pengajuan ditolak/ditarik : 0 versi |
| Versi Hasil | Kejadian Kritis | 1 : 0..1 | Kunci kejadian **per (sumber, versi)** — mengganti *per sumber* `INV-89` (`LAB-DEC-342`) |
| Pengajuan Koreksi | Kejadian Kritis yang ditutup | 1 : 0..*n* | Kejadian versi lama yang belum dilaporkan |
| Pengajuan Koreksi | Percobaan Pemberitahuan Koreksi | 1 : 0..*n* | Hanya koreksi tidak kritis |
| Pesanan | Versi Dokumen Pasien | 1 : 0..*n* | Satu koreksi disetujui atas order *Selesai* → satu versi dokumen; dokumen **per order**, versi hasil **per hasil** |
| Disiplin | Aktivasi Koreksi | 1 : 1 | `LAB-DC-103` |

Penghapusan: **tidak ada** bagi pengajuan, versi, dan percobaan; semuanya hanya ditambahkan.

### A13.7 Model lifecycle

**Pengajuan koreksi** — status milik pengajuan sendiri, disimpan:

| Dari | Peristiwa | Ke | Oleh | Penjaga |
|---|---|---|---|---|
| — | Ajukan | *Diajukan* | Pemegang kode validasi disiplin (berlaku saat itu) dan izin ajukan | Disiplin aktif (`INV-105`); hasil terrilis (`INV-102`); nol pengajuan terbuka lain (`INV-103`); alasan aktif (`INV-104`) |
| *Diajukan* | Setujui | *Disetujui* (terminal) | Pemegang kode rilis disiplin; pengaju sendiri hanya PK/MB beralasan sesudah aktivasi | `INV-104`, `INV-106` |
| *Diajukan* | Tolak | *Ditolak* (terminal) | Pemegang kode rilis disiplin | Alasan penolakan wajib |
| *Diajukan* | Tarik | *Ditarik* (terminal) | **Pengaju** saja | — |
| *Diajukan* | Waktu berlalu | *Diajukan* (tetap) | — | `INV-111` tanpa kedaluwarsa, tanpa eskalasi |
| Terminal | apa pun | — | **Ilegal** | — |

**Hasil** (pemeriksaan/laporan): tetap *Dirilis*. Versi berlakunya berganti hanya oleh *Setujui*. Keadaan turunan
*sedang diajukan koreksi* berlaku selama ada pengajuan *Diajukan*.

**Versi hasil:** *berlaku* → *digantikan* (satu arah, hanya saat versi berikutnya lahir).

**Kejadian kritis** — satu keadaan turunan baru mengisi baris *(kelak) Ditutup — dikoreksi* A12.7:

| Keadaan (turunan) | Syarat | Tindakan yang sah |
|---|---|---|
| ***Ditutup — digantikan koreksi*** | Belum ada laporan baca ulang **dan** versi sumbernya digantikan oleh koreksi yang disetujui | Nol: tidak dieskalasi, tidak menahan order, percobaan tertunda berhenti, laporan baca ulang ditolak |

Kejadian yang sudah *Tuntas* tetap *Tuntas* walau versinya digantikan.

**Invariant baru:**

| ID | Invariant |
|---|---|
| `INV-102` | Koreksi hanya atas hasil yang **sudah dirilis**. Hasil yang belum dirilis diperbaiki lewat *Kembalikan* (`LAB-DEC-138`) |
| `INV-103` | Paling banyak **satu** pengajuan *Diajukan* per hasil (pemeriksaan PK/MB atau laporan PA) |
| `INV-104` | Pengaju memegang kode **validasi** disiplin yang berlaku saat mengajukan; penyetuju dan penolak memegang kode **rilis** disiplin yang berlaku saat memutus. Penyetuju = pengaju hanya bagi PK/MB, dengan alasan pengecualian aktif, sesudah aktivasi; **PA selalu dua orang**. Alasan koreksi wajib dari daftar aktif, catatan wajib bila alasannya menuntut |
| `INV-105` | Disiplin yang koreksinya belum diaktifkan menolak pengajuan dengan arahan ke prosedur manual `LAB-DEC-315`; nol data tersimpan |
| `INV-106` | Persetujuan menyimpan **bersama atau tidak sama sekali**: keputusan pengajuan, versi baru berlaku, versi lama digantikan, penanda kritis versi baru, kejadian kritis baru (bila kritis) atau penutupan kejadian lama yang belum dilaporkan, dan riwayat. Pemberitahuan, dokumen pasien, dan audit log sesudahnya; kegagalannya tidak membatalkan persetujuan |
| `INV-107` | Tepat **satu** versi berlaku per hasil; nomor versi naik berurut tanpa lompatan; versi digantikan tidak pernah diubah atau dihapus dan selalu terbaca pada riwayat |
| `INV-108` | Fakta **rilis pertama** — waktu, perilis, jabatan, kewenangan, pengecualian — dan fakta validasinya tidak berubah karena koreksi. Laporan jumlah dan waktu tunggu (`S7`, `S16a`), linimasa rekam medis, dan status turunan memakai rilis pertama (`LAB-DEC-344`; menutup `ARCH-GAP-LAB-12`) |
| `INV-109` | Selama ada pengajuan *Diajukan*: hasil berlaku tetap terlihat bertanda; cetak, unduh, dan kirim **dokumen seluruh order** ditolak dengan alasan yang menyebut hasil yang dikoreksi; order yang belum *Selesai* tidak dapat diselesaikan; order *Selesai* tetap *Selesai* |
| `INV-110` | Kejadian kritis unik per **(sumber, versi)**. Versi koreksi dinilai dengan aturan yang berlaku saat persetujuan; bila kritis, satu kejadian baru dibuka saat persetujuan (jam batas waktu mulai saat itu, `INV-91` berlaku). Kejadian versi lama yang **belum** dilaporkan ditutup *digantikan koreksi*; yang sudah dilaporkan tidak berubah. Seluruh pembaca *belum tuntas* — penanda per hasil, daftar per pesanan, penjaga penyelesaian, pekerja eskalasi dan pengiriman, daftar pantau — memakai **satu** pengertian *aktif* yang mengecualikan kejadian tertutup |
| `INV-111` | Pengajuan tidak pernah kedaluwarsa dan tidak dieskalasi; berakhir hanya oleh Setujui, Tolak beralasan, atau Tarik oleh pengajunya |
| `INV-112` | Bila order sudah *Selesai* dan dokumennya sudah terbit, persetujuan melahirkan **satu** versi dokumen berikutnya; versi sebelumnya *digantikan* dan tokennya dicabut dalam satu simpan (`INV-72`); persetujuan penyerahan sensitif tidak berpindah ke versi baru. Bila order belum *Selesai*, tidak ada versi dokumen baru — versi 1 kelak memuat isi berlaku |
| `INV-113` | Dokumen pasien mencetak isi **versi berlaku** saja. Setiap hasil yang punya versi ≥ 2 bertanda *Hasil revisi* + saat revisi terakhir, pada versi dokumen mana pun; nomor dokumen yang digantikan hanya bila ada (`LAB-DEC-347`, `351`) |
| `INV-114` | Berkas rekam medis menampilkan isi versi berlaku dan *pernah diralat* = ada versi ≥ 2; `S6-1` **tidak dirilis** sebelum ini tersambung (`RM-DEC-057`); pendaftaran keutuhan tidak diulang per versi |
| `INV-115` | Koreksi PA mengganti isi **laporan** dan menjaga stempel rilis pemeriksaannya tetap selaras dalam satu simpan (`ARCH-GAP-LAB-27`) |
| `INV-116` | Koreksi tidak mengubah pemeriksaan terpesan, status pesanan, maupun fakta kelayakan tagih — nol dampak tagihan |

`INV-49`, `INV-53`, dan `INV-86` kini berbunyi lengkap: *tidak berubah kecuali lewat pengajuan koreksi yang disetujui
(`INV-106`)*. `INV-89` **diamandemen** oleh `INV-110` (kunci per versi). `INV-101` tetap — berlaku per versi.

### A13.8 Tanggung jawab authorization

| Tindakan | Lapis jabatan | Lapis orang |
|---|---|---|
| Mengajukan koreksi | **Ajukan koreksi hasil** — aksi baru | Kode `LAB-VAL-{disiplin}` berlaku (`CAP-P43-03`); pengaju = akun yang login |
| Menyetujui / menolak | **Setujui koreksi hasil** — aksi baru | Kode `LAB-REL-{disiplin}` berlaku; rangkap PK/MB beralasan (`CAP-P43-04`); PA tidak |
| Menarik | Pemegang aksi ajukan | **Pengaju pengajuan itu saja** |
| Membaca riwayat versi dan daftar koreksi menunggu | Izin baca hasil/antrean yang ada, atau aksi baca baru — dikunci di kontrak | Kartu Beranda tersaring kode rilis (`LAB-DEC-352`) |
| Mengaktifkan/menonaktifkan koreksi per disiplin | **Usulan:** pemegang aktivasi penyerahan `S17-1` (Kepala Instalasi, `LAB-DEC-295`) — `ARCH-GAP-LAB-38` | PK/MB hanya sesudah `LAB-SIGN-002` |
| Mengelola daftar alasan | `LabResultCorrectionReason : Create/Update` yang ada | — |
| Menerima lonceng koreksi | **Tidak butuh** izin Lab | Membacanya butuh `HrdNotification : ViewOwn` (`LAB-COORD-026`) |

Kegagalan membaca data kewenangan klinis → `503`, nol yang tersimpan (pola `LabPrivilegeReadException`); pada kartu
Beranda → *tidak dapat dimuat*, bukan nol.

**Catatan data uji.** devYoga hanya punya satu pemegang kode PK dan satu MB (`CAP-P43-05`). Uji dua orang PK/MB
membutuhkan penunjukan kedua; ini langkah data uji, bukan arsitektur.

### A13.9 Model audit dan histori

Pengajuan dan versi **adalah** riwayatnya sendiri: hanya ditambahkan, tidak pernah diubah (selain keputusan sekali
pada akar pengajuan). Setiap pengajuan menyimpan seluruh isian `LAB-DEC-348` sehingga laporan mutu kelak tidak
kehilangan apa pun. Persetujuan menulis satu baris `LabTransitionHistory` per hasil yang dikoreksi dengan **kode
alasan** sebagai teks (pola *Kembalikan*, `CAP-P43-02`). Jejak per ruas `LabFieldChangeLog` boleh menambah lapis audit
(`CAP-P43-09`), tetapi bukan sumber versi. Log audit (`LoggerService`) menyebut tindakan, identitas pengajuan dan hasil,
pelaku, nomor versi — **tanpa** nilai, nama pasien, maupun nama pemeriksaan (pola `INV-97`; `LoggerService` tidak
menulis payload).

### A13.10 Model integrasi

| ID | Arah | Perubahan | Sumber kebenaran | Saat gagal |
|---|---|---|---|---|
| `INT-08` rekam medis | `BC-LAB` → `BC-MRC` (baca oleh pembaca sumber milik Lab, `RM-DEC-063`) | **Diperluas:** isi = versi berlaku; *pernah diralat* terisi; riwayat versi dari Lab; addendum koreksi atas `LaboratoryResult`/`PathologyAnatomyResult` ditolak oleh `BC-MRC` | `BC-LAB` atas isi dan versi; `BC-MRC` atas keutuhan dan aturan addendum | Pembacaan, bukan kiriman — tidak ada antrean ulang. **Kesepakatan:** `RM-DEC` baru (`LAB-COORD-027`) |
| `INT-12` pemberitahuan | `BC-LAB` → `BC-HR` | **Dipakai ulang** bagi koreksi tidak kritis: penerima utama `LAB-DC-098`, isi tanpa nilai (`INV-97`), tautan ke hasil (`ARCH-GAP-LAB-32`) | `BC-LAB` atas percobaan | Percobaan *gagal* dicoba ulang; nol akun → *tidak terkirim — tanpa akun* |
| `S17-1` dokumen pasien | internal `BC-LAB` | **Pemicu baru** versi n+1 (`INV-112`); satu alasan gerbang baru (`INV-109`) | `BC-LAB` | Terbit versi gagal → dicoba lagi pada pembacaan berikutnya (pola `EnsureIssuedAsync`); selama versi baru belum terbit, gerbang tertutup *dokumen belum siap* — **tidak pernah** menyerahkan versi lama |
| `INT-01` Billing | — | **Tidak berubah** (`INV-116`) | — | — |

### A13.11 Dampak billing

**Tidak ada dampak charge yang diketahui.** Ganti nilai tidak mengubah pemeriksaan, jumlah, maupun kelayakan tagih
(`LAB-RCG-001-r12` 0G.9 dimensi 16; `INV-116`). Koreksi tagihan tetap wewenang Billing; tarik hasil (`S6-2`) yang
mungkin berdampak tagihan di luar scope.

### A13.12 Dampak keselamatan klinis

**Relevan terhadap keselamatan.**

| Risiko | Kendali |
|---|---|
| Angka yang diketahui keliru sampai ke pasien selama menunggu persetujuan | `INV-109` penahanan dokumen seluruh order; tanpa kedaluwarsa (`INV-111`) |
| Angka keliru hilang sehingga dokter tak tahu keputusannya berdasar apa | `INV-107` versi lama tetap terbaca; *pernah diralat*/*Hasil revisi* (`INV-113`, `INV-114`) |
| Satu orang mengubah hasil klinis sendirian | `INV-104` dua orang; rangkap hanya PK/MB beralasan sesudah teken klinis; PA tidak pernah |
| Angka kritis yang lahir dari koreksi tidak pernah dibacakan | `INV-110` kejadian baru saat persetujuan; jam mulai saat itu |
| Kejadian lama terus dieskalasi untuk angka yang sudah dibatalkan | `INV-110` ditutup *digantikan koreksi* di seluruh pembaca |
| Koreksi tertahan karena tidak ada pemegang kedua | `INV-105` disiplin belum aktif → prosedur manual; `LAB-DEC-350` |
| Dokter tidak tahu ada koreksi tidak kritis | Lonceng (`INT-12`) + riwayat hasil; lonceng menunggu `LAB-COORD-026` — dinyatakan pada keputusan go-live |
| Rekam medis menampilkan hasil yang diralat tanpa tanda | `INV-114`; `S6-1` tidak dirilis sebelum tersambung |
| Waktu tunggu dan urutan linimasa bergeser karena koreksi | `INV-108` |

### A13.13 Gap arsitektur

| ID | Gap | Akibat / usulan | Memblokir |
|---|---|---|---|
| `ARCH-GAP-LAB-37` | **Tempat isi berlaku** — hari ini lebih dari sepuluh pembaca membaca nilai langsung dari kolom hasil (layar, PDF, rekam medis, laporan, antrean; `CAP-P43-21`, `22`, `25`) | **Usulan** (`PROPOSED`): kolom hasil pada pemeriksaan/laporan **tetap mencerminkan versi berlaku**, dan Versi Hasil menyimpan salinan beku setiap versi; versi 1 disalin dari kolom hasil **saat koreksi pertama disetujui**, sehingga hasil yang tidak pernah dikoreksi tidak perlu data versi dan nol migrasi data lama. Pilihan lain (seluruh isi pindah ke tabel versi) memaksa mengubah semua pembaca. Diputus `design-business-module` | Tidak |
| `ARCH-GAP-LAB-38` | **Pemegang aktivasi koreksi** per disiplin, dan satu setelan bersama `LAB-DC-079` atau terpisah | **Usulan:** pola dan pemegang yang sama dengan aktivasi penyerahan (Kepala Instalasi, `LAB-DEC-295`); dikonfirmasi pemilik modul saat persetujuan kontrak | Tidak |
| `ARCH-GAP-LAB-39` | **Batas nilai acuan (normal) bagi versi koreksi** — `LAB-DEC-342` hanya mengatur aturan **kritis** | **Usulan:** penanda rujukan (tinggi/rendah) versi koreksi memakai batas acuan yang sama dengan hasil asli (batas saat sampel/hasil asli, `ReadReferenceAtResultAsync`), sebab pasien, umur, dan sampelnya tidak berubah; dikonfirmasi saat persetujuan kontrak | Tidak |
| `ARCH-GAP-LAB-40` | **Jalur rekam medis menunggu `RM-DEC`** (`LAB-COORD-027`) | Desain Lab tidak tertahan; implementasi `INT-08` dan go-live `S6-1` tertahan (`INV-114`) | Tidak (desain); **go-live** |
| `ARCH-GAP-LAB-41` | **Hasil Mikrobiologi `Sementara` (`S4d-2`)** belum ada | Bila kelak ada, koreksi atas hasil *Sementara* melahirkan versi baru dan tahap *Definitif* berangkat dari **versi berlaku**; diputus bersama `DEC-LAB-031`/`032` (`ARCH-GAP-LAB-36`) | Tidak |
| `ARCH-GAP-LAB-42` | **Balapan pengajuan dengan penyelesaian order** — pengajuan masuk sementara *Selesaikan order* sedang diproses | Penjaga `INV-109` dan pengajuan wajib bertemu pada satu kunci (pesanan) atau pemeriksaan ulang dalam transaksi yang sama; bentuknya keputusan desain | Tidak |
| `ARCH-GAP-LAB-43` | **Isi usulan wajib berbeda dari isi berlaku** | **Usulan:** pengajuan yang isinya sama persis dengan versi berlaku ditolak `422`; dikonfirmasi saat persetujuan kontrak | Tidak |

**Usulan diputus 2026-12-16.** `ARCH-GAP-LAB-37` (kolom hasil mencerminkan versi berlaku, versi 1 disalin saat koreksi pertama), `38` (tabel aktivasi tersendiri, Kepala Instalasi, konfirmasi `LAB-SIGN-002` bagi PK/MB), `39` (batas acuan = hasil asli), `42` (tanpa kunci tambahan) dan `43` (isi sama ditolak `422`) **disetujui** Yoga Aji Pratama bersama `02-backend-architecture.md` 38.10 (*"saya setujui lanjutkan"*). `40` dan `41` tetap terbuka.

**Gap lama yang tertutup oleh A13:** `ARCH-GAP-LAB-12` (laporan memakai rilis pertama — `INV-108`), `ARCH-GAP-LAB-27`
(dua tempat fakta rilis PA — `INV-115`), `ARCH-GAP-LAB-35` (kejadian kritis keliru — `INV-110`).
`ARCH-GAP-LAB-05` (aggregate pesanan membesar) **ditinjau**: Versi Hasil menambah satu anggota `AGG-LAB-01`, tetapi
pengajuan sengaja diletakkan di aggregate sendiri; belum ada invariant yang saling bertentangan.

### A13.14 Kesiapan arsitektur

**`DOMAIN_ARCHITECTURE_READY`** untuk `S6-1`. Satu aggregate baru (`AGG-LAB-06`), enam konsep baru
(`LAB-DC-100`..`105`) dan empat konsep diperluas, lima belas invariant (`INV-102`..`INV-116`), satu integrasi diperluas
(`INT-08`) dan satu dipakai ulang (`INT-12`), nol gap memblokir desain. Yang tertahan adalah **go-live**: keputusan
`RM-DEC` (`LAB-COORD-027`, `INV-114`), teken `LAB-SIGN-002` bagi PK/MB (`LAB-DEC-350`), isi daftar alasan
`LAB-OPEN-061`, dan bagian lonceng `LAB-COORD-026`.

### A13.15 Handoff

| Untuk `design-business-module` | Isi |
|---|---|
| Wajib diturunkan | `AGG-LAB-06` beserta `INV-102`..`INV-116`; Versi Hasil sebagai anggota `AGG-LAB-01`; perluasan `LAB-DC-088`, `089`, versi dokumen A10, `LAB-DC-057`; amandemen `INV-89` oleh `INV-110`; BR-162 beserta amandemen putaran 44; `AC-417`..`AC-430` |
| Wajib dipakai ulang | `LabResultCorrectionReason` dan validasi alasannya (`CAP-P43-01`, `02`); `LabClinicalPrivilegeCodes` + `EnsureAppointedAsync` (`CAP-P43-03`); `ResolveFourEyesExceptionAsync` diangkat agar dapat dipakai (`CAP-P43-04`); pembuka kejadian dan pola rilis satu unit kerja (`CAP-P43-14`); `LabCriticalRecipientResolver` + `IHrdNotificationService` lewat pekerja (`CAP-P43-15`); `ReadCompletionBlockersAsync` (`CAP-P43-16`); `LabPatientDeliveryGate` satu rumus (`CAP-P43-17`); `EnsureIssuedAsync` diperluas, bukan disalin (`CAP-P43-18`); penanda *Perlu kirim ulang* (`CAP-P43-19`); pola aktivasi `LAB-DC-079`; pola antrean validasi bagi daftar menunggu (`CAP-P43-26`) |
| Wajib diubah serentak | Seluruh pembaca kejadian *belum tuntas* (`CAP-P43-12`) — satu pengertian *aktif*; indeks dan pembuka kejadian (`CAP-P43-10`); penanda per hasil (`CAP-P43-11`); evaluator kritis (`CAP-P43-13`); pembaca isi PDF dan rekam medis (`CAP-P43-21`, `22`) |
| Usulan yang wajib tetap ditandai usulan | `ARCH-GAP-LAB-37`, `38`, `39`, `43` |
| Dikunci di kontrak | Nama sumber daya dan aksi izin; kode alasan gerbang baru dan jenis penahan baru; bentuk isi usulan per disiplin; arah tautan lonceng (`ARCH-GAP-LAB-32`) |
| Yang **tidak boleh** muncul | Status hasil baru pada pemeriksaan/laporan; penimpaan `ReleasedAt` atau pengesah rilis pertama; penghapusan atau penyuntingan versi lama; addendum rekam medis bagi koreksi Lab; dokumen pasien sebagian; pengajuan yang kedaluwarsa sendiri; koreksi yang mengubah tagihan; pengiriman pemberitahuan di dalam transaksi persetujuan; pengajuan diterima pada disiplin yang belum diaktifkan |

## B. Ubiquitous Language

Satu istilah, satu makna. Bila satu kata dipakai dua arti oleh bagian berbeda, perbedaannya
dipertahankan dan tidak disatukan.

| Istilah | Makna bisnis tunggal |
|---|---|
| **Pesanan Laboratorium** | Permintaan resmi dokter agar seorang pasien menjalani satu atau lebih pemeriksaan laboratorium dalam satu kunjungan |
| **Pemeriksaan Terpesan** | Satu jenis pemeriksaan yang diminta di dalam sebuah pesanan, misalnya Hemoglobin. Inilah satuan yang ditagihkan dan yang kelak punya hasil |
| **Wadah Fisik** | Satu wadah nyata berisi bahan dari tubuh pasien, misalnya satu tabung darah EDTA. Satu wadah punya satu barcode dan dapat melayani beberapa pemeriksaan |
| **Tingkat Kesegeraan** | Penanda seberapa cepat pesanan harus diselesaikan: biasa atau cito |
| **Cito** | Pesanan yang harus didahulukan, ditandai dokter pemesan, dan punya batas waktu penyelesaian yang terukur |
| **Diterima** (*Received*) | Sampel sudah sampai secara fisik di laboratorium. **Belum** berarti boleh dikerjakan |
| **Dinyatakan Layak** (*Accepted*) | Sampel sudah diperiksa kelayakannya dan dinyatakan boleh dikerjakan. **Inilah** titik pemeriksaan sah ditagihkan |
| **Ditolak** | Sampel dinyatakan tidak layak diperiksa, dengan alasan dari daftar terkendali |
| **Ambil Ulang** | Pengambilan sampel pengganti karena sampel sebelumnya tidak dapat dipakai. Menciptakan identitas sampel baru dan menyimpan tautan ke sampel yang digantikan |
| **Batas Nilai** | Rentang atau daftar pilihan yang menyatakan sebuah hasil normal, di luar rujukan, atau kritis |
| **Batas Normal** | Rentang yang dianggap wajar. Dapat berubah mengikuti metode dan alat |
| **Batas Kritis** | Nilai yang menandakan pasien berada dalam bahaya. Perubahannya memerlukan persetujuan klinis |
| **Batas Waktu Cito** | Lama maksimum dari sampel dinyatakan layak sampai hasil dirilis, untuk pesanan bertanda cito |
| **Daftar Kerja** | Susunan pekerjaan laboratorium yang belum selesai, diurutkan dengan cito di atas |
| **Fakta Milestone Klinis** | Pemberitahuan satu arah dari Laboratorium ke Billing bahwa sebuah kejadian operasional telah terjadi. Bukan tagihan, bukan angka uang |
| **Kelayakan Tagih** | Pernyataan bahwa sebuah pemeriksaan sudah sah untuk ditagihkan. Keputusan uangnya tetap milik Billing |

### Perbedaan makna yang wajib dipertahankan

| Pasangan | Kenapa tidak boleh disatukan |
|---|---|
| **Diterima** vs **Dinyatakan Layak** | Dikunci `LAB-INH-008`. Sampel bisa sampai di lab lalu ditolak. Menyatukannya membuat pemeriksaan tertagih padahal tidak pernah dikerjakan |
| **Pemeriksaan Terpesan** vs **Wadah Fisik** | Dikunci `LAB-DEC-024`. Satu tabung dapat melayani beberapa pemeriksaan. Menyatukannya membuat penolakan sebagian atas satu tabung tampak sah, padahal mustahil secara fisik |
| **Batas Normal** vs **Batas Kritis** | Dikunci `LAB-DEC-023`. Yang pertama urusan teknis laboratorium, yang kedua penilaian klinis |
| **Fakta** vs **Tagihan** | Dikunci `LAB-INH-010`. Laboratorium mengirim kejadian; Billing yang memutuskan akibat uangnya |

---

## C. Peta Bounded Context

| ID | Bounded context | Tanggung jawab | Konsep yang dimiliki |
|---|---|---|---|
| `BC-LAB` | Operasional Laboratorium | Perjalanan pesanan dan sampel, kelayakan periksa, batas nilai, alasan penolakan, daftar kerja, riwayat perpindahan | `LAB-DC-001` sampai `LAB-DC-007`, `LAB-DC-011` sampai `LAB-DC-013` |
| `BC-REG` | Registrasi dan Kunjungan | Identitas kunjungan pasien beserta jenis unitnya | `LAB-DC-020` Kunjungan Pasien |
| `BC-MD` | Data Induk Layanan | Katalog jenis tindakan dan pemeriksaan, tarif | `LAB-DC-021` Jenis Pemeriksaan, `LAB-DC-022` Tarif |
| `BC-BIL` | Billing dan Kasir | Seluruh akibat finansial | Menerima `LAB-DC-008` |
| `BC-PLAT` | Platform dan Keamanan | Identitas pengguna, kewenangan per aksi | Menyediakan pelaku dan pemeriksaan kewenangan |
| `BC-MCU` | Medical Check-Up (modul `mcu`) — **dicatat revision 12** | Order MCU beserta komponennya, jadwal komponen | Komponen Order MCU (`LAB-DC-070`, rujukan). Laboratorium hanya **membaca** ada/tidaknya tautan komponen ke pesanan (A9.3) |

### Hubungan antarcontext

| Dari | Ke | Sifat hubungan | Arah kebenaran |
|---|---|---|---|
| `BC-LAB` | `BC-REG` | Hilir — Laboratorium menempel pada kunjungan yang sudah ada | `BC-REG` pemilik. `BC-LAB` hanya merujuk |
| `BC-LAB` | `BC-MD` | Hilir — Laboratorium memakai katalog pemeriksaan dan tarif | `BC-MD` pemilik. `BC-LAB` merujuk dan menyimpan salinan sesaat |
| `BC-LAB` | `BC-BIL` | Hulu — Laboratorium menerbitkan fakta, Billing menafsirkannya | `BC-LAB` pemilik fakta operasional; `BC-BIL` pemilik akibat finansial |
| `BC-LAB` | `BC-PLAT` | Hilir — Laboratorium memakai identitas dan kewenangan | `BC-PLAT` pemilik |

**Aturan yang tidak boleh dilanggar.** `BC-LAB` **tidak boleh** membuat salinan pasien, dokter,
kunjungan, jenis pemeriksaan, atau tarif sebagai sumber kebenaran tandingan. Yang boleh disimpan
hanyalah **rujukan** dan **salinan sesaat** untuk keperluan penelusuran harga saat kejadian —
pola yang sudah dipakai dan terbukti pada `TrxLabSpecimen.TariffCodeSnapshot@c87d9c0`.

---

## D. Katalog Konsep Domain

| ID | Nama bisnis | Klasifikasi | Pemilik | Ownership | Identitas | Bukti |
|---|---|---|---|---|---|---|
| `LAB-DC-001` | Pesanan Laboratorium | `AGGREGATE_ROOT` | `BC-LAB` | `Extend` | Identitas sendiri, terikat pada satu kunjungan | `LabOrder.cs@c87d9c0` |
| `LAB-DC-002` | Pemeriksaan Terpesan | `ENTITY` | `BC-LAB` | `New` — dipisahkan oleh `LAB-DEC-024` | Identitas sendiri di dalam pesanan; ditopang tepat satu wadah | `LAB-DEC-024`; keadaan lama pada `TrxLabSpecimen.ProcedureId@c87d9c0` |
| `LAB-DC-003` | Wadah Fisik | `ENTITY` | `BC-LAB` | `Extend` — dipersempit oleh `LAB-DEC-024` | Satu barcode per wadah nyata, bukan per pemeriksaan | `LAB-DEC-024`; keadaan lama pada `TrxLabSpecimen.SpecimenBarcode@c87d9c0` |
| `LAB-DC-004` | Tingkat Kesegeraan | `VALUE_OBJECT` | `BC-LAB` | `New` | Melekat pada pesanan, tidak berdiri sendiri | `LAB-DEC-013` |
| `LAB-DC-005` | Alasan Penolakan Sampel | `REFERENCE_DATA` | `BC-LAB` | `Extend` | Kode alasan yang unik | `MstLabRejectionReason.cs@c87d9c0` |
| `LAB-DC-006` | Batas Nilai Pemeriksaan | `ENTITY` | `BC-LAB` | `New` | Kombinasi jenis pemeriksaan, jenis kelamin, dan kelompok umur | `LAB-DEC-006`, `LAB-DEC-018`, `LAB-DEC-021` |
| `LAB-DC-007` | Riwayat Perpindahan Laboratorium | `ENTITY` | `BC-LAB` | `Existing` | Identitas sendiri, tidak pernah diubah | `TrxLabTransitionHistory.cs@c87d9c0` |
| `LAB-DC-008` | Fakta Milestone Klinis | `DOMAIN_EVENT` | `BC-LAB` menerbitkan, `BC-BIL` mengonsumsi | `Existing` | Identitas fakta beserta kunci idempotensi | `ClinicalMilestoneFactProducer.cs@c87d9c0` |
| `LAB-DC-011` | Daftar Kerja Laboratorium | `ADAPTER/VIEW` | `BC-LAB` | `Adapter/View` | Tidak punya identitas; diturunkan dari pesanan dan sampel | `LAB-DEC-013` |
| `LAB-DC-012` | Pengajuan Perubahan Batas Kritis | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri | `LAB-DEC-023` |
| `LAB-DC-013` | Riwayat Perubahan Batas Nilai | `ENTITY` | `BC-LAB` | `New` | Identitas sendiri, tidak pernah diubah | `LAB-DEC-023` |
| `LAB-DC-020` | Kunjungan Pasien | `ENTITY` | `BC-REG` | `Existing` — dirujuk saja | Milik `BC-REG` | `TrxPatientEncounter.cs@c87d9c0` |
| `LAB-DC-021` | Jenis Pemeriksaan | `REFERENCE_DATA` | `BC-MD` | `Existing` — dirujuk saja | Milik `BC-MD` | `MstProcedure.IsLaboratory@c87d9c0` |
| `LAB-DC-022` | Tarif Pemeriksaan | `REFERENCE_DATA` | `BC-MD` | `Existing` — dirujuk dan disalin sesaat | Milik `BC-MD` | `ResolveTariffAsync@c87d9c0` |

### Yang sengaja **tidak** dijadikan konsep tersendiri

| Yang ditolak | Alasan |
|---|---|
| Satu konsep per status, misalnya "Sampel Ditolak" sebagai konsep sendiri | Status adalah keadaan sebuah konsep, bukan konsep baru. Melanggar aturan arsitektur |
| Konsep "Daftar Kerja" sebagai data tersimpan | Daftar kerja seluruhnya dapat diturunkan dari pesanan dan sampel yang sudah ada. Menyimpannya menciptakan sumber kebenaran kedua yang bisa tidak sinkron |
| Konsep "Pasien Laboratorium" atau "Dokter Laboratorium" | Duplikasi data induk bersama. Dilarang tegas |
| Konsep "Nilai Kritis" sebagai entity | Nilai kritis adalah **penilaian** atas sebuah hasil terhadap batas nilai, bukan benda tersendiri. Perancangannya menunggu slice `S5` yang masih terblokir |

---

## E. Model Aggregate

### `AGG-LAB-01` — Pesanan Laboratorium

| Field | Isi |
|---|---|
| Root | `LAB-DC-001` Pesanan Laboratorium |
| Batas | Pesanan beserta seluruh sampel dan pemeriksaan terpesan di dalamnya |
| Alasan batas | Kelayakan tagih, pembatalan, dan penahanan hanya konsisten bila diputuskan atas satu pesanan utuh. Membatalkan pesanan wajib membatalkan sampel di dalamnya secara serentak |

**Invariant yang dilindungi:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-01` | Sebuah pesanan wajib terikat pada tepat satu kunjungan pasien yang sudah ada | `LabOrder.EncounterId@c87d9c0` |
| `INV-02` | Sampel tidak dapat dinyatakan layak tanpa melewati penerimaan lebih dulu | Diuji `#PenetapanLayakTanpaMelaluiPenerimaan_Ditolak@c87d9c0` |
| `INV-03` | Pesanan yang sudah dibatalkan tidak dapat menerima sampel baru | Diuji `#PesananYangSudahDibatalkan_TidakDapatMenerimaSampelBaru@c87d9c0` |
| `INV-04` | Jenis pemeriksaan bukan laboratorium tidak dapat dipakai sebagai komponen | Diuji `#ProcedureBukanLaboratorium_TidakDapatDipakaiSebagaiKomponen@c87d9c0` |
| `INV-05` | Dua petugas yang menyatakan layak sampel yang sama secara bersamaan, hanya satu yang berhasil | Diuji `#DuaPetugasMenetapkanLayakBersamaan_SalahSatuDitolak@c87d9c0` |
| `INV-06` | Penetapan layak yang diulang tidak menggandakan kelayakan tagih | Diuji `#PenetapanLayakDiulang_TidakMenggandakanTagihan@c87d9c0` |
| `INV-07` | Barcode sampel unik dan tidak memuat identitas pasien | Diuji `#BarcodeSampel_UnikDanTidakMemuatIdentitasPasien@c87d9c0` |
| `INV-08` | Sampel yang ditolak atau diambil ulang tetap terlihat dan tertaut ke sampel penggantinya | `LAB-INH-005`; diuji `#PengambilanUlang_MempertahankanSampelDitolakDanTautanSebabnya@c87d9c0` |
| `INV-09` | Tidak ada kolom maupun tindakan finansial di dalam aggregate ini | `LAB-INH-012`; diuji `#ModelLaboratorium_TidakMemilikiPropertiFinansialApaPun@c87d9c0` |

**Tindakan bisnis yang dikenali aggregate ini:**

| Tindakan | Wewenang | Menerbitkan fakta? |
|---|---|---|
| Membuat pesanan | Dokter pemesan | Tidak |
| Menandai kesegeraan pesanan | Dokter pemesan | Tidak |
| Merencanakan sampel | Petugas berwenang merencanakan | Tidak |
| Mencatat pengambilan sampel | Petugas berwenang mengambil | Tidak |
| Mencatat sampel tiba di laboratorium | Petugas berwenang menerima | Tidak |
| Menyatakan sampel layak | Petugas berwenang menetapkan kelayakan | **Ya — kelayakan tagih** |
| Menolak sampel | Petugas berwenang menetapkan kelayakan | Tidak |
| Meminta ambil ulang | Petugas berwenang menetapkan kelayakan | Tidak |
| Menahan dan melanjutkan | Petugas berwenang menahan | Tidak |
| Membatalkan sampel atau pesanan | Petugas berwenang membatalkan | **Ya — pembatalan klinis, bila sudah pernah layak** |

### `AGG-LAB-02` — Batas Nilai Pemeriksaan

| Field | Isi |
|---|---|
| Root | `LAB-DC-006` Batas Nilai Pemeriksaan |
| Batas | Satu baris batas nilai beserta riwayat perubahannya dan pengajuan perubahan yang menyertainya |
| Alasan batas | Persetujuan klinis atas batas kritis hanya bermakna bila diputuskan atas satu baris batas yang utuh |

**Invariant yang dilindungi:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-10` | Satu jenis pemeriksaan boleh punya beberapa baris batas, dibedakan jenis kelamin dan kelompok umur; kombinasi ketiganya tidak boleh berulang | `LAB-DEC-018` |
| `INV-11` | Sebuah pemeriksaan berbentuk angka wajib punya satuan; sebuah pemeriksaan berbentuk pilihan wajib punya daftar pilihan yang sah | `LAB-DEC-021` |
| `INV-12` | Sebuah baris batas nilai memiliki tepat satu bentuk hasil, angka atau pilihan, tidak keduanya | `LAB-DEC-021` |
| `INV-13` | Perubahan batas kritis tidak berlaku sebelum disetujui pihak klinis | `LAB-DEC-023` |
| `INV-14` | Setiap perubahan batas nilai menghasilkan satu baris riwayat yang tidak dapat diubah | `LAB-DEC-023` |
| `INV-15` | Batas nilai wajib menunjuk ke jenis pemeriksaan yang ada di katalog `BC-MD`; katalog itu sendiri tidak boleh diubah dari `BC-LAB` | `LAB-DEC-018` |

### `AGG-LAB-03` — Alasan Penolakan Sampel

| Field | Isi |
|---|---|
| Root | `LAB-DC-005` Alasan Penolakan Sampel |
| Batas | Satu alasan penolakan |
| Alasan batas | Data rujukan sederhana; tidak melindungi invariant lintas baris |

**Invariant yang dilindungi:**

| ID | Invariant | Bukti |
|---|---|---|
| `INV-16` | Kode alasan unik | `MstLabRejectionReason.ReasonCode@c87d9c0` |
| `INV-17` | Alasan yang menuntut catatan tidak dapat dipakai tanpa catatan | Diuji `#AlasanPenolakanOther_WajibDisertaiCatatan@c87d9c0` |
| `INV-18` | Alasan yang tidak dikenal ditolak | Diuji `#AlasanPenolakanTidakDikenal_Ditolak@c87d9c0` |
| `INV-19` | Penanda kesalahan internal dan penanda wajib catatan tidak dapat diubah dari dalam Laboratorium | `LAB-DEC-019` |

---

## F. Model Relasi

| Sumber | Tujuan | Makna bisnis | Kardinalitas | Arah ownership | Wajib | Ketergantungan lifecycle |
|---|---|---|---|---|---|---|
| Pesanan Laboratorium | Kunjungan Pasien | Pesanan dibuat dalam konteks satu kunjungan | Banyak ke satu | `BC-REG` pemilik | Wajib | Pesanan tidak berarti tanpa kunjungan |
| Pesanan Laboratorium | Wadah Fisik | Satu pesanan dapat memuat beberapa sampel | Satu ke banyak | `BC-LAB` pemilik | Opsional saat dibuat | Sampel mati bersama pesanan yang dibatalkan |
| Pesanan Laboratorium | Pemeriksaan Terpesan | Satu pesanan memuat satu atau beberapa pemeriksaan | Satu ke banyak | `BC-LAB` pemilik | Wajib minimal satu | Pemeriksaan mati bersama pesanan yang dibatalkan |
| Wadah Fisik | Pemeriksaan Terpesan | Satu wadah menopang satu atau beberapa pemeriksaan | Satu ke banyak | `BC-LAB` pemilik | Wajib setelah wadah direncanakan | Penolakan wadah menggugurkan seluruh pemeriksaan yang ditopangnya |
| Pemeriksaan Terpesan | Jenis Pemeriksaan | Pemeriksaan merujuk jenis pemeriksaan di katalog | Banyak ke satu | `BC-MD` pemilik | Wajib | Tidak ada |
| Wadah Fisik | Wadah Fisik | Wadah pengganti menunjuk wadah yang digantikan | Satu ke satu, opsional | `BC-LAB` pemilik | Opsional | Sampel lama **tidak** dihapus |
| Wadah Fisik | Alasan Penolakan | Penolakan memakai alasan terkendali | Banyak ke satu | `BC-LAB` pemilik | Wajib saat ditolak | Alasan tidak boleh dihapus bila pernah dipakai |
| Riwayat Perpindahan | Pesanan, Wadah, dan Pemeriksaan | Setiap perpindahan penting tercatat | Banyak ke satu | `BC-LAB` pemilik | Wajib | Riwayat hidup lebih lama daripada keadaan terkini |
| Batas Nilai Pemeriksaan | Jenis Pemeriksaan | Batas berlaku untuk suatu pemeriksaan | Banyak ke satu | `BC-MD` pemilik | Wajib | Tidak ada |
| Riwayat Perubahan Batas | Batas Nilai Pemeriksaan | Setiap perubahan tercatat | Banyak ke satu | `BC-LAB` pemilik | Wajib | Riwayat hidup lebih lama |
| Fakta Milestone | Pemeriksaan Terpesan | Fakta menunjuk kejadian operasional asalnya | Banyak ke satu | `BC-LAB` pemilik fakta | Wajib | Fakta tidak dihapus |

---

## G. Model Lifecycle dan Status

### G.1 Perjalanan Pesanan Laboratorium

| Dari status | Tindakan | Ke status | Wewenang | Prasyarat | Kejadian audit |
|---|---|---|---|---|---|
| — | Membuat pesanan | `Requested` | Dokter pemesan | Kunjungan aktif ada | Ya |
| `Requested` | Sampel pertama dinyatakan layak | `Accepted` | Turunan otomatis | Ada sampel yang layak | Ya |
| `Accepted` | Mulai dikerjakan | `InProcess` | Petugas berwenang memproses | — | Ya |
| `InProcess` | Menyelesaikan | `Completed` | Petugas berwenang memproses | — | Ya |
| Mana pun kecuali terminal | Menahan | `OnHold` | Petugas berwenang menahan | Status sebelumnya disimpan | Ya |
| `OnHold` | Melanjutkan | Status sebelum ditahan | Petugas berwenang menahan | Status sebelumnya diketahui | Ya |
| Mana pun kecuali `Completed` | Membatalkan | `Cancelled` | Petugas berwenang membatalkan | — | Ya |

Status terminal: `Completed` dan `Cancelled`.

> **Catatan tentang `Draft` dan `CancelRequested`.** Keduanya ada pada bukti kode tetapi
> perlakuannya menjadi bagian slice `S1b` yang **terblokir** oleh `LAB-AMD-001`. Dokumen ini
> tidak merancangnya.

### G.2 Perjalanan Wadah Fisik

| Dari status | Tindakan | Ke status | Wewenang | Prasyarat | Kejadian audit |
|---|---|---|---|---|---|
| — | Merencanakan | `Planned` | Petugas berwenang merencanakan | Pesanan belum dibatalkan | Ya |
| `Planned` | Mencatat pengambilan | `Collected` | Petugas berwenang mengambil | — | Ya |
| `Collected` | Mencatat tiba di lab | `Received` | Petugas berwenang menerima | — | Ya |
| `Received` | Menyatakan layak | `Accepted` | Petugas berwenang menetapkan kelayakan | Wajib melewati `Received` | Ya, **dan menerbitkan fakta kelayakan tagih** |
| `Received` | Menolak | `Rejected` | Petugas berwenang menetapkan kelayakan | Alasan terkendali wajib | Ya |
| `Rejected` | Meminta ambil ulang | `RecollectionRequired` | Petugas berwenang menetapkan kelayakan | Sebab ambil ulang wajib | Ya |
| Mana pun kecuali terminal | Menahan | `OnHold` | Petugas berwenang menahan | Status sebelumnya disimpan | Ya |
| `OnHold` | Melanjutkan | Status sebelum ditahan | Petugas berwenang menahan | — | Ya |
| Mana pun kecuali terminal | Membatalkan | `Cancelled` | Petugas berwenang membatalkan | — | Ya, dan menerbitkan fakta pembatalan bila pernah layak |

Status terminal: `Accepted` yang berlanjut ke pemeriksaan, `Rejected`, dan `Cancelled`.

**Koreksi dan ambil ulang.** Ambil ulang **tidak** mengubah sampel lama. Ia menciptakan sampel
baru yang menunjuk sampel lama beserta sebabnya. Sebab ambil ulang menentukan akibat biayanya:

| Sebab | Akibat menurut `LAB-INH-011` |
|---|---|
| Kesalahan internal rumah sakit | **Tidak** menambah tanggungan pasien secara otomatis |
| Kondisi pasien atau sampel | Memerlukan alasan dan otorisasi sebelum tagihan baru dipertimbangkan |
| Sebab eksternal | Sama seperti di atas |

### G.3 Perjalanan Perubahan Batas Kritis

| Dari status | Tindakan | Ke status | Wewenang | Kejadian audit |
|---|---|---|---|---|
| — | Mengajukan perubahan batas kritis | `Diajukan` | Kepala instalasi laboratorium | Ya |
| `Diajukan` | Menyetujui | `Berlaku` | Pihak klinis yang berwenang | Ya |
| `Diajukan` | Menolak | `Ditolak` | Pihak klinis yang berwenang | Ya |
| `Diajukan` | Menarik pengajuan | `Ditarik` | Pengaju | Ya |

Perubahan **batas normal** tidak melewati perjalanan ini. Ia langsung berlaku dan tetap
menghasilkan riwayat.

---

## H. Tanggung Jawab Authorization

Wewenang dinyatakan sebagai **kemampuan**, bukan jabatan. Ini menegakkan `LAB-INH-007` dan
`LAB-DEC-022`.

| Kemampuan | Boleh melakukan | Tidak boleh |
|---|---|---|
| Memesan pemeriksaan | Membuat pesanan, menandai cito | Menyentuh sampel |
| Merencanakan sampel | Menambah rencana sampel pada pesanan | Menyatakan layak |
| Mengambil sampel | Mencatat pengambilan | Menyatakan layak — dijaga pengujian `#PermissionPengambilanDanPenetapanLayak_TidakBolehSama@c87d9c0` |
| Menerima sampel | Mencatat sampel tiba | Menyatakan layak |
| Menetapkan kelayakan | Menyatakan layak, menolak, meminta ambil ulang | Mengubah batas nilai |
| Menahan pekerjaan | Menahan dan melanjutkan | Membatalkan |
| Membatalkan | Membatalkan sampel dan pesanan | Menghapus riwayat |
| Mengelola batas nilai | Mengubah satuan, batas normal, daftar pilihan, batas waktu cito | **Mengubah batas kritis secara langsung** |
| Menyetujui batas kritis | Menyetujui atau menolak pengajuan perubahan batas kritis | — |
| Mengelola alasan penolakan | Menambah, menamai, mengurutkan, menonaktifkan alasan | Mengubah penanda kesalahan internal dan penanda wajib catatan |
| Administrasi sistem | Menyetel penanda kesalahan internal dan penanda wajib catatan | — |

**Yang tidak dirancang di sini.** Kemampuan **validasi hasil** dan **rilis hasil** memang sudah
diputuskan `LAB-DEC-022`, tetapi keduanya melekat pada slice `S4` yang terblokir `LAB-SIGN-001`.
Dokumen ini hanya mencatat keberadaannya, tidak merancang batasnya.

**Yang tetap milik rumah sakit.** Penetapan siapa yang layak memegang tiap kemampuan adalah
keputusan kepegawaian dan kompetensi. Arsitektur tidak menentukannya dan tidak mengarangnya.

---

## I. Model Audit dan Histori

Setiap perpindahan status yang material menghasilkan satu catatan yang **tidak pernah diubah
dan tidak pernah dihapus**.

| Yang wajib tercatat | Contoh isi |
|---|---|
| Objek yang berpindah | Pesanan atau sampel |
| Identitas objek | Pesanan, sampel, dan kunjungan yang bersangkutan |
| Tindakan | `Specimen.Accept` |
| Status asal dan tujuan | `Received` menjadi `Accepted` |
| Alasan terkendali dan catatannya | `INSUFFICIENT_QUANTITY`, "volume darah 0,5 mL" |
| Pelaku | Identitas pengguna yang melakukan |
| Waktu kejadian | Waktu sebenarnya tindakan terjadi |
| Korelasi | Penanda yang menghubungkan satu rangkaian tindakan |

Bukti bahwa isian ini sudah tersedia: `TrxLabTransitionHistory.cs@c87d9c0` memuat `Scope`,
`Action`, `FromStatus`, `ToStatus`, `ReasonCode`, `ReasonNote`, `ActorUserId`, `OccurredAt`,
dan `CorrelationId`.

**Tambahan untuk batas nilai.** Riwayat perubahan batas menyimpan kolom yang berubah, nilai
lama, nilai baru, pengaju, penyetuju bila ada, waktu, dan alasan. Ini konsep baru; belum ada
buktinya di kode.

---

## J. Model Integrasi

### `INT-01` — Laboratorium ke Billing

| Aspek | Isi |
|---|---|
| Produsen | `BC-LAB` |
| Konsumen | `BC-BIL` |
| Tujuan bisnis | Memberi tahu Billing bahwa sebuah pemeriksaan sudah sah ditagihkan, atau bahwa sebuah kejadian klinis dibatalkan |
| Sumber kebenaran | `BC-LAB` untuk keadaan operasional; `BC-BIL` untuk seluruh akibat uang |
| Arah | Satu arah, `BC-LAB` ke `BC-BIL` |
| Pemicu | Sampel berpindah ke `Accepted`, dan pembatalan atas sampel yang pernah `Accepted` |
| Idempotensi | **Wajib.** Penetapan layak yang diulang tidak boleh menggandakan kelayakan tagih. Sudah terbukti pada `#PenetapanLayakDiulang_TidakMenggandakanTagihan@c87d9c0` |
| Perilaku saat gagal | Fakta memiliki status penyaluran tersendiri: `Pending`, `Dispatched`, `Rejected`, `OutcomeUnknown`, `SuppressedNoPriorCharge` — `ClinicalMilestoneFactEnums.cs@c87d9c0` |
| Rekonsiliasi | Status `OutcomeUnknown` menyatakan hasil belum diketahui, dan **bukan** berarti berhasil maupun gagal. Fakta bertanda itu wajib direkonsiliasi |

**Batas yang tidak boleh dilanggar.** Isi fakta memuat kejadian, identitas sumber, dan salinan
tarif saat kejadian. Ia **tidak** memuat keputusan tagihan, tidak memuat status pembayaran, dan
tidak memuat pembalikan. `LAB-INH-010` dan `LAB-INH-012`.

### `INT-02` sampai `INT-04` — dirujuk, bukan diintegrasikan

| Batas | Sifat |
|---|---|
| `BC-LAB` ke `BC-REG` | Pembacaan langsung atas kunjungan yang sudah ada. Bukan integrasi asinkron |
| `BC-LAB` ke `BC-MD` | Pembacaan katalog pemeriksaan dan tarif, disertai penyimpanan salinan sesaat |
| `BC-LAB` ke `BC-PLAT` | Pemeriksaan kewenangan per aksi saat permintaan datang |

**Integrasi eksternal.** Tidak ada. `LAB-DEC-005` menyatakan Rilis 1 tidak menyambung ke alat
laboratorium. Tidak ada kontrak pihak ketiga yang dirancang maupun diasumsikan.

---

## K. Dampak Billing

**Klasifikasi: berdampak pada charge.**

| Kejadian | Akibat finansial | Pemilik keputusan |
|---|---|---|
| Sampel dinyatakan layak | Pemeriksaan menjadi sah ditagihkan | `BC-BIL` |
| Sampel ditolak | Secara bawaan tidak ada tagihan pemeriksaan | `BC-BIL` |
| Pembatalan sebelum layak | Tidak ada tagihan pemeriksaan | `BC-BIL` |
| Pembatalan setelah layak | Tagihan **tidak** hilang otomatis; Billing menentukan pembatalan, tagihan sebagian, atau penyesuaian | `BC-BIL` |
| Ambil ulang karena kesalahan internal | Tidak menambah tanggungan pasien secara otomatis | `BC-BIL` |

**Contoh yang menunjukkan batas ini bekerja.**

> Pesanan pasien Andi berisi tiga pemeriksaan: Darah lengkap Rp200.000, Fungsi hati
> Rp150.000, Urin lengkap Rp100.000. Dua dinyatakan layak, Urin lengkap ditolak karena volume
> kurang. Yang diserahkan ke Billing adalah dua kejadian kelayakan tagih senilai Rp350.000,
> bukan Rp450.000. Laboratorium **tidak** menghitung, tidak menjumlahkan untuk ditagihkan, dan
> tidak memutuskan apa pun soal uangnya — ia hanya menyerahkan dua kejadian beserta salinan
> tarifnya. Diuji pada `#DuaKomponenLayakSatuDitolak_MenagihTigaRatusLimaPuluhRibu@c87d9c0`.

---

## L. Dampak Keselamatan Klinis

**Klasifikasi: relevan terhadap keselamatan.**

| Aspek | Kenapa relevan | Batas yang dibuat eksplisit |
|---|---|---|
| Identitas sampel | Sampel tertukar berarti pasien menerima hasil milik orang lain | Setiap sampel punya barcode sendiri dan penelusuran pasti ke pesanan, kunjungan, dan pasien. Barcode tidak menggantikan tautan data, dan tidak memuat identitas pasien |
| Kelayakan sampel | Sampel tidak layak yang tetap dikerjakan menghasilkan angka yang salah | Penerimaan dan penetapan kelayakan dipisah tegas. Penolakan wajib beralasan terkendali |
| Ambil ulang | Sampel pengganti yang tidak tertaut menyulitkan penelusuran saat terjadi masalah | Sampel lama tetap terlihat dan tertaut ke penggantinya |
| Batas kritis | Angka ini menentukan kapan pasien dinyatakan dalam bahaya | Perubahannya memerlukan persetujuan klinis dan seluruhnya berriwayat |
| Bentuk hasil | Hasil kualitatif yang diketik bebas tidak dapat dinilai kritis oleh sistem | Pemeriksaan berbentuk pilihan hanya menerima nilai dari daftar yang sah |

**Keputusan keselamatan yang belum selesai.** `LAB-SIGN-001` — tanda tangan klinis atas
`LAB-DEC-003`, `LAB-DEC-004`, dan `LAB-DEC-007`. Ketiganya mengikat slice yang **tidak**
dirancang di sini, sehingga tidak menghalangi arsitektur scope ini.

---

## M. Gap Arsitektur

### `DEC-LAB-008` — Apakah satu wadah fisik dapat melayani beberapa pemeriksaan? — **SUDAH DITUTUP**

| Field | Isi |
|---|---|
| Status bukti | `MISSING` saat ditemukan, kini **`CONFIRMED`** |
| Dampak | `BLOCKING` saat ditemukan, kini **tertutup** |
| Ditutup oleh | **`LAB-DEC-024`** pada 2026-09-01, `grill-me` closure pass putaran ketiga |
| Keputusan | **Wadah fisik dipisahkan dari pemeriksaan terpesan.** Satu wadah = satu barcode = satu keputusan layak atau tolak, dan dapat melayani beberapa pemeriksaan. Kelayakan tagih tetap terbit per pemeriksaan. Penolakan berlaku serentak bagi seluruh pemeriksaan pada wadah itu |
| Pemilik keputusan | Yoga Aji Pratama |

Uraian di bawah dipertahankan sebagai rekam jejak mengapa gap ini ditemukan dan apa
konsekuensinya, agar penilaian berikutnya tidak mengulang analisis yang sama.

**Bukti keadaan saat ini.** Satu baris sampel membawa **tepat satu** jenis pemeriksaan, punya
**barcode sendiri**, punya keputusan layak atau tolak **sendiri**, dan menghasilkan **satu baris
tagihan sendiri**. Terbukti pada `TrxLabSpecimen.ProcedureId@c87d9c0` dan pada pengujian
`#DuaKomponenLayakSatuDitolak_MenagihTigaRatusLimaPuluhRibu@c87d9c0`, yang membuat tiga sampel
terpisah untuk tiga pemeriksaan lalu menyatakan dua layak dan satu ditolak.

**Kenapa ini menjadi masalah.** Dalam pengujian itu, ketiga pemeriksaan memang memakai wadah
yang berbeda: darah dengan tabung EDTA, fungsi hati dengan tabung serum, urin dengan wadah
urin. Modelnya tampak benar.

Masalahnya muncul ketika **dua pemeriksaan berbagi satu wadah fisik yang sama**. Contoh yang
lazim setiap hari:

> Fungsi hati dan fungsi ginjal keduanya diperiksa dari **satu tabung serum yang sama**.
> Perawat menusuk pasien sekali, mengisi satu tabung.

Dengan model sekarang, keadaan itu memaksa dua baris sampel dengan dua barcode berbeda untuk
satu tabung. Akibatnya:

| Akibat | Penjelasan |
|---|---|
| Pelabelan | Petugas harus menempelkan dua label pada satu tabung, atau memilih salah satu. Keduanya membuka peluang tertukar |
| Penolakan | Bila serum tabung itu keruh dan tidak layak, kenyataannya **kedua** pemeriksaan gagal serentak. Model sekarang mengizinkan menolak satu dan menerima yang lain — sesuatu yang tidak mungkin terjadi secara fisik |
| Ambil ulang | Satu penusukan ulang seharusnya menggantikan kedua pemeriksaan sekaligus. Model sekarang memperlakukannya sebagai dua penggantian terpisah |

**Usulan dekomposisi, berstatus `PROPOSED` dan bukan keputusan.** Pisahkan dua konsep yang saat
ini menyatu:

| Konsep | Peran | Satuan |
|---|---|---|
| **Wadah Fisik** (`LAB-DC-003`) | Wadah nyata berisi bahan dari pasien | Satu barcode, satu pengambilan, satu keputusan layak atau tolak |
| **Pemeriksaan Terpesan** (`LAB-DC-002`) | Jenis pemeriksaan yang diminta | Satu tarif, satu baris tagihan, dan kelak satu hasil |

Hubungannya satu sampel melayani banyak pemeriksaan. Kelayakan tagih tetap terbit **per
pemeriksaan**, dipicu oleh dinyatakan layaknya sampel yang menopangnya — tetap sesuai
`LAB-INH-009`.

**Kenapa ini harus diputuskan sekarang, bukan nanti.** Hasil pemeriksaan pada slice `S4`
melekat pada **pemeriksaan**, bukan pada wadah. Bila pemisahan ini diputuskan setelah tabel
hasil dibangun, perbaikannya menyentuh hasil pasien yang sudah tersimpan — jauh lebih mahal dan
berisiko daripada memutuskannya sekarang, ketika belum ada satu baris hasil pun.

**Bagaimana ini akhirnya diputuskan.** Pemilik modul memilih memisahkan kedua konsep, sesuai
usulan dekomposisi di atas. Aturan lengkapnya ada pada `00-interview-decisions.md#BR-20`.
Konsekuensi yang tercatat: keputusan layak atau tolak berpindah dari pemeriksaan ke wadah, dan
penolakan sebagian atas satu wadah tidak lagi mungkin dilakukan.

**Satu hal yang wajib diperiksa sebelum dikerjakan.** Perubahan ini menyentuh struktur data yang
sudah berjalan. Bukti `CAP-21` menunjukkan frontend Laboratorium masih nol, sehingga kemungkinan
besar belum ada data pasien sungguhan yang harus dipindahkan — tetapi itu **dugaan, bukan
bukti**. Diverifikasi lewat `LAB-OPEN-012`.

### Gap yang dibawa dari tahap sebelumnya

| ID | Isi | Slice terdampak | Dirancang di sini? |
|---|---|---|---|
| `LAB-SIGN-001` | Tanda tangan klinis | `S4`, `S5`, `S6` | Tidak |
| `LAB-AMD-001` | Amandemen `rawat-jalan` | `S1b` | Tidak |
| `LAB-COORD-001` | Kepemilikan pemberitahuan | `S5`, `S8` | Tidak |
| `LAB-COORD-002` | Jenis dokumen klinis baru | `S6`, `S9` | Tidak |

---

## N. Kesiapan Arsitektur

**`DOMAIN_ARCHITECTURE_READY`** untuk keenam slice.

### Slice yang siap

| Slice | Nama | Keterangan |
|---|---|---|
| `S1a` | Penandaan cito pada pesanan | Melekat pada pesanan. Tidak pernah tersentuh `DEC-LAB-008` |
| `S2` | Siklus hidup wadah dan pemeriksaan | **Baru terbuka** oleh `LAB-DEC-024`. Satuan keputusan kelayakan kini jelas: wadah |
| `S3` | Batas nilai dan batas kritis | Menempel pada jenis pemeriksaan milik `BC-MD`. Tidak pernah tersentuh `DEC-LAB-008` |
| `S7` | Daftar kerja dan pemantauan keterlambatan | **Baru terbuka.** Satuan pekerjaan kini dapat ditetapkan tanpa menebak |
| `S10` | Fakta kelayakan tagih | **Baru terbuka.** Fakta terbit per pemeriksaan, dipicu layaknya wadah yang menopangnya |
| `S11` | Master alasan penolakan sampel | Data rujukan mandiri. Tidak pernah tersentuh `DEC-LAB-008` |

Keenamnya boleh diteruskan ke `design-business-module`.

### Yang tetap berada di luar scope ini

`S1b`, `S4`, `S5`, `S6`, `S8`, dan `S9` **tidak** dirancang di dokumen ini dan tetap terblokir
oleh `LAB-SIGN-001`, `LAB-AMD-001`, `LAB-COORD-001`, dan `LAB-COORD-002`. Keempat blocker itu
memerlukan pihak di luar modul Laboratorium.

### Peringatan pelaksanaan

`LAB-DEC-024` mengubah struktur data yang sudah berjalan di produksi. Arsitektur ini menyatakan
**maksud bisnisnya**, bukan izin mengubah kode. Sebelum perubahan dikerjakan, `LAB-OPEN-012`
wajib dijawab: berapa banyak data laboratorium yang benar-benar sudah terisi. Selama belum
dijawab, yang berjalan di produksi tidak boleh disentuh.

---

## Handoff

### Ke `design-business-module`

| Field | Nilai |
|---|---|
| Modul | `laboratorium` |
| Slice yang diserahkan | `S1a`, `S2`, `S3`, `S7`, `S10`, `S11` |
| Kesiapan requirement | `PARTIALLY_READY` — `LAB-RCG-001` rev 2 |
| Revision arsitektur | `LAB-DA-001` rev 2 |
| Kesiapan arsitektur | **`DOMAIN_ARCHITECTURE_READY`** untuk keenam slice |
| Decision ID yang mengikat | `LAB-DEC-013`, `LAB-DEC-009` (`S1a`); `LAB-INH-002`, `LAB-INH-005`, `LAB-INH-008`, `LAB-DEC-024` (`S2`); `LAB-DEC-006`, `LAB-DEC-018`, `LAB-DEC-021`, `LAB-DEC-023` (`S3`); `LAB-DEC-013` (`S7`); `LAB-INH-009` sampai `LAB-INH-012`, `LAB-DEC-024` (`S10`); `LAB-DEC-019` (`S11`) |
| Blocker yang belum selesai | `LAB-SIGN-001`, `LAB-AMD-001`, `LAB-COORD-001`, `LAB-COORD-002` — tidak satu pun menyentuh keenam slice ini |
| Peringatan yang wajib dibawa | `LAB-OPEN-012` — jumlah data laboratorium yang sudah terisi belum diverifikasi. `LAB-DEC-024` mengubah struktur data yang sudah berjalan |
| Source SHA | BE `c87d9c0`; FE `688daff90` |
| Baseline rujukan | Tidak dipakai |

### Ke `grill-me`

| Field | Nilai |
|---|---|
| Status | **Selesai untuk scope ini.** `DEC-LAB-008` ditutup `LAB-DEC-024` pada 2026-09-01 |
| Kapan dipanggil lagi | Setelah `LAB-SIGN-001`, `LAB-COORD-001`, `LAB-COORD-002`, atau `LAB-AMD-001` dijawab pihak berwenang |

### Ke `trace-existing-capabilities`

| Field | Nilai |
|---|---|
| Alasan | `LAB-DEC-024` mengubah disposisi `CAP-02` pada capability map: siklus hidup sampel tidak lagi `Ready to reuse` untuk arsitektur target, melainkan `Extend` berstruktur |
| Kapan | Sebelum `plan-module-delivery`, atau bila backend bergerak dari `c87d9c0` |

---

## Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 17 | 2026-12-16 | **Pembukuan persetujuan `S6-1`.** Yoga Aji Pratama menyetujui kelima kontrak `S6-1` dan keenam belas butir `02-backend-architecture.md` 38.10 (*"saya setujui lanjutkan"*); dengan itu usulan `ARCH-GAP-LAB-37`, `38`, `39`, `42`, `43` diputus seperti diusulkan. `40` dan `41` tetap terbuka. Aggregate, invariant, dan kesiapan A13 tidak berubah. | `draft` |
| 16 | 2026-12-16 | **`S6-1` koreksi ganti nilai sesudah rilis dirancang** (bagian A13), dari decisions rev 159 (amendment pass putaran 43 dan closure pass putaran 44, `LAB-DEC-340`..`353`, BR-162 beserta amandemen, `AC-417`..`AC-430`) dan capability map rev 14 (`CAP-P43-01`..`28`). **Aggregate baru `AGG-LAB-06` Pengajuan Koreksi Hasil**; **Versi Hasil** menjadi anggota `AGG-LAB-01`; konsep `LAB-DC-100`..`105`, perluasan `LAB-DC-088`, `089`, versi dokumen A10, `LAB-DC-057`; invariant `INV-102`..`INV-116`, `INV-89` diamandemen `INV-110` (kejadian kritis per versi); `INT-08` diperluas (rekam medis, `LAB-COORD-027`), `INT-12` dipakai ulang. `ARCH-GAP-LAB-12`, `27`, `35` ditutup; `ARCH-GAP-LAB-37`..`43` (nol memblokir; 37, 38, 39, 43 usulan). Nol dampak tagihan; relevan keselamatan. `DOMAIN_ARCHITECTURE_READY` | `draft` |
| 15 | 2026-12-10 | **`S5` nilai kritis dan pelaporannya dirancang** (bagian A12), dari decisions rev 156 (amendment pass putaran 41 dan closure pass putaran 42, `LAB-DEC-326`..`338`, BR-161 beserta amandemennya) dan capability map rev 13 (`CAP-P41-01`..`25`). **Aggregate baru `AGG-LAB-05` Kejadian Kritis**; *nilai kritis* tetap penilaian (penanda pada hasil), *kejadian* menjadi benda berlifecycle turunan. `LAB-DC-088`..`099`, `INV-89`..`INV-101` (`INV-28` digantikan sejauh Mikrobiologi), `INT-12` pusat pemberitahuan HR, `INT-13` DPJP Rawat Inap, `ARCH-GAP-LAB-30`..`36` (nol memblokir; 31 dan 32 usulan). `DOMAIN_ARCHITECTURE_READY` | `draft` |
| 14 | 2026-12-10 | **`S4e` validasi dan rilis Patologi Anatomi dirancang** (bagian A11), dari decisions rev 153 (amendment pass putaran 40, `LAB-DEC-318`..`323`, BR-160). Nol entity baru: fakta pengesahan pada laporan (`LAB-DC-084`), stempel rilis pemeriksaan PA (`LAB-DC-085`), butir antrean laporan (`LAB-DC-086`), isi dokumen hasil PA (`LAB-DC-087`). `INV-82`..`INV-88`. `ARCH-GAP-LAB-27`..`29` tidak memblokir. `DOMAIN_ARCHITECTURE_READY` | `draft` |
| 13 | 2026-11-27 | **`S17-1` penyerahan hasil kepada pasien dirancang** (bagian A10), dari `LAB-RCG-001` rev 16 (0J.8–0J.9) atas decisions rev 147 dan capability map rev 11. **Aggregate baru `AGG-LAB-04` Dokumen Hasil untuk Pasien** — satu per order, versi berurutan (hari ini hanya versi 1; versi berikutnya dari `S6`), token acak per versi, arsip privat per versi, persetujuan penyerahan per versi, catatan pengiriman tak-berubah. Tidak dimasukkan ke `AGG-LAB-01` karena lifecycle-nya mulai sesudah *Selesai* dan pesanan sudah membesar. **Gerbang satu rumus** (`INV-73`): berlaku + *Selesai* + disiplin aktif + (tanpa sensitif atau disetujui). Setelan aktivasi per disiplin dan daftar pemeriksaan sensitif milik Lab. Angka *Terkirim* dan *Perlu kirim ulang* turunan. Rujukan baca ke data induk pasien diperluas (nomor WhatsApp, tanggal lahir). Tiga kewenangan baru; nol dampak billing; tujuh gap `NON_BLOCKING` (`ARCH-GAP-LAB-20`..`26`). Menggantikan rancangan bagian 13 arsitektur backend dengan mempertahankan intinya. BE `693941d5`, FE `48680f6de` | `draft` |
| 12 | 2026-11-25 | **`S20-1` penjadwalan ulang pemeriksaan, sisi Laboratorium** (bagian A9), dari `LAB-RCG-001` revision 14 bagian 0I. `AGG-LAB-01` diperluas: value object Tanggal Rencana Pemeriksaan (`LAB-DC-066`), entity riwayat Peristiwa Jadwal Ulang (`LAB-DC-067`), pandangan turunan Kelayakan Jadwal Ulang (`LAB-DC-068`, satu rumus untuk penjaga dan penanda) dan Penanda Terlewat (`LAB-DC-069`). Context `BC-MCU` dicatat pertama kali sebagai hubungan **baca** (`LAB-DC-070`); hubungan baca `BC-REG` diperluas ke status kunjungan. Invariant `INV-61`..`INV-69`. Nol status baru, nol integrasi, nol dampak billing; keselamatan klinis relevan dengan batas eksplisit (A9.13). Gap tidak memblokir: `ARCH-GAP-LAB-17` (penempatan fisik riwayat), `ARCH-GAP-LAB-18` (layar basi), `ARCH-GAP-LAB-19` (`LAB-OPEN-056`, di luar scope). **`DOMAIN_ARCHITECTURE_READY`**; handoff A9.16 | `draft` |
| 11 | 2026-10-20 | **`S16b-1` Laporan Pembatalan dan `S16b-2` Statistik Pesanan dirancang** (bagian A8), menurunkan `LAB-RCG-001` revision 13 bagian 0H dan `LAB-DEC-230`..`249`. **Nol konsep tersimpan:** dua `ADAPTER/VIEW` (`LAB-DC-063`, `LAB-DC-064`); `LAB-DC-065` Permintaan Pemeriksaan **dibukukan** (sudah ada). **Hubungan baca baru** `BC-LAB` → `BC-REG`/`BC-MD`/data pasien, hanya baca — mengamandemen kalimat A7.3. `INV-58` satu baris per peristiwa, `INV-59` satu definisi hitung bersama Beranda, `INV-60` alasan wajib setiap pembatalan. Batas privasi Laporan Pembatalan (A8.12). Gap `ARCH-GAP-LAB-14` (jejak membuka laporan berisi pasien, usulan), `15` (`Draft` teoretis), `16` (permintaan order batal tetap `Ordered`). Bukti BE `4d3e4f98`, FE `7fb1e1d3e`, decisions rev 115, capability map rev 9 | `draft` |
| 10 | 2026-09-25 | **`S16a` tiga laporan operasional dirancang** (bagian A7), menurunkan `LAB-RCG-001-r11` bagian 0F dan `LAB-DEC-159`/`160`. **Nol konsep tersimpan:** ketiga laporan `ADAPTER/VIEW` (`LAB-DC-060`..`062`) plus satu `VALUE_OBJECT` Periode Laporan (`LAB-DC-059`) yang memakai ulang `LabQueryDateRange` dan tanggal operasional **WIB**. Tiga invariant arti: `INV-55` hitung pada tanggal rilis, `INV-56` penolakan per keputusan kelayakan, **`INV-57` TAT memakai titik mulai `ChargeEligibleAt` yang sama dengan daftar pantau cito** — diverifikasi pada kode, nilainya sama dengan `DecidedAt` wadah. Pengambilan ulang membuat pemeriksaan baru, sehingga TAT mulai dari wadah pengganti — sesuai bunyi `LAB-DEC-159`. Tiga usulan tidak memblokir `ARCH-GAP-LAB-11`..`13`. **`INV-54`** (penyelesaian pesanan, `LAB-DEC-154`) dibukukan sesuai usulan `02-backend-architecture.md` 22.0. Impact scan: BE `84383f64` (73 commit) dan FE `2083ff36a` (38 commit), nol berkas source Laboratorium. **`DOMAIN_ARCHITECTURE_READY`**; siap ke `design-business-module` | `draft` |
| 9 | 2026-09-25 | **`S4d-1` validasi dan rilis Mikrobiologi dirancang** (bagian A6), menurunkan `LAB-RCG-001-r9` bagian 0D. **A6 memperluas A5, tidak menyalinnya.** **Nol konsep, nol aggregate, nol relasi baru** — `LAB-DC-051`..`058` berlaku apa adanya, dengan kode kewenangan Mikrobiologi dan daftar alasan yang **sama** lintas disiplin. **Dua invariant baru:** `INV-52` menolak validasi dan rilis hasil `Sementara` sampai `DEC-LAB-020` dijawab; `INV-53` menegaskan hasil berstruktur — status temuan, isolat, antibiogram — disahkan sebagai **satu** kesatuan, bukan per isolat. **Satu usulan:** `ARCH-GAP-LAB-10` — hasil **tanpa** kualifikasi diperlakukan bukan `Sementara`, sebab ruas itu sengaja opsional (`r10` 12.2); disarankan ikut ditanyakan bersama `DEC-LAB-020`. **Satu perbedaan makna dijaga:** *Definitif* adalah kualifikasi isi hasil, *Tervalidasi*/*Dirilis* adalah pengesahan — dan rilis **tidak** mengirim apa pun kepada pasien (`LAB-OPEN-029` tetap terpisah). `DOMAIN_ARCHITECTURE_READY` untuk desain saja; `S4d-2` dan `S4e` tidak dirancang | `draft` |
| 8 | 2026-09-24 | **`S4` validasi dan rilis Patologi Klinik dirancang** (bagian A5), menurunkan `LAB-RCG-001-r8` bagian 0C. **Nol aggregate baru, nol status baru.** Delapan konsep (`LAB-DC-051`..`058`) dan tiga domain event — `LAB-DC-058` alasan pengecualian empat mata ditambahkan pada hari yang sama sesudah pemeriksaan ulang terhadap `LAB-DEC-003` menemukan jalur pengecualian **nyata** pada rilis malam hari; sebelas invariant (`INV-41`..`51`). **Dua context yang sudah ada disebut untuk pertama kali:** `BC-HR` sebagai upstream penunjukan kewenangan — Laboratorium hanya membaca, dan **fail-closed** bila datanya kosong — serta `BC-MRC` sebagai downstream dokumen hasil. **`ARCH-GAP-LAB-05` ditinjau ulang** seperti yang dimintanya sendiri: validasi dan rilis cukup dijaga per pemeriksaan, sehingga gap itu menyempit. **Dua gap baru:** `ARCH-GAP-LAB-08` lima usulan yang wajib ditandai usulan, dan `ARCH-GAP-LAB-09` pembatalan sesudah rilis yang ditolak. **Pemeriksaan kelengkapan 2026-09-25** — sesi 2026-09-24 terhenti sebelum A5 diperiksa terhadap kontrak — menyambungkan `LAB-DC-058` ke relasi dan audit, menambah dua usulan pada `ARCH-GAP-LAB-08` (pengelola daftar alasan pengecualian, bunyi penanda rangkap pemvalidasi–perilis), dan **membetulkan rujukan `ARCH-GAP-LAB-09`**: penolakannya diturunkan dari `LAB-DEC-138`/`007`/`063`, bukan `DEC-LAB-014`, dan ketegangannya dengan `LAB-DEC-049` kini tercatat. `DOMAIN_ARCHITECTURE_READY` **untuk desain saja** — pemakaian nyata tertahan `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, dan `LAB-COORD-016` | `draft` |
| 7 | 2026-09-18 | **`S4c` dirancang ulang seluruhnya sesudah bukti `LAB-EVD-003`** — ditulis sebagai bagian **A4**, dan A3 dicabut sejauh menyangkut `S4c`. **Delapan konsep, sembilan invariant baru, nol aggregate baru.** **Satu penilaian revision 6 saya cabut sendiri, dan alasannya pantas disimpan:** laporan Patologi Anatomi dinilai `VALUE_OBJECT` atas tiga alasan — ketiga bagiannya selalu utuh, nol yang menunjuk kepadanya, dan ia berubah sebagai satu kesatuan. **Ketiganya gugur** oleh bukti baru: ruasnya bukan tiga melainkan sampai lima belas dan mana yang wajib bergantung kategori; nilai parameter kini menunjuk kepadanya dan ditambah-kurangi satu per satu; dan ia punya **lifecycle sendiri** — difinalkan, dibuka kembali, difinalkan lagi. **Sesuatu yang punya lifecycle dan punya yang menunjuk kepadanya adalah entity.** Penilaian revision 6 benar terhadap bukti saat itu; buktinya yang bertambah. **Yang paling dijaga pada revision ini satu kata:** `Final` **bukan** rilis. Ia dicatat sebagai fakta `FinalizedAt`/`FinalizedByUserId`, dan `INV-36` menegakkan nol status lifecycle. Bila `Final` diartikan rilis, `LAB-DEC-003` yang melarang pengisi merilis hasilnya sendiri akan bertabrakan dengan `LAB-DEC-090` yang menetapkan pengisi hasil PA adalah Dokter Lab — **pada orang yang sama**. **`INV-38` menolak dua kolom yang diminta artifact:** Waktu Issued dan Waktu Efektif **nol disimpan**, keduanya diturunkan dari `FinalizedAt` dan `LabSpecimen.CollectedAt`. **Dua gap baru dicatat apa adanya:** `ARCH-GAP-LAB-06`, `AGG-LAB-01` membesar lagi oleh empat konsep transaksional dan wajib ditinjau saat `S4d`/`S4e` dirancang; dan `ARCH-GAP-LAB-07`, konteks klinis menyentuh **alur pemesanan yang sudah berjalan** — bukan penahan, tetapi biayanya nyata dan tidak boleh ditemukan saat implementasi. **Empat pengecualian pada handoff seluruhnya BAGIAN, bukan slice:** gambar, HL7, cetak bilingual, dan Informasi Specimen. Laporan PA tetap utuh dan dapat dipakai patolog tanpa satu pun di antaranya | `draft` |
| 6 | 2026-09-18 | **`S4b` naik `DOMAIN_ARCHITECTURE_READY` sesudah `LAB-DEC-084` menutup `DEC-LAB-015` pada hari yang sama.** Organisme dan antibiotik menjadi **dua data induk terkendali milik `BC-LAB`**, berprefix `Lab` mengikuti `LAB-OPEN-021`. `LAB-DC-041` dan `LAB-DC-042` memperoleh pemilik, identitas, dan invariant; relasi isolat→organisme dan kepekaan→antibiotik menjadi **wajib**, pengetikan bebas ditolak. Dua invariant ditambahkan: `INV-30` menolak teks bebas, dan `INV-31` menyatakan data induk yang dinonaktifkan tidak dapat dipakai pada baris **baru** tetapi **tidak mengubah** baris lama — pola yang sama dengan penunjuk batas nilai pada `S4a`, dan alasannya sama: hasil yang sudah terjadi tidak boleh berubah karena data induknya diperbarui. **Penempatan kedua data induk di dalam `BC-LAB` diberi pembelaan tersendiri** supaya tidak terbaca sebagai duplikasi data induk bersama: nol pemilik tandingan yang disaingi — sistem belum punya keduanya di mana pun — dan panel antibiotik uji kepekaan memang milik laboratorium secara domain, bukan formularium farmasi. **Satu pekerjaan diwajibkan ikut ke blueprint:** dua data induk baru **beserta cara mengisinya**, ditulis tegas karena `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan data induk tanpa endpoint tulis adalah kegagalan yang sudah berulang dua kali di modul ini. **Verdict naik menjadi `DOMAIN_ARCHITECTURE_READY`**, dan kedua slice diserahkan ke `design-business-module`. Yang dikecualikan tinggal **satu bagian, bukan satu slice**: gambar hasil Patologi Anatomi, menunggu `DEC-LAB-016`. Riwayat penilaian `S4b` pada revision 5 **sengaja dipertahankan** di A3.16 — urutannya bermakna, dan menghapusnya akan menghilangkan pelajarannya | `draft` |
| 5 | 2026-09-18 | **Perluasan untuk `S4b` dan `S4c`, dua slice pertama dari bagian hasil yang lolos gerbang** — ditulis sebagai bagian **A3**. Tujuh konsep ditambahkan, **nol bounded context baru**, **nol aggregate baru**, dan **nol status baru** — yang terakhir konsekuensi langsung `LAB-DEC-080`. **Keputusan pemodelan yang paling menentukan:** laporan Patologi Anatomi dimodelkan sebagai `VALUE_OBJECT`, bukan entity, sebab ketiga bagiannya wajib terisi, nol konsep lain menunjuk kepadanya, dan ia berubah sebagai satu kesatuan; sedangkan isolat mikrobiologi dan kepekaan antibiotik **memang** entity, sebab barisnya ditambah dan dikurangi satu per satu. **Satu kata diberi peringatan tersendiri:** BR-23 menyebut *"status `Normal`/`Positif`/`Negatif`"*, dan itu **bukan** status lifecycle melainkan **nilai hasil** — ia tidak bertentangan dengan `LAB-DEC-080`, dan dinamai ulang menjadi **status temuan** supaya tidak disalahartikan. **Verdict-nya `DOMAIN_ARCHITECTURE_PARTIAL`, dan itu koreksi ketiga atas gerbang `r7`:** `S4c` `READY` dan berdiri sendiri; **`S4b` `BLOCKED`** oleh `DEC-LAB-015` — BR-23 menyebut *"organisme per bakteri, antibiotik"* tanpa pernah menyatakan apakah keduanya **data induk terkendali**, dan tanpa itu identitas konsep intinya hanya dapat ditebak. Bila teks bebas, satu kuman akan tertulis empat cara dan **antibiogram rumah sakit mustahil disusun** — alasan yang sama persis dengan yang dipakai `LAB-DEC-082`. `S4c` tidak terkena hal itu karena **narasi tidak menunjuk data induk apa pun**. **Dua gap lain dicatat apa adanya:** `DEC-LAB-016` — gambar patologi adalah data klinis yang dapat mengidentifikasi pasien, sedangkan pola penyimpanan berkas yang ada di platform berupa `SaveFileAsync` privat per area di atas `IWebHostEnvironment`, nol layanan bersama; dan `ARCH-GAP-LAB-04` — hasil mikrobiologi **tidak punya cara menyatakan dirinya lengkap**, sebab biakan dibaca bertahap berhari-hari, dan itulah **biaya `LAB-DEC-081` yang baru terlihat di meja arsitektur**. Bagian gambar `S4c` dikecualikan dari handoff | `draft` |
| 4 | 2026-09-01 | `DEC-LAB-009` ditutup `LAB-DEC-035` dan `DEC-LAB-010` ditutup `LAB-DEC-036`. `S13b` terbuka, sehingga seluruh scope menjadi `DOMAIN_ARCHITECTURE_READY`. `LAB-DC-031` Sumber Rujukan berubah dari `UNRESOLVED` menjadi data induk global milik `BC-MD` | `draft` |
| 3 | 2026-09-01 | Perluasan untuk `S13`, `S14`, `S15` setelah bukti lapangan diadopsi. Enam konsep ditambahkan, lima di antaranya tanpa tabel baru. Tiga invariant baru. Dua batas integrasi baru. Dua gap ditemukan: `DEC-LAB-009` tempat sumber rujukan, `DEC-LAB-010` penanda disiplin pada jenis pemeriksaan. `S13b` terblokir | `draft` |
| 2 | 2026-09-01 | `DEC-LAB-008` ditutup `LAB-DEC-024`: wadah fisik dipisahkan dari pemeriksaan terpesan. `S2`, `S7`, dan `S10` terbuka sehingga keenam slice kini `DOMAIN_ARCHITECTURE_READY`. Katalog konsep dan bahasa domain disesuaikan. Peringatan `LAB-OPEN-012` dibawa ke hilir | `draft` |
| 1 | 2026-09-01 | Arsitektur domain pertama untuk enam slice yang dikirim gerbang requirement. Lima bounded context dipetakan, 14 konsep domain dikatalogkan, tiga aggregate ditetapkan dengan 19 invariant. Gap `DEC-LAB-008` ditemukan: wadah fisik dan pemeriksaan terpesan menyatu dalam satu konsep. Tiga slice dinyatakan siap, tiga berhenti | `draft` |
