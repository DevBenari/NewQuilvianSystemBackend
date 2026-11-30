# Laporan Perubahan Frontend — `FIN-WFP-UAT-FE-004`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-FE-004` |
| Judul | Analisa Beban Kerja: penyelarasan judul, halaman buat/ubah khusus tanpa modal, perbaikan lookup Jabatan independen, status jujur satuan `WFP-008`, serta regresi Pengaturan Perencanaan |
| Slice | Slice `S-D1` — Perencanaan Tenaga Kerja Strategis (`HRD-DEC-060`) |
| Roadmap | `docs/module-blueprints/human-resource/roadmap/frontend-roadmap.md` Bagian 38 (melengkapi `FE-HRD-032`, regresi `FE-HRD-029`) |
| Trace | `WFP-007`, `WFP-008`, `WFP-009` (`FIN-WFP-UAT-FE-004`), regresi `WFP-013` / Pengaturan Perencanaan; `BE-005` |
| Contract version | `contracts/api-contract.md` Bagian 13 & 39 (`MHamzah` @ `f4bf46e3`) — `WFP-008` kolom persisten DB `BLOCKED` |
| Wewenang UI | Memperbarui `staffing-workloads/page.jsx`, `staffing-workloads-view.jsx`, menambahkan `/staffing-workloads/create` & `/staffing-workloads/[id]` (`staffing-workload-form-view.jsx`), serta merapikan teks bantuan `workforce-planning-settings-detail-view.jsx` tanpa menulis ke DB Pengaturan |
| Dependency | `FIN-WFP-UAT-BE-005` (**PARTIAL**: `IsWorkloadUnitVerified=false` & validasi aktif `Unit/Jabatan` selesai; kolom DB persisten `WorkloadUnit` **`BLOCKED`** menunggu izin migration) |
| Klasifikasi | `MEDIUM` (Konversi form modal menjadi 2 rute penuh `/create` & `/[id]` lengkap dengan `unsaved guard`, tanpa mengubah skema DB) |
| Task mode | `CROSS-REPO` |
| Target tulis | `QuilvianSystemFrontendDev` (source WFP FE) + `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/` (laporan & traceability) |
| Model | `inherit` |
| Commit frontend saat dikerjakan | `fa7dcd91a326e5be01f4adf823afddd1e218ef47` (`HamzahV2`) |
| Commit backend yang dijadikan rujukan | `f4bf46e3962b4f52082a932160ff043b4e028c86` (`MHamzah`) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **PARTIAL (UI Form Penuh, Lookup Independen, Status Jujur, & Regresi Pengaturan Terverifikasi `LIVE_BE`; Persisten Kolom Satuan `WFP-008` Tetap `⛔ BLOCKED` Menunggu Gate Migration)** |

---

## 1. Keadaan yang ditemukan di awal

1. **`WFP-007` & `WFP-009`**: Halaman daftar memakai judul `"Angka Beban"` (berbeda dengan sidebar **Analisa Beban Kerja**), tanpa penjelasan bahwa fitur ini hanya untuk pencatatan manual angka beban metode rasio (bukan kalkulator ABK penuh), dan form tambah/ubah memakai `<ConfirmModal>` satu baris/modal sempit.
2. **`WFP-006` (ketergantungan dropdown)** & **`WFP-008` (satuan)**: Dropdown Jabatan di dalam form sempat berbagi state hook yang sama dengan filter halaman atau terpengaruh overflow modal, sementara kontrak backend `UpsertStaffingWorkloadRequest` belum memiliki kolom persisten `WorkloadUnit` di `HrdStaffingWorkloadInput` (ditahan `BLOCKED` oleh aturan no-migration tanpa izin).

---

## 2. Proses bisnis dari sisi pengguna

1. **Melihat Daftar Analisa Beban Kerja**: Petugas membuka **Perencanaan Strategis SDM → Analisa Beban Kerja**, melihat penjelasan singkat pencatatan manual untuk rasio kebutuhan tenaga, serta data existing (*Instalasi Rawat Inap — Perawat Rawat Inap — 01–30 Nov 2026 — 1.500*). Kolom **Satuan / Basis** menampilkan status jujur `Belum Terstruktur di DB` bila server melaporkan `isWorkloadUnitVerified === false`.
2. **Menambah atau Mengubah Angka Beban**: Pengguna menekan `+ Tambah Angka Beban` (membuka `/staffing-workloads/create`) atau `Ubah` pada baris data (membuka `/staffing-workloads/{id}`). Form halaman penuh dua kolom menampilkan **Unit Organisasi**, **Jabatan** (dapat dipilih bebas tanpa bergantung filter daftar), **Mulai Periode**, **Akhir Periode**, **Angka Beban Kerja** (`normalizeDecimalInput`, dengan keterangan *bukan jumlah FTE*), kotak informasi **Satuan / Basis Beban** (`WFP-008`), serta **Sumber Angka & Satuan Beban**. Panel kanan memuat petunjuk pengisian serta tombol **Simpan** (primer teal) dan **Batal**. Jika terdapat perubahan belum disimpan saat pengguna hendak keluar, dialog konfirmasi menjaga agar perubahan tidak hilang tanpa sengaja.
3. **Regresi Pengaturan Perencanaan (`WFP-013` / Skipped by User)**: Halaman daftar dan detail `/settings/{hospitalSiteId}` tetap menampilkan nilai existing `30` hari (*Batas Cuti Panjang*) dan `60` hari (*Batas Umur Permintaan*) secara utuh tanpa melakukan operasi tulis apa pun.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa
- `src/components/view/hr/workforce-planning/staffing-workloads-view.jsx`
- `src/components/view/hr/workforce-planning/workforce-planning-settings-detail-view.jsx`
- `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdStaffingWorkloadController.cs`

