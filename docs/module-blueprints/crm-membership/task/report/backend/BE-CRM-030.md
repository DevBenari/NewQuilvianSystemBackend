# Laporan Perubahan Backend — `BE-CRM-030`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-030` |
| Judul | Port tagihan iuran untuk rekap: kueri rekap, rincian pembayaran, dan `HasReversal` |
| Slice | `MVP-3`, `EPIC CRM-10` (juga memberi `HasReversal` untuk `EPIC CRM-11` dan `CRM-12`) |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-030` |
| Trace | `FR-CRM-100`, `FR-CRM-103`, `FR-CRM-106`; `CRM-DEC-037`, `042`, `048`; `AG-05` (kandidat 3), `AG-08`; `02-backend-architecture.md` bagian 12, 14.1, 15.1, 15.2 |
| Contract version | API `v3` (`PatientMembershipFeePaymentResponse`, `hasReversal` pada ringkasan tagihan), izin `v2` (data minimum), `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Dependency | Butir F `CRM-DECREQ-002`: **disetujui pemilik billing, Yasmina** (dikabarkan Yoga Aji Pratama dalam sesi 2026-12-04). Surat `approval-requests/2026-12-03-bkc-ratifikasi-dan-amendment-iuran-membership.md` masih tertulis `draft` dan terkunci hash, jadi tidak disunting di sini |
| Klasifikasi | `MEDIUM`: port lintas context (CRM → Billing) + implementasi baca di berkas milik Billing + harness uji baru |
| Task mode | `BACKEND` |
| Target tulis | `Areas/HealthServices/PatientManagement/Membership/Services/IMembershipFeeChargePort.cs`, `Areas/HealthServices/BillingManagement/Billing/Services/BillingMembershipFeeService.cs` (baca saja), `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Selesai. Kriteria 1–6 terbukti di harness atas implementasi Billing sungguhan |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`, registry 2026-10-13) untuk port; `HealthServices` / `BillingManagement` / `Billing` (`Bil`, `ACTIVE`) untuk implementasi |
| Keberlakuan | `NEW CODE` (method, record, dan konstanta baru); `TOUCHED LEGACY` pada `BillingMembershipFeeService` (hanya method baca ditambahkan; method lama tidak ditulis ulang) |
| Entity / tabel baru | Tidak ada. `QBE-MOD-002`/`003`, `QBE-NAM-*`, `QBE-CFG-*` tidak terpicu |
| QBE yang berlaku | `QBE-MOD-001` (port tetap di CRM, implementasi di Billing), `QBE-SVC-001` (kueri di service, bukan controller), `QBE-DTO-001` (record port, bukan entity EF), `QBE-ENUM-001` (konstanta status dimiliki CRM) |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database (`02-backend-architecture.md` bagian 18) |

## 1. Masalah yang diselesaikan

Rekap Iuran Membership (`BE-CRM-031`) butuh tiga hal dari Billing yang belum ada:

1. **Kueri tagihan yang dapat digabung.** Filter Status Bayar, tanggal lunas, dan tanda harus dihitung
   sebelum halaman dipotong. Karena itu CRM perlu kueri tagihan yang belum dieksekusi, untuk di-*left join*
   dengan kueri membership miliknya dalam satu SQL (`AG-05` kandidat 3).
2. **Rincian pembayaran satu tagihan** tanpa nama/ID kasir, catatan kasir, atau referensi penyedia
   (`CRM-DEC-048`).
3. **Tanda "Pembayaran Dibalik"** (`HasReversal`) di ringkasan tagihan. Detail membership (dan layar
   `FE-CRM-013`) sudah membaca `feeCharge.hasReversal`, tetapi backend belum mengirimnya.

## 2. Proses bisnis

- Ibu Sari (samaran) mendaftar Gold Rp 2.400.000, lalu membayar Rp 1.000.000 lewat transfer dan
  Rp 400.000 tunai. Kasir kemudian membalik pembayaran tunai.
- Rincian pembayaran untuk CRM menampilkan dua baris: transfer "Berhasil", tunai "Dibalik" dengan
  waktu pembalikannya. Percobaan yang gagal, kedaluwarsa, dibatalkan, atau belum dikirim tidak tampil
  karena bukan pembayaran.
