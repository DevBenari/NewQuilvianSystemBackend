# Laporan Perubahan Frontend — `FE-PBJ-KP-006`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-006` |
| Judul | Ketidaksesuaian dicatat dan ditutup |
| Slice | Gelombang 5, blok 3 dan blok 5 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 3 dan 5, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-15` (Ketidaksesuaian: daftar dan detail), tab NCR `-03`; `AT-KP-25` (layar); NCR susulan (`PBJ-DEC-120`) |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Non Conformance (`filters/metadata`, daftar, detail, catat, `close`, `history`); `PBJ-KP-PERM` (`ProcurementNonConformance : Read, Create, Close`); `PBJ-KP-VAL` (`PBJ-VAL-090`, `160`, `179`) |
| Wewenang UI | `PBJ-FE-001` (label menu), `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server), `PBJ-FE-004` (hero daftar tanpa tombol, baris saringan satu baris); route, susunan kolom, dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-005` ✅, `BE-PBJ-KP-009` ✅ |
| Klasifikasi | `MEDIUM` — 1 layar daftar baru, 1 layar detail, 1 tab dan 2 dialog di `-03`, 2 hook baru, 1 service baru, 2 route, 1 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan FE-PBJ-KP-006", 10 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `8c20708f0` (branch `sukmagpV2`; perubahan `FE-PBJ-KP-004`, `005`, dan task ini belum di-commit) |
| Commit backend yang dijadikan rujukan | `96491759` (branch `sukmagp`; laporan dan roadmap `FE-PBJ-KP-004`/`005` belum di-commit) |
| Tanggal | 10 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(3) terbukti di layar (lihat bagian 6: seluruh pemeriksaan `PASS` sesudah uji ulang selektor); ESLint 13 berkas exit 0; grep anti-regresi bersih; `npm run build` pengguna `PASS` 10 Desember 2026 14.24.27 atas versi akhir (lebih baru dari seluruh berkas task, terakhir `contract-nonconformance-list-view.jsx` 14.13.09; route `handovers/nonconformances` dan `nonconformances/[slug]` ada di keluaran build) |

---

## 1. Keadaan yang ditemukan di awal

Backend NCR sudah lengkap (`BE-PBJ-KP-009` ✅). NCR awal dicatat bersama pemeriksaan (`FE-PBJ-KP-005`). NCR susulan dicatat
lewat `POST procurement-nonconformances`. Server menolak NCR susulan dari pemeriksaan yang tidak berstatus Tercatat (409
`PBJ-VAL-160`). NCR ditutup lewat `POST /{id}/close` dengan catatan tindak lanjut wajib (422 `PBJ-VAL-179` bila kosong) dan
`expectedRowVersion` (409 `PBJ-VAL-090` bila basi). Riwayat NCR (`NCR_OPEN`, `NCR_CLOSE`) tersedia di `GET /{id}/history`.

Frontend sesudah `FE-PBJ-KP-005` hanya menampilkan NCR sebagai daftar baca di tab Pemeriksaan & BAST `-03`. Belum ada butir menu
Ketidaksesuaian, detail NCR, aksi tutup, maupun aksi NCR susulan. Akibatnya NCR yang terbuka tidak dapat ditutup dari layar,
padahal pemeriksaan dengan NCR terbuka tidak dapat dibatalkan dan kontrak tidak dapat diselesaikan langsung.

---

## 2. Proses bisnis dari sisi pengguna

Contoh: SPK kursi roda `SPK-000027` berstatus Aktif. Pemeriksaan `PMR-000031` menerima 8 dari 10 kursi roda. Dua kursi roda
ditolak dengan `NCR-000013` (Kritis, Retur dan ganti, "Rangka bengkok 2 unit").

1. Pemeriksa IGD membuka **Serah Terima Hasil → Ketidaksesuaian**. Daftar menampilkan `NCR-000013` beserta pemeriksaan asal
   `PMR-000031`, kontrak `SPK-000027`, paket dan vendor, barang dan uraian, kuantitas 2, badge Kritis, Retur dan ganti, dan status
   Terbuka.
2. Pemeriksa menyaring Kritis dan Terbuka untuk melihat NCR yang menghambat penyelesaian kontrak.
3. Seminggu kemudian, petugas ruangan melaporkan rem salah satu kursi roda yang diterima tidak mengunci. Pemeriksa membuka Detail
   Kontrak, tab **NCR**, lalu menekan **Catat NCR Susulan**.
4. Dialog hanya menawarkan pemeriksaan yang masih berlaku (`PMR-000031`, `PMR-000033`). `PMR-000032` yang sudah dibatalkan tidak
   muncul. Sesudah `PMR-000031` dipilih, barang terisi Kursi roda (satu-satunya barang yang diperiksa). Pemeriksa memilih Minor,
   Perbaikan, kuantitas 1, dan uraian "Rem tidak mengunci 1 unit". Hasilnya `NCR-000014` Terbuka dan toast "NCR susulan
   dicatat".
5. Bila pemeriksaan yang dipilih dibatalkan orang lain sebelum disimpan, dialog tetap terbuka dengan pesan server "Tindakan ini
   tidak dapat dilakukan pada pemeriksaan berstatus Dibatalkan."
6. Untuk kontrak jasa, dialog tidak meminta barang. NCR dicatat terhadap tahap yang diperiksa.
7. Vendor mengganti 2 kursi roda. Pemeriksa menekan **Tutup** pada `NCR-000013`. Bila catatan kosong, isian **Catatan tindak
   lanjut** menampilkan "Tuliskan tindak lanjut yang sudah dilakukan." dan tidak ada request terkirim. Sesudah catatan diisi, NCR
   berstatus Ditutup dengan tanggal tutupnya.
8. Dari daftar, **Buka** membuka detail NCR: ringkasan, pemeriksaan dan kontrak asal, penutupan (tanggal, penutup, catatan), dan
   riwayat "NCR dicatat" lalu "NCR ditutup". **Tutup NCR** juga tersedia di hero detail. **Buka kontrak** kembali ke tab NCR.
9. Pengguna yang hanya memegang `ProcurementNonConformance : Read` dapat membaca daftar, tab, dan detail, tanpa tombol Catat dan
   Tutup. Pengguna tanpa izin itu tidak melihat butir menu Ketidaksesuaian, dan membuka route-nya langsung berakhir di layar Akses
   Ditolak.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Controllers/ProcurementNonConformancesController.cs`, `Services/ProcurementNonConformanceService.cs` (backend) | Route, izin, urutan pemeriksaan, bentuk request/response, kode galat, label |
