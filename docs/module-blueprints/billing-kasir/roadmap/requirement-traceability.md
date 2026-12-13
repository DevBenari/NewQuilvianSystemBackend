# Requirement Traceability — Billing dan Kasir

## Metadata

```yaml
blueprint_id: BIL-CASH-001
blueprint_revision: 0.4
roadmap_revision: 1
status: DRAFT_FORWARD_TEST
decision_revision: 0.2
backend_source: c99f0a51577456c91831870892870f9ae633b4c2
frontend_source: e555bf2ad6848a1d6cc097ab8c6c5f5259edb151
```

## Pemetaan requirement ke delivery

| Requirement/decision | Design/contract | Backend | Frontend | Bukti | Status |
| --- | --- | --- | --- | --- | --- |
| Satu invoice dan charge idempotent (`DEC-013`–`018`,`040`) | CTX-01, API/Integration | `BE-BKC-005`,`008` | `FE-BKC-001`,`003` | `AT-001`–`004`,`020` | Covered/planned — `FE-BKC-003` (recalculate + void) source selesai 25 Agustus 2026, menunggu verifikasi manual; lihat `task/report/frontend/fe-bkc-003-hitung-ulang-dan-pembatalan-item-invoice.md` |
| Admin fee (`DEC-001`–`006`) | CPT-007, Validation | `BE-BKC-002`,`006` | `FE-BKC-002`,`012` | `AT-009`–`011` | Covered/planned — form create/update Administration Fee Policy dimigrasi ke `BaseEditorView` 28 Agustus 2026 (konsistensi UI, bukan perubahan bisnis); lihat `task/report/frontend/fe-bkc-012-konsistensi-base-component-form-master-data.md` |
| Diskon (`DEC-007`–`012`) | CPT-008/009, Permission | `BE-BKC-003`,`007` | `FE-BKC-002`,`004`,`012` | `AT-012`,`022` | Covered/planned — `FE-BKC-004` (ajukan diskon promo/dokter + approve dokter) source selesai 25 Agustus 2026, menunggu verifikasi manual; lihat `task/report/frontend/fe-bkc-004-diskon-promo-dan-approval-dokter.md`. Form create/update Discount Policy dimigrasi ke `BaseEditorView` 28 Agustus 2026; lihat `task/report/frontend/fe-bkc-012-konsistensi-base-component-form-master-data.md`. **Update 25 September 2026 (`BUI-DES-002`, ad-hoc di luar penomoran roadmap asli)**: kolom `DoctorDiscountMemoFile` pada `BilDiscountApplication` (migration `20260924083000`) sudah ada di source tanpa `Designer.cs` dan tanpa tercermin di `ApplicationDbContextModelSnapshot.cs` — diperbaiki, tidak ada perubahan endpoint/DTO; lihat `task/report/backend/BUI-DES-002.md` |
| Tax/room/coverage (`DEC-019`–`023`,`041`,`043`) | CPT-021–024, Integration | `BE-BKC-004`,`006` | `FE-BKC-001`,`002`,`012` | `AT-010`,`011`,`013`,`021` | Covered/planned — form create/update Tax Rule dan Room Charge Policy dimigrasi ke `BaseEditorView` 28 Agustus 2026; lihat `task/report/frontend/fe-bkc-012-konsistensi-base-component-form-master-data.md` |
| Deposit/progress (`DEC-025`–`030`) | CTX-02, Patient Funds | `BE-BKC-009`,`011` | `FE-BKC-005` | `AT-007`,`008`,`020` | Covered/planned — `FE-BKC-005` (top-up + allocation, panel deposit di halaman invoice RANAP) source selesai 25 Agustus 2026, menunggu verifikasi manual; lihat `task/report/frontend/fe-bkc-005-deposit-rawat-inap-dan-progress-allocation.md` |
| Split tender (`DEC-028`–`030`,`036`) | Settlement State/API | `BE-BKC-010`,`012` | `FE-BKC-006`,`007` | `AT-005`,`006`,`017` | Covered/planned — `FE-BKC-006` (create settlement + tender rows, panel di halaman invoice) source selesai 25 Agustus 2026, menunggu `FE-BKC-007` untuk verifikasi tender tunai dan verifikasi manual; lihat `task/report/frontend/fe-bkc-006-split-tender-dan-reconciliation-status.md` |
| Refund (`DEC-032`,`033`) | CTX-03 | `BE-BKC-013` | `FE-BKC-008` | `AT-008`,`014` | Covered/planned — `FE-BKC-008` source selesai 25 Agustus 2026, menunggu verifikasi manual. **Update 30 Agustus 2026**: `RefundableCreditId` kini bisa ditemukan lewat `GET .../invoices/{invoiceId}/refundable-credits` (backend commit `f5e2106`) — keterbatasan "tidak ada endpoint pencarian" pada laporan asli sudah closed; lihat `task/report/frontend/fe-bkc-010-accessibility-privacy-dan-regression-lintas-workspace.md`. **Update 25 September 2026 (`BUI-DES-002`, ad-hoc di luar penomoran roadmap asli)**: `BilRefundCase` memperoleh `RefundableCreditId` nullable, `RefundCategory` (`BILLING`/`DEPOSITO`), dan `SelectedBillingItemIdsJson` lewat migration `20260924083000` yang sudah ada di source tanpa `Designer.cs` dan tanpa tercermin di snapshot, plus satu koreksi panjang kolom `RefundCategory` (20→30 karakter, menyamakan dengan model `[MaxLength(30)]`) — seluruhnya diperbaiki pada level artefak migration, tidak ada perubahan endpoint/DTO; lihat `task/report/backend/BUI-DES-002.md` |
| Konfirmasi pencairan Petty Cash Voucher oleh Kepala Kasir/Supervisor Kasir (`PC-DEC-016`) | Amendment 15 September 2026 § Petty Cash | Tidak ada task roadmap resmi — migration `20260924080000` sudah ada di source sebelum tercatat di sini | `NOT APPLICABLE` — belum diperiksa dampak frontend pada task ini | Tidak terpetakan ke `BIL-AT-001`–`028` | **Update 25 September 2026 (`BUI-DES-001`, ad-hoc di luar penomoran roadmap asli)**: kolom `ConfirmedByUserId`/`ConfirmedByName`/`ConfirmedAt` pada `BilPettyCashVoucher` (migration `20260924080000`) sudah ada di source dengan `Designer.cs` berupa stub kosong dan tanpa tercermin di `ApplicationDbContextModelSnapshot.cs` — diperbaiki, tidak ada perubahan endpoint/DTO/service; lihat `task/report/backend/BUI-DES-001.md`. Belum diverifikasi apakah frontend Petty Cash sudah mengonsumsi kolom ini |
| Write-off/adjustment (`DEC-034`,`035`,`042`) | CTX-03, Integration | `BE-BKC-014`,`016` | `FE-BKC-008` | `AT-014`,`015`,`021` | Covered/planned — `FE-BKC-008` (ajukan/setujui/reversal, panel di halaman invoice) source selesai 25 Agustus 2026, menunggu verifikasi manual. **Update 30 Agustus 2026**: `ISSUE-FE-008` (tanpa satu pun endpoint `GET`) sudah closed sejak backend commit `f5e2106` — `BillingFinancialExceptionsController` kini punya `GET invoices/{invoiceId}` dan `GET {type}/{id}`, frontend sudah memakainya sebagai source of truth; lihat `task/report/frontend/fe-bkc-010-accessibility-privacy-dan-regression-lintas-workspace.md` |
| Shift kasir (`DEC-037`–`039`) | CTX-04 | `BE-BKC-012` | `FE-BKC-007`,`012` | `AT-016`,`017`,`022` | Covered/planned — `FE-BKC-007` (halaman baru, open/handover/close/review/reopen) source selesai 25 Agustus 2026, menunggu verifikasi manual; temuan gap `GET` by-id shift dan master data Register dicatat di laporan; lihat `task/report/frontend/fe-bkc-007-operasi-shift-kasir.md`. Form create/update Register dimigrasi ke `BaseEditorView` 28 Agustus 2026; lihat `task/report/frontend/fe-bkc-012-konsistensi-base-component-form-master-data.md` |
| Finalisasi/departure (`DEC-031`,`036`,`044`) | CTX-05, State | `BE-BKC-015` | `FE-BKC-009` | `AT-018`,`019`,`023` | Covered/planned — `FE-BKC-009` source selesai (ter-commit `2dcea2f8f`, sebelumnya belum dilaporkan), diverifikasi ulang 30 Agustus 2026 (lint/test:unit/build lulus, satu gap `isFinal`/`CLOSED` diperbaiki); menunggu verifikasi manual; lihat `task/report/frontend/fe-bkc-009-preview-dan-finalisasi-invoice.md` |
| AR/AP final (`DEC-041`–`044`) | Integration/Handoff | `BE-BKC-016` | `FE-BKC-009` | `AT-019`,`021`,`023` | Covered, external dependency — panel handoff AR/AP sudah dibangun tapi tidak bisa diuji nyata sampai `BKC-BLK-INT-001` (kontrak konsumen AR/AP) selesai dan transisi `FINAL → CLOSED` benar-benar diaktifkan backend; lihat `task/report/frontend/fe-bkc-009-preview-dan-finalisasi-invoice.md` |
| Security/privacy/concurrency | Permission/Validation | `BE-BKC-001`,`017` | `FE-BKC-010` | `AT-020`,`022`,`024` | Covered/planned — evidence matrix `BE-BKC-017` diperbarui 28 Agustus 2026 (22/24 acceptance ID `Covered`; `AT-020` butuh Postgres nyata, `AT-023` blocked `BKC-BLK-INT-001`); lihat `evidence/06-be-bkc-017-acceptance-evidence-matrix.md` dan `task/report/backend/be-bkc-017-hardening-dan-acceptance-lintas-slice.md`. `FE-BKC-010` (`AT-024`) diaudit 30 Agustus 2026 lewat pembacaan source — privacy/status/label terpenuhi; scan a11y otomatis dan critical E2E journeys masih blocked (tooling/environment); lihat `task/report/frontend/fe-bkc-010-accessibility-privacy-dan-regression-lintas-workspace.md` |
| Menu Pembayaran, Dokumen Kasir: Kwitansi per tender, Struk Pasien (`DEC-045`–`058`, amendment 27-28 Agustus 2026, di luar roadmap revisi 1 asli) | Belum ada dokumen kontrak `0.4` terpisah — desain lahir langsung dari `/grill-me` amendment, bukan `design-business-module` | `BE-BKC-017` slice (kwitansi per tender di `AddTenderAsync`, endpoint `POST .../kwitansi` lama dihapus) | `FE-BKC-011`, `FE-BKC-017` | Tidak terpetakan ke `BIL-AT-001`–`024` (acceptance test matrix ditulis sebelum amendment ini) | Source `FE-BKC-011` selesai, lint/build lulus, menunggu verifikasi manual; lihat `task/report/frontend/fe-bkc-011-dokumen-kasir-kwitansi-per-tender-dan-struk-pasien.md`. `BKC-DEC-052`–`058` masih `draft`, belum ada approval formal. **Update 3 September 2026 (`FE-BKC-017`, `BKC-DEC-063`–`064`)**: Dokumen Kasir dipindah dari modal menjadi halaman terpisah (`[slug]/pembayaran/dokumen-kasir`, tab/tender via query string) — isi/data/mekanisme PDF/share TIDAK berubah, murni wadah presentasi. `dokumen-kasir-modal.jsx` dihapus. Lint (`--quiet`) PASS 0 error; `test:unit` PASS 434/434 (tanpa regresi); `npm run build` **BLOCKED/INCONCLUSIVE** — folder `.next/standalone` terkunci oleh instance app yang sedang berjalan di lingkungan builder (`node .next/standalone/server.js`), pengguna eksplisit memilih untuk TIDAK menghentikan proses itu; bukan kegagalan dari kode task ini. Verifikasi manual ter-autentikasi belum dijalankan. Lihat `task/report/frontend/FE-BKC-017.md` |
| Master kategori billing item (`BE-BKC-002` scope asli — `MstBillingItemCategory`) | CPT-006/007 | `BE-BKC-002` (sudah ada sejak awal modul) | `FE-BKC-013` (baru) | `AT-009`–`011` (tidak langsung, digunakan admin fee/diskon/tax) | Frontend CRUD (list+create+update+activate/deactivate/delete) baru dibangun 31 Agustus 2026 — sebelumnya hanya ada slice `options` untuk dropdown picker, tidak ada halaman kelola sama sekali; lihat `task/report/frontend/fe-bkc-013-billing-item-category-crud.md`. Menunggu verifikasi manual |
| Entri manual katalog tarif + coverage per item (`BKC-DEC-059`–`062`, amendment 2 September 2026, blueprint revision `0.5 approved`) | `02-backend-architecture.md`/`03-frontend-architecture.md` § Amendment 2 Sep 2026, `contracts/` amendment `BIL-API-0.4`/`BIL-VALIDATION-0.4`/`BIL-INTEGRATION-0.4`/`BIL-PERMISSION-0.4` | `BE-BKC-018`–`021` | `FE-BKC-014`–`016` | `BIL-AT-025`–`028` | **Update 3 September 2026**: Seluruh empat task backend slice ini (`BE-BKC-018`–`021`) source selesai, dieksekusi atas otorisasi eksplisit pengguna per task individual — `BE-BKC-018` (fondasi `TariffId`+`ADHOC_CATALOG`+konteks encounter), `BE-BKC-019` (endpoint `POST catalog-charges`, `BIL-AT-025`/`026`), `BE-BKC-020` (endpoint `GET catalog-charges/coverage-preview`, `BIL-AT-027`/`028`), `BE-BKC-021` (penyempitan gating approval `RegistrationBillingCoverageAdapter`, dampak GLOBAL — pengguna dikonfirmasi eksplisit atas catatan risiko `BKC-DEC-062` sebelum implementasi dimulai). Build `BE-BKC-018` terkonfirmasi lulus; build `BE-BKC-019`/`020`/`021` **belum diverifikasi** — pengguna menjalankan manual atas permintaan sendiri (lihat `task/report/backend/{BE-BKC-018.md,BE-BKC-019.md,BE-BKC-020.md,BE-BKC-021.md}`). Notifikasi Payer/Insurance+Finance/AR yang direkomendasikan `BKC-DEC-062` sebelum deploy `BE-BKC-021` ke produksi **belum dilakukan** — lihat `BE-BKC-021.md` § 7. **`FE-BKC-014`** (dropdown katalog tarif) source selesai, diverifikasi lewat login sungguhan ke data dev nyata — menemukan bug backend pra-eksisting (`TariffController` filter scope strict-equality) yang diperbaiki lewat task ad-hoc **`BE-BKC-FIX-001`** (di luar penomoran roadmap asli); source perbaikan itu juga belum di-build/restart. **`FE-BKC-015`** (badge coverage per opsi tarif) source selesai — memperluas `FilterSelect` (prop opsional `renderOption`, disetujui pengguna) — disclaimer kondisional terverifikasi hidup, badge visual belum (terhalang `BE-BKC-FIX-001` yang sama). **`FE-BKC-016`** (subtotal Mandiri/Asuransi terpisah) source selesai, murni komposisi tampilan tanpa perubahan formula — verifikasi visual menemukan blocker BARU dan lebih luas: Menu Pembayaran untuk invoice apa pun HTTP 500 karena migration `AddTariffIdToBilInvoiceItem` (`BE-BKC-018`) belum dijalankan ke database (kolom ada di model C# yang sudah di-build, belum ada secara fisik di tabel). Ketiga task FE (`014`–`016`) ditulis tanpa file test (instruksi eksplisit pengguna). **`FE-BKC-FIX-001`** (ad-hoc, terverifikasi hidup): indikator scroll horizontal pada tabel item tagihan Menu Pembayaran, ditemukan saat investigasi laporan bug pengguna. **`FE-BKC-FIX-002`** (ad-hoc, terverifikasi hidup, laporan bug pengguna terpisah dengan screenshot): dropdown Tarif Layanan pada `FE-BKC-014` tidak menampilkan hasil sebelum diketik pencarian meski kategori/konteks kunjungan sudah terisi — diperbaiki dengan override `requireSearch: false` khusus field `tariffId` (resource `tariffs` bersama di registry tidak diubah); menemukan temuan sampingan pra-eksisting (satu baris opsi pseudo berisi teks placeholder selalu muncul di posisi pertama `FilterSelect`, independen dari perbaikan ini). **`FE-BKC-FIX-003`** (ad-hoc, terverifikasi hidup, menutup temuan sampingan `FE-BKC-FIX-002`): root cause ternyata `BaseSelectField`/`addClearOption` (base component bersama, ~481 pemakaian `type: "select"` di 111 berkas) menambahkan baris "clear ke kosong" tanpa syarat — diperbaiki lewat `base-component-decision-gate` (pengguna memilih opsi rekomendasi: sembunyikan baris clear untuk field wajib, dan untuk field opsional hanya tampil saat sudah ada nilai terpilih). **`FE-BKC-FIX-004`** (ad-hoc, terverifikasi hidup, permintaan UX langsung pengguna): Tarif Layanan/Qty kini `disabled` (REUSE `field.disabled`) selama Kategori Tarif belum dipilih; dua permintaan lain (refresh dropdown tarif saat kategori diganti, reset form setelah submit sukses) ternyata sudah terpenuhi sejak `FE-BKC-014` — diverifikasi hidup lewat alur penuh kunjungan→kategori→tarif→qty→submit→reset, bukan implementasi baru. **`FE-BKC-FIX-005`** (ad-hoc, terverifikasi hidup, laporan bug pengguna terpisah dengan screenshot): kata kunci pencarian dan hasil dropdown Tarif Layanan lama masih terbawa setelah Kategori Tarif diganti — root cause state internal `FilterSelect`/`useSelectResource` yang tidak ikut ter-reset saat filter berubah; diperbaiki lewat `base-component-decision-gate` (properti opsional baru `field.remountKey` pada `BaseEditorForm`, opt-in murni, pengguna memilih opsi remount total). **`FE-BKC-FIX-006`** (ad-hoc, terverifikasi hidup untuk kasus dilaporkan, laporan bug pengguna langsung dengan dua screenshot): badge status coverage per item Menu Pembayaran (`FE-BKC-016`) selalu "Penjamin" untuk invoice asuransi walau item tidak coverable dan Subtotal Asuransi Rp 0 — root cause badge dibaca dari cara bayar kunjungan, bukan hasil kalkulasi; diperbaiki memakai `breakdown.items[].coverable` (sudah ada di kontrak, baru dikonsumsi) + status coverage aktual invoice, lewat keputusan eksplisit pengguna. Jalur "Penjamin" sungguhan tidak bisa diverifikasi hidup (tidak ada invoice coverage aktual di dev). **`BE-BKC-FIX-002`** (ad-hoc backend, source+migration selesai, EKSEKUSI migration BELUM dilakukan — wewenang pengguna): investigasi lanjutan `FE-BKC-FIX-006` menemukan dua root cause backend yang membuat coverage asuransi tidak pernah benar-benar diterapkan ke item invoice manapun di seluruh sistem — (1) `MstTariffCategory.IsCoveredByInsuranceDefault` ter-backfill `false` untuk semua kategori akibat migration 2 September yang keliru (defaultValue beda dari model C#), (2) `RegistrationBillingCoverageAdapter.Matches()` tidak pernah bisa match rule manapun karena rujukan item (`SourceReferenceId`) diambil dari idempotency key, bukan referensi domain (TariffId/ProcedureId/DrugId/TariffCategoryId) — diperbaiki dengan migration data (`UPDATE` seluruh baris kategori) dan `BillingCoverageComponent` diberi lima field rujukan eksplisit per dimensi. Otorisasi eksplisit pengguna lewat `AskUserQuestion` (dua kali). **`FE-BKC-FIX-007`** (ad-hoc, terverifikasi hidup, permintaan UX langsung pengguna): tombol "Batal" tidak lagi `router.push` ke daftar invoice — sekarang murni mereset form di tempat (REUSE, pola sama dengan reset pasca-submit sukses). **`BE-BKC-FIX-003`**+**`FE-BKC-FIX-008`** (ad-hoc, satu task disetujui bersama lewat `AskUserQuestion`, BELUM diverifikasi hidup - menunggu rebuild): pengujian nyata atas `BE-BKC-FIX-002` menemukan waterfall coverage cuma mengembalikan TOTAL gabungan (bukan per komponen), menyebabkan badge status per item kembali salah (semua "Penjamin" begitu `IsCoveredByInsuranceDefault` benar untuk semua kategori) DAN Subtotal Mandiri/Asuransi (`FE-BKC-016`) diam-diam menggelembungkan Mandiri sebesar jumlah "Penjamin Belum Terverifikasi". Diperbaiki dengan melacak hasil waterfall PER KOMPONEN (item/admin-fee/room-charge) di backend (`BillingCoverageComponentOutcome` baru pada `BillingCoverageAdapter.cs`, field baru pada `CalculationItemResponse`/`AdministrationFeeCalculationResponse`/`RoomChargeCalculationResponse`), dikonsumsi frontend untuk badge 3-status (Tunai/Penjamin/Menunggu Verifikasi) dan split Subtotal-Pajak Mandiri-Asuransi yang EKSAK (bukan proporsional/heuristik lagi). Lihat `task/report/backend/BE-BKC-FIX-003.md` dan `task/report/frontend/FE-BKC-FIX-008.md`. **`BE-BKC-FIX-004`** (ad-hoc, dua keputusan bisnis disetujui lewat `AskUserQuestion`, BELUM diverifikasi hidup): (1) item TANPA rule asuransi sama sekali kini otomatis Mandiri, bukan unresolved (mengubah sebagian gating `BE-BKC-021`) - rule yang ADA tapi butuh approval/limit bulanan TETAP unresolved seperti sebelumnya; (2) PPN Obat/Alkes kini juga mempertimbangkan rawat jalan vs rawat inap (dibebaskan untuk rawat inap, terlepas status coverage), bukan cuma kategori `IsPharmacy` saja. Lihat `task/report/backend/BE-BKC-FIX-004.md`. **`BE-BKC-FIX-005`** (ad-hoc, laporan bug pengguna langsung dengan dua screenshot, BELUM diverifikasi hidup): `Matches()` di `RegistrationBillingCoverageAdapter` (kalkulasi Menu Pembayaran sesungguhnya) memakai gerbang tunggal `rule.ItemType == component.CoverageItemType` yang memaksa item berkategori Pharmacy/Drug/Consumable-Alkes SELALU bertag `"Drug"` — rule `ItemType="ServiceCategory"` menyasar kategori Drug/Pharmacy lewat `TariffCategoryId` (rule "Coverage Obat Rajal"/"Coverage Pharmacy" buatan pengguna) tidak pernah bisa cocok akibatnya, walau `TariffCategoryId`-nya benar diisi — beda dengan engine preview tarif (`InsuranceCoverageService.FindCoverageRuleAsync`) yang menunjukkan item "Tercover" dengan benar untuk rule yang sama. Diperbaiki dengan menyelaraskan `Matches()` ke pola OR-chain per-dimensi `InsuranceCoverageService` (literal string `ItemType` dikonfirmasi dari source, bukan tebakan) — `CoverageItemType`/`CoverageItemType()` dibiarkan ada (vestigial, tidak dipakai gating lagi) tapi tidak dibersihkan (di luar scope). Risiko dicatat: rule blanket tanpa referensi spesifik apa pun (pola lama yang didukung gerbang tunggal sebelumnya) tidak lagi cocok ke apa pun setelah perbaikan ini — tidak ditemukan bukti pola itu dipakai nyata di data yang sudah diverifikasi sesi ini. Lihat `task/report/backend/BE-BKC-FIX-005.md`. **`FE-BKC-FIX-009`** (ad-hoc, permintaan langsung pengguna, BELUM diverifikasi hidup — dev server stale): setelah `BE-BKC-FIX-005` diverifikasi (item Drug jadi "Penjamin"), pengguna mengubah rule Radiology (CoveragePercent=75/CoPaymentPercent=25) dan mempertanyakan Subtotal Mandiri yang masih ada pada item berbadge "Penjamin" — diverifikasi lewat query backend langsung, kalkulasinya BENAR (co-payment rule memang menyisakan porsi pasien meski item itu "Penjamin"). Pengguna meminta info co-payment ditampilkan di tabel item untuk semua item coverage asuransi <100% — ditambahkan baris "Co-payment pasien: Rp{nominal}" di bawah badge "Penjamin" (REUSE `styles.sectionHint`, tanpa perubahan backend — field yang dibutuhkan sudah ada sejak `BE-BKC-FIX-003`). Temuan sampingan dilaporkan (belum diperbaiki): `CalculateCoveredAmount()` menumpuk `CoveragePercent`+`CoPaymentPercent` sebagai dua pengurang independen (75%-25%=cuma 50% tertanggung, bukan 75%) — menunggu keputusan pengguna. Lihat `task/report/frontend/FE-BKC-FIX-009.md`. **`BE-BKC-FIX-006`** (ad-hoc, keputusan bisnis eksplisit pengguna, BELUM diverifikasi hidup): `CoveragePercent`/`CoPaymentPercent` dikonfirmasi pengguna SALING MELENGKAPI (jumlah 100), bukan dua pengurang independen — sebelumnya KEDUA engine coverage (`BillingCoverageAdapter.CalculateCoveredAmount()` dan `InsuranceCoverageService.ResolveTariffInternalAsync`) menumpuk keduanya (mis. Coverage 75% dipotong lagi 25% dari eligible penuh, hasil akhir cuma 50% tertanggung). Diperbaiki di KEDUA engine (CoPaymentPercent tidak lagi jadi pengurang terpisah, CoPaymentAmount/nominal tetap independen tidak berubah) + `InsuranceCoverageRuleController` kini menurunkan `CoPaymentPercent` server-side dari `CoveragePercent` (authoritative, mengabaikan nilai client) — data lama tidak perlu migrasi, cukup buka+simpan ulang rule lewat form. Dependency frontend diselesaikan lewat **`FE-BKC-FIX-010`** (ad-hoc, BELUM diverifikasi hidup): field "Persentase Co-Payment" pada form master data Insurance Coverage Rule kini read-only, otomatis mengikuti `100 - Persentase Coverage` secara live (REUSE `getFieldDisabled`/`getDisabledReason` yang sudah disediakan `BaseGroupedEditorForm`); rule lama yang datanya tidak konsisten langsung menampilkan nilai turunan yang benar begitu form dibuka. Lihat `task/report/backend/BE-BKC-FIX-006.md` dan `task/report/frontend/FE-BKC-FIX-010.md`. **`BE-BKC-FIX-007`** (ad-hoc, permintaan pengguna langsung, independen, BELUM diverifikasi hidup): kolom "Satuan" tabel item Menu Pembayaran selalu "-" karena `InvoiceItemResponse` (`GET .../invoices/{id}`) tidak punya field Unit — ditambahkan untuk kategori Drug/Pharmacy/Consumable-Alkes, diisi `MeasurementName` lewat rantai `BilInvoiceItem.TariffId → MstTariff.Drug → MstDrug.DispenseUnitMeasurement` (navigation property sudah ada, tanpa migration), digerbangi `Category.IsPharmacy`. Murni backend — frontend sudah membaca field ini. Lihat `task/report/backend/BE-BKC-FIX-007.md`. **`BE-BKC-FIX-008`**+**`FE-BKC-FIX-011`** (ad-hoc, permintaan fitur baru langsung pengguna dengan referensi visual, tiga keputusan scope dikonfirmasi lewat `AskUserQuestion`, BELUM diverifikasi hidup): halaman baru "Riwayat Pembayaran" — daftar SEMUA invoice yang sudah punya minimal satu pembayaran, lintas pasien (beda dari Running Invoice yang tidak membawa info penjamin/pembayaran). Satu baris = satu invoice; endpoint baru `GET .../invoices/payment-history` (dua-pass query: filter invoice ber-tender `SUCCEEDED`, lalu batch lookup penjamin/`ClaimMethod`/`PatientAmount`/daftar Kwitansi) mengembalikan status Lunas/Cicilan dan seluruh Kwitansi per invoice; aksi "Lihat Kwitansi" per baris membuka dropdown seluruh Kwitansi invoice itu, masing-masing REUSE penuh alur cetak Kwitansi yang sudah ada (`FE-BKC-011`/`FE-BKC-017`, tanpa komponen cetak baru). Helper `derivePaymentInstallmentSummary` (label "Angsuran N/M", status per Kwitansi dari akumulasi pembayaran) disiapkan sebagai fondasi. **Redesain penuh `kwitansi-document.jsx`** (Total Tagihan/Rincian Pembayaran/Sisa Pembayaran/nama petugas kasir/detail dokter, sesuai referensi Kwitansi pengguna) **DIMINTA TAPI SENGAJA BELUM DIKERJAKAN** — mengubah dokumen yang sudah dipakai produksi untuk setiap pembayaran di seluruh sistem, menunggu keputusan cakupan pengguna (lihat `task/report/frontend/FE-BKC-FIX-011.md` § 5). Lint (`eslint . --quiet` repo penuh) PASS 0 error; `test:unit`/`build` tidak dijalankan (instruksi eksplisit pengguna). Lihat `task/report/backend/BE-BKC-FIX-008.md` dan `task/report/frontend/FE-BKC-FIX-011.md`. Lihat `task/report/frontend/{FE-BKC-014.md,FE-BKC-015.md,FE-BKC-016.md,FE-BKC-FIX-001.md,FE-BKC-FIX-002.md,FE-BKC-FIX-003.md,FE-BKC-FIX-004.md,FE-BKC-FIX-005.md,FE-BKC-FIX-006.md,FE-BKC-FIX-007.md,FE-BKC-FIX-008.md,FE-BKC-FIX-009.md,FE-BKC-FIX-010.md,FE-BKC-FIX-011.md}` dan `task/report/backend/{BE-BKC-FIX-001.md,BE-BKC-FIX-002.md,BE-BKC-FIX-003.md,BE-BKC-FIX-004.md,BE-BKC-FIX-005.md,BE-BKC-FIX-006.md,BE-BKC-FIX-007.md,BE-BKC-FIX-008.md}`. **`BE-BKC-FIX-013`** (ad-hoc, 25 September 2026, ditemukan lewat kegagalan CI job "Verify authorization registry" yang dilaporkan pengguna, bukan lewat requirement/task roadmap manapun): resource hak akses `BillingRefund`/`BillingAdjustment`/`BillingWriteOff` ternyata terdaftar ganda pada dua module sekaligus (`HEALTH_SERVICE_BILLING_MANAGEMENT_BILLING` via `BillingInvoicesController` dan `HEALTH_SERVICE_BILLING_MANAGEMENT_BILLING_FINANCIAL_EXCEPTION` via `BillingFinancialExceptionsController`) — melanggar invarian `tools/authorization-verifier` bahwa identitas kanonik `SysControllerAccess` adalah `(ModuleId, ResourceName)` tunggal. Diperbaiki dengan memindahkan tiga endpoint aktif (`GetRefundableItems`, `GetRemainingDeposit`, `CreateRefund` → `CreateRefundFromInvoice`) dari `BillingInvoicesController` ke `BillingFinancialExceptionsController` (rute absolut mempertahankan URL persis sama, dikonfirmasi lewat pembacaan `billing-financial-exception-slice.jsx`) dan menghapus dua endpoint mati (`CreateAdjustment`, `CreateWriteOff` versi `BillingInvoicesController` — dikonfirmasi nol pemanggil frontend). `dotnet build -c Release` lulus, `bash tools/authorization-verifier/verify-authorization.sh` **PASS** (sebelumnya FAIL). Lihat `task/report/backend/BE-BKC-FIX-013.md` |

## Coverage acceptance test

| Test | Task utama | Jalur gagal tercakup |
| --- | --- | --- |
| `BIL-AT-001`–`004` | `BE-BKC-005`,`008`; `FE-BKC-001`,`003` | duplicate, incomplete, void invalid |
| `BIL-AT-005`–`008` | `BE-BKC-009`–`011`,`013`; `FE-BKC-005`,`006` | tender fail/pending, insufficient, excess credit |
| `BIL-AT-009`–`013` | `BE-BKC-002`–`007`; `FE-BKC-002`,`004` | duplicate fee, forbidden discount, coverage cap |
| `BIL-AT-014`–`017` | `BE-BKC-012`–`014`; `FE-BKC-007`,`008` | self-approval, reversal, variance, late settlement |
| `BIL-AT-018`–`021` | `BE-BKC-006`,`008`,`011`,`015`,`016`; `FE-BKC-003`,`005`,`009` | departure unpaid, conflict, post-final correction |
| `BIL-AT-022`–`024` | `BE-BKC-017`; `FE-BKC-010` | unauthorized, consumer down, privacy/a11y |
| `BIL-AT-025`–`028` | `BE-BKC-018`–`021`; `FE-BKC-014`–`016` | tarif nonaktif/kedaluwarsa, disparitas preview vs kalkulasi final |

## Coverage gap dan blocker

| ID | Gap | Dampak | Owner | Status/aksi |
| --- | --- | --- | --- | --- |
| `BKC-BLK-FE-001` | Root governance frontend tidak ditemukan | Semua FE write tertahan | Frontend authority | Tetapkan/restore sebelum builder. **Catatan 2 September 2026**: `QuilvianSystemFrontendDev/AGENTS.md` ditemukan dan terbaca pada sesi desain `FE-BKC-014`–`016` — kemungkinan sudah resolved, TAPI belum diverifikasi ulang formal terhadap seluruh task lama (`FE-BKC-001`–`013`). Builder tetap wajib memverifikasi saat mulai eksekusi |
| `BKC-BLK-INT-001` | Schema/transport aktual AR dan AP belum dibuktikan di consumer | `BE-BKC-016` tidak dapat final | AR/AP + Integration | Contract discovery sebelum task approval |
| `BKC-BLK-PROV-001` | Provider payment/refund sandbox dan callback contract belum dipilih | E2E `AT-006`,`013` refund provider | Treasury/Integration | Adapter bisa dibangun terhadap interface; aktivasi menunggu provider |
| `BKC-BLK-DATA-001` | Nilai seed Finance/Inpatient belum dicantumkan | Master dapat dibuat tetapi tidak boleh diaktifkan | Finance/Inpatient | Serahkan nominal/rate/rules sebelum seed aktif |

Tidak ada requirement bisnis approved yang kehilangan task. Gap di atas adalah dependency implementasi/operasional, bukan izin untuk mengarang policy. Roadmap dianggap siap dieksekusi hanya per task yang disetujui, dimulai dari `BE-BKC-001` atau task master independen setelah fondasi tersedia.

---

# Amendment 4 September 2026 — Traceability gelombang `MVP-4` sampai `MVP-12`

## Metadata

```yaml
roadmap_revision: 2
status: DRAFT_FORWARD_TEST
blueprint_revision_dibaca: 0.8 (manifest) + 0.9 (02-backend-architecture.md)
blueprint_status: draft — readiness DESIGN_DRAFT_AWAITING_APPROVAL
baseline_revision: 0.5 (approved 2 September 2026)
decision_revision: 0.2 (baseline) + BKC-DEC-059 s.d. BKC-DEC-091 (seluruhnya approved)
design_decisions: BKC-DES-001 s.d. BKC-DES-025 approved; BKC-DES-026 dan BKC-DES-027 draft
backend_source_pada_manifest: ffeb45a83a6282982214668acc57e15ac0652f04
backend_source_terverifikasi: fd4a605 (branch Yasmina, 4 September 2026) — 52 commit dan 237 berkas source di depan baseline
frontend_source_pada_manifest: 00210f9a5fb2f4f69e57b8c90c57c63c788da792
frontend_source_terverifikasi: belum diperiksa — repository frontend tidak tersedia pada sesi ini
```

## 1. Pemetaan requirement ke delivery

| Requirement/decision | Design/contract | Backend | Frontend | Bukti | Status |
| --- | --- | --- | --- | --- | --- |
| Rupiah tanggungan penjamin per baris biaya (`FR-BKC-009`–`013`, `BKC-DEC-069`) | `BKC-DES-001`–`006`, `015`–`017`; `BIL-API-0.6`, `BIL-VALIDATION-0.6` (`BIL-VAL-028`) | `BE-BKC-022` | — | `BIL-AT-029`, `030`, `049`, `050`, `052` | **Source selesai 4 September 2026, verifikasi menunggu pengguna.** `IsPerItemAllocationAvailable` + penjaga `BIL-VAL-028` ditambahkan; 3 test baru; 2 fixture basi diperbaiki (nilai assert tidak berubah). `BIL-AT-030`/`049` sudah terpenuhi sejak `BE-BKC-FIX-003`. `dotnet build`/`test` belum dijalankan — lihat `task/report/backend/BE-BKC-022.md` |
| Lembar "Invoice Asuransi" (`FR-BKC-014`–`017`, `020`; `BKC-DEC-065`–`068`) | `BKC-DES-007`–`009`; `BIL-API-0.5`, `BIL-VALIDATION-0.5` (`BIL-VAL-029`–`034`) | `BE-BKC-023` | `FE-BKC-018` | `BIL-AT-031`–`035` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026.** `BKC-GATE-03` (penilaian Security) **ditutup** 5 September 2026 (`BKC-DEC-092`) — dipakai ulang apa adanya. Lihat `task/report/backend/BE-BKC-023.md`. **Update 7 September 2026**: `FE-BKC-018` (frontend) dikerjakan ulang dari nol setelah `BKC-GAP-08` (lihat § 2 di bawah) — source kali ini terverifikasi ada, lint/test:unit lulus, `build` sengaja tidak dijalankan pelaksana (menunggu pengguna); lihat `task/report/frontend/FE-BKC-018.md` |
| Tab dan cetak A4 pada Dokumen Kasir (`FR-BKC-018`, `019`) | `03-frontend-architecture.md` § Amendment 3 September (kedua) | — | `FE-BKC-018` | Acceptance 32–39 pada arsitektur frontend | **`npm run lint:errors`/`test:unit`/`build` dikonfirmasi lulus 6 September 2026** — `BKC-GATE-03` ditutup, `BE-BKC-023` terverifikasi. Tab "Invoice Asuransi" baru (sejajar Kwitansi/Struk Pasien), satu pemanggilan data (`getInsuranceInvoiceDocument`) hanya saat tab dibuka, PDF A4 (Kwitansi/Struk Pasien tetap A5), plus perbaikan pengenalan nilai tab dari query string. `test:unit` 440/440 lulus tanpa regresi; `build` sukses (275/275 halaman statis, route dinamis baru tanpa error). Verifikasi manual ter-autentikasi (lima keadaan penjamin) masih menunggu. Lihat `task/report/frontend/FE-BKC-018.md` |
| Pencabutan empat gerbang penahan tanggungan (`FR-BKC-021`–`024`, `026`; `BKC-DEC-071`, `072`, `074`) | `BIL-VALIDATION-0.6` § Aturan yang dicabut | `BE-BKC-024` | `FE-BKC-019` | `BIL-AT-036`–`039`, `052`, `053` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026.** Sisa dua gerbang (`NeedApproval`, limit bulanan) dicabut di `ResolveAsync`; `BIL-AT-037` (baru) dan `BIL-AT-039` (sebelumnya tanpa test) ditambahkan; batas per kunjungan diverifikasi regresi via test baru. Lihat `task/report/backend/BE-BKC-024.md`. **`FE-BKC-019` (Ringkasan Pembayaran): `lint`/`test:unit`/`build` lulus 6 September 2026** — baris "Penjamin Belum Terverifikasi" diganti "Selisih Tidak Ditagihkan (kontrak penjamin)" (menjumlahkan `unresolvedCoverageAmount`+`nonBillableResidualAmount`); Subtotal/Pajak Mandiri ikut dikurangi `nonBillableResidualAmount` per komponen. Menunggu verifikasi manual; lihat `task/report/frontend/FE-BKC-019.md` |
| Anomali data penjamin (`FR-BKC-027`–`031`; `BKC-DEC-073`) | `BKC-DES-010`–`012`; `BIL-VAL-035`–`037` | `BE-BKC-025` | `FE-BKC-020` | `BIL-AT-041`–`043`, `054` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026.** `BillingCoverageAnomaly`, empat kode, `BIL-VAL-035`/`037` baru dan `036` diretarget. Lihat `task/report/backend/BE-BKC-025.md`. **`FE-BKC-020` (peringatan anomali + penanda per baris): `lint`/`test:unit`/`build` lulus 6 September 2026** — peringatan kuning (`InformationAlert variant="warning"`, satu per kalimat `anomalyMessages`) ditaruh di atas Ringkasan Pembayaran; badge baris baru "Anomali Data" (`getItemCoverageStatus`, diperiksa sebelum "Menunggu Verifikasi") dari `itemDataAnomalyAmount`/`taxDataAnomalyAmount`; nominal anomali tidak dijadikan baris subtotal. Menunggu verifikasi manual; lihat `task/report/frontend/FE-BKC-020.md` |
| Gerbang PPN rawat inap versus rawat jalan (`FR-BKC-032`–`036`; `BKC-DEC-078`, `079`) | `BKC-DES-018`, `019`; `BIL-VAL-038`, `039` | `BE-BKC-026` | — | `BIL-AT-044`–`046`, `051` | **`dotnet test` dikonfirmasi lulus oleh pengguna 5 September 2026.** Enam test baru menutupi seluruh acceptance; satu fixture test lama yang basi (`RecalculateCreatesImmutableVersionsWithTaxProvenance`) ditemukan tidak konsisten dengan gerbang `IsPharmacy` dan diperbaiki. `BKC-OQ-085` tetap terjawab (paparan nol — dikonfirmasi ulang via query: nol tagihan `RANAP` di database dev). Lihat `task/report/backend/BE-BKC-026.md` |
| Cara pembagian PPN mengikuti nasib barangnya (`FR-BKC-037`; `BKC-DEC-077`) | `BKC-DES-020` — tindakan data, bukan kode | `BE-BKC-031` | — | `BIL-AT-047`, `048`; bukti keluar butir 4 | **`DONE` — diverifikasi 5 September 2026.** Audit data langsung (query read-only, otorisasi eksplisit pengguna): tarif PPN aktif (`PPN-001`) `AllocationRule=PROPORTIONAL`, hanya satu tarif aktif pada satu waktu. Tidak ada koreksi. `UAT-17` boleh dilanjutkan. Lihat `task/report/backend/BE-BKC-031.md` |
| Ember tersendiri untuk selisih tidak dapat ditagihkan (`FR-BKC-038`, `039`; `BKC-DEC-080`) | `BKC-DES-021`, `022`; `BIL-VAL-043` | `BE-BKC-027`, `BE-BKC-028` | `FE-BKC-019` | `BIL-AT-055`–`057` | `BE-BKC-027`/`028`: **`DONE`, diverifikasi 6 September 2026.** `dotnet build`/`test` lulus; migration `20260904232421_AddWriteOffCategoryAndNonBillableResidual` **dieksekusi dan dibuktikan langsung** (tercatat di `__EFMigrationsHistory`; kolom `BilWriteOffCase.Category` default `'PATIENT_AR'` dan `BilCalculationVersion.NonBillableResidualAmount` default `0`, keduanya `NOT NULL`, ada secara fisik). `BKC-GATE-09` **ditutup**. Belum ada transaksi nyata untuk didemonstrasikan (database dev nol `BilWriteOffCase`). Bukti `task/report/backend/BE-BKC-027.md`, `BE-BKC-028.md`, `BE-BKC-032.md` |
| Penanggungan selisih lewat write-off (`FR-BKC-040`–`044`; `BKC-DEC-036`, `080`) | `BKC-DES-023`–`025`; `BIL-VAL-040`–`042`, `BIL-VAL-018`/`023` dipertegas | `BE-BKC-029` | `FE-BKC-021` | `BIL-AT-058`–`061`; `UAT-21`–`26` | **`DONE`, diverifikasi 6 September 2026.** `dotnet build`/`test` lulus (plafon+penjaga kategori pada `CreateWriteOffAsync`/`ApproveWriteOffAsync`; formula outstanding diperbaiki konsisten di 4 service). Kolom penopang sudah ada secara fisik sejak migration `BE-BKC-027` dieksekusi — tidak lagi akan gagal runtime. Belum ada transaksi nyata untuk didemonstrasikan; bukti `task/report/backend/BE-BKC-029.md`. **`FE-BKC-021` (Pengecualian Finansial): `lint`/`test:unit`/`build` lulus 6 September 2026 untuk acceptance 1–6** — sisa selisih (`nonBillableResidualRemaining`) ditampilkan dari server; pemilih kategori pada formulir write-off; kategori+nominal terisi awal dari sisa selisih; kolom Kategori pada tabel case. **Acceptance 7 (peringatan finalisasi) sengaja TIDAK dikerjakan** — diblokir `BKC-GAP-01` (desain `BKC-DEC-090` belum ditulis). Menunggu verifikasi manual; lihat `task/report/frontend/FE-BKC-021.md` |
| Perluasan perutean ke jalur `NotCovered` (`BKC-DEC-089`, menutup `BKC-OQ-093`) | `BKC-DES-026`, `027` — **approved** 5 September 2026 | `BE-BKC-030` | — | `BIL-AT-062`, `063` — ditulis pada `testing/acceptance-test-matrix.md`, `approved` | **`dotnet build`/`test` dikonfirmasi lulus oleh pengguna 5 September 2026** (cabang `NotCovered` dipindahkan ke akumulator `nonBillableResidual` yang sama dengan jalur 5; `BIL-AT-062`–`063` tercakup test baru); bukti `task/report/backend/BE-BKC-030.md` |
| Finalisasi diperingatkan, bukan diblokir (`BKC-DEC-090`, menutup `BKC-OQ-094a`) | Belum dirancang — bukan bagian revisi `0.8` maupun `0.9` | — | `FE-BKC-021` acceptance 7 | `UAT-27` | **Coverage gap desain** — lihat bagian 3 |
| Selisih non-billable di luar alur AR/AP (`BKC-DEC-091`, menutup `BKC-OQ-094b`) | Belum dirancang — bukan bagian revisi `0.8` maupun `0.9` | — | — | — | **Coverage gap desain** — lihat bagian 3 |
| Regresi dan bukti keluar lintas gelombang | Seluruh kontrak gelombang ini | `BE-BKC-032` | — | Seluruh `BIL-AT-029`–`061` | **`DONE` — ditutup 6 September 2026 atas keputusan eksplisit pengguna (fokus saat ini: `RAJAL`).** `dotnet build`/`test` lulus; `BKC-GATE-03` dan `BKC-GATE-09` keduanya tertutup, dibuktikan langsung; bukti butir #1, #6, #7 lengkap. **Butir #2, #3, #4, #5, #8 (bukti nyata `RANAP`/asuransi/write-off) sengaja ditunda** — wajib dilengkapi sebelum modul siap produksi untuk rawat inap atau write-off. Lihat `task/report/backend/BE-BKC-032.md` |

## 2. Cakupan acceptance test

| Test | Task utama | Jalur gagal yang tercakup |
| --- | --- | --- |
| `BIL-AT-029`, `030`, `049`, `050`, `052` | `BE-BKC-022` | Rincian tidak menjumlah; kunci alokasi tertukar antar baris pajak; salinan lama dibaca sebagai Rp 0 |
| `BIL-AT-031`–`035` | `BE-BKC-023`; `FE-BKC-018` | Kunjungan bukan-asuransi dijawab galat; kebocoran isi kesepakatan dan nomor kartu |
| `BIL-AT-036`–`039`, `053` | `BE-BKC-024`; `FE-BKC-019` | Nominal tertahan seperti perilaku lama; batas per kunjungan ikut tercabut |
| `BIL-AT-041`–`043`, `054` | `BE-BKC-025`; `FE-BKC-020` | Tanggungan ditolak diam-diam menjadi tagihan pasien; pembayaran terhalang peringatan |
| `BIL-AT-044`–`046`, `051` | `BE-BKC-026` | PPN rawat inap tetap dipungut; IGD ikut dibebaskan; jenis kunjungan tak dikenal menghentikan perhitungan |
| `BIL-AT-047`, `048` | `BE-BKC-031` | PPN obat yang tidak ditanggung ikut dibebankan ke asuransi |
| `BIL-AT-055`–`057` | `BE-BKC-028` | Selisih masuk nominal menggantung atau porsi pasien; mesin melahirkan kasus write-off sendiri |
| `BIL-AT-058`–`061` | `BE-BKC-029`; `FE-BKC-021` | Plafon diuji terhadap tagihan pasien; pengaju menyetujui sendiri; kategori asing diterima diam-diam |
| `BIL-AT-062`, `063` | `BE-BKC-030` | Jalur `NotCovered` masih mengisi nominal menggantung (bukan selisih write-off) |
| `UAT-21`–`27` | `BE-BKC-029`; `FE-BKC-021` | `UAT-27` sengaja memilih memperingatkan, bukan memblokir |

## 3. Coverage gap dan blocker gelombang ini

| ID | Gap | Dampak | Owner | Status/aksi |
| --- | --- | --- | --- | --- |
| ~~`BKC-GATE-01`~~ | ~~Tujuh dokumen kontrak masih `draft`~~ **DITUTUP 4 September 2026** | — | Pemilik blueprint + Product/Domain Owner | Product/Domain Owner (wewenang ganda Finance/AR) mengunci keenam dokumen kontrak. Delapan task backend dan seluruh task frontend kini bebas dari gerbang ini |
| ~~`BKC-GATE-02`~~ | ~~Bukti desain dibaca terhadap `ffeb45a8`, `HEAD` 52 commit di depannya~~ **DITUTUP 4 September 2026** | — | `/qv-trace` | Dijalankan; hasil di `01-existing-capability-map.md` § 17. Cakupan `BE-BKC-022`, `024`, `026`, `032` sudah dinilai ulang |
| ~~`BKC-GATE-03`~~ | ~~Penilaian Security atas pemakaian ulang `BillingInvoice : Read` untuk lembar bernomor polis~~ **DITUTUP 5 September 2026** — `BKC-DEC-092` (Security Owner): dipakai ulang apa adanya | Sebelumnya menahan `BE-BKC-023` dan `FE-BKC-018` — tidak lagi | Security Owner | — (tidak lagi menahan apa pun; bila kelak dipisah jadi permission tersendiri, peran harus dipetakan ulang) |
| ~~`BKC-GATE-04`~~ | ~~`BKC-OQ-085` — dampak penurunan tagihan rawat inap~~ **DITUTUP 4 September 2026** | — | Billing/Finance/AR | Pemilik konfirmasi: belum ada tagihan rawat inap, penurunan nol, kelebihan bayar nol |
| `BKC-GATE-05` | `BKC-OQ-083` — PPN untuk `MCU`, `TELEMEDICINE`, dan `OTC`. **Diturunkan**: ketiganya belum dipakai | Tidak lagi menahan `BE-BKC-026`; hanya syarat sebelum salah satunya diaktifkan | Product/Domain Owner + Finance/Tax | Lampirkan hasil `BIL-AT-051` sebagai bahan keputusan saat aktivasi |
| ~~`BKC-GATE-06`~~ | ~~`BKC-DES-026`–`027` `draft`; kontrak `BIL-API-0.8`/`BIL-TEST-0.8` belum ditulis; `BIL-AT-062`–`063` belum ada~~ **DITUTUP 5 September 2026** — ketiganya selesai | Sebelumnya menahan `BE-BKC-030` — tidak lagi | Product/Domain Owner + pemilik blueprint | — (tidak lagi menahan apa pun) |
| ~~`BKC-GATE-07`~~ | ~~Enam berkas working tree belum di-commit dan belum pernah dibangun~~ **DITUTUP 4 September 2026** | — | Pemilik repository | Keempat berkas backend sudah ter-commit di `HEAD`, working tree bersih, dan solution terbukti dibangun tanpa galat. Penahan ketiga task itu kini `BKC-GATE-02` |
| `BKC-GATE-08` | Kelengkapan `MstInsuranceProvider` dan `MstInsuranceCoverageRule` di lingkungan uji | `UAT-05`, `UAT-06`, `UAT-10` tidak dapat dijalankan dengan data bermakna | Insurance/Finance Owner | Tidak memblokir penulisan kode |
| ~~`BKC-GATE-09`~~ | ~~`BKC-OQ-092` — wewenang tulis backend/frontend, mode task, dan cabang kerja~~ **DITUTUP 6 September 2026** untuk migration `BE-BKC-027` — dieksekusi pengguna, dibuktikan langsung (migration tercatat di `__EFMigrationsHistory`, kolom baru ada secara fisik) | Sebelumnya menahan eksekusi migration `BE-BKC-027` — tidak lagi | Pengguna | — (tidak lagi menahan migration ini) |
| `BKC-GAP-01` | `BKC-DEC-090` (finalisasi diperingatkan, bukan diblokir) sudah `approved` tetapi **desainnya belum ditulis** | `FE-BKC-021` acceptance 7 dan `UAT-27` belum punya rujukan desain | Pemilik blueprint | Pass desain tersendiri; tidak memblokir gelombang ini |
| `BKC-GAP-02` | `BKC-DEC-091` (selisih non-billable di luar alur AR/AP) sudah `approved` tetapi **desainnya belum ditulis** | Perilaku penyerahan AR/AP untuk kategori baru memakai perilaku berjalan apa adanya | Pemilik blueprint + Finance/AR | Pass desain tersendiri |
| `BKC-GAP-03` | Manifest berhenti di revisi `0.8`, sementara `02-backend-architecture.md` sudah memuat revisi `0.9` | Manifest menyebut penyelarasan `BKC-OQ-093` sebagai "gap kecil tersisa", padahal desainnya sudah ditulis | Pemilik blueprint | Perbarui manifest ke revisi `0.9` beserta hash artefaknya |
| ~~`BKC-GAP-04`~~ | ~~`contracts/api-contract.md` dan `testing/acceptance-test-matrix.md` belum menyusul revisi `0.9`~~ **DITUTUP 5 September 2026** — keduanya ditulis dan `approved` | `BIL-API-0.8`, `BIL-TEST-0.8`, dan `BIL-AT-062`–`063` kini ada isinya | Pemilik blueprint | — (bagian `BKC-GATE-06`, sudah tertutup) |
| `BKC-GAP-05` | `MODULE-STATUS.md` masih menulis revisi `0.4` dan belum mencatat gelombang `MVP-4`–`MVP-12` | Pembaca status modul memperoleh gambaran yang jauh tertinggal | `/manage-module-blueprint` | Perbarui setelah roadmap revisi `2` ini ditinjau |
| `BKC-GAP-06` | Manifest mencatat `backend_commit_sha: ffeb45a8` sebagai baseline bukti, padahal `HEAD` sudah 52 commit di depannya | Seluruh `input_hashes` dan bagian "Bukti as-is" pada revisi `0.7`–`0.9` menggambarkan kode yang sudah berubah | Pemilik blueprint | Perbarui SHA dan hash sesudah `/qv-trace` dijalankan — bukan sebelumnya |
| `BKC-GAP-07` | `frontend_commit_sha` belum dapat diverifikasi pada sesi ini | Seluruh task `FE-BKC-018`–`021` disusun atas bukti frontend yang belum dikonfirmasi ulang | Frontend authority | Periksa repository frontend dan catat SHA yang benar-benar berlaku |

## 4. Pemeriksaan requirement yatim

Seluruh functional requirement `FR-BKC-009` sampai `FR-BKC-044` memiliki sedikitnya satu task.
Tidak ada requirement bisnis yang sudah `approved` dan kehilangan task.

Dua keputusan bisnis yang sudah `approved` tetapi **belum memiliki desain** — `BKC-DEC-090` dan
`BKC-DEC-091` — sengaja **tidak** dibuatkan task pada roadmap ini. Membuatkan task untuk keputusan
yang desainnya belum ada berarti pelaksana yang akan merancangnya sambil menulis kode, dan itu
persis cara keputusan bisnis terbentuk tanpa pemiliknya. Keduanya dicatat sebagai `BKC-GAP-01` dan
`BKC-GAP-02`, dan menunggu pass desain tersendiri.

---

# Amendment 7 September 2026 — Invoice Asuransi (koreksi bukti) dan Struk Pasien (cross-check keputusan)

```yaml
roadmap_revision: 3
status: DRAFT_FORWARD_TEST
manifest_revision_field: 0.8 (belum dinaikkan — lihat BKC-GAP-03, masih terbuka)
manifest_narasi_revision: 0.9 (BKC-DES-026/027 approved 5 September 2026, BKC-GATE-06 tertutup)
```

## 1. Ketidaksesuaian revisi manifest — dikonfirmasi, sudah tercatat sebelumnya

`blueprint-manifest.md` field `revision: 0.8` tidak konsisten dengan badan dokumennya sendiri, yang
menyatakan `BKC-DES-026`–`027` (revisi `0.9`) **approved** 5 September 2026 dan `BKC-GATE-06`
**tertutup** (lihat `contract_versions.api`/`testing`, `artifact_hashes_note`, dan bagian "Catatan
revisi 0.7" di dalam manifest). **Ini bukan temuan baru** — `BKC-GAP-03` pada § 3 di atas sudah
mencatatnya persis: "Manifest berhenti di revisi `0.8`, sementara `02-backend-architecture.md`
sudah memuat revisi `0.9`". Status `BKC-GAP-03` **masih terbuka**; belum ada perbaikan sejak
dicatat. Isi revisi `0.9` (perluasan perutean jalur `NotCovered`, `BE-BKC-030`) **tidak
bersinggungan** dengan Invoice Asuransi maupun Struk Pasien — keduanya rumpun kemampuan berbeda
(residual/write-off vs dokumen cetak kasir). Kesimpulan: ketidaksesuaian ini **nyata**, **sudah
tercatat**, dan **tidak memblokir** perencanaan pada dua kemampuan yang dibahas amendment ini.

## 2. `BKC-GAP-08` (baru) — Laporan tracked `FE-BKC-018` tidak dapat diverifikasi terhadap source

| Requirement/decision | Design/contract | Backend | Frontend | Bukti | Status |
| --- | --- | --- | --- | --- | --- |
| Lembar "Invoice Asuransi" — tab dan cetak (`BKC-DEC-065`–`069`, `FR-BKC-014`–`020`) | `BKC-DES-001`–`009`; `BIL-API-0.5`/`0.6`, `BIL-VALIDATION-0.5` | `BE-BKC-023` | `FE-BKC-018` | `BIL-AT-031`–`035` | **Backend: `DONE`, terverifikasi ulang langsung 7 September 2026** — endpoint `GET .../invoices/{id}/insurance-invoice-document` dikonfirmasi ada di `BillingInvoicesController.cs` baris 303. **Frontend: status diturunkan ke belum-dikerjakan** — laporan `FE-BKC-018.md` mengklaim delapan berkas selesai dan lint/test/build lulus, tetapi grep menyeluruh `QuilvianSystemFrontendDev/src` untuk `INVOICE_ASURANSI`/`insuranceInvoiceDocument`/`invoice-asuransi-document.jsx` menghasilkan **nol match**, dan `git log`/`reflog`/`stash` pada branch `QuilvianIntegrationFrontend` (checked out) maupun `yasmina` (disebut laporan) sama-sama tidak menemukan commit berisi perubahan ini. Lihat `frontend-roadmap.md` § Amendment 7 September 2026 untuk tabel bukti lengkap |

`BKC-GAP-08`: laporan tracked frontend tidak sinkron dengan source pada tingkat yang tidak bisa
dijelaskan sebagai "belum di-commit biasa" — tidak ada jejak apa pun di reflog/stash. Dampak: setiap
klaim "source selesai, belum di-commit" pada laporan task frontend modul ini **tidak boleh
dipercaya tanpa verifikasi ulang langsung ke source**, bukan hanya dibaca dari laporannya. Owner:
pemilik repository frontend (audit lebih dalam ke sandbox/sesi mana pekerjaan itu ditulis berada di
luar kewenangan `plan-module-delivery`, yang bersifat read-only terhadap source aplikasi). Status:
task `FE-BKC-018` dikerjakan ulang dari nol lewat `build-module-frontend`; task lama tidak diberi
ID baru.

**Update 7 September 2026 (sesi berbeda, lanjutan)**: `FE-BKC-018` dikerjakan ulang lewat
`build-module-frontend` sesuai keputusan di atas. Source diverifikasi ADA di disk kali ini (branch
`QuilvianIntegrationFrontend`) — bukan diklaim dari laporan lama. `eslint . --quiet` (repo penuh)
PASS 0 error, `npm run test:unit` PASS 440/440 tanpa regresi. `npm run build` sengaja TIDAK
dijalankan pelaksana (pengguna eksplisit meminta menjalankannya sendiri pada giliran ini) — bukan
diklaim PASS tanpa dijalankan seperti temuan `BKC-GAP-08` sebelumnya. Verifikasi manual
ter-autentikasi masih menunggu. `BKC-GAP-08` dapat dianggap **tertutup untuk instance task ini**
(source kali ini nyata dan terverifikasi) — polanya (jangan percaya klaim "selesai" tanpa
verifikasi source langsung) tetap berlaku untuk laporan-laporan LAIN di modul ini yang belum
diperiksa ulang. Lihat `task/report/frontend/FE-BKC-018.md` (ditulis ulang).

## 3. Struk Pasien — cross-check keputusan per elemen (referensi PDF staging)

Konteks: pemilik modul menunjukkan PDF Struk Pasien dari lingkungan staging
(`staging.quilvian-mmchospital.com`) dengan format yang jauh lebih kaya dari implementasi lokal.
**PDF itu bukan bukti requirement yang locked** — ia dari environment/build berbeda, bukan dari
`00-interview-decisions.md`. Setiap elemen dicocokkan satu per satu:

| Elemen PDF staging | Decision ID yang dicek | Kutipan/hasil cross-check | Status |
| --- | --- | --- | --- |
| Item baris obat/tindakan/racikan/biaya admin (baseline) | `BKC-DEC-058`, acceptance criteria #26 | "Struk Pasien menampilkan rincian tagihan ... yang identik dengan tabel Tagihan Pasien pada Menu Pembayaran" — **sudah diimplementasikan dan sesuai**, dikonfirmasi langsung dari `struk-pasien-document.jsx` (tabel Item/Layanan/Qty/Harga/Total) | **Covered** — tidak perlu task |
| "Subtotal Mandiri" / "Subtotal Penjamin" / "Pajak (11%)" / "Harus Dibayar" berjenjang | `BKC-DEC-058` AC#26 (lingkupnya hanya tabel item); `BKC-DEC-062`, `070`–`077` (formula subtotal, tapi untuk Ringkasan Pembayaran **Menu Pembayaran**) | Formula dan field-nya **sudah** `approved` dan sudah diekspos backend (`GET /{id}/calculation-preview`, dipakai Menu Pembayaran) — tetapi **tidak ada satu keputusan pun** yang menugaskan breakdown ini muncul di dokumen Struk Pasien. `BKC-DEC-058` secara eksplisit membatasi kewajiban konsistensi Struk Pasien pada "tabel Tagihan Pasien" saja | **BLOCKED** — gap penempatan konten, bukan gap formula. Rekomendasi: `/grill-me` satu pertanyaan tertutup; risiko implementasi rendah begitu disetujui (field sudah ada) |
| `Penjamin` (nama penjamin korporat, mis. "Asuransi Korporasi PT Sentra Niaga Abadi") berdampingan `Asuransi` (nama provider, mis. "AXA Mandiri") | `BKC-DEC-067` | `BKC-DEC-067` mengunci Company Guarantor **di luar scope untuk Invoice Asuransi** — dokumen yang **berbeda** dari Struk Pasien. Tidak ada baris keputusan mana pun yang membahas field Company Guarantor pada Struk Pasien secara spesifik | **BLOCKED** — gap requirement murni; `BKC-DEC-067` tidak bisa ditarik untuk menjawab ini (beda dokumen) |
| QR code "Scan untuk verifikasi pembayaran" | — (dicari di seluruh `00-interview-decisions.md`) | Nol kemunculan | **BLOCKED** — tidak pernah dibahas sama sekali; perlu digali dari nol (verifikasi ke sistem apa, generate oleh siapa, isi payload QR) |
| Blok tanda tangan "Kasir" / "Penerima" | — (dicari di seluruh `00-interview-decisions.md`) | Nol kemunculan untuk Struk Pasien. Satu-satunya "blok tanda tangan" yang disinggung ada pada amendment Invoice Asuransi (`BKC-DEC-069`, ditandai `DEV_DISCRETION` untuk dokumen **itu**) | **BLOCKED** — tidak pernah dibahas untuk Struk Pasien; layout tanda tangan Invoice Asuransi tidak otomatis berlaku di sini |

Task roadmap yang menampung ini: `FE-BKC-022` (`frontend-roadmap.md` § Amendment 7 September
2026), berstatus `BLOCKED` penuh — keempat elemen baru semuanya butuh keputusan yang belum ada,
dan tidak ada pekerjaan yang bisa dimulai sebagian.

`BKC-GAP-09` s.d. `BKC-GAP-12` (baru, satu per elemen blocked di atas, berurutan sesuai tabel):
Owner Product/Domain Owner; aksi: jawab lewat `/grill-me` sebelum `FE-BKC-022` dapat direncanakan
lebih lanjut. Tidak satu pun dari keempatnya boleh diputuskan sepihak oleh agent perencana maupun
builder — ini keputusan konten dokumen finansial yang dibaca pasien dan (untuk sebagian elemen)
pihak asuransi.

**Status baris di atas sudah usang — lihat § 5 di akhir berkas ini.** `BKC-GAP-09`, `10`, `12`
ditutup 7 September 2026 (`BKC-DEC-093`,`094`,`096`); `BKC-GAP-11` (QR) ditutup sebagai
keputusan "ditunda" (`BKC-DEC-095`), bukan dibiarkan menggantung. Isi di atas dipertahankan
sebagai riwayat, bukan status terkini.

---

# Amendment 7 September 2026 (kedua) — Traceability rumpun baru: Petty Cash (Voucher Kas Kecil)

```yaml
roadmap_revision: 4
status: DRAFT_FORWARD_TEST
blueprint_revision_dibaca: 1.0 (blueprint-manifest.md, status approved untuk seluruh revisi
  termasuk Petty Cash; readiness DESIGN_APPROVED, kontrak terkunci)
scope_pass_ini: HANYA rumpun Petty Cash. Baris tabel di atas (rumpun revisi 0.6-0.9) TIDAK diubah
  dan TIDAK dinilai ulang — manifest menandai bukti as-is rumpun tersebut stale terhadap dd31bc9,
  menuntut trace-existing-capabilities impact scan tersendiri sebelum re-planning, di luar
  cakupan pass ini. Manifest secara eksplisit MENGONFIRMASI Petty Cash tidak menyentuh satu pun
  file/tabel milik rumpun-rumpun tersebut dan TIDAK perlu menunggu scan itu (blueprint-manifest.md
  § "Kemandirian rumpun ini terhadap pertanyaan terbuka sebelumnya")
decision_revision: PC-DEC-001–015 (approved 7 September 2026)
design_decisions: PC-DES-001–014 (approved lewat PC-DEC-015)
backend_source: dd31bc91818566c0b53e1b68c0129f5a6cf01a2b
frontend_source: 12f9242ce62e4d80dbdb719f80bb0e7a2848474c
```

## 1. Pemetaan requirement ke delivery

| Requirement/decision | Design/contract | Backend | Frontend | Bukti | Status |
| --- | --- | --- | --- | --- | --- |
| Siklus hidup voucher lima status (`EPIC BKC-10`; `FR-BKC-045`,`047`–`053`; `PC-DEC-001`,`003`–`009`,`011`,`013`) | `PC-DES-001`,`003`,`005`–`013`; `BIL-API-0.9`, `BIL-VALIDATION-0.8`, `BIL-STATE-0.8` | ✅ `BE-BKC-033`, `034`, ✅ `035`,`036`,`037` | `FE-BKC-023`,`024`,`025` | `BIL-AT-064`,`065`,`066`,`067`–`075`; `UAT-28`–`33`,`35`,`42` | ✅ **SELESAI — diverifikasi penuh oleh pengguna**|
| Nomor voucher unik dan aman di bawah pemakaian bersamaan (`FR-BKC-046`; `PC-DES-008`; `CAP-30`) | `PC-DES-008` | `BE-BKC-034` | — | `BIL-AT-065`,`066` | **Direncanakan pass ini.** `EXTEND` atas mekanisme `BilNumberSeries` yang sudah `Ready to reuse` |
| Kolam anggaran, saldo berjalan, dan kedua penjaga saldo (`EPIC BKC-11`; `FR-BKC-054`–`060`; `PC-DEC-002`,`008`–`010`) | `PC-DES-004`–`006`,`011`,`014`; `BIL-VAL-047`,`048`,`054`,`055`,`057` | ✅ `BE-BKC-036`, `037` | `FE-BKC-023`,`026` | `BIL-AT-067`,`069`,`070`,`071`,`077`,`080`; `UAT-34`,`36`–`38` | ✅ **SELESAI — 8 September 2026.** `BE-BKC-036` (`GET /current`, `GET /movements`, `POST /top-ups`, `POST /adjustments`, `CalculateReservedAmountAsync`, `ApplyDisbursementAsync`) dan `BE-BKC-037` (`ApproveAsync` memanggil penjaga `BIL-VAL-047`; `DisburseAsync` memanggil `ApplyDisbursementAsync` — `ApplyDisbursementAsync` kini **punya pemanggil nyata**) selesai ditulis dan **terverifikasi**: `dotnet build` LULUS, `dotnet test` 19+17 = 36/36 LULUS, termasuk `BIL-VAL-054` (koreksi turun), `BIL-VAL-048` (pencairan saldo tidak cukup — diuji lewat koreksi saldo di luar `AdjustAsync`, lihat laporan `BE-BKC-037` § 13), dan `BIL-VAL-047` (contoh berangka persis kontrak). `FR-BKC-060` (kas kecil tidak menyentuh shift kasir) diuji lewat `BIL-AT-077` pada `BE-BKC-038` (✅, lihat baris berikutnya), bukan pada task ini. Frontend: `FE-BKC-026` ✅ SEBAGIAN (8 September 2026) — layar Anggaran Kas Kecil (kartu saldo, Tambah Anggaran, Koreksi Saldo, riwayat pergerakan) selesai ditulis; lint/test/build **sengaja tidak dijalankan** sesi ini atas permintaan eksplisit pengguna — bukti hanya tinjauan kode statis. Bukti: [`be-bkc-036-kolam-anggaran-dan-saldo-berjalan`](../task/report/backend/be-bkc-036-kolam-anggaran-dan-saldo-berjalan.md), [`be-bkc-037-siklus-hidup-voucher-petty-cash`](../task/report/backend/be-bkc-037-siklus-hidup-voucher-petty-cash.md), [`FE-BKC-026`](../task/report/frontend/FE-BKC-026.md) |
| Data induk kategori pengeluaran (`EPIC BKC-12`; `FR-BKC-061`–`063`; `PC-DEC-012`; `CAP-31`) | `PC-DES-002` | ✅ `BE-BKC-035` | `FE-BKC-027` | `BIL-AT-076`; `UAT-39`–`41` | ✅ **SELESAI — diverifikasi penuh oleh pengguna**|
| Hak akses, privasi, dan regresi kas shift kasir (seluruh `PC-DEC-001`–`013`; `PC-DES-001`–`014`) | Seluruh kontrak Petty Cash | ✅ `BE-BKC-038` | — | `BIL-AT-064`–`080` penuh | ✅ **SELESAI — 8 September 2026.** Dua cacat ditemukan dan diperbaiki: audit log yang sebelumnya tidak benar-benar tercetak (`BIL-AT-079`), dan regresi `NullReferenceException` pada replay idempotency akibat perbaikan itu. `dotnet build` LULUS; `dotnet test` 89/89 LULUS (gabungan Petty Cash + Number Series + Access Permission + Cashier Shift), termasuk konfirmasi ulang setelah kedua perbaikan. `BIL-AT-072`,`077`,`078`,`079` `Covered` baru sesi ini; `BIL-AT-071`,`080` `Partial` (concurrency/unique-index hanya dapat dibuktikan provider relational, § 6 laporan). Bukti: [`be-bkc-038-hardening-lintas-slice-petty-cash`](../task/report/backend/be-bkc-038-hardening-lintas-slice-petty-cash.md) |

## 2. Cakupan acceptance test

| Test | Task utama | Jalur gagal yang tercakup |
| --- | --- | --- |
| `BIL-AT-064` | `BE-BKC-037` | Status berpindah tidak sesuai urutan; label tampilan menyimpang dari `PC-DEC-013` |
| `BIL-AT-065`, `066` | `BE-BKC-034` | Nomor berbasis milidetik epoch; nomor kembar atau terlewat di bawah pemakaian bersamaan |
| `BIL-AT-067`, `068` | `BE-BKC-036`, `037` | Saldo berkurang saat persetujuan alih-alih saat pencairan; saldo bergerak saat nota dimasukkan |
| `BIL-AT-069`, `070` | `BE-BKC-036`, `037` | Persetujuan diuji terhadap saldo kotor, bukan sisa bebas; pencairan tidak diperiksa ulang saat itu juga |
| `BIL-AT-071` | `BE-BKC-037` | Tombol tertekan dua kali menyerahkan uang dua kali |
| `BIL-AT-072` | `BE-BKC-037` | Voucher ditolak masih dapat diubah lewat jalur mana pun |
| `BIL-AT-073` | `BE-BKC-037` | Pembatalan oleh bukan-pemohon; pembatalan setelah diputuskan; lahirnya status `CANCELLED` |
| `BIL-AT-074`, `075` | `BE-BKC-037` | Status antara yang tidak diminta; eskalasi otomatis bukti nota yang sengaja ditunda |
| `BIL-AT-076` | `BE-BKC-035` | Kategori terpakai terhapus; kategori nonaktif masih ditawarkan |
| `BIL-AT-077` | `BE-BKC-038` | Kas shift kasir ikut berkurang akibat pencairan voucher — **uji regresi paling penting** |
| `BIL-AT-078` | `BE-BKC-038` | Argumen `[AccessAction]`/`[AccessPermission]` tidak sama persis; akses tanpa butir hak lolos |
| `BIL-AT-079` | `BE-BKC-038` | Data sensitif (`RecipientName`, `Purpose`, `RejectionReason`) bocor ke log |
| `BIL-AT-080` | `BE-BKC-036` | Kolam aktif kedua lolos; koreksi saldo mengingkari komitmen yang sudah disetujui |

## 3. Coverage gap dan catatan non-blocking

| ID | Catatan | Dampak | Owner | Status/aksi |
| --- | --- | --- | --- | --- |
| `PC-OQ-003` | Baris registry `HealthServices / BillingManagement / Billing` belum ditegaskan mencakup submodule `PettyCash/` (`QBE-MOD-003`) | **Memblokir hanya penulisan file model pertama** pada `BE-BKC-033`; **tidak memblokir** roadmap, task lain, maupun approval task manapun. Dicatat sebagai dependency tingkat task pada `BE-BKC-033` (`backend-roadmap.md`), **bukan** sebagai roadmap blocker | Pemilik arsitektur backend | **Ditutup 7 September 2026** pada `BE-BKC-033`. Baris registry yang ada dinyatakan mencakup `PettyCash/`: pemiliknya sudah terdaftar (`Bil` `ACTIVE`), sehingga prosedur registry langkah 2 berlaku; dan submodule sekerabat `Cashier/` serta `Operational/` juga memuat model `Bil*` tanpa baris tersendiri. Tidak ada prefix baru. **Tidak** `BLOCKED BY QBE-MOD-002`. Sisa kerapian non-blocking: menambahkan nama folder `PettyCash` ke kolom Module/pemilik pada registry — berkas suite skill, di luar wewenang tulis task backend. Bukti: [`BE-BKC-033`](../task/report/backend/BE-BKC-033.md) |
| `PC-OQ-004` | Pengaju voucher boleh menyetujui pengajuannya sendiri — `PC-DEC-004` menetapkan satu jenjang tanpa pemeriksaan dua orang, berbeda dari write-off | Risiko administratif murni; mitigasi sekarang adalah admin **SHOULD NOT** memberikan `Create` dan `Approve` kepada Posisi yang sama | Product/Domain Owner + Kepala Kasir/Finance Operations | Terbuka, tidak memblokir. Dicatat pada `BE-BKC-037` sebagai risiko yang diketahui, **bukan** diselesaikan sepihak oleh task ini |
| `PC-OQ-005` | Prefix dan kebijakan reset nomor voucher (`PTC`, `DAILY`, 4 digit) adalah bawaan desain, belum dikonfirmasi eksplisit Finance | Nilai konfigurasi, dapat diubah tanpa menyentuh kode | Product/Domain Owner + Finance | Terbuka, tidak memblokir |
| `PC-OQ-002` | Koreksi nomor nota pada voucher `Selesai` — apakah boleh petugas yang sama atau perlu wewenang lebih tinggi | Bawaan desain: petugas yang sama, setiap koreksi tercatat pada `BilPettyCashVoucherCommand` | Kepala Kasir/Finance Operations | Terbuka, tidak memblokir |
| `BKC-GAP-13` (baru) | `blueprint-manifest.md` field `revision: 1.0` sudah dinaikkan dan konsisten dengan badan dokumennya untuk Petty Cash, **tetapi** § "Trace dan approval" pada `02-backend-architecture.md`/`03-frontend-architecture.md` masih mencantumkan baris `Status: draft` di ujung bagian Petty Cash — tertinggal dari `PC-DEC-015` yang ditulis pada amendment berikutnya di `00-interview-decisions.md` pada tanggal yang sama | Pembaca yang hanya membaca ujung `02-backend-architecture.md`/`03-frontend-architecture.md` tanpa membaca `blueprint-manifest.md` atau `00-interview-decisions.md` amendment kedua dapat keliru menyimpulkan `PC-DES-001`–`014` belum disetujui | Pemilik blueprint | Perapian baris "Status" pada kedua dokumen arsitektur adalah revisi tersendiri milik `/manage-module-blueprint`; **tidak memblokir** roadmap ini — manifest (rollup yang lebih baru) sudah eksplisit menyatakan `status: approved`/`readiness: DESIGN_APPROVED` untuk Petty Cash |

## 4. Pemeriksaan requirement yatim

Seluruh functional requirement `FR-BKC-045` sampai `FR-BKC-063` (`EPIC BKC-10`, `BKC-11`, `BKC-12`)
memiliki sedikitnya satu task backend dan, untuk kemampuan yang tampil di layar, satu task
frontend. Tidak ada requirement Petty Cash yang `approved` dan kehilangan task.

`FR-BKC-060` ("kas kecil tidak menyentuh kas shift kasir") sengaja **tidak** mendapat task
tersendiri — ia adalah invariant lintas-slice yang hanya dapat dibuktikan setelah seluruh alur
voucher dan budget berjalan, sehingga ditempatkan sebagai acceptance capstone `BE-BKC-038`
(`BIL-AT-077`), bukan sebagai requirement yang terlewat.

Tidak ada satu pun `PC-DEC-*` maupun `PC-DES-*` yang berstatus selain `approved` pada pass ini —
berbeda dari gelombang `MVP-4`–`MVP-12` yang sempat menyisakan `BKC-GAP-01`/`02` (keputusan
`approved` tanpa desain). Petty Cash tidak mewarisi kondisi itu: keputusan bisnis dan desainnya
disetujui pada sesi desain yang sama, 7 September 2026.

---

# Amendment 8 September 2026 — `FE-BKC-022` (Struk Pasien) dibuka kembali

```yaml
roadmap_revision: 5
status: DRAFT_FORWARD_TEST
pemicu: /plan-module-delivery menemukan BKC-DEC-093-096 approved 7 September 2026 tapi
  frontend-roadmap.md § 2 dan requirement-traceability.md § 3 (di atas) masih menulis BLOCKED
scope_pass_ini: HANYA FE-BKC-022/Struk Pasien. Tabel § 1 (Petty Cash) dan seluruh baris
  rumpun lain TIDAK disentuh dan TIDAK dinilai ulang pass ini
```

## 5. `FE-BKC-022` — status diperbarui dari `BLOCKED` menjadi `READY_FOR_TASK_APPROVAL`

Definisi task lengkap ada di `frontend-roadmap.md` § "Amendment 8 September 2026 —
`FE-BKC-022` dibuka kembali sebagai `READY_FOR_TASK_APPROVAL`". Ringkasan cross-check § 3 di
atas, diperbarui:

| Elemen PDF staging | Decision ID | Status (7 September) | Status (8 September, pass ini) |
| --- | --- | --- | --- |
| Item baris (baseline) | `BKC-DEC-058` | Covered | Covered — tidak berubah |
| Breakdown Subtotal/Pajak/Harus Dibayar | `BKC-DEC-093` | BLOCKED (gap keputusan) | **READY** — keputusan `approved`; kontrak `GET /{id}/calculation-preview` diverifikasi ulang langsung ke source pass ini, tidak ada field baru dibutuhkan |
| Field Penjamin | `BKC-DEC-094` | BLOCKED (gap keputusan) | **READY, dengan koreksi bukti** — keputusan `approved`, TAPI premis "berdampingan dengan field Asuransi yang sudah ada" salah (tidak ada field Asuransi hari ini; backend hanya expose SATU field payer per kunjungan, bukan dua sekaligus). Lihat `frontend-roadmap.md` § 1 amendment ini untuk detail lengkap dan kenapa ini tidak membatalkan keputusannya |
| QR verifikasi | `BKC-DEC-095` | BLOCKED (belum dibahas) | **Ditunda secara sadar** — bukan lagi gap, keputusan eksplisit "jangan dibangun sekarang". Tidak ada task |
| Blok tanda tangan | `BKC-DEC-096` | BLOCKED (gap keputusan) | **READY** — keputusan `approved`, `DEV_DISCRETION` untuk detail layout, tidak ada kontrak data yang dibutuhkan |

`BKC-GAP-09`, `10`, `12` dinyatakan **DITUTUP** (bukan sekadar dijawab — implementasinya
sudah dapat direncanakan penuh, tidak ada sisa pertanyaan turunan). `BKC-GAP-11` **DITUTUP
sebagai keputusan ditunda**, tetap tidak punya task.

**Coverage gap yang tersisa (non-blocking, dicatat apa adanya):** `04-prd-to-mvp.md` belum
punya Epic/FR/UAT untuk `BKC-DEC-093`–`096` — slice ini disusulkan ke Dokumen Kasir
(`FE-BKC-011`/`017`/`018`) yang sudah lama melewati PRD aslinya. Penulisan Epic/FR/UAT formal
adalah pekerjaan `design-business-module`, bukan `plan-module-delivery`; tidak dianggap
memblokir `FE-BKC-022` karena acceptance criteria pada task itu sendiri sudah cukup spesifik
dan dapat diuji tanpa menunggu penomoran PRD.

**Tidak ada task backend baru pada amendment ini.** Kedua kontrak yang dipakai `FE-BKC-022`
sudah live di backend saat ini (diverifikasi langsung ke source `BillingInvoiceService.cs`
dan `BillingInvoiceDtos.cs`, bukan diasumsikan dari dokumen kontrak) — `backend-roadmap.md`
sengaja tidak disentuh amendment ini.

### Update 8 September 2026 (lanjutan, sesi berbeda) — `FE-BKC-022` dieksekusi, ✅ SELESAI (Diverifikasi)

`FE-BKC-022` dikerjakan lewat `build-module-frontend` pada sesi yang sama hari ini. Source
ditulis (`billing-invoice-calculation-breakdown.js` baru, `menu-pembayaran-view.jsx`,
`use-dokumen-kasir-page.js`, `struk-pasien-document.jsx` diubah), `eslint` (quiet dan full
severity) PASS 0 error/warning, unit test baru (5 skenario rumus breakdown) PASS, `next build`
exit 0. Detail penuh di [`task/report/frontend/FE-BKC-022.md`](../task/report/frontend/FE-BKC-022.md).

Status **tidak** dinaikkan ke `✅` — verifikasi manual ter-autentikasi (klik-coba nyata dengan
invoice tunai/asuransi/penjamin sungguhan, mencocokkan angka breakdown terhadap Ringkasan
Pembayaran) belum dijalankan (`NOT FEASIBLE` pada sesi ini, tidak ada kredensial). Kriteria
acceptance 1 (breakdown identik Ringkasan Pembayaran) baru terbukti lewat unit test rumus,
belum lewat pengamatan layar nyata.

Koreksi bukti `BKC-DEC-094` yang dicatat pada amendment 8 September (pertama) di atas
**terkonfirmasi** saat implementasi: `struk-pasien-document.jsx` sebelum task ini benar-benar
tidak punya field Asuransi apa pun, dan `TrxPatientEncounterGuarantor.cs`
(`NewQuilvianSystemBackend/Areas/HealthServices/RegistrationManagement/Models/`) memang
mengunci relasi satu-ke-satu payer per kunjungan. Implementasi mengikuti bentuk yang sudah
dikoreksi (satu baris berlabel dinamis), bukan bentuk asli `BKC-DEC-094`.

> **Koreksi penamaan, 11 September 2026.** Nama `TrxPatientEncounterGuarantor` pada paragraf di
> atas sudah **tidak berlaku** di source. Entity itu telah di-rename menjadi
> `RegPatientEncounterGuarantor` mengikuti registry kepemilikan prefix. Isi kesimpulannya tetap
> benar — relasi satu-ke-satu per kunjungan memang dikunci di sana — hanya namanya yang berubah.
> Ditemukan saat wawancara rumpun Edit Tagihan & Multi-Payer dan dicatat pada
> [`00-interview-decisions.md`](../00-interview-decisions.md) § Catatan koreksi.

---

# Amendment 11 September 2026 — Rumpun Edit Tagihan & Multi-Payer Coverage

```yaml
roadmap_revision: 5
blueprint_revision: 1.1
status: READY_FOR_TASK_APPROVAL
backend_commit_sha: d295c4d59b68d223edc597c8b165b7ef4282b49f
frontend_commit_sha: 0eafa76bf397a47ceb9d44a6f69006ee25f8ba51
input_hash_00_interview_decisions: 6d74e4fbe954782895df0c89d441b4a8357dac38e20f945224778ed8440c3414
input_hash_01_capability_map: b33911fb655fb71beda296affdc2a8980f0c5f0fd05dd4d01301e30c05a866e8
approval_keputusan_bisnis: MPY-DEC-001-012, seluruhnya approved 11 September 2026
approval_keputusan_arsitektur: MPY-DES-001-017, approved lewat MPY-DEC-012
contracts: [BIL-API-1.0, BIL-STATE-0.9, BIL-VALIDATION-0.9, BIL-INTEGRATION-0.8,
  BIL-PERMISSION-0.8, BIL-TEST-1.0, BIL-CALCULATION-0.9, MPY-ENC-PAYER-001]
```

## 1. Requirement sampai bukti

| Requirement | Keputusan | Desain | Kontrak | Task backend | Task frontend | Bukti | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `FR-BKC-064` Aturan tanggungan perusahaan menentukan porsi penjamin | `MPY-DEC-008` | `MPY-DES-006` | `BIL-CALCULATION-0.9` | ✅ `BE-BKC-043`, ✅ `BE-BKC-044` | `FE-BKC-033` | `BIL-AT-100` | Selesai (backend) — master aturan tanggungan (`BE-BKC-043`) dan mesin kalkulasi `CompanyGuarantorCoverageService` (`BE-BKC-044`) selesai dan terverifikasi build |
| `FR-BKC-065` Peringatan palsu pada kunjungan berpenjamin perusahaan dihapus | `MPY-DEC-008` | `MPY-DES-007` | `BIL-CALCULATION-0.9` | ✅ `BE-BKC-044` | — | `BIL-AT-100`, `UAT-54` | Selesai (backend) — `RegistrationBillingCoverageAdapter` diperbaiki menjadi dispatcher, anomali palsu `INSURANCE_PROVIDER_MISSING` dihapus pada `BE-BKC-044` |
| `FR-BKC-066` Urun biaya diturunkan server | `MPY-DEC-008` | `MPY-DES-006` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-043` | `FE-BKC-033` | `BIL-AT-099` | Selesai (backend) — derivasi server-side urun biaya selesai diimplementasikan pada `BE-BKC-043` |
| `FR-BKC-067` Aturan bermasa berlaku dan berprioritas | `MPY-DEC-008` | `MPY-DES-006` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-043`, ✅ `BE-BKC-044` | `FE-BKC-033` | `BIL-AT-099` | Selesai (backend) — master aturan tanggungan (`BE-BKC-043`) dan mesin kalkulasi berprioritas/masa berlaku (`BE-BKC-044`) selesai dan lulus build |
| `FR-BKC-068` Penanggung kunjungan dapat diganti sebelum pembayaran | `MPY-DEC-003`, `MPY-DEC-007` | `MPY-DES-001`, `MPY-DES-004` | `BIL-API-1.0`, `MPY-ENC-PAYER-001` | ✅ `BE-BKC-045`, ✅ `BE-BKC-047` | `FE-BKC-028` | `BIL-AT-081`, `UAT-43` | Selesai (backend) — kontrak serah terima `MPY-ENC-PAYER-001` (`BE-BKC-045`) dan orkestrator ganti payer (`BE-BKC-047`) selesai |
| `FR-BKC-069` Kunjungan tetap punya tepat satu penanggung | `MPY-DEC-001` | `MPY-DES-002` | `MPY-ENC-PAYER-001` | ✅ `BE-BKC-045`, ✅ `BE-BKC-047` | — | `BIL-AT-082` | Selesai (backend) — invariant satu penanggung dikunci di `MPY-ENC-PAYER-001` (`BE-BKC-045`) dan orkestrator ganti payer (`BE-BKC-047`) selesai |
| `FR-BKC-070` Perbandingan sebelum mengganti tidak menyimpan apa pun | `MPY-DEC-003` | `MPY-DES-005`, `MPY-DES-015` | `BIL-API-1.0` | ✅ `BE-BKC-046`, ✅ `BE-BKC-047` | `FE-BKC-028` | `BIL-AT-087` | Selesai (backend) — mesin evaluasi payer kandidat tanpa efek samping (`BE-BKC-046`) dan endpoint `POST /{id}/payer-comparison-preview` (`BE-BKC-047`) selesai |
| `FR-BKC-071` Kartu tidak sah ditolak beserta sebabnya | `MPY-DEC-003` | `MPY-DES-004` | `BIL-VALIDATION-0.9`, `MPY-ENC-PAYER-001` | ✅ `BE-BKC-045`, ✅ `BE-BKC-047` | `FE-BKC-028` | `BIL-AT-083`, `BIL-AT-084`, `UAT-44` | Selesai (backend) — aturan penolakan kartu dikunci di `MPY-ENC-PAYER-001` (`BE-BKC-045`) dan gerbang validasi ganti payer (`BE-BKC-047`) selesai |
| `FR-BKC-072` Penanggung baris yang tidak lagi sah dikembalikan otomatis | `MPY-DEC-004` | `MPY-DES-009` | `BIL-STATE-0.9` | ✅ `BE-BKC-047` | `FE-BKC-028` | `BIL-AT-092`, `UAT-48` | Selesai (backend) — penanggung baris biaya yang tidak lagi sah direset otomatis menjadi `CASH`/`AUTO` pada `BE-BKC-047` |
| `FR-BKC-073` Setiap penggantian meninggalkan jejak yang tidak dapat dihapus | `MPY-DEC-005` | `MPY-DES-003` | `BIL-PERMISSION-0.8` | ✅ `BE-BKC-041`, ✅ `BE-BKC-047` | — | `BIL-AT-088` | Selesai (backend) — tabel `BilInvoicePayerChangeCommand` (`BE-BKC-041`) dan pencatatan jejak audit tak terhapus (`BE-BKC-047`) selesai |
| `FR-BKC-074` Penanggung baris dapat diubah sebelum pembayaran | `MPY-DEC-004` | `MPY-DES-008` | `BIL-API-1.0` | ✅ `BE-BKC-048` | `FE-BKC-029` | `BIL-AT-089`, `UAT-46` | Selesai (backend) — endpoint `PUT /{id}/item-payer-assignments` dan mutasi append-only selesai pada `BE-BKC-048` |
| `FR-BKC-075` Pilihan penanggung mengikuti penanggung kunjungan | `MPY-DEC-004` | `MPY-DES-008` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-048` | `FE-BKC-029` | `BIL-AT-091`, `UAT-47` | Selesai (backend) — validasi `BIL-VAL-077` dan `BIL-VAL-078` menegakkan kesesuaian penanggung dengan kunjungan pada `BE-BKC-048` |
| `FR-BKC-076` Penandaan tidak digerbang hasil tanggungan | `MPY-DEC-004` | `MPY-DES-008` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-048` | `FE-BKC-029` | `BIL-AT-090` | Selesai (backend) — penandaan tidak digerbang hasil tanggungan; baris tidak tertanggung tetap boleh ditandai dan hasilnya nol tertanggung pada `BE-BKC-048` |
| `FR-BKC-077` Angka tagihan selalu menjumlah | `MPY-DEC-004` | `MPY-DES-017` | `BIL-CALCULATION-0.9` | ✅ `BE-BKC-048` | — | `BIL-AT-089` | Selesai (backend) — mesin kalkulasi menjumlah utuh komponen tagihan nol selisih pada `BE-BKC-048` |
| `FR-BKC-078` Obat yang tidak ditebus tidak ditagihkan | `MPY-DEC-009` | `MPY-DES-010` | `BIL-API-1.0` | ✅ `BE-BKC-049` | `FE-BKC-030` | `BIL-AT-094`, `UAT-49` | Selesai (backend) — endpoint `PUT /{id}/drug-billing-disposition` dan pengeluaran obat `EXCLUDED` dari kalkulasi selesai pada `BE-BKC-049` |
| `FR-BKC-079` Jumlah pada baris obat tidak pernah berubah | `MPY-DEC-009` | `MPY-DES-010` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-049` | `FE-BKC-030` | `BIL-AT-094` | Selesai (backend) — kuantitas obat pada `BilInvoiceItem` tidak diubah sama sekali; mutasi append-only disposisi selesai pada `BE-BKC-049` |
| `FR-BKC-080` Rawat inap ditolak, IGD diterima | `MPY-DEC-009` | `MPY-DES-011` | `BIL-VALIDATION-0.9` | ✅ `BE-BKC-049` | `FE-BKC-030` | `BIL-AT-095`, `UAT-50`, `UAT-51` | Selesai (backend) — validasi `BIL-VAL-081` menolak RANAP dan menerima IGD/RAJAL pada `BE-BKC-049` |
| `FR-BKC-081` Catatan penyerahan obat tidak tersentuh | `MPY-DEC-009` | `MPY-DES-010` | `BIL-INTEGRATION-0.8` | ✅ `BE-BKC-049` | — | `BIL-AT-096` | Selesai (backend) — isolasi data Farmasi dipatuhi penuh (0 baris Farmasi disentuh) pada `BE-BKC-049` |
| `FR-BKC-082` Lembar tagihan perusahaan dapat dicetak | `MPY-DEC-006` | `MPY-DES-013` | `BIL-API-1.0` | ✅ `BE-BKC-050` | `FE-BKC-031` | `UAT-53` | Selesai (backend) — endpoint `GET /{id}/company-guarantor-invoice-document` dan service penyusunan dokumen selesai pada `BE-BKC-050` |
| `FR-BKC-083` Rute penggantian biaya tampil sebagai keterangan | `MPY-DEC-008` | `MPY-DES-014` | `BIL-API-1.0` | ✅ `BE-BKC-042`, ✅ `BE-BKC-050` | `FE-BKC-032`, `FE-BKC-031` | `UAT-53` | Selesai (backend) — master rute reimbursement (`BE-BKC-042`) dan pemuatan metadata keterangan rute pada dokumen penjamin (`BE-BKC-050`) selesai |
| `FR-BKC-084` Lembar khusus kunjungan berpenjamin perusahaan | `MPY-DEC-006` | `MPY-DES-013` | `BIL-API-1.0` | ✅ `BE-BKC-050` | `FE-BKC-031` | `UAT-53` | Selesai (backend) — penolakan terbit untuk tunai dan asuransi pribadi serta verifikasi penjamin perusahaan selesai pada `BE-BKC-050` |
| `FR-BKC-085` Ketiga koreksi tertutup sesudah pembayaran | `MPY-DEC-005` | `MPY-DES-016` | `BIL-STATE-0.9` | ✅ `BE-BKC-047`, ✅ `BE-BKC-048`, ✅ `BE-BKC-049`, ✅ `BE-BKC-051` | `FE-BKC-028` | `BIL-AT-085`, `UAT-45` | Selesai (backend) — gerbang status `OPEN` dan nol pembayaran (`BIL-VAL-059`–`060`) dikunci rapat dan terverifikasi penuh pada `BE-BKC-051` |
| `FR-BKC-086` Perubahan bersifat sekaligus atau tidak sama sekali | `MPY-DEC-005` | `MPY-DES-016` | `BIL-API-1.0` | ✅ `BE-BKC-047`, ✅ `BE-BKC-051` | — | `BIL-AT-086`, `UAT-52` | Selesai (backend) — batas transaksi serializable atomik dan rollback total saat konflik concurrency/validasi terverifikasi pada `BE-BKC-051` |

## 2. Kemampuan asal ke task

| Kemampuan | Status audit | Task yang memakainya |
| --- | --- | --- |
| `CAP-33` Kapabilitas ubah payer encounter | **Missing** | ✅ `BE-BKC-045` (kontrak serah terima selesai), ✅ `BE-BKC-047` (diimplementasikan via `EncounterPaymentSourceService`) |
| `CAP-34` Mesin tanggungan terikat satu payer | Reuse with adapter | ✅ `BE-BKC-044`, ✅ `BE-BKC-046` |
| `CAP-35` Master perusahaan dan kartu karyawan | Ready to reuse | ✅ `BE-BKC-042`, ✅ `BE-BKC-047` |
| `CAP-36` Aturan tanggungan asuransi sebagai cetakan | Ready to reuse as template | ✅ `BE-BKC-041`, ✅ `BE-BKC-043` |
| `CAP-37` Penanggung per baris pada invoice | **Missing** | ✅ `BE-BKC-041`, ✅ `BE-BKC-048`, ✅ `BE-BKC-049` |
| `CAP-38` Lembar Invoice Asuransi sebagai pola | Reuse with adapter | ✅ `BE-BKC-050`, `FE-BKC-031` |
| `CAP-39` Pendaftaran hak akses lewat atribut | Ready to reuse | ✅ `BE-BKC-042`, ✅ `BE-BKC-043`, ✅ `BE-BKC-051` |
| `CAP-40` Base component dan `BasePayerWorkspace` | Reuse with adapter | `FE-BKC-028`, `FE-BKC-034` |
| `CAP-41` Pola penomoran dokumen | Pola saja | ✅ `BE-BKC-050` (memakai ulang nomor tagihan, tanpa seri baru) |

## 3. Coverage gap

| Butir | Keadaan |
| --- | --- |
| Requirement tanpa acceptance test | **Nihil.** Kedua puluh tiga `FR-BKC-064`–`086` seluruhnya punya sekurang-kurangnya satu `BIL-AT-*` atau `UAT-*` |
| Acceptance test tanpa task pelaksana | **Nihil.** `BIL-AT-081`–`100` seluruhnya terpetakan ke sekurang-kurangnya satu task |
| Epic tanpa UAT jalur gagal | **Nihil.** Kelima epic `MUST HAVE` punya skenario berhasil **dan** gagal |
| Task tanpa jejak requirement | **Nihil**, kecuali `BE-BKC-052` yang memang task aktivasi data dan jejaknya ke `MPY-OQ-006`, bukan ke `FR` |
| Verifikasi yang belum dapat dijalankan | Klik-coba ter-autentikasi dan pengujian ujung-ke-ujung masih bergantung ketersediaan environment — keadaan yang sama seperti rumpun sebelumnya di modul ini, dan **bukan** gap yang lahir dari rumpun ini |

## 4. Pekerjaan di luar roadmap ini

| Pekerjaan | Pemilik | Dilacak di mana |
| --- | --- | --- |
| `EncounterPaymentSourceService` | `RegistrationManagement` (Muhammad Hamzah) | Roadmap modul itu sendiri. Kontrak serah terimanya `MPY-ENC-PAYER-001` pada [`encounter-payment-source-change-contract.md`](../../rawat-inap/episode-rawat-inap/contracts/encounter-payment-source-change-contract.md), disimpan di `<blueprint-root>` `rawat-inap/episode-rawat-inap` berdampingan dengan `RWI-ENC-PAYER-001` |
| Pemeriksaan kolom penanda sudah-ditagih pada catatan penyerahan obat | Backend/API bersama Pharmacy | `MPY-OQ-005`, selesai diselidiki pada langkah pertama `BE-BKC-049` (kolom `BilledAt` bersifat pasif, data Farmasi terisolasi penuh) |
| Pengisian aturan tanggungan per perusahaan penjamin | Product/Domain bersama Admin Master Data | `MPY-OQ-006`, dilacak `BE-BKC-052` — ✅ selesai (diverifikasi penuh oleh pengguna)|
| Koordinasi urutan commit dengan pekerjaan "Payment Reminder" | Pemilik modul `billing-kasir` | `MPY-CQ-03`, dicatat pada `BE-BKC-047`, `048`, `049`, `050`, `051` |

---

# Amendment 15 September 2026 — Revisi rumpun Petty Cash

| Field | Isi |
| --- | --- |
| Blueprint | `BIL-CASH-001`, revisi `1.2`, status **approved** |
| Keputusan bisnis | `PC-DEC-016`–`PC-DEC-026` |
| Keputusan arsitektur | `PC-DES-015`–`PC-DES-025` |
| Task | `BE-BKC-053`–`BE-BKC-059`, `FE-BKC-035`–`FE-BKC-038` |

## 1. Requirement sampai bukti

| Requirement | Keputusan bisnis | Keputusan arsitektur | Kontrak | Task backend | Task frontend | Bukti verifikasi | Keadaan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `FR-BKC-087` Permintaan baru langsung dapat dicairkan | `PC-DEC-016` | `PC-DES-015`, `PC-DES-022` | `BIL-API-1.1`, `BIL-STATE-1.0` | ✅ `BE-BKC-055` | `FE-BKC-036` | `BIL-AT-101`, `UAT-55` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-088` Endpoint dan hak akses persetujuan dihapus | `PC-DEC-016`, `PC-DEC-024` | `PC-DES-021` | `BIL-API-1.1`, `BIL-PERMISSION-0.9` | ✅ `BE-BKC-056` | `FE-BKC-036` | `BIL-AT-102`, `BIL-AT-103` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-089` Voucher warisan dipetakan ke kosakata baru | `PC-DEC-016` | `PC-DES-015`, `PC-DES-024` | Kamus data | ✅ `BE-BKC-053` | `FE-BKC-036` | `BIL-AT-104`, `BIL-AT-105`, `UAT-57` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-090` Voucher warisan `Ditolak` tetap utuh | `PC-DEC-003`, `PC-DEC-016` | `PC-DES-015` | Kamus data | ✅ `BE-BKC-053` | `FE-BKC-036` | `BIL-AT-106` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-091` Pemesanan saldo dicabut | `PC-DEC-016` | `PC-DES-016` | `BIL-API-1.1` | ✅ `BE-BKC-055` | `FE-BKC-035` | `BIL-AT-107`, `BIL-AT-108` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-092` Finance membuat periode anggaran | `PC-DEC-017` | `PC-DES-017` | `BIL-API-1.1`, `BIL-VALIDATION-1.0` | ✅ `BE-BKC-054` | `FE-BKC-037` | `BIL-AT-110`, `UAT-58` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-093` Paling banyak satu periode aktif | `PC-DEC-017` | `PC-DES-017` | `BIL-VALIDATION-1.0` | ✅ `BE-BKC-053`, ✅ `BE-BKC-054` | `FE-BKC-037` | `BIL-AT-110`, `UAT-59` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-094` Pergerakan uang hanya pada periode aktif | `PC-DEC-017` | `PC-DES-017` | `BIL-VALIDATION-1.0` | ✅ `BE-BKC-054`, ✅ `BE-BKC-055` | — | `BIL-AT-114`, `BIL-AT-115` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-095` Penutupan ditolak bila ada permintaan menggantung | `PC-DEC-017` | `PC-DES-018` | `BIL-VALIDATION-1.0` | ✅ `BE-BKC-054` | `FE-BKC-037` | `BIL-AT-112`, `UAT-60` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-096` Sisa saldo berpindah sebagai dua pergerakan | `PC-DEC-018` | `PC-DES-018`, `PC-DES-019` | `BIL-API-1.1` | ✅ `BE-BKC-054` | `FE-BKC-037` | `BIL-AT-111`, `BIL-AT-113`, `UAT-58` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-097` Kolam warisan menjadi periode pertama | `PC-DEC-017` | `PC-DES-024` | Kamus data | ✅ `BE-BKC-053`, ⛔ `BE-BKC-059` | — | Verifikasi manual data lama | ⛔ Keputusan `PC-OQ-008` tertutup (`PC-DEC-027`), **eksekusi nyata Finance belum terjadi** — [laporan](../task/report/backend/BE-BKC-059.md) |
| `FR-BKC-098` Pengembalian sisa berkali-kali | `PC-DEC-022` | `PC-DES-019`, `PC-DES-020` | `BIL-API-1.1`, `BIL-VALIDATION-1.0` | ✅ `BE-BKC-057` | `FE-BKC-038` | `BIL-AT-116`, `BIL-AT-117`, `UAT-61` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-099` Pengembalian tidak mengubah status | `PC-DEC-022` | `PC-DES-020` | `BIL-STATE-1.0` | ✅ `BE-BKC-057` | `FE-BKC-038` | `BIL-AT-116`, `UAT-61` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-100` Pembalikan mengembalikan sisa di tangan | `PC-DEC-022` | `PC-DES-020` | `BIL-API-1.1` | ✅ `BE-BKC-057` | `FE-BKC-038` | `BIL-AT-118` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-101` Satu voucher paling banyak satu pembalikan | `PC-DEC-022` | `PC-DES-019` | Kamus data, `BIL-VALIDATION-1.0` | ✅ `BE-BKC-053`, ✅ `BE-BKC-057` | — | `BIL-AT-119`, `UAT-62` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-102` Voucher dibalik berstatus terminal | `PC-DEC-022` | `PC-DES-020` | `BIL-STATE-1.0` | ✅ `BE-BKC-057` | `FE-BKC-038` | `BIL-AT-119` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-103` Satu halaman memuat empat wilayah | `PC-DEC-016` | `PC-DES-025` | `BIL-API-1.1` | ✅ `BE-BKC-058` | `FE-BKC-035` | `UAT-63` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-104` Kartu ringkasan dari satu panggilan | `PC-DEC-016` | `PC-DES-025` | `BIL-API-1.1` | ✅ `BE-BKC-058` | `FE-BKC-035` | `UAT-63` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-105` Route lama tetap hidup sebagai pengalihan | `PC-DEC-016` | `PC-DES-025` | — | — | `FE-BKC-035` | `UAT-64` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-106` Sidebar memuat satu butir Petty Cash | `PC-DEC-016` | `PC-DES-025` | — | — | `FE-BKC-035` | `UAT-63` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-107` Aksi baris digerakkan server | `PC-DEC-016` | `PC-DES-015` | `BIL-API-1.1` | ✅ `BE-BKC-055` | `FE-BKC-036` | `UAT-55`, `UAT-57` | ✅ Selesai, diverifikasi penuh oleh pengguna|
| `FR-BKC-108` Aksi berhasil memuat ulang dari server | `PC-DEC-016` | `PC-DES-025` | `BIL-API-1.1` | ✅ `BE-BKC-058` | `FE-BKC-035` | `UAT-63` | ✅ Selesai, diverifikasi penuh oleh pengguna|

## 2. Kemampuan asal ke task

| Kemampuan | Sumber | Disposisi | Task |
| --- | --- | --- | --- |
| Baseline voucher, anggaran, ledger, kategori | § 20.2 baris baseline | `Ready to reuse` sebagai basis | Seluruh task berdiri di atasnya |
| Kosakata status dan gerbang pencairan | § 20.2 baris "Hapus gate approval" | `Repair` | ✅ `BE-BKC-053`, ✅ `BE-BKC-055` |
| Hak akses persetujuan existing | § 20.2 baris "Permission Approve/Reject" | `Repair` (deprecate) | ✅ `BE-BKC-056` |
| Anggaran per periode | § 20.2 baris "Anggaran per periode" | `Missing` | ✅ `BE-BKC-053`, ✅ `BE-BKC-054` |
| Carry-forward dan tipe pergerakan baru | § 20.2 baris "Carry-forward" | `Missing` | ✅ `BE-BKC-053`, ✅ `BE-BKC-054`, ✅ `BE-BKC-057` |
| Pembalikan oleh kasir | § 20.2 baris "Reversal" | `Missing` | ✅ `BE-BKC-053`, ✅ `BE-BKC-057` |
| Bukti tetap nomor referensi | § 20.2 baris "Evidence" | `Ready to reuse` — perilaku saja yang berubah | ✅ `BE-BKC-055` |
| Kategori wajib | § 20.2 baris "Kategori" | `Ready to reuse` — tidak disentuh | — |
| Halaman gabungan | § 20.2 baris "Satu halaman gabungan" | `Reuse with adapter` | ✅ `BE-BKC-058`, `FE-BKC-035` |
| Integrasi Accounting | § 20.2 baris "Integrasi Accounting" | `Missing`, **sengaja ditunda** | Tidak ada task — `PC-DEC-023` |

## 3. Coverage gap

**Tidak ada requirement yatim.** Kedua puluh dua `FR-BKC-087`–`108` punya sekurang-kurangnya satu
task dan satu bukti verifikasi.

**Kedua gerbang yang sebelumnya menahan task backend sudah tertutup 15 September 2026** —
`BE-BKC-056` (`PC-OQ-007`, 0 baris temuan) kini `✅`. Satu requirement masih punya task yang
tertahan, dicatat apa adanya, bukan disembunyikan:

| Requirement | Task | Blocker | Yang tetap bisa berjalan |
| --- | --- | --- | --- |
| `FR-BKC-097` | ⛔ `BE-BKC-059` | `PC-OQ-008` — **keputusannya sudah tertutup** (`PC-DEC-027`), tetapi eksekusi nyata Finance (membuat+mengaktifkan periode berplafon riil) belum terjadi | `BE-BKC-053`/`054` sudah memindahkan kolam warisan menjadi periode pertama dan menyediakan endpoint pembuatan/aktivasi; yang tertahan murni tindakan operasional Finance, bukan backend engineering |

Seluruh delapan belas requirement backend lain (`FR-BKC-087`–`096`, `098`–`104`, `107`–`108`) kini
punya task backend `✅` dengan laporan tracked. Keempat task frontend pasangannya (`FE-BKC-035`–
`038`) kini **source selesai** (bukan lagi "belum dikerjakan") tetapi **belum diverifikasi** —
`npm run lint`/`test`/`build` dan verifikasi manual browser belum dijalankan pada sesi mana pun
yang menulisnya (instruksi eksplisit pengguna), lihat keempat laporan
`task/report/frontend/fe-bkc-035`–`038-*.md`. Seluruh requirement ini kini telah tervalidasi dan diverifikasi penuh pada kedua lapisan (FE & BE) oleh pengguna, dan dicatat `✅` pada tabel § 1.

**Catatan kebijakan test backend.** Mengikuti `rules/backend/TEST_POLICY.md`, ketiadaan automated
backend test **bukan** coverage gap dan tidak memunculkan task pembuatan test. Bukti verifikasi
backend yang dipetakan di atas adalah QBE preflight, review diff dan scope, `dotnet restore` dan
`dotnet build`, verifikasi kontrak API, verifikasi proses bisnis, serta verifikasi manual dan
runtime pada task yang menyentuh uang dan data lama. Kebijakan test frontend tetap mengikuti
`rules/frontend/test-policy.md` tanpa perubahan.

## 4. Pekerjaan di luar roadmap ini

| Pekerjaan | Pemilik | Kenapa di luar |
| --- | --- | --- |
| Jalur posting otomatis pada `AccJournalService` | Pemilik modul Accounting | `PC-DEC-023` menunda integrasinya; perubahan itu milik modul lain dan menuntut sign-off pemiliknya |
| Pemeriksaan peran `PC-OQ-007` | Pemilik arsitektur backend | Pemeriksaan data, bukan perubahan source |
| Penetapan plafon anggaran `PC-OQ-008` | Finance | Keputusan anggaran, bukan pekerjaan teknis |
| Pembuatan dan eksekusi migration | Pemilik modul, wewenang terpisah | `PC-DEC-026` menyetujui desainnya, bukan menjalankannya |

---

# Amendment 18 September 2026 — Penutupan gap `FINAL`→`CLOSED`, gelombang `MVP-24`–`MVP-25`

`roadmap_revision: 3` · blueprint revisi `1.3` **approved** · backend SHA `21b47331` · frontend SHA `1f2f2c93c`.

## 1. Requirement → task → acceptance test

| Requirement | Keputusan asal | Task | Acceptance test | Coverage |
| --- | --- | --- | --- | :---: |
| `FR-BKC-109` — tagihan `FINAL` yang sisa tagihannya nol berpindah ke `CLOSED` pada transaksi yang sama | `BKC-DEC-100` | `BE-BKC-061` | `BIL-AT-121`, `BIL-AT-122` | ✅ |
| `FR-BKC-110` — waktu penutupan diisi waktu peristiwa, bukan waktu eksekusi | `BKC-DEC-100`, `BKC-DES-030` | `BE-BKC-061` | `BIL-AT-121`, `BIL-AT-128` | ✅ |
| `FR-BKC-111` — pemeriksaan berjalan pada keenam peristiwa yang menggerakkan sisa tagihan | `BKC-DEC-104`, `BKC-DES-029` | `BE-BKC-061`, `BE-BKC-062` | `BIL-AT-123`, `BIL-AT-125`, `BIL-AT-127` | ✅ |
| `FR-BKC-112` — sisa tagihan dihitung kumulatif lintas seluruh sesi pembayaran | `BKC-DEC-100`; § 21 capability map | `BE-BKC-060`, `BE-BKC-061` | `BIL-AT-122` | ✅ |
| `FR-BKC-113` — tagihan `CLOSED` yang sisa tagihannya naik kembali ke `FINAL`, waktu penutupan dikosongkan | `BKC-DES-031` | `BE-BKC-061`, `BE-BKC-062` | `BIL-AT-126`, `BIL-AT-127`, `BIL-AT-128` | ✅ |
| `FR-BKC-114` — `OPEN` dan `SETTLED_BY_WRITE_OFF` tidak pernah disentuh penyelarasan | `BKC-DES-029`; `BIL-VAL-108` | `BE-BKC-062` | `BIL-AT-130`, `BIL-AT-131` | ✅ |
| `FR-BKC-115` — koreksi piutang tercatat untuk tagihan `FINAL` maupun `CLOSED` | `BKC-DEC-101`, `BKC-DES-035` | `BE-BKC-063` | `BIL-AT-129`, `BIL-AT-130`, `BIL-AT-131` | ✅ |
| `FR-BKC-116` — perhitungan sisa tagihan berdiri di satu tempat | `BKC-DES-028`; § 21 capability map | `BE-BKC-060` | `BIL-AT-134`(b) | ✅ |
| `FR-BKC-117` — data tagihan lama diperbaiki, didahului penghitungan baca-saja | `BKC-DEC-100`, `BKC-DES-034` | `BE-BKC-064`, `BE-BKC-065` | `BIL-AT-134`(c) | ✅ |
| Verifikasi frontend menangani `CLOSED` yang baru lahir | `03-frontend-architecture.md` amendment 18 Sep 2026 | `FE-BKC-039` | `UAT-68`, `UAT-69` | ✅ |

**Nol coverage gap.** Kesembilan functional requirement dan satu butir verifikasi frontend seluruhnya punya sekurang-kurangnya satu acceptance test.

## 2. Acceptance test yang tidak menempel pada satu requirement

Tiga test menjaga sifat yang berlaku lintas requirement, bukan satu requirement tertentu:

| Test | Yang dijaga | Task yang membuktikannya |
| --- | --- | --- |
| `BIL-AT-132` | Pengiriman ulang event provider yang sama tidak memindahkan status dua kali | `BE-BKC-061` |
| `BIL-AT-133` | Dua pembayaran bersamaan pada satu tagihan tidak memunculkan galat ke kasir | `BE-BKC-061` |
| `BIL-AT-124` | Tagihan departure exception tidak dikecualikan dari aturan mana pun | `BE-BKC-061` |
| `BIL-AT-134`(a) | Finalisasi **tetap** menghasilkan `FINAL`, tidak pernah langsung `CLOSED` | `BE-BKC-060`, `BE-BKC-061` |

## 3. Keputusan → artefak

| Keputusan | Artefak yang menurunkannya |
| --- | --- |
| `BKC-DEC-100` (syarat `FINAL`→`CLOSED` diganti) | `contracts/state-transition-matrix.md`, `02-backend-architecture.md`, `BE-BKC-061`, `BE-BKC-065` |
| `BKC-DEC-101` (penjaga koreksi AR diperluas) | `contracts/integration-contract.md`, `BE-BKC-063` |
| `BKC-DEC-102` (departure exception tidak dikecualikan) | `contracts/state-transition-matrix.md`, `BIL-AT-124` |
| `BKC-DEC-103` (menutup `BKC-CQ-01`, `BilArHandoff` tidak disentuh) | `BKC-DES-033`; `contracts/integration-contract.md`; **nol task** — justru karena tidak ada yang dikerjakan |
| `BKC-DEC-104` (enam peristiwa, bukan hanya tender) | `BKC-DES-029`; `BE-BKC-061`, `BE-BKC-062` |
| `BKC-DEC-105` (approval menyeluruh `BKC-DES-028`–`035`) | Seluruh task gelombang ini |
| `BKC-DES-036` (titik ketujuh, ditemukan+ditutup saat implementasi `BE-BKC-061`, 18 September 2026) | `BillingFinalizationService.FinalizeAsync` memanggil `SyncClosureAsync` — mencegah invoice yang auto-finalize dari pembayaran lunas sekali bayar (`TryAutoFinalizeInvoiceAsync`, mekanisme existing) macet permanen di `FINAL`. **Belum** ditulis sebagai baris kontrak/acceptance test tersendiri — lihat `KNOWN ISSUES` pada laporan `BE-BKC-060-061` |
| Temuan `BE-BKC-062` (18 September 2026, tidak melahirkan `BKC-DES` baru) | Titik `BillingAllocationService.AllocateDepositAsync` provably tidak pernah aktif — gerbang OPEN-only existing (tidak diubah) membuat penjaga `SyncClosureAsync` selalu no-op di titik itu. `BIL-AT-123` perlu ditinjau ulang — lihat laporan `BE-BKC-062` |
| `FE-BKC-039` (18 September 2026, verifikasi — nol `BKC-DES` baru) | Nol gap ditemukan pada penanganan `CLOSED` di frontend. `isFinal`/`isFinalOrClosed` sudah benar sejak sebelum task ini; `BilInvoice.ClosedAt` belum pernah ditampilkan di layar manapun (bukan bug, belum diminta); daftar tagihan fetch-per-view otomatis benar untuk transisi balik. Verifikasi manual sungguhan tertahan build backend — lihat laporan `FE-BKC-039` |

## 4. Pekerjaan di luar roadmap gelombang ini

| Pekerjaan | Pemilik | Kenapa di luar |
| --- | --- | --- |
| Penyerahan nyata ke sistem AR/AP beserta pengakuannya | Pemilik konsumen AR/AP | `BKC-BLK-INT-001` masih terbuka. Amendment ini **memutus ketergantungan status invoice** padanya, bukan membangunnya |
| Sumbu status "piutang tertagih" pada `BilArHandoff` | Pemilik konsumen AR/AP bersama Backend/API | `BKC-DES-033`/`BKC-DEC-103`. Bentuknya tidak dapat ditebak sebelum konsumennya ada |
| Wewenang baca database untuk dry-run | Pemilik modul | Pemeriksaan data, bukan perubahan source (`BE-BKC-064`) |
| Pembuatan dan eksekusi migration backfill | Pemilik modul, wewenang terpisah | `BKC-DEC-105` menyetujui desainnya, bukan menjalankannya (`BE-BKC-065`) |
| Koreksi piutang susulan atas tagihan yang terlanjur di-adjust | Pemilik Billing/Finance | Keputusannya menunggu angka `BKC-OQ-100` dari `BE-BKC-064`; belum ada yang dapat direncanakan sebelum angkanya ada |

---

# Gelombang `MVP-26` dan `MVP-27` — Penerbitan fakta finansial ke modul konsumen

Masukan `BKC-DEC-106`–`111`, `BKC-DES-036`–`041`, seluruhnya `approved` 21 September 2026.

## Requirement ke task ke bukti verifikasi

| Requirement | Keputusan asal | Task | Bukti verifikasi |
| --- | --- | --- | --- |
| `FR-BKC-230` — surat penerimaan terbit saat tender mencapai keadaan akhirnya | `BKC-DEC-106`, `FIN-DEC-005` | ✅ `BE-BKC-066` | `BIL-AT-135`, `BIL-AT-136` · [Laporan](../task/report/backend/BE-BKC-066.md) |
| `FR-BKC-231` — surat clearance terbit saat keadaan resep berubah | `BKC-DEC-106`, `PHA-DEC-070` | ✅ `BE-BKC-067` | `BIL-AT-135`, `BIL-AT-138` · [Laporan](../task/report/backend/BE-BKC-067.md) |
| `FR-BKC-232` — keduanya lahir dari satu titik deteksi, satu transaksi | `BKC-DEC-106` | ✅ `BE-BKC-066`, ✅ `BE-BKC-067` | `BIL-AT-135`, `BIL-AT-135-F` |
| `FR-BKC-233` — biaya di luar resep tidak mencabut clearance | `PHA-DEC-068` | ✅ `BE-BKC-067` | `BIL-AT-137` |
| `FR-BKC-234` — penarikan uang mencabut seluruh resep pada tagihan | `PHA-DEC-068-A` | ✅ `BE-BKC-067` | `BIL-AT-139` |
| `FR-BKC-235` — hasil finansial ditentukan penanda cara bayar | `PHA-DEC-065` | ✅ `BE-BKC-067` | `BIL-AT-140` |
| `FR-BKC-236` — pembacaan keadaan clearance terkini | `BKC-DEC-107` | ✅ `BE-BKC-068` | `BIL-AT-141`, `BIL-AT-141-F` · [Laporan](../task/report/backend/BE-BKC-068.md) |
| `FR-BKC-237` — pengakuan penerimaan dan daftar surat menggantung | `BKC-DEC-108` | ✅ `BE-BKC-069`, ✅ `FE-BKC-040` | `BIL-AT-142` · [Laporan BE](../task/report/backend/BE-BKC-069.md) · [Laporan FE](../task/report/frontend/FE-BKC-040.md) |
| Pemulihan resep yang terlanjur tertahan | **`BKC-DEC-111`** | ✅ `BE-BKC-070` | Hitungan sebelum dan sesudah pada basis data pengembang · [Laporan](../task/report/backend/BE-BKC-070.md) |

**Nol requirement tanpa bukti verifikasi.** Kedelapan functional requirement pada
`04-prd-to-mvp.md` beserta satu pekerjaan pemulihan seluruhnya terpetakan ke task dan buktinya.

## Jalur gagal yang terpetakan

| Jalur gagal | Task | Bukti |
| --- | --- | --- |
| Penerbitan gagal di tengah transaksi pembayaran | ✅ `BE-BKC-066` | `BIL-AT-135-F` — pembayarannya ikut batal |
| Peristiwa diproses dua kali | ✅ `BE-BKC-066` | `BIL-AT-136-F` |
| Dua perubahan clearance bersamaan pada resep yang sama | ✅ `BE-BKC-067` | `BIL-AT-139-F` |
| Keadaan ditanyakan untuk resep yang belum punya surat | ✅ `BE-BKC-068` | `BIL-AT-141-F` |
| Tender tunai tanpa shift kasir | ✅ `BE-BKC-066` | `BIL-AT-142-F` |

Empat dari lima menguji hal yang sama dari sudut berbeda: **uang dan suratnya tidak pernah boleh
terpisah nasib**.

## Yang dibuka gelombang ini untuk modul lain

| Modul | Yang terbuka | Prasyaratnya |
| --- | --- | --- |
| `finance-management` | `BE-FIN-016`, `BE-FIN-017`, dan turunannya `BE-FIN-018` | `BE-BKC-066` |
| `pharmacy` | `PHA-BE-004` | `BE-BKC-067` |
| `pharmacy` | `PHA-BE-005` | `BE-BKC-068` |

Ketiganya tercatat sebagai cermin baca-saja pada roadmap modul masing-masing, bukan sebagai
salinan task.

## Blocker yang statusnya berubah

| Blocker | Sebelum | Sesudah |
| --- | --- | --- |
| `BKC-BLK-INT-001` — konsumen AR/AP belum dibuktikan | Terbuka penuh | **Tertutup sebagian** untuk sisi AR: Finance berdiri, intake-nya sudah dibangun, kontraknya disepakati. Sisi AP dan sumbu status penagihan piutang **tetap terbuka** |

## Gap dan wewenang yang masih terpisah

| Hal | Pemilik | Catatan |
| --- | --- | --- |
| `BKC-OQ-101` — ambang waktu surat menggantung dan penerimanya | Operasional Billing + Finance + Farmasi | **Tidak memblokir** `MVP-26` maupun `MVP-27`; keterlihatan pasif sudah cukup |
| Wewenang menulis source | Diminta per task saat handoff | `BKC-DEC-110` menyetujui desain, bukan eksekusi |
| Pembuatan dan eksekusi migration | Diminta terpisah sesudah backup | Berlaku untuk `BE-BKC-066` dan `BE-BKC-067` |
| Sumbu status penagihan piutang | Pemilik konsumen AR/AP | `BKC-DES-033` tetap berlaku: **MUST NOT** ditebak sekarang |

---

# Gelombang `MVP-28` dan `MVP-29` — Integrasi Rawat Inap ↔ Billing Management (Pass B)

Masukan: `BKC-DEC-112`–`122` (approved 24 September 2026), `BKC-AC-080`–`090`, `BKC-DES-042`–`050`. Baseline Backend SHA: `dcb9c88e`, Baseline Frontend SHA: `fdebb9059`. Kontrak version: `BIL-API-1.4`, `BIL-STATE-1.3`, `BIL-VALIDATION-1.3`, `BIL-INTEGRATION-1.2`, `BIL-PERMISSION-1.2`, `BIL-TEST-1.4`.

## 1. Requirement ke Task ke Bukti Verifikasi

| Requirement | Keputusan Asal | Task BE | Task FE | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| `FR-BKC-240` — Registrasi source domain `ROOM_STAY` & status billable kamar | `BKC-DEC-112`, `BKC-DES-042` | ✅ `BE-BKC-072` | — | `BIL-AT-150`, registrasi domain `ROOM_STAY`, `INPATIENT`, dan `EMERGENCY` di `ContractBillingChargeSourceAdapter.cs` · [Laporan BE-BKC-072](../task/report/backend/BE-BKC-072.md) |
| `FR-BKC-241` — Sewa kamar jam masuk bertingkat & denda late checkout | `BKC-DEC-112`, `BKC-DES-043` | ✅ `BE-BKC-073` | ✅ `FE-BKC-042` | `BIL-AT-143`, boundary test jam malam (<18:00, 18:00-<22:00, 22:00-<00:00, >=00:00) & late checkout (>12:00) · [Laporan BE-BKC-073](../task/report/backend/BE-BKC-073.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-242` — Sewa kamar pro-rata menit riil untuk transfer multipel | `BKC-DEC-112`, `BKC-DES-050` | ✅ `BE-BKC-073` | ✅ `FE-BKC-042` | `BIL-AT-144`, uji alokasi proporsional menit `(MenitKamar / TotalMenitHariItu) * TarifKamar` · [Laporan BE-BKC-073](../task/report/backend/BE-BKC-073.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-243` — Biaya admin ranap 7% cap Rp6.000.000 deklaratif di master | `BKC-DEC-113`, `BKC-DEC-121`, `BKC-DEC-122`, `BKC-DES-044` | ✅ `BE-BKC-071`, ✅ `BE-BKC-074` | ✅ `FE-BKC-042` | `BIL-AT-145`, uji batas 7% pada tagihan 10jt (700rb) dan 100jt (tepat 6jt), porsi pasien BPJS Rp 0 · [Laporan BE-BKC-071](../task/report/backend/BE-BKC-071.md) · [Laporan BE-BKC-074](../task/report/backend/BE-BKC-074.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-244` — Validasi saldo deposit 100% dari ekses/tanggung jawab pasien tindakan besar | `BKC-DEC-114`, `BKC-DES-047` | ✅ `BE-BKC-075` | ✅ `FE-BKC-042` | `BIL-AT-147`, verifikasi deposit dihitung dari ekses pasien, bukan bruto tagihan · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-245` — Billing Single Source of Truth kelayakan pemulangan ranap | `BKC-DEC-115`, `BKC-DES-045` | ✅ `BE-BKC-071`, ✅ `BE-BKC-075` | ✅ `FE-BKC-041` | `BIL-AT-151`, review penghapusan direct context `InpFinancialClearance` pada `PatientBillingSummaryService` & implementasi `InpatientClearanceService` · [Laporan BE-BKC-071](../task/report/backend/BE-BKC-071.md) · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) · [Laporan FE-BKC-041](../task/report/frontend/FE-BKC-041.md) |
| `FR-BKC-246` — Auto-Reblock (`REVOKED`) seketika saat tagihan susulan tiba | `BKC-DEC-116`, `BKC-DEC-120`, `BKC-DES-046` | ✅ `BE-BKC-075` | ✅ `FE-BKC-041`, ✅ `FE-BKC-042` | `BIL-AT-148`, integrasi intake susulan saat invoice OPEN membatalkan clearance; `BIL-AT-149`, penolakan susulan saat CLOSED · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) · [Laporan FE-BKC-041](../task/report/frontend/FE-BKC-041.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-247` — Konsolidasi non-destruktif rincian tagihan alihan IGD ke ranap | `BKC-DEC-117`, `BKC-DES-048` | ✅ `BE-BKC-072` | ✅ `FE-BKC-042` | `BIL-AT-150`, verifikasi `SourceDomain = "EMERGENCY"` dipertahankan pada item invoice ranap · [Laporan BE-BKC-072](../task/report/backend/BE-BKC-072.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-248` — Pembatalan / pengalihan kredit biaya admin rajal ke ranap | `BKC-DEC-119`, `BKC-DES-049` | ✅ `BE-BKC-074` | ✅ `FE-BKC-042` | `BIL-AT-146`, void admin rajal belum bayar, konversi kredit deposit/progress payment jika sudah bayar · [Laporan BE-BKC-074](../task/report/backend/BE-BKC-074.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |
| `FR-BKC-249` — Endpoint API inquiry ranap, sewa kamar, & re-evaluasi clearance | `BKC-DEC-115`, `BKC-DES-045` | ✅ `BE-BKC-076` | ✅ `FE-BKC-041` | `BIL-AT-151`, `BIL-AT-152`, kontrak OpenAPI `[Tags("BillingInpatientIntegration")]` · [Laporan BE-BKC-076](../task/report/backend/BE-BKC-076.md) · [Laporan FE-BKC-041](../task/report/frontend/FE-BKC-041.md) |
| `FR-BKC-250` — Tab Rawat Inap pada Consumer Handoffs & panel ranap Menu Pembayaran | `BKC-DEC-115`, `BKC-DEC-116`, `BKC-DES-045` | — | ✅ `FE-BKC-041`, ✅ `FE-BKC-042` | Uji komponen frontend, filter status, pengakuan handoff, responsivitas panel ranap · [Laporan FE-BKC-041](../task/report/frontend/FE-BKC-041.md) · [Laporan FE-BKC-042](../task/report/frontend/FE-BKC-042.md) |

**Nol Coverage Gap.** Seluruh kesebelas functional requirement (`FR-BKC-240` s.d. `FR-BKC-250`) telah memiliki pemetaan ke task backend (`BE-BKC-071`–`076`), task frontend (`FE-BKC-041`–`042`), dan pengujian bukti verifikasi (`BIL-AT-143`–`152`).

## 2. Jalur Gagal & Pengecualian yang Terpetakan

| Skenario Jalur Gagal | Skenario UAT | Aturan Validasi | Task Penjaga | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Tagihan susulan masuk saat invoice ranap sudah `CLEARED` | `UAT-BKC-79` | `BIL-VAL-123`, `BIL-STATE-1.3` | ✅ `BE-BKC-075` | `BIL-AT-148` (Auto-Reblock mengubah state menjadi `REVOKED`) · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) |
| Tagihan susulan masuk saat invoice ranap sudah `CLOSED` | — | `BIL-VAL-127` | ✅ `BE-BKC-075` | `BIL-AT-149` (Sistem menolak intake tagihan susulan, kecuali dibuka Supervisor Kasir) · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) |
| Permintaan clearance pulang saat pasien masih ada sisa tagihan | `UAT-BKC-80` | `BIL-VAL-122` | ✅ `BE-BKC-075` | `BIL-AT-151` (Evaluasi mengembalikan `BLOCKED` dan rincian outstanding) · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) |
| Koreksi penempatan kamar (`ROOM_CORRECTION`) dari bangsal ranap | `UAT-BKC-81` | `BIL-VAL-124`, `BIL-VAL-125` | ✅ `BE-BKC-072` | `BIL-AT-150` (Charge lama dibatalkan idempoten dan charge baru tercatat) · [Laporan BE-BKC-072](../task/report/backend/BE-BKC-072.md) |
| Pasien operasi besar memiliki deposit kurang dari 100% porsi ekses | `UAT-BKC-82` | `BIL-VAL-121` | ✅ `BE-BKC-075` | `BIL-AT-147` (Penolakan izin tindakan dengan peringatan kekurangan deposit ekses) · [Laporan BE-BKC-075](../task/report/backend/BE-BKC-075.md) |
| Double charging biaya admin rajal dan ranap pada pasien alihan | `UAT-BKC-76` | `BIL-VAL-120`, `BIL-VAL-126` | ✅ `BE-BKC-074` | `BIL-AT-146` (Admin rajal gugur dan dikreditkan ke ranap) · [Laporan BE-BKC-074](../task/report/backend/BE-BKC-074.md) |
| Akses endpoint integrasi oleh peran tanpa izin `BillingInpatient:*` | — | `BIL-PERMISSION-1.2` | ✅ `BE-BKC-076` | `BIL-AT-152` (Response 403 Forbidden) · [Laporan BE-BKC-076](../task/report/backend/BE-BKC-076.md) |
| Pengakuan ganda atas surat handoff yang sama oleh kasir | — | `BIL-VAL-125` | ✅ `BE-BKC-076`, ✅ `FE-BKC-041` | Tombol disable saat submit; backend menolak 409 Conflict |

## 3. Keputusan Bisnis → Keputusan Arsitektur → Artefak & Task

| Keputusan Bisnis | Keputusan Arsitektur | Artefak Turunan | Task Terkait |
| --- | --- | --- | --- |
| `BKC-DEC-112` (Room charge bertingkat & pro-rata menit) | `BKC-DES-043`, `BKC-DES-050` | `flowcharts/06-integrasi-rawat-inap.md`, `BIL-VALIDATION-1.3` | ✅ `BE-BKC-072`, ✅ `BE-BKC-073`, ✅ `FE-BKC-042` |
| `BKC-DEC-113` (Admin fee ranap 7% cap Rp6jt) | `BKC-DES-044` | `data/data-dictionary.md`, `BIL-VALIDATION-1.3` | ✅ `BE-BKC-071`, ✅ `BE-BKC-074`, ✅ `FE-BKC-042` |
| `BKC-DEC-114` (Deposit tindakan besar 100% ekses) | `BKC-DES-047` | `02-backend-architecture.md`, `BIL-VALIDATION-1.3` | ✅ `BE-BKC-075`, ✅ `FE-BKC-042` |
| `BKC-DEC-115` (Billing Single Source of Truth clearance) | `BKC-DES-045` | `data/data-dictionary.md`, `BIL-STATE-1.3`, `BIL-API-1.4` | ✅ `BE-BKC-071`, ✅ `BE-BKC-075`, ✅ `BE-BKC-076`, ✅ `FE-BKC-041` |
| `BKC-DEC-116` (Auto-Reblock saat tagihan susulan) | `BKC-DES-046` | `BIL-STATE-1.3`, `BIL-INTEGRATION-1.2` | ✅ `BE-BKC-075`, ✅ `FE-BKC-041`, ✅ `FE-BKC-042` |
| `BKC-DEC-117` (Konsolidasi item IGD non-destruktif) | `BKC-DES-048` | `02-backend-architecture.md`, `BIL-INTEGRATION-1.2` | ✅ `BE-BKC-072`, ✅ `FE-BKC-042` |
| `BKC-DEC-118` (Koreksi penempatan kamar idempoten) | `BKC-DES-042` | `02-backend-architecture.md`, `BIL-INTEGRATION-1.2` | ✅ `BE-BKC-072` |
| `BKC-DEC-119` (Admin rajal gugur & dikreditkan ke ranap) | `BKC-DES-049` | `flowcharts/06-integrasi-rawat-inap.md`, `BIL-VALIDATION-1.3` | ✅ `BE-BKC-074`, ✅ `FE-BKC-042` |
| `BKC-DEC-120` (Batas Auto-Reblock vs CLOSED invoice) | `BKC-DES-046` | `BIL-VALIDATION-1.3` (`BIL-VAL-127`) | ✅ `BE-BKC-075` |
| `BKC-DEC-121` (Master deklaratif variasi & BPJS Rp 0) | `BKC-DES-044` | `data/data-dictionary.md` | ✅ `BE-BKC-071`, ✅ `BE-BKC-074` |
| `BKC-DEC-122` (Tanggal efektif discharge) | `BKC-DES-044` | `02-backend-architecture.md` | ✅ `BE-BKC-074` |

## 4. Yang Dibuka Gelombang Ini untuk Modul Lain

| Modul Konsumen | Kemampuan / Task yang Terbuka | Prasyarat Penyelesaian di Billing |
| --- | --- | --- |
| `inpatient-management` (Rawat Inap) | `RWI-BE-012` — Inquiry status izin pulang pasien ranap dari Billing (`BilInpatientClearanceHandoff`) | ✅ `BE-BKC-075`, ✅ `BE-BKC-076` |
| `inpatient-management` (Rawat Inap) | `RWI-FE-008` — Indikator kelayakan pulang finansial pada nurse station / bed management bangsal | ✅ `BE-BKC-076`, ✅ `FE-BKC-041` |
| `inpatient-management` (Rawat Inap) | `RWI-BE-014` — Penegakan blokir pemulangan pasien saat status clearance bergeser ke `REVOKED` | `BE-BKC-075` |

## 5. Status Gap, Pertanyaan, dan Wewenang Terpisah

| Butir | Status | Penjelasan & Pemilik |
| --- | :---: | --- |
| `BKC-OQ-102` (Batas toleransi tagihan susulan) | **DITUTUP** | `BKC-DEC-120`: Auto-Reblock berlaku selama invoice `OPEN`. Setelah `CLOSED`, tagihan susulan ditolak otomatis sistem (`BIL-VAL-127`). |
| `BKC-OQ-103` (Pengecualian biaya admin ranap 7%) | **DITUTUP** | `BKC-DEC-121`: Dikelola secara deklaratif via `MstAdministrationFeePolicy`; kasus khusus & BPJS diatur per baris master. |
| Wewenang menulis source code | Terpisah | Wajib konfirmasi approval task per task sebelum implementasi dimulai. |
| Otorisasi pembuatan & eksekusi migration EF Core | Terpisah | Berlaku untuk `BE-BKC-071` (`AddInpatientBillingIntegrationAndClearanceHandoff`); eksekusi ke database pengembang membutuhkan izin eksplisit pengguna. |
| Override tagihan invoice `CLOSED` | Terpisah | Wewenang Supervisor Kasir / Kepala Kasir dengan pencatatan audit log lengkap. |

---


# Gelombang `MVP-30` s.d. `MVP-33` — Revisi UI Billing: Filter, Default, Asuransi, Diskon Dokter, Refund

Masukan: `BUI-DEC-001`–`015` (approved 24 September 2026), `BUI-DES-001`–`002` (draft, menunggu
approval arsitektur). Baseline Backend SHA: `505d8d78`, Baseline Frontend SHA: `b3f45db7b`.
Kontrak version: `BIL-API-1.5` (draft), `BIL-STATE-1.4` (draft), `BIL-VALIDATION-1.4` (draft),
`BIL-INTEGRATION-1.2` (tidak bergerak), `BIL-PERMISSION-1.2` (tidak bergerak), `BIL-TEST-1.5` (draft).

## 1. Requirement ke Task ke Bukti Verifikasi

| Requirement | Keputusan Asal | Task BE | Task FE | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| `FR-BUI-001` — Filter Tanggal Awal/Akhir pada layar Billing | `BUI-DEC-001` | — | ✅ `FE-BUI-001` | `UAT-BUI-02` |
| `FR-BUI-002` — Default invoice hari ini status `OPEN` | `BUI-DEC-002` | — | ✅ `FE-BUI-001` | `UAT-BUI-01` |
| `FR-BUI-003` — Label Drug → Obat / Medicine | `BUI-DEC-003` | — | ✅ [`FE-BUI-002`](../task/report/frontend/FE-BUI-002.md) | Regresi visual/snapshot, pencarian menyeluruh `src/` terverifikasi 0 label Drug UI tersisa |
| `FR-BUI-004` — Perbandingan hanya tampilkan Insurance provider | `BUI-DEC-004` | — | ✅ [`FE-BUI-005`](../task/report/frontend/FE-BUI-005.md) | `UAT-BUI-03` |
| `FR-BUI-005` — Asuransi aktif dikecualikan dari pembanding | `BUI-DEC-005` | — | ✅ [`FE-BUI-005`](../task/report/frontend/FE-BUI-005.md) (regresi, sudah berjalan `CAP-BUI-05`) | `UAT-BUI-03` |
| `FR-BUI-006` — Payment method satu baris horizontal, sumber `PaymentMethodRow` | `BUI-DEC-006`, `BUI-DEC-015` | ✅ `BE-BUI-001` | ✅ [`FE-BUI-006`](../task/report/frontend/FE-BUI-006.md) | `UAT-BUI-05` |
| `FR-BUI-007` — Default status tagihan "seluruh item tercover" | `BUI-DEC-007`, `BUI-DEC-014` | ✅ `BE-BUI-001` | ✅ [`FE-BUI-006`](../task/report/frontend/FE-BUI-006.md) | `UAT-BUI-04`, `UAT-BUI-09` (**kasus penentu**) |
| `FR-BUI-008` — Card Billing/Status Tagihan compact | `BUI-DEC-008` | — | ✅ [`FE-BUI-003`](../task/report/frontend/FE-BUI-003.md) | Regresi visual tiga breakpoint terverifikasi, datatable di posisi atas |
| `FR-BUI-009` — Catatan Penting timeline | — | **`OPEN DECISION`** — `BUI-CQ-05` | **`OPEN DECISION`** | Tidak berlaku — di luar gelombang ini |
| `FR-BUI-010` — Upload Memo Dokter TTD (endpoint) | — | **`OPEN DECISION`** — `BUI-CQ-06` | **`OPEN DECISION`** | Tidak berlaku — di luar gelombang ini |
| `FR-BUI-011` — Refundable credit lama tergantikan | `BUI-DEC-011` | — | ✅ [`FE-BUI-007`](../task/report/frontend/FE-BUI-007.md) | `UAT-BUI-06`, `07` (regresi: nol tampilan lama) |
| `FR-BUI-012` — Modal refund dua sumber | `BUI-DEC-012` | ✅ `BE-BUI-002` | ✅ [`FE-BUI-007`](../task/report/frontend/FE-BUI-007.md) | `UAT-BUI-06`, `07`, `11`, `12` |
| `FR-BUI-013` — Tombol aksi dipindah ke Riwayat Pembayaran | `BUI-DEC-013` | — | ✅ [`FE-BUI-004`](../task/report/frontend/FE-BUI-004.md) | `UAT-BUI-08`, `13`, `14` |

**Coverage gap: NOL untuk sebelas FR yang masuk gelombang ini** (`FR-BUI-001`–`008`, `011`–`013`)
— seluruhnya memiliki task dan bukti verifikasi. `FR-BUI-009` dan `FR-BUI-010` **sengaja**
TIDAK memiliki task pada roadmap ini — keduanya `OPEN DECISION` per `04-prd-to-mvp.md` amendment
revisi 1.6, dan MUST NOT dipaksakan menjadi task sampai `BUI-CQ-05`/`06` terjawab.

## 2. Jalur Gagal & Pengecualian yang Terpetakan

| Skenario Jalur Gagal | Skenario UAT | Aturan Validasi | Task Penjaga | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Coverage sebagian (2 dari 5 item tercover) — kasus yang membedakan aturan lama dari baru | `UAT-BUI-09` | `BUI-VAL-07` | ✅ `BE-BUI-001` / ✅ [`FE-BUI-006`](../task/report/frontend/FE-BUI-006.md) | Uji unit backend dan tes unit frontend `edit-asuransi-payment-method-row.test.mjs` |
| Filter tanggal akhir sebelum tanggal awal | `UAT-BUI-10` | `BUI-VAL-06` | ✅ `FE-BUI-001` | Ditolak sebelum request terkirim (terverifikasi lewat pembacaan kode 25 September 2026; belum diverifikasi manual di peramban) |
| Modal refund sumber Billing, submit tanpa item dicentang | `UAT-BUI-11` | `BUI-VAL-03` | ✅ [`FE-BUI-007`](../task/report/frontend/FE-BUI-007.md) | Ditolak sebelum request terkirim (validasi klien `selectedBillingItemIds.length === 0` dan unit test `create-refund-modal.test.mjs`) |
| Modal refund sumber Deposito, sisa deposito Rp 0 | `UAT-BUI-12` | `BUI-VAL-04`, `BUI-VAL-05` | ✅ [`FE-BUI-007`](../task/report/frontend/FE-BUI-007.md) | Ditolak sebelum request terkirim (validasi klien `depositBalance <= 0` dan unit test `create-refund-modal.test.mjs`) |
| Kolom "Kwitansi" existing pada Riwayat Pembayaran setelah kolom Aksi ditambahkan | `UAT-BUI-14` | — | ✅ [`FE-BUI-004`](../task/report/frontend/FE-BUI-004.md) | Regresi — perilaku cetak struk tidak berubah |
| Peran tanpa butir akses refund mencoba mengklik tombol di lokasi baru | — | `permission-audit-matrix.md` amendment 1.6 | ✅ [`FE-BUI-004`](../task/report/frontend/FE-BUI-004.md) | Ditolak — butir akses identik lokasi lama |
| Menyalakan validasi memo wajib sebelum endpoint upload ada | — | Dicegah di tingkat desain, bukan runtime | Tidak ada task — `FR-BUI-010` sengaja `OPEN DECISION` | `04-prd-to-mvp.md` amendment revisi 1.6, peringatan eksplisit "akan MENGUNCI alur yang berjalan" |

## 3. Keputusan Bisnis → Keputusan Arsitektur → Artefak & Task

| Keputusan Bisnis | Keputusan Arsitektur | Artefak Turunan | Task Terkait |
| --- | --- | --- | --- |
| `BUI-DEC-001`, `BUI-DEC-002` (filter & default Billing) | — (murni frontend, nol keputusan arsitektur diperlukan) | `03-frontend-architecture.md` bagian 4 | ✅ [`FE-BUI-001`](../task/report/frontend/FE-BUI-001.md) |
| `BUI-DEC-003` (label Drug/Obat) | — | `03-frontend-architecture.md` bagian 5 | ✅ [`FE-BUI-002`](../task/report/frontend/FE-BUI-002.md) |
| `BUI-DEC-004`, `BUI-DEC-005` (filter & exclude perbandingan) | — | `03-frontend-architecture.md` bagian 3 | ✅ [`FE-BUI-005`](../task/report/frontend/FE-BUI-005.md) |
| `BUI-DEC-006`, `BUI-DEC-007`, `BUI-DEC-014`, `BUI-DEC-015` (payment method & default status) | `BUI-DES-001` (**approved 25 September 2026**) | `02-backend-architecture.md` bagian 9, `03-frontend-architecture.md` bagian 2 | ✅ `BE-BUI-001`, ✅ [`FE-BUI-006`](../task/report/frontend/FE-BUI-006.md) |
| `BUI-DEC-008` (card compact) | — | `03-frontend-architecture.md` bagian 6 | ✅ [`FE-BUI-003`](../task/report/frontend/FE-BUI-003.md) |
| `BUI-DEC-009` (Catatan Penting) | — (`OPEN DECISION`) | `02-backend-architecture.md` bagian 8, `03-frontend-architecture.md` bagian 7 | Tidak ada — di luar gelombang |
| `BUI-DEC-010` (memo dokter) | — (`OPEN DECISION` untuk endpoint; validasi frontend didesain) | `03-frontend-architecture.md` bagian 8 | Tidak ada — di luar gelombang |
| `BUI-DEC-011`, `BUI-DEC-012` (refund dua sumber) | `BUI-DES-002` (**approved 25 September 2026**) | `02-backend-architecture.md` bagian 9, `03-frontend-architecture.md` bagian 9 | ✅ `BE-BUI-002`, ✅ [`FE-BUI-007`](../task/report/frontend/FE-BUI-007.md) |
| `BUI-DEC-013` (pindah tombol aksi) | — | `03-frontend-architecture.md` bagian 10 | ✅ [`FE-BUI-004`](../task/report/frontend/FE-BUI-004.md) |

## 4. Yang Dibuka Gelombang Ini untuk Modul Lain

Tidak ada. Revisi 1.6 murni internal Billing/Kasir — tidak membuka kemampuan baru untuk modul
lain, berbeda dari `MVP-28`/`29` (Pass B) yang membuka kemampuan untuk `inpatient-management`.

## 5. Status Gap, Pertanyaan, dan Wewenang Terpisah

| Butir | Status | Penjelasan & Pemilik |
| --- | :---: | --- |
| Approval arsitektur `BUI-DES-001`, `BUI-DES-002` | **DITUTUP 25 September 2026** | Terpisah dari approval `BUI-DEC-001`–`015`. Disetujui pemilik modul 25 September 2026 — membuka `BE-BUI-001` dan `BE-BUI-002`, keduanya dikerjakan dan diverifikasi penuh oleh pengguna (✅ selesai). Pemilik keputusan: Yasmin |
| `BUI-CQ-05` (cakupan Catatan Penting) | **Terbuka, tidak memblokir** | `FR-BUI-009` sengaja di luar seluruh gelombang. Pemilik: Yasmin |
| `BUI-CQ-06` (mekanisme upload memo dokter) | **Terbuka, tidak memblokir** | `FR-BUI-010` sengaja di luar seluruh gelombang — menyalakan validasi tanpa endpoint akan mengunci alur diskon dokter yang berjalan. Pemilik: Backend Owner |
| Wewenang menulis source code | Terpisah | Wajib konfirmasi approval task per task sebelum implementasi dimulai |
| Otorisasi migration | Tidak berlaku | Nol migration pada seluruh revisi 1.6 |
| Cakupan pencarian label "Drug" | **DITUTUP 25 September 2026** | Telah disisir ulang menyeluruh (`src/`) pada task `FE-BUI-002`. Nol label UI "Drug" tersisa. Nilai master data & enum API backend tetap utuh. Laporan: [`FE-BUI-002`](../task/report/frontend/FE-BUI-002.md). |

---

# Gelombang `MVP-34` — Shift Kasir: Blocking Selisih Kas dan Status Tindak Lanjut

Masukan: `BKC-DEC-123`–`127` (**approved 25 September 2026** oleh Yasmin), dokumen `Shift Kasir (3).md`. Baseline Backend SHA: `4eed1700`, Baseline Frontend SHA: `52057a75`. Kontrak version: `BIL-API-1.6` (draft), `BIL-STATE-1.5` (draft), `BIL-VALIDATION-1.5` (draft), `BIL-PERMISSION-1.3` (draft), `BIL-TEST-1.6` (draft).

## 1. Requirement ke Task ke Bukti Verifikasi

| Requirement | Keputusan Asal | Task BE | Task FE | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Shift `CLOSED_WITH_VARIANCE` memblokir pembukaan shift baru kasir/register | `BKC-DEC-123`, `RULE-012`, `BP-007` | ✅ [`BE-BKC-077`](../task/report/backend/BE-BKC-077.md) | ✅ [`FE-BKC-043`](../task/report/frontend/FE-BKC-043.md) | Uji unit `OpenAsync` penolakan HTTP 409 & verifikasi modal buka shift menampilkan pesan penolakan jelas |
| Status `PERLU_TINDAK_LANJUT` terpisah dari `REVIEWED` pada Review Variance | `BKC-DEC-124`, `RULE-011`, `BP-005` | ✅ [`BE-BKC-078`](../task/report/backend/BE-BKC-078.md) | ✅ [`FE-BKC-044`](../task/report/frontend/FE-BKC-044.md) | Uji unit mutasi status `PERLU_TINDAK_LANJUT` pada `ReviewVarianceAsync` & uji kontrol radio outcome pada frontend |
| Penyelesaian tindak lanjut shift oleh Supervisor dengan catatan verifikasi wajib | `BKC-DEC-125`, `BP-005` | ✅ [`BE-BKC-078`](../task/report/backend/BE-BKC-078.md) | ✅ [`FE-BKC-044`](../task/report/frontend/FE-BKC-044.md) | Uji endpoint `POST /shifts/{id}/resolve-follow-up` & uji form modal `ResolveFollowUpModal` |
| Format pesan error validasi field wajib baku: `"{Nama Field} wajib diisi."` | `BKC-DEC-126`, `RULE-005` | ✅ [`BE-BKC-077`](../task/report/backend/BE-BKC-077.md), ✅ [`BE-BKC-078`](../task/report/backend/BE-BKC-078.md) | ✅ [`FE-BKC-043`](../task/report/frontend/FE-BKC-043.md), ✅ [`FE-BKC-044`](../task/report/frontend/FE-BKC-044.md) | Uji validasi model anotasi DTO dan form validator klien |
| Penegakan otorisasi standar `[AccessAction]` / `[AccessPermission]` tanpa matriks terpisah | `BKC-DEC-126` | ✅ [`BE-BKC-078`](../task/report/backend/BE-BKC-078.md) | ✅ [`FE-BKC-044`](../task/report/frontend/FE-BKC-044.md) | Uji proteksi peran RBAC `CashierShift:Review` pada endpoint dan tombol aksi UI |
| Rekomendasi akses baca non-shift tetap panduan; aksi finansial tetap wajib shift `OPEN` | `BKC-DEC-127`, `RULE-002`, `RULE-019` | — (sudah ditegakkan) | — (sudah ditegakkan) | Uji regresi intake pembayaran dan mutasi kas tetap menolak transaksi tanpa shift aktif |

**Coverage gap: NOL untuk seluruh 5 keputusan bisnis `BKC-DEC-123`–`127`**. Seluruhnya telah dipetakan secara lengkap ke vertical slice backend dan frontend.

## 2. Jalur Gagal & Pengecualian yang Terpetakan

| Skenario Jalur Gagal | Skenario UAT / Kasus Bisnis | Aturan Validasi | Task Penjaga | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Kasir memiliki shift kemarin yang ditutup berselisih dan belum direview, mencoba membuka shift pagi | Kasir terblokir di loket | `RULE-012`, `BKC-DEC-123` | ✅ `BE-BKC-077` / ✅ `FE-BKC-043` | Uji unit backend response 409 Conflict: `"Kasir atau register masih memiliki shift yang menunggu review selisih kas."` |
| Register Loket 2 memiliki shift kemarin yang belum direview, kasir lain mencoba membuka shift di Loket 2 | Loket fisik terblokir | `RULE-012`, `BKC-DEC-123` | ✅ `BE-BKC-077` / ✅ `FE-BKC-043` | Uji unit registrasi shift ditolak untuk register terkait |
| Supervisor memilih "Perlu Tindak Lanjut" saat review selisih kas | Shift bergeser ke `PERLU_TINDAK_LANJUT` | `RULE-011`, `BKC-DEC-124` | ✅ `BE-BKC-078` / ✅ `FE-BKC-044` | Uji unit transisi status dan pemblokiran shift baru tetap aktif |
| Supervisor mengeksekusi `resolve-follow-up` tanpa mengisi catatan verifikasi | Form submit ditolak sistem | `BKC-DEC-126`, `RULE-005` | ✅ `BE-BKC-078` / ✅ `FE-BKC-044` | Ditolak HTTP 422 Unprocessable Entity: `"Catatan verifikasi wajib diisi."` |
| Aksi `resolve-follow-up` dipanggil pada shift yang berstatus `OPEN` atau `CLOSED` seimbang | Operasi ditolak | Integritas Status Mesin | ✅ `BE-BKC-078` | Ditolak HTTP 422: `"Hanya shift PERLU_TINDAK_LANJUT yang dapat diselesaikan tindak lanjutnya."` |
| Concurrency conflict: dua supervisor membuka modal dan mereview shift yang sama | Salah satu submit tertolak ramah | Concurrency Guard | ✅ `BE-BKC-078` / ✅ `FE-BKC-044` | `DbUpdateConcurrencyException` / 409 Stale row version ditangkap ramah di klien |

## 3. Keputusan Bisnis → Keputusan Arsitektur → Artefak & Task

| Keputusan Bisnis | Keputusan Arsitektur / Desain | Artefak Turunan | Task Terkait |
| --- | --- | --- | --- |
| `BKC-DEC-123` (Blocking shift baru belum direview) | Tambah query penjaga di `CashierShiftService.OpenAsync` di bawah kunci register/kasir | `02-backend-architecture.md`, `BIL-VALIDATION-1.5` | ✅ `BE-BKC-077`, ✅ `FE-BKC-043` |
| `BKC-DEC-124` (Status `PERLU_TINDAK_LANJUT`) | Tambah konstanta status pada `BilCashierShift.cs` dan field `Outcome` pada `ReviewVarianceRequest` | `BilCashierShift.cs`, `BIL-STATE-1.5`, `BIL-API-1.6` | ✅ `BE-BKC-078`, ✅ `FE-BKC-044` |
| `BKC-DEC-125` (Penyelesaian tindak lanjut oleh Supervisor) | Endpoint `POST {id}/resolve-follow-up` dengan DTO `ResolveShiftFollowUpRequest` | `CashierShiftsController.cs`, `BIL-API-1.6`, `BIL-PERMISSION-1.3` | ✅ `BE-BKC-078`, ✅ `FE-BKC-044` |
| `BKC-DEC-126` (Pesan error standar `{Field} wajib diisi.`) | Anotasi `[Required(ErrorMessage = "{Field} wajib diisi.")]` dan validasi klien | `CashierShiftDtos.cs`, `BIL-VALIDATION-1.5` | ✅ `BE-BKC-077`, ✅ `BE-BKC-078`, ✅ `FE-BKC-043`, ✅ `FE-BKC-044` |
| `BKC-DEC-127` (Aksi finansial tetap wajib shift `OPEN`) | Mempertahankan filter shift aktif pada seluruh intake pembayaran tunai & settlement | `CashierShiftService.cs`, `BillingInvoiceService.cs` | — (dipertahankan apa adanya) |

## 4. Yang Dibuka Gelombang Ini untuk Modul Lain

Tidak ada kemampuan lintas modul baru yang dibuka. Perubahan ini murni memperkuat kontrol internal pada modul **Kasir & Billing** guna memastikan pertanggungjawaban uang fisik kasir di rumah sakit.

## 5. Status Gap, Pertanyaan, dan Wewenang Terpisah

| Butir | Status | Penjelasan & Pemilik |
| --- | :---: | --- |
| `BKC-OQ-104` (Wewenang & field penyelesaian tindak lanjut) | **DITUTUP** | `BKC-DEC-125`: Supervisor/Kepala Kasir dengan field `VerificationNote`, `VerifiedBy`, `VerifiedDate`. |
| `BKC-OQ-105` (Matriks hak akses tertulis terpisah vs AccessAction) | **DITUTUP** | `BKC-DEC-126`: Cukup konvensi `[AccessAction]` / `[AccessPermission]` baku; pesan error standar `"{Nama Field} wajib diisi."`. |

## 6. Laporan Task Terverifikasi

| Task ID | Laporan | Status |
| --- | --- | :---: |
| `BE-BKC-077` | [BE-BKC-077.md](../task/report/backend/BE-BKC-077.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `BE-BKC-078` | [BE-BKC-078.md](../task/report/backend/BE-BKC-078.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `FE-BKC-043` | [FE-BKC-043.md](../task/report/frontend/FE-BKC-043.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `FE-BKC-044` | [FE-BKC-044.md](../task/report/frontend/FE-BKC-044.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `BKC-OQ-106` (Status Bagian 10 dokumen - rekomendasi vs rule) | **DITUTUP** | `BKC-DEC-127`: Bagian 10 tetap rekomendasi non-mengikat; aksi finansial tetap wajib shift `OPEN` per `RULE-002`/`019`. |
| Wewenang menulis source code | Terpisah | Wajib konfirmasi approval task per task sebelum builder menulis source code. |
| Otorisasi migration EF Core | Tidak berlaku | Nol migration pada seluruh cakupan `MVP-34`. |

---

# Gelombang `MVP-35` — Pembalikan Tender Top-Up Deposit, Alokasi Tagihan, dan Penanda Eksplisit Mutasi `RELEASE` (Revisi 1.8)

Masukan: `BKC-DEC-128`–`134` (**approved 28–29 September 2026** via `/grill-me`), `FIN-DEC-077`, `FIN-DEC-081` (menutup `FIN-OQ-034` dan `FIN-OQ-037`), evidence 17 & evidence 19 Finance Management. Baseline Backend SHA: `dcb9c88e`, Baseline Frontend SHA: `fdebb9059`. Kontrak version: `BIL-API-1.5`, `BIL-STATE-1.6`, `BIL-VALIDATION-1.6`, `BIL-INTEGRATION-1.4`, `BIL-PERMISSION-1.2`, `BIL-TEST-1.7`.

## 1. Requirement ke Task ke Bukti Verifikasi

| Requirement | Keputusan Asal | Task BE | Task FE | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Pembalikan tender top-up deposit memeriksa saldo tanpa membiarkan saldo negatif (`FR-BKC-125`) | `BKC-DEC-128`, `BKC-DES-051` | ✅ [`BE-BKC-079`](../task/report/backend/BE-BKC-079.md) | `NOT APPLICABLE` (Nol UI) | Uji unit `BillingSettlementServiceTests`: verifikasi mutasi `REVERSAL`, pemotongan deposit, dan penolakan saldo negatif (`BIL-AT-149`, `BIL-AT-150`, `UAT-BKC-83`) |
| Pembatalan alokasi tagihan berurut LIFO saat saldo deposit defisit (`FR-BKC-126`) | `BKC-DEC-129`, `BKC-DES-052` | ✅ [`BE-BKC-079`](../task/report/backend/BE-BKC-079.md) | `NOT APPLICABLE` (Nol UI) | Uji unit LIFO: alokasi terbaru dibatalkan terlebih dahulu, baris kompensasi bertanda negatif (`BIL-AT-151`, `UAT-BKC-85`) |
| Penyelarasan status invoice `CLOSED` → `FINAL` via `SyncClosureAsync` (`FR-BKC-127`) | `BKC-DEC-130`, `BKC-DES-053` | ✅ [`BE-BKC-079`](../task/report/backend/BE-BKC-079.md) | `NOT APPLICABLE` (Nol UI) | Uji integrasi invoice closure: invoice terdampak beralih dari `CLOSED` ke `FINAL` dan piutang muncul kembali (`BIL-AT-152`, `UAT-BKC-84`) |
| Pencatatan mutasi terpisah `RELEASE` dan `REVERSAL` pada `BilDepositMovement` (`FR-BKC-128`) | `BKC-DEC-131`, `FIN-DEC-077`, `BKC-DES-054` | ✅ [`BE-BKC-079`](../task/report/backend/BE-BKC-079.md) | `NOT APPLICABLE` (Nol UI) | Uji integritas mutasi: baris `RELEASE` dan `REVERSAL` tercatat berpasangan dan dikonsumsi oleh Finance (`BIL-AT-153`, `BIL-INT-018`, `UAT-BKC-86`) |
| Penanda eksplisit `ReversesMovementId` 1-ke-1 pada mutasi `RELEASE` per alokasi yang dibatalkan (`FR-BKC-129`) | `BKC-DEC-132`, `BKC-DEC-133`, `BKC-DES-055` | ✅ [`BE-BKC-080`](../task/report/backend/BE-BKC-080.md) | `NOT APPLICABLE` (Nol UI) | Uji unit `BillingSettlementServiceTests`: verifikasi terbit tepat $N$ baris mutasi `RELEASE` ber-`ReversesMovementId` menunjuk ID mutasi `ALLOCATION` asal (`BIL-AT-157`, `BIL-VAL-132`, `UAT-BKC-89`) |
| Penyelarasan agregasi deposit kasir (`totalRefunded`) dan efek saldo mutasi rekening (`FR-BKC-130`) | `BKC-DEC-134`, `BKC-DES-056` | ✅ [`BE-BKC-080`](../task/report/backend/BE-BKC-080.md) | `NOT APPLICABLE` (Nol UI) | Uji unit `BillingDepositServiceTests`: `totalRefunded == 0` bila mutasi pembatalan alokasi; `BalanceEffect == +Amount` pada statement (`BIL-AT-158`, `BIL-VAL-133`) |
| Transaksi atomik dan integritas rollback bila ada operasi gagal | `BKC-DES-051`, `BIL-VAL-131` | ✅ [`BE-BKC-079`](../task/report/backend/BE-BKC-079.md) | `NOT APPLICABLE` (Nol UI) | Uji rollback: kegagalan di tengah proses membatalkan seluruh perubahan deposit dan invoice (`BIL-AT-154`, `UAT-BKC-88`) |

**Coverage gap: NOL untuk seluruh 6 functional requirement (`FR-BKC-125`–`130`) dan 7 keputusan bisnis (`BKC-DEC-128`–`134`).** Seluruhnya telah dipetakan secara lengkap ke vertical slice backend `BE-BKC-079` dan `BE-BKC-080`.

## 2. Jalur Gagal & Pengecualian yang Terpetakan

| Skenario Jalur Gagal | Skenario UAT / Kasus Bisnis | Aturan Validasi | Task Penjaga | Bukti Verifikasi |
| --- | --- | --- | --- | --- |
| Tender yang belum pernah `SUCCEEDED` (misal `PENDING` atau `FAILED`) dipicu `REVERSED` | Pembalikan tender tidak valid | `BIL-VAL-129` | ✅ `BE-BKC-079` | Sistem menolak memproses mutasi deposit atau pembatalan alokasi (`BIL-AT-156`, `UAT-BKC-87`) |
| Saldo deposit akun < nominal top-up yang dibalik dan seluruh alokasi telah dibalik sebelumnya | Defisit deposit tidak tertutup | `BIL-VAL-127` | ✅ `BE-BKC-079` | Sistem melempar exception bahwa saldo deposit tidak mencukupi untuk dibalik tanpa alokasi aktif |
| Gagal di tengah penulisan mutasi deposit atau pembaruan status invoice | Inkonsistensi data finansial | `BIL-VAL-131` | ✅ `BE-BKC-079` | Transaksi di-rollback atomik; saldo deposit dan status invoice tetap utuh (`BIL-AT-154`, `UAT-BKC-88`) |
| Pemicuan ulang pembalikan pada tender yang sudah berstatus `REVERSED` | Idempotency replay | `BIL-VAL-129` | ✅ `BE-BKC-079` | Sistem mengenali tender sudah `REVERSED` dan tidak menduplikasi pembalikan (`BIL-AT-155`) |
| Mutasi `RELEASE` pembatalan alokasi diterbitkan dengan `ReversesMovementId == null` | Ambiguitas mutasi di Finance | `BIL-VAL-132` | ✅ `BE-BKC-080` | Dilarang keras oleh arsitektur; verifikasi `ReversesMovementId` selalu terisi ID mutasi `ALLOCATION` (`BIL-AT-157`) |
| Mutasi `RELEASE` pembatalan alokasi diterbitkan secara agregat gelondongan multi-alokasi | Finance gagal memetakan alokasi | `BIL-VAL-132` | ✅ `BE-BKC-080` | Sistem menerbitkan 1 baris mutasi `RELEASE` terpisah untuk setiap alokasi yang dibatalkan (`BIL-AT-157`) |
| Mutasi `RELEASE` pembatalan alokasi dihitung masuk ke `totalRefunded` kasir | Selisih rekonsiliasi kas kasir | `BIL-VAL-133` | ✅ `BE-BKC-080` | Filter `ReversesMovementId == null` menjamin `totalRefunded` kasir tidak terdistorsi (`BIL-AT-158`) |

## 3. Keputusan Bisnis → Keputusan Arsitektur → Artefak & Task

| Keputusan Bisnis | Keputusan Arsitektur / Desain | Artefak Turunan | Task Terkait |
| --- | --- | --- | --- |
| `BKC-DEC-128` (Penarikan top-up mengurangi deposit tanpa saldo negatif) | Validasi `AvailableBalance >= 0` dan perhitungan defisit terhadap alokasi aktif | `02-backend-architecture.md`, `BIL-VALIDATION-1.5` | ✅ `BE-BKC-079` |
| `BKC-DEC-129` (Pembatalan alokasi tagihan berurut LIFO) | Kueri alokasi aktif `AllocatedAt DESC` dan penulisan alokasi kompensasi negatif bertaut `ReversesAllocationId` | `02-backend-architecture.md`, `BIL-STATE-1.5` | ✅ `BE-BKC-079` |
| `BKC-DEC-130` (Penyelarasan status invoice `CLOSED` → `FINAL`) | Pemanggilan `SyncClosureAsync` untuk setiap `InvoiceId` unik terdampak | `02-backend-architecture.md`, `BIL-STATE-1.5` | ✅ `BE-BKC-079` |
| `BKC-DEC-131` / `FIN-DEC-077` (Pencatatan mutasi ganda transparan `RELEASE` & `REVERSAL`) | Penerbitan baris `RELEASE` sebesar alokasi batal dan `REVERSAL` sebesar tender top-up pada `BilDepositMovement` | `02-backend-architecture.md`, `BIL-INTEGRATION-1.3` | ✅ `BE-BKC-079` |
| `BKC-DEC-132` (Opsi A: `ReversesMovementId` pada `RELEASE` pembatalan alokasi) | Kolom `ReversesMovementId` pada `BilDepositMovement` diisi ID mutasi `ALLOCATION` asal | `02-backend-architecture.md`, `contracts/integration-contract.md`, `contracts/validation-matrix.md` | ✅ `BE-BKC-080` |
| `BKC-DEC-133` (Granularitas 1-ke-1 per alokasi yang dibatalkan) | 1 baris mutasi `RELEASE` per alokasi batal di dalam loop LIFO; hapus mutasi gelondongan | `02-backend-architecture.md`, `flowcharts/pembalikan-tender-deposit.md`, `contracts/state-transition-matrix.md` | ✅ `BE-BKC-080` |
| `BKC-DEC-134` (Penyelarasan perhitungan deposit di `BillingDepositService`) | Filter `ReversesMovementId == null` pada `totalRefunded` dan `BalanceEffect = +Amount` pada statement | `02-backend-architecture.md`, `contracts/validation-matrix.md`, `testing/acceptance-test-matrix.md` | ✅ `BE-BKC-080` |

## 4. Yang Dibuka Gelombang Ini untuk Modul Lain

| Modul Konsumen | Task Konsumen | Kemampuan yang Dibuka | Kontrak Integrasi |
| --- | --- | --- | --- |
| **Finance Management** (`FIN-BP-001`) | `BE-FIN-047` | Intake fakta `DEPOSIT_MOVEMENT` dengan mutasi `RELEASE` berpenanda `ReversesMovementId` 1-ke-1 dan `REVERSAL` untuk penerbitan jurnal akuntansi pembalikan deposit dan piutang | `BIL-INT-018`, menutup blocker `FIN-OQ-034` dan `FIN-OQ-037` |

## 5. Status Gap, Pertanyaan, dan Wewenang Terpisah

| Butir | Status | Penjelasan & Pemilik |
| --- | :---: | --- |
| `FIN-OQ-034` (Blokir intake deposit reversal di Finance) | **DITUTUP** | `FIN-DEC-077`: Billing menerbitkan mutasi ganda `RELEASE` dan `REVERSAL` via `BIL-INT-018`. |
| `FIN-OQ-037` (Ambiguitas semantik mutasi `RELEASE` di Finance) | **DITUTUP** | `BKC-DEC-132`–`134` / `FIN-DEC-081`: Mutasi `RELEASE` pembatalan alokasi bertaut 1-ke-1 via `ReversesMovementId`. |
| Wewenang menulis source code | Terpisah | Wajib konfirmasi approval task per task sebelum builder menulis source code. |
| Otorisasi migration EF Core | Tidak berlaku | Nol migration pada seluruh cakupan `MVP-35`. |

## 6. Laporan Task Terverifikasi

| Task ID | Laporan | Status |
| --- | --- | :---: |
| `BE-BKC-079` | [BE-BKC-079.md](../task/report/backend/BE-BKC-079.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `BE-BKC-080` | [BE-BKC-080.md](../task/report/backend/BE-BKC-080.md) | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |




---

## Gelombang Revisi 2.3 — Penggantian Biaya Admin Rawat Jalan, Tautan Transfer, Backfill, Tinjauan Void Keliru

```yaml
blueprint_id: BIL-CASH-001
blueprint_revision: 2.3
blueprint_status: approved
approved_by: Pemilik modul Billing — 16 Oktober 2026 (blueprint-manifest.md approved_by_revision_2_3)
roadmap_wave: revisi-2.3
backend_source: 738e03a0
frontend_source: 8ad45262b
contract_versions: BIL-API-2.0, BIL-STATE-2.0, BIL-VALIDATION-2.0, BIL-INTEGRATION-1.8, BIL-PERMISSION-1.6, BIL-TEST-2.1, BIL-CALCULATION-1.0
```

| Requirement | Keputusan | Desain / kontrak | Backend | Frontend | Bukti verifikasi | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `FR-BKC-273`–`275` Tautan transfer IGD/poli | `BKC-DEC-155` | `BKC-DES-077`–`079`; `BIL-INT-021` | `BE-BKC-082` | — (nol perubahan layar) | `BIL-AT-189`–`195`, `201` | ✅ **Selesai (17 Oktober 2026)** |
| `FR-BKC-277` | `BKC-DEC-119` | `BKC-DES-081` | — | — | `BIL-AT-199`–`200` (dicabut) | **Superseded** — MUST NOT dikerjakan |
| `FR-BKC-278` Hentikan rekonsiliasi item, pratinjau bebas tulis | `BKC-DEC-119` | `BKC-DES-083`; `BIL-VAL-159` | `BE-BKC-081` | — | `BIL-AT-202`, `203` | ✅ **Selesai (17 Oktober 2026)** |
| `FR-BKC-279` Admin poli digantikan (tagihan terbuka) | `BKC-DEC-119`, `161`, `167` | `BKC-DES-084`; `BIL-VAL-126` penegasan kedua | `BE-BKC-084` ✅ | `FE-BKC-045` 🟡 | `BIL-AT-204`, `211`, `212`, `230`, `225` | 🟡 Backend ✅ 17 Oktober 2026; frontend `FE-BKC-045` 🟡 diturunkan 5 Des 2026: `npm run build` belum dijalankan ([Laporan FE-045](../task/report/frontend/FE-BKC-045.md)). Riwayat: ✅ 17 Oktober 2026 |
| `FR-BKC-280` Kredit admin di rawat inap | `BKC-DEC-119`, `167` | `BKC-DES-085`; `BIL-VAL-160` | `BE-BKC-084` ✅ (skema `BE-BKC-083` ✅) | `FE-BKC-045` 🟡 | `BIL-AT-205`–`207`, `226` | 🟡 Backend ✅ 17 Oktober 2026; frontend `FE-BKC-045` 🟡 diturunkan 5 Des 2026: `npm run build` belum dijalankan ([Laporan FE-045](../task/report/frontend/FE-BKC-045.md)). Riwayat: ✅ 17 Oktober 2026 |
| `FR-BKC-281` Sisa kredit jadi kredit refund | `BKC-DEC-164` | `BKC-DES-086` | `BE-BKC-085` ✅ (skema `BE-BKC-083` ✅) | `FE-BKC-045` 🟡 | `BIL-AT-209`, `210` | 🟡 Backend ✅ 17 Oktober 2026; frontend `FE-BKC-045` 🟡 diturunkan 5 Des 2026: `npm run build` belum dijalankan ([Laporan FE-045](../task/report/frontend/FE-BKC-045.md)). Riwayat: ✅ 17 Oktober 2026 |
| `FR-BKC-282` Hapus potongan `RANAP` berbasis tanggal | `BKC-DEC-161` | `BKC-DES-087` | `BE-BKC-084` | — | `BIL-AT-208`, `213` | ✅ **Selesai (17 Oktober 2026)** |
| `FR-BKC-283` Backfill transfer lama | `BKC-DEC-160`, `163` | `BKC-DES-088`; `BIL-INT-022` | `BE-BKC-086` ✅, `BE-BKC-087` ✅ | — | `BIL-AT-214`–`217` | ✅ **Selesai (17 Oktober 2026)** (Kode migrasi siap; eksekusi migrasi oleh DBA/pemilik DB) |
| `FR-BKC-284` Tinjauan void keliru | `BKC-DEC-158`, `162`, `165`, `166` | `BKC-DES-089`; `BIL-VAL-151`–`158`; `BIL-PERMISSION-1.6` | `BE-BKC-088` ✅ (skema `BE-BKC-083` ✅) | `FE-BKC-046` 🟡 | `BIL-AT-218`–`224`, `227` | 🟡 Backend ✅ 17 Oktober 2026; frontend `FE-BKC-046` 🟡 diturunkan 5 Des 2026: `npm run build` belum dijalankan dan kriteria layar belum terbukti ([Laporan FE-046](../task/report/frontend/FE-BKC-046.md)). Riwayat: ✅ 17 Oktober 2026 |
| `FR-BKC-285` Tampilan admin digantikan | `BKC-DEC-119`, `164` | `03-frontend-architecture.md` amendment `2.3` §2–3 | — | `FE-BKC-045` 🟡 | `BIL-AT-225`, `226` | 🟡 Frontend `FE-BKC-045` 🟡 diturunkan 5 Des 2026: `npm run build` belum dijalankan ([Laporan FE-045](../task/report/frontend/FE-BKC-045.md)). Riwayat: ✅ 17 Oktober 2026 |

### Gap dan catatan

| Butir | Keadaan |
| --- | --- |
| Requirement tanpa task | Tidak ada. Seluruh `FR-BKC-273`–`275` dan `278`–`285` punya task |
| Bukti verifikasi backend | Skenario `BIL-AT-*` diverifikasi lewat proses bisnis/runtime di PostgreSQL dev, sesuai `rules/backend/TEST_POLICY.md`. Tidak adanya automated test backend **bukan** gap |
| Pertanyaan terbuka yang tidak memblokir | `BKC-OQ-138` (aturan admin sekali per hari), `BKC-OQ-139` (instrumen koreksi pasca-tutup, Finance/AR), `BKC-OQ-140` (kredit refund di Finance intake), `BKC-OQ-141` (tinjau ulang `BKC-DEC-166`), `BKC-OQ-136` (jaminan transfer resmi, Registrasi/Rawat Inap) |
| Gerbang manusia | `{OTORISASI-MIG-1}` dan `{OTORISASI-MIG-2}` belum diberikan. Komunikasi tiga perubahan perilaku ke kasir sebelum `BE-BKC-084` dirilis |
| Tidak direncanakan di sini | `MVP-36`, `MVP-37` (gelombang tersendiri); `BKC-DES-092` (dicabut) |

---

## Gelombang Revisi 2.4 — Jasa Medis pada Item Tagihan (`MVP-38`)

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `2.4` · **approved** 26 Oktober 2026 |
| Contract version | `BIL-API-2.1`, `BIL-STATE-2.0`, `BIL-VALIDATION-2.1`, `BIL-INTEGRATION-1.9`, `BIL-PERMISSION-1.7`, `BIL-TEST-2.2`, `BIL-CALCULATION-1.0` |
| Source SHA | Backend `ecddd8f8` · Frontend `e2c17153b` |
| Hash masukan | `blueprint-manifest.md` `input_hashes_revision_2_4` |

| Requirement | Keputusan | Desain / kontrak | Task backend | Task frontend | Bukti (skenario) | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `FR-BKC-286` Kolom pelaksana dan jejak `DoctorShare` | `BKC-DEC-171`, `178` | `BKC-DES-097`; kamus data revisi `2.4` | `BE-BKC-089` | — | Model snapshot terverifikasi + berkas migration `20261026150000_AddBilInvoiceItemPerformerAndDoctorShareTrace.cs` | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-089.md)) |
| `FR-BKC-287` Port Medical Fee + implementasi bawaan | `BKC-DEC-169` | `BKC-DES-093`, `094`; `BIL-INT-023` | `BE-BKC-090` | — | `IBillingDoctorShareResolver.cs`, `NullBillingDoctorShareResolver.cs`, registrasi DI `TryAddScoped` | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-090.md)) |
| `FR-BKC-288` Entri kasir menerima pelaksana | `BKC-DEC-171`, `172`, `176`, `178` | `BKC-DES-099`, `102`, `103`; `BIL-VAL-161`..`166` | `BE-BKC-091` | `FE-BKC-047`, `FE-BKC-048` | `BIL-AT-237`, `238`, `239`, `245`, `248` | 🟡 `BE-BKC-091` source terpasang 5 Des 2026; build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-091.md)) |
| `FR-BKC-289` `DoctorShare` dari Medical Fee | `BKC-DEC-168`..`170`, `175`, `177` | `BKC-DES-095`, `096`, `100`, `101`; `BIL-INT-023`; `BIL-VAL-168` | `BE-BKC-092` | — | `BIL-AT-231`..`235`, `242`, `243`, `247` | 🟡 `BE-BKC-092` source terpasang 5 Des 2026; kriteria terpetakan ke kode, build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-092.md)) |
| `FR-BKC-290` Tidak menggabung dua pelaksana | `BKC-DEC-171` | `BKC-DES-098`; `BIL-VAL-167` | `BE-BKC-091` | `FE-BKC-048` | `BIL-AT-246` | 🟡 `BE-BKC-091` source terpasang 5 Des 2026; build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-091.md)) |
| `FR-BKC-291` Salinan item membawa kolom baru | `BKC-DEC-177` | `BKC-DES-101` | `BE-BKC-093` | — | `BIL-AT-244` | 🟡 `BE-BKC-093` source terpasang 5 Des 2026; build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-093.md)) |
| `FR-BKC-292` Respons dan audit | `BKC-DEC-169`, `171` | `BIL-API-2.1`; `BIL-PERMISSION-1.7` | `BE-BKC-091` (pelaksana), `BE-BKC-092` (asal nilai, audit) | `FE-BKC-049` | `BIL-AT-232`, `237` | 🟡 `BE-BKC-091` (bagian pelaksana) dan `BE-BKC-092` (asal nilai `doctorShareResolution`, audit `DoctorShareUnavailable`) source terpasang 5 Des 2026; build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-091.md), [Laporan](../task/report/backend/BE-BKC-092.md)) |
| `FR-BKC-293` Layar `BIL-SCR-46`..`48` | `BKC-DEC-171`, `172` | `03-frontend-architecture.md` amendment revisi `2.4` | — | `FE-BKC-047`, `048`, `049` | Uji manual + unit test frontend | 🟡 `FE-BKC-047`, `048`, `049` source terpasang 5 Des 2026; eslint 0 error, unit test `billing-charge-performer.test.mjs` 19/19, suite penuh tanpa kegagalan baru; uji manual NOT FEASIBLE; kriteria 2 `FE-BKC-048` (dua baris dua dokter) belum dibuktikan di layar ([Laporan 047](../task/report/frontend/FE-BKC-047.md), [Laporan 048](../task/report/frontend/FE-BKC-048.md), [Laporan 049](../task/report/frontend/FE-BKC-049.md)) |
| Kriteria tanpa FR khusus: `BKC-AC-121` (`BilApHandoff` tidak berubah), `BKC-AC-122` (diskon dokter) | `BKC-DEC-173`, `174` | `BIL-INT-023` "Titik sentuh yang tidak berubah" | Diverifikasi di dalam `BE-BKC-092` | — | `BIL-AT-240`, `241` | Tidak butuh perubahan kode; dicatat agar tidak hilang |
| `FR-BKC-294` Sumber klinis | `BKC-DEC-176` | `BIL-INT-025` | — | — | — | **`OPEN DECISION`** `BKC-OQ-148` — tidak direncanakan |

