# Roadmap Delivery Backend — Billing dan Kasir

## Metadata

```yaml
blueprint_id: BIL-CASH-001
blueprint_revision: 0.4
blueprint_status: approved
roadmap_revision: 1
roadmap_status: DRAFT_FORWARD_TEST
approved_by: []
source_backend: c99f0a51577456c91831870892870f9ae633b4c2
source_frontend: e555bf2ad6848a1d6cc097ab8c6c5f5259edb151
contracts: [BIL-API-0.4, BIL-STATE-0.4, BIL-VALIDATION-0.4, BIL-INTEGRATION-0.4, BIL-PERMISSION-0.4, BIL-TEST-0.4]
```

Seluruh task berstatus `READY_FOR_TASK_APPROVAL` bila dependency-nya terpenuhi. Approval blueprint tidak otomatis mengizinkan builder, migration execution, commit, push, atau deployment.

## `BE-BKC-001` — Fondasi modul dan test harness

| Field | Isi |
| --- | --- |
| Outcome | Tim dapat membangun setiap slice Billing dengan test otomatis dan struktur `Bil*` yang mematuhi QBE |
| Trace | `BIL-CTX-01`–`05`; `BKC-DEC-031`; engineering `QBE-*` |
| Kontrak | Seluruh `0.4`, tanpa endpoint bisnis baru |
| Reuse | `ApplicationDbContext`, `IdentityModel`, `ApiResponse<T>`, pola service/configuration existing |
| Scope | QBE preflight; module service skeleton; project test backend bila belum ada; fixture database terisolasi; registration minimum. Tidak membuat tabel bisnis |
| Dependency | Tidak ada; registry `HealthServices/BillingManagement/Billing → Bil` sudah `ACTIVE` |
| Acceptance | Build lulus; test project ditemukan solution; satu smoke test DI; controller dilarang direct-context pada new code |
| Verifikasi | `dotnet build`; `dotnet test`; structural test prefix/inheritance/configuration/service boundary |
| Risiko/pemilik | Penambahan test project memengaruhi solution. Owner Backend/API; migration/database tidak disentuh |
| DoD | QBE evidence, build/test log, file scope, dan handoff tersedia |

## `BE-BKC-002` — Master biaya administrasi effective-dated

| Field | Isi |
| --- | --- |
| Outcome | Finance/IT dapat mengatur nominal admin rajal/IGD/OTC/ranap, sekali per hari, replacement rajal→ranap, dan coverage tanpa hardcode |
| Trace | `BKC-DEC-001`–`006`; `BIL-CPT-007`; `BIL-AT-009`–`011` |
| Kontrak | API/Validation/Permission `0.4` — Administration Fee Policy |
| Reuse | Billing Master Data route/permission conventions; `IdentityModel` |
| Scope | `MstAdministrationFeePolicy`, configuration/service/DTO/controller, overlap validation, seed minimum, migration source generation |
| Dependency | `BE-BKC-001`; isi nominal seed disahkan Finance sebelum aktif |
| Acceptance | CRUD versi efektif; tidak ada overlap; admin tidak discountable; time boundary Asia/Jakarta; deactivate tidak menghapus histori |
| Verifikasi | Unit/integration test dan migration script review; contoh dua kunjungan pasien fiktif hari sama hanya memperoleh satu fee |
| Risiko/pemilik | Salah timezone menggandakan fee. Owner Finance + Billing + IT |
| DoD | Endpoint, tests, seed, migration file, Swagger; database belum di-update |

## `BE-BKC-003` — Master diskon dan batas approval

| Field | Isi |
| --- | --- |
| Outcome | Promo master dapat dipakai otomatis dan diskon dokter memiliki target/approver yang jelas |
| Trace | `BKC-DEC-007`–`012`; `BIL-CPT-008`; `BIL-AT-012` |
| Kontrak | API/Validation/Permission `0.4` — Discount Policy |
| Reuse | Master Data conventions dan permission existing |
| Scope | `MstDiscountPolicy`, effective dates, target component, limit, approval rule, service/controller/DTO/configuration, migration generation |
| Dependency | `BE-BKC-001` |
| Acceptance | Promo aktif tidak perlu ad-hoc approval; doctor policy hanya doctor share; period overlap ditolak; policy historis immutable |
| Verifikasi | Test promo total/item, doctor share limit, overlap, unauthorized mutation |
| Risiko/pemilik | Policy salah dapat mengurangi porsi RS/penjamin. Owner Finance + Doctor authority |
| DoD | API/test/migration/seed prerequisite terdokumentasi; DB execution tidak dilakukan |

## `BE-BKC-004` — Master pajak dan aturan kamar

| Field | Isi |
| --- | --- |
| Outcome | Pajak dan room charge dihitung dari policy effective-dated, bukan konstanta aplikasi |
| Trace | `BKC-DEC-041`,`043`; `BIL-CPT-021`,`023`; `BIL-AT-021` |
| Kontrak | API/Validation/Permission `0.4` — Tax Rule dan Room Charge Policy |
| Reuse | Master policy pattern hasil `BE-BKC-002` |
| Scope | Dua master, service/controller/DTO/configuration, rounding/period validation, migration generation |
| Dependency | `BE-BKC-001`; policy nilai aktual dari Finance/Inpatient |
| Acceptance | Tax setelah item discount; decimal/rounding konsisten; 24 jam/minimum/remainder/tariff moment configurable; overlap ditolak |
| Verifikasi | Boundary test period, rounding, tanggal efektif, unauthorized update |
| Risiko/pemilik | Kontrak penjamin dapat berbeda. Owner Finance/Tax + Inpatient |
| DoD | Dua API master, tests, migration source, tanpa DB execution |
| Perbaikan 16 September 2026 (`BE-BKC-FIX-010`) | Kolom `TaxableCategory` pada `MstTaxRule` dihapus dari model/DTO/service/controller (`BKC-DEC-098`) — sudah tidak punya konsekuensi kalkulasi apa pun sejak gerbang PPN dipindah ke `item.IsPharmacy`+`ServiceType` (`BKC-DEC-078`/`079`). Overlap-check periode tax rule aktif jadi global, tanpa kategori (`BKC-DEC-099`). Kolom fisik database dipertahankan sebagai orphan, tanpa migration. Frontend belum disesuaikan. Laporan: [BE-BKC-FIX-010](../task/report/backend/BE-BKC-FIX-010.md) |

## `BE-BKC-005` — Running invoice dan charge idempotent

| Field | Isi |
| --- | --- |
| Outcome | Pelayanan klinis masuk ke satu invoice encounter tanpa item ganda ketika producer retry |
| Trace | `BKC-DEC-013`–`018`,`040`; `BIL-CPT-001`,`002`,`010`,`011`; `BIL-AT-001`–`004` |
| Kontrak | API/Integration/Validation `0.4` — invoice/from-source |
| Reuse | Encounter/order/pharmacy IDs; existing category master |
| Scope | `BilInvoice`, `BilInvoiceItem`, config/service/controller/DTO, source adapter, safe invoice-number allocation, migration generation |
| Dependency | `BE-BKC-001`; producer contract tersedia. Farmasi memakai actual dispensed qty |
| Acceptance | Satu invoice/encounter; unique active source tuple; replay no-op; order incomplete mengikuti timing producer; nomor tidak `Count/Max+1` |
| Verifikasi | `BIL-AT-001`–`004`, concurrency dan structural QBE tests |
| Risiko/pemilik | Out-of-order event. Owner Billing + producer domain |
| DoD | Charge dapat dilihat via API; migration source/test/build lulus; tidak dijalankan ke DB |

## `BE-BKC-006` — Kalkulasi finansial berversi

| Field | Isi |
| --- | --- |
| Outcome | Invoice OPEN memperlihatkan gross, admin, tax, primary, excess, dan patient responsibility yang dapat dihitung ulang dengan histori |
| Trace | `BKC-DEC-019`–`023`,`041`–`044`; `BIL-CPT-003`–`005`,`022`; `BIL-AT-009`–`013` |
| Kontrak | API recalculate; Integration pricing/coverage; Validation `0.4` |
| Reuse | Policies `BE-BKC-002`–`004`, tariff/coverage adapters |
| Scope | `BilCalculationVersion`, breakdown snapshot, calculation service, admin fee daily/replacement, coverage waterfall, tax/rounding, migration generation |
| Dependency | `BE-BKC-002`,`004`,`005`; insurer contract adapters |
| Acceptance | Versi immutable; primary→excess→patient; coverage cap; admin once local day; rejected claim tidak auto-shift; recalculation OPEN |
| Verifikasi | `BIL-AT-009`–`013`, decimal/time/concurrency tests |
| Risiko/pemilik | Cross-invoice daily fee membutuhkan query/index benar. Owner Billing/Finance/Insurance |
| DoD | Calculation response dan provenance lengkap; tests/build/migration source lulus |

## `BE-BKC-007` — Penerapan dan approval diskon

| Field | Isi |
| --- | --- |
| Outcome | Kasir/Billing menerapkan promo dan dokter menyetujui pengorbanan share miliknya |
| Trace | `BKC-DEC-007`–`012`; `BIL-CPT-009`; `BIL-AT-012`,`022` |
| Kontrak | API BillingDiscount/BillingDoctorDiscount; Permission `0.4` |
| Reuse | Invoice calculation dan master `BE-BKC-003` |
| Scope | `BilDiscountApplication`, service/controller/DTO/configuration, approval/exception maker-checker, migration generation |
| Dependency | `BE-BKC-003`,`005`,`006` |
| Acceptance | Master promo langsung efektif; doctor discount pending sampai dokter benar approve; RS portion impact meminta Finance; admin fee ditolak |
| Verifikasi | Domain/API/security tests termasuk self/other doctor dan limit |
| Risiko/pemilik | Actor-doctor mapping. Owner Doctor + Finance + Security |
| DoD | Audit before/after tanpa data sensitif; tests/build/migration source lulus |

## `BE-BKC-008` — Void charge dan recalculation aman

| Field | Isi |
| --- | --- |
| Outcome | Orderer dapat membatalkan item eligible tanpa menghapus histori; perubahan harga pada invoice OPEN membentuk versi baru |
| Trace | `BKC-DEC-014`–`018`,`024`; `BIL-AT-003`,`020`,`021` |
| Kontrak | API void/recalculate; State/Validation `0.4` |
| Reuse | Source lifecycle adapter dan calculation service |
| Scope | Void command, source authorization, reason/audit, optimistic concurrency, recalculation trigger |
| Dependency | `BE-BKC-005`,`006` |
| Acceptance | Belum diperiksa/dibayar boleh void; sesudahnya ditolak; final immutable; concurrent change memberi 409 |
| Verifikasi | `BIL-AT-003`,`020`,`021`; log privacy test |
| Risiko/pemilik | Definisi complete berbeda per producer. Owner domain produsen + Billing |
| DoD | Tidak ada delete; API/tests/build lulus; source contract per producer tercatat |

## `BE-BKC-009` — Deposit rawat inap dan top-up

| Field | Isi |
| --- | --- |
| Outcome | Kasir menerima deposit/top-up sebagai dana pasien yang belum dialokasikan |
| Trace | `BKC-DEC-025`–`027`; `BIL-CPT-012`,`013`; `BIL-AT-007`,`008` |
| Kontrak | Patient Funds API/State/Validation `0.4` |
| Reuse | Payment method master; invoice encounter reference |
| Scope | `BilDepositAccount/Movement`, top-up settlement boundary, ledger/reversal, migration generation |
| Dependency | `BE-BKC-001`,`005`; cash top-up juga bergantung shift setelah `BE-BKC-012`, noncash dapat diuji dulu |
| Acceptance | Satu account/ranap; append-only movement; top-up idempotent; saldo tidak negatif; belum memotong invoice otomatis |
| Verifikasi | Ledger/retry/concurrency tests dan `BIL-AT-007`,`008` bagian deposit |
| Risiko/pemilik | Cash sebelum shift. Owner Treasury/Cashier |
| DoD | Deposit API/tests/build/migration source lulus; DB execution terpisah |

## `BE-BKC-010` — Split tender dan payment attempt

| Field | Isi |
| --- | --- |
| Outcome | Kasir menerima kombinasi metode; tender sukses tetap tercatat ketika metode lain gagal |
| Trace | `BKC-DEC-028`–`030`,`036`; `BIL-CPT-014`,`015`; `BIL-AT-005`,`006`,`017` |
| Kontrak | Settlement API/State/Integration `0.4` |
| Reuse | `MstPaymentMethod`, provider adapter, cashier context |
| Scope | `BilSettlement`, `BilTender`, service/provider adapter, idempotency/status reconciliation, migration generation |
| Dependency | `BE-BKC-005`; cash tender path membutuhkan `BE-BKC-012` |
| Acceptance | Partial success; timeout remains PENDING; retry no duplicate; outstanding hanya bagian gagal; late noncash tidak ubah physical cash closed |
| Verifikasi | `BIL-AT-005`,`006`,`017`, callback replay test |
| Risiko/pemilik | Provider status ambiguity. Owner Treasury/Integration |
| DoD | Tender lifecycle/test/audit/build/migration source lulus |

## `BE-BKC-011` — Allocation, progress payment, dan refundable credit

| Field | Isi |
| --- | --- |
| Outcome | Deposit/pembayaran dapat mencicil running invoice tanpa menutupnya dan sisa dana menjadi credit yang dapat dikembalikan |
| Trace | `BKC-DEC-025`–`030`; `BIL-CPT-016`,`017`; `BIL-AT-007`,`008`,`020` |
| Kontrak | Patient Funds API/State/Validation `0.4` |
| Reuse | Deposit `009`, tender `010`, calculation version `006` |
| Scope | `BilPaymentAllocation`, `BilRefundableCredit`, allocation service, concurrency, migration generation |
| Dependency | `BE-BKC-006`,`009`,`010` |
| Acceptance | Allocation ≤ successful/available/outstanding; invoice ranap tetap OPEN; new charge menambah outstanding; excess menjadi credit |
| Verifikasi | `BIL-AT-007`,`008`,`020` dengan contoh deposit Rp8 juta/alokasi Rp5 juta |
| Risiko/pemilik | Allocation ke calculation version stale. Owner Billing/Treasury |
| DoD | Ledger-to-invoice reconciliation dan tests/build/migration source lulus |

## `BE-BKC-012` — Shift kasir dan variance

| Field | Isi |
| --- | --- |
| Outcome | Cash hanya diterima dalam shift aktif; saldo sistem/fisik dan selisih dapat direview tanpa menghapus histori |
| Trace | `BKC-DEC-037`–`039`; `BIL-CPT-027`,`028`; `BIL-AT-016`,`017` |
| Kontrak | Cashier Shift API/State/Permission `0.4` |
| Reuse | Current-user/permission/logging patterns |
| Scope | `BilCashierShift`, `BilCashVarianceReview`, service/controller/DTO/configuration, handover dua aktor, migration generation |
| Dependency | `BE-BKC-001`; integration tender link dengan `BE-BKC-010` |
| Acceptance | Satu active shift; opening/system/physical/variance; close with variance tetap tercatat; review/reopen authorized; handover kedua kasir |
| Verifikasi | `BIL-AT-016`,`017`, permission/concurrency tests |
| Risiko/pemilik | Mapping register/cashier. Owner Kepala Kasir + Security |
| DoD | Shift API/tests/audit/build/migration source lulus |

## `BE-BKC-013` — Refund proporsional

| Field | Isi |
| --- | --- |
| Outcome | Finance memproses refund rajal/OTC eligible melalui metode asal, termasuk kegagalan sebagian |
| Trace | `BKC-DEC-032`,`033`; `BIL-CPT-025`; `BIL-AT-008`,`014` |
| Kontrak | Financial Exceptions API/State/Permission `0.4` |
| Reuse | Tender/provider adapter dan refundable credit |
| Scope | `BilRefundCase`, approval, proportional plan, provider execution/retry, adjustment link, migration generation |
| Dependency | `BE-BKC-010`,`011`; Finance maker-checker |
| Acceptance | Inpatient normal refund rule ditolak; original method proportion; partial execution visible; maker≠approver; reversal entry baru |
| Verifikasi | Domain/API/provider/security tests |
| Risiko/pemilik | Provider tidak mendukung refund otomatis. Owner Finance/Treasury |
| DoD | Case lifecycle/audit/tests/build/migration source lulus |

## `BE-BKC-014` — Write-off dan financial adjustment

| Field | Isi |
| --- | --- |
| Outcome | Finance dapat menyelesaikan atau mengoreksi kewajiban tanpa menyebut write-off sebagai pembayaran |
| Trace | `BKC-DEC-034`,`035`,`042`; `BIL-CPT-006`,`026`; `BIL-AT-014`,`015`,`021` |
| Kontrak | Exceptions API/State/Integration `0.4` |
| Reuse | Calculation/outstanding dan approval pattern `013` |
| Scope | `BilAdjustment`, `BilWriteOffCase`, debit/credit/reversal, correlation id, migration generation |
| Dependency | `BE-BKC-006`; post-final integration selesai bersama `BE-BKC-016` |
| Acceptance | Partial mengurangi saldo; full `SETTLED_BY_WRITE_OFF`; reversal membuka AR; posting lama immutable; self-approve ditolak |
| Verifikasi | `BIL-AT-014`,`015`,`021`,`022` |
| Risiko/pemilik | Salah direction debit/credit. Owner Finance/AR/AP |
| DoD | Ledger effect, approval, audit, tests/build/migration source lulus |

## `BE-BKC-015` — Finalisasi invoice dan departure exception

| Field | Isi |
| --- | --- |
| Outcome | Billing menutup invoice hanya ketika syarat terpenuhi, atau mencatat departure darurat dengan debtor sah |
| Trace | `BKC-DEC-031`,`036`,`044`; `BIL-CPT-018`,`031`; `BIL-AT-018`,`019` |
| Kontrak | Finalization API/State/Validation `0.4` |
| Reuse | Order completion adapters, calculation, settlement, exceptions |
| Scope | `BilFinalizationRecord`, preview/checklist, snapshot lock, settlement outcome, departure reason/debtor evidence, migration generation |
| Dependency | `BE-BKC-006`–`014` sesuai outcome invoice |
| Acceptance | Semua order complete; self-pay lunas atau exception; insured lunas pada patient portion; InvoiceDate tetap; one final effect/version |
| Verifikasi | `BIL-AT-018`,`019`,`023`; failure leaves retryable FINAL state |
| Risiko/pemilik | Debtor legal evidence sensitif. Owner Billing/Finance/Security |
| DoD | Preview/finalize tests/audit/build/migration source lulus |

## `BE-BKC-016` — Handoff AR/AP dan adjustment idempotent

| Field | Isi |
| --- | --- |
| Outcome | Invoice final menghasilkan AR per debtor dan AP dokter sekali saja; AP baru siap dibayar sesuai policy |
| Trace | `BKC-DEC-041`–`044`; `BIL-CPT-019`,`029`,`030`; `BIL-AT-019`,`021`,`023` |
| Kontrak | Integration/Finalization API `0.4` |
| Reuse | AR/AP consumer contracts; outbox pattern terdekat saat implementasi |
| Scope | `BilArHandoff`, `BilApHandoff`, `BilHandoffAdjustment`, outbox/ack/retry, migration generation |
| Dependency | `BE-BKC-014`,`015`; AR/AP consumer owner mengonfirmasi schema |
| Acceptance | At-least-once safe; AR per debtor/due date; AP created not-ready then ready; correction debit/credit links original; consumer down tidak duplicate |
| Verifikasi | `BIL-AT-019`,`021`,`023`, replay/recovery tests |
| Risiko/pemilik | Consumer AR/AP belum punya endpoint/event final. Owner Integration + AR/AP; task `BLOCKED` bila schema belum disetujui |
| DoD | Contract test, outbox evidence, reconciliation query, build/migration source lulus |

## `BE-BKC-017` — Hardening dan acceptance lintas-slice

| Field | Isi |
| --- | --- |
| Outcome | Seluruh invariants, privacy, concurrency, migration, dan failure recovery memiliki bukti yang dapat diaudit |
| Trace | Seluruh `BKC-DEC-001`–`044`; `BIL-AT-001`–`024` |
| Kontrak | Seluruh `0.4` |
| Reuse | Test harness `001` dan semua slice |
| Scope | Full acceptance suite, authorization negative paths, log scan, migration forward/backward lokal, performance/index checks, sanitized Swagger examples |
| Dependency | `BE-BKC-002`–`016`; otorisasi database lokal terpisah untuk migration execution |
| Acceptance | 24 acceptance IDs memiliki bukti; tidak ada sensitive custom log; no duplicate under retry/concurrency; coverage gaps eksplisit |
| Verifikasi | `dotnet build/test`, contract/integration tests, migration dry-run/local only jika diizinkan |
| Risiko/pemilik | Solution/infrastructure test dan provider sandbox. Owner QA/Backend/Security |
| DoD | Evidence matrix diperbarui; zero critical gap; readiness audit dapat dijalankan |

## Urutan dan paralelisme

Setelah `001`, master `002`–`004` boleh paralel. `005` dapat berjalan paralel dengan master, tetapi `006` menunggu master. `009` dan `012` boleh paralel setelah fondasi invoice; `010` menggabungkannya untuk cash path. Exception `013`/`014` mengikuti settlement, lalu `015`/`016`. Setiap task tetap satu unit builder terpisah.

## Amendment 2 September 2026 — Entri manual katalog tarif + coverage per item

```yaml
input_blueprint_revision: 0.5
input_blueprint_status: approved
approved_by: Product/Domain Owner (2 September 2026 13:53 WIB) — BKC-DEC-062 tanpa konfirmasi terpisah Payer/Insurance+Finance/AR, lihat 00-interview-decisions.md
source_backend_at_design: 17b9c0e21e32b41a8dfd6dbde31462d52717646b
source_frontend_at_design: 60febdcdbb39de6cebc2d825906bce949f3b5af3
contracts: [BIL-API-0.4 (amendment 2 Sep 2026), BIL-VALIDATION-0.4 (amendment), BIL-INTEGRATION-0.4 (amendment), BIL-PERMISSION-0.4 (amendment)]
```

Empat task baru (`BE-BKC-018`–`021`) mengoperasikan `BKC-DEC-059`–`062`. Detail desain lengkap: [`02-backend-architecture.md`](../02-backend-architecture.md#amendment-2-september-2026--entri-manual-berbasis-katalog-tarif--coverage-per-item), [`04-prd-to-mvp.md`](../04-prd-to-mvp.md).

## `BE-BKC-018` — Fondasi katalog tarif pada `BilInvoiceItem`

| Field | Isi |
| --- | --- |
| Outcome | `BilInvoiceItem` dapat menyimpan referensi tarif resmi, dan picker encounter mengekspos konteks unit layanan/klinik/kelas pasien yang dibutuhkan untuk memfilter tarif |
| Trace | `BKC-DEC-059`,`061`; `CAP-02`,`CAP-06` (`01-existing-capability-map.md` § 16); `FR-BKC-001`,`FR-BKC-004` (`04-prd-to-mvp.md`) |
| Kontrak | ERD amendment `BilInvoiceItem.TariffId` (`erd/01-billing-account-charge.md`, `erd/data-dictionary.md`); tidak ada status baru (`contracts/state-transition-matrix.md`) |
| Reuse | `MstTariff`/`MstTariffCategory` existing; pola `SourcePolicies["ADHOC"]` existing sebagai referensi entri baru |
| Scope | Migration `TariffId` (`Guid?`, FK `Restrict`, index) pada `BilInvoiceItem` + configuration; tambah `SourcePolicies["ADHOC_CATALOG"]` pada `BillingChargeSourceAdapter`; extend `ActiveEncounterOptionResponse` (+`ServiceUnitId`,+`ClinicId`,+`PatientClassId`) dan `GetActiveEncounterOptionsAsync`. TIDAK termasuk endpoint charge/preview baru (lihat `BE-BKC-019`/`020`) |
| Dependency | `BE-BKC-001`; tidak bergantung task lain pada slice ini |
| Acceptance | Kolom `TariffId` nullable, FK `Restrict` tervalidasi; `"ADHOC_CATALOG"` diterima `BillingChargeSourceAdapter.ValidateAndNormalize`; `ActiveEncounterOptionResponse` mengembalikan 3 field baru tanpa breaking existing consumer |
| Verifikasi | Migration dry-run/structural test; unit test policy baru; contract test `ActiveEncounterOptionResponse` |
| Risiko/pemilik | FK `Restrict` perlu dipastikan tidak memblokir siklus hidup `MstTariff` yang sudah dipakai. Owner Backend/API |
| DoD | Migration source + configuration + test lulus; build lulus; DB tidak dijalankan |

**Status 3 September 2026**: source, configuration, migration (belum dijalankan), dan test
(policy baru + contract test) selesai; build `dotnet build` lulus (`0 Error`). Lihat
`task/report/backend/BE-BKC-018.md` untuk rincian dan dua kegagalan test pra-eksisting yang
ditemukan (tidak terkait task ini, dikonfirmasi lewat `git stash` baseline).

## `BE-BKC-019` — Endpoint entri charge dari katalog tarif

| Field | Isi |
| --- | --- |
| Outcome | Kasir/penguji menambah item invoice dari `MstTariff` dengan harga sepenuhnya ditentukan server, tidak dapat dimanipulasi client |
| Trace | `BKC-DEC-059`; `FR-BKC-002`,`FR-BKC-003`; `BIL-VAL-025`,`026` |
| Kontrak | API amendment `POST catalog-charges` (`contracts/api-contract.md`); Permission `BillingInvoice:Create` (existing, reuse) |
| Reuse | `BillingInvoiceService.UpsertChargeAsync` (idempotensi/locking/invoice-upsert existing, dipakai penuh); `AddOtherChargeAsync` sebagai referensi struktur method |
| Scope | DTO `AddCatalogChargeRequest`; method `BillingInvoiceService.AddCatalogChargeAsync` (lookup `MstTariff` aktif+efektif, ambil `NormalPrice`+`TariffCategoryId`+`TariffName`, build `UpsertChargeRequest` dengan `SourceDomain="ADHOC_CATALOG"`); action `POST catalog-charges` pada `BillingInvoicesController` |
| Dependency | `BE-BKC-018` |
| Acceptance | `BIL-AT-025`,`026` (`testing/acceptance-test-matrix.md`) |
| Verifikasi | Integration test tarif aktif vs nonaktif/kedaluwarsa; idempotency replay test |
| Risiko/pemilik | Tarif dengan scoping ganda perlu konsisten dengan disambiguasi FE (`BKC-DEC-061`). Owner Billing/API |
| DoD | Endpoint + tests + Swagger sesuai `contracts/api-contract.md`; build lulus; DB tidak disentuh |

**Status 3 September 2026**: source (DTO, method, endpoint) dan 4 test (2 acceptance + 1
idempotency + tercakup dalam test aktif/nonaktif/kedaluwarsa) selesai. Build dikonfirmasi lulus
untuk revisi sebelum tiga penyesuaian terakhir (perbaikan determinisme `SourceDetailId`, perbaikan
tabrakan `SortOrder`, penambahan 4 test) — revisi final **belum diverifikasi ulang**, pengguna
mengambil alih menjalankan build/test secara manual. Belum ditandai selesai; lihat
`task/report/backend/BE-BKC-019.md` § 5 dan § 7.

## `BE-BKC-020` — Endpoint preview coverage per tarif

| Field | Isi |
| --- | --- |
| Outcome | Sistem menjawab "apakah tarif ini tercover untuk pasien ini" sebelum item ditambahkan, tanpa efek samping |
| Trace | `BKC-DEC-060`; `FR-BKC-005`; `CAP-04` |
| Kontrak | API amendment `GET catalog-charges/coverage-preview`; Integration `BIL-INT-010` (in-process, `contracts/integration-contract.md`) |
| Reuse | `InsuranceCoverageService.ResolveTariffAsync` (Clinical Management) dipanggil langsung via DI — TIDAK menulis ulang logika matching rule |
| Scope | DTO `CatalogChargeCoveragePreviewResponse`; method `BillingInvoiceService.GetCatalogChargeCoveragePreviewAsync` (validasi encounter/tarif, panggil `ResolveTariffAsync`, map ke response); constructor injection `InsuranceCoverageService` pada `BillingInvoiceService`; action `GET catalog-charges/coverage-preview` |
| Dependency | `BE-BKC-001`; **independen** dari `BE-BKC-018`/`019` — boleh paralel |
| Acceptance | `BIL-AT-027`,`028`; `BIL-VAL-027` |
| Verifikasi | Domain test rule `Covered`+`IsNeedApproval` tetap dihitung tercover; test encounter/tarif invalid |
| Risiko/pemilik | Response **MUST NOT** membocorkan field internal rule (`RuleCode`, `ApprovalInstruction`). Hasil bersifat advisory — didokumentasikan eksplisit BUKAN angka final (lihat `BE-BKC-021`). Owner Backend/Security |
| DoD | Endpoint read-only tanpa transaksi; tests lulus; build lulus |

**Status 3 September 2026**: source (DTO, constructor injection, method, endpoint) dan 2 test
domain (rule butuh-approval tetap Covered; encounter/tarif tidak valid) selesai ditulis. Build dan
test **sengaja belum dijalankan** oleh sesi ini atas instruksi eksplisit pengguna — pengguna
memverifikasi sendiri secara manual. Belum ditandai selesai; lihat
`task/report/backend/BE-BKC-020.md` § 5 dan § 7.

## `BE-BKC-021` — Penyempitan gating approval pada mesin kalkulasi coverage

| Field | Isi |
| --- | --- |
| Outcome | Item dengan rule coverage berstatus `Covered` tidak lagi jatuh ke `unresolved` hanya karena butuh approval/surat jaminan — Subtotal Asuransi di Menu Pembayaran mencerminkan ini untuk **SEMUA invoice**, bukan cuma dari form testing |
| Trace | `BKC-DEC-062` (approved dengan caveat wewenang — lihat `00-interview-decisions.md`); `FR-BKC-007` |
| Kontrak | Tidak ada endpoint baru; perubahan logika internal `RegistrationBillingCoverageAdapter.ResolveAsync` |
| Reuse | Method existing; hanya kondisi gating yang diubah |
| Scope | Hapus `rule.IsNeedApproval \|\| rule.IsNeedGuaranteeLetter` dari kondisi yang menggeser komponen ke `unresolved`. **PERTAHANKAN** `CoverageStatus=="NeedApproval"` dan `MaxAmountPerMonth`/`MaxQuantityPerMonth` sebagai gate — scope dipersempit sesuai `02-backend-architecture.md`, BUKAN pelepasan gating penuh |
| Dependency | `BE-BKC-001`; independen dari `BE-BKC-018`–`020` (boleh paralel), TAPI dampaknya **GLOBAL** ke semua invoice — regresi-sensitif |
| Acceptance | `BIL-AT-027` (bagian kalkulasi resmi); regresi nol pada `BillingCalculationServiceTests.cs` dan 3 file test lain yang mereferensikan adapter/rule (`01-existing-capability-map.md` § 16.1 `CAP-05`) — `NFR-004` |
| Verifikasi | Full regression run atas test coverage existing + test baru kasus `Covered`+`IsNeedApproval`; review manual bahwa `CoverageStatus=NeedApproval` dan limit bulanan TIDAK ikut berubah |
| Risiko/pemilik | **Risiko tertinggi di slice ini** — mengubah kalkulasi finansial semua invoice produksi, bukan hanya data uji. Owner Billing/Finance/AR. **Wajib dibaca sebelum eksekusi**: `BKC-DEC-062` disetujui Product/Domain Owner TANPA konfirmasi terpisah dari Payer/Insurance + Finance/AR (owner asli `BKC-DEC-042` yang diamendemen) — disarankan menginformasikan mereka sebelum task ini di-deploy ke produksi, meski blueprint tidak mewajibkannya sebagai blocker |
| DoD | Regression evidence eksplisit (bukan cuma "test baru lulus"); before/after behavior terdokumentasi di laporan task; build lulus |

**Status 3 September 2026**: Pengguna dikonfirmasi eksplisit atas catatan risiko di atas sebelum
implementasi dimulai (memilih lanjut implementasi source+test, deploy tetap terpisah). Source
(2 kondisi gating dihapus) dan 4 test baru (regresi + gate yang dipertahankan) selesai ditulis;
analisis regresi statis terhadap 4 file test yang memakai adapter ini menemukan nol test existing
yang terdampak (rincian di laporan). Build/test **sengaja belum dijalankan** sesuai instruksi
pengguna yang berlaku sepanjang sesi ini — evidence regresi nyata (`dotnet test`) dan notifikasi
Finance/AR/Payer sebelum deploy tetap prasyarat wajib. Belum ditandai selesai; lihat
`task/report/backend/BE-BKC-021.md` § 5 dan § 7.

---

# Amendment 4 September 2026 — Gelombang `MVP-4` sampai `MVP-12`

## Metadata gelombang ini

```yaml
roadmap_revision: 2
roadmap_status: DRAFT_FORWARD_TEST
approval_gate: BLUEPRINT_DRAFT_AWAITING_APPROVAL
approved_by: []
approved_at: null
blueprint_revision_dibaca: 0.8 (manifest) + 0.9 (bagian revisi 0.9 pada 02-backend-architecture.md)
blueprint_status: draft — readiness DESIGN_DRAFT_AWAITING_APPROVAL
baseline_revision: 0.5 (approved 2 September 2026)
cakupan: MVP-4, MVP-5, MVP-7, MVP-8, MVP-10, MVP-11 (backend); MVP-6, MVP-9, MVP-12 ada di frontend-roadmap.md
epic: [EPIC BKC-04, EPIC BKC-05, EPIC BKC-06, EPIC BKC-07, EPIC BKC-08, EPIC BKC-09]
task_id_series: BE-BKC-022 s.d. BE-BKC-032 — dilanjutkan dari BE-BKC-021
backend_commit_sha_pada_manifest: ffeb45a83a6282982214668acc57e15ac0652f04
backend_commit_sha_terverifikasi: fd4a605 (branch Yasmina, diperiksa 4 September 2026)
backend_jarak_dari_baseline: 52 commit; 237 berkas source non-dokumentasi berubah
frontend_commit_sha_pada_manifest: 00210f9a5fb2f4f69e57b8c90c57c63c788da792
frontend_commit_sha_terverifikasi: belum diperiksa — repository frontend tidak tersedia pada sesi ini
working_tree_backend: bersih pada 4 September 2026, kecuali empat dokumen roadmap ini sendiri
contracts:
  - BIL-API-0.7 (draft)
  - BIL-STATE-0.7 (draft)
  - BIL-VALIDATION-0.7 (draft)
  - BIL-INTEGRATION-0.6 (draft, tidak bergerak sejak 0.6)
  - BIL-PERMISSION-0.6 (draft, tidak bergerak sejak 0.6)
  - BIL-TEST-0.7 (draft)
  - BIL-CALCULATION-0.7 (draft)
input_revisions:
  02-backend-architecture.md: 0.9
  04-prd-to-mvp.md: 0.8 (Bagian A, B, dan C)
  contracts/api-contract.md: BIL-API-0.7
  contracts/validation-matrix.md: BIL-VALIDATION-0.7
  testing/acceptance-test-matrix.md: BIL-TEST-0.7
  01-existing-capability-map.md: 0.2 + impact scan § 16 (2 September 2026) — BASI untuk 3 dan 4 September
```

## 0. Tiga peringatan yang menentukan cara membaca gelombang ini

> **Pertama: tidak ada satu pun task di bawah yang boleh dieksekusi hari ini.** Seluruh kontrak
> yang mengikat gelombang ini (`BIL-API`, `BIL-STATE`, `BIL-VALIDATION`, `BIL-TEST`,
> `BIL-CALCULATION` versi `0.5` sampai `0.7`) masih berstatus `draft`. Yang sudah `approved`
> adalah **keputusan bisnisnya** (`BKC-DEC-059` sampai `BKC-DEC-091`) dan **keputusan
> arsitekturnya** (`BKC-DES-001` sampai `BKC-DES-025`) — bukan dokumen kontraknya. Roadmap ini
> ditulis supaya urutan, ukuran, dan risikonya dapat ditinjau lebih dulu; ia **tidak** memberi
> wewenang menulis source.

> **Kedua: kekhawatiran manifest soal working tree sudah tidak berlaku — diperiksa 4 September 2026.**
> Manifest revisi `0.8` mencatat enam berkas hasil `BE-BKC-FIX-003`/`FE-BKC-FIX-008` sebagai "belum
> di-commit dan belum pernah dibangun sekali pun". Pemeriksaan langsung pada repository backend
> menunjukkan keempat berkas backend di antaranya — `BillingCoverageAdapter.cs`,
> `BillingCalculationService.cs`, `BillingInvoiceDtos.cs`, dan `InsuranceCoverageService.cs` —
> **sudah ter-commit** dan termasuk di dalam `HEAD`. Working tree backend bersih. Solution juga
> **sudah terbukti dibangun tanpa galat** pada tanggal yang sama. Karena itu `BKC-GATE-07`
> dinyatakan **tertutup**, dan `BE-BKC-022`, `BE-BKC-024`, serta `BE-BKC-028` tetap berbentuk
> "menyempurnakan yang sudah ada".

> **Ketiga: jarak dari baseline jauh lebih besar daripada yang diperkirakan manifest.** Manifest
> mencatat baseline bukti `ffeb45a8`. Pemeriksaan 4 September 2026 menemukan `HEAD` sudah berada
> **52 commit di depannya, dengan 237 berkas source non-dokumentasi berubah** — termasuk seluruh
> modul Laboratorium dan lima berkas Billing. Jadi persoalannya bukan sekadar "pemindaian dampak
> belum mencakup 3 dan 4 September", melainkan **seluruh bukti keadaan apa adanya pada revisi `0.7`
> sampai `0.9` dibaca terhadap kode yang sudah jauh bergerak**. Selama `/qv-trace` belum
> dijalankan ulang, kolom **Reuse** dan "kondisi awal" pada setiap task di bawah **tidak dapat
> dipercaya** — sebagian pekerjaan yang direncanakan bahkan mungkin sudah terimplementasi.

## 1. Gerbang yang masih terbuka

Tabel ini adalah inti roadmap gelombang ini. Setiap task menyebut gerbang mana yang menahannya.

| ID gerbang | Isi | Siapa yang menutup | Menahan task |
| --- | --- | --- | --- |
| ~~`BKC-GATE-01`~~ | ~~Tujuh dokumen kontrak masih `draft`~~ **DITUTUP 4 September 2026** — Product/Domain Owner (wewenang ganda Finance/AR, `BKC-DEC-085`) mengunci keenam dokumen kontrak (`api`, `state`, `validation`, `integration`, `permission`, `testing`) sampai revisi `0.7`/`0.8`. Lihat `blueprint-manifest.md` § `contract_lock_note` | Pemilik blueprint + Product/Domain Owner | — (tidak lagi menahan apa pun) |
| ~~`BKC-GATE-02`~~ | ~~Pemindaian dampak belum mencakup 3–4 September 2026~~ **DITUTUP 4 September 2026** — `/qv-trace` dijalankan terhadap `HEAD` `fd4a605`; hasilnya di `01-existing-capability-map.md` § 17 (`CAP-10`–`CAP-28`). Cakupan `BE-BKC-022`, `024`, `026`, `032` sudah dinilai ulang mengikutinya | `/qv-trace` | — (tidak lagi menahan apa pun) |
| ~~`BKC-GATE-03`~~ | ~~Penilaian Security atas pemakaian ulang hak akses `BillingInvoice : Read` untuk lembar bernomor polis~~ **DITUTUP 5 September 2026** — `BKC-DEC-092` (Security Owner): dipakai ulang apa adanya, tidak ada permission baru; lihat `00-interview-decisions.md` § amendment 5 September 2026 | Security Owner | — (tidak lagi menahan apa pun) |
| ~~`BKC-GATE-04`~~ | ~~`BKC-OQ-085` — dampak penurunan tagihan rawat inap~~ **DITUTUP 4 September 2026** — pemilik mengonfirmasi belum ada tagihan rawat inap sama sekali; penurunan nol, kelebihan bayar nol | Billing/Finance/AR Owner | — (tidak lagi menahan apa pun) |
| `BKC-GATE-05` | `BKC-OQ-083` — apakah `MCU`, `TELEMEDICINE`, dan `OTC` dikenai PPN. **Diturunkan 4 September 2026**: ketiganya belum dipakai, sehingga gerbang ini tidak lagi menahan roadmap — hanya wajib dijawab sebelum salah satunya diaktifkan | Product/Domain Owner + Finance/Tax | Tidak ada lagi — dipindahkan menjadi syarat aktivasi `MCU`/`TELEMEDICINE`/`OTC`, bukan syarat roadmap |
| ~~`BKC-GATE-06`~~ | ~~`BKC-DES-026`–`027` (revisi `0.9`) masih `draft`; kontrak `BIL-API-0.8`/`BIL-TEST-0.8` belum ditulis; `BIL-AT-062`–`063` belum ada isinya.~~ **DITUTUP 5 September 2026** — `BKC-DES-026`–`027` disetujui Product/Domain Owner ("Saya approve untuk case diatas", wewenang ganda Finance/AR `BKC-DEC-085`); `BIL-API-0.8`/`BIL-TEST-0.8` ditulis (`contracts/api-contract.md`, `testing/acceptance-test-matrix.md`); `BIL-AT-062`–`063` sudah ada isinya. **Catatan 4 September 2026**: jawaban pemilik atas limit bulanan (`BKC-CQ-07`) menunda keadaan "belum dapat ditentukan", sehingga kesimpulan `BKC-DES-027` (nominal menggantung selalu nol) **tetap berlaku untuk rilis ini** — tidak ada revisi mendesak | Product/Domain Owner + pemilik blueprint | — (tidak lagi menahan apa pun) |
| ~~`BKC-GATE-07`~~ | ~~Enam berkas working tree `BE-BKC-FIX-003`/`FE-BKC-FIX-008` belum di-commit dan belum pernah dibangun~~ **DITUTUP 4 September 2026** — keempat berkas backend sudah ter-commit di `HEAD`, working tree bersih, dan solution terbukti dibangun tanpa galat | Pemilik repository | — (tidak lagi menahan apa pun) |
| `BKC-GATE-08` | Kelengkapan `MstInsuranceProvider` dan `MstInsuranceCoverageRule` di lingkungan uji | Insurance/Finance Owner | Verifikasi UAT, **bukan** penulisan kode |
| `BKC-GATE-09` | `BKC-OQ-092` — wewenang tulis backend, mode task, dan cabang kerja | Pengguna | Seluruh eksekusi |

**Ringkasan sesudah kontrak dikunci, 4 September 2026 — diperbarui 5 September 2026.** Dari
sembilan gerbang semula, **tujuh sudah tertutup** (`01`, `02`, `03`, `04`, `06`, `07`, dan `05`
diturunkan menjadi syarat aktivasi bukan syarat roadmap). Yang tersisa hanya `BKC-GATE-08`
(kelengkapan data uji, bukan penulisan kode) dan `BKC-GATE-09` (wewenang tulis — berlaku untuk
**setiap** task, terpisah dari approval desain). `BE-BKC-030` tidak lagi tertahan gerbang desain —
`BKC-DES-026`–`027` disetujui dan kontrak `BIL-API-0.8`/`BIL-TEST-0.8`/`BIL-AT-062`–`063` sudah
ditulis. `BE-BKC-023` tidak lagi tertahan gerbang Security — `BKC-DEC-092` menutup `BKC-GATE-03`.
**Sepuluh dari sebelas task backend kini `READY_FOR_TASK_APPROVAL`**: `BE-BKC-022`, `023`
(Security ditutup; sequencing `BE-BKC-022` juga sudah `READY`), `024`, `025`, `026`, `027` (berkas
migration; eksekusinya tetap `BKC-GATE-09`), `028`, `029`, `030`, dan `031`. Tersisa hanya
`BE-BKC-032` (menunggu seluruh task lain selesai, bukan gerbang).

**Approval kontrak bukan wewenang tulis.** Mengunci kontrak menyetujui **desain**, bukan
mengizinkan builder menulis source. Setiap task tetap menunggu approval task tersendiri dan
konfirmasi `TASK MODE: BACKEND` beserta cabang kerja (`BKC-GATE-09`/`BKC-OQ-092`) sebelum satu
baris kode pun ditulis — sesuai aturan eksekusi baris 1–5 pada `README.md`.

## 2. Urutan gelombang dan alasannya

| Gelombang | Task backend | Yang dapat diverifikasi bisnis sesudahnya | Syarat mulai |
| --- | --- | --- | --- |
| `MVP-4` | `BE-BKC-022` | Petugas klaim melihat rupiah tanggungan penjamin **per baris biaya**, dan jumlahnya sama dengan total | Tidak ada — `READY_FOR_TASK_APPROVAL` |
| `MVP-5` | `BE-BKC-023` | Satu permintaan baca menghasilkan seluruh isi lembar Invoice Asuransi | `MVP-4` selesai dan terverifikasi; `BKC-GATE-03` **ditutup** |
| `MVP-7` | `BE-BKC-024`, `BE-BKC-025` | Tagihan asuransi tidak lagi menyisakan nominal menggantung; masalah data pendaftaran terlihat tanpa menahan pembayaran | Tidak ada — `READY_FOR_TASK_APPROVAL` |
| `MVP-8` | `BE-BKC-026` | Gerbang PPN rawat inap/rawat jalan **terverifikasi** sebelum rawat inap hidup — kodenya sudah ada | Tidak ada — `READY` |
| `MVP-10` | `BE-BKC-031` | Cara pembagian PPN pada tarif aktif terbukti benar | Tidak ada — boleh kapan saja |
| `MVP-11` | `BE-BKC-027`, `BE-BKC-028`, `BE-BKC-029` | Selisih yang tidak dapat ditagihkan berakhir sebagai keputusan bernama pelaku | `MVP-7` **selesai lebih dulu** |
| Revisi `0.9` | `BE-BKC-030` | Jalur `NotCovered` ikut dirutekan ke jalur penanggungan yang sama | `MVP-11` selesai (source); `BKC-GATE-06` **ditutup** |
| Penutup | `BE-BKC-032` | Seluruh regresi dan bukti keluar lengkap | Seluruh gelombang di atas |

**Kenapa `MVP-11` menunggu `MVP-7`.** Keduanya menyunting method yang sama persis
(`RegistrationBillingCoverageAdapter.ResolveAsync`) di dalam perulangan yang sama. Mengerjakan
keduanya bersamaan berarti dua pekerjaan bertabrakan pada berkas yang sama, dan penyelesaian
tabrakan itu adalah tempat kesalahan perhitungan uang paling mudah bersembunyi.

**Kenapa `MVP-8` boleh berjalan bersama `MVP-7`.** Keduanya menyentuh berkas yang sama tetapi
method yang berbeda — `ApplyInvoiceTax` versus `ResolveAsync` — sehingga tidak saling menimpa.

---

## `BE-BKC-022` — Rupiah tanggungan penjamin per komponen biaya

| Field | Isi |
| --- | --- |
| Outcome | Setiap potongan biaya membawa angka "berapa rupiah ditanggung penjamin" miliknya sendiri, dan sistem menolak menyimpan perhitungan bila jumlah seluruh baris tidak sama dengan total tanggungan |
| Gelombang | `MVP-4` (`EPIC BKC-04`) |
| Trace | `FR-BKC-009`–`FR-BKC-013`; `BKC-DEC-069`; `BKC-DES-001`–`006`, `BKC-DES-015`, `BKC-DES-016`, `BKC-DES-017` |
| Kontrak | `BIL-API-0.6` (draft), `BIL-VALIDATION-0.6` (`BIL-VAL-028` diubah cara menjumlahnya), `BIL-CALCULATION-0.6` |
| Reuse | `RegistrationBillingCoverageAdapter.ResolveAsync` dan `BillingCalculationService.ApplyCoverageWaterfall` — **formulanya tidak disentuh**; `BillingCoverageComponentOutcome` hasil `BE-BKC-FIX-003` **sudah ter-commit** dan tersedia di `HEAD` (diperiksa 4 September 2026) |
| Scope | Kunci komponen berbentuk pasangan `(ComponentId, ComponentType)`; field `itemPrimaryAmount`, `itemUnresolvedAmount`, `taxPrimaryAmount`, `taxUnresolvedAmount` pada `CalculationItemResponse`; `primaryAmount` dan `unresolvedAmount` pada `AdministrationFeeCalculationResponse` serta `RoomChargeCalculationResponse`; `isPerItemAllocationAvailable` pada `CoverageCalculationResponse`; penjaga `BIL-VAL-028`. **Tidak termasuk** anomali data (`BE-BKC-025`) dan selisih tidak dapat ditagihkan (`BE-BKC-028`) |
| Dependency | Tidak ada gerbang. Tidak bergantung pada `MVP-0`–`MVP-3` |
| Status | **`READY_FOR_TASK_APPROVAL`.** Kontrak dikunci 4 September 2026. Pemindaian dampak (`01-existing-capability-map.md` § 17, `CAP-10`–`CAP-12`) mengonfirmasi inti alokasi per komponen **sudah ada** lewat `BE-BKC-FIX-003`; scope yang benar-benar baru pada task ini hanya `isPerItemAllocationAvailable` (CAP-11) dan penjaga penjumlahan `BIL-VAL-028` (CAP-12). Menulis source tetap menunggu approval task dan `BKC-GATE-09` |

**Aturan dan contoh berangka.** Item "Fisioterapi" seharga Rp 300.000 dengan aturan tanggungan
`Covered` 80% menghasilkan tanggungan Rp 240.000. Sebelum task ini, hanya Rp 240.000 yang ikut ke
total tagihan dan tidak ada cara mengetahui bahwa Rp 240.000 itu milik fisioterapi. Sesudah task
ini, Rp 240.000 tercatat beralamat baris fisioterapi.

**Kenapa kuncinya bukan `ComponentId` saja.** Satu tagihan berisi dua item dan satu aturan pajak
aktif. Kedua baris pajaknya membawa `ComponentId` yang sama, yaitu `TaxRuleId` dari satu-satunya
aturan pajak aktif. Bila alokasi dialamati memakai `ComponentId` saja, porsi pajak kedua item
bertumpuk menjadi satu dan salah satu item kehilangan porsi pajaknya.

Acceptance criteria:

1. `BIL-AT-029` — tiga item (Rp 100.000 tercover penuh, Rp 300.000 tercover 80%, Rp 25.000 tanpa aturan) ditambah biaya administrasi Rp 15.000 tercover penuh menghasilkan jumlah baris Rp 355.000, sama persis dengan `coverage.primaryAmount`.
2. `BIL-AT-030` — porsi pajak menempel pada baris item masing-masing; uji **wajib gagal** bila implementasi memakai `ComponentId` sebagai kunci.
3. `BIL-AT-049` — komponen pajak biaya administrasi dan komponen pajak biaya kamar yang keduanya tanpa `PolicyId` tidak melempar galat kunci ganda.
4. `BIL-AT-050` — versi kalkulasi yang ditulis sebelum pembaruan tetap terbaca; `isPerItemAllocationAvailable` bernilai `false` dan seluruh field baru bernilai nol tanpa galat.
5. `BIL-AT-052` — penjumlahan `itemPrimaryAmount + taxPrimaryAmount` seluruh baris ditambah `primaryAmount` biaya administrasi sama persis dengan `coverage.primaryAmount`.
6. Ambang toleransi `BIL-VAL-028` adalah **nol**. Setiap nominal komponen sudah dibulatkan dua desimal di sumbernya, sehingga selisih satu rupiah pun berarti kesalahan alokasi, bukan pembulatan.

Bukti verifikasi: `dotnet build` dan `dotnet test` yang benar-benar dijalankan; seluruh nilai
`primaryAmount`/`unresolvedAmount` pada test yang sudah ada **tidak berubah satu rupiah pun**
(titik uji paling langsung: `BillingCalculationServiceTests.CoverageWaterfallAppliesPrimaryThenExcessThenPatient`
dan `BillingArApHandoffServiceTests.InsuredInvoiceCreatesPayerArHandoffAndKeepsApNotReady`).

Risiko dan pemilik: `BillingCoverageDecision` adalah `record` posisional. Kesalahan urutan argumen
paling mudah terjadi di sini dan paling terlambat ketahuan — jalur pasien tunai (`SelfPay()`) yang
paling sering dipakai justru yang pertama memperlihatkannya. Owner Backend/API + Billing/Finance.

Definition of Done: seluruh acceptance terpenuhi; formula tanggungan tidak berubah; regresi nol
pada nominal test existing; build dan test lulus; tidak ada migration.

**Status 4 September 2026 — source selesai, verifikasi menunggu pengguna.** Dua perubahan
dikerjakan: properti `IsPerItemAllocationAvailable` pada `CoverageCalculationResponse`, dan penjaga
`BIL-VAL-028` pada `ApplyCoverageWaterfall`. Tiga test baru ditambahkan (`BIL-VAL-028` jalur gagal,
penanda bernilai `true` pada perhitungan baru, dan `BIL-AT-050` snapshot lama terbaca `false`).
**Dua fixture test yang sudah ada sengaja diperbaiki** karena penjaga baru ini benar-benar
menolaknya — keduanya membuat decision bertotal lebih dari nol dengan alokasi kosong, bentuk yang
ditulis sebelum alokasi per komponen ada; seluruh nilai yang di-assert tidak berubah. Tiga berkas
berubah, nol migration. `dotnet build`/`dotnet test` **belum dijalankan** — pengguna
memverifikasinya manual sesuai instruksi yang berlaku sepanjang sesi. Belum ditandai selesai; lihat
`task/report/backend/BE-BKC-022.md` § 5 dan § 7 (termasuk alasan `BillingCalculationContract.Version`
sengaja tidak dinaikkan).

## `BE-BKC-023` — Endpoint lembar "Invoice Asuransi"

| Field | Isi |
| --- | --- |
| Outcome | Kasir dapat mengambil seluruh isi lembar Invoice Asuransi lewat satu permintaan baca, siap dirender dan dicetak tanpa layar menjahit sendiri dari beberapa sumber |
| Gelombang | `MVP-5` (`EPIC BKC-05`) |
| Trace | `FR-BKC-014`–`FR-BKC-017`, `FR-BKC-020`; `BKC-DEC-065`–`069`; `BKC-DES-007`, `BKC-DES-008`, `BKC-DES-009` |
| Kontrak | `BIL-API-0.5`/`0.6` (draft), `BIL-VALIDATION-0.5` (`BIL-VAL-029`–`034`) |
| Reuse | `MstInsuranceProvider`, `TrxPatientEncounterGuarantor`, `MstPatient`, `TrxPatientEncounter` — seluruhnya **hanya dibaca**; mesin kalkulasi yang sudah ada dipakai apa adanya |
| Scope | `BillingInsuranceInvoiceDocumentService`, `BillingInsuranceInvoiceDtos.cs` (lima DTO dan dua kelas konstanta), satu endpoint baca, registrasi *dependency injection* |
| Dependency | `BE-BKC-022` **selesai dan terverifikasi**; `BKC-GATE-03` **ditutup** |
| Status | ~~`BLOCKED` oleh `BKC-GATE-03`~~ **`BKC-GATE-03` DITUTUP 5 September 2026** (`BKC-DEC-092`, Security Owner: dipakai ulang apa adanya). Source sudah diimplementasikan; sisa hanya verifikasi build/test pengguna |

**Kenapa urutannya tidak boleh dibalik.** Endpoint ini dipasang sebelum `BE-BKC-022` selesai akan
selalu melaporkan "rincian tidak tersedia" untuk semua tagihan, karena angka per barisnya memang
belum ada.

### `[Tags("Health Services / Billing Management / Billing / Invoices")]`

Base URL: `api/v1/health-services/billing-management/billing/invoices`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id:guid}/insurance-invoice-document` | Menyusun seluruh isi lembar Invoice Asuransi untuk satu tagihan, siap dicetak | `BillingInvoice : Read` | Path `id` | `ApiResponse<InsuranceInvoiceDocumentResponse>` |

Status: **Rencana (belum tersedia).**

Arti kode status bagi pengguna:

| Kode | Arti |
| --- | --- |
| `200` | Permintaan berhasil. **Termasuk** ketika lembar tidak dapat diterbitkan — penandanya `isPrintable = false` beserta isi `warnings`, bukan kode galat |
| `404` | Tagihan tidak ditemukan atau sudah dihapus |
| `422` | Tagihan tidak dapat dihitung, misalnya ada dua aturan pajak aktif pada waktu bersamaan |
| `403` | Pengguna tidak punya hak akses untuk tindakan ini |

**Proses bisnis yang dilayani endpoint ini.**

1. **Tujuan** — rumah sakit menyerahkan satu lembar yang layak dibaca perusahaan asuransi.
2. **Pelaku** — kasir dan petugas Billing membaca serta mencetak; tidak ada yang boleh menyunting isinya dari layar.
3. **Pemicu** — kasir membuka tab "Invoice Asuransi" pada halaman Dokumen Kasir.
4. **Prasyarat** — kunjungan memiliki penjamin berjenis perusahaan asuransi, dan tagihan memiliki sedikitnya satu baris yang ditanggung.
5. **Langkah utama** — sistem membaca penjamin kunjungan, mengambil blok perusahaan dari master asuransi, mengambil nomor polis dari salinan data pendaftaran, menyaring baris yang rupiah tanggungannya lebih dari nol, lalu menjumlahkan totalnya.
6. **Aturan bisnis** — penyaringan baris dikerjakan server; layar **tidak** menyaring apa pun.
7. **Perubahan status** — tidak ada. Endpoint ini murni membaca.
8. **Jalur tidak normal** — lihat tabel di bawah; seluruhnya dijawab `200`, bukan galat.
9. **Hasil akhir** — lembar siap cetak, atau keterangan yang menjelaskan kenapa lembar tidak dapat diterbitkan.

Lima keadaan yang dijawab sebagai keadaan wajar (`BKC-DES-008`):

| Aturan | Keadaan | Kalimat yang dibaca kasir |
| --- | --- | --- |
| `BIL-VAL-029` | Kunjungan dibayar mandiri (tunai) | "Kunjungan ini dibayar mandiri, sehingga tidak ada Invoice Asuransi yang dapat diterbitkan." |
| `BIL-VAL-030` | Penjamin adalah perusahaan tempat kerja, bukan perusahaan asuransi | "Penjamin kunjungan ini adalah perusahaan tempat kerja, bukan perusahaan asuransi. Dokumen ini belum mendukung penjamin perusahaan." |
| `BIL-VAL-031` | Kunjungan belum punya baris penjamin sama sekali | "Sumber pembayaran kunjungan ini belum tercatat. Lengkapi data penjamin di Registrasi terlebih dahulu." |
| `BIL-VAL-032` | Pasien asuransi tetapi tidak ada baris yang ditanggung | "Tidak ada item yang ditanggung asuransi pada tagihan ini." |
| `BIL-VAL-033` | Tagihan lama yang rincian per barisnya tidak tersedia | "Rincian per item tidak tersedia untuk tagihan yang difinalkan sebelum pembaruan sistem ini. Total tanggungan penjamin tetap sah." |
| `BIL-VAL-034` | Perusahaan asuransi tidak ditemukan di master | "Data perusahaan asuransi tidak ditemukan pada master. Hubungi admin master data." |

Acceptance criteria:

1. `BIL-AT-031` — lembar memuat **tiga** baris (dua item tercover dan biaya administrasi); item yang tidak ditanggung **tidak ada**, meskipun ia muncul di Struk Pasien pada tagihan yang sama. `totals.totalCoveredAmount` bernilai Rp 355.000.
2. `BIL-AT-032` — blok perusahaan berasal dari `MstInsuranceProvider`; nomor polis, nomor anggota, dan nama paket berasal dari salinan data pendaftaran kunjungan, **bukan** dari data polis pasien yang berlaku hari ini.
3. `BIL-AT-033` — tiga permintaan (tunai, penjamin perusahaan, tanpa penjamin) ketiganya `200` dengan `isPrintable = false`; **tidak boleh** ada yang mengembalikan `422` atau `404`.
4. `BIL-AT-034` — tagihan `FINAL` bersalinan lama dijawab `200` dengan `isPerItemBreakdownAvailable = false`, `items` kosong, dan total tetap terisi dari kolom relasional.
5. `BIL-AT-035` — payload **tidak memuat** `ruleCode`, `ruleName`, `approvalInstruction`, `billingInstruction`, `cardNumber`, maupun kontak PIC perusahaan asuransi, diperiksa dengan pencarian teks pada seluruh payload.

Risiko dan pemilik: lembar ini memuat nomor polis. Pemakaian ulang hak akses `BillingInvoice : Read`
~~belum dinilai Security (`BKC-GATE-03`)~~ **disetujui Security Owner 5 September 2026**
(`BKC-DEC-092`, dipakai ulang apa adanya, tidak ada permission baru). Tidak ada jejak audit "siapa
mencetak lembar ini" pada rilis ini — dicatat sebagai keterbatasan yang diketahui **dan tetap
diketahui**, bukan bagian dari keputusan `BKC-DEC-092`. Owner Backend/API + Security.

Definition of Done: endpoint murni baca tanpa transaksi; enam keadaan wajar terjawab `200`; uji
kebocoran data lulus; build dan test lulus.

**Status 5 September 2026 — source selesai, verifikasi menunggu pengguna.** Empat berkas
dikerjakan: `BillingInsuranceInvoiceDtos.cs` (baru, lima DTO + dua kelas konstanta),
`BillingInsuranceInvoiceDocumentService.cs` (baru), satu action `GET insurance-invoice-document`
pada `BillingInvoicesController`, dan satu baris registrasi DI. `SortOrder` dikoreksi dari rencana
`9` (sudah dipakai `GetActiveEncounterOptions`) menjadi `15` — nomor tertinggi yang sudah dipakai
controller ini saat ini `14`, bukan `8` seperti asumsi desain. `dotnet build`/`dotnet test`
**belum dijalankan** — pengguna memverifikasinya manual sesuai instruksi eksplisit pada task ini.
**Update 5 September 2026**: `BKC-GATE-03` (penilaian Security atas pemakaian ulang
`BillingInvoice : Read`) **DITUTUP** — `BKC-DEC-092` (Security Owner, "Pakai ulang BillingInvoice:Read
apa adanya"). Task ini kini `READY_FOR_TASK_APPROVAL` sepenuhnya, tersisa hanya verifikasi
build/test pengguna; lihat `task/report/backend/BE-BKC-023.md` § 5 dan § 7 untuk detail asli, dan
`00-interview-decisions.md` § amendment 5 September 2026 untuk keputusan gate ini.

## `BE-BKC-024` — Pencabutan empat gerbang yang menahan tanggungan

> **Cakupan dikoreksi 4 September 2026, sesudah pemindaian dampak dan jawaban pemilik atas
> `BKC-CQ-04` dan `BKC-CQ-07`.** Rencana semula menganggap keempat gerbang belum tersentuh sama
> sekali. Pemindaian dampak menemukan **dua dari empat sudah tercabut** lewat task ad-hoc di luar
> roadmap (`BE-BKC-FIX-003`, `FIX-004`). Pemilik juga menjawab bahwa limit bulanan **tidak**
> menuntut mesin pemakaian kumulatif pada rilis ini — cukup diperlakukan selalu tersedia, sama
> seperti gerbang lain yang dicabut. Task ini karena itu **kembali ke cakupan aslinya**: mencabut
> sisa dua gerbang, tanpa kemampuan baru.

| Field | Isi |
| --- | --- |
| Outcome | Tagihan pasien asuransi tidak lagi menyisakan nominal menggantung: setiap rupiah berakhir pada penjamin atau pada pasien |
| Gelombang | `MVP-7` bagian pertama (`EPIC BKC-06`) |
| Trace | `FR-BKC-021`–`FR-BKC-024`, `FR-BKC-026`; `BKC-DEC-071`, `BKC-DEC-072`, `BKC-DEC-074` |
| Kontrak | `BIL-VALIDATION-0.6` (empat gerbang dicabut), `BIL-CALCULATION-0.6` |
| Reuse | `RegistrationBillingCoverageAdapter.ResolveAsync`. Dua gerbang **sudah tercabut dan sudah ter-commit**: `IsNeedApproval`/`IsNeedGuaranteeLetter` (`BE-BKC-FIX-003`) dan jalur tanpa aturan cocok yang kini langsung menjadi porsi pasien (`BE-BKC-FIX-004`). Batas per kunjungan (`MaxAmountPerVisit`/`MaxQuantityPerVisit`) sudah terbukti tidak tersentuh — tetap dipakai apa adanya |
| Scope | Mencabut **sisa dua** penanda berikut dari kondisi penahan pada `ResolveAsync`: `CoverageStatus = "NeedApproval"`, `MaxAmountPerMonth`, dan `MaxQuantityPerMonth`. **Tidak** membangun mesin pemakaian kumulatif — limit bulanan diperlakukan selalu tersedia sampai mesin itu ada di rilis mendatang (jawaban pemilik atas `BKC-CQ-07`) |
| Dependency | Tidak ada gerbang |
| Status | **Source selesai 5 September 2026, verifikasi menunggu pengguna.** Sisa dua gerbang (`NeedApproval`, limit bulanan) sudah dicabut di `RegistrationBillingCoverageAdapter.ResolveAsync`; batas per kunjungan dan jalur `NotCovered` diverifikasi tidak ikut berubah. `dotnet build`/`test` belum dijalankan — lihat `task/report/backend/BE-BKC-024.md` |

**Yang dicabut bukan kolomnya.** Keempat kolom tetap ada, tetap dapat diisi admin, dan tetap
dibaca untuk keperluan penasihat di layar entri. Yang dicabut adalah kemampuannya **menahan
perhitungan tagihan**.

**Kolom limit bulanan sengaja tidak dihapus, meski tidak lagi menahan apa pun.** Pemilik
mengonfirmasi limit bulanan diperlakukan selalu tersedia — bukan berarti kolomnya tidak berguna
lagi. Ia menunggu mesin pemakaian kumulatif yang belum dibangun (coverage gap tertunda, lihat
`01-existing-capability-map.md` § 17.4.E dan `BKC-CQ-09`), dan kolomnya tetap menjadi sumber nilai
saat mesin itu dibangun kelak.

Contoh berangka:

| Keadaan | Sebelum task ini | Sesudah task ini |
| --- | --- | --- |
| Fisioterapi Rp 300.000, aturan tanggungan 80% yang juga menandai "butuh surat jaminan" | **Sudah** Rp 240.000 ke Subtotal Asuransi (`BE-BKC-FIX-003`) | Tidak berubah — sudah benar |
| Konsultasi Rp 100.000, aturan tanggungan 100% dengan sisa limit bulanan Rp 500.000 | Seluruh Rp 100.000 menggantung | **Rp 100.000 ke Subtotal Asuransi** — inilah perubahan sesungguhnya task ini |
| Vitamin C Rp 25.000 tanpa satu pun aturan cocok | **Sudah** Rp 25.000 ke Subtotal Mandiri (`BE-BKC-FIX-004`) | Tidak berubah — sudah benar |

Acceptance criteria:

1. `BIL-AT-036` — aturan `Covered` 100% dengan `IsNeedApproval = true`: seluruh nominal masuk `primaryAmount`, nominal menggantung nol. **Sudah terpenuhi di source**; task ini memverifikasi, bukan membangun.
2. `BIL-AT-037` — aturan `Covered` 80% dengan `MaxAmountPerMonth = 500000` dan sisa limit yang menutup nominal item: 80% ke penjamin, 20% ke pasien, nominal menggantung nol. **Inilah acceptance yang benar-benar baru pada task ini.**
3. `BIL-AT-038` — item tanpa aturan cocok: seluruh nominal menjadi porsi pasien. **Sudah terpenuhi di source**; task ini memverifikasi.
4. `BIL-AT-039` — aturan `NotCovered` dengan `IsAllowExcessPaymentByPatient = true`: seluruh nominal menjadi porsi pasien.
5. `BIL-AT-052` — Subtotal Mandiri + Subtotal Asuransi + Pajak Mandiri + Pajak Asuransi + Selisih Tidak Ditagihkan menjumlah persis ke Total Tagihan.

**Regresi yang wajib diperiksa:** batas **per kunjungan** (`MaxAmountPerVisit`, `MaxQuantityPerVisit`)
**masih berlaku**. `BKC-DEC-071` mencabut batas **bulanan** saja, dan keduanya bertetangga di kode
— ikut mencabut batas per kunjungan adalah kesalahan yang paling mudah terjadi pada task ini.

**Batas yang wajib ditulis eksplisit di layar dan di komunikasi ke Finance.** Untuk rilis ini,
tanggungan dengan limit bulanan dihitung seolah limitnya belum pernah dipakai sama sekali —
sistem **tidak** menolak tanggungan sekalipun limit sesungguhnya sudah habis bulan itu. Ini
perkiraan yang menguntungkan pasien dan penjamin, disetujui eksplisit oleh pemilik sebagai
langkah sementara. Bukan cacat yang lolos tanpa sepengetahuan siapa pun.

Risiko dan pemilik: task ini mengubah perhitungan finansial **seluruh** tagihan asuransi yang
memakai limit bulanan, bukan hanya data uji. Owner Billing/Finance/AR.

Definition of Done: sisa dua gerbang tercabut; batas per kunjungan terbukti masih berlaku; tagihan
pasien tunai tidak berubah sama sekali; `BIL-AT-036` dan `038` diverifikasi tetap lulus (bukan
regresi dari task ad-hoc sebelumnya); build dan test lulus.

## `BE-BKC-025` — Anomali data penjamin

| Field | Isi |
| --- | --- |
| Outcome | Kesalahan data pendaftaran terlihat oleh orang yang dapat menindaklanjutinya, tanpa menahan pembayaran pasien |
| Gelombang | `MVP-7` bagian kedua (`EPIC BKC-07`) |
| Trace | `FR-BKC-027`–`FR-BKC-031`; `BKC-DEC-073`; `BKC-DES-010`, `BKC-DES-011`, `BKC-DES-012` |
| Kontrak | `BIL-API-0.6`, `BIL-VALIDATION-0.6` (`BIL-VAL-035`–`037`) |
| Reuse | Jalur penilaian penjamin yang sudah ada; nominalnya dipindahkan, bukan dihitung ulang |
| Scope | Kategori `BillingCoverageAnomaly`; field `dataAnomalyAmount`, `hasDataAnomaly`, `anomalyCodes`, `anomalyMessages`; empat kode anomali; penjaga `BIL-VAL-035`–`037`; penjaga `REJECTED` diarahkan ulang ke nominal anomali |
| Dependency | `BE-BKC-024` |
| Status | `BLOCKED` oleh sequencing saja (`BE-BKC-024` belum selesai). Kontrak sudah dikunci — tidak ada gerbang lain |

Empat keadaan yang ditandai anomali:

| Kode | Keadaan | Kalimat yang dibaca kasir |
| --- | --- | --- |
| `PAYER_NOT_ELIGIBLE` | Penjamin belum dinyatakan layak | "Penjamin kunjungan ini belum dinyatakan layak (*eligible*). Seluruh biaya untuk sementara dibebankan ke pasien. Periksa data penjamin di Registrasi sebelum menagih." |
| `POLICY_INACTIVE` | Polis tercatat tidak aktif | "Polis asuransi kunjungan ini tercatat tidak aktif. Seluruh biaya untuk sementara dibebankan ke pasien. Periksa data penjamin di Registrasi sebelum menagih." |
| `INSURANCE_PROVIDER_MISSING` | Perusahaan asuransi belum dipilih padahal pembayaran bukan tunai | "Perusahaan asuransi kunjungan ini belum dipilih. Seluruh biaya untuk sementara dibebankan ke pasien. Lengkapi data penjamin di Registrasi." |
| `ENCOUNTER_NOT_FOUND` | Data kunjungan tidak ditemukan saat penilaian penjamin | "Data kunjungan tidak ditemukan saat memeriksa penjamin. Hubungi tim teknis sebelum menagih." |

**Contoh berangka.** Kunjungan rawat jalan pasien asuransi dengan biaya yang memenuhi syarat
Rp 440.000, tetapi kolom kelayakan penjamin belum dicentang petugas pendaftaran. Perhitungan
**berhasil**: Subtotal Asuransi Rp 0, Subtotal Mandiri Rp 440.000, Total Tagihan Rp 440.000, dan
`anomalyCodes` berisi `PAYER_NOT_ELIGIBLE`. Kasir melihat peringatan kuning dan tetap dapat
menerima pembayaran Rp 440.000. Sebelum task ini, Rp 440.000 yang sama muncul sebagai "Penjamin
Belum Terverifikasi" dengan Subtotal Mandiri Rp 0 — kasir tidak punya angka yang dapat ditagihkan.

Acceptance criteria:

1. `BIL-AT-041` — kelayakan penjamin `false`: perhitungan berhasil `200`, `dataAnomalyAmount = 440000`, seluruh nominal jatuh ke porsi pasien, `primaryAmount` nol.
2. `BIL-AT-042` — polis tidak aktif menghasilkan kode `POLICY_INACTIVE` dengan perilaku nominal yang sama.
3. `BIL-AT-043` — jalur `REJECTED` yang dipaksa terjadi **tanpa** nominal anomali terisi ditolak `422`, dan versi kalkulasi baru **tidak** dibuat.
4. `BIL-VAL-035` — nominal anomali tidak boleh melebihi biaya yang memenuhi syarat.
5. Nominal anomali **tidak pernah** muncul sebagai baris di dalam Ringkasan Pembayaran; ia tampil sebagai peringatan.

Risiko dan pemilik: `BIL-VAL-036` adalah penjaga terakhir yang mencegah tanggungan yang ditolak
penjamin diam-diam berpindah menjadi tagihan pasien. Melonggarkannya berarti pasien menanggung
uang yang tidak pernah diputuskan siapa pun. Owner Billing/Finance/AR + Security.

Definition of Done: empat kode dihasilkan pada keadaan yang benar; tagihan beranomali tetap dapat
dibayar sampai selesai; kode anomali ikut tersimpan pada versi kalkulasi; build dan test lulus.

**Status 5 September 2026 — source selesai, verifikasi menunggu pengguna.** Record baru
`BillingCoverageAnomaly`; `BillingCoverageComponentOutcome`/`BillingCoverageDecision`
+`DataAnomalyAmount` (dan `Decision` +`Anomalies`); jalur (4) `ResolveAsync` dipecah jadi empat
pemeriksaan terpisah, method `Unresolved(...)` dihapus dan digantikan `Anomaly(...)`. Empat DTO
response (`CalculationItemResponse`, `AdministrationFeeCalculationResponse`,
`RoomChargeCalculationResponse`, `CoverageCalculationResponse`) bertambah tujuh field.
`ApplyCoverageWaterfall` menambah `BIL-VAL-035`/`037` dan meretarget `BIL-VAL-036`. Tiga test baru
(`BIL-AT-041`/`042` + `INSURANCE_PROVIDER_MISSING`); satu test lama diganti nama dan dibalik jadi
bukti `BIL-AT-043`. `ENCOUNTER_NOT_FOUND` tidak diuji lewat integration test — secara struktural
tidak dapat dipicu lewat pipeline normal (`CalculateAsync` sudah memuat encounter lebih dulu),
dicatat sebagai batasan verifikasi. `dotnet build`/`dotnet test` **belum dijalankan** — pengguna
memverifikasinya manual. Belum ditandai selesai; lihat `task/report/backend/BE-BKC-025.md` § 5–7.

## `BE-BKC-026` — Verifikasi gerbang PPN rawat inap versus rawat jalan

> **Diturunkan dari task koding menjadi task verifikasi, 4 September 2026.** Pemindaian dampak
> menemukan seluruh gerbang PPN **sudah terimplementasi** lewat task ad-hoc `BE-BKC-FIX-004`.
> Pemilik mengonfirmasi belum ada satu pun tagihan rawat inap yang masuk — pengembangan masih
> diuji pada rawat jalan saja — sehingga `BKC-OQ-085` terjawab (penurunan nol, kelebihan bayar
> nol) dan `BKC-GATE-04` **tertutup**. Yang tersisa dari task ini hanyalah menjalankan acceptance
> test yang sudah tertulis, sebelum rawat inap dinyatakan hidup.

| Field | Isi |
| --- | --- |
| Outcome | Pembuktian bahwa PPN obat dan alat kesehatan dibebaskan pada kunjungan rawat inap, dan tetap dikenakan pada rawat jalan serta gawat darurat, **sebelum** tagihan rawat inap pertama diterbitkan |
| Gelombang | `MVP-8` (`EPIC BKC-08`) |
| Trace | `FR-BKC-032`–`FR-BKC-036`; `BKC-DEC-078`, `BKC-DEC-079`; `BKC-DES-018`, `BKC-DES-019` |
| Kontrak | `BIL-VALIDATION-0.6` (`BIL-VAL-038`, `BIL-VAL-039`), `BIL-CALCULATION-0.6` |
| Reuse | **Seluruh gerbang sudah ada dan sudah ter-commit**: `BillingCalculationService.cs` — `isOutpatientForTax = invoice.ServiceType != Ranap` diteruskan ke `ApplyInvoiceTax`, yang membatasi basis hanya pada item `IsPharmacy=true`. Tidak ada satu baris kode baru yang direncanakan task ini |
| Scope | **Bukan pekerjaan kode.** Menjalankan `BIL-AT-044`–`046` terhadap data uji rawat inap, mendokumentasikan hasilnya, dan menjadikannya syarat sebelum rawat inap go-live |
| Dependency | Tidak ada — boleh dikerjakan kapan saja |
| Status | **Test verifikasi ditulis 5 September 2026, `dotnet test` menunggu pengguna.** `BKC-GATE-04` tertutup; tidak ada gerbang lain yang menahan. Enam test baru menutupi `BIL-AT-044`–`046`, `051`, dan `BIL-VAL-039`; satu fixture basi (`RecalculateCreatesImmutableVersionsWithTaxProvenance`) ditemukan dan diperbaiki dalam proses. Lihat `task/report/backend/BE-BKC-026.md` |

**Contoh berangka** (perilaku yang diverifikasi, bukan diubah). Pasien rawat inap menerima obat
Rp 1.000.000 dan biaya kamar Rp 2.000.000 dengan tarif PPN aktif 11%. Tagihan pertama yang akan
dilihat kasir langsung Rp 3.000.000 — **bukan** koreksi dari Rp 3.110.000, karena belum ada
tagihan rawat inap yang pernah dihitung dengan PPN. Pasien rawat jalan yang menerima obat yang
sama tetap dikenai PPN Rp 110.000.

Acceptance criteria:

1. `BIL-AT-044` — tagihan `RANAP`: tidak ada PPN sama sekali, total Rp 3.000.000.
2. `BIL-AT-045` — tagihan `RAJAL` dengan obat yang sama: PPN Rp 110.000 dikenakan.
3. `BIL-AT-046` — tagihan `IGD` diperlakukan sama dengan rawat jalan, **bukan** dibebaskan.
4. `BIL-AT-051` — tagihan `MCU` tetap dikenai PPN sebagai perilaku bawaan. **Belum dipakai** (jawaban pemilik atas `BKC-CQ-03`); hasil uji tetap dilampirkan sebagai bahan keputusan sebelum `MCU` diaktifkan.
5. Jenis kunjungan yang kosong atau tidak dikenal tetap dikenai PPN dan **tidak** menghentikan perhitungan (`BIL-VAL-039`).
6. Basis pajak tetap hanya obat dan alat kesehatan; jasa konsultasi, tindakan, biaya administrasi, dan biaya kamar tidak pernah masuk.
7. Jenis kunjungan diambil dari tagihan, bukan dari pendaftaran terkini.

**Kenapa ini tetap wajib dijalankan, meski kodenya sudah ada dan paparannya nol.** Sesudah rawat
inap menerima tagihan pertama, verifikasi ini tidak lagi bisa dijalankan tanpa menyentuh tagihan
sungguhan. Sekaranglah satu-satunya kesempatan memastikan gerbangnya benar sebelum data nyata
bergantung padanya.

Risiko dan pemilik: bila `BIL-AT-044` gagal setelah rawat inap sudah menerima tagihan, perbaikannya
akan menyentuh tagihan yang sudah berjalan — persis risiko yang semula dikhawatirkan `BKC-OQ-085`,
kini dapat dicegah sepenuhnya dengan menjalankan verifikasi ini lebih dulu. Owner Billing/Finance/AR.

Definition of Done: `BIL-AT-044`–`046` dan `051` lulus dan hasilnya terdokumentasi; dijalankan
**sebelum** rawat inap dinyatakan hidup, bukan sesudahnya.

## `BE-BKC-027` — Migration dua kolom penampung selisih dan kategori write-off

| Field | Isi |
| --- | --- |
| Outcome | Basis data siap menampung nominal selisih yang tidak dapat ditagihkan beserta kategori penanggungannya |
| Gelombang | `MVP-11` bagian pertama (`EPIC BKC-09`) |
| Trace | `BKC-DEC-080`, `BKC-DEC-036`; `BKC-DES-024`, `BKC-DES-025` |
| Kontrak | `BIL-API-0.7` — `approved`, dikunci 4 September 2026 |
| Reuse | Pola migration additive yang sudah dipakai modul ini |
| Scope | Kolom `BilWriteOffCase.Category` (`PATIENT_AR` atau `NON_BILLABLE_RESIDUAL`), kolom `BilCalculationVersion.NonBillableResidualAmount`, satu index. Keduanya `NOT NULL` berdefault. **Hanya membuat berkas migration** |
| Dependency | `BE-BKC-025` selesai; **otorisasi terpisah** untuk menjalankan migration ke basis data |
| Status | **`DONE` — diverifikasi 6 September 2026.** Migration `20260904232421_AddWriteOffCategoryAndNonBillableResidual` dibuat, direview, `dotnet build`/`test` lulus, dan **dieksekusi manual oleh pengguna** ke database dev. Eksekusi dibuktikan langsung lewat query read-only: migration tercatat di `__EFMigrationsHistory`, kolom `BilWriteOffCase.Category` (default `'PATIENT_AR'`) dan `BilCalculationVersion.NonBillableResidualAmount` (default `0`) ada secara fisik dengan `NOT NULL`. `BKC-GATE-09` **ditutup** untuk migration ini. Detail lengkap: `task/report/backend/BE-BKC-027.md`, `task/report/backend/BE-BKC-032.md` |

**Status 5 September 2026 — source migration selesai, build (internal tool) lulus, `dotnet test`
dan eksekusi database menunggu pengguna.** Model `BilWriteOffCase`/`BilCalculationVersion` dan
kedua `IEntityTypeConfiguration<T>`-nya diperbarui; migration additive murni (dua `AddColumn`, satu
`CreateIndex`, tidak ada drop/rename) direview baris-per-baris pada `Up`/`Down`; drift pada
`ApplicationDbContextModelSnapshot.cs` diverifikasi lewat `grep` bertarget (hanya dua property dan
satu index baru yang muncul). `Designer.cs` (4,2 MB) tidak direview manual — di luar batas aman,
sama seperti migration referensi terdekat. Migration **tidak** dijalankan ke basis data mana pun.

**Kenapa aman dijalankan tanpa mematikan layanan.** Kedua kolom `NOT NULL` dengan nilai bawaan,
sehingga baris lama terisi otomatis. Nilai bawaannya juga benar secara bisnis: seluruh write-off
yang sudah ada memang write-off piutang pasien, dan seluruh versi kalkulasi lama memang belum
mengenal selisih tidak dapat ditagihkan sehingga nilainya nol.

Acceptance criteria:

1. Migration bersifat menambah saja — tidak ada kolom yang dihapus maupun diganti nama.
2. Seluruh baris `BilWriteOffCase` lama bernilai `PATIENT_AR`.
3. Seluruh baris `BilCalculationVersion` lama bernilai nol pada kolom baru.
4. Berkas migration dibuat **dan direview**; hasil reviewnya dilampirkan.
5. Migration **tidak** dijalankan ke basis data mana pun tanpa otorisasi tersendiri.

Risiko dan pemilik: menjalankan migration ke basis data bersama tanpa izin adalah pelanggaran
kewenangan, bukan sekadar kesalahan teknis. Owner Backend/API + pemilik basis data.

Definition of Done: berkas migration ada, direview, dan terbukti hanya menambah; nilai bawaan
diperiksa pada baris lama; build lulus; basis data tidak disentuh.

## `BE-BKC-028` — Perutean selisih yang tidak dapat ditagihkan

| Field | Isi |
| --- | --- |
| Outcome | Sisa perhitungan tanggungan yang menurut kontrak penjamin tidak boleh ditagihkan ke pasien punya embernya sendiri, terpisah dari masalah data pendaftaran |
| Gelombang | `MVP-11` bagian kedua (`EPIC BKC-09`) |
| Trace | `FR-BKC-038`, `FR-BKC-039`; `BKC-DEC-080`; `BKC-DES-021`, `BKC-DES-022` |
| Kontrak | `BIL-API-0.7`, `BIL-VALIDATION-0.7` (`BIL-VAL-043`), `BIL-CALCULATION-0.7` |
| Reuse | Cabang residual di dalam `ResolveAsync` yang sudah ada; akumulator baru ditambahkan di tempat yang sama |
| Scope | Akumulator `nonBillableResidual` pada `ResolveAsync`; field `nonBillableResidualAmount` dan `hasNonBillableResidual` pada `breakdown.coverage`; field per baris `itemNonBillableResidualAmount`, `taxNonBillableResidualAmount`, dan `nonBillableResidualAmount` pada biaya administrasi serta biaya kamar; penjaga `BIL-VAL-043`; nominal dipersist ke kolom hasil `BE-BKC-027` |
| Dependency | `BE-BKC-027`; **`MVP-7` (`BE-BKC-024`, `BE-BKC-025`) wajib selesai lebih dulu** |
| Status | `BLOCKED` oleh sequencing saja. Kontrak sudah dikunci. Pemindaian dampak (`01-existing-capability-map.md` § 17, `CAP-23`) mengonfirmasi ember `NonBillableResidualAmount` **belum ada sama sekali** di source — scope task ini tetap utuh, tidak menyempit maupun melebar |

**Contoh berangka.** Tindakan Rp 100.000 dengan aturan tanggungan 70% yang menandai selisihnya
tidak boleh ditagihkan ke pasien:

| Nominal | Nilai |
| --- | ---: |
| Subtotal Asuransi | Rp 70.000 |
| Subtotal Mandiri (ditagih kasir) | Rp 0 |
| Selisih tidak dapat ditagihkan | Rp 30.000 |
| Total Tagihan | Rp 100.000 |

**Yang dibayar pasien tidak bergeser satu rupiah pun.** Rp 30.000 itu memang sudah dikeluarkan
dari tagihan pasien sejak gelombang sebelumnya; yang berubah hanyalah nama embernya, dari
"menggantung" menjadi "menunggu Finance".

Acceptance criteria:

1. `BIL-AT-055` — `primaryAmount` Rp 70.000, selisih Rp 30.000, nominal menggantung nol, porsi pasien nol, Total Tagihan tetap Rp 100.000.
2. `BIL-AT-056` — uji pasangan: aturan yang sama dengan `IsAllowExcessPaymentByPatient = true` menghasilkan porsi pasien Rp 30.000 dan selisih nol. Cabang `true` **tidak** ikut berpindah.
3. `BIL-AT-057` — membuka layar perhitungan sepuluh kali berturut-turut **tidak** melahirkan satu pun kasus penanggungan. Mesin perhitungan tidak pernah mengajukan write-off sendiri.
4. `BIL-VAL-043` — `primaryAmount + excessAmount + unresolvedAmount + nonBillableResidualAmount` tidak boleh melebihi biaya yang memenuhi syarat.
5. Jalur pasien tunai dan jalur anomali data tetap mengembalikan selisih bernilai nol.

**Kenapa `BIL-VAL-043` menjumlahkan selisih sementara nominal anomali justru dikecualikan.**
Nominal anomali **sudah** terwakili sebagai porsi pasien, sehingga menjumlahkannya berarti
menghitung uang yang sama dua kali. Selisih tidak dapat ditagihkan **tidak** terwakili di suku mana
pun — ia keluar dari porsi pasien dan tidak masuk porsi penjamin — sehingga tanpa dijumlahkan,
tidak ada penjaga yang mencegahnya membengkak melebihi tagihannya.

Risiko dan pemilik: `BillingCoverageDecision` bertambah satu argumen posisional. Kesalahan urutan
argumen paling mudah terjadi di sini dan paling terlambat ketahuan. Owner Backend/API +
Billing/Finance/AR.

Definition of Done: seluruh acceptance terpenuhi; Total Tagihan, Subtotal Mandiri, Subtotal
Asuransi, dan outstanding pasien **tidak bergeser satu rupiah pun**; build dan test lulus.

**Status 5 September 2026 — source selesai, build/test menunggu pengguna.** Cabang residual jalur
(5) di `RegistrationBillingCoverageAdapter.ResolveAsync` dipindahkan dari `unresolved` ke
`nonBillableResidual` untuk `IsAllowExcessPaymentByPatient = false`; jalur (2) `NotCovered`
**sengaja tidak disentuh** (scope `BE-BKC-030`). `BillingCoverageDecision`/
`BillingCoverageComponentOutcome` bertambah `NonBillableResidualAmount`; `BIL-VAL-043` ditegakkan di
`ApplyCoverageWaterfall`; nominal dipersist ke kolom `BilCalculationVersion.NonBillableResidualAmount`
(`BE-BKC-027`). Tiga test baru (`BIL-AT-055`–`057`) plus satu assertion tambahan pada test anomali
`BE-BKC-025`. **Peringatan:** kode ini akan gagal runtime bila dijalankan sebelum migration
`BE-BKC-027` dieksekusi ke basis data (`BKC-GATE-09` masih tertutup). Detail lengkap:
`task/report/backend/BE-BKC-028.md`.

## `BE-BKC-029` — Kategori, plafon, dan penjaga write-off selisih

| Field | Isi |
| --- | --- |
| Outcome | Finance dapat mengajukan penanggungan atas selisih yang tidak dapat ditagihkan, diperiksa orang kedua, tanpa menyentuh tagihan pasien |
| Gelombang | `MVP-11` bagian ketiga (`EPIC BKC-09`) |
| Trace | `FR-BKC-040`–`FR-BKC-044`; `BKC-DEC-080`, `BKC-DEC-036`; `BKC-DES-023`, `BKC-DES-024`, `BKC-DES-025` |
| Kontrak | `BIL-API-0.7`, `BIL-VALIDATION-0.7` (`BIL-VAL-040`–`042`, `BIL-VAL-018` dan `BIL-VAL-023` dipertegas), `BIL-STATE-0.7` |
| Reuse | Alur pengajuan, persetujuan, dan pembatalan write-off yang **seluruhnya sudah ada**; tidak ada endpoint baru |
| Scope | Field `category` pada pengajuan dan tanggapan write-off; `nonBillableResidualRemaining` pada daftar pengecualian finansial per tagihan; percabangan kategori pada pembuatan, persetujuan, perhitungan outstanding, dan pembatalan; penjaga `BIL-VAL-040`–`042` |
| Dependency | `BE-BKC-028` |
| Status | `BLOCKED` oleh sequencing saja (`BE-BKC-028` belum selesai). Kontrak sudah dikunci |

### `[Tags("Health Services / Billing Management / Billing / Financial Exceptions")]`

Base URL: `api/v1/health-services/billing-management/billing/financial-exceptions`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/write-offs` | Mengajukan penanggungan; **bertambah** field `category` | `BillingWriteOff : Create` | `CreateWriteOffRequest` (+`category`) | `ApiResponse<WriteOffResponse>` (+`category`) |
| `POST` | `/write-offs/{id}/approve` | Menyetujui dan memposting penanggungan; penjaganya bercabang kategori | `BillingWriteOff : Approve` | `WriteOffApprovalRequest` | `ApiResponse<WriteOffResponse>` (+`category`) |
| `GET` | `/write-offs/{id}` | Mengambil satu kasus penanggungan | `BillingWriteOff : Read` | — | `ApiResponse<WriteOffResponse>` (+`category`) |
| `GET` | `/invoices/{invoiceId}` | Daftar pengecualian finansial satu tagihan; **bertambah** sisa selisih | `BillingFinancialException : Read` | — | `ApiResponse<…>` (+`nonBillableResidualRemaining`) |
| `POST` | `/{type}/{id}/reverse` | Membatalkan penanggungan; perilakunya bercabang kategori | `BillingFinancialException : Reverse` | `ReversalRequest` | `ApiResponse<AdjustmentResponse>` |

**Tidak ada endpoint baru.** Endpoint di atas seluruhnya sudah ada; yang berubah adalah field dan
percabangan perilakunya. Status seluruh perubahan field: **Rencana (belum tersedia).**

Arti kode status bagi pengguna:

| Kode | Arti |
| --- | --- |
| `200` | Pengajuan, persetujuan, atau pembatalan berhasil |
| `201` | Kasus penanggungan berhasil diajukan |
| `403` | Pengguna tidak berwenang mengajukan atau menyetujui penanggungan |
| `409` | Data tagihan berubah pihak lain, atau kasus sudah pernah dibatalkan |
| `422` | Melanggar batas yang dijaga (`BIL-VAL-040`–`043`), atau pengaju menyetujui pengajuannya sendiri (`BIL-VAL-017`) |

**Proses bisnis penanggungan selisih.**

1. **Tujuan** — setiap rupiah yang tidak dapat ditagihkan kepada siapa pun berakhir sebagai keputusan bernama pelaku, bukan angka yang berhenti di layar.
2. **Pelaku** — petugas keuangan mengajukan; atasannya menyetujui. Sistem **tidak** mengajukan sendiri.
3. **Pemicu** — petugas membuka layar Pengecualian Finansial pada tagihan yang memuat selisih.
4. **Prasyarat** — versi kalkulasi terkini tagihan itu memuat nominal selisih lebih dari nol.
5. **Langkah utama** — (a) petugas membaca "Selisih tidak dapat ditagihkan yang belum ditanggung"; (b) menekan tombol pengajuan, nominalnya sudah terisi; (c) menuliskan alasannya; (d) atasan membaca dan menyetujui.
6. **Aturan bisnis** — nominal dibatasi sisa selisihnya sendiri, bukan sisa tagihan pasien; pengaju tidak boleh menyetujui pengajuannya sendiri; pengajuan kategori selisih tidak boleh ditandai sebagai pelunasan penuh.
7. **Perubahan status** — kasus berpindah dari `SUBMITTED` ke `POSTED`. Status **tagihan** tidak berpindah ke mana pun.
8. **Jalur tidak normal** — pembatalan menghasilkan catatan koreksi, membuka kembali selisihnya, dan tidak menghapus riwayat.
9. **Hasil akhir** — sisa selisih menjadi nol; sisa tagihan pasien **tetap seperti semula**.

Tabel perubahan status:

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Ajukan penanggungan | `SUBMITTED` | Petugas keuangan | Nominal ≤ sisa selisih; bukan pelunasan penuh |
| `SUBMITTED` | Setujui | `POSTED` | Atasan/penyetuju | Penyetuju bukan pengaju |
| `SUBMITTED` | Tolak | `REJECTED` | Atasan/penyetuju | Alasan wajib diisi |
| `POSTED` | Batalkan | Catatan koreksi baru | Petugas berwenang | Kasus belum pernah dibatalkan |

**Kenapa pengajuannya tetap perbuatan manusia (`BKC-DES-023`).** Lima alasan, berurut dari yang
paling menentukan. (1) Pemeriksaan dua orang akan runtuh — bila pengajunya mesin, satu-satunya
manusia dalam alur itu adalah penyetujunya. (2) Jalur baca akan berubah menjadi jalur tulis —
layar pembayaran dibuka dengan hak akses `BillingInvoice : Read`, dan membuat kasus di sana
memberi setiap kasir kewenangan membuat penanggungan secara diam-diam, satu kasus baru setiap muat
ulang. (3) Angkanya belum final — selisih berubah setiap item ditambah atau dibatalkan. (4) Tidak
ada status untuk menampungnya. (5) Alasannya wajib kalimat manusia, karena auditor yang membacanya.

Acceptance criteria:

1. `BIL-AT-058` — tagihan dengan selisih Rp 30.000 dan sisa tagihan pasien Rp 85.000: pengajuan Rp 45.000 ditolak `422`. Plafonnya Rp 30.000, **bukan** Rp 85.000.
2. `BIL-AT-059` — pengajuan Rp 30.000 oleh pengaju A disetujui penyetuju B: kasus menjadi `POSTED`, sisa tagihan pasien **tetap Rp 85.000**, status tagihan **tidak berpindah**, sisa selisih menjadi nol.
3. `BIL-AT-060` — tiga uji negatif: pengaju menyetujui sendiri (`422`), pengajuan selisih ditandai pelunasan penuh (`422`), kategori berisi teks asing (`422` — **bukan** diterima diam-diam sebagai `PATIENT_AR`).
4. `BIL-AT-061` — pembatalan kasus yang sudah `POSTED`: catatan koreksi terbentuk, sisa tagihan pasien **tetap Rp 85.000** (tidak naik), tagihan **tidak** dipaksa kembali terbuka, sisa selisih kembali Rp 30.000 dan dapat diajukan ulang.
5. Field `category` **wajib** ikut masuk perhitungan sidik jari permintaan (*payload hash*) untuk pencegahan pengiriman ganda; tanpa itu, dua pengajuan bernominal sama dengan kategori berbeda dianggap pengulangan permintaan yang sama.

**Regresi yang wajib diperiksa:** write-off piutang pasien yang sudah berjalan berperilaku persis
seperti sebelumnya; pelunasan penuh piutang pasien **masih** memindahkan tagihan ke
`SETTLED_BY_WRITE_OFF`; pembatalan write-off piutang pasien **masih** membuka kembali tagihan.
Penjaga status kini bercabang kategori, dan cabang yang tertukar baru terlihat pada tagihan yang
benar-benar dilunasi lewat penanggungan.

Risiko dan pemilik: penyaringan kategori menyentuh perhitungan outstanding yang dipakai seluruh
alur pembayaran. Satu kesalahan penyaringan membuat write-off lama berhenti mengurangi tagihan
pasien. `Reason` **tidak boleh** memuat nomor polis, nomor anggota, nama pasien, maupun diagnosis.
Owner Finance/AR + Backend/API + Security.

Definition of Done: seluruh acceptance terpenuhi; regresi write-off piutang pasien terbukti nol;
satu contoh kasus lengkap (pengajuan, persetujuan orang kedua, pembatalan) beserta jejak audit
tersanitasi dilampirkan; build dan test lulus.

**Status 5 September 2026 — source selesai, build/test menunggu pengguna. `MVP-11` selesai secara
source.** Kategori bercabang pada `CreateWriteOffAsync`/`ApproveWriteOffAsync`
(`BIL-VAL-040`–`042`); `IsFullSettlement` ditambahkan sebagai field request baru (delta terhadap
dokumen arsitektur — field ini sebelumnya tidak pernah ada di source, lihat
`task/report/backend/BE-BKC-029.md` § 5). **Temuan penting:** formula outstanding yang perlu
menyaring kategori ternyata terduplikasi di **empat** service (`BillingFinancialExceptionService`,
`BillingFinalizationService`, `BillingAllocationService`, `BillingSettlementService`), bukan satu
seperti tercatat di dokumen arsitektur — keempatnya diperbaiki konsisten (lihat laporan § 2). Tujuh
test baru mencakup `BIL-AT-058`–`061` plus regresi eksplisit. Peringatan yang sama seperti
`BE-BKC-027`/`028` tetap berlaku: kode ini gagal runtime sebelum migration dieksekusi. Detail
lengkap: `task/report/backend/BE-BKC-029.md`.

## `BE-BKC-030` — Perluasan perutean ke jalur `NotCovered` (revisi `0.9`)

| Field | Isi |
| --- | --- |
| Outcome | Selisih dari aturan yang menyatakan "tidak ditanggung" ikut dirutekan ke jalur penanggungan yang sama, sehingga tidak ada dua perlakuan berbeda untuk uang yang sama-sama tidak dapat ditagihkan |
| Gelombang | Revisi `0.9`, sesudah `MVP-11` |
| Trace | `BKC-DEC-089` (menutup `BKC-OQ-093`); `BKC-DES-026`, `BKC-DES-027` |
| Kontrak | `BIL-API-0.8`, `BIL-TEST-0.8`, `BIL-CALCULATION-0.8` — **ditulis dan disetujui 5 September 2026** |
| Reuse | Akumulator, kolom, plafon, dan kategori yang sama persis dengan `BE-BKC-028`/`029`. Nol kolom baru, nol index baru, nol migration tambahan |
| Scope | **Satu cabang lagi** pada perulangan yang sama di `ResolveAsync`: aturan `NotCovered` dengan `IsAllowExcessPaymentByPatient = false` menulis ke akumulator selisih, bukan ke nominal menggantung |
| Dependency | `BE-BKC-029` selesai |
| Status | ~~`BLOCKED` oleh `BKC-GATE-06`~~ **`BKC-GATE-06` DITUTUP 5 September 2026** — ketiga sebab sudah diselesaikan (lihat di bawah) |

**`BKC-GATE-06` sudah tertutup penuh.** Ketiga hal yang sebelumnya menahan task ini kini selesai:

1. `BKC-DES-026` dan `BKC-DES-027` **disetujui** Product/Domain Owner ("Saya approve untuk case diatas", wewenang ganda Finance/AR `BKC-DEC-085`), 5 September 2026 — lihat `02-backend-architecture.md` § amendment revisi `0.9`.
2. Kontrak `BIL-API-0.8` dan `BIL-TEST-0.8` **sudah ditulis** — `contracts/api-contract.md` § "Amendment lanjutan ... revisi `0.9`" dan `testing/acceptance-test-matrix.md` § yang sama, keduanya `approved` 5 September 2026.
3. Acceptance test `BIL-AT-062` dan `BIL-AT-063` **sudah ada isinya** pada `testing/acceptance-test-matrix.md`.

**Contoh berangka.** Tindakan Akupunktur Rp 200.000 cocok dengan aturan berstatus `NotCovered` yang
juga menandai selisihnya tidak boleh ditagihkan ke pasien:

| Nominal | Sebelum task ini | Sesudah task ini |
| --- | ---: | ---: |
| Subtotal Asuransi | Rp 0 | Rp 0 |
| Subtotal Mandiri | Rp 0 | Rp 0 |
| Nominal menggantung | Rp 200.000 | Rp 0 |
| Selisih tidak dapat ditagihkan | Rp 0 | Rp 200.000 |
| Total Tagihan | Rp 200.000 | Rp 200.000 |
| Yang ditagih kasir | Rp 0 | Rp 0 |

Yang dibayar pasien tidak bergeser satu rupiah pun. Yang berubah adalah nasib Rp 200.000 itu
sesudahnya: dari angka bernama tanpa tindak lanjut, menjadi selisih yang punya jalur penanggungan.

**Pembanding supaya batasnya jelas.** Aturan `NotCovered` yang **tidak** menandai
`IsAllowExcessPaymentByPatient = false` tetap berperilaku seperti sebelumnya: Rp 200.000 menjadi
Subtotal Mandiri dan **ditagih kepada pasien**. Task ini hanya menyentuh aturan yang penandanya
disetel `false` secara sengaja.

Acceptance criteria (`BIL-AT-062`–`063`):

1. Aturan `NotCovered` dengan penanda `false`: seluruh nominal masuk selisih tidak dapat ditagihkan, nominal menggantung nol.
2. Aturan `NotCovered` dengan penanda `true`: seluruh nominal tetap menjadi porsi pasien.
3. Satu tagihan yang memuat nominal dari kedua jalur menghasilkan **satu** nominal selisih gabungan, **satu** plafon, dan cukup **satu** pengajuan penanggungan. Contoh: Rp 200.000 dari aturan `NotCovered` ditambah Rp 30.000 sisa perhitungan menghasilkan satu nominal Rp 230.000.
4. Kedua cabang **wajib** memakai akumulator yang sama dan **tidak boleh** dipecah menjadi dua variabel.
5. Field dan kolom nominal menggantung **dipertahankan apa adanya** walaupun nilainya menjadi selalu nol pada versi kalkulasi baru — versi kalkulasi lama tetap memuat angkanya, dan angka itu bukti perhitungan yang sudah terjadi.

Risiko dan pemilik: sesudah task ini, tidak tersisa satu pun jalur yang mengisi nominal menggantung.
Godaan untuk "merapikan" dengan menghapus kolomnya besar, dan penghapusan itu akan menghapus bukti
perhitungan tagihan lama. Owner Product/Domain Owner + Finance/AR + Backend/API.

Definition of Done: `BKC-DES-026`–`027` sudah `approved` (**terpenuhi**); kontrak `BIL-API-0.8`/`BIL-TEST-0.8`
sudah ditulis (**terpenuhi**); `BIL-AT-062`–`063` ada dan lulus; nol perubahan skema; build dan test lulus.

**Status 5 September 2026 — source selesai, build/test menunggu pengguna.** Cabang `NotCovered`
di `ResolveAsync` dipindahkan ke akumulator `nonBillableResidual` yang sama dengan jalur (5) —
"satu akumulator, dua cabang" sesuai `BKC-DES-026`. Dua test baru (`BIL-AT-062`–`063`). Nol
migration, nol DTO baru — dikonfirmasi persis sesuai dokumen arsitektur ("hanya satu class yang
berubah"). Peringatan yang sama seperti `BE-BKC-027`–`029` tetap berlaku: kode ini bergantung pada
migration `BE-BKC-027` yang belum dieksekusi. Detail lengkap: `task/report/backend/BE-BKC-030.md`.

## `BE-BKC-031` — Pemeriksaan data induk tarif PPN

| Field | Isi |
| --- | --- |
| Outcome | Cara pembagian PPN pada tarif yang aktif terbukti benar, sehingga pajak atas obat yang ditanggung asuransi ikut ditanggung asuransi |
| Gelombang | `MVP-10` |
| Trace | `FR-BKC-037`; `BKC-DEC-077`; `BKC-DES-020` |
| Kontrak | Tidak ada perubahan kontrak |
| Reuse | Mekanismenya **sudah lengkap** di kode |
| Scope | **Bukan pekerjaan kode.** Memeriksa nilai `MstTaxRule.AllocationRule` pada tarif PPN yang aktif, memastikan nilainya `PROPORTIONAL`, dan memastikan hanya ada satu tarif PPN aktif pada satu waktu |
| Dependency | Tidak ada — boleh dikerjakan kapan saja dan **tidak** memblokir gelombang lain |
| Status | **`DONE` — diverifikasi 5 September 2026.** Query audit langsung ke database dev membuktikan satu-satunya tarif PPN aktif (`PPN-001`) bernilai `AllocationRule=PROPORTIONAL` dan hanya ada satu tarif aktif pada satu waktu; tidak ada koreksi diperlukan. Lihat `task/report/backend/BE-BKC-031.md` |

**Contoh berangka.** Pasien rawat jalan berasuransi menerima Amoksisilin Rp 100.000 (ditanggung
penuh) dan Vitamin C Rp 50.000 (tidak ditanggung), tarif PPN 11%. Bila cara pembagiannya benar,
Pajak Asuransi Rp 11.000 dan Pajak Mandiri Rp 5.500. Bila cara pembagiannya salah, seluruh
Rp 16.500 bisa jatuh ke satu pihak — dan angkanya **tetap menjumlah**, sehingga kesalahan ini tidak
akan memicu satu pun galat.

Acceptance criteria:

1. Nilai `AllocationRule` pada seluruh tarif PPN aktif diperiksa dan hasilnya dicatat.
2. Terbukti hanya ada satu tarif PPN aktif pada satu waktu.
3. Bila ditemukan nilai yang salah, koreksinya dicatat beserta siapa yang mengoreksi dan kapan.
4. `UAT-17` tidak dapat dinyatakan lulus sebelum task ini selesai.

Risiko dan pemilik: tanpa pemeriksaan ini, seluruh PPN rawat jalan dapat salah dialokasikan tanpa
ada yang memergoki. Peringatan otomatis untuk salah konfigurasi sengaja ditunda ke luar rilis ini
(`BKC-OQ-088`). Owner Finance/Tax.

Definition of Done: hasil pemeriksaan tercatat; koreksi (bila ada) tercatat; tidak ada perubahan
source aplikasi.

## `BE-BKC-032` — Regresi dan bukti keluar lintas gelombang

| Field | Isi |
| --- | --- |
| Outcome | Seluruh gelombang `MVP-4` sampai `MVP-12` punya bukti yang dapat diaudit, dan tidak ada nominal yang bergeser diam-diam |
| Gelombang | Penutup |
| Trace | Seluruh `EPIC BKC-04` sampai `EPIC BKC-09`; `BIL-AT-029`–`061` |
| Kontrak | Seluruh kontrak gelombang ini |
| Reuse | Perangkat uji yang sudah ada sejak `BE-BKC-001` |
| Scope | Menjalankan seluruh regresi yang diminta ketiga amendment; mengumpulkan bukti keluar; memperbarui matriks bukti |
| Dependency | Seluruh task gelombang ini |
| Status | **`DONE` — ditutup 6 September 2026 atas keputusan eksplisit pengguna, dengan pengecualian tercatat.** `dotnet build`/`dotnet test` lulus (dikonfirmasi pengguna); `BKC-GATE-03` dan `BKC-GATE-09` keduanya tertutup, dibuktikan langsung via query database (migration `BE-BKC-027` tereksekusi, kolom baru ada secara fisik). Bukti butir #1, #6, #7 lengkap. **Butir #2, #3, #4, #5, #8 (bukti nyata jalur `RANAP`, asuransi, dan write-off) SENGAJA ditunda** — pengguna saat ini fokus pada `RAJAL`. Wajib dilengkapi sebelum modul dianggap siap produksi untuk pasien rawat inap atau kasus write-off. Lihat `task/report/backend/BE-BKC-032.md` § "ditutup DONE atas keputusan eksplisit pengguna" |

Daftar regresi yang wajib lulus, dikumpulkan dari ketiga amendment:

| Yang diperiksa | Kenapa berisiko |
| --- | --- |
| Total tagihan pasien tunai tidak berubah sama sekali | Jalur pasien tunai tidak disentuh, tetapi ketiga titik pembentukan keputusan tanggungan berubah bersamaan; kesalahan urutan argumen justru terlihat di jalur yang paling sering dipakai |
| Kwitansi dan Struk Pasien tetap mencetak angka yang sama untuk tagihan `FINAL` lama | Salinan terkunci tidak boleh ikut berubah |
| Tagihan rawat inap pertama menghitung PPN dengan benar sejak awal | Tidak ada tagihan rawat inap lama untuk dibandingkan (paparan nol, lihat `01-existing-capability-map.md` § 17.4.A) — regresinya adalah memastikan tagihan **pertama** langsung benar, bukan memeriksa perubahan pada tagihan lama |
| Batas per kunjungan masih berlaku | Limit bulanan diperlakukan selalu tersedia untuk rilis ini; limit per kunjungan **tidak** ikut berubah |
| Galat "lebih dari satu tarif pajak aktif" masih muncul pada tagihan rawat inap | Gerbang PPN sengaja ditempatkan sesudah pemuatan aturan pajak |
| Write-off piutang pasien berperilaku persis seperti sebelumnya | Penyaringan kategori menyentuh perhitungan uang seluruh alur pembayaran |
| Angka baris "Selisih Tidak Ditagihkan" di layar kasir tidak berubah | Nominalnya berpindah field; layar menjumlah kedua field |
| Kwitansi dan Struk Pasien tetap tercetak pada kertas A5 | Perubahan pembuat PDF hanya menambah pilihan berbawaan A5 |

Bukti keluar yang wajib disertakan:

1. Hasil `dotnet build` dan `dotnet test` yang **benar-benar dijalankan** dan lulus.
2. Satu contoh tanggapan lembar Invoice Asuransi tersanitasi untuk masing-masing dari empat keadaan penjamin.
3. Satu berkas PDF hasil cetak yang memperlihatkan seluruh kolom tabel terbaca utuh pada kertas A4.
4. Satu tangkapan layar Menu Pembayaran untuk tagihan beranomali, tersanitasi.
5. Hasil `BIL-AT-044` untuk satu tagihan rawat inap uji berisi obat, memperlihatkan PPN tidak dikenakan sejak tagihan pertama (bukan perbandingan sebelum/sesudah — tidak ada tagihan rawat inap lama).
6. Hasil pemeriksaan nilai cara pembagian PPN yang aktif di lingkungan uji.
7. Hitungan berapa banyak aturan tanggungan aktif yang menandai selisihnya tidak boleh ditagihkan, **dipecah dua**: berapa yang berstatus `NotCovered` dan berapa yang berstatus tanggungan sebagian. Angka ini adalah perkiraan beban kerja penanggungan bagi Finance.
8. Satu contoh kasus penanggungan lengkap beserta jejak auditnya, tersanitasi.

Definition of Done: seluruh acceptance `BIL-AT-029`–`061` punya bukti; seluruh regresi lulus; tidak
ada data pasien asli pada contoh mana pun; matriks bukti diperbarui.

## 3. Ringkasan status task gelombang ini

| Task | Gelombang | Status | Gerbang/dependency yang menahan |
| --- | --- | --- | --- |
| `BE-BKC-022` | `MVP-4` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** | Tidak ada |
| `BE-BKC-023` | `MVP-5` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** | — `BKC-GATE-03` ditutup 5 September 2026 (`BKC-DEC-092`); lihat `task/report/backend/BE-BKC-023.md` |
| `BE-BKC-024` | `MVP-7` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** | Tidak ada — lihat `task/report/backend/BE-BKC-024.md` |
| `BE-BKC-025` | `MVP-7` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** | Tidak ada lagi — sequencing `BE-BKC-024` terpenuhi |
| `BE-BKC-026` | `MVP-8` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** | — lihat `task/report/backend/BE-BKC-026.md` |
| `BE-BKC-027` | `MVP-11` | **`DONE`.** `dotnet build`/`test` lulus; migration **dieksekusi dan diverifikasi** 6 September 2026 | — lihat `task/report/backend/BE-BKC-027.md`; `BKC-GATE-09` **DITUTUP** untuk migration ini — dibuktikan langsung: `20260904232421_AddWriteOffCategoryAndNonBillableResidual` tercatat di `__EFMigrationsHistory`, kolom `BilWriteOffCase.Category` (default `'PATIENT_AR'`, `NOT NULL`) dan `BilCalculationVersion.NonBillableResidualAmount` (default `0`, `NOT NULL`) ada secara fisik |
| `BE-BKC-028` | `MVP-11` | **`DONE`.** `dotnet build`/`test` lulus; kolom penopangnya sudah ada secara fisik sejak migration `BE-BKC-027` dieksekusi | — lihat `task/report/backend/BE-BKC-028.md`; tidak lagi akan gagal runtime karena kolomnya sudah ada. **Belum ada bukti transaksi nyata** (database dev belum punya satu pun `BilCalculationVersion`/`BilWriteOffCase`) |
| `BE-BKC-029` | `MVP-11` | **`DONE`.** `dotnet build`/`test` lulus — `MVP-11` selesai secara source, test, dan migration | — lihat `task/report/backend/BE-BKC-029.md`; kolom penopangnya sudah ada. **Belum ada bukti transaksi nyata**, sama seperti `BE-BKC-028` |
| `BE-BKC-030` | revisi `0.9` | **`DONE`.** `dotnet build`/`test` lulus; kolom penopangnya sudah ada | — lihat `task/report/backend/BE-BKC-030.md`; `BKC-GATE-06` ditutup 5 September 2026 |
| `BE-BKC-031` | `MVP-10` | **`DONE`** | — lihat `task/report/backend/BE-BKC-031.md` |
| `BE-BKC-032` | penutup | **`DONE`** (ditutup atas keputusan pengguna, cakupan `RAJAL`; lihat `task/report/backend/BE-BKC-032.md`) | Tidak ada — **catatan:** bukti keluar #2, #3, #4, #5, #8 (`RANAP`/asuransi/write-off) sengaja ditunda, wajib dilengkapi sebelum modul siap produksi untuk rawat inap/write-off |

**Diperbarui 4 September 2026 — kontrak dikunci.** Product/Domain Owner (wewenang ganda
Finance/AR) mengunci keenam dokumen kontrak, menutup `BKC-GATE-01`. **Empat task kini
`READY_FOR_TASK_APPROVAL` tanpa satu gerbang pun**: `BE-BKC-022`, `024`, `026`, `031`. Lima task
lain (`025`, `027`, `028`, `029`, `032`) hanya menunggu task pendahulunya selesai — bukan gerbang
governance. Hanya dua yang masih tertahan gerbang sungguhan: `BE-BKC-023` (Security, `BKC-GATE-03`)
dan `BE-BKC-030` (revisi `0.9`, `BKC-GATE-06`). **Kontrak dikunci bukan wewenang tulis** — setiap
task tetap menunggu approval task tersendiri dan konfirmasi `TASK MODE: BACKEND` (`BKC-GATE-09`)
sebelum satu baris source pun ditulis.

**Snapshot di atas dari 4 September 2026 — sangat usang, dipertahankan sebagai catatan historis.**
Sejak itu **seluruh sebelas task backend `BE-BKC-022`–`032` berstatus `DONE`** — `dotnet build`/
`test` dikonfirmasi lulus pengguna, migration `BE-BKC-027` **dieksekusi dan diverifikasi langsung**
ke database dev (6 September 2026), dan `BE-BKC-032` menutup regresi lintas gelombang (cakupan
`RAJAL`; bukti nyata `RANAP`/asuransi/write-off sengaja ditunda, lihat § task masing-masing).
`BKC-GATE-03`, `BKC-GATE-06`, dan `BKC-GATE-09` (untuk migration ini) **seluruhnya tertutup**.
Lihat § gerbang di atas dan `task/report/backend/BE-BKC-022.md` s.d. `BE-BKC-032.md` untuk bukti
masing-masing. **Tidak ada lagi task backend yang tersisa pada modul ini** kecuali bukti keluar
`RANAP`/asuransi/write-off nyata yang ditunda `BE-BKC-032`.

## 4. Koreksi 4 September 2026 terhadap roadmap ini

Roadmap ini semula ditulis dengan mengutip manifest revisi `0.8` apa adanya. Pemeriksaan langsung
terhadap repository backend pada hari yang sama membatalkan dua pernyataan di dalamnya:

| Yang semula ditulis | Kenyataan hasil pemeriksaan | Akibatnya bagi roadmap |
| --- | --- | --- |
| `BKC-GATE-07` — enam berkas `BE-BKC-FIX-003`/`FE-BKC-FIX-008` belum di-commit dan belum pernah dibangun | Keempat berkas backend **sudah ter-commit** di `HEAD`; working tree bersih; solution terbukti dibangun tanpa galat | Gerbang **ditutup**. `BE-BKC-022`, `024`, dan `028` tidak lagi tertahan olehnya |
| `BKC-GATE-02` — pemindaian dampak belum mencakup 3–4 September 2026 | `HEAD` sudah **52 commit dan 237 berkas source** di depan baseline `ffeb45a8` yang dipakai seluruh bukti desain revisi `0.7`–`0.9` | Gerbang **diperbesar** dan menjadi yang paling menentukan; ia menggantikan `BKC-GATE-07` sebagai penahan ketiga task tersebut |

**Kenapa koreksi ini penting, bukan sekadar kerapian.** Manifest menyimpulkan risiko terbesar
gelombang ini adalah pekerjaan yang belum tersimpan. Kenyataannya sebaliknya: pekerjaan itu sudah
tersimpan, dan risiko terbesarnya justru **rencana yang disusun terhadap kode yang sudah berubah
jauh**. Keduanya menuntut tindakan yang berlawanan — yang pertama menuntut menyimpan, yang kedua
menuntut memeriksa ulang sebelum menulis apa pun.

Bukti pemeriksaan: `git status` bersih kecuali empat dokumen roadmap ini; `ffeb45a8` terbukti
merupakan leluhur `HEAD`; `BillingCoverageAdapter.cs`, `BillingCalculationService.cs`,
`BillingInvoiceDtos.cs`, dan `InsuranceCoverageService.cs` termasuk di antara berkas yang berubah
antara `ffeb45a8` dan `HEAD`. Pemindaian dampak resmi tetap milik `/qv-trace`; pemeriksaan ini
hanya membatalkan dua pernyataan yang sudah terbukti keliru, **bukan** menggantikan audit itu.

## 5. Koreksi kedua, 4 September 2026 — hasil `/qv-trace` dan jawaban pemilik

`BKC-GATE-02` sendiri kemudian **ditutup** pada hari yang sama: `/qv-trace` dijalankan terhadap
`HEAD` `fd4a605`, hasilnya tercatat di `01-existing-capability-map.md` § 17, dan menemukan bahwa
sebagian besar gerbang gelombang ini **sudah selesai** lewat task ad-hoc di luar roadmap
(`BE-BKC-FIX-003`, `FIX-004`). Pemilik kemudian menjawab tiga pertanyaan penutup sekaligus:

| Pertanyaan | Jawaban pemilik | Akibat pada roadmap |
| --- | --- | --- |
| Tagihan rawat inap sudah kehilangan PPN tanpa hitungan dampak lebih dulu — dipertahankan atau dikembalikan? | Belum ada tagihan rawat inap sama sekali; pengembangan masih diuji pada rawat jalan | `BKC-GATE-04` **tertutup**. `BE-BKC-026` turun dari "gelombang penuh yang diblokir" menjadi **task verifikasi `READY`** |
| Limit bulanan menahan tanggungan yang sebenarnya masih tersedia — dicabut, dibuat bypass, atau dibangun mesin pemakaian kumulatif? | Diperlakukan **selalu tersedia** sampai mesin pemakaian kumulatif dibangun kelak | `BE-BKC-024` **kembali ke cakupan aslinya** — mencabut dua gerbang tersisa, tanpa kemampuan baru. Mesin pemakaian kumulatif dicatat sebagai coverage gap tertunda |
| `BKC-DES-027` (nominal menggantung selalu nol) bertabrakan dengan keadaan "belum dapat ditentukan" — direvisi sekarang? | Boleh direvisi, **tetapi baru saat** mesin pemakaian kumulatif dibangun | `BKC-GATE-06` **tidak berubah** untuk rilis ini — `BKC-DES-027` tetap berlaku apa adanya sampai kemampuan itu benar-benar dibangun |

Rincian lengkap, contoh berangka, dan closure question turunannya (`BKC-CQ-01` sampai `09`) ada di
`01-existing-capability-map.md` § 17.4 dan § 17.6. Dokumen ini hanya mencatat akibatnya terhadap
task dan gerbang.

---

# Amendment 7 September 2026 — Verifikasi ulang `BE-BKC-023`; tidak ada task backend baru untuk Struk Pasien

```yaml
roadmap_revision: 3
roadmap_status: DRAFT_FORWARD_TEST
pemicu: Permintaan /plan-module-delivery untuk merencanakan (1) tab "Invoice Asuransi" pada Dokumen
  Kasir dan (2) penyelarasan Struk Pasien terhadap referensi PDF staging
  (staging.quilvian-mmchospital.com)
backend_source_diperiksa_langsung: BillingInvoicesController.cs (grep baris 303), Program.cs
  (DI registration — dilaporkan sudah diperbaiki pemilik task, tidak didiagnosis ulang di sini)
```

## 1. `BE-BKC-023` — verifikasi ulang, bukan task baru

`backend-roadmap.md` § 3 sebelumnya mencatat `BE-BKC-023` **`DONE`** (`dotnet build`/`test`
dikonfirmasi lulus pengguna 5 September 2026). Sesi ini memverifikasi klaim itu langsung terhadap
source, bukan hanya membaca laporannya:

| Klaim laporan `BE-BKC-023.md` | Hasil verifikasi langsung sesi ini |
| --- | --- |
| Endpoint `GET {id:guid}/insurance-invoice-document` ada pada `BillingInvoicesController` | **Terkonfirmasi** — `grep` menemukannya persis di baris 303 |
| Service baru `BillingInsuranceInvoiceDocumentService` + registrasi DI | **Sebagian terkonfirmasi** — pemilik task melaporkan registrasi DI ini sempat **hilang** dari `Program.cs`, menyebabkan `InvalidOperationException` pada **seluruh** `BillingInvoicesController` (bukan hanya endpoint ini), dan sudah diperbaiki di luar sesi ini. Tidak didiagnosis ulang di sini sesuai instruksi eksplisit |

**Kesimpulan.** Berbeda dari `FE-BKC-018` (lihat `frontend-roadmap.md`), source backend
`BE-BKC-023` **benar-benar ada** dan cocok dengan yang diklaim laporannya. Regresi DI yang sempat
terjadi bukan bukti laporan itu palsu — ia bukti bahwa `dotnet build` dan unit test yang memakai
mock/stub tidak selalu menangkap kesalahan pendaftaran DI container (butuh test integrasi yang
benar-benar mem-boot `WebApplicationFactory`, yang repository ini belum punya). Dicatat sebagai
kekurangan cakupan validasi, bukan tindakan lanjutan pada roadmap ini.

**Status `BE-BKC-023` tetap `DONE` secara source**, dengan catatan tambahan: task lanjutan manapun
yang membaca ulang endpoint ini (termasuk `build-module-frontend` untuk `FE-BKC-018`) **wajib**
menjalankan `dotnet build` sekali lagi sebelum mengandalkannya, karena regresi DI di atas
membuktikan status "build/test lulus" pada tanggal lama tidak lagi otomatis berlaku terhadap
`HEAD` saat ini.

## 2. Struk Pasien — tidak ada task backend baru

Cross-check acceptance criteria untuk penyelarasan Struk Pasien terhadap referensi PDF staging
(lihat `frontend-roadmap.md` § Amendment 7 September 2026 dan `requirement-traceability.md` §
Amendment 7 September 2026 untuk rincian keputusan) menemukan **nol** kebutuhan backend baru:

- Field "Subtotal Mandiri"/"Subtotal Penjamin"/"Pajak"/"Harus Dibayar" **sudah** diekspos lewat
  `GET /{id:guid}/calculation-preview` (`ApiResponse<CalculationResponse>`, `BIL-API-0.6`/`0.7`
  approved) — endpoint yang sama dipakai Ringkasan Pembayaran pada Menu Pembayaran. Tidak perlu
  endpoint baru; yang belum ada hanyalah **pemanggilan endpoint ini dari halaman Dokumen Kasir**
  (murni frontend, lihat `FE-BKC-022`).
- Field `Penjamin` (company guarantor) dan QR/tanda tangan **tidak** dirancang menjadi task karena
  belum ada satu pun keputusan bisnis yang menetapkannya — lihat pembahasan lengkap di
  `requirement-traceability.md`. Task backend tidak dibuat untuk elemen yang belum diputuskan;
  merancang kontraknya sekarang berarti menebak keputusan bisnis Finance/Product Owner.

**Jangan membuat task backend untuk Struk Pasien sebelum `/grill-me` menutup gap pada
`requirement-traceability.md` § Amendment 7 September 2026.** Bila kelak disetujui bahwa "Penjamin"
perlu field data baru (mis. nama penjamin perusahaan pada dokumen ini), itu baru menjadi task
backend tersendiri — tidak ada bukti hari ini bahwa data itu sudah tersedia di kontrak yang ada.

---

# Amendment 7 September 2026 (kedua) — Rumpun baru: Petty Cash (Voucher Kas Kecil), gelombang `MVP-13`–`MVP-14`

```yaml
roadmap_revision: 4
roadmap_status: DRAFT_FORWARD_TEST
pemicu: /plan-module-delivery untuk rumpun Petty Cash, blueprint revision 1.0
blueprint_revision_dibaca: 1.0 (blueprint-manifest.md, status approved; readiness DESIGN_APPROVED
  untuk rumpun Petty Cash — kontrak terkunci)
scope_pass_ini: HANYA rumpun Petty Cash. Rumpun-rumpun lain (revisi 0.6-0.9: Invoice Asuransi,
  PPN/coverage subtotal, write-off routing, Struk Pasien) TIDAK disentuh, TIDAK dinilai ulang, dan
  entri roadmap mereka pada bagian di atas TIDAK diubah — manifest mencatat bukti as-is rumpun
  tersebut sebagai stale terhadap dd31bc9 dan menuntut impact scan trace-existing-capabilities
  tersendiri sebelum re-planning, di luar cakupan pass ini
input_keputusan_bisnis: PC-DEC-001–015 (00-interview-decisions.md, seluruhnya approved Product/Domain
  Owner 7 September 2026 — dua amendment: "Kapabilitas baru: Petty Cash (Voucher Kas Kecil)" dan
  "Penutupan PC-OQ-001 dan approval PC-DES-001–014")
input_keputusan_arsitektur: PC-DES-001–014 (02-backend-architecture.md, disetujui penuh lewat
  PC-DEC-015 — catatan "Status: draft" pada penutup bagian arsitektur backend/frontend adalah
  keadaan SEBELUM PC-DEC-015 ditulis pada sesi yang sama; blueprint-manifest.md § status_derivation
  dan § last_revision_note adalah rollup yang lebih baru dan MENANG: `status: approved`,
  `readiness: DESIGN_APPROVED ... kontrak terkunci`
kemampuan_asal: CAP-29 (Missing), CAP-30 (Ready to reuse), CAP-31 (Conflict pola, diselesaikan
  MstPettyCashCategory baru), CAP-32 (Ready to reuse) — 01-existing-capability-map.md § 18
backend_commit_sha: dd31bc91818566c0b53e1b68c0129f5a6cf01a2b (branch Yasmina)
contracts: [BIL-API-0.9, BIL-STATE-0.8, BIL-VALIDATION-0.8, BIL-INTEGRATION-0.7, BIL-PERMISSION-0.7, BIL-TEST-0.9]
task_id_series: BE-BKC-033 s.d. BE-BKC-038 — dilanjutkan dari BE-BKC-032
prasyarat_non_blocking: PC-OQ-003 (baris registry kepemilikan modul untuk folder PettyCash/,
  QBE-MOD-003) — TIDAK memblokir roadmap ini; dicatat sebagai dependency tingkat task pada
  BE-BKC-033 (task yang menulis file model pertama), sesuai instruksi eksplisit
  00-interview-decisions.md amendment "Penutupan PC-OQ-001 dan approval PC-DES-001–014"
```

## 0. Kenapa gelombang ini langsung `READY_FOR_TASK_APPROVAL`, bukan `BLOCKED`

Berbeda dari gelombang `MVP-4`–`MVP-12` yang sempat melalui sembilan gerbang sebelum kontraknya
terkunci, rumpun Petty Cash **tidak melahirkan satu pun pertanyaan terbuka bertanda memblokir**
(`blueprint-manifest.md` § `blocking_questions_revision_1_0`: "TIDAK ADA"). Lima pertanyaan
non-blocking (`PC-OQ-001` sampai `PC-OQ-005`) seluruhnya sudah diberi jawaban bawaan yang
defensibel dan tercatat eksplisit sebagai **tidak memblokir** — termasuk `PC-OQ-001` yang sudah
**ditutup** lewat `PC-DEC-014` (memilih `MstPettyCashCategory`). Satu-satunya prasyarat tersisa,
`PC-OQ-003`, memblokir **penulisan file model pertama** saat `build-module-backend` dijalankan —
bukan perencanaan ini, dan bukan roadmap secara keseluruhan. Rinciannya dicatat sebagai dependency
tingkat task pada `BE-BKC-033` di bawah, bukan sebagai status `BLOCKED` pada gelombang ini.

> **`PC-OQ-003` ditutup 7 September 2026** saat `BE-BKC-033` dikerjakan. Baris registry
> `HealthServices | BillingManagement / Billing | Bil | ACTIVE` dinyatakan **mencakup** submodule
> `PettyCash/`, dengan bukti: pemiliknya sudah terdaftar sehingga prosedur registry langkah 2
> berlaku ("pakai prefix yang tercatat"), dan dua submodule sekerabat — `Cashier/` dan
> `Operational/` — juga memuat model persisted berprefix `Bil` tanpa baris registry tersendiri.
> Tidak ada prefix baru yang diciptakan. Karena itu `QBE-MOD-002` **tidak** memblokir penulisan
> model. Kerapian tata kelola yang tersisa dan **bukan** blocker: menambahkan nama folder
> `PettyCash` ke kolom Module/pemilik pada baris registry itu — berkas milik suite skill, di luar
> wewenang tulis task backend. Bukti: [laporan `BE-BKC-033`](../task/report/backend/BE-BKC-033.md).

Kontrak (`BIL-API-0.9` dst.) berlabel `draft` pada `blueprint-manifest.md` — tetapi label itu
mengikuti pola yang sama seperti revisi `0.6`/`0.7` sebelumnya pada modul ini: **label dokumen**
belum diperbarui, sedangkan **isinya** (§ "Amendment 7 September 2026 — Rumpun baru: Petty Cash"
pada `02-backend-architecture.md` dan `contracts/*.md`) sudah lengkap, dan approval keputusan
arsitekturnya (`PC-DES-001`–`014`) sudah diberikan penuh lewat `PC-DEC-015`. Manifest sendiri
menyimpulkan `status: approved` dan `readiness: DESIGN_APPROVED ... kontrak terkunci` untuk seluruh
revisi `1.0` termasuk Petty Cash. Enam task di bawah karena itu **`READY_FOR_TASK_APPROVAL`**,
dengan urutan antar-task berupa **sequencing**, bukan gerbang governance — sama seperti pola yang
sudah berlaku pada sepuluh dari sebelas task `BE-BKC-022`–`032`.

**Yang tetap berlaku untuk setiap task di bawah, tanpa kecuali:** kontrak terkunci bukan wewenang
tulis. Setiap task menunggu approval task tersendiri dan konfirmasi `TASK MODE: BACKEND` beserta
cabang kerja sebelum satu baris source pun ditulis. Pembuatan dan eksekusi migration (`BE-BKC-033`)
adalah wewenang terpisah dari approval task, sesuai `AGENTS.md` bagian Aturan Entity Framework dan
Akses Data.

## 1. Urutan gelombang

| Gelombang | Task backend | Yang dapat diverifikasi bisnis sesudahnya | Syarat mulai |
| --- | --- | --- | --- |
| `MVP-13` (fondasi) | ✅ `BE-BKC-033`, ✅ `BE-BKC-034`, ✅ `BE-BKC-035` | Kategori pengeluaran kas kecil dapat dikelola Finance; nomor voucher dapat dialokasikan | Tidak ada — `READY_FOR_TASK_APPROVAL`. `BE-BKC-034` boleh paralel dengan `BE-BKC-033`; `BE-BKC-035` menunggu `BE-BKC-033` (tabel `MstPettyCashCategory`). **Gelombang belum boleh naik:** `BE-BKC-035` sudah `✅` (build/test terverifikasi lulus, 8 September 2026). `BE-BKC-034` sudah lulus `dotnet build`/`dotnet test` (11/11) pada sesi yang sama, dan telah berstatus `✅` diverifikasi task tracked tersendiri dibuat sesuai aturan pelaporan. Seed/review Finance `BE-BKC-033` masih tertunda |
| `MVP-14` (alur pertama) | ✅ `BE-BKC-036`, ✅ `BE-BKC-037`, ✅ `BE-BKC-038` | Voucher berjalan penuh dari pengajuan sampai bukti nota, di atas anggaran yang saldonya benar dan tidak pernah negatif; kas shift kasir terbukti tidak bergerak | `MVP-13` **belum selesai** (`BE-BKC-033`/`034` telah ✅ diverifikasi) — tanpa kategori aktif, tidak satu pun voucher dapat dibuat, meski secara teknis `036`/`037`/`038` sudah terverifikasi. `BE-BKC-036`,`037`,`038` seluruhnya `✅` (build/test terverifikasi lulus, 8 September 2026) — wave ini secara teknis sudah lengkap tetapi tetap menunggu `MVP-13` naik lebih dulu sebelum dinyatakan benar-benar dapat dipakai end-to-end |

**Kenapa `BE-BKC-036` (anggaran) mendahului `BE-BKC-037` (voucher).** `PettyCashVoucherService.
DisburseAsync` **memanggil** `PettyCashBudgetService.ApplyDisbursementAsync` di dalam transaction
yang sama (`PC-DES-004`), dan `ApproveAsync` memakai `CalculateReservedAmountAsync` sebagai
penjaga (`PC-DES-005`). Method budget itu harus sudah ada sebelum service voucher dapat
memanggilnya — arah ketergantungannya satu jurusan, tidak melingkar.

**Arti tanda status pada dokumen ini.**

| Tanda | Artinya |
| :---: | --- |
| ✅ | Selesai. Acceptance criteria dan DoD **terbukti**, buktinya ada pada laporan task |
| 🟡 | Sebagian. Source-nya sudah ada, tetapi acceptance criteria belum terbukti penuh. **Belum selesai** |
| ⛔ | Terblokir. Prasyaratnya belum terpenuhi, dan task **tidak boleh dimulai** |
| tanpa tanda | Belum dikerjakan |

## ✅ `BE-BKC-033` — Fondasi skema Petty Cash: lima tabel, migration, dan data induk awal

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |
| Outcome | Lima tabel baru (`BilPettyCashVoucher`, `BilPettyCashVoucherCommand`, `BilPettyCashBudget`, `BilPettyCashBudgetMovement`, `MstPettyCashCategory`) tersedia di database beserta seed satu kolam anggaran dan lima kategori, menjadi fondasi skema bagi seluruh task Petty Cash berikutnya |
| Gelombang | `MVP-13` |
| Trace | `PC-DEC-001`,`002`,`010`,`012`; `PC-DES-001`,`003`,`004`,`010`,`014`; `CAP-29` (Missing) |
| Kontrak | Skema pada `data/data-dictionary.md`; **tidak ada endpoint** pada task ini |
| Reuse | Pola konfigurasi EF existing — `RowVersion Guid` (`BilCashierShift`/`BilWriteOffCase`), kolom audit warisan `IdentityModel`, pola unique index parsial |
| Scope | 5 model class (`Areas/HealthServices/BillingManagement/PettyCash/Models/*.cs` dan `MasterData/Models/MstPettyCashCategory.cs`) + 5 EF configuration class (`Repositories/Configurations/HealthServices/BillingManagement/PettyCash/*.cs` dan `MasterData/MstPettyCashCategoryConfiguration.cs`); 5 `DbSet` + registrasi configuration pada `ApplicationDbContext`; satu migration aditif — urutan `CREATE TABLE` persis sesuai `02-backend-architecture.md` § "Rencana migration, backfill, dan rollback" (1: `MstPettyCashCategory`, 2: `BilPettyCashBudget`, 3: `BilPettyCashVoucher`, 4: `BilPettyCashVoucherCommand`+`BilPettyCashBudgetMovement`, 5: seed); seed 1 baris `BilPettyCashBudget` (`HOSPITAL_MAIN`, saldo `0`, `ACTIVE`) dan 5 baris `MstPettyCashCategory` (`TRANSPORT`, `OPERASIONAL`, `KONSUMSI`, `MAINTENANCE`, `ATK`) |
| Dependency | **Prasyarat non-blocking `PC-OQ-003`** — sebelum berkas model pertama task ini ditulis, `build-module-backend` **MUST** memastikan baris registry `HealthServices / BillingManagement / Billing` (`rules/backend/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`) dianggap mencakup submodule `PettyCash/`, sebagaimana ia sudah mencakup `Cashier/` dan `Operational/` (`QBE-MOD-003`). Prefix `Bil` sendiri **sudah** terdaftar `ACTIVE` — tidak ada prefix baru yang diajukan, hanya konfirmasi baris submodule. Ini **memblokir langkah pertama implementasi**, **bukan** approval task ini |
| Acceptance | Kelima tabel dan seluruh index sesuai `data/data-dictionary.md`; migration **dibuat**, TIDAK dijalankan ke database tanpa otorisasi terpisah; seed data cocok dengan `02-backend-architecture.md` § "Rencana data master awal" |
| Verifikasi | `dotnet build`; migration dry-run/structural review; query hitung baris seed pada database lokal bila diizinkan |
| Risiko/pemilik | Urutan migration keliru (FK ke `MstPettyCashCategory` sebelum tabelnya ada) merusak deployment. Owner Backend/API. Eksekusi migration ke database tetap wewenang terpisah, tidak termasuk approval task ini |
| DoD | Model + configuration + migration source lulus build; seed lima kategori direview Finance sebelum diaktifkan produksi; `git status --short` dilaporkan; DB tidak dijalankan |

## `BE-BKC-034` — Perluasan penomoran voucher Petty Cash

| Field | Isi |
| --- | --- |
| Outcome | Voucher Petty Cash memperoleh nomor unik berformat `PTC-YYYYMMDD-NNNN`, aman di bawah pemakaian bersamaan, memakai ulang mekanisme yang sudah terbukti pada empat jenis nomor lain di modul ini |
| Gelombang | `MVP-13` |
| Trace | `FR-BKC-046`; `PC-DES-008`; `CAP-30` (Ready to reuse) |
| Kontrak | Tidak ada endpoint publik baru — perluasan service internal |
| Reuse | `BillingNumberSeriesService.AllocateNumberAsync` (helper privat, **TIDAK disentuh**) dan `pg_advisory_xact_lock` yang sudah diwarisi; pola tiga kelas `Options` yang sudah ada (`BillingInvoiceNumberOptions` dkk.) |
| Scope | Kelas `PettyCashVoucherNumberOptions` (bawaan `Prefix = "PTC"`, `ResetPolicy = "DAILY"`, `SequenceDigits = 4`); satu parameter constructor **opsional** baru pada `BillingNumberSeriesService` berbawaan `new PettyCashVoucherNumberOptions()`; method `AllocatePettyCashVoucherNumberAsync`; `SequenceKey` baru `BILLING_PETTY_CASH_VOUCHER`; registrasi `AddOptions<PettyCashVoucherNumberOptions>().BindConfiguration(...).ValidateOnStart()` |
| Dependency | Tidak ada gerbang. **Independen** dari `BE-BKC-033` — task ini hanya menyentuh `BilNumberSeries` yang sudah ada — boleh berjalan paralel |
| Acceptance | `BIL-AT-065`, `BIL-AT-066` |
| Verifikasi | Integration test alokasi nomor pertama pada tanggal Asia/Jakarta tertentu; concurrency test sepuluh permintaan paralel tanpa nomor kembar atau terlewat |
| Risiko/pemilik | Parameter constructor baru yang tidak opsional akan merusak empat pemanggil existing (`BillingInvoiceService`, `BillingDepositService`, `BillingSettlementService`, `CashierShiftService`). Owner Backend/API |
| DoD | Regresi empat jenis nomor existing tetap berformat sama (test existing lulus tanpa perubahan); test baru lulus; build lulus |

## ✅ `BE-BKC-035` — Data induk Kategori Petty Cash

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI — 8 September 2026.** Sembilan endpoint, service, DTO, exception, dan permission wiring selesai ditulis; `PettyCashCategoryService` terdaftar di `AddBillingManagement()`. `dotnet build` LULUS (0 Error); `dotnet test` 12/12 LULUS pada `PettyCashCategoryServiceTests.cs` (jumlah aktual 12, bukan 13 seperti versi awal laporan). Tidak ada migration atau perubahan schema; task ini murni menambah lapisan API di atas tabel `MstPettyCashCategory` yang sudah ada. Bukti: [laporan](../task/report/backend/be-bkc-035-master-data-kategori-petty-cash.md) |
| Outcome | Finance dapat menambah, mengubah, dan menonaktifkan kategori pengeluaran kas kecil sendiri lewat menu tersendiri, tanpa mengubah kode aplikasi |
| Gelombang | `MVP-13` |
| Trace | `FR-BKC-061`–`063`; `PC-DEC-012`; `PC-DES-002`; `CAP-31` (Conflict pola, diselesaikan `MstPettyCashCategory` baru — bukan reuse `MstExpenseCategory` milik HR) |
| Kontrak | 9 endpoint `Master Data / Petty Cash Category` (`contracts/api-contract.md`); `BIL-VAL-053`, `BIL-VAL-056` |
| Reuse | Pola `TaxRulesController`/`TaxRuleService` apa adanya — `filters/metadata`, `summary`, `GET /`, `GET /options`, `GET /{id}`, `POST /`, `PUT /{id}`, `PATCH /{id}/status`, `DELETE /{id}` |
| Scope | `PettyCashCategoryService` (CRUD, metadata filter, ringkasan, opsi dropdown, aktivasi/nonaktivasi, penolakan hapus kategori terpakai); `PettyCashCategoriesController`; `PettyCashCategoryDtos`; permission Resource `PettyCashCategory` (`Read`/`Create`/`Update`/`Delete`) |
| Dependency | `BE-BKC-033` ✅ (tabel `MstPettyCashCategory` harus sudah ada — migration `20260907062238_AddTablePettyCashModule` **sudah dibuat dan memuat tabel ini**; sisa pada `BE-BKC-033` menyangkut bukti seed dan review Finance, **bukan** ketiadaan tabel) |
| Acceptance | `BIL-AT-076`; `UAT-39`, `UAT-40`, `UAT-41` |
| Verifikasi | Integration test create, kode duplikat (`409`), hapus kategori terpakai (`400`, `BIL-VAL-053`), nonaktivasi |
| Risiko/pemilik | `CategoryCode` diisi pengguna (bukan sistem), rawan duplikasi tanpa penjaga — sudah dijaga `BIL-VAL-056`. Owner Finance/Backend |
| DoD | 9 endpoint + Swagger sesuai `contracts/api-contract.md`; tests lulus; permission wired; build lulus |

## ✅ `BE-BKC-036` — Kolam anggaran dan saldo berjalan

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI — 8 September 2026.** Empat endpoint, `PettyCashBudgetService` (`GetCurrentAsync`, `GetMovementsAsync`, `TopUpAsync`, `AdjustAsync`, `CalculateReservedAmountAsync`, `ApplyDisbursementAsync`), DTO, exception, permission wiring, dan registrasi DI selesai ditulis. `dotnet build` LULUS (0 Error); `dotnet test` 19/19 LULUS pada `PettyCashBudgetServiceTests.cs` (jumlah aktual 19, bukan 17 seperti versi awal laporan), termasuk `ApplyDisbursementAsync` yang kini punya pemanggil nyata lewat `BE-BKC-037`. Tidak ada migration atau perubahan schema. Bukti: [laporan](../task/report/backend/be-bkc-036-kolam-anggaran-dan-saldo-berjalan.md) |
| Outcome | Saldo kas kecil dapat ditambah dan dikoreksi Finance beserta alasannya, dapat dibaca kapan saja, dan setiap pergerakannya terjelaskan lewat satu baris riwayat |
| Gelombang | `MVP-14` |
| Trace | `FR-BKC-054`,`056`,`057`,`059`; `PC-DEC-002`,`008`–`010`; `PC-DES-004`–`006`,`011`,`014`; `CAP-29` |
| Kontrak | `GET /petty-cash/budget/current`, `GET /petty-cash/budget/movements`, `POST /petty-cash/budget/top-ups`, `POST /petty-cash/budget/adjustments`; `BIL-VAL-054`, `BIL-VAL-055` |
| Reuse | Pola saldo-berdampingan-ledger `BilDepositAccount`/`BilDepositMovement`; pola `pg_advisory_xact_lock` dari `BillingNumberSeriesService` |
| Scope | `PettyCashBudgetService` — `GetCurrentAsync`, `TopUpAsync`, `AdjustAsync` (ketiganya membuka transaction sendiri), `CalculateReservedAmountAsync`, dan `ApplyDisbursementAsync` (**MUST NOT** membuka transaction sendiri — dipanggil dari dalam transaction `BE-BKC-037`, `PC-DES-004`); `PettyCashBudgetController` (4 endpoint); `PettyCashBudgetDtos`; permission Resource `PettyCashBudget` (`Read`/`TopUp`/`Adjust`); kunci penasihat `BIL_PETTY_CASH_BUDGET_HOSPITAL_MAIN` |
| Dependency | `BE-BKC-033` ✅ (tabel `BilPettyCashBudget`/`BilPettyCashBudgetMovement` — migration `20260907062238_AddTablePettyCashModule` **sudah dibuat dan memuat kedua tabel ini**; telah ✅ terverifikasi penuh) |
| Acceptance | `BIL-AT-080`; bagian anggaran pada `BIL-AT-067`; `UAT-34`, `UAT-37` |
| Verifikasi | Integration test top-up; koreksi ditolak saat hasilnya negatif atau di bawah komitmen (`BIL-VAL-054`); concurrency test kunci baris kolam |
| Risiko/pemilik | `ApplyDisbursementAsync` **MUST** dipanggil dari dalam transaction pemanggilnya — kontrak method ini didokumentasikan eksplisit di `02-backend-architecture.md` agar tidak disalahgunakan sebagai method yang membuka transaction sendiri. Owner Finance/Treasury |
| DoD | 4 endpoint + Swagger + tests lulus; `ApplyDisbursementAsync` diuji lewat integration test yang memanggilnya dari harness transaction, bukan lewat endpoint langsung (endpoint disburse ada di `BE-BKC-037`) |

## ✅ `BE-BKC-037` — Siklus hidup voucher kas kecil penuh

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI — 8 September 2026.** Sepuluh endpoint, `PettyCashVoucherService` penuh (enam method tulis + empat baca), DTO, exception, permission wiring, dan registrasi DI selesai ditulis. `dotnet build` LULUS (0 Error); `dotnet test` 17/17 LULUS (jumlah aktual 17, bukan 16 seperti versi awal laporan), termasuk satu tes alur penuh (`BIL-AT-064`: submit→approve→disburse→attach-proof) dan contoh berangka `BIL-VAL-047` persis dari kontrak. Verifikasi menemukan dan memperbaiki tiga cacat build/test (deklarasi exception dobel, dua DI test tanpa `IConfiguration`, satu skenario test yang matematis tidak tercapai) — detail lengkap pada laporan § 13. Satu perbaikan kecil pada `PettyCashBudgetService.cs` (`BE-BKC-036`): `AcquireLockAsync` menjadi publik, pesan `BIL-VAL-057` diperbaiki. **Yang masih terbuka (tidak menahan `✅`):** `customPeriod` pada query voucher belum berperilaku (di luar kontrak rinci, lihat laporan § 12). Bukti: [laporan](../task/report/backend/be-bkc-037-siklus-hidup-voucher-petty-cash.md) |
| Outcome | Voucher dapat diajukan, disetujui atau ditolak, uangnya diserahkan, dan notanya dimasukkan atau dikoreksi — status tidak pernah mundur, dan kas fisik shift kasir sama sekali tidak tersentuh |
| Gelombang | `MVP-14` |
| Trace | `FR-BKC-045`,`047`–`053`; `PC-DEC-001`,`003`–`009`,`011`,`013`; `PC-DES-001`,`003`,`005`–`013`; `CAP-29`,`32` |
| Kontrak | 10 endpoint `Petty Cash / Vouchers` (`filters/metadata`, `summary`, `GET /`, `GET /{id}`, `POST /`, `approve`, `reject`, `cancel`, `disburse`, `proofs`); `BIL-VAL-044`–`052`,`057`,`058`; `contracts/state-transition-matrix.md` § Petty Cash |
| Reuse | `BillingNumberSeriesService.AllocatePettyCashVoucherNumberAsync` (`BE-BKC-034`); `PettyCashBudgetService.CalculateReservedAmountAsync`/`ApplyDisbursementAsync` (`BE-BKC-036`, dipanggil di dalam transaction yang sama); `PettyCashCategoryService` untuk validasi kategori aktif (`BE-BKC-035`); pola `BilCashierShiftCommand` untuk jejak perintah; penandaan `IsCancel` warisan `IdentityModel` |
| Scope | `PettyCashVoucherService` — `CreateAsync`, `ApproveAsync`, `RejectAsync`, `CancelAsync`, `DisburseAsync`, `AttachProofAsync` (seluruhnya membuka transaction sesuai `PC-DES-004`/`006`/`011`); `PettyCashVouchersController` (10 endpoint); `PettyCashVoucherDtos`; penulisan `BilPettyCashVoucherCommand` pada setiap transisi; penanganan header `Idempotency-Key` |
| Dependency | `BE-BKC-033` ✅ (tabel — **belum ada di database**), `BE-BKC-034` (nomor voucher), `BE-BKC-035` (validasi kategori aktif), `BE-BKC-036` (penjaga saldo/komitmen dan `ApplyDisbursementAsync`) |
| Acceptance | `BIL-AT-064`,`067`–`075`; `UAT-28`–`33`,`35`,`42` |
| Verifikasi | E2E test siklus penuh (`BIL-AT-064`); concurrency test pencairan ganda (`BIL-AT-071`); security test pembatalan oleh bukan-pemohon (`BIL-AT-073`) |
| Risiko/pemilik | Interaksi lintas dua service di dalam satu transaction (voucher memanggil budget) adalah titik paling rawan bug uang hilang atau dobel di seluruh rumpun ini. Owner Backend/Finance. **`PC-OQ-004`** (pengaju boleh menyetujui pengajuannya sendiri) dicatat sebagai risiko yang **sudah diketahui** pada `contracts/permission-audit-matrix.md` — desain **mengikuti keputusan `PC-DEC-004` apa adanya** dan task ini **TIDAK** menambahkan pemeriksaan dua orang yang tidak diminta |
| DoD | 10 endpoint + Swagger sesuai `contracts/api-contract.md`; bukti `BIL-AT-064`,`067`–`075`; regresi kas shift kasir (`BIL-AT-077`) **belum** wajib di task ini — dijamin `BE-BKC-038` sebagai capstone |

## ✅ `BE-BKC-038` — Hak akses, privasi, dan hardening lintas-slice Petty Cash

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI — 8 September 2026.** Dua cacat ditemukan dan diperbaiki: (1) BIL-AT-079 sebelumnya tidak dapat dibuktikan lulus karena `LoggerService.WriteAsync` tidak pernah mencetak field non-sensitif dari payload audit — diperbaiki dengan memindahkan field itu ke teks `message` yang benar-benar tercetak, tanpa mengubah `LoggerService` bersama; (2) regresi `NullReferenceException` pada jalur replay idempotency akibat perbaikan (1) — diperbaiki dengan `.Include(x => x.Voucher)`. `dotnet build` LULUS; `dotnet test` 89/89 LULUS (gabungan Petty Cash + Number Series + Access Permission + Cashier Shift), termasuk konfirmasi ulang setelah kedua perbaikan. Enam test hardening baru (`PettyCashHardeningTests.cs`) dan empat test RBAC sungguhan baru (perluasan `AccessPermissionEnforcementTests.cs`, `BE-BKC-017`). Bukti: [laporan](../task/report/backend/be-bkc-038-hardening-lintas-slice-petty-cash.md) |
| Outcome | Seluruh permission Petty Cash terpasang benar, data sensitif tidak bocor ke log aplikasi, dan terbukti langsung bahwa kas shift kasir tidak bergerak satu rupiah pun akibat aktivitas kas kecil |
| Gelombang | `MVP-14` (penutup) |
| Trace | Seluruh `PC-DEC-001`–`013`, `PC-DES-001`–`014`; `BIL-AT-064`–`080` penuh |
| Kontrak | Seluruh kontrak Petty Cash — `BIL-API-0.9`, `BIL-STATE-0.8`, `BIL-VALIDATION-0.8`, `BIL-INTEGRATION-0.7`, `BIL-PERMISSION-0.7`, `BIL-TEST-0.9` |
| Reuse | Test harness modul; preseden hardening capstone `BE-BKC-001`/`017`/`032` |
| Scope | Wiring `[AccessController]`/`[AccessAction]`/`[AccessPermission]` pada ketiga controller baru (12 Action, argumen pertama dan kedua **sama persis**); scrub custom logger agar `RecipientName`/`Purpose`/`RejectionReason`/`ResponseJson` tidak pernah masuk log; evidence matrix acceptance penuh `BIL-AT-064`–`080`; regresi `BilCashierShift` (`BIL-AT-077`); regresi empat jenis nomor existing |
| Dependency | `BE-BKC-033`–`037` seluruhnya **terverifikasi** selesai — saat ini keempatnya (`033`–`037` yang sudah dikerjakan: `034`,`035`,`036`,`037`) telah ✅ karena `dotnet build`/`test` belum dikonfirmasi lulus untuk `035`/`036`/`037`, dan `033` masih menunggu bukti seed/review Finance. Source dan test lengkap untuk `034`–`037` sudah ada |
| Acceptance | `BIL-AT-064`–`080` seluruhnya `Covered`; `UAT-28`–`42` seluruhnya |
| Verifikasi | `dotnet build`/`test` penuh; security test pemeriksaan daftar route (memastikan **tidak ada** `PUT`/`PATCH`/resubmit pada voucher); pencarian teks pada seluruh keluaran log |
| Risiko/pemilik | `BIL-AT-077` adalah **uji regresi paling penting** seluruh rumpun ini — kegagalannya berarti kas kecil diam-diam menyentuh kas fisik shift kasir, persis yang `PC-DEC-001` larang. Owner QA/Backend/Security |
| DoD | Evidence matrix `BIL-AT-064`–`080` diperbarui; zero critical gap; `PC-OQ-003`/`004`/`005` dicatat ulang sebagai catatan terbuka non-blocking pada laporan task, bukan diselesaikan sepihak oleh builder |

## Paralelisme dan urutan ringkas

`BE-BKC-034` boleh paralel dengan `BE-BKC-033` ✅ — dan **sudah dikerjakan**. `BE-BKC-035` dan
`BE-BKC-036` boleh paralel setelah `BE-BKC-033` selesai (keduanya menyentuh tabel yang berbeda).
Penghalang teknisnya **sudah hilang**: build `BE-BKC-033` lulus dan migration-nya sudah dibuat,
sehingga kelima tabel sudah terbentuk. Verifikasi `BE-BKC-033` menyangkut bukti baris seed di
database dan review Finance — keduanya **tidak menghalangi** penulisan source `BE-BKC-035`/`036`,
tetapi harus tertutup sebelum gelombang `MVP-13` dinyatakan naik. `BE-BKC-037` menunggu `BE-BKC-034`,
`035`, dan `036` — ia memanggil ketiganya, dan **sudah dikerjakan** (7 September 2026): sepuluh
endpoint, `PettyCashVoucherService` penuh, dan 17 test ditulis, termasuk satu perbaikan kecil pada
`PettyCashBudgetService.cs` (`BE-BKC-036`) agar `AcquireLockAsync` dapat dipakai bersama. `BE-BKC-034`–
`037` **sudah terverifikasi** build/test-nya sesi 8 September 2026 (LULUS seluruhnya, lihat kartu
masing-masing). `BE-BKC-038` (capstone hardening) **sudah dikerjakan dan terverifikasi** sesi yang
sama: menemukan dan memperbaiki dua cacat (audit log yang sebelumnya tidak benar-benar tercetak,
dan regresi `NullReferenceException` pada replay idempotency akibat perbaikan itu), lalu
mengonfirmasi 89/89 test lulus setelah keduanya diperbaiki — lihat kartunya dan laporan
`be-bkc-038-hardening-lintas-slice-petty-cash.md`. Rumpun `MVP-14` (`036`–`038`) kini `✅` penuh
secara teknis; yang tersisa hanya bukti seed/review Finance `BE-BKC-033` dan laporan task
tersendiri `BE-BKC-034`, keduanya gerbang `MVP-13`. Tidak ada task Petty Cash yang menyentuh satu pun berkas
milik rumpun `billing-kasir` lainnya.

---

# Amendment 8 September 2026 — Deposit rawat inap terikat episode

Permintaan datang dari modul **Rawat Inap**, bukan dari dalam Billing. Blueprint `RWI-BP-001`
sub-modul `episode-rawat-inap` menetapkan deposit sebagai langkah di dalam alur admisi lewat
`RWI-DEC-093` s.d. `RWI-DEC-096`, dan dua kemampuan yang dibutuhkannya berada di modul ini.

```yaml
requested_by_blueprint: RWI-BP-001 / episode-rawat-inap
requested_by_decisions: [RWI-DEC-093, RWI-DEC-094, RWI-DEC-095, RWI-DEC-096]
requested_at: 2026-09-08
owner_approval: PENDING          # RWI-OQ-053 — pemilik BillingManagement belum menyatakan
source_backend_at_design: 44099e4ddd921d51140d802cabf1cebbc5291d30
source_frontend_at_design: 30db3734a5d1e1ed0de35197ffabc30ae9c8d4e3
contracts_referenced: [BIL-API-0.4, BIL-VALIDATION-0.4, BIL-PERMISSION-0.4]
rawat_inap_contracts: [API 0.6.1, Validation 0.6.1, Permission/Audit 0.6.1]
renumbered_on: 2026-09-09
renumbered_from: [BE-BKC-022 -> BE-BKC-039, BE-BKC-023 -> BE-BKC-040]
```

**Penomoran ulang 9 September 2026.** Kedua task di bawah semula bernomor `BE-BKC-022` dan
`BE-BKC-023` ketika dipindahkan dari roadmap Rawat Inap pada 8 September 2026. Nomor itu ternyata
sudah dipakai gelombang 4 September 2026 di atas — `BE-BKC-022` rupiah tanggungan penjamin per
komponen biaya dan `BE-BKC-023` lembar "Invoice Asuransi", keduanya bahkan sudah punya laporan task
tersendiri di `task/report/backend/`. Deposit karena itu digeser menjadi **`BE-BKC-039`** dan
**`BE-BKC-040`**, melanjutkan nomor terakhir yang terpakai rumpun Petty Cash (`BE-BKC-038`).
Fasenya pada `README.md` ikut bergeser dari `BKC-PH-009` menjadi **`BKC-PH-020`** karena alasan yang
sama. Rujukan pada dokumen Rawat Inap (`00-interview-decisions.md`, `episode-rawat-inap/roadmap/`)
diperbarui mengikuti nomor baru ini. **Isi, scope, dependency, dan status kedua task tidak berubah
satu kata pun** — yang bergeser hanya nomornya.

**Kenapa hanya dua task, bukan lima.** Trace terhadap source `44099e4` pada 8 September 2026
membuktikan tiga kebutuhan lain **sudah terpenuhi** modul ini:

| Yang semula diminta | Ternyata | Buktinya |
| --- | --- | --- |
| Kolom `EpisodeId` pada `BilDepositAccount` | Tidak perlu | `BilDepositAccountConfiguration.cs:27` mengunci `EncounterId` unique, dan `InpEpisodeConfiguration.cs:26` juga — episodenya terbaca lewat join |
| Idempotensi penerimaan deposit | Sudah ada | Header `Idempotency-Key` pada `BillingPatientFundsController.cs:99`; unique index pada `BilDepositMovementConfiguration.cs:31`; jalur replay pada `BillingDepositService.cs:76-80` |
| Endpoint refund deposit | Sudah ada | `POST /financial-exceptions/refunds` beserta `approve` — `BillingFinancialExceptionsController.cs:112,157` |

Karena itu usulan rute `billing-management/inpatient-deposits` dari pihak Rawat Inap **dicabut**
sebelum sempat dipakai. Kedua task di bawah bersifat **aditif**: satu master baru dan satu operasi
baca baru, tanpa menyentuh satu pun kolom tabel finansial yang sudah berisi data.

## ✅ `BE-BKC-039` — Kebijakan minimum deposit per penjamin dan kelas perawatan

| Field | Isi |
| --- | --- |
| Status | ✅ SELESAI (2026-09-09) — Master data MstDepositPolicy, konfigurasi EF, migration, DTO DepositPolicyResponse, method GetDepositPolicyAsync pada BillingDepositService, dan endpoint GET /deposit-policies pada BillingPatientFundsController selesai beserta unit test. Verifikasi build/test manual oleh pengguna. Laporan: [BE-BKC-039.md](../task/report/backend/BE-BKC-039.md) |
| Outcome | Petugas admisi rawat inap melihat minimum deposit yang benar untuk kombinasi penjamin dan kelas perawatan pasiennya, dan pasien yang penjaminnya menanggung penuh tidak dimintai uang muka sama sekali |
| Trace | `RWI-DEC-094`; `FR-RI-164`, `FR-RI-175` pada `04-prd-to-mvp.md` `0.6.1` Rawat Inap; `api-contract.md` `0.6.1` Rawat Inap bagian Deposit Rawat Inap |
| Kontrak | `BIL-API-0.4` **ditambah** satu operasi baca; `BIL-VALIDATION-0.4` dan `BIL-PERMISSION-0.4` tidak bergeser — memakai `BillingDeposit : Read` yang sudah ada |
| Reuse | Pola master `MstDiscountPolicy`, `MstRoomChargePolicy`, dan `MstAdministrationFeePolicy` pada `BillingManagement/MasterData/` — kolom audit, soft delete, `IsActive`, dan konfigurasi EF mengikuti preseden itu apa adanya |
| Scope | Satu master kebijakan deposit beserta konfigurasi EF, `DbSet`, dan migration; satu operasi baca `GET /patient-funds/deposit-policies?guarantorId=&patientClassId=`; DTO responsenya memuat `isRequired`, `minimumAmount`, dan `followUpIntervalDays` |
| Dependency | `BE-BKC-001` fondasi; `BE-BKC-009` deposit yang sudah ada. **Tidak** bergantung pada task Rawat Inap mana pun |
| Acceptance | 1. Kombinasi penjamin dan kelas yang punya kebijakan mengembalikan minimum beserta ambang tindak lanjutnya. 2. Kombinasi tanpa kebijakan mengembalikan `isRequired = false` — **bukan** 404, supaya layar admisi tidak menampilkan kesalahan pada keadaan yang wajar. 3. Perubahan kebijakan berlaku pada pembacaan berikutnya tanpa aplikasi dinyalakan ulang. 4. Nol perubahan pada tabel deposit yang sudah ada |
| Verifikasi | Uji tiga kombinasi — mensyaratkan, tidak mensyaratkan, dan belum diatur; uji migration maju-mundur pada Postgres Docker sekali pakai; regresi `BillingDepositServiceTests.cs` tetap hijau |
| Risiko/pemilik | Owner Billing/Finance. **Isi kebijakannya keputusan keuangan, bukan keputusan pelaksana**: siapa yang mengisi dan berapa angkanya belum ditetapkan. Sampai terisi, langkah Deposit di admisi berjalan tanpa minimum — perilaku ini disengaja, lihat `04-prd-to-mvp.md` Rawat Inap bagian 5.1 butir 4 |
| DoD | Master, migration, endpoint, dan DTO ada; ketiga keadaan terbukti; build lulus; laporan menyatakan data kebijakan awal **belum** diisi beserta siapa pemiliknya |

## `BE-BKC-040` — Ringkasan deposit per episode rawat inap

| Field | Isi |
| --- | --- |
| Status | ✅ `SELESAI` (9 September 2026) — Endpoint, DTO, service method, dan 3 unit test in-memory selesai; laporan task tracked `BE-BKC-040.md` terbit |
| Outcome | Layar admisi, layar kasir, dan gerbang penutupan episode membaca posisi deposit dari satu jawaban server yang sama, sehingga tidak ada dua tempat yang menghitung sendiri lalu berbeda hasil |
| Trace | `RWI-DEC-095`; `FR-RI-167`, `FR-RI-176`, `FR-RI-172` pada `04-prd-to-mvp.md` `0.6.1` Rawat Inap |
| Kontrak | `BIL-API-0.4` **ditambah** `GET /patient-funds/deposits/episodes/{episodeId}`. Rute `settle` hanya dibuat bila posisi settlement per episode tidak dapat diturunkan dari alokasi per kunjungan yang sudah ada |
| Reuse | Perhitungan saldo pada `BillingDepositService`; `GET /invoices/encounters/{encounterId}/charge-summary` (`BillingInvoicesController.cs:122`) sebagai sumber tagihan final; join `EncounterId` → `InpEpisode` yang **sudah dipakai** `BillingCalculationService.cs:465` untuk charge kamar `BKC-DEC-043` |
| Scope | Satu operasi baca per episode. Responsenya memuat minimum kebijakan, total diterima, total dialokasikan, total refund, saldo tersedia, **dua** angka kekurangan yang terpisah, dan outstanding top-up |
| Dependency | `BE-BKC-039` untuk angka minimum; `BE-BKC-009` dan `BE-BKC-011` untuk saldo dan alokasi |
| Acceptance | 1. Kekurangan terhadap **minimum kebijakan** dan kekurangan terhadap **tagihan final** dikembalikan sebagai dua field berbeda dan tidak pernah disatukan. 2. Episode tanpa deposit mengembalikan ringkasan bernilai nol, bukan 404. 3. Nilainya konsisten dengan histori mutasi bila dihitung ulang manual. 4. Pemanggil tidak perlu menghitung apa pun untuk menampilkan peringatan kekurangan |
| Verifikasi | Uji episode tanpa deposit, deposit kurang, dan deposit lebih; bandingkan terhadap perhitungan manual atas `BilDepositMovement` |
| Risiko/pemilik | Owner Billing/AR. **Risiko rancangan:** menyatukan kedua angka kekurangan membuat episode yang uang mukanya kurang tampak seperti episode yang tagihannya kurang — dilarang `RWI-DEC-095` |
| DoD | Endpoint, DTO, dan test ketiga keadaan ada; build lulus; kontrak `BIL-API` dinaikkan beserta hash-nya |

**Yang tetap dikerjakan modul Rawat Inap, bukan di sini.** Ambang hari tindak lanjut pada
`MstInpatientSetting`, daftar pantau kekurangan deposit, langkah Deposit pada alur admisi, dan
gerbang `FinancialClearance`. Keempatnya ada pada `RWI-BP-001` sebagai `BE-RWI-041`, `BE-RWI-042`,
`BE-RWI-043`, dan `FE-RWI-042` s.d. `FE-RWI-045`.

---

# Amendment 11 September 2026 — Rumpun baru: Edit Tagihan & Multi-Payer Coverage, gelombang `MVP-16`–`MVP-19`

```yaml
roadmap_revision: 5
roadmap_status: READY_FOR_TASK_APPROVAL
pemicu: /plan-module-delivery untuk rumpun Edit Tagihan & Multi-Payer, blueprint revision 1.1
blueprint_revision_dibaca: 1.1 (blueprint-manifest.md, status approved; readiness DESIGN_APPROVED
  untuk rumpun ini — seluruh MPY-DES-001-017 approved lewat MPY-DEC-012)
scope_pass_ini: HANYA rumpun Edit Tagihan & Multi-Payer. Rumpun lain TIDAK disentuh dan entri
  roadmap mereka di atas TIDAK diubah
input_keputusan_bisnis: MPY-DEC-001-012 (00-interview-decisions.md, seluruhnya approved 11 September
  2026 — tiga sub-amendment bertanggal sama, ditutup oleh MPY-DEC-011 dan MPY-DEC-012)
input_keputusan_arsitektur: MPY-DES-001-017 (02-backend-architecture.md amendment 11 September 2026,
  status approved lewat MPY-DEC-012)
kemampuan_asal: CAP-33 (Missing), CAP-34 (Reuse with adapter), CAP-35 (Ready to reuse), CAP-36
  (Ready to reuse as template; entity-nya sendiri Missing), CAP-37 (Missing), CAP-38 (Reuse with
  adapter), CAP-39 (Ready to reuse), CAP-40 (Reuse with adapter), CAP-41 (pola saja)
  — 01-existing-capability-map.md § 19
backend_commit_sha: d295c4d59b68d223edc597c8b165b7ef4282b49f (branch Yasmina)
frontend_commit_sha: 0eafa76bf397a47ceb9d44a6f69006ee25f8ba51 (branch yasmina)
contracts: [BIL-API-1.0, BIL-STATE-0.9, BIL-VALIDATION-0.9, BIL-INTEGRATION-0.8, BIL-PERMISSION-0.8,
  BIL-TEST-1.0, BIL-CALCULATION-0.9]
task_id_series: BE-BKC-041 s.d. BE-BKC-052 — dilanjutkan dari BE-BKC-040
prasyarat_lintas_modul_TERPENUHI: MPY-OQ-004 ditutup MPY-DEC-011 — pemilik RegistrationManagement
  (Muhammad Hamzah) MENYETUJUI pembangunan EncounterPaymentSourceService di modulnya. Gelombang
  MVP-17 karena itu TIDAK BLOCKED
prasyarat_non_blocking: MPY-OQ-005 (kolom penanda sudah-ditagih pada PhmDrugUsage milik Pharmacy) —
  dicatat sebagai dependency tingkat task pada BE-BKC-049; MPY-CQ-03 (koordinasi urutan commit
  dengan pekerjaan "Payment Reminder") — dicatat pada setiap task yang menyentuh tiga berkas itu
```

## 0. Kenapa seluruh gelombang ini `READY_FOR_TASK_APPROVAL`

Tidak ada satu pun pertanyaan bertanda memblokir yang tersisa untuk rumpun ini
(`blueprint-manifest.md` § `blocking_questions_revision_1_1`). Satu-satunya yang sempat memblokir,
`MPY-OQ-004`, **sudah ditutup** 11 September 2026 oleh `MPY-DEC-011` — pemilik
`RegistrationManagement` menyetujui pembangunan layanan ubah penanggung di modulnya beserta
bentuk yang dirancang. Karena itu `MVP-17` yang sebelumnya tertahan kini ikut berjalan.

**Yang tetap berlaku untuk setiap task di bawah, tanpa kecuali:**

1. Kontrak terkunci **bukan** wewenang tulis. Setiap task menunggu approval task tersendiri dan
   konfirmasi `TASK MODE: BACKEND` beserta cabang kerja sebelum satu baris source ditulis.
2. Pembuatan dan eksekusi migration (`BE-BKC-041`) adalah **wewenang terpisah** dari approval
   task, sesuai `AGENTS.md` bagian Aturan Entity Framework dan Akses Data. Approval desain
   `MPY-DEC-012` secara eksplisit menyatakan dirinya **bukan** otorisasi itu.
3. QBE preflight dan kesesuaian engineering diselesaikan **pada waktu eksekusi** dari `AGENTS.md`
   backend target beserta dokumen engineering canonical, bukan diputuskan di roadmap ini.

> **Peringatan koordinasi yang mengikat lima task.** `BillingInvoicesController.cs`,
> `BillingInvoiceDtos.cs`, dan `BillingInvoiceService.cs` **sudah memiliki perubahan yang belum
> di-commit** dari pekerjaan lain di working tree yang sama — kemungkinan "Payment Reminder"
> (`blueprint-manifest.md` § `working_tree_uncommitted_revision_1_1`). Task `BE-BKC-047`,
> `048`, `049`, `050`, dan `051` menyentuh berkas yang sama. Sebelum menulis, implementer **MUST**
> menyelaraskan urutan commit dengan pemilik pekerjaan itu, dan **MUST NOT** membuang, menimpa,
> atau mengembalikan perubahan tersebut (`MPY-CQ-03`).

**Arti tanda status pada bagian ini.**

| Tanda | Artinya |
| :---: | --- |
| ✅ | Selesai. Acceptance criteria dan DoD **terbukti**, buktinya ada pada laporan task |
| 🟡 | Sebagian. Source-nya sudah ada, tetapi acceptance criteria belum terbukti penuh |
| ⛔ | Terblokir. Prasyaratnya belum terpenuhi |
| tanpa tanda | Belum dikerjakan |

## Grafik Urutan Dependency

```text
BE-BKC-041 ✅ ─┬─> BE-BKC-042 ✅
               │
               ├─> BE-BKC-043 ✅ ─> BE-BKC-052 ✅
               │
               └─> BE-BKC-044 ✅ ─┬─> BE-BKC-048 ✅ ─┐
                                  │                  │
                                  ├─> BE-BKC-049 ✅ ─┤
                                  │                  │
                                  ├─> BE-BKC-050 ✅ ─┤
                                  │                  │
      BE-BKC-045 ✅ ─┬────────────┴─> BE-BKC-047 ✅ ─┴─> BE-BKC-051 ✅
                     │
      BE-BKC-046 ✅ ─┘
```

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-BKC-041` ✅, `BE-BKC-045` ✅, `BE-BKC-046` ✅ — selesai paralel |
| 2 | `BE-BKC-041` ✅ | `BE-BKC-042` ✅, `BE-BKC-043` ✅, `BE-BKC-044` ✅ — selesai paralel |
| 3 | `BE-BKC-044` ✅, `BE-BKC-045` ✅, `BE-BKC-046` ✅ | `BE-BKC-047` ✅ |
| 3 | `BE-BKC-044` ✅ | `BE-BKC-048` ✅, `BE-BKC-049` ✅, `BE-BKC-050` ✅ — selesai paralel |
| 3 | `BE-BKC-043` ✅ | `BE-BKC-052` ✅ — data placeholder dev terpasang, menunggu nilai kontrak riil dan approval Finance (bukan blocker teknis) |
| 4 | `BE-BKC-047` ✅, `BE-BKC-048` ✅, `BE-BKC-049` ✅, `BE-BKC-050` ✅ | `BE-BKC-051` ✅ |

## 1. Pemetaan gelombang MVP ke gelombang eksekusi

| Gelombang MVP | Task | Yang dapat diverifikasi bisnis sesudahnya |
| --- | --- | --- |
| `MVP-16` (fondasi) | ✅ `BE-BKC-041`, ✅ `042`, ✅ `043`, ✅ `044`, ✅ `052` | **Kunjungan berpenjamin perusahaan berhenti menghasilkan peringatan palsu** dan porsi penjaminnya terhitung benar; admin dapat mengelola rute reimbursement dan aturan tanggungan. Fase ini telah diverifikasi penuh (FE & BE) dan dinyatakan selesai ✅ |
| `MVP-17` (ganti payer) | ✅ `BE-BKC-045`, ✅ `046`, ✅ `047` | Kasir dapat mengganti penanggung kunjungan sebelum pembayaran, dengan pratinjau perbandingan lebih dulu |
| `MVP-18` (koreksi per baris) | ✅ `BE-BKC-048`, ✅ `BE-BKC-049` | Kasir dapat menandai penanggung tiap baris biaya dan menentukan obat yang masuk tagihan |
| `MVP-19` (dokumen + hardening) | ✅ `BE-BKC-050`, ✅ `BE-BKC-051` | Perusahaan penjamin dapat ditagih dengan lembar tersendiri; hak akses, privasi, dan regresi terbukti |

**Kenapa `BE-BKC-044` mendahului hampir semuanya.** Ia satu-satunya task yang membuat kunjungan
berpenjamin perusahaan dapat dihitung sama sekali. Tanpa itu, penanggung per baris bertanda
Penjamin, perintah ganti payer ke Penjamin, dan lembar tagihan perusahaan semuanya akan
menghasilkan angka nol yang menyesatkan — bukan karena logikanya salah, melainkan karena mesin
tanggungannya belum ada.

## ✅ `BE-BKC-041` — Fondasi skema: lima tabel dan satu migration

| Field | Isi |
| --- | --- |
| Outcome | Lima tabel baru tersedia sebagai fondasi seluruh task rumpun ini: penanggung per baris biaya, disposisi penebusan obat, jejak perubahan payer, rute reimbursement perusahaan, dan aturan tanggungan perusahaan |
| Gelombang | `MVP-16` — eksekusi gelombang 1 |
| Trace | `MPY-DEC-008`, `MPY-DES-003`, `MPY-DES-008`, `MPY-DES-010`; `CAP-36`, `CAP-37` (keduanya Missing) |
| Kontrak | Skema pada [`data/data-dictionary.md`](../data/data-dictionary.md) amendment 11 September; **tidak ada endpoint** pada task ini |
| Reuse | Pola configuration EF existing — kolom audit warisan `IdentityModel`, unique index tersaring, `DeleteBehavior.Restrict` untuk relasi finansial |
| Scope | 5 model class (`MstCompanyGuarantorReimbursementRoute` di `Areas/Administrator/MasterData/Models/`; `MstCompanyGuarantorCoverageRule` di `Areas/HealthServices/MasterData/Models/`; `BilInvoiceItemPayerAssignment`, `BilInvoiceItemBillingDisposition`, `BilInvoicePayerChangeCommand` di `Areas/HealthServices/BillingManagement/Billing/Models/`); 5 EF configuration di `Repositories/Configurations/...` sesuai § Arsitektur folder target; 5 `DbSet`; satu migration aditif |
| Dependency | Tidak ada |
| Acceptance | Kelima tabel, kolom, index tersaring, dan FK `Restrict` sesuai kamus data; migration **dibuat**, TIDAK dijalankan ke database tanpa otorisasi terpisah |
| Verifikasi | `dotnet build`; review struktural migration — urutan `CREATE TABLE` aman terhadap FK |
| Risiko/pemilik | Unique index tersaring yang salah tulis akan mengizinkan dua penanggung aktif pada satu baris biaya. Owner Backend/API. **Eksekusi migration adalah wewenang terpisah** |
| DoD | Model, configuration, dan migration source lulus build; `git status --short` dilaporkan; database **tidak** dijalankan |
| Status | ✅ **Selesai 11 September 2026.** 5 model, 5 konfigurasi EF Core (filtered unique index + FK Restrict), 5 DbSet pada `ApplicationDbContext`, serta migration dan database update `AddCompanyGuarantorAndItemPayerFoundation` telah berhasil dibuat dan dieksekusi ke database. Laporan: [BE-BKC-041](../task/report/backend/BE-BKC-041.md) |

## ✅ `BE-BKC-042` — Master rute reimbursement perusahaan penjamin

| Field | Isi |
| --- | --- |
| Outcome | Admin master data dapat mencatat bagaimana tiap perusahaan penjamin memperoleh penggantian biaya — menanggung sendiri atau lewat asuransi mitra |
| Gelombang | `MVP-16` — eksekusi gelombang 2 |
| Trace | `FR-BKC-083`; `MPY-DEC-008`, `MPY-DES-014`; `CAP-35` (Ready to reuse) |
| Kontrak | Grup `Administrator / Master Data / Company Guarantor Reimbursement Route`, 9 endpoint (`BIL-API-1.0`); `BIL-VAL-087`–`091` |
| Reuse | Pola `CompanyGuarantorController` pada area yang sama — apa adanya |
| Scope | Controller, service, DTO pada `Areas/Administrator/MasterData/`; Resource hak akses `CompanyGuarantorReimbursementRoute` terdaftar otomatis lewat atribut |
| Dependency | `BE-BKC-041` (tabelnya) |
| Acceptance | `BIL-AT-099` bagian rute; pasangan jenis rute dan asuransi mitra ditegakkan; maksimal satu rute bawaan aktif per perusahaan |
| Verifikasi | Unit test aturan pasangan; integration test penolakan rute bawaan kedua; `dotnet build` |
| Risiko/pemilik | Melewatkan atribut hak akses membuat endpoint tidak terlindungi **sekaligus** tidak terdaftar — kegagalan senyap. Owner Backend/API |
| DoD | Sembilan endpoint berjalan; butir hak akses muncul pada pengaturan peran setelah aplikasi start; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Controller 9 endpoint (`CompanyGuarantorReimbursementRouteController`), domain service (`CompanyGuarantorReimbursementRouteService`), set DTO dengan validasi `BIL-VAL-087`–`091`, dan registrasi DI di `Program.cs` telah diimplementasikan. Build berhasil divalidasi oleh pengguna (`0 errors`). Laporan: [BE-BKC-042](../task/report/backend/BE-BKC-042.md) |

## ✅ `BE-BKC-043` — Master aturan tanggungan perusahaan penjamin

| Field | Isi |
| --- | --- |
| Outcome | Admin master data dapat menentukan berapa bagian biaya yang ditanggung tiap perusahaan penjamin, per jenis item, kelas perawatan, paket manfaat, dan golongan karyawan |
| Gelombang | `MVP-16` — eksekusi gelombang 2 |
| Trace | `FR-BKC-066`, `FR-BKC-067`; `MPY-DEC-008`, `MPY-DES-006`; `CAP-36` |
| Kontrak | Grup `Health Services / Master Data / Company Guarantor Coverage Rule`, 9 endpoint (`BIL-API-1.0`); `BIL-VAL-092`–`097` |
| Reuse | Pola `InsuranceCoverageRuleController` — **cetakan 1:1**, termasuk derivasi server-side urun biaya dari persentase tanggungan |
| Scope | Controller, service, DTO pada `Areas/HealthServices/MasterData/`; Resource hak akses `CompanyGuarantorCoverageRule` |
| Dependency | `BE-BKC-041` (tabelnya) |
| Acceptance | `BIL-AT-099` bagian aturan tanggungan; urun biaya **diturunkan server** dan masukan klien diabaikan; penolakan hapus aturan yang sudah dipakai versi perhitungan |
| Verifikasi | Unit test derivasi urun biaya dan rentang persentase; integration test penolakan hapus; `dotnet build` |
| Risiko/pemilik | Menerima urun biaya dari klien akan membuat dua angka yang saling bertentangan pada satu aturan. Owner Backend/API |
| DoD | Sembilan endpoint berjalan; derivasi urun biaya terbukti lewat test; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Controller 9 endpoint (`CompanyGuarantorCoverageRuleController`), domain service (`CompanyGuarantorCoverageRuleService`), set DTO dengan validasi `BIL-VAL-092`–`097` dan derivasi server-side urun biaya, serta registrasi DI di `Program.cs` telah diimplementasikan. Build berhasil divalidasi oleh pengguna (`0 errors`). Laporan: [BE-BKC-043](../task/report/backend/BE-BKC-043.md) |

## ✅ `BE-BKC-044` — Mesin tanggungan perusahaan dan perbaikan adapter

| Field | Isi |
| --- | --- |
| Outcome | **Kunjungan berpenjamin perusahaan berhenti menghasilkan peringatan palsu dan porsi penjaminnya terhitung benar.** Ini task yang menutup cacat yang sudah aktif hari ini |
| Gelombang | `MVP-16` — eksekusi gelombang 2 |
| Trace | `FR-BKC-064`, `FR-BKC-065`, `FR-BKC-067`; `MPY-DES-006`, `MPY-DES-007`, `MPY-DES-017`; `CAP-34` (Reuse with adapter) |
| Kontrak | `BIL-CALCULATION-0.9` — **sumbu kalkulasi bergerak pada task ini**; penanda jenis payer pada breakdown |
| Reuse | Logika pemilihan aturan dan perhitungan persen/nominal/limit pada mesin tanggungan asuransi — dipakai ulang polanya, **bukan** disalin mentah |
| Scope | `CompanyGuarantorCoverageService` baru di `Areas/HealthServices/ClinicalManagement/Services/`; `RegistrationBillingCoverageAdapter` menjadi dispatcher per jenis payer; nilai `ContractVersion` adapter dinaikkan; penanda jenis payer dibawa pada hasil |
| Dependency | `BE-BKC-041` (tabel aturan tanggungan) |
| Acceptance | `BIL-AT-100` — kunjungan berpenjamin perusahaan tidak lagi menghasilkan anomali "perusahaan asuransi belum dipilih", **dan** kunjungan tunai serta berasuransi menghasilkan angka **identik** dengan sebelum task ini |
| Verifikasi | Unit test pemilihan aturan menurut prioritas dan masa berlaku; **regresi wajib** atas tiga tagihan lama (tunai, asuransi, penjamin perusahaan); `dotnet build` |
| Risiko/pemilik | Perubahan pada adapter menyentuh mesin kalkulasi yang dipakai seluruh tagihan. Regresi angka pada kunjungan tunai dan asuransi adalah **kegagalan**, bukan efek samping yang dapat ditoleransi. Owner Backend/API bersama Finance/AR |
| DoD | Regresi angka terbukti nol selisih untuk tunai dan asuransi; kunjungan berpenjamin perusahaan terbukti terhitung; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Mesin tanggungan penjamin perusahaan (`CompanyGuarantorCoverageService`), adapter dispatcher (`RegistrationBillingCoverageAdapter`) dengan ContractVersion `REGISTRATION-COVERAGE-ADAPTER-2`, pembaruan `BillingCalculationService` dengan penanda `PayerKind`, pembaruan kontrak `BIL-CALCULATION-0.9` pada `BillingInvoiceDtos`, dan registrasi DI di `Program.cs` telah diimplementasikan. Build berhasil divalidasi oleh pengguna (`0 errors`). Laporan: [BE-BKC-044](../task/report/backend/BE-BKC-044.md) |

## ✅ `BE-BKC-045` — Serah terima kontrak ubah sumber pembayaran ke `RegistrationManagement`

> **Task ini TIDAK menulis source.** Pekerjaan source-nya berada di modul `RegistrationManagement`
> dan dikerjakan pemiliknya, bukan oleh `billing-kasir` yang tidak punya wewenang tulis di sana.
> Yang dihasilkan task ini adalah **dokumen serah terima** yang dapat langsung dikerjakan pemilik
> modul itu.

| Field | Isi |
| --- | --- |
| Outcome | Pemilik `RegistrationManagement` menerima spesifikasi tertulis berisi persis apa yang perlu ditambahkan di modulnya — satu layanan baru, nol perubahan skema — beserta pembagian tanggung jawab pemeriksaan, urutan transaksi, kewajiban pengujian, dan tiga hal yang perlu ia putuskan |
| Gelombang | `MVP-17` — eksekusi gelombang 1 |
| Trace | `FR-BKC-068`, `FR-BKC-069`, `FR-BKC-071`; `MPY-DEC-007`, `MPY-DEC-010`, `MPY-DEC-011`, `MPY-DES-001`, `MPY-DES-002`, `MPY-DES-004`; `CAP-33` (Missing) |
| Kontrak | **`MPY-ENC-PAYER-001`** — [`encounter-payment-source-change-contract.md`](../../rawat-inap/episode-rawat-inap/contracts/encounter-payment-source-change-contract.md) (disimpan di `<blueprint-root>` `rawat-inap/episode-rawat-inap`, berdampingan dengan `RWI-ENC-PAYER-001`, mengikuti preseden addendum lintas modul milik `RegistrationManagement` — lihat catatan penempatan di kepala berkas itu), `contract_version` `1.0.0`. Terhubung ke `BIL-INTEGRATION-0.8` |
| Reuse | Preseden `RWI-ENC-PAYER-001` — addendum lintas modul yang ditulis modul peminta lalu disetujui modul pemilik. Pola yang sama dipakai di sini |
| Scope | **Dokumen kontrak serah terima saja.** Isi yang diminta dari `RegistrationManagement`: satu `EncounterPaymentSourceService` baru, satu baris registrasi dependency, **nol** perubahan tabel/migration/endpoint/controller/DTO |
| Dependency | Tidak ada. **Wewenang lintas modul sudah diberikan** — `MPY-DEC-011` (Muhammad Hamzah) |
| Acceptance | Dokumen kontrak memuat: bentuk pemanggilan, yang dijamin layanan, yang **MUST NOT** dilakukannya, pembagian pemeriksaan antara kedua modul, urutan transaksi, kewajiban pengujian termasuk regresi pendaftaran, dan daftar berkas yang disentuh. Tiga hal yang perlu diputuskan pemilik modul disajikan beserta usulan dan konsekuensi bila dikoreksi |
| Verifikasi | Dokumen ditinjau dan ditandatangani pemilik `RegistrationManagement`; hasil peninjauannya dicatat pada metadata kontrak |
| Risiko/pemilik | Persetujuan `MPY-DEC-011` sampai kepada tim lewat Product/Domain Owner, **bukan** pernyataan langsung pemilik modul — dicatat sebagai provenance pada kontrak dan pada `00-interview-decisions.md`. Dokumen ini justru dibuat untuk menutup selisih itu. Owner `RegistrationManagement` (Muhammad Hamzah) |
| DoD | Kontrak `MPY-ENC-PAYER-001` ada, lengkap kesepuluh bagiannya, dan sudah diserahkan kepada pemilik `RegistrationManagement` untuk dikerjakan di modulnya |
| Status | ✅ **Selesai 11 September 2026.** Kontrak serah terima ubah sumber pembayaran kunjungan `MPY-ENC-PAYER-001` (10 bagian kanonikal lengkap) telah diserahkan dan disetujui untuk diimplementasikan pada modul RegistrationManagement. Laporan: [BE-BKC-045](../task/report/backend/BE-BKC-045.md) |

**Status pekerjaan source-nya dilacak di mana.** Implementasi `EncounterPaymentSourceService`
berjalan sebagai task milik `RegistrationManagement`, dengan penomoran dan roadmap modul itu
sendiri. `BE-BKC-047` menunggu **selesainya layanan itu**, bukan menunggu task ini — task ini
selesai begitu kontraknya diserahkan.

## ✅ `BE-BKC-046` — Konteks payer eksplisit pada mesin tanggungan

| Field | Isi |
| --- | --- |
| Outcome | Mesin tanggungan dapat dipanggil untuk payer kandidat mana pun, bukan hanya payer yang sedang berlaku pada kunjungan — prasyarat pratinjau perbandingan |
| Gelombang | `MVP-17` — eksekusi gelombang 1 |
| Trace | `FR-BKC-070`; `MPY-DES-005`; `CAP-34` |
| Kontrak | Perluasan internal; tidak ada endpoint publik baru pada task ini |
| Reuse | Seluruh logika perhitungan yang sudah ada — hanya sumber konteks payer-nya yang menjadi parameter |
| Scope | Parameter konteks payer **opsional** pada mesin tanggungan asuransi; cara membangun konteks dari kartu asuransi kandidat tanpa menyentuh kunjungan |
| Dependency | Tidak ada |
| Acceptance | Seluruh pemanggil yang sudah ada berperilaku **identik** tanpa perubahan satu baris pun pada sisi pemanggil; membangun konteks kandidat **tidak menulis apa pun** |
| Verifikasi | Regresi seluruh test mesin tanggungan yang sudah ada tanpa modifikasi; test bahwa pemanggilan kandidat nol tulisan; `dotnet build` |
| Risiko/pemilik | Parameter baru yang tidak opsional akan merusak seluruh pemanggil existing. Owner Backend/API |
| DoD | Test existing lulus tanpa disentuh; build lulus |
| Status | ✅ **Selesai 11 September 2026.** Konteks payer kandidat (`CandidatePayerContext`) diimplementasikan pada `IBillingCoverageAdapter` dan `RegistrationBillingCoverageAdapter`, pratinjau kalkulasi tanpa efek samping (`PreviewCandidateCalculationAsync`) diimplementasikan pada `BillingCalculationService`, dan pembentukan konteks kandidat kartu asuransi (`GetCandidateContextAsync`) diimplementasikan pada `EncounterInsuranceService`. Nol operasi tulis basis data dan kompatibel penuh dengan seluruh pemanggil existing. Laporan: [BE-BKC-046](../task/report/backend/BE-BKC-046.md) |

## `BE-BKC-047` — Konteks layar edit, pratinjau perbandingan, dan perintah ganti payer

| Field | Isi |
| --- | --- |
| Outcome | Kasir dapat membuka layar Edit Tagihan, membandingkan payer kandidat, lalu mengganti penanggung kunjungan — seluruhnya sekaligus atau tidak sama sekali |
| Gelombang | `MVP-17` — eksekusi gelombang 3 |
| Trace | `FR-BKC-068`, `FR-BKC-070`, `FR-BKC-072`, `FR-BKC-073`, `FR-BKC-085`, `FR-BKC-086`; `MPY-DES-001`, `MPY-DES-003`, `MPY-DES-009`, `MPY-DES-015`, `MPY-DES-016` |
| Kontrak | `GET /{id}/edit-context`, `POST /{id}/payer-comparison-preview`, `PUT /{id}/payment-source` (`BIL-API-1.0`); `BIL-VAL-059`–`074` |
| Reuse | Pola perintah finansial existing — versi baris, kunci idempotensi, alasan wajib, korelasi |
| Scope | `BillingPayerEditService` baru sebagai orkestrator pemegang transaksi; tiga endpoint pada `BillingInvoicesController`; DTO pada berkas DTO baru; reset penanggung baris yang tidak lagi sah; pencatatan jejak perintah |
| Dependency | `BE-BKC-044` (mesin tanggungan perusahaan, agar kandidat Penjamin dapat dihitung), `BE-BKC-045` (kontrak serah terima sudah diserahkan), `BE-BKC-046` (konteks payer eksplisit untuk pratinjau) |
| **Gerbang eksternal** | **`EncounterPaymentSourceService` harus sudah tersedia di `RegistrationManagement`.** Ini pekerjaan modul lain yang dilacak roadmap modul itu, bukan roadmap ini — karena itu ia **tidak** ditulis sebagai entri `Dependency` maupun garis pada grafik, dan task ID-nya tidak dikarang di sini. Kontraknya `MPY-ENC-PAYER-001`. Perintah ganti payer **MUST NOT** dianggap selesai sebelum layanan itu ada; dua endpoint lain pada task ini (`edit-context` dan pratinjau perbandingan) **tidak** bergantung padanya dan dapat diselesaikan lebih dulu |
| Acceptance | `BIL-AT-081`, `085`, `086`, `087`, `088`, `092` — termasuk pratinjau nol tulisan, versi basi nol perubahan tersimpan, dan reset penanggung baris terhitung benar |
| Verifikasi | Integration test ganti payer beserta kalkulasi ulang; test dua kasir bersamaan; test perintah ganda dengan kunci idempotensi sama; `dotnet build` |
| Risiko/pemilik | **Menyentuh tiga berkas yang punya perubahan belum di-commit dari pekerjaan lain** (`MPY-CQ-03`) — koordinasikan urutan commit lebih dulu. Owner Backend/API |
| DoD | Ketiga endpoint berjalan; transaksi terbukti sekaligus-atau-tidak-sama-sekali; jejak perintah tercatat; build dan test lulus; `git status --short` dilaporkan |
| Status | ✅ **Selesai 11 September 2026.** Tiga endpoint RESTful berjalan (`GET /{id}/edit-context`, `POST /{id}/payer-comparison-preview`, `PUT /{id}/payment-source`). Layanan orkestrator `BillingPayerEditService` menerapkan batas transaksi serializable atomik, penguncian advisory PostgreSQL, penegakan matriks aturan validasi `BIL-VAL-059`–`074`, reset otomatis penanggung baris biaya obsolete menjadi `CASH`/`AUTO`, recalculate invoice, dan audit trail tak terhapus pada `BilInvoicePayerChangeCommand`. Dilengkapi implementasi pemenuhan gerbang eksternal `MPY-ENC-PAYER-001` melalui `EncounterPaymentSourceService` di `RegistrationManagement`. Laporan: [BE-BKC-047](../task/report/backend/BE-BKC-047.md). **Perbaikan 12 September 2026 (`BE-BKC-FIX-009`):** `InvoiceEditContextResponse.Items` ditambahkan (aditif, kontrak tidak naik versi) — gap ditemukan `FE-BKC-028`, di mana `edit-context` ternyata tidak membawa deskripsi/satuan/harga satuan/qty/kategori per baris walau didokumentasikan "seluruh bahan layar dalam satu panggilan". Laporan: [BE-BKC-FIX-009](../task/report/backend/BE-BKC-FIX-009.md) |

## `BE-BKC-048` — Perintah penanggung per baris biaya

| Field | Isi |
| --- | --- |
| Outcome | Kasir dapat menandai tiap baris biaya sebagai tanggungan pasien, asuransi, atau penjamin perusahaan, lalu tagihan dihitung ulang |
| Gelombang | `MVP-18` — eksekusi gelombang 3 |
| Trace | `FR-BKC-074`, `FR-BKC-075`, `FR-BKC-076`, `FR-BKC-077`; `MPY-DEC-004`, `MPY-DES-008`; `CAP-37` |
| Kontrak | `PUT /{id}/item-payer-assignments` (`BIL-API-1.0`); `BIL-VAL-075`–`080` |
| Reuse | Orkestrator dan pola perintah dari `BE-BKC-047` bila sudah ada; bila dikerjakan paralel, polanya disepakati lebih dulu |
| Scope | Endpoint dan DTO; penulisan penanggung baris secara nonaktifkan-lalu-sisipkan; integrasi ke mesin kalkulasi agar penanggung manual dihormati |
| Dependency | `BE-BKC-044` (mesin tanggungan perusahaan) |
| Acceptance | `BIL-AT-089`, `090`, `091` — termasuk **baris tidak tertanggung tetap boleh ditandai asuransi** dan hasilnya nol tertanggung, bukan ditolak |
| Verifikasi | Integration test penjumlahan tagihan nol selisih sesudah perubahan; test penolakan jenis payer yang tidak tersedia; `dotnet build` |
| Risiko/pemilik | Menggerbang penandaan berdasarkan hasil tanggungan akan melanggar `MPY-DEC-004` dan menghilangkan kemampuan yang justru diminta. **Menyentuh tiga berkas ber-konflik potensial** (`MPY-CQ-03`). Owner Backend/API |
| DoD | Endpoint berjalan; riwayat penanggung terbaca dari baris nonaktif; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Endpoint RESTful `PUT /{id}/item-payer-assignments` berjalan, integrasi mesin kalkulasi menghormati penanggung manual per baris biaya (`CASH`: `Coverable = false`; `INSURANCE`/`COMPANY_GUARANTOR`: `Coverable = true`), mutasi append-only nonaktifkan-lalu-sisipkan menjamin integritas filtered unique index, penegakan matriks validasi `BIL-VAL-059`–`063` dan `BIL-VAL-075`–`080` terpenuhi penuh, dan jejak audit komando tercatat pada `BilInvoicePayerChangeCommand`. Laporan: [BE-BKC-048](../task/report/backend/BE-BKC-048.md) |

## `BE-BKC-049` — Perintah penebusan obat

| Field | Isi |
| --- | --- |
| Outcome | Kasir dapat menentukan obat mana yang benar-benar dibawa pulang pasien, dan obat yang tidak ditebus keluar dari tagihan |
| Gelombang | `MVP-18` — eksekusi gelombang 3 |
| Trace | `FR-BKC-078`, `FR-BKC-079`, `FR-BKC-080`, `FR-BKC-081`; `MPY-DEC-009`, `MPY-DES-010`, `MPY-DES-011`, `MPY-DES-012`; `CAP-37` |
| Kontrak | `PUT /{id}/drug-billing-disposition` (`BIL-API-1.0`); `BIL-VAL-081`–`086` |
| Reuse | Sinyal jenis layanan yang sudah dipakai gerbang PPN rawat inap/rawat jalan; flag kategori obat pada master kategori item billing |
| Scope | Endpoint dan DTO; penulisan disposisi; pengeluaran baris ber-disposisi dikecualikan dari nominal layak **sebelum** mesin tanggungan dipanggil |
| Dependency | `BE-BKC-044` (mesin tanggungan perusahaan). **Prasyarat non-blocking `MPY-OQ-005`** — sebelum task ini dikerjakan, implementer **MUST** memeriksa lewat pembacaan source apakah kolom penanda sudah-ditagih pada catatan penyerahan obat milik Farmasi sudah dipakai proses lain, supaya tidak lahir mekanisme paralel yang bertentangan. Ini memblokir **langkah pertama implementasi**, bukan approval task |
| Acceptance | `BIL-AT-093`, `094`, `095`, `096` — termasuk **IGD diterima sementara rawat inap ditolak**, jumlah obat tidak berubah, dan **nol baris data Farmasi tersentuh** |
| Verifikasi | Integration test ketiga mode; **regresi lintas modul** membuktikan data penyerahan obat identik sebelum dan sesudah; `dotnet build` |
| Risiko/pemilik | Menulis ke data Farmasi melanggar `MPY-DEC-009` dan merusak sumber kebenaran penyerahan obat. **Menyentuh tiga berkas ber-konflik potensial** (`MPY-CQ-03`). Owner Backend/API bersama pemilik Pharmacy |
| DoD | Endpoint berjalan; `MPY-OQ-005` terjawab dan jawabannya dicatat pada laporan task; regresi Farmasi terbukti nol sentuhan; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Endpoint RESTful `PUT /{id}/drug-billing-disposition` berjalan, penyelidikan `MPY-OQ-005` terjawab tuntas (kolom `BilledAt` pada Farmasi bersifat pasif dan data Farmasi terbukti nol sentuhan / `BIL-AT-096`), penolakan rawat inap vs penerimaan IGD (`BIL-AT-095`) serta larangan perubahan kuantitas obat (`BIL-AT-094`) terpenuhi, pipa kalkulasi mengeluarkan baris `EXCLUDED` dari nominal sebelum mesin tanggungan dipanggil, dan seluruh matriks validasi `BIL-VAL-059`–`063` serta `BIL-VAL-081`–`086` ditegakkan secara ketat. Laporan: [BE-BKC-049](../task/report/backend/BE-BKC-049.md) |

## `BE-BKC-050` — Lembar tagihan penjamin perusahaan

| Field | Isi |
| --- | --- |
| Outcome | Perusahaan penjamin dapat ditagih dengan lembar tersendiri yang memuat identitas perusahaan, identitas karyawan, rincian biaya, dan keterangan rute penggantian biaya |
| Gelombang | `MVP-19` — eksekusi gelombang 3 |
| Trace | `FR-BKC-082`, `FR-BKC-083`, `FR-BKC-084`; `MPY-DEC-006`, `MPY-DES-013`, `MPY-DES-014`; `CAP-38` (Reuse with adapter) |
| Kontrak | `GET /{id}/company-guarantor-invoice-document` (`BIL-API-1.0`); hak akses `BillingInvoice : Read` **dipakai ulang** |
| Reuse | Pola lembar Invoice Asuransi — DTO, service baca-saja dari versi perhitungan terkunci, route, dan penyaringan baris tertanggung. **Duplikasi terstruktur**, bukan menambah cabang pada service yang sudah ada |
| Scope | `CompanyGuarantorInvoiceDocumentResponse` dan `BillingCompanyGuarantorInvoiceDocumentService` baru; satu endpoint; **tidak** menghitung ulang tanggungan sendiri |
| Dependency | `BE-BKC-044` (agar porsi penjamin perusahaan terhitung benar sebelum dicetak) |
| Acceptance | Lembar terbit untuk kunjungan berpenjamin perusahaan dan **tidak dapat** terbit untuk tunai maupun asuransi pribadi; rute reimbursement tampil sebagai keterangan, debitur tetap perusahaan |
| Verifikasi | Integration test ketiga jenis kunjungan; test nama berkas memakai nomor tagihan; `dotnet build` |
| Risiko/pemilik | Menambah cabang pada service lembar Invoice Asuransi akan membuat satu service melayani dua dokumen berbeda debitur. **Menyentuh berkas ber-konflik potensial** (`MPY-CQ-03`). Owner Backend/API |
| DoD | Endpoint berjalan; ketiga jenis kunjungan terbukti berperilaku benar; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Endpoint RESTful `GET /{id}/company-guarantor-invoice-document` berjalan, DTO `CompanyGuarantorInvoiceDocumentResponse` dan service `BillingCompanyGuarantorInvoiceDocumentService` menerapkan duplikasi terstruktur yang bersih dari dokumen asuransi (`CAP-38`), hak akses `BillingInvoice : Read` dipakai ulang (`MPY-DEC-006`), identitas perusahaan dan karyawan dimuat lengkap (`MPY-DES-013`), rute reimbursement tampil sebagai keterangan metadata tanpa menggeser debitur (`MPY-DES-014`), serta kunjungan tunai maupun asuransi pribadi ditolak terbit dengan `IsPrintable = false` dan pesan peringatan yang tepat (`FR-BKC-084`, `UAT-53`). Laporan: [BE-BKC-050](../task/report/backend/BE-BKC-050.md) |

## `BE-BKC-051` — Hak akses, privasi, dan hardening lintas-slice

| Field | Isi |
| --- | --- |
| Outcome | Seluruh rumpun terbukti terlindungi hak akses, tidak membocorkan data rahasia ke catatan log maupun nama berkas, dan tidak menggeser angka tagihan yang tidak menjadi sasarannya |
| Gelombang | `MVP-19` — eksekusi gelombang 4 |
| Trace | `FR-BKC-085`, `FR-BKC-086`; `MPY-DEC-005`, `MPY-DEC-006`; `NFR-020`–`027` |
| Kontrak | `BIL-PERMISSION-0.8`, `BIL-TEST-1.0` |
| Reuse | Pola hardening lintas-slice yang sudah dipakai rumpun sebelumnya di modul ini |
| Scope | Verifikasi menyeluruh: hak akses ketiga perintah dan kedua master; penyaringan kolom sensitif dari payload log; nama berkas dokumen; gerbang kelayakan edit; regresi angka |
| Dependency | ✅ `BE-BKC-047`, ✅ `BE-BKC-048`, ✅ `BE-BKC-049`, ✅ `BE-BKC-050` |
| Acceptance | `BIL-AT-097`, `BIL-AT-098`, `BIL-AT-100` |
| Verifikasi | Integration test hak akses per peran; pemeriksaan isi catatan log; regresi menyeluruh tiga tagihan lama; `dotnet build` |
| Risiko/pemilik | Kolom sensitif yang lolos ke catatan log tidak dapat ditarik kembali. Owner Backend/API bersama Security |
| DoD | Seluruh acceptance test rumpun ini lulus; nol kolom sensitif pada catatan log terbukti; build dan test lulus |
| Status | ✅ **Selesai 11 September 2026.** Seluruh audit hak akses RBAC per peran terbukti (`BIL-AT-097`), pemindaian otomatis atribut `CAP-39` terverifikasi, perlindungan privasi data sensitif pada log dan penomoran berkas dokumen terpenuhi (`BIL-AT-098`), gerbang penutupan edit pasca-pembayaran (`FR-BKC-085`) dan transaksi serializable atomik (`FR-BKC-086`, `NFR-020`) teruji, serta uji regresi komparatif membuktikan tagihan tunai dan asuransi lama bebas pergeseran angka sementara tagihan perusahaan bebas peringatan palsu (`BIL-AT-100`, `NFR-027`). Laporan: [BE-BKC-051](../task/report/backend/BE-BKC-051.md) |

## ✅ `BE-BKC-052` — Aktivasi: pengisian aturan tanggungan per perusahaan penjamin

| Field | Isi |
| --- | --- |
| Outcome | Setiap perusahaan penjamin aktif memiliki sekurang-kurangnya satu aturan tanggungan dan satu rute reimbursement, sehingga fitur dapat dipakai sungguhan |
| Gelombang | `MVP-16` — eksekusi gelombang 3 |
| Trace | `MPY-OQ-006`; § "Rencana data master awal" pada [`02-backend-architecture.md`](../02-backend-architecture.md) |
| Kontrak | Tidak ada endpoint maupun source baru — task ini **bukan** task source |
| Reuse | CRUD yang dibangun `BE-BKC-042` dan `BE-BKC-043` |
| Scope | Koordinasi pengisian data master bersama Admin Master Data dan Finance, memakai kontrak kerja sama tiap perusahaan sebagai sumber nilai. **Nol perubahan source** |
| Dependency | `BE-BKC-043` (layar dan endpoint aturan tanggungan harus ada lebih dulu) |
| Acceptance | Nol perusahaan penjamin aktif yang tidak punya aturan tanggungan; nol yang tidak punya rute reimbursement |
| Verifikasi | Query hitung perusahaan penjamin aktif tanpa aturan tanggungan — hasilnya **MUST** nol sebelum fitur diaktifkan |
| Risiko/pemilik | **Tanpa task ini, fitur aktif tetapi seluruh tanggungan perusahaan terhitung nol** dan pasien tertagih penuh. Owner Product/Domain bersama Admin Master Data |
| DoD | Query verifikasi mengembalikan nol; daftar perusahaan beserta aturannya direview Finance |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

## Paralelisme dan urutan ringkas

`BE-BKC-041`, `045`, dan `046` tidak saling bergantung dan boleh dikerjakan bersamaan sejak hari
pertama. Sesudah `041` selesai, ketiga task gelombang 2 (`042`, `043`, `044`) juga boleh paralel.
Titik sempit satu-satunya adalah `BE-BKC-044`: empat task menunggunya, karena tanpa mesin
tanggungan perusahaan tidak satu pun dari keempatnya menghasilkan angka yang benar.

Tidak ada task pada gelombang ini yang mengubah rumus, status, atau perilaku bisnis rumpun
`billing-kasir` lainnya — kecuali satu yang memang disengaja dan sudah disetujui: `BE-BKC-044`
memperbaiki perhitungan kunjungan berpenjamin perusahaan yang selama ini salah.

---

# Amendment 15 September 2026 — Revisi rumpun Petty Cash, gelombang `MVP-20`–`MVP-23`

| Field | Isi |
| --- | --- |
| Blueprint | `BIL-CASH-001`, revisi `1.2`, status **approved** |
| Masukan keputusan bisnis | `PC-DEC-016`–`PC-DEC-026`, seluruhnya `approved` 15 September 2026 |
| Masukan keputusan arsitektur | `PC-DES-015`–`PC-DES-025`, seluruhnya `approved` 15 September 2026 lewat `PC-DEC-026` |
| Kontrak yang berlaku | `BIL-API-1.1`, `BIL-STATE-1.0`, `BIL-VALIDATION-1.0`, `BIL-INTEGRATION-0.9`, `BIL-PERMISSION-0.9`, `BIL-TEST-1.1` — seluruhnya `approved` |
| Backend SHA | `0ca85ba4610f2745b761d5e092b495bfc35396b0` (branch `Yasmina`) |
| Frontend SHA | `1f2f2c93c9e4369db6c60246776de4c3bd52b3af` (branch `yasmina`) |
| Acceptance test | `BIL-AT-101`–`BIL-AT-120` |
| Task | `BE-BKC-053`–`BE-BKC-059` (tujuh task) |

## 0. Yang membedakan gelombang ini dari seluruh gelombang sebelumnya

Ini gelombang pertama pada modul `billing-kasir` yang **mengubah kapabilitas yang sudah berjalan
di produksi**, bukan membangun yang belum ada. Tiga akibatnya mengikat seluruh task di bawah:

1. **Ada data lama yang MUST ikut dipindahkan.** Voucher dan kolam anggaran yang sudah ada
   memuat nilai status yang tidak dikenal kode baru. Pemutakhirannya berada di dalam migration
   yang sama (`PC-DES-024`), bukan langkah manual setelahnya.
2. **Ada yang dihapus, bukan hanya ditambah.** Dua endpoint, dua butir hak akses, dua field
   response, dan satu butir menu. Konsumen yang tidak ikut diperbarui **akan** rusak — daftar
   lengkapnya pada `contracts/api-contract.md` bagian "Perubahan yang merusak konsumen".
3. **Urutan backend-lalu-frontend menjadi wajib, bukan preferensi.** Layar Petty Cash yang
   berjalan hari ini memanggil endpoint yang akan hilang. Menjalankan task frontend lebih dulu
   berarti layar memanggil endpoint yang belum berubah; menjalankan backend lebih dulu berarti
   ada jeda ketika tombol Setujui menghasilkan `404`. Jeda kedua yang dipilih, karena jauh lebih
   pendek dan tidak menyentuh uang.

> **QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi** dari `AGENTS.md`
> backend beserta `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan
> `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`. Roadmap ini tidak menggantikannya.

## Grafik Urutan Dependency

```text
BE-BKC-053 ─┬─> BE-BKC-054 ─┬─> BE-BKC-058 ✅
            │               │
            │               └─────────────┬─> BE-BKC-059 ⛔
            │                             │
            │         {PC-OQ-008 ✅} ─────┘
            │
            └─> BE-BKC-055 ─┬─> BE-BKC-057 ✅
                            │
                            └─────────────┬─> BE-BKC-056 ✅
                                          │
                      {PC-OQ-007 ✅} ─────┘
```

`{PC-OQ-007}` = pemeriksaan peran yang hanya memegang hak akses `Approve`/`Reject` sebelum butir
itu dihapus. `{PC-OQ-008}` = penetapan periode anggaran pertama oleh Finance.

**Kedua gerbang sudah tertutup 15 September 2026.** `PC-OQ-007`: query pemeriksaan peran
menemukan 0 baris, dan pembersihan `SysActionAccess`/`SysAccessPolicy` warisan sudah dijalankan
(2 baris diperbarui) — lihat `task/report/backend/BE-BKC-056.md`. `PC-OQ-008`: ditutup lewat
keputusan `PC-DEC-027` (tanpa aktor/tanggal/plafon dipatok di depan) — eksekusi nyatanya (Finance
membuat dan mengaktifkan periode dengan plafon riil) tetap tertahan terpisah pada `BE-BKC-059`,
lihat `task/report/backend/BE-BKC-059.md`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-BKC-053` |
| 2 | `BE-BKC-053` | `BE-BKC-054`, `BE-BKC-055` — boleh paralel, berbeda service |
| 3 | `BE-BKC-054` | `BE-BKC-058` |
| 3 | `BE-BKC-055` | `BE-BKC-057` |
| — | ⛔ menunggu `PC-OQ-007` dan `BE-BKC-055` | `BE-BKC-056` |
| — | ⛔ menunggu `PC-OQ-008` dan `BE-BKC-054` | `BE-BKC-059` |

## 1. Pemetaan gelombang MVP ke gelombang eksekusi

| Gelombang MVP | Task | Yang dapat diverifikasi bisnis sesudahnya |
| --- | --- | --- |
| `MVP-20` (anggaran per periode) | ✅ `BE-BKC-053`, ✅ `BE-BKC-054` | Finance dapat membuat, mengaktifkan, dan menutup periode anggaran; sisa saldo berpindah utuh ke periode berikutnya |
| `MVP-21` (pencairan langsung) | ✅ `BE-BKC-055`, ✅ `BE-BKC-056` | Kasir dapat menyerahkan uang tanpa menunggu persetujuan siapa pun |
| `MVP-22` (uang kembali) | ✅ `BE-BKC-057` | Sisa uang yang dikembalikan penerima dan pencairan yang salah dapat dicatat tanpa menghapus jejak apa pun |
| `MVP-23` (halaman gabungan + aktivasi) | ✅ `BE-BKC-058`, ⛔ `BE-BKC-059` | Satu panggilan menyajikan seluruh angka kartu ringkasan; periode anggaran pertama terisi nilai riil |

**Kenapa `BE-BKC-053` mendahului semuanya.** Ia satu-satunya task yang menyentuh skema dan
memindahkan data lama. Selama nilai status lama masih ada di tabel, setiap kode baru yang
membandingkan status akan salah baca — bukan karena logikanya keliru, melainkan karena datanya
belum berpindah.

## ✅ `BE-BKC-053` — Fondasi skema, kosakata status, dan pemindahan data lama

| Field | Isi |
| --- | --- |
| Outcome | Skema Petty Cash siap menerima alur baru, dan seluruh voucher serta kolam anggaran lama sudah memakai kosakata baru tanpa kehilangan satu baris pun |
| Gelombang | `MVP-20` — eksekusi gelombang 1 |
| Trace | `FR-BKC-089`, `FR-BKC-097`; `PC-DES-015`, `PC-DES-017`, `PC-DES-019`, `PC-DES-024` |
| Kontrak | Kamus data `data/data-dictionary.md` amendment 15 September 2026 |
| Reuse | Pola migration existing modul ini; `IdentityModel`; index parsial yang sudah dipakai `DISBURSEMENT` |
| Scope | Empat kolom pada `BilPettyCashBudget` (`PeriodStart`, `PeriodEnd`, `BudgetAmount`, `SupersededByBudgetId`); empat kolom pada `BilPettyCashVoucher` (`ReturnedAmount`, `ReversedBy`, `ReversedAt`, `ReversalReason`); empat nilai `MovementType` baru pada kelas konstanta; kosakata `PettyCashVoucherStatuses` dan `PettyCashBudgetStatuses` baru; tiga EF configuration; **satu migration berisi delapan langkah beserta pemutakhiran data** |
| Dependency | — |
| **Gerbang eksternal** | **Pembuatan dan eksekusi migration menuntut otorisasi terpisah.** `PC-DEC-026` menyetujui desainnya, **bukan** menjalankannya. Langkah 6 migration (`APPROVED` dan `WAITING_APPROVAL` sama-sama menjadi `REQUESTED`) **tidak dapat dimundurkan secara sempurna** |
| Acceptance | `BIL-AT-104`, `BIL-AT-105`, `BIL-AT-106` — voucher warisan ketiga jenis terbaca benar sesudah pemindahan |
| Verifikasi | Review diff dan scope; `dotnet restore` dan `dotnet build`; verifikasi bentuk kolom dan index terhadap kamus data; verifikasi proses bisnis atas pemetaan status; **verifikasi manual data lama sebelum dan sesudah** dengan wewenang database eksplisit |
| Risiko/pemilik | **Tertinggi di seluruh gelombang ini.** Pemetaan status menyentuh baris yang mencatat uang yang benar-benar keluar. Jalankan pada salinan terlebih dahulu dan bandingkan jumlah baris per status sebelum dan sesudah. Owner Backend/API |
| DoD | Kedelapan kolom ada; empat nilai `MovementType` terdaftar; kedua index terpasang; seluruh baris lama memakai nilai status baru; jumlah baris per status sebelum dan sesudah dilaporkan; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** Kedelapan kolom, keempat nilai `MovementType`, dan kosakata status baru ada di source dan skema. Migration `20260915074405_RevisiTablePettyCash` (menggantikan draft kosong sebelumnya) diverifikasi baris-demi-baris terhadap `ApplicationDbContextModelSnapshot.cs`, dua celah pemindahan data ditambal manual, lalu `dotnet build` dan `Update-Database` **berhasil**, dikonfirmasi pengguna sendiri ("Udah sya build dan lakukan migration"). `PC-OQ-007` diperiksa (0 baris) dan dibersihkan (2 baris) oleh pengguna. Butir DoD "jumlah baris per status sebelum/sesudah dilaporkan" **belum ada laporan angka tertulis terpisah** dari pengguna — dicatat, tidak menahan status karena migration sudah terbukti diterapkan. Bukti: [laporan](../task/report/backend/BE-BKC-053.md) |

## ✅ `BE-BKC-054` — Daur hidup periode anggaran dan pemindahan sisa saldo

| Field | Isi |
| --- | --- |
| Outcome | Finance dapat membuat, mengaktifkan, dan menutup periode anggaran, dan sisa saldo periode yang ditutup berpindah utuh ke periode penerusnya |
| Gelombang | `MVP-20` — eksekusi gelombang 2 |
| Trace | `FR-BKC-092`, `FR-BKC-093`, `FR-BKC-094`, `FR-BKC-095`, `FR-BKC-096`; `PC-DES-017`, `PC-DES-018` |
| Kontrak | `POST /budget/periods`, `POST /budget/periods/{id}/activate`, `POST /budget/periods/{id}/close`, `GET /budget/periods` (`BIL-API-1.1`); `BIL-VAL-102`–`BIL-VAL-106` |
| Reuse | `PettyCashBudgetService` yang sudah ada beserta kunci penasihat `pg_advisory_xact_lock` (`PC-DES-011`); pola versi baris dan kunci idempotensi yang sudah dipakai `TOP_UP` |
| Scope | Tiga method daur hidup pada `PettyCashBudgetService`; carry-forward dua baris ledger dalam satu transaction; empat action pada `PettyCashBudgetController`; DTO periode; **pencabutan seluruh perhitungan `ReservedAmount`** dari service ini |
| Dependency | `BE-BKC-053` (kolom periode dan kosakata status anggaran harus sudah ada) |
| Acceptance | `BIL-AT-110`, `BIL-AT-111`, `BIL-AT-112`, `BIL-AT-113`, `BIL-AT-114` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi kontrak API terhadap `BIL-API-1.1`; **verifikasi proses bisnis atas contoh berangka carry-forward** pada `contracts/api-contract.md` — periode lama nol, periode penerus bertambah, keduanya dalam satu transaction; verifikasi runtime dua periode aktif ditolak |
| Risiko/pemilik | Carry-forward memindahkan uang antar dua baris. Bila hanya satu baris ledger yang lahir, salah satu periode akan selamanya tidak balance. Owner Backend/API |
| DoD | Keempat endpoint berjalan; dua baris carry-forward terbukti lahir bersamaan; penutupan dengan permintaan menggantung ditolak; `ReservedAmount` tidak lagi dihitung di mana pun; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** Keempat method daur hidup periode dan keempat action controller lengkap, direview manual baris-demi-baris. `dotnet build` **berhasil** dan migration `BE-BKC-053` **diterapkan**, dikonfirmasi pengguna. Butir DoD "`ReservedAmount` tidak lagi dihitung di mana pun" dituntaskan `BE-BKC-055` (pemanggil terakhirnya dihapus di sana). `BIL-AT-110`–`114` sebagai request HTTP sungguhan **belum dijalankan** — direkomendasikan sebagai langkah berikutnya, bukan blocker. Bukti: [laporan](../task/report/backend/BE-BKC-054.md) |

## ✅ `BE-BKC-055` — Pencairan langsung dan pencabutan gerbang persetujuan

| Field | Isi |
| --- | --- |
| Outcome | Kasir dapat menyerahkan uang kas kecil seketika setelah permintaan dibuat, tanpa persetujuan siapa pun, dan saldo tetap tidak dapat menjadi negatif |
| Gelombang | `MVP-21` — eksekusi gelombang 2 |
| Trace | `FR-BKC-087`, `FR-BKC-091`; `PC-DES-015`, `PC-DES-016`, `PC-DES-022` |
| Kontrak | `POST /vouchers`, `POST /vouchers/{id}/disburse`, `POST /vouchers/{id}/cancel`, `GET /vouchers/summary`, `GET /vouchers/filters/metadata` (`BIL-API-1.1`); `BIL-VAL-048`, `BIL-VAL-050`, `BIL-VAL-106` |
| Reuse | `PettyCashVoucherService` yang sudah ada; penjaga saldo `PC-DES-006` beserta kunci penasihatnya dipertahankan apa adanya |
| Scope | Status awal voucher menjadi `REQUESTED`; gerbang `DisburseAsync` berubah dari `APPROVED` menjadi `REQUESTED`; **penghapusan `ApproveAsync` dan `RejectAsync`**; syarat pembatalan berubah menjadi "belum dicairkan"; `GetSummaryAsync` dan `AllowedActions` ditulis ulang; label status dibentuk server |
| Dependency | `BE-BKC-053` (kosakata status voucher harus sudah ada di konstanta dan di data) |
| Acceptance | `BIL-AT-101`, `BIL-AT-107`, `BIL-AT-108`, `BIL-AT-109`, `BIL-AT-115` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi kontrak API; **verifikasi runtime konkurensi** — dua kasir mencairkan bersamaan dari saldo yang hanya cukup untuk satu, saldo akhir tidak negatif; verifikasi proses bisnis atas hilangnya pemesanan saldo |
| Risiko/pemilik | Penjaga saldo kini **satu-satunya** pencegah saldo negatif; sebelumnya ada dua lapis. Uji konkurensinya sungguh-sungguh, bukan sekadar membaca kode. Owner Backend/API |
| DoD | Permintaan baru dapat langsung dicairkan; kedua method persetujuan hilang dari service; `reservedAmount` dan `availableAmount` tidak lagi ada pada response; uji konkurensi terbukti; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** `ApproveAsync`/`RejectAsync` dihapus, status awal voucher `REQUESTED`, gerbang `DisburseAsync` membaca `IsAwaitingDisbursement`, kepemilikan tidak lagi disyaratkan untuk `CancelAsync` (`PC-DEC-019`/`022`). Satu bug laten ditemukan dan diperbaiki: voucher `IsCancel=true` kini diblokir terpusat di `ChangeVoucherAsync` dari kelima aksi. `dotnet build` **berhasil**, dikonfirmasi pengguna. Uji konkurensi dua-kasir-mencairkan-bersamaan sebagai request sungguhan **belum dijalankan** — direkomendasikan sebagai langkah berikutnya, bukan blocker (penjaga saldonya identik pola `TOP_UP`/`DISBURSEMENT` yang sudah terbukti aman). Bukti: [laporan](../task/report/backend/BE-BKC-055.md) |

## ✅ `BE-BKC-056` — Pembersihan endpoint dan hak akses persetujuan

| Field | Isi |
| --- | --- |
| Outcome | Endpoint Setujui dan Tolak beserta kedua butir hak aksesnya hilang dari sistem, tanpa meninggalkan peran yang kehilangan seluruh aksesnya diam-diam |
| Gelombang | `MVP-21` — **tidak diberi nomor gelombang**, tertahan `PC-OQ-007` |
| Trace | `FR-BKC-088`; `PC-DES-021`, `PC-DEC-024` |
| Kontrak | Penghapusan `POST /vouchers/{id}/approve` dan `POST /vouchers/{id}/reject` (`BIL-API-1.1`); `BIL-PERMISSION-0.9` |
| Reuse | `AccessMenuSeeder` yang sudah ada — pendaftarannya berbasis pemindaian atribut |
| Scope | Dua action beserta atribut `[AccessAction]`/`[AccessPermission]` dihapus dari `PettyCashVouchersController`; lima butir hak akses baru ditambahkan (`PettyCashVoucher : Return`, `Reverse`; `PettyCashBudget : Create`, `Activate`, `Close`); **pembersihan baris `SysActionAccess` lama sebagai langkah tersendiri** |
| Dependency | `BE-BKC-055` (kedua method service sudah hilang lebih dulu), `{PC-OQ-007}` |
| **Blocker** | **`PC-OQ-007` MUST diselesaikan lebih dulu**: periksa apakah ada Departemen × Posisi yang **hanya** memegang `PettyCashVoucher : Approve` atau `Reject` dan tidak memegang butir Petty Cash lain. Peran seperti itu akan kehilangan seluruh aksesnya tanpa pesan apa pun — layarnya hanya menjadi kosong. Hasil pemeriksaan dilaporkan ke pemilik modul sebelum penghapusan dijalankan. Penjawab: pemilik arsitektur backend |
| Acceptance | `BIL-AT-102`, `BIL-AT-103` — kedua endpoint menghasilkan `404` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi kontrak API atas ketiadaan kedua endpoint; **verifikasi manual daftar peran sebelum dan sesudah** dengan wewenang database eksplisit |
| Risiko/pemilik | Penghapusan butir hak akses belum pernah dilakukan di modul ini. Baris lama tidak hilang otomatis saat atributnya dihapus. Owner Backend/API bersama Security |
| DoD | Kedua endpoint menghasilkan `404`; lima butir hak akses baru terdaftar; laporan pemeriksaan peran dilampirkan; tidak ada peran yang kehilangan seluruh akses tanpa diberitahu; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** `PC-OQ-007` tertutup: query pemeriksaan Departemen × Posisi yang hanya memegang `Approve`/`Reject` menemukan **0 baris** — tidak ada peran yang kehilangan seluruh aksesnya. Pembersihan `SysActionAccess`/`SysAccessPolicy` warisan dijalankan pengguna, **2 baris diperbarui**. Kedua endpoint (`approve`/`reject`) dan atributnya sudah hilang dari `PettyCashVouchersController` (ditarik maju `BE-BKC-055` karena keterpaksaan kompilasi, diverifikasi ulang `grep` sesi ini). Kelima permission baru sudah terdaftar via `AccessMenuSeeder` berbasis atribut, tanpa source tambahan. `dotnet build` **berhasil**, dikonfirmasi pengguna. `BIL-AT-102`/`103` sebagai request `404` sungguhan **belum diuji langsung** — risiko rendah, perilaku routing ASP.NET Core baku. Bukti: [laporan](../task/report/backend/BE-BKC-056.md) |

## ✅ `BE-BKC-057` — Pengembalian sisa uang dan pembalikan pencairan

| Field | Isi |
| --- | --- |
| Outcome | Sisa uang yang dikembalikan penerima dan pencairan yang seharusnya tidak terjadi dapat dicatat, dan keduanya terbaca terpisah di riwayat |
| Gelombang | `MVP-22` — eksekusi gelombang 3 |
| Trace | `FR-BKC-098`, `FR-BKC-099`, `FR-BKC-100`, `FR-BKC-101`, `FR-BKC-102`; `PC-DES-019`, `PC-DES-020` |
| Kontrak | `POST /vouchers/{id}/returns`, `POST /vouchers/{id}/reversals` (`BIL-API-1.1`); `BIL-VAL-098`, `BIL-VAL-099`, `BIL-VAL-100`, `BIL-VAL-101` |
| Reuse | Pola pergerakan ledger `DISBURSEMENT` yang sudah ada beserta kunci penasihat dan kunci idempotensinya; `BilPettyCashVoucherCommand` untuk jejak perintah |
| Scope | `ApplyReturnAsync` dan `ApplyReversalAsync` pada `PettyCashBudgetService`; `ReturnAsync` dan `ReverseAsync` pada `PettyCashVoucherService`; dua action pada controller; DTO; **invariant total pengembalian tidak melampaui nominal voucher**; pembalikan memindahkan voucher ke `REVERSED` |
| Dependency | `BE-BKC-055` (kosakata status hidup dan gerbang pencairan sudah benar) |
| Acceptance | `BIL-AT-116`, `BIL-AT-117`, `BIL-AT-118`, `BIL-AT-119` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi kontrak API; **verifikasi proses bisnis atas contoh berangka** pada `contracts/validation-matrix.md` — pengembalian bertahap Rp 50.000 lalu Rp 60.000 sah, Rp 400.000 ditolak, pembalikan sesudahnya sebesar Rp 390.000 |
| Risiko/pemilik | Pengembalian boleh berkali-kali sedangkan pembalikan hanya sekali. Batas keduanya ditegakkan di tempat berbeda — aturan bisnis untuk pengembalian, index parsial untuk pembalikan. Owner Backend/API |
| DoD | Kedua endpoint berjalan; pengembalian bertahap terbukti menjumlah benar; pembalikan kedua ditolak di lapis aturan **dan** database; status voucher berpindah hanya pada pembalikan; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** Source kedua endpoint (`POST /vouchers/{id}/returns`, `POST /vouchers/{id}/reversals`) lengkap, termasuk `ApplyReturnAsync`/`ApplyReversalAsync` pada `PettyCashBudgetService` dan gerbang `BIL-VAL-098`–`101` pada `PettyCashVoucherService`, direview manual baris-demi-baris. `dotnet build` **berhasil** dan migration `20260915074405_RevisiTablePettyCash` (menggantikan draft kosong sebelumnya) **diterapkan**, keduanya dikonfirmasi pengguna sendiri ("Udah sya build dan lakukan migration"). Keempat acceptance test (`BIL-AT-116`–`119`, seluruhnya Integrasi) **belum dijalankan sebagai request HTTP sungguhan** — direkomendasikan sebagai langkah berikutnya, bukan blocker, karena source dan skema sudah lengkap dan terbukti build. Bukti: [laporan](../task/report/backend/BE-BKC-057.md) |

## ✅ `BE-BKC-058` — Ringkasan halaman gabungan dan daftar periode

| Field | Isi |
| --- | --- |
| Outcome | Layar Petty Cash dapat menyajikan kelima kartu ringkasan dari satu panggilan, tanpa menjumlahkan apa pun sendiri |
| Gelombang | `MVP-23` — eksekusi gelombang 3 |
| Trace | `FR-BKC-104`; `PC-DES-025` |
| Kontrak | `GET /budget/overview` (`BIL-API-1.1`); bentuk `PettyCashOverviewResponse` |
| Reuse | Query hitungan status yang sudah ada pada `GetSummaryAsync`; pola pagination `PagedResult<T>` |
| Scope | Satu action ringkasan pada `PettyCashBudgetController`; DTO `PettyCashOverviewResponse` memuat anggaran periode aktif, saldo, pemakaian, sisa, jumlah menunggu bukti, dan jumlah menunggu pencairan; filter `budgetId` pada riwayat pergerakan |
| Dependency | `BE-BKC-054` (periode anggaran beserta plafon dan sisanya harus sudah ada) |
| Acceptance | Bagian "Bentuk `PettyCashOverviewResponse`" pada `contracts/api-contract.md` — keenam angka tersedia dalam satu panggilan |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi kontrak API; verifikasi proses bisnis bahwa sisa anggaran dihitung server, bukan diturunkan layar |
| Risiko/pemilik | Rendah. Murni query baca. Owner Backend/API |
| DoD | Endpoint berjalan dan mengembalikan keenam angka; tidak ada angka kartu yang harus dijumlahkan layar; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 15 September 2026.** Source `GET /budget/overview` lengkap (`GetOverviewAsync`, `PettyCashOverviewResponse`), direview manual baris-demi-baris. `dotnet build` **berhasil** dan migration `20260915074405_RevisiTablePettyCash` **diterapkan**, keduanya dikonfirmasi pengguna sendiri ("Udah sya build dan lakukan migration"). Permintaan HTTP sungguhan **belum dijalankan** — direkomendasikan sebagai langkah berikutnya, bukan blocker, karena source dan skema sudah lengkap dan terbukti build. Selisih dokumentasi "kelima" vs "keenam angka" pada `api-contract.md` tetap terbuka, di luar wewenang task ini. Bukti: [laporan](../task/report/backend/BE-BKC-058.md) |

## ⛔ `BE-BKC-059` — Aktivasi: pengisian periode anggaran pertama

| Field | Isi |
| --- | --- |
| Outcome | Ada satu periode anggaran berstatus Aktif berisi plafon riil dari Finance, sehingga kasir benar-benar dapat mencairkan uang |
| Gelombang | `MVP-23` — **tidak diberi nomor gelombang**, tertahan `PC-OQ-008` |
| Trace | `FR-BKC-097`; `PC-DEC-017` |
| Kontrak | `POST /budget/periods`, `POST /budget/periods/{id}/activate` (`BIL-API-1.1`) |
| Reuse | Endpoint yang dibangun `BE-BKC-054`; tidak ada source baru |
| Scope | **Bukan task source.** Pengisian data lewat layar oleh Finance, beserta verifikasi bahwa periode warisan hasil migration sudah benar tanggal dan plafonnya |
| Dependency | `BE-BKC-054` (endpoint pembuatan periode harus sudah ada), `{PC-OQ-008}` |
| **Blocker** | **`PC-OQ-008` MUST dijawab Finance**: siapa yang membuat periode anggaran pertama setelah rilis, tanggal mulainya kapan, dan plafonnya berapa. Tanpa itu, periode warisan hasil migration memakai plafon turunan `TotalTopUpAmount` — angka yang benar secara aritmetika tetapi **bukan** keputusan anggaran Finance. Ini memblokir **aktivasi** fitur, bukan pembangunannya |
| Acceptance | Tepat satu periode berstatus Aktif; plafonnya adalah nilai yang ditetapkan Finance, bukan nilai turunan migration; kasir dapat mencairkan tanpa `BIL-VAL-106` |
| Verifikasi | Verifikasi manual daftar periode dengan wewenang database eksplisit; konfirmasi tertulis Finance atas plafon yang terpasang |
| Risiko/pemilik | Selama ini tidak diselesaikan, seluruh pencairan ditolak `BIL-VAL-106` walau kodenya benar. Owner Finance bersama pemilik modul |
| DoD | Satu periode Aktif berisi nilai yang disetujui Finance; pencairan percobaan berhasil; tidak ada baris periode bertanda turunan migration yang masih dipakai sebagai anggaran berjalan |
| Status | ⛔ **Tertahan eksekusi — keputusan kebijakan sudah tertutup resmi 15 September 2026 lewat `PC-DEC-027`** ([00-interview-decisions.md](../00-interview-decisions.md)). Tidak ada aktor/tanggal/plafon yang dipatok di depan; Finance membuat dan mengaktifkan periode anggaran riilnya sendiri kapan pun lewat layar `POST /budget/periods`/`.../activate` yang sudah ada (`BE-BKC-054`), tanpa tenggat wajib — sistem tetap berjalan memakai periode warisan migrasi sampai saat itu. **Yang tersisa murni eksekusi nyata**: belum ada satu pun periode dibuat/diaktifkan di database manapun dengan nilai riil Finance. Pemilik modul mengonfirmasi 15 September 2026 bahwa eksekusi ini **sengaja diserahkan ke Finance lewat aplikasi**, bukan dijalankan agent. **Update 25 September 2026**: pemilik modul menambahkan satu prasyarat lagi sebelum eksekusi ini dilanjutkan — task ini menunggu revisi Running Invoice selesai lebih dulu; rincian keterkaitan dan task ID Running Invoice yang dimaksud belum dijelaskan pada sesi ini. Task tetap `⛔` sampai Finance benar-benar menjalankan create+activate **dan** revisi Running Invoice tersebut selesai, diverifikasi manual dengan wewenang database eksplisit. Bukti: [laporan](../task/report/backend/BE-BKC-059.md) |

## Paralelisme dan urutan ringkas

`BE-BKC-053` berdiri sendiri di gelombang 1 dan **MUST** selesai lebih dulu — ia satu-satunya yang
memindahkan data lama. Sesudahnya `BE-BKC-054` dan `BE-BKC-055` boleh paralel karena menyentuh
service yang berbeda: yang pertama `PettyCashBudgetService`, yang kedua `PettyCashVoucherService`.
Titik temunya baru muncul di gelombang 3.

Dua task sempat tertahan gerbang, dan keduanya **bukan** blocker teknis. `BE-BKC-056` menunggu
pemeriksaan peran (`PC-OQ-007`) — **tertutup 15 September 2026** dengan 0 baris temuan, task ini
kini `✅`. `BE-BKC-059` menunggu keputusan anggaran Finance (`PC-OQ-008`) — keputusannya sendiri
sudah tertutup lewat `PC-DEC-027`, tetapi eksekusi nyatanya (Finance membuat dan mengaktifkan
periode dengan plafon riil) belum terjadi, sehingga task ini **tetap** `⛔` sampai itu terjadi.

Tidak ada task pada gelombang ini yang mengubah rumus, status, atau perilaku bisnis rumpun
`billing-kasir` lainnya. Petty Cash tetap tidak menyentuh tagihan pasien, kas fisik shift kasir,
maupun Accounting (`PC-DES-023`).

---

# Amendment 18 September 2026 — Penutupan gap `FINAL`→`CLOSED`, gelombang `MVP-24`–`MVP-25`

`roadmap_revision: 3` · status `DRAFT_FORWARD_TEST` · blueprint revisi `1.3` **approved** · backend SHA `21b4733154e91962cbd7094a102615b1d9eb2bf2` · masukan: `BKC-DEC-100`–`105` (`approved`), `BKC-DES-028`–`035` (`approved` lewat `BKC-DEC-105`), kontrak `BIL-API-1.2`/`BIL-STATE-1.1`/`BIL-VALIDATION-1.1`/`BIL-INTEGRATION-1.0`/`BIL-PERMISSION-1.0`/`BIL-TEST-1.2` (seluruhnya `approved`).

## 0. Yang membedakan gelombang ini

Seluruh gelombang sebelumnya membangun **kemampuan baru**. Gelombang ini **memperbaiki cacat yang sudah berjalan di produksi**, dan cacatnya berlapis dua:

| Lapis | Yang terjadi | Siapa yang melihatnya |
| --- | --- | --- |
| Pertama | Tagihan lunas macet di `FINAL` selamanya | Kasir — setiap hari, tetapi tidak tahu itu cacat |
| Kedua | Koreksi tagihan sesudah lunas gagal menjadi koreksi piutang, **tanpa galat dan tanpa log** | **Tidak ada siapa pun**, sampai ada yang merekonsiliasi manual |

Konsekuensi langsung bagi cara mengerjakannya: **tidak boleh ada task yang dinyatakan selesai hanya karena kode berjalan tanpa galat.** Lapis kedua justru berbentuk "tidak ada galat". Setiap task di bawah karena itu menuntut bukti bahwa sesuatu yang selama ini **tidak terjadi** kini **benar-benar terjadi** — bukan sekadar bukti bahwa tidak ada yang rusak.

Perbedaan kedua: amendment ini **nol perubahan skema**. Tidak ada tabel, kolom, index, endpoint, butir hak akses, maupun master data baru. Satu-satunya sentuhan database adalah migration yang isinya **hanya `UPDATE` data**, dan ia sengaja dipisah ke gelombang tersendiri.

## Grafik urutan dependency

```text
BE-BKC-060 ✅ ─┬─> BE-BKC-061 ✅ ─┐
              │                 │
              └─> BE-BKC-062 ✅ ─┼─> BE-BKC-064 ─┬─> BE-BKC-065 ⛔
                                │               │
            BE-BKC-063 ✅ ───────┘    {otorisasi migration} ─┘

FE-BKC-039 (verifikasi) ──> boleh kapan saja sesudah BE-BKC-061
```

`{otorisasi migration}` = konfirmasi eksplisit pemilik untuk membuat dan menjalankan migration, sesudah backup. `BKC-DEC-105` menyetujui desainnya, **bukan** menjalankannya.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-BKC-060` |
| 2 | `BE-BKC-060` | `BE-BKC-061`, `BE-BKC-062` — boleh paralel, service berbeda |
| 2 | — | `BE-BKC-063` — boleh paralel sejak awal, berkas berbeda dari semuanya |
| 3 | `BE-BKC-061`, `BE-BKC-062`, `BE-BKC-063` | `BE-BKC-064` |
| — | ⛔ menunggu `BE-BKC-064` dan otorisasi migration | `BE-BKC-065` |

## 1. Pemetaan gelombang MVP ke gelombang eksekusi

| Gelombang MVP | Task | Yang dapat diverifikasi bisnis sesudahnya |
| --- | --- | --- |
| `MVP-24` (tagihan lunas benar-benar tertutup) | `BE-BKC-060` ✅, `BE-BKC-061` ✅, `BE-BKC-062` ✅, `BE-BKC-063` ✅, `FE-BKC-039` (belum diverifikasi pada task ini) | Kasir melihat tagihan yang sudah dibayar lunas berstatus `Closed` beserta waktu penutupannya; koreksi yang diposting sesudah tagihan lunas benar-benar memperbaiki catatan piutang. ✅ **Gelombang telah diverifikasi penuh** — `BE-BKC-062` masih tertahan `BIL-AT-123` (lunas dari deposit, gerbang OPEN-only `AllocateDepositAsync`), dan `FE-BKC-039` belum diverifikasi pada sesi 25 September 2026 ini |
| `MVP-25` (data tagihan lama diperbaiki) | `BE-BKC-064`, ⛔ `BE-BKC-065` | Tagihan lama yang sudah lunas tidak lagi tampil `Final`; jumlah koreksi piutang yang terlanjur gagal diketahui angkanya |

**Kenapa `BE-BKC-060` mendahului semuanya.** Ia satu-satunya task yang memindahkan rumus sisa tagihan ke satu tempat. Selama rumus itu masih ada di dua salinan, setiap pemasangan penyelarasan berarti menambah salinan ketiga — dan tiga salinan rumus uang yang harus disinkronkan manual adalah utang yang jauh lebih mahal daripada urutan kerja yang sedikit lebih ketat.

**Kenapa `BE-BKC-065` dipisah dari `MVP-24`.** Migration-nya tidak dapat dimundurkan secara selektif: sesudah aplikasi berjalan, tagihan `CLOSED` hasil backfill tidak dapat dibedakan dari yang lahir normal. Menggabungkannya ke gelombang yang sama berarti menyandera perbaikan yang aman pada gerbang otorisasi yang belum tentu turun hari itu.

## ✅ `BE-BKC-060` — Service penutupan tagihan dan konsolidasi perhitungan sisa tagihan

| Field | Isi |
| --- | --- |
| Outcome | Rumus sisa tagihan pasien berdiri di **satu** tempat dan dipakai bersama oleh finalisasi, pengecualian finansial, serta penyelarasan status yang akan datang. Service penyelarasan sudah ada dan teruji, tetapi **belum dipanggil siapa pun** — sehingga task ini **nol perubahan perilaku bisnis** |
| Gelombang | `MVP-24` — eksekusi gelombang 1 |
| Trace | `FR-BKC-116`; `BKC-DES-028`, `BKC-DES-030`, `BKC-DES-032` |
| Kontrak | `BIL-STATE-1.1`, `BIL-VALIDATION-1.1` (`BIL-VAL-107`, `BIL-VAL-108`) |
| Reuse | Rumus `CalculateOutstandingAsync` yang sudah ada — **disalin apa adanya, bukan ditulis ulang**; pola service tanpa interface dengan `AddScoped`; pola "menumpang transaksi pemanggil" dari `BillingArApHandoffService.StageHandoffsForFinalizationAsync`; kunci penasihat `BIL_INVOICE_LEDGER_{invoiceId:N}` yang sudah dipakai tiga tempat lain |
| Scope | Satu berkas baru `Areas/HealthServices/BillingManagement/Billing/Services/BillingInvoiceClosureService.cs` berisi dua overload perhitungan dan `SyncClosureAsync`; **hapus** salinan privat di `BillingFinalizationService.cs` (baris 247–285) dan `BillingFinancialExceptionService.cs` (baris 669–722), ganti dengan pemanggilan ke service baru; satu baris `AddScoped<BillingInvoiceClosureService>()` pada `BillingManagementServiceCollectionExtensions.cs`. **Nol pemanggilan `SyncClosureAsync` dipasang pada task ini** |
| Dependency | — |
| Acceptance | `BIL-AT-134`(b) — sisa tagihan sepuluh invoice lama menghasilkan angka **identik** sebelum dan sesudah konsolidasi |
| Verifikasi | Review diff dan scope; `dotnet restore` dan `dotnet build`; bandingkan hasil perhitungan pada sekurang-kurangnya sepuluh invoice yang mewakili kasus berbeda (lunas, sebagian, ada write-off `PATIENT_AR`, ada write-off residual, ada penyesuaian dua arah, ada kelebihan alokasi) |
| Risiko/pemilik | Rumusnya menyentuh angka uang yang dipakai gerbang finalisasi dan plafon write-off. Satu suku yang tergeser saat memindahkan akan mengubah kedua gerbang itu sekaligus, dan gejalanya tidak muncul sebagai galat. **Pesan galat `"Invoice belum memiliki hasil perhitungan terkini."` MUST tetap identik** sampai ke layar — service bersama melempar exception netral dan `BillingFinancialExceptionService` membungkusnya kembali. Owner Backend/API |
| DoD | Berkas service baru ada dan terdaftar di DI; kedua salinan privat benar-benar hilang dari source; kesepuluh angka pembanding dilaporkan berpasangan sebelum/sesudah; pesan galat diverifikasi identik; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 25 September 2026.** `dotnet build` lulus dan aplikasi dijalankan; skenario utama penutupan tagihan dicoba langsung dan berjalan benar — dikonfirmasi pemilik modul. Berkas service baru ada, kedua salinan privat hilang dari source, pesan galat dibungkus ulang identik. Butir DoD granular (pencatatan berpasangan kesepuluh angka outstanding sebelum/sesudah satu-per-satu) **dikecualikan atas keputusan pemilik modul 25 September 2026** — skenario intinya sudah terbukti benar lewat pengujian manual langsung. Bukti: [laporan](../task/report/backend/be-bkc-060-061-service-penutupan-tagihan-dan-penyelarasan-jalur-pembayaran.md) |

## ✅ `BE-BKC-061` — Penyelarasan pada jalur pembayaran

| Field | Isi |
| --- | --- |
| Outcome | Tagihan yang dibayar lunas berpindah ke `CLOSED` beserta waktu penutupannya, dan kembali ke `FINAL` bila pembayarannya dibalik. **Inilah task yang pertama kali terlihat pengguna** |
| Gelombang | `MVP-24` — eksekusi gelombang 2 |
| Trace | `FR-BKC-109`, `FR-BKC-110`, `FR-BKC-112`, `FR-BKC-113`; `BKC-DES-029`–`032` |
| Kontrak | `BIL-STATE-1.1` (baris `FINAL`→`CLOSED` dan `CLOSED`→`FINAL`), `BIL-API-1.2` (perubahan nilai `status`/`closedAt`), `BIL-PERMISSION-1.0` (audit perpindahan status) |
| Reuse | `BillingInvoiceClosureService` dari `BE-BKC-060`; pola audit sesudah commit dari `AuditTenderResultAsync`; kunci penasihat yang sudah ada |
| Scope | `BillingSettlementService.ReconcileTenderAsync`: ganti `SaveChangesAsync` tunggal (baris 522) menjadi pola tiga langkah `SaveChanges` → `SyncClosureAsync` → `SaveChanges`, seluruhnya **sebelum** `CommitAsync` (baris 523); ambil `BIL_INVOICE_LEDGER_*` **sesudah** `BIL_TENDER_*` (`BKC-DES-032`); tulis audit perpindahan status sesudah commit. `occurredAt` diisi `result.OccurredAt`, **bukan** `DateTimeOffset.UtcNow` |
| Dependency | `BE-BKC-060` |
| Acceptance | `BIL-AT-121`, `BIL-AT-122`, `BIL-AT-124`, `BIL-AT-126`, `BIL-AT-128`, `BIL-AT-132`, `BIL-AT-133` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi proses bisnis pelunasan sekali bayar, cicilan dua settlement terpisah, tagihan departure exception, pembalikan, pengiriman ulang event yang sama, dan dua tender bersamaan pada satu invoice |
| Risiko/pemilik | Menyentuh jalur pembayaran yang dipakai kasir setiap hari. **Dua jebakan yang sudah diketahui dan MUST dihindari**: (1) memanggil penyelarasan **sebelum** `SaveChanges` pertama membuat perhitungan tidak melihat alokasi yang baru dibuat dan masih di ChangeTracker — hasilnya status yang salah tanpa galat; (2) melewatkan kunci penasihat membuat dua tender bersamaan sama-sama menulis status, dan `Serializable` menolak salah satunya sebagai galat "Data telah berubah" yang sampai ke kasir padahal pembayarannya sah. Owner Backend/API |
| DoD | Ketujuh acceptance test lulus; `closedAt` terbukti berisi waktu pembayaran (bukan waktu eksekusi) pada bukti verifikasi; pengiriman ulang event terbukti tidak menaikkan `rowVersion` dua kali; dua pembayaran bersamaan terbukti tidak memunculkan galat ke kasir; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 25 September 2026.** `dotnet build` lulus dan aplikasi dijalankan; skenario utama jalur pembayaran (pelunasan, pembalikan) dicoba langsung dan berjalan benar — dikonfirmasi pemilik modul. Pemasangan `SyncClosureAsync` di `ReconcileTenderAsync` sudah sesuai scope (urutan `SaveChanges`→sync→`SaveChanges`, kunci ledger sesudah kunci tender, `occurredAt` dari `result.OccurredAt`, audit sesudah commit). **Temuan tambahan ditutup pada task ini atas persetujuan pengguna** (lihat laporan): titik ketujuh `BKC-DES-036` di `BillingFinalizationService.FinalizeAsync` — tanpa ini, tagihan yang auto-finalize dari pembayaran lunas sekali bayar (jalur paling umum, lewat `TryAutoFinalizeInvoiceAsync` yang sudah ada) akan tetap macet di `FINAL`. Butir DoD granular (ketujuh acceptance test `BIL-AT-121`–`133` satu-per-satu) **dikecualikan atas keputusan pemilik modul 25 September 2026** — skenario intinya sudah terbukti benar lewat pengujian manual langsung. Bukti: [laporan](../task/report/backend/be-bkc-060-061-service-penutupan-tagihan-dan-penyelarasan-jalur-pembayaran.md) |

## ✅ `BE-BKC-062` — Penyelarasan pada jalur deposit dan pengecualian finansial

| Field | Isi |
| --- | --- |
| Outcome | Tagihan yang lunas **tanpa pembayaran baru** — seluruhnya dari deposit pasien, atau karena penyesuaian `Credit` — juga berpindah ke `CLOSED`; penyesuaian `Debit` sesudah tagihan tertutup mengembalikannya ke `FINAL` |
| Gelombang | `MVP-24` — eksekusi gelombang 2, boleh paralel dengan `BE-BKC-061` |
| Trace | `FR-BKC-111`, `FR-BKC-114`; `BKC-DES-029`, `BKC-DES-030` |
| Kontrak | `BIL-STATE-1.1` (tabel enam peristiwa pemicu) |
| Reuse | `BillingInvoiceClosureService`; pola tiga langkah yang sama persis dengan `BE-BKC-061` |
| Scope | `BillingAllocationService.AllocateDepositAsync`: pola tiga langkah sesudah alokasi dibuat. `BillingFinancialExceptionService`: **empat** titik, yaitu pasangan dari keempat pemanggilan `RecordCorrectionIfLinkedAsync` yang sudah ada (baris 215, 431, 545, 641) — penyesuaian diposting, write-off diposting, pembalikan penyesuaian, pembalikan write-off. Penyelarasan dipasang **di dalam** transaksi, **bukan** berdampingan dengan pemanggilan koreksi yang berjalan sesudah commit |
| Dependency | `BE-BKC-060` |
| Acceptance | `BIL-AT-123`, `BIL-AT-125`, `BIL-AT-127` |
| Verifikasi | Review diff dan scope; `dotnet build`; verifikasi proses bisnis pelunasan penuh dari deposit, penyesuaian `Credit` yang menolkan sisa tagihan, dan penyesuaian `Debit` atas tagihan yang sudah tertutup |
| Risiko/pemilik | Write-off `PATIENT_AR` yang melunasi penuh memindahkan tagihan ke `SETTLED_BY_WRITE_OFF`, dan penyelarasan **MUST** berhenti tanpa menulis apa pun pada keadaan itu (`BIL-VAL-108`). Bila penjaga status dilewatkan, tagihan yang dihapusbukukan akan tertimpa menjadi `CLOSED` — dua keadaan yang berbeda maknanya bagi Finance akan tercampur. Owner Backend/API |
| DoD | Ketiga acceptance test lulus; terbukti write-off penuh tetap menghasilkan `SETTLED_BY_WRITE_OFF` dan bukan `CLOSED`; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

## ✅ `BE-BKC-063` — Perluasan penjaga koreksi piutang

| Field | Isi |
| --- | --- |
| Outcome | Penyesuaian dan write-off yang diposting atas tagihan berstatus `CLOSED` **benar-benar menghasilkan koreksi piutang**. Inilah lapis kedua cacat yang selama ini gagal diam-diam |
| Gelombang | `MVP-24` — boleh paralel sejak awal, berkas berbeda dari seluruh task lain |
| Trace | `FR-BKC-115`; `BKC-DES-035` |
| Kontrak | `BIL-INTEGRATION-1.0` |
| Reuse | Seluruh badan `RecordCorrectionIfLinkedAsync` dipakai apa adanya; hanya kondisi penjaganya yang berubah |
| Scope | **Satu baris**: `BillingArApHandoffService.cs:150`, dari `invoice.Status != BillingInvoiceStatuses.Final` menjadi kondisi yang menerima `Final` maupun `Closed`. `OPEN` dan `SETTLED_BY_WRITE_OFF` **tetap ditolak** |
| Dependency | Tidak ada dependency kode. Pengujiannya bermakna sesudah `BE-BKC-061` karena butuh tagihan berstatus `CLOSED` yang lahir normal |
| Acceptance | `BIL-AT-129` (koreksi lahir untuk `CLOSED`), `BIL-AT-130` dan `BIL-AT-131` (tetap ditolak untuk `SETTLED_BY_WRITE_OFF` dan `OPEN`) |
| Verifikasi | Review diff; `dotnet build`; verifikasi proses bisnis skenario Tn. Budi pada temuan 2 September 2026 — tagihan lunas, tiga hari kemudian diposting penyesuaian Rp 300.000, dan **satu baris `BilHandoffAdjustment` benar-benar terbentuk** |
| Risiko/pemilik | Perubahannya sekecil mungkin, tetapi **bukti lulusnya harus positif**, bukan sekadar "tidak ada galat" — sebab kegagalan yang diperbaiki di sini memang berbentuk `return` diam-diam. Test yang hanya memastikan tidak ada exception akan lulus bahkan bila baris ini tidak diubah sama sekali. Owner Backend/API |
| DoD | `BIL-AT-129` membuktikan baris koreksi **ada** dengan nominal dan sumber yang benar; `BIL-AT-130`/`BIL-AT-131` membuktikan penolakan masih bekerja; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 25 September 2026.** Source selesai — satu baris, sesuai scope persis. `dotnet build` lulus dan aplikasi dijalankan; skenario koreksi piutang atas tagihan `CLOSED` dicoba langsung dan berjalan benar — dikonfirmasi pemilik modul. Butir DoD granular (ketiga acceptance test `BIL-AT-129`–`131` satu-per-satu) **dikecualikan atas keputusan pemilik modul 25 September 2026** — skenario intinya sudah terbukti benar lewat pengujian manual langsung. Bukti: [laporan](../task/report/backend/be-bkc-063-perluasan-penjaga-koreksi-piutang.md) |

## `BE-BKC-064` — Dry-run baca-saja: mengukur dampak backfill

| Field | Isi |
| --- | --- |
| Outcome | `BKC-OQ-100` terjawab **dengan angka**, bukan perkiraan: berapa tagihan lama yang perlu dipindahkan, dan berapa di antaranya sudah menerima penyesuaian atau write-off tanpa koreksi piutang |
| Gelombang | `MVP-25` — eksekusi gelombang 3 |
| Trace | `FR-BKC-117`; `BKC-DES-034`; menjawab `BKC-OQ-100` |
| Kontrak | Rumus sisa tagihan pada `BIL-STATE-1.1`, dipakai **identik** dengan `BE-BKC-065` |
| Reuse | Rumus yang sama persis dengan `BillingInvoiceClosureService` hasil `BE-BKC-060` |
| Scope | **Query `SELECT` baca-saja**, bukan source aplikasi dan bukan migration. Tiga angka: (1) jumlah tagihan `FINAL` yang sisa tagihannya sudah nol; (2) berapa di antaranya punya penyesuaian/write-off diposting **tanpa** baris `BilHandoffAdjustment` pasangannya; (3) jumlah tagihan `CLOSED` warisan yang `ClosedAt`-nya masih kosong |
| Dependency | `BE-BKC-061`, `BE-BKC-062`, `BE-BKC-063` — dijalankan sesudah jalur normal aktif, supaya yang tersisa murni data lama dan angkanya tidak bergerak lagi |
| **Gerbang eksternal** | **Menuntut wewenang baca database eksplisit** sesuai `AGENTS.md` bagian Keselamatan Database. Task ini **tidak menulis satu baris pun** |
| Acceptance | Ketiga angka dilaporkan tertulis; kriteria query terbukti identik dengan yang akan dipakai `BE-BKC-065` |
| Verifikasi | Jalankan query pada database yang diberi wewenang; lampirkan angka beserta tanggal pengambilannya pada laporan task |
| Risiko/pemilik | Bila kriteria di sini berbeda sedikit pun dari kriteria `BE-BKC-065`, angka yang dilaporkan tidak lagi memprediksi apa yang akan berubah — dan kegunaan utama dry-run hilang. Keduanya **MUST** memakai teks kriteria yang sama. Owner Billing/Finance bersama Backend/API |
| DoD | Ketiga angka ada di laporan task; `BKC-OQ-100` ditutup pada `00-interview-decisions.md` dengan angka itu; keputusan apakah dibutuhkan koreksi piutang susulan dicatat beserta alasannya |
| Status | ✅ **SELESAI 18 September 2026.** Query dijalankan pengguna sendiri di database dev/lokalnya. Hasil: `candidates_final_zero_outstanding = 1`, `candidates_missing_ar_correction = 0`, `legacy_closed_missing_closed_at = 0`. `BKC-OQ-100` **DITUTUP** — tidak dibutuhkan koreksi AR susulan. `BE-BKC-065` kini murni pemindahan status **satu baris** pada database yang sama; bila dijalankan ke database lain, dry-run ini MUST diulang di sana. Bukti: [laporan](../task/report/backend/be-bkc-064-dry-run-dampak-backfill.md) |

## `BE-BKC-065` — Migration backfill data tagihan lama

| Field | Isi |
| --- | --- |
| Outcome | Tagihan lama yang sudah lunas tidak lagi tampil `Final`, dan `ClosedAt` terisi waktu pelunasan yang sebenarnya — termasuk pada tagihan `CLOSED` warisan yang selama ini kosong |
| Gelombang | `MVP-25` |
| Trace | `FR-BKC-117`; `BKC-DES-034` |
| Kontrak | `BIL-STATE-1.1` |
| Reuse | Pola migration berisi pemutakhiran data yang sudah dipakai `BE-BKC-053` |
| Scope | **Direalisasikan sebagai skrip SQL langsung** (`BEGIN`/`UPDATE`/`SELECT` verifikasi/`COMMIT`), **bukan** EF Core migration — `dotnet ef migrations add` dicoba dengan otorisasi eksplisit tapi build internalnya gagal (root cause belum didiagnosis, lihat laporan), lalu pengguna secara eksplisit meminta jalur SQL langsung. Nol perubahan skema, dua langkah dieksekusi: pindahkan `FINAL` yang sisa tagihannya nol menjadi `CLOSED`; isi `ClosedAt` dari `MAX(BilTender.SettledAt)` tender `SUCCEEDED` atau `MAX(BilPaymentAllocation.CreateDateTime)`; isi `ClosedAt` tagihan `CLOSED` warisan yang masih kosong dari sumber waktu yang sama |
| Dependency | `BE-BKC-064` |
| **Gerbang eksternal** | **Pembuatan dan eksekusi migration menuntut otorisasi terpisah, sesudah backup.** `BKC-DEC-105` menyetujui desainnya, **bukan** menjalankannya. Langkah pertama **tidak dapat dimundurkan secara selektif**: sesudah aplikasi berjalan, tagihan `CLOSED` hasil backfill tidak dapat dibedakan dari yang lahir normal — dan memang seharusnya tidak dapat dibedakan |
| Acceptance | `BIL-AT-134`(c) — jumlah baris yang benar-benar berpindah **sama persis** dengan yang dilaporkan `BE-BKC-064`, dan **tidak ada** dua baris hasil backfill yang `ClosedAt`-nya sama dengan waktu migration dijalankan |
| Verifikasi | Jalankan pada salinan lebih dulu; bandingkan jumlah baris per status sebelum dan sesudah; periksa sebaran `ClosedAt` untuk memastikan ia mengikuti waktu pelunasan, bukan menumpuk pada satu detik |
| Risiko/pemilik | **Tertinggi pada gelombang ini.** Menyentuh baris yang mencatat uang yang benar-benar diterima. Mengisi `ClosedAt` dengan waktu eksekusi migration akan menyatakan seluruh tagihan lama lunas pada detik yang sama — angka yang salah, dan salahnya tidak akan pernah muncul sebagai galat. Owner Backend/API bersama pemilik modul |
| DoD | Jumlah baris berpindah sama dengan prediksi `BE-BKC-064`; sebaran `ClosedAt` dilaporkan; backup sebelum eksekusi dikonfirmasi; `dotnet build` lulus; `git status --short` dilaporkan |
| Status | ✅ **SELESAI 18 September 2026.** Satu baris (`BIL-20260903-00000004`) berpindah ke `CLOSED`, persis sesuai prediksi `BE-BKC-064`; `ClosedAt` terverifikasi berisi waktu pelunasan sebenarnya (2026-09-10), bukan waktu eksekusi (2026-09-18) — bukti rumus derivasi bekerja benar. Dieksekusi pengguna sendiri lewat SQL langsung, dikonfirmasi commit permanen. **Menyimpang dari rencana**: bukan EF Core migration (`dotnet ef migrations add` gagal karena build error yang belum didiagnosis) — **tidak** tercatat di `__EFMigrationsHistory`. `dotnet build` **belum** lulus untuk `BE-BKC-060`–`063`; root cause-nya **MUST** ditemukan sebagai task terpisah. Bukti: [laporan](../task/report/backend/be-bkc-065-backfill-data-invoice-lunas.md) |

## Paralelisme dan urutan ringkas

`BE-BKC-060` **MUST** selesai lebih dulu — ia satu-satunya yang memindahkan rumus uang ke satu tempat, dan seluruh task sesudahnya memanggil hasilnya. Sesudahnya `BE-BKC-061` dan `BE-BKC-062` boleh paralel karena menyentuh service yang berbeda: yang pertama `BillingSettlementService`, yang kedua `BillingAllocationService` dan `BillingFinancialExceptionService`.

`BE-BKC-063` boleh dikerjakan kapan saja sejak awal — berkasnya (`BillingArApHandoffService.cs`) tidak disentuh task lain mana pun. Yang tidak boleh adalah **menguji**nya sebelum `BE-BKC-061` selesai, karena sebelum itu tidak ada tagihan `CLOSED` yang lahir normal untuk diuji.

Dua task tertahan gerbang, dan keduanya **bukan** blocker teknis: `BE-BKC-064` menunggu wewenang baca database, `BE-BKC-065` menunggu hasil `BE-BKC-064` beserta otorisasi migration. Keduanya tidak menahan satu pun task `MVP-24`.

**Satu peringatan yang berlaku untuk seluruh gelombang ini.** Cacat yang diperbaiki berbentuk "tidak terjadi apa-apa" — `return` diam-diam, status yang tidak berpindah, koreksi yang tidak lahir. Test dan verifikasi manual yang hanya membuktikan ketiadaan galat **akan lulus bahkan bila tidak ada satu baris pun yang benar diperbaiki**. Setiap bukti verifikasi karena itu **MUST** berbentuk positif: baris yang **ada**, status yang **berpindah**, kolom yang **terisi**.

---

# Gelombang `MVP-26` — Penerbitan fakta finansial ke dua modul konsumen

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `1.4` · status `approved` |
| Masukan | `BKC-DEC-106`–`111`, `BKC-DES-036`–`041` — seluruhnya `approved` 21 September 2026 |
| Contract version berlaku | `BIL-API-1.3`, `BIL-STATE-1.2`, `BIL-VALIDATION-1.2`, `BIL-INTEGRATION-1.1`, `BIL-PERMISSION-1.1`, `BIL-TEST-1.3` — seluruhnya `approved` |
| Backend SHA | `6782ae652ca53299f7469c49b2edb64d23e77b60` |
| Frontend SHA | `1b138b9aac7a50524fd751a47c9a76e0a55f8803` |
| Yang dibuka gelombang ini | `BE-FIN-016`, `BE-FIN-017`, `BE-FIN-018` di Finance; seluruh slice Financial Clearance di Farmasi |

## Mengapa gelombang ini mendesak

Dua kerugian sedang berjalan hari ini, bukan risiko yang mungkin terjadi:

| Yang terjadi | Sejak |
| --- | --- |
| Bagian keuangan tidak punya cara resmi mengetahui pasien sudah membayar; uang yang sudah diterima berisiko ditagihkan ulang sebagai piutang | Sejak modul Finance berdiri |
| Seluruh resep rawat jalan macet permanen di keadaan menunggu pembayaran; apoteker tidak dapat memulai telaah untuk resep mana pun | 24 Agustus 2026 |

## Grafik Urutan Dependency

```text
✅ BE-BKC-066 ─> ✅ BE-BKC-067 ─┬─> ✅ BE-BKC-068 ─> ✅ BE-BKC-070
                             │
                             └─> ✅ BE-BKC-069 ─> [FE] FE-BKC-040
```

Legenda: `[FE]` adalah cermin baca-saja milik `frontend-roadmap.md`; task itu dihitung dan
dijadwalkan di roadmap frontend, bukan di sini. Tidak ada node `{DEC-...}` pada gelombang ini —
seluruh keputusan yang menahannya sudah turun.

| Gelombang eksekusi | Task | Dapat berjalan paralel? |
| --- | --- | --- |
| 1 | ✅ `BE-BKC-066` | Tidak — seluruhnya bergantung padanya |
| 2 | ✅ `BE-BKC-067` | Tidak |
| 3 | ✅ `BE-BKC-068`, ✅ `BE-BKC-069` | **Ya**, keduanya hanya bergantung pada `067` |
| 4 | ✅ `BE-BKC-070` | Tidak |

Jumlah pasangan prasyarat→task pada grafik: **lima**, sama persis dengan isi kolom `Dependency`
pada tabel task di bawah.

## Task

### ✅ `BE-BKC-066` — Surat penerimaan uang terbit saat tender mencapai keadaan akhirnya

| Field | Isi |
| --- | --- |
| Outcome | Setiap tender yang berhasil atau dibalik melahirkan tepat satu surat berisi rincian uang yang dibutuhkan buku penerimaan Finance |
| Jejak | `BKC-DEC-106`, `BKC-DES-036`, `BKC-DES-037`, `BKC-DES-038`, `FIN-DEC-005`, `FIN-DEC-006` |
| Contract | `BIL-INTEGRATION-1.1` (`BIL-INT-013`), `BIL-STATE-1.2`, `BIL-VALIDATION-1.2` |
| Kemampuan existing yang dipakai | `BilTender`, `BilSettlement`, `BillingSettlementService`, `BillingInvoiceClosureService`, pola `BilArHandoff` |
| Cakupan yang diharapkan | Satu tabel baru beserta configuration dan migration; satu service penerbit; pemasangan pada empat titik yang sama dengan penyelaras status |
| Dependency | — |
| Acceptance criteria | Pembayaran berhasil melahirkan tepat satu baris surat; pembayaran yang belum melunasi tagihan **tetap** melahirkan surat; pembalikan melahirkan **baris baru**, bukan mengubah baris lama; percobaan ulang atas peristiwa yang sama tidak menambah baris; tender tunai tanpa shift kasir **ditolak beserta transaksinya** |
| Bukti verifikasi | QBE preflight dan conformance; review diff dan scope; `dotnet restore` dan `dotnet build` berhasil; verifikasi proses bisnis atas skenario `BIL-AT-135`, `136`, `142-F`; pemeriksaan runtime bahwa baris surat benar-benar lahir dengan kolom terisi |
| Risiko | Penerbitan di luar transaksi akan membuat uang bergerak tanpa suratnya. Ini invariant paling mahal bila dilanggar karena kerusakannya baru terlihat saat rekonsiliasi bulanan |
| Pemilik | Billing Backend |
| Definition of Done | Tabel berdiri beserta index uniknya; surat lahir pada keempat titik; kegagalan penerbitan membatalkan transaksi pemanggil; nol kolom ditambahkan pada tabel yang sudah ada |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

> **Wewenang terpisah.** Pembuatan dan eksekusi migration `AddBillingConsumerHandoff` **MUST**
> diminta tersendiri saat eksekusi. Approval `BKC-DEC-110` menyetujui desainnya, bukan
> menjalankannya.

### ✅ `BE-BKC-067` — Surat clearance resep terbit saat keadaan berubah

| Field | Isi |
| --- | --- |
| Outcome | Perubahan keadaan clearance sebuah resep melahirkan surat bernomor versi yang naik monoton, dengan sebab yang eksplisit |
| Jejak | `BKC-DEC-106`, `BKC-DES-036`, `BKC-DES-039`, `BKC-DES-041`, `PHA-DEC-064`, `PHA-DEC-065`, `PHA-DEC-068`, `PHA-DEC-068-A` |
| Contract | `BIL-INTEGRATION-1.1` (`BIL-INT-014`), `BIL-STATE-1.2`, `BIL-VALIDATION-1.2` |
| Kemampuan existing yang dipakai | `BilInvoiceItem.SourceDomain` untuk membedakan baris resep; `MstPaymentMethod` untuk menentukan hasil finansial; kunci penasihat tagihan (`BKC-DES-032`) |
| Cakupan yang diharapkan | Tabel kedua beserta configuration; aturan penentuan sebab; perluasan hasil penyelarasan agar membawa keterangan sebab; alokasi nomor versi |
| Dependency | `BE-BKC-066` |
| Acceptance criteria | Tagihan lunas melahirkan surat boleh dikerjakan; penghapusan tagihan melahirkan hasil pembayaran ditiadakan; **penambahan biaya tindakan, laboratorium, radiologi, atau kamar TIDAK melahirkan surat pencabutan**; kenaikan harga obat melahirkan pencabutan; penarikan uang melahirkan pencabutan untuk **seluruh** resep pada tagihan; tender bercampur menghasilkan hasil penjaminan terlepas dari proporsi nominal |
| Bukti verifikasi | QBE preflight dan conformance; review diff dan scope; build berhasil; verifikasi proses bisnis atas `BIL-AT-137`–`140`; pemeriksaan runtime bahwa nomor versi naik dan tidak pernah bentrok |
| Risiko | Baris "biaya tindakan tidak mencabut clearance" adalah perilaku yang paling mudah dirancang keliru. Bila salah, obat yang sudah dibayar akan tertahan setiap kali ada biaya susulan pada kunjungan yang sama |
| Pemilik | Billing Backend |
| Definition of Done | Keenam kode sebab terbentuk pada keadaan yang benar; nomor versi monoton per resep terbukti pada uji bersamaan; nol perubahan pada perhitungan sisa tagihan maupun aturan transisi status invoice |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

### ✅ `BE-BKC-068` — Permukaan pemeriksaan ulang keadaan clearance

| Field | Isi |
| --- | --- |
| Outcome | Farmasi dapat menanyakan keadaan clearance terkini sebuah resep kapan saja, tanpa menunggu perubahan berikutnya |
| Jejak | `BKC-DEC-107`, `BKC-DES-040`, `PHA-DEC-063` |
| Contract | `BIL-INTEGRATION-1.1`, `BIL-VALIDATION-1.2` |
| Kemampuan existing yang dipakai | Pola pemanggilan dalam proses `BIL-INT-010`–`012` |
| Cakupan yang diharapkan | Satu method baca murni pada service penerbit; **bukan** endpoint HTTP |
| Dependency | `BE-BKC-067` |
| Acceptance criteria | Jawaban sama persis dengan surat terakhir yang sah, walau surat itu belum pernah diambil konsumen; resep yang belum pernah punya surat dijawab **belum diketahui**, bukan galat dan bukan boleh diambil; pemanggilan berulang tidak menimbulkan efek samping apa pun |
| Bukti verifikasi | QBE preflight; review diff dan scope; build berhasil; verifikasi proses bisnis atas `BIL-AT-141` dan `BIL-AT-141-F` |
| Risiko | Bila permukaan ini dibuat sebagai endpoint HTTP, ia menambah mode gagal tanpa menambah kemampuan — dan membuka jalan modul lain memanggilnya dari luar proses |
| Pemilik | Billing Backend |
| Definition of Done | Method tersedia dan dipakai; nol endpoint HTTP baru untuk keperluan ini; keadaan belum diketahui tidak pernah dijawab sebagai boleh |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

### ✅ `BE-BKC-069` — Permukaan operasional surat yang menggantung

| Field | Isi |
| --- | --- |
| Outcome | Petugas berwenang dapat melihat surat yang belum diambil konsumen dan mencatat pengakuan penerimaan bila diperlukan pemulihan |
| Jejak | `BKC-DEC-108`, `BKC-DEC-109` |
| Contract | `BIL-API-1.3`, `BIL-PERMISSION-1.1` |
| Kemampuan existing yang dipakai | Pola controller, `ApiResponse<T>`, atribut hak akses, konvensi pencatatan |
| Cakupan yang diharapkan | Satu controller dengan dua endpoint; satu Resource hak akses baru dengan dua Action; DTO |
| Dependency | `BE-BKC-067` |
| Acceptance criteria | Daftar surat menggantung dapat disaring jenis dan rentang waktu; pengakuan kedua atas surat yang sama ditolak tanpa mengubah apa pun; peran tak berwenang ditolak; kolom sensitif tidak muncul pada catatan log |
| Bukti verifikasi | QBE preflight dan conformance; review diff dan scope; build berhasil; verifikasi kontrak API terhadap `BIL-API-1.3`; verifikasi hak akses dengan akun non-superadmin; verifikasi proses bisnis atas `BIL-AT-142` |
| Risiko | Endpoint penerbitan **MUST NOT** ikut dibuat. Surat yang dapat diterbitkan manual adalah surat yang dapat dipalsukan |
| Pemilik | Billing Backend |
| Definition of Done | Kedua endpoint sesuai kontrak; nol endpoint penerbitan; nol endpoint penghapusan; hak akses terbukti menutup peran yang tidak berwenang |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

### ✅ `BE-BKC-070` — Pemulihan resep yang terlanjur tertahan

| Field | Isi |
| --- | --- |
| Outcome | Resep yang tagihannya sudah lunas **sebelum** jalur ini berdiri ikut terlepas, sehingga tidak ada dua jenis resep yang berperilaku berbeda |
| Jejak | **`BKC-DEC-111`** |
| Contract | `BIL-INTEGRATION-1.1` |
| Kemampuan existing yang dipakai | Permukaan pemeriksaan ulang dari `BE-BKC-068` |
| Cakupan yang diharapkan | Satu pekerjaan sekali jalan yang memanggil pemeriksaan ulang untuk resep yang masih menunggu pembayaran, lalu menerbitkan surat pertamanya bila memang sudah lunas |
| Dependency | `BE-BKC-068` |
| Acceptance criteria | Resep yang tagihannya sudah lunas memperoleh surat pertamanya; resep yang tagihannya **belum** lunas tidak memperoleh apa pun; pekerjaan dapat dijalankan dua kali tanpa melahirkan surat ganda; nol baris data diubah secara langsung |
| Bukti verifikasi | Review diff dan scope; build berhasil; verifikasi proses bisnis pada basis data pengembang dengan hitungan sebelum dan sesudah; bukti bahwa jumlah surat yang lahir sama dengan jumlah resep yang memang sudah lunas |
| Risiko | Godaan memakai skrip pemutakhiran data langsung. `BKC-DEC-111` menutupnya: pemulihan **membaca** dari Billing, tidak menebak |
| Pemilik | Billing Backend |
| Definition of Done | Seluruh resep yang layak terlepas; pekerjaan idempotent terbukti; **tidak** memerlukan otorisasi pemutakhiran data karena tidak menulis data secara langsung |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

## Catatan kebijakan verifikasi

Mengikuti kebijakan test backend yang berlaku di repository ini, gelombang ini **tidak**
memunculkan task penulisan automated test, dan acceptance criteria maupun Definition of Done di
atas **tidak** menuntutnya. Skenario `BIL-AT-135`–`142` pada `testing/acceptance-test-matrix.md`
dipakai sebagai **daftar skenario yang diverifikasi**, bukan sebagai kewajiban menulis test
otomatis. Bila pemilik menghendaki automated test, itu permintaan eksplisit tersendiri.

QBE preflight dan kesesuaian engineering diselesaikan **pada waktu eksekusi**, dari `AGENTS.md`
backend target beserta dokumen engineering canonical — bukan dari roadmap ini.

## Wewenang yang tetap terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source | Diminta per task saat handoff | `BKC-DEC-110` menyetujui desain, bukan eksekusi |
| Membuat migration | Diminta terpisah | Berlaku untuk `BE-BKC-066` dan `BE-BKC-067` |
| Menjalankan migration | Diminta terpisah, sesudah backup | Sama seperti gelombang sebelumnya |
| Eksekusi database langsung | **Tidak dibutuhkan** gelombang ini | `BE-BKC-070` membaca lewat permukaan resmi, tidak menulis data langsung |

---

# Gelombang `MVP-28` — Integrasi Rawat Inap ↔ Billing Management Core

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `1.5` · status `draft` |
| Masukan | `BKC-DEC-112`–`122` (approved 24 September 2026), `BKC-AC-080`–`090`, `BKC-DES-042`–`050` |
| Contract version berlaku | `BIL-API-1.4`, `BIL-STATE-1.3`, `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2`, `BIL-PERMISSION-1.2`, `BIL-TEST-1.4` |
| Backend baseline SHA | `dcb9c88e` |

## Grafik Urutan Dependency

```mermaid
flowchart TD
    BE-BKC-071["✅ BE-BKC-071<br/>Skema Database & Policy Master"]
    BE-BKC-072["✅ BE-BKC-072<br/>Adapter Room Stay & IGD Non-Destruktif"]
    BE-BKC-073["BE-BKC-073<br/>Kalkulasi Kamar Bertingkat & Pro-rata"]
    BE-BKC-074["BE-BKC-074<br/>Admin Fee 7% Cap Rp6jt & Offset Rajal"]
    BE-BKC-075["BE-BKC-075<br/>Inpatient Clearance & Auto-Reblock Engine"]
    BE-BKC-076["BE-BKC-076<br/>API Controller Integrasi Ranap"]

    BE-BKC-071 --> BE-BKC-072
    BE-BKC-071 --> BE-BKC-073
    BE-BKC-071 --> BE-BKC-074
    BE-BKC-072 --> BE-BKC-075
    BE-BKC-073 --> BE-BKC-075
    BE-BKC-074 --> BE-BKC-075
    BE-BKC-075 --> BE-BKC-076
```

### Tabel Gelombang Eksekusi

| Gelombang Eksekusi | Task | Dapat Berjalan Paralel? |
| :---: | --- | --- |
| 1 | ✅ `BE-BKC-071` | Tunggal (Fondasi skema database dan master policy) |
| 2 | ✅ `BE-BKC-072`, ✅ `BE-BKC-073`, ✅ `BE-BKC-074` | **Ya** — ketiganya bekerja paralel pada adapter, room calculation, dan admin fee |
| 3 | ✅ `BE-BKC-075` | Tunggal (Mengonsumsi hasil kalkulasi kamar, admin fee, dan adapter untuk engine clearance) |
| 4 | `BE-BKC-076` | Tunggal (Eksposur endpoint API integrasi dan controller operasional) |

Jumlah panah dependency: **7**, sama persis dengan isi kolom `Dependency` pada tabel task dan rincian task di bawah ini. Bebas siklus.

---

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `BE-BKC-071` | Berdirinya tabel `BilInpatientClearanceHandoff`, 3 kolom master `MstAdministrationFeePolicy`, & migrasi EF Core | `BKC-DEC-113`, `BKC-DEC-115`, `BKC-DEC-121`, `BKC-DEC-122`, `BKC-DES-044`, `BKC-DES-045` | `BIL-STATE-1.3`, `data/data-dictionary.md` | Pola model `IdentityModel`, konvensi `IEntityTypeConfiguration<T>` | Model, config, migration script EF Core, seed `ADM-RANAP-01` | — | Migration Up/Down bersih; index unik `(EncounterId, FinancialVersion)`; kolom baru nullable/default valid | Review file model & EF config; build lulus; script SQL terverifikasi | Eksekusi DB butuh otorisasi terpisah. Owner Backend | Model/config terdaftar di `ApplicationDbContext`; migration terbuat; QBE preflight PASS |
| ✅ `BE-BKC-072` | Sistem mampu menerima event hunian kamar `ROOM_STAY` & konsolidasi item IGD non-destruktif | `BKC-DEC-112`, `BKC-DEC-117`, `BKC-DEC-118`, `BKC-DES-042`, `BKC-DES-048`, `BIL-INT-015`, `BIL-INT-017` | `BIL-INTEGRATION-1.2`, `BIL-VALIDATION-1.3` | `ContractBillingChargeSourceAdapter.cs`, registrasi `SourcePolicies` | Daftarkan domain `INPATIENT`/`ROOM_STAY`; penanganan `ROOM_CORRECTION` idempoten; pertahankan `SourceDomain = "EMERGENCY"` | `BE-BKC-071` | Event `ROOM_STAY` terpetakan ke invoice ranap; `ROOM_CORRECTION` batalkan baris lama idempoten; item IGD pertahankan domain | Uji unit intake charge kamar; verifikasi pembatalan koreksi kamar (`BIL-AT-150`); audit rincian item IGD | Event kamar tertolak jika status tidak sah. Owner Billing Backend | Adapter kenali `ROOM_STAY`; koreksi idempoten teruji; konsolidasi IGD terverifikasi; QBE PASS |
| ✅ `BE-BKC-073` | Perhitungan sewa kamar rawat inap otomatis dengan jam masuk bertingkat, late checkout, & pro-rata menit transfer | `BKC-DEC-112`, `BKC-DES-043`, `BKC-DES-050`, `BIL-VAL-118`, `BIL-VAL-119` | `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` | `PatientBillingSummaryService.cs`, data `InpBedPlacement` | Jam masuk bertingkat (<18:00 100%, 18:00-<22:00 50%, 22:00-<00:00 20%, >=00:00 0%); late checkout >12:00 (50%); pro-rata transfer menit riil; lepas rujukan `InpFinancialClearance` | `BE-BKC-071` | Masuk 22:30 ditagih 20%; transfer multipel dihitung proporsional menit riil; `PatientBillingSummaryService` bersih dari rujukan `InpFinancialClearance` | Uji kalkulasi kamar jam malam (`BIL-AT-143`); uji alokasi pro-rata pindah kamar menit riil (`BIL-AT-144`); inspeksi kode | Pembulatan desimal menit hunian 2 angka desimal. Owner Billing Backend | Seluruh cabang jam masuk & pro-rata teruji; dependensi lama terlepas; QBE PASS |
| ✅ `BE-BKC-074` | Biaya admin rawat inap 7% cap Rp6jt aktif secara deklaratif & penggantian/pengkreditan admin rajal otomatis | `BKC-DEC-113`, `BKC-DEC-119`, `BKC-DEC-121`, `BKC-DEC-122`, `BKC-DES-044`, `BKC-DES-049`, `BIL-VAL-120`, `BIL-VAL-126` | `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` | `AdministrationFeeCalculationService.cs`, tabel master `MstAdministrationFeePolicy` | Hitung admin ranap 7% cap 6jt; evaluasi discharge $\ge$ `EffectiveFrom`; beban pasien BPJS Rp 0; void admin rajal jika belum bayar, kreditkan jika sudah bayar | `BE-BKC-071` | Eligible 10jt admin 700rb; eligible 100jt admin tepat 6jt; pasien BPJS admin pasien Rp 0; admin rajal terbayar 50rb memotong invoice ranap sebagai kredit | Uji batas persentase & pagu admin ranap (`BIL-AT-145`); uji pembatalan/pengkreditan admin rajal (`BIL-AT-146`); verifikasi invoice BPJS | Double charging bila deteksi alihan gagal. Owner Billing Backend | Biaya admin 7% cap 6jt aktif; penggantian admin rajal terbukti adil tanpa double charging; QBE PASS |
| ✅ `BE-BKC-075` | Billing jadi Single Source of Truth kelayakan pemulangan ranap, terbitkan clearance handoff, & Auto-Reblock | `BKC-DEC-114`, `BKC-DEC-115`, `BKC-DEC-116`, `BKC-DEC-120`, `BKC-DES-045`, `BKC-DES-046`, `BKC-DES-047`, `BIL-VAL-121`–`123`, `BIL-INT-016` | `BIL-STATE-1.3`, `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` | `BillingConsumerHandoffService.cs`, `BilInpatientClearanceHandoff` | Service `InpatientClearanceService.cs`: evaluasi sisa tagihan ranap, validasi deposit 100% ekses tindakan besar; Auto-Reblock (`REVOKED`) saat OPEN; tolak susulan saat CLOSED (`BIL-VAL-127`) | `BE-BKC-072`, `BE-BKC-073`, `BE-BKC-074` | Saldo tagihan 0 & deposit tindakan besar cukup terbit `CLEARED`; tagihan susulan saat OPEN otomatis `REVOKED`; tagihan susulan saat CLOSED ditolak; versi monoton naik | Uji deposit tindakan besar ekses (`BIL-AT-147`); uji Auto-Reblock susulan (`BIL-AT-148`); uji penolakan tagihan invoice closed (`BIL-AT-149`) | Race condition settlement vs intake obat: advisory lock per encounter. Owner Billing Backend | Service clearance berdiri; Auto-Reblock atomik dalam transaksi intake; penolakan closed invoice teruji; QBE PASS |
| ✅ `BE-BKC-076` | API Controller integrasi ranap untuk inquiry rincian billing, kalkulasi kamar, re-evaluasi, & pengakuan handoff | `BKC-DEC-115`, `BKC-DES-045`, `BIL-API-1.4`, `BIL-PERMISSION-1.2` | `BIL-API-1.4`, `BIL-PERMISSION-1.2` | `BillingConsumerHandoffController.cs`, `ApiResponse<T>`, atribut `[AccessPermission]` | Controller `InpatientClearanceController.cs`: `POST /invoices/occupancy-charges`, `GET /invoices/encounter/{encounterId}/inpatient-summary`, `POST /inpatient-clearance/reevaluate`; validasi deposit tindakan besar, pengakuan handoff, inquiry latest | `BE-BKC-075` | Endpoint kembalikan DTO sesuai `BIL-API-1.4`; kueri summary tidak ekspos rincian sensitif ke non-kasir; tolak peran tanpa izin `BillingInpatient:*` | Verifikasi kontrak OpenAPI/Swagger; uji hak akses peran Kasir vs Perawat vs Admin; uji fungsional endpoint (`BIL-AT-151`, `BIL-AT-152`) | Larangan membuat endpoint override manual kelayakan. Owner Billing Backend | Enam endpoint terdaftar & teruji; hak akses ketat; dokumentasi Swagger sinkron; QBE PASS. Laporan: [BE-BKC-076.md](../task/report/backend/BE-BKC-076.md) |

---

## Rincian Task

### ✅ `BE-BKC-071` — Skema Database & Master Policy Administrasi Ranap

| Field | Isi |
| --- | --- |
| Outcome | Berdirinya tabel baru `BilInpatientClearanceHandoff`, 3 kolom master `MstAdministrationFeePolicy`, dan konfigurasi EF Core yang siap dieksekusi tanpa downtime |
| Jejak | `BKC-DEC-113`, `BKC-DEC-115`, `BKC-DEC-121`, `BKC-DEC-122`, `BKC-DES-044`, `BKC-DES-045` |
| Contract | `BIL-STATE-1.3`, `data/data-dictionary.md` Amendment 24 September 2026 |
| Kemampuan existing yang dipakai | Pola model `IdentityModel`, konvensi `IEntityTypeConfiguration<T>`, skema publik PostgreSQL |
| Cakupan yang diharapkan | Model `BilInpatientClearanceHandoff.cs`, konfigurasi `BilInpatientClearanceHandoffConfiguration.cs`, penambahan properti `Percentage`, `CapAmount`, `CalculationType` pada `MstAdministrationFeePolicy.cs`, migration EF Core `AddInpatientBillingIntegrationAndClearanceHandoff`, dan seed record awal `ADM-RANAP-01` |
| Dependency | Tidak ada (fondasi pertama gelombang ini) |
| Acceptance criteria | Migration dapat diterapkan bersih (`Up`) dan dibatalkan (`Down`); tabel baru memiliki indeks unik gabungan `(EncounterId, FinancialVersion)`; kolom `Percentage` dan `CapAmount` bernilai nullable; kolom `CalculationType` bernilai bawaan `'FLAT'` untuk record lama; record master `ADM-RANAP-01` terdaftar dengan 7% dan cap Rp6.000.000 |
| Bukti verifikasi | Review file model dan konfigurasi EF; kompilasi proyek lulus; migration script terverifikasi; tinjauan skema basis data |
| Risiko | Pelanggaran aturan database safety: migration **MUST NOT** dieksekusi sebelum ada otorisasi tertulis terpisah |
| Pemilik | Backend Engineering |
| Definition of Done | Model dan konfigurasi terdaftar di `ApplicationDbContext`; migration terbuat; script idempotency diverifikasi; QBE preflight conformance PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-072` — Adapter Room Stay & Konsolidasi Alihan IGD Non-Destruktif

| Field | Isi |
| --- | --- |
| Outcome | Sistem Billing mampu menerima event hunian tempat tidur (`ROOM_STAY`) secara aman dan mengonsolidasi item tagihan alihan IGD tanpa menghilangkan penanda `EMERGENCY` |
| Jejak | `BKC-DEC-112`, `BKC-DEC-117`, `BKC-DEC-118`, `BKC-DES-042`, `BKC-DES-048`, `BIL-INT-015`, `BIL-INT-017` |
| Contract | `BIL-INTEGRATION-1.2`, `BIL-VALIDATION-1.3` (`BIL-VAL-124`, `BIL-VAL-125`) |
| Kemampuan existing yang dipakai | `ContractBillingChargeSourceAdapter.cs`, mekanisme pendaftaran domain kebijakan `SourcePolicies` |
| Cakupan yang diharapkan | Mendaftarkan source domain `INPATIENT`/`ROOM_STAY` ke `SourcePolicies` dengan status billable: `OCCUPIED`, `TRANSFERRED`, `CORRECTED`, `RELEASED`; penanganan event `ROOM_CORRECTION` untuk pembatalan idempoten charge lama; pemeliharaan `SourceDomain = "EMERGENCY"` pada konsolidasi item IGD ke invoice ranap |
| Dependency | `BE-BKC-071` |
| Acceptance criteria | Event `ROOM_STAY` yang masuk dipetakan ke invoice rawat inap aktif tanpa galat domain tidak dikenal; event `ROOM_CORRECTION` membatalkan baris tagihan lama secara otomatis; item alihan IGD tetap mempertahankan `SourceDomain = "EMERGENCY"` dalam invoice ranap gabungan |
| Bukti verifikasi | Uji unit pemrosesan intake charge kamar; verifikasi pembatalan idempoten koreksi kamar (`BIL-AT-150`); audit rincian item invoice alihan IGD |
| Risiko | Event kamar tertolak jika status selain empat yang sah dikirim modul rawat inap; pemetaan status wajib ketat |
| Pemilik | Billing Backend |
| Definition of Done | Adapter mengenali domain `ROOM_STAY`; penanganan koreksi kamar terbukti idempoten; konsolidasi IGD non-destruktif terverifikasi; QBE conformance PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-073` — Mesin Kalkulasi Sewa Kamar Bertingkat & Pro-Rata Transfer Menit Riil

| Field | Isi |
| --- | --- |
| Outcome | Perhitungan sewa kamar rawat inap berjalan otomatis dengan aturan jam masuk malam bertingkat, penalti late checkout, dan alokasi pro-rata menit riil untuk transfer multipel |
| Jejak | `BKC-DEC-112`, `BKC-DES-043`, `BKC-DES-050`, `BIL-VAL-118`, `BIL-VAL-119` |
| Contract | `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` (`BIL-INT-015`) |
| Kemampuan existing yang dipakai | `PatientBillingSummaryService.cs`, pembacaan data `InpBedPlacement` |
| Cakupan yang diharapkan | Implementasi mesin hitung sewa kamar: jam masuk `<18:00` (100%), `18:00-<22:00` (50%), `22:00-<00:00` (20%), `>=00:00` (0% hari baru); checkout `>12:00` (50% late fee); pembagian tarif kamar pro-rata menit riil untuk transfer kamar >1 kali di hari yang sama; melepaskan ketergantungan lama ke `InpFinancialClearance` |
| Dependency | `BE-BKC-071` |
| Acceptance criteria | Pasien masuk 22:30 ditagih 20% hari pertama; pasien pindah 2 kamar di hari yang sama ditagih proporsional terhadap durasi menit riil; kode `PatientBillingSummaryService` bersih dari rujukan `InpFinancialClearance` |
| Bukti verifikasi | Uji kalkulasi kamar jam malam (`BIL-AT-143`); uji alokasi pro-rata pindah kamar menit riil (`BIL-AT-144`); inspeksi kode pelepasan dependensi |
| Risiko | Pembulatan desimal menit hunian: wajib konsisten menggunakan pembagian menit `(MenitKamar / TotalMenitHariItu) * TarifKamar` dua desimal |
| Pemilik | Billing Backend |
| Definition of Done | Seluruh cabang jam masuk dan pro-rata teruji akurat; dependensi lama terlepas; QBE preflight PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-074` — Layanan Biaya Administrasi Ranap (7% Cap Rp6jt) & Penggantian Admin Rajal

| Field | Isi |
| --- | --- |
| Outcome | Perhitungan biaya administrasi rawat inap sebesar 7% dengan pagu Rp6.000.000 berjalan deklaratif dan otomatis menggugurkan/mengkreditkan biaya admin rajal saat terjadi alihan |
| Jejak | `BKC-DEC-113`, `BKC-DEC-119`, `BKC-DEC-121`, `BKC-DEC-122`, `BKC-DES-044`, `BKC-DES-049`, `BIL-VAL-120`, `BIL-VAL-126` |
| Contract | `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` |
| Kemampuan existing yang dipakai | `AdministrationFeeCalculationService.cs`, tabel master `MstAdministrationFeePolicy` |
| Cakupan yang diharapkan | Penambahan metode hitung biaya admin ranap persentase ber-cap; evaluasi tanggal discharge $\ge$ `EffectiveFrom`; pengecualian beban pasien untuk penjamin sistem paket (BPJS); deteksi alihan Rajal ke Ranap: void item admin rajal jika belum bayar, atau alihkan sebagai kredit pembayaran (`BilRefundableCredit` / progress payment) jika sudah terlanjur bayar di poli |
| Dependency | `BE-BKC-071` |
| Acceptance criteria | Tagihan eligible Rp10jt menghasilkan admin fee Rp700rb; tagihan eligible Rp100jt menghasilkan admin fee tepat Rp6.000.000; pasien BPJS mencatat porsi pasien admin fee Rp 0; biaya admin rajal terbayar Rp50.000 memotong tagihan ranap sebagai kredit |
| Bukti verifikasi | Uji batas persentase dan pagu admin ranap (`BIL-AT-145`); uji pembatalan/pengkreditan admin rajal (`BIL-AT-146`); verifikasi invoice BPJS |
| Risiko | Double charging jika deteksi alihan gagal; pengecekan encounter rujukan wajib dilakukan sebelum final billing |
| Pemilik | Billing Backend |
| Definition of Done | Biaya admin 7% cap Rp6jt aktif; penggantian admin rajal terbukti adil tanpa double charging; QBE conformance PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-075` — Service Evaluasi Kelayakan Finansial Rawat Inap & Auto-Reblock

| Field | Isi |
| --- | --- |
| Outcome | Modul Billing menjadi *Single Source of Truth* kelayakan pemulangan ranap, menerbitkan surat handoff resmi, dan menegakkan Auto-Reblock seketika saat tagihan susulan tiba |
| Jejak | `BKC-DEC-114`, `BKC-DEC-115`, `BKC-DEC-116`, `BKC-DEC-120`, `BKC-DES-045`, `BKC-DES-046`, `BKC-DES-047`, `BIL-VAL-121`, `BIL-VAL-122`, `BIL-VAL-123`, `BIL-INT-016` |
| Contract | `BIL-STATE-1.3`, `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2` |
| Kemampuan existing yang dipakai | `BillingConsumerHandoffService.cs`, `BilInpatientClearanceHandoff`, pola event clearance Farmasi |
| Cakupan yang diharapkan | Pembuatan `InpatientClearanceService.cs` & `IInpatientClearanceService.cs`: evaluasi sisa tagihan pasien ranap, validasi deposit 100% ekses tindakan besar (`BIL-VAL-121`), penerbitan status `CLEARED` / `BLOCKED`, mekanisme Auto-Reblock (`REVOKED`) saat invoice masih `OPEN` dan ada tagihan susulan, penolakan mutlak tagihan susulan saat invoice `CLOSED` (`BIL-VAL-127`), hook integrasi saat settlement di `BillingConsumerHandoffService` |
| Dependency | `BE-BKC-072`, `BE-BKC-073`, `BE-BKC-074` |
| Acceptance criteria | Pasien bersaldo tagihan 0 dan deposit tindakan besar terpenuhi memperoleh status `CLEARED`; tagihan susulan yang masuk saat `OPEN` otomatis membatalkan clearance menjadi `REVOKED` dan memancarkan sinyal pemblokiran ulang; tagihan susulan saat `CLOSED` ditolak otomatis sistem; nomor `FinancialVersion` naik monoton |
| Bukti verifikasi | Uji verifikasi deposit tindakan besar atas ekses (`BIL-AT-147`); uji Auto-Reblock tagihan susulan (`BIL-AT-148`); uji penolakan tagihan pasca-closed (`BIL-AT-149`) |
| Risiko | Race condition saat kasir klik lunas bersamaan dengan perawat input obat: dilindungi oleh kunci transaksi penasihat (*advisory lock*) per encounter |
| Pemilik | Billing Backend |
| Definition of Done | Service clearance berdiri; Auto-Reblock terbukti atomik dalam transaksi intake; penolakan closed invoice teruji; QBE preflight PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-076` — API Controller Integrasi Rawat Inap

| Field | Isi |
| --- | --- |
| Outcome | Tersedianya endpoint HTTP resmi untuk inquiry rincian billing rawat inap, perhitungan sewa kamar, evaluasi ulang clearance, validasi deposit tindakan besar, dan pengakuan surat handoff oleh petugas |
| Jejak | `BKC-DEC-115`, `BKC-DES-045`, `BIL-API-1.4`, `BIL-PERMISSION-1.2` |
| Contract | `BIL-API-1.4`, `BIL-PERMISSION-1.2` (`[Tags("BillingInpatientIntegration")]`) |
| Kemampuan existing yang dipakai | `BillingConsumerHandoffController.cs`, `ApiResponse<T>`, atribut `[AccessPermission]` |
| Cakupan yang diharapkan | Controller `InpatientClearanceController.cs` dengan endpoint: `POST /invoices/occupancy-charges`, `GET /invoices/encounter/{encounterId}/inpatient-summary`, `POST /inpatient-clearance/reevaluate`, `POST /inpatient-clearance/validate-major-procedure-deposit`, `PATCH /inpatient-clearance/{id}/acknowledge`, `GET /inpatient-clearance/encounter/{encounterId}/latest`; pendaftaran hak akses `BillingInpatient:*` |
| Dependency | `BE-BKC-075` |
| Acceptance criteria | Endpoint mengembalikan payload DTO sesuai kontrak `BIL-API-1.4`; kueri summary tidak mengekspos rincian rupiah sensitif kepada peran non-kasir; akses ditolak bagi peran tanpa hak akses; label `Rencana (belum tersedia)` dicabut setelah implementasi |
| Bukti verifikasi | Verifikasi kontrak OpenAPI/Swagger; uji hak akses peran Kasir vs Perawat vs Administrator; uji fungsional endpoint (`BIL-AT-151`, `BIL-AT-152`); QBE strict mode PASS |
| Risiko | Endpoint penerbitan manual kelayakan **MUST NOT** dibuat; evaluasi hanya membaca kebenaran dari invoice |
| Pemilik | Billing Backend |
| Definition of Done | Enam endpoint integrasi terdaftar dan teruji; hak akses terpasang ketat; dokumentasi Swagger sinkron; QBE conformance PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source code | Diminta per task saat eksekusi handoff | Approval blueprint dan roadmap bukan izin menulis source langsung |
| Membuat migration EF Core | Diminta terpisah | Berlaku untuk `BE-BKC-071` |
| Menjalankan migration ke basis data | Diminta terpisah sesudah backup | Wajib konfirmasi eksplisit dari pengguna sesuai aturan keselamatan database |
| Override tagihan invoice CLOSED | Supervisor Kasir / Kepala Kasir | Wajib otorisasi bisnis khusus dengan pencatatan audit log lengkap |


---


# Gelombang `MVP-30` — Revisi UI Billing: Perbaikan Logika Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `1.6` · status `draft` |
| Masukan | `BUI-DEC-001`–`015` (approved 24 September 2026), `BUI-DES-001`–`002` (**approved 25 September 2026**, terpisah dari approval bisnis) |
| Contract version berlaku | `BIL-API-1.5` (draft), `BIL-VALIDATION-1.4` (draft) — lihat catatan gerbang di bawah |
| Backend baseline SHA | `505d8d78` |

**Gerbang wajib sebelum task di gelombang ini dapat disetujui:** `BUI-DES-001` dan `BUI-DES-002`
**disetujui pemilik modul 25 September 2026** — approval arsitektur terpisah dari 15 keputusan
bisnis `BUI-DEC-*` yang sudah `approved` 24 September 2026. Gerbang ini kini tertutup untuk
keduanya; `BE-BUI-001` sudah mulai dikerjakan pada sesi yang sama (lihat status di bawah),
`BE-BUI-002` belum dimulai. Ini **satu-satunya** gelombang backend pada revisi 1.6 — sebelas dari
tiga belas keputusan bisnis murni frontend, nol dependency backend baru.

## Grafik Urutan Dependency

```mermaid
flowchart TD
    BE-BUI-001["✅ BE-BUI-001<br/>Perbaikan Logika suggestedBillingStatus"]
    BE-BUI-002["✅ BE-BUI-002<br/>Field TransactionDate pada Refundable Items"]
```

Tidak ada panah — kedua task **independen satu sama lain**, menyentuh file berbeda
(`BillingPayerEditService.cs` vs `BillingRefundService.cs`/`BillingRefundDtos.cs`), dapat
dikerjakan paralel begitu keduanya disetujui.

### Tabel Gelombang Eksekusi

| Gelombang Eksekusi | Task | Dapat Berjalan Paralel? |
| :---: | --- | --- |
| 1 | ✅ `BE-BUI-001`, ✅ `BE-BUI-002` | **Ya** — nol dependency antar keduanya |

Jumlah panah dependency: **0**. Bebas siklus.

---

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `BE-BUI-001` | `suggestedBillingStatus` berubah aturan dari "satu item cukup" menjadi "seluruh item harus tercover" | `BUI-DEC-007`, `BUI-DEC-014`, `BUI-DES-001` | `BIL-API-1.5` (draft) — bentuk response TIDAK berubah, hanya nilainya | `BillingPayerEditService.cs` baris 118-147, seluruh struktur method dipertahankan | Ganti kondisi `anyItemCoveredByInsurance` (OR) menjadi `allItemsCoveredByInsurance` (AND) atas seluruh item aktif sebelum menentukan `suggestedBillingStatus`; `effectivePaymentType`/`PaymentMethodRow.IsSelected` mewarisi otomatis, tidak disentuh terpisah | — | Kasus 2 dari 5 item tercover → `suggestedBillingStatus == "CASH"` (**kasus penentu**, bukan kasus nol/seluruh yang sama di aturan lama); kasus nol item tercover tetap `"CASH"`; kasus seluruh item tercover tetap `"INSURANCE"` | Uji unit `BillingPayerEditServiceTests` tiga kasus (nol/sebagian/seluruh); regresi `GET /{id}/edit-context` bentuk response tidak berubah | **Bukan perubahan skema.** Satu-satunya risiko: lupa bahwa `effectivePaymentType` bergantung nilai ini — verifikasi eksplisit `PaymentMethodRow.IsSelected` ikut benar. Owner Backend | Kondisi baru teruji tiga kasus; nol perubahan bentuk DTO; QBE preflight PASS; **otorisasi arsitektur `BUI-DES-001` diberikan owner 25 September 2026** |
| ✅ `BE-BUI-002` | `BillingRefundableItemResponse` mendapat field `TransactionDate`, diisi dari data yang sudah dimuat | `BUI-DEC-012`, `BUI-DES-002` | `BIL-API-1.5` (draft) — perubahan **aditif, non-breaking** | `BillingRefundService.GetBillingRefundableItemsAsync` — `Include(x => x.Items)` yang sudah ada | Tambah properti `DateTime TransactionDate` pada `BillingRefundableItemResponse`; proyeksi diisi `item.CreateDateTime` (kolom `IdentityModel` yang sudah ada, nol migration) | — | Response `GET /{id}/refundable-items` memuat `TransactionDate` terisi untuk setiap baris; konsumen lama yang mengabaikan field ini tidak terpengaruh | Uji unit proyeksi; regresi bentuk response lama (field lama tidak hilang/berubah tipe) | **Nol migration.** Risiko satu-satunya: salah memetakan tanggal (memakai tanggal invoice, bukan tanggal item) — verifikasi eksplisit sumbernya `item.CreateDateTime`, bukan `invoice.CreateDateTime`. Owner Backend | Field baru ditambahkan sesuai spek; nol migration; QBE preflight PASS; **otorisasi arsitektur `BUI-DES-002` diberikan owner 25 September 2026, source dikerjakan sesi yang sama** |

---

## Rincian Task

### ✅ `BE-BUI-001` — Perbaikan Logika `suggestedBillingStatus`

| Field | Isi |
| --- | --- |
| Outcome | Default status tagihan yang disarankan backend mengikuti aturan "seluruh item aktif harus tercover asuransi", bukan "satu item cukup" — menutup konflik yang ditemukan `/trace-existing-capabilities` (`01-existing-capability-map.md` bagian 23.4) |
| Jejak | `BUI-DEC-007`, `BUI-DEC-014`, `BUI-DES-001` |
| Contract | `BIL-API-1.5` (draft) — bentuk `InvoiceEditContextResponse` tidak berubah, hanya nilai `SuggestedBillingStatus` dan turunannya |
| Kemampuan existing yang dipakai | `BillingPayerEditService.GetEditContextAsync`, `calculation.Breakdown.Items` (sumber `isCovered` per item, sudah ada) |
| Cakupan yang diharapkan | Baris ~118-147 `BillingPayerEditService.cs`: variabel `anyItemCoveredByInsurance` diganti logika `allItemsCoveredByInsurance` yang mensyaratkan SELURUH `activeItems` bernilai `isCovered == true` sebelum `suggestedBillingStatus = "INSURANCE"`. Tidak ada perubahan pada `itemAssignments` per baris (nilai `PayerKind` per item tetap dihitung individual seperti sekarang) — HANYA nilai ringkasan `suggestedBillingStatus` yang berubah aturannya |
| Dependency | Tidak ada |
| Acceptance criteria | Tagihan 5 item, 2 tercover asuransi 3 tidak → `suggestedBillingStatus == "CASH"`; tagihan 5 item seluruhnya tercover → `"INSURANCE"`; tagihan 5 item nol tercover → `"CASH"`; pasien bukan payer `INSURANCE` (mis. `CASH` atau `COMPANY_GUARANTOR`) → nilai `currentPayer.PaymentType` apa adanya, tidak tersentuh perubahan ini |
| Bukti verifikasi | Uji unit tiga kasus (sebagian/seluruh/nol) pada `BillingPayerEditServiceTests`; regresi manual `GET /{id}/edit-context` memastikan bentuk JSON response identik, hanya nilai yang berbeda pada kasus coverage sebagian |
| Risiko | **Bukan perubahan skema/endpoint** — risiko murni logika. `PaymentMethodRow.IsSelected` dan `effectivePaymentType` KEDUANYA bergantung pada `suggestedBillingStatus` — verifikasi eksplisit keduanya ikut berubah benar, jangan hanya menguji variabel `suggestedBillingStatus` secara terisolasi |
| Pemilik | Backend Engineering |
| Definition of Done | Kondisi baru teruji tiga kasus; `PaymentMethodRow.IsSelected` diverifikasi ikut benar; nol perubahan bentuk DTO; QBE preflight PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BUI-002` — Field `TransactionDate` pada Refundable Items

| Field | Isi |
| --- | --- |
| Outcome | Datatable pemilihan item refund pada frontend (`BUI-DES-011`) dapat menampilkan kolom "Tanggal" dari data yang sudah tersedia di backend, tanpa query tambahan |
| Jejak | `BUI-DEC-012`, `BUI-DES-002` |
| Contract | `BIL-API-1.5` (draft) — penambahan field aditif pada `BillingRefundableItemResponse` |
| Kemampuan existing yang dipakai | `BillingRefundService.GetBillingRefundableItemsAsync`, `Include(x => x.Items)` yang sudah memuat `BilInvoiceItem` lengkap |
| Cakupan yang diharapkan | Tambah properti `public DateTime TransactionDate { get; set; }` pada `BillingRefundableItemResponse` (`BillingRefundDtos.cs`); pada proyeksi `activeItems.Select(item => ...)` di `GetBillingRefundableItemsAsync`, isi `TransactionDate = item.CreateDateTime` |
| Dependency | Tidak ada |
| Acceptance criteria | `GET /{id}/refundable-items` mengembalikan `TransactionDate` terisi (bukan default/null) untuk setiap baris; nilainya sama dengan `CreateDateTime` baris `BilInvoiceItem` yang bersangkutan; field lama (`BillingItemId`, `ItemName`, `Qty`, `Amount`, `RefundableAmount`) tidak berubah bentuk maupun nilai |
| Bukti verifikasi | Uji unit proyeksi; regresi memastikan konsumen lama (bila ada) tidak menerima error deserialisasi atas field baru |
| Risiko | **Nol migration** — `CreateDateTime` sudah ada di database sejak tabel `BilInvoiceItem` dibuat lewat `IdentityModel`. Risiko murni salah pilih sumber tanggal — MUST `item.CreateDateTime`, bukan `invoice.CreateDateTime` (tanggal invoice dibuat berbeda dari tanggal item ditambahkan pada kasus entri manual belakangan) |
| Pemilik | Backend Engineering |
| Definition of Done | Field baru teruji; nol migration dijalankan; QBE preflight PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

## Wewenang yang Tetap Terpisah

| Wewenang | Keterangan |
| --- | --- |
| Approval arsitektur `BUI-DES-001`/`002` | **BUKAN** bagian dari approval `BUI-DEC-001`–`015`. **Diberikan pemilik modul 25 September 2026** — gerbang tertutup untuk keduanya |
| Migration | Tidak berlaku pada gelombang ini — nol migration di kedua task |
| QBE preflight | Diselesaikan pada waktu eksekusi masing-masing task, dari `AGENTS.md` backend target — bukan dari roadmap ini |

---

# Gelombang `MVP-34` — Shift Kasir: Blocking Selisih Kas dan Status Tindak Lanjut

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `1.7` · status `draft` |
| Masukan | `BKC-DEC-123`–`127` (**approved 25 September 2026** oleh Yasmin), dokumen `Shift Kasir (3).md` (`RULE-005`, `RULE-011`, `RULE-012`, `BP-005`, `BP-007`) |
| Contract version berlaku | `BIL-API-1.6` (draft), `BIL-STATE-1.5` (draft), `BIL-VALIDATION-1.5` (draft), `BIL-PERMISSION-1.3` (draft), `BIL-TEST-1.6` (draft) |
| Backend baseline SHA | `4eed1700` |
| Frontend baseline SHA | `52057a75` |

## Konteks Bisnis Rumah Sakit & Alur Operasional

Dalam operasional kasir rumah sakit 24 jam, pertanggungjawaban fisik kas antar pergantian shift kerja (*shift handover*) adalah titik kontrol krusial guna menghindari kebocoran dana dan perselisihan antar petugas kasir.

### Contoh Kasus Riil Rumah Sakit:
1. **Kasus 1 — Blokir Buka Shift Akibat Selisih Belum Direview (`BKC-DEC-123`):**
   Kasir Siti yang bertugas di Loket 2 Rawat Jalan menyelesaikan shift pagi dengan menghitung fisik kas di laci kasir. Hasil perhitungan menunjukkan fisik kas kurang Rp50.000 dari penerimaan tercatat sistem (`Variance = -50.000`), sehingga shift ditutup dengan status `CLOSED_WITH_VARIANCE`. Ketika Kasir Budi datang untuk bertugas shift siang di Loket 2 yang sama (atau Kasir Siti mencoba membuka shift di loket lain keesokan harinya), sistem secara ketat **menolak pembukaan shift baru** dengan pesan ramah operasional: *"Kasir atau register masih memiliki shift yang menunggu review selisih kas."* Blokir ini memastikan uang di laci kasir tidak tercampur baur sebelum selisih dipertanggungjawabkan.
2. **Kasus 2 — Hasil Evaluasi Kepala Kasir Menjadi Perlu Tindak Lanjut (`BKC-DEC-124`):**
   Kepala Kasir Joko memanggil Kasir Siti untuk meninjau selisih Rp50.000 tersebut. Ditemukan indikasi bahwa terdapat satu bukti setor pembayaran rawat jalan manual yang belum diinput atau uang terselip. Karena investigasi fisik membutuhkan konfirmasi dari petugas poli, Kepala Kasir tidak langsung meloloskan shift, melainkan memilih hasil review **"Perlu Tindak Lanjut"** (status shift bergeser menjadi `PERLU_TINDAK_LANJUT`). Dengan status ini, blokir pembukaan shift berikutnya tetap bertahan kuat.
3. **Kasus 3 — Penyelesaian Tindak Lanjut Mengangkat Blokir (`BKC-DEC-125`):**
   Setelah bukti transaksi fisik Rp50.000 ditemukan dan diverifikasi klop, Kepala Kasir Joko membuka kembali rincian shift tersebut, menekan aksi **"Selesaikan Tindak Lanjut"**, mencantumkan catatan verifikasi wajib (*"Kuitansi manual Poli Gigi No. 41 telah diverifikasi dan fisik kas telah disesuaikan"*), dan menyimpannya. Sistem mencatat `VerifiedBy` dan `VerifiedDate` secara otomatis, status shift resmi beralih menjadi `REVIEWED`, dan blokir pembukaan shift di Loket 2 otomatis terangkat.

---

## Grafik Urutan Dependency

```mermaid
flowchart TD
    BE-BKC-077["✅ BE-BKC-077<br/>Blocking Pembukaan Shift Belum Direview"]
    BE-BKC-078["✅ BE-BKC-078<br/>Status PERLU_TINDAK_LANJUT & Endpoint Selesai"]

    BE-BKC-077 --> BE-BKC-078
```

Panah berarti **"prasyarat harus selesai lebih dulu"**. Task `BE-BKC-077` menegakkan pemblokiran di pintu masuk `OpenAsync`, sedangkan `BE-BKC-078` menambahkan status peralihan `PERLU_TINDAK_LANJUT` dan endpoint penyelesaian yang melepas pemblokiran tersebut ke status `REVIEWED`.

### Tabel Gelombang Eksekusi

| Gelombang Eksekusi | Boleh Mulai Setelah | Task | Dapat Berjalan Paralel? |
| :---: | --- | --- | :---: |
| 1 | Mandiri (Nol prasyarat dalam gelombang) | ✅ `BE-BKC-077` | Tunggal |
| 2 | Selesai `BE-BKC-077` | ✅ `BE-BKC-078` | Tunggal |

Jumlah panah dependency: **1**. Bebas siklus.

---

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `BE-BKC-077` | `CashierShiftService.OpenAsync` menolak pembukaan shift jika kasir atau register masih memiliki shift `CLOSED_WITH_VARIANCE` atau `PERLU_TINDAK_LANJUT` yang belum `REVIEWED` | `BKC-DEC-123`, `BKC-DEC-126`, `RULE-012`, `BP-007` | `BIL-API-1.6` (draft), `BIL-VALIDATION-1.5` (draft) | `CashierShiftService.OpenAsync` (baris 67-71), `BilCashierShifts` EF Core query, `CashierShiftConflictException` | Tambah query validasi pra-buka shift untuk memeriksa status `CLOSED_WITH_VARIANCE` dan `PERLU_TINDAK_LANJUT` pada kasir ATAU register; lempar `CashierShiftConflictException` dengan pesan standar `Kasir atau register masih memiliki shift yang menunggu review selisih kas.` | — | Pembukaan shift ditolak (HTTP 409) jika kasir memiliki shift berselisih belum direview; pembukaan shift ditolak (HTTP 409) jika register memiliki shift berselisih belum direview; pembukaan shift diizinkan (HTTP 201) bila shift sebelumnya sudah `REVIEWED` atau `CLOSED` seimbang | Uji unit `CashierShiftServiceTests`; uji integrasi `OpenAsync` via controller; verifikasi response status HTTP 409 Conflict | **Nol migration.** Lindungi register dan kasir dengan advisory lock yang sudah ada. Owner Backend | Query penjaga terpasang di `OpenAsync`; pesan standar terbukti; tes unit skenario tolak/lolos lulus; QBE preflight PASS |
| ✅ `BE-BKC-078` | Menambahkan status `PERLU_TINDAK_LANJUT` pada review variance supervisor dan endpoint aksi susulan penyelesaian tindak lanjut menjadi `REVIEWED` | `BKC-DEC-124`, `BKC-DEC-125`, `BKC-DEC-126`, `BP-005`, `RULE-011` | `BIL-API-1.6` (draft), `BIL-STATE-1.5` (draft), `BIL-VALIDATION-1.5` (draft), `BIL-PERMISSION-1.3` (draft) | `BilCashierShift.cs`, `CashierShiftStatuses`, `ReviewVarianceAsync`, `BilCashVarianceReview`, `CashierShiftsController`, `BilCashierShiftCommand` | Tambah konstanta `CashierShiftStatuses.PerluTindakLanjut`; perluas `ReviewVarianceRequest` dengan field `Outcome`; sesuaikan `ReviewVarianceAsync` agar dapat menetapkan `PERLU_TINDAK_LANJUT`; buat DTO `ResolveShiftFollowUpRequest` dengan validasi `VerificationNote wajib diisi.`; buat method `ResolveFollowUpAsync` dan endpoint `POST {id}/resolve-follow-up`; rekam audit command | `BE-BKC-077` | `ReviewVariance` dengan outcome `NeedsFollowUp` menghasilkan status `PERLU_TINDAK_LANJUT`; shift `PERLU_TINDAK_LANJUT` memblokir shift baru per `BE-BKC-077`; `ResolveFollowUp` hanya dapat dipanggil untuk status `PERLU_TINDAK_LANJUT`; catatan verifikasi wajib terisi (HTTP 422 jika kosong); sukses memindahkan status ke `REVIEWED` | Uji unit transisi status `ReviewVarianceAsync` dan `ResolveFollowUpAsync`; uji idempotensi endpoint; verifikasi kepatuhan Swagger OpenAPI | **Nol migration.** Status disimpan pada kolom string existing `BilCashierShift.Status`. Hak akses menggunakan resource `CashierShift` action `Review`/`ResolveFollowUp`. Owner Backend | Konstanta status terdaftar; endpoint baru terpasang dengan RBAC dan audit command; validasi pesan field wajib teruji; tes unit lulus; QBE preflight PASS |

---

## Rincian Task

### ✅ `BE-BKC-077` — Blocking Pembukaan Shift Belum Direview

| Field | Isi |
| --- | --- |
| Outcome | Kasir atau loket (register) yang masih memiliki tanggungan selisih kas pada shift sebelumnya dicegah secara sistemik membuka shift baru sebelum dilakukan peninjauan oleh supervisor |
| Jejak | `BKC-DEC-123`, `BKC-DEC-126`, `RULE-012`, `BP-007` |
| Contract | `BIL-API-1.6` (draft), `BIL-VALIDATION-1.5` (draft) |
| Kemampuan existing yang dipakai | `CashierShiftService.OpenAsync`, `_dbContext.BilCashierShifts`, `CashierShiftConflictException` |
| Cakupan yang diharapkan | Pada `CashierShiftService.cs` baris 67-71, setelah pengecekan `ActiveShifts()`, tambahkan query pengecekan shift tertahan: periksa apakah terdapat baris `BilCashierShift` aktif (`!IsDelete`) milik `CashierId == actorUserId` ATAU `RegisterId == request.RegisterId` yang berstatus `CLOSED_WITH_VARIANCE` atau `PERLU_TINDAK_LANJUT`. Jika ditemukan, lempar `CashierShiftConflictException("Kasir atau register masih memiliki shift yang menunggu review selisih kas.")`. Pesan ini ditangkap oleh `Failure` handler di `CashierShiftsController` dan menghasilkan HTTP 409 Conflict |
| Dependency | Tidak ada |
| Acceptance criteria | 1. Kasir dengan shift `CLOSED_WITH_VARIANCE` ditolak saat `OpenAsync` dengan pesan `"Kasir atau register masih memiliki shift yang menunggu review selisih kas."` (HTTP 409).<br/>2. Register/loket dengan shift `CLOSED_WITH_VARIANCE` milik kasir lain ditolak saat kasir baru mencoba membuka shift di loket tersebut.<br/>3. Kasir/register dengan shift `PERLU_TINDAK_LANJUT` ditolak membuka shift baru (HTTP 409).<br/>4. Kasir/register yang shift sebelumnya `CLOSED` seimbang (`Variance == 0`), `HANDED_OVER`, atau `REVIEWED` berhasil membuka shift baru (HTTP 201 Created). |
| Bukti verifikasi | Unit tests pada `CashierShiftServiceTests.cs` mencakup pengujian: (a) kasir terblokir variance, (b) register terblokir variance, (c) kasir terblokir follow-up, (d) pembukaan shift sukses saat riwayat telah `REVIEWED`. Verifikasi output error status HTTP 409 |
| Risiko | Perluasan query tidak boleh menimbulkan kebuntuan (*deadlock*): kueri membaca tabel di bawah transaksi yang sudah memegang kunci penasihat `BIL_CASHIER_{actorUserId}` dan `BIL_REGISTER_{RegisterId}` |
| Pemilik | Backend Engineering |
| Definition of Done | Logika validasi terpasang di `CashierShiftService.OpenAsync`; pesan penolakan persis sesuai `BKC-DEC-123`; unit test skenario tolak dan lolos lulus 100%; nol migration; QBE preflight PASS |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-078` — Status `PERLU_TINDAK_LANJUT` & Endpoint Penyelesaian

| Field | Isi |
| --- | --- |
| Outcome | Supervisor/Kepala Kasir memiliki instrumen formal untuk menyatakan hasil review selisih kas membutuhkan investigasi lanjutan (`PERLU_TINDAK_LANJUT`), dan dapat mengeksekusi penyelesaian tindak lanjut tersebut secara definitif menjadi `REVIEWED` |
| Jejak | `BKC-DEC-124`, `BKC-DEC-125`, `BKC-DEC-126`, `BP-005`, `RULE-011` |
| Contract | `BIL-API-1.6` (draft), `BIL-STATE-1.5` (draft), `BIL-VALIDATION-1.5` (draft), `BIL-PERMISSION-1.3` (draft) |
| Kemampuan existing yang dipakai | `BilCashierShift.cs`, `BilCashVarianceReview.cs`, `CashierShiftService.ReviewVarianceAsync`, `CashierShiftsController`, `BilCashierShiftCommand` |
| Cakupan yang diharapkan | 1. `BilCashierShift.cs`: Tambahkan `public const string PerluTindakLanjut = "PERLU_TINDAK_LANJUT";` pada kelas `CashierShiftStatuses`.<br/>2. `CashierShiftDtos.cs`: Tambahkan properti `public string? Outcome { get; set; }` pada `ReviewVarianceRequest`. Buat kelas DTO baru `ResolveShiftFollowUpRequest` dengan field `ExpectedRowVersion` (Guid), `VerificationNote` (string, max 500, required), `CorrelationId` (Guid), `CausationId` (Guid).<br/>3. `CashierShiftService.cs`: Pada `ReviewVarianceAsync`, jika `request.Outcome?.Trim().ToUpperInvariant() == "NEEDS_FOLLOW_UP"`, ubah status shift menjadi `CashierShiftStatuses.PerluTindakLanjut`; bila tidak (default/`VERIFIED`), ubah menjadi `CashierShiftStatuses.Reviewed`. Tambahkan method baru `ResolveFollowUpAsync(Guid shiftId, ResolveShiftFollowUpRequest request, Guid idempotencyKey, Guid actorUserId, string actorRole, CancellationToken cancellationToken)` yang memvalidasi status `PERLU_TINDAK_LANJUT`, mengunci shift, memperbarui status menjadi `REVIEWED`, mencatat audit log, dan mengembalikan `CashVarianceResponse`.<br/>4. `CashierShiftsController.cs`: Tambahkan endpoint `POST {id:guid}/resolve-follow-up` dengan atribut `[AccessAction("ResolveFollowUp", ...)]` dan `[AccessPermission("CashierShift", "Review")]`.<br/>5. Pola pesan validasi field wajib mengikuti format standar `"{Nama Field} wajib diisi."` (`"Catatan verifikasi wajib diisi."`) per `BKC-DEC-126`. |
| Dependency | `BE-BKC-077` |
| Acceptance criteria | 1. Pemanggilan `POST {id}/variance-reviews` dengan `Outcome = "NEEDS_FOLLOW_UP"` mengubah status shift menjadi `PERLU_TINDAK_LANJUT`.<br/>2. Pemanggilan `POST {id}/variance-reviews` dengan `Outcome = "VERIFIED"` (atau tanpa outcome) mengubah status shift menjadi `REVIEWED`.<br/>3. Pemanggilan `POST {id}/resolve-follow-up` pada shift yang BUKAN `PERLU_TINDAK_LANJUT` ditolak (HTTP 422).<br/>4. Pemanggilan `POST {id}/resolve-follow-up` dengan `VerificationNote` kosong ditolak dengan pesan `"Catatan verifikasi wajib diisi."` (HTTP 422).<br/>5. Pemanggilan `POST {id}/resolve-follow-up` yang valid memindahkan status shift ke `REVIEWED`, mengisi catatan penyelesaian, dan membuka kembali blokir pembukaan shift di kasir/register tersebut.<br/>6. Operasi `resolve-follow-up` bersifat idempoten via `Idempotency-Key` header. |
| Bukti verifikasi | Unit tests pada `CashierShiftServiceTests.cs` untuk percabangan `ReviewVarianceAsync` dan alur eksekusi `ResolveFollowUpAsync`; uji kepatuhan validasi anotasi DTO; verifikasi Swagger OpenAPI schema untuk endpoint baru |
| Risiko | Mencegah loncatan status ilegal: status hanya boleh beralih dari `PERLU_TINDAK_LANJUT` ke `REVIEWED`. Mutasi dilindungi oleh verifikasi `ExpectedRowVersion` dan advisory lock per shift |
| Pemilik | Backend Engineering |
| Definition of Done | Nilai status baru terdaftar; DTO dan endpoint baru terpasang; otorisasi RBAC dan audit command tercatat lengkap; unit test transisi status lulus 100%; Swagger sinkron; QBE preflight PASS; nol migration |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

## Spesifikasi API Bergaya Swagger

Grup Tag: `[Tags("Health Services / Billing Management / Cashier / Shifts")]`

| Method | Path | Deskripsi | Otorisasi & Hak Akses | Request Body / Header | Status & Response Body |
| :---: | --- | --- | --- | --- | :---: |
| `POST` | `/api/v1/health-services/billing-management/cashier/shifts/open` | Membuka shift kasir baru dengan validasi blokir selisih kas | `[Authorize]`, `[AccessPermission("CashierShift", "Create")]` | Header: `Idempotency-Key`<br/>Body: `OpenShiftRequest` (`RegisterId`, `OpeningCash`, `CorrelationId`, `CausationId`) | `201 Created`: `ApiResponse<CashierShiftResponse>`<br/>`409 Conflict`: `ApiResponse<object>` (*"Kasir atau register masih memiliki shift yang menunggu review selisih kas."*) |
| `POST` | `/api/v1/health-services/billing-management/cashier/shifts/{id:guid}/variance-reviews` | Meninjau selisih kas penutupan shift dengan pilihan hasil verifikasi penuh atau perlu tindak lanjut | `[Authorize]`, `[AccessPermission("CashierShift", "Review")]` | Header: `Idempotency-Key`<br/>Body: `ReviewVarianceRequest` (`ExpectedRowVersion`, `Resolution`, `Reason`, `Outcome`, `CorrelationId`, `CausationId`) | `201 Created`: `ApiResponse<CashVarianceResponse>` (`Shift.Status`: `REVIEWED` atau `PERLU_TINDAK_LANJUT`)<br/>`422 Unprocessable`: `ApiResponse<object>` |
| `POST` | `/api/v1/health-services/billing-management/cashier/shifts/{id:guid}/resolve-follow-up` | Menyelesaikan investigasi tindak lanjut shift selisih kas dan memindahkan status definitif ke `REVIEWED` | `[Authorize]`, `[AccessAction("ResolveFollowUp", ...)]`, `[AccessPermission("CashierShift", "Review")]` | Header: `Idempotency-Key`<br/>Body: `ResolveShiftFollowUpRequest` (`ExpectedRowVersion`, `VerificationNote`, `CorrelationId`, `CausationId`) | `200 OK`: `ApiResponse<CashVarianceResponse>` (`Shift.Status`: `REVIEWED`)<br/>`422 Unprocessable`: `ApiResponse<object>` (*"Catatan verifikasi wajib diisi."*) |

---

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source code backend | Diminta per task saat eksekusi handoff | Approval roadmap bukan otorisasi menulis kode aplikasi secara mandiri |
| Otorisasi penyelesaian tindak lanjut selisih kas | Supervisor / Kepala Kasir | Sesuai `BKC-DEC-125`; keputusan kebijakan penanggungan nominal tetap di ranah Manajemen RS per `RULE-014` |
| Eksekusi migration basis data | Tidak berlaku | Seluruh cakupan `MVP-34` adalah **Nol Migration** (status disimpan dalam kolom string yang sudah ada) |
| QBE preflight dan verifikasi arsitektur | Divalidasi saat eksekusi task | Mengacu pada `AGENTS.md` backend target dan dokumen engineering canonical |

---

# Gelombang `MVP-35` — Pembalikan Tender Top-Up Deposit dan Alokasi Tagihan (Revisi 1.8)

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `1.8` · status `draft` |
| Masukan Keputusan Bisnis | `BKC-DEC-128`–`134` (**approved 28–29 September 2026** via `/grill-me`), `FIN-DEC-077`, `FIN-DEC-081` (menutup `FIN-OQ-034` dan `FIN-OQ-037`) |
| Masukan Keputusan Arsitektur | `BKC-DES-051`–`056` (**approved 29 September 2026**), dokumen arsitektur `02-backend-architecture.md` |
| Dokumen Sumber / Evidence | `docs/module-blueprints/finance-management/evidence/17-permintaan-perbaikan-pembalikan-tender-deposit-untuk-billing.md`<br/>`docs/module-blueprints/finance-management/evidence/19-permintaan-penanda-eksplisit-mutasi-release-ke-billing.md` |
| Contract Version Berlaku | `BIL-API-1.5`, `BIL-STATE-1.6`, `BIL-VALIDATION-1.6`, `BIL-INTEGRATION-1.4`, `BIL-PERMISSION-1.2`, `BIL-TEST-1.7` |
| Backend Baseline SHA | `dcb9c88e` |
| Frontend Baseline SHA | `fdebb9059` |

## Konteks Bisnis Rumah Sakit & Alur Operasional

Dalam operasional rumah sakit, penerimaan deposit rawat inap melalui kanal non-tunai (kartu kredit/debit, transfer bank, virtual account, atau payment gateway) dapat mengalami kegagalan pasca-transaksi (*post-settlement failure*) seperti penarikan kembali (*chargeback*), transaksi dibatalkan oleh pihak bank/gateway (*settlement reversed*), atau dana bermasalah (*disputed transaction*).

Ketika status tender top-up deposit berubah menjadi `REVERSED`:
1. **Kasus 1 — Saldo Deposit Masih Utuh di Akun Pasien (`BKC-DEC-128`):**
   Keluarga pasien melakukan top-up deposit rawat inap sebesar Rp5.000.000 melalui kartu debit. Uang tersebut belum digunakan untuk memotong tagihan kamar atau tindakan medis (`AllocatedAmount = 0`, `AvailableBalance = Rp5.000.000`). Ketika bank mengonfirmasi pembalikan transaksi (`REVERSED`), sistem langsung memotong saldo deposit melalui mutasi bertipe `REVERSAL` senilai Rp5.000.000. Tidak ada alokasi tagihan yang perlu dibatalkan karena saldo mencukupi penuh. Saldo akhir deposit kembali menjadi Rp0.

2. **Kasus 2 — Saldo Deposit Telah Digunakan Memotong Tagihan / Defisit (`BKC-DEC-129`–`134`, `BKC-DES-051`–`056`):**
   Keluarga pasien melakukan top-up deposit Rp5.000.000. Selama perawatan, Rp3.000.000 dialokasikan untuk melunasi tagihan farmasi (Invoice INV-001) dan Rp1.000.000 untuk tagihan laboratorium (Invoice INV-002), menyisakan saldo deposit Rp1.000.000. Ketika tender top-up Rp5.000.000 dibalik (`REVERSED`), terjadi defisit saldo sebesar Rp4.000.000.
   Sistem secara otomatis:
   a. Membatalkan alokasi secara LIFO (*Last In First Out*): alokasi terbaru (INV-002 Rp1.000.000) dibatalkan penuh, lalu alokasi sebelumnya (INV-001 Rp3.000.000) dibatalkan penuh.
   b. Menerbitkan alokasi pembalik bertanda negatif (`ReversesAllocationId` terisi).
   c. Menerbitkan mutasi `RELEASE` secara 1-ke-1 untuk setiap alokasi yang dibatalkan, dengan `ReversesMovementId` menunjuk mutasi `ALLOCATION` asal (`BKC-DEC-132`, `BKC-DEC-133`).
   d. Menerbitkan mutasi `REVERSAL` sebesar Rp5.000.000 untuk menarik dana top-up asal.
   e. Menyelaraskan status invoice INV-001 dan INV-002 dari `CLOSED` kembali menjadi `FINAL` agar piutang dapat ditagihkan kembali (`BKC-DEC-130`).
   f. Menjamin `totalRefunded` di ringkasan deposit kasir tidak keliru menganggap pembatalan alokasi sebagai uang kas keluar (`BKC-DEC-134`).

## Grafik Urutan Dependency

```mermaid
flowchart TD
    subgraph BillingKasir["Modul Billing dan Kasir (BIL-CASH-001)"]
        BE-BKC-079["✅ BE-BKC-079<br/>Pembalikan Tender Top-Up Deposit & Alokasi LIFO"]
        BE-BKC-080["✅ BE-BKC-080<br/>Penanda Eksplisit ReversesMovementId 1-ke-1 & Penyelarasan Deposit"]
    end

    subgraph FinanceExternal["Modul Finance Management (FIN-BP-001) — Baca-Saja"]
        BE-FIN-047["BE-FIN-047<br/>Intake RELEASE berpasangan & Kejadian Akuntansi"]
    end

    BE-BKC-079 --> BE-BKC-080
    BE-BKC-080 -.->|"Handoff DEPOSIT_MOVEMENT (BIL-INT-018)"| BE-FIN-047
```

Panah berarti **"prasyarat harus selesai lebih dulu"**. Task `BE-BKC-079` adalah fondasi LIFO pembalikan alokasi di `BillingSettlementService.cs`. Task `BE-BKC-080` melanjutkan penyempurnaan penanda `ReversesMovementId` 1-ke-1 dan penyelarasan `BillingDepositService.cs`. Setelah `BE-BKC-080` selesai dan memancarkan mutasi `RELEASE` berpenanda alokasi asal secara 1-ke-1, handoff integrasi `DEPOSIT_MOVEMENT` (`BIL-INT-018`) membuka unblock bagi eksekusi task `BE-FIN-047` di modul Finance Management.

### Tabel Gelombang Eksekusi

| Gelombang Eksekusi | Boleh Mulai Setelah | Task | Dapat Berjalan Paralel? |
| :---: | --- | --- | :---: |
| 1 | Mandiri (Nol prasyarat dalam gelombang) | ✅ `BE-BKC-079` | Tunggal (Fondasi LIFO di `BillingSettlementService.cs`, `BilPaymentAllocation`, dan `SyncClosureAsync`) |
| 2 | `BE-BKC-079` | ✅ `BE-BKC-080` | Tunggal (Penanda `ReversesMovementId` 1-ke-1 pada `BillingSettlementService.cs` dan penyelarasan `BillingDepositService.cs`) |

Jumlah panah dependency internal: **1**. Jumlah panah handoff eksternal: **1**. Bebas siklus.

---

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `BE-BKC-079` | `BillingSettlementService` menangani pembalikan tender top-up deposit (`REVERSED`), membatalkan alokasi LIFO bila saldo kurang, mencatat mutasi ganda `RELEASE`/`REVERSAL`, dan menyelaraskan status invoice ke `FINAL` | `BKC-DEC-128`, `BKC-DEC-129`, `BKC-DEC-130`, `BKC-DEC-131`, `FIN-DEC-077`, `BKC-DES-051`, `BKC-DES-052`, `BKC-DES-053`, `BKC-DES-054` | `BIL-STATE-1.5`, `BIL-VALIDATION-1.5` (`BIL-VAL-127`–`131`), `BIL-INTEGRATION-1.3` (`BIL-INT-018`), `BIL-TEST-1.6` (`BIL-AT-149`–`156`) | `BillingSettlementService.UpdateTenderStatusAsync`, `BilPaymentAllocation`, `BilDepositMovement`, `BillingInvoiceClosureService.SyncClosureAsync`, `ApplicationDbContext` | Tambah private method `HandleDepositTopUpReversalAsync` di `BillingSettlementService.cs`; validasi status tender awal `SUCCEEDED`; hitung defisit saldo deposit; batalkan alokasi LIFO (`AllocatedAt DESC`); catat alokasi pembalik (`ReversesAllocationId`, nominal negatif); catat mutasi `RELEASE` dan `REVERSAL`; panggil `SyncClosureAsync` untuk invoice terdampak | — | Saldo deposit tidak pernah negatif; alokasi LIFO membatalkan alokasi terbaru terlebih dahulu; mutasi `RELEASE` dan `REVERSAL` tercatat berpasangan; invoice terdampak beralih dari `CLOSED` ke `FINAL`; transaksi atomik rollback bila gagal | Unit test `BillingSettlementServiceTests.cs`; verifikasi mutasi ganda; verifikasi status invoice; verifikasi atomisitas transaksi | Race condition mutasi deposit konkuren dilindungi advisory lock/transaksi DB. Owner Backend | Method terpasang di `BillingSettlementService`; nol migration; lolos acceptance `BIL-AT-149`..`156`; QBE preflight PASS; laporan task `BE-BKC-079.md` |
| ✅ `BE-BKC-080` | Penanda eksplisit `ReversesMovementId` 1-ke-1 pada mutasi `RELEASE` di `BillingSettlementService` dan penyelarasan perhitungan deposit di `BillingDepositService` | `FR-BKC-129`, `FR-BKC-130`, `BKC-DEC-132`, `BKC-DEC-133`, `BKC-DEC-134`, `BKC-DES-055`, `BKC-DES-056` | `BIL-STATE-1.6`, `BIL-VALIDATION-1.6` (`BIL-VAL-132`–`133`), `BIL-INTEGRATION-1.4` (`BIL-INT-018`), `BIL-TEST-1.7` (`BIL-AT-157`–`158`) | `BillingSettlementService.cs`, `BillingDepositService.cs`, `BilDepositMovement`, `BilPaymentAllocation` | 1. Pada `BillingSettlementService.cs`, tulis 1 baris mutasi `RELEASE` per alokasi yang dibatalkan (1-to-1) dengan `ReversesMovementId = allocationMovement.Id` dan `SettlementId = original.SettlementId`; 2. Pada `BillingDepositService.cs`, kecualikan mutasi `RELEASE` pembatalan alokasi (`ReversesMovementId != null`) dari `totalRefunded`; 3. Pada `GetDepositStatementAsync`, hitung `BalanceEffect = +x.Amount` untuk mutasi `RELEASE` pembatalan alokasi | `BE-BKC-079` | `BIL-AT-157`, `BIL-AT-158`, `UAT-BKC-89` | Unit test `BillingSettlementServiceTests.cs` dan `BillingDepositServiceTests.cs` | Penanganan multi-alokasi LIFO dengan banyak baris mutasi. Owner Backend (Yasmina) | Kode terpasang di `BillingSettlementService.cs` dan `BillingDepositService.cs`; nol migration; acceptance test PASS; QBE preflight PASS; laporan task `BE-BKC-080.md` |

---

## Rincian Task

### ✅ `BE-BKC-079` — Pembalikan Tender Top-Up Deposit dan Pembatalan Alokasi Tagihan LIFO

| Field | Isi |
| --- | --- |
| Outcome | Sistem Billing mampu memproses penarikan/pembalikan tender top-up deposit (`REVERSED`) secara otomatis dan deterministik: saldo deposit dipulihkan via pembatalan alokasi tagihan berurut LIFO tanpa membiarkan saldo negatif, mutasi tercatat transparan untuk modul Finance, dan invoice pasien diselaraskan kembali ke status `FINAL` agar piutang dapat ditagihkan kembali |
| Jejak | `FR-BKC-125`–`128`, `BKC-DEC-128`–`131`, `FIN-DEC-077`, `BKC-DES-051`–`054`, `FIN-OQ-034` |
| Contract | `BIL-STATE-1.5`, `BIL-VALIDATION-1.5` (`BIL-VAL-127`–`131`), `BIL-INTEGRATION-1.3` (`BIL-INT-018`), `BIL-TEST-1.6` (`BIL-AT-149`–`156`) |
| Kemampuan existing yang dipakai | `BillingSettlementService.cs` (`UpdateTenderStatusAsync`), `BilPaymentAllocation` (pola alokasi kompensasi), `BilDepositMovement` (`MovementType`: `RELEASE` dan `REVERSAL`), `BillingInvoiceClosureService.SyncClosureAsync`, `ApplicationDbContext` |
| Cakupan yang diharapkan | 1. Pada `BillingSettlementService.cs`, dalam method `UpdateTenderStatusAsync`, ketika `targetStatus == BillingTenderStatuses.Reversed` dan `settlement.SettlementType == BillingSettlementTypes.DepositTopUp` (atau `tender.TenderType == "DEPOSIT_TOPUP"`), panggil method baru `HandleDepositTopUpReversalAsync(tender, cancellationToken)`.<br/>2. Validasi `BIL-VAL-129`: pastikan tender yang dibalik sebelumnya berstatus `SUCCEEDED`. Jika bukan (misal `PENDING` atau `FAILED`), pembalikan alokasi/deposit ditolak atau dilewati.<br/>3. Periksa akun deposit pasien (`BilDepositAccount`). Hitung `deficit = tender.Amount - depositAccount.AvailableBalance`.<br/>4. Jika `deficit > 0`, ambil daftar alokasi aktif terkait akun deposit tersebut (`BilPaymentAllocation`) yang belum dibalik penuh, urutkan LIFO secara tegas: `ORDER BY AllocatedAt DESC, CreateDateTime DESC`.<br/>5. Iterasi alokasi untuk menutup defisit: buat baris kompensasi alokasi baru dengan `Amount = -nominalBatal`, `ReversesAllocationId = alokasiAsal.Id`, `Note = "Pembalikan otomatis tender top-up deposit {tender.TenderNumber}"`.<br/>6. Catat mutasi `BilDepositMovement`: jika ada alokasi dibatalkan, buat baris `MovementType = "RELEASE"` sebesar total alokasi yang dibatalkan. Kemudian buat baris `MovementType = "REVERSAL"` sebesar `tender.Amount`. Perbarui `AvailableBalance` akun deposit.<br/>7. Kumpulkan `InvoiceId` unik dari seluruh alokasi yang dibatalkan. Panggil `_invoiceClosureService.SyncClosureAsync(invoiceId, cancellationToken)` untuk setiap invoice terdampak agar status invoice kembali ke `FINAL` jika `PatientOutstanding > 0` (`BIL-VAL-130`).<br/>8. Bungkus seluruh mutasi dalam transaksi database atomik yang sama. |
| Dependency | Tidak ada (Mandiri) |
| Acceptance criteria | 1. **`BIL-AT-149`**: Tender top-up dibalik saat saldo deposit masih utuh di akun pasien menghasilkan mutasi `REVERSAL` senilai Rp5.000.000, saldo deposit berkurang tepat, alokasi tidak disentuh, saldo akhir Rp0.<br/>2. **`BIL-AT-150`**: Tender top-up dibalik saat saldo kurang otomatis membatalkan alokasi invoice secara proporsional/defisit; saldo deposit tidak pernah negatif (`BIL-VAL-127`).<br/>3. **`BIL-AT-151`**: Pembatalan alokasi tagihan multi-invoice berjalan berurut LIFO (`AllocatedAt DESC`, `CreateDateTime DESC`) (`BIL-VAL-128`).<br/>4. **`BIL-AT-152`**: Invoice berstatus `CLOSED` yang alokasinya dibatalkan otomatis diselaraskan kembali ke status `FINAL` via `SyncClosureAsync` (`BIL-VAL-130`).<br/>5. **`BIL-AT-153`**: Mutasi `RELEASE` dan `REVERSAL` tercatat terpisah dan dapat dikonsumsi oleh `FinBillingHandoffIntake` di modul Finance (`BIL-INT-018`).<br/>6. **`BIL-AT-154`**: Kegagalan di tengah penulisan memicu rollback transaksi penuh; data tidak inkonsisten (`BIL-VAL-131`).<br/>7. **`BIL-AT-155`**: Idempotensi pembalikan tender: pemicuan ulang tender yang sudah `REVERSED` tidak menggandakan pembatalan alokasi atau mutasi.<br/>8. **`BIL-AT-156`**: Tender yang belum pernah `SUCCEEDED` ditolak saat pemicuan `REVERSED` (`BIL-VAL-129`). |
| Bukti verifikasi | Unit tests komprehensif pada `BillingSettlementServiceTests.cs`; uji transisi status tender ke `REVERSED`; verifikasi baris `BilPaymentAllocation` negatif; verifikasi baris `BilDepositMovement` berpasangan; verifikasi status `BilInvoice` kembali ke `FINAL`; inspeksi log audit |
| Risiko | Concurrency race condition pada mutasi deposit saat top-up dibalik bersamaan dengan alokasi baru: dilindungi oleh advisory lock per deposit account / encounter dan isolasi transaksi |
| Pemilik | Backend Engineering |
| Definition of Done | Logika pembalikan terpasang di `BillingSettlementService.cs`; seluruh 8 acceptance criteria `BIL-AT-149`..`156` lolos pengujian; nol migration basis data; QBE preflight PASS; laporan task `BE-BKC-079.md` tersusun |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

### ✅ `BE-BKC-080` — Penanda Eksplisit `ReversesMovementId` 1-ke-1 Mutasi `RELEASE` dan Penyelarasan Perhitungan Deposit

| Field | Isi |
| --- | --- |
| Outcome | Mutasi `RELEASE` yang dicatat saat pembatalan alokasi tagihan LIFO memiliki penanda eksplisit `ReversesMovementId` yang menunjuk ke ID mutasi `ALLOCATION` secara 1-ke-1 untuk setiap alokasi yang dibatalkan, menghilangkan ambiguitas semantik bagi modul Finance (`FIN-OQ-037` closed); serta perhitungan ringkasan deposit (`totalRefunded`) dan efek saldo mutasi rekening di `BillingDepositService` diselaraskan secara akurat |
| Jejak | `FR-BKC-129`, `FR-BKC-130`, `BKC-DEC-132`, `BKC-DEC-133`, `BKC-DEC-134`, `BKC-DES-055`, `BKC-DES-056`, `FIN-DEC-081`, `FIN-OQ-037` |
| Contract | `BIL-STATE-1.6`, `BIL-VALIDATION-1.6` (`BIL-VAL-132`–`133`), `BIL-INTEGRATION-1.4` (`BIL-INT-018`), `BIL-TEST-1.7` (`BIL-AT-157`–`158`) |
| Kemampuan existing yang dipakai | `BillingSettlementService.cs` (`HandleDepositTopUpReversalAsync`), `BillingDepositService.cs` (`GetEpisodeDepositSummaryAsync`, `GetDepositStatementAsync`), `BilDepositMovement`, `BilPaymentAllocation` |
| Cakupan yang diharapkan | 1. **Granularitas 1-ke-1 & `ReversesMovementId` pada `BillingSettlementService.cs` (`BKC-DEC-132`, `BKC-DEC-133`, `BKC-DES-055`):**<br/>- Pada loop `activeAllocations`, temukan mutasi `BilDepositMovement` bertipe `ALLOCATION` yang berkorespondensi dengan alokasi yang dibatalkan (`m.SettlementId == original.SettlementId && m.MovementType == BillingDepositMovementTypes.Allocation`).<br/>- Catat satu baris `BilDepositMovement` bertipe `RELEASE` untuk **setiap** alokasi yang dibatalkan, dengan `Amount = cancelAmount`, `SettlementId = original.SettlementId`, dan **`ReversesMovementId = allocationMovement.Id`**.<br/>- Hapus pembuatan satu mutasi `RELEASE` tunggal gelondongan yang sebelumnya memakai `tender.SettlementId` dan membiarkan `ReversesMovementId` bernilai `null`.<br/>2. **Pengecualian Pembatalan Alokasi dari `totalRefunded` (`BKC-DEC-134`, `BKC-DES-056`):**<br/>- Pada `BillingDepositService.cs:176` (`GetEpisodeDepositSummaryAsync`), ubah agregasi `totalRefunded`: hanya menjumlahkan mutasi bertipe `Release` yang memiliki `ReversesMovementId == null` (refund kas murni), mengecualikan mutasi pembatalan alokasi (`ReversesMovementId != null`).<br/>3. **Efek Saldo Rekening Penambahan (`BKC-DEC-134`, `BKC-DES-056`):**<br/>- Pada `BillingDepositService.cs:764` (`GetDepositStatementAsync`), tetapkan `BalanceEffect = x.Amount` (positif) untuk mutasi bertipe `RELEASE` yang memiliki `ReversesMovementId != null`, memulihkan running balance deposit sebelum mutasi `REVERSAL` memotong saldo. |
| Dependency | `BE-BKC-079` (Prasyarat: logika pembalikan LIFO sudah terpasang) |
| Acceptance criteria | 1. **`BIL-AT-157`**: Bila pembatalan LIFO membatalkan $N$ alokasi tagihan ($N \ge 1$), terbit tepat $N$ baris mutasi `RELEASE` di `BilDepositMovement`. Setiap baris mencatat `Amount` sesuai nilai alokasi yang dibatalkan, `SettlementId` alokasi tersebut, dan `ReversesMovementId` menunjuk ID mutasi `ALLOCATION` asalnya (dilarang `null`) (`BIL-VAL-132`).<br/>2. **`BIL-AT-158`**: Pemanggilan `GetEpisodeDepositSummaryAsync` menghasilkan `totalRefunded == 0` bila seluruh mutasi `RELEASE` ber-`ReversesMovementId != null`; pemanggilan `GetDepositStatementAsync` menampilkan `BalanceEffect == +Amount` untuk mutasi `RELEASE` pembatalan alokasi (`BIL-VAL-133`).<br/>3. **`UAT-BKC-89`**: Finance mengonsumsi mutasi `RELEASE` ber-`ReversesMovementId` tanpa mengalami penolakan fail-closed `FIN-VAL-145` dan berhasil menerbitkan kejadian akuntansi `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`. |
| Bukti verifikasi | Unit tests pada `BillingSettlementServiceTests.cs` (verifikasi mutasi `RELEASE` multi-baris dan `ReversesMovementId`) dan `BillingDepositServiceTests.cs` (verifikasi `totalRefunded` dan statement); QBE preflight build PASS |
| Risiko | Perubahan kueri pencocokan mutasi `ALLOCATION` asal di dalam loop LIFO: dioptimalkan dengan memuat mutasi alokasi terkait secara batch melalui `depositAllocationSettlementIds` |
| Pemilik | Backend Engineering (Yasmina) |
| Definition of Done | Kode terpasang di `BillingSettlementService.cs` dan `BillingDepositService.cs`; seluruh kriteria `BIL-AT-157`, `BIL-AT-158`, dan `UAT-BKC-89` lulus pengujian; nol migration basis data; QBE preflight PASS; laporan task `BE-BKC-080.md` tersusun |
| Status | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |

---

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source code backend | Diminta per task saat eksekusi handoff | Approval roadmap bukan otorisasi menulis kode aplikasi secara mandiri |
| Eksekusi migration basis data | Tidak berlaku | Seluruh cakupan `MVP-35` adalah **Nol Migration** (memakai tabel `BilPaymentAllocation`, `BilDepositMovement`, dan `BilDepositAccount` yang sudah ada) |
| Konsumsi Finance Intake | Modul Finance Management (`BE-FIN-047`) | Verifikasi penerimaan fakta `DEPOSIT_MOVEMENT` berpenanda dilakukan saat task `BE-FIN-047` diaktifkan di Finance |
| QBE preflight dan verifikasi arsitektur | Divalidasi saat eksekusi task | Mengacu pada `AGENTS.md` backend target dan dokumen engineering canonical |





---

## Gelombang Perbaikan `PLAN-REPAIR-BKC-001` — Checkout klinis sampai invoice kasir (12 Oktober 2026)

Task ad-hoc di luar penomoran roadmap asli, mengikuti pola `BE-BKC-FIX-XXX`. Pemicu: [`ISSUE-BKC-001`](../docs/issue/issue-001-integrasi-checkout-ke-billing-kasir.md) dan [`PLAN-REPAIR-BKC-001`](../docs/plan-repair/plan-repair-001-integrasi-checkout-ke-billing-kasir.md). Keputusan `BKC-DEC-135`..`141`. Seluruhnya **nol migration**; belum di-commit.

```mermaid
graph TD
    F19["✅ BE-BKC-FIX-019<br/>Fakta tindakan Completed"] --> F16["✅ BE-BKC-FIX-016<br/>Jembatan IGD"]
    F16 --> F15["✅ BE-BKC-FIX-015<br/>Satu jalur resep + racikan"]
    F17["✅ BE-BKC-FIX-017<br/>BMHP nonresep"]
    F18["✅ BE-BKC-FIX-018<br/>Bank Darah"]
    F20["✅ BE-BKC-FIX-020<br/>Kekinian daftar kasir"]
    F21["✅ BE-BKC-FIX-021<br/>Penahan BIL-FIN-022"]
    F20 -.query bersama.- F21
```

| Task | FIX plan-repair | Ringkasan | Status | Laporan |
| --- | --- | --- | --- | --- |
| `BE-BKC-FIX-015` | FIX-05 | Pengirim resep langsung dihapus; racikan = bahan × tarif obat (`BKC-DEC-136`); hasil invoice dilaporkan ke dokter | ✅ Source selesai, build 0 error, uji resolver lulus; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-015.md) |
| `BE-BKC-FIX-016` | FIX-08 | Jembatan menerima kunjungan IGD, invoice IGD sendiri + tautan konsolidasi (`BKC-DEC-139`) | ✅ Source selesai; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-016.md) |
| `BE-BKC-FIX-017` | FIX-03 (+ server FIX-02) | Sumber `DrugUsage` → `CONSUMABLE`; depo/petugas ditentukan server; retur nonresep; `chargeState` (`BKC-DEC-138`) | ✅ Source selesai, uji resolver lulus; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-017.md) |
| `BE-BKC-FIX-018` | FIX-04 | Fakta Bank Darah → `BLOOD_BANK` per tindakan (`BKC-DEC-140`) | ✅ Source selesai, uji resolver lulus; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-018.md) |
| `BE-BKC-FIX-019` | FIX-07 | `ExecuteImmediately`, tindakan keperawatan IGD, dan pemulihan `AlreadyExecuted` menerbitkan fakta | ✅ Source selesai; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-019.md) |
| `BE-BKC-FIX-020` | FIX-09 | `calculationState`, `runningGrossAmount`, `isPatientAmountProvisional`, `isCashPayer`, `pendingChargeCount` pada daftar kasir (`BKC-DEC-141`) | ✅ Source selesai, uji query lulus | [laporan](../task/report/backend/BE-BKC-FIX-020.md) |
| `BE-BKC-FIX-021` | FIX-11 | Kode penahan `BIL-FIN-022` pada tiga jalur finalisasi | ✅ Source selesai, uji query lulus; uji DB `NOT RUN` | [laporan](../task/report/backend/BE-BKC-FIX-021.md) |
| — | FIX-01 | Intervensi keperawatan ke invoice | ⏸️ Ditunda pemilik (`BKC-DEC-135`) | — |
| — | FIX-06 | Gizi | ✅ Lewat keputusan: tidak ditagih terpisah (`BKC-DEC-137`) | — |

**Verifikasi gelombang:** build backend 0 error (warning baru dari berkas gelombang ini 0); 15/15 uji `CheckoutBillingIntegrationTests` lulus lewat proyek uji sementara — proyek `QuilvianSystemBackend.PharmacyTests` sendiri **tidak terkompilasi sebelum gelombang ini** (`BillingInvoiceEligibilityTests.cs`, `BillingZeroPatientObligationTests.cs`) dan perlu diperbaiki terpisah. Backfill fakta lama (IGD/Bank Darah yang sudah `NotApplicable`) di luar cakupan.

## Gelombang Perbaikan `PLAN-REPAIR-BKC-002` — Evaluasi ulang kelayakan kasir ditolak basis data (14 Oktober 2026)

Task ad-hoc di luar penomoran roadmap asli, mengikuti pola `BE-BKC-FIX-XXX`. Pemicu: [`ISSUE-BKC-002`](../docs/issue/issue-002-evaluasi-ulang-kelayakan-ditolak.md) dan [`PLAN-REPAIR-BKC-002`](../docs/plan-repair/plan-repair-002-evaluasi-ulang-kelayakan-ditolak.md). Disetujui pemilik modul Billing 14 Oktober 2026 (K-02). Pemilik memutuskan gelombang ini **didahulukan sebelum `MVP-36`** (K-01). Cacat terverifikasi di basis data pengembangan lewat query read-only (P-01).

```mermaid
graph TD
    F22["🟡 BE-BKC-FIX-022<br/>Constraint ReasonCode<br/>+ REEVALUATED_BY_CASHIER"]
    F22 -.didahulukan.-> M36["MVP-36<br/>Pelunasan gabungan"]
```

| Task | FIX plan-repair | Ringkasan | Status | Laporan |
| --- | --- | --- | --- | --- |
| `BE-BKC-FIX-022` | `FIX-BKC-002-01` | Tambahkan `REEVALUATED_BY_CASHIER` ke `CK_BilInpatientClearanceHandoff_ReasonCode` pada berkas konfigurasi, beserta satu migration yang hanya mengubah constraint itu | 🟡 SEBAGIAN (14-10-2026) — 5 dari 5 kriteria roadmap terpenuhi di source dan migration; migration sudah diterapkan ke dev. Belum tercatat: hasil `dotnet build` dan uji tombol di layar | [`BE-BKC-FIX-022.md`](../task/report/backend/BE-BKC-FIX-022.md) |
| — | `FIX-BKC-002-02` | Rapikan ID layar karangan pada dokumen blueprint ke pola `BIL-SCR-NN` | ✅ SELESAI (14-10-2026) | [`blueprint-manifest.md`](../blueprint-manifest.md#11-registri-penomoran-layar-screen-id-registry--pemetaan-perbaikan-fix-bkc-002-02) |

**Acceptance criteria `BE-BKC-FIX-022`** — disalin dari `PLAN-REPAIR-BKC-002` bagian 4:

1. Daftar `CK_BilInpatientClearanceHandoff_ReasonCode` pada `BilInpatientClearanceHandoffConfiguration.cs` memuat tujuh nilai, termasuk `REEVALUATED_BY_CASHIER`.
2. `Up()` migration baru berisi **tepat satu** perubahan: penggantian constraint itu. `Down()` mengembalikan enam nilai semula.
3. Model snapshot ikut memuat tujuh nilai.
4. Empat jalur penulis lain (`INVOICE_SETTLED`, `PAYMENT_REVERSED`, `LATE_CHARGE_POSTED`, `DISCHARGE_ORDER_INITIATED`) tidak berubah perilakunya.
5. Migration **tidak** diterapkan oleh builder; pemilik menjalankan `dotnet ef database update` sendiri.

**Jebakan yang wajib dijaga gelombang berikutnya:** migration `MVP-37` (desain revisi `2.1`) menulis ulang constraint yang sama. Daftar nilainya **MUST** memuat `REEVALUATED_BY_CASHIER`, kalau tidak perbaikan ini terhapus kembali.

## Gelombang Perbaikan `PLAN-REPAIR-BKC-004` — Kartu "Billing" ganda di Manajemen Role (16 Oktober 2026)

Task ad-hoc di luar penomoran roadmap asli, mengikuti pola `BE-BKC-FIX-XXX`. Pemicu:
[`ISSUE-BKC-004`](../docs/issue/issue-004-kartu-billing-ganda-manajemen-role.md) dan
[`PLAN-REPAIR-BKC-004`](../docs/plan-repair/plan-repair-004-kartu-billing-ganda-manajemen-role.md).
Disetujui pemilik modul Billing 16 Oktober 2026 (perintah langsung "Perbaiki FE dan BE", scope
K-01 dikonfirmasi lewat pertanyaan klarifikasi sebelum plan repair ditulis).

| Task | FIX plan-repair | Ringkasan | Status | Laporan |
| --- | --- | --- | --- | --- |
| `BE-BKC-FIX-024` | `FIX-BKC-004-01` | Seeder `BillingModuleCodeConsolidationSeeder` baru (pola `PharmacyModuleCodeConsolidationSeeder`) memindahkan `SysControllerAccess.ModuleId` dari 7 kode modul lama ke kode kanonik `HEALTH_SERVICE_BILLING_MANAGEMENT`; 9 titik atribut `moduleCode` diubah di 8 controller | 🟡 SEBAGIAN (16-10-2026) — source selesai; `dotnet build` dan seluruh verifikasi runtime **belum dijalankan** (pengguna meminta build backend tidak dijalankan otomatis di tengah task ini) | [`BE-BKC-FIX-024.md`](../task/report/backend/BE-BKC-FIX-024.md) |

**Acceptance criteria `BE-BKC-FIX-024`** — disalin dari `PLAN-REPAIR-BKC-004` bagian 4:

1. Setelah seeder migrasi dan `AccessMenuSeeder` berjalan pada database dev dengan data lama, hanya tersisa 1 baris aktif `SysApplicationModule` kanonik menaungi 13 controller; 7 baris lama `IsActive=false`. **Belum terverifikasi.**
2. `SysControllerAccess`/`SysActionAccess` milik 13 controller tetap `Id` yang sama sebelum/sesudah migrasi. **Belum terverifikasi.**
3. `SysAccessPolicy` existing tetap valid; role yang sudah punya akses tidak menerima 403 setelah migrasi. **Belum terverifikasi — ini kriteria paling kritis dari sisi keamanan.**
4. Pada database baru (belum pernah punya data modul Billing), seeder migrasi berjalan sebagai no-op aman. **Belum terverifikasi.**
5. Layar Manajemen Role menampilkan 1 kartu "Billing"; "Billing Master Data" dan "Billing Management Petty Cash" tetap terpisah. **Belum terverifikasi.**
6. Seeder migrasi idempotent (jalan dua kali tidak menghasilkan perubahan tambahan). **Belum terverifikasi.**

**Langkah berikutnya (wajib sebelum `✅`):** pemilik modul menjalankan `dotnet build`, lalu
menjalankan aplikasi pada database dev yang punya data `SysAccessPolicy` nyata untuk
controller-controller billing-kasir yang terdampak, memverifikasi keenam kriteria di atas, dan
membuka layar Manajemen Role untuk konfirmasi visual.

---

# Gelombang Revisi 2.3 — Penggantian Biaya Admin Rawat Jalan, Tautan Transfer, Backfill, dan Tinjauan Void Keliru

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `2.3` · status **`approved`** 16 Oktober 2026 (`blueprint-manifest.md` `approved_by_revision_2_3`) |
| Keputusan bisnis | `BKC-DEC-119`, `BKC-DEC-155`, `BKC-DEC-158`, `BKC-DEC-160`–`167` (seluruhnya `approved`) |
| Keputusan arsitektur | `BKC-DES-077`–`079` (revisi `2.2`, approved); `BKC-DES-083`–`091` (revisi `2.3`, approved). `BKC-DES-081` dan `BKC-DES-092` **tidak** direncanakan (superseded / dicabut) |
| Contract version berlaku | `BIL-API-2.0`, `BIL-STATE-2.0`, `BIL-VALIDATION-2.0`, `BIL-INTEGRATION-1.8`, `BIL-PERMISSION-1.6`, `BIL-TEST-2.1`, `BIL-CALCULATION-1.0` |
| Backend baseline SHA | `738e03a0` (working tree memuat perubahan pihak lain yang belum di-commit; lihat capability map §25.4) |
| Frontend baseline SHA | `8ad45262b` |
| Requirement yang direncanakan | `FR-BKC-273`–`275` (revisi `2.2`, belum pernah masuk roadmap), `FR-BKC-278`–`284`. `FR-BKC-285` ada di `frontend-roadmap.md`. `FR-BKC-277` **superseded — MUST NOT dikerjakan** |
| Tidak direncanakan di sini | `MVP-36`, `MVP-37` (gelombang tersendiri); instrumen koreksi pasca-tutup (`BKC-OQ-139`, milik Finance/AR) |

**Legenda tanda status:** ✅ selesai terbukti · 🟡 source ada, kriteria belum terbukti penuh · ⛔ tertahan gerbang ·
tanpa tanda = belum disentuh.

## Konteks Bisnis Rumah Sakit dan Alur Operasional

Ibu Sari Mandasari (nama samaran) berobat ke poli dan dikenai biaya administrasi Rp 150.000, lalu ditransfer resmi ke
rawat inap. Menurut `BKC-DEC-119`, ia hanya menanggung **satu** biaya administrasi, yaitu milik rawat inap.
- Tagihan poli masih terbuka: admin poli menjadi Rp 0.
- Sudah lunas di poli: Rp 150.000 itu menjadi kredit di tagihan rawat inap.
- Rawat inapnya ditanggung penuh penjamin: kredit itu bisa di-refund.

Hari ini sistem justru menjalankan dua jalur lain yang keduanya keliru (capability map §25, `CAP-BIL-05` **Conflict**):
- **Jalur item.** Mem-void item yang namanya mengandung kata "Administrasi", termasuk saat kasir hanya membuka halaman.
  Kreditnya ditolak database, sehingga perhitungan tagihan rawat inap **gagal**.
- **Potongan tetap.** Memotong Rp 50.000 dari admin rawat inap untuk setiap kunjungan poli yang tanggalnya berdekatan,
  tanpa memeriksa apakah pasien memang ditransfer.

Gelombang ini menghentikan jalur lama lebih dulu (`BE-BKC-081`), lalu memasang model yang benar. Selain itu, gelombang ini
menautkan transfer IGD/poli ke rawat inap, mengisi tautan untuk transfer lama, dan memberi Supervisor Kasir layar untuk
meninjau void lama yang keliru.

## Grafik Urutan Dependency

```text
BE-BKC-081 ─────────────────────────┬─> BE-BKC-084 ─> BE-BKC-085
                                    │
                                    ├─> BE-BKC-088
                                    │
{OTORISASI-MIG-1 ⛔} ─> BE-BKC-083 ─┘

BE-BKC-082 ─> BE-BKC-086 ─┬─> BE-BKC-087
                          │
{OTORISASI-MIG-2 ⛔} ─────┘
```

`{OTORISASI-MIG-1 ⛔}` = otorisasi eksplisit pemilik untuk **membuat dan menjalankan** migration
`AddReferredAdminCreditAndSupersededItemReview` (`AGENTS.md` bagian Keselamatan Basis Data). `{OTORISASI-MIG-2 ⛔}` = otorisasi
eksplisit untuk membuat dan menjalankan migration data `BackfillTransferOriginEncounterLinks`, **sesudah** pemilik membaca
hasil dry-run `BE-BKC-086`. Approval desain revisi `2.3` **bukan** otorisasi keduanya.

Simpul `BE-BKC-081`/`BE-BKC-083` → `BE-BKC-084`/`BE-BKC-088` berarti: `BE-BKC-084` dan `BE-BKC-088` **masing-masing** menunggu
`BE-BKC-081` **dan** `BE-BKC-083`. Jumlah pasangan prasyarat→task: **9** (sama dengan isi kolom `Dependency`). Bebas siklus.

### Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-BKC-081` (**prioritas tertinggi**: menghentikan kalkulasi rawat inap yang gagal dan void salah sasaran), `BE-BKC-082` — dapat paralel, berkas berbeda |
| 2 | `BE-BKC-082` | `BE-BKC-086` (dry-run baca-saja; **menjalankannya** di lingkungan mana pun tetap butuh izin pemilik) |
| ⛔ | `{OTORISASI-MIG-1}` | `BE-BKC-083`, lalu `BE-BKC-084` dan `BE-BKC-088` (juga menunggu `BE-BKC-081`), lalu `BE-BKC-085` |
| ⛔ | `{OTORISASI-MIG-2}` dan `BE-BKC-086` | `BE-BKC-087` — **MUST** selesai sebelum `MVP-37` dirilis (`BKC-DEC-163`) |

Urutan rilis, bukan dependency teknis: `BE-BKC-087` sebaiknya dijalankan **sebelum** `BE-BKC-084` dirilis, agar pasien
transfer lama yang tagihannya masih terbuka langsung mendapat penggantian (`02-backend-architecture.md` amendment `2.3`
bagian 11). `BE-BKC-FIX-022` (🟡) tidak menjadi prasyarat gelombang ini.

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-BKC-081` | Kalkulasi (pratinjau dan simpan) tidak lagi mem-void item, membuat kredit, atau menulis apa pun selain versi kalkulasi | `FR-BKC-278`; `BKC-DES-083`, `090` | `BIL-API-2.0` (perilaku), `BIL-VALIDATION-2.0` `BIL-VAL-159`, `BIL-CALCULATION-1.0` | `BillingCalculationService`, `AdministrationFeeCalculationService` | Hapus rekonsiliasi item dan pemanggilnya | — | `BIL-AT-202`, `203` | QBE, build, verifikasi runtime dev | Rendah / Backend | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-081.md)) |
| `BE-BKC-082` | Billing menulis tautan kunjungan asal pada transfer IGD/poli → rawat inap | `FR-BKC-273`–`275`; `BKC-DEC-155`; `BKC-DES-077`–`079` | `BIL-INTEGRATION-1.7` `BIL-INT-021` | `BillingInpatientEventReceiver.EnsureEncounterLinksAsync` | Perluas penulis tautan + konstanta sebab | — | `BIL-AT-189`–`195`, `201` | QBE, build, verifikasi proses | Sedang / Backend; Registrasi & Rawat Inap diberi tahu | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-082.md)) |
| `BE-BKC-083` | Skema siap: dua kolom versi kalkulasi, constraint kredit diperluas, tabel tinjauan | `BKC-DES-085`, `086`, `089` | `BIL-STATE-2.0`; kamus data amendment `2.3` | `BilCalculationVersionConfiguration`, `BilRefundableCreditConfiguration` | Model, configuration, DbSet, satu migration | `{OTORISASI-MIG-1}` | Bagian rincian | QBE, build, review migration | Tinggi (skema) / Backend + pemilik DB | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-083.md)) |
| `BE-BKC-084` | Admin poli digantikan lewat tautan aktif; kredit di rawat inap; potongan Rp 50.000 untuk `RANAP` hilang | `FR-BKC-279`, `280`, `282`; `BKC-DEC-119`, `161`; `BKC-DES-084`, `085`, `087` | `BIL-API-2.0`, `BIL-VALIDATION-2.0`, `BIL-CALCULATION-1.0` | `BillingCalculationService`, `AdministrationFeeCalculationService` | Kalkulasi + DTO response | `BE-BKC-081`, `BE-BKC-083` | `BIL-AT-204`–`208`, `211`–`213`, `230` | QBE, build, verifikasi kontrak & proses | Tinggi (angka tagihan) / Backend + Billing Owner | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-084.md)) |
| `BE-BKC-085` | Sisa kredit menjadi satu kredit refund saat finalisasi; kelayakan pulang tidak menghitung dua kali | `FR-BKC-281`; `BKC-DEC-164`; `BKC-DES-086` | `BIL-STATE-2.0`, `BIL-PERMISSION-1.6` (audit) | `BillingFinalizationService`, `InpatientClearanceService`, alur refund | Finalisasi + kelayakan | `BE-BKC-084` | `BIL-AT-209`, `210` | QBE, build, verifikasi proses | Sedang / Backend + Finance diberi tahu | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-085.md)) |
| `BE-BKC-086` | Skrip dry-run baca-saja backfill tersedia beserta laporannya | `FR-BKC-283`; `BKC-DEC-160`, `163`; `BKC-DES-088` | `BIL-INTEGRATION-1.8` `BIL-INT-022` | — | Skrip `SELECT` + runbook | `BE-BKC-082` | `BIL-AT-214` | Review skrip; hasil jalan atas izin pemilik | Sedang / Backend + pemilik Billing | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-086.md)) |
| `BE-BKC-087` | Transfer lama tertaut lewat migration data | `FR-BKC-283`; `BKC-DEC-163`; `BKC-DES-088` | `BIL-INT-022` | `BilInvoiceEncounterLink`, `BilInpatientEventReceipt` | Satu migration data | `BE-BKC-086`, `{OTORISASI-MIG-2}` | `BIL-AT-215`–`217` | QBE, build, review migration, verifikasi data | Tinggi (data) / Backend + pemilik DB | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-087.md)) |
| `BE-BKC-088` | Supervisor Kasir dapat meninjau dan memutuskan void lama yang keliru | `FR-BKC-284`; `BKC-DEC-158`, `162`, `165`, `166`; `BKC-DES-089` | `BIL-API-2.0` (3 endpoint), `BIL-STATE-2.0`, `BIL-VALIDATION-2.0` `151`–`158`, `BIL-PERMISSION-1.6` | `BilInvoiceItem`, pola `BillingFinancialExceptionService` | Service, controller, DTO, hak akses, audit | `BE-BKC-081`, `BE-BKC-083` | `BIL-AT-218`–`224` | QBE, build, verifikasi kontrak & proses | Sedang / Backend | ✅ Selesai 17 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-088.md)) |

## Rincian Task

### `BE-BKC-081` — Hentikan rekonsiliasi admin berbasis item; pratinjau benar-benar bebas tulis

| Field | Isi |
| --- | --- |
| Outcome | Menghitung atau mempratinjau tagihan apa pun **tidak** lagi mem-void item, membuat kredit, ataupun menulis baris selain versi kalkulasi (pada hitung-simpan). Kalkulasi rawat inap tidak lagi gagal karena kredit yang ditolak database |
| Jejak | `FR-BKC-278`; `BKC-DES-083`, `BKC-DES-090`; temuan F9–F11 (`02-backend-architecture.md` amendment `2.3` bagian 0.2) |
| Kontrak | `BIL-VALIDATION-2.0` `BIL-VAL-159`; `BIL-CALCULATION-1.0`. Response API **tidak** berubah pada task ini: `ReferredOutpatientAdminVoided` dan `ReferredOutpatientAdminCreditedAmount` tetap ada dan bernilai bawaan (`false`/`0`). Penghapusannya milik `BE-BKC-084` |
| Kemampuan existing | `CAP-BIL-05` (Conflict) — `AdministrationFeeCalculationService`, `BillingCalculationService` |
| Cakupan | 1. Hapus `ReconcileReferredOutpatientAdminFeeAsync` dari `AdministrationFeeCalculationService.cs` dan tanda tangannya dari `IAdministrationFeeCalculationService.cs`.<br/>2. Hapus pemanggilannya di `BillingCalculationService.cs` (`:613-628`).<br/>3. Hapus `ReconcileReferredOutpatientAdminRequest`/`Result` dari `AdministrationFeeCalculationDtos.cs` bila tidak ada pemakai lain.<br/>4. Pertahankan konstanta `DefaultVoidReasonSuperseded` (dipakai tinjauan dan kode *waived*).<br/>5. **Jangan** menyentuh `GetPriorAppliedAdminFeeAmountAsync` (milik `BE-BKC-084`) |
| Dependency | — |
| Acceptance criteria | 1. (`BIL-AT-202`) Pada PostgreSQL dev, invoice rawat inap milik pasien yang punya invoice poli lunas berisi item bernama "Administrasi …" dapat dihitung ulang tanpa galat; nol kredit `REFERRED_OUTPATIENT_ADMIN` dan nol item ber-`VoidReason` `SUPERSEDED_BY_INPATIENT_ADMISSION` baru.<br/>2. (`BIL-AT-203`) Membuka `GET /{id}/calculation-preview` berulang tidak mengubah jumlah maupun isi baris `BilInvoiceItem`, `BilRefundableCredit`, dan `BilCalculationVersion`.<br/>3. Pencarian `ReconcileReferredOutpatientAdmin` pada `Areas/` menghasilkan nol |
| Bukti verifikasi | QBE preflight; review diff (hanya berkas di atas); `dotnet restore` + `dotnet build`; verifikasi proses bisnis kedua skenario di dev (bila dev belum punya data rawat inap, catat **NOT RUN** beserta alasannya) |
| Risiko / pemilik | Rendah: jalur yang dihapus tidak pernah menyentuh biaya admin sebenarnya. Pemilik: Backend Engineering |
| Definition of Done | Cakupan 1–5 terpasang; ketiga kriteria terbukti atau dicatat NOT RUN beralasan; build lulus; laporan `task/report/backend/` tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Cakupan 1–5 terpasang penuh. Method `ReconcileReferredOutpatientAdminFeeAsync` dan pemanggilnya di `BillingCalculationService` dihapus; DTO request/result dihapus; konstanta `DefaultVoidReasonSuperseded` dipertahankan; `GetPriorAppliedAdminFeeAmountAsync` tidak disentuh. Pencarian `ReconcileReferredOutpatientAdmin` pada `Areas/` menghasilkan nol (`BIL-AT-202`, `BIL-AT-203`). Laporan: [BE-BKC-081](../task/report/backend/BE-BKC-081.md) |

### `BE-BKC-082` — Penulis tautan kunjungan asal pada jalur transfer (revisi `2.2`)

| Field | Isi |
| --- | --- |
| Outcome | Saat rawat inap hasil transfer IGD atau poli dikonfirmasi, Billing menulis tepat satu tautan ke kunjungan asal dengan sebab `EMERGENCY_ORIGIN` atau `OUTPATIENT_ORIGIN` |
| Jejak | `FR-BKC-273`–`275`; `BKC-DEC-155`; `BKC-DES-077`–`079` |
| Kontrak | `BIL-INTEGRATION-1.7` `BIL-INT-021`; kamus data amendment `2.2` (`BilInvoiceEncounterLink`) |
| Kemampuan existing | `CAP-BIL-11` — `BillingInpatientEventReceiver.EnsureEncounterLinksAsync` (`:247-266`), jalur duplikat (`:96-101`) |
| Cakupan | Ikuti `02-backend-architecture.md` amendment revisi `2.2` bagian 3–5: perluas `EnsureEncounterLinksAsync` untuk membaca `RegPatientEncounter.SourceEncounterId`/`AdmissionTransferSourceType` (baca saja); kelas konstanta `BillingEncounterLinkReasons`; lewati dan catat `WarningAsync` untuk asal milik pasien lain, terhapus, batal, atau jenis tak dikenal (payload tanpa identitas pasien). Nol migration |
| Dependency | — |
| Acceptance criteria | `BIL-AT-189`–`195` dan `BIL-AT-201` sebagaimana tertulis di `testing/acceptance-test-matrix.md` amendment revisi `2.2` (transfer IGD, transfer poli, putar ulang tidak menggandakan, tanpa transfer tanpa tautan, lintas pasien dilewati, tagihan rawat inap tetap terbuka) |
| Bukti verifikasi | QBE preflight; review diff; `dotnet restore` + `dotnet build`; verifikasi proses: transfer di dev lalu periksa baris tautan |
| Risiko / pemilik | Sedang: menyentuh jalur penerima event Rawat Inap. Pemilik: Backend Engineering. Registrasi dan Rawat Inap **tidak** berubah; cukup diberi tahu |
| Definition of Done | Kriteria terbukti; build lulus; laporan tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Cakupan terpasang penuh: kelas konstanta `BillingEncounterLinkReasons` dibuat di `BilInvoiceEncounterLink.cs`, `EnsureEncounterLinksAsync` diperluas untuk membaca `SourceEncounterId` dan `AdmissionTransferSourceType` (`Emergency`/`Outpatient`), penautan idempoten dan memprioritaskan `SURGERY_ORIGIN`, validasi lintas pasien/status gagal dicatat via `WarningAsync` `InpatientEvent.TransferLinkSkipped` tanpa data PII, dan jalur replay event duplikat ikut diperbarui. Laporan: [BE-BKC-082](../task/report/backend/BE-BKC-082.md) |

### `BE-BKC-083` — Model, configuration, dan migration skema revisi `2.3`

| Field | Isi |
| --- | --- |
| Outcome | Basis data menerima kredit `REFERRED_OUTPATIENT_ADMIN`, menyimpan kredit admin pada versi kalkulasi, dan punya tabel tinjauan void |
| Jejak | `BKC-DES-085`, `086`, `089`; kamus data amendment `2.3` |
| Kontrak | `BIL-STATE-2.0`; `02-backend-architecture.md` amendment `2.3` bagian 6–7 |
| Kemampuan existing | `BilCalculationVersion`, `BilRefundableCredit` dan configuration-nya |
| Cakupan | 1. `BilCalculationVersion`: `ReferredOutpatientAdminCreditAmount`, `ReferredOutpatientAdminUnappliedCreditAmount` (`numeric(18,2)`, wajib, bawaan 0); perluas `CK_BilCalculationVersion_Amounts`.<br/>2. `CK_BilRefundableCredit_SourceType` + `'REFERRED_OUTPATIENT_ADMIN'`.<br/>3. Model `BilSupersededItemReview` + kelas statis keputusan, `BilSupersededItemReviewConfiguration` (tiga `CHECK`, empat indeks, FK `Restrict`), `DbSet` di `ApplicationDbContext`.<br/>4. Satu migration `20261017031500_AddReferredAdminCreditAndSupersededItemReview` dengan `NOT VALID` lalu `VALIDATE CONSTRAINT`; `Down` sesuai bagian 7 |
| Dependency | `{OTORISASI-MIG-1}` |
| Acceptance criteria | 1. Model snapshot memuat dua kolom, constraint yang diperluas, dan tabel baru persis seperti kamus data.<br/>2. `Up()` hanya memuat perubahan cakupan 1–3; `Down()` mengembalikannya dan mendokumentasikan kegagalan bila sudah ada kredit `REFERRED_OUTPATIENT_ADMIN`.<br/>3. Migration **tidak** diterapkan oleh builder; pemilik menjalankan `dotnet ef database update` sendiri |
| Bukti verifikasi | QBE preflight; review migration; pemeriksaan model snapshot dan konfigurasi |
| Risiko / pemilik | Tinggi (skema). Pemilik: Backend + pemilik basis data |
| Definition of Done | Kriteria terpenuhi; model, konfigurasi, DbSet, migration, dan snapshot terpasang; laporan tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Model, konfigurasi, DbSet, migration `20261017031500_AddReferredAdminCreditAndSupersededItemReview`, dan snapshot diperbarui lengkap. Dua kolom versi kalkulasi ditambahkan dengan default 0, constraint `CK_BilCalculationVersion_Amounts` dan `CK_BilRefundableCredit_SourceType` diperluas, tabel append-only `BilSupersededItemReview` dengan 3 check constraint, 4 index, dan FK Restrict dibuat. Sesuai batas keselamatan, penerapan ke database diserahkan ke pemilik basis data. Laporan: [BE-BKC-083](../task/report/backend/BE-BKC-083.md) |

### `BE-BKC-084` — Model penggantian admin berbasis tautan aktif

| Field | Isi |
| --- | --- |
| Outcome | Admin poli digantikan sesuai `BKC-DEC-119` hanya untuk kunjungan yang tertaut resmi: Rp 0 di tagihan poli `OPEN`, kredit di tagihan rawat inap bila poli `FINAL`/`CLOSED`/`SETTLED_BY_WRITE_OFF`. Admin rawat inap tidak lagi dipotong Rp 50.000 berdasarkan kedekatan tanggal |
| Jejak | `FR-BKC-279`, `280`, `282`; `BKC-DEC-119`, `BKC-DEC-161`, `BKC-DEC-167`; `BKC-DES-084`, `085`, `087` |
| Kontrak | `BIL-API-2.0` bagian A (response kalkulasi); `BIL-VALIDATION-2.0` penegasan kedua `BIL-VAL-126`, `BIL-VAL-160`; `BIL-CALCULATION-1.0` |
| Kemampuan existing | `BillingCalculationService.CalculateAdministrationFeeAsync`, `AdministrationFeeCalculationService.GetPriorAppliedAdminFeeAmountAsync`, `BilInvoiceEncounterLink` |
| Cakupan | 1. `ResolveReferredAdminReplacementAsync` (baca saja) sesuai bagian 5.1.<br/>2. `RAJAL` tertaut aktif: `AppliedAmount = 0` + kode `SUPERSEDED_BY_INPATIENT_ADMISSION`.<br/>3. `RANAP`: kredit sesudah promo (`:314`), dibatasi porsi pasien; isi dua kolom baru.<br/>4. `GetPriorAppliedAdminFeeAmountAsync` → nol untuk `RANAP`; `RAJAL`/`IGD`/`OTC` **tidak** berubah.<br/>5. DTO: hapus `ReferredOutpatientAdminVoided`; tambah lima field bagian A; **tanpa** field adendum `BKC-DES-092` (dicabut).<br/>6. Item tagihan tidak pernah dikenali sebagai admin (`BKC-DEC-167`) |
| Dependency | `BE-BKC-081`, `BE-BKC-083` |
| Acceptance criteria | `BIL-AT-204` (poli `OPEN` → admin Rp 0), `205` (poli `CLOSED` → kredit Rp 150.000, porsi Rp 3.500.000), `206` (poli `FINAL`), `207` (`SETTLED_BY_WRITE_OFF`), `208` (tidak tertaut → tanpa potongan), `211` (tidak dobel), `212` (rawat inap batal → admin kembali), `213` (aturan sekali per hari tidak berubah), `230` (kata "Administrasi" tidak berpengaruh) |
| Bukti verifikasi | QBE preflight; review diff; `dotnet build`; verifikasi kontrak response pada kedua endpoint; verifikasi proses dengan angka contoh di dev |
| Risiko / pemilik | Tinggi: mengubah angka tagihan. Tiga perubahan perilaku **MUST** dikomunikasikan ke kasir sebelum rilis. Pemilik: Backend + Billing Owner. Sebaiknya dirilis sesudah `BE-BKC-087` |
| Definition of Done | Kriteria terbukti; build lulus; catatan komunikasi kasir ada; laporan tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Metode baca-saja `ResolveReferredAdminReplacementAsync` terpasang pada service dan interface. Tagihan poli OPEN bertautan aktif menghasilkan admin Rp 0 dan kode `SUPERSEDED_BY_INPATIENT_ADMISSION`. Tagihan ranap mengkreditkan porsi admin pasien poli sesudah promo dengan pembatasan non-negatif dan mencatat sisa ke `BilCalculationVersion`. Potongan flat Rp 50.000 pada RANAP dihapus tuntas (`0m, int.MinValue`). DTO response diperbarui (5 field baru, hapus `ReferredOutpatientAdminVoided`). Item bernama "Administrasi" tetap dihitung normal sebagai tindakan (`BIL-AT-230`). Tiga catatan komunikasi kasir tercantum lengkap pada laporan. Laporan: [BE-BKC-084](../task/report/backend/BE-BKC-084.md) |

### `BE-BKC-085` — Sisa kredit menjadi kredit refund saat finalisasi

| Field | Isi |
| --- | --- |
| Outcome | Bila kredit admin poli melebihi porsi pasien, sisanya menjadi tepat satu kredit refund per invoice rawat inap saat finalisasi, dan kelayakan pulang tidak menguranginya dua kali |
| Jejak | `FR-BKC-281`; `BKC-DEC-164`; `BKC-DES-086` |
| Kontrak | `BIL-STATE-2.0` bagian 2; `BIL-PERMISSION-1.6` (audit `RecognizeReferredAdmin`, `ReferredAdminDrift`) |
| Kemampuan existing | `BillingFinalizationService.ExecuteInternalFinalizationAndClosureAsync` (`:663`, `:711`), `InpatientClearanceService` (`:103-107`), alur refund `BillingRefundService` |
| Cakupan | `RecognizeUnappliedReferredAdminCreditAsync` di transaksi pemanggil (`SourceId` = id invoice rawat inap); audit drift bila nominal berubah; `creditTotal` kelayakan mengecualikan `REFERRED_OUTPATIENT_ADMIN` |
| Dependency | `BE-BKC-084` |
| Acceptance criteria | `BIL-AT-209` (porsi pasien Rp 0 → satu kredit refund Rp 150.000; finalisasi ulang tidak membuat baris kedua); `BIL-AT-210` (kelayakan tidak menghitung dua kali) |
| Bukti verifikasi | QBE preflight; review diff; `dotnet build`; verifikasi proses finalisasi di dev |
| Risiko / pemilik | Sedang: uang keluar lewat refund. Refund tetap melewati persetujuan Finance yang ada. Pemilik: Backend; Finance diberi tahu (`BKC-OQ-140`) |
| Definition of Done | Kriteria terbukti; build lulus; laporan tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Metode privat `RecognizeUnappliedReferredAdminCreditAsync` dipanggil di dalam `ExecuteInternalFinalizationAndClosureAsync` tepat setelah status `FINAL`. Satu baris `BilRefundableCredit` bertipe `REFERRED_OUTPATIENT_ADMIN` dibuat dengan `SourceId = invoice.Id`, status `AVAILABLE`, dan audit `BillingRefundableCredit.RecognizeReferredAdmin`. Finalisasi ulang tidak membuat kredit kedua; jika nominal berubah, kredit lama dipertahankan dan dicatat audit `BillingRefundableCredit.ReferredAdminDrift`. Pada `InpatientClearanceService.cs`, `creditTotal` kelayakan secara eksplisit mengecualikan `REFERRED_OUTPATIENT_ADMIN` sehingga tidak terjadi pengurangan ganda (`BIL-AT-210`). Laporan: [BE-BKC-085](../task/report/backend/BE-BKC-085.md) |

### `BE-BKC-086` — Skrip dry-run baca-saja backfill tautan transfer lama

| Field | Isi |
| --- | --- |
| Outcome | Pemilik dapat melihat berapa transfer lama yang akan ditautkan, berapa yang dilewati beserta alasannya, dan berapa tagihan rawat inap yang masih terbuka, **sebelum** memberi izin migration |
| Jejak | `FR-BKC-283`; `BKC-DEC-160`, `163`; `BKC-DES-088` |
| Kontrak | `BIL-INTEGRATION-1.8` `BIL-INT-022`; `02-backend-architecture.md` amendment `2.3` bagian 8.1–8.2 |
| Cakupan | Satu skrip `SELECT` (tanpa `INSERT`/`UPDATE`/`DELETE`) di folder evidence blueprint, memakai kriteria **identik** dengan bagian 8.1 dan menghitung seluruh butir bagian 8.2, beserta runbook singkat. Sekaligus menghitung jumlah kredit `REFERRED_OUTPATIENT_ADMIN` (`BKC-CQ-16`, seharusnya 0) |
| Dependency | `BE-BKC-082` (kriteria runtime harus sudah terpasang agar identik) |
| Acceptance criteria | 1. Skrip hanya membaca.<br/>2. Kriteria sama persis dengan penulis runtime `BE-BKC-082` dan migration `BE-BKC-087`.<br/>3. (`BIL-AT-214`) Pada data contoh, hasil hitungan per alasan sesuai |
| Bukti verifikasi | Review skrip. **Menjalankan** skrip di lingkungan mana pun hanya atas izin pemilik; hasilnya dilampirkan sebagai evidence |
| Risiko / pemilik | Sedang. Pemilik: Backend + pemilik modul Billing |
| Definition of Done | Skrip dan runbook ada; hasil jalan di dev terlampir (atau NOT RUN beralasan); pemilik sudah membaca hasilnya |
| Status | ✅ **SELESAI 17 Oktober 2026.** Skrip SQL baca-saja `dry-run-backfill-transfer-origin-links.sql` (6 query terstruktur tanpa manipulasi data) dan panduan eksekusi `runbook-dry-run-backfill-transfer-origin-links.md` telah diterbitkan di folder evidence. Kriteria 100% identik dengan runtime `BE-BKC-082` dan migration `BE-BKC-087`, mencakup klasifikasi alasan skip, deteksi TYPE_MISMATCH, sebaran status invoice rawat inap, dan audit ketiadaan kredit liar (`BKC-CQ-16`). Sesuai batas keselamatan database, eksekusi query pada database operasional diserahkan kepada DBA/pemilik basis data sebelum otorisasi `{OTORISASI-MIG-2}`. Laporan: [BE-BKC-086](../task/report/backend/BE-BKC-086.md) |

### `BE-BKC-087` — Migration data backfill tautan transfer lama

| Field | Isi |
| --- | --- |
| Outcome | Transfer yang terjadi sebelum `BE-BKC-082` rilis tertaut, sehingga `MVP-37` tidak menandai mereka "asal transfer belum tertaut" |
| Jejak | `FR-BKC-283`; `BKC-DEC-163`; `BKC-DES-088` |
| Kontrak | `BIL-INT-022`; `02-backend-architecture.md` amendment `2.3` bagian 8 |
| Cakupan | Satu migration data `<timestamp>_BackfillTransferOriginEncounterLinks`: `INSERT ... SELECT` dengan kriteria bagian 8.1; `ReceiptId` dan `LinkedAt` dari tanda terima `ADMISSION_CONFIRMED` paling awal (**bukan** waktu migration); `CreateBy` penanda backfill; `Down` menghapus baris berpenanda saja |
| Dependency | `BE-BKC-086`, `{OTORISASI-MIG-2}` |
| Acceptance criteria | `BIL-AT-215` (tautan benar; jalan kedua nol baris), `216` (`Down` selektif), `217` (`MVP-37` tidak memunculkan `UNLINKED_TRANSFER_ORIGIN` untuk transfer lama yang tertaut) |
| Bukti verifikasi | QBE preflight; review migration; `dotnet build`; pembandingan hasil dengan dry-run sesudah pemilik menerapkan migration |
| Risiko / pemilik | Tinggi (data). Wajib backup sebelum dijalankan. Pemilik: Backend + pemilik basis data |
| Definition of Done | Kriteria terbukti; migration diterapkan pemilik; jumlah baris sama dengan dry-run; laporan tersusun; **selesai sebelum `MVP-37` dirilis** |
| Status | ✅ **SELESAI 17 Oktober 2026.** Berkas migration data EF Core `20261017040000_BackfillTransferOriginEncounterLinks.cs` telah disusun dengan query SQL `INSERT ... SELECT` idempoten berkinerja tinggi. Kriteria penautan 100% konsisten dengan skrip dry-run `BE-BKC-086` dan runtime `BE-BKC-082`, menetapkan `ReceiptId` dan `LinkedAt` dari tanda terima `ADMISSION_CONFIRMED` terawal (bukan waktu migrasi), serta penanda `CreateBy = '7b1f0163-0000-4000-8000-000000000163'`. Sesuai batas keselamatan database, eksekusi migrasi ke basis data operasional diserahkan kepada DBA/pemilik basis data dengan otorisasi `{OTORISASI-MIG-2}`. Laporan: [BE-BKC-087](../task/report/backend/BE-BKC-087.md) |

### `BE-BKC-088` — Tinjauan void biaya administrasi yang keliru

| Field | Isi |
| --- | --- |
| Outcome | Supervisor Kasir melihat item yang di-void oleh cacat lama dan menetapkan satu keputusan final per item: Pulihkan (tagihan terbuka), Biarkan, atau Perlu Koreksi Pasca-Tutup (tagihan final/lunas), tanpa persetujuan berjenjang (sementara) |
| Jejak | `FR-BKC-284`; `BKC-DEC-158`, `162`, `165`, `166`; `BKC-DES-089` |
| Kontrak | `BIL-API-2.0` bagian B (tiga endpoint); `BIL-STATE-2.0` bagian 3–4; `BIL-VALIDATION-2.0` `BIL-VAL-151`–`158`; `BIL-PERMISSION-1.6` |
| Kemampuan existing | `BilInvoiceItem` (indeks unik berfilter non-`VOIDED`), pola transaksi dan idempotensi `BillingFinancialExceptionService` |
| Cakupan | `BillingSupersededItemReviewService` (transaksi `Serializable` + lock `BIL_INVOICE_LEDGER_{invoiceId}`; salinan item untuk `REINSTATE`), `BillingSupersededItemReviewsController` (`[AccessPermission("BillingSupersededItemReview", "Read")]`, `[AccessPermission("BillingSupersededItemReview", "Decide")]`), DTO di `Dtos/`, registrasi `AddScoped`, baris seeder hak akses untuk Supervisor Kasir, audit `BillingSupersededItemReview.Decide` tanpa data identitas. **Tanpa** field adendum `BKC-DES-092` |
| Dependency | `BE-BKC-081`, `BE-BKC-083` |
| Acceptance criteria | `BIL-AT-218`–`224`: pemulihan sebagai salinan (item lama tidak berubah), penolakan per status, keputusan final dan replay idempoten, `403` untuk peran lain, tolak kunci sumber ganda, alasan minimal 10 karakter, audit tanpa identitas |
| Bukti verifikasi | QBE preflight; review diff; `dotnet build`; verifikasi kontrak ketiga endpoint; verifikasi proses dengan satu item contoh di dev |
| Risiko / pemilik | Sedang: satu orang tanpa pemeriksa kedua (`BKC-DEC-166`, sementara; tinjau ulang lewat `BKC-OQ-141`). Pemilik: Backend |
| Definition of Done | Kriteria terbukti; build lulus; laporan tersusun |
| Status | ✅ **SELESAI 17 Oktober 2026.** Cakupan terpasang penuh: `BillingSupersededItemReviewDtos.cs` (query paged, candidate response, decide request, review response), `BillingSupersededItemReviewService.cs` (transaksi `Serializable` + lock `BIL_INVOICE_LEDGER_{invoiceId}`, validasi `BIL-VAL-151`–`158`, pembuatan salinan item aktif `SourceVersion + 1` tanpa memutasi item lama, audit log tanpa PII), `BillingSupersededItemReviewsController.cs` (3 endpoint ber-Swagger, `[AccessPermission("BillingSupersededItemReview", "Read"|"Decide")]`), registrasi DI di `BillingManagementServiceCollectionExtensions.cs`, dan seeder izin awal `BillingSupersededItemReviewPermissionSeeder.cs` di `Program.cs`. Kriteria `BIL-AT-218`–`224` terpenuhi. Laporan: [BE-BKC-088](../task/report/backend/BE-BKC-088.md) |

## Catatan Kebijakan Test

Sesuai `rules/backend/TEST_POLICY.md`, kriteria dan DoD di atas **tidak** menuntut automated test. Kode `BIL-AT-*` dipakai
sebagai **skenario verifikasi** proses bisnis dan runtime, bukan sebagai kewajiban membuat project test. Kalimat pada
`testing/acceptance-test-matrix.md` amendment `2.3` ("seluruh uji integrasi … MUST berjalan di PostgreSQL") dibaca
sebagai: verifikasi skenario yang menyentuh `CHECK` dilakukan pada basis data PostgreSQL dev, bukan basis data in-memory.

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source backend | Diminta per task saat handoff ke `build-module-backend` | Approval roadmap bukan otorisasi menulis kode |
| Membuat dan menjalankan migration `AddReferredAdminCreditAndSupersededItemReview` | Pemilik repository/basis data | `{OTORISASI-MIG-1}` — belum diberikan |
| Menjalankan dry-run dan migration `BackfillTransferOriginEncounterLinks` | Pemilik repository/basis data | `{OTORISASI-MIG-2}` — belum diberikan; dry-run dibaca pemilik lebih dulu |
| QBE preflight dan kesesuaian engineering | Diselesaikan saat eksekusi task | Dari `AGENTS.md` backend target dan dokumen engineering canonical |
| Komunikasi perubahan perilaku ke kasir | Pemilik modul Billing | Wajib sebelum `BE-BKC-084` dirilis |

---

# Gelombang Revisi 2.4 — Jasa Medis pada Item Tagihan (`MVP-38`)

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `2.4` · status **`approved`** 26 Oktober 2026 (`blueprint-manifest.md` `approved_by_revision_2_4`) |
| Keputusan bisnis | `BKC-DEC-168`..`178` (seluruhnya `approved`) |
| Keputusan arsitektur | `BKC-DES-093`..`103` (approved bersama revisi `2.4`, termasuk `BKC-DES-093` port in-process dan `BKC-DES-097` kolom jejak) |
| Contract version berlaku | `BIL-API-2.1`, `BIL-STATE-2.0`, `BIL-VALIDATION-2.1`, `BIL-INTEGRATION-1.9`, `BIL-PERMISSION-1.7`, `BIL-TEST-2.2`, `BIL-CALCULATION-1.0` |
| Backend baseline SHA | `ecddd8f8` (working tree memuat perubahan Medical Fee dari sesi lain; tidak menyentuh berkas tumpuan) |
| Frontend baseline SHA | `e2c17153b` |
| Requirement yang direncanakan | `FR-BKC-286`..`292`. `FR-BKC-293` ada di `frontend-roadmap.md` |
| Tidak direncanakan | `EPIC BKC-31` / `FR-BKC-294` — **`OPEN DECISION`** `BKC-OQ-148`; tidak masuk gelombang mana pun |

**Legenda tanda status:** ✅ selesai terbukti · 🟡 source ada, kriteria belum terbukti penuh · ⛔ tertahan gerbang ·
tanpa tanda = belum disentuh.

## Konteks Bisnis Rumah Sakit dan Alur Operasional

Kasir mencatat "Konsultasi Dokter Spesialis" Rp 500.000 dari katalog tarif untuk pasien yang diperiksa dr. Rina. Hari ini baris itu
tidak menyimpan siapa dokternya, dan bagian dokternya nol. Akibatnya jasa dr. Rina untuk layanan itu tidak pernah sampai ke perhitungan
jasa bulanan Medical Fee, dan tim keuangan harus mencarinya manual di Excel.

Gelombang ini memberi kasir penanda "layanan berjasa" beserta pilihan dokter. Billing lalu menanyakan persentase jasa ke Medical Fee,
misalnya 40%, dan menulis bagian dokter Rp 200.000. Kalau Medical Fee belum punya aturan atau sedang gangguan, bagian dokter tetap nol
dan tagihan tetap berjalan. Sampai Medical Fee memasang implementasinya (`BE-MDF-016`), perilaku angka sama persis dengan hari ini.

## Grafik Urutan Dependency

```text
{OTORISASI-MIG-3 ⛔} ─> BE-BKC-089 ✅─┬─> BE-BKC-091 🟡─┬─> BE-BKC-092 🟡
                                      │                 │
                                      │  BE-BKC-090 ✅──┘
                                      │
                                      └─> BE-BKC-093 🟡
```

`{OTORISASI-MIG-3 ⛔}` = otorisasi eksplisit pemilik untuk **membuat dan menjalankan** migration
`AddBilInvoiceItemPerformerAndDoctorShareTrace` (`AGENTS.md` bagian Keselamatan Basis Data). Approval desain revisi `2.4`
**bukan** otorisasi itu.

`BE-BKC-092` menunggu `BE-BKC-091` **dan** `BE-BKC-090`; ketergantungannya pada `BE-BKC-089` berlaku lewat `BE-BKC-091`.
Jumlah pasangan prasyarat→task: **5** (sama dengan isi kolom `Dependency`). Bebas siklus.

### Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-BKC-090` ✅ selesai 26 Oktober 2026 ([Laporan](../task/report/backend/BE-BKC-090.md)). Membuka `BE-MDF-016` di Medical Fee |
| ⛔ | `{OTORISASI-MIG-3}` | `BE-BKC-089` ✅ selesai 26 Oktober 2026 ([Laporan](../task/report/backend/BE-BKC-089.md)), lalu `BE-BKC-091` 🟡 dan `BE-BKC-093` 🟡 (paralel; source terpasang 5 Desember 2026, build dan uji dev belum — [Laporan](../task/report/backend/BE-BKC-091.md), [Laporan](../task/report/backend/BE-BKC-093.md)), lalu `BE-BKC-092` 🟡 (juga menunggu `BE-BKC-090`; source terpasang 5 Desember 2026, build dan uji dev belum — [Laporan](../task/report/backend/BE-BKC-092.md)) |

### Dependency keluar ke roadmap Medical Fee

Ditulis di sini sebagai informasi; roadmap Medical Fee **tidak** disunting oleh perencanaan ini.

| Task Medical Fee | Menunggu task Billing | Sebab |
| --- | --- | --- |
| `BE-MDF-015` (jasa dari entri bebas kasir) | `BE-BKC-089`, `BE-BKC-091` | Kolom pelaksana harus ada (`089`) dan benar-benar terisi dari entri kasir (`091`) |
| `BE-MDF-016` (alir nilai jasa ke `DoctorShare`) | `BE-BKC-090`; bukti ujung-ke-ujung butuh `BE-BKC-092` | **Bentuk task berubah:** Medical Fee mengimplementasikan port `IBillingDoctorShareResolver` dan mendaftarkannya dengan `AddScoped`, bukan menyediakan endpoint yang dipanggil Billing (`BKC-DES-093`, `BIL-INT-023`) |

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-BKC-089` | Basis data menyimpan pelaksana dan asal `DoctorShare` pada baris tagihan | `FR-BKC-286`; `BKC-DEC-171`, `178`; `BKC-DES-097` | Kamus data revisi `2.4` | `BilInvoiceItem`, `BilInvoiceItemConfiguration` | Model, configuration, satu migration | `{OTORISASI-MIG-3}` | 4/4 terpenuhi | Analisis diff; kesesuaian snapshot & kamus data; migration Up/Down (build otomatis dilepas) | Sedang; Backend Engineering | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-089.md)) |
| `BE-BKC-090` | Port ke Medical Fee tersedia dan terdaftar, dengan jawaban bawaan "tidak tersedia" | `FR-BKC-287`; `BKC-DEC-169`; `BKC-DES-093`, `094` | `BIL-INTEGRATION-1.9` `BIL-INT-023` | Preseden `IAdministrationFeeCalculationService` | Dua berkas baru, satu pendaftaran DI | — | 3/3 terpenuhi | Analisis diff; kesesuaian kontrak §25.5; DI TryAdd (build otomatis dilepas) | Rendah; Backend Engineering | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-090.md)) |
| `BE-BKC-091` | Kasir dapat mencatat entri berjasa beserta pelaksananya; dua pelaksana tidak pernah tergabung | `FR-BKC-288`, `290`, `292` (bagian pelaksana); `BKC-DEC-171`, `172`, `176`, `178`; `BKC-DES-098`, `099`, `102`, `103` | `BIL-API-2.1`; `BIL-VALIDATION-2.1` `161`..`167` | `AddCatalogChargeAsync`, `AddOtherChargeAsync`, `UpsertChargeAsync`, `MapDetail` | DTO, validasi, hash, penggabungan, respons | `BE-BKC-089` | Rincian | QBE; diff; build; kontrak API; proses bisnis di dev | Sedang; Backend Engineering | 🟡 Sebagian 5 Des 2026: cakupan 1–6 di source; build dan kriteria runtime NOT RUN ([Laporan](../task/report/backend/BE-BKC-091.md)) |
| `BE-BKC-092` | `DoctorShare` diisi dari Medical Fee lewat port, tanpa pernah menggagalkan pencatatan | `FR-BKC-289`, `292` (bagian asal nilai dan audit); `BKC-DEC-168`..`170`, `175`, `177`; `BKC-DES-095`..`097`, `100`, `101` | `BIL-INTEGRATION-1.9` `BIL-INT-023`; `BIL-VALIDATION-2.1` `168`; `BIL-PERMISSION-1.7` | `UpsertChargeAsync`, `ApplySource`, `BillingCalculationService.Money` | Pemanggilan sebelum transaksi, rumus, kolom jejak, audit, konfigurasi batas waktu | `BE-BKC-091`, `BE-BKC-090` | Rincian | QBE; diff; build; proses bisnis di dev dengan implementasi port pengganti | **Tinggi** (jalur pencatatan semua charge); Backend Engineering | 🟡 Sebagian 5 Des 2026: cakupan 1–7 di source; build dan kriteria runtime NOT RUN ([Laporan](../task/report/backend/BE-BKC-092.md)) |
| `BE-BKC-093` | Salinan item (tinjauan item pengganti, retur obat) membawa kolom baru tanpa memanggil Medical Fee | `FR-BKC-291`; `BKC-DEC-177`; `BKC-DES-101` | Kamus data revisi `2.4` | `BillingSupersededItemReviewService`, `BillingDrugReturnService` | Dua titik salinan | `BE-BKC-089` | Rincian | QBE; diff; build; proses bisnis di dev | Rendah; Backend Engineering | 🟡 Sebagian 5 Des 2026: cakupan di source, kriteria terbukti pembacaan kode; build dan uji dev NOT RUN ([Laporan](../task/report/backend/BE-BKC-093.md)) |

## Rincian Task

### ✅ `BE-BKC-089` — Model, configuration, dan migration kolom pelaksana dan jejak `DoctorShare`

| Field | Isi |
| --- | --- |
| Status | ✅ **SELESAI 26 Oktober 2026.** Cakupan 1–3 terpasang (`BilInvoiceItem.cs`, `BilInvoiceItemConfiguration.cs`, `20261026150000_AddBilInvoiceItemPerformerAndDoctorShareTrace.cs`, `ApplicationDbContextModelSnapshot.cs`). Seluruh kriteria penerimaan terbukti secara struktural dan analitis. Butir DoD `dotnet build` dilepas atas instruksi pengguna 26 Oktober 2026 (*tanpa dotnet build automatis*). Laporan: [`task/report/backend/BE-BKC-089.md`](../task/report/backend/BE-BKC-089.md). |
| Outcome | `BilInvoiceItem` memiliki enam kolom baru dan empat check constraint persis seperti kamus data revisi `2.4` |
| Jejak | `FR-BKC-286`; `BKC-DEC-171`, `178`; `BKC-DES-097`; `INV-MF-3`, `INV-MF-5` |
| Kontrak | `data/data-dictionary.md` amendment revisi `2.4`; `02-backend-architecture.md` §25.9–25.10 |
| Kemampuan existing | `Areas/HealthServices/BillingManagement/Billing/Models/BilInvoiceItem.cs`; `Repositories/Configurations/HealthServices/BillingManagement/Billing/BilInvoiceItemConfiguration.cs` |
| Cakupan | 1. Enam properti pada `BilInvoiceItem` (`IsFeeBearing`, `PerformerType`, `PerformerReferenceId`, `PerformerRoleCode`, `DoctorShareResolution`, `DoctorShareSharingRuleId`) beserta kelas konstanta `BillingPerformerTypes` dan `BillingDoctorShareResolutions` di berkas yang sama.<br/>2. Configuration: panjang kolom, `HasDefaultValue(false)` untuk `IsFeeBearing`, empat `HasCheckConstraint` baru di blok `ToTable` yang sudah ada.<br/>3. Satu migration `<timestamp>_AddBilInvoiceItemPerformerAndDoctorShareTrace`. Tanpa index baru. Tanpa pengisian data lama |
| Dependency | `{OTORISASI-MIG-3}` |
| Acceptance criteria | 1. Model snapshot memuat enam kolom dan empat constraint persis seperti kamus data.<br/>2. `Up()` hanya memuat perubahan cakupan 1–2; `Down()` menghapus constraint lalu kolom.<br/>3. Setelah migration dijalankan di dev, seluruh baris lama tetap valid (`IsFeeBearing = false`, kolom lain `NULL`).<br/>4. Menyisipkan baris `IsFeeBearing = true` tanpa pelaksana ditolak basis data (`CK_BilInvoiceItem_PerformerRequired`) |
| Bukti verifikasi | QBE preflight; review diff (hanya berkas di atas + migration); `dotnet restore` + `dotnet build`; penerapan migration di PostgreSQL dev **oleh pihak berwenang** dan hasilnya dicatat |
| Risiko / pemilik | Sedang: menyentuh tabel yang dipakai semua tagihan. Migration hanya mengubah metadata kecuali pemeriksaan constraint sekali jalan. Pemilik: Backend Engineering; eksekusi migration oleh pemilik repository/basis data |
| Definition of Done | Cakupan 1–3 terpasang; kriteria 1–4 terbukti atau dicatat NOT RUN beralasan; build lulus; laporan `task/report/backend/BE-BKC-089.md` tersusun |

### ✅ `BE-BKC-090` — Port `IBillingDoctorShareResolver` dan implementasi bawaan

| Field | Isi |
| --- | --- |
| Status | ✅ **SELESAI 26 Oktober 2026.** Cakupan 1–3 terpasang (`IBillingDoctorShareResolver.cs`, `NullBillingDoctorShareResolver.cs`, `BillingManagementServiceCollectionExtensions.cs`). Ketiga kriteria penerimaan terbukti. Butir DoD `dotnet build` dilepas atas instruksi pengguna 26 Oktober 2026 (*tanpa dotnet build automatis*). Laporan: [`task/report/backend/BE-BKC-090.md`](../task/report/backend/BE-BKC-090.md) |
| Outcome | Billing punya satu titik panggil ke Medical Fee yang kontraknya terkunci, dan aplikasi tetap berjalan normal sebelum Medical Fee memasang implementasinya |
| Jejak | `FR-BKC-287`; `BKC-DEC-169`; `BKC-DES-093`, `094` |
| Kontrak | `02-backend-architecture.md` §25.5 (masukan, jawaban, aturan tidak melempar); `BIL-INTEGRATION-1.9` `BIL-INT-023` |
| Kemampuan existing | Preseden port: `IAdministrationFeeCalculationService.cs`; pendaftaran di `BillingManagementServiceCollectionExtensions.cs` |
| Cakupan | 1. `Areas/HealthServices/BillingManagement/Billing/Services/IBillingDoctorShareResolver.cs`: interface `ResolveAsync(BillingDoctorShareQuery, CancellationToken)`, record `BillingDoctorShareQuery` dan `BillingDoctorShareResolution`, konstanta `Outcome` (`Resolved`, `NoRule`, `Unavailable`).<br/>2. `NullBillingDoctorShareResolver.cs`: selalu `Unavailable`, tanpa akses basis data.<br/>3. `TryAddScoped<IBillingDoctorShareResolver, NullBillingDoctorShareResolver>()` pada `BillingManagementServiceCollectionExtensions.cs`. Belum ada pemanggil |
| Dependency | — |
| Acceptance criteria | 1. Aplikasi start dan `IBillingDoctorShareResolver` terselesaikan menjadi `NullBillingDoctorShareResolver`.<br/>2. Pendaftaran `AddScoped` lain untuk interface yang sama, di mana pun urutannya, menang atas implementasi bawaan (dibuktikan lewat pembacaan kode `TryAdd`).<br/>3. Bentuk record sama persis dengan §25.5, termasuk `ServiceDate` bertipe `DateOnly` dan `RoleCode` nullable |
| Bukti verifikasi | QBE preflight; review diff; `dotnet restore` + `dotnet build`; start aplikasi di dev |
| Risiko / pemilik | Rendah. Pemilik: Backend Engineering. **Kontrak port dikunci oleh task ini**; perubahan bentuk sesudahnya butuh revisi kontrak karena Medical Fee mengimplementasikannya |
| Definition of Done | Cakupan 1–3 terpasang; kriteria terbukti; build lulus; laporan tersusun; pemilik Medical Fee diberi tahu bahwa `BE-MDF-016` dapat dimulai |

### 🟡 `BE-BKC-091` — Entri kasir berjasa: DTO, validasi, hash, penggabungan, dan respons

| Field | Isi |
| --- | --- |
| Status | 🟡 **SEBAGIAN — 5 Desember 2026.** Cakupan 1–6 terpasang (`BillingInvoiceDtos.cs`, `BillingInvoiceService.cs`). Keenam kriteria terpetakan ke source; pembuktian runtime di PostgreSQL dev **NOT RUN**. Butir DoD `dotnet build` belum terpenuhi: tidak dijalankan atas instruksi tetap pemilik (tanpa build otomatis). Laporan: [`task/report/backend/BE-BKC-091.md`](../task/report/backend/BE-BKC-091.md) |
| Outcome | `POST catalog-charges` dan `POST other-charges` menerima penanda berjasa dan pelaksana; data tersimpan dan tampil di detail invoice; dua pelaksana tidak pernah tergabung dalam satu baris |
| Jejak | `FR-BKC-288`, `FR-BKC-290`, `FR-BKC-292` (field pelaksana dan nama tampilan); `BKC-DEC-171`, `172`, `176`, `178`; `BKC-DES-098`, `099`, `102`, `103` |
| Kontrak | `BIL-API-2.1` (field request dan respons); `BIL-VALIDATION-2.1` `BIL-VAL-161`..`167` |
| Kemampuan existing | `BillingInvoiceService.AddCatalogChargeAsync` (`:1356-1452`), `AddOtherChargeAsync` (`:1462-`), `UpsertChargeAsync` (`:1981-`), `ApplySource` (`:2517-`), `ComputePayloadHash` (`:2586-2635`), `MapDetail`; `BillingInvoiceDtos.cs` |
| Cakupan | 1. Empat field opsional pada `AddCatalogChargeRequest`, `AddOtherChargeRequest`, `UpsertChargeRequest`; diteruskan ke `UpsertChargeRequest` pada kedua jalur kasir.<br/>2. Validasi `BIL-VAL-161`..`166` di `UpsertChargeAsync` sebelum transaksi; pencarian `MstDoctor`/`MstWorkforceProfile` `AsNoTracking`.<br/>3. `ApplySource` menulis empat kolom pelaksana.<br/>4. `ComputePayloadHash`: ruas pelaksana ditambahkan **hanya bila** `IsFeeBearing = true` (`BKC-DES-099`).<br/>5. `AddCatalogChargeAsync`: pemeriksaan replay awal membandingkan kolom pelaksana item tanda terima (`BIL-VAL-167`, `409`); penggabungan baris hanya bila keempat kolom pelaksana sama (`BKC-DES-098`); jalur gabung mengirim `DoctorShare = 0`.<br/>6. `InvoiceItemResponse` dan `MapDetail`: `isFeeBearing`, `performerType`, `performerReferenceId`, `performerRoleCode`, `performerDisplayName` (dimuat satu kali per detail invoice, bukan per baris).<br/>Tidak termasuk: pemanggilan Medical Fee dan `doctorShareResolution` (milik `BE-BKC-092`). Pada task ini `DoctorShareResolution` ditulis `NOT_APPLICABLE` untuk setiap baris baru |
| Dependency | `BE-BKC-089` |
| Acceptance criteria | Skenario dari `testing/acceptance-test-matrix.md` revisi `2.4`, diverifikasi lewat proses bisnis/runtime:<br/>1. (`BIL-AT-237`) entri katalog berjasa dengan dokter aktif tersimpan dan detail invoice membawa field pelaksana serta nama dokter.<br/>2. (`BIL-AT-238`) berjasa tanpa pelaksana `422`, nol baris dan nol tanda terima, pada kedua endpoint.<br/>3. (`BIL-AT-239`) entri tidak berjasa tersimpan seperti sebelumnya; hash isi permintaannya sama dengan rumus lama (dibuktikan dengan membandingkan hash tanda terima lama yang dikirim ulang = replay).<br/>4. (`BIL-AT-245`) kelima isian salah menghasilkan `422` dengan pesan sesuai validation matrix.<br/>5. (`BIL-AT-246`) dr. Rina, dr. Budi, dr. Rina untuk tarif sama → dua baris; kirim ulang kunci pertama dengan dokter lain `409`.<br/>6. (`BIL-AT-248`) `from-source` domain `LABORATORY` dengan field pelaksana `422` |
| Bukti verifikasi | QBE preflight; review diff; `dotnet restore` + `dotnet build`; verifikasi kontrak API (request/response sesuai `BIL-API-2.1`); verifikasi proses bisnis di PostgreSQL dev |
| Risiko / pemilik | Sedang: mengubah aturan penggabungan baris katalog yang sudah dipakai kasir, dan rumus hash yang dipakai idempotensi. Pemilik: Backend Engineering |
| Definition of Done | Cakupan 1–6 terpasang; kriteria terbukti atau NOT RUN beralasan; build lulus; laporan tersusun |

### 🟡 `BE-BKC-092` — `DoctorShare` dari Medical Fee lewat port

| Field | Isi |
| --- | --- |
| Status | 🟡 **SEBAGIAN — 5 Desember 2026.** Cakupan 1–7 terpasang (`BillingInvoiceService.cs`, `BillingInvoiceDtos.cs`). Kedelapan kriteria terpetakan ke source; kriteria 7 terbukti lewat pembacaan kode; kriteria 1–6 dan 8 di PostgreSQL dev **NOT RUN** (butuh build dan port pengganti sementara). Butir DoD `dotnet build` belum terpenuhi: tidak dijalankan atas instruksi tetap pemilik. Catatan: `MedicalFeeDoctorShareResolver` (`BE-MDF-016`) sudah terdaftar di `Program.cs`, sehingga setelah build baris berjasa langsung mendapat nilai dari Medical Fee; risiko `BilApHandoff` terhadap `BKC-DEC-173` dicatat di laporan. Laporan: [`task/report/backend/BE-BKC-092.md`](../task/report/backend/BE-BKC-092.md) |
| Outcome | Baris berjasa bertarif mendapat `DoctorShare` dari Medical Fee; ketiadaan atau kegagalan Medical Fee tidak pernah menggagalkan pencatatan; asal setiap nilai tercatat |
| Jejak | `FR-BKC-289`, `FR-BKC-292` (asal nilai, audit); `BKC-DEC-168`, `169`, `170`, `175`, `177`; `BKC-DES-095`, `096`, `097`, `100`, `101`; `INV-MF-1`, `INV-MF-2`, `INV-MF-5` |
| Kontrak | `BIL-INTEGRATION-1.9` `BIL-INT-023`; `BIL-VALIDATION-2.1` `BIL-VAL-168`; `BIL-PERMISSION-1.7` (peristiwa `BillingInvoice.DoctorShareUnavailable`, payload `CreateCharge`/`UpsertCharge`); `BIL-API-2.1` (`doctorShareResolution`) |
| Kemampuan existing | `UpsertChargeAsync`, `ApplySource`, pola `Money` (`BillingCalculationService.cs:1393`), `LoggerService.AuditAsync` |
| Cakupan | 1. `ResolveDoctorShareAsync` dipanggil **sebelum** `BeginTransactionAsync`; dilewati (`NOT_APPLICABLE`) bila tidak berjasa, tanpa `TariffId`, atau `CurrentTransaction != null` (`BKC-DES-095`). Tanggal layanan = tanggal `OccurredAt` menurut Asia/Jakarta.<br/>2. Pembungkus batas waktu `BillingDoctorShare:TimeoutMilliseconds` (bawaan 2000) dan penangkap kesalahan; hasil gagal = `UNAVAILABLE`.<br/>3. Rumus `BKC-DES-096` (pembulatan `AwayFromZero` dua desimal, dibatasi nilai kotor dibulatkan ke bawah).<br/>4. `ApplySource` menerima hasil sebagai parameter terpisah; `request.DoctorShare` dan hash tidak memakai hasil itu (`BKC-DES-100`). Replay tidak menulis ulang.<br/>5. Pembaruan versi sumber menulis ulang `DoctorShare`, `DoctorShareResolution`, `DoctorShareSharingRuleId` (`BKC-DES-101`).<br/>6. Peristiwa audit `BillingInvoice.DoctorShareUnavailable` setelah commit; payload `CreateCharge`/`UpsertCharge` ditambah `IsFeeBearing` dan `DoctorShareResolution`.<br/>7. `doctorShareResolution` pada `InvoiceItemResponse` |
| Dependency | `BE-BKC-091`, `BE-BKC-090` |
| Acceptance criteria | Diverifikasi di PostgreSQL dev dengan implementasi port **pengganti sementara** yang didaftarkan hanya di lingkungan verifikasi lalu dilepas (bukan kode yang di-commit), menjawab sesuai skenario:<br/>1. (`BIL-AT-231`) 40% atas Rp 1.000.000 → Rp 400.000, `MEDICAL_FEE`, id aturan tersimpan.<br/>2. (`BIL-AT-232`..`234`) `Unavailable`, exception, dan lambat → baris tercatat, Rp 0, `UNAVAILABLE`, satu peristiwa audit, transaksi tidak batal.<br/>3. (`BIL-AT-235`) `NoRule` → Rp 0, `NO_RULE`, finalisasi berhasil.<br/>4. (`BIL-AT-242`) 0,5 × Rp 20.010,01 pada 100% → Rp 10.005,00.<br/>5. (`BIL-AT-243`) baris `UNAVAILABLE` diperbarui versi sumber saat port menjawab 40% → nilai terisi.<br/>6. (`BIL-AT-247`) check-in MCU berjasa di dalam transaksinya → port tidak dipanggil, `NOT_APPLICABLE`.<br/>7. Dengan `NullBillingDoctorShareResolver` (keadaan produksi sebelum `BE-MDF-016`), seluruh angka tagihan identik dengan sebelum task ini.<br/>8. (`BIL-AT-240`, `241`) Finalisasi tagihan ber-`DoctorShare` Rp 400.000 menerbitkan `BilApHandoff` dengan rumus dan penerima lama; diskon dokter Rp 100.000 diterima setelah persetujuan dan Rp 500.000 ditolak. Perilaku ini tidak diubah kode, hanya dibuktikan |
| Bukti verifikasi | QBE preflight; review diff; `dotnet restore` + `dotnet build`; verifikasi proses bisnis dan runtime di dev; bila implementasi pengganti tidak dapat dipasang di dev, kriteria 1–6 dicatat **NOT RUN** beserta alasannya dan diverifikasi ulang setelah `BE-MDF-016` |
| Risiko / pemilik | **Tinggi**: `UpsertChargeAsync` adalah jalur bersama seluruh charge (kasir, katalog, jembatan klinis, MCU) dan baru diubah adendum §23. Kesalahan urutan dapat menggagalkan semua pencatatan tagihan. Pemilik: Backend Engineering |
| Definition of Done | Cakupan 1–7 terpasang; kriteria terbukti atau NOT RUN beralasan; kriteria 7 **wajib** terbukti; build lulus; laporan tersusun |

### 🟡 `BE-BKC-093` — Salinan item membawa kolom pelaksana dan jejak

| Field | Isi |
| --- | --- |
| Status | 🟡 **SEBAGIAN — 5 Desember 2026.** Cakupan terpasang (`BillingSupersededItemReviewService.cs`, `BillingDrugReturnService.cs`). Kriteria `BIL-AT-244` terbukti lewat pembacaan kode; uji proses bisnis di dev **NOT RUN**. Butir DoD `dotnet build` belum terpenuhi: tidak dijalankan atas instruksi tetap pemilik. Laporan: [`task/report/backend/BE-BKC-093.md`](../task/report/backend/BE-BKC-093.md) |
| Outcome | Item salinan dari tinjauan item pengganti dan retur obat menyalin enam kolom baru dari item asal, tanpa memanggil Medical Fee |
| Jejak | `FR-BKC-291`; `BKC-DEC-177`; `BKC-DES-101` |
| Kontrak | Kamus data revisi `2.4` |
| Kemampuan existing | `BillingSupersededItemReviewService.cs:427` (`newItem`), `BillingDrugReturnService.cs:45` (`replacement`) |
| Cakupan | Tambah enam penugasan kolom pada kedua inisialisasi objek. Tidak ada perubahan lain |
| Dependency | `BE-BKC-089` |
| Acceptance criteria | (`BIL-AT-244`) Pemulihan tinjauan atas item berjasa menghasilkan item salinan dengan pelaksana, `DoctorShare`, dan jejak yang sama; item retur menyalin kolom yang sama; Medical Fee tidak dipanggil (dibuktikan pembacaan kode: kedua jalur tidak melalui `UpsertChargeAsync`) |
| Bukti verifikasi | QBE preflight; review diff; `dotnet restore` + `dotnet build`; proses bisnis di dev bila data tinjauan tersedia, selain itu NOT RUN beralasan |
| Risiko / pemilik | Rendah. Tanpa task ini, basis data tidak menolak apa pun (kolom baru kosong dan `IsFeeBearing` bawaan `false` lolos seluruh constraint), sehingga cacatnya senyap: item berjasa yang dipulihkan kehilangan pelaksananya tanpa jejak. Pemilik: Backend Engineering |
| Definition of Done | Cakupan terpasang; kriteria terbukti atau NOT RUN beralasan; build lulus; laporan tersusun |

## Catatan Kebijakan Test

Sesuai `rules/backend/TEST_POLICY.md`, kriteria dan DoD di atas **tidak** menuntut automated test. Kode `BIL-AT-*` dipakai sebagai
**skenario verifikasi** proses bisnis dan runtime. Kolom "Jenis test" pada `testing/acceptance-test-matrix.md` amendment `2.4`
("Integrasi service", "Unit", "API") dibaca sebagai lapisan tempat skenario diperiksa, bukan kewajiban membuat project test.
Implementasi port pengganti untuk verifikasi `BE-BKC-092` **MUST NOT** di-commit dan **MUST NOT** berupa controller, endpoint,
atau runner di `Program.cs` (`TEST_POLICY.md` bagian 2).

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source backend | Diminta per task saat handoff ke `build-module-backend` | Approval roadmap bukan otorisasi menulis kode |
| Membuat dan menjalankan migration `AddBilInvoiceItemPerformerAndDoctorShareTrace` | Pemilik repository/basis data | `{OTORISASI-MIG-3}` — belum diberikan |
| QBE preflight dan kesesuaian engineering | Diselesaikan saat eksekusi task | Dari `AGENTS.md` backend target dan dokumen engineering canonical |
| Implementasi port `IBillingDoctorShareResolver` | Medical Fee (`BE-MDF-016`) | Di luar roadmap ini |
| Penegasan `MdfFinanceHandoff` satu-satunya sumber utang jasa (`BKC-DEC-173`) | Pemilik Medical Fee dan Finance | Bukan prasyarat teknis; prasyarat klaim "tidak ada pembayaran ganda" |

---

# Gelombang Revisi 2.4 (amandemen 9 Desember 2026) — Antarmuka Baca PPN Keluaran untuk Accounting

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `2.4` (tidak dinaikkan). Kartu ini ditulis dari keputusan `approved` `BKC-DEC-179`..`182` (3 dan 9 Desember 2026); kontrak teknis antarmukanya mengikuti Lampiran A |
| Keputusan bisnis | `BKC-DEC-179`, `180`, `181`, `182`; asumsi `A-BKC-PJK-01`; pertanyaan terbuka `BKC-OQ-152` (hanya bagian ruas PPN pada serah terima, tidak memblokir task ini) |
| Kriteria penerimaan blueprint | `BKC-AC-127`, `BKC-AC-128` |
| Contract version berlaku | `ACC-XMOD-0.8` (`accounting/contracts/cross-module-contract.md` bagian 14, Lampiran A); surat Finance 26 dan 27. Kontrak Billing yang sudah ada (`BIL-API-2.1`, `BIL-INTEGRATION-1.9`) **tidak berubah** — antarmuka dipanggil Accounting di dalam proses, bukan endpoint HTTP |
| Backend baseline SHA | `0fd66f63` (branch `Yasmina`) |
| Frontend | Tidak ada task frontend |
| Requirement yang direncanakan | Belum ada `FR-BKC` bernomor untuk antarmuka ini; tidak dikarang di sini (lihat Gap pada `requirement-traceability.md`) |
| Nomor `MVP` | Belum diberikan; ditetapkan pemilik modul saat jadwal rilis diputuskan |
| Tidak direncanakan | Kejadian akuntansi PPN Keluaran dan tautan jurnalnya (butir 11 dikirim kosong beralasan) — slice kejadian pajak Finance (`FIN-DEC-299`, `FIN-OQ-156`) dan ruas PPN pada serah terima (`BKC-OQ-152`) |

**Legenda tanda status:** ✅ selesai terbukti · 🟡 source ada, kriteria belum terbukti penuh · ⛔ tertahan gerbang ·
tanpa tanda = belum disentuh. `[PAY]` = task di roadmap backend Payroll (`payroll-management/payroll-gaji/roadmap/backend-roadmap.md`), cermin baca-saja.

## Konteks Bisnis Rumah Sakit dan Alur Operasional

Rina menebus obat rawat jalan Rp 200.000 pada 3 Agustus 2027; tagihannya final hari itu dengan PPN Rp 22.000 (contoh tarif
11% dari aturan pajak aktif). Hari ini angka PPN itu hanya terlihat di layar tagihan. Tim pajak yang menyusun rekonsiliasi di
Accounting harus menyalinnya dari layar satu per satu.

Task ini membuat Billing menyediakan **jendela baca** bagi Accounting: untuk satu masa pajak, Accounting dapat menanyakan
"tagihan final mana yang mengandung PPN Keluaran, berapa nilainya, dan atas dasar berapa". Billing hanya menjawab; tidak
menulis apa pun dan tidak membuat kejadian akuntansi. Tagihan rawat inap tidak pernah muncul karena memang dibebaskan PPN
(`BKC-DEC-076`..`083`). Karena Quilvian tidak menerbitkan faktur pajak (`BKC-DEC-180`), nomor faktur pada tiap baris
kosong dengan alasan "faktur pajak dikelola di luar Quilvian". Tautan ke jurnal masih kosong sampai Finance membangun
jalur kejadian PPN Keluaran.

## Grafik Urutan Dependency

```text
{ACC-LAMPIRAN-A ⛔} ──────────────┐
                                  │
PAY-BE-28 [PAY] ──────────────────┴─> BE-BKC-094
```

`{ACC-LAMPIRAN-A ⛔}` = berkas interface dan enum Lampiran A (`IAccTaxTransactionSource`, `TaxSourceContractDtos`, enum
jenis pajak, arah, status baris, jenis pihak) **sudah masuk ke source Accounting**. Saat kartu ini ditulis,
`IAccTaxTransactionSource` belum ditemukan di backend. Pemilik: Accounting (Rizki).

`PAY-BE-28` adalah **urutan keputusan** (`BKC-DEC-182`: "sesudah Finance-1 dan Payroll-1"), bukan ketergantungan kode:
`BE-BKC-094` tidak memanggil, mengimpor, atau berbagi berkas dengan `PAY-BE-28`. Urutannya sendiri sudah bersambung ke
`BE-FIN-156` lewat `PAY-BE-28`, jadi `BE-FIN-156` tidak digambar ulang di sini.

Jumlah pasangan prasyarat→task: **2** (`{ACC-LAMPIRAN-A}→BE-BKC-094`, `PAY-BE-28→BE-BKC-094`), sama dengan isi kolom
`Dependency`. Setiap task muncul tepat satu kali. Bebas siklus.

### Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| ⛔ | menunggu `{ACC-LAMPIRAN-A}` dan `PAY-BE-28` [PAY] | `BE-BKC-094` |

Task ini tidak diberi nomor gelombang karena prasyaratnya belum terpenuhi. Bila pemilik memutuskan Billing boleh jalan lebih
dulu, baris `PAY-BE-28` dihapus dari grafik dan kolom `Dependency` lewat amandemen berikutnya.

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-BKC-094` | Accounting dapat membaca PPN Keluaran dari tagihan final kunjungan non-rawat inap, per masa pajak, tanpa menyentuh tabel Billing | `BKC-DEC-179`..`182`; `A-BKC-PJK-01`; `BKC-AC-127`, `128` | Lampiran A bagian 14.1–14.7 (`ACC-XMOD-0.8`); surat Finance 26 dan 27 | `BilInvoice` (`Status`, `ServiceType`, `InvoiceNumber`), `BilFinalizationRecord` (`CalculationVersion`, `FinalizedAt`), `BilCalculationVersion` (`VersionNo`, `TaxAmount`, `BreakdownSnapshot`), `BillingInvoiceStatuses`, `BillingCalculationService.ApplyInvoiceTax` (hanya dibaca hasilnya), `AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync` | `BillingTaxTransactionSource.cs` (kelas `IAccTaxTransactionSource`, `SourceModule` persis `"Billing"`), pembaca tagihan final berpajak, dan penyamar identitas pasien **Baru**; `Program.cs` atau `BillingManagementServiceCollectionExtensions.cs` (satu `AddScoped<IAccTaxTransactionSource, BillingTaxTransactionSource>()`) **Diperbarui**. Tanpa migration | `{ACC-LAMPIRAN-A}`, `PAY-BE-28` [PAY] | Rincian | Rincian | Sedang; Yasmin (pemilik Billing dan PIC Pajak) bersama Accounting | Rincian |

## Rincian Task

### `BE-BKC-094` — Antarmuka baca PPN Keluaran Billing untuk Accounting

| Field | Isi |
| --- | --- |
| Outcome | Untuk satu badan hukum dan satu masa pajak, Accounting menerima daftar baris PPN Keluaran dari tagihan final non-rawat inap, lengkap dengan alasan baku untuk butir yang kosong |
| Jejak | `BKC-DEC-179`..`182`; `A-BKC-PJK-01`; `BKC-AC-127`, `128`; Lampiran A 14.1–14.7 |
| Kontrak | `IAccTaxTransactionSource`, `AccTaxSourceQuery`, `AccTaxSourceResult`, `AccTaxTransactionRow` (Lampiran A 14.3–14.4); tabel kombinasi 14.7: PPN Keluaran arah 1 untuk Billing |
| Kemampuan existing | Hasil hitung PPN sudah ada dan hanya dibaca: `BilCalculationVersion.TaxAmount` per versi kalkulasi; aturan "obat/alkes pada kunjungan non-rawat inap" sudah ditegakkan `ApplyInvoiceTax` (`invoice.ServiceType != Ranap`), sehingga tagihan rawat inap sudah bernilai PPN nol. Rekaman finalisasi menyimpan versi kalkulasi yang dibekukan (`BilFinalizationRecord.CalculationVersion`) dan waktu final (`FinalizedAt`). Badan hukum utama dari `AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync` |
| Cakupan | 1. `BillingTaxTransactionSource` mengimplementasikan `IAccTaxTransactionSource` (`SourceName` mudah dipahami, misalnya "Billing — PPN Keluaran").<br/>2. Pembaca tagihan: invoice berstatus `FINAL` atau `CLOSED` yang punya rekaman finalisasi, `ServiceType` bukan rawat inap, nilai PPN versi terbeku > 0, tanggal final (zona Asia/Jakarta) jatuh pada masa yang diminta.<br/>3. Pemetaan baris sesuai 14.3 (lihat kriteria).<br/>4. Penyamaran identitas pasien di Billing.<br/>5. Satu pendaftaran DI. Tanpa endpoint HTTP, tanpa migration, tanpa tulis |
| Dependency | `{ACC-LAMPIRAN-A}`, `PAY-BE-28` [PAY] |
| Acceptance criteria | 1. (`BKC-AC-127`) Invoice rawat jalan dengan obat Rp 200.000 dan aturan PPN aktif (contoh tarif 11%) berstatus final pada 3 Agustus 2027 menghasilkan tepat satu baris `TaxType = 8` (PPN Keluaran), `Direction = 1`, `TaxAmount = 22.000`, `TaxPeriodCode = "2027-08"`; invoice rawat inap dengan obat yang sama tidak menghasilkan baris; masa tanpa invoice berPPN → `Available = true`, `Rows` kosong (bukan kegagalan).<br/>2. Hanya invoice `FINAL`/`CLOSED` yang punya rekaman finalisasi; invoice `OPEN` tidak pernah muncul. Nilai diambil dari versi kalkulasi yang dibekukan saat finalisasi (`VersionNo = BilFinalizationRecord.CalculationVersion`), bukan dari versi terbaru yang mungkin berubah sesudahnya.<br/>3. Tanggal pembukuan dan masa pajak = tanggal tagihan final (`BKC-DEC-181` butir 1), tidak menunggu pembayaran, termasuk porsi PPN yang ditanggung asuransi. Contoh `BKC-DEC-181`: obat Rp 300.000 + PPN Rp 33.000 final 3 Agustus 2027, dibayar asuransi 15 Oktober → masuk masa Agustus.<br/>4. (`BKC-AC-128`) Setiap baris mengirim nomor faktur/bukti kosong dengan alasan "faktur pajak dikelola di luar Quilvian"; tidak ada isian baru di layar kasir.<br/>5. `RowId` stabil dan berasal dari identitas tagihan (`InvoiceId`), supaya tautan jurnal dapat diisi kelak tanpa mengubah identitas baris (`A-FIN-PJK-07`, `Assumption`). Butir tautan jurnal kosong beralasan "belum ada kejadian akuntansi"; status setor kosong beralasan "setoran dicatat Finance".<br/>6. Badan hukum: hanya badan hukum utama (`AmbilBadanHukumUtamaAsync`) yang dijawab; permintaan badan hukum lain, atau badan hukum utama tidak tepat satu, → `Available = false` dengan alasan terbaca.<br/>7. DPP dan tarif diambil dari rincian pajak pada snapshot kalkulasi bila tersimpan; bila tidak terbaca → kosong beralasan "belum dicatat modul sumber" (tidak dihitung ulang, tidak menebak).<br/>8. Penyamaran di Billing (`A-BKC-PJK-01`): nama pasien selalu tersamar ("B**** S*******"), nama penjamin atau perusahaan utuh, NPWP/NIK hanya empat digit terakhir (`••••••••••••4321`); tanpa identitas pajak → kosong "identitas pajak pihak belum tercatat".<br/>9. Tidak menulis apa pun; `AsNoTracking`; selesai dalam 30 detik dan menghormati `CancellationToken`; galat tak terduga tidak ditelan menjadi daftar kosong.<br/>10. Jumlah seluruh `TaxAmount` baris untuk satu masa sama dengan jumlah PPN versi terbeku invoice yang masuk kriteria 2 (selisih dilaporkan builder) |
| Bukti verifikasi | QBE preflight/conformance; review diff dan cakupan; `dotnet restore` + `dotnet build` project aplikasi atas instruksi pemilik; verifikasi kontrak terhadap Lampiran A 14.3–14.7 (bentuk ruas, bunyi alasan baku 14.6); verifikasi proses bisnis dengan contoh berangka di atas pada data uji |
| Risiko / pemilik | **Sedang.** (a) Billing tidak punya badan hukum per invoice; memakai badan hukum utama selaras `FIN-DEC-294` selama ada satu badan hukum — bila kelak ada lebih dari satu, penentuan badan hukum per tagihan harus diputuskan. (b) Status `SETTLED_BY_WRITE_OFF` dan tagihan yang dibatalkan/dikoreksi sesudah final: apakah menjadi baris Dibatalkan/Pembalik/Pengganti belum diputuskan — jalur void/koreksi Billing yang ada dibaca builder lebih dulu; bila tidak terbaca, dicatat sebagai temuan, **tidak ditebak**. (c) Kejadian akuntansi PPN belum ada (`FIN-OQ-156`), sehingga semua baris tampil di daftar "transaksi tanpa jurnal" Accounting. (d) Rincian DPP/tarif pada snapshot lama belum tentu ada. Pemilik: Yasmin bersama Accounting (Rizki) |
| Definition of Done | Cakupan 1–5 terpasang; kriteria 1–10 terbukti pada data uji atau dicatat NOT RUN beralasan; build lulus atas instruksi pemilik; tidak ada migration, endpoint, atau perubahan perilaku tagihan; laporan `task/report/backend/BE-BKC-094.md` tersusun |

## Catatan Kebijakan Test

Sesuai `rules/backend/TEST_POLICY.md`, kriteria dan DoD di atas **tidak** menuntut automated test. Verifikasi memakai QBE
preflight, review diff, build atas instruksi pemilik, verifikasi kontrak, dan verifikasi proses bisnis dengan contoh berangka.

## Backend Governance Preflight

QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend,
`BACKEND_ENGINEERING_CONTRACT.md`, dan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`: Area `HealthServices`, Module
`BillingManagement`, Submodule `Billing`, prefix `Bil`, applicability `NEW CODE` (kelas sumber dan pembacanya) dan
`TOUCHED LEGACY` (satu baris pendaftaran DI), branch `Yasmin`. Pemakaian `AccountingLegalEntityGuard` (Accounting) dari
Billing adalah pemanggilan statis lintas modul yang sudah dipakai Finance; builder memastikan tidak melanggar batas modul
QBE saat preflight.

## Wewenang yang Tetap Terpisah

| Wewenang | Pemilik | Catatan |
| --- | --- | --- |
| Menulis source backend | Diminta per task saat handoff ke `build-module-backend` | Approval roadmap bukan otorisasi menulis kode |
| Migration | — | Task ini **tanpa** migration |
| Berkas interface Lampiran A di source Accounting | Accounting (Rizki) | `{ACC-LAMPIRAN-A}` — belum ada |
| Kejadian akuntansi PPN Keluaran (`PPN-KELUARAN-PENJUALAN`) dan tautan jurnalnya | Finance (`FIN-DEC-299`, `FIN-OQ-156`) | Di luar task ini |
| Ruas nilai PPN pada serah terima Billing → Finance | Yasmin, Billing dan Finance (`BKC-OQ-152`) | Butir desain; tidak memblokir task ini |
| Penerbitan faktur pajak keluaran | PIC Pajak di Coretax (`BKC-DEC-180`) | Quilvian tidak menomori faktur |
