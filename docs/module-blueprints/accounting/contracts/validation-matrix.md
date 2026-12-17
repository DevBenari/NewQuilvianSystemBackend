# Accounting — Validation Matrix

| Field | Value |
|---|---|
| `contract_version` | `ACC-VALIDATION-0.3` |
| Status | `draft` — approval adalah tindakan manusia |
| Owner | Rizki (Product/Domain Owner Accounting) |
| `approved_by` / `approved_at` | Belum ada |
| `input_revision` | `00-interview-decisions.md@3`, `02-backend-architecture.md@3` |
| Traceability | `ACC-DEC-014`, `ACC-DEC-016`, `ACC-DEC-019` sampai `ACC-DEC-025`, `ACC-DEC-027`, `ACC-DEC-037` |
| Perubahan `0.1` → `0.2` | Bagian 8 ditambahkan: aturan mata uang MVP (`ACC-DEC-020`, `ACC-DEC-021`) dimaterialisasikan |
| Dampak kompatibilitas | Kontrak baru |

Pesan pada kolom "Pesan bagi pengguna" ditulis apa adanya untuk ditampilkan di layar. Ditulis
dalam Bahasa Indonesia yang dipahami orang umum, bukan istilah teknis.

## 1. Daftar akun

| Aturan | Berlaku pada | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|---|
| Kode akun wajib | Tambah, ubah | `AccountCode` kosong atau lebih dari 20 karakter | "Kode akun wajib diisi dan maksimal 20 karakter." | `400` |
| Nama akun wajib | Tambah, ubah | `AccountName` kosong atau lebih dari 200 karakter | "Nama akun wajib diisi dan maksimal 200 karakter." | `400` |
| Kode unik per badan hukum | Tambah, ubah | Sudah ada akun berkode sama pada badan hukum yang sama | "Kode akun {kode} sudah dipakai pada badan hukum ini." | `409` |
| Tingkat akun masuk akal | Tambah, ubah | `AccountLevel` di luar 1 sampai 5 | "Tingkat akun harus antara 1 sampai 5." | `400` |
| Induk harus badan hukum sama | Tambah, ubah | `ParentAccountId` menunjuk akun milik badan hukum berbeda | "Akun induk harus berasal dari badan hukum yang sama." | `409` |
| Induk tidak boleh dirinya sendiri | Ubah | `ParentAccountId` sama dengan `Id`, atau membentuk lingkaran | "Akun tidak dapat menjadi induk bagi dirinya sendiri." | `409` |
| Akun induk tidak menerima transaksi | Tambah, ubah | `IsPostable` benar padahal akun punya anak | "Akun induk tidak dapat menerima transaksi. Gunakan akun turunannya." | `409` |
| Menambah anak ke akun bertransaksi | Tambah | Akun yang hendak dijadikan induk sudah punya baris jurnal disahkan | "Akun {kode} sudah memiliki transaksi, sehingga tidak dapat diberi akun turunan." | `409` |
| Kode tidak berubah setelah dipakai | Ubah | `AccountCode` diubah padahal sudah ada baris jurnal disahkan | "Kode akun tidak dapat diubah karena sudah dipakai pada jurnal yang disahkan." | `409` |
| Akun bersaldo tidak dinonaktifkan | Nonaktifkan | Saldo akun bukan nol | "Akun masih bersaldo Rp {jumlah} dan tidak dapat dinonaktifkan. Pindahkan saldonya lebih dahulu lewat jurnal." | `409` |

**Contoh aturan saldo.** Akun `1-1201 Piutang Asuransi X` bersaldo Rp 15.000.000. Petugas menekan
Nonaktifkan. Sistem menolak dengan pesan "Akun masih bersaldo Rp 15.000.000 dan tidak dapat
dinonaktifkan. Pindahkan saldonya lebih dahulu lewat jurnal." Setelah petugas memindahkan
saldonya ke `1-1209 Piutang Lain-lain` lewat jurnal yang disahkan, saldo menjadi nol dan
penonaktifan berhasil.

## 2. Jenis jurnal

| Aturan | Berlaku pada | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|---|
| Kode jenis wajib dan unik | Tambah, ubah | Kosong, lebih dari 10 karakter, atau sudah dipakai | "Kode jenis jurnal wajib diisi, maksimal 10 karakter, dan belum boleh dipakai jenis lain." | `400` atau `409` |
| Awalan nomor wajib | Tambah, ubah | `NumberPrefix` kosong | "Awalan nomor jurnal wajib diisi." | `400` |
| Jenis sistem terkunci | Ubah | Mengubah kode atau awalan nomor pada jenis bertanda sistem | "Jenis jurnal {kode} dipakai sistem dan kode maupun awalan nomornya tidak dapat diubah." | `409` |

## 3. Jurnal — saat disimpan sebagai draft

Aturan pada bagian ini berlaku sejak penyimpanan. Perhatikan bahwa keseimbangan **tidak** termasuk
di sini, sesuai `ACC-DEC-025`.

| Aturan | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|
| Badan hukum wajib | `LegalEntityId` kosong | "Badan hukum wajib dipilih." | `400` |
| Jenis jurnal wajib | `JournalTypeId` kosong atau tidak aktif | "Jenis jurnal wajib dipilih." | `400` |
| Tanggal akuntansi wajib | `AccountingDate` kosong | "Tanggal akuntansi wajib diisi." | `400` |
| Periode harus ada | Tidak ada periode yang memuat tanggal akuntansi pada badan hukum itu | "Belum ada periode akuntansi untuk {bulan tahun}. Minta administrator membangkitkan periode tahun buku ini." | `422` |
| Keterangan wajib | `Description` kosong atau lebih dari 500 karakter | "Keterangan jurnal wajib diisi dan maksimal 500 karakter." | `400` |
| Satu baris satu sisi | Ada baris yang mengisi debit dan kredit sekaligus, atau keduanya nol | "Baris ke-{n}: isi salah satu saja, debit atau kredit, dan nilainya harus lebih dari nol." | `400` |
| Nilai tidak negatif | Ada `DebitAmount` atau `CreditAmount` bernilai negatif | "Baris ke-{n}: nilai tidak boleh negatif. Untuk membalik arah, pindahkan ke sisi sebaliknya." | `400` |
| Nomor baris unik | Ada `LineNumber` kembar dalam satu jurnal | "Nomor baris tidak boleh kembar." | `400` |
| Akun wajib ada dan aktif | `AccountId` tidak ditemukan atau tidak aktif | "Baris ke-{n}: akun tidak ditemukan atau sudah tidak aktif." | `400` |
| Akun harus menerima transaksi | Akun yang dipilih adalah akun induk | "Baris ke-{n}: akun {kode} adalah akun induk dan tidak dapat menerima transaksi." | `409` |
| Akun harus badan hukum sama | Akun milik badan hukum berbeda dari jurnalnya | "Baris ke-{n}: akun {kode} bukan milik badan hukum jurnal ini." | `409` |
| Cost Center wajib pada akun beban | Akun berjenis beban tetapi `CostCenterId` kosong | "Baris ke-{n}: akun beban {kode} wajib menyebutkan unit biaya." | `400` |
| Cost Center harus aktif dan sesuai | Cost Center tidak aktif, atau milik badan hukum berbeda | "Baris ke-{n}: unit biaya tidak aktif atau bukan milik badan hukum jurnal ini." | `409` |
| **Periode menerima jenis jurnal ini** | Status periode menolak jenis jurnal itu | "Periode {nama periode} sudah {status}. {keterangan jenis jurnal yang masih diterima}." | `422` |

**Baris terakhir diratifikasi owner 3 September 2026** (`ACC-TD-014`), menaikkan
`ACC-VALIDATION` dari `0.2` ke `0.3`. Sebelumnya aturan itu hanya terdaftar di bagian 4 — saat
pengajuan dan pengesahan — sehingga draft `JU` ke periode yang sudah tutup sementara tetap
tersimpan dan baru ditolak saat diajukan. Memeriksanya sejak penyimpanan menolak lebih awal
dengan pesan yang sama, dan tidak menghilangkan data apa pun.

Pemeriksaan di bagian 4 **tetap wajib dan tidak berkurang**: periode dapat berubah status sesudah
draft tersimpan, dan hanya pemeriksaan kedualah yang mencegah jurnal masuk ke periode yang sudah
terkunci.

**Contoh pesan bernomor baris.** Petugas mengisi baris ketiga dengan akun `5-1001 Beban Obat`
tetapi lupa mengisi unit biaya. Pesan yang muncul: "Baris ke-3: akun beban 5-1001 wajib
menyebutkan unit biaya." Nomor baris disertakan supaya petugas langsung tahu baris mana yang
harus diperbaiki, tanpa menebak.

## 4. Jurnal — saat diajukan dan saat disahkan

Sembilan syarat berikut diperiksa saat pengajuan, lalu **diperiksa ulang** saat pengesahan.
Seluruh aturan bagian 3 juga tetap berlaku.

| Aturan | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|
| Minimal dua baris | Jurnal punya kurang dari dua baris | "Jurnal harus memiliki sekurang-kurangnya dua baris." | `400` |
| Debit sama dengan kredit | Total debit tidak sama persis dengan total kredit | "Jurnal belum seimbang. Total debit Rp {debit}, total kredit Rp {kredit}, selisih Rp {selisih}." | `400` |
| Periode menerima jenis ini | Status periode menolak jenis jurnal ini | "Periode {nama periode} sudah {status}. {keterangan jenis jurnal yang masih diterima}." | `422` |
| Bukan menyetujui jurnal sendiri | Penyetuju sama dengan pembuat jurnal | "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri." | `403` |
| Alasan penolakan wajib | Menolak tanpa mengisi alasan | "Alasan penolakan wajib diisi." | `400` |

**Contoh pesan selisih.** Petugas menyusun jurnal berisi debit Beban Obat Rp 3.000.000, debit
Beban Alat Habis Pakai Rp 1.500.000, dan kredit Persediaan Farmasi Rp 4.000.000. Saat menekan
Ajukan, muncul pesan: "Jurnal belum seimbang. Total debit Rp 4.500.000, total kredit
Rp 4.000.000, selisih Rp 500.000." Angka selisih disertakan supaya petugas tidak perlu
menghitung sendiri.

**Contoh pesan periode.** Jurnal Umum hendak disahkan ke periode yang sudah tutup sementara.
Pesan yang muncul: "Periode September 2026 sudah ditutup sementara. Hanya jurnal penyesuaian dan
pembalikan yang masih dapat disahkan."

## 5. Pembalikan dan koreksi

| Aturan | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|
| Hanya jurnal disahkan yang dapat dibalik | Jurnal belum berstatus disahkan | "Hanya jurnal yang sudah disahkan yang dapat dibalik." | `409` |
| Tidak boleh dibalik dua kali | Sudah ada jurnal pembalik yang menunjuk jurnal ini | "Jurnal ini sudah pernah dibalik dengan jurnal {nomor}." | `409` |
| Alasan wajib | `Reason` kosong | "Alasan pembalikan wajib diisi." | `400` |
| Cara koreksi wajib dipilih | `CorrectionType` kosong | "Pilih cara koreksi: pembalikan penuh atau jurnal penyesuaian." | `400` |
| Penyesuaian wajib punya baris | Cara koreksi penyesuaian tetapi `AdjustmentLines` kosong | "Jurnal penyesuaian harus memiliki baris selisih." | `400` |
| Penyesuaian harus seimbang | Baris selisih tidak seimbang | "Baris penyesuaian belum seimbang. Selisih Rp {selisih}." | `400` |
| Periode tujuan menerima | Periode tujuan jurnal pembalik menolak | "Periode {nama periode} tidak menerima jurnal pembalik." | `422` |

> **Sejak Phase 2:** penyesuaian yang **barisnya** menunjuk control account ditolak `422`; pembalikan
> penuh tidak terkena. Lihat bagian 3b Phase 2 (`ACC-DEC-072`, usulan `ACC-VALIDATION-0.7`).

## 6. Periode akuntansi

| Aturan | Berlaku pada | Kondisi | Pesan bagi pengguna | Kode |
|---|---|---|---|---|
| Tahun buku belum ada | Bangkitkan | Periode tahun buku itu sudah pernah dibangkitkan | "Periode tahun buku {tahun} sudah pernah dibuat untuk badan hukum ini." | `409` |
| Tahun buku masuk akal | Bangkitkan | Tahun di luar 2000 sampai 2100 | "Tahun buku tidak masuk akal." | `400` |
| Alasan pembukaan wajib | Buka kembali | `Reason` kosong | "Alasan pembukaan kembali wajib diisi." | `400` |
| Hanya periode tertutup yang dibuka | Buka kembali | Periode masih terbuka | "Periode ini masih terbuka." | `409` |
| Hanya periode terbuka yang ditutup | Tutup | Periode sudah tutup permanen | "Periode ini sudah ditutup permanen." | `409` |
| Periode tidak dapat dihapus | Hapus | Selalu | "Periode akuntansi tidak dapat dihapus." | `409` |

## 7. Aturan yang bukan validasi isian

Empat hal berikut sering disangka validasi, padahal bukan. Semuanya ditegakkan di service dan
tidak pernah bergantung pada isian yang dikirim frontend.

| Hal | Kenapa bukan validasi isian |
|---|---|
| Nomor jurnal | Dibangkitkan sistem saat penyimpanan, tidak pernah dikirim pengguna |
| Periode akuntansi jurnal | Ditentukan sistem dari tanggal akuntansi, tidak pernah dipilih pengguna |
| `TotalDebit` dan `TotalCredit` pada jurnal | Dihitung sistem dari baris, nilai yang dikirim frontend diabaikan |
| Pengguna yang mengajukan, menyetujui, dan mengesahkan | Diambil dari pengguna yang sedang masuk, tidak pernah dari isian form |

