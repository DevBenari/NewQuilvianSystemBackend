# Kontrak & Pelaksanaan — Roadmap Frontend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `kontrak-pelaksanaan` (`approved`, `PBJ-DEC-140`, 3 Desember 2026) |
| Revisi roadmap | `4` · status `draft` (rencana; tiap task tetap butuh perintah eksekusi tersendiri). Rev 2 menambah `FE-PBJ-KP-009` (arsip kontrak dapat diunggah saat `ACTIVE`, `PBJ-DEC-142`) dan `FE-PBJ-KP-010` (saat itu terblokir gerbang desain layar; lampiran addendum, pemeriksaan, dan NCR di layar). Rev 3 membuka `FE-PBJ-KP-010`: gerbang `{03-FE §4 Lampiran}` dicabut sesudah set kontrak 1.2 disetujui (`PBJ-DEC-150`); kartu dilengkapi. Rev 4 menambah `FE-PBJ-KP-011` (gap G-12 audit ulang 14 Desember 2026: tab Lampiran arsip kontrak hanya tampil bagi pemegang `ProcurementAttachment : Read`) |
| Tanggal | Rev 1: 3 Desember 2026 · rev 2: 11 Desember 2026 · rev 3: 14 Desember 2026 · rev 4: 14 Desember 2026 |
| Kontrak | Rev 1: set `1.0` (`approved`): `PBJ-KP-API`, `-PERM`, `-STATE`, `-VAL`; `03-frontend-architecture.md`. Rev 2: set `1.1` — `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1 (`approved`, `PBJ-DEC-148`), bagian 4.1 jendela unggah lampiran; `PBJ-PP-API` 1.6 §Common Attachment (unggah 201 dan `errors.code` sejak `BE-PBJ-017` [PP]). Rev 3: set `1.2` (`approved`, `PBJ-DEC-150`, 14 Desember 2026) — `03-frontend-architecture.md` amandemen A-1 bagian 4.4, `PBJ-KP-PERM` 1.2 bagian 4.1, `PBJ-KP-MVP` 1.2 (`FR-KP-063`..`065`, `UAT-KP-13`..`15`), `PBJ-KP-TEST` 1.2 (`AT-KP-65`..`68`), `PBJ-KP-API` 1.2 |
| Kewenangan UI | `PBJ-FE-001` (nama menu 7 dan 9 dari SOURCE; menu 8 label final `PBJ-DEC-114`), `PBJ-FE-004` (standar layar daftar), `PBJ-FE-003` (invariant: nilai tertutup, tombol tersembunyi bukan pengganti cek server); route dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| SHA | Rev 1: FE `9e5b174e2` (branch `sukmagpV2`), BE `b6e8a7af`. Rev 2: FE `f1916a786` (branch `sukmagpV2`, bersih), BE `09ec69f0` (branch `sukmagp`, bersih). Rev 3: FE `1bf688861` (bersih), BE `246836c8b` (dokumen set 1.2 belum di-commit). Rev 4: FE `cd09cce4c` (bersih), BE `74890eefb` (4 dokumen status dan audit belum di-commit) |
| Repository target | `V2QuilvianSystemFrontendDev` |

**Kebijakan uji frontend:** bukti utama verifikasi manual kontrol interaktif (Playwright dari scratchpad, aktor non-SuperAdmin),
lint, dan build oleh pengguna. Test unit opsional. Setiap layar daftar wajib memakai baris filter satu baris `PBJ-FE-004`
(`NFR-KP-003`). Warna memakai token `--domain-*` di `globals.css`, bukan nilai literal.

**Kontrak dikunci:** frontend boleh mulai paralel dengan backend hanya untuk kontrak set `1.0`. Bila respons nyata berbeda,
kontrak yang direvisi, bukan frontend yang menyesuaikan diam-diam.

**Label menu final.** Nama butir menu 7 dan 9 mengikuti SOURCE, menu 8 mengikuti `PBJ-DEC-114`. Tidak ada label usulan yang
menunggu keputusan, sehingga setiap task menambahkan butir menunya sendiri bersama layar yang dibangunnya.

**Menyentuh layar sub-modul lain.** Dua layar `pemilihan-penyedia` disentuh, keduanya dirancang dan disetujui sebagai bagian
sub-modul ini (`PBJ-DEC-132`, `140`): tombol "Buat Kontrak" dan "Status pelaksanaan" di Detail Paket (`FE-PBJ-KP-002`, `003`),
serta bagian kontrak di layar Persetujuan Paket & Kontrak (`FE-PBJ-KP-003`, `007`, `008`). Task yang menyentuhnya wajib
membuktikan regresi layar paket dan persetujuan paket.

**Revisi 2 — jendela unggah lampiran.** Uji layar `BE-PBJ-017` (11 Desember 2026) menemukan panel Lampiran di Detail Kontrak
hanya dapat dibaca saat kontrak `ACTIVE`. Penyebabnya ada di frontend: satu penanda "boleh diubah" (status `DRAFT` dan
`RETURNED`) dipakai bersama oleh tombol Ubah draf dan panel Lampiran. Padahal `PBJ-DEC-142` dan `PBJ-KP-PERM` 1.1 bagian 4.1
membuka unggah dan tarik arsip kontrak selama `DRAFT`, `RETURNED`, dan `ACTIVE`, dan backend sudah menerimanya (`BE-PBJ-KP-005`
D-1, `BE-PBJ-KP-006` `K6-07`, `BE-PBJ-017` D-1). Perilaku target sudah tertulis di kontrak yang approved, sehingga perbaikannya
langsung menjadi task `FE-PBJ-KP-009` tanpa perubahan backend. Pemeriksaan tiga jenis dokumen lain di bagian 4.1 menemukan
masalah yang berbeda: addendum, pemeriksaan, dan NCR sama sekali belum punya panel lampiran di layar, dan skema layarnya di
`03-frontend-architecture.md` bagian 4 belum memuat wilayah Lampiran. Itu keputusan desain layar, sehingga `FE-PBJ-KP-010`
dicatat terblokir sampai `design-business-module` menetapkannya.

**Revisi 3 — gerbang lampiran dibuka.** `design-business-module` (11 Desember 2026) menulis wilayah Lampiran di
`03-frontend-architecture.md` bagian 4.4 (amandemen A-1): Detail Addendum (`-06`), tombol Lampiran per baris pemeriksaan di
tab Pemeriksaan & BAST (`-03`) dan wilayah lampiran pemeriksaan asal di Detail BAST (`-14`) menurut `PBJ-DEC-149`, serta
Detail NCR (`-15`). Functional requirement `FR-KP-063`..`065`, `UAT-KP-13`..`15`, dan `AT-KP-65`..`68` ikut ditambahkan.
Pemilik menyetujui set kontrak 1.2 pada 14 Desember 2026 (`PBJ-DEC-150`). Node gerbang `{03-FE §4 Lampiran}` dicabut dari
grafik dan diganti prasyarat nyata `BE-PBJ-017` ✅ [PP], karena kriteria tolakan server memakai 409 `PBJ-VAL-083` yang baru
ada sejak task itu. Tidak ada task backend baru: ketiga jendela unggah sudah ditegakkan `BE-PBJ-KP-005` ✅.

**Revisi 4 — tab Lampiran arsip kontrak mengikuti izin baca.** Audit ulang 14 Desember 2026 (`testing/readiness-report.md`
bagian 9.6, G-12) menemukan tab Lampiran Detail Kontrak tetap tampil bagi pengguna tanpa `ProcurementAttachment : Read`.
Panelnya lalu gagal memuat, karena server menjawab 403. Pengguna sesi memilih menjadikannya task frontend hari yang sama.
Dasar kontraknya diperiksa lebih dulu. A-1 bagian 4.4.1 butir 1 secara harfiah berlaku untuk tiga layar lampiran baru,
dan baris Lampiran Detail Kontrak di `03-frontend-architecture.md` bagian 4 hanya menyebut penjaga tombol unggah. Namun
`PBJ-KP-PERM` 1.2 bagian 4 menetapkan bahwa membaca lampiran butuh `ProcurementAttachment : Read`, dan A-1 butir 1 sudah
menetapkan cara sub-modul ini memperlakukan wilayah lampiran bagi pengguna tanpa izin itu: disembunyikan, bukan diganti pesan
galat. Menyembunyikan tab tidak mengubah aturan bisnis, endpoint, izin, atau data yang terbaca. Karena itu `FE-PBJ-KP-011`
tidak diberi gerbang. Selisih teks di baris Lampiran Detail Kontrak dicatat sebagai delta dokumentasi untuk amandemen
`03-frontend-architecture.md` berikutnya (`requirement-traceability.md` bagian 6).

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Selesai; terbukti di laporan task |
| 🟡 | Sebagian |
| ⛔ | Terblokir; nama blocker disebut |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

Enam blok. Node yang muncul lagi di blok berikutnya (`FE-PBJ-KP-003`, `004`, `006`, `007`, `008`) adalah node yang sama
(sambungan), bukan task baru. Blok 6 ditambahkan pada revisi 2, disesuaikan pada revisi 3, dan diperpanjang pada revisi 4.

Blok 1 — Pengaturan, daftar dan buat kontrak, detail dan persetujuan:

```text
BE-PBJ-KP-002 ✅ [BE] ─> FE-PBJ-KP-001 ✅ ─┐
                                           │
BE-PBJ-KP-004 ✅ [BE] ─────────────────────┴─> FE-PBJ-KP-002 ✅ ─┐
                                                                 │
BE-PBJ-KP-006 ✅ [BE] ───────────────────────────────────────────┴─> FE-PBJ-KP-003 ✅
```

Blok 2 — monitoring dan termin:

```text
FE-PBJ-KP-003 ✅ ──────┐
                       │
BE-PBJ-KP-007 ✅ [BE] ─┴─> FE-PBJ-KP-004 ✅
```

Blok 3 — pemeriksaan, BAST, tampilan baca PO/GR, ketidaksesuaian:

```text
FE-PBJ-KP-003 ✅ ──────┐
                       │
BE-PBJ-KP-008 ✅ [BE] ─┴─> FE-PBJ-KP-005 ✅ ─┐
                                             │
BE-PBJ-KP-009 ✅ [BE] ───────────────────────┴─> FE-PBJ-KP-006 ✅
```

Blok 4 — addendum:

```text
FE-PBJ-KP-003 ✅ ──────┐
                       │
