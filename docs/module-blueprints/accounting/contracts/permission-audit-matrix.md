# Accounting — Permission dan Audit Matrix

| Field | Value |
|---|---|
| `contract_version` | `ACC-PERMISSION-0.3` |
| Status | `draft` — approval adalah tindakan manusia |
| Owner | Rizki (Product/Domain Owner), owner keamanan platform |
| `approved_by` / `approved_at` | Belum ada |
| `input_revision` | `00-interview-decisions.md@3`, `02-backend-architecture.md@3` |
| Traceability | `ACC-DEC-015`, `ACC-DEC-016`, `ACC-DEC-026`, `ACC-DEC-027`, `ACC-DEC-031`, `ACC-DEC-032`, `ACC-DEC-033`, **`ACC-DEC-041`**, disempurnakan **`ACC-DEC-043`** |
| Dampak kompatibilitas | Menambah nilai `Resource` baru; tidak mengubah mekanisme hak akses yang ada |

Nilai `[AccessPermission(...)]` di bawah ditulis **apa adanya** agar implementer menyalin, bukan
menerjemahkan. Mekanisme hak akses memakai `[AccessController]`, `[AccessAction]`,
`[AccessPermission("Resource", "Action")]`, dan `AccessTypes` yang sudah ada di repository —
Accounting **tidak** membuat sistem hak akses tandingan.

## 1. Enam peran

`ACC-DEC-031`. Nama peran final mengikuti pendaftaran pada mekanisme hak akses yang berlaku.

| Peran | Tugas utamanya | Siapa orangnya |
|---|---|---|
| Accounting Viewer | Melihat jurnal dan laporan, tidak mengubah apa pun | Manajemen, unit terkait |
| Accounting Staff | Membuat dan mengajukan jurnal | Staf akuntansi |
| Accounting Approver | Menyetujui atau menolak jurnal | Supervisor akuntansi |
| Accounting Manager | Mengesahkan jurnal, membalik, menutup dan membuka periode | Kepala bagian akuntansi |
| Auditor | Membaca seluruh riwayat dan jejak audit, tanpa hak mengubah | Auditor internal dan eksternal |
| Accounting Administrator | Mengatur daftar akun, jenis jurnal, dan membangkitkan periode | Admin sistem akuntansi |

## 2. Matriks peran terhadap tindakan

Tanda centang berarti peran itu memiliki hak tersebut.

