# Laporan Perubahan Frontend — `FE-HRD-318`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-318` |
| Judul | Dispensasi HR dan layanan mandiri (`POST-MVP`) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-116` |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 31 (A52), kartu `FE-HRD-318` |
| Trace | `FR-PK-023` s.d. `FR-PK-025`; `HRD-DEC-200`, `HRD-ASM-76`; `VR-PK-13` s.d. `VR-PK-17`; `AT-HRD-PK-32` s.d. `-34`; desain `03` 31.2, 36.2 (M08) |
| Contract version | `v26` — Attendance Dispensation dan Self Services Attendance Dispensation; ditambah `GET …/attendance-dispensations/filters/metadata` dari `BE-HRD-473` |
| Dependency | `FE-HRD-306` ✅, `BE-HRD-353` ✅, `BE-HRD-354` ✅, `BE-HRD-473` ✅ (ditambahkan 2 Desember 2026) |
| Klasifikasi | `MEDIUM` — satu layar HR baru, layar ESS yang ada dilengkapi, entri menu, utilitas murni + uji |
| Task mode | `FRONTEND` (instruksi pengguna 2 Desember 2026: "kerjakan FE-HRD-318") |
| Keputusan pengguna | 2 Desember 2026: batas hari tidak tersedia untuk pegawai → "Tambah endpoint ESS" (`BE-HRD-473`); atasan uji tidak dapat dihapus lewat API → "Hapus-lunak via DB" |
| Lingkungan uji | Backend lokal `https://localhost:7184` (build `BE-HRD-473`, devYoga, Development, `Seeders__ContinueOnFailure=true`, origin CORS 3710/3711 lewat variabel lingkungan); frontend dev `http://localhost:3710`; login sungguhan gilang (pegawai), dr. Bima (atasan langsung), superadmin; Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — acceptance criteria kartu terpenuhi; alur `AT-HRD-PK-32` s.d. `-34` di layar dengan data asli |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Layar ESS `/self-services/human-resource/attendance-dispensation` | Sudah ada (Ruang Kerja Saya Fase 3, commit `f122c1d64`): daftar, ajukan, batalkan; tanpa pilihan penyetuju. Belum menampilkan batas hari mundur dan jenis ditulis di kode |
| Layar HR `/hr/attendance/dispensations` | Belum ada; entri menu M08 "Dispensasi" disembunyikan |
| Klien API HR | Belum ada fungsi dispensasi |
| Batas hari mundur untuk pegawai | Hanya di metadata HR (`AttendanceDispensation : Read`) → `BE-HRD-473` |
| Pilihan pegawai untuk "atas nama" | `employees/options` butuh `Employee : Read` (hak HR, bukan Kepala Unit) dan tidak memuat profil uji |

## 2. Proses bisnis dari sisi pengguna

Gilang terlambat 1 Desember 07.00–07.40 karena mengantar pasien rujukan. Atasan langsungnya dr. Bima. Batas pengajuan mundur 3 hari.

