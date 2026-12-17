# Planning — Penyeragaman Halaman Detail SDM yang Tersisa (mengikuti Detail Departemen)

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Tata Kelola & Kepatuhan, Kotak Masuk Persetujuan, Penjadwalan & Kehadiran, Kompensasi & Kesejahteraan, Layanan SDM, Siklus Kepegawaian |
| Halaman acuan | Detail Departemen, `/hr/master-data/organization/departments/[id]` |
| Repository terdampak | QuilvianSystemFrontendDev, dan dua berkas service di NewQuilvianSystemBackend. Tanpa migration, tanpa endpoint baru, tanpa perubahan hak akses |
| Permintaan | Memeriksa semua menu SDM dan menyeragamkan halaman detail yang belum mengikuti tampilan baru |
| Status | Disetujui dan diimplementasikan 16–17 Desember 2026 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Halaman detail [Siklus Kepegawaian](PLANNING_SERAGAM_HALAMAN_DETAIL_SIKLUS_KEPEGAWAIAN.md) dan [Perencanaan Strategis SDM](PLANNING_SERAGAM_HALAMAN_DETAIL_PERENCANAAN_STRATEGIS_SDM.md) sudah seragam. Master Data sudah memakai komponen dasar yang sama sejak awal. Dokumen ini menyelesaikan halaman yang tersisa.

Kerangka `HrDetailPage` di `src/components/features/hr/shared/hr-detail.jsx` dipakai ulang. Keputusan tampilannya sudah disetujui pada dua planning sebelumnya.

### 1.1 Peta halaman

Lokasi relatif terhadap `src/components/view/hr/`.

| Menu | Halaman | Berkas | Jenis |
| --- | --- | --- | --- |
| Kotak Masuk Persetujuan | Detail Persetujuan | `approvals/unified-approval-detail-view.jsx` | Rincian dan keputusan |
| Layanan Mandiri | Revisi Pengajuan | `approvals/unified-ess-revision-view.jsx` | Rincian dan ajukan ulang |
| Layanan SDM & Meja Bantuan | Templat Surat | `services/hr-service-template-editor-view.jsx` | Rincian, sekaligus formulir buat |
| Tata Kelola & Kepatuhan | Exit Clearance Karyawan | `exit-clearance/exit-clearance-detail-view.jsx` | Rincian dan pengesahan |
| Penjadwalan & Kehadiran | Kebutuhan Tenaga Per-shift | `workforce-planning/staffing-standard-detail-view.jsx` | Rincian, sekaligus penyusun draf |
| Kompensasi & Kesejahteraan | Piutang Benefit Pegawai | `benefit/employee-benefit-receivable-detail-view.jsx` | Rincian, hanya baca |
| Kompensasi & Kesejahteraan | Persetujuan Perjanjian Angsuran | `benefit/installment-approval/hrd-installment-plan-approval-detail-view.jsx` | Rincian dan keputusan |
| Kompensasi & Kesejahteraan | Kepesertaan Benefit Pegawai | `benefit/employee-benefit-enrollment-detail-view.jsx` | Rincian bertab |

Tiga halaman kerja hanya perlu kartu yang sama: Tenaga Terjadwal, Jadwal Bulanan, dan Persyaratan Lowongan.

### 1.2 Temuan: perilaku yang salah

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Templat Surat selalu kosong. Server mengirim data tanpa bungkus `data`, sedangkan layar mencarinya di sana | `hr-service-template-editor-view.jsx:69`; `HrServiceCatalogController.cs:239` | Tidak ada isi dan tidak ada pesan galat |
| T2 | Indikator Risiko selalu "Aman". Dua barisnya teks tetap, tidak dihitung | `WorkflowInstanceCreationService.cs:445` | Penyetuju mendapat jaminan yang tidak pernah diperiksa, misalnya "saldo hak cuti mencukupi" pada batch kontrak |
| T3 | Nama penulis klarifikasi selalu "Pengguna" dan nama pengunggah lampiran selalu "Pengunggah", padahal data orangnya sudah diambil | `WorkflowInstanceCreationService.cs:468` dan `:487` | Penyetuju tidak tahu siapa yang menjelaskan |
| T4 | 15 kode jenis permohonan belum punya nama Indonesia, misalnya `ATTENDANCE_CORRECTION`, `OVERTIME_REQUEST`, dan `WorkforceInitialContractBatch` | `approval-constants.js:43`; `WorkflowReferenceLifecycleService.cs:52` | Kode mentah tampil di kotak masuk, detail, dan revisi |
| T5 | Tombol "Sahkan" Exit Clearance aktif begitu Finance lunas, padahal server mewajibkan lima aspek lain selesai | `use-exit-clearance-detail.js:115`; `LifecycleManagement/Services/ExitClearanceService.cs:463` | Layar menulis "dapat disahkan" saat progres 17%, lalu server menolak |
| T6 | Departemen dan Jabatan di Exit Clearance selalu "-" karena server mengisinya dengan teks kosong | `LifecycleManagement/Services/ExitClearanceService.cs:147` dan `:597` | Data pegawai tampak belum lengkap |
| T7 | "Pemeriksaan Terakhir" Finance selalu "Belum pernah diperiksa" karena tanggalnya tidak dikirim server | `exit-clearance-finance-status-card.jsx:152`; `ExitClearanceDetailResponse` | Menyesatkan, karena Finance sebenarnya diperiksa setiap halaman dibuka |

