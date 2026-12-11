# Laporan Perubahan Frontend — `FE-PBJ-KP-008`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-008` |
| Judul | Penyelesaian, pemutusan, dan keterjangkauan seluruh layar |
| Slice | Gelombang 6, blok 5 roadmap frontend `kontrak-pelaksanaan` revisi 1 (task terakhir roadmap frontend) |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 5, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-01` (butir menu 9 Penyelesaian), aksi Selesaikan/Putuskan `FE-PBJ-KP-03`, `FE-PBJ-PP-17` jenis `PBJ_CONTRACT_COMPLETION` dan `PBJ_CONTRACT_TERMINATION`; `AT-KP-40`..`44` (layar), `AT-KP-63`; `UAT-KP-10`, `11` |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract `complete`, `terminate`, `withdraw`, `GET /{id}/approval?process=`; `PBJ-KP-STATE` §1 (`COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `COMPLETED`, `TERMINATED`); `PBJ-KP-VAL` `PBJ-VAL-160`, `168`, `176`, `177`; `PBJ-KP-PERM` `ProcurementContract : Complete, Terminate` |
| Wewenang UI | `PBJ-FE-001` (label menu), `PBJ-FE-002` (satu layar daftar dengan saringan awal berbeda per butir menu), `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server), `PBJ-FE-004` (hero daftar tanpa tombol); susunan kartu, bunyi dialog, dan letak tombol `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-004` ✅, `FE-PBJ-KP-006` ✅, `FE-PBJ-KP-007` ✅, `BE-PBJ-KP-011` ✅ |
| Klasifikasi | `MEDIUM` — 1 butir menu dan route baru (varian `-01`), 2 aksi dan 2 dialog baru di `-03`, 2 jenis dokumen di `-17`, 2 fungsi service, perluasan hook; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan FE-PBJ-KP-008", 10–11 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `785a92340` (branch `sukmagpV2`; perubahan `FE-PBJ-KP-007` dan task ini belum di-commit) |
| Commit backend yang dijadikan rujukan | `774e9ec8` (branch `sukmagp`) |
| Tanggal | 11 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(5) terbukti di layar (bagian 6). Uji layar 17/17 `PASS` sesudah dua cek ulang selektor. ESLint 12 berkas task dan `npm run lint:errors` exit 0. Grep anti-regresi bersih. `npm run build` pengguna `PASS` 11 Desember 2026 09.05.50 atas versi akhir (0 berkas `src` lebih baru; route `contracts/completion` ada). Matriks `Wfl` uji dicabut dan data uji dibersihkan |

---

## 1. Keadaan yang ditemukan di awal

Backend penyelesaian dan pemutusan sudah lengkap (`BE-PBJ-KP-011` ✅):

- `POST /procurement-contracts/{id}/complete` dengan `{expectedRowVersion, reason}`:
  - Bila masih ada barang atau tahap yang belum diserahterimakan, server menolak dengan 422 `PBJ-VAL-176`. Contoh pesan:
    "Belum dapat diselesaikan: Kursi roda sisa 10 belum diserahterimakan."
  - Bila semua sudah diterima dan tidak ada NCR kritis terbuka, kontrak langsung `COMPLETED`.
  - Bila ada NCR kritis terbuka, penyelesaian menjadi pengecualian. Kontrak berstatus `COMPLETION_PENDING_APPROVAL` dan
    diputus lewat `PBJ-KTR-SELESAI`.
- `POST /{id}/terminate` selalu lewat `PBJ-KTR-PUTUS` dan menghasilkan `TERMINATION_PENDING_APPROVAL`.
  - Alasan wajib diisi (422 `PBJ-VAL-177`, maksimal 500 karakter).
  - Bila disetujui, kontrak menjadi `TERMINATED`. Termin yang belum terpenuhi menjadi `NOT_APPLICABLE` ("Tidak berlaku"), dan
    komitmen pagu direalokasi menjadi nilai yang sudah diterima.
  - Bila ditolak, kontrak kembali `ACTIVE`.
- `withdraw` juga berlaku untuk dua status menunggu penutupan dan mengembalikan kontrak ke `ACTIVE` (delta D-1 `BE-PBJ-KP-011`).
- `GET /{id}/approval?process=CONTRACT|COMPLETION|TERMINATION` memilih instance `Wfl` per proses (delta D-2).

Sesudah `FE-PBJ-KP-007`, frontend belum punya bagian mana pun dari penutupan kontrak:

- Tidak ada butir menu Penyelesaian.
- Tidak ada tombol Selesaikan atau Putuskan di Detail Kontrak.
- Tidak ada pesan untuk empat status penutupan.
- Antrean Persetujuan Paket & Kontrak tidak mengenal dua jenis dokumen baru.
- Tab Persetujuan hanya membaca persetujuan kontrak.

---

## 2. Proses bisnis dari sisi pengguna

Contoh: tiga SPK berstatus Aktif dengan pagu IGD Rp 25.000.000.

| SPK | Isi | Keadaan |
| --- | --- | --- |
| `SPK-000030` | Kursi roda 15 unit, Rp 14.250.000 | Baru 5 unit diterima lewat BAST. Termin 1 (BAST ke-1) sudah terpenuhi, termin 2 (BAST ke-2) belum |
| `SPK-000031` | Tongkat 10 unit, Rp 3.800.000 | Diterima penuh, tetapi `NCR-000017` kritis masih terbuka |
| `SPK-000032` | Masker bedah 5 kotak, Rp 1.425.000 | Diterima penuh |

1. Manajer Pengadaan membuka **Serah Terima Hasil → Penyelesaian**.
   - Daftar menampilkan kontrak berjalan dengan saringan awal Aktif.
   - Lima kartu menghitung Aktif, Menunggu Persetujuan Penyelesaian, Menunggu Persetujuan Pemutusan, Selesai, dan Diputus.
   - Saringan status hanya berisi tiga status berjalan. Tidak ada tombol **+ Buat Kontrak**.
2. Manajer membuka `SPK-000030`, lalu menekan **Selesaikan**.
   - Dialog "SPK belum dapat diselesaikan" menampilkan "Barang belum lengkap diterima: Kursi roda sisa 10 belum
     diserahterimakan lewat BAST…".
   - Dialog tidak punya isian alasan, dan tombol Selesaikan nonaktif.
3. Vendor tidak sanggup mengirim sisa kursi roda, jadi manajer menekan **Putuskan**.
   - Dialog "Ajukan pemutusan SPK?" menjelaskan akibatnya bila disetujui dan bila ditolak, serta mencantumkan "Belum
     diterima: Kursi roda sisa 10".
   - Tombol **Ajukan Pemutusan** baru aktif sesudah alasan diisi.
   - Sesudah diajukan, kontrak berstatus Menunggu Persetujuan Pemutusan. Pesan status memuat alasannya, dan tab Persetujuan
     menampilkan "Persetujuan Pemutusan Kontrak".
   - Tombol Selesaikan/Putuskan hilang dan diganti **Tarik pengajuan**.
4. Penyetuju menolak pemutusan karena vendor menjanjikan pengiriman susulan.
   - `SPK-000030` kembali Aktif dan termin 2 tetap Direncanakan.
   - Tab Persetujuan tetap menyimpan riwayat pemutusan yang ditolak.
5. Tenggat tambahan lewat, sehingga manajer mengajukan pemutusan lagi.
   - Penyetuju membuka **Persetujuan Paket & Kontrak**, memilih jenis **Pemutusan Kontrak**, dan melihat tugas "1. Penyetuju
     pemutusan kontrak".
   - **Lihat** membuka Detail Kontrak tanpa tombol pemilik. Penyetuju menekan **Setujui**.
   - `SPK-000030` menjadi Diputus. Termin 2 berstatus "Tidak berlaku".
   - Komitmen pagu turun dari Rp 14.250.000 menjadi Rp 4.750.000 (5/15 bagian), sehingga sisa pagu bertambah Rp 9.500.000.
6. Manajer menyelesaikan `SPK-000031`.
   - Dialog berjudul "Ajukan penyelesaian dengan pengecualian?" dan menampilkan "NCR kritis masih terbuka: NCR-000017".
   - Isian berlabel "Alasan pengecualian". Kontrak berstatus Menunggu Persetujuan Penyelesaian.
   - Penyetuju menyetujui lewat jenis **Penyelesaian Kontrak**, dan kontrak menjadi Selesai. NCR tetap terbuka dan ditutup lewat
     menu Ketidaksesuaian.
7. Manajer menyelesaikan `SPK-000032`.
   - Dialog "Selesaikan SPK?" menyatakan kontrak langsung berstatus Selesai.
   - Sesudah dikonfirmasi, hero hanya menampilkan **Kembali**, dan tidak ada tombol aksi di tab mana pun.
8. Kontrak yang sudah tertutup keluar dari Penyelesaian dan tampil di **Arsip Kontrak**.
9. Pengguna yang hanya berizin `ProcurementContract : Read` melihat kontrak Aktif tanpa tombol Selesaikan/Putuskan.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Controllers/ProcurementContractsController.cs`, `Services/ProcurementContractApprovalService.cs`, `DTOs/ContractDtos.cs` (backend) | Route `complete`/`terminate`, isi permintaan, kode galat, field `ContractResponse` penutupan |
| `task/report/backend/BE-PBJ-KP-011.md` | Aturan penutupan, delta D-1 (`withdraw`) dan D-2 (`?process=`) |
| `MstWorkflowDefinition`/`MstWorkflowStep` `PBJ-KTR-SELESAI`, `PBJ-KTR-PUTUS` (SELECT) | Nama definisi, `RequestType`, nama langkah |
| `03-frontend-architecture.md` (sub-modul) | Daftar layar `-01`..`-17`, peta butir menu 7–9 |
| `contract-list-view.jsx`, `use-contract-list.jsx` | Varian daftar per butir menu (`PBJ-FE-002`) |
| `contract-detail-view.jsx`, `use-contract-detail.jsx`, `contract-detail-tabs.jsx` | Aksi hero, pesan status, tab Persetujuan |
| `procurement-approval-inbox-view.jsx`, `procurement-approval-service.js`, `procurement-approval-panel.jsx` | Antrean `-17`, panel persetujuan |
| `confirm-modal.jsx`, `information-alert.jsx` | Isian alasan, tombol nonaktif, alert tanpa pesan |
| `left-sidebar-items-virtualized.jsx` | Struktur grup sidebar untuk uji per butir menu |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Route `contractCompletion`; jenis dokumen `PBJ_CONTRACT_COMPLETION` "Penyelesaian Kontrak" dan `PBJ_CONTRACT_TERMINATION` "Pemutusan Kontrak" (route Detail Kontrak) dan pemasukannya ke jenis dokumen `-17`; label riwayat `COMPLETE`, `TERMINATE` |
| `src/lib/services/corporate/procurement/contract-service.js` | Diubah | `completeContract`, `terminateContract` (`expectedRowVersion`, `reason`) |
| `src/lib/services/corporate/procurement/procurement-approval-service.js` | Diubah | Basis panel dua jenis baru dan peta `process` (`COMPLETION`, `TERMINATION`) untuk `GET /{id}/approval` |
| `src/lib/hooks/corporate/procurement/use-contract-list.jsx` | Diubah | Varian `COMPLETION`: saringan awal Aktif, status dikunci ke tiga status berjalan |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Diubah | `CONTRACT_CLOSING_PENDING_STATUSES`, `CONTRACT_WITHDRAWABLE_STATUSES`, `completionCheckOf` (barang/tahap belum diterima, NCR kritis terbuka); `closable`; aksi `complete` dan `terminate` lewat `useProcurementAction`; pesan Tarik untuk status penutupan |
| `src/components/view/corporate/procurement/contract/contract-closure-dialogs.jsx` | Baru | `CompleteContractDialog` (belum lengkap / pengecualian / langsung selesai; penghalang addendum berjalan) dan `TerminateContractDialog`, keduanya `ConfirmModal` beralasan maksimal 500 karakter |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Diubah | Tombol Selesaikan (`Complete`) dan Putuskan (`Terminate`) hanya untuk kontrak Aktif; pesan empat status penutupan; Tarik untuk status penutupan; tab Persetujuan berisi panel per proses; tombol Kembali ke Penyelesaian untuk status menunggu penutupan |
| `src/components/view/corporate/procurement/contract/contract-detail-tabs.jsx` | Diubah | Baris Diselesaikan dan Diputus di Ringkasan |
| `src/components/view/corporate/procurement/contract/contract-list-view.jsx` | Diubah | Salinan teks dan lima kartu penutupan untuk varian `COMPLETION`; tanpa "+ Buat Kontrak" |
| `src/app/corporate/procurement/contracts/completion/page.jsx` | Baru | Route Penyelesaian (judul metadata "Penyelesaian") |
| `src/app/corporate/procurement/approvals/packages/page.jsx` | Diubah | Deskripsi layar menyebut penyelesaian dan pemutusan kontrak |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir Penyelesaian di grup Serah Terima Hasil sesudah Ketidaksesuaian, dijaga `ProcurementContract : Read` |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`.
- Route, jenis dokumen, dan label riwayat berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, berkas CSS, atau Axios instance baru. Tidak ada base component yang diubah.
- Aksi memakai `useProcurementAction` untuk mencegah klik ganda dan menampilkan toast. Respons 409 `PBJ-VAL-090`/`091` menampilkan
  kartu "Muat ulang".
- Tombol disembunyikan menurut izin dan status sebagai bantuan saja. Server tetap memutuskan (`PBJ-FE-003`), dan tolakannya tampil
  di dalam dialog.

### Keputusan base component (gerbang keputusan)

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Daftar Penyelesaian (hero, saringan, tabel) | `ContractListView` (`Hero`, `DataFilter`, `FilterSelect`, `DataTable`) | butir SPK, Arsip, Monitoring | `REUSE` | Varian `COMPLETION` |
| Kartu ringkasan | `SummaryGrid` | daftar kontrak | `REUSE` | Lima kartu penutupan |
| Butir menu | `menu-items.jsx` | menu 9 | `REUSE` | Data menu saja |
| Tombol Selesaikan/Putuskan | `BaseButton` `success`/`danger` | hero Detail Kontrak | `REUSE` | — |
| Pesan status dan peringatan | `InformationAlert` | Detail Kontrak | `REUSE` | — |
| Panel persetujuan | `ProcurementApprovalPanel` | Detail Kontrak | `REUSE` | Satu panel per proses |
| Antrean `-17` | `ProcurementApprovalInboxView` | `FE-PBJ-KP-007` | `REUSE` | Jenis dokumen lewat konstanta |
| Baris Diselesaikan/Diputus | `SummaryList` | tab Ringkasan | `REUSE` | — |
| Pembacaan persetujuan per proses | `procurement-approval-service.js` | basis per jenis dokumen | `EXTEND` | Opsi 1 |
| Dialog Selesaikan | `ConfirmModal` (`children`, `requireReason`) + `InformationAlert` | dialog Batalkan pemeriksaan `FE-PBJ-KP-005` | `COMPOSE` | Opsi 2 |
| Dialog Putuskan | `ConfirmModal` + `InformationAlert` | sama | `COMPOSE` | Opsi 2 |

Pilihan untuk elemen yang bukan `REUSE`:

1. **Pembacaan persetujuan per proses.**
   1. `EXTEND` service dengan peta `process` per jenis dokumen, diteruskan sebagai query `?process=` **(rekomendasi)**. Panel tidak
      berubah, dan jenis dokumen lama tidak mengirim parameter, sehingga perilakunya tetap.
   2. Prop baru pada `ProcurementApprovalPanel`. Akibatnya setiap pemanggil panel ikut tersentuh.
2. **Dialog Selesaikan dan Putuskan.**
   1. `COMPOSE` `ConfirmModal` beralasan dengan isi `InformationAlert` **(rekomendasi)**. Rupa dan isian alasannya sama dengan
      dialog lain di modul, dan tidak menambah komponen.
   2. Modal form baru. Rupa dialog modul menjadi tidak seragam, dan aturan alasan terduplikasi.
3. **Kesiapan di daftar** (dipertimbangkan, tidak dibuat).
   1. Tidak ada kolom kesiapan **(rekomendasi)**. `ContractListItem` tidak membawa data penerimaan atau NCR (F-1).
   2. Kolom kesiapan dari detail per baris. Pilihan ini butuh N request per halaman.

`EXTEND` di atas tidak mengubah perilaku default dan bukan base component bersama, sehingga tidak menunggu keputusan pengguna. Tidak
ada status `NEW` atau `WRAP`.

```text
UI GATE: 11 elemen — REUSE 8, EXTEND 1, COMPOSE 2, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks memuat di tabel Penyelesaian; tombol konfirmasi dialog ber-`loading` dan isian alasan terkunci |
| Kosong | "Belum ada data pada saringan ini." dengan keterangan varian Penyelesaian |
| Gagal muat | `InformationAlert` dengan pesan server dan **Coba lagi** |
| Tanpa hak akses | Tanpa `Complete`/`Terminate`, tombol tidak tampil (uji `RO`). Tanpa `Read`, butir menu tersembunyi dan route berakhir di `AccessDeniedGate` |
| Belum lengkap diterima | Dialog menyebut barang dengan sisanya (atau "Tahap n" untuk jasa), tanpa isian alasan, dengan tombol nonaktif dan **Tutup**. Server tetap menjawab 422 `PBJ-VAL-176` |
| NCR kritis terbuka | Dialog pengecualian menyebut nomor NCR dan menjelaskan bahwa NCR tetap terbuka |
| Addendum berjalan | Kedua dialog menampilkan "Addendum masih berjalan" dengan pesan yang sama dengan 409 `PBJ-VAL-168`, dan tombolnya nonaktif |
| Validasi isian | Alasan wajib untuk aksi yang diizinkan, maksimal 500 karakter, dan karakter kontrol dibuang. Server tetap menjawab 422 `PBJ-VAL-177` |
| Tolakan server | Pesan tampil di dalam dialog sebagai alert merah, dan dialog tetap terbuka |
| Menunggu penutupan | Pesan status memuat alasan. Tab Persetujuan dibuka otomatis. Tombol yang tampil hanya **Tarik pengajuan** dan **Sinkronkan persetujuan** |
| Selesai/Diputus | Pesan status dengan waktu penutupan; hero hanya **Kembali**; tidak ada tombol aksi di tab mana pun (`AT-KP-41`) |
| Data basi | 409 `PBJ-VAL-090`/`091` menutup dialog dan menampilkan kartu "Data kontrak sudah diubah orang lain" dengan **Muat ulang** |
| Pengiriman ganda | `useProcurementAction` mengabaikan klik kedua |