Aturan terakhir penting untuk keamanan: **jangan pernah menerima identitas pelaku dari isian
form.** Bila diterima dari form, siapa pun dapat mengaku sebagai orang lain, dan `ACC-DEC-016`
menjadi tidak berarti.

## 8. Mata uang — `ACC-DEC-020` dan `ACC-DEC-021`

Bagian ini memateralisasikan dua keputusan yang sudah tertutup. Ia tidak membuka keduanya
kembali dan tidak menambah kemampuan apa pun ke MVP.

| Aspek | Ketentuan MVP |
|---|---|
| Base currency | `IDR` |
| Mata uang transaksi yang diterima untuk posting | `IDR` **saja** |
| Keseimbangan `TotalDebit` = `TotalCredit` | Diukur dalam `IDR` |
| Kolom `CurrencyCode` pada tabel jurnal MVP | **Tidak ada** |

Jurnal MVP seluruhnya dibuat manusia lewat layar Jurnal Manual dan implisit berdenominasi `IDR`.
Karena tidak ada jalur masuk mata uang lain, tidak ada kolom mata uang, dan **tidak ada validasi
isian mata uang di MVP** — tidak ada isian yang perlu divalidasi.

### Yang berlaku ketika Phase 2 menerima kejadian dari luar

Envelope kejadian Finance/AR/AP → Accounting **wajib** membawa `CurrencyCode` walaupun MVP hanya
`IDR`, supaya penolakan dapat dilakukan secara sah. Bila `CurrencyCode != "IDR"`:

| Ketentuan | Isi |
|---|---|
| Konversi otomatis | **Jangan dilakukan** |
| Posting ke buku besar | **Jangan dilakukan** |
| Hasil | State pemrosesan tertolak yang eksplisit dan terlihat, dapat diambil ulang setelah keputusan multi-currency turun |

Kontraknya ada di [cross-module-contract.md](cross-module-contract.md) bagian 4.

### `DEFERRED` — jangan ditambahkan ke MVP

Posting multi-currency, kurs, selisih kurs terealisasi, selisih kurs belum terealisasi, dan
revaluasi mata uang asing. Kelimanya menunggu keputusan tersendiri.


---

# PHASE 2 (`ACC-PH-006`) — Rencana, belum tersedia

| Field | Nilai |
|---|---|
| `contract_version` | `ACC-VALIDATION-0.6` |
| `last_changed_in` | `ACC-VALIDATION-0.6` — 9 September 2026, dua bidang penelusuran wajib `ACC-DEC-060`. Sebelumnya `0.5` (baris posting `ACC-DEC-058`) dan `0.4` |
| Amandemen menunggu ratifikasi | **`ACC-VALIDATION-0.7` (usulan) — 11 September 2026.** Bagian 3 dan 3b diselaraskan dengan `ACC-DEC-072` dan `ACC-DEC-073`: penyesuaian `JP` dan template berulang ikut terkena larangan control account, template dicabut dari daftar jalur sah, pesan penolakan menyebut akunnya, dan tabel jalur yang terkena ditambahkan. **Status `approved` di bawah belum diubah** — menunggu ratifikasi Rizki |
| Penyesuaian atas keputusan owner | **`ACC-VALIDATION-0.8` — approved Rizki, 24 September 2026 (`GATE-DESAIN-0924`).** Menuliskan `ACC-DEC-084`..`087`: pengecualian `Amount` untuk pesan saldo, empat aturan `SubledgerBalance`, balasan kiriman ulang membawa tanda terima keadaan terkini, dan larangan tertulis `JASA_MEDIS` pada aturan `PENGAKUAN-PIUTANG`. Dasarnya keputusan owner yang sudah `approved`, sehingga tidak menunggu ratifikasi `0.7` |
| Penyesuaian atas keputusan owner (3) | **`ACC-VALIDATION-0.10` — approved Rizki, 28 September 2026**, bersama roadmap backend revisi 6. Dua aturan `ACC-DEC-096` di bagian 2 (`BE-ACC-P2-030`) |
| Penyesuaian atas keputusan owner (2) | **`ACC-VALIDATION-0.9` — approved Rizki, 28 September 2026 (`GATE-DESAIN-0928`).** Bagian 4 bertambah dua aturan penolakan rekonsiliasi saldo subledger — saat Ajukan dan saat Tutup Permanen (`ACC-DEC-076`, `111`) — dan bagian 4b baru untuk endpoint `GET /reconciliation/subledger-comparison`. **Nol aturan baru pada penerimaan pesan saldo** (`ACC-DEC-110`) |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Rizki / 8 September 2026 |
| Traceability | `ACC-DEC-044` sampai `ACC-DEC-057`; `ACC-DEC-084` sampai `ACC-DEC-087` *(`0.8`)*; `ACC-DEC-107` sampai `ACC-DEC-113` *(`0.9`)* |

## 1. Menerima kejadian keuangan

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| **Dua belas** bidang wajib terisi | Terima | Salah satu bidang `ACC-DEC-048` atau `ACC-DEC-060` kosong | `400` | "Pesan kejadian tidak lengkap. Bidang berikut wajib diisi: ..." |
| `CorrelationId` dan `CausationId` wajib | Terima | Salah satunya kosong atau bernilai `Guid.Empty` | `400` | "Pesan kejadian wajib membawa penelusuran ke transaksi asal." |
| Mata uang harus rupiah | Terima | `CurrencyCode` bukan `IDR` | `409` | "Sistem akuntansi hanya menerima rupiah." |
| Nilai tidak boleh nol atau negatif | Terima | `Amount <= 0`, **kecuali** pesan saldo subledger | `400` | "Nilai kejadian harus lebih besar dari nol." — pesan saldo boleh nol atau negatif (`ACC-DEC-087`) |
| **Rincian saldo wajib pada pesan saldo** *(`0.8`)* | Terima | `EventTypeCode` kode saldo tetapi `SubledgerBalance` kosong, **atau** jenis lain membawa `SubledgerBalance` | `400` | "Rincian saldo subledger hanya dan wajib ada pada pesan saldo subledger." |
| **Kode periode saldo sah** *(`0.8`)* | Terima | `SubledgerBalance.AccountingPeriodCode` bukan bentuk `YYYY-MM`, atau periodenya tidak ada untuk badan hukum itu | `400` | "Periode akuntansi {kode} tidak dikenal untuk badan hukum ini." |
| **Akun saldo harus control account** *(`0.8`)* | Terima | `SubledgerBalance.ControlAccountCode` tidak ada, beda badan hukum, atau bukan control account | `400` | "Akun {kode} bukan akun kontrol pada badan hukum ini." |
| **Versi pesan saldo berupa bilangan bulat** *(`0.8`)* | Terima | Pesan saldo dengan `SourceVersion` yang bukan bilangan bulat positif | `400` | "Versi pesan saldo harus bilangan bulat positif." — urutan versi menentukan saldo mana yang berlaku (`02-backend-architecture.md` bagian 22.6) |
| **Pesan saldo tanpa komponen** *(`0.8`)* | Terima | Pesan saldo membawa `Components` | `400` | "Pesan saldo subledger tidak boleh membawa rincian komponen." |
| Jenis kejadian harus dikenal | Terima | `EventTypeCode` tidak ada di daftar jenis | `422` | "Jenis kejadian belum terdaftar. Kejadian ditahan sampai jenisnya ditambahkan." |
| Badan hukum harus ada dan aktif | Terima | `LegalEntityId` tidak ditemukan | `422` | "Badan hukum tidak ditemukan." |
| **Nomor kejadian unik** | Terima | `EventNumber` sudah pernah diterima | `200` | Bukan penolakan. Mengembalikan `AccountingEventReceiptDto` keadaan terkini — nomor jurnal yang sama bila sudah terjurnal (`ACC-DEC-035`, `ACC-DEC-085`) |
| **Kunci gabungan unik** | Terima | Modul asal + nomor transaksi + jenis + versi sudah pernah | `200` | Sama seperti di atas; jaring pengaman kedua |
| Aturan posting harus ada | Proses | Jenis kejadian belum punya aturan aktif | `422` | "Jenis kejadian ini belum dipetakan ke akun mana pun. Kejadian ditahan." |
| **Tidak boleh memuat pengenal pasien** | Terima | Pesan memuat nama, nomor rekam medis, atau nomor kunjungan | `400` | "Pesan kejadian tidak boleh memuat identitas pasien." |

## 2. Aturan posting

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| Satu jenis kejadian satu aturan aktif per badan hukum | Tambah, Ubah | Jenis itu sudah punya aturan aktif | `409` | "Jenis kejadian ini sudah punya aturan posting aktif." |
| **Minimal dua baris** | Tambah, Ubah | Baris kurang dari dua | `400` | "Aturan posting minimal memiliki dua baris." |
| **Aturan harus dapat seimbang** | Tambah, Ubah | Total sisi debit tidak dapat sama dengan sisi kredit untuk komponen mana pun | `400` | "Aturan posting ini tidak akan pernah menghasilkan jurnal yang seimbang." |
| Akun tiap baris harus menerima transaksi | Tambah, Ubah | Salah satu baris menunjuk akun induk | `422` | "Akun induk tidak dapat menerima transaksi." |
| Seluruh akun harus sebadan hukum | Tambah, Ubah | Ada baris berakun badan hukum berbeda | `409` | "Seluruh akun pada aturan posting harus berasal dari badan hukum yang sama." |
| Baris akun beban wajib cost center | Tambah, Ubah | Baris berakun `Expense` tanpa `CostCenterId` | `400` | "Baris akun beban wajib mencantumkan cost center." (`ACC-DEC-019`) |
| **Komponen kejadian harus terpakai** | Proses kejadian | Kejadian membawa komponen yang tidak dipakai baris aturan mana pun | `422` | "Kejadian membawa rincian nilai yang belum dipetakan. Kejadian ditahan." |
| **Komponen baris aturan harus tersedia** | Proses kejadian | Baris aturan memakai komponen yang tidak dibawa kejadian | `422` | "Rincian nilai yang dibutuhkan aturan posting tidak ada pada kejadian." |
| Aturan yang masih dipakai tidak boleh dihapus | Nonaktifkan | Masih ada kejadian tertahan yang menunggunya | `409` | "Masih ada kejadian yang menunggu aturan ini." |
| **Tidak ada aturan posting untuk jenis Saldo Subledger** *(`0.10`, `ACC-DEC-096`)* | Tambah, Ubah | Jenis kejadian yang ditunjuk ber-`EventKind = SaldoSubledger`, termasuk aturan lama yang sudah berjenis itu | `422` | "Jenis kejadian {kode} berperlakuan Saldo Subledger. Pesan saldo tidak pernah menjadi jurnal, sehingga tidak memerlukan aturan posting." — menonaktifkan aturan lama tetap diterima |
| **Jenis ber-aturan aktif tidak diubah menjadi Saldo Subledger** *(`0.10`, `ACC-DEC-096`)* | Ubah jenis kejadian | Perlakuan diubah menjadi `SaldoSubledger` saat jenis itu masih punya aturan posting aktif | `409` | "Jenis kejadian ini masih punya aturan posting aktif. Nonaktifkan aturannya lebih dahulu." |
| **`PENGAKUAN-PIUTANG` tanpa `JASA_MEDIS`** *(`0.8`, aturan tertulis)* | Tambah, Ubah | Aturan jenis `PENGAKUAN-PIUTANG` memuat baris berkomponen `JASA_MEDIS` | — | **Tidak ditegakkan kode** (`ACC-DEC-086`). Diperiksa saat penyusunan dan peninjauan aturan posting. Bila terlanggar, setiap kejadian piutang Tertahan lewat aturan "komponen baris aturan harus tersedia" di atas |

## 3. Jurnal berulang

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| Baris template harus seimbang | Tambah, Ubah | Total debit tidak sama dengan total kredit | `400` | "Total debit dan kredit template harus sama." |
| Minimal dua baris | Tambah, Ubah | Baris kurang dari dua | `400` | "Template jurnal minimal memiliki dua baris." |
| Satu baris hanya satu sisi | Tambah, Ubah | Debit dan kredit terisi bersamaan pada satu baris | `400` | "Satu baris hanya boleh diisi debit saja atau kredit saja." |
| Akun beban wajib cost center | Tambah, Ubah | Baris berakun `Expense` tanpa `CostCenterId` | `400` | "Baris akun beban wajib mencantumkan cost center." (`ACC-DEC-019`) |
| **Satu template satu terbit per periode** | Terbitkan | Template sudah terbit untuk periode itu | `409` | "Template ini sudah diterbitkan untuk periode tersebut." |
| Periode harus menerima pencatatan | Terbitkan | Periode `SoftClosed`, `Closed`, atau `PendingClosingApproval` | `422` | "Periode tujuan tidak menerima pencatatan baru." |
| Template nonaktif tidak terbit | Terbitkan | `IsActive = false` | `409` | "Template sedang tidak aktif." |
| **Template tidak menunjuk control account** *(usulan `0.7`)* | Tambah, Ubah, **Aktifkan** | Ada baris template menunjuk akun ber-`IsControlAccount = true` | `422` | Lihat bagian 3b (`ACC-DEC-073`). **Tidak** diperiksa ulang saat terbit |

## 3b. Jurnal manual ke control account

