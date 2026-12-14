# Kontrak & Pelaksanaan — Roadmap Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `kontrak-pelaksanaan` (`approved`, `PBJ-DEC-140`, 3 Desember 2026) |
| Revisi roadmap | `1` · status `draft` (rencana; tiap task tetap butuh perintah eksekusi tersendiri) |
| Tanggal | 3 Desember 2026 |
| Kontrak | set `1.0` (`approved`): `PBJ-KP-API`, `-STATE`, `-VAL`, `-INT`, `-PERM`, `-TEST`, `-MVP`; `PBJ-PS-INT` 1.2 (`approved`, `PBJ-DEC-140`) |
| Keputusan | `PBJ-DEC-109`..`141`; `PBJ-AC-038`..`045` (`decision_revision 26`); keputusan modul yang dipakai: `PBJ-DEC-001`, `007`, `012`, `013`, `038`, `044`, `079`, `084`, `094`, `097` |
| SHA | BE `b6e8a7af` (branch `sukmagp`; desain dan approval `kontrak-pelaksanaan` masih di working tree), FE `9e5b174e2` (branch `sukmagpV2`) |
| Hash masukan | `../blueprint-manifest.md` (`input_hashes`, `artifact_hashes`) |
| Repository target | `NewQuilvianSystemBackend` |
| Registry | Submodule `ProcurementManagement / Contract` (`Prc`) `ACTIVE` (`PBJ-DEC-141`); master aturan di `MasterData` (`Mst`) |
| Prasyarat lintas sub-modul | `BE-PBJ-PS-017` di `../../pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 3: empat metode `PBJ-PS-INT` 1.2 |

**Untuk setiap task:** QBE preflight, kesesuaian engineering, penetapan branch, dan wewenang migration diselesaikan
**pada waktu eksekusi** dari `AGENTS.md` backend dan dokumen engineering canonical. Roadmap ini tidak memberi wewenang itu.

**Migration:** dua task mengubah skema, sesuai urutan 11–12 di `../../02-module-map.md` bagian 3.2: `BE-PBJ-KP-001`
(`AddProcurementContractMasterData`) dan `BE-PBJ-KP-003` (`AddProcurementContract`). Task menyertakan berkas migration,
Designer, dan snapshot. Pembuatan dan penerapan migration ke basis data masing-masing butuh konfirmasi pemilik pada saat eksekusi
(`CLAUDE.md` backend); basis data uji hanya `QuilvianNewDevSukma`. Snapshot EF bisa membawa tabel modul lain sesudah merge; drift
itu dibuang dari `Up`/`Down` sebelum diserahkan.

**Kebijakan uji backend:** tanpa proyek test. Bukti setiap task: QBE Strict, review diff, build oleh pengguna, uji API manual, dan
bukti basis data baca-saja sesuai `../testing/acceptance-test-matrix.md`, memakai aktor non-SuperAdmin yang dibuat lewat API.
Paket `ORDERED` untuk uji disiapkan lewat API `pemilihan-penyedia` (persiapan, RFQ, penawaran, evaluasi, penetapan, nomor PO).
Uji persetujuan memakai matriks `Wfl` **uji** untuk `PBJ-PKT-*` dan `PBJ-KTR*` yang dipasang lalu dicabut sesudahnya (pola
`BE-PBJ-PS-008`); keempat definisi `PBJ-KTR*` tetap tidak aktif sampai SOP (`PBJ-OQ-019`).

**Menyentuh sub-modul lain.** Empat metode di `pemilihan-penyedia` **tidak** dikerjakan di sini: perubahan itu milik
`pemilihan-penyedia`, sehingga task-nya `BE-PBJ-PS-017` di roadmap sub-modul itu dan roadmap ini hanya menunggunya. Yang dikerjakan
di sini dan menyentuh `Common` milik `perencanaan-permintaan`: pendaftaran penyedia akses dan kebijakan kategori lampiran
(`BE-PBJ-KP-005`), serta cabang jenis dokumen kontrak di `ProcurementApprovalTimelineService` (`BE-PBJ-KP-006`, `010`, `011`).
Perubahan itu dirancang dan disetujui sebagai bagian sub-modul ini (`PBJ-DEC-140`), dan task yang menyentuhnya wajib membuktikan
regresi lampiran dan linimasa sub-modul lain.

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Selesai; acceptance criteria dan DoD terbukti di laporan task |
| 🟡 | Sebagian; belum terbukti penuh |
| ⛔ | Terblokir; nama blocker disebut |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

Grafik dipotong menjadi tiga blok supaya lebar baris tetap di bawah 100 karakter. `BE-PBJ-KP-002`, `BE-PBJ-KP-003`, dan
`BE-PBJ-KP-006` pada blok berikutnya adalah node yang sama (sambungan), bukan task baru.

Blok 1 — fondasi, master aturan, skema:

```text
BE-PBJ-KP-001 ✅ ─┬─> BE-PBJ-KP-002 ✅
                  │
                  └─> BE-PBJ-KP-003 ✅
```

Blok 2 — kontrak draf, arsip, persetujuan kontrak:

```text
BE-PBJ-KP-002 ✅ ──────┐
                       │
BE-PBJ-KP-003 ✅ ──────┴─┐
                         │
BE-PBJ-PS-017 ✅ [PS] ───┴─> BE-PBJ-KP-004 ✅ ─> BE-PBJ-KP-005 ✅ ─> BE-PBJ-KP-006 ✅
```

Blok 3 — monitoring, pemeriksaan, NCR, addendum, penyelesaian dan pemutusan:

```text
BE-PBJ-KP-006 ✅ ─┬─> BE-PBJ-KP-007 ✅
                  │
                  └─> BE-PBJ-KP-008 ✅ ─┬─> BE-PBJ-KP-009 ✅ ────┐
                                        │                        │
                                        └──┐                     │
                                           │                     │
BE-PBJ-PS-017 ✅ [PS] ─────────────────────┴─> BE-PBJ-KP-010 ✅ ─┴─> BE-PBJ-KP-011 ✅
```

`[PS]` = task backend pada roadmap `pemilihan-penyedia` (`../../pemilihan-penyedia/roadmap/backend-roadmap.md`), cermin
baca-saja. Muncul di blok 2 dan 3 sebagai node yang sama.

Jumlah pasangan prasyarat → task: **14** (blok 1: 2, blok 2: 5, blok 3: 7), sama dengan isi kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-PBJ-KP-001` ✅ |
| 2 | `BE-PBJ-KP-001` ✅ | `BE-PBJ-KP-002` ✅, `BE-PBJ-KP-003` ✅ — boleh paralel |
| 3 | `BE-PBJ-KP-002` ✅, `BE-PBJ-KP-003` ✅, `BE-PBJ-PS-017` ✅ [PS] | `BE-PBJ-KP-004` ✅ — menunggu `BE-PBJ-PS-017` ✅ di roadmap `pemilihan-penyedia` |
| 4 | `BE-PBJ-KP-004` ✅ | `BE-PBJ-KP-005` ✅ |
| 5 | `BE-PBJ-KP-005` ✅ | `BE-PBJ-KP-006` ✅ |
| 6 | `BE-PBJ-KP-006` ✅ | `BE-PBJ-KP-007` ✅, `BE-PBJ-KP-008` ✅ — boleh paralel |
| 7 | `BE-PBJ-KP-008` ✅ (dan `BE-PBJ-PS-017` [PS] untuk `010`) | `BE-PBJ-KP-009` ✅, `BE-PBJ-KP-010` ✅ — boleh paralel |
| 8 | `BE-PBJ-KP-009` ✅, `BE-PBJ-KP-010` ✅ | `BE-PBJ-KP-011` ✅ |

