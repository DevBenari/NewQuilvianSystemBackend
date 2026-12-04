# PLAN-REPAIR-023 — Panel Layanan Saya siap go-live (uji 3 Desember 2026)

| Field | Nilai |
| --- | --- |
| Tanggal | Kamis, 3 Desember 2026 |
| Modul | Sumber Daya Manusia › **Layanan Mandiri** — panel profil kanan "Layanan Saya" (32 butir, 9 kelompok) |
| Ditemukan saat | Permintaan pengguna "lakukan testing pada setiap menu yang ada di layanan mandiri SDM, posisi kanan sidebar, untuk kesiapan go-live dan digunakan client — jangan pakai akun super admin" |
| Akun uji | `novi.ariyanti` (Keperawatan / Perawat Rawat Inap — pegawai biasa), `yudha.hermawan` (Human Resource / Staf Adm. Kepegawaian), `hartini.sulistyowati` (Kepala Bagian SDM), `endang.purwanti` (Kepala Ruangan). `mira.safitri` tidak dipakai karena berperan SuperAdmin |
| Planning asal | [PLANNING_PEMINDAHAN_MENU_WORKSPACE_KE_SIDE_MENU_LAYANAN_MANDIRI.md](../PLANNING_PEMINDAHAN_MENU_WORKSPACE_KE_SIDE_MENU_LAYANAN_MANDIRI.md) |
| Repository terdampak | `NewQuilvianSystemBackend` (otorisasi + 3 controller) dan `QuilvianSystemFrontendDev` (konstanta panel, 4 view, 1 service, 2 unit test) |
| Keputusan pengguna (dialog 3 Des) | (1) hentikan backend `:7184` lama (build 14.27, sesi lain) dan jalankan build terbaru; (2) **hak layanan mandiri otomatis untuk setiap pegawai** (bukan diatur per jabatan); (3) menu **Dokumen & PIN disembunyikan** dari panel |
| Status | Diimplementasikan — menunggu uji ulang (bagian 3) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Pegawai biasa (perawat, apoteker, bidan, kepala ruangan, dll.) tidak bisa mengajukan cuti, koreksi presensi, lembur, atau membuka slip gaji dari panel: hanya **5 dari 31 jabatan** di DB dev yang punya izin `My*` | P0 | Hak dasar layanan mandiri otomatis bagi setiap akun yang terhubung data pegawai aktif (`EmployeeSelfServiceBaseline` + `AccessPermissionService`) | 🔧 |
| M2 | 13 butir panel tampil tanpa syarat izin, lalu halamannya hanya berisi "Anda belum punya hak…" atau 403 (Restitusi, Keluarga, Surat & Layanan HR, Evaluasi Kinerja, Sanggah, Kredensialing, OPPE, Peer Review, SKP, CITO, Pengaduan, COB) | P1 | Setiap butir diberi `requiredPermission` yang sama dengan penjaga halamannya; menu klinis hanya tampil bagi pemegang hak klinis | 🔧 |
| M3 | **Dokumen & PIN** masih prototipe: 3 dokumen contoh tertulis di kode, PIN selalu `1234`, verifikasi sandi simulasi (sandi apa pun diterima), Unduh PDF = `alert()`, dan data diambil dari antrean penerbitan surat milik SDM (seluruh pegawai) | P0 | Butir dihapus dari panel; halaman `/portal/services/my-documents` dan `/ess/my-documents` diganti pemberitahuan + tombol ke Surat & Layanan HR | 🔧 |
| M4 | **Kelola Data Saya** menampilkan data karangan bila kolom profil kosong: staf SDM Yudha tampil "Tipe Profesi: Perawat", "Lokasi Kerja: Ruang Poliklinik Rawat Jalan", "Akun Login: Belum dibuat"; ringkasan berisi hitungan tetap (alamat 1, rekening 1, …). Akun tanpa data pegawai memuat **data pegawai lain** (NIK, alamat, telepon) sebagai "pratinjau" | P0 | Nilai bawaan karangan dihapus (kosong = "-"), `hasUserAccount: true`, hitungan tetap dihapus; cabang pratinjau diganti pesan "Akun Anda belum terhubung dengan data pegawai…" | 🔧 |
| M5 | **Sanggah Nilai** selalu ditolak: `POST disputes/submit` membaca `staffId` dari query, layar tidak mengirimnya (→ `Guid.Empty`); sebaliknya query itu bisa dipakai mengajukan sanggahan atas nama pegawai lain | P1 | `staffId` diambil dari token (`User.GetWorkforceProfileId()`), parameter query dihapus | 🔧 |
| M6 | **Lembur Saya** (realisasi): `GET realizations/my?workforceProfileId=` dan `POST realizations` (body `WorkforceProfileId`) menerima ID pegawai mana pun; `GET realizations/{id}` dan `POST {id}/cancel` tanpa cek pemilik | P1 | Keempat endpoint ESS memakai profil pegawai dari token; klaim orang lain dijawab 404 | 🔧 |
| M7 | **Surat & Layanan HR** selalu "Akses ditolak" bagi pegawai: layar memanggil katalog admin (`HrServiceCatalog : Read`); komentar/lampiran tiket ESS melayani ID tiket mana pun | P1 | Endpoint baru `GET self-service/hr/services/tickets/catalog/categories` dan `/catalog/types` (`HrServiceEss : ViewOwn`, hanya yang aktif & boleh dilihat/dipilih pegawai); komentar & daftar lampiran dicek pemilik tiket | 🔧 |
| M8 | **Beranda Layanan Saya** menampilkan 10 tombol pintas walau pegawai tidak berhak membuka halamannya | P2 | Tombol disaring izin (`anyOf`) sama dengan butir panel | 🔧 |
| M10 | Evaluasi Kinerja & Sanggah Nilai: "Belum ada siklus penilaian kinerja yang sedang berjalan…" (404 normal sebelum SDM membuka siklus) tampil sebagai kotak **merah** galat | P4 | 404 `my-appraisal` ditampilkan sebagai info (biru) di kedua layar | 🔧 |
| M9 | Backend `:7184` yang berjalan (build 14.27) tertinggal 153 berkas dari HEAD `fd5ba345` → mis. `GET attendance-dispensations/filters/metadata` 404 | P1 lingkungan | Backend dihentikan dan dijalankan dari build terbaru (keputusan 1) | ✅ |

