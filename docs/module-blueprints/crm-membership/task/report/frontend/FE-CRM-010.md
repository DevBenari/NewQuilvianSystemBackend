# Laporan Perubahan Frontend — `FE-CRM-010`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-CRM-010` |
| Judul | Lapisan data rekap |
| Slice | `MVP-3`, `EPIC CRM-10` Rekap Iuran Membership |
| Roadmap | `roadmap/frontend-roadmap.md` bagian "Revisi 1b — `MVP-3` dan `MVP-4`", rincian `FE-CRM-010` |
| Trace | `FR-CRM-101`, `FR-CRM-106`, `FR-CRM-108`; `CRM-FE-006`; `CRM-DEC-036` s.d. `044`, `048`; `03-frontend-architecture.md` revisi 1b bagian 1b.3 dan 1b.4 |
| Contract version | API `v3`, `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Wewenang UI | Tidak ada. Task ini lapisan data saja, tanpa layar. Keputusan tampilan milik `FE-CRM-011` dan `FE-CRM-012` |
| Dependency | Kontrak API `v3` (terpenuhi). Endpoint backend `BE-CRM-031` dan `BE-CRM-032` **belum dibangun**, jadi seluruh bukti memakai tiruan `InstanceAxios` |
| Klasifikasi | `LIGHT`: 4 berkas baru + 1 baris registrasi store, tanpa layar, tanpa perubahan perilaku layar yang ada |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` (source dan uji). Lintas repository hanya laporan ini, roadmap, dan `requirement-traceability.md` modul `crm-membership` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `f1e568ec1` (branch `YogaV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `06e5707c` (branch `yoga`) |
| Tanggal | 2026-12-03 |
| Status | Selesai untuk lapisan data. Uji terhadap backend sungguhan menunggu `BE-CRM-031`/`032` dan dicakup `FE-CRM-012` |

---

## 1. Keadaan yang ditemukan di awal

- Belum ada kode frontend apa pun untuk Rekap Iuran Membership. Slice membership yang ada
  (`master-data-patient-membership-slice.jsx`) hanya melayani daftar, detail, dan aksi membership
  dengan izin `PatientMembership : Read` dan turunannya.
- Kontrak API `v3` sudah `approved`, tetapi keempat endpoint rekap masih berlabel
  **Rencana (belum tersedia)** di backend `06e5707c`. Controller belum memuat `fee-recap`.
- Bentuk `PagedResult<T>` backend diperiksa di `Responses/PagedResult.cs`: datar (`pageNumber`,
  `pageSize`, `totalData`, `totalPage`, `items`). Respons halaman lain yang membawa data tambahan
  menurunkannya sebagai subclass (misalnya `BillingDataPagedResponse : PagedResult<...>`), jadi
  `totals` diperkirakan sejajar dengan `items`.
- Pola unduhan berkas terbaru ada di layanan laporan Laboratorium
  (`lab-operational-report.service.js`): unduhan lewat service dengan `responseType: "blob"`,
  bukan Redux, dan nama berkas cadangan karena `Content-Disposition` tidak terbaca lintas origin.

---

## 2. Proses bisnis dari sisi pengguna

Task ini belum menghasilkan layar. Lapisan data ini akan dipakai halaman Rekap (`FE-CRM-012`)
dengan alur berikut:

1. Petugas CRM, supervisor, atau staf Finance yang memegang `PatientMembership : ReadFeeRecap`
   membuka halaman Rekap. Halaman memuat pilihan filter sekali (metadata).
2. Halaman meminta rekap dengan filter aktif. Contoh: Jenis = Baru, dasar Tanggal Daftar, 1–31
   Desember 2026. Tanggal dikirim `2026-12-01` dan `2026-12-31` tanpa jam, karena backend
   menafsirkannya sebagai tanggal kalender WIB.
3. Petugas membuka satu baris. Baru saat itu rincian pembayaran baris tersebut dimuat. Bila
   rincian gagal, hanya rincian itu yang menampilkan galat. Tabel tetap utuh.
4. Petugas menekan Unduh. Berkas Excel dibentuk backend dengan filter yang sama, tanpa paging,
   lalu disimpan dengan nama `rekap-iuran-membership_daftar_20261201-20261231.xlsx`.

Jalur tidak normal yang sudah disiapkan lapisan data:

- **Tanpa izin:** galat membawa kode `403`, sehingga halaman dapat menampilkan layar tidak berizin.
- **Filter tidak sah:** galat `400` membawa pesan backend apa adanya, misalnya "Rentang unduhan
  paling lama 366 hari." Pesan ini datang sebagai `Blob` pada unduhan dan dibaca sebagai teks.
- **Filter berganti cepat:** hanya respons permintaan terakhir yang dipakai. Contoh: petugas
  mengganti Jenis dari Baru ke Semua Jenis sebelum hasil Baru datang. Hasil Baru yang datang
  belakangan tidak menimpa hasil Semua Jenis.
- **Data basi:** rekap tidak disimpan lintas kunjungan. Halaman memanggil
  `resetPatientMembershipFeeRecapState` saat dibuka atau ditutup.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `AGENTS.md` frontend; `rules/frontend/frontend-architecture.md`, `test-policy.md`, `REPORT_TEMPLATE.md`
- `src/lib/state/slice/health-services/patient-management/master-data/master-data-patient-membership-slice.jsx`
- `src/lib/state/store.jsx`
- `src/lib/services/health-services/laboratory-management/lab-operational-report.service.js`
- `src/lib/hooks/health-services/laboratory-management/lab-operational-report-rules.js`
- `src/utils/corporate/accounting/accounting-download-utils.js`
- `src/utils/health-services/patient-management/master-data/patient-membership/*`
- `tests/unit/crm-membership-slice-admin-routes.test.mjs`
- Backend (baca saja): `PatientMembershipController.cs` (`[Tags]`, route), `Responses/PagedResult.cs`
- Blueprint: `contracts/api-contract.md` bagian `v3`, `03-frontend-architecture.md` revisi 1b, `roadmap/frontend-roadmap.md` revisi 1b

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/patient-management/master-data/patient-membership-fee-recap-constants.jsx` | **Baru.** Endpoint `.../admin/fee-recap`, nilai dasar tanggal dan jenis, daftar ruas query kontrak, awalan dan bagian nama berkas (`daftar`/`lunas`), pesan cadangan |
| `src/utils/health-services/patient-management/master-data/patient-membership/patient-membership-fee-recap-utils.js` | **Baru.** Fungsi murni: tanggal polos, bulan berjalan WIB, parameter query, nama berkas cadangan, normalisasi halaman + total, metadata, rincian, payload galat ber-kode HTTP, pembaca pesan galat `Blob` |
| `src/lib/state/slice/health-services/patient-management/master-data/master-data-patient-membership-fee-recap-slice.jsx` | **Baru.** Thunk metadata, rekap, dan rincian; state rincian per membership; penjaga `requestId`; aksi reset; selector |
| `src/lib/services/health-services/patient-management/patient-membership-fee-recap.service.js` | **Baru.** `downloadPatientMembershipFeeRecap`: `GET .../export` dengan `responseType: "blob"`, filter tanpa paging, mengembalikan `{ blob, fileName }` |
| `src/lib/state/store.jsx` | Registrasi reducer `masterDataPatientMembershipFeeRecap` |
| `tests/unit/crm-membership-fee-recap-data.test.mjs` | **Baru.** 9 uji unit |

### 3.3 Kepatuhan arsitektur frontend

- Alur `constants → utils → slice/service → InstanceAxios` dipatuhi. Belum ada hook, view, atau
  route di task ini.
- **Slice terpisah**, bukan menambah slice membership: izin rekap berbeda (`ReadFeeRecap`) dan
  datanya tidak dibagi dengan daftar membership. Aturan "hindari satu slice raksasa untuk domain
  yang tidak saling bergantung" dipatuhi.
- **Unduhan di service**, bukan thunk: isinya `Blob` yang tidak serializable dan tidak boleh
  disimpan di Redux. Polanya sama dengan layanan laporan Laboratorium. Roadmap menyebut "thunk
  ... dan unduh". Metadata, rekap, dan rincian memang thunk; unduhan sengaja service karena alasan
  di atas.
- Signal pembatalan diteruskan ke `InstanceAxios` di ketiga thunk.
- **Utang teknis dicatat, tidak diperbaiki:** pembaca pesan galat `Blob` dan penyimpan berkas
  sudah ada dalam beberapa salinan per domain (Akuntansi, HR, Laboratorium). Task ini menambah satu
  pembaca untuk domain membership, karena belum ada versi di `src/utils/shared` dan memindahkannya
  di luar cakupan.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `NOT APPLICABLE` di task ini (tanpa layar). Disediakan `recapLoading`, `metadataLoading`, dan `loading` per rincian untuk `FE-CRM-012` |
| Kosong | `NOT APPLICABLE` di task ini. Halaman kosong ditandai `items` kosong dan `totals.rowCount = 0` |
| Gagal | `NOT APPLICABLE` di task ini. Disediakan `{ message, status }` dengan pesan backend apa adanya |
| Tanpa hak akses | `NOT APPLICABLE` di task ini. Disediakan `status: 403` pada galat |

---

## 5. Endpoint yang dikonsumsi

Seluruh endpoint di bawah berstatus **Rencana (belum tersedia)** di backend `06e5707c`.

#### Health Services / Patient Management / Master Data / Patient Membership

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/filters/metadata` | Pilihan filter dan nilai bawaannya | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap` | Rekap per halaman beserta total seluruh baris | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/{membershipId}/payments` | Rincian pembayaran satu pendaftaran | `PatientMembership : ReadFeeRecap` |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/export` | Unduh Excel sesuai filter, tanpa paging | `PatientMembership : ReadFeeRecap` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/crm-membership-fee-recap-data.test.mjs` | 9 dari 9 lulus | `PASS` | Keluaran perintah |
| Kontrol negatif: penjaga `requestId` dicabut sementara | Uji "respons permintaan lama tidak menimpa filter terbaru" gagal, lalu lulus lagi setelah berkas dipulihkan | `PASS` | Keluaran perintah (8 lulus / 1 gagal, lalu 9 lulus) |
| `npx eslint` atas 6 berkas yang berubah | Tanpa error dan tanpa warning | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Tanpa error | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/` | 6.121 uji, 5.962 lulus, 159 gagal. Jumlah gagal sama dengan baseline 2 Des (159), seluruhnya di luar berkas task ini | `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |
| `FE-CRM-002: menu menunjuk halaman yang ada dan dijaga izin PatientMembership` (bagian dari 159) | Gagal karena regex uji tidak cocok dengan format `menu-items.jsx` sekarang (`pathname` di baris baru). `menu-items.jsx` tidak diubah task ini | `EXISTING / ENVIRONMENT ISSUE` | Keluaran uji |
| `npm run build` | Berhasil, termasuk `postbuild` standalone. Tanpa error dan tanpa warning | `PASS` | Keluaran perintah (`exit=0`, langkah `prepare-standalone` selesai) |

AUTOMATED TEST: npm run test:unit — FAIL (159 gagal sama dengan baseline, di luar task ini; 9 uji baru lulus)

Uji manual: `NOT FEASIBLE`. Task ini tidak punya kontrol interaktif maupun layar, dan keempat
endpoint belum ada di backend (`BE-CRM-031`, `BE-CRM-032` belum dibangun). Verifikasi interaktif
dilakukan di `FE-CRM-012` terhadap backend lokal.

**Tidak dijalankan:** E2E (`NOT RUN`, tanpa layar); uji terhadap backend sungguhan (`NOT RUN`,
endpoint belum ada).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Parameter filter terkirim apa adanya, tanggal tanpa jam | Terpenuhi | Uji "tanggal dikirim yyyy-MM-dd tanpa jam", "parameter rekap hanya ruas kontrak", "thunk memanggil tiga endpoint rekap" |
| (2) Nama berkas cadangan sesuai format untuk kedua dasar tanggal | Terpenuhi | Uji "nama berkas cadangan mengikuti format server" (`daftar`, `lunas`, nilai enum `2`, bawaan bulan berjalan WIB termasuk pergantian bulan dan 29 Februari) |
| (3) Gagal 400 unduhan meneruskan pesan backend | Terpenuhi | Uji "galat 400 unduhan (Blob) meneruskan pesan backend apa adanya" |
| DoD: kriteria terbukti dan laporan task tertulis | Terpenuhi | Laporan ini |
| Bukti terhadap backend sungguhan | **Belum** | Menunggu `BE-CRM-031`/`032`. Dicakup `FE-CRM-012` |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | Uji `FE-CRM-002` gagal karena regex usang terhadap format `menu-items.jsx`. Dibiarkan karena di luar task ini. Akan tersentuh `FE-CRM-011` yang mengubah menu yang sama |
| Dependency backend | `BE-CRM-031` (metadata, rekap, rincian) dan `BE-CRM-032` (unduh) belum dibangun. Bentuk `totals` diasumsikan sejajar dengan `items` sesuai pola `PagedResult` turunan. Normalisasi juga menerima bentuk berbungkus, jadi tidak rapuh bila backend memilih bentuk lain |
| Perubahan sampingan | `NONE`. Mutasi uji pada slice dipulihkan dari salinan sebelum validasi penuh |
| Interupsi | `NONE` |
| Status Git | `M src/lib/state/store.jsx`; `??` 5 berkas baru: konstanta, utilitas, slice, service, dan uji `crm-membership-fee-recap-data.test.mjs`. Tidak di-commit |
| Langkah berikutnya | `FE-CRM-011` (menu Rekap), atau `BE-CRM-030` setelah butir F `CRM-DECREQ-002` terkirim |
