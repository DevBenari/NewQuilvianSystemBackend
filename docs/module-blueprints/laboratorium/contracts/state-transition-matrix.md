# State Transition Matrix — Modul Laboratorium

| Field | Value |
|---|---|
| Contract version | `LAB-STATE-v1` |
| `r11` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-20** — bagian 13: syarat alasan pada transisi batal pemeriksaan dan wadah; nol status, nol transisi baru |
| `r13` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-11-27** — *"Setujui semua (Recommended)"* atas pertanyaan persetujuan sesudah *"lanjutkan"* — keempat kontrak `S17-1`, kedua belas butir `02-backend-architecture.md` 34.10, dan butir frontend F-1 (a)/F-2 (a) |
| Revision | **`r16` — `approved`** 2026-12-16, bagian 18 (pengajuan koreksi, versi hasil, kejadian *digantikan koreksi*, dokumen pasien versi n+1; nol status pesanan/pemeriksaan baru, `S6-1`). Sebelumnya: **`r15` — `approved`** 2026-12-10, bagian 17 (penanda kritis, keadaan turunan kejadian kritis, percobaan pemberitahuan, pengajuan nilai keselamatan; nol status pesanan baru, `S5`). Sebelumnya: **`r14` — `approved`** 2026-12-10, bagian 16 (keadaan turunan laporan PA, `S4e`). Sebelumnya: **`r13` — `approved`** 2026-11-27, bagian 15 (lifecycle versi dokumen, persetujuan, aktivasi; nol status pesanan baru). Sebelumnya: **`r12` — `approved`** 2026-11-25, bagian 14 (tindakan *Jadwal Ulang* tanpa perpindahan status). Sebelumnya: **`r11` `approved`** 2026-10-20 bagian 13; **`10` — `approved`** 2026-10-08, bagian 12 (syarat Proses dilonggarkan bagi rawat inap/IGD) — disetujui Yoga Aji Pratama lewat `LAB-REQ-020`. Sebelumnya: **`9` — `approved`** 2026-10-08, bagian 11 (Proses wajib lolos pembayaran) — disetujui Yoga Aji Pratama lewat `LAB-REQ-019`. Sebelumnya: **`8` — `approved`** 2026-10-07, bagian 10 (Konfirmasi juga sah pada `Accepted`; Proses wajib terkonfirmasi) — disetujui Yoga Aji Pratama. Sebelumnya: **`7` — `approved`** 2026-09-25, bagian 9 (penjaga penyelesaian order) — disetujui Yoga Aji Pratama. Sebelumnya: **`6` — `approved`** 2026-09-25, bagian 8 (`S4d-1` Mikrobiologi) — disetujui Yoga Aji Pratama. Sebelumnya: **`5` — `approved`** 2026-09-25, bagian 7 (`S4`: Tervalidasi dan Dirilis sebagai keadaan turunan). Terakhir `approved`: `4` — **`approved`** 2026-09-24, bagian 6 |
| `r10` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-08** — *"setuju keenam butir"* atas `LAB-REQ-020`, keenam butir |
| `r9` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-08** — *"Setuju ketujuh butir"* atas `LAB-REQ-019`, ketujuh butir |
| Status | `approved` — `r2` dikunci 2026-09-02; **amandemen `r3` disetujui pemilik modul 2026-09-15** lewat `LAB-DEC-061` dan `LAB-DEC-063` |
| Isi amandemen `r3` | **Status `Confirmed` masuk sebagai status pesanan antara `Requested` dan `Accepted`**, beserta konfirmator, waktu konfirmasi, dan dokter pemeriksa. Konfirmasi hanya sah sekali. **Pembatalan dipersempit** menjadi hanya sah pada `Requested` dan `Confirmed`, dan wajib beralasan. Jalur `Requested` → `Accepted` **tidak dicabut** — lihat bagian 1a |
| Batas penguncian | **Terkunci penuh sejak 2026-09-02.** `LAB-OPEN-021` dijawab: penamaan memakai prefix `Lab`, sehingga tidak ada lagi bagian yang dikecualikan |
| Owner | Yoga Aji Pratama |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-02 |
| Input revision | Decisions rev 20; `LAB-DA-001` rev 4 |
| Input hash | `sha256:6504b18a327b9966526bd1df8f3cb878d7f6d6519dacc1f7df16b1066729ae82` atas `00-interview-decisions.md`, dihitung 2026-09-02 |
| Scope | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15` |
| Backend SHA | `c87d9c0` |

Transisi yang **tidak sah** ikut dituliskan, bukan hanya yang sah. Tanpa itu, implementer tidak
tahu apa yang harus ditolak.

---

## 1. Pesanan Laboratorium — `LabOrderStatus`

### Transisi yang sah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Membuat pesanan | `Requested` | Dokter pemesan | Kunjungan pasien ada dan belum ditutup | `404` bila kunjungan tidak ada |
| `Requested` | Wadah pertama dinyatakan layak | `Accepted` | Turunan otomatis sistem | Ada wadah berstatus layak | — |
| `Accepted` | Mulai dikerjakan | `InProcess` | Petugas berwenang memproses | — | `409` bila status bukan `Accepted` |
| `InProcess` | Menyelesaikan | `Completed` | Petugas berwenang memproses | — | `409` bila status bukan `InProcess` |
| Selain `OnHold`, `Cancelled`, `Completed` | Menahan | `OnHold` | Petugas berwenang menahan | Status sebelumnya disimpan | `409` |
| `OnHold` | Melanjutkan | Status sebelum ditahan | Petugas berwenang menahan | Status sebelumnya diketahui | `409` bila status bukan `OnHold` |
| Selain `Cancelled`, `Completed` | Membatalkan | `Cancelled` | Petugas berwenang membatalkan | — | `409` |

### Transisi yang **tidak sah** dan wajib ditolak

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| `Completed` | Membatalkan | Pesanan yang sudah selesai tidak dapat dibatalkan | `409` |
| `Cancelled` | Menambah wadah atau pemeriksaan | Pesanan yang sudah dibatalkan tidak menerima apa pun lagi | `409` |
| `Cancelled` | Melanjutkan, menahan, memproses | Status terminal | `409` |
| `Requested` | Menyelesaikan langsung | Wajib melewati `Accepted` dan `InProcess` | `409` |
| `OnHold` | Memproses atau menyelesaikan | Wajib dilanjutkan lebih dulu | `409` |

### Penandaan cito dan duplo — **pada pemeriksaan, bukan pesanan**

`LAB-DEC-026` memindahkan penanda ini dari pesanan ke pemeriksaan terpesan. Satu pesanan boleh
memuat pemeriksaan cito dan pemeriksaan biasa sekaligus.

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Routine` | Menandai satu pemeriksaan cito | `Cito` | **Dokter pemesan pesanan itu** | Pemeriksaan belum `Voided` maupun `Cancelled` | `403` bila bukan dokter pemesan |
| `Cito` | Mengembalikan pemeriksaan ke biasa | `Routine` | Dokter pemesan | Sama seperti di atas | `403` |
| `IsDuplo = false` | Menandai dikerjakan ganda | `IsDuplo = true` | Petugas berwenang menetapkan kelayakan atau analis | Wadah penopang belum ditolak | `409` |

Setiap penandaan menyimpan `UrgencyMarkedAt` dan `UrgencyMarkedByUserId` pada baris
pemeriksaan, serta menghasilkan satu baris riwayat berlingkup `LabExamination`.

**Yang belum diputuskan:** apakah penanda cito dan duplo berdampak pada tarif. Dicatat sebagai
`LAB-OPEN-013`. Selama belum diputuskan, keduanya **tidak** mengubah salinan tarif pada baris
pemeriksaan.

---


## 1a. Amandemen `r3` — Status `Confirmed`, 2026-09-15

**Disetujui pemilik modul 2026-09-15** lewat `LAB-DEC-061`, menutup bagian `LAB-P0-002` yang
paling sering ditanyakan: di mana `Confirmed` berdiri.

