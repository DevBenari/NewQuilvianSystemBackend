# Kontrak & Pelaksanaan — Laporan Kesiapan

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, bentuk `COMPOSITE`; sub-modul `kontrak-pelaksanaan` (`PBJ-KP`), status desain `approved` (`PBJ-DEC-140`, 3 Desember 2026); registry submodule `ProcurementManagement / Contract` (`Prc`) `ACTIVE` (`PBJ-DEC-141`) |
| Keputusan yang berlaku | `PBJ-DEC-109`..`141` untuk sub-modul ini, ditambah `PBJ-DEC-142` dan `143` (jendela unggah lampiran kontrak, pemeriksaan, dan NCR) serta `PBJ-DEC-144` (temuan lampiran `Common`, dikerjakan di `perencanaan-permintaan`), ketiganya `approved` 4 Desember 2026 |
| Kontrak yang berlaku | Set 1.0, seluruhnya `approved` (`PBJ-DEC-140`): `PBJ-KP-API` 1.0, `-STATE` 1.0, `-VAL` 1.0 (`PBJ-VAL-160`..`179`), `-INT` 1.0 bersama amandemen `PBJ-PS-INT` 1.2, `-PERM` 1.0, `-TEST` 1.0 (39 skenario `AT-KP-01`..`64`), `-MVP` 1.0 |
| Masukan desain | Hash 16 dari 17 masukan dan artefak cocok dengan manifest. Yang bergeser hanya `00-interview-decisions.md` (`3d1972b73e4cfbc3` → `680608bff1ae0ffd`) karena keputusan baru `PBJ-DEC-142`..`147`. Dari keenamnya, `142`..`144` menyentuh sub-modul ini dan sudah dicakup laporan task; `145`..`147` milik `perencanaan-permintaan`. Desain inti tidak basi |
| Source yang diaudit | Backend `774e9ec8` (branch `sukmagp`) + 4 berkas dokumen belum di-commit (laporan `FE-PBJ-KP-007`/`008`, `frontend-roadmap.md`, `requirement-traceability.md`). Frontend `785a92340` (branch `sukmagpV2`) + 13 berkas diubah dan 13 entri baru belum di-commit (seluruhnya `FE-PBJ-KP-007`/`008`). Manifest masih mencatat `b6e8a7af`/`9e5b174e2` |
| Lingkungan uji | `QuilvianNewDevSukma`. Audit hanya menjalankan query `SELECT`. Data uji seluruh task sudah dibersihkan dengan soft-delete, dan matriks `Wfl` uji sudah dinonaktifkan |
| Tanggal audit | 11 Desember 2026 (audit pertama, roadmap revisi 1); 14 Desember 2026 (audit ulang atas roadmap revisi 2–3 dan set kontrak 1.2, bagian 9; backend `74890eefb`, frontend `cd09cce4c`); 14 Desember 2026 sore (audit ulang terbatas atas roadmap frontend revisi 4, bagian 10; backend `48350d2bd`, frontend `8e7c3c9d5`) |
| Skill | `verify-module-readiness` (read-only terhadap source) |
| Verdict sub-modul | **`READY_WITH_CONDITIONS`** (audit pertama; tetap pada audit ulang 14 Desember 2026: 21/21 task, 43/43 `AT-KP`, 0/15 `UAT-KP`; tetap pada audit ulang terbatas sore itu: 22/22 task, G-12 ditutup) |
| Verdict modul | **`READY_WITH_CONDITIONS`** — diturunkan dari sub-modul terlemah. Keempat sub-modul kini `READY_WITH_CONDITIONS`, dan dua pemeriksaan tingkat modul lulus (bagian 5) |

---

## 1. Ringkasan untuk pembaca umum

Kode `kontrak-pelaksanaan` sudah lengkap dan sudah diuji di lingkungan dev. Alurnya sebagai berikut:

1. Tim Pengadaan mencatat SPK atau kontrak untuk paket yang sudah dipesan, beserta jadwal, tahap, termin, dan arsip
   dokumennya, lalu mengajukannya untuk disetujui.
2. Tim Pengadaan memantau jadwal kirim, keterlambatan, dan kendala.
3. Pemeriksa yang bukan pencatat kontrak memeriksa barang atau pekerjaan. Barang yang baik masuk BAST. Barang yang
   tidak sesuai dicatat sebagai NCR beserta tindak lanjutnya.
4. Bila ada perubahan, Tim Pengadaan mengajukan addendum.
5. Kontrak ditutup dengan "Selesaikan" atau "Putuskan".

Unit peminta melihat status dan jadwal kontraknya tanpa melihat nilai rupiah.

Namun sub-modul ini **belum bisa dipakai pengguna nyata hari ini**, karena konfigurasinya belum diisi:

- **Penyetuju kontrak belum ditentukan.** Keempat alur persetujuan masih `Draft`, tidak aktif, dan tanpa baris
  matriks penyetuju: `PBJ-KTR` (kontrak), `PBJ-KTR-ADD` (addendum), `PBJ-KTR-SELESAI` (pengecualian penyelesaian), dan
  `PBJ-KTR-PUTUS` (pemutusan).
  **Contoh:** Tim Pengadaan selesai mencatat SPK kursi roda dan menekan "Ajukan". Sistem menjawab 409 `PBJ-VAL-091`
  "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.", dan SPK tetap `DRAFT` tanpa nomor. Ini
  disengaja: sistem lebih baik menolak daripada mengarang penyetuju.
- **Hak akses peran belum diterapkan.** Dari 23 aksi kontrak yang terdaftar di Akses Role, belum ada satu pun jabatan
  nyata yang diberi izin. Hanya SuperAdmin yang melihat menu Kontrak, Monitoring, Pemeriksaan, dan Penyelesaian.
- **Aturan SPK/Kontrak masih contoh.** Dua aturan yang aktif bertanda contoh (`IsSample`), belum aturan dari SOP rumah
  sakit.
- **Pengguna bisnis belum menjalankan UAT**, dan penanggung jawab keamanan belum ditunjuk.

Begitu konfigurasi itu diisi, sub-modul ini siap dipakai dari paket "Sudah dipesan" sampai kontrak "Selesai" atau
"Diputus". Dengan sub-modul ini, seluruh rantai Pengadaan Barang/Jasa sudah punya kode dan bukti uji. Tiga sub-modul
lain juga berstatus siap bersyarat, sehingga modul secara keseluruhan kini `READY_WITH_CONDITIONS`, bukan lagi
`NOT_READY`.

---

## 2. Skor kesiapan per dimensi

Kemajuan scaffold (berkas, build) dipisahkan dari kesiapan ujung-ke-ujung. Setiap angka memakai denominator yang
disebut.

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi (registry, migration, skema, seeder, definisi `Wfl`, master) | 20% | 5 / 7 | Registry `Contract` `ACTIVE` (`AT-KP-60`, `PBJ-DEC-141`); 2 / 2 migration tercatat di `__EFMigrationsHistory` (`AddProcurementContractMasterData`, `AddProcurementContract`); skema 14 tabel cocok kamus data (`AT-KP-62`); seeder idempoten (`AT-KP-64`); 4 / 4 definisi `PBJ-KTR*` beserta langkahnya ter-seed (`BE-PBJ-KP-001`) | Konfigurasi persetujuan: 0 / 4 definisi aktif, 0 baris matriks aktif (G-01). Aturan SPK/Kontrak: 2 / 2 masih contoh (G-02) |
| Backend | 25% | 11 / 11 task; 57 / 57 endpoint berizin | Laporan `BE-PBJ-KP-001`..`011`; 57 endpoint (`Contracts` 23, `Addenda` 10, `Inspections` 6, `BAST` 3, `NCR` 6, 9 endpoint master aturan SPK/Kontrak), semuanya punya `[AccessAction]` dan `[AccessPermission]`; 0 `AllowAnonymous`; 0 role hardcode (`IsInRole`, nama peran); QBE Strict `PASS` per task; build pengguna `PASS` per task | `api-contract.md` belum mengikuti kode (G-05); temuan lampiran `Common` belum punya task (G-09) |
| Frontend | 20% | 8 / 8 task; 17 / 17 layar terjangkau | Laporan `FE-PBJ-KP-001`..`008`; ESLint exit 0 per task; `npm run lint:errors` exit 0; `npm run build` pengguna `PASS` 11 Desember 2026 09.05.50 atas versi akhir; `AT-KP-63` Playwright 20 / 20 butir menu dan 7 jalur layar anak (`FE-PBJ-KP-008`); layar `-06` dari `-05` terbukti di `FE-PBJ-KP-007` | 26 entri `FE-PBJ-KP-007`/`008` belum di-commit (G-10) |
| Integrasi dan runtime | 15% | 6 / 6 terbukti di dev; 0 / 4 alur `Wfl` dikonfigurasi produksi | `Wfl` empat alur dengan matriks uji (`PBJ-KTR`: `AT-KP-06`..`08`; `PBJ-KTR-ADD`: `AT-KP-30`..`35`; `PBJ-KTR-SELESAI`: `AT-KP-42`; `PBJ-KTR-PUTUS`: `AT-KP-43`, `44`); realokasi komitmen pagu lewat `ReallocateCommitmentAsync` milik `pemilihan-penyedia` (`AT-KP-32`, `43`); paket `ORDERED` dibaca lewat `GetOrderedAsync` (`AT-KP-01`, `02`; `BE-PBJ-PS-017`); lampiran `Common` (`BE-PBJ-KP-005`, 9 / 9); penomoran dokumen dan cabang linimasa (`BE-PBJ-KP-006`); termin `NOT_APPLICABLE` sesudah pemutusan (`AT-KP-44`) | Matriks produksi `PBJ-KTR*` (G-01); Akses Role (G-03) |
| Verifikasi penerimaan | 20% | 39 / 39 `AT-KP`; 0 / 12 `UAT-KP`; 0 / 1 NFR performa terukur | Bagian 3 | UAT pengguna belum dijalankan (G-07); `NFR-KP-005` belum diukur (G-08) |

