# Accounting — API Contract

| Field | Value |
|---|---|
| `contract_version` | `ACC-API-0.5` |
| Status | `draft` — approval adalah tindakan manusia |
| Owner | Rizki (Product/Domain Owner), owner API backend |
| `approved_by` / `approved_at` | Belum ada |
| `input_revision` | `00-interview-decisions.md@3`, `02-backend-architecture.md@3` |
| Traceability | `ACC-DEC-009` sampai `ACC-DEC-037` |
| Dampak kompatibilitas | Seluruhnya endpoint baru. Tidak ada endpoint existing yang berubah maupun rusak |

**Seluruh 31 endpoint pada dokumen ini sudah BERDIRI** pada `822d48a`, terbukti audit kesiapan
4 September 2026: path, method, dan hak akses cocok 31/31. Kalimat sebelumnya menyatakan semuanya
masih `Rencana (belum tersedia)` — benar pada `aa837d7`, dan sudah tidak benar sejak `BE-ACC-007`
sampai `BE-ACC-014` selesai. Diperbaiki bersama ratifikasi `ACC-GAP-004`.

Amplop respons memakai `ApiResponse<T>` dan daftar berhalaman memakai `PagedResult<T>`, mengikuti
`Responses/ApiResponse.cs` dan `Responses/PagedResult.cs` yang sudah ada.

Seluruh permintaan wajib menyertakan badan hukum yang dituju, karena pembukuan dipisah per badan
hukum (`ACC-DEC-037`). Pada endpoint daftar, badan hukum dikirim sebagai penyaring; pada endpoint
pembuatan, ia bagian dari isi permintaan.

---

## Corporate / Accounting / Master Data / Chart of Account

Base URL: `api/v1/corporate/accounting/master-data/chart-of-accounts`
Contract version: `ACC-API-0.3` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Menampilkan daftar akun berhalaman, dapat disaring per badan hukum, jenis akun, dan status | `ChartOfAccount : Read` | `ChartOfAccountPagedQuery` | `ApiResponse<PagedResult<ChartOfAccountListDto>>` |
| `GET` | `/{id}` | Menampilkan rincian satu akun | `ChartOfAccount : Read` | — | `ApiResponse<ChartOfAccountDetailDto>` |
| `GET` | `/tree` | Menampilkan akun sebagai susunan induk dan anak untuk satu badan hukum | `ChartOfAccount : Read` | `legalEntityId` pada query | `ApiResponse<List<ChartOfAccountTreeDto>>` |
| `GET` | `/options` | Daftar ringkas akun yang menerima transaksi dan aktif, untuk isian pilihan pada form jurnal | `ChartOfAccount : Read` | `legalEntityId`, `search` pada query | `ApiResponse<List<ChartOfAccountOptionDto>>` |
| `POST` | `/` | Menambah akun baru | `ChartOfAccount : Create` | `CreateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` |
| `PUT` | `/{id}` | Mengubah kode, nama, induk, tingkat, keterangan, atau **penanda control account** akun. **Kode hanya dapat diubah selama akun belum dipakai jurnal yang disahkan** (`ACC-DEC-042`) | `ChartOfAccount : Update` | `UpdateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan akun | `ChartOfAccount : Update` | `DeactivateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` |
| `PATCH` | `/{id}/activate` | Mengaktifkan kembali akun | `ChartOfAccount : Update` | — | `ApiResponse<ChartOfAccountDetailDto>` |

Arti kode status bagi pengguna:

- `200` — permintaan berhasil.
- `400` — isian tidak lengkap atau tidak masuk akal, misalnya kode akun kosong atau tingkat akun
  di luar 1 sampai 5.
- `403` — pengguna tidak punya hak akses untuk tindakan ini, atau badan hukum yang dituju bukan
  haknya.
- `404` — akun yang dicari tidak ditemukan.
- `409` — bentrok dengan aturan bisnis. Ada empat kemungkinan: kode akun sudah dipakai badan hukum
  yang sama; akun hendak dijadikan penerima transaksi padahal punya anak; kode hendak diubah
  padahal sudah dipakai jurnal yang disahkan; akun hendak dinonaktifkan padahal saldonya belum
  nol.

### `ACC-DEC-042` — kode akun dapat diubah selama belum dipakai

Versi `0.1` menulis `PUT` hanya mengubah "nama, induk, atau keterangan", sehingga tampak seolah
`AccountCode` tidak pernah dapat diubah. Itu bertentangan dengan dua artefak lain yang sama-sama
canonical:

| Artefak | Yang dikatakan |
|---|---|
| `contracts/validation-matrix.md` bagian 1 | "Kode tidak berubah setelah dipakai — **Ubah** — `AccountCode` diubah padahal sudah ada baris jurnal disahkan" ⇒ `409` |
| `roadmap/backend-roadmap.md` acceptance `BE-ACC-007` (4) | "Kode akun bertransaksi **gagal diubah**" |

Keduanya hanya punya isi bila kode **dapat** diubah pada keadaan lain. Aturan validasi yang
melarang sesuatu yang memang tidak pernah mungkin adalah aturan kosong, dan acceptance yang
mengujinya akan selalu lulus tanpa membuktikan apa pun.

Owner memutuskan mengikuti bacaan validation matrix: **`AccountCode` dapat diubah selama akun
belum dipakai baris jurnal yang disahkan.** Deskripsi `PUT` di atas diperbaiki mengikuti keputusan
itu, dan `UpdateChartOfAccountDto` memuat `AccountCode`.

### `ACC-DEC-064` — penanda control account, 9 September 2026

`CreateChartOfAccountDto` dan `UpdateChartOfAccountDto` bertambah satu bidang:

| Bidang | Tipe | Wajib | Bawaan | Keterangan |
|---|---|:---:|---|---|
| `IsControlAccount` | `bool` | Tidak | `false` | Akun bertanda ini **menolak baris jurnal manual**; pencatatannya hanya sah lewat kejadian akuntansi atau subledger |

`ChartOfAccountDetailDto` dan `ChartOfAccountListDto` ikut memuatnya supaya layar COA dapat
menampilkan penandanya, dan supaya Form Jurnal dapat menyaring akun control dari pemilihnya.

**Ini perubahan pada kontrak Phase 1**, dikerjakan sebagai bagian Phase 2 lewat `BE-ACC-P2-011`.
Nol endpoint bertambah; hanya bidang pada DTO yang sudah ada.

Jurnal `Draft` **tidak** mengunci kode — ia belum menjadi transaksi. Dibuktikan
`ChartOfAccountServiceTests.JurnalDraft_TidakMenguncikanAkun`.

Endpoint `/options` sengaja hanya mengembalikan akun yang **menerima transaksi dan aktif**.
Dengan begitu petugas tidak pernah melihat akun induk pada daftar pilihan, dan `ACC-DEC-022`
terjaga sejak di layar, bukan hanya saat penyimpanan.

### `IsControlAccount` pada `/options` dan `bool?` pada Ubah — amandemen menunggu ratifikasi

> **`ACC-API-0.11` (usulan), 11 September 2026.** Dua perubahan pada grup ini. Status `approved`
> grup tidak diubah.

**(1) `ChartOfAccountOptionResponse` bertambah `IsControlAccount`.** Bagian `ACC-DEC-064` di atas
menyebut Detail dan List, tetapi tidak menyebut Option — padahal Form Jurnal mengisi pemilih
akunnya dari `/options`, bukan dari daftar akun. Tanpa bidang ini acceptance (3) `FE-ACC-P2-007`,
yaitu menyembunyikan atau mematikan akun control di Form Jurnal, mustahil dipenuhi.
`BE-ACC-P2-011` sengaja menunda bidang ini ke `BE-ACC-P2-012`.

**`/options` TIDAK menyaring akun control.** Ia tetap mengembalikan seluruh akun yang menerima
transaksi dan aktif, lengkap dengan penandanya. Enam layar memakai endpoint ini — Form Jurnal,
pembalikan jurnal, Form Jurnal Berulang, Buku Besar, Pengaturan Akuntansi, dan Form Akun — dan
**Buku Besar justru harus tetap dapat memilih Kas Kasir**. Penyaringan dilakukan tiap layar menurut
kebutuhannya, bukan di backend.

**(2) `UpdateChartOfAccountRequest.IsControlAccount` bertipe `bool?`, bukan `bool`.** Tabel
`ACC-DEC-064` di atas menulis `bool` berbawaan `false` tanpa membedakan Create dan Update. Untuk
Update itu tidak lagi benar sejak 9 September 2026: **kosong berarti nilai tersimpan
dipertahankan**, dan melepas penanda menuntut `false` yang tegas. Sebabnya, permintaan lama yang
tidak mengenal bidang ini akan mengirim `false` diam-diam dan membuka kembali akun kas ke jurnal
manual hanya karena seseorang mengubah nama akunnya. Tercatat pada kartu `BE-ACC-P2-011` baris
*Peringatan DITUTUP*, tetapi belum pernah menyeberang ke kontrak. **Yang benar adalah kode.**

---

## Corporate / Accounting / Master Data / Journal Type

Base URL: `api/v1/corporate/accounting/master-data/journal-types`
Contract version: `ACC-API-0.3` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Menampilkan daftar jenis jurnal | `JournalType : Read` | `JournalTypePagedQuery` | `ApiResponse<PagedResult<JournalTypeDto>>` |
| `GET` | `/options` | Daftar ringkas jenis jurnal aktif untuk isian pilihan | `JournalType : Read` | — | `ApiResponse<List<JournalTypeOptionDto>>` |
| `POST` | `/` | Menambah jenis jurnal | `JournalType : Create` | `CreateJournalTypeDto` | `ApiResponse<JournalTypeDto>` |
| `PUT` | `/{id}` | Mengubah jenis jurnal | `JournalType : Update` | `UpdateJournalTypeDto` | `ApiResponse<JournalTypeDto>` |
| `POST` | `/seed` | Mengisi empat jenis jurnal bawaan sistem — `JU`, `JP`, `JB`, `SA`. Aman diulang: pemanggilan kedua menyisipkan nol baris | `JournalType : Create` | — | `ApiResponse<AccountingMasterDataSeedResult>` |

Arti kode status bagi pengguna:

- `400` — isian tidak lengkap, misalnya awalan nomor kosong.
- `409` — kode jenis jurnal sudah dipakai, atau jenis jurnal sistem hendak diubah kode maupun
  awalan nomornya.

`POST /seed` diratifikasi owner 3 September 2026 (`ACC-TD-013`). Ia dibangun `BE-ACC-008` sebagai
call site seeder `BE-ACC-006`, dan sengaja tidak diletakkan di `Program.cs` — `02-backend-architecture.md`
bagian 6 melarangnya — maupun disembunyikan di jalur `GET`, yang akan mengaburkan siapa mengisi
master dan kapan.

Jenis jurnal `JB` dan `SA` bertanda sistem. Keduanya tidak dapat dihapus, dan kode maupun awalan
nomornya tidak dapat diubah, karena dipakai langsung oleh proses pembalikan dan saldo awal.

---

## Corporate / Accounting / Journal Management / Journal

Base URL: `api/v1/corporate/accounting/journals`
Contract version: `ACC-API-0.3` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Mencari jurnal berdasarkan badan hukum, rentang tanggal, jenis, status, atau nomor | `Journal : Read` | `JournalPagedQuery` | `ApiResponse<PagedResult<JournalListDto>>` |
| `GET` | `/{id}` | Menampilkan satu jurnal beserta seluruh baris dan riwayat persetujuannya | `Journal : Read` | — | `ApiResponse<JournalDetailDto>` |
| `POST` | `/` | Membuat jurnal draft beserta barisnya | `Journal : Create` | `CreateJournalDto` | `ApiResponse<JournalDetailDto>` |
| `PUT` | `/{id}` | Mengubah jurnal draft beserta barisnya. Baris dikirim utuh, bukan sebagian | `Journal : Update` | `UpdateJournalDto` | `ApiResponse<JournalDetailDto>` |
| `DELETE` | `/{id}` | Menghapus jurnal yang masih draft | `Journal : Delete` | — | `ApiResponse<bool>` |
| `POST` | `/{id}/submit` | Mengajukan jurnal untuk disetujui | `Journal : Submit` | — | `ApiResponse<JournalDetailDto>` |
| `POST` | `/{id}/approve` | Menyetujui jurnal | `Journal : Approve` | — | `ApiResponse<JournalDetailDto>` |
| `POST` | `/{id}/reject` | Menolak jurnal beserta alasannya | `Journal : Approve` | `RejectJournalDto` | `ApiResponse<JournalDetailDto>` |
| `POST` | `/{id}/post` | Mengesahkan jurnal ke buku besar | `Journal : Post` | — | `ApiResponse<JournalDetailDto>` |
| `POST` | `/{id}/reverse` | Membuat jurnal pembalik atau jurnal penyesuaian | `Journal : Reverse` | `ReverseJournalDto` | `ApiResponse<JournalDetailDto>` |

Arti kode status bagi pengguna:

- `200` — permintaan berhasil.
- `400` — isian tidak sah. Contoh: jurnal belum seimbang saat diajukan; ada baris yang mengisi
  debit dan kredit sekaligus; alasan penolakan kosong.
- `403` — pengguna tidak berwenang. Contoh paling sering: mencoba menyetujui jurnal buatan
  sendiri, yang dilarang `ACC-DEC-016` tanpa pengecualian.
- `404` — jurnal tidak ditemukan.
- `409` — tindakan tidak sesuai status jurnal saat ini. Contoh: mengesahkan jurnal yang belum
  disetujui, mengubah jurnal yang sudah disahkan, atau membalik jurnal yang sudah pernah dibalik.
- `422` — periode akuntansi tujuan tidak menerima jenis jurnal ini. Pesannya menyebut nama
  periodenya, misalnya "Periode September 2026 sudah ditutup sementara."

Perlu dicatat: **tidak ada endpoint untuk baris jurnal.** Baris selalu dikirim bersama jurnalnya
lewat `POST /` atau `PUT /{id}`, dan dikirim **utuh** — daftar baris yang dikirim menggantikan
seluruh baris sebelumnya. Ini disengaja agar keseimbangan tidak pernah dinilai setengah jalan.

Endpoint `/{id}/reverse` menerima pilihan cara koreksi sesuai `ACC-DEC-017`. Bila yang dipilih
pembalikan penuh, sistem membuat jurnal berjenis `JB` yang membalik seluruh baris. Bila yang
dipilih penyesuaian, sistem membuat jurnal berjenis `JP` berisi baris selisih yang dikirim
pengguna. Keduanya lahir berstatus menunggu persetujuan, bukan langsung disahkan
(`ACC-DEC-029`).

> **Usulan `ACC-API-0.11` — 11 September 2026.** `422` juga muncul bila baris jurnal manual
> menunjuk control account saat Simpan, Ubah, atau Ajukan (`ACC-DEC-064`), dan bila **baris
> penyesuaian** `JP` menunjuk control account (`ACC-DEC-072`). Pembalikan penuh `JB` tidak terkena.
> Pesannya menyebut akunnya. Rincian jalur yang terkena dan yang tidak ada di
> `validation-matrix.md` bagian 3b Phase 2.

> **Usulan `ACC-API-0.11` — penegasan kode status `reverse`, 11 September 2026.**
> `POST /{id}/reverse` yang berhasil menjawab **`200`**, bukan `201`, walaupun ia membuat jurnal
> pembalik atau penyesuaian baru. Itu perilaku sejak `BE-ACC-013` dan sudah tercatat di laporannya;
> bagian ini hanya menuliskannya eksplisit. Diputuskan Rizki atas temuan Skenario 6
> `BE-ACC-P2-012`. **Kode tidak diubah.**

---

> **`ACC-API-0.15` — approved Rizki, 29 September 2026 (`GATE-DESAIN-0929`) (`ACC-DEC-116`..`121`).**
> Perubahan perilaku grup ini; nol endpoint baru. Status tiap endpoint tetap seperti tercantum di atas.
>
> | Method | Path | Perubahan |
> |---|---|---|
> | `GET` | `/{id}` | `JournalDetailResponse` **bertambah** `SourceAccountingEventId` (`Guid?`) dan `SourceAccountingEventNumber` (`string?`) — terisi bila jurnal dibentuk kejadian, kosong untuk jurnal manual; aditif. `AvailableActions`: jurnal hasil kejadian **tidak pernah** memuat `update`, dan memuat `delete` pada `Draft` **dan** `Rejected` bila pengguna berhak `Journal : Delete` |
> | `PUT` | `/{id}` | `409` baru untuk jurnal hasil kejadian (`ACC-VALIDATION-0.11` bagian 4c) |
> | `DELETE` | `/{id}` | Jurnal hasil kejadian `Draft` atau `Rejected` → `200`, dan kejadian sumbernya kembali `Gagal` dalam transaksi yang sama. `409` bila kejadian berubah bersamaan. Jurnal manual tidak berubah perilakunya |
>
> Dampak pada grup lain, bentuk respons tidak berubah: `GET /periods/{id}/closing-checklist` butir
> `UNPOSTED_JOURNALS` dan `409` pada `POST /periods/{id}/submit-closing` ikut menghitung jurnal hasil
> kejadian berstatus `Rejected` (`ACC-DEC-120`); `GET /accounting-events/{id}` memperlihatkan kejadian
> yang jurnalnya dihapus sebagai `Gagal` dengan satu baris percobaan baru (`ACC-DEC-117`).
>
> Contoh `GET /api/v1/corporate/accounting/journals/231bfe04-cd04-47f2-a149-f62038d40482` sesudah
> perubahan, dipangkas:
>
> ```json
> {
>   "journalNumber": "JU/2031/01/00003",
>   "journalStatus": 1,
>   "sourceAccountingEventId": "…",
>   "sourceAccountingEventNumber": "EVT-UJI-034A",
>   "availableActions": ["delete", "submit"]
> }
> ```

## Corporate / Accounting / Accounting Period

Base URL: `api/v1/corporate/accounting/periods`
Contract version: `ACC-API-0.3` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Menampilkan daftar periode beserta statusnya, disaring per badan hukum dan tahun buku | `AccountingPeriod : Read` | `AccountingPeriodPagedQuery` | `ApiResponse<PagedResult<AccountingPeriodDto>>` |
| `GET` | `/current` | Menampilkan periode yang sedang berjalan untuk satu badan hukum | `AccountingPeriod : Read` | `legalEntityId` pada query | `ApiResponse<AccountingPeriodDto>` |
| `POST` | `/generate` | Membangkitkan dua belas periode sekaligus untuk satu tahun buku | `AccountingPeriod : Create` | `GenerateAccountingPeriodDto` | `ApiResponse<List<AccountingPeriodDto>>` |
| `POST` | `/{id}/close` | Menutup periode, sementara atau permanen | `AccountingPeriod : Close` | `ClosePeriodDto` | `ApiResponse<AccountingPeriodDto>` |
| `POST` | `/{id}/reopen` | Membuka kembali periode yang sudah ditutup | `AccountingPeriod : Reopen` | `ReopenPeriodDto` | `ApiResponse<AccountingPeriodDto>` |

Arti kode status bagi pengguna:

- `400` — alasan pembukaan kembali kosong, padahal wajib diisi (`ACC-DEC-027`).
- `403` — hanya Manajer Akuntansi yang dapat menutup dan membuka kembali periode
  (`ACC-DEC-026`).
- `409` — periode tahun buku itu sudah pernah dibangkitkan, atau perpindahan status tidak sah.
- `409` *(Phase 2, `ACC-API-0.13`)* — tutup permanen `SoftClosed` → `Closed` saat
  rekonsiliasi saldo subledger periode itu belum bersih (`ACC-DEC-111`). Lihat grup *Accounting
  Period — lima endpoint baru*.

`ClosePeriodDto` memuat pilihan jenis penutupan, yaitu tutup sementara atau tutup permanen.
`ReopenPeriodDto` memuat alasan tertulis yang wajib diisi, dan alasan itu ikut tercatat di jejak
audit.

Perlu ditegaskan: membuka kembali periode yang sudah tutup permanen menghasilkan status **tutup
sementara**, bukan terbuka. Ini yang mewujudkan `ACC-DEC-028` — setelah dibuka kembali, hanya
penyesuaian dan pembalikan yang boleh masuk.

---

## Corporate / Accounting / General Ledger

Base URL: `api/v1/corporate/accounting/general-ledger`
Contract version: `ACC-API-0.3` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/movements` | Menampilkan mutasi buku besar per akun dan rentang tanggal, beserta saldo berjalan | `GeneralLedger : Read` | `LedgerMovementQuery` | `ApiResponse<PagedResult<LedgerMovementDto>>` |
| `GET` | `/trial-balance` | Menampilkan neraca saldo satu periode untuk satu badan hukum | `GeneralLedger : Read` | `TrialBalanceQuery` | `ApiResponse<TrialBalanceDto>` |
| `GET` | `/account-balance/{accountId}` | Menampilkan saldo awal, mutasi, dan saldo akhir satu akun | `GeneralLedger : Read` | `periodCode` pada query | `ApiResponse<AccountBalanceDto>` |

Arti kode status bagi pengguna:

- `400` — rentang tanggal tidak masuk akal, misalnya tanggal akhir mendahului tanggal mulai.
- `403` — badan hukum yang diminta bukan hak pengguna.
- `404` — akun atau periode tidak ditemukan.

Seluruh endpoint pada grup ini **hanya menghitung jurnal berstatus disahkan**. Jurnal draft,
menunggu persetujuan, dan disetujui tidak pernah ikut. Laporan tidak boleh mencampur yang sudah
dan belum disahkan.

`GET /trial-balance` adalah satu-satunya endpoint pembacaan yang pembacaannya dicatat logger,
sesuai `ACC-DEC-032`. Rinciannya di [permission-audit-matrix.md](permission-audit-matrix.md).

---

## Daftar DTO

**Diratifikasi 4 September 2026 terhadap source `822d48a`** — `ACC-GAP-004`. Sebelum ini, daftar
di bawah memakai akhiran `Dto` dan sejumlah field tidak cocok dengan kode; frontend yang menyusun
klien dari kontrak ini akan salah. Nama dan field berikut kini **disalin dari source**, bukan
sebaliknya: source adalah bukti otoritatif atas perilaku runtime. Nol baris source diubah.

Konvensi penamaan yang berlaku: masukan bernama `...Request`, keluaran bernama `...Response`,
parameter daftar bernama `...Query`.

### Master Data — Chart of Account

| Nama class | Jenis | Field |
|---|---|---|
| `ChartOfAccountPagedQuery` | Query | `PageNumber`, `PageSize`, `LegalEntityId?`, `AccountType?`, `IsActive?`, `IsPostable?`, `Search?`, `SortBy?`, `SortDirection?` |
| `ChartOfAccountListResponse` | Response | `Id`, `LegalEntityId`, `AccountCode`, `AccountName`, `AccountType`, `NormalBalance`, `AccountLevel`, `ParentAccountId?`, `ParentAccountCode?`, `IsPostable`, `IsActive`, `IsControlAccount` |
| `ChartOfAccountDetailResponse` | Response | **Mewarisi `ChartOfAccountListResponse`**, ditambah `ParentAccountName?`, `Description?`, `EffectiveStartDate?`, `HasChildAccounts`, `HasPostedJournalLines`, `RequiresCostCenter`, `CreateDateTime` |
| `ChartOfAccountTreeResponse` | Response | `Id`, `AccountCode`, `AccountName`, `AccountType`, `NormalBalance`, `AccountLevel`, `IsPostable`, `IsActive`, `Children` |
| `ChartOfAccountOptionResponse` | Option | `Id`, `AccountCode`, `AccountName`, `AccountType`, `NormalBalance`, `RequiresCostCenter`, **`IsControlAccount`** *(usulan `ACC-API-0.11`)* |
| `CreateChartOfAccountRequest` | Create | `LegalEntityId`, `AccountCode`, `AccountName`, `AccountType`, `NormalBalance`, `ParentAccountId?`, `AccountLevel`, `IsPostable`, `IsControlAccount`, `Description?`, `EffectiveStartDate?` |
| `UpdateChartOfAccountRequest` | Update | `AccountCode`, `AccountName`, `ParentAccountId?`, `AccountLevel`, `IsPostable`, `IsControlAccount?`, `Description?`, `EffectiveStartDate?` |
| `DeactivateChartOfAccountRequest` | Status | `Reason?` |

> `UpdateChartOfAccountRequest` **tidak memuat `NormalBalance`.** Saldo normal tidak dapat diubah
> sesudah akun dibuat. Daftar sebelumnya mencantumkannya — itu keliru.
>
> `IsControlAccount` pada List, Create, dan Update ditetapkan `ACC-DEC-064` (grup Chart of Account
> di atas) tetapi belum pernah dimasukkan ke tabel ini — disinkronkan 11 September 2026, tanpa
> mengubah isi keputusannya. Pada Update bertipe `bool?`; pada Option, bidangnya **usulan
> `ACC-API-0.11`**.

### Master Data — Journal Type

| Nama class | Jenis | Field |
|---|---|---|
| `JournalTypePagedQuery` | Query | `PageNumber`, `PageSize`, `IsActive?`, `IsSystemType?`, `Search?`, `SortBy?`, `SortDirection?` |
| `JournalTypeResponse` | Response | `Id`, `JournalTypeCode`, `JournalTypeName`, `NumberPrefix`, `RequiresApproval`, `IsSystemType`, `IsActive`, `HasJournals`, `CreateDateTime` |
| `JournalTypeOptionResponse` | Option | `Id`, `JournalTypeCode`, `JournalTypeName`, `NumberPrefix`, `RequiresApproval` |
| `CreateJournalTypeRequest` | Create | `JournalTypeCode`, `JournalTypeName`, `NumberPrefix` |
| `UpdateJournalTypeRequest` | Update | `JournalTypeCode`, `JournalTypeName`, `NumberPrefix`, `IsActive` |
| `JournalTypeSeedResponse` | Response | `Inserted`, `Skipped`, `SkippedReason?`, `Items` |

> `RequiresApproval` **tidak dapat dikirim** pada Create maupun Update — dikunci `true` oleh
> `ACC-TD-019`. Ia hanya muncul sebagai keluaran. Begitu pula `IsSystemType`, yang hanya lahir
> dari data master awal.

### Journal Management

| Nama class | Jenis | Field |
|---|---|---|
| `JournalPagedQuery` | Query | `PageNumber`, `PageSize`, `LegalEntityId?`, `DateFrom?`, `DateTo?`, `JournalTypeId?`, `JournalStatus?`, `Search?`, `SortBy?`, `SortDirection?` |
| `JournalListResponse` | Response | `Id`, `JournalNumber`, `AccountingDate`, `JournalTypeId`, `JournalTypeName`, `Description`, `JournalStatus`, `TotalDebit`, `TotalCredit` |
| `JournalDetailResponse` | Response | `Id`, `LegalEntityId`, `JournalNumber`, `JournalTypeId`, `JournalTypeCode`, `JournalTypeName`, `AccountingPeriodId`, `PeriodCode`, `DocumentNumber?`, `DocumentDate?`, `AccountingDate`, `Description`, `JournalStatus`, `TotalDebit`, `TotalCredit`, `IsBalanced`, `SubmittedBy?`, **`SubmittedByName?`**, `SubmittedAt?`, `ApprovedBy?`, **`ApprovedByName?`**, `ApprovedAt?`, `PostedBy?`, **`PostedByName?`**, `PostedAt?`, `RejectionReason?`, `ReversalOfJournalId?`, `ReversalOfJournalNumber?`, `CorrectionType?`, `CreateDateTime`, `CreateBy`, `Lines`, `Approvals`, `AvailableActions` |
| `JournalLineResponse` | Response | `Id`, `LineNumber`, `AccountId`, `AccountCode`, `AccountName`, `CostCenterId?`, `CostCenterName?`, `Description?`, `DebitAmount`, `CreditAmount` |
| `JournalApprovalResponse` | Response | `ApprovalAction`, `ActionBy`, **`ActionByName?`**, `ActionAt`, `Reason?` |
| `CreateJournalRequest` | Create | `LegalEntityId`, `JournalTypeId`, `DocumentNumber?`, `DocumentDate?`, `AccountingDate`, `Description`, `Lines` |
| `UpdateJournalRequest` | Update | Sama dengan `CreateJournalRequest` **tanpa** `LegalEntityId` |
| `CreateJournalLineRequest` | Create | `LineNumber`, `AccountId`, `CostCenterId?`, `Description?`, `DebitAmount`, `CreditAmount` |
| `RejectJournalRequest` | Status | `Reason` |
| `ReverseJournalRequest` | Status | `CorrectionType?`, `Reason`, `AccountingDate?`, `AdjustmentLines` |

> **`ActionByName` dan ketiga `…ByName` ditambahkan `ACC-API-0.5`** (`BE-ACC-015`, menutup
> `ACC-GAP-011`). Sebelumnya hanya `Guid` yang tersedia, sehingga layar rincian tidak dapat
> menjawab *"siapa menyetujui"* — padahal itu alasan riwayat persetujuan ada.
>
> Keempatnya **tidak dipersistensi**: nama diambil dari `AspNetUsers` saat baca, dalam satu
> kueri batch per jurnal. Menyimpannya pada baris riwayat melanggar `QBE-ENT-003` dan akan basi
> begitu pengguna berganti nama. Nilainya `null` bila aktornya belum ada — misalnya
> `ApprovedByName` pada jurnal yang belum disetujui.

### Accounting Period

| Nama class | Jenis | Field |
|---|---|---|
| `AccountingPeriodPagedQuery` | Query | `PageNumber`, `PageSize`, `LegalEntityId?`, `FiscalYear?`, `PeriodStatus?`, `SortDirection?` |
| `AccountingPeriodResponse` | Response | `Id`, `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate`, `PeriodStatus`, `PeriodName`, `ClosedBy?`, `ClosedAt?`, `ReopenedBy?`, `ReopenedAt?`, `LastReasonNote?`, `AcceptedJournalTypeCodes` |
| `GenerateAccountingPeriodRequest` | Create | `LegalEntityId`, `FiscalYear` |
| `ClosePeriodRequest` | Status | `Permanent`, `Reason?` |
| `ReopenPeriodRequest` | Status | `Reason` |

> `ClosePeriodRequest` memakai **`Permanent` bertipe `bool`**, bukan `CloseType`. Daftar
> sebelumnya keliru.
>
> `AccountingPeriodResponse` **tidak memuat `AvailableActions`** — inilah `ACC-GAP-010` yang
> menahan acceptance (4) `FE-ACC-004`. Belum diputuskan owner, dan **tidak** diubah di sini.

### General Ledger