### 3.2 Berkas yang berubah
| Berkas | Perubahan |
| --- | --- |
| `src/app/hr/workforce-planning/staffing-workloads/page.jsx` | Pembaruan metadata menjadi `Analisa Beban Kerja`. |
| `src/app/hr/workforce-planning/staffing-workloads/create/page.jsx` | Rute penuh pembuatan angka beban baru. |
| `src/app/hr/workforce-planning/staffing-workloads/[id]/page.jsx` | Rute penuh ubah angka beban berdasarkan ID (`GET /staffing-workloads/{id}`). |
| `src/components/view/hr/workforce-planning/staffing-workloads-view.jsx` | Penghapusan `<ConfirmModal>`, judul `Analisa Beban Kerja`, tombol `+ Tambah Angka Beban`, kolom `Satuan / Basis`, serta navigasi ke `/create` dan `/[id]`. |
| `src/components/view/hr/workforce-planning/staffing-workload-form-view.jsx` | Komponen form penuh create/edit dengan independent lookup `unitSelect` & `positionSelect`, indikator jujur `WFP-008`, validasi rentang tanggal & angka `>= 0`, `beforeunload`, serta `ConfirmModal` hanya saat membuang perubahan `isDirty`. |
| `src/lib/services/hr/workforce-planning-service.js` | Penambahan `getStaffingWorkloadById(id, signal)`. |
| `src/components/view/hr/workforce-planning/workforce-planning-settings-detail-view.jsx` | Perapihan keterangan field `30`/`60` agar mudah dipahami dan defer `setLoading` pada `useEffect` (`0` warning ESLint). |

### 3.3 Kepatuhan arsitektur frontend
Mematuhi pemisahan form create/edit dari `ConfirmModal` ke halaman dedicated App Router (`staffing-workloads/create` dan `[id]`), menjaga regresi **Pengaturan Perencanaan** tetap tanpa modal (unit test `workforce-planning-settings.test.mjs` tetap lulus), dan tidak mengklaim kolom persisten satuan yang belum ada di DB (`HRD-DEC-060`).

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/hr/workforce-planning/workforce-planning-settings-detail-view.jsx`

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Daftar Analisa Beban Kerja | `Hero`, `DataFilter`, `DataTable`, `FilterDatePicker`, `ResourceFilterSelect`, `StatusBadge` | `REUSE` | Standar daftar HRD |
| Halaman Form Tambah/Ubah & Info Satuan | `Hero`, `HrPanel`, `BaseFormControl`, `BaseDateField`, `BaseInputField`, `BaseTextAreaField`, `.reasonBox` | `REUSE` | Menggantikan modal form `ConfirmModal` |
| Guard keluar halaman saat `isDirty` | `ConfirmModal` | `REUSE` | Dipakai khusus konfirmasi membuang perubahan belum tersimpan |

`UI GATE: PASS — 3 elemen REUSE, 0 COMPOSE, 0 komponen global NEW (disetujui instruksi UAT 30 November 2026)`

```text
$ node C:\Users\Admin\.gemini\config\rules\frontend\tools\check-css-usage.mjs <17 berkas jsx terkait>
OK — 17 berkas diperiksa, 0 temuan.
$ Select-String (CSS & JSX anti-regresi)
CSS anti-regression hits: 0
JSX raw-element/inline-style hits: 0
```

| Layar | Screenshot | Catatan perbandingan dengan referensi |
| --- | --- | --- |
| `/hr/workforce-planning/staffing-workloads` | `.../12-workloads-list.png` | Judul `Analisa Beban Kerja`, `1.500`, lencana jujur satuan |
| `/hr/workforce-planning/staffing-workloads/[id]` | `.../13-workloads-edit-page.png` | Form dua kolom penuh tanpa modal + kotak status `WFP-008` |
| `/hr/workforce-planning/settings/[hospitalSiteId]` | `.../14-settings-regression.png` | Regresi baca nilai `30` / `60` utuh |

---

## 4. State yang ditangani di layar
| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `Memuat angka beban...` pada daftar; `Memuat data angka beban kerja...` pada halaman `/[id]`. |
| Kosong | `Belum ada angka beban untuk periode ini.` (atau `Data jabatan tidak ditemukan` bila filter pencarian jabatan tidak cocok). |
| Gagal | Alert `variant="danger"` pada validasi field wajib, `periodEndDate < periodStartDate`, angka negatif, atau error dari API server. |
| Tanpa hak akses | Alert penolakan akses (`Anda tidak memiliki hak akses untuk menyimpan data Analisa Beban Kerja.`) saat izin `Create` / `Update` tidak tersedia; tombol `Simpan` / `Ubah` / `+ Tambah` tidak tampil di daftar. |

---

## 5. Endpoint yang dikonsumsi

#### `Corporate / Human Resource / Workforce Planning / Staffing Workload`
| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-workloads` | Daftar angka beban kerja per unit/jabatan/periode | `WorkforceStaffingWorkload : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-workloads/{id}` | Muat detail record untuk halaman edit `/[id]` | `WorkforceStaffingWorkload : Read` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/staffing-workloads` | Tambah angka beban kerja baru | `WorkforceStaffingWorkload : Create` |
| `PUT` | `/v1/corporate/human-resource/workforce-planning/staffing-workloads/{id}` | Perbarui angka beban kerja | `WorkforceStaffingWorkload : Update` |

#### `Corporate / Human Resource / Workforce Planning / Setting` (Regresi Baca)
| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/human-resource/workforce-planning/settings` | Pemeriksaan regresi nilai `30` / `60` tanpa mutasi | `WorkforcePlanningSetting : Read` |