| `Common/Constants/ProcurementDocumentHistoryActions.cs`, `Common/DTOs/DocumentHistoryDtos.cs` (backend) | Kode riwayat `NCR_OPEN`/`NCR_CLOSE`; respons riwayat tidak membawa label aksi |
| `task/report/backend/BE-PBJ-KP-009.md` | Aturan NCR susulan dan tutup |
| `03-frontend-architecture.md` (sub-modul) | Peta menu 9, layar `-15`, tab NCR `-03` |
| `contract-monitoring-list-shell.jsx`, `use-procurement-document-list.jsx`, `data-filter.jsx` | Kerangka daftar dan baris saringan (`FE-PBJ-KP-004`) |
| `contract-detail-view.jsx`, `contract-inspection-tab.jsx`, `use-contract-detail.jsx`, `contract-bast-detail-view.jsx` | Pola tab, dialog, aksi, dan detail anak (`FE-PBJ-KP-003`..`005`) |
| `confirm-modal.jsx`, `base-form-control.jsx`, `procurement-history-panel.jsx`, `toast-stack.jsx` | Perilaku dialog, isian dengan galat, panel riwayat, toast |
| `navbars.jsx` | Asal judul navbar (temuan di bagian 8) |

### 3.2 Berkas yang berubah

Daftar ini hanya memuat perubahan task ini. Perubahan `FE-PBJ-KP-004`/`005` yang belum di-commit pada berkas yang sama tidak dihitung.

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint `nonConformances`; route `nonConformances`; `NONCONFORMANCE_STATUS_LABELS`; label riwayat `NCR_OPEN` "NCR dicatat" dan `NCR_CLOSE` "NCR ditutup" |
| `src/lib/services/corporate/procurement/nonconformance-service.js` | Baru | `fetchNonConformanceFilterMetadata`, `fetchNonConformances`, `fetchNonConformance`, `createNonConformance`, `closeNonConformance`, `fetchNonConformanceHistory` |
| `src/lib/hooks/corporate/procurement/use-contract-nonconformance-list.jsx` | Baru | Controller daftar `-15` (saringan periode, tingkat, tindak lanjut, status) dan `useNonConformanceOptions` dari `filters/metadata` |
| `src/lib/hooks/corporate/procurement/use-contract-nonconformance-detail.jsx` | Baru | Muat NCR dan riwayatnya; `close(closingNote)`; riwayat dimuat ulang sesudah tutup; data basi memuat ulang detail |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Diubah | `nonConformanceActionable`, `loadNonConformance`, `createNonConformanceRecord`, `closeNonConformanceRecord` |
| `src/components/view/corporate/procurement/contract/contract-nonconformance-tab.jsx` | Baru | Tab NCR `-03`, dialog Catat NCR susulan, dialog Tutup NCR, badge tingkat dan status |
| `src/components/view/corporate/procurement/contract/contract-nonconformance-list-view.jsx` | Baru | `-15` daftar NCR dengan tiga saringan |
| `src/components/view/corporate/procurement/contract/contract-nonconformance-detail-view.jsx` | Baru | `-15` detail NCR dengan Tutup NCR di hero |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Diubah | Tab NCR, izin `ProcurementNonConformance : Create, Close`, kedua dialog NCR |
| `src/components/view/corporate/procurement/contract/contract-inspection-tab.jsx` | Diubah | Keterangan bagian NCR Terkait menunjuk tab NCR untuk aksi |
| `src/app/corporate/procurement/handovers/nonconformances/page.jsx` | Baru | Route `-15` daftar (judul metadata "Ketidaksesuaian") |
| `src/app/corporate/procurement/handovers/nonconformances/[slug]/page.jsx` | Baru | Route `-15` detail; memeriksa GUID (`notFound` bila bukan) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir Ketidaksesuaian sesudah BAST di grup Serah Terima Hasil, dijaga `ProcurementNonConformance : Read` |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Route, endpoint, label
  status, dan nada badge berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Style memakai `procurement.module.css` dan
  `base-data-components.module.css` yang sudah ada. Tidak ada berkas CSS yang berubah.