### Transisi yang sah — tambahan

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Requested` | Mengonfirmasi pesanan | `Confirmed` | Petugas laboratorium berwenang mengonfirmasi | Dokter pemeriksa sudah dipilih | `409` bila status bukan `Requested` |
| `Confirmed` | Wadah pertama dinyatakan layak | `Accepted` | Turunan otomatis sistem | Ada wadah berstatus layak | — |

### Transisi yang **tidak sah** dan wajib ditolak — tambahan

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| `Confirmed` | Mengonfirmasi lagi | Konfirmasi hanya sah sekali | `409` |
| `Accepted`, `InProcess`, `Completed`, `Cancelled` | Mengonfirmasi | Pesanan sudah melewati tahap konfirmasi | `409` |
| `InProcess`, `Completed`, `Cancelled` | Membatalkan | Pembatalan hanya sah pada `Requested` dan `Confirmed` (`LAB-DEC-063`) | `409` |

### `Requested` → `Accepted` **tetap sah**, dan itu keputusan sadar

Jalur lama tidak dicabut. Pesanan yang tidak pernah dikonfirmasi tetap dapat mencapai `Accepted`
ketika wadah pertamanya dinyatakan layak.

**Alasannya bukan kemalasan.** Menjadikan `Confirmed` wajib berarti mengetatkan jalur yang sedang
dipakai: seluruh pesanan yang hari ini berstatus `Requested` — dan seluruh wadah yang sedang
berjalan di atasnya — akan berhenti dapat diproses sampai seseorang mengonfirmasinya satu per
satu. `BE-LAB-21` sudah menunjukkan berapa mahal harga pengetatan diam-diam pada endpoint yang
sedang dipakai.

**Apakah konfirmasi kelak menjadi wajib adalah keputusan tersendiri**, dan ia menuntut dua hal
yang belum ada: perlakuan atas pesanan yang sedang berjalan, dan kepastian bahwa setiap jalur
pembuat pesanan melewati layar yang punya tombol Konfirmasi. Dicatat sebagai `LAB-OPEN-027`.

### Pembatalan — batas barunya

| Dari status | Tindakan | Ke status | Syarat |
|---|---|---|---|
| `Requested`, `Confirmed` | Membatalkan | `Cancelled` | **Alasan pembatalan wajib terisi** (`LAB-DEC-063`) |

Baris "Selain `Cancelled`, `Completed` → Membatalkan" pada bagian 1 **dipersempit** oleh baris
ini. Pembatalan dari `Accepted`, `InProcess`, atau `OnHold` **tidak lagi sah**.

> **Ini satu-satunya pengetatan pada amandemen `r3`, dan ia disengaja.** Pesanan yang wadahnya
> sudah dinyatakan layak berarti bahan pasien sudah diambil dan pekerjaan sudah dimulai;
> membatalkannya bukan lagi pembatalan melainkan koreksi — dan aturan koreksi belum diputuskan
> (`LAB-P0-003` tetap terbuka untuk bagian itu). Dampaknya pada data berjalan wajib diperiksa
> sebelum ditegakkan.

---

## 2. Wadah Fisik — `LabSpecimenStatus`

### Transisi yang sah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Merencanakan wadah | `Planned` | Petugas berwenang merencanakan | Pesanan belum dibatalkan; sekurang-kurangnya satu pemeriksaan disertakan | `409` |
| `Planned` | Mencatat pengambilan | `Collected` | Petugas berwenang mengambil | — | `409` |
| `Collected` | Mencatat tiba di lab | `Received` | Petugas berwenang menerima | — | `409` |
| `Received` | Menyatakan layak | `Accepted` | Petugas berwenang menetapkan kelayakan | Wajib sudah `Received` | `409` bila belum |
| `Received` | Menolak | `Rejected` | Petugas berwenang menetapkan kelayakan | Alasan terkendali wajib; catatan wajib bila alasan menuntutnya | `422` |
| `Rejected` | Meminta ambil ulang | `RecollectionRequired` | Petugas berwenang menetapkan kelayakan | Sebab ambil ulang wajib; alasan wajib untuk sebab selain kesalahan internal | `422` |
| `RecollectionRequired` | Membuat wadah pengganti | `Planned` pada wadah baru | Petugas berwenang merencanakan | Wadah baru menunjuk wadah lama | — |
| Selain terminal dan `OnHold` | Menahan | `OnHold` | Petugas berwenang menahan | Status sebelumnya disimpan | `409` |
| `OnHold` | Melanjutkan | Status sebelum ditahan | Petugas berwenang menahan | — | `409` |
| Selain terminal | Membatalkan | `Cancelled` | Petugas berwenang membatalkan | — | `409` |

Status terminal: `Accepted`, `Rejected`, `Cancelled`.

### Transisi yang **tidak sah** dan wajib ditolak

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| `Planned` | Menyatakan layak | Wajib melewati pengambilan dan penerimaan | `409` |
| `Collected` | Menyatakan layak | Wajib melewati penerimaan lebih dulu | `409` |
| `Accepted` | Menolak | Wadah yang sudah dinyatakan layak tidak dapat ditolak | `409` |
| `Rejected` | Menyatakan layak | Wadah yang sudah ditolak tidak dapat dibalik | `409` |
| `Accepted` | Menyatakan layak lagi | Diperlakukan **idempoten**: dikembalikan hasil yang sama, tidak menggandakan kelayakan tagih | `200` |
| Mana pun | Menolak **sebagian** pemeriksaan pada satu wadah | Keputusan kelayakan melekat pada wadah, bukan pemeriksaan | `422` |
| `Cancelled` | Tindakan apa pun | Status terminal | `409` |

---

## 3. Pemeriksaan Terpesan — `LabExaminationStatus`

Status pemeriksaan sebagian besar **mengikuti** wadah penopangnya. Ia tidak dipindahkan
langsung oleh petugas kecuali saat dibatalkan.

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Menambah pemeriksaan | `Ordered` | Petugas berwenang merencanakan | Jenis pemeriksaan wajib berpenanda `IsLaboratory`; pesanan belum dibatalkan | `422` |
| `Ordered` | Wadah penopang dinyatakan layak | `ChargeEligible` | Turunan otomatis sistem | Wadah berstatus layak | — |
| `Ordered` | Wadah penopang ditolak | `Voided` | Turunan otomatis sistem | Wadah berstatus ditolak | — |
| `Ordered` | Membatalkan pemeriksaan | `Cancelled` | Petugas berwenang membatalkan | Wadah penopang belum dinyatakan layak | `409` bila sudah layak |
| `ChargeEligible` | Membatalkan pemeriksaan | `Cancelled` | Petugas berwenang membatalkan | Menerbitkan fakta pembatalan klinis ke Billing | — |

### Transisi yang **tidak sah** dan wajib ditolak

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| `Voided` | Tindakan apa pun | Pemeriksaan gugur bersama wadahnya | `409` |
| `Cancelled` | Tindakan apa pun | Status terminal | `409` |
| Mana pun | Memindahkan pemeriksaan ke wadah lain | Tidak ada jalur pemindahan pada rilis ini | `422` |
| Mana pun | Menyatakan layak langsung pada pemeriksaan | Kelayakan melekat pada wadah | `422` |

> **Yang sengaja tidak ada.** Status hasil — `Pending`, `InProcess`, `Completed`, `Validated`,
> `Released` — **tidak** ditambahkan pada rilis ini. Slice hasil masih terblokir `LAB-SIGN-001`.

---

## 4. Pengajuan Perubahan Batas Kritis — `LabBoundChangeStatus`

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Mengajukan perubahan | `Submitted` | Pengelola batas nilai | Alasan pengajuan wajib | `422` |
| `Submitted` | Menyetujui | `Approved` | Pemegang kewenangan persetujuan batas kritis | Bukan pengaju yang sama | `403` |
| `Submitted` | Menolak | `Rejected` | Pemegang kewenangan persetujuan batas kritis | Bukan pengaju yang sama | `403` |
| `Submitted` | Menarik | `Withdrawn` | Pengaju itu sendiri | — | `403` bila bukan pengaju |

Status terminal: `Approved`, `Rejected`, `Withdrawn`.

**Yang terjadi saat disetujui:** batas kritis pada `LabValueBound` diperbarui, dan satu baris
`LabValueBoundHistory` dibuat dengan `ApprovedByUserId` terisi. Sebelum disetujui, batas yang
berlaku **tidak berubah sama sekali**.

### Transisi yang **tidak sah** dan wajib ditolak

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| `Approved`, `Rejected`, `Withdrawn` | Memutuskan ulang | Status terminal | `409` |
| `Submitted` | Menyetujui oleh pengaju sendiri | Persetujuan batas kritis tidak boleh diberikan pengaju | `403` |
| Mana pun | Mengubah batas kritis langsung lewat `PUT /lab-value-bounds/{id}` | Batas kritis hanya berubah lewat pengajuan yang disetujui | `422` |

---

## 5. Contoh Jalur Lengkap

> Pesanan pasien Andi berisi Fungsi hati dan Fungsi ginjal, keduanya dari satu tabung serum.
>
> 1. dr. Rina membuat pesanan → pesanan `Requested`, kedua pemeriksaan `Ordered`.
> 2. dr. Rina menandai cito → `Urgency` menjadi `Cito`, tercatat pukul 08.00.
> 3. Perawat Dewi merencanakan satu wadah berisi dua pemeriksaan → wadah `Planned`.
> 4. Dewi mengambil darah → wadah `Collected`.
> 5. Wadah tiba di lab → wadah `Received`.
> 6. Budi menyatakan wadah layak → wadah `Accepted`, **kedua** pemeriksaan menjadi
>    `ChargeEligible`, dan **dua** fakta kelayakan tagih diterbitkan.
> 7. Pesanan otomatis menjadi `Accepted`.
>
> Jalur gagal: bila pada langkah 6 Budi menolak wadah karena serum keruh, wadah menjadi
> `Rejected` dan **kedua** pemeriksaan menjadi `Voided` serentak. Tidak ada fakta kelayakan
> tagih yang terbit.

---

## 6. Amandemen `r4` — Penulisan hasil Patologi Klinik dan Mikrobiologi, 2026-09-24

| Field | Nilai |
|---|---|
| Revision | `r4` |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-24 — instruksi *"kerjakan semua langkah"*, lihat `LAB-API-v1` `r33` bagian 28 |
| `input_revision` | decisions rev 71; `LAB-API-v1` `r33`; `LAB-VAL-v1` `r11` |
| Keputusan | `LAB-DEC-080`, `LAB-DEC-097`, `LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-147` |

### 6.1 Ini bukan status baru

`LabExaminationStatus` **tidak disentuh** dan tetap `Ordered`/`ChargeEligible`/`Voided`/`Cancelled`
(`LAB-DEC-080`). Keadaan penulisan hasil **diturunkan dari fakta** yang tersimpan:

| Keadaan | Diturunkan dari |
|---|---|
| Belum diisi | `ResultEnteredAt` kosong |
| Draft | `ResultEnteredAt` terisi, `FinalizedAt` kosong |
| Final | `FinalizedAt` terisi |

Label order *Dalam Pemeriksaan* dan *Selesai* (`LAB-DEC-135`) bergantung pada rilis, yang
belum ada. Keduanya **tidak** dikontrakkan di sini dan lahir bersama `S4`.

### 6.2 Tindakan yang sah

Berlaku bagi Patologi Klinik dan Mikrobiologi. Pelakunya pemegang
`LabExaminationResult : Update` (`LAB-PERM-v1` revision 10).

| Dari | Tindakan | Ke | Syarat | Yang tercatat |
|---|---|---|---|---|
| Belum diisi | Simpan hasil | Draft | Pemeriksaan tidak `Voided`/`Cancelled`; bentuk hasil sah (`VAL-79`..`VAL-82`) | `ResultEnteredAt`, `ResultEnteredByUserId` |
| Draft | Simpan hasil | Draft | Sama | Keduanya diperbarui |
| Draft | Final | Final | Hasil sudah diisi | `FinalizedAt`, `FinalizedByUserId` |
| Draft | Catat konsultasi | Draft | Waktu tidak di masa depan (`VAL-108`) | `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt` |
| Final | Reopen | Draft | Alasan wajib; **sebelum validasi** — penjaganya lahir bersama `S4` | `FinalizedAt` dikosongkan, `ReopenCount` + 1, satu baris `LabTransitionHistory` |

### 6.3 Tindakan yang tidak sah

| Dari | Tindakan | Kenapa ditolak | Kode |
|---|---|---|---|
| Final | Simpan hasil | Final harus stabil (`VAL-120`) | `409` |
| Final | Catat konsultasi | Sama (`VAL-121`) | `409` |
| Final | Final lagi | Sudah Final — aturan yang sudah berjalan | `409` |
| Belum diisi | Final | Tidak ada yang dinyatakan selesai | `422` |
| Belum diisi atau Draft | Reopen | Belum pernah Final (`VAL-107`) | `422` |
| Final | Reopen tanpa alasan | Jejak pembukaan wajib beralasan | `422` |
| Mana pun, pada pemeriksaan Patologi Anatomi | Final, Reopen, konsultasi | Hasilnya tinggal di laporan per pesanan (`VAL-122`) | `422` |
| Mana pun | Tindakan hasil oleh pengguna tanpa `LabExaminationResult : Update` | Bukan pemegang izin hasil (`LAB-DEC-146`) | `403` |

### 6.4 Contoh jalur lengkap

> Order Patologi Klinik pasien Andi berisi Kalium cito dan Hemoglobin.
>
> 1. Analis Sari menyimpan Kalium 6,4 → Kalium **Draft**.
> 2. Sari melihat sampel hemolisis, mengulang, menyimpan 4,6 → tetap **Draft**.
> 3. Sari menekan Final pada Kalium pukul 09.10 → Kalium **Final**. Hemoglobin masih **Belum diisi**.
> 4. Pukul 09.12 tab lama rekannya mengirim Kalium 6,1 → **ditolak `409`**, Kalium tetap 4,6.
> 5. Pukul 09.30 Sari menyadari satuan salah ketik, menekan Reopen beralasan → Kalium **Draft**,
>    `ReopenCount` = 1.
> 6. Sari membetulkan dan menekan Final lagi pukul 09.32 → Kalium **Final**, `FinalizedAt` 09.32.
>
> Jalur gagal: pada langkah 3, bila dr. Rina — dokter pemesan — memanggil
> `POST /{id}/result/finalize` dari akunnya, sistem menjawab **`403`** walaupun ia memegang
> `LabExamination : Update` untuk cito.

## 7. Amandemen `r5` — Validasi dan rilis hasil Patologi Klinik (`S4`), 2026-09-25

| Field | Nilai |
|---|---|
| Revision | `r5` |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 — instruksi *"Setujui kelima kontrak beserta 10 butir itu dan lanjut ke /quilvian-engineering-skills:plan-module-delivery"*, lihat `LAB-API-v1` `r34` bagian 29 |
| `input_revision` | decisions rev 74; `LAB-DA-001` rev 8 bagian A5; `LAB-API-v1` `r34`; `LAB-VAL-v1` `r12` |
| Keputusan | `LAB-DEC-003`, `LAB-DEC-008`, `LAB-DEC-080`, `LAB-DEC-120`, `LAB-DEC-135`, `LAB-DEC-138` |
| Berlaku bagi | **Patologi Klinik saja.** Mikrobiologi dan Patologi Anatomi tetap berhenti di Final sampai `S4d`/`S4e` |

### 7.1 Tetap bukan status baru

`LabExaminationStatus` **tidak disentuh** (`LAB-DEC-080`). Bagian 6.1 bertambah dua keadaan
**turunan**:

| Keadaan | Diturunkan dari | `resultStatus` |
|---|---|---|
| Belum diisi | `ResultEnteredAt` kosong | `NotEntered` |
| Draft | `ResultEnteredAt` terisi, `FinalizedAt` kosong | `Draft` |
| Final | `FinalizedAt` terisi, `ValidatedAt` kosong | `Final` |
| **Tervalidasi** | `ValidatedAt` terisi, `ReleasedAt` kosong | `Validated` |
| **Dirilis** | `ReleasedAt` terisi | `Released` |

**Label order** — dititipkan 6.1 kepada `S4` — kini dikontrakkan sebagai ruas turunan
`resultProgress`: *Dalam Pemeriksaan* selama masih ada pemeriksaan tidak batal yang belum dirilis;
*Selesai* bila seluruhnya dirilis. Pemeriksaan batal atau gugur **tidak menahan** label itu
(`AC-199`). Ia **bukan** `LabOrderStatus.Completed` — lihat `LAB-CONFLICT-014`.

### 7.2 Tindakan yang sah

| Dari | Tindakan | Ke | Siapa | Syarat | Yang tercatat |
|---|---|---|---|---|---|
| Final | Validasi | **Tervalidasi** | Pemegang `Validate` yang **ditunjuk** validasi Patologi Klinik | `VAL-124`, `VAL-128`; bukan pengisi — atau pengecualian beralasan (`VAL-129`, `VAL-132`); pengisi tercatat (`VAL-130`) | `ValidatedAt`, `ValidatedByUserId`, snapshot jabatan, dasar kewenangan, alasan pengecualian bila ada; satu baris riwayat `ValidateResult` |
| Tervalidasi | Rilis | **Dirilis** | Pemegang `Release` yang **ditunjuk** rilis Patologi Klinik | `VAL-133`, `VAL-128`; bukan pemvalidasi — atau pengecualian beralasan (`VAL-131`, `VAL-132`) | Kolom rilis; satu baris riwayat `ReleaseResult`; **satu** dokumen rekam medis tertanda tangan dan terkunci — gagal bersama (`VAL-137`) |
| Tervalidasi | *Kembalikan ke analis* | **Draft** | Pemegang `Return` yang ditunjuk validasi **atau** rilis | Alasan dari daftar koreksi (`VAL-135`) | Kolom validasi dan `FinalizedAt` dikosongkan; `ReopenCount` **tidak** naik; satu baris riwayat `ReturnResultToAnalyst` berkode alasan; baris `ValidateResult` sebelumnya **tetap** |
| Final | Reopen | Draft | Pemegang `LabExaminationResult : Update` | **Hanya bila belum divalidasi** (`VAL-136`) — penjaga yang dititipkan 6.2 | Tidak berubah dari 6.2, kini menaikkan `Version` |

**Setiap tindakan menaikkan `Version`.** Dua tindakan pada detik yang sama — misalnya Reopen dan
Validasi — tidak dapat sama-sama berhasil; yang kalah menerima `409`.

### 7.3 Tindakan yang tidak sah

| Dari | Tindakan | Kenapa ditolak | Kode |
|---|---|---|---|
| Belum diisi atau Draft | Validasi | Belum Final (`VAL-124`) | `422` |
| Tervalidasi atau Dirilis | Validasi | Sudah divalidasi (`VAL-125`) | `409` |
| Belum diisi, Draft, atau Final | Rilis | Belum divalidasi (`VAL-133`) | `422` |
| Dirilis | Rilis | Sudah dirilis (`VAL-133`) | `409` |
| Belum diisi, Draft, atau Final | *Kembalikan* | Belum divalidasi — analis cukup Reopen (`VAL-134`) | `422` |
| Dirilis | *Kembalikan* | Hasil yang sudah dirilis hanya lewat koreksi `S6` (`VAL-134`, `AC-207`) | `409` |
| Tervalidasi atau Dirilis | Reopen | `VAL-136` | `409` |
| Tervalidasi atau Dirilis | Simpan hasil, konsultasi | `FinalizedAt` tetap terisi (`VAL-120`, `VAL-121`) | `409` |
| Mana pun, pada pemeriksaan batal atau gugur | Validasi, rilis, *Kembalikan* | `VAL-127` | `422` |
| Mana pun, pada Mikrobiologi atau Patologi Anatomi | Validasi, rilis, *Kembalikan* | `VAL-126` | `422` |
| Dirilis | **Batal pemeriksaan** | `VAL-143` — diturunkan dari `LAB-DEC-138` dan `LAB-DEC-063`; arah yang berlaku sampai `DEC-LAB-019` dijawab | `422` |
| Mana pun | Tindakan oleh pengguna tanpa aksinya, atau tanpa penunjukan yang berlaku | Lapis jabatan / lapis orang (`VAL-128`, `VAL-138`) | `403` |

> **Baris "Batal pemeriksaan" pada hasil yang sudah dirilis adalah penjaga baru** pada
> `POST /{id}/cancel` yang sudah ada, dengan pesan *"Pemeriksaan yang hasilnya sudah dirilis tidak
> dapat dibatalkan. Hasilnya hanya dapat diperbaiki lewat koreksi."* Ia menegakkan
> `ARCH-GAP-LAB-09` sebagai `VAL-143`, dan **wajib disetujui
> bersama** kontrak ini, sebab `LAB-DEC-049` membiarkan pembatalan pemeriksaan terbuka tanpa batas
> atas.

### 7.4 Contoh jalur lengkap

> Order Patologi Klinik pasien IGD berisi Kalium cito dan Hemoglobin. Nama tenaga di bawah adalah
> samaran.
>
> 1. 01.55 — analis Sari mengisi Kalium 7,2 dan menekan Final → Kalium **Final**, masuk antrean
>    tahap *menunggu validasi* di urutan teratas karena cito.
> 2. 02.12 — dr. Contoh memvalidasi → Kalium **Tervalidasi**. Order tetap *Dalam Pemeriksaan*.
> 3. 02.13 — dr. Contoh menekan Rilis dan ditolak `VAL-131`; ia memilih alasan *Shift tunggal* →
>    Kalium **Dirilis** pukul 02.14, berpenanda *"Dirilis oleh pemvalidasi sendiri"*. Satu dokumen
>    `LaboratoryResult` terdaftar di rekam medis. Hemoglobin masih Draft; order tetap
>    *Dalam Pemeriksaan* (`AC-198`).
> 4. 02.20 — Sari menekan Reopen pada Kalium → **ditolak `409`** (`VAL-136`).
> 5. 06.30 — Hemoglobin Final, divalidasi dr. Contoh pukul 07.10, dan pukul 07.25 perilis pagi
>    menyadari tabungnya tertukar. Ia menekan *Kembalikan ke analis* dengan alasan
>    *Sampel tertukar* → Hemoglobin **Draft**; riwayat tetap menyebut *divalidasi dr. Contoh 07.10*.
> 6. 08.05 — Hemoglobin Final lagi, divalidasi pukul 08.20, dirilis perilis pagi pukul 08.30 —
>    tanpa pengecualian, dua orang berbeda. Order kini *Selesai*.
>
> **Jalur gagal:** pada langkah 2, bila penunjukan dr. Contoh sedang ditangguhkan, validasi
> ditolak `403` *"Penunjukan validasi Patologi Klinik Anda sedang ditangguhkan."* — dan Kalium
> 7,2 **tetap menunggu**, tidak ada jalur pintas. Jalan keluarnya milik `DEC-LAB-011` sisa.

## 8. Amandemen `r6` — Validasi dan rilis hasil Mikrobiologi (`S4d-1`), 2026-09-25

| Field | Nilai |
|---|---|
| Revision | `r6` |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 — instruksi *"Setujui keempat kontrak beserta lima butir di atas, termasuk perubahan bunyi VAL-126, lalu jalankan /plan-module-delivery untuk MVP-10a sampai MVP-10c"*, lihat `LAB-API-v1` `r35` bagian 30 |
| `input_revision` | decisions rev 76; `LAB-DA-001` rev 9 bagian A6; `LAB-API-v1` `r35`; `LAB-VAL-v1` `r13` |
| Berlaku bagi | Patologi Klinik **dan Mikrobiologi**. Patologi Anatomi tetap berhenti di Final sampai `S4e` |

### 8.1 Keadaan turunan

Bagian 7.1 berlaku apa adanya bagi Mikrobiologi. **Kualifikasi `Sementara` bukan keadaan** —
ia nilai isi hasil (`LAB-DEC-114`). Hasil `Sementara` yang Final tetap berkeadaan **Final**, hanya
tidak dapat melangkah lebih jauh.

### 8.2 Tindakan yang sah — tambahan syarat bagi Mikrobiologi

| Dari | Tindakan | Ke | Syarat tambahan |
|---|---|---|---|
| Final | Validasi | Tervalidasi | Kualifikasi **bukan** `Sementara` (`VAL-144`); pelaku ditunjuk validasi **Mikrobiologi** |
| Tervalidasi | Rilis | Dirilis | Kualifikasi bukan `Sementara`; pelaku ditunjuk rilis **Mikrobiologi** |
| Tervalidasi | *Kembalikan ke analis* | Draft | Pelaku ditunjuk validasi atau rilis **Mikrobiologi** |

### 8.3 Tindakan yang tidak sah — tambahan

| Dari | Tindakan | Kenapa ditolak | Kode |
|---|---|---|---|
| Final berkualifikasi `Sementara` | Validasi | `VAL-144` — `DEC-LAB-020` belum dijawab | `422` |
| Tervalidasi berkualifikasi `Sementara` | Rilis | Sama — keadaan ini **tidak dapat terjadi** lewat sistem, tetapi penjaganya tetap ada pada rilis | `422` |
| Tervalidasi atau Dirilis | Mengubah isolat, antibiogram, status temuan, atau kualifikasi | `VAL-120` — `INV-53` | `409` |
| Mana pun, pada Patologi Anatomi | Validasi, rilis, *Kembalikan* | `VAL-126` bunyi baru | `422` |

### 8.4 Contoh jalur lengkap

> Order Mikrobiologi berisi kultur urin dan kultur darah. Nama tenaga di bawah samaran.
>
> 1. Senin — kultur urin Final berkualifikasi `Sementara`. Kultur urin **tidak** muncul di antrean
>    validasi.
> 2. Rabu — analis membuka kembali kultur urin, mengisi *Escherichia coli* dan antibiogramnya,
>    mengubah kualifikasi menjadi `Definitif`, dan Final ulang. Kultur urin masuk antrean.
> 3. Rabu 10.00 — dr. Nabila memvalidasi. dr. Contoh, pemegang kode validasi **Patologi Klinik**
>    saja, yang mencoba memvalidasinya sesaat sebelumnya **ditolak `403`** (`AC-241`).
> 4. Rabu 10.20 — perilis merilis. Satu dokumen `LaboratoryResult` terdaftar di rekam medis.
>    Respons hasil kini memuat *Validasi oleh: dr. Nabila* dan *Petugas Otorisasi: {perilis}*.
>    Order tetap *Dalam Pemeriksaan*, sebab kultur darah belum dirilis.
> 5. Rabu 10.30 — analis mencoba menambah isolat kedua pada kultur urin → **`409`** (`VAL-120`).

## 9. Amandemen `r7` — Penjaga penyelesaian order (`LAB-DEC-154`), 2026-09-25

| Field | Nilai |
|---|---|
| Revision | `r7` |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 — instruksi *"Setujui r36, r14, r7 beserta empat butir 22.7, lalu rencanakan BE-LAB-81"*, lihat `LAB-API-v1` `r36` bagian 31 |
| `input_revision` | decisions rev 77; `LAB-API-v1` `r36`; `LAB-VAL-v1` `r14` |
| Mengubah | Baris `InProcess` → `Completed` pada bagian 1. Baris aslinya dibiarkan sebagai jejak revisi 2 |

### 9.1 Transisi yang sah — syarat baru

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `InProcess` | Menyelesaikan | `Completed` | Petugas berwenang memproses (`LabOrder : Process`) | **Setiap pemeriksaan yang tidak batal dan tidak gugur sudah dirilis** (`VAL-146`). Order tanpa pemeriksaan tidak batal diterima | `409` beserta rincian pemeriksaan yang menahan |

**Nol nilai `LabOrderStatus` baru.** Tidak ada status *Menunggu Validasi* pada tingkat order —
*Menunggu Validasi* adalah label **pemeriksaan** (`LAB-DEC-156`).

### 9.2 Transisi yang tidak sah — tambahan

| Dari | Tindakan | Kenapa ditolak | Kode |
|---|---|---|---|
| `InProcess` dengan satu saja pemeriksaan tidak batal yang belum dirilis | Menyelesaikan | `VAL-146` — `LAB-DEC-154` | `409` |
| `InProcess` dengan pemeriksaan Patologi Anatomi atau Mikrobiologi yang belum dapat divalidasi | Menyelesaikan | Pemeriksaan tanpa jalur validasi tidak pernah dirilis — `LAB-DEC-154` butir 5 | `409` |
| Selain `InProcess` | Menyelesaikan | Sudah tertulis pada bagian 1 sebagai `409`; **kode hari ini menjawab `400`** dan diselaraskan oleh `r36` | `409` |

### 9.3 Contoh jalur lengkap

> Order `LAB-RSMMC-000000123` berisi Kalium, Hemoglobin, dan Glukosa. Nama tenaga di bawah samaran.
>
> 1. 08.30 — Glukosa dibatalkan. Order tetap `InProcess`.
> 2. 09.15 — Kalium dirilis. Label hasil order: *Dalam Pemeriksaan*.
> 3. 09.40 — Hemoglobin divalidasi, belum dirilis. Petugas menekan Selesai → **`409`**, rincian
>    *Hemoglobin — Tervalidasi*. Order tetap `InProcess`.
> 4. 09.50 — Hemoglobin dirilis. Label hasil order: *Selesai*; status order masih `InProcess`.
> 5. 10.00 — petugas menekan Selesai → **`Completed`**. Sejak saat ini order menolak pemeriksaan dan
>    wadah baru, seperti sebelumnya.

## 10. Amandemen `r8` — Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1, 2026-10-07

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | `r8` |
| Status | **`approved`** 2026-10-07 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"saya setujui kelima butir di atas, lanjutkan"* atas `LAB-REQ-016` |
| `input_revision` | decisions rev 88 (`LAB-DEC-193`..`LAB-DEC-197`); `02-backend-architecture.md` bagian 24 |
| Sifat | Satu transisi **dilonggarkan** (Konfirmasi pada `Accepted`), satu transisi **diperketat** (Proses wajib terkonfirmasi). Nol status baru |

### 10.1 Transisi yang sah — mengubah bagian 1 dan 1a

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Requested` | Mengonfirmasi pesanan | `Confirmed` | `LabOrder : Confirm` | Belum pernah dikonfirmasi; dokter pemeriksa dipilih | `409` / `422` |
| **`Accepted`** | **Mengonfirmasi pesanan** | **`Accepted` (tetap)** | `LabOrder : Confirm` | Belum pernah dikonfirmasi (`ConfirmedAt` kosong); dokter pemeriksa dipilih | `409` / `422` |
| `Accepted` | Mulai dikerjakan | `InProcess` | `LabOrder : Process` | **Sudah dikonfirmasi** (`ConfirmedAt` terisi) — `VAL-151` | `409` |
| `InProcess` | Menyelesaikan | `Completed` | `LabOrder : Process` | `VAL-146` — **konfirmasi tidak diperiksa** | `409` |