`BE-PBJ-PS-017` boleh dikerjakan paralel dengan gelombang 1–2 roadmap ini karena prasyaratnya di `pemilihan-penyedia` sudah ✅.

Pemeriksaan butuh kontrak berjalan (`ACTIVE`), sehingga `BE-PBJ-KP-008` menunggu persetujuan kontrak (`006`). Addendum menunggu
pemeriksaan (`008`) karena kuantitas baru dibandingkan dengan kuantitas yang sudah ber-BAST (`PBJ-VAL-170`). Penyelesaian
menunggu penutupan NCR (`009`) dan realokasi komitmen yang dipakai bersama addendum (`010`).

**Pemetaan ke gelombang MVP** (`../04-prd-to-mvp.md` bagian 20):

- `MVP-KP0` = 001–003, ditambah `BE-PBJ-PS-017` di roadmap `pemilihan-penyedia` (registry sudah `ACTIVE`; `KP-01`; skema).
- `MVP-KP1` = 004–006 (`KP-02`; bagian akses dan arsip `KP-07`).
- `MVP-KP2` = 007–009 (`KP-03`, `KP-04`).
- `MVP-KP3` = 010–011 (`KP-05`, `KP-06`).

**Penyimpangan urutan yang disengaja.** Kriteria tetap sama, hanya waktu pembuktiannya yang bergeser:

| Butir PRD | Gelombang PRD | Dibangun di | Sebab |
| --- | --- | --- | --- |
| `FR-KP-061` tampilan baca PO dan GR (`KP-07`) | `MVP-KP1` | `BE-PBJ-KP-008` (`MVP-KP2`) | Nomor GR lahir dari pemeriksaan; satu endpoint `purchasing-references` melayani menu 7 (PO) dan menu 9 (GR), sehingga dibangun bersama pemeriksaan |
| Hapus aturan SPK/Kontrak terpakai (`PBJ-VAL-071`, `KP-01`) | `MVP-KP0` | Dibuktikan di `BE-PBJ-KP-004` | Aturan baru "terpakai" setelah kontrak pertama dapat dibuat |

## Tabel task

