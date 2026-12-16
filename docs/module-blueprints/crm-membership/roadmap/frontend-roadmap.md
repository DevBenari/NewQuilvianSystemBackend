# Frontend Roadmap — CRM Membership

| Field | Nilai |
|---|---|
| Roadmap ID | `CRM-RM-FE-001` |
| Revision | `1` |
| Status | `approved` (Yoga Aji Pratama, 2026-10-13) |
| Blueprint | `crm-membership` r1, `approved` (`CRM-DEC-030`) |
| Cakupan | Terbatas `MVP-1` s.d. `MVP-2` (`EPIC CRM-05` s.d. `CRM-07`) |
| SHA baseline | FE `f1e5e273a`, BE `1aecf642` |
| Kontrak masukan | API `v2` `approved`. Kerja paralel dengan backend diizinkan karena kontrak sudah approved dan ber-hash |
| Masukan desain | `03-frontend-architecture.md` r1 |
| Owner | Yoga Aji Pratama |
| Revisi 1b | **`approved` (Yoga Aji Pratama, 2026-12-03)**: `FE-CRM-010` s.d. `014`, lihat bagian "Revisi 1b" di akhir. Bagian revision 1 tetap `approved` |
| Revisi 2 | **`approved` (Yoga Aji Pratama, 2026-12-16)**: `MVP-5` s.d. `MVP-8` (`FE-CRM-100` s.d. `161`), lihat bagian "Revisi 2" di akhir. Blueprint revisi 2 `approved` (`CRM-DEC-080`) |

> **Batas dokumen.**
> 1. Bukan izin menulis kode. Setiap task dikerjakan lewat `build-module-frontend` dengan approval task eksplisit.
> 2. Tata letak, route, posisi menu, warna label, dan bentuk dialog adalah `DEV_DISCRETION` (`CRM-FE-003`, `CRM-FE-006`), mengikuti konvensi project.
> 3. Uji unit: `node --import ./tests/helpers/register.mjs --test tests/unit/`. E2E lewat server standalone yang menunjuk backend lokal.

## Grafik Dependency

```text
FE-CRM-001 ✅ ─┬─> FE-CRM-003 ✅ (butuh BE-CRM-011, BE-CRM-014)
            ├─> FE-CRM-004 ✅ (butuh BE-CRM-023)
            └─> FE-CRM-005 ✅ (butuh BE-CRM-012, BE-CRM-013)
FE-CRM-002 (mandiri)
FE-CRM-006 (butuh BE-CRM-003)
FE-CRM-007 ✅ (butuh BE-CRM-015)
FE-CRM-001 dirilis bersama BE-CRM-015
```

| Gelombang | Task |
|---|---|
| `MVP-1` | `FE-CRM-001`, `FE-CRM-002`, `FE-CRM-006` |
| `MVP-2` | `FE-CRM-003`, `FE-CRM-004`, `FE-CRM-005`, `FE-CRM-007` |

## Rincian Task

### `FE-CRM-001` ✅ — Lapisan data ke rute `/admin`

Lapisan data selesai 2026-10-13 (7 uji unit, lint, build lulus). `AT-24`/`UAT-14` lulus 2026-10-14 dengan akun petugas CRM sungguhan (Pendaftaran / Customer Service, diberi izin CRM di Role Access) terhadap backend lokal; 404 rute tingkat lama di formulir pendaftaran ditemukan dan diperbaiki. Tetap dirilis bersama `BE-CRM-015`. Laporan: [`task/report/frontend/FE-CRM-001.md`](../task/report/frontend/FE-CRM-001.md).

| Field | Isi |
|---|---|
| Outcome | `master-data-patient-membership-slice.jsx` memakai rute `/admin` untuk daftar, detail, ringkasan, dan pilihan. Thunk baru untuk daftar baru, perpanjangan, upgrade, batal, verifikasi, catatan, riwayat, dan lookup. Percobaan rute tingkat `/v1/health-services/master-data/membership-tiers` yang selalu gagal dihapus |
| Requirement/decision | `FR-CRM-063`; `CRM-DEC-018`; `CRM-FE-005` |
| Kontrak | API `v2` |
| Reuse | Slice yang ada, `InstanceAxios` |
| Cakupan | Slice + konstanta endpoint |
| Dependency | Kontrak API `v2`. **Rilis bersama `BE-CRM-015`** |
| Acceptance criteria | Petugas CRM tanpa role Administrator dapat memuat daftar (`AT-24`). Tidak ada lagi permintaan gagal ke rute tingkat lama |
| Verifikasi | Uji unit thunk + pemeriksaan tab Network di E2E |
| Risiko/pemilik | Rilis tidak bersamaan dengan backend membuat halaman putus. Pemilik: Yoga |
| DoD | Kriteria terbukti |

### `FE-CRM-002` ✅ — Menu CRM

Menu selesai 2026-10-13 (3 uji unit, lint, build lulus). E2E dua peran lulus dengan izin disuapkan; akun petugas CRM sungguhan belum ada. Laporan: [`task/report/frontend/FE-CRM-002.md`](../task/report/frontend/FE-CRM-002.md).

| Field | Isi |
|---|---|
| Outcome | Bagian **CRM** berisi **Daftar Membership**, tampil bagi pemegang `PatientMembership : Read`. Pendaftaran dibuka dari tombol **+ Pendaftaran Membership** di daftar, tanpa menu sendiri (diubah 2026-10-16 oleh `CRM-DEC-033`; semula dua menu) |
| Requirement/decision | `FR-CRM-060`; `CRM-FE-001`, `CRM-FE-002`, `CRM-DEC-033` |
| Kontrak | Izin `v1` |
| Reuse | `src/utils/menu-sidebar/menu-items.jsx` |
| Cakupan | Entri menu + gating izin. Posisi menu `DEV_DISCRETION` |
| Dependency | — |
| Acceptance criteria | Pengguna tanpa izin tidak melihat menu. Pengguna CRM melihat satu menu, Daftar Membership, dan rute `/create` tetap menyorot menu itu. Pemegang `Create` tanpa `Read` tidak melihat grup CRM (akibat yang diterima `CRM-DEC-033`) |
| Verifikasi | E2E dua akun |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `FE-CRM-003` ✅ — Pendaftaran Membership

Layar selesai 2026-10-13 (11 uji unit, 6 skenario E2E dengan API tiruan termasuk `UAT-03`/`UAT-04`, lint, build lulus). `UAT-03`/`UAT-04` lulus terhadap backend lokal 2026-10-14 (superadmin; rincian di laporan `FE-CRM-005` §6.1). Petugas CRM juga butuh `MembershipTier : Read` untuk pilihan tingkat. Laporan: [`task/report/frontend/FE-CRM-003.md`](../task/report/frontend/FE-CRM-003.md).

