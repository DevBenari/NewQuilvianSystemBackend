# Laporan Perubahan Frontend — `FE-HRD-319`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-319` |
| Judul | Tugas belajar (`POST-MVP`) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-117` |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 31 (A52), kartu `FE-HRD-319` |
| Trace | `FR-PK-026`, `FR-PK-027`; `HRD-DEC-201`; `VR-PK-18`, `VR-PK-19`; desain `03` 31.2, 36.2 (M08) |
| Contract version | `v26` — Study Assignment (`GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `POST /{id}/cancel`); tanpa perubahan kontrak |
| Dependency | `FE-HRD-306` ✅, `BE-HRD-355` ✅ |
| Klasifikasi | `SMALL` — satu layar baru, entri menu, utilitas murni + uji |
| Task mode | `FRONTEND` (instruksi pengguna 2 Desember 2026: "kerjakan FE-HRD-319") |
| Lingkungan uji | Backend lokal `https://localhost:7184` (devYoga, Development, `Seeders__ContinueOnFailure=true`, origin CORS 3710/3711 lewat variabel lingkungan); frontend dev `http://localhost:3710`; login sungguhan superadmin (peran Admin HRD); Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — acceptance criteria kartu terpenuhi; jalur berhasil dan tumpang tindih diuji di browser dengan data asli |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Layar `/hr/attendance/study-assignments` | Belum ada; entri menu M08 "Tugas Belajar" disembunyikan |
| Klien API | Belum ada fungsi tugas belajar |
| Data devYoga | Dua tugas belajar aktif dari uji backend: Putri Handayani (1 Agt–31 Des 2027) dan Raka Firmansyah (17 Nov 2026) |
| Celah kontrak | Tidak ada. Status baris berlabel dari `statusLabel` server; endpoint ini tidak punya `filters/metadata`, sehingga label penyaring status (Aktif/Dibatalkan) ditulis di layar |

## 2. Proses bisnis dari sisi pengguna

Admin HRD menerima SK tugas belajar Gilang (Spesialis, 1–10 Maret 2027).

| Langkah | Yang terjadi di layar |
| --- | --- |
| Penjadwalan & Kehadiran → Cuti, Izin & Ketidakhadiran → **Tugas Belajar** | Daftar tugas belajar Aktif (bawaan), penyaring pegawai dan status; kolom SK & institusi, masa tugas (dengan jumlah hari), status, alasan/pengubah terakhir |
| **Catat Tugas Belajar** | Pegawai, Nomor SK, Institusi, Program Studi (opsional), Tanggal Mulai/Selesai. Selesai sebelum mulai → "Tanggal selesai harus sesudah tanggal mulai." tanpa permintaan ke server |
| Simpan | "Tugas belajar Gilang Mahendra dicatat." (ditambah jumlah rekap yang dijadwalkan dihitung ulang bila ada) |
| Mencatat lagi 5–15 Maret untuk Gilang | Server menolak `422`; dialog tetap terbuka dengan "Pegawai sudah punya tugas belajar aktif pada rentang ini" |
| **Ubah** (perpanjang ke 12 Maret) | Pegawai tidak dapat diganti; Simpan tanpa alasan → "Alasan perubahan wajib diisi." tanpa permintaan; dengan alasan → baris menampilkan "Alasan terakhir: …" dan "Diubah SuperAdmin, …" |
| **Batalkan** | Tombol konfirmasi nonaktif sampai alasan diisi; sesudah dibatalkan status "Dibatalkan", tanpa tombol Ubah/Batalkan |

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/attendance/study-assignment-utils.js` (baru) | Validasi formulir catat/ubah (wajib, panjang, tanggal terbalik VR-PK-19, alasan ubah wajib), `validateStudyReason` (ubah/batal ≤ 500), body `POST`/`PUT`/`cancel` (pegawai tidak dikirim saat ubah), `canChangeStudy` (hanya Aktif + hak), `toStudyForm`, `studyDurationDays`, `studySuccessMessage` (menyebut `reprocessScheduled`), `buildStudyQuery` |
| `src/components/view/hr/attendance/study-assignments-view.jsx` (baru) + `src/app/hr/attendance/study-assignments/page.jsx` (baru) | Layar Tugas Belajar; gerbang `StudyAssignment : Read/Create/Update/Cancel` |
| `src/lib/services/hr/attendance-management-service.js` | `getStudyAssignments`, `getStudyAssignmentById`, `createStudyAssignment`, `updateStudyAssignment`, `cancelStudyAssignment` |
| `src/utils/menu-sidebar/menu-items.jsx` | Entri M08 "Tugas Belajar" (`StudyAssignment : Read`) |
| `src/components/view/hr/attendance/dispensations-view.jsx` | Badge status dibungkus agar tidak melebar selebar kolom (cacat tampilan yang sama ditemukan di layar `FE-HRD-318`) |
| `tests/unit/hr-study-assignment-utils.test.mjs` (baru) | 7 uji termasuk URL/metode service |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu*.spec.mjs` | 55 entri tampil, 3 menunggu layar (`FE-HRD-320`, `322`), total entri SDM 235; izin tiruan spec + `StudyAssignment : Read` |

