# PLAN-REPAIR-027 — Koreksi Presensi: unggah bukti gagal, draf tersangkut, dan alur "Lengkapi" dari banner

| Field | Nilai |
| --- | --- |
| Tanggal | 9 Desember 2026 |
| Modul | Human Resource — Layanan Mandiri Koreksi Presensi & Absensi Karyawan |
| Ditemukan saat | Laporan pengguna: akun Novi Ariyanti mengajukan koreksi 08 Des 2026 dari banner "Rekap presensi belum lengkap" → 409 "Masih terdapat attendance correction aktif untuk attendance daily tersebut." |
| Planning asal | — (lanjutan [PLAN-REPAIR-026](plan-repair-026-rekap-presensi-palsu-dan-jadwal-trial.md): banner hanya untuk rekap Belum Lengkap yang nyata) |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev |
| Status | Selesai, lulus uji ulang 9 Desember 2026 — disetujui pengguna ("langsung perbaiki dan kerjakan semua ya sampai tuntas"); belum di-commit |
| Alur | Laporan → Analisis → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Unggah bukti koreksi gagal 500 ("file is being used by another process") | P0 | `WorkflowFileStorageService.SaveAsync`: tutup berkas sementara sebelum dipindahkan | ✅ |
| M2 | Draf yang gagal diajukan memblokir pengajuan ulang (409) dan tidak bisa dilanjutkan/dihapus | P0 | Formulir melanjutkan draf yang ada (ubah → bukti → ajukan); riwayat diberi aksi Lanjutkan / Hapus draf / Batalkan | ✅ |
| M3 | Banner tidak membawa tanggal; pegawai mengisi semua dari nol | P1 | Banner per tanggal dengan tombol "Lengkapi" (atau status pengajuan) yang membuka formulir terisi | ✅ |
| M4 | Formulir menanyakan hal yang sudah diketahui sistem | P1 | Ringkasan hari (jadwal, jam tercatat); jam yang hilang terisi dari jadwal; jenis koreksi otomatis; alasan pilihan singkat; kejadian gangguan hanya bila ada; bukti ditandai opsional | ✅ |
| M5 | "Aksi absensi belum dapat dilakukan saat ini" tanpa keterangan | P2 | Tampilkan jam Absen Pulang dibuka (`checkOutAvailableAt`) | ✅ |
| M6 | "Status Kehadiran: Late" (kode mentah) | P3 | Label Indonesia ("Terlambat", dst.) | ✅ |

## 2. Rincian

### M1 — Unggah bukti selalu gagal di server Windows

- **Bukti:** `logs/quilvian-backend-20261209.json` 14.01.53 —
  `POST …/attendance-corrections/{id}/evidence => 500`,
  `IOException: The process cannot access the file because it is being used by another process` di
  `WorkflowFileStorageService.SaveAsync` baris 158 (`File.Move`). Dua belas hari log terakhir: 0 unggahan berhasil.
- **Penyebab** (masalah lama sejak `645f5f80`, Juli 2026): `outputStream` (`FileShare.None`) dideklarasikan
  `await using var` di blok yang sama dengan `File.Move`, sehingga baru ditutup sesudah pemindahan. Windows menolak
  memindahkan berkas yang masih terbuka; Linux mengizinkan, karena itu tidak terlihat di server Linux.
- **Dampak:** semua pemakai `WorkflowFileStorageService` — bukti Koreksi Presensi, lampiran Cuti (mis. surat dokter),
  lampiran & komentar Workflow, bukti transaksi Finance.
- **Perbaikan:** tulis dan tutup berkas sementara di blok `await using (…) { … }` tersendiri, baru `File.Move`.
- **Uji:** uji unit `SaveAsync` pada sistem berkas nyata (folder sementara) — berkas tersimpan, `.tmp` tidak tersisa.

### M2 — Draf tersangkut

- **Bukti:** `ACR-20261209070153-9634A5DE` (Draft, 2 detail) dibuat 14.01.53 pada percobaan pertama; percobaan kedua
  14.02.03 → 409. Formulir selalu membuat draf baru
  (`attendance-correction-employee-view.jsx:193`); backend menganggap Draft sebagai pengajuan aktif
  (`AttendanceCorrectionService.cs:37-45`, 283-296); riwayat tidak punya aksi, padahal backend sudah menyediakan
  `PUT {id}`, `POST {id}/submit`, `POST {id}/cancel`, `DELETE {id}`.
