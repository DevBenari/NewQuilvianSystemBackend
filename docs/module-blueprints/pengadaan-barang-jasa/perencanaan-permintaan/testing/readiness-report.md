# Perencanaan & Permintaan — Laporan Kesiapan

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, bentuk `COMPOSITE`; sub-modul `perencanaan-permintaan` (`PBJ-PP`), status desain `approved` (`PBJ-DEC-034`) |
| Keputusan yang berlaku | `PBJ-DEC-001`..`040` (terakhir: `PBJ-DEC-039` bundel izin, `PBJ-DEC-040` tab Persetujuan) |
| Kontrak yang berlaku | `PBJ-PP-API` 1.2, `-PERM` 1.3, `-INT` 1.1, `-STATE` 1.0, `-VAL` 1.0, `-TEST` 1.0, `-MVP` 1.0 |
| Source yang diaudit | Backend `9f396063` (branch `sukmagp`), frontend `608e46ba4` (branch `sukmagpV2`); keduanya bersih, tanpa perubahan belum di-commit |
| Lingkungan uji | `QuilvianNewDevSukma` (query baca-saja `SELECT` saat audit) |
| Tanggal audit | 17 November 2026 |
| Skill | `verify-module-readiness` (read-only terhadap source) |
| Verdict sub-modul | **`READY_WITH_CONDITIONS`** |
| Verdict modul | **`NOT_READY`** — diturunkan dari sub-modul terlemah; tiga sub-modul lain belum dimulai |

---

## 1. Ringkasan untuk pembaca umum

Kode `perencanaan-permintaan` sudah lengkap dan sudah diuji. Pengusul bisa membuat permintaan pengadaan (PR),
Tim Pengadaan memverifikasi dan mengecek stok, penyetuju menyetujui lewat mesin persetujuan, dan Perencana
menyusun rencana kebutuhan, pagu, serta rencana paket.

Namun sub-modul ini **belum bisa dipakai pengguna nyata hari ini**, karena konfigurasinya belum diisi:

- **Penyetuju belum ditentukan.** Kelima alur persetujuan `PBJ-*` masih tidak aktif dan tidak punya satu pun
  baris matriks penyetuju yang aktif.
  **Contoh:** Tim Pengadaan menyelesaikan verifikasi PR Rp 45 juta. Sistem menjawab "Alur persetujuan pengadaan
  belum dikonfigurasi. Hubungi administrator." (`PBJ-VAL-091`), dan PR tetap berstatus "Diajukan". Ini memang
  disengaja (`PBJ-DEC-038`): sistem lebih baik menolak daripada mengarang penyetuju.
- **Hak akses peran belum diterapkan** di layar Akses Role untuk lingkungan nyata.
- **Pengguna bisnis belum menjalankan UAT**, dan penanggung jawab keamanan belum ditunjuk.

Begitu tiga hal itu beres, sub-modul ini siap dipakai.

---

## 2. Skor kesiapan per dimensi

Kemajuan scaffold (berkas, build) dipisahkan dari kesiapan ujung-ke-ujung. Setiap angka memakai denominator yang
disebut.

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi (registry, migration, skema, seeder, perluasan `Wfl`) | 20% | 6 / 7 | Registry `Prc` `ACTIVE` (`AT-PP-60`, `BE-PBJ-002`); 8/8 migration Pengadaan tercatat di `__EFMigrationsHistory`; 14 tabel `Prc*`/`MstProcurement*` (`AT-PP-62`); seeder idempoten (`AT-PP-64`); 5/5 definisi `PBJ-*` beserta langkahnya (PR 4 langkah, 2 bersyarat) | Konfigurasi persetujuan: 0/5 definisi aktif, 0 baris matriks aktif |
| Backend | 25% | 11 / 11 task; 88 / 88 endpoint berizin | Laporan `BE-PBJ-001`..`011`; 88 endpoint, semuanya punya `[AccessAction]` dan `[AccessPermission]`; 0 `AllowAnonymous`; 0 role hardcode (`IsInRole`, nama peran); QBE Strict `PASS`; tidak ada perubahan model tertunda | 2 delta kontrak terbuka (bagian 5, G-05 dan G-06) |
| Frontend | 20% | 8 / 8 task; 24 / 24 rute terjangkau | Laporan `FE-PBJ-001`..`008`; `npm run lint:errors` exit 0; `npm run build` exit 0 dengan 24 rute `/corporate/procurement/**`; 15 butir menu + 9 rute anak (buat baru/detail) dibuka dari tombol layar induk | 3 keterbatasan layar tercatat (bagian 5, G-09) |
| Integrasi dan runtime | 15% | 4 / 6 | `Wfl`: buat, ajukan atas nama pemohon, setujui, tolak, kembalikan, tarik, sinkron ulang (`AT-PP-20`..`36`); lampiran dan cakupan unit (`AT-PP-08`, `53`..`56`); penomoran (`AT-PP-01`, `50`); regresi HR dengan dokumen pengganti (`AT-PP-35`) | Regresi cuti/lembur belum (`UAT-16`); sambungan ke `pemilihan-penyedia` belum ada (sengaja, di luar roadmap) |
| Verifikasi penerimaan | 20% | 43 / 45 `AT-PP` penuh; 0 / 16 `UAT` | Bagian 3 | `AT-PP-35` dan `AT-PP-63` sebagian; UAT pengguna belum dijalankan |

**Kemajuan scaffold:** 19 / 19 task ✅, 100% laporan tracked ada, grafik dependency dan tanda status cocok.
**Kesiapan ujung-ke-ujung di lingkungan nyata:** belum, karena syarat konfigurasi K-1 sampai K-3 di bagian 6
belum terpenuhi.

---

## 3. Uji penerimaan (`AT-PP-*`)

Denominator: 45 skenario di `testing/acceptance-test-matrix.md`.

| Kelompok | Jumlah | Terbukti penuh | Sebagian | Bukti utama |
| --- | ---: | ---: | ---: | --- |
| 1. Permintaan Pengadaan (`01`..`10`) | 10 | 10 | 0 | `BE-PBJ-006`, `BE-PBJ-007`, `FE-PBJ-003` |
| 2. Verifikasi dan cek stok (`20`..`28`) | 9 | 9 | 0 | `BE-PBJ-008` |
| 3. Persetujuan `Wfl` (`30`..`36`) | 7 | 6 | 1 | `BE-PBJ-008`, `BE-PBJ-007`, `BE-PBJ-001` |
| 4. Rencana, rencana paket, pagu (`40`..`46`) | 7 | 7 | 0 | `BE-PBJ-009`, `BE-PBJ-010`, `BE-PBJ-011` |
| 5. Katalog dan lampiran (`50`..`56`) | 7 | 7 | 0 | `BE-PBJ-003`, `BE-PBJ-004`, `BE-PBJ-006` |
| 6. Fondasi dan konformitas (`60`..`64`) | 5 | 4 | 1 | `BE-PBJ-002`, `BE-PBJ-003`, `BE-PBJ-005`, log build |
| **Total** | **45** | **43** | **2** | |

| Skenario sebagian | Yang sudah terbukti | Yang belum |
| --- | --- | --- |
| `AT-PP-35` regresi HR | Dokumen HR standar ketenagaan (`WorkforceStaffingStandard`) dibuat, diajukan, disetujui sampai `Completed`; langkah tanpa kode kondisi tetap dibuat; penangan HR dipanggil lebih dulu | Cuti dan lembur belum diuji: master kebijakan cuti (`MstLeavePolicy`) dan kebijakan lembur di dev kosong. Ditutup oleh `UAT-16` |
| `AT-PP-63` menu | Kode: 15 butir menu menunjuk 15 rute, 9 rute anak dibuka dari tombol layar induk (24/24). Runtime: skrip uji layar fase a–j membuka ke-24 rute itu | Bukti yang diminta adalah tangkapan layar **setiap** butir menu; yang tersimpan baru sebagian (antara lain Dasbor Menunggu Persetujuan, Cek Stok, dan Validasi Persetujuan belum punya tangkapan layar). `AT-PP-61` dan `AT-PP-63` juga belum dicatat dengan ID-nya di laporan task mana pun |

Catatan untuk `AT-PP-51`: perilakunya benar (barang terpakai tidak terhapus, data tetap ada), tetapi kode HTTP
penghapusan barang terpakai adalah **400**, sedangkan matriks uji dan `validation-matrix.md` menulis **409**.
Lihat G-05.

**UAT pengguna (`04-prd-to-mvp.md` bagian 18):** 0 dari 16 dijalankan oleh pengguna bisnis. Skenario agen di atas
mencakup isi `UAT-01`..`15`, tetapi UAT adalah penerimaan oleh pemilik proses, bukan oleh pengembang.

---

## 4. Definition of Done MVP (`04-prd-to-mvp.md` bagian 19)

| Butir | Status | Bukti |
| --- | --- | --- |
| Registry prefix dan Area disetujui sebelum model pertama | Terbukti | `AT-PP-60`; `PBJ-DEC-035` |
| Satu PR dapat berjalan dari draft sampai `APPROVED` | Terbukti di dev dengan matriks uji | `AT-PP-31`; `UAT-01` belum |
| Pengusul tidak dapat menyetujui atau memverifikasi PR sendiri | Terbukti | `AT-PP-27`, `AT-PP-30`; langkah `PBJ-*` di DB ber-`AllowSelfApproval = false` |
| Nominal approval = nilai beli setelah stok | Terbukti | `AT-PP-20` (20 kursi roda, stok 5, nominal Rp 45.000.000) |
| Sisa rencana tidak bisa terpakai ganda | Terbukti | `AT-PP-07` |
| Data unit lain tidak bocor | Terbukti | `AT-PP-08`, `AT-PP-56`; endpoint baru `GET /{id}/approval` juga 404 untuk unit lain (`phase_i`, laporan `BE-PBJ-008`) |
| Alur HR tidak berubah | Sebagian | `AT-PP-35` dengan dokumen pengganti; `UAT-16` menunggu master cuti |
| Seluruh master MVP terisi dan seeder idempoten | Terbukti untuk seeder | Jenis pengadaan 4/4, sumber dana 2/2, kategori `UMUM` 1; `AT-PP-64`. Katalog barang aktif **0** — diisi Tim Pengadaan sebelum dipakai (bukan seeder) |
| Setiap layar `MVP-*` terjangkau dari menu atau layar induk | Sebagian (bukti) | `AT-PP-63` di bagian 3 |
| Build backend dan frontend sukses; skema sesuai kamus data | Terbukti | `AT-PP-61`, `AT-PP-62` |

---

## 5. Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak nyata | Arahkan ke |
| --- | --- | --- | --- | --- |
| G-01 | Data/konfigurasi | Definisi `PBJ-PR`, `PBJ-PR-MENDESAK`, `PBJ-RKB`, `PBJ-RPK`, `PBJ-PAGU` tidak aktif; matriks penyetuju aktif 0 baris (`PBJ-OQ-019`) | Verifikasi PR, pengajuan rencana, pagu, dan rencana paket semuanya dijawab `PBJ-VAL-091`. PR yang seluruhnya dipenuhi stok tetap bisa selesai (`FULFILLED_FROM_STOCK`) | Admin `Wfl` + Product Owner (isi dari SOP, lalu aktifkan) |
| G-02 | Keamanan | Bundel izin `PBJ-DEC-039` belum diterapkan di Akses Role lingkungan nyata | Tanpa izin baca sumber dana, pengusul tidak bisa memilih sumber dana; tanpa izin baca satuan, Tim Pengadaan tidak bisa menambah barang | Admin Akses Role |
| G-03 | Keamanan | Pemilik keamanan sub-modul "belum ditetapkan" (manifest sub-modul, `owners.security`) | Penjaga lampiran (tanda tangan berkas) dan cakupan unit sudah lulus uji, tetapi belum ditinjau orang yang berwenang | Product Owner menunjuk peninjau |
| G-04 | Test | UAT pengguna 0/16; `UAT-16` (cuti) terhalang master cuti dev | Belum ada bukti pemilik proses menerima alurnya | Product Owner; pemilik HR untuk `UAT-16` |
| G-05 | Backend/kontrak | Hapus master terpakai (barang, kategori, sumber dana) menjawab **400** tanpa `errors.code`. `api-contract.md` 1.1 dan standar endpoint master data menulis 400, tetapi `validation-matrix.md` dan `AT-PP-51` masih menulis **409** (sisa versi 1.0) | Kontrak saling bertentangan; klien tidak bisa mengenali sebab penolakan dari kode | Diputuskan `PBJ-DEC-041`: tetap 400 + `errors.code` `PBJ-VAL-071` |
| G-06 | Backend/kontrak | `GET /budgets/remaining` memakai `ProcurementBudget : Read` (delta tercatat di `BE-PBJ-010`), tetapi `api-contract.md` dan `03-frontend-architecture.md` masih menulis `ProcurementRequest : Read` | Pengusul tanpa izin baca pagu tidak melihat ringkasan "Sisa pagu" di layar PR; pengajuan tetap jalan | Diputuskan `PBJ-DEC-042`: endpoint `GET purchase-requests/budget-remaining` ber-izin PR |
| G-07 | Desain/dokumentasi | Manifest basi: SHA masih `100c011d`/`763d665b`; versi kontrak masih API 1.1/PERM 1.2; `decision_revision` 9 (`..038`); 7 dari 19 hash masukan/artefak tidak cocok; `last_verified_at` kosong | Pembaca manifest mendapat versi kontrak yang salah | `manage-module-blueprint` |
| G-08 | Desain/dokumentasi | `02-backend-architecture.md` bagian 10, `04-prd-to-mvp.md` tabel pertanyaan terbuka, dan `requirement-traceability.md` masih menulis "approval memakai baris fallback", padahal bagian 8 dan `PBJ-DEC-038` menetapkan seed **tanpa** baris matriks (fail-closed) | Admin bisa mengira persetujuan sudah jalan dengan baris cadangan | `manage-module-blueprint` |
| G-09 | Frontend | (a) Tolak tidak tersedia di layar Validasi Persetujuan; ada tombol ke Kotak Masuk Terpadu. (b) Penanggung jawab paket (`picUserId`) belum bisa dipilih karena belum ada feed pengguna. (c) "Lihat versi" pagu menyaring di halaman yang sudah terbaca, karena backend belum punya saringan `lineageKey` | Ketiganya punya jalan lain dan tidak menghentikan proses | Backlog; tidak memblokir |
| G-10 | Integrasi | Penulis komitmen pagu, `MarkConvertedAsync` (`CONVERTED_TO_PACKAGE`), dan `GetApprovedAsync` dibangun oleh `pemilihan-penyedia` | Selama MVP, PR berakhir di `APPROVED`; pembelian dilanjutkan di luar sistem (PO di BLM, `PBJ-DEC-001`) | Sub-modul `pemilihan-penyedia` |
| G-11 | Operasional | Dokumen uji di dev sudah dihapus lunak, sehingga katalog aktif 0 dan kategori aktif hanya `UMUM` | Pengguna pertama tidak menemukan barang untuk dipilih | Tim Pengadaan mengisi katalog dan kategori |

**Pemeriksaan tingkat modul (`COMPOSITE`):**

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13 (`K-01`..`K-13`): semuanya punya sub-modul pemilik di `02-module-map.md` bagian 4 |
| Tabel bertuan ganda | 0: tiap kelompok data di `02-module-map.md` bagian 2 punya satu pemilik; tabel `Prc*` hanya milik `perencanaan-permintaan` |
| Sub-modul lain | `pemilihan-penyedia`, `manajemen-vendor`, `kontrak-pelaksanaan`: `NOT_STARTED`, belum punya desain maupun roadmap |

---

## 6. Syarat (`READY_WITH_CONDITIONS`)

Sub-modul boleh dibuka ke pengguna setelah syarat K-1 sampai K-3 terpenuhi. K-4 sampai K-6 boleh menyusul,
tetapi wajib selesai sebelum sign-off akhir.

