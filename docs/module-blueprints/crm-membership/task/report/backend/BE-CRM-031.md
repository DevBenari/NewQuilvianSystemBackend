# Laporan Perubahan Backend — `BE-CRM-031`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-031` |
| Judul | Endpoint metadata, rekap, dan rincian pembayaran Rekap Iuran Membership (`ReadFeeRecap`) |
| Slice | `MVP-3`, `EPIC CRM-10` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-031` |
| Trace | `FR-CRM-101` s.d. `FR-CRM-107`; `CRM-DEC-036` s.d. `042`, `046`, `048`, `053`; `CRM-ASM-002`; `VAL-23`, `VAL-24`, `VAL-26`; `INV-15`; `S6-G-01`, `02`, `04`; `02-backend-architecture.md` bagian 15.3, 15.7, 15.8 |
| Contract version | API `v3` (query, item, `totals`, metadata, kode status), izin `v2`, validasi `v2`, `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Dependency | `BE-CRM-030` selesai (port `QueryChargeRecapRows` dan `GetPaymentLinesAsync`) |
| Klasifikasi | `MEDIUM`: tiga endpoint baca baru dengan aksi izin baru, kueri gabungan CRM + Billing dalam satu SQL, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | Service, DTO, dua enum, controller, `Program.cs`, `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Kode selesai. Kriteria sisi service, controller, dan izin terbukti di harness. `AT-52`, `AT-53`, dan `NFR-011` terbukti 2026-12-04 dengan akun asli; tanda Perlu Refund terbukti pada data asli. `AT-64` lewat alur Kasir **terhalang**: Billing belum punya jalur pembalikan tender (lihat pembaruan 2026-12-04) |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`) untuk service dan enum; `MasterData` untuk controller dan DTO (tempat `PatientMembershipController` yang sudah ada) |
| Keberlakuan | `NEW CODE` (service, DTO, enum, tiga action); `TOUCHED LEGACY` pada `PatientMembershipController` (konstruktor + tiga action, action lama tidak ditulis ulang) dan `Program.cs` (satu `AddScoped`) |
| Entity / tabel baru | Tidak ada. `QBE-MOD-002`/`003`, `QBE-NAM-*`, `QBE-CFG-*` tidak terpicu |
| QBE yang berlaku | `QBE-SVC-001` (kueri di service, controller hanya memetakan hasil), `QBE-MOD-001` (Billing dibaca lewat port CRM, bukan `DbSet` Billing), `QBE-DTO-001` (respons DTO, bukan entity) |
| Pemeriksa QBE | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Path <6 berkas> -Mode ReportOnly`: 0 VIOLATION, 0 REVIEW, `PASS`. Kontrol negatif: berkas sementara `ZzzKontrolQbe.cs` (`[Table]` tanpa `IdentityModel`/konfigurasi/prefiks) kena 3 VIOLATION (`QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002`), lalu dihapus |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database |
| Swagger | Tanpa `<summary>` XML pada action. Keterangan perilaku hanya di `<summary>` properti DTO. `admin/fee-recap/filters/metadata` dideklarasikan tepat sesudah konstruktor |

## 1. Masalah yang diselesaikan

Layar Rekap Iuran Membership (`FE-CRM-010` s.d. `012`) sudah selesai dengan API tiruan, tetapi backend
belum punya endpoint-nya. Staf CRM dan Finance belum bisa melihat, per pendaftaran beriuran, berapa iuran
yang ditagih, berapa yang sudah masuk, dan pendaftaran mana yang perlu ditindaklanjuti (tidak sesuai,
perlu refund, pembayaran dibalik).

## 2. Proses bisnis

- Petugas Finance membuka Rekap Iuran. Tanpa filter, rekap menampilkan pendaftaran **Baru** bulan
  berjalan menurut tanggal daftar WIB. Data Lama (`LegacyImport`) tidak pernah tampil.
- Dengan dasar **Tanggal Lunas**, pendaftaran 30 Nov yang lunas 2 Des muncul di rekap Desember. Yang
  belum lunas tidak ikut. Lunas 1 Des 23.30 WIB masuk hari 1 Des.
- Gold Rp 2.400.000 dibayar Rp 1.000.000 lalu dibatalkan sebelum aktif: baris bertanda
  **Batal – Perlu Refund** Rp 1.000.000. Gold yang sudah Aktif lalu dibatalkan atas permintaan pasien
  **tidak** bertanda (`CRM-DEC-013`, penajaman `1b-F`).
- Transfer Gold dibalik di Kasir tanpa kabar ke CRM: membership masih Aktif, tagihan kembali Belum
  Dibayar. Baris bertanda **Tidak Sesuai** ("Membership berjalan tetapi iuran tidak lunas") dan
  **Pembayaran Dibalik**.
- Ringkasan di atas tabel menjumlah seluruh baris yang cocok filter, bukan hanya halaman yang tampil.
- Klik baris membuka rincian pembayaran: cara bayar, nominal, kwitansi, status, dan waktu pembalikan.
  Nama/catatan kasir dan referensi penyedia tidak dikirim.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/.../MasterData/Controllers/PatientMembershipController.cs` | Pola action, `BuildEnumOptions`, `NormalizePaging`, respons `ApiResponse` |