### Temuan di luar perbaikan (dicatat, tidak diubah)

| No | Temuan | Rekomendasi |
| --- | --- | --- |
| O1 | Menu klinis (Kredensialing, OPPE, Peer Review, SKP) tidak bisa dipakai dokter: jabatan Dokter Spesialis/Umum di DB dev tidak punya `SpkRkkIssuance:CreateApplication` / `OppeOngoingEvaluation:*` / `PlataranSehatSkp:Read`. Wizard kredensial juga memanggil endpoint SDM (`ProfessionalLicense:Read`, `SpkRkkIssuance:Read`) yang membaca data semua pegawai | Atur hak klinis per jabatan tenaga klinis; buat endpoint "lisensi saya" & "komite aktif" untuk wizard sebelum dibuka ke dokter |
| O2 | "Dasbor Pelatihan" memakai izin baca SDM (`MandatoryHospitalTraining`, `TrainingSession`, …), bukan milik-sendiri | Tetap per jabatan; pertimbangkan endpoint "pelatihan saya" |
| O3 | `POST overtime/plans/{id}/cancel` (`OvertimePlan : CancelSelf`) membatalkan seluruh SPKL tim tanpa cek pemilik | Tidak dimasukkan ke hak dasar; perbaiki pemeriksaan pemilik/atasan bila aksi ini dibuka ke pegawai |
| O4 | Klaim COB: `POST benefits/claims/{id}/documents` tanpa cek pemilik | Fitur BPJS nonaktif (menu tersembunyi); perbaiki sebelum BPJS diaktifkan |
| O5 | Saldo cuti Yudha tahun 2026 kosong ("Belum ada saldo cuti untuk tahun ini") | Pastikan hak cuti tahunan seluruh pegawai sudah dibangkitkan sebelum go-live |
| O6 | `PerformanceCalibration … disputes/{id}/adjudicate` membaca `directorId` dari query | Aksi SDM/direksi (tidak di hak dasar); ambil dari token |
| O7 | **Katalog Layanan SDM kosong** di DB dev (0 kategori, 0 jenis) → "Surat & Layanan HR" tidak punya pilihan layanan | Isi master Katalog Layanan SDM (mis. Surat Keterangan Kerja, Surat Keterangan Penghasilan) sebelum go-live |
| O8 | Saldo cuti Novi (PKWT sejak Jan 2025) juga 0 hari — sama dengan O5 | Bangkitkan hak cuti tahunan 2026 untuk seluruh pegawai |
| O9 | Atasan (mis. Kepala Ruangan) hanya mendapat tab "Penilaian Saya"; tab "Penilaian Bawahan" butuh `PerformanceAppraisal:ViewSubordinates/ManagerAssess` per jabatan | Atur hak atasan per jabatan pimpinan unit (bukan hak dasar) |

