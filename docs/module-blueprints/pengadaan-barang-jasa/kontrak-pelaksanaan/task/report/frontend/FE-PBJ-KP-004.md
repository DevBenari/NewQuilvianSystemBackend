# Laporan Perubahan Frontend — `FE-PBJ-KP-004`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-004` |
| Judul | Monitoring dan termin |
| Slice | Gelombang 4, blok 2 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 2 dan 5, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-01` (Monitoring Pesanan), `-04` (Termin Pembayaran), `-08` (Jadwal Kirim, Progres Jasa, Keterlambatan), `-09` (Perubahan Jadwal), `-10` (Kendala), tab Jadwal dan Kendala `-03`; `AT-KP-10`, `11`, `13`; `UAT-KP-04`, `05`; `PBJ-DEC-136` (jatuh tempo ≤ 3 hari, geser jadwal, progres, kendala), `PBJ-DEC-139` (izin `Monitor`) |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract (`stages`, `schedule-changes`, `issues`, `terms`, `{id}/stages/{stageId}/reschedule`, `{id}/stages/{stageId}/progress`, `POST`/`PUT` `{id}/issues`, `filters/metadata`), `PBJ-KP-PERM`, `PBJ-KP-VAL` (`PBJ-VAL-090`, `160`, `164`, `167`, `177`) |
| Wewenang UI | `PBJ-FE-001` (label menu), `PBJ-FE-003` (nilai tertutup tampil "—"; tombol tersembunyi bukan pengganti cek server), `PBJ-FE-004` (hero tanpa tombol, baris saringan satu baris); route, susunan kolom, dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-007` ✅ |
| Klasifikasi | `MEDIUM` — 5 layar daftar baru (satu dipakai tiga butir menu), 1 varian daftar kontrak, 2 tab dan 4 dialog baru di `-03`, 1 hook baru, 8 fungsi service, 7 route, 7 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 10 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `8c20708f0` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `96491759` (branch `sukmagp`, bersih) |
| Tanggal | 10 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(5) terbukti di layar (20 pemeriksaan Playwright `PASS`, lihat bagian 6); ESLint exit 0; grep anti-regresi bersih; `npm run build` pengguna `PASS` 10 Desember 2026 09.49.53 atas versi akhir (lebih baru dari seluruh berkas task, terakhir `contract-detail-tabs.jsx` 09.41.26; tujuh route baru dan `contracts/[slug]` ada di keluaran build). Build pertama 09.35.23 juga `PASS`, sebelum perbaikan warna badge (F-6) |

---

## 1. Keadaan yang ditemukan di awal

Backend monitoring sudah lengkap (`BE-PBJ-KP-007` ✅). Empat daftar lintas kontrak berjalan tersedia: `GET stages`,
`GET schedule-changes`, `GET issues`, dan `GET terms`. Empat aksi `Monitor` juga tersedia: geser jadwal, catat progres, catat
kendala, dan ubah/selesaikan kendala. Status kirim, keterlambatan (`isLate`, `lateDays`), dan jatuh tempo (`isDueSoon`,
`daysUntilDue`) dihitung server saat dibaca dengan tanggal WIB. Respons detail kontrak sudah memuat `issues[]` dan tanda tahap.

Frontend sesudah `FE-PBJ-KP-003` punya Detail Kontrak `-03` dengan tab Jadwal dan Termin baca saja. Menu 8 "Monitoring
Pelaksanaan" belum ada, butir Termin Pembayaran di menu 7 belum ada, dan tab Kendala belum ada. Akibatnya petugas tidak punya
satu tempat untuk melihat tahap yang terlambat atau jatuh tempo, dan tidak dapat menggeser jadwal atau mencatat kendala dari
layar.

---

## 2. Proses bisnis dari sisi pengguna

Contoh: SPK kursi roda berjalan sejak 10 November 2026 sampai 29 Januari 2027 dengan tiga tahap kirim. Tahap 1 dijanjikan
7 Desember 2026, tahap 2 dijanjikan 12 Desember 2026, dan tahap 3 dijanjikan 9 Januari 2027. Hari ini 10 Desember 2026.

1. Petugas Pengadaan membuka **Monitoring Pelaksanaan → Keterlambatan**. Tahap 1 tampil dengan tanda merah "Terlambat 3 hari".
2. Di **Jadwal Kirim**, tahap 2 bertanda kuning "Jatuh tempo 2 hari lagi". Tahap 3 tidak bertanda.
3. Petugas menekan **Buka**, lalu Detail Kontrak terbuka langsung di tab Jadwal.
4. Vendor mengabarkan gudangnya terdampak banjir. Petugas menekan **Geser jadwal** pada tahap 3, memilih 19 Januari 2027, dan
   menulis alasan. Jadwal tersimpan, dan jejaknya muncul di **Perubahan Jadwal** sebagai "09 Jan 2027 → 19 Jan 2027, mundur
   10 hari, Manual".