**Kemajuan scaffold:** 19 / 19 task ✅ dan 19 / 19 laporan tracked ada. Grafik urutan dependency kedua roadmap memakai
tanda yang sama dengan kartu task, tabel task, dan `requirement-traceability.md`. Grafik backend memuat 14 pasangan
prasyarat dan grafik frontend 17 pasangan; keduanya sama dengan isi kolom `Dependency`.
**Kesiapan ujung-ke-ujung di lingkungan nyata:** belum, karena syarat K-1 sampai K-3 di bagian 6 belum terpenuhi.

---

## 3. Uji penerimaan (`AT-KP-*`)

Denominator: 39 skenario di `testing/acceptance-test-matrix.md` (`PBJ-KP-TEST` 1.0). Setiap skenario punya bukti
`PASS` di laporan task yang disebut. Uji runtime memakai akun non-SuperAdmin hasil fixture API dan matriks
`SpecificUser` uji yang dinonaktifkan sesudah uji.

| Kelompok | Jumlah | Terbukti penuh | Sebagian | Bukti utama |
| --- | ---: | ---: | ---: | --- |
| 1. Kontrak dan persetujuan (`01`..`08`) | 8 | 8 | 0 | `BE-PBJ-KP-002`, `004`, `006`; `FE-PBJ-KP-001`..`003`, `007` |
| 2. Monitoring dan termin (`10`..`13`) | 4 | 4 | 0 | `BE-PBJ-KP-007`, `008`; `FE-PBJ-KP-003`, `004`, `008` |
| 3. Pemeriksaan, BAST, NCR (`20`..`27`) | 8 | 8 | 0 | `BE-PBJ-KP-008`, `009`; `FE-PBJ-KP-005`, `006` |
| 4. Addendum (`30`..`35`) | 6 | 6 | 0 | `BE-PBJ-KP-010`, `011`; `FE-PBJ-KP-007` |
| 5. Penyelesaian dan pemutusan (`40`..`44`) | 5 | 5 | 0 | `BE-PBJ-KP-009`, `011`; `FE-PBJ-KP-008` |
| 6. Hak akses, cakupan, fondasi (`50`..`52`, `60`..`64`) | 8 | 8 | 0 | `BE-PBJ-KP-001`..`004`, `008`, `010`; `FE-PBJ-KP-003`, `005`, `008`; build pengguna |
| **Total** | **39** | **39** | **0** | |

Catatan bukti:

- `AT-KP-50` (nilai tertutup tanpa izin baca harga) diuji dari dua sisi: respons API kontrak dan addendum tanpa field
  nilai, dan layar tanpa angka rupiah (`BE-PBJ-KP-004`, `BE-PBJ-KP-010`, `FE-PBJ-KP-003`).
- `AT-KP-43` diuji sampai ke angka pagu. Pada `FE-PBJ-KP-008`, sisa pagu bergerak dari Rp 5.525.000 menjadi
  Rp 15.025.000 sesudah pemutusan disetujui, dan komitmen kontrak uji turun menjadi Rp 4.750.000, yaitu nilai barang
  yang sudah ber-BAST.
- `AT-KP-61` build frontend terakhir dijalankan pengguna sesudah `FE-PBJ-KP-008` (0 berkas `src` lebih baru dari
  `BUILD_ID`).

Requirement tanpa baris `AT-KP`, beserta buktinya (`requirement-traceability.md` bagian 6):

| Requirement | Bukti | Status |
| --- | --- | --- |
| `FR-KP-062` lampiran arsip | `BE-PBJ-KP-005` `K5-01`..`K5-07` 9 / 9 `PASS` | Terbukti |
| `NFR-KP-001` nilai tidak masuk log | Audit ini: 0 pemanggilan logger di `Areas/Corporate/ProcurementManagement/Contract/`, tanpa middleware pencatat isi request | Terbukti lewat review |
| `NFR-KP-003` saringan standar | Baris filter di setiap layar daftar (`FE-PBJ-KP-001`..`008`) | Terbukti |
| `NFR-KP-004` aksi idempoten | `BE-PBJ-KP-006` `K6-02`: `Idempotency-Key` sama → 1 instance | Terbukti |
| `NFR-KP-005` daftar ≤ 2 detik untuk 1.000 kontrak | Belum diukur; dev hanya punya sedikit kontrak | **Belum** (G-08) |
| Tanda jatuh tempo ≤ 3 hari (`PBJ-DEC-136`) | `BE-PBJ-KP-007` (`AT-KP-11a`, `K7-03`); `FE-PBJ-KP-004` (`P3`, `P4`, `T1`) | Terbukti |
| Status pelaksanaan di Detail Paket (`PBJ-DEC-132`) | `FE-PBJ-KP-003` kriteria (5) | Terbukti |
| Hapus aturan terpakai (`PBJ-VAL-071`) | `BE-PBJ-KP-004` | Terbukti |

**UAT pengguna (`04-prd-to-mvp.md` bagian 18):** 0 dari 12 dijalankan oleh pengguna bisnis. Skenario agen mencakup
isi `UAT-KP-01`..`12`, tetapi UAT adalah penerimaan oleh pemilik proses, bukan oleh pengembang.

---

## 4. Definition of Done MVP (`04-prd-to-mvp.md` bagian 19)

| Butir | Status | Bukti |
| --- | --- | --- |
| Registry submodule `Contract` `ACTIVE` sebelum model pertama | Terbukti | `AT-KP-60`; `PBJ-DEC-141`; `BE-PBJ-KP-001` |
| Satu paket berjalan dari `ORDERED` sampai kontrak `COMPLETED` di dev | Terbukti di dev dengan matriks uji | `AT-KP-02`, `07`, `22`, `41`; `UAT-KP-02`, `06`, `10` belum |
| Pemeriksa ≠ pencatat kontrak; pengaju ≠ penyetuju | Terbukti | `AT-KP-20`, `AT-KP-08` |
| Komitmen = nilai kontrak sesudah addendum; = nilai ber-BAST sesudah pemutusan | Terbukti | `AT-KP-32`, `AT-KP-43` |
| NCR kritis menahan penyelesaian tanpa pengecualian | Terbukti | `AT-KP-42` (`BE-PBJ-KP-011`, `FE-PBJ-KP-008`) |
| Nilai tertutup tanpa izin baca harga | Terbukti | `AT-KP-50` |
| Seeder idempoten; aturan contoh terisi | Terbukti | `AT-KP-64`; 2 aturan contoh aktif. Penggantian dengan aturan SOP adalah syarat K-3, bukan butir DoD |
| Setiap layar terjangkau dari menu atau layar induk | Terbukti | `AT-KP-63`: 20 / 20 butir menu, 7 jalur layar anak, `-06` lewat `FE-PBJ-KP-007` |
| Build backend dan frontend sukses; skema sesuai kamus data | Terbukti | `AT-KP-61`, `AT-KP-62` |
| Regresi `pemilihan-penyedia` sesudah empat metode integrasi baru | Terbukti | `BE-PBJ-PS-017`: regresi 15 / 15 `PASS` (`AT-PS-40`, `45`, `52`..`54`) |

10 dari 10 butir terbukti di dev. Pemakaian nyata tetap menunggu syarat di bagian 6.

---

## 5. Gap, dikelompokkan

