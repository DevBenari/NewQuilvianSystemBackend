# Hak Akses Dokter

| Butir | Keterangan |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Status | **Rujukan.** Belum ada hak akses, peran, atau penempatan yang diubah |
| **Keputusan pemilik (15 Desember 2026)** | **Peran SuperAdmin tidak dicabut dan akun SuperAdmin tidak dihapus**, termasuk pada akun dokter. Bagian yang mengusulkan pencabutan sudah dibatalkan |
| Pembaca | Admin Akses Role, Bagian SDM, dan Komite Medik |
| Asal | Temuan T15 pada [plan-repair-043](plan-repair/plan-repair-043-reset-sandi-pegawai-dan-dokter.md) |
| Data | Database dev `QuilvianNewDevHamzah`, dibaca 14 Desember 2026 |

## 1. Ringkasan

Dokter cukup memegang **77 sampai 112 izin**, tergantung jabatannya. Saat ini setiap jabatan dokter memegang
**1.593 izin**, termasuk payroll, akuntansi, dan seluruh master data SDM.

Daftar izin ini berlaku bagi akun dokter **tanpa** peran SuperAdmin. Akun SuperAdmin selalu dapat membuka semua menu, apa pun
izin jabatannya. Akses luas dokter saat ini datang dari tiga tempat:

| Sumber akses berlebih | Keadaan sekarang | Yang perlu dilakukan |
| --- | --- | --- |
| Peran akun | 11 dari 12 dokter aktif berperan SuperAdmin dan Supervisor | **Dibiarkan**, sesuai keputusan pemilik |
| Penempatan tambahan | 10 dokter ditempatkan sebagai Manajer HR, 2 dokter di Finance | Hapus penempatan itu |
| Izin jabatan | Dokter Umum, Dokter Spesialis, dan Dokter IGD masing-masing memegang 1.593 dari 2.858 izin aktif | Ganti dengan paket di bagian 3 |

## 2. Cara izin dokter dihitung

Izin diberikan kepada pasangan **Departemen + Jabatan**, bukan kepada orang. Dokter dengan dua penempatan aktif
memegang gabungan izin keduanya. Karena itu:

- dokter spesialis yang juga jaga IGD diberi penempatan kedua **Medis / Dokter IGD**, bukan izin tambahan di jabatan
  Dokter Spesialis;
- izin khusus, misalnya mengesahkan bacaan radiologi, diberikan lewat jabatan tersendiri (bagian 4).

Izin hanya menentukan layar dan tombol yang boleh dipakai. Pasien mana yang boleh ditulis tetap dijaga terpisah,
misalnya hanya DPJP aktif yang boleh memutuskan pulang dan menandatangani resume.

## 3. Paket izin per jabatan

| Jabatan (Departemen Medis) | Paket | Jumlah izin |
| --- | --- | ---: |
| Dokter Umum | A + B + C | 110 |
| Dokter Spesialis | A + B + C + C1 | 112 |
| Dokter IGD | A + D | 77 |
| Dokter Spesialis yang juga jaga IGD (dua penempatan) | A + B + C + C1 + D | 121 |

Nama modul, menu, dan aksi di bawah sama dengan yang tampil di **Manajemen Role → Akses Role**.

### Paket A: dasar, untuk semua dokter (59 izin)