| Field | Isi |
|---|---|
| Outcome | Alur: cari pasien (≥ 3 karakter) → daftar semua hasil beserta status member → pilih satu → pilih tingkat (empat tingkat, tampil iuran) → catatan → simpan. Isian status, tanggal, nomor, poin, dan belanja dihapus |
| Requirement/decision | `FR-CRM-061`; `CRM-DEC-003`, `010`, `022`, `023`; `CRM-FE-004` |
| Kontrak | API `v2` (`/admin/patient-lookup`, `POST /admin`) |
| Reuse | Halaman `create` dan form view yang ada |
| Cakupan | Halaman create + komponen lookup. NIK/No. Telp tersamar |
| Dependency | `FE-CRM-001`, `BE-CRM-011`, `BE-CRM-014` |
| Acceptance criteria | `UAT-03`, `UAT-04` lulus lewat UI. Tombol simpan terkunci selama permintaan berjalan. Pesan 409 tampil apa adanya |
| Verifikasi | E2E |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `FE-CRM-004` ✅ — Daftar Membership

Layar selesai 2026-10-13 di halaman yang sebelumnya placeholder (9 uji unit, 4 skenario E2E dengan API tiruan termasuk `UAT-01`, lint, build lulus). Label status Indonesia kini ditentukan frontend dari angka status, karena backend mengirim nama Inggris; ini juga memperbaiki panel hasil `FE-CRM-003`. `UAT-01` lulus terhadap backend lokal 2026-10-14 atas data lama yang disemai (laporan `FE-CRM-005` §6.1). Laporan: [`task/report/frontend/FE-CRM-004.md`](../task/report/frontend/FE-CRM-004.md).

| Field | Isi |
|---|---|
| Outcome | Daftar menampilkan nomor member, pasien, tingkat, status (label Indonesia), tanggal akhir, dan batas bayar. Filter status, termasuk Perlu Verifikasi dan "berakhir 30 hari lagi" |
| Requirement/decision | `CRM-FE-005`; `04-prd-to-mvp.md` §8 (pengganti pengingat WA) |
| Kontrak | API `v2` (`GET /admin`, `/admin/summary`) |
| Reuse | Halaman daftar yang ada |
| Cakupan | Kolom, filter, label status. Kolom dan urutan `DEV_DISCRETION` |
| Dependency | `FE-CRM-001`, `BE-CRM-023` |
| Acceptance criteria | Filter Perlu Verifikasi menampilkan data lama hasil migration (`UAT-01`) |
| Verifikasi | E2E |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `FE-CRM-005` ✅ — Detail dan aksi

Layar selesai 2026-10-14 (12 uji unit, 11 skenario E2E dengan API tiruan termasuk `UAT-05`, `UAT-08`, `UAT-09`, `UAT-15`, juga lulus di lebar 390 px; lint, build lulus). Halaman `[slug]/update` dialihkan ke detail; editor lama dan thunk `PUT`/`DELETE`/`PATCH status` dihapus. `UAT-05`, `UAT-08`, `UAT-09`, `UAT-15` lulus terhadap backend lokal 2026-10-14 dengan superadmin dan data lama yang disemai; temuan UAT (notifikasi tanpa warna) diperbaiki. Tombol per izin juga terbukti dengan akun petugas CRM non-administrator (`AT-24`). Laporan: [`task/report/frontend/FE-CRM-005.md`](../task/report/frontend/FE-CRM-005.md).

| Field | Isi |
|---|---|
| Outcome | Detail menampilkan riwayat status dan tombol sesuai status dan izin: Perpanjang (dalam jendela), Upgrade, Batalkan (kategori + alasan), Verifikasi (akui dengan periode / tolak dengan alasan), Ubah catatan. Halaman `[slug]/update` dihapus atau dialihkan ke detail |
| Requirement/decision | `FR-CRM-062`; `CRM-DEC-013`, `021`, `022`, `024`, `029`; `CRM-FE-006` |
| Kontrak | API `v2`, validasi `v1` |
| Reuse | Halaman detail yang ada |
| Cakupan | Detail + dialog aksi. Bentuk dialog `DEV_DISCRETION` |
| Dependency | `FE-CRM-001`, `BE-CRM-012`, `BE-CRM-013` |
| Acceptance criteria | `UAT-05`, `UAT-08`, `UAT-09`, `UAT-15` lulus lewat UI. Setelah aksi berhasil, detail dimuat ulang |
| Verifikasi | E2E |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `FE-CRM-006` ✅ — Iuran di form tingkat

Isian Nominal Iuran selesai 2026-10-13 (6 uji unit, lint, build lulus). Isian berupa teks Rupiah (titik = ribuan, koma = sen). E2E simpan, detail, dan buka ulang lulus dengan API tiruan. Laporan: [`task/report/frontend/FE-CRM-006.md`](../task/report/frontend/FE-CRM-006.md).

| Field | Isi |
|---|---|
| Outcome | Form tingkat (Administrator) memuat isian Nominal Iuran per periode |
| Requirement/decision | `CRM-DEC-004`; `CRM-OQ-001` |
| Kontrak | API `v2` bagian Membership Tier |
| Reuse | `membership-tier-grouped-form.config.jsx`, form view tingkat |
| Cakupan | Satu isian angka (pakai pola desimal yang aman, bukan `type: "number"` yang membuang desimal) |
| Dependency | `BE-CRM-003` |
| Acceptance criteria | Nilai 2.400.000 tersimpan dan tampil kembali tanpa terpotong |
| Verifikasi | E2E |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `FE-CRM-007` ✅ — Formulir pasien berhenti mengirim status member

Selesai 2026-10-14 (5 uji unit, 4 skenario E2E dengan API tiruan termasuk `UAT-11` dan simpan pasien baru IGD; lint, build lulus). Isian member dihapus dari formulir master pasien dan formulir pasien baru (dipakai bersama IGD, Rawat Jalan, Rawat Inap); payload tidak lagi membawa `isMember`/tier/membership aktif. Penangan lepas-centang kartu tambahan yang rusak sejak merge `3f8cb2fac` dipulihkan. `UAT-11` lulus terhadap backend lokal 2026-10-14 (master pasien dan pasien baru IGD tersimpan `IsMember=false`). Laporan: [`task/report/frontend/FE-CRM-007.md`](../task/report/frontend/FE-CRM-007.md).