| No | Syarat | Pemilik | Mitigasi selama belum terpenuhi | Risiko bila diabaikan |
| ---: | --- | --- | --- | --- |
| K-1 | Isi matriks persetujuan `PBJ-*` dari SOP lalu aktifkan definisinya (G-01) | Product Owner + admin `Wfl` | Fail-closed: tidak ada persetujuan yang dikarang; mesin sudah terbukti jalan dengan matriks uji (`AT-PP-20`..`36`) | Proses berhenti di verifikasi |
| K-2 | Terapkan bundel izin peran `PBJ-DEC-039` di Akses Role (G-02) | Admin Akses Role | Layar menyembunyikan tombol tanpa izin dan menampilkan "Akses Ditolak" | Pengguna tidak bisa memilih sumber dana atau satuan |
| K-3 | Tunjuk pemilik keamanan dan tinjau penjaga lampiran serta cakupan unit (G-03) | Product Owner | `AT-PP-08`, `53`, `54`, `56` lulus; endpoint `GET /{id}/approval` dibatasi unit (404) | Celah yang luput dari uji fungsional tidak tertangkap |
| K-4 | Jalankan UAT-01..15 bersama pengguna; `UAT-16` setelah master cuti tersedia (G-04) | Product Owner; pemilik HR | Skenario agen sudah mencakup isi UAT | Alur tidak sesuai kebiasaan kerja lapangan |
| K-5 | Putuskan G-05 dan G-06, lalu samakan kode atau kontraknya | Product Owner; satu task `build-module-backend` bila kode diubah | Layar sudah menangani keduanya | Klien lain yang membaca kontrak salah tafsir |
| K-6 | Perbarui manifest dan buang teks "baris fallback" (G-07, G-08) | `manage-module-blueprint` | — | Admin salah paham soal kesiapan persetujuan |

**Risiko yang disengaja (sesuai keputusan, bukan gap):** pagu belum terikat saat PR disetujui
(`PBJ-DEC-030`); komitmen baru tercatat saat penetapan vendor (`PBJ-DEC-009`). Karena `pemilihan-penyedia`
belum ada, **sisa pagu selama MVP selalu sama dengan pagu penuh**.
**Contoh:** pagu Radiologi Rp 100 juta. Tiga PR masing-masing Rp 40 juta disetujui. Ketiganya lolos tanpa
tanda "Melebihi pagu", karena masing-masing dibandingkan dengan Rp 100 juta. Product Owner perlu sadar akan hal
ini sebelum pagu dipakai sebagai kontrol.

**Temuan lintas modul (pemilik HR, bukan Pengadaan):** empat bug HR lama tercatat di laporan `BE-PBJ-001`. Salah
satunya penting: penerap keputusan HR menunggu status `Approved`, padahal mesin menutup instance dengan
`Completed`, sehingga dokumen perencanaan tenaga kerja tidak berpindah status setelah disetujui.

---

## 7. Langkah berikutnya

1. **Product Owner + admin `Wfl`:** isi matriks `PBJ-*` dari SOP, lalu aktifkan definisinya (K-1).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-039` (K-2).
3. **Product Owner:** tunjuk pemilik keamanan (K-3) dan putuskan G-05 serta G-06 (K-5).
4. **`manage-module-blueprint`:** perbarui manifest sub-modul dan modul, lalu rapikan teks "baris fallback" (K-6).
5. **UAT bersama pengguna** (K-4), lalu jalankan `verify-module-readiness` ulang untuk sign-off.
6. **Sub-modul berikutnya:** `manajemen-vendor` lewat `grill-me` (`PBJ-DEC-018`: boleh paralel; datanya dipakai
   `pemilihan-penyedia`).

---

## 8. Tindak lanjut sesudah audit

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 17 November 2026 | K-6 (G-07, G-08) | Manifest modul dan sub-modul diselaraskan ke backend `9f396063` dan frontend `608e46ba4`, versi kontrak (API 1.2, PERM 1.3, MVP 1.1), `decision_revision` 10 (`PBJ-DEC-001`..`040`), hash masukan dan artefak, serta `last_verified_at`. Teks "approval memakai baris fallback" diganti di `02-backend-architecture.md` bagian 10, `04-prd-to-mvp.md` (naik ke versi 1.1), dan `requirement-traceability.md` | `manage-module-blueprint` |
| 17 November 2026 | K-5 (G-05, G-06) | Keputusan `PBJ-DEC-041` (hapus master terpakai tetap 400 + `errors.code` `PBJ-VAL-071`) dan `PBJ-DEC-042` (sisa pagu layar PR lewat `GET purchase-requests/budget-remaining`). Kontrak naik: API 1.3, VAL 1.1, TEST 1.1 (`AT-PP-11` baru). Implementasi lewat `build-module-backend` dan `build-module-frontend` | Pengguna sesi; `manage-module-blueprint` |
| 17 November 2026 | K-5 selesai | `PBJ-DEC-041`: hapus master terpakai 400 + `errors.code` `PBJ-VAL-071` (runtime 5/5 `PASS`). `PBJ-DEC-042`: `GET purchase-requests/budget-remaining` (runtime 9/9, layar 4/4 `PASS`). Build backend 0 error, QBE Strict `PASS`; lint dan build frontend exit 0 | `build-module-backend`, `build-module-frontend` |

Catatan koreksi: versi pertama laporan ini menulis "kontrak menulis 409" untuk G-05. Yang benar: `api-contract.md` 1.1 menulis 400,
hanya `validation-matrix.md` dan `AT-PP-51` yang menulis 409. Pengguna memutuskan ulang setelah koreksi itu.

K-1 sampai K-4 masih terbuka. Verdict tetap `READY_WITH_CONDITIONS` sampai audit ulang.

---

## 9. Pemeriksaan ulang 26 November 2026

| Field | Nilai |
| --- | --- |
| Source yang diperiksa | Backend `c97642bb` (branch `sukmagp`), frontend `3e5386679` (branch `sukmagpV2`); keduanya bersih. Kode Pengadaan terakhir berubah di backend `5e777833` dan frontend `af8a430ac` (19 November 2026, sub-modul `manajemen-vendor`) |
| Cara | Read-only: riwayat Git, hash dokumen, dan query `SELECT` di `QuilvianNewDevSukma` dalam transaksi `READ ONLY`. Build dan uji runtime **tidak** dijalankan ulang, karena kode sub-modul ini tidak berubah perilakunya (lihat tabel dampak) |
| Verdict sub-modul | **Tetap `READY_WITH_CONDITIONS`** |
| Verdict modul | **Tetap `NOT_READY`** — `pemilihan-penyedia` dan `kontrak-pelaksanaan` masih `NOT_STARTED` |

### 9.1 Dampak perubahan source sejak `9f396063` / `608e46ba4`

| Perubahan | Isi | Dampak pada sub-modul ini |
| --- | --- | --- |
| `a6df5619` / `b1b360efa` | `BE-PBJ-012` dan `FE-PBJ-009` milik roadmap revisi 2 sub-modul ini; laporannya ada | Tidak basi |
| `5e777833` (manajemen vendor) | 8 berkas di `Common`: konstanta baru (jenis dokumen `PBJ_VENDOR_*`, status, izin, kode alur), dua definisi alur `PBJ-VND-*` di seeder, 3 baris di layanan linimasa persetujuan. 126 baris ditambah, 3 baris dihapus: `Item` menjadi `Item,` dan dua baris komentar | Hanya penambahan. Perilaku PR, rencana, pagu, dan rencana paket tidak berubah |
| `af8a430ac` (manajemen vendor) | `ProcurementStatusBadge`, `procurement-document-tabs`, dan `procurement-history-panel` diperluas | Jenis status lama tidak disentuh (laporan `FE-PBJ-VD-002`) |
| Merge modul lain | `menu-items.jsx` diformat ulang; snapshot model berubah karena migration modul lain | 25 rute Pengadaan dan himpunan izin menu identik dengan `af8a430ac`; 9 migration Pengadaan tercatat di `__EFMigrationsHistory` |

Hash 4 masukan dan 15 artefak desain cocok dengan manifest sub-modul, sehingga desain tidak basi.

### 9.2 Keadaan syarat

| No | Status | Bukti 26 November 2026 |
| ---: | --- | --- |
| K-1 | Terbuka | 5/5 definisi (`PBJ-PR`, `PBJ-PR-MENDESAK`, `PBJ-RKB`, `PBJ-RPK`, `PBJ-PAGU`) masih `Draft` dan tidak aktif. Dari 22 baris matriks, 0 yang aktif. Baris yang ada adalah sisa matriks uji yang sudah dinonaktifkan |
| K-2 | Terbuka | 17 akses controller `Procurement*` terdaftar di `SysControllerAccess`, tetapi 0 baris `SysAccessPolicy` memberi izin atas controller itu. Sebagai pembanding, 28 jabatan sudah punya izin modul lain |
| K-3 | Terbuka | `owners.security` di manifest sub-modul masih "belum ditetapkan" |
| K-4 | Terbuka | Tidak ada catatan UAT baru; tetap 0/16 |
| K-5, K-6 | Selesai | 17 November 2026 (bagian 8) |

**Contoh dampak K-2 hari ini:** Kepala Instalasi Radiologi masuk dengan jabatan nyatanya. Menu "Pengadaan Barang & Jasa"
tidak tampil, karena jabatannya belum diberi `ProcurementRequest : Read`. Hanya SuperAdmin yang melihat menu itu.

### 9.3 Langkah berikutnya (tidak berubah)

1. Product Owner + admin `Wfl`: isi matriks `PBJ-*` dari SOP lalu aktifkan definisinya (K-1, `PBJ-OQ-019`).
2. Admin Akses Role: terapkan bundel `PBJ-DEC-039` (K-2).
3. Product Owner: tunjuk pemilik keamanan (K-3).
4. UAT bersama pengguna (K-4), lalu `verify-module-readiness` ulang untuk sign-off.

## 10. Audit amendment Rencana Kebutuhan Tahunan — 30 November 2026

| Field | Nilai |
| --- | --- |
| Slice | Revisi Rencana Kebutuhan Tahunan: tiga tahap persetujuan, visibilitas bertahap, koreksi Keuangan, Edit/Hapus Pengadaan, submenu Pengajuan dan Riwayat Pengajuan |
| Keputusan | `PBJ-DEC-098`..`102` (`approved`, 30 November 2026) |
| Kontrak | `PBJ-PP-API` 1.5, `-STATE` 1.1, `-VAL` 1.3, `-PERM` 1.4, `-TEST` 1.3 |
| Source | Backend `7be8498b` (`sukmagp`; kode slice di-commit, delapan berkas dokumen belum); frontend `495631b18` (`sukmagpV2`) + 1 berkas belum di-commit (`plan-document-list-view.jsx`, menu baris) |
| Skill | `verify-module-readiness` (read-only terhadap source) |
| Verdict slice | **`READY_WITH_CONDITIONS`** |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`** (bagian 6, K-1..K-4); slice ini menambah syarat K-A1..K-A4 di bawah (penamaan terpisah dari K-1..K-6 bagian 6) |

**Ringkasnya:** kode, kontrak, dan uji slice ini terbukti — 17/17 skenario API dan 4/4 skenario layar lulus dengan akun
non-SuperAdmin. Yang belum siap adalah **konfigurasi produksi**: penyetuju Kepala Departemen dan Keuangan dicari lewat
role Identity yang belum ada di basis data, sehingga uji memakai konfigurasi penyetuju uji (matriks `SpecificUser`).
**Contoh:** di produksi, tugas RKB IGD harus jatuh ke Kepala Departemen IGD; sampai role `DepartmentHead` (atau role
pengganti) diberikan ke pegawai yang benar, pengajuan akan gagal "alur persetujuan belum dikonfigurasi" (409
`PBJ-VAL-091`), bukan jatuh ke orang yang salah.

### 10.1 Skor per dimensi

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi/desain | 20 | 18 | 5/5 keputusan `approved`; 5 kontrak naik versi; amendment arsitektur BE/FE; flowchart | Grafik dependency dan tabel gelombang roadmap belum memuat 4 task baru (G-A1) |
| Backend | 25 | 25 | 2/2 task ✅ dengan laporan; QBE Strict `PASS` 9 berkas; build pengguna `PASS`; `NeedPlansController`, `ProcurementNeedPlanService@7be8498b` | — |
| Frontend | 20 | 19 | 2/2 task ✅ dengan laporan; ESLint 0 error; `npm run build` pengguna `PASS` | Perubahan menu baris belum di-commit (G-A2) |
| Integrasi/runtime | 20 | 13 | Alur Wfl tiga langkah, sinkron status, tutup instance `RETURNED` terbukti (R6, R9, R13–R15) | Resolusi penyetuju `DepartmentHead`/`FinanceOfficer` belum teruji; role belum ada (G-A3) |
| Verifikasi | 15 | 14 | `AT-PP-67`..`78`: 12/12 berbukti (`rkb.results.json`, `rkb.pw.results.json`, tangkapan layar) | `AT-PP-73` cabang "langkah 1 → 409" hanya teruji sebagai 404 bagi Keuangan (tidak terlihat) dan 409 sesudah langkah Keuangan (R13) (G-A5) |
| **Total** | 100 | **89** | | |

### 10.2 Uji penerimaan slice

| AT | Bukti | Hasil |
| --- | --- | --- |
| `AT-PP-67` | R5 | `PASS` |
| `AT-PP-68` | R6, R9, R13, R14 (penyetuju uji) | `PASS` |
| `AT-PP-69` | R10, P2 | `PASS` |
| `AT-PP-70` | R3, R7 | `PASS` |
| `AT-PP-71` | R14, P2 | `PASS` |
| `AT-PP-72` | R12, P4 | `PASS` |
| `AT-PP-73` | R11, R13 | `PASS` (catatan G-A5) |
| `AT-PP-74` | R11 | `PASS` |
| `AT-PP-75` | R4, R7, R15, P3 | `PASS` |
| `AT-PP-76` | R15 | `PASS` |
| `AT-PP-77` | R2, P1, P3 | `PASS` |
| `AT-PP-78` | P2, P4 | `PASS` |

### 10.3 Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak | Diarahkan ke |
| --- | --- | --- | --- | --- |
| ~~G-A1~~ | Dokumentasi delivery | **Ditutup 30 November 2026** (`plan-module-delivery`): blok grafik dan baris gelombang untuk `BE-PBJ-013/014` dan `FE-PBJ-010/011` ditambahkan; pasangan prasyarat BE 17, FE 24 | — | — |
| G-A2 | Operasional | `plan-document-list-view.jsx` (menu baris) dan delapan dokumen backend belum di-commit | Commit berikutnya tanpa berkas ini mengembalikan kolom Aksi yang terpotong | Pengguna (commit mandiri) |
| G-A3 (keputusan `PBJ-DEC-103`; seed `BE-PBJ-015`) | Data/konfigurasi | Role Identity `DepartmentHead` dan `FinanceOfficer` tidak ada; tidak ada endpoint memberi role; definisi `PBJ-RKB` `Draft`/tidak aktif, langkah 01/02 masih sumber lama, langkah 03 tanpa jabatan | `PBJ-RKB` tidak dapat dipakai di produksi sampai dikonfigurasi | Admin Wfl + keputusan pengguna (K-A1) |
| G-A4 | Konfigurasi | Akses Role produksi: Keuangan (`Read`, `ReadAllUnits`, `ReadAmount`, `FinanceCorrect`, `ApprovalInbox`), pihak terkait (`Read`, `ReadAllUnits`, `ReadAmount`), Pengadaan berizin Edit/Hapus (`Update`) | Tanpa centang, Keuangan tidak melihat rencana unit lain | Admin Akses Role (K-A2) |
| G-A5 | Test/kontrak | Kalimat `AT-PP-73` "langkah 1 → 409" tidak tercapai oleh Keuangan karena rencana belum terlihat (404) | Tidak ada risiko perilaku; teks uji kurang tepat | `design-business-module` (amendment `PBJ-PP-TEST`) |
| ~~G-A6~~ (ditutup `BE-PBJ-015`, `AT-PP-79` `PASS`) | Keamanan/privasi | Lampiran rencana yang berisi harga tidak disaring per jenis bagi pembaca tanpa `ReadAmount` | Angka bisa terbaca dari berkas lampiran | `grill-me` (perlu keputusan jenis lampiran harga) (K-A3) |
| ~~G-A8~~ (ditutup `BE-PBJ-015`; regresi 17/17) | Integrasi | Menyunting langkah `PBJ-*` di master Wfl menormalkan kode (`PBJ-RKB-01` → `PBJ_RKB_01`); tanpa toleransi, tahap, visibilitas, dan koreksi Keuangan rusak diam-diam. Ditemukan uji `AT-PP-79` 30 November 2026; diperbaiki `BE-PBJ-015` (pencocokan kebal normalisasi), uji ulang menunggu build | Tinggi bila tidak diperbaiki | `BE-PBJ-015` |
| ~~G-A7~~ (dibersihkan 30 November 2026: 8 unit, 14 jabatan, 14 pegawai, 14 akun, 118 policy) | Data uji | Fixture `TEST-PBJ RKB <stempel>` (unit, akun, rencana) dan tiga matriks uji nonaktif tersisa di `QuilvianNewDevSukma` | Mengotori data dev pribadi | Pengguna (izin SQL pembersihan) (K-A4) |