---

## 5. Endpoint yang dikonsumsi

Base URL: `/api/v1/corporate/procurement-management/procurement-contracts`

#### Corporate / Procurement Management / Procurement Contract

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Penyelesaian; `status` dikunci ke `ACTIVE`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL` | `ProcurementContract : Read` |
| `GET` | `/summary` | Lima kartu penutupan | `… : Read` |
| `GET` | `/filters/metadata` | Opsi status dan jenis | `… : Read` |
| `GET` | `/{id}` | Detail Kontrak; isi dialog dari `items[].acceptedQuantity`, `stages[].deliveryStatus`, `nonConformances[]` | `… : Read` |
| `GET` | `/{id}/approval?process=COMPLETION\|TERMINATION` | Panel persetujuan penutupan | `… : Read` |
| `POST` | `/{id}/complete` | Selesaikan (`expectedRowVersion`, `reason`) → `COMPLETED` atau `COMPLETION_PENDING_APPROVAL` | `… : Complete` |
| `POST` | `/{id}/terminate` | Putuskan (`expectedRowVersion`, `reason`) → `TERMINATION_PENDING_APPROVAL` | `… : Terminate` |
| `POST` | `/{id}/withdraw` | Tarik pengajuan penutupan → `ACTIVE` | `… : Submit` |

#### Corporate / Human Resource / Approval Inbox

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/approval-inbox?referenceType=PBJ_CONTRACT_COMPLETION\|PBJ_CONTRACT_TERMINATION` | `-17` jenis Penyelesaian Kontrak dan Pemutusan Kontrak | `ApprovalInbox : Read` |
| `POST` | `/approval-inbox/{assignmentId}/approve` | Setujui dari `-17` | `ApprovalInbox : Approve` |

