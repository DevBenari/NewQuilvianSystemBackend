# Laporan Perubahan Frontend — `FE-HRD-317`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-317` |
| Judul | Siaga: cadangan dan catatan panggilan (`POST-MVP`) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-115` |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 31 (A52), kartu `FE-HRD-317` |
| Trace | `FR-PK-019` s.d. `FR-PK-022`; `HRD-DEC-198`, `HRD-DEC-204`, `HRD-DEC-205`; `VR-PK-08` s.d. `VR-PK-12`; `AT-HRD-PK-15` s.d. `-17`; desain `03` 31.2, 36.2 (M05) |
| Contract version | `v26` — On-Call `backups`, `calls`; ditambah ruas `answerTimeoutMinutes`/`answerDeadlineAt` dari `BE-HRD-472` |
| Dependency | `FE-HRD-306` ✅, `BE-HRD-352` ✅, `BE-HRD-472` ✅ (ditambahkan 2 Desember 2026) |
| Klasifikasi | `MEDIUM` — satu layar baru, satu modal baru, layar siaga diperluas, dua entri menu, utilitas murni + uji |
| Task mode | `FRONTEND` (instruksi pengguna 2 Desember 2026: "kerjakan FE-HRD-317") |
| Keputusan pengguna | 2 Desember 2026: batas jawab tidak ada di API → "Tambah ruas di backend" (`BE-HRD-472`) |
| Lingkungan uji | Backend lokal `https://localhost:7184` (build `BE-HRD-472`, devYoga, Development, `Seeders__ContinueOnFailure=true`, origin CORS 3710/3711 lewat variabel lingkungan); frontend dev `http://localhost:3710`; login sungguhan superadmin, Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — acceptance criteria kartu terpenuhi, `AT-HRD-PK-15` s.d. `-17` lulus di browser dengan data asli |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Layar siaga `/hr/scheduling/on-call` | Daftar penugasan, Jadwalkan, Konfirmasi/Aktifkan/Selesai, dan "Catat Panggilan" lama (`call-in`: panggilan + tiba sekaligus) |
| Endpoint `backups`/`calls` (`BE-HRD-352`) | Ada di backend, belum ada di klien API maupun layar |
| Menu M05 | "Petugas Siaga" (`?tab=backups`) dan "Pemanggilan On Call" (`/hr/scheduling/on-call/calls`) disembunyikan sampai layar ini ada |
| Batas jawab | `MstOnCallType.AnswerTimeoutMinutes` tidak dikirim API mana pun → AC "Kedaluwarsa nonaktif sebelum batas jawab" tidak dapat dipenuhi → `BE-HRD-472` |
| Pilihan pegawai `position-assignments` | Kosong di devYoga (pegawai uji hanya punya penempatan organisasi); formulir "Jadwalkan Siaga" yang sudah ada juga terdampak (temuan F1) |

## 2. Proses bisnis dari sisi pengguna

Arif Maulana siaga utama; cadangan 1 dr. Bima, cadangan 2 Gilang. Batas jawab jenis siaga 10 menit.