### 10.4 Syarat tambahan

| ID | Syarat | Pemilik | Mitigasi sampai terpenuhi |
| --- | --- | --- | --- |
| K-A1 | **Diputuskan `PBJ-DEC-103`: matriks per unit + jabatan.** Sisa: admin mengisi baris matriks dan jabatan, lalu mengaktifkan. Pilihan lama: buat role `DepartmentHead`/`FinanceOfficer` dan berikan ke pegawai, **atau** isi `ApproverRoleCode` langkah `PBJ-RKB-01`/`02` dengan role yang ada (`UnitHead`/`FinanceManager`); isi jabatan `PBJ-RKB-03`; aktifkan langkah 03 dan definisi | Pengguna (keputusan) + admin Wfl | Definisi tetap tidak aktif → pengajuan ditolak 409 `PBJ-VAL-091`, tidak salah rute |
| K-A2 | Centang izin produksi sesuai G-A4 | Admin Akses Role | Fail-closed: tanpa izin, data unit lain tidak terlihat |
| ~~K-A3~~ | Selesai: `PBJ-DEC-104`, `BE-PBJ-015`, `AT-PP-79` `PASS` | Pengguna | Hindari mengunggah dokumen harga sebagai lampiran rencana sampai diputuskan |
| ~~K-A4~~ | Selesai 30 November 2026 | Pengguna (izin SQL) | Data uji bernama `TEST-PBJ RKB` dan matriks uji nonaktif |

**Langkah berikutnya:** (1) G-A1 sudah ditutup; (2) pengguna meng-commit G-A2; (3) keputusan K-A1 lalu
konfigurasi admin; (4) uji ulang `AT-PP-68` dengan penyetuju hasil konfigurasi produksi.

## 11. Audit ulang slice amandemen 7 dan 11 Desember 2026 — 14 Desember 2026

| Field | Nilai |
| --- | --- |
| Slice | (a) Roadmap revisi 3: Rencana Kebutuhan Tahunan per bagian dan per baris (`BE-PBJ-016`, `FE-PBJ-012`). (b) Roadmap revisi 4: kode status lampiran (`BE-PBJ-017` ✅, `BE-PBJ-018` ⛔). (c) Dua commit pengguna di luar roadmap pada layar perencanaan: `6584500f6` dan `e96ca9209`. (d) Dampak merge integrasi sejak audit 30 November |
| Keputusan | `PBJ-DEC-144` (F-1, F-2; `approved` 2026-12-04), `PBJ-DEC-145`..`147` (`approved` 2026-12-07) |
| Kontrak | `PBJ-PP-API` 1.6, `-STATE` 1.1, `-VAL` 1.3, `-INT` 1.2, `-PERM` 1.5, `-TEST` 1.5, `-MVP` 1.1 (semua `approved`) |
| Source | Backend `c07d3052a` (`sukmagp`, bersih), frontend `6448366a2` (`sukmagpV2`, bersih) |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja |
| Cara | Read-only: riwayat dan diff Git, hash dokumen, pembacaan kode, ESLint pada berkas yang berubah, artefak build `.next`, dan `SELECT`. Agent tidak menjalankan build, dev server, migration, maupun uji layar |
| Verdict slice | **`READY_WITH_CONDITIONS`** |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. K-1..K-4 (bagian 6) dan K-A1, K-A2 (bagian 10.4) masih terbuka; bagian ini menambah syarat K-B1..K-B4 |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah. Keempat sub-modul `READY_WITH_CONDITIONS`; 0 kemampuan yatim; 0 tabel bertuan ganda |

**Ringkasnya:** kode backend slice ini tidak berubah sejak diuji, dan semua bukti backend-nya masih berlaku. Yang
bergeser adalah layar. Pada 14 Desember 2026 pengguna mengubah tampilan Rencana Kebutuhan Tahunan, Rincian Kebutuhan
Bagian, Rincian rencana draf, dan submenu Pengajuan. Endpoint, izin, dan payload tetap sama. Build pengguna pukul
16.12–16.15 sudah memuat kedua commit itu, tetapi layar barunya belum diuji. Sebagian isi layar anak juga tidak lagi
sama dengan teks keputusan `PBJ-DEC-145`.

**Contoh:** dulu layar Rincian Kebutuhan Bagian menampilkan satu kalimat "2 disetujui · 1 menunggu · 2 histori sesuai
filter." Sekarang layar itu menampilkan empat kartu: Total Rincian 5, Disetujui 2, Menunggu 1, Histori 2. Pilihan
Kebutuhan juga berubah dari daftar pilihan menjadi tab "Semua (5) · Barang (3) · Jasa (2)". Angkanya sama, karena
sumbernya tetap `GET need-plans/lines/summary`. Bentuknya yang berbeda dari keputusan tertulis.

### 11.1 Dampak perubahan source

| Perubahan | Isi | Dampak pada sub-modul ini |
| --- | --- | --- |
| Backend `ProcurementManagement` | `git diff 09ec69f08..c07d3052a` kosong; `Planning/` tidak berubah sejak `687ddce4d` (`BE-PBJ-016`) | Bukti `BE-PBJ-016` dan `BE-PBJ-017` tidak basi |
| Konstanta `Common` dari sub-modul lain (`2c3460e87`, `7f38b4308`, `6f50daea8`, `02e8deff8`, `0ddd0491b`) | Jenis dokumen, status, izin, kode alur, dan aksi riwayat untuk pemilihan penyedia dan kontrak. Baris yang dihapus hanya koma dan komentar | Hanya penambahan. Perilaku PR, rencana, pagu, dan rencana paket tidak berubah |
| Merge integrasi `46ad1a832` (11 Desember 2026) | 7 berkas `Wfl` bersama berubah (+356/−52): penarikan atas nama pemohon, nomor instance dari `NumberSeriesAllocator` (awalan `WF`), daftar konfigurasi matriks | Pengadaan memanggil `WorkflowService.WithdrawAsync`; jalur tanpa "atas nama" tetap sama. Linimasa persetujuan menampilkan nomor instance dengan format baru. Persetujuan `PBJ-PAGU` dan `PBJ-PR` sudah dilewati ulang sesudah merge oleh fixture `FE-PBJ-KP-009` (11 Desember) serta `FE-PBJ-KP-010` dan `-011` (14 Desember). Alur tiga tahap `PBJ-RKB` belum diulang sesudah merge (G-B4) |
| Migration modul lain | 451 dari 473 migration tercatat di `__EFMigrationsHistory`; 26 belum tercatat, semuanya milik modul lain (HR benefit, Laboratorium, Akuntansi, Billing, Farmasi) | Tidak ada yang menyentuh tabel `Prc*`, `MstProcurement*`, `Wfl`, `MstDepartment`, Identity, atau `Sys*Access`. Ke-13 migration Pengadaan tercatat. Bukan gap sub-modul ini |
| Frontend: berkas bersama yang diubah task kontrak (`procurement-attachment-panel`, `use-procurement-attachments`, `procurement-approval-service`, `procurement-status-badge`, `procurement-utils`) | Prop opsional `title` dan `onRejected`, parameter `process` untuk jenis dokumen kontrak, jenis lencana baru | Bawaan perilaku tetap. Panel lampiran PR dan linimasa persetujuan PR tidak berubah |
| Frontend: menu | Butir Pengadaan hanya diformat ulang; pasangan resource/aksi sama | Tidak berdampak |
| Frontend `6584500f6` (pengguna, 14.28) | 6 berkas need-plan breakdown | Lihat 11.2 |
| Frontend `e96ca9209` (pengguna, 16.09) | `need-plan-detail-view`, `need-plan-submission-view`, `plan-document-list-view`, 113 baris CSS | Lihat 11.2 |

### 11.2 Perubahan layar pengguna dibanding kontrak

Kedua commit memakai endpoint yang sama, izin yang sama (`ProcurementNeedPlan : Read`/`Create`/`Update`), dan payload
simpan draf yang sama. Tidak ada endpoint, parameter, atau izin baru.

| No | Perubahan | Rujukan | Penilaian |
| ---: | --- | --- | --- |
| 1 | Tab Ringkasan Per Bagian / Seluruh Rincian Kebutuhan dan tab Pengajuan / Riwayat Pengajuan pindah ke dalam kartu saringan, memakai prop `tabs` milik `DataFilter`. Tombol tab kini bertanda `aria-pressed`, tidak lagi `role="tab"` | `PBJ-FE-002` (`DEV_DISCRETION`) | Sesuai. Pola yang sama dipakai modul lain |
| 2 | Pilihan Kebutuhan di tab rincian memuat jumlah baris, misalnya "Barang (3)". Hitungannya diambil dari tiga panggilan `GET need-plans/lines/summary` dengan `needType` kosong, `GOODS`, dan `SERVICE` | `PBJ-PP-API` 1.6 | Sesuai. Saringan `needType` sudah ada di kontrak dan teruji `AT-PP-83`. Akibatnya, setiap perubahan saringan kini memanggil ringkasan tiga kali, bukan sekali |
| 3 | Layar anak Rincian Kebutuhan Bagian berubah. (a) Kebutuhan menjadi tab Semua/Barang/Jasa beserta jumlah, tidak lagi daftar pilihan di baris saringan. (b) Keterangan "a disetujui · b menunggu · c histori sesuai filter" diganti empat kartu ringkasan. (c) Ajakan "Klik nama barang/jasa…" pindah ke deskripsi kartu saringan | `PBJ-DEC-145` ("baris filter yang sama…, keterangan 'a disetujui · b menunggu · c histori sesuai filter'"); `03-frontend-architecture.md` Amendment 7 Desember, skema layar anak; `AT-PP-86` | **Menyimpang dari teks keputusan yang approved.** Data dan sumbernya sama, tetapi isi wilayah layar berbeda dari yang tertulis. Pengguna sendiri adalah pemilik keputusan, jadi ini bukan pelanggaran kewenangan. Yang kurang adalah catatannya (G-B1) |
| 4 | Rincian rencana draf: isian baris pindah dari baris tabel ke satu kartu per baris. Field tetap Barang/Jasa, Spesifikasi, Jumlah, Harga Perkiraan, Bulan Dibutuhkan, Sumber Dana, dan Alasan. Pesan `PBJ-VAL-042` tampil di dalam kartu. Tabel baca-saja tidak berubah | `PBJ-FE-002`; `PBJ-PP-VAL` 1.3 | Sesuai. Rupa saja; galat per baris tetap tampil |
| 5 | Judul kartu saringan menjadi "Daftar …" beserta deskripsi | `PBJ-FE-002` | Sesuai |

**Kepatuhan rupa:** 13 kelas CSS baru (`cardHeading`, `lineEditor*`) memakai token warna, huruf, dan jarak. Tidak ada
yang menimpa base component. ESLint pada 9 berkas JS/JSX kedua commit: exit 0 (dijalankan agent 14 Desember 2026).

**Build:** agent tidak menjalankan build. Artefak `.next` menunjukkan build selesai pukul 16.15.08, sesudah HEAD
`6448366a2` (16.10.54):

- `BUILD_ID` ada dan `trace-build` lengkap (`run-turbopack` 91,2 detik, `run-typescript`, `static-check`,
  `static-generation`, `output-standalone`; `next-build` 169,5 detik);
- chunk memuat teks dari `e96ca9209` ("Daftar Pengajuan Rencana Kebutuhan") dan dari `6584500f6` ("Total Rincian");
- route `need-plans` dan `need-plans/units/[slug]` ada di `app-path-routes-manifest.json`.

**Bukti yang ditandai `STALE` sebagian** (endpoint dan logika data tidak berubah, sehingga bukti backend tetap berlaku):

| Bukti | Bagian yang basi | Bagian yang tetap berlaku |
| --- | --- | --- |
| `FE-PBJ-012` S1–S5 (7 Desember 2026) dan `AT-PP-86` | Letak tab (S1, S3); label pilihan Kebutuhan (S3); keterangan dan ajakan klik di layar anak (S4) | Kolom, status ringkas, hero, Buka Dokumen, Kembali, panel catatan, baris total, cakupan `rdrB` (S7) |
| `FE-PBJ-012` S6b dan `FE-PBJ-006` (isian baris rencana draf) | Bentuk isian baris dan letak galat per baris | Tombol Kembali, Simpan draf, Ajukan, Batalkan |
| `FE-PBJ-010` P1–P3 (tab Pengajuan / Riwayat Pengajuan) | Letak dan penanda tab | Isi daftar dan saringan `view` |

### 11.3 Bukti task, grafik, dan hash

| Pemeriksaan | Hasil |
| --- | --- |
| Task roadmap revisi 4 | 30 task (18 BE, 12 FE): 29 ✅, 1 ⛔ (`BE-PBJ-018`). Slice ini: `BE-PBJ-016` ✅, `BE-PBJ-017` ✅, `FE-PBJ-012` ✅, `BE-PBJ-018` ⛔ |
| Laporan tracked | 29/29 task ✅ punya laporan (17 BE, 12 FE). `BE-PBJ-018` ⛔ belum dikerjakan, jadi belum ada laporan |
| Grafik urutan dependency | BE 23 pasangan dan FE 26 pasangan; keduanya sama dengan kolom `Dependency`. Tanda node, tabel task, tabel gelombang, dan judul kartu cocok untuk `BE-PBJ-015`..`018` dan `FE-PBJ-010`..`012` |
| Traceability | Baris `BE-PBJ-013`, `014`, `016` dan `FE-PBJ-010`, `011`, `012` menaruh ✅ di kolom Bukti, tidak di sebelah task ID pada kolom Task. Tanpa dampak perilaku (G-B6) |
| Hash artefak manifest | Roadmap 3/3 cocok. Desain 7/15 cocok. 8 berkas berbeda (`02-backend`, `03-frontend`, API, STATE, VAL, PERM, TEST, alur rencana kebutuhan), dan seluruh perbedaannya berasal dari amandemen yang `approved` (`7be8498bd`, `bdd7a9857` 30 November; `687ddce4d` 7 Desember). Masukan 4/4 berbeda karena dokumen modul bersama berubah. Manifest belum disegarkan (G-B5) |

### 11.4 Skor per dimensi (slice ini)

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi/desain | 20 | 15 | `PBJ-DEC-144`..`147` `approved`; API 1.6 dan TEST 1.5 `approved`; Amendment 7 Desember `02-backend`/`03-frontend` | Layar anak menyimpang dari `PBJ-DEC-145` (G-B1); kontrak F-2 belum ada (`BE-PBJ-018` ⛔); `PBJ-PP-TEST` belum punya `AT-PP` untuk unggah 201 dan `errors.code`; teks `AT-PP-73` (G-A5) |
| Backend | 25 | 23 | `BE-PBJ-016` ✅ 7/7; `BE-PBJ-017` ✅ 16/16 + regresi 2/2 + layar 3/3; QBE Strict `PASS`; kode `ProcurementManagement` tidak berubah sejak diuji | `BE-PBJ-018` ⛔ (1 dari 3 task backend slice) |
| Frontend | 20 | 15 | `FE-PBJ-012` ✅ 9/9; commit pengguna lulus ESLint dan tercakup build 16.15 | Layar baru belum diuji; bukti layar `STALE` sebagian; perubahan di luar roadmap tanpa laporan (G-B2) |
| Integrasi/runtime | 20 | 12 | `PBJ-PR`/`PBJ-PAGU` lewat `Wfl` sesudah merge (fixture kontrak 11–14 Desember); unggah lampiran 201 dipakai ulang fixture `FE-PBJ-KP-011` | Konfigurasi `PBJ-RKB` produksi (K-A1); alur `PBJ-RKB` belum diulang sesudah merge (G-B4); data uji tersisa (G-B3) |
| Verifikasi | 15 | 11 | `AT-PP-81`..`85` 5/5 tetap berlaku; `AT-PP-53`..`56`, `79`, `80` diulang `BE-PBJ-017` | `AT-PP-86` `STALE` sebagian; UAT 0/16 |
| **Total** | 100 | **76** | | |

**Kemajuan scaffold:** 29/30 task ✅ dengan laporan, grafik cocok, build terbaru mencakup HEAD.
**Kesiapan ujung-ke-ujung:** belum. Persetujuan `PBJ-*` dan hak akses produksi belum dikonfigurasi, dan layar terbaru
belum diuji.

