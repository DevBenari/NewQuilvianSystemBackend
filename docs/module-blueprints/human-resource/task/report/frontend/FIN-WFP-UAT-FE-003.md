# Laporan Perubahan Frontend — `FIN-WFP-UAT-FE-003`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-FE-003` |
| Judul | Formasi Pegawai: penyeragaman nama menu, filter tanggal acuan eksplisit & tab Terjadwal, serta halaman detail penuh tanpa modal riwayat |
| Slice | Slice `S-D1` — Perencanaan Tenaga Kerja Strategis (`HRD-DEC-062`, `HRD-DEC-070`) |
| Roadmap | `docs/module-blueprints/human-resource/roadmap/frontend-roadmap.md` Bagian 38 (melengkapi `FE-HRD-030`) |
| Trace | `WFP-002`, `WFP-003`, `WFP-004`, `WFP-005`, `WFP-006` (`FIN-WFP-UAT-FE-003`); `BE-004` |
| Contract version | `contracts/api-contract.md` Bagian 13 & 39 (`MHamzah` @ `f4bf46e3`) — Disetujui (`NO MIGRATION`) |
| Wewenang UI | Memperbarui `position-formations/page.jsx`, `position-formations-view.jsx`, serta menambahkan halaman penuh `position-formations/[id]/page.jsx` & `position-formation-detail-view.jsx` |
| Dependency | `FIN-WFP-UAT-BE-004` (**SELESAI**, biner aktif pada port `7184`) |
| Klasifikasi | `MEDIUM` (Penambahan rute detail `[id]`, penghapusan modal tabel riwayat `ConfirmModal`, penanganan query `?sourceDocumentId=` & `?returnTo=` aman) |
| Task mode | `CROSS-REPO` |
| Target tulis | `QuilvianSystemFrontendDev` (source WFP FE) + `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/` (laporan & traceability) |
| Model | `inherit` |
| Commit frontend saat dikerjakan | `fa7dcd91a326e5be01f4adf823afddd1e218ef47` (`HamzahV2`) |
| Commit backend yang dijadikan rujukan | `f4bf46e3962b4f52082a932160ff043b4e028c86` (`MHamzah`) |
| Tanggal | 30 November 2026 |
| Status | ✅ **IMPLEMENTED & VERIFIED (`LIVE_BE` Penuh untuk Daftar As-Of, Tab Terjadwal, Filter Sumber `IFB-000001`, Halaman Detail `[id]`, dan RBAC)** |

---

## 1. Keadaan yang ditemukan di awal

Berdasarkan audit source `HamzahV2` (`f04d7c2c2`) dan temuan UAT:
1. **`WFP-002` & `WFP-006`**: Filter tanggal acuan berawal kosong sehingga pengguna bingung mengapa formasi `IFB-000001` (*Perawat Rawat Inap 10 FTE*, berlaku `01 Jan 2027`) tidak muncul di daftar hari ini (`30 Nov 2026`), sementara tidak ada tab terpisah untuk meninjau formasi masa depan (*Terjadwal*).
2. **`WFP-003`, `WFP-004`, `WFP-005`**: Halaman memakai judul `"Formasi Jabatan"` dan di beberapa tautan disebut `"Buku Formasi"` (berbeda dengan sidebar **Formasi Pegawai**). Selain itu, mengklik baris membuka tabel riwayat di dalam `<ConfirmModal>` yang sempit dan menggeser kolom ke samping; halaman penuh `position-formations/[id]` belum tersedia.

---

## 2. Proses bisnis dari sisi pengguna