## 2. Rincian masalah dan perbaikan

### M1 — Hak dasar layanan mandiri otomatis

- **Bukti (baca DB dev 3 Des 20.40):** gabungan `AspNetUserOrganization` × `SysAccessPolicy` — jabatan dengan izin `My*`: Manajer HR (15 akun), Dokter Spesialis (5), Dokter Umum (4), Kepala Bagian SDM (1), Staf Adm. Kepegawaian (1). 26 jabatan lain 0 izin `My*`, antara lain Perawat Rawat Inap (7 akun), Staff HR (6), Perawat Rawat Jalan (3), Kepala Ruangan (2), Perawat IGD (2), Apoteker, Bidan.
- **Contoh di rumah sakit:** Ns. Novi (perawat rawat inap) membuka panel Layanan Saya. Yang tampil hanya 15 butir; Ajukan Cuti, Koreksi Presensi, Slip Gaji, Lembur, Riwayat Permohonan tidak ada, dan Beranda menulis "Anda belum punya hak untuk melihat data layanan mandiri".
- **Penyebab:** izin dihitung murni dari kebijakan Departemen × Jabatan (`AccessPermissionService.HasAccessAsync` / `GetEffectivePermissionsAsync`); tidak ada hak dasar pegawai.
- **Perbaikan (backend):**
  - `Services/Security/EmployeeSelfServiceBaseline.cs` (baru) — daftar pasangan milik-sendiri: seluruh aksi 16 resource `My*` (Areas/SelfServices, identitas dari token), `Profile` Read/Update/Delete, `WorkflowInboxInstance` ViewOwn/CancelMyInstance, `WorkflowApprovalAction` ResubmitRevision, `RestitutionClaim` ViewOwn/Submit, `BenefitEnrollment` ViewOwn/ManageFamily, `OvertimePlan` ViewSelf, `OvertimeRealizationEss` View/Create/Update, `PerformanceAppraisal` ViewOwn/SelfAssess/Acknowledge, `PerformanceCalibration` SubmitDispute, `TrainingEnrollment` Submit, `HrServiceEss` ViewOwn/CreateRequest, `EmployeeGrievance` Submit/SubmitWhistleblower/ViewOwn, `NeedleStickEmergency` ReportNeedleStickEmergency, `OccupationalHealthRecord` ViewOwn.
  - Yang sengaja **tidak** masuk: aksi atasan/SDM/komite, hak klinis, `OvertimePlan:CancelSelf` (O3), `BenefitClaim` (O4).
  - `AccessPermissionService`: bila kebijakan jabatan tidak memberi akses, pasangan di daftar itu diizinkan untuk akun yang `EmployeeId`/`WorkforceProfileId`-nya menunjuk `MstEmployee` aktif dan belum dihapus. `GetEffectivePermissionsAsync` menambahkan pasangan yang sama (hanya yang terdaftar, hidup, bukan system-only) agar menu frontend sama dengan penjaga backend. Superadmin tanpa data pegawai dan mitra tanpa `MstEmployee` tidak berubah.
- Setiap endpoint pasangan di atas sudah diperiksa membaca identitas dari token; yang belum (M5, M6, M7) diperbaiki di repair ini.

### M2 — Syarat izin butir panel

- **Bukti:** sapuan Novi — Dokumen & PIN 403 `services/documents/queue`, Surat & Layanan HR 403 + "Akses Ditolak", Kredensialing 403 + "Akses Ditolak"; Restitusi, Keluarga, Evaluasi Kinerja, Sanggah, OPPE, Peer Review, SKP, CITO hanya "belum punya hak". Akun Yudha (667 izin) pun gagal di 8 butir.
- **Penyebab:** `src/lib/constants/self-services/self-service-profile-menu.js` — 13 butir tanpa `requiredPermission`, padahal butir lain sudah berizin.
- **Perbaikan (frontend):** `requiredPermission` tiap butir disalin dari penjaga halamannya (mis. Evaluasi Kinerja = salah satu ViewOwn/SelfAssess/ViewSubordinates/ManagerAssess/SecondLineReview; OPPE = ViewPeriod/AssessPeerReview/CalculateEvaluation/FinalizeEvaluation). Unit test `SM-06` memastikan hanya Beranda dan Presensi Saya yang terbuka.