5. Bila petugas memilih tanggal sesudah 29 Januari 2027, dialog tetap terbuka dengan pesan server "Tanggal baru melewati akhir
   kontrak 29 Januari 2027. Ajukan addendum waktu."
6. Petugas mencatat kendala di tab **Kendala** ("Vendor menunda pengiriman"), lalu menyelesaikannya dengan tindak lanjut. Status
   kontrak tetap Aktif. Kendala juga terbaca di daftar **Kendala** menu 8.
7. Untuk kontrak jasa, petugas menekan **Catat progres** dan mengisi 60%. Progres terbaru tampil di Detail dan di **Progres Jasa**.
8. Di **Pesanan & Kontrak → Termin Pembayaran**, setiap termin menampilkan syarat dan statusnya. Kolom Status Bayar selalu
   "Belum tersedia", karena pembayaran dicatat Keuangan dan belum terhubung ke Pengadaan.

Pengguna unit peminta yang hanya memegang `ProcurementContract : Read` melihat daftar dan tanda yang sama untuk unitnya. Nilai
termin dan nilai tahap tampil "—", dan tombol Geser jadwal, Catat progres, + Kendala, serta Selesaikan tidak tampil.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Controllers/ProcurementContractsController.cs`, `DTOs/ContractDtos.cs`, `Services/ProcurementContractMonitoringService.cs` (backend) | Bentuk query, item, dan galat empat daftar dan empat aksi |
| `task/report/backend/BE-PBJ-KP-007.md` | Pesan galat, cakupan daftar, dan cara uji keterlambatan tanpa SQL |
| `03-frontend-architecture.md` (sub-modul) | Peta menu 7 dan 8, layar `-01`, `-04`, `-08`, `-09`, `-10`, tab `-03` |
| `use-procurement-document-list.jsx`, `procurement-list-filter.jsx`, `data-filter.jsx`, `data-table.jsx` | Pola daftar berhalaman dan baris saringan |
| `confirm-modal.jsx`, `base-form-control.jsx`, `filter-date-picker.jsx`, `asset-condition-action-modals.jsx` | Pola dialog berisian dan isian tanggal |
| `status-badge.jsx`, `status-badge.css` | Nada badge yang tersedia (`neutral`, `warning`, `danger`) |
| `left-sidebar-items-virtualized.jsx` | Penanda menu aktif untuk route bersarang `stages`, `stages/services`, `stages/late` |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | 7 route baru; `CONTRACT_RUNNING_STATUSES`; nada status kendala dan sumber perubahan jadwal; nada "Belum" dan "Direncanakan" menjadi `neutral` (F-6) |
| `src/lib/services/corporate/procurement/contract-service.js` | Diubah | `fetchContractStages`, `fetchScheduleChanges`, `fetchContractIssues`, `fetchContractTerms`, `rescheduleContractStage`, `updateContractStageProgress`, `createContractIssue`, `updateContractIssue` |
| `src/lib/hooks/corporate/procurement/use-contract-monitoring-list.jsx` | Baru | Controller empat daftar; saringan "tanda" (terlambat/jatuh tempo); tiga varian `-08`; opsi saringan dari `filters/metadata` |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Diubah | `monitorable` (kontrak `ACTIVE`), `reschedule`, `recordProgress`, `createIssue`, `resolveIssue`, muat ulang senyap |
| `src/lib/hooks/corporate/procurement/use-contract-list.jsx` | Diubah | Varian `MONITORING` (status berjalan) |
| `src/components/view/corporate/procurement/contract/contract-monitoring-list-shell.jsx` | Baru | Kerangka daftar monitoring (hero, saringan, galat, tabel) dan sel Kontrak, Paket · Vendor, tombol Buka |
| `src/components/view/corporate/procurement/contract/contract-stage-list-view.jsx` | Baru | `-08` Jadwal Kirim, Progres Jasa, Keterlambatan |
| `src/components/view/corporate/procurement/contract/contract-schedule-change-list-view.jsx` | Baru | `-09` Perubahan Jadwal |
| `src/components/view/corporate/procurement/contract/contract-issue-list-view.jsx` | Baru | `-10` Kendala |
| `src/components/view/corporate/procurement/contract/contract-term-list-view.jsx` | Baru | `-04` Termin Pembayaran |
| `src/components/view/corporate/procurement/contract/contract-monitoring-dialogs.jsx` | Baru | Dialog Geser jadwal, Catat progres, Catat kendala, Selesaikan kendala |
| `src/components/view/corporate/procurement/contract/contract-detail-tabs.jsx` | Diubah | `StageFlags` (badge terlambat dan jatuh tempo), kolom Aksi tab Jadwal, tab Kendala, catatan tanggal terima |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Diubah | Tab Kendala, tab awal dari `?tab=`, izin `Monitor`, dialog pemantauan |
| `src/components/view/corporate/procurement/contract/contract-list-view.jsx` | Diubah | Salinan teks varian Monitoring Pesanan; tanpa tombol buat |
| `src/app/corporate/procurement/contracts/[slug]/page.jsx` | Diubah | Meneruskan `?tab=` ke Detail Kontrak |
| `src/app/corporate/procurement/contracts/{terms,monitoring,stages,stages/services,stages/late,schedule-changes,issues}/page.jsx` | Baru | Tujuh route, masing-masing dengan judul metadata |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir Termin Pembayaran di Pesanan & Kontrak; grup Monitoring Pelaksanaan enam butir; semuanya `ProcurementContract : Read` |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan daftar Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Route dan nada status
  berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Style memakai `base-data-components.module.css` dan
  `procurement.module.css` yang sudah ada. Tidak ada berkas CSS yang berubah.
- Aksi memakai `useProcurementAction` (cegah klik ganda, toast). Galat 409 `PBJ-VAL-090` menutup dialog dan memunculkan kartu
  data basi `FE-PBJ-KP-003`. Galat lain tetap tampil di dalam dialog.
- Tidak ada perubahan perilaku base component maupun komponen bersama Pengadaan.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: daftar SPK/Kontrak (`FE-PBJ-KP-002`) untuk daftar monitoring; Detail Kontrak (`FE-PBJ-KP-003`) untuk tab
dan aksi; dialog berisian `asset-condition-action-modals.jsx` untuk pola isian di `ConfirmModal`.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul daftar | `Hero` | `hero.jsx`, daftar kontrak | `REUSE` | Tanpa tombol (`PBJ-FE-004`) |
| Baris saringan | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl` | `procurement-list-filter.jsx` | `REUSE` | — |
| Tabel berhalaman | `DataTable` + `Pagination` | `data-table.jsx` | `REUSE` | — |
| Sel Kontrak dan Paket · Vendor | `codeBadge` + teks | Daftar kontrak `FE-PBJ-KP-002` | `COMPOSE` | Opsi 1 |
| Status kontrak di Termin | `ProcurementStatusBadge` | jenis `contract` | `REUSE` | — |
| Status kirim dan tanda tahap | `StatusBadge` | `status-badge.jsx` | `COMPOSE` | Opsi 1 (`StageFlags`) |
| Status syarat termin, status kendala, sumber perubahan | `StatusBadge` | `status-badge.jsx` | `REUSE` | Nada dari konstanta |
| Tombol Buka per baris | `BaseButton` | `base-button.jsx` | `REUSE` | Langsung ke tab relevan |
| Galat muat dan Coba lagi | `InformationAlert` + `BaseButton` | daftar kontrak | `REUSE` | — |
| Akses ditolak | `AccessDeniedGate` | daftar kontrak | `REUSE` | — |
| Kerangka daftar monitoring | Rangkaian elemen di atas | Empat layar memakai bentuk sama | `COMPOSE` | Opsi 1 (`MonitoringListPage`) |
| Tab Kendala `-03` | Kartu `section` + tabel `data-flat-table` | tab Termin `FE-PBJ-KP-003` | `COMPOSE` | Opsi 1 |
| Aksi baris tab Jadwal | `BaseButton` | `base-button.jsx` | `REUSE` | Geser jadwal; Catat progres untuk tahap jasa |
| Dialog Geser jadwal | `ConfirmModal` + `BaseDateField` + alasan wajib | `asset-condition-action-modals.jsx` | `COMPOSE` | Opsi 1 |
| Dialog Catat progres | `ConfirmModal` + `BaseInputField` + `BaseTextAreaField` | sama | `COMPOSE` | Opsi 1 |
| Dialog Catat kendala | `ConfirmModal` + `BaseDateField` + uraian wajib | sama | `COMPOSE` | Opsi 1 |
| Dialog Selesaikan kendala | `ConfirmModal` alasan wajib | `confirm-modal.jsx` | `REUSE` | Label "Tindak lanjut" |
| Galat server di dialog | `InformationAlert` | `information-alert.jsx` | `REUSE` | — |
| Toast aksi | `ToastStack` lewat `useProcurementAction` | Detail Kontrak | `REUSE` | — |
| Butir menu | `menu-items.jsx` | grup Pesanan & Kontrak | `REUSE` | Data menu saja |

