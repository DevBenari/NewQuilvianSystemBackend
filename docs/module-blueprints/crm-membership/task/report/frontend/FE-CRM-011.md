# Laporan Perubahan Frontend — `FE-CRM-011`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-CRM-011` |
| Judul | Menu Rekap Iuran Membership |
| Slice | `MVP-3`, `EPIC CRM-10` Rekap Iuran Membership |
| Roadmap | `roadmap/frontend-roadmap.md` bagian "Revisi 1b — `MVP-3` dan `MVP-4`", rincian `FE-CRM-011` |
| Trace | `FR-CRM-109`; `CRM-FE-001`, `CRM-DEC-043`, `CRM-DEC-041`; `03-frontend-architecture.md` revisi 1b bagian 1b.1 dan 1b.6 |
| Contract version | Izin `v2` (`PatientMembership : ReadFeeRecap`), `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Wewenang UI | `CRM-FE-001` (`approved`): grup CRM berisi Daftar Membership dan Rekap Iuran Membership. Ikon menu `DEV_DISCRETION` |
| Dependency | `FE-CRM-012` (halaman rekap, dikerjakan lebih dulu karena uji menu mewajibkan halaman yang ditunjuk sudah ada). Uji nyata: `BE-CRM-031`, `BE-CRM-035` **belum dibangun** |
| Klasifikasi | `LIGHT`: satu entri menu + uji |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev`. Lintas repository hanya laporan ini, roadmap, dan `requirement-traceability.md` modul `crm-membership` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `f1e568ec1` (branch `YogaV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `06e5707c` (branch `yoga`) |
| Tanggal | 2026-12-03 |
| Status | Menu selesai dan terbukti dengan izin tiruan. **Uji dengan dua akun asli belum bisa** karena izin `ReadFeeRecap` baru ada setelah `BE-CRM-031` dan akun uji `BE-CRM-035` |

---

## 1. Keadaan yang ditemukan di awal

- Grup **CRM** di `src/utils/menu-sidebar/menu-items.jsx` berisi satu anak, **Daftar Membership**,
  dijaga `PatientMembership : Read`.
- Uji `FE-CRM-002` di `tests/unit/crm-membership-menu.test.mjs` sudah gagal sebelum task ini: regex
  mengharuskan `pathname: "…"` satu baris, padahal berkas menu sekarang memecahnya ke baris
  berikutnya. Kegagalan ini termasuk dalam baseline 159.
- Penanda menu aktif (`menu-route-match.js`) mencocokkan path sama persis atau awalan dengan batas
  segmen (`/a` cocok untuk `/a/b`). Rute rekap `/health-services/patient-management/membership-fee-recap`
  tidak berawalan path Daftar Membership, jadi tidak ada salah sorot.

---

## 2. Proses bisnis dari sisi pengguna

| Pengguna | Izin | Yang terlihat di grup CRM |
| --- | --- | --- |
| Petugas CRM | `Read` + `ReadFeeRecap` | Daftar Membership, lalu Rekap Iuran Membership |
| Staf Finance | `ReadFeeRecap` saja | Rekap Iuran Membership saja (grup berisi satu menu) |
| Petugas lain dengan `Read` saja | `Read` | Daftar Membership saja |
| Tanpa keduanya | — | Grup CRM tidak tampil |

Saat halaman Rekap terbuka, hanya menu **Rekap Iuran Membership** yang tersorot.

`UAT-20` (staf Finance membuka alamat Daftar Membership langsung → ditolak 403) ditegakkan backend
pada `GET /admin`. Daftar Membership sudah memakai `AccessDeniedGate`, jadi 403 dari backend tampil
sebagai halaman tidak berizin. Bukti nyatanya butuh akun asli dari `BE-CRM-035`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Grup `healthServicesCrm`, ikon yang sudah diimpor |
| `src/utils/menu-sidebar/menu-route-match.js` | Aturan penyorotan menu aktif |
| `src/utils/menu-sidebar/permission/filter-menu-items-by-permission` | Penyaringan anak per izin, grup hilang bila anaknya habis |
| `src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx` | Struktur DOM tautan menu (`a.sidebar-accordion-link`, `aria-current`) untuk E2E |
| `tests/unit/crm-membership-menu.test.mjs`, `tests/e2e/crm-membership-registration-screen.spec.mjs` | Uji menu CRM yang sudah ada |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui | Anak kedua `Rekap Iuran Membership` (`healthServicesCrmMembershipFeeRecap`, ikon `RiMoneyDollarCircleLine`) dengan `requiredPermission: { resource: "PatientMembership", action: "ReadFeeRecap" }`, plus keterangan di komentar grup. Akhir baris CRLF dipertahankan |
| `tests/unit/crm-membership-menu.test.mjs` | Diperbarui | Regex `pathname` dibuat lentur (nilai di baris yang sama atau berikutnya), sehingga uji `FE-CRM-002` kembali lulus; 2 uji baru `FE-CRM-011` |
| `tests/e2e/crm-membership-fee-recap-screen.spec.mjs` | Diperbarui | 3 skenario menu |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Izin belum termuat | Perilaku menu bersama yang sudah ada (tidak diubah) |
| Tanpa izin rekap | Menu Rekap tidak tampil |
| Izin rekap saja | Grup CRM berisi satu menu |
| Di halaman rekap | Menu Rekap tersorot (`aria-current="page"`), Daftar Membership tidak |

---

## 5. Endpoint yang dikonsumsi

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/auth/permissions` (sudah ada) | Menyaring menu per izin | Pengguna masuk |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/crm-membership-menu.test.mjs` | 5 dari 5 lulus (3 `FE-CRM-002` termasuk yang tadinya gagal, 2 baru) | `PASS` | Keluaran perintah |
| Kontrol negatif: izin menu Rekap diubah sementara menjadi `Read` | Uji `FE-CRM-011` gagal, lalu 5/5 lulus setelah dipulihkan | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Tanpa error | `PASS` | Keluaran perintah |
| `npm run build` | Berhasil termasuk standalone | `PASS` | Log build |
| E2E menu (standalone `localhost:3710`, izin tiruan) | 3 dari 3 lulus: izin rekap saja = satu tautan Rekap yang tersorot dengan `href` rute rekap; petugas CRM = Daftar lalu Rekap, hanya Rekap tersorot; `Read` saja = tanpa Rekap | `PASS` | Keluaran Playwright, tangkapan layar |
| E2E percobaan pertama | 3 gagal karena kesalahan uji, bukan menu: `getByRole("link")` tidak menemukan tautan di sidebar yang terlipat (wadahnya disembunyikan dari pohon aksesibilitas). Isi panel dicetak (tautan ada, `aria-current="page"` benar), lalu pencari diganti ke `a.sidebar-accordion-link` | `PASS` sesudah perbaikan uji | Keluaran debug panel |
| Spec Rekap penuh (`FE-CRM-011` + `FE-CRM-012`) | 14 dari 14 lulus | `PASS` | Keluaran Playwright |
| Regresi E2E CRM lama (`registration`, `detail`) | Lulus, kecuali `FE-CRM-006` "Nominal Iuran 2.400.000 … tanpa terpotong" | `EXISTING / ENVIRONMENT ISSUE` | Halaman detail tingkat menampilkan "Rp. 2.400.000", sedangkan uji mencari `Rp\s2.400.000`. Halaman itu tidak disentuh task ini |
| `node --import ./tests/helpers/register.mjs --test tests/unit/` | 6.133 uji, 5.975 lulus, **158 gagal** (baseline 159; turun satu karena uji menu `FE-CRM-002` kini lulus). Tidak ada kegagalan CRM | `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |

AUTOMATED TEST: npm run test:unit — FAIL (158 gagal di luar task ini, baseline 159; uji menu CRM 5/5 lulus)

Uji manual: dilakukan lewat Playwright pada build standalone dengan izin tiruan (tiga kombinasi
izin, penyorotan menu). **Uji dengan dua akun asli: `NOT FEASIBLE`**, karena izin
`ReadFeeRecap` belum terdaftar di backend (`BE-CRM-031`) dan akun uji belum dipasang (`BE-CRM-035`).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-52`: menu tidak tampil tanpa izin | Terpenuhi dengan izin tiruan | Uji unit penyaringan + E2E "tanpa ReadFeeRecap" |
| `AT-53`: izin rekap saja → grup berisi satu menu | Terpenuhi dengan izin tiruan | Uji unit + E2E "izin rekap saja" |
| Penyorotan tidak menyorot Daftar Membership di halaman rekap | Terpenuhi | E2E petugas CRM |
| `UAT-19`, `UAT-20` dengan akun asli | **Belum** | Menunggu `BE-CRM-031`, `BE-CRM-035` |
| DoD: kriteria terbukti dengan akun asli, laporan tertulis | **Belum penuh** | Laporan tertulis; bukti akun asli menyusul |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Masalah yang diketahui | E2E `FE-CRM-006` gagal karena format "Rp." di detail tingkat berbeda dari uji. Di luar task ini; dicatat tanpa kartu task baru |
| Dependency backend | `BE-CRM-031` (izin `ReadFeeRecap` + endpoint), `BE-CRM-035` (akun uji Finance dan CRM di devYoga, butuh izin user untuk menulis Role Access) |
| Perubahan sampingan | `NONE`. Mutasi uji dipulihkan; cetak debug di spec dikembalikan dari salinan |
| Interupsi | `NONE` |
| Status Git | `M` `menu-items.jsx`, `crm-membership-menu.test.mjs`, `store.jsx` (`FE-CRM-010`); berkas baru `FE-CRM-010`/`012`. Tidak di-commit |
| Langkah berikutnya | `FE-CRM-013`/`FE-CRM-014` (layar siap dengan API tiruan), atau `BE-CRM-030` setelah butir F `CRM-DECREQ-002` terkirim |

## Pembaruan 2026-12-04 — uji dengan akun asli (sesudah `BE-CRM-035`)

Frontend `next dev` di `http://localhost:3000` (`.env.local` → backend lokal `https://localhost:7184`, devYoga, build berisi `BE-CRM-031` s.d. `041`). Login lewat layar dengan akun asli; penjaga tulis Playwright memblokir setiap permintaan API selain `GET` dan login (tercatat: nol diblokir). Skrip `scratchpad\uatfe035.mjs`, tangkapan layar `scratchpad\uatfe035\`, hasil 16 dari 16 lulus.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| `UAT-19`/`AT-53`: grup CRM | `gilang.mahendra` (`ReadFeeRecap` saja) | Grup CRM berisi satu menu "Rekap Iuran Membership", tersorot (`aria-current=page`) di halaman rekap |
| `UAT-20`: buka Daftar Membership lewat alamat | `gilang.mahendra` | "Ups! Akses Ditolak" |
| `AT-52`: buka halaman rekap lewat alamat | dr. Bima (tanpa izin membership) | "Ups! Akses Ditolak", tanpa tombol Unduh; grup CRM tidak tampil sama sekali |
| Urutan menu petugas | `citra.amelia` (petugas CRM + rekap) | "Daftar Membership", lalu "Rekap Iuran Membership" |

| Kriteria | Status baru |
| --- | --- |
| `UAT-19`, `UAT-20` dengan akun asli | **Terpenuhi** |
| DoD: kriteria terbukti dengan akun asli | **Terpenuhi** |