### 10.2 Transisi yang tidak sah — mengubah bagian 1a

| Dari status | Tindakan | Alasan penolakan | Kode |
|---|---|---|---|
| Pesanan yang sudah pernah dikonfirmasi, status apa pun | Mengonfirmasi lagi | Konfirmasi hanya sah sekali (`VAL-70`) | `409` |
| `InProcess`, `Completed`, `Cancelled`, `OnHold`, `Draft` | Mengonfirmasi | Pesanan sudah melewati tahap konfirmasi (`VAL-71`) | `409` |
| `Accepted` yang belum dikonfirmasi | Mulai dikerjakan | Konfirmasi wajib lebih dulu (`VAL-151`) | `409` |

**Dicabut dari bagian 1a:** baris *"`Accepted` … → Mengonfirmasi → `409`"* — `Accepted` kini sah bila belum
pernah dikonfirmasi.

### 10.3 Yang tetap

- `Requested` → `Accepted` tanpa konfirmasi **tetap sah** (`LAB-DEC-061`): menerima sampel tidak menuntut
  konfirmasi; yang menuntutnya adalah Proses.
- Pembatalan tetap hanya `Requested` dan `Confirmed` (`LAB-DEC-063`).
- `hold`/`resume` tidak berubah.

**`LAB-OPEN-027` ditutup** (`LAB-DEC-194`): konfirmasi tidak wajib sebelum `Accepted`, wajib sebelum `InProcess`.