| Modul di Akses Role | Menu | Aksi yang dicentang | Dipakai untuk |
| --- | --- | --- | --- |
| Health Service Blood Bank Management | Blood Order | `Read`, `Create` | Pesanan darah |
| Health Service Clinical | Patient Assessment | `Read`, `Create`, `Update`, `Complete` | Kajian medis |
| Health Service Clinical | Doctor Consultation | `Read`, `Create`, `WriteSoap`, `Update`, `Cancel` | Catatan dokter (SOAP) |
| Health Service Clinical | Patient Integrated Progress Note | `Read`, `Create`, `Update` | Catatan terpadu (CPPT) |
| Health Service Clinical | Patient Diagnosis | `Read`, `Create`, `Update`, `SetPrimary`, `Cancel` | Diagnosis |
| Health Service Clinical | Patient Allergy | `Read`, `Create` | Alergi pasien |
| Health Service Clinical | Patient Vital Sign | `Read`, `Create`, `Update` | Tanda vital |
| Health Service Clinical | Patient Procedure | `Read`, `Create`, `RemoveDraft` | Tindakan |
| Health Service Clinical | Diagnosis Recommendation Resolver | `Read` | Saran terapi dari diagnosis |
| Health Service Clinical | Prescribing Drug | `Read` | Pencarian obat saat meresepkan |
| Health Service Hemodialysis Management | Hemodialysis Order | `Read`, `Create` | Pesanan hemodialisa |
| Health Service Laboratory Management | Lab Order | `Read`, `Create`, `Update` | Pesanan laboratorium, tanda cito, pembatalan |
| Health Service Laboratory Management | Lab Catalog | `Read` | Pilihan pemeriksaan lab |
| Health Service Laboratory Management | Lab Examination | `Read` | Hasil laboratorium |
| Health Service Master Data | Diagnosis | `Read` | Kamus diagnosis (ICD) |
| Health Service Master Data | Procedure | `Read` | Kamus tindakan |
| Health Service Master Data | Drug | `Read` | Informasi klinis obat |
| Health Service Master Data | Blood Component | `Read` | Pilihan komponen darah |
| Health Service Medical Record | Medical Record | `Read` | Daftar rekam medis pasien |
| Health Service Medical Record | Clinical Document Integrity | `Read`, `Update` | Catatan Saya dan penandatanganan |
| Health Service Medical Record | Clinical Note Addendum | `Read`, `Create` | Koreksi catatan yang sudah final |
| Health Service Nutrition Management | Nutrition Order | `Read`, `Create` | Konsultasi gizi |
| Health Service Pharmacy Management | Prescription | `Read`, `Create` | Resep |
| Health Service Pharmacy Management | Prescription Template | `Read`, `Create`, `Delete` | Template resep |
| Health Service Radiology Management | Rad Order | `Read`, `Create` | Pesanan radiologi |
| Health Service Radiology Management | Rad Study | `Read` | Pilihan modalitas radiologi |
| Health Service Radiology Management | Rad Report | `Read` | Hasil bacaan radiologi |
| Self Services | Profile | `Read`, `Update`, `Delete` | Profil sendiri: foto dan ganti kata sandi |

### Paket B: rawat jalan (16 izin)

| Modul di Akses Role | Menu | Aksi yang dicentang | Dipakai untuk |
| --- | --- | --- | --- |
| Health Service Billing Management | Encounter Billing Summary | `Read` | Ringkasan biaya kunjungan pasien ini |
| Health Service Clinical | Doctor Certificate | `Read`, `Create`, `Update` | Surat dokter (sakit, sehat, rujukan) |
| Health Service Clinical | Patient Procedure | `Select` | Memilih tindakan saat konsultasi |
| Health Service Master Data | Drug Unit Conversion | `Read` | Satuan obat |
| Health Service Master Data | Measurement | `Read` | Satuan ukuran resep |
| Health Service Pharmacy Management | Prescription Workspace | `Read`, `Update` | Lembar resep rawat jalan |
| Health Service Registration Management | Doctor Queue | `Read`, `Call`, `StartConsultation`, `Skip`, `Requeue`, `NoShow`, `FinishConsultation` | Antrean pasien poliklinik |

Butir **Billing Invoice** sengaja tidak diberikan. Izin itu membuka tagihan semua pasien, sedangkan dokter hanya perlu
ringkasan biaya kunjungan yang sedang ditangani.

### Paket C: rawat inap (35 izin)