| Nama class | Jenis | Field |
|---|---|---|
| `LedgerMovementQuery` | Query | `PageNumber`, `PageSize`, `LegalEntityId`, `AccountId`, `DateFrom?`, `DateTo?` |
| `LedgerMovementResponse` | Response | `AccountingDate`, `JournalNumber`, `LineNumber`, `Description`, `DebitAmount`, `CreditAmount`, `RunningBalance` |
| `TrialBalanceQuery` | Query | `LegalEntityId`, `PeriodCode` |
| `TrialBalanceResponse` | Response | `PeriodCode`, `PeriodName`, `Rows`, `TotalDebit`, `TotalCredit`, `IsBalanced` |
| `TrialBalanceRowResponse` | Response | `AccountId`, `AccountCode`, `AccountName`, `OpeningBalance`, `TotalDebit`, `TotalCredit`, `ClosingBalance` |
| `AccountBalanceResponse` | Response | `AccountId`, `AccountCode`, `AccountName`, `PeriodCode`, `PeriodName`, `OpeningBalance`, `TotalDebit`, `TotalCredit`, `ClosingBalance` |

### Catatan yang tetap berlaku

`RequiresCostCenter` pada DTO akun **diturunkan** dari `AccountType == Expense`, bukan dibaca
dari kolom tabel. Ia disertakan agar frontend tahu kapan harus mewajibkan pengisian Cost Center
tanpa perlu menghafal aturannya sendiri.

`AvailableActions` pada `JournalDetailResponse` berisi daftar tindakan yang boleh dilakukan
pengguna saat itu, dihitung backend dari status jurnal, hak akses, dan aturan `ACC-DEC-016`.
Frontend menampilkan tombol berdasarkan daftar ini — bukan menghitung sendiri. Backend tetap
memeriksa ulang saat tindakannya benar-benar dijalankan.

### Ringkasan selisih yang diperbaiki ratifikasi ini

| # | Selisih | Kelompok |
|---:|---|---|
| 1 | Seluruh nama berakhiran `Dto` → `Request`/`Response`/`Query` | Semua |
| 2 | `RequiresApproval` dicabut dari Create/Update | Journal Type |
| 3 | `UpdateJournalTypeRequest.IsActive` ditambahkan | Journal Type |
| 4 | `HasJournals`, `CreateDateTime` ditambahkan | Journal Type |
| 5 | `JournalTypeOptionResponse` + `NumberPrefix`, `RequiresApproval` | Journal Type |
| 6 | `JournalTypeSeedResponse` sebelumnya tidak terdaftar sama sekali | Journal Type |
| 7 | `ChartOfAccountListResponse` + `LegalEntityId`, `NormalBalance`, `ParentAccountId`, `ParentAccountCode` | COA |
| 8 | `ChartOfAccountDetailResponse` mewarisi List + `EffectiveStartDate`, `HasChildAccounts`, `HasPostedJournalLines`, `CreateDateTime` | COA |
| 9 | `ChartOfAccountTreeResponse` + `AccountType`, `NormalBalance`, `AccountLevel`, `IsActive` | COA |
| 10 | `ChartOfAccountOptionResponse` + `NormalBalance` | COA |
| 11 | `AccountLevel` ditambahkan pada Create dan Update | COA |
| 12 | `NormalBalance` **dihapus** dari Update — tidak dapat diubah | COA |
| 13 | `EffectiveStartDate` ditambahkan pada Update | COA |
| 14 | `JournalPagedQuery` + `SortBy`, `SortDirection` | Journal |
| 15 | `JournalListResponse` + `JournalTypeId` | Journal |
| 16 | `JournalDetailResponse` dijabarkan penuh — 15 field sebelumnya tidak tercantum | Journal |
| 17 | `JournalLineResponse` + `Id` | Journal |
| 18 | `ActionByName` **tidak ada**; yang ada `ActionBy` bertipe `Guid` — `ACC-GAP-011` | Journal |
| 19 | `AccountingPeriodPagedQuery` + `SortDirection` | Period |
| 20 | `AccountingPeriodResponse` + `LegalEntityId`, `PeriodName`, `ClosedBy`, `ReopenedBy`, `AcceptedJournalTypeCodes` | Period |
| 21 | `ClosePeriodRequest` memakai `Permanent: bool`, bukan `CloseType` | Period |
| 22 | `LedgerMovementResponse` + `LineNumber` | GL |
| 23 | `TrialBalanceResponse` + `PeriodName`; `TrialBalanceRowResponse` + `AccountId` | GL |
| 24 | `AccountBalanceResponse` + `AccountId`, `PeriodName` | GL |

`ACC-GAP-004` mencatat lima selisih. Pemeriksaan penuh terhadap source menemukan **24**.


---

# PHASE 2 (`ACC-PH-006`) — Rencana, belum tersedia

| Field | Nilai |
|---|---|
| `contract_version` | `ACC-API-0.10` |
| `last_changed_in` | `ACC-API-0.10` — 11 September 2026, penyelarasan grup Recurring Journal dengan `RecurringJournalController`: hak akses `activate`/`deactivate` menjadi `RecurringJournal : Activate`, empat bidang ringkasan, dan label ketersediaan. Sebelumnya `0.9` — 10 September 2026, penyelarasan grup Accounting Period dengan `AccountingPeriodController` yang sudah berdiri: base URL `periods` (bukan `accounting-periods`), hak akses `AccountingPeriod` (bukan `Period`), endpoint `GET /{id}/closing-history`, dan empat bidang keadaan daftar periksa. Ditambah `ACC-DEC-070`, peringatan keenam. Sebelumnya `0.8` (`ACC-DEC-060`, `CorrelationId` dan `CausationId` sebagai bidang wajib ke-11 dan ke-12), `0.7` (`ACC-DEC-058`, aturan posting daftar baris), dan `0.6` (33 endpoint Phase 2) |
| Amandemen menunggu ratifikasi | **`ACC-API-0.11` (usulan) — 11 September 2026.** Lima perubahan: (1) grup **Reconciliation** dicatat untuk pertama kali — `GET /reconciliation/gl-balances`; (2) `ChartOfAccountOptionResponse` bertambah `IsControlAccount`, dan `UpdateChartOfAccountRequest.IsControlAccount` dicatat sebagai `bool?`; (3) `422` control account pada grup Journal — Simpan, Ubah, Ajukan, dan penyesuaian `JP` (`ACC-DEC-064`, `ACC-DEC-072`); (4) `422` control account pada grup Recurring Journal — Tambah, Ubah, Aktifkan (`ACC-DEC-073`); (5) penegasan bahwa `POST /journals/{id}/reverse` yang berhasil menjawab **`200`**, bukan `201` — perilaku sejak `BE-ACC-013`, dituliskan eksplisit atas keputusan Rizki 11 September 2026 (Skenario 6 `BE-ACC-P2-012`); kode tidak diubah. **Status `approved` di bawah belum diubah** — menunggu ratifikasi Rizki |
| Status | **`approved`** — Rizki, 11 September 2026 |
| Penyesuaian atas keputusan owner | **`ACC-API-0.12` — approved Rizki, 24 September 2026 (`GATE-DESAIN-0924`).** Empat perubahan, seluruhnya menuliskan keputusan owner yang sudah `approved` sehingga — mengikuti preseden `ACC-DEC-074` — **tidak menunggu ratifikasi `0.11`**: (1) isi `AccountingEventReceiptDto` dan bentuknya yang sama pada `201`/`200`/`422` (`ACC-DEC-085`); (2) penjurnalan seketika dengan `201` tanpa nomor jurnal saat gangguan teknis (`ACC-DEC-084`); (3) contoh `JASA_MEDIS` dipindah dari `PENGAKUAN-PIUTANG` ke `PENGAKUAN-HUTANG-DOKTER` (`ACC-DEC-086`); (4) bidang opsional `SubledgerBalance` untuk pesan saldo subledger (`ACC-DEC-087`). Label ketersediaan grup Accounting Event tetap **Rencana (belum tersedia)** |
| Penyesuaian atas keputusan owner (2) | **`ACC-API-0.13` — approved Rizki, 28 September 2026 (`GATE-DESAIN-0928`).** Menuliskan `ACC-DEC-107`..`114` untuk `BE-ACC-P2-014`: (1) endpoint baru `GET /reconciliation/subledger-comparison`; (2) penghalang keempat `SUBLEDGER_RECONCILIATION` pada daftar periksa penutupan; (3) `409` rekonsiliasi pada `submit-closing`; (4) `409` rekonsiliasi pada `POST /periods/{id}/close` ber-`Permanent = true` — **mengubah perilaku endpoint MVP yang sudah berdiri**; (5) aturan arah tanda `Amount` dan tanggal cut-off pada pesan saldo (`ACC-DEC-109`, `110`) — tanpa perubahan validasi penerimaan. Pembacaan endpoint Reconciliation tidak dicatat `LoggerService` (`ACC-DEC-115`). Label ketersediaan tetap **Rencana (belum tersedia)** sampai `BE-ACC-P2-014` dibangun |
| `approved_by` / `approved_at` | Rizki / 11 September 2026 (ratifikasi `ACC-API-0.10`); sebelumnya Rizki / 10 September 2026 (`ACC-API-0.9`) dan Rizki / 8 September 2026 (`ACC-API-0.8`) |
| `input_revision` | `00-interview-decisions.md@6`, `02-backend-architecture.md@4`, `evidence/09` `ACC-DOMAIN-P2-0.1` |
| Traceability | `ACC-DEC-044` sampai `ACC-DEC-057`, ditambah `ACC-DEC-065` dan `ACC-DEC-070` |
| Dampak kompatibilitas | Seluruhnya endpoint **baru**, ditambah **lima endpoint baru** pada grup Accounting Period yang sudah ada. **Nol endpoint existing berubah bentuk maupun rusak** |

**Sebagian besar endpoint di bawah berlabel `Rencana (belum tersedia)`.** Jangan menyangka yang
berlabel demikian sudah bisa dipakai.

**Kecualinya grup Accounting Period.** Kelima endpoint barunya — `closing-checklist`,
`closing-history`, `submit-closing`, `approve-closing`, `reject-closing` — **sudah berdiri** lewat
`BE-ACC-P2-005` dan `BE-ACC-P2-006`, dan labelnya sudah diperbarui pada bagiannya. Kalimat
sebelumnya berbunyi "tidak satu pun sudah berdiri di `02c3219`", benar saat ditulis dan sudah
tidak benar sejak kedua task itu selesai.

Grup Recurring Journal (`ACC-API-0.10`) dan Reconciliation (usulan `ACC-API-0.11`) juga sudah
berdiri; labelnya tercatat pada bagian masing-masing.

Amplop respons tetap `ApiResponse<T>`, daftar berhalaman tetap `PagedResult<T>`, sama seperti MVP.

## Corporate / Accounting / Accounting Event

`[Tags("Corporate - Accounting - Accounting Event")]`
Base URL: `api/v1/corporate/accounting/accounting-events` — **Rencana (belum tersedia)**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar kejadian berhalaman, dapat disaring per status, jenis kejadian, periode, dan badan hukum | `AccountingEvent : Read` | `AccountingEventPagedQuery` | `ApiResponse<PagedResult<AccountingEventListDto>>` |
| `GET` | `/{id}` | Rincian satu kejadian beserta seluruh riwayat percobaannya dan jurnal yang dihasilkan | `AccountingEvent : Read` | — | `ApiResponse<AccountingEventDetailDto>` |
| `GET` | `/summary` | Jumlah kejadian per status, untuk penanda angka pada menu (`ACC-DEC-057`) | `AccountingEvent : Read` | `legalEntityId` pada query | `ApiResponse<AccountingEventSummaryDto>` |
| `POST` | `/` | **Menerima satu kejadian keuangan dari Finance.** Inilah pintu masuk Phase 2 | `AccountingEvent : Receive` | `ReceiveAccountingEventRequest` | `ApiResponse<AccountingEventReceiptDto>` |
| `POST` | `/{id}/retry` | Mencoba ulang kejadian berstatus Gagal secara manual | `AccountingEvent : Retry` | — | `ApiResponse<AccountingEventDetailDto>` |
| `PATCH` | `/{id}/ignore` | Menandai kejadian Gagal sebagai Diabaikan; **alasan tertulis wajib** | `AccountingEvent : Ignore` | `IgnoreAccountingEventRequest` | `ApiResponse<AccountingEventDetailDto>` |

Arti kode status bagi pengguna:

- `200` — permintaan berhasil.
- `201` — kejadian baru diterima dan dicatat.
- `200` **pada `POST /` untuk kejadian yang sudah pernah diterima** — ini bukan kesalahan.
  Sistem mengembalikan nomor jurnal yang sama tanpa membuat jurnal baru (`ACC-DEC-035`).
- `400` — pesan tidak memuat kedua belas bidang wajib (`ACC-DEC-048` dan `ACC-DEC-060`), atau nilainya tidak masuk akal.
- `403` — pengguna tidak berhak, atau badan hukum yang dituju bukan haknya.
- `404` — kejadian tidak ditemukan.
- `409` — mata uang bukan rupiah (`ACC-DEC-020`), atau kejadian hendak diabaikan padahal statusnya
  bukan Gagal.
- `422` — kejadian sah tetapi jenisnya belum punya aturan posting, **atau kode jenisnya belum
  terdaftar sama sekali**. Kejadian tetap tercatat berstatus **Tertahan** beserta kode jenis
  aslinya, dan **tidak ada jurnal yang dibuat** (`ACC-DEC-046`, `ACC-DEC-075`).

### Kenapa `POST /` mengembalikan `200` untuk kiriman ulang, bukan `409`

Ini sengaja, dan mudah salah dirancang. Finance yang mengirim ulang karena jaringan putus
**bukan** sedang melakukan kesalahan — ia sedang memastikan pesannya sampai. Menjawab `409` akan
membuat Finance menganggap pengirimannya gagal lalu mencoba lagi tanpa henti. Menjawab `200`
beserta nomor jurnal yang sama membuat Finance tahu pesannya **sudah diterima dan sudah dibukukan**.

**Contohnya.** `EVT-100` dikirim tiga kali. Kiriman pertama menjawab `201` dan nomor jurnal
`JU/2026/09/00042`. Kiriman kedua dan ketiga menjawab `200` dengan nomor jurnal yang sama persis.
Buku besar tetap berisi satu catatan.

### Kapan jurnal dibuat — `ACC-DEC-084` *(`ACC-API-0.12`)*

Seketika di dalam request `POST /`, dengan penjadwal sebagai cadangan:

1. Validasi pesan. Gagal → `400` atau `409`; tidak ada yang tersimpan.
2. Simpan kejadian berstatus `Diterima`, lalu **commit**.
3. Cocokkan aturan posting dan buat jurnal.

| Hasil langkah 3 | Status kejadian | Balasan |
|---|---|---|
| Jurnal terbentuk | `Terjurnal` | `201` + `JournalNumber` |
| Kode belum terdaftar, aturan belum ada, komponen tidak dikenal | `Tertahan` | `422` + `HoldReasonCode` |
| Gangguan teknis | Tetap `Diterima` | `201` **tanpa** `JournalNumber`; `AccAccountingEventSchedulerHostedService` mencoba ulang sampai 3 kali, lalu `Gagal` (`ACC-DEC-049`) |

Kiriman ulang dijawab `200` dengan **keadaan terkini**. Jadi bila penjadwal sudah berhasil, kiriman
ulang membawa nomor jurnalnya; bila belum, `JournalNumber` tetap kosong dan statusnya tetap
`Diterima`.

### Isi `AccountingEventReceiptDto` — `ACC-DEC-085` *(`ACC-API-0.12`)*

Dipakai pada `201`, `200`, dan `422`. Balasan `400`, `403`, `409`, dan `422` karena badan hukum tidak ditemukan
**tidak** membawanya, karena kejadiannya tidak tersimpan.

| Bidang | Tipe | Selalu terisi | Keterangan |
|---|---|:---:|---|
| `AccountingEventId` | `Guid` | Ya | `AccAccountingEvent.Id`. Rujukan tanda terima; Finance menyimpannya sebagai `AccountingReceiptNumber` |
| `EventNumber` | `string` | Ya | Gema dari pesan |
| `EventStatus` | `string` | Ya | `Diterima`, `Terjurnal`, `Tertahan`, atau `Tercatat` (pesan saldo subledger). Kiriman ulang `200` dapat juga membaca `Gagal` atau `Diabaikan`. *(`ACC-API-0.16`, approved Rizki 30 September 2026, `GATE-DESAIN-0930` — penyelarasan dengan source, bukan perilaku baru:)* balasan `201` pesan saldo dapat juga membaca `Gagal` bila rinciannya lolos pemeriksaan awal tetapi tidak dapat dicatat saat diproses — `AccAccountingEventService.BalasKejadianBaru` |
| `JournalNumber` | `string?` | Tidak | Hanya bila `Terjurnal`. Finance menyimpannya sebagai `AccountingJournalNumber`. *(`ACC-API-0.16`:)* nomor ini dapat berganti bila draft hasil kejadian dihapus lalu dicoba ulang (`ACC-DEC-116`); kiriman ulang membaca nomor yang berlaku saat itu. Rujukan yang tetap adalah `AccountingEventId` |
| `AccountingPeriodCode` | `string?` | Tidak | Periode tempat jurnal jatuh, bentuk `YYYY-MM`. Bisa berbeda dari `AccountingDate` bila periodenya sudah tertutup (`ACC-DEC-047`) |
| `HoldReasonCode` | `string?` | Tidak | Hanya bila `Tertahan`: `EVENT_TYPE_NOT_REGISTERED`, `POSTING_RULE_MISSING`, `COMPONENT_UNMAPPED`, `COMPONENT_MISSING` |
| `ReceivedAt` | `timestamptz` | Ya | Waktu kejadian pertama kali diterima |

**Contoh `201` yang terjurnal:**

```json
{
  "AccountingEventId": "9c4e1a7b-2d3f-4e5a-8b6c-7d8e9f0a1b2c",
  "EventNumber": "EVT-100",
  "EventStatus": "Terjurnal",
  "JournalNumber": "JU/2026/09/00042",
  "AccountingPeriodCode": "2026-09",
  "HoldReasonCode": null,
  "ReceivedAt": "2026-09-08T10:15:03+07:00"
}
```

**Contoh `422` yang tertahan:**

```json
{
  "AccountingEventId": "5b0f7a9e-3c21-4d8e-9f10-2a7c6b5d4e31",
  "EventNumber": "EVT-210",
  "EventStatus": "Tertahan",
  "JournalNumber": null,
  "AccountingPeriodCode": null,
  "HoldReasonCode": "POSTING_RULE_MISSING",
  "ReceivedAt": "2026-11-03T09:12:44+07:00"
}
```

## Corporate / Accounting / Master Data / Event Type

`[Tags("Corporate - Accounting - Master Data - Event Type")]`
Base URL: `api/v1/corporate/accounting/event-types` — **Rencana (belum tersedia)**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar jenis kejadian berhalaman | `EventType : Read` | `EventTypePagedQuery` | `ApiResponse<PagedResult<EventTypeListDto>>` |
| `GET` | `/{id}` | Rincian satu jenis kejadian | `EventType : Read` | — | `ApiResponse<EventTypeDetailDto>` |
| `GET` | `/options` | Daftar ringkas jenis kejadian aktif, untuk isian pilihan pada form aturan posting | `EventType : Read` | `search` pada query | `ApiResponse<List<EventTypeOptionDto>>` |
| `POST` | `/` | Menambah jenis kejadian | `EventType : Create` | `CreateEventTypeRequest` | `ApiResponse<EventTypeDetailDto>` |
| `PUT` | `/{id}` | Mengubah nama dan modul asal | `EventType : Update` | `UpdateEventTypeRequest` | `ApiResponse<EventTypeDetailDto>` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan jenis kejadian | `EventType : Update` | — | `ApiResponse<EventTypeDetailDto>` |

`409` muncul bila kode jenis kejadian sudah dipakai, atau bila jenis hendak dinonaktifkan padahal
masih ada aturan posting aktif yang memakainya.

> **Usulan `ACC-API-0.12` — 24 September 2026 (`ACC-DEC-087`).** `CreateEventTypeRequest`,
> `UpdateEventTypeRequest`, `EventTypeListDto`, dan `EventTypeDetailDto` bertambah **`EventKind`**
> (`Transaksi` / `SaldoSubledger`, bawaan `Transaksi`). `PUT` yang mengubah `EventKind` pada jenis
> yang sudah punya kejadian ditolak `409` — "Jenis perlakuan tidak dapat diubah karena jenis ini
> sudah dipakai kejadian." Grup ini **sudah berdiri** (`BE-ACC-P2-017`), sehingga penambahan ini
> adalah perubahan pada endpoint yang ada: kompatibel ke belakang, karena permintaan tanpa
> `EventKind` tetap diterima sebagai `Transaksi`.

> **`ACC-API-0.14` — approved Rizki, 28 September 2026 bersama roadmap backend revisi 6 (`ACC-DEC-096`).** (1) `EventTypeOptionDto` (di kode: `EventTypeOptionResponse`) bertambah **`EventKind`**
> (angka), supaya form aturan posting dapat menyaring jenis Saldo Subledger; aditif, butir dan
> urutannya tidak berubah. (2) `PUT /{id}` yang mengubah `EventKind` menjadi `SaldoSubledger`
> saat jenis itu masih punya aturan posting aktif ditolak **`409`** — "Jenis kejadian ini masih
> punya aturan posting aktif. Nonaktifkan aturannya lebih dahulu." Dibangun `BE-ACC-P2-030`.

## Corporate / Accounting / Master Data / Posting Rule

`[Tags("Corporate - Accounting - Master Data - Posting Rule")]`
Base URL: `api/v1/corporate/accounting/posting-rules` — **Rencana (belum tersedia)**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar aturan posting berhalaman, disaring per badan hukum dan jenis kejadian | `PostingRule : Read` | `PostingRulePagedQuery` | `ApiResponse<PagedResult<PostingRuleListDto>>` |
| `GET` | `/{id}` | Rincian satu aturan posting | `PostingRule : Read` | — | `ApiResponse<PostingRuleDetailDto>` |
| `POST` | `/` | Menambah aturan posting | `PostingRule : Create` | `CreatePostingRuleRequest` | `ApiResponse<PostingRuleDetailDto>` |
| `PUT` | `/{id}` | Mengubah jenis jurnal, perlakuan, dan seluruh baris aturan (akun, sisi, komponen, cost center). Baris dikirim utuh | `PostingRule : Update` | `UpdatePostingRuleRequest` | `ApiResponse<PostingRuleDetailDto>` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan aturan posting | `PostingRule : Update` | — | `ApiResponse<PostingRuleDetailDto>` |

`409` muncul bila jenis kejadian itu sudah punya aturan aktif pada badan hukum yang sama, atau
bila ada baris berakun dari badan hukum yang berbeda, atau bila aturannya tidak akan pernah seimbang.
`422` muncul bila akun yang ditunjuk bukan akun yang menerima transaksi (`ACC-DEC-022`).

> **Penyesuaian 14 September 2026 — `ACC-DEC-074`, disetujui owner.** `CreatePostingRuleRequest`
> dan `UpdatePostingRuleRequest` memuat **`JournalTypeId`** wajib, dan `PostingRuleDetailDto`
> mengembalikannya. Kalimat `PUT` sebelumnya — "mengubah akun debit, akun kredit" — tertinggal dari
> `ACC-DEC-058` yang mengganti sepasang akun menjadi daftar baris, dan kini dibetulkan. Penyesuaian
> ini **tidak** menunggu ratifikasi usulan `ACC-API-0.11`, karena dasarnya keputusan owner yang
> sudah `approved`, dan grup ini masih `Rencana (belum tersedia)`.

> **`ACC-API-0.14` — approved Rizki, 28 September 2026 bersama roadmap backend revisi 6 (`ACC-DEC-096`).** `POST /` dan `PUT /{id}` yang menunjuk jenis kejadian ber-`EventKind = SaldoSubledger`
> ditolak **`422`** — "Jenis kejadian {kode} berperlakuan Saldo Subledger. Pesan saldo tidak
> pernah menjadi jurnal, sehingga tidak memerlukan aturan posting." Berlaku juga untuk aturan lama
> yang sudah berjenis saldo: satu-satunya tindakan yang diterima adalah `PATCH /{id}/deactivate`.
> Kodenya `422`, sama dengan akun induk: data yang ditunjuk ada, tetapi tidak cocok untuk aturan
> posting. Dibangun `BE-ACC-P2-030`.

## Corporate / Accounting / Recurring Journal

`[Tags("Corporate / Accounting / Recurring Journal")]`
Base URL: `api/v1/corporate/accounting/recurring-journals` — kedelapan endpoint **sudah berdiri**
lewat `BE-ACC-P2-007` dan `BE-ACC-P2-008`, terbukti `RecurringJournalController` pada `rizkiG`

> **Diratifikasi Rizki, 11 September 2026 — `ACC-API-0.10`.** Hak akses `activate` dan `deactivate`
> diubah dari `RecurringJournal : Update` menjadi **`RecurringJournal : Activate`**, empat bidang
> ringkasan dicatat, dan label ketersediaan diperbarui. **Untuk ketiganya yang benar adalah kode,
> bukan dokumen ini** — delta hak aksesnya sudah dicatat laporan `BE-ACC-P2-007` sejak
> 10 September, hanya belum pernah menyeberang ke kontrak.

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar template berhalaman | `RecurringJournal : Read` | `RecurringJournalPagedQuery` | `ApiResponse<PagedResult<RecurringJournalListDto>>` |
| `GET` | `/{id}` | Rincian template beserta barisnya | `RecurringJournal : Read` | — | `ApiResponse<RecurringJournalDetailDto>` |
| `GET` | `/{id}/runs` | Riwayat penerbitan template per periode beserta jurnal yang dihasilkan | `RecurringJournal : Read` | — | `ApiResponse<List<RecurringJournalRunDto>>` |
| `POST` | `/` | Menambah template beserta barisnya. Template baru **selalu lahir tidak aktif** | `RecurringJournal : Create` | `CreateRecurringJournalRequest` | `ApiResponse<RecurringJournalDetailDto>` |
| `PUT` | `/{id}` | Mengubah template beserta barisnya | `RecurringJournal : Update` | `UpdateRecurringJournalRequest` | `ApiResponse<RecurringJournalDetailDto>` |
| `PATCH` | `/{id}/activate` | Mengaktifkan template | **`RecurringJournal : Activate`** | — | `ApiResponse<RecurringJournalDetailDto>` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan template | **`RecurringJournal : Activate`** | — | `ApiResponse<RecurringJournalDetailDto>` |
| `POST` | `/{id}/generate` | Menerbitkan jurnal draft untuk satu periode secara manual, di luar jadwal | `RecurringJournal : Generate` | `GenerateRecurringJournalRequest` | `ApiResponse<RecurringJournalRunDto>` |

`400` muncul bila total debit dan kredit baris template tidak sama, bila satu baris berisi debit
**dan** kredit sekaligus, atau bila baris berakun beban tidak menyebut unit biaya.
`409` muncul bila template sudah pernah terbit untuk periode yang diminta — inilah penjaga terbit
ganda — dan juga saat **mengaktifkan** template yang barisnya sudah tidak sah lagi (akun
dinonaktifkan, unit biaya dipindah, atau jenis jurnal dimatikan sesudah template tersimpan).
`422` muncul bila periode yang dituju tidak menerima pencatatan.

> **Usulan `ACC-API-0.11` — 11 September 2026 (`ACC-DEC-073`).** `422` juga muncul pada `POST /`,
> `PUT /{id}`, dan `PATCH /{id}/activate` bila ada baris template yang menunjuk control account,
> dengan pesan yang menyebut akunnya. Pada `activate` kodenya **`422`, bukan `409`** seperti baris
> tidak sah lainnya: ini aturan control account yang sama dengan bagian 3b `validation-matrix.md`,
> dan satu aturan dijawab satu kode di setiap jalurnya. `POST /{id}/generate` dan penjadwal
> **tidak** memeriksanya ulang.

### Hak akses `Activate` terpisah dari `Update`

Bagian ini sebelumnya menulis `RecurringJournal : Update` untuk `activate` dan `deactivate`.
Implementasinya memakai **`RecurringJournal : Activate`**, didaftarkan `[AccessAction]` sebagai
aksi tersendiri di layar Akses Role.

Pemisahannya disengaja: mengaktifkan template jauh lebih berat daripada menyuntingnya. Template
aktif mulai **menulis ke buku besar** pada siklus penjadwal berikutnya, sedangkan menyunting
template yang tidak aktif belum berakibat apa pun. Karena itu keduanya boleh dipegang orang yang
berbeda.

Akibatnya bagi pemasangan: hak `Activate` **harus dicentang tersendiri**. Peran yang hanya punya
`Update` dapat menyunting template tetapi mendapat `403` saat mengaktifkannya.

### Empat bidang ringkasan di luar daftar DTO semula

| Bidang | Letak | Arti |
|---|---|---|
| `LineCount` | daftar | Jumlah baris template |
| `TotalAmount` | daftar | Total nilai debit template |
| `RunCount` | daftar | Berapa kali template pernah terbit. Membedakan template yang belum pernah terbit dari yang rutin terbit |
| `IsBalanced` | rincian | Apakah total debit sama dengan total kredit, dihitung backend |

## Corporate / Accounting / Accounting Period — lima endpoint baru

`[Tags("Corporate - Accounting - Accounting Period")]`
Base URL: `api/v1/corporate/accounting/periods` — grup **sudah ada**; kelima baris di bawah
**sudah berdiri**, terbukti `AccountingPeriodController` pada `rizkiG`