### 10.4 Contoh dua urutan yang sama-sama sah

> **Urutan v1:** `Requested` → (wadah layak) `Accepted` → Konfirmasi (`Accepted`, `ConfirmedAt` terisi) →
> Proses → `InProcess` → Selesaikan → `Completed`.
>
> **Urutan V2 lama:** `Requested` → Konfirmasi → `Confirmed` → (wadah layak) `Accepted` → Proses → `InProcess`.
>
> **Ditolak:** `Requested` → (wadah layak) `Accepted` → Proses → `409` `VAL-151`.

### 10.5 Traceability `r8`

| Transisi | Keputusan | AC |
|---|---|---|
| `Accepted` → Konfirmasi (tetap `Accepted`) | `LAB-DEC-193`, `LAB-DEC-195` | `AC-283` |
| Konfirmasi kedua / pada `InProcess` | `LAB-DEC-193` | `AC-284` |
| `Accepted` tanpa konfirmasi → Proses ditolak | `LAB-DEC-194` | `AC-285` |
| `complete` tanpa syarat konfirmasi | `LAB-DEC-196` | `AC-286` |

## 11. Amandemen `r9` — Alur Lab dari kiosk sampai hasil mengikuti FE v1, 2026-10-08

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | `r9` |
| Status | **`approved`** 2026-10-08 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"Setuju ketujuh butir"* atas `LAB-REQ-019` |
| `input_revision` | decisions rev 91 (`LAB-DEC-216`, `LAB-DEC-218`, `LAB-DEC-219`) |
| Sifat | Satu transisi **diperketat** (Proses wajib lolos pembayaran). Nol status baru, nol transisi baru |