| `Areas/.../Membership/Services/PatientMembershipStatusResolver.cs` | `GetTodayWib`, `TimeZone` (batas hari WIB) |
| `Areas/.../Membership/Services/PatientMembershipService.cs` | Pola pencarian (`ToLower().Contains`) dan `PagedResult` |
| `Areas/.../MasterData/Models/MstPatientMembership.cs`, konfigurasinya | `JoinDate` bertipe `date`, `ActivatedAt`, `CancellationCategory`, `FeeAmountSnapshot`, `PaymentDueAt` |
| `Areas/.../Billing/Services/BillingMembershipFeeService.cs` | `SettledAt` dikosongkan saat tagihan tidak lagi Lunas; `QueryChargeRecapRows`, `GetPaymentLinesAsync` (`BE-CRM-030`) |
| `Repositories/Configurations/.../BilMembershipFeeChargeConfiguration.cs` | Index unik `MembershipId`: paling banyak satu tagihan per membership, jadi left join tidak menggandakan baris |
| Frontend `patient-membership-fee-recap-*` | Nama ruas, nilai query string, `membershipTierOptions` (`value`/`label`), bentuk `PagedResult` datar + `totals` |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Enums/MembershipFeeRecapDateBasis.cs` | Baru | `Registration = 1`, `Paid = 2` |
| `Areas/HealthServices/PatientManagement/Membership/Enums/MembershipFeeRecapFlag.cs` | Baru | `Mismatch = 1`, `RefundPending = 2`, `Reversed = 3` |
| `Areas/HealthServices/PatientManagement/MasterData/DTOs/PatientMembershipFeeRecapDtos.cs` | Baru | `PatientMembershipFeeRecapQuery`, `...Item`, `...Totals`, `...PageResponse` (`PagedResult<Item>` + `Totals`), `PatientMembershipFeePaymentResponse`, `...MetadataResponse` beserta opsi dan bawaan filter |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapService.cs` | Baru | Lihat 3.3 |
| `Areas/HealthServices/PatientManagement/MasterData/Controllers/PatientMembershipController.cs` | Diperbarui | Konstruktor + `PatientMembershipFeeRecapService`. Action `GetFeeRecapFilterMetadata` (tepat sesudah konstruktor), `GetFeeRecap`, `GetFeeRecapPayments`, ketiganya `[AccessAction("ReadFeeRecap", "Read Membership Fee Recap", Description = "Melihat dan mengunduh rekap iuran membership", AccessType = AccessTypes.Read, SortOrder = 7)]` dan `[AccessPermission("PatientMembership", "ReadFeeRecap")]`. CRLF dipertahankan |
| `Program.cs` | Diperbarui | `AddScoped<PatientMembershipFeeRecapService>()` di blok service membership |
| `Tests/.../Infrastructure/DbTagihanSqlite.cs` | Baru | Basis data SQLite uji tagihan dipindah dari `MembershipFeeChargePortBillingTests` agar dipakai ulang. Konverter `DateTimeOffset` diganti ke tick UTC (lihat catatan harness) |
| `Tests/.../MembershipFeeChargePortBillingTests.cs` | Diperbarui | Memakai `DbTagihanSqlite` bersama; isi uji tidak berubah |
| `Tests/.../PatientMembershipFeeRecapServiceTests.cs` | Baru | 31 kasus atas service + Billing sungguhan (lihat bagian 5) |
| `Tests/.../PatientMembershipFeeRecapControllerTests.cs` | Baru | 5 kasus pemetaan HTTP (400, 404, 200) |
| `Tests/.../MembershipPermissionRegistryTests.cs` | Diperbarui | Tiga action rekap ikut validator registri izin; uji baru atribut izin rekap dan `GET /admin` tetap `Read` |
| `Tests/.../Infrastructure/MembershipHarness.cs`, `MembershipReadAndTierControllerTests.cs`, `MembershipRegisterTests.cs` | Diperbarui | Konstruktor controller menerima service rekap |