| Langkah | Yang terjadi di layar |
| --- | --- |
| Gilang membuka Layanan Mandiri → Dispensasi Presensi → **Ajukan Dispensasi** | Kotak "Batas pengajuan: Dispensasi hanya bisa diajukan sampai 3 hari ke belakang (paling awal 29 November 2026)."; tanggal sebelum 29 November tidak dapat dipilih; tidak ada pilihan penyetuju |
| Gilang mengirim terlambat 07.00–07.40 dan pulang awal 15.00–16.00 | Keduanya "Diajukan", kolom Atasan berisi dr. Bima (ditetapkan server) |
| Kepala Unit/HR menekan **Catat Atas Nama** pada layar Dispensasi | Pilih tanggal → pilihan pegawai berisi pegawai yang punya rekap presensi pada tanggal itu; tanpa pilihan penyetuju ("sistem menetapkan atasan langsung"); pesan "Dispensasi Gilang Mahendra dicatat dan menunggu keputusan dr. Bima Prasetya, Sp.PK." |
| dr. Bima memilih **Menunggu keputusan saya** | Tiga baris Gilang dengan keterangan "Diajukan Gilang Mahendra sendiri" atau "Dicatat atas nama oleh SuperAdmin", tombol Setujui/Tolak |
| **Setujui** | Dialog merangkum pegawai, tanggal, jenis & jam, alasan, dan "rekap presensi tanggal itu dihitung ulang; log mesin tidak berubah" |
| **Tolak** | Tombol Tolak nonaktif sampai alasan diisi; status Ditolak dengan alasan tampil di baris |

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/attendance/dispensation-utils.js` (baru) | Metadata (jenis/status/batas hari, cadangan), `backdatedHint`, `earliestDispensationDate`, `validateDispensationForm` (VR-PK-13, VR-PK-14 sebelum kirim, alasan 10–1000), `buildDispensationPayload` (jam WIB tanpa zona; tanpa penyetuju; `workforceProfileId` hanya atas nama), keputusan (`canDecideDispensation` dari `canDecide` server + hak Approve; alasan tolak ≤ 500; `rowVersion`), `employeeOptionsFromDailies`, `describeRequester`, `buildDispensationQuery` |
| `src/components/view/hr/attendance/dispensations-view.jsx` (baru) + `src/app/hr/attendance/dispensations/page.jsx` (baru) | Layar Dispensasi: penyaring cakupan (semua / menunggu keputusan saya), bulan, status; tabel; Setujui/Tolak; Catat Atas Nama; galat server di dialog dan daftar dimuat ulang bila gagal (409) |
| `src/components/view/self-services/human-resource/attendance-dispensation/attendance-dispensation-employee-view.jsx` | Metadata ESS (`BE-HRD-473`): kotak batas pengajuan, `min` pada tanggal, pemeriksaan sebelum kirim, jenis dari server; aturan formulir dipindah ke `dispensation-utils` |
| `src/lib/services/hr/attendance-management-service.js` | `getDispensationMetadata`, `getDispensations`, `getDispensationById`, `createDispensationOnBehalf`, `approveDispensation`, `rejectDispensation` |
| `src/lib/services/hr/employee-self-service.js` | `getMyDispensationMetadata` |
| `src/utils/menu-sidebar/menu-items.jsx` | Entri M08 "Dispensasi" (`AttendanceDispensation : Read`) |
| `tests/unit/hr-dispensation-utils.test.mjs` (baru) | 8 uji termasuk URL/metode service HR dan ESS |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu*.spec.mjs` | 54 entri tampil (sebelumnya 53), 4 menunggu layar, total entri SDM 234; izin tiruan spec ditambah `AttendanceDispensation : Read` |

