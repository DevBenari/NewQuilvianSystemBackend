# Accounting — State Transition Matrix

| Field | Value |
|---|---|
| `contract_version` | `ACC-STATE-0.1` |
| Status | `draft` — approval adalah tindakan manusia |
| Owner | Rizki (Product/Domain Owner Accounting) |
| `approved_by` / `approved_at` | Belum ada |
| `input_revision` | `00-interview-decisions.md@3`, `02-backend-architecture.md@3` |
| Traceability | `ACC-DEC-006`, `ACC-DEC-010`, `ACC-DEC-012`, `ACC-DEC-015`, `ACC-DEC-016`, `ACC-DEC-017`, `ACC-DEC-025`, `ACC-DEC-026`, `ACC-DEC-027`, `ACC-DEC-028`, `ACC-DEC-029` |
| Dampak kompatibilitas | Kontrak baru, tidak menggantikan kontrak mana pun |

## 1. Status jurnal

### 1.1 Perpindahan yang sah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Buat | `Draft` | Accounting Staff | Punya hak `Journal : Create`; badan hukum dan jenis jurnal terisi | `403` bila tidak berhak; `400` bila isian kurang |
| `Draft` | Ubah | `Draft` | Pembuatnya, atau Accounting Staff lain yang berhak | Jurnal masih `Draft` | `409` — jurnal sudah tidak dapat disunting |
| `Draft` | Hapus | *(terhapus)* | Pembuatnya | Jurnal masih `Draft` | `409` — hanya draft yang boleh dihapus |
| `Draft` | Ajukan | `PendingApproval` | Accounting Staff | Sembilan syarat pengajuan pada bagian 1.3 terpenuhi | `400` atau `422` sesuai syarat yang gagal |
| `PendingApproval` | Setujui | `Approved` | Accounting Approver | Penyetuju **bukan** pembuat jurnal (`ACC-DEC-016`) | `403` — jurnal buatan sendiri tidak boleh disetujui sendiri |
| `PendingApproval` | Tolak | `Rejected` | Accounting Approver | Alasan penolakan wajib diisi | `400` bila alasan kosong |
| `Rejected` | Sunting kembali | `Draft` | Pembuatnya | — | — |
| `Approved` | Sahkan | `Posted` | Accounting Manager | Periode masih menerima jenis jurnal ini; keseimbangan dihitung ulang dan tetap seimbang | `422` bila periode menolak; `400` bila ternyata tidak seimbang |
| `Approved` | Tolak | `Rejected` | Accounting Manager | Alasan wajib diisi | `400` bila alasan kosong |
| `Posted` | Balik | `Posted` *(tetap)* + jurnal pembalik baru berstatus `PendingApproval` | Accounting Manager | Alasan wajib; periode tujuan jurnal pembalik masih menerima penyesuaian | `422` bila periode menolak |

Perhatikan baris terakhir: membalik jurnal **tidak mengubah status jurnal asal**. Jurnal asal
tetap `Posted` dan isinya tetap utuh, sesuai `ACC-DEC-006`. Yang lahir adalah jurnal baru.

### 1.2 Perpindahan yang TIDAK sah

Bagian ini sama pentingnya dengan bagian sebelumnya. Semua yang tidak terdaftar di bagian 1.1
adalah tidak sah, dan yang paling mungkin dicoba adalah berikut ini.

| Percobaan | Kenapa ditolak | Kode | Pesan bagi pengguna |
|---|---|---|---|
| `Posted` → Ubah | `ACC-DEC-006`, riwayat yang sudah disahkan permanen | `409` | "Jurnal yang sudah disahkan tidak dapat diubah. Gunakan pembalikan atau jurnal penyesuaian." |
| `Posted` → Hapus | Sama seperti di atas, termasuk lewat penandaan `IsDelete` | `409` | "Jurnal yang sudah disahkan tidak dapat dihapus." |
| `Draft` → Sahkan | Melompati persetujuan | `409` | "Jurnal harus diajukan dan disetujui lebih dahulu." |
| `PendingApproval` → Sahkan | Melompati persetujuan | `409` | "Jurnal belum disetujui." |
| `PendingApproval` → Ubah | Sedang dinilai penyetuju | `409` | "Jurnal sedang menunggu persetujuan dan tidak dapat diubah." |
| `Approved` → Ubah | Sudah disetujui, isinya tidak boleh berubah diam-diam | `409` | "Jurnal sudah disetujui dan tidak dapat diubah. Minta penolakan lebih dahulu bila perlu diperbaiki." |
| `Rejected` → Setujui | Harus disunting dan diajukan ulang | `409` | "Jurnal yang ditolak harus diperbaiki dan diajukan kembali." |
| Menyetujui jurnal sendiri | `ACC-DEC-016`, tanpa pengecualian | `403` | "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri." |
| `Posted` → Balik dua kali | Satu jurnal hanya boleh dibalik sekali | `409` | "Jurnal ini sudah pernah dibalik dengan jurnal {nomor}." |
| Membalik jurnal yang belum `Posted` | Tidak ada yang perlu dibalik | `409` | "Hanya jurnal yang sudah disahkan yang dapat dibalik." |

### 1.3 Sembilan syarat pengajuan

Diperiksa saat `Draft` → `PendingApproval`, dan **diperiksa ulang** saat `Approved` → `Posted`.

| No | Syarat | Keputusan asal |
|---:|---|---|
| 1 | Total debit sama persis dengan total kredit | `ACC-DEC-021` |
| 2 | Jurnal punya sekurang-kurangnya dua baris | Turunan aturan keseimbangan |
| 3 | Setiap baris mengisi tepat satu sisi, debit atau kredit, dan nilainya lebih besar dari nol | Struktur baris |
| 4 | Seluruh akun yang dipakai berstatus aktif | `ACC-DEC-024` |
| 5 | Seluruh akun yang dipakai menerima transaksi | `ACC-DEC-022` |
| 6 | Seluruh akun yang dipakai milik badan hukum yang sama dengan jurnalnya | `ACC-DEC-037` |
| 7 | Baris yang akunnya berjenis beban wajib menyebutkan Cost Center | `ACC-DEC-019` |
| 8 | Cost Center yang dipilih aktif dan milik badan hukum yang sama | `ACC-DEC-019`, `ACC-DEC-037` |
| 9 | Periode akuntansi tujuan menerima jenis jurnal ini | `ACC-DEC-012` |