- Aksi memakai `useProcurementAction` (cegah klik ganda, toast). Galat 409 `PBJ-VAL-090` saat menutup memuat ulang data. Galat
  lain tetap tampil di dalam dialog; 422 `PBJ-VAL-179` tampil di isian catatan.
- Tidak ada perubahan pada base component maupun kerangka daftar monitoring.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: daftar monitoring `FE-PBJ-KP-004`/`005` untuk `-15`; detail BAST `FE-PBJ-KP-005` untuk detail NCR; tab
Pemeriksaan & BAST dan dialog Batalkan `FE-PBJ-KP-005` untuk tab NCR dan dialog.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul daftar | `Hero` | daftar monitoring | `REUSE` | Tanpa tombol (`PBJ-FE-004`) |
| Baris saringan | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl` + atur ulang | `MonitoringListPage` | `REUSE` | Tiga `FilterSelect` (tingkat, tindak lanjut, status) |
| Tabel berhalaman | `DataTable` + `Pagination` | `MonitoringListPage` | `REUSE` | — |
| Sel Paket · Vendor | `PackageCell` | `FE-PBJ-KP-004` | `REUSE` | — |
| Badge tingkat dan status NCR | `StatusBadge` + `NONCONFORMANCE_*_TONE` | konstanta `FE-PBJ-KP-005` | `REUSE` | Label dari server |
| Tombol Buka baris | `BaseButton` `secondary` | daftar monitoring | `REUSE` | — |
| Galat muat dan Coba lagi | `InformationAlert` + `BaseButton` | daftar monitoring, detail BAST | `REUSE` | — |
| Akses ditolak | `AccessDeniedGate` | daftar monitoring | `REUSE` | — |
| Peringatan NCR terbuka pada kontrak tidak berjalan | `InformationAlert` `warning` | Detail Kontrak | `REUSE` | — |
| Ringkasan detail | `SummaryList` | `contract-detail-tabs.jsx` | `REUSE` | — |
| Riwayat NCR | `ProcurementHistoryPanel` | Detail Kontrak tab Riwayat | `REUSE` | Label `NCR_OPEN`/`NCR_CLOSE` ditambahkan di konstanta |
| Toast aksi | `ToastStack` lewat `useProcurementAction` | Detail Kontrak | `REUSE` | — |
| Butir menu | `menu-items.jsx` | grup Serah Terima Hasil | `REUSE` | Data menu saja |
| Sel daftar NCR (NCR, Pemeriksaan · Kontrak, Barang · Uraian, Tingkat · Tindak Lanjut, Status) | `codeBadge` + teks + `StatusBadge` | sel daftar `FE-PBJ-KP-005` | `COMPOSE` | Opsi 1 |
| Tab NCR `-03` | Kartu `section` + tabel `data-flat-table` | tab Pemeriksaan & BAST | `COMPOSE` | Opsi 2 |
| Detail NCR `-15` | `Hero` + badge + `SummaryList` + panel riwayat | detail BAST | `COMPOSE` | Opsi 3 |
| Dialog Tutup NCR | `ConfirmModal` + `BaseTextAreaField` dengan `error` | dialog Batalkan pemeriksaan | `COMPOSE` | Opsi 4 |
| Dialog Catat NCR susulan | `ConfirmModal` `size="lg"` + `BaseSelectField`, `BaseInputField`, `BaseTextAreaField` | dialog Batalkan pemeriksaan, form kontrak | `COMPOSE` | Opsi 5 |

Pilihan untuk elemen yang bukan `REUSE`:

1. **Sel daftar NCR.**
   1. `COMPOSE` sembilan kolom: kontrak di sel Pemeriksaan · Kontrak, tingkat dan tindak lanjut dalam satu sel **(rekomendasi)** —
      seluruh kolom termasuk Status dan Aksi terlihat pada 1600 px tanpa geser (`L1`).
   2. Satu kolom per field (11 kolom) — versi pertama; pada 1600 px kolom Status dan Aksi terdorong ke luar layar
      (`FEKP006-N1-daftar.png`), sehingga dibuang.
2. **Tab NCR `-03`.**
   1. `COMPOSE` kartu dengan tabel baca seperti tab Pemeriksaan & BAST **(rekomendasi)** — NCR per kontrak sudah termuat di detail
      kontrak, tanpa request tambahan.
   2. `DataTable` berhalaman — butuh request baru untuk daftar yang pendek.
3. **Detail NCR.**
   1. `COMPOSE` hero, badge, `SummaryList`, dan panel riwayat seperti detail BAST **(rekomendasi)** — dapat ditautkan dari daftar
      dan tab `-03`.
   2. Modal di daftar — tidak dapat ditautkan dan tidak menampung riwayat.
4. **Dialog Tutup NCR.**
   1. `COMPOSE` `ConfirmModal` dengan `BaseTextAreaField` yang membawa galat isian **(rekomendasi)** — `AT-KP-25` meminta galat di
      isian.
   2. `ConfirmModal` `requireReason` — hanya menonaktifkan tombol tanpa pesan, sehingga tidak memenuhi `AT-KP-25`.
   3. `EXTEND` `ConfirmModal` dengan prop pesan galat alasan — mengubah base component bersama untuk satu layar.
5. **Dialog Catat NCR susulan.**
   1. `COMPOSE` `ConfirmModal` besar dengan isian base **(rekomendasi)** — satu simpan untuk enam isian, konteks kontrak tetap
      terlihat di belakang dialog.
   2. Halaman form terpisah — berat untuk enam isian dan memutus konteks tab `-03`.

Tidak ada status `NEW`, `EXTEND`, atau `WRAP`, sehingga tidak ada keputusan yang menunggu pengguna.

```text
UI GATE: 18 elemen — REUSE 13, EXTEND 0, COMPOSE 5, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks memuat di tabel `-15`; detail menampilkan "Memuat NCR..."; dialog Tutup dari tab menampilkan "Memuat NCR..." dan tombol Tutup NCR nonaktif sampai detail tiba; isian Barang ber-`loading` saat detail pemeriksaan dimuat |
| Kosong | Daftar: "Belum ada NCR pada saringan ini…"; tab `-03`: "Tidak ada ketidaksesuaian."; pemilih pemeriksaan: "Belum ada pemeriksaan yang berlaku." |
| Gagal muat | `InformationAlert` dengan pesan server dan **Coba lagi**; detail yang tidak ditemukan: "NCR tidak ditemukan atau di luar cakupan Anda." dengan **Kembali ke daftar** |
| Tanpa hak akses | Butir menu tersembunyi tanpa `ProcurementNonConformance : Read`; route `-15` → `AccessDeniedGate`. Catat NCR Susulan hanya bagi pemegang `Create`, Tutup bagi pemegang `Close`; server tetap menjaga (`PBJ-FE-003`) |
| Tanpa pemeriksaan berlaku | Tombol Catat NCR Susulan nonaktif dengan keterangan "NCR susulan hanya dapat dicatat dari pemeriksaan yang masih berlaku. Belum ada pemeriksaan yang berlaku." |
| Kontrak tidak berjalan | Aksi Catat dan Tutup hanya untuk kontrak Aktif atau yang sedang menunggu persetujuan penyelesaian/pemutusan. NCR terbuka pada kontrak lain diberi peringatan di detail |
| Validasi isian | Catat: pemeriksaan, tingkat, tindak lanjut, dan uraian wajib; kuantitas bila diisi harus lebih dari 0. Tutup: catatan kosong → "Tuliskan tindak lanjut yang sudah dilakukan." di isian. Tidak ada request selama ada galat |
| Tolakan server | Catat: pesan server di dialog (mis. 409 `PBJ-VAL-160`). Tutup: 422 `PBJ-VAL-179` di isian; galat lain di dialog |
| Data basi | 409 `PBJ-VAL-090` saat menutup → dialog ditutup dan data dimuat ulang |
| Pengiriman ganda | `useProcurementAction` mengabaikan klik kedua; dialog tidak dapat ditutup saat menyimpan |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat daftar.