- Detail membership Ibu Sari kini membawa `feeCharge.hasReversal = true`, sehingga label "Pembayaran
  Dibalik" (`FE-CRM-013`) tampil.
- Untuk rekap, dana bersih per tagihan dibaca dari angka yang sama dengan yang dilihat kasir, termasuk
  untuk tagihan yang sudah Dibatalkan (dananya tetap terisi).

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/.../Membership/Services/IMembershipFeeChargePort.cs` | Port dan record yang ada |
| `Areas/.../Billing/Services/BillingMembershipFeeService.cs` | `GetPaymentsAsync`, `GetSummariesAsync`, `QueryRows`, `ReconcileSettlementAsync` (cara alokasi pembalik dibuat) |
| `Areas/.../Billing/Models/BilMembershipFeeCharge.cs`, `BilTender.cs`, `BilSettlement.cs` | Kolom alokasi (`ReversesAllocationId`, `AllocatedAt`), status tender, status tagihan |
| `Areas/.../MasterData/DTOs/PatientMembershipDtos.cs:98` | `FeeCharge` di detail menyematkan record `MembershipFeeChargeSummary` langsung, jadi `hasReversal` ikut terkirim tanpa ubah controller |
| `Repositories/Configurations/.../BilMembershipFeeChargeConfiguration.cs` | CHECK `PaidAmount <= FeeAmount` (lihat catatan harness) |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Services/IMembershipFeeChargePort.cs` | Diperbarui | `MembershipFeeChargeSummary` + `bool HasReversal = false` (parameter terakhir, bernilai bawaan agar pemanggil lama tetap kompatibel). Baru: `MembershipFeeChargeStatusCodes`, kelas `MembershipFeeChargeRecapRow` (`get; init;`), record `MembershipFeePaymentLine`. Interface + `QueryChargeRecapRows()` dan `GetPaymentLinesAsync(chargeId)` |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingMembershipFeeService.cs` | Diperbarui (baca saja) | `QueryChargeRecapRows()` atas `BilMembershipFeeCharges` `AsNoTracking`, `!IsDelete`, `HasReversal` sebagai sub-kueri `Any` pada alokasi pembalik yang tidak dihapus; **tidak** memakai `QueryRows()` (tabel membership, `AG-06` tidak diperluas). `GetPaymentLinesAsync` memakai ulang `GetPaymentsAsync`, menyaring `SUCCEEDED`/`PENDING`/`REVERSED`, `OccurredAt` = `SettledAt ?? AttemptedAt`, `ReversedAt` = alokasi pembalik terakhir pada settlement tender yang `REVERSED`. `GetSummariesAsync` mengisi `HasReversal`. Aturan uang, status, dan izin Billing tidak berubah. CRLF dipertahankan |
| `Tests/.../Infrastructure/TiruanPortTagihanIuran.cs` | Diperbarui | Implementasi dua method baru (LINQ-to-Objects; rincian selalu kosong karena tiruan tidak menerima uang) |
| `Tests/.../MembershipRegisterPostgresSungguhanTests.cs` | Diperbarui | `PortTagihanAmanParalel` meneruskan dua method baru |
| `Tests/.../MembershipFeeChargePortBillingTests.cs` | Baru | 8 uji atas `BillingMembershipFeeService` sungguhan |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | Tidak ada endpoint baru. `GET .../patient-memberships/admin/{id}` menambah `feeCharge.hasReversal` (API `v3`, tidak breaking) |
| Database | Tidak ada perubahan skema, migration, maupun eksekusi |
| Keamanan / data minimum | `MembershipFeePaymentLine` hanya memuat tujuh properti; catatan kasir, referensi penyedia, dan ID pengguna tidak ikut (dibuktikan uji, termasuk kontrol bahwa datanya memang ada di tender) |
| Billing | Hanya method baca ditambahkan. `GetPaymentsAsync` untuk layar Kasir tidak berubah |

## 4. Dokumentasi endpoint

Tidak ada endpoint baru. Perubahan respons yang sudah ada:

#### Health Services / Patient Management / Master Data / Patient Membership

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/{id}` | `feeCharge.hasReversal` (`bool`): `true` bila tagihan punya minimal satu alokasi pembalik yang tidak dihapus | `PatientMembership : Read` (tetap) |