Syarat 9 sengaja diperiksa dua kali. Periode bisa saja ditutup di antara pengajuan dan
pengesahan, dan pemeriksaan kedua inilah yang mencegah jurnal masuk ke periode yang sudah
terkunci.

## 2. Status periode akuntansi

### 2.1 Perpindahan yang sah

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Bangkitkan setahun | `Open` | Accounting Administrator | Tahun buku itu belum pernah dibangkitkan untuk badan hukum tersebut | `409` — periode sudah ada |
| `Open` | Tutup sementara | `SoftClosed` | Accounting Manager | — | `403` bila bukan Manager |
| `Open` | Tutup permanen | `Closed` | Accounting Manager | — | `403` bila bukan Manager |
| `SoftClosed` | Tutup permanen | `Closed` | Accounting Manager | — | `403` bila bukan Manager |
| `SoftClosed` | Buka kembali | `Open` | Accounting Manager | Alasan tertulis wajib | `400` bila alasan kosong |
| `Closed` | Buka kembali | **`SoftClosed`** | Accounting Manager | Alasan tertulis wajib | `400` bila alasan kosong |

Baris terakhir adalah bagian terpenting pada tabel ini. Periode yang sudah tutup permanen
**tidak** kembali ke Terbuka, melainkan ke Tutup Sementara. Ini yang mewujudkan `ACC-DEC-028`:
setelah dibuka kembali, hanya penyesuaian dan pembalikan yang boleh masuk, bukan jurnal
operasional baru.

Tidak ada batas waktu pembukaan kembali. Owner memilih cukup dengan alasan tertulis yang tercatat
di jejak audit.

### 2.2 Apa yang diterima setiap status

| Status periode | Jurnal Umum `JU` | Jurnal Penyesuaian `JP` | Jurnal Pembalik `JB` | Saldo Awal `SA` |
|---|:---:|:---:|:---:|:---:|
| `Open` — Terbuka | Diterima | Diterima | Diterima | Diterima |
| `SoftClosed` — Tutup Sementara | **Ditolak** | Diterima | Diterima | **Ditolak** |
| `Closed` — Tutup Permanen | **Ditolak** | **Ditolak** | **Ditolak** | **Ditolak** |

Pesan penolakan menyebut nama periodenya, bukan istilah teknis. Contoh:
"Periode September 2026 sudah ditutup sementara. Hanya jurnal penyesuaian dan pembalikan yang
masih dapat disahkan."

### 2.3 Perpindahan yang TIDAK sah

| Percobaan | Kenapa ditolak | Kode | Pesan bagi pengguna |
|---|---|---|---|
| `Closed` → `Open` langsung | Melanggar `ACC-DEC-028` | `409` | "Periode yang sudah ditutup permanen hanya dapat dibuka kembali menjadi tutup sementara." |
| Tutup periode oleh selain Manager | `ACC-DEC-026` | `403` | "Hanya Manajer Akuntansi yang dapat menutup periode." |
| Buka kembali tanpa alasan | `ACC-DEC-027` | `400` | "Alasan pembukaan kembali wajib diisi." |
| Bangkitkan ulang tahun buku yang sudah ada | Akan menghasilkan periode ganda | `409` | "Periode tahun buku {tahun} sudah pernah dibuat untuk badan hukum ini." |
| Hapus periode | Periode adalah kerangka pembukuan, bukan data yang boleh hilang | `409` | "Periode akuntansi tidak dapat dihapus." |

## 3. Status daftar akun

Daftar akun tidak punya alur berstatus banyak. Yang ada hanya penanda aktif.

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| — | Buat | `IsActive = true` | Accounting Administrator | Kode belum dipakai badan hukum yang sama | `409` — kode akun sudah dipakai |
| Aktif | Nonaktifkan | `IsActive = false` | Accounting Administrator | Saldo akun tepat nol (`ACC-DEC-024`) | `409` — "Akun masih bersaldo {jumlah} dan tidak dapat dinonaktifkan." |
| Nonaktif | Aktifkan kembali | `IsActive = true` | Accounting Administrator | — | — |
| Aktif | Ubah kode | Kode baru | Accounting Administrator | Belum ada baris jurnal `Posted` yang memakainya (`ACC-DEC-023`) | `409` — "Kode akun tidak dapat diubah karena sudah dipakai pada jurnal yang disahkan." |
| Aktif | Jadikan menerima transaksi | `IsPostable = true` | Accounting Administrator | Akun tidak punya anak (`ACC-DEC-022`) | `409` — "Akun induk tidak dapat menerima transaksi." |


---

# PHASE 2 (`ACC-PH-006`) — Rencana, belum tersedia

| Field | Nilai |
|---|---|
| `contract_version` | `ACC-STATE-0.3` — 10 September 2026, `ACC-DEC-067` menetapkan periode `SoftClosed` menerima jurnal `JT`. Sebelumnya `0.2` |
| `last_changed_in` | `ACC-STATE-0.2` — 8 September 2026 |
| Penyesuaian atas keputusan owner | **`ACC-STATE-0.5` — approved Rizki, 28 September 2026 (`GATE-DESAIN-0928`).** Prasyarat dua perpindahan periode bertambah: `Open` → `PendingClosingApproval` kini menuntut **empat** penghalang nol, termasuk rekonsiliasi saldo subledger bila sudah berlaku; `SoftClosed` → `Closed` menuntut rekonsiliasi bersih (`ACC-DEC-076`, `107`, `111`). Nol status baru, nol perpindahan baru |
| Status | **`approved`** |
| `approved_by` / `approved_at` | Rizki / 8 September 2026 |
| Traceability | `ACC-DEC-045`, `046`, `047`, `049`, `052`, `055` |

## 1. Kejadian keuangan (`AccountingEventStatus`)

Status awal: **`Diterima`**. Status akhir: `Terjurnal` dan `Diabaikan`.