Pilihan pegawai memakai sumber standar `workforceProfiles` (`employees/options`, `Employee : Read`) — sesuai peran Admin HRD. Base component: `ConfirmModal`, `DataTable`, `DataFilter`, `FilterSelect`, `ResourceFilterSelect`, `HrResourceField`, `BaseInputField`, `BaseDateField`, `BaseTextAreaField`, `HrInfoGrid`, `StatusBadge`, `ToastStack`, `InformationAlert`.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Uji unit `hr-study-assignment-utils` | 7/7 | `PASS` |
| Kontrol negatif (4 mutasi: alasan ubah tidak diperiksa, alasan kosong lolos, status Aktif diabaikan, tanggal terbalik lolos) | 4/4 tertangkap; berkas dipulihkan, 7/7 | `PASS` |
| Uji menu terkait | `hr-scheduling-attendance-menu` 9/9, `hr-master-data-sidebar-grouping` 16/16 | `PASS` |
| Suite unit penuh | 158 gagal dari 5.898 = baseline (seluruhnya modul lain) | `PASS` |
| ESLint seluruh berkas yang disentuh | 0 galat | `PASS` |
| `npm run build` | Lulus (2 m 57 d; server BE/FE dimatikan lebih dulu); rute `/hr/attendance/study-assignments` terbentuk | `PASS` |
| E2E menu | `hr-scheduling-attendance-menu.spec.mjs` 4/4 (55 entri unik, 3 tanpa layar tidak tampil); `hr-scheduling-attendance-menu-reach.spec.mjs` 2/2 (desktop 55 entri diklik dari sidebar, ponsel setiap alamat) | `PASS` |
| Browser — daftar awal | Putri dan Raka (Aktif); penanda menu aktif "Tugas Belajar" | `PASS` |
| Browser — tanggal terbalik | Pesan di formulir, 0 permintaan tulis | `PASS` (VR-PK-19) |
| Browser — catat Gilang 1–10 Mar 2027 | Berhasil; body sesuai kontrak; DB `Active` | `PASS` |
| Browser — tumpang tindih 5–15 Mar 2027 | `422` "Pegawai sudah punya tugas belajar aktif pada rentang ini" di dialog; DB tidak bertambah | `PASS` (VR-PK-18, AC kartu "jalur tumpang tindih") |
| Browser — ubah | Tanpa alasan: pesan, 0 `PUT`; dengan alasan: `changeReason` terkirim, selesai 12 Mar, alasan dan pengubah terakhir tampil | `PASS` (AC "alasan wajib saat ubah") |
| Browser — batal | Tombol nonaktif tanpa alasan; dengan alasan → Dibatalkan, tanpa tombol aksi | `PASS` (AC "alasan wajib saat batal") |
| Ponsel 390 × 844 | Daftar dan formulir, lebar 375 px | `PASS` |

Dampak ke roster (`B8`) dan status harian "Tugas Belajar" dibuktikan di `BE-HRD-355`.

## 5. Data uji

| Data | Keadaan akhir |
| --- | --- |
| Tugas belajar Gilang Mahendra `UJI-A52-319/SK/001` 1–12 Mar 2027 | **Dibatalkan** (alasan "UJI-A52-319: SK dicabut, pegawai batal berangkat."); tidak memengaruhi roster/rekap |

Akun superadmin; tidak ada perubahan hak akses jabatan.

## 6. Temuan

| ID | Temuan | Tindak lanjut |
| --- | --- | --- |
| F1 | Hak `StudyAssignment` belum diberikan ke jabatan mana pun (`BE-HRD-355`) | Daftar periksa Admin Sistem |
| F2 | Endpoint tugas belajar tanpa `filters/metadata`; label penyaring status ditulis di layar (label baris tetap dari server) | Bila desain 31.3 butir 1 diterapkan ketat, tambah metadata di pass blueprint |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berkas seperti bagian 3 |
| Perubahan sampingan | Badge status di layar Dispensasi (`FE-HRD-318`) dirapikan |
| Lanjutan | `FE-HRD-323` mencakup layar ini dalam verifikasi gabungan |
