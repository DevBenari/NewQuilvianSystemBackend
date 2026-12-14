# PLAN-REPAIR-038 — Uji ulang live perbaikan 033–037: serah terima tidak bisa dibuat/diselesaikan dan status Perubahan Data mundur

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Pemberhentian & Pensiun (Serah Terima Pekerjaan, Template Offboarding) dan Administrasi Kepegawaian (Perubahan Data) |
| Ditemukan saat | Uji ulang live PLAN-REPAIR-033 s.d. 037 (sebelumnya `VISUAL CHECK: NOT FEASIBLE`) |
| Planning asal | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) langkah S-12, S-30, S-37 |
| Repository terdampak | QuilvianSystemFrontendDev (M2–M4, M6, M7), NewQuilvianSystemBackend (M1, M5, M6). Tanpa migration |
| Status | Selesai dua putaran, lulus uji ulang live 14 Desember 2026 dan sudah di-commit; T1–T4 selesai di [PLAN-REPAIR-039](plan-repair-039-fast-track-mcu-kode-aturan-dan-pesan-dialog.md). M6 opsi A dan pemasangan izin disetujui pengguna 14 Desember 2026 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Perubahan Data: sesudah disetujui, data pegawai sudah berubah tetapi status tetap "Disetujui"; tombol "Terapkan ke Data Pegawai" muncul dan selalu gagal 409 | P1 | Sinkronisasi workflow tidak lagi memundurkan berkas yang sudah diterapkan; berkas yang terlanjur mundur pulih saat disinkronkan | ✅ |
| M2 | Serah Terima: daftar "Proses Pemisahan Pegawai" selalu kosong, berkas tidak bisa dibuat. Template Offboarding: "Jenis Pemberhentian" dan "Kategori Tugas" kosong | P0 | Opsi dikirim lewat prop `options` milik `BaseSelectField` | ✅ |
| M3 | Tambah Tugas serah terima gagal 400 bila penerima/tenggat tidak diisi | P0 | Teks kosong dikirim sebagai `null` | ✅ |
| M4 | Tombol Serahkan/Verifikasi tidak pernah muncul; status tampil "Inactive", target selesai "-", kartu Aktif 0; tugas tidak bisa dikembalikan untuk diperbaiki | P0 | Field layar disamakan dengan DTO; kartu membaca endpoint summary; modal verifikasi diberi pilihan hasil | ✅ |
| M5 | 2 test `RecruitmentJourneyWorkflowTests` gagal sesudah PLAN-REPAIR-037 | P2 | Test disesuaikan dengan aturan dua penyetuju berbeda (K-037-01) | ✅ |
| M6 | Berkas serah terima tidak bisa **diselesaikan**: 3 tugas standar tanpa penanggung jawab hanya boleh diserahkan pegawai yang keluar, padahal pegawai itu tidak punya layar untuk melakukannya | P0 | Opsi A: izin baru `SubmitAllTasks`, petugas SDM menyerahkan atas nama pegawai yang keluar dengan catatan wajib | ✅ |
| M7 | Butir template dengan batas waktu `0` (hari terakhir kerja) tersimpan `-2`; "+ Tambah Tugas" tampil di berkas yang sudah selesai; isi modal rata tengah | P3 | Nilai `0` dihormati; tombol disembunyikan; isi modal rata kiri | ✅ |

---

## 2. Rincian masalah

### M1 — Status Perubahan Data mundur dari "Diterapkan" ke "Disetujui"

- **Bukti:** EPC-RSMMC-20261211-0001 — `AppliedAt` 06:43:18.445Z, `UpdateDateTime` 06:43:18.763Z, status `Approved`, butir `Applied`, nomor telepon di `MstEmployee` sudah berubah. POST `apply` → 409 "Detail PhoneNumber belum berstatus Verified."
- **Penyebab:** `WorkflowManagement/Services/WorkflowReferenceLifecycleService.cs` `SynchronizeEmployeeProfileChangeAsync` memetakan workflow `Completed` menjadi `Approved` tanpa melihat `AppliedAt`. Layar baru (PLAN-REPAIR-034) memanggil sinkronisasi sesudah persetujuan, sehingga pemetaan ini menimpa hasil penerapan otomatis.
- **Perbaikan:** bila `AppliedAt` terisi dan workflow `Completed`, status sasaran adalah `Applied`.