### 3.3 Cara kerja service rekap

| Bagian | Isi |
| --- | --- |
| Validasi filter | `registrationType`: kosong = `New`, `All` = Baru/Perpanjangan/Upgrade, nama lain (termasuk `LegacyImport` dan angka seperti `4`) → 400 `VAL-23`. `startDate` > `endDate` → 400 `VAL-24`. `search` setelah dipangkas 1–2 atau > 100 karakter → 400 `VAL-26`. `dateBasis`, `paymentStatus`, `flag` di luar pilihan → 400 dengan pesan berbahasa Indonesia. Nilai sah tidak peka huruf besar/kecil. `sortBy` tak dikenal memakai bawaan; `pageSize` dibatasi 1–100 |
| Kueri | `MstPatientMembership` (`!IsDelete`, jenis terpilih) **left join** `QueryChargeRecapRows()` pada `MembershipId`, nama pasien/No. RM dan nama tingkat lewat navigasi. Satu SQL; Billing tidak dibaca lewat `DbSet` di CRM |
| Dasar tanggal | `Registration`: `JoinDate` antara `startDate` dan `endDate` (kolom `date`). `Paid`: tagihan `PAID` dan `SettledAt` ∈ [`startDate` 00.00 WIB, `endDate + 1` 00.00 WIB), dikirim sebagai instan UTC. Tanggal kosong = bulan berjalan WIB |
| Nominal | `feeAmount` = nominal tagihan, atau `FeeAmountSnapshot` bila belum ada tagihan. `paidAmount` = dana bersih tagihan (0 bila belum ada). `outstandingAmount` = 0 bila tagihan Dibatalkan. `paymentDueAt` tagihan, atau milik membership bila belum ada tagihan. `paymentStatus` = kode Billing atau `NO_CHARGE` |
| Tanda (`DC-16`) | (a) tagihan `PAID` dan membership Menunggu Pembayaran atau Batal kategori Tidak Dibayar. (b) membership Aktif/Terjadwal dan (tanpa tagihan atau tagihan tidak `PAID`). Perlu Refund: Batal, dana bersih > 0, dan (`ActivatedAt` kosong atau kategori Salah Input). `hasReversal` dari baris tagihan. Seluruhnya ekspresi kueri, sehingga bisa disaring, dijumlah, dan di-paging |
| Total | `QueryTotals`: satu kueri agregat `GROUP BY` konstan atas seluruh baris yang cocok filter (tanpa `LIMIT`) |
| Urutan | `registrationDate` (bawaan), `paidAt` (bawaan bila `dateBasis = Paid`), `memberNumber`, `feeAmount`; arah bawaan `desc`. Urutan kedua `MemberNumber`, lalu `MembershipId`, agar paging stabil |
| Rincian pembayaran | Membership tidak ada, terhapus, atau `LegacyImport` → `null` (controller 404). Belum ada tagihan → daftar kosong (200). Selain itu baris `GetPaymentLinesAsync` + `statusName` (Berhasil / Sedang diproses / Dibalik) |
| Metadata | Pilihan jenis, dasar tanggal, Status Bayar, status membership (label Indonesia), tanda, urutan, ukuran halaman, tingkat (`membershipTierOptions` dari master, tanpa yang terhapus), bawaan filter (bulan berjalan WIB), `exportMaxDays` (`PatientMembership:FeeRecapExportMaxDays`, bawaan 366, untuk `BE-CRM-032`) |
| Baca saja (`INV-15`) | Semua kueri `AsNoTracking`; tidak ada `SaveChanges` dan tidak ada transaksi |

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | Tiga endpoint baru (API `v3`). Tidak ada endpoint lama yang berubah |
| Izin | Aksi baru `PatientMembership : ReadFeeRecap` (Read, SortOrder 7). Terdaftar di registri saat backend dijalankan; pemasangan ke jabatan adalah `BE-CRM-035` |
| Database | Tidak ada perubahan skema, migration, maupun eksekusi |
| Data minimum | Item rekap tanpa NIK, No. Telp, alamat (`S6-G-04`). Rincian tanpa nama/ID kasir, catatan kasir, referensi penyedia (`CRM-DEC-048`). NIK dan No. Telp bukan kunci pencarian rekap |

