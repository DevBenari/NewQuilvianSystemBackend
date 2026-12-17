# PLAN-REPAIR-048 — Uji create Pengelolaan Tenaga Kerja: SPPD, cuti, dan lembur

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengelolaan Tenaga Kerja |
| Ditemukan saat | Analisis dan uji create dengan data nyata ([PLANNING_UJI_CREATE_PENGELOLAAN_TENAGA_KERJA.md](../PLANNING_UJI_CREATE_PENGELOLAAN_TENAGA_KERJA.md)) |
| Repository terdampak | NewQuilvianSystemBackend dan QuilvianSystemFrontendDev. Tanpa migration |
| Status | Selesai, lulus uji ulang live 15 Desember 2026. Backend `:7184` sudah memakai perbaikan ini |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

M1–M13 sudah direncanakan di dokumen planning. M14–M20 ditemukan saat pengerjaan dan pengujian.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | SPPD, tarif, dan klaim non-trip selalu gagal disimpan | P0 | Master dasar terisi otomatis; bila kosong, server menjelaskan sebabnya | ✅ |
| M2 | SPPD hanya bisa dibuat untuk petugas SDM sendiri | P1 | Field Pegawai yang Bertugas; persetujuan dikirim ke atasan pegawai itu | ✅ |
| M3 | Nota settlement hilang sesudah dikirim | P0 | Nota dan foto struk tersimpan, tampil di rincian, dan bisa diunduh | ✅ |
| M4 | Uang muka bisa ganda dan disetujui sendiri | P1 | Satu uang muka per SPPD; atasan dulu, lalu Keuangan; dua orang berbeda; tidak melebihi yang diminta. Klaim dan settlement ikut aturan yang sama | ✅ |
| M5 | Hari dinas tercatat "Tidak Ada Scan" di presensi | P1 | Hari SPPD yang disetujui menjadi "Perjalanan Dinas"; pembatalan melepasnya | ✅ |
| M6 | Pembekuan SPPD terbalik | P2 | Dibekukan bila SPPD yang disetujui sudah berakhir lebih dari 14 hari tanpa settlement | ✅ |
| M7 | Persetujuan Cuti Staf tidak menyelesaikan alur persetujuan | P0 | Diteruskan ke alur persetujuan resmi; daftar hanya berisi yang menunggu akun itu | ✅ |
| M8 | Saldo cuti tidak pulih saat pegawai dipanggil kembali | P0 | Pemulihan memakai buku saldo pegawai, tidak bisa dobel | ✅ |
| M9 | Tombol Sesuaikan di Manajemen Saldo Staf selalu gagal | P0 | Menjadi jalan pintas ke draf Penyesuaian Saldo Cuti | ✅ |
| M10 | Tutup Tahun dan Kedaluwarsa memakai buku saldo yang salah | P0 | Memakai mesin resmi, dengan pratinjau sebelum dijalankan | ✅ |
| M11 | Otorisasi lembur darurat oleh direktur selalu gagal | P0 | Menyimpan data pegawai direktur, bukan ID akunnya | ✅ |
| M12 | Tiket libur pengganti lembur tidak pernah terbit | P1 | Terbit saat lembur terverifikasi dan masuk ke saldo pegawai | ✅ |
| M13 | Keterangan layar yang sudah tidak benar | P4 | Dihapus atau diganti | ✅ |
| M14 | Verifikasi lembur selalu gagal | P0 | Kolom petugas verifikasi diisi data pegawai, bukan ID akun | ✅ |
| M15 | Tarif uang harian yang salah ketik tidak bisa diperbaiki; tarif Rp0 diterima server | P1 | Tombol Hapus; kode bisa dipakai lagi; server menolak Rp0 | ✅ |
| M16 | Surat Tugas yang diunduh tidak bisa dibuka | P0 | Berkas PDF sungguhan; hanya terbit sesudah SPPD disetujui | ✅ |
| M17 | "Maksimal Periode Dibawa" yang dikosongkan diam-diam menjadi 1 | P1 | Kosong tersimpan sebagai tanpa batas | ✅ |
| M18 | Tiket libur pengganti 0,5 hari tidak bisa dipakai, dan tiket Desember hilang mulai 1 Januari | P0 | Cuti setengah hari diizinkan untuk Cuti Pengganti Lembur; saldonya berlaku sampai batas pakai tiket | ✅ |
| M19 | Saringan unit di Pemanggilan Darurat ditolak bagi kepala unit | P3 | Hanya tampil untuk yang berhak | ✅ |
| M20 | Dialog settlement, klaim, uang muka, tarif, dan tutup tahun terlalu sempit | P4 | Memakai lebar dialog formulir SDM yang sudah ada | ✅ |

