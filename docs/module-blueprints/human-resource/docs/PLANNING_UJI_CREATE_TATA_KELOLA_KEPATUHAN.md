# Planning — Uji Create Tata Kelola & Kepatuhan (data nyata, termasuk perbaikan yang menghalangi)

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Tata Kelola & Kepatuhan (29 menu: Kompetensi & Kredensial, Pemantauan Kinerja Klinis, Hubungan Industrial & Terminasi, K3RS) |
| Repository terdampak | `NewQuilvianSystemBackend` dan `QuilvianSystemFrontendDev`. Tanpa migration |
| Lingkungan | Frontend `http://localhost:3000` (`HamzahV2`, HEAD `d78cf5ace`), backend uji `https://localhost:7185` (`MHamzah`, HEAD `d3ecf660`), DB dev `QuilvianNewDevHamzah` |
| Status | Disetujui 16 Desember 2026, selesai dan lulus uji 17 Desember 2026. Hasil di bagian 10, perbaikan di [plan-repair-051](plan-repair/plan-repair-051-uji-create-tata-kelola-kepatuhan.md) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (masalah dicatat di Plan & Repair nomor 051 → perbaikan → uji ulang) |

---

## 1. Latar belakang

Empat kelompok sebelumnya sudah lulus uji create:
[Penjadwalan & Kehadiran](PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md),
[Pengelolaan Tenaga Kerja](PLANNING_UJI_CREATE_PENGELOLAAN_TENAGA_KERJA.md),
[Kompensasi & Kesejahteraan](PLANNING_UJI_CREATE_KOMPENSASI_KESEJAHTERAAN.md), dan
[Pengembangan & Kinerja](PLANNING_UJI_CREATE_PENGEMBANGAN_KINERJA.md). Kelompok kelima adalah Tata Kelola & Kepatuhan:
izin praktik dan kewenangan klinis, penilaian dokter, disiplin dan pengaduan, serta kesehatan kerja pegawai.

Menu ini pernah diuji 2–3 Desember 2026
([PLAN-REPAIR-018](plan-repair/plan-repair-018-tata-kelola-kepatuhan-siap-go-live.md)). Saat itu kiriman form dicegat dan
akunnya memegang semua izin, sehingga penyimpanan data nyata belum terbukti. Pemeriksaan kali ini menemukan bahwa
**beberapa alur putus di tengah jalan, dan catatan medis pegawai tersimpan tanpa terenkripsi**.

Temuan di bawah berasal dari membaca kode dan isi DB dev. Yang sudah terbukti dari data nyata adalah T1, T5, T18 (jejak
pembuat kosong), dan T19. Sisanya dipastikan saat uji.

### 1.1 Kondisi data DB dev (dibaca 16 Desember 2026, baca-saja)

| Data | Jumlah | Arti |
| --- | ---: | --- |
| STR dan SIP | 5 STR, 0 SIP | Kelimanya milik pegawai uji dan belum diverifikasi ke sumber resmi |
| Komite kredensial | 0 | Permohonan kredensial tidak bisa dibuat |
| Permohonan kredensial, SPK-RKK, kewenangan klinis | 0 | Belum pernah tersimpan |
| Indikator, periode, dan rapor OPPE | 0 | Belum pernah tersimpan |
| Penugasan FPPE, putusan rekredensial | 0 | Belum pernah tersimpan |
| Insiden, BAP, SP | 2, 2, 2 | Data uji November, pegawainya sudah nonaktif |
| Skorsing, forum bipartit | 0 | Belum pernah tersimpan |
| Pengaduan pegawai | 1 | Dari uji 9 Desember, sudah selesai |
| Pemberhentian dan clearance | 15 dan 8 | Dari uji Siklus Kepegawaian, sudah lulus |
| Lapor tertusuk jarum | 1 | `NS-20261209-8B2B`, belum ada tindak lanjut |
| MCU, vaksin, pembatasan tugas, radiasi, KAK/PAK | 0 | Belum pernah tersimpan |

### 1.2 Temuan: Kompetensi & Kredensial