#### Corporate / Procurement Management / Procurement Non Conformance

Base `api/v1/corporate/procurement-management/procurement-nonconformances`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi tingkat, tindak lanjut, status (saringan dan dialog) | `ProcurementNonConformance : Read` |
| `GET` | `/` | `-15`; saringan `search`, `severity`, `followUpType`, `status`, periode, halaman | `… : Read` |
| `GET` | `/{id}` | Detail `-15`; `rowVersion` saat dialog Tutup dibuka dari tab `-03` | `… : Read` |
| `GET` | `/{id}/history` | Panel riwayat detail | `… : Read` |
| `POST` | `/` | NCR susulan (`inspectionId`, `contractItemId` atau `null`, `severity`, `followUpType`, `quantity` atau `null`, `description`) | `… : Create` |
| `POST` | `/{id}/close` | Tutup NCR (`closingNote`, `expectedRowVersion`) | `… : Close` |

#### Corporate / Procurement Management / Procurement Inspection dan Procurement Contract

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `procurement-inspections/{id}` | Barang yang diperiksa pada pemeriksaan asal (dialog Catat, pemeriksaan barang) | `ProcurementInspection : Read` |
| `GET` | `procurement-contracts/{id}` | Tab NCR `-03` (`nonConformances`, `inspections`) | `ProcurementContract : Read` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Dialog Tutup menahan catatan kosong di klien dengan pesan yang sama dengan server `PBJ-VAL-179`; 422 dari server juga ditampilkan di isian | `AT-KP-25` meminta galat di isian. `requireReason` bawaan `ConfirmModal` tidak menampilkan pesan |
| F-2 | NCR susulan hanya dicatat dari tab NCR `-03`, tidak dari daftar `-15` | Pemilihan pemeriksaan butuh konteks kontrak; hero `-15` tanpa tombol (`PBJ-FE-004`) |
| F-3 | Pilihan barang dibaca dari `GET procurement-inspections/{id}` (`items`), terpilih otomatis bila hanya satu barang; pemeriksaan jasa tanpa isian barang (`contractItemId: null`) | Baris pemeriksaan di detail kontrak tidak memuat barang |
| F-4 | Tab NCR terpisah; bagian NCR Terkait di tab Pemeriksaan & BAST tetap ada sebagai daftar baca | Arsitektur frontend §4.1 memuat keduanya. Keterangan bagian itu kini menunjuk tab NCR untuk aksi |
| F-5 | Aksi Catat dan Tutup hanya tampil untuk kontrak `ACTIVE`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL` | Server menolak status akhir dengan `PBJ-VAL-160`; kontrak draf belum punya pemeriksaan |
| F-6 | Dialog Tutup dari tab membaca `GET /{id}` saat dibuka | Ringkasan NCR di detail kontrak tidak membawa `rowVersion` |
| F-7 | Label riwayat `NCR_OPEN` dan `NCR_CLOSE` ditambahkan di `HISTORY_ACTION_LABELS` | Respons riwayat hanya membawa `actionCode` |
| F-8 | Daftar `-15` memakai 9 kolom: kontrak digabung ke sel Pemeriksaan · Kontrak, tingkat dan tindak lanjut satu sel | Versi 11 kolom mendorong Status dan Aksi ke luar layar pada 1600 px. `DEV_DISCRETION` `PBJ-FE-002` |
| F-9 | Riwayat per pemeriksaan (F-6 `FE-PBJ-KP-005`) tetap belum ditampilkan | Kartu task ini tidak memuat layar detail pemeriksaan. Tetap terbuka sebagai catatan |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna (sesudah `npm run build` pengguna 14.06.16) dan
backend `https://localhost:7184`. Backend dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026
11.44). Database `QuilvianNewDevSukma`, lebar 1600 px, hari uji 10 Desember 2026 (WIB). Semua aktor non-SuperAdmin, dibuat lewat
API (`fekp006_fx.py`, run `20261210105454`):