| Dari | Ke | Pemicu | Wewenang | Prasyarat |
|---|---|---|---|---|
| — | `Diterima` | Pesan masuk dari Finance | `AccountingEvent : Receive` | Kedua belas bidang terisi, mata uang rupiah |
| `Diterima` | `Terjurnal` | Aturan posting ketemu, pemrosesan berhasil | Sistem | Periode menerima pencatatan; jurnal berhasil dibuat |
| `Diterima` | `Tertahan` | Aturan posting **tidak** ketemu, **atau kode jenis kejadian belum terdaftar** (`ACC-DEC-075`) | Sistem | — |
| `Diterima` | `Gagal` | Tiga percobaan otomatis habis | Sistem | `AttemptCount = 3` |
| `Tertahan` | `Terjurnal` | Akuntansi menambah aturan posting — dan jenis kejadiannya bila belum terdaftar — lalu kejadian diproses ulang | Sistem atau `AccountingEvent : Retry` | Aturan posting untuk jenis itu kini ada dan aktif. Kejadian yang `EventTypeId`-nya kosong dipasangkan ke jenis yang kodenya sama dengan `EventTypeCode` tersimpan (`ACC-DEC-075`) |
| `Gagal` | `Terjurnal` | Coba ulang manual berhasil | `AccountingEvent : Retry` | — |
| `Gagal` | `Diabaikan` | Akuntansi menyatakan kejadian tidak perlu dijurnal | `AccountingEvent : Ignore` | **Alasan tertulis wajib** |

#### Tambahan `ACC-STATE-0.4` — approved Rizki, 24 September 2026 (`GATE-DESAIN-0924`) (`ACC-DEC-084`, `087`, `092`)

Status baru **`Tercatat`** untuk pesan saldo subledger (`EventKind = SaldoSubledger`): pesan sudah
disimpan sebagai saldo rekonsiliasi dan **tidak pernah** menghasilkan jurnal. `Tercatat` adalah
status akhir. Status akhir menjadi `Terjurnal`, `Tercatat`, dan `Diabaikan`.

| Dari | Ke | Pemicu | Wewenang | Prasyarat |
|---|---|---|---|---|
| `Diterima` | `Tercatat` | Pesan saldo diproses | Sistem | Jenis terdaftar berjenis `SaldoSubledger`; rincian saldo sah |
| `Tertahan` | `Tercatat` | Jenis saldo didaftarkan belakangan, lalu kejadian diproses ulang | Sistem atau `AccountingEvent : Retry` | Rincian saldo di `RawPayload` sah |
| `Tertahan` | `Gagal` | Pesan saldo yang diproses ulang ternyata rinciannya tidak sah | Sistem | — |
| `Diterima` | `Diterima` | Gangguan teknis pada percobaan di dalam request | Sistem | Status tidak berubah; percobaan gagal dicatat, penjadwal mengambil alih sesudah masa tenggang (`02-backend-architecture.md` bagian 22.5) |
| `Gagal` | `Tercatat` | Coba ulang manual pesan saldo berhasil | `AccountingEvent : Retry` | — |

Setiap perpindahan **dari `Diterima`** dikerjakan bersyarat — hanya berhasil bila statusnya masih
`Diterima` saat disimpan — supaya request dan penjadwal tidak memproses kejadian yang sama dua kali.

| Dari | Ke | Kenapa dilarang |
|---|---|---|
| `Tercatat` | mana pun | Saldo sudah tercatat. Koreksi saldo datang sebagai pesan baru dengan `SourceVersion` lebih tinggi, bukan dengan mengubah status |
| kejadian `Transaksi` | `Tercatat` | `Tercatat` hanya untuk pesan saldo |
| pesan saldo | `Terjurnal` | Pesan saldo tidak pernah dijurnal |

### Perpindahan yang DILARANG

| Dari | Ke | Kenapa dilarang |
|---|---|---|
| `Terjurnal` | mana pun | Jurnal sudah terbentuk. Membatalkannya menuntut pembalikan jurnal, bukan pengubahan status kejadian |
| `Tertahan` | `Diabaikan` | Kejadian tertahan itu **sah** dan menunggu pemetaan. Mengabaikannya berarti kehilangan angka yang seharusnya masuk buku besar. Yang boleh diabaikan hanya yang `Gagal` |
| `Diabaikan` | mana pun | Status akhir. Bila keliru diabaikan, kejadian dikirim ulang oleh Finance dengan nomor baru |
| `Diterima` | `Diabaikan` | Belum pernah dicoba, jadi belum ada dasar menyatakannya tidak perlu dijurnal |

**Kenapa `Tertahan` tidak boleh langsung diabaikan** adalah aturan yang paling mudah salah
dirancang. Contohnya: kejadian penyusutan Rp 4.000.000 tertahan karena akun belum dipetakan.
Bila petugas boleh mengabaikannya untuk membersihkan layar, beban Rp 4.000.000 hilang dari
laporan tanpa jejak apa pun bahwa ia pernah ada.

#### Tambahan `ACC-STATE-0.6` — approved Rizki, 29 September 2026 (`GATE-DESAIN-0929`) (`ACC-DEC-116`, `118`, `119`)

Satu perpindahan kejadian baru, dan satu baris larangan di bawah dipersempit. **Nol status baru.**
"Jurnal hasil kejadian" di bagian ini berarti jurnal yang ditunjuk `AccAccountingEvent.JournalId`
milik kejadian yang tidak terhapus — pengenal yang sama dengan `BE-ACC-P2-034`.

| Dari | Ke | Pemicu | Wewenang | Prasyarat |
|---|---|---|---|---|
| `Terjurnal` | `Gagal` | Jurnal hasil kejadian itu **dihapus** | `Journal : Delete` (`ACC-DEC-121`) | Jurnalnya masih `Draft` atau `Rejected`. Dikerjakan dalam **satu transaksi** dengan penghapusan jurnal; tautan `JournalId` dilepas; satu baris riwayat percobaan gagal "Jurnal draft {nomor jurnal} dihapus oleh {nama pengguna}." (`ACC-DEC-117`). Perpindahan bersyarat — hanya berhasil bila kejadian masih `Terjurnal` dan masih menunjuk jurnal itu |

**Baris larangan `Terjurnal` → mana pun dipersempit:** larangan tetap berlaku, **kecuali** `Terjurnal`
→ `Gagal` lewat penghapusan di atas. Begitu jurnalnya `PendingApproval`, `Approved`, atau `Posted`,
jalannya tetap penolakan atau pembalikan jurnal.

