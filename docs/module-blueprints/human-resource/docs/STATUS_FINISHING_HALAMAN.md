# Status Finishing Halaman — Sumber Daya Manusia

Catatan resmi halaman mana yang sudah dirapikan mengikuti contoh Unit Layanan (tabel) dan Detail Departemen (detail). Diperbarui oleh skill `quilvian-finishing`; jangan diubah dengan tangan kecuali kolom Catatan.

Terakhir disinkronkan: 2026-12-18

| Status | Arti |
| --- | --- |
| ✅ Selesai | Sudah dirapikan dan lulus uji di browser |
| 🔧 Dikerjakan | Sedang dikerjakan |
| 🔍 Sesuai kode | Kodenya sudah mengikuti contoh, belum diperiksa di browser |
| ⬜ Belum | Belum mengikuti contoh |
| 💠 Desain khusus | Memakai desain sendiri yang sudah disetujui; contoh tidak berlaku |
| ➖ Tidak ada | Halaman ini bukan tabel, atau tidak punya halaman detail |

Hasil audit: temuan *utama* harus diselesaikan, temuan *ringan* sebaiknya sekalian. Tanda ⚠️ berarti halaman yang sudah selesai kembali menyimpang dari contoh.

## Ringkasan

Angka berurutan: selesai / dikerjakan / sesuai kode / belum.

| Menu | Halaman tabel | Halaman detail |
| --- | --- | --- |
| Dashboard SDM | 0 / 0 / 0 / 0 | 0 / 0 / 0 / 0 |
| Kesiapan Data Pegawai | 1 / 0 / 0 / 0 | 0 / 0 / 0 / 0 |
| Master Data | 0 / 0 / 52 / 1 | 0 / 0 / 48 / 3 |
| Siklus Kepegawaian | 10 / 27 / 0 / 0 | 13 / 0 / 0 / 0 |
| Penjadwalan & Kehadiran | 47 / 0 / 0 / 0 | 8 / 0 / 4 / 0 |
| Pengelolaan Tenaga Kerja | 0 / 0 / 0 / 16 | 0 / 0 / 0 / 0 |
| Pengembangan & Kinerja | 0 / 0 / 0 / 15 | 0 / 0 / 0 / 0 |
| Kompensasi & Kesejahteraan | 0 / 0 / 2 / 6 | 3 / 0 / 0 / 0 |
| Tata Kelola & Kepatuhan | 0 / 0 / 1 / 22 | 1 / 0 / 0 / 0 |
| Perencanaan Strategis SDM | 0 / 0 / 0 / 6 | 5 / 0 / 0 / 0 |
| Kotak Masuk Persetujuan Terpadu (V2) | 0 / 0 / 1 / 3 | 0 / 0 / 0 / 0 |
| Layanan SDM & Meja Bantuan | 0 / 0 / 0 / 3 | 1 / 0 / 0 / 0 |
| **Semua** | 58 / 27 / 56 / 72 | 31 / 0 / 52 / 3 |

## Daftar halaman

### Dashboard SDM

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Dashboard SDM | `/hr/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |

### Kesiapan Data Pegawai

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Kesiapan Data Pegawai | `/hr/workforce-core/data-readiness` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | dirapikan sesuai Unit Layanan & lulus uji browser Antigravity (desktop & 390 px) 18 Des 2026 |

### Master Data

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Organisasi & Struktur Jabatan › Struktur Organisasi | `/hr/master-data/organization-unit` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Departemen | `/hr/master-data/organization/departments` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: 1 ringan · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Posisi | `/hr/master-data/organization/positions` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: 1 ringan · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Legal Entity | `/hr/master-data/legal-entity` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Fasilitas Rumah Sakit | `/hr/master-data/hospital-site` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Lokasi Kerja | `/hr/master-data/work-location` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Pusat Biaya | `/hr/master-data/cost-center` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Rumpun Jabatan | `/hr/master-data/job-family` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Level Jabatan | `/hr/master-data/job-level` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Grade Karyawan | `/hr/master-data/employee-grade` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Organisasi & Struktur Jabatan › Uraian Tugas | `/hr/master-data/job-description` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Organisasi & Struktur Jabatan › Atasan Langsung | `/hr/workforce-core/manager-assignments` | 🔍 Sesuai kode | ➖ Tidak ada | Tabel: bersih |  |  |
| Data Karyawan & Perencanaan SDM › Karyawan | `/hr/master-data/employee` | 🔍 Sesuai kode | ⬜ Belum | Tabel: bersih · Detail: 1 utama, 3 ringan |  |  |
| Data Karyawan & Perencanaan SDM › Dokter | `/hr/master-data/doctor` | 🔍 Sesuai kode | ⬜ Belum | Tabel: bersih · Detail: 1 utama, 3 ringan |  |  |
| Data Karyawan & Perencanaan SDM › Eksternal User | `/hr/master-data/external-user` | 🔍 Sesuai kode | ⬜ Belum | Tabel: bersih · Detail: 1 utama, 3 ringan |  |  |
| Data Karyawan & Perencanaan SDM › Persyaratan Berkas Tenaga Kerja | `/hr/master-data/workforce-requirement` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Profesi | `/hr/master-data/profession` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Spesialisasi | `/hr/master-data/specialization` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Kompetensi | `/hr/master-data/competency` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Katalog Kewenangan Klinis | `/hr/master-data/clinical-privilege-catalog` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Persyaratan Kredensial | `/hr/master-data/credentialing-requirement` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Jenis Sertifikasi | `/hr/master-data/certification-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Profesi, Kompetensi & Kredensial › Jenis Lisensi | `/hr/master-data/license-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Jadwal Kerja & Shift › Jadwal Kerja | `/hr/master-data/work-schedule` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Jadwal Kerja & Shift › Kelompok Shift | `/hr/master-data/shift-group` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Jenis Cuti | `/hr/master-data/leave-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Kebijakan Cuti | `/hr/master-data/leave-policy` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Kebijakan Hak Cuti | `/hr/master-data/leave-entitlement-policy` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Kebijakan Sisa Cuti | `/hr/master-data/leave-carry-forward-policy` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Alasan Penyesuaian Cuti | `/hr/master-data/leave-adjustment-reason` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Kebijakan Lembur | `/hr/master-data/overtime-policy` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Cuti & Lembur › Tarif Lembur | `/hr/master-data/overtime-rate` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Benefit Karyawan › Jenis Benefit | `/hr/master-data/benefit-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Benefit Karyawan › Program Benefit | `/hr/master-data/benefit-plan` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Benefit Karyawan › Aturan Kelayakan Benefit | `/hr/master-data/benefit-eligibility-rule` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Kinerja & KPI › Siklus Penilaian Kinerja | `/hr/master-data/performance-cycle` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Kinerja & KPI › Katalog KPI | `/hr/master-data/kpi-catalog` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Kinerja & KPI › Template Penilaian Kinerja | `/hr/master-data/performance-template` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Kinerja & KPI › Skala Penilaian Kinerja | `/hr/master-data/performance-rating-scale` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Pelatihan & Pengembangan › Kategori Pelatihan | `/hr/master-data/training-category` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Pelatihan & Pengembangan › Katalog Pelatihan | `/hr/master-data/training-catalog` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Pelatihan & Pengembangan › Aturan Pelatihan Wajib | `/hr/master-data/mandatory-training-rule` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Disiplin & Hubungan Kerja › Jenis Pelanggaran | `/hr/master-data/violation-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Disiplin & Hubungan Kerja › Jenis Sanksi | `/hr/master-data/sanction-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Disiplin & Hubungan Kerja › Jenis Tindakan Disiplin | `/hr/master-data/disciplinary-action-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Disiplin & Hubungan Kerja › Jenis Kasus Hubungan Karyawan | `/hr/master-data/employee-relation-case-type` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Kategori Workflow | `/hr/master-data/workflow-category` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Definisi Workflow | `/hr/master-data/workflow-definition` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Langkah Workflow | `/hr/master-data/workflow-step` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Matriks Persetujuan | `/hr/master-data/approval-matrix` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Kebijakan Delegasi Persetujuan | `/hr/master-data/approval-delegation-policy` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Alasan Pengajuan | `/hr/master-data/request-reason` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |
| Workflow & Persetujuan › Alasan Penolakan | `/hr/master-data/rejection-reason` | 🔍 Sesuai kode | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih |  |  |