| Field | Isi |
|---|---|
| Outcome | Centang "Member" dan pilihan tingkat di formulir pasien (master pasien dan pasien baru IGD) dihapus atau dijadikan tampilan saja. Status member dibaca dari proyeksi |
| Requirement/decision | `FR-CRM-041`; `CRM-CAP-004` |
| Kontrak | API `v2` (`PatientController` mengabaikan `IsMember`) |
| Reuse | `patient-constants.jsx`, `emergency-registration.constants.js`, `new-patient-form.jsx`, `emergency-registration.utils.js:923-926` |
| Cakupan | Formulir pasien dan pasien baru IGD |
| Dependency | `BE-CRM-015` |
| Acceptance criteria | `UAT-11` lulus. Pendaftaran pasien baru IGD tetap berhasil |
| Verifikasi | E2E + uji unit util |
| Risiko/pemilik | Menyentuh layar IGD. Pemilik: Yoga, dengan pemberitahuan ke owner IGD |
| DoD | Kriteria terbukti |

---

# Revisi 1b — `MVP-3` dan `MVP-4` (2026-12-03, `approved`)

| Field | Nilai |
|---|---|
| Status | **`approved` (Yoga Aji Pratama, 2026-12-03)** |
| Cakupan | `EPIC CRM-10` (menu dan halaman Rekap Iuran Membership), `EPIC CRM-11` (dialog batal berdana), label pendukung `CRM-DEC-042` dan `CRM-DEC-051`. `EPIC CRM-13` tidak direncanakan |
| SHA baseline | FE `f1e568ec1` (branch `YogaV2`), BE `06e5707c`. Diperiksa ulang 2026-12-03, tidak berubah |
| Kontrak masukan | API `v3` `approved` (2026-12-03, `CRM-DEC-053`). Kerja paralel dengan backend diizinkan karena kontrak sudah approved dan ber-hash. Uji terhadap backend lokal menunggu task backend pasangannya |
| Masukan desain | `03-frontend-architecture.md` revisi 1b (1b.1–1b.7), `04-prd-to-mvp.md` revisi 1b |

> **Batas tambahan revisi 1b.**
> 1. Rute halaman rekap, tata letak, urutan kolom, filter tambahan, bentuk rincian, dan warna label adalah `DEV_DISCRETION` (`CRM-FE-007`). Saran desain: rute di luar `.../patient-memberships/`, karena penyorotan menu memakai awalan path.
> 2. Yang **tidak** boleh diubah pengembang: kolom wajib, dua status + tanda berupa teks, filter Jenis (bawaan Baru) dan dasar tanggal (bawaan Tanggal Daftar), tanpa nama kasir, tanpa NIK/No. Telp/alamat, keterangan "bukan laporan keuangan resmi" (`CRM-FE-006`, `S6-G-04`).
> 3. Uji unit: `node --import ./tests/helpers/register.mjs --test tests/unit/`. E2E lewat server standalone dengan `UAT_BASE_URL` memakai `localhost`.

## Grafik Dependency — Revisi 1b

```text
FE-CRM-010 ✅ ─┬─> FE-CRM-011 ✅
            └─> FE-CRM-012 ⚠ (uji nyata lulus termasuk Perlu Refund; Tidak Sesuai/Pembayaran Dibalik terhalang: Billing belum bisa membalik tender)
FE-CRM-013 ⚠ (batal berdana di layar lulus dengan data nyata; label Pembayaran Dibalik terhalang hal yang sama)
FE-CRM-014 ✅ (label selesai; kategori 5 hanya lahir dari pembalikan tender, belum dapat dibuat pada data nyata)
```

| Gelombang | Task |
|---|---|
| `MVP-3` | `FE-CRM-010`, `FE-CRM-011`, `FE-CRM-012`, `FE-CRM-013` |
| `MVP-4` | `FE-CRM-014` |

## Ringkasan Task — Revisi 1b

| Task ID | Outcome | Epic | Dependency | Status |
|---|---|---|---|---|
| `FE-CRM-010` ✅ | Lapisan data rekap: thunk metadata, rekap, rincian, unduh | CRM-10 | API `v3` | Selesai 2026-12-03 dengan tiruan API — [laporan](../task/report/frontend/FE-CRM-010.md) |
| `FE-CRM-011` ✅ | Menu Rekap Iuran Membership di grup CRM | CRM-10 | 010, 012; nyata: `BE-CRM-031`, `BE-CRM-035` | Selesai 2026-12-04: `UAT-19`, `UAT-20`, `AT-52`, `AT-53` lulus dengan akun asli terhadap backend lokal — [laporan](../task/report/frontend/FE-CRM-011.md) |
| `FE-CRM-012` ⚠ | Halaman Rekap: filter, kolom, tanda, total, rincian, unduh | CRM-10 | 010; nyata: `BE-CRM-031`, `BE-CRM-032` | Layar selesai 2026-12-03 dengan API tiruan; 2026-12-04 filter, total, kolom, tautan per izin, rincian, unduh, dan tanda "Batal – Perlu Refund" (2 baris, Rp 300.000) lulus dengan akun asli terhadap backend lokal. Tersisa: "Tidak Sesuai" dan "Pembayaran Dibalik" pada data nyata **terhalang**, Billing belum punya jalur pembalikan tender (temuan, tanpa kartu task) — [laporan](../task/report/frontend/FE-CRM-012.md) |
| `FE-CRM-013` ⚠ | Detail membership: peringatan batal berdana dan label "Pembayaran Dibalik" | CRM-11 | nyata: `BE-CRM-030`, `BE-CRM-033` | Layar selesai 2026-12-04 dengan API tiruan; 2026-12-04 peringatan dana, `UAT-24`, dan batal berdana `MBR-000006` lewat layar lulus dengan akun asli terhadap backend lokal. Tersisa: label "Pembayaran Dibalik" pada data nyata **terhalang**, Billing belum punya jalur pembalikan tender — [laporan](../task/report/frontend/FE-CRM-013.md) |
| `FE-CRM-014` ✅ | Label kategori batal "Induk dibalik" | CRM-12 | nyata: `BE-CRM-041` | Selesai 2026-12-04 (uji unit + E2E API tiruan) — [laporan](../task/report/frontend/FE-CRM-014.md) |

## Rincian Task — Revisi 1b

### `FE-CRM-010` ✅ — Lapisan data rekap

Selesai 2026-12-03 (9 uji unit termasuk kontrol negatif, lint, build lulus). Metadata, rekap, dan rincian lewat slice baru `masterDataPatientMembershipFeeRecap`. Unduhan lewat service karena isinya `Blob` yang tidak boleh disimpan di Redux. Endpoint backend belum ada, jadi bukti memakai tiruan `InstanceAxios`. Uji terhadap backend lokal menyusul di `FE-CRM-012`. Laporan: [`task/report/frontend/FE-CRM-010.md`](../task/report/frontend/FE-CRM-010.md).

