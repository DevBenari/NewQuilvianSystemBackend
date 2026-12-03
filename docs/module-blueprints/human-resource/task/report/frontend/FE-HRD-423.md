# Laporan Perubahan Frontend — `FE-HRD-423`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-423` |
| Judul | Setujui dan Tolak izin pulang cepat di layar HR Izin |
| Slice | `A52-B` / `MVP-77` · `EPIC HRD-133` (perbaikan temuan T2 dan T3 `FE-HRD-417`) |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 38, kartu `FE-HRD-423` |
| Trace | `FR-PK-035`; `HRD-DEC-252`, `HRD-DEC-256`; `UAT-PK-19`, `AT-HRD-PK-55` |
| Contract version | `v31` — approve/reject Izin Pulang Cepat, `VR-PK-36`, State 35.1, Permission `EarlyLeavePermission : Approve` / `Reject`; tanpa perubahan kontrak |
| Dependency | `BE-HRD-466` ✅ |
| Klasifikasi | `SMALL` — satu layar diperluas, satu utilitas murni baru + uji unit |
| Task mode | `FRONTEND` (keputusan pengguna 2 Desember 2026: tindak lanjut T1/T2 dibuatkan task lewat pass blueprint, "lanjutkan sampai selesai") |
| Lingkungan uji | Backend lokal `https://localhost:7184` (build `BE-HRD-471`, devYoga, Development, `Seeders__ContinueOnFailure=true`, origin CORS 3710/3711 lewat variabel lingkungan); frontend dev `http://localhost:3710` (`YogaV2` `d4c865ed4` + working tree); login sungguhan lewat halaman login (geofence), Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — 5/5 acceptance criteria terpenuhi dengan data asli devYoga, desktop dan ponsel |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Aksi keputusan | `/hr/attendance/early-leave` hanya daftar + modal "Riwayat Persetujuan". `approveEarlyLeavePermission`/`rejectEarlyLeavePermission` di service tidak dipakai layar mana pun (T2) |
| Status | Tampil mentah `Submitted`, `Approved`, `Cancelled` (T3) |
| Filter | "Menunggu" mengirim `status=Pending`; server memakai `Submitted`, jadi filter itu selalu kosong; `Cancelled` tidak bisa dipilih |

## 2. Proses bisnis dari sisi pengguna

Gilang (perawat ICU) mengajukan izin pulang cepat 26 November pukul 13.00 dari Layanan Mandiri. dr. Bima (Kepala Ruang) membuka Sumber Daya Manusia → Penjadwalan & Kehadiran → Izin.