### 11.5 Keadaan syarat (`SELECT` 14 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| K-1 | Terbuka | 5/5 definisi (`PBJ-PR`, `PBJ-PR-MENDESAK`, `PBJ-RKB`, `PBJ-RPK`, `PBJ-PAGU`) `Draft` dan tidak aktif; 0 baris matriks aktif. Baris tidak aktif yang tersisa adalah sisa uji: `PBJ-PR` 134, `PBJ-PAGU` 35, `PBJ-RKB` 30. Seluruh `PBJ-*`: 0/13 aktif; matriks `UJI-*` aktif 0 |
| K-2, K-A2 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif. `ProcurementNeedPlan` punya 8 aksi (`Create`, `FinanceCorrect`, `Read`, `ReadAllUnits`, `ReadAmount`, `Revise`, `Submit`, `Update`) |
| K-3 | Terbuka | `owners.security` di manifest masih "belum ditetapkan" |
| K-4 | Terbuka | Tidak ada catatan UAT baru; 0/16 |
| K-A1 | Terbuka | Langkah `PBJ-RKB`: (1) kode `PBJ_RKB_01`, yaitu bentuk yang sudah dinormalkan master `Wfl`, ditoleransi `BE-PBJ-015`; sumber `ApprovalMatrix`. (2) `PBJ-RKB-02` bersumber `Position` tanpa jabatan. (3) `PBJ-RKB-03` bersumber `Position` tanpa jabatan dan tidak aktif. Role `DepartmentHead`/`FinanceOfficer` tetap tidak ada; `UnitHead`/`FinanceManager` ada |

### 11.6 Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak | Diarahkan ke |
| --- | --- | --- | --- | --- |
| G-B1 | Desain/keputusan | Layar anak Rincian Kebutuhan Bagian (`6584500f6`) berbeda dari teks `PBJ-DEC-145`, skema layar anak di `03-frontend-architecture.md`, dan langkah `AT-PP-86`: keterangan menjadi kartu ringkasan, saringan Kebutuhan menjadi tab | Dokumen approved tidak lagi menggambarkan layar. Agent atau penguji berikutnya bisa "memperbaiki" layar kembali ke bentuk lama | `grill-me` amendment pass untuk mencatat keputusan pengguna (menggantikan sebagian `PBJ-DEC-145`), lalu `design-business-module` untuk menyelaraskan skema `03-frontend` dan `AT-PP-86` |
| G-B2 | Frontend/test | `6584500f6` dan `e96ca9209` dibuat di luar roadmap, tanpa task dan laporan. Build dan lint ada, uji layar belum | Regresi layar, misalnya galat per baris di kartu isian atau tab yang terkunci saat memuat, belum diperiksa siapa pun | `plan-module-delivery`: satu task validasi frontend yang menyerap kedua commit (uji ulang `AT-PP-86`, isian baris draf dengan `PBJ-VAL-042`, tab Pengajuan/Riwayat; aktor non-SuperAdmin; fixture lewat API; cleanup soft-delete), lalu `build-module-frontend` |
| ~~G-B3~~ (dibersihkan 14 Desember 2026: 20 rencana, 27 baris rencana, 2 lampiran, 11 barang katalog, 7 jabatan, 5 unit) | Data uji | Fixture 30 November tersisa aktif: 20 `PrcNeedPlan` milik unit `TEST-PBJ RKB Unit A* 20261130*` yang unitnya sudah dihapus lunak (4 `APPROVED`, 6 `PENDING_APPROVAL`, 5 `DRAFT`, 5 `CANCELLED`); 11 katalog `KTL-000046`..`056`; 5 unit `TEST-PBJ … Uji 20261116105234` (`DPT-RSMMC-00025`..`29`). Pembersihan G-A7 hanya mencakup unit, jabatan, pegawai, akun, dan policy | Pembaca `ReadAllUnits` melihat kelompok "TEST-PBJ RKB Unit A …" di Ringkasan Per Bagian dev, karena layanan ringkasan tidak menyaring unit yang dihapus. Katalog aktif 11/11 adalah barang uji, sehingga G-11 (katalog nyata kosong) tetap berlaku | Pengguna (izin soft-delete data uji); agent menyiapkan dry run lebih dulu |
| G-B4 | Integrasi | Alur tiga tahap `PBJ-RKB` (visibilitas bertahap, Review Keuangan) belum diulang sesudah merge `Wfl` `46ad1a832` | Risiko rendah: perubahan `Wfl` bersifat tambahan, dan `PBJ-PR`/`PBJ-PAGU` sudah terbukti sesudah merge | Uji ulang `AT-PP-68` bersamaan dengan konfigurasi K-A1 |
| G-B5 | Dokumentasi | Manifest sub-modul: SHA `db69255bb`/`1bf688861`, catatan readiness "belum diaudit", hash artefak 8/18 dan masukan 4/4 belum disegarkan. Baris K-01..K-04 di `02-module-map.md` bagian 4 masih "Dirancang" padahal sudah dibangun | Pembaca manifest mendapat snapshot lama | `manage-module-blueprint` |
| G-B6 | Dokumentasi delivery | Tanda ✅ pada `requirement-traceability.md` untuk enam task revisi 2026-11-30 dan 2026-12-07 ada di kolom Bukti, tidak di sebelah task ID | Kecil; status tetap terbaca | `plan-module-delivery` (baris status saja) |
| Lanjutan | Kontrak/test | `BE-PBJ-018` ⛔ menunggu kontrak F-2. `PBJ-PP-TEST` belum punya `AT-PP` untuk unggah 201 dan `errors.code`. Teks `AT-PP-73` (G-A5) | Pengguna tanpa hak ubah atas dokumen draf tetap membaca "Dokumen sudah final" | `design-business-module` (satu amandemen API/VAL/TEST, digabung dengan G-B1) |

### 11.7 Syarat tambahan

| ID | Syarat | Pemilik | Mitigasi sampai terpenuhi |
| --- | --- | --- | --- |
| K-B1 | Catat keputusan tampilan layar anak dan selaraskan `03-frontend`/`AT-PP-86` (G-B1) | Pengguna (pemilik keputusan); `grill-me`, `design-business-module` | Layar sekarang dianggap benar; jangan dikembalikan ke bentuk lama tanpa keputusan |
| K-B2 | Uji layar ulang perubahan pengguna lewat satu task validasi (G-B2) | `plan-module-delivery`, `build-module-frontend` | Endpoint dan izin tidak berubah; build dan lint lulus |
| ~~K-B3~~ | Selesai 14 Desember 2026 (bagian 11.10) | Pengguna (izin soft-delete) | — |
| K-B4 | Ulangi `AT-PP-68` sesudah K-A1 dikonfigurasi (G-B4) | Admin `Wfl`, lalu agent | Definisi `PBJ-RKB` tidak aktif, jadi pengajuan ditolak 409 `PBJ-VAL-091`, tidak salah rute |

### 11.8 Pemeriksaan tingkat modul (`COMPOSITE`)

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13. `02-module-map.md` bagian 4 (terakhir berubah `1175a5803`) memetakan K-01..K-13 ke pemilik. Slice ini tidak menambah kemampuan |
| Tabel bertuan ganda | 0. `BE-PBJ-016` dan `BE-PBJ-017` tidak menambah tabel atau migration. Tabel lampiran `Common` tetap milik sub-modul ini |
| Sub-modul lain | `pemilihan-penyedia` `READY_WITH_CONDITIONS` (3 Desember 2026), `manajemen-vendor` `READY_WITH_CONDITIONS`, `kontrak-pelaksanaan` `READY_WITH_CONDITIONS` (14 Desember 2026) |

### 11.9 Langkah berikutnya (urut dampak)