| Aktor | Unit | Izin |
| --- | --- | --- |
| `insp` (pemeriksa) | IGD | `ProcurementContract : Read`; `ProcurementInspection : Read, Create, Cancel`; `ProcurementNonConformance : Read, Create, Close` |
| `ro` (pembaca) | IGD | `ProcurementContract : Read`; `ProcurementInspection : Read`; `ProcurementNonConformance : Read` |
| `proc` (Tim Pengadaan) | Pengadaan | Izin kontrak dan pemeriksaan; **tanpa** `ProcurementNonConformance` |
| `appr`, `reqI`, `ver` (pendukung fixture) | — | Penyetuju Wfl uji, peminta, dan verifikator PR |

Data uji, keduanya `ACTIVE` lewat Wfl `PBJ-KTR` dengan matriks uji `SpecificUser` (dipasang lalu dicabut di akhir fixture):

| Kontrak | Isi | Pemeriksaan (dicatat `insp` lewat API) |
| --- | --- | --- |
| `SPK-000027` (barang, `PKT-000078`, `PO-FKP006-A-…`, Rp 28.975.000, 10 November 2026 – 29 Januari 2027) | Kursi roda 10, tongkat 5; unit IGD | `PMR-000031` kursi 10/8/2 + `BAST-000030` + `NCR-000013` (Kritis, Retur dan ganti, 2); `PMR-000032` tongkat 2/2/0 (dibatalkan); `PMR-000033` tongkat 3/3/0 + `BAST-000032` |
| `SPK-000028` (jasa, `PKT-000079`, `PO-FKP006-J-…`, Rp 11.400.000, 10 November 2026 – 19 Januari 2027) | Jasa kalibrasi alat; unit IGD | `PMR-000034` tahap 1 Diterima + `BAST-000033` |