| Field | Isi |
|---|---|
| Outcome | Thunk dan konstanta endpoint untuk `GET /admin/fee-recap/filters/metadata`, `GET /admin/fee-recap`, `GET /admin/fee-recap/{membershipId}/payments`, dan `GET /admin/fee-recap/export` (`responseType: blob`). Tanggal dikirim `yyyy-MM-dd` tanpa jam. Nama berkas unduhan memakai nama cadangan berformat server `rekap-iuran-membership_<daftar|lunas>_<yyyyMMdd>-<yyyyMMdd>.xlsx`, karena `Content-Disposition` tidak terbaca lintas origin. Rekap tidak disimpan sebagai cache lintas kunjungan halaman |
| Requirement/decision | `FR-CRM-101`, `FR-CRM-106`, `FR-CRM-108`; `CRM-FE-006`; `03-frontend-architecture.md` 1b.3 |
| Kontrak | API `v3` |
| Reuse | `InstanceAxios`, pola slice membership yang ada, pola unduh blob di layar Finance |
| Cakupan | Slice/thunk + konstanta endpoint + util nama berkas |
| Dependency | Kontrak API `v3` |
| Acceptance criteria | (1) Parameter filter terkirim apa adanya, tanggal tanpa jam. (2) Nama berkas cadangan sesuai format untuk kedua dasar tanggal. (3) Gagal 400 unduhan meneruskan pesan backend |
| Verifikasi | Uji unit thunk dan util nama berkas |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti dan laporan task tertulis |

### `FE-CRM-011` ✅ — Menu Rekap

Menu selesai 2026-12-03, dikerjakan sesudah `FE-CRM-012` karena uji menu mewajibkan halaman yang ditunjuk sudah ada. Uji unit penyaringan (dengan kontrol negatif) dan 3 skenario E2E izin tiruan lulus: izin rekap saja = grup berisi satu menu, petugas CRM = Daftar lalu Rekap, hanya Rekap tersorot di halaman rekap. Regex uji `FE-CRM-002` yang usang ikut diperbaiki (baseline uji unit 159 → 158). Belum selesai penuh: `UAT-19`/`UAT-20` dengan dua akun asli menunggu `BE-CRM-031` dan `BE-CRM-035`. Laporan: [`task/report/frontend/FE-CRM-011.md`](../task/report/frontend/FE-CRM-011.md).

| Field | Isi |
|---|---|
| Outcome | Grup **CRM** mendapat anak kedua **Rekap Iuran Membership** sesudah Daftar Membership, tampil bagi pemegang `{ resource: "PatientMembership", action: "ReadFeeRecap" }`. Pemegang izin rekap saja melihat grup CRM berisi satu menu |
| Requirement/decision | `FR-CRM-109`; `CRM-FE-001`, `CRM-DEC-043`, `CRM-DEC-041` |
| Kontrak | Izin `v2` |
| Reuse | `src/utils/menu-sidebar/menu-items.jsx` grup `healthServicesCrm`, `filterMenuItemsByPermission` |
| Cakupan | Entri menu + gating izin. Penyorotan menu tidak boleh menyorot Daftar Membership saat di halaman rekap |
| Dependency | `FE-CRM-010` (rute halaman). Uji nyata: `BE-CRM-031`, `BE-CRM-035` |
| Acceptance criteria | `AT-52` (menu tidak tampil tanpa izin), `AT-53` (izin rekap saja: grup berisi satu menu), `UAT-19`, `UAT-20` (alamat Daftar Membership ditolak bagi izin rekap saja) |
| Verifikasi | Uji unit penyaringan menu; E2E dua akun asli dari `BE-CRM-035` |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti dengan akun asli, laporan task tertulis |

### `FE-CRM-012` ⚠ — Halaman Rekap Iuran Membership

Layar selesai 2026-12-03: 10 uji unit pemformat (dengan kontrol negatif), lint, build, dan 11 skenario E2E dengan API tiruan lulus (`UAT-16`, `17`, `18`, `21`, `22` sisi layar; privasi; tautan detail sesuai izin; 390 px). Rute `/health-services/patient-management/membership-fee-recap`. 2026-12-04 E2E terhadap backend lokal dengan akun asli lulus, termasuk tanda Perlu Refund pada data asli; "Tidak Sesuai" dan "Pembayaran Dibalik" pada data asli terhalang (Billing belum bisa membalik tender). Delta kontrak: nama ruas metadata Tingkat belum dirinci API `v3` (dibaca dari `membershipTierOptions`). Laporan: [`task/report/frontend/FE-CRM-012.md`](../task/report/frontend/FE-CRM-012.md).

| Field | Isi |
|---|---|
| Outcome | Halaman rekap: filter wajib (Jenis bawaan Baru, dasar tanggal bawaan Tanggal Daftar, rentang bawaan bulan berjalan WIB), filter tambahan dari metadata, kolom wajib (No. Membership, No. Tagihan, Pasien nama + No. RM, Tingkat, Jenis, Tanggal Daftar, Nominal, Sudah Dibayar, Sisa, Batas Bayar, Tanggal Lunas, Status Bayar, Status Membership, Tanda), tanda sebagai label teks dengan keterangan, ringkasan total dari `totals`, rincian pembayaran yang dimuat saat baris dibuka, tombol Unduh yang terkunci selama unduhan berjalan dengan kalimat "Rekap operasional CRM, bukan laporan keuangan resmi". Nomor membership bertautan ke detail hanya bagi pemegang `PatientMembership : Read` |
| Requirement/decision | `FR-CRM-101` s.d. `FR-CRM-106`, `FR-CRM-108`; `CRM-DEC-036` s.d. `040`, `042`, `044`, `046`, `048`; `CRM-FE-006`, `CRM-FE-007` (`DEV_DISCRETION`); `NFR-008` |
| Kontrak | API `v3` |
| Reuse | Komponen tabel, filter, dan `FilterSelect` project; pola rincian di halaman tagihan kasir (sebagai rujukan bentuk saja) |
| Cakupan | Halaman baru + komponen rincian. Keadaan memuat, kosong (dengan kalimat tambahan untuk dasar Tanggal Lunas), gagal + Coba Lagi, 403, rincian gagal tanpa menggagalkan tabel. Tidak memanggil endpoint master tingkat |
| Dependency | `FE-CRM-010`. Uji nyata: `BE-CRM-031`, `BE-CRM-032`, data uji dari `03-frontend-architecture.md` 1b.7 |
| Acceptance criteria | `UAT-16`, `UAT-17`, `UAT-18`, `UAT-21`, `UAT-22` lulus lewat UI. Tidak ada NIK, No. Telp, alamat, atau nama kasir di layar. Tanpa izin `Read`, nomor membership tampil sebagai teks |
| Verifikasi | Uji unit pemformat tanda dan total; E2E dengan API tiruan lalu terhadap backend lokal dengan akun asli; pemeriksaan lebar 390 px |
| Risiko/pemilik | Data uji tender dibalik butuh alur pembalikan kasir di devYoga (penulisan data butuh izin user per sesi). Pemilik: Yoga |
| DoD | Kriteria terbukti dan laporan task tertulis |