Pilihan untuk elemen yang bukan `REUSE`:

1. **Sel Kontrak dan Paket · Vendor.**
   1. `COMPOSE` dari `codeBadge` dan teks seperti daftar kontrak **(rekomendasi)** — rupa sama dengan menu 7; tanpa komponen baru.
   2. Kolom terpisah per data — tabel menjadi terlalu lebar untuk 1600 px.
2. **Status kirim dan tanda tahap.**
   1. `COMPOSE` dua `StatusBadge` (status kirim + tanda) dalam satu komponen yang dipakai `-03` dan `-08` **(rekomendasi)** — tanda
      dan teksnya sama di kedua layar.
   2. Tanda sebagai teks biasa — keterlambatan kurang menonjol, padahal itu tujuan layar.
3. **Kerangka daftar monitoring.**
   1. `COMPOSE` satu kerangka untuk `-04`, `-08`, `-09`, `-10` **(rekomendasi)** — baris saringan dan keadaan galat pasti seragam.
   2. Menyalin susunan di empat view — empat salinan yang harus dirawat bersama.
4. **Tab Kendala.**
   1. `COMPOSE` kartu dan tabel seperti tab Termin **(rekomendasi)** — rupa tab `-03` seragam.
   2. `DataTable` — dirancang untuk daftar berhalaman; tidak cocok untuk baris anak dokumen.