### M2–M4 — Layar Serah Terima dan Template Offboarding

- **Penyebab:** layar ini belum pernah punya data sehingga kesalahannya tidak terlihat; lint dan build tetap lulus.
  - `handover-list-view.jsx` dan `offboarding-templates-view.jsx` menaruh opsi di `field.options`, yang tidak dibaca `BaseSelectField`.
  - `addHandoverTask` mengirim `""` untuk `Guid?` dan `DateTime?`.
  - Layar membaca `status`/`targetCompletionDate`, sedangkan DTO mengirim `checklistStatus`, `taskStatus`, dan `plannedCompletionDate`; status tugas dari backend adalah `Pending`/`Submitted`/`Completed`/`Returned`, bukan `Approved`/`Rejected`.
- **Contoh di rumah sakit:** perawat mengundurkan diri; SDM membuka berkas serah terima tetapi daftar pegawainya kosong.

### M6 — Siapa yang menyerahkan tugas standar

- **Bukti:** yudha (pemegang izin `SubmitTask`) ditolak 403 "Tugas serah terima hanya dapat diserahkan oleh penanggung jawab tugas tersebut."
- **Penyebab:** `OffboardingHandoverService.SubmitTaskAsync` (BE-HRD-365) mengharuskan penyerah = penanggung jawab, atau pegawai yang keluar bila tugas tanpa penanggung jawab. `BuildDefaultHandoverTasks` membuat tugas tanpa penanggung jawab, layanan mandiri tidak punya layar serah terima, dan endpoint-nya butuh izin administrasi.

| Opsi | Cara | Akibat |
| --- | --- | --- |
| **A (disarankan)** | Petugas SDM berizin khusus boleh menyerahkan **atas nama** pegawai yang keluar; tercatat siapa yang mencatat; verifikator tetap harus orang lain | Kecil (backend + izin Akses Role); pemisahan tugas tetap terjaga |
| B | Layar "Serah Terima Saya" di layanan mandiri pegawai | Paling tepat secara peran, tetapi layar dan endpoint baru |
| C | Tugas standar otomatis ditugaskan ke atasan langsung | Tanpa izin baru, tetapi atasan tidak bisa lagi menjadi verifikator |

**Keputusan pengguna 14 Desember 2026: opsi A.** Aturan yang diterapkan di `OffboardingHandoverService.SubmitTaskAsync`:

- Hanya tugas milik pegawai yang keluar (tanpa penanggung jawab, atau ditugaskan ke pegawai itu) yang boleh diserahkan atas namanya. Tugas milik orang lain tetap diserahkan orangnya sendiri.
- Petugas wajib punya izin `OffboardingHandoverAdministration : SubmitAllTasks` dan mengisi catatan (400 bila kosong).
- Nama petugas tersimpan di `CompletedByUserId`; layar menampilkan "Diserahkan … atas nama pegawai".
- Petugas itu tidak bisa memverifikasi tugas yang ia serahkan.
- Rincian berkas mengirim `canSubmit`, `submitOnBehalf`, dan `isSubmittedOnBehalf`, sehingga tombol Serahkan hanya tampil untuk yang berhak.

---

## 3. Uji ulang (14 Desember 2026, Chrome headed, data nyata DB dev)