Path pada bagian 1.2 s.d. 1.5 relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/`, kecuali yang
diawali `src/` (frontend).

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Daftar komite kosong dan tidak ada yang mengisinya. Fungsi pengisinya ada, tetapi tidak pernah dipanggil | `CredentialingManagement/Services/CredentialingCommitteeService.cs:109` | Pilihan komite di form kosong. **Tidak ada permohonan kredensial yang bisa dibuat** |
| T2 | Tidak ada tombol untuk menunjuk Mitra Bestari | `src/lib/services/hr/credentialing-service.js:118` tidak dipakai layar mana pun | Permohonan berhenti di status Diajukan |
| T3 | Halaman Sidang Pleno dan Pengesahan SPK-RKK ada, tetapi tidak punya menu atau tautan | `src/app/corporate/hrd/credentialing/committee-plenary`, `director-approval` | Ketua komite dan Direktur hanya bisa masuk dengan mengetik alamatnya |
| T4 | Hak menilai sejawat, menyusun draf, dan menandatangani SPK-RKK tidak dipegang jabatan mana pun. Hak mengajukan hanya ada di SDM. Sebaliknya, Staf Administrasi Kepegawaian boleh mengesahkan pleno | Izin `SpkRkkIssuance` | Perawat dan dokter tidak bisa mengajukan kredensialnya sendiri |
| T5 | Profesi belum terisi pada 66 dari 67 pegawai | Kolom `ProfessionId` di `MstEmployee` | Aturan "penilai harus seprofesi" tidak berjalan: apoteker bisa menilai perawat |

### 1.3 Temuan: Pemantauan Kinerja Klinis

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T6 | Menyiapkan rapor OPPE membuat rapor untuk semua orang, bukan hanya dokter | `PerformanceManagement/Services/OppeDataAggregationService.cs:199-205` | 92 rapor terbentuk, termasuk untuk staf keuangan dan petugas pendaftaran. Dokternya hanya 12 |
| T7 | Nilai infeksi luka operasi terbalik | Rumus capaian ÷ target di berkas yang sama; `OppeSimrsMetricExtractor.cs` mengirim persentase infeksi | Dokter bedah tanpa infeksi mendapat nilai 0. Yang infeksinya dua kali target mendapat nilai **penuh** |
| T8 | Rapor bisa disahkan tanpa dinilai, bisa berubah lagi sesudah disahkan, dan nama penilainya diambil dari isian layar | `FinalizeStaffEvaluationAsync`, `SubmitPeerReviewScoresAsync` | Penilaian bisa dikirim atas nama dokter lain |
| T9 | Pengalaman dokter pendamping dihitung dari tanggal bergabung di RS | `PerformanceManagement/Services/ProctoringWorkflowService.cs:46-60` | Semua dokter tercatat bergabung 2026, sehingga **tidak ada dokter yang bisa menjadi pendamping**. Pegawai yang bukan dokter malah lolos karena tidak diperiksa |
| T10 | Putusan "kompeten mandiri" bisa disahkan tanpa satu pun kasus. Dokter juga bisa menjadi pendamping dirinya sendiri | `ProctoringWorkflowService.cs:438` hanya memeriksa kasus yang belum diverifikasi | FPPE tidak membuktikan apa-apa |
| T11 | Putusan rekredensial bisa disahkan walau rapor tiga tahunnya belum ada | `RecredentialingQualityService.cs`, `IssueVerdictAsync` | Status kewenangan dokter berubah tanpa dasar penilaian |

### 1.4 Temuan: Hubungan Industrial

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T12 | Tidak ada daftar keluhan pegawai untuk SDM | `EmployeeGrievanceController.cs` hanya punya daftar milik sendiri dan kotak masuk whistleblower | **Keluhan pegawai tersimpan, tetapi tidak pernah terlihat oleh SDM**, padahal dijanjikan selesai 14 hari |
| T13 | Form menerima uraian 4.000 huruf, kolomnya hanya 1.000 | `TrxEmployeeGrievance.GrievanceSummary` | Keluhan yang ditulis lengkap ditolak basis data |
| T14 | Laporan whistleblower belum bisa dikirim. Bila tombolnya dibuka pun, laporan anonim ditolak karena kolom pelapor wajib menunjuk pegawai, dan isinya tidak bisa dibuka oleh pemeriksa | `WhistleblowerCaseService.cs:49`, `WhistleblowerReportModal.jsx` | Menu menyebut Whistleblowing, tetapi salurannya tidak ada |
| T15 | Rekomendasi BAP diketik bebas, sedangkan server mencocokkan kata tertentu | `DisciplinaryInvestigationService.cs:96`, `BapRecordModal.jsx` | "Skorsing 14 hari" tercatat **Selesai tanpa sanksi**. "Pembinaan, tanpa SP" tercatat **Disarankan sanksi**. Lebih dari 64 huruf ditolak |
| T16 | Tombol unggah Perjanjian Bersama hanya muncul bila statusnya Sepakat, padahal status itu baru tercapai sesudah diunggah | `relations-bipartite-view.jsx:191` | **Perjanjian Bersama tidak pernah bisa diunggah.** Daftar hadir yang wajib diisi juga tidak disimpan |
| T17 | Pegawai tidak bisa melihat SP-nya sendiri. Hak banding hanya ada pada penerbit SP, dan putusan banding belum ada | Izin `EmployeeDisciplinary:AppealSanction`; butir K2 di PLAN-REPAIR-018 | Hak sanggah 7 hari kerja tidak bisa dipakai pegawai |
| T18 | Pembuat insiden, BAP, SP, dan skorsing tidak dicatat. Skorsing tidak memeriksa pegawai, pemilik BAP, atau skorsing ganda. Pegawai yang diperiksa bisa menjadi pemeriksanya sendiri | `DisciplinarySuspensionService.cs`, `DisciplinaryIncidentService.cs`; kolom `CreateBy` di DB berisi nol | Surat disiplin tidak bisa dipertanggungjawabkan. Akun orang yang salah bisa terkunci |

### 1.5 Temuan: K3RS

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T19 | Enkripsi catatan medis selalu gagal karena panjang kuncinya salah, lalu diam-diam menyimpan teks asli. Kuncinya juga ditulis di kode | `OccupationalHealthManagement/Services/AesClinicalEncryptionHelper.cs` | **Catatan klinis, termasuk hasil tes HIV, tersimpan sebagai teks biasa.** Terbukti pada laporan 9 Desember |
| T20 | Hasil MCU disimpan ke kolom berukuran 200 huruf | `MedicalExaminationService.cs:145` | Temuan fisik, lab, dan rontgen yang totalnya lebih dari sekitar 175 huruf ditolak basis data |
| T21 | Lapor tertusuk jarum menampilkan "peringatan darurat telah dikirim", padahal tidak ada pemberitahuan yang dikirim | `NeedleStickEmergencyService.cs:104` | Petugas K3RS tidak tahu. Obat pencegahan seharusnya diberikan sebelum 4 jam |
| T22 | Radar serologi menandai kontrol bulan 1, 3, dan 6 "Selesai" menurut lamanya waktu, bukan hasil tes. Kasus yang hasilnya reaktif hilang dari radar | `OccupationalExposureService.cs:121`, `:148` | Perawat yang lupa kontrol terlihat sudah diperiksa |
| T23 | Lokasi, akar masalah, tindakan korektif, dan nama investigator KAK/PAK tidak ikut tersimpan | `OccupationalInjuryService.cs:49` | Isi investigasi hilang sesudah tombol Simpan |
| T24 | Pembatasan tugas tidak dibaca oleh penyusunan roster | `SchedulingManagement/Services/RosterValidationService.cs` | Perawat hamil yang dilarang shift malam tetap bisa dijadwalkan malam |
| T25 | Hak memberi obat pencegahan, mencatat serologi, dan menilai laik kerja tidak dipegang jabatan mana pun. Sebaliknya, Staf Administrasi Kepegawaian bisa membaca isi klinis dan mengisi hasil MCU | Izin `NeedleStickEmergency`, `OccupationalHealthRecord`, `OccupationalMedicalExamination` | Laporan tertusuk jarum berhenti sesudah dikirim. Rahasia medis pegawai terbuka untuk staf |

### 1.6 Temuan umum

| No | Temuan | Dampak |
| ---: | --- | --- |
| T26 | Sebagian penolakan aturan di lima controller Hubungan Industrial dijawab kode 500. Batas isian beberapa form lebih longgar dari kolomnya (indikator OPPE, catatan komite, jenis cedera, unit terkait). Tautan pemberitahuan menuju halaman yang tidak ada, misalnya `/hrd/employee-relations/...` | Pengguna melihat "kesalahan server" untuk salah isi biasa, dan pemberitahuan yang diklik berakhir di 404 |

### 1.7 Yang sudah benar dan tidak diubah

- Permohonan kredensial memeriksa SIP, verifikasi sumber resmi, dan penilaian minimal dua Mitra Bestari.
- Hanya dokter pendamping yang ditunjuk yang bisa memverifikasi kasus FPPE.
- SP tanpa BAP ditolak, SP 2 mensyaratkan SP 1, dan insiden Human Error tidak boleh diberi SP.
- Dosis radiasi dijumlahkan per triwulan dan per tahun.
- Pesangon dan clearance sudah lulus di uji Siklus Kepegawaian.

---

## 2. Tujuan dan contoh di rumah sakit

**Tujuan:** setiap form di Tata Kelola & Kepatuhan terbukti bisa dipakai dari awal sampai selesai, oleh orang yang memang
berwenang, dengan data yang benar-benar tersimpan.

**Contoh: perawat Novi tertusuk jarum pukul 02.00**

| | Hari ini | Sesudah diperbaiki |
| --- | --- | --- |
| Lapor | Layar berkata tim K3RS sudah diberi tahu, padahal tidak | Dokter K3RS menerima pemberitahuan darurat |
| Obat pencegahan | Tidak ada jabatan yang punya hak mencatatnya | Dokter mencatat obat dan jam pemberiannya |
| Catatan medis | Tersimpan sebagai teks biasa | Terenkripsi; SDM hanya melihat status laik kerja |
| Kontrol bulan 1 | Ditandai "Selesai" walau belum tes | Ditandai "Terlambat" sampai hasilnya dicatat |

**Contoh: perawat mengadukan beban kerja**

| | Hari ini | Sesudah diperbaiki |
| --- | --- | --- |
| Keluhan 1.500 huruf | Ditolak | Tersimpan |
| SDM | Tidak melihat keluhannya | Melihatnya di tab Keluhan Pegawai, lalu mencatat mediasi |

---

## 3. Gambaran

### 3.1 Status Kredensial

Labelnya tetap dan tidak ada menu baru. Tab yang tampil mengikuti izin jabatan.

```text
┌─ Status Kredensial ─────────────────────────────────────────────────┐
│ [Permohonan]  [Penilaian Saya]  [Sidang Pleno]  [Pengesahan SPK-RKK]│
├─────────────────────────────────────────────────────────────────────┤
│ Nomor            Pegawai         Komite       Status      Aksi      │
│ APP-CRED-…0001   Novi Ariyanti   Keperawatan  Diajukan    [Tunjuk   │
│                                                            Mitra    │
│                                                            Bestari] │
└─────────────────────────────────────────────────────────────────────┘
```

### 3.2 Pengaduan Staf & Whistleblowing

```text
┌─ Pengaduan Staf & Whistleblowing ───────────────────────────────────┐
│ [Keluhan Saya]  [Keluhan Pegawai (baru)]  [Kotak Masuk Kepatuhan]   │
├─────────────────────────────────────────────────────────────────────┤
│ GRV-202612-0002  Novi Ariyanti  Beban Kerja  13 hari lagi  [Buka]   │
│                                                    [Catat Mediasi]  │
└─────────────────────────────────────────────────────────────────────┘
```

### 3.3 Alur data uji

```text
Novi       ─▶ SIP + STR ─▶ ajukan kredensial ─▶ Endang & Rani menilai ─▶ Cahyo pleno ─▶ dr. Hendra ─▶ SPK-RKK
dr. Bagus  ─▶ rapor OPPE (dr. Bambang) ─▶ FPPE 2 kasus ─▶ pleno ─▶ rekredensial
Bima       ─▶ insiden ─▶ BAP ─▶ SP 1 ─▶ banding ─▶ skorsing (akun terkunci) ─▶ dipulihkan
Novi       ─▶ tertusuk jarum ─▶ obat pencegahan ─▶ serologi ; MCU ; vaksin ; larangan shift malam ─▶ roster
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Urutan kerja | **Perbaiki dulu 20 masalah pada bagian 5.1**, dicatat di PLAN-REPAIR-051, baru uji 30 langkah | Uji dulu; kredensial, FPPE, dan bipartit berhenti di langkah pertama |
| 2 | Penulisan data | **Data sungguhan ke DB dev lewat layar**, sama seperti kelompok sebelumnya | Mencegat kiriman; itu yang membuat masalah ini lolos 2 Desember |
| 3 | Isi klinis pegawai (T25) | **Hanya dokter** yang mengisi dan membaca isi klinis. SDM melihat status laik, pembatasan, dan jadwal MCU | SDM tetap bisa membaca; rahasia medis pegawai terbuka |
| 4 | Enkripsi (T19) | **Memakai pelindung data yang sudah terpasang di server**, dan menolak menyimpan bila enkripsi gagal. Catatan lama tetap terbaca dan ikut terenkripsi saat diperbarui. Folder kuncinya wajib ikut backup | Kunci baru di berkas konfigurasi; tim harus mengelolanya sendiri |
| 5 | Whistleblower (T14) | **Dibuka dengan identitas dirahasiakan:** nama pelapor tersimpan di sistem tetapi tidak tampil ke pemeriksa, dan layar menjelaskannya apa adanya. Isi terenkripsi; setiap pembukaan tercatat | Anonim penuh; perlu satu migration karena kolom pelapor wajib diisi. Atau tetap ditutup |
| 6 | Pemeriksa whistleblower | **Direktur Utama dan Kepala Bagian SDM**; dicabut dari Staf Administrasi Kepegawaian | Hanya Direktur Utama |
| 7 | Banding SP (T17) | **Pegawai membaca SP dan mengajukan banding dari halaman Pengaduan di Layanan Saya. Direktur Utama yang memutus**, karena penerbitnya Kepala Bagian SDM | Kepala Bagian SDM yang memutus; memeriksa suratnya sendiri |
| 8 | Pelaku kredensial perawat | **Kepala Ruangan** sebagai Mitra Bestari, **Kepala Keperawatan** mengesahkan pleno, **Kepala Bagian SDM** menyusun draf, **Direktur Utama** menandatangani | SDM yang mengesahkan pleno seperti sekarang |
| 9 | Pengesah FPPE dan rekredensial dokter | **Direktur Utama**, karena jabatan Ketua Komite Medik belum ada di data RS | Satu dokter spesialis yang ditunjuk |
| 10 | Pengalaman 3 tahun dokter pendamping (T9) | **Dihitung dari tanggal paling awal** antara bergabung dan terbitnya STR/SIP | Tetap dari tanggal bergabung; baru ada pendamping tahun 2029 |
| 11 | Larangan shift malam di roster (T24) | **Jadwal ditolak**, dengan nomor surat pembatasannya | Hanya peringatan |
| 12 | Lima akun untuk uji | **Sandinya direset Hartini** lewat tombol Reset Sandi: Rani Uji Siklus, Bima Uji Siklus, dr. Rendy Pangalila, dr. Bambang Sudiro, dan dr. Bagus Purnama Sanjaya. Peran SuperAdmin dokter tidak disentuh. Sandi baru hanya disimpan di berkas uji lokal | Bagian dokter dilewati; OPPE, FPPE, dan K3RS tidak terbukti |
| 13 | Tindakan yang berisiko | Skorsing **hanya pada akun uji Bima**, lalu dipulihkan. Putusan Dibatasi dan Dicabut **tidak dijalankan** pada dokter | – |
| 14 | Bila ada masalah baru | Tidak bisa simpan atau 5xx langsung diperbaiki; masalah kecil dicatat. Menyalakan ulang `:7184` ditanyakan dulu | Berhenti di setiap kegagalan |