| Task ID | Outcome | Requirement / decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko / pemilik | DoD | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-PBJ-KP-001` ✅ | Fondasi submodule `Contract`: konstanta, master aturan SPK/Kontrak dengan dua aturan contoh, empat definisi `Wfl` tidak aktif | `PBJ-DEC-112`, `123`, `141`; FR-KP-001 (model), FR-KP-002; `PBJ-OQ-042` | Kamus data §`MstProcurementContractTypeRule`; arsitektur §5, §7 urutan 1, §8, §9, §10; PERM §1 | `IdentityModel`, seeder Pengadaan, `ProcurementWorkflowDefinitionSeeder`, `ProcurementPermissions` | 1 model master + konfigurasi, migration `AddProcurementContractMasterData`, konstanta `Common`, seeder aturan contoh, 4 definisi tidak aktif | — | `AT-KP-60`, `61`, `62` (master), `64` | QBE, build, skema DB, seeder 2× | Urutan migration 11 sesudah `AddProcurementSourcing`; pemilik: builder backend | Kriteria + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 14 berkas; build pengguna `PASS`; migration `AddProcurementContractMasterData` diterapkan pemilik; `AT-KP-60`, `61`, `62` (master), `64` `PASS` (seeder dua kali: 2 aturan + 4 definisi/5 langkah lalu 0). `has-pending-model-changes` tidak dapat dipakai karena drift modul lain `PhmStockOpname*` (D-5). ([laporan](../task/report/backend/BE-PBJ-KP-001.md)) |
| `BE-PBJ-KP-002` ✅ | Aturan SPK/Kontrak dapat dikelola dan diresolusi | `PBJ-DEC-112`; FR-KP-001, 002; `UAT-KP-01` | API §Procurement Contract Type Rule (9 endpoint); VAL §2; `PBJ-VAL-071` | Pola master `ProcurementMethods*` (`BE-PBJ-PS-002`) | 1 controller × 9 endpoint; service CRUD + resolusi aturan | `BE-PBJ-KP-001` | `UAT-KP-01` (API); tumpang tindih ditolak; resolusi metode khusus menang atas umum | API manual | — | Kriteria + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 4 berkas; build pengguna `PASS`; uji runtime 12/12 `PASS` (`UAT-KP-01`, 409 tumpang tindih umum dan per metode, 422 validasi, 403 tanpa izin, hapus lunak). Dikecualikan dengan alasan: bukti runtime resolusi aturan (tanpa endpoint; review kode, bukti di `BE-PBJ-KP-004`). ([laporan](../task/report/backend/BE-PBJ-KP-002.md)) |
| `BE-PBJ-KP-003` ✅ | Skema 14 tabel `Contract` berdiri | `PBJ-DEC-111`, `113`, `122`, `128`, `129`, `132`..`135`, `141` | Kamus data §Contract; arsitektur §3, §6, §7 urutan 2 | `IdentityModel`, `RowVersion` pola Pengadaan | 14 model + konfigurasi, index unik parsial, CHECK, migration `AddProcurementContract`, DI | `BE-PBJ-KP-001` | `AT-KP-61`, `62` | QBE, build, skema DB, uji batasan (rollback) | Migration besar; FK ke tabel `pemilihan-penyedia` tanpa mengubahnya | Kriteria + laporan | ✅ **SELESAI 4 Desember 2026.** 14 tabel `Contract` (27 index, 33 CHECK, 28 FK); QBE Strict `PASS` 33 berkas; build pengguna `PASS`; migration `AddProcurementContract` diterapkan pemilik; `AT-KP-62` skema 0 selisih; uji batasan rollback 4/4 `PASS` (kontrak hidup ganda, addendum berjalan ganda, GR ganda, CHECK tanggal/progres/kuantitas/alasan); aplikasi start dengan model baru. ([laporan](../task/report/backend/BE-PBJ-KP-003.md)) |
| `BE-PBJ-KP-004` ✅ | Kontrak draf dicatat dari paket `ORDERED`; nilai tertutup tanpa izin harga | `PBJ-DEC-111`, `112`, `115`, `122`, `128`, `129`, `131`, `132`; FR-KP-010..012, 060; `PBJ-AC-038`, `045` | API §Procurement Contract (baca, buat, ubah draf); VAL-160..166; STATE §1; INT §2 | `GetOrderedAsync`, `ListOrderedAsync` (`BE-PBJ-PS-017`), resolusi aturan (`002`), `ProcurementDataScopeService`, `PrcDocumentHistory` | `ProcurementContractsController` bagian draf dan baca, `ProcurementContractService` | `BE-PBJ-KP-002`, `BE-PBJ-KP-003`, `BE-PBJ-PS-017` | `AT-KP-01`..`05`, `50` (kontrak, termin), `51`; hapus aturan terpakai `PBJ-VAL-071` | API, DB; respons mentah | Kebocoran nilai lewat DTO | Kriteria + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 8 berkas; build pengguna `PASS`; uji runtime 19/19 `PASS` (`AT-KP-01`..`05`, `50` kontrak dan termin, `51`, hapus aturan terpakai `PBJ-VAL-071`, resolusi aturan `BE-PBJ-KP-002`); data uji dibersihkan (hapus lunak). Dikecualikan dengan alasan: `PBJ-VAL-160`, pembuatan serentak, dan kontrak jasa hanya review kode (endpoint ajukan baru di `BE-PBJ-KP-006`; fixture barang saja). ([laporan](../task/report/backend/BE-PBJ-KP-004.md)) |
| `BE-PBJ-KP-005` ✅ | Arsip kontrak aman; dokumen kontrak dikenali `Common` | `PBJ-DEC-012`, `128`, `131`; FR-KP-062; `PBJ-CAP-038` | API §Perubahan sub-modul lain; PERM §4, §6 | `ProcurementAttachmentService`, `IProcurementDocumentAccessProvider`, `IProcurementAttachmentCategoryPolicy` | `ProcurementContractAccessProvider` (7 jenis dokumen), kategori arsip, kategori bernilai tertutup harga | `BE-PBJ-KP-004` | Kriteria kartu (1)–(4) — coverage gap, tanpa `AT-KP` | API manual | **Menyentuh `Common`**; regresi lampiran PR, paket, RFQ | Kriteria + regresi + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 3 berkas; build pengguna `PASS`; uji runtime 9/9 `PASS` (kriteria (1)–(4): unggah dan lihat arsip, kategori bernilai tertutup tanpa `ReadPrice` di daftar/unduh/respons mentah, luar cakupan 404, regresi lampiran PR/rencana paket/paket/RFQ; enam jenis dokumen kontrak lain fail-closed); data uji dibersihkan (hapus lunak). Dikecualikan dengan alasan: jendela unggah addendum/pemeriksaan/NCR dan arsip terkunci saat menunggu persetujuan/final hanya review kode (endpoint pembuatnya di `BE-PBJ-KP-006`, `008`..`010`). ([laporan](../task/report/backend/BE-PBJ-KP-005.md)) |
| `BE-PBJ-KP-006` ✅ | Kontrak disetujui lewat `PBJ-KTR` dan bernomor | `PBJ-DEC-007`, `038`, `097`, `130`; FR-KP-013; `NFR-KP-004` | API `submit`, `withdraw`, `approval`, `workflow/synchronize`; STATE §1; VAL-091, 160; arsitektur §8, §9 | `ProcurementApprovalGateway`, `ProcurementWorkflowLifecycleHandler`, `NumberSeriesAllocator`, `ProcurementApprovalTimelineService` | `ProcurementContractApprovalService` bagian kontrak, penerap `PBJ_CONTRACT`, nomor `KTR`/`SPK`, cabang linimasa | `BE-PBJ-KP-005` | `AT-KP-06`, `07`, `08`; `Idempotency-Key` | API, DB; matriks `Wfl` uji | **Menyentuh `Common`** (linimasa); matriks uji wajib dicabut | Kriteria + regresi + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 6 berkas; build pengguna `PASS`; uji runtime 15/15 `PASS` (`AT-KP-06`, `07` API — disetujui SPK/Kontrak, dikembalikan, ditolak lalu kontrak baru —, `08`, `Idempotency-Key` tanpa instance kedua, tarik, sinkron ulang, regresi linimasa paket/penetapan/pagu); matriks `Wfl` uji `PBJ-KTR` dicabut; data uji dibersihkan. Bagian layar `AT-KP-07` milik `FE-PBJ-KP-003`. ([laporan](../task/report/backend/BE-PBJ-KP-006.md)) |
| `BE-PBJ-KP-007` ✅ | Tahap, keterlambatan, jadwal, progres, kendala, termin terpantau | `PBJ-DEC-114`, `118`, `119`, `136`; FR-KP-020..022 | API `stages`, `reschedule`, `progress`, `issues`, `schedule-changes`, `terms`; VAL-167, 177 | `ProcurementDataScopeService` | `ProcurementContractMonitoringService` + aksi monitoring di controller kontrak | `BE-PBJ-KP-006` | `AT-KP-10`, `11` (API), `13`; tanda jatuh tempo ≤ 3 hari | API, DB | Hitungan terlambat memakai tanggal WIB | Kriteria + laporan | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 8 berkas; build pengguna `PASS`; uji runtime 18/18 `PASS` (`AT-KP-10`, `11` API, `13`, tanda jatuh tempo ≤ 3 hari, kendala tanpa mengubah status/versi kontrak, geser jadwal ditolak 403/404/409/400/422 `177`/`164`, progres jasa, nilai tertutup tanpa `ReadPrice`); aksi akses baru `ProcurementContract : Monitor`; data uji dibersihkan; definisi `Wfl` kembali nonaktif. Dikecualikan dengan alasan: cabang tahap diserahterimakan (terlambat sesudah BAST, kunci 409) dan kontrak `TERMINATED` hanya review kode (butuh `BE-PBJ-KP-008`, `011`). Bagian layar milik `FE-PBJ-KP-004`. ([laporan](../task/report/backend/BE-PBJ-KP-007.md)) |
| `BE-PBJ-KP-008` ✅ | Pemeriksaan, BAST, NCR awal dalam satu simpan; termin bersyarat terpenuhi; tampilan baca PO/GR | `PBJ-DEC-013`, `113`, `118`, `120`, `122`, `125`, `129`, `134`, `135`, `138`; FR-KP-030..032, 061; `PBJ-AC-042`, `043` | API §Procurement Inspection, §Procurement BAST, `purchasing-references`; VAL-171..175, 177, 178 | `NumberSeriesAllocator`, QuestPDF (pola `BE-PBJ-PS-009`) | `ProcurementInspectionsController`, `ProcurementBastsController`, `ProcurementInspectionService`, dokumen BAST | `BE-PBJ-KP-006` | `AT-KP-12`, `20`..`24`, `26`, `27`, `52` (API) | API, DB; pemeriksa ≠ pencatat | Pembatalan wajib mengembalikan syarat termin | Kriteria + laporan | ✅ **SELESAI 7 Desember 2026.** QBE Strict `PASS` 12 berkas; build pengguna `PASS`; uji runtime 27/27 `PASS` (`AT-KP-12`, `20`..`24`, `26`, `27`, `52` API; uji ulang cabang tahap diserahterimakan `BE-PBJ-KP-007` — terlambat sesudah BAST, status "Sebagian", kunci 409; syarat tanggal termin; pemeriksa ≠ pencatat; run tercatat 26/27 karena satu asersi skrip salah, dibuktikan ulang lewat API dan DB); data uji dibersihkan; definisi `Wfl` kembali nonaktif. Dikecualikan dengan alasan: simpan serentak, catat/batal pada kontrak bukan `ACTIVE`, dan batal sesudah NCR ditutup hanya review kode (butuh `BE-PBJ-KP-009`, `011`). Bagian layar `AT-KP-20`, `52` milik `FE-PBJ-KP-005`. ([laporan](../task/report/backend/BE-PBJ-KP-008.md)) |
| `BE-PBJ-KP-009` ✅ | NCR susulan dan penutupan NCR | `PBJ-DEC-044`, `120`, `134`, `138`; FR-KP-033 | API §Procurement Non Conformance; VAL-160, 179 | — | `ProcurementNonConformancesController`, `ProcurementNonConformanceService` | `BE-PBJ-KP-008` | `AT-KP-25`; lanjutan `AT-KP-26` | API, DB | — | Kriteria + laporan | ✅ **SELESAI 9 Desember 2026.** 6 endpoint NCR, tanpa migration; QBE Strict `PASS` 6 berkas; build pengguna `PASS`; uji runtime run 3 16/16 `PASS` (`AT-KP-25`, `AT-KP-26` API; NCR susulan, akses, daftar). Run 2 tercatat 14/16; cacat versi data pemeriksaan diperbaiki dan terbukti di run 3. Kontrak final (delta D-1) diuji runtime di `BE-PBJ-KP-011`. Data uji dibersihkan. ([laporan](../task/report/backend/BE-PBJ-KP-009.md)) |
| `BE-PBJ-KP-010` ✅ | Addendum disetujui dan diterapkan; komitmen ikut nilai kontrak | `PBJ-DEC-116`, `117`, `133`, `137`; FR-KP-040..042; `PBJ-AC-039`, `040` | API §Procurement Contract Addendum; STATE addendum; VAL-166, 168..170; INT §2 | `PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync` (`BE-PBJ-PS-017`), gateway `Wfl` | `ProcurementContractAddendaController`, `ProcurementContractAddendumService`, penerap `PBJ_CONTRACT_ADDENDUM`, kondisi `PBJ_OVER_BUDGET` | `BE-PBJ-KP-008`, `BE-PBJ-PS-017` | `AT-KP-30`..`35`, `50` (addendum) | API, DB (Σ komitmen); matriks `Wfl` uji | Realokasi atomik bersama penerapan; **menyentuh `Common`** (linimasa) | Kriteria + laporan | ✅ **SELESAI 9 Desember 2026.** 10 endpoint addendum, penerap `PBJ_CONTRACT_ADDENDUM` dengan realokasi komitmen satu transaksi, cabang linimasa `Common`; tanpa migration; QBE Strict `PASS` 7 berkas; build pengguna `PASS`; uji runtime run 2 **26/26 `PASS`** (`AT-KP-30`..`35`, `AT-KP-50` addendum; matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat; Σ komitmen aktif = nilai kontrak sesudah +10% dan sesudah pengurangan). Run 1 tercatat 25/26 karena satu asersi skrip salah. Dikecualikan dengan alasan: pemicu "garis pagu belum ada" pada `AT-KP-35` tidak dapat terjadi lewat API, sehingga mekanisme `APPLY_FAILED` → sinkron ulang dibuktikan dengan pemicu BAST; kontrak bukan `ACTIVE` saat disetujui, tahap jasa ber-BAST, dan pembuatan serentak hanya review kode. Data uji dibersihkan; definisi `Wfl` kembali nonaktif. ([laporan](../task/report/backend/BE-PBJ-KP-010.md)) |
| `BE-PBJ-KP-011` ✅ | Kontrak diselesaikan atau diputus; status akhir tidak dibuka ulang | `PBJ-DEC-120`, `121`, `126`, `127`, `132`; FR-KP-050, 051; `PBJ-AC-041`, `044` | API `complete`, `terminate`; STATE §1; VAL-168, 176, 177; arsitektur §8 | `ReallocateCommitmentAsync`, gateway `Wfl` | Aksi selesai dan putus, penerap `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION` | `BE-PBJ-KP-009`, `BE-PBJ-KP-010` | `AT-KP-40`..`44` | API, DB; matriks `Wfl` uji | Komitmen = nilai ber-BAST; **menyentuh `Common`** (linimasa) | Kriteria + laporan | ✅ **SELESAI 9 Desember 2026.** Aksi `complete`/`terminate`, dua penerap `Wfl` (pemutusan: komitmen = nilai ber-BAST + termin belum terpenuhi `NOT_APPLICABLE` satu transaksi, termin tanggal yang sudah lewat `CONDITION_MET`), cabang linimasa `Common`; tanpa migration; QBE Strict `PASS` 9 berkas; build pengguna `PASS`; uji runtime run 2 18/18 `PASS` (`AT-KP-40`..`44`). Kontrak jasa dan `APPLY_FAILED` pemutusan hanya review kode. Data uji dibersihkan. ([laporan](../task/report/backend/BE-PBJ-KP-011.md)) |

## Kartu task

### ✅ `BE-PBJ-KP-001` — Fondasi submodule Contract

| Aspek | Isi |
| --- | --- |
| Outcome | Submodule `Contract` punya fondasi: konstanta bersama, master aturan SPK/Kontrak dengan dua aturan contoh, dan empat definisi persetujuan yang belum aktif. Tanpa fondasi ini tidak ada kontrak yang dapat ditentukan jenisnya |
| Requirement / decision | `PBJ-DEC-112` (jenis dokumen dari aturan), `PBJ-DEC-123`, `141` (registry), FR-KP-001 (model), FR-KP-002 (aturan contoh); nilai nyata menunggu `PBJ-OQ-042` |
| Kontrak | `data/data-dictionary.md` §`MstProcurementContractTypeRule`; `02-backend-architecture.md` §5, §7 urutan 1, §8, §9, §10; `PBJ-KP-PERM` §1 (modul akses `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`) |
| Reuse | `IdentityModel`; seeder Pengadaan dan `ProcurementWorkflowDefinitionSeeder` (pola `BE-PBJ-PS-001`); `ProcurementPermissions` |
| Cakupan | `MasterData/Models/MstProcurementContractTypeRule.cs` + konfigurasi (index dan CHECK rentang); migration `AddProcurementContractMasterData` (urutan 11); konstanta `Common`: kode modul akses, 7 jenis dokumen, 4 kode definisi `PBJ-KTR*`, kondisi `PBJ_OVER_BUDGET`, 6 kunci deret nomor, kategori lampiran arsip, kode `PBJ-VAL-160`..`179`; seeder aturan `SPK_CONTOH` dan `KONTRAK_CONTOH` (`IsSample = true`); seeder `PBJ-KTR`, `PBJ-KTR-ADD` (langkah bersyarat `PBJ_OVER_BUDGET`), `PBJ-KTR-PUTUS`, `PBJ-KTR-SELESAI` tidak aktif |
| Di luar cakupan | Endpoint master (`002`); 14 tabel transaksi (`003`); seeder deret nomor (deret dibuat saat alokasi pertama) |
| Dependency | — (registry `Contract` sudah `ACTIVE`; migration urutan 10 `AddProcurementSourcing` sudah diterapkan) |
| Acceptance criteria | `AT-KP-60`: baris registry `ACTIVE` sebelum model pertama; QBE Strict `PASS`. `AT-KP-62` bagian master: kolom, index, dan CHECK cocok kamus data. `AT-KP-64`: seeder dijalankan dua kali tanpa duplikat (2 aturan contoh, 4 definisi tidak aktif). `AT-KP-61`: build berhasil |
| Verifikasi | QBE Strict; build oleh pengguna; pemeriksaan skema DB baca-saja; seeder dua kali |
| Risiko / pemilik | Snapshot EF bisa membawa drift modul lain; pembuatan dan penerapan migration butuh konfirmasi pemilik. Pemilik: builder backend |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-KP-001.md` |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 14 berkas; build pengguna `PASS`; migration `AddProcurementContractMasterData` diterapkan pemilik; `AT-KP-60`, `61`, `62` (master), `64` `PASS` (seeder dua kali: 2 aturan + 4 definisi/5 langkah lalu 0). `has-pending-model-changes` tidak dapat dipakai karena drift modul lain `PhmStockOpname*` (D-5). Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-001.md)) |

