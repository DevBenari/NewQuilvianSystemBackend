# Pemilihan Penyedia — Laporan Kesiapan

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, bentuk `COMPOSITE`; sub-modul `pemilihan-penyedia` (`PBJ-PS`), status desain `approved` (`PBJ-DEC-095`, 26 November 2026); registry submodule `Sourcing` (`Prc`) `ACTIVE` (`PBJ-DEC-096`) |
| Keputusan yang berlaku | `PBJ-DEC-066`..`097` untuk sub-modul ini, ditambah `PBJ-DEC-105` (label submenu final, 3 Desember 2026) dan dua keputusan pemilik 2 Desember 2026 yang dicatat di laporan task: endpoint calon evaluator (`BE-PBJ-PS-007` bagian 8) dan linimasa penetapan (`BE-PBJ-PS-013` bagian 8) |
| Kontrak yang berlaku | Set 1.0: `PBJ-PS-API` 1.0, `-VAL` 1.0, `-PERM` 1.0, `-MVP` 1.0; `-STATE` 1.1, `-INT` 1.1, `-TEST` 1.1 (`PBJ-DEC-097`) |
| Masukan desain | Hash 5 berkas **tidak cocok** dengan manifest: `00-interview-decisions.md`, `02-module-map.md`, `state-transition-matrix.md`, `integration-contract.md`, `acceptance-test-matrix.md` (keputusan baru `PBJ-DEC-097`/`105` dan versi 1.1). Isi yang bergeser sudah dicakup laporan task; desain inti tidak basi. Artefak lain cocok |
| Source yang diaudit | Backend `c2e29200` (branch `sukmagp`) + 6 berkas dokumen belum di-commit (laporan `FE-PBJ-PS-007`/`008`, roadmap, traceability, keputusan, status modul). Frontend `df22c4e92` (branch `sukmagpV2`) + 2 berkas belum di-commit (`menu-items.jsx`, `procurement-constants.jsx`; komentar `FE-PBJ-PS-008` saja). Manifest masih mencatat `45b22777`/`3e538667` |
| Lingkungan uji | `QuilvianNewDevSukma` (query baca-saja `SELECT` saat audit; data uji seluruh task sudah dibersihkan) |
| Tanggal audit | 3 Desember 2026 |
| Skill | `verify-module-readiness` (read-only terhadap source) |
| Verdict sub-modul | **`READY_WITH_CONDITIONS`** |
| Verdict modul | **`NOT_READY`** — diturunkan dari sub-modul terlemah; `kontrak-pelaksanaan` belum dimulai |

---

## 1. Ringkasan untuk pembaca umum

Kode `pemilihan-penyedia` sudah lengkap dan sudah diuji di lingkungan dev. Tim Pengadaan bisa menyusun paket dari
baris PR yang sudah disetujui, mengajukan persiapan paket, mengirim permintaan penawaran (RFQ) ke vendor yang layak,
mencatat penawaran, meminta evaluator teknis menilai tanpa melihat harga, menegosiasi, menetapkan penyedia lewat
persetujuan, lalu mencatat nomor PO dari BLM. Paket juga bisa dipecah atau dibatalkan, dan unit peminta melihat
ringkasan paket dari layar PR-nya tanpa harga.

Namun sub-modul ini **belum bisa dipakai pengguna nyata hari ini**, karena konfigurasinya belum diisi:

- **Penyetuju paket belum ditentukan.** Alur `PBJ-PKT-PERSIAPAN` dan `PBJ-PKT-PENETAPAN` masih `Draft`, tidak
  aktif, dan tidak punya baris matriks penyetuju aktif.
  **Contoh:** Tim Pengadaan selesai menyusun paket kursi roda dan menekan "Ajukan Persiapan". Sistem menjawab 409
  `PBJ-VAL-091` "Alur persetujuan pengadaan belum dikonfigurasi", dan paket tetap `DRAFT`. Ini disengaja: sistem
  lebih baik menolak daripada mengarang penyetuju.
- **Hak akses peran belum diterapkan.** Dari 37 aksi sourcing yang terdaftar di Akses Role, belum ada satu pun
  jabatan nyata yang diberi izin. Hanya SuperAdmin yang melihat menu Persiapan Pengadaan dan Penawaran & Pemilihan
  Penyedia.
- **Metode pengadaan masih contoh.** Dua metode yang ada bertanda contoh (`IsSample`), belum metode dan batas nilai
  dari SOP rumah sakit.
- **Pengguna bisnis belum menjalankan UAT**, dan penanggung jawab keamanan belum ditunjuk.

Begitu konfigurasi itu diisi, sub-modul ini siap dipakai sampai paket berstatus "Sudah dipesan". Kontrak,
pemeriksaan, dan serah terima (SPK, BAST) masih milik `kontrak-pelaksanaan`, yang belum dimulai.

---

## 2. Skor kesiapan per dimensi