> **Amandemen menunggu ratifikasi — `ACC-VALIDATION-0.7`, 11 September 2026.** Bagian ini
> diselaraskan dengan `ACC-DEC-072` dan `ACC-DEC-073`. Tiga perubahan terhadap `0.6`: (1) jalur
> penyesuaian `JP` dan template berulang ikut terkena aturan; (2) **template berulang dicabut dari
> daftar jalur sah** — kalimat `0.6` bertentangan dengan `ACC-DEC-064`, yang hanya mengizinkan
> kejadian akuntansi atau subledger; (3) pesan penolakan menyebut akunnya, sesuai acceptance (1)
> `BE-ACC-P2-012`. Kalimat `0.6` yang digantikan: *"Jurnal yang lahir dari kejadian akuntansi,
> template berulang, dan jurnal penutup tahun tidak terkena aturan ini."*

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| **Control account menolak jurnal manual** | Simpan, Ubah, Ajukan | Ada baris jurnal manual menunjuk akun ber-`IsControlAccount = true` | `422` | "Akun {kode} {nama} hanya dapat dicatat lewat kejadian akuntansi, bukan jurnal manual." |
| **Penyesuaian tidak boleh menyentuh control account** | Balik — `CorrectionType = Adjustment` | Ada **baris penyesuaian** menunjuk akun control, apa pun isi jurnal asalnya | `422` | "Akun {kode} {nama} hanya dapat dicatat lewat kejadian akuntansi, bukan jurnal penyesuaian." (`ACC-DEC-072`) |
| **Template tidak boleh menunjuk control account** | Tambah, Ubah, Aktifkan template | Ada baris template menunjuk akun control | `422` | "Akun {kode} {nama} hanya dapat dicatat lewat kejadian akuntansi, bukan template jurnal berulang." (`ACC-DEC-073`) |
| Penandaan control account hanya oleh yang berhak | Ubah akun | Pengguna tanpa hak mengubah `IsControlAccount` | `403` | — |

Bila lebih dari satu baris menunjuk akun control, pesannya menyebut seluruh akun itu — penolakan
satu per satu memaksa petugas menyimpan berulang kali hanya untuk menemukan semuanya.

### Jalur yang terkena dan yang tidak

| Jalur | Terkena? | Alasan |
|---|:---:|---|
| Form Jurnal — Simpan, Ubah, Ajukan | **Ya** | Baris disusun manusia |
| Penyesuaian `JP` lewat `POST /journals/{id}/reverse` | **Ya** | Baris penyesuaian diketik bebas dan dapat dibuat atas jurnal Disahkan mana pun (`ACC-DEC-072`) |
| Template berulang — Tambah, Ubah, Aktifkan | **Ya** | Ditolak di hulu, selagi masih ada manusia yang membaca pesannya (`ACC-DEC-073`) |
| Draft hasil template, atau jurnal pembalik, yang **barisnya diubah** lewat Form Jurnal | **Ya** | Begitu diubah manusia, barisnya bukan lagi hasil jalur otomatis |
| Pembalikan penuh `JB` lewat `POST /journals/{id}/reverse` | Tidak | Hanya membalik baris jurnal asal; tidak dapat memasukkan akun yang tidak ada di jurnal asal (`ACC-DEC-072`) |
| Draft hasil template yang barisnya belum diubah, saat diajukan | Tidak | Templatenya sudah diperiksa saat disimpan dan diaktifkan (`ACC-DEC-073`) |
| Jurnal penutup tahun hasil `POST /year-end-closing/generate` | Tidak | Disusun sistem dari saldo pendapatan dan beban |
| Jurnal dari kejadian akuntansi (`P2-1`) | Tidak | Jalur sah menurut `ACC-DEC-064`. Belum berdiri |

**Asal-usul jurnal dikenali dari datanya, bukan dari kode jenis jurnal.** Form Jurnal menerima
jenis jurnal apa pun, termasuk `JB` dan `JT`. Diperiksa 11 September 2026: `JB/2026/09/00001`
berjenis Jurnal Pembalik tetapi dibuat lewat Form Jurnal. Pengecualian menurut kode jenis dapat
diakali siapa pun yang memilih jenis itu di layar. Penanda asal-usul yang dipakai ditetapkan dan
dibuktikan pada `BE-ACC-P2-012`.

**Sisa risiko yang diterima (`ACC-DEC-073`):** template yang sudah aktif, lalu salah satu akunnya
baru ditandai control, tetap terbit sampai dinonaktifkan atau diubah.

## 4. Penutupan periode

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| Tidak boleh ada jurnal belum disahkan | Ajukan | Ada jurnal `Draft`, `PendingApproval`, atau `Approved` di periode itu *(diperluas `0.11`, approved 29 September 2026: ditambah jurnal **hasil kejadian** berstatus `Rejected`, `ACC-DEC-120`; jurnal manual `Rejected` tetap tidak dihitung)* | `409` | "Masih ada N jurnal yang belum disahkan." |
| Tidak boleh ada kejadian gagal *(diselaraskan `ACC-DEC-095`, `BE-ACC-P2-029`)* | Ajukan | Ada kejadian berstatus `Gagal` pada periode itu. "Pada periode itu" berarti: (a) tanggal akuntansinya di dalam periode itu, **atau** (b) tanggalnya jatuh di periode yang tidak menerima jenis jurnalnya dan periode tujuan pertamanya menurut `ACC-DEC-047` adalah periode itu. Jenis jurnal diambil dari aturan posting aktif jenis kejadiannya; bila tidak ada — termasuk pesan saldo — tujuannya periode `Open` paling awal. Kejadian bertanggal di periode yang belum dibangkitkan tidak dipindahkan ke mana pun | `409` | "Masih ada N kejadian keuangan yang gagal diproses." |
| **Seluruh shift kasir periode itu harus tertutup** | Ajukan | Belum ada kejadian `CASH_SHIFT_CLOSED` untuk salah satu shift pada periode itu | `409` | "Masih ada shift kasir yang belum ditutup." (`ACC-DEC-065`) |
| **Rekonsiliasi saldo subledger harus bersih** *(`0.9`)* | Ajukan | Rekonsiliasi sudah berlaku untuk periode itu (`ACC-DEC-107`) **dan** ada control account yang menahan: akun wajib belum menerima saldo, saldonya bertanggal cut-off bukan akhir periode, atau berselisih; atau akun tidak wajib berselisih (`ACC-DEC-108`, `110`) | `409` | "Rekonsiliasi saldo subledger periode {nama periode} belum bersih: {rincian}." — contoh rincian "1 control account belum menerima saldo subledger, 1 berselisih." (`ACC-DEC-076`, `111`) |
| Periode harus berstatus `Open` | Ajukan | Status bukan `Open` | `409` | "Periode ini tidak dalam keadaan terbuka." |
| **Tutup permanen menuntut rekonsiliasi bersih** *(`0.9`)* | Tutup permanen (`SoftClosed` → `Closed`) | Keadaan yang sama dengan baris rekonsiliasi di atas, dihitung ulang saat itu | `409` | "Periode {nama periode} belum dapat ditutup permanen: rekonsiliasi saldo subledger belum bersih — {rincian}." (`ACC-DEC-111`) |
| **Penyetuju bukan pengaju** | Setujui | `ActionBy == ClosingSubmittedBy` | `403` | "Penutupan tidak dapat disetujui oleh orang yang mengajukannya." |
| Penolakan wajib beralasan | Tolak | `ActionNote` kosong | `400` | "Alasan penolakan wajib diisi." |
| Pembukaan kembali wajib beralasan | Buka kembali | Alasan kosong | `400` | "Alasan pembukaan kembali wajib diisi." (`ACC-DEC-027`) |

**Kejadian tertahan bukan penghalang, hanya peringatan.** Ini penerapan `ACC-DEC-051` yang mudah
salah baca: yang menghalangi adalah kejadian **`Gagal`**, bukan **`Tertahan`**. Keduanya tetap
ditampilkan pada daftar periksa, tetapi hanya yang pertama menahan tombol Ajukan.

**Tanpa jalan pengecualian** (`ACC-DEC-113`). Tidak ada hak, isian, atau tombol yang meloloskan
periode dari dua aturan rekonsiliasi di atas. Selisih dibereskan di sumbernya: Finance menyatakan
ulang saldo dengan versi lebih tinggi, atau Accounting membalik jurnal yang keliru.

**Contoh.** Saldo Kas Kasir di buku besar per 30 September Rp 25.000.000; saldo yang diterima dari
Finance Rp 24.999.500. Selisih Rp 500 menahan Ajukan, dan kalau selisih itu baru muncul sesudah
periode disetujui, ia menahan Tutup Permanen.

## 4b. Rekonsiliasi saldo subledger — endpoint baca *(`0.9`)*

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| Periode wajib disebutkan | Lihat perbandingan | `accountingPeriodId` kosong | `400` | "Periode akuntansi wajib disebutkan." |
| Periode harus ada | Lihat perbandingan | Periode tidak ditemukan atau sudah dihapus | `404` | "Periode akuntansi tidak ditemukan." |
| Badan hukum utama | Lihat perbandingan | Penjaga `ACC-DEC-043` | `409` | Sama dengan endpoint Accounting lain |

Badan hukum tanpa control account **bukan** pelanggaran: jawabannya `200` berdaftar kosong, sama
seperti `gl-balances`.

## 4c. Jurnal hasil kejadian *(`0.11`, approved Rizki 29 September 2026, `GATE-DESAIN-0929`)*

Dasar: `ACC-DEC-116`..`121`. "Jurnal hasil kejadian" = jurnal yang ditunjuk `AccAccountingEvent.JournalId`
milik kejadian yang tidak terhapus. Pemeriksaan status jurnal yang sudah ada (bagian 1) berjalan
**lebih dulu**; aturan di bawah hanya berlaku untuk jurnal `Draft` dan `Rejected`.

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| **Jurnal hasil kejadian tidak dapat disunting** | Ubah (`PUT /journals/{id}`) | Jurnal hasil kejadian, `Draft` atau `Rejected` | `409` | "Jurnal {nomor jurnal} dibentuk dari kejadian {nomor kejadian} dan tidak dapat diubah. Hapus jurnal ini untuk menjurnal ulang kejadiannya, atau minta Finance mengirim kejadian pembalik." (`ACC-DEC-119`) |
| **Jurnal hasil kejadian `Rejected` boleh dihapus** | Hapus (`DELETE /journals/{id}`) | — (pengecualian atas "yang ditolak tidak dapat dihapus") | `200` | "Jurnal draft {nomor jurnal} berhasil dihapus. Kejadian {nomor kejadian} kembali berstatus Gagal." (`ACC-DEC-118`) |
| Jurnal hasil kejadian `Draft` dihapus | Hapus | — | `200` | Sama dengan baris di atas (`ACC-DEC-116`) |
| Jurnal **manual** `Rejected` tetap tidak dapat dihapus | Hapus | Jurnal `Rejected` yang bukan hasil kejadian | `409` | "Jurnal yang sudah pernah ditolak tidak dapat dihapus. Perbaiki lalu ajukan kembali." — tidak berubah |
| Kejadian berubah bersamaan | Hapus | Saat disimpan, kejadian sumbernya sudah tidak `Terjurnal` atau tidak lagi menunjuk jurnal itu | `409` | "Kejadian {nomor kejadian} berubah bersamaan. Muat ulang rincian jurnal lalu coba lagi." Nol perubahan tersimpan |

**Contoh.** `PUT /journals/231bfe04-…` atas `JU/2031/01/00003` yang dibentuk `EVT-UJI-034A`, walau
hanya mengubah keterangan → `409` dengan pesan baris pertama. `DELETE` atas jurnal yang sama →
`200`, dan `GET /accounting-events/{id}` untuk `EVT-UJI-034A` kini menjawab status `Gagal`.

## 5. Tutup tahun

| Aturan | Tindakan | Kapan dilanggar | Kode | Pesan bagi pengguna |
|---|---|---|---|---|
| Seluruh periode tahun itu harus tertutup | Susun | Ada periode masih `Open` atau `PendingClosingApproval` | `409` | "Masih ada periode tahun ini yang belum ditutup." |
| Akun laba ditahan harus sudah ditetapkan | Susun | Pengaturan akuntansi kosong | `422` | "Akun laba ditahan belum ditetapkan pada pengaturan akuntansi." |
| Akun laba ditahan harus berjenis Ekuitas | Simpan pengaturan | Akun bukan `Equity` | `422` | "Akun laba ditahan harus akun berjenis Ekuitas." |
| Jurnal penutup tahun tidak boleh ganda | Susun | Tahun itu sudah punya jurnal `JT` | `409` | "Jurnal penutup tahun ini sudah pernah disusun." |
| Tidak menyusun bila tidak ada saldo | Susun | Seluruh akun pendapatan dan beban bersaldo nol | `422` | "Tidak ada saldo pendapatan maupun beban yang perlu ditutup." |


---

## 6. Buku besar, laba rugi, dan neraca *(`ACC-VALIDATION-0.12`, **`approved`** Rizki 24 November 2026, `GATE-DESAIN-1124`)*

Dasar: `ACC-DEC-141`..`155`; kontrak `ACC-API-0.17`. Seluruh aturan di bawah berlaku pada endpoint
baca dan unduhan yang sama. Tidak ada aturan yang menulis data.

| ID | Aturan | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|
| `VAL-GL-01` | `CostCenterId` pada mutasi atau laba rugi harus menunjuk unit biaya yang ada, belum dihapus, dan milik `LegalEntityId` yang sama. Unit biaya nonaktif **diterima**, karena baris lama boleh mencatatnya | `400` | "Unit biaya tidak ditemukan pada badan hukum ini." | Unit Radiologi milik badan hukum B dikirim untuk laporan badan hukum A → ditolak |
| `VAL-GL-02` | `DateTo` tidak boleh mendahului `DateFrom` — aturan lama, berlaku juga pada `summary` dan `export` | `400` | "Tanggal akhir tidak boleh mendahului tanggal mulai." | 30 November s.d. 1 November → ditolak |
| `VAL-GL-03` | Akun pada mutasi harus ada — aturan lama | `404` | "Akun tidak ditemukan." | — |
| `VAL-GL-04` | `PeriodCode` wajib, berbentuk `YYYY-MM` | `400` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." | `2026/11` → ditolak |
| `VAL-GL-05` | Periode harus ada pada badan hukum itu — pesan sama dengan neraca saldo | `404` | "Periode akuntansi tidak ditemukan." | `2019-11` padahal tahun buku 2019 belum dibuat → ditolak |
| `VAL-GL-06` | Unduhan buku besar paling banyak 50.000 baris | `422` | "Mutasi terlalu banyak untuk diunduh sekaligus ({n} baris). Persempit rentang tanggal." | 64.120 baris → ditolak; layar tetap dapat menampilkannya per halaman |
| `VAL-GL-07` | `CostCenterId` pada neraca **diabaikan**, tidak ditolak | — | — | Layar lama yang terlanjur mengirimnya tetap menerima neraca utuh |
| `VAL-GL-08` | Periode pembanding yang tidak ada **bukan** galat | `200` | `ComparisonUnavailableReason`: "Periode {nama} belum ada di sistem." | Tahun buku pertama 2026 → pembanding `null` |
| `VAL-GL-09` | Neraca tidak seimbang **bukan** galat (`ACC-DEC-154`) | `200` | `IsBalanced = false`, `Difference` terisi | Selisih Rp 100 → laporan tetap tampil |
| `VAL-GL-10` *(delta `ACC-DEC-157`, approved Rizki 25 November 2026)* | Unduhan neraca saldo paling banyak 50.000 baris akun — batas yang sama dengan buku besar | `422` | "Neraca saldo terlalu banyak untuk diunduh sekaligus ({n} baris akun)." | Dalam praktik tidak tercapai: jumlah baris = jumlah akun yang bergerak, misalnya 112 |