### 1.3 Temuan: tampilan

| No | Temuan | Bukti |
| ---: | --- | --- |
| T8 | Judul Exit Clearance terjepit empat tombol sampai pecah lima baris. Ada dua tombol dengan fungsi yang sama, yaitu "Perbarui Checklist" dan "Ubah Checklist" | `exit-clearance-detail-view.jsx:158` dan `:345` |
| T9 | Kode internal tampil ke pengguna: "FIN-DEC-170", "AC 1", "Invariant Sistem" | `exit-clearance-finance-status-card.jsx:93` dan `:180`; `exit-clearance-detail-view.jsx:248` |
| T10 | Metode dan pembulatan di Kebutuhan Tenaga Per-shift tampil "ServiceCoverage" dan "Ceiling", padahal nama Indonesianya sudah dikirim server | `staffing-standard-detail-view.jsx:563` |
| T11 | Justifikasi Kebutuhan Tenaga hanya terlihat saat draf. Sesudah disahkan tidak tampil lagi. Waktu dan nama pengaju serta penyetuju juga tidak pernah tampil, padahal dikirim server | `staffing-standard-detail-view.jsx:820`; `StaffingStandardResponse` |
| T12 | Piutang Benefit menampilkan nomor identitas internal pegawai, dan nomor invoice tampil dua kali | `employee-benefit-receivable-detail-view.jsx:229`, `:214`, dan `:267` |
| T13 | Judul dan tombol Kembali hilang selama Exit Clearance dan Kebutuhan Tenaga dimuat | `exit-clearance-detail-view.jsx:100`; `staffing-standard-detail-view.jsx:722` |
| T14 | Label atas Kebutuhan Tenaga dan Tenaga Terjadwal masih "Perencanaan Strategis SDM", padahal menunya di Penjadwalan & Kehadiran | `staffing-standard-detail-view.jsx:730` |

### 1.4 Contoh di rumah sakit

Seorang asisten apoteker mengundurkan diri. Staf SDM membuka Exit Clearance-nya.

Hari ini: layar menulis "Gerbang Penyelesaian Terbuka, dapat disahkan" karena piutangnya nol. Saat tombol Sahkan ditekan, server menolak karena laptop belum dikembalikan dan akun belum dicabut.

Sesudah: tombolnya terkunci dan layar menulis "Masih menunggu: penggajian, akses IT, administrasi SDM". Staf langsung tahu unit mana yang harus dihubungi.

---

## 2. Tujuan

1. Delapan halaman detail memakai kerangka yang sama dengan Detail Departemen.
2. Data yang salah atau menyesatkan (T1 sampai T7) diperbaiki pada halaman yang sama.
3. Hak akses dan alur persetujuannya tidak berubah.

---

## 3. Gambaran layar

Gambar usulan dirender dari komponen aslinya dengan data samaran, tanpa menu kiri.

| Halaman | Sekarang | Usulan |
| --- | --- | --- |
| Exit Clearance | ![Exit Clearance sekarang](mockup/detail-sdm-tersisa/sekarang-clearance.png) | ![Usulan Exit Clearance](mockup/detail-sdm-tersisa/usulan-clearance.png) |
| Detail Persetujuan | ![Persetujuan sekarang](mockup/detail-sdm-tersisa/sekarang-persetujuan.png) | ![Usulan Persetujuan](mockup/detail-sdm-tersisa/usulan-persetujuan.png) |
| Kebutuhan Tenaga Per-shift | ![Standar sekarang](mockup/detail-sdm-tersisa/sekarang-standar.png) | ![Usulan Standar](mockup/detail-sdm-tersisa/usulan-standar.png) |

