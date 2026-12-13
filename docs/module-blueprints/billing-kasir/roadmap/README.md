# Roadmap Delivery — Billing dan Kasir

Blueprint `BIL-CASH-001 revision 0.4` telah disetujui pada 20 Agustus 2026; revision `0.5` (amendment `BKC-DEC-059`–`062`, form "Buat Invoice Manual (Testing)" berbasis katalog tarif + coverage per item) disetujui 2 September 2026. **Revision `0.8` (mencakup amendment 3 dan 4 September 2026, sampai `BKC-DES-025`) disetujui 4 September 2026** — Product/Domain Owner mengunci keenam dokumen kontrak turunannya. Hanya revision `0.9` (`BKC-DES-026`/`027`, perluasan perutean jalur `NotCovered`) yang masih `draft`.

Roadmap ini berada pada **revision `2`** (4 September 2026) dan berstatus `DRAFT_FORWARD_TEST`: urutan dan task sudah dapat ditinjau, tetapi **belum memberi wewenang menulis source**. Setiap builder hanya boleh menjalankan satu task yang kemudian disetujui secara eksplisit. Revision `1` memuat `BKC-PH-001` sampai `BKC-PH-008`; revision `2` menambahkan `BKC-PH-009` sampai `BKC-PH-015`.

## Fase

