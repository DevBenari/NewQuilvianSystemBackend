# Laporan Perubahan Frontend — `FE-HRD-320`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-320` |
| Judul | Gangguan mesin dan pilihan kejadian pada koreksi (`POST-MVP`) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-118` |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 31 (A52), kartu `FE-HRD-320` |
| Trace | `FR-PK-028`, `FR-PK-029`; `HRD-DEC-202`, `HRD-ASM-77`; `VR-PK-20` s.d. `VR-PK-22`; `INV-A52-07`; desain `03` 36.2 (M07) |
| Contract version | `v26` — Attendance Device Incident (`GET /`, `POST /`, `POST /{id}/cancel`) dan Self Services Attendance Correction (Diubah: `device-incident-options`, `DeviceIncidentId`, `submit`, `evidence`); tanpa perubahan kontrak |
| Dependency | `FE-HRD-306` ✅, `BE-HRD-356` ✅ (`BE-HRD-FIX-002` ✅) |
| Klasifikasi | `MEDIUM` — satu layar baru, formulir koreksi ESS dibenahi, entri menu, utilitas murni + uji |
| Task mode | `FRONTEND` (instruksi pengguna 2 Desember 2026: "lanjutkan" sesudah `FE-HRD-319`) |
| Lingkungan uji | Backend lokal `https://localhost:7184` (devYoga; proses milik sesi lain yang sedang berjalan, origin CORS bawaan `http://localhost:3000`); frontend dev `http://localhost:3000`; login sungguhan superadmin (peran Admin HRD) dan Gilang Mahendra (pegawai); Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — acceptance criteria kartu terpenuhi di browser dengan data asli; data uji dibersihkan |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Layar `/hr/attendance/device-incidents` | Belum ada; entri menu M07 "Kegagalan Perangkat" disembunyikan |
| Formulir koreksi ESS (`attendance-correction-employee-view.jsx`) | Tidak dapat dipakai: tidak mengirim `AttendanceDailyId` (wajib), jam WIB dikirim berakhiran `Z` (bergeser 7 jam), jam kosong tetap dikirim dengan nilai bawaan 08.00/17.00, draf tidak pernah diajukan (`submit`), unggah bukti belum ada |
| Daftar riwayat koreksi ESS | Status tampil "Warning"/"Info" (prop `customLabel` tidak dikenal `StatusBadge`); footer "0 dari 0 data" walau ada baris (respons memakai `totalData`/`totalPage`) |
| Data devYoga | Mesin `UJI-A52-GDB-01` s.d. `-03` dan `-316`; rekap harian Gilang 1 Des 2026 (tanpa scan masuk, belum dikunci); **tidak ada** definisi workflow `ATTENDANCE_CORRECTION` aktif, sehingga koreksi tidak dapat diajukan |
| Celah kontrak | Tidak ada |

## 2. Proses bisnis dari sisi pengguna

Mesin absen Gedung B mati listrik 1 Desember 2026 pukul 06.30–09.00 WIB. Gilang tidak dapat scan masuk pukul 06.50.