**Status jurnal hasil kejadian** — tambahan atas bagian 1.1 dan 1.2 MVP:

| Dari | Tindakan | Ke | Aturan |
|---|---|---|---|
| `Draft` hasil kejadian | Ubah | — | **Dilarang** `409` (`ACC-DEC-119`) |
| `Rejected` hasil kejadian | Sunting kembali | — | **Dilarang** `409` (`ACC-DEC-119`). Jalan keluarnya Ajukan ulang atau Hapus |
| `Draft` hasil kejadian | Hapus | *(terhapus)*; kejadian → `Gagal` | Diizinkan (`ACC-DEC-116`) |
| `Rejected` hasil kejadian | Hapus | *(terhapus)*; kejadian → `Gagal` | **Diizinkan** (`ACC-DEC-118`). Jurnal manual `Rejected` tetap tidak dapat dihapus |

**Contoh.** `EVT-UJI-034A` membentuk `JU/2031/01/00003` (Draft). Petugas menghapus jurnal itu karena
aturan `PATIENT_PAYMENT` salah akun. Sesudahnya `EVT-UJI-034A` berstatus `Gagal`, riwayat
percobaannya bertambah "Jurnal draft JU/2031/01/00003 dihapus oleh Rizki.", dan daftar periksa
Januari 2031 menghitung satu kejadian gagal sampai kejadian itu dicoba ulang atau diabaikan.

## 2. Periode akuntansi (`AccountingPeriodStatus`) — diperluas

Nilai `PendingClosingApproval = 4` **ditambahkan di belakang**, bukan disisipkan. Menyisipkan di
tengah akan mengubah arti angka yang sudah tersimpan di database.

| Dari | Ke | Pemicu | Wewenang | Prasyarat |
|---|---|---|---|---|
| `Open` | `PendingClosingApproval` | Pengajuan penutupan | `Period : Close` (Accounting Manager) | **Nol penghalang** — kini **tiga**: jurnal belum disahkan, kejadian gagal, dan shift kasir belum ditutup (`ACC-DEC-051` diperluas `ACC-DEC-065`). **Sejak `0.5`:** menjadi **empat** — ditambah rekonsiliasi saldo subledger yang belum bersih, hanya sejak titik mulai rekonsiliasi badan hukum itu (`ACC-DEC-076`, `107`) |
| `PendingClosingApproval` | `SoftClosed` | Persetujuan penutupan | `Period : Approve` (**Director**) | Penyetuju **bukan** pengaju |
| `PendingClosingApproval` | `Open` | Penolakan penutupan | `Period : Approve` | Alasan tertulis wajib |
| `SoftClosed` | `Open` | Pembukaan kembali | `Period : Close` | Alasan tertulis wajib (`ACC-DEC-027`) |
| `SoftClosed` | `Closed` | Penutupan permanen | `Period : Close` | Sudah `SoftClosed`. **Sejak `0.5`:** rekonsiliasi saldo subledger periode itu bersih, dihitung ulang saat itu; bila belum → `409`, periode tetap `SoftClosed` (`ACC-DEC-111`). Tidak berlaku sebelum titik mulai rekonsiliasi |

### Perpindahan yang DILARANG

| Dari | Ke | Kenapa dilarang |
|---|---|---|
| `Open` | `SoftClosed` | Melompati persetujuan. Inilah yang diubah `ACC-DEC-052` — pada MVP perpindahan ini sah, pada Phase 2 tidak lagi |
| `Closed` | mana pun | Tertutup permanen |
| `PendingClosingApproval` | `Closed` | Penutupan permanen hanya dari `SoftClosed` |

**Kenapa Setujui tidak ikut memeriksa rekonsiliasi** *(`0.5`)*. Periode yang disetujui masuk
Tutup Sementara, yang masih dapat dikoreksi. Titik terakhir sebelum angka membeku adalah Tutup
Permanen — di sanalah pemeriksaan kedua ditaruh (`ACC-DEC-111`). Contoh: diajukan 3 Oktober dalam
keadaan cocok, disetujui, lalu 10 Oktober Finance mengirim saldo Piutang versi 2 yang berselisih
Rp 1.500.000; Tutup Permanen 12 Oktober ditolak `409`.

**Catatan kompatibilitas.** Periode yang sudah `SoftClosed` sebelum Phase 2 berdiri **tidak punya**
riwayat persetujuan, dan itu benar — mereka ditutup ketika aturannya memang belum ada. Sistem tidak
boleh menolak atau menandai mereka janggal.

## 3. Jurnal berulang — tidak punya status sendiri

Template hanya punya `IsActive`. Jurnal yang dihasilkannya adalah `AccJournal` biasa yang lahir
berstatus `Draft`, lalu menempuh daur hidup jurnal yang sudah ada (`ACC-STATE-0.1` bagian 1).
Tidak ada state machine kedua.

## 4. Jurnal penutup tahun — tidak punya status sendiri

Sama alasannya. Jurnal penutup lahir `Draft` berjenis `JT`, lalu diajukan, disetujui, dan
disahkan lewat jalur yang sudah ada. Koreksinya memakai pembalikan jurnal (`ACC-DEC-029`), bukan
mekanisme "buka kembali tahun buku" — **diratifikasi `ACC-DEC-068`, 10 September 2026, menutup
`DEC-ACC-P2-006`**.

### Periode mana yang menerima jurnal `JT` — `ACC-DEC-067`

| Status periode | Menerima `JT`? | Alasan |
|---|:---:|---|
| `Open` | Ya | Menerima seluruh jenis jurnal |
| `SoftClosed` | **Ya** | **Diratifikasi 10 September 2026.** Masa tenggang tutup buku adalah satu-satunya tempat jurnal penutup tahun dapat tinggal |
| `PendingClosingApproval` | Tidak | Menunggu persetujuan penutupan; tidak menerima jurnal apa pun |
| `Closed` | Tidak | Tutup permanen; tidak menerima jurnal apa pun, termasuk jurnal penutupnya sendiri |