### `FE-CRM-013` ⚠ — Batal berdana dan label pembalikan di detail

Layar selesai 2026-12-04: 5 uji unit (dengan kontrol negatif dan uji mutasi), lint, dan 14 skenario E2E detail dengan API tiruan lulus (3 baru: `UAT-24`/`AT-49` sisi layar, kontrol negatif Belum Dibayar + 409, label). Peringatan dana menggantikan keterangan umum Menunggu Pembayaran bila tagihan Dibayar Sebagian. 2026-12-04 uji terhadap backend lokal dengan akun asli lulus: peringatan dana, penolakan tanpa alasan, dan batal berdana `MBR-000006` lewat layar. Label "Pembayaran Dibalik" pada data asli terhalang (Billing belum bisa membalik tender). Jangan dirilis mendahului `BE-CRM-033` (backend lama menjawab 409 setelah peringatan tampil). Temuan di luar cakupan, kini terlihat pada data asli: kotak status tagihan tetap "Dibayar Sebagian — Membership belum aktif sebelum iuran lunas" untuk membership Dibatalkan. Laporan: [`task/report/frontend/FE-CRM-013.md`](../task/report/frontend/FE-CRM-013.md).

| Field | Isi |
|---|---|
| Outcome | Dialog batal untuk Menunggu Pembayaran yang tagihannya Dibayar Sebagian menampilkan peringatan "Dana Rp 1.000.000 sudah diterima. Setelah dibatalkan, dana tercatat Perlu Refund dan dikembalikan lewat Kasir." (nominal dari `feeCharge` di detail). Bagian tagihan di detail menampilkan label "Pembayaran Dibalik" bila `feeCharge.hasReversal`. Pesan 200 dan 409 backend tampil apa adanya |
| Requirement/decision | `FR-CRM-111`, `FR-CRM-113`; `CRM-ASM-001`, `CRM-DEC-042`, `046` |
| Kontrak | API `v3` (perubahan `POST /admin/{id}/cancel`, `hasReversal` di ringkasan tagihan) |
| Reuse | `patient-membership-action-dialog.jsx`, `patient-membership-fee-charge-section.jsx` |
| Cakupan | Dua komponen yang ada |
| Dependency | Uji nyata: `BE-CRM-030`, `BE-CRM-033` |
| Acceptance criteria | `UAT-24` (batal tanpa alasan ditolak) dan `AT-49` lewat UI lulus. Peringatan hanya tampil untuk Dibayar Sebagian, tidak untuk Belum Dibayar |
| Verifikasi | Uji unit kondisi peringatan; E2E dengan API tiruan lalu terhadap backend lokal |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti dan laporan task tertulis |

### `FE-CRM-014` ✅ — Label kategori "Induk dibalik"

Selesai 2026-12-04: label `5` = "Induk dibalik" ditambahkan, pilihan kategori di dialog batal tidak berubah. Uji unit (dengan kontrol negatif nilai tak dikenal dan uji mutasi) serta E2E API tiruan lulus. `BE-CRM-041` selesai 2026-12-04 (`AT-70` terbukti di harness dengan Rekap sungguhan). Kategori 5 pada data nyata belum dapat dibuat, karena hanya lahir dari pembalikan tender yang belum punya jalur di Billing. Laporan: [`task/report/frontend/FE-CRM-014.md`](../task/report/frontend/FE-CRM-014.md).

| Field | Isi |
|---|---|
| Outcome | `MEMBERSHIP_CANCELLATION_CATEGORY_LABELS` memuat nilai `5` = "Induk dibalik". Tanpa ini, detail menampilkan nama Inggris dari backend |
| Requirement/decision | `FR-CRM-126`; `CRM-DEC-051` |
| Kontrak | State `v2` (kategori `SupersededByReversal`) |
| Reuse | `patient-membership-constants.jsx`, `patient-membership-detail-utils.jsx` |
| Cakupan | Satu konstanta label |
| Dependency | Uji nyata: `BE-CRM-041` |
| Acceptance criteria | Detail membership dengan kategori `5` menampilkan "Induk dibalik" |
| Verifikasi | Uji unit util label |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti dan laporan task tertulis |

---

# Revisi 2 — `MVP-5` s.d. `MVP-8`: Modul CRM di Perusahaan (2026-12-15, `approved` 2026-12-16)

| Field | Nilai |
|---|---|
| Status | **`approved` (Yoga Aji Pratama, 2026-12-16)**. Setiap task tetap disetujui satu per satu |
| Blueprint | `crm-membership` revisi 2, **`approved`** (2026-12-15, `CRM-DEC-080`) |
| Cakupan | `EPIC CRM-14` (menu) dan layar untuk `EPIC CRM-15` s.d. `CRM-22`, dalam empat gelombang |
| SHA baseline | FE `e822eaef3` (branch `YogaV2`), BE `120cceed`. Diperiksa ulang 2026-12-15, tidak berubah |
| Kontrak masukan | API `v4` `approved` (`CRM-DEC-080`), ber-hash. Kerja paralel dengan backend diizinkan memakai API tiruan. Uji terhadap backend lokal menunggu task backend pasangannya |
| Masukan desain | `03-frontend-architecture.md` R2.1–R2.8, `04-prd-to-mvp.md` R2 |

> **Batas tambahan revisi 2.**
> 1. URL halaman baru, tata letak, kolom, filter tambahan, bentuk formulir (halaman/modal/drawer), letak pengaturan, dan letak tombol Jangan dihubungi adalah `DEV_DISCRETION` (`CRM-FE-008`). Pola folder yang ada: `src/app/corporate/<modul>/`, `src/lib/services/corporate/<modul>/`, `src/lib/hooks/...`, `src/components/view/...`.
> 2. Yang **tidak** boleh diubah pengembang: letak dan urutan menu (`CRM-FE-007`), menu yang gelombangnya belum dirilis tidak tampil, tidak ada isi klinis, warna tingkat dari master, tanda Terlambat dari backend, tautan `wa.me` dari backend, kontak pasien baca-saja, mode tablet tanpa navigasi staf.
> 3. Enum dari backend berupa **angka**. API tiruan di E2E wajib mengirim angka.
> 4. Uji unit: `node --import ./tests/helpers/register.mjs --test tests/unit/`. E2E lewat server standalone dengan `UAT_BASE_URL` memakai `localhost`.
> 5. Perubahan repository frontend hanya dikerjakan bila prompter memintanya.