Contoh permintaan Putuskan:

```json
{ "expectedRowVersion": "cfb59c9b-b916-47fc-86f7-d393cc4399a0", "reason": "Vendor tidak sanggup mengirim sisa 10 kursi roda; surat peringatan ke-2 tidak dijawab" }
```

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Kartu task menyebut "kontrak berjalan yang siap atau menunggu selesai". `ContractListItem` tidak membawa data penerimaan atau NCR, sehingga daftar menampilkan seluruh kontrak berjalan (saringan awal Aktif) tanpa tanda siap | Kesiapan diperiksa di dialog Selesaikan dari detail kontrak, dan server tetap menolak dengan `PBJ-VAL-176`. Kolom kesiapan butuh field baru di backend dan menjadi bahan task lanjutan bila diminta |
| F-2 | Tolak tidak tersedia di `-17`, yang hanya punya Setujui dan Minta revisi. Uji `AT-KP-44` menolak lewat endpoint kotak masuk yang dipakai Kotak Masuk Terpadu (`POST /approval-inbox/{id}/reject`) | Perilaku `-17` yang sudah ada: penolakan butuh alasan baku `Wfl` (sama dengan F-9 `FE-PBJ-KP-007`) |
| F-3 | **Lihat** di `-17` untuk kedua jenis baru membuka Detail Kontrak `-03`, karena penyelesaian dan pemutusan tidak punya layar sendiri | Sesuai `03-frontend-architecture.md` §4.1: aksi selesaikan/putuskan ada di `-03` |
| F-4 | Tab Persetujuan menampilkan beberapa panel berurutan: proses yang menunggu lebih dulu, lalu proses penutupan sebelumnya (instance yang ditolak tetap terbaca), lalu persetujuan kontrak | Memakai D-2 `BE-PBJ-KP-011` (`?process=`) |
| F-5 | Dialog Selesaikan sudah menahan kasus yang pasti ditolak server (belum lengkap diterima, addendum berjalan) sebelum request dikirim | `AT-KP-40` meminta pesan "belum lengkap diterima"; pesan server tetap tampil bila data di layar basi |