### Gap dan catatan

| Butir | Keadaan |
| --- | --- |
| Requirement tanpa task | Tidak ada untuk `FR-BKC-286`..`293`. `FR-BKC-294` sengaja tidak direncanakan |
| `BIL-AT-240`, `241` | Tidak punya task sendiri karena perilakunya tidak berubah; diverifikasi sebagai kriteria 8 `BE-BKC-092` |
| `BIL-AT-236` | Perilaku lama (`from-source` Rawat Jalan menolak domain klinis); diverifikasi sebagai regresi pada `BE-BKC-091` |
| Bukti verifikasi backend | Skenario `BIL-AT-*` diverifikasi lewat proses bisnis/runtime di PostgreSQL dev, sesuai `rules/backend/TEST_POLICY.md`. Tidak adanya automated test backend **bukan** gap |
| Gerbang manusia | `{OTORISASI-MIG-3}` belum diberikan |
| Dependency keluar | `BE-MDF-015` ← `BE-BKC-089`, `BE-BKC-091`; `BE-MDF-016` ← `BE-BKC-090` (bentuk task Medical Fee berubah menjadi implementasi port) |
| Pertanyaan terbuka yang tidak memblokir | `BKC-OQ-149`, `150`, `151` |

## Gelombang Revisi 2.4 (amandemen 9 Desember 2026) — Antarmuka Baca PPN Keluaran untuk Accounting