## 4. Dokumentasi endpoint

#### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `/v1/health-services/patient-management/master-data/patient-memberships`

| Method | Path | Kegunaan | Hak akses | Respons |
| --- | --- | --- | --- | --- |
| `GET` | `/admin/fee-recap/filters/metadata` | Pilihan filter dan bawaan | `PatientMembership : ReadFeeRecap` | `ApiResponse<PatientMembershipFeeRecapMetadataResponse>` |
| `GET` | `/admin/fee-recap` | Rekap satu baris per pendaftaran beriuran + `totals` | `PatientMembership : ReadFeeRecap` | `ApiResponse<PatientMembershipFeeRecapPageResponse>`; 400 dengan pesan `VAL-23`/`24`/`26` |
| `GET` | `/admin/fee-recap/{membershipId}/payments` | Rincian pembayaran satu pendaftaran | `PatientMembership : ReadFeeRecap` | `ApiResponse<List<PatientMembershipFeePaymentResponse>>`; 404 "Membership tidak ditemukan atau bukan pendaftaran beriuran." |

Contoh: `GET .../admin/fee-recap?registrationType=All&dateBasis=Paid&startDate=2026-12-01&endDate=2026-12-31&flag=RefundPending`

## 5. Verifikasi

Proyek uji `PatientManagementTests` di repository masih gagal kompilasi karena `Infrastructure/BayiUji.cs:77`
(modul lain). Uji dijalankan di salinan proyek uji
`C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt`, seperti `BE-CRM-030`
(tanpa `BayiUji.cs` dan tiga uji bayi, `btrim` ditambahkan ke penyaring fungsi `TestDatabase.cs`).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | Build succeeded | `PASS` | Log build |
| `dotnet test --filter PatientMembershipFeeRecapServiceTests\|MembershipFeeChargePortBillingTests` (salinan) | 39 dari 39 lulus | `PASS` | Keluaran test |
| Uji mutasi pada service (empat cacat sekaligus): saringan jenis dilepas, `SettledAt < until` → `<=`, syarat "belum aktif atau salah input" Perlu Refund dibuang, Terjadwal dibuang dari tanda (b) | Tepat 4 uji gagal: `AT38`, `AT43`, `AT46`, `AT45`. Setelah dipulihkan (mtime diperbarui) lulus kembali | `PASS` | Keluaran test |
| Penerjemahan Npgsql (`ToQueryString`, tanpa koneksi) untuk empat kombinasi filter | Satu SQL halaman (`LEFT JOIN` ke `BilMembershipFeeCharge`, tanda sebagai `CASE`/`EXISTS`, `LIMIT`) dan satu SQL total (`sum`/`count ... FILTER`, tanpa `LIMIT`). Batas hari dikirim sebagai parameter `timestamptz` UTC | `PASS` | Uji `Kueri_rekap_dan_total_diterjemahkan_Npgsql_menjadi_satu_SQL` |
| `dotnet test --filter PatientMembershipFeeRecapControllerTests|MembershipPermissionRegistryTests|MembershipReadAndTierControllerTests|MembershipRegisterTests` (salinan) | Lulus seluruhnya (bersama uji rekap: 74 dari 74) | `PASS` | Keluaran test |
| `dotnet test` seluruh salinan proyek | 497 uji: 480 lulus, 16 dilewati (uji PostgreSQL sungguhan tanpa `QUILVIAN_PG_PROOF_CONNECTION`), 1 gagal: `ManifestDanProfilTests.Governance_SourcePilotTidakBerubahDariCommitInduk` (butuh akar repository Git; sama dengan `BE-CRM-030`) | `EXISTING / ENVIRONMENT ISSUE` | Keluaran test |
| Pemeriksa QBE + kontrol negatif | `PASS`; kontrol `Zzz*` kena 3 VIOLATION | `PASS` | Keluaran pemeriksa |

Uji `PatientMembershipFeeRecapServiceTests` (jam dibekukan 4 Des 2026 09.00 WIB):