---

## 6. Verifikasi

### Aktor

| Aktor | Unit | Izin |
| --- | --- | --- |
| `mgr` (Manajer Pengadaan) | Pengadaan | `ProcurementContract : Read, Create, Update, Submit, Monitor, Complete, Terminate, ReadAllUnits, ReadPrice`; `ProcurementContractAddendum : Read, Create, Update, Submit`; `ProcurementInspection : Read, Create, Cancel`; `ProcurementNonConformance : Read, Create, Close`; `ProcurementContractTypeRule : Read`; `ApprovalInbox : Read`; lampiran dan paket baca |
| `appr` (penyetuju) | Pengadaan | `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision`; `ProcurementContract : Read` dan izin baca pendukung |
| `ro` (pembaca kontrak) | IGD | `ProcurementContract : Read` saja |
| `proc`, `insp`, `reqI`, `ver` (pendukung fixture) | IGD/Pengadaan | Pembuat kontrak, pemeriksa, peminta, dan verifikator PR |

Seluruh aktor adalah akun uji non-SuperAdmin yang dibuat lewat API.

### Data uji (fixture run `20261210161143`, dibuat lewat API)

| Data | Isi |
| --- | --- |
| Pagu | IGD 2027 Rp 25.000.000; sisa sebelum uji Rp 5.525.000 |
| `SPK-000030` (`PKT-000082`) | Kursi roda 15 × Rp 950.000 = Rp 14.250.000; tahap 5 dan 10; termin 1 Rp 4.750.000 (BAST ke-1), termin 2 Rp 9.500.000 (BAST ke-2); `PMR-000036` diterima 5 + `BAST-000035` |
| `SPK-000031` (`PKT-000083`) | Tongkat 10, Rp 3.800.000; `PMR-000037` dengan `NCR-000017` kritis terbuka, `PMR-000038`; diterima 10/10 |
| `SPK-000032` (`PKT-000084`) | Masker bedah 5, Rp 1.425.000; `PMR-000039` diterima 5/5; termin bertanggal |
| Matriks `Wfl` uji | `PBJ-KTR-SELESAI` dan `PBJ-KTR-PUTUS`, `SpecificUser` `appr`; satu alasan tolak uji `PBJ_CONTRACT_TERMINATION`. Definisi pendukung fixture (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`) dikembalikan di akhir fixture |

### Hasil

Skrip `fekp008_pw.cjs` (Playwright, Chromium headless, 1600 × 1400, geolokasi rumah sakit) berjalan di `http://localhost:3000`
milik pengguna, dengan backend 7184 milik pengguna.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --max-warnings=0` 12 berkas task (10 diubah, 2 baru), diulang 11 Desember 2026 atas versi akhir | exit 0 | `PASS` | `fekp008_lint.txt` |
| `npm run lint:errors` (seluruh repository) | exit 0 | `PASS` | `fekp008_lint_all.txt` |
| Grep anti-regresi baris tambahan 7 berkas tampilan: hex, `rgb(`/`rgba(`, `<button`, `btn-*`, `<table`, `fw-*`, `!important`, `font-size` | 0 temuan, kecuali `className="fs-4"` pada ikon butir menu, yang mengikuti pola 707 ikon menu di `HEAD` | `PASS` | Keluaran perintah |
| Berkas CSS berubah | 0 | `PASS` | `git diff --stat` |
| `npm run build` (pengguna, 11 Desember 2026) | `BUILD_ID` 09.05.50; 0 berkas `src` lebih baru; `/corporate/procurement/contracts/completion` ada di `app-path-routes-manifest.json` | `PASS` | Pemeriksaan `.next` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `RO` `ro` membuka `SPK-000030` Aktif: hero hanya **Kembali** | Sesuai | `PASS` | `FEKP008-RO-tanpa-tombol.png` |
| `M1` Penyelesaian: `GET status=ACTIVE`, tiga opsi status, tiga SPK fixture, tanpa + Buat Kontrak | Jalan 1 `FAIL` karena selektor: judul kartu ber-CSS huruf kapital, dan `h1` pertama adalah header tersembunyi. Tangkapan layar menunjukkan hero "Penyelesaian", lima kartu, dan tiga SPK | `PASS` lewat `M1r` | `FEKP008-M1-penyelesaian.png` |
| `M1r` Cek ulang selektor tidak peka huruf: judul hero Penyelesaian; kartu Penyelesaian 1, Pemutusan 1, Selesai 1; saringan Menunggu Persetujuan Penyelesaian → `status=COMPLETION_PENDING_APPROVAL` memuat `SPK-000031` | Sesuai | `PASS` | `FEKP008-M1r-penyelesaian-menunggu.png` |
| `M2` `AT-KP-40`: **Buka** dari daftar → `-03`; Selesaikan → "SPK belum dapat diselesaikan", "Barang belum lengkap diterima … Kursi roda … sisa 10 belum diserahterimakan lewat BAST"; 0 isian alasan; Selesaikan nonaktif | Sesuai | `PASS` | `FEKP008-M2-belum-lengkap.png` |
| `M3` Putuskan: dialog berisi akibat dan "Belum diterima … sisa 10"; tombol nonaktif tanpa alasan; `POST /terminate` 200 dengan `expectedRowVersion` dan `reason` → `TERMINATION_PENDING_APPROVAL`; toast "Pemutusan diajukan"; pesan beralasan; tab Persetujuan "Persetujuan Pemutusan Kontrak" / "Penyetuju pemutusan kontrak"; hero tanpa Selesaikan/Putuskan, dengan Tarik pengajuan | Sesuai | `PASS` | `FEKP008-M3-dialog-putuskan.png`, `FEKP008-M3-pemutusan-menunggu.png` |
| `M4` Saringan Menunggu Persetujuan Pemutusan → `status=TERMINATION_PENDING_APPROVAL` memuat `SPK-000030` | Sesuai | `PASS` | `FEKP008-M4-saringan-pemutusan.png` |
| `M5` `AT-KP-44`: `appr` menolak (`POST /approval-inbox/{id}/reject` 200, F-2) → `ACTIVE`; pesan "disetujui dan berlaku"; Selesaikan/Putuskan tampil lagi; termin 2 Direncanakan; panel pemutusan Ditolak tetap terbaca | Sesuai | `PASS` | `FEKP008-M5-ditolak-kembali-aktif.png` |
| `M6` Putuskan kedua kali → `POST /terminate` 200 | Sesuai | `PASS` | Hasil JSON |
| `M7` `SPK-000031`: dialog "Ajukan penyelesaian dengan pengecualian?", "NCR kritis masih terbuka NCR-000017", "Alasan pengecualian", tombol nonaktif tanpa alasan; `POST /complete` 200 → `COMPLETION_PENDING_APPROVAL`; toast "Pengecualian penyelesaian diajukan"; panel "Persetujuan Pengecualian Penyelesaian Kontrak" | Sesuai | `PASS` | `FEKP008-M7-dialog-pengecualian.png`, `FEKP008-M7-pengecualian-menunggu.png` |
| `M8` `AT-KP-41`: `SPK-000032` dialog "Selesaikan SPK?" dan "langsung berstatus Selesai"; `POST /complete` 200 → `COMPLETED`; toast "SPK selesai"; pesan "SPK selesai pada 11 Des 2026, 09.11 …"; hero hanya Kembali; 0 tombol aksi di 11 tab; Ringkasan memuat Diselesaikan | Sesuai | `PASS` | `FEKP008-M8-selesai-tanpa-aksi.png` |
| `A1` `-17` penyetuju: enam jenis dokumen (Persiapan Paket, Penetapan Penyedia, SPK/Kontrak, Addendum Kontrak, Penyelesaian Kontrak, Pemutusan Kontrak); baris `SPK-000030` "1. Penyetuju pemutusan kontrak" Perlu tindakan; **Lihat** → `-03` dengan pesan pemutusan menunggu, hero hanya Kembali | Sesuai | `PASS` | `FEKP008-A1-antrean-pemutusan.png`, `FEKP008-A1-detail-penyetuju.png` |
| `A2` Setujui pemutusan → toast Disetujui; antrean kosong untuk `SPK-000030` | Sesuai | `PASS` | Hasil JSON |
| `A3` Jenis Penyelesaian Kontrak: `SPK-000031` "1. Penyetuju pengecualian penyelesaian"; Setujui → Disetujui; antrean kosong | Sesuai | `PASS` | `FEKP008-A3-antrean-penyelesaian.png` |
| `F1` `AT-KP-43`/`UAT-KP-11`: badge Diputus; pesan "SPK diputus pada … Termin yang belum terpenuhi tidak berlaku …"; hero hanya Kembali; tab Termin: termin 1 Syarat Terpenuhi, termin 2 Tidak Berlaku (`NOT_APPLICABLE`); Ringkasan "Alasan Pemutusan" dan "Diputus"; komitmen Rp 4.750.000 = 5/15 × Rp 14.250.000; sisa pagu Rp 5.525.000 → Rp 15.025.000 | Jalan 1 `FAIL` karena selektor: badge ber-CSS `capitalize` terbaca "Tidak Berlaku". Jalan 2 dengan selektor tidak peka huruf `PASS` | `PASS` | `FEKP008-F1-diputus-termin.png` |
| `F2` `AT-KP-42`/`UAT-KP-10`: `SPK-000031` badge Selesai; pesan "SPK selesai pada …"; hero hanya Kembali; panel "Persetujuan Pengecualian Penyelesaian Kontrak" Disetujui; `completionReason` tersimpan | Sesuai | `PASS` | `FEKP008-F2-selesai-pengecualian.png` |
| `F3` Penyelesaian (Aktif) tidak lagi memuat ketiga SPK; Arsip Kontrak Selesai memuat `SPK-000031` dan `SPK-000032`; saringan Diputus memuat `SPK-000030` | Sesuai | `PASS` | `FEKP008-F3-arsip-diputus.png` |
| `N1` `AT-KP-63`: 20 butir menu dibuka lewat sidebar (grup dibuka bila tertutup). Setiap butir: URL tepat, butir aktif `aria-current` sama, judul tampil, tanpa Akses Ditolak | 20/20 | `PASS` | `FEKP008-N01-…` s.d. `FEKP008-N20-…` |
| `N2` `AT-KP-63` layar anak: `-02` dari "+ Buat Kontrak" SPK; `-03` dari **Buka** Arsip; detail `-14` dari BAST lalu `-03`; detail `-15` dari Ketidaksesuaian lalu `-03`; `-13` dari "Catat Pemeriksaan". `-06` dari `-05` tidak teruji karena tidak ada addendum aktif di basis data (bagian keterjangkauan) | 7 jalur terbukti | `PASS` | `FEKP008-N2-*.png` |

Total uji layar: 17 butir; seluruhnya `PASS` sesudah `M1r` dan jalan 2 `F1`. Setiap `FAIL` berasal dari selektor skrip, dan unsur
kriterianya terbukti lewat cek ulang dan tangkapan layar.

### Keterjangkauan layar `-01`..`-17` (`AT-KP-63`)

| Layar | Jalan masuk | Bukti |
| --- | --- | --- |
| `-01` Daftar Kontrak | Butir menu SPK, Kontrak, Arsip Kontrak, Monitoring Pesanan, Penyelesaian | `N1` (N02, N03, N06, N07, N18) |
| `-02` Buat Kontrak | "+ Buat Kontrak" di `-01` SPK/Kontrak; "Buat Kontrak" di Detail Paket | `N2`; `package-detail-view.jsx:295` |
| `-03` Detail Kontrak | **Buka** di `-01`; tombol kontrak di `-04`, `-07`..`-12` (`contract-monitoring-list-shell.jsx`, `contract-purchasing-reference-list-view.jsx`, `contract-inspection-list-view.jsx`); detail `-14`/`-15`; **Lihat** `-17` | `M2`, `N2`, `A1`; uji `FE-PBJ-KP-004`/`005` |
| `-04` Termin Pembayaran | Butir menu | `N1` (N04) |
| `-05` Perubahan Kontrak | Butir menu | `N1` (N05) |
| `-06` Form/Detail Addendum | **Buka** di `-05` (`contract-addendum-list-view.jsx:77`); tab Addendum `-03` (`contract-detail-view.jsx:469`) | Uji `FE-PBJ-KP-007`; tidak diulang karena 0 addendum aktif |
| `-07` Purchase Order | Butir menu | `N1` (N01) |
| `-08` Jadwal Kirim / Progres Jasa / Keterlambatan | Tiga butir menu | `N1` (N08..N10) |
| `-09` Perubahan Jadwal | Butir menu | `N1` (N11) |
| `-10` Kendala | Butir menu | `N1` (N12) |
| `-11` Serah Terima Barang | Butir menu | `N1` (N13) |
| `-12` Pemeriksaan / Serah Terima Pengerjaan | Dua butir menu | `N1` (N14, N15) |
| `-13` Catat Pemeriksaan | "Catat Pemeriksaan" di `-12` dan tab Pemeriksaan & BAST `-03` | `N2`; `contract-detail-view.jsx:473` |
| `-14` BAST | Butir menu; detail dari **Buka** | `N1` (N16), `N2` |
| `-15` Ketidaksesuaian | Butir menu; detail dari **Buka** | `N1` (N17), `N2` |
| `-16` Aturan SPK/Kontrak | Butir menu Pengaturan Pengadaan | `N1` (N20) |
| `-17` Persetujuan Paket & Kontrak | Butir menu Persetujuan & Laporan Pengadaan | `N1` (N19), `A1` |

Uji manual: `PASS`. Lewat Playwright di layar, dijalankan:

- butir menu baru dan 19 butir lain;
- saringan status terkunci beserta request-nya;
- tiga bentuk dialog Selesaikan dan dialog Putuskan, termasuk alasan wajib dan tombol nonaktif;
- pengajuan, penolakan, pengajuan ulang, dan persetujuan;
- pesan untuk empat status penutupan dan panel persetujuan per proses;
- hilangnya tombol aksi sesudah tertutup;
- Arsip Kontrak;
- tiga tingkat izin.

**Tidak dijalankan:**

- **Tarik pengajuan untuk status penutupan:** tombolnya tampil (`M3`), tetapi tidak diklik.
- **Sinkronkan persetujuan dan data basi 409 `PBJ-VAL-090`/`091`:** hanya review kode.
- **Tolakan server di dalam dialog** (422 `PBJ-VAL-176`/`177`, 409 `PBJ-VAL-160`/`168`): klien sudah menahan kasus yang sama
  sebelum request (F-5). Jalur galatnya hanya review kode; perilaku server teruji di `BE-PBJ-KP-011`.
- **Penghalang addendum berjalan di dialog:** hanya review kode.
- **Kontrak jasa** ("Tahap n" belum diterima): hanya review kode.
- **Minta revisi dari `-17`:** tidak diuji.
- **Saringan periode, jenis, tahun, pencarian, dan paginasi Penyelesaian:** komponen sama dengan varian daftar lain
  (`FE-PBJ-KP-002`/`004`), sehingga tidak diuji ulang.
- **Lebar layar selain 1600 px, dan test unit baru (opsional).**
- **Log backend:** backend 7184 dijalankan pengguna, sehingga lognya tidak terbaca agen.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-40`: masih ada yang belum diterima → pesan "belum lengkap diterima" | Terpenuhi | `M2` |
| (2) `AT-KP-41`: kontrak selesai tanpa tombol aksi | Terpenuhi | `M8` (11 tab), `F1`, `F2` |
| (3) `AT-KP-42` dan `UAT-KP-10`: pengecualian disetujui → selesai | Terpenuhi | `M7`, `A3`, `F2` |
| (4) `AT-KP-43`, `44` dan `UAT-KP-11`: pemutusan disetujui → Diputus dan termin "Tidak berlaku"; ditolak → kembali berjalan | Terpenuhi | `M3`, `M5`, `M6`, `A1`, `A2`, `F1` |
| (5) `AT-KP-63`: setiap layar `-01`..`-17` terjangkau dari butir menu atau layar induknya; tangkapan layar per butir menu | Terpenuhi | `N1` (20 tangkapan layar), `N2`, tabel keterjangkauan |
| Verifikasi: Playwright Manajer Pengadaan dan penyetuju; per butir menu | Terpenuhi | Bagian 6 |
| Verifikasi: matriks `Wfl` uji dicabut sesudahnya | Terpenuhi | `fekp008_revert.py`: matriks `PBJ-KTR-SELESAI`/`PBJ-KTR-PUTUS` sudah dipakai transaksi sehingga dinonaktifkan (`IsActive = false`); definisi kembali `Draft`/nonaktif; alasan tolak uji dihapus (200) |
| Build pengguna (`npm run build`) atas versi akhir | Terpenuhi | Bagian 6 |
| DoD: laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Pemegang `Complete`/`Terminate` juga perlu `Submit` untuk menarik pengajuan penutupan. Penyetuju perlu `ProcurementContract : Read` agar **Lihat** di `-17` tidak berakhir di Akses Ditolak. Admin perlu mencentangnya pada bundel izin `PBJ-DEC-139` |
| Temuan di luar cakupan | (a) Daftar kontrak tidak membawa tanda siap ditutup (F-1). (b) Kotak Masuk Terpadu tetap satu-satunya tempat Tolak (F-2) |
| Masalah yang diketahui | Butir "Tidak dijalankan" di bagian 6 |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE`. Berkas frontend lain di `git status --short` milik `FE-PBJ-KP-007` yang belum di-commit |
| Data uji | Fixture run `20261210161143` dibersihkan dengan `cleanup_fekp008.py` (dry run lalu apply), atas izin pembersihan data uji soft-delete 30 November 2026. Yang dihapus lunak: 3 kontrak beserta 4 termin, 4 tahap, 4 barang tahap, 3 barang, dan 3 unit; 4 pemeriksaan beserta 4 barang; 4 BAST; 1 NCR; 3 lampiran; 3 komitmen pagu; 3 penetapan; 1 pagu; 6 penawaran beserta 6 baris; 3 RFQ beserta 6 undangan; 3 paket beserta barang, sumber, dan checklist; 1 PR beserta 3 baris; 3 barang katalog; 2 vendor; 98 policy; 7 pegawai; 7 jabatan; 2 unit (kode `-DEL-`). 7 akun dinonaktifkan dan dikunci. Riwayat, instance `Wfl`, dan nomor terpakai dibiarkan sebagai jejak audit |
| Interupsi | Dua pemadatan konteks sesi; dilanjutkan dari keadaan terverifikasi, dan tidak ada berkas task yang terpotong |
| Status Git | Frontend `sukmagpV2` @`785a92340`: berkas task ini di bagian 3.2 (`??` `contract-closure-dialogs.jsx`, `contracts/completion/`); sisanya milik `FE-PBJ-KP-007`. Backend `sukmagp` @`774e9ec8`: laporan ini, roadmap frontend, `requirement-traceability.md`, dan laporan `FE-PBJ-KP-007`. Tidak ada stage, commit, atau push |
| Langkah berikutnya | Roadmap frontend `kontrak-pelaksanaan` revisi 1 tuntas. Berikutnya `verify-module-readiness` sub-modul `kontrak-pelaksanaan`, termasuk `UAT-KP-01`..`12` oleh pengguna nyata |