### 11.1 Transisi yang diubah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Accepted` | Mulai dikerjakan | `InProcess` | `LabOrder : Process` | Sudah dikonfirmasi (`VAL-151`) **dan pembayaran lolos**: penjamin Asuransi/Perusahaan, atau Tunai yang lunas (`VAL-152`, `VAL-153`) | `409` |

### 11.2 Transisi wadah yang kini dijalankan dari daftar — tidak berubah, dicatat ulang

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
|---|---|---|---|---|
| — | Rencanakan | `Planned` | `LabSpecimen : Plan` | Jenis specimen dipilih (`VAL-51`) |
| `Planned` | Ambil | `Collected` | `LabSpecimen : Collect` | — |
| `Collected` | Terima | `Received` | `LabSpecimen : Receive` | — |
| `Received` | Layak / Tidak Layak | `Accepted` / `Rejected` | `LabSpecimen : Accept` | **Bukan pengambil sampel** (`VAL-09`); Tidak Layak dengan alasan terkendali |

Penerimaan Sampling dan dialog Terima Sampling menjalankan baris 1–3 berurutan dalam satu tekanan tombol; baris 4
oleh petugas lain. Gagal di tengah meninggalkan wadah pada status terakhir yang berhasil, dan tekanan berikutnya
melanjutkan dari sana.