| Uji | Yang dibuktikan |
| --- | --- |
| `AT38` | Bawaan hanya Baru; `All` tiga jenis tanpa Data Lama dan tanpa yang terhapus; `upgrade` (huruf kecil) diterima |
| `AT39` (4 kasus) | `LegacyImport`, `4`, `1`, `Baru` → 400 dengan pesan `VAL-23` |
| `VAL24`, `VAL26` (6 kasus) | Tanggal terbalik ditolak, tanggal sama diterima; kata kunci 2 karakter (juga setelah dipangkas) dan 101 karakter ditolak, 3 dan 100 diterima |
| Filter tidak dikenal | Status bayar, tanda (termasuk angka `2`), dasar tanggal → 400; nilai sah tidak peka huruf |
| `AT42` | Daftar 30 Nov lunas 2 Des: muncul di November (Tanggal Daftar) dan Desember (Tanggal Lunas); yang belum lunas tidak muncul pada Tanggal Lunas |
| `AT43` | Lunas 1 Des 23.30 WIB masuk 1 Des, bukan 2 Des. Kontrol batas: 30 Nov 23.59 WIB tidak masuk 1 Des; 2 Des 00.00 WIB masuk 2 Des |
| Bulan bawaan | Tanggal kosong = 1–31 Des 2026; 30 Nov dan 1 Jan tidak ikut |
| `AT44` | Lunas + Menunggu, dan Lunas + Batal Tidak Dibayar → tidak sesuai (a) dengan alasan yang benar |
| `AT45` | Aktif dibayar sebagian, Aktif tanpa tagihan (`NO_CHARGE`), Terjadwal belum dibayar → (b). Kontrol: Aktif lunas dan Menunggu belum bayar tidak bertanda |
| `AT46` | Lunas lalu Kedaluwarsa, Upgraded, dan Batal permintaan pasien saat Aktif → tidak bertanda |
| Perlu Refund | Batal sebelum aktif (tagihan Dibatalkan, dana Rp 1.000.000), digantikan upgrade, salah input walau sempat aktif → bertanda dengan nominal = dana bersih; kontrol: batal tanpa dana dan tanpa tagihan tidak. Total 3 baris Rp 4.600.000 |
| Saringan dan total | `pageSize = 1`: satu item, `totalData`/`totals` atas empat baris (iuran, dibayar, sisa, Perlu Refund). Saringan `RefundPending`, `Mismatch`, `Reversed`, `NO_CHARGE`, `PAID`, status Aktif |
| Tingkat, pencarian, urutan | Saringan tingkat; cari nama, nomor tagihan, No. RM, nomor membership (huruf kecil); NIK tidak mencocokkan; urutan nominal naik, bawaan tanggal daftar turun, tanggal daftar naik |
| Tanpa tagihan | Nominal dari `FeeAmountSnapshot`, sisa = iuran, batas bayar milik membership, label status Indonesia |
| `AT40`/`AT41` | Satu baris rekap dengan dua pembayaran: transfer `REVERSED` "Dibalik" dengan `reversedAt`, tunai `SUCCEEDED` "Berhasil". `paidAmount` rekap = ringkasan yang dibaca Kasir |
| `AT64` | Tender dibalik tanpa kabar ke CRM: tidak sesuai (b) + Pembayaran Dibalik. `ChangeTracker` kosong dan jejak membership, tagihan, serta riwayat status sama persis sebelum dan sesudah membuka rekap, metadata, dan rincian (`INV-15`, bagian dari `AT-65`) |
| Rincian 404/kosong | Data Lama, terhapus, tidak dikenal → `null`; belum ada tagihan atau belum dibayar → daftar kosong |
| `AT56`/`AT66` | JSON rekap tanpa NIK, No. Telp, alamat; JSON rincian tanpa catatan kasir, referensi penyedia, ID kasir; properti rincian persis tujuh. Kontrol: data itu memang ada di basis data |
| Metadata | Nilai pilihan sesuai kontrak, tanpa `LegacyImport`, tingkat dari master, label "Menunggu Pembayaran", `exportMaxDays` 366 |
| Npgsql (4 kasus) | Lihat tabel di atas |