| Modul di Akses Role | Menu | Aksi yang dicentang | Dipakai untuk |
| --- | --- | --- | --- |
| Health Service Blood Bank Management | Blood Order | `VerifyInstruction` | Verifikasi instruksi darah |
| Health Service Clinical | Doctor Consultation | `Complete` | Menyelesaikan catatan |
| Health Service Clinical | Patient Assessment | `Amend` | Amandemen kajian medis |
| Health Service Clinical | Clinical Instrument Configuration | `Read` | Instrumen skor klinis |
| Health Service Clinical | Daily Observation | `Read` | Ringkasan observasi harian |
| Health Service Clinical | Physician Visit | `Read`, `Create`, `Update`, `Cancel` | Visite |
| Health Service Clinical | Patient Procedure | `Edit`, `Cancel`, `Verify` | Ubah, batal, dan verifikasi instruksi tindakan |
| Health Service Inpatient | Inpatient Census | `Read` | Daftar pasien rawat inap |
| Health Service Inpatient | InpatientEpisode | `Read` | Kepala konteks pasien dan DPJP |
| Health Service Inpatient | Inpatient Bed Occupancy | `Read` | Lokasi bed pasien |
| Health Service Inpatient | Inpatient Discharge | `Read`, `Update`, `Sign` | Keputusan pulang dan resume medis |
| Health Service Inpatient | Inpatient Billing Operational | `Read` | Status kasir di tab Resume, tanpa nominal |
| Health Service Laboratory Management | Lab Order | `Verify` | Verifikasi instruksi lab (Perlu Review) |
| Health Service Master Data | Service Unit | `Read` | Pilihan poliklinik kontrol |
| Health Service Master Data | Doctor Schedule | `Read` | Pilihan dokter kontrol (lihat bagian 6, H3) |
| Health Service Nutrition Management | Nutrition Order | `VerifyInstruction` | Verifikasi instruksi gizi |
| Health Service Nutrition Management | Nutrition Patient Diet | `VerifyInstruction` | Verifikasi instruksi diet |
| Health Service Operating Room Management | Operating Room Case | `Read` | Ringkasan pascaoperasi |
| Health Service Operating Room Management | OperatingRoomHandover | `Read` | Serah terima dari kamar operasi |
| Health Service Pharmacy Management | Prescription | `Update` | Membatalkan resep |
| Health Service Pharmacy Management | Sliding Scale Order | `Read`, `Create`, `Update` | Instruksi insulin skala geser |
| Health Service Pharmacy Management | Sliding Scale Template | `Read` | Template skala geser |
| Health Service Pharmacy Management | Medication Reconciliation | `Read`, `Decide` | Rekonsiliasi obat |
| Health Service Radiology Management | Rad Order | `Verify`, `Cancel` | Verifikasi instruksi dan batal pesanan radiologi |

### Paket C1: khusus DPJP rawat inap (2 izin)

| Modul di Akses Role | Menu | Aksi yang dicentang | Dipakai untuk |
| --- | --- | --- | --- |
| Health Service Clinical | Patient Integrated Progress Note | `Verify` | Verifikasi CPPT, hanya DPJP |
| Health Service Medical Record | Clinical Note Addendum | `CreateAsSubstitute` | Koreksi atas nama dokter yang berhalangan, hanya DPJP |

### Paket D: IGD (18 izin)

| Modul di Akses Role | Menu | Aksi yang dicentang | Dipakai untuk |
| --- | --- | --- | --- |
| Health Service Clinical | Doctor Consultation | `Complete` | Menyelesaikan catatan |
| Health Service Clinical | Patient Assessment | `Amend` | Amandemen kajian medis |
| Health Service Clinical | Patient Integrated Progress Note | `Verify` | Verifikasi CPPT oleh DPJP IGD |
| Health Service Clinical | Clinical Instrument Configuration | `Read` | Instrumen skor klinis |
| Health Service Clinical | Patient Procedure | `Cancel` | Batal tindakan |
| Health Service Emergency Installation Management | Emergency Visit | `Read` | Daftar pasien IGD |
| Health Service Emergency Installation Management | Emergency Doctor Assignment | `Read` | DPJP IGD aktif |
| Health Service Emergency Installation Management | Emergency Disposition | `Read`, `Create`, `Update` | Tindak lanjut pasien IGD |
| Health Service Emergency Installation Management | Emergency Disposition Type | `Read` | Pilihan jenis tindak lanjut |
| Health Service Emergency Installation Management | Emergency Admission Request | `Read`, `Sign` | Form Permintaan Rawat Inap: baca dan tanda tangan |
| Health Service Laboratory Management | Lab Order | `Verify` | Verifikasi instruksi lab (Perlu Review) |
| Health Service Master Data | Service Unit | `Read` | Pilihan unit tujuan |
| Health Service Pharmacy Management | Prescription | `Update`, `Stop` | Batal dan hentikan resep |
| Health Service Radiology Management | Rad Order | `Verify` | Verifikasi instruksi radiologi (Perlu Review) |

## 4. Dokter dengan tugas khusus