**Yang sengaja tidak divalidasi:** status periode. Periode `Open`, `Closing`, `Closed` maupun yang
dibuka kembali boleh dilaporkan (`ACC-DEC-144` butir 5), karena yang dihitung tetap hanya jurnal
`Posted`.


---

## 7. Master COA — kode otomatis, jenis warisan, klasifikasi *(`ACC-VALIDATION-0.13`, **`approved`** Rizki 25 November 2026, `GATE-DESAIN-1125`)*

Dasar: `ACC-DEC-163`..`170`, `172`, `173`; kontrak `ACC-API-0.18`; `02-backend-architecture.md`
bagian 26. Aturan bagian 1 yang lama (tingkat, lingkaran, induk bertransaksi, kode terkunci sesudah
`Posted`, saldo nol saat nonaktif) **tetap berlaku** dan tidak diulang di sini; pratinjau
`GET next-code` memakai aturan induk lama dengan kode status dan pesan yang sama.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-COA-01` | Kode yang diisi manual paling panjang 20 karakter. Kode kosong **bukan** galat pada tambah — berarti otomatis | `POST` | `400` | "Kode akun maksimal 20 karakter." | 21 karakter → ditolak |
| `VAL-COA-02` | Kode unik per badan hukum — aturan lama, kini juga untuk kode impor | `POST`, `PUT` | `409` | "Kode akun 1-1005 sudah dipakai pada badan hukum ini." (lama) | — |
| `VAL-COA-03` | Akun tanpa induk wajib menyebut jenis 1–5 | `POST`, `next-code` | `400` | "Jenis akun wajib dipilih untuk akun tingkat 1." / "Jenis akun tidak dikenal." | Jenis `0` → ditolak |
| `VAL-COA-04` | Jenis yang dikirim untuk akun berinduk harus sama dengan jenis induk; kosong = diwarisi | `POST`, `next-code` | `409` | "Jenis akun harus sama dengan akun induk 1-1000 (Aset)." | Induk 1-1000 + jenis Liabilitas → ditolak |
| `VAL-COA-05` | Induk baru saat Ubah Akun harus berjenis sama dengan akun itu | `PUT` | `409` | sama dengan `VAL-COA-04` | 2-1001 Utang Pemasok dipindah ke 1-1000 → ditolak |
| `VAL-COA-06` | Satu akar `{jenis}-0000` per jenis per badan hukum, bila kode disusun otomatis | `POST`, `next-code` | `409` | "Akun tingkat 1 untuk jenis Aset sudah ada (1-0000). Tambahkan akun di bawahnya." | Akar Aset kedua → ditolak |
| `VAL-COA-07` | Nilai klasifikasi dan sub-klasifikasi harus ada di daftar enum | `POST`, `PUT` | `400` | "Klasifikasi laporan tidak dikenal." | `reportClassification: 3` → ditolak |
| `VAL-COA-08` | Klasifikasi hanya untuk akun Aset dan Liabilitas | `POST`, `PUT` | `400` | "Klasifikasi Lancar/Tidak Lancar hanya untuk akun Aset dan Liabilitas." | 4-1002 Pendapatan Rawat Inap diisi Lancar → ditolak |
| `VAL-COA-09` | Sub-klasifikasi hanya untuk akun Aset | `POST`, `PUT` | `400` | "Sub-klasifikasi aset lancar hanya untuk akun Aset." | 2-1001 diisi Piutang → ditolak |
| `VAL-COA-10` | Sub-klasifikasi hanya bila klasifikasi efektif akun itu sesudah perubahan adalah Lancar | `POST`, `PUT` | `400` | "Sub-klasifikasi aset lancar hanya untuk akun berklasifikasi Lancar. Klasifikasi akun ini: {Tidak Lancar \| belum diisi}." | 1-4001 (warisan Tidak Lancar) diisi Persediaan → ditolak |
| `VAL-COA-11` | Perubahan klasifikasi atau pindah induk tidak boleh membuat turunan yang menyimpan sub-klasifikasi sendiri kehilangan klasifikasi Lancar | `PUT`, `POST` | `409` | "Klasifikasi tidak dapat diubah karena turunan 1-1004 memakai sub-klasifikasi aset lancar. Ubah atau kosongkan sub-klasifikasi turunan lebih dahulu." (paling banyak lima kode, lalu "dan {n} akun lain") | 1-1004 menyimpan Kas; 1-1000 diubah Tidak Lancar → ditolak |
| `VAL-COA-12` | Saringan `UnclassifiedOnly` wajib bersama badan hukum | `GET /` | `400` | "Pilih badan hukum untuk menyaring akun yang klasifikasinya belum lengkap." | — |
| `VAL-COA-13` | Nomor otomatis tidak boleh melewati batas pola (9 grup tingkat 2 per jenis; 999 akun tingkat 3 per grup; 99 per induk di tingkat 4–5) | `POST`, `next-code` | `409` | "Nomor akun di bawah 1-1000 sudah penuh (1-1999). Gunakan induk lain." | Dibuktikan dari source, bukan runtime |
| `VAL-COA-14` | Kode otomatis bentuk `{kode induk}.NN` tidak boleh melewati 20 karakter | `POST`, `next-code` | `409` | "Kode induk {kode} terlalu panjang untuk diberi turunan otomatis." | Induk berkode manual 20 karakter → ditolak |
| `VAL-COA-15` | Kode otomatis yang bentrok indeks unik pada detik simpan (pengaman terakhir `ACC-DEC-164` butir 3) | `POST` | `409` | "Kode 1-1005 baru saja dipakai penyimpanan lain. Simpan ulang untuk mendapat kode berikutnya." | Kode impor manual sama dengan kode otomatis yang sedang disusun |

**Yang sengaja tidak divalidasi:**

| Hal | Alasan |
|---|---|
| Pola kode yang diisi manual | Jalur impor mempertahankan kode berkas (`ACC-DEC-170` butir 2) |
| Jurnal ke akun yang klasifikasinya belum lengkap | `ACC-DEC-168` — tetap boleh |
| Kecocokan klasifikasi dengan nama akun atau awalan kode | `ACC-DEC-168` |
| `NormalBalance` bernilai `0` | Catatan impor 30 September 2026; di luar keputusan pass ini |
| Klasifikasi pada akun nonaktif atau yang sudah bertransaksi | Diizinkan (`ACC-DEC-169`) |


---

## 8. Rasio keuangan *(`ACC-VALIDATION-0.14`, **`approved`** Rizki 26 November 2026, `GATE-DESAIN-1126`)*

Dasar: `ACC-DEC-161`, `174`..`184`; kontrak `ACC-API-0.19`. Tidak ada aturan yang menulis data. Hanya
`VAL-RAT-01`..`03` yang menolak permintaan; sisanya **bukan galat** — rasio tetap dikirim `200` dengan
status dan alasannya.

| ID | Aturan | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|
| `VAL-RAT-01` | Penjaga badan hukum yang ada | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-RAT-02` | `PeriodCode` wajib, berbentuk `YYYY-MM` — sama dengan `VAL-GL-04` | `400` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." | `2026/09` → ditolak |
| `VAL-RAT-03` | Periode harus ada pada badan hukum itu — sama dengan `VAL-GL-05` | `404` | "Periode akuntansi tidak ditemukan." | `2099-01` → ditolak |
| `VAL-RAT-04` | Tahun buku lalu tidak ada → seluruh kolom pembanding Tidak dapat dihitung | `200` | "Tahun buku {t} belum ada di sistem." | 2026-09, tahun 2025 tidak ada |
| `VAL-RAT-05` | Saldo awal tahun tidak tersedia → ROA/ROE Tidak dapat dihitung | `200` | "Saldo awal tahun buku {t} tidak tersedia: tahun buku {t-1} belum ada di sistem." | sama |
| `VAL-RAT-06` | Akun Aset/Liabilitas bersaldo tanpa klasifikasi → Current, Quick, Cash Tidak dapat dihitung | `200` | "Klasifikasi laporan belum lengkap pada {n} akun bersaldo: {daftar, maks. lima}." | 1-3002 tanpa klasifikasi |
| `VAL-RAT-07` | Akun Aset Lancar bersaldo tanpa sub-klasifikasi → Quick, Cash Tidak dapat dihitung; Current tetap | `200` | "Sub-klasifikasi aset lancar belum diisi pada {n} akun bersaldo: …" | 1-2001 Lancar tanpa sub-klasifikasi |
| `VAL-RAT-08` | Posisi neraca kolom (atau posisi awal tahun untuk ROA/ROE) tidak seimbang → tujuh rasio Tidak sah; Net Profit Margin tetap | `200` | "Neraca per {tanggal} tidak seimbang, selisih Rp {x}. Rasio ini tidak dapat dipakai." | Selisih Rp 100 |
| `VAL-RAT-09` | Penyebut nol → N/A, bukan 0 | `200` | "Penyebut bernilai nol." | Liabilitas lancar Rp 0 |
| `VAL-RAT-10` | Ekuitas (atau rata-ratanya) negatif → tetap dihitung + catatan | `200` | `Note`: "Ekuitas negatif; tafsirkan dengan hati-hati." | Ekuitas −Rp 50.000 |

**Urutan bila beberapa berlaku:** `04` → `05` → `06` → `07` → `08` → `09`.

**Yang sengaja tidak divalidasi:** status periode (`Open`, `Closing`, `Closed`, dibuka kembali) — sama
dengan laporan keuangan lain (`ACC-DEC-144` butir 5).


---

## 9. Anggaran Accounting *(`ACC-VALIDATION-0.15`, **`approved`** Rizki 1 Desember 2026, `GATE-DESAIN-1201`)*

Dasar: `ACC-DEC-185`..`199`; kontrak `ACC-API-0.20`. **Rujukan 14 Desember 2026:** `VAL-BGT-18` (akun alokasi
tidak boleh dianggarkan) ada di bagian 17.2, `ACC-VALIDATION-0.23` (`approved`, `GATE-DESAIN-1214`).

| ID | Aturan | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|
| `VAL-BGT-01` | Penjaga badan hukum yang ada; versi harus milik badan hukum yang sedang dipakai | `400`/`403`/`404` | Pesan penjaga yang ada / "Anggaran tidak ditemukan." | — |
| `VAL-BGT-02` | Tahun buku harus sudah punya dua belas periode | `422` | "Tahun buku {t} belum dibangkitkan. Bangkitkan periodenya di layar Periode Akuntansi lebih dahulu." | 2028 belum dibangkitkan |
| `VAL-BGT-03` | Buat hanya bila tahun itu belum punya versi | `409` | "Anggaran {t} sudah punya versi. Buka versi yang ada atau buat revisi dari versi yang disetujui." | Buat 2027 kedua kali |
| `VAL-BGT-04` | Revisi hanya dari versi Disetujui yang berlaku, dan tidak ada versi lain dalam proses | `409` | "Revisi hanya dapat dibuat dari versi yang disetujui." / "Anggaran {t} versi {n} masih dalam proses. Selesaikan atau hapus dulu." | — |
| `VAL-BGT-05` | Akun: milik badan hukum, belum dihapus, aktif, penerima transaksi, berjenis Pendapatan/Beban | `400` | "Baris {i}: akun {kode} bukan akun Pendapatan atau Beban penerima transaksi yang aktif." | 1-1003, 4-0000 |
| `VAL-BGT-06` | Akun Beban wajib unit biaya; unit biaya milik badan hukum, belum dihapus, aktif | `400` | "Baris {i}: akun beban {kode} wajib memiliki unit biaya." / "Baris {i}: unit biaya tidak ditemukan atau tidak aktif pada badan hukum ini." | 5-1001 tanpa unit |
| `VAL-BGT-07` | Tepat dua belas nilai; masing-masing ≥ 0, ≤ 2 desimal, ≤ 999.999.999.999.999,99 | `400` | "Baris {i}: nilai {bulan} tidak boleh negatif." | −5.000 |
| `VAL-BGT-08` | Akun × unit biaya tidak boleh berulang dalam satu versi | `400` | "Baris {i}: akun {kode} dengan unit {unit} sudah ada di baris {j}." | — |
| `VAL-BGT-09` | Ubah keterangan/baris hanya pada Draft atau Ditolak | `409` | "Anggaran berstatus {status} tidak dapat diubah." | Ubah versi Diajukan |
| `VAL-BGT-10` | Versi revisi: nilai bulan berperiode bukan Terbuka harus sama dengan versi Disetujui yang berlaku — diperiksa saat simpan dan saat ajukan | `422` | "Nilai bulan {bulan tahun} tidak boleh berubah karena periodenya sudah tidak Terbuka: {kode akun · unit, maks. lima}." | Maret 2027 berubah |
| `VAL-BGT-11` | Ajukan butuh ≥ 1 baris; hanya dari Draft/Ditolak | `422` / `409` | "Anggaran tanpa baris tidak dapat diajukan." | — |
| `VAL-BGT-12` | Tarik hanya oleh pengaju, hanya dari Diajukan | `403` / `409` | "Hanya pengaju yang dapat menarik pengajuan ini." | — |
| `VAL-BGT-13` | Setujui/Tolak hanya dari Diajukan, oleh pengguna selain pengaju | `409` / `403` | "Anggaran tidak dapat disetujui oleh pengajunya sendiri." | — |
| `VAL-BGT-14` | Alasan tolak wajib 1–500 karakter | `400` | "Alasan penolakan wajib diisi." | — |
| `VAL-BGT-15` | Hapus hanya Draft/Ditolak | `409` | "Anggaran berstatus {status} tidak dapat dihapus." | Hapus versi Disetujui |
| `VAL-BGT-16` | Impor CSV: ≤ 2 MB, ≤ 10.000 baris, kepala kolom sesuai templat; satu baris galat menggagalkan seluruh impor (maks. 50 galat disebut) | `400` | "Baris {r} kolom {k}: {pesan}." | Kode akun tidak dikenal |
| `VAL-BGT-17` | Dua persetujuan serentak untuk badan hukum × tahun yang sama: hanya satu berhasil | `409` | "Anggaran {t} baru saja disetujui oleh pengguna lain. Muat ulang." | — |