BE-PBJ-KP-010 ✅ [BE] ─┴─> FE-PBJ-KP-007 ✅
```

Blok 5 — penyelesaian, pemutusan, keterjangkauan seluruh layar:

```text
FE-PBJ-KP-004 ✅ ───┐
                    │
FE-PBJ-KP-006 ✅ ───┴─┐
                      │
FE-PBJ-KP-007 ✅ ─────┴─┐
                        │
BE-PBJ-KP-011 ✅ [BE] ──┴─> FE-PBJ-KP-008 ✅
```

Blok 6 — jendela unggah lampiran (revisi 2; revisi 3 mencabut gerbang `FE-PBJ-KP-010`; revisi 4 menambah `FE-PBJ-KP-011`):

```text
FE-PBJ-KP-008 ✅ ──────┐
                       │
BE-PBJ-KP-005 ✅ [BE] ─┴─> FE-PBJ-KP-009 ✅ ─┐
                                             │
BE-PBJ-017 ✅ [PP] ──────────────────────────┴─> FE-PBJ-KP-010 ✅ ─> FE-PBJ-KP-011 ✅
```

`[BE]` = task backend pada `backend-roadmap.md`, cermin baca-saja. `[PP]` = task backend pada roadmap
`perencanaan-permintaan` (`../../perencanaan-permintaan/roadmap/backend-roadmap.md`), cermin baca-saja.

Riwayat: pada revisi 2 prasyarat kedua `FE-PBJ-KP-010` adalah gerbang desain `{03-FE §4 Lampiran}`. Gerbang itu dicabut pada
revisi 3 karena skema layarnya sudah approved (`03-frontend-architecture.md` amandemen A-1 bagian 4.4, `PBJ-DEC-150`).

Jumlah pasangan prasyarat → task: **22** (blok 1: 5, blok 2: 2, blok 3: 4, blok 4: 2, blok 5: 4, blok 6: 5), sama dengan isi
kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | `BE-PBJ-KP-002` ✅ | `FE-PBJ-KP-001` ✅ |
| 2 | `FE-PBJ-KP-001` ✅, `BE-PBJ-KP-004` ✅ | `FE-PBJ-KP-002` ✅ |
| 3 | `FE-PBJ-KP-002` ✅, `BE-PBJ-KP-006` ✅ | `FE-PBJ-KP-003` ✅ |
| 4 | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-007` ✅ | `FE-PBJ-KP-004` ✅ |
| 4 | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-008` ✅ | `FE-PBJ-KP-005` ✅ |
| 4 | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-010` ✅ | `FE-PBJ-KP-007` ✅ |
| 5 | `FE-PBJ-KP-005` ✅, `BE-PBJ-KP-009` ✅ | `FE-PBJ-KP-006` ✅ |
| 6 | `FE-PBJ-KP-004` ✅, `FE-PBJ-KP-006` ✅, `FE-PBJ-KP-007` ✅, `BE-PBJ-KP-011` ✅ | `FE-PBJ-KP-008` ✅ |
| 7 | `FE-PBJ-KP-008` ✅, `BE-PBJ-KP-005` ✅ | `FE-PBJ-KP-009` ✅ |
| 8 | `FE-PBJ-KP-009` ✅, `BE-PBJ-017` ✅ [PP] | `FE-PBJ-KP-010` ✅ |
| 9 | `FE-PBJ-KP-010` ✅ | `FE-PBJ-KP-011` ✅ |

Gelombang dihitung dari prasyarat frontend; prasyarat `[BE]` menahan mulai sampai task backend-nya ✅. Tiga task gelombang 4
boleh paralel, tetapi `FE-PBJ-KP-007` biasanya mulai paling akhir karena `BE-PBJ-KP-010` berada di gelombang backend 7.
`FE-PBJ-KP-010` boleh mulai sekarang karena seluruh prasyaratnya sudah ✅ (revisi 3). `FE-PBJ-KP-011` boleh mulai sekarang
karena prasyaratnya sudah ✅ (revisi 4).

**Pemetaan ke gelombang MVP:** `MVP-KP0` = `001`; `MVP-KP1` = `002`, `003`; `MVP-KP2` = `004`..`006`; `MVP-KP3` = `007`, `008`.
Tampilan baca PO dan GR (`FR-KP-061`) ikut `FE-PBJ-KP-005` (`MVP-KP2`), sejalan dengan penyimpangan di `backend-roadmap.md`.
Revisi 2: `FE-PBJ-KP-009` adalah koreksi arsip `KP-07` (`MVP-KP1`) yang dikirim sesudah `MVP-KP3`. Revisi 3:
`FE-PBJ-KP-010` mengirim `FR-KP-063`..`065` (`KP-07`, `MVP-KP1`) sesudah `MVP-KP3`, sesuai `04-prd-to-mvp.md` 1.2 bagian 20.
Revisi 4: `FE-PBJ-KP-011` merapikan tampilan arsip `FR-KP-062` (`KP-07`) sesudah `MVP-KP3`.

## Tabel task

| Task ID | Outcome | Layar | Kontrak / izin | Reuse | Dependency | Acceptance criteria | Verifikasi | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `FE-PBJ-KP-001` | Aturan SPK/Kontrak dapat dikelola dari Pengaturan | `-16`; butir Pengaturan | API §Contract Type Rule; `ProcurementContractTypeRule : *` | Pola master `settings/*` (`FE-PBJ-PS-001`), `procurement-list-filter` | `BE-PBJ-KP-002` | `UAT-KP-01` (layar); tumpang tindih; `NFR-KP-003` | Playwright admin + aktor tanpa izin | ✅ SELESAI (9 Desember 2026): kriteria (1)–(5) terbukti, uji layar 15/15 `PASS`, ESLint dan `lint:errors` exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-001.md) |
| `FE-PBJ-KP-002` | Daftar kontrak dan pembuatan kontrak dari paket "Sudah dipesan" | `-01` (SPK, Kontrak, Arsip Kontrak), `-02`; tombol di Detail Paket | API daftar, `filters/metadata`, `summary`, `orderable-packages`, buat; `ProcurementContract : Read, Create` | `DataTable`, `procurement-list-filter`, form baris (`FE-PBJ-PS-002`) | `FE-PBJ-KP-001`, `BE-PBJ-KP-004` | `AT-KP-01`, `02`, `05` (layar); nilai "—" tanpa `ReadPrice`; `NFR-KP-003` | Playwright Tim Pengadaan + aktor tanpa `ReadPrice` | ✅ SELESAI (9 Desember 2026): kriteria (1)–(6) terbukti, uji layar 17/17 `PASS`, ESLint exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-002.md) |
| `FE-PBJ-KP-003` | Detail kontrak, arsip, pengajuan, dan persetujuan | `-03` (tab inti), `-17` (kontrak); Status pelaksanaan di Detail Paket | API detail, ubah, `submit`, `withdraw`, `approval`, `history`, lampiran; `ApprovalInbox : *` | `procurement-document-tabs`, `procurement-attachment-panel`, `procurement-approval-panel`, `procurement-history-panel`, Antrean Persetujuan (`FE-PBJ-PS-003`) | `FE-PBJ-KP-002`, `BE-PBJ-KP-006` | `AT-KP-07`, `08`, `50` (layar); `UAT-KP-02`, `03`, `12`; 409 `PBJ-VAL-091` | Playwright pengaju, penyetuju, unit peminta; matriks `Wfl` uji | ✅ SELESAI (10 Desember 2026): kriteria (1)–(6) terbukti, uji layar 20/20 `PASS`, ESLint exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-003.md) |
| `FE-PBJ-KP-004` | Monitoring pelaksanaan dan termin | `-01` (Monitoring Pesanan), `-08`, `-09`, `-10`, `-04`; tab Jadwal dan Kendala `-03` | API `stages`, `schedule-changes`, `issues`, `terms`, `reschedule`, `progress`; `ProcurementContract : Monitor` | `procurement-list-filter`, `DataTable` | `FE-PBJ-KP-003`, `BE-PBJ-KP-007` | `AT-KP-10`, `11`, `13` (layar); `UAT-KP-04`, `05`; jatuh tempo ≤ 3 hari | Playwright Tim Pengadaan | ✅ SELESAI (10 Desember 2026): kriteria (1)–(5) terbukti, uji layar 20/20 `PASS`, ESLint exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-004.md) |
| `FE-PBJ-KP-005` | Pemeriksaan, BAST, dan tampilan baca PO/GR | `-12`, `-13`, `-14`, `-07`, `-11`; tab Pemeriksaan & BAST `-03` | API §Inspection, §BAST, `purchasing-references`; `ProcurementInspection : *` | `DataTable`, form baris, `procurement-history-panel` | `FE-PBJ-KP-003`, `BE-PBJ-KP-008` | `AT-KP-20`, `21`, `22`, `52` (layar); `UAT-KP-06`, `07` | Playwright pemeriksa, pencatat kontrak, aktor dengan dan tanpa izin Finance | ✅ SELESAI (10 Desember 2026): kriteria (1)–(6) terbukti, uji layar 16/16 `PASS`, ESLint exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-005.md) |
| `FE-PBJ-KP-006` | Ketidaksesuaian dicatat dan ditutup | `-15`; tab NCR `-03` | API §Non Conformance; `ProcurementNonConformance : *` | `DataTable`, `procurement-history-panel` | `FE-PBJ-KP-005`, `BE-PBJ-KP-009` | `AT-KP-25` (layar); NCR susulan | Playwright pemeriksa | ✅ SELESAI (10 Desember 2026): kriteria (1)–(3) terbukti, uji layar `PASS` sesudah uji ulang selektor, ESLint exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-006.md) |
| `FE-PBJ-KP-007` | Addendum diajukan dan diputus | `-05`, `-06`; tab Addendum `-03`; `-17` (addendum) | API §Contract Addendum; `ProcurementContractAddendum : *` | `procurement-approval-panel`, form baris | `FE-PBJ-KP-003`, `BE-PBJ-KP-010` | `AT-KP-30`, `31`, `33`, `34` (layar); `UAT-KP-08`, `09` | Playwright Tim Pengadaan dan penyetuju; matriks `Wfl` uji | ✅ SELESAI (10 Desember 2026): kriteria (1)–(6) dan regresi Antrean Persetujuan terbukti di layar, ESLint dan `lint:errors` exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-007.md) |
| `FE-PBJ-KP-008` | Penyelesaian, pemutusan, dan keterjangkauan seluruh layar | `-01` (Penyelesaian); aksi `-03`; `-17` (penyelesaian, pemutusan) | API `complete`, `terminate`; `ProcurementContract : Complete, Terminate` | `procurement-approval-panel`, modal konfirmasi | `FE-PBJ-KP-004`, `FE-PBJ-KP-006`, `FE-PBJ-KP-007`, `BE-PBJ-KP-011` | `AT-KP-40`..`44` (layar), `63`; `UAT-KP-10`, `11` | Playwright per butir menu; Manajer dan penyetuju | ✅ SELESAI (11 Desember 2026): kriteria (1)–(5) terbukti, uji layar 17/17 `PASS` (20 butir menu), ESLint dan `lint:errors` exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-008.md) |
| `FE-PBJ-KP-009` | Arsip kontrak dapat diunggah dan ditarik saat kontrak Aktif | Tab Lampiran `-03` | PERM 1.1 §4.1 baris `PBJ_CONTRACT`; `ProcurementContract : Update`, `ProcurementAttachment : Upload` | `ProcurementAttachmentPanel`, `useAttachmentCategoryOptions`, `use-contract-detail.jsx` | `FE-PBJ-KP-008`, `BE-PBJ-KP-005` | `PBJ-DEC-142` di layar: unggah `JAMINAN` saat `ACTIVE`; hanya baca saat menunggu persetujuan dan final; tanpa `Update` hanya baca; regresi `AT-KP-50` dan Ubah draf | Playwright Tim Pengadaan, pembaca tanpa `Update`, staf tanpa `ReadPrice`; matriks `Wfl` uji | ✅ SELESAI (11 Desember 2026): kriteria (1)–(7) terbukti, uji layar 9/9 `PASS`, ESLint dan `lint:errors` exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-009.md) |
| `FE-PBJ-KP-010` | Lampiran addendum, pemeriksaan, dan NCR dapat diunggah dari layar | `-06` (Detail Addendum); tombol Lampiran per baris di tab Pemeriksaan & BAST `-03`; `-14` (Detail BAST); `-15` (Detail NCR) | 03-FE A-1 bagian 4.4; PERM 1.2 §4.1 baris `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_NCR`; `ProcurementAttachment : Read, Upload` + izin ubah dokumen | `ProcurementAttachmentPanel`, pola penanda jendela `FE-PBJ-KP-009`, `fetchInspection` | `FE-PBJ-KP-009`, `BE-PBJ-017` [PP] | `AT-KP-65`..`68`; `UAT-KP-13`..`15`; tanpa izin baca lampiran wilayah tersembunyi; regresi arsip kontrak | Playwright Tim Pengadaan, pemeriksa, pembaca tanpa `ReadPrice`, pengguna tanpa `ProcurementAttachment : Read` | ✅ SELESAI (14 Desember 2026): kriteria (1)–(7) terbukti, uji layar 21/21 `PASS`, ESLint dan `lint:errors` exit 0, build pengguna `PASS`. [Laporan](../task/report/frontend/FE-PBJ-KP-010.md) |
| `FE-PBJ-KP-011` | Tab Lampiran arsip kontrak hanya tampil bagi pemegang izin baca lampiran | Tab Lampiran `-03` | PERM 1.2 §4 (membaca lampiran butuh `ProcurementAttachment : Read`); 03-FE A-1 §4.4.1 butir 1; `PBJ-FE-003` | `canReadAttachment` dan pola `visibleTabs` di `contract-detail-view.jsx` | `FE-PBJ-KP-010` | Tanpa `Read`: tab tidak tampil, 0 request daftar lampiran kontrak, `?tab=attachments` jatuh ke tab pertama; dengan `Read`: perilaku `FE-PBJ-KP-009` tetap | Playwright Tim Pengadaan, pembaca tanpa `ProcurementAttachment : Read`, pembaca dengan `Read` tanpa `Upload`, pemeriksa | ✅ 14 Desember 2026 — uji layar 16/16 `PASS`; build pengguna `PASS`; [FE-PBJ-KP-011](../task/report/frontend/FE-PBJ-KP-011.md) |