| Langkah | Yang terjadi di layar |
| --- | --- |
| Admin HRD: Penjadwalan & Kehadiran → Koreksi Presensi → **Kegagalan Perangkat** | Daftar kejadian (penyaring mesin dan status): mesin + kode, rentang WIB, uraian, jumlah koreksi yang merujuk, status, pencatat |
| **Catat Gangguan** | Mesin, Tanggal/Jam Mulai, Tanggal/Jam Selesai (WIB), Uraian. Jam selesai tidak sesudah jam mulai → "Jam selesai gangguan harus sesudah jam mulai." tanpa permintaan ke server |
| Simpan | Kejadian Aktif tercatat; tidak ada scan yang dibuat (log mesin tetap) |
| **Batalkan** (salah catat) | Tombol konfirmasi nonaktif sampai alasan diisi; sesudahnya status "Dibatalkan" dengan alasan |
| Gilang: Koreksi Presensi → **Ajukan Koreksi Presensi** | Jenis "Lupa absen", tanggal 1 Des; pilihan "Kejadian Gangguan Mesin (opsional)" menampilkan kejadian Aktif pada tanggal itu |
| Jam masuk 09.30 + kejadian dipilih | Peringatan "Ada jam di luar rentang gangguan: lampiran wajib disertakan."; Kirim tanpa berkas → "Jam di luar rentang gangguan wajib disertai lampiran." tanpa permintaan ke server |
| Jam masuk 06.50 | Alert hijau "Semua jam berada di dalam rentang gangguan: lampiran tidak wajib."; Kirim → draf dibuat, langsung diajukan; toast "Koreksi presensi diajukan dan menunggu keputusan atasan." |
| Riwayat | Baris "Dalam Peninjauan"; footer "Menampilkan 1 sampai 1 dari 1 data" |
| Admin HRD | Baris kejadian menampilkan 1 koreksi merujuk |

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/attendance/device-incident-utils.js` (baru) | Validasi kejadian (wajib, uraian ≤ 500, VR-PK-20), body kejadian (jam WIB tanpa zona), alasan batal, `canCancelIncident`, query, `formatIncidentRange` (WIB); formulir koreksi: `toRequestedDateTime` (`+07:00`), `buildCorrectionDetails` (hanya jam yang diisi), `evidenceRequirement` (`none`/`exempt`/`required`, HRD-ASM-77/VR-PK-22), `validateEvidenceFile` (20 MB, ekstensi bawaan), `validateCorrectionForm`, `buildCorrectionPayload`, `findDailyForDate`, `toIncidentOptions`, `correctionStatusView` (label status = `RequestStatusOptions` backend) |
| `src/components/view/hr/attendance/device-incidents-view.jsx` (baru) + `src/app/hr/attendance/device-incidents/page.jsx` (baru) | Layar Kegagalan Perangkat; gerbang `AttendanceDeviceIncident : Read/Create/Cancel` |
| `src/components/view/self-services/human-resource/attendance-correction/attendance-correction-employee-view.jsx` | Formulir dibenahi: rekap harian dicari dari tanggal, jam WIB `+07:00`, pilihan kejadian (`device-incident-options`, dibuang saat tanggal berganti), status lampiran, unggah bukti, `submit` sesudah draf; galat server tampil di formulir (draf yang sudah tersimpan disebut nomornya). Daftar: label status Indonesia, jumlah data dari `totalData`/`totalPage` |
| `src/lib/services/hr/attendance-management-service.js` | `getDeviceIncidents`, `createDeviceIncident`, `cancelDeviceIncident` |
| `src/lib/services/hr/employee-self-service.js` | `getMyDeviceIncidentOptions`, `submitAttendanceCorrection`, `uploadAttendanceCorrectionEvidence` |
| `src/utils/menu-sidebar/menu-items.jsx` | Entri M07 "Kegagalan Perangkat" (`AttendanceDeviceIncident : Read`) |
| `tests/unit/hr-device-incident-utils.test.mjs` (baru) | 8 uji termasuk URL/metode service |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu*.spec.mjs` | 56 entri tampil, 2 menunggu layar (`FE-HRD-322`), total entri SDM 236; izin tiruan spec + `AttendanceDeviceIncident : Read`. Harapan alias `/finance/purchasing/goods-receipts` yang sudah usang sesudah merge hulu dilepas dari daftar uji menu |