Kemajuan scaffold (berkas, build) dipisahkan dari kesiapan ujung-ke-ujung. Setiap angka memakai denominator yang
disebut.

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi (registry, migration, skema, seeder, definisi `Wfl`) | 20% | 5 / 7 | Registry `Sourcing` `ACTIVE` (`AT-PS-60`); 3 migration Sourcing tercatat di `__EFMigrationsHistory` (`AddProcurementSourcingMasterData`, `AddProcurementPurchaseRequestLinePackage`, `AddProcurementSourcing`); skema cocok kamus data (`AT-PS-62`); seeder idempoten (`AT-PS-64`); 2/2 definisi `PBJ-PKT-*` beserta langkahnya ter-seed | Konfigurasi persetujuan: 0/2 definisi aktif, 0 baris matriks aktif (G-01). Metode pengadaan: 2/2 masih contoh (G-02) |
| Backend | 25% | 15 / 15 task; 82 / 82 endpoint berizin | Laporan `BE-PBJ-PS-001`..`015` (termasuk amandemen `007` dan `013`); 82 endpoint, semuanya punya `[AccessAction]` dan `[AccessPermission]`; 0 `AllowAnonymous`; 0 role hardcode (`IsInRole`, nama peran); QBE Strict `PASS` per task; build pengguna berhasil sesudah amandemen terakhir | `api-contract.md` belum mengikuti kode (G-06); `PUT /evaluators` belum membatasi ke calon (G-05) |
| Frontend | 20% | 8 / 8 task; 15 / 15 layar terjangkau | Laporan `FE-PBJ-PS-001`..`008`; ESLint exit 0 per task; `npm run build` pengguna berhasil sesudah `FE-PBJ-PS-007`; `AT-PS-63` Playwright 16/16 (8 butir menu berlabel final `PBJ-DEC-105` + 7 layar anak dari layar induknya, 0 `pageerror`) | Komentar `FE-PBJ-PS-008` belum di-commit (G-11); empat keterbatasan layar (G-10) |
| Integrasi dan runtime | 15% | 6 / 6 terbukti di dev; 0 / 2 alur dikonfigurasi produksi | `Wfl` persiapan dan penetapan dengan matriks uji (`AT-PS-15`..`18`, `43`); komitmen pagu lewat service pemilik (`AT-PS-44`, `52`, `55`); tandai/lepas baris PR (`AT-PS-01`..`06`, `52`); kelayakan vendor dari `manajemen-vendor` (`AT-PS-21`); lampiran paket/RFQ dengan lampiran harga tertutup (`BE-PBJ-PS-006`); regresi PR 10/10 sesudah perluasan baris PR (`BE-PBJ-PS-003`) | Matriks produksi `PBJ-PKT-*` (G-01); Akses Role (G-03) |
| Verifikasi penerimaan | 20% | 47 / 47 `AT-PS`; 0 / 14 `UAT-PS` | Bagian 3 | UAT pengguna belum dijalankan (G-09) |

**Kemajuan scaffold:** 23 / 23 task ✅, 23 / 23 laporan tracked ada, grafik urutan dependency kedua roadmap
memakai tanda yang sama dengan kartu task, tabel task, dan `requirement-traceability.md`.
**Kesiapan ujung-ke-ujung di lingkungan nyata:** belum, karena syarat K-1 sampai K-3 di bagian 6 belum terpenuhi.

---

## 3. Uji penerimaan (`AT-PS-*`)

Denominator: 47 skenario di `testing/acceptance-test-matrix.md` (`PBJ-PS-TEST` 1.1). Setiap skenario punya bukti
`PASS` di laporan task yang disebut. Uji runtime memakai akun non-SuperAdmin hasil fixture API dan matriks
`SpecificUser` uji yang dikembalikan sesudah uji.

| Kelompok | Jumlah | Terbukti penuh | Sebagian | Bukti utama |
| --- | ---: | ---: | ---: | --- |
| 1. Pembentukan paket (`01`..`06`) | 6 | 6 | 0 | `BE-PBJ-PS-005`, `BE-PBJ-PS-007`, `FE-PBJ-PS-002`, `FE-PBJ-PS-003` |
| 2. Persiapan dan persetujuan (`10`..`18`) | 9 | 9 | 0 | `BE-PBJ-PS-007`, `BE-PBJ-PS-008`, `FE-PBJ-PS-003` |
| 3. RFQ dan penawaran (`20`..`26`) | 7 | 7 | 0 | `BE-PBJ-PS-009`, `BE-PBJ-PS-010`, `FE-PBJ-PS-004` |
| 4. Evaluasi dan negosiasi (`30`..`35`) | 6 | 6 | 0 | `BE-PBJ-PS-011`, `BE-PBJ-PS-012`, `FE-PBJ-PS-005`, `FE-PBJ-PS-006` |
| 5. Penetapan dan komitmen (`40`..`46`) | 7 | 7 | 0 | `BE-PBJ-PS-012`, `BE-PBJ-PS-013`, `FE-PBJ-PS-006` |
| 6. PO, batal, pecah (`50`..`55`) | 6 | 6 | 0 | `BE-PBJ-PS-013`..`015`, `FE-PBJ-PS-007` |
| 7. Fondasi dan konformitas (`60`..`65`) | 6 | 6 | 0 | `BE-PBJ-PS-001`, `BE-PBJ-PS-004`, `FE-PBJ-PS-008`, build pengguna |
| **Total** | **47** | **47** | **0** | |

Catatan bukti:

- `AT-PS-31` (evaluator tidak menerima harga) diuji dari dua sisi: respons API evaluasi tidak memuat field harga,
  dan layar evaluasi tidak menampilkan angka rupiah (`BE-PBJ-PS-011`, `FE-PBJ-PS-005`).
- `AT-PS-52` diuji ulang sesudah koreksi asersi: membatalkan paket `AWARDED` melepas komitmen dan baris PR, tetapi
  status penetapan tetap Disetujui sebagai riwayat. Lihat G-07.
- `AT-PS-61` build frontend terakhir dijalankan pengguna sesudah `FE-PBJ-PS-007`. `FE-PBJ-PS-008` hanya mengubah
  komentar (ESLint exit 0); build tidak diulang untuk perubahan itu.

**UAT pengguna (`04-prd-to-mvp.md` bagian 18):** 0 dari 14 dijalankan oleh pengguna bisnis. Skenario agen mencakup
isi `UAT-PS-01`..`14`, tetapi UAT adalah penerimaan oleh pemilik proses, bukan oleh pengembang.

---

## 4. Definition of Done MVP (`04-prd-to-mvp.md` bagian 19)