---

## 10. Target pendapatan *(`ACC-VALIDATION-0.16`, **`approved`** Rizki 2 Desember 2026, `GATE-DESAIN-1202`)*

Dasar: `ACC-DEC-200`..`210`; kontrak `ACC-API-0.21`. Tidak ada aturan yang menulis data. Hanya `VAL-TGT-01`..`04`
yang menolak permintaan; sisanya **bukan galat** — laporan tetap dikirim `200`.

| ID | Aturan | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|
| `VAL-TGT-01` | Penjaga badan hukum yang ada | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-TGT-02` | `PeriodCode` wajib, berbentuk `YYYY-MM` — sama dengan `VAL-GL-04` | `400` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." | `2027/07` → ditolak |
| `VAL-TGT-03` | Periode harus ada pada badan hukum itu — sama dengan `VAL-GL-05` | `404` | "Periode akuntansi tidak ditemukan." | `2099-01` → ditolak |
| `VAL-TGT-04` | Pemanggil wajib punya `GeneralLedger : Read` **dan** `Budget : Read` | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." | Akun ber-`GeneralLedger : Read` tanpa hak anggaran → ditolak |
| `VAL-TGT-05` | Tahun buku belum punya versi anggaran Disetujui → realisasi tetap, seluruh nilai target `null` | `200` | `TargetUnavailableReason`: "Belum ada anggaran disetujui untuk {t}." | 2020 tanpa anggaran |
| `VAL-TGT-06` | Hanya versi berstatus Disetujui yang menjadi target; Digantikan, Draft, Diajukan, Ditolak tidak pernah dipakai | `200` | — | 2026: v1 Digantikan diabaikan, v2 dipakai |
| `VAL-TGT-07` | Target ≤ 0 → capaian `null` ("—"), bukan 0 % atau tak hingga | `200` | — | Akun tak dianggarkan dengan realisasi Rp 3.000.000 |
| `VAL-TGT-08` | Akun bernilai nol pada kelima nilai dasar (target bulan, realisasi bulan, target kumulatif, realisasi kumulatif, target setahun) dan seluruh keturunannya tidak dikirim | `200` | — | Akun 4005 tanpa target dan tanpa jurnal |
| `VAL-TGT-09` | Akun Beban tidak pernah masuk laporan, walau dianggarkan | `200` | — | Baris 5-1001 pada versi berlaku diabaikan |

**Urutan penolakan:** `01` → `02` → `03`; `04` lapis `GeneralLedger` oleh filter sebelum seluruhnya, lapis
`Budget` oleh controller sebelum service dipanggil.

**Yang sengaja tidak divalidasi:** status periode (`Open`, `Closing`, `Closed`, dibuka kembali) — sama dengan
laporan keuangan lain (`ACC-DEC-144` butir 5); bulan yang belum berjalan boleh dipilih dan realisasinya Rp 0
(`ACC-DEC-210` butir 1).


---

## 11. Jenis Pajak dan Rekap Akun Pajak *(`ACC-VALIDATION-0.17`, **`approved`** Rizki 2 Desember 2026, `GATE-DESAIN-1202B`)*

Dasar: `ACC-DEC-212`..`217`, `224`; kontrak `ACC-API-0.22`; `02-backend-architecture.md` bagian 30. Aturan Bagan Akun
yang lama (bagian 1 dan 7) **tetap berlaku** dan tidak diulang. Aturan `01`..`04` menolak penulisan; `05`..`07`
menolak permintaan rekap; `08`..`10` bukan galat.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-TAX-01` | Nilai Jenis Pajak harus ada di daftar 1–9 | `POST`, `PUT` yang membawa `tax` | `400` | "Jenis pajak tidak dikenal." | `taxType: 10` → ditolak |
| `VAL-TAX-02` | Jenis Pajak hanya untuk akun Aset dan Liabilitas | `POST`, `PUT` | `400` | "Jenis pajak hanya untuk akun Aset dan Liabilitas." | 5-2004 Beban PPh Badan diisi PPh 25/29 → ditolak |
| `VAL-TAX-03` | Jenis Pajak hanya untuk akun yang menerima transaksi, dinilai atas keadaan akhir — termasuk `PUT` yang mematikan "menerima transaksi" tanpa mengosongkan Jenis Pajak | `POST`, `PUT` | `400` | "Jenis pajak hanya untuk akun yang menerima transaksi." | Grup 2-2000 Utang Pajak diisi PPh 21 → ditolak |
| `VAL-TAX-04` | Induk yang dipilih tidak boleh bertanda Jenis Pajak — tambah akun di bawahnya atau pindah induk ke bawahnya | `POST`, `PUT` bila induk berganti | `409` | "Akun {kode} bertanda jenis pajak {jenis}, sehingga tidak dapat diberi akun turunan. Kosongkan jenis pajaknya lebih dahulu." | Tambah anak di bawah 2-2001 (PPh 21, belum bertransaksi) → ditolak |
| `VAL-TAX-05` | Penjaga badan hukum yang ada | `GET tax-account-summary`, `/export` | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-TAX-06` | `PeriodCode` wajib, berbentuk `YYYY-MM` — sama dengan `VAL-GL-04` | sama | `400` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." | `2027/07` → ditolak |
| `VAL-TAX-07` | Periode harus ada pada badan hukum itu — sama dengan `VAL-GL-05` | sama | `404` | "Periode akuntansi tidak ditemukan." | `2099-01` → ditolak |
| `VAL-TAX-08` | Badan hukum tanpa satu pun akun bertanda → `Groups` kosong, `TaggedAccountCount = 0` | sama | `200` | Layar: "Belum ada akun yang ditandai jenis pajak. …" | DB dev 2 Desember 2026 |
| `VAL-TAX-09` | Akun bertanda aktif tetap dikirim walau keempat nilainya nol; akun bertanda **nonaktif** yang keempat nilainya nol tidak dikirim | sama | `200` | — | 2-2002 Utang PPh 4(2) aktif tanpa jurnal → tampil nol |
| `VAL-TAX-10` | Akun tanpa Jenis Pajak tidak pernah masuk rekap, apa pun nama atau kodenya | sama | `200` | — | Akun "Utang Pajak Lain" tanpa tanda → tidak tampil |

**Urutan penolakan Bagan Akun:** aturan lama sampai jenis dan tingkat → `VAL-TAX-04` → `VAL-TAX-01` → `02` → `03` →
klasifikasi (`VAL-COA-07`..`11`). **Urutan penolakan rekap:** hak oleh filter → `05` → `06` → `07`.

**Yang sengaja tidak divalidasi:**

| Hal | Alasan |
|---|---|
| Kecocokan Jenis Pajak dengan nama akun, kode akun, atau saldo normal | `ACC-DEC-212` butir 2 |
| Jurnal ke akun bertanda atau tidak bertanda | Penanda hanya untuk laporan |
| Lebih dari satu akun dengan Jenis Pajak yang sama | Diizinkan — mis. Utang PPh 21 pegawai dan Utang PPh 21 dokter |
| Jenis Pajak pada akun nonaktif atau yang sudah bertransaksi | Diizinkan, pola klasifikasi (`ACC-DEC-169`) |
| Status periode (`Open`, `Closing`, `Closed`, dibuka kembali) pada rekap | Sama dengan laporan keuangan lain (`ACC-DEC-144` butir 5) |

## 12. Kunci/Buka Grup COA per Periode *(`ACC-VALIDATION-0.18`, **`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203`)*

Dasar: `ACC-DEC-225`..`235`; kontrak `ACC-API-0.23`; `02-backend-architecture.md` bagian 31. Aturan jurnal lama
(syarat 1–9, bagian 1) dan aturan Bagan Akun lama **tetap berlaku** dan tidak diulang. Aturan `01`..`10` menolak
permintaan kunci/buka; `11` menolak jurnal; `12` menolak pindah induk; `13`..`15` bukan galat.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-LCK-01` | Penjaga badan hukum yang ada | Kelima endpoint kunci | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-LCK-02` | Periode harus ada dan belum dihapus | Kelima endpoint | `404` | "Periode akuntansi tidak ditemukan." | Id periode acak → ditolak |
| `VAL-LCK-03` | Akun wajib dan harus ada (belum dihapus). Di badan permintaan → `400`; di path → `404` | `POST` kunci (badan); buka dan jurnal dalam proses (path) | `400`/`404` | "Akun tidak ditemukan." | `accountId` kosong → `400` |
| `VAL-LCK-04` | Akun milik badan hukum periode | `POST` kunci, buka, jurnal dalam proses | `409` | "Akun {kode} bukan milik badan hukum periode ini." | Grup badan hukum lain → ditolak |
| `VAL-LCK-05` | Hanya akun grup — punya sekurang-kurangnya satu turunan belum dihapus (`ACC-DEC-165`, `227`). Status aktif grup tidak diperiksa | `POST` kunci, jurnal dalam proses | `400` | "Hanya akun grup yang dapat dikunci. Akun {kode} tidak memiliki akun turunan." | 1-1003 Bank BCA → ditolak |
| `VAL-LCK-06` | Periode `Closed` tidak dapat dikunci atau dibuka kuncinya | `POST` kunci, buka | `409` | "Periode {nama} sudah ditutup permanen. Kunci grup tidak dapat diubah." | Periode Tutup Permanen → ditolak |
| `VAL-LCK-07` | Satu kunci berlaku per grup × periode, termasuk dua permintaan bersamaan (unique bersaring) | `POST` kunci | `409` | "Grup {kode} {nama} sudah terkunci untuk periode {nama}." | Kunci 1-1000 November dua kali → kedua ditolak |
| `VAL-LCK-08` | Catatan ≤ 500 karakter | `POST` kunci | `400` | "Catatan paling banyak 500 karakter." | — |
| `VAL-LCK-09` | Alasan membuka wajib, 1–500 karakter sesudah dipangkas | `POST` buka | `400` | "Alasan membuka kunci wajib diisi." | `reason: "   "` → ditolak |
| `VAL-LCK-10` | Grup harus sedang terkunci pada periode itu (kunci leluhur tidak dihitung) | `POST` buka | `409` | "Grup {kode} {nama} tidak sedang terkunci untuk periode {nama}." | Buka 1-1000 yang hanya terkunci lewat 1-0000 → ditolak |
| `VAL-LCK-11` | **Syarat 10 jurnal:** tidak ada baris pada akun yang leluhurnya punya kunci berlaku pada periode jurnal; jenis `JT` dikecualikan; disebut leluhur terdekat dan baris pertama yang terkena | Ajukan, Sahkan, sah dari kejadian, Balik | `422` | "Baris ke-{n}: akun {kode akun} berada di grup {kode grup} {nama grup} yang terkunci untuk periode {nama}. Minta pemegang hak membuka kuncinya lebih dahulu." | JU 28 November ke 1-1003 saat 1-1000 terkunci November → ditolak; JU yang sama bertanggal 1 Desember → lolos |
| `VAL-LCK-12` | Akun yang sedang terkunci oleh kunci leluhur pada periode yang belum `Closed` tidak dapat dipindah induknya; disebut leluhur terdekat dan periode paling awal | `PUT` Bagan Akun bila induk berganti | `409` | "Akun {kode} masih terkunci oleh grup {kode grup} {nama grup} untuk periode {nama}. Buka kuncinya lebih dahulu." | 1-1003 dipindah dari 1-1000 (terkunci November) → ditolak |
| `VAL-LCK-13` | Jurnal dalam proses (Draft, Menunggu Persetujuan, Disetujui, Ditolak) tidak menghalangi Kunci | `POST` kunci | `200` | Layar menampilkan peringatan dari `pending-journals` | JU/2026/11/00007 Disetujui → kunci tetap berhasil |
| `VAL-LCK-14` | Memindah akun **masuk** ke bawah grup terkunci, atau menambah akun baru di bawahnya, tidak ditolak; akun itu ikut terkunci | `POST`/`PUT` Bagan Akun | `200`/`201` | — | 1-1005 ditambah di bawah 1-1000 → jurnal November ke 1-1005 ditolak `VAL-LCK-11` |
| `VAL-LCK-15` | Grup tanpa kunci sendiri tetapi leluhurnya terkunci tampil dengan `lockedByAncestor` | `GET` kunci | `200` | Layar: "Terkunci oleh grup {kode leluhur}" | 1-1000 saat 1-0000 terkunci |

**Urutan penolakan kunci:** hak oleh filter → `01` → `02` → `06` → `03` → `04` → `05` → `08` → `07`.
**Urutan penolakan buka:** hak → `01` → `09` → `02` → `06` → `03` → `04` → `10`.
**Urutan syarat jurnal:** syarat 1–9 lama, lalu `11` sebagai syarat 10. **Urutan `PUT` Bagan Akun:** aturan lama sampai
pemeriksaan induk dan tingkat → `VAL-TAX-04` → `12` → klasifikasi.

**Yang sengaja tidak divalidasi:**

| Hal | Alasan |
|---|---|
| Status aktif grup yang dikunci | Mengunci grup nonaktif tidak merugikan (`ACC-DEC-235` butir 11) |
| Periode yang belum berjalan | Boleh dikunci (`ACC-DEC-235` butir 4) |
| Status periode `Open`, `SoftClosed`, `PendingClosingApproval` | Ketiganya boleh dikunci dan dibuka (`ACC-DEC-235` butir 3) |
| Leluhur sudah terkunci saat mengunci grup anak | Diizinkan (`ACC-DEC-231` butir 2) |
| Kunci grup saat Simpan Draft, sunting Draft, Setujui | `ACC-DEC-229` butir 1, 5 |
| Jurnal `JT` | `ACC-DEC-228` butir 2 |
| Siapa yang membuka dibanding siapa yang mengunci | Tanpa empat mata (`ACC-DEC-233` butir 4) |

## 13. Pusat Biaya/Pusat Laba dan Alokasi Biaya *(`ACC-VALIDATION-0.19`, **`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203B`)*

Dasar: `ACC-DEC-236`..`256`; kontrak `ACC-API-0.24`; `02-backend-architecture.md` bagian 32. Aturan jurnal lama
(syarat 1–10) dan aturan periode lama **tetap berlaku** dan tidak diulang. `01`..`15` menjaga pengaturan; `16`..`26`
menjaga proses alokasi; `27`..`30` menjaga jalur jurnal dan master lain; `31` menjaga laporan; `32`..`34` bukan galat.
**Rujukan 14 Desember 2026:** `VAL-ALC-14` diperluas ke baris anggaran (teks pesan tetap) di bagian 17.3,
`ACC-VALIDATION-0.23` (`approved`, `GATE-DESAIN-1214`).

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-ALC-01` | Penjaga badan hukum yang ada | Semua endpoint baru | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-ALC-02` | Unit biaya harus ada (belum dihapus) dan milik badan hukum permintaan | `PUT …/classification`; aturan; peta | `404`/`409` | "Unit biaya tidak ditemukan." / "Unit {kode} bukan milik badan hukum ini." | Unit badan hukum lain → ditolak |
| `VAL-ALC-03` | Klasifikasi hanya `1`, `2`, atau kosong | `PUT …/classification` | `400` | "Klasifikasi tidak dikenali. Pilih Pusat Laba atau Unit Penunjang." | `classification: 3` → ditolak |
| `VAL-ALC-04` | Unit yang menjadi sumber aturan aktif harus tetap Unit Penunjang; unit yang menjadi tujuan aturan aktif atau tujuan peta akun harus tetap Pusat Laba (`ACC-DEC-255` butir 3) | `PUT …/classification` | `409` | "Unit {kode} {nama} masih menjadi sumber aturan aktif dan harus tetap Unit Penunjang. Nonaktifkan aturannya lebih dahulu." / "Unit {kode} {nama} masih menjadi tujuan {n} aturan aktif atau {m} peta akun dan harus tetap Pusat Laba." | Gizi sumber aturan aktif diubah ke Pusat Laba → ditolak |
| `VAL-ALC-05` | Akun peta harus ada, milik badan hukum, berjenis Pendapatan (grup atau penerima transaksi) | `PUT /revenue-account-mappings/{accountId}` | `404`/`409` | "Hanya akun Pendapatan yang dapat dipetakan ke pusat laba." | 5-1001 (Beban) → ditolak |
| `VAL-ALC-06` | Tujuan peta harus Pusat Laba aktif badan hukum yang sama | sama | `409` | "Unit {kode} {nama} bukan Pusat Laba aktif." | Peta ke LDR-01 (Unit Penunjang) → ditolak |
| `VAL-ALC-07` | Sumber aturan harus Unit Penunjang aktif badan hukum yang sama | `POST /rules`, `PATCH …/status` (mengaktifkan) | `409` | "Sumber aturan harus Unit Penunjang yang aktif. Unit {kode} {nama} {berklasifikasi …/nonaktif}." | Sumber RI-01 (Pusat Laba) → ditolak |
| `VAL-ALC-08` | Satu aturan per Unit Penunjang (aturan belum dihapus, aktif maupun nonaktif) | `POST /rules` | `409` | "Unit {kode} {nama} sudah punya aturan alokasi. Ubah aturan itu." | Aturan kedua untuk LDR-01 → ditolak |
| `VAL-ALC-09` | Satuan dasar 1–50 karakter; keterangan ≤ 500 | `POST`, `PUT /rules` | `400` | "Satuan dasar wajib diisi, paling banyak 50 karakter." | `basisUnitName: ""` → ditolak |
| `VAL-ALC-10` | Tujuan 1–200 baris, tidak ganda; tiap tujuan Pusat Laba aktif badan hukum yang sama | `POST`, `PUT /rules`, `PATCH …/status` (mengaktifkan) | `400`/`409` | "Aturan wajib memiliki sekurang-kurangnya satu tujuan." / "Unit {kode} tercantum lebih dari sekali." / "Tujuan {kode} {nama} bukan Pusat Laba aktif." | Tujuan IT-01 (Unit Penunjang) → `409` |
| `VAL-ALC-11` | Angka dasar ≥ 0, ≤ 4 desimal, ≤ 99.999.999.999.999,9999; jumlah seluruh tujuan > 0 | `POST`, `PUT /rules` | `400` | "Angka dasar tidak boleh negatif." / "Jumlah angka dasar seluruh tujuan harus lebih dari nol." | Semua tujuan 0 → ditolak |
| `VAL-ALC-12` | Aturan harus ada (belum dihapus) | `GET`/`PUT`/`PATCH`/`DELETE /rules/{id}` | `404` | "Aturan alokasi tidak ditemukan." | — |
| `VAL-ALC-13` | Kedua akun alokasi ada, milik badan hukum, berjenis Beban, menerima transaksi, aktif, bukan control account, dan berbeda | `PUT /settings` | `400`/`409` | "Akun alokasi harus akun Beban yang aktif dan menerima transaksi." / "Akun alokasi keluar dan masuk harus berbeda." | 6-9000 (grup) → ditolak |
| `VAL-ALC-14` | Akun alokasi belum pernah dipakai baris jurnal mana pun, baris aturan posting, atau baris template berulang | `PUT /settings` | `409` | "Akun {kode} {nama} sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." | 5-1001 yang bersaldo → ditolak |
| `VAL-ALC-15` | Pengaturan terkunci sesudah salah satu akun dipakai jurnal `JA` mana pun | `PUT /settings` | `409` | "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti." | Ganti akun sesudah JA/2026/11/00001 → ditolak |
| `VAL-ALC-16` | Kode periode berbentuk `YYYY-MM` dan periode badan hukum ada | `GET /simulation`, `POST /runs`, laporan per unit | `400`/`404` | "Kode periode harus berbentuk YYYY-MM." / "Periode akuntansi {kode} tidak ditemukan." | `2026-13` → `404` |
| `VAL-ALC-17` | Buat Jurnal Alokasi hanya pada periode `Open` atau `SoftClosed` | `POST /runs` | `409` | "Periode {nama} {sedang menunggu persetujuan penutupan/sudah ditutup permanen}. Jurnal alokasi tidak dapat dibuat." | Periode `Closed` → ditolak |
| `VAL-ALC-18` | Akun alokasi sudah diatur dan masih memenuhi `13` | `POST /runs` | `409` | "Akun alokasi badan hukum ini belum diatur. Tetapkan di Alokasi Biaya → Akun Alokasi." | — |
| `VAL-ALC-19` | Jenis jurnal `JA` ada pada master | `POST /runs` | `422` | "Jenis jurnal JA belum ada pada master jenis jurnal. Jalankan pengisian data master jenis jurnal lebih dahulu." | — |
| `VAL-ALC-20` | Paling banyak satu alokasi hidup (Diajukan, Disetujui, Berlaku, Pembalikan Diproses) per badan hukum × periode, termasuk dua permintaan bersamaan | `POST /runs` | `409` | "Periode {nama} sudah punya jurnal alokasi {nomor} ({status}). Gunakan Alokasi Ulang untuk mengoreksinya." | Buat dua kali → kedua ditolak |
| `VAL-ALC-21` | Seluruh aturan aktif sah: sumber masih Unit Penunjang aktif, tujuan masih Pusat Laba aktif | `POST /runs` | `422` | "Aturan alokasi tidak sah: {kode sumber}: {alasan}; …. Perbaiki aturannya lebih dahulu." | Tujuan IGD-01 dinonaktifkan HR → ditolak |
| `VAL-ALC-22` | Sekurang-kurangnya satu aturan aktif berkolam > 0 | `POST /runs` | `422` | "Tidak ada biaya unit penunjang yang dapat dialokasikan pada periode {nama}." | Periode tanpa beban unit penunjang → ditolak |
| `VAL-ALC-23` | Jurnal `JA` yang lahir lolos syarat jurnal 1–11 (termasuk kunci grup); bila tidak, seluruh pembuatan dibatalkan | `POST /runs` | Kode asli jurnal (`400`/`409`/`422`) | Pesan asli syarat jurnal | Grup 6-9000 terkunci November → `422` syarat 10 |
| `VAL-ALC-24` | Alasan Alokasi Ulang wajib 1–500 karakter sesudah dipangkas | `POST /runs/{id}/reallocate` | `400` | "Alasan alokasi ulang wajib diisi." | `reason: "  "` → ditolak |
| `VAL-ALC-25` | Alokasi Ulang hanya atas alokasi berstatus Berlaku | sama | `409` | Bunyi bagian 32.11 butir 3 | JA masih Diajukan → ditolak |
| `VAL-ALC-26` | Pembalik `JB` lolos aturan `ReverseAsync` yang ada (periode menerima `JB`, kunci grup, pembalik ganda) | sama | `409`/`422` | Pesan asli `ReverseAsync` | Periode `Closed` → `422` |
| `VAL-ALC-27` | **Syarat 11 jurnal:** baris pada akun alokasi hanya boleh ada di jurnal `JA`, `JT`, atau pembalikan penuh yang mencerminkan `JA`/`JT` utuh | Ajukan, Sahkan, sah dari kejadian, penyesuaian `ReverseAsync` | `422` | "Baris ke-{n}: akun {kode} {nama} hanya untuk Jurnal Alokasi (JA)." | JU manual ke 6-9100 → Simpan `200`, Ajukan `422` |
| `VAL-ALC-28` | Jenis `JA` tidak boleh dipakai jurnal manual atau template berulang | `POST`/`PUT /journals`, `POST`/`PUT /recurring-journals` | `422` | "Jenis jurnal JA hanya dibentuk dari layar Alokasi Biaya." | Draft manual berjenis JA → ditolak |
| `VAL-ALC-29` | Jurnal `JA` tidak dapat disunting; `JA` Ditolak tidak dapat diajukan ulang | `PUT /journals/{id}`, `POST /journals/{id}/submit` | `409` | "Jurnal alokasi {nomor} dibentuk dari layar Alokasi Biaya dan tidak dapat diubah." / "Jurnal alokasi yang ditolak tidak dapat diajukan ulang. Buat jurnal alokasi baru dari layar Alokasi Biaya." | — |
| `VAL-ALC-30` | Baris aturan posting tidak boleh memakai akun alokasi | `POST`/`PUT /posting-rules` | `409` | "Akun {kode} {nama} adalah akun alokasi biaya dan hanya dipakai Jurnal Alokasi (JA)." | — |
| `VAL-ALC-31` | `rowKey` laporan = Id unit biaya badan hukum atau `UNATTRIBUTED` | `GET …/unit-income-statement/detail` | `400`/`404` | "Baris laporan tidak dikenali." / "Unit biaya tidak ditemukan." | `rowKey=abc` → `400` |
| `VAL-ALC-32` | Unit belum diklasifikasi yang bertransaksi tidak menghalangi simulasi maupun Buat Jurnal Alokasi | `GET /simulation`, `POST /runs` | `200`/`201` | Peringatan "{n} unit belum diklasifikasi: …" | HD-01 Rp 8 jt → tetap dapat dibuat |
| `VAL-ALC-33` | Aturan berkolam ≤ 0 dilewati, bukan galat | sama | `200`/`201` | "Kolam biaya {kode} {nama} {periode} Rp 0 — tidak ada yang dialokasikan." | — |
| `VAL-ALC-34` | Alokasi belum dijalankan atau usang tidak menahan penutupan | `GET /periods/{id}/closing-checklist`, ajukan penutupan | `200` | Peringatan `ALLOCATION_NOT_RUN` / `ALLOCATION_STALE` | Ajukan penutupan tetap dapat dilakukan |

**Urutan penolakan klasifikasi:** hak → `01` → `02` → `03` → `04`. **Peta:** hak → `01` → `05` → `06`.
**Aturan:** hak → `01` → `12` (ubah) → `09` → `07` → `08` → `10` → `11`. **Pengaturan:** hak → `01` → `13` → `15` →
`14`. **Buat Jurnal Alokasi:** hak → `01` → `16` → `17` → `18` → `19` → (kunci) → `20` → `21` → `22` → `23`.
**Alokasi Ulang:** hak → `24` → `01` → alokasi ada (`404`) → `25` → `26`. **Syarat jurnal:** syarat 1–10 lama, lalu
`27` sebagai syarat 11.

**Yang sengaja tidak divalidasi:**

| Hal | Alasan |
|---|---|
| Status aktif unit saat diklasifikasi | Unit nonaktif boleh diklasifikasi; status aktif diperiksa saat aturan disimpan dan saat `JA` dibuat |
| Kecocokan satuan dasar dengan unit (mis. kg untuk Laundry) | Teks bebas pilihan pemilik proses (`ACC-DEC-242` butir 1) |
| Keseragaman satuan antaraturan | Tiap aturan berdiri sendiri |
| Kelengkapan peta seluruh akun Pendapatan | Akun tak terpeta tampil "Belum teratribusi" (`ACC-DEC-239` butir 3) |
| Kelengkapan klasifikasi seluruh unit | Peringatan saja (`ACC-DEC-251`) |
| Persetujuan orang kedua atas aturan dan angka | `ACC-DEC-249` butir 6 |


## 14. Transaksi dan Rekonsiliasi Pajak *(`ACC-VALIDATION-0.20`, **`approved`** Rizki 7 Desember 2026, `GATE-DESAIN-1207`)*

Dasar: `ACC-DEC-218`..`221`, `258`, `262`, `265`, `269`..`273`; kontrak `ACC-API-0.25`, `ACC-XMOD-0.8` bagian 14;
`02-backend-architecture.md` bagian 33. Cakupan B **tidak menulis** apa pun, sehingga tidak ada `409`. `01`..`07` menolak
permintaan; `08`..`10` bukan galat — permintaan tetap `200` dan keadaannya tampil di layar; `11` dari filter hak.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-TXR-01` | Penjaga badan hukum yang ada | Lima endpoint baru | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-TXR-02` | Kode periode berbentuk `YYYY-MM` dan periode badan hukum ada (bunyi sama dengan `VAL-ALC-16`) | Lima endpoint baru | `400`/`404` | "Kode periode harus berbentuk YYYY-MM." / "Periode akuntansi {kode} tidak ditemukan." | `2027-13` → `400`; `2099-01` → `404` |
| `VAL-TXR-03` | `taxType` bila dikirim 1–9 | `/transactions`, `/journal-lines`, unduhan transaksi | `400` | "Jenis pajak tidak dikenali." | `taxType=10` → ditolak |
| `VAL-TXR-04` | `taxType` wajib pada daftar baris jurnal | `/journal-lines` | `400` | "Jenis pajak wajib dipilih." | Tanpa `taxType` → ditolak |
| `VAL-TXR-05` | `sourceModule` bila dikirim: `Finance`, `Payroll`, atau `Billing` (tanpa membedakan huruf besar) | `/transactions`, unduhan transaksi | `400` | "Modul sumber tidak dikenali. Pilih Finance, Payroll, atau Billing." | `sourceModule=Farmasi` → ditolak |
| `VAL-TXR-06` | `pageNumber` ≥ 1; `pageSize` 1–100 | `/transactions` | `400` | "Nomor halaman harus 1 atau lebih." / "Ukuran halaman harus 1 sampai 100." | `pageSize=500` → ditolak |
| `VAL-TXR-07` | Unduhan paling banyak 50.000 baris | Dua unduhan | `422` | "Transaksi pajak terlalu banyak untuk diunduh sekaligus ({n} baris). Persempit saringan." | — |
| `VAL-TXR-08` | Sumber yang tidak terdaftar, menyatakan tidak tersedia, melempar galat, atau melewati 30 detik **tidak** menggagalkan permintaan | Lima endpoint baru | `200` | "Modul {nama} belum menyediakan antarmuka transaksi pajak." / alasan dari modul / "Data dari modul {nama} gagal dibaca." / "Modul {nama} tidak menjawab dalam 30 detik." | Payroll belum terdaftar → ringkasan tetap `200`, PPh 21 "Sumber belum lengkap" |
| `VAL-TXR-09` | Baris sumber yang tidak sah tampil tetapi **tidak dihitung**: jenis di luar 1–9, arah di luar 1–3, kombinasi jenis × arah tidak dikenal, nilai negatif, `RowId` kosong atau ganda, `CorrectsRowId` kosong pada pembalik/pengganti, tanggal pembukuan di luar bulan, isian kosong tanpa alasan | Ringkasan dan daftar | `200` | Di baris: "Kombinasi jenis dan arah tidak dikenal." / "Nilai pajak negatif." / "Pengenal baris ganda." / "Baris koreksi tanpa rujukan baris asal." / "Di luar bulan yang diminta." / "Isian {butir} kosong tanpa alasan." Di catatan: "{n} baris dari modul {nama} tidak dihitung." | PPh 21 berarah "dibayar sendiri" → tidak dihitung |
| `VAL-TXR-10` | NPWP/NIK dengan lebih dari empat digit tampak, atau nama orang yang belum tersamar, disamarkan ulang Accounting | Ringkasan dan daftar | `200` | Catatan: "Penyamaran data dari modul {nama} diperbaiki Accounting." | NPWP lima belas digit utuh → hanya empat digit terakhir tampak |
| `VAL-TXR-11` | Tanpa `GeneralLedger : ReadTaxTransaction` | Lima endpoint baru | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." | LOKET → ditolak |

## 15. Persetujuan Bertingkat Jurnal *(`ACC-VALIDATION-0.21`, **`approved`** Rizki 7 Desember 2026, `GATE-DESAIN-1207B`)*

Dasar: `ACC-DEC-277`..`296`; kontrak `ACC-API-0.26`; `02-backend-architecture.md` bagian 34. Aturan jurnal lama
(syarat 1–11, bagian 1, 12, 13) dan aturan tolak lama **tetap berlaku** dan tidak diulang. Aturan `01`..`08` menolak
permintaan matriks ambang; `09`..`10` bukan galat; `11`..`17` menolak Setujui/Tolak; `18` dari filter hak.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-APR-01` | Penjaga badan hukum yang ada | Sembilan endpoint ambang | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-APR-02` | `legalEntityId` wajib dan sama dengan badan hukum aktif | `GET` daftar/ringkasan/pilihan, `POST` | `400` | "Badan hukum wajib dipilih." / "Badan hukum tidak ditemukan." | Tanpa `legalEntityId` → ditolak |
| `VAL-APR-03` | Jenis jurnal wajib, ada, belum dihapus; saat **menambah** harus aktif | `POST` | `400`/`409` | "Jenis jurnal tidak ditemukan." / "Jenis jurnal {kode} nonaktif dan tidak dapat diberi ambang baru." | Jenis nonaktif → `409` |
| `VAL-APR-04` | Nominal mulai wajib, ≥ 0, paling banyak 2 desimal, ≤ 9.999.999.999.999.999,99 | `POST`, `PUT` | `400` | "Nominal mulai harus 0 atau lebih, paling banyak dua angka desimal." | `-1` → ditolak |
| `VAL-APR-05` | Jumlah tingkat 1, 2, atau 3 (`ACC-DEC-278`) | `POST`, `PUT` | `400` | "Jumlah tingkat persetujuan harus 1, 2, atau 3." | `4` → ditolak |
| `VAL-APR-06` | Keterangan ≤ 500 karakter sesudah dipangkas | `POST`, `PUT` | `400` | "Keterangan paling banyak 500 karakter." | 501 karakter → ditolak |
| `VAL-APR-07` | Tidak boleh ada dua ambang belum dihapus dengan badan hukum × jenis × nominal mulai yang sama, aktif maupun nonaktif (`ACC-DEC-281` butir 3) | `POST`, `PUT` | `409` | "Ambang mulai Rp {nominal} untuk jenis {kode} sudah ada. Ubah atau aktifkan ambang itu." | JU Rp 10.000.000 kedua → ditolak |
| `VAL-APR-08` | Di antara ambang aktif badan hukum × jenis yang sama, ambang yang lebih tinggi tidak boleh meminta tingkat lebih sedikit (`ACC-DEC-295`) | `POST`/`PUT` yang hasilnya aktif; `PATCH status` mengaktifkan | `409` | "Ambang mulai Rp {nominal} meminta {n} tingkat, lebih sedikit dari ambang mulai Rp {nominal lain} ({m} tingkat). Ambang yang lebih tinggi tidak boleh meminta tingkat lebih sedikit." | JU 0 → 3 aktif; tambah JU 100 jt → 1 → ditolak |
| `VAL-APR-09` | Ambang tidak ada atau sudah dihapus | `GET`/`PUT`/`PATCH`/`DELETE` `{id}` | `404` | "Aturan persetujuan jurnal tidak ditemukan." | Id acak → ditolak |
| `VAL-APR-10` | Saringan "Menunggu tindakan saya" tanpa satu pun hak tingkat **bukan** galat | `GET /journals?awaitingMyAction=true` | `200` | Daftar kosong; layar: "Tidak ada jurnal yang menunggu persetujuan Anda." | Staf tanpa hak setuju → `200`, kosong |
| `VAL-APR-11` | Setujui/Tolak hanya pada status yang sah (aturan lama tetap) | Enam endpoint Setujui/Tolak | `409` | Pesan lama ("tidak sedang menunggu persetujuan", "Jurnal yang ditolak harus diperbaiki …") | — |
| `VAL-APR-12` | Tingkat alamat harus sama dengan tingkat berjalan dan tidak melebihi jumlah tingkat (`ACC-DEC-291`) | Enam endpoint Setujui/Tolak, status Menunggu Persetujuan | `409` | "Jurnal sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." / "Jurnal belum sampai di tingkat {t}; saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman." / "Jurnal ini hanya membutuhkan {n} tingkat persetujuan." | Klik tingkat 1 tiba sesudah tingkat 1 disetujui → ditolak |
| `VAL-APR-13` | Pembuat jurnal tidak boleh menyetujui di tingkat mana pun (`ACC-DEC-016`, lama) | Tiga endpoint Setujui | `403` | "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri." | Staf A memegang tingkat 2 → ditolak di tingkat 2 |
| `VAL-APR-14` | Satu orang satu tingkat per putaran (`ACC-DEC-279`) | Tiga endpoint Setujui | `403` | "Anda sudah menyetujui jurnal ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." | Manajer setuju tingkat 1 lalu tingkat 2 → ditolak |
| `VAL-APR-15` | Jurnal Disetujui (semua tingkat lewat) hanya dapat ditolak lewat Tolak tingkat 1 (`ACC-DEC-286` butir 2) | `/approve/level-2|3`, `/reject/level-2|3` | `409` | "Jurnal sudah disetujui di semua tingkat. Muat ulang halaman." | Tolak tingkat 3 sesudah tingkat 3 setuju → ditolak |
| `VAL-APR-16` | Alasan tolak wajib 1–500 (lama, kini juga di tingkat 2/3) | Tiga endpoint Tolak | `400` | "Alasan penolakan wajib diisi." | Alasan kosong di tingkat 2 → ditolak |
| `VAL-APR-17` | Tabrakan index unik riwayat (dua permintaan lolos bersamaan di luar kunci) | Endpoint Setujui | `409` | "Jurnal baru saja diubah pengguna lain. Muat ulang halaman." | — |
| `VAL-APR-18` | Tanpa hak tingkat yang diminta alamat | `/approve/level-2|3`, `/reject/level-2|3`; sembilan endpoint ambang | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." | Supervisor (tingkat 1 saja) memanggil `/approve/level-2` → ditolak |

**Bukan galat (`200`), tetapi pesan berubah:**

| Keadaan | Pesan |
|---|---|
| Ajukan atau buat pembalik dengan lebih dari satu tingkat | "Jurnal berhasil diajukan dan membutuhkan {n} tingkat persetujuan." / "Jurnal pembalik {nomor} berhasil dibuat dan menunggu {n} tingkat persetujuan." |
| Setuju bukan tingkat terakhir | "Jurnal disetujui di tingkat {k} dari {n}. Menunggu persetujuan tingkat {k+1}." |
| Setuju tingkat terakhir dari lebih dari satu tingkat | "Jurnal disetujui di tingkat {n} dari {n} dan siap disahkan." |
| Jurnal satu tingkat | Pesan lama tidak berubah |

## 16. Persetujuan Bertingkat Anggaran dan Tutup Periode *(`ACC-VALIDATION-0.22`, **`approved`** Rizki 8 Desember 2026, `GATE-DESAIN-1208`)*

Dasar: `ACC-DEC-299`..`306`; kontrak `ACC-API-0.27`; `02-backend-architecture.md` bagian 35. Aturan anggaran lama
(`ACC-VALIDATION` anggaran) dan aturan penutupan lama **tetap berlaku** dan tidak diulang. `VAL-APR-01`/`02` (penjaga dan
badan hukum) berlaku juga untuk endpoint pengaturan. Aturan `19`, `20`, `32` menolak pengaturan; `21`..`26` menolak
Setujui/Tolak anggaran; `27`..`30` menolak Setujui/Tolak penutupan; `31` dari filter hak.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-APR-19` | Proses wajib dan dikenal | `PUT process-levels` | `400` | "Proses persetujuan tidak dikenal." | `process: 9` → ditolak |
| `VAL-APR-20` | Jumlah tingkat 1, 2, atau 3 | `PUT process-levels` | `400` | "Jumlah tingkat persetujuan harus 1, 2, atau 3." | `4` → ditolak |
| `VAL-APR-21` | Tingkat alamat harus sama dengan tingkat berjalan dan tidak melebihi jumlah tingkat (anggaran) | Enam endpoint Setujui/Tolak anggaran, status Diajukan | `409` | "Anggaran sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." / "Anggaran belum sampai di tingkat {t}; saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman." / "Anggaran ini hanya membutuhkan {n} tingkat persetujuan." | Klik tingkat 1 dari layar lama sesudah tingkat 1 disetujui → ditolak |
| `VAL-APR-22` | Pengaju tidak boleh menyetujui (tingkat mana pun) maupun menolak (lama) | Enam endpoint Setujui/Tolak anggaran | `403` | "Anggaran tidak dapat disetujui oleh pengajunya sendiri." / "Anggaran tidak dapat ditolak oleh pengajunya sendiri." | Staf E memegang tingkat 2 → ditolak di tingkat 2 |
| `VAL-APR-23` | Satu orang satu tingkat per putaran (anggaran) | Tiga endpoint Setujui anggaran | `403` | "Anda sudah menyetujui anggaran ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." | F setuju tingkat 1 lalu tingkat 2 → ditolak |
| `VAL-APR-24` | Tabrakan index unik riwayat anggaran | Endpoint Setujui anggaran | `409` | "Anggaran {tahun} baru saja berubah oleh pengguna lain. Muat ulang." (lama) | — |
| `VAL-APR-25` | Alasan tolak wajib 1–500 (lama, kini juga di tingkat 2/3) | Tiga endpoint Tolak anggaran | `400` | "Alasan penolakan wajib diisi, paling banyak 500 karakter." | Alasan kosong di tingkat 3 → ditolak |
| `VAL-APR-26` | Anggaran Disetujui tidak dapat disetujui/ditolak lewat tingkat 2/3 | `/approve/level-2|3`, `/reject/level-2|3` | `409` | "Anggaran {tahun} versi {v} sudah disetujui di semua tingkat. Muat ulang halaman." | Setujui tingkat 3 dua kali → kedua ditolak |
| `VAL-APR-27` | Tingkat alamat harus sama dengan tingkat berjalan dan tidak melebihi jumlah tingkat (penutupan) | Enam endpoint Setujui/Tolak penutupan, status Menunggu Persetujuan Penutupan | `409` | "Penutupan periode {nama} sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." / "… belum sampai di tingkat {t}; saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman." / "Penutupan periode {nama} hanya membutuhkan {n} tingkat persetujuan." | Tingkat 2 dipanggil saat menunggu tingkat 1 → ditolak |
| `VAL-APR-28` | Satu orang satu tingkat per putaran (penutupan) | Tiga endpoint Setujui penutupan | `403` | "Anda sudah menyetujui penutupan periode ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." | Direktur K setuju tingkat 1 lalu tingkat 2 → ditolak |
| `VAL-APR-29` | Tabrakan index unik riwayat penutupan | Endpoint Setujui penutupan | `409` | "Penutupan periode {nama} baru saja diubah pengguna lain. Muat ulang halaman." | — |
| `VAL-APR-30` | Pengaju penutupan tidak boleh menyetujui di tingkat mana pun (lama); alasan tolak wajib (lama) | Enam endpoint Setujui/Tolak penutupan | `403` / `400` | "Penutupan tidak dapat disetujui oleh orang yang mengajukannya." / "Alasan penolakan wajib diisi." | — |
| `VAL-APR-31` | Tanpa hak tingkat yang diminta alamat, atau tanpa hak pengaturan | Delapan endpoint tingkat 2/3; `GET`/`PUT process-levels` | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." | Pemegang `Journal : ApproveLevel2` saja memanggil `/budgets/{id}/approve/level-2` → ditolak |
| `VAL-APR-32` | Tabrakan unique pengaturan (dua admin bersamaan) | `PUT process-levels` | `409` | "Pengaturan baru saja diubah pengguna lain. Muat ulang halaman." | — |