Base component: `ConfirmModal`, `DataTable`, `DataFilter`, `FilterSelect`, `ResourceFilterSelect`, `HrResourceField`, `BaseDateField`, `BaseTimeField`, `BaseSelectField`, `BaseTextAreaField`, `BaseFormControl`, `StatusBadge`, `ToastStack`, `InformationAlert`; hook `useHrRemoteData`.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Uji unit `hr-device-incident-utils` | 8/8 | `PASS` |
| Kontrol negatif (4 mutasi pada aturan kejadian/lampiran) | 4/4 tertangkap; berkas dipulihkan | `PASS` |
| Uji menu terkait | `hr-scheduling-attendance-menu`, `hr-master-data-sidebar-grouping` lulus | `PASS` |
| Suite unit penuh | 159 gagal dari 6.083. Dibanding run `FE-HRD-319` (158/5.898) satu kegagalan baru: `logistics-procurement-inspection.test.mjs` "menu: Logistik mengarah ke route baru…" — uji masuk lewat merge `26456d4e2` (13.27) tanpa entri menu `healthServicesLogisticsReceivingProcurementInspection`; bukan dari task ini | `PASS` (tanpa kegagalan dari task ini) |
| ESLint berkas yang disentuh | 0 galat; 1 peringatan lama (`set-state-in-effect` pada efek `loadData` yang sudah ada) | `PASS` |
| `npm run build` | Lulus (server FE dimatikan lebih dulu); rute `/hr/attendance/device-incidents` terbentuk | `PASS` |
| E2E menu | `hr-scheduling-attendance-menu.spec.mjs` 4/4; `hr-scheduling-attendance-menu-reach.spec.mjs` 2/2 (56 entri) | `PASS` |
| Browser — VR-PK-20 | Pesan di formulir, 0 permintaan tulis | `PASS` |
| Browser — catat gangguan 1 Des 06.30–09.00 | Berhasil; body `startAt 2026-12-01T06:30:00`, DB `2026-11-30T23:30Z`–`2026-12-01T02:00Z`; log mesin 86 → 86 | `PASS` (`AT-HRD-PK-36`, `INV-A52-07`) |
| Browser — catat lalu batalkan | Tombol nonaktif tanpa alasan; dengan alasan → Dibatalkan | `PASS` |
| Browser — ESS 09.30 di luar rentang | Peringatan + galat lampiran, 0 permintaan tulis | `PASS` (VR-PK-22 di layar; penolakan server dibuktikan di `BE-HRD-356`) |
| Browser — ESS 06.50 di dalam rentang | `POST` draf (`attendanceDailyId`, `deviceIncidentId`, `FirstCheckInAt 2026-12-01T06:50:00+07:00`) lalu `submit`; DB `UnderReview`, merujuk kejadian, tanpa lampiran, workflow `InProgress` | `PASS` (AC kartu, `AT-HRD-PK-35`) |
| Browser — riwayat ESS | "Dalam Peninjauan"; "Menampilkan 1 sampai 1 dari 1 data" | `PASS` |
| Browser — kejadian dirujuk | Kolom koreksi merujuk = 1 | `PASS` |
| Ponsel 390 × 844 | Daftar dan formulir kejadian, lebar 375 px | `PASS` |

## 5. Data uji

Persetujuan pengguna 2 Desember 2026: definisi workflow sementara dibuat lalu dibersihkan.

| Data | Keadaan akhir |
| --- | --- |
| Definisi workflow `ATTENDANCE_CORRECTION` "UJI-A52-320" (1 langkah, penyetuju superadmin) | Dibuat dan diaktifkan lewat API; sesudah uji dinonaktifkan lewat API lalu langkah dan definisi dihapus lunak |
| Hak `MyAttendanceCorrection` jabatan Gilang | Ditambah 6 aksi sementara; dipulihkan identik (35 izin) |
| Koreksi `ACR-20261202064853-F4B8A2D3` | Ditarik lewat ESS (koreksi + workflow dibatalkan), lalu koreksi, detail, dan instance workflow dihapus lunak |
| Kejadian "UJI-A52-320 mesin mati listrik" dan "…salah catat" | Dihapus lunak; nol kejadian/koreksi/instance uji tersisa; log mesin 86 (tidak berubah) |

Rekap harian Gilang 1 Desember tidak berubah (koreksi tidak pernah disetujui).

## 6. Temuan

| ID | Temuan | Tindak lanjut |
| --- | --- | --- |
| F1 | devYoga tidak punya definisi workflow `ATTENDANCE_CORRECTION` aktif; tanpa itu koreksi ESS tidak dapat diajukan | Daftar periksa Admin Sistem sebelum UAT |
| F2 | Hak `AttendanceDeviceIncident` belum diberikan ke jabatan mana pun (`BE-HRD-356`) | Daftar periksa Admin Sistem |
| F3 | Formulir dan daftar koreksi ESS lama tidak berfungsi (bagian 1) | Diperbaiki di task ini karena kartu memakai formulir itu sebagai titik reuse |
| F4 | Uji `logistics-procurement-inspection` gagal sesudah merge `26456d4e2` (entri menu Logistik tidak ada) | Milik modul Logistik; tidak disentuh |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berkas seperti bagian 3 |
| Lingkungan | Server backend 7184 milik sesi lain tidak dihentikan; frontend dev dijalankan di port 3000 (origin yang diizinkan backend itu) |
| Lanjutan | `FE-HRD-322` (Realisasi Jadwal, 2 entri menu terakhir); `FE-HRD-323` mencakup layar ini dalam verifikasi gabungan |