| Butir | Status | Bukti |
| --- | --- | --- |
| Registry submodule `Sourcing` `ACTIVE` sebelum model pertama | Terbukti | `AT-PS-60`; `PBJ-DEC-096`; `BE-PBJ-PS-001` |
| Satu paket berjalan dari baris PR sampai `ORDERED` di dev | Terbukti di dev dengan matriks uji | `AT-PS-01`, `15`, `44`, `50`; `UAT-PS-03`, `09`, `11` belum |
| Evaluator tidak menerima harga dari API mana pun | Terbukti | `AT-PS-31` |
| Pencatat tidak dapat mengevaluasi; pengaju tidak dapat menyetujui | Terbukti | `AT-PS-30`, `AT-PS-16` |
| Jumlah komitmen = nilai penetapan per paket | Terbukti | `AT-PS-44` |
| Batal dan cabut melepas komitmen dan baris PR | Terbukti | `AT-PS-52`, `AT-PS-55` |
| Pecah paket tidak menurunkan metode | Terbukti | `AT-PS-53` |
| Seeder idempoten; master terisi | Sebagian | Seeder idempoten (`AT-PS-64`); jenis dokumen paket 6 aktif, dokumen wajib 4 aktif. Metode pengadaan 2/2 masih contoh (G-02) |
| Setiap layar terjangkau dari menu atau layar induk | Terbukti | `AT-PS-63` 16/16; label final `PBJ-DEC-105` (teks DoD masih menulis "menunggu `PBJ-OQ-038`", lihat G-08) |
| Build backend dan frontend sukses; skema sesuai kamus data | Terbukti | `AT-PS-61`, `AT-PS-62` (catatan build `FE-PBJ-PS-008` di bagian 3) |
| Regresi `perencanaan-permintaan` (PR, verifikasi, pagu) lulus setelah perubahan baris PR dan lampiran | Sebagian | Regresi PR 10/10 (`BE-PBJ-PS-003`); layar PR dan pagu diuji ulang di `FE-PBJ-PS-007`; komitmen pagu lewat `AT-PS-44`/`52`/`55`. Putaran regresi penuh `AT-PP-*` belum dijalankan |

---

## 5. Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak nyata | Arahkan ke |
| --- | --- | --- | --- | --- |
| G-01 | Data/konfigurasi | Definisi `PBJ-PKT-PERSIAPAN` dan `PBJ-PKT-PENETAPAN` `Draft`, tidak aktif; 0 baris matriks aktif (`PBJ-OQ-019`) | Ajukan persiapan dan ajukan penetapan dijawab 409 `PBJ-VAL-091`. Paket berhenti di `DRAFT` atau `EVALUATION` | Product Owner + admin `Wfl` |
| G-02 | Data/konfigurasi | Metode pengadaan aktif hanya 2 baris contoh (`IsSample`), belum metode dan batas nilai SOP (`PBJ-OQ-005`) | Paket bisa dibuat, tetapi metode dan ambang nilainya bukan aturan rumah sakit. **Contoh:** paket Rp 300 juta bisa lolos dengan metode contoh yang ambangnya tidak sesuai SOP | Product Owner + admin Pengaturan Pengadaan (`UAT-PS-01`) |
| G-03 | Keamanan | Bundel izin `PBJ-DEC-080` (`contracts/permission-audit-matrix.md` bagian 3) belum diterapkan: 37 aksi sourcing terdaftar, 0 jabatan nyata berizin. Termasuk aksi yang ditambah saat pembangunan: `ProcurementPackage : Cancel`, `RecordOrder`, `ReadSummary`; `ProcurementPackageAward : Revoke`; `ProcurementQuotation : Negotiate`; `ProcurementTechnicalEvaluation : Evaluate` | **Contoh:** Teknisi IPSRS yang ditugaskan sebagai evaluator tidak melihat menu "Evaluasi Teknis"; unit peminta tidak melihat panel Paket Pengadaan di Detail PR | Admin Akses Role |
| G-04 | Keamanan | Pemilik keamanan sub-modul "belum ditetapkan" (`owners.security`) | Penutupan harga bagi evaluator, lampiran harga tertutup, dan cakupan unit sudah lulus uji, tetapi belum ditinjau orang yang berwenang | Product Owner menunjuk peninjau |
| G-05 | Keamanan/backend | `PUT /procurement-packages/{id}/evaluators` masih menerima akun aktif mana pun. Hanya layar yang membatasi pilihan ke calon dari `GET /{id}/evaluator-options` (`BE-PBJ-PS-007` bagian 8.4) | Klien API lain yang memegang `ProcurementPackage : Update` bisa menugaskan akun yang tidak memegang izin evaluasi | `grill-me` (aturan penegakan), lalu satu task `build-module-backend` |
| G-06 | Kontrak/dokumentasi | `api-contract.md` 1.0 masih melabeli seluruh 8 grup endpoint "Rencana (belum tersedia)"; belum memuat `GET /procurement-packages/{id}/evaluator-options` dan `GET /procurement-package-awards/{id}/approval`; 136 baris delta `D-*` di 14 laporan backend belum dilipat ke kontrak. Contoh delta yang dirasakan layar: daftar penetapan tanpa saringan `packageId` (`FE-PBJ-PS-006` F-2) | Klien baru yang membaca kontrak mengira endpoint belum ada dan tidak tahu dua endpoint amandemen | `design-business-module` (amandemen `PBJ-PS-API` 1.1) |
| G-07 | Backend/perilaku | Membatalkan paket `AWARDED` membiarkan penetapan berstatus Disetujui sebagai riwayat (`BE-PBJ-PS-015`; `FE-PBJ-PS-007` F-2). Komitmen dan baris PR tetap dilepas | Layar Detail Penetapan sudah menampilkan pesan khusus "paket dibatalkan". Laporan yang menghitung penetapan Disetujui tanpa melihat status paket akan ikut menghitung paket batal | `grill-me` bila Product Owner ingin status penetapan tersendiri; selain itu diterima |
| G-08 | Desain/dokumentasi | Manifest sub-modul basi: SHA `45b22777`/`3e538667`; `last_verified_at` dan `readiness` kosong; `decision_revision` 19 (`..096`); `frontend_authority` masih menyebut `PBJ-OQ-038`; 5 hash masukan/artefak tidak cocok. Teks lain yang tertinggal `PBJ-DEC-105`: `02-module-map.md` (butir menu "nama menunggu `PBJ-OQ-038`"; K-05/K-07 dan baris kepemilikan masih "`draft`"), `04-prd-to-mvp.md` bagian 19–20, label "usulan" di `03-frontend-architecture.md` bagian 3 | Pembaca manifest mendapat SHA dan status yang salah | `manage-module-blueprint` |
| G-09 | Test | UAT pengguna 0/14 | Belum ada bukti pemilik proses menerima alurnya | Product Owner |
| G-10 | Frontend | (a) Waktu diterima penawaran berpresisi menit; penawaran pada menit yang sama dengan batas dihitung tepat waktu (`FE-PBJ-PS-004` F-3). (b) Belum ada batas waktu evaluasi teknis (`FE-PBJ-PS-005` F-1). (c) Paket yang barangnya tanpa kriteria evaluasi disimpulkan "Lulus" tanpa butir yang dinilai (`FE-PBJ-PS-005`). (d) Tab Penetapan mencari dengan nomor paket lalu menyaring di layar (G-06) | Keempatnya punya jalan lain dan tidak menghentikan proses. (a) dan (b) perlu keputusan SOP bila presisi detik atau tenggat evaluasi dituntut | Backlog; `grill-me` bila SOP menuntut |
| G-11 | Operasional | 2 berkas frontend (`FE-PBJ-PS-008`) dan 7 berkas dokumen backend belum di-commit (6 berkas saat audit, ditambah laporan ini) | Commit berikutnya tanpa berkas ini kehilangan laporan `FE-PBJ-PS-008` dan tanda ✅ terakhir roadmap | Pengguna (commit mandiri) |