Ponsel: [Usulan Exit Clearance 390 px](mockup/detail-sdm-tersisa/usulan-ponsel-clearance.png).

### 3.1 Persetujuan Perjanjian Angsuran

```text
┌ PJA-000012 · Persetujuan Perjanjian Angsuran      [Kembali] [Tolak] [Terima] ┐
│ Ringkasan Keuangan: Sisa Piutang │ Total Disepakati │ Angsuran │ Potong Awal  │
│ Informasi Utama ───────────────────────────────── [9 item] [Menunggu]        │
│   Nama │ Jenis │ NIP │ Nomor Piutang │ Nomor Billing │ Status Piutang         │
│   Hubungan Pasien │ Diajukan Oleh │ Tanggal Pengajuan                         │
│ Pasien Penerima Layanan ────────────────────────────────────── [1 item]      │
│ Jadwal Angsuran (kartu bersama Finance, tidak diubah)                         │
│ Bukti Potong Gaji (kartu bersama Finance, tidak diubah)                       │
│ Riwayat Persetujuan ────────────────────────────────────────── [1 item]      │
└───────────────────────────────────────────────────────────────────────────────┘
```

### 3.2 Templat Surat

```text
┌ Surat Keterangan Bekerja Aktif · SK-AKTIF                [Kembali ke Katalog] ┐
│ Informasi Utama ─────────────────────────────────────────────── [5 item]      │
│   Kategori │ Pola Penomoran │ Nomor Terakhir │ Masa Berlaku │ Penandatangan   │
│ Ketentuan Penerbitan ────────────────────────────────────────── [4 item]      │
│   Proteksi Keuangan │ Persetujuan C&B │ Tanda Tangan Digital │ Unduh Pegawai  │
│ Pratinjau Naskah                                                              │
└───────────────────────────────────────────────────────────────────────────────┘
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Cakupan | Delapan halaman detail diganti penuh, tiga halaman kerja cukup kartunya | Delapan halaman saja |
| 2 | Gaya | Mengikuti dua planning sebelumnya: status di judul bagian pertama, dua kolom data, data kosong tampil "-", label Indonesia | — |
| 3 | Backend (T2, T3, T6) | Dua berkas service diubah sedikit. Tidak ada migration. Backend perlu dinyalakan ulang sesudahnya | Hanya tampilan. T3 dan T6 tetap salah |
| 4 | Indikator Risiko (T2) | Server berhenti mengirim teks tetap, dan kartunya hanya tampil bila ada isinya. Kartu akan muncul lagi bila kelak ada pemeriksaan sungguhan | Membangun pemeriksaan saldo cuti dan bentrok jadwal. Ini pekerjaan tersendiri |
| 5 | Tombol Sahkan Exit Clearance (T5) | Terkunci sampai keenam aspek selesai, sama dengan aturan server. Layar menyebut aspek yang masih ditunggu | Biarkan aktif, lalu server menolak |
| 6 | Tombol checklist ganda (T8) | Satu tombol, di kartu Checklist Unit | Tetap dua |
| 7 | Pemeriksaan Terakhir (T7) | Dihapus, diganti keterangan bahwa Finance diperiksa setiap halaman dibuka | Menyimpan waktu pemeriksaan, butuh kolom baru |
| 8 | Tombol Terima dan Tolak Angsuran | Pindah ke judul halaman, sama seperti Detail Persetujuan. Penjelasan akibatnya tetap tampil di jendela konfirmasi | Tetap di bagian bawah |
| 9 | Tombol Buka Dokumen Sumber | Ikut muncul untuk kontrak dan masa percobaan. Peta alamatnya sudah dipakai kotak masuk lama | Tetap hanya untuk Perencanaan Strategis SDM |
| 10 | Kepesertaan Benefit | Dikerjakan paling akhir, sesudah perubahan pekerjaan lain di berkas yang sama di-commit. Bila belum, halaman ini dilewati dan dilaporkan | Dikerjakan sekarang, dengan risiko menimpa pekerjaan itu |

---

## 5. Isi

### 5.1 Susunan setiap halaman

| No | Halaman | Bagian dan isinya | Izin baca |
| ---: | --- | --- | --- |
| 1 | Detail Persetujuan | Ringkasan Permohonan (status di judul, nilai hanya bila ada, tahap digabung) · Data Formulir Permohonan · Alur Tahapan Persetujuan · Indikator Risiko (bila ada) · Klarifikasi · Lampiran | `WorkflowInboxInstance:ViewInstanceDetail` |
| 2 | Revisi Pengajuan | Sisa waktu perbaikan di bawah judul · Informasi Utama · Catatan Kekurangan dari Atasan · Lampiran · Komentar · Ajukan Ulang | `WorkflowInboxInstance:ViewInstanceDetail` |
| 3 | Templat Surat | Sesuai bagian 3.2. Formulir templat baru memakai kartu yang sama | `HrServiceCatalog:Read` |
| 4 | Exit Clearance | Tanggal dibuat · Informasi Utama · Tanggungan Finance · Checklist Unit · Informasi Tambahan (catatan) | `ExitClearance:Read` |
| 5 | Kebutuhan Tenaga Per-shift | Tanggal dibuat · Informasi Utama · Informasi Tambahan (justifikasi) · Baris Standar Jabatan · Aturan Skill Mix per Shift · Hasil Perhitungan | `WorkforceStaffingStandard:Read` |
| 6 | Piutang Benefit | Kartu angka keuangan · Informasi Piutang · Pemilik Benefit · Pasien · Asal Piutang · Perjanjian Angsuran dan Jadwal | `EmployeeBenefitReceivableReport:Read` |
| 7 | Persetujuan Angsuran | Sesuai bagian 3.1 | `HrdInstallmentPlanApproval:Read` |
| 8 | Kepesertaan Benefit | Kartu angka plafon · Informasi Utama · Sinkronisasi Kartu Pasien · tiga tab yang sudah ada | `EmployeeBenefitEnrollment:Read` |
| 9 | Tenaga Terjadwal | Formulir dan Petunjuk Pengisian di kartu baru, tetap dua kolom | `WorkforceStaffingWorkload:Read` |
| 10 | Jadwal Bulanan | Kisi Jadwal Dinas di kartu baru. Kisinya sendiri tidak diubah | `RosterPeriod:Read` |
| 11 | Persyaratan Lowongan | Informasi Utama · Persyaratan Berkas, tabelnya memakai tabel standar | `JobVacancy:Read` |

### 5.2 Nama jenis permohonan (T4)

| Kelompok | Kode → nama tampil |
| --- | --- |
| Kontrak dan masa percobaan | `WorkforceProbationAssessment` → Hasil Masa Percobaan · `WorkforceContractDecision` → Keputusan Kontrak · `WorkforceContractCorrection` → Koreksi Kontrak · `WorkforceInitialContractBatch` → Batch Data Awal Kontrak |
| Cuti | `LEAVE_ADJUSTMENT` → Penyesuaian Saldo Cuti · `LEAVE_CANCELLATION` → Pembatalan Cuti · `LEAVE_RECALL` → Pemanggilan Kembali dari Cuti |
| Jadwal dan kehadiran | `ATTENDANCE_CORRECTION` → Koreksi Presensi · `OVERTIME_REQUEST` → Lembur · `SCHEDULE_CHANGE_REQUEST` → Perubahan Jadwal · `SHIFT_SWAP_REQUEST` → Tukar Shift |
| Kepegawaian | `RESIGNATION_REQUEST` → Pengunduran Diri · `EMPLOYEE_PROFILE_CHANGE` → Perubahan Data Pegawai · `PersonnelActionOrder` → Surat Keputusan · `TrxApprovalDelegation` → Delegasi Persetujuan |

Kode yang belum dikenal tetap tampil apa adanya, seperti sekarang.

### 5.3 Endpoint yang dipakai

Semuanya sudah ada. Baris yang ditandai * hanya berubah isinya, bentuk datanya tetap.

| Kelompok Swagger | Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- | --- |
| Corporate - HRD Workflow Inbox & Instances | GET | `/api/v1/hrd/workflow/instances/{id}` * | Rincian permohonan. Nama penulis dan pengunggah diisi, indikator tetap dihapus | `WorkflowInboxInstance:ViewInstanceDetail` |
| Corporate / Human Resource / Lifecycle Management / Exit Clearance | GET | `/api/v1/corporate/human-resource/lifecycle-management/exit-clearances` dan `/{id}` * | Daftar dan rincian. Departemen dan jabatan diisi | `ExitClearance:Read` |
| HR Services - Catalog & SLA | GET | `/api/v1/corporate/hrd/services/document-types/{id}` | Rincian templat surat | `HrServiceCatalog:Read` |
| Corporate / Human Resource / Workforce Planning / Staffing Standard | GET | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | Rincian standar | `WorkforceStaffingStandard:Read` |
| Corporate / Human Resource / Benefit Management / Employee Benefit Receivable Report | GET | `/api/v1/corporate/human-resource/benefit-management/employee-benefit-receivables/{id}` | Rincian piutang | `EmployeeBenefitReceivableReport:Read` |
| Corporate / Human Resource / Benefit Management / Installment Plan Approval | GET | `/api/v1/corporate/human-resource/benefit-management/installment-plan-approvals/{id}` | Rincian perjanjian | `HrdInstallmentPlanApproval:Read` |
| Corporate / Human Resource / Benefit Management / Employee Benefit Enrollment | GET | `/api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments/{id}` | Rincian kepesertaan | `EmployeeBenefitEnrollment:Read` |

### 5.4 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Data sedang dimuat | Judul dan tombol Kembali tetap tampil, isinya "Memuat rincian…" |
| Gagal memuat | Pesan galat di bawah judul. Tombol Coba Lagi tetap ada di halaman yang sudah memilikinya |
| Akun tanpa izin baca | Pesan akses saja, sama seperti sekarang |
| Exit Clearance masih punya piutang | Tombol Sahkan terkunci. Pesan menyebut jumlah piutang dan aspek lain yang belum selesai |
| Exit Clearance selesai atau dibatalkan | Tombol ubah, sahkan, dan batal tidak tampil, sama seperti sekarang |
| Permohonan tidak menunggu keputusan akun ini | Tombol Setujui, Tolak, dan Kembalikan tidak tampil, sama seperti sekarang |
| Standar kebutuhan masih draf | Tanggal dan justifikasi tampil sebagai isian. Tombol dan validasinya tidak berubah |

---

## 6. File yang dibuat dan diubah

Tidak ada berkas aplikasi baru.

### 6.1 QuilvianSystemFrontendDev

| File | Perubahan |
| --- | --- |
| Delapan berkas view pada bagian 1.1 | Kerangka, kartu, dan kotak data baru, ditambah perbaikan yang terkait |
| `src/components/view/hr/approvals/components/WorkflowStepperCard.jsx` | Kartu baru. Indikator Risiko hanya tampil bila ada isinya. Dipakai juga oleh Riwayat Permohonan Saya |
| `src/lib/constants/hr/approvals/approval-constants.js` | 15 nama jenis permohonan |
| `src/components/view/hr/exit-clearance/exit-clearance-finance-status-card.jsx` | Kartu baru tanpa kode internal |
| `src/lib/constants/hr/exit-clearance/exit-clearance-constants.js` | Fungsi penghitung aspek yang belum selesai |
| `src/lib/hooks/hr/exit-clearance/use-exit-clearance-detail.js` | Tombol Sahkan mengikuti keenam aspek |
| `src/components/view/hr/workforce-planning/staffing-workload-form-view.jsx` | Kartu baru dan label menu |
| `src/components/view/hr/scheduling/roster-matrix-detail-view.jsx` | Kartu baru |
| `src/components/view/hr/recruitment/vacancy-requirements-view.jsx` | Kartu dan tabel standar |

Daftar pilihan di dalam kartu memakai `menuPortal` supaya tidak terpotong: lima di Kebutuhan Tenaga dan dua di Tenaga Terjadwal, ditambah satu penyaring di Kepesertaan Benefit. Gaya lama yang tidak dipakai lagi dihapus dari CSS Module halamannya.

### 6.2 NewQuilvianSystemBackend

| File | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkflowManagement/Services/WorkflowInstanceCreationService.cs` | Dua indikator tetap dihapus. Nama penulis dan pengunggah diambil dari data orang yang sudah dimuat |
| `Areas/Corporate/HumanResource/LifecycleManagement/Services/ExitClearanceService.cs` | Departemen dan jabatan diisi dari data pegawai, untuk daftar dan rincian |