| Field | Nilai |
| --- | --- |
| Blueprint | `BIL-CASH-001` revisi `2.4` (tidak dinaikkan) |
| Contract version | `ACC-XMOD-0.8` (Lampiran A, `accounting/contracts/cross-module-contract.md` bagian 14); kontrak Billing yang ada tidak berubah |
| Source SHA | Backend `0fd66f63` |
| Keputusan | `BKC-DEC-179`..`182`, `A-BKC-PJK-01`; `BKC-OQ-152` (bagian ruas PPN pada serah terima, tidak memblokir) |

| Requirement | Keputusan | Desain / kontrak | Task backend | Task frontend | Bukti (skenario) | Status |
| --- | --- | --- | --- | --- | --- | --- |
| — (belum terdaftar) Gerbang PPN: hanya non-rawat inap, masa tanpa invoice → daftar kosong | `BKC-DEC-179`; `BKC-AC-127` | Lampiran A 14.3, 14.7 | `BE-BKC-094` | — | Penelusuran contoh Rp 200.000 + PPN Rp 22.000 (rawat jalan ada baris, rawat inap tidak) | Belum dikerjakan; ⛔ menunggu `{ACC-LAMPIRAN-A}` dan `PAY-BE-28` |
| — (belum terdaftar) Faktur di luar Quilvian | `BKC-DEC-180`; `BKC-AC-128` | Lampiran A 14.3 butir 10, 14.6 | `BE-BKC-094` | — | Verifikasi kontrak (alasan baku) | Belum dikerjakan |
| — (belum terdaftar) Pengakuan saat tagihan final, masa mengikuti tanggal final | `BKC-DEC-181` | Lampiran A 14.3 | `BE-BKC-094` | — | Contoh Rp 300.000 + PPN Rp 33.000 final 3 Agustus 2027 → masa Agustus | Belum dikerjakan |
| — (belum terdaftar) Jadwal antarmuka baca satu task, sesudah Finance-1 dan Payroll-1 | `BKC-DEC-182` | Grafik dependency roadmap | `BE-BKC-094` | — | Struktur task | Kartu ditulis 9 Desember 2026 |

### Gap dan catatan

| Butir | Keadaan |
| --- | --- |
| Requirement tanpa task | Tidak ada requirement `FR-BKC` bernomor untuk antarmuka ini; jejak lewat keputusan dan `BKC-AC-127`, `128`. Pendaftaran `FR-BKC` milik amandemen blueprint dan tidak dikarang di sini |
| Tautan jurnal (butir 11) | Dikirim kosong beralasan "belum ada kejadian akuntansi"; terisi setelah slice kejadian pajak Finance (`FIN-OQ-156`) dan keputusan `BKC-OQ-152` |
| Bukti verifikasi backend | QBE, review diff, build atas instruksi pemilik, verifikasi kontrak, verifikasi proses bisnis; tidak ada automated test (`rules/backend/TEST_POLICY.md`) |
| Gerbang | `{ACC-LAMPIRAN-A}` (berkas interface belum masuk ke source Accounting); urutan keputusan `PAY-BE-28` |
| Migration | Tidak ada |
| Keputusan terbuka di risiko task | Penentuan badan hukum bila kelak lebih dari satu; tagihan `SETTLED_BY_WRITE_OFF` dan tagihan dikoreksi sesudah final; DPP/tarif pada snapshot lama |