## Kartu task

### `FE-PBJ-KP-001` ✅ — Pengaturan Aturan SPK/Kontrak

| Aspek | Isi |
| --- | --- |
| Outcome | Admin mengganti aturan contoh dengan aturan SOP dari layar, tanpa bantuan developer |
| Cakupan | Butir "Aturan SPK/Kontrak" di Pengaturan Pengadaan; layar `-16` (daftar dengan baris filter `PBJ-FE-004`, form buat/ubah: metode opsional, rentang nilai, jenis SPK/Kontrak, status); `contract-type-rule-service.js`; konstanta izin dan kode `kontrak-pelaksanaan` di `procurement-constants.jsx`; penanda "Contoh" untuk aturan `IsSample` |
| Kontrak | `PBJ-KP-API` §Procurement Contract Type Rule; izin `ProcurementContractTypeRule : Read, Create, Update, Delete` |
| Dependency | `BE-PBJ-KP-002` [BE] |
| Acceptance criteria | (1) Butir menu tampil hanya bagi pemegang `ProcurementContractTypeRule : Read`. (2) CRUD lengkap dengan baris filter satu baris. (3) Rentang tumpang tindih → pesan dari server menyebut aturan yang bentrok. (4) `UAT-KP-01` di layar: aturan SOP baru aktif, aturan contoh dinonaktifkan. (5) Aturan `IsSample` bertanda "Contoh" |
| Verifikasi | Playwright aktor admin non-SuperAdmin dan aktor tanpa izin; ESLint; grep anti-regresi |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-KP-001.md` |
| **Status** | ✅ Selesai — 9 Desember 2026. Kriteria (1)–(5) terbukti di layar dengan aktor non-SuperAdmin `admin`, `ro`, dan tanpa izin (Playwright 15/15 `PASS`, termasuk `UAT-KP-01`); ESLint 6 berkas dan `lint:errors` seluruh repository exit 0; grep anti-regresi 0 temuan; `npm run build` pengguna `PASS` 9 Desember 2026 (`.next/BUILD_ID` 14.28, lebih baru dari seluruh berkas task; rute `settings/contract-type-rules` ada di keluaran build). Tidak ada butir DoD yang dikecualikan. [Laporan](../task/report/frontend/FE-PBJ-KP-001.md) |

### `FE-PBJ-KP-002` ✅ — Daftar dan buat kontrak

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan menemukan paket yang sudah dipesan tetapi belum berkontrak, lalu mencatat SPK atau kontraknya dengan jadwal dan termin |
| Cakupan | Menu "7. Pesanan & Kontrak" dengan butir SPK, Kontrak, Arsip Kontrak (saringan awal berbeda pada `-01`); `-01` daftar (baris filter `PBJ-FE-004`: tanggal awal, tanggal akhir, periode, jenis, tahun, status, cari); `-02` pilih paket siap kontrak, jenis hasil aturan (baca saja), data minimum, tahap (barang dan kuantitas atau uraian jasa), termin dengan jumlah berjalan; tombol "Buat Kontrak" di Detail Paket `pemilihan-penyedia` untuk paket "Sudah dipesan" tanpa kontrak hidup; `contract-service.js` |
| Kontrak | `PBJ-KP-API` daftar, `filters/metadata`, `summary`, `orderable-packages`, buat; izin `ProcurementContract : Read, Create` |
| Dependency | `FE-PBJ-KP-001`, `BE-PBJ-KP-004` [BE] |
| Acceptance criteria | (1) `AT-KP-02` di layar: SPK kursi roda terbentuk dengan nilai sama dengan penetapan. (2) `AT-KP-01` di layar: paket yang belum dipesan tidak muncul di pilihan; tautan langsung → pesan "hanya untuk paket yang sudah dipesan" (`UAT-KP-03`). (3) `AT-KP-05` di layar: Σ tahap atau Σ termin tidak cocok → galat di isian dari server. (4) Pengguna tanpa `ReadPrice` melihat nilai "—", bukan 0. (5) Baris filter satu baris di `-01`. (6) Regresi Detail Paket `pemilihan-penyedia` |
| Verifikasi | Playwright Tim Pengadaan berizin harga dan aktor tanpa `ReadPrice` |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ Selesai — 9 Desember 2026. Kriteria (1)–(6) terbukti di layar dengan aktor non-SuperAdmin Tim Pengadaan berizin harga, staf tanpa `ReadPrice`, dan aktor baca saja (Playwright 17/17 `PASS`: 13 jalan 1, `P3` diulang, `P7`/`P8`/`S2` dinilai ulang dari bukti jalan 1 sesudah asersi skrip diperbaiki); `AT-KP-01`, `02`, `05`, `UAT-KP-03`, nilai "—" tanpa `ReadPrice`, baris filter satu baris, regresi Detail Paket; ESLint 13 berkas exit 0; `npm run build` pengguna `PASS` 9 Desember 2026 (`.next/BUILD_ID` 15.17, lebih baru dari seluruh berkas task; rute `contracts/spk`, `agreements`, `archive`, `new` ada di keluaran build). Tidak ada butir DoD yang dikecualikan; kontrak jasa dan paket tanpa aturan hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-002.md) |

### `FE-PBJ-KP-003` ✅ — Detail kontrak dan persetujuan

| Aspek | Isi |
| --- | --- |
| Outcome | Satu layar menjawab "kontrak ini isinya apa, statusnya di mana, siapa yang menyetujui". Penyetuju memutus tugas kontrak dari antrean yang sama dengan tugas paket |
| Cakupan | `-03` kepala kontrak dan tab Ringkasan, Barang, Jadwal (baca), Termin (baca), Lampiran (kategori arsip), Persetujuan (linimasa), Riwayat; aksi Ubah draf, Ajukan, Tarik, Sinkron ulang; `-17`: jenis `PBJ_CONTRACT` di layar Persetujuan Paket & Kontrak (menu 11); "Status pelaksanaan" di Detail Paket `pemilihan-penyedia` dari kontrak hidupnya (`PBJ-DEC-132`) |
| Kontrak | `PBJ-KP-API` detail, ubah, `submit`, `withdraw`, `approval`, `workflow/synchronize`, `history`; lampiran; izin `ProcurementContract : Read, Update, Submit`, `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision` |
| Dependency | `FE-PBJ-KP-002`, `BE-PBJ-KP-006` [BE] |
| Acceptance criteria | (1) `AT-KP-07` di layar: disetujui, dikembalikan, ditolak terbaca; sesudah ditolak, paket dapat dibuatkan kontrak baru (`UAT-KP-02`). (2) `AT-KP-08`: pengaju tidak mendapat tugas. (3) 409 `PBJ-VAL-091` tampil sebagai "alur persetujuan belum dikonfigurasi". (4) `AT-KP-50` dan `UAT-KP-12` di layar: unit peminta dan pemeriksa tanpa `ReadPrice` melihat status dan jadwal tanpa nilai; lampiran bernilai tidak tampil. (5) Detail Paket menampilkan Status pelaksanaan. (6) Regresi Antrean Persetujuan untuk tugas paket dan penetapan |
| Verifikasi | Playwright pengaju, penyetuju, unit peminta; matriks `Wfl` uji `PBJ-KTR` dipasang lalu dicabut; respons jaringan diperiksa |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ Selesai — 10 Desember 2026. Kriteria (1)–(6) terbukti di layar 9 Desember 2026 dengan aktor non-SuperAdmin pengaju (Tim Pengadaan), penyetuju, unit peminta dan pemeriksa tanpa `ReadPrice`, serta unit lain (Playwright 20/20 `PASS`: `A3`..`A6` jalan 1, `A1`/`A2`/`A7` diulang sesudah asersi skrip diperbaiki, `B1`..`B11`, `B7fix` 2/2); `AT-KP-07` disetujui/dikembalikan/ditolak, `AT-KP-08`, 409 `PBJ-VAL-091`, `AT-KP-50`/`UAT-KP-12`, `UAT-KP-02` kontrak baru sesudah ditolak, Status pelaksanaan di Detail Paket, regresi `-17` paket dan penetapan; matriks Wfl uji `PBJ-KTR` dipasang lalu dicabut; ESLint 15 berkas exit 0; grep anti-regresi bersih; `npm run build` pengguna `PASS` 10 Desember 2026 (`.next/BUILD_ID` 09.05.22, lebih baru dari seluruh berkas task, terakhir 9 Desember 23.08.14; rute `contracts/[slug]` ada di keluaran build). Tidak ada butir DoD yang dikecualikan; tolak dari layar di luar cakupan (kotak masuk HR), kontrak jasa pada ubah draf hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-003.md) |

### `FE-PBJ-KP-004` ✅ — Monitoring dan termin

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan melihat tahap yang jatuh tempo dan terlambat dalam satu daftar, menggeser jadwal beralasan, dan mencatat progres jasa serta kendala |
| Cakupan | Menu "8. Monitoring Pelaksanaan" enam butir: Monitoring Pesanan (`-01` kontrak berjalan), Jadwal Kirim, Progres Jasa, Keterlambatan (`-08` dengan saringan awal berbeda), Perubahan Jadwal (`-09`), Kendala (`-10`); butir Termin Pembayaran menu 7 (`-04`, status bayar "Belum tersedia"); tab Jadwal `-03` dengan aksi Geser jadwal dan Catat progres; tab Kendala `-03` |
| Kontrak | `PBJ-KP-API` `stages`, `schedule-changes`, `issues`, `terms`, `reschedule`, `progress`, `POST/PUT issues`; izin `ProcurementContract : Read, Monitor` |
| Dependency | `FE-PBJ-KP-003`, `BE-PBJ-KP-007` [BE] |
| Acceptance criteria | (1) `AT-KP-11` dan `UAT-KP-04`: tahap terlambat 3 hari tampil "terlambat 3 hari" di Keterlambatan. (2) `AT-KP-10` dan `UAT-KP-05`: geser dalam masa kontrak tersimpan dan tercatat di Perubahan Jadwal; melewati akhir kontrak → pesan agar memakai addendum. (3) `AT-KP-13`: kolom status bayar "Belum tersedia". (4) Tahap jatuh tempo ≤ 3 hari bertanda. (5) Baris filter satu baris di `-04`, `-08`, `-09`, `-10` |
| Verifikasi | Playwright Tim Pengadaan |
| DoD | Kriteria + laporan |
| **Status** | ✅ Selesai — 10 Desember 2026. Kriteria (1)–(5) terbukti di layar dengan Tim Pengadaan (`ProcurementContract : Monitor`, `ReadPrice`) dan staf unit peminta tanpa `Monitor`/`ReadPrice` (Playwright 20/20 `PASS`: `P1`, `P3`..`P16`, `R1`..`R3` jalan utama, `P2` diulang sesudah asersi skrip diperbaiki, `T1` warna badge): Keterlambatan "Terlambat 3 Hari" (`AT-KP-11`, `UAT-KP-04`); geser jadwal tersimpan dan tercatat di Perubahan Jadwal, lewat akhir kontrak → 422 `PBJ-VAL-167` "… Ajukan addendum waktu." di dialog (`AT-KP-10`, `UAT-KP-05`); Status Bayar "Belum tersedia" (`AT-KP-13`); tanda "Jatuh tempo 2 hari lagi"; baris saringan satu baris di `-04`, `-08`, `-09`, `-10`; kendala dan progres jasa; fixture lewat API dibersihkan (soft-delete), matriks Wfl uji dicabut. ESLint 23 berkas exit 0; grep anti-regresi bersih. `npm run build` pengguna `PASS` 10 Desember 2026 09.49.53 atas versi akhir, termasuk perbaikan warna badge "Belum"/"Direncanakan" (F-6; build pertama 09.35.23 juga `PASS`); tujuh route baru ada di keluaran build. Tidak ada butir DoD yang dikecualikan; progres penerimaan di Monitoring Pesanan menunggu kontrak API (F-2), tahap yang sudah ber-BAST dan data basi dari dialog hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-004.md) |

### `FE-PBJ-KP-005` ✅ — Pemeriksaan, BAST, dan tampilan baca PO/GR

| Aspek | Isi |
| --- | --- |
| Outcome | Pemeriksa mencatat hasil pemeriksaan sekali simpan dan mengunduh BAST untuk ditandatangani. Petugas Pengadaan melihat nomor PO dan GR tanpa perlu izin Finance |
| Cakupan | Menu 9: Serah Terima Barang (`-11`), Pemeriksaan Barang/Jasa dan Serah Terima Pengerjaan (`-12` dengan saringan awal berbeda), BAST (`-14`, daftar, detail, unduh PDF); menu 7: Purchase Order (PO) (`-07`); `-13` Catat Pemeriksaan (barang: nomor GR, kuantitas dikirim/diterima/ditolak; jasa: hasil; NCR awal untuk yang ditolak); tab Pemeriksaan & BAST `-03` dengan aksi Batalkan beralasan; tautan Finance di `-07` dan `-11` hanya bila pengguna memegang `FinancePurchaseOrder : Read`/`FinanceGoodsReceipt : Read`; `inspection-service.js` |
| Kontrak | `PBJ-KP-API` §Procurement Inspection, §Procurement BAST, `purchasing-references`; izin `ProcurementInspection : Read, Create, Cancel` |
| Dependency | `FE-PBJ-KP-003`, `BE-PBJ-KP-008` [BE] |
| Acceptance criteria | (1) `AT-KP-22` dan `UAT-KP-06`: 10 kursi roda, 8 diterima, 2 ditolak dengan NCR kritis → BAST 8 unit dan NCR tampil. (2) `AT-KP-20` dan `UAT-KP-07`: pencatat kontrak yang mencoba memeriksa mendapat pesan penolakan. (3) `AT-KP-21`: nomor GR ganda di paket yang sama → pesan menyebut nomornya. (4) `AT-KP-52`: daftar PO dan GR tampil; tautan Finance tidak tampil tanpa izin Finance. (5) Pembatalan pemeriksaan meminta alasan. (6) Baris filter satu baris di `-07`, `-11`, `-12`, `-14` |
| Verifikasi | Playwright pemeriksa, pencatat kontrak, aktor dengan dan tanpa izin Finance |
| DoD | Kriteria + laporan |
| **Status** | ✅ Selesai — 10 Desember 2026. Kriteria (1)–(6) terbukti di layar dengan aktor non-SuperAdmin pemeriksa unit IGD (`ProcurementInspection : Read, Create, Cancel`, tanpa izin Finance), pencatat kontrak Tim Pengadaan, dan pembaca berizin `FinancePurchaseOrder`/`FinanceGoodsReceipt : Read` (Playwright 16/16 `PASS` dalam satu jalan): 10 kursi roda, 8 diterima, 2 ditolak dengan NCR kritis → BAST 8 unit dan NCR Kritis Terbuka tampil di kartu hasil, tab `-03`, dan detail BAST, PDF BAST terunduh (`AT-KP-22`, `UAT-KP-06`); pencatat kontrak → 403 `PBJ-VAL-171` "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya." (`AT-KP-20`, `UAT-KP-07`); GR ganda → 409 `PBJ-VAL-173` dengan nomor GR dan pemeriksaan pemakainya (`AT-KP-21`); daftar PO dan GR tampil, Buka di Finance hanya bagi pemegang izin Finance (`AT-KP-52`); Batalkan meminta alasan, NCR terbuka → pesan server di dialog; baris saringan satu baris di `-07`, `-11`, `-12`, `-14`; fixture lewat API dibersihkan (soft-delete), matriks Wfl uji dicabut. ESLint 23 berkas exit 0; grep anti-regresi bersih. `npm run build` pengguna `PASS` 10 Desember 2026 10.27.56 atas versi akhir; tujuh route baru ada di keluaran build. Tidak ada butir DoD yang dikecualikan; riwayat per pemeriksaan belum tampil (F-6), tautan Finance membuka daftar Finance (F-2), data basi saat batal dan `PBJ-VAL-174`/`175` dari server hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-005.md) |

### `FE-PBJ-KP-006` ✅ — Ketidaksesuaian

| Aspek | Isi |
| --- | --- |
| Outcome | Pemeriksa melihat NCR yang masih terbuka, mencatat NCR susulan, dan menutup NCR sesudah tindak lanjut vendor terbukti |
| Cakupan | Menu 9 Ketidaksesuaian (`-15` daftar dengan saringan tingkat, status, tindak lanjut; detail; aksi Tutup dengan catatan); tab NCR `-03` dengan aksi Catat NCR susulan; `nonconformance-service.js` |
| Kontrak | `PBJ-KP-API` §Procurement Non Conformance; izin `ProcurementNonConformance : Read, Create, Close` |
| Dependency | `FE-PBJ-KP-005`, `BE-PBJ-KP-009` [BE] |
| Acceptance criteria | (1) `AT-KP-25`: tutup tanpa catatan → galat di isian; dengan catatan → "Ditutup". (2) NCR susulan hanya dapat dibuat dari pemeriksaan berlaku. (3) Baris filter satu baris di `-15` |
| Verifikasi | Playwright pemeriksa |
| DoD | Kriteria + laporan |
| **Status** | ✅ Selesai — 10 Desember 2026. Kriteria (1)–(3) terbukti di layar dengan aktor non-SuperAdmin pemeriksa unit IGD (`ProcurementNonConformance : Read, Create, Close`), pembaca (`Read`), dan Tim Pengadaan tanpa izin NCR: tutup tanpa catatan → galat "Tuliskan tindak lanjut yang sudah dilakukan." di isian tanpa request, dengan catatan → "Ditutup" (`AT-KP-25`; server 422 `PBJ-VAL-179` juga diuji); NCR susulan hanya menawarkan pemeriksaan berlaku, pemeriksaan yang dibatalkan sesudah dipilih → 409 `PBJ-VAL-160` di dialog, NCR susulan barang dan jasa tercatat; baris saringan `-15` satu baris dan seluruh kolom terlihat pada 1600 px; detail NCR dengan riwayat; fixture lewat API dibersihkan (soft-delete), matriks Wfl uji dicabut. Playwright: jalan 1 10/16 `PASS` (enam `FAIL` karena selektor skrip), diulang 5/5 `PASS`, tata letak 1/1 `PASS`. ESLint 13 berkas exit 0; grep anti-regresi bersih. `npm run build` pengguna `PASS` 10 Desember 2026 14.24.27 atas versi akhir, termasuk penggabungan kolom daftar `-15` (F-8; build pertama 14.06.16 juga `PASS`); route `handovers/nonconformances` dan `[slug]` ada di keluaran build. Tidak ada butir DoD yang dikecualikan; riwayat per pemeriksaan tetap belum tampil (F-9), data basi saat tutup dan kontrak berstatus akhir hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-006.md) |

### `FE-PBJ-KP-007` ✅ — Addendum

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan menyusun addendum sambil melihat perbandingan sekarang vs usulan dan dampaknya ke pagu tiap unit. Penyetuju melihat tanda "melewati pagu" sebelum memutus |
| Cakupan | Menu 7 Perubahan Kontrak (`-05`); `-06` form dan detail addendum (jenis perubahan, alasan, tanggal akhir baru, barang yang ada: kuantitas dan harga baru, tahap dan termin usulan, pratinjau komitmen per unit dengan tanda "melewati pagu"); tab Addendum `-03` dengan tombol "+ Addendum" bila tidak ada addendum berjalan; `-17` jenis `PBJ_CONTRACT_ADDENDUM`; `addendum-service.js` |
| Kontrak | `PBJ-KP-API` §Procurement Contract Addendum; izin `ProcurementContractAddendum : Read, Create, Update, Submit` |
| Dependency | `FE-PBJ-KP-003`, `BE-PBJ-KP-010` [BE] |
| Acceptance criteria | (1) `AT-KP-30`: termin belum disesuaikan → galat dari server. (2) `AT-KP-31` dan `UAT-KP-08`: kenaikan melewati sisa pagu menampilkan tanda di form dan di tugas penyetuju; sesudah disetujui nilai kontrak berubah. (3) `AT-KP-33` dan `UAT-KP-09`: kuantitas di bawah yang sudah diterima → ditolak. (4) `AT-KP-34`: tombol "+ Addendum" tidak tersedia selama addendum lain berjalan; 409 dari server tetap ditangani. (5) Barang baru tidak dapat ditambahkan (`PBJ-DEC-133`). (6) Baris filter satu baris di `-05` |
| Verifikasi | Playwright Tim Pengadaan dan penyetuju; matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat |
| DoD | Kriteria + regresi Antrean Persetujuan + laporan |
| **Status** | ✅ Selesai — 10 Desember 2026. Kriteria (1)–(6) terbukti di layar dengan aktor non-SuperAdmin Tim Pengadaan (`ProcurementContractAddendum : Read, Create, Update, Submit`), penyetuju (`ApprovalInbox` + `ProcurementContractAddendum : Read`), dan pembaca kontrak tanpa izin addendum, memakai matriks `Wfl` uji `PBJ-KTR-ADD` (langkah 01 + langkah bersyarat 02 `PBJ_OVER_BUDGET`): termin belum disesuaikan → 422 `PBJ-VAL-166` di kartu Termin (`AT-KP-30`); kursi roda 10 → 12 melewati sisa pagu Rp 2.025.000 → badge "Melewati sisa pagu", catatan langkah bersyarat, dan pratinjau komitmen "Melewati pagu" di Detail Addendum, antrean `-17` memuat langkah 2 "Persetujuan perubahan melewati sisa pagu", sesudah dua langkah disetujui nilai `SPK` menjadi Rp 34.390.000 (`AT-KP-31`, `UAT-KP-08`); kursi 7 di bawah 8 yang diterima → 422 `PBJ-VAL-170` di kartu Barang (`AT-KP-33`, `UAT-KP-09`); "+ Addendum" diganti catatan selama addendum berjalan dan 409 `PBJ-VAL-168` tampil di form (`AT-KP-34`); tanpa tombol tambah barang (`PBJ-DEC-133`); baris saringan `-05` satu baris; regresi `-17` Persiapan Paket disetujui; fixture lewat API dibersihkan (soft-delete), matriks `Wfl` uji dicabut. Playwright: `proc` 6/8, cek ulang 1/1, `appr` 3/4, `after` 4/4, `ro` 1/1, `applied` 1/1 `PASS`; setiap `FAIL` berasal dari skrip (selektor peka huruf, ekspektasi tanda di baris draf, selektor `main`) dan unsurnya terbukti lewat cek ulang atau tangkapan layar. ESLint 21 berkas dan `npm run lint:errors` exit 0; grep anti-regresi bersih. `npm run build` pengguna `PASS` 10 Desember 2026 15.55.38 atas versi akhir, termasuk perbandingan jadwal/termin bertumpuk dan keterangan "sudah diterapkan" (F-4, F-5; build pertama 15.06.33 juga `PASS`); route `contracts/addenda`, `addenda/new`, `addenda/[slug]` ada di keluaran build. Tidak ada butir DoD yang dikecualikan; Ubah draf, Tarik pengajuan, Sinkronkan, dan data basi hanya review kode; potret nilai sebelum addendum belum ada di backend (temuan). [Laporan](../task/report/frontend/FE-PBJ-KP-007.md) |

### `FE-PBJ-KP-008` ✅ — Penyelesaian, pemutusan, dan keterjangkauan

| Aspek | Isi |
| --- | --- |
| Outcome | Manajer menutup kontrak yang tuntas atau memutus kontrak bermasalah dari layar, dan setiap layar sub-modul dapat dijangkau dari menu atau layar induknya |
| Cakupan | Menu 9 Penyelesaian (`-01` kontrak berjalan yang siap atau menunggu selesai); aksi Selesaikan (dengan alasan pengecualian bila ada NCR kritis terbuka) dan Putuskan (alasan wajib) di `-03`; `-17` jenis `PBJ_CONTRACT_COMPLETION` dan `PBJ_CONTRACT_TERMINATION`; pemeriksaan keterjangkauan seluruh layar `-01`..`-17` |
| Kontrak | `PBJ-KP-API` `complete`, `terminate`; izin `ProcurementContract : Complete, Terminate` |
| Dependency | `FE-PBJ-KP-004`, `FE-PBJ-KP-006`, `FE-PBJ-KP-007`, `BE-PBJ-KP-011` [BE] |
| Acceptance criteria | (1) `AT-KP-40`: masih ada yang belum diterima → pesan "belum lengkap diterima". (2) `AT-KP-41`: kontrak selesai tanpa tombol aksi. (3) `AT-KP-42` dan `UAT-KP-10`: pengecualian disetujui → selesai. (4) `AT-KP-43`, `44` dan `UAT-KP-11`: pemutusan disetujui → Diputus dan termin "Tidak berlaku"; ditolak → kembali berjalan. (5) `AT-KP-63`: setiap layar `-01`..`-17` terjangkau dari butir menu atau layar induknya; tangkapan layar per butir menu |
| Verifikasi | Playwright Manajer Pengadaan dan penyetuju; Playwright per butir menu; matriks `Wfl` uji dicabut sesudahnya |
| DoD | Kriteria + laporan |
| **Status** | ✅ Selesai — 11 Desember 2026. Kriteria (1)–(5) terbukti di layar dengan aktor non-SuperAdmin Manajer Pengadaan (`ProcurementContract : Complete, Terminate` beserta izin baca dan pantau), penyetuju (`ApprovalInbox`), dan pembaca kontrak (`ProcurementContract : Read` saja, tanpa tombol Selesaikan/Putuskan), memakai matriks `Wfl` uji `PBJ-KTR-SELESAI` dan `PBJ-KTR-PUTUS`: kursi roda baru 5/15 diterima → dialog "Barang belum lengkap diterima … sisa 10" tanpa isian alasan dan tombol nonaktif (`AT-KP-40`); SPK diterima penuh tanpa NCR kritis → langsung Selesai, hero hanya Kembali dan 0 tombol aksi di 11 tab (`AT-KP-41`); NCR kritis terbuka → "Ajukan Pengecualian" lalu disetujui di `-17` jenis Penyelesaian Kontrak → Selesai (`AT-KP-42`, `UAT-KP-10`); Putuskan beralasan → ditolak penyetuju → kembali Aktif dengan termin tetap (`AT-KP-44`), diajukan lagi dan disetujui di `-17` jenis Pemutusan Kontrak → Diputus, termin 2 "Tidak berlaku", komitmen Rp 4.750.000 = nilai ber-BAST (`AT-KP-43`, `UAT-KP-11`); 20 butir menu dibuka lewat sidebar dengan satu tangkapan layar per butir dan layar anak `-02`, `-03`, `-13`, detail `-14`/`-15` dijangkau dari induknya (`AT-KP-63`). Uji layar 17/17 `PASS` (dua butir lewat cek ulang selektor huruf kapital CSS). ESLint 12 berkas dan `npm run lint:errors` exit 0; build pengguna `PASS` 11 Desember 2026 09.05.50 atas versi akhir. Matriks `Wfl` uji dinonaktifkan, alasan tolak uji dihapus, data uji dibersihkan (soft-delete). Delta: daftar tanpa tanda siap ditutup (F-1); Tolak tetap di Kotak Masuk Terpadu (F-2). Tidak diuji di layar: Tarik pengajuan penutupan, data basi, tolakan server di dialog, kontrak jasa. [Laporan](../task/report/frontend/FE-PBJ-KP-008.md) |

### `FE-PBJ-KP-009` ✅ — Arsip kontrak dapat diunggah saat kontrak Aktif

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan mengunggah jaminan pelaksanaan atau jaminan uang muka yang datang sesudah kontrak disetujui langsung dari Detail Kontrak. **Contoh:** SPK-000004 sudah Aktif; bank menyerahkan jaminan pelaksanaan seminggu kemudian. Tim Pengadaan membuka tab Lampiran, memilih kategori `JAMINAN`, lalu mengunggah berkasnya. Sesudah kontrak Selesai, arsip hanya dapat dibaca |
| Jejak | `PBJ-DEC-142` (approved 4 Desember 2026), `PBJ-DEC-128`; FR-KP-062; `PBJ-KP-PERM` 1.1 bagian 4.1 baris `PBJ_CONTRACT` (`PBJ-DEC-148`); temuan uji layar `BE-PBJ-017` 11 Desember 2026 ([laporan](../../perencanaan-permintaan/task/report/backend/BE-PBJ-017.md) bagian 7) |
| Masalah sekarang | `use-contract-detail.jsx` memakai satu penanda `editable` (`CONTRACT_EDITABLE_STATUSES` = `DRAFT`, `RETURNED`) untuk Ubah draf dan panel Lampiran. `contract-detail-view.jsx` mengirim `readOnly={!detail.editable \|\| !canUpdate}` ke `ProcurementAttachmentPanel`. Akibatnya panel hanya baca saat `ACTIVE`, padahal server menerima unggah (`BE-PBJ-KP-005` D-1, `BE-PBJ-KP-006` `K6-07`, `BE-PBJ-017` D-1). Laporan `FE-PBJ-KP-003` mencatat "lampiran baca saja" untuk status Aktif; catatan itu yang dikoreksi task ini |
| Cakupan | Penanda jendela unggah arsip yang terpisah dari penanda ubah draf di `use-contract-detail.jsx` (status `DRAFT`, `RETURNED`, `ACTIVE`); panel Lampiran tab `-03` di `contract-detail-view.jsx` memakai penanda itu bersama izin `ProcurementContract : Update`; Ubah draf dan Ajukan tetap hanya `DRAFT`/`RETURNED`. Bunyi teks bantuan panel saat hanya baca: `DEV_DISCRETION` |
| Di luar cakupan | Perubahan `ProcurementAttachmentPanel` shared, service lampiran, dan backend; panel lampiran addendum, pemeriksaan, dan NCR (`FE-PBJ-KP-010`); sebab penolakan yang lebih tepat dari server (`BE-PBJ-018` ⛔ [PP]) |
| Kontrak | `PBJ-KP-PERM` 1.1 bagian 4.1; `PBJ-PP-API` 1.6 §Common Attachment (unggah 201, galat 409/422 dengan `errors.code` `PBJ-VAL-080`..`083` sejak `BE-PBJ-017`); izin `ProcurementContract : Update`, `ProcurementAttachment : Read, Upload`; kategori bernilai butuh `ProcurementContract : ReadPrice` |
| Reuse | `ProcurementAttachmentPanel` (prop `readOnly`, `categoryOptions`, `categoryRequired`), `useAttachmentCategoryOptions`, `use-contract-detail.jsx`; seluruhnya `REUSE`, tanpa komponen baru |
| Dependency | `FE-PBJ-KP-008` ✅ (perubahan terakhir pada `contract-detail-view.jsx` dan status penutupan), `BE-PBJ-KP-005` ✅ [BE] |
| Acceptance criteria | (1) Kontrak `ACTIVE`, aktor memegang `ProcurementContract : Update` dan `ProcurementAttachment : Upload`: tombol unggah tampil, unggah kategori `JAMINAN` berhasil dan berkas muncul di daftar, Tarik dan Ganti versi tersedia untuk lampiran berlaku. (2) Kontrak `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, atau `TERMINATION_PENDING_APPROVAL`: panel hanya baca; minimal `PENDING_APPROVAL` dibuktikan di layar. (3) Kontrak `COMPLETED`, `TERMINATED`, atau `REJECTED`: panel hanya baca; minimal satu status final dibuktikan di layar. (4) Aktor tanpa `ProcurementContract : Update` pada kontrak `ACTIVE`: panel hanya baca. (5) Aktor tanpa `ReadPrice`: pilihan kategori hanya "Lainnya" dan arsip bernilai tidak tampil (regresi `AT-KP-50`). (6) Kontrak `ACTIVE`: Ubah draf dan Ajukan tetap tidak tampil; regresi `DRAFT`/`RETURNED`: unggah tetap bisa. (7) Unggah yang ditolak server (409 atau 422) menampilkan pesan server di panel |
| Verifikasi | Playwright aktor non-SuperAdmin: Tim Pengadaan (`Update`, `Upload`, `ReadPrice`), pembaca kontrak tanpa `Update`, staf tanpa `ReadPrice`. Fixture lewat API; kontrak `ACTIVE` lewat matriks `Wfl` uji `PBJ-KTR` yang dipasang lalu dicabut; data uji dibersihkan (soft-delete). ESLint berkas tersentuh dan `npm run lint:errors`; grep anti-regresi; build oleh pengguna |
| Risiko | Penanda baru ikut dipakai aksi lain sehingga Ubah draf terbuka saat `ACTIVE`. Mitigasi: kriteria (6) |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-KP-009.md` |
| **Status** | ✅ Selesai — 11 Desember 2026. Kriteria (1)–(7) terbukti di layar dengan aktor non-SuperAdmin Tim Pengadaan, pembaca tanpa `Update`, dan staf tanpa `ReadPrice` atas empat SPK fixture (Draf, Menunggu Persetujuan, Aktif, Selesai); Playwright 9/9 `PASS` dalam satu jalan: unggah Jaminan saat Aktif → 201, Ganti versi → v2, Tarik → 200; hanya baca saat Menunggu Persetujuan dan Selesai; tanpa `Update` hanya baca; tanpa `ReadPrice` kategori hanya Lainnya dan arsip bernilai tersembunyi; Ubah draf dan Ajukan tetap tertutup saat Aktif, regresi Draf; berkas palsu → 422 `PBJ-VAL-081` tampil di panel. ESLint 2 berkas dan `npm run lint:errors` exit 0; grep anti-regresi bersih. `npm run test:unit` tidak jalan di Node v20.20.0 (skrip glob); lewat folder 162 kegagalan di modul lain, tidak terkait task. Matriks `Wfl` uji dicabut, data uji dibersihkan (soft-delete). `npm run build` pengguna `PASS` 11 Desember 2026 atas versi akhir (artefak `.next` 16.13–16.15 WIB, `trace-build` 16.15.16, lebih baru dari kedua berkas task 13.10; route `contracts/[slug]` ada di keluaran build dan chunk statis memuat `attachmentsEditable`). Tidak ada butir DoD yang dikecualikan. Status `RETURNED`, dua status menunggu penutupan, `TERMINATED`, dan `REJECTED` hanya review kode. [Laporan](../task/report/frontend/FE-PBJ-KP-009.md) |

### `FE-PBJ-KP-010` ✅ — Lampiran addendum, pemeriksaan, dan NCR di layar

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ Selesai — 14 Desember 2026. Kriteria (1)–(7) terbukti di layar dengan aktor non-SuperAdmin Tim Pengadaan, pemeriksa, staf tanpa `ReadPrice`, dan staf tanpa `ProcurementAttachment : Read` atas SPK fixture Aktif, Selesai, dan Menunggu Persetujuan; Playwright 21/21 `PASS` dalam satu jalan: tab Lampiran addendum (Naskah addendum 201, Ganti versi v2, Tarik 200, hanya baca sesudah Ajukan, tanpa `ReadPrice` hanya Lainnya); tombol Lampiran di kelima baris pemeriksaan, Foto 201 dari `-03` dan BAST bertanda tangan 201 dari `-14` dengan daftar yang sama; NCR dua Foto 201 lalu hanya baca sesudah ditutup; hanya baca untuk pemeriksaan batal, kontrak Selesai, dan Tim Pengadaan tanpa `ProcurementInspection : Create`; berkas palsu 422 `PBJ-VAL-081` dan balapan pembatalan 409 `PBJ-VAL-083` tampil dengan dokumen dimuat ulang di `-03` dan `-14`; tanpa `ProcurementAttachment : Read` wilayah Lampiran tidak tampil; regresi arsip kontrak dan lampiran paket. ESLint 12 berkas dan `npm run lint:errors` exit 0; grep anti-regresi bersih; `lifecycle-approval-wiring.test.mjs` 7/7. Matriks `Wfl` uji dicabut, data uji dibersihkan (soft-delete). `npm run build` pengguna `PASS` 14 Desember 2026 atas versi akhir (Next.js 16.2.12 Turbopack, 10.53.57–10.57.04 WIB, 186,6 detik; `trace-build` lengkap sampai `run-typescript`, `static-generation`, `output-standalone`; lebih baru dari berkas task terakhir 09.28; route `contracts/addenda/[slug]`, `contracts/[slug]`, `handovers/basts/[slug]` ada di keluaran build dan chunk statis memuat "Tutup Lampiran" dan "Lampiran pemeriksaan"). Tidak ada butir DoD yang dikecualikan. Temuan di luar cakupan: tab Lampiran arsip kontrak `-03` belum memeriksa `ProcurementAttachment : Read` (review kode). [Laporan](../task/report/frontend/FE-PBJ-KP-010.md) |
| Outcome | Pemeriksa melampirkan foto dan BAST bertanda tangan ke pemeriksaannya dan menambah foto ke NCR yang masih terbuka. Tim Pengadaan melampirkan naskah addendum. Semuanya hanya selama jendela unggah `PBJ-KP-PERM` 1.2 bagian 4.1 terbuka; di luar jendela lampiran tetap dapat dibaca dan diunduh. **Contoh:** PMR-000007 menerima 8 kursi roda dan menolak 2. Pemeriksa membuka BAST-000004, mengunduhnya, meminta tanda tangan, lalu mengunggah berkasnya berkategori BAST bertanda tangan dari wilayah Lampiran pemeriksaan. Foto rangka bengkok diunggah ke NCR-000003. Sesudah NCR ditutup, foto susulan tidak dapat ditambah |
| Jejak | `PBJ-DEC-143`, `149`, `150`; `FR-KP-063`..`065`; `UAT-KP-13`..`15`; `AT-KP-65`..`68`; `03-frontend-architecture.md` amandemen A-1 bagian 4.4; `PBJ-KP-PERM` 1.2 bagian 4.1; backend `BE-PBJ-KP-005` ✅ D-2..D-4 dan `BE-PBJ-017` ✅ D-2 [PP] |
| Masalah sekarang | Backend sudah membuka unggah untuk ketiga jenis dokumen, tetapi frontend `1bf688861` tidak punya panel lampiran di Detail Addendum (`contract-addendum-detail-view.jsx`), tab Pemeriksaan & BAST (`contract-inspection-tab.jsx`), Detail BAST (`contract-bast-detail-view.jsx`), maupun Detail NCR (`contract-nonconformance-detail-view.jsx`). `PBJ-DEC-143` tidak terjangkau dari layar |
| Cakupan | (a) Konstanta kategori lampiran addendum (`ADDENDUM` tertutup harga, `LAINNYA`), pemeriksaan (`BAST`, `FOTO`, `LAINNYA`), dan NCR (`FOTO`, `LAINNYA`) di `procurement-constants.jsx`, berbentuk sama dengan `CONTRACT_ATTACHMENT_CATEGORIES`. (b) Detail Addendum: wilayah Lampiran `PBJ_CONTRACT_ADDENDUM`; jendela = addendum `DRAFT`/`RETURNED` dan `contractStatus` `ACTIVE`; izin `ProcurementContractAddendum : Update`; kategori menurut `canViewPrice`. (c) Tab Pemeriksaan & BAST: tombol Lampiran di setiap baris pemeriksaan (termasuk tanpa BAST dan yang batal) membuka panel `PBJ_INSPECTION`; jendela = baris `RECORDED` dan kontrak bukan `COMPLETED`/`TERMINATED`/`REJECTED`; izin `ProcurementInspection : Create`. (d) Detail BAST: wilayah "Lampiran pemeriksaan {nomor}" untuk `inspectionId`; jendela dari `fetchInspection(inspectionId)` (`status`, `contractStatus`); gagal membaca pemeriksaan → panel hanya baca. (e) Detail NCR: wilayah Lampiran `PBJ_NCR`; jendela = NCR `OPEN` dan kontrak belum final; izin `ProcurementNonConformance : Create`. (f) Tanpa `ProcurementAttachment : Read`, wilayah dan tombol Lampiran tidak ditampilkan (03-FE bagian 4.4.1 butir 1). (g) 409 `PBJ-VAL-083` dari panel → dokumen induk dimuat ulang (bagian 4.4.1 butir 2). Bila panel bersama perlu memberi tahu induknya, tambahkan prop opsional pada `ProcurementAttachmentPanel` tanpa mengubah perilaku bawaannya. (h) Bentuk pembuka panel per baris pemeriksaan (dialog, baris dibentangkan, atau bagian), letak wilayah di `-06` dan `-15` (tab atau bagian), dan bunyi label kategori: `DEV_DISCRETION` |
| Di luar cakupan | Backend dan service lampiran; perubahan perilaku bawaan `ProcurementAttachmentPanel`; layar Detail Pemeriksaan baru (ditolak `PBJ-DEC-149`); panel di form Catat Pemeriksaan, kartu hasil simpannya, dan form buat addendum (03-FE bagian 4.4.1 butir 3); penyamaan tab Lampiran kontrak yang sudah ada bagi pengguna tanpa `ProcurementAttachment : Read` (dicatat sebagai temuan bila terlihat); pesan `PBJ-VAL-083` yang menyebut sebab sebenarnya (`BE-PBJ-018` ⛔ [PP]); penambahan `ProcurementAttachment : Read` ke bundel Penyetuju (tindakan admin Akses Role) |
| Kontrak | Set 1.2 (`approved`, `PBJ-DEC-150`): `03-frontend-architecture.md` A-1 bagian 4.4; `PBJ-KP-PERM` 1.2 bagian 4.1; `PBJ-KP-MVP` 1.2 `FR-KP-063`..`065`; `PBJ-KP-TEST` 1.2 `AT-KP-65`..`68`; `PBJ-KP-API` 1.2 (detail addendum, pemeriksaan, BAST, NCR — kolom `status`, `contractStatus`, `canViewPrice`, `inspectionId` sudah ada); `PBJ-PP-API` 1.6 §Common Attachment (unggah 201; 409/422 dengan `errors.code` `PBJ-VAL-080`..`083`). Izin `ProcurementAttachment : Read, Upload`; `ProcurementContractAddendum : Update`; `ProcurementInspection : Create`; `ProcurementNonConformance : Create`; kategori `ADDENDUM` butuh `ProcurementContract : ReadPrice` |
| Reuse | `ProcurementAttachmentPanel` (prop `readOnly`, `categoryOptions`, `categoryRequired`, `onChanged`) `REUSE`; pola penanda jendela dan `useAttachmentCategoryOptions` (lokal di `contract-detail-view.jsx`, boleh diangkat menjadi helper bersama sub-modul) dari `FE-PBJ-KP-009`; `fetchInspection` di `inspection-service.js`; hook detail addendum, BAST, dan NCR yang sudah ada. Tanpa komponen baru; gerbang keputusan base component dijalankan builder |
| Dependency | `FE-PBJ-KP-009` ✅ (pola penanda jendela unggah per status dan kategori tertutup harga), `BE-PBJ-017` ✅ [PP] (unggah 201 dan `errors.code` `PBJ-VAL-080`..`083` yang ditampilkan panel) |
| Acceptance criteria | (1) `AT-KP-65`, `UAT-KP-15`: addendum `DRAFT` dari kontrak `ACTIVE`, Tim Pengadaan (`Update`, `Upload`, `ReadPrice`) memilih Naskah addendum lalu mengunggah → 201 dan berkas tampil; Ganti versi → v2; Tarik → 200. Sesudah diajukan (`PENDING_APPROVAL`) panel hanya baca. Pembaca tanpa `ReadPrice` hanya ditawari Lainnya dan tidak melihat naskah. (2) `AT-KP-66`, `UAT-KP-13`: pemeriksaan `RECORDED`, pemeriksa (`ProcurementInspection : Create`, `Upload`, tanpa `ReadPrice`) mengunggah Foto dari tombol Lampiran baris tab `-03` → 201, lalu BAST bertanda tangan dari Detail BAST → 201; daftar sama di kedua tempat; pemeriksaan yang seluruhnya ditolak (tanpa BAST) punya tombol Lampiran. (3) `AT-KP-67`, `UAT-KP-13`, `14`: NCR `OPEN`, dua Foto → 201 ×2; sesudah NCR ditutup panel hanya baca dan kedua foto dapat diunduh. (4) `AT-KP-68` (a), (b), `UAT-KP-14`: pemeriksaan `CANCELLED` dan kontrak `COMPLETED` → panel `-03`, `-14`, `-15` tanpa Unggah, Ganti versi, Tarik, unduh tetap 200; Tim Pengadaan tanpa `ProcurementInspection : Create` → hanya baca di `-03` dan `-14`. (5) `AT-KP-68` (c), (d): berkas palsu → 422 `PBJ-VAL-081` tampil di panel; pemeriksaan dibatalkan dari tab lain lalu unggah dari layar yang masih terbuka → 409 `PBJ-VAL-083` tampil, dokumen dimuat ulang, panel menjadi hanya baca. (6) Pengguna tanpa `ProcurementAttachment : Read`: wilayah dan tombol Lampiran tidak tampil di `-06`, baris pemeriksaan `-03`, `-14`, `-15`. (7) Regresi: arsip kontrak tab Lampiran `-03` (`FE-PBJ-KP-009`: unggah saat `ACTIVE`, hanya baca saat `PENDING_APPROVAL`); Ubah/Ajukan addendum, Batalkan pemeriksaan, Tutup NCR, Unduh BAST tetap berfungsi; bila `ProcurementAttachmentPanel` mendapat prop baru, satu layar lampiran PR atau paket ikut diuji |
| Verifikasi | Playwright aktor non-SuperAdmin: Tim Pengadaan (`ProcurementContractAddendum : Update`, `ProcurementAttachment : Read, Upload`, `ReadPrice`), pemeriksa (`ProcurementInspection : Create, Cancel`, `ProcurementNonConformance : Create, Close`, `ProcurementAttachment : Read, Upload`, tanpa `ReadPrice`), pembaca tanpa `ReadPrice`, dan pengguna tanpa `ProcurementAttachment : Read`. Fixture lewat API: kontrak `ACTIVE` lewat matriks `Wfl` uji `PBJ-KTR`, addendum draf dan diajukan lewat `PBJ-KTR-ADD`, pemeriksaan dengan BAST dan NCR kritis, pemeriksaan yang seluruhnya ditolak, pemeriksaan batal, kontrak `COMPLETED`. Matriks uji dicabut dan data uji dibersihkan (soft-delete). ESLint berkas tersentuh dan `npm run lint:errors`; grep anti-regresi (warna literal, override typography); build oleh pengguna |
| Risiko | (a) Penanda jendela keliru sehingga tombol muncul di luar jendela; server tetap menolak dengan 409 — mitigasi kriteria (4), (5). (b) Prop baru di panel bersama mengubah lampiran sub-modul lain — mitigasi: prop opsional, perilaku bawaan tetap, regresi kriteria (7). (c) Detail BAST memanggil satu endpoint tambahan; bila gagal panel hanya baca (tertutup bila ragu). Pemilik: builder frontend; wewenang UI: Pengguna sesi (`PBJ-FE-002`) |
| DoD | Kriteria (1)–(7) + laporan `task/report/frontend/FE-PBJ-KP-010.md` + tanda status di roadmap ini dan `requirement-traceability.md` |

### `FE-PBJ-KP-011` ✅ — Tab Lampiran arsip kontrak mengikuti izin baca lampiran

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ Selesai, 14 Desember 2026. Kriteria (1)–(5) terbukti di layar: uji layar 16/16 `PASS` satu jalan (aktor non-SuperAdmin `nr`, `ro`, `ru`, `proc`, `insp`; 0 request `GET /attachments` `PBJ_CONTRACT` tanpa izin baca, termasuk `?tab=attachments` muat penuh). ESLint berkas dan `npm run lint:errors` exit 0; grep anti-regresi bersih; data uji dibersihkan (soft-delete); `npm run build` pengguna `PASS` (13.47.57–13.50.47 WIB, 169,6 detik). Tanpa butir DoD yang dikecualikan. Laporan [FE-PBJ-KP-011](../task/report/frontend/FE-PBJ-KP-011.md). Tanpa gerbang; prasyarat `FE-PBJ-KP-010` ✅. Ditambahkan pada revisi 4 (14 Desember 2026) atas pilihan pengguna sesi |
| Outcome | Pengguna yang boleh membaca kontrak tetapi tidak memegang `ProcurementAttachment : Read` tidak lagi melihat tab Lampiran yang pasti gagal dimuat. Pemegang izin tetap bekerja seperti sekarang. **Contoh:** staf IGD dengan bundel Unit Peminta (`ProcurementContract : Read` saja, `PBJ-DEC-139`) membuka SPK-000037 milik unitnya. Hari ini tab Lampiran tampil, lalu panelnya gagal memuat karena server menjawab 403. Sesudah task ini tab itu tidak ada, sama seperti wilayah Lampiran di Detail Addendum, tab Pemeriksaan & BAST, Detail BAST, dan Detail NCR. Tim Pengadaan tetap melihat tab Lampiran dan tetap dapat mengunggah jaminan selama kontrak Aktif |
| Jejak | Gap G-12 (`testing/readiness-report.md` bagian 9.6, audit ulang 14 Desember 2026); `FR-KP-062`; `PBJ-KP-PERM` 1.2 bagian 4 ("Membaca lampiran butuh `ProcurementAttachment : Read`"); `03-frontend-architecture.md` A-1 bagian 4.4.1 butir 1; `PBJ-FE-003`; bundel `PBJ-DEC-139` (Penyetuju, Keuangan, dan Unit Peminta tanpa `ProcurementAttachment : Read`) |
| Masalah sekarang | `contract-detail-view.jsx` (`cd09cce4c`): daftar `TABS` memuat `attachments` tanpa syarat; `visibleTabs` (baris 410) hanya menyaring tab Addendum; panel arsip (baris 499–501) dirender tanpa memeriksa `canReadAttachment`, padahal nilai itu sudah dibaca di baris 237 untuk lampiran pemeriksaan (`FE-PBJ-KP-010`). Route `contracts/[slug]/page.jsx` meneruskan `?tab=` sebagai `initialTab`, sehingga `?tab=attachments` dapat membuka tab itu langsung |
| Cakupan | (a) Tab Lampiran disaring dari `visibleTabs` bila pengguna tanpa `ProcurementAttachment : Read`, memakai pola penyaring tab Addendum di berkas yang sama. (b) Panel arsip hanya dirender bila tab Lampiran terpilih **dan** pengguna memegang izin itu. (c) Tab awal: bila `initialTab` atau tab aktif adalah Lampiran sedangkan pengguna tanpa izin, layar menampilkan tab pertama yang terlihat; caranya `DEV_DISCRETION`. (d) Perilaku pemegang izin tidak berubah: jendela unggah arsip (`FE-PBJ-KP-009`), kategori tertutup harga, Ubah draf |
| Di luar cakupan | Backend dan service lampiran; perubahan `ProcurementAttachmentPanel`; penambahan `ProcurementAttachment : Read` ke bundel Penyetuju, Keuangan, atau Unit Peminta (tindakan admin Akses Role, syarat K-2); panel lampiran di sub-modul lain yang juga belum memeriksa izin baca (Detail Paket, Detail RFQ, dokumen PR, dokumen vendor), milik roadmap sub-modul masing-masing; perbaikan teks baris Lampiran Detail Kontrak di `03-frontend-architecture.md` bagian 4 (delta dokumentasi, `requirement-traceability.md` bagian 6) |
| Kontrak | Set 1.2 (`PBJ-DEC-150`), tanpa perubahan: `PBJ-KP-PERM` 1.2 bagian 4; `03-frontend-architecture.md` bagian 4 baris Lampiran Detail Kontrak dan A-1 bagian 4.4.1 butir 1; `PBJ-PP-API` 1.6 §Common Attachment (`GET /attachments` dijaga `ProcurementAttachment : Read`). Tanpa endpoint, field, atau izin baru |
| Reuse | `usePermission(PROCUREMENT_PERMISSIONS.attachment, "Read")` (`canReadAttachment`, sudah ada), pola `visibleTabs`, `ProcurementAttachmentPanel` apa adanya. Gerbang keputusan base component dijalankan builder; diperkirakan seluruhnya `REUSE` |
| Dependency | `FE-PBJ-KP-010` ✅ (perubahan terakhir pada `contract-detail-view.jsx`, `canReadAttachment`, dan pola gerbang izin baca lampiran) |
| Acceptance criteria | (1) Pembaca kontrak tanpa `ProcurementAttachment : Read` membuka Detail Kontrak `ACTIVE` dan `DRAFT`: tidak ada tab Lampiran; 0 request `GET /attachments?documentType=PBJ_CONTRACT`; tab lain tetap berfungsi. (2) Pengguna yang sama membuka `?tab=attachments`: layar menampilkan tab pertama yang terlihat, tanpa panel lampiran dan tanpa pesan galat. (3) Tim Pengadaan (`ProcurementContract : Update`, `ProcurementAttachment : Read, Upload`, `ReadPrice`): tab Lampiran tampil; unggah Jaminan saat `ACTIVE` → 201; hanya baca saat `PENDING_APPROVAL` (regresi `FE-PBJ-KP-009`). (4) Pembaca dengan `ProcurementAttachment : Read` tanpa `Upload` atau tanpa `ProcurementContract : Update`: tab tampil hanya baca, Unduh 200. (5) Regresi: tombol Lampiran per baris di tab Pemeriksaan & BAST tetap tampil bagi pemeriksa dan tetap tersembunyi tanpa `ProcurementAttachment : Read` (`FE-PBJ-KP-010`); tab Addendum tetap tersembunyi tanpa `ProcurementContractAddendum : Read` |
| Verifikasi | Playwright aktor non-SuperAdmin: Tim Pengadaan, pembaca kontrak tanpa `ProcurementAttachment : Read`, pembaca dengan `Read` tanpa `Upload`, dan pemeriksa. Fixture lewat API: kontrak `ACTIVE` dan `PENDING_APPROVAL` lewat matriks `Wfl` uji `PBJ-KTR` yang dipasang lalu dicabut; satu pemeriksaan tercatat; data uji dibersihkan (soft-delete). Request jaringan dihitung untuk kriteria (1). ESLint berkas tersentuh dan `npm run lint:errors`; grep anti-regresi; build oleh pengguna |
| Risiko | (a) Penyaring tab ikut menyembunyikan tab lain, atau tab aktif menjadi kosong. Mitigasi: kriteria (1), (2), (5). (b) Pengguna yang selama ini melihat tab gagal muat kini tidak melihat tab sama sekali. Data yang terbaca tidak berubah, karena server sudah menolak dengan 403. Pemilik: builder frontend; wewenang UI: Pengguna sesi (`PBJ-FE-002`) |
| DoD | Kriteria (1)–(5) + laporan `task/report/frontend/FE-PBJ-KP-011.md` + tanda status di roadmap ini dan `requirement-traceability.md` |

## Tidak masuk roadmap ini

- Kalimat riwayat `PBJ-KP-PERM` 1.1 bagian 4.1 ("Unggah ke pemeriksaan yang sudah `CANCELLED`: 409 tanpa `errors.code`") dan
  `PBJ-KP-API` 1.1 bagian 6 baris `Common` — sejak `BE-PBJ-017` ✅ (11 Desember 2026) jawabannya 409 dengan `errors.code`
  `PBJ-VAL-083`. Sudah dikoreksi di `PBJ-KP-API` 1.2 dan `PBJ-KP-PERM` 1.2 (`PBJ-DEC-150`, revisi 3); bukan task kode.
- Pesan penolakan unggah yang menyebut sebab sebenarnya (temuan F-2) — `BE-PBJ-018` ✅ (16 Desember 2026) dan `BE-PBJ-019` ✅
  (17 Desember 2026) di roadmap `perencanaan-permintaan`; kalimat kontrak diselaraskan di set 1.3 (`PBJ-DEC-153`). Panel
  `FE-PBJ-KP-009` menampilkan pesan server apa adanya, tanpa perubahan source frontend. Sampai 17 Desember 2026 baris ini
  menulis `BE-PBJ-018` ⛔.
- Unggah dokumen retensi sesudah kontrak Selesai — ditolak oleh `PBJ-DEC-142` (konsekuensi yang diterima); retensi arsip tetap
  `PBJ-OQ-015`.
- Status bayar termin dari Finance — `POST-MVP`; kolom tetap "Belum tersedia".
- Notifikasi aktif jatuh tempo kirim — `PBJ-OQ-015`; selama MVP cukup tanda di daftar.
- Penerapan bundel izin `PBJ-DEC-139` dan pengisian matriks `PBJ-KTR*` — tindakan admin, bukan task kode.
- `UAT-KP-01`..`12` oleh pengguna nyata — dijalankan sesudah seluruh task, pada `verify-module-readiness`.