5. **Dialog Geser jadwal, Catat progres, Catat kendala.**
   1. `COMPOSE` `ConfirmModal` dengan isian base di `children` **(rekomendasi)** — pola dialog berisian sudah ada di modul Aset;
      isian alasan bawaan `ConfirmModal` tetap dipakai.
   2. `FormModal` atau halaman terpisah — lebih berat untuk satu atau dua isian dan menambah route.

```text
UI GATE: 20 elemen — REUSE 13, EXTEND 0, COMPOSE 7, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Mengambil data tahap..." (dan padanannya per daftar) di tabel; tombol dialog ber-`loading` saat menyimpan |
| Kosong | Daftar: "Belum ada tahap/termin/kendala/perubahan jadwal pada saringan ini." beserta saran atur ulang saringan; tab Kendala "Tidak ada kendala." |
| Gagal muat | `InformationAlert` dengan pesan server dan tombol **Coba lagi** |
| Tanpa hak akses | `AccessDeniedGate` (403). Aksi pemantauan hanya tampil bagi pemegang `ProcurementContract : Monitor` pada kontrak `ACTIVE`; server tetap menjaga (`PBJ-FE-003`) |
| Tolakan aksi | Pesan server di dalam dialog (mis. 422 `PBJ-VAL-167` "… Ajukan addendum waktu.") dan toast; dialog tetap terbuka agar isian dapat diperbaiki |
| Data basi | 409 `PBJ-VAL-090` → dialog ditutup, kartu "sudah diubah orang lain" dengan **Muat ulang** (pola `FE-PBJ-KP-003`) |
| Validasi isian | Tombol simpan nonaktif tanpa tanggal (Geser jadwal), tanpa alasan/uraian/tindak lanjut, atau dengan progres di luar 0–100 (pesan "Progres harus antara 0 dan 100 persen.") |
| Pengiriman ganda | `useProcurementAction` mengabaikan klik kedua; dialog tidak dapat ditutup saat menyimpan |
| Nilai tertutup | Tanpa `ReadPrice` nilai termin dan nilai tahap tampil "—" (bukan 0) |
| Tanggal kendala | Kosong berarti hari ini; kalender tidak mengizinkan tanggal sesudah hari ini |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat daftar.

#### Corporate / Procurement Management / Procurement Contract

Base `api/v1/corporate/procurement-management/procurement-contracts`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/stages` | `-08`; varian lewat `inspectionType=SERVICE`, `lateOnly=true`, `dueSoonOnly=true`, `deliveryStatus` | `ProcurementContract : Read` (cakupan unit; nilai tahap butuh `ReadPrice`) |
| `GET` | `/schedule-changes` | `-09`; saringan `source` | `… : Read` |
| `GET` | `/issues` | `-10`; saringan `status` | `… : Read` |
| `GET` | `/terms` | `-04`; saringan `contractType`, `status` | `… : Read` (nilai butuh `ReadPrice`) |
| `GET` | `/` (`status=ACTIVE` dan status berjalan lain) | `-01` Monitoring Pesanan | `… : Read` |
| `GET` | `/filters/metadata` | Opsi jenis tahap, status kirim, status syarat, status kendala, sumber perubahan, jenis kontrak | `… : Read` |
| `POST` | `/{id}/stages/{stageId}/reschedule` | Geser jadwal (`expectedRowVersion`, `newPromisedDate`, `reason`) | `… : Monitor` |
| `PUT` | `/{id}/stages/{stageId}/progress` | Catat progres tahap jasa (`expectedRowVersion`, `progressPercent`, `note`) | `… : Monitor` |
| `POST` | `/{id}/issues` | Catat kendala (`issueDate`, `description`) | `… : Monitor` |
| `PUT` | `/{id}/issues/{issueId}` | Selesaikan kendala (`resolve: true`, `followUp`) | `… : Monitor` |
| `GET` | `/{id}` | Tab Jadwal dan Kendala sesudah aksi | `… : Read` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Route memakai segmen path (`/contracts/stages/services`, `/contracts/stages/late`), bukan query `?type=SERVICE`/`?late=true` seperti usulan arsitektur | Sidebar membuang query string, sehingga butir menu dengan query tidak dapat ditandai aktif (sama dengan F-1 `FE-PBJ-KP-002`). Penanda aktif memilih route terpanjang, sehingga hanya satu butir aktif (`P2`). `DEV_DISCRETION` `PBJ-FE-002` |
| F-2 | Monitoring Pesanan tidak punya kolom "progres penerimaan" | `ContractListItem` tidak memuat angka penerimaan. Progres per tahap terbaca di tab Barang dan Jadwal Detail Kontrak. Kolom ini menunggu kontrak API yang memuatnya |
| F-3 | Ubah kendala (tanpa menyelesaikan) tidak disediakan di layar | Kartu task hanya menyebut + Kendala dan Selesaikan. `PUT issues` dipakai untuk menyelesaikan |
| F-4 | Jadwal Kirim memuat tahap barang dan jasa | Arsitektur menyebut tiga saringan awal "semua, jasa, terlambat". Saringan jenis tahap tersedia di baris saringan |
| F-5 | Kalender Geser jadwal dibatasi tanggal mulai kontrak, tetapi tidak dibatasi tanggal akhir | Agar pesan server `PBJ-VAL-167` "… Ajukan addendum waktu." sampai ke pengguna (kriteria 2). Teks dialog juga menyebut masa kontrak |
| F-6 | Nada badge "Belum" (status kirim) dan "Direncanakan" (syarat termin) diubah dari `inactive` ke `neutral` | Di design system `inactive` berwarna merah, sama dengan tanda "Terlambat n hari"; di layar uji keduanya nyaris tidak dapat dibedakan (`P1`). Merah kini hanya untuk keterlambatan. Ikut mengubah tab Jadwal dan Termin `FE-PBJ-KP-003` karena konstantanya sama. Dikerjakan **sesudah** build pengguna; diuji di `next dev` (`T1`) |
| F-7 | Baris daftar membuka Detail Kontrak langsung di tab terkait (`?tab=schedule`, `issues`, `terms`) | Detail membaca `?tab=` hanya untuk tab yang dikenal; tab lain diabaikan |
| F-8 | Saringan `lateOnly` dan `dueSoonOnly` disajikan sebagai satu pilihan "tanda" | Kedua saringan saling meniadakan bagi pengguna; pemetaan hanya di hook, request tetap sesuai kontrak (`P4`) |
| F-9 | Aksi pemantauan hanya tampil pada kontrak `ACTIVE` | Server menolak status lain dengan 409 `PBJ-VAL-160`; tombol disembunyikan agar tidak menawarkan aksi yang pasti ditolak |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna dan backend `https://localhost:7184` yang
dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026 11.44; tidak ada source backend yang lebih
baru). Database `QuilvianNewDevSukma`, lebar 1600 px, hari uji 10 Desember 2026 (WIB). Semua aktor non-SuperAdmin, dibuat lewat
API (`fekp004_fx.py`, run `20261210092244`):