### ✅ `BE-PBJ-KP-002` — Master aturan SPK/Kontrak

| Aspek | Isi |
| --- | --- |
| Outcome | Admin dapat mengganti aturan contoh dengan aturan SOP, dan service kontrak dapat menanyakan "paket bermetode X bernilai Y memakai SPK atau Kontrak?" |
| Requirement / decision | `PBJ-DEC-112`; FR-KP-001, 002; `UAT-KP-01` |
| Kontrak | `PBJ-KP-API` §Procurement Contract Type Rule (9 endpoint baku); `PBJ-KP-VAL` §2 (tumpang tindih 409 tanpa `errors.code`); `PBJ-VAL-071` |
| Reuse | Pola master `ProcurementMethodsController` dan service-nya (`BE-PBJ-PS-002`) |
| Cakupan | `ProcurementContractTypeRulesController` (`filters/metadata`, `summary`, daftar, `options`, detail, buat, ubah, status, hapus); `ProcurementContractTypeRuleService`: tolak rentang aktif tumpang tindih dengan metode sama (aturan umum tanpa metode dibandingkan dengan sesama aturan umum), resolusi aturan untuk metode + nilai dengan aturan khusus metode menang atas aturan umum |
| Dependency | `BE-PBJ-KP-001` |
| Acceptance criteria | (1) `UAT-KP-01` lewat API: aturan SOP baru aktif, aturan contoh dinonaktifkan. (2) Rentang aktif tumpang tindih → 409 menyebut aturan yang bentrok. (3) Resolusi dengan aturan contoh: Rp 41.250.000 → SPK; Rp 60.000.000 → Kontrak; aturan khusus metode menang atas umum. (4) Semua endpoint 403 tanpa izin `ProcurementContractTypeRule` yang sesuai. Hapus aturan terpakai dibuktikan di `BE-PBJ-KP-004` |
| Verifikasi | Uji API manual dengan aktor admin non-SuperAdmin |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 4 berkas; build pengguna `PASS`; uji runtime 12/12 `PASS` (`UAT-KP-01`, 409 tumpang tindih umum dan per metode, 422 validasi, 403 tanpa izin, hapus lunak). Dikecualikan dengan alasan: bukti runtime resolusi aturan (tanpa endpoint; review kode, bukti di `BE-PBJ-KP-004`). Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-002.md)) |