| Phase | Outcome | Backend | Frontend | Dependency | Status |
| --- | --- | --- | --- | --- | --- |
| `BKC-PH-001` | Fondasi dapat diuji | `BE-BKC-001` | — | Blueprint approved | `READY_FOR_TASK_APPROVAL` |
| `BKC-PH-002` | Policy finansial dapat dikelola | `BE-BKC-002`–`004` | `FE-BKC-002` | PH-001 | `PLANNED` |
| `BKC-PH-003` | Charge menjadi running invoice yang benar | `BE-BKC-005`–`008` | `FE-BKC-001`,`003`,`004` | PH-001/002 | `PLANNED` |
| `BKC-PH-004` | Deposit dan split payment berjalan | `BE-BKC-009`–`011` | `FE-BKC-005`,`006` | PH-003 | `PLANNED` |
| `BKC-PH-005` | Shift dan exception finansial terkontrol | `BE-BKC-012`–`014` | `FE-BKC-007`,`008` | PH-004 | `PLANNED` |
| `BKC-PH-006` | Finalisasi menghasilkan AR/AP idempotent | `BE-BKC-015`,`016` | `FE-BKC-009` | PH-003–005 | `PLANNED` |
| `BKC-PH-007` | Bukti lintas-slice dan hardening lengkap | `BE-BKC-017` | `FE-BKC-010` | Semua slice | `PLANNED` |
| `BKC-PH-008` | Entri manual katalog tarif + coverage per item (form "Buat Invoice Manual (Testing)") — `BKC-DEC-059`–`062` | `BE-BKC-018`–`021` | `FE-BKC-014`–`016` | Blueprint `0.5 approved` (2 Sep 2026) | `READY_FOR_TASK_APPROVAL` |
| `BKC-PH-009` | Rupiah tanggungan penjamin per baris biaya (`MVP-4`, `EPIC BKC-04`) | `BE-BKC-022` | — | Tidak ada | **`READY_FOR_TASK_APPROVAL`** |
| `BKC-PH-010` | Lembar "Invoice Asuransi" — endpoint dan tab (`MVP-5`/`MVP-6`, `EPIC BKC-05`) | `BE-BKC-023` | `FE-BKC-018` | `BKC-PH-009`; `BKC-GATE-03` | `BLOCKED` |
| `BKC-PH-011` | Tanggungan tanpa nominal menggantung dan anomali data penjamin (`MVP-7`, `EPIC BKC-06`/`BKC-07`) | `BE-BKC-024`, `BE-BKC-025` | — | Tidak ada | **`READY_FOR_TASK_APPROVAL`** |
| `BKC-PH-012` | Verifikasi gerbang PPN rawat inap versus rawat jalan (`MVP-8`, `EPIC BKC-08`) | `BE-BKC-026` | — | Tidak ada | **`READY`** |
| `BKC-PH-013` | Menu Pembayaran menjumlah dan menampilkan anomali (`MVP-9`) | — | `FE-BKC-019`, `FE-BKC-020` | `BKC-PH-011`, `BKC-PH-014` terverifikasi hidup | `BLOCKED` |
| `BKC-PH-014` | Penanggungan selisih yang tidak dapat ditagihkan (`MVP-11`/`MVP-12`, `EPIC BKC-09`) | `BE-BKC-027`–`029` | `FE-BKC-021` | `BKC-PH-011` **selesai lebih dulu** (sequencing, bukan gerbang) | `BLOCKED` |
| `BKC-PH-015` | Perluasan perutean jalur `NotCovered`, data induk PPN, dan regresi penutup | `BE-BKC-030`–`032` | — | `BKC-PH-014`; `BKC-GATE-06` | `BLOCKED`, kecuali `BE-BKC-031` yang **`READY`** — **status usang, lihat § Amendment 7 September 2026: `BE-BKC-030`–`032` sudah `DONE` per `backend-roadmap.md` § 3** |
| `BKC-PH-016` | Dokumen Kasir: tab "Invoice Asuransi" dibangun ulang dari nol (laporan lama tidak dapat dipercaya), dan penyelarasan Struk Pasien terhadap referensi staging (`BLOCKED` penuh) | `BE-BKC-023` (sudah ada di source, verifikasi ulang saja) | `FE-BKC-018` (dibuka ulang), `FE-BKC-022` (baru, `BLOCKED` penuh) | `BKC-PH-010` (superseded) | `READY_FOR_TASK_APPROVAL` untuk `FE-BKC-018`; `FE-BKC-022` **`BLOCKED` penuh** — lihat `frontend-roadmap.md` § Amendment 7 September 2026 |
| `BKC-PH-017` | **Rumpun baru — Petty Cash.** Fondasi skema, penomoran, dan data induk kategori (`MVP-13`) | `BE-BKC-033`–`035` | — | Blueprint revisi `1.0 approved`; `PC-OQ-003` non-blocking (lihat catatan task) | **`READY_FOR_TASK_APPROVAL`** |
| `BKC-PH-018` | **Rumpun baru — Petty Cash.** Kolam anggaran, siklus hidup voucher penuh, dan hardening lintas-slice (`MVP-14`) | `BE-BKC-036`–`038` | — | `BKC-PH-017` selesai dan terverifikasi | **`READY_FOR_TASK_APPROVAL`** |
| `BKC-PH-019` | **Rumpun baru — Petty Cash.** Layar monitoring, Buat Voucher, Bukti Nota, detail voucher, Anggaran Kas Kecil, dan Kategori Petty Cash (`MVP-15`) | — | `FE-BKC-023`–`027` | `BKC-PH-018` selesai dan terverifikasi (sequencing, bukan gerbang) | **`READY_FOR_TASK_APPROVAL`** |
| `BKC-PH-020` | Deposit rawat inap terikat episode — permintaan `RWI-BP-001` lewat `RWI-DEC-093`–`096`. Semula `BKC-PH-009`/`BE-BKC-022`,`023`, dinomori ulang 9 September 2026 karena bentrok dengan gelombang 4 September | `BE-BKC-039` (✅ Selesai), `BE-BKC-040` (✅ Selesai) | — (layar ada di Rawat Inap) | `BKC-PH-004` | ✅ `Selesai` (`BE-BKC-039` dan `BE-BKC-040` selesai 2026-09-09) |
| `BKC-PH-021` | Integrasi Rawat Inap ↔ Billing Management Core (`MVP-28`) | `BE-BKC-071`–`076` | — | Blueprint 1.5 approved (24 Sep 2026) | ✅ `SELESAI` (`BE-BKC-071`–`076` selesai 24 Sep 2026) |
| `BKC-PH-022` | Antarmuka Kasir & Handoff Rawat Inap (`MVP-29`) | — | `FE-BKC-041`–`042` | `BKC-PH-021` selesai | ✅ `Selesai` (`FE-BKC-041`, `FE-BKC-042` ✅ Selesai) |
| `BKC-PH-023` | **Revisi UI Billing.** Perbaikan logika backend `suggestedBillingStatus` & field `TransactionDate` (`MVP-30`) | `BE-BUI-001`, `BE-BUI-002` | — | Arsitektur `BUI-DES-001`/`002` disetujui 25 Sep 2026 | ✅ `SELESAI` (`BE-BUI-001`, `BE-BUI-002` selesai 25 Sep 2026) |
| `BKC-PH-024` | **Revisi UI Billing.** Filter/default Billing, label Obat, card compact, pindah tombol aksi (`MVP-31`) | — | `FE-BUI-001`–`004` | Tidak ada | ✅ `SELESAI` (`FE-BUI-001`–`004` selesai 25 Sep 2026) |
| `BKC-PH-025` | **Revisi UI Billing.** Perbandingan asuransi & payment method (`MVP-32`) | — | `FE-BUI-005`, `FE-BUI-006` | Selesai penuh | ✅ `SELESAI` (`FE-BUI-005`, `FE-BUI-006` selesai 25 Sep 2026) |
| `BKC-PH-026` | **Revisi UI Billing.** Modal Ajukan Refund dua sumber (`MVP-33`) | — | `FE-BUI-007` | Selesai penuh | ✅ `SELESAI` (`FE-BUI-007` selesai 25 Sep 2026) |
| `BKC-PH-027` | **Shift Kasir.** Blocking selisih kas belum direview dan status tindak lanjut (`MVP-34`) | `BE-BKC-077`, `BE-BKC-078` | `FE-BKC-043`, `FE-BKC-044` | Blueprint revisi `1.7 draft` (`BKC-DEC-123`–`127` approved 25 Sep 2026) | ✅ `SELESAI` (`BE-BKC-077`/`078`, `FE-BKC-043`/`044` selesai 25 Sep 2026) |
| `BKC-PH-028` | **Pembalikan Tender Top-Up Deposit dan Alokasi Tagihan** (`MVP-35`) | `BE-BKC-079`, `BE-BKC-080` | — (Nol UI) | Blueprint revisi `1.8` (`BKC-DEC-128`–`134` approved 28–29 Sep 2026) | ✅ `SELESAI` (`BE-BKC-079`, `BE-BKC-080` selesai 29 Sep 2026) |

## Amendment 7 September 2026 — Koreksi revisi blueprint, verifikasi ulang FE-BKC-018, dan cakupan Struk Pasien