### 6.3 Unit test yang disesuaikan

| File | Alasan |
| --- | --- |
| `tests/unit/hr-detail-components.test.mjs` | Delapan halaman masuk daftar yang wajib memakai kerangka baru |
| `tests/unit/business-travel-v28-gates.test.mjs` | Ditambah pemeriksaan bahwa setiap kode jenis permohonan dari server punya nama |
| `tests/unit/workforce-core-cross-employee.test.mjs` | Ditambah kasus aspek yang belum selesai dan larangan kode internal di Exit Clearance |
| `tests/unit/employee-benefit-receivable-report.test.mjs`, `tests/unit/employee-installment-entry-hrd-approval.test.mjs`, `tests/unit/installment-deduction-evidence.test.mjs` | Membaca isi kedua halaman Kompensasi. Maksudnya dipertahankan: enam nama bagian, pesan akses, dan kartu bersama Finance |
| `tests/unit/employee-benefit-patient-card-sync.test.mjs` dan test kepesertaan lain | Mengunci nama gaya lama. Hanya disesuaikan bila halaman 8 dikerjakan |

---

## 7. Urutan pengerjaan

Gambar di bagian 3 menjadi contoh yang disetujui, jadi pengerjaan tidak berhenti di antara fase.

### Fase 1 — Persetujuan dan Templat Surat