| Langkah | Yang terjadi |
| --- | --- |
| dr. Bima melihat daftar | Baris Gilang berstatus "Diajukan" dengan tombol **Detail**, **Setujui**, **Tolak**. Baris "Disetujui", "Ditolak", "Dibatalkan" hanya punya Detail |
| dr. Bima menekan Tolak tanpa mengisi alasan | Dialog "Tolak Izin Pulang Cepat?" memuat pegawai, tanggal, jam izin, alasan pengajuan; menekan Tolak memunculkan "Alasan penolakan wajib diisi." dan tidak ada permintaan ke server |
| dr. Bima mengisi alasan lalu Tolak | Pesan "Izin pulang cepat Gilang Mahendra ditolak."; baris menjadi "Ditolak"; Detail memuat penyetuju dr. Bima, waktu keputusan, alasan penolakan |
| Gilang mengajukan ulang; dr. Bima menekan Setujui | Dialog "Setujui Izin Pulang Cepat?" dengan catatan opsional; body memuat `approverWorkforceProfileId` = profil sesi dr. Bima; pesan "Izin pulang cepat Gilang Mahendra disetujui."; baris "Disetujui"; rekap 26 Nov tertaut ke izin |
| dr. Bima mencoba menyetujui izinnya sendiri | Dialog tetap terbuka dengan pesan server "Anda tidak dapat memutuskan pengajuan Anda sendiri." (`403`); baris tetap "Diajukan" |

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/attendance/early-leave-decision-utils.js` (baru) | Status → label/badge (Diajukan, Disetujui, Ditolak, Dibatalkan — sama dengan ESS), pilihan filter bernilai status server, `canDecideEarlyLeave` (hanya `Submitted`), `validateRejectionReason` (wajib, ≤ 500), `buildApprovePayload`/`buildRejectPayload` (penyetuju = profil sesi; catatan kosong tidak dikirim), pesan berhasil |
| `src/components/view/hr/attendance/early-leave-permissions-view.jsx` | Tombol Setujui (`usePermission("EarlyLeavePermission", "Approve")`) dan Tolak (`"Reject"`) untuk baris `Submitted`; `ConfirmModal` keputusan dengan ringkasan pengajuan, catatan/alasan (`BaseTextAreaField`), galat server di dialog; muat ulang daftar dan `ToastStack` sesudah berhasil; status dan filter berlabel Indonesia; Detail menampilkan Status dan "Waktu Keputusan" |
| `tests/unit/hr-early-leave-decision-utils.test.mjs` (baru) | 5 uji (AC1, AC2, AC3, AC5, pesan) |

Penyetuju diambil dari `selectUserInfo().workforceProfileId` (pola layar Surat Tugas). Base component yang dipakai: `ConfirmModal`, `BaseTextAreaField`, `StatusBadge`, `ToastStack`, `InformationAlert`, `HrInfoGrid`. Line ending CRLF dipertahankan.

## 4. State yang ditangani di layar

| State | Penanganan |
| --- | --- |
| Izin sesi belum dimuat | `usePermission` menampilkan tombol (jaring pengaman bawaan); server tetap menolak `403` bila tidak berhak |
| Sedang mengirim | Tombol dialog `loading`, dialog tidak dapat ditutup |
| Galat server (`403`, `409`, `400`) | Pesan server di dialog, baris tidak berubah, daftar tidak dimuat ulang |
| Berhasil | Dialog tertutup, toast berhasil, daftar dimuat ulang |

## 5. Endpoint yang dikonsumsi

| Endpoint | Pemakaian |
| --- | --- |
| `GET …/attendance-management/early-leave-permissions` | Daftar (filter `status` bernilai server) |
| `POST …/early-leave-permissions/{id}/approve` | `{ approverWorkforceProfileId, approvalNote? }` |
| `POST …/early-leave-permissions/{id}/reject` | `{ approverWorkforceProfileId, rejectionReason }` |

## 6. Verifikasi

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Uji unit `hr-early-leave-decision-utils.test.mjs` | 5/5 lulus | `PASS` | `node --import ./tests/helpers/register.mjs --test …` |
| Kontrol negatif utilitas (4 mutasi: `canDecide` menerima selain `Submitted`, alasan kosong lolos, penyetuju dibuang, kunci filter `Pending`) | 4/4 tertangkap (masing-masing 1 uji gagal); berkas dipulihkan, 5/5 lulus | `PASS` | keluaran uji |
| ESLint tiga berkas | 0 galat, 0 peringatan | `PASS` | `npx eslint` |
| Build produksi | Lulus, 3 menit 8 detik (server BE/FE dimatikan lebih dulu); `git status` sesudah build tanpa berkas ter-track baru | `PASS` | `npm run build` (`febuild423.log` di scratchpad sesi) |
| Browser data asli — dr. Bima menolak tanpa lalu dengan alasan | Tombol hanya di baris Diajukan (1/1), baris Disetujui 0/0; tanpa alasan: pesan tampil, 0 permintaan `reject`; dengan alasan: toast, baris "Ditolak", DB `Rejected` + alasan + penyetuju dr. Bima | `PASS` (AC1, AC3) | `423a-hr-izin-aksi.png`, `423b-hr-izin-tolak-tanpa-alasan.png`, `423c-hr-izin-ditolak-detail.png` |
| Browser data asli — dr. Bima menyetujui izin Gilang 26 Nov 13.00 | Body `approverWorkforceProfileId` = profil dr. Bima; toast; baris "Disetujui"; DB `Approved`, rekap 26 Nov `EarlyLeavePermissionId` terisi | `PASS` (AC2, `UAT-PK-19`) | `423d-ess-izin-diajukan.png`, `423e-hr-izin-disetujui.png` |
| Browser data asli — dr. Bima menyetujui izinnya sendiri | Pesan `403` di dialog; baris dan DB tetap `Submitted` | `PASS` (AC4) | `423f-hr-izin-sendiri-403.png` |
| Filter "Diajukan" | Permintaan `status=Submitted`; hanya baris Diajukan tampil | `PASS` (AC5) | `423g-hr-izin-filter-diajukan.png` |
| Ponsel 390 × 844 | Lebar halaman 375 px (daftar dan dialog Tolak), tombol dan dialog terbaca | `PASS` | `423h-ponsel-hr-izin.png`, `423i-ponsel-dialog-tolak.png` |

Bukti tangkapan layar dan skrip ada di scratchpad sesi (`uat471/bukti/`), tidak masuk repository karena skrip menulis ke devYoga dan membutuhkan sandi.

### Acceptance criteria

| AC | Status |
| --- | --- |
| 1. Setujui/Tolak hanya di baris `Submitted` sesuai izin sesi | ✅ |
| 2. Setujui mengirim profil sesi; status "Disetujui" | ✅ |
| 3. Tolak tanpa alasan tidak terkirim; dengan alasan "Ditolak" dan alasan tampil di detail | ✅ |
| 4. Galat server tampil di dialog, baris tidak berubah (`403`) | ✅ |
| 5. Status dan filter berlabel Indonesia; "Diajukan" mengirim `Submitted` | ✅ |

## 7. Izin dan data uji

| Hal | Isi |
| --- | --- |
| Izin sementara | gilang: `MyEarlyLeavePermission` Read/Create/Cancel, `MyOfficialDuty` Read/Create/Cancel; dr. Bima: `EarlyLeavePermission` Read/Approve/Reject, `OfficialDutyRequest : Read`, `MyEarlyLeavePermission : Read`. Set dibackup sebelum diubah dan dikirim ulang identik sesudah uji (diperiksa: gilang 35, dr. Bima 48 butir — dr. Bima 46 saat `FE-HRD-417`, berubah di luar sesi ini) |
| Data uji baru (lewat layar) | Izin Gilang 26 Nov 13.00 "UJI-A52-471 tolak…" (Ditolak) dan "UJI-A52-471 PK-19…" (Disetujui); surat tugas `UJI-A52-471/ST/002` 3 Des (Dibatalkan) |
| Sandi | Diberikan pengguna, hanya lewat variabel lingkungan; tidak disimpan di berkas mana pun |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Temuan lain | Kolom "Jadwal / Tap Aktual" masih menulis "data belum tersedia" untuk tap aktual (as-is, di luar kartu). T4 `FE-HRD-417` (opsi pegawai `403` di layar Surat Tugas) di luar cakupan |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berubah: `early-leave-permissions-view.jsx`; baru: `early-leave-decision-utils.js`, `hr-early-leave-decision-utils.test.mjs` |
| Perubahan sampingan | `NONE` |
