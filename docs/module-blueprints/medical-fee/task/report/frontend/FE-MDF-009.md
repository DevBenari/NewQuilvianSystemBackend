# Laporan Perubahan Frontend — `FE-MDF-009`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-MDF-009` |
| Judul | Penerima jasa tahu cara jasanya dibayar |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/02-frontend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J05`; `MDF-DES-027`; `MDF-API-1.2` (Service Fees: `paymentRoute`, `paymentRouteReason`, `payrollRunNumber`); layar 9.2 Jasa Saya (`03-frontend-architecture.md` bagian 9) |
| Contract version | `MDF-API-1.2` — `approved` 3 Desember 2026 |
| Wewenang UI | Teks kolom mengikuti skema layar 9.2. Rupa (warna lencana, letak kolom) `DEV_DISCRETION` |
| Dependency | `BE-MDF-025` 🟡 (build lulus, verifikasi kontrak belum) |
| Klasifikasi | `LIGHT` — skor 3: berkas diubah 5 (1), memakai kontrak yang ada (1), satu halaman (1); logika, database, keamanan 0 |
| Task mode | `FRONTEND` (perintah pemilik: "lanjutkan FE-MDF-009 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, ditambah laporan ini dan tanda status roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `d9baae9bd` (branch `yasmina`) |
| Commit backend yang dijadikan rujukan | `7bca159b` (branch `Yasmina`, ditambah perubahan `BE-MDF-020`..`025` yang belum di-commit) |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; kriteria terpetakan ke source; lint 0 masalah; test unit Jasa Saya 9/9 (garis dasar 5/5); pemeriksa CSS 0 temuan baru; `npm run build` dijalankan pemilik 3 Desember 2026 dan berhasil. Tampilan **belum dilihat di peramban** (`VISUAL CHECK: NOT FEASIBLE`) |

---

## 1. Keadaan yang ditemukan di awal

- Halaman Jasa Saya (`/health-services/medical-fee/my-fees`) memakai `GET /service-fees` yang sama dengan petugas.
  Sejak `BE-MDF-025` respons itu membawa jalur bayar dan nomor run gaji, tetapi layar belum menampilkannya.
- View ini juga mengirim `renderCell`, `actions`, dan props `config`/`data` ke `DataTable`/`SummaryGrid`, yang tidak
  dikenal kedua komponen itu (lihat bagian 8).

## 2. Proses bisnis dari sisi pengguna

**Pelaku:** dokter atau tenaga kesehatan yang membuka Jasa Saya. Backend hanya mengirim hasil jasa miliknya sendiri.

**Contoh:** dr. Sari (pegawai), dr. Budi (mitra), dan dr. Dodi (pegawai yang profil payroll-nya belum dibuat HR)
membuka Jasa Saya sesudah periode Oktober 2027 disetujui 8 November.

| Penerima | Kolom "Cara Dibayar" | Catatan di bawahnya |
| --- | --- | --- |
| dr. Sari, sebelum run gaji dihitung | **Bersama gaji** | "Masuk pada run gaji berikutnya." |
| dr. Sari, sesudah run `NOV-2027` dihitung | **Bersama gaji (run NOV-2027)** | — |
| dr. Budi | **Oleh Finance** | — |
| dr. Dodi | **Ditahan — profil payroll belum aktif, hubungi HR** | "Pegawai per 31 Okt 2027; profil payroll belum aktif" |
| Penerima yang tidak ditemukan di data HR | **Ditahan — data HR belum lengkap, hubungi HR** | Alasan lengkap dari backend |
| Hasil jasa belum disetujui, atau data lama | "—" | — |

Aturan yang dipakai, berurutan:

1. **Nomor run gaji ada** → "Bersama gaji (run …)", **apa pun jalurnya.** Jasa yang semula "Ditahan" dapat diambil
   Payroll setelah profil payroll aktif, sedangkan jalurnya tetap tercatat `HELD` (`BE-MDF-025` delta D2). Contoh:
   dr. Dodi diberi profil payroll 20 November, lalu run `DES-2027` mengambil jasanya; kolomnya berubah menjadi
   "Bersama gaji (run DES-2027)".
2. **Jalur gaji tanpa run** → "Bersama gaji" dengan catatan menunggu run.
3. **Jalur Finance** → "Oleh Finance".
4. **Ditahan** → sebab diringkas dari alasan backend: "profil payroll belum aktif" bila alasan menyebutnya, selain itu
   "data HR belum lengkap". Alasan lengkap tetap tampil sebagai catatan.
5. **Tanpa jalur** → "—". Layar tidak menebak jalur.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `02-frontend-roadmap.md` (Revisi 6), `03-frontend-architecture.md` 9.2 | Kriteria dan teks kolom |
| `medical-fee-my-fees-view.jsx`, `use-medical-fee-my-fees.jsx`, `medical-fee-my-fees-constants.js`, `medical-fee-my-fees-utils.js` | Pola layar dan pemetaan baris |
| Backend `MedicalFeePaymentRouteResolver.cs` | Bunyi alasan `HELD` yang sebenarnya, sebagai dasar peringkasan sebab |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/medical-fee/my-fees/medical-fee-my-fees-constants.js` | `PAYMENT_METHOD_LABELS`, `PAYMENT_METHOD_HELD_CAUSES`; kolom `paymentMethod` ("Cara Dibayar") tepat sebelum Status Jasa |
| `src/utils/health-services/medical-fee/my-fees/medical-fee-my-fees-utils.js` | Fungsi murni `getPaymentMethodDisplay(item)`; memakai `PAYMENT_ROUTES` dan `PAYMENT_ROUTE_BADGE_STATUS` dari konstanta periode (`FE-MDF-007`) supaya kunci jalur tidak ditulis dua kali |
| `src/components/view/health-services/medical-fee/my-fees/medical-fee-my-fees-table-columns.jsx` (**baru**) | `buildMyFeesColumns(baseColumns)`: menempelkan `render` pada kolom `paymentMethod` |
| `src/components/view/health-services/medical-fee/my-fees/medical-fee-my-fees-view.jsx` | Tabel memakai `buildMyFeesColumns` |
| `tests/unit/medical-fee-my-fees.test.mjs` | Empat test baru |