1. **Product Owner + admin `Wfl`:** isi matriks `PBJ-*` dari SOP; isi jabatan langkah `PBJ-RKB-02`/`03`; aktifkan
   definisi (K-1, K-A1). Sesudah itu ulangi `AT-PP-68` (K-B4).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-039` dan izin Keuangan/pihak terkait (K-2, K-A2).
3. ~~**Pengguna:** beri izin soft-delete data uji tersisa (K-B3).~~ Selesai 14 Desember 2026 (bagian 11.10).
4. **`grill-me` amendment pass**, lalu **`design-business-module`**: catat keputusan layar anak (K-B1). Dalam amandemen
   yang sama, tulis kontrak F-2 serta `AT-PP` untuk unggah 201 dan `errors.code`, lalu rapikan teks `AT-PP-73`. Ini
   membuka `BE-PBJ-018`.
5. **`plan-module-delivery`:** tambah satu task validasi frontend untuk kedua commit pengguna (K-B2), dan rapikan tanda
   traceability (G-B6).
6. **`manage-module-blueprint`:** segarkan manifest sub-modul dan modul ke `c07d3052a`/`6448366a2`, hash, catatan
   readiness, serta baris K-01..K-04 peta modul (G-B5).
7. **Product Owner:** tunjuk pemilik keamanan (K-3), lalu jalankan UAT (K-4).

### 11.10 Tindak lanjut sesudah audit

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 14 Desember 2026 | K-B3 (G-B3) | Hapus lunak dengan `cleanup_pp_residue.py`. Dry run `SELECT` dijalankan lebih dulu, lalu apply dalam satu transaksi sesudah izin pengguna. Jumlah yang dihapus lunak: 20 `PrcNeedPlan`, 27 `PrcNeedPlanLine`, 2 `PrcAttachment` (lampiran rencana), 11 `MstProcurementItem` (`KTL-000046`..`056`), 7 `MstPosition`, dan 5 `MstDepartment` (`DPT-RSMMC-00025`..`29`, kode diberi akhiran `-DEL-20261116105234`). Pengaman lulus: barang uji hanya dipakai baris rencana uji, dan tidak ada baris aktif lain yang menunjuk unit atau jabatan 16 November. `SELECT` sesudahnya: rencana aktif 0, baris rencana aktif 0, katalog aktif 0, lampiran rencana aktif 0, unit dan jabatan `TEST-PBJ` aktif 0. Dibiarkan sebagai jejak: 53 riwayat dokumen dan 13 instance `Wfl` (6 `InProgress`, penerimanya akun uji nonaktif dan terkunci) | Agent, atas izin pengguna |

Akibatnya, katalog aktif di dev sekarang 0 barang. Itu keadaan sebenarnya, karena katalog nyata belum diisi (G-11). Uji
layar berikutnya (K-B2) perlu membuat barang katalog sendiri lewat fixture API.

## 12. Audit ulang slice amandemen 14 dan 17 Desember 2026 — 17 Desember 2026

| Field | Nilai |
| --- | --- |
| Slice | (a) Amandemen 14 Desember 2026, `approved` 15 Desember: tampilan layar anak Rincian Kebutuhan Bagian (`PBJ-DEC-151`) dan sebab penolakan ubah lampiran (`PBJ-DEC-152`, `PBJ-ASM-010`). (b) Amandemen 17 Desember 2026 (`PBJ-DEC-153`): kalimat kontrak diselaraskan dengan perilaku sesudah `BE-PBJ-019`. (c) Roadmap revisi 5: `BE-PBJ-018` ✅, `FE-PBJ-013` ✅, `BE-PBJ-019` ✅. (d) Dampak `BE-PBJ-019`, yang belum di-commit, pada `kontrak-pelaksanaan`, `pemilihan-penyedia`, dan `manajemen-vendor` |
| Keputusan | `PBJ-DEC-151`, `PBJ-DEC-152`, `PBJ-ASM-010` (`approved` 2026-12-15); `PBJ-DEC-153` (`approved` 2026-12-17) |
| Kontrak | `PBJ-PP-API` 1.8, `-STATE` 1.1, `-VAL` 1.4, `-INT` 1.2, `-PERM` 1.5, `-TEST` 1.7, `-MVP` 1.1 (semua `approved`). Untuk baris lampiran kontrak: set `kontrak-pelaksanaan` 1.3 (`approved` 2026-12-17) |
| Source | Backend `14a8e3177` (`sukmagp`), ditambah 5 berkas `BE-PBJ-019` yang belum di-commit (+276/−0), 16 dokumen yang diubah, dan 2 laporan baru. Frontend `51ec9ca78` (`sukmagpV2`), ditambah 2 berkas `FE-PBJ-013` yang belum di-commit |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja dalam sesi baca-saja |
| Cara | Read-only: status, riwayat, dan diff Git; pembacaan kode; ESLint pada 5 berkas frontend; cap waktu artefak build; hash dokumen; `SELECT`. Pada audit ini agent tidak menjalankan build, dev server, migration, maupun uji layar. Hasil uji runtime yang dikutip berasal dari laporan task |
| Verdict slice | **`READY_WITH_CONDITIONS`** |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. K-B1 dan K-B2 ditutup. Masih terbuka: K-1..K-4 (bagian 6), K-A1, K-A2 (bagian 10.4), dan K-B4 (bagian 11.7). Bagian ini menambah K-C1..K-C3; K-C3 selesai 17 Desember 2026 (bagian 12.11) |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah. Keempat sub-modul `READY_WITH_CONDITIONS`; 0 kemampuan yatim; 0 tabel bertuan ganda |

**Ringkasnya:** ketiga task roadmap revisi 5 selesai, masing-masing dengan laporan dan hasil uji yang dicatat apa adanya.
Kedua gap layar dari bagian 11 sudah tertutup. Keputusan tampilan layar anak sudah dicatat (`PBJ-DEC-151`), dan layar
barunya sudah diuji ulang (`FE-PBJ-013`, Playwright 14/14). Kalimat kontrak tentang penolakan lampiran juga sudah sama
dengan perilaku server. Kesiapan belum naik karena tiga hal. Pertama, persetujuan `PBJ-*` dan hak akses produksi masih
kosong. Kedua, kode `BE-PBJ-019` dan perbaikan `FE-PBJ-013` belum di-commit, sehingga buktinya belum terkunci pada satu
SHA. Ketiga, satu commit pengguna di layar Rincian rencana draf membatasi isian Jumlah dan Harga dengan batas yang tidak
tertulis di kontrak mana pun.

**Contoh:** sebelum 16 Desember 2026, rekan satu unit yang mencoba mengunggah lampiran ke PR draf milik pengusul ditolak
409 dengan pesan "Dokumen sudah final; lampiran tidak dapat diubah." Pesan itu keliru, karena PR-nya masih draf. Sekarang
ia ditolak 403 `PBJ-VAL-084`, sebab ia memang tidak berhak mengubah PR itu, dan pesan server tampil di panel lampiran.
Pengusul yang mengunggah ke PR miliknya yang sedang diproses ditolak 409 `PBJ-VAL-083` dengan pesan bahwa PR sedang
diproses, bukan pesan "sudah final". Hal yang sama kini berlaku untuk 13 jenis dokumen di tiga sub-modul lain.

### 12.1 Dampak perubahan source

| Perubahan | Isi | Dampak pada sub-modul ini |
| --- | --- | --- |
| Backend `c07d3052a..14a8e3177` | `a9c1ca71e` (15 Desember, dokumen) dan `14a8e3177` (16 Desember). Commit kedua memuat kode `BE-PBJ-018`: enum `ProcurementAttachmentEditDenialReason` (`DocumentFinal`, `OutsideUploadWindow`, `NotPermitted`), record `ProcurementAttachmentEditDenial`, `GetEditDenialAsync` bawaan bernilai `DocumentFinal`, dan `ProcurementAttachmentForbiddenException` yang dipetakan ke 403 `PBJ-VAL-084`. `RequireAccessAsync` memilih 403 atau 409 menurut sebab dari penyedia. Controller menangkap 403 dan mendeklarasikannya pada `POST /` dan `POST /{id}/deactivate`. Empat penyedia sub-modul ini (PR, rencana kebutuhan, pagu, rencana paket) menimpa `GetEditDenialAsync` | Sesuai `PBJ-PP-VAL` 1.4 bagian 3.1 dan tabel sebab di amandemen 14 Desember `02-backend-architecture.md`. Tanpa model, migration, atau izin baru |
| Backend `BE-PBJ-019`, belum di-commit | 5 berkas: `ProcurementContractAccessProvider.cs` (7 penyedia), `ProcurementSourcingAccessProvider.cs` (3), dan tiga service vendor (3). Diff +276/−0 | Tidak ada baris yang dihapus, sehingga logika yang memberi hak Edit tidak berubah. 17 dari 17 penyedia yang terdaftar di DI kini menimpa `GetEditDenialAsync`. Rincian per penyedia ada di 12.7 |
| Build backend | DLL bertanggal 17 Desember 2026 09.58.56. Kelima berkas `BE-PBJ-019` terakhir diubah 16 Desember 14.59–15.00 | Uji API `BE-PBJ-019` (26/26) berjalan di atas kode yang sama dengan working tree sekarang |
| Frontend `6448366a2..51ec9ca78` | Dua commit pengguna. `f4402a80b` (15 Desember 09.30) mengubah 3 berkas: normalisasi isian Jumlah dan Harga Perkiraan di Rincian rencana draf. `51ec9ca78` (15 Desember 11.12) mengubah `z-index` kartu saringan di `base-data-components.module.css`. Menu: 0 baris Pengadaan berubah | `f4402a80b`: lihat G-C2. `51ec9ca78`: rupa saja, tanpa endpoint atau izin |
| Frontend `FE-PBJ-013`, belum di-commit | `need-plan-breakdown-summary.jsx` dan `need-plan-breakdown-utils.jsx`: kartu ringkasan menampilkan "—" (`NOT_APPLICABLE`, kini diekspor) bila ringkasan gagal dimuat, tidak lagi angka 0 | Sesuai keputusan pengguna yang dicatat di laporan `FE-PBJ-013` |
| Build frontend | `.next/BUILD_ID` bertanggal 16 Desember 2026 14.51.50, sesudah kedua berkas `FE-PBJ-013` terakhir diubah (14.36) dan sesudah `f4402a80b`/`51ec9ca78` | Build pengguna mencakup seluruh perubahan frontend di atas |
| ESLint (dijalankan agent 17 Desember 2026) | 2 berkas `FE-PBJ-013` dan 3 berkas `f4402a80b` | Exit 0 untuk keduanya |

### 12.2 Rantai requirement → kontrak → task → kode → bukti

| Requirement | Keputusan | Kontrak | Task | Kode | Bukti | Penilaian |
| --- | --- | --- | --- | --- | --- | --- |
| `AT-PP-86`, `AT-PP-87`: layar anak empat kartu ringkasan; tab Semua/Barang/Jasa berjumlah; tab halaman dan tab Pengajuan di dalam kartu saringan | `PBJ-DEC-151`; `PBJ-AC-049`, `046` | 03-FE Amendment 14 Desember 2026; API 1.6 tanpa perubahan; TEST 1.6 | `FE-PBJ-013` ✅ | Layar `6584500f6`/`e96ca9209` milik pengguna; perbaikan "—" di 2 berkas yang belum di-commit | Playwright 14/14 `PASS` dengan aktor non-SuperAdmin; angka kartu dan tab sama dengan respons `lines/summary`; keadaan memuat, gagal, `null`, dan 403 terbukti; build pengguna sesudah perbaikan | Lengkap. Snapshot belum terkunci (G-C1) |
| `AT-PP-88`: unggah sah 201 dan `errors.code` | `PBJ-DEC-144` F-1 | API 1.7 §Attachment; TEST 1.6 | `BE-PBJ-017` ✅ | `Common` | Uji API 16/16 (11 Desember 2026); jalur 201 diulang sebagai regresi oleh `BE-PBJ-018` dan `BE-PBJ-019` | Lengkap |
| `AT-PP-89`: tanpa hak ubah atas dokumen belum final → 403 `PBJ-VAL-084` | `PBJ-DEC-152` a; `PBJ-AC-050` | API 1.7; VAL 1.4 `084`; TEST 1.6 | `BE-PBJ-018` ✅ (PR), `BE-PBJ-019` ✅ (SPK) | `Common` (`14a8e3177`) dan penyedia | API: bagian PR 18/18, bagian SPK di 26/26; unggah, ganti versi, dan tarik semuanya 403 tanpa perubahan `PrcAttachment` | Lengkap |
| `AT-PP-90`: jendela unggah tertutup atau dokumen final → 409 `PBJ-VAL-083` dengan pesan per sebab | `PBJ-DEC-152` b | VAL 1.4 bagian 3.1 | `BE-PBJ-018` ✅, `BE-PBJ-019` ✅ | Empat penyedia sub-modul ini dan 13 penyedia sub-modul lain | PR, rencana kebutuhan (6/6 di `be018_rkb`), pagu, rencana paket; satu skenario per baris tabel sebab untuk 13 jenis dokumen | Lengkap |
| `AT-PP-91`: tanpa hak baca, atau unit lain | `PBJ-ASM-010`, `PBJ-DEC-152` c | VAL 1.4 | `BE-PBJ-018` ✅, `BE-PBJ-019` ✅ | `Common` | PR unit lain dan kontrak `PENDING_APPROVAL` (409, bukan 403) | Lengkap |
| `AT-PP-92`: panel lampiran frontend saat ditolak | `PBJ-DEC-152` (konsekuensi, dikoreksi `PBJ-DEC-153` c) | API 1.8 butir b; TEST 1.7 | `BE-PBJ-019` ✅ (tanpa perubahan source frontend) | Panel lampiran dan `InstanceAxios` yang sudah ada | Playwright 2/2: pada 403, pesan server tampil di panel dan induk tidak dimuat ulang; pada 409, kontrak dimuat ulang dan panel menjadi baca-saja | Lengkap. Notifikasi global tidak tampil karena `AccessDeniedListener` tidak dipasang. Itu delta yang diterima `PBJ-DEC-153`, bukan gap |

Sisa gap traceability bagian 3 tidak berasal dari slice ini: `PBJ-OQ-019` serta `AT-PP-45`/`46` sudah tercatat sebelumnya.

### 12.3 Bukti task, grafik, dan hash

| Pemeriksaan | Hasil |
| --- | --- |
| Task roadmap revisi 5 | 32 task (19 BE, 13 FE), semuanya ✅. Slice ini: `BE-PBJ-018` ✅ 16 Desember, `FE-PBJ-013` ✅ 16 Desember, `BE-PBJ-019` ✅ 17 Desember 2026 |
| Laporan tracked | 32/32 ada (19 BE, 13 FE). Laporan `BE-PBJ-019.md` dan `FE-PBJ-013.md` belum di-commit (G-C1) |
| Isi laporan | `BE-PBJ-018`: DLL 16 Desember 13.10; API 18/18; rencana 6/6; pengembalian `Wfl` diperiksa dengan `SELECT`; acceptance (1)–(6) terpenuhi. `FE-PBJ-013`: ESLint dan `lint:errors` exit 0; Playwright 14/14 pada run ketiga; acceptance (1)–(5) terpenuhi; `test:unit` `BLOCKED` karena pola glob di lingkungan Windows. `BE-PBJ-019`: DLL 17 Desember 09.58; API 26/26; Playwright 2/2; acceptance (1)–(6) terpenuhi |
| Grafik urutan dependency | BE 24 pasangan dan FE 27 pasangan, keduanya sama dengan isi kolom `Dependency`. Tanda node sama dengan tanda di kartu task |
| Tabel gelombang eksekusi | Baris `BE-PBJ-018` (gelombang 4), `BE-PBJ-019` (gelombang 5), dan `FE-PBJ-013` (gelombang 5) belum memuat ✅ dan tanggal, padahal baris lain memuatnya (G-C4) |
| Hash manifest | Sesudah penyegaran 17 Desember 2026: `kontrak-pelaksanaan` 20/20 dan `perencanaan-permintaan` 22/22 cocok. Laporan kesiapan ini tidak termasuk artefak yang di-hash, sehingga bagian ini tidak menggeser hash |

### 12.4 Skor per dimensi (slice ini)

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi/desain | 20 | 18 | `PBJ-DEC-151`..`153` dan `PBJ-ASM-010` `approved`; API 1.8, VAL 1.4, TEST 1.7 `approved`; set `kontrak-pelaksanaan` 1.3 `approved`; G-B1 ditutup | Batas isian Jumlah/Harga dari `f4402a80b` belum tertulis di kontrak (G-C2) |
| Backend | 25 | 23 | `BE-PBJ-018` ✅ (API 18/18, rencana 6/6); `BE-PBJ-019` ✅ (API 26/26 dan regresi 201); 17/17 penyedia menimpa; diff hanya penambahan; DLL mencakup source | 5 berkas `BE-PBJ-019` belum di-commit (G-C1) |
| Frontend | 20 | 16 | `FE-PBJ-013` ✅ (Playwright 14/14); ESLint exit 0 diulang agent; build pengguna mencakup perubahan | 2 berkas `FE-PBJ-013` belum di-commit (G-C1); `f4402a80b` tanpa task dan uji layar (G-C2); `test:unit` `BLOCKED` oleh lingkungan |
| Integrasi/runtime | 20 | 13 | Panel lampiran terhadap 403/409 dibuktikan lewat Playwright; jalur tiga langkah `PBJ-RKB` dilewati sesudah merge `Wfl` oleh fixture `FE-PBJ-013` dan `BE-PBJ-018` dengan matriks uji yang dicabut lagi | Konfigurasi produksi `PBJ-*` dan hak akses kosong (K-1, K-2, K-A1, K-A2); `AT-PP-68` belum diulang (K-B4); 2 lampiran uji tersisa (G-C3) |
| Verifikasi | 15 | 12 | `AT-PP-86`..`92` 7/7 `PASS` beserta laporan | UAT 0/16 (K-4) |
| **Total** | 100 | **82** | | |

**Kemajuan scaffold:** 32/32 task ✅ dengan laporan, grafik cocok, dan build terbaru mencakup source.
**Kesiapan ujung-ke-ujung:** belum. Persetujuan `PBJ-*` dan hak akses produksi belum dikonfigurasi, UAT belum berjalan,
dan bukti dua task terakhir belum terkunci pada commit.

### 12.5 Keadaan syarat (`SELECT` 17 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| K-B1 | **Ditutup** | `PBJ-DEC-151` `approved` 2026-12-15; 03-FE Amendment 14 Desember dan TEST 1.6 (`AT-PP-86`, `87`) menggambarkan layar yang sekarang; layar dibuktikan `FE-PBJ-013` ✅ |
| K-B2 | **Ditutup** | `FE-PBJ-013` ✅ 16 Desember 2026: Playwright 14/14 dengan aktor non-SuperAdmin, build pengguna sesudah perbaikan, dan data uji dihapus lunak. Kedua berkas perbaikan belum di-commit; syarat itu dipindah ke K-C1 |
| ~~K-B3~~ | Selesai 14 Desember 2026 | Bagian 11.10 |
| K-B4 | Terbuka | Bergantung pada K-A1. Risikonya turun: jalur tiga langkah `PBJ-RKB` sudah dilewati sesudah merge dengan matriks uji. Pemeriksaan visibilitas bertahap dan Review Keuangan (`AT-PP-68`) belum diulang |
| K-1 | Terbuka | 13 definisi `PBJ-*`, semuanya `Draft` dan tidak aktif; 0 matriks aktif. Baris matriks tidak aktif (sisa uji): `PBJ-PR` 143, `PBJ-PKT-PERSIAPAN` 51, `PBJ-PKT-PENETAPAN` 43, `PBJ-RKB` 41, `PBJ-PAGU` 38, `PBJ-KTR` 23, `PBJ-KTR-ADD` 10, `PBJ-KTR-PUTUS` 3, `PBJ-KTR-SELESAI` 3, `PBJ-RPK` 1, `PBJ-VND-BLOKIR` 1, `PBJ-PR-MENDESAK` 0, `PBJ-VND-BUKA` 0 |
| K-2, K-A2 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif. Kebijakan akses (semua controller) yang dibuat sejak 16 Desember: 473, 0 aktif |
| K-3 | Terbuka | `owners.security` di manifest masih "belum ditetapkan" |
| K-4 | Terbuka | UAT 0/16 |
| K-A1 | Terbuka | Langkah `PBJ-RKB`: (1) `PBJ_RKB_01`, sumber `ApprovalMatrix`, aktif; (2) `PBJ-RKB-02`, sumber `Position` tanpa jabatan, aktif; (3) `PBJ-RKB-03`, sumber `Position` tanpa jabatan, tidak aktif. Role `DepartmentHead` dan `FinanceOfficer` tetap tidak ada; `UnitHead` dan `FinanceManager` ada |

**Data uji sejak 16 Desember 2026:** 0 yang aktif dari `PrcContract` (5), `PrcPackage` (9), `PrcNeedPlan` (12),
`PrcPurchaseRequest` (3), `PrcBudget` (3), `PrcVendorProfile` (7), `MstDepartment` (25), dan akun (44). Unit
`TEST-PBJ` aktif: 0 dari 282. `PrcAttachment`: 2 dari 48 masih aktif (G-C3).

### 12.6 Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak | Diarahkan ke |
| --- | --- | --- | --- | --- |
| G-C1 | Source/snapshot | Kode `BE-PBJ-019` (5 berkas backend) dan perbaikan `FE-PBJ-013` (2 berkas frontend) belum di-commit. Demikian pula 16 dokumen blueprint yang diubah 15–17 Desember dan laporan `BE-PBJ-019.md`/`FE-PBJ-013.md` | Bukti uji menunjuk working tree, bukan SHA. Bila working tree hilang atau tertimpa merge, ✅ pada tiga task kehilangan kode yang dibuktikannya | Pengguna (commit kedua repository). Sesudah itu `manage-module-blueprint` mencatat SHA baru |
| G-C2 | Frontend/desain | Commit pengguna `f4402a80b` (15 Desember) di luar roadmap. Isian Jumlah dibatasi paling banyak 6 digit bulat dan 2 digit desimal (≤ 999.999,99), padahal kolom server `numeric(18,4)` dan kontrak hanya mensyaratkan > 0. Isian Harga Perkiraan dibatasi 10 digit (≤ Rp 9.999.999.999), padahal kontrak hanya mensyaratkan ≥ 0. Digit yang berlebih diabaikan tanpa pesan. Pesan "Jumlah harus lebih dari 0." ditambahkan di layar dan sesuai kontrak. Tanpa task, laporan, maupun uji layar; ESLint exit 0 dan tercakup build 16 Desember. Catatan kecil: komentar JSDoc "Saringan Kebutuhan" kini berada di atas `NEED_PLAN_LINE_INPUT_LIMITS`, bukan di atas `NEED_TYPE_OPTIONS` | Batas itu berlaku di layar, tetapi tidak tertulis di `PBJ-PP-VAL` maupun kamus data. Contoh: jumlah 0,125 meter sah di server, tetapi di layar digit ketiga di belakang koma hilang saat diketik. Angka ketujuh di depan koma juga hilang begitu saja | Pengguna memutuskan apakah batas itu aturan bisnis. Bila ya: `grill-me` lalu `design-business-module` untuk amandemen VAL, kamus data, dan 03-FE. Sesudahnya `plan-module-delivery` membuat satu task validasi frontend, dikerjakan `build-module-frontend` |
| ~~G-C3~~ (dibersihkan 17 Desember 2026, bagian 12.11) | Data uji | 2 `PrcAttachment` jenis `PBJ_BUDGET` dari uji `BE-PBJ-018` (16 Desember 13.59 dan 14.01 WIB) masih aktif. Induknya, dua pagu tahun 2027, sudah dihapus lunak pukul 14.10. Penyebabnya: daftar dokumen yang lampirannya dihapus di `cleanup_be018.py` tidak memuat ID pagu | Kecil. Kedua lampiran itu menempel pada pagu yang sudah dihapus lunak. Laporan `BE-PBJ-018` mencatat pembersihan selesai, padahal dua baris ini tertinggal | Pengguna (izin soft-delete); agent menyiapkan dry run `SELECT` lebih dulu |
| ~~G-C4~~ (selesai 17 Desember 2026, bagian 12.11) | Dokumentasi delivery | Tabel gelombang eksekusi: baris `BE-PBJ-018`, `BE-PBJ-019` (backend) dan `FE-PBJ-013` (frontend) belum memuat ✅ beserta tanggal | Kecil; status tetap terbaca dari kartu, grafik, dan register | `plan-module-delivery` (baris status saja) |
| G-C5 | Dokumentasi | Manifest sub-modul: `last_verified_at` 2026-12-14, catatan readiness masih menulis K-B2 "belum diaudit ulang", dan belum menunjuk bagian 12. Manifest modul dan `MODULE-STATUS.md` juga belum mencatat audit ini | Pembaca manifest mendapat keadaan syarat yang lama | `manage-module-blueprint` |

Delta yang **bukan** gap: notifikasi Akses Ditolak global tidak tampil pada 403 karena `AccessDeniedListener` tidak
dipasang di frontend. Delta itu disahkan `PBJ-DEC-153`. Bila listener kelak dipasang, `AT-PP-92` wajib ditinjau ulang
(`PBJ-DEC-153` d).

### 12.7 Temuan lintas sub-modul (`BE-PBJ-019`)

Bagian ini hanya mencatat temuan. Laporan kesiapan sub-modul lain tidak ditulis di sini.

| Sub-modul | Penyedia | Pemetaan sebab (cocok dengan `PBJ-PP-VAL` 1.4 bagian 3.1) | Regresi unggah sah | Dokumen sub-modul |
| --- | --- | --- | --- | --- |
| `kontrak-pelaksanaan` | 7 | Arsip kontrak: status menunggu persetujuan (kontrak, penyelesaian, pemutusan) → jendela tertutup; `DRAFT`/`RETURNED`/`ACTIVE` tanpa hak → 403; selain itu final. Addendum: `APPROVED`/`REJECTED` atau kontrak final → final; `DRAFT`/`RETURNED` pada kontrak `ACTIVE` tanpa hak → 403; selain itu jendela tertutup. Pemeriksaan: `RECORDED` pada kontrak belum final tanpa hak → 403; selain itu final, termasuk `CANCELLED`. NCR: `OPEN` pada kontrak belum final tanpa hak → 403; selain itu final. BAST, penyelesaian, pemutusan: selalu jendela tertutup dengan pesan tetap | `D-1`..`D-4`: 201 | Set kontrak 1.3 sudah diselaraskan (`PBJ-DEC-153`); manifest memuat blok dampak 17 Desember; G-09 selesai |
| `pemilihan-penyedia` | 3 | Paket: masih persiapan tanpa hak → 403; `PREPARATION_PENDING_APPROVAL`, `READY_FOR_RFQ`, `RFQ_OPEN`, `EVALUATION`, `AWARD_PENDING_APPROVAL` → jendela tertutup; selain itu final. RFQ: `FAILED`/`CANCELLED` atau paket sudah diputuskan → final; RFQ dapat diubah dan paket di tahap RFQ tanpa hak → 403; RFQ dapat diubah tetapi paket di luar tahap → jendela tertutup. Penetapan pemenang: selalu jendela tertutup | `REG-PS-PKG` 201 ×2, `REG-PS-RFQ` 201 | Kontrak tidak menyebut pesan `PBJ-VAL-083` per sebab, sehingga tidak ada kalimat yang bertentangan. Manifest belum mencatat SHA dan dampak `BE-PBJ-019`. Laporan `BE-PBJ-PS-006` mencatat perilaku 409 lama sebagai riwayat |
| `manajemen-vendor` | 3 | Dokumen vendor: `PENDING` tanpa hak → 403; selain itu final. Penilaian vendor: `DRAFT` tanpa hak → 403; selain itu final. Pengajuan status vendor: `PENDING_APPROVAL` → jendela tertutup; `DRAFT`/`RETURNED` tanpa hak → 403; selain itu final | `REG-VD` 201 ×4 | Sama dengan `pemilihan-penyedia`. Laporan `BE-PBJ-VD-004` mencatat perilaku lama sebagai riwayat |

Penilaian: siapa yang boleh mengubah lampiran tidak berubah di ketiga sub-modul. Yang berubah hanya kode status dan pesan
penolakan. Kesiapan ketiga sub-modul itu tidak turun karena perubahan ini. Manifest `pemilihan-penyedia` dan
`manajemen-vendor` perlu disegarkan lewat `manage-module-blueprint` sesudah G-C1 di-commit.

### 12.8 Syarat tambahan

| ID | Syarat | Pemilik | Mitigasi sampai terpenuhi |
| --- | --- | --- | --- |
| K-C1 | Commit 5 berkas `BE-PBJ-019`, 2 berkas `FE-PBJ-013`, dokumen blueprint, dan kedua laporan (G-C1) | Pengguna | Jangan merge atau mengganti branch sebelum commit. Build yang terpasang sekarang memuat kode yang sama |
| K-C2 | Putuskan batas isian Jumlah dan Harga, lalu catat dan uji (G-C2) | Pengguna (pemilik keputusan); `grill-me`, `design-business-module`, `plan-module-delivery` | Server tetap menerima nilai sampai batas kolom, jadi data dari jalur lain tidak tertolak. Yang terdampak hanya pengetikan di layar |
| ~~K-C3~~ | Selesai 17 Desember 2026 (bagian 12.11) | Pengguna (izin soft-delete) | — |

### 12.9 Pemeriksaan tingkat modul (`COMPOSITE`)

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13. `02-module-map.md` bagian 4 memetakan K-01..K-13 ke pemilik. Slice ini tidak menambah kemampuan |
| Tabel bertuan ganda | 0. `BE-PBJ-018` dan `BE-PBJ-019` tidak menambah tabel atau migration. Tabel lampiran `Common` tetap milik sub-modul ini; sub-modul lain hanya mengisi penyedia akses |
| Sub-modul lain | `pemilihan-penyedia` `READY_WITH_CONDITIONS` (3 Desember 2026), `manajemen-vendor` `READY_WITH_CONDITIONS`, `kontrak-pelaksanaan` `READY_WITH_CONDITIONS` (14 Desember 2026). Temuan 12.7 tidak menurunkan ketiganya |

### 12.10 Langkah berikutnya (urut dampak)

1. **Pengguna:** commit kedua repository (K-C1). Ini satu-satunya syarat yang menyangkut keutuhan bukti task.
2. **Product Owner + admin `Wfl`:** isi matriks `PBJ-*` dari SOP, isi jabatan langkah `PBJ-RKB-02`/`03`, lalu aktifkan
   definisi (K-1, K-A1). Sesudah itu ulangi `AT-PP-68` (K-B4).
3. **Admin Akses Role:** terapkan bundel `PBJ-DEC-039` dan izin Keuangan serta pihak terkait (K-2, K-A2).
4. **Pengguna:** putuskan batas isian Jumlah/Harga dari `f4402a80b` (K-C2). Bila dipertahankan, jalankan `grill-me`
   lalu `design-business-module`, kemudian satu task validasi lewat `plan-module-delivery`.
5. ~~**Pengguna:** beri izin soft-delete 2 lampiran pagu uji (K-C3).~~ Selesai 17 Desember 2026 (bagian 12.11).
6. **`manage-module-blueprint`:** catat audit ini di manifest sub-modul, manifest modul, dan `MODULE-STATUS.md`; segarkan
   SHA sesudah commit; segarkan manifest `pemilihan-penyedia` dan `manajemen-vendor` (G-C5, 12.7).
7. ~~**`plan-module-delivery`:** tanda ✅ dan tanggal di tabel gelombang untuk tiga task slice ini (G-C4).~~ Selesai 17 Desember 2026 (bagian 12.11).
8. **Product Owner:** tunjuk pemilik keamanan (K-3), lalu jalankan UAT (K-4).

### 12.11 Tindak lanjut sesudah audit

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 17 Desember 2026 | K-C3 (G-C3) | Hapus lunak dengan `cleanup_be018_pagu.py`. Dry run dijalankan lebih dulu dalam sesi baca-saja, lalu apply dalam satu transaksi sesudah izin pengguna. Pengaman lulus: kedua pagu induk (tahun 2027) sudah dihapus lunak; unitnya `TEST-PBJ BE018 IGD 20261216135919` dan `…140139`, keduanya sudah dihapus lunak; kedua lampiran dibuat 16 Desember 2026; pengunggahnya akun uji nonaktif; jumlah baris yang diubah wajib tepat 2. Dihapus lunak: 2 `PrcAttachment` jenis `PBJ_BUDGET` (`IsDelete` = true, `DeleteDateTime` 17 Desember 2026 10.51 WIB). `SELECT` sesudahnya: lampiran aktif pada kedua pagu 0; `PrcAttachment` aktif yang dibuat sejak 16 Desember 0 dari 48. Berkas fisik di `App_Data/procurement-attachments` dibiarkan sebagai jejak, sama dengan pembersihan sebelumnya | Agent, atas izin pengguna |
| 17 Desember 2026 | G-C4 | Tabel gelombang eksekusi diberi ✅ dan tanggal: `BE-PBJ-018` ✅ — 16 Desember 2026 (gelombang 4) dan `BE-PBJ-019` ✅ — 17 Desember 2026 (gelombang 5) di `backend-roadmap.md`; `FE-PBJ-013` ✅ — 16 Desember 2026 (gelombang 5) di `frontend-roadmap.md`. Task ID, nomor gelombang, kolom prasyarat, grafik, kartu, dan dependency tidak diubah. Hash kedua roadmap di manifest sub-modul disegarkan | `plan-module-delivery` |
| 17 Desember 2026 | K-C2 (G-C2), sebagian | Keputusan dicatat: `PBJ-DEC-154` (`approved`) di `00-interview-decisions.md`. Isinya: tanpa batas bisnis per unit, dijaga kapasitas kolom, desimal Jumlah mengikuti satuan (paling banyak 4), Harga dalam Rupiah penuh, ditegakkan server (422) dan layar, angka tidak diubah diam-diam, data lama diperiksa saat disimpan lagi; berlaku untuk semua isian Jumlah dan Harga Perkiraan di sub-modul ini. Batas `f4402a80b` digantikan. Kriteria baru `PBJ-AC-051`. Sisa sebelum K-C2 ditutup: amandemen kontrak (`design-business-module`), approval pemilik, task backend dan frontend (`plan-module-delivery`), lalu uji | `grill-me`, pengguna sesi |

Laporan `BE-PBJ-018` bagian pembersihan diberi catatan koreksi yang menunjuk ke baris pertama.

## 13. Audit ulang slice isian Jumlah dan Harga Perkiraan — 18 Desember 2026

| Field | Nilai |
| --- | --- |
| Slice | (a) Amandemen 17 Desember 2026: isian Jumlah dan Harga Perkiraan di sub-modul ini (`PBJ-DEC-154`, `PBJ-DEC-155`, `PBJ-AC-051`). (b) Roadmap revisi 6: `BE-PBJ-020` ✅ dan `FE-PBJ-014` ✅. (c) Tindak lanjut G-C2, K-C1, dan K-C2 dari bagian 12, serta syarat lain yang masih terbuka. (d) Dampak `ProcurementLineValueRules` dan perubahan util frontend bersama pada `pemilihan-penyedia`, `manajemen-vendor`, dan `kontrak-pelaksanaan` |
| Keputusan | `PBJ-DEC-154` (`approved` 2026-12-17); `PBJ-DEC-155` (`approved` 2026-12-17: approval kontrak beserta tiga butir konfirmasi, yaitu cek stok ikut aturan, field `isDecimalAllowed`, dan batas 15 digit khusus layar); `PBJ-AC-051` |
| Kontrak | `PBJ-PP-API` 1.9, `-VAL` 1.5 bagian 1.1, `-TEST` 1.8 (`AT-PP-93`..`98`), semuanya `approved` 2026-12-17 (`PBJ-DEC-155`). Amandemen 17 Desember 2026 di `02-backend-architecture.md`, `03-frontend-architecture.md`, dan `data/data-dictionary.md`, juga `approved`. Tidak berubah: `-STATE` 1.1, `-INT` 1.2, `-PERM` 1.5, `-MVP` 1.1 |
| Source | Backend `c89bd6d9` (`sukmagp`). Isinya memuat `c4941229` (kode `BE-PBJ-020`, 10 berkas `.cs`) dan laporan `FE-PBJ-014`. Ditambah 3 dokumen yang belum di-commit: `frontend-roadmap.md`, `requirement-traceability.md`, dan `FE-PBJ-014.md`, berisi tanda ✅ dan catatan pembersihan. Frontend `8d8229940` (`sukmagpV2`), bersih, memuat 11 berkas `FE-PBJ-014` |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja dalam sesi baca-saja |
| Cara | Read-only: status, riwayat, dan diff Git; pencarian source; cap waktu berkas, DLL, dan `.next/BUILD_ID`; hash dokumen; `SELECT`. Pada audit ini agent tidak menjalankan build, dev server, migration, uji API, maupun uji layar. Hasil uji yang dikutip berasal dari laporan task |
| Verdict slice | **`READY_WITH_CONDITIONS`** |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. G-C2, K-C2, dan G-C5 ditutup. K-C1 sudah ditutup 17 Desember 2026, dan kode slice ini pun kini ter-commit. Masih terbuka: K-1..K-4 (bagian 6), K-A1, K-A2 (bagian 10.4), dan K-B4 (bagian 11.7). Bagian ini menambah K-D1 |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah. Keempat sub-modul `READY_WITH_CONDITIONS`; 0 kemampuan yatim; 0 tabel bertuan ganda |

**Ringkasnya:** gap terakhir dari bagian 12 yang menyangkut isi fitur sudah tertutup. Batas isian dari commit `f4402a80b`
tidak tertulis di kontrak mana pun. Batas itu kini diganti aturan yang diputuskan pemilik, ditulis di kontrak, ditegakkan
server (`BE-PBJ-020`), dan dicerminkan layar (`FE-PBJ-014`). Keenam skenario uji `AT-PP-93`..`98` lulus. Kode kedua task
sudah ter-commit, dan yang diuji sama dengan yang di-commit. Kesiapan sub-modul tetap belum naik. Sebabnya bukan slice ini,
melainkan syarat lama yang berada di luar kode: persetujuan `PBJ-*` dan hak akses produksi masih kosong, UAT belum
berjalan, dan pemilik keamanan belum ditunjuk. Yang tersisa dari slice ini hanya urusan dokumen: tiga dokumen belum
di-commit, dan manifest belum mencatat SHA serta hash terbaru.

**Contoh:** sampai 17 Desember 2026, petugas unit yang mengisi Harga Perkiraan MRI Rp 25.000.000.000 tidak bisa
menyelesaikan ketikannya. Layar membuang digit ke-11 tanpa pesan, karena batasnya 10 digit. Jumlah 0,125 kg juga
terpotong menjadi 0,12. Sekarang kedua angka itu tersimpan persis: uji layar `P1-11`/`P1-12` mengirim Jumlah
[1234567, 1, 0.125] dan Harga [12500, 25000000000, 12500], lalu server menjawab 200. Sebaliknya, bila petugas menempel
"1,5" untuk barang bersatuan unit, isian itu ditandai dengan pesan yang sama dengan server, dan tombol Simpan ditahan.
Bila larangan itu dilewati lewat API, server menolak dengan 422 `PBJ-VAL-003` beserta nomor barisnya. Data di database
tidak berubah.

### 13.1 Dampak perubahan source

| Perubahan | Isi | Dampak pada sub-modul ini |
| --- | --- | --- |
| Backend `bf738ffb..c89bd6d9` | `c4941229` (18 Desember 10.29 WIB) memuat 10 berkas kode. `Common/Services/ProcurementLineValueRules.cs` baru (139 baris). Empat service memanggilnya: `ProcurementNeedPlanService` (simpan, ajukan, revisi, dan koreksi Keuangan), `ProcurementPackagePlanService`, `ProcurementPurchaseRequestService`, dan `ProcurementPurchaseRequestVerificationService` (cek stok). `ProcurementPlanConsolidationService` dan `ProcurementPlanQuotaService` hanya menambah proyeksi satuan. Tiga berkas DTO menambah `IsDecimalAllowed` pada `NeedPlanLineResponse`, `PackagePlanLineResponse`, `PlanConsolidationRow`, dan `PurchaseRequestLineResponse`. Commit yang sama juga memuat 11 dokumen. `c89bd6d9` (11.39 WIB) hanya memuat 3 dokumen: laporan `FE-PBJ-014`, roadmap frontend, dan traceability | Sesuai API 1.9, VAL 1.5 bagian 1.1, dan amandemen 02-BE. Tanpa model, migration, atau izin baru. `git status` tidak menunjukkan satu pun berkas kode yang berubah, jadi working tree sama dengan commit |
| Build backend | Source terakhir diubah 17 Desember 15.36. DLL bercap 18 Desember 10.03.35. Commit dibuat 10.29 tanpa perubahan kode sesudahnya | Uji API 22/22 `BE-PBJ-020` berjalan atas kode yang kini ter-commit |
| Frontend `7d165f877..8d8229940` | Satu commit pengguna (18 Desember 11.39 WIB), 11 berkas (+814/−146). Lima view dan `purchase-request-detail-view.jsx`; hook `use-purchase-request-detail.jsx` dan `use-procurement-options.jsx`; `procurement-constants.jsx` (hapus `NEED_PLAN_LINE_INPUT_LIMITS`); `procurement-utils.jsx` (fungsi baca, periksa, format, dan pemetaan 422); unit test baru | Sesuai amandemen 03-FE. Batas `f4402a80b` dicabut (13.5, G-C2) |
| Build dan uji frontend | Source terakhir diubah 10.48. Hasil akhir uji layar 11.19. Commit 11.39. `.next/BUILD_ID` 11.41.51 | Uji layar 40/40 berjalan atas isi yang sama dengan commit. Build pengguna dibuat sesudah commit |

### 13.2 Rantai requirement → kontrak → task → kode → bukti

| Requirement | Keputusan | Kontrak | Task | Kode | Bukti | Penilaian |
| --- | --- | --- | --- | --- | --- | --- |
| `AT-PP-93`: nilai besar, Jumlah 4 desimal, dan Harga Rupiah penuh tersimpan persis tanpa pembulatan | `PBJ-DEC-154` b, c; `PBJ-AC-051` | VAL 1.5 bagian 1.1; API 1.9; kamus data amandemen 17 Desember | `BE-PBJ-020` ✅ | `ProcurementLineValueRules`, `ProcurementNeedPlanService` | Uji API `PASS`; nilai di `PrcNeedPlanLine` sama persis dengan payload | Lengkap. Simpan menjawab 200, bukan 201; lihat G-D3 |
| `AT-PP-94` (a)–(g): satu pelanggaran per percobaan menghasilkan 422 dengan `errors.code` dan `errors.lineNo`, tanpa 500, dan baris serta `RowVersion` tidak berubah | `PBJ-DEC-154` c, d, e | VAL 1.5: `PBJ-VAL-002`, `003`, `004`, `013`, `014`, `015` | `BE-PBJ-020` ✅ | Sama | Uji API `PASS`; DB diperiksa dengan `SELECT` | Lengkap |
| `AT-PP-95`: aturan yang sama pada PR, koreksi Keuangan, rencana paket, dan cek stok; `PBJ-VAL-014` tidak pernah muncul di rencana paket | `PBJ-DEC-154` a; `PBJ-DEC-155` (cek stok ikut aturan) | API 1.9 | `BE-PBJ-020` ✅ | Empat service di 13.1 | Uji API `PASS` per endpoint | Lengkap |
| `AT-PP-96`: data lama tampil apa adanya; revisi dibuat tanpa pemeriksaan; Simpan atau Ajukan tanpa perbaikan ditolak | `PBJ-DEC-154` g | VAL 1.5; TEST 1.8 | `BE-PBJ-020` ✅ | Sama | Fixture dibuat lewat API pada build lama (run `20261217153040`); `AT-PP-96a`..`96e` `PASS` | Lengkap |
| Field baca-saja `isDecimalAllowed` pada empat response | `PBJ-DEC-155` (butir `isDecimalAllowed`) | API 1.9 | `BE-PBJ-020` ✅ | Tiga berkas DTO | Nilainya sama dengan `MstMeasurement.IsDecimalAllowed` satuan barangnya | Lengkap |
| `AT-PP-97`: Rincian rencana draf menampilkan angka apa adanya, menandai yang salah dengan pesan server, dan menahan Simpan/Ajukan | `PBJ-DEC-154` e, f; `PBJ-DEC-155` (batas 15 digit layar) | 03-FE amandemen 17 Desember; TEST 1.8 | `FE-PBJ-014` ✅ | `procurement-utils.jsx`, `need-plan-detail-view.jsx` | Uji layar `P1-00`..`P1-14` `PASS` dengan aktor non-SuperAdmin; unit test 10/10 | Lengkap |
| `AT-PP-98`: pola yang sama di Review Keuangan, PR beserta cek stok, rencana paket, dan Konsolidasi; data lama ditandai hanya di dokumen yang dapat diubah; 422 dipetakan ke baris atau ke dekat total | `PBJ-DEC-154` a, e, g | Sama | `FE-PBJ-014` ✅ | Lima view lain, `use-purchase-request-detail.jsx`, `lineValueErrorTarget` | `P2`..`P8` `PASS`, termasuk dokumen baca-saja tanpa tanda (`P2-01`, `P3-01`) | Lengkap |

Baris traceability `requirement-traceability.md` nomor 48 menunjuk kedua task dengan tanda ✅. Baris gap nomor 100 (fixture data lama `AT-PP-96`)
sudah dicoret di commit `c4941229`. Baris gap nomor 99 (`AT-PP-97`, `98` tanpa bukti) dicoret dan diberi tanggal
penutupan, tetapi perubahan itu, bersama baris 48 dan 77, termasuk 3 dokumen yang belum di-commit (G-D1).

### 13.3 Bukti task, grafik, dan hash

| Pemeriksaan | Hasil |
| --- | --- |
| Task roadmap revisi 6 | 34 task (20 BE, 14 FE), semuanya ✅. Slice ini: `BE-PBJ-020` ✅ dan `FE-PBJ-014` ✅, keduanya 18 Desember 2026 |
| Laporan tracked | 34/34 ada (20 BE, 14 FE), semuanya dilacak Git. `FE-PBJ-014.md` memuat perubahan yang belum di-commit, yaitu tanda ✅ dan catatan pembersihan (G-D1) |
| Isi laporan | `BE-PBJ-020`: DLL 18 Desember 10.03; uji API 22/22; acceptance (1)–(6) terpenuhi; konfigurasi `Wfl` uji dan satuan barang uji dikembalikan. `FE-PBJ-014`: ESLint atas 10 berkas exit 0 (0 error, 3 warning yang sudah ada di `7d165f877`); unit test baru 10/10; grep kriteria (3) bersih; uji layar 40/40; build pengguna berhasil; acceptance (1)–(5) terpenuhi. Unit test seluruh repository: 6.560 test, 169 gagal di modul lain (payroll, workforce, logistik, hemodialisa, rawat inap). Tidak satu pun test yang gagal mengimpor berkas yang berubah |
| Tanda status | `BE-PBJ-020` ✅ pada judul kartu, baris Status, grafik blok 6, tabel gelombang 7, dan tabel task. `FE-PBJ-014` ✅ pada kelima titik yang sama di `frontend-roadmap.md` |
| Grafik urutan dependency | Blok `FE-PBJ-014` memuat 4 pasangan (`FE-PBJ-005`, `008`, `011`, dan cermin `BE-PBJ-020 [BE]`), sama dengan kolom `Dependency`. Total frontend 31 pasangan, sesuai catatan roadmap. Blok `BE-PBJ-020` memuat 3 pasangan (`BE-PBJ-008`, `011`, `014`). Tanda node sama dengan tanda di kartu task |
| Hash masukan bersama | `00-interview-decisions.md` `47425ef82f10423f`, `01-existing-capability-map.md` `3de4f5d6607a4b06`, `02-requirement-completeness-assessment.md` `5e634a12558f7ff6`, `02-module-map.md` `57c946c427f44fde`. Keempatnya sama di manifest keempat sub-modul |
| Hash artefak sub-modul ini | 15/18 cocok. 3/18 bergeser karena tanda ✅ ditempel sesudah penyegaran manifest 17 Desember: `roadmap/backend-roadmap.md` (`934aea4cf3fa91a2` → `6d2064a9b36682d0`), `roadmap/frontend-roadmap.md` (`7e4f52506f1e0974` → `3e131b013bc705b0`), dan `roadmap/requirement-traceability.md` (`036be5f173c2ef88` → `be91aa6fa0b66580`). Lihat G-D2 |
| Hash sub-modul lain | `pemilihan-penyedia` 14/14, `manajemen-vendor` 15/15, `kontrak-pelaksanaan` 16/16 cocok |

### 13.4 Skor per dimensi (slice ini)

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi/desain | 20 | 19 | `PBJ-DEC-154`, `155`, dan `PBJ-AC-051` `approved`; API 1.9, VAL 1.5, TEST 1.8, serta amandemen 02-BE, 03-FE, dan kamus data `approved`; G-C2 ditutup | Dua kalimat kontrak berbeda dari perilaku as-is yang sudah tercatat (G-D3) |
| Backend | 25 | 24 | `BE-PBJ-020` ✅ (uji API 22/22, acceptance 6/6); kode ter-commit `c4941229`; DLL mencakup source; hanya sub-modul ini yang memakai aturan baru | Catatan "belum di-commit" di laporan `BE-PBJ-020` bagian 7 kini sudah tidak berlaku. Riwayat dibiarkan; commit `c4941229` menjawabnya |
| Frontend | 20 | 18 | `FE-PBJ-014` ✅ (uji layar 40/40, unit 10/10, ESLint 0 error); kode ter-commit `8d8229940`; build pengguna sesudah commit | 3 dokumen belum di-commit (G-D1); 169 test gagal di modul lain tetap jadi kebisingan suite |
| Integrasi/runtime | 20 | 14 | Layar ke API ke DB dibuktikan di enam tempat isian. Jalur `PBJ-RKB` dilewati dengan matriks uji yang dicabut lagi (`wfl.before` = `wfl.after`). Data uji kedua run 0 yang tersisa | Konfigurasi produksi `PBJ-*` dan hak akses kosong (K-1, K-2, K-A1, K-A2); `AT-PP-68` belum diulang (K-B4) |
| Verifikasi | 15 | 12 | `AT-PP-93`..`98` 6/6 `PASS` beserta laporan | UAT 0/16 (K-4) |
| **Total** | 100 | **87** | | |

**Kemajuan scaffold:** 34/34 task ✅ dengan laporan, grafik cocok, kode kedua repository ter-commit, dan build terbaru
mencakup source. **Kesiapan ujung-ke-ujung:** belum. Persetujuan `PBJ-*` dan hak akses produksi belum dikonfigurasi,
UAT belum berjalan, dan pemilik keamanan belum ditunjuk.

### 13.5 Keadaan syarat (`SELECT` 18 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| G-C2 | **Ditutup** | Batas `f4402a80b` digantikan `PBJ-DEC-154`. Di `8d8229940`: 0 `NEED_PLAN_LINE_INPUT_LIMITS`, `normalizeQuantityInput`, dan `normalizeRupiahPriceInput` di `src/`; 0 `type="number"` di view rencana dan PR yang dicakup task. Satu-satunya `type="number"` yang tersisa ada di `budget-detail-view.jsx` (Nilai Pagu), yang memang di luar cakupan. Komentar JSDoc "Saringan Kebutuhan" kembali berada di atas `NEED_TYPE_OPTIONS` |
| K-C1 | **Ditutup** (17 Desember 2026) | Commit `c6ae135fd` (backend) dan `34ce1d9f6` (frontend) adalah leluhur HEAD kedua repository. Kode slice ini pun sudah ter-commit (`c4941229`, `8d8229940`). Yang belum di-commit hanya dokumen (K-D1) |
| K-C2 | **Ditutup** | Keputusan dan kontrak `approved`; `BE-PBJ-020` ✅ dan `FE-PBJ-014` ✅; `AT-PP-93`..`98` 6/6 `PASS`; build pengguna kedua sisi berhasil; data uji dihapus lunak |
| G-C5 | **Ditutup** (17 Desember 2026) | Manifest sub-modul mencatat `last_verified_at` 2026-12-17 dan menunjuk bagian 12. `MODULE-STATUS.md` mencatat audit bagian 12. Keadaan sesudah bagian 13 dicatat di G-D2 |
| K-B4 | Terbuka | Bergantung pada K-A1. Slice ini tidak mengulang `AT-PP-68` |
| K-1 | Terbuka | Sama dengan 17 Desember: 13 definisi `PBJ-*`, semuanya `Draft` dan tidak aktif; 0 matriks aktif. Baris matriks tidak aktif `PBJ-RKB` naik dari 41 menjadi 50 dan `PBJ-RPK` dari 1 menjadi 2. Tambahan itu matriks uji yang dibuat 17–18 Desember (3 dan 6 baris `PBJ-RKB`, 1 baris `PBJ-RPK`) lalu dicabut dengan cara dinonaktifkan. Definisi lain tidak berubah |
| K-2, K-A2 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif |
| K-3 | Terbuka | `owners.security` di manifest masih "belum ditetapkan" |
| K-4 | Terbuka | UAT 0/16 |
| K-A1 | Terbuka | Langkah `PBJ-RKB` tidak berubah: (1) `PBJ_RKB_01`, sumber `ApprovalMatrix`, aktif; (2) `PBJ-RKB-02`, sumber `Position` tanpa jabatan, aktif; (3) `PBJ-RKB-03`, sumber `Position` tanpa jabatan, tidak aktif. Role `DepartmentHead` dan `FinanceOfficer` tetap tidak ada; `UnitHead` dan `FinanceManager` ada |

**Data uji:** fixture `BE-PBJ-020` run `20261217153040` dan `FE-PBJ-014` run `20261218110049`. Yang masih hidup: unit 0,
barang 0, rencana kebutuhan 0, PR 0, rencana paket `FE014` 0, dan akun aktif 0. Seluruh data `TEST-PBJ` lintas run
yang masih hidup: unit 0, barang 0, rencana paket 0, dan akun `test.pbj.*` aktif 0.

**Migration:** `BE-PBJ-020` tidak menambah migration. Migration terakhir di repository
(`20261216031855_AddCrmFoundationComplaintSurvey`) sudah tercatat di riwayat dev. Ada 5 migration modul lain
(`20261109110000`..`20261109150000`: benefit, layanan HR, dan kredensial) yang belum tercatat di riwayat dev. Tidak satu
pun milik Pengadaan, jadi bukan gap sub-modul ini. Catatan ini disimpan karena galat Postgres `42703` di dev pernah
bersumber dari migration tertunda seperti itu.

### 13.6 Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak | Diarahkan ke |
| --- | --- | --- | --- | --- |
| G-D1 | Dokumentasi/snapshot | 3 dokumen belum di-commit: `roadmap/frontend-roadmap.md` (tanda ✅ `FE-PBJ-014`), `roadmap/requirement-traceability.md` (baris 48, 77, 99), dan `task/report/frontend/FE-PBJ-014.md` (status ✅, baris build, dan catatan pembersihan). Bagian 13 ini juga belum di-commit | Kecil. Kode sudah terkunci di commit. Bila working tree hilang, yang hilang hanya tanda ✅ dan catatan pembersihan, sehingga roadmap di commit masih menulis `FE-PBJ-014` 🟡 | Pengguna (commit) |
| G-D2 | Dokumentasi | Manifest sub-modul ini: `backend_commit_sha` `bf738ffb` dan `frontend_commit_sha` `7d165f877`, padahal kini `c89bd6d9` dan `8d8229940`. Catatan roadmap "32/34", catatan readiness yang menunjuk bagian 12, dan 3 hash roadmap (13.3) juga belum diperbarui. Manifest modul dan `MODULE-STATUS.md` masih menulis "Task terbuka: `BE-PBJ-020` dan `FE-PBJ-014`" serta hitungan 19/20 BE. Manifest tiga sub-modul lain mencatat SHA `bf738ffb`/`7d165f877`. Kode ketiganya tidak berubah (13.7), jadi yang perlu disegarkan hanya SHA catatannya | Pembaca manifest mendapat hitungan task dan SHA yang lama | `manage-module-blueprint`, sesudah G-D1 di-commit |
| G-D3 | Kontrak (teks) | (a) `PBJ-PP-TEST` 1.8 `AT-PP-93` dan `AT-PP-96` mengharapkan `POST need-plans` dan `POST need-plans/{id}/revisions` menjawab 201. `PBJ-PP-API` baris 53 sudah mencatat as-is "`POST /` menjawab 200 (pola `ApiResponse` repository), bukan 201", dan server memang menjawab 200. (b) Amandemen 02-BE 17 Desember menyebut service PR berada di `Common/Services/`, padahal source-nya di `Request/Services/` | Tidak ada dampak perilaku; uji menilai 200 sebagai as-is. Pembaca kontrak bisa bingung | `design-business-module`: koreksi teks pada revisi kontrak berikutnya, tanpa mengubah perilaku |

Delta yang **bukan** gap, dicatat di laporan `BE-PBJ-020` bagian 7:

- Ajukan rencana paket kini mengurutkan baris seperti layar detail, supaya `lineNo` cocok dengan yang dilihat pengguna.
- Galat `PBJ-VAL-004` dan `005` pada PR tetap tanpa `lineNo`. Kontrak hanya mensyaratkan `lineNo` untuk `002` dan `003`.

### 13.7 Temuan lintas sub-modul

Bagian ini hanya mencatat temuan. Laporan kesiapan sub-modul lain tidak ditulis di sini.

| Area | Temuan | Dampak pada sub-modul lain |
| --- | --- | --- |
| Backend `ProcurementLineValueRules` | Kelas ini berada di folder bersama `Common/Services`, tetapi pemakainya hanya empat service sub-modul ini (`Planning` dan `Request`). Commit `c4941229` tidak menyentuh satu pun berkas di folder pemilihan penyedia, kontrak, atau vendor. Properti `IsDecimalAllowed` di `ProcurementMasterDataDtos.cs` sudah ada sebelumnya dan tidak diubah | Tidak ada. Isian harga dan jumlah di sub-modul lain tetap memakai aturannya sendiri |
| Ruang lingkup `PBJ-DEC-154` | Keputusan itu hanya berlaku untuk isian di sub-modul ini. Isian angka di sub-modul lain tidak tercakup, misalnya penawaran harga, negosiasi, persiapan paket (`pemilihan-penyedia`), serta addendum dan pemeriksaan (`kontrak-pelaksanaan`). Aturan isian di sana tidak diaudit di sini | Belum ada keputusan untuk menyeragamkan. Bila pemilik ingin aturan yang sama, misalnya Rupiah penuh untuk harga penawaran, perlu keputusan per sub-modul lewat `grill-me`. `ProcurementLineValueRules` bisa dipakai ulang tanpa memindahkan kepemilikan |
| Frontend `procurement-utils.jsx` | Diff `8d8229940` hanya menyentuh baris import dan rentang fungsi isian (baris lama 143–166 dan tambahannya). Dua fungsi ditulis ulang, `formatQuantityInput` dan `formatRupiahPriceInput`; pemakai keduanya hanya 6 berkas sub-modul ini. Dua fungsi dihapus, `normalizeQuantityInput` dan `normalizeRupiahPriceInput`; pemakainya 0 di `src/`. Fungsi yang dipakai sub-modul lain tidak berubah: `toNumber` (15 berkas kontrak dan pemilihan penyedia), `estimateLineTotal` (addendum kontrak, 2 berkas), dan `readApiError` (30 berkas pemilihan penyedia, kontrak, vendor, dan panel persetujuan) | Tidak ada perubahan perilaku pada ketiga sub-modul lain |
| Frontend `procurement-constants.jsx` | `NEED_PLAN_LINE_INPUT_LIMITS` dihapus; pemakainya 0 di `src/` | Tidak ada |

Penilaian: kesiapan `pemilihan-penyedia`, `manajemen-vendor`, dan `kontrak-pelaksanaan` tidak berubah karena slice ini.
Manifest ketiganya cukup disegarkan SHA-nya (G-D2).

### 13.8 Syarat tambahan

| ID | Syarat | Pemilik | Mitigasi sampai terpenuhi |
| --- | --- | --- | --- |
| K-D1 | Commit 3 dokumen G-D1 beserta bagian 13 ini, lalu segarkan manifest (G-D2) | Pengguna (commit); `manage-module-blueprint` (manifest) | Jangan merge atau mengganti branch sebelum commit. Kode yang dibuktikan sudah ter-commit, jadi risiko terbatas pada dokumen |

### 13.9 Pemeriksaan tingkat modul (`COMPOSITE`)

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13. `PBJ-DEC-154` mengubah aturan isian pada kemampuan yang sudah ada, tidak menambah kemampuan. Perubahan `02-module-map.md` sejak bagian 12 hanya hitungan task revisi 6 dan koreksi `pemilihan-penyedia` 25/25 (catatan hash di manifest) |
| Tabel bertuan ganda | 0. `BE-PBJ-020` tidak menambah tabel, kolom, atau migration |
| Sub-modul lain | `pemilihan-penyedia`, `manajemen-vendor`, dan `kontrak-pelaksanaan` tetap `READY_WITH_CONDITIONS`. Temuan 13.7 tidak menurunkan ketiganya |

### 13.10 Langkah berikutnya (urut dampak)

1. **Product Owner + admin `Wfl`:** isi matriks `PBJ-*` dari SOP, isi jabatan langkah `PBJ-RKB-02`/`03`, lalu aktifkan
   definisi (K-1, K-A1). Sesudah itu ulangi `AT-PP-68` (K-B4).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-039` dan izin Keuangan serta pihak terkait (K-2, K-A2).