```yaml
roadmap_revision: 3
roadmap_status: DRAFT_FORWARD_TEST
blueprint_revision_dibaca_top_level: 0.8 (field `revision` pada blueprint-manifest.md)
blueprint_revision_dibaca_narasi: 0.9 (BKC-DES-026/027, BKC-GATE-06 ditutup 5 September 2026 — lihat isi manifest sendiri § "Catatan revisi 0.7" dan `contract_versions.api`/`testing`)
frontend_branch_diperiksa: QuilvianIntegrationFrontend (checked out saat sesi ini; HEAD `12f9242ce`)
frontend_branch_disebut_laporan_lama: yasmina (tidak checked out saat sesi ini; tip `699935230`, sudah ter-merge ke `QuilvianIntegrationFrontend`)
```

**Ketidaksesuaian revisi manifest — dikonfirmasi nyata, BUKAN temuan baru.** `blueprint-manifest.md`
field `revision: 0.8` tidak pernah dinaikkan menjadi `0.9`, padahal badan dokumen yang sama
(`contract_versions.api`/`testing`, `artifact_hashes_note`, dan bagian "Catatan revisi 0.7") sudah
menyatakan `BKC-DES-026`–`027` **approved** 5 September 2026 dan `BKC-GATE-06` **tertutup**. Ini
sudah dicatat sebelumnya sebagai `BKC-GAP-03` pada `requirement-traceability.md` § 3 (koreksi:
"Perbarui manifest ke revisi 0.9 beserta hash artefaknya") — **masih terbuka**, belum ada perbaikan
sejak dicatat. Isi revisi `0.9` (perluasan perutean jalur `NotCovered` ke mekanisme write-off,
`BE-BKC-030`) **tidak bersinggungan** dengan tab "Invoice Asuransi" maupun Struk Pasien — keduanya
domain terpisah (residual/write-off vs dokumen cetak). Karena itu `BKC-GAP-03` **tidak memblokir**
perencanaan pada fase ini; ia tetap dicatat sebagai utang dokumentasi milik `/manage-module-blueprint`.

**Temuan baru: laporan tracked `FE-BKC-018` tidak dapat dipercaya.** Laporan
`task/report/frontend/FE-BKC-018.md` menyatakan tab "Invoice Asuransi" **source selesai**,
`lint:errors`/`test:unit`/`build` **lulus** 6 September 2026, dengan delapan berkas
diubah/ditambah. Verifikasi langsung pada repository frontend sesi ini (branch `QuilvianIntegrationFrontend`,
juga diperiksa di branch `yasmina` yang disebut laporan) menemukan **nol** jejak: tidak ada berkas
`invoice-asuransi-document.jsx`, tidak ada string `INVOICE_ASURANSI`/`insuranceInvoiceDocument` di
mana pun pada `src/`, `git log`/`git reflog`/`git stash list` tidak menemukan commit maupun stash
yang berisi perubahan ini. Laporan itu sendiri mencatat status "**Belum di-commit**" — kombinasi
"belum di-commit" dan "tidak ada di working tree maupun reflog/stash mana pun" berarti pekerjaan itu
**hilang** (working tree tempat ia ditulis sudah tidak dapat ditemukan), bukan sekadar belum
disinkronkan. Detail lengkap dan bukti grep ada di `frontend-roadmap.md` § Amendment 7 September
2026 dan `requirement-traceability.md` § Amendment 7 September 2026 (`BKC-GAP-08`).

Backend pasangannya, `BE-BKC-023` (endpoint `GET .../invoices/{id}/insurance-invoice-document`),
**terkonfirmasi ADA** pada source backend saat ini (`BillingInvoicesController.cs` baris 303) —
tidak terdampak masalah yang sama. Registrasi DI (`BillingInsuranceInvoiceDocumentService`) yang
sempat hilang dan menyebabkan `InvalidOperationException` pada seluruh `BillingInvoicesController`
sudah diperbaiki di luar sesi perencanaan ini (dilaporkan pemilik task, tidak didiagnosis ulang di
sini).

**Keputusan scope untuk gelombang ini**:

1. `FE-BKC-018` **dibuka ulang** dengan ID yang sama (bukan ID baru) — statusnya diturunkan dari
   "selesai" menjadi belum dikerjakan sama sekali untuk tujuan perencanaan, sesuai
   `status-task-roadmap.md` § 5 ("menurunkan status juga wajib"). Acceptance criteria dan kontrak
   pada roadmap ini **tidak berubah** — backend (`BE-BKC-023`) sudah siap, sehingga task ini
   `READY_FOR_TASK_APPROVAL` untuk dieksekusi dari nol oleh `build-module-frontend`.
2. `FE-BKC-022` (**baru**) menampung permintaan penyelarasan Struk Pasien terhadap referensi
   staging (`staging.quilvian-mmchospital.com`). Setelah dicocokkan satu per satu terhadap
   `00-interview-decisions.md`, **tidak satu pun** dari empat elemen visual staging punya
   keputusan bisnis yang mengikat penempatannya di Struk Pasien — task ini karena itu **`BLOCKED`
   secara penuh**, bukan sebagian, sampai `/grill-me` menutup gapnya. Rinciannya ada di
   `frontend-roadmap.md` § Amendment 7 September 2026.

## Roadmap revision `2` — gelombang `MVP-4` sampai `MVP-12`

Revision `2` (4 September 2026) menambahkan `BKC-PH-009` sampai `BKC-PH-015` di atas, yaitu
sebelas task backend (`BE-BKC-022`–`032`) dan empat task frontend (`FE-BKC-018`–`021`). Isinya
menurunkan amendment blueprint 3 dan 4 September 2026 — dokumen "Invoice Asuransi", pembagian
tanggungan penjamin, anomali data pendaftaran, gerbang PPN, dan penanggungan selisih yang tidak
dapat ditagihkan.