**Bukan galat (`200`), tetapi pesan berubah:**

| Keadaan | Pesan |
|---|---|
| Ajukan anggaran / penutupan dengan lebih dari satu tingkat | "Anggaran {tahun} versi {v} diajukan dan membutuhkan {n} tingkat persetujuan." / "Penutupan periode {nama} berhasil diajukan dan membutuhkan {n} tingkat persetujuan." |
| Setuju bukan tingkat terakhir | "Anggaran {tahun} versi {v} disetujui di tingkat {k} dari {n}. Menunggu persetujuan tingkat {k+1}." / "Penutupan periode {nama} disetujui di tingkat {k} dari {n}. Menunggu persetujuan tingkat {k+1}." |
| Setuju tingkat terakhir dari lebih dari satu tingkat | "Anggaran {tahun} versi {v} disetujui di tingkat {n} dari {n}." (+ "; versi {x} digantikan.") / "Penutupan periode {nama} disetujui di tingkat {n} dari {n}; periode menjadi tutup sementara." |
| Tolak dengan lebih dari satu tingkat | "Anggaran {tahun} versi {v} ditolak di tingkat {k} dari {n}: {alasan}" / "Penutupan periode {nama} ditolak di tingkat {k} dari {n}; periode kembali terbuka." |
| Pengaturan diubah / sama | "Jumlah tingkat persetujuan {proses} diubah dari {lama} menjadi {baru} tingkat." / "Jumlah tingkat persetujuan {proses} tetap {n} tingkat." |
| Satu tingkat | Pesan lama tidak berubah |