**Kenapa `SoftClosed` wajib menerimanya.** Tutup tahun baru boleh disusun setelah seluruh periode
tahun itu tertutup, sementara tanggal akuntansi jurnal penutup wajib berada **di dalam** tahun
yang ditutup — yaitu tepat pada periode yang barusan ditutup. Menolak `JT` di sini membuat jurnal
penutup lahir sebagai draft yang **tidak akan pernah dapat diajukan maupun disahkan**, karena
syarat ke-9 `ACC-STATE-0.1` bagian 1.3 memeriksa aturan yang sama saat pengajuan dan pengesahan.

**Akibat yang perlu diketahui:** menutup Desember secara **permanen** sebelum tutup tahun
dijalankan akan mengunci tutup tahun selamanya. Urutan yang benar adalah tutup sementara seluruh
bulan, jalankan tutup tahun, baru tutup permanen.

## 5. Bagan akun — tidak punya status sendiri *(catatan Amendment ACC-FIN-001, 25 November 2026)*

Amendment Master COA (`ACC-API-0.18`, `02-backend-architecture.md` bagian 26) **tidak** menambah
status maupun perpindahan status. Akun tetap hanya punya `IsActive` dan `IsPostable` dengan aturan lama;
kode otomatis dan klasifikasi laporan adalah isian master, bukan status. Karena itu `ACC-STATE` tidak
naik versi pada amendment ini.


---

## 6. Anggaran (`BudgetStatus`) — baru *(`ACC-STATE-0.7`, Amendment ACC-FIN-013, 26 November 2026, **`approved`**, `GATE-DESAIN-1201`)*

Dasar: `ACC-DEC-190`, `191`, `196`, `199`.

```mermaid
stateDiagram-v2
    [*] --> Draft: Buat (v1) / Revisi (vN+1)
    Draft --> Diajukan: Ajukan
    Ditolak --> Diajukan: Ajukan ulang
    Diajukan --> Draft: Tarik (pengaju)
    Diajukan --> Disetujui: Setujui (bukan pengaju)
    Diajukan --> Ditolak: Tolak (bukan pengaju, beralasan)
    Disetujui --> Digantikan: versi berikutnya disetujui
    Draft --> [*]: Hapus
    Ditolak --> [*]: Hapus
```

| Status | Boleh ubah baris | Aksi sah | Terminal |
|---|:---:|---|:---:|
| Draft (`1`) | Ya | Simpan, unggah, ajukan, hapus | Tidak |
| Diajukan (`2`) | Tidak | Tarik, setujui, tolak | Tidak |
| Disetujui (`3`) | Tidak | Revisi (membuat versi baru) | Tidak — sampai digantikan |
| Ditolak (`4`) | Ya | Simpan, unggah, ajukan ulang, hapus | Tidak |
| Digantikan (`5`) | Tidak | — | Ya |

**Transisi tidak sah** → `409`, mis. Setujui versi Draft, Hapus versi Disetujui, Revisi dari versi Digantikan.
**Invariant:** per badan hukum × tahun buku paling banyak satu Disetujui dan paling banyak satu dalam proses
(Draft/Diajukan/Ditolak), dijaga index unik bersaring dan kunci transaksi.


---

## 7. Kunci grup akun per periode — baru *(`ACC-STATE-0.8`, Amendment ACC-FIN-002, 2 Desember 2026, **`approved`**, `GATE-DESAIN-1203`)*

Dasar: `ACC-DEC-226`, `229`, `231`, `233`, `235` butir 3, 6. Kunci tidak punya kolom status: keadaannya dibaca dari
ada atau tidaknya baris `AccAccountGroupLock` yang belum ditandai dibuka untuk grup × periode itu. Setiap
perpindahan menambah satu baris `AccAccountGroupLockHistory`.

```mermaid
stateDiagram-v2
    [*] --> Terbuka
    Terbuka --> Terkunci: Kunci (AccountingPeriod Close, catatan opsional)
    Terkunci --> Terbuka: Buka (AccountingPeriod Reopen, alasan wajib)
```

| Keadaan grup × periode | Arti bagi jurnal pada periode itu | Aksi sah | Terminal |
|---|---|---|---|
| Terbuka (tidak ada kunci berlaku) | Diterima, kecuali leluhurnya terkunci | Kunci | Tidak |
| Terkunci | Ditolak di Ajukan, Sahkan, sah dari kejadian, Balik — kecuali `JT` | Buka | Tidak |

**Transisi tidak sah** → `409`: Kunci grup yang sudah terkunci; Buka grup yang tidak terkunci; Kunci atau Buka pada
periode `Closed`. Siklus Terbuka → Terkunci → Terbuka boleh berulang tanpa batas; setiap putaran tercatat.

**Hubungan dengan status periode (`AccountingPeriodStatus`, bagian 2).** Keduanya berdiri sendiri. Kunci grup tidak
mengubah status periode, dan perpindahan status periode tidak mengubah kunci grup:

| Perpindahan periode | Akibat pada kunci grup |
|---|---|
| `Open` → `PendingClosingApproval` → `SoftClosed` | Kunci tetap; syarat 9 menyaring jenis jurnal dulu, lalu syarat 10 |
| `SoftClosed`/`Open` → `Closed` | Kunci tetap tercatat tetapi tidak dapat diubah; tidak lagi berarti karena periode menolak semua jurnal |
| `Closed` → `SoftClosed` (dibuka kembali) | Kunci yang tercatat **berlaku lagi** (`ACC-DEC-235` butir 3) |

**Invariant:** per grup × periode paling banyak satu kunci berlaku, dijaga unique bersaring dan kunci advisory per
badan hukum. Jurnal tidak pernah sah sesudah kunci yang menolaknya tersimpan (`ACC-DEC-235` butir 7).

## 8. Alokasi biaya per periode — baru *(`ACC-STATE-0.9`, Amendment ACC-FIN-003, 3 Desember 2026, **`approved`**, `GATE-DESAIN-1203B`)*

Dasar: `ACC-DEC-246`, `247`, `248`, `255` butir 9. Alokasi (`AccCostAllocationRun`) **tidak punya kolom status**:
statusnya diturunkan dari jurnal `JA`-nya dan jurnal `JB` yang membaliknya, sehingga tidak pernah berselisih dengan
jurnal. Semua perpindahan terjadi lewat tindakan jurnal yang ada, kecuali pembuatan dan Alokasi Ulang.

