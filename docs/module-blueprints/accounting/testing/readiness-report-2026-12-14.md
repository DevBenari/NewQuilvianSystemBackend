# Accounting — Laporan Kesiapan End-to-End, 14 Desember 2026

| Field | Nilai |
|---|---|
| `blueprint_id` | `ACC-BP-001` |
| Revision manifest | `29` (`blueprint-manifest.md`, 10 Desember 2026). Kepala manifest masih menulis `last_verified_at: 2026-09-07` dan `MODULE-STATUS.md` masih menulis revision `11` — lihat D-3 |
| Status blueprint | `approved` |
| Bentuk blueprint | `SINGLE` — satu verdict |
| Revision decision log | `00-interview-decisions.md` revision `31` (`ACC-DEC-001`..`313`) |
| Contract version berlaku | `ACC-API-0.27`, `ACC-STATE-0.11`, `ACC-VALIDATION-0.22`, `ACC-PERMISSION-0.18`, `ACC-INTEGRATION-0.5`, `ACC-XMOD-0.9` |
| Roadmap | MVP backend (15 kartu), MVP frontend (11), Phase 2 backend (35), Phase 2 frontend (19), finishing backend revisi 12 (26), finishing frontend revisi 12 (24) — **130 kartu** |
| Backend source SHA | `ba7b30e68838dc42b798b711f07b740db25904f4`, branch `rizkiG` — merge `QuilvianIntegrationBackend` oleh Rizki 14 Desember 2026 08.54 WIB (PR #422). Working tree bersih; 1 commit di depan, 0 di belakang `origin/QuilvianIntegrationBackend` |
| Frontend source SHA | `26abb332b393233afcffcae734ec85c745b05a2d`, branch `RizkiV2` — merge integration 11 Desember 2026. Working tree bersih; 7 commit di belakang `origin/QuilvianIntegrationFrontend`, tidak satu pun menyentuh Accounting |
| Sifat audit | **Hanya membaca.** Nol source diubah, nol build, nol server dinyalakan (backend sedang mati saat audit), nol query database. Pemeriksaan yang dijalankan hanya membaca: QBE `Strict`, `eslint`, `git merge-tree`/`diff`, dan skrip penghitung di folder scratchpad |
| Menggantikan | [`readiness-report-2026-09-29.md`](readiness-report-2026-09-29.md). Laporan lama tidak dihapus |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |

---

## 1. Verdict

# `READY_WITH_CONDITIONS`

**Pekerjaan development Accounting tuntas dan tidak ada cacat yang diketahui di jalur utamanya.**
Sejak audit 29 September, tiga penghalang lama ditutup: dua cacat kode (G-01, G-02) dan pekerjaan
yang belum masuk integration (G-07). Lalu 50 kartu finishing (`FIN-1`..`FIN-14`) dibangun dan diuji
satu per satu.

Yang tersisa adalah delapan syarat. Semuanya punya pemilik yang jelas, dan hanya satu yang
menyentuh berkas backend: K-5, satu bagian konfigurasi tanpa kode baru. Hampir semuanya bukan
pekerjaan developer: memberi hak akses, menyusun bagan akun sah, menyelesaikan gerbang cutover
bersama Finance, dan menjalankan UAT.

**Apa arti verdict ini, dan apa yang tidak.**

| Boleh dikatakan | Tidak boleh dikatakan |
|---|---|
| Kode Accounting siap diserahkan ke tim UAT | UAT sudah lulus — UAT belum dijalankan untuk task mana pun (K-4) |
| Setiap endpoint berpenjaga hak dan setiap layar punya rute | Pengguna sudah bisa bekerja — hak belum dicentang untuk peran mana pun (K-1) |
| Laporan keuangan menghitung dengan benar pada data uji | Laporan siap dipakai untuk pembukuan sungguhan — bagan akun di DB dev adalah akun uji (`UJI Utang PPh 21`, dan sejenisnya), bukan bagan akun sah (K-2) |

**Contoh.** Staf pajak dengan peran "Staf Akuntansi" membuka menu Transaksi & Rekonsiliasi Pajak
besok pagi. Butir menunya tidak muncul, karena hak `GeneralLedger : ReadTaxTransaction` belum
dicentang di pasangan Departemen × Jabatan mana pun (`F142`: 0 dari 31 pasangan). Kodenya
benar; yang belum ada adalah pemberian hak oleh admin. Itulah jenis syarat yang tersisa.

### Kenapa bukan `NOT_READY` lagi

Audit 29 September memberi `NOT_READY` karena G-01: draft jurnal dari kejadian Finance tidak dapat
diajukan bila menyentuh Kas Kasir. Itu cacat kode di jalur utama, tanpa jalan keluar bagi petugas.
G-01 ditutup `BE-ACC-P2-034` pada hari yang sama. Audit ini tidak menemukan cacat sejenis:

- 148 endpoint berpenjaga hak dengan nama yang cocok;
- QBE `Strict` atas 194 berkas lulus;
- `eslint` atas 249 berkas tanpa galat;
- setiap kartu finishing punya bukti uji mentah.

### Kenapa bukan `READY`

`READY` menuntut konfigurasi dan skenario acceptance sudah terbukti. Konfigurasi penjadwal belum
diisi (K-5), hak belum diberikan (K-1), dan UAT belum dijalankan (K-4).

---

## 2. Yang berubah sejak 29 September

| Hal | Keadaan 29 September | Keadaan 14 Desember |
|---|---|---|
| G-01 draft kejadian tidak dapat diajukan | Terbuka | Ditutup `BE-ACC-P2-034` (29 September sore) |
| G-02 kalimat Neraca Saldo hilang | Terbuka | Ditutup `FE-ACC-009` (29 September sore) |
| G-07 pekerjaan belum di integration | Terbuka | Ditutup; seluruh pekerjaan sampai `FE-ACC-FIN-008-07` sudah di integration (backend `df433947`, frontend `7b4c4acb9` terbukti leluhur integration) |
| Roadmap finishing | Belum ada | 50 kartu: backend 26, frontend 24, semuanya ✅ beserta laporan |
| Akun sistem penjadwal di platform | Tidak ada | **Baru:** `SystemSchedulerAccountSeeder` membuat akun `sistem.penjadwal` (`5ce0a771-0000-4000-8000-000000000001`) saat aplikasi menyala; dipakai penjadwal absensi HR. Ini membuka jalan menutup K-5 tanpa kode |
| Antarmuka pajak Finance | Belum ada | Berkas interface Accounting di integration (`1836002d`). Finance membangun `FinanceTaxTransactionSource` dan `FinanceTaxDepositSource` di branch `Yasmina` (🟡, build lulus 11 Desember, belum diuji, belum di integration) |

---

## 3. Kemajuan development, dipisah dari kesiapan

Angka di bagian ini mengukur **seberapa lengkap kode dibangun**, bukan seberapa siap modul dipakai.

| Roadmap | Kartu | Laporan task ada | Ditandai selesai | Grafik dependency |
|---|---:|---:|---:|---|
| MVP backend | 15 | 15 | 15 (kosakata lama `DONE`) | Tidak ada — D-4 |
| MVP frontend | 11 | 11 | 11 (`IMPLEMENTED`; hanya `FE-ACC-009` bertanda ✅) | Tidak ada — D-4 |
| Phase 2 backend | 35 | 35 | 35 ✅ | Ada (7 grafik); tidak berubah sejak audit 29 September |
| Phase 2 frontend | 19 | 19 | 19 ✅ | Ada (8 grafik); tidak berubah sejak audit 29 September |
| Finishing backend | 26 | 26 | 26 ✅ | Ada; 30 panah antar-task = 30 entri `Dependency`; 26 node task ✅ berkelas `selesai` |
| Finishing frontend | 24 | 24 | 24 ✅ | Ada; 51 panah = 51 entri `Dependency`; 24 node task ✅, 25 node cermin backend ✅ berkelas `luar` |
| **Jumlah** | **130** | **130** | **130** | |

**Kemajuan development: 130 dari 130 kartu (100%).**

---

## 4. Papan skor kesiapan

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
|---|---:|---:|---|---|
| Fondasi — keputusan, desain, kontrak, roadmap, traceability | 15 | 85 | 130/130 laporan; traceability finishing 120 dari 122 baris FR ✅; grafik finishing konsisten | D-1..D-6 dokumentasi usang |
| Backend | 25 | 90 | 15 controller, 148 endpoint, 59 pasangan hak, 0 tidak cocok, 0 peran ditulis mati (`grep IsInRole`/`UserType`: nol); QBE `Strict` 194 berkas `PASS` 0 temuan; 31 berkas memakai `AccountingLegalEntityGuard`; merge 14 Desember mengubah 0 berkas Accounting; snapshot EF 36 tabel `Acc` sebelum dan sesudah merge | Build sesudah merge belum dijalankan (K-8) |
| Frontend | 20 | 95 | 24 butir menu `/corporate/accounting/*` = 24 folder rute, cocok satu-satu; `eslint` 249 berkas 0 galat, 8 peringatan; 7 commit integration yang belum ditarik tidak menyentuh Accounting | — |
| Integrasi dan runtime | 20 | 35 | Kotak masuk kejadian dan rekonsiliasi subledger berdiri sejak Phase 2; interface pajak terbit | K-1 hak, K-2 bagan akun, K-3 cutover Finance, K-5 konfigurasi, K-6 sumber pajak |
| Verifikasi | 20 | 55 | 35 folder bukti uji berisi JSON dan PNG mentah; hitungan status per berkas cocok dengan laporan (lihat bagian 5) | UAT 0 task (K-4); `F144`..`F152` hanya `SOURCE VERIFIED`; bukti uji tidak di git (R-1) |
| **Tertimbang** | **100** | **72** | | |

Rumus: 15 × 85 + 25 × 90 + 20 × 95 + 20 × 35 + 20 × 55 = 7.225 → 72,25%. Skor ini penilaian
auditor atas bukti di kolom keempat, bukan hasil alat ukur.

---

## 5. Pemeriksaan yang dijalankan audit ini

| Pemeriksaan | Hasil | Bukti |
|---|---|---|
| Laporan task untuk setiap kartu | 130 dari 130 | Skrip pencocok ID kartu dengan berkas di `task/report/backend` dan `task/report/frontend` |
| Grafik dependency finishing lawan kolom `Dependency` | Backend 30 = 30; frontend 51 = 51; nol panah yang hanya di salah satu sisi | Skrip pembanding panah `mermaid` dan tabel |
| Penjaga hak endpoint | 148 endpoint di 15 controller; argumen ke-1 `[AccessPermission]` = `ControllerName`, argumen ke-2 = `[AccessAction]` pada semuanya | Skrip pemindai atribut |
| Peran yang ditulis mati | Nol (`IsInRole`, `UserType ==`) | `grep` atas `Areas/Corporate/AccountingManagement` |
| QBE `Strict` atas seluruh berkas Accounting | 194 berkas, `VIOLATION 0`, `REVIEW 0`, `INFO 0`, `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| `eslint` frontend Accounting | 249 berkas, 0 galat, 8 peringatan | `npx eslint` atas enam folder Accounting |
| Menu lawan rute frontend | 24 = 24, cocok satu-satu | `menu-items.jsx` lawan `src/app/corporate/accounting/*/page.jsx` |
| Dampak merge 14 Desember | 0 berkas Accounting berubah; `Program.cs` +24/−7 milik modul lain; snapshot 1.150 → 1.173 tabel, tabel `Acc` 36 → 36 | `git diff ba7b30e6^1 ba7b30e6` |
| Lima migration baru dari integration | Tidak satu pun menyentuh tabel `Acc`. `20261210060000_RemoveMedicalEquipmentAndUsageTables` menghapus `MstMedicalEquipment`, `CliEquipmentUsage`, `CliEquipmentUsageRevision`, dan kolom `MstTariff.MedicalEquipmentId` | Ringkasan operasi `Up` per migration |
| Bukti uji mentah lawan klaim laporan | Semua status bukan `PASS` di JSON punya jalan ulang atau penilaian ulang yang tercatat di laporannya. Contoh: `fe-008-07` L17 `FAIL` di `01-uji-layar.json`, lalu `01b-nilai-ulang-l17.json` memuat lima temuan lulus; `fin-028-03` tiga `FAIL` di jalan 1, lalu `01b-uji-ulang.json` 10/10 | Skrip penghitung status di `test-with-agy/accounting/` |
| Konfigurasi `Accounting` di appsettings | Tidak ada bagian `Accounting` di `appsettings.json` maupun `appsettings.Development.json` | `grep` |

---

## 6. Syarat, diurutkan menurut dampak

### K-1 — Hak akses belum diberikan ke peran mana pun · **Tinggi · operasional**

**Masalahnya.** Hak ditentukan admin lewat layar Pengaturan → Manajemen Role → Akses Role, bukan
oleh kode. Kode sudah menyediakan 59 pasangan hak. Yang belum ada adalah centangnya.

| Hak | Bukti belum dipegang |
|---|---|
| `GeneralLedger : ReadTaxTransaction` | `F142` 10 Desember: 0 dari 31 pasangan Departemen × Jabatan |
| `Journal : ApproveLevel2/3`, `Budget : ApproveLevel2/3`, `AccountingPeriod : ApproveLevel2/3` | Laporan `BE-ACC-FIN-004-02` dan `028-*`: hanya akun uji Tk2/Tk3 yang pernah memegangnya, lalu dicabut |
| `JournalApprovalRule : *` | Laporan `FE-ACC-FIN-004-01`: belum ada peran pemegang |
| Tujuh peran `ACC-DEC-055` (termasuk Accounting Director pemegang `AccountingPeriod : Approve`) | Belum terbukti ada sejak audit 29 September (G-04) |

**Contoh.** Jurnal Rp 250.000.000 berambang tiga tingkat. Penyetuju tingkat 1 menyetujuinya, lalu
jurnal menunggu tingkat 2. Tanpa satu pun peran pemegang `Journal : ApproveLevel2`, jurnal itu
tertahan selamanya.

**Pemilik:** admin sistem, atas arahan Rizki. **Mitigasi:** centang menurut
`contracts/permission-audit-matrix.md` (`ACC-PERMISSION-0.18`), lalu jalankan query baca-saja di
laporan 29 September bagian G-04 dengan daftar Resource ditambah `Budget`, `CostAllocation`, dan
`JournalApprovalRule`.

### K-2 — Bagan akun sah dan aturan posting belum disusun (`ACC-TD-022`) · **Tinggi · data**

**Masalahnya.** Akun di DB dev adalah akun uji. Laporan keuangan, anggaran, alokasi biaya, dan
rekonsiliasi pajak semuanya bergantung pada bagan akun, termasuk tanda klasifikasi (FIN-001),
tanda Jenis Pajak (008-06), dan peta pusat laba (003). Gerbang cutover G2 menunggu butir ini.

**Pemilik:** pemilik proses akuntansi bersama Rizki. **Mitigasi:** tidak ada pengganti. Sampai
ini selesai, Accounting hanya dapat dipakai untuk UAT dengan data uji.

### K-3 — Gerbang cutover Finance G2–G6 masih terbuka · **Tinggi · integrasi**

Keadaan terakhir yang tercatat (`ACC-XMOD-0.9` bagian 13, per 5 Oktober 2026):

| Gerbang | Keadaan |
|---|---|
| G1 kotak masuk | Development selesai; UAT belum |
| G2 bagan akun sah dan aturan posting | `OPEN` — sama dengan K-2 |
| G3 akun layanan | Mekanisme terbuka |
| G4 pengirim Finance | Bersyarat |
| G5 saldo awal manual | Bergantung G2 |
| G6 kode deposit/refund/selisih kas dan penegakan shift kasir (`FR-P2-038`) | Terbuka |

**Dampak.** Selama gerbang terbuka, kejadian keuangan dari Finance tidak dikirim. Jurnal tetap dapat
dibuat manual. **Pemilik:** Rizki, Yasmin, Platform. **Mitigasi:** pembukuan manual sampai
cutover; tanggal cutover diputuskan bersama saat gerbang terakhir lolos (`ACC-DEC-089`, `090`).

### K-4 — UAT belum dijalankan; matriks acceptance belum siap diserahkan · **Tinggi · verifikasi**

**Masalahnya.** UAT milik tim terpisah, dan tidak satu task pun pernah diuji tim itu. Matriks
`acceptance-test-matrix.md` menampung skenario finishing per amandemen (bagian 4–14, masing-masing
`approved`), tetapi kepalanya masih `ACC-TEST-0.1` `draft` bercakupan MVP. Skenario `UAT-P2-*`
masih hanya ada di `04-prd-to-mvp.md` (G-09 lama).

**Pemilik:** Rizki → tim UAT. **Mitigasi:** serahkan matriks berkolom bukti, urut per menu, beserta
akun uji per peran (K-1).

### K-5 — Konfigurasi penjadwal Accounting belum diisi · **Sedang · operasional**

**Masalahnya.** Tidak ada bagian `Accounting` di appsettings, sehingga nilai bawaan kode yang
berlaku:

| Pengaturan | Nilai berlaku | Akibat |
|---|---|---|
| `Accounting:AccountingEventScheduler:Enabled` | `true` (bawaan) | Penjadwal kejadian berjalan tiap 30 detik di proses worker |
| `Accounting:AccountingEventScheduler:SystemActorUserId` | kosong | Coba ulang otomatis dan pengesahan "Langsung Disahkan" tercatat atas nama `Guid.Empty` (`AccAccountingEventService` baris 655) |
| `Accounting:RecurringJournalScheduler:Enabled` | `false` | Jurnal berulang hanya terbit lewat tombol Terbitkan |
| `Accounting:RecurringJournalScheduler:SystemActorUserId` | kosong | Bila dinyalakan, draft terbit atas nama `Guid.Empty` |

**Contoh.** Kejadian pembayaran pasien gagal karena periodenya terkunci, lalu dicoba ulang otomatis
pukul 02.00 dan berhasil disahkan. Riwayat jurnalnya menulis pengesah
`00000000-0000-0000-0000-000000000000`. Auditor tidak dapat membedakan apakah itu sistem atau
data rusak.

**Pemilik:** Rizki. **Mitigasi yang kini tersedia:** isi kedua `SystemActorUserId` dengan akun
platform `sistem.penjadwal` (`5ce0a771-0000-4000-8000-000000000001`), yang sudah dipakai penjadwal
absensi HR, lalu putuskan `RecurringJournalScheduler:Enabled`. Ini perubahan konfigurasi, tanpa kode
dan tanpa `Program.cs`.

### K-6 — Rekonsiliasi pajak belum pernah membaca sumber sungguhan · **Sedang · integrasi**

**Masalahnya.** `F144`..`F152` (tautan jurnal, pembalik/pengganti, status setor, penyamaran,
sumber gagal/lambat, baris tidak sah) hanya `SOURCE VERIFIED` di `BE-ACC-FIN-008-07`, sesuai kartu
(`ACC-DEC-266`). Sumber Finance sudah dibangun di `Yasmina` tetapi belum di integration. Payroll dan
Billing belum punya sumber.

**Dampak terbatas:** hanya layar Transaksi & Rekonsiliasi Pajak. Selama sumber belum terdaftar,
layar itu menampilkan "Belum menyediakan antarmuka", bukan nol (`F136-a`). **Pemilik:** Yasmin
(merge Finance), Rizki bersama Yasmin (uji ulang). **Mitigasi:** surat
[`evidence/25`](../evidence/25-kabar-berkas-interface-pajak-siap-untuk-finance.md) bagian 7–8 sudah
memuat cara uji ulang.

### K-7 — Penyaringan badan hukum per pengguna belum ada (`ACC-TD-002`) · **Tinggi menurut register, terbatas dalam praktik · keamanan**

**Masalahnya.** Pengguna yang memegang hak suatu menu dapat membaca semua badan hukum. Accounting
sudah memeriksa badan hukum ada dan aktif (31 berkas memakai `AccountingLegalEntityGuard`), tetapi
belum memeriksa apakah pengguna itu berhak atas badan hukum tersebut.

**Kenapa terbatas.** Rumah sakit menjalankan satu badan hukum utama. Dua badan hukum lain di master
kosong (`ACC-TD-010`). **Pemilik:** Security/Platform. **Mitigasi:** tetap satu badan hukum aktif
sampai platform menyediakan penyaringan per pengguna.

### K-8 — Build dan migration sesudah merge 14 Desember · **Operasional · Rizki**

Merge membawa lima migration modul lain yang perlu diterapkan sebelum backend dinyalakan dari
`ba7b30e6`. Tidak satu pun menyentuh tabel Accounting, tetapi
`20261210060000_RemoveMedicalEquipmentAndUsageTables` **menghapus tiga tabel** dan satu kolom
`MstTariff`. Periksa isinya bersama pemilik modul itu sebelum `database update`.

```bash
dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false
```

### Gap dokumentasi — **Rendah**, tidak menahan verdict

| # | Gap | Arah |
|---|---|---|
| D-1 | Traceability finishing: `FR-FIN-015` masih "Sebagian" padahal keempat log sudah terbukti di barisnya sendiri; `FR-FIN-041` masih "Belum" padahal `F1` dan `F16` `PASS` di `acceptance-test-matrix.md` bagian 4 | `plan-module-delivery` — baris status saja |
| D-2 | `evidence/04-migration-coordination-gate.md` hanya mencatat `AddAccountingFoundation`; 11 migration Accounting sesudahnya tidak tercatat di sana (semuanya tercatat di laporan task atau `evidence/21`, `23`) | `manage-module-blueprint` |
| D-3 | Kepala manifest (`updated_at` 28 September, `last_verified_at` 7 September) dan `MODULE-STATUS.md` (revision `11`, `IN_PROGRESS`, verifikasi 3 September) usang | `manage-module-blueprint` |
| D-4 | Roadmap MVP tanpa grafik dependency dan masih berkosakata `DONE`/`IMPLEMENTED` (G-12 lama) | `plan-module-delivery` |
| D-5 | DoD Phase 2 butir 3 dan 7 menuntut proyek test yang dihapus (`ACC-DEC-081`, G-14 lama) | `manage-module-blueprint` |
| D-6 | `FR-P2-038` shift kasir tanpa kartu penegakan, dan empat peringatan daftar periksa "belum tersedia" (G-13 lama); `ACC-TD-025` `SUSPENSE_ACCOUNT_BALANCE` masih dikembalikan source | Keputusan Rizki, bagian dari G6 |

### Risiko tambahan

| # | Risiko | Pemilik | Mitigasi |
|---|---|---|---|
| R-1 | Seluruh bukti uji mentah (35 folder `test-with-agy/accounting/`) di-gitignore dan hanya ada di satu mesin. Laporan task menunjuknya sebagai bukti | Rizki | Arsipkan folder itu ke penyimpanan bersama sebelum UAT |
| R-2 | Performa buku besar dan laporan belum diukur pada volume produksi (`ACC-TD-018`); rekonsiliasi pajak dapat membaca sumber sampai lima bulan per permintaan | Rizki | Ukur sesudah K-2 dan K-6 |
| R-3 | Utang teknis `Rendah` lain masih `OPEN`: `ACC-TD-001`, `005`, `006`, `007`, `008`, `010`, `012`, `015` | Masing-masing di `UTANG-TEKNIS.md` | Tidak menahan |

---

## 7. Cakupan daftar kemampuan finishing yang belum dirancang

Ini **bukan** gap verdict, karena roadmap finishing revisi 12 tidak memuatnya dan
`excluded_scope`-nya menyebut `ACC-FIN-014..017` secara tertulis. Ini dicatat supaya pembaca tidak
mengira "130 dari 130 kartu" sama dengan "seluruh daftar finishing".

| Butir | Pemilik | Keadaan |
|---|---|---|
| `ACC-FIN-001`, `002`, `003`, `004`, `005`, `008`, `013` | Accounting | Selesai lewat roadmap finishing |
| `ACC-FIN-028` | Accounting | Selesai untuk anggaran dan tutup periode (`ACC-DEC-297`); proses lain di luar |
| `ACC-FIN-007` | Accounting | `Ready to reuse` — tanpa pekerjaan |
| `ACC-FIN-006` impor jurnal | Accounting | Belum dirancang |
| `ACC-FIN-014` CAPEX, `015` OPEX, `016` konsolidasi, `017` pengendalian anggaran | Accounting (+ Procurement untuk 014, 017) | Dikecualikan tertulis (`ACC-DEC-185`); `OQ-159-1` menunggu Procurement |
| `ACC-FIN-027` pemantauan pengajuan, `029` audit integrasi | Accounting | Belum dirancang |
| `ACC-FIN-009`..`012` jasa dokter | Medical Fee, Finance, Payroll | `OQ-263-1` `LATER SLICE` |
| `ACC-FIN-018`..`021` persediaan | Farmasi, Logistik | Bergantung modul sumber |
| `ACC-FIN-022`..`026` aset | Aset | Dikerjakan modul Aset; `025` ditunda |

---

## 8. Yang sudah terbukti dan tidak perlu diulang

Semua yang tercatat di laporan 29 September bagian 7 tetap berlaku (merge 14 Desember mengubah nol
berkas Accounting). Tambahan sejak itu, masing-masing dengan JSON mentah di
`QuilvianSystemFrontendDev/test-with-agy/accounting/`:

- Bagan akun: kode otomatis, klasifikasi laporan, jenis pajak, kunci grup per periode (`FIN-001`, `002`, `008-06`).
- Laporan: buku besar bertelusur, neraca saldo, laba rugi periode dan tahun berjalan, neraca, rasio, target pendapatan, rekap akun pajak, rekonsiliasi pajak tanpa sumber, laba rugi per unit, beserta CSV-nya (`FIN-005`, `008-01`..`07`, `003-04`).
- Pusat laba dan alokasi biaya: aturan, simulasi, jurnal alokasi, alokasi ulang (`FIN-003-01`..`03`).
- Anggaran: buat, revisi, impor CSV, persetujuan bertingkat sampai tiga tingkat, tarik, tolak (`FIN-013`, `028-02`).
- Persetujuan bertingkat jurnal: ambang per jenis × badan hukum, putaran, kunci per jurnal, `409` saat basi (`FIN-004`).
- Penutupan periode bertingkat (`FIN-028-03`) dan pengaturan jumlah tingkat (`FIN-028-01`).

---

## 9. Task berikutnya

| # | Task | Arah | Pemilik | Menutup |
|---:|---|---|---|---|
| T-1 | Build sesudah merge; periksa lalu terapkan lima migration integration; nyalakan backend | Manual | Rizki | K-8 |
| T-2 | Isi bagian `Accounting` di appsettings: kedua `SystemActorUserId` = `sistem.penjadwal`, putuskan `RecurringJournalScheduler:Enabled` | Keputusan Rizki → satu task konfigurasi | Rizki | K-5 |
| T-3 | Buat tujuh peran dan centang hak menurut `ACC-PERMISSION-0.18`, termasuk hak finishing; jalankan query G-04 yang diperluas | Operasional | Admin sistem | K-1 |
| T-4 | Susun matriks acceptance siap UAT (kepala, `UAT-P2-*`, kolom bukti), arsipkan bukti uji, serahkan ke tim UAT | `plan-module-delivery` | Rizki → tim UAT | K-4, R-1 |
| T-5 | Bagan akun sah, aturan posting kode yang akan aktif, akun laba ditahan | Pemilik proses akuntansi | Pemilik proses akuntansi + Rizki | K-2, G2 |
| T-6 | Uji ulang `F144`..`F152` begitu `Yasmina` masuk integration dan ada transaksi pajak Finance | `build-module-backend` (uji ulang `BE-ACC-FIN-008-07`) | Rizki + Yasmin | K-6 |
| T-7 | Rapikan dokumen D-1..D-5 | `manage-module-blueprint` + `plan-module-delivery` | Rizki | D-1..D-5 |
| T-8 | Putuskan `FR-P2-038`, empat peringatan, dan G3/G4/G6 bersama Finance | Surat lintas modul | Rizki, Yasmin, Platform | K-3, D-6 |
| T-9 | Putuskan apakah `ACC-FIN-006`, `014`..`017`, `027`, `029` masuk sebelum go-live | `grill-me` per butir | Rizki | Bagian 7 |

Verdict dapat naik ke `READY` sesudah T-1, T-2, T-3, dan T-4 selesai **dan** tim UAT melaporkan
hasilnya. T-5 dan T-8 menentukan kapan cutover Finance boleh dimulai, bukan kapan modul siap diuji.