> **Diratifikasi Rizki, 10 September 2026 — `ACC-API-0.9`.** Empat perbaikan pada grup ini: base
> URL `accounting-periods` menjadi `periods`, nama hak akses `Period` menjadi `AccountingPeriod`,
> penambahan `GET /{id}/closing-history`, dan penambahan empat bidang keadaan pada
> `PeriodClosingChecklistDto`. **Untuk keempatnya yang benar adalah kode, bukan dokumen ini.**
> Rinciannya di bawah tabel.

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/{id}/closing-checklist` | Daftar penghalang dan peringatan penutupan, **dihitung saat diminta** | `AccountingPeriod : Read` | — | `ApiResponse<PeriodClosingChecklistDto>` |
| `GET` | `/{id}/closing-history` | Riwayat tindakan penutupan satu periode — ajukan, setujui, tolak — berurut menaik. Barisnya **tidak pernah diubah maupun dihapus** | `AccountingPeriod : Read` | — | `ApiResponse<List<PeriodClosingApprovalDto>>` |
| `POST` | `/{id}/submit-closing` | Accounting Manager mengajukan penutupan periode | `AccountingPeriod : Close` | `SubmitPeriodClosingRequest` | `ApiResponse<AccountingPeriodDetailDto>` |
| `POST` | `/{id}/approve-closing` | **`Accounting Director`** menyetujui penutupan | `AccountingPeriod : Approve` | `ApprovePeriodClosingRequest` | `ApiResponse<AccountingPeriodDetailDto>` |
| `POST` | `/{id}/reject-closing` | Penyetuju menolak pengajuan; alasan tertulis wajib | `AccountingPeriod : Approve` | `RejectPeriodClosingRequest` | `ApiResponse<AccountingPeriodDetailDto>` |

`409` pada `submit-closing` muncul bila masih ada penghalang `ACC-DEC-051` beserta perluasannya
`ACC-DEC-065`: jurnal belum disahkan, kejadian keuangan gagal, atau shift kasir belum ditutup.

**`ACC-API-0.13` — penghalang keempat dan penutupan permanen.** `409` pada
`submit-closing` juga muncul bila **rekonsiliasi saldo subledger belum bersih** (`ACC-DEC-076`,
`111`), dengan pesan "Rekonsiliasi saldo subledger periode September 2026 belum bersih: 1 control
account belum menerima saldo subledger, 1 berselisih." Endpoint MVP `POST /{id}/close` dengan
`Permanent = true` (`SoftClosed` → `Closed`) **kini juga dapat menjawab `409`** karena alasan yang
sama: "Periode September 2026 belum dapat ditutup permanen: rekonsiliasi saldo subledger belum
bersih — …". `approve-closing` dan `close` ber-`Permanent = false` **tidak** memeriksanya. Periode
sebelum titik mulai rekonsiliasi (`ACC-DEC-107`) tidak pernah ditolak karena alasan ini.
`403` pada `approve-closing` muncul bila penyetujunya adalah orang yang mengajukan — penerapan
ulang prinsip empat mata `ACC-DEC-016`.

### Base URL grup ini adalah `periods`, bukan `accounting-periods`

Baris di atas sebelumnya menulis `api/v1/corporate/accounting/accounting-periods`, sementara
bagian MVP dokumen yang sama menulis `api/v1/corporate/accounting/periods` untuk **grup yang sama
persis**. Satu dokumen, dua base URL — dan yang dipakai `[Route(...)]` pada
`AccountingPeriodController` adalah `periods`.

`periods` **tidak dapat ditawar**: ia sudah dipakai sebelas layar Accounting MVP yang berjalan
lewat `accounting-period-slice.jsx`. Mengubah route agar cocok dengan dokumen akan merusak
kesebelasnya sekaligus.

### Nama hak akses grup ini adalah `AccountingPeriod`, bukan `Period`

Bagian Phase 2 sebelumnya menulis `Period : Read`, `Close`, dan `Approve`. Implementasinya
`AccountingPeriod : ...`, sama seperti bagian MVP.

Ini pun bukan pilihan: argumen pertama `[AccessPermission]` **wajib** sama dengan `ControllerName`
pada controller yang bersangkutan, dan `ControllerName`-nya `"AccountingPeriod"`. Nama `Period`
menghasilkan `403` permanen yang **tidak dapat diperbaiki dari layar Akses Role** — hak yang
dicari tidak pernah ada untuk diberikan.

### Empat bidang keadaan pada `PeriodClosingChecklistDto`

Daftar periksa penutupan tidak hanya membawa jumlah; ia juga membawa **apakah setiap butir sudah
sempat diperiksa**. Sebagiannya belum, karena gelombang `P2-1` belum berdiri.

| Bidang | Letak | Tipe | Arti |
|---|---|---|---|
| `State` | tiap butir | `PeriodChecklistItemState` — `Evaluated` atau `NotYetAvailable` | `Evaluated` berarti butir ini benar-benar dihitung. `NotYetAvailable` berarti **belum dapat diperiksa sama sekali** |
| `UnavailableReason` | tiap butir | `string?` | Diisi **hanya** bila `State` bernilai `NotYetAvailable`: alasannya, beserta gelombang yang akan menyediakannya |
| `IsComplete` | akar respons | `bool` | Benar hanya bila **seluruh** butir sudah dapat diperiksa. Selama `P2-1` belum berdiri, nilainya `false` |
| `NotYetAvailableCount` | akar respons | `int` | Jumlah butir yang belum dapat diperiksa, penghalang maupun peringatan |

**`Count` bernilai `0` pada butir `NotYetAvailable`.** Nol di sana berarti "belum ada yang
memeriksa", bukan "sudah diperiksa dan bersih". Layar yang merender keduanya sama membuat petugas
menutup periode dengan yakin, padahal sebagian penghalangnya tidak pernah dihitung.

Karena itu `CanSubmitClosing` bernilai benar bila tidak ada penghalang **yang sudah diperiksa**
bernilai lebih dari nol — ia **tidak** menjamin seluruh pemeriksaan sudah berjalan. Yang menjamin
itu `IsComplete`.

Bentuk respons **tidak berubah** saat sebuah butir beralih dari `NotYetAvailable` ke `Evaluated`:
`Blockers` selalu berisi **tiga** penghalang (`ACC-DEC-051` + `ACC-DEC-065`) dan `Warnings` selalu
berisi **enam** peringatan (`ACC-DEC-051` + `ACC-DEC-070`), apa pun keadaannya. **Sejak
`ACC-API-0.13`:** `Blockers` menjadi **empat** — butir keempat `SUBLEDGER_RECONCILIATION`
ditambahkan di belakang. Ia `NotYetAvailable` sebelum titik mulai rekonsiliasi (`ACC-DEC-107`) dan
`Evaluated` sesudahnya, dengan `Count` = jumlah control account yang menahan. Rincian bidangnya di
`02-backend-architecture.md` bagian 23.4. Layar tidak perlu
diubah saat gelombang berikutnya menyalakan sebuah butir, dan **tidak boleh** menanam kedua angka
itu di kodenya.

## Corporate / Accounting / Year End Closing

`[Tags("Corporate - Accounting - Year End Closing")]`
Base URL: `api/v1/corporate/accounting/year-end-closing` — **Rencana (belum tersedia)**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/preview` | Pratinjau perhitungan tutup tahun: saldo tiap akun pendapatan dan beban, serta selisih yang akan masuk laba ditahan. **Tidak membuat apa pun** | `YearEndClosing : Read` | `legalEntityId`, `fiscalYear` pada query | `ApiResponse<YearEndClosingPreviewDto>` |
| `POST` | `/generate` | Menyusun jurnal penutup tahun berstatus `Draft` berjenis `JT` | `YearEndClosing : Generate` | `GenerateYearEndClosingRequest` | `ApiResponse<JournalDetailDto>` |

`409` muncul bila masih ada periode tahun itu yang belum tertutup, atau bila jurnal penutup tahun
itu sudah pernah disusun. `422` muncul bila akun laba ditahan belum ditetapkan pada pengaturan
akuntansi.

**Pengesahannya memakai endpoint yang sudah ada**, yaitu `POST /journals/{id}/post`. Tidak ada
jalur pengesahan khusus tutup tahun, karena jurnal penutup adalah jurnal biasa.

## Corporate / Accounting / Master Data / Accounting Configuration

`[Tags("Corporate - Accounting - Master Data - Configuration")]`
Base URL: `api/v1/corporate/accounting/configuration` — **Rencana (belum tersedia)**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/{legalEntityId}` | Menampilkan pengaturan akuntansi satu badan hukum | `AccountingConfiguration : Read` | — | `ApiResponse<AccountingConfigurationDto>` |
| `PUT` | `/{legalEntityId}` | Menetapkan akun laba ditahan | `AccountingConfiguration : Update` | `UpdateAccountingConfigurationRequest` | `ApiResponse<AccountingConfigurationDto>` |

`422` muncul bila akun yang ditunjuk bukan akun berjenis Ekuitas, atau bukan akun yang menerima
transaksi.

## Corporate / Accounting / Reconciliation

`[Tags("Corporate / Accounting / Reconciliation")]`
Base URL: `api/v1/corporate/accounting/reconciliation` — `gl-balances` **sudah berdiri** lewat
`BE-ACC-P2-013`, terbukti `ReconciliationController` pada `rizkiG`

> **Amandemen menunggu ratifikasi — `ACC-API-0.11`, 11 September 2026.** Grup ini belum pernah
> tercatat di kontrak mana pun, padahal endpoint pertamanya sudah berdiri sejak 9 September 2026.
> Kartu `BE-ACC-P2-013` sudah mengantisipasinya sebagai *"delta kontrak, endpoint baru"*, dan
> laporannya mencatatnya menunggu ratifikasi. **Untuk baris `gl-balances` yang benar adalah kode,
> bukan dokumen ini.**

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/gl-balances` | Saldo buku besar seluruh control account satu badan hukum, dihitung **hanya dari baris jurnal `Posted`**, sampai tanggal batas bila diminta. **Tidak menyimpan apa pun** | `AccountingReconciliation : Read` | `ControlAccountBalanceQuery` — `legalEntityId` wajib, `asOfDate` opsional, keduanya pada query | `ApiResponse<ControlAccountBalanceReportResponse>` |
| `GET` | `/subledger-comparison` | **Rencana (belum tersedia), `ACC-API-0.13`.** Perbandingan saldo buku besar dengan saldo subledger per **periode**, beserta selisih dan keadaan per akun — lihat bagian *Sisi subledger* di bawah | `AccountingReconciliation : Read` | `SubledgerComparisonQuery` — `accountingPeriodId` pada query | `ApiResponse<SubledgerComparisonReportResponse>` |

`400` muncul bila `legalEntityId` tidak disebutkan — saldo dua badan hukum tidak boleh tercampur.
`409` muncul dari penjaga badan hukum utama (`ACC-DEC-043`), sama seperti seluruh endpoint
Accounting. Badan hukum tanpa satu pun control account dijawab **`200` berdaftar kosong** beserta
pesan bahwa belum ada akun yang ditandai — bukan `404`, karena itu keadaan wajar sebelum daftar
akun dilengkapi.

Hak aksesnya bernama **`AccountingReconciliation`**, bukan `Reconciliation`: argumen pertama
`[AccessPermission]` wajib sama dengan `ControllerName`, dan `ControllerName`-nya
`"AccountingReconciliation"` — alasan yang sama dengan `AccountingPeriod` di atas.

### Aturan perhitungan yang mengikat

| Aturan | Isi |
|---|---|
| Hanya `Posted` | Baris dari jurnal `Draft`, `PendingApproval`, dan `Approved` **tidak** dihitung. Menghitungnya menghasilkan saldo yang tidak pernah cocok dengan subledger, dan selisihnya akan disalahartikan sebagai cacat data |
| Batas tanggal inklusif | `asOfDate = 2026-09-30` memuat jurnal bertanggal akuntansi 30 September. Kosong berarti seluruh riwayat. Hanya bagian tanggalnya yang dipakai |
| Akun yang ikut | Seluruh akun ber-`IsControlAccount = true` milik badan hukum itu yang belum dihapus, **termasuk yang nonaktif**. Akun hanya dapat dinonaktifkan saat saldonya nol (`ACC-DEC-024`) |
| Rumus | Sama persis dengan `AccChartOfAccountService.HitungSaldoAsync`; kesamaannya diuji `AngkanyaSamaDenganHitungSaldoAsync` |
| Tanpa cache | Dihitung saat diminta; `EvaluatedAt` mencatat kapan |

### Bidang respons

| Bidang | Letak | Tipe | Arti |
|---|---|---|---|
| `LegalEntityId` | akar | `Guid` | Badan hukum yang dibaca |
| `AsOfDate` | akar | `DateTime?` | Tanggal batas yang dipakai; kosong berarti seluruh riwayat |
| `EvaluatedAt` | akar | `DateTime` (UTC) | Waktu perhitungan. Angkanya tidak pernah disimpan |
| `AccountCount` | akar | `int` | Jumlah control account |
| `TotalDebit`, `TotalCredit` | akar | `decimal` | Jumlah seluruh akun |
| `Accounts` | akar | daftar | Satu butir per control account, berurut kode akun |
| `AccountId`, `AccountCode`, `AccountName`, `AccountType`, `NormalBalance` | tiap akun | — | Identitas akun |
| `TotalDebit`, `TotalCredit` | tiap akun | `decimal` | Jumlah baris `Posted` |
| `Balance` | tiap akun | `decimal` | Debit dikurangi kredit — bentuk mentah |
| **`BalanceInNormalBalance`** | tiap akun | `decimal` | Saldo menurut saldo normal akunnya. Akun bersaldo normal kredit — Utang, misalnya — tampil **positif** saat sehat. Bidang inilah yang ditampilkan di layar |
| **`PostedLineCount`** | tiap akun | `int` | Jumlah baris `Posted` yang membentuk saldo |

`BalanceInNormalBalance` dan `PostedLineCount` adalah dua bidang di luar kartu `BE-ACC-P2-013`,
dicatat laporannya sebagai delta kontrak.

### Sisi subledger — `GET /subledger-comparison` *(`ACC-API-0.13`)*

> **Rencana (belum tersedia)** — dibangun `BE-ACC-P2-014`. Approved Rizki 28 September 2026 (`GATE-DESAIN-0928`) atas
> `ACC-DEC-107`..`115`; menggantikan paragraf lama "Sisi subledger belum dirancang endpointnya".
> Rincian perhitungannya di `02-backend-architecture.md` bagian 23.

`ACC-DEC-066` meminta tiga hal: saldo buku besar, saldo subledger, dan laporan selisih.
`gl-balances` di atas memenuhi yang pertama. Endpoint ini memenuhi dua sisanya, **per periode
akuntansi** — bukan per tanggal — karena saldo subledger yang diterbitkan Finance terikat periode
(`ACC-DEC-071`, `114`).

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/subledger-comparison` | Perbandingan saldo buku besar dengan saldo subledger seluruh control account pada **satu periode**, beserta selisih dan keadaan per akun. **Tidak menyimpan apa pun** — dihitung saat diminta (`ACC-DEC-112`) | `AccountingReconciliation : Read` | `SubledgerComparisonQuery` — `accountingPeriodId` pada query | `ApiResponse<SubledgerComparisonReportResponse>` |

| Kode | Kapan | Pesan |
|---|---|---|
| `200` | Berhasil — **termasuk** keadaan `BelumBerlaku` dan badan hukum tanpa control account (`Accounts` kosong) | "Rekonsiliasi saldo subledger periode September 2026 berhasil dihitung." / "Belum ada akun yang ditandai sebagai control account pada badan hukum ini." |
| `400` | `accountingPeriodId` kosong | "Periode akuntansi wajib disebutkan." |
| `404` | Periode tidak ditemukan atau sudah dihapus | "Periode akuntansi tidak ditemukan." |
| `409` | Penjaga badan hukum utama (`ACC-DEC-043`) | Sama dengan endpoint Accounting lain |

**Kenapa hanya `accountingPeriodId`, tanpa `legalEntityId`.** Periode sudah milik satu badan hukum;
meminta keduanya membuka kemungkinan keduanya tidak cocok. Badan hukumnya dikembalikan di respons.

#### Aturan perhitungan yang mengikat

| Aturan | Isi | Dasar |
|---|---|---|
| Titik mulai | Rekonsiliasi berlaku mulai periode paling awal yang punya saldo subledger tercatat untuk badan hukum itu. Periode sebelumnya → `BelumBerlaku`, tidak ada akun yang menahan | `ACC-DEC-107` |
| Saldo buku besar | Baris jurnal `Posted` sampai **tanggal akhir periode**, inklusif; dinyatakan menurut saldo normal akun (`BalanceInNormalBalance`) | `ACC-DEC-109`, `110` |
| Akun wajib | Control account yang menerima jurnal dan aktif, ditambah control account nonaktif yang saldo buku besarnya bukan nol. Saldo buku besar nol **tidak** membebaskan | `ACC-DEC-108` |
| Cut-off | Saldo subledger yang tanggal cut-off-nya bukan tanggal akhir periode diperlakukan belum lengkap | `ACC-DEC-110` |
| Toleransi | Nol. Selisih Rp 1 tetap `Berselisih` | `ACC-DEC-076` |
| Selisih | Buku besar − subledger. Positif berarti buku besar lebih besar. Kosong bila salah satu sisi tidak dapat dibandingkan | — |

#### Bidang `SubledgerComparisonQuery`

| Bidang | Tipe | Wajib | Keterangan |
|---|---|:---:|---|
| `AccountingPeriodId` | `Guid` | Ya | Periode yang direkonsiliasi. Pilihan periodenya diambil dari `GET /periods` yang sudah ada |

#### Bidang `SubledgerComparisonReportResponse`

| Bidang | Tipe | Arti |
|---|---|---|
| `LegalEntityId` | `Guid` | Badan hukum pemilik periode |
| `AccountingPeriodId` | `Guid` | Periode yang dihitung |
| `PeriodCode` | `string` | Contoh `2026-09` |
| `PeriodName` | `string` | Contoh `September 2026` |
| `PeriodStatus` | `AccountingPeriodStatus`, angka | `1` Terbuka, `2` Tutup Sementara, `3` Tutup Permanen, `4` Menunggu Persetujuan |
| `PeriodEndDate` | `DateTime`, bagian tanggal saja | Batas saldo buku besar dan tanggal cut-off yang sah |
| `EvaluatedAt` | `DateTime` (UTC) | Waktu perhitungan. Angkanya tidak pernah disimpan |
| `ReconciliationState` | `SubledgerReconciliationState`, angka | `1` `BelumBerlaku`, `2` `Bersih`, `3` `BelumBersih` |
| `StartPeriodCode` | `string?` | Periode titik mulai rekonsiliasi badan hukum ini. Kosong bila Finance belum pernah mengirim saldo |
| `StateMessage` | `string` | Kalimat yang sama persis dengan `Message` butir `SUBLEDGER_RECONCILIATION` pada daftar periksa |
| `AccountCount` | `int` | Jumlah baris `Accounts` |
| `RequiredAccountCount` | `int` | Jumlah akun wajib |
| `MatchedCount`, `DifferenceCount`, `NotReceivedCount`, `CutOffMismatchCount` | `int` | Jumlah akun per keadaan |
| `BlockingCount` | `int` | Jumlah akun yang menahan. Selalu `0` bila `BelumBerlaku` |
| `Accounts` | daftar `SubledgerComparisonAccountResponse` | Berurut kode akun |

#### Bidang `SubledgerComparisonAccountResponse`

| Bidang | Tipe | Arti |
|---|---|---|
| `AccountId`, `AccountCode`, `AccountName` | — | Identitas akun |
| `AccountType`, `NormalBalance` | enum, angka | Sama dengan `gl-balances` |
| `IsActive`, `IsPostable` | `bool` | Keadaan akun saat dihitung |
| `IsRequired` | `bool` | Akun wajib menurut `ACC-DEC-108` |
| `GlBalance` | `decimal` | Saldo buku besar per akhir periode, menurut saldo normal |
| `PostedLineCount` | `int` | Jumlah baris `Posted` pembentuknya |
| `SubledgerBalance` | `decimal?` | Saldo dari Finance. **Kosong berarti belum diterima — bukan nol** |
| `SubledgerAsOfDate` | `DateTime?` | Tanggal cut-off pesan saldo |
| `SubledgerVersionNumber` | `int?` | Versi pesan yang berlaku |
| `SubledgerAccountingEventId`, `SubledgerEventNumber` | `Guid?`, `string?` | Kejadian yang terakhir mengisi saldo — untuk membuka Rincian Kejadian |
| `SubledgerRecordedAt` | `DateTime?` (UTC) | Kapan saldo itu terakhir dicatat |
| `Difference` | `decimal?` | Buku besar − subledger; kosong untuk `BelumDiterima` dan `CutOffBukanAkhirPeriode` |
| `ItemStatus` | `SubledgerReconciliationItemStatus`, angka | `1` `Cocok`, `2` `Berselisih`, `3` `BelumDiterima`, `4` `CutOffBukanAkhirPeriode` |
| `IsBlocking` | `bool` | Akun ini menahan penutupan |

#### Contoh respons

Badan hukum yang saldo pertamanya untuk `2026-09`; permintaan
`GET api/v1/corporate/accounting/reconciliation/subledger-comparison?accountingPeriodId=…`.

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Rekonsiliasi saldo subledger periode September 2026 berhasil dihitung.",
  "data": {
    "legalEntityId": "11111111-2222-4333-8444-555555555555",
    "accountingPeriodId": "aaaaaaaa-0000-4000-8000-000000000009",
    "periodCode": "2026-09",
    "periodName": "September 2026",
    "periodStatus": 1,
    "periodEndDate": "2026-09-30T00:00:00",
    "evaluatedAt": "2026-10-03T02:15:00Z",
    "reconciliationState": 3,
    "startPeriodCode": "2026-09",
    "stateMessage": "1 control account belum menerima saldo subledger, 1 saldonya bertanggal cut-off bukan akhir periode, 1 berselisih.",
    "accountCount": 4,
    "requiredAccountCount": 4,
    "matchedCount": 1,
    "differenceCount": 1,
    "notReceivedCount": 1,
    "cutOffMismatchCount": 1,
    "blockingCount": 3,
    "accounts": [
      {
        "accountCode": "1-1101", "accountName": "Kas Kasir", "accountType": 1, "normalBalance": 1,
        "isActive": true, "isPostable": true, "isRequired": true,
        "glBalance": 25000000.00, "postedLineCount": 42,
        "subledgerBalance": 25000000.00, "subledgerAsOfDate": "2026-09-30T00:00:00",
        "subledgerVersionNumber": 3, "subledgerEventNumber": "EVT-SL-2026-09-KAS",
        "difference": 0.00, "itemStatus": 1, "isBlocking": false
      },
      {
        "accountCode": "1-1102", "accountName": "Kas Kecil", "accountType": 1, "normalBalance": 1,
        "isActive": true, "isPostable": true, "isRequired": true,
        "glBalance": 0.00, "postedLineCount": 0,
        "subledgerBalance": null, "subledgerAsOfDate": null,
        "subledgerVersionNumber": null, "subledgerEventNumber": null,
        "difference": null, "itemStatus": 3, "isBlocking": true
      },
      {
        "accountCode": "1-1201", "accountName": "Piutang Penjamin", "accountType": 1, "normalBalance": 1,
        "isActive": true, "isPostable": true, "isRequired": true,
        "glBalance": 80000000.00, "postedLineCount": 17,
        "subledgerBalance": 78500000.00, "subledgerAsOfDate": "2026-09-15T00:00:00",
        "subledgerVersionNumber": 1, "subledgerEventNumber": "EVT-SL-2026-09-PIUT",
        "difference": null, "itemStatus": 4, "isBlocking": true
      },
      {
        "accountCode": "2-1101", "accountName": "Utang Supplier", "accountType": 2, "normalBalance": 2,
        "isActive": true, "isPostable": true, "isRequired": true,
        "glBalance": 30000000.00, "postedLineCount": 9,
        "subledgerBalance": 29999500.00, "subledgerAsOfDate": "2026-09-30T00:00:00",
        "subledgerVersionNumber": 1, "subledgerEventNumber": "EVT-SL-2026-09-UTANG",
        "difference": 500.00, "itemStatus": 2, "isBlocking": true
      }
    ]
  }
}
```

Bidang `accountId`, `subledgerAccountingEventId`, dan `subledgerRecordedAt` dihilangkan dari
contoh supaya ringkas; di respons sungguhan ketiganya selalu hadir. Utang Supplier bersaldo normal
kredit tampil **positif** Rp 30.000.000, dan Finance mengirimnya positif pula (`ACC-DEC-109`).

**Keadaan `BelumBerlaku`** — contoh periode `2026-08` badan hukum yang sama: `reconciliationState`
`1`, `startPeriodCode` `"2026-09"`, `blockingCount` `0`, `stateMessage` "Belum dapat diperiksa:
rekonsiliasi saldo subledger belum berlaku untuk periode ini.", dan setiap akun tetap tercantum
beserta saldo buku besarnya.

Layar rekonsiliasi (`FE-ACC-P2-016`) mengganti isian tanggal dengan pemilih periode dan membaca
endpoint ini untuk kolom Subledger dan Selisih (`03-frontend-architecture.md` bagian 11.6).

## Daftar DTO Phase 2

Penamaan mengikuti koreksi `ACC-GAP-004`: masukan bernama `Request`, keluaran bernama `Dto`.

| Kelompok | DTO |
|---|---|
| Accounting Event | `AccountingEventPagedQuery`, `AccountingEventListDto`, `AccountingEventDetailDto`, `AccountingEventAttemptDto`, `AccountingEventSummaryDto`, `AccountingEventReceiptDto`, `ReceiveAccountingEventRequest`, `IgnoreAccountingEventRequest` |
| Event Type | `EventTypePagedQuery`, `EventTypeListDto`, `EventTypeDetailDto`, `EventTypeOptionDto`, `CreateEventTypeRequest`, `UpdateEventTypeRequest` |
| Posting Rule | `PostingRulePagedQuery`, `PostingRuleListDto`, `PostingRuleDetailDto`, **`PostingRuleLineDto`**, `CreatePostingRuleRequest`, `UpdatePostingRuleRequest` — keduanya memuat daftar baris |
| Recurring Journal | `RecurringJournalPagedQuery`, `RecurringJournalListDto`, `RecurringJournalDetailDto`, `RecurringJournalLineDto`, `RecurringJournalRunDto`, `CreateRecurringJournalRequest`, `UpdateRecurringJournalRequest`, `GenerateRecurringJournalRequest` |
| Period Closing | `PeriodClosingChecklistDto` (+ `IsComplete`, `NotYetAvailableCount`), `PeriodClosingBlockerDto` (+ `State`, `UnavailableReason`), `PeriodClosingApprovalDto`, `SubmitPeriodClosingRequest`, `ApprovePeriodClosingRequest`, `RejectPeriodClosingRequest` |
| Year End Closing | `YearEndClosingPreviewDto`, `YearEndClosingPreviewLineDto`, `GenerateYearEndClosingRequest` |
| Configuration | `AccountingConfigurationDto`, `UpdateAccountingConfigurationRequest` |
| Reconciliation *(usulan `ACC-API-0.11`)* | `ControlAccountBalanceQuery`, `ControlAccountBalanceReportResponse`, `ControlAccountBalanceResponse` — **disalin dari source**, berakhiran `Query`/`Response` seperti kodenya; **`ACC-API-0.13`:** `SubledgerComparisonQuery`, `SubledgerComparisonReportResponse`, `SubledgerComparisonAccountResponse`, enum `SubledgerReconciliationState` dan `SubledgerReconciliationItemStatus` |

### Isi `ReceiveAccountingEventRequest` — dua belas bidang wajib

Mewujudkan `ACC-DEC-048` (sepuluh bidang pertama) dan `ACC-DEC-060` (dua bidang penelusuran).
Pesan yang kehilangan satu pun bidang ini ditolak `400`.

| Bidang | Tipe | Wajib | Contoh |
|---|---|:---:|---|
| `EventNumber` | `string` | Ya | `EVT-100` |
| `EventTypeCode` | `string` | Ya | `PENGAKUAN-PIUTANG` |
| `SourceModule` | `string` | Ya | `Finance` |
| `SourceTransactionId` | `string` | Ya | `AR-2026-09-00871` |
| `SourceVersion` | `string` | Ya | `1` |
| `EventOccurredAt` | `timestamptz` | Ya | `2026-09-08T10:15:00+07:00` |
| `AccountingDate` | `date` | Ya | `2026-09-08` |
| `Amount` | `decimal(18,2)` | Ya | `10000000.00` |
| `CurrencyCode` | `string` | Ya | `IDR` — nilai lain ditolak `409` |
| `LegalEntityId` | `Guid` | Ya | Badan hukum yang bukunya disentuh |
| `CorrelationId` | `Guid` | **Ya** | Penelusuran ke kejadian asal di Billing (`ACC-DEC-060`) |
| `CausationId` | `Guid` | **Ya** | Penelusuran ke tindakan yang menyebabkannya (`ACC-DEC-060`) |

**Tidak ada bidang pengenal pasien**, dan itu disengaja (`ACC-DEC-056`).

### Kenapa `CorrelationId` dan `CausationId` wajib, bukan opsional

Owner Billing menyatakan 9 September 2026 bahwa kejadian yang diterbitkan Finance **tetap membawa
correlation dan causation ke source Billing**. Tanpa keduanya disimpan Accounting,
`SourceTransactionId` hanya berisi nomor pencatatan AR milik **Finance** — bukan nomor faktur
Billing.

Akibatnya pertanyaan *"jurnal ini berasal dari tagihan pasien yang mana"* menuntut membuka modul
Finance lebih dahulu untuk mencari nomor fakturnya. Padahal penghubungnya sudah dibawakan
Finance, dan hanya perlu disimpan.

Dijadikan **wajib**, bukan opsional, karena bidang penelusuran yang boleh kosong cenderung
berakhir kosong — dan baru ketahuan saat benar-benar dibutuhkan, yaitu ketika ada selisih angka
yang harus ditelusuri.

### Bidang kesebelas yang bersifat opsional: `Components`

Ditambahkan `ACC-DEC-058`. Bukan bagian dari kedua belas bidang wajib, sehingga pesan tanpa `Components`
tetap sah — ia berarti seluruh nilai memakai komponen `TOTAL`.

| Bidang | Tipe | Wajib | Keterangan |
|---|---|:---:|---|
| `Components` | daftar | Tidak | Rincian nilai. Setiap butir berisi `ComponentCode` dan `Amount` |

**Contoh jasa medis dokter** — diganti `ACC-DEC-086`, 24 September 2026. Sampai `ACC-API-0.10`
contoh ini menaruh `JASA_MEDIS` di dalam `PENGAKUAN-PIUTANG`, padahal Finance memisahkan jasa
medis ke kejadian tersendiri (`FIN-DEC-003`). `PENGAKUAN-PIUTANG` kini dikirim tanpa `Components`
(seluruhnya `TOTAL`), dan jasa medis datang lewat `PENGAKUAN-HUTANG-DOKTER`:

```json
{
  "EventNumber": "EVT-131",
  "EventTypeCode": "PENGAKUAN-HUTANG-DOKTER",
  "SourceModule": "Finance",
  "SourceTransactionId": "AP-DR-2026-09-00112",
  "SourceVersion": "1",
  "EventOccurredAt": "2026-09-12T14:00:00+07:00",
  "AccountingDate": "2026-09-12",
  "Amount": 3000000.00,
  "CurrencyCode": "IDR",
  "LegalEntityId": "...",
  "CorrelationId": "...",
  "CausationId": "..."
}
```

Aturan posting untuk jenis itu memuat dua baris `TOTAL`: debit Beban Jasa Medis Rp 3.000.000,
kredit Utang Jasa Medis Dokter Rp 3.000.000. Aturan posting `PENGAKUAN-PIUTANG` **tidak boleh**
memuat baris berkomponen `JASA_MEDIS`; bila memuatnya, setiap kejadian pengakuan piutang
Tertahan (`422`) karena komponen yang dituntut baris aturan tidak pernah dikirim Finance. Aturan ini ditegakkan saat penyusunan aturan posting, bukan
oleh kode. Komponen yang dikirim Finance per jenis kejadian belum ditetapkan.

`422` muncul bila kejadian membawa komponen yang **tidak dipakai** satu pun baris aturan. Kejadian
berstatus **Tertahan**, karena mengabaikan komponen yang tidak dikenal berarti membuang angka
diam-diam.

### Bidang opsional untuk pesan saldo subledger: `SubledgerBalance` *(`ACC-API-0.12`)*