**Catatan harness.** Konverter `DateTimeOffsetToBinaryConverter` bawaan EF menyandikan jam **lokal**
beserta offset, sehingga 1 Des 23.30 +07:00 tersimpan lebih besar daripada 1 Des 17.00 UTC dan batas
hari WIB salah di SQLite (uji `AT43` sempat gagal karena itu). Harness kini menyimpan tick UTC, sama
seperti PostgreSQL `timestamptz` yang membandingkan instan. Ini artefak harness, bukan cacat produksi:
SQL Npgsql membandingkan `SettledAt` dengan parameter UTC. Uji `BE-CRM-030` tetap lulus dengan konverter
baru karena kesetaraan `DateTimeOffset` membandingkan instan.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-38`, `AT-39` | Terpenuhi (service + controller) | Uji `AT38`, `AT39`, controller 400 |
| `AT-40`, `AT-41` | Terpenuhi di harness atas Billing sungguhan | Uji `AT40_AT41` |
| `AT-42`, `AT-43` | Terpenuhi | Uji `AT42`, `AT43` + mutasi |
| `AT-44`, `AT-45`, `AT-46` | Terpenuhi | Uji + mutasi |
| `AT-52`, `AT-53` (sisi backend) | Sebagian: atribut terbukti (rekap hanya `ReadFeeRecap`, `GET /admin` tetap `Read`, bukan kiosk), validator registri izin lulus. **Belum**: panggilan endpoint dengan akun asli, karena akun uji disiapkan `BE-CRM-035` | Uji izin |
| `AT-56`, `AT-66` (non-unduhan) | Terpenuhi | Uji `AT56_AT66` |
| `AT-64` | Sebagian: tanda dan `INV-15` terbukti di harness dengan data tender dibalik. **Belum**: pembalikan lewat alur Kasir sungguhan di endpoint lokal | Uji `AT64` |
| `AT-65` (non-unduhan) | Terpenuhi di harness | Uji `AT64` (jejak data) |
| `GET .../payments` untuk `LegacyImport` → 404 | Terpenuhi | Uji service + controller |
| Verifikasi `NFR-011` (≤ 2 detik untuk satu bulan data dev) | **Belum diukur.** Butuh backend lokal pada devYoga; startup mendaftarkan aksi `ReadFeeRecap` ke registri izin (tulis devYoga) | — |
| DoD: kontrak `v3` ditandai tersedia | Tidak disunting: `api-contract.md` terkunci hash. Dicatat sebagai penyegaran untuk pass blueprint | Bagian 7 |
| DoD: laporan task | Terpenuhi | Laporan ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Keputusan implementasi | (1) Rincian pembayaran untuk pendaftaran yang **belum punya tagihan** mengembalikan daftar kosong (200), bukan 404: baris itu tampil di rekap (`NO_CHARGE`), dan layar menyiapkan teks "Belum ada pembayaran". 404 hanya untuk membership yang tidak ada atau Data Lama, sesuai kontrak. (2) `dateBasis`, `paymentStatus`, dan `flag` yang tidak dikenal ditolak 400 dengan pesan Indonesia (kontrak hanya menyebut "Nilai lain 400" untuk Status Bayar). (3) Label "Induk dibalik" untuk kategori batal 5 sudah disiapkan; nilai enumnya ditambahkan `BE-CRM-033` |
| Peringatan rilis | Aksi `ReadFeeRecap` belum terpasang di jabatan mana pun sampai `BE-CRM-035`. Sebelum itu hanya superadmin yang bisa membuka rekap |
| Masalah yang diketahui | Proyek uji repository gagal kompilasi (`BayiUji.cs:77`) dan `EnsureCreated` SQLite gagal `btrim`; keduanya milik modul lain, tercatat tanpa kartu task baru |
| Penyegaran blueprint | `api-contract.md` masih menandai tiga endpoint ini "Rencana (belum tersedia)". Status "tersedia" untuk metadata, rekap, dan rincian perlu disegarkan pada pass blueprint (kontrak terkunci hash, tidak disunting saat delivery) |
| Dependency berikutnya | `BE-CRM-032` (unduh Excel memakai `TryBuildFilter`, `BuildQuery`, `ApplySorting`, `QueryTotals`, `ExportMaxDays`), `BE-CRM-035` (pasang `ReadFeeRecap`, lalu uji `AT-52`/`AT-53` dan ukur `NFR-011`) |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Perubahan sampingan | `DbTagihanSqlite` dipindah ke `Infrastructure/` dan konverter waktunya diganti (harness saja). Mutasi uji dipulihkan, mtime diperbarui, diuji ulang. Berkas kontrol QBE sementara dihapus |
| Status Git | Lihat `git status`; tidak di-commit |

## Pembaruan 2026-12-04 — uji endpoint dengan akun asli (sesudah `BE-CRM-035`)

Backend lokal `https://localhost:7184` pada devYoga (build berisi `BE-CRM-031` s.d. `041`), tiga akun
asli. Skrip `scratchpad\uji035.mjs`, hasil `scratchpad\uji035-hasil.json` (22 dari 22 lulus, termasuk
cek unduhan `BE-CRM-032`).

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Metadata, rekap bawaan, rekap 2026 semua jenis, rincian pembayaran | `citra.amelia` (petugas CRM + `ReadFeeRecap`) | Semua `200` |
| Rincian membership yang tidak ada | `citra.amelia` | `404` |
| `GET /admin` (izin `Read`) | `citra.amelia` | `200` |
| `AT-53`: metadata, rekap, rincian | `gilang.mahendra` (`ReadFeeRecap` saja) | `200` |
| `AT-53`/`UAT-20`: `GET /admin`, detail membership, ringkasan | `gilang.mahendra` | `403` |
| `AT-52`: metadata, rekap, rincian | dr. Bima (tanpa `ReadFeeRecap`) | `403` |
| `S6-G-04` | — | Respons rekap tidak memuat kunci NIK, telepon, atau alamat |
| `NFR-011` | `citra.amelia` | Rekap bulan berjalan 153 ms (0 baris); rekap Jan–Des 2026 semua jenis 72 ms (4 baris). devYoga hanya punya 4 pendaftaran 2026, jadi angka ini bukan uji volume |