| Aktor | Unit | Izin kontrak | Izin pendukung |
| --- | --- | --- | --- |
| `proc` (Tim Pengadaan) | Pengadaan | `ProcurementContract : Read, Create, Update, Submit, Monitor, ReadAllUnits, ReadPrice` | `ProcurementPackage` penuh, `ProcurementAttachment : Read, Upload`, `ApprovalInbox : Read, Approve` |
| `appr` (penyetuju fixture) | Pengadaan | `ProcurementContract : Read, ReadAllUnits, ReadPrice` | `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision` |
| `staf` (unit peminta) | IGD | `ProcurementContract : Read` (tanpa `Monitor` dan `ReadPrice`) | `ProcurementPackage : Read`, `ProcurementAttachment : Read` |

Data uji, semuanya `ACTIVE` lewat Wfl `PBJ-KTR` dengan matriks uji `SpecificUser` (dipasang lalu dicabut di akhir fixture):

| Kontrak | Isi | Tahap | Termin |
| --- | --- | --- | --- |
| `SPK-000023` (barang, PKT-000074, Rp 34.675.000, 10 November 2026 – 29 Januari 2027) | Kursi roda 10, tongkat 5, selimut 40 | 1: 7 Desember 2026 (H-3); 2: 12 Desember 2026 (H+2); 3: 9 Januari 2027 | 1: BAST ke-1; 2: tanggal 24 Januari 2027 |
| `SPK-000024` (jasa, PKT-000075, Rp 11.400.000, 10 November 2026 – 19 Januari 2027) | Jasa kalibrasi alat | 1: 5 Desember 2026 (H-5); 2: 30 Desember 2026 | 1: BAST ke-2 |