1. **Melihat Formasi Berlaku Saat Ini vs Terjadwal**: Saat membuka **Formasi Pegawai**, tanggal acuan otomatis terisi tanggal hari ini (`30 Nov 2026`) disertai keterangan *"Menampilkan formasi efektif per 30 Nov 2026. Formasi dengan tanggal mulai masa depan tidak dicampur sebagai formasi aktif hari ini."* Pengguna melihat *Perawat IGD (2 FTE)* berstatus `Berlaku Aktif`. Bila ingin meninjau formasi hasil SK baru yang berlaku di masa depan, pengguna mengklik tab **Terjadwal (Masa Depan)** untuk melihat *Perawat Rawat Inap (10 FTE)* berlaku `01 Jan 2027` dari `Batch Formasi Awal IFB-000001`.
2. **Datang dari Dokumen Batch (`?sourceDocumentId=...`)**: Ketika pengguna membuka dari tautan batch `IFB-000001`, spanduk konteks sumber tampil dengan tombol `Kembali ke Batch Sumber` dan `Lepas Filter Sumber`, menampilkan seluruh formasi yang lahir dari batch tersebut tanpa tersembunyi oleh filter tanggal hari ini.
3. **Membuka Detail & Riwayat Versi Full Page**: Klik baris atau tombol `Lihat Detail` membuka halaman penuh `/hr/workforce-planning/position-formations/{id}` (dibungkus `<Suspense>` agar deep link & reload aman). Halaman menampilkan ringkasan FTE, versi, status efektif, detail unit/jabatan/rentang tanggal, kartu **Dokumen Sumber** (beserta tombol `Buka Dokumen Sumber`), dan tabel penuh **Riwayat Versi**. Tombol `Kembali ke Formasi Pegawai` memulihkan path asal secara aman.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa
- `src/app/hr/workforce-planning/position-formations/page.jsx`
- `src/components/view/hr/workforce-planning/position-formations-view.jsx`
- `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdPositionFormationController.cs`
- `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdPositionFormationService.cs`

### 3.2 Berkas yang berubah
| Berkas | Perubahan |
| --- | --- |
| `src/app/hr/workforce-planning/position-formations/page.jsx` | Pembaruan metadata ke `Formasi Pegawai` & pembungkusan `<Suspense>`. |
| `src/app/hr/workforce-planning/position-formations/[id]/page.jsx` | Rute baru detail penuh Formasi Pegawai dengan `<Suspense>`. |
| `src/components/view/hr/workforce-planning/position-formations-view.jsx` | Judul & deskripsi `Formasi Pegawai`, pengisian default tanggal acuan `getUtcTodayIsoDate()`, tab `POSITION_FORMATION_TABS` (`Berlaku Pada Tanggal`, `Terjadwal (Masa Depan)`, `Semua Aktif & Terjadwal`), spanduk konteks `sourceDocumentId`, penghapusan `<ConfirmModal>` riwayat, dan tombol `Lihat Detail` ke `[id]`. |
| `src/components/view/hr/workforce-planning/position-formation-detail-view.jsx` | Komponen baru halaman detail full page lengkap dengan `SummaryGrid`, alert `Terjadwal`, `HrInfoGrid` Informasi Formasi & Dokumen Sumber, tabel `Riwayat Versi`, dan `resolveSafeInternalReturnPath`. |
| `src/lib/services/hr/workforce-planning-service.js` | Penambahan `getPositionFormationById(id, signal)`. |
| `src/lib/constants/hr/workforce-planning/workforce-planning-constants.js` | Penambahan `POSITION_FORMATION_EFFECTIVE_STATUS` & `POSITION_FORMATION_TABS`. |
| `src/utils/hr/workforce-planning/workforce-planning-display-utils.js` | Penambahan `getUtcTodayIsoDate()` & `resolveSafeInternalReturnPath()`. |