### ✅ `BE-PBJ-KP-003` — Skema Contract

| Aspek | Isi |
| --- | --- |
| Outcome | Empat belas tabel kontrak berdiri dengan aturan keutuhan data di tingkat basis data: satu kontrak hidup per paket, satu addendum berjalan per kontrak, nomor GR unik per paket, urutan BAST unik per kontrak |
| Requirement / decision | `PBJ-DEC-111`, `113`, `122`, `128`, `129`, `132`..`135`, `141` |
| Kontrak | `data/data-dictionary.md` §Contract (14 tabel) dan bagian 7 (index, CHECK); `02-backend-architecture.md` §3, §6, §7 urutan 2 |
| Reuse | `IdentityModel`; `RowVersion` pola Pengadaan |
| Cakupan | 14 model di `Contract/Models/` + konfigurasi; index `IX_PrcContract_LivePerPackage`, `IX_PrcContractAddendum_OpenPerContract`, `IX_PrcInspection_GoodsReceiptPerPackage`, `IX_PrcBast_ContractSequence` (terfilter `IsDelete = false`); CHECK kamus data; FK `RESTRICT` ke `PrcPackage`, `PrcPackageItem`, `PrcPackageAward`, `MstSupplier`, `MstDepartment`, `MstProcurementContractTypeRule`; migration `AddProcurementContract` (urutan 12); pendaftaran DI |
| Di luar cakupan | Service dan endpoint; perubahan tabel `pemilihan-penyedia` (tidak ada) |
| Dependency | `BE-PBJ-KP-001` |
| Acceptance criteria | `AT-KP-62`: skema 14 tabel cocok kamus data (kolom, index, CHECK). Uji batasan dalam transaksi yang di-rollback: kontrak hidup kedua per paket ditolak; nomor GR sama di paket yang sama ditolak; `StartDate` > `EndDate` dan `ProgressPercent` di luar 0–100 ditolak CHECK. `AT-KP-61` |
| Verifikasi | QBE Strict; build; skema DB baca-saja; uji batasan rollback |
| Risiko / pemilik | Migration besar, dijalankan sebelum data produksi ada; nama index ≤ 63 karakter. Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** 14 tabel `Contract` (27 index, 33 CHECK, 28 FK); QBE Strict `PASS` 33 berkas; build pengguna `PASS`; migration `AddProcurementContract` diterapkan pemilik; `AT-KP-62` skema 0 selisih; uji batasan rollback 4/4 `PASS` (kontrak hidup ganda, addendum berjalan ganda, GR ganda, CHECK tanggal/progres/kuantitas/alasan); aplikasi start dengan model baru. Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-003.md)) |

### ✅ `BE-PBJ-KP-004` — Kontrak draf

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan mencatat SPK atau kontrak draf dari paket "Sudah dipesan". Barang, nilai, dan unit sumber tersalin dari penetapan, sehingga tidak diketik ulang. Pengguna tanpa izin baca harga tidak pernah menerima nilai |
| Requirement / decision | `PBJ-DEC-111`, `112`, `115`, `122`, `128`, `129`, `131`, `132`; FR-KP-010, 011, 012, 060; `PBJ-AC-038`, `045` |
| Kontrak | `PBJ-KP-API` §Procurement Contract: `filters/metadata`, `summary`, daftar (saringan `contractType`, `packageId`), `orderable-packages`, buat, detail, ubah draf, riwayat; `PBJ-VAL-160`..`166`; `PBJ-KP-STATE` §1 (`DRAFT`); `PBJ-KP-INT` §2 |
| Reuse | `ProcurementPackageService.GetOrderedAsync`, `ListOrderedAsync` (`BE-PBJ-PS-017`); resolusi aturan (`BE-PBJ-KP-002`); `ProcurementDataScopeService`; `PrcDocumentHistory` |
| Cakupan | `ProcurementContractsController` bagian baca dan draf; `ProcurementContractService`: salin barang, nilai, dan unit sumber dari salinan paket; jenis dari aturan (`PBJ-VAL-163`); paket bukan `ORDERED` (`161`) dan kontrak hidup ganda (`162`); data minimum (`PBJ-DEC-128`); tanggal (`164`); tahap dengan Σ kuantitas = kuantitas barang (`165`); termin dengan Σ = nilai dan syarat `BAST_COUNT` ≤ jumlah tahap (`166`); cakupan unit lewat `PrcContractUnit` (404); nilai tertutup tanpa `ReadPrice` (`canViewPrice`); penanda izin eksplisit `ProcurementContract : ReadAllUnits`, `ReadPrice` |
| Di luar cakupan | Ajukan dan persetujuan (`006`); lampiran (`005`); monitoring (`007`) |
| Dependency | `BE-PBJ-KP-002`, `BE-PBJ-KP-003`, `BE-PBJ-PS-017` [PS] |
| Acceptance criteria | `AT-KP-01` (paket `AWARDED` → 409 `PBJ-VAL-161`), `02` (paket `ORDERED` Rp 41.250.000 → 201, nilai awal = penetapan, jenis SPK), `03` (`162`), `04` (`163`), `05` (`165`, `166`); `AT-KP-50` untuk detail dan termin (respons mentah tanpa nilai, `canViewPrice: false`); `AT-KP-51` (404 di luar cakupan); hapus aturan yang dipakai kontrak → `PBJ-VAL-071` |
| Verifikasi | Uji API dan DB; aktor non-SuperAdmin berizin harga dan tanpa izin harga; paket `ORDERED` dari alur `pemilihan-penyedia` |
| Risiko / pemilik | Nilai bocor lewat DTO bersarang (barang, tahap, termin); diuji dari respons mentah. Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 8 berkas; build pengguna `PASS`; uji runtime 19/19 `PASS` (`AT-KP-01`..`05`, `50` kontrak dan termin, `51`, hapus aturan terpakai `PBJ-VAL-071`, resolusi aturan `BE-PBJ-KP-002`); data uji dibersihkan (hapus lunak). Dikecualikan dengan alasan: `PBJ-VAL-160`, pembuatan serentak, dan kontrak jasa hanya review kode (endpoint ajukan baru di `BE-PBJ-KP-006`; fixture barang saja). Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-004.md)) |

### ✅ `BE-PBJ-KP-005` — Arsip kontrak dan penyedia akses