**Pemeriksaan tingkat modul (`COMPOSITE`):**

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13 (`K-01`..`K-13`): semuanya punya sub-modul pemilik di `02-module-map.md` bagian 4. `K-05` dan `K-07` milik `pemilihan-penyedia` |
| Tabel bertuan ganda | 0: setiap kelompok data di `02-module-map.md` bagian 2 punya satu pemilik. Tabel `PrcPackage*`, `PrcRfq*`, `PrcQuotation*`, `PrcTechnical*`, `PrcNegotiation*`, `PrcPackageAward`, dan tiga master pemilihan hanya milik `pemilihan-penyedia`. `PrcPurchaseRequestLine.PackageId` milik `perencanaan-permintaan` dan ditulis lewat service pemiliknya (`MarkLinesPackagedAsync`/`ReleaseLinesAsync`, `PBJ-DEC-071`); komitmen pagu lewat `ProcurementBudgetCommitmentService` |
| Sub-modul lain | `perencanaan-permintaan` `READY_WITH_CONDITIONS`; `manajemen-vendor` `READY_WITH_CONDITIONS`; `kontrak-pelaksanaan` `NOT_STARTED` (belum punya desain maupun roadmap) |

**Dampak lintas sub-modul:** gap `G-10` laporan `perencanaan-permintaan` ("penulis komitmen pagu dan
`CONVERTED_TO_PACKAGE` dibangun oleh `pemilihan-penyedia`") kini terpenuhi oleh `BE-PBJ-PS-013`/`015`. Risiko "sisa
pagu selama MVP selalu sama dengan pagu penuh" di laporan itu berakhir begitu penetapan pertama disetujui di
produksi. Laporan `perencanaan-permintaan` tidak disunting audit ini; pembaruannya ikut audit ulang sub-modul itu.

---

## 6. Syarat (`READY_WITH_CONDITIONS`)

Sub-modul boleh dibuka ke pengguna setelah syarat K-1 sampai K-3 terpenuhi. K-4 sampai K-7 boleh menyusul, tetapi
wajib selesai sebelum sign-off akhir.

| No | Syarat | Pemilik | Mitigasi selama belum terpenuhi | Risiko bila diabaikan |
| ---: | --- | --- | --- | --- |
| K-1 | Isi matriks `PBJ-PKT-PERSIAPAN` dan `PBJ-PKT-PENETAPAN` dari SOP, lalu aktifkan definisinya (G-01) | Product Owner + admin `Wfl` | Fail-closed: pengajuan ditolak 409 `PBJ-VAL-091`, tidak jatuh ke penyetuju yang salah. Mesin sudah terbukti jalan dengan matriks uji (`AT-PS-15`..`18`, `43`) | Paket tidak pernah sampai `READY_FOR_RFQ` atau `AWARDED` |
| K-2 | Terapkan bundel izin `PBJ-DEC-080` di Akses Role, termasuk aksi tambahan pada G-03 (G-03) | Admin Akses Role | Menu dan tombol tersembunyi tanpa izin; endpoint menjawab 403 | Evaluator, unit peminta, dan Keuangan tidak bisa bekerja |
| K-3 | Ganti metode contoh dengan metode dan batas nilai SOP (G-02) | Product Owner + admin Pengaturan Pengadaan | Metode contoh bertanda `IsSample` dan dapat dinonaktifkan; metode yang sudah dipakai paket tidak bisa dihapus (`UAT-PS-02`) | Paket memakai ambang nilai yang bukan aturan rumah sakit |
| K-4 | Tunjuk pemilik keamanan, tinjau penutupan harga dan lampiran, lalu putuskan penegakan `PUT /evaluators` (G-04, G-05) | Product Owner | `AT-PS-31` lulus; layar hanya menawarkan calon evaluator | Celah yang luput dari uji fungsional tidak tertangkap |
| K-5 | Jalankan `UAT-PS-01`..`14` bersama pengguna (G-09) | Product Owner | Skenario agen sudah mencakup isi UAT | Alur tidak sesuai kebiasaan kerja lapangan |
| K-6 | Amandemen `api-contract.md` 1.1 dan penyegaran manifest serta teks yang tertinggal `PBJ-DEC-105` (G-06, G-08) | `design-business-module` (kontrak); `manage-module-blueprint` (manifest, peta modul) | Delta tercatat di laporan task | Klien lain salah tafsir; manifest menyesatkan |
| K-7 | Commit berkas FE-008 dan dokumen (G-11) | Pengguna | — | Bukti task terakhir hilang dari riwayat Git |

**Risiko yang disengaja (sesuai keputusan, bukan gap):** PO dibuat di BLM, bukan di Quilvian (`PBJ-DEC-001`);
sub-modul ini hanya mencatat nomornya. Selama `kontrak-pelaksanaan` belum ada, paket berakhir di `ORDERED`, dan SPK,
pemeriksaan, serta BAST berjalan di luar sistem.

---

## 7. Langkah berikutnya

1. **Pengguna:** commit 2 berkas frontend dan 7 berkas dokumen (K-7).
2. **Product Owner + admin `Wfl`:** isi matriks `PBJ-PKT-*` dari SOP lalu aktifkan definisinya (K-1, `PBJ-OQ-019`).
3. **Admin Akses Role:** terapkan bundel `PBJ-DEC-080` (K-2).
4. **Product Owner + admin:** ganti metode contoh dengan metode SOP (K-3, `PBJ-OQ-005`).
5. **Product Owner:** tunjuk pemilik keamanan dan putuskan penegakan `PUT /evaluators` lewat `grill-me` (K-4).
6. **`design-business-module`:** amandemen `PBJ-PS-API` 1.1; **`manage-module-blueprint`:** segarkan manifest, peta
   modul, dan teks `PBJ-DEC-105` (K-6).
7. **UAT bersama pengguna** (K-5), lalu jalankan `verify-module-readiness` ulang untuk sign-off.
8. **Sub-modul berikutnya:** `kontrak-pelaksanaan` lewat `grill-me`; verdict modul tetap `NOT_READY` sampai sub-modul
   itu siap.

---

## 8. Tindak lanjut sesudah audit

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 3 Desember 2026 | K-6 bagian manifest (G-08) | Manifest sub-modul: SHA backend `c2e29200` dan frontend `df22c4e92`, `last_verified_at` 2026-12-03, `readiness` `READY_WITH_CONDITIONS` beserta tautan laporan ini, `decision_revision` 20 (`PBJ-DEC-001`..`105`), `frontend_authority` `PBJ-DEC-105`, roadmap 23/23 ✅, `open_items` (K-1..K-7, G-05, G-06), dan 18 hash masukan/artefak dihitung ulang (7 berubah). `02-module-map.md`: butir menu 4 dan 6 final, status K-05/K-07 dibangun, migration urutan 8–10 diterapkan di dev. `03-frontend-architecture.md` bagian 3 dan 7: label final. `04-prd-to-mvp.md` naik ke `PBJ-PS-MVP` 1.1 (teks bagian 19–20, tanpa perubahan scope). Manifest modul: status sub-modul, SHA, `decision_revision`, `module_readiness` | `manage-module-blueprint` |

| 3 Desember 2026 | K-6 bagian kontrak (G-06) | `contracts/api-contract.md` ditulis ulang sebagai `PBJ-PS-API` 1.1 **draft**: 82 endpoint berlabel tersedia, `GET /procurement-packages/{id}/evaluator-options` dan `GET /procurement-package-awards/{id}/approval` masuk kontrak, 26 baris delta 1.0 → 1.1 dari laporan `BE-PBJ-PS-001`..`015`, isi request per DTO, kode status per endpoint. Tanpa perubahan kode; frontend sudah memakai bentuk 1.1 | `design-business-module` |

K-6 selesai sebagai draf; `PBJ-PS-API` 1.1 baru berlaku sesudah pemilik menyetujuinya. Delta kamus data dan teks VAL/STATE sengaja tidak dilipat (kontrak 1.1 bagian 7). K-1..K-5 dan K-7 masih terbuka. Verdict tetap `READY_WITH_CONDITIONS` sampai audit ulang.

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 3 Desember 2026 | K-6 (G-06) dan K-4 sebagian (G-05) | `PBJ-DEC-106`: `PBJ-PS-API` 1.1 disetujui pemilik. `PBJ-DEC-107`: server menolak evaluator baru yang bukan calon (hanya akun baru diperiksa). Draf amandemen: `PBJ-PS-API` 1.2, `PBJ-PS-VAL` 1.1 (`PBJ-VAL-150`), `PBJ-PS-PERM` 1.1, `PBJ-PS-TEST` 1.2 (`AT-PS-19`), arsitektur backend bagian 13. Tanpa entity, migration, atau izin baru | `grill-me`, `design-business-module` |

G-06 ditutup (kontrak 1.1 `approved`). G-05 diputuskan; penutupannya menunggu approval draf `PBJ-DEC-107` dan satu task backend. Bagian pemilik keamanan pada K-4 masih terbuka.

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 3 Desember 2026 | K-4 sebagian (G-05) | `BE-PBJ-PS-016` ✅: `PUT /procurement-packages/{id}/evaluators` menolak akun baru yang bukan calon (422 `PBJ-VAL-150`); uji runtime 11/11 `PASS` (`AT-PS-19`); [laporan](../task/report/backend/BE-PBJ-PS-016.md) | `build-module-backend` |

G-05 tertutup. Bagian pemilik keamanan pada K-4 masih terbuka; K-1..K-3, K-5, K-7 juga masih terbuka.

---

## 9. Pemeriksaan ulang 3 Desember 2026 (sesudah `BE-PBJ-PS-016`)

| Field | Nilai |
| --- | --- |
| Source yang diperiksa | Backend `b6e8a7af` (branch `sukmagp`), frontend `9e5b174e2` (branch `sukmagpV2`); keduanya bersih, tanpa perubahan belum di-commit |
| Cara | Read-only: riwayat dan diff Git sejak `c2e29200`/`df22c4e92`, hash 18 masukan dan artefak terhadap manifest, pencocokan roadmap (kartu, grafik, kolom `Dependency`), hitung endpoint dan atribut akses, query `SELECT` di `QuilvianNewDevSukma` dalam transaksi `READ ONLY`. Build dan uji runtime **tidak** diulang: satu-satunya perubahan kode sejak audit pertama adalah `BE-PBJ-PS-016`, yang sudah diuji 11/11 pada build yang sama isinya |
| Kontrak yang berlaku | `PBJ-PS-API` 1.2, `-VAL` 1.1, `-PERM` 1.1, `-TEST` 1.2 (`PBJ-DEC-106`, `107`); `-STATE` 1.1, `-INT` 1.1, `-MVP` 1.1 |
| Keputusan | `PBJ-DEC-066`..`097`, `105`..`107` untuk sub-modul ini (`decision_revision` 21) |
| Verdict sub-modul | **Tetap `READY_WITH_CONDITIONS`** |
| Verdict modul | **Tetap `NOT_READY`** — `kontrak-pelaksanaan` belum dimulai |

**Ringkasnya:** semua pekerjaan dokumen dan kode yang bisa diselesaikan tim pengembang sudah selesai. Yang tersisa adalah
konfigurasi oleh admin, keputusan pemilik keamanan, dan UAT oleh pengguna bisnis. **Contoh:** hari ini Teknisi IPSRS tetap tidak
melihat menu "Evaluasi Teknis", karena belum ada jabatan nyata yang diberi izin Sourcing. Itu tugas admin Akses Role (K-2), bukan
task kode.

### 9.1 Dampak perubahan source sejak audit pertama

| Repository | Perubahan sejak `c2e29200` / `df22c4e92` | Dampak pada bukti |
| --- | --- | --- |
| Backend | 2 berkas kode: `ProcurementPackagePreparationService.cs` (penegakan calon evaluator) dan `ProcurementPackagesController.cs` (atribut Swagger 422), keduanya milik `BE-PBJ-PS-016`. 19 berkas dokumen | Bukti `BE-PBJ-PS-016` (11/11) berlaku. Kode lain tidak bergerak, sehingga bukti task lain tidak basi |
| Frontend | 2 berkas komentar `FE-PBJ-PS-008` (`menu-items.jsx`, `procurement-constants.jsx`) | Tidak mengubah perilaku |

Pemeriksaan pendukung:

| Pemeriksaan | Hasil |
| --- | --- |
| Hash masukan dan artefak terhadap manifest sub-modul | 18 / 18 cocok |
| Laporan task | 24 / 24 ada (`BE-PBJ-PS-001`..`016`, `FE-PBJ-PS-001`..`008`) |
| Roadmap backend | 16 kartu ✅; grafik 15 pasangan prasyarat = kolom `Dependency`; semua node ✅ |
| Roadmap frontend | 8 kartu ✅; grafik 16 pasangan prasyarat = kolom `Dependency`; semua node ✅ |
| Endpoint dan akses | 82 endpoint, 82 `[AccessPermission]`; 0 `AllowAnonymous`/`IsInRole` di `Sourcing` |
| Uji penerimaan | 48 / 48 `AT-PS` berbukti `PASS` (47 sebelumnya + `AT-PS-19`); `UAT-PS` 0 / 14 |

### 9.2 Keadaan gap

| ID | Status 3 Desember 2026 (ulang) | Bukti |
| --- | --- | --- |
| G-01 | **Terbuka** | `PBJ-PKT-PERSIAPAN` dan `PBJ-PKT-PENETAPAN` masih `Draft`, tidak aktif; 0 matriks aktif |
| G-02 | **Terbuka** | Metode aktif hanya `PEMBANDINGAN_PENAWARAN_CONTOH` dan `PENUNJUKAN_LANGSUNG_CONTOH`, keduanya `IsSample` |
| G-03 | **Terbuka** | 37 aksi Sourcing terdaftar; 0 pasangan unit × jabatan nyata (di luar unit `TEST-*`) yang diberi izin |
| G-04 | **Terbuka** | `owners.security` masih "belum ditetapkan" |
| ~~G-05~~ | Ditutup | `PBJ-DEC-107`; `BE-PBJ-PS-016` ✅ (`AT-PS-19`, runtime 11/11) |
| ~~G-06~~ | Ditutup | `PBJ-PS-API` 1.1 `approved` (`PBJ-DEC-106`), 1.2 `approved` (`PBJ-DEC-107`); label "Rencana (belum tersedia)" sudah diselaraskan |
| G-07 | Tetap (diterima apa adanya) | Penetapan pada paket batal tetap `APPROVED` sebagai riwayat; layar memberi pesan khusus. Belum ada permintaan pemilik untuk mengubahnya |
| ~~G-08~~ | Ditutup | Manifest, peta modul, PRD (`PBJ-PS-MVP` 1.1), dan arsitektur frontend diselaraskan `PBJ-DEC-105`; catatan kecil di G-12 |
| G-09 | **Terbuka** | UAT 0 / 14 |
| G-10 | Tetap (backlog) | Presisi menit waktu terima, tanpa batas waktu evaluasi, paket tanpa kriteria disimpulkan Lulus, tab Penetapan mencari dengan nomor |
| ~~G-11~~ | Ditutup | Semua perubahan di-commit: backend `48a754db`, `b6e8a7af`; frontend `9e5b174e2` |
| ~~G-12~~ (baru; ditutup 3 Desember 2026, `manage-module-blueprint`: manifest sub-modul dan modul kini mencatat `b6e8a7af`/`9e5b174e2`) | Dokumentasi, tidak memblokir | Manifest sub-modul dan modul masih mencatat SHA `c2e29200`/`df22c4e92`; HEAD kini `b6e8a7af`/`9e5b174e2`. Selisihnya hanya kode `BE-PBJ-PS-016` dan komentar `FE-PBJ-PS-008`. Arahkan ke `manage-module-blueprint` |
| ~~G-13~~ (baru; ditutup 3 Desember 2026, `PBJ-DEC-108`: `data/data-dictionary.md` bagian 9 dan arsitektur backend as-built) | Dokumentasi, tidak memblokir | `data/data-dictionary.md` belum memuat delta kolom dari laporan backend (`CriterionNo` menggantikan `SortOrder`, `SortOrder` metode tidak dibuat, index unik parsial, FK `MstSupplier` pada penawaran). Kontrak API 1.1 bagian 7 sudah menyebutnya. Arahkan ke `design-business-module` |

### 9.3 Keadaan syarat

| No | Status | Keterangan |
| ---: | --- | --- |
| K-1 | **Terbuka** | Matriks `PBJ-PKT-*` dari SOP lalu aktifkan (G-01) |
| K-2 | **Terbuka** | Bundel izin `PBJ-DEC-080` di Akses Role (G-03) |
| K-3 | **Terbuka** | Metode dan batas nilai SOP (G-02) |
| K-4 | Sebagian | Penegakan `PUT /evaluators` selesai (`PBJ-DEC-107`, `BE-PBJ-PS-016`); pemilik keamanan belum ditunjuk (G-04) |
| K-5 | **Terbuka** | UAT-PS 0 / 14 (G-09) |
| K-6 | Selesai | Kontrak API 1.1/1.2 `approved`; manifest diselaraskan |
| K-7 | Selesai | Commit `48a754db`, `b6e8a7af` (backend) dan `9e5b174e2` (frontend) |

**Skor diperbarui:** backend 16 / 16 task, kontrak dan kode selaras; frontend 8 / 8; verifikasi penerimaan 48 / 48 `AT-PS`, 0 / 14
`UAT-PS`; integrasi 6 / 6 terbukti di dev, 0 / 2 alur `Wfl` dikonfigurasi produksi; fondasi 5 / 7 (G-01, G-02).

**Pemeriksaan tingkat modul:** tidak berubah — 0 kemampuan yatim (13 / 13 punya pemilik), 0 tabel bertuan ganda.
`perencanaan-permintaan` dan `manajemen-vendor` tetap `READY_WITH_CONDITIONS`; `kontrak-pelaksanaan` `NOT_STARTED`.

### 9.4 Langkah berikutnya

1. **Product Owner + admin `Wfl`:** isi dan aktifkan matriks `PBJ-PKT-PERSIAPAN`/`PENETAPAN` (K-1).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-080`, termasuk `ProcurementTechnicalEvaluation : Evaluate` untuk jabatan evaluator (K-2).
3. **Product Owner + admin Pengaturan Pengadaan:** ganti metode contoh dengan metode SOP (K-3).
4. **Product Owner:** tunjuk pemilik keamanan (K-4), lalu jadwalkan UAT `UAT-PS-01`..`14` (K-5).
5. Opsional, dokumen: `manage-module-blueprint` untuk SHA manifest (G-12); `design-business-module` untuk kamus data (G-13).
6. Sesudah K-1..K-5: `verify-module-readiness` untuk sign-off. Sub-modul berikutnya: `kontrak-pelaksanaan` lewat `grill-me`.

## 10. Catatan tinjauan keamanan pemilik — 18 Desember 2026

Bagian ini menambah, bukan menggantikan, bagian 1–9. Cakupannya syarat `K-4` dan gap `G-04` (pemilik keamanan beserta
tinjauan penutupan harga, lampiran harga, dan cakupan unit). Bagian `PUT /evaluators` pada `K-4` sudah selesai sejak
bagian 9 (`PBJ-DEC-107`, `BE-PBJ-PS-016`).

### 10.1 Lingkup dan masukan

| Field | Nilai |
| --- | --- |
| Keputusan | `PBJ-DEC-156` (18 Desember 2026): Pengguna sesi (Product Owner Pengadaan) menjadi `owners.security` sub-modul ini. Lembar keputusan `testing/security-review.md` bagian 4 diisi pemilik pada sesi yang sama: butir `S-1`..`S-5` semuanya **Cukup** bersyarat. Keduanya belum di-commit |
| Kontrak | Tidak berubah sejak bagian 9: `PBJ-PS-API` 1.2, `-VAL` 1.1, `-PERM` 1.1, `-TEST` 1.2, `-STATE` 1.1, `-INT` 1.1, `-MVP` 1.1. Syarat peran pada `S-1` dan `S-4` mengikuti bundel `PBJ-DEC-080` di `contracts/permission-audit-matrix.md` |
| Source | Backend HEAD `3188cf3b` (`sukmagp`); kode sama dengan `e85f16b4` (`git diff` di luar `docs` kosong). Working tree hanya berisi dokumen. Frontend `8d8229940` (`sukmagpV2`), bersih |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja dalam sesi baca-saja |
| Cara | Read-only. Setiap butir dicocokkan dengan baris kode di `e85f16b4`, laporan task, dan `SELECT` hari ini. Agent tidak menjalankan build, dev server, migration, uji API, maupun uji layar |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. `K-4` dan `G-04` ditutup |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah |

**Ringkasnya:** pemilik keamanan menerima penutupan harga untuk rilis pertama. Pengamanan paling rapuh di sub-modul ini
adalah lampiran harga, karena penutupnya bergantung pada tanda `IsPriceSensitive` di data master. Pemilik menerimanya
dengan syarat hanya admin Pengaturan Pengadaan yang boleh mengubah jenis dokumen paket, dan audit perubahan tanda itu
ditinjau berkala.

**Contoh:** bila seorang admin mematikan tanda peka harga pada `SURAT_PENAWARAN_HARGA`, evaluator teknis langsung bisa
mengunduh surat penawaran vendor. Perubahan itu tercatat di audit (`ProcurementPackageDocumentType.Update`). Syarat pemilik
memastikan hanya admin Pengaturan Pengadaan yang bisa melakukannya, dan ada orang yang membaca audit itu.

### 10.2 Dampak perubahan source sejak bagian 9 (`b6e8a7af`)

| Commit | Isi di folder `Sourcing` | Dampak pada butir tinjauan |
| --- | --- | --- |
| `7f38b430` (4 Desember 2026, `BE-PBJ-PS-017`) | Salinan paket `ORDERED` untuk kontrak (`GetOrderedAsync`, `ListOrderedAsync`) dan realokasi komitmen. Tanpa controller Sourcing baru | Tidak ada. Konsumennya daftar paket siap kontrak di `Contract/Services/ProcurementContractService.cs`, yang responsnya (`OrderablePackageItem`) tidak memuat field harga. Regresi 15/15 `PASS` tercatat di laporan kesiapan `kontrak-pelaksanaan` |
| `c6ae135f` (17 Desember 2026, kode `BE-PBJ-019`) | Menambah alasan penolakan ubah lampiran (403/409) di `ProcurementSourcingAccessProvider.cs`; 83 baris tambahan, 0 baris dihapus | Tidak ada. `GetAccessAsync` dan `GetVisibleCategoriesAsync` tidak berubah. Uji `BE-PBJ-019` 26/26 mencakup `PBJ_PACKAGE`, `PBJ_RFQ`, dan `PBJ_PACKAGE_AWARD` |

### 10.3 Rantai bukti per butir

| Butir | Keputusan pemilik | Penegakan di `e85f16b4` (relatif `Areas/Corporate/ProcurementManagement/`) | Bukti uji | Masih berlaku? |
| --- | --- | --- | --- | --- |
| `S-1` Harga tertutup di data server | Cukup; `ReadPrice` hanya Tim Pengadaan dan penyetuju (`PBJ-DEC-080`) | `Sourcing/Services/ProcurementPackageService.cs` baris 680; `ProcurementQuotationService.cs` baris 130, 160, 831, 941, 946; `ProcurementAwardService.cs` baris 903; `ProcurementPackagePreparationService.cs` baris 476 | `AT-PS-31` data (`BE-PBJ-PS-011` `T-03`) | Ya |
| `S-2` Lampiran harga tertutup | Cukup; izin ubah jenis dokumen hanya admin Pengaturan Pengadaan, audit ditinjau | `Sourcing/Services/ProcurementSourcingAccessProvider.cs` baris 317; `Common/Services/ProcurementAttachmentService.cs` baris 423. Seed `MasterData/Seeders/ProcurementSourcingMasterSeeder.cs` baris 51–63 | `AT-PS-31` lampiran (`BE-PBJ-PS-011` `T-04`) | Ya. `SELECT` hari ini: `DASAR_HPS`, `SURAT_PENAWARAN_HARGA`, `BERITA_ACARA_NEGOSIASI` aktif dan peka harga; `KAK_TOR`, `SPESIFIKASI_TEKNIS`, `LAMPIRAN_TEKNIS_PENAWARAN` aktif dan tidak peka harga; 8 baris uji lain dihapus lunak |
| `S-3` Pencatat ≠ evaluator; evaluator hanya calon | Cukup; evaluator lama tidak dicek ulang (`PBJ-DEC-107`) diterima | `Sourcing/Services/ProcurementTechnicalEvaluationService.cs` baris 126 dan 240; `ProcurementPackagePreparationService.cs` baris 293–322 | `AT-PS-19` (`BE-PBJ-PS-016` `T1`) | Ya |
| `S-4` Cakupan unit paket | Cukup; `ReadAllUnits` hanya Tim Pengadaan, penyetuju, Keuangan (`PBJ-DEC-080`) | `ProcurementPackageService.cs` baris 222, 419, 473, 663; `ProcurementPackageOrderService.cs` baris 130; `Common/Services/ProcurementDataScopeService.cs` baris 47 | `AT-PS-31` akses (`BE-PBJ-PS-011` `T-04`) | Ya |
| `S-5` Persetujuan paket tanpa setujui-sendiri | Cukup; uji khusus penetapan tidak diminta | `Wfl` `PBJ-PKT-PERSIAPAN` dan `PBJ-PKT-PENETAPAN` 4/4 langkah `AllowSelfApproval = false` (`SELECT` hari ini); `Common/Services/ProcurementWorkflowLifecycleHandler.cs` baris 39 | `AT-PS-16` (`BE-PBJ-PS-008` `T-09`) | Ya |

### 10.4 Risiko sisa yang diterima pemilik

| Risiko | Keadaan | Kapan ditinjau ulang |
| --- | --- | --- |
| Penutup lampiran harga bergantung pada data master | Tanda `IsPriceSensitive` dapat dimatikan pemegang `ProcurementPackageDocumentType : Update` tanpa persetujuan; hanya tercatat di audit | Bila audit menunjukkan perubahan tanda yang tidak dijelaskan |
| Jenis dokumen baru bawaannya tidak peka harga | Admin yang lupa mencentang membuka berkas baru ke evaluator | Saat admin menambah jenis dokumen pertama di produksi |
| Evaluator lama tidak diperiksa ulang | Evaluator yang izinnya dicabut tetap tercatat sampai dicopot Tim Pengadaan | Saat pergantian jabatan evaluator |
| Uji pengaju ≠ penyetuju hanya untuk persiapan paket | Penetapan memakai mekanisme yang sama, tetapi tidak diuji tersendiri | Saat UAT (`K-5`) |

### 10.5 Keadaan syarat dan gap (`SELECT` 18 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| K-4 / G-04 | **Ditutup** | `PBJ-DEC-156` dan keputusan pemilik `S-1`..`S-5` (10.3). Bagian `PUT /evaluators` sudah ditutup bagian 9 |
| K-1 / G-01 | Terbuka | 13 definisi `PBJ-*` tidak aktif; 0 matriks aktif. Syarat `S-5` (penyetuju berbeda dari pengaju) dipenuhi saat matriks diisi |
| K-2 / G-03 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif. Saat diterapkan, `ReadPrice` dan `ReadAllUnits` mengikuti bundel `PBJ-DEC-080` (syarat `S-1`, `S-4`), dan `ProcurementPackageDocumentType : Create, Update` hanya untuk admin Pengaturan Pengadaan (syarat `S-2`) |
| K-3 / G-02 | Terbuka | Tidak diperiksa ulang pada audit ini |
| K-5 / G-09 | Terbuka | UAT 0/14 |
| K-E1 | Baru (bersama) | Konfigurasi `Procurement:Attachment:*` produksi dijaga admin server. Lihat laporan `perencanaan-permintaan` bagian 14.5 |

**Skor:** dimensi bagian 9 tidak berubah. Bagian 2 dan 9 tidak memotong skor untuk pemilik keamanan, jadi penutupan
`K-4` mengurangi daftar syarat tanpa menaikkan dimensi mana pun.

**Pemeriksaan tingkat modul:** 0 kemampuan yatim, 0 tabel bertuan ganda. Keempat sub-modul `READY_WITH_CONDITIONS`.

### 10.6 Langkah berikutnya

1. **Product Owner + admin `Wfl`:** isi dan aktifkan matriks `PBJ-PKT-PERSIAPAN`/`PENETAPAN` dengan penyetuju yang berbeda
   dari pengaju (K-1).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-080` beserta syarat `S-2` (K-2).
3. **Product Owner + admin Pengaturan Pengadaan:** ganti metode contoh dengan metode SOP (K-3).
4. **Product Owner:** jalankan UAT `UAT-PS-01`..`14`, termasuk pengaju penetapan yang mencoba menyetujui sendiri (K-5).
5. **Pengguna:** commit dokumen `PBJ-DEC-156`, `security-review.md`, dan bagian ini.
6. **`manage-module-blueprint`:** catat bahwa tinjauan pemilik selesai di manifest sub-modul dan `MODULE-STATUS.md`.