3. **Product Owner:** tunjuk pemilik keamanan (K-3), lalu jalankan UAT (K-4). Skenario UAT isian Jumlah dan Harga
   dapat memakai contoh `AT-PP-97`/`98`.
4. **Pengguna:** commit 3 dokumen G-D1 dan bagian 13 ini (K-D1).
5. **`manage-module-blueprint`:** catat audit ini dan SHA `c89bd6d9`/`8d8229940` di manifest sub-modul, hitung ulang
   3 hash roadmap, perbarui catatan roadmap menjadi 34/34, lalu perbarui manifest modul, `MODULE-STATUS.md`, dan SHA
   catatan tiga sub-modul lain (G-D2).
6. **`design-business-module`:** koreksi teks `AT-PP-93`/`96` (200 sebagai as-is) dan lokasi service PR di amandemen
   02-BE pada revisi kontrak berikutnya (G-D3). Tidak mendesak.
7. **Pemilik (opsional):** putuskan apakah aturan isian `PBJ-DEC-154` juga berlaku di sub-modul lain (13.7). Bila ya,
   mulai dari `grill-me` per sub-modul.

## 14. Catatan tinjauan keamanan pemilik — 18 Desember 2026

Bagian ini menambah, bukan menggantikan, bagian 1–13. Cakupannya syarat `K-3` (pemilik keamanan beserta tinjauan penjaga
lampiran dan cakupan unit, gap `G-03`) dan syarat `K-D1` dari bagian 13. Kemampuan, kontrak, dan kode tidak berubah.