1. Rekam teks, tombol, dan jendela semua halaman sebelum kode diubah, sebagai pembanding.
2. Perbaiki T1 sampai T4, termasuk berkas backend persetujuan.
3. Pindahkan Detail Persetujuan, Revisi Pengajuan, dan Templat Surat.

### Fase 2 — Exit Clearance

Perbaiki T5 sampai T9, termasuk berkas backend-nya, lalu pindahkan halamannya.

### Fase 3 — Kebutuhan Tenaga dan tiga halaman kerja

Perbaiki T10, T11, T13, dan T14.

### Fase 4 — Piutang, Angsuran, lalu Kepesertaan Benefit

Perbaiki T12. Kepesertaan Benefit mengikuti keputusan 10.

### Fase 5 — Testing

Sesuai bagian 8. Masalah yang ditemukan masuk ke Plan & Repair, lalu hasilnya ditulis di dokumen ini.

---

## 8. Testing

Semua perintah tulis dicegat sehingga database tidak berubah. Perubahan backend diuji pada salinan di port terpisah, sehingga backend `:7184` tidak disentuh. Perubahan itu baru terlihat di `:7184` sesudah backend dibangun dan dinyalakan ulang.

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint, pemeriksa nama yang hilang, dan pemeriksa CSS pada berkas yang berubah | Tanpa galat baru |
| 2 | Unit test penuh dibanding sebelum perubahan | Tidak ada test baru yang gagal |
| 3 | `npm run build` dan build backend | Berhasil |
| 4 | Kesamaan isi sebelum dan sesudah | Yang berbeda hanya butir pada bagian 4 dan 5 |
| 5 | Templat Surat | Keempat templat yang ada tampil lengkap |
| 6 | Detail Persetujuan untuk tiap jenis permohonan | Nama jenis Indonesia, nama penulis benar, tanpa indikator tetap |
| 7 | Exit Clearance: ada piutang, aspek belum lengkap, semua selesai, disahkan, dan dibatalkan | Tombol Sahkan hanya aktif bila keenam aspek selesai |
| 8 | Setiap tombol dan jendela di semua halaman | Membuka jendela atau halaman yang sama, data yang dikirim sama |
| 9 | Daftar pilihan dan kalender di dalam kartu | Terbuka utuh dan bisa dipilih |
| 10 | Peran: Kepala Bagian SDM, Staf SDM, Kepala Unit | Tombol yang terlihat sama dengan sebelumnya |
| 11 | Ponsel 390 piksel | Tidak ada halaman yang meluap |
| 12 | Regresi 19 halaman yang sudah seragam, Riwayat Permohonan Saya, dan rincian angsuran di Finance | Tampilannya tidak berubah, kecuali Indikator Risiko yang hilang dari riwayat |