```mermaid
stateDiagram-v2
    [*] --> Diajukan: Buat Jurnal Alokasi (CostAllocation Generate)
    Diajukan --> Disetujui: Setujui JA (Journal Approve, bukan pembuat)
    Diajukan --> Ditolak: Tolak JA
    Disetujui --> Ditolak: Tolak JA
    Disetujui --> Berlaku: Sahkan JA (Journal Post)
    Berlaku --> PembalikanDiproses: Alokasi Ulang (Generate, alasan wajib) atau Balik dari layar Jurnal
    PembalikanDiproses --> Digantikan: JB disahkan
    PembalikanDiproses --> PembalikanDiproses: JB ditolak, diperbaiki, diajukan ulang
    Ditolak --> Dihapus: Hapus JA (Journal Delete)
    Digantikan --> [*]
    Dihapus --> [*]
```

| Status | Arti | Hidup? | Aksi sah | Terminal |
|---|---|:---:|---|---|
| `1` Diajukan | `JA` menunggu persetujuan; angka belum masuk laporan | Ya | Setujui, Tolak (layar Jurnal) | Tidak |
| `2` Disetujui | `JA` disetujui, belum disahkan | Ya | Sahkan, Tolak | Tidak |
| `3` Berlaku | `JA` sah; kolom Alokasi laporan per unit terisi | Ya | Alokasi Ulang | Tidak |
| `4` Pembalikan Diproses | `JB` pembalik ada tetapi belum sah; `JA` masih berlaku | Ya | Proses `JB` di layar Jurnal | Tidak |
| `5` Digantikan | `JB` sah; alokasi tidak berlaku lagi | Tidak | — | Ya |
| `6` Ditolak | `JA` ditolak; tidak dapat diajukan ulang (`VAL-ALC-29`) | Tidak | Hapus | Tidak |
| `7` Dihapus | `JA` Ditolak yang sudah dihapus | Tidak | — | Ya |

**Transisi tidak sah:** Buat Jurnal Alokasi saat ada alokasi hidup → `409` (`VAL-ALC-20`); Alokasi Ulang selain dari
Berlaku → `409` (`VAL-ALC-25`); menyunting `JA` → `409`; mengajukan ulang `JA` Ditolak → `409` (`VAL-ALC-29`);
membuat `JA` pada periode `Closed` atau `PendingClosingApproval` → `409` (`VAL-ALC-17`).

**Satu alokasi hidup per badan hukum × periode.** Sesudah status 5, 6, atau 7, Buat Jurnal Alokasi tersedia lagi
untuk periode itu. Riwayat alokasi menampilkan seluruh alokasi, termasuk yang tidak hidup.

**Keadaan alokasi periode (`CostAllocationPeriodState`)** — dibaca simulasi, laporan per unit, dan daftar periksa:

| Keadaan | Syarat | Daftar periksa |
|---|---|---|
| `1` Belum dijalankan | Tidak ada alokasi hidup | `ALLOCATION_NOT_RUN` bila ada aturan aktif |
| `2` Menunggu pengesahan | Alokasi hidup berstatus 1–2 | `ALLOCATION_NOT_RUN` bila ada aturan aktif; `UNPOSTED_JOURNALS` (lama) menahan |
| `3` Berlaku | Status 3, kolam terkini sama dengan tersimpan | — |
| `4` Usang | Status 3, kolam terkini berbeda atau ada sumber baru berkolam > 0 | `ALLOCATION_STALE` |
| `5` Pembalikan diproses | Status 4 | `UNPOSTED_JOURNALS` (lama) menahan selama `JB` belum sah |

**Hubungan dengan status periode (bagian 2).** Alokasi tidak mengubah status periode. Status periode membatasi kapan
`JA` dan `JB` dapat lahir dan disahkan: `Open` dan `SoftClosed` menerima `JA` (`ACC-DEC-245`); `PendingClosingApproval`
dan `Closed` menolak semua jurnal, sehingga alokasi yang masih Diajukan atau Disetujui tertahan sampai periode kembali
terbuka. Membuka kembali periode dari `Closed` ke `SoftClosed` tidak mengubah alokasi yang tercatat.

## 9. Jenjang persetujuan jurnal — keadaan di dalam `PendingApproval` *(`ACC-STATE-0.10`, Amendment ACC-FIN-004, 7 Desember 2026, **`approved`**, `GATE-DESAIN-1207B`)*

Dasar: `ACC-DEC-279`, `284`..`287`, `291`, `296`. **Nilai `JournalStatus` tidak bertambah** (`ACC-DEC-284`). Jenjang
adalah keadaan di dalam status `PendingApproval`, dibaca dari `AccJournal.CurrentApprovalLevel` dan baris putaran
berjalan (`AccJournalApprovalRound.RequiredApprovalLevels` = N). Setiap masuk `PendingApproval` membuka **putaran** baru.

```mermaid
stateDiagram-v2
    state "PendingApproval tingkat 1" as Tingkat1
    state "PendingApproval tingkat 2" as Tingkat2
    state "PendingApproval tingkat 3" as Tingkat3
    [*] --> Draft
    Draft --> Tingkat1: Ajukan (putaran baru, N dinilai)
    Rejected --> Tingkat1: Ajukan ulang (putaran baru, N dinilai ulang)
    Tingkat1 --> Tingkat2: Setujui tingkat 1 (N >= 2)
    Tingkat2 --> Tingkat3: Setujui tingkat 2 (N = 3)
    Tingkat1 --> Approved: Setujui tingkat 1 (N = 1)
    Tingkat2 --> Approved: Setujui tingkat 2 (N = 2)
    Tingkat3 --> Approved: Setujui tingkat 3 (N = 3)
    Tingkat1 --> Rejected: Tolak tingkat 1
    Tingkat2 --> Rejected: Tolak tingkat 2
    Tingkat3 --> Rejected: Tolak tingkat 3
    Approved --> Rejected: Tolak (Journal Approve)
    Approved --> Posted: Sahkan
```