Base component: `ConfirmModal`, `DataTable`, `DataFilter`, `FilterSelect`, `BaseDateField`, `BaseTimeField`, `BaseSelectField`, `BaseTextAreaField`, `HrInfoGrid`, `StatusBadge`, `ToastStack`, `InformationAlert`. Label status dari `statusLabel` server.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Uji unit `hr-dispensation-utils` | 8/8 | `PASS` |
| Kontrol negatif utilitas (3 mutasi: batas mundur dibuang, `canDecide` server diabaikan, penyetuju ikut dikirim) | 3/3 tertangkap; berkas dipulihkan, 8/8 | `PASS` |
| Uji menu terkait | `hr-scheduling-attendance-menu` 9/9, `hr-master-data-sidebar-grouping` 16/16 | `PASS` |
| Suite unit penuh | 158 gagal dari 5.891 = baseline (seluruhnya modul lain) | `PASS` |
| ESLint seluruh berkas yang disentuh | 0 galat | `PASS` |
| `npm run build` | Lulus (3 m 12 d); rute `/hr/attendance/dispensations` terbentuk | `PASS` |
| E2E `hr-scheduling-attendance-menu.spec.mjs` | 4/4 (putaran pertama 3/4: izin tiruan belum memuat `AttendanceDispensation : Read`; diperbaiki) | `PASS` |
| E2E `hr-scheduling-attendance-menu-reach.spec.mjs` | 2/2: desktop 54 entri diklik dari sidebar, ponsel setiap alamat tanpa galat | `PASS` |
| ESS gilang — AC batas hari | Kotak batas tampil sebelum kirim; 28 November nonaktif di pemilih tanggal; tidak ada permintaan terkirim | `PASS` (AC1, `AT-HRD-PK-34` sisi layar) |
| ESS gilang — AC tanpa penyetuju | Formulir tanpa isian penyetuju; body tanpa ruas penyetuju; DB: penyetuju dr. Bima dari server | `PASS` (AC2) |
| HR superadmin — Catat atas nama | Pilihan pegawai = Gilang (rekap 1 Des); body `workforceProfileId` + data tanpa penyetuju; DB `IsOnBehalf` | `PASS` |
| HR dr. Bima — keputusan | "Menunggu keputusan saya" = 3 baris; Setujui (body `rowVersion`) → Disetujui; Tolak tanpa alasan nonaktif, dengan alasan → Ditolak; atas nama disetujui | `PASS` (`AT-HRD-PK-32` alur keputusan) |
| Ponsel 390 × 844 | Layar HR dan dialog Catat Atas Nama, lebar 375 px | `PASS` |

`AT-HRD-PK-33` (Kepala Unit menyetujui dispensasinya sendiri → 403) dan pengurangan menit terlambat (`AT-HRD-PK-32` sisi rekap) dibuktikan di `BE-HRD-353`/`354`; di layar, tombol keputusan hanya muncul bila server menandai `canDecide`.

## 5. Data uji dan pemulihan

| Data | Keadaan akhir |
| --- | --- |
| Hak sementara gilang (`MyAttendanceDispensation` Read/Create/Cancel) dan dr. Bima (`AttendanceDispensation` Read/Create/Approve, `AttendanceDaily : Read`) | Dipulihkan identik (35 dan 48 butir) |
| Atasan langsung sementara gilang → dr. Bima (dibuat lewat API, "UJI-A52-318") | API menolak hapus/nonaktif atasan utama (HRD-DEC-036) → **hapus-lunak lewat satu UPDATE DB atas izin pengguna**; gilang kembali tanpa atasan aktif |
| Dispensasi gilang 1 Des: terlambat 07.00–07.40 (Disetujui), pulang awal 15.00–16.00 (Ditolak), pulang awal 16.00–17.00 atas nama (Disetujui) | Tetap (data uji `UJI-A52-318`) |

Sandi akun uji hanya lewat variabel lingkungan; tidak disimpan.

## 6. Temuan

| ID | Temuan | Dampak | Tindak lanjut |
| --- | --- | --- | --- |
| F1 | Pilihan pegawai "Catat atas nama" memakai rekap presensi tanggal itu (butuh `AttendanceDaily : Read`) karena `employees/options` butuh `Employee : Read` | Kepala Unit tanpa hak baca rekap tidak mendapat pilihan pegawai | Daftar periksa hak akses (Permission 35.3) |
| F2 | Hak `AttendanceDispensation` dan `MyAttendanceDispensation` belum diberikan ke jabatan mana pun (`BE-HRD-353`) | Menu tidak tampil untuk pegawai/Kepala Unit | Admin Sistem |
| F3 | Atasan langsung utama tidak dapat dibereskan lewat API (sengaja, HRD-DEC-036) | Data uji atasan perlu DB untuk dibersihkan | Dicatat di memori kerja |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berkas seperti bagian 3 |
| Perubahan sampingan | `NONE` — keluaran Playwright ke scratchpad |
| Lanjutan | `FE-HRD-323` mencakup layar ini dalam verifikasi gabungan |