## Grafik Dependency — Revisi 2

```text
MVP-5: FE-CRM-100 (menu) ─┬─> FE-CRM-102 (pengaturan)          nyata: BE-CRM-103
                          ├─> FE-CRM-110 ─> FE-CRM-111 ─┬─> FE-CRM-112   nyata: BE-CRM-110..113
                          │                             └─> FE-CRM-113
                          ├─> FE-CRM-120, FE-CRM-121, FE-CRM-122, FE-CRM-123   nyata: BE-CRM-120..124
                          └─> FE-CRM-130 ─> FE-CRM-131 ◀─ 111, 121           nyata: BE-CRM-130..132
MVP-6: FE-CRM-140, FE-CRM-141 ─> FE-CRM-142                 nyata: BE-CRM-141..144
MVP-7: FE-CRM-150 ─> FE-CRM-151                             nyata: BE-CRM-150..153
MVP-8: FE-CRM-160, FE-CRM-161                               nyata: BE-CRM-160, 161
```

| Gelombang | Task |
|---|---|
| `MVP-5` | `FE-CRM-100`, `102`, `110` s.d. `113`, `120` s.d. `123`, `130`, `131` |
| `MVP-6` | `FE-CRM-140` s.d. `142` |
| `MVP-7` | `FE-CRM-150`, `151` |
| `MVP-8` | `FE-CRM-160`, `161` |

## Ringkasan Task — Revisi 2

| Task ID | Outcome | Epic | Dependency | Status |
|---|---|---|---|---|
| `FE-CRM-100` | Grup CRM pindah ke Perusahaan, 10 menu berurutan, menu per gelombang | CRM-14 | — | Belum mulai |
| `FE-CRM-102` | Pengaturan CRM: kategori, target tingkat, pengaturan | CRM-15, CRM-23 | 100; nyata: `BE-CRM-103` | Belum mulai |
| `FE-CRM-110` | Pengaduan: daftar dan formulir catat | CRM-15 | 100; nyata: `BE-CRM-110` | Belum mulai |
| `FE-CRM-111` | Pengaduan: detail dan aksi koordinasi, IKP, tutup, lanjutan | CRM-15 | 110; nyata: `BE-CRM-111`, `113` | Belum mulai |
| `FE-CRM-112` | Kotak masuk unit | CRM-15 | 111; nyata: `BE-CRM-112` | Belum mulai |
| `FE-CRM-113` | Daftar Diduga IKP, eskalasi, dan pengawasan | CRM-15 | 111; nyata: `BE-CRM-113` | Belum mulai |
| `FE-CRM-120` | Kuesioner berversi | CRM-16 | 100; nyata: `BE-CRM-120` | Belum mulai |
| `FE-CRM-121` | Hasil survei, daftar jawaban, rincian, undangan | CRM-16 | 100; nyata: `BE-CRM-124` | Belum mulai |
| `FE-CRM-122` | Mode tablet | CRM-16 | 100; nyata: `BE-CRM-123` | Belum mulai |
| `FE-CRM-123` | Halaman survei publik | CRM-16 | nyata: `BE-CRM-122` | Belum mulai |
| `FE-CRM-130` | Menu Pengingat: antrean, detail, aksi, manual, Periksa cara pulang | CRM-17 | 100; nyata: `BE-CRM-130`, `131` | Belum mulai |
| `FE-CRM-131` | Jangan dihubungi di detail pengingat, rincian jawaban, dan detail pengaduan | CRM-19 | 111, 121, 130; nyata: `BE-CRM-132` | Belum mulai |
| `FE-CRM-140` | Calon Pasien & Interaksi | CRM-18 | `MVP-5`; nyata: `BE-CRM-141`, `142` | Belum mulai |
| `FE-CRM-141` | Profil & Hubungan Pasien | CRM-19 | `MVP-5`; nyata: `BE-CRM-142`, `143` | Belum mulai |
| `FE-CRM-142` | Permintaan hapus data | CRM-19 | 141; nyata: `BE-CRM-144` | Belum mulai |
| `FE-CRM-150` | Kampanye: daftar, formulir, pratinjau segmen, ajukan, setujui/tolak, jenis kegiatan | CRM-20 | `MVP-6`; nyata: `BE-CRM-150`, `151` | Belum mulai |
| `FE-CRM-151` | Pengiriman kampanye: penerima, daftar kerja WA, peserta | CRM-20 | 150; nyata: `BE-CRM-152`, `153` | Belum mulai |
| `FE-CRM-160` | Dashboard CRM | CRM-21 | `MVP-7`; nyata: `BE-CRM-160` | Belum mulai |
| `FE-CRM-161` | Laporan & Analisis CRM | CRM-22 | `MVP-7`; nyata: `BE-CRM-161` | Belum mulai |

## Rincian Task — Revisi 2

### `FE-CRM-100` — Grup menu CRM di Perusahaan

| Field | Isi |
|---|---|
| Outcome | Blok `healthServicesCrm` di `src/utils/menu-sidebar/menu-items.jsx` pindah ke bawah `label-corporate` dengan 10 menu sesuai `CRM-DEC-067`. Menu tampil per izin baca. Menu gelombang yang belum dirilis tidak dimuat (penanda gelombang di konfigurasi menu). Tautan lama dua halaman membership tetap |
| Requirement/decision | `FR-CRM-140` s.d. `144`; `CRM-DEC-067`, `078`; `CRM-FE-007`, `008`; `AC-P6-01`, `AC-P6-22` |
| Kontrak | `03-frontend-architecture.md` R2.2; izin `v3` (`requiredPermission` per menu) |
| Reuse | Penyaringan menu per izin yang dipakai `FE-CRM-002`/`011` |
| Cakupan | `menu-items.jsx`, `tests/unit/crm-membership-menu.test.mjs` |
| Dependency | — |
| Acceptance criteria | `AT-71`, `AT-72`, `AT-73`, `AT-74`; `UAT-28`, `UAT-29`, `UAT-58` (menu Pengingat tampil, Calon Pasien dan Profil belum) |
| Verifikasi | Uji unit menu; E2E dua peran |
| Risiko/pemilik | Penyorotan menu memakai awalan path; URL lama membership dipertahankan (usulan R2.2). Pemilik: Yoga Aji Pratama |
| DoD | AT dan UAT tercantum lulus, laporan task tertulis |

### `FE-CRM-102` — Pengaturan CRM