Izin jabatan klinis dan Direktur Utama pada bagian 5.2 dipasang lewat **SQL tulis ke DB dev**, karena Akses Role menimpa
seluruh izin jabatan. Menyetujui rencana ini berarti menyetujui SQL itu dan reset sandi pada keputusan 12.

---

## 5. Isi

### 5.1 Perbaikan sebelum uji (PLAN-REPAIR-051)

P0 = tidak bisa disimpan, salah hasil, atau membuka rahasia; P1 = aturan tidak berjalan; P2 = kenyamanan dan batas isian.

| No | Masalah | Prioritas | Perbaikan | Sisi |
| --- | --- | :---: | --- | :---: |
| M1 | Catatan medis tidak terenkripsi (T19) | P0 | Sesuai keputusan 4. Kunci di kode dihapus | BE |
| M2 | Hasil MCU ditolak (T20) | P0 | Isi klinis disimpan di kolom penilaian laik kerja yang cukup panjang; batas isian disesuaikan. Hasil tidak bisa diisi dua kali. Saringan Profil Risiko berfungsi | BE, FE |
| M3 | Tertusuk jarum (T21) | P0 | Pemberitahuan darurat ke pemegang hak obat pencegahan. Jam pemberian disimpan dan tidak boleh sebelum kejadian. Catatan laporan awal tidak tertimpa | BE, FE |
| M4 | Radar serologi (T22) | P1 | Status dibaca dari hasil tes: Selesai, Terlambat, atau Dijadwalkan. Kasus reaktif tetap tampil. Bulan yang sama tidak bisa dicatat dua kali | BE, FE |
| M5 | KAK/PAK (T23) | P0 | Lokasi dan isi investigasi disimpan, lalu bisa dibuka lagi | BE, FE |
| M6 | Pembatasan tugas dan roster (T24) | P1 | Pemeriksaan roster menolak shift malam atau on-call selama pembatasan berlaku | BE |
| M7 | Keluhan pegawai (T12, T13) | P0 | Tab Keluhan Pegawai untuk SDM: daftar, isi lengkap, dan catat mediasi. Uraian sampai 4.000 huruf tersimpan. Pelapor membaca hasilnya | BE, FE |
| M8 | Whistleblower (T14) | P1 | Sesuai keputusan 5: form kirim, buka isi dengan jejak, catat tindak lanjut | BE, FE |
| M9 | Bipartit (T16) | P0 | Tombol unggah muncul sesudah notulen dicatat tanpa butir buntu. Status "Notulen Tercatat". Daftar hadir disimpan bersama notulen | BE, FE |
| M10 | Rekomendasi BAP (T15) | P1 | Menjadi pilihan: Pembinaan, Teguran Lisan, SP 1, SP 2, SP 3, Skorsing, PHK. BAP yang sudah disahkan terkunci | BE, FE |
| M11 | SP milik sendiri dan banding (T17) | P1 | Sesuai keputusan 7. Banding diterima → SP dicabut; ditolak → SP tetap berlaku | BE, FE |
| M12 | Pemeriksaan dan jejak disiplin (T18) | P1 | Pegawai wajib ada, BAP wajib milik pegawai itu, skorsing aktif hanya satu, dan yang diperiksa tidak boleh menjadi pemeriksa. Pelaku dicatat dari akun yang login | BE |
| M13 | Komite kosong (T1) | P0 | Tiga komite bawaan (Medik, Keperawatan, Tenaga Kesehatan Lain) terisi otomatis | BE |
| M14 | Panel, pleno, dan pengesahan (T2, T3) | P0 | Tombol Tunjuk Mitra Bestari dan tiga tab baru seperti gambaran 3.1 | FE |
| M15 | Mengajukan kredensial sendiri (T4) | P0 | Form Layanan Saya membaca lisensi milik sendiri tanpa membuka data pegawai lain. Selain petugas SDM, pemohon hanya bisa mengajukan atas namanya sendiri | BE, FE |
| M16 | OPPE (T6, T7, T8) | P0 | Rapor hanya untuk dokter aktif. Indikator infeksi dan insiden: makin kecil makin baik. Pengesahan wajib sesudah dinilai, lalu terkunci. Penilai diambil dari akun yang login | BE, FE |
| M17 | FPPE (T9, T10) | P0 | Sesuai keputusan 10. Pendamping wajib dokter dan bukan dirinya sendiri. Putusan mandiri wajib mencapai target kasus | BE, FE |
| M18 | Rekredensial (T11) | P1 | Putusan ditolak bila rapor tiga tahun belum cukup, kecuali ada diskresi tertulis. Pengesah dari akun yang login | BE, FE |
| M19 | Penolakan berkode 500 (T26) | P1 | Menjadi 400, 404, atau 422 dengan pesan yang bisa dipahami | BE |
| M20 | Batas isian dan tautan pemberitahuan (T26) | P2 | Batas form disamakan dengan server. Tautan menuju halaman yang ada | BE, FE |