Jangan masukkan izin berikut ke jabatan Dokter Spesialis, karena semua spesialis akan ikut memegangnya. Buat jabatan
tersendiri, lalu berikan sebagai penempatan tambahan kepada dokter yang bertugas.

| Tugas | Izin tambahan |
| --- | --- |
| Dokter radiologi | Rad Order: `Read`; Rad Study: `Read`; Rad Report: `Read`, `Create`, `Update`, `Validate`, `Release`, `Amend`, `ActAsRadiologist` |
| Dokter laboratorium | Lab Order: `Read`; Lab Worklist: `Read`; Lab Monitoring: `Read`; Lab Examination: `Read`, `Update`; LabExaminationResult: `Validate`, `Return`; Lab Pathology Parameter: `Read`; Lab Pathology Category: `Read`; Lab Critical Event: `Read`, `Report` |
| Dokter hemodialisa | Hemodialysis Order: `Read`, `Reject`; Hemodialysis Episode: `Read`; Hemodialysis Eligibility: `Read`, `Decide`; Hemodialysis Prescription: `Read`, `Create`, `Update`, `Activate`, `Cancel`; Hemodialysis Isolation: `Read`, `Decide`; Hemodialysis Serology: `Read`; Hemodialysis Vascular Access: `Read`, `Update`; Hemodialysis Session: `Read`, `OverrideChecklist`; Hemodialysis Observation: `Read`; Hemodialysis Medication: `Read`; Hemodialysis Record: `Finalize` |
| Dokter MCU | Mcu Order: `Read`; Mcu Reference Data: `Read`; Mcu Examination: `Read`, `Start`, `Update`, `AddComponent`, `CancelComponent`; Mcu Resume: `Read`, `Update`, `Approve`, `Reopen` |
| Dokter rehabilitasi medik (Sp.KFR) | Rehab Request: `Read`, `Disposition`; Rehab Lookup: `Read`; Rehab Episode: `Read`; Rehab Medical Assessment: `Read`, `Create`, `Update`, `Sign`; Rehab Discipline Assessment: `Read`; Rehab Goal: `Read`, `Create`, `Update`; Rehab Education: `Read`, `Create`, `Update`, `Sign`; Rehab Program: `Read`, `Stop`; Rehab Session: `Read`; Rehab Progress Review: `Read`, `Create`, `Update`, `Sign`; Rehab Discharge Summary: `Read`, `Update`, `Sign` |
| Dokter bank darah (jabatan sudah ada) | Blood Order: `Read`; Blood Group Exam: `Read`, `ResolveConflict`; Blood Unit: `Read`, `EmergencyIssue`, `ApproveCorrection`, `ResolveReallocate` |
| Dokter operator bedah | Operating Room Case: `Read`; Operating Room Schedule: `Read`; Operating Room Preparation: `Read`; OperatingRoomExecution: `Update` |
| Dokter anestesi | Operating Room Case: `Read`; Operating Room Schedule: `Read`; Operating Room Preparation: `Read`; OperatingRoomAnesthesia: `Read`, `Update` |

Isi baris radiologi sampai bank darah mengikuti kontrak modul masing-masing. Izin `Read` ditambahkan bila layarnya
membutuhkan. Untuk radiologi, kontraknya hanya menyebut pengesahan; `Release` dan `Amend` adalah usulan. **Baris bedah dan anestesi adalah usulan**, karena kontrak modul Operasi belum menetapkan pembagian peran.

## 5. Perbaikan per dokter di database dev

Bagian ini hanya diperlukan bila penempatan dokter ingin dirapikan. Empat dokter tidak punya penempatan Medis sama sekali.
Mereka tetap dapat membuka layar dokter karena berperan SuperAdmin.

> **Simpan dulu, baru hapus.** Akses lama para dokter belum tersambung ke data penempatannya. Bila penempatan langsung
> dihapus, barisnya hilang dari layar tetapi **aksesnya tetap hidup**. Sambungan dibuat otomatis saat data dokter disimpan.
> Jadi perbaiki tanggal lahir dan simpan dulu, lalu hapus penempatannya. Penempatan bertanda † tidak tercatat di data
> penempatan: tambahkan dulu penempatan yang sama, simpan, lalu hapus.