### 9.1 Perpindahan yang sah

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Draft` / `Rejected` | Ajukan | `PendingApproval`, tingkat 1 dari N | `Journal : Submit` | Syarat lama; N = ambang aktif terbesar yang ≤ total debit, atau 1 | Syarat lama |
| — (pembalikan) | Balik | Jurnal koreksi `PendingApproval`, tingkat 1 dari N, putaran 1 | `Journal : Reverse` | Syarat lama | Syarat lama |
| `PendingApproval` tingkat k < N | Setujui tingkat k | `PendingApproval` tingkat k+1 | Pemegang hak tingkat k | Bukan pembuat; belum menyetujui tingkat lain pada putaran ini; alamat = tingkat k | `403` / `409` |
| `PendingApproval` tingkat N | Setujui tingkat N | `Approved` | Pemegang hak tingkat N | Sama | `403` / `409` |
| `PendingApproval` tingkat k | Tolak tingkat k | `Rejected` | Pemegang hak tingkat k | Alasan wajib; alamat = tingkat k | `400` / `409` |
| `Approved` | Tolak | `Rejected` | `Journal : Approve` | Alasan wajib; lewat Tolak tingkat 1 | `400` / `409` |
| `Approved` | Sahkan | `Posted` | `Journal : Post` | Syarat lama, diperiksa ulang | Syarat lama |

Hak tingkat: 1 = `Journal : Approve`, 2 = `Journal : ApproveLevel2`, 3 = `Journal : ApproveLevel3`.

### 9.2 Perpindahan yang TIDAK sah

| Percobaan | Kenapa ditolak | Kode | Pesan bagi pengguna |
|---|---|---|---|
| Setujui/Tolak tingkat yang bukan tingkat berjalan | Penyetuju melihat keadaan lama (`ACC-DEC-291`) | `409` | "Jurnal sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." |
| Setujui tingkat di atas N | Jurnal tidak membutuhkannya | `409` | "Jurnal ini hanya membutuhkan {n} tingkat persetujuan." |
| Orang yang sama menyetujui dua tingkat pada satu putaran | `ACC-DEC-279` | `403` | "Anda sudah menyetujui jurnal ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." |
| Pembuat menyetujui di tingkat mana pun | `ACC-DEC-016` | `403` | Pesan lama |
| Persetujuan tingkat tinggi menggantikan tingkat bawah | Tidak ada lompatan (`ACC-DEC-279` butir 3) | `409` | "Jurnal belum sampai di tingkat {t} …" |
| Tolak tingkat 2/3 pada jurnal `Approved` | `ACC-DEC-286` butir 2 | `409` | "Jurnal sudah disetujui di semua tingkat. Muat ulang halaman." |
| `Rejected` → lanjut dari tingkat terakhir | Tolak = putaran berakhir (`ACC-DEC-285`) | — | Tidak ada jalannya; Ajukan ulang membuka putaran baru dari tingkat 1 |
| Pemegang hak tingkat lain menolak | `ACC-DEC-286` butir 1 | `403` | "Anda tidak memiliki akses ke menu atau fitur ini." (alamat tingkat yang tidak dipegang) |

### 9.3 Invariant

1. Per jurnal per putaran: paling banyak satu persetujuan per tingkat, dan satu orang paling banyak satu persetujuan
   (index unik bersaring pada riwayat + kunci per jurnal).
2. N dan ambang yang dipakai **dibekukan** pada baris putaran; perubahan ambang tidak mengubah putaran yang berjalan
   (`ACC-DEC-287`).
3. `Approved` hanya tercapai sesudah tepat N persetujuan pada putaran berjalan, masing-masing dari orang berbeda dan
   bukan pembuat.
4. Jurnal tanpa putaran (`ApprovalRound = 0`, sudah menunggu atau disetujui saat rilis) = 1 tingkat; tidak pernah
   dinilai ulang.
5. Jurnal kejadian `LangsungSahkan` tidak pernah punya putaran (`Draft` → `Posted`, bagian 1, `ACC-DEC-283`).
6. Ambang (`AccJournalApprovalRule`) tidak punya status alur: hanya aktif/nonaktif/dihapus-tanda, dan perubahannya
   berlaku untuk pengajuan berikutnya saja (`ACC-DEC-294`).

## 10. Jenjang persetujuan anggaran dan penutupan periode — keadaan di dalam `Submitted` dan `PendingClosingApproval` *(`ACC-STATE-0.11`, Amendment ACC-FIN-028, 8 Desember 2026, **`approved`**, `GATE-DESAIN-1208`)*

Dasar: `ACC-DEC-299`..`306`; pola bagian 9. **Nilai `BudgetStatus` dan `AccountingPeriodStatus` tidak bertambah**
(`ACC-DEC-305` butir 1). Jenjang adalah keadaan di dalam status menunggu, dibaca dari `CurrentApprovalLevel` /
`CurrentClosingApprovalLevel` dan baris putaran berjalan (N). Setiap Ajukan membuka **putaran** baru dengan N dari
pengaturan badan hukum × proses (belum diatur = 1). Status lain dan perpindahannya tetap seperti bagian 6 (anggaran) dan
bagian 2 kedua (periode).

### 10.1 Anggaran

```mermaid
stateDiagram-v2
    state "Diajukan tingkat 1" as A1
    state "Diajukan tingkat 2" as A2
    state "Diajukan tingkat 3" as A3
    Draft --> A1: Ajukan (putaran baru, N dibaca)
    Rejected --> A1: Ajukan ulang (putaran baru)
    A1 --> A2: Setujui tingkat 1 (N >= 2)
    A2 --> A3: Setujui tingkat 2 (N = 3)
    A1 --> Approved: Setujui tingkat 1 (N = 1)
    A2 --> Approved: Setujui tingkat 2 (N = 2)
    A3 --> Approved: Setujui tingkat 3 (N = 3)
    A1 --> Rejected: Tolak tingkat 1
    A2 --> Rejected: Tolak tingkat 2
    A3 --> Rejected: Tolak tingkat 3
    A1 --> Draft: Tarik (pengaju)
    A2 --> Draft: Tarik (pengaju)
    A3 --> Draft: Tarik (pengaju)
    Approved --> Superseded: versi lain disetujui di tingkat terakhirnya