**Diperbarui 4 September 2026 — kontrak dikunci.** Semula sepuluh dari sebelas task backend dan
keempat task frontend berstatus `BLOCKED`. Urutan yang terjadi: `/qv-trace` dijalankan terhadap
`HEAD` `fd4a605` dan menemukan sebagian besar pekerjaan sudah selesai lewat task ad-hoc di luar
roadmap; pemilik menjawab tiga pertanyaan penutup soal PPN rawat inap dan limit bulanan; lalu
**Product/Domain Owner (wewenang ganda Finance/AR) mengunci keenam dokumen kontrak**, menutup
`BKC-GATE-01`. Hasilnya: **empat task backend kini `READY_FOR_TASK_APPROVAL` tanpa satu gerbang
pun** (`BE-BKC-022`, `024`, `026`, `031`); lima task lain hanya menunggu task pendahulunya selesai
(sequencing, bukan gerbang governance).

Yang masih tertahan gerbang sungguhan tinggal dua: `BKC-GATE-03` (Security, hanya
`BE-BKC-023`/`FE-BKC-018`) dan `BKC-GATE-06` (revisi `0.9`, hanya `BE-BKC-030`). `BKC-GATE-05`
(MCU/telemedicine/OTC) turun menjadi syarat aktivasi, bukan syarat roadmap.

**Kontrak dikunci bukan wewenang tulis.** Setiap task tetap menunggu approval task tersendiri dan
konfirmasi `TASK MODE: BACKEND`/`FRONTEND` beserta cabang kerja (`BKC-GATE-09`) sebelum satu baris
source pun ditulis — sesuai § Aturan eksekusi di bawah.

**Riwayat koreksi.** Tiga putaran koreksi berturut-turut pada roadmap ini — penutupan
`BKC-GATE-07` (working tree ternyata sudah ter-commit), penutupan `BKC-GATE-02` (`/qv-trace`
dijalankan), jawaban pemilik yang menutup `BKC-GATE-04`/menurunkan `BKC-GATE-05`, dan akhirnya
penutupan `BKC-GATE-01` (kontrak dikunci) — ada di [backend-roadmap.md](./backend-roadmap.md)
§ 4 dan § 5, serta [01-existing-capability-map.md](../01-existing-capability-map.md) § 17.

Rincian gerbang, urutan gelombang, dan alasan tiap dependency ada di
[backend-roadmap.md](./backend-roadmap.md) § Amendment 4 September 2026 dan
[requirement-traceability.md](./requirement-traceability.md) § Amendment 4 September 2026.

## Aturan eksekusi

1. Task backend dan frontend tetap terpisah.
2. Migration **boleh digenerasikan** hanya bila disebut dalam scope task backend yang disetujui. Migration tidak boleh dijalankan ke database tanpa otorisasi terpisah.
3. Setiap backend task menjalankan QBE preflight dari `AGENTS.md`, engineering contract, registry prefix, dan aturan `.codex` yang berlaku saat eksekusi.
4. Frontend task menunggu governance frontend tersedia; pilihan visual yang tidak mengubah kontrak tetap `DEV_DISCRETION`.
5. Task berstatus `DONE` hanya setelah bukti acceptance yang ditetapkan benar-benar tersedia.

Dokumen: [backend](./backend-roadmap.md), [frontend](./frontend-roadmap.md), dan [traceability](./requirement-traceability.md).

## Amendment 7 September 2026 (kedua) — Rumpun baru: Petty Cash (Voucher Kas Kecil)

Blueprint `BIL-CASH-001` naik ke **revisi `1.0`** (7 September 2026), disetujui `Product/Domain
Owner` lewat `PC-DEC-001`–`015` (`00-interview-decisions.md`) dan `PC-DES-001`–`014`
(`02-backend-architecture.md`/`03-frontend-architecture.md`). Revisi `1.0` adalah pass desain
**penuh untuk satu rumpun baru** — Petty Cash — bukan amendment atas rumpun yang sudah ada, dan
**tidak menyentuh** satu pun file, tabel, atau kontrak milik rumpun `billing-kasir` sebelumnya
(revisi 0.6–0.9: Invoice Asuransi, PPN/coverage subtotal, write-off routing, Struk Pasien).

**Cakupan pass perencanaan ini dibatasi khusus pada Petty Cash.** Rumpun-rumpun lain memiliki
roadmap revisi `3` yang sudah ada di atas (`FE-BKC-018` dibuka ulang, `FE-BKC-022` `BLOCKED`
penuh, dst.) dan **tidak diubah maupun dinilai ulang** oleh pass ini — `blueprint-manifest.md`
menandai bukti as-is rumpun tersebut sebagai stale terhadap SHA `dd31bc9` dan menuntut
`trace-existing-capabilities` impact scan penuh sebelum `plan-module-delivery` dapat aman
merencanakan ulang mereka. Petty Cash **tidak menunggu** scan itu — manifest mengonfirmasi
eksplisit bahwa rumpun ini tidak bersinggungan dengan satu pun berkas yang dirancang
rumpun-rumpun tersebut.

**Enam task backend baru** (`BE-BKC-033`–`038`, `backend-roadmap.md` § Amendment 7 September 2026
kedua) dan **lima task frontend baru** (`FE-BKC-023`–`027`, `frontend-roadmap.md` § Amendment yang
sama) — seluruhnya **`READY_FOR_TASK_APPROVAL`**, dua gelombang backend (`MVP-13` fondasi,
`MVP-14` alur pertama) diikuti satu gelombang frontend (`MVP-15`). Tidak ada satu pun task yang
`BLOCKED` — blueprint ini tidak melahirkan satu pun pertanyaan terbuka bertanda memblokir.