| No | Kasus | Hasil |
| --- | --- | --- |
| 1 | 033 SK Mutasi Rani → Instalasi Rawat Jalan, jabatan tetap | PASS — SK-RSMMC-20261214-0001; penempatan jabatan ikut Rawat Jalan; yang lama ditutup 13 Des; Uraian Tugas menampilkan unit baru |
| 2 | 034 draf lama EPC-RSMMC-20261211-0001: ajukan (yudha) → verifikasi 2 butir → setujui (hartini) | Alur PASS, nomor telepon berubah; status akhir salah → M1. Sesudah M1: disinkronkan ulang → Diterapkan |
| 3 | 034 pengajuan baru atas nama Hadi → verifikasi → setujui | PASS — EPC-RSMMC-20261214-0001 langsung "Sedang diverifikasi"; sesudah disetujui berstatus Diterapkan dan tombol Terapkan tidak muncul lagi |
| 4 | 035 buka berkas serah terima Rani | PASS sesudah M2 — OFB-202612-0001, 3 tugas standar |
| 5 | 035 tugas ber-penanggung jawab: serahkan → kembalikan → serahkan ulang → verifikasi | PASS sesudah M3/M4 |
| 6 | 035/M6 yudha menyerahkan 4 tugas atas nama Rani → hartini verifikasi → selesai | PASS — tanpa catatan ditolak; OFB-202612-0001 Selesai 5/5; hartini (tanpa `SubmitAllTasks`) tidak melihat tombol Serahkan |
| 7 | 035 hartini membuat Template Offboarding + butir H-0, lalu menonaktifkan | PASS sesudah M2/M7 — TPL-OFB-UJI-1214 (Nonaktif) |
| 8 | 036 / S-12 Nyatakan Mandiri | PASS — tidak tampil untuk staf SDM; endang → Rani dan kepala instalasi farmasi → Wulan berstatus Siap Mandiri |
| 9 | 037-08, 09, 10, 11, 14, 15, 16, 17 | PASS 8/8. Butir 037 lain belum diuji live |
| 10 | Uji layanan backend (csproj scratch) | 32/32 PASS, termasuk 3 kasus `EmployeeProfileChangeWorkflowSyncTests` dan 6 `OffboardingHandoverOnBehalfTests`; `A52PermissionRegistryTests` juga lulus |
| 11 | ESLint / pemeriksa CSS dua berkas frontend | 0 error, 1 peringatan (sama dengan HEAD) / 0 temuan |
| 12 | `npm run build`; build backend cepat | Berhasil; 0 error |
| 13 | Ponsel 390 px: Serah Terima dan Template Offboarding | PASS — halaman tidak melebar |

## 4. Izin yang dipasang di DB dev (disetujui pengguna 14 Desember 2026)

Dipasang lewat Akses Role sebagai superadmin. Endpoint-nya menimpa seluruh izin jabatan, jadi izin lama dibaca dan digabung lebih dulu; tidak ada izin lama yang hilang. **Izin yang sama perlu dipasang di lingkungan lain saat go-live.**

| Jabatan | Izin ditambahkan | Jumlah izin |
| --- | --- | --- |
| Kepala Ruangan | `WorkforcePreceptorship`: Read, Manage | 45 → 47 |
| Kepala Instalasi Farmasi | `WorkforcePreceptorship`: Read, Manage | 35 → 37 |
| Kepala Bagian SDM | `OffboardingTemplate`: Read, Create, Update | 1068 → 1071 |
| Staf Administrasi Kepegawaian | `OffboardingHandoverAdministration`: SubmitAllTasks | 1023 → 1024 |

## 5. Putaran 2 — uji live 9 butir 037 yang tersisa (14 Desember 2026)

Alur nyata baru: REQ-000003 (2 kursi Perawat IGD) → JRQ-000003 → VAC-000003 → Bima fast-track dari Talent Pool → OFR-20261214-0001 → MCU-20261214-0001 → ONB-2026-000004 / CTR-2026-000004 → hadir (EMP-RSMMC-00064) → resign.

### 5.1 Hasil

