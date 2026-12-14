# Kontrak & Pelaksanaan — Laporan Kesiapan

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, bentuk `COMPOSITE`; sub-modul `kontrak-pelaksanaan` (`PBJ-KP`), status desain `approved` (`PBJ-DEC-140`, 3 Desember 2026); registry submodule `ProcurementManagement / Contract` (`Prc`) `ACTIVE` (`PBJ-DEC-141`) |
| Keputusan yang berlaku | `PBJ-DEC-109`..`141` untuk sub-modul ini, ditambah `PBJ-DEC-142` dan `143` (jendela unggah lampiran kontrak, pemeriksaan, dan NCR) serta `PBJ-DEC-144` (temuan lampiran `Common`, dikerjakan di `perencanaan-permintaan`), ketiganya `approved` 4 Desember 2026 |
| Kontrak yang berlaku | Set 1.0, seluruhnya `approved` (`PBJ-DEC-140`): `PBJ-KP-API` 1.0, `-STATE` 1.0, `-VAL` 1.0 (`PBJ-VAL-160`..`179`), `-INT` 1.0 bersama amandemen `PBJ-PS-INT` 1.2, `-PERM` 1.0, `-TEST` 1.0 (39 skenario `AT-KP-01`..`64`), `-MVP` 1.0 |
| Masukan desain | Hash 16 dari 17 masukan dan artefak cocok dengan manifest. Yang bergeser hanya `00-interview-decisions.md` (`3d1972b73e4cfbc3` → `680608bff1ae0ffd`) karena keputusan baru `PBJ-DEC-142`..`147`. Dari keenamnya, `142`..`144` menyentuh sub-modul ini dan sudah dicakup laporan task; `145`..`147` milik `perencanaan-permintaan`. Desain inti tidak basi |
| Source yang diaudit | Backend `774e9ec8` (branch `sukmagp`) + 4 berkas dokumen belum di-commit (laporan `FE-PBJ-KP-007`/`008`, `frontend-roadmap.md`, `requirement-traceability.md`). Frontend `785a92340` (branch `sukmagpV2`) + 13 berkas diubah dan 13 entri baru belum di-commit (seluruhnya `FE-PBJ-KP-007`/`008`). Manifest masih mencatat `b6e8a7af`/`9e5b174e2` |
| Lingkungan uji | `QuilvianNewDevSukma`. Audit hanya menjalankan query `SELECT`. Data uji seluruh task sudah dibersihkan dengan soft-delete, dan matriks `Wfl` uji sudah dinonaktifkan |
| Tanggal audit | 11 Desember 2026 |
| Skill | `verify-module-readiness` (read-only terhadap source) |
| Verdict sub-modul | **`READY_WITH_CONDITIONS`** |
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