### M3 — Dokumen & PIN

- **Bukti:** `src/components/view/hr/services/portal-my-documents-view.jsx` (sebelum): `useState` berisi `doc-my-01..03`, `pinCode: "1234"`, `handleVerifyPassword` "Simulasi verifikasi kata sandi", tombol unduh `alert(...)`, `hrService.getDocumentQueue()` = `GET corporate/hrd/services/documents/queue` (`EmployeeDocumentIssuance : Read`, antrean SDM seluruh pegawai). Backend tidak punya endpoint "dokumen milik saya".
- **Perbaikan:** butir `selfServiceDocuments` dihapus dari panel; view diganti halaman pemberitahuan "Dokumen Kepegawaian Saya" + tombol **Buka Surat & Layanan HR**. Judul metadata kedua rute ikut diganti.

### M4 — Kelola Data Saya

- **Bukti:** screenshot `ssp-1203/01-sapuan-yudha/M14-ProfileChanges.png`; `employee-profile-changes-self-service-view.jsx` (sebelum) baris ±626–653 `|| "Keperawatan"`, `|| "Perawat Rawat Inap"`, `|| "STAFF"`, `|| "PKWT"`, `|| "Perawat"`, `|| "Ruang Poliklinik Rawat Jalan"`; ±664–672 hitungan tetap; ±692–800 "Skenario B" memanggil `GET master-data/employees`, memilih pegawai bernama "mira"/"gilang"/kode 00028 atau baris pertama, lalu menampilkannya sebagai "Mode Pratinjau … Simulasi ESS Aktif".
- **Perbaikan:** 11 nilai bawaan karangan → kosong; `hasUserAccount: true`; hitungan tetap dihapus; Skenario B → pesan galat tanpa memuat data siapa pun. Status "Aktif" dipertahankan karena `current-profile` hanya melayani pegawai aktif.

### M5 — Sanggah Nilai

- **Bukti:** `PerformanceCalibrationController.SubmitDispute` (sebelum): `[FromQuery] Guid? staffId` → `staffId ?? Guid.Empty`; `PerformanceDisputeService.SubmitDisputeAsync` menolak bila `appraisal.WorkforceProfileId != staffId`. Frontend `performance-service.js:165` tidak mengirim `staffId`.
- **Perbaikan:** `staffId = User.GetWorkforceProfileId()`; 403 "Akun Anda belum terhubung dengan data pegawai" bila kosong.

### M6 — Realisasi lembur ESS

- **Bukti:** `OvertimeRealizationEssController` (sebelum) — `GetMyRealizations([FromQuery] Guid workforceProfileId)`, `SubmitRealization` meneruskan `command.WorkforceProfileId` dari body (service mencari profil dengan ID itu), `GetById`/`CancelRealization` tanpa cek pemilik.
- **Perbaikan:** keempat aksi memakai `User.GetWorkforceProfileId()`; body `WorkforceProfileId` ditimpa; klaim orang lain → 404. Layar tetap boleh mengirim parameter lama (diabaikan).

### M7 — Surat & Layanan HR

- **Bukti:** sapuan Novi `M07-ServiceRequests` — 403 `corporate/hrd/services/categories` dan `/types`; `HrServiceEssController.GetComments`/`AddComment`/`GetAttachments` (sebelum) tidak memeriksa pemilik tiket.
- **Perbaikan:** endpoint katalog ESS (lihat register); `hr-service.js` `getEssCatalogCategories`/`getEssCatalogTypes`; `portal-service-requests-view.jsx` memakai keduanya; komentar & lampiran memakai `IsOwnTicketAsync` (404 "Tiket tidak ditemukan atau bukan milik Anda").

### M8 — Tombol pintas Beranda

- **Perbaikan:** `unified-ess-portal-view.jsx` — `QUICK_LINKS[].anyOf`, disaring `can()`; Presensi Saya tetap terbuka. Unit test `payroll-my-payslips` disesuaikan.

## 3. Uji ulang

_Diisi sesudah backend build perbaikan dijalankan dan sapuan diulang._