---

## 2. Penyebab dan perbaikan

### M1 — Master SPPD kosong

Bila master kosong, server mengisi rujukannya dengan ID acak sehingga basis data selalu menolak. `TravelMasterDataSeeder`
mengisi jenis perjalanan, kebijakan, tiga zona, empat kategori biaya, dan empat kategori klaim satu kali saat server
menyala. Isian admin tidak ditimpa.

### M2, M4, M6 — Aturan SPPD

- SPPD yang dibuat petugas diajukan **atas nama pegawai yang bertugas** (`CreateOnBehalfAsync`, `SubmitOnBehalfAsync`),
  sehingga penyetujunya atasan langsung pegawai itu. Pembuat boleh mengajukan dan membatalkan.
- Uang muka: satu yang aktif per SPPD, paling banyak 80%, dan urutannya atasan → Keuangan → kasir.
- Pembekuan dihitung dari tanggal pulang, hanya untuk SPPD yang disetujui dan belum dipertanggungjawabkan.

### M5 — Hari dinas di presensi

Tautan presensi SPPD sudah dibuat, tetapi tidak dibaca saat rekap diproses. `AttendanceProcessingService` kini membacanya.
Perbaikan yang sama berlaku untuk Dinas Luar yang disetujui: statusnya tidak lagi berubah menjadi "Tidak Ada Scan" ketika
rekap diproses ulang.

### M7–M10 — Dua buku saldo cuti

Server punya dua buku saldo. Yang dipakai pegawai adalah `WfpLeaveBalance` dan `TrxLeaveBalanceTransaction`. Beberapa menu
SDM menulis ke `TrxLeaveBalanceLedger`, sehingga berhasil di layar tetapi saldonya tidak bergerak. Semua menu SDM kini
memakai buku yang pertama. Endpoint lama menjawab 409 beserta petunjuk menu penggantinya.

### M11, M14 — ID akun di kolom data pegawai

Kolom pemberi otorisasi dan petugas verifikasi menunjuk data pegawai, tetapi diisi ID akun. Basis data selalu menolaknya.

### M12, M18 — Libur pengganti lembur

- Jenis cuti **Cuti Pengganti Lembur** dibuat otomatis. Tiket terbit saat lembur terverifikasi: 4 jam = 0,5 hari, berlaku
  sesuai pengaturan lembur (90 hari).
- Aturan lama hanya mengizinkan cuti setengah hari untuk Cuti Tahunan (`HRD-ASM-20`). Asumsi itu sendiri menyebut
  validasinya tinggal diperluas bila ada jenis lain. Tanpa perluasan ini, tiket 4 jam tidak bisa dipakai.
- Saldo libur pengganti dulu berakhir 31 Desember. Tiket 14 Desember yang berlaku sampai 14 Maret hilang dari pilihan mulai
  1 Januari. Akhir periode saldonya kini mengikuti batas pakai tiket terakhir.

### M15 — Tarif yang salah isi

`DELETE api/v1/hrd/travel/rates/{id}` memakai hak yang sama dengan Tambah Tarif (`TravelRatePolicy:ManageRate`). SPPD yang
sudah dibuat tidak berubah karena uang hariannya tersimpan di SPPD itu.

### M16 — Surat Tugas

Server mengirim teks biasa berakhiran `.pdf`, dan SPPD yang masih draf pun tercetak dengan tulisan "Sah". `TravelOrderDocument`
kini membuat PDF A4 berisi nama rumah sakit, data pegawai, rute, tanggal, anggaran, nama atasan yang menyetujui, dan kode
keaslian. Server menolak SPPD yang belum disetujui, dan tombolnya hanya tampil sesudah disetujui.