Skrip dan hasil ada di scratchpad sesi: `fekp006_common.py`, `fekp006_fx.py`, `fekp006_api.py`, `fekp006_pw.cjs`,
`cleanup_fekp006.py`, `fekp006.pw.results.run1.json`, `fekp006.pw.results.recheck.json`, `fekp006.pw.results.layout.json`,
`fekp006_cleanup.log`, `be_fekp006.log`. Tangkapan layar: `shots/FEKP006-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --max-warnings 0` 13 berkas task (5 diubah, 8 baru) | exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi pada berkas baru: hex, `rgb(`/`rgba(`, `style={{`, `font-size`/`fontSize`, `alert(`, `window.confirm`, `console.log`/`warn` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `<table` | 1 temuan (tab NCR), membawa `data-flat-table="true"` | `PASS` | Keluaran perintah |
| Berkas CSS berubah | 0 | `PASS` | `git status --short` |
| `npm run build` (pengguna, 10 Desember 2026) | Build pertama 14.06.16 berhasil, tetapi mendahului F-8 (`contract-nonconformance-list-view.jsx` 14.13.09). Build kedua 14.24.27 berhasil atas versi akhir: 0 berkas `src` lebih baru; route `handovers/nonconformances` dan `nonconformances/[slug]` ada di `.next/server/app/corporate/procurement/`; header kolom "Tingkat · Tindak Lanjut" ada di chunk build | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/BUILD_ID`, `find src -newer`, `.next/static/chunks` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `N1` Menu Ketidaksesuaian ada dan aktif; `-15` 200; NCR awal tampil Kritis, Retur dan ganti, Terbuka, `PMR-000031` | Sesuai | `PASS` | `FEKP006-N1-daftar.png` |
| `N2` Saringan: Kritis → `severity=CRITICAL`; + Terbuka → `status=OPEN`; + Perbaikan → `followUpType=REPAIR` (gabungan, 0 baris dengan pesan kosong); atur ulang → tanpa saringan | Sesuai | `PASS` | `FEKP006-N2-saringan.png` |
| `N3` Tab NCR (`?tab=ncr`): `NCR-000013` dengan Tutup dan Buka; Catat NCR Susulan aktif | Sesuai | `PASS` | `FEKP006-N3-tab-ncr.png` |
| `N4a`/`R1` Dialog "Catat NCR susulan": Simpan kosong → tanpa `POST`; galat di isian pemeriksaan, tingkat, tindak lanjut, uraian | Sesuai | `PASS` (`R1`) | `FEKP006-R-catatan-kosong.png` |
| `N4b` Kriteria (2): pilihan pemeriksaan `PMR-000031` dan `PMR-000033`, tanpa `PMR-000032` (dibatalkan); barang terisi Kursi roda dari detail pemeriksaan | Sesuai | `PASS` | Respons jaringan |
| `N4c`/`R2` NCR susulan barang: `POST` 201 (`inspectionId` A, `contractItemId` kursi, `MINOR`/`REPAIR`, 1) → `NCR-000014` Terbuka di tab; toast "NCR susulan dicatat — Dari pemeriksaan PMR-000031." | Sesuai | `PASS` (`R2` untuk toast, `NCR-000016`) | `FEKP006-N4-susulan-barang.png` |
| `N5` Kriteria (2) balapan: `PMR-000033` dipilih, lalu dibatalkan lewat API → `POST` 409 `PBJ-VAL-160` "Tindakan ini tidak dapat dilakukan pada pemeriksaan berstatus Dibatalkan." di dialog yang tetap terbuka; sesudah muat ulang `PMR-000033` tidak ditawarkan | Sesuai | `PASS` | `FEKP006-N5-balapan.png` |
| `N6` NCR susulan jasa dari `PMR-000034`: tanpa isian Barang; `POST` 201 dengan `contractItemId` dan `quantity` `null` → `NCR-000015` | Sesuai | `PASS` | `FEKP006-N6-susulan-jasa.png` |
| `N7a` `AT-KP-25` server: tutup dengan catatan kosong → 422 `PBJ-VAL-179` "Tuliskan tindak lanjut yang sudah dilakukan." | Sesuai | `PASS` | Keluaran `fekp006_api.py` |
| `N7b`/`R1` Kriteria (1) `AT-KP-25` layar: dialog "Tutup NCR-…?"; Tutup NCR tanpa catatan → tanpa `POST`, galat di isian Catatan tindak lanjut | Sesuai | `PASS` (`R1`) | `FEKP006-N7-catatan-kosong.png`, `FEKP006-R-catatan-kosong.png` |
| `N7c`/`R2` Kriteria (1): dengan catatan → `POST close` 200 (catatan + `expectedRowVersion`), status `CLOSED`; baris "Ditutup · Ditutup 10 Des 2026" tanpa tombol Tutup; toast "NCR-… ditutup" | Sesuai | `PASS` (`R2` untuk toast) | `FEKP006-N7-ditutup.png`, `FEKP006-R-ditutup-toast.png` |
| `N8`/`R3` Detail dari Buka di `-15`: hero `NCR-000014`; ringkasan dan pemeriksaan/kontrak asal; Tutup NCR dari hero → 200; Penutupan memuat catatan; badge Ditutup; riwayat "NCR dicatat" → "NCR ditutup"; tombol Tutup NCR hilang | Sesuai | `PASS` (`R3` untuk judul hero) | `FEKP006-N8-detail-terbuka.png`, `FEKP006-N8-detail-ditutup.png` |
| `N8b` Buka kontrak dari detail → `-03` tab NCR | Sesuai | `PASS` | Respons jaringan |
| `N9` `ro`: menu dan `-15` terbaca; tab NCR tanpa Catat dan Tutup; detail `NCR-000015` tanpa Tutup NCR | Sesuai | `PASS` | `FEKP006-N9-baca-saja.png` |
| `N10` `proc` tanpa izin NCR: butir menu tidak tampil; tab NCR tanpa aksi; route `-15` → 403 dan "Ups! Akses Ditolak" | Sesuai | `PASS` | `FEKP006-N10-tanpa-izin.png` |
| `L1` Kriteria (3) sesudah F-8: `-15` pada 1600 px, 9 kolom, Aksi berakhir di x=1569 (< 1600); baris saringan satu baris (9 kontrol, `top` sama 354) | Sesuai | `PASS` (dev server; versi ini masuk build 14.24.27) | `FEKP006-L-daftar.png` |
| Dialog bawaan browser selama skenario pemeriksa | 0 | `PASS` | `N-dlg`, `R-dlg` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]`/`fail:`/`crit:` dari 1.336 baris | `PASS` | `be_fekp006.log` |