### 14.1 Lingkup dan masukan

| Field | Nilai |
| --- | --- |
| Keputusan | `PBJ-DEC-156` (18 Desember 2026): Pengguna sesi (Product Owner Pengadaan) menjadi `owners.security` keempat sub-modul. Lembar keputusan `testing/security-review.md` bagian 5 diisi pemilik pada sesi yang sama: butir `P-1`..`P-4` semuanya **Cukup** bersyarat. Keduanya belum di-commit |
| Kontrak | Tidak berubah sejak bagian 13: `PBJ-PP-API` 1.9, `-VAL` 1.5, `-TEST` 1.8, `-PERM` sesuai manifest. Syarat peran pada butir `P-3` mengikuti `contracts/permission-audit-matrix.md` yang sudah disahkan |
| Source | Backend HEAD `3188cf3b` (`sukmagp`). `git diff e85f16b4..3188cf3b` di luar `docs` kosong, jadi kode yang dibaca sama dengan `e85f16b4`. Working tree hanya berisi dokumen: 7 berkas `PBJ-DEC-156` dan 4 berkas `security-review.md`. Frontend `8d8229940` (`sukmagpV2`), bersih |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja dalam sesi baca-saja |
| Cara | Read-only. Setiap butir dicocokkan dengan baris kode di `e85f16b4`, laporan task, dan `SELECT` hari ini. Riwayat Git berkas penjaga bersama diperiksa. Pada audit ini agent tidak menjalankan build, dev server, migration, uji API, maupun uji layar |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. `K-3` dan `K-D1` ditutup. Bagian ini menambah `K-E1` |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah. Keempat sub-modul `READY_WITH_CONDITIONS` |