| Field | Isi |
|---|---|
| Outcome | Layar kategori pengaduan, target tingkat beserta warna, dan pengaturan CRM beserta peringatan data |
| Requirement/decision | `FR-CRM-165`, `241`; `G-06`; `DSN-CRM-17` |
| Kontrak | API `v4` grup Master Data; `VAL-64`; izin `CrmMasterData : Read/Update` |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-103` |
| Acceptance criteria | Ubah target dan pengaturan dengan pesan galat backend di dekat isian; tanpa `Update` tombol simpan tidak tampil |
| Verifikasi | Uji unit aturan formulir; E2E API tiruan, lalu backend lokal |
| DoD | Kriteria lulus |

### `FE-CRM-110` — Daftar dan catat pengaduan

| Field | Isi |
|---|---|
| Outcome | Lapisan data pengaduan (service + hook), daftar dengan filter dan tanda (tingkat berwarna dari master, Terlambat, IKP, lanjutan), formulir catat tiga jenis pelapor dengan cari pasien |
| Requirement/decision | `FR-CRM-150`, `151`; `CRM-DEC-059`, `068` |
| Kontrak | API `v4` grup Service Complaint; `VAL-33` s.d. `38` |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-110` |
| Acceptance criteria | Bagian catat `UAT-30`; pelapor anonim tidak menampilkan isian identitas; tombol simpan nonaktif selama permintaan berjalan |
| Verifikasi | Uji unit; E2E API tiruan (enum angka); backend lokal |
| DoD | Kriteria lulus |

### `FE-CRM-111` — Detail dan aksi pengaduan

| Field | Isi |
|---|---|
| Outcome | Detail dengan linimasa, jawaban unit, induk dan lanjutan; aksi ubah tingkat, teruskan, alihkan, terima/kembalikan, tanggapan awal, IKP, nomor laporan IKP, penyampaian hasil, tutup, tutup duplikat, koreksi isi, buat lanjutan, masing-masing sesuai izin; konfirmasi untuk tutup dan IKP |
| Requirement/decision | `FR-CRM-152`, `153`, `155` s.d. `158`, `161`, `163`, `164`; `CRM-DEC-060`, `061`, `075` |
| Kontrak | API `v4`; `VAL-17`, `VAL-39` s.d. `44` |
| Dependency | `FE-CRM-110`; nyata: `BE-CRM-111`, `113` |
| Acceptance criteria | `UAT-30`, `UAT-31`, `UAT-33`, `UAT-34`, `UAT-35`; galat 409 `VAL-17` memuat ulang detail |
| Verifikasi | E2E API tiruan dan backend lokal dengan akun petugas CRM |
| DoD | UAT tercantum lulus |

### `FE-CRM-112` — Kotak masuk unit

| Field | Isi |
|---|---|
| Outcome | Daftar pengaduan departemen sendiri, detail tanpa kontak pelapor, formulir jawaban |
| Requirement/decision | `FR-CRM-154`; `DSN-CRM-07` |
| Kontrak | API `v4` grup Unit Inbox; `VAL-65` |
| Dependency | `FE-CRM-111`; nyata: `BE-CRM-112` |
| Acceptance criteria | `UAT-32` ("Pengaduan tidak ditemukan" tanpa menyebut departemen lain); tidak ada tombol tutup |
| Verifikasi | E2E backend lokal dengan akun kepala unit |
| DoD | Kriteria lulus |

### `FE-CRM-113` — Daftar IKP, eskalasi, pengawasan

| Field | Isi |
|---|---|
| Outcome | Tiga daftar sesuai izin khusus, tanpa identitas pelapor pada IKP dan eskalasi; buka detail hanya bila juga memegang `Read`; peringatan "Belum ada penerima IKP" di pengawasan |
| Requirement/decision | `FR-CRM-159` s.d. `162`; `CRM-DEC-074`; `G-03` |
| Kontrak | API `v4` (`suspected-incidents`, `escalations`, `supervision`) |
| Dependency | `FE-CRM-111`; nyata: `BE-CRM-113` |
| Acceptance criteria | Akun penerima IKP saja melihat daftar IKP tanpa nama pelapor; tautan detail tidak tampil tanpa `Read` |
| DoD | Kriteria lulus |

### `FE-CRM-120` — Kuesioner

| Field | Isi |
|---|---|
| Outcome | Daftar versi per jenis kedatangan, buat/salin Draf, ubah Draf, aktifkan dengan konfirmasi |
| Requirement/decision | `FR-CRM-176`; `INV-CRM-26`, `27` |
| Kontrak | API `v4` grup Survey Questionnaire; `VAL-48` |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-120` |
| Acceptance criteria | Versi yang sudah dijawab tampil baca-saja; galat 409 dari backend tampil jelas |
| DoD | Kriteria lulus |

### `FE-CRM-121` — Hasil survei

| Field | Isi |
|---|---|
| Outcome | Ringkasan IKM/kategori/NPS per filter, daftar jawaban dengan tanda skor rendah, rincian per pertanyaan, daftar undangan dan kirim ulang email |
| Requirement/decision | `FR-CRM-177`, `179`; `G-09` |
| Kontrak | API `v4` grup Survey Result |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-124` |
| Acceptance criteria | Angka sama dengan respons backend (tidak dihitung ulang); kirim ulang menampilkan status baru |
| DoD | Kriteria lulus |

### `FE-CRM-122` — Mode tablet

