# Rencana Pembersihan Data Uji Siklus Kepegawaian (DB dev)

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Database | DB dev `QuilvianNewDevHamzah` |
| Status | **Menunggu persetujuan.** Belum ada data yang dihapus; inventaris di bawah dibuat dengan sesi baca-saja |
| Asal data | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md), [PLAN-REPAIR-038](plan-repair/plan-repair-038-uji-ulang-live-perbaikan-033-037.md), [PLAN-REPAIR-039](plan-repair/plan-repair-039-fast-track-mcu-kode-aturan-dan-pesan-dialog.md), [PLAN-REPAIR-040](plan-repair/plan-repair-040-penutupan-otomatis-akun-mantan-pegawai.md) |

> **Tambahan 15 Desember 2026.** Uji lanjutan ([planning bagian 10.7](PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md)) menambah data yang **belum** masuk hitungan 480 baris di bawah:
> pegawai EMP-RSMMC-00065 s.d. 00076 dan Yoga (semua bernama "… Uji Siklus"), REQ-000004, JRQ-000005, VAC-000005, BATCH-INIT-20261215-0001/0002, ICB-2026-000004/000005, serta kontrak, koreksi, SK, pensiun, dan pemberhentiannya.
> Sebelum pembersihan, nomor-nomor ini harus ditambahkan ke daftar akar skrip inventaris, lalu inventaris dijalankan ulang.

---

## 1. Ringkasan

Data uji berjumlah **480 baris di 69 tabel**. Rekomendasinya: hapus permanen dengan satu skrip SQL dalam satu transaksi, sesudah dicadangkan, lalu pulihkan tiga data asli yang ikut berubah.

Menghapus lewat layar tidak cukup. Sebagian besar data ini (kontrak aktif, SK yang sudah diterapkan, riwayat) sengaja tidak punya tombol hapus, dan penghapusan biasa hanya menandai baris sebagai terhapus.

## 2. Yang dihapus

### 2.1 Orang

| Pegawai uji | Kode pegawai | Profil | Akun login |
| --- | --- | --- | :---: |
| Rani Uji Siklus | EMP-RSMMC-00061 | WFP-20261211-0002 | 1 (aktif) |
| Wulan Uji Siklus | EMP-RSMMC-00062 | WFP-20261211-0003 | 1 (nonaktif sejak 14 Desember) |
| Hadi Uji Siklus | EMP-RSMMC-00063 | WFP-20261211-0004 | 1 (aktif) |
| Bima Uji Siklus | EMP-RSMMC-00064 | WFP-20261214-0001 | 1 (aktif) |

Bila pembersihan belum dijalankan, Rani, Bima, dan Hadi ditutup otomatis pada 12 Januari, 21 Januari, dan 1 Februari 2027. Itu tidak mengubah rencana ini; hanya menambah beberapa baris riwayat dan pemberitahuan.

Pelamar yang tidak menjadi pegawai: **Dodi** (CAN-20261211-0003). **Sari** (CAN-20261214-0001) sedang onboarding (ONB-2026-000005), sudah punya profil WFP-20261214-0002 dan satu akun login yang belum aktif.

### 2.2 Dokumen dan master uji

| Jenis | Nomor |
| --- | --- |
| Formasi | REQ-000003 |
| Permintaan rekrutmen | JRQ-000002, JRQ-000003, JRQ-000004 |
| Lowongan | VAC-000002, VAC-000003, VAC-000004 |
| Template | TPL-UJI-1211 (onboarding), TPL-OFB-UJI-1214 (offboarding), keduanya sudah nonaktif |

### 2.3 Jumlah baris per kelompok

| Kelompok | Baris | Tabel utama |
| --- | ---: | --- |
| Rekrutmen | 93 | `HrdCandidate` 6, `HrdCandidateApplication` 8, `HrdCandidateDocument` 24, `HrdCandidateEvaluation` 10, `HrdCandidateScreening` 6, `HrdCandidateHiringHandoff` 5, `HrdJobOffer` 5, `HrdJobOfferApproval` 10, `HrdPreEmploymentMedicalCheck` 5, `HrdTalentPool` 2, `HrdJobVacancy` 3, `HrdJobRequisition` 3, `HrdHeadcountRequest` 1, `HrdHeadcountRequestSeat` 2, dan 3 baris turunan formasi |
| Onboarding, kontrak, masa percobaan | 124 | `HrdOnboardingCase` 5, `HrdOnboardingCaseItem` 95, `HrdOnboardingAccessRequest` 8, `HrdClinicalPreceptorship` 3 + pembimbing 3, `HrdProbation` 1 + penilaian 1, `HrdContractDecision` 2, template 6 |
| Pegawai & profil | 92 | `MstEmployee` 4, `MstWorkforceProfile` 5, `AspNetUsers` 5, `WfpDocument` 32, penempatan, jabatan, kontrak, riwayat, gaji, alamat, kredensial, kesehatan, atasan |
| Presensi | 47 | `HrdAttendanceDaily` 11, `HrdAttendanceDailySegment` 9, `HrdAttendanceException` 27 |
| Administrasi kepegawaian | 25 | `HrdPersonnelActionOrder` 6 + lampiran 6, surat tugas 1, surat keterangan 4, perubahan data 8 |
| Pemberhentian | 35 | `TrxEmployeeSeparation` 5, `TrxExitClearance` 3, `HrdExitClearanceProcess` 2 + butir 10, pesangon 2, resign 2, pensiun 1, serah terima 2 + tugas 8 |
| Persetujuan | 60 | `TrxWorkflowInstance` 6 beserta langkah, penyetuju, tindakan, komentar, dan riwayatnya |
| Pemberitahuan | 4 | `HrdNotification` tentang pemisahan pegawai uji |