| Butir 037 | Hasil live |
| --- | --- |
| 01 Nomor JRQ di form lowongan | PASS — "JRQ-000003 — Perawat IGD (Instalasi Gawat Darurat)" |
| 02 Teks teknis | PASS — 21 layar rekrutmen bersih. Pesan galat server belum (temuan T3) |
| 03 Dua penyetuju offer | PASS — tombol hilang untuk pembuat dan penyetuju tahap 1, server juga menolak 403; tersimpan nama lengkap dua orang berbeda |
| 04 Label MCU & pendampingan | PASS sesudah M9 |
| 05 Akhir PKWT | PASS — 14 Des 2026 s.d. 13 Des 2027 di DB dan layar |
| 06 Template onboarding | PASS sesudah M10 — label "Tenaga Kesehatan Preceptor"; dialog hapus dibuka lalu dibatalkan. Aturan hapus diuji di database sementara (2 test), **tidak dijalankan di DB dev** |
| 07 Sisa kursi & Batal Bergabung | PASS sesudah M8 — permintaan kedua diterima saat kursi pertama terisi, ketiga ditolak; pesan Batal Bergabung menyebut dua langkah |
| 12 Nomor tidak bocor | PASS — Surat Keterangan 00002 → 00003; PHK yang ditolak tidak memakan nomor SEP. Penggulungan nomor saat penyimpanan gagal belum dipaksa terjadi |
| 13 Nomor jalur resign | PASS — RES-202612-0001, SEP-202612-0006, OFB-202612-0002, EXC-202612-0002; 3 tugas serah terima terbentuk otomatis |

Tambahan: Catat Hadir Hari Pertama yang membuat data pegawai otomatis (PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING) terbukti live di jalur utamanya untuk pertama kali.

### 5.2 Perbaikan putaran 2

| No | Masalah | Penyebab | Perbaikan | Status |
| --- | --- | --- | --- | :---: |
| M8 | Formasi yang sebagian kursinya sudah terisi menolak permintaan rekrutmen baru walau layar menampilkan sisa kursi; form ubah memakai rumus lama | Perbaikan 037-07 mengeluarkan kursi terisi dari total, lalu mengurangkannya lagi lewat requisition-nya | `JobRequisitionService.CountRemainingExternalSeatsAsync` dipakai buat dan ubah, rumus sama dengan daftar formasi; 4 test | ✅ |
| M9 | Tahap 5 onboarding menampilkan `NotAssigned`, tahap 2 `Employee`; hasil MCU yang sama disebut "batasan" dan "catatan" | Nilai enum ditampilkan langsung; dua label untuk satu nilai | Memakai peta label yang sudah ada | ✅ |
| M10 | Dialog Hapus Template Onboarding tidak menyebut template mana dan syaratnya | `ConfirmModal` mengabaikan `message` bila punya isi lain | Penjelasan ditulis di isi dialog | ✅ |
| M11 | Berkas serah terima yang sudah ditutup masih bisa ditambah tugas lewat endpoint | Tidak ada pemeriksaan status | Ditolak 409 | ✅ |

### 5.3 Temuan baru (selesai di [PLAN-REPAIR-039](plan-repair-039-fast-track-mcu-kode-aturan-dan-pesan-dialog.md))

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| T1 | Penawaran dari fast-track Talent Pool tidak punya jenis & lama kontrak, dan layar rincian tidak punya tombol ubah | Draf kontrak tanpa jenis dan tanpa tanggal akhir | Tambah Jenis Kontrak, Durasi, dan Tanggal Masuk di form promosi |
| T2 | Hasil MCU "Laik dengan catatan" buntu: tidak ada konfirmasi SDM dan tidak bisa dicatat ulang di layar | Kandidat tidak bisa dilanjutkan maupun dikoreksi | Tombol "Konfirmasi SDM" dengan catatan penyesuaian tugas, lalu penawaran menjadi final |
| T3 | Sekitar 76 pesan galat server (Rekrutmen 29, Siklus Kepegawaian 45, Hubungan Kerja 2) memuat kode aturan, misalnya "(VR-REC-02)" | Membingungkan pengguna | Kode dibuang di satu tempat sebelum pesan dikirim |
| T4 | Sekitar 37 dialog modul SDM mengirim `message` yang tidak pernah tampil karena `ConfirmModal` mengabaikannya | Peringatan penting hilang, misalnya blokir massal STR kedaluwarsa | `ConfirmModal` menampilkan pesan yang dikirim eksplisit di atas isi dialog (komponen bersama semua modul) |

### 5.4 Pemeriksaan akhir

Backend 43/43 test lulus (csproj scratch, tanpa `A52PermissionRegistryTests` yang lulus di putaran 1) dan build 0 error; frontend ESLint 0 error, CSS 0 temuan, unit test terkait 26/26, `npm run build` berhasil.