Satu prasyarat non-blocking tersisa: **`PC-OQ-003`** (baris registry kepemilikan modul untuk
folder `PettyCash/`, `QBE-MOD-003`) dicatat sebagai dependency tingkat task pada `BE-BKC-033` —
task yang menulis berkas model persisted pertama — bukan sebagai roadmap blocker. Ia menahan
langkah pertama `build-module-backend`, bukan approval perencanaan ini.

Rincian lengkap: [backend § Amendment 7 September 2026 (kedua)](./backend-roadmap.md), [frontend §
Amendment 7 September 2026 (kedua)](./frontend-roadmap.md), dan [traceability § Amendment 7
September 2026 (kedua)](./requirement-traceability.md).

---

## Amendment 18 September 2026 — `roadmap_revision: 3`, gelombang `MVP-24`–`MVP-25`

`status: DRAFT_FORWARD_TEST` · blueprint revisi `1.3` **approved** (`BKC-DEC-105`) · backend SHA `21b47331` · frontend SHA `1f2f2c93c`.

Enam task backend (`BE-BKC-060`–`BE-BKC-065`) dan satu task frontend (`FE-BKC-039`) untuk menutup gap `FINAL`→`CLOSED`: tagihan yang sudah dibayar lunas selama ini macet di `Final` selamanya, dan — bagian yang lebih mahal — koreksi tagihan yang diposting sesudahnya gagal menjadi koreksi piutang tanpa galat maupun log.

| Gelombang MVP | Task | Keadaan |
| --- | --- | --- |
| `MVP-24` | `BE-BKC-060`, `BE-BKC-061`, `BE-BKC-062`, `BE-BKC-063`, `FE-BKC-039` | Siap dikerjakan — nol gerbang |
| `MVP-25` | `BE-BKC-064`, `BE-BKC-065` | ⛔ Tertahan wewenang baca database dan otorisasi migration. Bukan blocker teknis, dan tidak menahan `MVP-24` |

**Nol perubahan skema pada seluruh gelombang ini**: tidak ada tabel, kolom, index, endpoint, butir hak akses, maupun master data baru. Satu berkas service baru, enam titik pemanggilan pada service yang sudah ada, satu penjaga diperluas satu baris, dua salinan rumus dikonsolidasi menjadi satu, dan satu migration yang isinya hanya `UPDATE` data.

**Dua prasyarat non-blocking** dicatat sebagai gerbang tingkat task, bukan roadmap blocker: wewenang baca database untuk dry-run (`BE-BKC-064`) dan otorisasi migration (`BE-BKC-065`). Keduanya menahan langkah pertama `build-module-backend` pada task itu saja.

**Satu peringatan yang berlaku lintas task.** Cacat yang diperbaiki berbentuk "tidak terjadi apa-apa". Verifikasi yang hanya membuktikan ketiadaan galat akan lulus bahkan bila tidak ada satu baris pun yang benar diperbaiki — setiap bukti karena itu **MUST** berbentuk positif: baris yang **ada**, status yang **berpindah**, kolom yang **terisi**.

Rincian lengkap: [backend § Amendment 18 September 2026](./backend-roadmap.md), [frontend § Amendment 18 September 2026](./frontend-roadmap.md), dan [traceability § Amendment 18 September 2026](./requirement-traceability.md).

---

## Amendment 24 September 2026 — `roadmap_revision: 5`, gelombang `MVP-28`–`MVP-29`

`status: DRAFT_FORWARD_TEST` · blueprint revisi `1.5` · backend baseline SHA `dcb9c88e` · frontend baseline SHA `fdebb9059`.

Enam task backend (`BE-BKC-071`–`BE-BKC-076`) dan dua task frontend (`FE-BKC-041`–`FE-BKC-042`) untuk mengintegrasikan Modul Rawat Inap dengan Billing Management (Pass B), menyelesaikan gap arsitektur penentuan kelayakan pemulangan finansial (*Inpatient Financial Clearance*), perhitungan sewa kamar bertingkat & pro-rata menit, biaya administrasi rawat inap 7% cap Rp6.000.000, serta penegakan Auto-Reblock seketika saat tagihan susulan tiba.

| Gelombang MVP | Task | Keadaan |
| --- | --- | --- |
| `MVP-28` | `BE-BKC-071`, `BE-BKC-072`, `BE-BKC-073`, `BE-BKC-074`, `BE-BKC-075`, `BE-BKC-076` | Siap approval task — terbagi 4 gelombang eksekusi berurutan bebas siklus |
| `MVP-29` | `FE-BKC-041`, `FE-BKC-042` | `FE-BKC-041` ✅ Selesai (kode, unit test, build PASS, diverifikasi penuh); `FE-BKC-042` ✅ Selesai (kode, unit test, build PASS, diverifikasi penuh) |

**Aturan Eksekusi Khusus:**
1. Eksekusi migration EF Core `AddInpatientBillingIntegrationAndClearanceHandoff` pada `BE-BKC-071` membutuhkan otorisasi terpisah sesuai aturan keselamatan basis data.
2. `PatientBillingSummaryService` dibebaskan dari ketergantungan lama ke `InpFinancialClearance`. Billing menjadi *Single Source of Truth* kelayakan pemulangan melalui tabel baru `BilInpatientClearanceHandoff`.
3. Auto-Reblock dijalankan atomik di dalam transaksi intake tagihan susulan; tagihan susulan setelah invoice `CLOSED` ditolak mutlak oleh sistem (`BIL-VAL-127`), kecuali dibuka melalui otorisasi Supervisor Kasir (`BKC-DEC-120`).