Jalan pertama (`node fekp006_pw.cjs all`): 10/16 `PASS`. Enam `FAIL` berasal dari selektor skrip, bukan perilaku layar:

- judul dialog dicari lewat `.modal-title`, padahal `ConfirmModal` memakai `.region-confirm-title` (`N4a`, `N7b`);
- toast dibaca 2,5 detik sesudah `POST` dengan selektor yang salah (`N4c`, `N7c`);
- judul dibaca dari `h1` navbar, bukan judul Hero (`N8`, `N9`).

Bukti jalan pertama tetap memperlihatkan perilaku yang benar: galat isian, tanpa `POST`, status, dan baris Ditutup. Selektor
diperbaiki, lalu `node fekp006_pw.cjs recheck` dijalankan dengan NCR susulan baru `NCR-000016`: 5/5 `PASS` (`R1`, `R2`, `R3`,
`R-dlg`, `N9`). Sesudah F-8, `node fekp006_pw.cjs layout` 1/1 `PASS`.

Uji manual: `PASS` — butir menu, saringan tunggal dan gabungan, atur ulang, paginasi satu halaman, tab NCR, kedua dialog (kosong,
berhasil, tolakan server), detail, tutup dari hero, navigasi Buka dan Buka kontrak, serta tiga tingkat izin dijalankan di layar
lewat Playwright. Rupa dibandingkan dengan daftar dan detail `FE-PBJ-KP-005` dari tangkapan layar.

**Tidak dijalankan:**

- Data basi (409 `PBJ-VAL-090`) saat menutup: hanya review kode; jalurnya memuat ulang data seperti dialog Batalkan
  `FE-PBJ-KP-005`.
- Kontrak berstatus akhir (Selesai/Diputus) dengan NCR terbuka: aksi `complete`/`terminate` milik `FE-PBJ-KP-008`, sehingga
  peringatan di detail hanya review kode.