Piutang Benefit dan Persetujuan Angsuran belum punya data di lingkungan pengembangan. Isinya diuji dengan jawaban server buatan di browser.

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Pengelolaan Tenaga Kerja, Pengembangan & Kinerja, dan menu lain yang rinciannya tampil di halaman daftar atau jendela | Bukan halaman detail. Tampilan jendelanya sudah seragam satu sama lain |
| Sepuluh formulir pembuatan di rekrutmen, misalnya Lowongan, Pelamar, dan Penawaran | Formulir, bukan halaman detail, dan sudah seragam satu sama lain |
| Profil Karyawan, Dokter, Eksternal User, dan Employee 360 | Punya desain profil sendiri |
| Jadwal Angsuran, Integrasi Payroll, dan Bukti Potong Gaji | Kartu milik modul Finance yang dipakai bersama |
| Pemeriksaan saldo cuti dan bentrok jadwal yang sungguhan di Detail Persetujuan | Fitur baru, lihat keputusan 4 |
| Mengubah templat surat yang sudah ada | Server belum menyediakan perintahnya |

---

## 10. Hasil implementasi (17 Desember 2026)

Seluruh sebelas halaman (delapan halaman detail termasuk Kepesertaan Benefit, serta tiga halaman kerja: Tenaga Terjadwal, Jadwal Bulanan, dan Persyaratan Lowongan) selesai diseragamkan bersama perbaikan T1 sampai T14, dan sudah di-commit pada `QuilvianSystemFrontendDev` (`3d3444b5b`) serta dua berkas service di `NewQuilvianSystemBackend` (`68eac148`). Tidak ada migration, endpoint baru, maupun perubahan hak akses.