Skrip dan hasil ada di scratchpad sesi: `fekp004_common.py`, `fekp004_fx.py`, `fekp004_pw.cjs`, `fekp004_pw_menu.cjs`,
`fekp004_pw_tone.cjs`, `cleanup_fekp004.py`, `fekp004.pw.results.json`, `.P2.json`, `.T1.json`, `fekp004_cleanup.apply.log`,
`be_fekp004.log`. Tangkapan layar: `shots/FEKP004-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --quiet` 23 berkas task (9 diubah, 14 baru) | exit 0 (diulang untuk tiga berkas F-6: exit 0) | `PASS` | Keluaran perintah |
| Grep anti-regresi pada baris baru: hex, `rgb(`/`rgba(`, `font-size`/`font-weight`/`font-family`, `<button`, `btn-*`, `fw-*`, `!important`, `style={{` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `fs-*` | 8 temuan, semuanya ikon menu `className="fs-4"` mengikuti butir menu lain | `PASS` | Keluaran perintah |
| Grep `<table` | 1 temuan (tab Kendala), membawa `data-flat-table="true"` | `PASS` | Keluaran perintah |
| Berkas CSS berubah | 0 | `PASS` | `git status --short` |
| `npm run build` (pengguna, 10 Desember 2026) | Berhasil; `.next/BUILD_ID` 09.35.23, lebih baru dari seluruh berkas task saat itu; tujuh route baru ada di `.next/server/app/corporate/procurement/contracts/` | `PASS` (dilaporkan pengguna, keluaran build diperiksa) — sebelum F-6 | `.next/server/app/corporate/procurement/contracts/stages/late/page.js` dan enam lainnya |
| `npm run build` ulang (pengguna, 10 Desember 2026, sesudah F-6) | Berhasil; `.next/BUILD_ID` 09.49.53, lebih baru dari tiga berkas F-6 (09.41.19–09.41.26); 0 berkas `src` lebih baru; tujuh route baru dan `contracts/[slug]` ada | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/BUILD_ID`, `.next/server/app/corporate/procurement/contracts/` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `P1` Kriteria (1): Keterlambatan → request `lateOnly=true`; SPK-000023 tahap 1 "Terlambat 3 Hari"; SPK-000024 tahap 1 "Terlambat 5 Hari"; hanya tahap terlambat | Sesuai | `PASS` | `FEKP004-P1-keterlambatan.png` |
| `P2` Menu: Termin Pembayaran di Pesanan & Kontrak dan enam butir Monitoring Pelaksanaan; urutan SPK, Kontrak, Termin Pembayaran, Arsip Kontrak, lalu Monitoring Pesanan … Kendala; hanya Keterlambatan aktif; baris saringan satu baris (9 kontrol, `top` sama) | Sesuai | `PASS` (ulang) | `FEKP004-P2-menu.png` |
| `P3` Kriteria (4): Jadwal Kirim tanpa saringan awal; tiga tahap SPK-000023; tahap 2 "Jatuh Tempo 2 Hari Lagi"; tahap 3 tanpa tanda; satu baris saringan; menu aktif Jadwal Kirim | Sesuai | `PASS` | `FEKP004-P3-jadwal-kirim.png` |
| `P4` Saringan tanda: opsi "Semua tanda", "Terlambat", "Jatuh tempo ≤ 3 hari"; pilih jatuh tempo → `dueSoonOnly=true`, hanya tahap 2; atur ulang → request tanpa `dueSoonOnly`, tiga tahap lagi | Sesuai | `PASS` | Respons jaringan |
| `P5` Progres Jasa → `inspectionType=SERVICE`; dua tahap jasa dengan uraian dan nilai; tanpa tahap barang; menu aktif Progres Jasa | Sesuai | `PASS` | `FEKP004-P5-progres-jasa.png` |
| `P6` Kriteria (3) dan (5): Termin → tiga baris uji, Status Bayar "Belum tersedia", nilai Rp tampil bagi `proc`; satu baris saringan; menu aktif Termin Pembayaran | Sesuai | `PASS` | `FEKP004-P6-termin.png` |
| `P7` Monitoring Pesanan → `status=ACTIVE`; SPK-000023 dan SPK-000024 tampil; tanpa + Buat Kontrak; satu baris saringan; menu aktif Monitoring Pesanan | Sesuai | `PASS` | `FEKP004-P7-monitoring-pesanan.png` |
| `P8` Buka dari Keterlambatan → `/contracts/{id}?tab=schedule`, tab Jadwal aktif; tanda tahap sama dengan daftar; 3 tombol Geser jadwal, tanpa Catat progres (barang) | Sesuai | `PASS` | `FEKP004-P8-detail-jadwal.png` |
| `P9` Kriteria (2): Geser jadwal tahap 3, 9 Januari → 19 Januari 2027; tombol nonaktif sebelum tanggal dipilih; `POST reschedule` 200 dengan `expectedRowVersion`, tanggal, dan alasan; dialog tertutup; baris tahap 3 "19 Jan 2027" | Sesuai | `PASS` | `FEKP004-P9-geser-jadwal.png` |
| `P10` Kriteria (2) cabang tolak: tahap 2 → 10 Februari 2027 → 422 `PBJ-VAL-167`; dialog tetap terbuka dengan "Tanggal baru melewati akhir kontrak 29 Januari 2027. Ajukan addendum waktu." | Sesuai | `PASS` | `FEKP004-P10-geser-lewat-akhir.png` |
| `P11` Kriteria (2) dan (5): Perubahan Jadwal → satu baris SPK-000023 "Tahap 3: 09 Jan 2027 → 19 Jan 2027", "mundur 10 hari", Manual, alasan, pencatat `proc`; satu baris saringan; menu aktif | Sesuai | `PASS` | `FEKP004-P11-perubahan-jadwal.png` |
| `P12` `?tab=issues` membuka tab Kendala ("Tidak ada kendala."); + Kendala: tombol nonaktif tanpa uraian; `POST issues` 201 dengan `issueDate` `null` (hari ini); baris "10 Des 2026 … Terbuka" | Sesuai | `PASS` | `FEKP004-P12-kendala-baru.png` |
| `P13` Selesaikan: `PUT issues/{id}` 200 dengan `resolve: true` dan tindak lanjut; baris Selesai; tombol Selesaikan hilang | Sesuai | `PASS` | `FEKP004-P13-kendala-selesai.png` |
| `P14` Kriteria (5): daftar Kendala → baris SPK-000023 dengan uraian, tindak lanjut, Selesai; satu baris saringan; menu aktif Kendala | Sesuai | `PASS` | `FEKP004-P14-daftar-kendala.png` |
| `P15` Catat progres SPK-000024 tahap 1: 2 tombol Catat progres; 120 → pesan dan tombol nonaktif; 60 → `PUT progress` 200; baris "60%" beserta waktu catat | Sesuai | `PASS` | `FEKP004-P15-progres.png` |
| `P16` Progres Jasa sesudah dicatat: tahap 1 "Progres 60%" | Sesuai | `PASS` | Respons jaringan |
| `R1` Kriteria (3), `PBJ-FE-003`: `staf` tanpa `ReadPrice` → Termin 200; nilai "—" (respons `amount` `null` ×3); Status Bayar "Belum tersedia" | Sesuai | `PASS` | `FEKP004-R1-termin-tanpa-harga.png` |
| `R2` `staf` Read saja: tujuh butir menu tampil; Keterlambatan 200 dengan SPK-000023 "Terlambat 3 Hari" | Sesuai | `PASS` | Respons jaringan |
| `R3` `staf` tanpa `Monitor`: tab Jadwal tanpa kolom Aksi dan tanpa Geser jadwal; tab Kendala tanpa + Kendala dan Selesaikan; kendala Selesai tetap terbaca | Sesuai | `PASS` | `FEKP004-R3-detail-tanpa-monitor.png` |
| `T1` F-6 di `next dev`: "Belum" dan "Direncanakan" `neutral`; "Terlambat 3 Hari"/"5 Hari" `danger`; "Jatuh Tempo 2 Hari Lagi" `warning` — di Jadwal Kirim, Termin, dan tab Jadwal/Termin Detail | Sesuai | `PASS` | `FEKP004-T-stages.png`, `-T-terms.png`, `-T-detailSchedule.png`, `-T-detailTerms.png` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]`/`fail:`/`crit:` dari 1.191 baris | `PASS` | `be_fekp004.log` |