| Aspek | Isi |
| --- | --- |
| Outcome | Dokumen kontrak (draf kontrak bertanda tangan, jaminan, uang muka, dan lainnya) tersimpan sebagai lampiran berkategori tetap. Lampiran yang memuat nilai tertutup bagi pengguna tanpa izin baca harga |
| Requirement / decision | `PBJ-DEC-012`, `128` (jaminan, uang muka, retensi cukup arsip), `131`; FR-KP-062; `PBJ-CAP-038` |
| Kontrak | `PBJ-KP-API` §Perubahan sub-modul lain (`/attachments`); `PBJ-KP-PERM` §4, §6 |
| Reuse | `ProcurementAttachmentService`, `IProcurementDocumentAccessProvider`, `IProcurementAttachmentCategoryPolicy` (pola `ProcurementSourcingAccessProvider`, `BE-PBJ-PS-006`) |
| Cakupan | `ProcurementContractAccessProvider` untuk 7 jenis dokumen kontrak (akses baca/tulis mengikuti cakupan unit dan izin resource masing-masing); kebijakan kategori arsip kontrak; kategori bernilai bertanda tertutup harga; pendaftaran DI di `Common` |
| Dependency | `BE-PBJ-KP-004` |
| Acceptance criteria | (1) Tim Pengadaan mengunggah dan melihat lampiran kontrak berkategori arsip. (2) Pengguna tanpa `ReadPrice` tidak menerima lampiran kategori bernilai dari daftar maupun unduh (respons mentah). (3) Pengguna di luar cakupan unit → 404. (4) Regresi lampiran PR, rencana paket, paket, dan RFQ. **Coverage gap:** `PBJ-KP-TEST` belum punya `AT-KP` untuk lampiran; kriteria ini menjadi buktinya |
| Verifikasi | Uji API manual |
| Risiko / pemilik | **Menyentuh `Common` milik `perencanaan-permintaan`**: pendaftaran penyedia akses baru tidak boleh mengubah perilaku jenis dokumen lain. Pemilik: builder backend |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 3 berkas; build pengguna `PASS`; uji runtime 9/9 `PASS` (kriteria (1)–(4): unggah dan lihat arsip, kategori bernilai tertutup tanpa `ReadPrice` di daftar/unduh/respons mentah, luar cakupan 404, regresi lampiran PR/rencana paket/paket/RFQ; enam jenis dokumen kontrak lain fail-closed); data uji dibersihkan (hapus lunak). Dikecualikan dengan alasan: jendela unggah addendum/pemeriksaan/NCR dan arsip terkunci saat menunggu persetujuan/final hanya review kode (endpoint pembuatnya di `BE-PBJ-KP-006`, `008`..`010`). Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-005.md)) |

### ✅ `BE-PBJ-KP-006` — Persetujuan kontrak

| Aspek | Isi |
| --- | --- |
| Outcome | Kontrak draf diajukan, diberi nomor `KTR-…` atau `SPK-…`, lalu disetujui, dikembalikan, atau ditolak lewat `PBJ-KTR`. Kontrak yang ditolak membebaskan paket untuk kontrak baru |
| Requirement / decision | `PBJ-DEC-007` (pengaju ≠ penyetuju), `038`, `097` (409 `PBJ-VAL-091`), `130`; FR-KP-013; `NFR-KP-004` |
| Kontrak | `PBJ-KP-API` `submit`, `withdraw`, `approval`, `workflow/synchronize`; `PBJ-KP-STATE` §1; `PBJ-VAL-091`, `160`; arsitektur §8 (`PBJ-KTR`), §9 |
| Reuse | `ProcurementApprovalGateway`, `ProcurementWorkflowLifecycleHandler`, `NumberSeriesAllocator`, `ProcurementApprovalTimelineService` |
| Cakupan | `ProcurementContractApprovalService` bagian kontrak: ajukan (validasi ulang draf, nomor `KTR`/`SPK` dialokasikan sebelum `Wfl` pada pengajuan pertama, `Idempotency-Key`), tarik, sinkron ulang; penerap `PBJ_CONTRACT` (`ACTIVE`, `RETURNED`, `REJECTED`); cabang `PBJ_CONTRACT` di linimasa `Common` |
| Dependency | `BE-PBJ-KP-005` |
| Acceptance criteria | `AT-KP-06` (definisi tidak aktif → 409 `PBJ-VAL-091`, status tetap `DRAFT`), `AT-KP-07` API (disetujui, dikembalikan, ditolak; sesudah ditolak kontrak baru untuk paket yang sama diterima), `AT-KP-08` (pengaju tidak mendapat tugas); ajukan ulang dengan `Idempotency-Key` sama tidak membuat instance kedua |
| Verifikasi | Uji API dan DB; matriks `Wfl` uji `PBJ-KTR` dipasang lalu dicabut |
| Risiko / pemilik | **Menyentuh `Common`** (linimasa): regresi linimasa paket dan penetapan. Matriks uji wajib dicabut. Pemilik: builder backend |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 6 berkas; build pengguna `PASS`; uji runtime 15/15 `PASS` (`AT-KP-06`, `07` API — disetujui SPK/Kontrak, dikembalikan, ditolak lalu kontrak baru —, `08`, `Idempotency-Key` tanpa instance kedua, tarik, sinkron ulang, regresi linimasa paket/penetapan/pagu); matriks `Wfl` uji `PBJ-KTR` dicabut; data uji dibersihkan. Bagian layar `AT-KP-07` milik `FE-PBJ-KP-003`. Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-006.md)) |

### ✅ `BE-PBJ-KP-007` — Monitoring dan termin

| Aspek | Isi |
| --- | --- |
| Outcome | Tim Pengadaan melihat tahap mana yang jatuh tempo atau terlambat, menggeser jadwal dalam masa kontrak beralasan, mencatat progres jasa dan kendala, dan melihat termin lintas kontrak |
| Requirement / decision | `PBJ-DEC-114`, `118`, `119`, `136`; FR-KP-020, 021, 022 |
| Kontrak | `PBJ-KP-API` `stages/{stageId}/reschedule`, `stages/{stageId}/progress`, `POST/PUT issues`, `GET stages`, `schedule-changes`, `issues`, `terms`; `PBJ-VAL-167`, `177`; `PBJ-KP-STATE` termin dan kendala |
| Reuse | `ProcurementDataScopeService` |
| Cakupan | `ProcurementContractMonitoringService`: keterlambatan dihitung (tanggal janji < hari ini WIB dan tahap belum ber-BAST penuh), tanda jatuh tempo ≤ 3 hari, geser jadwal dalam masa kontrak dengan jejak `MANUAL`, progres jasa dalam persen, kendala Terbuka/Selesai tanpa mengubah status kontrak, daftar termin dengan status bayar "Belum tersedia"; aksi monitoring di `ProcurementContractsController` |
| Dependency | `BE-PBJ-KP-006` |
| Acceptance criteria | `AT-KP-10` (geser 10 → 20 Mei tersimpan dengan jejak `MANUAL`; ke 5 Juni → 422 `PBJ-VAL-167`), `AT-KP-11` API (tanggal janji lewat tanpa BAST → "terlambat n hari"), `AT-KP-13` ("Belum tersedia"); tahap jatuh tempo ≤ 3 hari bertanda; kendala Terbuka tidak mengubah status kontrak |
| Verifikasi | Uji API dan DB |
| Risiko / pemilik | Batas hari memakai tanggal WIB (`NFR-KP-002`). Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 4 Desember 2026.** QBE Strict `PASS` 8 berkas; build pengguna `PASS`; uji runtime 18/18 `PASS` (`AT-KP-10`, `11` API, `13`, tanda jatuh tempo ≤ 3 hari, kendala tanpa mengubah status/versi kontrak, geser jadwal ditolak 403/404/409/400/422 `177`/`164`, progres jasa, nilai tertutup tanpa `ReadPrice`); aksi akses baru `ProcurementContract : Monitor`; data uji dibersihkan; definisi `Wfl` kembali nonaktif. Dikecualikan dengan alasan: cabang tahap diserahterimakan (terlambat sesudah BAST, kunci 409) dan kontrak `TERMINATED` hanya review kode (butuh `BE-PBJ-KP-008`, `011`). Bagian layar milik `FE-PBJ-KP-004`. Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-007.md)) |