- Saringan periode dan pencarian di `-15`: komponen sama dengan daftar `FE-PBJ-KP-004`; tidak diuji ulang.
- Lebar layar selain 1600 px. Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-25`: tutup tanpa catatan → galat di isian; dengan catatan → "Ditutup" | Terpenuhi | `N7a`, `N7b`/`R1`, `N7c`/`R2`, `N8` |
| (2) NCR susulan hanya dapat dibuat dari pemeriksaan berlaku | Terpenuhi | `N4b`, `N5`, `N6` |
| (3) Baris filter satu baris di `-15` | Terpenuhi | `N1`, `L1` |
| Verifikasi roadmap: Playwright pemeriksa | Terpenuhi | Bagian 6: `insp`, ditambah `ro` dan `proc` |
| Build pengguna (`npm run build`) atas versi akhir | Terpenuhi | Bagian 6: build 14.24.27 atas versi akhir |
| DoD: kriteria + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Pemegang `ProcurementNonConformance : Create` tanpa `ProcurementInspection : Read` tidak dapat memuat barang pemeriksaan di dialog Catat; galatnya tampil di dialog. Untuk pemeriksa, kedua izin dicentang bersama |
| Temuan di luar cakupan | (a) Judul navbar diturunkan dari segmen URL lewat `ROUTE_TITLE_MAP` di `navbars.jsx`, yang belum memuat route Pengadaan: `-15` tampil "Nonconformances" dan detail tampil potongan GUID ("53770b5f C88a 42e6 Ba14"). Hal yang sama berlaku untuk layar Pengadaan lain. Judul Hero di dalam halaman benar. (b) `HISTORY_ACTION_LABELS` belum memuat kode riwayat kontrak `RESCHEDULE`, `PROGRESS`, `ISSUE`, `INSPECT`, `COMPLETE`, `TERMINATE`, `ACTIVATE`, `DEACTIVATE`, sehingga tab Riwayat kontrak menampilkan kode mentah untuk aksi itu (review kode). Keduanya tidak diubah karena di luar kartu task ini |
| Masalah yang diketahui | Riwayat per pemeriksaan belum tampil (F-9). Admin perlu mencentang `ProcurementNonConformance : Read, Create, Close` untuk pemeriksa di Akses Role; tanpa `Read` butir Ketidaksesuaian tidak tampil dan server menjawab 403 |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — seluruh entri `git status --short` frontend milik `FE-PBJ-KP-004`, `005`, atau task ini |
| Data uji | Fixture run `20261210105454` dibersihkan dengan `cleanup_fekp006.py` (dry run lalu apply) atas izin pembersihan data uji soft-delete 30 November 2026: 4 NCR, 4 pemeriksaan beserta 3 barang pemeriksaan, 4 BAST; 2 kontrak beserta 4 tahap, 2 barang tahap, 3 barang, 2 unit, 3 termin; 3 lampiran; 2 paket beserta penetapan, komitmen, RFQ, undangan, penawaran, checklist, dan sumber barang; 1 pagu; PR beserta 3 baris; 3 barang katalog; 2 supplier beserta profil dan kategori; 78 policy; 6 pegawai dan jabatan; 3 unit diberi akhiran `-DEL-<run>`; 6 akun dinonaktifkan dan dikunci. Dry run ulang: 0 baris hidup tersisa pada seluruh tabel hapus lunak (sisa hitungan pagu, lepas paket, dan akun berasal dari query update idempoten). Matriks Wfl uji sudah dikembalikan di akhir fixture. Riwayat dokumen, instance Wfl, dan nomor `SPK-000027`/`000028`, `PMR-000031`..`034`, `BAST-000030`..`033`, `NCR-000013`..`016` dibiarkan sebagai jejak audit. Backend yang dijalankan agen sudah dihentikan |
| Interupsi | Satu pemadatan konteks sesi sesudah kode dan fixture selesai, lalu satu jeda yang dilanjutkan pengguna ("lanjutkan proses yang terhenti") saat skrip uji ditulis; dilanjutkan dari keadaan terverifikasi, tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend), bagian task ini: `M` `procurement-constants.jsx`, `use-contract-detail.jsx`, `contract-detail-view.jsx`, `menu-items.jsx`; `??` `nonconformance-service.js`, `use-contract-nonconformance-list.jsx`, `use-contract-nonconformance-detail.jsx`, `contract-nonconformance-tab.jsx`, `contract-nonconformance-list-view.jsx`, `contract-nonconformance-detail-view.jsx`; `handovers/` (memuat `nonconformances/`) dan `contract-inspection-tab.jsx` masih `??` dari `FE-PBJ-KP-005`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-007` dapat dimulai (prasyarat `FE-PBJ-KP-003` ✅ dan `BE-PBJ-KP-010` ✅). `FE-PBJ-KP-008` tinggal menunggu `FE-PBJ-KP-007` |