## 5. Verifikasi

Proyek uji `PatientManagementTests` di repository masih gagal kompilasi karena berkas milik modul
lain (`Infrastructure/BayiUji.cs:77`, konstruktor `NewbornPatientRegistrationService` berubah). Seperti
task CRM sebelumnya, uji dijalankan di salinan proyek uji di
`C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt`. Salinan itu tanpa
`BayiUji.cs` dan tiga uji pendaftaran bayi yang memakainya, dengan `btrim` ditambahkan ke penyaring
fungsi PostgreSQL pada `TestDatabase.cs` (sejak merge `cce1dbf5`, `EnsureCreated` gagal
`no such function: btrim`). Repository tidak disentuh untuk kedua hal itu.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/.../PatientManagementTests.csproj -p:RunAnalyzers=False` (repository) | Backend utama terkompilasi, termasuk perubahan task ini. Satu galat: `BayiUji.cs(77,13) CS7036` | `EXISTING / ENVIRONMENT ISSUE` | Log build |
| `dotnet test --filter MembershipFeeChargePortBillingTests` (salinan) | 8 dari 8 lulus | `PASS` | Keluaran test |
| Uji mutasi pada `BillingMembershipFeeService`: saringan status rincian dilepas, `HasReversal` = ada alokasi apa pun, `!IsDelete` kueri rekap dilepas | Tepat 3 uji gagal (`AC2`, `AC5`, tagihan terhapus); setelah dipulihkan (mtime diperbarui) lulus kembali | `PASS` | Keluaran test |
| `dotnet test` seluruh salinan proyek | 466 uji: 449 lulus, 16 dilewati (uji PostgreSQL sungguhan tanpa `QUILVIAN_PG_PROOF_CONNECTION`), 1 gagal | `EXISTING / ENVIRONMENT ISSUE` | Keluaran test |
| Kegagalan tunggal `ManifestDanProfilTests.Governance_SourcePilotTidakBerubahDariCommitInduk` | "Akar repository tidak ditemukan; uji governance membutuhkan source checkout": uji mencari akar Git, sedangkan salinan berada di scratchpad | `EXISTING / ENVIRONMENT ISSUE` | Keluaran test |

Uji `MembershipFeeChargePortBillingTests`:

| Uji | Yang dibuktikan |
| --- | --- |
| Konstanta status | `MembershipFeeChargeStatusCodes` sama persis dengan `BillingMembershipFeeChargeStatuses` |
| `AC1` | Dua tender (Rp 1.000.000 berhasil, Rp 400.000 dibalik): dua baris, `REVERSED` membawa `ReversedAt` = waktu alokasi pembalik, terbaru lebih dulu |
| `AC2` | Tender `CREATED`/`FAILED`/`EXPIRED`/`CANCELLED` tidak dikembalikan, `PENDING` dikembalikan dengan `OccurredAt` = waktu dicoba. Kontrol: `GetPaymentsAsync` (Kasir) tetap mengembalikan kelimanya |
| `AC3` | JSON baris tidak memuat catatan kasir, referensi penyedia, maupun ID pengguna; daftar properti persis tujuh. Kontrol: catatan kasir memang ada di data Kasir |
| `AC4` | Untuk Dibayar Sebagian, Lunas, dan Dibatalkan: `PaidAmount`, `FeeAmount`, `Status`, `ChargeNumber`, `SettledAt`, `PaymentDueAt` baris rekap sama dengan `GetSummariesAsync`; dana Dibatalkan tetap terisi |
| `AC5` | `HasReversal` `true` hanya dengan alokasi pembalik; kontrol negatif: alokasi biasa, pembalik yang dihapus, tanpa alokasi = `false` (di rekap dan ringkasan) |
| Kueri rekap | Tagihan terhapus tidak ikut; kueri dapat di-*left join* dengan `MstPatientMembership` dalam satu kueri EF (membership tanpa tagihan tetap muncul dengan `ChargeId` kosong) |
| Rincian tidak dikenal | `KeyNotFoundException` |

**Catatan harness.** Uji ini memakai SQLite di memori dengan dua konverter khusus harness:
`DateTimeOffset` → bilangan (SQLite tidak dapat mengurutkan kolom `DateTimeOffset`, sedangkan
`GetPaymentsAsync` mengurutkan menurut waktu dicoba) dan `decimal` → `REAL` (SQLite menyimpan desimal
sebagai teks sehingga CHECK `PaidAmount <= FeeAmount` menolak nilai sah seperti `500000.0 <= 2400000.0`).
PostgreSQL menyimpan `timestamptz` dan `numeric`, jadi keduanya tidak memengaruhi produksi. Sejak
`BE-CRM-031` harness ini dipindah ke `Infrastructure/DbTagihanSqlite.cs` dan konverter waktunya menyimpan
tick UTC (konverter bawaan menyandikan jam lokal; lihat laporan `BE-CRM-031`). Uji di laporan ini tetap lulus. Bukti
PostgreSQL sungguhan untuk penggabungan kueri rekap akan berguna di `BE-CRM-031`, saat kueri gabungan
sesungguhnya ditulis.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Dua tender, satu dibalik → dua baris, satu `REVERSED` dengan `ReversedAt` | Terpenuhi | Uji `AC1` |
| (2) Tender `CREATED`/`FAILED`/`EXPIRED`/`CANCELLED` tidak dikembalikan | Terpenuhi | Uji `AC2` + mutasi |
| (3) Tanpa nama/ID kasir, catatan kasir, referensi penyedia (`AT-56`) | Terpenuhi | Uji `AC3` |
| (4) `PaidAmount` rekap sama dengan ringkasan kasir (`AT-41`) | Terpenuhi | Uji `AC4` |
| (5) `HasReversal` hanya bila ada alokasi ber-`ReversesAllocationId` | Terpenuhi | Uji `AC5` + mutasi |
| (6) Uji yang memakai `MembershipFeeChargeSummary` tetap lulus | Terpenuhi | Suite penuh salinan: tidak ada kegagalan selain artefak lingkungan |
| Verifikasi: build `-p:RunAnalyzers=False` | Terpenuhi (backend utama); proyek uji repository gagal karena `BayiUji.cs` milik modul lain | Log build |
| DoD: pemberitahuan butir F tercatat terkirim | Terpenuhi: disetujui Yasmina, pemilik billing (dikabarkan user 2026-12-04) | Laporan ini, roadmap |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `MembershipFeeChargeSummary.HasReversal` bernilai bawaan `false`. Implementasi port lain wajib mengisinya bila punya data pembalikan |
| Masalah yang diketahui | (1) Proyek uji repository gagal kompilasi (`BayiUji.cs:77`) dan `EnsureCreated` SQLite gagal `btrim`. Keduanya milik modul lain dan sudah tercatat, tanpa kartu task baru. (2) `ReversedAt` kosong bila tender `REVERSED` tidak punya alokasi pembalik (tender dibalik sebelum dananya dialokasikan); tender tidak punya kolom waktu pembalikan sendiri |
| Penyegaran blueprint | Surat `CRM-DECREQ-002` dan `blueprint-manifest.md` masih mencatat `draft, belum dikirim`. Status butir F (disetujui Yasmina) perlu disegarkan pada pass blueprint berikutnya. Nama pemilik `billing-kasir` juga belum tercatat formal di surat itu |
| Dependency berikutnya | `BE-CRM-031` (endpoint rekap memakai `QueryChargeRecapRows` dan `GetPaymentLinesAsync`), `BE-CRM-033` (batal berdana), `BE-CRM-040` (penerima kabar pembalikan) kini tidak terhalang |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Perubahan sampingan | `NONE`. Mutasi uji dipulihkan, mtime diperbarui, lalu diuji ulang. Testhost sisa run mutasi di salinan scratchpad dihentikan |
| Status Git | `M` port, `BillingMembershipFeeService.cs`, `TiruanPortTagihanIuran.cs`, `MembershipRegisterPostgresSungguhanTests.cs`; `??` `MembershipFeeChargePortBillingTests.cs` dan laporan ini. Tidak di-commit |