### 11.3 Contoh

> Pesanan Hemoglobin pasien Tunai: wadah `Received` oleh petugas A → petugas B menyatakan Layak → wadah `Accepted`,
> pesanan `Accepted`, tagihan Rp 35.000 terbit → Konfirmasi → Proses → `409` *belum lunas (sisa Rp 35.000)* →
> kasir menerima Rp 35.000 → Proses → `InProcess`.

### 11.4 Traceability `r9`

| Transisi | Keputusan | AC |
|---|---|---|
| Proses wajib lolos pembayaran | `LAB-DEC-218` | `AC-310` |
| Wadah dari daftar, `VAL-09` tetap | `LAB-DEC-216`, `LAB-DEC-219` | `AC-306`, `AC-308`, `AC-309` |

## 12. Amandemen `r10` — Lingkup kunci Lunas, 2026-10-08

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | `r10` |
| Status | **`approved`** 2026-10-08 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"setuju keenam butir"* atas `LAB-REQ-020` |
| `input_revision` | decisions rev 92 (`LAB-DEC-223`) |
| Sifat | Satu syarat transisi **dilonggarkan** untuk dua jenis kunjungan. Nol status baru, nol transisi baru |

### 12.1 Transisi yang diubah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Accepted` | Mulai dikerjakan | `InProcess` | `LabOrder : Process` | Sudah dikonfirmasi (`VAL-151`) **dan pembayaran lolos**: penjamin Asuransi/Perusahaan; **kunjungan Rawat Inap atau IGD** (*Ditagih Kemudian*); atau Tunai yang lunas (`VAL-152`, `VAL-153`) | `409` |

### 12.2 Contoh

> Pasien Umum rawat inap, Darah Lengkap: wadah Layak → tagihan Rp 85.000 ke invoice RANAP → Konfirmasi → Proses →
> **`InProcess`** tanpa menunggu kasir. Pasien rawat jalan dengan tagihan yang sama tetap `409` sampai lunas (`r9`).

### 12.3 Traceability `r10`

| Transisi | Keputusan | AC |
|---|---|---|
| Proses lolos bagi rawat inap/IGD | `LAB-DEC-223` | `AC-314`, `AC-315` |
| Proses tetap dikunci bagi jenis lain | `LAB-DEC-223` | `AC-316` |

## 13. Amandemen `r11` — Syarat alasan pada transisi batal pemeriksaan dan wadah, 2026-10-20

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | `r11` |
| Status | **`approved`** 2026-10-20 |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-10-20 — *"Setuju keenam butir (Direkomendasikan)"* — pilihan pemilik modul pada sesi 2026-10-20 atas keempat kontrak dan keenam butir `02-backend-architecture.md` 32.10 |
| `input_revision` | decisions rev 115 (`LAB-DEC-237`, `LAB-DEC-247`); `LAB-DA-001` rev 11 A8.7, `INV-60`; `LAB-VAL-v1` `r21` usulan |
| Sifat | **Nol status baru, nol transisi baru.** Satu **syarat** ditambahkan pada dua transisi yang sudah ada |

### 13.1 Transisi yang mendapat syarat

| Objek | Transisi | Syarat yang sudah ada | **Syarat tambahan `r11`** | Ditolak bila |
|---|---|---|---|---|
| Pemeriksaan terpesan | `Ordered` / `ChargeEligible` → `Cancelled` | Bukan `Voided`, bukan `Cancelled`, belum dirilis | **Alasan tidak kosong** (`VAL-155`) — diperiksa sesudah syarat yang sudah ada | `422` |
| Wadah | status aktif → `Cancelled` lewat batal wadah langsung | Belum `Cancelled` | **Alasan tidak kosong** (`VAL-155`) | `422` |
| Wadah | → `Cancelled` **ikut pembatalan order** | Order `Requested`/`Confirmed` (`VAL-75`), alasan order (`VAL-74`) | **Tidak berubah** — alasan diwarisi dari order | — |
| Order | `Requested`/`Confirmed` → `Cancelled` | `VAL-75`, `VAL-74` | **Tidak berubah** | — |

**Yang tidak berubah dan sengaja dipertahankan** (`ARCH-GAP-LAB-16`): membatalkan order **tidak** memindahkan pemeriksaan
maupun permintaan di dalamnya ke `Cancelled`. Pembacanya — Beranda, Statistik Pesanan — mensyaratkan status order sendiri
(`INV-59`); Laporan Pembatalan membaca **peristiwa** order (`INV-58`).

### 13.2 Traceability `r11`

| Butir | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Syarat alasan pada dua transisi | `LAB-DEC-237`, `LAB-DEC-247` | A8.7, `INV-60` | `AC-326`, `AC-327` |

## 14. Amandemen `r12` — Penjadwalan ulang pemeriksaan (`S20-1`), 2026-11-25

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | `r12` |
| Status | **`approved`** 2026-11-25 |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-11-25 — *"setuju semua sesuai rekomendasi, lanjut plan-module-delivery"* — atas keempat kontrak `S20-1` dan keenam butir `02-backend-architecture.md` 33.10 |
| `input_revision` | decisions rev 143 (`LAB-DEC-257`, `260`, `270`, `275`, `276`); `LAB-DA-001` rev 12 A9.8; `LAB-VAL-v1` `r22` usulan |
| Sifat | **Nol status baru, nol transisi baru.** Satu **tindakan tanpa perpindahan status** ditambahkan pada pesanan |

### 14.1 Tindakan *Jadwal Ulang* — di dalam status, bukan perpindahan

| Status pesanan sebelum | Tindakan | Status pesanan sesudah | Status wadah sesudah | Syarat | Ditolak bila |
|---|---|---|---|---|---|
| `Requested` | Jadwal Ulang | **`Requested`** | Tidak berubah | `VAL-157`..`VAL-159`, `VAL-161`..`VAL-165` | `409` / `422` |
| `Confirmed` | Jadwal Ulang | **`Confirmed`** | Tidak berubah | Sama | Sama |
| `OnHold` ber-`StatusBeforeHold` `Requested`/`Confirmed` | Jadwal Ulang | **`OnHold`**, `StatusBeforeHold` utuh | Tidak berubah | Sama | Sama |
| `OnHold` dari status lain; `Draft`, `Accepted`, `InProcess`, `Completed`, `CancelRequested`, `Cancelled` | Jadwal Ulang | — | — | — | **`409`** (`VAL-160`) |

**Syarat wadah** (`VAL-161`) dinilai atas status **efektif**: wadah `Cancelled` dan `RecollectionRequired` tidak dinilai;
wadah `OnHold` dinilai menurut `StatusBeforeHold`; selain `Planned` — termasuk `Rejected` — menolak.

**Contoh.** Pesanan `Confirmed` dengan wadah A `RecollectionRequired` dan pengganti B `Planned` → Jadwal Ulang sah; status
pesanan tetap `Confirmed`, A tetap `RecollectionRequired`, B tetap `Planned`.

### 14.2 Yang sengaja tidak berubah

| Hal | Alasan |
|---|---|
| Tidak ada status *Dijadwalkan Ulang* | `LAB-DEC-257` |
| Jadwal ulang tidak melepas `OnHold` | `LAB-DEC-257` — *Lanjutkan* tetap tindakan tersendiri |
| *Terlewat* bukan status | `LAB-DEC-260` — penanda dihitung saat dibaca |
| Transisi wadah, pemeriksaan, dan permintaan | Nol perubahan; tanggal rencana **tidak** menghalangi perencanaan, pengambilan, penerimaan, atau pengerjaan (`LAB-DEC-259`) |

### 14.3 Traceability `r12`

| Butir | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Tindakan tanpa perpindahan status | `LAB-DEC-257` | A9.8, `INV-61` | `AC-343` |
| Jendela status | `LAB-DEC-270` | `INV-62` | `AC-341` |
| Syarat wadah efektif | `LAB-DEC-275`, `276` | `INV-62` | `AC-355` |
| Nol penghalang pada transisi wadah | `LAB-DEC-259` | `INV-68` | `AC-345` |