---

## 17. Realisasi Anggaran Beban *(`ACC-VALIDATION-0.23`, **`approved`** Rizki 14 Desember 2026, `GATE-DESAIN-1214`)*

Dasar: `ACC-DEC-314`..`324`; kontrak `ACC-API-0.28`; `02-backend-architecture.md` bagian 36. Dua kelompok aturan:
laporan (`VAL-RAB-*`, tidak menulis data) dan penjagaan akun alokasi pada anggaran dan pengaturan alokasi
(`VAL-BGT-18` baru, `VAL-ALC-14` diperluas). Aturan anggaran dan alokasi lama **tetap berlaku** dan tidak diulang.

### 17.1 Laporan

Hanya `VAL-RAB-01`..`05` yang menolak permintaan; sisanya **bukan galat** — laporan tetap dikirim `200`.

| ID | Aturan | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|
| `VAL-RAB-01` | Penjaga badan hukum yang ada | `400`/`403` | Pesan penjaga yang ada | — |
| `VAL-RAB-02` | `PeriodCode` wajib, berbentuk `YYYY-MM` — sama dengan `VAL-TGT-02` | `400` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." | `2027/07` → ditolak |
| `VAL-RAB-03` | Periode harus ada pada badan hukum itu — sama dengan `VAL-TGT-03` | `404` | "Periode akuntansi tidak ditemukan." | `2099-01` → ditolak |
| `VAL-RAB-04` | `CostCenterId` bila diisi: unit badan hukum itu yang tidak dihapus; aktif maupun nonaktif diterima — pesan Laba Rugi yang ada | `400` | "Unit biaya tidak ditemukan pada badan hukum ini." | Guid unit badan hukum lain → ditolak; unit nonaktif LDR-02 → diterima |
| `VAL-RAB-05` | Pemanggil wajib punya `GeneralLedger : Read` **dan** `Budget : Read` | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." | Akun ber-`GeneralLedger : Read` tanpa hak anggaran → ditolak |
| `VAL-RAB-06` | Tahun buku belum punya versi anggaran Disetujui → realisasi tetap, seluruh nilai anggaran, selisih, terpakai, tanda, dan sisa `null` | `200` | `BudgetUnavailableReason`: "Belum ada anggaran disetujui untuk {t}." | 2020 tanpa anggaran |
| `VAL-RAB-07` | Hanya versi berstatus Disetujui yang menjadi anggaran; Digantikan, Draft, Diajukan, Ditolak tidak pernah dipakai | `200` | — | 2026: v1 Digantikan diabaikan, v2 dipakai |
| `VAL-RAB-08` | Anggaran ≤ 0 → persen terpakai `null` ("—"), bukan 0 % atau tak hingga | `200` | — | 6-5300 tak dianggarkan dengan realisasi Rp 4.000.000 |
| `VAL-RAB-09` | Tanda `OverBudget` (1) bila anggaran > 0 dan realisasi > anggaran; `NoBudget` (2) bila anggaran = 0, realisasi > 0, dan versi Disetujui ada; selain itu `null`. Dinilai terpisah untuk bulan dan kumulatif, pada akun, induk, dan total | `200` | — | Juli: 56 jt > 50 jt → 1; Januari–Juli: 330 jt < 350 jt → `null` |
| `VAL-RAB-10` | Akun bernilai nol pada kelima nilai dasar (anggaran bulan, realisasi bulan, anggaran kumulatif, realisasi kumulatif, anggaran setahun) dan seluruh keturunannya tidak dikirim | `200` | — | Akun 6-7000 tanpa anggaran dan tanpa jurnal |
| `VAL-RAB-11` | Akun Pendapatan tidak pernah masuk laporan, walau dianggarkan | `200` | — | Baris 4-1001 pada versi berlaku diabaikan |
| `VAL-RAB-12` | Dua akun alokasi badan hukum tidak pernah masuk laporan, di sisi realisasi maupun anggaran. Bila akun alokasi belum diatur, seluruh akun Beban dihitung dan `AllocationNotice` kosong | `200` | `AllocationNotice` bila diatur | Jurnal `JA` November 2026 tidak mengubah realisasi unit mana pun |
| `VAL-RAB-13` | Bila unit dipilih, kedua sisi hanya menghitung baris yang mencatat unit itu; baris jurnal dan baris anggaran tanpa unit tidak ikut | `200` | `CostCenterNotice` | Jurnal beban lama tanpa unit hanya terhitung di "Semua unit" |