| Kode | Dokter | Penempatan sekarang | Yang diubah |
| --- | --- | --- | --- |
| 00001 | dr. Ranger Biru | Dokter Umum, Manajer HR | Hapus Manajer HR, juga Staff Finance yang tersisa di data penempatan |
| 00002 | dr. Rendy Pangalila | Dokter Umum, Manajer HR† | Hapus Manajer HR |
| 00003 | dr. Dewi Lestari (Anak) | Manajer HR (utama), Dokter Umum† | **Tambah Dokter Spesialis (utama)**; hapus Manajer HR dan Dokter Umum |
| 00004 | dr. Bagus Purnama Sanjaya | Dokter Spesialis, Manajer HR | Hapus Manajer HR |
| 00005 | dr. Sinta Jojo | **Hanya** Manajer HR | **Tambah Dokter Spesialis (utama)**; hapus Manajer HR |
| 00006 | dr. Arif Lesmana | **Hanya** Manajer HR | **Tambah Dokter Spesialis (utama)**; hapus Manajer HR |
| 00007 | dr. Maya Permata Sari | Dokter Spesialis, Manajer HR | Hapus Manajer HR |
| 00008 | dr. Joni Abraham Pratama | **Hanya** Manajer HR | **Tambah Dokter Spesialis (utama)**; hapus Manajer HR |
| 00009 | dr. Nadia Anggun Hutajulu | Dokter Spesialis, Manajer HR | Hapus Manajer HR |
| 00010 | dr. Fajar Rama Ragussa | **Hanya** Manajer Finance, Staff Finance, Manajer HR, Staff HR† | **Tambah Dokter Spesialis (utama)**; hapus keempatnya |
| 00012 | dr. Lolo Palolo | Dokter Spesialis, Manajer Finance, Staff Finance† | Hapus kedua penempatan Finance |
| 00014 | dr. Bambang Sudiro | Dokter Spesialis | Tidak ada; akun ini tidak berperan SuperAdmin |

Selain itu:

- Tanggal lahir 11 dokter pertama masih 2026 dan harus diganti dengan tanggal sebenarnya. Tanpa itu, Reset Sandi ditolak.
- Belum ada dokter yang ditempatkan sebagai Dokter IGD.

## 6. Batasan bagi dokter yang bukan SuperAdmin

Dokter yang berperan SuperAdmin tidak terkena batasan ini.

| No | Perubahan | Sifat | Tindakan |
| --- | --- | --- | --- |
| H1 | Surat Dokter, tanda tangan Permintaan Rawat Inap IGD, serta verifikasi instruksi gizi, diet, dan darah ditolak. Ketiga jabatan dokter belum memegang izinnya | Harus disiapkan | Sudah termasuk di paket B, C, dan D |
| H3 | Pilihan **Dokter Kontrol** di Resume Pulang ditolak untuk semua akun selain superadmin. Dokter tetap bisa menyimpan resume tanpa memilih dokter kontrol | Perlu perbaikan kode kecil | Ganti sumber pilihan ke daftar yang dijaga izin Doctor Schedule: `Read` |
| H4 | Antrean poliklinik dan daftar pasien IGD hanya menampilkan pasien milik dokter itu | Memang seharusnya | Tidak ada |
| H5 | Triage dan observasi IGD hanya menerima petugas yang ditempatkan di IGD | Memang seharusnya | Beri penempatan Dokter IGD kepada dokter jaga |
| H6 | Dokter tidak bisa mengganti DPJP, membatalkan admisi, atau membuka sesi koreksi episode | Memang seharusnya | Kewenangan itu milik supervisor dan kepala ruangan |
| H7 | Menu yang tidak boleh dibuka masih terlihat di sidebar, misalnya Farmasi dan Radiologi, lalu ditolak saat dibuka. Dari 681 menu, 200 belum dikaitkan dengan izin | Mengganggu, tidak membuka data | Kaitkan menu dengan izin, dikerjakan terpisah |

## 7. Urutan pelaksanaan

1. Perbaiki pilihan Dokter Kontrol (H3).
2. Betulkan tanggal lahir dan penempatan 11 dokter (bagian 5) lewat Data Dokter. Sesudahnya, periksa bahwa setiap akun
   hanya menyisakan penempatan yang benar.