> Rincian per tabel dihasilkan ulang oleh `test-with-agy/scripts/skc-1214-39e-inventaris.py` (baca-saja). Jalankan lagi sesaat sebelum pembersihan, karena presensi harian pegawai uji bertambah setiap hari.

## 3. Data asli yang harus dipulihkan

Tiga hal ini milik data asli dan berubah karena uji. Menghapus data uji saja akan membuatnya salah.

| Data asli | Keadaan sekarang | Dikembalikan menjadi |
| --- | --- | --- |
| Kursi REQ-000001 no. 1 (Perawat IGD) | Terisi oleh Rani | Terbuka. Kursi no. 2 sudah terisi sejak 10 Desember dan tidak disentuh; status formasi tetap *Terisi Sebagian* |
| Kursi REQ-000002 no. 1 dan 2 (Apoteker) | Terisi oleh Wulan dan Hadi | Terbuka. Lowongan VAC-000001 dan JRQ-000001 tetap ada |
| Formasi jabatan Perawat IGD versi 1 (2 kursi) | Ditutup 13 Desember, diganti versi 2 (4 kursi) dari REQ-000003 | Versi 2 dihapus, tanggal akhir versi 1 dikosongkan |

## 4. Yang tidak disentuh

- Penetapan kepala unit yang dilengkapi saat uji, karena itu data asli.
- Izin jabatan yang sudah Anda setujui (Kepala Ruangan, Kepala Instalasi Farmasi, Kepala Bagian SDM, Staf Administrasi Kepegawaian).
- Batch kontrak ICB-2026-000001 dan -000002, serta pekerjaan Pelengkapan Data Pegawai.
- Penghitung nomor dokumen. Nomor berikutnya melanjutkan urutan, jadi ada celah nomor.
- Log audit dan notifikasi yang tidak terkait pegawai uji.

## 5. Langkah

1. Anda menyetujui rencana ini dan memilih waktu. Backend dihentikan selama pembersihan supaya pekerjaan latar tidak menulis data baru.
2. Inventaris dijalankan ulang. Bila ada tabel baru atau data yang bukan milik uji, pembersihan berhenti dan dilaporkan.
3. Semua baris yang akan dihapus dan dipulihkan disalin ke berkas cadangan lokal.
4. Skrip SQL dijalankan dulu dengan `ROLLBACK` di akhir untuk mencocokkan jumlah baris per tabel.
5. Jumlah cocok → dijalankan sekali lagi dengan `COMMIT`. Satu kegagalan membatalkan semuanya.
6. Berkas unggahan milik data uji (24 dokumen pelamar dan lampiran turunannya) dihapus dari penyimpanan berdasarkan daftar kunci di cadangan.
7. Pemeriksaan: tidak ada nama "Uji Siklus" tersisa, tiga data asli pulih, daftar Pegawai, Formasi, dan Lowongan terbuka tanpa galat.

## 6. Risiko

| Risiko | Penjagaan |
| --- | --- |
| Data asli ikut terhapus | Hanya baris yang terhubung ke enam orang dan dokumen di bagian 2; daftar ID dicocokkan dengan cadangan |
| Baris yatim tertinggal | Inventaris mengikuti kolom ID di semua tabel, tidak hanya relasi resmi |
| Salah database | Skrip memeriksa nama database sebelum menulis |

## 7. Yang perlu diputuskan

| No | Pertanyaan | Rekomendasi |
| ---: | --- | --- |
| 1 | Hapus permanen atau cukup nonaktifkan empat akun dan pegawai uji? | Hapus permanen. Bila hanya dinonaktifkan, pegawai uji tetap ikut terhitung di riwayat dan rekap kepegawaian |
| 2 | Kapan? | Kapan saja. Penutupan otomatis yang memakai pegawai uji ini sudah selesai diuji ([PLAN-REPAIR-040](plan-repair/plan-repair-040-penutupan-otomatis-akun-mantan-pegawai.md)) |