T5 diselesaikan lewat data: profesi Novi, Endang, dan Rani diisi Perawat sebelum uji. Pengisian untuk pegawai lain dicatat
sebagai pekerjaan data menjelang go-live.

### 5.2 Izin yang diubah

| Jabatan | Ditambah | Dicabut | Cara |
| --- | --- | --- | --- |
| Kepala Bagian SDM | `SpkRkkIssuance:ParafDirector`, `OppeOngoingEvaluation:ManagePeriod` | `SpkRkkIssuance:ApproveCommittee`, `FppeFocusedEvaluation:ApproveConclusion` dan `VerifyCaseLog`, `OppeOngoingEvaluation:AssessPeerReview`, `EmployeeDisciplinary:AppealSanction`, `OccupationalHealthRecord:ViewClinicalDetail`, `OccupationalMedicalExamination:UploadMcuResults` | Akses Role |
| Staf Administrasi Kepegawaian | – | Sama dengan di atas, ditambah `EmployeeGrievance:WhistleblowerReview` dan `RecredentialingQuality:DispatchSimrs` | Akses Role |
| Perawat IGD, Perawat Rawat Inap, Perawat Rawat Jalan | `SpkRkkIssuance:CreateApplication` | – | SQL |
| Kepala Ruangan | `SpkRkkIssuance:CreateApplication`, `Read`, `AssessPeer` | – | SQL |
| Kepala Keperawatan | `SpkRkkIssuance:Read`, `ApproveCommittee` | – | SQL |
| Direktur Utama | `SpkRkkIssuance:Read` dan `SignDirector`; `FppeFocusedEvaluation:Read` dan `ApproveConclusion`; `RecredentialingQuality:Read` dan `Decide`; `EmployeeGrievance:WhistleblowerReview`; `EmployeeDisciplinary:ViewSanctions` dan `DecideAppeal` (baru) | – | SQL |
| Dokter Umum | `OccupationalHealthRecord:ViewSummary`, `ViewClinicalDetail`, `AssessFitnessToWork`; `OccupationalMedicalExamination:Read`, `UploadMcuResults`; `NeedleStickEmergency:Read`, `PrescribePep`, `ManageSerialSurveillance`; `WorkRestrictionAndInjury:Read`, `IssueWorkRestriction`, `AssessReturnToWork` | – | SQL |
| Dokter Spesialis | `OppeOngoingEvaluation:ViewPeriod`, `ViewEvaluation`, `AssessPeerReview`, `CalculateEvaluation`, `FinalizeEvaluation`, `AcknowledgeEvaluation`; `FppeFocusedEvaluation:Read`, `AddCaseLog`, `VerifyCaseLog` | – | SQL |