Rincian lengkap: [backend § Gelombang MVP-28](./backend-roadmap.md), [frontend § Gelombang MVP-29](./frontend-roadmap.md), dan [traceability § Gelombang MVP-28 dan MVP-29](./requirement-traceability.md).

---

## Amendment 24 September 2026 (kedua) — `roadmap_revision: 6`, gelombang `MVP-30`–`MVP-33`

`status: DRAFT_FORWARD_TEST` · blueprint revisi `1.6` · backend baseline SHA `505d8d78` ·
frontend baseline SHA `b3f45db7b`.

Dua task backend (`BE-BUI-001`, `BE-BUI-002`) dan tujuh task frontend (`FE-BUI-001`–`007`) untuk
revisi UI Billing yang diminta langsung Product/Domain Owner: filter/default layar Billing,
penggantian label "Drug" → "Obat / Medicine", penyaringan perbandingan asuransi, payment method
satu baris horizontal, perbaikan default status tagihan, card compact, upload memo dokter
(validasi saja), penghapusan refundable credit lama, modal Ajukan Refund dua sumber, dan
pemindahan tombol aksi ke Riwayat Pembayaran.

| Gelombang MVP | Task | Keadaan |
| --- | --- | --- |
| `MVP-30` | `BE-BUI-001`, `BE-BUI-002` | ✅ `SELESAI PENUH` (Approval arsitektur `BUI-DES-001`/`002` disahkan 25 Sep 2026, source & build diverifikasi) |
| `MVP-31` | `FE-BUI-001`, `FE-BUI-002`, `FE-BUI-003`, `FE-BUI-004` | ✅ `SELESAI PENUH` (`FE-BUI-001`–`004` selesai dan diverifikasi 25 Sep 2026) |
| `MVP-32` | `FE-BUI-005`, `FE-BUI-006` | ✅ `SELESAI PENUH` (`FE-BUI-005` & `FE-BUI-006` selesai 25 Sep 2026) |
| `MVP-33` | `FE-BUI-007` | ✅ `SELESAI PENUH` (`FE-BUI-007` selesai 25 Sep 2026) |

**Temuan paling penting pass ini, dari `/trace-existing-capabilities`:** dua dari tiga belas
keputusan bisnis (`BUI-DEC-005` exclude asuransi aktif, `BUI-DEC-012` refund dua sumber) ternyata
**sudah sepenuhnya dibangun backend** sebelum permintaan ini diajukan — frontend yang belum
mengejar, bukan backend yang kurang. Satu conflict nyata ditemukan dan ditutup pada hari yang
sama: aturan default status tagihan yang **sedang berjalan** di `BillingPayerEditService.cs:145`
("satu item cukup") berbeda dari yang dikehendaki owner ("seluruh item harus tercover") pada
kasus coverage sebagian — ditutup `BUI-DEC-014`, menghasilkan `BE-BUI-001`.

**Nol migration pada seluruh revisi ini.** Satu-satunya perubahan backend: perbaikan kondisi
(`BE-BUI-001`) dan satu field response aditif bersumber kolom yang sudah ada
(`BE-BUI-002`, `item.CreateDateTime`).

**Dua functional requirement sengaja di luar seluruh gelombang, bukan coverage gap:**
`FR-BUI-009` (Catatan Penting — `BUI-CQ-05`, lintas bounded context, di luar wewenang desain
Billing) dan `FR-BUI-010` (endpoint upload memo dokter — `BUI-CQ-06`; menyalakan validasi wajib
tanpa endpoint akan **mengunci alur pengajuan diskon dokter yang sedang berjalan**). Keduanya
`OPEN DECISION` pada `04-prd-to-mvp.md` amendment revisi 1.6 dan **MUST NOT** dipaksakan menjadi
task sampai closure question-nya terjawab.

**Satu koreksi dibuat saat penyusunan roadmap ini**, dicatat apa adanya: pass desain sebelumnya
sempat menempatkan `FR-BUI-011` (hapus refundable credit lama) pada gelombang yang independen
dari backend, padahal `03-frontend-architecture.md` bagian 9.1 eksplisit menyatakan penghapusan
itu **bagian dari** penggantian modal refund oleh `FR-BUI-012` (yang bergantung `BE-BUI-002`).
`04-prd-to-mvp.md` diperbaiki memindahkan `FR-BUI-011` ke `MVP-33` bersama `FR-BUI-012` sebelum
roadmap ini ditulis, supaya keduanya tidak dikerjakan terpisah lalu ditemukan bentrok belakangan.

Rincian lengkap: [backend § Gelombang MVP-30](./backend-roadmap.md), [frontend § Gelombang
MVP-31–33](./frontend-roadmap.md), dan [traceability § Gelombang MVP-30 s.d.
MVP-33](./requirement-traceability.md).

---

## Amendment 25 September 2026 — Shift Kasir: Blocking Selisih Kas dan Status Tindak Lanjut

```yaml
roadmap_revision: 4
roadmap_status: DRAFT_FORWARD_TEST
blueprint_id: BIL-CASH-001
blueprint_revision: 1.7 (draft)
approved_decisions: [BKC-DEC-123, BKC-DEC-124, BKC-DEC-125, BKC-DEC-126, BKC-DEC-127]
approved_by: Yasmin (25 September 2026)
backend_baseline_sha: 4eed1700
frontend_baseline_sha: 52057a75
contracts_applicable: [BIL-API-1.6, BIL-STATE-1.5, BIL-VALIDATION-1.5, BIL-PERMISSION-1.3, BIL-TEST-1.6]
```