---

## 6. Verifikasi
| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Strict ESLint + `--rule "no-undef: error"` + `check-css-usage.mjs` + `npm run build` | Lulus (`0` temuan, `977/977` halaman build) | `PASS` | Keluaran step `969` |
| Unit test `workforce-planning-settings.test.mjs` & `workforce-planning-uat-utils.test.mjs` | Lulus (`29/29` paket HR/WFP) | `PASS` | Keluaran step `969` |
| Chromium Headed `RT-WFP-014` (`LIVE_BE`) | Judul `Analisa Beban Kerja`, record `1.500` terbaca ulang di halaman edit `/[id]` tanpa modal, dropdown Jabatan terisi `25` opsi independen, status jujur `WFP-008` tampil | `PASS` (`LIVE_BE`) | `results.json`, screenshot `12`, `13` |
| Chromium Headed `RT-WFP-018` (`LIVE_BE`) | Halaman Pengaturan Perencanaan memuat `30` / `60` tanpa operasi tulis & tanpa regresi | `PASS` (`LIVE_BE`) | `results.json`, screenshot `14` |

Uji manual: `NOT REQUIRED`.  
**Tidak dijalankan:** Pengisian & penyimpanan kolom satuan DB terstruktur pada `WFP-008` (`BLOCKED` — menunggu izin migration backend) serta mutasi `POST`/`PUT` angka beban pada DB nyata (`A2`).

---

## 7. Acceptance criteria dan Definition of Done
| Kriteria | Status | Bukti |
| --- | --- | --- |
| Data `1500` Rawat Inap / 1–30 Nov 2026 terbaca ulang di daftar & form `/[id]` tanpa modal | Terpenuhi | `RT-WFP-014`, screenshot `12`, `13` |
| Dropdown Jabatan independen dari pilihan Unit | Terpenuhi (`25` opsi jabatan termuat di form edit) | `RT-WFP-014` |
| Kolom satuan beban kerja persisten di database (`WFP-008`) | Belum terpenuhi (`⛔ BLOCKED` — gerbang migration) | `FIN-WFP-UAT-BE-005`, UI tampilkan status jujur `Belum Terstruktur di DB` |
| Regresi Pengaturan Perencanaan `30` / `60` tetap utuh | Terpenuhi | `RT-WFP-018`, screenshot `14` |

---

## 8. Catatan penutup
| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Masalah yang diketahui | `WFP-008`: Kolom `WorkloadUnit` persisten belum ada di database (`IsWorkloadUnitVerified = false`). |
| Dependency backend | `FIN-WFP-UAT-BE-005` (`PARTIAL` — menunggu persetujuan skema migration untuk kolom satuan). |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Berkas `FE-004` sudah berada pada commit `fa7dcd91a` branch `HamzahV2`. |
| Langkah berikutnya | Bila pemilik menyetujui migration `WorkloadUnit` pada sesi berikutnya, tambahkan field input/dropdown satuan terstruktur pada `staffing-workload-form-view.jsx`. |