Dua hak baru, membaca SP sendiri dan mengajukan banding sendiri, masuk hak dasar semua pegawai. Izin lama dicadangkan dulu
sehingga bisa dipulihkan. Seluruh perubahan ini perlu diulang saat go-live.

Catatan: semua akun dokter di DB dev berperan SuperAdmin, jadi uji ini belum membuktikan pembatasan izin untuk dokter.

### 5.3 Langkah uji

Sebuah langkah **berhasil** bila pesan sukses tampil, tidak ada 5xx atau galat halaman, data tetap ada sesudah halaman
dimuat ulang, dan angkanya cocok di DB.

Pelaku: H = Hartini (Kepala Bagian SDM), Y = Yudha (Staf Administrasi Kepegawaian), E = Endang dan RN = Rani Uji Siklus
(Kepala Ruangan), C = Cahyo (Kepala Keperawatan), D = dr. Hendra (Direktur Utama), N = Novi (perawat), BM = Bima Uji Siklus
(perawat), DR = dr. Rendy (Dokter Umum), BS = dr. Bambang Sudiro dan BP = dr. Bagus Purnama
(Dokter Spesialis Penyakit Dalam).

**A. Kompetensi & Kredensial**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| KK-01 | Data STR/ SIP | Daftarkan STR dan SIP Novi, serta STR dr. Bambang terbitan 2015 → verifikasi ke sumber resmi | SIP seumur hidup; nomor yang sama; tautan bukti bukan alamat web | Y, H | Tiga lisensi tersimpan dan terverifikasi |
| KK-02 | Data STR/ SIP | Perpanjang SIP Novi → verifikasi ulang | Tanggal terbalik; memperpanjang STR seumur hidup | H | Status kembali menunggu verifikasi, lalu terverifikasi |
| KK-03 | Layanan Saya › Kredensialing | Novi mengajukan ke Komite Keperawatan, satu tindakan klinis | Bima yang belum punya SIP; mengajukan dua kali; mengajukan atas nama orang lain | N, BM | Nomor permohonan terbit, status Diajukan |
| KK-04 | Status Kredensial › Permohonan | Tunjuk Endang dan Rani | Hanya satu orang; menunjuk Novi sendiri; menunjuk apoteker | Y | Status Dalam Telaah |
| KK-05 | Status Kredensial › Penilaian Saya | Endang dan Rani menilai | Menilai dua kali; pleno dibuka sebelum dua penilaian masuk | E, RN | Dua penilaian tersimpan |
| KK-06 | Status Kredensial › Sidang Pleno | Cahyo mengesahkan pleno | Hartini tidak melihat tab ini | C | Status Pleno Selesai |
| KK-07 | Status Kredensial › Pengesahan SPK-RKK | Hartini menyusun draf → dr. Hendra menandatangani | Draf kedua; Hartini menandatangani | H, D | PDF SPK dan RKK terbuka, kode QR terbaca di halaman publik, dan kewenangan Novi aktif 3 tahun |

**B. Pemantauan Kinerja Klinis**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| KN-01 | Manajemen Periode & Matriks OPPE | Buat tiga indikator (volume pelayanan, infeksi luka operasi, penilaian sejawat) dan periode Semester II 2026 → siapkan rapor | Total bobot 90%; kode yang sama | H | **12 rapor**, bukan 92 |
| KN-02 | Dashboard Rapor Kinerja Klinis | Dr. Bambang menghitung data, menilai, lalu mengesahkan rapor dr. Bagus → dr. Bagus menerima | Menilai diri sendiri; skor 2 tanpa catatan; mengesahkan sebelum dinilai; menilai lagi sesudah disahkan | BS, BP | Nilai cocok dengan hitungan manual |
| KN-03 | Pusat Deteksi Pemicu FPPE | Tugaskan FPPE dr. Bagus, 2 kasus, didampingi dr. Bambang | Dr. Bagus mendampingi dirinya sendiri; pendamping bukan dokter; pendamping tanpa pengalaman 3 tahun | H | Nomor FPPE terbit |
| KN-04 | Pemantauan Proctoring FPPE | Catat dua kasus → dr. Bambang memverifikasi | Verifikasi oleh dokter lain; verifikasi dua kali | BP, BS | 2 dari 2 kasus; nomor rekam medis tersamarkan |
| KN-05 | Sidang Pleno Putusan FPPE | Dr. Hendra memutus kompeten mandiri | Memutus saat baru satu kasus diverifikasi | D | Putusan tersimpan atas nama dr. Hendra |
| KN-06 | Kalkulator Rapor Komposit, Masa Berlaku Kewenangan, Konsol Sinkronisasi | Buka rapor dr. Bagus → diskresi tertulis → putusan Diperpanjang → kirim ke SIMRS | Putusan tanpa diskresi saat data belum cukup; alasan di bawah 20 huruf | D | Rapor menyebut data belum cukup; putusan dan catatan kirim tersimpan |

**C. Hubungan Industrial & Terminasi**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| HI-01 | Pelanggaran | Laporkan dua insiden: Bima (Perilaku Berisiko) dan Novi (Human Error) | Uraian 49 huruf; waktu besok; keselamatan pasien tanpa nomor KMKP | Y | Dua nomor insiden, pembuatnya Yudha |
| HI-02 | Pelanggaran › BAP | Periksa keduanya → catat temuan dan pilih rekomendasi | Satu pemeriksa; Bima menjadi pemeriksa; pembelaan kosong | H | Bima: disarankan sanksi. Novi: selesai tanpa sanksi |
| HI-03 | Tindak Disiplin | Terbitkan SP 1 untuk Bima | SP 2 tanpa SP 1; SP untuk insiden Novi | H | SP berlaku 6 bulan, penerbitnya Hartini |
| HI-04 | Layanan Saya › Pengaduan; Tindak Disiplin | Bima membaca SP-nya → banding → dr. Hendra memutus ditolak | Banding dua kali; Novi membuka SP Bima; Hartini memutus | BM, D | Alasan putusan terbaca oleh Bima dan di Riwayat Penyelesaian |
| HI-05 | Skorsing Investigasi | Skors Bima 7 hari → akun terkunci → pulihkan | 181 hari; skorsing kedua; BAP milik Novi | H | Bima tidak bisa masuk paling lambat 15 menit kemudian, lalu bisa masuk lagi sesudah dipulihkan |
| HI-06 | Pengaduan Staf & Whistleblowing | Novi mengirim keluhan 1.500 huruf → Hartini mencatat mediasi dua kali: berjalan, lalu selesai | Uraian kosong; Yudha mencatat mediasi | N, H | Isi lengkap terbaca Hartini; Novi membaca hasilnya |
| HI-07 | Pengaduan Staf & Whistleblowing | Novi mengirim laporan rahasia → dr. Hendra membukanya | Yudha membuka kotak masuk | N, D | Nama Novi tidak tampil; isi di DB tidak terbaca; pembukaan tercatat |
| HI-08 | Risalah Forum Bipartit RS | Jadwalkan → catat notulen → unggah Perjanjian Bersama | Tanpa wakil serikat; dokumen bukan PDF | Y, H | Status Sepakat, dan daftar hadir terbaca |