Ditambahkan `ACC-DEC-087`. Pesan saldo subledger per periode (`ACC-DEC-071`) memakai amplop dua
belas bidang yang sama, ditambah satu objek rincian.

| Bidang | Tipe | Wajib | Keterangan |
|---|---|:---:|---|
| `SubledgerBalance.AccountingPeriodCode` | `string`, maks 7 | Ya, bila objeknya ada | Bentuk `YYYY-MM`. Harus menunjuk periode yang ada untuk `LegalEntityId` |
| `SubledgerBalance.ControlAccountCode` | `string`, maks 50 | Ya, bila objeknya ada | Harus menunjuk akun yang ditandai control account pada badan hukum yang sama |

Aturan yang mengikat:

1. `SubledgerBalance` **wajib** bila `EventTypeCode` adalah kode saldo (usulan `SALDO-SUBLEDGER`,
   menunggu persetujuan Finance), dan **dilarang** pada jenis lain. Pelanggaran → `400`.
2. Khusus pesan saldo, `Amount` boleh **nol atau negatif**; `AccountingDate` berarti tanggal
   cut-off.
3. Pesan saldo **tidak pernah** menghasilkan jurnal. Aturan posting tidak dicari untuknya, sehingga
   ia tidak pernah `Tertahan` karena aturan posting kosong.
4. `Components` dilarang pada pesan saldo.
5. **`ACC-API-0.13` — arah tanda (`ACC-DEC-109`).** `Amount` dinyatakan menurut saldo normal
   akunnya: **positif saat akun berperilaku wajar**, termasuk akun bersaldo normal kredit. Utang
   Supplier Rp 300.000.000 dikirim `300000000.00`, bukan `-300000000.00`. Negatif hanya untuk akun
   yang terbalik, misalnya piutang bersaldo kredit karena kelebihan bayar.
6. **`ACC-API-0.13` — tanggal cut-off (`ACC-DEC-110`).** `AccountingDate` yang sah untuk
   rekonsiliasi adalah **tanggal akhir periode**. Pesan bertanggal lain **tetap diterima** — tidak ada
   penolakan baru — tetapi pada rekonsiliasi akun itu dianggap belum lengkap sampai Finance
   menyatakan ulang saldo dengan versi lebih tinggi bertanggal akhir periode.

Status dan tempat simpan saldo dirinci di `02-backend-architecture.md` bagian 22.6; pemakaiannya
untuk rekonsiliasi di bagian 23.

---

## `ACC-API-0.17` — buku besar, laba rugi, dan neraca (ACC-FIN-005 + 008)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.17` — status **`approved`** (`GATE-DESAIN-1124`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 24 November 2026 |
| `input_revision` | `00-interview-decisions.md@19`, `02-backend-architecture.md` bagian 25 |
| Traceability | `ACC-DEC-141`..`154`; PRD `ACC-FIN-PRD-001` ACC-FIN-005, ACC-FIN-008 |
| Dampak kompatibilitas | **Tidak mematahkan.** Satu endpoint lama mendapat satu parameter opsional dan sebelas field respons tambahan; tujuh endpoint baru. Konsumen lama yang mengabaikan field baru tetap berjalan |

Seluruh endpoint di bagian ini **hanya menghitung jurnal `Posted`**, dan dijaga
`[AccessPermission("GeneralLedger", "Read")]` (`ACC-DEC-150`). Pengguna tanpa hak itu menerima `403`
pada semuanya, termasuk unduhan.

### `[Tags("Corporate / Accounting / General Ledger")]`

Base URL: `api/v1/corporate/accounting/general-ledger`

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/movements` | **Diperluas** — Rencana (belum tersedia) | Mutasi buku besar, kini dapat disaring unit biaya dan membawa asal jurnal | `GeneralLedger : Read` | `LedgerMovementQuery` | `ApiResponse<PagedResult<LedgerMovementResponse>>` |
| `GET` | `/movements/summary` | **Baru** — Rencana (belum tersedia) | Saldo awal, total debit, total kredit, saldo akhir untuk seluruh rentang | `GeneralLedger : Read` | `LedgerMovementQuery` tanpa `PageNumber`/`PageSize` | `ApiResponse<LedgerMovementSummaryResponse>` |
| `GET` | `/movements/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV seluruh mutasi sesuai saringan | `GeneralLedger : Read` | sama dengan `summary` | Berkas `text/csv` |
| `GET` | `/trial-balance/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV neraca saldo | `GeneralLedger : Read` | `TrialBalanceQuery` | Berkas `text/csv` |

### `[Tags("Corporate / Accounting / General Ledger")]` — laporan keuangan

Base URL: `api/v1/corporate/accounting/general-ledger` — sama dengan grup di atas. Keempat endpoint laporan
sengaja ditaruh di controller buku besar yang sudah ada, supaya Akses Role tetap menampilkan satu
modul akses `ACCOUNTING_GENERAL_LEDGER` (`ACC-DEC-150`).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/income-statement` | **Baru** — Rencana (belum tersedia) | Laba rugi satu periode beserta YTD dan pembanding | `GeneralLedger : Read` | `IncomeStatementQuery` | `ApiResponse<IncomeStatementResponse>` |
| `GET` | `/income-statement/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV laba rugi | `GeneralLedger : Read` | `IncomeStatementQuery` | Berkas `text/csv` |
| `GET` | `/balance-sheet` | **Baru** — Rencana (belum tersedia) | Neraca per akhir periode beserta pembanding | `GeneralLedger : Read` | `BalanceSheetQuery` | `ApiResponse<BalanceSheetResponse>` |
| `GET` | `/balance-sheet/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV neraca | `GeneralLedger : Read` | `BalanceSheetQuery` | Berkas `text/csv` |

### Request

**`LedgerMovementQuery`** — diperluas

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `PageNumber` | `int` | Tidak | `1` | < 1 dianggap 1 (perilaku lama) |
| `PageSize` | `int` | Tidak | `25` | di luar 1–200 dianggap 25 (perilaku lama) |
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum yang ada |
| `AccountId` | `Guid` | Ya | — | Akun harus ada → `404` |
| `DateFrom`, `DateTo` | `DateTime?` | Tidak | — | `DateTo` < `DateFrom` → `400` (perilaku lama) |
| **`CostCenterId`** | `Guid?` | Tidak | kosong = seluruh baris | Harus ada dan milik `LegalEntityId` → `400` |

**`IncomeStatementQuery`**

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum |
| `PeriodCode` | `string`, maks 7 | Ya | — | Bentuk `YYYY-MM`; tidak ditemukan → `404` |
| `CostCenterId` | `Guid?` | Tidak | kosong = seluruh baris | Harus ada dan milik `LegalEntityId` → `400` |
| `IncludeZeroAccounts` | `bool` | Tidak | `false` | — |

**`BalanceSheetQuery`** — sama dengan `IncomeStatementQuery` **tanpa** `CostCenterId`
(`ACC-DEC-147` butir 3). Parameter `CostCenterId` yang tetap dikirim diabaikan.

### Response

**`LedgerMovementResponse`** — sebelas field tambahan, field lama tetap:

| Field | Tipe | Keterangan |
|---|---|---|
| `AccountingDate`, `JournalNumber`, `LineNumber`, `Description`, `DebitAmount`, `CreditAmount`, `RunningBalance` | — | Tidak berubah |
| `JournalId` | `Guid` | Baru |
| `JournalTypeCode` | `string` | Baru |
| `DocumentNumber` | `string?` | Baru |
| `CostCenterId`, `CostCenterCode`, `CostCenterName` | `Guid?`, `string?`, `string?` | Baru |
| `SourceKind` | `int` (`LedgerSourceKind`: `1` Manual, `2` Kejadian, `3` Jurnal Berulang, `4` Tutup Tahun, `5` Koreksi) | Baru |
| `SourceLabel` | `string` | Baru. Contoh `Finance · RCPT-2026-1102`, `Manual · INV-778`, `Tutup Tahun` |
| `AccountingEventId`, `RecurringTemplateId`, `ReversalOfJournalId` | `Guid?` | Baru; hanya satu yang terisi sesuai `SourceKind` |

Bila `CostCenterId` disaring, `RunningBalance` adalah saldo bagian unit itu saja.

**`LedgerMovementSummaryResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `AccountId`, `AccountCode`, `AccountName` | — | Akun yang diminta |
| `CostCenterId`, `CostCenterCode`, `CostCenterName` | nullable | Saringan yang dipakai |
| `OpeningBalance` | `decimal` | Saldo sebelum `DateFrom`; `0` bila `DateFrom` kosong. Positif = condong debit |
| `TotalDebit`, `TotalCredit` | `decimal` | Dalam rentang |
| `ClosingBalance` | `decimal` | `OpeningBalance + TotalDebit − TotalCredit` |
| `LineCount` | `int` | Jumlah baris dalam rentang |

**`IncomeStatementResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear` | — | Periode terpilih |
| `PeriodStartDate`, `PeriodEndDate`, `YearToDateStartDate` | `DateTime` | Rentang kolom berjalan |
| `ComparisonAvailable` | `bool` | `false` bila periode pembanding tidak ada |
| `ComparisonPeriodCode`, `ComparisonPeriodName` | `string?` | Kosong bila tidak ada |
| `ComparisonUnavailableReason` | `string?` | Contoh "Periode November 2025 belum ada di sistem." |
| `CostCenterId`, `CostCenterCode`, `CostCenterName` | nullable | Saringan |
| `CostCenterNotice` | `string?` | Bunyi tetap bila saringan unit biaya dipakai (`02-backend-architecture.md` bagian 25.6) |
| `Sections` | `List<FinancialStatementSectionResponse>` | Tepat dua, urutan Pendapatan lalu Beban |
| `NetIncome` | `FinancialStatementAmountsResponse` | Pendapatan − Beban |

**`BalanceSheetResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear` | — | Periode terpilih |
| `AsOfDate` | `DateTime` | `EndDate` periode terpilih |
| `ComparisonAvailable`, `ComparisonAsOfDate`, `ComparisonUnavailableReason` | — | Pembanding akhir tahun buku lalu |
| `Sections` | `List<FinancialStatementSectionResponse>` | Tepat tiga: Aset, Liabilitas, Ekuitas. Ekuitas memuat baris `Computed` laba |
| `TotalLiabilitiesAndEquity` | `FinancialStatementAmountsResponse` | — |
| `IsBalanced`, `ComparisonIsBalanced` | `bool`, `bool?` | Aset = Liabilitas + Ekuitas, apa adanya, tanpa pembulatan (`ACC-DEC-154`) |
| `Difference`, `ComparisonDifference` | `decimal`, `decimal?` | Aset − (Liabilitas + Ekuitas) |
| `UnclosedFiscalYears` | `List<int>` | Tahun buku lalu yang belum ditutup; kosong bila tidak ada |

**`FinancialStatementSectionResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `AccountType` | `int` | `1`..`5` |
| `Title` | `string` | `Pendapatan`, `Beban`, `Aset`, `Liabilitas`, `Ekuitas` |
| `Rows` | `List<FinancialStatementRowResponse>` | Urutan pra-order |
| `Total` | `FinancialStatementAmountsResponse` | — |