### ✅ `BE-PBJ-KP-008` — Pemeriksaan dan BAST

| Aspek | Isi |
| --- | --- |
| Outcome | Pemeriksa mencatat hasil pemeriksaan kiriman atau tahap jasa. Bagian yang diterima langsung menjadi BAST, bagian yang ditolak menjadi NCR. Termin bersyarat "BAST ke-n" terpenuhi otomatis. Petugas melihat nomor PO dan GR tanpa izin Finance |
| Requirement / decision | `PBJ-DEC-013`, `113`, `118`, `120`, `122`, `125`, `129`, `134`, `135`, `138`; FR-KP-030, 031, 032, 061; `PBJ-AC-042`, `043` |
| Kontrak | `PBJ-KP-API` §Procurement Inspection, §Procurement BAST (daftar, detail, `document`), `GET /procurement-contracts/purchasing-references`; `PBJ-VAL-171`..`175`, `177`, `178`; `PBJ-KP-STATE` pemeriksaan/BAST dan termin |
| Reuse | `NumberSeriesAllocator` (`PMR`, `BAST`, `NCR`); QuestPDF (pola dokumen RFQ `BE-PBJ-PS-009`); `ProcurementDataScopeService` |
| Cakupan | `ProcurementInspectionsController`, `ProcurementBastsController`; `ProcurementInspectionService`: satu simpan (pemeriksaan + BAST bila ada yang diterima + NCR awal), pemeriksa ≠ pencatat kontrak (`171`), nomor GR wajib untuk barang (`172`) dan unik per paket (`173`), kuantitas ≤ sisa (`174`), seluruhnya ditolak wajib NCR kritis (`175`), batal hanya bila NCR pemeriksaan itu sudah ditutup dan kontrak `ACTIVE` (`178`), hitung ulang syarat termin (`PBJ-DEC-135`); dokumen BAST PDF; `purchasing-references` (nomor PO paket dan nomor GR pemeriksaan) |
| Dependency | `BE-PBJ-KP-006` |
| Acceptance criteria | `AT-KP-12` (BAST pertama → termin `CONDITION_MET`; pemeriksaannya dibatalkan → `PLANNED`), `AT-KP-20` API (403 `PBJ-VAL-171`), `21`, `22` (8 diterima, 2 ditolak + NCR kritis), `23`, `24`, `26` (409 `PBJ-VAL-178`), `27` (jasa dua tahap); `AT-KP-52` bagian API: `purchasing-references` terbaca dengan izin Pengadaan saja |
| Verifikasi | Uji API dan DB; aktor pemeriksa terpisah dari pencatat kontrak |
| Risiko / pemilik | Pembatalan wajib mengembalikan syarat termin dan sisa kuantitas. Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 7 Desember 2026.** QBE Strict `PASS` 12 berkas; build pengguna `PASS`; uji runtime 27/27 `PASS` (`AT-KP-12`, `20`..`24`, `26`, `27`, `52` API; uji ulang cabang tahap diserahterimakan `BE-PBJ-KP-007` — terlambat sesudah BAST, status "Sebagian", kunci 409; syarat tanggal termin; pemeriksa ≠ pencatat; run tercatat 26/27 karena satu asersi skrip salah, dibuktikan ulang lewat API dan DB); data uji dibersihkan; definisi `Wfl` kembali nonaktif. Dikecualikan dengan alasan: simpan serentak, catat/batal pada kontrak bukan `ACTIVE`, dan batal sesudah NCR ditutup hanya review kode (butuh `BE-PBJ-KP-009`, `011`). Bagian layar `AT-KP-20`, `52` milik `FE-PBJ-KP-005`. Laporan: ([laporan](../task/report/backend/BE-PBJ-KP-008.md)) |

### `BE-PBJ-KP-009` ✅ — NCR susulan dan penutupan

| Aspek | Isi |
| --- | --- |
| Outcome | Ketidaksesuaian yang baru ketahuan sesudah pemeriksaan dapat dicatat, dan NCR ditutup pemeriksa setelah tindak lanjut vendor terbukti |
| Requirement / decision | `PBJ-DEC-044` (data NCR untuk evaluasi vendor), `120`, `134`, `138`; FR-KP-033 |
| Kontrak | `PBJ-KP-API` §Procurement Non Conformance; `PBJ-VAL-160`, `179`; `PBJ-KP-STATE` NCR |
| Cakupan | `ProcurementNonConformancesController` (`filters/metadata`, daftar, buat susulan, detail, tutup, riwayat); `ProcurementNonConformanceService`: susulan hanya dari pemeriksaan berlaku, tutup wajib catatan tindak lanjut |
| Dependency | `BE-PBJ-KP-008` |
| Acceptance criteria | `AT-KP-25` (tutup tanpa catatan → 422 `PBJ-VAL-179`; dengan catatan → `CLOSED`); sesudah NCR pemeriksaan ditutup, pembatalan pemeriksaan pada `AT-KP-26` diterima |
| Verifikasi | Uji API dan DB |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 9 Desember 2026.** 6 endpoint NCR, tanpa migration; QBE Strict `PASS` 6 berkas; build pengguna `PASS`; uji runtime run 3 **16/16 `PASS`** (`AT-KP-25`, `AT-KP-26` API; NCR susulan, akses, daftar). Run 2 tercatat 14/16; cacat versi data pemeriksaan pada NCR susulan diperbaiki dan terbukti di run 3. Kontrak final (delta D-1) diuji runtime di `BE-PBJ-KP-011`. Data uji dibersihkan. Laporan [BE-PBJ-KP-009](../task/report/backend/BE-PBJ-KP-009.md) |

### `BE-PBJ-KP-010` ✅ — Addendum