3. Ganti izin ketiga jabatan dokter dengan paket di bagian 3 lewat Akses Role. Penyimpanan di layar itu **mengganti seluruh
   izin lama**, jadi semua butir dicentang dalam satu kali simpan.
4. Uji dengan akun dr. Bambang, satu-satunya akun dokter yang bukan SuperAdmin.

Pencabutan peran SuperAdmin **tidak termasuk** pelaksanaan, sesuai keputusan pemilik.

Akun dokter baru yang dibuat lewat Data Dokter tidak mendapat peran apa pun, jadi memakai izin jabatan di bagian 3.

## 8. Keputusan yang dibutuhkan

| No | Pertanyaan | Rekomendasi | Alasan | Pemutus |
| --- | --- | --- | --- | --- |
| K1 | Apakah dokter umum boleh menjadi DPJP rawat inap? | Tidak; cukup sebagai dokter jaga ruangan (tanpa paket C1) | Kontrak rawat inap membedakan DPJP dan dokter jaga; dokter jaga tidak memverifikasi CPPT. Di database dev, dr. Rendy (Dokter Umum) menjadi DPJP di 17 episode. Bila memang boleh, tambahkan paket C1 | Komite Medik |
| K2 | Apakah dokter boleh membuka catatan pribadi dokter lain di rekam medis (Medical Record: `ReadPrivateNote`)? | Belum diberikan | Kontrak rekam medis menyarankan boleh, tetapi isinya sensitif dan layar kerja dokter tidak membutuhkannya | Komite Medik |
| K3 | Apakah tugas khusus di bagian 4 dibuat sebagai jabatan tersendiri? | Ya | Bila digabung ke Dokter Spesialis, semua spesialis dapat mengesahkan bacaan radiologi atau hasil lab | Komite Medik dan SDM |
| K4 | Apakah dokter tetap memakai cuti, jadwal, dan slip gaji di Layanan Saya? | Ya, dengan mendaftarkan dokter tetap sebagai pegawai | Izin Layanan Saya otomatis hanya untuk akun yang punya data pegawai, dan saat ini belum ada dokter yang memilikinya. Cara pendaftarannya perlu dianalisis dulu | SDM |

## 9. Sengaja tidak diberikan

- **Rapor OPPE dan berkas kredensial.** Server belum membatasi rapor OPPE pada milik dokter yang login. Bila izinnya
  diberikan, setiap dokter dapat membaca rapor dokter lain. Batasi dulu di server, baru berikan.
- **Batal pesanan darah dan hemodialisa.** Kontraknya mengizinkan dokter peminta, tetapi tombolnya belum ada di layar dokter.
- **Pindah bed dan status isolasi.** Kontraknya mengizinkan DPJP, tetapi tombolnya belum ada di ruang kerja dokter.
- **Terima serah terima dari kamar operasi.** Tugas perawat penerima.
- **Master data, payroll, akuntansi, keuangan, dan data pegawai.** Tidak dipakai layar dokter mana pun.

## 10. Dasar penyusunan dan batasnya

| Sumber | Yang diambil |
| --- | --- |
| Kode layar dokter (Rawat Jalan, Rawat Inap, IGD, Perlu Review, Catatan Saya) | Seluruh permintaan data yang dapat dikirim layar, lalu izin yang menjaganya di server |
| Kontrak hak akses modul rawat jalan, rawat inap, IGD, dan penunjang | Pembagian peran dokter yang sudah disetujui |
| Daftar izin aktif di database dev | Setiap butir di bagian 3 dan 4 dipastikan ada, aktif, dan tampil di Akses Role |

**Yang sudah diuji langsung:** penolakan pilihan Dokter Kontrol untuk akun bukan superadmin (H3), dengan permintaan baca saja.

**Yang dibaca dari kode, belum dijalankan:** aturan sambungan penempatan di bagian 5 dan perubahan H4 sampai H6.

**Yang belum diuji:** paket ini belum pernah dipasang pada akun dokter sungguhan, jadi masih mungkin ada satu dua izin yang
kurang. Langkah 4 di bagian 7 dibuat untuk menemukannya.

**Di luar dokumen ini:** Manajer HR (1.641 baris izin), Staff HR (1.120), dan Tenaga Teknis Kefarmasian (1.602) juga
memegang izin yang sangat luas dan sebaiknya ditinjau dengan cara yang sama.