| Field | Isi |
|---|---|
| Outcome | Daftar kedatangan hari ini → "Buka Survei" → formulir layar penuh tanpa navigasi staf → "Terima kasih" terkunci; keluar lewat kata sandi petugas (`DSN-CRM-20`); target sentuh ≥ 44 px, layar ≥ 768 px |
| Requirement/decision | `FR-CRM-174`, `175`; `CRM-DEC-076`; `DSN-CRM-13`, `20` |
| Kontrak | API `v4` grup Survey Tablet; `VAL-45`, `VAL-62` |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-123` |
| Acceptance criteria | `AT-122`, `UAT-36`, `UAT-37`; tombol kembali browser tidak keluar dari mode survei |
| Verifikasi | E2E backend lokal dengan akun `OpenOnTablet` di departemen terpetakan dan kedatangan Completed hari ini |
| DoD | Kriteria lulus |

### `FE-CRM-123` — Halaman survei publik

| Field | Isi |
|---|---|
| Outcome | Halaman tanpa login dari tautan email, ramah ponsel (≥ 360 px), label di setiap skala, NPS dapat dipilih dengan papan ketik, satu pesan netral untuk token tidak berlaku |
| Requirement/decision | `FR-CRM-173`, `175` |
| Kontrak | API `v4` grup Survey Public |
| Dependency | nyata: `BE-CRM-122` |
| Acceptance criteria | `UAT-38`; tidak ada nama pasien; token tidak dikirim ke analitik |
| DoD | Kriteria lulus |

### `FE-CRM-130` — Menu Pengingat

| Field | Isi |
|---|---|
| Outcome | Antrean dengan filter "Milik saya / Belum diambil", detail konteks sumber tanpa isi klinis, ambil, selesaikan dengan hasil, batalkan dengan alasan, pindahkan, buat manual, selesaikan Periksa cara pulang |
| Requirement/decision | `FR-CRM-178`, `180` s.d. `186`; `CRM-DEC-063`, `072`, `078`; `AC-P6-22` |
| Kontrak | API `v4` grup Follow Up Task; `VAL-52` |
| Dependency | `FE-CRM-100`; nyata: `BE-CRM-130`, `131` |
| Acceptance criteria | `AT-133` (E2E), `UAT-40`, `UAT-41`, `UAT-42` |
| Verifikasi | E2E backend lokal dengan worker berjalan |
| DoD | Kriteria lulus |

### `FE-CRM-131` — Jangan dihubungi di gelombang 1

| Field | Isi |
|---|---|
| Outcome | Label dan tombol pasang/lepas Jangan dihubungi di detail pengingat, rincian jawaban survei, dan detail pengaduan berpelapor pasien, dengan dialog alasan; tombol hanya bagi pemegang `CrmContactProfile : Update`; tidak ada tombol Lepas untuk tanda permanen |
| Requirement/decision | `FR-CRM-203`, `207`; `CRM-DEC-079`; `AC-P6-23` |
| Kontrak | API `v4` (`CrmContactFlagsResponse`, `CrmContactFlagSummary`); `03-frontend-architecture.md` R2.3 "Jangan dihubungi di gelombang 1" |
| Dependency | `FE-CRM-111`, `121`, `130`; nyata: `BE-CRM-132` |
| Acceptance criteria | `AT-134`, `AT-135`; `UAT-56`, `UAT-57` |
| Verifikasi | Uji unit penampilan tombol per izin; E2E dua akun |
| DoD | Kriteria lulus |

### `FE-CRM-140` — Calon Pasien & Interaksi

| Field | Isi |
|---|---|
| Outcome | Daftar dan detail calon pasien, catat dengan peringatan kontak ganda, ubah status, Tidak Berminat, saran pasien → tautkan, interaksi dan koreksi, persetujuan promosi |
| Requirement/decision | `FR-CRM-190` s.d. `195`; `CRM-DEC-057`, `058` |
| Kontrak | API `v4` grup Lead; `VAL-49` s.d. `51`, `59` |
| Dependency | `MVP-5`; nyata: `BE-CRM-141`, `142` |
| Acceptance criteria | `UAT-43`, `UAT-44` |
| DoD | Kriteria lulus |

### `FE-CRM-141` — Profil & Hubungan Pasien

| Field | Isi |
|---|---|
| Outcome | Cari pasien → profil: identitas dan kontak baca-saja, ringkasan membership, kunjungan administratif, interaksi, pengaduan, survei, pengingat, preferensi, label, persetujuan, Jangan dihubungi, Perlu Pembaruan |
| Requirement/decision | `FR-CRM-195`, `200` s.d. `204`; `CRM-DEC-056`, `065` |
| Kontrak | API `v4` grup Contact Profile; `VAL-58` s.d. `60` |
| Dependency | `MVP-5`; nyata: `BE-CRM-142`, `143` |
| Acceptance criteria | `UAT-45`, `UAT-46`; tidak ada tombol ubah kontak |
| DoD | Kriteria lulus |

### `FE-CRM-142` — Permintaan hapus data

| Field | Isi |
|---|---|
| Outcome | Daftar, catat, detail dengan pratinjau dampak, proses dengan mengetik nomor permintaan, tolak |
| Requirement/decision | `FR-CRM-205`, `206`; `CRM-DEC-077` |
| Kontrak | API `v4` grup Data Erasure Request; `VAL-61` |
| Dependency | `FE-CRM-141`; nyata: `BE-CRM-144` |
| Acceptance criteria | `UAT-47`, `UAT-48` |
| DoD | Kriteria lulus |

### `FE-CRM-150` — Kampanye

| Field | Isi |
|---|---|
| Outcome | Daftar, formulir Draf (jenis kegiatan, tanggal, teks email/WA, kriteria segmen administratif), pratinjau jumlah per saluran, ajukan, setujui/tolak; layar jenis kegiatan |
| Requirement/decision | `FR-CRM-210` s.d. `213`, `219`; `CRM-DEC-064` |
| Kontrak | API `v4` grup Campaign; `VAL-53` s.d. `55`, `57`, `58` |
| Dependency | `MVP-6`; nyata: `BE-CRM-150`, `151` |
| Acceptance criteria | `UAT-50`; isi terkunci setelah Disetujui |
| DoD | Kriteria lulus |

### `FE-CRM-151` — Pengiriman kampanye

| Field | Isi |
|---|---|
| Outcome | Mulai, penerima per saluran dan status, daftar kerja WA (Buka WA membuka tautan dari backend di tab baru, lalu memuat ulang daftar), coba ulang email, selesai, batal, catat peserta |
| Requirement/decision | `FR-CRM-214` s.d. `218`; `CRM-DEC-070`; `INV-CRM-22` |
| Kontrak | API `v4`; `VAL-56` |
| Dependency | `FE-CRM-150`; nyata: `BE-CRM-152`, `153` |
| Acceptance criteria | `UAT-49`, `UAT-51` |
| DoD | Kriteria lulus |

### `FE-CRM-160` — Dashboard CRM

| Field | Isi |
|---|---|
| Outcome | Kartu angka per periode ≤ 12 bulan; setiap angka bertautan ke menu sumber dengan filter; pesan izin bila menu sumber menolak |
| Requirement/decision | `FR-CRM-220`, `221`; `DSN-CRM-18` |
| Kontrak | API `v4` grup Dashboard; `VAL-63` |
| Dependency | `MVP-7`; nyata: `BE-CRM-160` |
| Acceptance criteria | `AT-106`, `UAT-52`, `UAT-53` |
| DoD | Kriteria lulus |

### `FE-CRM-161` — Laporan & Analisis CRM

| Field | Isi |
|---|---|
| Outcome | Katalog dan tabel laporan dengan filter, unduh Excel bagi pemegang `Export` |
| Requirement/decision | `FR-CRM-230` s.d. `232`; `G-10` |
| Kontrak | API `v4` grup Report |
| Dependency | `MVP-7`; nyata: `BE-CRM-161` |
| Acceptance criteria | `UAT-54`, `UAT-55` |
| DoD | Kriteria lulus |