### 3.3 Kepatuhan arsitektur frontend
Mematuhi arsitektur baca-saja HRD (`HRD-DEC-062`), memproteksi parameter `returnTo` dari *open redirect* (`resolveSafeInternalReturnPath`), menggunakan `<Suspense>` untuk `useSearchParams()`, dan menghilangkan seluruh modal tabel riwayat.

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx`

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Header, tab filter, & daftar formasi | `Hero`, `DataFilter`, `DataTable`, `FilterDatePicker`, `ResourceFilterSelect`, `StatusBadge` | `REUSE` | Standar halaman daftar & tab Quilvian |
| Halaman detail & kartu riwayat | `SummaryGrid`, `HrPanel`, `HrInfoGrid`, `DataTable` (`base-detail.module.css`) | `REUSE` | Menggantikan modal riwayat `ConfirmModal` |

`UI GATE: PASS — 2 elemen REUSE, 0 COMPOSE, 0 komponen global NEW (disetujui instruksi UAT 30 November 2026)`

```text
$ node C:\Users\Admin\.gemini\config\rules\frontend\tools\check-css-usage.mjs <17 berkas jsx terkait>
OK — 17 berkas diperiksa, 0 temuan.
$ Select-String (CSS & JSX anti-regresi)
CSS anti-regression hits: 0
JSX raw-element/inline-style hits: 0
```

| Layar | Screenshot | Catatan perbandingan dengan referensi |
| --- | --- | --- |
| `/hr/workforce-planning/position-formations` (Berlaku) | `.../09-position-formations-effective.png` | Judul `Formasi Pegawai`, hanya IGD 2 FTE aktif |
| `/hr/workforce-planning/position-formations` (Terjadwal) | `.../10-position-formations-scheduled.png` | Rawat Inap 10 FTE `01 Jan 2027` lencana `Terjadwal` |
| `/hr/workforce-planning/position-formations/[id]` | `.../11-position-formation-detail.png` | Detail penuh + Dokumen Sumber + Riwayat Versi |
| Akses ditolak non-admin (`dewi.anggraeni`) | `.../16-rbac-dewi-denied.png` | Ditolak server `403`, menu tersembunyi |

---

## 4. State yang ditangani di layar
| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `Memuat daftar Formasi Pegawai...` di daftar; `Memuat detail formasi pegawai...` dan `Memuat riwayat versi...` di halaman detail. |
| Kosong | Pesan dinamis sesuai konteks (*Tidak ada formasi yang terhubung ke dokumen...* / *Belum ada formasi terjadwal...* / *Belum ada formasi aktif pada tanggal tersebut...*). |
| Gagal | Alert `variant="danger"` pada galat API daftar, detail, maupun `warning` pada galat terpisah riwayat versi. |
| Tanpa hak akses | Permintaan server ditolak `403`, pesan `Anda tidak memiliki akses ke menu atau fitur ini.` tampil pada halaman detail saat diakses akun non-berhak (`dewi.anggraeni`). |

---

## 5. Endpoint yang dikonsumsi

#### `Corporate / Human Resource / Workforce Planning / Position Formation`
| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/human-resource/workforce-planning/position-formations` | Daftar formasi berdasarkan `date`, `sourceDocumentId`, `scheduledOnly`, `includeScheduled` | `WorkforcePositionFormation : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/position-formations/{id}` | Memuat halaman detail penuh per `id` | `WorkforcePositionFormation : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/position-formations/history` | Memuat riwayat versi pasangan unit × jabatan | `WorkforcePositionFormation : Read` |

---

## 6. Verifikasi
| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Strict ESLint + `--rule "no-undef: error"` + `check-css-usage.mjs` + `npm run build` | Lulus (`0` temuan, `977/977` halaman build) | `PASS` | Keluaran step `969` |
| Chromium Headed `RT-WFP-009` & `RT-WFP-010` (`LIVE_BE`) | Tanggal `30 Nov 2026` hanya tampilkan IGD `2` FTE; tab Terjadwal tampilkan Rawat Inap `10` FTE (`01 Jan 2027`); deep link detail `[id]` & kembali ke batch berfungsi tanpa modal | `PASS` (`LIVE_BE`) | `results.json`, screenshot `09`, `10`, `11` |
| Chromium Headed `RT-WFP-015` RBAC (`dewi.anggraeni@rsmmc.local`) | Sidebar menyembunyikan menu WFP; URL langsung `/position-formations/{id}` ditolak server & UI | `PASS` (`LIVE_BE`) | `results.json`, screenshot `16` |

Uji manual: `NOT REQUIRED`.  
**Tidak dijalankan:** Tidak ada; seluruh endpoint pada controller ini bersifat baca-saja sehingga teruji langsung terhadap backend `7184`.

---

## 7. Acceptance criteria dan Definition of Done
| Kriteria | Status | Bukti |
| --- | --- | --- |
| Halaman bernama `Formasi Pegawai` dengan indikator tanggal acuan jelas & tidak mencampur formasi future ke aktif | Terpenuhi | Screenshot `09`, `10` |
| Dari `IFB-000001` tampil formasi sumber batch tanpa IGD | Terpenuhi | `RT-WFP-009` PASS |
| Riwayat versi & detail dibuka pada halaman penuh `[id]` tanpa `ConfirmModal` sempit; RBAC menolak non-berhak | Terpenuhi | Screenshot `11`, `16` |

---

## 8. Catatan penutup
| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Masalah yang diketahui | `NONE` |
| Dependency backend | Selesai (`FIN-WFP-UAT-BE-004`). |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Seluruh berkas `FE-003` sudah berada pada commit `fa7dcd91a` branch `HamzahV2`. |
| Langkah berikutnya | Lanjutkan uji alur terusan (*Rencana Tahunan*, *Headcount*) bila standar `T9` telah disahkan pada sesi berikut. |