- **Perbaikan (frontend, tanpa ubah kontrak backend):**
  1. Saat tanggal dipilih, formulir mencari pengajuan aktif untuk rekap hari itu (`GET …?attendanceDailyId=`).
     Draf / Perlu revisi → formulir memuat isinya ("Melanjutkan draf …") dan kirim memakai `PUT` lalu bukti lalu ajukan.
     Diajukan / Dalam peninjauan / Disetujui → formulir menampilkan status pengajuan itu, tombol kirim nonaktif.
  2. Bila langkah bukti atau ajukan gagal, ID draf disimpan sehingga "Kirim" berikutnya melanjutkan draf yang sama.
  3. Kolom Aksi di riwayat: Lanjutkan (Draf, Perlu revisi), Hapus draf (Draf), Batalkan (Diajukan, Dalam peninjauan;
     dengan alasan).

### M3–M4 — Alur "Lengkapi"

- Banner menampilkan satu baris per tanggal Belum Lengkap: tanggal, yang tercatat ("Masuk 16.03 · Pulang tidak
  tercatat"), lalu tombol **Lengkapi** — atau status pengajuan yang sudah ada ("Draf belum terkirim · Lanjutkan",
  "Menunggu persetujuan").
- Tombol membuka Koreksi Presensi dengan `?date=YYYY-MM-DD`; formulir terbuka dengan tanggal terkunci.
- Formulir: ringkasan hari (jadwal + jam tercatat); jenis koreksi otomatis (ada jam kosong → "Lupa absen");
  jam yang hilang terisi dari jadwal dan tetap bisa diubah; jam yang sudah tercatat dikosongkan dengan petunjuk
  "isi hanya bila jam ini juga salah"; alasan berupa pilihan singkat ("Lupa absen pulang", "Lupa absen masuk",
  "Mesin/aplikasi absen bermasalah", "Bertugas di luar lokasi absen", "Lainnya") plus catatan; pilihan kejadian
  gangguan hanya tampil bila ada gangguan tercatat pada tanggal itu; bukti "opsional".
- **Catatan lampiran:** backend tidak menegakkan setelan `RequireAttachmentForCorrection` (hanya disimpan);
  lampiran wajib hanya bila kejadian gangguan dipilih dan jam di luar rentangnya (VR-PK-22) atau alasan master
  mewajibkannya (`ValidateSubmissionEvidenceAsync`). Formulir mengikuti perilaku server ini. Celah terhadap
  HRD-DEC-202 butir 4 dicatat, tidak diubah.

### M5–M6 — Layar Absensi Karyawan

- `attendance-employee-view.jsx:389`: pesan umum diganti "Absen Pulang dibuka pukul HH.mm sesuai jadwal" bila
  sudah absen masuk dan `checkOutAvailableAt` dikirim server.
- `attendance-employee-view.jsx:226`: kode status harian ditampilkan dengan label Indonesia.

---

## 3. Uji ulang (9 Desember 2026)