Total: **20/20 `PASS`** — `P1`, `P3`..`P16`, `R1`..`R3` dari jalan utama, `P2` dari jalan ulang, dan `T1`.

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| Fixture run `20261210092244` | Berhasil | — | — |
| Jalan utama (`fekp004_pw.cjs`) | 18/19 | `P2`: asersi skrip, bukan layar. Sidebar virtual hanya merender anak grup yang terbuka; di halaman Keterlambatan grup Pesanan & Kontrak tertutup, sehingga tautan Termin Pembayaran belum ada di DOM. `P6` sudah membuktikan butir itu tampil dan aktif | Skrip membuka grup lebih dulu; `P2` diulang (`fekp004_pw_menu.cjs`) → `PASS` |
| Peninjauan tangkapan layar | Temuan rupa | Badge "Belum" dan "Direncanakan" merah, nyaris sama dengan tanda "Terlambat" | Nada diubah (F-6), diuji `T1` → `PASS` |

Uji manual: `PASS` — buka tiap butir menu, pilih dan atur ulang saringan tanda, Buka dari daftar, Geser jadwal (berhasil dan
ditolak), Catat kendala, Selesaikan kendala, dan Catat progres (tidak sah lalu sah) dijalankan di layar lewat Playwright.
Pembanding visual berdampingan dengan daftar SPK dinilai dari `FEKP004-P1-keterlambatan.png`, `-P6-termin.png`, dan
`-T-stages.png`.

**Tidak dijalankan:**

- Data basi (409 `PBJ-VAL-090`) dari dialog pemantauan: hanya review kode; jalurnya memakai kartu data basi `FE-PBJ-KP-003`.
- Tahap yang sudah diserahterimakan (catatan "Diterima … · terlambat n hari", status "Sebagian"/"Diserahterimakan"): butuh BAST
  lewat layar `FE-PBJ-KP-005`; hanya review kode.