**D. Kesehatan & Keselamatan Kerja (K3RS)**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| K3-01 | Layanan Saya › Lapor Pajanan; Konsol Tertusuk Jarum | Novi melapor → dr. Rendy menerima pemberitahuan → mencatat obat pencegahan | Jam pemberian sebelum kejadian; kasus 9 Desember yang sudah lewat 72 jam | N, DR | Jam pemberian yang tampil sama dengan yang diisi |
| K3-02 | Konsol Tertusuk Jarum › Serologi | Catat kontrol bulan 1 untuk dua kasus: satu reaktif, satu nonreaktif | Bulan yang sama dua kali; bulan 2 | DR | Kasus reaktif tetap tampil di radar |
| K3-03 | Pusat MCU Berkala | Hartini menjadwalkan Novi → dr. Rendy mengisi hasil 1.500 huruf | Mengisi hasil dua kali; Yudha mengisi hasil | H, DR | Hasil tersimpan utuh, status laik ikut berubah |
| K3-04 | Rekam Kesehatan & Fitness to Work | Dr. Rendy menilai Novi Laik dengan Pembatasan | Tanpa nomor registrasi dokter | DR, H | Hartini melihat statusnya saja. **Isi klinis di DB tidak terbaca** |
| K3-05 | Radar Imunisasi | Catat vaksin Hepatitis B dosis 1 dan titer 6 untuk Novi | Vaksin kedaluwarsa; tanpa nomor batch | H | Novi masuk daftar yang perlu vaksin ulang |
| K3-06 | Pembatasan Tugas | Larang Novi shift malam → periksa roster malam → nyatakan sehat kembali | 181 hari; tanggal terbalik | H, DR | Roster malam ditolak selama dibatasi, lalu diterima. Roster Novi hanya diperiksa, tidak diubah |
| K3-07 | Surveilans Bahaya & TLD Radiasi | Catat dua dosis 3 mSv untuk Bayu (radiografer) pada triwulan yang sama | Dosis 101; tanggal terbalik; periode yang sama dua kali | H | Bayu ditandai melewati batas triwulan 5 mSv |
| K3-08 | Registrasi Insiden KAK/PAK | Laporkan satu kecelakaan kerja lengkap dengan investigasinya | Satu investigator | Y | Lokasi, akar masalah, dan tindakan korektif terbaca lagi |

**E. Sapuan**

| No | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | --- |
| S-01 | Buka 29 menu dan 5 halaman Layanan Saya, cocokkan dua dasbor dengan DB, periksa tombol per jabatan, dan lebar ponsel 390 px | H, Y, E, C, D, N, DR | Tidak ada 5xx. Tombol sesuai izin |

---

## 6. File dan endpoint

### 6.1 File yang dibuat

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/EmployeeRelationManagement/Services/GrievanceDeskService.cs` | Daftar dan isi keluhan pegawai untuk SDM |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/GovernanceComplianceRulesTests.cs` | Uji M1 s.d. M19 |
| `QuilvianSystemFrontendDev/src/components/view/hr/credentialing/modal/AssignPeerReviewersModal.jsx` | Form Tunjuk Mitra Bestari |
| `QuilvianSystemFrontendDev/src/components/view/hrd/relations/components/EmployeeGrievancePanel.jsx`, `MySanctionsPanel.jsx` | Tab Keluhan Pegawai dan Surat Peringatan Saya |
| `QuilvianSystemFrontendDev/tests/unit/hr-governance-compliance-create.test.mjs` | Uji isi kiriman dan penjagaan tombol |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/tkk-1216-*` | Skrip uji, cadangan izin, dan ID data yang terbentuk (di-gitignore) |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-051-uji-create-tata-kelola-kepatuhan.md` | Register M1–M20 dan temuan baru dari uji |

### 6.2 File yang diubah