### M17 — Batas periode dibawa

Nilai bawaan 1 di kontrak server menggantikan kolom yang dikosongkan. Akibatnya pegawai yang tahun ini membawa sisa cuti
akan **dilewati** pada tutup tahun berikutnya, dan admin tidak bisa mengosongkannya.

---

## 3. File yang diubah

### Backend

| File | Masalah |
| --- | :---: |
| `BusinessTravelManagement/Seeders/TravelMasterDataSeeder.cs` (baru) | M1 |
| `BusinessTravelManagement/Services/BusinessTravelRequestService.cs`, `DTOs/BusinessTravelDtos.cs` | M1, M2, M15 |
| `BusinessTravelManagement/Services/MstTravelAllowanceRateService.cs`, `Controllers/TravelRatesAndPoliciesController.cs` | M1, M15 |
| `BusinessTravelManagement/Services/DirectExpenseClaimService.cs`, `ExpenseVerificationAndPaymentService.cs` | M1, M4 |
| `BusinessTravelManagement/Services/MissingReceiptDeclarationService.cs`, `TravelSettlementService.cs` | M3, M4 |
| `BusinessTravelManagement/Services/TravelAdvanceRequestService.cs`, `AdvanceApprovalAndVoucherService.cs` | M4 |
| `BusinessTravelManagement/Services/TravelAttendanceAndRosterLockService.cs`, `Workers/BusinessTravelWorkers.cs`, `AttendanceManagement/Services/AttendanceProcessingService.cs` | M5 |
| `BusinessTravelManagement/Services/TravelBudgetAndConflictValidationService.cs` | M6 |
| `BusinessTravelManagement/Services/TravelOrderDocument.cs` (baru), `TravelDocumentGenerationService.cs`, `Controllers/BusinessTravelRequestsController.cs` | M16 |
| `WorkflowManagement/Services/WorkflowService.ActionsV2.cs` | M2 |
| `LeaveManagement/Services/LeaveApprovalService.cs` | M7 |
| `LeaveManagement/Services/LeaveRecallWorkflowService.cs` | M8 |
| `LeaveManagement/Controllers/LeaveBalanceLedgerController.cs`, `LeaveManagement/Seeders/LeaveManagementDefaultsSeeder.cs` (baru) | M9, M10, M12 |
| `LeaveManagement/Services/LeaveRequestCalculationService.cs` | M18 |
| `MasterData/LeaveAndOvertime/DTOs/LeaveCarryForwardPolicyDtos.cs` | M17 |
| `OvertimeManagement/Services/MedicalDirectorOvertimeEscalationService.cs` | M11 |
| `OvertimeManagement/Services/CompensatoryTimeOffService.cs`, `CompensatoryTimeOffExpirationService.cs`, `OvertimeCompensatoryLeaveService.cs` | M12, M18 |
| `OvertimeManagement/Services/OvertimeBiometricVerificationService.cs`, `OvertimeDiscrepancyService.cs` | M12, M14 |
| `Program.cs` | Pendaftaran dua pengisi master |
| `Tests/…/TravelMoneyRulesTests.cs`, `LeaveSingleBalanceTests.cs`, `OvertimeEscalationAndCtoTests.cs`, `Infrastructure/PengelolaanTenagaKerjaUji.cs` (baru) | Uji baru |
| `Tests/…/TravelSubmitTests.cs`, `TravelWorkflowLifecycleTests.cs`, dan empat uji alur persetujuan | Disesuaikan dengan kontrak baru |

Seluruh path backend di atas berada di `Areas/Corporate/HumanResource/`, kecuali `Program.cs` dan `Tests/`.

### Frontend