**Ringkasnya:** sejak hari ini sub-modul ini punya pemilik keamanan yang sudah meninjau penjaganya. Pemilik menerima
penjaga lampiran dan cakupan unit untuk rilis pertama, beserta risiko sisanya. Yang belum ada tetap sama dengan bagian 13:
persetujuan `PBJ-*` dan hak akses produksi belum dikonfigurasi, dan UAT belum berjalan.

**Contoh:** pemilik tahu bahwa lampiran PR tidak dipindai virus. Pemilik menerimanya karena berkas hanya bisa diunduh,
tidak dibuka langsung di peramban, dan `.html` atau `.exe` yang menyamar sebagai PDF sudah ditolak (`AT-PP-53`).
Sebagai gantinya, pemilik meminta konfigurasi lampiran di produksi dijaga admin server (`K-E1`).

### 14.2 Rantai bukti per butir

| Butir | Keputusan pemilik | Penegakan di `e85f16b4` (relatif `Areas/Corporate/ProcurementManagement/`) | Bukti uji | Masih berlaku? |
| --- | --- | --- | --- | --- |
| `P-1` Pemeriksaan berkas lampiran (kode bersama) | Cukup, risiko sisa diterima | `Common/Services/ProcurementAttachmentService.cs` baris 59 (10 MB), 62 (daftar ekstensi), 145 (unggah), 217 (SHA-256), 442 (tanda tangan berkas), 499 (penjaga jalur) | `AT-PP-53`, `54` (`BE-PBJ-004`, `BE-PBJ-017`) | Ya. Sejak `BE-PBJ-017`, berkas ini hanya berubah di `14a8e317` (`BE-PBJ-018`, pemisahan alasan 403/409), dan uji `BE-PBJ-018` mengulang `AT-PP-56` |
| `P-2` Hak lampiran per dokumen | Cukup | `ProcurementAttachmentService.cs` baris 379; penyedia akses PR `Request/Services/ProcurementPurchaseRequestService.cs` baris 315, Rencana Kebutuhan baris 294, Pagu baris 262, Rencana Paket baris 185 | `AT-PP-56`, `88`..`91` (`BE-PBJ-017`, `018`, `019`) | Ya |
| `P-3` Cakupan unit | Cukup, syarat peran mengikuti matriks | `Common/Services/ProcurementDataScopeService.cs` baris 47 dan 80; PR baris 748; riwayat persetujuan `Common/Services/ProcurementApprovalTimelineService.cs` baris 45 | `AT-PP-08` (`BE-PBJ-006`, `FE-PBJ-003`) | Ya. `ProcurementDataScopeService.cs` tidak berubah sejak `BE-PBJ-017` |
| `P-4` Lampiran tanpa pemilahan harga | Cukup, dengan arahan pengguna | Penyaring kategori hanya terdaftar untuk paket/RFQ dan kontrak (`ProcurementManagementServiceCollectionExtensions.cs` baris 144, 160) | Bukan syarat kontrak | Ya |

Pemeriksaan lintas sub-modul yang mendasari tinjauan (`security-review.md` bagian 3) juga masih berlaku: 32 controller
dan 299 action dengan 0 atribut akses menyimpang, 0 `AllowAnonymous`, 0 `IsInRole`, 30 nama Resource di source sama dengan
30 nama terdaftar di dev, dan 25/25 langkah `Wfl` `PBJ-*` di dev `AllowSelfApproval = false`.

### 14.3 Risiko sisa yang diterima pemilik

| Risiko | Keadaan | Kapan ditinjau ulang |
| --- | --- | --- |
| Tanpa pemindai virus; PDF hanya dicek 4 bita awal | Makro atau JavaScript di dalam berkas yang sah bentuknya tetap diterima | Bila ada insiden berkas berbahaya, atau sebelum layanan dibuka ke vendor dari luar |
| Berkas tidak dienkripsi di disk server aplikasi; berkas yang ditarik tetap ada di disk | Keamanan berkas bergantung pada hak akses sistem operasi dan cadangan server | Bila kebijakan retensi atau enkripsi rumah sakit berubah |
| Lampiran PR dan rencana tidak dipilah menurut harga | Surat penawaran vendor yang dilampirkan ke PR terlihat oleh rekan satu unit | Saat UAT (`K-4`); pengguna diarahkan untuk tidak melampirkannya |

### 14.4 Keadaan syarat (`SELECT` 18 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| K-3 | **Ditutup** | `PBJ-DEC-156` menetapkan pemilik keamanan. Pemilik meninjau `P-1`..`P-4` dan memutuskan Cukup bersyarat (14.2). Syarat perannya menempel ke `K-2`/`K-A2`, dan syarat konfigurasinya menjadi `K-E1` |
| K-D1 | **Ditutup** | Tiga dokumen G-D1 dan bagian 13 ter-commit di `e85f16b4`. Penyegaran manifest G-D2 ter-commit di `3188cf3b` |
| K-1, K-A1 | Terbuka | 13 definisi `PBJ-*`, semuanya tidak aktif; 0 matriks aktif |
| K-B4 | Terbuka | Bergantung pada K-A1 |
| K-2, K-A2 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif. Saat diterapkan, `ReadAllUnits` hanya diberikan sesuai matriks izin (syarat `P-3`) |
| K-4 | Terbuka | UAT 0/16. Arahan "jangan lampirkan surat penawaran harga vendor ke PR" (`P-4`) dimasukkan ke sosialisasi UAT |
| G-D1, G-D2 | **Ditutup** | Sama dengan K-D1 |
| G-D3 | Terbuka, tidak mendesak | Tidak berubah; tetap diarahkan ke `design-business-module` |

### 14.5 Syarat baru

| ID | Syarat | Pemilik | Mitigasi sampai terpenuhi |
| --- | --- | --- | --- |
| K-E1 | Sebelum rilis produksi, pastikan konfigurasi `Procurement:Attachment:*` tidak memperluas daftar ekstensi atau batas ukuran, dan folder penyimpanan tidak dapat diakses langsung dari web. Syarat ini berlaku untuk keempat sub-modul karena kode lampirannya bersama | Admin server, dengan konfirmasi pemilik keamanan | Nilai bawaan kode sudah aman: 6 ekstensi, 10 MB, `App_Data/procurement-attachments` |

### 14.6 Skor

| Dimensi | Bagian 13.4 | Sekarang | Alasan |
| --- | ---: | ---: | --- |
| Fondasi/desain | 19 | 19 | G-D3 masih terbuka |
| Backend | 24 | 24 | Tidak berubah |
| Frontend | 18 | 19 | G-D1 ditutup (dokumen ter-commit). Kebisingan 169 test modul lain tetap |
| Integrasi/runtime | 14 | 14 | Konfigurasi produksi `PBJ-*` dan hak akses masih kosong |
| Verifikasi | 12 | 12 | UAT 0/16 |
| **Total** | **87** | **88** | |

Penutupan `K-3` tidak menaikkan dimensi mana pun, karena bagian 13.4 tidak memotong skor untuk pemilik keamanan. Dampaknya
ada pada daftar syarat, bukan pada skor.

### 14.7 Pemeriksaan tingkat modul (`COMPOSITE`)

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13. `PBJ-DEC-156` keputusan kepemilikan keamanan, bukan kemampuan baru |
| Tabel bertuan ganda | 0. Tidak ada perubahan tabel |
| Sub-modul lain | Tinjauan pemilik dicatat di laporan masing-masing pada tanggal yang sama: `pemilihan-penyedia` bagian 10 (`K-4`/`G-04` ditutup), `manajemen-vendor` bagian 10 (`K-5`/`G-03` ditutup), `kontrak-pelaksanaan` bagian 11 (`K-4`/`G-04` ditutup). Ketiganya tetap `READY_WITH_CONDITIONS` |

### 14.8 Langkah berikutnya (urut dampak)

1. **Product Owner + admin `Wfl`:** isi matriks `PBJ-*` dari SOP, isi jabatan langkah `PBJ-RKB-02`/`03`, lalu aktifkan
   definisi (K-1, K-A1). Sesudah itu ulangi `AT-PP-68` (K-B4).
2. **Admin Akses Role:** terapkan bundel izin sesuai matriks, termasuk `ReadAllUnits` hanya untuk peran yang tercantum (K-2, K-A2).
3. **Admin server:** penuhi K-E1 sebelum rilis.
4. **Product Owner:** jalankan UAT beserta arahan lampiran `P-4` (K-4).
5. **Pengguna:** commit 7 dokumen `PBJ-DEC-156`, 4 berkas `security-review.md`, bagian ini, dan bagian baru di tiga laporan
   kesiapan sub-modul lain.
6. **`manage-module-blueprint`:** catat bahwa tinjauan pemilik selesai di manifest keempat sub-modul, manifest modul, dan
   `MODULE-STATUS.md` (K-3 ditutup, K-E1 baru), lalu hitung ulang hash yang bergeser.
7. **`design-business-module`:** koreksi teks G-D3 pada revisi kontrak berikutnya. Tidak mendesak.