Path backend relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/`, path frontend relatif terhadap
`QuilvianSystemFrontendDev/src/components/view/`.

| File | Perbaikan |
| --- | :---: |
| `OccupationalHealthManagement/Services/AesClinicalEncryptionHelper.cs`, `MedicalExaminationService.cs`, `NeedleStickEmergencyService.cs`, `OccupationalExposureService.cs`, `OccupationalInjuryService.cs` | M1 s.d. M5 |
| `SchedulingManagement/Services/RosterValidationService.cs` | M6 |
| `EmployeeRelationManagement/Services/*` dan lima controllernya | M7 s.d. M12, M19 |
| `CredentialingManagement/Services/CredentialingCommitteeService.cs`, `CredentialingWorkflowService.cs`, `Controllers/SpkRkkIssuanceController.cs` | M13, M15 |
| `PerformanceManagement/Services/OppeDataAggregationService.cs`, `ProctoringWorkflowService.cs`, `RecredentialingQualityService.cs` dan controllernya | M16, M17, M18 |
| `EmployeeRelationManagement/Workers/EmployeeRelationWorkers.cs`, `OccupationalHealthManagement/Workers/OccupationalHealthWorkers.cs` | M20 (tautan saja) |
| `NewQuilvianSystemBackend/Services/Security/EmployeeSelfServiceBaseline.cs` | M11 (dua hak dasar baru) |
| `hr/credentialing/*`, `hr/oppe/*`, `hr/occupational-health/*`, `hrd/relations/*` beserta modalnya | M2 s.d. M20 |

Label 29 menu **tidak berubah**. Berkas `MasterData/Workflow/*`, `WorkflowManagement/*`, dan `workflow-*` di frontend sedang
dikerjakan sesi lain dan **tidak disentuh**. Penyeragaman tampilan halaman detail juga milik
[rencana lain](PLANNING_SERAGAM_HALAMAN_DETAIL_SDM_LAINNYA.md).

### 6.3 Endpoint yang dipakai

#### HR Credentialing - Professional Licenses & PSV Radar

Base URL: `api/v1/corporate/hrd/credentialing/licenses`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Daftarkan STR atau SIP | `ProfessionalLicense:Create` |
| POST | `/{id}/verify-psv` | Verifikasi ke sumber resmi | `ProfessionalLicense:VerifyPsv` |
| POST | `/{id}/renew` | Perpanjang | `ProfessionalLicense:Renew` |

#### HR Credentialing - Committees, Peer Review & SPK-RKK Issuance

Base URL: `api/v1/corporate/hrd/credentialing`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/my-application-options` **(baru, M15)** | Lisensi milik sendiri, komite, dan daftar tindakan | `SpkRkkIssuance:CreateApplication` |
| POST | `/applications` | Ajukan kredensial | `SpkRkkIssuance:CreateApplication` |
| POST | `/applications/{id}/assign-reviewers` | Tunjuk Mitra Bestari | `SpkRkkIssuance:AssignReviewer` |
| POST | `/applications/{id}/assessments` | Kirim penilaian | `SpkRkkIssuance:AssessPeer` |
| POST | `/applications/{id}/plenary-session` | Sahkan pleno | `SpkRkkIssuance:ApproveCommittee` |
| POST | `/spk-rkk/issue-draft`, `/spk-rkk/{id}/sign-dirut` | Susun draf, tanda tangani | `SpkRkkIssuance:ParafDirector` / `SignDirector` |

#### Corporate - HRD OPPE Clinical Performance Evaluation

Base URL: `api/v1/corporate/hrd/clinical-performance/oppe`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/metric-catalogs`, `/periods`, `/periods/{id}/initiate-staff` | Indikator, periode, siapkan rapor | `OppeOngoingEvaluation:ManagePeriod` |
| POST | `/staff-evaluations/{id}/aggregate-simrs` | Hitung data pelayanan | `OppeOngoingEvaluation:CalculateEvaluation` |
| POST | `/peer-reviews/{id}/submit` | Penilaian sejawat | `OppeOngoingEvaluation:AssessPeerReview` |
| POST | `/staff-evaluations/{id}/finalize`, `/acknowledge` | Sahkan, terima | `FinalizeEvaluation` / `AcknowledgeEvaluation` |

#### Corporate - HRD FPPE Incident & Focused Evaluation

Base URL: `api/v1/corporate/hrd/clinical-performance/fppe`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/engagements`, `/engagements/{id}/case-logs` | Tugaskan, catat kasus | `FppeFocusedEvaluation:CreateEngagement` / `AddCaseLog` |
| PUT | `/case-logs/{logId}/verify` | Verifikasi kasus | `FppeFocusedEvaluation:VerifyCaseLog` |
| POST | `/engagements/{id}/conclude` | Sahkan putusan | `FppeFocusedEvaluation:ApproveConclusion` |

#### Corporate - HRD Recredentialing Quality & Composite Scorecard

Base URL: `api/v1/corporate/hrd/credentialing/recredentialing`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/scorecards/{staffId}/override-tier`, `/verdicts` | Diskresi, putusan | `RecredentialingQuality:Decide` |
| POST | `/verdicts/{id}/dispatch-simrs` | Kirim ke SIMRS | `RecredentialingQuality:DispatchSimrs` |

#### Corporate - HRD Employee Disciplinary & Just Culture

Base URL: `api/v1/hrd/disciplinary`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/incidents` | Laporkan insiden | `EmployeeDisciplinary:CreateIncident` |
| POST / PUT | `/investigations`, `/investigations/{id}/findings` | Mulai pemeriksaan, catat temuan | `EmployeeDisciplinary:ConductInvestigation` |
| POST | `/sanctions` | Terbitkan SP | `EmployeeDisciplinary:IssueSanction` |
| GET | `/my-sanctions` **(baru, M11)** | SP milik sendiri | `EmployeeDisciplinary:ViewOwnSanction` (hak dasar pegawai) |
| POST | `/my-sanctions/{id}/appeal` **(baru, M11)** | Banding | `EmployeeDisciplinary:AppealOwnSanction` (hak dasar pegawai) |
| POST | `/sanctions/{id}/appeal-decision` **(baru, M11)** | Putuskan banding | `EmployeeDisciplinary:DecideAppeal` |
| POST | `/suspensions`, `/suspensions/{id}/reinstate` | Skors, pulihkan | `IssueSuspension` / `ManageSuspension` |

#### Corporate - HRD Grievance & Confidential Whistleblowing

Base URL: `api/v1/hrd/grievances`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/`, `/whistleblower` | Kirim keluhan, laporan rahasia | `EmployeeGrievance:Submit` / `SubmitWhistleblower` |
| GET | `/`, `/{id}` **(baru, M7)** | Daftar dan isi keluhan pegawai | `EmployeeGrievance:Mediate` |
| POST | `/whistleblower/{id}/open` **(baru, M8)** | Buka isi laporan rahasia, tercatat | `EmployeeGrievance:WhistleblowerReview` |
| PUT | `/{id}/mediation` | Catat mediasi | `EmployeeGrievance:Mediate` |

#### Corporate - HRD Bipartite Negotiation & Labor Relations

Base URL: `api/v1/hrd/bipartite/forums`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST / PUT | `/`, `/{forumId}/minutes`, `/{forumId}/joint-agreement` | Jadwal, notulen, Perjanjian Bersama | `BipartiteForum:Schedule` / `RecordMinutes` / `UploadAgreement` |

#### K3RS (lima grup Swagger)

Base URL: `api/v1/hrd/occupational-health`

| Grup | Method dan path | Hak akses |
| --- | --- | --- |
| Corporate - HRD Occupational Health & Medical Privacy | PUT `/records/{employeeId}/fitness-status` | `OccupationalHealthRecord:AssessFitnessToWork` |
| Corporate - HRD Medical Check-Up & Risk Surveillance | POST `/mcu/schedule`, `/mcu/{id}/results`, `/surveillance/radiation-dose` | `OccupationalMedicalExamination:ScheduleMcu` / `UploadMcuResults` / `RecordHazardSurveillance` |
| Corporate - HRD Needle-Stick & Occupational Exposure Emergency | POST `/needle-stick/report-cito`, `/needle-stick/{id}/administer-pep`, `/exposures/{id}/serial-serology` | `NeedleStickEmergency:ReportNeedleStickEmergency` / `PrescribePep` / `ManageSerialSurveillance` |
| Corporate - HRD Staff Vaccination & Immunity Tracking | POST `/vaccinations`, `/vaccinations/titer-assessment` | `StaffVaccination:RecordVaccination` |
| Corporate - HRD Work Restriction & Injury BPJS JKK | POST `/restrictions`, `/restrictions/{id}/return-to-work`, `/injuries`; GET `/injuries/{id}` **(baru, M5)** | `WorkRestrictionAndInjury:IssueWorkRestriction` / `AssessReturnToWork` / `ReportOccupationalInjury` / `Read` |

---

## 7. Urutan pengerjaan

| Fase | Isi | Selesai bila |
| --- | --- | --- |
| 0 | Cadangkan izin, pasang izin 5.2, reset lima sandi, isi profesi tiga perawat | Izin terbaca cocok, kelima akun bisa masuk |
| 1 | M1 s.d. M6 (K3RS) | Unit test lulus, teks di DB tidak terbaca |
| 2 | M7 s.d. M12, M19 (Hubungan Industrial) | Unit test lulus |
| 3 | M13 s.d. M18 (Kredensial dan Kinerja Klinis) | Unit test lulus |
| 4 | M20, lalu backend uji di `:7185` | Tidak mengganggu `:7184` dan `:3000` |
| 5 | Uji D → C → A → B → E, memperbaiki masalah baru yang menghalangi | 30 langkah lulus |
| 6 | ESLint, pemeriksa CSS, unit test penuh, `npm run build`, dokumen | Tidak ada kegagalan baru dibanding sebelum perubahan |

K3RS didahulukan karena menyangkut rahasia medis.

---

## 8. Testing dan data yang tertinggal

| Pemeriksaan | Patokan |
| --- | --- |
| Unit test backend | 806 test dengan 11 kegagalan lama; tidak boleh bertambah |
| Unit test frontend | 6.527 test dengan 169 kegagalan lama; tidak boleh bertambah |
| ESLint dan pemeriksa CSS | 0 galat, 0 temuan baru |
| Uji browser | 30 langkah bagian 5.3, jendela Chrome terlihat |
| Enkripsi | Isi klinis dan laporan rahasia diperiksa langsung di DB |

Data yang tertinggal di DB dev sesudah uji, dan tidak dihapus tanpa izin:

- tiga komite kredensial, tiga lisensi, satu permohonan, satu SPK-RKK, dan satu kewenangan klinis Novi;
- tiga indikator, satu periode, 12 rapor OPPE, satu FPPE, dan satu putusan rekredensial dr. Bagus. Status kewenangan
  dr. Bagus berubah dari Belum Ditetapkan menjadi Aktif;
- dua insiden, dua BAP, satu SP, satu skorsing yang sudah dipulihkan, dua pengaduan, dan satu forum bipartit;
- satu laporan tertusuk jarum baru, dua hasil serologi, dan masing-masing satu MCU, penilaian laik kerja, vaksin, titer,
  pembatasan tugas, dan KAK/PAK, ditambah dua dosis radiasi.

Nomor STR, SIP, dan registrasi dokter memakai nomor contoh. Hasil kesehatan yang diisi adalah karangan untuk uji.

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Pengajuan PHK, pesangon, dan Exit Clearance | Sudah lulus di uji Siklus Kepegawaian; di sini hanya ikut sapuan |
| Hak tanda tangan clearance per bagian (TI, Farmasi, Keuangan, Umum) | Saat ini tidak dipegang jabatan mana pun. Perlu ditetapkan RS sebelum go-live |
| Form klaim BPJS JKK | Fitur BPJS sedang dimatikan |
| Whistleblower anonim penuh | Perlu migration (keputusan 5) |
| Pengisian profesi seluruh pegawai | Pekerjaan data, bukan perbaikan layar |
| Penutupan kartu akses fisik saat skorsing | Dikerjakan petugas keamanan gedung, di luar aplikasi |
| Kasus tertusuk jarum yang lewat 72 jam | Belum ada cara menutupnya tanpa obat; dicatat untuk keputusan K3RS |

---

## 10. Hasil implementasi

Semua keputusan bagian 4 memakai rekomendasinya. Rincian perbaikan M1–M33 ada di
[plan-repair-051](plan-repair/plan-repair-051-uji-create-tata-kelola-kepatuhan.md).

### 10.1 Hasil uji

| Kelompok | Langkah | Hasil | Bukti utama |
| --- | --- | :---: | --- |
| K3RS | K3-01 s.d. K3-08 | Lulus | `NS-20261216-08CB`, `MCU-20261216-A5E8`, `RST-20261216-F545`, `KAK-20261216-0BE7` |
| Hubungan Industrial | HI-01 s.d. HI-08 | Lulus | `INC-202612-0001` dan `0002`, `SP1/HRD/12/2026/0002`, `SKORS/HRD/202612/0001`, `GRV-202612-0002`, `WB-202612-0001`, `BIP-2026-0001` |
| Kredensial | KK-01 s.d. KK-07 | Lulus | `APP-CRED-202612-0002`, `SPK/RSQ-DIRUT/XII/2026/0002`; kewenangan Novi aktif sampai 16 Desember 2029 |
| Kinerja Klinis | KN-01 s.d. KN-06 | Lulus | 12 rapor OPPE, skor dr. Bagus 80,8 (48,8 + 32) sama dengan hitungan manual, `FPPE-202612-0001` |
| Sapuan | S-01 | Lulus | Tujuh jabatan tanpa galat server; 13 layar ponsel 390 px; dua dasbor cocok dengan DB |

| Pemeriksaan | Hasil |
| --- | --- |
| Unit test backend | 836 test: 825 lulus, 11 gagal. Ke-11-nya kegagalan lama (sebelum perubahan: 806 test, 11 gagal yang sama) |
| Unit test frontend | 6.534 test: 6.362 lulus, 172 gagal. 169 kegagalan lama; 3 sisanya (hemodialisis dan rawat inap) hanya gagal bila dijalankan pukul 00.00–07.00 WIB, dan lulus bila jamnya dimajukan |
| ESLint, pemeriksa CSS | 0 galat; 42 berkas, 0 temuan |
| `npm run build` | Lulus (`✓ Compiled successfully`, exit 0) |

### 10.2 Penyimpangan dari rencana

| Rencana | Yang terjadi | Alasan |
| --- | --- | --- |
| Reset sandi lima akun | Tiga akun: Rani, Bima, dan dr. Bambang | dr. Rendy dan dr. Bagus SuperAdmin, jadi hanya boleh direset SuperAdmin lain. Tanggal lahir mereka di data induk juga tidak sah |
| Langkah dokter K3RS oleh dr. Rendy | Memakai akun superadmin uji | Sama seperti di atas |
| dr. Bagus mencatat kasus FPPE dan menerima rapornya | Kasus dicatat akun superadmin uji. Penerimaan rapor hanya dibuktikan unit test | Sama seperti di atas |
| Semua akun dokter SuperAdmin, jadi batas izin dokter belum terbukti | Terbukti untuk dokter spesialis | dr. Bambang ternyata bukan SuperAdmin |
| Izin Direktur Utama menurut tabel 5.2 | Ditambah `RecredentialingQuality:DispatchSimrs` | Diperlukan langkah KN-06 |
| 29 menu | 27 menu | Dua menu sudah dipindah ke kelompok lain sejak 2 Desember |
| Permohonan kredensial satu kali | Dua kali | Putaran pertama mengungkap M27: Novi mendapat butir kewenangan dokter. Butir itu dicabut, lalu diulang dengan butir perawat |
| Skorsing hanya untuk Bima | Novi ikut terskors 27 detik | Kesalahan skrip uji; langsung dipulihkan. Rinciannya di plan-repair-051 bagian 4 |

### 10.3 Data uji yang tertinggal di DB dev

- **Novi:** dua kasus tertusuk jarum, satu MCU, penilaian laik kerja, tiga surat pembatasan (sudah dicabut), vaksin dan titer,
  STR dan SIP, dua permohonan kredensial, dua SPK-RKK, satu keluhan, satu laporan rahasia, satu insiden tanpa sanksi, dan
  satu skorsing yang sudah dipulihkan.
- **Bima:** satu insiden, SP 1 yang berlaku sampai 16 Juni 2027, banding yang ditolak, dan skorsing yang sudah dipulihkan.
- **dr. Bagus:** satu rapor OPPE yang disahkan, satu FPPE lulus, diskresi, putusan rekredensial, dan satu catatan kirim SIMRS.
- **dr. Bambang:** satu STR. **Bayu:** dua dosis radiasi. **Galih:** satu kecelakaan kerja.
- Tiga indikator OPPE, periode Semester II 2026 dengan 12 rapor, satu forum bipartit, dan tiga komite kredensial.
- Email login Rani berubah menjadi email di data induknya (akibat M28, sebelum diperbaiki).