| Aspek | Isi |
| --- | --- |
| Outcome | Perubahan nilai, waktu, atau lingkup kontrak diajukan sebagai addendum. Bila kenaikannya melewati sisa pagu salah satu unit, persetujuan mendapat langkah tambahan. Setelah disetujui, kontrak dan komitmen pagu mengikuti nilai baru |
| Requirement / decision | `PBJ-DEC-116`, `117`, `133` (barang yang ada saja), `137` (satu addendum berjalan; arti melewati sisa pagu); FR-KP-040, 041, 042; `PBJ-AC-039`, `040` |
| Kontrak | `PBJ-KP-API` §Procurement Contract Addendum; `PBJ-KP-STATE` addendum; `PBJ-VAL-166`, `168`, `169`, `170`; `PBJ-KP-INT` §2; arsitektur §8 (`PBJ-KTR-ADD`) |
| Reuse | `ProcurementAwardService.PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync` (`BE-PBJ-PS-017`); `ProcurementApprovalGateway`; `ProcurementWorkflowLifecycleHandler`; `NumberSeriesAllocator` (`ADD`) |
| Cakupan | `ProcurementContractAddendaController`; `ProcurementContractAddendumService`: draf dari kontrak `ACTIVE`, satu addendum berjalan (`168`), sekurang-kurangnya satu perubahan (`169`), kuantitas baru ≥ ber-BAST (`170`), termin usulan Σ = nilai usulan (`166`), `IsOverBudget` dari pratinjau → kondisi `PBJ_OVER_BUDGET`, nomor `ADD`, tarik, sinkron ulang; penerap `PBJ_CONTRACT_ADDENDUM`: terapkan barang, tahap, termin, nilai, tanggal akhir; jejak jadwal `ADDENDUM`; realokasi komitmen dalam transaksi yang sama; garis pagu tidak ada → `APPLY_FAILED` dan tetap `PENDING_APPROVAL`; cabang linimasa `Common` |
| Dependency | `BE-PBJ-KP-008`, `BE-PBJ-PS-017` [PS] |
| Acceptance criteria | `AT-KP-30`..`35` (termin belum disesuaikan; melewati pagu memuat langkah bersyarat; +10% disetujui → komitmen per unit naik proporsional dan Σ = nilai baru; kuantitas di bawah ber-BAST; addendum kedua 409; garis pagu belum ada lalu sinkron ulang); `AT-KP-50` untuk addendum |
| Verifikasi | Uji API dan DB (Σ komitmen aktif = nilai kontrak terbaru); matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat |
| Risiko / pemilik | Penerapan dan realokasi wajib satu transaksi; pembulatan ke sumber terakhir sama dengan penetapan. **Menyentuh `Common`** (linimasa). Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 9 Desember 2026.** 10 endpoint addendum, penerap `PBJ_CONTRACT_ADDENDUM` dengan realokasi komitmen satu transaksi, cabang linimasa `Common`; tanpa migration; QBE Strict `PASS` 7 berkas; build pengguna `PASS`; uji runtime run 2 **26/26 `PASS`** (`AT-KP-30`..`35`, `AT-KP-50` addendum; matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat; Σ komitmen aktif = nilai kontrak sesudah +10% dan sesudah pengurangan). Run 1 tercatat 25/26 karena satu asersi skrip salah. Dikecualikan dengan alasan: pemicu "garis pagu belum ada" pada `AT-KP-35` tidak dapat terjadi lewat API, sehingga mekanisme `APPLY_FAILED` → sinkron ulang dibuktikan dengan pemicu BAST; kontrak bukan `ACTIVE` saat disetujui, tahap jasa ber-BAST, dan pembuatan serentak hanya review kode. Data uji dibersihkan; definisi `Wfl` kembali nonaktif. Laporan [BE-PBJ-KP-010](../task/report/backend/BE-PBJ-KP-010.md) |

### `BE-PBJ-KP-011` ✅ — Penyelesaian dan pemutusan

| Aspek | Isi |
| --- | --- |
| Outcome | Kontrak yang semua barang/pekerjaannya diterima diselesaikan; NCR kritis yang masih terbuka butuh pengecualian. Kontrak yang bermasalah dapat diputus lewat persetujuan; komitmen pagu turun ke nilai yang sudah diterima. Status akhir tidak dapat dibuka ulang |
| Requirement / decision | `PBJ-DEC-120`, `121`, `126`, `127`, `132`; FR-KP-050, 051; `PBJ-AC-041`, `044` |
| Kontrak | `PBJ-KP-API` `complete`, `terminate`; `PBJ-KP-STATE` §1 (`COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `COMPLETED`, `TERMINATED`); `PBJ-VAL-168`, `176`, `177`; arsitektur §8 (`PBJ-KTR-SELESAI`, `PBJ-KTR-PUTUS`) |
| Reuse | `ReallocateCommitmentAsync` (`BE-PBJ-PS-017`, lewat realokasi `BE-PBJ-KP-010`); `ProcurementApprovalGateway` |
| Cakupan | Aksi selesaikan (langsung `COMPLETED` bila semua ber-BAST tanpa NCR kritis terbuka; lewat `PBJ-KTR-SELESAI` bila ada); aksi putuskan (`PBJ-KTR-PUTUS`, alasan wajib); penerap: `COMPLETED`; `TERMINATED` + komitmen = nilai ber-BAST per unit + termin belum terpenuhi `NOT_APPLICABLE`; ditolak → kembali `ACTIVE`; status akhir menolak semua aksi (409 `PBJ-VAL-160`); cabang linimasa |
| Dependency | `BE-PBJ-KP-009`, `BE-PBJ-KP-010` |
| Acceptance criteria | `AT-KP-40` (422 `PBJ-VAL-176`), `41` (`COMPLETED` langsung; aksi apa pun 409 `PBJ-VAL-160`), `42` (pengecualian), `43` (5 dari 15 ber-BAST → `TERMINATED`, Σ komitmen Rp 13.750.000, termin `NOT_APPLICABLE`, baris PR tidak kembali siap dipaketkan), `44` (pemutusan ditolak → `ACTIVE`, komitmen tetap) |
| Verifikasi | Uji API dan DB; matriks `Wfl` uji `PBJ-KTR-SELESAI` dan `PBJ-KTR-PUTUS` |
| Risiko / pemilik | **Menyentuh `Common`** (linimasa). Pemilik: builder backend |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 9 Desember 2026.** `POST /{id}/complete` (langsung `COMPLETED` atau pengecualian `PBJ-KTR-SELESAI`), `POST /{id}/terminate` (`PBJ-KTR-PUTUS`), penerap `PBJ_CONTRACT_COMPLETION` dan `PBJ_CONTRACT_TERMINATION` (pemutusan: realokasi komitmen ke nilai ber-BAST, termin belum terpenuhi `NOT_APPLICABLE`, termin tanggal yang sudah lewat `CONDITION_MET`, satu transaksi), tarik dan linimasa `?process=` untuk ketiga proses, cabang linimasa `Common`; tanpa migration; QBE Strict `PASS` 9 berkas; build pengguna `PASS`; uji runtime run 2 **18/18 `PASS`** (`AT-KP-40`..`44` dengan matriks `Wfl` uji `PBJ-KTR-SELESAI`/`PBJ-KTR-PUTUS`; Σ komitmen aktif sesudah pemutusan Rp 13.750.000; `AT-KP-43b` termin efektif; `K11-08` kontrak final menolak NCR dan batal pemeriksaan). Run 1 16/16 `PASS`; cacat termin bersyarat tanggal yang ditemukan sesudahnya diperbaiki dan terbukti di run 2. Dikecualikan dengan alasan: `APPLY_FAILED` pemutusan karena garis pagu belum ada tidak dapat terjadi lewat API; penyelesaian dan pemutusan kontrak jasa hanya review kode. Data uji dibersihkan; definisi `Wfl` kembali nonaktif. Laporan [BE-PBJ-KP-011](../task/report/backend/BE-PBJ-KP-011.md) |

## Tidak masuk roadmap ini

- Empat metode `PBJ-PS-INT` 1.2 — task `BE-PBJ-PS-017` di roadmap `pemilihan-penyedia` (pemilik perubahan).
- Status bayar termin dari Finance — `POST-MVP` (`PBJ-CAP-014`, `016`, `FIN-OQ-141`).
- Pencocokan nomor GR ke GR Finance — `PBJ-CAP-039`.
- Denda keterlambatan, data jaminan/uang muka/retensi terstruktur, NCR garansi sesudah selesai — `POST-MVP` (`PBJ-DEC-119`, `128`, `121`).
- Notifikasi aktif di luar `Wfl` — menunggu `PBJ-OQ-015`.
- Evaluasi vendor per kontrak — `manajemen-vendor` `S-V7`; data keterlambatan dan NCR sudah tersedia (`PBJ-KP-INT` bagian 3).
- Register aset — AssetManagement dari GR Finance (`PBJ-DEC-124`).
- Pengisian matriks persetujuan nyata dan aktivasi definisi `PBJ-KTR*` — tindakan admin `Wfl` dari SOP (`PBJ-OQ-019`), bukan task kode.
- Penggantian aturan contoh dengan nilai SOP — tindakan admin di layar Aturan SPK/Kontrak (`PBJ-OQ-042`).
- Penerapan bundel izin `PBJ-DEC-139` ke jabatan nyata — tindakan Admin Akses Role, bukan task kode.