**`FinancialStatementRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `RowKind` | `int` | `1` akun transaksi, `2` akun induk (subtotal), `3` baris laba hitungan |
| `AccountId` | `Guid?` | Kosong pada `RowKind = 3` |
| `ParentAccountId` | `Guid?` | Induk tampilan menurut aturan bagian 25.6 |
| `AccountCode`, `AccountName` | `string` | Baris laba: kode kosong, nama `Laba (Rugi) Tahun Berjalan` atau `Laba (Rugi) Tahun Lalu Belum Ditutup` |
| `Depth` | `int` | 0 = akar kelompok |
| `IsActive` | `bool` | Akun nonaktif yang masih bernilai tetap tampil |
| `Amounts` | `FinancialStatementAmountsResponse` | — |

**`FinancialStatementAmountsResponse`**

| Field | Tipe | Laba rugi | Neraca |
|---|---|---|---|
| `Current` | `decimal` | Periode terpilih | Per `AsOfDate` |
| `Comparison` | `decimal?` | Periode yang sama tahun lalu | Per akhir tahun buku lalu |
| `Variance` | `decimal?` | `Current − Comparison` | sama |
| `CurrentYearToDate` | `decimal?` | YTD | Kosong |
| `ComparisonYearToDate` | `decimal?` | YTD tahun lalu | Kosong |
| `VarianceYearToDate` | `decimal?` | Selisih YTD | Kosong |

`Comparison` dan selisihnya `null` — bukan `0` — bila `ComparisonAvailable = false` (`ACC-DEC-144`
butir 4).

**Contoh respons laba rugi (dipendekkan):**

```json
{
  "periodCode": "2026-11",
  "periodName": "November 2026",
  "fiscalYear": 2026,
  "comparisonAvailable": true,
  "comparisonPeriodCode": "2025-11",
  "costCenterNotice": null,
  "sections": [
    {
      "accountType": 4,
      "title": "Pendapatan",
      "rows": [
        { "rowKind": 2, "accountCode": "4-1000", "accountName": "Pendapatan Layanan", "depth": 0,
          "amounts": { "current": 95000000.00, "comparison": 80000000.00, "variance": 15000000.00,
                       "currentYearToDate": 900000000.00, "comparisonYearToDate": 810000000.00,
                       "varianceYearToDate": 90000000.00 } },
        { "rowKind": 1, "accountCode": "4-1001", "accountName": "Pendapatan Rawat Jalan", "depth": 1,
          "amounts": { "current": 100000000.00, "comparison": 82000000.00, "variance": 18000000.00,
                       "currentYearToDate": 940000000.00, "comparisonYearToDate": 830000000.00,
                       "varianceYearToDate": 110000000.00 } },
        { "rowKind": 1, "accountCode": "4-1009", "accountName": "Potongan Pendapatan", "depth": 1,
          "amounts": { "current": -5000000.00, "comparison": -2000000.00, "variance": -3000000.00,
                       "currentYearToDate": -40000000.00, "comparisonYearToDate": -20000000.00,
                       "varianceYearToDate": -20000000.00 } }
      ],
      "total": { "current": 95000000.00, "comparison": 80000000.00, "variance": 15000000.00 }
    }
  ]
}
```

Potongan Pendapatan bersaldo debit sehingga bernilai negatif dan mengurangi subtotal (`ACC-DEC-145`).

### Respons unduhan

`200` dengan `Content-Type: text/csv; charset=utf-8` dan `Content-Disposition: attachment;
filename="..."`. Bentuk isi dan nama berkas: `02-backend-architecture.md` bagian 25.7. Galat
dikembalikan sebagai `ApiResponse` JSON biasa, bukan berkas.

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil | — |
| `400` | Rentang tanggal terbalik; unit biaya tidak ditemukan atau milik badan hukum lain; `PeriodCode` bukan bentuk `YYYY-MM` | "Unit biaya tidak ditemukan pada badan hukum ini." |
| `401` | Belum masuk | — |
| `403` | Tanpa `GeneralLedger : Read`, atau badan hukum bukan hak pengguna | — |
| `404` | Akun atau periode tidak ditemukan | "Periode akuntansi tidak ditemukan." (pesan lama) |
| `409` | Penjaga badan hukum `IsDefault` tidak lolos (perilaku lama) | — |
| `422` | Unduhan buku besar melebihi 50.000 baris | "Mutasi terlalu banyak untuk diunduh sekaligus (64.120 baris). Persempit rentang tanggal." |
| `422` *(delta `ACC-DEC-157`, 25 November 2026)* | Unduhan neraca saldo melebihi 50.000 baris akun (`VAL-GL-10`) | "Neraca saldo terlalu banyak untuk diunduh sekaligus (50.120 baris akun)." |

---

## `ACC-API-0.18` — Master COA: kode otomatis, jenis warisan, klasifikasi laporan (ACC-FIN-001)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.18` — status **`approved`** (`GATE-DESAIN-1125`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 25 November 2026 |
| `input_revision` | `00-interview-decisions.md@20` (pass 25 November 2026), `02-backend-architecture.md` bagian 26 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `0f67c5c2` |
| Traceability | `ACC-DEC-162`..`170`, `172`, `173`; PRD `ACC-FIN-PRD-001` ACC-FIN-001; `04-prd-to-mvp.md` bagian 31 |
| Dampak kompatibilitas | **Tidak mematahkan.** Field respons hanya bertambah; `PUT` mendapat satu kelompok opsional yang, bila tidak dikirim, membiarkan klasifikasi apa adanya. `POST` melonggarkan dua field yang semula wajib (`AccountCode`, `AccountType`), sehingga permintaan lama yang mengirim keduanya tetap diterima — kecuali `AccountType` berbeda dari jenis induk, yang kini ditolak `409` (`ACC-DEC-166`). Di DB dev, 0 dari 39 akun terkena |

### `[Tags("Corporate / Accounting / Master Data / Chart of Account")]`

Base URL: `api/v1/corporate/accounting/master-data/chart-of-accounts`

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/` | **Diperluas** — Rencana (belum tersedia) | Daftar akun; + saringan `UnclassifiedOnly`, + field klasifikasi | `ChartOfAccount : Read` | `ChartOfAccountPagedQuery` | `ApiResponse<PagedResult<ChartOfAccountListResponse>>` |
| `GET` | `/{id}` | **Diperluas** — Rencana (belum tersedia) | Rincian akun; + field klasifikasi beserta akun sumbernya | `ChartOfAccount : Read` | — | `ApiResponse<ChartOfAccountDetailResponse>` |
| `GET` | `/tree` | **Diperluas** — Rencana (belum tersedia) | Susunan akun; + field klasifikasi | `ChartOfAccount : Read` | `legalEntityId` | `ApiResponse<List<ChartOfAccountTreeResponse>>` |
| `GET` | `/next-code` | **Baru** — Rencana (belum tersedia) | Pratinjau kode, tingkat, jenis, dan klasifikasi warisan untuk akun yang akan dibuat | `ChartOfAccount : Create` | `ChartOfAccountNextCodeQuery` | `ApiResponse<ChartOfAccountNextCodeResponse>` |
| `POST` | `/` | **Diperluas** — Rencana (belum tersedia) | Menambah akun; kode disusun backend bila kosong, jenis diwarisi induk, klasifikasi boleh langsung diisi | `ChartOfAccount : Create` | `CreateChartOfAccountRequest` | `ApiResponse<ChartOfAccountDetailResponse>` — `201` |
| `PUT` | `/{id}` | **Diperluas** — Rencana (belum tersedia) | Mengubah akun; + kelompok klasifikasi opsional (ganti penuh); induk berjenis lain ditolak; pindah induk tidak boleh mematahkan sub-klasifikasi turunan | `ChartOfAccount : Update` | `UpdateChartOfAccountRequest` | `ApiResponse<ChartOfAccountDetailResponse>` |

`/options`, `/{id}/deactivate`, dan `/{id}/activate` tidak berubah.

### `[Tags("Corporate / Accounting / General Ledger")]` — neraca

Base URL: `api/v1/corporate/accounting/general-ledger`

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/balance-sheet` | **Diperluas** — Rencana (belum tersedia) | Neraca; + daftar akun bersaldo yang klasifikasinya belum lengkap | `GeneralLedger : Read` | `BalanceSheetQuery` (tidak berubah) | `ApiResponse<BalanceSheetResponse>` |

`/balance-sheet/export` **tidak** berubah: CSV tetap memuat angka saja (`ACC-DEC-173` butir 6).

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `AccountReportClassification` | `1` `Current` (Lancar), `2` `NonCurrent` (Tidak Lancar) | Tidak ada — `null` = ikut leluhur |
| `CurrentAssetCategory` | `1` `CashAndCashEquivalents` (Kas dan Setara Kas), `2` `ShortTermInvestment` (Investasi Jangka Pendek), `3` `Receivable` (Piutang), `4` `Inventory` (Persediaan), `5` `OtherCurrentAsset` (Aset Lancar Lainnya) | Tidak ada |
| `ClassificationGapKind` | `1` `MissingReportClassification`, `2` `MissingCurrentAssetCategory` | — (hanya di respons) |

Dikirim sebagai angka, seperti `AccountType` dan `NormalBalance` yang ada.

### Request

**`ChartOfAccountPagedQuery`** — diperluas

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| *(field lama)* | — | — | — | Tidak berubah |
| **`UnclassifiedOnly`** | `bool?` | Tidak | kosong = tidak menyaring | `true` tanpa `LegalEntityId` → `400` (`VAL-COA-12`) |

**`ChartOfAccountNextCodeQuery`** — baru

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum; badan hukum ada → `400` |
| `ParentAccountId` | `Guid?` | Tidak | kosong = akun tingkat 1 | Induk ada → `400`; badan hukum sama → `409`; belum bertransaksi → `409`; di bawah tingkat 5 → `400` |
| `AccountType` | `AccountType?` | Hanya tanpa induk | — | 1–5 (`VAL-COA-03`); bila induk ada dan berbeda → `409` (`VAL-COA-04`) |

**`CreateChartOfAccountRequest`** — diperluas

| Field | Tipe | Wajib | Bawaan | Panjang | Validasi | Sensitif |
|---|---|:---:|---|---|---|:---:|
| `LegalEntityId` | `Guid` | Ya | — | — | Lama | Tidak |
| `AccountCode` | `string?` | **Tidak** (semula Ya) | kosong = disusun backend | ≤ 20 | Diisi → unik per badan hukum, tanpa pemeriksaan pola (jalur impor `ACC-DEC-170`) | Tidak |
| `AccountName` | `string` | Ya | — | ≤ 200 | Lama | Tidak |
| `AccountType` | `AccountType?` | **Hanya tanpa induk** (semula Ya) | kosong = jenis induk | — | `VAL-COA-03`, `04` | Tidak |
| `NormalBalance` | `NormalBalance` | Ya | — | — | Lama | Tidak |
| `ParentAccountId` | `Guid?` | Tidak | — | — | Lama | Tidak |
| `AccountLevel` | `int` | Ya | `1` | — | Lama: tingkat induk + 1 | Tidak |
| `IsPostable`, `IsControlAccount`, `Description`, `EffectiveStartDate` | — | — | — | — | Lama | Tidak |
| **`Classification`** | `ChartOfAccountClassificationRequest?` | Tidak | kosong = kedua nilai ikut leluhur | — | Lihat di bawah | Tidak |

**`UpdateChartOfAccountRequest`** — + satu field. Aturan baru: `VAL-COA-05` (induk berjenis lain) dan
`VAL-COA-11` (pindah induk mematahkan sub-klasifikasi turunan). Kode tidak disusun ulang.

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| *(field lama)* | — | — | — | Tidak berubah |
| **`Classification`** | `ChartOfAccountClassificationRequest?` | Tidak | **tidak dikirim = klasifikasi tidak berubah** | Dikirim = ganti penuh kedua nilai |

**`ChartOfAccountClassificationRequest`** — baru, dipakai `POST` dan `PUT`. Kedua field selalu dibaca
bila kelompoknya dikirim.

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `ReportClassification` | `AccountReportClassification?` | Tidak | `null` = kosongkan, ikut leluhur | `VAL-COA-07`, `08`, `11` |
| `CurrentAssetCategory` | `CurrentAssetCategory?` | Tidak | `null` = kosongkan, ikut leluhur | `VAL-COA-07`, `09`, `10`, `11` |

Contoh `PUT` 1-1000 — mengisi Lancar + Kas dan Setara Kas tanpa mengubah field lain (field lama tetap dikirim seperti biasa):

```json
{
  "accountCode": "1-1000",
  "accountName": "Kas dan Setara Kas",
  "parentAccountId": "…",
  "accountLevel": 2,
  "isPostable": false,
  "classification": { "reportClassification": 1, "currentAssetCategory": 1 }
}
```

Mengosongkan kembali (ikut leluhur): `"classification": { "reportClassification": null, "currentAssetCategory": null }`.
Tidak menyentuh klasifikasi: field `classification` tidak dikirim.

### Response

**Field klasifikasi** — ditambahkan pada `ChartOfAccountListResponse` (sehingga juga pada
`ChartOfAccountDetailResponse` yang mewarisinya) dan pada `ChartOfAccountTreeResponse`:

| Field | Tipe | Isi |
|---|---|---|
| `ReportClassification` | `AccountReportClassification?` | Nilai milik akun ini |
| `CurrentAssetCategory` | `CurrentAssetCategory?` | Nilai milik akun ini |
| `EffectiveReportClassification` | `AccountReportClassification?` | Nilai yang berlaku sesudah pewarisan; `null` untuk Ekuitas, Pendapatan, Beban, dan untuk yang belum lengkap |
| `EffectiveCurrentAssetCategory` | `CurrentAssetCategory?` | Sesudah pewarisan; hanya terisi untuk Aset Lancar |
| `ClassificationGap` | `ClassificationGapKind?` | Terisi bila akun penerima transaksi Aset/Liabilitas belum lengkap |

Tambahan khusus **`ChartOfAccountDetailResponse`**:

| Field | Tipe | Isi |
|---|---|---|
| `ReportClassificationSourceAccountId`, `ReportClassificationSourceAccountCode` | `Guid?`, `string?` | Akun asal klasifikasi efektif; sama dengan akun ini bila miliknya sendiri |
| `CurrentAssetCategorySourceAccountId`, `CurrentAssetCategorySourceAccountCode` | `Guid?`, `string?` | Akun asal sub-klasifikasi efektif |

Contoh rincian 1-1004 Bank Operasional sesudah 1-1000 diklasifikasi:

```json
{
  "accountCode": "1-1004",
  "accountName": "Bank Operasional",
  "accountType": 1,
  "reportClassification": null,
  "currentAssetCategory": null,
  "effectiveReportClassification": 1,
  "effectiveCurrentAssetCategory": 1,
  "classificationGap": null,
  "reportClassificationSourceAccountCode": "1-1000",
  "currentAssetCategorySourceAccountCode": "1-1000"
}
```

**`ChartOfAccountNextCodeResponse`** — baru

| Field | Tipe | Isi |
|---|---|---|
| `AccountCode` | `string` | Usulan kode; final ditetapkan saat simpan |
| `AccountLevel` | `int` | Tingkat akun baru |
| `AccountType` | `AccountType` | Jenis akun baru (warisan induk, atau dari query) |
| `ParentAccountId`, `ParentAccountCode`, `ParentAccountName` | `Guid?`, `string?`, `string?` | Induk |
| `SuggestedNormalBalance` | `NormalBalance?` | Saldo normal induk sebagai usulan; `null` tanpa induk |
| `InheritedReportClassification`, `InheritedCurrentAssetCategory` | enum `?` | Klasifikasi efektif induk, yang akan berlaku bila isian klasifikasi dikosongkan |
| `InheritedFromAccountCode` | `string?` | Kode akun asal klasifikasi warisan |

Contoh — induk 1-1000 di DB dev:

```json
{
  "accountCode": "1-1005",
  "accountLevel": 3,
  "accountType": 1,
  "parentAccountCode": "1-1000",
  "parentAccountName": "Kas dan Setara Kas",
  "suggestedNormalBalance": 1,
  "inheritedReportClassification": null,
  "inheritedCurrentAssetCategory": null,
  "inheritedFromAccountCode": null
}
```

**`BalanceSheetResponse`** — dua field tambahan, field lama tetap

| Field | Tipe | Isi |
|---|---|---|
| `UnclassifiedAccountCount` | `int` | Jumlah butir `ClassificationGaps` |
| `ClassificationGaps` | `List<FinancialStatementClassificationGapResponse>` | Akun penerima transaksi Aset/Liabilitas yang belum lengkap **dan** bernilai tidak nol pada kolom berjalan atau pembanding, urut kode |

`FinancialStatementClassificationGapResponse`: `AccountId` (`Guid`), `AccountCode` (`string`),
`AccountName` (`string`), `AccountType` (`AccountType`), `GapKind` (`ClassificationGapKind`). Tanpa
nominal.

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil | "Akun berhasil diperbarui." (lama) |
| `201` | Akun ditambahkan | "Akun berhasil ditambahkan dengan kode 1-1005." |
| `400` | Jenis kosong untuk akun tingkat 1 atau di luar 1–5; klasifikasi pada jenis yang tidak berlaku; sub-klasifikasi pada akun yang tidak Lancar; `UnclassifiedOnly` tanpa badan hukum; ditambah aturan lama | "Sub-klasifikasi aset lancar hanya untuk akun berklasifikasi Lancar." |
| `401` | Belum masuk | — |
| `403` | Tanpa `ChartOfAccount : Create` (pratinjau, tambah) atau `ChartOfAccount : Update` (ubah, klasifikasi) | — |
| `404` | Akun tidak ditemukan (lama) | "Akun tidak ditemukan." |
| `409` | Jenis berbeda dari induk; akar jenis itu sudah ada; nomor penuh; kode hasil > 20 karakter; kode baru saja dipakai penyimpanan lain; perubahan mematahkan sub-klasifikasi turunan; ditambah aturan lama | "Jenis akun harus sama dengan akun induk 1-1000 (Aset)." |

Daftar lengkap aturan dan bunyinya: `contracts/validation-matrix.md` bagian 7 (`ACC-VALIDATION-0.13`).


---

## `ACC-API-0.19` — rasio keuangan (ACC-FIN-008-04)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.19` — status **`approved`** (`GATE-DESAIN-1126`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 26 November 2026 |
| `input_revision` | `00-interview-decisions.md@21` (pass 26 November 2026), `02-backend-architecture.md` bagian 27 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `26229ec7` + `BE-ACC-FIN-001-03` |
| Traceability | `ACC-DEC-161`, `167`, `169`, `174`..`184`; PRD `ACC-FIN-PRD-001` ACC-FIN-008; `04-prd-to-mvp.md` bagian 32 |
| Dampak kompatibilitas | **Tidak mematahkan.** Dua endpoint baru; tidak ada endpoint lama yang berubah |

### `[Tags("Corporate / Accounting / General Ledger")]` — rasio keuangan

Base URL: `api/v1/corporate/accounting/general-ledger` — controller buku besar yang ada (`ACC-DEC-183`).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/financial-ratios` | **Baru** — Rencana (belum tersedia) | Delapan rasio keuangan per akhir periode beserta pembanding akhir tahun buku lalu | `GeneralLedger : Read` | `FinancialRatioQuery` | `ApiResponse<FinancialRatioResponse>` |
| `GET` | `/financial-ratios/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV rasio keuangan | `GeneralLedger : Read` | `FinancialRatioQuery` | Berkas `text/csv`, nama `rasio-keuangan_{periode}.csv` |

### Request

**`FinancialRatioQuery`**

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum yang ada |
| `PeriodCode` | `string`, maks 7 | Ya | — | Bentuk `YYYY-MM` → `400`; tidak ditemukan → `404` (`VAL-GL-04`, `05`) |

Parameter lain (`CostCenterId`, `IncludeZeroAccounts`) yang terkirim diabaikan.

### Response

**`FinancialRatioResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear` | — | Periode terpilih |
| `AsOfDate` | `DateTime` | Akhir periode terpilih |
| `YearToDateStartDate` | `DateTime` | Awal tahun buku periode itu |
| `ComparisonAvailable` | `bool` | `false` bila tahun buku lalu tidak ada |
| `ComparisonAsOfDate` | `DateTime?` | Akhir tahun buku lalu |
| `ComparisonUnavailableReason` | `string?` | Contoh "Tahun buku 2025 belum ada di sistem." |
| `IsBalanced`, `ComparisonIsBalanced` | `bool`, `bool?` | Status seimbang posisi neraca per kolom |
| `ClassificationGaps` | `List<FinancialStatementClassificationGapResponse>` | Akun penyebab rasio likuiditas kolom kini tidak dapat dihitung, urut kode (bentuk sama dengan neraca) |
| `ComparisonClassificationGaps` | `List<FinancialStatementClassificationGapResponse>` | Sama, untuk kolom pembanding; kosong bila pembanding tidak ada |
| `Ratios` | `List<FinancialRatioRowResponse>` | Tepat delapan baris, urutan `FinancialRatioCode` |

**`FinancialRatioRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `Code` | `int` (`FinancialRatioCode`) | 1..8 |
| `Name` | `string` | Contoh "Current Ratio" |
| `Formula` | `string` | Rumus dalam kata-kata, contoh "Aset Lancar ÷ Liabilitas Lancar" |
| `Unit` | `int` (`FinancialRatioUnit`) | `1` kali, `2` persen |
| `Current`, `Comparison` | `FinancialRatioValueResponse` | Kolom kini dan pembanding |

**`FinancialRatioValueResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `Status` | `int` (`FinancialRatioStatus`) | `1` Dihitung, `2` N/A, `3` Tidak dapat dihitung, `4` Tidak sah |
| `Value` | `decimal?` | Hasil dalam satuan tampil, dua desimal. Terisi **hanya** bila `Status = 1`. Contoh `1.25` (kali) atau `12.50` (persen) |
| `Numerator`, `Denominator` | `decimal?` | Rupiah tanpa pembulatan. Untuk ROA/ROE, `Denominator` = rata-rata. `null` bila besaran tidak dapat disusun |
| `DenominatorOpening`, `DenominatorClosing` | `decimal?` | Hanya ROA/ROE: posisi awal tahun dan akhir periode |
| `Reason` | `string?` | Alasan bila `Status` ≠ 1 (bunyi di `02-backend-architecture.md` bagian 27.7) |
| `Note` | `string?` | Contoh "Ekuitas negatif; tafsirkan dengan hati-hati." |

### Contoh respons (DB dev, September 2026, dipotong)

```json
{
  "periodCode": "2026-09",
  "asOfDate": "2026-09-30T00:00:00",
  "comparisonAvailable": false,
  "comparisonUnavailableReason": "Tahun buku 2025 belum ada di sistem.",
  "isBalanced": true,
  "classificationGaps": [
    { "accountCode": "1-1003", "accountName": "Kas Kecil", "accountType": 1, "gapKind": 1 }
  ],
  "ratios": [
    {
      "code": 1, "name": "Current Ratio", "formula": "Aset Lancar ÷ Liabilitas Lancar", "unit": 1,
      "current": { "status": 3, "value": null, "numerator": null, "denominator": null,
        "reason": "Klasifikasi laporan belum lengkap pada 4 akun bersaldo: 1-1003 Kas Kecil, 1-1004 Bank Operasional, 1-3002 Persediaan Alat Kesehatan, 1002 Kas Besar." },
      "comparison": { "status": 3, "reason": "Tahun buku 2025 belum ada di sistem." }
    },
    {
      "code": 7, "name": "Debt to Asset Ratio", "formula": "Total Liabilitas ÷ Total Aset", "unit": 2,
      "current": { "status": 1, "value": 0.00, "numerator": 0, "denominator": 3230000 },
      "comparison": { "status": 3, "reason": "Tahun buku 2025 belum ada di sistem." }
    }
  ]
}
```

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil — termasuk bila sebagian atau seluruh rasio tidak dapat dihitung (bukan galat) | "Rasio keuangan September 2026 berhasil diambil." |
| `400` | Bentuk periode salah; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| `403` | Tanpa `GeneralLedger : Read` | Dari filter platform |
| `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `FinancialRatioCode` | `1` `CurrentRatio`, `2` `QuickRatio`, `3` `CashRatio`, `4` `NetProfitMargin`, `5` `ReturnOnAssets`, `6` `ReturnOnEquity`, `7` `DebtToAssetRatio`, `8` `DebtToEquityRatio` | — (hanya di respons) |
| `FinancialRatioUnit` | `1` `Times` (kali), `2` `Percent` (persen) | — |
| `FinancialRatioStatus` | `1` `Calculated`, `2` `NotApplicable`, `3` `Unavailable`, `4` `Invalid` | — |


---

## `ACC-API-0.20` — anggaran Accounting (ACC-FIN-013)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.20` — status **`approved`** (`GATE-DESAIN-1201`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki / 2026-12-01 |
| `input_revision` | `00-interview-decisions.md@22`, `02-backend-architecture.md` bagian 28 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya |
| Traceability | `ACC-DEC-159`, `185`..`199`; PRD `ACC-FIN-PRD-001` ACC-FIN-013; `04-prd-to-mvp.md` bagian 33 |
| Dampak kompatibilitas | **Tidak mematahkan.** Controller, endpoint, dan tabel baru seluruhnya; tidak ada endpoint lama yang berubah |

### `[Tags("Corporate / Accounting / Budget")]`

Base URL: `api/v1/corporate/accounting/budgets`. Controller `BudgetController`,
`[AccessController(moduleCode: "ACCOUNTING_BUDGET", moduleName: "Accounting Budget", displayName: "Budget", ControllerName = "Budget")]`.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/` | **Baru** — Rencana (belum tersedia) | Daftar versi anggaran | `Budget : Read` | `BudgetPagedQuery` | `ApiResponse<PagedResult<BudgetListResponse>>` |
| `GET` | `/{id}` | **Baru** — Rencana (belum tersedia) | Rincian versi | `Budget : Read` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/` | **Baru** — Rencana (belum tersedia) | Buat versi 1 | `Budget : Create` | `CreateBudgetRequest` | `ApiResponse<BudgetDetailResponse>` — `201` |
| `POST` | `/{id}/revise` | **Baru** — Rencana (belum tersedia) | Buat versi N+1 dari versi Disetujui | `Budget : Create` | — | `ApiResponse<BudgetDetailResponse>` — `201` |
| `PUT` | `/{id}` | **Baru** — Rencana (belum tersedia) | Ubah keterangan | `Budget : Update` | `UpdateBudgetHeaderRequest` | `ApiResponse<BudgetDetailResponse>` |
| `PUT` | `/{id}/lines` | **Baru** — Rencana (belum tersedia) | Ganti seluruh baris | `Budget : Update` | `ReplaceBudgetLinesRequest` | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/{id}/lines/import` | **Baru** — Rencana (belum tersedia) | Unggah CSV, ganti seluruh baris | `Budget : Update` | `multipart/form-data` `file` | `ApiResponse<BudgetImportResultResponse>`; galat `400` membawa daftar `BudgetImportErrorResponse` |
| `GET` | `/{id}/lines/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV baris / templat | `Budget : Read` | — | `text/csv` `anggaran_{tahun}_v{versi}.csv` |
| `POST` | `/{id}/submit` | **Baru** — Rencana (belum tersedia) | Ajukan | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/{id}/withdraw` | **Baru** — Rencana (belum tersedia) | Tarik pengajuan | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/{id}/approve` | **Baru** — Rencana (belum tersedia) | Setujui | `Budget : Approve` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/{id}/reject` | **Baru** — Rencana (belum tersedia) | Tolak | `Budget : Approve` | `RejectBudgetRequest` | `ApiResponse<BudgetDetailResponse>` |
| `DELETE` | `/{id}` | **Baru** — Rencana (belum tersedia) | Hapus lunak Draft/Ditolak | `Budget : Delete` | — | `ApiResponse<object>` |

### Request

**`BudgetPagedQuery`**: `LegalEntityId` (`Guid`, wajib), `FiscalYear` (`int?`), `Status` (`BudgetStatus?`),
`PageNumber` (bawaan 1), `PageSize` (bawaan 25, 1–100). Urutan: tahun turun, versi turun.

**`CreateBudgetRequest`**

| Field | Tipe | Wajib | Validasi |
|---|---|:---:|---|
| `LegalEntityId` | `Guid` | Ya | Penjaga badan hukum |
| `FiscalYear` | `int` | Ya | Tahun buku dengan dua belas periode → selain itu `422` |
| `Description` | `string?`, maks 500 | Tidak | — |

**`UpdateBudgetHeaderRequest`**: `Description` (`string?`, maks 500).

**`ReplaceBudgetLinesRequest`**: `Lines` (`List<BudgetLineRequest>`, 0–10.000).

**`BudgetLineRequest`**

| Field | Tipe | Wajib | Validasi |
|---|---|:---:|---|
| `AccountId` | `Guid` | Ya | `VAL-BGT-05` |
| `CostCenterId` | `Guid?` | Wajib untuk akun Beban | `VAL-BGT-06` |
| `Amounts` | `decimal[12]` | Ya | Tepat dua belas nilai Januari..Desember; `VAL-BGT-07` |

**`RejectBudgetRequest`**: `Reason` (`string`, 1–500, wajib).

### Response

**`BudgetListResponse`**: `Id`, `LegalEntityId`, `FiscalYear`, `VersionNo`, `BudgetStatus`, `Description`,
`TotalRevenue`, `TotalExpense`, `LineCount`, `SubmittedByName`, `SubmittedAt`, `ApprovedByName`, `ApprovedAt`.

**`BudgetDetailResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| Field `BudgetListResponse` | — | — |
| `SourceBudgetId`, `SourceVersionNo` | `Guid?`, `int?` | Versi asal revisi |
| `RejectedByName`, `RejectedAt`, `RejectionReason` | — | Bila Ditolak |
| `SupersededAt` | `DateTime?` | Bila Digantikan |
| `LockedMonths` | `List<int>` | Bulan (1–12) yang periodenya bukan Terbuka — hanya bermakna pada versi revisi |
| `MonthTotals` | `List<BudgetMonthTotalResponse>` | Dua belas butir: `Month`, `Revenue`, `Expense`, `Difference` |
| `Lines` | `List<BudgetLineResponse>` | `Id`, `AccountId`, `AccountCode`, `AccountName`, `AccountType`, `CostCenterId`, `CostCenterCode`, `CostCenterName`, `Amounts` (12), `Total` |
| `Approvals` | `List<BudgetApprovalResponse>` | `ApprovalAction`, `ActionByName`, `ActionAt`, `Reason` |
| `AvailableActions` | `List<string>` | Pola rincian jurnal: `update`, `lines`, `submit`, `withdraw`, `approve`, `reject`, `revise`, `delete`, `export` — menurut status dan pelaku; hak akses tetap dijaga atribut |

**`BudgetImportResultResponse`**: `LineCount`, `Detail` (`BudgetDetailResponse`).
**`BudgetImportErrorResponse`**: `RowNumber`, `Column`, `Message`.

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` / `201` | Berhasil | "Anggaran 2027 versi 1 dibuat." |
| `400` | Isian tidak sah; baris/CSV tidak sah; alasan tolak kosong | "Baris 12: akun 1-1003 bukan akun Pendapatan atau Beban." |
| `403` | Tanpa hak; menyetujui/menolak versi sendiri; menarik versi yang diajukan orang lain | "Anggaran tidak dapat disetujui oleh pengajunya sendiri." |
| `404` | Versi tidak ada | "Anggaran tidak ditemukan." |
| `409` | Status tidak sah untuk aksi; versi tahun itu sudah ada; masih ada versi dalam proses | "Anggaran 2027 sudah punya versi. Buka versi yang ada atau buat revisi dari versi yang disetujui." |
| `422` | Tahun buku belum dibangkitkan; tanpa baris saat diajukan; bulan terkunci berubah | "Nilai bulan Maret 2027 tidak boleh berubah karena periodenya sudah tidak Terbuka: 5-1001 IGD, …" |

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `BudgetStatus` | `1` `Draft`, `2` `Submitted` (Diajukan), `3` `Approved` (Disetujui), `4` `Rejected` (Ditolak), `5` `Superseded` (Digantikan) | `Draft` |
| `BudgetApprovalAction` | `1` `Submitted`, `2` `Withdrawn`, `3` `Approved`, `4` `Rejected` | — |

---

## `ACC-API-0.21` — analisis target pendapatan (ACC-FIN-008-05)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.21` — status **`approved`** (`GATE-DESAIN-1202`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 2 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@23` (pass 2 Desember 2026), `02-backend-architecture.md` bagian 29 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `9bf16814` |
| Traceability | `ACC-DEC-159`, `199` butir 9, `200`..`210`; PRD `ACC-FIN-PRD-001` ACC-FIN-008; `04-prd-to-mvp.md` bagian 34 |
| Dampak kompatibilitas | **Tidak mematahkan.** Dua endpoint baru; tidak ada endpoint lama yang berubah. Konstruktor `GeneralLedgerController` bertambah satu dependensi yang sudah terdaftar |

### `[Tags("Corporate / Accounting / General Ledger")]` — target pendapatan

Base URL: `api/v1/corporate/accounting/general-ledger` — controller buku besar yang ada (`ACC-DEC-206`).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/revenue-targets` | **Baru** — Rencana (belum tersedia) | Target lawan realisasi akun Pendapatan untuk bulan terpilih, kumulatif, dan setahun | `GeneralLedger : Read` (atribut) **dan** `Budget : Read` (diperiksa controller) | `RevenueTargetQuery` | `ApiResponse<RevenueTargetResponse>` |
| `GET` | `/revenue-targets/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV target pendapatan | Sama | `RevenueTargetQuery` | Berkas `text/csv`, nama `target-pendapatan_{periode}.csv` |

### Request

**`RevenueTargetQuery`**

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum yang ada (`VAL-TGT-01`) |
| `PeriodCode` | `string`, maks 7 | Ya | — | Bentuk `YYYY-MM` → `400`; tidak ditemukan → `404` (`VAL-TGT-02`, `03`) |

Parameter lain (`CostCenterId`, `IncludeZeroAccounts`) yang terkirim diabaikan.

### Response

**`RevenueTargetResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear` | — | Periode terpilih |
| `PeriodMonth` | `int` | 1–12 |
| `PeriodStartDate`, `PeriodEndDate` | `DateTime` | Rentang bulan terpilih |
| `YearToDateStartDate` | `DateTime` | Awal tahun buku periode itu |
| `TargetAvailable` | `bool` | `false` bila tahun buku itu belum punya versi anggaran Disetujui |
| `TargetBudgetId` | `Guid?` | Versi anggaran yang dipakai |
| `TargetVersionNo` | `int?` | Contoh `2` |
| `TargetApprovedAt` | `DateTime?` | Waktu versi itu disetujui |
| `TargetUnavailableReason` | `string?` | "Belum ada anggaran disetujui untuk 2020." |
| `Rows` | `List<RevenueTargetRowResponse>` | Hierarki akun Pendapatan, urut kode; akun nol di semua nilai tidak dikirim |
| `Total` | `RevenueTargetAmountsResponse` | Total Pendapatan |

**`RevenueTargetRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `RowKind` | `int` (`FinancialStatementRowKind`) | `1` `Account` untuk akun tanpa anak, `2` `Group` untuk induk |
| `AccountId`, `ParentAccountId` | `Guid`, `Guid?` | `ParentAccountId` = induk tampilan |
| `AccountCode`, `AccountName` | `string` | — |
| `Depth` | `int` | Mulai 0 |
| `IsActive` | `bool` | Akun nonaktif tetap tampil bila bernilai |
| `Amounts` | `RevenueTargetAmountsResponse` | Untuk induk = jumlah keturunan |

**`RevenueTargetAmountsResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `MonthTarget` | `decimal?` | Target bulan terpilih; `0` bila akun tidak dianggarkan; `null` bila `TargetAvailable = false` |
| `MonthActual` | `decimal` | Realisasi bulan terpilih, sama dengan kolom periode Laba Rugi |
| `MonthVariance` | `decimal?` | Realisasi − target |
| `MonthAchievement` | `decimal?` | Persen, dua desimal; `null` bila target ≤ 0 atau tidak tersedia |
| `YearToDateTarget`, `YearToDateActual`, `YearToDateVariance`, `YearToDateAchievement` | sama | Januari s.d. bulan terpilih; realisasi sama dengan kolom YTD Laba Rugi |
| `AnnualTarget` | `decimal?` | Target setahun |
| `RemainingTarget` | `decimal?` | Target setahun − realisasi kumulatif; negatif bila sudah melampaui |

### Contoh respons (dipotong)

```json
{
  "periodCode": "2027-07",
  "periodName": "Juli 2027",
  "fiscalYear": 2027,
  "periodMonth": 7,
  "targetAvailable": true,
  "targetVersionNo": 2,
  "targetUnavailableReason": null,
  "rows": [
    {
      "rowKind": 1, "accountCode": "4001", "accountName": "Pendapatan Rawat Jalan", "depth": 1,
      "amounts": {
        "monthTarget": 100000000, "monthActual": 92000000, "monthVariance": -8000000, "monthAchievement": 92.00,
        "yearToDateTarget": 700000000, "yearToDateActual": 690000000, "yearToDateVariance": -10000000, "yearToDateAchievement": 98.57,
        "annualTarget": 1200000000, "remainingTarget": 510000000
      }
    },
    {
      "rowKind": 1, "accountCode": "4009", "accountName": "Pendapatan Lain-lain", "depth": 1,
      "amounts": {
        "monthTarget": 0, "monthActual": 3000000, "monthVariance": 3000000, "monthAchievement": null,
        "yearToDateTarget": 0, "yearToDateActual": 3000000, "yearToDateVariance": 3000000, "yearToDateAchievement": null,
        "annualTarget": 0, "remainingTarget": -3000000
      }
    }
  ]
}
```

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil — termasuk bila tahun buku belum punya versi Disetujui (bukan galat) | "Target pendapatan Juli 2027 badan hukum … berhasil diambil; target: Anggaran 2027 versi 2." |
| `400` | Bentuk periode salah; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| `403` | Tanpa `GeneralLedger : Read` (filter) atau tanpa `Budget : Read` (controller) | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |

### Enum

Tidak ada enum baru; `RowKind` memakai `FinancialStatementRowKind` yang ada.

## `ACC-API-0.22` — Jenis Pajak di Bagan Akun dan Rekap Akun Pajak (ACC-FIN-008-06 Cakupan A)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.22` — status **`approved`** (`GATE-DESAIN-1202B`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 2 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@25` (pass 2 Desember 2026), `02-backend-architecture.md` bagian 30 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `1d99e57e` |
| Traceability | `ACC-DEC-160`, `211`..`217`, `223`, `224`; PRD `ACC-FIN-PRD-001` ACC-FIN-008; `04-prd-to-mvp.md` bagian 35 |
| Dampak kompatibilitas | **Tidak mematahkan.** Dua endpoint baru. `POST`/`PUT` Bagan Akun mendapat satu kelompok opsional `tax` yang, bila tidak dikirim, membiarkan Jenis Pajak apa adanya. Respons daftar, rincian, dan pohon akun bertambah satu field. Satu penolakan baru pada aturan lama: menambah atau memindah akun ke bawah induk bertanda Jenis Pajak ditolak `409` — di DB dev 0 akun terkena karena belum ada akun bertanda |

### `[Tags("Corporate / Accounting / Master Data / Chart of Account")]` — Jenis Pajak

Base URL: `api/v1/corporate/accounting/master-data/chart-of-accounts`

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/` | **Diperluas** — Rencana (belum tersedia) | + field `taxType` per akun | `ChartOfAccount : Read` | `ChartOfAccountPagedQuery` (tidak berubah) | `ApiResponse<PagedResult<ChartOfAccountListResponse>>` |
| `GET` | `/{id}` | **Diperluas** — Rencana (belum tersedia) | + field `taxType` | `ChartOfAccount : Read` | — | `ApiResponse<ChartOfAccountDetailResponse>` |
| `GET` | `/tree` | **Diperluas** — Rencana (belum tersedia) | + field `taxType` | `ChartOfAccount : Read` | `legalEntityId` | `ApiResponse<List<ChartOfAccountTreeResponse>>` |
| `POST` | `/` | **Diperluas** — Rencana (belum tersedia) | + kelompok `tax`; induk bertanda ditolak | `ChartOfAccount : Create` | `CreateChartOfAccountRequest` | `ApiResponse<ChartOfAccountDetailResponse>` — `201` |
| `PUT` | `/{id}` | **Diperluas** — Rencana (belum tersedia) | + kelompok `tax` (ganti penuh; `null` = kosongkan); pindah ke bawah induk bertanda ditolak | `ChartOfAccount : Update` | `UpdateChartOfAccountRequest` | `ApiResponse<ChartOfAccountDetailResponse>` |

`/next-code`, `/options`, `/{id}/deactivate`, dan `/{id}/activate` tidak berubah.

### `[Tags("Corporate / Accounting / General Ledger")]` — rekap akun pajak

Base URL: `api/v1/corporate/accounting/general-ledger` — controller buku besar yang ada (`ACC-DEC-216`).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/tax-account-summary` | **Baru** — Rencana (belum tersedia) | Saldo awal, debit, kredit, saldo akhir akun bertanda Jenis Pajak untuk satu bulan, berkelompok Jenis Pajak × jenis akun | `GeneralLedger : Read` | `TaxAccountSummaryQuery` | `ApiResponse<TaxAccountSummaryResponse>` |
| `GET` | `/tax-account-summary/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV rekap | `GeneralLedger : Read` | `TaxAccountSummaryQuery` | Berkas `text/csv`, nama `rekap-akun-pajak_{periode}.csv` |

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `AccountTaxType` | `1` `Pph21` (PPh 21), `2` `Pph22` (PPh 22), `3` `Pph23` (PPh 23), `4` `Pph4Ayat2` (PPh 4(2)), `5` `Pph26` (PPh 26), `6` `Pph25Dan29` (PPh 25/29 (Badan)), `7` `PpnMasukan` (PPN Masukan), `8` `PpnKeluaran` (PPN Keluaran), `9` `Lainnya` (Pajak Lainnya) | Tidak ada — `null` = bukan akun pajak |

Dikirim sebagai angka, seperti `AccountType`. Kode yang sama dipakai kontrak Cakupan B (`ACC-DEC-219` butir 3).

### Request

**`ChartOfAccountTaxRequest`** — baru

| Field | Tipe | Wajib | Bawaan | Validasi | Sensitif |
|---|---|:---:|---|---|:---:|
| `TaxType` | `AccountTaxType?` | Tidak | `null` = bukan akun pajak | 1–9 (`VAL-TAX-01`); hanya Aset/Liabilitas (`VAL-TAX-02`); hanya akun menerima transaksi (`VAL-TAX-03`) | Tidak |

**`CreateChartOfAccountRequest`**, **`UpdateChartOfAccountRequest`** — diperluas

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| *(field lama, termasuk `Classification`)* | — | — | — | Tidak berubah |
| **`Tax`** | `ChartOfAccountTaxRequest?` | Tidak | Tidak dikirim = `POST`: bukan akun pajak; `PUT`: tidak berubah | Isi kelompok mengganti penuh nilai Jenis Pajak; induk bertanda ditolak `409` (`VAL-TAX-04`) |

**`TaxAccountSummaryQuery`** — baru

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum yang ada (`VAL-TAX-05`) |
| `PeriodCode` | `string`, maks 7 | Ya | — | Bentuk `YYYY-MM` → `400`; tidak ditemukan → `404` (`VAL-TAX-06`, `07`) |

Parameter lain yang terkirim diabaikan.

### Response

**`ChartOfAccountListResponse`**, **`ChartOfAccountDetailResponse`**, **`ChartOfAccountTreeResponse`** — + `TaxType` (`AccountTaxType?`, nilai milik akun; tidak ada pewarisan).

**`TaxAccountSummaryResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName` | — | Periode terpilih |
| `PeriodStartDate`, `PeriodEndDate` | `DateTime` | Rentang bulan terpilih |
| `TaggedAccountCount` | `int` | Jumlah akun bertanda badan hukum itu, termasuk yang tidak dikirim karena nonaktif dan nol |
| `Groups` | `List<TaxAccountSummaryGroupResponse>` | Urut Jenis Pajak 1..9, lalu Aset sebelum Liabilitas; kelompok tanpa baris tidak dikirim |

**`TaxAccountSummaryGroupResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `TaxType` | `int` (`AccountTaxType`) | — |
| `TaxTypeName` | `string` | "PPh 21" |
| `AccountType` | `int` (`AccountType`) | `1` Aset atau `2` Liabilitas |
| `AccountTypeName` | `string` | "Aset" atau "Liabilitas" |
| `Rows` | `List<TaxAccountSummaryRowResponse>` | Urut kode akun |
| `Subtotal` | `TaxAccountSummaryAmountsResponse` | Jumlah baris kelompok |

**`TaxAccountSummaryRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `AccountId` | `Guid` | Untuk tautan Buku Besar |
| `AccountCode`, `AccountName` | `string` | — |
| `IsActive` | `bool` | Akun nonaktif tetap dikirim bila salah satu nilainya ≠ 0 |
| `Amounts` | `TaxAccountSummaryAmountsResponse` | — |

**`TaxAccountSummaryAmountsResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `OpeningBalance` | `decimal` | Saldo sebelum bulan terpilih; Aset = debit − kredit, Liabilitas = kredit − debit |
| `Debit` | `decimal` | Jumlah debit dalam bulan; sama persis dengan `TotalDebit` Buku Besar |
| `Credit` | `decimal` | Jumlah kredit dalam bulan; sama persis dengan `TotalCredit` Buku Besar |
| `ClosingBalance` | `decimal` | Saldo akhir bulan, tanda seperti `OpeningBalance` |

### Contoh

Permintaan `PUT /chart-of-accounts/{id}` (dipotong):

```json
{
  "accountCode": "2-2001",
  "accountName": "Utang PPh 21",
  "parentAccountId": "…",
  "accountLevel": 3,
  "isPostable": true,
  "tax": { "taxType": 1 }
}
```

Respons `GET /general-ledger/tax-account-summary?legalEntityId=…&periodCode=2027-07` (dipotong):

```json
{
  "periodCode": "2027-07",
  "periodName": "Juli 2027",
  "periodStartDate": "2027-07-01T00:00:00",
  "periodEndDate": "2027-07-31T00:00:00",
  "taggedAccountCount": 3,
  "groups": [
    {
      "taxType": 1, "taxTypeName": "PPh 21", "accountType": 2, "accountTypeName": "Liabilitas",
      "rows": [
        {
          "accountCode": "2-2001", "accountName": "Utang PPh 21", "isActive": true,
          "amounts": { "openingBalance": 12000000, "debit": 12000000, "credit": 13000000, "closingBalance": 13000000 }
        }
      ],
      "subtotal": { "openingBalance": 12000000, "debit": 12000000, "credit": 13000000, "closingBalance": 13000000 }
    }
  ]
}
```

### Arti kode status

| Endpoint | Kode | Kapan | Contoh pesan |
|---|---|---|---|
| `tax-account-summary`, `/export` | `200` | Berhasil — termasuk tanpa akun bertanda (bukan galat) | "Rekap akun pajak Juli 2027 berhasil diambil." |
| sama | `400` | Bentuk periode salah; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| sama | `403` | Tanpa `GeneralLedger : Read` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| sama | `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |
| `POST`/`PUT` Bagan Akun | `400` | `VAL-TAX-01`..`03` | "Jenis pajak hanya untuk akun Aset dan Liabilitas." |
| sama | `409` | `VAL-TAX-04` | "Akun 2-2001 bertanda jenis pajak PPh 21, sehingga tidak dapat diberi akun turunan. Kosongkan jenis pajaknya lebih dahulu." |

## `ACC-API-0.23` — Kunci/Buka Grup COA per Periode (ACC-FIN-002)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.23` — status **`approved`** (`GATE-DESAIN-1203`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 3 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@26` (pass 2 Desember 2026), `02-backend-architecture.md` bagian 31 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `2f68ce14` |
| Traceability | `ACC-DEC-165`, `225`..`235`; PRD `ACC-FIN-PRD-001` ACC-FIN-002; `04-prd-to-mvp.md` bagian 36 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** Lima endpoint baru; tidak ada request/response lama yang berubah bentuk. **Perilaku baru pada endpoint lama:** Ajukan, Sahkan, dan Balik jurnal dapat ditolak `422` dengan alasan kunci grup; `PUT` Bagan Akun yang memindah induk dapat ditolak `409`; kejadian dapat `Gagal` dengan alasan kunci grup. Selama tidak ada grup yang dikunci (keadaan sesudah migration), perilaku lama tidak berubah sama sekali |

### `[Tags("Corporate / Accounting / Accounting Period")]` — kunci grup akun

Base URL: `api/v1/corporate/accounting/periods` — controller periode yang ada (`ACC-DEC-233`). `{id}` = Id periode.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/{id}/account-group-locks` | **Baru** — Rencana (belum tersedia) | Pohon grup badan hukum periode itu beserta status kuncinya | `AccountingPeriod : Read` | — | `ApiResponse<AccountGroupLockOverviewResponse>` |
| `GET` | `/{id}/account-group-locks/history` | **Baru** — Rencana (belum tersedia) | Riwayat kunci dan buka pada periode itu, terbaru di atas | `AccountingPeriod : Read` | — | `ApiResponse<List<AccountGroupLockHistoryResponse>>` |
| `GET` | `/{id}/account-group-locks/{accountId}/pending-journals` | **Baru** — Rencana (belum tersedia) | Jumlah jurnal dalam proses yang menyentuh grup itu pada periode itu — untuk peringatan sebelum mengunci | `AccountingPeriod : Read` | — | `ApiResponse<AccountGroupLockPendingJournalResponse>` |
| `POST` | `/{id}/account-group-locks` | **Baru** — Rencana (belum tersedia) | Mengunci satu grup untuk periode itu | `AccountingPeriod : Close` | `LockAccountGroupRequest` | `ApiResponse<AccountGroupLockRowResponse>` — `200` |
| `POST` | `/{id}/account-group-locks/{accountId}/unlock` | **Baru** — Rencana (belum tersedia) | Membuka kunci satu grup untuk periode itu, dengan alasan | `AccountingPeriod : Reopen` | `UnlockAccountGroupRequest` | `ApiResponse<AccountGroupLockRowResponse>` — `200` |

`POST` mengunci menjawab `200` (bukan `201`), sama dengan aksi periode lain di controller ini (`close`, `reopen`,
`submit-closing`): yang dikembalikan adalah keadaan grup, bukan sumber daya baru yang punya alamat sendiri.

**Endpoint lama yang perilakunya bertambah (bentuk tidak berubah):**

| Grup | Endpoint | Tambahan |
|---|---|---|
| `Corporate / Accounting / Journal Management / Journal` | `POST /journals/{id}/submit`, `POST /journals/{id}/post` | `422` syarat 10 bila baris menyentuh grup terkunci pada periode jurnal (kecuali `JT`) |
| sama | `POST /journals/{id}/reverse` | `422` syarat 10 bila baris pembalik/penyesuaian menyentuh grup terkunci pada periode tanggal pembalikan |
| `Corporate - Accounting - Accounting Event` | Pemrosesan otomatis dan `POST /accounting-events/{id}/retry` | Kejadian `Gagal` dengan alasan syarat 10; tanggal tidak digeser karena kunci grup |
| `Corporate / Accounting / Master Data / Chart of Account` | `PUT /{id}` yang mengganti induk | `409` bila akun sedang terkunci oleh grup leluhur pada periode yang belum `Closed` |

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `AccountGroupLockAction` | `1` `Locked` (Dikunci), `2` `Unlocked` (Dibuka) | Tidak ada |

Dikirim sebagai angka, seperti `PeriodClosingAction`; `ActionName` membawa label Indonesianya.

### Request

**`LockAccountGroupRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `accountId` | `uuid` | Ya | Akun grup milik badan hukum periode (`VAL-LCK-03`..`05`) | Id 1-1000 Kas dan Setara Kas |
| `note` | `string?` | Tidak | ≤ 500 karakter, dipangkas; kosong = tanpa catatan | "Rekonsiliasi bank November selesai" |

**`UnlockAccountGroupRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `reason` | `string` | Ya | 1–500 karakter sesudah dipangkas (`VAL-LCK-09`) | "Jurnal penerimaan 27–28 November tertinggal" |

### Response

**`AccountGroupLockOverviewResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `accountingPeriodId` | `uuid` | — |
| `legalEntityId` | `uuid` | — |
| `periodCode` | `string` | `2026-11` |
| `periodName` | `string` | "November 2026" |
| `periodStatus` | `AccountingPeriodStatus` | Angka status periode yang ada |
| `periodStartDate`, `periodEndDate` | `date-time` | Rentang periode |
| `canChangeLocks` | `bool` | `false` bila periode `Closed`; **bukan** penanda hak — hak tetap dijaga `403` |
| `lockedGroupCount` | `int` | Jumlah grup yang punya kunci sendiri pada periode ini |
| `groups` | `AccountGroupLockRowResponse[]` | Seluruh akun grup badan hukum (punya turunan belum dihapus), urut kode akun; termasuk grup nonaktif |

**`AccountGroupLockRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `accountId`, `accountCode`, `accountName` | `uuid`, `string`, `string` | — |
| `accountType` | `AccountType` | Angka jenis akun yang ada |
| `accountLevel` | `int` | Tingkat 1–5, untuk indentasi pohon |
| `parentAccountId` | `uuid?` | Induk saat ini |
| `isActive` | `bool` | — |
| `isLocked` | `bool` | Grup ini punya kunci sendiri pada periode ini |
| `lockedBy`, `lockedByName`, `lockedAt`, `lockNote` | `uuid?`, `string?`, `date-time?`, `string?` | Terisi bila `isLocked` |
| `lockedByAncestor` | `AccountGroupLockAncestorResponse?` | Leluhur **terdekat**, tidak termasuk grup ini sendiri, yang terkunci pada periode ini (`accountId`, `accountCode`, `accountName`); `null` bila tidak ada. Layar: `isLocked` → "Terkunci"; selain itu bila terisi → "Terkunci oleh {kode}"; selain itu "Terbuka" |

**`AccountGroupLockHistoryResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `id` | `uuid` | — |
| `accountId`, `accountCode`, `accountName` | `uuid`, `string`, `string` | Kode dan nama **terkini** grup |
| `action`, `actionName` | `AccountGroupLockAction`, `string` | `1` "Dikunci" / `2` "Dibuka" |
| `actionBy`, `actionByName` | `uuid`, `string?` | — |
| `actionAt` | `date-time` | UTC |
| `note` | `string?` | Catatan saat mengunci, alasan saat membuka |

**`AccountGroupLockPendingJournalResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `accountId`, `accountCode`, `accountName` | `uuid`, `string`, `string` | Grup yang diperiksa |
| `draftCount`, `pendingApprovalCount`, `approvedCount`, `rejectedCount` | `int` | Per status jurnal |
| `totalCount` | `int` | Jumlah keempatnya |
| `sampleJournalNumbers` | `string[]` | Paling banyak lima nomor, urut tanggal akuntansi |

### Contoh

`GET api/v1/corporate/accounting/periods/{id November 2026}/account-group-locks` sesudah 1-0000 dan 1-1000
dikunci (dipotong):

```json
{
  "success": true,
  "message": "Kunci grup akun periode November 2026 berhasil diambil.",
  "data": {
    "periodCode": "2026-11",
    "periodName": "November 2026",
    "periodStatus": 1,
    "canChangeLocks": true,
    "lockedGroupCount": 2,
    "groups": [
      {
        "accountCode": "1-0000", "accountName": "Aset", "accountLevel": 1,
        "isLocked": true, "lockedByName": "Manajer Akuntansi", "lockedAt": "2026-12-11T03:15:00Z",
        "lockNote": null,
        "lockedByAncestor": null
      },
      {
        "accountCode": "1-1000", "accountName": "Kas dan Setara Kas", "accountLevel": 2,
        "isLocked": true, "lockNote": "Rekonsiliasi bank November selesai",
        "lockedByAncestor": { "accountCode": "1-0000", "accountName": "Aset" }
      },
      {
        "accountCode": "2-1000", "accountName": "Utang Usaha", "accountLevel": 2,
        "isLocked": false, "lockedByAncestor": null
      }
    ]
  }
}
```

`POST …/account-group-locks/{id 1-1000}/unlock` dengan `{ "reason": "Koreksi biaya admin bank" }` saat 1-0000
masih terkunci → `200`, `message`: "Kunci grup 1-1000 Kas dan Setara Kas periode November 2026 dibuka. Alasan:
Koreksi biaya admin bank. Akun turunannya masih terkunci oleh grup 1-0000 Aset.", `data.isLocked = false`,
`data.lockedByAncestor.accountCode = "1-0000"`.

`POST /journals/{id}/post` untuk JU/2026/11/00007 saat 1-1000 terkunci → `422`:

```json
{
  "success": false,
  "message": "Baris ke-1: akun 1-1003 berada di grup 1-1000 Kas dan Setara Kas yang terkunci untuk periode November 2026. Minta pemegang hak membuka kuncinya lebih dahulu."
}
```

### Arti kode status

| Endpoint | Kode | Kapan | Contoh pesan |
|---|---|---|---|
| Kelima endpoint | `200` | Berhasil; badan hukum tanpa grup → `groups = []` | "Grup 1-1000 Kas dan Setara Kas dikunci untuk periode November 2026." |
| sama | `400` | Penjaga badan hukum; akun di badan permintaan tidak ada; akun bukan grup; catatan > 500; alasan kosong | "Hanya akun grup yang dapat dikunci. Akun 1-1003 tidak memiliki akun turunan." |
| sama | `403` | Tanpa hak sesuai baris tabel | "Anda tidak memiliki akses ke menu atau fitur ini." |
| sama | `404` | Periode tidak ada; akun di path tidak ada pada badan hukum periode | "Periode akuntansi tidak ditemukan." |
| `POST` kunci dan buka | `409` | Periode `Closed`; akun milik badan hukum lain; sudah terkunci; tidak sedang terkunci | "Grup 1-1000 Kas dan Setara Kas sudah terkunci untuk periode November 2026." |
| Ajukan, Sahkan, Balik jurnal | `422` | Syarat 10 | Contoh di atas |
| `PUT` Bagan Akun | `409` | Pindah induk keluar dari grup terkunci | "Akun 1-1003 masih terkunci oleh grup 1-1000 Kas dan Setara Kas untuk periode November 2026. Buka kuncinya lebih dahulu." |

Bunyi lengkap: `contracts/validation-matrix.md` bagian 12.

## `ACC-API-0.24` — Pusat Biaya/Pusat Laba dan Alokasi Biaya (ACC-FIN-003)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.24` — status **`approved`** (`GATE-DESAIN-1203B`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 3 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@27` (pass 3 Desember 2026), `02-backend-architecture.md` bagian 32 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `cf0882ac` |
| Traceability | `ACC-DEC-236`..`256`; PRD `ACC-FIN-PRD-001` ACC-FIN-003; `04-prd-to-mvp.md` bagian 37 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** 17 endpoint baru di controller baru dan 3 endpoint baru di grup General Ledger. **Satu nilai enum baru** pada respons lama: `LedgerSourceKind = 6` (`CostAllocation`) di baris buku besar. **Perilaku baru pada endpoint lama:** Ajukan, Sahkan, dan Balik (penyesuaian) jurnal dapat ditolak `422` syarat 11; `PUT /journals/{id}` atas jurnal `JA` `409`; `POST /journals` dan `PUT /journals/{id}` berjenis `JA` `422`; `POST /journals/{id}/submit` atas `JA` Ditolak `409`; `DELETE /journals/{id}` atas `JA` Ditolak kini `200`; simpan aturan posting dengan akun alokasi `409`; simpan template berulang berjenis `JA` `422`; daftar periksa penutupan bertambah dua butir peringatan; daftar jenis jurnal yang diterima periode bertambah `JA`. Selama akun alokasi belum diatur dan jenis `JA` belum diisi (keadaan sesudah migration), perilaku lama tidak berubah sama sekali |

### `[Tags("Corporate / Accounting / Cost Allocation")]` — pengaturan dan proses alokasi biaya

Base URL: `api/v1/corporate/accounting/cost-allocation` — controller baru `CostAllocationController`, modul akses
`ACCOUNTING_COST_ALLOCATION`. Semua endpoint berstatus **Baru — Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/cost-centers?legalEntityId=` | Seluruh unit biaya badan hukum beserta klasifikasinya | `CostAllocation : Read` | — | `ApiResponse<CostCenterClassificationListResponse>` |
| `PUT` | `/cost-centers/{costCenterId}/classification` | Menetapkan, mengubah, atau mengosongkan klasifikasi satu unit | `CostAllocation : Update` | `SetCostCenterClassificationRequest` | `ApiResponse<CostCenterClassificationRowResponse>` — `200` |
| `GET` | `/revenue-account-mappings?legalEntityId=` | Seluruh akun Pendapatan beserta peta langsung dan peta efektif | `CostAllocation : Read` | — | `ApiResponse<RevenueAccountMappingListResponse>` |
| `PUT` | `/revenue-account-mappings/{accountId}` | Menetapkan, mengubah, atau menghapus peta satu akun Pendapatan | `CostAllocation : Update` | `SetRevenueAccountMappingRequest` | `ApiResponse<RevenueAccountMappingRowResponse>` — `200` |
| `GET` | `/rules?legalEntityId=` | Daftar aturan alokasi badan hukum | `CostAllocation : Read` | — | `ApiResponse<List<CostAllocationRuleListItemResponse>>` |
| `GET` | `/rules/{id}` | Rincian satu aturan beserta tujuan, angka, porsi, dan keabsahannya | `CostAllocation : Read` | — | `ApiResponse<CostAllocationRuleDetailResponse>` |
| `POST` | `/rules` | Membuat aturan untuk satu Unit Penunjang | `CostAllocation : Update` | `CreateCostAllocationRuleRequest` | `ApiResponse<CostAllocationRuleDetailResponse>` — `201` |
| `PUT` | `/rules/{id}` | Mengganti satuan, keterangan, dan **seluruh** tujuan beserta angkanya | `CostAllocation : Update` | `UpdateCostAllocationRuleRequest` | `ApiResponse<CostAllocationRuleDetailResponse>` — `200` |
| `PATCH` | `/rules/{id}/status` | Mengaktifkan atau menonaktifkan aturan | `CostAllocation : Update` | `SetCostAllocationRuleStatusRequest` | `ApiResponse<CostAllocationRuleDetailResponse>` — `200` |
| `DELETE` | `/rules/{id}` | Menghapus aturan (tandai hapus) | `CostAllocation : Update` | — | `ApiResponse<bool>` — `200` |
| `GET` | `/settings?legalEntityId=` | Dua akun alokasi badan hukum | `CostAllocation : Read` | — | `ApiResponse<CostAllocationSettingResponse>` |
| `PUT` | `/settings` | Menetapkan dua akun alokasi | `CostAllocation : Update` | `SaveCostAllocationSettingRequest` | `ApiResponse<CostAllocationSettingResponse>` — `200` |
| `GET` | `/simulation?legalEntityId=&periodCode=` | Simulasi alokasi satu periode dan keadaan alokasinya; tidak menyimpan apa pun | `CostAllocation : Read` | — | `ApiResponse<CostAllocationSimulationResponse>` |
| `POST` | `/runs` | Buat Jurnal Alokasi: satu `JA` Menunggu Persetujuan untuk badan hukum × periode | `CostAllocation : Generate` | `GenerateCostAllocationRequest` | `ApiResponse<CostAllocationRunDetailResponse>` — `201` |
| `GET` | `/runs?legalEntityId=&fiscalYear=` | Riwayat alokasi, terbaru di atas; `fiscalYear` opsional | `CostAllocation : Read` | — | `ApiResponse<List<CostAllocationRunListItemResponse>>` |
| `GET` | `/runs/{id}` | Rincian satu alokasi: jurnal, status, jejak angka per aturan × tujuan | `CostAllocation : Read` | — | `ApiResponse<CostAllocationRunDetailResponse>` |
| `POST` | `/runs/{id}/reallocate` | Alokasi Ulang langkah 1: membalik `JA` yang Berlaku dengan `JB` Menunggu Persetujuan | `CostAllocation : Generate` | `ReallocateCostAllocationRequest` | `ApiResponse<CostAllocationRunDetailResponse>` — `200` |

`POST /runs/{id}/reallocate` menjawab `200`, karena yang dikembalikan adalah keadaan alokasi yang sama, bukan sumber
daya baru. Jurnal `JB` yang lahir dibuka dan diproses lewat endpoint jurnal yang ada.

### `[Tags("Corporate / Accounting / General Ledger")]` — laba rugi per unit

Base URL: `api/v1/corporate/accounting/general-ledger` — controller yang ada.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/unit-income-statement?legalEntityId=&periodCode=` | **Baru** — Rencana (belum tersedia) | Ringkasan laba rugi per unit satu periode | `GeneralLedger : Read` | — | `ApiResponse<UnitIncomeStatementResponse>` |
| `GET` | `/unit-income-statement/detail?legalEntityId=&periodCode=&rowKey=` | **Baru** — Rencana (belum tersedia) | Laba rugi per akun satu baris laporan, sebelum dan sesudah alokasi | `GeneralLedger : Read` | — | `ApiResponse<UnitIncomeStatementDetailResponse>` |
| `GET` | `/unit-income-statement/export?legalEntityId=&periodCode=` | **Baru** — Rencana (belum tersedia) | Unduhan CSV ringkasan | `GeneralLedger : Read` | — | `text/csv` `laba-rugi-per-unit-{periodCode}.csv` |

**Endpoint lama yang perilakunya bertambah (bentuk tidak berubah):**

| Grup | Endpoint | Tambahan |
|---|---|---|
| `Corporate / Accounting / Journal Management / Journal` | `POST /journals/{id}/submit`, `POST /journals/{id}/post` | `422` syarat 11: baris pada akun alokasi di jurnal selain `JA`, `JT`, atau pembalikan penuh atas keduanya. `submit` atas `JA` Ditolak → `409` |
| sama | `POST /journals/{id}/reverse` | Penyesuaian yang menyentuh akun alokasi → `422` syarat 11 |
| sama | `POST /journals`, `PUT /journals/{id}` | Jenis jurnal `JA` dipilih → `422`; `PUT` atas jurnal `JA` → `409` |
| sama | `DELETE /journals/{id}` | Jurnal `JA` Ditolak dapat dihapus (`200`) |
| sama | `GET /journals/{id}` | `availableActions` jurnal `JA` Ditolak hanya `delete` |
| `Corporate - Accounting - Accounting Event` | Pemrosesan otomatis dan `retry` | Kejadian `Gagal` dengan alasan syarat 11 bila aturan posting lama menyentuh akun alokasi (praktis tidak terjadi; aturan posting baru menolaknya) |
| `Corporate / Accounting / Master Data / Posting Rule` | `POST`, `PUT` aturan posting | Baris pada akun alokasi → `409` |
| `Corporate / Accounting / Recurring Journal` | `POST`, `PUT` template | Jenis `JA` → `422` |
| `Corporate / Accounting / Accounting Period` | `GET` daftar/rincian periode | `acceptedJournalTypeCodes` memuat `JA` untuk `Open` dan `SoftClosed` |
| sama | `GET /periods/{id}/closing-checklist` | `warnings` bertambah `ALLOCATION_NOT_RUN` dan `ALLOCATION_STALE` |
| `Corporate / Accounting / General Ledger` | `GET /movements` | Baris jurnal `JA`: `sourceKind = 6`, `sourceLabel` "Alokasi Biaya · {periode}" |
| `Corporate / Accounting / Master Data / Journal Type` | `POST /seed` | Mengisi `JA` bila belum ada |

### Enum baru dan berubah

| Enum | Nilai | Bawaan |
|---|---|---|
| `CostCenterClassification` | `1` `ProfitCenter` (Pusat Laba), `2` `SupportUnit` (Unit Penunjang) | Tidak ada — kosong berarti belum diklasifikasi |
| `CostAllocationRunStatus` | `1` Diajukan, `2` Disetujui, `3` Berlaku, `4` Pembalikan Diproses, `5` Digantikan, `6` Ditolak, `7` Dihapus | Diturunkan, tidak disimpan |
| `CostAllocationPeriodState` | `1` `NotRun` (Belum dijalankan), `2` `InProgress` (Menunggu pengesahan), `3` `Effective` (Berlaku), `4` `Stale` (Usang), `5` `ReversalInProgress` (Pembalikan diproses) | Diturunkan |
| `UnitIncomeStatementGroupKind` | `1` Pusat Laba, `2` Unit Penunjang, `3` Belum Diklasifikasi, `4` Belum Teratribusi | — |
| `LedgerSourceKind` (**berubah**, aditif) | + `6` `CostAllocation` (Alokasi Biaya) | — |

Dikirim sebagai angka; setiap respons membawa pasangan `…Name` berisi label Indonesianya.

### Request

**`SetCostCenterClassificationRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | Badan hukum unit (`VAL-ALC-02`) | — |
| `classification` | `int?` | Tidak | `1`, `2`, atau `null` = kosongkan (`VAL-ALC-03`, `04`) | `2` |

**`SetRevenueAccountMappingRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | Badan hukum akun | — |
| `costCenterId` | `uuid?` | Tidak | Pusat Laba aktif badan hukum yang sama; `null` = hapus peta (`VAL-ALC-05`, `06`) | Id RAD-01 |

**`CreateCostAllocationRuleRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | — | — |
| `sourceCostCenterId` | `uuid` | Ya | Unit Penunjang aktif; belum punya aturan (`VAL-ALC-07`, `08`) | Id LDR-01 |
| `basisUnitName` | `string` | Ya | 1–50 karakter sesudah dipangkas (`VAL-ALC-09`) | "kg cucian" |
| `description` | `string?` | Tidak | ≤ 500 | "Timbangan bagian Laundry per bulan" |
| `isActive` | `bool` | Tidak | Bawaan `true` | `true` |
| `targets` | `CostAllocationRuleTargetRequest[]` | Ya | 1–200 baris, tujuan tidak ganda (`VAL-ALC-10`, `11`) | — |

**`CostAllocationRuleTargetRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `targetCostCenterId` | `uuid` | Ya | Pusat Laba aktif badan hukum yang sama | Id RI-01 |
| `basisValue` | `decimal` | Ya | ≥ 0, ≤ 4 desimal, ≤ 99.999.999.999.999,9999; jumlah semua tujuan > 0 | `1200` |

**`UpdateCostAllocationRuleRequest`** — `basisUnitName`, `description`, `targets` seperti di atas. Sumber tidak dapat
diganti.

**`SetCostAllocationRuleStatusRequest`** — `isActive` (`bool`, wajib). Mengaktifkan memeriksa ulang sumber dan tujuan.

**`SaveCostAllocationSettingRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | — | — |
| `allocationOutAccountId` | `uuid` | Ya | Akun Beban penerima transaksi aktif, belum pernah dipakai, bukan control account (`VAL-ALC-13`..`15`) | Id 6-9200 Alokasi Biaya Keluar |
| `allocationInAccountId` | `uuid` | Ya | Sama; berbeda dari akun Keluar | Id 6-9100 Beban Alokasi Masuk |

**`GenerateCostAllocationRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | — | — |
| `periodCode` | `string` | Ya | Bentuk `YYYY-MM`, periode badan hukum ada (`VAL-ALC-16`) | `"2026-11"` |

**`ReallocateCostAllocationRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `reason` | `string` | Ya | 1–500 karakter sesudah dipangkas (`VAL-ALC-24`) | "Penyesuaian beban Laundry November +Rp 2 jt" |

### Response

**`CostCenterClassificationListResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId` | `uuid` | — |
| `profitCenterCount`, `supportUnitCount`, `unclassifiedCount` | `int` | Hitungan unit belum dihapus |
| `items` | `CostCenterClassificationRowResponse[]` | Urut kode unit |

**`CostCenterClassificationRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `costCenterId`, `costCenterCode`, `costCenterName` | `uuid`, `string`, `string` | Dari `MstCostCenter` |
| `isActive` | `bool` | Status unit di HR |
| `classification`, `classificationName` | `int?`, `string` | `null` → "Belum diklasifikasi" |
| `activeRuleAsSource` | `bool` | Unit menjadi sumber aturan aktif |
| `activeRuleTargetCount` | `int` | Jumlah aturan aktif yang menjadikannya tujuan |
| `revenueMappingCount` | `int` | Jumlah akun yang dipetakan langsung ke unit ini |
| `updatedAt`, `updatedByName` | `date-time?`, `string?` | Perubahan klasifikasi terakhir |

**`RevenueAccountMappingListResponse`** — `legalEntityId`, `mappedAccountCount` (peta langsung), `items`
(`RevenueAccountMappingRowResponse[]`, urut kode akun).

**`RevenueAccountMappingRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `accountId`, `accountCode`, `accountName` | `uuid`, `string`, `string` | Akun Pendapatan |
| `accountLevel`, `parentAccountId` | `int`, `uuid?` | Untuk indentasi pohon |
| `isPostable`, `isActive` | `bool` | — |
| `costCenterId`, `costCenterCode`, `costCenterName` | `uuid?`, `string?`, `string?` | Peta **langsung** |
| `effectiveCostCenterId`, `effectiveCostCenterCode`, `effectiveCostCenterName` | `uuid?`, `string?`, `string?` | Peta **efektif** (langsung atau warisan leluhur terdekat) |
| `inheritedFromAccountCode` | `string?` | Terisi bila peta efektif berasal dari leluhur |

**`CostAllocationRuleListItemResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `id` | `uuid` | — |
| `sourceCostCenterId`, `sourceCostCenterCode`, `sourceCostCenterName` | `uuid`, `string`, `string` | Unit Penunjang |
| `basisUnitName` | `string` | — |
| `targetCount` | `int` | — |
| `isActive` | `bool` | — |
| `isValid` | `bool` | `false` bila sumber/tujuan tidak lagi memenuhi syarat (bagian 32.9 butir 3) |
| `updatedAt`, `updatedByName` | `date-time?`, `string?` | — |

**`CostAllocationRuleDetailResponse`** — semua field daftar ditambah `description`, `totalBasisValue` (`decimal`),
`invalidReasons` (`string[]`), dan `targets` (`CostAllocationRuleTargetResponse[]`: `targetCostCenterId`,
`targetCostCenterCode`, `targetCostCenterName`, `basisValue`, `proportion` — pecahan 0–1, 10 desimal —, `isValid`,
`invalidReason`).

**`CostAllocationSettingResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId` | `uuid` | — |
| `isConfigured` | `bool` | Kedua akun sudah ditetapkan |
| `allocationOutAccountId`, `allocationOutAccountCode`, `allocationOutAccountName` | `uuid?`, `string?`, `string?` | — |
| `allocationInAccountId`, `allocationInAccountCode`, `allocationInAccountName` | `uuid?`, `string?`, `string?` | — |
| `isLocked` | `bool` | `true` bila salah satu akun sudah dipakai jurnal `JA`; pengaturan tidak dapat diubah lagi |

**`CostAllocationSimulationResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId`, `periodCode`, `periodName` | `uuid`, `string`, `string` | — |
| `periodStatus`, `periodStatusName` | `AccountingPeriodStatus`, `string` | — |
| `periodStartDate`, `periodEndDate` | `date-time` | — |
| `periodState`, `periodStateName` | `CostAllocationPeriodState`, `string` | Keadaan alokasi periode |
| `currentRunId`, `currentJournalId`, `currentJournalNumber` | `uuid?`, `uuid?`, `string?` | Alokasi hidup, bila ada |
| `currentRunStatus`, `currentRunStatusName` | `CostAllocationRunStatus?`, `string?` | — |
| `staleUnits` | `CostAllocationStaleUnitResponse[]` | `costCenterId`, `costCenterCode`, `costCenterName`, `storedPoolAmount` (`decimal?`, `null` = belum ada di jejak), `currentPoolAmount` |
| `canGenerate` | `bool` | Syarat Buat Jurnal Alokasi terpenuhi |
| `cannotGenerateReasons` | `string[]` | Bunyi sama dengan penolakan `POST /runs` |
| `rules` | `CostAllocationSimulationRuleResponse[]` | Aturan **aktif**, urut kode sumber |
| `unclassifiedUnits` | `CostAllocationUnclassifiedUnitResponse[]` | `costCenterId`, `costCenterCode`, `costCenterName`, `expenseAmount` |
| `ruleCount`, `skippedRuleCount`, `invalidRuleCount` | `int` | — |
| `totalAllocatedAmount` | `decimal` | Jumlah kolam aturan yang dihitung |

**`CostAllocationSimulationRuleResponse`** — `ruleId`, `sourceCostCenterId`, `sourceCostCenterCode`,
`sourceCostCenterName`, `basisUnitName`, `poolAmount`, `totalBasisValue`, `isValid`, `invalidReason`, `isSkipped`,
`skipReason`, `targets` (`targetCostCenterId`, `targetCostCenterCode`, `targetCostCenterName`, `basisValue`,
`proportion`, `amount`).

**`CostAllocationRunListItemResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `id` | `uuid` | Id alokasi |
| `legalEntityId` | `uuid` | — |
| `accountingPeriodId`, `periodCode`, `periodName` | `uuid`, `string`, `string` | — |
| `journalId`, `journalNumber` | `uuid`, `string` | Jurnal `JA` |
| `journalStatus`, `journalStatusName` | `JournalStatus`, `string` | — |
| `runStatus`, `runStatusName` | `CostAllocationRunStatus`, `string` | Bagian 32.11 |
| `isLiving` | `bool` | Status 1–4 |
| `ruleCount` | `int` | — |
| `totalAmount` | `decimal` | Jumlah kolam |
| `reversalJournalId`, `reversalJournalNumber`, `reversalJournalStatusName` | `uuid?`, `string?`, `string?` | Pembalik, bila ada |
| `createdAt`, `createdByName` | `date-time`, `string?` | Pembuat `JA` |
| `canReallocate` | `bool` | Status Berlaku; **bukan** penanda hak — hak tetap dijaga `403` |

**`CostAllocationRunDetailResponse`** — semua field daftar ditambah `lines`
(`CostAllocationRunLineResponse[]`: `ruleId`, `sourceCostCenterCode`, `sourceCostCenterName`, `basisUnitName`,
`poolAmount`, `totalBasisValue`, `targetCostCenterCode`, `targetCostCenterName`, `basisValue`, `proportion`, `amount`,
`lineOrder`), urut `lineOrder`.

**`UnitIncomeStatementResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId`, `periodCode`, `periodName` | `uuid`, `string`, `string` | — |
| `periodStartDate`, `periodEndDate` | `date-time` | — |
| `allocationState`, `allocationStateName` | `CostAllocationPeriodState`, `string` | — |
| `groups` | `UnitIncomeStatementGroupResponse[]` | Urut: Pusat Laba, Unit Penunjang, Belum Diklasifikasi, Belum Teratribusi; kelompok kosong tidak dikirim |
| `total` | `UnitIncomeStatementAmountsResponse` | Jumlah semua kelompok |
| `notices` | `string[]` | Bagian 32.14 butir 8 |

**`UnitIncomeStatementGroupResponse`** — `groupKind`, `groupName`, `rows` (`UnitIncomeStatementRowResponse[]`),
`subtotal` (`UnitIncomeStatementAmountsResponse`).

**`UnitIncomeStatementRowResponse`** — `rowKey` (`string`: Id unit atau `"UNATTRIBUTED"`), `costCenterId`
(`uuid?`), `costCenterCode`, `costCenterName` (untuk `UNATTRIBUTED`: `null` dan "Belum teratribusi"), `isActive`,
ditambah kelima angka di bawah.

**`UnitIncomeStatementAmountsResponse`** — `revenue`, `directExpense`, `profitBeforeAllocation`, `allocation`,
`profitAfterAllocation` (`decimal`). `allocation` bertanda dampak pada laba: negatif pada pusat laba, positif pada
unit penunjang.

**`UnitIncomeStatementDetailResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| Kepala | — | `legalEntityId`, `periodCode`, `periodName`, `periodStartDate`, `periodEndDate`, `allocationState`, `allocationStateName` |
| `row` | `UnitIncomeStatementRowResponse` | Baris ringkasan yang dibuka, termasuk `groupKind`/`groupName` |
| `sections` | `UnitIncomeStatementDetailSectionResponse[]` | Dua bagian: Pendapatan, Beban |
| `profitBeforeAllocation`, `profitAfterAllocation` | `decimal` | Sama dengan baris ringkasan |

**`UnitIncomeStatementDetailSectionResponse`** — `sectionName`, `lines` (`UnitIncomeStatementDetailLineResponse[]`:
`rowKind` — `FinancialStatementRowKind` yang ada —, `accountId`, `accountCode`, `accountName`, `accountLevel`,
`isAllocationAccount`, `beforeAllocation`, `afterAllocation`), `totalBeforeAllocation`, `totalAfterAllocation`.

### Contoh

`GET api/v1/corporate/accounting/cost-allocation/simulation?legalEntityId={RS}&periodCode=2026-11` (dipotong):

```json
{
  "success": true,
  "message": "Simulasi alokasi biaya November 2026 berhasil dihitung.",
  "data": {
    "periodCode": "2026-11",
    "periodName": "November 2026",
    "periodStatus": 1,
    "periodState": 1,
    "periodStateName": "Belum dijalankan",
    "canGenerate": true,
    "cannotGenerateReasons": [],
    "rules": [
      {
        "sourceCostCenterCode": "LDR-01", "sourceCostCenterName": "Laundry",
        "basisUnitName": "kg cucian", "poolAmount": 20000000.00, "totalBasisValue": 2000.0000,
        "isValid": true, "isSkipped": false,
        "targets": [
          { "targetCostCenterCode": "RI-01", "basisValue": 1200.0000, "proportion": 0.6000000000, "amount": 12000000.00 },
          { "targetCostCenterCode": "IGD-01", "basisValue": 500.0000, "proportion": 0.2500000000, "amount": 5000000.00 },
          { "targetCostCenterCode": "OK-01", "basisValue": 300.0000, "proportion": 0.1500000000, "amount": 3000000.00 }
        ]
      }
    ],
    "unclassifiedUnits": [
      { "costCenterCode": "HD-01", "costCenterName": "Hemodialisa", "expenseAmount": 8000000.00 }
    ],
    "ruleCount": 2,
    "skippedRuleCount": 0,
    "invalidRuleCount": 0,
    "totalAllocatedAmount": 50000000.00
  }
}
```

`POST api/v1/corporate/accounting/cost-allocation/runs` dengan `{ "legalEntityId": "{RS}", "periodCode": "2026-11" }`
→ `201`, `message`: "Jurnal alokasi JA/2026/11/00001 dibuat untuk periode November 2026 dan menunggu persetujuan.",
`data.runStatus = 1`, `data.journalNumber = "JA/2026/11/00001"`, `data.lines` delapan baris. Permintaan yang sama
sekali lagi → `409`:

```json
{
  "success": false,
  "message": "Periode November 2026 sudah punya jurnal alokasi JA/2026/11/00001 (Diajukan). Gunakan Alokasi Ulang untuk mengoreksinya."
}
```

`GET api/v1/corporate/accounting/general-ledger/unit-income-statement?legalEntityId={RS}&periodCode=2026-11`
(dipotong, nilai dalam rupiah):

```json
{
  "success": true,
  "message": "Laba rugi per unit November 2026 berhasil diambil.",
  "data": {
    "allocationState": 3,
    "groups": [
      {
        "groupKind": 1, "groupName": "Pusat Laba",
        "rows": [
          { "rowKey": "{Id RI-01}", "costCenterCode": "RI-01", "costCenterName": "Rawat Inap",
            "revenue": 300000000, "directExpense": 180000000, "profitBeforeAllocation": 120000000,
            "allocation": -26000000, "profitAfterAllocation": 94000000 }
        ]
      },
      {
        "groupKind": 2, "groupName": "Unit Penunjang",
        "rows": [
          { "rowKey": "{Id LDR-01}", "costCenterCode": "LDR-01", "costCenterName": "Laundry",
            "revenue": 0, "directExpense": 20000000, "profitBeforeAllocation": -20000000,
            "allocation": 20000000, "profitAfterAllocation": 0 }
        ]
      },
      {
        "groupKind": 4, "groupName": "Belum Teratribusi",
        "rows": [
          { "rowKey": "UNATTRIBUTED", "costCenterCode": null, "costCenterName": "Belum teratribusi",
            "revenue": 5000000, "directExpense": 0, "profitBeforeAllocation": 5000000,
            "allocation": 0, "profitAfterAllocation": 5000000 }
        ]
      }
    ],
    "notices": [
      "Pendapatan Rp 5.000.000 belum teratribusi ke pusat laba. Petakan akun pendapatannya di Alokasi Biaya.",
      "1 unit belum diklasifikasi."
    ]
  }
}
```

`POST /journals/{id}/submit` untuk JU manual yang mendebit 6-9100 → `422`:

```json
{
  "success": false,
  "message": "Baris ke-2: akun 6-9100 Beban Alokasi Masuk hanya untuk Jurnal Alokasi (JA)."
}
```

### Arti kode status

| Endpoint | Kode | Kapan | Contoh pesan |
|---|---|---|---|
| Semua endpoint baru | `200`/`201` | Berhasil | "Klasifikasi LDR-01 Laundry disimpan: Unit Penunjang." |
| sama | `400` | Penjaga badan hukum; isian kosong atau di luar batas; kode periode salah bentuk; `rowKey` salah bentuk | "Satuan dasar wajib diisi, paling banyak 50 karakter." |
| sama | `403` | Tanpa hak sesuai tabel | "Anda tidak memiliki akses ke menu atau fitur ini." |
| sama | `404` | Unit, akun, aturan, alokasi, atau periode tidak ditemukan | "Periode akuntansi 2026-13 tidak ditemukan." |
| Pengaturan, aturan, Buat Jurnal Alokasi, Alokasi Ulang | `409` | Bentrok keadaan (`VAL-ALC-02`, `04`, `06`..`08`, `10`, `13`..`15`, `17`, `18`, `20`, `25`) | "Unit LDR-01 Laundry masih menjadi sumber aturan aktif dan harus tetap Unit Penunjang." |
| `POST /runs` | `422` | Jenis `JA` belum ada; aturan tidak sah; semua dilewati; syarat jurnal saat `JA` lahir | "Tidak ada biaya unit penunjang yang dapat dialokasikan pada periode November 2026." |
| Ajukan, Sahkan, Balik jurnal | `422` | Syarat 11 | Contoh di atas |

Bunyi lengkap: `contracts/validation-matrix.md` bagian 13.


## `ACC-API-0.25` — Transaksi dan Rekonsiliasi Pajak (ACC-FIN-008-07 Cakupan B)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.25` — status **`approved`** (`GATE-DESAIN-1207`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 7 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@28` (pass 7 Desember 2026), `02-backend-architecture.md` bagian 33 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `cced136b` |
| Traceability | `ACC-DEC-160`, `218`..`221`, `257`..`273`; `04-prd-to-mvp.md` bagian 38; kontrak sumber `ACC-XMOD-0.8` bagian 14 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** Lima endpoint baru di grup General Ledger; nol perubahan pada endpoint lama. Satu aksi hak baru `GeneralLedger : ReadTaxTransaction` di controller yang sama |

### `[Tags("Corporate / Accounting / General Ledger")]` — transaksi dan rekonsiliasi pajak

Base URL: `api/v1/corporate/accounting/general-ledger` — controller yang ada (`GeneralLedgerController`). Semua endpoint
berstatus **Baru — Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/tax-reconciliation?legalEntityId=&periodCode=` | Ringkasan: ketersediaan sumber, sebelas baris pembanding jenis × sisi, setoran masa, catatan | `GeneralLedger : ReadTaxTransaction` | — | `ApiResponse<TaxReconciliationResponse>` |
| `GET` | `/tax-reconciliation/transactions?legalEntityId=&periodCode=&taxType=&sourceModule=&onlyUnlinked=&pageNumber=&pageSize=` | Daftar transaksi pajak berhalaman; `onlyUnlinked=true` = daftar (a) transaksi tanpa jurnal terkait | `GeneralLedger : ReadTaxTransaction` | — | `ApiResponse<TaxTransactionPagedResponse>` |
| `GET` | `/tax-reconciliation/journal-lines?legalEntityId=&periodCode=&taxType=` | Daftar (b) baris jurnal akun bertanda tanpa sumber, satu jenis pajak | `GeneralLedger : ReadTaxTransaction` | — | `ApiResponse<TaxJournalLineListResponse>` |
| `GET` | `/tax-reconciliation/export?legalEntityId=&periodCode=` | Unduhan CSV ringkasan | `GeneralLedger : ReadTaxTransaction` | — | `text/csv` `rekonsiliasi-pajak-{periodCode}.csv` |
| `GET` | `/tax-reconciliation/transactions/export?legalEntityId=&periodCode=&taxType=&sourceModule=` | Unduhan CSV daftar transaksi | `GeneralLedger : ReadTaxTransaction` | — | `text/csv` `transaksi-pajak-{periodCode}.csv` |

### Query

| Class | Ruas |
|---|---|
| `TaxReconciliationQuery` | `legalEntityId` (`uuid`), `periodCode` (`string?`, `YYYY-MM`) |
| `TaxTransactionQuery` | + `taxType` (`int?`, 1–9), `sourceModule` (`string?`: `Finance`/`Payroll`/`Billing`), `onlyUnlinked` (`bool?`, bawaan `false`), `pageNumber` (`int?`, bawaan 1), `pageSize` (`int?`, bawaan 25, 1–100). Unduhan mengabaikan `onlyUnlinked` dan halaman |
| `TaxJournalLineQuery` | `legalEntityId`, `periodCode`, `taxType` (`int?`, **wajib** — `400` bila kosong) |

Seluruh isian query dibuat nullable tanpa `[Required]` supaya pesan kontrak yang tampil, bukan pesan validasi model.

### Respons

**`TaxReconciliationResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId`, `legalEntityName` | `uuid`, `string` | — |
| `periodCode`, `periodName`, `periodStartDate`, `periodEndDate` | `string`, `string`, `date-time` ×2 | — |
| `taggedAccountCount` | `int` | Jumlah akun bertanda Jenis Pajak badan hukum |
| `sources` | `TaxReconciliationSourceResponse[]` | Selalu tiga, urut Finance, Payroll, Billing |
| `depositSource` | `TaxReconciliationSourceResponse` | Ketersediaan antarmuka setoran Finance (`sourceModule` = `Finance`) |
| `rows` | `TaxReconciliationRowResponse[]` | Selalu sebelas, urut tabel `02-backend-architecture.md` bagian 33.7 langkah 1 |
| `deposits` | `TaxReconciliationDepositResponse[]` | Setoran masa ini, urut jenis lalu tanggal |
| `notices` | `string[]` | Bagian 33.7 langkah 7 |

**`TaxReconciliationSourceResponse`** — `sourceModule`, `sourceName`, `availability` (`TaxSourceAvailability`),
`availabilityName`, `message` (`string?`: alasan tidak tersedia), `rowCount` (`int`), `uncountedRowCount` (`int`, baris
gagal pemeriksaan `VAL-TXR-09`), `maskingCorrected` (`bool`).

**`TaxReconciliationRowResponse`** — `taxType` (`AccountTaxType`), `taxTypeName`, `side` (`TaxReconciliationSide`),
`sideName`, `ledgerSideLabel` (`string`, mis. "Kredit akun utang PPh 23"), `expectedSources` (`string[]`), `sourceAmount`
(`decimal?`, `null` bila `NotReconciled`), `ledgerAmount` (`decimal?`), `difference` (`decimal?` = sumber − buku besar),
`status` (`TaxReconciliationStatus`), `statusName`, `statusNote` (`string?`, mis. "Payroll tidak tersedia"),
`unlinkedTransactionCount` (`int`, daftar a), `unreferencedJournalLineCount` (`int`, daftar b).

**`TaxReconciliationDepositResponse`** — `taxType`, `taxTypeName`, `depositDate`, `ntpn`, `amount`, `isCancelled`,
`cancelReason`, `journalNumber` (`string?`, bila kejadian setorannya sudah dijurnal).

**`TaxTransactionPagedResponse`** — `items` (`TaxTransactionRowResponse[]`), `pageNumber`, `pageSize`, `totalData`,
`totalPage`, `sources` (sama dengan ringkasan, supaya layar tahu sumber mana yang kosong karena tidak tersedia). Urut:
modul (Finance, Payroll, Billing), `bookingDate`, `documentNumber`, `rowId`.

**`TaxTransactionRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `sourceModule`, `sourceName`, `rowId` | `string` | — |
| `bookingDate`, `taxPeriodCode` | `date-time`, `string` | — |
| `documentType`, `documentNumber` | `string` | — |
| `taxType`, `taxTypeName`, `direction`, `directionName` | enum + nama | `direction` `AccTaxDirection` |
| `side`, `sideName` | `TaxReconciliationSide` | Sisi pembanding baris |
| `taxBase`, `taxBaseEmptyReason`, `taxRatePercent`, `taxRateEmptyReason` | `decimal?`, `string?` | Apa adanya dari sumber |
| `taxAmount` | `decimal` | **Bertanda**: negatif untuk `Reversal` |
| `rowStatus`, `rowStatusName`, `correctsRowId`, `isCorrected` | — | `AccTaxRowStatus` |
| `counted` | `bool` | `true` bila ikut nilai pembanding |
| `notCountedReason` | `string?` | Mis. "Baris pembalik — tampil, tidak dijumlah ke pembanding", "Dibatalkan", "Kombinasi jenis dan arah tidak dikenal" |
| `depositStatus`, `depositStatusName`, `depositDate`, `ntpn`, `depositNote` | `TaxDepositStatus`, … | Bagian 33.7 langkah 4 |
| `withholdingSlipNumber`, `withholdingSlipEmptyReason` | `string?` | — |
| `journalLinkStatus`, `journalLinkStatusName`, `journalId`, `journalNumber`, `journalNote` | `TaxJournalLinkStatus`, … | Bagian 33.6 langkah 7 |
| `partyKind`, `partyKindName`, `partyName`, `partyTaxIdMasked`, `partyTaxIdEmptyReason` | — | Tersamar (`ACC-DEC-258`) |
| `description` | `string?` | — |

**`TaxJournalLineListResponse`** — `taxType`, `taxTypeName`, `items` (`TaxJournalLineResponse[]`: `journalId`,
`journalNumber`, `accountingDate`, `journalTypeCode`, `accountId`, `accountCode`, `accountName`, `side`, `amount`,
`lineDescription`, `sourceKind` (`LedgerSourceKind` yang ada), `sourceLabel`). Urut tanggal akuntansi lalu nomor jurnal.

### Enum baru

| Enum | Nilai |
|---|---|
| `AccTaxDirection` *(kontrak sumber)* | `1` `WithheldByHospital` (Dipotong/dipungut RS), `2` `WithheldFromHospital` (Dipotong/dipungut pihak lain atas RS), `3` `SelfPaid` (Dibayar sendiri) |
| `AccTaxRowStatus` *(kontrak sumber)* | `1` `Active` (Aktif), `2` `Cancelled` (Dibatalkan), `3` `Reversal` (Pembalik), `4` `Replacement` (Pengganti) |
| `AccTaxPartyKind` *(kontrak sumber)* | `1` `Business` (Badan usaha), `2` `Person` (Orang perorangan), `3` `Unknown` (Tidak dapat dipastikan) |
| `TaxSourceAvailability` | `1` `Available` (Tersedia), `2` `NotRegistered` (Belum menyediakan antarmuka), `3` `Unavailable` (Tidak tersedia menurut modul), `4` `Failed` (Gagal dibaca), `5` `TimedOut` (Tidak menjawab dalam 30 detik) |
| `TaxReconciliationSide` | `1` `LiabilityCredit`, `2` `AssetDebit`, `3` `NotReconciled` |
| `TaxReconciliationStatus` | `1` `Matched` (Cocok), `2` `Mismatched` (Tidak cocok), `3` `SourceIncomplete` (Sumber belum lengkap), `4` `NotReconciled` (Tidak direkonsiliasi) |
| `TaxDepositStatus` | `1` `NotDeposited` (Belum disetor), `2` `PartiallyDeposited` (Disetor sebagian), `3` `Deposited` (Disetor), `4` `DepositedByWithholder` (Disetor pemotong), `5` `SeeMonthlyDeposit` (Lihat setoran PPN masa ini), `6` `FollowsOriginalPeriod` (Mengikuti masa asal), `7` `Unavailable` (Status setor tidak tersedia) |
| `TaxJournalLinkStatus` | `1` `Linked`, `2` `JournalInOtherMonth`, `3` `JournalNotPosted`, `4` `EventNotJournaled`, `5` `EventNotFound`, `6` `NoEventReference` |

Dikirim sebagai angka, seperti `AccountType`. `AccountTaxType` yang ada (`ACC-API-0.22`) dipakai untuk jenis pajak.

### Contoh

`GET api/v1/corporate/accounting/general-ledger/tax-reconciliation?legalEntityId={RS}&periodCode=2027-08` (dipotong):

```json
{
  "success": true,
  "message": "Rekonsiliasi pajak Agustus 2027 berhasil diambil.",
  "data": {
    "periodCode": "2027-08",
    "periodName": "Agustus 2027",
    "taggedAccountCount": 9,
    "sources": [
      { "sourceModule": "Finance", "sourceName": "Finance", "availability": 1, "availabilityName": "Tersedia", "message": null, "rowCount": 41, "uncountedRowCount": 0, "maskingCorrected": false },
      { "sourceModule": "Payroll", "sourceName": "Payroll", "availability": 2, "availabilityName": "Belum menyediakan antarmuka", "message": "Modul Payroll belum menyediakan antarmuka transaksi pajak.", "rowCount": 0, "uncountedRowCount": 0, "maskingCorrected": false },
      { "sourceModule": "Billing", "sourceName": "Billing", "availability": 2, "availabilityName": "Belum menyediakan antarmuka", "message": "Modul Billing belum menyediakan antarmuka transaksi pajak.", "rowCount": 0, "uncountedRowCount": 0, "maskingCorrected": false }
    ],
    "rows": [
      { "taxType": 3, "taxTypeName": "PPh 23", "side": 1, "ledgerSideLabel": "Kredit akun utang PPh 23", "expectedSources": ["Finance"], "sourceAmount": 1000000, "ledgerAmount": 1000000, "difference": 0, "status": 1, "statusName": "Cocok", "statusNote": null, "unlinkedTransactionCount": 0, "unreferencedJournalLineCount": 0 },
      { "taxType": 1, "taxTypeName": "PPh 21", "side": 1, "ledgerSideLabel": "Kredit akun utang PPh 21", "expectedSources": ["Payroll", "Finance"], "sourceAmount": 2000000, "ledgerAmount": 15000000, "difference": -13000000, "status": 3, "statusName": "Sumber belum lengkap", "statusNote": "Payroll tidak tersedia", "unlinkedTransactionCount": 0, "unreferencedJournalLineCount": 1 }
    ],
    "notices": [
      "Modul Payroll belum menyediakan antarmuka transaksi pajak.",
      "Modul Billing belum menyediakan antarmuka transaksi pajak."
    ]
  }
}
```

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil, **termasuk** saat sebagian atau seluruh sumber tidak tersedia | "Transaksi pajak Agustus 2027 berhasil diambil: 41 baris." |
| `400` | Penjaga badan hukum; periode salah bentuk; `taxType`, `sourceModule`, `pageNumber`, `pageSize` tidak sah; `taxType` kosong di `/journal-lines` | "Kode periode harus berbentuk YYYY-MM." |
| `403` | Tanpa `GeneralLedger : ReadTaxTransaction` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Periode tidak ditemukan | "Periode akuntansi 2099-01 tidak ditemukan." |
| `422` | Unduhan melebihi 50.000 baris (pola unduhan Buku Besar yang ada) | "Transaksi pajak terlalu banyak untuk diunduh sekaligus (50.001 baris). Persempit saringan." |

Bunyi lengkap: `contracts/validation-matrix.md` bagian 14.

## `ACC-API-0.26` — Persetujuan Bertingkat Jurnal (ACC-FIN-004)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.26` — status **`approved`** (`GATE-DESAIN-1207B`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 7 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@29` (pass 7 Desember 2026), `02-backend-architecture.md` bagian 34 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `cced136b` |
| Traceability | `ACC-DEC-274`..`296`; PRD `ACC-FIN-PRD-001` ACC-FIN-004; `04-prd-to-mvp.md` bagian 39 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** Empat endpoint baru di grup Journal, sembilan endpoint di grup baru Journal Approval Rule. Request lama tidak berubah; response lama **bertambah** isian (aditif). **Perilaku baru pada endpoint lama:** `POST /journals/{id}/approve` dan `/reject` menjadi endpoint **tingkat 1** — pada jurnal yang sedang di tingkat 2/3 menjawab `409`; `approve` dapat menjawab `403` bila pelaku sudah menyetujui tingkat lain pada putaran itu; `approve` tidak lagi selalu memindahkan status ke `Approved` (hanya pada tingkat terakhir). Selama tabel ambang kosong, perilaku seluruh endpoint lama sama dengan sekarang |

### `[Tags("Corporate / Accounting / Journal Management / Journal")]` — persetujuan bertingkat

Base URL: `api/v1/corporate/accounting/journals` — controller jurnal yang ada. `{id}` = Id jurnal.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/approve` | Sudah ada — **perilaku bertambah** | Menyetujui jurnal di **tingkat 1** | `Journal : Approve` | — | `ApiResponse<JournalDetailResponse>` — `200` |
| `POST` | `/{id}/reject` | Sudah ada — **perilaku bertambah** | Menolak jurnal di **tingkat 1**, atau jurnal `Approved` sebelum disahkan | `Journal : Approve` | `RejectJournalRequest` (lama) | `ApiResponse<JournalDetailResponse>` — `200` |
| `POST` | `/{id}/approve/level-2` | **Baru** — Rencana (belum tersedia) | Menyetujui jurnal di tingkat 2 | `Journal : ApproveLevel2` | — | `ApiResponse<JournalDetailResponse>` — `200` |
| `POST` | `/{id}/reject/level-2` | **Baru** — Rencana (belum tersedia) | Menolak jurnal di tingkat 2 | `Journal : ApproveLevel2` | `RejectJournalRequest` (lama) | `ApiResponse<JournalDetailResponse>` — `200` |
| `POST` | `/{id}/approve/level-3` | **Baru** — Rencana (belum tersedia) | Menyetujui jurnal di tingkat 3 | `Journal : ApproveLevel3` | — | `ApiResponse<JournalDetailResponse>` — `200` |
| `POST` | `/{id}/reject/level-3` | **Baru** — Rencana (belum tersedia) | Menolak jurnal di tingkat 3 | `Journal : ApproveLevel3` | `RejectJournalRequest` (lama) | `ApiResponse<JournalDetailResponse>` — `200` |
| `GET` | `/` | Sudah ada — **query bertambah** | Daftar jurnal; `awaitingMyAction=true` menyaring jurnal yang menunggu tindakan pengguna | `Journal : Read` | `JournalPagedQuery` + `awaitingMyAction` | `ApiResponse<PagedResult<JournalListResponse>>` (+2 isian) |
| `GET` | `/{id}` | Sudah ada — **response bertambah** | Rincian jurnal beserta `approvalProgress` | `Journal : Read` | — | `ApiResponse<JournalDetailResponse>` (+`approvalProgress`) |
| `POST` | `/{id}/submit` | Sudah ada — **perilaku bertambah** | Ajukan membuka putaran dan menilai jumlah tingkat | `Journal : Submit` | — | `ApiResponse<JournalDetailResponse>` — `200`; pesan menyebut jumlah tingkat bila > 1 |
| `POST` | `/{id}/reverse` | Sudah ada — **perilaku bertambah** | Jurnal pembalik/penyesuaian lahir dengan putaran 1 | `Journal : Reverse` | — | Sama; pesan menyebut jumlah tingkat bila > 1 |

**Alamat sebagai tingkat yang dilihat (`ACC-DEC-291`, `296` butir 2).** Penyetuju memanggil alamat tingkat yang ia lihat
di layar. Alamat yang tingkatnya bukan tingkat berjalan dijawab `409` dengan tingkat terkini — tidak pernah dihitung
untuk tingkat lain. Frontend memilih alamat dari `approvalProgress.currentLevel`: `1` → `approve`/`reject`; `2` →
`approve/level-2`/`reject/level-2`; `3` → `approve/level-3`/`reject/level-3`. Jurnal `Approved` ditolak lewat `/reject`.

**Kode status endpoint Setujui/Tolak:**

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil | "Jurnal disetujui di tingkat 1 dari 3. Menunggu persetujuan tingkat 2." |
| `400` | Alasan tolak kosong atau > 500 (lama) | "Alasan penolakan wajib diisi." |
| `403` | Tanpa hak tingkat (filter); pembuat menyetujui sendiri (lama); sudah menyetujui tingkat lain pada putaran ini | "Anda sudah menyetujui jurnal ini di tingkat 1. Setiap tingkat harus disetujui orang yang berbeda." |
| `404` | Jurnal tidak ada | Pesan lama |
| `409` | Status bukan menunggu (lama); tingkat alamat ≠ tingkat berjalan; tingkat melebihi jumlah tingkat; jurnal sudah disetujui semua tingkat (alamat tingkat 2/3); tabrakan index | "Jurnal sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman." |

### `[Tags("Corporate / Accounting / Master Data / Journal Approval Rule")]` — matriks ambang

Base URL: `api/v1/corporate/accounting/master-data/journal-approval-rules` — controller baru
`JournalApprovalRuleController`, sembilan endpoint baseline master (`ACC-DEC-296` butir 5).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | **Baru** — Rencana (belum tersedia) | Saringan bawaan, ukuran halaman, kolom urut, pilihan tingkat | `JournalApprovalRule : Read` | — | `ApiResponse<JournalApprovalRuleFilterMetadataResponse>` |
| `GET` | `/summary?legalEntityId=` | **Baru** — Rencana (belum tersedia) | Ringkasan ambang badan hukum | `JournalApprovalRule : Read` | — | `ApiResponse<JournalApprovalRuleSummaryResponse>` |
| `GET` | `/` | **Baru** — Rencana (belum tersedia) | Daftar ambang berhalaman | `JournalApprovalRule : Read` | `JournalApprovalRuleQuery` | `ApiResponse<PagedResult<JournalApprovalRuleResponse>>` |
| `GET` | `/options?legalEntityId=&journalTypeId=&onlyActive=` | **Baru** — Rencana (belum tersedia) | Pilihan ambang untuk pemilih | `JournalApprovalRule : Read` | — | `ApiResponse<List<JournalApprovalRuleOptionResponse>>` |
| `GET` | `/{id}` | **Baru** — Rencana (belum tersedia) | Rincian satu ambang | `JournalApprovalRule : Read` | — | `ApiResponse<JournalApprovalRuleResponse>` |
| `POST` | `/` | **Baru** — Rencana (belum tersedia) | Menambah ambang | `JournalApprovalRule : Create` | `CreateJournalApprovalRuleRequest` | `ApiResponse<JournalApprovalRuleResponse>` — `201` |
| `PUT` | `/{id}` | **Baru** — Rencana (belum tersedia) | Mengubah nominal mulai, jumlah tingkat, keterangan, aktif | `JournalApprovalRule : Update` | `UpdateJournalApprovalRuleRequest` | `ApiResponse<JournalApprovalRuleResponse>` — `200` |
| `PATCH` | `/{id}/status` | **Baru** — Rencana (belum tersedia) | Mengaktifkan atau menonaktifkan ambang | `JournalApprovalRule : Update` | `UpdateJournalApprovalRuleStatusRequest` | `ApiResponse<JournalApprovalRuleResponse>` — `200` |
| `DELETE` | `/{id}` | **Baru** — Rencana (belum tersedia) | Menghapus ambang (tandai hapus) | `JournalApprovalRule : Delete` | — | `ApiResponse<JournalApprovalRuleDeleteResponse>` — `200` |

**Kode status grup ini:** `200`/`201` berhasil; `400` isian tidak sah (`VAL-APR-02`..`06`); `403` tanpa hak; `404`
ambang tidak ada atau dihapus; `409` ambang kembar (`VAL-APR-07`), urutan tingkat turun (`VAL-APR-08`), jenis jurnal
nonaktif saat menambah (`VAL-APR-03`).

### Enum baru

| Enum | Nilai | Bawaan |
|---|---|---|
| `JournalApprovalLevelState` | `1` `Approved` (Disetujui), `2` `Waiting` (Menunggu), `3` `Rejected` (Ditolak), `4` `NotReached` (Belum sampai) | Tidak ada — dihitung |
| `JournalApprovalRoundOutcome` | `1` `InProgress` (Berjalan), `2` `Approved` (Disetujui), `3` `Rejected` (Ditolak) | Tidak ada — dihitung |

Dikirim sebagai angka dengan pasangan `...Name` berlabel Indonesia, seperti `JournalApprovalAction`. `JournalStatus`
tidak bertambah nilai.

### Request

**`JournalPagedQuery`** — isian baru:

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `awaitingMyAction` | `bool?` | Tidak | `true` = hanya jurnal Menunggu Persetujuan yang tingkat berjalannya dipegang hak pengguna, bukan buatannya, dan belum ia setujui di tingkat lain pada putaran itu; `false`/kosong = tanpa saringan ini | `?awaitingMyAction=true&pageSize=25` |

**`JournalApprovalRuleQuery`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | Badan hukum aktif (penjaga) | Id RS Quilvian |
| `journalTypeId` | `uuid?` | Tidak | — | Id JU |
| `isActive` | `bool?` | Tidak | — | `true` |
| `search` | `string?` | Tidak | ≤ 100; dicocokkan ke kode/nama jenis jurnal | "JU" |
| `sortBy` | `string` | Tidak | `journalTypeCode` (bawaan), `startAmount`, `requiredApprovalLevels`, `updateDateTime`; urutan sekunder selalu `startAmount` naik | `startAmount` |
| `sortDirection` | `string` | Tidak | `asc` (bawaan) / `desc` | `asc` |
| `pageNumber`, `pageSize` | `int` | Tidak | ≥ 1; 1–100, bawaan 25 | `1`, `100` |

**`CreateJournalApprovalRuleRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | Badan hukum aktif (`VAL-APR-02`) | Id RS Quilvian |
| `journalTypeId` | `uuid` | Ya | Ada, belum dihapus, aktif (`VAL-APR-03`) | Id JU |
| `startAmount` | `decimal` | Ya | ≥ 0, paling banyak 2 desimal, ≤ 9.999.999.999.999.999,99 (`VAL-APR-04`) | `100000000` |
| `requiredApprovalLevels` | `int` | Ya | 1, 2, atau 3 (`VAL-APR-05`) | `3` |
| `description` | `string?` | Tidak | ≤ 500, dipangkas (`VAL-APR-06`) | "Kebijakan Direksi No. 12/2026" |
| `isActive` | `bool` | Tidak | Bawaan `true`; `true` memicu pemeriksaan urutan (`VAL-APR-08`) | `true` |

**`UpdateJournalApprovalRuleRequest`** — `startAmount`, `requiredApprovalLevels`, `description`, `isActive` dengan aturan
yang sama. Badan hukum dan jenis jurnal **tidak** dapat diubah; untuk memindahkan ambang ke jenis lain, hapus lalu buat
baru.

**`UpdateJournalApprovalRuleStatusRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `isActive` | `bool` | Ya | `true` memicu pemeriksaan urutan; `false` tanpa pemeriksaan | `false` |

### Response

**`JournalListResponse`** — isian baru:

| Field | Tipe | Keterangan |
|---|---|---|
| `currentApprovalLevel` | `int?` | Tingkat yang menunggu; hanya pada status Menunggu Persetujuan (`1` untuk jurnal tanpa putaran) |
| `requiredApprovalLevels` | `int?` | Jumlah tingkat putaran berjalan; hanya pada status Menunggu Persetujuan. Layar: "Tingkat {current} dari {required}" |

**`JournalDetailResponse`** — isian baru `approvalProgress` (`JournalApprovalProgressResponse`):

| Field | Tipe | Keterangan |
|---|---|---|
| `currentRound` | `int` | `0` = belum pernah diajukan sejak fitur ini |
| `currentLevel` | `int?` | Tingkat yang menunggu; hanya saat Menunggu Persetujuan. Dipakai frontend memilih alamat Setujui/Tolak |
| `requiredLevels` | `int?` | Jumlah tingkat putaran berjalan; `1` untuk jurnal menunggu/disetujui tanpa putaran; `null` bila belum pernah diajukan |
| `hasSnapshot` | `bool` | `false` = jurnal tanpa potret — tampil 1 tingkat tanpa keterangan ambang |
| `rounds` | `JournalApprovalRoundResponse[]` | Terbaru di atas |

**`JournalApprovalRoundResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `roundNumber` | `int` | — |
| `journalTypeId`, `journalTypeCode`, `journalTypeName` | `uuid`, `string`, `string` | Jenis jurnal **saat diajukan** |
| `basisAmount` | `decimal` | Total debit saat diajukan |
| `ruleStartAmount` | `decimal?` | Nominal mulai ambang yang dipakai; `null` = tanpa ambang yang cocok (1 tingkat) |
| `requiredLevels` | `int` | 1–3 |
| `submittedBy`, `submittedByName`, `submittedAt` | `uuid`, `string?`, `date-time` | — |
| `outcome`, `outcomeName` | `JournalApprovalRoundOutcome`, `string` | Dihitung |
| `rejectedLevel` | `int?` | Tingkat tempat ditolak; `null` bila tidak ditolak **atau** ditolak sesudah seluruh tingkat setuju (lihat `rejectedAt`) |
| `rejectedBy`, `rejectedByName`, `rejectedAt`, `rejectionReason` | `uuid?`, `string?`, `date-time?`, `string?` | Terisi bila putaran ditolak |
| `levels` | `JournalApprovalLevelResponse[]` | Tingkat 1..`requiredLevels` |

**`JournalApprovalLevelResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `level` | `int` | — |
| `state`, `stateName` | `JournalApprovalLevelState`, `string` | Dihitung |
| `actionBy`, `actionByName`, `actionAt`, `reason` | `uuid?`, `string?`, `date-time?`, `string?` | Terisi bila `Approved` atau `Rejected`. Tingkat `Waiting` **tidak** menyebut calon penyetuju |

**`JournalApprovalResponse`** (riwayat lama) — isian baru `approvalRound` (`int`, `0` untuk riwayat sebelum fitur) dan
`approvalLevel` (`int?`, terisi pada Setujui/Tolak selama menunggu).

**Contoh `approvalProgress`** — JU/2026/12/00031 Rp 120.000.000, putaran 1, sudah disetujui tingkat 1:

```json
{
  "currentRound": 1,
  "currentLevel": 2,
  "requiredLevels": 3,
  "hasSnapshot": true,
  "rounds": [
    {
      "roundNumber": 1,
      "journalTypeCode": "JU",
      "journalTypeName": "Jurnal Umum",
      "basisAmount": 120000000.00,
      "ruleStartAmount": 100000000.00,
      "requiredLevels": 3,
      "submittedByName": "Staf A",
      "submittedAt": "2026-12-08T02:10:00Z",
      "outcome": 1,
      "outcomeName": "Berjalan",
      "rejectedLevel": null,
      "levels": [
        { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "Supervisor B", "actionAt": "2026-12-08T03:00:00Z" },
        { "level": 2, "state": 2, "stateName": "Menunggu" },
        { "level": 3, "state": 4, "stateName": "Belum sampai" }
      ]
    }
  ]
}
```

**`JournalApprovalRuleResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `id`, `legalEntityId` | `uuid` | — |
| `journalTypeId`, `journalTypeCode`, `journalTypeName`, `journalTypeIsActive` | `uuid`, `string`, `string`, `bool` | — |
| `startAmount` | `decimal` | Nominal mulai, termasuk batas bawah |
| `nextStartAmount` | `decimal?` | Nominal mulai ambang **aktif** berikutnya pada jenis yang sama; `null` untuk ambang tertinggi atau ambang nonaktif. Layar: "Rp {start} sampai sebelum Rp {next}" / "Rp {start} ke atas" |
| `requiredApprovalLevels` | `int` | 1–3 |
| `description` | `string?` | — |
| `isActive` | `bool` | Nonaktif = diabaikan saat menilai pengajuan |
| `createDateTime`, `updateDateTime` | `date-time`, `date-time?` | — |

**`JournalApprovalRuleOptionResponse`** — `id`, `journalTypeCode`, `startAmount`, `requiredApprovalLevels`, `isActive`,
`label` ("JU mulai Rp 100.000.000 → 3 tingkat").

**`JournalApprovalRuleSummaryResponse`** — `totalRule`, `activeRule`, `inactiveRule`, `journalTypeWithActiveRule`,
`activeJournalTypeWithoutRule` (jenis jurnal aktif tanpa ambang aktif = 1 tingkat).

**`JournalApprovalRuleFilterMetadataResponse`** — `defaultFilter` (`JournalApprovalRuleDefaultFilterResponse`:
`isActive`, `search`, `journalTypeId`, `sortBy`, `sortDirection`), `pageSizeOptions` `[10, 25, 50, 100]`,
`sortableFields`, `levelOptions` `[1, 2, 3]`, `maxApprovalLevels` `3`.

**`JournalApprovalRuleDeleteResponse`** — `id`, `journalTypeCode`, `startAmount`, `isDelete` (`true`).

Bunyi lengkap pesan: `contracts/validation-matrix.md` bagian 15.

## `ACC-API-0.27` — Persetujuan Bertingkat Anggaran dan Tutup Periode (ACC-FIN-028)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.27` — status **`approved`** (`GATE-DESAIN-1208`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 8 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@30` (pass 8 Desember 2026), `02-backend-architecture.md` bagian 35 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `a1e6a093` |
| Traceability | `ACC-DEC-297`..`306`; PRD `ACC-FIN-PRD-001` ACC-FIN-028; `04-prd-to-mvp.md` bagian 40 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** Empat endpoint baru di grup Budget, empat di grup Accounting Period, dua di grup Journal Approval Rule. Request lama tidak berubah; response lama **bertambah** isian (aditif); enum `JournalApprovalRoundOutcome` bertambah nilai `4`. **Perilaku baru pada endpoint lama:** `POST /budgets/{id}/approve`, `/reject`, `POST /periods/{id}/approve-closing`, `/reject-closing` menjadi endpoint **tingkat 1** — pada pengajuan yang sedang di tingkat 2/3 menjawab `409`. Selama pengaturan kosong, seluruh perilaku dan pesan sama dengan `ACC-API-0.26` |

### `[Tags("Corporate / Accounting / Budget")]` — persetujuan bertingkat anggaran

Base URL: `api/v1/corporate/accounting/budgets` — controller anggaran yang ada. `{id}` = Id versi anggaran.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/submit` | Sudah ada — **perilaku bertambah** | Ajukan membuka putaran dan membekukan jumlah tingkat | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` — `200`; pesan menyebut jumlah tingkat bila > 1 |
| `POST` | `/{id}/withdraw` | Sudah ada — **perilaku bertambah** | Tarik di tingkat mana pun; mengakhiri putaran | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/approve` | Sudah ada — **perilaku bertambah** | Menyetujui di **tingkat 1** | `Budget : Approve` | — | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/reject` | Sudah ada — **perilaku bertambah** | Menolak di **tingkat 1** | `Budget : Approve` | `RejectBudgetRequest` (lama) | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/approve/level-2` | **Baru** — Rencana (belum tersedia) | Menyetujui di tingkat 2 | `Budget : ApproveLevel2` | — | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/reject/level-2` | **Baru** — Rencana (belum tersedia) | Menolak di tingkat 2 | `Budget : ApproveLevel2` | `RejectBudgetRequest` (lama) | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/approve/level-3` | **Baru** — Rencana (belum tersedia) | Menyetujui di tingkat 3 | `Budget : ApproveLevel3` | — | `ApiResponse<BudgetDetailResponse>` — `200` |
| `POST` | `/{id}/reject/level-3` | **Baru** — Rencana (belum tersedia) | Menolak di tingkat 3 | `Budget : ApproveLevel3` | `RejectBudgetRequest` (lama) | `ApiResponse<BudgetDetailResponse>` — `200` |
| `GET` | `/` | Sudah ada — **response bertambah** | Daftar versi anggaran | `Budget : Read` | `BudgetPagedQuery` (lama) | `ApiResponse<PagedResult<BudgetListResponse>>` (+2 isian) |
| `GET` | `/{id}` | Sudah ada — **response bertambah** | Rincian versi beserta `approvalProgress` | `Budget : Read` | — | `ApiResponse<BudgetDetailResponse>` (+`approvalProgress`) |

**Kode status Setujui/Tolak anggaran:**

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil | "Anggaran 2027 versi 2 disetujui di tingkat 1 dari 3. Menunggu persetujuan tingkat 2." |
| `400` | Alasan tolak kosong atau > 500 (lama) | "Alasan penolakan wajib diisi, paling banyak 500 karakter." |
| `403` | Tanpa hak tingkat (filter); pengaju menyetujui/menolak (lama); sudah menyetujui tingkat lain pada putaran ini | "Anda sudah menyetujui anggaran ini di tingkat 1. Setiap tingkat harus disetujui orang yang berbeda." |
| `404` | Anggaran tidak ada | Pesan lama |
| `409` | Status bukan Diajukan (lama); tingkat alamat ≠ tingkat berjalan; tingkat melebihi jumlah tingkat; sudah disetujui semua tingkat (alamat 2/3); bentrok bersamaan | "Anggaran sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman." |

### `[Tags("Corporate / Accounting / Accounting Period")]` — persetujuan bertingkat penutupan

Base URL: `api/v1/corporate/accounting/periods` — controller periode yang ada. `{id}` = Id periode.

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/submit-closing` | Sudah ada — **perilaku bertambah** | Ajukan penutupan membuka putaran; kini di bawah kunci per periode | `AccountingPeriod : Close` | `SubmitPeriodClosingRequest` (lama) | `ApiResponse<PeriodClosingApprovalResponse>` — `200` |
| `POST` | `/{id}/approve-closing` | Sudah ada — **perilaku bertambah** | Menyetujui penutupan di **tingkat 1** | `AccountingPeriod : Approve` | `ApprovePeriodClosingRequest` (lama) | `ApiResponse<PeriodClosingApprovalResponse>` — `200` |
| `POST` | `/{id}/reject-closing` | Sudah ada — **perilaku bertambah** | Menolak penutupan di **tingkat 1** | `AccountingPeriod : Approve` | `RejectPeriodClosingRequest` (lama) | `ApiResponse<PeriodClosingApprovalResponse>` — `200` |
| `POST` | `/{id}/approve-closing/level-2` | **Baru** — Rencana (belum tersedia) | Menyetujui penutupan di tingkat 2 | `AccountingPeriod : ApproveLevel2` | `ApprovePeriodClosingRequest` (lama) | Sama |
| `POST` | `/{id}/reject-closing/level-2` | **Baru** — Rencana (belum tersedia) | Menolak penutupan di tingkat 2 | `AccountingPeriod : ApproveLevel2` | `RejectPeriodClosingRequest` (lama) | Sama |
| `POST` | `/{id}/approve-closing/level-3` | **Baru** — Rencana (belum tersedia) | Menyetujui penutupan di tingkat 3 | `AccountingPeriod : ApproveLevel3` | `ApprovePeriodClosingRequest` (lama) | Sama |
| `POST` | `/{id}/reject-closing/level-3` | **Baru** — Rencana (belum tersedia) | Menolak penutupan di tingkat 3 | `AccountingPeriod : ApproveLevel3` | `RejectPeriodClosingRequest` (lama) | Sama |
| `GET` | `/{id}/closing-checklist` | Sudah ada — **response bertambah** | Daftar periksa beserta `approvalProgress` dan `availableActions` | `AccountingPeriod : Read` | — | `ApiResponse<PeriodClosingChecklistResponse>` (+2 isian) |
| `GET` | `/{id}/closing-history` | Sudah ada — **response bertambah** | Riwayat penutupan dengan putaran, tingkat, dan nama pelaku | `AccountingPeriod : Read` | — | `ApiResponse<List<PeriodClosingApprovalResponse>>` (+3 isian) |
| `GET` | `/` | Sudah ada — **response bertambah** | Daftar periode | `AccountingPeriod : Read` | Lama | `AccountingPeriodResponse` +2 isian |

**Kode status Setujui/Tolak penutupan:** `200` berhasil ("Penutupan periode Januari 2027 disetujui di tingkat 1 dari 2.
Menunggu persetujuan tingkat 2."); `400` alasan tolak kosong (lama); `403` tanpa hak tingkat, pengaju menyetujui (lama),
sudah menyetujui tingkat lain pada putaran ini; `404` periode tidak ada; `409` tidak sedang menunggu (lama), tingkat
alamat ≠ tingkat berjalan, tingkat melebihi jumlah tingkat, bentrok bersamaan.

**Alamat sebagai tingkat yang dilihat (pola `ACC-DEC-296` butir 2).** Frontend memilih alamat dari
`approvalProgress.currentLevel`: `1` → `approve`/`reject` (`approve-closing`/`reject-closing`); `2` → `…/level-2`; `3` →
`…/level-3`. Alamat yang tingkatnya bukan tingkat berjalan dijawab `409` dengan tingkat terkini.

### `[Tags("Corporate / Accounting / Master Data / Journal Approval Rule")]` — jumlah tingkat per proses

Base URL: `api/v1/corporate/accounting/master-data/journal-approval-rules` — controller yang ada; Tag dan rute tidak
berubah, label Resource di Akses Role menjadi "Approval Rule".

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/process-levels?legalEntityId=` | **Baru** — Rencana (belum tersedia) | Jumlah tingkat Anggaran dan Penutupan Periode badan hukum (selalu dua baris) | `JournalApprovalRule : Read` | — | `ApiResponse<List<ApprovalProcessLevelResponse>>` |
| `PUT` | `/process-levels` | **Baru** — Rencana (belum tersedia) | Mengubah jumlah tingkat satu proses (tambah bila belum ada) | `JournalApprovalRule : Update` | `UpdateApprovalProcessLevelRequest` | `ApiResponse<ApprovalProcessLevelResponse>` — `200` |

**Kode status grup ini:** `200` berhasil; `400` badan hukum kosong, proses tidak dikenal, jumlah tingkat di luar 1–3
(`VAL-APR-02`, `19`, `20`); `403` tanpa hak; `409` bentrok bersamaan (`VAL-APR-32`).

### Enum

| Enum | Nilai | Bawaan |
|---|---|---|
| `ApprovalLevelProcess` (**baru**) | `1` `Budget` (Anggaran), `2` `PeriodClosing` (Penutupan Periode) | Tidak ada — wajib diisi |
| `JournalApprovalRoundOutcome` (**bertambah**) | `1` `InProgress`, `2` `Approved`, `3` `Rejected`, **`4` `Withdrawn` (Ditarik)** — `4` hanya muncul pada anggaran | Tidak ada — dihitung |
| `JournalApprovalLevelState` | Tidak berubah; kini juga dipakai jejak anggaran dan penutupan | — |

Dikirim sebagai angka dengan pasangan `...Name` berlabel Indonesia. `BudgetStatus` dan `AccountingPeriodStatus` tidak
bertambah nilai.

### Request

**`UpdateApprovalProcessLevelRequest`**

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `legalEntityId` | `uuid` | Ya | Badan hukum aktif (`VAL-APR-02`) | Id RS Quilvian |
| `process` | `ApprovalLevelProcess` | Ya | `1` atau `2` (`VAL-APR-19`) | `1` |
| `requiredApprovalLevels` | `int` | Ya | 1, 2, atau 3 (`VAL-APR-20`) | `3` |

`RejectBudgetRequest`, `SubmitPeriodClosingRequest`, `ApprovePeriodClosingRequest`, `RejectPeriodClosingRequest` tidak
berubah dan dipakai juga oleh endpoint tingkat 2/3.

### Response

**`BudgetListResponse`** dan **`AccountingPeriodResponse`** — isian baru:

| Field | Tipe | Keterangan |
|---|---|---|
| `currentApprovalLevel` (anggaran) / `currentClosingApprovalLevel` (periode) | `int?` | Tingkat yang menunggu; hanya pada Diajukan / Menunggu Persetujuan Penutupan (`1` tanpa putaran) |
| `requiredApprovalLevels` (anggaran) / `requiredClosingApprovalLevels` (periode) | `int?` | Jumlah tingkat putaran berjalan. Layar: "Tingkat {current} dari {required}" |

**`BudgetDetailResponse.approvalProgress`** (`BudgetApprovalProgressResponse`) dan
**`PeriodClosingChecklistResponse.approvalProgress`** (`PeriodClosingApprovalProgressResponse`) — bentuk sama:

| Field | Tipe | Keterangan |
|---|---|---|
| `currentRound` | `int` | `0` = belum pernah diajukan sejak fitur ini |
| `currentLevel` | `int?` | Tingkat yang menunggu; dipakai frontend memilih alamat |
| `requiredLevels` | `int?` | `1` bila menunggu/selesai tanpa putaran; `null` bila belum pernah diajukan |
| `hasSnapshot` | `bool` | `false` = tanpa potret, tampil 1 tingkat |
| `rounds[]` | Putaran, terbaru di atas | `roundNumber`, `requiredLevels`, `submittedBy`, `submittedByName`, `submittedAt`, `outcome`, `outcomeName`, `rejectedLevel`, `rejectedBy`, `rejectedByName`, `rejectedAt`, `rejectionReason`, `withdrawnAt` (anggaran saja), `levels[]` |
| `rounds[].levels[]` | Tingkat 1..N | `level`, `state`, `stateName`, `actionBy`, `actionByName`, `actionAt`, `reason` (anggaran) / `note` (penutupan). Tingkat `Waiting` tidak menyebut calon penyetuju |

**`PeriodClosingChecklistResponse.availableActions`** — `string[]`: `submit`, `approve`, `reject` (bagian 35.10 backend).
`canSubmitClosing` lama tetap dikirim.

**`PeriodClosingApprovalResponse`** — isian baru `approvalRound` (`int`), `approvalLevel` (`int?`), `actionByName`
(`string?`). **`BudgetApprovalResponse`** — isian baru `approvalRound`, `approvalLevel`.

**`ApprovalProcessLevelResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `legalEntityId` | `uuid` | — |
| `process`, `processName` | `ApprovalLevelProcess`, `string` | "Anggaran" / "Penutupan Periode" |
| `requiredApprovalLevels` | `int` | `1` bila belum diatur |
| `isConfigured` | `bool` | `false` = belum pernah diatur (perilaku lama) |
| `updatedByName`, `updatedAt` | `string?`, `date-time?` | Pengubah terakhir; kosong bila belum diatur |

**Contoh `approvalProgress` anggaran** — Anggaran 2027 versi 2, putaran 2 sesudah putaran 1 ditarik:

```json
{
  "currentRound": 2,
  "currentLevel": 2,
  "requiredLevels": 3,
  "hasSnapshot": true,
  "rounds": [
    {
      "roundNumber": 2, "requiredLevels": 3, "submittedByName": "Staf Anggaran E",
      "submittedAt": "2026-12-10T02:00:00Z", "outcome": 1, "outcomeName": "Berjalan",
      "levels": [
        { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "Supervisor F", "actionAt": "2026-12-10T03:00:00Z" },
        { "level": 2, "state": 2, "stateName": "Menunggu" },
        { "level": 3, "state": 4, "stateName": "Belum sampai" }
      ]
    },
    {
      "roundNumber": 1, "requiredLevels": 3, "submittedByName": "Staf Anggaran E",
      "submittedAt": "2026-12-09T02:00:00Z", "outcome": 4, "outcomeName": "Ditarik",
      "withdrawnAt": "2026-12-09T08:00:00Z",
      "levels": [
        { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "Supervisor F" },
        { "level": 2, "state": 1, "stateName": "Disetujui", "actionByName": "Manajer Keuangan G" },
        { "level": 3, "state": 4, "stateName": "Belum sampai" }
      ]
    }
  ]
}
```

Bunyi lengkap pesan: `contracts/validation-matrix.md` bagian 16.

## `ACC-API-0.28` — Realisasi Anggaran Beban (ACC-FIN-015)

| Field | Nilai |
|---|---|
| Versi | `ACC-API-0.28` — status **`approved`** (`GATE-DESAIN-1214`) |
| Owner | Rizki |
| `approved_by` / `approved_at` | Rizki, 14 Desember 2026 |
| `input_revision` | `00-interview-decisions.md@32` (pass 14 Desember 2026), `02-backend-architecture.md` bagian 36 |
| `input_hash` | Tidak dihitung — mengikuti kebiasaan amendment sebelumnya; acuan source `rizkiG` `ba7b30e6` |
| Traceability | `ACC-DEC-314`..`324`; PRD `ACC-FIN-PRD-001` ACC-FIN-015; `04-prd-to-mvp.md` bagian 41 |
| Dampak kompatibilitas | **Tidak mematahkan bentuk.** Dua endpoint baru di grup General Ledger; satu enum baru hanya di respons. **Perilaku baru pada endpoint lama (aturan tolak bertambah, bentuk tidak berubah):** `PUT /budgets/{id}/lines` dan `POST /budgets/{id}/lines/import` dapat menjawab `400` untuk baris akun alokasi; `POST /budgets/{id}/submit` dapat menjawab `422`; `PUT /cost-allocation/settings` menjawab `409` yang sudah ada juga bila akun sudah dianggarkan. Selama akun alokasi belum diatur, anggaran berperilaku sama dengan `ACC-API-0.27`. Endpoint target pendapatan tidak berubah |

### `[Tags("Corporate / Accounting / General Ledger")]` — realisasi anggaran beban

Base URL: `api/v1/corporate/accounting/general-ledger` — controller buku besar yang ada (`ACC-DEC-321`).

| Method | Path | Status | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|---|
| `GET` | `/expense-budget-actuals` | **Baru** — Rencana (belum tersedia) | Anggaran Beban lawan realisasi beban langsung per akun untuk bulan terpilih, kumulatif, dan setahun, untuk semua unit atau satu unit | `GeneralLedger : Read` (atribut) **dan** `Budget : Read` (diperiksa controller) | `ExpenseBudgetActualQuery` | `ApiResponse<ExpenseBudgetActualResponse>` |
| `GET` | `/expense-budget-actuals/export` | **Baru** — Rencana (belum tersedia) | Unduh CSV realisasi anggaran beban | Sama | `ExpenseBudgetActualQuery` | Berkas `text/csv`, nama `realisasi-anggaran-beban_{periode}.csv` atau `realisasi-anggaran-beban_{periode}_{kode unit}.csv` |

### Request

**`ExpenseBudgetActualQuery`**

| Field | Tipe | Wajib | Bawaan | Validasi |
|---|---|:---:|---|---|
| `LegalEntityId` | `Guid` | Ya | — | Penjaga badan hukum yang ada (`VAL-RAB-01`) |
| `PeriodCode` | `string`, maks 7 | Ya | — | Bentuk `YYYY-MM` → `400`; tidak ditemukan → `404` (`VAL-RAB-02`, `03`) |
| `CostCenterId` | `Guid?` | Tidak | `null` = semua unit | Unit badan hukum itu yang tidak dihapus, aktif maupun nonaktif → selain itu `400` (`VAL-RAB-04`) |

Parameter lain yang terkirim (`IncludeZeroAccounts`) diabaikan.

### Response

**`ExpenseBudgetActualResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear` | — | Periode terpilih |
| `PeriodMonth` | `int` | 1–12 |
| `PeriodStartDate`, `PeriodEndDate` | `DateTime` | Rentang bulan terpilih |
| `YearToDateStartDate` | `DateTime` | Awal tahun buku periode itu |
| `BudgetAvailable` | `bool` | `false` bila tahun buku itu belum punya versi anggaran Disetujui |
| `BudgetId` | `Guid?` | Versi anggaran yang dipakai |
| `BudgetVersionNo` | `int?` | Contoh `2` |
| `BudgetApprovedAt` | `DateTime?` | Waktu versi itu disetujui |
| `BudgetUnavailableReason` | `string?` | "Belum ada anggaran disetujui untuk 2020." |
| `CostCenterId`, `CostCenterCode`, `CostCenterName` | `Guid?`, `string?`, `string?` | Unit terpilih; `null` = semua unit |
| `CostCenterNotice` | `string?` | Bila unit dipilih: "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung." |
| `AllocationNotice` | `string?` | Bila akun alokasi sudah diatur: "Realisasi adalah beban langsung. Akun alokasi biaya 6-9100 dan 6-9200 tidak dihitung." |
| `Rows` | `List<ExpenseBudgetActualRowResponse>` | Hierarki akun Beban tanpa akun alokasi, urut kode; akun nol di semua nilai tidak dikirim |
| `Total` | `ExpenseBudgetActualAmountsResponse` | Total Beban |

**`ExpenseBudgetActualRowResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `RowKind` | `int` (`FinancialStatementRowKind`) | `1` `Account` untuk akun tanpa anak, `2` `Group` untuk induk |
| `AccountId`, `ParentAccountId` | `Guid`, `Guid?` | `ParentAccountId` = induk tampilan |
| `AccountCode`, `AccountName` | `string` | — |
| `Depth` | `int` | Mulai 0 |
| `IsActive` | `bool` | Akun nonaktif tetap tampil bila bernilai |
| `Amounts` | `ExpenseBudgetActualAmountsResponse` | Untuk induk = jumlah keturunan; selisih, persen, dan tanda dihitung dari jumlah itu |

**`ExpenseBudgetActualAmountsResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `MonthBudget` | `decimal?` | Anggaran bulan terpilih; `0` bila akun tidak dianggarkan; `null` bila `BudgetAvailable = false` |
| `MonthActual` | `decimal` | Realisasi beban langsung bulan terpilih |
| `MonthVariance` | `decimal?` | Realisasi − anggaran; positif = melebihi |
| `MonthUsage` | `decimal?` | Persen terpakai, dua desimal; `null` bila anggaran ≤ 0 atau tidak tersedia |
| `MonthFlag` | `int?` (`BudgetUsageFlag`) | `1` Melebihi anggaran, `2` Tanpa anggaran, `null` tanpa tanda |
| `YearToDateBudget`, `YearToDateActual`, `YearToDateVariance`, `YearToDateUsage`, `YearToDateFlag` | sama | Januari s.d. bulan terpilih |
| `AnnualBudget` | `decimal?` | Anggaran setahun |
| `RemainingBudget` | `decimal?` | Anggaran setahun − realisasi kumulatif; negatif bila sudah melampaui |

### Contoh respons (dipotong)

```json
{
  "periodCode": "2027-07",
  "periodName": "Juli 2027",
  "fiscalYear": 2027,
  "periodMonth": 7,
  "budgetAvailable": true,
  "budgetVersionNo": 2,
  "budgetUnavailableReason": null,
  "costCenterId": null,
  "costCenterCode": null,
  "allocationNotice": "Realisasi adalah beban langsung. Akun alokasi biaya 6-9100 dan 6-9200 tidak dihitung.",
  "rows": [
    {
      "rowKind": 1, "accountCode": "6-1100", "accountName": "Beban Listrik", "depth": 1,
      "amounts": {
        "monthBudget": 50000000, "monthActual": 56000000, "monthVariance": 6000000, "monthUsage": 112.00, "monthFlag": 1,
        "yearToDateBudget": 350000000, "yearToDateActual": 330000000, "yearToDateVariance": -20000000, "yearToDateUsage": 94.29, "yearToDateFlag": null,
        "annualBudget": 600000000, "remainingBudget": 270000000
      }
    },
    {
      "rowKind": 1, "accountCode": "6-5300", "accountName": "Beban Perbaikan Gedung", "depth": 1,
      "amounts": {
        "monthBudget": 0, "monthActual": 4000000, "monthVariance": 4000000, "monthUsage": null, "monthFlag": 2,
        "yearToDateBudget": 0, "yearToDateActual": 4000000, "yearToDateVariance": 4000000, "yearToDateUsage": null, "yearToDateFlag": 2,
        "annualBudget": 0, "remainingBudget": -4000000
      }
    }
  ]
}
```

### Arti kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil — termasuk bila tahun buku belum punya versi Disetujui (bukan galat) | "Realisasi anggaran beban Juli 2027 badan hukum … unit semua unit berhasil diambil; anggaran: Anggaran 2027 versi 2." |
| `400` | Bentuk periode salah; unit tidak ada di badan hukum itu; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." / "Unit biaya tidak ditemukan pada badan hukum ini." |
| `403` | Tanpa `GeneralLedger : Read` (filter) atau tanpa `Budget : Read` (controller) | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |

### `[Tags("Corporate / Accounting / Budget")]` — aturan tolak baru pada endpoint lama

Base URL: `api/v1/corporate/accounting/budgets`. Request dan response **tidak berubah**.

| Method | Path | Status | Perilaku baru | Hak akses | Kode baru |
|---|---|---|---|---|---|
| `PUT` | `/{id}/lines` | Sudah ada — **aturan bertambah** | Baris akun alokasi ditolak kecuali baris warisan (`VAL-BGT-18`); galat masuk daftar galat per baris yang ada | `Budget : Update` (lama) | `400` (bentuk galat lama) |
| `POST` | `/{id}/lines/import` | Sudah ada — **aturan bertambah** | Sama, galat menyebut nomor baris dan kolom CSV | `Budget : Update` (lama) | `400` (bentuk galat lama) |
| `POST` | `/{id}/submit` | Sudah ada — **aturan bertambah** | Baris tersimpan pada akun alokasi menolak pengajuan | `Budget : Update` (lama) | `422` "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: 6-9100 · Laundry. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya." |

### `[Tags("Corporate / Accounting / Cost Allocation")]` — aturan tolak baru pada endpoint lama

Base URL: `api/v1/corporate/accounting/cost-allocation`. Request dan response **tidak berubah**.

| Method | Path | Status | Perilaku baru | Hak akses | Kode |
|---|---|---|---|---|---|
| `PUT` | `/settings` | Sudah ada — **aturan bertambah** | Akun yang baru dipilih dan sudah dipakai baris anggaran mana pun ditolak (`VAL-ALC-14` diperluas) | `CostAllocation : Update` (lama) | `409` dengan teks lama "Akun {kode} {nama} sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." |

### Enum

| Enum | Nilai | Bawaan |
|---|---|---|
| `BudgetUsageFlag` (**baru**, hanya di respons) | `1` `OverBudget` — Melebihi anggaran; `2` `NoBudget` — Tanpa anggaran | Tidak ada; field bertipe `int?`, `null` = tanpa tanda |

`RowKind` memakai `FinancialStatementRowKind` yang ada. Bunyi lengkap pesan: `contracts/validation-matrix.md` bagian 17.