| File | Masalah |
| --- | :---: |
| `src/components/view/hr/travel/unified-travel-create-view.jsx`, `src/utils/hr/travel/travel-request-payload-utils.js` (baru) | M2 |
| `src/components/view/hr/travel/unified-travel-settlements-view.jsx`, `modal/SettlementSubmitModal.jsx` | M3, M13, M20 |
| `src/components/view/hr/travel/unified-travel-rates-view.jsx`, `src/lib/services/hr/business-travel-service.js` | M15, M20 |
| `src/components/view/hr/travel/unified-travel-requests-view.jsx`, `src/lib/constants/hr/travel/travel-constants.js` | M16, M20 |
| `src/components/view/hr/travel/unified-travel-advances-view.jsx`, `modal/AdvanceDisbursementModal.jsx`, `modal/ExpenseClaimFormModal.jsx` | M20 |
| `src/components/view/hr/leave/leave-balances-admin-view.jsx`, `leave-admin-view.jsx`, `src/app/hr/leave/adjustments/page.jsx` | M9, M10 |
| `src/components/features/hr/leave/LeaveAdjustmentDraftModal.jsx`, `LeaveCarryForwardDialog.jsx` (baru), `src/utils/hr/leave/leave-carry-forward-utils.js` (baru) | M9, M10, M20 |
| `src/components/features/hr/leave/LeaveBalanceAdjustmentModal.jsx` | Dihapus (M9) |
| `src/lib/services/hr/leave-service.js`, `leave-admin-service.js` | M9, M10 |
| `src/components/view/hr/leave/leave-recalls-view.jsx` | M19 |
| `src/components/view/hr/attendance/attendance-corrections-view.jsx`, `attendance-monitoring-view.jsx` | M13 |
| `tests/unit/business-travel-assignee.test.mjs`, `tests/unit/hr-leave-carry-forward.test.mjs` (baru) | Uji baru |

---

## 4. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Bukti sebelum diperbaiki (server lama, tanpa data tersimpan) | Buat SPPD 409, klaim 409, tambah tarif 400, sesuaikan saldo 409, cocokkan presensi lembur 409 |
| Uji live dengan data nyata | Seluruh langkah P-01 s.d. P-24 lulus; rincian angkanya di bagian 10 dokumen planning |
| Uji unit, ESLint, build, dan ponsel | Angkanya di bagian 10 dokumen planning |

Test baru memakai kontrak yang belum ada di kode lama, sehingga tidak dapat dijalankan di sana. Bukti "gagal sebelum
diperbaiki" diambil dari uji langsung ke server lama pada baris pertama.

---

## 5. Temuan yang dicatat, tidak diperbaiki

| Temuan | Dampak | Saran |
| --- | --- | --- |
| Nomor SPPD, uang muka, dan settlement dihitung dari jumlah baris | Nomor bisa bentrok bila baris dihapus permanen dari basis data | Pindah ke penomoran bersama (`NumberSeriesAllocator`) |
| Pengajuan cuti tidak memeriksa tanggal terhadap periode saldo | Cuti Januari 2027 yang diajukan bulan Desember memotong saldo 2026 | Perlu keputusan aturan; layar pengajuan milik Layanan Mandiri |
| Sisa di tiket libur pengganti tidak berkurang saat dipakai | Saldo pegawai benar, tetapi kolom Sisa di rekap tiket tetap penuh | Perbaikan tampilan tersendiri |
| Pegawai biasa tidak bisa membuka menu Saldo Cuti Pengganti | Saldonya tetap tampil sebagai pilihan di form Ajukan Cuti | Keputusan hak akses |
| PIN otorisasi di kotak persetujuan kepala unit hanya dicek panjangnya | PIN apa pun sepanjang 6 digit diterima | Milik modul Persetujuan |
| Cuti yang disetujui tidak menandai shift di roster sebagai Cuti | Kepala ruangan melihatnya di kalender cuti, bukan di roster | Planning roster |
| Potong gaji H+30 juga mengenai settlement yang sudah diajukan tetapi belum diverifikasi | Pegawai bisa terpotong karena Keuangan terlambat memeriksa | Milik modul Penggajian |
| Enam dari delapan pengaturan lembur belum dipakai server | Perubahannya tidak berpengaruh | Planning lembur tersendiri |
| Definisi Alur Kerja: saringan gagal (500) dan tambah/ubah tidak bisa, karena tabel `MstWorkflowCategory` belum ada di DB dev | Dari pekerjaan sesi lain yang belum di-commit dan ikut terbangun. Daftar alur dan persetujuan tetap berjalan | Migration dari pemilik pekerjaan itu |
| Sebagian pesan server menulis nominal "50,000 IDR" | Hanya tampilan | Perbaikan teks |