| Tindakan | String permission | Viewer | Staff | Approver | Manager | Auditor | Administrator |
|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Lihat daftar akun | `[AccessPermission("ChartOfAccount", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Tambah akun | `[AccessPermission("ChartOfAccount", "Create")]` | | | | | | ✓ |
| Ubah akun | `[AccessPermission("ChartOfAccount", "Update")]` | | | | | | ✓ |
| Lihat jenis jurnal | `[AccessPermission("JournalType", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Tambah jenis jurnal | `[AccessPermission("JournalType", "Create")]` | | | | | | ✓ |
| Ubah jenis jurnal | `[AccessPermission("JournalType", "Update")]` | | | | | | ✓ |
| Lihat jurnal | `[AccessPermission("Journal", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Buat jurnal | `[AccessPermission("Journal", "Create")]` | | ✓ | | ✓ | | |
| Ubah jurnal draft | `[AccessPermission("Journal", "Update")]` | | ✓ | | ✓ | | |
| Hapus jurnal draft | `[AccessPermission("Journal", "Delete")]` | | ✓ | | ✓ | | |
| Ajukan jurnal | `[AccessPermission("Journal", "Submit")]` | | ✓ | | ✓ | | |
| Setujui atau tolak jurnal | `[AccessPermission("Journal", "Approve")]` | | | ✓ | ✓ | | |
| Sahkan jurnal | `[AccessPermission("Journal", "Post")]` | | | | ✓ | | |
| Balik jurnal | `[AccessPermission("Journal", "Reverse")]` | | | | ✓ | | |
| Lihat periode | `[AccessPermission("AccountingPeriod", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Bangkitkan periode setahun | `[AccessPermission("AccountingPeriod", "Create")]` | | | | | | ✓ |
| Tutup periode | `[AccessPermission("AccountingPeriod", "Close")]` | | | | ✓ | | |
| Buka kembali periode | `[AccessPermission("AccountingPeriod", "Reopen")]` | | | | ✓ | | |
| Lihat buku besar dan neraca saldo | `[AccessPermission("GeneralLedger", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

Dua hal yang perlu diperhatikan pada matriks di atas:

1. **Accounting Manager memiliki hak Staff juga.** Ini disengaja agar Manager dapat membuat
   jurnal saat staf berhalangan. Namun `ACC-DEC-016` tetap berlaku penuh: Manager yang membuat
   sebuah jurnal **tidak** boleh menyetujui jurnal itu sendiri, walaupun ia punya hak
   `Journal : Approve`.
2. **Administrator tidak memegang hak transaksi.** Ia mengatur master, bukan mencatat jurnal.
   Pemisahan ini yang biasa diminta auditor.

## 3. Matriks endpoint terhadap permission dan pencatatan

`ACC-DEC-032` membatasi pencatatan pembacaan. Konvensi repository: permintaan `GET` tidak
dicatat logger. Accounting mengikutinya, dengan **dua pengecualian** yang ditandai tebal.

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /chart-of-accounts` | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak |
| `GET /chart-of-accounts/{id}` | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak |
| `GET /chart-of-accounts/tree` | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak |
| `GET /chart-of-accounts/options` | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak |
| `POST /chart-of-accounts` | `ChartOfAccount` | `Create` | `[AccessPermission("ChartOfAccount", "Create")]` | Ya |
| `PUT /chart-of-accounts/{id}` | `ChartOfAccount` | `Update` | `[AccessPermission("ChartOfAccount", "Update")]` | Ya |
| `PATCH /chart-of-accounts/{id}/deactivate` | `ChartOfAccount` | `Update` | `[AccessPermission("ChartOfAccount", "Update")]` | Ya |
| `GET /journal-types` | `JournalType` | `Read` | `[AccessPermission("JournalType", "Read")]` | Tidak |
| `POST /journal-types` | `JournalType` | `Create` | `[AccessPermission("JournalType", "Create")]` | Ya |
| `PUT /journal-types/{id}` | `JournalType` | `Update` | `[AccessPermission("JournalType", "Update")]` | Ya |
| `GET /journals` | `Journal` | `Read` | `[AccessPermission("Journal", "Read")]` | Tidak |
| `GET /journals/{id}` | `Journal` | `Read` | `[AccessPermission("Journal", "Read")]` | Tidak |
| `POST /journals` | `Journal` | `Create` | `[AccessPermission("Journal", "Create")]` | Ya |
| `PUT /journals/{id}` | `Journal` | `Update` | `[AccessPermission("Journal", "Update")]` | Ya |
| `DELETE /journals/{id}` | `Journal` | `Delete` | `[AccessPermission("Journal", "Delete")]` | Ya |
| `POST /journals/{id}/submit` | `Journal` | `Submit` | `[AccessPermission("Journal", "Submit")]` | Ya |
| `POST /journals/{id}/approve` | `Journal` | `Approve` | `[AccessPermission("Journal", "Approve")]` | Ya |
| `POST /journals/{id}/reject` | `Journal` | `Approve` | `[AccessPermission("Journal", "Approve")]` | Ya |
| `POST /journals/{id}/post` | `Journal` | `Post` | `[AccessPermission("Journal", "Post")]` | Ya |
| `POST /journals/{id}/reverse` | `Journal` | `Reverse` | `[AccessPermission("Journal", "Reverse")]` | Ya |
| `GET /periods` | `AccountingPeriod` | `Read` | `[AccessPermission("AccountingPeriod", "Read")]` | Tidak |
| `GET /periods/current` | `AccountingPeriod` | `Read` | `[AccessPermission("AccountingPeriod", "Read")]` | Tidak |
| `POST /periods/generate` | `AccountingPeriod` | `Create` | `[AccessPermission("AccountingPeriod", "Create")]` | Ya |
| `POST /periods/{id}/close` | `AccountingPeriod` | `Close` | `[AccessPermission("AccountingPeriod", "Close")]` | Ya |
| `POST /periods/{id}/reopen` | `AccountingPeriod` | `Reopen` | `[AccessPermission("AccountingPeriod", "Reopen")]` | Ya |
| `GET /general-ledger/movements` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | Tidak |
| **`GET /general-ledger/trial-balance`** | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** |
| `GET /general-ledger/account-balance/{accountId}` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | Tidak |

### Kenapa hanya neraca saldo yang pembacaannya dicatat

`ACC-DEC-032` memilih mencatat pembacaan **laporan keuangan** dan **riwayat pemetaan posting**.
Pada MVP, satu-satunya laporan keuangan yang ada adalah Neraca Saldo (`ACC-DEC-030`), dan
pemetaan posting belum dibangun karena ada di Phase 2. Karena itu hanya satu endpoint yang
dicatat pembacaannya.

Alasan tidak mencatat semuanya: satu pengguna dapat membuka Buku Besar 200 kali sehari saat
menelusuri selisih. Mencatat semuanya akan menghasilkan 200 baris yang tidak berguna dan justru
menyulitkan penelusuran saat benar-benar dibutuhkan.

**Saat Phase 2 berjalan**, endpoint pembacaan riwayat pemetaan posting wajib ditambahkan ke
daftar yang dicatat, dan Laba Rugi serta Neraca menyusul begitu keduanya dibangun.

## 4. Isi catatan logger

| Yang dicatat | Yang **TIDAK** boleh dicatat |
|---|---|
| `EntityId`, nama controller, nama action, hasil (berhasil atau gagal), pengguna, waktu | Nilai `TotalDebit`, `TotalCredit`, `DebitAmount`, `CreditAmount` |
| Perubahan status jurnal, misalnya dari `Approved` ke `Posted` | Isi `Description` jurnal maupun baris jurnal |
| Alasan penutupan dan pembukaan kembali periode | — |

Kolom bertanda **Sensitif** pada [../erd/data-dictionary.md](../erd/data-dictionary.md) tidak
boleh masuk payload log. Untuk Accounting, yang sensitif adalah **rahasia bisnis** berupa nilai
uang dan keterangan jurnal — bukan data pribadi, karena MVP tidak menyimpan satu pun kolom
pasien maupun pegawai.

## 5. Aturan hak akses yang tidak dapat diwakili matriks

Tiga aturan berikut bergantung pada **data**, bukan hanya pada peran, sehingga wajib ditegakkan
di dalam service.

| Aturan | Keputusan asal | Tempat penegakan |
|---|---|---|
| Penyetuju tidak boleh sama dengan pembuat jurnal | `ACC-DEC-016` | `AccJournalService`, membandingkan pengguna yang sedang masuk dengan `CreateBy` jurnal |
| ~~Pengguna hanya boleh menyentuh badan hukum yang menjadi haknya~~ **`DEFERRED`** | `ACC-DEC-037`, ditunda oleh **`ACC-DEC-041`** | **Belum ditegakkan.** Digantikan sementara oleh penjaga jumlah badan hukum — lihat blok di bawah |
| Saldo awal disahkan Manager dengan persetujuan pimpinan keuangan | `ACC-DEC-033` | Jenis jurnal `SA` menuntut persetujuan, dan `Journal : Post` hanya dimiliki Manager |

### Aturan kedua ditunda `ACC-DEC-041` — dan apa penggantinya

Versi `0.1` menyatakan: *"penyaringan badan hukum bukan urusan tampilan; backend wajib menolak
permintaan atas badan hukum yang bukan hak pengguna."* Kalimat itu **masih benar sebagai target**,
tetapi **tidak dapat dipenuhi** — `BE-ACC-002` membuktikan mekanismenya tidak ada di platform, dan
`ACC-DEP-008` tidak akan dikerjakan dalam waktu dekat.

Diverifikasi 2 September 2026: **17** controller menerima `LegalEntityId` dari `[FromQuery]`,
**0** klaim badan hukum di JWT, **0** `HasQueryFilter` di seluruh repository. `LegalEntityId`
selalu datang dari pengirim permintaan, tidak pernah dari identitas.

Karena itu `ACC-DEC-041` menurunkan MVP menjadi **satu badan hukum**, dan aturan ini ditunda
sampai `ACC-DEP-008` selesai. **Penggantinya wajib ada, bukan opsional:**

> **Penjaga badan hukum utama** (`ACC-DEC-043`). Accounting berjalan di atas badan hukum bertanda
> `IsDefault`. Bila badan hukum utama yang aktif **bukan tepat satu** — nol maupun lebih dari
> satu — endpoint Accounting menolak `409` dan menyebutkan sebabnya.

Penjaga ini **bukan** sistem hak akses tandingan — ia tidak menentukan siapa berhak atas apa,
hanya menolak berjalan pada keadaan yang belum dapat dijaga. Ditempatkan di `BE-ACC-007` sebagai
acceptance tersendiri.

**Yang TIDAK ditunda:** pemisahan data tetap berlaku penuh. Kode akun tetap unik per badan hukum,
dan satu jurnal tetap tidak boleh mencampur dua badan hukum (`BE-ACC-010`). `ACC-DEC-037` tidak
dibatalkan.


---

# PHASE 2 (`ACC-PH-006`) — Rencana, belum tersedia

| Field | Nilai |
|---|---|
| `contract_version` | `ACC-PERMISSION-0.5` |
| `last_changed_in` | `ACC-PERMISSION-0.5` — 11 September 2026: (1) baris baru `RecurringJournal : Activate` beserta pembagian perannya; (2) `Period : Read`/`Close`/`Approve` menjadi `AccountingPeriod : ...` — sisa kesalahan yang sudah diperbaiki di `api-contract.md` (`ACC-API-0.9`) tetapi terlewat di sini. Sebelumnya `0.4` — 8 September 2026 |
| Amandemen menunggu ratifikasi | **`ACC-PERMISSION-0.6` (usulan) — 11 September 2026.** Baris baru `AccountingReconciliation : Read` untuk grup Reconciliation (`ACC-API-0.11`), beserta usulan pembagian perannya, dan satu pertanyaan terbuka: apakah pembacaan saldo rekonsiliasi dicatat `LoggerService`. **Status `approved` di bawah belum diubah** — menunggu ratifikasi Rizki |
| Status | **`approved`** |
| Penyesuaian atas keputusan owner | **`ACC-PERMISSION-0.7` — approved Rizki, 24 September 2026 (`GATE-DESAIN-0924`).** Menuliskan `ACC-DEC-088`: `AccountingEvent : Receive` **dicabut dari kolom Administrator** dan hanya diberikan kepada penugasan Departemen + Jabatan khusus akun layanan Finance. Dasarnya keputusan owner yang sudah `approved`; tidak menunggu ratifikasi `0.6` |
| `approved_by` / `approved_at` | Rizki / 11 September 2026 (ratifikasi `ACC-PERMISSION-0.5`); sebelumnya Rizki / 8 September 2026 (`ACC-PERMISSION-0.4`) |
| Traceability | `ACC-DEC-055` peran ketujuh, `ACC-DEC-044` sampai `ACC-DEC-057` |

## Peran ketujuh: `Accounting Director`

`ACC-DEC-031` mengunci enam peran. `ACC-DEC-055` menambah **satu**, dan hanya satu:

| Peran | Kegunaan | Biasanya siapa |
|---|---|---|
| `Accounting Director` | **Menyetujui penutupan periode.** Tidak punya hak lain | Pimpinan keuangan |

Peran ini sengaja dibuat sesempit mungkin — satu hak akses saja — supaya tidak berkembang menjadi
peran serba bisa kedua di samping Manager.

## Matriks hak akses Phase 2

| Tindakan | String permission | Viewer | Staff | Approver | Manager | Director | Auditor | Administrator |
|---|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Melihat kotak masuk kejadian | `AccountingEvent : Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Menerima kejadian dari Finance | `AccountingEvent : Receive` | | | | | | | ~~✓~~ *(dicabut, `0.7`)* |
| Coba ulang kejadian gagal | `AccountingEvent : Retry` | | | | ✓ | | | ✓ |
| Menandai kejadian diabaikan | `AccountingEvent : Ignore` | | | | ✓ | | | |
| Melihat jenis kejadian | `EventType : Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Menambah jenis kejadian | `EventType : Create` | | | | ✓ | | | ✓ |
| Mengubah jenis kejadian | `EventType : Update` | | | | ✓ | | | ✓ |
| Melihat aturan posting | `PostingRule : Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Menambah aturan posting | `PostingRule : Create` | | | | ✓ | | | ✓ |
| Mengubah aturan posting | `PostingRule : Update` | | | | ✓ | | | ✓ |
| Melihat template jurnal berulang | `RecurringJournal : Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Menambah template | `RecurringJournal : Create` | | ✓ | | ✓ | | | ✓ |
| Mengubah template | `RecurringJournal : Update` | | | | ✓ | | | ✓ |
| **Mengaktifkan atau menonaktifkan template** | **`RecurringJournal : Activate`** | | | | ✓ | | | ✓ |
| Menerbitkan jurnal berulang manual | `RecurringJournal : Generate` | | | | ✓ | | | ✓ |
| Melihat daftar penghalang penutupan | `AccountingPeriod : Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Mengajukan penutupan periode | `AccountingPeriod : Close` | | | | ✓ | | | |
| **Menyetujui atau menolak penutupan** | `AccountingPeriod : Approve` | | | | | **✓** | | |
| Melihat pratinjau tutup tahun | `YearEndClosing : Read` | | | | ✓ | ✓ | ✓ | |
| Menyusun jurnal penutup tahun | `YearEndClosing : Generate` | | | | ✓ | | | |
| Melihat pengaturan akuntansi | `AccountingConfiguration : Read` | | | | ✓ | ✓ | ✓ | ✓ |
| Mengubah pengaturan akuntansi | `AccountingConfiguration : Update` | | | | ✓ | | | ✓ |
| **Melihat saldo rekonsiliasi control account** *(usulan `0.6`)* | **`AccountingReconciliation : Read`** | | | | ✓ | ✓ | ✓ | ✓ |

**Baris yang perlu diperhatikan:**

1. `AccountingEvent : Receive` **tidak dimiliki satu pun dari tujuh peran manusia** — termasuk
   Administrator sejak `ACC-PERMISSION-0.7` (`ACC-DEC-088`). Hak ini hanya diberikan kepada
   **penugasan Departemen + Jabatan khusus akun layanan Finance** (misalnya Departemen "Integrasi
   Sistem", Jabatan "Akun Layanan Finance"), dan penugasan itu tidak diberi hak lain apa pun.
   Alasannya: memberikan `Receive` kepada manusia membuka jalur penyisipan jurnal yang tidak
   dimaksudkan, dan Administrator adalah manusia. Syarat lain dari `ACC-DEC-088`: akun itu bukan
   SuperAdmin, dan berhak atas badan hukum yang dikirimi kejadian. **Tanpa penugasan organisasi,
   setiap kiriman Finance pasti `403`**, karena `SysAccessPolicy` memberikan hak per Departemen +
   Jabatan. Mekanisme login akun layanan belum diputuskan (Platform + Yasmin + Rizki).
2. `AccountingPeriod : Approve` **hanya dimiliki `Accounting Director`** — tidak juga Administrator.
   Menyetujui penutupan buku adalah pernyataan keuangan, bukan tindakan teknis.
3. `RecurringJournal : Activate` **terpisah dari `Update`.** Template aktif mulai menulis ke buku
   besar pada siklus penjadwal berikutnya, sedangkan menyunting template tidak aktif belum
   berakibat apa pun. Hak ini harus dicentang tersendiri di layar Akses Role; peran yang hanya
   punya `Update` mendapat `403` saat menekan Aktifkan. Pembagian peran di atas — Manager dan
   Administrator, sama dengan `Update` dan `Generate` — **diratifikasi bersama
   `ACC-PERMISSION-0.5`**, Rizki, 11 September 2026.
4. `AccountingReconciliation : Read` — **usulan `ACC-PERMISSION-0.6`.** Nama resource mengikuti
   `ControllerName = "AccountingReconciliation"` pada `ReconciliationController`, bukan
   `Reconciliation`. Pembagian peran di atas meniru `AccountingConfiguration : Read` — Manager,
   Director, Auditor, dan Administrator — dan **menunggu konfirmasi owner**. Per 11 September 2026
   hak ini punya **nol pemberian** di `SysAccessPolicy`, sehingga hanya SuperAdmin yang dapat
   membuka layarnya sebelum hak itu dicentang di layar Akses Role.
   **28 September 2026 (`GATE-DESAIN-0928`):** endpoint baru `GET /reconciliation/subledger-comparison`
   (`BE-ACC-P2-014`) memakai hak yang **sama**, `AccountingReconciliation : Read` — nol resource dan
   nol action baru. Tidak ada hak untuk mengecualikan penghalang rekonsiliasi (`ACC-DEC-113`).

### Nama resource penutupan periode adalah `AccountingPeriod`

Tiga baris penutupan periode di atas sebelumnya menulis `Period`. Argumen pertama
`[AccessPermission]` wajib sama dengan `ControllerName`, dan `ControllerName`-nya
`"AccountingPeriod"`. Nama `Period` menghasilkan `403` permanen yang tidak dapat diperbaiki dari
layar Akses Role, karena hak yang dicari tidak pernah ada untuk diberikan.

## Pencatatan jejak audit Phase 2

| Tindakan | Dicatat `LoggerService`? | Isi catatan |
|---|:---:|---|
| Kejadian diterima | **Ya** | `EntityId`, controller, action, status. **Tanpa nilai uang** |
| Kejadian gagal setelah 3 percobaan | **Ya** | `EntityId`, pesan kegagalan teknis |
| Kejadian ditandai diabaikan | **Ya** | `EntityId`, pelaku, alasan |
| Aturan posting dibuat atau diubah | **Ya** | `EntityId`, controller, action |
| Template jurnal berulang diubah | **Ya** | `EntityId`, controller, action |
| Penutupan periode diajukan, disetujui, ditolak | **Ya** | `EntityId`, pelaku, tindakan |
| Jurnal penutup tahun disusun | **Ya** | `EntityId`, pelaku |
| Membaca daftar kejadian | **Tidak** | Pembacaan sehari-hari tidak dicatat (`ACC-DEC-032`) |
| Membaca pratinjau tutup tahun | **Ya** | Termasuk pembacaan laporan keuangan pada `ACC-DEC-032` |
| Membaca saldo rekonsiliasi control account *(usulan `0.6`)* — `gl-balances`, dan `subledger-comparison` *(`ACC-API-0.13`)* | **Tidak** — **`ACC-DEC-115`**, 28 September 2026 | Layar penelusuran sejenis Buku Besar; tindakan penutupannya yang dicatat. Menutup butir terbuka usulan `0.6` |

**Nilai uang dan keterangan jurnal tetap tidak boleh masuk catatan `LoggerService`.** Aturan
`02-backend-architecture.md` bagian 11 berlaku penuh di Phase 2.


---

## `ACC-PERMISSION-0.8` — buku besar, laba rugi, dan neraca *(**`approved`** Rizki 24 November 2026, `GATE-DESAIN-1124`)*

Dasar: `ACC-DEC-150`, `155`; kontrak `ACC-API-0.17`. **Nol Resource baru, nol Action baru**, nol
pemberian hak baru di Akses Role.

### Hak akses per endpoint

| Endpoint | Resource | Action | Atribut | Pembacaan dicatat? |
|---|---|---|---|---|
| `GET /general-ledger/movements` *(diperluas)* | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | Tidak |
| `GET /general-ledger/movements/summary` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | Tidak |
| `GET /general-ledger/movements/export` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — unduhan |
| `GET /general-ledger/trial-balance/export` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — unduhan |
| `GET /general-ledger/income-statement` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `ACC-DEC-032` |
| `GET /general-ledger/income-statement/export` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — unduhan |
| `GET /general-ledger/balance-sheet` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `ACC-DEC-032` |
| `GET /general-ledger/balance-sheet/export` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — unduhan |

Kedelapan endpoint berada di `GeneralLedgerController` yang sudah ada, di bawah atribut kelas
`[AccessController(moduleCode: "ACCOUNTING_GENERAL_LEDGER", ...)]`. Tidak ada controller baru, sehingga
Akses Role tetap menampilkan satu modul akses, bukan dua. Setiap action baru diberi
`[AccessAction("Read", "Read General Ledger", ...)]` dengan keterangan masing-masing, mengikuti pola
tiga action yang ada.

Peran yang memegang `GeneralLedger : Read` tidak berubah: keenam peran Phase 1 dan `Accounting
Director` sesuai matriks bagian 2 dan Phase 2.

### Isi catatan

| Aksi logger | Kapan | Muatan | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.IncomeStatement` | Laba rugi dibuka | `LegalEntityId`, `PeriodCode`, `CostCenterId`, `IncludeZeroAccounts`, `StatusCode`, jumlah baris | Seluruh nominal, nama akun |
| `FinancialStatement.BalanceSheet` | Neraca dibuka | `LegalEntityId`, `PeriodCode`, `IncludeZeroAccounts`, `StatusCode`, jumlah baris, `IsBalanced` | Seluruh nominal, termasuk `Difference` |
| `GeneralLedger.Export` | Salah satu dari empat CSV diunduh | Jenis laporan, `LegalEntityId`, `PeriodCode` atau `DateFrom`/`DateTo`, `AccountId`, `CostCenterId`, jumlah baris | Seluruh nominal, keterangan baris, isi berkas |

Pelaku dibaca `LoggerService` dari klaim permintaan, seperti log neraca saldo yang ada. Permintaan
yang gagal dicatat `WarningAsync` dengan muatan yang sama.

### Aturan yang tidak dapat diwakili matriks

1. Tombol **Unduh CSV** dan **Cetak** hanya tampil bagi pemegang `GeneralLedger : Read`, tetapi
   penolakan sesungguhnya di backend: memanggil alamat unduhan langsung tanpa hak → `403`.
2. Kolom **Asal** buku besar hanya menyebut modul dan nomor transaksi sumber, **tidak pernah**
   pengenal pasien (`ACC-DEC-056`).
3. Tautan Asal ke Kotak Masuk Kejadian tunduk pada hak `AccountingEvent : Read` di layar itu sendiri;
   pengguna tanpa hak itu tetap melihat label Asal, tetapi membuka tautannya ditolak layar tujuan.

---

## `ACC-PERMISSION-0.9` — Master COA: kode otomatis dan klasifikasi *(**`approved`** Rizki 25 November 2026, `GATE-DESAIN-1125`)*

Dasar: `ACC-DEC-169`, `173` butir 4; kontrak `ACC-API-0.18`. **Nol Resource baru, nol Action baru**,
nol pemberian hak baru di Akses Role. Action baru berada di `ChartOfAccountController` yang
sudah ada, di bawah `[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", ...)]`, dan diberi
`[AccessAction(...)]` dengan Action yang sudah dipakai controller itu.

### Hak akses per endpoint

| Endpoint | Resource | Action | Atribut | Tindakan dicatat? |
|---|---|---|---|---|
| `GET /chart-of-accounts` *(diperluas)* | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak (lama) |
| `GET /chart-of-accounts/{id}` *(diperluas)* | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak (lama) |
| `GET /chart-of-accounts/tree` *(diperluas)* | `ChartOfAccount` | `Read` | `[AccessPermission("ChartOfAccount", "Read")]` | Tidak (lama) |
| `GET /chart-of-accounts/next-code` *(baru)* | `ChartOfAccount` | `Create` | `[AccessPermission("ChartOfAccount", "Create")]` + `[AccessAction("Create", "Create Chart of Account", Description = "Melihat usulan kode akun baru", AccessType = AccessTypes.Create, SortOrder = 2)]` | Tidak — pratinjau, tidak menulis |
| `POST /chart-of-accounts` *(diperluas)* | `ChartOfAccount` | `Create` | `[AccessPermission("ChartOfAccount", "Create")]` | Ya — `ChartOfAccount.Create` (lama) |
| `PUT /chart-of-accounts/{id}` *(diperluas)* | `ChartOfAccount` | `Update` | `[AccessPermission("ChartOfAccount", "Update")]` (lama) | Ya — `ChartOfAccount.Update` (lama), + `ChartOfAccount.Classification` (**baru**) bila nilai klasifikasi berubah |
| `GET /general-ledger/balance-sheet` *(diperluas)* | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | Ya — `FinancialStatement.BalanceSheet` (lama), + `UnclassifiedAccountCount` |

**Mengapa pratinjau kode memakai `Create`, bukan `Read`.** Pratinjau hanya berguna bagi yang boleh
menambah akun; memberinya ke `Read` membuat setiap peran pembaca dapat memetakan nomor yang akan
terbit tanpa alasan. Peran yang memegangnya tidak berubah: Accounting Administrator (matriks
bagian 2).

**Peran yang mengubah klasifikasi** = pemegang `ChartOfAccount : Update`, yaitu Accounting
Administrator (matriks bagian 2). Bila pemilik proses akuntansi bukan Administrator, pemberian haknya
adalah langkah operasional di Akses Role, bukan perubahan kontrak.

### Isi catatan

| Aksi logger | Kapan | Muatan | Dilarang masuk |
|---|---|---|---|
| `ChartOfAccount.Classification` | `PUT` atau `POST` yang mengubah nilai klasifikasi milik akun, berhasil atau ditolak | `AccountId`, `AccountCode`, `Before { ReportClassification, CurrentAssetCategory }`, `After { ReportClassification, CurrentAssetCategory }`, `StatusCode` | — |
| `FinancialStatement.BalanceSheet` (lama) | Neraca dibuka | Muatan lama + `UnclassifiedAccountCount` | Seluruh nominal; daftar akun belum lengkap tidak dicatat, cukup jumlahnya |

Pelaku dan waktu dibaca `LoggerService` dari klaim permintaan. Permintaan yang ditolak dicatat
`WarningAsync` dengan muatan yang sama; `Before` diisi dari nilai tersimpan, `After` dari request.

### Aturan yang tidak dapat diwakili matriks

1. Isian klasifikasi berada di form Tambah Akun dan Perbarui Akun, yang memang hanya terbuka bagi
   pemegang `ChartOfAccount : Create` / `Update` (lama); penolakan sesungguhnya di backend.
2. Layar Tambah Akun memanggil pratinjau kode; pengguna tanpa `ChartOfAccount : Create` memang tidak
   dapat membuka layar itu (lama), sehingga pratinjau tidak perlu jalan cadangan.
3. Tautan "Lengkapi di Bagan Akun" pada peringatan neraca tunduk pada `ChartOfAccount : Read` di layar
   tujuan; pemegang `GeneralLedger : Read` tanpa hak itu tetap melihat peringatannya.


---

## `ACC-PERMISSION-0.10` — rasio keuangan *(**`approved`** Rizki 26 November 2026, `GATE-DESAIN-1126`)*

Dasar: `ACC-DEC-182`, `183`; kontrak `ACC-API-0.19`. **Nol Resource baru, nol Action baru**, nol
pemberian hak baru di Akses Role.

### Hak akses per endpoint

| Endpoint | Resource | Action | Atribut | Pembacaan dicatat? |
|---|---|---|---|---|
| `GET /general-ledger/financial-ratios` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `FinancialStatement.Ratio` |
| `GET /general-ledger/financial-ratios/export` | `GeneralLedger` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `GeneralLedger.Export` |

Keduanya di `GeneralLedgerController` yang ada, dengan
`[AccessAction("Read", "Read General Ledger", Description = "...", AccessType = AccessTypes.Read, SortOrder = 1)]`
mengikuti pola action laporan yang ada. Akses Role tetap menampilkan satu modul akses
`ACCOUNTING_GENERAL_LEDGER`.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.Ratio` | Rasio dibuka | Periode, jumlah rasio per status kolom kini | Seluruh nominal, hasil rasio, nama akun |
| `GeneralLedger.Export` | CSV rasio diunduh | Jenis laporan `RasioKeuangan`, periode, jumlah baris | Seluruh nominal dan isi berkas |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Permintaan gagal
dicatat `WarningAsync`.

### Aturan yang tidak dapat diwakili matriks

1. Tombol Unduh CSV dan Cetak hanya tampil bagi pemegang `GeneralLedger : Read`; penolakan
   sesungguhnya di backend (`403`).
2. Tautan **Lengkapi di Bagan Akun** tunduk pada `ChartOfAccount : Read` di layar tujuan.


---

## `ACC-PERMISSION-0.11` — anggaran Accounting *(**`approved`** Rizki 1 Desember 2026, `GATE-DESAIN-1201`)*

Dasar: `ACC-DEC-190`, `193`, `196`; kontrak `ACC-API-0.20`. **Satu Resource baru `Budget`** di modul akses baru
`ACCOUNTING_BUDGET`; muncul di Akses Role dari `[AccessController]`. Belum ada peran yang memegangnya sampai
admin mencentang.

### Hak akses per endpoint

| Endpoint | Resource | Action (`[AccessAction]` arg 1) | `AccessType` | Atribut |
|---|---|---|---|---|
| `GET /budgets`, `GET /budgets/{id}`, `GET /budgets/{id}/lines/export` | `Budget` | `Read` | `Read` | `[AccessPermission("Budget", "Read")]` |
| `POST /budgets`, `POST /budgets/{id}/revise` | `Budget` | `Create` | `Create` | `[AccessPermission("Budget", "Create")]` |
| `PUT /budgets/{id}`, `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import`, `POST /budgets/{id}/submit`, `POST /budgets/{id}/withdraw` | `Budget` | `Update` | `Update` | `[AccessPermission("Budget", "Update")]` |
| `POST /budgets/{id}/approve`, `POST /budgets/{id}/reject` | `Budget` | `Approve` | `Update` | `[AccessPermission("Budget", "Approve")]` |
| `DELETE /budgets/{id}` | `Budget` | `Delete` | `Delete` | `[AccessPermission("Budget", "Delete")]` |

Kewenangan yang melekat pada data — pengaju tidak boleh menyetujui versinya sendiri, hanya pengaju yang
boleh menarik — diperiksa service, bukan lewat nama peran.

### Isi catatan

| Aksi logger | Kapan | Isi (teks pesan) | Dilarang masuk |
|---|---|---|---|
| `Budget.Create`, `Budget.Revise`, `Budget.Update`, `Budget.Lines`, `Budget.Submit`, `Budget.Withdraw`, `Budget.Approve`, `Budget.Reject`, `Budget.Delete` | Setiap aksi tulis | Tahun, nomor versi, status, jumlah baris, sumber (layar/CSV), alasan tolak | Seluruh nominal |

Membaca dan mengunduh anggaran tidak dicatat. Penolakan dicatat `WarningAsync`.

---

## `ACC-PERMISSION-0.12` — target pendapatan *(**`approved`** Rizki 2 Desember 2026, `GATE-DESAIN-1202`)*

Dasar: `ACC-DEC-206`, `208`; kontrak `ACC-API-0.21`. **Nol Resource baru, nol Action baru**, nol pemberian
hak baru di Akses Role. Yang baru hanya **cara**: satu action membutuhkan dua hak yang sudah ada.

### Hak akses per endpoint

| Endpoint | Hak lapis 1 (atribut) | Hak lapis 2 (controller) | Pembacaan dicatat? |
|---|---|---|---|
| `GET /general-ledger/revenue-targets` | `[AccessPermission("GeneralLedger", "Read")]` | `AccessPermissionService.HasAccessAsync(User, "Budget", "Read")` | **Ya** — `FinancialStatement.RevenueTarget` |
| `GET /general-ledger/revenue-targets/export` | Sama | Sama | **Ya** — `GeneralLedger.Export` |

Keduanya di `GeneralLedgerController` yang ada, dengan
`[AccessAction("Read", "Read General Ledger", Description = "...", AccessType = AccessTypes.Read, SortOrder = 1)]`.
Akses Role tetap menampilkan modul akses buku besar dan modul akses anggaran yang ada; tidak ada centang baru.

**Mengapa lapis 2 di controller.** `AccessPermissionAttribute` tidak `AllowMultiple`; pola pemeriksaan hak
kedua lewat `AccessPermissionService` sudah dipakai `BudgetController`. Pesan `403` lapis 2 sama persis
dengan pesan filter supaya pengguna tidak dapat membedakan hak mana yang kurang dari luar.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.RevenueTarget` | Laporan dibuka; gagal validasi; ditolak lapis 2 | Badan hukum, periode, versi target atau "belum ada anggaran disetujui"; pada penolakan, alasannya | Seluruh nominal, capaian, nama akun |
| `GeneralLedger.Export` | CSV diunduh | Jenis laporan target pendapatan, badan hukum, periode, versi target, jumlah baris | Seluruh nominal dan isi berkas |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Permintaan gagal
dicatat `WarningAsync`.

### Aturan yang tidak dapat diwakili matriks

1. Peran penyetuju anggaran yang hanya memegang `Budget` tidak otomatis dapat membuka laporan ini; admin
   perlu mencentang `GeneralLedger : Read` juga. Sebaliknya pemegang laporan keuangan tanpa hak anggaran
   tidak melihat angka anggaran (`ACC-DEC-206`).
2. Seluruh layar Akuntansi juga membutuhkan `LegalEntity : Read` untuk pilihan badan hukum (temuan
   `FE-ACC-FIN-013-03`); berlaku sama untuk layar ini.


## `ACC-PERMISSION-0.13` — Jenis Pajak dan Rekap Akun Pajak *(**`approved`** Rizki 2 Desember 2026, `GATE-DESAIN-1202B`)*

Dasar: `ACC-DEC-216`, `217`; kontrak `ACC-API-0.22`. **Nol Resource baru, nol Action baru**, nol pemberian hak baru
di Akses Role.

### Hak akses per endpoint

| Endpoint | Hak | Dicatat? |
|---|---|---|
| `GET /general-ledger/tax-account-summary` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `FinancialStatement.TaxAccountSummary` |
| `GET /general-ledger/tax-account-summary/export` | Sama | **Ya** — `GeneralLedger.Export` |
| `POST /master-data/chart-of-accounts` membawa `tax` | `ChartOfAccount : Create` (lama) | **Ya** — `ChartOfAccount.Create` (lama) + `ChartOfAccount.TaxType` (baru) bila terisi |
| `PUT /master-data/chart-of-accounts/{id}` membawa `tax` | `ChartOfAccount : Update` (lama) | **Ya** — `ChartOfAccount.Update` (lama) + `ChartOfAccount.TaxType` (baru) bila nilainya berubah |

Kedua endpoint rekap di `GeneralLedgerController` yang ada, dengan
`[AccessAction("Read", "Read General Ledger", Description = "...", AccessType = AccessTypes.Read, SortOrder = 1)]`.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `ChartOfAccount.TaxType` | Jenis Pajak diisi, diubah, dikosongkan, atau penolakannya | Kode akun, jenis pajak lama → baru ("kosong" bila tidak ada) | Saldo (lewat `TanpaNominal`) |
| `FinancialStatement.TaxAccountSummary` | Rekap dibuka; gagal validasi | Badan hukum, periode, jumlah akun dan kelompok; pada penolakan, pesan galatnya | Seluruh nominal, nama akun |
| `GeneralLedger.Export` | CSV rekap diunduh | Jenis laporan rekap akun pajak, badan hukum, periode, jumlah baris | Seluruh nominal dan isi berkas |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Permintaan gagal dicatat
`WarningAsync`. Pelaku dan waktu dibaca `LoggerService` dari klaim permintaan.

### Aturan yang tidak dapat diwakili matriks

1. Siapa pun yang boleh mengubah akun (`ChartOfAccount : Update`) boleh mengubah Jenis Pajak; tidak ada hak khusus
   PIC Pajak (`ACC-DEC-216`, opsi izin khusus ditolak). Bila kelak dibutuhkan, itu Resource baru dan keputusan baru.
2. Rekap tidak membuka data baru: angka yang sama sudah terbaca lewat Buku Besar dan Neraca oleh pemegang
   `GeneralLedger : Read`.
3. Seluruh layar Akuntansi juga membutuhkan `LegalEntity : Read` untuk pilihan badan hukum (temuan
   `FE-ACC-FIN-013-03`); berlaku sama untuk layar ini.

## `ACC-PERMISSION-0.14` — Kunci/Buka Grup COA per Periode *(**`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203`)*

Dasar: `ACC-DEC-233`, `235` butir 8; kontrak `ACC-API-0.23`; `02-backend-architecture.md` bagian 31.9–31.10.
**Nol Resource dan nol Action baru**: kelima endpoint memakai hak Resource `AccountingPeriod` yang sudah ada.

### Hak akses per endpoint

| Endpoint | Hak | Dicatat? |
|---|---|---|
| `GET /periods/{id}/account-group-locks` | `[AccessPermission("AccountingPeriod", "Read")]` | Tidak (pola GET periode) |
| `GET /periods/{id}/account-group-locks/history` | `[AccessPermission("AccountingPeriod", "Read")]` | Tidak |
| `GET /periods/{id}/account-group-locks/{accountId}/pending-journals` | `[AccessPermission("AccountingPeriod", "Read")]` | Tidak |
| `POST /periods/{id}/account-group-locks` | `[AccessPermission("AccountingPeriod", "Close")]` | **Ya** — `AccountingPeriod.LockAccountGroup` |
| `POST /periods/{id}/account-group-locks/{accountId}/unlock` | `[AccessPermission("AccountingPeriod", "Reopen")]` | **Ya** — `AccountingPeriod.UnlockAccountGroup` |
| `POST /journals/{id}/submit`, `/post`, `/reverse` (lama) | Hak lama tidak berubah | Ya — log lama; penolakan syarat 10 masuk `WarningAsync` yang ada |
| `PUT /master-data/chart-of-accounts/{id}` (lama) | `ChartOfAccount : Update` tidak berubah | Ya — `ChartOfAccount.Update` lama; penolakan pindah induk masuk `WarningAsync` yang ada |

`[AccessAction]` memakai nama, label, `AccessType`, dan `SortOrder` yang **persis** sama dengan aksi lama di
`AccountingPeriodController` (`Read` / `Close` / `Reopen`), hanya `Description`-nya baru, sehingga matriks Akses Role
tidak bertambah butir.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `AccountingPeriod.LockAccountGroup` | Kunci berhasil (`InfoAsync`) atau ditolak (`WarningAsync`) | Kode dan nama grup, nama periode, catatan; pada penolakan, pesan galatnya | — |
| `AccountingPeriod.UnlockAccountGroup` | Buka berhasil atau ditolak | Kode dan nama grup, nama periode, alasan, leluhur yang masih mengunci; pada penolakan, pesan galatnya | — |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Pelaku dan waktu dibaca
`LoggerService` dari klaim permintaan. Data bisnis riwayat disimpan terpisah di `AccAccountGroupLockHistory`
(siapa, kapan, tindakan, catatan/alasan) dan tidak pernah diubah atau dihapus.

### Aturan yang tidak dapat diwakili matriks

1. Pemegang `Close` dapat mengunci tetapi tidak dapat membuka tanpa `Reopen`; keduanya biasanya dipegang Accounting
   Manager (`ACC-DEC-026`). Pembuka tidak harus orang yang mengunci, dan tidak ada persetujuan orang kedua
   (`ACC-DEC-233` butir 4).
2. Kunci grup tidak memberi hak baru pada jurnal: menolak saja. Pemegang `Journal : Post` tetap tidak dapat
   mengesahkan jurnal ke grup terkunci sampai pemegang `AccountingPeriod : Reopen` membukanya.
3. Layar membaca hak lewat `usePermission` (pola layar Periode Akuntansi); penolakan sesungguhnya tetap `403` dari
   backend.
4. Seluruh layar Akuntansi juga membutuhkan `LegalEntity : Read` untuk pilihan badan hukum (temuan
   `FE-ACC-FIN-013-03`); berlaku sama untuk layar ini.

## `ACC-PERMISSION-0.15` — Pusat Biaya/Pusat Laba dan Alokasi Biaya *(**`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203B`)*

Dasar: `ACC-DEC-249`, `252` butir 3, `255` butir 14–15; kontrak `ACC-API-0.24`; `02-backend-architecture.md` bagian
32.16–32.17. **Satu Resource baru `CostAllocation`** di modul akses baru `ACCOUNTING_COST_ALLOCATION`, dengan tiga
aksi: `Read`, `Update`, `Generate`. Muncul di Akses Role dari `[AccessController]`; belum ada peran yang
memegangnya sampai admin mencentang. Laporan per unit memakai `GeneralLedger : Read` yang ada.

### Hak akses per endpoint

| Endpoint | Resource | Action (`[AccessAction]` arg 1) | `AccessType` | Atribut | Dicatat? |
|---|---|---|---|---|---|
| `GET /cost-allocation/cost-centers`, `/revenue-account-mappings`, `/rules`, `/rules/{id}`, `/settings`, `/simulation`, `/runs`, `/runs/{id}` | `CostAllocation` | `Read` | `Read` | `[AccessPermission("CostAllocation", "Read")]` | Tidak |
| `PUT /cost-allocation/cost-centers/{costCenterId}/classification` | `CostAllocation` | `Update` | `Update` | `[AccessPermission("CostAllocation", "Update")]` | **Ya** — `CostAllocation.Classification` |
| `PUT /cost-allocation/revenue-account-mappings/{accountId}` | `CostAllocation` | `Update` | `Update` | `[AccessPermission("CostAllocation", "Update")]` | **Ya** — `CostAllocation.RevenueMapping` |
| `POST /cost-allocation/rules`, `PUT /rules/{id}`, `PATCH /rules/{id}/status`, `DELETE /rules/{id}` | `CostAllocation` | `Update` | `Update` | `[AccessPermission("CostAllocation", "Update")]` | **Ya** — `CostAllocation.RuleCreate`, `RuleUpdate`, `RuleStatus`, `RuleDelete` |
| `PUT /cost-allocation/settings` | `CostAllocation` | `Update` | `Update` | `[AccessPermission("CostAllocation", "Update")]` | **Ya** — `CostAllocation.Setting` |
| `POST /cost-allocation/runs` | `CostAllocation` | `Generate` | `Create` | `[AccessPermission("CostAllocation", "Generate")]` | **Ya** — `CostAllocation.Generate` |
| `POST /cost-allocation/runs/{id}/reallocate` | `CostAllocation` | `Generate` | `Create` | `[AccessPermission("CostAllocation", "Generate")]` | **Ya** — `CostAllocation.Reallocate` |
| `GET /general-ledger/unit-income-statement`, `/detail` | `GeneralLedger` | `Read` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `FinancialStatement.UnitIncomeStatement` |
| `GET /general-ledger/unit-income-statement/export` | `GeneralLedger` | `Read` | `Read` | `[AccessPermission("GeneralLedger", "Read")]` | **Ya** — `GeneralLedger.Export` |
| `POST /journals/{id}/approve`, `/post` atas `JA` atau `JB` pembaliknya (lama) | `Journal` | `Approve` / `Post` | — | Tidak berubah | Ya — log jurnal lama |

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `CostAllocation.Classification` | Ubah klasifikasi, berhasil (`InfoAsync`) atau ditolak (`WarningAsync`) | "Klasifikasi {kode} {nama}: {lama} → {baru}." | — |
| `CostAllocation.RevenueMapping` | Ubah peta | "Peta akun {kode} {nama}: {lama} → {baru}." | — |
| `CostAllocation.RuleCreate` / `RuleUpdate` / `RuleStatus` / `RuleDelete` | Tulis aturan | Kode sumber, satuan, angka per tujuan; pada ubah, lama → baru per tujuan; aktif/nonaktif | Rupiah |
| `CostAllocation.Setting` | Ubah akun alokasi | Kode dan nama kedua akun, lama → baru | — |
| `CostAllocation.Generate` | Buat Jurnal Alokasi | Nomor `JA`, periode, jumlah aturan dan baris; pada penolakan, pesan galatnya | Rupiah |
| `CostAllocation.Reallocate` | Alokasi Ulang | Nomor `JA`, nomor `JB`, periode, alasan | Rupiah |
| `FinancialStatement.UnitIncomeStatement` | Baca ringkasan atau rincian | Badan hukum, periode, baris yang dibuka | Rupiah |
| `GeneralLedger.Export` | Unduh CSV | Badan hukum, periode, nama berkas | Rupiah |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Pelaku dan waktu dibaca
`LoggerService` dari klaim permintaan. Membaca pengaturan, simulasi, dan riwayat alokasi tidak dicatat
(`ACC-DEC-255` butir 14). Jejak bisnis angka alokasi disimpan terpisah di `AccCostAllocationRunLine` dan tidak pernah
diubah.

### Aturan yang tidak dapat diwakili matriks

1. **Empat mata ada di jurnal, bukan di aturan.** Pembuat `JA` (pemegang `Generate`) tidak dapat menyetujui `JA`
   buatannya sendiri — aturan jurnal yang ada (`PeriksaBukanJurnalSendiri`). Hal yang sama berlaku untuk `JB` hasil
   Alokasi Ulang. Aturan dan angka dasar tidak butuh persetujuan orang kedua (`ACC-DEC-249` butir 6).
2. **`Generate` mencakup pembalikan.** Alokasi Ulang memanggil pembalikan jurnal tanpa menuntut `Journal : Reverse`
   (`ACC-DEC-249` butir 4). Pembalikan penuh `JA` dari layar Jurnal tetap mungkin bagi pemegang `Journal : Reverse`,
   dengan akibat yang sama.
3. **Pembaca laporan tidak butuh `CostAllocation`.** Laporan per unit hanya `GeneralLedger : Read`, sehingga
   Direksi dan kepala unit dapat membacanya tanpa melihat pengaturan (`ACC-DEC-253` butir 3).
4. **Layar membaca hak lewat `usePermission`** (pola layar Accounting); penolakan sesungguhnya tetap `403` dari
   backend. Seluruh layar Akuntansi juga membutuhkan `LegalEntity : Read` untuk pilihan badan hukum (temuan
   `FE-ACC-FIN-013-03`).
5. **Unit biaya dibaca tanpa hak HR.** Daftar unit di layar Alokasi Biaya datang dari `GET /cost-allocation/
   cost-centers` (hak `CostAllocation : Read`), bukan dari endpoint unit biaya HR, sehingga pengguna Accounting tidak
   perlu hak master data HR.


## `ACC-PERMISSION-0.16` — Transaksi dan Rekonsiliasi Pajak *(**`approved`** Rizki 7 Desember 2026, `GATE-DESAIN-1207`)*

Dasar: `ACC-DEC-269`, `272`; kontrak `ACC-API-0.25`; `02-backend-architecture.md` bagian 33.8–33.9. **Satu aksi baru
`ReadTaxTransaction`** pada Resource `GeneralLedger` yang ada (modul akses `ACCOUNTING_GENERAL_LEDGER`), tanpa controller
dan modul akses baru. Muncul di Akses Role di bawah General Ledger dari `[AccessAction]`; belum ada peran yang memegangnya
sampai admin mencentang. Rekap Akun Pajak tetap `GeneralLedger : Read`.

### Hak akses per endpoint

| Endpoint | Resource | Action (`[AccessAction]` arg 1) | `AccessType` | Atribut | Dicatat? |
|---|---|---|---|---|---|
| `GET /general-ledger/tax-reconciliation` | `GeneralLedger` | `ReadTaxTransaction` | `Read` | `[AccessPermission("GeneralLedger", "ReadTaxTransaction")]` | **Ya** — `FinancialStatement.TaxReconciliation` |
| `GET /general-ledger/tax-reconciliation/transactions` | `GeneralLedger` | `ReadTaxTransaction` | `Read` | sama | **Ya** — `FinancialStatement.TaxReconciliation` |
| `GET /general-ledger/tax-reconciliation/journal-lines` | `GeneralLedger` | `ReadTaxTransaction` | `Read` | sama | **Ya** — `FinancialStatement.TaxReconciliation` |
| `GET /general-ledger/tax-reconciliation/export`, `/transactions/export` | `GeneralLedger` | `ReadTaxTransaction` | `Read` | sama | **Ya** — `GeneralLedger.Export` |

`[AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "...", AccessType = AccessTypes.Read,
SortOrder = 2)]`. Argumen pertama `[AccessPermission]` sama dengan `ControllerName = "GeneralLedger"`; argumen kedua sama
dengan argumen pertama `[AccessAction]`. Kepemilikan data tetap dijaga backend lewat penjaga badan hukum.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.TaxReconciliation` | Membaca ringkasan, daftar transaksi, daftar baris jurnal | Badan hukum, bulan, saringan (jenis, modul, hanya tanpa jurnal, halaman), jumlah baris, sumber yang tidak tersedia | Rupiah, nama pihak, NPWP/NIK, nomor bukti potong, NTPN |
| `GeneralLedger.Export` | Unduh CSV | Badan hukum, bulan, nama berkas, jumlah baris | Sama |
| `FinancialStatement.TaxSource` | Sumber gagal, melempar galat, melewati batas waktu, terdaftar ganda, atau penyamarannya diperbaiki | Nama modul, jenis kejadian, jumlah baris terdampak | Isi baris |

Membaca laporan ini **dicatat** — berbeda dengan GET master — karena aksinya dipisah untuk alasan privasi (DPP per orang,
`ACC-DEC-269`). Isi wajib di teks pesan karena `LoggerService` tidak menyimpan objek muatan; kunci muatan tidak memakai
`Id`/`Name`.

## `ACC-PERMISSION-0.17` — Persetujuan Bertingkat Jurnal *(**`approved`** Rizki 7 Desember 2026, `GATE-DESAIN-1207B`)*

Dasar: `ACC-DEC-277`, `278`, `286`, `288`, `296` butir 1; kontrak `ACC-API-0.26`; `02-backend-architecture.md` bagian
34.11–34.12. Pemetaan endpoint ke hak tinggal di kolom `Hak akses` `ACC-API-0.26`; bagian ini hanya memuat yang tidak
dapat diturunkan dari daftar itu.

### Hak baru

| Resource | Action | Modul akses | Kegunaan |
|---|---|---|---|
| `Journal` | `ApproveLevel2` (**baru**) | `ACCOUNTING_JOURNAL` | Menyetujui dan menolak jurnal di tingkat 2 |
| `Journal` | `ApproveLevel3` (**baru**) | `ACCOUNTING_JOURNAL` | Menyetujui dan menolak jurnal di tingkat 3 |
| `JournalApprovalRule` (**Resource baru**) | `Read`, `Create`, `Update`, `Delete` | `ACCOUNTING_MASTER_DATA` | Melihat dan mengatur ambang persetujuan |

`Journal : Approve` yang sudah ada **menjadi hak tingkat 1** — nama, label, dan artinya bagi jurnal satu tingkat tidak
berubah. Pengecualian turunan pencatatan: tidak ada — konvensi "GET tidak dicatat, selain GET dicatat" berlaku penuh.

### Peta peran ke hak (usulan bawaan; pemberian = wewenang admin Akses Role)

| Peran (`ACC-DEC-031`, `055`) | `Approve` (tk 1) | `ApproveLevel2` | `ApproveLevel3` | `JournalApprovalRule` |
|---|:---:|:---:|:---:|---|
| Accounting Approver (supervisor akuntansi) | ✓ | | | — |
| Accounting Manager | ✓ | ✓ | | — |
| Accounting Director (pimpinan keuangan) | | | ✓ | — |
| Accounting Administrator | | | | `Read`, `Create`, `Update`, `Delete` |
| Auditor | | | | `Read` |
| Accounting Staff, Viewer | | | | — |

Accounting Director kini memegang dua hak: `AccountingPeriod : Approve` (lama) dan `Journal : ApproveLevel3`; untuk
membuka layar jurnal ia juga memerlukan `Journal : Read` dan `LegalEntity : Read`. Akibat peta di atas: Manager yang
memegang tingkat 1 dan 2 hanya dapat menyetujui **satu** di antaranya pada jurnal yang sama (`ACC-DEC-279`); jurnal tiga
tingkat butuh sekurang-kurangnya tiga orang berbeda selain pembuatnya.

### Kewenangan yang tidak dapat dijaga mesin hak akses

1. **Urutan tingkat** — filter hak hanya tahu "boleh tingkat 2"; bahwa jurnal sedang di tingkat 2 dijaga service
   (`409`, `VAL-APR-12`).
2. **Satu orang satu tingkat dan larangan pembuat** — dijaga service + index unik riwayat (`403`, `VAL-APR-13`, `14`).
   SuperAdmin lolos filter semua hak, tetapi **tidak** lolos kedua aturan ini.
3. **Jumlah tingkat** — ditentukan ambang yang diatur pemegang `JournalApprovalRule`, bukan hak penyetuju. Risiko yang
   diterima: Administrator dapat melonggarkan ambang; pengamannya pemisahan peran (Administrator tidak memegang hak
   transaksi) dan log nilai lama → baru (`ACC-DEC-288`, `294`).
4. **Jurnal tertahan tanpa pemegang hak** — bila tingkat N tidak dipegang siapa pun, jurnal menunggu sampai hak
   diberikan atau jurnal ditolak (`ACC-DEC-279` butir 5). Langkah operasional: hak tingkat diberikan **sebelum** ambang
   diisi (`02-backend-architecture.md` bagian 34.15).
5. Layar membaca hak lewat `usePermission` untuk tombol master ambang dan lewat `availableActions` untuk tombol
   jurnal; penolakan sesungguhnya tetap dari backend.

### Audit

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `Journal.Approve`, `Journal.Reject` (lama) | Ke-enam endpoint Setujui/Tolak, berhasil atau ditolak | Nomor jurnal, tingkat k dari N, alasan tolak; penolakan: pesan galat | Nominal jurnal |
| `JournalApprovalRule.Create` / `Update` / `UpdateStatus` / `Delete` (**baru**) | Setiap perubahan ambang, berhasil atau ditolak | Kode jenis, badan hukum, nominal mulai, jumlah tingkat, aktif — lama → baru | — |

Data bisnis yang tahan lama: riwayat `AccJournalApproval` (kini dengan putaran dan tingkat) dan potret
`AccJournalApprovalRound`; keduanya tidak pernah diubah atau dihapus. Isi wajib log di teks pesan karena
`LoggerService` tidak menyimpan objek muatan.

### Kolom sensitif

Tidak ada kolom baru yang sensitif: tidak ada data pasien atau pegawai. `BasisAmount` dan `StartAmount` adalah data
keuangan internal; `BasisAmount` tidak ditulis ke log (sama dengan nominal jurnal hari ini), `StartAmount` ditulis
karena ambang adalah kebijakan, bukan transaksi.

## `ACC-PERMISSION-0.18` — Persetujuan Bertingkat Anggaran dan Tutup Periode *(**`approved`** Rizki 8 Desember 2026, `GATE-DESAIN-1208`)*

Dasar: `ACC-DEC-301`, `303`, `305`, `306`; kontrak `ACC-API-0.27`; `02-backend-architecture.md` bagian 35.11–35.12.
Pemetaan endpoint ke hak tinggal di kolom `Hak akses` `ACC-API-0.27`; bagian ini hanya memuat yang tidak dapat diturunkan
dari daftar itu.

### Hak baru dan perubahan label

| Resource | Action | Modul akses | Kegunaan |
|---|---|---|---|
| `Budget` | `ApproveLevel2` (**baru**) | `ACCOUNTING_BUDGET` | Menyetujui dan menolak anggaran di tingkat 2 |
| `Budget` | `ApproveLevel3` (**baru**) | `ACCOUNTING_BUDGET` | Menyetujui dan menolak anggaran di tingkat 3 |
| `AccountingPeriod` | `ApproveLevel2` (**baru**) | `ACCOUNTING_PERIOD` | Menyetujui dan menolak penutupan periode di tingkat 2 |
| `AccountingPeriod` | `ApproveLevel3` (**baru**) | `ACCOUNTING_PERIOD` | Menyetujui dan menolak penutupan periode di tingkat 3 |
| `JournalApprovalRule` | `Read`, `Update` (lama) | `ACCOUNTING_MASTER_DATA` | Kini juga melihat dan mengubah jumlah tingkat anggaran dan penutupan. Label tampilan di Akses Role: "Journal Approval Rule" → "Approval Rule"; kunci Resource tidak berubah, hak yang sudah diberikan tetap berlaku |

`Budget : Approve` dan `AccountingPeriod : Approve` yang sudah ada **menjadi hak tingkat 1** — nama dan artinya bagi
pengajuan satu tingkat tidak berubah. Pengecualian turunan pencatatan: tidak ada.

### Peta peran ke hak (usulan bawaan; pemberian = wewenang admin Akses Role)

| Peran / jabatan contoh | `Budget : Approve` | `Budget : ApproveLevel2` | `Budget : ApproveLevel3` | `AccountingPeriod : Approve` | `AccountingPeriod : ApproveLevel2` | `AccountingPeriod : ApproveLevel3` |
|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Supervisor anggaran / Accounting Manager | ✓ | | | | | |
| Manajer Keuangan | | ✓ | | | | |
| Direktur Utama / Direksi | | | ✓ | | | ✓ |
| Accounting Director (pimpinan keuangan, `ACC-DEC-055`) | | | | ✓ | | |
| Direktur Keuangan | | | | | ✓ | |
| Accounting Administrator | | | | | | |

Accounting Administrator memegang `JournalApprovalRule : Read/Update` dan tidak memegang hak setuju di atas. Hak
`Journal : ApproveLevel2/3` **tidak** memberi hak tingkat anggaran maupun penutupan (`ACC-DEC-301` butir 3).

### Kewenangan yang tidak dapat dijaga mesin hak akses

1. **Urutan tingkat** — filter hanya tahu "boleh tingkat 2"; bahwa anggaran/periode sedang di tingkat 2 dijaga service
   (`409`, `VAL-APR-21`, `27`).
2. **Satu orang satu tingkat dan larangan pengaju** — dijaga service + index unik riwayat (`403`, `VAL-APR-22`, `23`,
   `28`, `30`). SuperAdmin lolos filter, tetapi **tidak** lolos aturan ini.
3. **Jumlah tingkat** — ditentukan pemegang `JournalApprovalRule : Update`. Risiko yang diterima: Administrator dapat
   menurunkan jumlah tingkat; pengamannya pemisahan peran dan log lama → baru (`ACC-DEC-303`).
4. **Pengajuan tertahan tanpa pemegang hak** — bila tingkat N tidak dipegang siapa pun, anggaran menunggu dan periode
   tetap menolak jurnal sampai hak diberikan atau ada yang menolak. Langkah operasional: hak tingkat diberikan **sebelum**
   pengaturan diisi (`02-backend-architecture.md` bagian 35.15).
5. Layar Penutupan Periode tidak lagi menyalakan tombol Setujui/Tolak dari `usePermission` dan perbandingan pengaju di
   peramban; ia membaca `availableActions` backend. Tombol pengaturan di halaman Aturan Persetujuan memakai
   `usePermission("JournalApprovalRule", "Update")`.

### Audit

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `Budget.Submit`, `Withdraw`, `Approve`, `Reject` (lama) | Seluruh endpoint alur anggaran, berhasil atau ditolak | Tahun, versi, tingkat k dari N, alasan tolak | Angka anggaran |
| `AccountingPeriod.SubmitClosing`, `ApproveClosing`, `RejectClosing` (lama) | Seluruh endpoint alur penutupan | Nama periode, tingkat k dari N, alasan tolak | — |
| `JournalApprovalRule.UpdateProcessLevel` (**baru**) | `PUT process-levels` | Proses, badan hukum, jumlah tingkat lama → baru | — |

Data bisnis yang tahan lama: riwayat `AccBudgetApproval` dan `AccPeriodClosingApproval` (kini dengan putaran dan tingkat)
serta potret `AccBudgetApprovalRound` dan `AccPeriodClosingApprovalRound`; tidak pernah diubah atau dihapus.

### Kolom sensitif

Tidak ada kolom baru yang sensitif. Jumlah tingkat adalah kebijakan internal, bukan data pasien atau pegawai.


## `ACC-PERMISSION-0.19` — Realisasi Anggaran Beban *(**`approved`** Rizki 14 Desember 2026, `GATE-DESAIN-1214`)*

Dasar: `ACC-DEC-321`, `324`; kontrak `ACC-API-0.28`; `02-backend-architecture.md` bagian 36.10–36.11. Pola utuh
`ACC-PERMISSION-0.12` (target pendapatan). **Nol Resource baru, nol Action baru**, nol pemberian hak baru di Akses
Role, nol centang baru.

### Hak akses per endpoint

| Endpoint | Hak lapis 1 (atribut) | Hak lapis 2 (controller) | Pembacaan dicatat? |
|---|---|---|---|
| `GET /general-ledger/expense-budget-actuals` | `[AccessPermission("GeneralLedger", "Read")]` | `AccessPermissionService.HasAccessAsync(User, "Budget", "Read")` lewat `TolakTanpaHakAnggaranAsync` | **Ya** — `FinancialStatement.ExpenseBudgetActual` |
| `GET /general-ledger/expense-budget-actuals/export` | Sama | Sama | **Ya** — `GeneralLedger.Export` |
| `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import`, `POST /budgets/{id}/submit` | `[AccessPermission("Budget", "Update")]` (lama, tidak berubah) | — | Ya, `Budget.Lines` / `Budget.Submit` (lama) |
| `PUT /cost-allocation/settings` | `[AccessPermission("CostAllocation", "Update")]` (lama, tidak berubah) | — | Ya, `CostAllocation.Setting` (lama) |

Kedua endpoint laporan di `GeneralLedgerController` yang ada, dengan
`[AccessAction("Read", "Read General Ledger", Description = "...", AccessType = AccessTypes.Read, SortOrder = 1)]`.
Pemilih unit di layar membaca daftar unit biaya HR yang ada (`CostCenter : Read`), sama dengan saringan unit Laba Rugi.

### Aturan yang tidak dapat diwakili matriks

1. Aturan 1 dan 2 `ACC-PERMISSION-0.12` berlaku sama: pemegang `Budget` saja tidak otomatis dapat membuka laporan ini,
   dan seluruh layar Akuntansi juga membutuhkan `LegalEntity : Read`.
2. **Tidak ada batas baca per unit** (`ACC-DEC-321`): pemegang kedua hak melihat seluruh unit. Kepala unit yang hanya
   boleh melihat unitnya sendiri **tidak** dijaga di slice ini; bila dibutuhkan, itu keputusan bisnis baru.
3. Penolakan akun alokasi pada anggaran (`VAL-BGT-18`) dan pada pengaturan alokasi (`VAL-ALC-14`) berlaku juga untuk
   SuperAdmin — aturan bisnis, bukan hak akses.

### Isi catatan

| Aksi logger | Kapan | Isi (di teks pesan) | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.ExpenseBudgetActual` (**baru**) | Laporan dibuka; gagal validasi; ditolak lapis 2 | Badan hukum, periode, unit (kode atau "semua unit"), versi anggaran atau "belum ada anggaran disetujui"; pada penolakan, alasannya | Seluruh nominal, persen terpakai, tanda per akun, nama akun |
| `GeneralLedger.Export` (lama) | CSV diunduh | Jenis laporan realisasi anggaran beban, badan hukum, periode, unit, versi anggaran, jumlah baris | Seluruh nominal dan isi berkas |
| `Budget.Lines`, `Budget.Submit`, `CostAllocation.Setting` (lama) | Ditolak aturan akun alokasi | Pesan galat yang dikirim ke pengguna | Angka anggaran |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan. Permintaan gagal dicatat
`WarningAsync`. Teks penolakan hak lapis 2 target pendapatan tidak berubah walau pembantunya diperumum.

### Kolom sensitif

Tidak ada kolom baru. Angka anggaran dan realisasi adalah data keuangan internal — tidak sensitif dalam arti data
pasien atau pegawai, tetapi tetap **tidak** masuk log.