Hook, slice, dan service tidak diubah: baris daftar sudah membawa field jalur dari respons apa adanya.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → columns → utils → constants` diikuti. Tidak ada request baru, tidak ada CSS Module baru, tidak ada
komponen baru. Peringkasan sebab `HELD` bergantung pada bunyi alasan backend (`MedicalFeePaymentRouteResolver`); bila
bunyinya kelak berubah, layar jatuh ke "data HR belum lengkap" dan alasan lengkap tetap tampil, jadi tidak ada
informasi yang hilang.

### 3.4 Gerbang tampilan

**Modul referensi visual:** kolom Jalur Bayar di Detail Periode (`FE-MDF-007`,
`medical-fee-period-service-fee-columns.jsx`)

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Lencana cara dibayar | `StatusBadge` `status` + `label`, `showIcon={false}` | `REUSE` | Kunci sah: `active` (gaji), `info` (Finance), `warning` (ditahan) |
| Catatan di bawah lencana | Kelas Bootstrap `text-muted small mt-1` | `REUSE` | Sama dengan kolom Jalur Bayar `FE-MDF-007` |
| Sel kolom | `DataTable` `column.render` | `REUSE` | Satu-satunya mekanisme render yang didukung `DataTable` |

`UI GATE: PASS — 3 elemen: REUSE 3, COMPOSE 0, EXTEND 0, WRAP 0, NEW 0`

Hasil pemeriksa dan grep anti-regresi, apa adanya:

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <view> <table-columns>
medical-fee-my-fees-view.jsx:57   PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
medical-fee-my-fees-view.jsx:110  PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
medical-fee-my-fees-view.jsx:146  PROP-TIDAK-SAH  StatusBadge variant ...
3 temuan pada 2 berkas.

$ (pemeriksa yang sama pada versi HEAD view, d9baae9bd)
HEAD:50, HEAD:103 BaseButton variant="outline-secondary"; HEAD:139 StatusBadge variant
3 temuan pada 1 berkas.

$ grep pola 3, 4, 5, 7, 8, 9, 10 dan warna/!important pada 33 baris baru (berkas kolom + diff view)
0 temuan untuk setiap pola
```