**Urutan penolakan:** `01` → `02` → `03` → `04`; `05` lapis `GeneralLedger` oleh filter sebelum seluruhnya, lapis
`Budget` oleh controller sebelum service dipanggil.

**Yang sengaja tidak divalidasi:** status periode (`Open`, `Closing`, `Closed`, dibuka kembali) — sama dengan laporan
keuangan lain; bulan yang belum berjalan boleh dipilih dan realisasinya Rp 0. Unit nonaktif tidak ditolak supaya data
lama unit yang sudah ditutup tetap terbaca (`ACC-DEC-324` butir 4).

### 17.2 Akun alokasi pada anggaran — `VAL-BGT-18` (baru, melengkapi bagian 9)

**Akun alokasi** = dua akun pada pengaturan alokasi badan hukum anggaran itu (Alokasi Biaya Keluar dan Beban Alokasi
Masuk). Bila belum diatur, aturan ini tidak berlaku. **Versi acuan** = versi Disetujui tahun buku itu selain dirinya;
bila tidak ada, versi sumber revisi — sama dengan `VAL-BGT-10`. **Baris warisan** = baris pada versi revisi yang
pasangan akun × unitnya ada di versi acuan.

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-BGT-18a` | Baris pada akun alokasi yang **bukan** baris warisan ditolak | `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import` | `400` (daftar galat per baris yang ada) | Layar: "Baris {n}: akun {kode} adalah akun alokasi biaya dan tidak boleh dianggarkan." CSV: "Baris {n} kolom Kode Akun: akun {kode} adalah akun alokasi biaya dan tidak boleh dianggarkan." | Versi 1 tahun 2028 dengan baris 6-9200 unit RI → ditolak |
| `VAL-BGT-18b` | Baris warisan wajib bernilai 0 pada setiap bulan yang periodenya masih Terbuka; bulan yang sudah tidak Terbuka tetap dijaga `VAL-BGT-10` | Sama | `400` | Layar: "Baris {n}: akun {kode} adalah akun alokasi biaya; nilai {bulan} yang masih Terbuka wajib 0." CSV: "Baris {n} kolom {Ags}: …" | Revisi v3 2027 menyalin 6-9100 Laundry Rp 1.000.000 per bulan; Agustus masih Terbuka → ditolak menyebut Agustus |
| `VAL-BGT-18c` | Ajukan memeriksa ulang baris tersimpan dengan aturan `18a`/`18b` | `POST /budgets/{id}/submit` | `422` | "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: {akun · unit}{, dan {x} baris lain}. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya." | Draft yang disimpan sebelum rilis dengan baris 6-9100 → ditolak |

**Urutan.** Pada simpan dan impor, `18a`/`18b` dinilai bersama `VAL-BGT-05`..`08` dan seluruh galat diurutkan per nomor
baris (ringkasan "Baris anggaran tidak disimpan: …" yang ada). Baris yang akunnya tidak ditemukan (`VAL-BGT-05`) tidak
dinilai `18`. Pada Ajukan: status (`VAL-BGT` lama) → tanpa baris → `18c` → `VAL-BGT-10` → mulai putaran. Label baris
memakai bentuk `VAL-BGT-10` ("{kode akun} · {nama unit}"), paling banyak lima disebut.

**Yang sengaja tidak divalidasi:** versi yang sudah Diajukan atau Disetujui saat rilis — persetujuan tidak memeriksa
ulang baris, dan versi Disetujui tidak pernah diubah. Laporan tetap benar karena baris akun alokasi tidak pernah
dihitung (`VAL-RAB-12`).

### 17.3 Pengaturan akun alokasi — `VAL-ALC-14` diperluas (melengkapi bagian 13)

| ID | Aturan | Titik | Kode | Pesan untuk pengguna | Contoh |
|---|---|---|---|---|---|
| `VAL-ALC-14` | Akun alokasi yang **baru dipilih** belum pernah dipakai baris jurnal mana pun, baris aturan posting, baris template berulang, **atau baris anggaran yang tidak dihapus pada anggaran yang tidak dihapus (status apa pun)** | `PUT /settings` | `409` | Tidak berubah: "Akun {kode} {nama} sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." | Akun uji 6-9300 yang dianggarkan di Draft 2028 → ditolak; akun yang sudah terpasang tidak diperiksa ulang |

Urutan aturan bagian 13 tidak berubah: `VAL-ALC-15` (pengaturan terkunci `JA`) tetap mendahului `14`.

### 17.4 Ringkasan pesan baru

| Keadaan | Bunyi |
|---|---|
| Laporan berhasil | "Realisasi anggaran beban {periode} badan hukum {nama} unit {kode unit atau semua unit} berhasil diambil; anggaran: Anggaran {t} versi {n}." / "…; belum ada anggaran disetujui untuk {t}." |
| Penolakan hak lapis 2 (log) | "Akses realisasi anggaran beban ditolak: tanpa hak Budget : Read." |
| Catatan unit | "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung." |
| Catatan alokasi | "Realisasi adalah beban langsung. Akun alokasi biaya {kode keluar} dan {kode masuk} tidak dihitung." |
| `VAL-BGT-18a`, `18b`, `18c` | Tabel 17.2 |