| ID | Kelompok | Gap | Dampak nyata | Arahkan ke |
| --- | --- | --- | --- | --- |
| G-01 | Data/konfigurasi | Definisi `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-KTR-SELESAI`, dan `PBJ-KTR-PUTUS` masih `Draft`, tidak aktif; 0 baris matriks aktif (`PBJ-OQ-019`) | Ajukan kontrak, ajukan addendum, ajukan pemutusan, dan penyelesaian dengan pengecualian NCR kritis dijawab 409 `PBJ-VAL-091`. "Selesaikan" tanpa NCR kritis terbuka tetap berjalan langsung karena tidak lewat `Wfl` | Product Owner + admin `Wfl` |
| G-02 | Data/konfigurasi | Aturan SPK/Kontrak aktif hanya 2 baris contoh (`IsSample`), belum aturan SOP (`PBJ-OQ-042`) | Jenis dokumen (SPK atau Kontrak) dan syaratnya mengikuti aturan contoh, bukan aturan rumah sakit | Product Owner + admin Pengaturan Pengadaan (`UAT-KP-01`) |
| G-03 | Keamanan | Bundel izin `PBJ-DEC-139` (`contracts/permission-audit-matrix.md` bagian 3) belum diterapkan: 23 aksi kontrak terdaftar, 0 kebijakan aktif untuk jabatan nyata | **Contoh:** Teknisi IPSRS yang ditugaskan memeriksa kursi roda tidak melihat menu Pemeriksaan; unit peminta tidak melihat kontraknya (`UAT-KP-12`) | Admin Akses Role |
| G-04 | Keamanan | Pemilik keamanan sub-modul "belum ditetapkan" (`owners.security`), sama dengan tiga sub-modul lain | Penutupan nilai, pemisahan pemeriksa dari pencatat, dan pemisahan pengaju dari penyetuju sudah lulus uji, tetapi belum ditinjau orang yang berwenang | Product Owner menunjuk peninjau |
| G-05 | Kontrak/dokumentasi | `api-contract.md` 1.0 masih melabeli 7 tempat "Rencana (belum tersedia)", padahal 57 / 57 endpoint sudah ada. 91 baris delta `D-*` di 11 laporan backend belum dilipat ke kontrak. 63 baris `F-*` di 8 laporan frontend perlu dibaca untuk butir yang menyentuh kontrak. `PBJ-KP-PERM` bagian 4 belum memuat jendela unggah `PBJ-DEC-142`/`143` | Klien baru yang membaca kontrak mengira endpoint belum ada dan tidak tahu bentuk as-built | `design-business-module` (amandemen `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1) |
| G-06 | Desain/dokumentasi | Dokumen status basi. Manifest sub-modul: SHA `b6e8a7af`/`9e5b174e2`, `last_verified_at` dan `readiness` kosong, roadmap "rev 1, draft, 0/19 ✅", `decision_revision` 26 (`..141`), hash `00-interview-decisions.md` bergeser. `02-module-map.md` bagian 4: status K-08..K-10 masih "Dirancang". `MODULE-STATUS.md` baris 74: "desain approved, belum dibangun" | Pembaca manifest dan status modul mendapat SHA, status, dan kemajuan yang salah | `manage-module-blueprint` |
| G-07 | Test | UAT pengguna 0 / 12 | Belum ada bukti pemilik proses menerima alurnya | Product Owner |
| G-08 | Test/NFR | `NFR-KP-005` (daftar ≤ 2 detik untuk 1.000 kontrak) belum diukur. Basis data dev tidak punya volume itu, dan audit read-only tidak membuat data | Risiko daftar lambat pada volume nyata belum dinilai. Daftar memakai paginasi server dan index skema (`BE-PBJ-KP-003`: 27 index) | Product Owner menetapkan lingkungan data volume; ukur pada audit ulang |
| G-09 | Integrasi/backend | Temuan lampiran `Common` F-1/F-2 (`PBJ-DEC-144`) belum punya task di roadmap `perencanaan-permintaan`. F-1: unggah menjawab 200, bukan 201, dan galat 409/422 tanpa `errors.code`. F-2: pesan 409 `PBJ-VAL-083` "Dokumen sudah final" juga muncul bagi pengguna yang hanya tidak berizin ubah pada dokumen draf | **Contoh:** pemeriksa yang membuka SPK draf lalu mencoba mengunggah lampiran membaca "Dokumen sudah final", padahal SPK masih draf. Penolakannya benar; pesannya menyesatkan | `plan-module-delivery` (`perencanaan-permintaan`), lalu satu task `build-module-backend` |
| G-10 | Operasional | Frontend: 13 berkas diubah dan 13 entri baru (`FE-PBJ-KP-007`/`008`) belum di-commit. Backend: 4 berkas dokumen, ditambah laporan ini | Commit berikutnya tanpa berkas ini kehilangan layar addendum, layar penyelesaian, laporan dua task terakhir, dan tanda ✅ roadmap | Pengguna (commit mandiri) |
| G-11 | Governance (tidak memblokir) | Salinan registry di skill suite `quilvian-engineering-skills` 1.18.0 (`.claude/rules/backend/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`) tidak memuat satu pun baris Procurement. Registry repository backend memuat baris `Contract` `ACTIVE` (baris 61, changelog baris 171) | Builder mengikuti source repository, sesuai aturan "source yang berlaku, selisih dilaporkan". Agent yang hanya membaca salinan suite bisa salah menyimpulkan `QBE-MOD-002` | Pemilik registry dan skill suite |

Catatan pemeriksaan roadmap: kartu `BE-PBJ-KP-001`..`008` menulis tanda sebelum task ID (`### ✅ \`BE-PBJ-KP-001\``),
sedangkan kartu `009`..`011` menulis tanda sesudahnya. Tandanya sama di semua titik (kartu, baris `Status`, grafik,
tabel), jadi ini perbedaan gaya, bukan gap.

**Pemeriksaan tingkat modul (`COMPOSITE`):**

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0 dari 13 (`K-01`..`K-13`): semuanya punya sub-modul pemilik di `02-module-map.md` bagian 4. `K-08`, `K-09`, dan `K-10` milik `kontrak-pelaksanaan` |
| Tabel bertuan ganda | 0: setiap kelompok data di `02-module-map.md` bagian 2 punya satu pemilik. `PrcContract*`, `PrcInspection*`, `PrcBast`, `PrcNonConformance`, dan `MstProcurementContractTypeRule` hanya milik `kontrak-pelaksanaan`. Paket dan penetapan dibaca lewat `GetOrderedAsync`/`ListOrderedAsync` milik `pemilihan-penyedia`. Komitmen pagu ditulis lewat `ReallocateCommitmentAsync` milik `pemilihan-penyedia` (`PBJ-PS-INT` 1.2) |
| Sub-modul lain | `perencanaan-permintaan`, `manajemen-vendor`, dan `pemilihan-penyedia` masing-masing `READY_WITH_CONDITIONS` menurut laporan kesiapan terakhirnya. Audit ini tidak mengaudit ulang ketiganya |

**Verdict modul:** sub-modul terlemah `READY_WITH_CONDITIONS`, dan kedua pemeriksaan tingkat modul lulus. Verdict
modul `PBJ-BP-001` naik dari `NOT_READY` menjadi `READY_WITH_CONDITIONS`. Syarat modul adalah gabungan syarat keempat
sub-modul. Yang sama di semua sub-modul adalah matriks `Wfl` dari SOP, penerapan bundel izin, pemilik keamanan, dan UAT.

---

## 6. Syarat (`READY_WITH_CONDITIONS`)

Sub-modul boleh dibuka ke pengguna setelah syarat K-1 sampai K-3 terpenuhi. K-4 sampai K-8 boleh menyusul, tetapi
wajib selesai sebelum sign-off akhir.

| No | Syarat | Pemilik | Mitigasi selama belum terpenuhi | Risiko bila diabaikan |
| ---: | --- | --- | --- | --- |
| K-1 | Isi matriks `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-KTR-SELESAI`, dan `PBJ-KTR-PUTUS` dari SOP, termasuk langkah bersyarat `PBJ_OVER_BUDGET` pada addendum, lalu aktifkan definisinya (G-01) | Product Owner + admin `Wfl` | Fail-closed: pengajuan ditolak 409 `PBJ-VAL-091`, tidak jatuh ke penyetuju yang salah. Mesin sudah terbukti jalan dengan matriks uji (`AT-KP-06`..`08`, `30`..`35`, `42`..`44`) | Kontrak tidak pernah berjalan; addendum dan pemutusan tidak bisa diproses |
| K-2 | Terapkan bundel izin `PBJ-DEC-139` di Akses Role (G-03) | Admin Akses Role | Menu dan tombol tersembunyi tanpa izin; endpoint menjawab 403 | Pemeriksa, unit peminta, dan penyetuju tidak bisa bekerja |
| K-3 | Ganti 2 aturan contoh dengan aturan SPK/Kontrak dari SOP (G-02) | Product Owner + admin Pengaturan Pengadaan | Aturan contoh bertanda `IsSample` dan dapat dinonaktifkan; aturan yang sudah dipakai tidak bisa dihapus (`PBJ-VAL-071`) | Jenis dokumen dan syaratnya bukan aturan rumah sakit |
| K-4 | Tunjuk pemilik keamanan dan tinjau penutupan nilai serta pemisahan peran (G-04) | Product Owner | `AT-KP-08`, `20`, `50` lulus | Celah yang luput dari uji fungsional tidak tertangkap |
| K-5 | Jalankan `UAT-KP-01`..`12` bersama pengguna (G-07) | Product Owner | Skenario agen sudah mencakup isi UAT | Alur tidak sesuai kebiasaan kerja lapangan |
| K-6 | Amandemen `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1, lalu segarkan manifest, peta modul, dan `MODULE-STATUS.md` (G-05, G-06) | `design-business-module` (kontrak); `manage-module-blueprint` (manifest, peta modul, status modul) | Delta tercatat di laporan task | Klien lain salah tafsir; status modul menyesatkan |
| K-7 | Commit berkas `FE-PBJ-KP-007`/`008` dan dokumen (G-10) | Pengguna | — | Kode dua task terakhir dan buktinya hilang dari riwayat Git |
| K-8 | Ukur `NFR-KP-005` dengan sekurang-kurangnya 1.000 kontrak (G-08) | Product Owner (lingkungan data); `verify-module-readiness` (pengukuran) | Paginasi server dan 27 index skema (`BE-PBJ-KP-003`) | Daftar lambat saat volume tumbuh |

G-09 (pesan lampiran `Common`) dan G-11 (salinan registry suite) tidak menjadi syarat. Keduanya punya pemilik dan jalur
di bagian 5, dan tidak menghentikan proses.

**Risiko yang disengaja (sesuai keputusan, bukan gap):** PO dibuat di BLM, bukan di Quilvian (`PBJ-DEC-001`). SLA,
notifikasi, dan retensi arsip ditunda ke `POST-MVP` (`PBJ-OQ-015`).

---

## 7. Langkah berikutnya

1. **Pengguna:** commit 26 entri frontend dan dokumen backend, termasuk laporan ini (K-7).
2. **Product Owner + admin `Wfl`:** isi matriks keempat alur `PBJ-KTR*` dari SOP, lalu aktifkan definisinya (K-1,
   `PBJ-OQ-019`).
3. **Admin Akses Role:** terapkan bundel `PBJ-DEC-139` (K-2).
4. **Product Owner + admin Pengaturan Pengadaan:** ganti aturan contoh dengan aturan SOP (K-3, `PBJ-OQ-042`).
5. **Product Owner:** tunjuk pemilik keamanan (K-4), lalu jadwalkan `UAT-KP-01`..`12` (K-5).
6. **`design-business-module`:** amandemen `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1. **`manage-module-blueprint`:**
   segarkan manifest sub-modul dan modul, `02-module-map.md`, dan `MODULE-STATUS.md` (K-6).
7. **`plan-module-delivery` di `perencanaan-permintaan`:** tambah task perbaikan lampiran `Common` F-1/F-2
   (`PBJ-DEC-144`, G-09).
8. Sesudah K-1..K-5 dan K-8: jalankan `verify-module-readiness` ulang untuk sign-off sub-modul dan modul.

---

## 8. Tindak lanjut sesudah audit

| Tanggal | Syarat | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 11 Desember 2026 | K-7 (G-10) | Pengguna meng-commit seluruh berkas: backend `a0aa1f32` (laporan `FE-PBJ-KP-007`/`008`, roadmap, traceability, laporan ini; tanpa kode), frontend `f1916a786` (28 berkas `FE-PBJ-KP-007`/`008`). Kedua repository bersih. Pemeriksaan: 0 berkas `src` frontend lebih baru dari `BUILD_ID` 09.05.50, jadi versi yang di-commit sama dengan versi yang di-build dan diuji; kode backend sama dengan `774e9ec8` yang diaudit | Pengguna |
| 11 Desember 2026 | K-6 bagian manifest dan status (G-06) | Manifest sub-modul: SHA `a0aa1f32`/`f1916a786`, `last_verified_at` 2026-12-11, `readiness` `READY_WITH_CONDITIONS` beserta tautan laporan ini, `decision_revision` 28 (`PBJ-DEC-001`..`147`), roadmap 19/19 ✅, `open_items` (K-1..K-8, G-09, G-11), hash `00-interview-decisions.md` dan `02-module-map.md` dihitung ulang. `02-module-map.md`: K-08..K-10 dibangun, migration urutan 11–12 diterapkan di dev, status modul diturunkan `approved`. Manifest modul: SHA, `decision_revision`, status sub-modul, `module_readiness` `READY_WITH_CONDITIONS`. `MODULE-STATUS.md`: baris `kontrak-pelaksanaan`, fase, penghambat KP, bukti usang. Manifest `pemilihan-penyedia`: dua baris basi tentang `BE-PBJ-PS-017` | `manage-module-blueprint` |
| 11 Desember 2026 | K-6 bagian kontrak (G-06) | Draf `PBJ-KP-API` 1.1 (57 endpoint tersedia, kode status dan DTO as-built `a0aa1f32`, nilai kode dan label, delta `D-*` `BE-PBJ-KP-001`..`011` dan butir `F-*` frontend yang menyangkut bentuk API; tanpa endpoint baru) dan `PBJ-KP-PERM` 1.1 (bagian 4.1 jendela unggah `PBJ-DEC-142`/`143`; tanpa perubahan resource, aksi, atau bundel). Manifest mencatat `pending_set` 1.1 dan hash baru; set yang berlaku tetap 1.0 | `design-business-module` (status `draft`) |
| 11 Desember 2026 | K-6 approval kontrak | Pengguna sesi menyetujui `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1 apa adanya (`PBJ-DEC-148`, decision revision 29). Kedua berkas berstatus `approved`; manifest sub-modul mencatat set kontrak 1.1 dan hash baru | Pengguna sesi (approval); dicatat agen |

K-6 dan K-7 selesai. K-1..K-5 dan K-8 masih terbuka. Verdict tetap `READY_WITH_CONDITIONS`.

---

## 9. Audit ulang 14 Desember 2026 — roadmap revisi 2–3 dan set kontrak 1.2

Bagian ini menambah, bukan menggantikan, audit pertama di bagian 1–8. Bagian 1–8 tetap menjadi catatan atas roadmap
revisi 1.

### 9.1 Lingkup dan masukan

| Field | Nilai |
| --- | --- |
| Yang baru sejak audit pertama | Roadmap frontend revisi 2 (`FE-PBJ-KP-009` ✅, 11 Desember 2026) dan revisi 3 (`FE-PBJ-KP-010` ✅, 14 Desember 2026). Kontrak set 1.1 (`PBJ-DEC-148`) dan set 1.2 (`PBJ-DEC-149`, `150`). `FR-KP-062` menyebut jendela arsip; `FR-KP-063`..`065`, `AT-KP-65`..`68`, `UAT-KP-13`..`15`, dan satu butir DoD baru |
| Keputusan yang berlaku | `PBJ-DEC-109`..`143`, `148`..`150` untuk sub-modul ini; `PBJ-DEC-144` (lampiran `Common`) dikerjakan di `perencanaan-permintaan` |
| Kontrak yang berlaku | Set 1.2: `PBJ-KP-API` 1.2, `-PERM` 1.2, `-TEST` 1.2 (43 skenario), `-MVP` 1.2, `03-frontend-architecture.md` amandemen A-1; `-STATE`, `-VAL`, `-INT` tetap 1.0 |
| Source yang diaudit | Backend `74890eefb` (branch `sukmagp`) + 3 berkas dokumen belum di-commit (manifest sub-modul, manifest modul, `MODULE-STATUS.md`, hasil penyegaran 14 Desember 2026). Frontend `cd09cce4c` (branch `sukmagpV2`, bersih) |
| Masukan desain | Hash 20 masukan dan artefak cocok dengan manifest sub-modul hasil penyegaran 14 Desember 2026. Dua berkas roadmap bergeser hari itu karena tanda status `FE-PBJ-KP-010`, dan nilai barunya sudah dicatat. Desain tidak basi |
| Lingkungan | `QuilvianNewDevSukma`. Audit hanya menjalankan `SELECT`. Data uji `FE-PBJ-KP-009` dan `010` sudah di-soft-delete |

### 9.2 Ringkasan untuk pembaca umum

Sejak audit pertama, petugas kini dapat melampirkan dokumen langsung dari layar pada empat jenis dokumen:

- **Arsip kontrak** (jaminan yang datang sesudah kontrak disetujui) selama kontrak Aktif.
- **Naskah addendum** bertanda tangan selama addendum masih draf.
- **Foto dan BAST bertanda tangan** pada pemeriksaan, dari tab Pemeriksaan & BAST maupun dari Detail BAST.
- **Foto kerusakan** pada NCR yang masih terbuka.

Di luar jendela itu lampiran tetap dapat dibaca dan diunduh, tetapi tidak dapat ditambah, diganti, atau ditarik.

**Contoh:** teknisi memeriksa 5 kursi roda, menerima 4, dan menolak 1. Ia mengunggah BAST yang sudah ditandatangani dari
Detail BAST, lalu dua foto rangka tergores ke NCR. Sesudah NCR ditutup, tombol unggah hilang, tetapi kedua foto tetap
dapat diunduh.

Hal yang membuat sub-modul belum bisa dipakai pengguna nyata **tidak berubah**. Pemeriksaan basis data hari ini:

- keempat alur persetujuan `PBJ-KTR*` masih `Draft`, tidak aktif, dan tanpa matriks aktif;
- 0 jabatan nyata punya izin atas 25 aksi kontrak dan lampiran;
- aturan SPK/Kontrak masih 2 aturan contoh.

Karena itu verdict tetap **`READY_WITH_CONDITIONS`**.

### 9.3 Skor kesiapan per dimensi

| Dimensi | Bobot | Skor | Bukti | Gap/blocker |
| --- | ---: | ---: | --- | --- |
| Fondasi | 20% | 5 / 7 | Sama dengan audit pertama. `SELECT` 14 Desember 2026: `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-KTR-SELESAI`, `PBJ-KTR-PUTUS` = `Draft`, tidak aktif, 0 matriks aktif; 13 definisi `PBJ-*` seluruhnya tidak aktif; aturan SPK/Kontrak 2 / 2 aktif bertanda `IsSample` | G-01, G-02 |
| Backend | 25% | 11 / 11 task; 57 / 57 endpoint berizin | `git diff db69255bb..74890eefb -- Areas/Corporate/ProcurementManagement` kosong. Kode `Contract` sama dengan `774e9ec8` yang diaudit; `Common` berubah hanya di `ProcurementAttachmentsController` (`BE-PBJ-017` ✅, `09ec69f08`). Jendela unggah empat jenis dokumen ditegakkan `ProcurementContractAccessProvider` (`BE-PBJ-KP-005` D-1..D-4). Galat lampiran membawa `errors.code` `PBJ-VAL-080`..`083` (`BE-PBJ-017`) | Pesan 409 `PBJ-VAL-083` belum menyebut sebab sebenarnya (`BE-PBJ-018` ⛔ [PP], G-09) |
| Frontend | 20% | 10 / 10 task; 10 / 10 laporan | `FE-PBJ-KP-009`: uji layar 9 / 9, build pengguna `PASS` 11 Desember 2026. `FE-PBJ-KP-010`: uji layar 21 / 21, ESLint 12 berkas dan `lint:errors` exit 0, build pengguna `PASS` 14 Desember 2026 10.53–10.57 WIB atas `cd09cce4c` (mencakup merge `1bf688861`). Penanda jendela: `use-contract-addendum-detail.jsx:88`, `use-contract-bast-detail.jsx:72`, `use-contract-nonconformance-detail.jsx:72`; gerbang izin baca: `contract-addendum-detail-view.jsx:168`, `contract-bast-detail-view.jsx:155`, `contract-nonconformance-detail-view.jsx:161`, `contract-detail-view.jsx:487` | Tab Lampiran arsip kontrak `-03` belum memeriksa `ProcurementAttachment : Read` (G-12) |
| Integrasi dan runtime | 15% | 6 / 6 terbukti di dev; lampiran 4 / 4 jenis dokumen terbukti di layar; 0 / 4 alur `Wfl` dikonfigurasi | Audit pertama, ditambah: lampiran `PBJ_CONTRACT` (`FE-PBJ-KP-009`), `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_NCR` (`FE-PBJ-KP-010`) lewat `Common` milik `perencanaan-permintaan`. Sesudah merge integrasi, fixture `FE-PBJ-KP-010` lewat API melewati persetujuan `Wfl` pagu, PR, persiapan dan penetapan paket, serta kontrak | G-01, G-03; uji ulang sesudah merge belum lengkap (G-13) |
| Verifikasi penerimaan | 20% | 43 / 43 `AT-KP`; 0 / 15 `UAT-KP`; 0 / 1 NFR performa | Bagian 9.4 | G-07, G-08 |

**Kemajuan scaffold:** 21 / 21 task ✅ dan 21 / 21 laporan tracked ada. Grafik backend memuat 14 pasangan prasyarat dan
grafik frontend 21 pasangan; keduanya sama dengan isi kolom `Dependency`. Setiap node bertanda ✅, sama dengan judul
kartu, baris `Status`, tabel task, dan `requirement-traceability.md`.
**Kesiapan ujung-ke-ujung di lingkungan nyata:** belum, karena K-1..K-3 belum terpenuhi.

### 9.4 Uji penerimaan baru

Denominator naik dari 39 ke 43 skenario (`PBJ-KP-TEST` 1.2 bagian 7). Keempat skenario baru diuji di layar dengan akun
non-SuperAdmin: Tim Pengadaan, pemeriksa, staf tanpa `ReadPrice`, dan staf tanpa `ProcurementAttachment : Read`.

| Skenario | Isi singkat | Bukti (`FE-PBJ-KP-010` bagian 6) | Status |
| --- | --- | --- | --- |
| `AT-KP-65` | Naskah addendum diunggah lalu addendum diajukan; pembaca tanpa `ReadPrice` | `A1` (201 `ADDENDUM`), `A2` (Ganti versi v2, Tarik 200), `A3` (Ajukan 200, lalu hanya baca), `N1` (hanya Lainnya, naskah tersembunyi) | Terbukti |
| `AT-KP-66` | Foto dari baris `-03`, BAST dari `-14`, pemeriksaan tanpa BAST | `P1` (5 / 5 baris bertombol Lampiran, Foto 201), `P2` (BAST 201, daftar sama di `-03` dan `-14`), `P3` (pemeriksaan seluruhnya ditolak punya unggah) | Terbukti |
| `AT-KP-67` | Dua foto NCR, lalu NCR ditutup | `P5` (201 ×2, Tutup NCR 200, hanya baca, unduh 200 ×2) | Terbukti |
| `AT-KP-68` | (a) batal dan kontrak Selesai; (b) tanpa `ProcurementInspection : Create`; (c) berkas palsu; (d) balapan pembatalan | (a) `P4`, `P6`; (b) `B1`; (c) `P3` 422 `PBJ-VAL-081`; (d) `P7` di `-03` dan `P8` di `-14`, 409 `PBJ-VAL-083`, dokumen dimuat ulang | Terbukti |
| **Total sub-modul** | | | **43 / 43** |

`FR-KP-062` (arsip kontrak) kini juga terbukti di layar saat kontrak Aktif (`FE-PBJ-KP-009`, 9 / 9). Bukti backend
`BE-PBJ-KP-005` `K5-01`..`K5-07` tetap berlaku.

**UAT pengguna:** 0 dari 15. `UAT-KP-13`..`15` sudah dicakup skenario Playwright, tetapi UAT adalah penerimaan oleh
pemilik proses.

### 9.5 Definition of Done (`04-prd-to-mvp.md` 1.2 bagian 19)

Sepuluh butir lama tetap terbukti (bagian 4). Butir baru dan butir build diperbarui:

| Butir | Status | Bukti |
| --- | --- | --- |
| Lampiran addendum, pemeriksaan, dan NCR dapat diunggah dari layar selama jendela unggah terbuka, dan hanya dibaca di luarnya | Terbukti | `AT-KP-65`..`68` |
| Build backend dan frontend sukses; skema sesuai kamus data | Terbukti | Frontend: build pengguna 14 Desember 2026 atas `cd09cce4c`. Backend: kode Pengadaan tidak berubah sejak build pengguna `BE-PBJ-017` (11 Desember 2026); tanpa migration baru. `AT-KP-62` tetap berlaku |

11 dari 11 butir terbukti di dev.

### 9.6 Status gap

| ID | Status 14 Desember 2026 | Keterangan |
| --- | --- | --- |
| G-01 | Terbuka | `SELECT` hari ini: 0 / 4 definisi `PBJ-KTR*` aktif, 0 matriks aktif. Di 13 definisi `PBJ-*` tersisa 315 baris matriks uji (kode `UJI…`) yang sudah nonaktif; tidak ada baris non-uji. Sisa itu tidak memengaruhi routing, tetapi akan terlihat admin saat mengisi matriks SOP |
| G-02 | Terbuka | 2 / 2 aturan aktif bertanda `IsSample` |
| G-03 | Terbuka | 25 aksi terdaftar (`ProcurementContract` 9, `ProcurementContractAddendum` 4, `ProcurementInspection` 3, `ProcurementNonConformance` 3, `ProcurementContractTypeRule` 4, `ProcurementAttachment` 2); 0 kebijakan aktif. Catatan: bundel Penyetuju `PBJ-DEC-139` tidak memuat `ProcurementAttachment : Read`, sehingga penyetuju addendum tidak melihat naskah yang diunggah. Ini ikut diputuskan saat K-2 diterapkan |
| G-04 | Terbuka | `owners.security` masih belum ditetapkan |
| G-05 | **Ditutup** | `PBJ-KP-API` 1.1 lalu 1.2 (`PBJ-DEC-148`, `150`): 57 endpoint tersedia, 0 label "Rencana (belum tersedia)" di isi kontrak. `PBJ-KP-PERM` 1.1 dan 1.2 memuat jendela unggah bagian 4.1 |
| G-06 | **Ditutup**, satu sisa kecil | Manifest sub-modul, manifest modul, dan `MODULE-STATUS.md` disegarkan 11 dan 14 Desember 2026. Sisa: baris `kontrak-pelaksanaan` di `02-module-map.md` bagian 1 masih menulis "roadmap revisi 1, 19/19". Mengubahnya menggeser hash masukan, jadi sebaiknya dirapikan bersama pembaruan peta modul berikutnya (`manage-module-blueprint`) |
| G-07 | Terbuka | UAT 0 / 15 |
| G-08 | Terbuka | Dev punya 0 kontrak aktif (48 baris uji sudah di-soft-delete). `NFR-KP-005` tetap belum dapat diukur |
| G-09 | F-1 **ditutup**; F-2 terbuka | F-1: `BE-PBJ-017` ✅. F-2 (`BE-PBJ-018` ⛔) kini terlihat di layar: pada `FE-PBJ-KP-010` `P7` dan `P8`, pemeriksaan yang batal menghasilkan pesan "Dokumen sudah final; lampiran tidak dapat diubah." Penolakannya benar, tetapi sebabnya kurang tepat |
| G-10 | **Ditutup**, sisa dokumen | Kode dan bukti sudah di-commit: `a0aa1f32`/`f1916a786`, lalu `74890eefb`/`cd09cce4c`. Yang belum di-commit: 3 berkas status hasil penyegaran 14 Desember 2026 dan laporan ini |
| G-11 | Terbuka (tidak memblokir) | Tidak berubah |

Gap baru:

| ID | Kelompok | Gap | Dampak nyata | Arahkan ke |
| --- | --- | --- | --- | --- |
| G-12 | Frontend (konsistensi izin) | Tab Lampiran arsip kontrak di Detail Kontrak `-03` (`contract-detail-view.jsx:499`–`501`, `FE-PBJ-KP-003`/`009`) tampil tanpa memeriksa `ProcurementAttachment : Read`. Tiga layar lampiran lain sudah menyembunyikan wilayahnya (03-FE bagian 4.4.1 butir 1) | Tidak ada kebocoran data, karena `GET /attachments` dijaga `[AccessPermission("ProcurementAttachment", "Read")]` dan menjawab 403. **Contoh:** pengguna yang boleh membaca kontrak tetapi tidak memegang izin itu tetap melihat tab Lampiran; isinya gagal dimuat (dari review kode, belum diuji di layar), padahal di tiga layar lain wilayahnya tidak tampil | `plan-module-delivery`: satu task frontend kecil bila pemilik menghendaki |
| G-13 | Integrasi/test | Sesudah merge integrasi `46ad1a832` dan `246836c8b`, sebagian jalur belum diuji ulang di layar: keputusan persetujuan addendum, pemutusan, persetujuan vendor, dan tautan "Buka di Finance" `-07`/`-11`. Merge `246836c8b` hanya menyentuh `LaboratoryManagement`, `PatientManagement`, dan `Program.cs` | Risiko rendah. Layanan `Wfl` bersama sudah terbukti untuk pagu, PR, paket, dan kontrak sesudah merge | Product Owner, bersama K-5 (UAT) |

### 9.7 Pemeriksaan tingkat modul

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0. Set 1.2 tidak menambah kemampuan. `FR-KP-063`..`065` berada di `EPIC KP-07` milik K-08..K-10 `kontrak-pelaksanaan` |
| Tabel bertuan ganda | 0. Tidak ada tabel baru. Lampiran tetap disimpan di tabel `Common` milik `perencanaan-permintaan`; sub-modul ini hanya menambah jenis dokumen dan kebijakan kategori |
| Sub-modul lain | Tidak diaudit ulang. `perencanaan-permintaan`, `manajemen-vendor`, dan `pemilihan-penyedia` tetap `READY_WITH_CONDITIONS` menurut laporan terakhirnya |

### 9.8 Syarat dan verdict

Syarat tidak bertambah. K-6 dan K-7 tetap selesai. K-1..K-5 dan K-8 tetap terbuka dengan pemilik dan mitigasi seperti
bagian 6. G-12 dan G-13 tidak menjadi syarat: risikonya terbatas, tidak ada data yang bocor, dan keduanya punya jalur.

**Verdict sub-modul:** `READY_WITH_CONDITIONS` (tidak berubah).
**Verdict modul:** `READY_WITH_CONDITIONS`, diturunkan dari sub-modul terlemah. Kedua pemeriksaan tingkat modul lulus.

### 9.9 Langkah berikutnya

1. **Pengguna:** commit 3 berkas status dan laporan ini.
2. **Product Owner + admin `Wfl`:** isi matriks keempat alur `PBJ-KTR*` dari SOP, lalu aktifkan (K-1). Baris matriks uji
   nonaktif boleh dihapus saat itu.
3. **Admin Akses Role:** terapkan bundel `PBJ-DEC-139` (K-2). Putuskan juga apakah penyetuju diberi
   `ProcurementAttachment : Read` agar bisa membaca naskah addendum.
4. **Product Owner + admin Pengaturan Pengadaan:** ganti aturan contoh dengan aturan SOP (K-3).
5. **Product Owner:** tunjuk pemilik keamanan (K-4), lalu jadwalkan `UAT-KP-01`..`15` (K-5). Masukkan jalur G-13 ke UAT.
6. **`plan-module-delivery`** (opsional): task frontend kecil untuk G-12.
7. **`design-business-module` di `perencanaan-permintaan`:** amandemen `PBJ-PP-API`/`VAL` untuk F-2, lalu `BE-PBJ-018` (G-09).
8. Sesudah K-1..K-5 dan K-8: `verify-module-readiness` ulang untuk sign-off.

### 9.10 Tindak lanjut sesudah audit ulang

| Tanggal | Gap | Yang dikerjakan | Oleh |
| --- | --- | --- | --- |
| 14 Desember 2026 | G-12 | Pengguna sesi memilih task kode. Roadmap frontend revisi 4 menambah `FE-PBJ-KP-011`: tab Lampiran arsip kontrak hanya tampil bagi pemegang `ProcurementAttachment : Read`. Tanpa gerbang; selisih teks baris Lampiran `-03` di `03-frontend-architecture.md` dicatat sebagai delta dokumentasi. Task belum dikerjakan | `plan-module-delivery` |
| 14 Desember 2026 | G-12 | `FE-PBJ-KP-011` ✅ (uji layar 16/16, build pengguna `PASS`); G-12 ditutup pada audit ulang terbatas, bagian 10 | `build-module-frontend`, `verify-module-readiness` |

---

## 10. Audit ulang terbatas 14 Desember 2026 sore — roadmap frontend revisi 4 (`FE-PBJ-KP-011`)

Bagian ini menambah, bukan menggantikan, bagian 1–9. Cakupannya hanya task baru di roadmap frontend revisi 4 dan gap G-12 yang
ditutupnya. Dimensi lain diperiksa ulang sebatas memastikan tidak ada yang bergeser.

### 10.1 Lingkup dan masukan

| Field | Nilai |
| --- | --- |
| Yang baru sejak bagian 9 | Roadmap frontend revisi 4: `FE-PBJ-KP-011` ✅ 14 Desember 2026 (tab Lampiran arsip kontrak mengikuti `ProcurementAttachment : Read`). Laporan `task/report/frontend/FE-PBJ-KP-011.md` |
| Keputusan dan kontrak | Tidak berubah: `PBJ-DEC-109`..`143`, `148`..`150`; set kontrak 1.2. `FE-PBJ-KP-011` tidak menambah endpoint, field, izin, atau skenario `AT-KP` |
| Source yang diaudit | Backend `48350d2bd` (branch `sukmagp`) + 3 berkas status belum di-commit (manifest sub-modul, manifest modul, `MODULE-STATUS.md`, hasil penyegaran 14 Desember 2026 sore). `git diff 74890eefb..48350d2bd` di luar `docs` kosong. Frontend `8e7c3c9d5` (branch `sukmagpV2`). `FE-PBJ-KP-011` ada di `5bff611cb`; `git diff 5bff611cb..HEAD` atas folder `contract/`, panel lampiran bersama, hook izin, dan route `contracts/` kosong |
| Perubahan frontend lain (di luar cakupan) | Commit pengguna `6584500f6` dan 4 berkas belum di-commit milik layar perencanaan `perencanaan-permintaan`. Perubahan CSS bersama `procurement.module.css` hanya menambah 13 kelas baru (`cardHeading`, `lineEditor*`) dan tidak mendefinisikan ulang kelas yang dipakai layar kontrak |
| Masukan desain | Hash 20 masukan dan artefak cocok 20 / 20 dengan manifest sub-modul hasil penyegaran 14 Desember 2026 sore |
| Lingkungan | `QuilvianNewDevSukma`. Audit hanya menjalankan `SELECT`. Data uji `FE-PBJ-KP-011` sudah di-soft-delete |

### 10.2 Ringkasan untuk pembaca umum

Detail Kontrak kini memperlakukan arsip kontrak sama seperti lampiran addendum, pemeriksaan, BAST, dan NCR. Pengguna yang tidak
boleh membaca lampiran tidak lagi melihat tab Lampiran yang pasti gagal dimuat.

**Contoh:** staf IGD dengan bundel Unit Peminta membuka SPK milik unitnya. Ia melihat tab Ringkasan sampai Riwayat, tanpa tab
Lampiran. Tautan lama yang menunjuk `?tab=attachments` membuka tab Ringkasan, tanpa pesan galat. Tim Pengadaan yang membuka SPK
yang sama tetap melihat tab Lampiran dan tetap dapat mengunggah jaminan selama kontrak Aktif.

Hal yang membuat sub-modul belum bisa dipakai pengguna nyata **tidak berubah**:

- keempat alur persetujuan `PBJ-KTR*` masih `Draft` dan tanpa matriks aktif;
- belum ada jabatan nyata yang berizin atas 25 aksi kontrak dan lampiran;
- aturan SPK/Kontrak masih 2 aturan contoh.

Verdict tetap **`READY_WITH_CONDITIONS`**.

### 10.3 Rantai bukti G-12

| Mata rantai | Bukti |
| --- | --- |
| Aturan | `PBJ-KP-PERM` 1.2 bagian 4: membaca lampiran butuh `ProcurementAttachment : Read`. `03-frontend-architecture.md` amandemen A-1 bagian 4.4.1 butir 1 dipakai sebagai konvensi sub-modul. `PBJ-FE-003`: tombol tersembunyi bukan pengganti cek server |
| Penjaga server (tidak berubah) | `ProcurementAttachmentsController`: `GET /attachments` dan `GET /attachments/{id}/download` dijaga `[AccessPermission("ProcurementAttachment", "Read")]`; tanpa izin itu jawabannya 403 |
| Task | `FE-PBJ-KP-011` ✅, roadmap frontend revisi 4, prasyarat `FE-PBJ-KP-010` ✅ |
| Kode | `contract-detail-view.jsx` di `8e7c3c9d5`: baris 414 menyaring tab Addendum dan Lampiran menurut izin baca masing-masing; baris 415 menurunkan tab terpilih menjadi tab pertama yang terlihat; baris 504 memasang panel arsip hanya bila tab Lampiran terpilih **dan** pengguna memegang `ProcurementAttachment : Read` |
| Uji layar | 16 / 16 `PASS`, aktor non-SuperAdmin. Tanpa izin baca: tab tidak ada di kontrak Aktif dan Draf, 10 tab lain berisi tanpa galat, `?tab=attachments` membuka Ringkasan, dan **0** request `GET /attachments?documentType=PBJ_CONTRACT` sepanjang sesi, termasuk saat halaman dimuat penuh. Dengan izin baca tanpa `Upload` atau tanpa `ProcurementContract : Update`: hanya baca, Unduh 200. Tim Pengadaan: Jaminan 201 saat Aktif, hanya baca saat Menunggu Persetujuan, unggah terbuka saat Draf. Regresi `FE-PBJ-KP-010`: tombol Lampiran baris pemeriksaan tetap tampil bagi pemeriksa dan tersembunyi tanpa izin baca |
| Build | Build pengguna 14 Desember 2026 13.47–13.50 WIB atas versi akhir; chunk Detail Kontrak memuat penyaring baru |
| Tautan masuk | Layar pemantauan membuka Detail Kontrak dengan `?tab=schedule`, `terms`, `inspections`, atau `issues`. Tidak ada tautan aplikasi yang membuka `?tab=attachments`; jalur itu hanya dari URL yang diketik atau disimpan |

Endpoint yang dijaga (tidak berubah):

#### Corporate / Procurement Management / Common / Attachment

| Method | Path | Kegunaan | Hak akses | Kode status |
| --- | --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/attachments?documentType=PBJ_CONTRACT&documentId={id}` | Daftar arsip kontrak | `ProcurementAttachment : Read` + izin baca kontrak; kategori `KONTRAK`/`JAMINAN` butuh `ProcurementContract : ReadPrice` | 200; 403 tanpa izin; 404 di luar cakupan |
| `GET` | `/api/v1/corporate/procurement-management/attachments/{id}/download` | Unduh | `ProcurementAttachment : Read` | 200; 403; 404 |

### 10.4 Kemajuan dan dimensi yang bergeser

| Dimensi | Bagian 9 | Sekarang | Bukti |
| --- | --- | --- | --- |
| Frontend | 10 / 10 task, G-12 terbuka | 11 / 11 task, 11 / 11 laporan, G-12 ditutup | Bagian 10.3 |
| Fondasi, backend, integrasi, verifikasi penerimaan | Lihat bagian 9.3 | Tidak berubah | Kode backend tidak berubah; `SELECT` hari ini sama dengan bagian 9.6 (rincian di 10.5) |

**Kemajuan scaffold:** 22 / 22 task ✅ (11 BE, 11 FE) dan 22 / 22 laporan tracked ada. Grafik frontend memuat 22 pasangan
prasyarat, sama dengan isi kolom `Dependency`. Setiap node bertanda ✅, sama dengan judul kartu, baris `Status` (11 / 11 di
frontend, 11 / 11 di backend), tabel task, dan `requirement-traceability.md`.

**Uji penerimaan:** tetap 43 / 43 `AT-KP` (task ini tidak menambah skenario). **UAT:** 0 / 15. **DoD:** 11 / 11 di dev.

### 10.5 Status gap

| ID | Status sore ini | Keterangan |
| --- | --- | --- |
| G-01 | Terbuka | `SELECT`: `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-KTR-SELESAI`, `PBJ-KTR-PUTUS` = `Draft`, tidak aktif, 0 matriks aktif (20, 9, 3, 3 baris matriks uji nonaktif). 0 / 13 definisi `PBJ-*` aktif; 0 matriks `UJI*` aktif |
| G-02 | Terbuka | 2 / 2 aturan aktif bertanda `IsSample` |
| G-03 | Terbuka | 25 aksi terdaftar, 0 kebijakan aktif, 0 jabatan nyata berizin. Bundel Penyetuju, Keuangan, dan Unit Peminta tanpa `ProcurementAttachment : Read`; sesudah G-12 ditutup, pengguna dengan bundel itu tidak melihat tab Lampiran sama sekali, jadi keputusan memberi izin baca lampiran ikut diambil saat K-2 diterapkan |
| G-04 | Terbuka | Tidak berubah |
| G-06 | Ditutup, satu sisa kecil | Tidak berubah: baris `kontrak-pelaksanaan` di `02-module-map.md` bagian 1 masih menulis "roadmap revisi 1 (11 BE, 8 FE)" |
| G-07 | Terbuka | UAT 0 / 15 |
| G-08 | Terbuka | 0 kontrak aktif di dev (51 baris, seluruhnya data uji yang sudah di-soft-delete). `NFR-KP-005` belum dapat diukur |
| G-09 | F-1 ditutup; F-2 terbuka | Tidak berubah (`BE-PBJ-018` ⛔ [PP]) |
| G-10 | Ditutup, sisa dokumen | Kode `FE-PBJ-KP-011` dan laporannya sudah di-commit (`5bff611cb`, `48350d2bd`). Belum di-commit: 3 berkas status hasil penyegaran sore ini dan laporan ini |
| G-11 | Terbuka (tidak memblokir) | Tidak berubah |
| **G-12** | **Ditutup** | Bagian 10.3. Sisa di luar kode: teks baris Lampiran Detail Kontrak di `03-frontend-architecture.md` bagian 4 belum menyebut aturan menyembunyikan tab (delta dokumentasi, `requirement-traceability.md` bagian 6); pemberian izin baca lampiran ke bundel lain = G-03 |
| G-13 | Terbuka (tidak memblokir) | Tidak berubah; sebaiknya diuji bersama UAT (K-5) |

Gap baru: tidak ada. Satu catatan format kecil: baris tabel task `FE-PBJ-KP-011` di roadmap frontend menulis "✅ 14 Desember
2026 — …", sedangkan baris lain menulis "✅ SELESAI (…)". Tandanya sama; tidak dihitung sebagai gap.

### 10.6 Pemeriksaan tingkat modul

| Pemeriksaan | Hasil |
| --- | --- |
| Kemampuan yatim | 0. Tidak ada perubahan keputusan, desain, atau peta modul sejak bagian 9.7 |
| Tabel bertuan ganda | 0. `FE-PBJ-KP-011` tidak menyentuh data |
| Sub-modul lain | Tidak diaudit ulang. `perencanaan-permintaan` sedang diubah pengguna di layar perencanaan (`6584500f6` dan 4 berkas belum di-commit); audit slice amandemennya ditunda sampai perubahan itu selesai. Ketiga sub-modul lain tetap `READY_WITH_CONDITIONS` menurut laporan terakhirnya |

### 10.7 Syarat dan verdict

Syarat tidak bertambah dan tidak berkurang. K-6 dan K-7 tetap selesai. K-1..K-5 dan K-8 tetap terbuka dengan pemilik dan
mitigasi seperti bagian 6. G-12 keluar dari daftar gap terbuka.

**Verdict sub-modul:** `READY_WITH_CONDITIONS` (tidak berubah).
**Verdict modul:** `READY_WITH_CONDITIONS`, diturunkan dari sub-modul terlemah. Kedua pemeriksaan tingkat modul lulus.

### 10.8 Langkah berikutnya

1. **Pengguna:** commit 3 berkas status dan laporan ini.
2. **Product Owner + admin `Wfl`:** isi matriks `PBJ-KTR*` dari SOP, lalu aktifkan (K-1).
3. **Admin Akses Role:** terapkan bundel `PBJ-DEC-139` (K-2), termasuk keputusan apakah Penyetuju, Keuangan, atau Unit
   Peminta diberi `ProcurementAttachment : Read`.
4. **Product Owner + admin Pengaturan Pengadaan:** ganti aturan contoh dengan aturan SOP (K-3).
5. **Product Owner:** tunjuk pemilik keamanan (K-4), lalu jadwalkan `UAT-KP-01`..`15` beserta jalur G-13 (K-5).
6. **`manage-module-blueprint`** (bersama pembaruan peta modul berikutnya): rapikan baris `kontrak-pelaksanaan` di
   `02-module-map.md` (sisa G-06).
7. **`design-business-module` di `perencanaan-permintaan`:** amandemen `PBJ-PP-API`/`VAL` untuk F-2, lalu `BE-PBJ-018` (G-09).
8. **`verify-module-readiness` slice amandemen `perencanaan-permintaan`** sesudah pengguna selesai mengubah layar perencanaan.
9. Sesudah K-1..K-5 dan K-8: `verify-module-readiness` ulang untuk sign-off.

## 11. Catatan tinjauan keamanan pemilik — 18 Desember 2026

Bagian ini menambah, bukan menggantikan, bagian 1–10. Cakupannya syarat `K-4` dan gap `G-04` (pemilik keamanan beserta
tinjauan penutupan nilai dan pemisahan peran).

### 11.1 Lingkup dan masukan

| Field | Nilai |
| --- | --- |
| Keputusan | `PBJ-DEC-156` (18 Desember 2026): Pengguna sesi (Product Owner Pengadaan) menjadi `owners.security` sub-modul ini. Lembar keputusan `testing/security-review.md` bagian 4 diisi pemilik pada sesi yang sama: butir `C-1`..`C-5` semuanya **Cukup** bersyarat. Keduanya belum di-commit |
| Kontrak | Tidak berubah sejak bagian 10: set kontrak 1.2. Syarat peran pada `C-1`, `C-2`, dan `C-5` mengikuti `contracts/permission-audit-matrix.md` bagian peta peran |
| Source | Backend HEAD `3188cf3b` (`sukmagp`); kode sama dengan `e85f16b4`. Sejak bagian 10 (`48350d2bd`), folder `Contract` hanya berubah di `c6ae135f` (kode `BE-PBJ-019`): 124 baris tambahan, 0 baris dihapus, di `ProcurementContractAccessProvider.cs`, berupa alasan penolakan ubah lampiran (403/409). `GetAccessAsync` dan `GetVisibleCategoriesAsync` tidak berubah, dan uji `BE-PBJ-019` 26/26 mencakup ketujuh jenis dokumen kontrak. Folder `Common` berubah oleh `BE-PBJ-018` (alasan 403/409), `BE-PBJ-020` (aturan isian sub-modul perencanaan), dan `072982db` (seeder `Wfl` mengenali kode lama ber-garis bawah; nilai `AllowSelfApproval` tidak disentuh). Frontend `8d8229940` (`sukmagpV2`), bersih |
| Lingkungan | `QuilvianNewDevSukma`, query `SELECT` saja dalam sesi baca-saja |
| Cara | Read-only. Setiap butir dicocokkan dengan baris kode di `e85f16b4`, laporan task, dan `SELECT` hari ini. Agent tidak menjalankan build, dev server, migration, uji API, maupun uji layar |
| Verdict sub-modul | Tetap **`READY_WITH_CONDITIONS`**. `K-4` dan `G-04` ditutup |
| Verdict modul | **`READY_WITH_CONDITIONS`**, diturunkan dari sub-modul terlemah |

**Ringkasnya:** pemilik keamanan menerima penutupan nilai kontrak dan pemisahan peran untuk rilis pertama. Penutup
lampiran bernilai di sub-modul ini lebih kuat daripada di Pemilihan Penyedia, karena daftar kategorinya tertulis di kode,
bukan di data master. Pemisahan pengaju dari penyetuju bergantung pada matriks `Wfl` yang belum diisi (`K-1`).

**Contoh:** pemeriksa IGD tanpa `ReadPrice` membuka arsip SPK. Ia hanya melihat lampiran `LAINNYA`. SPK bertanda tangan
(`KONTRAK`) dan jaminan (`JAMINAN`) tidak terdaftar, dan unduhannya menjawab 404 (`BE-PBJ-KP-005` `K5-02`).

### 11.2 Rantai bukti per butir

| Butir | Keputusan pemilik | Penegakan di `e85f16b4` (relatif `Areas/Corporate/ProcurementManagement/`) | Bukti uji | Masih berlaku? |
| --- | --- | --- | --- | --- |
| `C-1` Nilai kontrak tertutup | Cukup; `ReadPrice` hanya Tim Pengadaan, penyetuju, Keuangan | `Contract/Services/ProcurementContractService.cs` baris 241 dan 966; `ProcurementContractMonitoringService.cs` baris 226 dan 386; `ProcurementContractAddendumService.cs` baris 818, 1171, 1427 | `AT-KP-50` (`BE-PBJ-KP-004`, `BE-PBJ-KP-010`, `FE-PBJ-KP-003`, `FE-PBJ-KP-009`) | Ya |
| `C-2` Lampiran bernilai tertutup | Cukup; penyusun kontrak (Tim Pengadaan) memegang `ReadPrice` | `Contract/Services/ProcurementContractAccessProvider.cs` baris 19–35 dan 518 | `K5-02`, `K5-03` (`BE-PBJ-KP-005`) | Ya |
| `C-3` Pemeriksa ≠ pencatat kontrak | Cukup; pemisahan dengan pencatat saja (`PBJ-DEC-122`) diterima | `Contract/Services/ProcurementInspectionService.cs` baris 413–414 (`RecordedByUserId`) | `AT-KP-20` (`BE-PBJ-KP-008`, `FE-PBJ-KP-005`) | Ya |
| `C-4` Pengaju ≠ penyetuju | Cukup; uji matriks penyetuju = pengaju tidak diminta | `Wfl` `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-KTR-PUTUS`, `PBJ-KTR-SELESAI` 5/5 langkah `AllowSelfApproval = false` (`SELECT` hari ini); `Common/Services/ProcurementWorkflowLifecycleHandler.cs` baris 39; `Contract/Services/ProcurementContractApprovalService.cs` baris 32 | `AT-KP-08` (`BE-PBJ-KP-006`, `FE-PBJ-KP-003`, `FE-PBJ-KP-007`) | Ya |
| `C-5` Cakupan unit kontrak | Cukup; `ReadAllUnits` hanya Tim Pengadaan, penyetuju, Keuangan | `ProcurementContractService.cs` baris 263 dan 364; `ProcurementContractAccessProvider.cs` baris 335–341; `Common/Services/ProcurementDataScopeService.cs` baris 47 | `AT-KP-20` bagian akses (`BE-PBJ-KP-008`) | Ya |

Catatan tambahan yang tidak ditinjau pemilik dan tidak memblokir: daftar paket siap kontrak
(`GetOrderablePackagesAsync`, `ProcurementContractService.cs` baris 260) tidak memuat field harga, tetapi menampilkan jenis
kontrak hasil aturan nilai. Pengguna tanpa `ReadPrice` dapat menebak rentang nilai paket dari jenis kontraknya, yaitu
"SPK" atau "Kontrak". Rentang itu berasal dari aturan SOP yang memang diketahui petugas Pengadaan, jadi dicatat saja.

### 11.3 Risiko sisa yang diterima pemilik

| Risiko | Keadaan | Kapan ditinjau ulang |
| --- | --- | --- |
| Penyusun kontrak tanpa `ReadPrice` tidak bisa melihat ulang SPK unggahannya | Diatasi dengan memberi `ReadPrice` kepada penyusun kontrak (Tim Pengadaan), sesuai matriks | Bila peran penyusun kontrak diperluas ke unit |
| Penyusun addendum yang bukan pencatat kontrak tetap boleh memeriksa | Sesuai bunyi `PBJ-DEC-122` | Bila ada temuan audit internal tentang konflik kepentingan |
| Matriks `Wfl` yang penyetujunya sama dengan pengaju | Pengajuan kemungkinan tidak punya penyetuju sah dan menggantung; belum diuji | Saat matriks produksi diisi (`K-1`) |

### 11.4 Keadaan syarat dan gap (`SELECT` 18 Desember 2026)

| No | Status | Bukti |
| --- | --- | --- |
| K-4 / G-04 | **Ditutup** | `PBJ-DEC-156` dan keputusan pemilik `C-1`..`C-5` (11.2) |
| K-1 / G-01 | Terbuka | 13 definisi `PBJ-*` tidak aktif; 0 matriks aktif. Syarat `C-4` dipenuhi saat matriks diisi |
| K-2 / G-03 | Terbuka | 30 controller `Procurement*` terdaftar, 0 kebijakan akses aktif. Saat diterapkan, `ReadPrice` dan `ReadAllUnits` mengikuti matriks (syarat `C-1`, `C-2`, `C-5`) |
| K-3 / G-02 | Terbuka | Tidak diperiksa ulang pada audit ini |
| K-5 / G-07 | Terbuka | UAT 0/15 |
| K-8 | Terbuka | Tidak berubah sejak bagian 10 |
| K-E1 | Baru (bersama) | Konfigurasi `Procurement:Attachment:*` produksi dijaga admin server. Lihat laporan `perencanaan-permintaan` bagian 14.5 |

**Skor:** dimensi bagian 9.3 dan 10.4 tidak berubah. Bagian itu tidak memotong skor untuk pemilik keamanan, jadi
penutupan `K-4` mengurangi daftar syarat tanpa menaikkan dimensi mana pun.

**Pemeriksaan tingkat modul:** 0 kemampuan yatim, 0 tabel bertuan ganda. Keempat sub-modul `READY_WITH_CONDITIONS`.

### 11.5 Langkah berikutnya

1. **Product Owner + admin `Wfl`:** isi matriks `PBJ-KTR*` dari SOP dengan penyetuju yang berbeda dari pengaju, lalu aktifkan (K-1).
2. **Admin Akses Role:** terapkan bundel `PBJ-DEC-139` sesuai matriks, termasuk `ReadPrice` untuk penyusun kontrak (K-2).
3. **Product Owner + admin Pengaturan Pengadaan:** ganti aturan contoh dengan aturan SOP (K-3).
4. **Product Owner:** jadwalkan `UAT-KP-01`..`15` beserta jalur G-13 (K-5).
5. **Pengguna:** commit dokumen `PBJ-DEC-156`, `security-review.md`, dan bagian ini.
6. **`manage-module-blueprint`:** catat bahwa tinjauan pemilik selesai di manifest sub-modul dan `MODULE-STATUS.md`.