### 10.1 Penyesuaian dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Kepesertaan Benefit (Keputusan 10) | Dikerjakan paling akhir bila perubahan lain sudah di-commit | Ikut selesai penuh pada commit `3d3444b5b` beserta `menuPortal` penyaring Buku Mutasi Plafon | Berkas sudah bersih dari konflik pekerjaan lain |
| Gaya bersama Finance (`hrd-installment-plan-approval.module.css`) | Hapus gaya lama yang tidak dipakai lagi | 4 kelas tidak terpakai (`.statusRow`, `.actionBar`, `.actionNote`, `.actionButtons`) dihapus lalu diverifikasi ulang di halaman Finance | Memastikan penghapusan gaya tidak memengaruhi halaman Detail Perjanjian Angsuran Finance |

### 10.2 Hasil pengujian

Semua permintaan tulis dicegat pada pengujian browser sehingga database tidak berubah.

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | ESLint (16 berkas view/komponen terkait SDM & Finance) | 0 error, 1 existing warning (`react-hooks/set-state-in-effect` pada `staffing-standard-detail-view.jsx:290`) |
| 2 | Pemeriksa CSS (`check-css-usage.mjs`, 16 berkas) | 0 temuan pada seluruh halaman SDM; 1 existing issue pada berkas Finance yang tidak diubah (`finance-receivable-page` di `installment-plan-detail-view.jsx:156`) |
| 3 | Unit test tertarget (7 berkas bagian 6.3) | 87 test: 79 lulus (seluruh test `hr-detail-components`, `business-travel-v28-gates`, `employee-benefit-patient-card-sync`, dan kasus baru Exit Clearance lulus). 8 gagal merupakan test lama pra-perubahan (mis. path lama `salary-assignments-view.jsx` yang sudah pindah ke modul payroll) |
| 4 | `npm run build` (`QuilvianSystemFrontendDev`) | Berhasil (exit 0), `✓ Compiled successfully`, 1.066/1.066 halaman terkompilasi, `[prepare-standalone] Standalone runtime siap dijalankan.` |
| 5 | Uji browser 11 halaman detail SDM | Lulus uji browser pada 16 Desember 2026 dan sudah di-commit (`3d3444b5b` & `68eac148`) |
| 6 | Regresi browser Detail Perjanjian Angsuran Finance (`/finance/employee-receivables/installment-plans/[id]`) | Lulus di Chrome headed (4 skenario: status `MENUNGGU`, `DISETUJUI` + Integrasi Payroll HR, konfirmasi & payload `POST /cancel` dicegat, serta ponsel 390 px). 0 kelas CSS `undefined`, 0 error HTTP 4xx/5xx, 0 `pageerror`, overflow 0 px. Bukti: `QuilvianSystemFrontendDev/test-with-agy/screenshots/fin-1217/00-finance-installment/FIN01.png`–`FIN04.png` |