Backend :7184 di-restart dari `%TEMP%\qbe-att-1209e` (memuat perbaikan M1); frontend `next dev` :3000. Uji browser
memakai akun Novi; semua tulis dicegat (mock), sehingga draf `ACR-20261209070153-9634A5DE` tetap ada untuk dilanjutkan
Novi sendiri.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1209e` | 0 error | 0 error (66 menit; berbagi CPU dengan build frontend) |
| 2 | QBE `-Mode Strict` (`WorkflowFileStorageService.cs`, uji baru) | 0 temuan | PASS |
| 3 | Uji baru `WorkflowFileStorageServiceTests` pada sistem berkas nyata (Windows) | Berkas tersimpan, `.tmp` tidak tersisa | PASS. Uji yang sama terhadap kode lama (`c6367087`) **gagal** dengan `IOException … being used by another process`, jadi uji ini benar menangkap bug M1 |
| 4 | Seluruh proyek uji HR (scratch) | Tanpa kegagalan baru | 590/598 PASS; 8 FAIL = masalah lama yang sama (PLAN-REPAIR-026 bagian 7) |
| 5 | ESLint 8 berkas frontend (sumber + uji) | 0 error; peringatan tidak bertambah | 0 error; 1 peringatan `set-state-in-effect` di `loadData` (sudah ada di HEAD); peringatan baru dari efek tanggal sudah dihilangkan |
| 6 | Pemeriksa CSS 3 JSX | 0 temuan di baris baru | View koreksi & banner 0; `attendance-employee-view.jsx:157` temuan lama (kelas dinamis `attendance-state-${tone}`, ada di HEAD) |
| 7 | Uji unit frontend baru + terkait | PASS | `hr-attendance-correction-self-service-utils` + `hr-menu-route-params` 20/20 |
| 8 | Seluruh uji unit frontend dibanding HEAD `25b407385` | Tidak ada yang gagal sekarang tetapi lulus di HEAD | Sekarang 169 gagal / HEAD 249. 2 "calon regresi" (tender, BPJS) berstatus SKIP di salinan HEAD karena folder backend tidak ikut — bukan akibat perubahan ini |
| 9 | `npm run build` frontend | Compiled successfully | ✓ Compiled successfully (2,4 menit), exit 0 |
| 10 | Browser `att-1209-08-uji-koreksi.mjs` (9 kasus) | Semua PASS | **9/9 PASS**: banner 08 Des "Masuk 16.03 · Pulang tidak tercatat" + "Draf Belum Terkirim" + Lanjutkan; "Terlambat" dan "Absen Pulang dibuka pukul 17.00 sesuai jadwal."; Lanjutkan → "Lengkapi Presensi" terkunci 8 Des dengan ringkasan hari dan draf termuat; kirim draf = `PUT /{id}` + `POST /{id}/submit` tanpa membuat draf baru; toast sukses; formulir tanpa draf terisi jam pulang 17:00 dari jadwal dan alasan "Lupa absen pulang"; payload baru hanya `LastCheckOutAt 2026-12-08T17:00:00+07:00`, `MissingPunch`, "Lupa absen pulang"; riwayat Lanjutkan + Hapus draf; Hapus draf → konfirmasi → `DELETE /{id}` |
| 11 | Lebar ponsel 390 px (emulasi perangkat CDP): banner Absensi dan formulir Lengkapi | Tanpa elemen yang melebarkan layar | 2/2 LULUS, screenshot sudah dilihat (ringkasan hari dan baris banner tersusun ke bawah) |
| 12 | Log backend sesudah restart | 0 Error/Fatal | 0 |

Percobaan pertama K01/K05 gagal karena skrip (lencana ditampilkan berhuruf awal kapital; toast hilang sesudah 3,5 detik
sebelum diperiksa) dan sudah diperbaiki di skrip. Sesudah uji, petunjuk jam yang hilang dibedakan untuk draf
("Tidak tercatat — isi jam yang benar.") agar tidak menyebut "terisi dari jadwal" saat nilai berasal dari draf.

**Yang tidak diuji langsung:** unggah bukti sungguhan dan pengajuan sungguhan ke atasan (akan menulis data Novi);
keduanya dibuktikan lewat uji unit dan payload yang dicegat. Draf Novi `ACR-20261209070153-9634A5DE` sengaja tidak
disentuh: Novi cukup menekan **Lanjutkan** di banner, memilih alasan, lalu **Kirim ke Atasan**.

**Status: Selesai, lulus uji ulang 9 Desember 2026.** Belum di-commit:

- Backend: `WorkflowFileStorageService.cs`, `WorkflowFileStorageServiceTests.cs` (baru), dokumen ini.
- Frontend: `attendance-correction-employee-view.jsx`, `attendance-incomplete-punch-banner.jsx`,
  `attendance-employee-view.jsx`, `employee-self-service.js`, `hr-menu-route-params.js`,
  `attendance-correction-self-service-utils.js` (baru), `attendance-correction-self-service.module.css` (baru),
  `hr-attendance-correction-self-service-utils.test.mjs` (baru), `hr-menu-route-params.test.mjs`.