| Kriteria | Status baru |
| --- | --- |
| `AT-52`, `AT-53` (sisi backend) | **Terpenuhi** dengan akun asli. Sisi menu frontend (`FE-CRM-011`) dibuktikan terpisah |
| `NFR-011` | **Terukur** pada data devYoga (jauh di bawah 2 detik); volume besar belum ada di dev |
| `AT-64` | **Terhalang**: tidak dapat dibuat lewat aplikasi (lihat bagian berikut) |

## Pembaruan 2026-12-04 (lanjutan) — alur Kasir pada devYoga

Penulisan data lewat aplikasi diizinkan Yoga Aji Pratama. Alur Kasir sungguhan dijalankan untuk
`BE-CRM-033` (rincian data dan langkah di laporan `BE-CRM-033` bagian 8).

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Tanda "Batal – Perlu Refund" (`AT-49`, sisi rekap, pada data asli) | `gilang.mahendra` (`ReadFeeRecap` saja) lewat layar | 2 baris: `MBR-000005` Rp 200.000 dan `MBR-000006` Rp 100.000; ringkasan Perlu Refund 2 (Rp 300.000). Keduanya Dibayar Sebagian, kategori Permintaan pasien |
| Total rekap bertanda | `gilang.mahendra` | "2 pendaftaran · Nominal Rp 1.000.000 · Sudah dibayar Rp 300.000 · Sisa Rp 700.000 · Perlu refund 2 (Rp 300.000)" |
| `AT-64` (tender dibalik di Kasir → tanda Pembayaran Dibalik dan Tidak Sesuai) | — | **Tidak dapat dibuat.** Tender berstatus `REVERSED` hanya lahir dari hasil provider `Reversed` di `BillingSettlementService.ReconcileTenderAsync`. Pemanggilnya hanya kirim tender (hasil adapter), konfirmasi kasir manual (`Succeeded`), dan hasil tak dikenal (`Pending`). Kedua adapter (`DeferredBillingPaymentProviderAdapter`, `AutoAcceptBillingPaymentProviderAdapter`) tidak pernah mengembalikan `Reversed`. Tidak ada webhook provider atau endpoint Kasir untuk membalik tender, dan pembatalan tender menolak tender `SUCCEEDED` |

| Kriteria | Status baru |
| --- | --- |
| `AT-49` sisi rekap (tanda Perlu Refund) | **Terpenuhi** pada data asli |
| `AT-64` | Tetap terbukti di harness saja (uji `AT64` dengan data tender dibalik). Pada data asli terhalang kemampuan Billing: belum ada jalur pembalikan tender. Dicatat sebagai temuan tanpa kartu task baru; pemiliknya Billing (`DEC-CRM-007`, provider pembayaran) |