- Jejak perubahan jadwal bersumber addendum: dibuat `FE-PBJ-KP-007`; saringan sumber "Addendum" hanya terbaca di opsi.
- Saringan periode (tanggal awal/akhir) di keempat daftar: komponen sama dengan daftar kontrak `FE-PBJ-KP-002`; tidak diuji ulang.
- Teks toast sukses: selektor skrip tidak menangkap teksnya; tertutupnya dialog dan data baru di layar dijadikan bukti.
- Lebar layar selain 1600 px. Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-11`, `UAT-KP-04`: tahap terlambat 3 hari tampil "terlambat 3 hari" di Keterlambatan | Terpenuhi | `P1`, `P8`, `R2` |
| (2) `AT-KP-10`, `UAT-KP-05`: geser dalam masa kontrak tersimpan dan tercatat di Perubahan Jadwal; melewati akhir kontrak → pesan addendum | Terpenuhi | `P9`, `P11`, `P10` |
| (3) `AT-KP-13`: kolom status bayar "Belum tersedia" | Terpenuhi | `P6`, `R1` |
| (4) Tahap jatuh tempo ≤ 3 hari bertanda | Terpenuhi | `P3`, `P4`, `P8`, `T1` |
| (5) Baris saringan satu baris di `-04`, `-08`, `-09`, `-10` | Terpenuhi | `P6` (`-04`), `P1`/`P3` (`-08`), `P11` (`-09`), `P14` (`-10`) |
| Verifikasi roadmap: Playwright Tim Pengadaan | Terpenuhi | Bagian 6, aktor `proc`; ditambah `staf` tanpa `Monitor`/`ReadPrice` |
| Build pengguna (`npm run build`) | Terpenuhi | Bagian 6: build 09.49.53 atas versi akhir |
| DoD: kriteria + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | F-6 mengubah nada dua status di tab Jadwal dan Termin `FE-PBJ-KP-003` (konstanta bersama); `T1` memeriksa keduanya. Daftar `stages` memfilter `lateOnly`/`dueSoonOnly` di memori backend (catatan `BE-PBJ-KP-007`); kinerja volume besar belum diukur |
| Peringatan | Navbar layout memuat judul tersembunyi dari segmen path ("Late" untuk `/stages/late`); tidak terlihat di layar dan bukan berkas task ini. Galat aksi tampil di dialog dan di toast (perilaku `useProcurementAction`) |
| Masalah yang diketahui | Monitoring Pesanan belum menampilkan progres penerimaan (F-2). Admin perlu mencentang `ProcurementContract : Monitor` untuk Tim Pengadaan di Akses Role (`PBJ-DEC-139`); tanpa itu tombol pemantauan tidak tampil dan server menjawab 403 |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — `git status --short` frontend hanya memuat 21 entri milik task ini |
| Data uji | Fixture run `20261210092244` dibersihkan dengan `cleanup_fekp004.py` (dry run lalu apply) atas izin pembersihan data uji soft-delete 30 November 2026: 2 kontrak beserta 5 tahap, 3 barang tahap, 4 barang, 2 unit, 3 termin, 1 jejak jadwal, 1 kendala; 3 lampiran; 2 paket beserta penetapan, komitmen, RFQ, undangan, penawaran, checklist, dan sumber barang; 1 pagu; PR beserta 4 baris; 4 barang katalog; 2 supplier beserta profil dan kategori; 68 policy; 5 pegawai dan jabatan; 3 unit diberi akhiran `-DEL-<run>`; 5 akun dinonaktifkan dan dikunci. SELECT ulang: 0 kontrak, kendala, paket, dan unit uji hidup; 0 akun uji aktif; 0 matriks `UJI-FKP004-*` hidup; seluruh 13 definisi `PBJ-*` `Draft` dan tidak aktif. Riwayat dokumen, instance Wfl, dan nomor `SPK-000023`/`000024` dibiarkan sebagai jejak audit. Backend yang dijalankan agen sudah dihentikan; port 7184 bebas |
| Interupsi | Satu kali pemadatan konteks sesi (sebelum butir menu ditulis); dilanjutkan dari keadaan terverifikasi, tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend): `M` `contracts/[slug]/page.jsx`, `contract-detail-tabs.jsx`, `contract-detail-view.jsx`, `contract-list-view.jsx`, `procurement-constants.jsx`, `use-contract-detail.jsx`, `use-contract-list.jsx`, `contract-service.js`, `menu-items.jsx`; `??` `contracts/issues/`, `monitoring/`, `schedule-changes/`, `stages/`, `terms/`, `contract-issue-list-view.jsx`, `contract-monitoring-dialogs.jsx`, `contract-monitoring-list-shell.jsx`, `contract-schedule-change-list-view.jsx`, `contract-stage-list-view.jsx`, `contract-term-list-view.jsx`, `use-contract-monitoring-list.jsx`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-005` dan `FE-PBJ-KP-007` dapat dimulai (prasyarat `FE-PBJ-KP-003` ✅ dan backend `BE-PBJ-KP-008`, `010` ✅). `FE-PBJ-KP-008` masih menunggu `FE-PBJ-KP-006` dan `007` |