```

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Draft` / `Rejected` | Ajukan | `Submitted`, tingkat 1 dari N | `Budget : Update` | Syarat lama (baris ada, bulan terkunci) | Syarat lama |
| `Submitted` tingkat k < N | Setujui tingkat k | `Submitted` tingkat k+1 | Pemegang hak tingkat k | Bukan pengaju; belum menyetujui tingkat lain pada putaran ini; alamat = tingkat k | `403` / `409` |
| `Submitted` tingkat N | Setujui tingkat N | `Approved`; versi Disetujui lama → `Superseded` | Pemegang hak tingkat N | Sama | `403` / `409` |
| `Submitted` tingkat k | Tolak tingkat k | `Rejected` | Pemegang hak tingkat k | Bukan pengaju (lama); alasan 1–500; alamat = tingkat k | `400` / `403` / `409` |
| `Submitted` tingkat mana pun | Tarik | `Draft` | Pengaju (`Budget : Update`) | Putaran berakhir sebagai Ditarik | `403` / `409` lama |

Hak tingkat: 1 = `Budget : Approve`, 2 = `Budget : ApproveLevel2`, 3 = `Budget : ApproveLevel3`.

### 10.2 Penutupan periode

```mermaid
stateDiagram-v2
    state "PendingClosingApproval tingkat 1" as P1
    state "PendingClosingApproval tingkat 2" as P2
    state "PendingClosingApproval tingkat 3" as P3
    Open --> P1: Ajukan Penutupan (penghalang bersih, putaran baru)
    P1 --> P2: Setujui tingkat 1 (N >= 2)
    P2 --> P3: Setujui tingkat 2 (N = 3)
    P1 --> SoftClosed: Setujui tingkat 1 (N = 1)
    P2 --> SoftClosed: Setujui tingkat 2 (N = 2)
    P3 --> SoftClosed: Setujui tingkat 3 (N = 3)
    P1 --> Open: Tolak tingkat 1
    P2 --> Open: Tolak tingkat 2
    P3 --> Open: Tolak tingkat 3
```

| Dari | Tindakan | Ke | Siapa yang boleh | Syarat | Bila dilanggar |
|---|---|---|---|---|---|
| `Open` | Ajukan Penutupan | `PendingClosingApproval`, tingkat 1 dari N | `AccountingPeriod : Close` | Penghalang lama bersih (dihitung di sini saja) | `409` lama |
| `PendingClosingApproval` tingkat k < N | Setujui tingkat k | `PendingClosingApproval` tingkat k+1 | Pemegang hak tingkat k | Bukan pengaju; belum menyetujui tingkat lain pada putaran ini; alamat = tingkat k | `403` / `409` |
| `PendingClosingApproval` tingkat N | Setujui tingkat N | `SoftClosed` | Pemegang hak tingkat N | Sama | `403` / `409` |
| `PendingClosingApproval` tingkat k | Tolak tingkat k | `Open` (pengaju dikosongkan) | Pemegang hak tingkat k | Alasan wajib; alamat = tingkat k | `400` / `409` |

Hak tingkat: 1 = `AccountingPeriod : Approve`, 2 = `AccountingPeriod : ApproveLevel2`, 3 =
`AccountingPeriod : ApproveLevel3`. Selama `PendingClosingApproval` di tingkat mana pun, periode tetap menolak semua jurnal
(bagian 2 kedua; `ACC-DEC-300` butir 2).

### 10.3 Perpindahan yang TIDAK sah

| Percobaan | Kenapa ditolak | Kode | Pesan bagi pengguna |
|---|---|---|---|
| Setujui/Tolak tingkat yang bukan tingkat berjalan | Penyetuju melihat keadaan lama | `409` | "Anggaran sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." / "Penutupan periode {nama} sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman." |
| Setujui tingkat di atas N | Tidak dibutuhkan | `409` | "Anggaran ini hanya membutuhkan {n} tingkat persetujuan." / "Penutupan periode {nama} hanya membutuhkan {n} tingkat persetujuan." |
| Orang yang sama menyetujui dua tingkat pada satu putaran | `ACC-DEC-305` butir 2 | `403` | "Anda sudah menyetujui anggaran ini di tingkat {j}. …" / "Anda sudah menyetujui penutupan periode ini di tingkat {j}. …" |
| Pengaju menyetujui di tingkat mana pun | `ACC-DEC-190`, `052` | `403` | Pesan lama |
| Pengaju anggaran menolak anggarannya sendiri | Aturan lama (`ACC-DEC-305` butir 3) | `403` | "Anggaran tidak dapat ditolak oleh pengajunya sendiri." |
| Setujui/Tolak anggaran lewat tingkat 2/3 sesudah Disetujui | Semua tingkat sudah lewat | `409` | "Anggaran {tahun} versi {v} sudah disetujui di semua tingkat. Muat ulang halaman." |
| Tutup Sementara diperoleh tanpa tingkat N | Tidak ada jalan pintas; `close` dari `Open` tetap ditolak (lama) | `409` | Pesan lama "masih terbuka dan tidak dapat ditutup langsung …" |
| Lanjut dari tingkat terakhir sesudah Tolak atau Tarik | Putaran berakhir | — | Tidak ada jalannya; Ajukan ulang membuka putaran baru dari tingkat 1 |

### 10.4 Invariant

1. Per anggaran/periode per putaran: paling banyak satu persetujuan per tingkat, dan satu orang paling banyak satu
   persetujuan (index unik bersaring + kunci yang ada untuk anggaran, kunci per periode baru untuk penutupan).
2. N dibekukan pada baris putaran; perubahan pengaturan tidak mengubah putaran berjalan (`ACC-DEC-303` butir 4).
3. `Approved` (anggaran) dan `SoftClosed` (dari pengajuan) hanya tercapai sesudah tepat N persetujuan pada putaran
   berjalan, masing-masing dari orang berbeda dan bukan pengaju.
4. Versi Disetujui lama hanya menjadi `Superseded` pada persetujuan tingkat terakhir versi baru; selama versi baru
   menunggu di tingkat mana pun, versi lama tetap berlaku.
5. Anggaran/periode tanpa putaran (`…Round = 0`, sudah menunggu saat rilis) = 1 tingkat; tidak pernah dinilai ulang.
6. Penghalang penutupan dinilai saat Ajukan saja (`ACC-DEC-305` butir 7).
7. Pengaturan (`AccApprovalLevelSetting`) tidak punya status alur; perubahannya berlaku untuk pengajuan berikutnya saja.
