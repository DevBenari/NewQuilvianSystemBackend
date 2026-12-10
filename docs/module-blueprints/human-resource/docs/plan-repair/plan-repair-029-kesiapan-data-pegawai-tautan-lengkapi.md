# PLAN-REPAIR-029 — Kesiapan Data Pegawai: tautan "Lengkapi" mendarat di ringkasan profil, dan dua cacat tampilan

| Field | Nilai |
| --- | --- |
| Tanggal | 10 Desember 2026 |
| Modul | Sumber Daya Manusia — Kesiapan Data Pegawai (`/hr/workforce-core/data-readiness`) |
| Ditemukan saat | Testing untuk PLANNING_KESIAPAN_DATA_PEGAWAI.md (uji browser `kdp-1210-01`, pemeriksaan ulang `kdp-1210-02`) |
| Planning asal | [PLANNING_KESIAPAN_DATA_PEGAWAI.md](../PLANNING_KESIAPAN_DATA_PEGAWAI.md) |
| Repository terdampak | QuilvianSystemFrontendDev (backend tidak berubah) |
| Status | Sedang dikerjakan |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Tombol **Lengkapi** di jendela detail membuka ringkasan "Kelola Profil" pegawai, bukan form yang dimaksud (mis. tambah Relasi Atasan) | P1 | Bentuk tautan memakai token rute privat pegawai (`registerPrivateRouteToken`), seperti daftar pegawai, bukan UUID mentah | ⏳ |
| M2 | Teks "Diperbarui 10 Des 2026, 13.42" di Hero hampir tidak terbaca (abu-abu di atas latar teal) | P4 | Warna teks memakai token teks Hero (`--hero-text-muted`) | ⏳ |
| M3 | Baris identitas di jendela detail terpusat dan terbungkus aneh ("WFP-RSMMC-" / "000083"), sedangkan judul rata kiri | P4 | Baris identitas selebar jendela dan rata tengah seperti judul; hanya tabel yang rata kiri | ⏳ |

**Ringkasan: 0 dari 3 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Tautan "Lengkapi" kehilangan sub-path

- **Gejala:** dari detail dr. Hendra Kusuma, tombol Lengkapi pada butir Atasan langsung menuju
  `/hr/master-data/employee/9f8afbe5-…/workforce/managerAssignments/create`. Setelah halaman termuat, alamat berubah menjadi
  `/hr/master-data/employee/dr-hendra-kusuma-mars-1e51e7931b5b/workforce` dan yang tampil adalah ringkasan "Kelola Profil".
  Kasus A04 sempat PASS karena skrip hanya menunggu alamat yang *memuat* `/workforce/managerAssignments` (pemeriksaannya
  terlalu longgar); pemeriksaan ulang B01 dengan tunggu 8 detik → FAIL.
- **Bukti:** `test-with-agy/screenshots/kdp-1210/01-kesiapan-data/A04-form-atasan.png` (masih dikompilasi, lalu dialihkan),
  `test-with-agy/screenshots/kdp-1210/02-cek-form/B01.png`.
- **Penyebab:** layar editor data pegawai menganggap UUID di alamat sebagai alamat lama: `use-wfp-entity-editor.jsx:647-682`
  mendaftarkan token rute privat lalu `router.replace(`${basePath}/${token}/${workforceRouteSegment}`)`, yang membuang
  `/{resourceKey}/create`. Konvensi aplikasi adalah membuat token lebih dulu saat membuka data pegawai
  (`use-master-data-employee.jsx:694-704`). Tautan baru di `workforce-data-readiness-utils.js` (`resolveReadinessItemAction`)
  memakai UUID mentah → **baru dari pekerjaan ini**. Pengalihan yang membuang sub-path sudah ada di HEAD dan dipakai bersama
  oleh editor pegawai, dokter, dan pengguna eksternal → tidak diubah di sini (dicatat sebagai masalah lama).
- **Contoh di rumah sakit:** Staf Adm. Kepegawaian menekan Lengkapi untuk mengisi atasan Rina, tetapi malah mendarat di
  ringkasan profil dan harus mencari sendiri tab Relasi Atasan — tujuan tombol jadi hilang.
- **Perbaikan:** jendela detail mendaftarkan token rute privat pegawai sekali saat dibuka
  (`registerPrivateRouteToken({ scope: "hr-master-data-employee", type: "employee", id, label: nama, code })`) dan
  `resolveReadinessItemAction(row, item, { routeKey })` memakai token itu untuk seluruh tautan pegawai (sub-data dan Ubah).
  Tanpa token (sessionStorage tidak tersedia) tetap jatuh ke UUID. Alternatif: memperbaiki pengalihan bersama agar
  mempertahankan sub-path — lebih luas dampaknya ke tiga layar master, tidak dipilih.
- **Berkas:** `src/lib/constants/hr/workforce-core/workforce-data-readiness-constants.js` (scope token),
  `src/utils/hr/workforce-core/workforce-data-readiness-utils.js` (`routeKey`),
  `src/components/view/hr/workforce-core/workforce-data-readiness-detail-modal.jsx` (daftarkan token),
  `tests/unit/workforce-data-readiness.test.mjs` (kasus routeKey), skrip uji A04 diperketat.

### M2 — Teks "Diperbarui" tidak terbaca

- **Gejala/Bukti:** `A01.png` — teks di kiri tombol Muat ulang nyaris tak terlihat.
- **Penyebab:** `.updatedAt { color: var(--color-text-muted) }` di `workforce-data-readiness.module.css`; warna itu untuk
  latar terang, sedangkan teks berada di dalam Hero berlatar gelap → **baru**.
- **Perbaikan:** `color: var(--hero-text-muted, var(--color-surface))`.

### M3 — Baris identitas di jendela detail terbungkus

- **Gejala/Bukti:** `A04-detail.png` — identitas pegawai terpotong menjadi dua baris di tengah, judul rata kiri.
- **Penyebab:** aturan bawaan `modal-confirm.css:222-232` (`.region-confirm-modal p { width: min(100%, 330px); margin: auto }`)
  mengenai `<p>` identitas; `.detailBody { text-align: left }` membuat judul rata kiri sementara ikon di tengah → **baru**.
- **Perbaikan:** `.detailModal.detailModal .detailPerson { width: 100%; max-width: none; text-align: center }`; rata kiri
  hanya untuk tabel (`.detailTableWrap`).

---

## 3. Sebelum → sesudah

```text
Sebelum                                        Sesudah
Lengkapi → /employee/<uuid>/workforce/          Lengkapi → /employee/<token>/workforce/
  managerAssignments/create                       managerAssignments/create
  ↳ dialihkan ke /employee/<token>/workforce      ↳ form "Tambah Relasi Atasan" langsung terbuka

Kesiapan Data            (kiri)                       Kesiapan Data            (tengah)
      dr. Hendra Kusuma · WFP-RSMMC-             dr. Hendra Kusuma · WFP-RSMMC-000083 · Direksi
      000083 · Direksi                            BUTIR | STATUS | KETERANGAN | AKSI  (rata kiri)
```

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | B01 / A04 (diperketat: alamat akhir tetap `/create`, form tampil) | PASS | |
| 2 | Seluruh skenario `kdp-1210-01` (A01–A09) | PASS | |
| 3 | ESLint + pemeriksa CSS untuk berkas berubah | Tanpa temuan baru | |
| 4 | Unit test FE (`workforce-data-readiness`, sidebar) + pembanding HEAD | Tidak ada regresi | |
| 5 | `npm run build` | Berhasil | |