### Siklus Kepegawaian

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Rekrutmen & Seleksi › Permintaan Rekrutmen | `/hr/recruitment/requisitions` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, mobile 390px, belum ada endpoint summary) |
| Rekrutmen & Seleksi › Lowongan Kerja | `/hr/recruitment/vacancies` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, belum ada endpoint summary) |
| Rekrutmen & Seleksi › Pelamar | `/hr/recruitment/candidates` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Rekrutmen & Seleksi › Seleksi Administrasi | `/hr/recruitment/screenings` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Rekrutmen & Seleksi › Tes/Wawancara | `/hr/recruitment/evaluations` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Rekrutmen & Seleksi › Surat Penawaran (Offer) | `/hr/recruitment/offers` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Rekrutmen & Seleksi › Pemantauan MCU Pra-Kerja | `/hr/recruitment/mcu-clearance` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Rekrutmen & Seleksi › Talent Pool Cadangan | `/hr/recruitment/talent-pool` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Penerimaan & Onboarding › Perlu Tindakan | `/hr/lifecycle/worklist` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px) |
| Penerimaan & Onboarding › Serah Terima Onboarding | `/hr/recruitment/handoffs` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Penerimaan & Onboarding › Onboarding Pegawai | `/hr/lifecycle/onboarding-cases` | 🔧 Dikerjakan | 💠 Desain khusus | Tabel: bersih | 2026-12-17 | kode selesai, belum diuji di browser |
| Penerimaan & Onboarding › Pendampingan Klinis | `/hr/lifecycle/clinical-preceptorships` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai (belum ada endpoint summary), belum diuji di browser |
| Penerimaan & Onboarding › Permintaan Akses IT | `/hr/lifecycle/onboarding-access-requests` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai (belum ada endpoint summary), belum diuji di browser |
| Penerimaan & Onboarding › Template Onboarding | `/hr/lifecycle/onboarding-templates` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai (belum ada endpoint summary), belum diuji di browser |
| Penerimaan & Onboarding › Pengaturan Lifecycle | `/hr/lifecycle/settings` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Kontrak & Masa Kerja › Perjanjian Kerja | `/hr/lifecycle/employment-contracts` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai, belum diuji di browser |
| Kontrak & Masa Kerja › Masa Percobaan | `/hr/lifecycle/probations` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai, belum diuji di browser |
| Kontrak & Masa Kerja › Perpanjangan Kontrak | `/hr/lifecycle/contract-renewals` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai, belum diuji di browser |
| Kontrak & Masa Kerja › Perubahan Status Kerja | `/hr/lifecycle/employment-status-changes` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai, belum diuji di browser |
| Kontrak & Masa Kerja › Batch Data Awal Kontrak | `/hr/lifecycle/initial-contract-batches` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai (belum ada endpoint summary), belum diuji di browser |
| Penempatan, Mutasi & Promosi › Perpindahan Unit | `/hr/workforce-core/unit-transfers` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Penempatan, Mutasi & Promosi › Rotasi & Promosi | `/hr/workforce-core/rotation-promotions` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Penempatan, Mutasi & Promosi › Uraian Tugas | `/hr/workforce-core/employee-job-descriptions` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Penempatan, Mutasi & Promosi › Atasan Langsung | `/hr/workforce-core/employee-managers` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Penempatan, Mutasi & Promosi › Batch Penempatan Awal | `/hr/workforce-core/initial-placements` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Administrasi Kepegawaian › Surat Keputusan | `/hr/workforce-core/personnel-actions` | 🔧 Dikerjakan | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Administrasi Kepegawaian › Surat Tugas | `/hr/workforce-core/official-duties` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Administrasi Kepegawaian › Surat Keterangan | `/hr/workforce-core/employee-documents` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Administrasi Kepegawaian › Dokumen Administrasi | `/hr/workforce-core/administrative-documents` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Administrasi Kepegawaian › Pengajuan Perubahan Data | `/hr/workforce-core/employee-profile-changes` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Administrasi Kepegawaian › Penempatan Organisasi | `/hr/workforce-core/organization-assignments` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Administrasi Kepegawaian › Penempatan Jabatan | `/hr/workforce-core/position-assignments` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Administrasi Kepegawaian › Riwayat Kepegawaian | `/hr/workforce-core/employment-histories` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Pemberhentian & Pensiun › Akhir Kontrak | `/hr/separation/contract-expiry` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Pemberhentian & Pensiun › Pengunduran Diri | `/hr/separation/resignations` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Pemberhentian & Pensiun › Pensiun | `/hr/separation/retirements` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Pemberhentian & Pensiun › Pemberhentian | `/hr/separation/terminations` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser |
| Pemberhentian & Pensiun › Serah Terima Pekerjaan | `/hr/separation/handovers` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |
| Pemberhentian & Pensiun › Clearance Pegawai Keluar | `/hr/separation/exit-clearance` | 🔧 Dikerjakan | ➖ Tidak ada | Tabel: bersih | 2026-12-17 | kode selesai 17 Des 2026, belum diuji di browser |