Ketiga temuan identik dengan versi HEAD (bergeser 7 baris). Berkas kolom baru dan baris baru: **0 temuan**.

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/health-services/medical-fee/my-fees` | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik meminta task dikerjakan tanpa build otomatis; dev server dan peramban
otomatis hanya dinyalakan atas permintaan pemilik. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tidak berubah: keadaan memuat `DataTable` |
| Kosong | Hasil jasa tanpa jalur: "—" pada kolom Cara Dibayar |
| Gagal | Tidak berubah: alur galat halaman yang sudah ada |
| Tanpa hak akses | Tidak berubah: `AccessDeniedGate` dan pembatasan data di backend (penerima hanya melihat miliknya) |

## 5. Endpoint yang dikonsumsi

Tidak ada pemanggilan baru; endpoint yang sudah dipakai kini dibaca field barunya.

#### Health Services / Medical Fee Management / Service Fees

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/medical-fee-management/service-fees` | `paymentRoute`, `paymentRouteReason`, `payrollRunNumber` untuk kolom Cara Dibayar | `MedicalFeeServiceFees : View`, dibatasi ke data milik penerima oleh backend |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 4 berkas source yang berubah | 0 masalah | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-my-fees.test.mjs` sebelum perubahan | 5/5 | `PASS` | Garis dasar |
| Perintah yang sama sesudah perubahan | 9/9 (4 test baru) | `PASS` | Keluaran perintah |
| Test terkait: `medical-fee-period`, `-finance-handoff`, `-unresolved-fix-mapping`, `-verification-adjustments` | 13, 13, 21, 9 lulus; 0 gagal | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | 0 temuan baru; 3 temuan lama identik dengan HEAD | `EXISTING / ENVIRONMENT ISSUE` (temuan lama) | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| `npm run build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil; keluaran tidak dilampirkan, jadi jumlah warning tidak tercatat |
| `npm run test:unit` (seluruh suite) | Tidak dijalankan | `NOT RUN` | Pola glob gagal di Windows/Node 20; diganti menjalankan berkas terkait satu per satu |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Instruksi pemilik |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-my-fees.test.mjs — PASS (9/9)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan atas instruksi pemilik. Panduan uji manual:

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Masuk sebagai dokter pegawai pada periode yang sudah disetujui | "Bersama gaji" dengan catatan menunggu run |
| M2 | Masuk sebagai dokter mitra | "Oleh Finance" |
| M3 | Masuk sebagai pegawai tanpa profil payroll | "Ditahan — profil payroll belum aktif, hubungi HR" beserta alasan lengkap |
| M4 | Buka hasil jasa periode yang belum disetujui | "—" |
| M5 | Sesudah `PAY-BE-25`: hitung run gaji yang mengambil jasa itu | "Bersama gaji (run …)" |

**Tidak dijalankan:** seluruh suite unit test dan pemeriksaan tampilan — alasannya di atas. Build dijalankan pemilik sendiri, bukan agent.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Kolom Cara Dibayar: "Bersama gaji (run …)", "Oleh Finance", "Ditahan — profil payroll belum aktif, hubungi HR" | Terpenuhi di source | `getPaymentMethodDisplay` + `buildMyFeesColumns`; test 7–9 |
| DoD: kriteria terbukti | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M5. M5 baru dapat dibuktikan sesudah `PAY-BE-25` |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 6) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui — tingkat tinggi, sudah ada sebelum task ini | **Tombol Lihat Rincian Tindakan dan Riwayat Koreksi tidak pernah tampil** di Jasa Saya: view mengirim `actions` ke `DataTable`, yang tidak membaca prop itu. Penerima jasa tidak dapat melihat "dari mana angkanya". Kolom Status Jasa juga tampil sebagai kode status mentah karena `renderCell` tidak dibaca |
| Masalah yang diketahui — tingkat sedang, sudah ada sebelum task ini | **Kartu ringkasan kosong.** `SummaryGrid` dipanggil dengan `config` dan `data`, padahal komponen itu hanya membaca `items`; akibatnya tampil "Ringkasan tidak tersedia." |
| Saran | Masukkan Jasa Saya ke task perbaikan yang sama dengan Detail Periode dan Penyerahan ke Finance (aksi baris lewat `RowActionMenu` di `column.render`, status lewat `column.render`, `SummaryGrid items`) |
| Dependency backend | `BE-MDF-025` lulus build, verifikasi kontrak belum. Nomor run baru terisi sesudah Payroll mengambil jasa ke run (`PAY-BE-25`) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Task ini: `M` constants, utils, view, test Jasa Saya; `??` berkas kolom baru. Perubahan `FE-MDF-007`/`008` dan pekerjaan pemilik lainnya tidak disentuh. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik; tersisa uji manual M1–M4 — bila sesuai, `FE-MDF-009` dapat naik ke ✅ (M5 sesudah `PAY-BE-25`). (2) Task perbaikan aksi baris untuk tiga layar Medical Fee. (3) Payroll `PAY-BE-25`..`27` |