Amendment ini membuka kembali sebagian kecil keputusan operasional kasir (`BKC-DEC-038`) guna menutup dua celah penegakan integritas fisik kas yang ditemukan dari dokumen pihak ketiga `Shift Kasir (3).md` dan diverifikasi langsung ke kode:

1. **`BKC-DEC-123` (Blocking pembukaan shift baru):** Pada `CashierShiftService.OpenAsync`, kasir atau loket (register) yang masih memiliki shift berstatus `CLOSED_WITH_VARIANCE` atau `PERLU_TINDAK_LANJUT` yang belum berstatus `REVIEWED` dilarang membuka shift baru (menghasilkan `CashierShiftConflictException` / HTTP 409 Conflict: *"Kasir atau register masih memiliki shift yang menunggu review selisih kas."*).
2. **`BKC-DEC-124` & `BKC-DEC-125` (Status `PERLU_TINDAK_LANJUT` & aksi penyelesaian):** Review variance oleh Supervisor/Kepala Kasir kini dapat menghasilkan status `PERLU_TINDAK_LANJUT` (bila selisih kas membutuhkan audit/penelusuran dokumen fisik lebih lanjut), dan disediakan aksi susulan `resolve-follow-up` untuk menyelesaikan shift tersebut menjadi `REVIEWED` dengan mewajibkan pengisian catatan verifikasi.
3. **`BKC-DEC-126` & `BKC-DEC-127`:** Format pesan error validasi field wajib dibakukan menjadi `"{Nama Field} wajib diisi."`, dan otorisasi hak akses mengikuti konvensi `[AccessAction]` / `[AccessPermission]` baku modul tanpa matriks tertulis terpisah.

### Ringkasan Gelombang `MVP-34`

| Gelombang | Task ID | Cakupan | Status |
| :---: | --- | --- | :---: |
| `MVP-34` (BE Gelombang 1) | ✅ `BE-BKC-077` | Penegakan blocking shift belum direview pada `CashierShiftService.OpenAsync` | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `MVP-34` (BE Gelombang 2) | ✅ `BE-BKC-078` | Status `PERLU_TINDAK_LANJUT`, parameter review, dan endpoint `resolve-follow-up` | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `MVP-34` (FE Gelombang 1) | ✅ `FE-BKC-043` | Badge status `PERLU_TINDAK_LANJUT`, filter riwayat, dan penanganan alert penolakan buka shift | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `MVP-34` (FE Gelombang 2) | ✅ `FE-BKC-044` | Radio hasil review variance ("Terverifikasi" vs "Perlu Tindak Lanjut") & modal penyelesaian tindak lanjut | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |

**Nol Migration pada seluruh gelombang ini.** Perubahan disimpan pada kolom string dan entitas review yang telah ada sejak baseline.

Rincian lengkap: [backend § Gelombang MVP-34](./backend-roadmap.md), [frontend § Gelombang MVP-34](./frontend-roadmap.md), dan [traceability § Gelombang MVP-34](./requirement-traceability.md).

---

## Amendment 28–29 September 2026 — Pembalikan Tender Top-Up Deposit, Alokasi Tagihan, dan Penanda Eksplisit Mutasi `RELEASE` (Revisi 1.8)

```yaml
roadmap_revision: 5
roadmap_status: DRAFT_FORWARD_TEST
blueprint_id: BIL-CASH-001
blueprint_revision: 1.8
approved_decisions: [BKC-DEC-128, BKC-DEC-129, BKC-DEC-130, BKC-DEC-131, BKC-DEC-132, BKC-DEC-133, BKC-DEC-134, FIN-DEC-077, FIN-DEC-081]
approved_by: Product/Domain Owner & Finance Counterpart (28–29 September 2026)
backend_baseline_sha: dcb9c88e
frontend_baseline_sha: fdebb9059
contracts_applicable: [BIL-API-1.5, BIL-STATE-1.6, BIL-VALIDATION-1.6, BIL-INTEGRATION-1.4, BIL-PERMISSION-1.2, BIL-TEST-1.7]
```

Amendment ini menyelesaikan permintaan perbaikan kritis dari modul Finance Management (`docs/module-blueprints/finance-management/evidence/17-permintaan-perbaikan-pembalikan-tender-deposit-untuk-billing.md` dan `evidence/19-permintaan-penanda-eksplisit-mutasi-release-ke-billing.md`, issue `FIN-OQ-034` dan `FIN-OQ-037` yang ditutup lewat `FIN-DEC-077` dan `FIN-DEC-081`):