### Penjadwalan & Kehadiran

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Dashboard Kehadiran | `/hr/attendance/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - | 2026-12-17 | Kartu dasbor membuka daftar, bukan halaman detail |
| Master Pola & Jam Kerja › Jenis Shift | `/hr/master-data/shift` | ✅ Selesai | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Master Pola & Jam Kerja › Pola Kerja | `/hr/master-data/shift-pattern` | ✅ Selesai | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Master Pola & Jam Kerja › Kalender Kerja | `/hr/master-data/work-calendar` | ✅ Selesai | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Master Pola & Jam Kerja › Hari Libur | `/hr/master-data/holiday` | ✅ Selesai | 🔍 Sesuai kode | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Master Pola & Jam Kerja › Toleransi Keterlambatan | `/hr/attendance/settings?section=tolerance` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Master Pola & Jam Kerja › Aturan Presensi | `/hr/attendance/settings?section=scan-window` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Rencana Jadwal Dinas › Jadwal Bulanan | `/hr/scheduling/roster` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, mobile 390px) |
| Rencana Jadwal Dinas › Jadwal Per-Unit | `/hr/scheduling/roster?view=unit` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster) |
| Rencana Jadwal Dinas › Penugasan Per-Shift | `/hr/scheduling/roster?status=Published` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster) |
| Rencana Jadwal Dinas › Publikasi Jadwal | `/hr/scheduling/roster?status=Draft` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster) |
| Realisasi & Perubahan Jadwal › Perubahan Shift | `/hr/scheduling/schedule-changes` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Realisasi & Perubahan Jadwal › Tukar Dinas | `/hr/scheduling/shift-swaps` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 |
| Realisasi & Perubahan Jadwal › Penggantian Pegawai | `/hr/scheduling/revisions?type=Replace` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Realisasi & Perubahan Jadwal › Realisasi Jadwal | `/hr/scheduling/realization` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px) |
| Realisasi & Perubahan Jadwal › Riwayat Revisi | `/hr/scheduling/revisions` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Jadwal Piket & On Call › Piket Unit | `/hr/scheduling/on-call` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Jadwal Piket & On Call › Dokter Jaga | `/hr/scheduling/on-call?filter=on-call-type` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view on-call) |
| Jadwal Piket & On Call › Petugas Siaga | `/hr/scheduling/on-call?tab=backups` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view on-call) |
| Jadwal Piket & On Call › Pemanggilan On Call | `/hr/scheduling/on-call/calls` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Presensi Pegawai › Check-In | `/self-services/human-resource/attendance?action=check-in` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Presensi Pegawai › Check-Out | `/self-services/human-resource/attendance?action=check-out` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Presensi Pegawai › Integrasi Mesin Absensi | `/hr/attendance/devices` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Presensi Pegawai › Rekap Kehadiran Harian | `/hr/attendance` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, abort slice diperbaiki) |
| Koreksi Presensi › Lupa Absen | `/self-services/human-resource/attendance-correction?type=missing-scan` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (summary server, berbagi view koreksi ESS) |
| Koreksi Presensi › Kegagalan Perangkat | `/hr/attendance/device-incidents` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Koreksi Presensi › Koreksi Jam | `/self-services/human-resource/attendance-correction?type=time` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (summary server, berbagi view koreksi ESS) |
| Koreksi Presensi › Bukti Pendukung | `/self-services/human-resource/attendance-correction?section=evidence` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (summary server, uji modal & tabel) |
| Koreksi Presensi › Approval | `/hrd/approvals/inbox` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, belum ada search server) |
| Cuti, Izin & Ketidakhadiran › Cuti Tahunan | `/hr/leave/request?type=annual` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Cuti, Izin & Ketidakhadiran › Izin | `/hr/attendance/early-leave` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Cuti, Izin & Ketidakhadiran › Sakit | `/hr/leave/request?type=sick` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Cuti, Izin & Ketidakhadiran › Dispensasi | `/hr/attendance/dispensations` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Cuti, Izin & Ketidakhadiran › Dinas luar | `/hr/attendance/official-duty` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Cuti, Izin & Ketidakhadiran › Tugas Belajar | `/hr/attendance/study-assignments` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Lembur & Penugasan Tambahan › Perintah Lembur | `/hr/self-service/overtime` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (3 tab, belum ada endpoint summary & search server) |
| Lembur & Penugasan Tambahan › Persetujuan Lembur | `/hr/overtime/approvals` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server) |
| Lembur & Penugasan Tambahan › Realisasi Jam Lembur | `/hr/overtime/verifications` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (2 tab, 0 console error, belum ada endpoint summary & search server) |
| Lembur & Penugasan Tambahan › Penugasan Tambahan | `/hr/workforce-core/temporary-assignments` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary) |
| Monitoring Kebutuhan Shift › Kebutuhan Tenaga Per-shift | `/hr/workforce-planning/staffing-standards` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (double-click detail, belum ada endpoint summary) |
| Monitoring Kebutuhan Shift › Tenaga Terjadwal | `/hr/workforce-planning/staffing-workloads` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (double-click detail, belum ada endpoint summary) |
| Monitoring Kebutuhan Shift › Kekurangan Personel | `/hr/workforce-planning/staffing-gaps` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (SummaryGrid, search, pagination) |
| Monitoring Kebutuhan Shift › Pemeriksaan kompetensi | `/hr/scheduling/roster?status=Draft&focus=validation` | ✅ Selesai | ✅ Selesai | Tabel: bersih · Detail: 1 ringan | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster) |
| Verifikasi & Tutup Periode › Verifikasi Jadwal Aktual | `/hr/scheduling/realization?changed=true` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view realisasi) |
| Verifikasi & Tutup Periode › Verifikasi Presensi | `/hr/attendance?exception=open` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view monitoring presensi) |
| Verifikasi & Tutup Periode › Rekap Akhir Bulan | `/hr/attendance/periods` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (summary server, desktop & mobile 390px) |
| Verifikasi & Tutup Periode › Penguncian Periode | `/hr/attendance/periods?status=Open` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view periode presensi) |
| Laporan Kehadiran › Laporan Shift | `/hr/attendance/reports/shift` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, belum ada endpoint summary & search server) |
| Laporan Kehadiran › Kehadiran | `/hr/attendance/reports/attendance` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |
| Laporan Kehadiran › Cuti | `/hr/attendance/reports/leave` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |
| Laporan Kehadiran › Keterlambatan | `/hr/attendance/reports/lateness` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |
| Laporan Kehadiran › Lembur | `/hr/attendance/reports/overtime` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |
| Laporan Kehadiran › Ketidakhadiran | `/hr/attendance/reports/absence` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |
| Laporan Kehadiran › Rekap Per-Unit | `/hr/attendance/reports/unit-summary` | ✅ Selesai | ➖ Tidak ada | Tabel: bersih | 2026-12-18 | Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran) |

### Pengelolaan Tenaga Kerja

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Penjadwalan & Roster › Pengaturan Penjadwalan | `/hr/scheduling/settings` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Presensi & Kehadiran › Koreksi Presensi | `/hr/attendance/corrections` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Cuti & Perizinan › Persetujuan Cuti Staf | `/hr/leave/approval-inbox` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 1 ringan |  |  |
| Cuti & Perizinan › Pemanggilan Darurat (Recall) | `/hr/leave/recalls` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Cuti & Perizinan › Manajemen Saldo Staf | `/hr/leave/balances-admin` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Cuti & Perizinan › Penyesuaian Saldo Cuti | `/hr/leave/adjustments` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Cuti & Perizinan › Rekonsiliasi & Payroll Close | `/hr/leave/reconciliations` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Manajemen Lembur › Eskalasi Direktur Medik | `/hr/overtime/medical-director-inbox` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 1 ringan |  |  |
| Manajemen Lembur › Saldo Cuti Pengganti (CTO) | `/hr/overtime/compensatory-leave` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Manajemen Lembur › Rekonsiliasi & Payroll Close | `/hr/overtime/reconciliations` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Manajemen Lembur › Pengaturan Kebijakan Lembur | `/hr/overtime/settings` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Dasbor Perjalanan Dinas | `/hrd/travel/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Radar Keterlambatan Overdue | `/hrd/travel/overdue-settlements` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Pusat Penugasan & Riwayat SPPD | `/hrd/travel/requests` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Formulir Pengajuan SPPD Baru | `/hrd/travel/requests/create` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Konsol Uang Muka (Advances) | `/hrd/travel/advances` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Lembar Rekonsiliasi Settlement | `/hrd/travel/settlements` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Klaim Biaya Non-Trip Langsung | `/hrd/travel/expenses` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Perjalanan Dinas & Biaya (SPPD) › Matriks Tarif & Kebijakan SPPD | `/hrd/travel/rates-and-policies` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |

### Pengembangan & Kinerja

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Penilaian Kerja › Sasaran Kinerja | `/corporate/hrd/performance/cycles` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 1 ringan |  |  |
| Penilaian Kerja › Indikator Individu | `/corporate/hrd/performance/kpi-catalogs` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Penilaian Kerja › Evaluasi Atasan | `/corporate/hrd/performance/appraisals` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 3 ringan |  |  |
| Penilaian Kerja › Sidang Kalibrasi Manajemen RS | `/corporate/hrd/performance/calibration` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 1 ringan |  |  |
| Penilaian Kerja › Hasil Penilaian | `/corporate/hrd/performance/dashboard` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 1 ringan |  |  |
| Penilaian Kerja › Sanggah Banding Nilai Kinerja | `/corporate/hrd/performance/disputes` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Penilaian Kerja › Tindak Lanjut | `/corporate/hrd/performance/pip` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 1 ringan |  |  |
| Penilaian Kerja › Jenjang Karier Klinis PK I-V | `/corporate/hrd/performance/clinical-ladder` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Dasbor Pelatihan & Radar | `/corporate/hrd/learning/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Rencana Tahunan TNA & Anggaran | `/corporate/hrd/learning/annual-plans` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Manajemen Sesi & Kelas Diklat | `/corporate/hrd/learning/sessions` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Meja Asesmen Teori & OSCE | `/corporate/hrd/learning/assessments` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Registri Portofolio e-Sertifikat | `/corporate/hrd/learning/certificates` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Portofolio 50 SKP Plataran Sehat | `/corporate/hrd/learning/skp-tracker` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 1 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Tata Kelola Ikatan Dinas Retensi | `/corporate/hrd/learning/bonds` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Pendidikan & Pelatihan RS (Diklat) › Master Aturan Wajib STARKES | `/corporate/hrd/learning/mandatory-rules` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |

### Kompensasi & Kesejahteraan

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Data Penggajian Pegawai | `/hr/workforce-core/payroll-data` | 🔍 Sesuai kode | ➖ Tidak ada | Tabel: bersih |  |  |
| Manajemen Manfaat (Benefits) › Dasbor Analitik Manfaat | `/corporate/hrd/benefits/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Manajemen Manfaat (Benefits) › Verifikasi Tanggungan Keluarga | `/corporate/hrd/benefits/dependents` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Manajemen Manfaat (Benefits) › Kepesertaan Benefit Pegawai | `/hr/benefit/enrollments` | 🔍 Sesuai kode | ✅ Selesai | Tabel: bersih · Detail: 3 ringan | 2026-12-17 | Detail lulus uji browser 16 Des |
| Manajemen Manfaat (Benefits) › Buku Besar & Hak Berobat RS | `/corporate/hrd/benefits/inhouse-ledger` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Manajemen Manfaat (Benefits) › Meja Kerja Klaim COB | `/corporate/hrd/benefits/cob-claims` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Manajemen Manfaat (Benefits) › Piutang Benefit Pegawai | `/hr/benefit/receivables` | ⬜ Belum | ✅ Selesai | Tabel: 1 utama · Detail: 2 ringan | 2026-12-17 | Detail lulus uji browser 16 Des |
| Manajemen Manfaat (Benefits) › Persetujuan Perjanjian Angsuran | `/hr/benefit/installment-approvals` | ⬜ Belum | ✅ Selesai | Tabel: 1 utama, 2 ringan · Detail: 2 ringan | 2026-12-17 | Detail lulus uji browser 16 Des |
| Manajemen Manfaat (Benefits) › Katalog Paket Manfaat | `/corporate/hrd/benefits/plans` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |

### Tata Kelola & Kepatuhan

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Kompetensi & Kredensial › Data STR/ SIP | `/corporate/hrd/credentialing/psv` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Kompetensi & Kredensial › Status Kredensial | `/corporate/hrd/credentialing/peer-review` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 3 ringan |  |  |
| Kompetensi & Kredensial › Masa Berlaku Kewenangan | `/corporate/hrd/credentialing/recredentialing-cycle` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Kompetensi & Kredensial › Konsol Sinkronisasi SIMRS EMR | `/corporate/hrd/credentialing/recred-simrs-sync` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Pemantauan Kinerja Klinis › Dashboard Rapor Kinerja Klinis (OPPE) | `/corporate/hrd/performance/clinical-oppe` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Pemantauan Kinerja Klinis › Manajemen Periode & Matriks OPPE | `/corporate/hrd/performance/oppe-periods` | ⬜ Belum | ➖ Tidak ada | Tabel: 4 utama, 2 ringan |  |  |
| Pemantauan Kinerja Klinis › Pusat Deteksi Pemicu FPPE | `/corporate/hrd/performance/fppe-triggers` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Pemantauan Kinerja Klinis › Pemantauan Proctoring FPPE | `/corporate/hrd/performance/fppe-proctoring` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 3 ringan |  |  |
| Pemantauan Kinerja Klinis › Sidang Pleno Putusan FPPE | `/corporate/hrd/performance/fppe-conclusions` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Dasbor Hubungan Industrial & Radar | `/hrd/relations/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Hubungan Industrial & Terminasi › Pelanggaran | `/hrd/relations/incidents` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Pengaduan Staf & Whistleblowing | `/hrd/relations/grievance` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 3 ringan |  |  |
| Hubungan Industrial & Terminasi › Skorsing Investigasi (Paid Suspension) | `/hrd/relations/suspensions` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Risalah Forum Bipartit RS | `/hrd/relations/bipartite` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Tindak Disiplin | `/hrd/relations/sanctions` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Riwayat Penyelesaian | `/hrd/relations/sanctions/history` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Pengajuan PHK & Pesangon PP 35/2021 | `/hrd/relations/separations` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Hubungan Industrial & Terminasi › Exit Clearance Karyawan | `/hr/exit-clearance` | 🔍 Sesuai kode | ✅ Selesai | Tabel: 4 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Dasbor K3RS & Metrik Zero Accident | `/hrd/occupational-health/dashboard` | ➖ Tidak ada | ➖ Tidak ada | - |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Rekam Kesehatan & Fitness to Work | `/hrd/occupational-health/records` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Pusat MCU Berkala STARKES KPS 11 | `/hrd/occupational-health/mcu` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Radar Imunisasi Nakes STARKES | `/hrd/occupational-health/vaccinations` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Pembatasan Tugas (Work Restrictions) | `/hrd/occupational-health/restrictions` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Surveilans Bahaya & Paparan TLD Radiasi | `/hrd/occupational-health/surveillance` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Konsol Tertusuk Jarum CITO (PEP < 4 Jam) | `/hrd/occupational-health/needlestick` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Kesehatan & Keselamatan Kerja RS (K3RS) › Registrasi Insiden KAK/PAK & BPJS JKK | `/hrd/occupational-health/injuries` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |

### Perencanaan Strategis SDM

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Batch Formasi Awal | `/hr/workforce-planning/initial-formation-batches` | ⬜ Belum | ✅ Selesai | Tabel: 3 utama, 2 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |
| Rencana Tahunan | `/hr/workforce-planning/manpower-plans` | ⬜ Belum | ✅ Selesai | Tabel: 3 utama, 2 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |
| Formasi Pegawai | `/hr/workforce-planning/position-formations` | ⬜ Belum | ✅ Selesai | Tabel: 3 utama, 2 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |
| Pengajuan Kebutuhan Tenaga | `/hr/workforce-planning/headcount-requests` | ⬜ Belum | ✅ Selesai | Tabel: 3 utama, 2 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |
| Antrean Rekrutmen | `/hr/workforce-planning/recruitment-queue` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Pengaturan Perencanaan | `/hr/workforce-planning/settings` | ⬜ Belum | ✅ Selesai | Tabel: 1 utama · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |

### Kotak Masuk Persetujuan Terpadu (V2)

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Kotak Masuk Persetujuan | `/hr/workflow/approval-inbox` | 🔍 Sesuai kode | ➖ Tidak ada | Tabel: 3 ringan |  |  |
| Monitoring Overdue & Eskalasi | `/hrd/approvals/overdue` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |
| Pendelegasian Wewenang (Plh) | `/hrd/approvals/delegation` | ⬜ Belum | ➖ Tidak ada | Tabel: 3 utama, 2 ringan |  |  |
| Matriks Alur Persetujuan | `/hrd/approvals/matrix` | ⬜ Belum | ➖ Tidak ada | Tabel: 2 utama, 2 ringan |  |  |

### Layanan SDM & Meja Bantuan

| Menu | Alamat | Tabel | Detail | Hasil audit | Diperbarui | Catatan |
| --- | --- | --- | --- | --- | --- | --- |
| Meja Bantuan & Antrean Tiket | `/corporate/hrd/services/tickets` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Penerbitan Dokumen Resmi | `/corporate/hrd/services/documents` | ⬜ Belum | ➖ Tidak ada | Tabel: 1 utama, 2 ringan |  |  |
| Pengaturan Katalog Layanan & SLA | `/corporate/hrd/services/catalog` | ⬜ Belum | ✅ Selesai | Tabel: 5 utama, 2 ringan · Detail: bersih | 2026-12-17 | Detail lulus uji browser 16 Des |

## Riwayat

- 2026-12-18 — Serah Terima Onboarding (`/hr/recruitment/handoffs`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Perlu Tindakan (`/hr/lifecycle/worklist`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px)
- 2026-12-18 — Talent Pool Cadangan (`/hr/recruitment/talent-pool`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Pemantauan MCU Pra-Kerja (`/hr/recruitment/mcu-clearance`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Surat Penawaran (Offer) (`/hr/recruitment/offers`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Tes/Wawancara (`/hr/recruitment/evaluations`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Seleksi Administrasi (`/hr/recruitment/screenings`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Pelamar (`/hr/recruitment/candidates`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Lowongan Kerja (`/hr/recruitment/vacancies`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, belum ada endpoint summary)
- 2026-12-18 — Permintaan Rekrutmen (`/hr/recruitment/requisitions`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, mobile 390px, belum ada endpoint summary)
- 2026-12-18 — Realisasi Jam Lembur (`/hr/overtime/verifications`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (2 tab, 0 console error, belum ada endpoint summary & search server)
- 2026-12-18 — Rekap Per-Unit (`/hr/attendance/reports/unit-summary`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Ketidakhadiran (`/hr/attendance/reports/absence`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Lembur (`/hr/attendance/reports/overtime`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Keterlambatan (`/hr/attendance/reports/lateness`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Cuti (`/hr/attendance/reports/leave`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Kehadiran (`/hr/attendance/reports/attendance`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view laporan kehadiran)
- 2026-12-18 — Laporan Shift (`/hr/attendance/reports/shift`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, belum ada endpoint summary & search server)
- 2026-12-18 — Penguncian Periode (`/hr/attendance/periods?status=Open`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view periode presensi)
- 2026-12-18 — Rekap Akhir Bulan (`/hr/attendance/periods`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (summary server, desktop & mobile 390px)
- 2026-12-18 — Kekurangan Personel (`/hr/workforce-planning/staffing-gaps`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (SummaryGrid, search, pagination)
- 2026-12-18 — Tenaga Terjadwal (`/hr/workforce-planning/staffing-workloads`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (double-click detail, belum ada endpoint summary)
- 2026-12-18 — Kebutuhan Tenaga Per-shift (`/hr/workforce-planning/staffing-standards`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (double-click detail, belum ada endpoint summary)
- 2026-12-18 — Penugasan Tambahan (`/hr/workforce-core/temporary-assignments`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Persetujuan Lembur (`/hr/overtime/approvals`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Perintah Lembur (`/hr/self-service/overtime`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (3 tab, belum ada endpoint summary & search server)
- 2026-12-18 — Verifikasi Presensi (`/hr/attendance?exception=open`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view monitoring presensi)
- 2026-12-18 — Rekap Kehadiran Harian (`/hr/attendance`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, abort slice diperbaiki)
- 2026-12-18 — Tugas Belajar (`/hr/attendance/study-assignments`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Dinas luar (`/hr/attendance/official-duty`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Dispensasi (`/hr/attendance/dispensations`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Izin (`/hr/attendance/early-leave`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Approval (`/hrd/approvals/inbox`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px, belum ada search server)
- 2026-12-18 — Kegagalan Perangkat (`/hr/attendance/device-incidents`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Bukti Pendukung (`/self-services/human-resource/attendance-correction?section=evidence`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (summary server, uji modal & tabel)
- 2026-12-18 — Koreksi Jam (`/self-services/human-resource/attendance-correction?type=time`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (summary server, berbagi view koreksi ESS)
- 2026-12-18 — Lupa Absen (`/self-services/human-resource/attendance-correction?type=missing-scan`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (summary server, berbagi view koreksi ESS)
- 2026-12-18 — Integrasi Mesin Absensi (`/hr/attendance/devices`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Pemanggilan On Call (`/hr/scheduling/on-call/calls`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Petugas Siaga (`/hr/scheduling/on-call?tab=backups`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view on-call)
- 2026-12-18 — Dokter Jaga (`/hr/scheduling/on-call?filter=on-call-type`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view on-call)
- 2026-12-18 — Piket Unit (`/hr/scheduling/on-call`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Riwayat Revisi (`/hr/scheduling/revisions`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Verifikasi Jadwal Aktual (`/hr/scheduling/realization?changed=true`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view realisasi)
- 2026-12-18 — Realisasi Jadwal (`/hr/scheduling/realization`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop & mobile 390px)
- 2026-12-18 — Penggantian Pegawai (`/hr/scheduling/revisions?type=Replace`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary & search server)
- 2026-12-18 — Tukar Dinas (`/hr/scheduling/shift-swaps`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Perubahan Shift (`/hr/scheduling/schedule-changes`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Pemeriksaan kompetensi (`/hr/scheduling/roster?status=Draft&focus=validation`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster)
- 2026-12-18 — Publikasi Jadwal (`/hr/scheduling/roster?status=Draft`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster)
- 2026-12-18 — Penugasan Per-Shift (`/hr/scheduling/roster?status=Published`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster)
- 2026-12-18 — Jadwal Per-Unit (`/hr/scheduling/roster?view=unit`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (berbagi view roster)
- 2026-12-18 — Jadwal Bulanan (`/hr/scheduling/roster`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (desktop, double-click detail, mobile 390px)
- 2026-12-18 — Hari Libur (`/hr/master-data/holiday`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026 (belum ada endpoint summary)
- 2026-12-18 — Kalender Kerja (`/hr/master-data/work-calendar`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Pola Kerja (`/hr/master-data/shift-pattern`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Jenis Shift (`/hr/master-data/shift`), tabel: ✅ Selesai. Lulus uji browser Antigravity 18 Des 2026
- 2026-12-18 — Rekap Per-Unit (`/hr/attendance/reports/unit-summary`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Ketidakhadiran (`/hr/attendance/reports/absence`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Lembur (`/hr/attendance/reports/overtime`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Keterlambatan (`/hr/attendance/reports/lateness`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Cuti (`/hr/attendance/reports/leave`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Kehadiran (`/hr/attendance/reports/attendance`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Laporan Shift (`/hr/attendance/reports/shift`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Penguncian Periode (`/hr/attendance/periods?status=Open`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Rekap Akhir Bulan (`/hr/attendance/periods`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Kekurangan Personel (`/hr/workforce-planning/staffing-gaps`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Tenaga Terjadwal (`/hr/workforce-planning/staffing-workloads`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Kebutuhan Tenaga Per-shift (`/hr/workforce-planning/staffing-standards`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Penugasan Tambahan (`/hr/workforce-core/temporary-assignments`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Realisasi Jam Lembur (`/hr/overtime/verifications`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Persetujuan Lembur (`/hr/overtime/approvals`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Perintah Lembur (`/hr/self-service/overtime`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Tugas Belajar (`/hr/attendance/study-assignments`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Dinas luar (`/hr/attendance/official-duty`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Dispensasi (`/hr/attendance/dispensations`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Izin (`/hr/attendance/early-leave`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Approval (`/hrd/approvals/inbox`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Kegagalan Perangkat (`/hr/attendance/device-incidents`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Bukti Pendukung (`/self-services/human-resource/attendance-correction?section=evidence`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Koreksi Jam (`/self-services/human-resource/attendance-correction?type=time`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Lupa Absen (`/self-services/human-resource/attendance-correction?type=missing-scan`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Verifikasi Presensi (`/hr/attendance?exception=open`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Rekap Kehadiran Harian (`/hr/attendance`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Integrasi Mesin Absensi (`/hr/attendance/devices`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Pemanggilan On Call (`/hr/scheduling/on-call/calls`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Petugas Siaga (`/hr/scheduling/on-call?tab=backups`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Dokter Jaga (`/hr/scheduling/on-call?filter=on-call-type`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Piket Unit (`/hr/scheduling/on-call`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Verifikasi Jadwal Aktual (`/hr/scheduling/realization?changed=true`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Realisasi Jadwal (`/hr/scheduling/realization`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Penggantian Pegawai (`/hr/scheduling/revisions?type=Replace`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Riwayat Revisi (`/hr/scheduling/revisions`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Tukar Dinas (`/hr/scheduling/shift-swaps`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Perubahan Shift (`/hr/scheduling/schedule-changes`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Pemeriksaan kompetensi (`/hr/scheduling/roster?status=Draft&focus=validation`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Publikasi Jadwal (`/hr/scheduling/roster?status=Draft`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Penugasan Per-Shift (`/hr/scheduling/roster?status=Published`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Jadwal Per-Unit (`/hr/scheduling/roster?view=unit`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Jadwal Bulanan (`/hr/scheduling/roster`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Hari Libur (`/hr/master-data/holiday`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-18 — Kesiapan Data Pegawai (`/hr/workforce-core/data-readiness`), tabel: ✅ Selesai. dirapikan sesuai Unit Layanan & lulus uji browser Antigravity (desktop & 390 px) 18 Des 2026
- 2026-12-18 — Kesiapan Data Pegawai (`/hr/workforce-core/data-readiness`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pemberhentian (`/hr/separation/terminations`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Clearance Pegawai Keluar (`/hr/separation/exit-clearance`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Serah Terima Pekerjaan (`/hr/separation/handovers`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pensiun (`/hr/separation/retirements`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pengunduran Diri (`/hr/separation/resignations`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Akhir Kontrak (`/hr/separation/contract-expiry`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pemberhentian (`/hr/separation/terminations`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Clearance Pegawai Keluar (`/hr/separation/exit-clearance`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Serah Terima Pekerjaan (`/hr/separation/handovers`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pensiun (`/hr/separation/retirements`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pengunduran Diri (`/hr/separation/resignations`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Akhir Kontrak (`/hr/separation/contract-expiry`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Surat Tugas (`/hr/workforce-core/official-duties`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Atasan Langsung (`/hr/workforce-core/employee-managers`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Riwayat Kepegawaian (`/hr/workforce-core/employment-histories`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Penempatan Jabatan (`/hr/workforce-core/position-assignments`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Penempatan Organisasi (`/hr/workforce-core/organization-assignments`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026 (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Dokumen Administrasi (`/hr/workforce-core/administrative-documents`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Surat Keterangan (`/hr/workforce-core/employee-documents`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Batch Penempatan Awal (`/hr/workforce-core/initial-placements`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Pengajuan Perubahan Data (`/hr/workforce-core/employee-profile-changes`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Surat Keputusan (`/hr/workforce-core/personnel-actions`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Rotasi & Promosi (`/hr/workforce-core/rotation-promotions`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Perpindahan Unit (`/hr/workforce-core/unit-transfers`), tabel: 🔧 Dikerjakan. kode selesai 17 Des 2026, belum diuji di browser
- 2026-12-17 — Clearance Pegawai Keluar (`/hr/separation/exit-clearance`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Serah Terima Pekerjaan (`/hr/separation/handovers`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pemberhentian (`/hr/separation/terminations`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pensiun (`/hr/separation/retirements`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pengunduran Diri (`/hr/separation/resignations`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Akhir Kontrak (`/hr/separation/contract-expiry`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Riwayat Kepegawaian (`/hr/workforce-core/employment-histories`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Penempatan Jabatan (`/hr/workforce-core/position-assignments`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Penempatan Organisasi (`/hr/workforce-core/organization-assignments`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pengajuan Perubahan Data (`/hr/workforce-core/employee-profile-changes`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Dokumen Administrasi (`/hr/workforce-core/administrative-documents`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Surat Keterangan (`/hr/workforce-core/employee-documents`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Surat Tugas (`/hr/workforce-core/official-duties`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Surat Keputusan (`/hr/workforce-core/personnel-actions`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Batch Penempatan Awal (`/hr/workforce-core/initial-placements`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Atasan Langsung (`/hr/workforce-core/employee-managers`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Rotasi & Promosi (`/hr/workforce-core/rotation-promotions`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perpindahan Unit (`/hr/workforce-core/unit-transfers`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perpindahan Unit (`/hr/workforce-core/unit-transfers`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Batch Data Awal Kontrak (`/hr/lifecycle/initial-contract-batches`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Perubahan Status Kerja (`/hr/lifecycle/employment-status-changes`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Perpanjangan Kontrak (`/hr/lifecycle/contract-renewals`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Masa Percobaan (`/hr/lifecycle/probations`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Perjanjian Kerja (`/hr/lifecycle/employment-contracts`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Template Onboarding (`/hr/lifecycle/onboarding-templates`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Batch Data Awal Kontrak (`/hr/lifecycle/initial-contract-batches`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Perubahan Status Kerja (`/hr/lifecycle/employment-status-changes`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Perpanjangan Kontrak (`/hr/lifecycle/contract-renewals`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Masa Percobaan (`/hr/lifecycle/probations`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Perjanjian Kerja (`/hr/lifecycle/employment-contracts`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Template Onboarding (`/hr/lifecycle/onboarding-templates`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Permintaan Akses IT (`/hr/lifecycle/onboarding-access-requests`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Pendampingan Klinis (`/hr/lifecycle/clinical-preceptorships`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Onboarding Pegawai (`/hr/lifecycle/onboarding-cases`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Serah Terima Onboarding (`/hr/recruitment/handoffs`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Perlu Tindakan (`/hr/lifecycle/worklist`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Batch Data Awal Kontrak (`/hr/lifecycle/initial-contract-batches`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perubahan Status Kerja (`/hr/lifecycle/employment-status-changes`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perpanjangan Kontrak (`/hr/lifecycle/contract-renewals`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Masa Percobaan (`/hr/lifecycle/probations`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perjanjian Kerja (`/hr/lifecycle/employment-contracts`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Template Onboarding (`/hr/lifecycle/onboarding-templates`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Permintaan Akses IT (`/hr/lifecycle/onboarding-access-requests`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pendampingan Klinis (`/hr/lifecycle/clinical-preceptorships`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Onboarding Pegawai (`/hr/lifecycle/onboarding-cases`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Serah Terima Onboarding (`/hr/recruitment/handoffs`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Perlu Tindakan (`/hr/lifecycle/worklist`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Talent Pool Cadangan (`/hr/recruitment/talent-pool`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Pemantauan MCU Pra-Kerja (`/hr/recruitment/mcu-clearance`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Surat Penawaran (Offer) (`/hr/recruitment/offers`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Tes/Wawancara (`/hr/recruitment/evaluations`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Seleksi Administrasi (`/hr/recruitment/screenings`), tabel: 🔧 Dikerjakan. kode selesai, belum diuji di browser
- 2026-12-17 — Pelamar (`/hr/recruitment/candidates`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Lowongan Kerja (`/hr/recruitment/vacancies`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Permintaan Rekrutmen (`/hr/recruitment/requisitions`), tabel: 🔧 Dikerjakan. kode selesai (belum ada endpoint summary), belum diuji di browser
- 2026-12-17 — Talent Pool Cadangan (`/hr/recruitment/talent-pool`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pemantauan MCU Pra-Kerja (`/hr/recruitment/mcu-clearance`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Surat Penawaran (Offer) (`/hr/recruitment/offers`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Tes/Wawancara (`/hr/recruitment/evaluations`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Seleksi Administrasi (`/hr/recruitment/screenings`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Pelamar (`/hr/recruitment/candidates`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Lowongan Kerja (`/hr/recruitment/vacancies`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Permintaan Rekrutmen (`/hr/recruitment/requisitions`), tabel: 🔧 Dikerjakan. merapikan standar halaman tabel
- 2026-12-17 — Dashboard Kehadiran (`/hr/attendance/dashboard`), detail: ➖ Tidak ada. Kartu dasbor membuka daftar, bukan halaman detail
- 2026-12-17 — Pemeriksaan kompetensi (`/hr/scheduling/roster?status=Draft&focus=validation`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Publikasi Jadwal (`/hr/scheduling/roster?status=Draft`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Penugasan Per-Shift (`/hr/scheduling/roster?status=Published`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Jadwal Per-Unit (`/hr/scheduling/roster?view=unit`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Jadwal Bulanan (`/hr/scheduling/roster`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Pengaturan Katalog Layanan & SLA (`/corporate/hrd/services/catalog`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Approval (`/hrd/approvals/inbox`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Persetujuan Perjanjian Angsuran (`/hr/benefit/installment-approvals`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Piutang Benefit Pegawai (`/hr/benefit/receivables`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Kepesertaan Benefit Pegawai (`/hr/benefit/enrollments`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Exit Clearance Karyawan (`/hr/exit-clearance`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Tenaga Terjadwal (`/hr/workforce-planning/staffing-workloads`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Kebutuhan Tenaga Per-shift (`/hr/workforce-planning/staffing-standards`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Pengaturan Perencanaan (`/hr/workforce-planning/settings`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Pengajuan Kebutuhan Tenaga (`/hr/workforce-planning/headcount-requests`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Formasi Pegawai (`/hr/workforce-planning/position-formations`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Rencana Tahunan (`/hr/workforce-planning/manpower-plans`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Batch Formasi Awal (`/hr/workforce-planning/initial-formation-batches`), detail: ✅ Selesai. Detail lulus uji browser 16 Des
- 2026-12-17 — Onboarding Pegawai (`/hr/lifecycle/onboarding-cases`), detail: 💠 Desain khusus. Tampilan ringkas Onboarding disetujui 15 Des
- 2026-12-17 — Surat Keputusan (`/hr/workforce-core/personnel-actions`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Batch Data Awal Kontrak (`/hr/lifecycle/initial-contract-batches`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Masa Percobaan (`/hr/lifecycle/probations`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Perjanjian Kerja (`/hr/lifecycle/employment-contracts`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Template Onboarding (`/hr/lifecycle/onboarding-templates`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Pendampingan Klinis (`/hr/lifecycle/clinical-preceptorships`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Talent Pool Cadangan (`/hr/recruitment/talent-pool`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Pemantauan MCU Pra-Kerja (`/hr/recruitment/mcu-clearance`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Surat Penawaran (Offer) (`/hr/recruitment/offers`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Seleksi Administrasi (`/hr/recruitment/screenings`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Pelamar (`/hr/recruitment/candidates`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Lowongan Kerja (`/hr/recruitment/vacancies`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
- 2026-12-17 — Permintaan Rekrutmen (`/hr/recruitment/requisitions`), detail: ✅ Selesai. Detail lulus uji browser 15 Des