| Langkah | Yang terjadi di layar |
| --- | --- |
| Kepala Unit membuka Penjadwalan & Kehadiran → Jadwal Piket & On Call → **Petugas Siaga** | Layar siaga dengan petunjuk "Petugas siaga cadangan: tekan Cadangan pada baris penugasan…" |
| Menekan **Cadangan** pada baris Arif | Modal berisi urutan cadangan. "Tambah Cadangan" menawarkan petugas pada periode roster penugasan itu (tanpa siaga utama dan tanpa yang sudah di urutan); Naik/Turun/Hapus; **Simpan Cadangan** mengirim seluruh urutan (ganti utuh) |
| Petugas IGD membuka **Pemanggilan On Call** (atau tautan **Log Panggilan** di baris) | Pilih penugasan (bawaan: Siaga Aktif); panel catatan panggilan menampilkan status penugasan dan urutan cadangan |
| **Catat Panggilan** | Petugas yang dipanggil terisi otomatis (urutan terkecil yang belum dipanggil), unit pemanggil, jam panggil, alasan + peringatan "Jangan menuliskan nama atau No. RM pasien." |
| Arif tidak menjawab | Tombol **Kedaluwarsa** nonaktif dengan teks "Dapat ditandai kedaluwarsa mulai 02.20 WIB (batas jawab 10 menit)"; menyala sendiri begitu batas lewat |
| Ditandai kedaluwarsa | Peringatan "Panggil cadangan 1: dr. Bima … — telepon dinas …" dan tombol **Catat Panggilan ke Cadangan** (terisi dr. Bima) |
| dr. Bima **Tidak Bisa** | Alasan wajib (tombol simpan nonaktif sampai diisi) → peringatan cadangan 2 |
| Gilang juga tidak bisa | "Cadangan habis — Hubungi Kepala Unit pemilik jadwal siaga" |
| Arif dipanggil lagi, **Bersedia** lalu **Tiba** | Status Diterima → Selesai dengan menit respons; status penugasan tetap Siaga Aktif |

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/lib/services/hr/on-call-service.js` | 8 fungsi: `getOnCallBackups`, `setOnCallBackups` (PUT `{ items }`), `getOnCallCalls`, `createOnCallCall`, `accept`/`decline`/`expire`/`completeOnCallCall` |
| `src/utils/hr/scheduling/on-call-call-utils.js` (baru) | Aturan murni: urutan cadangan, `validateBackupRows` (VR-PK-08), `backupCandidateOptions`, pilihan yang boleh dipanggil (VR-PK-09), usulan berikutnya, `callActionState` (aksi per status, Kedaluwarsa dari `answerDeadlineAt`), `msUntilExpireAllowed`, validasi dan body formulir (VR-PK-11/12, `rowVersion`), `describeNextStep` (cadangan berikutnya/habis), parameter `assignmentId` |
| `src/components/view/hr/scheduling/on-call-calls-view.jsx` (baru) + `src/app/hr/scheduling/on-call/calls/page.jsx` (baru) | Layar Pemanggilan On Call; galat server (`409` diubah petugas lain, `422`) tampil di dialog dan catatan dimuat ulang |
| `src/components/view/hr/scheduling/modals/OnCallBackupsModal.jsx` (baru) | Modal cadangan; baca-saja tanpa `ManageBackup` |
| `src/components/view/hr/scheduling/on-call-scheduling-view.jsx` | Tombol **Cadangan** dan tautan **Log Panggilan** per baris; petunjuk `?tab=backups`; tombol lama diberi nama jelas "Catat Panggilan & Tiba" (tetap memakai `call-in`, hak `Update`) |
| `src/utils/hr/shared/hr-menu-route-params.js` | `readOnCallParams` membaca `tab=backups` (`focusBackups`), `ON_CALL_BACKUP_HINT` |
| `src/utils/menu-sidebar/menu-items.jsx` | Entri M05 "Petugas Siaga" dan "Pemanggilan On Call" (`OnCallAssignment : Read`) |
| `tests/unit/hr-on-call-call-utils.test.mjs` (baru) | 13 uji (termasuk URL/metode service) |
| `tests/unit/hr-menu-route-params.test.mjs`, `hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu*.spec.mjs` | Angka dan daftar disesuaikan: 53 entri tampil (sebelumnya 51), 5 menunggu layar (sebelumnya 7), total entri SDM 233 |

Gerbang tombol: `useStrictPermissions` — `Read` (lihat), `ManageBackup` (ubah cadangan), `RecordCall` (catat dan jawab). Label status dari `callStatusLabel` server (desain 31.3 butir 1). Base component: `ConfirmModal`, `DataTable`, `DataFilter`, `BaseSelectField`, `BaseDateTimeField`, `BaseTextAreaField`, `HrResourceField`, `HrPanel`, `HrInfoGrid`, `StatusBadge`, `ToastStack`, `InformationAlert`.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Uji unit `hr-on-call-call-utils` | 13/13 | `PASS` |
| Uji menu/parameter terkait | `hr-menu-route-params` 10/10, `hr-scheduling-attendance-menu` 9/9, `hr-master-data-sidebar-grouping` 16/16 | `PASS` |
| Suite unit penuh | 158 gagal dari 5.883 = baseline (seluruhnya modul lain). Putaran pertama 160: dua uji `HR-13`/`HR-16` mengunci 231 entri SDM; diperbarui ke 233 | `PASS` |
| ESLint seluruh berkas yang disentuh | 0 galat, 0 peringatan | `PASS` |
| `npm run build` | Lulus 2× (4 m 14 d, 3 m 6 d sesudah perbaikan terakhir); rute `/hr/scheduling/on-call/calls` terbentuk | `PASS` |
| E2E `hr-scheduling-attendance-menu.spec.mjs` (API tiruan, dev 3710) | 4/4 (53 entri unik, 5 tanpa layar tidak tampil) | `PASS` |
| E2E `hr-scheduling-attendance-menu-reach.spec.mjs` | 2/2 (3,8 menit): desktop 53 entri diklik dari sidebar, masing-masing satu penanda aktif; ponsel setiap alamat terbuka tanpa galat dan tanpa melebar | `PASS` |
| Browser data asli — menu Petugas Siaga | Penanda aktif "Petugas Siaga", petunjuk cadangan tampil; penugasan uji dikonfirmasi dan diaktifkan dari layar | `PASS` |
| Browser — Cadangan | Pilihan = petugas roster (dr. Bima, Gilang; tanpa siaga utama); Simpan nonaktif sebelum ada perubahan; urutan ditukar; PUT `{ items: [{1, dr. Bima}, {2, Gilang}] }`; dibuka ulang tetap sama | `PASS` (`VR-PK-08`) |
| Browser — Log Panggilan | Tautan membuka `/hr/scheduling/on-call/calls?assignmentId=…` dengan penugasan terpilih | `PASS` |
| `AT-HRD-PK-16` | Panggilan Arif 15 menit lalu: Kedaluwarsa aktif → "Panggil cadangan 1: dr. Bima … — telepon dinas …" | `PASS` |
| AC kartu (Kedaluwarsa nonaktif) | Panggilan dr. Bima "sekarang": tombol nonaktif + "Dapat ditandai kedaluwarsa mulai 11.11 WIB (batas jawab 10 menit)"; peringatan privasi pasien pada alasan | `PASS` |
| `VR-PK-11` | Tidak Bisa tanpa alasan → Simpan nonaktif; dengan alasan → cadangan 2 | `PASS` |
| `AT-HRD-PK-17` | Gilang tidak bisa → "Cadangan habis — Hubungi Kepala Unit pemilik jadwal siaga"; tombol panggil cadangan hilang | `PASS` |
| `AT-HRD-PK-15` | Arif dipanggil lagi → Bersedia → Tiba: Diterima lalu Selesai, menit respons tampil; status penugasan tetap Siaga Aktif | `PASS` |
| Ponsel 390 × 844 | Layar panggilan dan dialog catat panggilan, lebar 375 px | `PASS` |

Bukti tangkapan layar dan skrip (`uat317.mjs`) di scratchpad sesi (`uat471/bukti317/`), tidak masuk repository karena menulis ke devYoga.

### Acceptance criteria kartu

| AC | Status |
| --- | --- |
| Peringatan "jangan tulis nama/No. RM pasien" | ✅ pada alasan panggilan dan alasan tidak bisa |
| Tombol kedaluwarsa nonaktif sebelum batas jawab | ✅ (dengan `BE-HRD-472`) |
| Verifikasi `AT-HRD-PK-15` s.d. `-17` di browser | ✅ |

## 5. Data uji dan pembersihan

| Data | Keadaan akhir |
| --- | --- |
| Penugasan siaga Arif Maulana, periode `UJI-A52-417`, jenis `UJI-JAGA`, catatan "UJI-A52-317 FE-HRD-317" (dibuat lewat API, dikonfirmasi dan diaktifkan lewat layar) | **Completed** lewat API sesudah uji (tidak lagi muncul di integrasi dokter siaga aktif Lab) |
| Cadangan 1 dr. Bima, 2 Gilang | Tetap pada penugasan uji |
| Empat catatan panggilan (Kedaluwarsa, Ditolak, Ditolak, Selesai) | Tetap |

Akun superadmin; tidak ada perubahan hak akses jabatan.

## 6. Temuan

| ID | Temuan | Dampak | Tindak lanjut |
| --- | --- | --- | --- |
| F1 | `SCHEDULING_STAFF_SELECT_RESOURCE` (`workforce-core/position-assignments`) mengembalikan 0 data di devYoga | Formulir "Jadwalkan Siaga" yang sudah ada tidak dapat memilih petugas pada data ini | Di luar kartu; modal cadangan memakai petugas periode roster |
| F2 | Hak `OnCallAssignment : ManageBackup` dan `RecordCall` belum diberikan ke jabatan mana pun (`BE-HRD-352`) | Non-superadmin hanya melihat (tanpa tombol ubah/catat) | Daftar periksa Admin Sistem |
| F3 | Unit pemanggil memakai pilihan `organization-units/options` | Peran tanpa hak baca unit organisasi tidak dapat memilih unit | Dicatat untuk uji peran non-superadmin di `FE-HRD-323` |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berkas berubah/baru seperti bagian 3 |
| Perubahan sampingan | `NONE` — keluaran Playwright ke scratchpad |
| Lanjutan | `FE-HRD-323` (verifikasi browser POST-MVP) mencakup layar ini bersama `FE-HRD-318` s.d. `322` |