1. **`BKC-DEC-128` (Integritas Saldo Non-Negatif):** Tender top-up deposit yang ditarik/dibatalkan oleh bank/gateway (`REVERSED`) wajib mengurangi saldo deposit pasien tanpa pernah membiarkan saldo deposit menjadi negatif (`AvailableBalance >= 0`).
2. **`BKC-DEC-129` (Pembatalan Alokasi LIFO Otomatis):** Bila saldo deposit yang tersisa kurang dari nominal top-up yang ditarik, sistem secara otomatis membatalkan alokasi tagihan pasien berurut LIFO (*Last In First Out*) dari yang paling baru hingga defisit saldo terpenuhi.
3. **`BKC-DEC-130` (Penyelarasan Status Invoice `CLOSED` → `FINAL`):** Invoice yang alokasinya dibatalkan dan kini memiliki sisa tagihan pasien > 0 otomatis diselaraskan kembali statusnya dari `CLOSED` menjadi `FINAL` via `SyncClosureAsync` agar tagihan muncul kembali di kasir.
4. **`BKC-DEC-131` (Mutasi Ganda Transparan):** Sistem mencatat mutasi terpisah `RELEASE` (pengembalian alokasi) dan `REVERSAL` (penarikan top-up) pada `BilDepositMovement` untuk dikonsumsi oleh Finance Management (`BIL-INT-018`).
5. **`BKC-DEC-132` & `BKC-DEC-133` (Penanda Eksplisit `ReversesMovementId` 1-ke-1):** Setiap mutasi `RELEASE` akibat pembatalan alokasi wajib mencatat penanda eksplisit `ReversesMovementId` yang menunjuk ke ID mutasi `ALLOCATION` asalnya secara 1-ke-1, menghapus ambiguitas semantik bagi akuntansi Finance.
6. **`BKC-DEC-134` (Penyelarasan Perhitungan Deposit Kasir):** Ringkasan deposit kasir (`totalRefunded`) mengecualikan mutasi `RELEASE` pembatalan alokasi (`ReversesMovementId != null`), dan efek saldo mutasi rekening dihitung positif (`+Amount`) memulihkan saldo running deposit.

### Ringkasan Gelombang `MVP-35`

| Gelombang | Task ID | Cakupan | Status |
| :---: | --- | --- | :---: |
| `MVP-35` (BE Gelombang 1) | ✅ `BE-BKC-079` | Penanganan pembalikan tender top-up deposit, pembatalan alokasi LIFO, mutasi ganda `RELEASE`/`REVERSAL`, dan `SyncClosureAsync` | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |
| `MVP-35` (BE Gelombang 2) | ✅ `BE-BKC-080` | Penanda eksplisit `ReversesMovementId` 1-ke-1 pada `BillingSettlementService.cs` dan penyelarasan agregasi deposit di `BillingDepositService.cs` | ✅ `SELESAI` (Diverifikasi penuh oleh pengguna) |

**Nol Migration & Nol Perubahan Frontend pada seluruh gelombang ini.** Seluruh mekanisme berjalan backend di atas model `BilPaymentAllocation`, `BilDepositMovement`, dan `BilDepositAccount` yang sudah ada.

Rincian lengkap: [backend § Gelombang MVP-35](./backend-roadmap.md) dan [traceability § Gelombang MVP-35](./requirement-traceability.md).




## Amendment 26 Oktober 2026 — Revisi 2.4, gelombang `MVP-38` (Jasa Medis pada Item Tagihan)

Dasar: blueprint revisi `2.4` approved 26 Oktober 2026; `BKC-DEC-168`..`178`; `BKC-DES-093`..`103`; kontrak `BIL-API-2.1`,
`BIL-VALIDATION-2.1`, `BIL-INTEGRATION-1.9`, `BIL-PERMISSION-1.7`, `BIL-TEST-2.2`. Backend `ecddd8f8`, frontend `e2c17153b`.

### Ringkasan Gelombang `MVP-38`

| Gelombang | Task ID | Cakupan | Status |
| :---: | --- | --- | :---: |
| BE 1 | `BE-BKC-090` | Port `IBillingDoctorShareResolver` + implementasi bawaan | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-090.md)) |
| BE ⛔ | `BE-BKC-089` | Enam kolom + empat constraint + migration | ✅ Selesai 26 Okt 2026 ([Laporan](../task/report/backend/BE-BKC-089.md)) |
| BE ⛔ | `BE-BKC-091`, `BE-BKC-093` | Entri kasir berjasa; salinan item | 🟡 Sebagian 5 Des 2026: source terpasang, build dan uji dev belum ([Laporan 091](../task/report/backend/BE-BKC-091.md), [Laporan 093](../task/report/backend/BE-BKC-093.md)) |
| BE ⛔ | `BE-BKC-092` | `DoctorShare` dari Medical Fee | 🟡 source terpasang 5 Des 2026; build dan uji runtime belum ([Laporan](../task/report/backend/BE-BKC-092.md)) |
| FE 1–2 | `FE-BKC-047`, `FE-BKC-049`, lalu `FE-BKC-048` | `BIL-SCR-46`..`48` | 🟡 Sebagian 5 Des 2026: source, eslint 0 error, unit test 19/19; uji manual NOT FEASIBLE (backend belum di-build, migration belum dijalankan); daftar dokter memakai `doctors/admin/options` atas keputusan pemilik ([Laporan 047](../task/report/frontend/FE-BKC-047.md), [Laporan 048](../task/report/frontend/FE-BKC-048.md), [Laporan 049](../task/report/frontend/FE-BKC-049.md)) |

**Satu migration** (`AddBilInvoiceItemPerformerAndDoctorShareTrace`), butuh otorisasi terpisah. `EPIC BKC-31` (`FR-BKC-294`)
`OPEN DECISION` — tidak direncanakan. Dependency keluar: `BE-MDF-015` ← `BE-BKC-089`, `091`; `BE-MDF-016` ← `BE-BKC-090`.

Rincian lengkap: [backend § Gelombang Revisi 2.4](./backend-roadmap.md), [frontend § Gelombang Revisi 2.4](./frontend-roadmap.md),
dan [traceability § Gelombang Revisi 2.4](./requirement-traceability.md).