## 15. Amandemen `r13` — Penyerahan hasil Laboratorium kepada pasien (`S17-1`), 2026-11-27

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | **`r13`** |
| Status | **`approved`** 2026-11-27 bersama `LAB-API-v1` `r51` |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-11-27** — *"Setujui semua (Recommended)"* atas pertanyaan persetujuan sesudah *"lanjutkan"* — keempat kontrak `S17-1`, kedua belas butir `02-backend-architecture.md` 34.10, dan butir frontend F-1 (a)/F-2 (a) |
| `input_revision` | decisions rev 147; `LAB-DA-001` rev 13 A10.8; `02-backend-architecture.md` rev 26 bagian 34 |

### 15.1 Status pesanan dan pemeriksaan — tidak berubah

**Nol status dan nol transisi baru** pada pesanan, wadah, permintaan, dan pemeriksaan. `PUT /lab-orders/{id}/complete`
tetap transisi `InProcess → Completed` dengan penjaga yang sama; terbit versi 1 terjadi **sesudah** transisi itu dan
tidak dapat membatalkannya (`LAB-DEC-183` butir 5).

### 15.2 Lifecycle baru — konsep `AGG-LAB-04` dan setelan

**Versi dokumen** (`LabPatientResultVersionStatus`)

| Dari | Ke | Pemicu | Penjaga | Akibat |
|---|---|---|---|---|
| — | `Current` (versi 1) | Order menjadi `Completed` (sesudah commit) atau pembaca dokumen pertama | Order PK/Mikrobiologi `Completed`; belum ada versi | Token baru, berkas arsip, nomor `{nomor cetak}-V1` |
| `Current` (versi n) | `Superseded` | Terbit versi n+1 dari koreksi `S6` — **belum ada pemicu** (`LAB-DEC-289`) | — | Token versi n dicabut (`TokenRevokedAt`); persetujuan versi n tidak berpindah |
| `Superseded` | apa pun | — | **Ilegal** | — |

**Persetujuan penyerahan** (per versi; dibaca dari keputusan terbaru)

| Keadaan | Tindakan | Ke | Penjaga | Ilegal |
|---|---|---|---|---|
| *Belum diputuskan* | Setujui | *Disetujui* | `VAL-173`..`VAL-176` | — |
| *Belum diputuskan* | Tolak beralasan | *Ditolak* | `VAL-173`..`VAL-176` | — |
| *Ditolak* | Setujui | *Disetujui* | Sama | — |
| *Ditolak* | Tolak lagi | *Ditolak* | Sama | — |
| *Disetujui* | Setujui / Tolak | — | `VAL-177` | **Ilegal** |

**Catatan pengiriman** — **tanpa lifecycle**: lahir `Sent` atau `Failed`, tidak pernah berubah. `Pending`/`Delivered`
**tidak ada** pada jalur manual (`LAB-DEC-283`, `298`).

**Aktivasi per disiplin** (dibaca dari baris terbaru; tanpa baris = nonaktif)

| Dari | Ke | Penjaga | Akibat |
|---|---|---|---|
| Nonaktif | Aktif | `VAL-178` — alasan, penegasan daftar sensitif, alamat verifikasi | Gerbang syarat 4 terpenuhi bagi disiplin itu |
| Aktif | Nonaktif | `VAL-178` — alasan | Gerbang tertutup; versi, arsip, persetujuan, catatan **tidak berubah** |
| Keadaan sama | Keadaan sama | — | **Ditolak** `409` `NoChange` |

### 15.3 Penanda turunan — bukan status

| Penanda | Rumus | Kapan hilang |
|---|---|---|
| Gerbang terbuka/tertutup | `LabPatientDeliveryGate` (34.4) | Dihitung setiap dibaca |
| *Perlu kirim ulang* | Ada `Sent` atas versi `Superseded` **dan** nol `Sent` atas versi `Current` | Begitu versi berlaku tercatat `Sent` |
| Angka *Terkirim ke Pasien* | Jumlah `Sent` seluruh versi | Tidak pernah berkurang |

### 15.4 Traceability `r13`

| Butir | Keputusan | Invariant | AC |
|---|---|---|---|
| Status pesanan tidak berubah | `LAB-DEC-139`, `183` | `INV-71` | `AC-366` |
| Versi `Current` → `Superseded` | `LAB-DEC-140`, `289` | `INV-70`, `INV-72` | `AC-363`, `AC-375` |
| Persetujuan per versi | `LAB-DEC-297` | `INV-74` | `AC-374`, `AC-375` |
| Catatan tanpa transisi | `LAB-DEC-283`, `298` | `INV-75` | `AC-376` |
| Aktivasi | `LAB-DEC-295` | `INV-80` | `AC-370`..`AC-372` |

## 16. Amandemen `r14` — Validasi dan rilis Patologi Anatomi (`S4e`), 2026-12-10

| Field | Nilai |
|---|---|
| Revision | **`r14`** — **`approved`** 2026-12-10 bersama `LAB-API-v1` `r52` |
| `input_revision` | decisions rev 153; `LAB-DA-001` rev 14 A11.7 |

**Nol status tersimpan baru** (`INV-36`). Keadaan laporan PA diturunkan dari fakta:

| Dari | Tindakan | Ke | Pelaku | Penjaga |
|---|---|---|---|---|
| *Menunggu Validasi* (`FinalizedAt` ada) | `PathologyReport.Validate` | *Tervalidasi* | Pemegang `LAB-VAL-PA` (penulis boleh) | `VAL-183`, `VAL-125`, `VAL-128` |
| *Tervalidasi* | `PathologyReport.Release` | *Dirilis* | Pemegang `LAB-REL-PA`, ≠ penulis, ≠ pemvalidasi | `VAL-133`, `VAL-184`..`VAL-186`, `VAL-137` |
| *Tervalidasi* | `PathologyReport.Return` | *Draft* | Pemegang `LAB-VAL-PA` atau `LAB-REL-PA` | `VAL-134`, `VAL-135`, `VAL-138` |
| *Tervalidasi* | Simpan / `PathologyReport.Reopen` | — ditolak | — | `VAL-181` |
| *Dirilis* | Simpan / Reopen / Return | — ditolak | — | `VAL-182` |

**Akibat lintas anggota:** `PathologyReport.Release` menulis, pada setiap pemeriksaan terhitung pesanan,
`LabExamination.ReleaseByPathologyReport` — keadaan pemeriksaan *Dirilis* (`INV-87`). Pemeriksaan PA tidak punya transisi
validasi/rilis sendiri (`INV-82`). Order PA mengikuti aturan penyelesaian `r36` apa adanya.

## 17. Amandemen `r15` — Nilai kritis dan pelaporannya (`S5`), 2026-12-10

| Field | Nilai |
|---|---|
| Revision | **`r15`** — **`approved`** 2026-12-10 bersama `LAB-API-v1` `r53` |
| `input_revision` | decisions rev 156; `LAB-DA-001` rev 15 A12.7 |

**Nol status tersimpan baru** pada pesanan, pemeriksaan, dan laporan PA (`LAB-DEC-080`, `INV-36`). Pemeriksaan kritis
tetap *Dirilis*.

### 17.1 Penanda kritis pada hasil

| Keadaan hasil | Peristiwa | Akibat pada penanda |
|---|---|---|
| Belum dirilis | Simpan hasil PK/MB; simpan laporan PA | Dinilai ulang terhadap nilai yang berlaku saat simpan (`INV-98`, `INV-100`) |
| Belum dirilis | *Kembalikan ke analis* / *Kembalikan ke penulis* | Tidak berubah sampai simpan berikutnya |
| Dirilis | Perubahan batas, aturan, kondisi | **Tidak berubah** (`INV-101`) |

### 17.2 Kejadian kritis — keadaan turunan

| Dari | Peristiwa | Ke | Pelaku | Penjaga |
|---|---|---|---|---|
| — | Rilis hasil kritis | *Terbuka* (atau *Terbuka* tanpa batas waktu) | Perilis | `INV-89`, `INV-91`, `VAL-204` |
| *Terbuka* | Waktu melewati `DueAt` tingkat 1 | *Lewat batas waktu* | (waktu) | — |
| *Lewat batas waktu* / *Tereskalasi n* | Pekerja mencatat eskalasi tingkat *n+1* | *Tereskalasi n+1* | Pekerja | `INV-94` |
| *Terbuka* / *Lewat batas waktu* / *Tereskalasi n* | `ReadBack.Record` | *Tuntas* | Pemegang `LabCriticalEvent : Report` | `VAL-191`..`VAL-196` |
| *Tuntas* | `ReadBack.AddAddendum` | *Tuntas* (tetap) | Pemegang `Report` | `VAL-197` |
| *Tuntas* | Eskalasi, laporan kedua | — ditolak / dilewati | — | `INV-93`, `INV-94`, `VAL-191` |
| Apa pun | Percobaan WhatsApp manual, tanda *dibaca* | Tidak berubah | — | `INV-92` |

*Ditutup — dikoreksi* milik `S6`, di luar `r15`.

### 17.3 Percobaan pemberitahuan

| Dari | Peristiwa | Ke |
|---|---|---|
| — | Kejadian dibuka / eskalasi dicatat, penerima berakun | `Pending` |
| — | Penerima tanpa akun / jabatan tanpa pemegang | `NoAccount` (akhir) |
| `Pending`, `Failed` | Pekerja berhasil mengirim | `Sent` (akhir) |
| `Pending`, `Failed` | Pekerja gagal, percobaan < 5 | `Failed` |
| `Failed` | Percobaan ke-5 gagal | `GaveUp` (akhir) |
| — | Petugas mencatat WhatsApp manual | `Sent` atau `Failed` (akhir, tanpa kirim ulang) |

### 17.4 Pengajuan nilai keselamatan (empat sasaran)

| Dari | Peristiwa | Ke | Pelaku | Penjaga |
|---|---|---|---|---|
| — | Ajukan | `Submitted` | Pemegang izin ubah sasaran | `VAL-31`, `VAL-32`/`VAL-199`, `VAL-190` |
| `Submitted` | Setujui | `Approved` — *terjadwal* bila waktu efektif > sekarang, lalu *berlaku* | `LabCriticalBound : Approve`, ≠ pengusul | `VAL-33`, `VAL-34` |
| `Submitted` | Tolak | `Rejected` | Idem | `VAL-33`, `VAL-34` |
| `Submitted` | Tarik | `Withdrawn` | Pengusul | `VAL-35` |
| `Approved` berlaku | Pengganti/pensiun disetujui dan berlaku | *tidak berlaku* (`EffectiveUntil` terisi) | — | `INV-99` |

## 18. Amandemen `r16` — Koreksi ganti nilai sesudah rilis (`S6-1`), 2026-12-16

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-STATE-v1` |
| Revision | **`r16`** |
| Status | **`approved`** 2026-12-16 bersama `LAB-API-v1` `r55` |
| Owner | Yoga Aji Pratama |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-16** — (*"saya setujui lanjutkan"*) atas kelima kontrak `S6-1`, keenam belas butir `02-backend-architecture.md` 38.10, dan butir `F24-1`..`F24-11`; migration **belum** diizinkan (izin tersendiri saat eksekusi) |
| `input_revision` | decisions rev 159; `LAB-DA-001` rev 16 A13.7; `02-backend-architecture.md` rev 32 bagian 38 |
| Compatibility impact | **Nol status baru** pada pesanan, pemeriksaan, wadah, laporan PA. Satu lifecycle baru (pengajuan koreksi), satu lifecycle baru (versi hasil), satu keadaan turunan baru pada kejadian kritis. Mengisi tempat yang dipesan bagian 15 (*versi n+1 dari koreksi `S6`*) dan 17.2 (*Ditutup — dikoreksi*) |

### 18.1 Pengajuan koreksi hasil — status disimpan (`RequestStatus`)

| Dari | Peristiwa | Ke | Oleh | Penjaga |
|---|---|---|---|---|
| — | Ajukan | `Submitted` | Pemegang `LabResultCorrection : Submit` + kode `LAB-VAL-{disiplin}` | `VAL-205`..`VAL-211` |
| `Submitted` | Setujui | `Approved` (terminal) | Pemegang `LabResultCorrection : Approve` + kode `LAB-REL-{disiplin}`; pengaju sendiri hanya PK/MB beralasan | `VAL-205`, `VAL-209`, `VAL-212`, `VAL-213`, `VAL-214`, `VAL-217` |
| `Submitted` | Tolak | `Rejected` (terminal) | Idem, **bukan** pengaju | `VAL-212`, `VAL-214`..`VAL-217` |
| `Submitted` | Tarik | `Withdrawn` (terminal) | **Pengaju saja** | `VAL-214`, `VAL-216`, `VAL-217` |
| `Submitted` | Waktu berlalu; disiplin dinonaktifkan | `Submitted` (tetap) | — | `INV-111`; persetujuan tertahan `VAL-205` |

**Transisi tidak sah** (wajib ditolak): `Approved`/`Rejected`/`Withdrawn` → apa pun (`409` `VAL-214`); `Submitted` →
`Submitted` lewat ubah isi (tidak ada endpoint ubah isi — tarik lalu ajukan ulang); pengajuan kedua `Submitted` pada
hasil yang sama (`409` `VAL-207`); tolak oleh pengaju (`409` `VAL-216`).

### 18.2 Versi hasil — status disimpan (`LabResultVersion.Status`)

| Dari | Peristiwa | Ke | Catatan |
|---|---|---|---|
| — | Koreksi pertama disetujui | Versi 1 `Current` (disalin dari kolom hasil) lalu langsung `Superseded`; versi 2 `Current` | Dalam satu simpan |
| `Current` | Koreksi berikutnya disetujui | `Superseded`; versi n+1 `Current` | — |
| `Superseded` | apa pun | — | **Ilegal** — versi lama tidak pernah berubah atau dihapus (`INV-107`) |

### 18.3 Hasil (pemeriksaan PK/MB, laporan PA) — tidak berubah status

Pemeriksaan tetap `Released`/hasil tetap *Dirilis* (`LAB-DEC-080`). Keadaan **turunan** baru, tidak disimpan:

| Keadaan turunan | Syarat | Akibat |
|---|---|---|
| *Sedang diajukan koreksi* | Ada pengajuan `Submitted` atas hasil itu | Hasil tetap terlihat bertanda; dokumen seluruh order tertahan (`VAL-221`); order belum `Completed` tidak dapat diselesaikan (`VAL-220`) |
| *Pernah dikoreksi* | Versi berlaku ≥ 2 | Dokumen pasien *Hasil revisi* + tanggal; rekam medis `IsCorrected` |

**Pesanan:** `Completed` tetap `Completed` saat koreksi disetujui (`LAB-DEC-344`); nol transisi pesanan baru.

### 18.4 Kejadian kritis — keadaan turunan baru (mengisi 17.2 *Ditutup — dikoreksi*)

| Keadaan (turunan) | Syarat | Tindakan yang sah |
|---|---|---|
| `SupersededByCorrection` | Tanpa laporan baca ulang **dan** `SupersededAt` terisi | Nol: tidak dieskalasi, tidak menahan order, percobaan tertunda `Superseded`, laporan baca ulang `409` `VAL-218` |

Kejadian `Resolved` tetap `Resolved` walau versinya digantikan. Kejadian baru bagi versi koreksi kritis dimulai dari
`Open` (17.2) dengan jam batas waktu sejak persetujuan. **Satu** pengertian *aktif* = tanpa laporan **dan** tanpa
`SupersededAt` — dipakai seluruh pembaca (`INV-110`).

### 18.5 Percobaan pemberitahuan — nilai baru

| Dari | Peristiwa | Ke |
|---|---|---|
| `Pending`, `Failed` (kejadian kritis) | Kejadian digantikan koreksi | `Superseded` (terminal) |
| — | Koreksi tidak kritis disetujui | `Pending` / `NoAccount` (lonceng koreksi, pola 17.3) |
| `Pending`, `Failed` (lonceng koreksi) | Pekerja | `Sent` / `Failed` / `GaveUp` |

### 18.6 Dokumen hasil pasien — mengisi bagian 15

| Dari | Peristiwa | Ke | Penjaga |
|---|---|---|---|
| Versi dokumen n `Current` | Koreksi disetujui atas pesanan `Completed`, lalu `EnsureIssuedAsync` | Versi n `Superseded` + token dicabut; versi n+1 `Current` | Satu simpan (`INV-112`); persetujuan sensitif versi n **tidak** berpindah |
| Pesanan belum `Completed` | Koreksi disetujui | — (tidak ada versi dokumen) | Versi 1 kelak memuat isi berlaku |

### 18.7 Aktivasi koreksi per disiplin

| Dari | Peristiwa | Ke | Oleh | Penjaga |
|---|---|---|---|---|
| Nonaktif (bawaan, nol baris) | Aktifkan | Aktif | `LabResultCorrectionSetting : Update` | PK/MB: konfirmasi `LAB-SIGN-002` (`VAL-219`) |
| Aktif | Nonaktifkan | Nonaktif | Idem | Pengajuan terbuka tetap ada; persetujuannya tertahan |
