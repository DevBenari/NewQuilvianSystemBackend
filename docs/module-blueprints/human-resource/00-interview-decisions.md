# Human Resource — Interview Decisions

| Field | Value |
|---|---|
| Blueprint ID | `HRD-BP-001` |
| Revision | `45` — **Revision `45` (bagian 59), 24 November 2026 (dinomori ulang saat merge `QuilvianIntegrationBackEnd` 27 November 2026): menu Organisasi diamandemen — Unit Organisasi digabung ke Struktur Organisasi, Departemen dan Posisi menjadi menu sendiri (`HRD-DEC-257` s.d. `HRD-DEC-259`, `ISSUE-HRD-008`; nomor lama `HRD-DEC-248` s.d. `250`, bagian 58).** **Revision `44` (bagian 58), 24 November 2026: Amendment Pass Pembuka Task Tertahan Penjadwalan & Kehadiran (`A52-B`, `PRD-HRD-PK-001`), fakta `HRD-TF-092` s.d. `HRD-TF-099`, pertanyaan `HRD-Q-235` s.d. `HRD-Q-243`, keputusan `HRD-DEC-248` s.d. `HRD-DEC-256` (seluruhnya `approved`).** **Revision `43` (bagian 57.10), 23 November 2026: kontrak `v30` Paket B disetujui pengguna dan `HRD-Q-234` dijawab lewat `HRD-DEC-247` (butir menu disiplin berlabel "Tindak Disiplin"; "Teguran" menjadi filter tingkat sanksi).** **Revision `42` (bagian 57.8) adalah Closure Pass Paket B, 22 November 2026: menutup `HRD-CQ-05` s.d. `HRD-CQ-07` dari capability map revisi `1.5` lewat `HRD-DEC-244` s.d. `HRD-DEC-246` dan asumsi `HRD-ASM-96` s.d. `HRD-ASM-98` (semua `approved`); `HRD-DEC-240` `superseded`, `HRD-DEC-243` panel 4 diubah.** **Revision `41` (bagian 57) adalah Amendment Pass Paket B penyesuaian menu SDM, dibuka 22 November 2026: scope diperluas oleh pengguna menjadi lima entry point (Dashboard SDM, Seleksi Administrasi, Tes/Wawancara, Riwayat Penyelesaian, Tindak Disiplin) lewat `HRD-DEC-237`; fakta source `HRD-TF-088` s.d. `HRD-TF-091`, pertentangan `HRD-CF-07` (ditutup `HRD-DEC-238`), keputusan `HRD-DEC-237` s.d. `HRD-DEC-243` dan asumsi `HRD-ASM-91` s.d. `HRD-ASM-95` — seluruhnya `approved` sesuai rekomendasi; pertanyaan impact scan `HRD-Q-231` s.d. `HRD-Q-233` terbuka.** **Revision `40` (bagian 56) adalah Amendment Pass Slice `S-A7-V2`, 20 November 2026: Kotak Masuk Terpadu V2 menjadi tampilan atas engine `WorkflowService` (aksi diteruskan ke engine, PIN dihapus, kotak lama dipensiunkan sesudah terbukti, eskalasi menambah atasan, massal hanya jenis bertanda, satu registri Plh, kirim ulang dari layar modul, cek tiket lama pra-rilis), `HRD-DEC-229` s.d. `HRD-DEC-236`, fakta `HRD-TF-080` s.d. `HRD-TF-087`.** Sebelumnya: **Revision `39` (bagian 55) adalah Amendment Pass Slice `S-D5`, 18 November 2026: persetujuan SPPD lewat workflow persetujuan umum (Workflow V2) dan kelengkapan 12 event audit `HRD_TRV_*`, fakta `HRD-TF-072` s.d. `HRD-TF-079` (`077` s.d. `079` ditambahkan saat desain kontrak `v28`), keputusan `HRD-DEC-224` s.d. `HRD-DEC-228` — seluruhnya `approved` oleh pengguna.** **Revision `38` (bagian 54) adalah Closure Pass Slice `S-A8` Data Penggajian Pegawai, 16 November 2026.** **Revision `37` (bagian 53) adalah Closure Pass lanjutan bagian 52, 12 November 2026: kueri baca-saja devYoga atas izin pengguna (`HRD-TF-067` s.d. `HRD-TF-071`), menutup `HRD-CQ-01` s.d. `HRD-CQ-04` dari capability map revisi `1.4`, keputusan `HRD-DEC-215` s.d. `HRD-DEC-217`, dan menyetujui asumsi `HRD-ASM-75` s.d. `HRD-ASM-83`. `HRD-DEC-216` mencabut frasa syarat setelan pada `HRD-DEC-197` butir 4 (dicoret, tidak dihapus).** **Revision `36` (bagian 52) adalah Amendment Pass penyelarasan PRD `PRD-HRD-PK-001` "Penjadwalan & Kehadiran" (12 menu Notion) dengan Slice `S-B4` dan `S-B1`, dibuka 12 November 2026: baca BE `a437ae42` / FE `6a5658269`, temuan `HRD-TF-058` s.d. `HRD-TF-066`, pertentangan `HRD-CF-01` s.d. `HRD-CF-06`, pertanyaan `HRD-Q-197` s.d. `HRD-Q-217`, keputusan `HRD-DEC-194` s.d. `HRD-DEC-214` — seluruhnya `approved` oleh pengguna dan ditutup hari yang sama; asumsi `HRD-ASM-75` s.d. `HRD-ASM-82` masih `draft`. Tidak ada keputusan lama yang `superseded`; `HRD-DEC-204` mengubah satu kolom tabel `HRD-DEC-198`.** Revision `34` (bagian 50) dan `35` (bagian 51) tercatat pada manifest (`decision_revision: 35`). **Revision `33` (bagian 49) adalah Pass Wawancara 19: Sub-modul 19 Occupational Health & Staff Safety (K3RS & Medical Check-Up, Slice `S-C6`), dibuka 9 November 2026: penegasan batas scope penapisan risiko kesehatan kerja, resolusi resmi `HRD-DEC-010` menjadi approved lewat `HRD-DEC-176` (field-level privacy rekam medis staf terenkripsi khusus dokter K3RS, status fitness to work ringkas untuk HR/atasan), protokol darurat tertusuk jarum cito PEP < 4 jam & serial serology radar 6 bulan, segmentasi paket MCU berbasis risiko unit (radiasi TLD, serologi bedah/lab, spirometri linen/CSSD), radar imunitas vaksinasi nakes (titer anti-HBs & booster), otomasi pembatasan kerja work restriction terintegrasi hard-stop jadwal dinas Sub-06 INT-HR-89, serta digitalisasi pelaporan KAK/PAK dan generator klaim BPJS Ketenagakerjaan JKK Tahap I/II, pertanyaan `HRD-Q-179` s.d. `HRD-Q-184`, keputusan `HRD-DEC-176` s.d. `HRD-DEC-181`, asumsi `HRD-ASM-63` s.d. `HRD-ASM-66`. Menuntaskan seluruh keputusan sensitif HRD menjadi approved.** **Revision `32` (bagian 48) adalah Pass Wawancara 18: Sub-modul 18 Hubungan Industrial & Terminasi (Disciplinary, Grievance, Bipartite & Exit Clearance, Slice `S-C5`), dibuka 6 November 2026: penegasan batas scope tata tertib, SP PP 35/2021, Just Culture, whistleblower terenkripsi, skorsing investigasi paid suspension, kalkulasi pesangon PHK otomatis & gerbang digital exit clearance multi-departemen pemblokir payroll, pertanyaan `HRD-Q-173` s.d. `HRD-Q-178`, keputusan `HRD-DEC-170` s.d. `HRD-DEC-175`, asumsi `HRD-ASM-59` s.d. `HRD-ASM-62`.** **Revision `31` (bagian 47) adalah Pass Wawancara 17: Sub-modul 17 Performance Management & Clinical Career (Slice `S-C3`), dibuka 6 November 2026: pertanyaan `HRD-Q-167` s.d. `HRD-Q-172`, keputusan `HRD-DEC-164` s.d. `HRD-DEC-169`, asumsi `HRD-ASM-55` s.d. `HRD-ASM-58`.** **Revision `30` (bagian 46) **Revision `30` (bagian 46) adalah Pass Wawancara 16: Sub-modul 16 Learning, Training & Competency (Tata Kelola Diklat Rumah Sakit, Pelatihan Wajib KARS/STARKES & Pemeliharaan Kompetensi Tenaga Medis, Slice `S-C2`), dibuka 6 November 2026: penegasan batas scope pelatihan wajib dan kompetensi RS, pertanyaan `HRD-Q-161` s.d. `HRD-Q-166`, keputusan `HRD-DEC-158` s.d. `HRD-DEC-163` (kebijakan pelatihan wajib akreditasi RS 100% staf dengan siklus resertifikasi 2 tahun BHD/PPI/SKP/K3RS/Komunikasi Efektif, pemisahan tegas jam kehadiran diklat vs kelulusan kompetensi klinis via post-test & simulasi OSCE terverifikasi assessor, pengamanan operasional shift dinas saat sertifikat wajib kedaluwarsa dengan sistem pendampingan buddy system & notifikasi kredensialing, integrasi prasyarat kompetensi diklat langsung sebagai prerequisite gate RKK Sub-14 & portofolio OPPE Sub-15, tata kelola pengajuan pelatihan eksternal berjenjang dengan kontrol pagu anggaran diklat & penerbitan ikatan dinas otomatis, serta pencatatan portofolio perolehan Satuan Kredit Profesi (SKP) Kemenkes terintegrasi Plataran Sehat).** **Revision `29` (bagian 45) adalah Pass Wawancara 15: Sub-modul 15 OPPE, FPPE & Recredentialing (Evaluasi Praktik Profesional Berkelanjutan, Terfokus & Rekredensialing Tenaga Medis Rumah Sakit, Slice `S-C1-OPPE`), dibuka 6 November 2026: penegasan batas scope evaluasi mutu klinis berkala & rekredensialing 3 tahunan, pertanyaan `HRD-Q-155` s.d. `HRD-Q-160`, keputusan `HRD-DEC-152` s.d. `HRD-DEC-157` (siklus evaluasi OPPE tahunan/semesteran semi-otomatis berbobot 60% data SIMRS/KMKP + 40% kualitatif SMF, ambang pemicu otomatis FPPE berbasis risiko KARS 1 sentinel / komplikasi > 2SD / resume EMR > 48 jam > 20%, protokol FPPE proctoring dokter baru 3 bulan/10 kasus & prosedur baru 6 bulan/5 kasus, rapor komposit 3 tahun rekredensialing berbobot 25%-35%-40% kategori hijau/kuning/merah, kerahasiaan ketat data kinerja peer-review privilege dengan read-audit logging, serta otomasi 4 putusan rekredensialing perpanjang/upgrade/restricted/revoked ke SIMRS INT-HR-69).** **Revision `28` (bagian 44) adalah Pass Wawancara 14: Sub-modul 14 Credentialing, License & Clinical Privilege (Kredensial, Lisensi Praktik STR/SIP & Rincian Kewenangan Klinis Rumah Sakit, Slice `S-C1`), dibuka 5 November 2026: penegasan batas scope kredensialing 3 komite dan penegakan kewenangan klinis SIMRS, pertanyaan `HRD-Q-149` s.d. `HRD-Q-154`, keputusan `HRD-DEC-146` s.d. `HRD-DEC-151` (verifikasi PSV STR seumur hidup KKI/SatuSehat SDMK & radar pemantau SIP 5 tahun H-90 s.d. fail-closed H-0 di Sub-06 dan SIMRS, pemisahan 3 komite mandiri Komite Medik/Keperawatan/Nakes Lain & panel Mitra Bestari peer review, otorisasi tunggal SPK/RKK oleh Direktur Utama dengan 3 derajat kewenangan mandiri/supervisi/tidak berwenang, resolusi final `HRD-DEC-005` menjadi Hard-Stop bertingkat ke SIMRS EMR `INT-HR-69` dengan jalur life-saving emergency override & audit KMKP 24 jam, tata kelola penugasan cepat temporary privilege maks 3 bulan & emergency privilege cito bencana maks 48-72 jam, serta siklus SPK/RKK 3 tahun berjenjang menuju rekredensialing berkala Sub-15 dan penangguhan suspended otomatis). Menuntaskan status `HRD-DEC-005` menjadi approved.** **Revision `27` (bagian 43) adalah Pass Wawancara 13: Sub-modul 13 HR Service Management & Request (Layanan Administrasi, Helpdesk Tiket SDM & Penerbitan Dokumen Kepegawaian Rumah Sakit, Slice `S-D4`), dibuka 5 November 2026: penegasan batas scope tiket helpdesk dan persuratan kepegawaian RS, pertanyaan `HRD-Q-143` s.d. `HRD-Q-148`, keputusan `HRD-DEC-140` s.d. `HRD-DEC-145` (otentikasi QR Code publik & PIN 4-digit untuk data finansial, standar SLA 3-tier cito 4 jam / standar 24 jam / khusus 72 jam & eskalasi keterlambatan ke Manajer SDM, penarikan otomatis nominal gaji dari payroll finalized Sub-10 & approval supervisor C&B, pemutakhiran data profil pegawai otomatis pasca-verifikasi dokumen sah, mesin penomoran surat terpusat gapless & template variabel token dinamis, serta pengarsipan abadi e-Dossier Sub-02, riwayat ESS & protokol revokasi dokumen sah).** **Revision `26` (bagian 42) adalah Pass Wawancara 12: Sub-modul 12 Benefit Management (Manajemen Manfaat, Asuransi BPJS & Tanggungan Pegawai Rumah Sakit, Slice `S-D3`), dibuka 5 November 2026: penegasan batas scope paket benefit rumah sakit, pertanyaan `HRD-Q-137` s.d. `HRD-Q-142`, keputusan `HRD-DEC-134` s.d. `HRD-DEC-139` (struktur paket berjenjang 3-lapisan regulasi BPJS wajib, asuransi swasta tambahan per grade & subsidi berobat internal RS, batasan tanggungan keluarga inti maks 1 pasangan + 3 anak hingga usia 21/25 tahun kuliah aktif via KK/Akta, alur berobat internal nakes & integrasi real-time SIMRS Admission/Billing `INT-HR-61` dengan pemotongan saldo plafon `HrdBenefitBalanceMovement` & tagihan ekses, koordinasi manfaat COB BPJS Kesehatan sebagai primary payer & RS/swasta secondary payer, aktivasi bertahap BPJS TK JKK/JKM aktif H+0 Onboarding dan BPJS Kes/swasta pasca-lulus masa percobaan 3 bulan `S-C4-ONB`, serta terminasi benefit otomatis per tanggal keluar kerja via Exit Clearance Sub-20).** **Revision `25` (bagian 41) adalah Pass Wawancara 11: Sub-modul 11 Restitution & Payroll Deduction Integration (Restitusi & Integrasi Pemotongan Penggajian, Slice `S-B6`), dibuka 5 November 2026: penegasan batas scope restitusi dan pemotongan kewajiban finansial non-regulasi, pertanyaan `HRD-Q-131` s.d. `HRD-Q-136`, keputusan `HRD-DEC-128` s.d. `HRD-DEC-133` (batas maksimal pemotongan gaji Hard-Cap 50% PP 36/2021 & hirarki prioritas pemotongan berjenjang, siklus sinkronisasi dua arah saldo piutang Finance via `INT-HR-55`, ruang lingkup klaim restitusi medis darurat & biaya operasional dinas via ESS, tata kelola koreksi salah potong periode lampau tanpa manipulasi payroll final `PAY-B6`, penyelesaian sisa pinjaman saat resign/PHK via Exit Clearance, serta kanal pembayaran restitusi slip gaji bulanan vs pencairan cito kasir RS).** **Revision `24` (bagian 40) adalah Pass Wawancara 10: Sub-modul 10 Payroll Processing & Handoff (Penggajian Pegawai Rumah Sakit, Slice `S-B5`), dibuka 5 November 2026: penegasan batas scope penggajian rumah sakit sesuai `HRD-DEC-009`, pertanyaan `HRD-Q-125` s.d. `HRD-Q-130`, keputusan `HRD-DEC-122` s.d. `HRD-DEC-127` (penguncian otomatis prasyarat closed kehadiran/cuti/lembur tgl 20, mesin formula gaji berparameter transparan PPh 21 TER PMK 168/2023 & BPJS, ambang deteksi variansi anomali >= 20% / Rp 2jt, alur otorisasi 3-jenjang SoD anti-self-approval, berkas serah terima payroll terkunci dengan protokol rollback resmi Finance penutup `HRD-Q-10` & `HRD-Q-11`, serta proteksi rilis slip gaji ESS ber-PIN).** **Revision `23` (bagian 39) adalah Pass Wawancara 9: Sub-modul 09 Overtime Management (Administrasi Lembur Pegawai Rumah Sakit, Slice `S-B3`), dibuka 4 November 2026: penegasan batas scope lembur rumah sakit, pertanyaan `HRD-Q-119` s.d. `HRD-Q-124`, keputusan `HRD-DEC-116` s.d. `HRD-DEC-121` (SPKL pra-dinas terencana H-1 & pasca-dinas darurat cito H+1, batas lembur PP 35/2021 maks 4 jam/hari & 18 jam/minggu dengan eskalasi darurat Direktur Pelayanan Medik, opsi kompensasi uang lembur vs CTO berkedaluwarsa 3 bulan & pengecualian pejabat struktural, verifikasi min-duration rule terhadap mesin presensi biometrik, alur persetujuan 2-tahap dengan anti-self-approval mutlak, serta penutupan periode cut-off & rekonsiliasi retrospektif payroll).** **Revision `22` (bagian 38) adalah Pass Wawancara 8: Sub-modul 08 Leave & Permission Management (Administrasi Cuti & Izin Pegawai Rumah Sakit, Slice `S-B2`), dibuka 4 November 2026: penegasan batas scope cuti rumah sakit, pertanyaan `HRD-Q-113` s.d. `HRD-Q-118`, keputusan `HRD-DEC-110` s.d. `HRD-DEC-115` (hak cuti 12 hari & carry-forward 6 hari hingga 30 Juni, safe staffing coverage warning, cuti sakit & privasi dokter, alur recall darurat & pemulihan saldo, rekonsiliasi retrospektif payroll, dan penutupan celah /reverse `HRD-Q-35`).** **Revision `21` (bagian 37) adalah Pass Wawancara 7: Sub-modul 07 Attendance Management (Presensi & Kehadiran Staf Rumah Sakit, Slice `S-B1`), dibuka 4 November 2026: penegasan batas scope presensi rumah sakit 24/7, pertanyaan `HRD-Q-107` s.d. `HRD-Q-112`, keputusan `HRD-DEC-104` (shift malam lintas hari dikunci pada tanggal masuk shift).** **Revision `20` (bagian 36) adalah Pass Wawancara 6: Sub-modul 06 Scheduling, Roster & On-Call (`S-B4`), dibuka 4 November 2026: audit HEAD BE `38e892b0` / FE `44990b3d3`, temuan `HRD-TF-050` s.d. `HRD-TF-057`, pertanyaan `HRD-Q-99` s.d. `HRD-Q-105`, keputusan `HRD-DEC-097` s.d. `HRD-DEC-103` — seluruh 7 keputusan inti `approved` oleh pengguna dan ditutup 4 November 2026; `HRD-Q-106` (cek regulasi PP 35/2021) terbuka untuk HRD dan tidak memblokir desain. Siap untuk `design-business-module`.** **Revision `19` (bagian 34) adalah Pass Wawancara 5: Sub-modul 05 Onboarding, Contract & Employment Lifecycle (`S-C4` bagian onboarding dan kontrak), dibuka 4 November 2026: audit HEAD BE `8b17b75a` / FE `44990b3d3`, temuan `HRD-TF-039` s.d. `HRD-TF-048`, pertanyaan `HRD-Q-82` s.d. `HRD-Q-97`, keputusan `HRD-DEC-081` s.d. `HRD-DEC-090` — seluruhnya `approved` oleh pengguna dan ditutup hari yang sama; menutup bagian masa percobaan `HRD-Q-06` dan `HRD-Q-05` untuk tabel sub-modul 05.** **Revision `18` (bagian 33) adalah Pass Wawancara 4: Sub-modul 04 Recruitment & Hiring (`S-D2`), 3 November 2026: audit HEAD BE `e8d47c77` / FE `cfa82fbb3`, temuan `HRD-TF-033` s.d. `HRD-TF-038`, keputusan `HRD-DEC-073` s.d. `HRD-DEC-080` — seluruhnya `approved` oleh pengguna; menutup `HRD-Q-05` dan membuka blocker `HRD-BLK-004` untuk `S-D2`.** **Revision `17` (bagian 32) adalah Amendment Pass Workforce Planning & Staffing (`S-D1`), 2 November 2026: audit HEAD BE `396c8363` / FE `9c4000724`, `HRD-TF-022` s.d. `HRD-TF-029`, `HRD-TF-030` s.d. `HRD-TF-032` (3 November 2026), pertanyaan `HRD-Q-68` s.d. `HRD-Q-81`, keputusan `HRD-DEC-058` s.d. `HRD-DEC-071` — seluruhnya `approved`, ditutup 3 November 2026; ditambah `HRD-DEC-072` saat desain (bagian 32.10).** **Revision `16` (bagian 31) adalah Amendment Pass Workforce Core & Employee 360, 2 November 2026: audit HEAD BE `396c8363` / FE `9c4000724`, `HRD-TF-008` s.d. `HRD-TF-019`, scope `HRD-DEC-046`, pertanyaan `HRD-Q-57` s.d. `HRD-Q-65`.** revision `0` Scope Pass, `1` Closure Pass, `2` Amendment Pass, `3` Amendment Pass 1.1 Konsistensi dan Penamaan, seluruhnya 27 Agustus 2026. Revision `2` menyerap `HRD-DEC-016` s.d. `HRD-DEC-018` dan menarik `HRD-TF-001`. **Revision `3` menyerap `HRD-DEC-019`** kebijakan penamaan canonical yang menggantikan `HRD-DEC-017`, ditambah perbaikan hitungan slice dan definisi angka 68/67. Revision `4` menutup `HRD-Q-16` dan `HRD-Q-17` lewat `HRD-DEC-020` dan `HRD-DEC-021`. Revision `5` mendaftarkan `HRD-Q-18` s.d. `HRD-Q-33` yang lahir dari PHASE 2A. **Revision `6` (bagian 20) adalah PHASE 2A.1 — Flow Evidence Hardening**: audit source read-only atas flow 01–04, menutup `HRD-Q-21`, `HRD-Q-24`, `HRD-Q-28`, dan bagian source-resolvable `HRD-Q-22`; menemukan tiga celah implementasi baru (`HRD-Q-34`, `HRD-Q-35`, `HRD-Q-36`); dan menurunkan sejumlah edge transisi dari `[EXISTING]` menjadi `[OPEN]` atau `PERMISSION_MAPPING`. **Revision `7` (bagian 21) adalah PHASE 2A.2 — Owner Decision Closure**: `HRD-DEC-022` s.d. `HRD-DEC-025` menutup `HRD-Q-34`, `HRD-Q-35`, `HRD-Q-36`, dan sisa `HRD-Q-22`; header baseline SHA dipisah audited vs current verified. **Revision `8` (bagian 22) adalah PHASE 2B**: flow 05–09 ditulis (penjadwalan kerja, ubah jadwal/tukar shift, koreksi kehadiran, izin pulang cepat, kotak masuk terpadu); mendaftarkan `HRD-Q-37` s.d. `HRD-Q-46`; menutup `HRD-Q-12` dan `HRD-Q-13`; mencatat satu kontradiksi belum-rekonsiliasi terhadap flow 03 (`HRD-Q-44`). **Revision `9` (bagian 23) adalah PHASE 2B.1 — Source Closure & Product Decision Pass**: menutup `HRD-Q-39`, `HRD-Q-41`, `HRD-Q-44`, `HRD-Q-46`, dan `AC-F07-02` lewat audit source; `HRD-DEC-026` s.d. `HRD-DEC-030` menutup `HRD-Q-37`, `HRD-Q-38`, `HRD-Q-40`, `HRD-Q-42`, `HRD-Q-43`, dan `HRD-Q-45`; mendaftarkan `HRD-Q-47`; mengoreksi wording flow 05 dan flow 08; memperbarui classification roadmap; mengoreksi cakupan `PHASE 2C` menjadi flow 10–14. **Revision `10` (bagian 24–25) mencatat `HRD-Q-48` (fallback 480 menit) dan penegasan klasifikasi `TrxLeaveRequestApproval`, lalu menulis `PHASE 2C`**: flow 10–14 (payroll `PARTIAL`, lifecycle/offboarding, kompetensi/pelatihan, kinerja, hubungan karyawan/disiplin); mendaftarkan `HRD-Q-49` s.d. `HRD-Q-53`. Tidak ada source code, database, atau frontend yang diubah pada revision manapun sejak revision 5. Seluruh pass sebelumnya tetap utuh dan ditandai HISTORICAL SNAPSHOT |
| Status | `approved`. Seluruh keputusan rekayasa, produk teknis, kredensialing klinis (`HRD-DEC-005`), hubungan industrial, dan privasi rekam kesehatan kerja K3RS (`HRD-DEC-010` disahkan lewat `HRD-DEC-176`) telah disetujui penuh (`approved`) oleh pemilik teknis dan otoritas K3RS (`HRD-DEC-015`). Tidak ada lagi keputusan sensitif yang berstatus draft! |
| Pass | **Scope pass**, **Closure pass**, **Amendment pass**, lalu **Amendment pass 1.1**. Rinciannya ada di bagian 14, 15, dan 16 |
| Module | `human-resource` / `HumanResource`, prefix entity `Hrd` |
| Product/domain owner | **Pemilik teknis:** pengguna, ditetapkan `HRD-DEC-015`. **Pemilik kebijakan bisnis, Komite Medik, dan K3RS:** masih `OPEN`, lihat `HRD-Q-01` |
| Backend audited SHA | `ecdc135` (branch `AndryZain`, repository `NewQuilvianSystemBackend`) — **historical**, tempat seluruh fakta source pada dokumen ini pertama kali dibuktikan. Tidak diganti agar provenance audit lama tetap utuh |
| Backend current verified baseline | `16b8b71` (`origin/QuilvianIntegrationBackend`) — **implementation authority terkini**, ditetapkan `HRD-DEC-021`. Impact scan bagian 17.1 membuktikan seluruh source HR identik byte-per-byte dengan `ecdc135`, sehingga fakta yang diaudit tetap berlaku penuh di baseline ini |
| Frontend SHA | `2a1cea784` (branch `AgentCodexFrontend`, repository `QuilvianSystemFrontendDev`) |
| Tanggal pass | 2026-08-27 |
| Capability map | **Sudah ada sejak 27 Agustus 2026.** [`01-existing-capability-map.md`](./01-existing-capability-map.md) revision `1.0`, status `source-audited`. Scope pada dokumen ini semula dikunci tanpa audit; audit itu kini tersedia dan mengoreksi beberapa pembacaan awal, lihat bagian 13 |
| Masukan produk | `docs/Modul-RS/PRD_to_MVP_HRD_Quilvian_Target_100.md` — dibuat di luar alur skill, statusnya di sini **belum** menjadi PRD blueprint yang berlaku |

---

## 0. Kenapa dokumen ini ada

Modul Human Resource sudah dikerjakan lebih dulu di backend dan frontend, sementara jalur
blueprint yang dipakai modul lain (`rawat-inap`, `igd`, `billing-kasir`, `pharmacy`, dan
seterusnya) belum pernah dibuka untuk modul ini. Akibatnya modul HR punya banyak source code
tetapi tidak punya rantai telusur: tidak ada decision log, tidak ada capability map, tidak ada
kontrak API terkunci, tidak ada roadmap task, dan tidak ada laporan task tracked.

Dokumen ini adalah artefak **pertama** dari rantai tersebut. Isinya bukan desain dan bukan
rencana kerja. Isinya adalah pemisahan tegas antara:

- **Fact** — hal yang sudah dapat dibuktikan dari source code hari ini;
- **Conflict** — hal yang saling bertentangan antara dokumen dan source code;
- **Assumption** — hal yang saya simpulkan sendiri dan masih boleh dibantah;
- **Open Question** — hal yang hanya boleh dijawab manusia yang berwenang;
- **Decision** — jawaban yang sudah dikunci pemilik berwenang.

Pemisahan wewenang yang dipakai dokumen ini:

- Keputusan **proses rekayasa** — bagaimana blueprint disusun, konvensi route, otoritas skema,
  batas kepemilikan antar modul — sah diputuskan pengguna sebagai pemilik pekerjaan, dan
  ditandai `approved`.
- Keputusan **kebijakan bisnis dan klinis** — nilai cuti, tarif lembur, aturan payroll, syarat
  kredensial, gerbang keselamatan pasien — hanya sah bila diputuskan pemilik berwenang seperti
  pemilik produk, Komite Medik, Komite Keperawatan, atau K3RS. Jawaban informal atas hal-hal
  itu dicatat sebagai **posisi sementara** berstatus `draft`, bukan approval.

---

## 1. Scope dan Outcome

### 1.1 Kalimat batas scope

> Modul `human-resource` mengelola seluruh siklus hidup tenaga kerja rumah sakit — dari
> perencanaan kebutuhan tenaga, rekrutmen, pengangkatan, penempatan, penjadwalan, kehadiran,
> cuti dan lembur, penggajian, kompetensi, kinerja, kredensial dan kewenangan klinis,
> kesehatan kerja staf, sampai pemberhentian — beserta layanan mandiri pegawai dan atasan
> atas transaksi-transaksi tersebut.

### 1.2 Di dalam scope

| Ref | Kemampuan | Bukti source hari ini |
|---|---|---|
| `IN-01` | Master data HR (organisasi, jabatan, shift, payroll, kredensial, pelatihan, kinerja, cuti, lembur, workflow) | `Areas/Corporate/HumanResource/MasterData/**` — 65 controller |
| `IN-02` | Profil dan administrasi kepegawaian (perubahan data, penempatan organisasi/jabatan/atasan, riwayat, penetapan gaji) | `Areas/Corporate/HumanResource/WorkforceCore/**` — 14 controller |
| `IN-03` | Perencanaan tenaga kerja dan staffing | `Areas/Corporate/HumanResource/WorkforcePlanning/**` — 11 model, **0 controller** |
| `IN-04` | Rekrutmen dan hiring | `Areas/Corporate/HumanResource/RecruitmentManagement/**` — 20 model, **0 controller** |
| `IN-05` | Onboarding, orientasi, probation, lifecycle, offboarding | `Areas/Corporate/HumanResource/LifecycleManagement/**` — 21 model, 1 controller |
| `IN-06` | Penjadwalan, shift, on-call, tukar shift | `Areas/Corporate/HumanResource/SchedulingManagement/**` — 11 model, 3 controller |
| `IN-07` | Kehadiran dan koreksi kehadiran | `Areas/Corporate/HumanResource/AttendanceManagement/**` — 14 model, 9 controller |
| `IN-08` | Cuti, izin, dan saldo cuti | `Areas/Corporate/HumanResource/LeaveManagement/**` — 17 model, 12 controller |
| `IN-09` | Lembur dan kompensasi lembur | `Areas/Corporate/HumanResource/OvertimeManagement/**` — 11 model, 9 controller |
| `IN-10` | Payroll dan benefit | `PayrollManagement` 19 model / 6 controller; `BenefitManagement` 9 model / **0 controller** |
| `IN-11` | Kredensial, lisensi, sertifikasi, kewenangan klinis | `Areas/Corporate/HumanResource/CredentialingManagement/**` — 18 model, 5 controller |
| `IN-12` | Kompetensi dan pelatihan | `Areas/Corporate/HumanResource/LearningAndDevelopment/**` — 13 model, 2 controller |
| `IN-13` | Manajemen kinerja | `Areas/Corporate/HumanResource/PerformanceManagement/**` — 11 model, 2 controller |
| `IN-14` | Kesehatan dan keselamatan kerja staf | `Areas/Corporate/HumanResource/OccupationalHealthManagement/**` — 10 model, 1 controller |
| `IN-15` | Hubungan karyawan dan kedisiplinan | `Areas/Corporate/HumanResource/EmployeeRelationManagement/**` — 8 model, 1 controller |
| `IN-16` | Layanan HR dan tiket kepegawaian | `Areas/Corporate/HumanResource/HrServiceManagement/**` — 8 model, **0 controller** |
| `IN-17` | Perjalanan dinas dan reimbursement | `BusinessTravelManagement` 13 model / **0 controller**; `ExpenseManagement` 7 model / **0 controller** |
| `IN-18` | Workflow dan approval HR bersama | `Areas/Corporate/HumanResource/WorkflowManagement/**` — 9 model, 6 controller |
| `IN-19` | Layanan mandiri pegawai dan atasan | `Areas/SelfServices/HumanResource/Controllers/**` — 13 controller |

### 1.3 Di luar scope — untuk modul lain

| Ref | Kemampuan | Pemilik | Titik sentuh yang boleh dibahas di sini |
|---|---|---|---|
| `OUT-01` | Pembayaran, posting akuntansi, dan penyelesaian kas payroll | Finance / Billing | Bentuk data serah terima payroll ke Finance, siapa yang menutup periode |
| `OUT-02` | Data klinis pasien, tindakan, volume, dan mutu layanan | Health Services (Rawat Jalan, Rawat Inap, IGD) | Sumber angka untuk OPPE/FPPE, dan pengecekan kewenangan klinis saat pelayanan |
| `OUT-03` | Akun aplikasi, role, permission, dan pencabutan akses | Administrator / Identity | Perintah buat akun saat onboarding dan cabut akses saat offboarding |
| `OUT-04` | Penyimpanan berkas dan dokumen terlampir | Shared platform | Cara HR menyimpan ijazah, STR, SIP, sertifikat, dan hasil MCU |
| `OUT-05` | Jadwal praktik dokter untuk pendaftaran pasien | Health Services | **Sudah diputuskan `HRD-DEC-006`:** dua hal berbeda. Yang masih dibahas hanya perlakuan jam praktik yang berada di luar jadwal kerja (`HRD-Q-09`) |
| `OUT-06` | Aturan pengendalian infeksi dan tindak lanjut pajanan | PPI / K3RS | Siapa pemilik proses saat terjadi tertusuk jarum |

Daftar **Di dalam scope** sudah dikonfirmasi lewat `HRD-DEC-003`: seluruh 21 capability
dirancang dalam satu blueprint utuh. Daftar **Di luar scope** masih usulan, kecuali `OUT-05`
yang sudah dikunci `HRD-DEC-006`. Titik sentuh dengan Finance, Administrator/Identity, dan
PPI/K3RS belum dikonfirmasi pemilik masing-masing modul.

---

## 2. Glossary

Istilah berikut dipakai konsisten di seluruh artefak blueprint HR. Definisi ini diambil dari
source code, bukan dikarang.

| Istilah | Arti yang dipakai di sini | Contoh |
|---|---|---|
| Workforce | Orang yang dikelola HR, mencakup pegawai internal, dokter, dan pengguna eksternal | Satu perawat ruang Melati adalah satu workforce |
| Employee | Workforce yang berstatus pegawai rumah sakit | Perawat tetap, staf administrasi |
| External User | Workforce yang bekerja untuk rumah sakit tetapi bukan pegawai | Dokter tamu, vendor, mahasiswa praktik |
| Assignment | Penempatan seorang workforce pada organisasi, jabatan, atau atasan, yang berlaku mulai tanggal tertentu | Perawat A ditempatkan di Unit Melati mulai 1 September |
| Effective date | Tanggal mulai berlakunya sebuah perubahan, terpisah dari tanggal pencatatan | Kenaikan gaji dicatat 27 Agustus, berlaku 1 September |
| Raw attendance log | Rekaman mentah dari mesin absensi atau aplikasi, tidak boleh diubah hasil olahan | Tap sidik jari jam 07:58 |
| Daily attendance | Hasil olahan satu hari kerja setelah jadwal, cuti, dan lembur diperhitungkan | Hadir, terlambat 12 menit |
| Credential | Bukti kelayakan tenaga kesehatan: ijazah, STR, SIP, sertifikat | STR perawat berlaku sampai 2028 |
| Clinical privilege | Kewenangan klinis yang secara resmi diberikan rumah sakit kepada tenaga medis | Dokter B berwenang melakukan tindakan tertentu |
| SPK/RKK | Surat Penugasan Klinis dan Rincian Kewenangan Klinis | Dokumen resmi hasil kredensial |
| OPPE | Evaluasi praktik profesional berkelanjutan | Penilaian rutin kinerja praktik dokter |
| FPPE | Evaluasi praktik profesional terfokus | Penilaian khusus saat ada temuan |
| Self service | Transaksi yang diajukan sendiri oleh pegawai dari akunnya | Pegawai mengajukan cuti |

---

## 3. Aktor dan Tanggung Jawab

Daftar aktor diambil dari PRD dan **belum** diverifikasi terhadap role/permission yang benar
ada di sistem. Verifikasi itu pekerjaan `/qv-trace`, bukan wawancara ini.

| Aktor | Tanggung jawab utama di modul ini | Status verifikasi |
|---|---|---|
| HR Admin | Master data, profil pegawai, administrasi kepegawaian | `UNKNOWN` |
| HR Manager | Approval, kebijakan, exception, audit | `UNKNOWN` |
| Recruiter | Requisition sampai hiring | `UNKNOWN` |
| Kepala Unit / Manager | Kebutuhan tenaga, jadwal, approval tim | `UNKNOWN` |
| Pegawai | Layanan mandiri | `UNKNOWN` |
| Payroll Officer | Periode payroll, rekonsiliasi, finalisasi | `UNKNOWN` |
| Komite Medik / Subkomite Kredensial | Kredensial dan kewenangan klinis dokter | `UNKNOWN` |
| Komite Keperawatan | Kredensial dan kewenangan klinis perawat | `UNKNOWN` |
| K3RS / Occupational Health | Kesehatan dan keselamatan kerja staf | `UNKNOWN` |
| Auditor / Akreditasi | Baca evidence, tidak mengubah data | `UNKNOWN` |

---

## 4. Fakta Source Code

Semua baris di bawah ini dapat diperiksa ulang pada SHA yang tercatat di header. Ini **fakta**,
bukan keputusan.

### 4.1 Backend — sebaran controller terhadap model

| Domain | Model | Controller | Pembacaan |
|---|---:|---:|---|
| `MasterData` | 87 | 65 | Matang |
| `WorkforceCore` | 21 | 14 | Matang |
| `LeaveManagement` | 17 | 12 | Matang |
| `AttendanceManagement` | 14 | 9 | Matang |
| `OvertimeManagement` | 11 | 9 | Matang |
| `PayrollManagement` | 19 | 6 | Sebagian |
| `WorkflowManagement` | 9 | 6 | Sebagian |
| `CredentialingManagement` | 18 | 5 | Sebagian |
| `SchedulingManagement` | 11 | 3 | Tipis |
| `PerformanceManagement` | 11 | 2 | Tipis |
| `LearningAndDevelopment` | 13 | 2 | Tipis |
| `LifecycleManagement` | 21 | 1 | Sangat tipis |
| `OccupationalHealthManagement` | 10 | 1 | Sangat tipis |
| `EmployeeRelationManagement` | 8 | 1 | Sangat tipis |
| `RecruitmentManagement` | 20 | **0** | Skema tanpa API |
| `BusinessTravelManagement` | 13 | **0** | Skema tanpa API |
| `WorkforcePlanning` | 11 | **0** | Skema tanpa API |
| `BenefitManagement` | 9 | **0** | Skema tanpa API |
| `HrServiceManagement` | 8 | **0** | Skema tanpa API |
| `ExpenseManagement` | 7 | **0** | Skema tanpa API |
| `WorkforceProfileManagement` | 0 | 1 | Hanya controller |
| `SelfServices/HumanResource` | — | 13 | Matang |

`FACT-01` — Total **68 model** tersebar di enam domain yang tidak punya satu pun controller.
Menurut gate nomor 7 pada PRD, kondisi ini secara langsung membuat target 100% tidak tercapai.

### 4.2 Backend — endpoint layanan mandiri yang sudah ada

Tag Swagger dan tabel API resmi belum ditulis, tetapi route-nya sudah dapat dibuktikan.

| Controller | Base route |
|---|---|
| `HumanResourceContextController` | `api/v1/self-services/human-resource/context` |
| `AttendanceSelfServiceController` | `api/v1/self-services/human-resource/attendance` |
| `AttendanceCorrectionSelfServiceController` | `api/v1/self-services/human-resource/attendance-corrections` |
| `LeaveRequestController` | `api/v1/self-services/human-resource/leave/requests` |
| `LeaveBalanceSelfServiceController` | `api/v1/self-services/human-resource/leave/balances` |
| `LeaveCalendarSelfServiceController` | `api/v1/self-services/human-resource/leave/calendar` |
| `LeaveCancellationSelfServiceController` | `api/v1/self-services/human-resource/leave/cancellations` |
| `LeaveReturnToWorkController` | `api/v1/self-services/human-resource/leave/return-to-work` |
| `OvertimeSelfServiceController` | `api/v1/self-services/human-resource/overtime` |
| `ScheduleChangeSelfServiceController` | `api/v1/self-services/human-resource/schedule-change-requests` |
| `ShiftSwapSelfServiceController` | `api/v1/self-services/human-resource/shift-swap-requests` |
| `EmployeeProfileChangeSelfServiceController` | `api/v1/self-services/human-resource/profile-changes` |
| `ResignationSelfServiceController` | `api/v1/self-services/human-resource/resignation-requests` |

### 4.3 Frontend — route yang benar-benar ada

`FACT-02` — `src/app/hr/` **hanya** berisi `master-data/`, dengan 64 kelompok entity berpola
lengkap `list` → `create` → `[slug]` → `[slug]/update`.

`FACT-03` — Di luar master data, route HR yang ada hanya dua:

- `src/app/self-services/human-resource/employee/dashboard/page.jsx`
- `src/app/karyawan/Absensi-Karyawan/FormAbsensi/page.jsx`

`FACT-04` — Tidak ada route sama sekali untuk sebelas dari tiga belas controller layanan
mandiri: cuti, saldo cuti, kalender cuti, pembatalan cuti, kembali kerja, lembur, koreksi
kehadiran, perubahan data, tukar shift, ubah jadwal, dan resign.

`FACT-05` — Menu `Administrasi Kepegawaian` pada
[`src/utils/menu-sidebar/menu-items.jsx`](../../../../../../d:/Projects/QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx)
baris 517–557 menunjuk ke enam alamat yang **tidak punya halaman**:

| Label menu | `pathname` | Halaman ada? |
|---|---|---|
| Perubahan Data Karyawan | `/hr/workforce-core/employee-profile-changes` | **Tidak** |
| Penempatan Organisasi | `/hr/workforce-core/organization-assignments` | **Tidak** |
| Penempatan Jabatan | `/hr/workforce-core/position-assignments` | **Tidak** |
| Relasi Atasan | `/hr/workforce-core/manager-assignments` | **Tidak** |
| Riwayat Kepegawaian | `/hr/workforce-core/employment-histories` | **Tidak** |
| Penetapan Gaji | `/hr/workforce-core/salary-assignments` | **Tidak** |

Enam menu ini akan membawa pengguna ke halaman kosong atau error. Ini melanggar gate nomor 6
pada PRD, dan sudah bisa dinyatakan sebagai cacat produksi hari ini.

`FACT-06` — Tidak ada satu pun route untuk atasan atau manajer. Folder `src/app/manajer`
tidak ada, dan tidak ada kotak masuk approval di mana pun.

### 4.4 Artefak tata kelola

`FACT-07` — `docs/module-blueprints/human-resource/` sebelumnya **belum ada**. Modul HR adalah
satu-satunya modul besar tanpa blueprint, sementara `rawat-inap`, `igd`, `billing-kasir`,
`insurance-management`, `operations`, `pharmacy`, dan `rawat-jalan` sudah punya.

`FACT-08` — Registry sudah mengenali modul ini:
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 9 mencatat
`Corporate / SelfServices | Human Resource | BUSINESS DOMAIN | Hrd | ACTIVE / LEGACY`. Jadi
prefix `Hrd` sudah sah dan `QBE-MOD-002` tidak memblokir modul ini.

---

## 5. Conflict — dokumen versus source code

Bagian ini adalah koreksi terhadap `PRD_to_MVP_HRD_Quilvian_Target_100.md`. Setiap butir
menyebut lokasi yang perlu diperbaiki.

| ID | Isi PRD | Kenyataan pada SHA hari ini | Usulan koreksi | Status |
|---|---|---|---|---|
| `HRD-CONF-01` | §6.1 menyebut navigasi `Layanan Kepegawaian` berisi `Akun`, `Karyawan`, `Manajer` sebagai *existing yang harus dipertahankan verbatim* | Ketiga label itu **tidak ada** di `menu-items.jsx`. Yang ada hanya `Sumber Daya Manusia` dengan dua anak: `Master Data` dan `Administrasi Kepegawaian` | Turunkan dari "existing" menjadi "menu usulan", atau tunjukkan branch tempat menu itu benar-benar ada | `draft` |
| `HRD-CONF-02` | §14 menyebut Recruitment dan Workforce Planning "controller operasional belum terbukti" | Bukan "belum terbukti" — hasil hitung menunjukkan **nol controller**. Sama untuk Benefit, HrService, BusinessTravel, dan Expense yang tidak disebut PRD | Ganti label menjadi `MISSING` yang terverifikasi, dan tambahkan empat domain yang terlewat | `draft` |
| `HRD-CONF-03` | §1 menyebut *existing functional coverage sekitar 83%* dan *operational readiness 65–70%* | Angka ini tidak dapat direproduksi dari bukti apa pun. Dari sisi frontend, dari 21 capability hanya master data yang benar-benar operasional; sisi operasional HR praktis 0% | Hapus angka persentase, atau ganti dengan hitungan yang punya rumus dan bukti | `draft` |
| `HRD-CONF-04` | §29 menyatakan evidence backend `branch master` dan frontend `branch QuilvianDevV2` | Pekerjaan nyata ada di backend `AndryZain` (`ecdc135`) dan frontend `AgentCodexFrontend` (`2a1cea784`) | Perbarui evidence ke branch dan SHA yang benar-benar dibaca | `draft` |
| `HRD-CONF-05` | §6.1 menyebut gap frontend, tetapi tidak menyebut enam menu yang menunjuk ke halaman kosong | Enam menu `Administrasi Kepegawaian` semuanya menunjuk ke route yang tidak ada | Naikkan menjadi temuan cacat produksi, bukan sekadar "gap" | `draft` |
| `HRD-CONF-06` | PRD tidak membahas konvensi route | Halaman absensi baru dipasang di `src/app/karyawan/Absensi-Karyawan/FormAbsensi`, memakai Bahasa Indonesia dan PascalCase, sedangkan konvensi modul ini adalah `src/app/self-services/human-resource/**` dengan kebab-case | Perlu keputusan: pindahkan ke konvensi baku, atau resmikan pengecualian | `draft` |
| `HRD-CONF-07` | §20 memuat 21 "Task HRD-xx" | Ukurannya bukan task. Satu baris seperti "Operasionalisasi Recruitment dan Hiring" mencakup 20 model dan belasan endpoint. Ini epic, bukan task yang bisa dikerjakan satu orang dalam satu slice | Turunkan namanya menjadi epic; task sesungguhnya dibuat `/qv-plan` | `draft` |

---

## 6. Assumption

Butir berikut saya simpulkan sendiri. Boleh dibantah kapan pun.

| ID | Asumsi | Kalau salah, dampaknya |
|---|---|---|
| `HRD-ASM-01` | ~~Modul HR terlalu besar untuk satu blueprint tunggal dan perlu dipecah~~ — **ditolak** oleh `HRD-DEC-003`; pengguna memilih satu blueprint utuh | Risiko yang tersisa dan harus dipantau: dokumen desain berukuran besar, dan persetujuannya menunggu pemilik produk yang sampai sekarang belum ditunjuk (`HRD-Q-01`) |
| `HRD-ASM-02` | Backend tetap menjadi sumber kebenaran kontrak; frontend menyesuaikan | Kalau terbalik, banyak endpoint existing harus diubah |
| `HRD-ASM-03` | Enam domain tanpa controller memang belum pernah dipakai produksi, sehingga masih bebas dirancang ulang. Asumsi ini **dipakai sebagai dasar** `HRD-DEC-004` | Kalau ternyata tabelnya sudah berisi data yang masuk lewat jalur lain — impor manual, skrip, atau migrasi V1 — maka penurunan ERD ulang berubah menjadi pekerjaan migration, bukan perancangan bebas. Lihat `HRD-Q-05` |
| `HRD-ASM-04` | Prioritas terdekat adalah menutup jalur yang backend-nya sudah matang tetapi frontend-nya belum ada, karena itu nilai tercepat dengan risiko terendah | Kalau prioritas rumah sakit ternyata rekrutmen, urutan kerja berubah total |

---

## 7. Frontend Decision Authority

| Decision ID | Area | Owner | Status | Allowed range | Evidence |
|---|---|---|---|---|---|
| `HRD-FE-01` | Penempatan route halaman operasional HR | `OPEN` | `draft` | `/hr/<domain>/<capability>` mengikuti pola `src/app/hr/master-data/**` | `FACT-02`, `FACT-05` |
| `HRD-FE-02` | Penempatan route layanan mandiri | Pengguna | `approved` | **Wajib** `src/app/self-services/human-resource/**` dengan kebab-case, mengikuti `employee/dashboard`. `src/app/karyawan/**` tidak dipakai lagi untuk halaman baru | `HRD-DEC-007` |
| `HRD-FE-03` | Bentuk tampilan daftar, form, dan modal | `DEV_DISCRETION` | `draft` | Wajib mengikuti halaman master data terdekat; tidak boleh membuat design system baru | `AGENTS.md` bagian UI and UX Rules |
| `HRD-FE-04` | Label menu berbahasa Indonesia | `OPEN` | `draft` | Label baru harus disetujui pemilik produk; label existing tidak diubah | `menu-items.jsx` |
| `HRD-FE-05` | Kotak masuk approval atasan: menu tersendiri atau menyatu per transaksi | `OPEN` | `draft` | — | `FACT-06` |

---

## 8. Decision Log

Belum ada satu pun `Decision` berstatus `approved`. Yang tercatat baru fakta, konflik, asumsi,
dan pertanyaan.

| Decision ID | Type | Keputusan/pertanyaan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-001` | Decision | Blueprint modul `human-resource` dibuka dan seluruh artefak berikutnya ditulis di `docs/module-blueprints/human-resource/` | Pengguna | `draft` | — | Permintaan pengguna 2026-08-27 |
| `HRD-DEC-002` | Decision | `PRD_to_MVP_HRD_Quilvian_Target_100.md` diperlakukan sebagai **masukan produk**, bukan PRD blueprint. PRD resmi lahir sebagai `04-prd-to-mvp.md` setelah desain | Pengguna | `draft` | — | Struktur `rawat-inap`, `igd` |
| `HRD-DEC-004` | Decision | **Otoritas skema bersifat hybrid.** Domain yang sudah punya controller diperlakukan sebagai kontrak existing: skemanya dikunci, perubahan hanya lewat `EXTEND` atau `REPAIR` yang berbukti. Enam domain tanpa controller (`RecruitmentManagement`, `BusinessTravelManagement`, `WorkforcePlanning`, `BenefitManagement`, `HrServiceManagement`, `ExpenseManagement`, total 68 model) diturunkan ulang ERD-nya dari proses bisnis rumah sakit; 68 model existing berstatus **kandidat**, bukan jawaban | Pengguna | `approved` | Pengguna, 2026-08-27 | Jawaban wawancara 2026-08-27; bukti hitung pada bagian 4.1 |
| `HRD-Q-01` | Open Question | Siapa pemilik produk/domain HR yang berwenang menyetujui keputusan modul ini? | — | `draft` | — | Header dokumen |
| `HRD-DEC-003` | Decision | Modul dirancang sebagai **satu blueprint utuh** untuk seluruh 21 capability, bukan dipecah menjadi beberapa sub-blueprint atau gelombang terpisah. Batas rilis pertama tetap ditulis di dalam `04-prd-to-mvp.md`, sehingga desain yang menyeluruh tidak memaksa pengerjaan serentak | Pengguna | `approved` | Pengguna, 2026-08-27 | Jawaban wawancara 2026-08-27 |
| `HRD-Q-02` | Open Question | ~~Bagaimana modul sebesar ini dipecah agar bisa didesain dan disetujui?~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-003` | `HRD-ASM-01` |
| `HRD-Q-03` | Open Question | Enam menu `Administrasi Kepegawaian` yang menunjuk halaman kosong: diperbaiki lebih dulu, disembunyikan, atau dibiarkan? | — | `draft` | — | `FACT-05` |
| `HRD-Q-04` | Open Question | Halaman absensi di `src/app/karyawan/Absensi-Karyawan/FormAbsensi` dipindahkan ke konvensi baku atau diresmikan sebagai pengecualian? | — | `draft` | — | `HRD-CONF-06` |
| `HRD-Q-05` | Open Question | Enam domain tanpa controller: apakah sudah ada data produksi di tabelnya? | — | `draft` | — | `FACT-01`, `HRD-ASM-03` |
| `HRD-Q-06` | Open Question | Dua puluh nilai kebijakan pada PRD §28 belum punya pemilik keputusan | — | `draft` | — | PRD §28 |
| `HRD-DEC-006` | Decision | **Jadwal kerja dan jadwal praktik adalah dua hal berbeda.** Jadwal kerja HR dipakai untuk kehadiran, lembur, dan tunjangan shift. Jadwal praktik dokter tetap milik Health Services dan dipakai untuk pendaftaran pasien. HR **bukan** sumber kebenaran jadwal praktik dan **bukan** jalur kritis pendaftaran pasien | Pengguna | `approved` | Pengguna, 2026-08-27 | Jawaban wawancara 2026-08-27 |
| `HRD-Q-09` | Open Question | Turunan `HRD-DEC-006`: apa yang berlaku bila seorang dokter praktik pada jam yang tidak ada dalam jadwal kerjanya? Apakah jam itu tetap dihitung kehadiran, dianggap lembur, atau diabaikan? | — | `draft` | — | `HRD-DEC-006` |
| `HRD-DEC-007` | Decision | **Konvensi route layanan mandiri adalah `src/app/self-services/human-resource/**` dengan kebab-case.** Halaman absensi dipindahkan dari `src/app/karyawan/Absensi-Karyawan/FormAbsensi/` ke `src/app/self-services/human-resource/employee/attendance/`, sejajar dengan `employee/dashboard` yang sudah ada. Sepuluh halaman layanan mandiri berikutnya mengikuti konvensi yang sama | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-CONF-06`, `FACT-03` |
| `HRD-Q-07` | Open Question | ~~Jadwal kerja versus jadwal praktik~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-006` | `OUT-05` |
| `HRD-Q-04` | Open Question | ~~Konvensi route absensi~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-007` | `HRD-CONF-06` |
| `HRD-DEC-005` | Decision | **Posisi sementara yang fail-safe.** Kredensial dan kewenangan klinis kedaluwarsa **tidak** menghentikan pelayanan. HR menyediakan API pengecekan dan daftar pantau kedaluwarsa; modul klinis menampilkan peringatan dan mencatat siapa yang tetap melanjutkan beserta alasannya. Keputusan blokir keras ditahan sampai **Komite Medik** memutuskan per skenario klinis. Dasarnya: prinsip 9 PRD menyatakan sistem tidak boleh menciptakan hambatan yang membahayakan pasien | Komite Medik | `draft` | **Belum** — pilihan pengguna 2026-08-27 dicatat sebagai posisi sementara, bukan approval. Rilis produksi slice kredensial menunggu Komite Medik | PRD §9 prinsip 9, PRD §28 butir 18 |
| `HRD-Q-08` | Open Question | ~~Blokir keras versus peringatan~~ — posisi sementara diambil oleh `HRD-DEC-005`; yang masih terbuka adalah **pengesahan Komite Medik** dan daftar skenario klinis mana yang boleh diblokir keras | Komite Medik | `draft` | — | `HRD-DEC-005` |

---

## 9. Acceptance Criteria yang sudah dapat diuji hari ini

Hanya dua butir yang sudah cukup tegas untuk diuji tanpa menunggu keputusan siapa pun. Sisanya
menunggu jawaban pada bagian 8.

| ID | Kriteria | Cara menguji |
|---|---|---|
| `HRD-AC-01` | Tidak ada menu pada sidebar HR yang menunjuk ke alamat tanpa halaman | Untuk setiap `pathname` di bawah `corporateHumanResource`, harus ada `page.jsx` yang cocok di `src/app` |
| `HRD-AC-02` | Setiap controller layanan mandiri HR punya pemakai di frontend, atau dinyatakan resmi sebagai integration-only | Petakan 13 base route pada bagian 4.2 ke service frontend; setiap route tanpa pemakai harus punya alasan tertulis |
| `HRD-AC-03` | Seluruh halaman layanan mandiri HR berada di bawah `src/app/self-services/human-resource/` dengan kebab-case, sesuai `HRD-DEC-007` | Tidak boleh ada `page.jsx` layanan mandiri HR di luar folder itu; `src/app/karyawan/**` kosong atau tinggal pengalihan |
| `HRD-AC-04` | HR tidak menjadi jalur kritis pendaftaran pasien, sesuai `HRD-DEC-006` | Pendaftaran pasien tetap berjalan normal walau seluruh endpoint HR tidak dapat dihubungi |
| `HRD-AC-05` | Kredensial kedaluwarsa memberi peringatan yang tercatat, bukan penolakan, sesuai posisi sementara `HRD-DEC-005` | Tenaga medis dengan STR kedaluwarsa tetap dapat melanjutkan tindakan; sistem menyimpan identitas pelaku, waktu, dan alasan lanjut |

---

## 10. Open Questions dan Blocker

| ID | Pertanyaan | Memblokir | Pemilik |
|---|---|---|---|
| `HRD-Q-01` | Pemilik produk/domain HR | `DESIGN` — tanpa ini tidak ada yang berwenang menyetujui apa pun | Manajemen |
| `HRD-Q-05` | Ada tidaknya data produksi | `IMPLEMENTATION` — menentukan boleh tidaknya ubah skema | Backend owner |
| `HRD-Q-06` | Dua puluh nilai kebijakan | `LATER SLICE` untuk sebagian besar; `IMPLEMENTATION` untuk payroll, kredensial, dan cuti | Pemilik produk, Komite Medik, K3RS |
| `HRD-Q-09` | Dokter praktik di luar jadwal kerjanya dihitung apa | `DESIGN` untuk slice kehadiran dan lembur tenaga medis | Pemilik produk + Health Services |
| `HRD-Q-08` | Pengesahan Komite Medik atas `HRD-DEC-005`, dan daftar skenario klinis mana yang boleh diblokir keras | Tidak lagi memblokir `DESIGN` — posisi sementara sudah ada. Memblokir **rilis produksi** slice kredensial. **Ini pertanyaan keselamatan pasien**, tidak boleh diputuskan developer | Komite Medik |
| `HRD-Q-03` | Menu menunjuk halaman kosong | `IMPLEMENTATION` — cacat yang sudah nyata hari ini | Pemilik produk |

---

## 11. Yang sengaja tidak dikerjakan pada pass ini

- Tidak ada capability map resmi. Angka pada bagian 4 adalah hitungan cepat, bukan audit
  `READY TO REUSE` / `EXTEND` / `MISSING` per kemampuan. Itu tugas `/qv-trace`.
- Tidak ada arsitektur, ERD, kontrak API, roadmap, maupun migration di dokumen ini. Sesuai
  aturan `grill-me`, semua itu dilarang dibuat di sini.
- Tidak ada perubahan pada source code backend maupun frontend.
- Aturan internal modul tetangga tidak digali; hanya titik sentuhnya yang dicatat pada
  bagian 1.3.

---

## 12. Ringkasan pass ini

### 12.1 Keputusan yang lahir

| ID | Isi singkat | Status |
|---|---|---|
| `HRD-DEC-001` | Blueprint `human-resource` dibuka | `draft` |
| `HRD-DEC-002` | PRD lama diperlakukan sebagai masukan produk, bukan PRD blueprint | `draft` |
| `HRD-DEC-003` | Satu blueprint utuh untuk 21 capability; batas rilis ditulis di `04-prd-to-mvp.md` | `approved` |
| `HRD-DEC-004` | Otoritas skema hybrid: yang berjalan dikunci, 68 model tanpa controller diturunkan ulang | `approved` |
| `HRD-DEC-005` | Kredensial kedaluwarsa memberi peringatan, tidak memblokir pelayanan | `draft` — menunggu Komite Medik |
| `HRD-DEC-006` | Jadwal kerja HR bukan sumber jadwal praktik dokter | `approved` |
| `HRD-DEC-007` | Route layanan mandiri wajib `src/app/self-services/human-resource/**` kebab-case | `approved` |

### 12.2 Blocker yang tersisa

1. `HRD-Q-01` pemilik produk/domain belum ditunjuk. Ini blocker paling berat: tanpa pemilik,
   seluruh keputusan kebijakan bisnis tetap `draft` selamanya dan blueprint tidak bisa naik
   status `approved`.
2. `HRD-Q-05` belum diketahui apakah tabel milik enam domain tanpa controller sudah berisi
   data dari jalur lain. Ini menentukan apakah `HRD-DEC-004` menjadi perancangan bebas atau
   pekerjaan migration.
3. `HRD-Q-06` dua puluh nilai kebijakan pada PRD §28 belum punya pemilik keputusan.
4. `HRD-Q-08` pengesahan Komite Medik atas posisi sementara keselamatan pasien.
5. `HRD-Q-09` perlakuan jam praktik dokter di luar jadwal kerjanya.
6. `HRD-Q-03` enam menu yang menunjuk halaman kosong belum diputuskan penanganannya.

### 12.3 Langkah berikutnya

Scope pass sudah selesai: tujuan, batas, dan pertanyaan yang perlu diaudit sudah jelas.
Langkah yang tepat berikutnya adalah **`/trace-existing-capabilities`**, dengan alasan:

- `HRD-DEC-004` menuntut pemisahan tegas antara domain yang berjalan dan domain yang belum
  pernah dipakai. Pemisahan itu hanya sah bila berbasis audit, bukan hitungan folder;
- angka pada bagian 4 masih hitungan cepat dan belum berlabel `READY TO REUSE`,
  `REUSE WITH ADAPTER`, `EXTEND`, `REPAIR`, `MISSING`, `CONFLICT`, atau `UNKNOWN`;
- `HRD-CONF-03` menuntut angka cakupan yang punya rumus dan bukti, dan itu keluaran audit;
- `HRD-Q-05` sebagian dapat dijawab audit, misalnya dengan memeriksa `ApplicationDbContext`,
  konfigurasi EF, dan migration milik enam domain tersebut.

Setelah capability map ada, urutannya menjadi `/design-business-module` untuk arsitektur, ERD,
kontrak, dan `04-prd-to-mvp.md`, lalu `/plan-module-delivery` untuk memecah menjadi task.

---

## 13. Koreksi dari capability map 27 Agustus 2026 — HISTORICAL SNAPSHOT

> **HISTORICAL SNAPSHOT.** Isi bagian ini adalah keadaan pada saat pass tersebut dijalankan,
> bukan wewenang terbaru. Keputusan yang sudah digantikan ditandai `superseded` beserta
> penggantinya. Wewenang terbaru selalu ada pada bagian bernomor tertinggi.

`/trace-existing-capabilities` dijalankan setelah pass wawancara ini dan menghasilkan
[`01-existing-capability-map.md`](./01-existing-capability-map.md) revision `1.0`. Audit itu
mengoreksi tiga hal pada dokumen ini. Baris aslinya **tidak dihapus**; koreksinya dicatat di
sini supaya jejaknya utuh.

| Yang dikoreksi | Pembacaan awal | Hasil audit |
|---|---|---|
| `FACT-05` enam menu `Administrasi Kepegawaian` | Dibaca sebagai kemampuan yang hilang | Kemampuannya **sudah ada dan sudah dipakai** lewat editor profil di halaman detail pegawai, memanggil 14 controller `WorkforceCore`. Yang hilang hanya halaman berdiri sendirinya. Statusnya `REPAIR`, bukan `MISSING` — pekerjaannya jauh lebih kecil dari dugaan. Lihat capability map bagian 7.2 |
| `HRD-ASM-03` enam domain bebas dirancang ulang | Diasumsikan tabelnya belum ada | Tabelnya **sudah dibuat** oleh migration `20260726161839_initializeBigModulHRD2`, lengkap dengan konfigurasi EF dan `DbSet`. Perancangan ulang berarti mengubah atau membuang tabel yang sudah ada, bukan membuat di ruang kosong |
| `HRD-DEC-004` jumlah entity yang boleh dirancang ulang | 68 model | **67**. `MstWorkforceRequirement` sudah dilayani `WorkforceRequirementController` dan sudah dipakai frontend, sehingga tidak ikut dibebaskan |

Audit juga menemukan empat hal yang tidak terlihat pada pass ini dan menjadi pertanyaan baru
`HRD-TQ-01` sampai `HRD-TQ-10` pada capability map bagian 12. Yang paling mendesak:

- **`HRD-TF-001`** — tiga controller master data pelatihan tidak memakai `[Authorize]`, dan
  tidak ada `FallbackPolicy` maupun `RequireAuthorization` yang menutupinya. Dua puluh tujuh
  endpoint berpotensi terbuka tanpa autentikasi;
- **`HRD-TF-002`** — 40 entity memakai prefix `Wfp` yang tidak terdaftar di
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, bertentangan dengan `QBE-MOD-002`;
- **`HRD-TF-007`** — tidak ada satu pun test untuk HR di kedua repository.

`HRD-Q-05` tetap **terbuka**. Audit membuktikan aplikasi tidak dapat menulis ke enam domain
itu, tetapi tidak dapat membuktikan tidak ada data yang masuk lewat impor manual atau migrasi
V1. Itu memerlukan pemeriksaan database yang berada di luar wewenang audit source.

---

## 14. Closure Pass — 27 Agustus 2026 — HISTORICAL SNAPSHOT

> **HISTORICAL SNAPSHOT.** Isi bagian ini adalah keadaan pada saat pass tersebut dijalankan,
> bukan wewenang terbaru. Keputusan yang sudah digantikan ditandai `superseded` beserta
> penggantinya. Wewenang terbaru selalu ada pada bagian bernomor tertinggi.

Pass ini dijalankan setelah [`01-existing-capability-map.md`](./01-existing-capability-map.md)
revision `1.0` tersedia. SHA backend `ecdc135` dan frontend `2a1cea784` diperiksa ulang dan
masih sama dengan yang diaudit, sehingga peta **tidak basi**. Batas scope tidak berubah dan
tetap terkunci oleh `HRD-DEC-003`.

### 14.1 Keputusan yang lahir pada pass ini

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-008` | Decision | **Seluruh entity HR dinormalkan ke prefix `Hrd`.** Ratchet yang sudah dimulai di `AttendanceManagement` diteruskan sampai 322 entity `Trx*`, `Wfp*`, dan `Mst*` operasional ikut berganti nama. Pekerjaan ini dijalankan sebagai `LEGACY MIGRATION`, yaitu kampanye bertahap per domain dengan wewenang terpisah setiap kali, **bukan** penulisan ulang massal dalam satu task | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-TF-002`, `HRD-TF-003`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md:7` |
| `HRD-DEC-009` | Decision | **Tanggung jawab HR atas payroll berhenti setelah `execute` serah terima.** HR bertanggung jawab sampai data terhitung, terekonsiliasi, dan diserahkan. Pembayaran, posting akuntansi, pajak, dan pelaporan adalah milik Finance | Pengguna | `approved` | Pengguna, 2026-08-27 | Capability map §6.4 |
| `HRD-DEC-010` | Decision | **Rekam kesehatan kerja hanya dapat dibaca K3RS dan pegawai yang bersangkutan.** HR Admin dan atasan hanya melihat kesimpulan kelayakan kerja — layak, layak dengan pembatasan, atau belum layak — tanpa diagnosis maupun hasil pemeriksaan | Pengguna, disahkan pada Pass Wawancara 19 lewat `HRD-DEC-176` | `approved` | Disahkan oleh Pengguna pada 9 November 2026 (Pass Wawancara 19) | PRD §9 prinsip 7; `WfpHealthRecord` |
| `HRD-DEC-011` | Decision | **Persetujuan HR memakai satu kotak masuk terpadu lintas jenis transaksi.** Atasan membuka satu halaman berisi seluruh pengajuan yang menunggu persetujuannya. Detail tiap jenis tetap dibuka di halaman transaksinya sendiri | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-CAP-23`, `HRD-CAP-24` |

### 14.2 Konsekuensi `HRD-DEC-008` yang harus dijaga

Keputusan ini adalah yang paling mahal pada blueprint ini, dan jalannya sudah diatur kontrak.
Aturan yang mengikat setiap kampanye rename:

| Aturan | Isi |
|---|---|
| `QBE-NAM-003` | Nama di source dan nama tabel fisik dinormalkan **bersamaan**, tidak boleh salah satu saja |
| `QBE-DB-001` | Dependency fisik diaudit lebih dulu sebelum rename dijalankan |
| `QBE-DB-002` | Dilarang memakai `DROP` lalu `CREATE` bila rename yang mempertahankan data masih aman |

Yang perlu dijaga selama kampanye berjalan:

1. **Satu domain per kampanye.** Pola yang sudah terbukti adalah tiga migration kehadiran:
   `ChangeNameTrxAttendanceToHrdAttendance`, `NormalizeAttendanceCorrectionFamilyToHrd`, dan
   `RenameAttendancePersistenceToHrd`. Ulangi bentuk itu, jangan gabungkan banyak domain.
2. **Registry diperbarui lebih dulu.** Sebelum kampanye pertama berjalan, `Wfp` dan `Trx`
   harus tercatat di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` sebagai prefix legacy milik HR yang
   sedang dimigrasikan. Tanpa itu, kepemilikan 218 entity tetap tidak terbaca selama masa
   transisi yang panjang.
3. **Entity baru langsung `Hrd`.** Enam domain yang akan diturunkan ulang oleh `HRD-DEC-004`
   tidak boleh lagi memakai `Trx*` atau `Wfp*`.
4. **Risiko yang diterima.** Selama kampanye berjalan, modul HR akan memakai lebih dari satu
   gaya penamaan sekaligus. Ini konsekuensi yang sudah diketahui dan diterima, bukan cacat yang
   tidak disadari.

### 14.3 Konsekuensi `HRD-DEC-009` — yang masih harus dijawab

Batas sudah jelas, tetapi bentuk serah terimanya belum. Dua hal berikut menjadi pertanyaan
baru dan harus disepakati bersama Finance sebelum slice payroll dirancang:

- `HRD-Q-10` — bentuk data serah terima apa yang diterima Finance, dan apakah Finance menarik
  sendiri atau HR mengirim;
- `HRD-Q-11` — apa yang terjadi bila Finance menolak satu batch yang sudah `execute`. Apakah HR
  memakai `rollback` yang sudah ada, atau Finance memperbaiki di sisinya.

### 14.4 Konsekuensi `HRD-DEC-010` — bentuk yang harus dibangun

Keputusan ini menuntut pemeriksaan hak akses **per field**, bukan per halaman. Contoh nyata
supaya tidak salah bangun:

> Seorang atasan membuka profil anak buahnya untuk menyusun jadwal. Ia **boleh** melihat
> keterangan `Layak bekerja dengan pembatasan: tidak boleh shift malam sampai 30 September`.
> Ia **tidak boleh** melihat alasan medis di balik pembatasan itu.

Artinya satu endpoint yang mengembalikan seluruh isi `WfpHealthRecord` tidak cukup aman untuk
dipakai atasan. Perlu ada bentuk ringkas yang memang dirancang untuk konsumsi non-medis.

### 14.5 Konsekuensi `HRD-DEC-011` — batas yang perlu dikunci

Kotak masuk terpadu memakai ulang `WorkflowManagement` yang sudah ada. Yang masih terbuka:

- `HRD-Q-12` — apakah kotak masuk juga menampilkan pengajuan yang **sudah** diputuskan, atau
  hanya yang menunggu;
- `HRD-Q-13` — bagaimana perilaku saat atasan sedang cuti. Apakah delegasi otomatis memakai
  `TrxApprovalDelegation` yang sudah ada, dan siapa yang berwenang mengaktifkannya.

### 14.6 Keputusan ronde kedua

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-012` | Decision | **Enam menu `Administrasi Kepegawaian` dibuatkan halaman daftar lintas-pegawai.** Halaman menampilkan data seluruh pegawai pada satu periode, bukan data satu orang. Menu tidak dihapus dan tidak dialihkan | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-TF-005`, capability map §7.2 |
| `HRD-DEC-013` | Decision | **Jam praktik dokter di luar jadwal kerjanya dicatat sebagai pengecualian kehadiran yang menunggu keputusan atasan.** Atasan menentukan apakah jam itu menjadi lembur, penyesuaian jadwal, atau tidak dihitung. Tidak ada perhitungan otomatis | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-DEC-006`; mesin pengecualian pada `AttendanceManagement` |
| `HRD-DEC-014` | Decision | **Delapan route master data yang memakai kata gabung diseragamkan ke kebab-case sekarang**, bersamaan dengan konstanta frontend yang memanggilnya. Route baru wajib kebab-case | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-TF-006` |
| `HRD-DEC-015` | Decision | **Pengguna bertindak sebagai pemilik keputusan rekayasa dan produk teknis.** Keputusan yang menyentuh keselamatan pasien, privasi kesehatan, dan uang tetap `draft` sampai pemilik berwenangnya menetapkan | Pengguna | `approved` | Pengguna, 2026-08-27 | `HRD-Q-01` |
| `HRD-Q-01` | Open Question | ~~Siapa pemilik produk/domain HR~~ — sebagian tertutup oleh `HRD-DEC-015`. Yang masih terbuka: nama pemilik untuk kebijakan bisnis, Komite Medik, dan K3RS | Manajemen | `draft` | — | `HRD-DEC-015` |
| `HRD-Q-03` | Open Question | ~~Penanganan menu yang menunjuk halaman kosong~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-012` | `HRD-TF-005` |
| `HRD-Q-09` | Open Question | ~~Dokter praktik di luar jadwal kerja~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-013` | `HRD-DEC-006` |

### 14.7 Koreksi angka pada `HRD-TF-006`

Capability map menyebut lima belas route master data tidak seragam. Angka itu terlalu besar.
Pencarian awal menandai setiap route yang tidak memuat tanda hubung, padahal sebagian memang
kata tunggal yang tidak perlu dipisah.

Yang benar-benar perlu diubah oleh `HRD-DEC-014` ada **delapan**:

| Route sekarang | Menjadi | Controller |
|---|---|---|
| `actiontypes` | `action-types` | `DisciplinaryActionTypeController` |
| `casetypes` | `case-types` | `EmployeeRelationCaseTypeController` |
| `sanctiontypes` | `sanction-types` | `SanctionTypeController` |
| `violationtypes` | `violation-types` | `ViolationTypeController` |
| `workcalendars` | `work-calendars` | `WorkCalendarController` |
| `workschedules` | `work-schedules` | `WorkScheduleController` |
| `shiftgroups` | `shift-groups` | `ShiftGroupController` |
| `shiftpatterns` | `shift-patterns` | `ShiftPatternController` |

Yang **tidak** termasuk dan tetap dibiarkan: `shifts`, `doctors`, `employees`, `competencies`,
`professions`, dan `specializations`. Keenamnya kata tunggal berbentuk jamak dan sudah benar.

`organization` yang berbentuk tunggal sementara route lain jamak juga **tidak** termasuk.
Route itu punya sub-jalur `[type]` di frontend, sehingga perubahannya lebih berisiko daripada
tujuh route lain dan perlu dinilai terpisah. Dicatat sebagai `HRD-Q-14`.

### 14.8 Mengapa `HRD-DEC-014` dapat dijalankan dengan aman

Mengubah route adalah breaking change, dan `AGENTS.md` backend meminta konsumennya dinilai
lebih dulu. Penilaian itu sudah tersedia dari capability map, dan hasilnya mendukung keputusan
ini:

1. **Konsumen yang diketahui hanya satu**, yaitu frontend `QuilvianSystemFrontendDev`. Audit
   tidak menemukan konsumen lain di dalam workspace.
2. **Alamatnya terpusat.** Setiap route disimpan sebagai satu baris konstanta di
   `src/lib/constants/hr/master-data/<entity>/<entity>-constants.jsx`. Perubahan di sisi
   frontend berarti mengubah delapan baris, bukan menyisir seluruh source.
3. **Empat dari delapan route itu memang bermasalah sejak awal.** `actiontypes`, `casetypes`,
   `sanctiontypes`, dan `violationtypes` dimiliki empat controller yang salah tempat pada
   `HRD-TF-004`. Memperbaiki route dan memindahkan controller-nya masuk akal dikerjakan
   bersamaan.

Risiko yang tetap harus diterima: bila ada konsumen di luar workspace ini — misalnya aplikasi
lain, skrip integrasi, atau koleksi Postman tim — konsumen itu akan rusak tanpa peringatan.
Audit tidak dapat melihat ke luar workspace, jadi hal ini harus dipastikan manusia sebelum
perubahan dijalankan. Dicatat sebagai `HRD-Q-15`.

### 14.9 Status penutupan pertanyaan capability map

| Pertanyaan | Isi ringkas | Status |
|---|---|---|
| `HRD-TQ-01` | Nasib prefix `Wfp` | **Tertutup** oleh `HRD-DEC-008` |
| `HRD-TQ-02` | Kelanjutan ratchet `Hrd` | **Tertutup** oleh `HRD-DEC-008` |
| `HRD-TQ-03` | Tiga controller tanpa `[Authorize]` | **Terbuka** — perbaikan keamanan, menunggu wewenang tulis backend |
| `HRD-TQ-04` | Enam menu Administrasi Kepegawaian | **Tertutup** oleh `HRD-DEC-012` |
| `HRD-TQ-05` | Isi data pada 67 entity tanpa API | **Terbuka** — sama dengan `HRD-Q-05`, perlu pemeriksaan database |
| `HRD-TQ-06` | Batas serah terima payroll | **Tertutup** oleh `HRD-DEC-009`; bentuknya menyisakan `HRD-Q-10` dan `HRD-Q-11` |
| `HRD-TQ-07` | Privasi rekam kesehatan | **Tertutup sementara** oleh `HRD-DEC-010`, menunggu K3RS |
| `HRD-TQ-08` | Bentuk kotak masuk persetujuan | **Tertutup** oleh `HRD-DEC-011`; menyisakan `HRD-Q-12` dan `HRD-Q-13` |
| `HRD-TQ-09` | Empat controller yang salah tempat | **Tertutup** — digabungkan ke `HRD-DEC-014`, lihat bagian 14.8 butir 3 |
| `HRD-TQ-10` | Penamaan route master data | **Tertutup** oleh `HRD-DEC-014`, dengan koreksi jumlah pada bagian 14.7 |

Delapan dari sepuluh tertutup. Dua yang tersisa bukan keputusan desain: satu perbaikan
keamanan yang menunggu wewenang tulis, satu pemeriksaan database.

### 14.10 Open question yang masih terbuka

| ID | Pertanyaan | Memblokir | Pemilik |
|---|---|---|---|
| `HRD-Q-01` | Nama pemilik kebijakan bisnis, wakil Komite Medik, dan wakil K3RS | **Rilis produksi** slice kredensial dan kesehatan kerja. Tidak memblokir desain | Manajemen |
| `HRD-Q-05` | Apakah tabel 67 entity tanpa API sudah berisi data dari impor manual atau migrasi V1 | `IMPLEMENTATION` untuk enam domain yang diturunkan ulang | Pemilik database |
| `HRD-Q-06` | Dua puluh nilai kebijakan PRD pasal 28 | `LATER SLICE` untuk sebagian besar; `IMPLEMENTATION` untuk payroll, kredensial, dan cuti | Pemilik produk, Komite Medik, K3RS |
| `HRD-Q-08` | Pengesahan Komite Medik atas `HRD-DEC-005` dan daftar skenario yang boleh diblokir keras | **Rilis produksi** slice kredensial | Komite Medik |
| `HRD-Q-10` | Bentuk data serah terima payroll ke Finance, dan siapa yang menarik atau mengirim | `DESIGN` **hanya** untuk slice payroll | Pemilik produk + Finance |
| `HRD-Q-11` | Perilaku bila Finance menolak batch yang sudah `execute` | `DESIGN` **hanya** untuk slice payroll | Pemilik produk + Finance |
| `HRD-Q-12` | Apakah kotak masuk menampilkan pengajuan yang sudah diputuskan, atau hanya yang menunggu | `DESIGN` ringan untuk slice persetujuan | Pemilik teknis |
| `HRD-Q-13` | Perilaku delegasi saat atasan cuti, dan siapa yang berwenang mengaktifkannya | `DESIGN` untuk slice persetujuan | Pemilik produk |
| `HRD-Q-14` | Route `organization` yang berbentuk tunggal, ikut diseragamkan atau tidak | `LATER SLICE` | Pemilik teknis |
| `HRD-Q-15` | Apakah ada konsumen API HR di luar workspace ini yang akan rusak oleh `HRD-DEC-014` | `IMPLEMENTATION` untuk penggantian route | Pemilik teknis |
| `HRD-TQ-03` | Perbaikan tiga controller tanpa `[Authorize]` | `IMPLEMENTATION`. **Masalah keamanan yang sudah nyata hari ini** | Pemilik keamanan |

### 14.11 Acceptance criteria tambahan yang sudah dapat diuji

| ID | Kriteria | Cara menguji |
|---|---|---|
| `HRD-AC-06` | Rekam kesehatan kerja tidak bocor ke pemakai non-medis | Atasan membuka profil anak buah; response yang diterima memuat status kelayakan kerja, dan **tidak** memuat diagnosis maupun hasil pemeriksaan |
| `HRD-AC-07` | Satu kotak masuk memuat seluruh jenis pengajuan yang menunggu | Ajukan cuti, lembur, dan tukar shift atas nama tiga pegawai berbeda dengan atasan yang sama; ketiganya muncul pada satu halaman |
| `HRD-AC-08` | HR tidak melakukan pembayaran | Tidak ada endpoint HR yang mengubah status pembayaran; rantai berhenti pada `payroll-handoff/.../execute` |
| `HRD-AC-09` | Jam praktik di luar jadwal kerja tidak dihitung otomatis | Catat kehadiran dokter di luar jadwal kerjanya; hasilnya muncul sebagai pengecualian berstatus menunggu, bukan sebagai lembur yang sudah terhitung |
| `HRD-AC-10` | Delapan route lama tidak lagi dilayani setelah `HRD-DEC-014` dijalankan | Permintaan ke `workcalendars`, `shiftgroups`, `actiontypes`, dan lima route lain mengembalikan `404`, sementara bentuk kebab-case-nya berhasil |

### 14.12 Langkah berikutnya

Closure pass ini menutup delapan dari sepuluh pertanyaan capability map, dan seluruh keputusan
yang memblokir desain **untuk sebagian besar modul** sudah ada. Langkah berikutnya adalah
**`/design-business-module`**, dengan tiga pengecualian yang harus dinyatakan di dalam blueprint
dan tidak boleh dirancang final:

1. **Bentuk serah terima payroll ke Finance** menunggu `HRD-Q-10` dan `HRD-Q-11`. Batasnya sudah
   jelas lewat `HRD-DEC-009`, bentuk datanya belum.
2. **Slice kredensial** boleh dirancang di atas posisi sementara `HRD-DEC-005`, tetapi tidak
   boleh dinyatakan siap rilis sebelum Komite Medik mengesahkan.
3. **Slice kesehatan kerja** boleh dirancang di atas posisi sementara `HRD-DEC-010`, dengan
   pembatasan yang sama dari K3RS.

Dua hal yang berjalan di jalur terpisah dan tidak menunggu desain:

- **`HRD-TQ-03`** perbaikan keamanan tiga controller. Kecil, mendesak, dan hanya memerlukan
  wewenang tulis backend beserta penetapan branch.
- **`HRD-Q-05`** pemeriksaan isi database untuk 67 entity. Hasilnya menentukan apakah
  `HRD-DEC-004` berjalan sebagai perancangan bebas atau pekerjaan migration.

---

## 15. Amendment Pass — 27 Agustus 2026 — HISTORICAL SNAPSHOT

> **HISTORICAL SNAPSHOT.** Isi bagian ini adalah keadaan pada saat pass tersebut dijalankan,
> bukan wewenang terbaru. Keputusan yang sudah digantikan ditandai `superseded` beserta
> penggantinya. Wewenang terbaru selalu ada pada bagian bernomor tertinggi.

Pass ini mencatat dua koreksi pengguna atas keputusan Closure Pass, satu penegasan bentuk kotak
masuk, satu penarikan temuan audit yang keliru, dan daftar bagian yang sengaja tidak difinalkan.
Keputusan lama **tidak dihapus**; yang digantikan ditandai `superseded`.

### 15.1 Penarikan `HRD-TF-001` — temuan keamanan yang keliru

**`HRD-TF-001` pada capability map dinyatakan tidak berlaku.**

Capability map revision `1.0` menyatakan `MandatoryTrainingRuleController`,
`TrainingCatalogController`, dan `TrainingCategoryController` tidak memiliki `[Authorize]`,
sehingga 27 endpoint berpotensi terbuka tanpa autentikasi.

**Itu keliru.** Ketiganya memiliki `[Authorize]`, ditulis menyatu dengan `[ApiController]`:

| Controller | Bentuk penulisan | Baris |
|---|---|---|
| `MandatoryTrainingRuleController` | `[ApiController,Authorize]` | 20 |
| `TrainingCatalogController` | `[ApiController,Authorize]` | 19 |
| `TrainingCategoryController` | `[ApiController, Authorize]` | 17 |

Penyebabnya adalah pola pencarian yang dipakai saat audit, yang mensyaratkan kurung siku persis
di depan kata `Authorize`. Bentuk penulisan menyatu tidak tertangkap.

Pemeriksaan ulang dengan pencarian kata polos memberi hasil yang benar:

- **150 dari 150** controller HR memiliki `[Authorize]`;
- **tidak ada** `[AllowAnonymous]` di seluruh `Areas/Corporate/HumanResource/**` dan
  `Areas/SelfServices/HumanResource/**`;
- keempat controller yang salah tempat pada `HRD-TF-004` juga memiliki `[Authorize]`.

Ketiga controller itu bahkan sudah memakai `[AccessPermission]` per action, misalnya
`AccessPermission("TrainingCatalog","Read")` dan `AccessPermission("TrainingCatalog","Create")`,
sehingga otorisasinya lebih rinci daripada sekadar mensyaratkan login.

Akibat penarikan ini:

| Yang terpengaruh | Perubahan |
|---|---|
| `HRD-TF-001` | **Ditarik.** Bukan temuan |
| `HRD-TQ-03` | **Gugur.** Tidak ada perbaikan keamanan yang perlu dijalankan |
| `HRD-CAP-26` hak akses dan jejak audit | Status berubah dari `REPAIR` menjadi `READY TO REUSE` |
| Instruksi pengguna tentang security remediation paralel | Tidak ada yang perlu dikerjakan |

### 15.2 Koreksi `HRD-DEC-014` — alias, bukan breaking change

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-014` | Decision | ~~Delapan route diseragamkan sekarang, bersamaan dengan konstanta frontend~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-016` | `HRD-TF-006` |
| `HRD-DEC-016` | Decision | **Kebab-case ditetapkan sebagai route canonical untuk delapan route master data, tanpa breaking change.** Route lama tetap hidup sebagai *compatibility alias* dan **wajib memakai controller, service, dan business logic yang sama** — bukan salinan. Frontend dipindahkan bertahap ke route canonical. Alias lama hanya boleh dihapus setelah audit consumer selesai dan masa deprecation berakhir | Pengguna | `approved` | Pengguna, 2026-08-27 | Koreksi pengguna 2026-08-27 |

Yang berubah dari keputusan sebelumnya:

| Aspek | `HRD-DEC-014` | `HRD-DEC-016` |
|---|---|---|
| Route lama | Dimatikan | Tetap hidup sebagai alias |
| Perpindahan frontend | Serentak | Bertahap |
| Risiko konsumen luar | Rusak tanpa peringatan | Tidak ada yang rusak |
| Syarat penghapusan alias | — | Audit consumer selesai dan masa deprecation berakhir |

Aturan yang mengikat implementasinya: **satu action, satu implementasi**. Alias hanya menambah
route template pada action yang sama. Dilarang menggandakan controller, service, validasi, atau
aturan bisnis hanya untuk melayani nama lama. Bila dua nama menghasilkan dua implementasi,
keputusan ini dilanggar.

`HRD-Q-15` tetap **terbuka**, dan perannya berubah: bukan lagi gerbang sebelum penggantian
route, melainkan gerbang sebelum **penghapusan alias**.

`HRD-AC-10` diganti. Kriteria yang benar:

| ID | Kriteria | Cara menguji |
|---|---|---|
| `HRD-AC-10` | Nama canonical dan alias mengembalikan hasil yang sama dari implementasi yang sama | Panggil `work-calendars` dan `workcalendars` dengan parameter identik; response harus identik, dan keduanya menuju action yang sama |
| `HRD-AC-11` | Tidak ada implementasi ganda untuk alias | Setiap alias hanya berupa tambahan route template; tidak ada controller, service, atau validasi baru yang dibuat untuk melayani nama lama |

### 15.3 Penegasan `HRD-DEC-008` — target, bukan perintah rename massal

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-008` | Decision | ~~Seluruh entity HR dinormalkan ke prefix `Hrd`~~ | Pengguna | `superseded` | Digantikan `HRD-DEC-017` | `HRD-TF-002`, `HRD-TF-003` |
| `HRD-DEC-017` | Decision | **`Hrd` adalah target naming convention HR, bukan perintah rename seluruh entity sekaligus.** Rinciannya di bawah | Pengguna | `approved` | Pengguna, 2026-08-27 | Koreksi pengguna 2026-08-27 |

Isi `HRD-DEC-017` selengkapnya:

1. **Entity baru wajib `Hrd`.** Termasuk seluruh entity yang lahir dari penurunan ulang enam
   domain pada `HRD-DEC-004`.
2. **Entity `Wfp` dan `Trx` existing yang terbukti milik HR diperlakukan sebagai legacy**, dan
   dimigrasikan bertahap per domain sebagai kampanye tersendiri.
3. **Rename wajib mempertahankan data.** `QBE-DB-002` melarang `DROP` lalu `CREATE` bila rename
   yang mempertahankan data masih aman.
4. **Dilarang membuat satu migration besar untuk seluruh HR.** Satu kampanye satu domain,
   mengikuti pola tiga migration kehadiran yang sudah terbukti.
5. **Registry diperbarui lebih dulu** untuk mengenali prefix legacy milik HR selama masa
   transisi, sebelum kampanye pertama berjalan.
6. **Kepemilikan tidak boleh disimpulkan dari prefix.** Tidak semua `Trx*` milik HR.

Butir 6 terbukti dari hitungan pada snapshot:

| Area | Jumlah model `Trx*` |
|---|---:|
| `Areas/Corporate/**`, seluruhnya di bawah `HumanResource` | 178 |
| `Areas/HealthServices/**` | 40 |

Empat puluh entity `Trx*` adalah milik modul Health Services, bukan HR. Karena itu kepemilikan
ditetapkan dari **lokasi dan bukti**, bukan dari prefix. Klaim HR terbatas pada 178 entity di
bawah `Areas/Corporate/HumanResource/**`, dan itu pun masih diverifikasi per entity saat
kampanye domain masing-masing disiapkan.

### 15.4 Penegasan `HRD-DEC-011` — satu UX, banyak aturan

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at |
|---|---|---|---|---|---|
| `HRD-DEC-018` | Decision | **Kotak masuk persetujuan terpadu hanya menyatukan pengalaman pengguna.** Workflow, policy, permission, validasi, SLA, dan eskalasi tetap dimiliki dan dijalankan **per jenis transaksi**. Kotak masuk tidak boleh menyeragamkan aturan bisnis | Pengguna | `approved` | Pengguna, 2026-08-27 |

Contoh supaya tidak salah bangun:

> Seorang kepala unit membuka satu kotak masuk dan melihat dua baris: permohonan cuti dan
> permohonan lembur. Keduanya tampil dengan bentuk ringkasan yang seragam. Namun permohonan
> cuti diperiksa dengan aturan saldo cuti dan matriks persetujuan cuti, sementara permohonan
> lembur diperiksa dengan aturan kelayakan lembur dan matriks persetujuan lembur. Batas waktu
> tanggapan dan jalur eskalasi keduanya juga berbeda, dan perbedaan itu **tetap berlaku**.

Yang boleh diseragamkan kotak masuk hanyalah: bentuk ringkasan baris, cara memfilter dan
mengurutkan, penanda status, dan cara berpindah ke halaman detail. Selebihnya milik domain
masing-masing.

### 15.5 Bagian yang sengaja tidak difinalkan pada blueprint

Empat bagian berikut boleh dirancang sampai batas yang jelas, tetapi **tidak boleh dinyatakan
final** dan tidak boleh dipakai sebagai dasar rilis:

| Bagian | Menunggu | Batas yang berlaku |
|---|---|---|
| Serah terima payroll dan penolakan batch oleh Finance | `HRD-Q-10`, `HRD-Q-11` | Batas tanggung jawab `HRD-DEC-009` sudah final; bentuk data dan perilaku penolakan belum |
| Kesiapan rilis slice kredensial | `HRD-Q-08`, Komite Medik | Desain boleh berdiri di atas posisi sementara `HRD-DEC-005` |
| Rincian kesehatan kerja | K3RS | Desain boleh berdiri di atas posisi sementara `HRD-DEC-010` |
| Keputusan skema yang merusak data | `HRD-Q-05`, audit database | Penurunan ulang enam domain tidak boleh menghasilkan migration destruktif sebelum isi tabel diketahui |

### 15.6 Keputusan yang tetap berlaku tanpa koreksi

`HRD-DEC-009`, `HRD-DEC-010`, `HRD-DEC-011`, `HRD-DEC-012`, `HRD-DEC-013`, dan `HRD-DEC-015`
tetap berlaku apa adanya. `HRD-DEC-010` tetap `draft` menunggu K3RS.

---

## 16. Amendment Pass 1.1 — Kebijakan Penamaan, 27 Agustus 2026

Pass ini mencatat koreksi material dari technical owner atas `HRD-DEC-017`, ditambah beberapa
perbaikan konsistensi angka. Keputusan lama **tidak dihapus**.

### 16.1 `HRD-DEC-019` — kebijakan penamaan canonical modul HR

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `HRD-DEC-017` | Decision | ~~`Hrd` adalah target naming convention HR; seluruh entity `Wfp` dan `Trx` milik HR dimigrasikan bertahap per domain~~ | Pengguna | `superseded` | **Digantikan `HRD-DEC-019`** | `HRD-TF-002`, `HRD-TF-003` |
| `HRD-DEC-019` | Decision | **Kebijakan penamaan canonical modul HR** — empat keluarga prefix dengan perlakuan berbeda. Rinciannya di bawah | Technical owner | `approved` | Technical owner, 2026-08-27 | Koreksi technical owner 2026-08-27 |

Yang berubah secara material dari `HRD-DEC-017`:

| Aspek | `HRD-DEC-017` | `HRD-DEC-019` |
|---|---|---|
| `Wfp` | Legacy yang akan dimigrasikan ke `Hrd` | **Prefix yang sah dan tetap dipakai.** Bukan legacy |
| `Mst` | Tidak dibahas tegas | **Tetap prefix master/reference.** Tidak diubah hanya karena berada di domain HR |
| `Trx` | Dimigrasikan bertahap per domain sebagai kampanye | **Ratchet saat disentuh saja.** Tidak ada kampanye yang mengejar seluruh `Trx*` |
| Bentuk pekerjaan | Kampanye per domain yang dijadwalkan | **Aturan lintas-slice** yang berlaku sepanjang implementasi |
| Target akhir | Seluruh entity operasional HR menjadi `Hrd*` | **Tidak ada target pembersihan menyeluruh** dan tidak ada tenggat |

### 16.2 Matriks prefix yang berlaku

| Prefix | Arti | Entity baru boleh memakainya? | Kebijakan untuk entity yang sudah ada |
|---|---|---|---|
| `Mst` | Data master atau referensi | **Ya**, bila entity-nya memang master/reference | Tidak diubah. Berada di domain HR bukan alasan untuk mengubahnya menjadi `Hrd` |
| `Wfp` | Keluarga entity workforce dan profil HR | **Ya**, bila entity-nya memang bagian keluarga itu | Tidak diubah. `Wfp` sah dan tetap dipakai. **Bukan** legacy yang akan dihapus |
| `Hrd` | Entity operasional atau transaksional HR — canonical dan default | **Ya.** Ini pilihan bawaan untuk entity HR baru yang tidak termasuk keluarga `Mst` maupun `Wfp` | Tetap `Hrd` |
| `Trx` | Prefix generik warisan | **Tidak.** Entity transaksional HR baru dilarang memakainya | Dibiarkan berjalan. Berubah menjadi `Hrd*` **hanya** saat entity itu benar-benar disentuh |

Penjelasan singkat supaya tidak salah pilih saat membuat entity baru:

> Sebuah tabel berisi daftar jenis cuti yang dipakai sebagai pilihan di formulir adalah data
> master, jadi namanya `Mst...`.
>
> Sebuah tabel berisi riwayat pendidikan seorang pegawai adalah bagian profil workforce, jadi
> namanya `Wfp...`.
>
> Sebuah tabel berisi pengajuan lembur yang punya status, pemohon, dan penyetuju adalah entity
> operasional, jadi namanya `Hrd...`.
>
> Tidak ada satu pun dari ketiganya yang boleh memakai `Trx...` bila dibuat sekarang.

### 16.3 Pendaftaran prefix pada registry

Yang perlu dicapai pada `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`:

| Prefix | Keadaan sekarang | Target |
|---|---|---|
| `Hrd` | Sudah ada. Baris 9 mencatat `Corporate / SelfServices \| Human Resource \| BUSINESS DOMAIN \| Hrd \| ACTIVE / LEGACY` | Tetap, dengan pemahaman bahwa `Hrd` adalah prefix operasional canonical dan default modul HR |
| `Wfp` | **Belum ada barisnya sama sekali** | Didaftarkan sebagai prefix yang sah untuk keluarga workforce/profil HR |
| `Mst` | Sudah ada sebagai kategori `MASTER / REFERENCE` | Tetap mengikuti kepemilikan master yang berlaku. Tidak ada perubahan |
| `Trx` | Tidak dimiliki HR | **Registry tidak boleh menyatakan seluruh `Trx` milik HR** |

Aturan penting saat mendaftarkan `Wfp`: **pakai format dan kosakata yang memang sudah ada di
registry.** Registry saat ini memakai kolom `Area`, `Module/owner`, `Category`, `Prefix`, dan
`Lifecycle`, dengan nilai lifecycle `PLANNED`, `ACTIVE`, `LEGACY`, dan `DEPRECATED`. Jangan
mengarang kolom, kategori, maupun nilai lifecycle baru. Bila registry sudah menyediakan mekanisme
baris terpisah atau alias, pakai mekanisme itu.

**`Wfp` tidak boleh diberi label legacy yang akan dihapus**, kecuali ada keputusan manusia
terpisah di kemudian hari.

### 16.4 Kepemilikan `Trx` tidak boleh disimpulkan dari prefixnya

Bukti pada snapshot `ecdc135`:

| Lokasi | Jumlah model `Trx*` |
|---|---:|
| `Areas/Corporate/HumanResource/**` | 178 |
| `Areas/HealthServices/**` | 40 |

Empat puluh entity `Trx*` adalah milik modul Health Services. Aturan ratchet pada `HRD-DEC-019`
**hanya** berlaku untuk entity yang kepemilikannya terbukti berada pada Human Resource, dan
pembuktiannya memakai domain, lokasi berkas, dan bukti — bukan nama prefixnya.

### 16.5 Definisi material touch

Aturan ratchet `Trx*` menjadi `Hrd*` hanya berlaku ketika entity itu **materially touched**.
Definisi ini sengaja dibuat tegas supaya proses bisnis yang sedang berjalan tidak terganggu.

**Termasuk material touch** — sebuah task mengubah salah satu dari:

| Yang berubah | Contoh |
|---|---|
| Entity atau class persistence | Menambah properti pada `TrxJobRequisition` |
| Konfigurasi Entity Framework | Mengubah `TrxWorkflowInstanceConfiguration` |
| Tabel atau kolom fisik | Menambah kolom baru pada tabel |
| Relasi atau foreign key | Menambah relasi ke entity lain |
| Index atau constraint | Menambah unique constraint |
| Lifecycle persistence | Mengubah perilaku soft-delete atau audit |
| Migration yang memang mengenai entity itu | Migration yang menyentuh tabelnya |

**Bukan material touch** — hal berikut **tidak** memicu rename:

| Yang dikerjakan | Alasan |
|---|---|
| Pekerjaan frontend saja | Tidak menyentuh persistence sama sekali |
| Membaca entity dari controller atau service | Membaca bukan mengubah |
| Dokumentasi | Tidak menyentuh source |
| Perubahan tampilan | Tidak menyentuh persistence |
| Perbaikan bug pada controller atau service yang tidak mengubah kontrak persistence | Bentuk datanya tidak berubah |
| Refactor yang tidak mengubah entity maupun schema | Bentuk datanya tidak berubah |

Contoh supaya batasnya jelas:

> Sebuah task memperbaiki pesan error pada `LeaveRequestController`. Task itu membaca
> `WfpLeaveRequest`, tidak mengubah kolom apa pun, dan tidak membuat migration. **Tidak ada
> rename.** Task selesai apa adanya.
>
> Sebuah task menambahkan kolom alasan pembatalan pada `TrxWorkflowInstance`. Ini menyentuh
> entity dan tabel fisik, sehingga **ratchet berlaku**: entity itu sekaligus dinormalkan menjadi
> `HrdWorkflowInstance` dalam task yang sama.

Semangatnya adalah **ratchet saat disentuh**, bukan pembersihan menyeluruh repository.

### 16.6 Aturan pelaksanaan ratchet

Ketika ratchet memang berlaku, langkah berikut mengikat:

1. **Rename wajib mempertahankan data.** `QBE-DB-002` melarang `DROP` lalu `CREATE` selama
   rename yang mempertahankan data masih aman.
2. **Nama class di source dan nama tabel fisik dinormalkan bersamaan**, sesuai `QBE-NAM-003`.
   Tidak boleh salah satu saja.
3. **Audit lebih dulu** foreign key, index, constraint, dependency, dan riwayat migration yang
   menyentuh entity itu, sesuai `QBE-DB-001`.
4. **Ikuti cakupan task atau domain yang sedang dikerjakan.** Jangan melebar ke entity lain yang
   kebetulan bertetangga.
5. **Proses bisnis yang sedang berjalan tidak boleh terputus** hanya demi konsistensi penamaan.

### 16.7 Yang dilarang oleh `HRD-DEC-019`

1. Rename massal seluruh entity HR.
2. Kampanye migration yang tujuannya semata-mata mengejar seluruh `Trx*` sekaligus.
3. Menetapkan tenggat untuk membersihkan seluruh `Trx*`.
4. Mengubah `Wfp*` menjadi `Hrd*` hanya karena namanya berbeda.
5. Mengubah `Mst*` menjadi `Hrd*` hanya karena entity-nya berada di domain HR.
6. Menyimpulkan kepemilikan entity dari prefix `Trx`.
7. Membuat entity transaksional HR baru dengan prefix `Trx`.

### 16.8 Perbaikan konsistensi angka

**Jumlah slice pada roadmap.** Angka pada ringkasan roadmap salah hitung; daftar nama slicenya
sudah benar sejak awal.

| Status | Sebelum | Sesudah |
|---|---:|---:|
| `READY` | 15 | **18** |
| `PARTIAL` | 1 | 1 |
| `BLOCKED` | 6 | 6 |
| `DEFERRED` | 1 | 1 |
| **Total** | 23 | **26** |

Delapan belas slice `READY`: `S0-A`, `S0-B`, `S-A1` sampai `S-A7`, `S-B1` sampai `S-B4`,
`S-C2` sampai `S-C5`, dan `S-E`.

Angka 15 pada `MODULE-STATUS.md` bagian 2 **tidak diubah**, karena angka itu menghitung
**kelompok kemampuan**, bukan slice implementasi. Keduanya memang berbeda dan tidak perlu sama.

**Angka 68 dan 67.** Definisi yang dipakai konsisten mulai sekarang:

| Pernyataan | Angka |
|---|---:|
| Model yang berada di dalam enam domain tanpa controller | **68** |
| Di antaranya yang sudah punya API lewat domain lain — `MstWorkforceRequirement` | **1** |
| Entity yang benar-benar belum punya API dan menjadi kandidat penurunan ulang | **67** |

Kalimat "68 model tanpa API" adalah keliru dan diganti. Yang benar: 68 model berada di dalam
enam domain tanpa controller, dan 67 di antaranya benar-benar belum punya API.

### 16.9 Artefak yang diperbarui pada pass ini

| Berkas | Yang berubah |
|---|---|
| `00-interview-decisions.md` | Bagian 16 ini; `HRD-DEC-017` ditandai `superseded` |
| `blueprint-manifest.md` | Revision naik ke `2`; tabel keputusan mengikat; daftar larangan |
| `MODULE-STATUS.md` | Baris `S-E`; wording blocker `HRD-BLK-004` |
| `00-business-overview.md` | Angka 68 diganti 67 beserta definisinya |
| `01-prerequisite-readiness.md` | `HRD-DEP-001` dan `HRD-PRE-001` ditulis ulang |
| `roadmap/00-slice-roadmap.md` | `S0-A` dan `S-E` ditulis ulang; hitungan slice; wording 68/67 |
| `02-existing-capability-map.md` | Angka ringkasan diperbaiki; tetap hanya penunjuk |

`01-existing-capability-map.md` **tidak diubah**. Berkas itu mencatat bukti source apa adanya
pada `ecdc135`, bukan kebijakan penamaan target. Fakta bahwa 40 entity memakai `Wfp` dan 178
memakai `Trx` tetap benar sebagai pengamatan; yang berubah hanyalah apa yang hendak dilakukan
terhadap fakta itu.

Konsekuensi lain: `HRD-TF-002` pada capability map menyebut `Wfp` sebagai prefix yang tidak
terdaftar dan memberinya status `CONFLICT`. Pengamatan itu **tetap benar** — `Wfp` memang belum
ada barisnya di registry hari ini. Yang berubah adalah penyelesaiannya: dulu diselesaikan dengan
migrasi ke `Hrd`, sekarang diselesaikan dengan **mendaftarkan `Wfp` sebagai prefix yang sah**.

---

## 17. Baseline Impact Gate — 27 Agustus 2026

Pass ini tidak mengubah satu pun keputusan bisnis. Isinya perpindahan baseline dan dua
pertanyaan baru yang lahir darinya.

### 17.1 Perpindahan baseline backend

Baseline backend canonical berpindah dari branch `AndryZain` ke
**`origin/QuilvianIntegrationBackend`**. Branch `master` dan `AgentCodexBackend` **tidak** dipakai
sebagai baseline.

| Field | Isi |
| --- | --- |
| SHA lama | `ecdc135` — branch `AndryZain` |
| SHA baru | `16b8b71` — `origin/QuilvianIntegrationBackend` |
| Hubungan | Divergen. Merge-base `7a0f60d` |
| Hasil impact scan | **`NO_IMPACT`** pada seluruh tujuh jalur yang di-scan |
| Keadaan capability map | **`CURRENT`** — tidak ada audit ulang, tidak ada capability yang `STALE` |
| Frontend | Tidak ada drift. `origin/AgentCodexFrontend` tetap `2a1cea784` |

Rincian lengkap beserta tabel per jalur ada di [`MODULE-STATUS.md`](./MODULE-STATUS.md)
bagian 6.1.

Seluruh 746 berkas source HR, 354 konfigurasi EF, 214 migration, `ApplicationDbContext.cs`, dan
registry **identik byte per byte** di kedua sisi. Sembilan commit yang hanya ada di Integration
seluruhnya pekerjaan Rawat Inap dan tidak menyentuh HR.

### 17.2 Dua pertanyaan baru

| Decision ID | Type | Pertanyaan | Owner | Status | Memblokir |
| --- | --- | --- | --- | --- | --- |
| `HRD-Q-16` | Open Question | Berkas `docs/Modul-RS/PRD_to_MVP_HRD_Quilvian_Target_100.md` hanya ada di branch `AndryZain` dan **tidak ada** di baseline canonical. Apakah berkas itu ikut dibawa ke Integration, atau rujukannya pada `HRD-DEC-002` diubah menjadi rujukan historis? | Pemilik teknis | `draft` | Tidak memblokir desain. Memblokir kerapian rujukan saat blueprint masuk Integration |
| `HRD-Q-17` | Open Question | Branch kerja mana yang dipakai untuk task implementasi HR berikutnya? Karena `AndryZain` dan Integration divergen, pemindahan pekerjaan HR bukan fast-forward | Pemegang modul HR | `draft` | `IMPLEMENTATION`. Tidak memblokir desain maupun flow |

`HRD-Q-17` perlu diperhatikan sebelum task implementasi pertama dimulai. `AGENTS.md` backend
menyatakan bila penetapan branch yang otoritatif tidak tersedia, pekerjaan berhenti dan
penetapannya diminta. Penetapan itu belum ada untuk modul HR.

### 17.3 Koreksi konsistensi pada pass ini

| Yang dikoreksi | Sebelum | Sesudah |
| --- | --- | --- |
| Header revision decision log | `2`, padahal isinya sudah memuat `HRD-DEC-019` | `3`, dengan keterangan bahwa revision `3` memuat amendment penamaan |
| Jumlah flow pada `MODULE-STATUS.md` | "dua belas business flow" | **15 berkas**, satu module context dan empat belas business process, beserta daftarnya |
| Kelas QBE pada `S-C4` | Menyatakan model `Wfp*` dan `Trx*` sama-sama `TOUCHED LEGACY` | Ditentukan **per entity**: `Wfp*` tetap `Wfp*` dan **bukan** `TOUCHED LEGACY`; hanya `Trx*` milik HR yang tunduk ratchet |
| Baseline SHA pada manifest dan status | Satu nilai `ecdc135` | Dua nilai terpisah: diaudit pada `ecdc135`, diverifikasi berlaku pada `16b8b71` |

Audit wording `Wfp` dijalankan pada seluruh roadmap. Hanya satu tempat yang keliru, yaitu kelas
QBE pada `S-C4`. Sebelas rujukan `Wfp` lainnya sudah benar dan tidak diubah.

### 17.4 Yang tetap berlaku tanpa perubahan

- `01-existing-capability-map.md` **tidak disentuh**. Berkas itu mencatat bukti source apa adanya
  dan tidak boleh diubah agar cocok dengan kebijakan penamaan yang baru.
- `HRD-TF-001` tetap **ditarik**, dan `HRD-TQ-03` tetap **gugur**, sesuai capability map revisi
  `1.1`. Tidak ada security remediation yang lahir kembali dari bagian historis.
- Kebijakan target tetap bersumber pada `HRD-DEC-016`, `HRD-DEC-018`, dan `HRD-DEC-019`.
- Seluruh blocking decision tidak berubah: kredensial dan kesehatan kerja menunggu upstream,
  serah terima payroll menunggu `HRD-Q-10` dan `HRD-Q-11`, keputusan skema destruktif menunggu
  `HRD-Q-05`.

---

## 18. Housekeeping Decisions — 27 Agustus 2026

Dua pertanyaan yang lahir dari Baseline Impact Gate ditutup pada pass ini. Keduanya keputusan
teknis, bukan kebijakan bisnis.

### 18.1 `HRD-DEC-020` — Provenance masukan produk

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-020` | Decision | **PRD HRD lama disimpan sebagai snapshot di dalam folder blueprint**, lengkap dengan sidik jari dan asal-usulnya. Statusnya tetap **masukan produk historis**, bukan PRD blueprint dan bukan sumber kebenaran. Membawanya ke repository canonical **tidak** mengubah kewenangannya | Technical owner | `approved` | Technical owner, 2026-08-27 | `HRD-Q-16`, `HRD-IMP-001` |

Yang dikerjakan:

| Hal | Isi |
| --- | --- |
| Snapshot | `evidence/01-product-input-prd-hrd.snapshot.md`, 1.650 baris, identik dengan aslinya |
| SHA-256 | `3364e50060b95cd7c9a540d9dc943e59e178a485b167a6d585c80f4629e79169` |
| Commit asal | `ecdc135` — branch `AndryZain` |
| Catatan provenance | `evidence/00-product-input-provenance.md` |

Susunan kewenangan yang ditegaskan ulang oleh keputusan ini:

| Artefak | Kewenangannya |
| --- | --- |
| `00-interview-decisions.md` | Keputusan manusia |
| `01-existing-capability-map.md` | Bukti source apa adanya |
| Arsitektur dan kontrak blueprint | Desain target |
| `04-prd-to-mvp.md` | **PRD resmi**, ditulis paling akhir |
| Snapshot masukan produk | Historis. Tidak mengikat |

| `HRD-Q-16` | Open Question | ~~PRD tidak ada di baseline canonical, rujukan berpotensi putus~~ | Technical owner | `resolved` | Ditutup `HRD-DEC-020` 2026-08-27. Blueprint kini mandiri; rujukan tidak lagi putus | `HRD-IMP-001` |

### 18.2 `HRD-DEC-021` — Baseline implementasi canonical

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-021` | Decision | **Baseline implementasi canonical backend adalah `origin/QuilvianIntegrationBackend`.** Setiap pekerjaan implementasi HR wajib membuat personal atau feature branch dari HEAD terbaru branch itu | Technical owner | `approved` | Technical owner, 2026-08-27 | `HRD-Q-17` |

Isi selengkapnya:

**Yang menjadi baseline**

`origin/QuilvianIntegrationBackend`, HEAD terbaru pada saat pekerjaan dimulai.

**Yang tidak boleh menjadi kewenangan implementasi**

`AndryZain`, `AgentCodexBackend`, `master`, branch historis mana pun, dan branch lain di luar
yang disebut di atas.

**Jalur implementasi yang wajib diikuti**

```text
personal / feature branch dari HEAD QuilvianIntegrationBackend
  -> Pull Request ke QuilvianIntegrationBackend
  -> pemeriksaan QBE yang diwajibkan
  -> gerbang review, build, test, dan migration
  -> setelah lolos, promosi ke QuilvianDevDeploy
```

**Yang tidak diberikan oleh keputusan ini**

Blueprint tetap **tidak** memberi wewenang tulis secara otomatis. Wewenang implementasi tetap
diberikan terpisah per task, sesuai `AGENTS.md` backend. Keputusan ini hanya menetapkan **dari
mana** branch kerja dibuat dan **ke mana** hasilnya dikembalikan, bukan izin untuk mulai
mengerjakannya.

| `HRD-Q-17` | Open Question | ~~Branch kerja untuk task implementasi HR belum ditetapkan~~ | Pemegang modul HR | `resolved` | Ditutup `HRD-DEC-021` 2026-08-27 | Impact scan bagian 17.1 |

### 18.3 Catatan penting tentang divergensi

`AndryZain` dan `QuilvianIntegrationBackend` divergen dengan merge-base `7a0f60d`. Namun impact
scan sudah membuktikan seluruh source HR **identik** di kedua sisi, dan satu-satunya berkas yang
hanya ada di `AndryZain` adalah PRD yang kini sudah disnapshot lewat `HRD-DEC-020`.

Artinya tidak ada source HR yang perlu dipindahkan. Feature branch berikutnya cukup dibuat dari
HEAD `QuilvianIntegrationBackend` seperti biasa, tanpa merge, cherry-pick, maupun rebase dari
`AndryZain`.

---

## 19. Pertanyaan Baru dari PHASE 2A — 27 Agustus 2026

Lima flow inti administratif ditulis pada `flows/`. Prosesnya memunculkan enam belas pertanyaan
yang tidak dapat dijawab source code. Seluruhnya ditandai `[OPEN]` di dalam flow masing-masing
dan **tidak** diisi dengan praktik umum maupun dugaan.

### 19.1 Daftar pertanyaan

| ID | Pertanyaan | Asal flow | Owner | Memblokir |
| --- | --- | --- | --- | --- |
| `HRD-Q-18` | Apa yang terjadi bila penetapan gaji berlaku surut ke periode payroll yang sudah tertutup? Ini berpotensi mengubah gaji yang sudah dibayarkan | 01 | Pemilik produk + Finance | Desain final penetapan gaji berlaku surut |
| `HRD-Q-19` | Apakah penetapan gaji dan penempatan memerlukan persetujuan? Source **tidak** menunjukkan jalur persetujuan untuk keduanya, padahal keduanya sensitif | 01 | Pemilik produk | Desain final jalur persetujuan administrasi |
| `HRD-Q-20` | Siapa yang boleh membaca penetapan gaji pegawai lain, dan sampai tingkat apa? | 01 | Pemilik produk + keamanan | Desain final hak akses halaman lintas-pegawai |
| `HRD-Q-21` | Apakah `EmployeeProfileChange` memakai kosakata status yang sama dengan pengajuan HR lain? | 01 | Backend owner | Tabel state transition final flow 01 |
| `HRD-Q-22` | Jenis pengecualian apa yang dipakai untuk aktivitas dokter di luar jadwal kerja? `ScheduleMismatch` sudah ada, tetapi belum tentu untuk kasus ini | 02 | Pemilik produk + backend owner | Desain final `HRD-DEC-013` |
| `HRD-Q-23` | Siapa yang berwenang membuka kembali periode kehadiran yang sudah ditutup? | 02 | Pemilik produk | Desain final penutupan periode |
| `HRD-Q-24` | Apakah koreksi kehadiran berstatus `Applied` benar-benar tidak dapat dibatalkan, dan hanya dapat diperbaiki lewat permohonan baru? | 02 | Backend owner | Tabel state transition final flow 02 |
| `HRD-Q-25` | Berapa lama rekaman mentah kehadiran disimpan? | 02 | Pemilik produk | Kebijakan retensi |
| `HRD-Q-26` | Berapa lama pengajuan cuti menunggu sebelum menjadi `Expired`, dan apa akibatnya bagi pegawai? | 03 | Pemilik produk | Desain final batas waktu persetujuan |
| `HRD-Q-27` | Apakah penyesuaian saldo cuti oleh HR memerlukan persetujuan? Source tidak menunjukkan jalurnya, padahal ini mengubah hak pegawai | 03 | Pemilik produk | Desain final penyesuaian saldo |
| `HRD-Q-28` | Apakah cuti berstatus `Completed` benar-benar tidak dapat dibatalkan, dan koreksinya hanya lewat penyesuaian saldo? | 03 | Backend owner | Tabel state transition final flow 03 |
| `HRD-Q-29` | Saat pemanggilan kembali dari cuti, apakah sisa hari dikembalikan penuh ke saldo? | 03 | Pemilik produk | Desain final pemanggilan kembali |
| `HRD-Q-30` | Dalam keadaan apa verifikasi realisasi lembur boleh dilewati? Nilai `Skipped` ada, aturannya belum | 04 | Pemilik produk | Desain final verifikasi lembur |
| `HRD-Q-31` | Berapa lama cuti pengganti berlaku sebelum kedaluwarsa, dan apakah dapat diperpanjang? | 04 | Pemilik produk | Desain final cuti pengganti |
| `HRD-Q-32` | Siapa yang berwenang membuka kembali periode lembur yang sudah ditutup? | 04 | Pemilik produk | Desain final penutupan periode lembur |
| `HRD-Q-33` | Bagaimana peran `Supervisor`, `Manager`, `HrAdmin`, dan `Payroll` pada alur lembur dipetakan ke role aplikasi yang sebenarnya? | 04 | Pemilik produk + keamanan | Matriks kewenangan |

### 19.2 Pengelompokan

| Kelompok | Pertanyaan | Sifatnya |
| --- | --- | --- |
| Kewenangan membuka kembali periode | `HRD-Q-23`, `HRD-Q-32` | Sama bentuknya untuk kehadiran dan lembur. Dapat dijawab sekaligus |
| Persetujuan yang tidak terbukti ada | `HRD-Q-19`, `HRD-Q-27` | Source tidak menunjukkan jalur persetujuan untuk transaksi sensitif. Perlu dikonfirmasi apakah memang tidak ada, atau memang belum dibuat |
| Keadaan akhir yang tidak dapat dibatalkan | `HRD-Q-24`, `HRD-Q-28` | Disimpulkan dari ketiadaan endpoint. Perlu konfirmasi backend owner |
| Nilai kebijakan | `HRD-Q-25`, `HRD-Q-26`, `HRD-Q-29`, `HRD-Q-30`, `HRD-Q-31` | Turunan `HRD-Q-06`. Tidak memblokir alurnya, memblokir rilis produksi |
| Hak akses data sensitif | `HRD-Q-20`, `HRD-Q-33` | Menyangkut data gaji dan pemetaan peran |
| Konfirmasi kosakata source | `HRD-Q-21`, `HRD-Q-22` | Dapat dijawab dengan pembacaan source lanjutan, bukan keputusan bisnis |

Dua pertanyaan terakhir — `HRD-Q-21` dan `HRD-Q-22` — sebenarnya dapat dijawab tanpa rapat.
Keduanya butuh pembacaan source yang lebih dalam pada `EmployeeProfileChange` dan pada cara
`ScheduleMismatch` dipakai. Sisanya memerlukan manusia yang berwenang.

### 19.3 Yang sengaja tidak diisi

Selama menulis lima flow, beberapa tempat terasa "jelas" jawabannya menurut praktik umum:
berapa hari cuti tahunan, berapa menit toleransi keterlambatan, berapa lama cuti pengganti
berlaku, berapa tingkat persetujuan yang wajar. **Tidak satu pun diisi.**

Alasannya: nilai-nilai itu adalah kebijakan ketenagakerjaan rumah sakit, bukan pilihan teknis.
Menuliskannya di blueprint akan membuat orang berikutnya mengiranya sudah disetujui, padahal
tidak ada seorang pun yang pernah memutuskannya.

---

## 20. PHASE 2A.1 — Flow Evidence Hardening, 27 Agustus 2026

Pengguna menyetujui arah `PHASE 2A` tetapi meminta satu pass pengerasan sebelum `PHASE 2B`:
membedakan tegas antara **state vocabulary** (nilai enum/status terbukti ada) dan **transition
edge** (bukti bahwa satu transisi tertentu benar-benar dijaga guard/controller/service/validator).
Pass ini murni audit source **read-only** atas flow 01–04. **Tidak ada source code, database,
migration, controller, entity, maupun frontend yang diubah** — seluruh perubahan pada pass ini
adalah dokumentasi.

### 20.1 Metode

Empat sub-agent riset dijalankan paralel, masing-masing terbatas pada satu domain backend
(`AttendanceManagement`, `LeaveManagement`, `OvertimeManagement`, dan `WorkforceCore` untuk
kosakata `EmployeeProfileChange`), dengan instruksi eksplisit: kutip file dan baris, bedakan
"nilai enum ada" dari "guard yang menegakkannya ada", dan laporkan `UNVERIFIED` bila tidak
ditemukan alih-alih menebak.

### 20.2 Triase `HRD-Q-18` s.d. `HRD-Q-33`

| Kelompok | Pertanyaan | Alasan |
| --- | --- | --- |
| `SOURCE_RESOLVABLE` | `HRD-Q-21`, `HRD-Q-22` (bagian kosakata), `HRD-Q-24`, `HRD-Q-28` | Terjawab murni dari membaca source, tanpa keputusan manusia |
| `PERMISSION_MAPPING` | `HRD-Q-20`, `HRD-Q-23`, `HRD-Q-32`, `HRD-Q-33` | Mekanismenya (guard status, gerbang permission) sudah terbukti ada; yang tersisa adalah **siapa** yang seharusnya diberi permission atau bagaimana peran dipetakan ke permission nyata — bukan lagi dapat dijawab source, tapi juga bukan murni nilai kebijakan |
| `BUSINESS_DECISION` | `HRD-Q-18`, `HRD-Q-19`, `HRD-Q-25`, `HRD-Q-26`, `HRD-Q-27`, `HRD-Q-29` (nilai kebijakannya), `HRD-Q-30`, `HRD-Q-31` | Nilai kebijakan ketenagakerjaan atau keputusan proses yang tidak dapat diturunkan dari source apa pun |

Seluruh `SOURCE_RESOLVABLE` sudah diselesaikan pada pass ini. Tidak ada keputusan manusia yang
diminta untuk sesuatu yang sebenarnya dapat dibuktikan dari source.

### 20.3 Pertanyaan yang tertutup lewat audit source

| ID | Jawaban | Evidence |
| --- | --- | --- |
| `HRD-Q-21` | **Tidak.** `EmployeeProfileChange` **tidak** memakai `LeaveRequestValueConstants.Status`. Statusnya `string` polos pada `TrxEmployeeProfileChangeRequest.RequestStatus`, divalidasi array privat `EmployeeProfileChangeService.RequestStatuses = {Draft, Submitted, UnderVerification, NeedRevision, Approved, Rejected, Cancelled, Applied}` — tipe berbeda dari `LeaveManagement`, kebetulan berbagi sebagian nama nilai | `flows/01-employee-administration.md` bagian 9 |
| `HRD-Q-22` (bagian kosakata) | **Tidak.** `ScheduleMismatch` satu-satunya titik pakainya adalah `AttendanceProcessingService.BuildExceptions`, guard `!schedule.IsResolved`, kode `SCHEDULE_UNRESOLVED` — artinya "jadwal tidak dapat diselesaikan", bukan "kehadiran di luar jendela jadwal yang sudah ada". Tidak ada kode yang mendeteksi kasus dokter di luar jadwal kerja hari ini | `flows/02-attendance.md` bagian 6.1 dan 7 |
| `HRD-Q-24` | **Tidak sepenuhnya.** `TerminalRequestStatuses` menyatakan niat `Applied` final tapi tidak pernah dirujuk sebagai guard di tempat lain. Endpoint `synchronize` dapat menurunkan `Applied` kembali ke `Approved` dan memicu ulang apply. Ini celah implementasi, bukan pertanyaan kebijakan | `flows/02-attendance.md` bagian 9.4 |
| `HRD-Q-28` | **Tidak.** `POST /{leaveRequestId}/reverse` tidak punya guard status; hanya memblokir bila `ExecutionStatus == Reversed`. `Completed` dapat kembali ke `Cancelled`/`Taken` | `flows/03-leave.md` bagian 9.1 |

### 20.4 Pertanyaan baru dari temuan audit

Tiga celah ditemukan yang sebelumnya tidak diduga — dokumen lama menganggap suatu invariant
terbukti hanya karena nilai enum-nya ada, padahal guard-nya tidak pernah ditulis atau tidak
efektif. Business requirement di baliknya **tidak dihapus**; hanya diturunkan menjadi pertanyaan
implementasi baru:

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-34` | Celah `AttendanceCorrection.synchronize` dapat menurunkan `Applied` kembali ke `Approved` dan memicu ulang apply. Perlu ditutup lewat perbaikan kode, atau ada alasan bisnis yang membenarkannya? | Backend owner | Keputusan perbaikan implementasi |
| `HRD-Q-35` | `LeaveExecution./reverse` dapat membalik cuti `Completed` tanpa guard status. Ini jalur resmi yang disengaja, atau celah yang perlu ditutup? | Backend owner + pemilik produk | Keputusan perbaikan implementasi |
| `HRD-Q-36` | `RecallStatus.Acknowledged` terbukti tidak digerbangi kode — alur dapat lompat `WaitingApproval` → `Approved` tanpa melaluinya. Apakah ini seharusnya menjadi gate wajib? | Pemilik produk | Desain final pemanggilan kembali |

### 20.5 Verifikasi lima rule high-impact

| Domain | Rule | Hasil |
| --- | --- | --- |
| Attendance | Periode tidak dapat ditutup bila exception `Open` masih ada | **PROVEN.** `AttendancePeriodService.CloseAsync`/`BuildClosePreviewAsync` memblokir bila ada `HrdAttendanceException` `IsPayrollBlocking` berstatus `Open`/`UnderReview`, atau koreksi aktif |
| Attendance | Transition guard close/reopen/cancel | **PROVEN**, guard eksplisit per edge (`IsEditableStatus`, syarat `Closed` khusus untuk reopen) — bukan penulisan status membabi buta |
| Attendance | Koreksi `Applied` benar-benar terminal | **DISPROVEN.** `synchronize` dapat menurunkannya; lihat `HRD-Q-34` |
| Leave | Service yang mengubah saldo pada `OnLeaveStart` | **PROVEN** — `LeaveExecutionProcessorService.ExecuteAsync` → `ApplyDeductionStageAsync(..., OnLeaveStart)` |
| Leave | `OnCompletion` | **PROVEN** — method yang sama, dipanggil ulang dengan `BalanceStage.OnCompletion` |
| Leave | `CancellationRestore` | **PROVEN, tapi tidak selalu penuh** — prorata harian kalender bila pembatalan terjadi setelah tanggal mulai |
| Leave | Transition guard `Completed` | **DISPROVEN.** `/reverse` dapat membaliknya; lihat `HRD-Q-35` |
| Leave | `RecallStatus.Acknowledged` prasyarat sebelum `Approved` | **DISPROVEN.** Tidak pernah diperiksa oleh mesin workflow; lihat `HRD-Q-36` |
| Overtime | Guard `PostedToPayroll` | **PROVEN**, dengan catatan: memeriksa status Realisasi (`Verified` + verifikasi `Approved`), bukan status Permohonan secara langsung |
| Overtime | Mekanisme koreksi setelah posted | **DISPROVEN (lebih baik dari dugaan).** Ada `POST realizations/{id}/rollback` dan `Reconcile` dengan `AllowRepair`, setara `repair`/`rollback` kehadiran — tidak selalu perlu membuka kembali periode penuh |
| Overtime | Transition guard period reopen | **PROVEN** — hanya dari `Closed`/`Closing`, dijaga permission generik `AccessPermission("OvertimePeriod","Reopen")` |
| Overtime | Overtime overlap benar-benar ditolak | **PROVEN** — `HasRequestOverlapAsync` menandai `REQUEST_OVERLAP` sebagai isu pemblokir; `SubmitAsync` menolak 409 |

### 20.6 Otoritas aktor per jenis transaksi

Larangan kalimat umum "atasan menyetujui seluruh pengajuan anak buah" dijaga — setiap baris di
bawah adalah evidence per jenis transaksi, bukan generalisasi lintas transaksi.

| Jenis transaksi | Evidence otoritas |
| --- | --- |
| Leave | **Matriks dapat dikonfigurasi**, bukan hardcode. `WorkflowService.ResolveApproversAsync` mendukung sumber `RequesterManager`, `ManagerLevel`, `SpecificUser`, `Position`, `OrganizationUnit`, `Role*`, `ApprovalMatrix`, `RequesterSelected` dari `MstWorkflowStep`/`MstApprovalMatrix`. Gate nyata: `assignment.AssignedApproverUserId == actorContext.UserId` |
| Overtime | Peran `Supervisor`/`Manager`/`HrAdmin`/`Payroll` **terbukti tidak dipetakan** ke pemeriksaan identitas apa pun — hanya nilai default field. Penegakan nyata: `[AccessPermission]` generik per aksi, terputus dari kosakata peran. `HRD-Q-33` bergeser dari "bagaimana pemetaannya" menjadi "peta ini belum dibangun" |
| Attendance correction | Mesin workflow generik. `ApprovalInboxController.Approve` → `WorkflowService.ApproveAsync`, gate `assignment.AssignedApproverUserId == actorContext.UserId` — approver ditentukan `TrxWorkflowApproverAssignment`, bukan role hardcode |
| Salary assignment | **`[OPEN]`, tidak terbukti.** Tidak ada jalur persetujuan yang ditemukan untuk `WfpSalaryAssignment`. Dicatat `HRD-Q-19`, bukan diasumsikan tidak perlu persetujuan |

### 20.7 Yang dipertahankan tanpa perubahan

Sesuai batasan pengguna, tidak ada satu pun dari berikut yang disentuh: raw attendance sebagai
fakta immutable (`HrdAttendanceRawLog` tidak pernah ditulis ulang oleh koreksi apa pun — tetap
`[EXISTING]`, tidak terpengaruh temuan `Applied`/`synchronize`, karena celah itu memutasi
`HrdAttendanceDaily`, bukan rekaman mentah), frontend tidak menghitung kelayakan kehadiran,
backend sebagai otoritas saldo cuti, dokter di luar jadwal tidak otomatis menjadi lembur
(`HRD-DEC-013`), lima tahap lembur tetap terpisah, `Wfp`/`Mst` tidak diratchet, `Trx` HR hanya
diratchet saat materially touched, dan batas payroll `HRD-DEC-009`.

### 20.8 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `flows/01-employee-administration.md` | Provenance cross-employee dipisah `[DECISION] HRD-DEC-012` vs `[EXISTING] MISSING/REPAIR`; state transition `EmployeeProfileChange` ditulis ulang dengan kosakata benar; `HRD-Q-21` ditutup |
| `flows/02-attendance.md` | Guard close/reopen/cancel period diberi evidence per-edge; koreksi `Applied` dikoreksi jadi DISPROVEN + `HRD-Q-34`; `ScheduleMismatch` dikoreksi maknanya; `HRD-Q-22`/`Q-23`/`Q-24` diperbarui; AC-F02-05 dikonfirmasi PROVEN, AC-F02-09 baru ditambahkan |
| `flows/03-leave.md` | `OnLeaveStart`/`OnCompletion`/`CancellationRestore` diberi evidence; `Completed` dikoreksi jadi DISPROVEN + `HRD-Q-35`; `Acknowledged` dikoreksi jadi bukan gate + `HRD-Q-36`; `AC-F03-04`/`AC-F03-06` direvisi; diagram diperbarui |
| `flows/04-overtime.md` | `PostedToPayroll` guard diberi evidence dengan catatan; klaim "koreksi hanya lewat reopen" dikoreksi (ada rollback); period reopen guard dan overlap rejection dikonfirmasi PROVEN; peran workflow dikoreksi jadi terputus dari permission; `HRD-Q-32`/`Q-33` diperbarui |
| `00-interview-decisions.md` | Revision naik ke `6`; bagian 20 ini ditambahkan |

Tidak ada file source, migration, entity, controller, maupun frontend yang diubah pada pass ini.

---

## 21. PHASE 2A.2 — Owner Decision Closure, 27 Agustus 2026

Pengguna menyetujui hasil `PHASE 2A.1` dan menutup empat pertanyaan yang lahir darinya lewat
keputusan eksplisit. **Tidak ada source code yang diubah pada pass ini** — keempatnya adalah
**target business behavior**, terpisah dari **current implementation** yang sudah dibuktikan
`PHASE 2A.1`. Di mana keduanya berbeda, perbedaan itu dicatat tegas sebagai `IMPLEMENTATION
DEFECT / REPAIR`, bukan dirapikan diam-diam.

### 21.1 `HRD-DEC-022` — Attendance Correction: `Applied` terminal terhadap normal workflow synchronization

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-022` | Decision | **`AttendanceCorrection.RequestStatus = Applied` adalah terminal terhadap normal workflow synchronization.** `synchronize` **tidak boleh** menurunkan `Applied` kembali ke `Approved`, `PartiallyApproved`, atau status sebelumnya mana pun. Bila kesalahan ditemukan setelah `Applied`, jalur yang sah hanya: (a) permohonan koreksi baru, atau (b) aksi repair/koreksi eksplisit yang terotorisasi dan diaudit tersendiri. **Dilarang** menghidupkan kembali status permohonan lama | Pengguna | `approved` | Pengguna, 27 Agustus 2026 | `HRD-Q-34`; `flows/02-attendance.md` bagian 9.4 |

**Menutup `HRD-Q-34`.**

**Konsekuensi terhadap current implementation — ditandai `IMPLEMENTATION DEFECT / REPAIR`, bukan
target business behavior:**

| Current behavior | Status |
| --- | --- |
| `synchronize` dapat menurunkan `Applied` → `Approved` lalu memicu apply ulang (`HrdAttendanceDaily` termutasi ulang) | **`IMPLEMENTATION DEFECT`** — bertentangan dengan `HRD-DEC-022`, perlu `REPAIR` |
| Tidak ada aksi "repair/koreksi eksplisit yang terotorisasi dan diaudit" khusus untuk `AttendanceCorrection` selain permohonan baru | **`MISSING`** terhadap target — `HRD-DEC-022` butir (b) belum punya implementasi. (Catatan: `repair`/`rollback` yang ada hari ini adalah milik `payroll-handoff`, domain berbeda, bukan milik `AttendanceCorrection` itu sendiri) |
| Permohonan koreksi baru terhadap `AttendanceDailyId` yang sama setelah `Applied` | Sudah sesuai target — `[EXISTING]`, tidak perlu `REPAIR` |

### 21.2 `HRD-DEC-023` — Leave Completed: business-final dengan controlled reversal yang terkendali

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-023` | Decision | **Cuti `Completed` adalah business-final state untuk operasi normal**, tetapi *controlled reversal* tetap kemampuan yang sah. `Reverse` wajib memiliki: permission khusus; alasan (`reason`) wajib; pelaku dan waktu (`actor`/`timestamp`); rekonsiliasi kehadiran; pembalikan/perhitungan ulang saldo; dan guard periode payroll locked/finalized. **Bila payroll sudah locked/finalized, histori `Completed` tidak boleh dimutasi langsung** — gunakan transaksi adjustment/revision terpisah, bukan menulis ulang eksekusi lama | Pengguna | `approved` | Pengguna, 27 Agustus 2026 | `HRD-Q-35`; `flows/03-leave.md` bagian 9.1 |

**Menutup `HRD-Q-35`.**

**Konsekuensi terhadap current implementation — ditandai `IMPLEMENTATION DEFECT / REPAIR`:**

| Current behavior | Status |
| --- | --- |
| `POST /{leaveRequestId}/reverse` tanpa permission khusus yang terbukti, tanpa mewajibkan `reason`, dan tanpa guard periode payroll locked/finalized | **`IMPLEMENTATION DEFECT`** — perlu `REPAIR` agar mengikuti enam syarat `HRD-DEC-023` |
| Rekonsiliasi kehadiran dan pembalikan saldo saat reverse | Sebagian `[EXISTING]` (`ReverseAsync`/`RestoreAsync` memang memutasi saldo dan status eksekusi) — belum diverifikasi apakah rekonsiliasi kehadiran ikut dijalankan otomatis atau perlu langkah manual terpisah |
| Guard "payroll locked/finalized mencegah mutasi langsung, wajib pakai adjustment/revision" | **`MISSING`** — tidak ditemukan pada audit `PHASE 2A.1` |

### 21.3 `HRD-DEC-024` — Recall Acknowledgement: notification-then-acknowledge, bukan gate persetujuan

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-024` | Decision | **`Acknowledged` bukan prerequisite untuk `Approved`.** Persetujuan pemanggilan kembali adalah keputusan organisasi, bukan keputusan pegawai. Target flow: `WaitingApproval` → `Approved` → notifikasi dikirim → `Acknowledged` → `Applied`. `Acknowledged` adalah bukti pegawai menerima pemberitahuan, bukan syarat sebelum organisasi memutuskan. Dalam kondisi operasional tertentu, **HR Manager dapat melakukan acknowledgement override** sebelum `Applied`, dengan `reason` wajib, `actor`/`timestamp` wajib, dan jejak audit wajib. **Pegawai tidak boleh memblokir keputusan recall selamanya hanya dengan tidak melakukan acknowledge** | Pengguna | `approved` | Pengguna, 27 Agustus 2026 | `HRD-Q-36`; `flows/03-leave.md` bagian 9.3 |

**Menutup `HRD-Q-36`.**

**Konsekuensi terhadap current implementation:**

| Current behavior | Status |
| --- | --- |
| `LeaveRecallWorkflowLifecycleService.MapStatus` memetakan `WaitingApproval` → `Approved` langsung, tanpa pernah melalui `Acknowledged` | **Sudah sejalan dengan target** — `Acknowledged` memang tidak dimaksudkan menjadi gate. `[EXISTING]`, tidak perlu `REPAIR` pada urutan ini |
| Notifikasi otomatis terkirim ke pegawai setelah `Approved`, sebelum `Applied` | **`[OPEN]`/`UNVERIFIED`** — belum diaudit apakah ada mekanisme notifikasi otomatis pada titik ini |
| Mekanisme "HR Manager acknowledgement override" dengan `reason`/`actor`/`timestamp`/audit trail wajib | **`MISSING`** terhadap target — `AcknowledgeReturnToWorkAsync` yang ada hari ini adalah aksi pegawai sendiri, bukan override HR Manager dengan syarat wajib tersebut |

### 21.4 `HRD-DEC-025` — Exception dokter di luar jadwal: `OutOfScheduleWork` terpisah dari `ScheduleMismatch`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-025` | Decision | **`ScheduleMismatch` tidak diperluas maknanya.** Tetap bermakna *schedule unresolved/conflict* seperti pada source hari ini (`SCHEDULE_UNRESOLVED`). Target desain memerlukan **exception type baru dan terpisah** untuk aktivitas kerja nyata di luar jadwal yang valid — contoh nama `OutOfScheduleWork` (nama final menyesuaikan konvensi enum existing, tetapi semantiknya wajib terpisah dari `ScheduleMismatch`). Alur target: `OutOfScheduleWork` → `pending classification` → manager/reviewer terotorisasi menentukan salah satu dari: lembur, koreksi jadwal, tercatat/non-compensable, atau klasifikasi resmi lain. **Tidak pernah otomatis menjadi lembur**, sejalan `HRD-DEC-013` | Pengguna | `approved` | Pengguna, 27 Agustus 2026 | Sisa `HRD-Q-22`; `flows/02-attendance.md` bagian 6.1 |

**Menutup sisa `HRD-Q-22`** (bagian source-resolvable sudah ditutup `PHASE 2A.1`; bagian keputusan
desain ditutup di sini).

**Konsekuensi terhadap current implementation:**

| Current behavior | Status |
| --- | --- |
| Nilai `AttendanceExceptionType.OutOfScheduleWork` (atau setara) | **`MISSING`** — belum ada di enum `AttendanceValueConstants.AttendanceExceptionType` |
| Kode yang mendeteksi "aktivitas kerja nyata di luar jadwal yang valid" dan menandainya dengan tipe baru itu | **`MISSING`** — tidak ada jalur kode untuk skenario ini hari ini |
| Alur "pending classification → manager/reviewer menentukan klasifikasi akhir" | **`[DECISION]`** `HRD-DEC-013` sudah menetapkan **siapa** yang memutuskan (atasan) dan **larangan** otomatisasi; `HRD-DEC-025` menetapkan **wadah teknisnya** (exception type terpisah). Implementasinya sendiri `MISSING` |

### 21.5 Ringkasan penutupan

| ID | Ditutup oleh | Status akhir |
| --- | --- | --- |
| `HRD-Q-22` (sisa) | `HRD-DEC-025` | `resolved` |
| `HRD-Q-34` | `HRD-DEC-022` | `resolved` |
| `HRD-Q-35` | `HRD-DEC-023` | `resolved` |
| `HRD-Q-36` | `HRD-DEC-024` | `resolved` |

Keempat keputusan ini **target business behavior**. Selisih antara target dan current
implementation dicatat sebagai `IMPLEMENTATION DEFECT`, `REPAIR`, atau `MISSING` pada tabel
masing-masing di atas — bukan diselesaikan lewat perubahan source pada pass ini, sesuai batasan
pengguna. Perbaikan actual menjadi task implementasi terpisah di luar cakupan blueprint.

Tidak ada file source, migration, entity, controller, maupun frontend yang diubah pada pass ini.

---

## 22. PHASE 2B — Flow 05–09, 27 Agustus 2026

Lima flow baru ditulis: `05-work-scheduling.md`, `06-shift-change-swap.md`,
`07-attendance-correction.md`, `08-early-leave-permission.md`, `09-unified-approval.md`. Empat
sub-agent riset read-only dijalankan paralel, satu per domain backend. **Tidak ada source code
yang diubah.**

### 22.1 Temuan ringkas per flow

| Flow | Temuan utama |
| --- | --- |
| 05 — Penjadwalan kerja | Dari 11 model `SchedulingManagement`, **hanya 3 punya controller**. Roster, shift harian, penggantian, tenaga darurat, dan siaga seluruhnya `MISSING` di backend — bukan sekadar frontend |
| 06 — Ubah jadwal/tukar shift | Tukar shift terbukti **dua tahap terpisah** (persetujuan rekan lalu manajer) dengan `WorkflowDefinitionCode` berbeda dari ubah jadwal — larangan menyamakan keduanya terbukti benar |
| 07 — Koreksi kehadiran | Dikonfirmasi ulang: HR Admin **tidak dapat** membuat koreksi atas nama pegawai lain (guard `daily.WorkforceProfileId == actorWorkforceProfileId`); tidak ada aksi repair resmi untuk koreksi `Applied`, sejalan `HRD-DEC-022` |
| 08 — Izin pulang cepat | **Tidak ada kapabilitas berdiri sendiri.** Ditemukan mode `IsHourly` pada `WfpLeaveRequest` sebagai kandidat terdekat — tapi ditemukan pula kemungkinan kontradiksi terhadap flow 03 (`HRD-Q-44`) |
| 09 — Kotak masuk terpadu | Pemisahan per domain terbukti sampai lapisan data (`MstWorkflowStep`/`MstApprovalMatrix` di-scope per `WorkflowDefinitionId`). `HRD-Q-12`/`HRD-Q-13` tertutup. SLA/eskalasi ada sebagai konfigurasi tapi **tidak ada mesin penegakan** |

### 22.2 Open question baru (`HRD-Q-37` s.d. `HRD-Q-46`)

| ID | Flow | Isi singkat |
| --- | --- | --- |
| `HRD-Q-37` | 05 | Roster/shift-harian/darurat/siaga: prioritas `DEFERRED` atau `EXTEND` segera? |
| `HRD-Q-38` | 05 | Apakah penempatan jadwal kerja memerlukan persetujuan? |
| `HRD-Q-39` | 06 | Apakah tukar shift `Applied` otomatis memutakhirkan `ScheduleSource` kehadiran? |
| `HRD-Q-40` | 07 | Apakah HR Admin seharusnya dapat membuat koreksi atas nama pegawai? |
| `HRD-Q-41` | 08 | Potongan saldo mode `IsHourly`: proporsional atau satuan hari penuh? |
| `HRD-Q-42` | 08 | Perlu jalur izin pulang cepat tanpa potongan saldo, terpisah dari `IsHourly`? |
| `HRD-Q-43` | 08 | Apakah `IsHourly` resmi ditetapkan sebagai fitur "izin pulang cepat", atau perlu fitur baru? |
| `HRD-Q-44` | 08 (mengoreksi flow 03) | Rantai status granular pada `WfpLeaveRequest.cs` komentar vs `WaitingApproval` tunggal — mana yang berlaku nyata? |
| `HRD-Q-45` | 09 | SLA/eskalasi ada sebagai konfigurasi tanpa mesin penegakan — prioritas dibangun atau tidak? |
| `HRD-Q-46` | 09 | `TrxLeaveRequestApproval` tanpa `WorkflowInstanceId` — mekanisme paralel aktif atau kode mati? |

### 22.3 Open question tertutup pada pass ini

| ID | Jawaban | Evidence |
| --- | --- | --- |
| `HRD-Q-12` | Kotak masuk menampilkan **keduanya** — pending (`view=open`) dan riwayat (`view=completed`/`all`) | `flows/09-unified-approval.md` bagian 8 |
| `HRD-Q-13` | Delegasi diaktifkan **oleh approver itu sendiri**; mekanismenya mutasi kolom `AssignedApproverUserId`, bukan percabangan kode approval | `flows/09-unified-approval.md` bagian 8 |

### 22.4 Kontradiksi terhadap flow 00–04

Satu kontradiksi ditemukan, **belum direkonsiliasi**: `WfpLeaveRequest.cs` baris 89–92 menunjukkan
rantai status `WaitingSupervisorApproval → WaitingManagerApproval → WaitingHrVerification`,
berbeda dari `WaitingApproval` tunggal yang didokumentasikan flow 03 (dan diverifikasi
`PHASE 2A.1` terhadap `LeaveRequestValueConstants.Status`). Flow 03 **tidak diubah** temuan
utamanya — hanya diberi catatan lanjutan yang merujuk `HRD-Q-44`, karena belum ada audit yang
membandingkan langsung komentar model ini dengan konstanta yang benar-benar dirujuk mesin
approval matrix.

### 22.5 Implementation defect yang ditemukan, belum diperbaiki

Tidak ada temuan defect baru sekelas `HRD-DEC-022`/`023`/`024` pada pass ini. Yang ditemukan
adalah kesenjangan **cakupan** (backend `MISSING`, bukan cacat pada backend yang ada):

| Kesenjangan | Domain | Status |
| --- | --- | --- |
| Roster, shift harian, penggantian shift, tenaga darurat, siaga — tanpa controller | Penjadwalan (flow 05) | `MISSING`, `HRD-Q-37` |
| Aksi repair/koreksi eksplisit untuk `AttendanceCorrection` pasca-`Applied` | Koreksi kehadiran (flow 07) | `MISSING`, sudah tercatat `HRD-DEC-022` bagian 21.1 |
| Mesin penegakan SLA/eskalasi/auto-approve/auto-reject | Kotak masuk (flow 09) | `MISSING`, `HRD-Q-45` |

### 22.6 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `flows/05-work-scheduling.md` | Baru |
| `flows/06-shift-change-swap.md` | Baru |
| `flows/07-attendance-correction.md` | Baru |
| `flows/08-early-leave-permission.md` | Baru |
| `flows/09-unified-approval.md` | Baru |
| `flows/03-leave.md` | Catatan lanjutan `HRD-Q-44` ditambahkan pada bagian 9.1, tanpa mengubah kesimpulan `PHASE 2A.1` |
| `flows/README.md` | Status flow 05–09 diperbarui menjadi `Ada`; flow 11–14 diberi label `PHASE 2C` |
| `00-interview-decisions.md` | Bagian 22 ini ditambahkan |

Tidak ada file source, migration, entity, controller, maupun frontend yang diubah pada pass ini.

---

## 23. PHASE 2B.1 — Source Closure & Product Decision Pass, 28 Agustus 2026

Lima sub-agent riset read-only dijalankan paralel untuk menutup pertanyaan source-resolvable
yang tersisa dari `PHASE 2B`, dan pengguna mencatat lima keputusan produk baru. **Tidak ada
source code, frontend, database, migration, maupun registry yang diubah.**

### 23.1 Hasil `HRD-Q-39` — integrasi tukar shift ke kehadiran

**Tertutup. Jawabannya YA, terbukti dari jalur tulis-lalu-baca yang nyata, bukan dari nama
status.**

`ShiftSwapService.ApplyAsync` (baris 661–752) **tidak** sekadar mengubah status. Ia memuat kedua
baris `TrxShiftAssignment` (pemohon dan target), lalu saling menukar `ShiftDate`, `ShiftId`,
`WorkScheduleId`, `ScheduledStartAt/EndAt`, `PlannedWorkMinutes` lewat `ShiftAssignmentPayload.
ApplyTo` (baris 1083–1110), menandai kedua baris `AssignmentSource = "ShiftSwap"` dan
`IsManualOverride = true`, baru kemudian men-set `WfpShiftSwapRequest.RequestStatus = Applied`
dalam transaksi database yang sama. `TrxShiftAssignment` memang tidak punya controller (temuan
`PHASE 2B`), tetapi **ditulis langsung lewat `ApplicationDbContext` di lapisan service** — bukan
berarti tidak tertulis.

`AttendanceScheduleResolverService.ResolveCoreAsync` (baris 182–226) membaca `TrxShiftAssignment`
lebih dulu (baris 196–208), difilter hanya `WorkforceProfileId`/`ShiftDate`/`IsActive`/status
aktif — **tanpa** pengecualian untuk baris bersumber `ShiftSwap`. Saat baris hasil swap
ditemukan, `MapRosterResolution` (baris 286–328) mengembalikan `ScheduleSource.ManualOverride`
justru karena `IsManualOverride` yang diset `ApplyAsync` — bukti langsung bahwa resolver
memungut hasil swap. `AttendanceProcessingService` memanggil resolver ini pada baris 640.

**Kesimpulan:** tukar shift yang `Applied` benar-benar mengubah apa yang dihitung Attendance
Processing pada hari yang ditukar. Flow 06 diperbarui untuk mencerminkan ini sebagai `[EXISTING]`
terbukti, bukan `[OPEN]`.

### 23.2 Hasil `HRD-Q-41` — matematika saldo cuti per jam

**Tertutup. Formula proporsional per menit, tersimpan sebagai pecahan hari.**

`LeaveRequestCalculationService.CalculateDays` (baris 547–561): `planned = PlannedWorkMinutes`
hasil resolusi jadwal hari itu, **fallback hardcode 480 menit** bila jadwal tidak terselesaikan
(baris 555 — bukan dari master data mana pun). `CountedDays = Math.Round(RequestedMinutes /
(decimal)planned, 4, AwayFromZero)` (baris 560). Nilai ini mengalir sebagai `RequestedDays`/
`EstimatedBalanceDeduction` (baris 586–587), diteruskan `ApplyDeductionStageAsync` sebagai
`desiredUsage` (baris 129 `LeaveExecutionBalanceService.cs`). **Unit yang tersimpan di buku
besar (`TrxLeaveBalanceTransaction`, `WfpLeaveBalance`) adalah pecahan HARI, bukan menit/jam** —
konversi menit→hari terjadi satu kali di titik kalkulasi, tidak pernah direpresentasikan ulang
sebagai jam/menit di sisi saldo.

**Catatan tambahan yang perlu diperhatikan:** fallback 480 menit adalah **konstanta hardcode**,
bukan nilai kebijakan yang dapat dikonfigurasi per rumah sakit. Ini bukan pertanyaan kebijakan
baru — dicatat sebagai catatan teknis pada flow 08, bukan `HRD-Q` baru, karena tidak memblokir
alur, hanya perlu diketahui pemilik teknis.

### 23.3 Hasil `HRD-Q-44` — rekonsiliasi rantai status cuti

**Tertutup. Verdict (b) dengan kualifikasi: rantai granular nyata HANYA sebagai step-order di
mesin workflow generik, TIDAK PERNAH sebagai status bernama.**

Pencarian literal `WaitingSupervisorApproval`/`WaitingManagerApproval`/`WaitingHrVerification`
di seluruh source: **nol hasil eksekutabel.** Satu-satunya kemunculan adalah komentar pada
`WfpLeaveRequest.cs` baris 90–91 — dan komentar **identik** juga ditemukan pada
`TrxExpenseClaim.cs` baris 95–96, entity yang sama sekali tidak berhubungan. Ini membuktikan
komentar itu adalah **template yang disalin**, bukan catatan desain yang disengaja untuk cuti.

`WfpLeaveRequest.LeaveRequestStatus` adalah `string` polos, dan setiap jalur tulis yang aktif
memakai konstanta `LeaveRequestValueConstants.Status.*` — tidak ada satu pun yang menulis string
bergaya "WaitingSupervisorApproval". `LeaveRequestWorkflowLifecycleService.MapStatus` (baris
143–197) memetakan **seluruh** status workflow non-terminal ke **satu** nilai `WaitingApproval`
(baris 197, cabang fallback).

Namun, di lapisan mesin workflow generik, granularitas itu **nyata secara struktural**:
`MstWorkflowStep.StepOrder`, `ApprovalMode = Sequential`, `ApproverSourceType` (`ManagerLevel`,
`Position`, `SiteHr`, `CorporateHr`, dst.), dan `StepType.Verification` mendukung rantai
bertingkat — dilacak lewat `WfpLeaveRequest.CurrentApprovalStep`/`TrxWorkflowInstance.
CurrentStepOrder`. Tidak ditemukan seed data `MstWorkflowStep` untuk `LEAVE_REQUEST` di repo,
jadi rantai tiga tingkat ini **mungkin** dikonfigurasi sebagai master data saat implementasi,
tetapi **tidak dijamin ada** hari ini.

**Konsekuensi untuk Flow 03 dan Flow 08:** klaim `WaitingApproval` tunggal pada flow 03 bagian
9.1 **tetap benar dan final** di lapisan status domain `WfpLeaveRequest`. Catatan lanjutan yang
ditambahkan `PHASE 2B` diperbarui — bukan lagi "belum direkonsiliasi", melainkan **tertutup**:
komentar granular adalah artefak template, bukan implementasi. Detail step-order yang nyata di
mesin workflow dicatat sebagai lapisan terpisah, tidak menggantikan tabel status domain.

### 23.4 Hasil `HRD-Q-46` — klasifikasi `TrxLeaveRequestApproval`

**Tertutup. Klasifikasi: `LEGACY_UNUSED`.**

Seluruh rujukan hanya pada lapisan skema: `ApplicationDbContext.cs:333` (`DbSet` saja),
`TrxLeaveRequestApprovalConfiguration.cs` (konfigurasi EF saja), migration
`20260726161839_initializeBigModulHRD2.cs` baris 42036–42086 (`CreateTable` saja, **tanpa**
`InsertData`/backfill), dan `WfpLeaveRequest.Approvals` (navigasi yang tidak pernah dipakai).
**Tidak ada** controller, service, atau repository yang membaca atau menulis baris ke tabel ini.
Alur persetujuan cuti yang aktif seluruhnya lewat `TrxWorkflowInstance`/`TrxApprovalAction`/
`TrxWorkflowApproverAssignment` — mesin generik yang sudah dibuktikan `PHASE 2A.1`.

**Kesimpulan:** tabel ini sisa dari mekanisme persetujuan khusus-cuti sebelum mesin workflow
generik ada, dan tidak pernah dihapus. Tidak boleh dipakai sebagai dasar desain apa pun.

### 23.5 Hasil audit `AC-F07-02` — perilaku unggah bukti kedua

**Tertutup. Klasifikasi: DELETE-OLD-THEN-REPLACE (secara fungsional), tanpa file yatim.**

`AttendanceCorrectionService.UploadEvidenceAsync`: tidak ada guard `if (EvidenceFilePath !=
null)` — unggahan kedua diproses identik dengan yang pertama. Urutan nyata (baris 957–976):
simpan berkas baru ke storage → timpa field DB (`EvidenceFilePath`/`FileName`/`ContentType`) →
`SaveChangesAsync` → **baru kemudian** `_fileStorageService.DeletePhysicalFileAsync(oldPath, ...)`
menghapus berkas fisik lama. `DeletePhysicalFileAsync` aman dipanggil dengan path kosong (kasus
unggahan pertama). Setiap simpanan memakai nama GUID baru, sehingga tidak ada risiko tabrakan
selama jeda sebelum penghapusan. **Tidak ada endpoint hapus yang wajib dipanggil lebih dulu** —
`DeleteEvidenceAsync` ada tapi opsional, bukan prasyarat.

### 23.6 Koreksi Flow 08 — `RequestedEarlyLeaveAt` vs `ActualCheckOutAt` vs `ApprovedAt`

**Klaim lama pada flow 08 bagian 5 poin 2 DICABUT.** Klaim itu menyatakan "`StartTime` yang
diajukan pegawai tersimpan pada saat pengajuan, terpisah dari waktu keputusan" sebagai bukti
"waktu efektif pulang cepat adalah waktu yang diajukan". Audit `PHASE 2B.1` membuktikan klaim itu
**tidak lengkap dan menyesatkan**:

1. `WfpLeaveRequest.StartTime`/`EndTime` memang tersimpan saat pengajuan — **tetapi nilai ini
   tidak pernah mengalir ke `TrxLeaveAttendanceIntegration`**, yang hanya membawa
   `RequestedMinutes` (`LeaveExecutionProcessorService.cs` baris 703). `StartTime`/`EndTime`
   "mati" di entity permohonan, tidak dipakai sisi kehadiran manapun. Pencarian
   `LeaveRequest|WfpLeaveRequest|IsHourly|StartTime|EndTime` di seluruh
   `AttendanceProcessingService.cs` menghasilkan **nol** kecocokan.
2. **Cuti per jam (`IsHourly`) dan pengecualian `EarlyLeave` pada kehadiran adalah dua mekanisme
   yang TERPUTUS.** `LeaveExecutionProcessorService.ApplyAttendanceAsync` baris 881:
   `fullDay = RequestedLeaveDays >= 0.999m && !IsHourly` — **untuk cuti per jam, `fullDay` SELALU
   `false`**. Blok waiver yang mereset `IsEarlyLeave`/`EarlyLeaveMinutes` dan menutup pengecualian
   (baris 969–991) **hanya berjalan di cabang `fullDay`**. Menyetujui/menjalankan cuti per jam
   **tidak** memengaruhi pengecualian `EarlyLeave` yang dihitung independen dari rekaman mentah.
   (Cuti **penuh sehari** memang mewaiver `EarlyLeave` — tapi itu di luar skenario izin pulang
   cepat.)
3. **Tidak ada field bernama `RequestedEarlyLeaveAt`/`ActualCheckOutAt` untuk cuti.** Field
   `ActualCheckOutAt` memang ada di source, tapi milik `HrdMissingAttendance` — domain koreksi
   kehadiran hilang, sama sekali tidak berhubungan dengan cuti. Kerangka tiga waktu
   (`RequestedEarlyLeaveAt`/`ActualCheckOutAt`/`ApprovedAt`) yang diminta pengguna pada bagian B
   surat ini **murni konseptual/target**, belum tercermin pada satu pun nama field yang ada.

Flow 08 ditulis ulang mengikuti temuan ini — lihat bagian 23.9.

### 23.7 Keputusan produk baru — `HRD-DEC-026` s.d. `HRD-DEC-030`

#### `HRD-DEC-026` — Roster dan operational scheduling: target `EXTEND`, menutup `HRD-Q-37`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-026` | Decision | **Untuk rumah sakit 24/7, kapabilitas berikut adalah bagian target HR V2, bukan `DEFERRED`:** roster period; roster assignment/publication; daily shift assignment; shift replacement; emergency staffing; actual on-call assignment. Current state = `MISSING API` (dikonfirmasi `PHASE 2B`: 8 dari 11 model `SchedulingManagement` tanpa controller). **Target implementation classification = `EXTEND` terhadap schema existing** (`TrxRosterPeriod`, `TrxRosterAssignment`, `TrxRosterPublication`, `TrxRosterApproval`, `TrxShiftAssignment`, `TrxShiftReplacement`, `TrxEmergencyStaffingRequest`, `TrxOnCallAssignment` sudah model+EF+migration). **Larangan:** jangan membuat schema baru sebelum audit model existing, dan `HRD-Q-05` wajib terjawab lebih dulu bila perubahan destruktif diperlukan | Pengguna | `approved` | Pengguna, 28 Agustus 2026 | `HRD-Q-37`; `flows/05-work-scheduling.md` |

**Menutup `HRD-Q-37`.**

> **Catatan susulan, 4 November 2026.** Butir *emergency staffing* (permintaan tenaga darurat)
> diamandemen oleh `HRD-DEC-097` (bagian 36.7): tidak dibuat pada rilis pertama sub-modul 06.
> Butir lain pada keputusan ini tetap berlaku tanpa perubahan.

#### `HRD-DEC-027` — Work schedule assignment approval: rule-based, menutup `HRD-Q-38`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-027` | Decision | **Penempatan jadwal kerja current/future oleh HR berwenang pada periode yang masih editable TIDAK membutuhkan approval tambahan; audit trail tetap wajib.** Perubahan retroactive, atau perubahan yang menyentuh periode kehadiran/payroll yang sudah diproses/locked, **wajib** melalui controlled correction/approval — tidak boleh direct edit. **Larangan:** jangan membuat approval untuk setiap edit kecil, karena akan membebani pekerjaan HR administratif sehari-hari | Pengguna | `approved` | Pengguna, 28 Agustus 2026 | `HRD-Q-38`; `flows/05-work-scheduling.md` bagian 8 |

**Menutup `HRD-Q-38`.**

**Konsekuensi terhadap current implementation:** `WfpWorkScheduleAssignmentController.Create`/
`Update`/`PATCH status` hari ini adalah aksi langsung HR Admin tanpa pemeriksaan retroactive atau
periode locked — sejalan dengan bagian pertama keputusan (penempatan current/future memang tidak
perlu approval). **`MISSING`** terhadap bagian kedua: tidak ada guard yang mendeteksi perubahan
retroactive atau periode locked dan mengarahkannya ke controlled correction.

#### `HRD-DEC-028` — Attendance correction on-behalf oleh HR Admin, menutup `HRD-Q-40`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-028` | Decision | **HR Admin boleh membuat permohonan koreksi kehadiran atas nama pegawai, bila pegawai tidak dapat mengakses ESS.** Wajib menyimpan: initiator HR; workforce yang diwakili; alasan (`reason`); waktu (`timestamp`); bukti (`evidence`) bila policy membutuhkan; notifikasi kepada pegawai; dan jejak audit lengkap. **Rekaman mentah kehadiran tetap immutable** — ketentuan ini tidak mengubah invariant flow 02. Persetujuan setelah pengajuan tetap memakai workflow/policy transaksi koreksi yang berlaku — **tidak ada jalur approval baru** khusus untuk permohonan on-behalf | Pengguna | `approved` | Pengguna, 28 Agustus 2026 | `HRD-Q-40`; `flows/07-attendance-correction.md` bagian 2 |

**Menutup `HRD-Q-40`.**

**Konsekuensi terhadap current implementation:** **`MISSING`** sepenuhnya. `AttendanceCorrectionService.CreateAsync` baris 268 mensyaratkan `daily.WorkforceProfileId == actorWorkforceProfileId` — tidak ada jalur on-behalf sama sekali hari ini. Ini target baru, bukan repair atas cacat lama.

#### `HRD-DEC-029` — Early Leave Permission terpisah dari Hourly Leave, menutup `HRD-Q-42` dan `HRD-Q-43`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-029` | Decision | **`WfpLeaveRequest.IsHourly` TIDAK sama dengan fitur Izin Pulang Cepat.** Dua konsep ditetapkan: **Hourly Leave** = bagian Leave Management, memakai entitlement/saldo cuti sesuai policy (mekanisme yang sudah terverifikasi `HRD-Q-41`). **Early Leave Permission** = izin administratif meninggalkan pekerjaan sebelum jadwal selesai, menjadi bagian alur attendance/permission — **bukan** bagian Leave Management. Keduanya boleh memakai ulang infrastruktur workflow (mesin approval generik, flow 09) tetapi **bukan business transaction yang sama** — dilarang disatukan entity maupun state machine-nya. Early Leave Permission boleh memiliki policy `deductible`/`non-deductible`/dikonversi ke hourly leave, **tetapi nilai policy itu tidak boleh di-hardcode** sebelum pemilik produk menentukannya. **Invariant yang mengikat:** waktu approval tidak pernah menjadi actual checkout time; actual attendance tetap berasal dari raw attendance; waktu yang diminta/diizinkan (requested/authorized early-leave time) disimpan terpisah sebagai dasar penilaian exception | Pengguna | `approved` | Pengguna, 28 Agustus 2026 | `HRD-Q-42`, `HRD-Q-43`; `flows/08-early-leave-permission.md` |

**Menutup `HRD-Q-42` dan `HRD-Q-43`.**

**Konsekuensi terhadap current implementation:** Early Leave Permission sebagai kapabilitas
berdiri sendiri = **`MISSING`**. **Tidak ada entity yang dibuat pada pass ini**, sesuai batasan
pengguna — ini keputusan arsitektur target, menunggu task desain/implementasi terpisah. Nilai
policy (`deductible`/`non-deductible`/konversi) tetap `[OPEN]`, dicatat `HRD-Q-47`.

#### `HRD-DEC-030` — SLA/Escalation: target `EXTEND`, default OFF untuk auto-approve/auto-reject, menutup `HRD-Q-45`

| Decision ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| `HRD-DEC-030` | Decision | **Reminder dan escalation engine adalah target `EXTEND`.** `DueAt`, `ReminderAfterHours`, dan `EscalationAfterHours` **harus benar-benar dieksekusi** oleh scheduled processing — bukan sekadar field konfigurasi tanpa penegakan seperti kondisi hari ini. `AutoApproveAfterHours` dan `AutoRejectAfterHours`: **default OFF**; hanya boleh aktif bila `WorkflowDefinitionId` transaksi secara eksplisit mengizinkannya (opt-in per definisi workflow); **dilarang** diberlakukan otomatis ke seluruh transaksi HR | Pengguna | `approved` | Pengguna, 28 Agustus 2026 | `HRD-Q-45`; `flows/09-unified-approval.md` bagian 7 |

**Menutup `HRD-Q-45`.**

**Konsekuensi terhadap current implementation:** **`MISSING`** sepenuhnya — `PHASE 2B` sudah
membuktikan tidak ada `BackgroundService`/`IHostedService` yang membaca `DueAt` atau keempat
field itu. Target `EXTEND` di sini berarti membangun mesin baru, bukan memperbaiki mesin yang ada.

### 23.8 Koreksi Flow 05 — wording route "sudah diseragamkan"

**Klaim lama DICABUT.** Flow 05 bagian 4 sebelumnya menulis "delapan route sudah diseragamkan
kebab-case oleh `HRD-DEC-014`/`016`" — ini keliru, mencampur **keputusan target** dengan **bukti
implementasi**. Audit ulang `WorkCalendarController.cs:18`, `WorkScheduleController.cs:18`,
`ShiftPatternController.cs:18`, `ShiftGroupController.cs:18` membuktikan keempatnya **masih**
memakai `[Route]` lama (`workcalendars`, `workschedules`, `shiftpatterns`, `shiftgroups`) **tanpa**
route template kebab-case kedua. `HRD-DEC-016` tetap berlaku sebagai **canonical target = kebab-
case + compatibility alias**, tetapi belum diimplementasikan pada baseline `16b8b71`. Flow 05
sudah diperbarui dengan kutipan baris ini.

### 23.9 Roadmap impact — classification before → after

Hanya classification yang terdampak yang diperbarui; slice lain pada
`roadmap/00-slice-roadmap.md` tidak disentuh.

| Kapabilitas | Before | After | Evidence |
| --- | --- | --- | --- |
| `S-B4` Penjadwalan kerja — roster/shift-harian/darurat/siaga | Current State: "Rasio paling timpang... 22 endpoint pada 3 controller, model 11" (dibaca sebagai "backend tipis" tanpa rincian); Target State umum "penyusunan jadwal, penugasan shift, deteksi bentrok" | **Current = `MISSING API`** untuk 8 dari 11 model (roster period/assignment/publication/approval, shift harian, penggantian shift, tenaga darurat, siaga — nol controller, dibuktikan `PHASE 2B`). **Target = `EXTEND`** terhadap schema existing, ditetapkan `HRD-DEC-026`, bukan `DEFERRED`. Deskripsi "backend tipis" tidak lagi dipakai tanpa penjelasan operational roster core tanpa API | `HRD-DEC-026`; `flows/05-work-scheduling.md` |
| Koreksi kehadiran atas nama pegawai (HR-on-behalf) | Tidak disebutkan sebagai kapabilitas terpisah pada `S-B1`/`S-A5` | **`EXTEND`** — ditetapkan `HRD-DEC-028`. Current implementation `MISSING` (guard `actorWorkforceProfileId` memblokir on-behalf sepenuhnya) | `HRD-DEC-028`; `flows/07-attendance-correction.md` |
| Early Leave Permission | Tidak ada sebagai kapabilitas terpisah; sebelumnya berisiko dicampur dengan `S-A2` (layanan mandiri cuti, mode `IsHourly`) | **`NEW/EXTEND` sesuai hasil arsitektur nanti.** Ditetapkan sebagai konsep terpisah dari Hourly Leave oleh `HRD-DEC-029`. **Tidak ada entity dibuat pada pass ini** | `HRD-DEC-029`; `flows/08-early-leave-permission.md` |
| SLA/escalation executor (`S-A7`) | `S-A7` Target State menyebut kotak masuk terpadu tanpa menyebut mesin SLA/eskalasi terpisah | **`EXTEND`** — mesin reminder/escalation harus dieksekusi scheduled processing, ditetapkan `HRD-DEC-030`. Current `MISSING` sepenuhnya (tidak ada `BackgroundService` ditemukan) | `HRD-DEC-030`; `flows/09-unified-approval.md` |

### 23.10 Koreksi cakupan `PHASE 2C`

**`PHASE 2C` bukan hanya flow 11–14.** Cakupan yang benar:

| # | Berkas | Status target |
| --- | --- | --- |
| 10 | `10-payroll-processing-handoff.md` | **`PARTIAL`** — wajib tetap ditulis. Boleh mendesain HR calculation → reconciliation → execute → batas HR/Finance. **Sesudah batas itu tetap `[BLOCKED]`** oleh `HRD-Q-10` dan `HRD-Q-11`. **Dilarang** mengarang payload Finance atau perilaku penolakan batch |
| 11 | `11-lifecycle-offboarding.md` | `READY` untuk ditulis |
| 12 | `12-competency-training.md` | `READY` untuk ditulis |
| 13 | `13-performance-management.md` | `READY` untuk ditulis |
| 14 | `14-employee-relations-discipline.md` | `READY` untuk ditulis |

`flows/README.md` diperbarui agar tidak lagi menyiratkan flow 10 sebagai "sebagian `BLOCKED`"
tanpa kejelasan batasnya — diganti eksplisit `PARTIAL` dengan penjelasan batas HR/Finance.

### 23.11 Open question baru

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-47` | **Baru.** Nilai policy Early Leave Permission — `deductible`, `non-deductible`, atau dikonversi ke hourly leave — belum ditentukan pemilik produk | Pemilik produk | Desain final policy Early Leave Permission, bukan keberadaan kapabilitasnya |

### 23.12 Ringkasan penutupan

| ID | Ditutup oleh | Status akhir |
| --- | --- | --- |
| `HRD-Q-37` | `HRD-DEC-026` | `resolved` |
| `HRD-Q-38` | `HRD-DEC-027` | `resolved` |
| `HRD-Q-39` | Audit source `PHASE 2B.1` | `resolved` — integrasi terbukti |
| `HRD-Q-40` | `HRD-DEC-028` | `resolved` |
| `HRD-Q-41` | Audit source `PHASE 2B.1` | `resolved` — formula proporsional terbukti |
| `HRD-Q-42` | `HRD-DEC-029` | `resolved` |
| `HRD-Q-43` | `HRD-DEC-029` | `resolved` |
| `HRD-Q-44` | Audit source `PHASE 2B.1` | `resolved` — komentar adalah artefak template, bukan implementasi |
| `HRD-Q-45` | `HRD-DEC-030` | `resolved` |
| `HRD-Q-46` | Audit source `PHASE 2B.1` | `resolved` — `LEGACY_UNUSED` |
| `AC-F07-02` | Audit source `PHASE 2B.1` | `resolved` — DELETE-OLD-THEN-REPLACE |

### 23.13 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `flows/03-leave.md` | Catatan lanjutan `HRD-Q-44` diperbarui dari "belum direkonsiliasi" menjadi tertutup; rujukan `TrxLeaveRequestApproval = LEGACY_UNUSED` ditambahkan |
| `flows/05-work-scheduling.md` | Wording route "sudah diseragamkan" dicabut dan dikoreksi dengan kutipan baris; `HRD-Q-37` ditutup `HRD-DEC-026` |
| `flows/06-shift-change-swap.md` | `HRD-Q-39` ditutup — integrasi tukar shift ke `ScheduleSource` kehadiran dinyatakan terbukti dengan evidence lengkap |
| `flows/07-attendance-correction.md` | `AC-F07-02` ditutup; `HRD-Q-40` ditutup `HRD-DEC-028` dengan tabel target vs current |
| `flows/08-early-leave-permission.md` | Ditulis ulang signifikan: klaim `StartTime` dicabut, formula `HRD-Q-41` ditambahkan, temuan keterputusan `IsHourly`/`EarlyLeave` ditambahkan, `HRD-DEC-029` diterapkan |
| `roadmap/00-slice-roadmap.md` | `S-B4` classification diperbarui; catatan HR-on-behalf, Early Leave Permission, dan SLA/escalation executor ditambahkan pada slice terkait |
| `flows/README.md` | Flow 10 diberi status target `PARTIAL` eksplisit dengan batas HR/Finance |
| `00-interview-decisions.md` | Revisi naik ke `9`; bagian 23 ini ditambahkan |

Tidak ada file source, migration, entity, controller, database, maupun frontend yang diubah pada
pass ini.

---

## 24. Catatan susulan sebelum PHASE 2C, 28 Agustus 2026

Dua koreksi pengguna atas hasil `PHASE 2B.1`, dicatat sebelum `PHASE 2C` dimulai.

### 24.1 `HRD-Q-48` — fallback 480 menit pada Hourly Leave bukan kebijakan yang disetujui

Temuan `PHASE 2B.1` bahwa `LeaveRequestCalculationService.cs` baris 555 memakai fallback hardcode
480 menit bila jadwal tidak dapat diselesaikan adalah **current implementation behavior**,
**bukan** business policy yang pernah disetujui pemilik produk.

| ID | Pertanyaan | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-48` | **Baru.** Apakah fallback 480 menit masih boleh dipakai saat jadwal tidak berhasil diselesaikan, atau perhitungan Hourly Leave harus menjadi *calculation exception* sampai `PlannedWorkMinutes` yang valid tersedia? | Pemilik produk | Nilai kebijakan Hourly Leave, tidak memblokir keberadaan alurnya |

**Larangan:** jangan menganggap 480 menit sebagai standar universal rumah sakit. Nilai itu
konstanta kode, bukan kebijakan yang pernah diverifikasi ke pemilik produk manapun.

### 24.2 Penegasan klasifikasi `TrxLeaveRequestApproval`

Diterapkan pada `flows/03-leave.md` bagian 9.3 (lihat berkas untuk detail lengkap):

| Aspek | Nilai |
| --- | --- |
| `CURRENT` | `LEGACY_UNUSED` |
| `TARGET` | `retirement candidate` |
| `DESTRUCTIVE ACTION` | `[BLOCKED]` oleh `HRD-Q-05` / bukti database — **dilarang** menghapus, men-`DROP`, atau menganggap tabelnya kosong |

---

## 25. PHASE 2C — Remaining Administrative Flows, 28 Agustus 2026

Lima flow ditulis: `10-payroll-processing-handoff.md` (`PARTIAL`), `11-lifecycle-offboarding.md`,
`12-competency-training.md`, `13-performance-management.md`,
`14-employee-relations-discipline.md`. Lima sub-agent riset read-only dijalankan paralel, satu
per domain. **Tidak ada architecture, ERD, contracts, frontend, backend code, migration, maupun
database change** pada pass ini.

### 25.1 Ringkasan flow 10–14

| Flow | Rasio API/model | Temuan utama |
| --- | --- | --- |
| 10 — Payroll | 3 jalur handoff domain, `TrxPayrollRun` tanpa controller sama sekali | **`Payroll Executed` ≠ `Employee Paid`**, dibuktikan tegas. Kalkulasi dan approval run-level `MISSING`. Satu-satunya guard run-level nyata: penulisan ditolak bila status sudah terminal |
| 11 — Lifecycle/Offboarding | 1 dari 21 model operasional (resign) | Pencabutan akun aplikasi **tidak otomatis** — dikonfirmasi peringatan eksplisit di source sendiri. Checklist offboarding dibuat sekali, tidak pernah diperbarui lagi |
| 12 — Kompetensi/Pelatihan | 4 dari 13 model operasional | Hanya pencatatan pasca-kejadian + flag verifikasi bebas, bukan lifecycle enrollment→completion. Terputus bersih dari credentialing (aman, sesuai batas) |
| 13 — Manajemen Kinerja | 2 dari 11 model operasional | `Finalize`/`Acknowledge` benar-benar tergerbangi (berbeda dari flow 03's `Acknowledged` yang tidak tergerbangi). `CycleStatus` tidak menjaga urutan. OPPE/FPPE dikonfirmasi ulang: nol kode |
| 14 — Hubungan Karyawan/Disiplin | 1 dari 8 model operasional | **Swa-setuju** ditemukan — aktor dapat menyetujui tindakan disiplinnya sendiri. Data `HighlyRestricted` tanpa tingkatan izin khusus. Enum resmi `DisciplinaryActionStatus` adalah dead code |

### 25.2 Transition edge yang terbukti (contoh kunci)

Resign: `Draft→Submitted→UnderReview→Approved→HandoffCompleted`, seluruhnya guard nyata via
generic workflow engine. Performance: `Finalize` (mensyaratkan semua detail berskor) dan
`Acknowledge` (mensyaratkan `IsFinalized`) — keduanya tergerbangi kode. Payroll: penulisan
snapshot ditolak bila `TrxPayrollRun.RunStatus` terminal. Disiplin: `UpdateStatus` hanya
memeriksa keanggotaan himpunan, **bukan** urutan transisi — dicatat sebagai transisi lemah, bukan
state machine penuh.

### 25.3 Capability classification

| Kelas | Contoh |
| --- | --- |
| `READY TO REUSE` | Resign (flow 11), review kinerja (flow 13), rekaman pelatihan/asesmen pasca-kejadian (flow 12), tindakan disiplin (flow 14, dengan catatan), tiga jalur handoff payroll sampai `execute` (flow 10) |
| `EXTEND` | Checklist offboarding (flow 11), kalkulasi/approval run payroll (flow 10) |
| `MISSING` | Onboarding/probation/termination (flow 11), lifecycle pelatihan formal 11 entity (flow 12), goal/KPI berkelanjutan (flow 13), kasus/investigasi/keluhan (flow 14), pencabutan akun otomatis (flow 11) |
| `BLOCKED` | OPPE/FPPE (flow 13), kredensial klinis sebagai tujuan pelatihan (flow 12), pembayaran/GL/pajak (flow 10) |
| `LEGACY_UNUSED` | `TrxLeaveRequestApproval` (rujukan silang dari `PHASE 2B.1`, tidak berubah) |

### 25.4 Integration boundaries yang dikonfirmasi

HR employment lifecycle terpisah tegas dari identity/account deactivation, asset return, Finance
final settlement (flow 11 — ketiganya `MISSING` di sisi HR, bukan diasumsikan dimiliki HR).
Kompetensi/pelatihan terpisah bersih dari credentialing (flow 12). Manajemen kinerja terpisah
dari OPPE/FPPE (flow 13). Payroll berhenti di batas `HRD-DEC-009` (flow 10).

### 25.5 Open question baru — `HRD-Q-49` s.d. `HRD-Q-53`

| ID | Flow | Isi |
| --- | --- | --- |
| `HRD-Q-49` | 10 | Tidak ditemukan jalur yang membuat/memajukan `TrxPayrollRun.RunStatus` — bagaimana payroll run benar-benar dimulai? |
| `HRD-Q-50` | 11 | Tanggal efektif terakhir bekerja tidak terhubung ke kehadiran/payroll — perlu integrasi otomatis atau cukup manual? |
| `HRD-Q-51` | 14 | Tindakan disiplin dapat disetujui oleh pembuatnya sendiri — dapat diterima, atau perlu pemisahan peran? |
| `HRD-Q-52` | 14 | Data kedisiplinan `HighlyRestricted` tanpa tingkatan izin khusus — perlu dibangun sebelum kapabilitas diperluas? |
| `HRD-Q-53` | 12, 13 | Kompetensi/pelatihan dan kinerja memakai flag verifikasi bespoke, bukan mesin workflow generik seperti domain lain — disengaja atau perlu disatukan? |

### 25.6 Implementation defect baru

Tidak ada defect setingkat `HRD-DEC-022`/`023`/`024` (yaitu invariant yang secara eksplisit
diklaim ada lalu terbukti dilanggar kode). Temuan pass ini seluruhnya kesenjangan **cakupan**
(`MISSING`) yang jujur dari awal, kecuali satu: **swa-setuju pada tindakan disiplin** (flow 14)
adalah pola berjalan yang berpotensi tidak diinginkan — dicatat `HRD-Q-51`, bukan diperbaiki
diam-diam.

### 25.7 Contradiction terhadap flow 00–09

Tidak ditemukan kontradiksi baru terhadap flow 00–09 pada pass ini. `HRD-Q-44` (flow 03/08) tetap
tertutup sejak `PHASE 2B.1`.

### 25.8 Siap masuk architecture phase vs tetap `PARTIAL`/`BLOCKED`

| Status | Flow / bagian |
| --- | --- |
| Siap dirancang penuh (`READY`) | Resign (11), review kinerja + master data (13), pencatatan pelatihan/kompetensi pasca-kejadian + master data (12), tindakan disiplin + master data (14) — **dengan catatan `HRD-Q-51`/`Q-52` sebelum diperluas** |
| `EXTEND` — perlu keputusan cakupan sebelum desain final | Checklist offboarding (11), kalkulasi/approval payroll run (10), lifecycle pelatihan formal (12), goal/KPI berkelanjutan (13), kasus/investigasi (14) |
| Tetap `PARTIAL` | Flow 10 — batas HR/Finance final, sesudahnya tidak dirancang |
| Tetap `BLOCKED` | OPPE/FPPE (13), kredensial klinis (12, 05 kredensial terpisah), pembayaran/GL/pajak (10) |

### 25.9 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `flows/10-payroll-processing-handoff.md` | Baru, status `PARTIAL` |
| `flows/11-lifecycle-offboarding.md` | Baru |
| `flows/12-competency-training.md` | Baru |
| `flows/13-performance-management.md` | Baru |
| `flows/14-employee-relations-discipline.md` | Baru |
| `flows/README.md` | Status flow 10–14 diperbarui menjadi `Ada` |
| `00-interview-decisions.md` | Revisi naik ke `10`; bagian 24 (catatan susulan) dan 25 (`PHASE 2C`) ditambahkan |

Tidak ada file source, migration, entity, controller, database, maupun frontend yang diubah pada
pass ini.

---

## 26. PHASE 3 — Owner Decision Closure, 30 Agustus 2026

Pass ini menutup lima blocker yang dinyatakan `BLOCKING_MVP_NOW` pada Decision Closure & Approval
Readiness Pass. Seluruh keputusan diberikan **pemilik teknis dan produk** yang ditetapkan
`HRD-DEC-015`.

**Batas pass ini:** dokumentasi dan penutupan keputusan saja. Tidak ada source aplikasi,
migration, database, maupun frontend yang diubah. Tidak ada database yang di-seed.

### 26.1 `HRD-DEC-031` — Persetujuan wajib dan pemisahan peran untuk perubahan penempatan dan remunerasi

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup | `HRD-Q-19` |
| Owner | Pemilik teknis dan produk (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-08-30 |

**Isi keputusan.** Untuk perubahan berikut, persetujuan bersifat **wajib** dan penyetuju **harus
berbeda** dari pembuat transaksi:

1. penetapan gaji;
2. penempatan organisasi;
3. penempatan jabatan;
4. penetapan atasan;
5. penempatan administratif material lain yang mengubah posisi efektif pegawai.

**Dua aturan yang mengikat dan tidak boleh dilonggarkan:**

| Aturan | Bunyi |
| --- | --- |
| `APPROVAL_MANDATORY` | Perubahan **MUST NOT** berlaku efektif sebelum disetujui. Menyimpan barisnya saja tidak membuatnya berlaku |
| `APPROVER_MUST_DIFFER_FROM_CREATOR` | Pembuat transaksi **MUST NOT** menjadi penyetuju transaksinya sendiri, dalam keadaan apa pun |

**Unit yang hanya punya satu petugas.** Transaksi **MUST NOT** otomatis menjadi disetujui
sendiri. Jalur yang sah adalah **eskalasi ke peran berwenang yang berbeda** — HR Manager atau
otoritas di atasnya sesuai konfigurasi. Kekurangan personel **bukan** alasan yang membenarkan
swa-setuju.

**Keadaan source hari ini, dan besarnya selisih terhadap target.**

| Entity | Kolom persetujuan | Endpoint persetujuan | Gerbang efektivitas | Pemisahan peran | Wiring workflow |
| --- | --- | --- | --- | --- | --- |
| `WfpSalaryAssignment` | **Ada** — `ApprovedByUserId`, `ApprovedAt` | **Ada** — `PATCH /{id}/approval` | **Tidak ada.** Tidak ada yang memeriksa `ApprovedAt` sebelum penempatan berlaku | **Tidak ada.** Memakai butir hak akses yang sama dengan buat/ubah, sehingga swa-setuju mungkin terjadi | **Tidak ada** |
| `WfpOrganizationAssignment` | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** |
| `WfpPositionAssignment` | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** |
| `WfpManagerAssignment` | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** | **Tidak ada** |

Kolom `CanApproveRequests` pada `WfpManagerAssignment` **bukan** persetujuan atas penetapan
atasan itu sendiri. Ia menyatakan apakah atasan tersebut boleh menyetujui pengajuan **orang
lain**. Jangan tertukar.

**Akibat keputusan ini.** Keempat entity naik menjadi berstatus `Diperbarui` dan seluruhnya
memerlukan penambahan kolom serta wiring workflow. Rinciannya pada `02-backend-architecture.md`
bagian 7.1 dan `data/data-dictionary.md` bagian 2.

**Koreksi dokumen yang over-asserted.** `04-prd-to-mvp.md` `FR-HRD-012` sebelumnya menyatakan
persetujuan pejabat **sudah** menjadi syarat, padahal saat itu belum ada keputusan yang
menetapkannya dan source tidak menegakkannya. Pernyataan itu diperbaiki agar menunjuk
`HRD-DEC-031` sebagai dasarnya, dan agar tidak lagi menyiratkan perilaku itu sudah ada.

### 26.2 `HRD-DEC-032` — Baseline peran fungsional dan disiplin pemetaannya

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup sebagian | `HRD-Q-33` |
| Owner | Pemilik teknis dan produk, bersama pemilik keamanan sebagai co-approver |
| Status | **`SECURITY_APPROVED`** sejak bagian 28.1 |
| Disetujui | Pengguna, 2026-08-30; co-sign keamanan oleh project final decision authority, 2026-08-30 |

**Isi keputusan.** Usulan peta peran pada `contracts/permission-audit-matrix.md` bagian 2.2
ditetapkan sebagai **`FUNCTIONAL ROLE BASELINE`**.

**Larangan yang menyertainya, dan ini yang paling penting:** nama peran fungsional **MUST NOT**
dianggap otomatis sama dengan peran aplikasi yang benar-benar ada pada Identity. Keduanya dua
lapisan berbeda, dan menyamakannya adalah cara paling cepat membuat matriks kewenangan yang
terlihat lengkap tetapi tidak menjaga apa pun.

**Hasil audit read-only terhadap infrastruktur peran dan hak akses.**

| Yang diperiksa | Temuan | Bukti |
| --- | --- | --- |
| Model peran aplikasi | `ApplicationRole : IdentityRole<Guid>` beserta penanda `IsSystemRole` | `Models/ApplicationRole.cs` |
| Peran yang benar-benar di-seed | **Hanya dua**: `SuperAdmin` dan `User` | `Seeders/SuperAdminSeeder.cs` baris 9–10 |
| Peran lain | **Tidak ada satu pun yang di-seed.** Peran dibuat administrator saat aplikasi berjalan | — |
| Katalog hak akses | **Dibangkitkan otomatis** dari atribut `[AccessController]` dan `[AccessAction]` pada controller | `Seeders/AccessMenuSeeder.cs` |
| Pengikat peran ke aksi | `SysAccessPolicy`, dibuat saat berjalan lewat `POST /policies` dan `POST /policies/copy` | `Areas/Administrator/Setting/Controllers/RoleAccessController.cs` |
| Cara penegakan | Pengguna → peran Identity → kebijakan akses → aksi. `SuperAdmin` melewati seluruh pemeriksaan kecuali aksi bertanda khusus sistem | `Filters/AccessPermissionFilter.cs`, `Services/Security/AccessPermissionService.cs` |

**Kesimpulan yang jujur:** sisi **hak akses sudah ada dan lengkap** — 152 controller HR sudah
memakai `[AccessPermission("<Resource>", "<Action>")]` dan katalognya dibangkitkan mesin. Sisi
**peran belum ada** — tidak satu pun peran fungsional HR punya padanan di Identity hari ini.

**Aturan penandaan.** Setiap peran fungsional yang belum punya padanan peran aplikasi ditandai
**`MAPPING_REQUIRED`**. Penandaan itu **MUST NOT** diselesaikan dengan mengarang nama peran, dan
**MUST NOT** diselesaikan dengan membuat peran baru pada source aplikasi dalam pekerjaan
dokumentasi. Pembuatan peran adalah tindakan administrator pada aplikasi yang berjalan.

### 26.3 `HRD-DEC-033` — Nominal gaji tersembunyi secara bawaan pada daftar lintas pegawai

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup | `HRD-Q-20` |
| Owner | Pemilik teknis dan produk, bersama pemilik keamanan sebagai co-approver |
| Status | **`SECURITY_APPROVED`** sejak bagian 28.1 |
| Disetujui | Pengguna, 2026-08-30; co-sign keamanan oleh project final decision authority, 2026-08-30 |

**Isi keputusan:** `SALARY_AMOUNT_HIDDEN_BY_DEFAULT`.

| Tempat | Perilaku |
| --- | --- |
| **Daftar lintas pegawai** | Nominal gaji **MUST NOT** ditampilkan. Metadata administratif non-nominal — struktur, golongan, mata uang, tanggal berlaku, status persetujuan — boleh ditampilkan |
| **Detail gaji satu pegawai** | Nominal boleh dilihat **hanya** bila pengguna memegang butir hak akses sensitif yang sesuai |
| **Keterlihatan massal — laporan atau ekspor** | **Tidak diberikan pada MVP.** Bila kelak dibutuhkan Payroll Officer atau HR Manager, ia diperlakukan sebagai **butir hak akses sensitif tersendiri** dan memerlukan co-sign keamanan |

**Larangan yang mengikat:** nominal **MUST NOT** terbuka hanya karena pengguna memegang butir
baca umum seperti `ReadAll`. Butir baca umum **tidak** menyiratkan hak membaca nominal gaji orang
lain.

### 26.4 `HRD-DEC-034` — Alur persetujuan bawaan per jenis transaksi

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup | Blocker isi konfigurasi workflow |
| Owner | Pemilik teknis dan produk (`HRD-DEC-015`) |
| Status | `approved` seluruhnya sejak bagian 27.1 — prinsip **dan** isi rantai `T1` s.d. `T8`. Status "menunggu tinjauan" sudah tidak berlaku |
| Disetujui | Pengguna, 2026-08-30 |

**Isi keputusan:** `DEFAULT_WORKFLOW_PER_TRANSACTION_TYPE`, **bukan** `ONE_WORKFLOW_FOR_ALL`.

| Aturan | Bunyi |
| --- | --- |
| Bawaan per jenis transaksi | Setiap jenis transaksi punya definisi alur bawaannya sendiri |
| Belum per unit pada MVP | MVP **tidak** membuat alur berbeda untuk setiap unit rumah sakit |
| Override lewat konfigurasi | Unit dapat menimpa alur lewat master dan konfigurasi **tanpa pengembangan ulang** |
| Bukti, bukan nama menu | Rantai diturunkan dari flow, keputusan yang disetujui, kemampuan workflow yang ada, kebutuhan pemisahan peran, dan risiko transaksi — **MUST NOT** diturunkan dari nama menu |
| Jangan mengarang | Jenis transaksi yang buktinya tidak cukup ditandai `WORKFLOW_CONTENT_DECISION_REQUIRED` dan **MUST NOT** memblokir jenis transaksi lain |

Rantai bawaan usulan ada pada bagian 26.6. **Tidak ada database yang di-seed pada pass ini.**

### 26.5 `HRD-DEC-035` — Batas payroll pada MVP administratif

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup | `HRD-Q-49` **untuk cakupan MVP** |
| Owner | Pemilik teknis dan produk (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-08-30 |

**Isi keputusan.** Orkestrasi putaran payroll **bukan** dependency MVP administratif.

Batas MVP berbunyi **`HR produces payroll-ready HR inputs`** — dan **bukan**
**`HR creates/pays/finalizes payroll run`**.

| Tetap di dalam MVP bila memang sudah siap | Pindah ke `POST-MVP` |
| --- | --- |
| Kesiapan kehadiran untuk payroll | Pembuatan `TrxPayrollRun` |
| Masukan dan kesiapan cuti untuk payroll | Pemajuan status putaran payroll |
| Masukan dan kesiapan lembur untuk payroll | Perhitungan payroll |
| Rekonsiliasi sisi HR | Persetujuan putaran payroll |
| Validasi bahwa data HR siap diserahkan | Serah terima final ke Finance |
| Penyiapan snapshot dan masukan yang memang tanggung jawab HR | — |

**Dua penegasan yang mengikat:**

1. **`Payroll Executed` MUST NOT dianggap sama dengan `Employee Paid`.** Keduanya peristiwa
   berbeda, dimiliki pihak berbeda.
2. **Opsi "HR membuat putaran payroll" TIDAK disetujui sekarang.** Ia tetap sasaran masa depan
   dan hanya sah bila batas dengan Finance disepakati lewat keputusan tersendiri.

**Bukti yang mendasari.** Audit read-only membuktikan `TrxPayrollRun` **hanya pernah dibaca**
(`AsNoTracking`), tidak pernah dibuat maupun dimajukan. Seluruh penulisan `RunStatus` di
repository milik `AttendanceProcessingRun`, entity yang berbeda. Jalur serah terima kehadiran ke
payroll mengandaikan putaran payroll **sudah ada**, dan tidak ada yang membuatnya.

**Akibat bagi Finance.** `HRD-Q-10` dan `HRD-Q-11` tetap `EXTERNAL_OWNER / FINANCE`, tetapi
karena orkestrasi payroll keluar dari jalur kritis MVP, keduanya **MUST NOT** memblokir
Administrasi Kepegawaian, layanan mandiri, kotak masuk persetujuan, kehadiran, cuti, lembur,
penjadwalan, maupun kesiapan payroll sisi HR.

### 26.6 Jenis transaksi dan rantai persetujuan bawaan usulan

**Status bagian ini: DISETUJUI pada bagian 27.2.** Isi rantai tidak lagi berstatus usulan. **Belum di-seed** — menyetujui isi konfigurasi tidak sama dengan mengisi master datanya.

**Kemampuan workflow yang tersedia** — seluruh rantai di bawah hanya memakai kosakata yang memang
sudah ada di source:

| Kosakata | Nilai yang tersedia | Bukti |
| --- | --- | --- |
| `ApproverSourceType` | `RequesterManager`, `ManagerLevel`, `Position`, `OrganizationUnit`, `Role`, `SpecificUser`, `ApprovalMatrix`, `RequesterSelected`, `OrganizationHead`, `DepartmentHead`, `SiteHr`, `CorporateHr`, `PayrollOfficer`, `FinanceOfficer` | `WorkflowValueConstants.ApproverSource` |
| `ApprovalMode` | `Any`, `All`, `Sequential`, `Percentage` | `WorkflowValueConstants.ApprovalMode` |
| Kolom langkah | `StepCode`, `StepName`, `StepOrder`, `ApprovalMode`, `ApproverSourceType`, `ReminderAfterHours`, `EscalationAfterHours` | `MstWorkflowStep` |

**Bukti wiring workflow per jenis transaksi:**

| Entity transaksi | `WorkflowDefinitionId` | `WorkflowInstanceId` | Kesiapan |
| --- | :---: | :---: | --- |
| `WfpLeaveRequest` | Ada | Ada | Siap |
| `WfpOvertimeRequest` | Ada | Ada | Siap |
| `HrdAttendanceCorrectionRequest` | Ada | Ada | Siap |
| `WfpShiftSwapRequest` | Ada | Ada | Siap |
| `WfpScheduleChangeRequest` | Ada | Ada | Siap |
| `TrxResignationRequest` | Ada | Ada | Siap |
| `TrxEmployeeProfileChangeRequest` | Ada | **Tidak ada** | Sebagian — memakai kosakata status sendiri |

#### T1 — Permohonan cuti

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai pemilik data |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Penyetuju tingkat 2 | **Tidak dipakai pada bawaan.** Ditambahkan lewat konfigurasi bila kebijakan unit menuntut |
| Verifikasi HR | Tidak dipakai pada bawaan |
| Tindakan domain | Cuti `Approved` → pelaksanaan berjalan → saldo terpotong → hari kehadiran ditandai cuti |
| Bukti | Wiring workflow lengkap; kotak masuk generik terbukti melayani cuti |
| Cukup untuk disetujui? | **Ya** |

#### T2 — Permohonan lembur

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai, atau atasan atas nama unit |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Penyetuju tingkat 2 | Tidak dipakai pada bawaan |
| Verifikasi HR | **Dipakai** — verifikasi realisasi oleh HR sebelum diteruskan ke payroll, `SiteHr` |
| Tindakan domain | `ApprovedForWork` → dikerjakan → realisasi dibentuk dari kehadiran → `Verified` → siap payroll |
| Bukti | Wiring lengkap; realisasi terbukti dibuktikan data kehadiran |
| Cukup untuk disetujui? | **Ya** |

#### T3 — Koreksi kehadiran

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai pemilik data; **atau** HR atas nama pegawai sesuai `HRD-DEC-028` |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Verifikasi HR | **Dipakai** — penerapan koreksi oleh HR, butir `AttendanceCorrection : Apply` |
| Tindakan domain | `Approved`/`PartiallyApproved` → `Applied` → kehadiran dihitung ulang → pengecualian `Corrected` lalu `Closed` |
| Pemisahan peran | Bila HR mengajukan atas nama pegawai, **penyetuju tetap atasan pegawai**, bukan HR yang mengajukan |
| Bukti | Wiring lengkap; `HRD-DEC-028` sudah disetujui |
| Cukup untuk disetujui? | **Ya** |

#### T4 — Tukar shift

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai pemohon |
| Persetujuan pendahulu | **Rekan yang diminta** — bukan langkah workflow, melainkan gerbang domain `TargetAccepted` |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Tindakan domain | `Approved` → kedua jadwal bertukar dalam satu tindakan, utuh atau tidak sama sekali |
| Bukti | Wiring lengkap; kosakata `PendingTarget`/`TargetAccepted` terbukti ada |
| Cukup untuk disetujui? | **Ya** |

#### T5 — Ubah jadwal

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Tindakan domain | `Approved` → pemeriksaan bentrok → `Applied` |
| Batas | Penerapan ditolak bila menyentuh periode kehadiran yang sudah ditutup — `HRD-DEC-027` |
| Bukti | Wiring lengkap |
| Cukup untuk disetujui? | **Ya** |

#### T6 — Perubahan data pegawai

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai |
| Penyetuju tingkat 1 | **Verifikasi HR** — `SiteHr`, mode `Any`. Atasan tidak dipakai karena yang diverifikasi adalah bukti dokumen, bukan kebutuhan operasional unit |
| Tindakan domain | `Approved` → `Applied` → data berubah sejak tanggal berlaku |
| Catatan kesiapan | Punya `WorkflowDefinitionId` tetapi **tidak punya** `WorkflowInstanceId`, dan memakai kosakata status sendiri. Menyambungkannya ke mesin generik adalah pekerjaan implementasi, bukan keputusan baru |
| Cukup untuk disetujui? | **Ya untuk rantainya.** Penyambungan ke mesin generik dicatat sebagai `IMPLEMENTATION_WORK` |

#### T7 — Pengunduran diri

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | Pegawai |
| Penyetuju tingkat 1 | Atasan langsung — `RequesterManager`, mode `Any` |
| Penyetuju tingkat 2 | **Dipakai** — `SiteHr`, karena pengunduran diri menutup hak dan kewajiban pegawai |
| Finalisasi | HR menutup setelah serah terima dan hak tuntas → `HandoffCompleted` |
| Bukti | Wiring lengkap |
| Cukup untuk disetujui? | **Ya** |

#### T8 — Perubahan penempatan dan remunerasi — **jenis transaksi baru**

`HRD-DEC-031` menuntut persetujuan wajib beserta pemisahan peran untuk gaji, penempatan
organisasi, penempatan jabatan, dan penetapan atasan. **Keempatnya belum punya jenis transaksi
workflow sama sekali**, sehingga keputusan itu melahirkan jenis transaksi **kedelapan** yang
sebelumnya tidak termasuk dalam tujuh jenis transaksi.

| Aspek | Isi |
| --- | --- |
| Pemrakarsa | HR Admin |
| Penyetuju tingkat 1 | **HR Manager** — `Role` atau `CorporateHr`, mode `Any`. **MUST** berbeda dari pemrakarsa |
| Eskalasi | Bila unit hanya punya satu petugas, eskalasi ke otoritas di atasnya. **Tidak pernah** menjadi swa-setuju |
| Tindakan domain | `Approved` → penempatan berlaku sejak tanggal berlaku |
| Kesiapan | **Belum ada wiring apa pun.** Perlu kolom persetujuan pada tiga entity penempatan, gerbang efektivitas pada keempatnya, dan wiring workflow |
| Cukup untuk disetujui? | **Sudah disetujui** pada bagian 27.2. `HRD-Q-54` ditutup `HRD-DEC-036`: **empat definisi terpisah** dengan pola awal yang sama |

### 26.7 Pertanyaan baru dari pass ini

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-54` | Apakah gaji, penempatan organisasi, penempatan jabatan, dan penetapan atasan memakai **satu** definisi alur persetujuan bersama, atau **empat** definisi terpisah dengan penyetuju berbeda? | Pemilik produk | Isi konfigurasi `T8` saja. **Tidak** memblokir T1–T7 |

### 26.8 Ringkasan penutupan

| ID | Ditutup oleh | Status akhir |
| --- | --- | --- |
| `HRD-Q-19` | `HRD-DEC-031` | `resolved` |
| `HRD-Q-33` | `HRD-DEC-032` | `resolved` untuk baseline; pemetaan ke peran Identity `MAPPING_REQUIRED`, menunggu co-sign keamanan |
| `HRD-Q-20` | `HRD-DEC-033` | `resolved`, menunggu co-sign keamanan |
| Isi konfigurasi workflow | `HRD-DEC-034` | `resolved` untuk prinsip; isi rantai menunggu tinjauan pengguna |
| `HRD-Q-49` | `HRD-DEC-035` | `resolved` untuk cakupan MVP. Sasaran masa depan tetap terbuka dan memerlukan keputusan tersendiri |

### 26.9 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `11`; bagian 26 ditambahkan; `HRD-DEC-031` s.d. `HRD-DEC-035` dan `HRD-Q-54` dicatat |
| `blueprint-manifest.md` | Revisi naik ke `6`; `contract_versions` naik ke `v2` |
| `MODULE-STATUS.md` | Status blocker dan langkah berikutnya disinkronkan |
| `02-backend-architecture.md` | Bagian 7.1 menambahkan empat entity penempatan dan remunerasi |
| `03-frontend-architecture.md` | Penyamaran nominal gaji dan baseline peran |
| `04-prd-to-mvp.md` | `FR-HRD-012` diperbaiki; `EPIC HRD-09` dipindah ke `POST-MVP`; gelombang disesuaikan |
| `data/data-dictionary.md` | Empat entity penempatan dan remunerasi menjadi `Diperbarui` |
| `contracts/permission-audit-matrix.md` | Peta peran, pemisahan peran, keterlihatan nominal gaji |
| `contracts/validation-matrix.md` | Aturan penolakan swa-setuju dan penyamaran nominal |
| `contracts/state-transition-matrix.md` | Perpindahan status persetujuan penempatan dan remunerasi |
| `contracts/api-contract.md` | Grup payroll ditandai `POST-MVP`; semantik endpoint persetujuan gaji |
| `contracts/integration-contract.md` | Batas Finance keluar dari jalur kritis MVP |
| `testing/acceptance-test-matrix.md` | Skenario pemisahan peran, penyamaran nominal, batas payroll |

**Tidak ada file source, migration, entity, controller, database, maupun frontend yang diubah pada
pass ini. Tidak ada database yang di-seed.**

---

## 27. PHASE 3.1 — Workflow Chain Approval dan Penutupan `HRD-Q-54`, 30 Agustus 2026

Pass ini menutup dua hal yang tertinggal dari bagian 26: isi rantai persetujuan yang sebelumnya
berstatus usulan, dan `HRD-Q-54`.

**Batas pass ini:** dokumentasi dan penutupan keputusan saja. **Tidak ada database yang di-seed.**
Menyetujui isi konfigurasi alur **tidak** sama dengan mengisi master datanya.

### 27.1 `HRD-DEC-034` diperbarui — isi rantai tidak lagi berstatus usulan

| Field | Isi |
| --- | --- |
| Jenis | Decision — pembaruan status, bukan keputusan baru |
| Status sebelumnya | `approved` untuk prinsip; isi rantai **usulan**, menunggu tinjauan |
| Status sekarang | **`approved` seluruhnya** — prinsip dan isi rantai `T1` s.d. `T8` |
| Owner | Pemilik teknis dan produk (`HRD-DEC-015`) |
| Disetujui | Pengguna, 2026-08-30 |

**Tiga lapisan yang MUST tetap dapat dibedakan.** Menyamakannya adalah cara paling cepat membuat
orang menyangka sesuatu sudah berjalan padahal belum:

| Lapisan | Artinya | Keadaan sekarang |
| --- | --- | --- |
| **Konfigurasi alur bawaan yang disetujui** | Rantai `T1` s.d. `T8` pada bagian 27.2 | **Disetujui.** Ini kesepakatan bisnis, bukan data |
| **Konfigurasi khusus unit** | Unit menimpa rantai bawaan lewat master dan konfigurasi | **Boleh berubah kemudian, tanpa pengembangan ulang.** Tidak dirancang pada MVP |
| **Wiring implementasi** | Kode dan data yang membuat rantai itu benar-benar berjalan | **Belum tersedia** untuk sebagian besar. Ini `IMPLEMENTATION_WORK` |

**Penegasan yang mengikat:** persetujuan atas isi rantai **MUST NOT** dibaca sebagai
"master data sudah terisi". Pengisian `MstWorkflowDefinition` dan `MstWorkflowStep` tetap
pekerjaan tersendiri yang dijadwalkan pada `MVP-0`, dan **tidak** dikerjakan pada pass ini.

### 27.2 Rantai persetujuan bawaan yang disetujui

Seluruh rantai memakai `ApprovalMode` `Any` pada setiap langkah kecuali dinyatakan lain.

| ID | Transaksi | Pemrakarsa | Langkah 1 | Langkah 2 | Finalisasi | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `T1` | Permohonan cuti | Pegawai | `RequesterManager` | — | Penyelesaian domain | **`APPROVED`** |
| `T2` | Permohonan lembur | Pegawai atau atasan berwenang | `RequesterManager` | `SiteHr` — verifikasi | Kelanjutan domain | **`APPROVED`** |
| `T3` | Koreksi kehadiran | Pegawai, atau HR atas nama pegawai (`HRD-DEC-028`) | `RequesterManager` **milik pegawai yang datanya dikoreksi** | — | HR menerapkan | **`APPROVED`** |
| `T4` | Tukar shift | Pegawai pemohon | Penerimaan rekan — **gerbang domain** | `RequesterManager` | Efek jadwal | **`APPROVED`** |
| `T5` | Ubah jadwal | Pegawai | `RequesterManager` | — | Efek jadwal | **`APPROVED`** |
| `T6` | Perubahan data pegawai | Pegawai | `SiteHr` — verifikasi | — | Penerapan perubahan | **`APPROVED`** |
| `T7` | Pengunduran diri | Pegawai | `RequesterManager` | `SiteHr` | HR menutup, serah terima selesai | **`APPROVED`** |
| `T8` | Perubahan penempatan dan remunerasi | HR Admin | `HR Manager` / `CorporateHr` | — | Efektivitas | **`APPROVED`** — empat definisi terpisah, lihat 27.3 |

**Catatan yang mengikat per rantai:**

| ID | Catatan |
| --- | --- |
| `T1` | Verifikasi HR **tidak** wajib ditambahkan sebagai bawaan untuk cuti biasa. Unit boleh menambahkannya lewat konfigurasi kemudian |
| `T2` | Persetujuan atasan dan verifikasi HR adalah **dua tanggung jawab berbeda** dan **MUST NOT** digabung menjadi satu langkah |
| `T3` | Bila HR mengajukan atas nama pegawai, **HR pemrakarsa MUST NOT menggantikan atasan sebagai penyetuju**, dan **MUST NOT** mengubah rantai persetujuan hanya karena permohonan dibuat atas nama |
| `T4` | Penerimaan rekan adalah **gerbang domain**, **bukan** pengganti persetujuan atasan. Keduanya tetap harus terjadi |
| `T5` | Bawaan MVP. Unit boleh menimpanya lewat konfigurasi kemudian |
| `T6` | Persetujuan atasan **bukan** syarat bawaan, karena yang diverifikasi adalah bukti dokumen administrasi, bukan kebutuhan operasional unit |
| `T7` | Integrasi offboarding ke pihak luar yang belum punya kontrak tetap mengikuti blocker masing-masing, dan **MUST NOT** membuat alur administratif pengunduran diri menjadi tidak dapat direncanakan |
| `T8` | Invariant `APPROVER_MUST_DIFFER_FROM_CREATOR` berlaku mutlak. Bila pemrakarsa dan calon penyetuju adalah pengguna yang sama, alur **MUST** diselesaikan ke penyetuju tingkat lebih tinggi yang berwenang sesuai konfigurasi — **MUST NOT** menjadi swa-setuju |

### 27.3 `HRD-DEC-036` — Empat definisi alur terpisah untuk penempatan dan remunerasi

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup | `HRD-Q-54` |
| Owner | Pemilik teknis dan produk (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-08-30 |

**Isi keputusan:** `FOUR_SEPARATE_WORKFLOW_DEFINITIONS_WITH_SHARED_INITIAL_PATTERN`.

**Satu definisi alur bersama untuk keempat proses MUST NOT dibuat.**

Empat konfigurasi sasaran yang terpisah:

| # | Jenis transaksi | Entity | Identitas definisi alur |
| --- | --- | --- | --- |
| 1 | Perubahan penetapan gaji | `WfpSalaryAssignment` | Sendiri |
| 2 | Perubahan penempatan organisasi | `WfpOrganizationAssignment` | Sendiri |
| 3 | Perubahan penempatan jabatan | `WfpPositionAssignment` | Sendiri |
| 4 | Perubahan penetapan atasan | `WfpManagerAssignment` | Sendiri |

Masing-masing memiliki:

| Yang dimiliki sendiri | Alasannya |
| --- | --- |
| Identitas definisi alur | Agar dapat dirujuk dan diaudit terpisah |
| Jenis transaksi sendiri | Agar kotak masuk dapat membedakan keempatnya |
| Siklus versi dan konfigurasi sendiri | Agar perubahan kebijakan satu proses tidak menyeret tiga proses lain |
| Jejak hak akses dan audit sendiri | Agar dapat dijawab siapa menyetujui perubahan **yang mana** |

**Untuk MVP, keempatnya boleh memakai pola persetujuan awal yang sama:**

```text
HR Admin  →  HR Manager / CorporateHr        dengan  approver != creator
```

**Alasan desain, ditulis supaya tidak diusulkan ulang.** Keempat transaksi punya risiko,
kebijakan, perilaku tanggal berlaku, dan kemungkinan rantai persetujuan yang **dapat berbeda di
masa depan**. Perubahan kebijakan penetapan gaji **MUST NOT** otomatis mengubah penempatan
organisasi, jabatan, maupun penetapan atasan. Menyatukannya sekarang menghemat sedikit
konfigurasi hari ini, lalu memaksa pemisahan yang mahal begitu salah satunya berubah.

**Yang boleh dipakai ulang, dan yang tidak:**

| Boleh | Tidak boleh |
| --- | --- |
| Menggunakan ulang konfigurasi langkah atau template bila mesin workflow generik memang memungkinkannya tanpa membuat definisi yang sama | Membuat **satu definisi transaksi bisnis** untuk keempat proses |
| Menggunakan ulang infrastruktur workflow bersama bila memang generik | Menyimpulkan bahwa pola awal yang sama berarti definisi yang sama |

### 27.4 Akibat terhadap cakupan `EPIC HRD-02` — dicatat, tidak disembunyikan

`HRD-DEC-031` memperbesar cakupan implementasi secara material, dan `HRD-DEC-036` menegaskan
bahwa pekerjaannya **tidak** dapat diselesaikan sebagai satu potong.

**Keadaan hari ini:** tiga entity penempatan tidak punya kolom persetujuan, endpoint persetujuan,
maupun wiring workflow sama sekali. Entity gaji punya kolom dan endpoint, tetapi tanpa gerbang
efektivitas dan tanpa pemisahan peran.

**Catatan untuk perencanaan delivery kelak — bukan perencanaan itu sendiri:**

| Aturan | Bunyi |
| --- | --- |
| Jangan satu task besar | Pekerjaan ini **MUST NOT** direncanakan sebagai satu task tunggal |
| Pisahkan per transaksi bisnis | Sekurang-kurangnya empat: Persetujuan Penetapan Gaji, Persetujuan Penempatan Organisasi, Persetujuan Penempatan Jabatan, Persetujuan Penetapan Atasan |
| Infrastruktur bersama hanya bila memang generik | Penggunaan ulang infrastruktur workflow sah **hanya** bila ia benar-benar generik, bukan dipaksakan agar terlihat hemat |
| Dua penjaga ikut direncanakan | Gerbang efektivitas dan pemisahan peran **MUST** direncanakan bersama penambahan kolomnya, bukan sesudahnya |

Perencanaan delivery **tidak** dijalankan pada pass ini.

### 27.5 Ringkasan penutupan

| ID | Ditutup oleh | Status akhir |
| --- | --- | --- |
| `HRD-Q-54` | `HRD-DEC-036` | `resolved` |
| Isi rantai `T1` s.d. `T8` | `HRD-DEC-034` diperbarui | `approved` — tidak lagi berstatus usulan |

### 27.6 Yang masih terbuka setelah pass ini

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-DEC-032` | Baseline peran fungsional dan pemetaannya | Keamanan sebagai co-approver | Approval `contracts/permission-audit-matrix.md` dan `03-frontend-architecture.md` |
| `HRD-DEC-033` | Keterlihatan nominal gaji | Keamanan sebagai co-approver | Sama |

Paket tinjauan untuk keduanya disiapkan pada
[`evidence/02-security-review-packet.md`](./evidence/02-security-review-packet.md) supaya
keamanan tidak perlu membaca seluruh blueprint HR.

### 27.7 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `12`; bagian 27 ditambahkan; `HRD-DEC-036` dicatat; `HRD-DEC-034` diperbarui |
| `blueprint-manifest.md` | Revisi naik ke `7`; `HRD-DEC-036` masuk keputusan mengikat |
| `MODULE-STATUS.md` | Status blocker dan langkah berikutnya disinkronkan |
| `evidence/02-security-review-packet.md` | **Baru.** Paket tinjauan keamanan untuk `HRD-DEC-032` dan `HRD-DEC-033` |
| `contracts/state-transition-matrix.md` | Empat jenis transaksi `T8` dipisahkan |
| `contracts/permission-audit-matrix.md` | Butir hak akses `: Approve` dipisah per entity |
| `contracts/validation-matrix.md` | Aturan penyelesaian penyetuju saat pemrakarsa sama dengan calon penyetuju |
| `04-prd-to-mvp.md` | `EPIC HRD-02` memuat empat transaksi `T8` terpisah |
| `testing/acceptance-test-matrix.md` | Skenario per transaksi `T8` |

**Tidak ada file source, migration, entity, controller, database, maupun frontend yang diubah pada
pass ini. Tidak ada database yang di-seed.**

---

## 28. PHASE 3.2 — Security Decision Ingestion, 30 Agustus 2026

Pass ini mencatat keputusan keamanan yang diberikan **otoritas keputusan final proyek Quilvian**
secara eksplisit dalam percakapan. Otoritas itu mencakup product ownership, technical ownership,
application security, kebijakan identity dan otorisasi, serta kebijakan akses data sensitif.

**Cara otoritas ini dicatat.** Governance blueprint tidak menyediakan field nama orang, dan
dokumen ini **tidak mengarang nama siapa pun**. Yang dicatat adalah perannya:
`Project final decision authority — Security`, sebagaimana dinyatakan pemberi keputusan sendiri.

**Batas pass ini:** dokumentasi dan pencatatan keputusan saja. Tidak ada source aplikasi,
migration, database, seed, maupun frontend yang diubah. Seluruh butir target keamanan di bawah
adalah **kontrak sasaran**, bukan perilaku yang sudah berjalan.

### 28.1 Co-sign keamanan atas `HRD-DEC-032` dan `HRD-DEC-033`

| Keputusan | Status sebelumnya | Status sekarang | Pemberi |
| --- | --- | --- | --- |
| `HRD-DEC-032` — baseline peran fungsional | `OWNER_DECIDED_PENDING_SECURITY_COSIGN` | **`SECURITY_APPROVED`** | Project final decision authority — Security, 2026-08-30 |
| `HRD-DEC-033` — keterlihatan nominal gaji | `OWNER_DECIDED_PENDING_SECURITY_COSIGN` | **`SECURITY_APPROVED`** | Sama |
| Audit pembacaan gaji sensitif | Pertanyaan terbuka pada paket tinjauan bagian B.5 nomor 6 | **`APPROVED — AUDIT REQUIRED`** | Sama |

**Ketentuan yang menyertai persetujuan `HRD-DEC-032`:**

| Ketentuan | Bunyi |
| --- | --- |
| Peran fungsional tetap menjadi model otorisasi HR | Employee, Supervisor/Manager, HR Admin, HR Manager, Payroll Officer, Scheduling Lead, Auditor |
| Pemetaan ke peran Identity tetap lewat konfigurasi runtime | Dikerjakan administrator, bukan diketik ke source |
| `MAPPING_REQUIRED` **bukan** alasan mengarang peran | Peran **MUST NOT** dibuat di source aplikasi hanya agar status itu tertutup |
| `SuperAdmin` **MUST NOT** dipakai sebagai pengganti peran HR pada operasi normal | Ia tetap otoritas administratif dan darurat sesuai perilaku platform yang sudah ada |

### 28.2 `HRD-DEC-037` — Kewenangan konfigurasi kebijakan gaji

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Owner | Project final decision authority — Security |
| Status | `approved` |
| Disetujui | 2026-08-30 |

**Isi keputusan.** Hanya **`HR Manager`** yang boleh mengetahui, membaca, dan mengubah kebijakan
gaji beserta master gaji.

**Faktor penentu gaji yang sah:**

1. Golongan
2. Level
3. Status kerja
4. ~~Masa studi~~ → **Jenjang Pendidikan / Education Level** (`HRD-DEC-041`)
5. **Masa Kerja / Tenure** (`HRD-DEC-042`) — dimensi tersendiri, ditambahkan pada bagian 29

**Larangan yang mengikat:** faktor gaji **MUST NOT** ditambah sendiri oleh perancang maupun
implementer. Faktor baru hanya sah bila masuk lewat keputusan bisnis yang disetujui.

**Syarat konfigurasi kebijakan gaji:**

| Syarat | Bunyi |
| --- | --- |
| Berversi | Setiap perubahan menghasilkan versi baru |
| Bertanggal berlaku | Setiap versi punya tanggal mulai berlaku |
| Dapat diaudit | Perubahan meninggalkan jejak siapa, kapan, versi sebelum, versi sesudah, dan tanggal berlaku |
| Riwayat tidak dihapus | Aturan lama **MUST NOT** dihapus hanya karena master gaji berubah |

#### 28.2.1 Ketidaksesuaian istilah "masa studi" — dicatat, tidak diputuskan sendiri

Keputusan memerintahkan: bila istilah "masa studi" punya padanan berbeda di source atau master
data, **catat ketidaksesuaiannya untuk ditinjau, dan jangan mengganti keputusan tanpa bukti.**

**Hasil penelusuran read-only pada `e0ee42c`:**

| Faktor | Padanan di source | Bukti |
| --- | --- | --- |
| Golongan | `MstSalaryGrade.EmployeeGradeId`, `MstSalaryStructure.EmployeeCategoryId` | `MasterData/PayrollAndBenefit/Models/MstSalaryGrade.cs` |
| Level | `MstSalaryGrade.GradeLevel` | Sama |
| Status kerja | `MstSalaryStructure.EmploymentTypeId`, `EmployeeCategoryId` | `MstSalaryStructure.cs` |
| **Masa studi** | **Tidak ditemukan padanannya sebagai faktor gaji** | — |

**Yang ada di source, dan mengapa keduanya belum tentu yang dimaksud:**

| Kandidat | Bentuknya | Mengapa belum tentu cocok |
| --- | --- | --- |
| **Masa kerja** — lama bekerja | `JoinDate` dipakai 48 kali; `MstSalaryGrade.AnnualIncrementPercentage` berbentuk kenaikan tahunan | Berbentuk seperti faktor gaji berbasis lama bekerja, tetapi namanya **bukan** "masa studi" |
| **Jenjang pendidikan** | `WfpEducation.EducationLevel`, `GraduationYear`, `IsHighestEducation` | Ada sebagai **riwayat pendidikan pegawai**, tetapi **tidak** dipakai sebagai faktor gaji di mana pun |

**Kesimpulan yang jujur:** ketiga faktor pertama punya padanan yang jelas; faktor keempat tidak.
Ada dua pembacaan yang sama masuk akal — "masa studi" berarti **masa kerja**, atau berarti
**jenjang pendidikan**. Keduanya menghasilkan perhitungan gaji yang berbeda.

**Keputusan tidak diubah dan tidak ditafsirkan.** Ketidaksesuaian dicatat sebagai `HRD-Q-55`
untuk ditinjau pemilik. Sampai dijawab, faktor keempat **MUST NOT** diturunkan menjadi kolom,
aturan perhitungan, maupun task implementasi.

### 28.3 `HRD-DEC-038` — Kepemilikan slip gaji dan otentikasi bertingkat

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Owner | Project final decision authority — Security |
| Status | `approved` sebagai **kontrak sasaran**; **belum diimplementasikan** |
| Disetujui | 2026-08-30 |

#### 28.3.1 Kepemilikan slip gaji

Setiap pegawai hanya boleh melihat slip gaji **miliknya sendiri**.

**Backend MUST menurunkan kepemilikan dari rantai berikut**, bukan dari apa pun yang dikirim
layar:

```text
pengguna yang terautentikasi  →  profil workforce  →  pemilik slip gaji
```

| Larangan | Sebabnya |
| --- | --- |
| Pengenal pegawai atau profil workforce dari frontend **MUST NOT** dipercaya sebagai bukti otorisasi | Pengenal dapat ditebak maupun diketahui; ia bukan bukti hak |
| Permintaan atas slip gaji pegawai lain **MUST** ditolak | Walaupun pengenalnya benar dan diketahui pemohon |

#### 28.3.2 Otentikasi bertingkat sebelum gaji ditampilkan

Sebelum data gaji atau slip gaji ditampilkan kepada pegawai, pegawai **wajib** melakukan
**`REAUTHENTICATION`** memakai kata sandi yang sama dengan akun yang sedang masuk.

Alur sasaran:

```text
sesi terautentikasi
  → membuka Gaji / Slip Gaji
  → konfirmasi kata sandi
  → backend memverifikasi lewat mekanisme Identity canonical
  → menerbitkan otorisasi gaji sensitif berumur pendek
  → endpoint gaji dapat diakses
```

**Kata sandi MUST NOT disimpan pada:** `localStorage`, `sessionStorage`, state frontend yang
dipersistkan, persistensi Redux, basis data tambahan, log, maupun analytics.

**Larangan yang mudah dilanggar tanpa sadar:** **jangan** membuat pemverifikasi kata sandi baru
untuk HR. Gunakan infrastruktur otentikasi dan verifikasi kata sandi Identity yang canonical.
Membuat pemverifikasi kedua berarti membuat permukaan serangan kedua yang tidak ikut dirawat.

#### 28.3.3 Sesi gaji sensitif

Setelah kata sandi terverifikasi, terbitkan otorisasi bernama **`SALARY_SENSITIVE_SESSION`** atau
padanan canonical.

| Aspek | Sasaran |
| --- | --- |
| Masa berlaku bawaan | **5 menit** |
| Setelah kedaluwarsa | Konfirmasi kata sandi diperlukan lagi sebelum data gaji dapat dibaca |

**Otorisasi sensitif juga menjadi tidak berlaku ketika:** pengguna keluar; sesi otentikasi utama
tidak lagi sah; akun dinonaktifkan; keadaan kata sandi atau keamanan akun berubah.

**Jangan diimplementasikan sekarang.** Ini kontrak keamanan sasaran.

### 28.4 `HRD-DEC-039` — Audit pembacaan gaji sensitif

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Owner | Project final decision authority — Security |
| Status | `approved` sebagai kontrak sasaran |
| Disetujui | 2026-08-30 |

**Isi keputusan.** Pembacaan data gaji dan slip gaji ditetapkan sebagai **pengecualian** terhadap
konvensi project yang tidak mencatat permintaan `GET`.

Aturan yang berlaku: **`SENSITIVE_GET_MUST_BE_AUDITED`**.

**Kejadian yang wajib meninggalkan jejak audit, sekurang-kurangnya:**

| # | Kejadian |
| ---: | --- |
| 1 | Nominal gaji dilihat |
| 2 | Daftar slip gaji dibuka setelah otentikasi bertingkat |
| 3 | Detail slip gaji dilihat |
| 4 | Slip gaji diunduh |
| 5 | Detail gaji administratif yang sensitif dilihat |
| 6 | Percobaan yang ditolak terhadap gaji milik pegawai lain |
| 7 | Otentikasi bertingkat yang gagal, sesuai kebijakan pencatatan keamanan |

**Isi catatan audit yang diperbolehkan:**

| Boleh dicatat | |
| --- | --- |
| `UserId` pelaku | Pengenal periode payroll |
| `WorkforceProfileId` pelaku bila tersedia | Aksi |
| Pengenal record slip gaji atau gaji yang dituju | Waktu |
| Berhasil atau gagal | IP, perangkat, atau user-agent bila infrastruktur mendukung |
| Pengenal korelasi | |

**Isi yang MUST NOT dicatat:**

kata sandi; **nominal gaji**; nomor rekening bank; nomor pajak; seluruh isi response sensitif;
token otentikasi.

**Perhatikan baris kedua.** Catatan audit mencatat **bahwa** nominal dibaca, **bukan** nominalnya.
Mencatat nominalnya akan memindahkan kebocoran dari response ke log — tempat yang justru lebih
lama disimpan dan lebih luas jangkauan bacanya.

### 28.5 `HRD-DEC-040` — Perlindungan data pada HTTP dan sisi klien

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Owner | Project final decision authority — Security |
| Status | `approved` sebagai kontrak sasaran; **belum diimplementasikan** |
| Disetujui | 2026-08-30 |

#### 28.5.1 Response dan penyimpanan di sisi klien

| Aturan | Bunyi |
| --- | --- |
| Response gaji dan slip gaji sensitif | Dirancang dengan `Cache-Control: no-store` atau padanan canonical |
| Frontend **MUST NOT** menyimpan response gaji sensitif pada | Redux yang dipersistkan; `localStorage`; cache peramban berumur panjang; payload analytics |

#### 28.5.2 Unduhan slip gaji

| Aturan | Bunyi |
| --- | --- |
| Berkas slip gaji **MUST NOT** bergantung pada URL statis publik yang dapat ditebak | — |
| Unduhan **MUST** melewati endpoint terautentikasi yang memeriksa tiga hal | Otentikasi; kepemilikan pegawai **atau** hak akses administratif sensitif; keadaan otentikasi bertingkat gaji yang masih berlaku |
| Response unduhan | Memakai perlindungan `no-store` yang sesuai |

**Jangan diimplementasikan sekarang.** Ini kebutuhan keamanan sasaran.

#### 28.5.3 Audit konfigurasi gaji

Setiap perubahan kebijakan gaji atau master gaji **MUST** punya jejak audit berisi: siapa; kapan;
rujukan versi sebelumnya; rujukan versi baru; tanggal berlaku.

Aturan historis **MUST NOT** dihapus hanya karena master gaji berubah.

### 28.6 Penegasan pemisahan peran

Persetujuan keamanan ini **tidak** menghapus `HRD-DEC-031` maupun `HRD-DEC-036`.

`APPROVER_MUST_DIFFER_FROM_CREATOR` tetap berlaku penuh untuk penetapan gaji dan seluruh
transaksi penempatan serta remunerasi pada `T8`.

**Termasuk ketika HR Manager sendiri yang menjadi pembuat.** HR Manager yang membuat sebuah
penetapan sensitif **MUST NOT** menyetujui penetapannya sendiri; alur diselesaikan ke penyetuju
berbeda yang berwenang, atau dieskalasi sesuai alur yang disetujui.

Ini penting karena `HRD-DEC-037` menjadikan HR Manager satu-satunya pemegang kewenangan
konfigurasi kebijakan gaji. Tanpa penegasan ini, peran yang sama berpotensi memegang kewenangan
membuat dan menyetujui sekaligus.

### 28.7 Akibat terhadap layanan mandiri pegawai

`MyPayslip : Read` — atau padanan canonical — dipegang pegawai, tetapi otorisasinya menuntut
**dua gerbang sekaligus**:

| # | Gerbang | Artinya |
| ---: | --- | --- |
| 1 | Kepemilikan sumber daya | Slip gaji itu memang miliknya, diturunkan backend dari pengguna yang masuk |
| 2 | Otentikasi bertingkat gaji yang masih berlaku | `SALARY_SENSITIVE_SESSION` belum kedaluwarsa |

Memegang butir hak akses saja **tidak cukup**. Gerbang pertama menahan pegawai membaca slip orang
lain; gerbang kedua menahan layar yang tertinggal terbuka menampilkan gaji kepada siapa pun yang
kebetulan lewat.

### 28.8 Keterlihatan massal tetap di luar MVP

| Aspek | Keadaan |
| --- | --- |
| Akses nominal gaji secara massal | **`NOT AVAILABLE`** pada MVP administratif |
| `ViewAmountBulk` dan ekspor gaji sensitif | **Belum diberikan kepada siapa pun** |

Bila kelak dibutuhkan, ia memerlukan **seluruh** hal berikut: butir hak akses eksplisit; tinjauan
keamanan tersendiri; kejadian audit; dan keputusan serta kontrak baru. Ia **MUST NOT** diturunkan
dari persetujuan ini.

### 28.9 Pertanyaan baru dari pass ini

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-55` | Istilah **"masa studi"** sebagai faktor penentu gaji tidak punya padanan di source. Apakah yang dimaksud **masa kerja** — lama bekerja, berbasis `JoinDate` dan sejalan dengan `AnnualIncrementPercentage` — atau **jenjang pendidikan** — `WfpEducation.EducationLevel`? Ketiga faktor lain sudah punya padanan yang jelas | Pemilik produk | **Hanya** penurunan faktor keempat menjadi kolom dan aturan perhitungan. **Tidak** memblokir tiga faktor lain, dan **tidak** memblokir MVP administratif |

### 28.10 Ringkasan penutupan

| ID | Hasil |
| --- | --- |
| `HRD-DEC-032` | **`SECURITY_APPROVED`** |
| `HRD-DEC-033` | **`SECURITY_APPROVED`** |
| Audit pembacaan gaji sensitif | **`APPROVED — AUDIT REQUIRED`**, dicatat sebagai `HRD-DEC-039` |
| `HRD-DEC-037` s.d. `HRD-DEC-040` | `approved` sebagai kontrak sasaran, belum diimplementasikan |
| `HRD-Q-55` | **Terbuka pada pass itu.** Ditutup kemudian oleh `HRD-DEC-041` dan `HRD-DEC-042` pada bagian 29 |

### 28.11 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `13`; bagian 28 ditambahkan; `HRD-DEC-037` s.d. `HRD-DEC-040` dan `HRD-Q-55` dicatat |
| `blueprint-manifest.md` | Revisi naik ke `8`; `contract_versions` naik ke `v3` |
| `MODULE-STATUS.md` | Blocker keamanan ditutup; langkah berikutnya disinkronkan |
| `evidence/02-security-review-packet.md` | Hasil keputusan keamanan dicatat |
| `contracts/permission-audit-matrix.md` | Kewenangan kebijakan gaji, dua gerbang layanan mandiri, audit `GET` sensitif |
| `contracts/api-contract.md` | Otentikasi bertingkat, `no-store`, endpoint unduhan slip gaji |
| `contracts/validation-matrix.md` | Penolakan slip gaji milik orang lain dan sesi sensitif kedaluwarsa |
| `contracts/state-transition-matrix.md` | Siklus `SALARY_SENSITIVE_SESSION` |
| `02-backend-architecture.md` | Kewenangan konfigurasi kebijakan gaji dan sesi sensitif |
| `03-frontend-architecture.md` | Larangan persistensi dan alur konfirmasi kata sandi |
| `04-prd-to-mvp.md` | Requirement keamanan gaji dan skenario UAT |
| `data/data-dictionary.md` | Catatan versi dan tanggal berlaku master gaji |
| `testing/acceptance-test-matrix.md` | Skenario kepemilikan, bertingkat, audit, dan cache |

**Tidak ada file source, migration, entity, controller, database, seed, maupun frontend yang
diubah pada pass ini.**

---

## 29. PHASE 3.3 — Klarifikasi Kebijakan Gaji, 30 Agustus 2026

Pass ini menutup `HRD-Q-55` dan menetapkan model faktor kebijakan gaji. Keputusan diberikan
otoritas keputusan final proyek.

**Batas pass ini:** dokumentasi saja. Tidak ada source, migration, database, seed, maupun frontend
yang diubah. **Tidak ada nilai kebijakan yang ditetapkan** — tidak ada nominal, persentase,
ambang masa kerja, maupun besaran penyesuaian.

### 29.1 `HRD-Q-55` ditutup — koreksi terminologi

| Aspek | Isi |
| --- | --- |
| Istilah lama | `masa studi` |
| Keadaan istilah itu | **Kurang tepat.** Ditarik |
| Maksud bisnis sebenarnya | **Jenjang Pendidikan / Education Level** |
| Ditutup oleh | `HRD-DEC-041` dan `HRD-DEC-042` |

`HRD-Q-55` ditutup oleh **dua** keputusan, bukan satu. Alasannya: klarifikasi memunculkan **dua
dimensi yang berdiri sendiri** dengan invariant berbeda — jenjang pendidikan dan masa kerja.
Memadatkannya menjadi satu keputusan akan menyembunyikan bahwa keduanya punya sumber kebenaran,
pemicu evaluasi, dan syarat verifikasi yang berlainan.

### 29.2 `HRD-DEC-041` — Jenjang pendidikan sebagai dimensi kebijakan gaji

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup sebagian | `HRD-Q-55` |
| Owner | Project final decision authority |
| Status | `approved` sebagai kontrak sasaran |
| Disetujui | 2026-08-30 |

**Semantik.** Jenjang pendidikan pegawai yang **terverifikasi** adalah salah satu faktor
kebijakan gaji.

Contoh yang menjelaskan maksudnya: pegawai masuk bekerja dengan pendidikan terakhir `S1`. Sambil
bekerja ia melanjutkan ke `S2`. Setelah lulus ia melaporkan pendidikan barunya kepada HRD. HRD
memverifikasi buktinya. Bila jenjang baru itu memenuhi kebijakan gaji yang ditetapkan pimpinan,
pegawai dapat memperoleh penyesuaian gaji sesuai kebijakan yang berlaku.

**Invariant yang mengikat:**

| Aturan | Bunyi |
| --- | --- |
| Hanya yang terverifikasi | Kebijakan gaji **MUST NOT** memakai jenjang pendidikan yang hanya diklaim pegawai tanpa verifikasi HR |
| Bukti dokumen | Perubahan pendidikan **MUST** disertai bukti dokumen sebelum diverifikasi |
| Tidak mengubah gaji diam-diam | Kenaikan jenjang **MUST NOT** langsung mengubah gaji efektif. Ia hanya menghasilkan calon penyesuaian |

**Alur sasaran:**

```text
pegawai melaporkan perubahan pendidikan
  → bukti dokumen dilampirkan
  → HR memverifikasi
  → jenjang pendidikan terverifikasi
  → evaluasi kebijakan gaji
```

#### 29.2.1 Bukti keadaan source — sebagian besar sudah ada

| Yang diperiksa | Temuan | Bukti |
| --- | --- | --- |
| Riwayat pendidikan pegawai | **Sudah ada** — `WfpEducation` | `WorkforceCore/Models/WfpEducation.cs` |
| Jenjang pendidikan | **Sudah ada** — `EducationLevel`, `varchar(100)` wajib | Sama, baris 22 |
| Penanda pendidikan tertinggi | **Sudah ada** — `IsHighestEducation` | Sama, baris 45 |
| Keadaan verifikasi | **Sudah ada** — `IsVerified`, `VerifiedAt`, `VerifiedByUserId` | Sama, baris 46–48 |
| Bukti dokumen | **Sudah ada** — `CertificateNumber`, `FilePath`, `FileContentType` | Sama, baris 37–43 |
| Endpoint verifikasi | **Sudah ada** — `PATCH /{id:guid}/verify`, menulis ketiga kolom verifikasi | `WfpEducationController.cs` baris 477–506 |

**Kesimpulan:** rantai `laporan → bukti → verifikasi → pendidikan terverifikasi` **sudah berdiri
di source hari ini**. Dimensi ini `REUSE`, bukan `NEW`.

#### 29.2.2 Dua celah yang tercatat, dan keduanya bukan keputusan baru

| # | Celah | Bukti | Klasifikasi |
| ---: | --- | --- | --- |
| 1 | **Verifikasi memakai butir hak akses yang sama dengan buat dan ubah.** `PATCH /verify` dijaga `WorkforceEducation : Update` — butir yang sama dengan `POST` dan `PUT`. Artinya pihak yang mencatat pendidikan juga dapat memverifikasinya | `WfpEducationController.cs` baris 481 | **`IMPLEMENTATION_WORK`.** Butir terpisah `WorkforceEducation : Verify` dibutuhkan agar invariant "hanya yang terverifikasi" benar-benar dijaga mesin, bukan hanya dijanjikan dokumen |
| 2 | **`EducationLevel` adalah string bebas** `varchar(100)`, bukan rujukan ke master | `WfpEducationConfiguration.cs` baris 20 | **`IMPLEMENTATION_WORK`.** Dimensi kebijakan gaji menuntut kosakata terkendali; string bebas membuat `S1`, `S-1`, dan `Sarjana` menjadi tiga nilai berbeda yang tidak dapat dicocokkan kebijakan |

Keduanya **bukan** pertanyaan terbuka. Invariant-nya sudah diputuskan pada keputusan ini;
yang tersisa hanya membangun penjaganya.

### 29.3 `HRD-DEC-042` — Masa kerja sebagai dimensi yang berdiri sendiri

> **SUPERSEDED FOR CURRENT MVP oleh `HRD-DEC-045`, 31 Agustus 2026.** Keputusan ini
> **dipertahankan utuh sebagai sejarah** dan **tidak dihapus**. Ia berdiri di atas tafsir bahwa
> masa kerja sudah diputuskan sebagai dimensi kebijakan gaji; pemilik kemudian mengoreksi tafsir
> itu. **Masa kerja BUKAN faktor kebijakan gaji pada MVP saat ini.** Lihat bagian 30.

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Menutup sebagian | `HRD-Q-55` |
| Owner | Project final decision authority |
| Status | **`SUPERSEDED FOR CURRENT MVP`** oleh `HRD-DEC-045` |
| Disetujui | 2026-08-30; digantikan 2026-08-31 |

**Semantik.** Masa kerja adalah faktor kebijakan gaji yang **terpisah** dari jenjang pendidikan.
Contoh: pegawai yang sudah bekerja sepuluh tahun dapat memperoleh penyesuaian bila kebijakan
perusahaan menetapkannya.

**Masa kerja BUKAN bagian dari jenjang pendidikan.** Keduanya dievaluasi sebagai dua dimensi
yang berdiri sendiri.

**Aturan bentuk yang mengikat:**

| Aturan | Bunyi |
| --- | --- |
| Dihitung, bukan diketik | Masa kerja **MUST NOT** disimpan sebagai angka manual yang harus diperbarui tiap tahun bila ia dapat dihitung dari tanggal otoritatif |
| Rantai perhitungan | `tanggal mulai bekerja yang otoritatif → tanggal evaluasi → masa kerja terhitung → pita masa kerja yang berlaku` |
| Nilai dari konfigurasi | Ambang masa kerja, persentase, dan besaran penyesuaian **MUST NOT** ditulis di source. Semuanya kebijakan perusahaan |

#### 29.3.1 Bukti keadaan source — di sinilah celah sebenarnya

| Kandidat | Temuan | Bukti |
| --- | --- | --- |
| `MstWorkforceProfile` — akar identitas blueprint | **Tidak punya tanggal apa pun**, dan **tidak punya rujukan** ke `MstEmployee` maupun `MstDoctor`. Hanya `UserType` yang membedakan | `MasterData/Workforce/Models/MstWorkforceProfile.cs` |
| `MstEmployee.JoinDate` | **Ada dan wajib**, tetapi berada di entity pegawai warisan | `MstEmployee.cs` baris 113 |
| `MstDoctor.JoinDate` | **Ada, boleh kosong** | `MstDoctor.cs` baris 123 |
| `WfpEmploymentHistory` | **Bukan tanggal mulai.** Ia catatan perubahan — `HistoryType`, pasangan `Old*`/`New*`, `EffectiveDate` | `WfpEmploymentHistory.cs` |
| `WfpContractHistory` | **Kandidat terkuat secara semantik.** Punya `StartDate`, `HistoryType` bernilai awal `"Initial"`, `PreviousContractHistoryId` yang merantai perpanjangan kontrak, `ContractStatus`, dan `ProbationEndDate` | `WfpContractHistory.cs` baris 16–41 |

**Temuan yang menentukan:** akar identitas yang dipakai seluruh blueprint —
`MstWorkforceProfile` — **tidak dapat mencapai tanggal mulai bekerja mana pun hari ini**. Tanggal
itu hanya ada pada entity warisan yang tidak terhubung dari profil.

Karena itu masa kerja **belum dapat dihitung** dari akar identitas yang dipakai desain ini.

#### 29.3.2 Yang belum dapat ditentukan tanpa keputusan pemilik

Perintah pass ini tegas: **jangan memilih field hanya berdasarkan namanya.** Dua hal berikut
adalah semantik bisnis, bukan pilihan teknis, sehingga **tidak diputuskan sendiri**:

| # | Pertanyaan | Mengapa bukan pilihan teknis |
| ---: | --- | --- |
| 1 | Mana yang otoritatif sebagai tanggal mulai bekerja — `MstEmployee.JoinDate` yang sudah terisi, atau `WfpContractHistory` baris `"Initial"` yang lebih kaya semantiknya? | Keduanya dapat berbeda isi, dan yang dipilih menentukan masa kerja setiap pegawai |
| 2 | Apakah masa kerja dihitung sebagai **masa kerja berkelanjutan** — terputus bila pegawai pernah keluar lalu masuk lagi — atau **total masa kerja** yang menjumlahkan seluruh periode? | Ini kebijakan ketenagakerjaan. Dua pegawai dengan riwayat yang sama akan memperoleh hasil berbeda |

Dicatat sebagai `HRD-Q-56`.

### 29.4 `HRD-DEC-043` — Model kebijakan gaji yang berversi dan dapat dikonfigurasi

| Field | Isi |
| --- | --- |
| Jenis | Decision |
| Owner | Project final decision authority |
| Status | `approved` sebagai kontrak sasaran |
| Disetujui | 2026-08-30 |

#### 29.4.1 Dimensi minimum

Kebijakan gaji sekurang-kurangnya harus dapat mengevaluasi dimensi berikut. **Baris kelima
dikeluarkan** dari cakupan MVP saat ini oleh `HRD-DEC-045`, dan dipertahankan di tabel hanya agar
koreksinya terbaca:

| # | Dimensi | Sumber kebenaran |
| ---: | --- | --- |
| 1 | Golongan | `MstSalaryGrade.EmployeeGradeId`, `MstSalaryStructure.EmployeeCategoryId` |
| 2 | Level | `MstSalaryGrade.GradeLevel` |
| 3 | Status kerja | `MstSalaryStructure.EmploymentTypeId`, `EmployeeCategoryId` |
| 4 | Jenjang pendidikan | `WfpEducation` yang **terverifikasi** dan bertanda tertinggi |
| — | ~~Masa kerja~~ | **Dikeluarkan dari cakupan MVP saat ini** — `HRD-DEC-045` |

**Larangan yang mengikat daftar ini:**

| Larangan | Sebabnya |
| --- | --- |
| Daftar ini **MUST NOT** diperlakukan sebagai rumus yang dipatri permanen | Kebijakan perusahaan berubah, dan arsitektur harus menampungnya tanpa dibongkar |
| Dimensi baru **MUST NOT** ditambah perancang maupun implementer | Hanya lewat keputusan bisnis yang disetujui |
| Aturan gaji **MUST NOT** tersebar sebagai percabangan yang ditulis di source | Aturan yang tersebar di kode tidak dapat diubah pemilik kebijakan, tidak dapat diberi versi, dan tidak dapat diaudit |

Arsitektur **MUST** memungkinkan dimensi baru yang disetujui ditambahkan **sebagai konfigurasi**,
bukan sebagai perubahan kode.

#### 29.4.2 Bentuk logis yang dibutuhkan

Konsep berikut dinyatakan sebagai kebutuhan logis. **Bukan skema, bukan migration.**

| Konsep | Kegunaan |
| --- | --- |
| Identitas versi kebijakan | Agar penyesuaian gaji dapat menunjuk versi yang menjadi dasarnya |
| Berlaku sejak | Kapan versi itu mulai berlaku |
| Berlaku sampai — boleh kosong | Versi terbuka bila belum ada penggantinya |
| Status siklus hidup | Draf, akan datang, berlaku, digantikan |
| Pembuat | Siapa yang menyusun versi itu |
| Penyetuju atau pengaktif bila diperlukan | Siapa yang mengesahkannya |
| Kriteria per dimensi | Golongan, level, status kerja, jenjang pendidikan |
| ~~Pita masa kerja: dari, sampai~~ | **Dikeluarkan dari sasaran MVP saat ini** oleh `HRD-DEC-045` |
| Rujukan aturan penyesuaian | Menunjuk bentuk penyesuaian, **tanpa** menuliskan nilainya di sini |
| Riwayat versi lama | **Dipertahankan**, tidak ditimpa |

**Nilai sebenarnya** — persentase, besaran penyesuaian, dan angka gaji —
**dikonfigurasi HR Manager** sesuai keputusan pimpinan perusahaan. Blueprint **MUST NOT**
menuliskannya.

#### 29.4.3 Pertanyaan audit yang wajib terjawab

Sistem **MUST** dapat menjawab: *"Kenapa gaji pegawai ini berubah pada tanggal itu?"*

Jawabannya sekurang-kurangnya memuat: rekaman faktor pegawai yang relevan saat itu; kebijakan
beserta versinya; tanggal berlaku kebijakan; penyesuaian yang dihasilkan; pelaku, peninjau, dan
penyetuju; serta tanggal berlaku penetapan gaji.

Kebijakan baru **MUST NOT** menimpa kebijakan lama. Tanpa versi lama yang utuh, pertanyaan di
atas tidak dapat dijawab untuk perubahan yang terjadi di masa lalu.

#### 29.4.4 Evaluasi kebijakan gaji bukan perhitungan payroll

| Yang dibedakan | Isi | Pemilik |
| --- | --- | --- |
| **Evaluasi kebijakan gaji** | Menentukan gaji atau penyesuaian yang **direkomendasikan** dari atribut pegawai dan kebijakan | Domain HR |
| **Perhitungan payroll** | Menghitung dan membayar upah satu periode | Mengikuti `HRD-DEC-035`, tetap `POST-MVP` |

**Batas yang mengikat:** evaluasi kebijakan gaji **MUST NOT** membuat Finance kembali menjadi
dependency kritis MVP administratif. Pass ini **tidak** membuat mesin perhitungan payroll.

#### 29.4.5 Tidak ada perubahan gaji yang senyap

Perubahan atribut pegawai — pendidikan terverifikasi naik, golongan berubah, level berubah,
status kerja berubah — boleh menghasilkan **`SALARY_REVIEW_REQUIRED`** atau
**`SALARY_ADJUSTMENT_CANDIDATE`**.

**Perubahan itu MUST NOT langsung mengubah gaji efektif.**

Alur sasaran:

```text
perubahan faktor
  → deteksi dan evaluasi ulang
  → calon penyesuaian
  → tinjauan
  → persetujuan
  → penetapan gaji yang berlaku
```

Langkah persetujuan tetap tunduk pada `T8` beserta `APPROVER_MUST_DIFFER_FROM_CREATOR`. Bila
HR Admin yang mencatat perubahan pendidikan atau membuat calon penyesuaian, ia **MUST NOT**
menjadi penyetuju akhir penetapan gaji itu ketika pemisahan peran menuntutnya.

### 29.5 `HRD-DEC-044` — Koreksi hak akses Payroll Officer

| Field | Isi |
| --- | --- |
| Jenis | Decision — **koreksi** terhadap cakupan peran pada `HRD-DEC-032` dan `HRD-DEC-033` |
| Owner | Project final decision authority — Security |
| Status | `approved` |
| Disetujui | 2026-08-30 |

**Isi keputusan.** Untuk MVP administratif, **Payroll Officer TIDAK memperoleh**
`WfpSalaryAssignment : ViewAmount`.

| Aspek | Sebelum | Sesudah |
| --- | --- | --- |
| Payroll Officer memegang `: ViewAmount` | Ya, pada usulan peta peran | **Tidak** |
| Cakupan Payroll Officer | Periode kehadiran, serah terima payroll, kesiapan payroll, ditambah nominal gaji | **Hanya** cakupan yang berkaitan dengan kesiapan payroll yang memang dibutuhkan MVP |

**Alasannya konsisten dengan `HRD-DEC-035`:** MVP menghentikan tanggung jawab HR pada
**penyiapan masukan yang siap payroll**. Perhitungan payroll sendiri `POST-MVP`. Memberi
`: ViewAmount` sekarang berarti memberi hak untuk kebutuhan yang belum ada.

**Aturan yang mengikat:** bila modul payroll penuh kelak memang membutuhkan nominal gaji, ia
memerlukan **keputusan keamanan baru yang eksplisit**. Hak akses **MUST NOT** diberikan sekarang
hanya untuk pemakaian di masa depan.

**Pemegang `: ViewAmount` setelah koreksi ini:** `HR Manager`, dan pemilik data atas gajinya
sendiri lewat jalur layanan mandiri yang tunduk pada `HRD-DEC-038`.

### 29.6 Kecocokan model data yang sudah ada

Klasifikasi mengikuti bukti, bukan kenyamanan. **Tidak ada tabel yang dibuat pada pass ini.**

| Entity | Klasifikasi | Alasan |
| --- | --- | --- |
| `MstSalaryGrade` | **`REUSE`** | Sudah memuat golongan, level, rentang gaji, dan tanggal berlaku |
| `MstSalaryStructure` | **`REUSE`** | Sudah memuat status kerja, kategori pegawai, dan gaji dasar |
| `MstEmployeeGrade` dan master kategori/status | **`REUSE`** | Dimensi 1 dan 3 sudah terwakili |
| `WfpEducation` | **`REUSE`** dengan dua celah tercatat | Verifikasi, bukti dokumen, dan penanda pendidikan tertinggi sudah ada. Yang kurang: butir hak akses verifikasi terpisah, dan kosakata jenjang yang terkendali |
| `WfpSalaryAssignment` | **`EXTEND`** | Sudah menjadi penetapan gaji. Perlu rujukan ke versi kebijakan yang menjadi dasar, ditambah kolom persetujuan `HRD-DEC-031` |
| `WfpContractHistory` | **Tidak diklasifikasikan sekarang** | Sempat dicatat sebagai kandidat sumber tanggal masa kerja. `HRD-DEC-045` mengeluarkan masa kerja dari cakupan MVP, sehingga **tidak ada kandidat yang dipilih** dan klasifikasinya tidak diperlukan |
| `WfpEmploymentHistory` | **`REUSE` sebagai riwayat, bukan sumber tanggal mulai** | Ia catatan perubahan, bukan tanggal mulai bekerja |
| `MstWorkforceProfile` | **Tidak diklasifikasikan sekarang** | Tidak punya tanggal mulai bekerja dan tidak terhubung ke `MstEmployee`. Karena masa kerja keluar dari cakupan MVP (`HRD-DEC-045`), tidak ada perluasan yang dibutuhkan untuk gaji |
| Kebijakan gaji berversi dan multi-dimensi | **`NEW` — tampaknya tidak terhindarkan** | Tidak ada entity yang menyimpan versi kebijakan gaji beserta kriteria per dimensi. `MstSalaryGrade` menyimpan rentang gaji, bukan aturan kelayakan |

#### 29.6.1 Preseden yang sudah ada di repository ini

Sebelum menyimpulkan entity baru, satu preseden penting perlu dicatat:
**`MstBenefitEligibilityRule`** sudah memakai bentuk yang hampir persis dibutuhkan kebijakan gaji.

| Yang sudah ada padanya | Nilainya bagi kebijakan gaji |
| --- | --- |
| Penyaring per dimensi: `LegalEntityId`, `HospitalSiteId`, `OrganizationUnitId`, `EmployeeCategoryId`, `EmploymentTypeId`, `EmployeeGradeId`, `SalaryGradeId` | Bentuk kriteria multi-dimensi **sudah menjadi pola yang berjalan di repository ini**, bukan gagasan asing |
| `MinimumServiceMonths` | Menunjukkan aturan berbasis masa kerja sudah menjadi pola yang mapan di repository ini. **Tidak diadopsi** kebijakan gaji MVP saat ini — `HRD-DEC-045` mengeluarkan masa kerja dari cakupan |
| `RequireHrVerification`, `RequireManagerApproval` | Bentuk gerbang verifikasi dan persetujuan sudah ada padanannya |

**Yang belum ada pada preseden itu:** dimensi jenjang pendidikan; batas **atas** masa kerja —
hanya minimum yang ada; identitas versi kebijakan; dan rujukan aturan penyesuaian.

**Konsekuensi bagi perancangan berikutnya:** entity kebijakan gaji **SHOULD** mengikuti bentuk
`MstBenefitEligibilityRule` alih-alih menciptakan bentuk baru. Keputusan akhirnya milik
`design-business-module` pada revisi arsitektur berikutnya, bukan pass ini.

### 29.7 Pertanyaan baru dari pass ini

| ID | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-56` | **Dua hal sekaligus.** Pertama: mana yang otoritatif sebagai tanggal mulai bekerja — `MstEmployee.JoinDate` yang sudah terisi tetapi tidak terhubung ke `MstWorkforceProfile`, atau `WfpContractHistory` baris `"Initial"`? Kedua: apakah masa kerja dihitung sebagai masa kerja **berkelanjutan** atau **total** yang menjumlahkan seluruh periode? | Pemilik produk | **Hanya** penurunan dimensi masa kerja. **Tidak** memblokir empat dimensi lain, dan **tidak** memblokir MVP administratif |

### 29.8 Ringkasan penutupan

| ID | Hasil |
| --- | --- |
| `HRD-Q-55` | **`resolved`** oleh `HRD-DEC-041` dan `HRD-DEC-042` |
| `HRD-DEC-041` | Jenjang pendidikan sebagai dimensi; hanya yang terverifikasi |
| `HRD-DEC-042` | Masa kerja sebagai dimensi yang berdiri sendiri; dihitung, bukan diketik |
| `HRD-DEC-043` | Kebijakan gaji berversi, bertanggal berlaku, dapat dikonfigurasi, dan dapat diperluas |
| `HRD-DEC-044` | Payroll Officer **tidak** memperoleh `: ViewAmount` pada MVP |
| `HRD-Q-56` | **Terbuka pada pass itu.** Menjadi `DEFERRED / NOT_APPLICABLE_TO_CURRENT_MVP` sejak bagian 30.3 |

### 29.9 Yang sengaja TIDAK ditetapkan pada pass ini

| Yang tidak ditetapkan | Sebabnya |
| --- | --- |
| Besaran penyesuaian karena pendidikan | Kebijakan perusahaan |
| Ambang dan pita masa kerja | Kebijakan perusahaan |
| Persentase kenaikan | Kebijakan perusahaan |
| Angka gaji apa pun | Kebijakan perusahaan |
| Bentuk skema entity kebijakan gaji | Milik revisi arsitektur berikutnya, bukan pass ini |
| Tanggal otoritatif masa kerja | Tidak dibutuhkan MVP saat ini — `HRD-DEC-045`; `HRD-Q-56` `DEFERRED` |

**Tidak ada file source, migration, entity, controller, database, seed, maupun frontend yang
diubah pada pass ini.**

---

## 30. PHASE 3.4 — Koreksi Cakupan Gaji Final, 31 Agustus 2026

Pass ini mengoreksi cakupan faktor kebijakan gaji sebelum approval akhir. Koreksi diberikan
otoritas keputusan final proyek.

**Batas pass ini:** dokumentasi saja. Tidak ada source, migration, database, seed, maupun frontend
yang diubah.

### 30.1 `HRD-DEC-045` — Masa kerja bukan faktor kebijakan gaji pada MVP saat ini

| Field | Isi |
| --- | --- |
| Jenis | Decision — **koreksi cakupan** |
| Menggantikan untuk MVP saat ini | `HRD-DEC-042` |
| Owner | Project final decision authority |
| Status | `approved` |
| Disetujui | 2026-08-31 |

**Isi keputusan.** Untuk MVP administratif saat ini:
**`MASA KERJA / TENURE IS NOT AN ACTIVE SALARY POLICY FACTOR`.**

**Apa yang belum ditetapkan, dan karena itu tidak boleh dirancang.** Pemilik **belum**
menetapkan bahwa masa kerja — lima tahun, sepuluh tahun, ambang mana pun, masa kerja
berkelanjutan, masa kerja terakumulasi, maupun masa kerja sebelumnya yang diakui — menghasilkan
penyesuaian gaji.

Karena kebijakan bisnisnya belum pasti, penyesuaian gaji berbasis masa kerja **MUST NOT**
dirancang maupun diimplementasikan sekarang.

**Yang MUST NOT ada di kontrak sasaran MVP saat ini:**

| Yang dilarang |
| --- |
| Pita masa kerja untuk gaji |
| Batas bawah masa kerja untuk gaji |
| Batas atas masa kerja untuk gaji |
| Penyesuaian gaji yang dipicu masa kerja |
| Perhitungan gaji berbasis masa kerja |
| Pembentukan calon penyesuaian gaji berbasis masa kerja |

**Masa kerja tetap boleh menjadi informasi kepegawaian** bila source memang memilikinya. Yang
dilarang adalah memakainya untuk **evaluasi kebijakan gaji**.

**Kebijakan gaji berbasis masa kerja di masa depan** memerlukan **keputusan bisnis baru** dan
**tinjauan kontrak baru**. Ia **MUST NOT** diturunkan dari keputusan ini maupun dari
`HRD-DEC-042` yang sudah digantikan.

### 30.2 Kedudukan `HRD-DEC-042` setelah koreksi

| Aspek | Isi |
| --- | --- |
| Status | **`SUPERSEDED FOR CURRENT MVP`** oleh `HRD-DEC-045` |
| Dihapus? | **Tidak.** Keputusan historis dipertahankan utuh |
| Mengapa ia lahir | Ia berdiri di atas tafsir sebelumnya bahwa masa kerja sudah diputuskan sebagai dimensi kebijakan gaji |
| Apa yang dikoreksi | Tafsir itu. Pemilik menyatakan kebijakan masa kerja **belum** ditetapkan |

**Aturan membaca `HRD-DEC-042` sejak sekarang:** ia adalah catatan bahwa masa kerja **pernah**
dipertimbangkan sebagai dimensi, bukan pernyataan bahwa ia berlaku. Setiap artefak yang menyebutnya
**MUST** menandainya sudah digantikan.

### 30.3 `HRD-Q-56` — tidak berlaku bagi MVP saat ini

| Aspek | Isi |
| --- | --- |
| Status | **`DEFERRED / NOT_APPLICABLE_TO_CURRENT_MVP`** |
| Alasan | Ia hanya lahir untuk menopang dimensi masa kerja. Setelah masa kerja keluar dari cakupan, pertanyaannya kehilangan pemicunya |
| Perlu dijawab untuk MVP administratif? | **Tidak** |

**Larangan yang menyertainya.** Jangan menetapkan `MstEmployee.JoinDate`, `WfpContractHistory`,
maupun `WfpEmploymentHistory` sebagai sumber otoritatif masa kerja untuk gaji sekarang.
**Tidak ada alasan implementasi apa pun** untuk memilih salah satunya hari ini, dan memilih tanpa
alasan berarti mengunci keputusan yang belum dibutuhkan.

Bukti audit tentang ketiganya **dipertahankan** pada bagian 29.3.1 sebagai catatan, agar
penelusuran yang sama tidak perlu diulang bila kebijakan masa kerja kelak benar-benar ditetapkan.

### 30.4 Faktor kebijakan gaji yang berlaku

Empat faktor, bukan lima:

| # | Faktor | Status |
| ---: | --- | --- |
| 1 | Golongan | **Aktif** |
| 2 | Level | **Aktif** |
| 3 | Status Kerja | **Aktif** |
| 4 | Jenjang Pendidikan / Education Level | **Aktif** — `HRD-DEC-041` |
| — | ~~Masa Kerja / Tenure~~ | **Tidak termasuk** — `HRD-DEC-045` |

Faktor lain **MUST NOT** ditambahkan tanpa keputusan bisnis yang disetujui.

### 30.5 Terminologi

| Istilah | Kedudukan |
| --- | --- |
| `masa studi` | **Ditarik.** Ambigu, tidak lagi dipakai sebagai istilah aktif |
| **Jenjang Pendidikan / Education Level** | Istilah yang berlaku untuk konsep bisnis itu |

`HRD-DEC-041` **tetap berlaku penuh.** Jenjang pendidikan adalah faktor kebijakan gaji yang sah.

### 30.6 Sumber jenjang pendidikan — dipertahankan

Hasil audit sebelumnya tetap berlaku:

| Aspek | Isi |
| --- | --- |
| Sumber | `WfpEducation`, sesuai bukti |
| Yang boleh dipakai kebijakan gaji | **Hanya jenjang yang sudah diverifikasi** |
| Yang dilarang | Jenjang yang dilaporkan pegawai tetapi belum diverifikasi HR **MUST NOT** memengaruhi gaji |

**Dua celah implementasi dipertahankan** sebagai `IMPLEMENTATION_WORK`, bukan pertanyaan terbuka:

| # | Celah | Kebutuhan |
| ---: | --- | --- |
| 1 | Verifikasi memakai butir hak akses yang sama dengan buat dan ubah | Butir `WorkforceEducation : Verify` tersendiri, agar wewenang memverifikasi tidak otomatis sama dengan wewenang mencatat |
| 2 | `EducationLevel` berupa teks bebas | Kosakata terkendali atau strategi rujukan, agar `S1`, `S-1`, dan `Sarjana` tidak menjadi nilai berbeda yang tak terkendali |

**Jangan diimplementasikan sekarang.**

### 30.7 Alur gaji dari jenjang pendidikan — tetap

```text
pegawai melaporkan perubahan pendidikan
  → bukti dokumen
  → verifikasi HR
  → jenjang pendidikan terverifikasi
  → evaluasi kebijakan gaji
  → SALARY_ADJUSTMENT_CANDIDATE
  → tinjauan HR
  → alur penetapan gaji T8
  → penyetuju berbeda dari pembuat
  → penetapan gaji yang berlaku
```

Kenaikan jenjang pendidikan **MUST NOT** mengubah gaji secara diam-diam.

### 30.8 Konfigurasi kebijakan gaji — tetap

| Aspek | Isi |
| --- | --- |
| Kewenangan | **`HR Manager`** tetap satu-satunya peran fungsional yang boleh mengonfigurasi kebijakan gaji sensitif |
| Bentuk | Berversi; bertanggal berlaku; dapat diaudit; riwayat versi lama dipertahankan |
| Nilai penyesuaian untuk Golongan, Level, Status Kerja, dan Jenjang Pendidikan | **Konfigurasi kebijakan perusahaan** |
| Larangan | Nominal maupun persentase **MUST NOT** ditulis di source |

### 30.9 Dampak pada model data sasaran

Kriteria masa kerja **dikeluarkan** dari sasaran MVP saat ini.

| Konsep | Kedudukan sekarang |
| --- | --- |
| Kriteria Golongan, Level, Status Kerja, Jenjang Pendidikan | **Tetap dibutuhkan** |
| Identitas versi kebijakan | **Tetap dibutuhkan** |
| Berlaku sejak, berlaku sampai | **Tetap dibutuhkan** |
| Rujukan aturan penyesuaian | **Tetap dibutuhkan** |
| Siklus persetujuan dan audit | **Tetap dibutuhkan** |
| ~~Pita masa kerja: dari, sampai~~ | **Dikeluarkan** dari sasaran MVP saat ini |
| ~~Jumlah bulan masa kerja~~ | **Dikeluarkan** dari sasaran MVP saat ini |

**Satu pembedaan yang perlu dijaga.** Mengeluarkan masa kerja dari **aturan yang berlaku
sekarang** tidak sama dengan melarang mesin kebijakan menerima dimensi baru kelak. Bila mesin
kebijakan memang generik, kemampuan perluasannya **boleh** dipertahankan secara arsitektural.
Yang dilarang adalah menjadikan masa kerja sebagai **field wajib** atau **aturan yang berlaku**
pada MVP saat ini.

### 30.10 Keputusan yang tetap berlaku tanpa perubahan

`HRD-DEC-031`, `HRD-DEC-032`, `HRD-DEC-033`, `HRD-DEC-034`, `HRD-DEC-035`, `HRD-DEC-036`,
`HRD-DEC-037`, `HRD-DEC-038`, `HRD-DEC-039`, `HRD-DEC-040`, `HRD-DEC-041`, `HRD-DEC-043`, dan
`HRD-DEC-044` seluruhnya **tetap berlaku**.

Hanya `HRD-DEC-042` yang digantikan untuk MVP saat ini.

**Keadaan keamanan gaji yang tetap:**

| Peran | Kedudukan |
| --- | --- |
| Employee | Hanya slip gaji miliknya sendiri; wajib otentikasi bertingkat |
| HR Admin | **Tidak** boleh mengonfigurasi kebijakan gaji; **tidak** otomatis memperoleh `: ViewAmount` |
| HR Manager | Kewenangan kebijakan gaji; `: ViewAmount`; **tetap** tunduk `APPROVER_MUST_DIFFER_FROM_CREATOR` |
| Payroll Officer | **TIDAK** memperoleh `: ViewAmount` pada MVP administratif |
| Auditor | **TIDAK** memperoleh `: ViewAmount` |

Pembacaan gaji sensitif **tetap** diaudit. Daftar lintas pegawai **tetap** tidak mengembalikan
nominal. Keterlihatan massal **tetap** di luar MVP. Batas payroll `HRD-DEC-035` **tidak berubah**.

### 30.11 Ringkasan penutupan

| ID | Hasil |
| --- | --- |
| `HRD-DEC-045` | `approved` — masa kerja bukan faktor gaji MVP saat ini |
| `HRD-DEC-042` | **`SUPERSEDED FOR CURRENT MVP`**, dipertahankan sebagai sejarah |
| `HRD-Q-56` | **`DEFERRED / NOT_APPLICABLE_TO_CURRENT_MVP`** |
| `HRD-DEC-041` | Tetap berlaku penuh |

### 30.12 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `15`; bagian 30 ditambahkan; `HRD-DEC-045` dicatat |
| `blueprint-manifest.md` | Revisi naik ke `10`; `HRD-DEC-042` ditandai digantikan |
| `MODULE-STATUS.md` | Status `HRD-DEC-042` dan `HRD-Q-56` disinkronkan |
| `02-backend-architecture.md` | Dimensi masa kerja dikeluarkan dari sasaran MVP |
| `04-prd-to-mvp.md` | Requirement dan pertanyaan terbuka disesuaikan |
| `data/data-dictionary.md` | Tabel faktor menjadi empat |
| `contracts/permission-audit-matrix.md` | Catatan faktor disesuaikan |
| `contracts/validation-matrix.md` | Aturan masa kerja dikeluarkan |
| `testing/acceptance-test-matrix.md` | Skenario masa kerja dikeluarkan |

**Tidak ada file source, migration, entity, controller, database, seed, maupun frontend yang
diubah pada pass ini.**

---

## 31. Amendment Pass — Workforce Core & Employee 360 (`S-A1`), 2 November 2026

| Field | Isi |
| --- | --- |
| Mode | **Amendment pass**. Blueprint sudah memuat keputusan `approved`, sehingga keputusan lama tidak ditimpa; pass ini hanya menambah |
| Pemicu | Laporan pengguna: layar `/hr/workforce-core/employee-profile-changes` hanya menampilkan tabel kosong. Pengguna meminta pengecekan apakah sub-modul 02 benar-benar sudah dikerjakan |
| Acuan bisnis | `docs/Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` bab **02. Workforce Core & Employee 360** |
| Backend | `NewQuilvianSystemBackend`, branch `MHamzah`, HEAD `396c8363` |
| Frontend | `QuilvianSystemFrontendDev`, branch `HamzahV2`, HEAD `9c4000724` |
| Database | `QuilvianNewDevHamzah`, dibaca **read-only** lewat `psycopg2` |
| Capability map | `01-existing-capability-map.md` diaudit pada BE `e0ee42c` dan FE `fff76a1b39`. **SHA keduanya sudah berbeda dari HEAD sekarang**, sehingga map berpotensi basi. Impact scan `trace-existing-capabilities` ditawarkan sesudah pass ini. Fakta pada bagian 31.2 diperiksa langsung pada HEAD di atas |
| Owner keputusan | Pengguna sebagai pemilik teknis dan produk (`HRD-DEC-015`) |

**Batas pass ini:** dokumentasi dan wawancara saja. Tidak ada source aplikasi, migration,
database, seed, maupun frontend yang diubah.

### 31.1 Kenapa pass ini dibuka

Pengguna membuka menu **Sumber Daya Manusia → Administrasi Kepegawaian → Perubahan Data
Karyawan** dan hanya melihat tabel kosong tanpa pesan apa pun. Roadmap menandai `FE-HRD-002` dan
`BE-HRD-003` sudah selesai, sehingga tabel kosong itu tampak seperti "belum ada data". Audit
menunjukkan keadaannya berbeda: layar itu **rusak**, dan sejumlah kemampuan bisnis bab 02 Buku
Panduan memang belum ada.

### 31.2 Fakta hasil audit

| ID | Type | Temuan | Bukti | Klasifikasi |
| --- | --- | --- | --- | --- |
| `HRD-TF-008` | Fact | Keenam layar `/hr/workforce-core/*` memanggil alamat API yang **tidak ada**. Frontend memanggil `/api/v1/hr/workforce-core/cross-employee/...`, sedangkan backend melayani `/api/v1/corporate/human-resource/workforce-core/...`. Uji langsung ke backend lokal: alamat frontend menjawab **404**, alamat backend menjawab **401** (ada, tetapi perlu login) | FE `src/lib/services/hr/workforce-core-cross-employee-service.js` baris 6 @ `9c4000724`; BE `Areas/Corporate/HumanResource/WorkforceCore/Controllers/WorkforceCoreCrossEmployeeController.cs` baris 13 @ `396c8363` | `REPAIR` |
| `HRD-TF-009` | Fact | Pesan galat tidak pernah tampil. View mengirim prop `description` ke `InformationAlert`, padahal komponen itu hanya membaca `message` dan `children`, sehingga ia tidak menggambar apa pun. Pengguna melihat tabel kosong, bukan pesan "gagal memuat" | FE `src/components/view/hr/workforce-core/workforce-core-cross-employee-list-view.jsx` baris 112–116; `src/components/features/base-features/information-alert.jsx` baris 47–66 @ `9c4000724` | `REPAIR` |
| `HRD-TF-010` | Fact | Layar Perubahan Data Karyawan memanggil `.../cross-employee/employee-profile-changes`, padahal `WorkforceCoreCrossEmployeeController` tidak punya endpoint itu. Daftar lintas-pegawai yang sudah ada adalah `GET api/v1/corporate/human-resource/employee-profile-changes` | BE `Areas/Corporate/HumanResource/WorkforceCore/Controllers/EmployeeProfileChangeController.cs` baris 18 dan 89 @ `396c8363` | `REPAIR` |
| `HRD-TF-011` | Conflict | Roadmap menandai `FE-HRD-002` dan `BE-HRD-003` ✅, tetapi layar itu tidak bekerja saat diuji langsung. Tanda selesai itu tidak didukung bukti uji end-to-end | `roadmap/frontend-roadmap.md` baris 95; `roadmap/backend-roadmap.md` baris 102 | Status task perlu ditinjau ulang |
| `HRD-TF-012` | Fact | Mutasi, promosi, rotasi, demosi, dan penugasan sementara **punya tabel tetapi tidak punya alur**. `TrxEmployeeTransfer`, `TrxEmployeePromotion`, `TrxEmployeeRotation`, `TrxEmployeeDemotion`, dan `TrxTemporaryAssignment` hanya dirujuk konfigurasi EF; tidak ada controller maupun service. Isi tabelnya 0 baris. `TrxEmployeeTransfer` sudah dirancang sebagai dokumen peristiwa: punya nomor, status, tanggal efektif, rujukan penempatan asal dan tujuan, serta rujukan definisi alur | BE `Areas/Corporate/HumanResource/WorkforceCore/Models/TrxEmployeeTransfer.cs` baris 11–41 @ `396c8363` | `MISSING` |
| `HRD-TF-013` | Fact | **Jalan pintas yang merusak riwayat.** Bila HR mengubah unit atau jabatan utama lewat form Master Data Pegawai (`PUT .../master-data/employees/{id}`), sistem mencabut tanda "utama" dari penempatan lama **tanpa mengisi tanggal berakhirnya**, lalu membuat penempatan baru dengan tanggal mulai = **tanggal masuk kerja**, bukan tanggal pindah. Pola yang sama ada pada Dokter dan Pengguna Eksternal. Jalan ini juga melewati persetujuan `HRD-DEC-031` | BE `.../MasterData/Workforce/Controllers/EmployeeController.cs` baris 1355–1356, 1416, 2157–2223; `DoctorController.cs` baris 1456; `ExternalUserController.cs` baris 1288 @ `396c8363` | `CONFLICT` terhadap `HRD-DEC-031` dan bab 02 Buku Panduan |
| `HRD-TF-014` | Fact | **Dikoreksi 2 November 2026 oleh impact scan capability map revisi `1.2`.** Penempatan jabatan dan relasi atasan **hanya** menolak catatan **kembar persis** (jabatan atau atasan yang sama, jenis yang sama) pada periode beririsan. Penandaan utama dibalik oleh `ClearPrimaryAsync` tanpa memperhatikan tanggal, sehingga dua penempatan utama berbeda pada tanggal beririsan tetap lolos. Penempatan organisasi tidak punya pemeriksaan tumpang tindih sama sekali; yang dicek hanya nomor penugasan ganda. Validasi periode penuh hanya ada pada penetapan gaji (struktur dan grade yang sama) dan tanggungan. *Versi awal baris ini menyatakan jabatan dan atasan "tidak diperiksa sama sekali"; pernyataan itu keliru.* | BE `WfpPositionAssignmentController.cs` baris 396–400 dan `ClearPrimaryAsync`; `WfpManagerAssignmentController.cs` baris 373–378; `WfpOrganizationAssignmentController.cs` baris 412–413; `WfpSalaryAssignmentController.cs` baris 389–394; `WfpDependentController.cs` baris 680–693 @ `396c8363` | `EXTEND` (jabatan, atasan); `MISSING` (organisasi) |
| `HRD-TF-015` | Fact | `HRD-DEC-031` belum diterapkan: hanya `WfpSalaryAssignment` yang punya kolom persetujuan (`ApprovedByUserId`, `ApprovedAt`). Penempatan organisasi, jabatan, dan atasan belum punya. Temuan bagian 26.1 masih berlaku | BE `WfpSalaryAssignment.cs` baris 45–46 @ `396c8363` | `EXTEND` (sudah tercatat) |
| `HRD-TF-016` | Fact | Data inti belum terisi: 55 profil workforce dan 55 penempatan organisasi, tetapi **0** penempatan jabatan, **0** relasi atasan, **0** penetapan gaji, **0** riwayat kontrak, dan **0** permohonan perubahan data. Akibatnya pengajuan cuti dan lembur tidak punya atasan penyetuju | Query hitung baris read-only, 2 November 2026 | Data |
| `HRD-TF-017` | Fact | 14 dari 55 profil workforce tidak terhubung ke Pegawai, Dokter, maupun Pengguna Eksternal (profil yatim). Seeder demo kamar operasi termasuk salah satu sumber yang membuat profil langsung | Query read-only; BE `Areas/HealthServices/OperatingRoomManagement/Seeders/OperatingRoomDemoSeeder.cs` baris 167, 208, 256 @ `396c8363` | Data |
| `HRD-TF-018` | Fact | NIK hanya dijaga unik **di dalam** tabel masing-masing (`MstEmployee`, `MstDoctor`), tidak lintas tabel. Hari ini belum ada NIK yang muncul di kedua tabel, dan belum ada profil yang punya data Pegawai sekaligus Dokter. Setiap pembuatan Pegawai atau Dokter selalu membuat profil workforce baru | BE `Repositories/Configurations/.../MstEmployeeConfiguration.cs` baris 144; `MstDoctorConfiguration.cs` baris 104; `EmployeeController.cs` baris 1066; `DoctorController.cs` baris 1062 @ `396c8363` | Bahan `HRD-Q-61` |
| `HRD-TF-019` | Fact | Yang **sudah bekerja**: editor berkas per pegawai lewat `/hr/master-data/employee/[employeeSlug]/workforce/[resourceKey]`; 15 controller per profil; alur Perubahan Data Karyawan di backend (layanan mandiri → verifikasi → setuju/tolak/minta revisi → terapkan); ringkasan profil `GET .../workforce-profiles/{workforceProfileId}/overview` | BE `Areas/Corporate/HumanResource/WorkforceCore/**`, `WorkforceProfileManagement/Controllers/WorkforceDetailController.cs` baris 24; FE `src/components/features/workforce/**` | `READY TO REUSE` |

**Contoh dampak `HRD-TF-013` dengan data samaran.** Perawat "Rina" masuk kerja 1 Maret 2022 di
Rawat Inap. Pada 1 November 2026 HR mengubah unit utamanya menjadi ICU lewat form Master Data
Pegawai. Hasilnya di database:

| Penempatan | Utama? | Mulai | Berakhir |
| --- | --- | --- | --- |
| Rawat Inap | Tidak | 1 Maret 2022 | *(kosong)* |
| ICU | Ya | **1 Maret 2022** | *(kosong)* |

Sistem kini "mengatakan" Rina sudah bertugas di ICU sejak 2022 dan masih bertugas di Rawat Inap
sampai hari ini. Laporan kehadiran, jadwal, dan audit akreditasi per periode menjadi salah, dan
tidak ada yang menyetujui perpindahan itu.

### 31.3 `HRD-DEC-046` — Batas scope sub-modul Workforce Core & Employee 360

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |

**Kalimat batas scope:** sub-modul ini mengatur satu identitas kerja per orang beserta seluruh
data kepegawaiannya yang berlaku per tanggal efektif, dan cara HR melihat serta mengubahnya, baik
per pegawai maupun lintas pegawai.

**Di dalam scope:**

1. Satu orang = satu profil workforce: pencegahan duplikat dan penanganan profil yatim.
2. Data pribadi per profil: alamat, rekening bank, pendidikan, keluarga, tanggungan, kontak
   darurat, dokumen.
3. Penempatan yang berlaku per tanggal efektif: organisasi, jabatan, atasan, dan penetapan gaji
   (metadata, bukan perhitungan), termasuk aturan tumpang tindih dan penempatan utama.
4. Peristiwa mutasi, promosi, rotasi, demosi, dan penugasan sementara.
5. Pencatatan riwayat kepegawaian dan riwayat kontrak.
6. Employee 360: tampilan utuh satu pegawai, dan siapa boleh melihat bagian mana.
7. Enam layar lintas-pegawai menu Administrasi Kepegawaian.
8. Sisi HR dari Perubahan Data Karyawan: verifikasi, setujui, tolak, minta revisi, terapkan.

**Di luar scope — untuk modul lain:**

| Kebutuhan | Pemilik | Titik sentuh dengan sub-modul ini |
| --- | --- | --- |
| Master referensi: unit, jabatan, grade, struktur gaji, alasan mutasi | 01 Master Data HR | Sub-modul ini hanya merujuk master yang aktif |
| Kandidat menjadi pegawai, onboarding, perpanjangan dan berakhirnya kontrak, masa percobaan, pengunduran diri | 04, 05, 20 | Profil dibuat dari kandidat yang diterima; kontrak dicatat di sini, siklusnya diatur di 05 |
| Perhitungan gaji dan kebijakan gaji (`HRD-DEC-041` s.d. `HRD-DEC-045`) | 10 Payroll | Payroll membaca penetapan gaji yang berlaku pada periode |
| Kredensial dan kewenangan klinis | 14 — `BLOCKED` | Tidak disentuh |
| Rekam kesehatan kerja dan kasus disiplin | 18, 19 | Hanya rujukan dengan kontrol akses (`HRD-DEC-010`) |
| Mesin kotak masuk persetujuan dan form layanan mandiri pegawai | 21 | Relasi atasan dari sini menentukan rute persetujuan; permohonan perubahan data masuk dari layanan mandiri |
| Pembuatan akun login aplikasi | Administrator (`HRD-DEP-003`) | Tidak dirancang di sini |

### 31.4 Bentuk blueprint

Bentuk blueprint **tetap `SINGLE`** sesuai `HRD-DEC-003` (`approved`). Pass ini mengubah isi slice
`S-A1` dan tidak membuka sub-blueprint baru. `shape_decided_by: USER` lewat keputusan lama,
sehingga tidak ditanyakan ulang.

### 31.5 Keputusan lama yang tetap mengikat dan tidak ditanyakan ulang

| Keputusan | Isi singkat | Pengaruh pada pass ini |
| --- | --- | --- |
| `HRD-DEC-012` | Enam menu Administrasi Kepegawaian dibuatkan halaman daftar lintas-pegawai | Halaman tetap dipertahankan; `HRD-TF-008` s.d. `HRD-TF-010` adalah perbaikan, bukan desain ulang |
| `HRD-DEC-019` | Prefix `Wfp` dan `Mst` tetap; `Trx` di-ratchet saat disentuh | Entity mutasi/promosi `Trx*` yang mulai dipakai wajib mengikuti ratchet |
| `HRD-DEC-031` | Perubahan gaji, organisasi, jabatan, dan atasan wajib disetujui; penyetuju ≠ pembuat | Berlaku untuk seluruh jalan perubahan, termasuk jalan pintas `HRD-TF-013` |
| `HRD-DEC-033` | Nominal gaji tidak tampil di daftar lintas-pegawai | Berlaku juga untuk Employee 360 bagi pengguna tanpa `ViewAmount` |
| `HRD-DEC-034` `T6`, `T8` | Rantai bawaan Perubahan Data Karyawan dan perubahan penempatan/remunerasi | Dipakai apa adanya |
| `HRD-DEC-036` | Empat definisi alur terpisah untuk gaji, organisasi, jabatan, atasan | Kaitannya dengan mutasi/promosi ditanyakan pada `HRD-Q-58` |

### 31.6 Pertanyaan terbuka pass ini

Pertanyaan diajukan satu per satu. Status setiap baris diperbarui ketika pengguna menjawab.

| ID | Pertanyaan | Owner | Memblokir | Status |
| --- | --- | --- | --- | --- |
| `HRD-Q-57` | Mana sumber kebenaran "unit dan jabatan saat ini": kolom di Master Data Pegawai atau catatan penempatan berlaku-efektif? (`HRD-TF-013`) | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-047` |
| `HRD-Q-58` | Mutasi/promosi sebagai satu dokumen peristiwa (SK) atau sebagai perubahan penempatan satu per satu? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-048` |
| `HRD-Q-59` | Aturan penempatan utama dan rangkap per tanggal: boleh tumpang tindih atau tidak? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-049` |
| `HRD-Q-60` | Penempatan berlaku surut: boleh atau tidak, dan sampai batas apa? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-050` |
| `HRD-Q-61` | Dokter yang juga pegawai struktural: satu profil atau dua? Apa kunci identitas orang? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-051` |
| `HRD-Q-62` | Data pribadi sensitif (rekening, NIK, tanggungan) boleh diubah HR langsung atau wajib lewat permohonan berverifikasi? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-052` |
| `HRD-Q-63` | Employee 360: bagian mana yang boleh dilihat atasan atas anak buahnya? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-053` |
| `HRD-Q-64` | Pengisian awal penempatan jabatan, atasan, dan gaji untuk pegawai yang sudah ada | Pengguna | `IMPLEMENTATION` | `resolved` — `HRD-DEC-054` |
| `HRD-Q-65` | Enam layar lintas-pegawai: hanya daftar baca, atau juga tempat memulai tindakan? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-055` |
| `HRD-Q-66` | Dokumen peristiwa (SK): siapa penyetujunya, dan bagaimana membatalkan SK yang sudah disetujui tetapi belum berlaku? Lahir dari `HRD-DEC-048` | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-056`, `HRD-DEC-057` |
| `HRD-Q-67` | Prosedur penggabungan dua profil lama yang ternyata milik orang yang sama, dan siapa yang berwenang menyetujuinya. Lahir dari `HRD-DEC-051` | Pengguna | `LATER SLICE` | `draft` |

### 31.7 Keputusan yang lahir pada pass ini

#### `HRD-DEC-047` — Penempatan berlaku-efektif adalah satu-satunya sumber kebenaran unit dan jabatan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-57` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Bukti pemicu | `HRD-TF-013` |

**Isi keputusan.** Catatan penempatan berlaku-efektif (`WfpOrganizationAssignment`,
`WfpPositionAssignment`, `WfpManagerAssignment`) adalah **satu-satunya** sumber kebenaran untuk
pertanyaan "pegawai ini bertugas di unit apa, dengan jabatan apa, melapor ke siapa, pada tanggal
tertentu".

| Aturan | Bunyi |
| --- | --- |
| `ASSIGNMENT_IS_SOURCE_OF_TRUTH` | Kolom `PrimaryDepartmentId` dan `PrimaryPositionId` pada `MstEmployee`, `MstDoctor`, `MstExternalUser`, `MstWorkforceProfile`, serta salinan pada akun pengguna **hanya cerminan**. Nilainya diisi sistem dari penempatan utama yang berlaku hari ini, **MUST NOT** diisi tangan |
| `MASTER_FORM_SETS_INITIAL_ONLY` | Form Master Data Pegawai/Dokter/Pengguna Eksternal boleh mengisi unit dan jabatan **hanya saat data pertama kali dibuat**. Isian itu menjadi penempatan pertama, dengan tanggal mulai = tanggal masuk kerja |
| `NO_PLACEMENT_CHANGE_FROM_MASTER_FORM` | Sesudah data dibuat, form Master Data **MUST NOT** dapat mengubah unit atau jabatan. Perpindahan wajib lewat penempatan atau peristiwa mutasi yang tunduk pada `HRD-DEC-031` |
| `MIRROR_FOLLOWS_EFFECTIVE_DATE` | Bila penempatan baru berlaku di masa depan, cerminan baru berubah pada tanggal mulainya, bukan pada tanggal penempatan dicatat |

**Contoh.** Rina masuk kerja 1 Maret 2022 di Rawat Inap. HR mencatat perpindahan ke ICU yang
berlaku 1 Desember 2026, dan perpindahan itu disetujui 20 November 2026.

| Tanggal | Penempatan utama yang berlaku | Kolom cerminan di Master Data |
| --- | --- | --- |
| 20 November 2026 | Rawat Inap (1 Maret 2022 – 30 November 2026) | Rawat Inap |
| 1 Desember 2026 | ICU (mulai 1 Desember 2026) | ICU — diperbarui sistem pada tanggal ini |

**Akibat yang harus dirancang kemudian (bukan diputuskan di sini):** form edit Master Data
mengunci isian unit dan jabatan; jalan pintas `EnsureWorkforcePrimaryOrganizationAssignmentAsync`
pada tiga controller master diganti; perlu proses terjadwal yang memperbarui cerminan saat
penempatan masa depan mulai berlaku; data 55 penempatan yang sudah ada perlu diperiksa tanggal
mulainya karena dibuat dengan pola lama.

#### `HRD-DEC-048` — Mutasi, promosi, rotasi, demosi, dan penugasan sementara dijalankan sebagai satu dokumen peristiwa (SK)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-58` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Bukti pemicu | `HRD-TF-012`; contoh kasus bab 02 Buku Panduan |
| Mengamandemen | Cakupan `HRD-DEC-036`, lihat tabel di bawah. `HRD-DEC-036` **tidak** digantikan |

**Isi keputusan.** Setiap peristiwa kepegawaian — **Mutasi, Promosi, Rotasi, Demosi, Penugasan
Sementara** — dicatat sebagai **satu dokumen peristiwa** yang mengikat seluruh perubahan
penempatan di dalamnya.

| Aturan | Bunyi |
| --- | --- |
| `ONE_EVENT_ONE_DOCUMENT` | Satu peristiwa = satu dokumen, dengan satu nomor SK, satu tanggal efektif, satu alasan, dan satu persetujuan |
| `EVENT_CARRIES_PLACEMENTS` | Dokumen memuat perubahan unit, jabatan, dan atasan yang terjadi karena peristiwa itu, dengan pasangan "dari" dan "ke" |
| `ALL_OR_NOTHING` | Dokumen disetujui atau ditolak **utuh**. Tidak ada keadaan "unit disetujui, jabatan ditolak" |
| `APPLY_ON_EFFECTIVE_DATE` | Setelah disetujui, pada tanggal efektif sistem menutup penempatan lama per **sehari sebelum** tanggal efektif, membuat penempatan baru mulai tanggal efektif, dan mencatat satu baris riwayat kepegawaian yang merujuk dokumen itu |
| `NO_DOUBLE_APPROVAL` | Penempatan yang lahir dari dokumen peristiwa yang sudah disetujui **tidak** disetujui ulang lewat alur penempatan `HRD-DEC-036` |
| `SALARY_STAYS_SEPARATE` | Perubahan penetapan gaji akibat peristiwa (misalnya kenaikan karena promosi) **tetap** lewat alur Penetapan Gaji sendiri, karena data gaji sensitif (`HRD-DEC-033`, `HRD-DEC-037`). Penetapan gaji itu **ditautkan** ke dokumen peristiwa |
| `APPROVER_MUST_DIFFER_FROM_CREATOR` | Invariant `HRD-DEC-031` berlaku penuh atas dokumen peristiwa |

**Pembagian dengan `HRD-DEC-036` sesudah amandemen:**

| Jenis perubahan | Jalur | Contoh |
| --- | --- | --- |
| Peristiwa kepegawaian | **Dokumen peristiwa** (`HRD-DEC-048`) | Rina pindah ke ICU sekaligus menjadi Ketua Tim mulai 1 Desember 2026 |
| Perubahan penempatan yang berdiri sendiri, bukan peristiwa | **Empat alur terpisah** `HRD-DEC-036` | Atasan langsung Budi diganti karena kepala ruangannya pensiun, tanpa Budi pindah unit maupun jabatan |
| Perubahan penetapan gaji | **Alur Penetapan Gaji** `HRD-DEC-036` #1, ditautkan ke dokumen bila lahir dari peristiwa | Gaji Rina disesuaikan karena promosi, ditautkan ke SK promosinya |

**Contoh lengkap.** HR Admin "Sari" membuat dokumen Promosi + Mutasi untuk Rina:

| Isian | Dari | Ke |
| --- | --- | --- |
| Unit | Rawat Inap Lantai 3 | ICU |
| Jabatan | Perawat Pelaksana | Ketua Tim |
| Atasan langsung | Kepala Ruangan Rawat Inap Lantai 3 | Kepala Ruangan ICU |
| Tanggal efektif | — | 1 Desember 2026 |
| Nomor SK | — | SK/xxx/XI/2026 (samaran) |

HR Manager "Dodi" menyetujuinya pada 20 November 2026. Sari tidak boleh menyetujui dokumennya
sendiri. Pada 1 Desember 2026 sistem menutup ketiga penempatan lama per 30 November 2026,
membuat tiga penempatan baru mulai 1 Desember 2026, dan mencatat satu riwayat kepegawaian
"Promosi + Mutasi" yang merujuk SK tersebut. Mulai hari itu, pengajuan cuti Rina dirutekan ke
Kepala Ruangan ICU.

**Yang belum diputuskan di sini** dan dicatat sebagai `HRD-Q-66`: rantai penyetuju dokumen
peristiwa (apakah cukup pola `T8` HR Admin → HR Manager/`CorporateHr`, atau perlu Direktur), dan
perilaku pembatalan dokumen yang sudah disetujui tetapi tanggal efektifnya belum tiba.

**Catatan penamaan.** Entity `TrxEmployeeTransfer`, `TrxEmployeePromotion`, `TrxEmployeeRotation`,
`TrxEmployeeDemotion`, dan `TrxTemporaryAssignment` yang mulai dipakai tunduk pada ratchet
`HRD-DEC-019`. Apakah lima tabel itu tetap terpisah atau disatukan adalah keputusan desain
`design-business-module`, bukan keputusan pass ini.

#### `HRD-DEC-049` — Satu penempatan utama per jenis per tanggal, rangkap dan Plt boleh

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-59` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Bukti pemicu | `HRD-TF-014` |

**Isi keputusan.** Aturan berikut berlaku terpisah untuk penempatan organisasi, penempatan
jabatan, dan relasi atasan.

| Aturan | Bunyi |
| --- | --- |
| `EXACTLY_ONE_PRIMARY_PER_DATE` | Pada satu tanggal, seorang pegawai punya **tepat satu** penempatan utama per jenis. Dua penempatan utama sejenis yang tanggalnya beririsan **ditolak** |
| `NO_PRIMARY_GAP_WHILE_ACTIVE` | Sejak tanggal masuk kerja sampai tanggal berakhirnya hubungan kerja, pegawai aktif **tidak boleh** tanpa unit utama. Penutupan penempatan utama tanpa pengganti ditolak, kecuali karena hubungan kerja berakhir |
| `SECONDARY_ALLOWED` | Penempatan tambahan (rangkap atau Plt) **boleh** beririsan dengan penempatan utama dan dengan penempatan tambahan lain, asal bertanda bukan-utama |
| `NO_EXACT_DUPLICATE` | Dua penempatan dengan unit dan jabatan yang **sama persis** pada tanggal yang beririsan **ditolak**, utama maupun tambahan |
| `ONLY_PRIMARY_MANAGER_ROUTES_APPROVAL` | Hanya atasan **utama** yang berlaku pada tanggal pengajuan yang menerima rute persetujuan bawaan (`RequesterManager`). Atasan tambahan tidak otomatis menerima rute |
| `NEW_PRIMARY_CLOSES_OLD` | Bila penempatan utama baru disetujui, penempatan utama lama ditutup otomatis per **sehari sebelum** tanggal mulai yang baru |

**Contoh dengan data samaran.** Ns. "Andi" adalah Kepala Ruangan ICU dan juga Ketua Komite PPI.

| Penempatan | Jenis | Mulai | Berakhir | Diterima? | Alasan |
| --- | --- | --- | --- | --- | --- |
| ICU — Kepala Ruangan | Utama | 1 Jan 2025 | — | Ya | — |
| Komite PPI — Ketua | Tambahan | 1 Mar 2025 | — | Ya | Rangkap boleh |
| IGD — Kepala Ruangan | Utama | 1 Jun 2026 | — | **Tidak**, bila dicatat langsung tanpa menutup ICU | Dua utama beririsan |
| IGD — Plt Kepala Ruangan | Tambahan | 10 Jun 2026 | 24 Jun 2026 | Ya | Plt boleh selama tanda bukan-utama |
| ICU — Kepala Ruangan | Tambahan | 1 Feb 2025 | — | **Tidak** | Kembar persis dengan penempatan utama |

Selama 10–24 Juni 2026 Andi menjadi Plt di IGD. Pengajuan cuti staf IGD **tidak** otomatis
dirutekan ke Andi hanya karena penempatan Plt itu. Pengalihan wewenang persetujuan selama Plt
adalah urusan delegasi persetujuan sub-modul 21 (`HRD-Q-13`), bukan aturan penempatan ini.

#### `HRD-DEC-050` — Berlaku surut hanya sampai periode kehadiran yang masih terbuka

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-60` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |

**Isi keputusan.** Tanggal efektif dokumen peristiwa (`HRD-DEC-048`) dan perubahan penempatan
berdiri sendiri (`HRD-DEC-036`) boleh lebih awal dari tanggal pencatatan, dengan batas berikut.

| Aturan | Bunyi |
| --- | --- |
| `RETRO_ONLY_INTO_OPEN_PERIOD` | Tanggal efektif yang mundur **hanya** diterima bila masih berada di dalam periode kehadiran yang **belum ditutup** |
| `RETRO_INTO_CLOSED_PERIOD_REJECTED` | Bila tanggal efektif jatuh di periode kehadiran yang sudah ditutup, pengajuan **ditolak**. Periode harus dibuka lebih dulu lewat prosedur modul kehadiran (sub-modul 07, di luar scope) |
| `RETRO_REASON_REQUIRED` | Setiap tanggal efektif yang lebih awal dari tanggal pencatatan wajib disertai alasan |
| `RETRO_STILL_NEEDS_APPROVAL` | Berlaku surut **tidak** melewati persetujuan `HRD-DEC-031` |
| `NO_REROUTE_OF_PROCESSED_REQUESTS` | Pengajuan cuti, lembur, atau koreksi yang **sudah diproses** dengan atasan lama **tidak** dirutekan ulang. Pengajuan yang masih menunggu persetujuan mengikuti aturan delegasi/eskalasi sub-modul 21 dan tidak dipindahkan otomatis oleh keputusan ini |
| `CHECK_AT_APPROVAL_TIME` | Pemeriksaan periode dilakukan saat **persetujuan** dan saat **penerapan**, bukan hanya saat pengajuan dibuat, karena periode dapat ditutup di antaranya |

**Contoh.** Hari ini 5 Desember 2026. Periode kehadiran November sudah ditutup; periode Desember
masih terbuka.

| Tanggal efektif | Hasil | Alasan |
| --- | --- | --- |
| 1 Desember 2026 | Diterima, alasan wajib | Masih di periode terbuka |
| 15 November 2026 | **Ditolak** | Periode November sudah ditutup |
| 10 Desember 2026 | Diterima, tanpa alasan surut | Bukan berlaku surut |

**Kasus antara.** SK berlaku 1 Desember diajukan 28 November, saat periode Desember masih terbuka.
Bila periode Desember **ditutup** sebelum SK disetujui, persetujuan ditolak sistem dengan pesan
yang menjelaskan periode sudah ditutup.

**Catatan titik sentuh:** pemeriksaan ini membutuhkan keadaan periode dari modul kehadiran.
Bentuk kontraknya ditetapkan `design-business-module`, bukan di pass ini.

#### `HRD-DEC-051` — Satu nomor identitas = satu profil workforce dengan peran jamak

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-61` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Bukti pemicu | `HRD-TF-017`, `HRD-TF-018` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `ONE_PERSON_ONE_PROFILE` | Satu orang hanya punya **satu** profil workforce, apa pun jenis tenaganya |
| `IDENTITY_KEY_IS_OFFICIAL_ID` | Kunci identitas orang adalah nomor identitas resmi: **NIK KTP** bagi WNI, **nomor paspor** bagi WNA. Keunikan diperiksa **lintas seluruh jenis** (Pegawai, Dokter, Pengguna Eksternal), bukan per tabel |
| `MULTIPLE_ROLES_PER_PROFILE` | Satu profil boleh punya beberapa peran sekaligus, misalnya Dokter dan Pegawai. Peran Dokter membawa data praktik; peran Pegawai membawa penempatan, gaji, cuti, dan kehadiran |
| `LINK_NOT_DUPLICATE` | Bila HR membuat data Pegawai atau Dokter dengan nomor identitas yang sudah terdaftar, sistem **menautkan** ke profil yang ada dan **MUST NOT** membuat profil baru |
| `NO_ORPHAN_PROFILE` | Profil tanpa satu pun peran tidak boleh dibuat. Profil yatim yang sudah ada ditinjau HR: ditautkan ke data orangnya, atau dinonaktifkan |

**Contoh.** dr. "Hendra", Sp.JP, sudah terdaftar sebagai Dokter dengan NIK 3171xxxxxxxx0001
(samaran). Pada Januari 2027 ia diangkat menjadi Kepala Instalasi Jantung sebagai pegawai tetap.

| Langkah | Perilaku lama | Perilaku sesuai keputusan |
| --- | --- | --- |
| HR membuat data Pegawai dengan NIK yang sama | Profil kedua terbentuk; NIK lolos karena hanya dicek di tabel Pegawai | Sistem menemukan profil dr. Hendra dan menawarkan menambah peran Pegawai pada profil itu |
| Pengajuan cuti, jadwal, dan Employee 360 | Terbelah di dua profil | Satu profil, satu riwayat |

**Pertanyaan turunan yang dicatat, bukan diputuskan:** apa yang dilakukan bila ternyata dua
profil lama milik orang yang sama — prosedur **penggabungan profil** beserta siapa yang
berwenang menyetujuinya. Hari ini belum ada kasusnya (`HRD-TF-018`: 0 NIK kembar lintas tabel),
sehingga dicatat sebagai `HRD-Q-67` dengan sifat `LATER SLICE`.

**Akibat yang harus dirancang kemudian:** pemeriksaan keunikan lintas tabel; tipe tunggal
`UserType` pada `MstWorkforceProfile` dirancang ulang menjadi peran jamak; pembuatan profil pada
`EmployeeController`, `DoctorController`, `ExternalUserController`, dan seeder demo disesuaikan.
Bentuk teknisnya diputuskan `design-business-module`.

#### `HRD-DEC-052` — Data pribadi sensitif hanya berubah lewat permohonan berbukti yang diverifikasi orang lain

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-62` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` oleh pemilik produk. Keputusan ini memperketat kontrol, bukan melonggarkannya, sehingga **tidak** memblokir desain. Mengikuti pola `HRD-DEC-033`, **co-sign keamanan** dicatat sebagai tindak lanjut sebelum rilis produksi |
| Disetujui | Pengguna, 2026-11-02 |

**Isi keputusan.** Data pribadi dibagi dua kelompok.

| Kelompok | Isi | Jalur perubahan |
| --- | --- | --- |
| **Sensitif** | Rekening bank; nomor identitas (NIK/paspor); NPWP; status pernikahan; tanggungan dan anggota keluarga yang memengaruhi pajak, BPJS, atau benefit | **Hanya** lewat permohonan Perubahan Data Karyawan berbukti dokumen, lalu diverifikasi petugas HR **lain** |
| **Non-sensitif** | Alamat domisili, kontak darurat, riwayat pendidikan, dokumen umum | HR boleh mengubah langsung, dengan jejak audit (siapa, kapan, nilai lama, nilai baru) |

| Aturan | Bunyi |
| --- | --- |
| `SENSITIVE_NO_DIRECT_EDIT` | Endpoint ubah langsung untuk data sensitif **MUST NOT** dapat dipakai HR untuk mengubah nilai yang sudah ada. Satu-satunya jalan adalah permohonan |
| `ON_BEHALF_ALLOWED` | HR boleh membuat permohonan **atas nama** pegawai, misalnya bila pegawai tidak bisa mengakses layanan mandiri. Permohonan menyimpan HR pembuat, pegawai yang diwakili, alasan, dan bukti. Polanya serupa `HRD-DEC-028` |
| `EVIDENCE_REQUIRED` | Permohonan data sensitif wajib melampirkan bukti, misalnya buku tabungan untuk rekening, atau KTP/kartu keluarga untuk identitas dan tanggungan |
| `VERIFIER_MUST_DIFFER_FROM_CREATOR` | Petugas yang memverifikasi **MUST NOT** sama dengan pembuat permohonan, termasuk bila pembuatnya HR yang mengajukan atas nama pegawai |
| `OLD_VALUE_UNTIL_APPLIED` | Selama permohonan belum diterapkan, data lama tetap berlaku (`AC-F01-06`) |

**Contoh.** Petugas HR "Sari" menerima laporan bahwa pegawai "Budi" ganti bank.

| Langkah | Hasil |
| --- | --- |
| Sari mengubah nomor rekening Budi langsung di berkas pegawai | **Ditolak**: rekening adalah data sensitif dan wajib lewat permohonan |
| Sari membuat permohonan atas nama Budi dan melampirkan foto buku tabungan | Permohonan tersimpan, status menunggu verifikasi |
| Sari mencoba memverifikasi permohonannya sendiri | **Ditolak**: verifikator harus orang lain |
| HR "Dodi" memverifikasi dan menyetujui | Rekening baru diterapkan; payroll berikutnya memakai rekening baru |
| Sari mengubah alamat domisili Budi langsung | Diterima dan tercatat di jejak audit |

**Hubungan dengan keputusan lama.** Rantai `T6` (`HRD-DEC-034`) tetap: Perubahan Data Karyawan
diverifikasi `SiteHr` tanpa persetujuan atasan. Keputusan ini menambah dua hal: larangan ubah
langsung untuk data sensitif, dan izin pengajuan atas nama pegawai.

#### `HRD-DEC-053` — Atasan hanya melihat profil kerja bawahan langsung pada Employee 360

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-63`; menutup baris `[OPEN]` "Atasan — cakupan yang boleh dilihat" pada `flows/01-employee-administration.md` bagian 2 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved`. Butir "kesimpulan kelayakan kerja" mengikuti status `HRD-DEC-010`, yang masih `draft` menunggu K3RS. Sampai `HRD-DEC-010` disahkan, butir itu **tidak** ditampilkan |
| Disetujui | Pengguna, 2026-11-02 |

**Siapa yang terhitung "bawahan".** Hanya pegawai yang **atasan utamanya** pada tanggal hari ini
adalah pengguna tersebut (`HRD-DEC-049`). Atasan tambahan dan Plt **tidak** otomatis mendapat
akses. Akses berhenti otomatis ketika relasi atasan berakhir.

**Isi Employee 360 bagi atasan:**

| Boleh dilihat | Tidak boleh dilihat |
| --- | --- |
| Nama, nomor pegawai, foto | Nominal gaji dan data penetapan gaji |
| Unit, jabatan, atasan, termasuk rangkap | Rekening bank |
| Status kontrak dan tanggal berakhirnya | NIK, paspor, NPWP |
| Riwayat mutasi, promosi, rotasi, demosi, penugasan sementara | Alamat domisili |
| Pendidikan dan sertifikasi kompetensi | Keluarga dan tanggungan |
| Ringkasan cuti dan kehadiran | Dokumen pribadi |
| Kontak darurat | Detail rekam kesehatan |
| Kesimpulan kelayakan kerja (menunggu `HRD-DEC-010`) | Kasus disiplin |

**Contoh.** Kepala Ruangan ICU "Andi" membuka Employee 360 milik Rina, yang atasan utamanya
adalah Andi sejak 1 Desember 2026. Andi melihat bahwa kontrak Rina berakhir 31 Maret 2027 dan
sertifikat BTCLS-nya masih berlaku, tetapi tidak melihat gaji maupun rekening Rina. Bila Andi
membuka profil perawat IGD yang **bukan** bawahannya, sistem menolak dengan kode 403 (tidak punya
hak akses).

**Batas.** Keputusan ini mengatur **atasan**. Akses HR Admin, HR Manager, Payroll Officer, dan
Auditor pada Employee 360 mengikuti `contracts/permission-audit-matrix.md` dan `HRD-DEC-032`,
`HRD-DEC-033`, `HRD-DEC-039`, `HRD-DEC-044`, dan tidak diubah di sini.

#### `HRD-DEC-054` — Data awal penempatan diisi lewat batch yang disetujui sekali

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-64` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02, setelah penjelasan ulang secara rinci |
| Bukti pemicu | `HRD-TF-016` (0 penempatan jabatan, atasan, gaji); `HRD-TF-013` (55 penempatan unit bertanggal mulai = tanggal masuk) |

**Isi keputusan.** Pengisian data awal penempatan bagi pegawai yang sudah ada dilakukan lewat
**batch data awal**: satu kumpulan data yang divalidasi sistem, lalu disetujui **sekali** sebagai
satu kesatuan.

| Aturan | Bunyi |
| --- | --- |
| `INITIAL_BATCH_SCOPE` | Batch memuat penempatan unit, jabatan, dan atasan per pegawai, dengan tanggal mulai sesuai **SK terakhir yang sebenarnya**, bukan tanggal masuk kerja. Batch yang sama boleh mengoreksi 55 penempatan unit lama yang tanggalnya keliru |
| `INITIAL_BATCH_VALIDATED` | Setiap baris diperiksa terhadap `HRD-DEC-049` (tepat satu utama, tanpa kembar persis, tanpa lubang) dan terhadap master yang aktif. Batch yang masih punya baris salah **tidak bisa** diajukan |
| `INITIAL_BATCH_ONE_APPROVAL` | Satu batch disetujui **sekali** oleh HR Manager / `CorporateHr`. Persetujuan itu berlaku bagi seluruh barisnya |
| `APPROVER_MUST_DIFFER_FROM_CREATOR` | Pembuat batch **MUST NOT** menyetujui batchnya sendiri (`HRD-DEC-031`) |
| `ONCE_PER_EMPLOYEE` | Seorang pegawai **hanya boleh sekali** masuk batch data awal. Pegawai yang sudah pernah masuk batch data awal yang disetujui ditolak bila dimasukkan lagi. Sesudahnya, setiap perubahan wajib lewat dokumen peristiwa (`HRD-DEC-048`) atau alur berdiri sendiri (`HRD-DEC-036`) |
| `INITIAL_BATCH_AUDIT_MARK` | Setiap catatan hasil batch ditandai "data awal" di jejak audit, beserta nomor batch, pembuat, penyetuju, dan waktu persetujuan |
| `SALARY_BATCH_SEPARATE` | Penetapan gaji awal dibuat sebagai **batch terpisah** dan hanya dapat disetujui pengguna yang memegang hak sensitif gaji (`HRD-DEC-033`, `HRD-DEC-037`). Nominal tidak tampil kepada pengguna tanpa hak itu |

**Contoh alur.**

| Langkah | Pelaku | Yang terjadi |
| --- | --- | --- |
| 1 | HR Admin "Sari" | Mengunduh template; daftar 55 pegawai beserta unitnya saat ini sudah terisi |
| 2 | Sari | Mengisi jabatan, atasan, dan tanggal mulai sesuai SK terakhir |
| 3 | Sistem | Memeriksa unggahan: "Baris 12: atasan tidak ditemukan", "Baris 30: dua unit utama pada 1 Jan 2025" |
| 4 | Sari | Memperbaiki, mengunggah ulang, lalu mengajukan batch #1 |
| 5 | HR Manager "Dodi" | Meninjau daftar batch #1 lalu menyetujuinya sekali; 165 catatan berlaku |
| 6 | Sari | Mencoba memasukkan Budi ke batch #2. **Ditolak**: Budi sudah masuk batch data awal #1 |

**Yang diputuskan kemudian oleh `design-business-module`:** format berkas unggahan, batas jumlah
baris per batch, dan apakah batch ditolak utuh atau boleh dikembalikan untuk perbaikan.

#### `HRD-DEC-055` — Enam layar Administrasi Kepegawaian menjadi daftar pantau yang dapat memulai tindakan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-65` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Memperjelas | `HRD-DEC-012`. Keenam layar tetap ada; fungsinya ditambah. `HRD-DEC-012` **tidak** digantikan |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `MONITORING_LIST` | Setiap layar menampilkan daftar seluruh pegawai dengan saringan periode, unit, dan status |
| `ROW_STATUS_LABEL` | Setiap baris penempatan menunjukkan keadaannya: **Dijadwalkan** (disetujui, belum mulai), **Menunggu persetujuan**, **Berlaku**, atau **Berakhir** |
| `START_ACTION_FROM_ROW` | Dari baris seorang pegawai, HR dapat **memulai** tindakan: membuat dokumen peristiwa (`HRD-DEC-048`), memulai perubahan penempatan berdiri sendiri (`HRD-DEC-036`), atau membuka Employee 360. Tombol hanya tampil bila pengguna memegang hak aksesnya |
| `NO_INLINE_EDIT_DELETE` | Tabel **MUST NOT** menyediakan edit atau hapus langsung atas penempatan (`HRD-DEC-047`) |
| `APPROVAL_STAYS_IN_INBOX` | Persetujuan tetap dimulai dari kotak masuk terpadu (`HRD-DEC-011`), lalu diselesaikan di halaman detail transaksi. **Tidak ada** persetujuan massal dari daftar |
| `PROFILE_CHANGE_IS_TRANSACTION_PAGE` | Layar Perubahan Data Karyawan adalah halaman transaksi permohonan itu. HR verifikator membuka **satu** permohonan, melihat buktinya, lalu menjalankan Verifikasi, Setujui, Tolak, Minta Revisi, atau Terapkan, sesuai `HRD-DEC-052` |
| `SALARY_LIST_NO_AMOUNT` | Layar Penetapan Gaji tetap tanpa nominal (`HRD-DEC-033`) |

**Contoh.** HR Admin "Sari" membuka layar Relasi Atasan, menyaring unit Rawat Inap Lantai 3, dan
melihat Budi tanpa atasan utama. Dari baris Budi, Sari menekan "Ubah atasan". Pengajuan masuk ke
kotak masuk HR Manager "Dodi", dan baris Budi kini berlabel **Menunggu persetujuan**. Setelah Dodi
menyetujui di halaman detail, label berubah menjadi **Berlaku**. Sari tidak pernah bisa mengubah
kolom atasan langsung di tabel.

**Hubungan dengan perbaikan.** Perbaikan `HRD-TF-008` s.d. `HRD-TF-010` (alamat API, pesan galat,
endpoint Perubahan Data) tetap dikerjakan sebagai `REPAIR`, terlepas dari keputusan ini. Letak
menu dan bentuk tampilan (tab, modal, atau halaman) adalah `DEV_DISCRETION` dalam batas aturan di
atas.

#### `HRD-DEC-056` — Dokumen peristiwa (SK) disetujui dengan pola `T8` dan wajib melampirkan scan SK

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-66` bagian 1 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |
| Dasar | `HRD-DEC-034` rantai `T8`, `HRD-DEC-031` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `EVENT_CHAIN_FOLLOWS_T8` | Kelima jenis dokumen peristiwa — Mutasi, Promosi, Rotasi, Demosi, Penugasan Sementara — memakai rantai bawaan HR Admin → HR Manager / `CorporateHr` |
| `APPROVER_MUST_DIFFER_FROM_CREATOR` | Penyetuju **MUST NOT** sama dengan pembuat dokumen. Bila hanya ada satu petugas, alur dieskalasi ke penyetuju lebih tinggi sesuai konfigurasi, **MUST NOT** menjadi swa-setuju |
| `SIGNED_SK_ATTACHMENT_REQUIRED` | Dokumen wajib memuat nomor SK dan **scan SK yang sudah ditandatangani** pejabat berwenang sebelum dapat diajukan |
| `DIRECTOR_STEP_BY_CONFIG` | Langkah persetujuan Direktur **tidak** menjadi bawaan. Bila rumah sakit membutuhkannya, langkah itu ditambahkan per jenis peristiwa lewat konfigurasi alur, tanpa pengembangan ulang (`HRD-DEC-034`) |

**Contoh.** Sari membuat SK Promosi Rina, mengisi nomor SK, tetapi lupa mengunggah scan SK. Tombol
Ajukan ditolak dengan pesan "Lampiran SK yang sudah ditandatangani wajib diunggah". Setelah scan
diunggah, dokumen masuk ke kotak masuk Dodi.

#### `HRD-DEC-057` — SK hanya dapat dibatalkan sebelum tanggal berlaku, lewat persetujuan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-66` bagian 2 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `CANCEL_ONLY_BEFORE_EFFECTIVE` | Dokumen berstatus **Dijadwalkan** (sudah disetujui, tanggal berlaku belum tiba) boleh dibatalkan |
| `CANCEL_NEEDS_APPROVAL` | Pembatalan diajukan dengan alasan wajib dan disetujui orang lain, dengan rantai yang sama seperti dokumennya |
| `CANCEL_LEAVES_NO_PLACEMENT` | Dokumen yang dibatalkan **tidak pernah** diterapkan. Penempatan lama tetap berlaku tanpa perubahan |
| `NO_CANCEL_AFTER_EFFECTIVE` | Dokumen berstatus **Berlaku** **MUST NOT** dibatalkan. Pengembalian keadaan dilakukan dengan dokumen peristiwa baru, sehingga riwayat tetap mencerminkan kejadian sebenarnya |
| `CANCEL_IN_HISTORY` | Riwayat kepegawaian mencatat pembatalan beserta alasan, pengaju, penyetuju, dan waktunya |

**Perubahan status dokumen peristiwa:**

| Dari | Tindakan | Ke | Siapa | Syarat |
| --- | --- | --- | --- | --- |
| `Draft` | Ajukan | `Menunggu persetujuan` | HR Admin | Nomor SK dan scan SK sudah ada (`HRD-DEC-056`); tanggal berlaku lolos `HRD-DEC-050` |
| `Menunggu persetujuan` | Setujui | `Dijadwalkan` | HR Manager / `CorporateHr`, bukan pembuat | Periode masih terbuka saat persetujuan |
| `Menunggu persetujuan` | Tolak | `Ditolak` | HR Manager / `CorporateHr`, bukan pembuat | Alasan wajib |
| `Dijadwalkan` | Tanggal berlaku tiba | `Berlaku` | Sistem | Penempatan diterapkan sesuai `HRD-DEC-048` dan `HRD-DEC-049` |
| `Dijadwalkan` | Batalkan, lalu pembatalan disetujui | `Dibatalkan` | Diajukan HR Admin; disetujui HR Manager / `CorporateHr`, bukan pengaju | Alasan wajib |
| `Berlaku` | Batalkan | — ditolak | — | Buat dokumen peristiwa baru |

Bila tanggal berlaku sudah lewat saat dokumen disetujui (berlaku surut, `HRD-DEC-050`), dokumen
langsung berpindah dari `Dijadwalkan` ke `Berlaku` pada saat persetujuan.

**Contoh.** SK mutasi Rina ke ICU disetujui 20 November dan berlaku 1 Desember 2026. Pada 25
November, Sari mengajukan pembatalan dengan alasan "ICU belum siap dibuka". Dodi menyetujuinya.
Pada 1 Desember tidak terjadi apa pun; Rina tetap di Rawat Inap, dan riwayatnya mencatat "SK
mutasi dibatalkan 25 November 2026". Bila pembatalan baru diminta 3 Desember, sistem menolak dan
HR membuat SK mutasi baru dari ICU kembali ke Rawat Inap.

**Catatan.** Nama status di atas adalah kosakata bisnis. Nilai teknisnya ditetapkan
`design-business-module` dan ditulis pada `contracts/state-transition-matrix.md`.

### 31.8 Ringkasan penutupan pass

**Keputusan yang lahir pada pass ini:**

| ID | Isi singkat | Status |
| --- | --- | --- |
| `HRD-DEC-046` | Batas scope sub-modul Workforce Core & Employee 360 | `approved` |
| `HRD-DEC-047` | Penempatan berlaku-efektif adalah satu-satunya sumber kebenaran unit dan jabatan | `approved` |
| `HRD-DEC-048` | Mutasi/promosi/rotasi/demosi/penugasan sementara sebagai satu dokumen peristiwa (SK); mengamandemen cakupan `HRD-DEC-036` | `approved` |
| `HRD-DEC-049` | Tepat satu penempatan utama per jenis per tanggal; rangkap dan Plt boleh | `approved` |
| `HRD-DEC-050` | Berlaku surut hanya sampai periode kehadiran yang masih terbuka | `approved` |
| `HRD-DEC-051` | Satu nomor identitas = satu profil workforce dengan peran jamak | `approved` |
| `HRD-DEC-052` | Data pribadi sensitif hanya berubah lewat permohonan berbukti yang diverifikasi orang lain | `approved`; co-sign keamanan sebelum rilis produksi |
| `HRD-DEC-053` | Atasan hanya melihat profil kerja bawahan langsung pada Employee 360 | `approved`; butir kelayakan kerja menunggu `HRD-DEC-010` |
| `HRD-DEC-054` | Data awal penempatan lewat batch yang disetujui sekali, satu kali per pegawai | `approved` |
| `HRD-DEC-055` | Enam layar Administrasi Kepegawaian menjadi daftar pantau yang dapat memulai tindakan | `approved` |
| `HRD-DEC-056` | SK disetujui dengan pola `T8`, wajib scan SK | `approved` |
| `HRD-DEC-057` | SK hanya dapat dibatalkan sebelum tanggal berlaku, lewat persetujuan | `approved` |

**Keputusan lama yang diubah cakupannya, tidak digantikan:** `HRD-DEC-036` (oleh `HRD-DEC-048`),
`HRD-DEC-012` (oleh `HRD-DEC-055`).

**Bentuk blueprint:** tetap `SINGLE` (`HRD-DEC-003`). Seluruh hasil pass ini masuk slice `S-A1`.

**Pertanyaan yang masih terbuka:**

| ID / butir | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-67` | Prosedur penggabungan dua profil lama milik orang yang sama | Pengguna | `LATER SLICE` — hari ini 0 kasus |
| Co-sign `HRD-DEC-052` | Tinjauan keamanan atas aturan data sensitif | Pemilik keamanan | Rilis produksi, **bukan** desain |
| `HRD-DEC-010` | Butir kesimpulan kelayakan kerja pada Employee 360 | K3RS | Hanya butir itu; sisa Employee 360 boleh jalan |
| `HRD-DEP-003` | Integrasi profil ke akun aplikasi | Administrator | Tidak memblokir `S-A1` |

**Blocker desain untuk `S-A1`:** **tidak ada.** Seluruh pertanyaan yang memblokir `DESIGN` sudah
tertutup.

**Acceptance criteria yang sudah dapat diuji:**

| ID | Kriteria | Cara menguji | Dasar |
| --- | --- | --- | --- |
| `AC-WFC-01` | Layar Penempatan Organisasi menampilkan data | Pada database dev saat ini, layar menampilkan 55 baris, bukan tabel kosong | `HRD-TF-008` |
| `AC-WFC-02` | Kegagalan memuat terlihat oleh pengguna | Matikan backend; layar menampilkan pesan "gagal memuat", bukan tabel kosong | `HRD-TF-009` |
| `AC-WFC-03` | Unit dan jabatan tidak dapat diubah dari form Master Data | Ubah pegawai yang sudah ada; isian unit dan jabatan terkunci, dan API menolak perubahan keduanya | `HRD-DEC-047` |
| `AC-WFC-04` | Dua unit utama yang beririsan ditolak | Ajukan penempatan utama kedua yang tanggalnya beririsan tanpa menutup yang lama; ditolak | `HRD-DEC-049` |
| `AC-WFC-05` | Berlaku surut ke periode tertutup ditolak | Tutup periode November, ajukan SK berlaku 15 November; ditolak | `HRD-DEC-050` |
| `AC-WFC-06` | NIK yang sama tidak membuat profil baru | Buat Pegawai dengan NIK milik Dokter yang sudah ada; jumlah profil workforce tidak bertambah | `HRD-DEC-051` |
| `AC-WFC-07` | Rekening tidak dapat diubah langsung | HR mengubah rekening lewat berkas pegawai; ditolak. Lewat permohonan, pembuat tidak bisa memverifikasi sendiri | `HRD-DEC-052` |
| `AC-WFC-08` | Atasan tidak melihat data sensitif dan bukan-bawahan | Login sebagai atasan; gaji, rekening, NIK tidak tampil; profil bukan-bawahan menjawab 403 | `HRD-DEC-053` |
| `AC-WFC-09` | Batch data awal hanya sekali per pegawai | Masukkan pegawai yang sudah ada di batch disetujui ke batch baru; ditolak | `HRD-DEC-054` |
| `AC-WFC-10` | Tidak ada edit langsung di tabel lintas-pegawai | Periksa keenam layar; tidak ada tombol edit atau hapus penempatan | `HRD-DEC-055` |
| `AC-WFC-11` | SK diterapkan utuh pada tanggal berlaku | SK berisi unit, jabatan, atasan disetujui; pada tanggal berlaku ketiganya berubah bersamaan, yang lama ditutup sehari sebelumnya | `HRD-DEC-048` |
| `AC-WFC-12` | Pembuat SK tidak dapat menyetujuinya, dan scan SK wajib | Pembuat mencoba menyetujui; ditolak. Ajukan tanpa scan; ditolak | `HRD-DEC-056` |
| `AC-WFC-13` | SK hanya batal sebelum berlaku | Batalkan SK `Dijadwalkan` dengan persetujuan; penempatan tidak berubah. Batalkan SK `Berlaku`; ditolak | `HRD-DEC-057` |

**Yang sengaja ditinggalkan karena di luar scope:** seluruh daftar "Di luar scope" pada bagian
31.3, termasuk siklus kontrak (05), perhitungan gaji (10), kredensial klinis (14), dan delegasi
persetujuan selama Plt (21).

**Artefak hilir yang kini tertinggal dari decision log.** `blueprint-manifest.md` **sengaja tidak
diubah** pada pass ini: `input_revision_hash` dan `decision_revision: 15` tetap menunjuk dasar
desain lama, sehingga selisihnya terdeteksi. Artefak berikut perlu diperbarui
`design-business-module`: `02-backend-architecture.md`, `03-frontend-architecture.md`,
`04-prd-to-mvp.md`, `data/data-dictionary.md`, kelima berkas `contracts/`,
`flows/01-employee-administration.md`, dan `testing/acceptance-test-matrix.md`. Tanda ✅ pada
`FE-HRD-002` dan `BE-HRD-003` di roadmap perlu ditinjau ulang (`HRD-TF-011`).

### 31.9 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `16`; bagian 31 ditambahkan |

**Tidak ada file source, migration, entity, controller, database, seed, maupun frontend yang
diubah pada pass ini.**

---

## 32. Amendment Pass — Workforce Planning & Staffing (`S-D1`), 2 November 2026

| Field | Isi |
| --- | --- |
| Mode | **Amendment pass**. Blueprint sudah memuat keputusan `approved`, sehingga keputusan lama tidak ditimpa; pass ini hanya menambah |
| Pemicu | Pengguna meminta bab **03. Workforce Planning & Staffing** pada Buku Panduan dijadikan bahan pembaruan blueprint modul HR |
| Acuan bisnis | `docs/Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` bab 03, baris 269–349 |
| Backend | `NewQuilvianSystemBackend`, branch `MHamzah`, HEAD `396c8363`. Working tree punya perubahan belum di-commit pada `MasterData/AttendanceAndSchedule/DTOs/*` — tidak menyentuh `WorkforcePlanning` |
| Frontend | `QuilvianSystemFrontendDev`, branch `HamzahV2`, HEAD `9c4000724` |
| Database | `QuilvianNewDevHamzah`, dibaca **read-only** lewat `psycopg2` |
| Capability map | `01-existing-capability-map.md` revisi `1.2`. Bagian 1–13 berstatus `STALE` untuk domain di luar Workforce Core. Fakta `WorkforcePlanning` pada bagian 32.2 diperiksa **langsung pada HEAD di atas**; isi folder model tidak berubah sejak commit `f958e7c0` (26 Juli 2026), sehingga temuan `HRD-CAP-19` masih berlaku |
| Owner keputusan | Pengguna sebagai pemilik teknis dan produk (`HRD-DEC-015`) |

**Batas pass ini:** dokumentasi dan wawancara saja. Tidak ada source aplikasi, migration,
database, seed, maupun frontend yang diubah.

### 32.1 Kenapa pass ini dibuka

Slice `S-D1` (Perencanaan Tenaga Kerja) berstatus `BLOCKED` sejak 27 Agustus 2026 karena dua hal:
`HRD-DEC-004` mengizinkan model datanya diturunkan ulang dari proses bisnis rumah sakit, dan
`HRD-Q-05` belum menjawab apakah tabelnya sudah berisi data. Saat itu belum ada acuan proses
bisnis yang cukup untuk menurunkan ulang model tersebut. Bab 03 Buku Panduan kini menyediakan
acuan itu. Pass ini mengubah acuan tersebut menjadi keputusan yang dapat diuji.

### 32.2 Fakta hasil audit

> **Catatan penomoran, 3 November 2026.** Fakta pada tabel ini semula bernomor `HRD-TF-020` s.d.
> `HRD-TF-030`. Nomor `HRD-TF-020` dan `HRD-TF-021` ternyata sudah lebih dulu dipakai
> `01-existing-capability-map.md` bagian 14.4 (revisi `1.2`, 2 November 2026) untuk temuan lain, dan
> dirujuk `docs/issue/issue-001-*` serta `flowcharts/administrasi-kepegawaian.md`. Agar tidak ada satu
> ID dengan dua arti, seluruh fakta bagian 32 digeser dua nomor menjadi `HRD-TF-022` s.d. `HRD-TF-032`,
> termasuk setiap rujukannya pada bagian 32 dan `01-prerequisite-readiness.md` bagian 4. Isi fakta tidak
> berubah. `HRD-TF-020` dan `HRD-TF-021` tetap milik capability map.

| ID | Type | Temuan | Bukti | Klasifikasi |
| --- | --- | --- | --- | --- |
| `HRD-TF-022` | Fact | Domain `WorkforcePlanning` berisi **11 model**. Sepuluh di antaranya **tidak punya controller, service, maupun DTO**; mereka hanya dirujuk oleh model lain, konfigurasi EF, dan `ApplicationDbContext`. Frontend tidak punya satu pun layar perencanaan tenaga, formasi, gap, atau permintaan headcount | BE `Areas/Corporate/HumanResource/WorkforcePlanning/Models/*.cs` @ `396c8363`; pencarian `manpower`, `headcount`, `staffing`, `workforce-planning` pada FE `src/**` @ `9c4000724` → 0 berkas | `MISSING` |
| `HRD-TF-023` | Conflict | `MstWorkforceRequirement` berada di folder `WorkforcePlanning`, tetapi isinya **bukan kebutuhan jumlah tenaga**. Ia adalah daftar **persyaratan berkas dan kualifikasi** per jenis tenaga — kategori `Document`, `Education`, `License`, `ClinicalPrivilege`, `BankAccount`, dan seterusnya — dengan isian `IsFileRequired`, `IsExpiredDateRequired`, `IsVerificationRequired`. Ia sudah dilayani `WorkforceRequirementController` dan layar `/hr/master-data/workforce-requirement`. Isi tabel: 1 baris kategori `License` | BE `MasterData/Workforce/Controllers/WorkforceRequirementController.cs` baris 23, 40–56 @ `396c8363`; FE `src/app/hr/master-data/workforce-requirement/` | `READY TO REUSE` sebagai master persyaratan berkas. **MUST NOT** dipakai sebagai sumber "berapa tenaga yang dibutuhkan" |
| `HRD-TF-024` | Fact | Pada database dev, **seluruh sepuluh tabel perencanaan tenaga berisi 0 baris**: `MstPositionHeadcountPlan`, `MstShiftSkillRequirement`, `MstStaffingRatio`, `MstStaffingStandard`, `TrxAnnualManpowerPlan`, `TrxManpowerPlanDetail`, `TrxStaffingGapAnalysis`, `TrxHeadcountRequest`, `TrxDailyStaffingRequirement`, `TrxWorkforceAllocation`. Tabel tetangga juga kosong: `TrxJobRequisition` 0, `TrxEmergencyStaffingRequest` 0, `TrxShiftAssignment` 0. Bukti ini **hanya** berlaku untuk database dev; database lain belum diperiksa | Query hitung baris read-only pada `QuilvianNewDevHamzah`, 2 November 2026 | Bahan `HRD-Q-69` dan `HRD-Q-05` |
| `HRD-TF-025` | Fact | Model kandidat yang ada sudah memetakan hampir seluruh langkah bab 03: standar kebutuhan tenaga (`MstStaffingStandard`, jenis `FixedHeadcount`, `WorkloadBased`, `RatioBased`, `ServiceCoverage`, `Custom`), rasio (`MstStaffingRatio`, pembulatan `Ceiling`/`Floor`/`Nearest`), komposisi keahlian per shift (`MstShiftSkillRequirement`), formasi per jabatan per tahun (`MstPositionHeadcountPlan`), rencana tahunan beserta rinciannya (`TrxAnnualManpowerPlan`, `TrxManpowerPlanDetail`), analisis selisih (`TrxStaffingGapAnalysis`), permintaan tambahan tenaga (`TrxHeadcountRequest`, jenis `Additional`, `Replacement`, `Temporary`, `Project`, `Seasonal`), kebutuhan harian per shift (`TrxDailyStaffingRequirement`), dan alokasi orang ke kebutuhan harian (`TrxWorkforceAllocation`). Seluruh status ditulis sebagai teks bebas tanpa daftar baku | BE `WorkforcePlanning/Models/*.cs` @ `396c8363` | Kandidat sesuai `HRD-DEC-004` — bukan jawaban |
| `HRD-TF-026` | Fact | Titik sambung ke sub-modul tetangga **sudah ada di skema**: `TrxJobRequisition` (Rekrutmen) punya `AnnualManpowerPlanId`, `ManpowerPlanDetailId`, dan `HeadcountRequestId`. `TrxShiftAssignment` (Penjadwalan) punya `DailyStaffingRequirementId` dan `ShiftSkillRequirementId`. `TrxWorkforceAllocation` merujuk `WfpOrganizationAssignment` (Workforce Core) | BE `RecruitmentManagement/Models/TrxJobRequisition.cs` baris 21–23, 97; `SchedulingManagement/Models/TrxShiftAssignment.cs` baris 28–29 @ `396c8363` | Titik sentuh |
| `HRD-TF-027` | Fact | **Tumpang tindih pada model kandidat.** (a) `MstPositionHeadcountPlan` dan `TrxManpowerPlanDetail` sama-sama menyimpan headcount saat ini, dianggarkan, dan target per jabatan per tahun; `MstPositionHeadcountPlan` ber-prefix master tetapi punya siklus status `Draft`/`Proposed`/`Approved`/`Closed`/`Cancelled` layaknya transaksi. (b) `TrxDailyStaffingRequirement` + `TrxWorkforceAllocation` beririsan dengan `TrxShiftAssignment` dan `TrxEmergencyStaffingRequest` milik Penjadwalan (`HRD-DEC-026`) | Perbandingan properti antar model @ `396c8363` | Bahan `HRD-Q-68`, `HRD-Q-72` |
| `HRD-TF-028` | Fact | **Data masukan untuk menghitung "tenaga tersedia" belum ada.** `WfpPositionAssignment` 0 baris, sedangkan `WfpOrganizationAssignment` 55 baris. Master pendukung tersedia: `MstPosition` 31, `MstDepartment` 10, `MstOrganizationUnit` 5, `MstProfession` 10, `MstCompetency` 3, `MstCostCenter` 5, `MstShift` 4. Selisih per jabatan tidak dapat menghasilkan angka yang bermakna sebelum batch data awal `HRD-DEC-054` (`S-A1`) selesai | Query hitung baris read-only, 2 November 2026 | Dependency ke `S-A1` |
| `HRD-TF-029` | Fact | Model kandidat menyimpan angka biaya: `AverageMonthlyCost`, `EstimatedAnnualCost`, `TotalEstimatedAnnualCost`, `ApprovedBudgetAmount`, `EstimatedMonthlyCost`. Angka ini adalah **anggaran agregat**, bukan gaji perorangan, sehingga `HRD-DEC-033` tidak otomatis berlaku | `TrxAnnualManpowerPlan.cs`, `TrxManpowerPlanDetail.cs`, `TrxHeadcountRequest.cs` @ `396c8363` | Bahan `HRD-Q-75` |
| `HRD-TF-030` | Fact | Repository mengenal **lingkungan staging dan produksi**: workflow `dev-to-staging.yml` dan `staging-to-production.yml`; yang kedua punya gerbang manual `database_ready` ("Production database is ready for this exact release"). Connection string kedua lingkungan **tidak** ada di repository — `appsettings.json` berisi `Database=DO_NOT_CONNECT`, hanya `appsettings.Development.json` yang menunjuk `QuilvianNewDevHamzah`. Isi tabel di staging dan produksi **tidak dapat diperiksa** dari sesi ini | BE `.github/workflows/staging-to-production.yml` baris 17–18, 57–63; `appsettings.json`; `appsettings.Development.json` @ `396c8363` | Bahan `HRD-Q-69` |
| `HRD-TF-031` | Fact | **Belum ada cara membedakan jenis dan porsi kerja tenaga.** (a) Tidak ada kolom porsi kerja (*FTE*, misalnya 0,5 untuk paruh waktu) pada penempatan organisasi, penempatan jabatan, maupun profil workforce. (b) Master `MstWorkforceType` hanya berisi `Legacy Employee`, `Legacy Doctor`, `Legacy External User`; `MstEmploymentType` hanya `Legacy Employment Type`; `MstWorkerSource` kosong. Akibatnya tenaga tetap, kontrak, paruh waktu, alih daya, dan dokter mitra belum dapat dibedakan. (c) `WfpPositionAssignment.AssignmentType` sudah mengenal `Substantive`, `Acting`, `Functional`, `Project`, `Temporary`. (d) Dari 55 penempatan organisasi berjenis `Primary`, 12 bertanda `IsPrimary = false` — sisa pola `HRD-TF-013` | BE `WorkforceCore/Models/WfpPositionAssignment.cs` baris 32–33; `WfpOrganizationAssignment.cs` baris 33–42; `MasterData/Workforce/Models/MstWorkforceProfile.cs` @ `396c8363`; query read-only 3 November 2026 | Bahan `HRD-Q-71`; dependency ke 01 dan 02 |
| `HRD-TF-032` | Fact | Master `MstSalaryGrade` sudah menyimpan **gaji minimum, tengah, dan maksimum per grade** (`MinimumSalary`, `MidpointSalary`, `MaximumSalary`), terhubung ke `MstEmployeeGrade`, bertanggal berlaku, dan dilayani `SalaryGradeController` dengan hak akses `SalaryGrade : Read`. Isi database dev: 5 baris. Sebaliknya, penetapan gaji perorangan `WfpSalaryAssignment` masih 0 baris | BE `MasterData/PayrollAndBenefit/Models/MstSalaryGrade.cs` baris 13–39; `Controllers/SalaryGradeController.cs` baris 17, 46 @ `396c8363`; query read-only 3 November 2026 | Bahan `HRD-Q-75` |

### 32.3 Batas scope — disetujui lewat `HRD-DEC-058`

Draf di bawah dikonfirmasi pengguna tanpa koreksi pada 2 November 2026, bersama jawaban opsi A
atas `HRD-Q-68`. Rinciannya ada pada bagian 32.7.

**Kalimat batas scope:** sub-modul ini mengatur berapa tenaga yang dibutuhkan setiap
unit — jumlah, profesi, kompetensi, dan kapan — membandingkannya dengan tenaga yang benar-benar
ada, lalu mengubah selisih yang disetujui menjadi permintaan tambahan tenaga yang siap diteruskan
ke rekrutmen.

**Di dalam scope:**

1. Standar kebutuhan tenaga per unit dengan metode yang dapat dikonfigurasi, berversi, dan
   bertanggal berlaku.
2. Komposisi keahlian minimum (*skill mix*) per unit dan per shift, sebagai **aturan**.
3. Formasi jabatan per unit per tahun.
4. Rencana kebutuhan tenaga tahunan beserta rinciannya dan persetujuannya.
5. Analisis selisih kebutuhan terhadap tenaga yang tersedia.
6. Permintaan tambahan tenaga (*headcount request*) beserta persetujuannya.
7. Serah terima permintaan yang disetujui ke rekrutmen, dan penelusuran sampai posisi terisi.

**Di luar scope — untuk modul lain:**

| Kebutuhan | Pemilik | Titik sentuh dengan sub-modul ini |
| --- | --- | --- |
| Master unit, jabatan, profesi, spesialisasi, kompetensi, cost center, shift | 01 Master Data HR | Hanya merujuk master yang aktif |
| Siapa menduduki unit dan jabatan apa | 02 Workforce Core (`HRD-DEC-047`) | Dibaca untuk menghitung tenaga tersedia |
| Requisition, lowongan, kandidat, seleksi, offer, hiring | 04 Rekrutmen (`S-D2`) | Requisition merujuk permintaan headcount yang disetujui |
| Penyusunan roster, penugasan shift, penggantian, tenaga darurat, siaga, **serta kebutuhan tenaga harian per tanggal dan alokasi orang ke shift** | 06 Penjadwalan (`HRD-DEC-026`, `HRD-DEC-058`) | 06 membaca standar dan skill mix dari sub-modul ini untuk memeriksa roster; 03 menerima ringkasan kekurangan tenaga per periode sebagai bahan perencanaan |
| Saldo dan jadwal cuti | 08 Cuti | Dibaca untuk menghitung tenaga yang sedang cuti panjang |
| Kompetensi pegawai dan pelatihan | 16 Learning & Competency | Dibaca untuk menghitung tenaga yang memenuhi kompetensi |
| Kredensial dan kewenangan klinis | 14 — `BLOCKED` | Tidak disentuh |
| Persyaratan berkas per jenis tenaga (`MstWorkforceRequirement`) | 01 Master Data HR (`HRD-TF-023`) | Tidak dipakai sebagai kebutuhan jumlah tenaga |
| Perhitungan biaya gaji riil | 10 Payroll | Tidak dipakai; biaya pada rencana adalah estimasi anggaran |

### 32.4 Bentuk blueprint

Bentuk blueprint **tetap `SINGLE`** sesuai `HRD-DEC-003` (`approved`). Pass ini mengisi slice
`S-D1` dan tidak membuka sub-blueprint baru. `shape_decided_by: USER` lewat keputusan lama,
sehingga tidak ditanyakan ulang.

### 32.5 Keputusan lama yang tetap mengikat dan tidak ditanyakan ulang

| Keputusan | Isi singkat | Pengaruh pada pass ini |
| --- | --- | --- |
| `HRD-DEC-004` | Domain tanpa controller diturunkan ulang dari proses bisnis; model existing hanya kandidat | Sebelas model pada `HRD-TF-025` boleh digabung, dipecah, atau dibuang saat desain |
| `HRD-DEC-019` | `Mst` untuk master, `Hrd` untuk entity operasional baru, `Trx` di-ratchet saat disentuh | Entity transaksi perencanaan yang dipakai wajib ber-prefix `Hrd` |
| `HRD-DEC-026` | Roster, penugasan shift, penggantian, tenaga darurat, dan siaga adalah target Penjadwalan | Tidak dipindah ke sub-modul ini |
| `HRD-DEC-031` | Penyetuju **MUST** berbeda dari pembuat; unit satu petugas dieskalasi | Berlaku untuk persetujuan rencana dan permintaan headcount |
| `HRD-DEC-034` | Rantai persetujuan bawaan per jenis transaksi, bukan satu untuk semua | Rantai rencana tahunan dan permintaan headcount ditanyakan pada `HRD-Q-74` |
| `HRD-DEC-047`, `HRD-DEC-049` | Penempatan berlaku-efektif adalah sumber kebenaran; satu penempatan utama per jenis per tanggal | Dasar menghitung tenaga tersedia (`HRD-Q-71`) |
| `HRD-DEC-048` | Mutasi dan promosi dijalankan sebagai dokumen SK | Dasar redistribusi internal (`HRD-Q-77`) |

### 32.6 Pertanyaan terbuka pass ini

Pertanyaan diajukan satu per satu. Status setiap baris diperbarui ketika pengguna menjawab.
Nilai klinis seperti "rasio perawat ICU 1:1" **bukan** pertanyaan pass ini: sistem hanya
menyediakan tempat menyetelnya, sedangkan nilainya diputuskan pemilik klinis rumah sakit.

| ID | Pertanyaan | Owner | Memblokir | Status |
| --- | --- | --- | --- | --- |
| `HRD-Q-68` | Batas scope sub-modul 03, terutama: kebutuhan tenaga **harian per shift** milik 03 atau 06 Penjadwalan? | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-058` |
| `HRD-Q-69` | Selain database dev, adakah database lain (staging/produksi/impor V1) yang mungkin sudah berisi data perencanaan tenaga? Menentukan penutupan `HRD-Q-05` untuk `S-D1` | Pengguna / pemilik database | `DESIGN` untuk `S-D1` | `resolved` — `HRD-DEC-059` |
| `HRD-Q-70` | Metode standar kebutuhan tenaga mana yang wajib pada rilis pertama. *Pertanyaan "siapa mengesahkan standar" dipindah ke `HRD-Q-74` agar satu pertanyaan satu keputusan* | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-060` |
| `HRD-Q-71` | Definisi "tenaga tersedia": siapa yang dihitung dan siapa yang dikurangi (paruh waktu, rangkap/Plt, cuti panjang, masa orientasi, alih daya, dokter mitra) | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-061` |
| `HRD-Q-72` | Formasi jabatan dan rencana tahunan: satu objek atau dua, dan bagaimana formasi berubah di tengah tahun | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-062` |
| `HRD-Q-73` | Permintaan headcount wajib berasal dari rencana/selisih yang disetujui, atau boleh mendadak (mis. pengganti pegawai resign) dengan persetujuan pengecualian | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-063` |
| `HRD-Q-74` | Rantai persetujuan **standar kebutuhan tenaga**, rencana tahunan, dan permintaan headcount, termasuk peran Finance/anggaran dan Direktur | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-064` |
| `HRD-Q-75` | Siapa boleh melihat angka biaya dan anggaran (`HRD-TF-029`) | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-065` |
| `HRD-Q-76` | Serah terima ke rekrutmen: satu permintaan → satu atau banyak requisition, siapa membuatnya, dan kapan permintaan dianggap terpenuhi. *Pembatalan dipindah ke `HRD-Q-81`* | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-066` |
| `HRD-Q-77` | Redistribusi internal sebagai jalan pemenuhan selisih (contoh ICU: 4 rekrut baru + 2 pindahan) | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-067` |
| `HRD-Q-78` | Revisi rencana tahunan yang sudah disetujui di tengah tahun | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-068` |
| `HRD-Q-79` | Selisih dihitung langsung setiap kali dibuka, atau disimpan sebagai potret per tanggal | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-069` |
| `HRD-Q-80` | Formasi awal: bagaimana formasi pertama diisi untuk unit dan jabatan yang sudah berjalan, dan siapa yang menyetujuinya. Lahir dari `HRD-DEC-062` | Pengguna | `IMPLEMENTATION` | `resolved` — `HRD-DEC-070` |
| `HRD-Q-81` | Pembatalan dan kedaluwarsa permintaan headcount yang sudah disetujui, termasuk bila lowongan sudah dibuka. Dipecah dari `HRD-Q-76` | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-071` |

Daftar ini dapat bertambah bila jawaban pengguna memunculkan pertanyaan turunan.

### 32.7 Keputusan yang lahir pada pass ini

#### `HRD-DEC-058` — Sub-modul 03 memegang aturan kebutuhan tenaga; Penjadwalan menjalankannya setiap hari

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-68` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 — memilih opsi A yang direkomendasikan, dan mengonfirmasi daftar scope bagian 32.3 tanpa koreksi |
| Bukti pemicu | `HRD-TF-026`, `HRD-TF-027` (b) |

**Isi keputusan.** Batas scope pada bagian 32.3 berlaku. Pembagian kerja dengan 06 Penjadwalan
adalah sebagai berikut:

| Aturan | Bunyi |
| --- | --- |
| `WFP_OWNS_STANDARD` | Sub-modul 03 adalah **satu-satunya** tempat menyetel standar kebutuhan tenaga dan komposisi keahlian minimum per unit dan per shift. Penjadwalan **MUST NOT** membuat aturan minimum tenaga sendiri |
| `SCHEDULING_OWNS_DAILY` | Kebutuhan tenaga per tanggal, alokasi orang ke shift, deteksi kekurangan tenaga pada roster, penggantian, dan tenaga darurat adalah milik 06 Penjadwalan. Sub-modul 03 **MUST NOT** mencatat siapa bertugas pada shift tertentu |
| `SCHEDULING_READS_STANDARD` | Saat roster disusun dan sebelum diterbitkan, Penjadwalan membaca standar yang berlaku pada tanggal shift itu dari sub-modul 03 |
| `WFP_RECEIVES_SHORTAGE_SUMMARY` | Sub-modul 03 menerima **ringkasan** kekurangan tenaga per unit per periode dari Penjadwalan sebagai bahan perencanaan, bukan rincian per orang per shift |
| `DAILY_MODELS_MOVE_TO_SCHEDULING` | `TrxDailyStaffingRequirement` dan `TrxWorkforceAllocation` tidak dirancang pada `S-D1`. Keduanya menjadi kandidat milik 06 yang boleh digabung dengan `TrxShiftAssignment` atau dibuang saat desain Penjadwalan |

**Contoh.** Standar ICU di sub-modul 03: shift malam minimal 3 perawat, minimal 1 di antaranya
berkompetensi ICU, berlaku mulai 1 Desember 2026.

| Langkah | Terjadi di | Isi |
| --- | --- | --- |
| 1 | 03 | Standar di atas disetel dan disahkan |
| 2 | 06 | Kepala ruangan menyusun roster Desember: malam 5 Desember diisi Rina (kompeten ICU), Budi, Sari |
| 3 | 06 | Pemeriksaan roster lolos: 3 perawat, 1 kompeten ICU |
| 4 | 06 | Rina cuti mendadak. Shift malam 5 Desember ditandai **kurang tenaga**: tinggal 2 orang dan tidak ada yang kompeten ICU. Kepala ruangan mencari pengganti atau mengajukan tenaga darurat |
| 5 | 03 | Akhir Desember, sub-modul 03 menerima ringkasan "ICU: 9 shift kurang tenaga". Angka ini menjadi bahan rencana kebutuhan tahun berikutnya |

**Akibat yang harus dirancang kemudian (bukan diputuskan di sini):** bentuk kontrak baca standar
dari Penjadwalan ke sub-modul 03; bentuk ringkasan kekurangan tenaga beserta periodenya;
pemeriksaan standar pada roster masuk cakupan target `HRD-DEC-026`; nasib dua tabel harian
diputuskan saat desain Penjadwalan, bukan pada `S-D1`.

#### `HRD-DEC-059` — `HRD-Q-05` ditutup untuk `S-D1`, dengan pengaman tabel kosong pada setiap migration

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-69`; `HRD-Q-05` **hanya untuk sepuluh tabel `WorkforcePlanning`**. Untuk `S-D2` s.d. `S-D5`, `HRD-Q-05` tetap terbuka |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-02 — memilih opsi A yang direkomendasikan |
| Bukti | `HRD-TF-022` (tidak ada API yang dapat menulis), `HRD-TF-024` (0 baris di database dev), `HRD-TF-030` (staging dan produksi tidak dapat diperiksa dari sesi ini), ditambah pernyataan pengguna bahwa tidak ada impor manual atau skrip ke tabel-tabel ini |

**Isi keputusan.** Sepuluh tabel perencanaan tenaga pada `HRD-TF-024` dianggap **kosong di
seluruh lingkungan**. `S-D1` boleh dirancang dengan penurunan ulang bebas sesuai `HRD-DEC-004`:
model lama boleh digabung, dipecah, diganti nama, atau dibuang. Karena isi staging dan produksi
tidak diperiksa langsung, anggapan itu dijaga oleh pengaman berikut.

| Aturan | Bunyi |
| --- | --- |
| `EMPTY_TABLE_GUARD` | Setiap migration yang mengubah struktur, mengganti nama, atau membuang salah satu dari sepuluh tabel itu **MUST** lebih dulu memeriksa jumlah barisnya. Bila ada satu baris saja, migration **MUST** berhenti dengan pesan galat yang menyebut nama tabel dan jumlah barisnya, tanpa mengubah apa pun |
| `GUARD_FAILURE_REOPENS_DECISION` | Bila pengaman itu berhenti di lingkungan mana pun, `HRD-DEC-059` kembali menjadi `draft`, dan desain wajib menambah pemetaan data lama sebelum migration dijalankan ulang |
| `PRODUCTION_GATE_CHECK` | Rilis produksi yang membawa migration tersebut melewati gerbang `database_ready` pada `staging-to-production.yml`, disertai hasil hitung baris kesepuluh tabel di produksi |
| `NO_GUARD_BYPASS` | Pengaman **MUST NOT** dimatikan, dilewati, atau diganti `DROP ... CASCADE` demi memperlancar rilis |

**Contoh.** Desain `S-D1` menggabungkan `MstPositionHeadcountPlan` ke rincian rencana tahunan
yang baru, lalu membuang tabel lamanya.

| Lingkungan | Isi `MstPositionHeadcountPlan` | Hasil migration |
| --- | --- | --- |
| Dev | 0 baris | Berjalan, tabel lama dibuang |
| Staging | 0 baris | Berjalan |
| Produksi — skenario aman | 0 baris | Berjalan |
| Produksi — skenario tak terduga | 12 baris hasil impor Excel | **Berhenti**: "Tabel MstPositionHeadcountPlan berisi 12 baris; migration dibatalkan". Tidak ada data hilang; keputusan dibuka ulang |

**Yang perlu diperbarui di luar decision log (bukan oleh pass ini):** `01-prerequisite-readiness.md`
mencatat bukti di atas sebagai dasar perubahan status `S-D1`; `MODULE-STATUS.md`,
`roadmap/00-slice-roadmap.md` bagian `S-D1`, dan `roadmap/backend-roadmap.md` `BE-HRD-017`
menyesuaikan status terkunci karena `HRD-Q-05`. Perubahan status dilakukan
`manage-module-blueprint` setelah pass ini selesai. Aturan manifest bahwa status `BLOCKED` hanya
boleh naik dengan bukti yang tercatat tetap dihormati.

#### `HRD-DEC-060` — Rilis pertama memuat tiga metode standar; Analisis Beban Kerja menyusul

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-70` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | Buku Panduan bab 03 "Yang harus dipahami developer"; `HRD-TF-025` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `MVP_METHODS` | Rilis pertama menyediakan tiga metode: **jumlah tetap/minimum**, **rasio terhadap beban**, dan **cakupan layanan**. Metode dipilih per standar, sehingga tiap unit boleh memakai metode berbeda |
| `ABK_LATER_SLICE` | **Analisis Beban Kerja (ABK)** — kebutuhan dihitung dari total jam kegiatan dibagi waktu kerja efektif — ditunda ke slice berikutnya. Unit yang memakai ABK menghitungnya di luar sistem, lalu memasukkan hasilnya sebagai jumlah tetap/minimum |
| `METHOD_EXTENSIBLE` | Metode baru **MUST** dapat ditambahkan tanpa merombak standar dan rencana yang sudah ada. Aturan metode **MUST NOT** ditulis sebagai percabangan tetap di source, sejalan dengan pola `HRD-DEC-043` |
| `MANUAL_WORKLOAD_INPUT` | Angka beban untuk metode rasio — misalnya rata-rata pasien terisi per hari — **diisi manual** per unit per periode, beserta keterangan sumbernya. Penarikan otomatis dari data bed atau kunjungan pasien ditunda karena `HRD-DEP-005` masih `UNKNOWN` |
| `SHIFT_TO_HEADCOUNT_CONVERSION` | Untuk unit yang berjalan bergiliran, kebutuhan per shift diubah menjadi kebutuhan orang dengan jumlah shift per hari dan **faktor cadangan** (*relief factor*) untuk libur dan cuti. Faktor cadangan disetel per standar |
| `CALCULATION_IS_RECOMMENDATION` | Hasil hitungan adalah **angka rekomendasi** dan **MUST** ditampilkan beserta rincian hitungnya. Kepala unit boleh mengusulkan angka lain di rencana tahunan dengan alasan tertulis. Angka yang berlaku ditetapkan lewat persetujuan (`HRD-Q-74`), bukan oleh rumus |
| `CLINICAL_VALUES_NOT_DECIDED_HERE` | Nilai seperti rasio perawat ICU atau jumlah dokter jaga IGD adalah kebijakan rumah sakit. Sistem hanya menyimpan, memberi versi, dan memberi tanggal berlaku; isinya diputuskan pemilik yang berwenang |

**Contoh perhitungan ketiga metode.** Angka di bawah hanya contoh, bukan kebijakan.

| Unit | Metode | Isian | Rincian hitung | Rekomendasi |
| --- | --- | --- | --- | --- |
| Farmasi Rawat Jalan | Jumlah tetap/minimum | Minimal 4 apoteker | — | 4 |
| ICU | Rasio terhadap beban | Rasio 1 perawat : 1 pasien; rata-rata 7 pasien terisi; 3 shift; faktor cadangan 1,5 | 7 ÷ 1 = 7 per shift; 7 × 3 = 21; 21 × 1,5 = 31,5 | 32 bila pembulatan ke atas |
| IGD | Cakupan layanan | 24 jam, 3 shift, 2 dokter per shift, faktor cadangan 1,5 | 3 × 2 = 6; 6 × 1,5 = 9 | 9 |

Kepala ICU lalu mengusulkan 30, bukan 32, dengan alasan "2 bed dialihkan menjadi HCU mulai Juli".
Angka 30 itulah yang diajukan untuk disetujui; angka 32 tetap tersimpan sebagai rekomendasi
pembanding.

**Yang belum ditetapkan di sini:** cara pembulatan bawaan (model kandidat sudah punya pilihan
`Ceiling`, `Floor`, `Nearest`, `NoRounding` per standar) dan nilai faktor cadangan bawaan. Keduanya
disetel per standar oleh pemilik standar, bukan ditetapkan sistem.

#### `HRD-DEC-061` — Tenaga tersedia dihitung dalam porsi kerja, hanya dari penempatan utama, dan ditampilkan berlapis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-71` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | Buku Panduan bab 03 "HR membandingkan kebutuhan dengan tenaga aktif, vacancy, cuti panjang, turnover dan kompetensi"; `HRD-TF-028`, `HRD-TF-031` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `REFERENCE_DATE` | Tenaga tersedia selalu dihitung **per tanggal acuan** yang tercatat, misalnya 1 Januari 2027 untuk rencana tahun 2027. Angka tanpa tanggal acuan **MUST NOT** ditampilkan |
| `FTE_BASED_COUNT` | Tenaga dihitung dalam **porsi kerja** (*FTE*). Penuh waktu = 1; paruh waktu sesuai porsinya, misalnya 0,5. Bila porsi kerja belum diisi, nilainya dianggap 1 |
| `PRIMARY_PLACEMENT_ONLY` | Yang dihitung hanya **penempatan utama** yang aktif pada tanggal acuan (`HRD-DEC-047`, `HRD-DEC-049`). Rangkap dan Plt **MUST NOT** dihitung di unit kedua; di sana hanya tampil sebagai informasi. Satu orang **MUST NOT** terhitung di dua unit |
| `OUTSOURCE_COUNTED_SEPARATELY` | Tenaga alih daya dan dokter mitra dihitung pada lapisan tersendiri. Mereka ikut menutup kebutuhan **hanya** bila standar unit itu menyatakannya |
| `LAYERED_AVAILABILITY` | Sistem menampilkan lapisan: **terisi**; **akan kosong** dalam periode; **tidak tersedia sementara** karena cuti yang lamanya mencapai batas hari tertentu; **belum memenuhi kompetensi**; **rangkap/Plt** sebagai informasi; dan **alih daya** |
| `THREE_GAP_TYPES` | Dari lapisan itu diturunkan tiga gap dengan tindak lanjut berbeda: **gap permanen** = kebutuhan − (terisi − akan kosong), ditindaklanjuti dengan permintaan headcount; **gap sementara** = tidak tersedia sementara, ditindaklanjuti dengan pengganti sementara atau roster di 06; **gap kompetensi** = belum memenuhi kompetensi, ditindaklanjuti dengan pelatihan di 16 |
| `UNKNOWN_IS_NOT_ZERO` | Bila data suatu lapisan belum tersedia — misalnya data cuti atau kompetensi — lapisan itu **MUST** tampil "data belum tersedia", bukan 0, dan gap yang bergantung padanya ditandai belum lengkap |

**Contoh dengan data samaran.** ICU, kebutuhan yang disetujui 32, tanggal acuan 1 Januari 2027.

| Orang | Kondisi | Terisi | Lapisan lain |
| --- | --- | ---: | --- |
| 26 perawat | Tetap, penuh waktu, utama di ICU | 26 | — |
| Budi | Paruh waktu 50% | 0,5 | — |
| Dodi | Cuti besar Januari–Maret | 1 | Tidak tersedia sementara: 1 |
| Rani | Masih orientasi, belum lulus kompetensi ICU | 1 | Belum memenuhi kompetensi: 1 |
| Tono | Resign efektif 31 Desember | 1 | Akan kosong: 1 |
| Sari | Utama di Rawat Inap, Plt Kepala Ruang ICU | 0 | Rangkap/Plt (info): 1 |
| 2 orang | Alih daya dari vendor | 0 | Alih daya: 2 |
| **Jumlah** | | **29,5** | |

| Gap | Hitungan | Tindak lanjut |
| --- | --- | --- |
| Permanen | 32 − (29,5 − 1) = **3,5** | Permintaan headcount; jumlah akhirnya diputuskan lewat persetujuan |
| Sementara | **1** | Pengganti sementara atau roster di 06 |
| Kompetensi | **1** | Pelatihan di 16, bukan rekrutmen |

**Dependency yang lahir dari keputusan ini — dicatat, tidak dirancang di sini:**

| Kebutuhan | Pemilik | Keadaan hari ini |
| --- | --- | --- |
| Kolom porsi kerja pada penempatan | 02 Workforce Core | Belum ada (`HRD-TF-031` a) |
| Isi master jenis tenaga yang nyata: tetap, kontrak, paruh waktu, alih daya, mitra | 01 Master Data HR | Hanya nilai `Legacy` (`HRD-TF-031` b) |
| Penempatan jabatan pegawai yang ada | 02, batch `HRD-DEC-054` | 0 baris (`HRD-TF-028`) |
| Data cuti yang disetujui | 08 Cuti | Tersedia, bentuk baca belum dirancang |
| Hasil kompetensi pegawai | 16 Learning & Competency | Bentuk baca belum dirancang |
| Tanggal berakhir yang sudah pasti: resign disetujui, kontrak berakhir | 20, 05 | Bentuk baca belum dirancang |

**Yang belum ditetapkan di sini:** batas hari cuti yang dianggap "tidak tersedia sementara" —
disetel per kebijakan rumah sakit, bukan oleh sistem — dan apakah kontrak yang mendekati akhir
tetapi belum diputuskan perpanjangannya ikut dihitung "akan kosong".

#### `HRD-DEC-062` — Formasi dan rencana tahunan adalah dua hal terpisah; formasi berubah hanya lewat dokumen yang disetujui

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-72` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-TF-027` (a); Buku Panduan bab 03 "Approved gap harus dapat ditelusuri sampai requisition dan hiring" |

**Isi keputusan.**

| Istilah | Arti yang dikunci |
| --- | --- |
| **Formasi** | Jumlah kursi jabatan yang **sah berlaku** per unit dan jabatan pada suatu tanggal. Formasi adalah angka "kebutuhan yang disetujui" pada hitungan gap `HRD-DEC-061` |
| **Rencana tahunan** | **Dokumen usulan** perubahan kebutuhan tenaga untuk satu tahun — tambah, ganti, kurangi — beserta estimasi anggarannya. Rencana bukan formasi |

| Aturan | Bunyi |
| --- | --- |
| `FORMATION_EFFECTIVE_DATED` | Formasi disimpan berversi dan bertanggal berlaku. Pada satu tanggal, setiap pasangan unit dan jabatan **MUST** punya tepat satu versi formasi yang berlaku |
| `NO_DIRECT_FORMATION_EDIT` | Formasi **MUST NOT** diubah langsung oleh siapa pun, termasuk HR Manager. Perubahan hanya lahir dari dokumen sumber yang disetujui: rencana tahunan, permintaan headcount di luar formasi (`HRD-Q-73`), atau revisi rencana (`HRD-Q-78`) |
| `FORMATION_SOURCE_REQUIRED` | Setiap versi formasi **MUST** menyimpan rujukan ke dokumen sumber yang menyetujuinya, beserta penyetuju dan waktunya |
| `PLAN_APPROVAL_CREATES_VERSION` | Saat rencana tahunan disetujui, sistem membuat versi formasi baru yang berlaku pada tanggal mulai periode rencana |
| `FORMATION_CARRIES_FORWARD` | Versi lama tetap berlaku sampai versi baru menggantikannya. Pergantian tahun tanpa rencana yang disetujui **MUST NOT** membuat formasi kosong |
| `FORMATION_DOES_NOT_MOVE_PEOPLE` | Perubahan formasi **MUST NOT** mengubah penempatan siapa pun. Bila formasi turun di bawah jumlah terisi, selisihnya tampil sebagai **kelebihan**; penyesuaian orang tetap lewat SK (`HRD-DEC-048`) |

**Contoh riwayat formasi ICU — jabatan Perawat Pelaksana.**

| Versi | Formasi | Berlaku | Dokumen sumber | Disetujui |
| --- | ---: | --- | --- | --- |
| 1 | 28 | 1 Januari 2026 | Formasi awal (`HRD-Q-80`) | — |
| 2 | 30 | 1 Januari 2027 | Rencana Tahunan 2027 | Desember 2026 |
| 3 | 32 | 1 April 2027 | Permintaan headcount HC-2027-014 (2 bed tambahan) | Maret 2027 |

Pada 15 Februari 2027 formasi yang berlaku adalah 30. Pada 1 Mei 2027 formasi yang berlaku adalah 32.
Bila Rencana 2028 belum disetujui sampai 1 Januari 2028, formasi 32 tetap berlaku.

**Akibat yang harus dirancang kemudian (bukan diputuskan di sini):** model kandidat
`MstPositionHeadcountPlan` dan `TrxManpowerPlanDetail` dipisah perannya sesuai tabel di atas,
dan prefix entity formasi ditentukan saat desain sesuai `HRD-DEC-019`. Formasi awal untuk rumah
sakit yang belum punya data formasi di sistem ditanyakan pada `HRD-Q-80`.

#### `HRD-DEC-063` — Permintaan headcount dibedakan dari formasinya: di dalam formasi lewat jalur biasa, di luar formasi lewat jalur pengecualian

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-73` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | Buku Panduan bab 03 langkah 4–6; `HRD-DEC-062`; model kandidat `TrxHeadcountRequest.RequestType` |

**Isi keputusan.**

| Jenis permintaan | Artinya | Pengaruh ke formasi | Jalur persetujuan |
| --- | --- | --- | --- |
| **Pengganti** | Mengisi kursi yang ditinggalkan atau akan ditinggalkan seseorang | Tidak berubah | Biasa |
| **Tambahan dalam formasi** | Mengisi kursi formasi yang masih kosong | Tidak berubah | Biasa |
| **Tambahan di luar formasi** | Menambah kursi melebihi formasi yang berlaku | Bertambah setelah disetujui | **Pengecualian** — lebih panjang |
| **Sementara** | Mengisi sementara karena seseorang tidak tersedia, dengan tanggal berakhir | Tidak berubah | Biasa |

Rantai "biasa" dan "pengecualian" ditetapkan pada `HRD-Q-74`.

| Aturan | Bunyi |
| --- | --- |
| `REMAINING_SEATS` | **Sisa kursi** = formasi berlaku − (terisi − akan kosong) − jumlah permintaan lain untuk unit dan jabatan yang sama yang masih berjalan atau sudah disetujui tetapi belum terpenuhi. Angka ini dihitung pada saat permintaan diajukan dan diperiksa ulang saat disetujui |
| `NO_DOUBLE_CLAIM_ON_SEATS` | Dua permintaan **MUST NOT** mengklaim kursi yang sama. Contoh: sisa kursi 1,5 dan sudah ada permintaan 1 yang berjalan, maka permintaan "dalam formasi" berikutnya hanya boleh 0,5 |
| `WITHIN_FORMATION_LIMIT` | Permintaan pengganti atau tambahan dalam formasi yang jumlahnya melebihi sisa kursi **MUST** ditolak, dengan pesan yang menyebut sisa kursi. Pemohon mengajukan ulang sebagai tambahan di luar formasi |
| `REPLACEMENT_REFERENCES_SEAT` | Permintaan pengganti **MUST** merujuk orang yang digantikan, dan orang itu sudah tercatat berstatus akan kosong atau sudah keluar |
| `BEYOND_FORMATION_FLAGGED` | Tambahan di luar formasi **MUST** ditandai "melebihi formasi" dan **MUST** disertai alasan tertulis. Setelah disetujui, sistem membuat versi formasi baru sesuai `HRD-DEC-062` |
| `TEMPORARY_HAS_END_AND_REASON` | Permintaan sementara **MUST** menyebut alasan — misalnya orang yang sedang cuti besar — dan tanggal berakhir. Ia **MUST NOT** mengubah formasi |

**Contoh dengan data samaran.** Formasi ICU 2027 untuk Perawat Pelaksana adalah 30.

| Langkah | Kejadian | Terisi − akan kosong | Sisa kursi | Hasil |
| --- | --- | ---: | ---: | --- |
| 1 | Tono resign efektif 31 Desember | 29,5 − 1 = 28,5 | 1,5 | — |
| 2 | Kepala ICU mengajukan 1 pengganti Tono | 28,5 | 1,5 → 0,5 | Jalur biasa; formasi tetap 30 |
| 3 | Kepala ICU mengajukan 1 tambahan "dalam formasi" | 28,5 | 0,5 | **Ditolak**: "Sisa kursi Perawat Pelaksana ICU 0,5" |
| 4 | Kepala ICU mengajukan 1 tenaga sementara Januari–Maret untuk cuti besar Dodi | — | tidak dihitung | Jalur biasa; formasi tetap 30 |
| 5 | Maret 2027: 2 bed baru; Kepala ICU mengajukan +2 "di luar formasi" | — | — | Jalur pengecualian. Setelah disetujui, formasi menjadi 32 mulai 1 April 2027 |

**Yang belum ditetapkan di sini:** apakah jenis `Project` dan `Seasonal` pada model kandidat
dipertahankan sebagai jenis tersendiri atau dilebur ke **Sementara**; dan pembulatan permintaan
pecahan seperti 0,5. Keduanya diputuskan saat desain.

#### `HRD-DEC-064` — Rantai persetujuan berjenjang sesuai dampak: `T9` s.d. `T12`

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-74` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | Buku Panduan bab 03 aktor "Direktur terkait" dan "Finance/Budget untuk headcount cost", langkah 5 "Approval manajemen dan budget"; `HRD-DEC-034`, `HRD-DEC-063` |

**Isi keputusan.** Empat rantai persetujuan bawaan baru melengkapi `T1` s.d. `T8`. Setiap langkah
memakai `ApprovalMode` `Any`.

| ID | Dokumen | Pemrakarsa | Langkah 1 | Langkah 2 | Langkah 3 | Langkah 4 | Finalisasi |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `T9` | Standar kebutuhan tenaga, baru atau versi baru | HR Admin atau Kepala Unit | HR Manager — periksa | Direktur yang membawahi unit — sahkan | — | — | Standar berlaku pada tanggal berlakunya |
| `T10` | Rencana tahunan | HR Admin, menghimpun usulan tiap unit | HR Manager — periksa | Finance — kecukupan anggaran | Direktur Utama — sahkan | — | Versi formasi baru dibuat (`HRD-DEC-062`) |
| `T11` | Permintaan headcount **dalam formasi** dan **sementara** | Kepala Unit | HR site — verifikasi sisa kursi dan data | HR Manager — setuju | — | — | Siap diteruskan ke rekrutmen |
| `T12` | Permintaan headcount **di luar formasi** | Kepala Unit | HR site — verifikasi | HR Manager | Finance — anggaran | Direktur yang membawahi unit | Versi formasi baru dibuat, lalu siap diteruskan ke rekrutmen |

| Aturan | Bunyi |
| --- | --- |
| `APPROVER_MUST_DIFFER_FROM_CREATOR` | Berlaku mutlak pada `T9` s.d. `T12`, sama seperti `T8` (`HRD-DEC-031`). Bila pemrakarsa dan calon penyetuju adalah orang yang sama, langkah itu naik ke penyetuju lebih tinggi yang berwenang, **MUST NOT** menjadi swa-setuju |
| `DIRECTOR_FROM_ORG_STRUCTURE` | "Direktur yang membawahi unit" dibaca dari struktur organisasi pada tanggal pengajuan. Bila tidak dapat ditemukan, langkah itu naik ke Direktur Utama |
| `UNRESOLVED_STEP_FAILS_CLOSED` | Bila penyetuju suatu langkah tidak dapat ditemukan sama sekali — misalnya peran Finance belum dipetakan — dokumen **MUST NOT** diajukan dan langkah itu **MUST NOT** dilewati. Pemohon menerima pesan yang menyebut langkah yang belum punya penyetuju |
| `RECHECK_ON_FINAL_APPROVAL` | Sisa kursi pada `T11` diperiksa ulang pada langkah persetujuan terakhir (`HRD-DEC-063` `REMAINING_SEATS`). Bila sisa kursi sudah tidak cukup karena permintaan lain lebih dulu disetujui, persetujuan **MUST** ditolak sistem dengan pesan yang jelas |
| `BUDGETED_SEATS_SKIP_FINANCE` | `T11` sengaja tidak melewati Finance dan Direktur, karena kursinya sudah dianggarkan lewat formasi yang disetujui `T10` atau `T12` |

**Peran fungsional baru.** Dua peran berikut belum ada pada baseline `HRD-DEC-032` dan berstatus
**`MAPPING_REQUIRED`**. Nama peran aplikasinya **MUST NOT** dikarang; pemetaannya tindakan
administrator.

| Peran fungsional | Dipakai pada | Tugas |
| --- | --- | --- |
| **Finance / Anggaran** | `T10` langkah 2, `T12` langkah 3 | Menilai kecukupan anggaran tenaga kerja |
| **Direktur** — Direktur Utama dan direktur yang membawahi unit | `T9` langkah 2, `T10` langkah 3, `T12` langkah 4 | Mengesahkan kebijakan dan penambahan kursi |

**Contoh dengan data samaran.**

| Dokumen | Jalan persetujuan | Lama yang diharapkan |
| --- | --- | --- |
| Pengganti Tono di ICU (`T11`) | Kepala ICU → HR site memeriksa sisa kursi 1,5 → HR Manager setuju | Pendek; Finance dan Direktur tidak terlibat |
| +2 Perawat Pelaksana untuk bed baru ICU (`T12`) | Kepala ICU → HR site → HR Manager → Finance → Direktur Pelayanan | Lebih panjang; formasi menjadi 32 setelah disetujui |
| Kepala ICU sekaligus pemegang peran HR Manager | Langkah HR Manager naik ke penyetuju lebih tinggi sesuai konfigurasi | Tidak ada swa-setuju |

**Yang belum ditetapkan di sini:** apakah konfigurasi per unit (`HRD-DEC-034`) boleh menghapus
langkah Finance pada `T10` dan `T12`; dan batas waktu atau eskalasi tiap langkah, yang mengikuti
`HRD-DEC-030` (bawaan mati).

#### `HRD-DEC-065` — Biaya rencana dan permintaan dihitung dari tarif standar grade, bukan dari gaji riil

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-75` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-TF-029`, `HRD-TF-032`; `HRD-DEC-033`, `HRD-DEC-044` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `STANDARD_RATE_COST` | Estimasi biaya = porsi kerja × **gaji tengah** (`MidpointSalary`) grade gaji yang berlaku pada tanggal mulai baris itu × jumlah bulan dalam periode |
| `NEVER_FROM_ACTUAL_SALARY` | Perhitungan biaya **MUST NOT** membaca penetapan gaji perorangan (`WfpSalaryAssignment`) maupun data payroll. Angka biaya **MUST NOT** dapat dipakai menebak gaji seseorang |
| `COST_SHOWS_FORMULA` | Angka biaya **MUST** selalu tampil berlabel **estimasi** dan disertai rincian hitungnya |
| `GRADE_REQUIRED_PER_LINE` | Setiap baris rencana dan permintaan **MUST** menyebut grade. Bila grade itu tidak punya grade gaji yang berlaku, biaya tampil "**tarif belum tersedia**", bukan 0 (`UNKNOWN_IS_NOT_ZERO`, `HRD-DEC-061`) |
| `FINANCE_ADJUSTMENT` | Pada langkah Finance di `T10` dan `T12`, Finance boleh menetapkan angka total yang berbeda, misalnya untuk memasukkan tunjangan, dengan alasan tertulis. Estimasi awal dan angka Finance **MUST** sama-sama tersimpan. Langkah Finance **MUST NOT** disetujui selama masih ada baris "tarif belum tersedia" tanpa angka koreksi Finance |

**Siapa boleh melihat angka biaya.**

| Peran | Hak lihat | Alasan |
| --- | --- | --- |
| HR Admin | Ya | Penyusun rencana dan pemeriksa permintaan |
| HR Manager, Finance, Direktur | Ya | Penyetuju pada `T10` s.d. `T12` |
| Kepala Unit | Hanya rencana dan permintaan **unitnya sendiri** | Pemrakarsa perlu tahu dampak biaya usulannya |
| Auditor | Baca saja | Sesuai baseline `HRD-DEC-032` |
| Petugas payroll | **Tidak** | Konsisten dengan `HRD-DEC-044` |

**Contoh dengan data samaran.** Permintaan +2 Perawat Pelaksana ICU di luar formasi, grade III,
mulai 1 April 2027. Gaji tengah grade III yang berlaku Rp 6.500.000 (angka contoh).

| Isian | Nilai |
| --- | --- |
| Rincian hitung | 2 × Rp 6.500.000 × 9 bulan (April–Desember) |
| Estimasi biaya | **Rp 117.000.000** — berlabel estimasi |
| Koreksi Finance | Rp 140.400.000, alasan "ditambah tunjangan shift dan BPJS ±20%" |
| Yang tersimpan | Keduanya, beserta nama Finance dan waktunya |

Contoh kebocoran yang dicegah: formasi Kepala Ruang ICU hanya 1 orang, yaitu Sari. Karena biaya
dihitung dari gaji tengah grade, angka biaya jabatan itu tidak sama dengan gaji Sari dan tidak dapat
dipakai menebaknya.

**Yang perlu diperhatikan saat desain:** angka biaya ini bukan pembacaan gaji perorangan, sehingga
tidak termasuk audit pembacaan gaji sensitif `HRD-DEC-039`. Namun pembaca yang cermat dapat
menurunkan gaji tengah grade dari total biaya. Itu informasi rentang grade, bukan gaji seseorang,
dan diterima oleh keputusan ini.

#### `HRD-DEC-066` — Recruiter membuat requisition dari antrean; permintaan terpenuhi saat penempatan orang baru mulai berlaku

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-76` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | Buku Panduan bab 03 langkah 6–7 dan "Approved gap harus dapat ditelusuri sampai requisition dan hiring"; `HRD-TF-026`; `S-D2` masih `BLOCKED` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `READY_FOR_RECRUITMENT` | Permintaan yang lolos persetujuan terakhir `T11` atau `T12` berstatus **Siap Direkrut** dan masuk antrean Recruiter |
| `RECRUITER_CREATES_REQUISITIONS` | Recruiter membuat **satu atau lebih** requisition dari satu permintaan. Persetujuan **MUST NOT** membuat requisition secara otomatis |
| `REQUISITION_WITHIN_APPROVED` | Jumlah lowongan seluruh requisition dari satu permintaan **MUST NOT** melebihi jumlah yang disetujui dikurangi kursi yang sudah terpenuhi |
| `FULFILLED_ON_EFFECTIVE_PLACEMENT` | Satu kursi permintaan dihitung **terpenuhi** pada tanggal penempatan utama orang baru di unit dan jabatan permintaan itu **mulai berlaku** (`HRD-DEC-047`). Kandidat menerima tawaran, atau catatan hiring dibuat, **belum** memenuhi kursi |
| `PLACEMENT_MUST_MATCH_REQUEST` | Penempatan yang ditautkan **MUST** cocok unit dan jabatannya dengan permintaan. Penempatan yang tidak cocok **MUST** ditolak ditautkan |
| `ONE_PLACEMENT_ONE_SEAT` | Satu penempatan **MUST NOT** memenuhi lebih dari satu kursi, maupun kursi pada dua permintaan berbeda |
| `PARTIAL_FULFILMENT` | Status permintaan: **Terpenuhi sebagian (k dari n)** sampai seluruh kursi terpenuhi, lalu **Terpenuhi** |
| `MANUAL_LINK_UNTIL_RECRUITMENT_EXISTS` | Selama modul Rekrutmen (`S-D2`) belum punya API, HR Admin atau Recruiter menautkan penempatan orang baru ke permintaan secara manual. Tautan menyimpan siapa dan kapan. Setelah Rekrutmen tersedia, jalur manual tetap tersedia untuk kasus yang tidak lewat requisition |

**Contoh dengan data samaran.** Permintaan HC-2027-014: +2 Perawat Pelaksana ICU, disetujui Maret 2027.

| Tanggal | Kejadian | Status permintaan | Gap permanen ICU |
| --- | --- | --- | ---: |
| 20 Maret | Persetujuan terakhir `T12` | Siap Direkrut | 2 |
| 25 Maret | Recruiter membuat 1 requisition berisi 2 lowongan | Siap Direkrut | 2 |
| 15 April | Wati menerima tawaran | Siap Direkrut — **belum** terpenuhi | 2 |
| 2 Mei | Penempatan utama Wati di ICU mulai berlaku; HR menautkannya ke HC-2027-014 | Terpenuhi sebagian (1 dari 2) | 1 |
| 1 Juni | Penempatan orang kedua mulai berlaku | **Terpenuhi** | 0 |
| 5 Juni | HR mencoba menautkan penempatan seseorang di Rawat Inap ke HC-2027-014 | Tetap Terpenuhi | Ditolak: unit tidak cocok |

**Akibat yang harus dirancang kemudian (bukan diputuskan di sini):** peran fungsional **Recruiter**
belum ada pada baseline `HRD-DEC-032` dan berstatus `MAPPING_REQUIRED`; sementara itu tautan manual
dikerjakan HR Admin. Bila orang baru keluar sesudah kursinya terpenuhi, permintaan tetap tercatat
**Terpenuhi** sebagai sejarah; kursi yang kosong lagi muncul sebagai gap baru lewat `HRD-DEC-061`
dan ditindaklanjuti dengan permintaan pengganti.

#### `HRD-DEC-067` — Satu permintaan boleh dipenuhi dari luar maupun lewat pindahan internal, dengan rencana pemenuhan yang dicatat

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-77` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan, termasuk usulan bahwa perubahan rencana pemenuhan cukup oleh HR Manager dengan alasan |
| Bukti pemicu | Buku Panduan bab 03 contoh kasus ICU "empat headcount baru dan dua redistribusi internal"; `HRD-DEC-048`, `HRD-DEC-056`, `HRD-DEC-066` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `FULFILMENT_PLAN_REQUIRED` | Setiap permintaan headcount **MUST** memuat **rencana pemenuhan**: berapa kursi dari rekrutmen luar dan berapa dari pindahan internal. Jumlah keduanya **MUST** sama dengan jumlah yang diminta |
| `RECRUITER_SEES_EXTERNAL_ONLY` | Antrean Recruiter hanya menampilkan kursi yang direncanakan dari luar. Batas `REQUISITION_WITHIN_APPROVED` (`HRD-DEC-066`) dihitung terhadap jumlah kursi luar |
| `INTERNAL_VIA_SK` | Kursi internal dipenuhi lewat SK mutasi atau rotasi di Workforce Core, mengikuti persetujuan `HRD-DEC-056`. Sub-modul ini **MUST NOT** memindahkan orang sendiri |
| `SAME_FULFILMENT_RULE` | Kursi internal terpenuhi dengan aturan yang sama seperti kursi luar: pada tanggal penempatan utama orang itu di unit dan jabatan permintaan mulai berlaku (`HRD-DEC-066`) |
| `SOURCE_UNIT_NOT_AUTO_REPLACED` | Pindahan internal menurunkan jumlah terisi di unit asal, sehingga gap di sana terlihat lewat `HRD-DEC-061`. Sistem **MUST NOT** otomatis membuat permintaan pengganti untuk unit asal; Kepala Unit asal yang memutuskan |
| `FULFILMENT_PLAN_CHANGE` | Rencana pemenuhan boleh diubah setelah permintaan disetujui — misalnya 2 internal menjadi 1 internal + 1 luar — **hanya** oleh HR Manager, dengan alasan tertulis, tanpa mengulang rantai persetujuan. Jumlah total kursi **MUST NOT** berubah lewat jalan ini. HR Manager yang juga pemrakarsa permintaan **MUST NOT** mengubahnya sendiri (`HRD-DEC-031`) |
| `PLAN_CHANGE_RESPECTS_FULFILLED` | Kursi yang sudah terpenuhi **MUST NOT** dipindah jenis pemenuhannya |

**Contoh dengan data samaran.** Permintaan ICU +6 di luar formasi, rencana pemenuhan 4 luar + 2 internal.

| Tanggal | Kejadian | Kursi luar | Kursi internal | Gap Rawat Inap |
| --- | --- | --- | --- | ---: |
| 20 Maret | `T12` disetujui; formasi ICU naik 6 | 4 di antrean Recruiter | 2 menunggu SK | 0 |
| 10 April | SK mutasi Andi dan Maya dari Rawat Inap ke ICU per 1 Mei disetujui | 4 | 2 dijadwalkan | 0 |
| 15 April | SK Maya dibatalkan sebelum berlaku (`HRD-DEC-057`). HR Manager mengubah rencana menjadi 5 luar + 1 internal, alasan "Maya batal dimutasi" | **5** | 1 | 0 |
| 1 Mei | Penempatan Andi di ICU mulai berlaku | 5 | **1 terpenuhi** | **1** — tidak ada permintaan otomatis |
| 3 Mei | Kepala Rawat Inap mengajukan 1 pengganti lewat `T11` | — | — | 1, sedang diproses |

#### `HRD-DEC-068` — Rencana tahunan yang disetujui dikunci; perubahan di tengah tahun lewat addendum

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-78` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-DEC-062` (`NO_DIRECT_FORMATION_EDIT`), `HRD-DEC-063`, `HRD-DEC-064` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `APPROVED_PLAN_LOCKED` | Rencana tahunan yang sudah disetujui **MUST NOT** diedit maupun dibuka kembali |
| `ADDENDUM_CHANGED_LINES_ONLY` | Perubahan di tengah tahun dibuat sebagai **addendum** bernomor — misalnya Addendum 01/2027 — yang merujuk rencana induknya dan hanya memuat baris yang berubah: tambah, kurang, atau pindah kursi antar-unit, masing-masing dengan tanggal berlaku dan alasan |
| `ADDENDUM_FULL_T10` | Addendum melewati rantai `T10` penuh: HR Manager, Finance, Direktur Utama |
| `ADDENDUM_CREATES_FORMATION_VERSION` | Addendum yang disetujui membuat versi formasi baru pada tanggal berlakunya (`HRD-DEC-062`) |
| `SINGLE_SEAT_ADDITION_STAYS_T12` | Penambahan kursi yang mendesak untuk satu unit tetap boleh lewat permintaan di luar formasi `T12` (`HRD-DEC-063`). Addendum dipakai untuk pengurangan, pemindahan kursi antar-unit, atau perubahan beberapa unit sekaligus |
| `OVERSTAFF_SHOWN_NOT_MOVED` | Bila formasi turun di bawah jumlah terisi, unit tampil **kelebihan**. Tidak ada orang yang dipindah otomatis; penyesuaian lewat SK di Workforce Core |
| `PENDING_REQUESTS_FLAGGED` | Permintaan headcount yang masih berjalan dan kini melebihi formasi baru **MUST** ditandai "melebihi formasi setelah addendum". Penanganannya mengikuti `HRD-Q-81` |
| `ADDENDA_IN_SEQUENCE` | Satu rencana boleh punya beberapa addendum berurutan. Rencana asli beserta seluruh addendumnya **MUST** tetap dapat dibaca utuh |

**Contoh dengan data samaran.** Rencana 2027 disetujui Desember 2026; formasi ICU Perawat
Pelaksana 32 sejak 1 April 2027 (lewat `T12`). Juli 2027: 2 bed ICU dialihkan menjadi HCU baru.

| Langkah | Kejadian | Formasi ICU | Formasi HCU | Terisi ICU | Tampilan ICU |
| --- | --- | ---: | ---: | ---: | --- |
| 1 | HR Admin membuat Addendum 01/2027: ICU −2, HCU +2, berlaku 1 Agustus 2027 | 32 | — | 32 | Sesuai |
| 2 | Addendum disetujui HR Manager, Finance, Direktur Utama | 32 | — | 32 | Sesuai |
| 3 | 1 Agustus 2027: versi formasi baru berlaku | **30** | **2** | 32 | **Kelebihan 2** |
| 4 | SK mutasi 2 perawat dari ICU ke HCU berlaku 15 Agustus | 30 | 2 | 30 | Sesuai |

**Yang belum ditetapkan di sini:** apakah tanggal berlaku addendum boleh mundur ke masa lalu. Bila
boleh, gap pada periode lampau berubah sesudah dilaporkan; batasnya diputuskan saat desain dengan
mempertimbangkan `HRD-DEC-050`.

#### `HRD-DEC-069` — Gap dihitung langsung untuk pemantauan dan disimpan sebagai potret terkunci untuk dokumen dan laporan bulanan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-79` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-DEC-061`, `HRD-DEC-063`, `HRD-DEC-064`; model kandidat `TrxStaffingGapAnalysis` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `LIVE_MONITORING` | Layar pemantauan menghitung gap **langsung** setiap kali dibuka, pada tanggal acuan hari ini atau tanggal yang dipilih |
| `SNAPSHOT_ON_SUBMIT` | Saat rencana tahunan, addendum, atau permintaan headcount **diajukan** — termasuk diajukan ulang sesudah revisi — sistem otomatis menyimpan **potret gap** yang menempel ke dokumen itu. Pengajuan ulang menambah potret baru; potret lama tetap tersimpan |
| `SNAPSHOT_IMMUTABLE` | Potret **MUST NOT** diubah atau dihapus oleh siapa pun |
| `SUBMITTED_VS_CURRENT` | Pada setiap langkah persetujuan `T10` s.d. `T12`, penyetuju **MUST** melihat angka potret saat diajukan dan angka langsung saat ini secara berdampingan |
| `MONTHLY_SNAPSHOT` | Setiap akhir bulan sistem menyimpan potret per unit dan jabatan, berisi seluruh lapisan `HRD-DEC-061`. Potret bulanan menjadi bahan tren, laporan, dan rencana tahun berikutnya, bersama ringkasan kekurangan tenaga dari Penjadwalan (`HRD-DEC-058`) |
| `SNAPSHOT_RECORDS_COMPLETENESS` | Potret **MUST** mencatat lapisan mana yang saat itu masih "data belum tersedia", agar angka lama tidak dibaca seolah lengkap |
| `MISSED_SNAPSHOT_NOT_FAKED` | Bila proses bulanan gagal berjalan, bulan itu tampil "potret tidak tersedia". Sistem **MUST NOT** mengisinya diam-diam dengan angka hari ini. Pengisian susulan boleh dilakukan hanya dengan label "direkonstruksi" beserta tanggal pembuatannya |
| `REMAINING_SEATS_LIVE` | Hitungan sisa kursi saat pengajuan dan saat persetujuan terakhir tetap memakai angka langsung (`HRD-DEC-063`, `HRD-DEC-064`) |

**Contoh dengan data samaran.**

| Tanggal | Kejadian | Gap langsung ICU | Potret pada permintaan HC-2027-014 |
| --- | --- | ---: | --- |
| 10 Maret | Kepala ICU mengajukan permintaan | 3,5 | Potret 1: **3,5** |
| 15 Maret | Andi pindah masuk ke ICU | 2,5 | Potret 1: 3,5 |
| 18 Maret | Finance membuka permintaan; layar menampilkan "saat diajukan 3,5 — sekarang 2,5". Finance mengembalikan untuk revisi | 2,5 | Potret 1: 3,5 |
| 19 Maret | Kepala ICU mengajukan ulang dengan jumlah baru | 2,5 | Potret 1: 3,5; Potret 2: **2,5** |
| 31 Maret | Potret bulanan Maret disimpan | 2,5 | — |

#### `HRD-DEC-070` — Formasi awal diisi lewat batch yang disetujui sekali, berdasarkan dokumen formasi resmi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-80` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-TF-024` (formasi 0 baris); `HRD-DEC-062`; preseden `HRD-DEC-054` |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `INITIAL_FORMATION_BATCH` | Formasi pertama diisi lewat **batch formasi awal** per unit × jabatan, lewat impor atau input manual oleh HR Admin |
| `SOURCE_DOCUMENT_REQUIRED` | Batch **MUST** melampirkan scan dokumen formasi resmi yang menjadi sumbernya — misalnya SK Direktur tentang formasi jabatan. Batch tanpa lampiran **MUST NOT** dapat diajukan |
| `INITIAL_BATCH_T10` | Batch melewati rantai `T10`: HR Manager, Finance, Direktur Utama |
| `CREATES_VERSION_ONE` | Batch yang disetujui membuat **versi 1** formasi untuk setiap barisnya, dengan tanggal berlaku sesuai dokumen sumber |
| `ONCE_PER_UNIT_POSITION` | Setiap pasangan unit × jabatan **MUST NOT** masuk batch formasi awal lebih dari sekali. Batch boleh dibuat bertahap, misalnya per direktorat. Kesalahan yang ditemukan sesudah disetujui diperbaiki lewat addendum (`HRD-DEC-068`), bukan batch ulang |
| `NO_FORMATION_IS_SAFE` | Unit × jabatan yang belum punya formasi tetap dapat mengajukan permintaan headcount; seluruhnya diperlakukan sebagai **di luar formasi** (`T12`) |
| `INDEPENDENT_OF_PLACEMENT_BATCH` | Batch formasi awal tidak menunggu batch penempatan `HRD-DEC-054`. Selama penempatan jabatan belum diisi, lapisan terisi tampil "data belum tersedia" (`HRD-DEC-061`) |

**Contoh dengan data samaran.** Rumah sakit memiliki SK Direktur No. 12/2026 tentang Formasi Jabatan,
berlaku 1 Januari 2026.

| Langkah | Kejadian | Hasil |
| --- | --- | --- |
| 1 | HR Admin membuat Batch Formasi Awal 01 berisi unit-unit Direktorat Keperawatan, termasuk ICU: 28 Perawat Pelaksana, 3 Ketua Tim, 1 Kepala Ruang; melampirkan scan SK 12/2026 | Draf |
| 2 | Batch disetujui HR Manager, Finance, Direktur Utama | Formasi versi 1 berlaku 1 Januari 2026 |
| 3 | HR Admin mencoba memasukkan "ICU — Perawat Pelaksana" ke Batch Formasi Awal 02 | **Ditolak**: pasangan itu sudah punya formasi awal |
| 4 | Kepala Farmasi, yang unitnya belum masuk batch, mengajukan 1 pengganti apoteker | Diperlakukan sebagai di luar formasi, lewat `T12` |
| 5 | Ditemukan formasi Ketua Tim ICU seharusnya 4, bukan 3 | Diperbaiki lewat Addendum 01/2026 |

#### `HRD-DEC-071` — Hanya kursi yang belum terpenuhi yang dapat dibatalkan, lowongan ditutup lebih dulu, dan formasi dari `T12` ikut turun

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-81` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-DEC-062`, `HRD-DEC-063`, `HRD-DEC-066`, `HRD-DEC-068`; pola `HRD-DEC-030` (tindakan otomatis bawaan mati) |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `WITHDRAW_BEFORE_FINAL_APPROVAL` | Sebelum persetujuan terakhir, pemohon boleh **menarik kembali** permintaannya tanpa persetujuan siapa pun |
| `CANCEL_AFTER_APPROVAL_NEEDS_APPROVAL` | Sesudah disetujui, pembatalan diajukan Kepala Unit atau HR dengan alasan tertulis dan disetujui HR Manager. Penyetuju **MUST** berbeda dari pengaju (`HRD-DEC-031`) |
| `ONLY_UNFILLED_SEATS` | Yang dapat dibatalkan **hanya** kursi yang belum terpenuhi. Kursi yang sudah terpenuhi **MUST** tetap tercatat terpenuhi beserta tautan penempatannya |
| `CLOSE_VACANCY_FIRST` | Bila masih ada lowongan terbuka untuk kursi yang akan dibatalkan, sistem **MUST** menolak pembatalan dengan pesan "tutup atau kurangi lowongan lebih dulu". Keputusan atas kandidat yang sedang diproses tetap di tangan Recruiter; selama Rekrutmen (`S-D2`) belum ada, dicatat manual |
| `T12_CANCEL_REDUCES_FORMATION` | Pembatalan kursi yang lahir dari permintaan di luar formasi (`T12`) **otomatis** membuat versi formasi baru yang berkurang sebanyak kursi yang dibatalkan, berlaku pada tanggal pembatalan disetujui, dengan dokumen pembatalan sebagai sumbernya (`HRD-DEC-062`). Persetujuan HR Manager cukup, karena arahnya mengurangi anggaran |
| `WITHIN_FORMATION_CANCEL_KEEPS_FORMATION` | Pembatalan kursi dari permintaan dalam formasi atau sementara (`T11`) **MUST NOT** mengubah formasi; kursinya kembali menjadi sisa kursi |
| `NO_AUTO_EXPIRY` | Tidak ada kedaluwarsa otomatis. Permintaan yang kursinya belum terpenuhi melewati batas waktu yang disetel ditandai "**lewat batas**" di layar pantauan HR Manager, lalu HR Manager memutuskan dibatalkan atau dilanjutkan |
| `EXCESS_SEATS_FROZEN_AFTER_ADDENDUM` | Kursi yang ditandai "melebihi formasi setelah addendum" (`HRD-DEC-068`) **MUST** dibekukan dari antrean Recruiter, sampai HR Manager membatalkannya atau ada persetujuan `T12` baru |

**Contoh dengan data samaran.** Permintaan HC-2027-014: +2 Perawat Pelaksana ICU di luar formasi.

| Tanggal | Kejadian | Formasi ICU | Status kursi |
| --- | --- | ---: | --- |
| 20 Maret | `T12` disetujui | 30 → **32** | 2 Siap Direkrut |
| 2 Mei | Penempatan Wati di ICU mulai berlaku | 32 | 1 terpenuhi, 1 Siap Direkrut |
| 5 Juni | Manajemen membatalkan bed tambahan kedua; Kepala ICU mengajukan pembatalan 1 kursi | 32 | **Ditolak**: masih ada 1 lowongan terbuka dengan 3 kandidat |
| 10 Juni | Recruiter menutup lowongan dan mencatat hasil bagi ketiga kandidat | 32 | 1 terpenuhi, 1 Siap Direkrut |
| 12 Juni | Pembatalan diajukan ulang dan disetujui HR Manager | 32 → **31** | 1 terpenuhi (Wati), 1 dibatalkan |

Tanpa aturan `T12_CANCEL_REDUCES_FORMATION`, formasi tetap 32. Sebulan kemudian kursi kosong itu
dapat diisi lewat `T11` yang hanya sampai HR Manager, sehingga anggaran yang disetujui Direktur untuk
bed yang batal dibuka terpakai tanpa persetujuan Direktur.

**Yang belum ditetapkan di sini:** nilai batas waktu "lewat batas", yang disetel per kebijakan
rumah sakit; dan nama status akhir permintaan yang sebagian terpenuhi dan sebagian dibatalkan, yang
ditetapkan pada `contracts/state-transition-matrix.md` saat desain.

### 32.8 Ringkasan penutupan pass

**Keputusan yang lahir pada pass ini:**

| ID | Isi singkat | Status |
| --- | --- | --- |
| `HRD-DEC-058` | Batas scope sub-modul 03; 03 memegang standar dan skill mix, 06 Penjadwalan menjalankan kebutuhan harian | `approved` |
| `HRD-DEC-059` | `HRD-Q-05` ditutup **hanya** untuk sepuluh tabel `WorkforcePlanning`, dengan pengaman tabel kosong pada setiap migration | `approved` |
| `HRD-DEC-060` | Rilis pertama memuat metode jumlah tetap/minimum, rasio, dan cakupan layanan; ABK menyusul; hasil hitung hanya rekomendasi | `approved` |
| `HRD-DEC-061` | Tenaga tersedia dihitung per tanggal acuan, dalam porsi kerja, dari penempatan utama, berlapis; tiga jenis gap | `approved` |
| `HRD-DEC-062` | Formasi dan rencana tahunan terpisah; formasi berversi dan hanya berubah lewat dokumen yang disetujui | `approved` |
| `HRD-DEC-063` | Permintaan dalam formasi lewat jalur biasa, di luar formasi lewat jalur pengecualian; tidak ada klaim kursi ganda | `approved` |
| `HRD-DEC-064` | Rantai persetujuan baru `T9` s.d. `T12`; langkah tanpa penyetuju gagal tertutup | `approved` |
| `HRD-DEC-065` | Biaya dari gaji tengah grade, bukan gaji riil; hak lihat biaya per peran | `approved` |
| `HRD-DEC-066` | Recruiter membuat requisition dari antrean; kursi terpenuhi saat penempatan orang baru mulai berlaku | `approved` |
| `HRD-DEC-067` | Rencana pemenuhan luar dan internal; kursi internal lewat SK | `approved` |
| `HRD-DEC-068` | Rencana yang disetujui dikunci; perubahan lewat addendum | `approved` |
| `HRD-DEC-069` | Gap langsung untuk pemantauan, potret terkunci untuk dokumen dan bulanan | `approved` |
| `HRD-DEC-070` | Formasi awal lewat batch berdokumen sumber yang disetujui sekali | `approved` |
| `HRD-DEC-071` | Pembatalan hanya kursi yang belum terpenuhi, lowongan ditutup dulu, formasi dari `T12` ikut turun; tanpa kedaluwarsa otomatis | `approved` |

**Keputusan lama yang diubah cakupannya, tidak digantikan:** `HRD-Q-05` kini tertutup untuk `S-D1`
lewat `HRD-DEC-059`, tetapi **tetap terbuka** untuk `S-D2` s.d. `S-D5`. `HRD-DEC-034` bertambah empat
rantai `T9` s.d. `T12`. `HRD-DEC-032` bertambah tiga peran fungsional `MAPPING_REQUIRED`: Finance /
Anggaran, Direktur, dan Recruiter.

**Bentuk blueprint:** tetap `SINGLE` (`HRD-DEC-003`). Seluruh hasil pass ini masuk slice `S-D1`.

**Gambaran proses yang kini terkunci.**

1. HR Admin atau Kepala Unit menyusun **standar kebutuhan tenaga**; disahkan lewat `T9`.
2. HR Admin mengisi **formasi awal** lewat batch berdokumen sumber; disahkan lewat `T10`.
3. Sistem menghitung **gap** langsung per tanggal acuan; potret disimpan tiap akhir bulan.
4. HR Admin menghimpun **rencana tahunan** dari usulan unit; disahkan lewat `T10`; formasi versi baru lahir.
5. Kepala Unit mengajukan **permintaan headcount**: dalam formasi lewat `T11`, di luar formasi lewat `T12`.
6. Permintaan yang disetujui masuk **antrean Recruiter**, atau dipenuhi lewat **SK mutasi** untuk kursi internal.
7. Kursi **terpenuhi** saat penempatan orang baru mulai berlaku; gap ikut turun.
8. Perubahan di tengah tahun lewat **addendum**; pembatalan hanya kursi yang belum terpenuhi.

**Pertanyaan yang masih terbuka dan butir yang sengaja dibiarkan terbuka:**

| ID / butir | Isi | Owner | Memblokir |
| --- | --- | --- | --- |
| Nilai kebijakan standar | Rasio, jumlah minimum, jam layanan, faktor cadangan per unit — misalnya rasio perawat ICU | Pemilik kebijakan rumah sakit (`HRD-Q-01`, masih `OPEN`) dan pemilik klinis | **Bukan** desain; isi standar sebelum dipakai produksi |
| Detail desain | Pembulatan bawaan; batas hari cuti "tidak tersedia sementara"; kontrak yang mendekati akhir; jenis `Project`/`Seasonal`; pembulatan permintaan pecahan; boleh tidaknya konfigurasi menghapus langkah Finance; tanggal berlaku addendum yang mundur; nilai batas "lewat batas"; nama status akhir permintaan | `design-business-module`, dikonfirmasi pengguna | `DESIGN` — diputuskan saat desain, bukan blocker pass ini |
| Pemetaan peran | Finance / Anggaran, Direktur, Recruiter | Administrator (`HRD-DEC-032`) | Rilis, **bukan** desain |
| `HRD-DEP-005` | Penarikan otomatis angka beban dari data bed/kunjungan | Health Services | `LATER SLICE` |
| ABK | Metode Analisis Beban Kerja | Pengguna | `LATER SLICE` (`HRD-DEC-060`) |

**Dependency ke sub-modul tetangga** — dicatat, tidak dirancang di sini:

| Kebutuhan | Pemilik | Keadaan |
| --- | --- | --- |
| Kolom porsi kerja pada penempatan | 02 Workforce Core | Belum ada (`HRD-TF-031`) |
| Isi master jenis tenaga yang nyata | 01 Master Data HR | Hanya nilai `Legacy` (`HRD-TF-031`) |
| Penempatan jabatan pegawai yang ada | 02, batch `HRD-DEC-054` | 0 baris (`HRD-TF-028`) |
| Data cuti, kompetensi, tanggal berakhir yang pasti | 08, 16, 05, 20 | Bentuk baca belum dirancang |
| Pemeriksaan roster terhadap standar, ringkasan kekurangan tenaga | 06 Penjadwalan (`HRD-DEC-026`, `HRD-DEC-058`) | Belum dirancang |
| Requisition dari antrean | 04 Rekrutmen (`S-D2`) | `BLOCKED`; sementara tautan manual (`HRD-DEC-066`) |

**Blocker desain untuk `S-D1`:** **tidak ada dari sisi keputusan bisnis.** Seluruh pertanyaan yang
memblokir `DESIGN` sudah tertutup. Status `S-D1` pada manifest, `MODULE-STATUS.md`, roadmap, dan
`01-prerequisite-readiness.md` **belum** diubah oleh pass ini; perubahannya dilakukan
`manage-module-blueprint` dengan bukti `HRD-DEC-059`.

**Acceptance criteria yang sudah dapat diuji:**

| ID | Kriteria | Cara menguji | Dasar |
| --- | --- | --- | --- |
| `AC-WFP-01` | Migration perencanaan tenaga berhenti bila tabel lama berisi data | Isi 1 baris `MstPositionHeadcountPlan` di database uji, jalankan migration; migration berhenti dengan pesan menyebut nama tabel dan jumlah baris, tanpa perubahan | `HRD-DEC-059` |
| `AC-WFP-02` | Hanya tiga metode tersedia, dan rekomendasi tampil dengan rinciannya | Buat standar ICU rasio 1:1, 7 pasien, 3 shift, faktor 1,5; tampil "7 × 3 × 1,5 = 31,5" dan rekomendasi sesuai pembulatan standar. Metode ABK tidak dapat dipilih | `HRD-DEC-060` |
| `AC-WFP-03` | Standar belum disahkan tidak dipakai | Buat standar baru tanpa menyelesaikan `T9`; hitungan gap tetap memakai standar lama | `HRD-DEC-064` |
| `AC-WFP-04` | Rangkap/Plt tidak terhitung dua kali, paruh waktu dihitung porsinya | Sari utama di Rawat Inap dan Plt di ICU; ICU tidak menghitung Sari. Budi 50% terhitung 0,5 | `HRD-DEC-061` |
| `AC-WFP-05` | Data yang belum ada tidak tampil 0 | Kosongkan data kompetensi; lapisan kompetensi tampil "data belum tersedia" dan gap kompetensi ditandai belum lengkap | `HRD-DEC-061` |
| `AC-WFP-06` | Formasi tidak dapat diedit langsung | Panggil ubah formasi sebagai HR Manager; ditolak | `HRD-DEC-062` |
| `AC-WFP-07` | Formasi tidak kosong saat pergantian tahun | Tanpa Rencana 2028 yang disetujui, pada 1 Januari 2028 formasi 2027 tetap berlaku | `HRD-DEC-062` |
| `AC-WFP-08` | Permintaan dalam formasi tidak melebihi sisa kursi | Sisa kursi 0,5; ajukan 1 "dalam formasi"; ditolak dengan pesan sisa kursi | `HRD-DEC-063` |
| `AC-WFP-09` | Dua permintaan tidak mengklaim kursi yang sama | Sisa 1,5 dan ada permintaan 1 berjalan; permintaan dalam formasi kedua hanya boleh 0,5 | `HRD-DEC-063` |
| `AC-WFP-10` | Tidak ada swa-setuju dan tidak ada langkah dilewati | Kepala ICU yang juga HR Manager mengajukan `T11`; langkah HR Manager naik ke penyetuju lebih tinggi. Peran Finance belum dipetakan; `T12` tidak dapat diajukan | `HRD-DEC-064` |
| `AC-WFP-11` | Biaya dari gaji tengah grade dan dibatasi per peran | +2 grade III × 9 bulan = 2 × gaji tengah × 9. Petugas payroll membuka biaya: 403. Kepala unit lain: 403 | `HRD-DEC-065` |
| `AC-WFP-12` | Kursi terpenuhi saat penempatan mulai berlaku, bukan saat menerima tawaran | Wati menerima tawaran 15 April; status tetap Siap Direkrut. Penempatan berlaku 2 Mei; status Terpenuhi sebagian | `HRD-DEC-066` |
| `AC-WFP-13` | Penempatan tidak cocok ditolak ditautkan | Tautkan penempatan Rawat Inap ke permintaan ICU; ditolak | `HRD-DEC-066` |
| `AC-WFP-14` | Recruiter hanya melihat kursi luar | Permintaan +6 dengan rencana 4 luar + 2 internal; antrean Recruiter menampilkan 4 | `HRD-DEC-067` |
| `AC-WFP-15` | Rencana disetujui terkunci, addendum membuat versi formasi | Ubah Rencana 2027 yang disetujui; ditolak. Addendum ICU −2 disetujui; formasi ICU turun pada tanggal berlakunya | `HRD-DEC-068` |
| `AC-WFP-16` | Potret pengajuan terkunci dan tampil berdampingan | Ajukan saat gap 3,5; pindahkan satu orang masuk; penyetuju melihat "saat diajukan 3,5 — sekarang 2,5"; potret tidak dapat diubah | `HRD-DEC-069` |
| `AC-WFP-17` | Batch formasi awal berdokumen dan sekali per unit × jabatan | Ajukan batch tanpa lampiran; ditolak. Masukkan pasangan yang sudah punya formasi awal; ditolak | `HRD-DEC-070` |
| `AC-WFP-18` | Pembatalan menunggu lowongan ditutup, dan kursi `T12` menurunkan formasi | Batalkan kursi dengan lowongan terbuka; ditolak. Tutup lowongan, batalkan; formasi 32 menjadi 31 | `HRD-DEC-071` |
| `AC-WFP-19` | Sub-modul 03 tidak mencatat siapa bertugas pada shift | Tidak ada endpoint sub-modul 03 yang menerima atau mengembalikan penugasan per orang per shift | `HRD-DEC-058` |

**Yang sengaja ditinggalkan karena di luar scope:** seluruh daftar "Di luar scope" pada bagian 32.3,
termasuk eksekusi kebutuhan harian dan alokasi shift (06), requisition sampai hiring (04), isi master
jenis tenaga (01), kolom porsi kerja (02), serta nilai kebijakan klinis.

**Artefak hilir yang kini tertinggal dari decision log.** `blueprint-manifest.md` **sengaja tidak
diubah** pada pass ini, sehingga selisih `input_revision_hash` dan `decision_revision` tetap
terdeteksi. Artefak berikut perlu diperbarui `design-business-module` untuk `S-D1`:
`02-backend-architecture.md` (bagian `WorkforcePlanning` masih "BLOCKED — tidak dirancang"),
`03-frontend-architecture.md`, `04-prd-to-mvp.md`, `data/data-dictionary.md`, kelima berkas
`contracts/`, `flowcharts/**` (belum ada flowchart perencanaan tenaga), dan
`testing/acceptance-test-matrix.md`. `roadmap/backend-roadmap.md` `BE-HRD-017` dan
`roadmap/requirement-traceability.md` `IN-03` masih menyebut terblokir `HRD-Q-05`.

### 32.9 Berkas yang berubah pada pass ini

| Berkas | Perubahan |
| --- | --- |
| `00-interview-decisions.md` | Revisi naik ke `17`; bagian 32 ditambahkan |

**Tidak ada file source, migration, entity, controller, database, seed, maupun frontend yang
diubah pada pass ini.** Seluruh pemeriksaan database dilakukan read-only.

### 32.10 Keputusan susulan saat desain `S-D1` — 3 November 2026

Dua pertanyaan penutup capability map revisi `1.3` (bagian 15.9) diselesaikan sebelum desain
`S-D1` ditulis. Satu dijawab pengguna, satu ditutup bukti source.

#### `HRD-DEC-072` — "Direktur yang membawahi unit" adalah pemegang jabatan direktur, ditetapkan lewat matriks persetujuan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-TQ-14`; memperjelas `HRD-DEC-064` `DIRECTOR_FROM_ORG_STRUCTURE` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A yang direkomendasikan |
| Bukti pemicu | `HRD-CAP-57`; mesin workflow sudah mendukung sumber penyetuju `Position` dan baris cadangan `IsFallback` pada `MstApprovalMatrix` (`WorkflowManagement/Models/WorkflowValueConstants.cs`, `WorkflowService.cs:1791-1798`) |

**Isi keputusan.**

| Aturan | Bunyi |
| --- | --- |
| `DIRECTOR_IS_POSITION_HOLDER` | Direktur adalah orang yang memegang **penempatan jabatan** direktur yang berlaku pada tanggal pengajuan (`HRD-DEC-047`). Tidak ada kolom "kepala unit" baru di master unit organisasi |
| `DIRECTOR_VIA_APPROVAL_MATRIX` | Pasangan "direktorat → jabatan direktur" ditetapkan lewat baris matriks persetujuan pada langkah Direktur di `T9` dan `T12`, bukan ditulis di source |
| `MATRIX_FOLLOWS_UNIT_ANCESTOR` | Satu baris matriks untuk sebuah direktorat berlaku bagi seluruh unit di bawahnya. Penelusuran naik lewat unit induk sampai baris yang cocok ditemukan |
| `DIRECTOR_FALLBACK_TO_PRESIDENT_DIRECTOR` | Bila jabatan direktur yang dituju sedang kosong, langkah itu naik ke pemegang jabatan Direktur Utama lewat baris cadangan. Bila keduanya kosong, `UNRESOLVED_STEP_FAILS_CLOSED` berlaku |

**Contoh.** Kepala ICU mengajukan +2 Perawat Pelaksana di luar formasi. Sistem menelusuri Unit ICU →
Departemen Keperawatan → Direktorat Pelayanan Medis, lalu menemukan baris matriks "Direktorat
Pelayanan Medis → jabatan Direktur Pelayanan Medis". Pemegang jabatan itu, dr. Budi, menerima langkah
ke-4. Bila dr. Budi diganti lewat SK, penyetujunya ikut berganti tanpa ada data yang perlu diubah.

**Akibat yang dirancang di `02-backend-architecture.md` bagian 16:** pencocokan matriks perlu naik
ke unit induk (`EXTEND` pada mesin workflow); master jabatan direktur dan penempatannya wajib diisi
sebelum `T9`/`T12` dapat diajukan.

#### `HRD-TQ-13` — ditutup oleh bukti source

Checker `tooling/qbe/Invoke-QbeConformanceCheck.ps1` fungsi `Resolve-RegistryOwnership` mencocokkan
model di `Areas/Corporate/HumanResource/WorkforcePlanning/Models/` ke **tepat satu** baris registry,
yaitu `Corporate / SelfServices` · `Human Resource` · `BUSINESS DOMAIN` · `Hrd` · `ACTIVE / LEGACY`.
Baris `Wfp`, `Mst`, dan `Wfl` tidak cocok dengan segmen `WorkforcePlanning`. Entity baru `S-D1`
memakai prefix `Hrd` tanpa baris registry tambahan.


---

## 33. Pass Wawancara 4: Sub-modul 04 Recruitment & Hiring (Slice S-D2) — 3 November 2026

### 33.1 Pengantar dan dasar audit

Bagian ini mencatat hasil wawancara keputusan bisnis (/grill-me) untuk sub-modul **04. Recruitment & Hiring**
(Delivery Slice `S-D2`), merujuk pada acuan `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 04.

| Komponen | Keadaan per 3 November 2026 |
| --- | --- |
| Backend | `NewQuilvianSystemBackend`, HEAD `e8d47c77` |
| Frontend | `QuilvianSystemFrontendDev`, HEAD `cfa82fbb3` |
| Database | `QuilvianNewDevHamzah`, dibaca **read-only** lewat script Python `check_recruitment_tables.py` |
| Status Slice | Semula `BLOCKED` oleh `HRD-BLK-004` dan `HRD-Q-05`; kini **terbuka** lewat keputusan `HRD-DEC-074` |
| Owner keputusan | Pengguna sebagai pemilik teknis dan produk (`HRD-DEC-015`) |

### 33.2 Fakta yang dikumpulkan sebelum wawancara

| ID | Type | Temuan | Bukti | Klasifikasi |
| --- | --- | --- | --- | --- |
| `HRD-TF-033` | Fact | Domain `RecruitmentManagement` memiliki **20 model** dan 20 berkas konfigurasi EF Core, tetapi memiliki **0 controller dan 0 endpoint operasional**. Frontend tidak memiliki satu pun halaman atau rute rekrutmen | BE `Areas/Corporate/HumanResource/RecruitmentManagement/Models/*.cs` @ `e8d47c77`; FE `src/**` → 0 berkas rekrutmen | `MISSING` |
| `HRD-TF-034` | Fact | Pada database development `QuilvianNewDevHamzah`, **seluruh 20 tabel rekrutmen berisi 0 baris**: `MstAssessmentMethod`, `MstCandidateStatus`, `MstInterviewTemplate`, `MstRecruitmentSource`, `MstRecruitmentStage`, `TrxBackgroundCheck`, `TrxCandidateApplication`, `TrxCandidateAssessment`, `TrxCandidate`, `TrxCandidateDocument`, `TrxCandidateHiring`, `TrxCandidateInterview`, `TrxCandidateScreening`, `TrxInterviewEvaluation`, `TrxJobOffer`, `TrxJobRequisitionApproval`, `TrxJobRequisition`, `TrxJobVacancy`, `TrxPreEmploymentMedicalCheck`, `TrxReferenceCheck`. Seluruhnya kosong murni | Query hitung baris *read-only* pada PostgreSQL `QuilvianNewDevHamzah`, 3 November 2026 | Bukti penutupan `HRD-Q-05` untuk `S-D2` |
| `HRD-TF-035` | Fact | Keterhubungan antrean rekrutmen dengan perencanaan tenaga kerja telah disahkan pada `HRD-DEC-066` dan `HRD-DEC-067`: hanya kursi pemenuhan luar (*external seats*) dari permintaan headcount yang disetujui yang masuk antrean Recruiter | `00-interview-decisions.md` bagian 32.7 (`HRD-DEC-066`, `HRD-DEC-067`) | Titik sentuh hulu |
| `HRD-TF-036` | Fact | Master data pendukung skala upah `MstSalaryGrade` sudah aktif dan memuat batas `MinimumSalary`, `MidpointSalary`, dan `MaximumSalary` per grade | BE `MasterData/PayrollAndBenefit/Models/MstSalaryGrade.cs` | Titik sentuh remunerasi |
| `HRD-TF-037` | Fact | Rumah sakit memiliki perbedaan regulasi mendasar antara tenaga non-klinis dan tenaga klinis (dokter, perawat, nakes) yang menuntut izin registrasi sah (STR) sesuai Permenkes 13/2025 dan KMK Akreditasi RS 2024 | `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 04 baris 359, 361 | Regulasi Kemenkes & Akreditasi |

### 33.3 Batas ruang lingkup (Scope)

**Kalimat batas scope:** Sub-modul ini mengelola siklus pengadaan tenaga kerja rumah sakit mulai dari penarikan kursi formasi yang disetujui, pembukaan requisition dan lowongan kerja, penampungan dan penapisan berkas administrasi/profesi pelamar, evaluasi wawancara dan uji klinis independen, pemeriksaan latar belakang dan MCU pra-kerja, hingga penerbitan surat penawaran kerja (*job offer*) dan serah terima kandidat yang menerima tawaran ke tahap orientasi tanpa membuat profil orang ganda.

**Di dalam scope:**
1. Pengelolaan *Job Requisition* berbasis sisa alokasi kursi luar dari *Headcount Request* yang disetujui di Sub-modul 03.
2. Manajemen lowongan (*Job Vacancy*): persyaratan formasi, publikasi, kuota, dan masa berlaku.
3. Bank data pelamar (*Candidate & CandidateApplication*) dan penyimpanan berkas kualifikasi.
4. Penapisan administrasi (*Screening*), termasuk gerbang wajib STR aktif untuk tenaga klinis.
5. Penjadwalan dan pengisian evaluasi wawancara HR serta uji kompetensi klinis/teknis oleh Kepala Unit / Asesor Profesi.
6. Pemeriksaan latar belakang (*Background Check*) dan verifikasi referensi kerja.
7. Integrasi status kelaikan medis pra-kerja (*Pre-Employment Medical Checkup*) dengan perlindungan kerahasiaan rekam medis.
8. Penyusunan, persetujuan bertingkat (*Tiered Offer Approval*), dan pengiriman Surat Penawaran Kerja (*Job Offer*).
9. Pengelolaan kandidat cadangan (*Talent Pool*) dan jalur promosi cepat (*Fast-Track Promotion*).
10. Serah terima kandidat yang menerima penawaran (*Hiring Handoff*) menjadi draf profil tenaga kerja berstatus `Pending Onboarding`.

**Di luar scope — untuk modul lain:**
- Perhitungan standar beban kerja, penetapan formasi, dan pengajuan headcount (milik Sub-modul 03 *Workforce Planning* / `S-D1`).
- Penandatanganan kontrak kerja definitif, orientasi rumah sakit, orientasi unit, dan evaluasi masa percobaan (milik Sub-modul 05 *Onboarding & Lifecycle*).
- Kredensial formal klinis dan penerbitan SPK/RKK (milik Sub-modul 14 *Credentialing & Privilege*).
- Rekam medis klinis, pemeriksaan laboratorium/radiologi MCU detail (milik Sub-modul 18 *Occupational Health* / Modul Rawat Jalan/MCU).
- Penjadwalan shift dinas harian (milik Sub-modul 06 *Scheduling*).
- Master struktur organisasi, jabatan, profesi, dan standar gaji grade (milik Sub-modul 01 *Master Data HR*).

### 33.4 Bentuk blueprint

Bentuk blueprint modul HR **tetap `SINGLE`** (`HRD-BP-001`) sesuai keputusan mengikat `HRD-DEC-003`. Sub-modul 04 dirancang sebagai irisan pengantaran **Delivery Slice `S-D2`**.

### 33.5 Keputusan yang lahir pada pass ini

#### `HRD-DEC-073` — Pembukaan Requisition dan Rekrutmen Wajib Berakar dari Headcount Request yang Disahkan (Strict Requisition-Driven)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | `HRD-DEC-066`, `HRD-DEC-067` |

**Isi keputusan:**
1. `STRICT_REQUISITION_REQUIRED`: Tidak ada lowongan kerja (*Job Vacancy*) atau proses seleksi yang dapat dibuka tanpa memiliki referensi `JobRequisitionId` yang sah.
2. `REQUISITION_ROOTED_IN_HEADCOUNT`: Setiap requisition wajib menarik kursi dari `HeadcountRequestId` yang telah disetujui (Sub-modul 03 *Workforce Planning*, jalur `T11` formasi reguler atau `T12` luar formasi).
3. `SEAT_QUOTA_ENFORCEMENT`: Kuota kursi pada requisition tidak boleh melebihi sisa alokasi kursi luar (*external seats*) pada permintaan headcount terkait.
4. `URGENT_NEEDS_ACCELERATED_AT_WFP`: Kebutuhan mendesak diselesaikan melalui eskalasi persetujuan di Sub-modul 03, bukan dengan membuat jalur pintas tanpa formasi di rekrutmen.

#### `HRD-DEC-074` — Penutupan Blocker `HRD-Q-05` untuk `S-D2` & Penerapan Pengaman Tabel Kosong (`EMPTY_TABLE_GUARD`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-05` khusus untuk 20 entitas `RecruitmentManagement`; membuka blocker `HRD-BLK-004` untuk `S-D2` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti | `HRD-TF-033`, `HRD-TF-034` (seluruh 20 tabel rekrutmen dev bernilai 0 baris), konfirmasi ketiadaan data riil di staging/produksi |

**Isi keputusan:**
1. `RECRUITMENT_TABLES_ASSUMED_EMPTY`: Seluruh 20 tabel kandidat rekrutmen dinyatakan kosong di semua lingkungan. Model data diturunkan ulang secara optimal dari proses bisnis rumah sakit (`HRD-DEC-004`).
2. `EMPTY_TABLE_GUARD`: Setiap berkas *migration* yang mengubah struktur, menghapus, atau menata ulang tabel lama **WAJIB** menyertakan skrip pemeriksaan hitung baris (*row count check*). Jika terdeteksi ada >= 1 baris data, migration wajib membatalkan transaksi seketika tanpa mengubah data apa pun.
3. `GUARD_FAILURE_REOPENS_DECISION`: Jika pengaman terpicu berhenti di lingkungan mana pun, keputusan ini otomatis dibuka kembali (*reopened*) ke status `draft` untuk dirancang skrip migrasi data.

#### `HRD-DEC-075` — Pemisahan Entitas Kandidat dari Buku Induk Pegawai dan Pencegahan Duplikasi Data NIK/KTP

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Prinsip dasar pencegahan entitas orang ganda di Quilvian; `Buku Panduan HRD V2` poin 369, 420 |

**Isi keputusan:**
1. `CANDIDATE_LIFECYCLE_ISOLATED`: Entitas `Candidate` dan `CandidateApplication` terisolasi dari tabel `WorkforceProfile` selama tahapan seleksi (pendaftaran, penapisan berkas, asesmen, wawancara, MCU).
2. `CONVERSION_ON_OFFER_ACCEPTED`: Draf profil tenaga kerja baru dibuat **HANYA** saat kandidat resmi menerima surat penawaran (*Job Offer status = ACCEPTED*). Status awal di *Workforce Core* adalah `Pending Onboarding` (belum aktif dinas, belum memiliki akses klinis).
3. `NIK_DEDUPLICATION_GATE`: Sistem memvalidasi NIK/KTP pelamar terhadap database `WorkforceProfile`. Jika NIK telah terdaftar (misalnya mantan pegawai / alumni yang melamar kembali), sistem **DILARANG** membuat profil orang baru; sistem menautkan berkas lamaran ke `WorkforceProfileId` lama dan menyiapkan draf penempatan baru (*rehire flow*).

#### `HRD-DEC-076` — Gerbang Penapisan Wajib Dokumen Profesi Tenaga Klinis (Clinical Credential Screening Gate)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Standar Akreditasi RS KPS 9–11; Permenkes 13/2025; Permenkes 6/2026 |

**Isi keputusan:**
1. `CLINICAL_POSITION_IDENTIFICATION`: Setiap lowongan kerja (`JobVacancy`) memiliki klasifikasi peran `IsClinical` / `WorkforceCategory` (Tenaga Klinis vs Non-Klinis).
2. `MANDATORY_CREDENTIAL_DOCUMENTS`: Untuk lowongan bertipe `CLINICAL`, sistem mewajibkan pengunggahan dokumen legalitas profesi: Nomor & Tanggal Kadaluwarsa STR (Surat Tanda Registrasi), Ijazah Profesi, serta Sertifikat Pelatihan Wajib (misal: BTCLS untuk perawat, ACLS untuk dokter).
3. `HARD_GATE_AUTO_REJECT_ON_SCREENING`: Pelamar posisi klinis yang tidak melampirkan STR atau masa berlaku STR-nya telah habis pada tanggal penapisan berkas **otomatis berstatus Gugur Administrasi (*Screening Rejected*)** dan diblokir dari penjadwalan wawancara/asesmen klinis.
4. `RENEWAL_EXCEPTION_SUPPORT`: Jika STR sedang dalam proses perpanjangan resmi di Konsil (KTKI/KKI), pelamar dapat mengunggah bukti Surat Keterangan Proses Perpanjangan Resmi ber-nomor registrasi yang wajib diverifikasi manual oleh Recruiter.

#### `HRD-DEC-077` — Evaluasi Dua Jalur Independen dan Hak Veto Klinis Unit Pengguna

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Keselamatan Pasien (*Patient Safety*); `Buku Panduan HRD V2` poin 367 |

**Isi keputusan:**
1. `INDEPENDENT_EVALUATION_TRACKS`: Evaluasi kandidat terdiri dari dua tahap penilaian terpisah: (1) Sesi Wawancara HR/Recruiter; (2) Sesi Uji Kompetensi Klinis/Teknis oleh Kepala Unit / Asesor Profesi.
2. `SEPARATE_EVALUATION_FORMS`: Masing-masing penilai mengisi formulir evaluasi tersendiri dengan rubrik skor dan rekomendasi akhir: `RECOMMENDED`, `CONSIDERED`, atau `NOT_RECOMMENDED`.
3. `CLINICAL_TECHNICAL_VETO`: Rekomendasi `NOT_RECOMMENDED` dari Asesor Unit/Klinis bersifat **HAK VETO MUTLAK**. Kandidat otomatis berstatus `ASSESSMENT_FAILED` dan sistem mengunci kandidat dari tahap penawaran kerja (*Job Offer*).
4. `HR_CANNOT_OVERRIDE_CLINICAL_VETO`: Tim HR DILARANG menganulir (*override*) penolakan klinis tanpa persetujuan komite profesi terkait demi menjaga keselamatan pasien.

#### `HRD-DEC-078` — Penawaran Kerja Bersyarat, Pelaksanaan MCU Pra-Kerja, dan Perlindungan Kerahasiaan Medis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Efisiensi biaya operasional RS; Kerahasiaan data medis UU Kesehatan; `HRD-DEC-010` |

**Isi keputusan:**
1. `CONDITIONAL_OFFER_FIRST`: Surat Penawaran Kerja (*Job Offer*) diterbitkan dan disepakati kandidat terlebih dahulu dengan klausul tegas bahwa penawaran ini sah mengikat bila kandidat dinyatakan **FIT** pada pemeriksaan MCU pra-kerja.
2. `MCU_COST_EFFICIENCY`: Pemeriksaan MCU pra-kerja hanya dijadwalkan dan dibiayai rumah sakit bagi kandidat yang telah menyepakati paket penawaran kerja bersyarat.
3. `MEDICAL_CONFIDENTIALITY_SEPARATION`: Rekam medis, diagnosa dokter, dan hasil laboratorium MCU adalah **RAHASIA MEDIS** di bawah wewenang tim *Occupational Health / K3RS* (Sub-modul 18). Modul Rekrutmen DILARANG menampilkan detail diagnosis penyakit kepada staf HR umum.
4. `FITNESS_STATUS_CONTRACT`: Modul Rekrutmen hanya menerima 4 status kesimpulan kelaikan kerja dari dokter MCU:
   - `FIT` -> Penawaran definitif, lanjut ke onboarding.
   - `FIT_WITH_RESTRICTIONS` -> Layak dengan catatan; HR dan Unit mengonfirmasi penyesuaian kerja.
   - `TEMPORARILY_UNFIT` -> Ditangguhkan sementara untuk pengobatan hingga batas waktu tertentu.
   - `PERMANENTLY_UNFIT` -> Penawaran otomatis batal demi hukum (*offer rescinded*).

#### `HRD-DEC-079` — Rantai Persetujuan Surat Penawaran Kerja Bertingkat Berbasis Plafon Skala Upah (Tiered Job Offer Approval Chain)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Tata kelola anggaran rumah sakit; Master `MstSalaryGrade` (`HRD-TF-036`) |

**Isi keputusan:**
1. `OFFER_SALARY_GRADE_VALIDATION`: Setiap penyusunan draf `JobOffer` wajib membaca master skala upah (`MstSalaryGrade`) posisi terkait guna mengevaluasi rentang gaji pokok dan tunjangan terhadap batas `MinimumSalary` s.d. `MaximumSalary`.
2. `TIER_1_STANDARD_OFFER_CHAIN`: Jika nominal paket gaji berada di dalam rentang grade (<= MaximumSalary), persetujuan cukup melibatkan **Hiring Manager / Kepala Unit** dan **HR Manager** (rantai persetujuan `T13`).
3. `TIER_2_EXCEPTION_OFFER_CHAIN`: Jika penawaran dinegosiasikan melebihi plafon maksimum grade (> MaximumSalary), sistem **mewajibkan eskalasi persetujuan tambahan ke Direktur Keuangan (Finance) dan Direktur Utama** (rantai persetujuan `T14`). Dilarang menerbitkan penawaran di atas plafon grade tanpa persetujuan Direktur Utama.

#### `HRD-DEC-080` — Pengelolaan Kandidat Cadangan Berperingkat (Talent Pool) dan Pemenuhan Ulang Kursi Cepat (Fast-Track Promotion)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-03 — memilih opsi A |
| Bukti pemicu | Kesiapan layanan operasional RS (*service continuity*); efisiensi *time-to-fill* |

**Isi keputusan:**
1. `TALENT_POOL_QUALIFIED_STATUS`: Kandidat yang dinyatakan lulus uji kompetensi klinis dan direkomendasikan oleh Unit, namun kuota kursi telah terpenuhi oleh kandidat lain berperingkat lebih tinggi, dialihkan ke status `TALENT_POOL_QUALIFIED` (Kandidat Cadangan Aktif) dengan masa retensi aktif 6 bulan.
2. `FAST_TRACK_PROMOTION_ON_VACANCY`: Bila kandidat utama menolak penawaran (*Offer Rejected*) atau tidak hadir saat hari pertama orientasi (*No-Show*), kursi lowongan otomatis kembali dibuka (*In-Progress*), dan Recruiter dapat langsung mempromosikan (*fast-track*) kandidat cadangan berperingkat tertinggi dari Talent Pool untuk diterbitkan Surat Penawaran Kerja baru tanpa mengulang penayangan lowongan dan uji klinis dari awal.
3. `EXPIRED_TALENT_POOL`: Kandidat cadangan yang masa berlakunya telah melewati 6 bulan otomatis berstatus kedaluwarsa (*Archived / Inactive*), dan wajib melalui uji klinis ulang bila melamar di kemudian hari demi memastikan kompetensi klinis terkini.

---

### 33.6 Ringkasan penutupan pass dan kriteria penerimaan (Acceptance Criteria)

**Acceptance Criteria yang Dapat Diuji untuk Slice S-D2:**

| ID | Kriteria | Cara Menguji | Dasar |
| --- | --- | --- | --- |
| `AC-REC-01` | Pembukaan lowongan tanpa requisition disetujui ditolak | Coba buat lowongan baru tanpa memilih `JobRequisitionId` berstatus disetujui; sistem menolak dengan pesan galat | `HRD-DEC-073` |
| `AC-REC-02` | Migration rekrutmen berhenti bila tabel lama berisi data | Isi 1 baris di tabel `TrxJobRequisition` uji; jalankan migration; migration berhenti dengan pesan menyebut nama tabel dan jumlah baris tanpa merusak data | `HRD-DEC-074` |
| `AC-REC-03` | Tidak ada entitas profil ganda untuk mantan karyawan | Daftarkan pelamar dengan NIK yang sudah terdaftar di `WorkforceProfile`; terima offer; sistem menautkan ke profil lama tanpa membuat ID profil baru | `HRD-DEC-075` |
| `AC-REC-04` | Pelamar klinis tanpa STR aktif otomatis gugur administrasi | Buat pelamar posisi perawat dengan tanggal STR kadaluwarsa; jalankan penapisan; sistem otomatis menetapkan status Gugur Administrasi dan memblokir sesi wawancara | `HRD-DEC-076` |
| `AC-REC-05` | Penolakan oleh Asesor Klinis tidak dapat dianulir HR | Input rekomendasi `NOT_RECOMMENDED` pada formulir evaluasi Kepala Unit; login sebagai HR Manager; tombol persetujuan atau penerbitan offer terkunci | `HRD-DEC-077` |
| `AC-REC-06` | Diagnosa medis tidak tampil pada antarmuka HR Recruiter | Dokter MCU menginput hasil MCU dengan diagnosa klinis; buka antarmuka Recruiter; Recruiter hanya melihat kesimpulan kelaikan `FIT`/`UNFIT` tanpa akses detail diagnosa | `HRD-DEC-078` |
| `AC-REC-07` | Penawaran melebihi batas grade wajib eskalasi Direksi | Susun penawaran dengan gaji di atas `MaximumSalary` dari `SalaryGrade`; sistem otomatis mengarahkan ke rantai persetujuan `T14` (Finance & Direktur Utama) | `HRD-DEC-079` |
| `AC-REC-08` | Promosi cepat kandidat cadangan saat kandidat utama menolak offer | Tandai penawaran kandidat 1 sebagai ditolak (*Offer Rejected*); buka lowongan; sistem menyediakan tombol "Promosikan dari Talent Pool" untuk kandidat peringkat 2 | `HRD-DEC-080` |

**Status Akhir Pass:**
- Seluruh 8 keputusan kritis untuk **Sub-modul 04 Recruitment & Hiring (`S-D2`)** telah **DISETUJUI PENUH (`approved`)**.
- Blocker `HRD-BLK-004` dan pertanyaan `HRD-Q-05` untuk domain `RecruitmentManagement` resmi **DITUTUP**.
- Delivery Slice `S-D2` kini berstatus **`READY FOR DESIGN`**.

---

## 34. Pass Wawancara 5: Sub-modul 05 Onboarding, Contract & Employment Lifecycle (`S-C4` bagian onboarding dan kontrak), 4 November 2026

| Field | Isi |
| --- | --- |
| Mode | **Amendment pass**. Keputusan `approved` sebelumnya tidak ditimpa; pass ini hanya menambah |
| Pemicu | Pengguna meminta bab **05. Onboarding, Contract & Employment Lifecycle** pada Buku Panduan dijadikan bahan wawancara keputusan, setelah sub-modul 04 selesai direncanakan |
| Acuan bisnis | `docs/Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` bab 05, baris 441–528. Bab 20 baris 1723–1765 dipakai hanya sebagai titik sambung |
| Backend | `NewQuilvianSystemBackend`, branch `MHamzah`, HEAD `8b17b75a`. Working tree punya perubahan belum di-commit pada `WorkforcePlanning/**` dan `Program.cs` — tidak menyentuh `LifecycleManagement` maupun `WorkforceCore` |
| Frontend | `QuilvianSystemFrontendDev`, branch `HamzahV2`, HEAD `44990b3d3` |
| Database | `QuilvianNewDevHamzah`, dibaca **read-only** lewat `psycopg2` |
| Capability map | `01-existing-capability-map.md` mencatat `HRD-CAP-17` pada SHA `ecdc135` (1 controller, 7 endpoint). Angka itu **sudah basi**: HEAD kini punya 2 controller. Fakta `LifecycleManagement` pada bagian 34.2 diperiksa langsung pada HEAD di atas |
| Owner keputusan | Pengguna sebagai pemilik teknis dan produk (`HRD-DEC-015`) |

**Batas pass ini:** dokumentasi dan wawancara saja. Tidak ada source aplikasi, migration,
database, seed, maupun frontend yang diubah.

### 34.1 Kenapa pass ini dibuka

Slice `S-C4` berstatus `READY FOR DESIGN` sejak 27 Agustus 2026 dan mencakup dua bab buku
panduan: 05 (onboarding, kontrak, masa percobaan) dan 20 (keluar kerja). Bagian 20 sudah berjalan
sebagian lewat `BE-HRD-014` dan `FE-HRD-017` (exit clearance). Bagian 05 belum punya satu pun
endpoint maupun layar.

Sub-modul 04 kini menyerahkan kandidat yang menerima tawaran sebagai profil `Pending Onboarding`
(`HRD-DEC-075`). Belum ada aturan tentang apa yang terjadi pada profil itu sesudahnya.

**Contoh kekosongan yang harus ditutup.** Rina, perawat baru ICU, menerima tawaran pada
10 Januari 2027 dan dijadwalkan masuk 1 Februari 2027. Hari ini sistem tidak dapat menjawab:

1. kontrak apa yang Rina tanda tangani, dan kapan;
2. apakah Rina punya masa percobaan;
3. siapa yang mendampingi Rina di ICU sebelum ia boleh dinas sendiri;
4. kapan Rina boleh masuk jadwal dinas dan mulai digaji;
5. kapan akun aplikasinya aktif.

### 34.2 Fakta hasil audit

| ID | Type | Temuan | Bukti | Klasifikasi |
| --- | --- | --- | --- | --- |
| `HRD-TF-039` | Fact | Domain `LifecycleManagement` berisi **21 model** dan **2 controller**: `ResignationController` dan `ExitClearanceController`. Tidak ada controller, service, maupun DTO untuk onboarding, masa percobaan, kontrak tidak diperpanjang, pensiun, atau PHK. Frontend tidak punya satu pun layar onboarding atau masa percobaan | BE `Areas/Corporate/HumanResource/LifecycleManagement/**` @ `8b17b75a`; FE `src/**` @ `44990b3d3` | `MISSING`. Mengoreksi hitungan `HRD-CAP-17` |
| `HRD-TF-040` | Fact | Ada **dua struktur onboarding kembar** dengan isi hampir sama: (a) `TrxEmployeeOnboarding` + `TrxEmployeeOnboardingTask`, (b) `WfpOnboardingChecklist` + `WfpOnboardingTask`. Keduanya menyimpan profil, template, koordinator, atasan, tanggal rencana dan aktual, status (bawaan `Draft`), persentase kemajuan, serta butir tugas dengan penanggung jawab, tenggat, bukti dokumen, dan verifikasi. Hanya (a) yang punya `ProbationEndDate` dan rujukan ke penempatan organisasi | `LifecycleManagement/Models/TrxEmployeeOnboarding.cs`, `TrxEmployeeOnboardingTask.cs`, `WfpOnboardingChecklist.cs`, `WfpOnboardingTask.cs` @ `8b17b75a` | Kandidat sesuai `HRD-DEC-004`. Memilih salah satunya adalah keputusan desain, bukan pertanyaan pass ini |
| `HRD-TF-041` | Fact | Template onboarding sudah dirancang dapat dibedakan per entitas hukum, site, unit, departemen, jabatan, jenis tenaga, kategori pegawai, dan jenis kepegawaian (`MstOnboardingTemplate`), dengan target selesai bawaan 30 hari. Butir template (`MstOnboardingTemplateTask`) punya pihak penanggung jawab (bawaan `HR`), tenggat relatif dalam hari (`DueDayOffset`), tanda wajib, wajib bukti, wajib verifikasi, dan sumber penyelesaian (bawaan `Manual`). Template juga punya `RequiresProbationReview` dengan nilai bawaan **`true`** | `MstOnboardingTemplate.cs`, `MstOnboardingTemplateTask.cs` @ `8b17b75a` | Kandidat. Nilai bawaan `RequiresProbationReview = true` bertentangan dengan buku panduan bila dipakai apa adanya — lihat `HRD-TF-043` |
| `HRD-TF-042` | Fact | Master sudah punya tanda yang dibutuhkan aturan kontrak dan kesiapan kerja: `MstContractType` (`IsProbationApplicable` bawaan `false`, `IsRenewable`, `RequiresEndDate`, `DefaultDurationMonths`); `MstEmploymentType` (`IsPermanent`, `IsContractBased`, `RequiresContractEndDate`); `MstEmploymentStatus` (`IsActiveEmployment`, `IsSchedulable`, `IsPayrollEligible`, `IsTerminalStatus`). Isi database dev: `MstContractType` **0 baris**; `MstEmploymentType` dan `MstEmploymentStatus` masing-masing 1 baris `Legacy`; `MstWorkerSource` 0 | `MasterData/Workforce/Models/MstContractType.cs`, `MstEmploymentType.cs`, `MstEmploymentStatus.cs` @ `8b17b75a`; query read-only 4 November 2026 | `READY TO REUSE` sebagai mekanisme; nilainya belum ada |
| `HRD-TF-043` | Conflict | Masa percobaan saat ini dapat diisi pada kontrak apa pun. `WfpContractHistory.ProbationEndDate` (milik 02) adalah isian bebas, dan layar editor workforce mengirim `probationEndDate` tanpa memeriksa jenis kontrak. Label frontend juga memperlakukan "Probation" sebagai **jenis kepegawaian** (kode 3) sekaligus **status pegawai** (kode 3). Buku panduan bab 05 meminta sebaliknya: jenis kontrak yang menentukan ada tidaknya masa percobaan, dan percobaan pada PKWT tidak boleh dibuat | BE `WorkforceCore/Models/WfpContractHistory.cs`; FE `src/components/features/workforce/workforce-resource-editor.jsx` baris 3078–3079 dan 4891–4917; `workforce-profile-dashboard.jsx` baris 3998–4025 @ `44990b3d3` | Bahan `HRD-Q-86` |
| `HRD-TF-044` | Fact | Riwayat kontrak sudah punya API milik 02: `WfpContractHistoryController`, grup Swagger `Corporate / Human Resource / Workforce Core / Contract History`, 9 endpoint termasuk ubah status dan tandai kontrak berjalan, hak akses `WorkforceContractHistory`. Model merantai perpanjangan lewat `PreviousContractHistoryId` dan `RenewalSequence`. Isi database dev: **0 baris** untuk 55 profil workforce | `WorkforceCore/Controllers/WfpContractHistoryController.cs` baris 18, 28, 54–777 @ `8b17b75a`; query read-only | `READY TO REUSE` untuk penyimpanan. Aturan siklusnya milik 05 (bagian 31.3) |
| `HRD-TF-045` | Fact | Serah terima dari 04 sudah punya model: `HrdCandidateHiringHandoff` (nomor serah terima, tawaran, kandidat, profil workforce yang boleh kosong, kursi headcount, tanggal, status). Kosakata status di source adalah `Generated`, `TransferredToOnboarding`, `Completed`, `Cancelled`, sedangkan kamus data menulis `PENDING`, `IN_ONBOARDING`, `COMPLETED`. Kontrak API rencana `POST /execute` menerima `scheduledOrientationDate`. Model onboarding lama masih merujuk `TrxCandidateHiring`, yang menurut desain `S-D2` sudah digantikan | `RecruitmentManagement/Models/HrdCandidateHiringHandoff.cs`, `Enums/HandoffStatus.cs` @ `8b17b75a`; `data/data-dictionary.md` baris 2078–2083; `contracts/api-contract.md` bagian 14.9; `02-backend-architecture.md` baris 2615 | Titik sentuh hulu. Selisih kosakata status dicatat untuk desain |
| `HRD-TF-046` | Fact | Status `Pending Onboarding` yang dijanjikan `HRD-DEC-075` **belum ada** di source maupun master data. Mekanisme terdekat adalah satu baris `MstEmploymentStatus` dengan `IsSchedulable = false` dan `IsPayrollEligible = false` | Pencarian `Pending Onboarding` / `PendingOnboarding` pada BE `**/*.cs` @ `8b17b75a` → 0 berkas; `HRD-TF-042` | Bahan `HRD-Q-91` |
| `HRD-TF-047` | Fact | Seluruh tabel onboarding, masa percobaan, dan kontrak di database dev kosong: `MstOnboardingTemplate` 0, `MstOnboardingTemplateTask` 0, `TrxEmployeeOnboarding` 0, `TrxEmployeeOnboardingTask` 0, `WfpOnboardingChecklist` 0, `WfpOnboardingTask` 0, `TrxProbationReview` 0, `TrxContractNonRenewal` 0, `WfpContractHistory` 0, `TrxCandidateHiring` 0. `WfpEmploymentHistory` berisi 1 baris. Bukti ini hanya berlaku untuk database dev | Query hitung baris read-only, 4 November 2026 | Bahan `HRD-Q-97` |
| `HRD-TF-048` | Fact | `TrxProbationReview` sudah memuat penilai, skor kinerja, kompetensi, kehadiran, dan total, hasil (bawaan `Pending`), **tanggal perpanjangan masa percobaan** (`ExtendedProbationEndDate`), serta persetujuan. `TrxContractNonRenewal` memuat tanggal berakhir kontrak, tanggal keputusan, tanggal pemberitahuan, pengakuan pegawai, dan rujukan ke `TrxEmployeeSeparation` milik 20 | `TrxProbationReview.cs`, `TrxContractNonRenewal.cs` @ `8b17b75a` | Kandidat. `ExtendedProbationEndDate` menjadi bahan `HRD-Q-86` |

### 34.3 Batas scope — disetujui lewat `HRD-DEC-082`

**Kalimat batas scope:** sub-modul ini mengatur perjalanan seorang tenaga sejak diserahterimakan
dari rekrutmen sampai dinyatakan siap bekerja, beserta siklus kontrak kerjanya selama bekerja —
kontrak pertama, masa percobaan, perpanjangan, perubahan jenis kontrak, dan keputusan tidak
diperpanjang — sampai diserahkan ke proses keluar kerja.

**Di dalam scope:**

1. Menerima serah terima dari 04 dan membuka kasus onboarding, termasuk pegawai yang batal hadir
   pada hari pertama.
2. Kontrak kerja pertama: jenis hubungan kerja (PKWT atau PKWTT), tanggal mulai dan berakhir,
   serta penandatanganan.
3. Masa percobaan untuk jenis kontrak yang mengizinkannya: penilaian, hasil, dan persetujuan.
4. Template checklist onboarding yang dapat diatur per jenis tenaga, unit, dan jabatan.
5. Pelaksanaan checklist: orientasi umum rumah sakit, orientasi unit, dokumen, status pelatihan
   wajib, penanggung jawab, bukti, dan verifikasi.
6. Pendampingan klinis (*preceptorship*), terpisah dari masa percobaan.
7. Gerbang siap kerja (*ready-for-work*): syaratnya, siapa yang menyatakan, dan dampaknya ke
   jadwal, gaji, dan akun.
8. Siklus kontrak selama bekerja: pengingat kontrak berakhir, perpanjangan, perubahan PKWT ke
   PKWTT, dan keputusan tidak diperpanjang.
9. Serah terima ke 20 untuk kontrak yang tidak diperpanjang dan pegawai yang tidak lulus masa
   percobaan.

**Di luar scope — untuk modul lain:**

| Kebutuhan | Pemilik | Titik sentuh dengan sub-modul ini |
| --- | --- | --- |
| Seleksi, tawaran kerja, MCU pra-kerja, pembuatan profil `Pending Onboarding` | 04 (`S-D2`) | 05 menerima `HrdCandidateHiringHandoff`. Pegawai yang batal hadir dikembalikan ke 04 untuk promosi talent pool (`HRD-DEC-080`) |
| Penyimpanan riwayat kontrak; penempatan unit, jabatan, dan atasan; mutasi, promosi, rotasi, demosi, Plt | 02 Workforce Core (`HRD-DEC-047` s.d. `HRD-DEC-049`, bagian 31.3) | 05 menetapkan aturan siklus kontrak, datanya tersimpan di `WfpContractHistory`. Penempatan pertama dibuat lewat aturan 02 |
| Isi master jenis kontrak, jenis kepegawaian, status kepegawaian, jenis tenaga | 01 Master Data HR | 05 membaca tandanya (`HRD-TF-042`); nilainya diisi lewat 01 |
| Materi, jadwal, dan pencatatan pelatihan wajib | 16 (`S-C2`) | 05 hanya membaca status lulus atau belum sebagai butir checklist |
| Kredensial, SPK, RKK | 14 — `BLOCKED` | 05 hanya membaca hasil gerbangnya. Perilaku selama 14 belum ada ditanyakan pada `HRD-Q-90` |
| Rekam kesehatan dan kelaikan kerja | 18, dan 04 untuk MCU pra-kerja | 05 hanya membaca kesimpulan kelaikan (`HRD-DEC-078`, `HRD-DEC-010`) |
| Jadwal dinas | 06 | 06 membaca status siap kerja sebelum menjadwalkan |
| Pembuatan akun, role, permission | Administrator (`HRD-DEP-003`, `OUT-03`) | 05 mengirim permintaan dan menerima kabar selesai |
| Gaji pertama dan perhitungannya | 10 | 10 membaca tanggal mulai efektif dan status kepegawaian |
| Pengunduran diri, PHK, pensiun, exit clearance, pencabutan akses | 20 (`BE-HRD-014`, `FE-HRD-017`) | 05 menyerahkan kasus tidak diperpanjang dan tidak lulus masa percobaan |
| Penilaian kinerja tahunan | 17 (`S-C3`) | Penilaian masa percobaan bukan penilaian kinerja tahunan |
| Mesin kotak masuk persetujuan | 21 | Persetujuan pada 05 masuk kotak masuk yang sama |

### 34.4 Bentuk blueprint

Bentuk blueprint **tetap `SINGLE`** sesuai `HRD-DEC-003` (`approved`). Pass ini mengisi bagian
onboarding dan kontrak dari slice `S-C4` dan tidak membuka sub-blueprint baru.
`shape_decided_by: USER` lewat keputusan lama, sehingga tidak ditanyakan ulang.

Catatan untuk desain: `S-C4` menggabungkan bab 05 dan bab 20, padahal bagian 20 sudah berjalan.
Apakah bagian 05 dipisah menjadi slice sendiri adalah keputusan `design-business-module` dan
`plan-module-delivery`, bukan bentuk blueprint.

### 34.5 Keputusan lama yang tetap mengikat dan tidak ditanyakan ulang

| Keputusan | Isi singkat | Pengaruh pada pass ini |
| --- | --- | --- |
| `HRD-DEC-003` | Satu blueprint utuh | Bentuk tidak ditanyakan ulang |
| `HRD-DEC-004` | Domain tanpa controller diturunkan ulang dari proses bisnis; model existing hanya kandidat | Dua struktur onboarding kembar (`HRD-TF-040`) boleh digabung atau dibuang saat desain |
| `HRD-DEC-005` | Kredensial kedaluwarsa memberi peringatan, tidak memblokir; blokir keras menunggu Komite Medik (`draft`) | Batas jawaban `HRD-Q-90` |
| `HRD-DEC-010` | HR dan atasan hanya melihat kesimpulan kelayakan kerja, bukan diagnosis (`draft`) | Butir kelaikan pada checklist hanya berisi kesimpulan |
| `HRD-DEC-019` | `Mst` untuk master, `Hrd` untuk entity operasional baru, `Trx` di-ratchet saat disentuh, `Wfp` tetap | Berlaku per entity seperti tabel `S-C4` pada roadmap |
| `HRD-DEC-031` | Penyetuju **MUST** berbeda dari pembuat | Berlaku untuk persetujuan kontrak, masa percobaan, dan siap kerja |
| `HRD-DEC-034` | Rantai persetujuan bawaan per jenis transaksi | Rantai kontrak dan masa percobaan ditanyakan pada pass ini |
| `HRD-DEC-047`, `HRD-DEC-049` | Penempatan berlaku-efektif milik 02; satu penempatan utama per jenis per tanggal | Penempatan pertama tidak dibuat dengan cara lain |
| `HRD-DEC-048`, `HRD-DEC-056`, `HRD-DEC-057` | Mutasi, promosi, dan sejenisnya dijalankan sebagai SK di 02 | Tidak dibahas di 05 |
| `HRD-DEC-051` | Satu nomor identitas = satu profil workforce | Pegawai yang direkrut ulang tidak mendapat profil baru |
| `HRD-DEC-075` | Profil `Pending Onboarding` dibuat saat tawaran diterima; belum aktif dinas dan belum punya akses klinis | Titik awal sub-modul ini |
| `HRD-DEC-078` | 05 hanya menerima kesimpulan kelaikan `FIT`, `FIT_WITH_RESTRICTIONS`, `TEMPORARILY_UNFIT`, `PERMANENTLY_UNFIT` | Bahan `HRD-Q-91` |
| `HRD-DEC-080` | Pegawai tidak hadir hari pertama membuka kembali kursi dan memicu promosi talent pool di 04 | Bahan `HRD-Q-84` |

### 34.6 Pertanyaan terbuka pass ini

Pertanyaan diajukan satu per satu, dengan latar belakang, contoh rumah sakit, dan alur tiap
pilihan. Status setiap baris diperbarui ketika pengguna menjawab. Nilai kebijakan seperti
"orientasi unit ICU 14 hari" **bukan** pertanyaan pass ini: sistem hanya menyediakan tempat
menyetelnya, nilainya diputuskan pemilik kebijakan rumah sakit.

| ID | Pertanyaan | Putaran | Owner | Memblokir | Status |
| --- | --- | --- | --- | --- | --- |
| `HRD-Q-82` | Batas scope sub-modul 05, terutama: keputusan "kontrak tidak diperpanjang" dan "tidak lulus masa percobaan" diambil di 05 lalu diserahkan ke 20 | 1 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-082` |
| `HRD-Q-83` | Kasus onboarding dibuka otomatis saat serah terima 04 dieksekusi, atau dibuka manual oleh HR; siapa koordinatornya; **dan** (digabung dari `HRD-Q-84`) apa yang terjadi bila pegawai batal bergabung sebelum hari pertama | 1 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-083` |
| `HRD-Q-84` | Pegawai batal hadir atau mundur sebelum hari pertama | 1 | Pengguna | `DESIGN` | `merged` ke `HRD-Q-83` (`HRD-DEC-081`) |
| `HRD-Q-85` | Kontrak pertama: kapan dibuat dan ditandatangani, siapa menyetujui, dan bolehkah mulai bekerja sebelum kontrak ditandatangani | 2 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-084` |
| `HRD-Q-86` | Masa percobaan: berlaku untuk siapa, lamanya, siapa menilai, hasil yang mungkin, boleh tidaknya diperpanjang, dan jalur tidak lulus. Bagian dari `HRD-Q-06` | 2 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-085` |
| `HRD-Q-87` | Checklist onboarding: template dibedakan berdasarkan apa, **dan** (digabung dari `HRD-Q-88`) siapa menandai butir selesai, butir mana yang butuh bukti, dan butir mana yang terisi otomatis | 3 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-086` |
| `HRD-Q-88` | Pelaksanaan butir checklist | 3 | Pengguna | `DESIGN` | `merged` ke `HRD-Q-87` (`HRD-DEC-081`) |
| `HRD-Q-89` | Pendampingan klinis: siapa pendampingnya, bagaimana hasilnya dinyatakan, bolehkah pegawai dinas selama masa pendampingan, **dan** (digabung dari `HRD-Q-90`) perlakuan kredensial selama sub-modul 14 masih `BLOCKED` | 4 | Pengguna, lalu Komite Medik untuk bagian kredensial | `DESIGN` | `resolved` — `HRD-DEC-087` (bagian kredensial tetap mengikuti `HRD-DEC-005` yang masih `draft`) |
| `HRD-Q-90` | Gerbang kredensial selama sub-modul 14 `BLOCKED` | 4 | Pengguna, lalu Komite Medik | `DESIGN` | `merged` ke `HRD-Q-89` (`HRD-DEC-081`) |
| `HRD-Q-91` | Definisi siap kerja: syarat wajib, siapa yang menyatakan, akibatnya pada status kepegawaian, jadwal dinas, dan gaji, **dan** (digabung dari `HRD-Q-92`) kapan akun aplikasi diminta dan aktif | 5 | Pengguna, Administrator untuk bagian akun | `DESIGN` | `resolved` — `HRD-DEC-088` |
| `HRD-Q-92` | Akun aplikasi selama onboarding | 5 | Pengguna, Administrator | `DESIGN` | `merged` ke `HRD-Q-91` (`HRD-DEC-081`) |
| `HRD-Q-93` | Siklus kontrak selama bekerja: pengingat dan keputusan perpanjang atau tidak diperpanjang, **dan** (digabung dari `HRD-Q-94` dan `HRD-Q-95`) perubahan PKWT ke PKWTT, kontrak yang lewat tanggal tanpa keputusan, serta koreksi kontrak yang salah | 6 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-089` |
| `HRD-Q-94` | Perubahan PKWT ke PKWTT dan kontrak yang lewat tanggal | 6 | Pengguna | `DESIGN` | `merged` ke `HRD-Q-93` (`HRD-DEC-081`) |
| `HRD-Q-95` | Koreksi dan pembatalan kontrak | 6 | Pengguna | `DESIGN` | `merged` ke `HRD-Q-93` (`HRD-DEC-081`) |
| `HRD-Q-96` | Data awal kontrak untuk pegawai yang sudah bekerja (`HRD-TF-044`: 0 kontrak untuk 55 profil), **dan** (digabung dari `HRD-Q-97`) penutupan `HRD-Q-05` untuk tabel onboarding, masa percobaan, dan kontrak tidak diperpanjang (`HRD-TF-047`) | 6 | Pengguna / pemilik database | `DESIGN` | `resolved` — `HRD-DEC-090` |
| `HRD-Q-97` | Penutupan `HRD-Q-05` untuk tabel 05 | 6 | Pengguna / pemilik database | `DESIGN` | `merged` ke `HRD-Q-96` (`HRD-DEC-081`) |

Setelah penggabungan, pertanyaan yang tersisa tinggal delapan: `HRD-Q-83`, `HRD-Q-85`, `HRD-Q-86`,
`HRD-Q-87`, `HRD-Q-89`, `HRD-Q-91`, `HRD-Q-93`, dan `HRD-Q-96`. Penggabungan dilakukan karena
pengguna meminta proses yang sederhana (`HRD-DEC-081`): pertanyaan yang jawabannya saling
bergantung diputuskan sekaligus. Daftar ini dapat bertambah bila jawaban pengguna memunculkan
pertanyaan turunan.

### 34.7 Keputusan yang lahir pada pass ini

#### `HRD-DEC-081` — Sub-modul 05 dirancang sederhana: satu pengaju, HRD memutuskan

| Field | Isi |
| --- | --- |
| Type | Decision — prinsip desain yang mengikat seluruh jawaban pass ini |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — instruksi langsung: "sistem ini yang dibuat simple, bagus dan berlaku pada rumah sakit umum, dan tidak merepotkan dari segi user"; ditegaskan ulang: "buatkan sistem yang sederhana, bagus, profesional dan sesuai kebutuhan rumah sakit pada umumnya" |
| Bukti pemicu | Flowchart Perubahan Data Karyawan yang dilampirkan pengguna, 4 November 2026: pegawai mengubah data → sistem mendeteksi isian yang berubah → bila sensitif wajib lampirkan bukti → pengajuan dikirim → HRD memeriksa nilai lama dan baru → HRD memilih **Setujui**, **Revisi**, atau **Tolak** → bila disetujui data diperbarui |

**Isi keputusan:**

1. `ONE_SUBMITTER_HRD_DECIDES`: Setiap pengajuan pada sub-modul 05 memakai pola yang sama dengan
   Perubahan Data Karyawan. Satu pihak mengajukan, lalu HRD memutuskan dengan tiga pilihan:
   **Setujui**, **Minta Revisi**, atau **Tolak**. Rantai persetujuan bertingkat tidak dipakai,
   kecuali peraturan atau keputusan lama mewajibkannya.
2. `MAKER_CHECKER_KEPT`: Bila yang mengajukan adalah petugas HRD sendiri, yang memutuskan adalah
   petugas HRD lain. Aturan `HRD-DEC-031` (penyetuju berbeda dari pembuat) tetap berlaku.
3. `CHECKLIST_OVER_SCREENS`: Hal yang cukup dicatat "sudah atau belum, beserta bukti" —
   orientasi, dokumen, pendampingan klinis — dijadikan butir checklist onboarding, bukan layar
   atau proses tersendiri.
4. `AUTOMATE_WHAT_SYSTEM_KNOWS`: Data yang sudah ada di sistem diisi otomatis dan tidak diketik
   ulang: data pegawai dan tanggal masuk dari rekrutmen (04), status pelatihan wajib (16), dan
   kesimpulan kelaikan kerja (04/18).
5. `EVIDENCE_ONLY_WHEN_NEEDED`: Lampiran bukti hanya diwajibkan untuk hal yang punya akibat
   hukum atau akreditasi, misalnya kontrak bertanda tangan dan hasil masa percobaan. Butir biasa
   cukup dicentang.
6. `GENERAL_HOSPITAL_DEFAULT`: Bawaan sistem disesuaikan dengan rumah sakit umum pada umumnya.
   Fitur khas rumah sakit sangat besar atau rumah sakit pendidikan — penilaian berbobot oleh
   banyak penilai, template bertingkat per entitas hukum dan site, alur paralel banyak unit —
   tidak dibuat pada rilis pertama.
7. `LAW_NOT_TRADED_FOR_SIMPLICITY`: Kesederhanaan tidak boleh melanggar peraturan
   ketenagakerjaan, standar akreditasi, atau keputusan keamanan dan privasi yang sudah
   disetujui.
8. `QUESTIONS_MERGED`: Pertanyaan pass ini yang saling bergantung digabung (bagian 34.6),
   sehingga wawancara tinggal delapan pertanyaan.

**Contoh penerapan.** Kepala Ruangan ICU, Sari, menilai masa percobaan seorang perawat lalu
menekan **Ajukan**. Dodi dari HRD membuka pengajuan, melihat nilai dan lampiran, lalu memilih
**Setujui**. Tidak ada langkah ke Kepala Bidang Keperawatan atau Direktur. Bila Dodi sendiri
yang membuat pengajuan, yang memutuskan adalah petugas HRD lain, misalnya Kepala HRD.

**Uji keputusan:** tidak ada satu pun alur pada sub-modul 05 yang membutuhkan lebih dari satu
langkah persetujuan, kecuali alur itu menyebut peraturan atau keputusan lama yang
mewajibkannya.

#### `HRD-DEC-082` — Batas scope sub-modul 05; keputusan kontrak dan masa percobaan diambil di 05, proses keluar dijalankan di 20

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-82` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — tidak menolak rekomendasi opsi A dan draf scope bagian 34.3, lalu dua kali meminta wawancara dilanjutkan ("oke boleh lanjutkan grill-me"; "lanjutkan … buatkan sistem yang sederhana"). Pengguna dapat mengoreksinya kapan saja; koreksi menjadikan keputusan ini `superseded` |
| Bukti pemicu | Buku panduan bab 05 baris 446–512 dan bab 20 baris 1736; `HRD-TF-048` |

**Isi keputusan:**

1. `SCOPE_05_LOCKED`: Daftar di dalam dan di luar scope pada bagian 34.3 berlaku.
2. `CONTRACT_DECISIONS_IN_05`: Seluruh keputusan tentang kontrak — perpanjang, tidak
   diperpanjang, ubah PKWT ke PKWTT — dan hasil masa percobaan diambil di sub-modul 05.
3. `SEPARATION_EXECUTED_IN_20`: Bila hasilnya "tidak diperpanjang" atau "tidak lulus masa
   percobaan", sub-modul 05 menyerahkan kasus ke 20 beserta tanggal terakhir bekerja. Sub-modul
   20 menjalankan exit clearance seperti biasa dan tidak mengambil ulang keputusan itu.

**Contoh.** Kontrak PKWT Budi, petugas farmasi, berakhir 31 Maret 2027. Kepala Instalasi
Farmasi mengajukan "tidak diperpanjang" beserta alasannya di 05. HRD memilih **Setujui**
(`HRD-DEC-081`). Sistem mencatat tanggal pemberitahuan kepada Budi, lalu menyerahkan kasus ke 20
dengan tanggal terakhir bekerja 31 Maret 2027. Di 20, petugas hanya menjalankan pengembalian aset,
pencabutan akses, dan gaji terakhir.

#### `HRD-DEC-083` — Kasus onboarding dibuat otomatis saat serah terima; batal bergabung ditandai HRD tanpa persetujuan berjenjang

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-83` dan `HRD-Q-84` (digabung) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | `HRD-DEC-075`, `HRD-DEC-080`, `HRD-DEC-081`; `HRD-TF-045` |

**Isi keputusan:**

1. `AUTO_CASE_ON_HANDOFF`: Saat HR Manager menjalankan **Serahkan ke Onboarding** pada
   rekrutmen (04), sistem langsung membuat satu kasus onboarding untuk pegawai itu. Satu serah
   terima menghasilkan tepat satu kasus; menekan tombol dua kali tidak membuat kasus kedua.
2. `PREFILLED_FROM_HANDOFF`: Kasus terisi otomatis dari data rekrutmen: nama, unit, jabatan,
   dan tanggal masuk. Checklist diambil dari template yang cocok dengan pegawai itu. Bila tidak
   ada yang cocok, sistem memakai template umum rumah sakit.
3. `COORDINATOR_DEFAULTS_TO_EXECUTOR`: Koordinator kasus otomatis petugas HRD yang menjalankan
   serah terima. HRD dapat mengalihkan koordinator ke petugas HRD lain.
4. `UNIT_HEAD_SEES_INCOMING_STAFF`: Kepala unit tujuan melihat pegawai baru yang akan masuk ke
   unitnya beserta tanggal masuknya.
5. `CANCEL_JOIN_BY_HRD`: Bila pegawai tidak datang atau mundur sebelum mulai bekerja, petugas
   HRD menekan **Batal Bergabung**, wajib memilih alasan (`Tidak hadir`, `Mengundurkan diri`,
   atau `Lainnya`) dan menulis catatan. Tindakan ini **tidak** memerlukan persetujuan, karena
   isinya mencatat fakta, bukan keputusan kebijakan.
6. `CANCEL_JOIN_EFFECTS`: Setelah **Batal Bergabung**, sistem menutup kasus onboarding,
   menonaktifkan profil pegawai tanpa menghapusnya, menandai serah terima sebagai batal, dan
   mengembalikan kursi ke rekrutmen agar kandidat cadangan dapat dipromosikan (`HRD-DEC-080`).
7. `CANCEL_JOIN_ONLY_BEFORE_FIRST_DAY`: **Batal Bergabung** hanya tersedia selama pegawai
   belum tercatat hadir pada hari pertama. Setelah tercatat hadir, keluarnya pegawai diproses
   sebagai pengunduran diri di sub-modul 20.

**Perubahan status kasus onboarding yang lahir dari keputusan ini:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Serahkan ke Onboarding (di 04) | Onboarding berjalan | HR Manager, lewat 04 | Tawaran final diterima dan kelaikan kerja `FIT` atau `FIT_WITH_RESTRICTIONS` (`HRD-DEC-078`) |
| Onboarding berjalan | Batal Bergabung | Dibatalkan | Petugas HRD | Pegawai belum tercatat hadir hari pertama; alasan dan catatan wajib diisi |
| Onboarding berjalan | Dinyatakan siap kerja | Selesai | Ditentukan `HRD-Q-91` | Ditentukan `HRD-Q-91` |

Nama status di atas adalah nama bisnis. Nama kode statusnya ditetapkan saat desain.

**Contoh.** HR Manager menyerahkan Rina, perawat ICU dengan tanggal masuk 1 Februari 2027, ke
onboarding pada 15 Januari 2027. Kasus Rina langsung terbentuk dengan checklist template perawat,
dan koordinatornya Dodi. Sari, Kepala Ruangan ICU, melihat Rina pada daftar pegawai yang akan
masuk. Pada 1 Februari Rina tidak datang dan tidak dapat dihubungi. Pada 3 Februari Dodi menekan
**Batal Bergabung** dengan alasan `Tidak hadir`. Kasus Rina tertutup, profilnya nonaktif tetapi
masih bisa ditelusuri, dan kursi perawat ICU kembali terbuka di rekrutmen sehingga Recruiter
dapat menawarkan kursi itu kepada kandidat cadangan peringkat pertama.

**Diputuskan saat desain, bukan di sini:** cara mencatat "hadir hari pertama" (butir checklist
atau data kehadiran), batas hari setelah tanggal masuk untuk menandai tidak hadir, dan perilaku
bila rumah sakit belum punya template umum sama sekali.

#### `HRD-DEC-084` — Kontrak pertama disusun otomatis dari tawaran yang disetujui; sah setelah scan bertanda tangan diunggah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-85` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | `HRD-DEC-079` (tawaran sudah disetujui berjenjang), `HRD-DEC-081`; `HRD-TF-044`; PP 35/2021 (PKWT wajib tertulis) |

**Isi keputusan:**

1. `CONTRACT_DRAFT_FROM_OFFER`: Begitu kasus onboarding terbentuk, sistem menyiapkan draf
   kontrak pertama dari tawaran final yang sudah disetujui: jenis kontrak, tanggal mulai,
   tanggal berakhir (untuk PKWT), jabatan, unit, dan gaji. Petugas HRD tidak mengetik ulang.
2. `NO_SECOND_APPROVAL`: Kontrak pertama **tidak** melewati persetujuan lagi, karena seluruh
   isinya sudah disetujui pada tawaran (`HRD-DEC-079`).
3. `SIGNED_SCAN_REQUIRED`: Kontrak baru sah di sistem setelah petugas HRD mengunggah scan
   kontrak yang sudah ditandatangani pegawai dan pejabat rumah sakit, lalu menekan
   **Tandai Sudah Ditandatangani**. Tanpa lampiran, tombol itu tidak dapat dipakai.
4. `SAVED_AS_CURRENT_CONTRACT`: Kontrak yang sudah ditandatangani tersimpan sebagai kontrak
   berjalan pada riwayat kontrak pegawai (sub-modul 02, `WfpContractHistory`).
5. `NO_READY_FOR_WORK_WITHOUT_SIGNED_CONTRACT`: Pegawai **tidak dapat** dinyatakan siap kerja
   selama kontrak pertamanya belum berstatus sudah ditandatangani. Kontrak ditandatangani paling
   lambat pada hari pertama.
6. `CHANGE_THROUGH_OFFER_ONLY`: Bila isi kontrak harus berbeda dari tawaran — misalnya gaji,
   jabatan, atau jenis kontrak — kontrak tidak diubah langsung. Yang direvisi adalah tawaran di
   rekrutmen (04), sehingga persetujuan gajinya tetap sah, lalu draf kontrak disusun ulang dari
   tawaran yang baru.

**Perubahan status kontrak pertama:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Kasus onboarding terbentuk | Draf | Sistem | Tawaran final disetujui (`HRD-DEC-079`) |
| Draf | Tandai Sudah Ditandatangani | Berjalan | Petugas HRD | Scan kontrak bertanda tangan diunggah |
| Draf | Tawaran direvisi di 04 | Draf baru menggantikan draf lama | Sistem | Revisi tawaran disetujui di 04 |
| Draf | Batal Bergabung (`HRD-DEC-083`) | Dibatalkan | Petugas HRD | Pegawai belum tercatat hadir hari pertama |

**Contoh.** Tawaran Rina disetujui: PKWT 12 bulan, Perawat Pelaksana ICU, gaji pokok
Rp 5.500.000. Saat kasus onboarding Rina terbentuk pada 15 Januari 2027, sistem menyiapkan draf
kontrak PKWT 1 Februari 2027 s.d. 31 Januari 2028 dengan gaji pokok Rp 5.500.000. Dodi mencetak
draf itu. Rina dan Direktur menandatanganinya pada 1 Februari pagi. Dodi mengunggah scan-nya dan
menekan **Tandai Sudah Ditandatangani**. Kontrak itu kini menjadi kontrak berjalan Rina. Andai
Rina meminta gaji Rp 6.000.000 setelah draf dicetak, Dodi tidak mengubah angka di kontrak;
Recruiter merevisi tawaran di rekrutmen, persetujuannya berjalan lagi sesuai `HRD-DEC-079`, lalu
draf kontrak disusun ulang.

**Uji keputusan:** (a) tombol siap kerja tetap tidak aktif selama kontrak berstatus Draf;
(b) tombol **Tandai Sudah Ditandatangani** menolak bila belum ada lampiran; (c) tidak ada isian
gaji yang dapat diubah langsung pada draf kontrak.

#### `HRD-DEC-085` — Masa percobaan hanya untuk PKWTT, tiga bulan, hasil Lulus atau Tidak Lulus, lulus otomatis bila tidak dinilai

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-86`; menutup bagian masa percobaan dari `HRD-Q-06`; menyelesaikan conflict `HRD-TF-043` pada tingkat aturan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | PP 35/2021 (PKWT tidak boleh mensyaratkan masa percobaan); UU 13/2003 Pasal 60 (masa percobaan PKWTT paling lama 3 bulan); buku panduan bab 05 baris 450, 509–510; `HRD-TF-042`, `HRD-TF-043`, `HRD-TF-048`; `HRD-DEC-081` |

**Isi keputusan:**

1. `PROBATION_BY_CONTRACT_TYPE`: Ada tidaknya masa percobaan ditentukan **hanya** oleh jenis
   kontrak (`MstContractType.IsProbationApplicable`). Jenis PKWTT bernilai ya; jenis PKWT
   bernilai tidak. Template onboarding (`RequiresProbationReview`), jenis kepegawaian, dan
   status pegawai **tidak** menentukan masa percobaan.
2. `NO_PROBATION_ON_PKWT`: Sistem menolak pengisian tanggal masa percobaan pada kontrak yang
   jenisnya tidak mengizinkan masa percobaan, termasuk pada layar riwayat kontrak sub-modul 02.
   Label "Probation" sebagai jenis kepegawaian atau status pegawai (`HRD-TF-043`) tidak dipakai
   lagi sebagai cara mencatat masa percobaan.
3. `THREE_MONTHS_FIXED`: Masa percobaan berlaku 3 bulan sejak tanggal mulai kontrak, dibuat
   otomatis saat kontrak PKWTT pertama ditandatangani. Masa percobaan tidak dapat diperpanjang.
   *Diperjelas oleh `HRD-DEC-089` butir 6:* "kontrak PKWTT pertama" berarti pegawai yang sejak
   awal bergabung sebagai PKWTT; pengangkatan dari PKWT ke PKWTT tidak memperoleh masa percobaan.
4. `REMINDER_TO_SUPERVISOR`: Dua minggu sebelum masa percobaan berakhir, atasan langsung pegawai
   menerima pengingat untuk menilai.
5. `SIMPLE_RESULT`: Atasan langsung mengisi hasil **Lulus** atau **Tidak Lulus** beserta alasan
   singkat. Lampiran penilaian **wajib** bila hasilnya Tidak Lulus, dan tidak wajib bila Lulus.
   Tidak ada skor berbobot.
6. `HRD_DECIDES`: Atasan menekan **Ajukan**; petugas HRD memilih **Setujui**, **Minta Revisi**,
   atau **Tolak** (`HRD-DEC-081`).
7. `PASS_EFFECT`: Bila Lulus disetujui, masa percobaan selesai dan pegawai berstatus pegawai
   tetap penuh.
8. `FAIL_EFFECT`: Bila Tidak Lulus disetujui, kasus diserahkan ke sub-modul 20 dengan tanggal
   terakhir bekerja paling lambat tanggal akhir masa percobaan (`HRD-DEC-082`).
9. `AUTO_PASS_ON_EXPIRY`: Bila sampai tanggal akhir masa percobaan belum ada hasil yang
   disetujui HRD, sistem menetapkan pegawai **lulus otomatis** dan memberi tahu HRD serta atasan.
   Pengajuan Tidak Lulus yang belum disetujui pada tanggal itu ditutup otomatis dan tidak dapat
   disetujui lagi.

**Perubahan status masa percobaan:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Kontrak PKWTT pertama ditandatangani | Berjalan | Sistem | Jenis kontrak mengizinkan masa percobaan |
| Berjalan | Ajukan hasil | Menunggu keputusan HRD | Atasan langsung | Hasil dan alasan diisi; lampiran wajib bila Tidak Lulus |
| Menunggu keputusan HRD | Minta Revisi | Berjalan | Petugas HRD | Catatan revisi wajib |
| Menunggu keputusan HRD | Tolak | Berjalan | Petugas HRD | Alasan penolakan wajib; atasan dapat mengajukan ulang sebelum tanggal akhir |
| Menunggu keputusan HRD | Setujui hasil Lulus | Lulus | Petugas HRD | Penyetuju bukan pengaju (`HRD-DEC-031`) |
| Menunggu keputusan HRD | Setujui hasil Tidak Lulus | Tidak Lulus — diserahkan ke 20 | Petugas HRD | Disetujui paling lambat tanggal akhir masa percobaan |
| Berjalan atau Menunggu keputusan HRD | Tanggal akhir lewat tanpa hasil disetujui | Lulus otomatis | Sistem | — |

**Contoh.** Andi, apoteker, diangkat sebagai pegawai tetap (PKWTT) per 1 Februari 2027. Saat
kontraknya ditandatangani, sistem membuat masa percobaan 1 Februari s.d. 30 April 2027. Pada
16 April, Kepala Instalasi Farmasi menerima pengingat. Ia memilih **Lulus** dengan alasan
"menguasai SOP dispensing dan pelayanan informasi obat", lalu menekan **Ajukan**. Dodi dari HRD
menekan **Setujui**, dan Andi menjadi pegawai tetap penuh. Andaikan Kepala Instalasi lupa
menilai sampai 30 April, sistem menetapkan Andi lulus otomatis pada tanggal itu dan memberi tahu
HRD. Sebaliknya, Rina yang PKWT tidak mendapat masa percobaan sama sekali; bila petugas mencoba
mengisi tanggal masa percobaan pada kontrak Rina, sistem menolaknya.

**Uji keputusan:** (a) kontrak PKWT ditolak bila diisi tanggal masa percobaan; (b) kontrak
PKWTT otomatis memperoleh masa percobaan tepat 3 bulan; (c) pengajuan Tidak Lulus tanpa
lampiran ditolak; (d) masa percobaan tanpa hasil disetujui berubah menjadi Lulus otomatis pada
tanggal akhirnya; (e) tidak ada tombol perpanjangan masa percobaan.

**Akibat pada model kandidat (untuk desain):** isian skor pada `TrxProbationReview`
(`PerformanceScore`, `CompetencyScore`, `AttendanceScore`, `OverallScore`) dan
`ExtendedProbationEndDate` tidak dipakai pada rilis pertama.

#### `HRD-DEC-086` — Checklist onboarding dari template berlapis Umum + Klinis + Unit; tiga jenis butir; tanpa verifikasi per butir

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-87` dan `HRD-Q-88` (digabung) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 05 baris 448, 455–456, 511; `HRD-TF-040`, `HRD-TF-041`; `HRD-DEC-081` |

**Isi keputusan:**

1. `THREE_TEMPLATE_LAYERS`: Template checklist onboarding hanya punya tiga lapis:
   - **Template Umum RS** — tepat satu yang aktif, berlaku untuk semua pegawai baru;
   - **Template Tambahan Tenaga Klinis** — tepat satu yang aktif, berlaku untuk pegawai yang
     jenis tenaganya klinis;
   - **Template Tambahan Unit** — nol atau satu per unit, hanya dibuat untuk unit yang punya
     kebutuhan khusus.
2. `AUTO_MERGE`: Saat kasus onboarding terbentuk (`HRD-DEC-083`), sistem menggabungkan lapis
   yang berlaku menjadi satu checklist pegawai. Template per jabatan, per site, atau per
   entitas hukum **tidak** dipakai pada rilis pertama (`HRD-DEC-081` butir 6).
3. `FIXED_RESPONSIBLE_PARTY`: Setiap butir punya penanggung jawab tetap menurut perannya:
   **HRD** atau **Kepala Unit tujuan**. Hanya penanggung jawab itu yang dapat mencentang butir.
4. `THREE_ITEM_KINDS`: Butir terdiri atas tiga jenis:
   - **Butir biasa** — cukup dicentang **Selesai**;
   - **Butir wajib bukti** — tidak dapat dicentang sebelum lampiran diunggah;
   - **Butir otomatis** — tercentang sendiri oleh sistem dan **tidak dapat** dicentang tangan:
     kontrak sudah ditandatangani (`HRD-DEC-084`), pelatihan wajib lulus (dibaca dari
     sub-modul 16), dan kesimpulan kelaikan kerja (dibaca dari rekrutmen, `HRD-DEC-078`).
5. `NO_PER_ITEM_VERIFICATION`: Tidak ada langkah verifikasi orang kedua per butir. Pemeriksaan
   menyeluruh dilakukan sekali oleh HRD saat menyatakan siap kerja (`HRD-Q-91`).
6. `PROGRESS_VISIBLE`: Kasus menampilkan kemajuan dalam bentuk jumlah butir selesai dari total
   butir, misalnya "7 dari 10 butir selesai".
7. `TEMPLATE_CHANGE_NOT_RETROACTIVE`: Perubahan template hanya berlaku untuk kasus onboarding
   yang terbentuk sesudah perubahan itu. Checklist pegawai yang sedang berjalan tidak berubah
   sendiri.

**Contoh.** HRD menyiapkan Template Umum RS (6 butir: hadir hari pertama, orientasi umum RS
dengan lampiran daftar hadir, ID card dan seragam, data rekening, kontrak ditandatangani
[otomatis], kelaikan kerja [otomatis]), Template Tambahan Tenaga Klinis (2 butir: pelatihan wajib
BLS/BTCLS lulus [otomatis dari 16], preceptor ditetapkan — lihat `HRD-DEC-087`), dan Template Tambahan Unit ICU
(2 butir: orientasi alat ventilator, SOP eskalasi pasien kritis). Rina, perawat ICU, mendapat
checklist berisi 10 butir. Dodi dari HRD mencentang butir umum, Sari, Kepala Ruangan ICU,
mencentang butir ICU. Budi, petugas administrasi keuangan, hanya mendapat 6 butir Template Umum.
Bila bulan Maret materi PPI ditambahkan ke Template Umum, pegawai yang masuk sesudahnya
mendapat butir baru itu, sedangkan checklist Rina yang sudah berjalan tetap seperti semula.

**Uji keputusan:** (a) perawat ICU memperoleh gabungan tiga lapis, pegawai non-klinis di unit
tanpa template tambahan hanya memperoleh lapis umum; (b) butir wajib bukti menolak dicentang
tanpa lampiran; (c) butir otomatis tidak dapat dicentang tangan; (d) Kepala Unit tidak dapat
mencentang butir milik HRD, dan sebaliknya.

**Akibat pada model kandidat (untuk desain):** kolom pembeda template pada `MstOnboardingTemplate`
(entitas hukum, site, departemen, jabatan, kategori, jenis kepegawaian) tidak dipakai pada rilis
pertama; isian `RequiresVerification` per butir tidak dipakai (`NO_PER_ITEM_VERIFICATION`).

#### `HRD-DEC-087` — Pendampingan klinis berjalan sesudah siap kerja dengan penanda "Didampingi"; Kepala Unit menyatakan siap mandiri; kredensial hanya peringatan selama 14 belum jalan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-89` dan `HRD-Q-90` (digabung) |
| Owner | Pengguna (`HRD-DEC-015`). Bagian kredensial tetap tunduk pada `HRD-DEC-005` (`draft`, menunggu Komite Medik) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 05 baris 450, 457, 478, 498, 510; `HRD-DEC-005`, `HRD-DEC-061`, `HRD-DEC-077`, `HRD-DEC-085`, `HRD-DEC-086` |

**Isi keputusan:**

1. `PRECEPTORSHIP_SEPARATE_FROM_PROBATION`: Pendampingan klinis berlaku untuk tenaga klinis
   baru apa pun jenis kontraknya, dan tidak ada hubungannya dengan masa percobaan
   (`HRD-DEC-085`).
2. `PRECEPTOR_ASSIGNED_BEFORE_READY`: Template Tambahan Tenaga Klinis memuat butir wajib
   **Preceptor ditetapkan**, diisi Kepala Unit dengan memilih nama preceptor. Butir ini harus
   selesai sebelum pegawai dinyatakan siap kerja.
3. `READY_DOES_NOT_WAIT_FOR_PRECEPTORSHIP`: Pendampingan berjalan **sesudah** siap kerja.
   Pegawai masuk jadwal dan absensi seperti biasa selama didampingi.
4. `ACCOMPANIED_FLAG`: Selama pendampingan, profil dan jadwal pegawai menampilkan penanda
   **Didampingi** beserta nama preceptor. Aturan penjadwalan berpasangan ditetapkan sub-modul 06;
   sub-modul 05 hanya menyediakan penandanya. Pada perencanaan tenaga, pegawai yang masih
   didampingi terhitung pada lapisan "belum memenuhi kompetensi" (`HRD-DEC-061`).
5. `UNIT_HEAD_DECLARES_INDEPENDENT`: Kepala Unit menekan **Siap Mandiri** dan wajib
   melampirkan form penilaian kompetensi atau logbook pendampingan. Penanda **Didampingi**
   hilang sejak itu. Kepala Unit juga dapat mengganti preceptor selama pendampingan berjalan.
6. `CLINICAL_DECISION_NOT_HRD`: Pernyataan **Siap Mandiri** **tidak** memerlukan persetujuan HRD,
   karena menilai kompetensi klinis bukan wewenang HRD (sejalan `HRD-DEC-077`). HRD menerima
   pemberitahuan. Ini satu-satunya pengecualian dari pola `HRD-DEC-081` pada pass ini, dan
   alasannya kewenangan klinis.
7. `CREDENTIAL_WARNING_ONLY_UNTIL_14`: Selama sub-modul 14 belum berjalan, kasus onboarding dan
   profil tenaga klinis menampilkan peringatan "Kewenangan klinis (SPK/RKK) belum tercatat".
   Peringatan ini **tidak memblokir** siap kerja maupun penjadwalan, sesuai posisi sementara
   `HRD-DEC-005`. Setelah sub-modul 14 berjalan, aturan blokir ditetapkan Komite
   Medik/Keperawatan, bukan oleh keputusan ini.

**Perubahan status pendampingan klinis:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Butir **Preceptor ditetapkan** dicentang | Preceptor ditetapkan | Kepala Unit | Nama preceptor dipilih |
| Preceptor ditetapkan | Pegawai dinyatakan siap kerja | Didampingi | Sistem | `HRD-Q-91` |
| Didampingi | Ganti preceptor | Didampingi | Kepala Unit | Nama preceptor baru dipilih |
| Didampingi | Siap Mandiri | Mandiri | Kepala Unit | Lampiran penilaian kompetensi atau logbook wajib |

**Contoh.** Sari, Kepala Ruangan ICU, menetapkan Tono sebagai preceptor Rina pada
1 Februari 2027. Rina dinyatakan siap kerja pada 4 Februari, lalu dijadwalkan dinas pagi dan
siang bersama Tono; di jadwal ICU nama Rina bertanda **Didampingi — Tono**. Profil Rina juga
menampilkan peringatan "Kewenangan klinis (SPK/RKK) belum tercatat", tetapi Rina tetap dapat
dijadwalkan. Pada 15 Maret 2027 Sari menilai Rina sudah mampu mengelola dua pasien ventilator
secara mandiri, mengunggah logbook pendampingan, dan menekan **Siap Mandiri**. Penanda di jadwal
hilang dan Dodi dari HRD menerima pemberitahuan tanpa perlu menyetujui.

**Uji keputusan:** (a) pegawai klinis tidak dapat dinyatakan siap kerja sebelum butir
**Preceptor ditetapkan** selesai; (b) pegawai bertanda **Didampingi** tetap dapat dijadwalkan;
(c) **Siap Mandiri** menolak tanpa lampiran; (d) **Siap Mandiri** tidak masuk kotak persetujuan
HRD; (e) peringatan kredensial tidak menghalangi siap kerja selama sub-modul 14 belum berjalan.

#### `HRD-DEC-088` — Siap kerja dinyatakan HRD setelah semua butir wajib selesai; akun dibuka bertahap; gaji sejak tanggal mulai kontrak

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-91` dan `HRD-Q-92` (digabung) |
| Owner | Pengguna (`HRD-DEC-015`). Cara teknis pengiriman permintaan akun ditetapkan bersama Administrator (`HRD-DEP-003`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 05 baris 458, 476, 479, 503, 512; `HRD-TF-042`, `HRD-TF-046`; `HRD-DEC-075`, `HRD-DEC-078`, `HRD-DEC-084`, `HRD-DEC-086`, `HRD-DEC-087` |

**Isi keputusan:**

1. `READY_GATE_REQUIRED_ITEMS`: Tombol **Nyatakan Siap Kerja** hanya aktif bila **seluruh butir
   wajib** checklist sudah selesai. Butir wajib selalu mencakup: hadir hari pertama, kontrak
   sudah ditandatangani (`HRD-DEC-084`), dan kesimpulan kelaikan kerja `FIT` atau
   `FIT_WITH_RESTRICTIONS` (`HRD-DEC-078`); untuk tenaga klinis juga **Preceptor ditetapkan**
   (`HRD-DEC-087`). Butir lain wajib atau tidak menurut template.
2. `HRD_DECLARES_READY`: Petugas HRD memeriksa checklist sekali secara menyeluruh lalu menekan
   **Nyatakan Siap Kerja**. Siap kerja **tidak** terjadi otomatis.
3. `READY_EFFECTS`: Setelah dinyatakan siap kerja, sistem mengubah status kepegawaian dari
   `Pending Onboarding` menjadi **Aktif**, membuat pegawai boleh dijadwalkan (sub-modul 06),
   menyalakan penanda **Didampingi** bagi tenaga klinis (`HRD-DEC-087`), menutup kasus onboarding
   sebagai **Selesai**, dan mengirim permintaan pembukaan akses kerja sesuai jabatan, termasuk
   akses klinis.
4. `OPTIONAL_ITEMS_MAY_FOLLOW`: Butir yang tidak wajib boleh diselesaikan sesudah siap kerja dan
   tidak menghalanginya. Butir itu tetap tampil sebagai sisa pekerjaan sampai dicentang.
5. `RESTRICTION_SHOWN_TO_UNIT_HEAD`: Bila kelaikan kerja `FIT_WITH_RESTRICTIONS`, Kepala Unit
   melihat catatan pembatasan kerja — tanpa diagnosis (`HRD-DEC-010`, `HRD-DEC-078`) — saat
   pegawai dinyatakan siap kerja.
6. `ACCOUNT_REQUESTED_AT_CASE_CREATION`: Permintaan akun aplikasi dikirim otomatis saat kasus
   onboarding terbentuk (`HRD-DEC-083`).
7. `SELF_SERVICE_FROM_DAY_ONE`: Akun aktif setelah pegawai tercatat hadir pada hari pertama,
   dengan **akses layanan mandiri saja**: profil, absensi, slip gaji, dan materi orientasi.
8. `WORK_ACCESS_AT_READY`: Akses kerja sesuai jabatan, termasuk akses klinis, baru dibuka setelah
   pegawai dinyatakan siap kerja. Sebelum itu tidak ada akses klinis (`HRD-DEC-075`).
9. `PAY_FROM_CONTRACT_START`: Gaji dihitung sejak tanggal mulai kontrak, termasuk hari-hari
   orientasi sebelum siap kerja, bukan sejak tanggal siap kerja.

**Perubahan status kepegawaian:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Serah terima dari 04 | `Pending Onboarding` | HR Manager, lewat 04 | `HRD-DEC-075` |
| `Pending Onboarding` | Nyatakan Siap Kerja | Aktif | Petugas HRD | Seluruh butir wajib selesai |
| `Pending Onboarding` | Batal Bergabung | Nonaktif | Petugas HRD | `HRD-DEC-083` |

**Contoh.** Kasus onboarding Rina terbentuk pada 15 Januari 2027 dan permintaan akunnya langsung
terkirim. Pada 1 Februari Rina tercatat hadir, kontraknya ditandatangani, dan akunnya aktif
untuk layanan mandiri; Rina dapat absen dan membuka materi orientasi. Rina mengikuti orientasi
umum pada 1–2 Februari dan orientasi ICU pada 3 Februari. Pada 4 Februari seluruh butir wajib
selesai; butir seragam belum, tetapi butir itu tidak wajib. Dodi memeriksa checklist dan menekan
**Nyatakan Siap Kerja**. Status Rina menjadi Aktif, Sari dapat menjadwalkannya mulai 5 Februari
dengan penanda **Didampingi — Tono**, dan akses rekam medis ICU Rina dibuka. Gaji Februari Rina
dihitung sejak 1 Februari.

**Uji keputusan:** (a) tombol **Nyatakan Siap Kerja** tidak aktif selama masih ada butir wajib
belum selesai; (b) pegawai `Pending Onboarding` ditolak saat dijadwalkan; (c) akun sebelum siap
kerja tidak punya akses selain layanan mandiri; (d) gaji periode pertama dihitung dari tanggal
mulai kontrak.

**Dependency yang lahir dari keputusan ini — dicatat, tidak dirancang di sini:**

| Kebutuhan | Pemilik | Keadaan hari ini |
| --- | --- | --- |
| Baris status kepegawaian `Pending Onboarding` dan Aktif dengan tanda `IsSchedulable` dan `IsPayrollEligible` yang sesuai | 01 Master Data HR | Hanya 1 baris `Legacy` (`HRD-TF-042`, `HRD-TF-046`) |
| Pembuatan akun dan pembukaan akses bertahap | Administrator (`HRD-DEP-003`) | Kontrak integrasi belum ada |
| Penolakan menjadwalkan pegawai yang belum siap kerja | 06 Penjadwalan | Membaca `IsSchedulable`; bentuk bacanya dirancang saat desain |

#### `HRD-DEC-089` — Siklus kontrak: pengingat, tiga keputusan, batas 5 tahun PKWT, penahan jadwal bila kontrak berakhir tanpa keputusan, koreksi lewat persetujuan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-93`, `HRD-Q-94`, dan `HRD-Q-95` (digabung) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | PP 35/2021 (PKWT tertulis, batas jangka waktu 5 tahun termasuk perpanjangan, uang kompensasi saat PKWT berakhir); `HRD-TF-044`, `HRD-TF-048`; `HRD-DEC-031`, `HRD-DEC-081`, `HRD-DEC-082`, `HRD-DEC-084`, `HRD-DEC-085` |

**Isi keputusan:**

1. `EXPIRY_REMINDER`: Atasan langsung dan HRD menerima pengingat sebelum PKWT berakhir. Jarak
   bawaannya 60 hari dan dapat disetel HRD.
2. `THREE_CONTRACT_DECISIONS`: Atasan langsung memilih satu dari tiga keputusan lalu menekan
   **Ajukan**: **Perpanjang** (dengan lama perpanjangan), **Angkat jadi Pegawai Tetap**, atau
   **Tidak Diperpanjang** (alasan wajib). HRD memilih **Setujui**, **Minta Revisi**, atau
   **Tolak** (`HRD-DEC-081`).
3. `PKWT_FIVE_YEAR_CAP`: Sistem menolak perpanjangan yang membuat total masa PKWT pegawai
   melebihi 5 tahun. Bila batas itu tercapai, pilihan yang tersisa hanya **Angkat jadi Pegawai
   Tetap** atau **Tidak Diperpanjang**.
4. `FOLLOW_UP_CONTRACT_DRAFTED`: Bila Perpanjang atau Pegawai Tetap disetujui, sistem menyusun
   draf kontrak lanjutan yang tersambung ke kontrak sebelumnya. Kontrak lanjutan sah setelah scan
   bertanda tangan diunggah, sama seperti kontrak pertama (`HRD-DEC-084`).
5. `NO_PAY_CHANGE_IN_RENEWAL`: Alur ini tidak mengubah gaji. Perubahan gaji tetap lewat jalur
   penetapan gaji atau SK di sub-modul 02 (`HRD-DEC-031`, `HRD-DEC-048`).
6. `NO_PROBATION_ON_CONVERSION`: Pengangkatan dari PKWT ke PKWTT **tidak** memperoleh masa
   percobaan. Ini memperjelas `HRD-DEC-085` butir 3.
7. `NON_RENEWAL_TO_20`: Bila Tidak Diperpanjang disetujui, tanggal pemberitahuan kepada pegawai
   dicatat, lalu kasus diserahkan ke sub-modul 20 dengan tanggal terakhir bekerja sama dengan
   tanggal berakhir kontrak (`HRD-DEC-082`). Uang kompensasi PKWT dihitung di payroll dari
   tanggal dan keputusan ini.
8. `ESCALATION_REMINDER`: Bila 14 hari sebelum kontrak berakhir belum ada keputusan yang
   disetujui, Kepala HRD menerima pengingat tambahan. Pengingat ini **bukan** langkah persetujuan.
9. `SCHEDULE_HOLD_AFTER_LAPSE`: Bila sampai tanggal berakhir belum ada kontrak lanjutan yang
   ditandatangani dan belum ada keputusan Tidak Diperpanjang yang disetujui, kontrak berstatus
   **Berakhir tanpa keputusan**, tampil menonjol pada daftar pantau HRD, dan jadwal dinas pegawai
   **sesudah** tanggal berakhir **tidak dapat dibuat** sampai kontrak lanjutan ditandatangani.
10. `NO_AUTOMATIC_OUTCOME`: Sistem tidak pernah memperpanjang kontrak otomatis dan tidak pernah
    mengeluarkan pegawai otomatis.
11. `CONTRACT_CORRECTION`: Kontrak yang sudah ditandatangani tetapi isinya salah diperbaiki lewat
    **Koreksi Kontrak**: petugas HRD mengunggah scan dokumen perbaikan yang sudah ditandatangani
    dan menulis alasannya, lalu petugas HRD lain menyetujui (`HRD-DEC-031`). Versi lama tetap
    tersimpan sebagai riwayat dan tidak dihapus.

**Perubahan status kontrak selama bekerja:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| Berjalan | Pengingat terkirim | Berjalan — menunggu keputusan | Sistem | Tanggal berakhir ≤ 60 hari lagi (bawaan) |
| Berjalan — menunggu keputusan | Setujui Perpanjang atau Pegawai Tetap | Berjalan; draf kontrak lanjutan dibuat | Petugas HRD | Total PKWT tidak melebihi 5 tahun bila diperpanjang |
| Draf kontrak lanjutan | Tandai Sudah Ditandatangani | Berjalan (kontrak baru); kontrak lama Selesai | Petugas HRD | Scan bertanda tangan diunggah |
| Berjalan — menunggu keputusan | Setujui Tidak Diperpanjang | Berakhir — diserahkan ke 20 | Petugas HRD | Alasan dan tanggal pemberitahuan tercatat |
| Berjalan — menunggu keputusan | Tanggal berakhir lewat | Berakhir tanpa keputusan | Sistem | Belum ada kontrak lanjutan bertanda tangan |
| Berakhir tanpa keputusan | Kontrak lanjutan ditandatangani | Berjalan (kontrak baru) | Petugas HRD | Keputusan disetujui dan scan diunggah |
| Berjalan | Setujui Koreksi Kontrak | Berjalan (versi koreksi) | Petugas HRD lain | Scan perbaikan dan alasan wajib |

**Contoh.** Kontrak PKWT Rina berakhir 31 Januari 2028. Pada 2 Desember 2027 Sari dan Dodi
menerima pengingat. Sari memilih **Angkat jadi Pegawai Tetap** dan menekan **Ajukan**; Dodi
menekan **Setujui**. Sistem menyusun draf kontrak PKWTT mulai 1 Februari 2028 tanpa masa
percobaan. Rina dan Direktur menandatanganinya pada 20 Januari 2028 dan Dodi mengunggah scan-nya.
Sebaliknya, untuk Budi yang kontraknya berakhir 31 Maret 2027, tidak ada yang mengajukan
keputusan. Pada 17 Maret Kepala HRD menerima pengingat tambahan. Pada 31 Maret kontrak Budi
menjadi **Berakhir tanpa keputusan**, dan penyusun jadwal farmasi tidak dapat menjadwalkan Budi
mulai 1 April sampai kontrak lanjutannya ditandatangani. Andaikan Budi sudah 4 tahun 6 bulan
menjalani PKWT, sistem menolak perpanjangan 12 bulan karena totalnya menjadi 5 tahun 6 bulan.

**Uji keputusan:** (a) perpanjangan yang membuat total PKWT melebihi 5 tahun ditolak;
(b) pengangkatan PKWT ke PKWTT tidak membuat masa percobaan; (c) jadwal sesudah tanggal berakhir
ditolak untuk kontrak berstatus **Berakhir tanpa keputusan**; (d) tidak ada kontrak yang
berubah status menjadi diperpanjang tanpa scan bertanda tangan; (e) koreksi kontrak oleh petugas
yang sama dengan pembuatnya ditolak.

#### `HRD-DEC-090` — Data awal kontrak pegawai lama lewat satu batch yang disetujui sekali; `HRD-Q-05` ditutup untuk tabel sub-modul 05 dengan pengaman tabel kosong

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-96` dan `HRD-Q-97` (digabung); `HRD-Q-05` **khusus** untuk tabel onboarding, masa percobaan, dan kontrak tidak diperpanjang |
| Owner | Pengguna (`HRD-DEC-015`) sebagai pemilik teknis dan pemilik database |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A, sekaligus menyatakan tabel sub-modul 05 kosong di semua lingkungan sebagaimana dijelaskan pada pertanyaan |
| Bukti pemicu | `HRD-TF-044` (0 kontrak untuk 55 profil), `HRD-TF-047` (seluruh tabel 05 di dev 0 baris); pola `HRD-DEC-054`, `HRD-DEC-059`, `HRD-DEC-074`; `HRD-DEC-089` |

**Isi keputusan — data awal kontrak:**

1. `INITIAL_CONTRACT_BATCH`: Kontrak yang sedang berjalan bagi pegawai yang sudah bekerja diisi
   lewat **batch data awal kontrak**: HRD mengunduh template yang sudah memuat daftar pegawai,
   mengisi jenis kontrak, nomor, tanggal mulai, dan tanggal berakhir, lalu mengunggahnya.
2. `FIRST_PKWT_DATE_REQUIRED`: Untuk PKWT, batch wajib memuat tanggal mulai PKWT pertama pegawai
   itu agar batas 5 tahun (`HRD-DEC-089` butir 3) dapat dihitung.
3. `BATCH_VALIDATED`: Sistem memeriksa setiap baris — misalnya PKWT tanpa tanggal berakhir, atau
   total PKWT yang sudah melewati 5 tahun — dan batch yang masih memuat baris salah tidak dapat
   diajukan.
4. `BATCH_ONE_APPROVAL`: Satu batch disetujui **sekali** oleh petugas HRD yang bukan pembuatnya
   (`HRD-DEC-031`), dan persetujuan itu berlaku untuk seluruh barisnya.
5. `SCAN_MAY_FOLLOW_FOR_LEGACY`: Khusus data awal, scan kontrak lama boleh menyusul. Pegawai yang
   kontraknya belum punya scan masuk daftar pantau "scan kontrak belum diunggah", tetapi tidak
   diblokir. Pengecualian ini **tidak** berlaku untuk kontrak baru (`HRD-DEC-084`) maupun kontrak
   lanjutan (`HRD-DEC-089`).
6. `NO_RETROACTIVE_ONBOARDING_OR_PROBATION`: Pegawai lama tidak dibuatkan kasus onboarding, dan
   masa percobaan tidak dibuat mundur.
7. `ONCE_PER_EMPLOYEE`: Seorang pegawai hanya boleh sekali masuk batch data awal kontrak.
   Sesudahnya, perubahan kontrak lewat alur biasa (`HRD-DEC-089`).
8. `UNRECORDED_CONTRACT_FLAGGED_NOT_BLOCKED`: Pegawai yang belum masuk batch ditandai "kontrak
   belum tercatat" pada daftar pantau HRD, tetapi tetap dapat dijadwalkan. Penahan jadwal
   `HRD-DEC-089` butir 9 hanya berlaku untuk kontrak yang tercatat.
9. `INITIAL_BATCH_AUDIT_MARK`: Setiap kontrak hasil batch ditandai "data awal" pada jejak audit,
   beserta nomor batch, pembuat, penyetuju, dan waktu persetujuan.

**Isi keputusan — penutupan `HRD-Q-05` untuk tabel sub-modul 05:**

10. `LIFECYCLE_TABLES_ASSUMED_EMPTY`: Tabel `MstOnboardingTemplate`, `MstOnboardingTemplateTask`,
    `TrxEmployeeOnboarding`, `TrxEmployeeOnboardingTask`, `WfpOnboardingChecklist`,
    `WfpOnboardingTask`, `TrxProbationReview`, `TrxContractNonRenewal`, dan `TrxCandidateHiring`
    dinyatakan kosong di semua lingkungan. Model datanya boleh diturunkan ulang dari keputusan
    pass ini (`HRD-DEC-004`). `WfpContractHistory` milik 02 sudah punya API dan **tidak**
    termasuk penutupan ini; perubahannya mengikuti aturan perubahan tabel berisi data.
11. `EMPTY_TABLE_GUARD`: Setiap migration yang mengubah struktur, menghapus, atau menata ulang
    tabel pada butir 10 wajib memeriksa jumlah baris lebih dulu. Bila ditemukan satu baris atau
    lebih, migration membatalkan transaksinya tanpa mengubah data apa pun dan menyebut nama tabel
    serta jumlah barisnya.
12. `GUARD_FAILURE_REOPENS_DECISION`: Bila pengaman itu berhenti di lingkungan mana pun, butir 10
    kembali `draft` dan skrip pemindahan data harus dirancang lebih dulu.

**Contoh.** Sari dari HRD mengunduh template berisi 55 pegawai. Untuk Budi ia mengisi: PKWT,
nomor 045/PKWT/2026, 1 April 2026 s.d. 31 Maret 2027, PKWT pertama mulai 1 April 2024. Sistem
menghitung total PKWT Budi sampai 31 Maret 2027 adalah 3 tahun, masih di bawah batas. Untuk Tono
ia mengisi PKWTT tanpa tanggal berakhir. Baris lain berbunyi "PKWT tanpa tanggal berakhir", jadi
batch belum bisa diajukan sampai Sari memperbaikinya. Setelah benar, Dodi menyetujui batch #1
sekali. Pada 30 Januari 2027 Kepala Instalasi Farmasi langsung menerima pengingat untuk kontrak
Budi, walaupun scan kontrak Budi masih menyusul.

**Uji keputusan:** (a) batch dengan PKWT tanpa tanggal berakhir tidak dapat diajukan; (b)
pembuat batch tidak dapat menyetujui batchnya sendiri; (c) pegawai yang sudah masuk batch #1
ditolak di batch #2; (d) pengingat kontrak muncul untuk kontrak hasil batch; (e) migration atas
tabel butir 10 berhenti bila tabel berisi satu baris uji.

---

### 34.8 Ringkasan penutupan pass, 4 November 2026

**Keputusan baru, seluruhnya `approved` oleh pengguna:**

| Keputusan | Inti |
| --- | --- |
| `HRD-DEC-081` | Prinsip sederhana: satu pengaju, HRD memutuskan Setujui/Minta Revisi/Tolak; tanpa persetujuan bertingkat; bawaan rumah sakit umum |
| `HRD-DEC-082` | Batas scope 05; keputusan kontrak dan masa percobaan diambil di 05, proses keluar di 20 |
| `HRD-DEC-083` | Kasus onboarding otomatis saat serah terima; Batal Bergabung oleh HRD sebelum hari pertama |
| `HRD-DEC-084` | Kontrak pertama dari tawaran yang disetujui; sah setelah scan bertanda tangan |
| `HRD-DEC-085` | Masa percobaan hanya PKWTT, 3 bulan, Lulus/Tidak Lulus, lulus otomatis bila tidak dinilai |
| `HRD-DEC-086` | Checklist berlapis Umum + Klinis + Unit; butir biasa, wajib bukti, otomatis |
| `HRD-DEC-087` | Pendampingan klinis sesudah siap kerja dengan penanda Didampingi; Siap Mandiri oleh Kepala Unit; kredensial hanya peringatan |
| `HRD-DEC-088` | Siap kerja dinyatakan HRD; akun bertahap; gaji sejak tanggal mulai kontrak |
| `HRD-DEC-089` | Siklus kontrak: pengingat, tiga keputusan, batas 5 tahun, penahan jadwal, koreksi lewat persetujuan |
| `HRD-DEC-090` | Batch data awal kontrak; `HRD-Q-05` ditutup untuk tabel 05 dengan pengaman tabel kosong |

**Bentuk blueprint:** tetap `SINGLE` (`HRD-DEC-003`). Tidak ada rumpun sub-modul baru.

**Pertanyaan yang ditutup:** `HRD-Q-82` s.d. `HRD-Q-97` seluruhnya; bagian masa percobaan dari
`HRD-Q-06`; `HRD-Q-05` untuk tabel 05.

**Masih terbuka dan pemiliknya — tidak memblokir desain administratif 05:**

| Butir | Pemilik | Yang tertahan |
| --- | --- | --- |
| `HRD-DEC-005` (`draft`) — aturan blokir kredensial | Komite Medik/Keperawatan | Hanya perilaku sesudah sub-modul 14 berjalan; sampai saat itu berlaku peringatan (`HRD-DEC-087`) |
| `HRD-DEC-010` (`draft`) — privasi rekam kesehatan | K3RS | Tampilan catatan pembatasan kerja pada siap kerja; rilis produksi butir itu |
| `HRD-DEP-003` — pembuatan akun dan pembukaan akses bertahap | Administrator | Bentuk integrasi permintaan akun (`HRD-DEC-088`) |
| Isi master jenis kontrak (PKWT, PKWTT) dan status kepegawaian (`Pending Onboarding`, Aktif) | 01 Master Data HR | Data, bukan desain (`HRD-TF-042`, `HRD-TF-046`) |
| Bentuk baca status siap kerja dan penahan jadwal kontrak | 06 Penjadwalan | Desain titik sambung |
| Bentuk baca status pelatihan wajib | 16 Learning & Competency | Desain titik sambung |
| Perhitungan uang kompensasi PKWT dan gaji sejak tanggal mulai kontrak | 10 Payroll | Desain titik sambung |

**Blocker desain:** tidak ada untuk bagian administratif 05.

**Diserahkan ke `design-business-module`, bukan diputuskan di pass ini:**

1. Memilih salah satu dari dua struktur onboarding kembar (`HRD-TF-040`) dan nama entity barunya
   menurut `HRD-DEC-019`.
2. Menyelaraskan kosakata status `HrdCandidateHiringHandoff` antara source dan kamus data
   (`HRD-TF-045`), serta rujukan model onboarding ke `TrxCandidateHiring` yang sudah digantikan.
3. Perbaikan conflict `HRD-TF-043` pada layar riwayat kontrak dan label "Probation" milik
   sub-modul 02, sesuai `HRD-DEC-085` butir 2.
4. Cara mencatat hadir hari pertama, batas hari penandaan tidak hadir, perilaku tanpa template
   umum, nilai bawaan pengingat, dan nama kode status.
5. Apakah bagian 05 dipisah dari `S-C4` menjadi slice sendiri.

**Acceptance criteria yang sudah dapat diuji:**

| ID | Kriteria | Cara menguji | Dasar |
| --- | --- | --- | --- |
| `AC-ONB-01` | Serah terima menghasilkan tepat satu kasus onboarding | Jalankan serah terima dua kali untuk kandidat yang sama; hanya satu kasus terbentuk | `HRD-DEC-083` |
| `AC-ONB-02` | Batal Bergabung hanya sebelum hadir hari pertama | Tandai hadir hari pertama, lalu coba Batal Bergabung; tombol tidak tersedia | `HRD-DEC-083` |
| `AC-ONB-03` | Batal Bergabung mengembalikan kursi ke rekrutmen | Tekan Batal Bergabung; kursi requisition kembali terbuka dan profil nonaktif tanpa terhapus | `HRD-DEC-083`, `HRD-DEC-080` |
| `AC-ONB-04` | Kontrak tanpa scan tidak sah | Tekan Tandai Sudah Ditandatangani tanpa lampiran; sistem menolak | `HRD-DEC-084` |
| `AC-ONB-05` | Gaji pada draf kontrak tidak dapat diubah langsung | Buka draf kontrak; isian gaji terkunci | `HRD-DEC-084` |
| `AC-ONB-06` | PKWT menolak masa percobaan | Isi tanggal masa percobaan pada kontrak PKWT, termasuk lewat layar riwayat kontrak 02; sistem menolak | `HRD-DEC-085` |
| `AC-ONB-07` | Masa percobaan tanpa keputusan lulus otomatis | Biarkan masa percobaan PKWTT lewat tanggal akhir tanpa hasil disetujui; status menjadi Lulus otomatis | `HRD-DEC-085` |
| `AC-ONB-08` | Tidak Lulus wajib lampiran | Ajukan Tidak Lulus tanpa lampiran; sistem menolak | `HRD-DEC-085` |
| `AC-ONB-09` | Checklist berlapis sesuai jenis tenaga dan unit | Serahkan perawat ICU dan petugas keuangan; perawat mendapat tiga lapis, petugas keuangan satu lapis | `HRD-DEC-086` |
| `AC-ONB-10` | Butir otomatis tidak dapat dicentang tangan | Coba centang butir "kontrak sudah ditandatangani"; sistem menolak | `HRD-DEC-086` |
| `AC-ONB-11` | Siap kerja tertahan oleh butir wajib | Biarkan satu butir wajib belum selesai; tombol Nyatakan Siap Kerja tidak aktif | `HRD-DEC-088` |
| `AC-ONB-12` | Pegawai `Pending Onboarding` tidak dapat dijadwalkan | Jadwalkan pegawai yang belum siap kerja; sistem menolak | `HRD-DEC-088` |
| `AC-ONB-13` | Siap Mandiri wajib lampiran dan tidak masuk persetujuan HRD | Tekan Siap Mandiri tanpa lampiran (ditolak), lalu dengan lampiran (berhasil tanpa antrean HRD) | `HRD-DEC-087` |
| `AC-ONB-14` | Batas 5 tahun PKWT | Ajukan perpanjangan yang membuat total PKWT 5 tahun 6 bulan; sistem menolak | `HRD-DEC-089` |
| `AC-ONB-15` | Penahan jadwal setelah kontrak berakhir tanpa keputusan | Biarkan PKWT lewat tanggal berakhir tanpa keputusan; jadwal sesudah tanggal itu ditolak | `HRD-DEC-089` |
| `AC-ONB-16` | Konversi PKWT ke PKWTT tanpa masa percobaan | Setujui Angkat jadi Pegawai Tetap dan unggah scan; tidak ada masa percobaan terbentuk | `HRD-DEC-089` |
| `AC-ONB-17` | Batch data awal kontrak sekali per pegawai | Masukkan pegawai yang sudah ada di batch #1 ke batch #2; sistem menolak | `HRD-DEC-090` |
| `AC-ONB-18` | Pengaman tabel kosong | Isi satu baris uji pada `TrxProbationReview`; jalankan migration; migration berhenti tanpa mengubah data | `HRD-DEC-090` |

**Di luar scope dan sengaja ditinggalkan:** seluruh daftar "Di luar scope" pada bagian 34.3. Tidak
ada kebutuhan baru di luar scope yang muncul selama wawancara.

**Batas yang tetap berlaku:** pass ini tidak mengubah source aplikasi, migration, database, seed,
maupun frontend. Database hanya dibaca.

### 34.9 Temuan susulan saat desain sub-modul 05 — 4 November 2026

Dicatat oleh `design-business-module` sebelum arsitektur ditulis. Impact scan BE `e8d47c77` →
`8b17b75a` dan FE `cfa82fbb3` → `44990b3d3`: area 05 (`LifecycleManagement`, `WorkforceCore`,
`MasterData/Workforce`) tidak berubah; yang berubah hanya model `Hrd*` baru di
`RecruitmentManagement` (`NO_IMPACT` bagi fakta bagian 34.2).

| ID | Type | Temuan | Bukti | Akibat |
| --- | --- | --- | --- | --- |
| `HRD-TF-049` | Conflict | **Tawaran kerja `S-D2` tidak memuat jenis kontrak maupun lama kontrak.** `HrdJobOffer` hanya memuat gaji pokok, grade, jabatan (teks), tanggal mulai, dan status; `HrdJobRequisition` juga tidak. Padahal model kandidat lama `TrxJobOffer` dan `TrxCandidateHiring` dulu memuat `ContractTypeId` dan `EmploymentTypeId`. `HRD-DEC-084` butir 1–2 menganggap jenis kontrak dan tanggal berakhir sudah disetujui lewat tawaran | `RecruitmentManagement/Models/HrdJobOffer.cs`, `HrdJobRequisition.cs`, `TrxJobOffer.cs` baris 30–31, `TrxCandidateHiring.cs` baris 42–44 @ `8b17b75a` | Bahan `HRD-Q-98`. Memblokir desain draf kontrak pertama |
| `HRD-TF-050` | Fact | Kesimpulan MCU di source hanya tiga nilai: `Fit`, `FitWithRestrictions`, `Unfit` (ditambah `Pending`), sedangkan `HRD-DEC-078` menyebut empat (`TEMPORARILY_UNFIT` dan `PERMANENTLY_UNFIT` terpisah) | `RecruitmentManagement/Enums/McuClearanceResult.cs` @ `8b17b75a` | Urusan `S-D2`, bukan 05. Butir kelaikan pada checklist 05 lolos bila `Fit` atau `FitWithRestrictions` — sama pada kedua kosakata |
| `HRD-TF-051` | Conflict | Kode rantai persetujuan `T13` dipakai untuk dua hal berbeda: pembatalan kursi pada `S-D1` (`HRD-DEC-071`) dan tawaran standar pada `S-D2` (`HRD-DEC-079`, bersama `T14`) | `contracts/state-transition-matrix.md` baris 1100–1105 dan 1175–1176 | Konflik dokumentasi milik `S-D1`/`S-D2`. Sub-modul 05 memakai kode baru `T15` s.d. `T18` agar tidak menambah tabrakan |
| `HRD-TF-052` | Fact | Repository **tidak punya layanan notifikasi** (surel, push, maupun pesan dalam aplikasi) | Pencarian `class *Notification*Service` pada `Areas/**` dan `Services/**` @ `8b17b75a` → 0 berkas | "Pengingat" pada `HRD-DEC-085`, `HRD-DEC-089` dirancang sebagai **daftar Perlu Tindakan** di layar, bukan pesan terkirim |
| `HRD-TF-053` | Fact | Pembuatan akun login pegawai sudah ada di HR: `EmployeeController` membuat `ApplicationUser` lewat `UserManager.CreateAsync`, tertaut ke profil workforce dan pegawai, dengan kata sandi awal dan wajib ganti kata sandi | `MasterData/Workforce/Controllers/EmployeeController.cs` baris 3555–3660 @ `8b17b75a` | `HRD-DEC-088` memakai jalur ini (diekstrak menjadi service), bukan membuat jalur baru |
| `HRD-TF-054` | Fact | Exit clearance sub-modul 20 dibuka dari catatan pemisahan `TrxEmployeeSeparation`, yang hari ini hanya dibuat `ResignationLifecycleHandoffService` untuk pengunduran diri (`SeparationType = "Resignation"`) | `LifecycleManagement/Services/ResignationLifecycleHandoffService.cs` baris 28–69; `ExitClearanceService.cs` baris 235–270 @ `8b17b75a` | Serah terima "tidak diperpanjang" dan "tidak lulus" (`HRD-DEC-082`) memperluas service itu |
| `HRD-TF-055` | Fact | Status kepegawaian, jenis kepegawaian, tanggal masuk, tanggal akhir masa percobaan, dan tanggal akhir kontrak disimpan pada `MstEmployee` (`EmploymentStatusId`, `EmploymentTypeId`, `JoinDate`, `ProbationEndDate`, `ContractEndDate`), bukan pada `MstWorkforceProfile` | `MasterData/Workforce/Models/MstEmployee.cs` baris 93–119 @ `8b17b75a` | Sub-modul 05 menulis kolom itu sebagai salinan dari kontrak dan masa percobaan; form master tidak lagi mengubahnya untuk pegawai yang kontraknya dikelola 05 |

| ID | Pertanyaan | Owner | Memblokir | Status |
| --- | --- | --- | --- | --- |
| `HRD-Q-98` | Dari mana jenis kontrak (PKWT/PKWTT) dan lama kontrak pada draf kontrak pertama berasal, mengingat tawaran `S-D2` tidak memuatnya (`HRD-TF-049`) | Pengguna | `DESIGN` bagian draf kontrak pertama | `resolved` — `HRD-DEC-095` |

#### `HRD-DEC-095` — Surat Penawaran memuat jenis kontrak dan lama kontrak, disetujui bersama gaji

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-98`; menyelesaikan conflict `HRD-TF-049` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | `HRD-TF-049`; `HRD-DEC-079`, `HRD-DEC-084` |
| Dampak lintas slice | **Mengubah `S-D2` yang sudah disetujui**: dua isian baru pada tawaran kerja beserta layar penyusunan, persetujuan, dan surat tawarannya. `plan-module-delivery` wajib menambahkan perubahan ini ke roadmap `S-D2` |

**Isi keputusan:**

1. `OFFER_CARRIES_CONTRACT_TERMS`: Setiap tawaran kerja wajib memuat **jenis kontrak** (pilihan
   dari master jenis kontrak, misalnya PKWT atau PKWTT) dan, untuk jenis kontrak yang
   mensyaratkan tanggal berakhir, **lama kontrak dalam bulan**.
2. `TERMS_APPROVED_WITH_SALARY`: Jenis dan lama kontrak tampil pada layar persetujuan dan surat
   tawaran, dan ikut disetujui pada rantai persetujuan tawaran yang sama dengan gaji
   (`HRD-DEC-079`). Tidak ada langkah persetujuan baru.
3. `CONTRACT_DRAFT_UNCHANGED`: `HRD-DEC-084` tetap berlaku utuh. Draf kontrak pertama mengambil
   jenis kontrak, tanggal mulai, dan tanggal berakhir (tanggal mulai + lama kontrak − 1 hari)
   dari tawaran, tanpa persetujuan ulang.
4. `REVISION_THROUGH_OFFER`: Perubahan jenis atau lama kontrak sebelum kontrak ditandatangani
   dilakukan dengan merevisi tawaran, sama seperti perubahan gaji (`HRD-DEC-084` butir 6).

**Contoh.** Recruiter menyusun tawaran Rina: Perawat Pelaksana ICU, PKWT, 12 bulan, gaji pokok
Rp 5.500.000, mulai 1 Februari 2027. Kepala Unit dan HR Manager menyetujui tawaran itu. Rina
menerima tawaran dan tahu sejak awal bahwa ia pegawai kontrak 12 bulan. Saat kasus onboarding
Rina terbentuk, draf kontraknya otomatis berbunyi PKWT 1 Februari 2027 s.d. 31 Januari 2028.

**Uji keputusan:** (a) tawaran tanpa jenis kontrak tidak dapat diajukan; (b) tawaran PKWT tanpa
lama kontrak tidak dapat diajukan; (c) draf kontrak pertama memuat jenis dan tanggal berakhir yang
sama persis dengan tawaran.

#### `HRD-DEC-096` — Approval desain `S-C4-ONB` beserta lima pilihan desain turunan

| Field | Isi |
| --- | --- |
| Type | Decision — approval desain |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A "Setujui desain apa adanya, termasuk kelima pilihan desain"; jawaban: "setujui semua ya dan kerjakan" |
| Mencakup | `02-backend-architecture.md` bagian 18, `03-frontend-architecture.md` bagian 14, `04-prd-to-mvp.md` bagian 23, `data/data-dictionary.md` bagian 10, kelima kontrak bagian `S-C4-ONB` (kontrak `v9`), `testing/acceptance-test-matrix.md` bagian 17, lima flowchart `S-C4-ONB` dan perubahan `00-alur-utama.md` |
| Tidak mencakup | `HRD-DEC-005` (Komite Medik) dan `HRD-DEC-010` (K3RS) yang tetap `draft`; pemetaan peran `HRD-DEC-032` |

**Lima pilihan desain yang ikut disetujui:**

1. `DIRECT_SUPERVISOR_SYSTEM_ITEM`: atasan langsung pegawai baru dipilih Kepala Unit sebagai butir
   sistem wajib checklist, lalu relasi atasannya disahkan petugas HRD yang menyatakan siap kerja
   (`02-backend-architecture.md` 18.9.6).
2. `INITIAL_PLACEMENT_FROM_OFFER`: penempatan organisasi, jabatan, dan gaji awal dibuat dari tawaran
   yang sudah disetujui saat kontrak pertama ditandatangani, tanpa SK terpisah.
3. `REMINDER_AS_WORKLIST`: pengingat diwujudkan sebagai daftar Perlu Tindakan, karena repository tidak
   punya layanan notifikasi (`HRD-TF-052`).
4. `CERTIFICATION_FROM_WFP_CERTIFICATION`: butir otomatis sertifikat pelatihan wajib membaca
   `WfpCertification`.
5. `CONTRACT_HISTORY_READ_ONLY_IN_02`: endpoint tulis riwayat kontrak sub-modul 02 menjawab `409` dan
   tabnya menjadi baca saja; seluruh perubahan kontrak lewat sub-modul 05.


---

## 35. Keputusan Layanan Mandiri Perubahan Data Profil Karyawan (ESS Profile Change — S-A5 / S-A1)

Wawancara keputusan kebutuhan: implementasi Employee Self-Service Profile Change pada rute `/self-services/human-resource/employee/profile-changes`, reuse tampilan Profil Workforce, bundling perubahan multi-field dalam satu transaksi, perlindungan master data, dan penegakan Anti-Self-Approval.

### 35.1 Ringkasan Keputusan

| ID Keputusan | Topik | Ringkasan Kebijakan | Status | Dampak Arsitektur |
| :--- | :--- | :--- | :---: | :--- |
| `HRD-DEC-091` | Alur Mandiri Multi-Field | Karyawan dapat mengedit satu atau banyak field profil pribadi yang diizinkan dalam satu formulir profil tanpa memilih kategori di awal. Sistem menghitung diff secara real-time. | `APPROVED` | FE Diff Engine, BE `Details[i]` bundling |
| `HRD-DEC-092` | Perlindungan Master Data | Data master kepegawaian resmi (`MstEmployee`, `MstWorkforceProfile`) TIDAK BOLEH berubah sebelum permohonan disetujui melalui Workflow Engine resmi dan diterapkan via `ApplyAsync`. | `APPROVED` | State machine `Draft` -> `Submitted` -> `UnderVerification` -> `Approved` -> `Applied` |
| `HRD-DEC-093` | Anti-Self-Approval | Pemohon dilarang keras memverifikasi atau menyetujui permohonannya sendiri meskipun memiliki wewenang atau peran HRD/Approver (Prinsip Four-Eyes). Proteksi ditegakkan di Backend dan Frontend. | `APPROVED` | `EmployeeProfileChangeService.cs:StartVerificationAsync`, UI disable verification action |
| `HRD-DEC-094` | Kategori "Multiple" & Rute | Penambahan kategori `Multiple` (Multi-kategori) pada kontrak backend dan frontend untuk menghindari benturan invariant `hasOpenRequest`. Rute kanonikal: `/self-services/human-resource/employee/profile-changes`. | `APPROVED` | `RequestCategories`, DTO, `menu-items.jsx`, `user-profile-sidebar.jsx` |

#### `HRD-DEC-091` — Alur Pengajuan Mandiri Multi-Field Karyawan Tanpa Pemilihan Kategori Awal
1. Karyawan yang login dapat membuka menu **Layanan Mandiri → Kelola Data Saya** (`/self-services/human-resource/employee/profile-changes`).
2. Tampilan mengambil snapshot data awal milik pengguna yang terautentikasi melalui `GET /api/v1/self-services/human-resource/profile-changes/current-profile`. URL tidak menerima parameter ID pegawai bebas.
3. Karyawan dapat langsung mengubah field pribadi (nama, tempat/tgl lahir, agama, status nikah, nomor telepon, WhatsApp, email, alamat, kontak darurat).
4. Field struktural dan penempatan kerja (departemen, unit, jabatan, status kepegawaian) dikunci secara permanen sebagai read-only dengan tanda "Wewenang SK Resmi HRD".
5. Frontend menghitung perbedaan nilai antara snapshot awal dan data saat ini secara real-time:
   - Jika 0 field berubah: tombol simpan dinonaktifkan.
   - Jika >= 1 field berubah: daftar komparasi lama vs baru ditampilkan.

#### `HRD-DEC-092` — Perlindungan Mutlak Master Data dan Penerapan Otomatis Pasca-Persetujuan Workflow
1. Tombol **Simpan dan Ajukan Perubahan Data** hanya membuat transaksi permohonan (`TrxEmployeeProfileChangeRequest` dan `TrxEmployeeProfileChangeDetail`) berstatus `Draft` -> `Submitted`.
2. Tidak ada operasi mutasi SQL `UPDATE` pada tabel `MstEmployee` atau `MstWorkforceProfile` pada tahap pengajuan.
3. Penerapan nilai baru ke tabel master kepegawaian hanya dieksekusi secara otomatis oleh background worker / integration service (`EmployeeProfileChangeWorkflowIntegrationService.cs:ApplyAsync`) setelah workflow menghasilkan keputusan `Approved`.
4. Jika master data berubah selama permohonan berjalan, sistem melakukan validasi kecocokan nilai lama (`oldValue`) sebelum menerapkan perubahan untuk mencegah penimpaan data yang tidak disadari.

#### `HRD-DEC-093` — Penegakan Prinsip Anti-Self-Approval (Four-Eyes Principle)
1. Sesuai standar tata kelola kepatuhan rumah sakit dan prinsip Four-Eyes (`HRD-DEC-031`): Karyawan yang mengajukan permohonan perubahan data dilarang bertindak sebagai verifikator atau penyetujui atas permohonannya sendiri.
2. Backend menolak eksekusi `StartVerificationAsync` apabila `verifierUserId == request.SubmittedByUserId` atau `verifierWorkforceProfileId == request.WorkforceProfileId` dengan melempar exception `400 Bad Request` ("Anda tidak diizinkan memverifikasi pengajuan perubahan data milik Anda sendiri.").
3. Frontend memeriksa identitas pengguna login terhadap data pemohon; jika sama, tombol verifikasi dinonaktifkan dan banner peringatan kepatuhan ditampilkan.

#### `HRD-DEC-094` — Dukungan Kategori Transaksi "Multiple" dan Rute Mandiri
1. Backend menambahkan kategori `"Multiple"` (`Multi-kategori`) pada daftar `RequestCategories` dan pemetaan label `BuildCategoryLabel`.
2. Perubahan data yang mencakup lebih dari satu kelompok field (misal: Kontak + Alamat + Identitas) secara otomatis dikirim sebagai kategori `Multiple` dalam satu transaksi ID permohonan.
3. Ini mencegah kegagalan validasi `hasOpenRequest` yang melarang pembuatan permohonan baru saat masih ada permohonan aktif untuk profil yang sama.
4. Rute frontend ditempatkan pada path standar Layanan Mandiri: `/self-services/human-resource/employee/profile-changes`, didaftarkan pada `menu-items.jsx`, dan ditautkan pada menu cepat profil pengguna `user-profile-sidebar.jsx`.

## 36. Pass Wawancara 6: Sub-modul 06 Scheduling, Roster & On-Call (`S-B4`), 4 November 2026

| Field | Isi |
| --- | --- |
| Mode | **Amendment pass**. Keputusan `approved` sebelumnya tidak ditimpa; pass ini hanya menambah |
| Pemicu | Pengguna meminta bab **06. Scheduling, Roster & On-Call** pada Buku Panduan dijadikan bahan wawancara keputusan, setelah sub-modul 05 selesai direncanakan (roadmap revision 7) |
| Acuan bisnis | `docs/Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` bab 06, baris 532–615 |
| Prinsip wawancara | Skill `grill-me` 1.22.0: sederhana, profesional, sesuai rumah sakit umum swasta sekelas RS MMC, dan tidak merepotkan pengguna. Prinsip `HRD-DEC-081` (satu pengaju, satu pemutus; checklist lebih dulu daripada layar baru) dipakai juga di sini |
| Backend | `NewQuilvianSystemBackend`, branch `MHamzah`, HEAD `38e892b0`. Working tree punya perubahan belum di-commit pada `RecruitmentManagement/Services/**` — tidak menyentuh `SchedulingManagement` |
| Frontend | `QuilvianSystemFrontendDev`, branch `HamzahV2`, HEAD `44990b3d3`. Perubahan belum di-commit hanya pada layanan mandiri perubahan data profil — tidak menyentuh penjadwalan |
| Database | `QuilvianNewDevHamzah`, dibaca **read-only** lewat `psycopg2`, 4 November 2026 |
| Capability map | `01-existing-capability-map.md` mencatat `HRD-CAP-09` pada SHA `ecdc135` (3 controller, 22 endpoint), dan `flows/05-work-scheduling.md` ditulis pada `16b8b71` ("8 dari 11 model tanpa controller"). Keduanya **sudah basi**: `BE-HRD-009` (27 Oktober 2026) menambah controller roster, siaga, dan penggantian shift. Fakta pada bagian 36.2 diperiksa langsung pada HEAD di atas |
| Owner keputusan | Pengguna sebagai pemilik teknis dan produk (`HRD-DEC-015`) |

**Batas pass ini:** dokumentasi dan wawancara saja. Tidak ada source aplikasi, migration,
database, seed, maupun frontend yang diubah.

### 36.1 Kenapa pass ini dibuka

Slice `S-B4` berstatus `READY FOR DESIGN`. Task `BE-HRD-009` sudah membangun mesin roster yang
tipis, tetapi aturan bisnisnya belum pernah diputuskan: siapa menyusun roster, apa yang diperiksa
sebelum terbit, bagaimana jadwal diubah setelah terbit, dan bagaimana siaga dicatat.

Sub-modul 05 juga meninggalkan tiga janji yang harus ditepati 06:

1. pegawai `Pending Onboarding` tidak boleh dijadwalkan (`HRD-DEC-088`, `AC-ONB-12`);
2. jadwal sesudah kontrak berakhir tanpa keputusan ditahan (`HRD-DEC-089`, `AC-ONB-15`);
3. aturan penjadwalan berpasangan untuk pegawai bertanda **Didampingi** ditetapkan 06
   (`HRD-DEC-087` butir 4).

**Contoh kekosongan yang harus ditutup.** Sari, Kepala Ruangan ICU, akan menyusun jadwal dinas
Februari 2027 untuk 18 perawat. Hari ini sistem tidak dapat menjawab:

1. apakah jadwal Sari perlu disetujui seseorang sebelum diumumkan;
2. apakah sistem menolak bila Sari menjadwalkan Rina yang sedang cuti 10–12 Februari;
3. berapa perawat minimal pada shift malam ICU, dan apa yang terjadi bila kurang;
4. bila Budi sakit mendadak pada 14 Februari malam, siapa yang mencatat penggantinya;
5. bagaimana dr. Dodi, dokter siaga yang dipanggil pukul 02.00, tercatat dan dibayar.

### 36.2 Fakta hasil audit

| ID | Type | Temuan | Bukti | Klasifikasi |
| --- | --- | --- | --- | --- |
| `HRD-TF-050` | Fact | Domain `SchedulingManagement` kini punya **6 controller korporat**: `RosterPeriodController` (8 endpoint: ringkasan, daftar, detail, buat periode, tambah penugasan, validasi, terbitkan, tutup), `OnCallAssignmentController` (3: daftar, buat, aktifkan), `ShiftReplacementController` (3: daftar, buat, setujui), `ScheduleChangeController`, `ShiftSwapController`, dan `WfpWorkScheduleAssignmentController`. Layanan mandiri ubah jadwal dan tukar shift ada di `Areas/SelfServices/HumanResource/Controllers/`. **Tidak ada** endpoint untuk `TrxEmergencyStaffingRequest`, `TrxRosterApproval`, dan `TrxRosterPublication`. Frontend punya satu halaman `src/app/hr/scheduling/roster/page.jsx` dengan `roster-scheduling-service.js` | BE `SchedulingManagement/Controllers/**` @ `38e892b0`; FE `src/app/hr/scheduling/**`, `src/lib/services/hr/roster-scheduling-service.js` @ `44990b3d3`; `roadmap/backend-roadmap.md` `BE-HRD-009` | `REUSE + HARDEN`. Mengoreksi `HRD-CAP-09` dan `flows/05-work-scheduling.md` bagian 1 dan 11 |
| `HRD-TF-051` | Fact | Pemeriksaan roster hanya dua: **jadwal tumpang tindih** dan **jeda istirahat kurang dari 11 jam**. Keduanya memblokir. Angka 11 jam tertanam di kode dan komentarnya menyebut "regulasi Kemenkes / ketenagakerjaan" tanpa rujukan. Tidak ada pemeriksaan cuti, siap kerja, penahan kontrak, kompetensi, kredensial, kebutuhan minimal per shift, libur mingguan, maupun malam berturut-turut — pencarian `Leave`, `Readiness`, `Competen`, `Credential` pada `SchedulingManagement/Services/**` tidak menemukan apa pun. **Contoh dampak dengan master shift dev:** dinas Siang 14.00–21.00 lalu Pagi 07.00 keesokan harinya berjeda 10 jam, sehingga ditolak | `RosterPeriodService.cs` baris 416–533, angka 11 jam pada baris 440 @ `38e892b0` | Bahan `HRD-Q-101`. Isi peraturan tentang jeda antarshift **perlu dicek** (UU 13/2003 jo. UU 6/2023, PP 35/2021) |
| `HRD-TF-052` | Conflict | Penjaga status roster lemah. (a) **Terbitkan** hanya menolak bila `BlockingConflictCount > 0` dan validasi belum lolos, sehingga periode yang belum pernah divalidasi (hitungan masih 0) dapat langsung terbit. (b) **Tambah penugasan** masih diterima pada periode `Published` dan diam-diam mengembalikan statusnya ke `Draft`, tanpa catatan perubahan. Buku panduan meminta sebaliknya: jadwal terbit tidak boleh diubah tanpa jejak. (c) Hasil validasi ditulis `Validated`, padahal kosakata model `RosterStatus` memakai `Validation`. (d) **Tutup** tidak memeriksa status; periode `Draft` pun dapat ditutup. (e) Kode periode dibangkitkan dari jumlah baris, sehingga dua petugas yang membuat periode bersamaan dapat memperoleh kode yang sama | `RosterPeriodService.cs` baris 218, 286–378, 514, 559, 607–627 @ `38e892b0` | Bahan `HRD-Q-100` dan `HRD-Q-103` |
| `HRD-TF-053` | Conflict | **Siaga yang diaktifkan hilang dari daftar lab.** `OnCallAssignmentService.ActivateAsync` menulis status `Activated`, sedangkan `LabConfirmingDoctorResolver` (Health Services, `LAB-DEC-111`) hanya membaca `Scheduled`, `Confirmed`, dan `Active`. Akibatnya dokter siaga yang sudah dipanggil tidak lagi muncul sebagai Dokter Konfirmator hasil kritis. Selain itu pembuatan siaga tidak memeriksa jam selesai sesudah jam mulai, tumpang tindih, maupun cuti; `ExpectedResponseMinutes` tidak pernah diisi; dan `MstOnCallType` berisi 0 baris di dev | `OnCallAssignmentService.cs` baris 181; `HealthServices/LaboratoryManagement/Services/LabConfirmingDoctorResolver.cs` baris 128–140 @ `38e892b0` | Bahan `HRD-Q-105`. Kosakata status siaga adalah kontrak lintas modul |
| `HRD-TF-054` | Fact | Penggantian shift dibuat berstatus `Draft`, lalu **Setujui** langsung menjadikannya `Applied` dan memindahkan baris `TrxShiftAssignment` kepada pengganti (`IsManualOverride = true`). Tidak ada pemeriksaan bahwa pengganti bebas jadwal, tidak cuti, dan cukup istirahat; tidak ada pemeriksaan bahwa "pegawai asal" memang pemilik shift itu; dan pembuat boleh menyetujui penggantiannya sendiri | `ShiftReplacementService.cs` baris 178–196 @ `38e892b0` | Bahan `HRD-Q-103` |
| `HRD-TF-055` | Fact | **Roster sudah menjadi sumber data modul lain.** (a) Kehadiran: `AttendanceScheduleResolverService` membaca `TrxShiftAssignment` berstatus `Published`, `Confirmed`, atau `Completed` sebagai jadwal utama, di atas jadwal kerja tetap. (b) `AuthController` membaca baris yang sama untuk konteks jadwal saat absen. (c) Lab membaca `TrxOnCallAssignment` untuk Dokter Konfirmator (`LAB-DEC-111`). (d) Nurse View membaca roster untuk kepala "perawat jaga" (`NV-DEC-021`). (e) Rawat inap **sengaja tidak** memakai roster karena sistem belum punya konsep shift perawat (`RWI-DEC-100`). Artinya nama status roster dan siaga tidak boleh diubah sepihak oleh 06 | `AttendanceScheduleResolverService.cs` baris 196–309, 678–679; `Controllers/AuthController.cs` baris 1278–1300; `InpatientClinicalContextService.cs` baris 1236–1240; `nurse-view/00-interview-decisions.md` `NV-DEC-021` @ `38e892b0` | Titik sentuh. Desain wajib menjaga kosakata yang dibaca konsumen |
| `HRD-TF-056` | Fact | Isi database dev: `TrxRosterPeriod`, `TrxRosterAssignment`, `TrxShiftAssignment`, `TrxOnCallAssignment`, `TrxShiftReplacement`, `TrxEmergencyStaffingRequest`, `TrxRosterApproval`, `TrxRosterPublication` **seluruhnya 0 baris**. `WfpScheduleChangeRequest` dan `WfpShiftSwapRequest` 0. `MstShift` 4 baris: Pagi 07.00–14.00, Siang 14.00–21.00, Malam 21.00–07.00, dan Libur/Lepas Jaga. `MstWorkSchedule` 2, `MstShiftPattern` 0, `MstOnCallType` 0, `WfpWorkScheduleAssignment` 1, `MstWorkforceProfile` 55. Bukti ini hanya berlaku untuk database dev | Query hitung baris read-only, 4 November 2026 | Tidak ada data roster lama yang harus dipindahkan di dev |
| `HRD-TF-057` | Fact | Tukar shift dan ubah jadwal sudah bekerja di atas `TrxShiftAssignment`: penerapan tukar shift memindahkan kedua baris sekaligus dan menandainya `AssignmentSource = "ShiftSwap"`. Rantai persetujuannya sudah disetujui sebagai T4 dan T5 (`HRD-DEC-034`, bagian 27.2) | `ShiftSwapService.cs` baris 194–752 @ `38e892b0`; bagian 23.1 | Tidak ditanyakan ulang |

### 36.3 Batas scope — disetujui lewat `HRD-DEC-097`

**Kalimat batas scope:** sub-modul ini mengatur bagaimana tenaga yang sudah siap kerja ditempatkan
pada shift dan siaga per unit per periode — disusun, diperiksa, diterbitkan, diubah dengan jejak,
sampai periodenya dikunci — sehingga kehadiran, lembur, tunjangan, dan modul klinis membaca satu
jadwal yang sah.

**Di dalam scope:**

1. Periode roster per unit, termasuk siapa yang wajib memakai roster dan siapa yang cukup memakai
   jadwal kerja tetap.
2. Penyusunan roster: shift harian per pegawai, dengan bantuan **salin dari periode lalu** dan
   **terapkan pola shift** agar kepala unit tidak mengisi ratusan kotak satu per satu.
3. Pemeriksaan sebelum terbit, per pegawai (bentrok, cuti, siap kerja, penahan kontrak, jeda
   istirahat, libur mingguan) dan per shift (jumlah minimal, kompetensi, pegawai Didampingi).
4. Penerbitan roster, beserta tampilan jadwal untuk pegawai dan untuk unit.
5. Perubahan setelah terbit oleh kepala unit — pengganti, tambah shift, hapus shift — dengan alasan
   dan riwayat.
6. Koreksi jadwal pada tanggal yang sudah lewat, dan penguncian periode.
7. Siaga (*on-call*): penugasan, pemanggilan, dan waktu respon, termasuk siaga dokter yang dibaca
   lab.
8. Penempatan jadwal kerja tetap bagi pegawai jam kantor (`WfpWorkScheduleAssignment`) — sudah
   ada, dipakai ulang.
9. Titik baca untuk modul lain: kehadiran, lembur, payroll, lab, dan Nurse View.

**Di luar scope — untuk modul lain:**

| Kebutuhan | Pemilik | Titik sentuh dengan sub-modul ini |
| --- | --- | --- |
| Tukar shift dan ubah jadwal yang diajukan pegawai | `S-A4` layanan mandiri; rantai T4/T5 `HRD-DEC-034` | 06 menyediakan jadwal terbit sebagai bahan. Pemeriksaan 06 dipakai ulang saat tukar shift diterapkan |
| Jadwal praktik dokter poliklinik | Health Services (`HRD-DEC-006`) | Tidak disentuh. Siaga dokter bukan jadwal praktik |
| Absen, keterlambatan, jam kerja aktual | 07 Kehadiran | 07 membaca jadwal terbit (`HRD-TF-055`) |
| Pengajuan, realisasi, dan verifikasi lembur | 09 Lembur | Jam kerja saat siaga dipanggil diklasifikasikan lewat 09, tidak otomatis lembur (`HRD-DEC-013`, `HRD-DEC-025`) |
| Pengajuan dan persetujuan cuti | 08 Cuti | 06 membaca cuti yang sudah disetujui |
| Status siap kerja, Didampingi, penahan kontrak | 05 (`INT-HR-31`) | 06 membaca, dan gagal tertutup bila tidak terbaca |
| Kompetensi dan sertifikat pelatihan | 16 (`S-C2`) | 06 membaca status berlaku atau tidak |
| Kredensial dan kewenangan klinis | 14 — `BLOCKED` | Peringatan, bukan blokir (`HRD-DEC-005`, `draft`) |
| Tunjangan shift, tunjangan siaga, pembayarannya | 10 Payroll; master kebijakan tunjangan siaga di 01 | 10 membaca jadwal terbit dan siaga yang tercatat |
| Isi master shift, pola shift, jenis siaga, kalender kerja | 01 Master Data HR | 06 memakai; nilainya diisi lewat 01 |
| Kotak masuk persetujuan | 21 | Persetujuan 06, bila ada, masuk kotak masuk yang sama |
| Permintaan tenaga darurat lintas unit (`TrxEmergencyStaffingRequest`) | **Tidak dibuat pada rilis pertama** (`HRD-DEC-097`) | Kebutuhan mendadak ditutup lewat **Ganti Petugas** dan rencana lembur. Model `TrxEmergencyStaffingRequest` tetap ada dan tidak dihapus |

### 36.4 Bentuk blueprint

Bentuk blueprint **tetap `SINGLE`** sesuai `HRD-DEC-003` (`approved`). Pass ini mengisi slice
`S-B4` dan tidak membuka sub-blueprint baru. `shape_decided_by: USER` lewat keputusan lama,
sehingga tidak ditanyakan ulang.

### 36.5 Keputusan lama yang tetap mengikat dan tidak ditanyakan ulang

| Keputusan | Isi singkat | Pengaruh pada pass ini |
| --- | --- | --- |
| `HRD-DEC-003` | Satu blueprint utuh | Bentuk tidak ditanyakan ulang |
| `HRD-DEC-005` | Kredensial kedaluwarsa memberi peringatan, tidak memblokir (`draft`, menunggu Komite Medik) | Batas jawaban `HRD-Q-101` dan `HRD-Q-102` |
| `HRD-DEC-006` | Jadwal kerja HR terpisah dari jadwal praktik dokter | Siaga dokter dicatat di 06, jadwal praktik tidak |
| `HRD-DEC-013`, `HRD-DEC-025` | Kerja di luar jadwal menjadi pengecualian yang diputuskan atasan, tidak otomatis lembur | Jam kerja saat siaga dipanggil mengikuti aturan ini |
| `HRD-DEC-019` | `Mst` untuk master, `Hrd` untuk entity operasional baru, `Trx` di-ratchet saat disentuh | Berlaku saat desain menyentuh delapan entity roster |
| `HRD-DEC-026` | Roster, shift harian, penggantian, tenaga darurat, dan siaga adalah target V2 (`EXTEND`); jangan membuat schema baru sebelum audit model existing | Model existing dipakai lebih dulu. **Butir tenaga darurat diamandemen `HRD-DEC-097`:** ditunda dari rilis pertama 06 |
| `HRD-DEC-027` | Penempatan jadwal saat ini dan ke depan pada periode terbuka tidak perlu persetujuan, jejak audit wajib; perubahan mundur atau pada periode terkunci wajib lewat koreksi terkendali | Batas jawaban `HRD-Q-100`, `HRD-Q-103`, `HRD-Q-104` |
| `HRD-DEC-030` | Pengingat dan eskalasi persetujuan; setuju/tolak otomatis bawaan mati | Berlaku bila ada persetujuan di 06 |
| `HRD-DEC-031` | Penyetuju **MUST** berbeda dari pembuat | Berlaku untuk koreksi yang butuh persetujuan |
| `HRD-DEC-034` T4, T5 | Rantai tukar shift dan ubah jadwal | Tidak dibahas ulang |
| `HRD-DEC-087` | Pegawai Didampingi boleh dijadwalkan; aturan berpasangan ditetapkan 06 | Bahan `HRD-Q-102` |
| `HRD-DEC-088` | Pegawai `Pending Onboarding` tidak boleh dijadwalkan | Pemeriksaan wajib, tidak ditanyakan |
| `HRD-DEC-089` | Jadwal sesudah kontrak berakhir tanpa keputusan ditahan | Pemeriksaan wajib, tidak ditanyakan |
| `INT-HR-31` | 06 **MUST** menolak menjadwalkan bila status kesiapan tidak dapat dibaca (gagal tertutup) | Pemeriksaan wajib, tidak ditanyakan |
| `LAB-DEC-111`, `NV-DEC-021` | Lab dan Nurse View membaca siaga dan roster HR | Kosakata status adalah kontrak lintas modul (`HRD-TF-055`) |

### 36.6 Pertanyaan terbuka pass ini

Pertanyaan diajukan satu per satu, dengan latar belakang, contoh rumah sakit, dan alur tiap
pilihan. Nilai kebijakan seperti "jeda minimal 8 jam" atau "ICU malam minimal 3 perawat" **bukan**
pertanyaan pass ini: sistem menyediakan tempat menyetelnya, nilainya ditetapkan pemilik kebijakan
rumah sakit.

| ID | Pertanyaan | Putaran | Owner | Memblokir | Status |
| --- | --- | --- | --- | --- | --- |
| `HRD-Q-99` | Batas scope sub-modul 06, termasuk siapa yang wajib memakai roster dan apakah permintaan tenaga darurat dibuat sebagai proses sendiri | 1 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-097` |
| `HRD-Q-100` | Penyusunan dan penerbitan roster: siapa menyusun, lama periode, perlu tidaknya persetujuan sebelum terbit, dan bantuan penyusunan | 2 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-098` |
| `HRD-Q-101` | Pemeriksaan per pegawai: mana yang memblokir dan mana yang cukup peringatan | 3 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-099` |
| `HRD-Q-102` | Kecukupan tenaga per shift, kompetensi, dan aturan berpasangan pegawai Didampingi | 4 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-100` |
| `HRD-Q-103` | Perubahan setelah terbit: pengganti mendadak, tambah atau hapus shift, pemberitahuan | 5 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-101` |
| `HRD-Q-104` | Koreksi jadwal tanggal yang sudah lewat dan penguncian periode | 6 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-102` |
| `HRD-Q-105` | Siaga: penugasan, pemanggilan, waktu respon, dan siapa menyusun siaga dokter | 7 | Pengguna | `DESIGN` | `resolved` — `HRD-DEC-103` |
| `HRD-Q-106` | Hasil cek peraturan waktu kerja bagi tenaga shift rumah sakit — jeda antarshift, batas jam kerja dan lembur per hari dan per minggu, libur mingguan — beserta angka awal setelan dan aturan mana yang harus dinaikkan menjadi blokir (`HRD-DEC-099` butir 4). Lahir dari `HRD-Q-101` | HRD / pemilik kebijakan (`HRD-Q-01`) | Tidak memblokir `DESIGN`; **wajib terjawab sebelum dipakai di rumah sakit** | `open` |

Daftar ini dapat bertambah bila jawaban pengguna memunculkan pertanyaan turunan.

### 36.7 Keputusan yang lahir pada pass ini

#### `HRD-DEC-097` — Batas scope sub-modul 06; roster hanya untuk unit bergiliran; tenaga darurat lintas unit tidak dibuat pada rilis pertama

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-99` |
| Mengamandemen | `HRD-DEC-026`, **khusus** butir *emergency staffing*. Butir lain `HRD-DEC-026` tetap `approved` tanpa perubahan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 543–567; `HRD-TF-050`, `HRD-TF-055`, `HRD-TF-056` |

**Isi keputusan:**

1. `SCOPE_06_LOCKED`: Daftar di dalam dan di luar scope pada bagian 36.3 berlaku.
2. `ROSTER_ONLY_FOR_SHIFT_UNITS`: Roster bulanan hanya dipakai unit yang ditandai **bekerja
   bergiliran**, misalnya rawat inap, IGD, ICU, kamar operasi, laboratorium, radiologi, dan farmasi
   24 jam. HRD yang menandai unit itu. Tempat penandanya diputuskan saat desain.
3. `FIXED_SCHEDULE_FOR_OFFICE_UNITS`: Pegawai unit jam kantor memakai jadwal kerja tetap
   (`WfpWorkScheduleAssignment`) yang sudah ada, tanpa roster bulanan.
4. `ROSTER_FIRST_THEN_FIXED`: Urutan baca kehadiran tetap seperti source sekarang: roster terbit
   lebih dulu, lalu jadwal kerja tetap (`HRD-TF-055` a).
5. `NO_EMERGENCY_STAFFING_PROCESS_R1`: Proses permintaan tenaga darurat lintas unit
   (`TrxEmergencyStaffingRequest`) tidak dibuat pada rilis pertama. Kekurangan mendadak ditutup
   kepala unit lewat **Ganti Petugas** (`HRD-Q-103`) atau lewat rencana lembur di 09. Model datanya
   tetap ada dan tidak dihapus, sehingga proses ini dapat ditambahkan kemudian.

**Contoh.** Sari, Kepala Ruangan ICU, menyusun roster Februari 2027 untuk 18 perawat. Dodi, Kepala
Bagian Keuangan, tidak menyusun roster apa pun; keenam stafnya tetap memakai jadwal Senin–Jumat
08.00–16.00, dan absen mereka dibaca dari jadwal itu. Pada 14 Februari malam Budi sakit. Sari
mencatat Tono sebagai pengganti lewat **Ganti Petugas**. Bila tidak ada perawat ICU yang dapat
menggantikan, Sari mengajukan lembur. Sari tidak mengajukan permintaan ke Manajer Pelayanan.

**Uji keputusan:** (a) pegawai unit jam kantor tetap tercatat jadwalnya di kehadiran tanpa satu pun
roster; (b) tidak ada layar atau endpoint permintaan tenaga darurat pada rilis pertama 06.

#### `HRD-DEC-098` — Kepala unit menyusun dan menerbitkan roster bulanan sendiri; Kepala Bidang cukup diberi tahu

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-100` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A, termasuk asumsi `HRD-ASM-05` s.d. `HRD-ASM-08` yang disebut bersama opsi itu |
| Bukti pemicu | Buku panduan bab 06 baris 545–567; `HRD-DEC-027`; `HRD-TF-052` (a) |

**Isi keputusan:**

1. `UNIT_HEAD_COMPOSES_AND_PUBLISHES`: Kepala unit bergiliran menyusun dan menerbitkan roster
   unitnya sendiri. Tidak ada langkah persetujuan sebelum terbit, sejalan dengan `HRD-DEC-027`.
2. `AUTO_STAFF_LIST`: Saat roster dibuat, daftar pegawai terisi otomatis dari penempatan unit yang
   berlaku pada periode itu (milik 02). Kepala unit tidak mengetik nama.
3. `COPY_AND_PATTERN`: Sistem menyediakan **Salin dari Periode Lalu** dan **Terapkan Pola**
   (pola shift dari master 01). Hasil salinan dan pola tetap melewati pemeriksaan yang sama.
4. `RECHECK_ON_PUBLISH`: **Terbitkan** selalu menjalankan pemeriksaan ulang. Tidak ada jalan
   menerbitkan roster tanpa pemeriksaan. Ini menutup `HRD-TF-052` (a).
5. `DRAFT_FREELY_EDITABLE`: Selama belum terbit, roster boleh diubah tanpa alasan. Setelah terbit,
   perubahan mengikuti `HRD-Q-103`.
6. `HEAD_OF_DIVISION_INFORMED`: Kepala Bidang atau Manajer Pelayanan yang membawahi unit itu
   menerima pemberitahuan saat roster terbit, dan dapat melihat roster seluruh unit di bawahnya
   tanpa bisa mengubahnya. Ini menggantikan tanda "mengetahui" pada jadwal dinas kertas.
7. `PUBLISH_AUDITED`: Sistem mencatat siapa yang menerbitkan dan kapan.

**Contoh.** Sari menekan **Buat Roster Februari 2027**. Sistem menampilkan 18 perawat ICU. Sari
menekan **Salin dari Januari**, mengubah 30 dari 504 kotak, lalu menekan **Periksa** dan
**Terbitkan**. Pak Dodi, Kepala Bidang Keperawatan, menerima pemberitahuan "Roster ICU Februari
2027 terbit" dan dapat membukanya, tetapi tidak dapat mengubah isinya.

**Uji keputusan:** (a) roster yang belum pernah diperiksa tetap diperiksa saat **Terbitkan** ditekan,
dan ditolak bila ada masalah yang memblokir; (b) roster terbit tanpa langkah persetujuan; (c) Kepala
Bidang dapat membuka roster unit di bawahnya, tetapi permintaan ubah darinya ditolak (kode 403).

#### `HRD-DEC-099` — Pemeriksaan per pegawai: blokir hanya yang mustahil atau melanggar keputusan; sisanya peringatan dengan alasan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-101`; membuka `HRD-Q-106` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 546 dan 598; bab 2 baris 70–71; `HRD-TF-051`; `HRD-DEC-005`, `HRD-DEC-088`, `HRD-DEC-089`, `INT-HR-31` |

**Isi keputusan:**

1. `BLOCKING_CHECKS`: Roster **tidak dapat terbit** selama masih ada salah satu masalah berikut:

   | Kode | Masalah | Contoh pesan untuk kepala unit |
   | --- | --- | --- |
   | `B1` | Dua shift pegawai yang sama bertabrakan jamnya | "Budi dijadwalkan dua shift yang bertabrakan pada 8 Februari 2027" |
   | `B2` | Pegawai dijadwalkan pada hari cuti sehari penuh yang sudah disetujui | "Rina sedang cuti 10–12 Februari 2027" |
   | `B3` | Pegawai tidak ditempatkan di unit itu pada tanggal shift, misalnya sudah mutasi | "Dodi sudah ditempatkan di Bangsal Anak sejak 15 Februari 2027" |
   | `B4` | Pegawai belum siap kerja (`HRD-DEC-088`) | "Ani belum dinyatakan siap kerja" |
   | `B5` | Kontrak berakhir tanpa keputusan (`HRD-DEC-089`) | "Kontrak Budi berakhir 31 Januari 2027 tanpa keputusan" |
   | `B6` | Status kesiapan tidak dapat dibaca (`INT-HR-31`, gagal tertutup) | "Status kesiapan pegawai tidak dapat dibaca. Coba lagi atau hubungi HRD" |

2. `WARNING_WITH_REASON`: Masalah berikut memberi **peringatan**. Roster tetap dapat terbit setelah
   kepala unit memilih alasan dari daftar (`Kekurangan tenaga`, `Permintaan pegawai`, atau
   `Lainnya`, yang wajib disertai catatan):

   | Kode | Masalah |
   | --- | --- |
   | `W1` | Jeda istirahat antara dua shift kurang dari setelan |
   | `W2` | Hari kerja berturut-turut tanpa libur melebihi setelan |
   | `W3` | Shift malam berturut-turut melebihi setelan |
   | `W4` | Ada pengajuan cuti yang belum diputuskan pada tanggal itu |
   | `W5` | STR, SIP, atau kredensial kedaluwarsa pada tanggal shift (`HRD-DEC-005`) |

3. `NO_HARDCODED_RULE`: Angka 11 jam yang tertanam di kode (`HRD-TF-051`) dihapus dan diganti
   setelan. Angka setelan ditetapkan HRD.
4. `SEVERITY_RAISABLE_NOT_LOWERABLE`: HRD dapat menaikkan `W1`, `W2`, atau `W3` menjadi blokir lewat
   setelan, tanpa mengubah program, bila hasil cek peraturan (`HRD-Q-106`) mewajibkannya. `B1`
   s.d. `B6` **MUST NOT** diturunkan menjadi peringatan.
5. `WARNING_VISIBLE_TO_HEAD`: Peringatan beserta alasannya tetap tampil pada roster terbit dan
   terlihat oleh Kepala Bidang (`HRD-DEC-098` butir 6).
6. `SAME_CHECKS_EVERYWHERE`: Pemeriksaan yang sama dijalankan setiap kali jadwal berubah: saat
   roster terbit, saat **Ganti Petugas** (`HRD-Q-103`), dan saat tukar shift atau ubah jadwal
   diterapkan (T4/T5).

**Contoh.** Sari menekan **Periksa** pada roster ICU Februari 2027. Sistem menolak dua hal: Budi
punya dua shift bertabrakan pada 8 Februari (`B1`), dan Rina dijadwalkan Pagi 11 Februari padahal
cutinya 10–12 Februari sudah disetujui (`B2`). Sistem juga memberi dua peringatan: jeda Tono 10 jam
antara Siang 5 Februari dan Pagi 6 Februari (`W1`, setelan misalnya 11 jam), serta STR Ani yang
habis 20 Februari (`W5`). Sari memindahkan shift Budi dan Rina, lalu memilih alasan `Permintaan
pegawai` untuk Tono dan `Lainnya — STR sedang diperpanjang` untuk Ani. Roster terbit. Pak Dodi
melihat dua tanda peringatan itu beserta alasannya.

**Uji keputusan:** (a) roster dengan `B1` atau `B2` ditolak saat diterbitkan; (b) roster dengan `W1`
dapat terbit setelah alasan dipilih, dan ditolak bila alasan belum dipilih; (c) setelah HRD
menaikkan `W1` menjadi blokir, roster yang sama ditolak; (d) Siang 14.00–21.00 lalu Pagi 07.00 tidak
lagi diblokir bila setelan jeda tidak dinaikkan menjadi blokir.

#### `HRD-DEC-100` — Kelayakan per shift: pegawai Didampingi wajib didampingi perawat mandiri (blokir); kuota dan kualifikasi shift peringatan dengan alasan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-102` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 539, 546, 563, 585; `HRD-DEC-087` butir 4; `HRD-TF-051` |

**Isi keputusan:**

1. `ACCOMPANIED_STAFF_RULE`: Pegawai klinis bertanda **Didampingi** (`HRD-DEC-087`) diprioritaskan
   dijadwalkan pada shift dan unit yang sama dengan preceptor utamanya.
2. `SENIOR_BACKUP_ALLOWED`: Bila preceptor utama tidak berada di shift tersebut (libur, cuti, atau
   beda shift), pegawai Didampingi **boleh** berdinas asalkan terdapat sekurang-kurangnya satu
   perawat lain di shift dan unit yang sama yang berstatus **Mandiri** (bukan sesama pegawai Didampingi).
3. `ACCOMPANIED_WITHOUT_INDEPENDENT_BLOCKED`: Sistem **memblokir terbit (`B7`)** bila pegawai
   Didampingi dijadwalkan pada shift yang tidak memiliki perawat Mandiri sama sekali. Ini prinsip
   keselamatan pasien (*patient safety*) mutlak.
4. `SHIFT_HEADCOUNT_WARNING`: Bila jumlah perawat pada suatu shift kurang dari target kuota minimal
   unit, sistem memunculkan **peringatan (`W6`)**. Kepala unit wajib memilih alasan (`Kekurangan tenaga`,
   `Volume pasien/BOR rendah`, atau `Lainnya` dengan catatan). Roster tetap dapat terbit agar layanan
   tidak lumpuh di saat krisis staf.
5. `SKILL_MIX_WARNING`: Kebutuhan kualifikasi/kompetensi khusus per shift (misal: penanggung jawab
   shift/kompetensi ICU) memberikan **peringatan (`W7`)** bila tidak terpenuhi, dengan memilih alasan,
   sambil menunggu sub-modul kompetensi (16) siap sepenuhnya.
6. `VISIBLE_TO_HEAD`: Peringatan kuota dan kompetensi beserta alasannya tampil pada lembar roster
   terbit dan dapat dilihat oleh Kepala Bidang (`HRD-DEC-098` butir 6).

**Contoh.** Pada roster ICU Februari 2027:
- Shift Malam 10 Februari hanya diisi 2 perawat (kuota minimal 3). Sistem memunculkan peringatan `W6`.
  Sari memilih alasan `Kekurangan tenaga`.
- Shift Siang 12 Februari tidak memiliki perawat bersertifikasi ICU mahir. Sistem memunculkan peringatan `W7`.
  Sari memilih alasan `Lainnya — disupervisi dokter jaga`.
- Shift Pagi 15 Februari: Rina (Didampingi) dijadwalkan bersama Budi (Mandiri), sedangkan Tono (preceptor Rina)
  libur. Jadwal ini lolos karena ada perawat Mandiri di shift itu.
- Shift Malam 18 Februari: Rina dijadwalkan hanya bersama Susi (yang juga berstatus Didampingi), tanpa ada
  perawat Mandiri. Sistem memblokir penerbitan roster (`B7`). Sari harus menukar jadwal perawat Mandiri
  ke shift tersebut sebelum roster dapat terbit.

**Uji keputusan:** (a) roster yang memuat pegawai Didampingi tanpa perawat Mandiri pada shift yang sama
ditolak saat diterbitkan (`B7`); (b) pegawai Didampingi dapat dinas bersama perawat Mandiri lain saat
preceptor utamanya berhalangan; (c) roster dengan jumlah staf di bawah kuota minimal shift dapat terbit
setelah kepala unit memilih alasan (`W6`); (d) roster dengan kuota kurang ditolak bila alasan belum dipilih.

#### `HRD-DEC-101` — Perubahan jadwal setelah terbit: Kepala Unit mengeksekusi langsung dengan alasan wajib; validasi keamanan tetap berlaku; notifikasi otomatis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-103` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 547, 566, 597; `HRD-TF-052` (b), `HRD-TF-054`; `HRD-DEC-027`, `HRD-DEC-097` |

**Isi keputusan:**

1. `UNIT_HEAD_EXECUTES_OVERRIDE`: Kepala Unit berwenang melakukan perubahan langsung pada shift yang
   sudah terbit (**Ganti Petugas** / *Replacement*, tambah shift penugasan, atau hapus shift). Petugas
   HR Scheduling memiliki wewenang yang sama bila Kepala Unit berhalangan (`HRD-ASM-07`).
2. `DIRECT_EFFECTIVE_NO_APPROVAL`: Perubahan setelah terbit berlaku **langsung efektif** tanpa
   memerlukan persetujuan Kepala Bidang sebelum jam kerja dimulai, demi kelancaran operasional 24/7 dan
   menghindari keterlambatan absensi petugas pengganti.
3. `MANDATORY_REASON`: Setiap perubahan shift wajib menyertakan alasan dari daftar standar (`Sakit Mendadak`,
   `Izin/Keluarga`, `Lonjakan Pasien`, `Pengurangan Beban Layanan`, atau `Lainnya` dengan catatan wajib).
4. `SAFETY_VALIDATION_MANDATORY`: Petugas pengganti atau pegawai yang ditambahkan ke shift **wajib**
   lolos validasi keselamatan yang sama (`B1`–`B7` memblokir perubahan; `W1`–`W7` memunculkan peringatan
   dengan konfirmasi alasan). Penggantian yang menyebabkan bentrok atau menugaskan pegawai yang sedang cuti
   ditolak sistem. Menutup celah `HRD-TF-054`.
5. `ROSTER_STATUS_PRESERVED`: Periode roster tetap berstatus **`Published`** dan **MUST NOT** diturunkan
   menjadi `Draft` (`HRD-TF-052` b diperbaiki). Perubahan dicatat sebagai mutasi/penyesuaian dengan riwayat
   perubahan audit lengkap (*audit trail*: pembuat, waktu, pegawai asal, pengganti, alasan).
6. `AUTOMATIC_NOTIFICATIONS`: Sistem secara otomatis mengirimkan pemberitahuan in-app/push kepada:
   (a) pegawai asal yang digantikan, (b) pegawai pengganti/baru yang ditugaskan, dan (c) Kepala
   Bidang/Manajer Pelayanan sebagai laporan pengawasan (*FYI*).

**Contoh.** Pada 14 Februari pukul 19.30, Budi sakit mendadak menjelang shift malam. Sari membuka roster ICU
Februari 2027 yang berstatus `Published`, memilih shift Budi, menekan **Ganti Petugas**, memilih Tono, dan
memilih alasan `Sakit Mendadak`. Sistem memvalidasi Tono: tidak ada shift bertabrakan, tidak cuti, jeda
istirahat cukup. Perubahan langsung tersimpan. Status roster tetap `Published`. Tono dan Budi menerima
notifikasi di ponselnya, dan Pak Dodi (Kepala Bidang) menerima notifikasi tembusan "Penggantian shift malam
ICU 14 Feb: Budi digantikan Tono oleh Sari (Alasan: Sakit Mendadak)". Pukul 20.45, Tono tiba di ICU dan
melakukan absensi tap-in tanpa kendala.

**Uji keputusan:** (a) roster tetap berstatus `Published` setelah penambahan atau penggantian shift;
(b) penunjukan pengganti yang sedang cuti atau jadwalnya bertabrakan ditolak sistem; (c) penggantian shift
langsung mengubah hak absensi pengganti tanpa menunggu persetujuan Kepala Bidang; (d) notifikasi terkirim
kepada pegawai asal, pengganti, dan atasan.

#### `HRD-DEC-102` — Koreksi mundur jadwal maksimal 3 hari ke belakang; penutupan periode oleh HRD Payroll mengunci jadwal secara mutlak

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-104` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 547, 567; `HRD-TF-052` (d); `HRD-DEC-027`, `HRD-DEC-101` |

**Isi keputusan:**

1. `RETROACTIVE_WINDOW_3_DAYS`: Selama periode roster masih berstatus `Published`, Kepala Unit (atau HR
   Scheduling) berwenang melakukan koreksi mundur (*backdated correction*) pada shift yang sudah lewat
   **maksimal 3 hari kalender ke belakang** dari hari ini (hari H - 3 hari).
2. `RETROACTIVE_MANDATORY_REASON`: Koreksi mundur wajib menyertakan alasan dari daftar standar (`Koreksi
   Administratif Terlambat`, `Darurat Lapangan / Penanganan Pasien`, atau `Lainnya` dengan catatan wajib).
3. `ATTENDANCE_REEVALUATION_TRIGGERED`: Setiap kali jadwal tanggal mundur dikoreksi, sistem secara otomatis
   memicu perhitungan ulang (*re-evaluation*) pada modul Kehadiran (07) untuk tanggal dan pegawai terkait,
   sehingga status mangkir/hadir/lembur terkoreksi otomatis dan akurat.
4. `BEYOND_3_DAYS_LOCKED_FOR_UNIT`: Koreksi jadwal yang melebihi 3 hari ke belakang tidak dapat diubah
   langsung oleh Kepala Unit di layar roster. Koreksi tersebut harus diajukan melalui mekanisme penyesuaian
   khusus dengan persetujuan/eksekusi oleh HRD.
5. `PERIOD_CLOSE_BY_HRD_PAYROLL`: Penutupan periode roster (**`Closed`**) dilakukan oleh petugas HRD /
   Payroll Officer saat proses penutupan buku kehadiran dan penggajian bulanan (*payroll cut-off*). Sistem
   menolak penutupan periode yang masih berstatus `Draft` (`HRD-TF-052` d diperbaiki; penutupan hanya sah
   untuk periode yang sudah `Published`).
6. `CLOSED_PERIOD_ABSOLUTE_LOCK`: Periode roster yang berstatus `Closed` menjadi **terkunci mutlak
   (*read-only*)**. Seluruh tombol tambah, ubah, ganti petugas, dan hapus dinonaktifkan.
7. `FINANCIAL_ADJUSTMENT_POST_CLOSE`: Bila ditemukan selisih atau kekeliruan jadwal pada periode yang sudah
   `Closed`, tidak boleh dilakukan perubahan pada jadwal historis. Penyelesaian finansial dilakukan
   melalui penyesuaian/rapel pada modul Payroll (10) di periode penggajian berjalan.

**Contoh.** Pada 12 Februari, Sari menyadari bahwa pada 10 Februari malam (2 hari lalu) yang dinas sebenarnya
Ani menggantikan Susi. Sari membuka jadwal 10 Februari, memilih Ganti Petugas, memilih Ani, dan mengisi alasan
`Koreksi Administratif Terlambat`. Perubahan berhasil karena masih dalam jendela 3 hari. Modul Kehadiran
langsung menghitung ulang tanggal 10 Februari: status Susi diperbarui menjadi Libur, dan Ani diakui hadir
sesuai jadwal dinas malam. Pada 20 Februari, Sari ingin mengubah jadwal 5 Februari (15 hari lalu); sistem
menolak dan menampilkan pesan bahwa koreksi melebihi batas 3 hari harus melalui HRD. Pada 28 Februari, tim
Payroll HRD memproses penggajian dan menekan **Tutup Periode**. Status roster Februari 2027 berubah menjadi
`Closed`, dan seluruh kisi jadwal Februari terkunci mutlak (*read-only*).

**Uji keputusan:** (a) koreksi mundur 1–3 hari ke belakang berhasil disimpan dan memicu evaluasi ulang
kehadiran di modul 07; (b) koreksi mundur >3 hari ke belakang ditolak bagi peran Kepala Unit; (c) penutupan
periode ditolak bila periode masih berstatus `Draft`; (d) periode berstatus `Closed` menolak seluruh
mutasi/perubahan shift (kode 403 / UI terkunci).

#### `HRD-DEC-103` — Tata kelola siaga (on-call): pemisahan wewenang penyusun, penyelarasan status kontrak Lab, pencatatan SLA pemanggilan, dan integrasi kompensasi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-105` |
| Mengoreksi | `HRD-TF-053` (status konflik Lab) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Disetujui | Pengguna, 2026-11-04 — memilih opsi A |
| Bukti pemicu | Buku panduan bab 06 baris 541, 548, 596; `HRD-TF-053`, `HRD-TF-055` (c); `HRD-DEC-006`, `HRD-DEC-013`, `HRD-DEC-025`, `LAB-DEC-111` |

**Isi keputusan:**

1. `SPLIT_ONCALL_AUTHORITY`: Jadwal siaga disusun berdasarkan kelompok profesi:
   (a) Siaga perawat / tenaga penunjang (misal: perawat bedah cito kamar operasi, teknisi laboratorium
   on-call) disusun oleh Kepala Unit terkait di layar penjadwalan.
   (b) Siaga dokter spesialis (misal: Dokter Bedah On-Call, Dokter Anestesi On-Call, Dokter Patologi
   Klinik untuk konfirmasi hasil kritis lab) disusun oleh Bagian Pelayanan Medis / Komite Medik /
   Sekretariat KSM (atau HR Scheduling).
2. `LAB_CONTRACT_STATUS_ALIGNMENT`: Kosakata status `TrxOnCallAssignment` diselaraskan agar kontrak
   integrasi dengan modul Laboratorium (`LAB-DEC-111`) tidak rusak (`HRD-TF-053` tuntas):
   - Status penugasan siaga yang sah adalah: `Scheduled` (Terjadwal) -> `Confirmed` (Dikonfirmasi staf/dokter)
     -> `Active` (Periode siaga sedang berlangsung aktif) -> `Completed` (Periode siaga selesai).
   - Nilai status `Activated` pada backend dihapus/digantikan: saat terjadi panggilan (*call-in*), status
     penugasan tetap `Active` sehingga fungsi `LabConfirmingDoctorResolver` tetap menemukan dokter siaga
     tersebut sebagai Dokter Konfirmator yang sah, sementara detail pemanggilan dicatat pada kolom khusus
     (`CallInTime`, `ArrivalTime`, `ResponseMinutes`).
3. `CALL_IN_RECORDING_AND_SLA`: Unit yang membutuhkan penanganan cito/darurat (IGD, ICU, Kamar Operasi, Lab)
   mencatat pemanggilan di sistem:
   - Sistem mencatat waktu panggilan (`CallInTime`), waktu kedatangan/respons staf (`ArrivalTime`), dan
     menghitung selisih waktu respon (`ResponseMinutes`).
   - Sistem membandingkan waktu respon dengan target SLA (`ExpectedResponseMinutes`, misal default 30 menit).
     Kepatuhan SLA dicatat sebagai indikator mutu respon darurat rumah sakit untuk akreditasi Kemenkes.
4. `COMPENSATION_INTEGRATION_09_10`:
   - Jam standby selama periode siaga otomatis diteruskan ke modul Payroll (10) untuk penghitungan tunjangan
     siaga (*standby allowance*).
   - Setiap transaksi pemanggilan fisik (*call-in*) otomatis diteruskan ke modul Lembur (09) dan Payroll (10)
     sebagai penugasan tugas panggil cito (*call-out fee* / lembur panggilan), sehingga dokter/staf dibayar
     sesuai kehadiran fisiknya tanpa perlu membuat jadwal dinas darurat baru di tengah malam.

**Contoh.** Bagian Pelayanan Medis menerbitkan jadwal siaga dokter Februari 2027: dr. Dodi, Sp.PK bertugas
siaga konfirmasi hasil lab pada 16 Februari pukul 20.00–08.00. Pada 16 Februari pukul 02.00, analis Lab menemukan
hasil tes kritis. Analis membuka daftar dokter konfirmator Lab; sistem Lab menemukan dr. Dodi karena status
siaganya `Active`. Analis menekan **Panggil Siaga**. Target SLA adalah 30 menit. dr. Dodi merespons dan tiba
di Lab pukul 02.25. Analis mencatat kedatangan dr. Dodi. Sistem mencatat `ResponseMinutes = 25` menit (status:
`MET_SLA`). Modul Payroll (10) mencatat dr. Dodi berhak atas tunjangan standby 12 jam, ditambah insentif
pemanggilan cito atas kehadiran fisik pukul 02.25.

**Uji keputusan:** (a) `LabConfirmingDoctorResolver` berhasil membaca dokter siaga yang sedang aktif bahkan
saat sedang dalam status dipanggil; (b) pembuatan siaga memvalidasi jam mulai < jam selesai dan tidak bentrok;
(c) waktu respon dihitung otomatis dan membandingkan terhadap target SLA; (d) pemanggilan siaga otomatis
terhubung ke perhitungan tunjangan payroll (10) dan lembur (09).

### 36.8 Asumsi pass ini

Butir berikut ditetapkan tanpa ditanyakan karena lazim di rumah sakit umum swasta sekelas RS MMC.
Pengguna dapat mengoreksinya kapan saja.

| ID | Asumsi | Dasar | Kalau salah, dampaknya |
| --- | --- | --- | --- |
| `HRD-ASM-05` | Satu periode roster = satu bulan kalender per unit | Jadwal dinas bulanan lazim di rumah sakit acuan | Murah diubah: model sudah menyimpan tanggal mulai dan selesai, bukan bulan |
| `HRD-ASM-06` | Sistem mengingatkan kepala unit bila roster bulan depan belum terbit menjelang akhir bulan. Jumlah harinya setelan rumah sakit | Praktik umum: jadwal diumumkan sebelum bulan berjalan | Tanpa pengingat, perawat bisa tidak tahu jadwalnya pada tanggal 1 |
| `HRD-ASM-07` | Petugas HRD bagian penjadwalan boleh menyusun dan menerbitkan roster atas nama unit, misalnya saat kepala unit cuti panjang | Aktor "HR Scheduling" pada buku panduan bab 06 | Bila tidak boleh, roster unit tertahan selama kepala unit berhalangan |
| `HRD-ASM-08` | `TrxRosterApproval` tidak dipakai pada rilis pertama; modelnya tetap ada | Turunan `HRD-DEC-098` | Bila kelak dibutuhkan persetujuan, model tinggal dipakai |
| `HRD-ASM-09` | Cuti per jam atau izin yang hanya bersinggungan dengan sebagian shift memberi peringatan, bukan blokir. Yang memblokir hanya cuti sehari penuh yang sudah disetujui (`B2`) | Pegawai tetap bekerja pada sisa shift | Bila salah, kepala unit harus memecah shift secara manual |
| `HRD-ASM-10` | Setelan `W1`–`W3` berlaku untuk seluruh rumah sakit. Setelan berbeda per unit tidak dibuat pada rilis pertama | Prinsip sederhana; satu kebijakan waktu kerja per rumah sakit | Bila ICU butuh batas berbeda, setelan per unit ditambahkan kemudian |
| `HRD-ASM-11` | Kuota minimal per shift per unit disetel pada master unit/jadwal. Bila belum disetel, sistem menganggap tidak ada batas minimal (kuota = 0) sehingga tidak memunculkan peringatan palsu | Menghindari peringatan palsu saat setup unit baru | Bila salah, kuota wajib diisi saat konfigurasi unit |
| `HRD-ASM-12` | Pembatalan penggantian shift (misal pegawai asal ternyata sembuh sebelum jam shift dimulai) diperlakukan sebagai pergantian baru yang mengembalikan penugasan ke pegawai asal, dengan alasan tercatat | Menjaga satu alur pergantian yang konsisten tanpa fitur 'undo' tersembunyi | Riwayat audit tetap utuh |
| `HRD-ASM-13` | Batas toleransi koreksi mundur dihitung berdasarkan tanggal kalender (hari H - tanggal shift <= 3 hari). Angka 3 hari adalah setelan rumah sakit (default = 3) yang dapat disesuaikan HRD bila kebijakan internal menetapkan lain | Fleksibilitas konfigurasi tanpa ubah kode | Bila rumah sakit menginginkan toleransi 2 hari, HRD tinggal mengubah setelan |
| `HRD-ASM-14` | Target waktu respon siaga (ExpectedResponseMinutes) disetel per tipe siaga pada MstOnCallType (default: 30 menit untuk siaga cito, 60 menit untuk siaga umum). Bila tipe belum disetel, default sistem adalah 30 menit | Memastikan selalu ada nilai target SLA yang dapat diukur | Bila salah, target SLA diatur per unit |


---

## 37. Pass Wawancara 7: Sub-modul 07 Attendance Management (Presensi & Kehadiran Staf Rumah Sakit, Slice `S-B1`) — 4 November 2026

Dibuka 4 November 2026 untuk mengunci seluruh aturan bisnis operasional presensi staf rumah sakit 24/7 sekelas RS MMC / RS swasta tipe B, mencakup rekaman mentah *immutable*, pencocokan jadwal roster (*schedule resolver*), shift malam lintas hari, toleransi keterlambatan, penanganan lupa tap (*missing punch*), koreksi kehadiran mandiri dan kuasa HR (*on-behalf*), izin pulang cepat (*early leave*), serta penutupan periode presensi (*period close*).

### 37.1 Batasan Ruang Lingkup (Scope Boundary)

> **Batas Scope:** Mengelola pencatatan bukti presensi aktual staf rumah sakit (*raw log* biometrik/mobile yang *immutable*), pencocokan log dengan jadwal roster kerja shift 24/7 maupun non-shift, deteksi otomatis pengecualian kehadiran (terlambat, pulang cepat, lupa tap, mangkir), pengajuan & persetujuan koreksi kehadiran (mandiri via ESS maupun kuasa HR *on-behalf* per `HRD-DEC-028`), serta penutupan periode kehadiran (*Period Close*) sebelum penyerahan data bersih ke modul Payroll.

| Di Dalam Scope (In-Scope) | Di Luar Scope (Out-of-Scope) |
| --- | --- |
| 1. Penerimaan & penyimpanan rekaman mentah (*raw attendance log*) bersifat *immutable*. | 1. Penyusunan dan penukaran jadwal roster unit (milik Sub-modul 06 `S-B4`). |
| 2. Mesin pencocok jadwal (*Schedule Resolver*) terhadap roster shift aktif `S-B4`. | 2. Perhitungan nominal rupiah gaji, lembur, dan potongan denda keterlambatan (milik Sub-modul 10 Payroll & 09 Lembur). |
| 3. Kalkulasi & klasifikasi status kehadiran harian (`Present`, `Late`, `EarlyLeave`, `IncompletePunch`, `Absent/Mangkir`, `OnDuty`). | 3. Pemotongan saldo cuti tahunan murni (milik Sub-modul 08 Leave Management). |
| 4. Kebijakan toleransi keterlambatan (*grace period*) dan menit keterlambatan. | 4. Pengesahan surat sakit dokter (milik Sub-modul 08 Cuti & 18 K3RS). |
| 5. Alur koreksi presensi mandiri (ESS) dan kuasa HR (*on-behalf* `HRD-DEC-028`). | 5. Pengadaan dan integrasi driver hardware fisik mesin fingerprint (ranah vendor/IT infra). |
| 6. Penegasan aturan izin pulang cepat (*Early Leave Permission* `HRD-DEC-029`). | |
| 7. Penutupan periode presensi (*Period Close*) dan buka kembali darurat (*Controlled Reopen*). | |

---

### 37.2 Keputusan Bisnis yang Disetujui

#### `HRD-DEC-104` — Penentuan tanggal kehadiran shift malam lintas hari (*overnight shift*) dikunci pada tanggal shift dimulai

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-107` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/02-attendance.md` Bagian 5 & 6; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 07 |
| Ringkasan | Pada shift kerja 24/7 yang melintasi tengah malam (misal Shift Malam 21.00 WIB tanggal 10 Nov s.d. 07.00 WIB tanggal 11 Nov), seluruh sesi kehadiran, jam kerja efektif, dan status dinas **dikunci pada tanggal shift dimulai (tanggal masuk)**, yaitu tanggal 10 November. Tap masuk (20.50 WIB) dan tap pulang (07.15 WIB) dipasangkan secara otomatis oleh mesin pencocok jadwal (*schedule resolver*) ke sesi shift malam tanggal 10 November. |
| Implikasi Arsitektur | 1. `HrdAttendanceDaily` membawa `ShiftDate = 2026-11-10`.<br>2. Rekaman mentah `HrdAttendanceRawLog` tetap membawa `EventAt` nyata (20.50 pada 10 Nov, 07.15 pada 11 Nov) dan bersifat *immutable*.<br>3. Menghilangkan risiko perawat dianggap mangkir di tanggal 10 atau dinas ganda di tanggal 11 pagi.<br>4. Laporan rekap presensi unit konsisten 1:1 dengan roster kerja yang diterbitkan di `S-B4`. |

#### `HRD-DEC-105` — Toleransi keterlambatan (*grace period*) dan penghitungan menit terlambat

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-108` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/02-attendance.md` Bagian 5; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 07 |
| Ringkasan | Batas toleransi menit keterlambatan (*grace period*) dapat disetel (*configurable*) per kebijakan HRD rumah sakit (default: 10 menit). Kedatangan di dalam batas toleransi tetap berstatus **`Present`** dengan menit keterlambatan **0 menit** (jam nyata tetap tersimpan pada log mentah untuk jejak audit). Kedatangan yang melewati batas toleransi berstatus **`Late`** dan menit keterlambatan dihitung **penuh dari jam mulai shift resmi** (bukan dihitung selisih dari batas toleransi). |
| Implikasi Arsitektur | 1. Parameter `AttendanceGracePeriodMinutes` disimpan pada konfigurasi kebijakan HR (`HrdSchedulingSetting` / `HrdAttendanceSetting`).<br>2. Pegawai yang tap 07.07 pada shift 07.00 mendapat `LateMinutes = 0` dan `Status = Present`.<br>3. Pegawai yang tap 07.14 pada shift 07.00 mendapat `LateMinutes = 14` dan `Status = Late`.<br>4. Mencegah pergeseran de facto jam kerja operan klinis di unit rawat inap / IGD. |

#### `HRD-DEC-106` — Penanganan lupa tap / absensi tidak lengkap (*IncompletePunch*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-109` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/02-attendance.md` Bagian 7; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 07 |
| Ringkasan | Rekaman presensi yang hanya memiliki 1 tap (masuk saja atau pulang saja) diberi status harian sementara **`IncompletePunch`** (Belum Lengkap) dan jam kerja harian belum dihitung. Sistem memicu notifikasi pengingat ke ESS pegawai dan atasan langsung untuk mengajukan koreksi presensi. Bila pegawai mengajukan koreksi presensi (memasukkan jam riil dan alasan darurat) dan disetujui atasan, status bergeser menjadi **`Present`** dan jam kerja dihitung sah. Jika hingga penutupan periode payroll (*Period Close*) catatan tersebut tidak dikoreksi, sistem secara otomatis mengonversinya menjadi **`Absent` (Mangkir)** tanpa perhitungan jam kerja. |
| Implikasi Arsitektur | 1. Status `IncompletePunch` tercatat pada `HrdAttendanceDaily.Status`.<br>2. Scheduler harian mengirimkan pengingat ESS ke pegawai yang memiliki absensi tidak lengkap.<br>3. Guard penutupan periode (`CloseAttendancePeriod`) memeriksa dan mengeksekusi konversi otomatis sisa `IncompletePunch` menjadi `Absent` bila tidak ada permohonan koreksi yang disetujui.<br>4. Mencegah pembayaran jam kerja fiktif sekaligus memberi hak sanggah yang adil bagi staf medis darurat. |

#### `HRD-DEC-107` — Izin Pulang Cepat (*Early Leave Permission*) adalah izin administratif resmi (*non-deductible*), menutup `HRD-Q-47` dan `HRD-Q-110`

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-47`, `HRD-Q-110` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/08-early-leave-permission.md` Bagian 3.2; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 07 |
| Ringkasan | Izin Pulang Cepat (*Early Leave Permission*) ditetapkan sebagai **izin administratif resmi (*non-deductible*)**, yaitu **tidak memotong kuota saldo cuti tahunan** pegawai. Permohonan diajukan dengan mencantumkan alasan dan rencana jam keluar, serta wajib disetujui atasan langsung. Pegawai tetap wajib melakukan tap keluar nyata di mesin absensi. Jam kerja harian dihitung hingga waktu tap keluar riil (tidak ada jam kerja fiktif), dan pengecualian kehadiran `EarlyLeave` diberi status **`Waived/Approved`** sehingga tidak dianggap mangkir maupun pelanggaran disiplin. Cuti Per Jam (*Hourly Leave*) tetap dipertahankan sebagai fitur terpisah bila pegawai ingin menukar saldo cuti untuk keperluan pribadi. |
| Implikasi Arsitektur | 1. Menutup pertanyaan terbuka `HRD-Q-47` pada `flows/08-early-leave-permission.md`.<br>2. `EarlyLeavePermission` menjadi entitas transaksi perizinan kehadiran tersendiri, bukan bagian dari `WfpLeaveRequest`.<br>3. `RequestedEarlyLeaveAt` tersimpan saat pengajuan; `ActualCheckOutAt` tetap diambil dari `HrdAttendanceRawLog` (*immutable* per `HRD-DEC-029`).<br>4. Memastikan perawat/staf baru yang belum berhak atas saldo cuti tahunan tetap dapat memperoleh izin pulang darurat yang sah tanpa sanksi mangkir. |

#### `HRD-DEC-108` — Wewenang penutupan periode (*Period Close*) dan buka kembali darurat (*Controlled Reopen*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-111` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/02-attendance.md` Bagian 8 & 9; `roadmap/00-slice-roadmap.md` Bagian S-B1 |
| Ringkasan | Penutupan periode presensi bulanan (*Close Attendance Period*) dilakukan oleh HR Attendance Officer menjelang serah terima payroll. Sistem wajib memverifikasi dan **menolak penutupan periode** bila masih ada permohonan koreksi presensi berstatus `Pending Approval`. Seluruh sisa absensi tidak lengkap (`IncompletePunch`) otomatis dikonversi menjadi `Absent` (`HRD-DEC-106`). Setelah periode berstatus **`Closed`**, seluruh data kehadiran terkunci mutlak (*read-only*). Pembukaan kembali periode tertutup (*Controlled Reopen*) hanya dapat dilakukan oleh **HR Manager / Kepala Divisi SDM** dengan alasan audit wajib. Bila serah terima data ke payroll sudah pernah dieksekusi (`Executed`), aksi `Reopen` otomatis memicu pembatalan serah terima (`AttendancePayrollHandoff.Rollback`) untuk mencegah ketidaksinkronan data finansial. |
| Implikasi Arsitektur | 1. Endpoint `HttpPost("{id:guid}/close")` memeriksa query koreksi pending dan mengembalikan `409 Conflict` bila ditemukan.<br>2. Scheduler penutupan mengonversi sisa `IncompletePunch` menjadi `Absent`.<br>3. Endpoint `HttpPost("{id:guid}/reopen")` diamankan dengan wewenang permission manajerial `AttendancePeriod : Reopen` dan parameter `reason` wajib.<br>4. Memanggil `AttendancePayrollHandoffService.RollbackAsync` bila handoff sudah berstatus `Executed`. |

#### `HRD-DEC-109` — Presensi dinas luar, pelatihan rumah sakit, dan layanan home care (*OnDuty*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-112` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/02-attendance.md` Bagian 5 & 6; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 07 |
| Ringkasan | Staf rumah sakit yang ditugaskan berdinas di luar area fisik gedung rumah sakit (pendampingan ambulans rujukan, kurir sampel lab/BBLK, pelatihan wajib RS/KARS, atau layanan *home care*) diakui presensinya melalui mekanisme **Surat Tugas / Pengajuan Dinas Luar (*Official Duty Request*)**. Permohonan dapat diajukan sebelum penugasan (*pre-approved*) maupun pasca-tindakan darurat (*post-approved*) dan wajib disetujui atasan langsung. Sistem mencatat status kehadiran hari tersebut sebagai **`OnDuty`** (Dinas Luar) dan jam kerja dihitung sah sesuai durasi shift atau durasi surat tugas. Bila fitur mobile ESS aktif, staf dapat melampirkan titik koordinat GPS dan foto selfie bukti pelaksanaan tugas di lokasi. |
| Implikasi Arsitektur | 1. Entitas transaksi `HrdOfficialDutyRequest` menyimpan referensi nomor penugasan, kategori dinas luar, waktu mulai-selesai, koordinat GPS, foto bukti, dan status persetujuan.<br>2. Status `OnDuty` diakui setara hadir kerja (`Present`) dalam agregasi jam kerja bulanan untuk modul Payroll (10).<br>3. Mencegah status mangkir bagi tenaga medis yang bertugas darurat di luar rumah sakit dan memberikan kepastian bukti hukum untuk klaim perlindungan kerja BPJS Ketenagakerjaan. |

---

### 37.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-15` | Waktu operasional pencatatan log presensi menggunakan zona waktu lokal rumah sakit (WIB / GMT+7) sebagai acuan penyimpanan dan perhitungan shift | Menghindari pergeseran tanggal saat jam tengah malam | Perlu penyesuaian zona waktu bila rumah sakit membuka cabang di WITA/WIT |
| `HRD-ASM-16` | Parameter `AttendanceGracePeriodMinutes` memiliki nilai bawaan (default) 10 menit pada konfigurasi `HrdAttendanceSetting` / `HrdSchedulingSetting` | Angka toleransi wajar antrean mesin fingerprint di RS umum swasta | Bila RS menginginkan toleransi 15 menit, HR Admin tinggal mengubah setelan tanpa ubah kode |
| `HRD-ASM-17` | Periode presensi kehadiran berjalan bulanan dan cut-off penutupan disinkronkan dengan tanggal cut-off payroll (misal tanggal 25 atau akhir bulan) | Menjamin seluruh data jam kerja, lembur, dan absensi terekonsiliasi rapi sebelum payroll dihitung | Periode cut-off dapat diatur fleksibel per batch penutupan |
| `HRD-ASM-18` | Bukti fisik lampiran surat tugas atau koreksi presensi (foto/dokumen) disimpan menggunakan layanan lampiran dokumen terpusat (`HrdLifecycleAttachmentService` / Storage Service) | Memenuhi standar audit akreditasi KARS tanpa membebani tabel database operasional | Bila storage eksternal belum siap, bukti disimpan di sistem file lokal berproteksi |


---

## 38. Pass Wawancara 8 — Sub-Modul 08 Leave & Permission Management (Administrasi Cuti & Izin Pegawai Rumah Sakit — Slice `S-B2`)

Dibuka 4 November 2026 sesudah perencanaan delivery Sub-Modul 07 (`S-B1`) disetujui pengguna. Fokus pass ini adalah penguncian aturan bisnis hak cuti, pembentukan saldo buku besar (*balance ledger*), mitigasi risiko kekosongan tenaga medis unit 24/7 (*safe staffing coverage warning*), prosedur perizinan sakit dan perlindungan privasi medis staf, pemanggilan kembali dinas darurat (*leave recall*), penanganan cuti menggantung saat cut-off payroll, serta penutupan celah audit pembalikan status cuti lampau (`HRD-Q-35`).

### 38.1 Batasan Ruang Lingkup (Scope Boundary)

> **Batas Scope:** Mengelola hak dan saldo cuti pegawai berbasis buku besar (*balance ledger*), permohonan cuti dan izin mandiri (ESS), validasi kecukupan tenaga pelayanan unit 24/7 (*coverage warning*), persetujuan berjenjang atasan, pemotongan dan pengembalian saldo otomatis, alur pembatalan (*cancellation*) dan pemanggilan darurat (*recall*), serta rekonsiliasi akhir sebelum penyerahan data bersih ke modul Payroll.

| Di Dalam Scope (In-Scope) | Di Luar Scope (Out-of-Scope) |
| :--- | :--- |
| 1. Master jenis cuti dan izin (Tahunan, Melahirkan, Ibadah, Cuti Bersama, Khusus/Menikah/Duka Cita, Sakit). | 1. Izin Pulang Cepat jam kerja (*Early Leave Permission*) — milik Sub-modul 07 Attendance (`HRD-DEC-107`, *non-deductible*). |
| 2. Pembentukan hak (*entitlement*) dan akrual saldo cuti berbasis buku besar transaksi (*ledger*). | 2. Surat tugas penugasan dinas luar rumah sakit (*Official Duty*) — milik Sub-modul 07 Attendance (`HRD-DEC-109`). |
| 3. Formulir pengajuan cuti mandiri pegawai via ESS (rentang tanggal, setengah hari/half-day, berkas lampiran). | 3. Pengaturan lembur SPKL dan insentif panggil siaga (*call-out fee*) — milik Sub-modul 09 Overtime. |
| 4. Alur persetujuan atasan dengan indikator peringatan kuota ketersediaan staf (*Safe Staffing Coverage Warning*). | 4. Perhitungan nominal rupiah gaji pokok, denda, atau tunjangan kompensasi cuti — milik Sub-modul 10 Payroll. |
| 5. Integrasi pemotongan dan penyelesaian saldo pada jadwal dinas (`S-B4`) dan presensi harian (`S-B1`). | 5. Penataan jadwal shift pengganti untuk perawat yang sedang cuti — milik Sub-modul 06 Scheduling (`S-B4` Ganti Petugas). |
| 6. Alur pembatalan cuti disetujui (*Leave Cancellation*) dan pemulihan saldo otomatis (*CancellationRestore*). | 6. Rekam medis lengkap / diagnosa riil penyakit staf pada surat sakit — milik Sub-modul 18 K3RS (kerahasiaan medis staf). |
| 7. Prosedur pemanggilan kembali pegawai saat darurat RS (*Leave Recall*) dan pemulihan sisa hari cuti. | |
| 8. Rekonsiliasi akhir cuti dan penguncian periode (*Period Close*) sebelum cut-off penggajian bulanan. | |

---

### 38.2 Keputusan Bisnis yang Disetujui

#### `HRD-DEC-110` — Pembentukan Saldo Hak Cuti Tahunan (12 Hari) & Kebijakan Carry-Forward Maksimal 6 Hari hingga 30 Juni

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-113`; menutup bagian cuti tahunan dari `HRD-Q-06` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | PP 35/2021; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 08 |
| Ringkasan | Hak cuti tahunan diberikan sejumlah **12 hari kerja per tahun kalender** (dihitung prorata bagi pegawai baru pada tahun pertama dinas). Pada akhir tahun (31 Desember), sisa saldo cuti tahun berjalan dapat dibawa (*carry-forward*) ke tahun berikutnya **maksimal 6 hari kerja**, dengan batas kedaluwarsa pemakaian hingga **30 Juni tahun berikutnya**. Setelah tanggal 30 Juni, seluruh sisa cuti bawaan yang belum terpakai otomatis hangus (*forfeited*). Seluruh mutasi saldo dicatat secara transparan dalam buku besar transaksi (*balance ledger*). |
| Implikasi Arsitektur | 1. Mutasi saldo dicatat via `TrxLeaveBalanceLedger` dengan jenis transaksi: `Entitlement`, `CarryForward`, `Forfeiture`.<br>2. Scheduler otomatis akhir tahun (31 Des): menghitung sisa saldo, membatasi max 6 hari carry-forward, dan mencatat sisa hangus.<br>3. Scheduler otomatis tengah tahun (30 Jun): memeriksa sisa kuota carry-forward dan memposting transaksi `Forfeited` bila tidak digunakan.<br>4. Mencegah penumpukan utang cuti jangka panjang yang membebani rotasi tenaga medis di unit 24/7. |

#### `HRD-DEC-111` — Perlindungan Ketersediaan Tenaga Pelayanan Unit 24/7 (*Safe Staffing Coverage Warning*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-114` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | KMK 1596/2024 (Standar Akreditasi RS); `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 08 |
| Ringkasan | Saat staf klinis (perawat, bidan, radiografer, analis) mengajukan cuti, sistem memvalidasi ketersediaan staf (*staffing coverage*) unit pada tanggal yang diajukan terhadap standar rasio ketenagaan. Bila permohonan tersebut menyebabkan jumlah staf yang bertugas berada di bawah batas aman pelayanan, sistem memunculkan **Peringatan Kuota Layanan (*Coverage Warning*)** pada kotak masuk persetujuan (*Approval Inbox*) Kepala Unit beserta rincian jumlah staf dinas. Kepala Unit tetap diberi hak menyetujui (*Approve with Mitigation*) jika telah mengatur staf pengganti/roster cadangan, atau meminta revisi (*NeedRevision*) demi keselamatan pasien (*patient safety*). |
| Implikasi Arsitektur | 1. Integrasi query baca ke jadwal dinas `S-B4` (`INT-HR-36` / `INT-HR-45`).<br>2. Peringatan bersifat *informational / advisory* pada UI persetujuan, tidak memblokir keras form pengajuan pegawai di ESS.<br>3. Audit trail persetujuan mencatat flag `ApprovedWithCoverageWarning = true` dan catatan mitigasi operasional Kepala Unit.<br>4. Melindungi kesinambungan pelayanan rawat inap/IGD tanpa menghilangkan diskresi klinis Kepala Ruangan. |

#### `HRD-DEC-112` — Tata Kelola Cuti Sakit & Verifikasi Surat Keterangan Sakit Dokter (Privasi Medis Staf)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-115`; menutup bagian cuti sakit dari `HRD-Q-06` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | UU Kesehatan 17/2023; PP 35/2021; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 08 |
| Ringkasan | Izin sakit 1 hari kerja dapat dilaporkan mandiri melalui ESS dengan melampirkan surat pernyataan mandiri; namun cuti sakit **2 hari kerja berturut-turut atau lebih wajib mengunggah berkas Surat Keterangan Sakit resmi dokter** berizin (SIP) dan berstempel faskes sah. Dokumen surat sakit hanya memuat lama anjuran istirahat dan identitas dokter pemeriksa, **tanpa mewajibkan diagnosa penyakit klinis staf ditampilkan kepada atasan langsung** (menjaga privasi staf & kepatuhan K3RS). |
| Implikasi Arsitektur | 1. Validasi `VR-LEV-06`: Cuti sakit >= 2 hari menolak submit permohonan tanpa unggah berkas surat dokter.<br>2. Atasan langsung pada kotak masuk persetujuan hanya melihat status verifikasi lampiran (`Verified`), tanggal mulai-selesai istirahat, dan nama faskes/dokter pemeriksa, bukan kode ICD-10 atau diagnosa medis detail.<br>3. Verifikasi keabsahan dokumen medis dilakukan oleh Tim HR Admin / K3RS.<br>4. Memenuhi standar perlindungan data pribadi medis pasien/staf (UU PDP 27/2022). |

#### `HRD-DEC-113` — Alur Pemanggilan Kembali Dinas Darurat (*Leave Recall*) & Pemulihan Hak Saldo Otomatis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-116`, `HRD-Q-36` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/03-leave.md` Bagian 8 & 9.1; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 08 |
| Ringkasan | Pemanggilan kembali pegawai yang sedang menjalani cuti (*Leave Recall*) saat situasi darurat rumah sakit (KLB, bencana alam, lonjakan pasien kritis) hanya dapat diinisiasi oleh Kepala Unit dan wajib memperoleh **persetujuan administratif HR Manager** di sistem. Begitu permohonan disetujui, sistem secara otomatis mengembalikan (*restore*) sisa hari cuti yang belum dijalani kembali ke saldo hak cuti pegawai pada buku besar (*balance ledger*), serta memperbarui status jadwal dinas di Sub-modul 06 menjadi siap bertugas (*Scheduled*) tanpa penalti presensi. |
| Implikasi Arsitektur | 1. Workflow recall berjenjang: `RequestedByHeadUnit` -> `ApprovedByHrManager` -> `Executed`.<br>2. Transaksi buku besar otomatis: memposting transaksi `RecallRestore` dengan nominal hari cuti yang batal dinikmati.<br>3. Integrasi event ke Penjadwalan 06 (`INT-HR-46`) untuk memulihkan penugasan shift kerja staf.<br>4. Menutup `HRD-Q-36`: Menegaskan `ApprovedByHrManager` adalah gerbang eksekusi sah alur recall. |

#### `HRD-DEC-114` — Penanganan Permohonan Cuti Menggantung saat Cut-off Payroll (Rekonsiliasi Retrospektif)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-117` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/03-leave.md` Bagian 5 & 10; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 08 |
| Ringkasan | Permohonan cuti yang masih berstatus `WaitingApproval` saat penutupan periode payroll bulanan **tidak memotong hak gaji pegawai** pada periode berjalan (status kehadiran sementara ditandai dalam peninjauan). Jika permohonan tersebut baru disetujui setelah tanggal cut-off payroll, sistem melakukan **penyesuaian rekonsiliasi retrospektif (*retrospective balance & attendance adjustment*)** pada periode penggajian bulan berikutnya secara transparan. |
| Implikasi Arsitektur | 1. Penutupan periode cuti menghasilkan snapshot final yang terkunci (*read-only*) bagi modul Payroll.<br>2. Cuti yang disetujui pasca-cut-off ditandai flag `PendingPayrollReconciliation = true`.<br>3. Handoff payroll bulan berikutnya otomatis menyertakan rekonsiliasi penyesuaian atas cuti lampau yang disetujui terlambat.<br>4. Melindungi penghasilan pegawai agar tidak terpotong sepihak akibat keterlambatan respon approval atasan. |

#### `HRD-DEC-115` — Penguncian Immutabilitas Cuti Selesai & Penutupan Celah /reverse (`HRD-Q-35`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-118`, `HRD-Q-35` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `flows/03-leave.md` Bagian 9.1 (`HRD-Q-35`); `00-interview-decisions.md` Bagian 20 |
| Ringkasan | Seluruh permohonan cuti yang telah selesai dijalani (*status: Completed*) dan telah ditutup dalam periode rekonsiliasi payroll **dikunci mutlak (*Immutable*)** dan dilarang dibalik melalui endpoint pembatalan biasa `POST /{leaveRequestId}/reverse` (menutup temuan audit celah keamanan `HRD-Q-35`). Jika terdapat kekeliruan data cuti historis masa lampau, koreksi saldo **hanya boleh dilakukan melalui transaksi penyesuaian saldo resmi (*Leave Balance Adjustment*) oleh HR Manager** dengan kewajiban mencantumkan nomor dokumen audit dan alasan tertulis. |
| Implikasi Arsitektur | 1. Penambahan guard status pada `LeaveExecutionProcessorService.ReverseAsync`: menolak jika `Status == Completed` atau periode payroll telah `Closed` (HTTP 409 Conflict).<br>2. Menghilangkan risiko manipulasi data historis absensi dan menjaga konsistensi keuangan penggajian.<br>3. Satu-satunya jalur koreksi saldo adalah melalui `LeaveAdjustmentController` berotorisasi HR Manager dengan audit trail lengkap. |

---

### 38.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-19` | Cuti bersama pemerintah otomatis mengurangi saldo cuti tahunan pegawai, kecuali ditentukan lain oleh SK Direksi RS | Standar aturan ketenagakerjaan dan SKB 3 Menteri | Pengurangan otomatis dapat dimatikan pada konfigurasi jenis cuti bersama bila RS menganggapnya libur tambahan |
| `HRD-ASM-20` | Cuti setengah hari (*Half-Day Leave*) bernilai pemotongan 0.5 hari kerja pada buku besar (*ledger*) dan hanya berlaku untuk jenis Cuti Tahunan | Lazim di rumah sakit untuk staf shift administratif | Bila jenis cuti lain diizinkan setengah hari, validasi model tinggal diperluas |
| `HRD-ASM-21` | Pembatalan cuti sebelum tanggal mulai berjalan (*Pre-Leave Cancellation*) dapat diajukan mandiri oleh pegawai dan disetujui atasan langsung, mengembalikan saldo 100% | Prosedur wajar pembatalan rencana cuti staf sebelum terlaksana | Saldo dipulihkan otomatis ke ledger tanpa perlu intervensi HRD |
| `HRD-ASM-22` | Batas maksimal pengajuan cuti tahunan berurutan tanpa persetujuan khusus Direktur RS adalah 12 hari kerja berturut-turut untuk menjaga stabilitas dinas unit | Menjaga rotasi tenaga dan ketersediaan tenaga medis rawat inap | Cuti panjang > 12 hari memerlukan eskalasi persetujuan ke Direksi RS |


---

## 39. Pass Wawancara 9: Sub-modul 09 Overtime Management (Administrasi Lembur Pegawai Rumah Sakit, Slice `S-B3`)

Pass wawancara ini dibuka pada **4 November 2026** untuk Sub-modul **09. Overtime Management (Administrasi Lembur Pegawai Rumah Sakit, Slice `S-B3`)**, melanjutkan penyelesaian perencanaan Sub-modul 08 Leave & Permission Management (`S-B2`). Tujuan pass ini adalah menegaskan batas scope administrasi lembur rumah sakit, memetakan existing capability `HRD-CAP-08` (9 controller, 78 endpoint pada `OvertimeManagement`), mengunci keputusan bisnis kritis tata kelola lembur terencana vs darurat cito, batasan jam lembur regulasi PP 35/2021, integrasi verifikasi kehadiran biometrik, bentuk kompensasi finansial vs libur pengganti (CTO), serta mekanisme rekonsiliasi ke modul Payroll.

### 39.1 Batas Scope Sub-modul 09 (`S-B3`)

- **Nama Modul / Sub-Modul:** `09. Overtime Management (Administrasi Lembur Pegawai Rumah Sakit — Slice S-B3)`
- **Satu Kalimat Batas Scope:** Mengelola siklus lengkap administrasi lembur pegawai rumah sakit mulai dari pengajuan Surat Perintah Kerja Lembur (SPKL) terencana pra-dinas dan klaim lembur darurat medis cito pasca-dinas, verifikasi silang durasi lembur terhadap kehadiran biometrik aktual, penegakan batas maksimal jam lembur (PP 35/2021), pemilihan bentuk kompensasi (uang lembur vs Compensatory Time Off), hingga rekonsiliasi bulanan dan serah terima data lembur siap bayar ke modul Payroll.
- **Di Dalam Scope (In-Scope):**
  1. **SPKL Pra-Dinas (*Planned Pre-Approval Overtime*):** Pengajuan dan persetujuan lembur terencana oleh atasan langsung (Kepala Ruangan/Instalasi) minimal H-1 sebelum pekerjaan dinas lembur dilaksanakan.
  2. **Klaim Lembur Darurat Medis (*Post-Claim Cito Overtime*):** Pelaporan lembur darurat pasca-dinas untuk tindakan medis mendesak (tindakan cito bedah OK, resusitasi IGD, lonjakan pasien kritis ICU, atau respon bencana) maksimal diajukan H+1 hari kerja dengan kewajiban mencantumkan nomor rekam medis / nomor insiden darurat dan verifikasi atasan langsung.
  3. **Verifikasi Silang Kehadiran Biometrik (*Cross-Validation Sub-modul 07 Attendance*):** Pencocokan durasi klaim lembur terhadap rekaman fisik tap mesin presensi biometrik aktual dengan formula durasi sah terkecil: `payable_hours = min(spkl_claimed_hours, biometric_excess_hours)`. Penanganan anomali lupa tap biometrik melalui status *Flagged Discrepancy* dan verifikasi manual HR Admin berdasar bukti logbook dinas.
  4. **Penegakan Batas Maksimal Lembur Ketenagakerjaan (PP 35/2021):** Penegakan kuota lembur baku maksimal 4 jam per hari dan 18 jam per minggu kerja reguler (*hard block* sistem terhadap pengajuan yang melanggar kuota), kecuali kategori 'Darurat Penyelamatan Nyawa Pasien (*Life-Saving Emergency*)' dengan otorisasi eskalasi Direktur Pelayanan Medik dan mitigasi risiko kelelahan nakes (*fatigue risk*).
  5. **Bentuk Kompensasi Lembur (Finansial vs Compensatory Time Off / CTO):** Pemilihan kompensasi uang lembur finansial (pengali 1.5x jam pertama, 2x jam berikutnya, dan pengali hari libur resmi) atau konversi menjadi Cuti/Izin Pengganti (*Compensatory Time Off / CTO*) yang dikreditkan ke buku besar saldo cuti Sub-modul 08 (`TrxLeaveBalanceLedger`), berlaku 3 bulan, serta penegakan ketentuan bebas lembur (*overtime exempt*) untuk pejabat manajerial/struktural.
  6. **Alur Persetujuan Bertingkat & Pencegahan Self-Approval:** Alur dua tahap: Persetujuan Operasional Kepala Ruangan/Unit dan Verifikasi Administratif Tim HR Admin. Larangan keras bagi atasan menyetujui formulir lemburnya sendiri (*anti-self-approval / Separation of Duties*), di mana lembur Kepala Ruangan wajib dieskalasi ke Kepala Instalasi / Wadir terkait.
  7. **Periode Cut-Off, Rekonsiliasi, dan Serah Terima Payroll:** Penguncian data lembur terverifikasi bulanan (*Immutable snapshot*) pada tanggal cut-off (misal tgl 20) untuk diserahterimakan ke Sub-modul 10 Payroll. Penanganan lembur yang masih pending saat cut-off melalui rekonsiliasi retrospektif pada periode penggajian bulan berikutnya.
- **Di Luar Scope (Out-of-Scope):**
  1. Perhitungan nominal rupiah gaji kotor/bersih bulanan, pembuatan slip gaji, pemotongan PPh 21, dan transfer perbankan (milik Sub-modul 10 Payroll).
  2. Perekaman log mentah mesin biometrik (fingerprint/face recognition), toleransi keterlambatan jam kerja reguler, dan deteksi deviasi GPS (milik Sub-modul 07 Attendance Management).
  3. Pembentukan jadwal dinas master roster shift bulanan (milik Sub-modul 06 Scheduling Management).
  4. Saldo dan pengajuan cuti tahunan reguler, cuti besar, atau izin sakit staf (milik Sub-modul 08 Leave & Permission Management; Sub-modul 09 hanya mengkreditkan saldo CTO).
  5. Kredensial klinis dan surat izin praktik tenaga medis (milik Sub-modul 12 Credentialing Management).

---

### 39.2 Keputusan Wawancara Bisnis (`HRD-DEC-116` s.d. `HRD-DEC-121`)

#### `HRD-DEC-116` — Tata Kelola SPKL Dual-Mode: Pra-Dinas Terencana (H-1) & Pasca-Dinas Darurat Medis Cito (H+1)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-119` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 09; Standar Pelayanan Rumah Sakit (KARS/JCI) |
| Ringkasan | Sistem menerapkan **Dual-Mode SPKL** yang membedakan lembur terencana dan darurat medis: (1) **Lembur Terencana (*Planned Overtime*):** Wajib diajukan secara pra-dinas minimal H-1 sebelum dinas dimulai oleh staf atau Kepala Ruangan dan disetujui atasan sebelum pelaksanaan kerja; (2) **Lembur Darurat Medis (*Post-Claim Cito Overtime*):** Untuk kondisi darurat penyelamatan nyawa (operasi cito yang molor, resusitasi IGD, lonjakan darurat ICU, bencana massal), keselamatan pasien diutamakan di atas administrasi; staf/unit diizinkan melaporkan klaim lembur secara pasca-dinas maksimal H+1 hari kerja dengan kewajiban mencantumkan nomor rekam medis / nomor insiden darurat, uraian tindakan klinis, dan persetujuan atasan langsung. |
| Implikasi Arsitektur | 1. Model `TrxOvertimePlan` dan `TrxOvertimeRealization` memuat kolom `OvertimeCategory` (`Planned`, `EmergencyCito`).<br>2. Validasi `VR-OT-01`: Jika `OvertimeCategory == Planned`, `PlanStartTime` harus > `CreatedAt` (pra-dinas).<br>3. Validasi `VR-OT-02`: Jika `OvertimeCategory == EmergencyCito`, wajib mengisi `EmergencyClinicalReferenceNo` (No RM / Insiden) dan pengajuan ditolak jika melebihi batas waktu H+1 kerja (`SubmissionDeadlinePassed`).<br>4. Mendukung kepatuhan akreditasi rumah sakit tanpa menghambat tindakan medis darurat. |

#### `HRD-DEC-117` — Batas Maksimal Jam Lembur Regulasi PP 35/2021 & Eskalasi Darurat Klinis Direktur

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-120`, `HRD-Q-106` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | Peraturan Pemerintah (PP) No. 35 Tahun 2021 Pasal 26; UU Kesehatan No. 17 Tahun 2023 |
| Ringkasan | Sistem secara baku menegakkan batasan kuota lembur ketenagakerjaan: **maksimal 4 jam per hari dan maksimal 18 jam per minggu kerja reguler**. Pengajuan lembur biasa yang melanggar ambang batas ini otomatis ditolak (*hard-blocked*) oleh sistem demi melindungi kesehatan kerja nakes (*fatigue risk prevention*). **Pengecualian khusus darurat klinis:** Hanya klaim berkategori 'Darurat Penyelamatan Nyawa Pasien (*Life-Saving Emergency*)' yang diizinkan melampaui batas tersebut, dengan syarat mutlak memperoleh otorisasi eskalasi tingkat tinggi dari **Direktur Pelayanan Medik / HR Director** di sistem serta kewajiban istirahat pengganti minimal sebelum shift berikutnya. |
| Implikasi Arsitektur | 1. Service `OvertimeQuotaEnforcementGuard` memvalidasi akumulasi jam lembur harian dan mingguan per staf aktif.<br>2. Validasi `VR-OT-04`: Menolak submit jika `DailyHours > 4` atau `WeeklyHours > 18` pada lembur terencana reguler.<br>3. Workflow eskalasi darurat `TrxOvertimeRequestApproval`: menambahkan simpul persetujuan khusus `MedicalDirector` jika kuota PP 35 terlampaui pada status cito.<br>4. Menutup `HRD-Q-106`: Memberikan kepastian regulasi PP 35/2021 dalam sistem shift dan lembur rumah sakit. |

#### `HRD-DEC-118` — Pilihan Kompensasi Uang Lembur Finansial vs Libur Pengganti (CTO) & Pengecualian Manajerial

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-121` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | PP 35/2021 Pasal 27–29; `Buku_Panduan_Sistem_Modul_HRD_Quilvian_V2_.md` Bagian 09; Model `TrxCompensatoryTimeOff` |
| Ringkasan | Rumah sakit menyediakan dua bentuk kompensasi atas jam lembur yang sah: (1) **Uang Lembur Finansial (*Overtime Pay*):** Dihitung berjenjang sesuai rumus baku ketenagakerjaan (1.5x upah sejam untuk jam pertama, 2x untuk jam kedua dan seterusnya, serta pengali khusus hari libur resmi) dan diteruskan ke modul Payroll; (2) **Kompensasi Cuti Pengganti (*Compensatory Time Off / CTO*):** Staf pelaksana dapat memilih kompensasi berupa saldo hak libur pengganti (1 jam lembur = 1 jam CTO, atau 8 jam lembur = 1 hari CTO) yang otomatis dikreditkan ke buku besar saldo cuti Sub-modul 08 (`TrxLeaveBalanceLedger`). Hak saldo CTO memiliki masa kedaluwarsa 3 bulan sejak tanggal terbit dan tidak dapat diuangkan bila hangus. **Pengecualian Manajerial (*Overtime Exempt*):** Pejabat struktural/manajerial (Kepala Bidang, Manajer, Direksi) tidak berhak atas kompensasi uang lembur finansial sesuai regulasi ketenagakerjaan. |
| Implikasi Arsitektur | 1. Pegawai menentukan `CompensationType` (`FinancialPayout`, `CompensatoryTimeOff`) pada permohonan SPKL.<br>2. Integrasi `INT-HR-49`: Saat SPKL disetujui, jika `CompensationType == CompensatoryTimeOff`, sistem memposting mutasi kredit ke `TrxLeaveBalanceLedger` Sub-modul 08 dengan `LeaveTypeCode = 'CTO'` dan tanggal kedaluwarsa H+90 hari.<br>3. Validasi `VR-OT-05`: Jabatan berkategori `JobLevel >= Manager` secara otomatis ditandai `IsOvertimeExempt = true` dan diblokir dari kompensasi finansial.<br>4. Menghindarkan rumah sakit dari sengketa ketenagakerjaan dan memberikan fleksibilitas operasional bagi staf shift. |

#### `HRD-DEC-119` — Verifikasi Durasi Lembur Berbasis Nilai Terkecil (*Min-Duration Rule*) terhadap Mesin Presensi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-122` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | Integrasi Sub-modul 07 Attendance; `Areas/Corporate/HumanResource/OvertimeManagement/Controllers/OvertimeVerificationController.cs` |
| Ringkasan | Untuk mencegah lembur fiktif dan ketidaksesuaian data, sistem menerapkan **Aturan Nilai Terkecil (*Min-Duration Rule*)**: durasi jam lembur yang dapat dibayarkan/diakui dihitung secara otomatis dari nilai terkecil antara estimasi form SPKL dan selisih kelebihan jam fisik aktual pada mesin presensi biometrik (`payable_hours = min(spkl_claimed_hours, biometric_excess_hours)`). Jika pegawai lupa tap biometrik atau terjadi deviasi > 30 menit antara SPKL dan tap mesin, sistem menandai klaim tersebut sebagai **Discrepancy Flag**; klaim ditahan dari payroll hingga HR Admin melakukan verifikasi manual dengan kewajiban melampirkan logbook dinas ruangan yang ditandatangani Kepala Ruangan. |
| Implikasi Arsitektur | 1. Service `OvertimeBiometricVerificationService` melakukan kueri ke `TrxAttendanceDailySummary` Sub-modul 07 untuk membaca jam check-in/check-out aktual.<br>2. Perhitungan otomatis `VerifiedPayableMinutes = Math.Min(ClaimedMinutes, BiometricExcessMinutes)`.<br>3. Field `VerificationStatus`: `AutoVerified`, `FlaggedDiscrepancy`, `ManuallyAdjusted`, `RejectedDiscrepancy`.<br>4. Transparansi penuh audit keuangan dan pencegahan kebocoran anggaran operasional rumah sakit. |

#### `HRD-DEC-120` — Alur Persetujuan Dua Tahap & Pemblokiran Mutlak Persetujuan Lembur Sendiri (*Anti-Self-Approval*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-123` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | Tata Kelola Rumah Sakit yang Baik (Good Corporate Governance); Matriks Otorisasi Keuangan |
| Ringkasan | Setiap pengajuan SPKL wajib melewati **Alur Persetujuan Bertingkat Dua Tahap**: (1) **Persetujuan Operasional (Tahap 1):** Dilakukan oleh Kepala Ruangan / Kepala Unit kerja untuk memvalidasi kebutuhan riil operasional pelayanan; (2) **Verifikasi Administratif & Anggaran (Tahap 2):** Dilakukan oleh HR Officer / HR Admin untuk memastikan kepatuhan kuota PP 35/2021 dan kelengkapan bukti presensi sebelum data diserahkan ke Payroll. **Pencegahan Self-Approval (*Separation of Duties*):** Sistem memblokir secara mutlak atasan menyetujui pengajuan lemburnya sendiri (`ApproverUserId != EmployeeUserId`). Jika Kepala Ruangan/Kepala Unit yang menjalankan lembur, SPKL wajib dialihkan dan disetujui oleh atasan hierarkis di atasnya (Kepala Seksi / Kepala Instalasi / Wadir). |
| Implikasi Arsitektur | 1. Validasi `VR-OT-03`: Tolak eksekusi approval jika `ApproverId == RequestEmployeeId` (HTTP 403 Forbidden).<br>2. Engine hierarki organisasi `ReportingLineResolver` menentukan approver pengganti untuk level struktural.<br>3. Dua status bertahap: `WaitingUnitApproval` -> `WaitingHrVerification` -> `ApprovedForPayroll`.<br>4. Menghilangkan potensi fraud lembur oleh pejabat struktural unit pelayanan. |

#### `HRD-DEC-121` — Penutupan Periode Lembur Bulanan, Immutabilitas Snapshot, & Rekonsiliasi Retrospektif ke Payroll

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-124`, `HRD-DEC-114` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 4 November 2026 |
| Evidence | Siklus Penggajian Bulanan Rumah Sakit; Kontrak Serah Terima `OvertimePayrollHandoffController` |
| Ringkasan | Pada tanggal penutupan lembur bulanan (*overtime cut-off*, misal tanggal 20 setiap bulan), sistem mengunci seluruh SPKL yang telah disetujui menjadi **Snapshot Final yang Tidak Dapat Diubah (*Immutable Final Snapshot*)** dan menerbitkannya sebagai berkas serah terima ke Sub-modul 10 Payroll. **Penanganan SPKL Menggantung / Pending:** Pengajuan lembur yang belum selesai disetujui hingga tanggal cut-off **tidak dibatalkan**, melainkan ditandai status `PendingNextReconciliation`; ketika disetujui kemudian hari, jam lembur tersebut otomatis diperhitungkan sebagai **penyesuaian rekonsiliasi retrospektif (*retrospective payroll reconciliation*)** pada periode payroll bulan berikutnya, identik dengan prinsip pada `HRD-DEC-114`. |
| Implikasi Arsitektur | 1. Entitas `TrxOvertimePeriod` dengan status: `Open`, `CutoffLocked`, `Reconciled`, `Closed`.<br>2. Endpoint `POST /periods/{periodId}/lock-and-handoff` menghasilkan rekonsiliasi immutable.<br>3. SPKL yang disetujui terlambat otomatis mendapatkan flag `IsRetrospectiveAdjustment = true` dan ditautkan ke periode penggajian berjalan berikutnya.<br>4. Melindungi hak kompensasi pegawai tanpa mengacaukan jadwal pembayaran gaji bulanan rumah sakit. |

---

### 39.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-23` | Satuan pembulatan durasi lembur adalah kelipatan 30 menit ke bawah (*30-minute floor interval*); durasi di bawah 30 menit tidak dihitung kompensasi lembur | Mencegah klaim remeh dan sesuai praktik wajar administrasi lembur | Jika RS menerapkan pembulatan 15 menit atau menit eksak, formula pembulatan tinggal diubah pada parameter konfigurasi `OvertimeRoundingMinutes` |
| `HRD-ASM-24` | Staf dokter/nakes dengan penugasan jaga on-call medis (Sub-modul 06) yang dipanggil darurat ke RS otomatis mengaktifkan status klaim lembur pasca-dinas cito sejak jam mulai dinas fisik di RS | Beban kerja fisik tambahan di luar jam siaga on-call pasif | Jadwal on-call dan lembur diselaraskan melalui integrasi event Sub-modul 06 |
| `HRD-ASM-25` | Saldo Compensatory Time Off (CTO) yang tidak digunakan dalam masa berlaku 3 bulan (90 hari kalender) hangus secara otomatis tanpa kompensasi uang tunai, kecuali ada persetujuan tertulis penundaan dari HR Director | Mencegah penumpukan utang hari libur yang membahayakan staffing ruangan | Masa kedaluwarsa CTO dapat disesuaikan pada master konfigurasi jenis izin/cuti RS |
| `HRD-ASM-26` | Penugasan lembur kelompok (*team overtime*) diinisiasi oleh Kepala Ruangan dengan satu nomor SPKL induk dan daftar anggota staf pelaksana (*multi-employee detail*) | Efisiensi administrasi saat penanganan darurat yang melibatkan satu tim medis utuh (tim bedah, tim IGD) | Setiap anggota tim tetap memiliki tracking verifikasi presensi biometrik individual |

---

## 40. Pass Wawancara 10 — Sub-modul 10 Payroll Processing & Handoff (Penggajian Pegawai Rumah Sakit, Slice `S-B5`)

Pass ini dibuka 5 November 2026 untuk mengunci seluruh aturan bisnis, formula pendapatan/potongan, tata kelola kontrol variansi, pemisahan peran (*Segregation of Duties*), protokol serah terima ke Keuangan (*Finance Handoff*), serta keamanan slip gaji mandiri pada Sub-modul 10 (Penggajian Pegawai Rumah Sakit).

### 40.1 Batasan Scope & Tanggung Jawab Modul (`HRD-DEC-009`)

* **Di Dalam Scope:**
  1. Pembukaan dan pengelolaan siklus periode penggajian bulanan (`PayrollPeriod` & `TrxPayrollRun`).
  2. Penyerapan masukan terverifikasi dari Sub-07 (Presensi & potongan keterlambatan/mangkir), Sub-08 (Cuti tak berbayar / unearned leave), dan Sub-09 (Uang lembur terverifikasi & rapel retrospektif).
  3. Formula kalkulasi penghasilan tetap, penghasilan variabel, potongan wajib ketenagakerjaan (BPJS Kesehatan & Ketenagakerjaan), potongan pajak PPh 21 skema TER (PMK 168/2023), dan potongan internal kasbon/koperasi.
  4. Deteksi otomatis variansi gaji anomali ($\ge 20\%$ deviasi gaji bersih atau nominal $\ge$ Rp 2.000.000 dibanding bulan lalu).
  5. Workflow otorisasi 3-jenjang dengan pemisahan peran ketat (*Segregation of Duties*): Payroll Officer (Kalkulasi) $	o$ HR Manager (Review) $	o$ Direktur SDM / Keuangan (Otorisasi Final).
  6. Pembentukan paket berkas serah terima terkunci (*Immutable Handoff Package*) dengan protokol penolakan/rollback terkendali oleh Finance.
  7. Distribusi slip gaji digital mandiri (ESS) terjadwal dengan perlindungan autentikasi sekunder (PIN/Password).

* **Di Luar Scope (Dikelola Departemen/Modul Lain):**
  1. Eksekusi transfer perbankan/disbursement dana gaji pegawai (Milik Departemen Finance / Treasury).
  2. Pembuatan ayat jurnal akuntansi dan posting ke Buku Besar Umum (GL) (Milik Modul Finance & Accounting).
  3. Penyetoran fisik kas negara untuk PPh 21 dan BPJS (Milik Departemen Finance / Perpajakan).
  4. Perhitungan jasa medis dokter spesialis berbasis tindakan klaim RCM (Milik Modul Billing / Remunerasi Medis Terpisah).

---

### 40.2 Keputusan Bisnis yang Disepakati (`HRD-DEC-122` s.d. `HRD-DEC-127`)

#### `HRD-DEC-122` — Penguncian Otomatis Prasyarat Masukan Waktu Kerja (*Strict Precondition Gate*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-125` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Siklus Penutupan Waktu Kerja RS; `flows/10-payroll-processing-handoff.md` Bagian 4 & 5 |
| Ringkasan | Siklus perhitungan gaji (*Payroll Run*) hanya dapat memproses data masukan dari periode kehadiran harian (Sub-07), cuti pegawai (Sub-08), dan lembur (Sub-09) yang statusnya telah resmi ditutup dan dikunci (*Closed / Reconciled* per batas cut-off tanggal 20). Sistem menolak secara mutlak memulai kalkulasi gaji jika masih ditemukan transaksi berstatus *Draft*, *Submitted*, atau *WaitingApproval* pada periode terkait, serta menampilkan daftar transaksi gantung yang harus diselesaikan terlebih dahulu oleh kepala unit/atasan kerja. Transaksi yang belum selesai hingga batas cut-off ditandai untuk penyesuaian retrospektif pada periode bulan berikutnya sesuai `HRD-DEC-114` dan `HRD-DEC-121`. |
| Implikasi Arsitektur | 1. Service `PayrollInputPreconditionGuard` memverifikasi status periode Sub-07, Sub-08, dan Sub-09 sebelum membuat snapshot masukan.<br>2. Validasi `VR-PAY-01`: Menolak `POST /payroll-runs/initialize` jika ada input berstatus pending dengan respon HTTP 422 Unprocessable Entity dan rincian transaksi gantung.<br>3. Snapshot `TrxPayrollAttendanceInput`, `TrxPayrollOvertimeInput`, dan `TrxPayrollVariableInput` bersifat atomik dan idempoten.<br>4. Menjamin integritas audit dan mencegah kebocoran pembayaran atas transaksi yang belum sah. |

#### `HRD-DEC-123` — Mesin Perhitungan Komponen Gaji Berparameter Transparan & Kepatuhan PPh 21 TER / BPJS

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-126` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | PMK No. 168 Tahun 2023; PP No. 49 Tahun 2025; UU BPJS No. 24 Tahun 2011; `WfpSalaryAssignment` |
| Ringkasan | Gaji pegawai dihitung oleh mesin kalkulasi berparameter transparan tanpa angka gaib (*no magic numbers*), mencakup: (1) **Penghasilan Tetap:** Gaji Pokok + Tunjangan Jabatan/Fungsional Medis sesuai penugasan profil pegawai aktif; (2) **Penghasilan Variabel:** Uang lembur terverifikasi (Sub-09) + Premi insentif shift malam (Sub-07) + Rapel retrospektif periode lalu; (3) **Potongan Wajib Regulasi:** Pajak Penghasilan Pasal 21 menggunakan skema Tarif Efektif Rata-Rata (TER Kategori A, B, C) sesuai status PTKP per PMK 168/2023 untuk masa Januari–November, BPJS Kesehatan (1% beban pegawai, 4% beban RS), dan BPJS Ketenagakerjaan (JHT 2%, JP 1% batas plafon regulasi); (4) **Potongan Internal Sukarela:** Angsuran kasbon/koperasi rumah sakit (Sub-11). Setiap komponen menyimpan referensi bukti transaksi asal (*provenance tracking*). |
| Implikasi Arsitektur | 1. Engine `PayrollCalculationEngine` mengeksekusi urutan pipeline: *Gross Earnings Calculation* $	o$ *Statutory Tax/BPJS Deductions* $	o$ *Internal Deductions* $	o$ *Net Pay*.<br>2. Entitas `TrxPayrollItemDetail` menyimpan setiap baris komponen gaji lengkap dengan formula, tarif, dan ID referensi transaksi asalnya.<br>3. Modul kepatuhan pajak `IndonesianTaxCalculator` menerapkan tabel TER otomatis sesuai PTKP pegawai tanpa intervensi manual.<br>4. Transparansi penuh rincian pendapatan dan potongan bagi keperluan audit pajak dan transparansi staf. |

#### `HRD-DEC-124` — Deteksi Variansi Anomali Gaji & Pemeriksaan Ambang Deviasi (*Payroll Variance Guard*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-127` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Praktik Tata Kelola Finansial Rumah Sakit; Kontrol Kualitas Penggajian Bulanan |
| Ringkasan | Sistem secara otomatis menjalankan pemeriksaan variansi anomali gaji (*Payroll Variance Guard*) dengan membandingkan total penghasilan bersih (*Net Pay*) setiap pegawai terhadap periode bulan sebelumnya. Jika ditemukan deviasi kenaikan atau penurunan $\ge 20\%$ (atau perubahan nominal absolut $\ge$ Rp 2.000.000), sistem menandai baris pegawai tersebut dengan status peringatan **`VarianceAlert`**. Petugas Payroll wajib mengisi catatan penjelasan formal (misalnya: *"Penambahan lembur cito operasi bedah 40 jam"* atau *"Mulai pemotongan angsuran cicilan pinjaman RS"*) sebelum paket payroll dapat diajukan ke jenjang persetujuan manajerial. |
| Implikasi Arsitektur | 1. Service `PayrollVarianceDetectionService` melakukan komparasi otomatis antara `TrxPayrollRun.Current` dan `TrxPayrollRun.Previous`.<br>2. Validasi `VR-PAY-07`: Tombol `Submit for Review` terkunci jika terdapat item bertanda `VarianceAlert` yang belum memiliki justifikasi tertulis.<br>3. Dasbor UI menampilkan visual badge deviasi warna kuning ($\ge 20\%$) dan merah ($\ge 50\%$) untuk mempermudah audit visual cepat.<br>4. Mencegah secara proaktif terjadinya salah transfer, kekeliruan input kompensasi, atau pembengkakan anggaran mendadak. |

#### `HRD-DEC-125` — Alur Otorisasi 3-Jenjang dengan Pemisahan Peran Ketat (*3-Tier Segregation of Duties*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-128`, `HRD-Q-49` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Good Corporate Governance (GCG) RS; Pemisahan Tugas Finansial (Segregation of Duties) |
| Ringkasan | Untuk mencegah kecurangan (*fraud*) dan menjamin kontrol berjenjang, siklus status payroll (`TrxPayrollRun.RunStatus`) dimajukan melalui alur otorisasi 3-jenjang: (1) **Tahap 1 (Kalkulasi & Rekonsiliasi):** Dijalankan oleh **Payroll Officer** (`Draft` $	o$ `CollectingInput` $	o$ `Calculating` $	o$ `Review`), bertanggung jawab melengkapi catatan variansi; (2) **Tahap 2 (Verifikasi Administratif):** Dijalankan oleh **HR Manager** (`WaitingHrReview` $	o$ `ApprovedHrReview`), memvalidasi kepatuhan kebijakan dan kelengkapan berkas; (3) **Tahap 3 (Otorisasi Final):** Dijalankan oleh **Direktur SDM / Direktur Keuangan** (`WaitingFinalApproval` $	o$ `ApprovedFinal`), mengunci seluruh angka secara permanen (*Final Lock*). Sistem menerapkan larangan mutlak persetujuan diri sendiri (*Anti-Self-Approval*). |
| Implikasi Arsitektur | 1. Mesin state `PayrollRunLifecycleManager` mengelola transisi: `Draft` $	o$ `Calculating` $	o$ `Review` $	o$ `WaitingHrReview` $	o$ `WaitingFinalApproval` $	o$ `ApprovedFinal` $	o$ `HandoffReady` $	o$ `Closed`.<br>2. Validasi `VR-PAY-08`: Memblokir persetujuan jika `ApproverUserId == CreatorUserId` (HTTP 403 Forbidden).<br>3. Menutup `HRD-Q-49`: Menetapkan controller dan service eksplisit yang menggerakkan dan mencatat riwayat pemajuan status `TrxPayrollRun`.<br>4. Menjamin kepatuhan kontrol internal yang diakui oleh auditor eksternal dan manajemen rumah sakit. |

#### `HRD-DEC-126` — Paket Serah Terima Terkunci ke Finance dengan Protokol Rollback Terkendali (*Finance Handoff & Rollback*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-129`, `HRD-Q-10`, `HRD-Q-11` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Integrasi Lintas Departemen HR-Finance; Kontrak Serah Terima Payroll; `flows/10-payroll-processing-handoff.md` |
| Ringkasan | Setelah memperoleh otorisasi final Direksi, sistem HR membekukan seluruh data menjadi **Paket Serah Terima Terkunci (*Immutable Payroll Handoff Package*)** ber-checksum integritas data, berisi: rekap agregat beban gaji per unit kerja, daftar transfer rekening bank pegawai, dan rincian komponen gaji. Dokumen ini diserahkan ke Departemen Keuangan (Finance). **Protokol Penolakan Batch (*Controlled Rollback*):** Jika Finance mendeteksi kendala likuiditas perbankan atau nomor rekening tidak valid, Finance dapat melakukan penolakan resmi melalui endpoint terintegrasi dengan menyertakan alasan tertulis. Sistem HR akan menurunkan status run menjadi `RejectedByFinance/NeedCorrection`, membuka kunci transaksi dengan audit trail lengkap, dan mewajibkan revisi sebelum diserahkan kembali. |
| Implikasi Arsitektur | 1. Menutup `HRD-Q-10`: Menetapkan kontrak data serah terima formal `INT-HR-53` (`PayrollFinanceHandoffPayload`) lengkap dengan SHA-256 integrity checksum.<br>2. Menutup `HRD-Q-11`: Endpoint `POST /payroll-runs/{id}/finance-rejection` menangani rollback status terkendali dengan pencatatan audit log permanen.<br>3. Integrasi `INT-HR-54`: Menerima sinyal konfirmasi pembayaran (*PaymentConfirmed*) dari Finance saat dana telah ditransfer ke rekening pegawai.<br>4. Batas wewenang `HRD-DEC-009` terlindungi sempurna; HR tidak pernah mengurus rekening bank atau posting jurnal GL. |

#### `HRD-DEC-127` — Akses Terjadwal & Autentikasi Ganda Slip Gaji Mandiri (*ESS Payslip Security*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-130` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Undang-Undang Perlindungan Data Pribadi (UU PDP No. 27/2022); Kerahasiaan Penghasilan Pegawai |
| Ringkasan | Slip gaji digital pada portal layanan mandiri (ESS) baru dibuka untuk diakses oleh pegawai pada **tanggal gajian resmi (misal tanggal 25) atau setelah Finance mengonfirmasi keberhasilan transfer bank (*PaymentConfirmed*)**. Untuk melindungi kerahasiaan nominal penghasilan dari pandangan pihak lain di lingkungan kerja rumah sakit yang ramai, pegawai wajib melakukan **Autentikasi Sekunder (*Secondary Authentication*)** berupa input PIN 6-digit rahasia atau password akun sebelum lembar rincian slip gaji ditampilkan di layar atau diunduh sebagai dokumen PDF ber-watermark resmi. |
| Implikasi Arsitektur | 1. Endpoint `GET /self-service/payroll/payslips/{id}` memverifikasi token sesi dan mewajibkan header verifikasi PIN `X-Payroll-PIN`.<br>2. Guard `PayslipReleaseGuard` memblokir akses sebelum status `PaymentConfirmed` atau sebelum tanggal rilis yang ditetapkan.<br>3. Dokumen PDF slip gaji di-generate secara on-the-fly dengan proteksi password dan watermark nama pegawai/NIK.<br>4. Mencegah kegaduhan staf jika transfer bank terlambat dan menjamin privasi data remunerasi staf rumah sakit. |

---

### 40.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-27` | Siklus cut-off penggajian bulanan adalah tanggal 20, dan tanggal transfer pembayaran resmi adalah tanggal 25 setiap bulan kalender | Memberikan jeda 5 hari kerja bagi HR dan Finance untuk verifikasi variansi, otorisasi, dan persiapan kliring bank | Jika rumah sakit menerapkan tanggal cut-off berbeda (misal tgl 25 dan gajian tgl 1), parameter dapat disesuaikan pada tabel konfigurasi `HrdPayrollSetting` |
| `HRD-ASM-28` | Perhitungan PPh 21 masa Januari–November menerapkan skema Tarif Efektif Rata-Rata (TER) Kategori A/B/C sesuai PMK 168/2023, sedangkan masa Desember menerapkan rekonsiliasi Pasal 17 tarif progresif tahunan | Kepatuhan mutlak regulasi perpajakan nasional terbaru di Indonesia | Formula perpajakan diisolasi dalam modul kalkulator pajak tersendiri yang siap diperbarui jika regulasi berubah |
| `HRD-ASM-29` | Ambang variansi anomali yang memicu bendera peringatan (*Variance Alert*) ditetapkan pada deviasi $\ge 20\%$ kenaikan/penurunan gaji bersih atau deviasi nominal $\ge$ Rp 2.000.000 dibanding bulan sebelumnya | Mencegah kekeliruan perhitungan lembur dan kesalahan potongan kasbon dalam skala finansial signifikan | Nilai ambang persentase dan nominal dapat disesuaikan oleh HR Administrator melalui menu pengaturan |
| `HRD-ASM-30` | Pembukaan slip gaji digital pada portal ESS menerapkan autentikasi sekunder berupa verifikasi PIN 6-digit pegawai atau password sesi aktif | Menjaga privasi data penghasilan nakes di area kerja bersama (ruang perawat/nurse station/IGD) | Pegawai yang lupa PIN dapat melakukan reset mandiri melalui verifikasi email/OTP |


---

## 41. Pass Wawancara 11 — Sub-modul 11: Restitution & Payroll Deduction Integration (Slice `S-B6`, 5 November 2026)

Pass ini mencatat hasil wawancara bisnis terstruktur untuk **Sub-modul 11: Restitusi & Integrasi Pemotongan Penggajian (Restitution & Payroll Deduction Integration)**, menetapkan aturan batas pemotongan gaji sesuai regulasi PP 36/2021 jo PP 49/2025, sinkronisasi piutang pegawai dua arah dengan Finance (`INT-HR-55`), tata kelola klaim restitusi mandiri di ESS, pengembalian salah potong periode lampau (*traceable adjustment*) yang melindungi integritas payroll final (`PAY-B6`), pelunasan kewajiban saat pemisahan kerja (Exit Clearance), serta jalur pencairan klaim kasir darurat.

### 41.1 Daftar Pertanyaan Kritis yang Ditutup

| ID Pertanyaan | Topik Pertanyaan | Status | Keputusan Terkait |
| --- | --- | :---: | :---: |
| `HRD-Q-131` | Batas Maksimal Pemotongan Gaji (*Deduction Cap*) & Hirarki Prioritas Pemotongan (PP 36/2021) | **CLOSED** | `HRD-DEC-128` |
| `HRD-Q-132` | Mekanisme Sinkronisasi Saldo Piutang Pegawai dengan Modul Finance & Kasir (`INT-HR-55`) | **CLOSED** | `HRD-DEC-129` |
| `HRD-Q-133` | Ruang Lingkup & Validasi Klaim Restitusi Biaya Karyawan (Medical & Operational Reimbursement) | **CLOSED** | `HRD-DEC-130` |
| `HRD-Q-134` | Tata Kelola Restitusi Koreksi Salah Potong Periode Lampau Tanpa Mengubah Payroll Final (`PAY-B6`) | **CLOSED** | `HRD-DEC-131` |
| `HRD-Q-135` | Penyelesaian Sisa Pinjaman Saat Pegawai Mengundurkan Diri / PHK (Integrasi Exit Clearance Sub-Modul 20) | **CLOSED** | `HRD-DEC-132` |
| `HRD-Q-136` | Kanal Pembayaran Restitusi: Ditransfer Bersama Slip Gaji Bulanan vs Pencairan Kasir Cito | **CLOSED** | `HRD-DEC-133` |

---

### 41.2 Keputusan Bisnis yang Dikunci

#### `HRD-DEC-128` — Batas Maksimal Pemotongan Gaji (*Hard-Cap 50%* PP 36/2021) & Hirarki Prioritas Pemotongan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-131` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Pasal 65 PP No. 36 Tahun 2021 jo PP No. 49 Tahun 2025; Perlindungan Hak Upah Pegawai |
| Ringkasan | Sistem menerapkan pembatasan keras (*Hard-Cap 50%*) di mana total seluruh akumulasi pemotongan upah non-regulasi (kasbon RS, koperasi karyawan, iuran sosial, ganti rugi aset) tidak boleh melebihi 50% dari total penghasilan kotor (*Gross Pay*) bulan berjalan. Jika total kewajiban melebihi 50%, sistem mengeksekusi pemotongan berdasarkan **Hirarki Prioritas Berjenjang**: (1) Prioritas 1: Ganti rugi dinas / selisih setoran kasir RS; (2) Prioritas 2: Cicilan pinjaman kasbon / darurat RS; (3) Prioritas 3: Cicilan belanja Koperasi Karyawan Rumah Sakit; (4) Prioritas 4: Iuran sukarela / paguyuban sosial. Tagihan prioritas rendah yang tidak tertampung dipotong sebagian atau ditunda penuh, lalu otomatis dialihkan menjadi tunggakan (*carry-over balance*) ke siklus berikutnya dengan notifikasi audit otomatis ke Finance dan Koperasi. |
| Implikasi Arsitektur | 1. Service `PayrollDeductionCapEngine` menghitung `MaxDeductionLimit = GrossEarnings * 0.50m` sebelum memotong cicilan.<br>2. Validasi `VR-DED-01`: Menolak hasil kalkulasi jika take-home pay bernilai minus atau potongan melebihi ambang batas 50% tanpa otorisasi sistem.<br>3. Entitas `TrxPayrollDeductionItem` menyimpan status eksekusi: `FullDeducted`, `PartialDeducted`, atau `DeferredToNextPeriod`.<br>4. Kepatuhan mutlak terhadap regulasi ketenagakerjaan Republik Indonesia dan proteksi kelayakan hidup pekerja rumah sakit. |

#### `HRD-DEC-129` — Siklus Sinkronisasi Dua Arah Saldo Piutang Finance & Konfirmasi Realisasi Pemotongan (`INT-HR-55`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-132` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Batas Bounded Context Finansial `HRD-DEC-009`; `FinancePayrollDeductionBatchService`; Kontrak `INT-HR-55` |
| Ringkasan | Departemen Keuangan (Finance) adalah *source of truth* tunggal atas saldo buku besar piutang pegawai (*Employee Accounts Receivable*). HRD tidak menduplikasi entitas piutang. Sinkronisasi dilakukan melalui **Siklus Sinkronisasi Dua Arah Terjadwal (*Scheduled Two-Way Handshake*)**: (1) *Pra-Payroll (tgl 17 / H-3 Cut-off):* Finance mengirimkan paket snapshot tagihan aktif (`ActivePayrollDeductionResponse` via `INT-HR-55`); (2) *Fase Eksekusi:* Mesin payroll HR mengunci jadwal cicilan tersebut ke lembar kerja gaji; (3) *Pasca-Payroll (tgl 25 pasca konfirmasi transfer):* HRD mengirimkan laporan callback realisasi pemotongan aktual (`PayrollDeductionExecutionCallback`) ke Finance untuk memotong saldo pokok piutang secara atomik. |
| Implikasi Arsitektur | 1. Endpoint kueri `GET /api/v1/hr/welfare/deductions/active-installments` membaca tagihan aktif terverifikasi dari Finance.<br>2. Webhook / Message Publisher `payroll.deductions.realized` mengirimkan konfirmasi potongan per detail ID pinjaman ke Finance.<br>3. Bila cicilan hanya terpotong sebagian karena batas 50%, callback melaporkan nominal riil yang terpotong dan sisa tunggakan.<br>4. Mencegah rekonsiliasi manual yang memakan waktu dan menghindari sengketa selisih saldo pinjaman antara HRD, Finance, dan Pegawai. |

#### `HRD-DEC-130` — Ruang Lingkup Klaim Restitusi Biaya Medis Non-Asuransi & Operasional Dinas via ESS

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-133` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Kebijakan Kesejahteraan Staf RS; Tata Kelola Klaim Mandiri Employee Self-Service (ESS) |
| Ringkasan | Sub-modul 11 mengelola pengajuan klaim restitusi mandiri oleh pegawai pada portal ESS untuk dua kategori utama: (1) **Restitusi Medis Non-Asuransi:** Penggantian biaya kacamata kerja non-BPJS, obat darurat/pajanan infeksius di apotek faskes luar saat dinas, dan tindakan gawat darurat faskes luar yang disetujui; (2) **Restitusi Operasional Dinas Mendesak:** Biaya transportasi dinas darurat, rujukan pasien luar kota, atau pembelian perlengkapan kerja cito. Pegawai wajib mengunggah foto digital kuitansi/struk asli dan resume medis singkat. Sistem memvalidasi sisa kuota/plafon tahunan pegawai sebelum pengajuan diteruskan ke alur persetujuan bertingkat (Atasan Langsung $\rightarrow$ HR C&B $\rightarrow$ Manajer SDM). |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeRestitutionClaim` menyimpan data klaim, kategori, nominal, berkas kuitansi, dan kuota terpakai.<br>2. Validasi `VR-RES-01`: Menolak pengajuan jika nominal klaim melebihi sisa plafon tahunan pegawai untuk kategori terkait.<br>3. Berkas kuitansi diverifikasi keaslian fisiknya oleh HR C&B sebelum status klaim berubah menjadi `ApprovedForPayroll`.<br>4. Memberikan kenyamanan layanan mandiri bagi pegawai rumah sakit dan transparansi saldo plafon benefit tahunan. |

#### `HRD-DEC-131` — Tata Kelola Restitusi Koreksi Salah Potong Periode Lampau (*Traceable Adjustment*) Tanpa Mengubah Payroll Final (`PAY-B6`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-134` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Aturan Kekekalan Payroll `PAY-B6`; `PayrollRestitutionService`; Audit Finansial Rumah Sakit |
| Ringkasan | Transaksi payroll yang sudah berstatus `ApprovedFinal` atau `Completed` **dilarang keras dibuka, diedit, atau dimanipulasi secara retroaktif**. Apabila terjadi kekeliruan pemotongan gaji atau kelebihan potong pinjaman pada periode lampau, pengembalian uang dilakukan melalui mekanisme **Restitusi Koreksi Terlacak (*Traceable Restitution Adjustment*)**: Petugas Payroll menerbitkan transaksi `TrxPayrollRestitution` yang menautkan referensi transaksi asal (`SourceId`, `SourceType`). Nominal pengembalian uang ditambahkan secara otomatis pada slip gaji bulan berjalan sebagai komponen penghasilan khusus `RestitutionAdjustment` yang diklasifikasikan sebagai penghasilan non-objek pajak PPh 21 (karena pajak telah dipotong pada periode kesalahan). |
| Implikasi Arsitektur | 1. Entitas `TrxPayrollRestitution` merekam `SourcePayrollRunId`, `SourceDetailId`, nominal kompensasi, dan alasan audit.<br>2. Service kalkulasi payroll membaca restitusi koreksi aktif dan memasukannya ke baris slip gaji bulan berjalan.<br>3. Modul kalkulator pajak mengecualikan nominal `RestitutionAdjustment` dari perhitungan dasar pengenaan pajak PPh 21 TER.<br>4. Integritas arsip historis payroll tetap suci, rekonsiliasi kas Finance terlindungi, dan audit trail perbaikan data transparan 100%. |

#### `HRD-DEC-132` — Penyelesaian Sisa Kewajiban Pinjaman Saat Pegawai Mengundurkan Diri / PHK (Integrasi Exit Clearance Sub-Modul 20)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-135` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Alur Pemisahan Kerja Staf RS (Separation-to-Closure); Sub-Modul 20 Exit Clearance |
| Ringkasan | Saat seorang pegawai mengajukan pengunduran diri (*resign*) atau mengalami pemutusan hubungan kerja (PHK), sistem secara otomatis mengunci seluruh sisa pokok pinjaman RS dan tagihan koperasi karyawan, lalu menerbitkan instruksi **Pemotongan Pelunasan Akhir (*Final Separation Deduction*)**. Seluruh sisa kewajiban dipotongkan langsung dari akumulasi hak finansial terakhir pegawai (gaji bulan terakhir, kompensasi sisa hak cuti tahunan, dan uang pesangon/penghargaan masa kerja) pada slip gaji penutupan (*Final Clearance Payslip*). Jika hak finansial tidak mencukupi untuk melunasi seluruh utang, sistem memotong hingga saldo hak habis (take-home pay Rp 0) dan secara otomatis menerbitkan **Surat Tagihan Sisa Piutang Tertunggak (*Outstanding Receivable Statement*)** yang wajib dilunasi tunai ke Kasir RS sebelum checklist formulir Exit Clearance (Sub-Modul 20) dapat disahkan oleh HR dan Finance. |
| Implikasi Arsitektur | 1. Integrasi dengan Sub-Modul 20: Checklist Exit Clearance memeriksa status `RemainingLoanBalance == 0`.<br>2. Engine slip gaji akhir mendukung pemotongan hingga 100% dari hak pesangon/pemisahan (pengecualian batas 50% khusus PHK/Resign final).<br>3. Menerbitkan nomor tagihan piutang residu untuk kasir bila hak finansial pegawai lebih kecil dari total utang pinjaman.<br>4. Mencegah risiko kerugian finansial rumah sakit atas piutang macet pegawai yang telah meninggalkan rumah sakit. |

#### `HRD-DEC-133` — Kanal Pembayaran Restitusi: Standar Slip Gaji Bulanan vs Jalur Cepat Darurat Medis Kasir RS (`UrgentDisbursementCito`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-136` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Respons Darurat Pajanan Okupasional Nakes; Layanan Kasir Rumah Sakit 24/7 |
| Ringkasan | Pembayaran klaim restitusi pegawai diatur melalui dua kanal resmi: (1) **Jalur Standar (Default):** Seluruh klaim restitusi rutin (kacamata kerja, restitusi koreksi gaji, biaya dinas terjadwal) dicairkan bersamaan dengan transfer gaji bulanan pada tanggal 25 (ditambahkan ke komponen slip gaji berjalan); (2) **Jalur Cepat Darurat Medis (*Urgent Disbursement Cito*):** Untuk insiden darurat klinis nakes (tertusuk jarum/pajanan HIV/Hepatitis yang butuh obat cito) yang disetujui Direktur SDM/Keuangan, sistem menerbitkan **Voucher Pencairan Kasir Elektronik (*Cash Disbursement Voucher*)**. Pegawai dapat mencairkan dana tunai langsung di loket Kasir RS 24/7. Kasir memvalidasi voucher di sistem, menyerahkan uang, dan sistem secara otomatis menandai status klaim menjadi `DisbursedViaCashier` agar tidak ditransfer ganda pada slip gaji bulanan. |
| Implikasi Arsitektur | 1. Status siklus klaim restitusi: `Draft` $\rightarrow$ `Submitted` $\rightarrow$ `Approved` $\rightarrow$ `QueuedForPayroll` (Jalur Standar) ATAU `VoucherIssued` $\rightarrow$ `DisbursedViaCashier` (Jalur Cito).<br>2. Endpoint `POST /restitutions/{id}/issue-cashier-voucher` mengunci flag agar tidak terbaca oleh engine payroll run.<br>3. Integrasi `INT-FIN-VOUCHER`: Kasir membaca kode voucher unik terenkripsi sebelum mengeluarkan uang tunai.<br>4. Menghormati keselamatan kerja nakes dalam situasi krisis medis tanpa menimbulkan anomali pembayaran ganda di penggajian. |

---

### 41.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-31` | Batas maksimal pemotongan upah non-regulasi dihitung tepat 50% dari total penghasilan kotor (*Gross Pay*) bulan berjalan sebelum potongan pajak PPh 21 dan BPJS | Mengikuti ketentuan Pasal 65 PP 36/2021 jo PP 49/2025 yang merujuk pada upah bruto pekerja | Jika rumah sakit memberlakukan kebijakan internal batas 50% dari upah bersih (*Net Pay*), ambang batas dapat dikonfigurasi melalui setting sistem |
| `HRD-ASM-32` | Jadwal snapshot cicilan piutang ditarik dari Finance pada tanggal 17 (H-3 batas cut-off absensi/lembur tgl 20) | Memberikan waktu rekonsiliasi bagi HR Payroll Officer sebelum kalkulasi massal dimulai | Jika jadwal cicilan berubah setelah tgl 17, penyesuaian ditampung pada siklus bulan berikutnya |
| `HRD-ASM-33` | Kompensasi pengembalian salah potong (*RestitutionAdjustment*) diklasifikasikan sebagai penghasilan non-objek pajak PPh 21 | Mencegah pemajakan ganda karena penghasilan tersebut telah dikenakan pajak pada bulan terjadinya kesalahan pemotongan | Dipetakan pada kode komponen penghasilan non-pajak di slip gaji |
| `HRD-ASM-34` | Pencairan darurat cito melalui kasir rumah sakit wajib diverifikasi secara elektronik sebelum kasir menyerahkan uang | Menghindari manipulasi voucher kasir dan mencegah pengeluaran kas tanpa otorisasi sah | Kasir menolak pencairan voucher jika kode QR/stempel elektronik tidak valid di sistem |


---

## 42. Pass Wawancara 12 — Sub-modul 12 Benefit Management (Manajemen Manfaat, Asuransi & Tanggungan Pegawai Rumah Sakit, Slice `S-D3`, 5 November 2026)

Pass wawancara ini diselenggarakan pada 5 November 2026 untuk mengunci seluruh batas ruang lingkup, struktur paket manfaat tenaga kesehatan/staf umum, integrasi asuransi regulasi (BPJS Kesehatan & Ketenagakerjaan), verifikasi tanggungan keluarga sah, mekanisme berobat di rumah sakit sendiri (*In-House Medical Care*), koordinasi manfaat (*Coordination of Benefits* - COB), masa tunggu kelayakan aktivasi (*waiting period*), serta terminasi hak asuransi saat pemisahan kerja (Exit Clearance Sub-Modul 20).

### 42.1 Pertanyaan Bisnis yang Ditutup (`HRD-Q-137` s.d. `HRD-Q-142`)

| ID Pertanyaan | Topik Pertanyaan | Status | Ditutup Oleh | Keputusan Terkait |
| :--- | :--- | :---: | :---: | :---: |
| `HRD-Q-137` | Struktur paket manfaat: Regulasi BPJS vs Asuransi Swasta vs Fasilitas Berobat Internal RS | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-134` |
| `HRD-Q-138` | Kriteria kelayakan & batasan tanggungan keluarga sah pegawai (*eligible dependents*) | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-135` |
| `HRD-Q-139` | Alur berobat di RS sendiri (*In-House Medical Care*) & integrasi billing SIMRS (`INT-HR-61`) | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-136` |
| `HRD-Q-140` | Aturan koordinasi manfaat (*Coordination of Benefits* - COB) antara BPJS dan Asuransi Swasta/RS | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-137` |
| `HRD-Q-141` | Masa tunggu kelayakan (*waiting period / eligibility gate*) aktivasi benefit pegawai baru | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-138` |
| `HRD-Q-142` | Mekanisme terminasi kepesertaan asuransi saat resign/PHK & portabilitas BPJS via Exit Clearance | `CLOSED` | Pengguna (`HRD-DEC-015`) | `HRD-DEC-139` |

---

### 42.2 Keputusan Resmi yang Disetujui (`HRD-DEC-134` s.d. `HRD-DEC-139`)

#### `HRD-DEC-134` — Struktur Paket Manfaat Berjenjang 3-Lapisan (Regulasi BPJS, Asuransi Swasta & Subsidi Berobat RS)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-137` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Regulasi BPJS Kesehatan (UU 24/2011) & Kebijakan Remunerasi Nakes Rumah Sakit |
| Ringkasan | Sistem menetapkan struktur paket manfaat (*Benefit Plans*) rumah sakit terbagi dalam 3 lapisan yang saling melengkapi: (1) **Lapisan 1 (Regulasi Wajib Pemerintah):** BPJS Kesehatan (Pekerja Penerima Upah / PPU) dan BPJS Ketenagakerjaan (4 Program: JKK, JKM, JHT, JP) yang wajib diikutsertakan bagi seluruh staf aktif rumah sakit tanpa kecuali; (2) **Lapisan 2 (Asuransi Komersial Tambahan / Swasta):** Polis asuransi kesehatan swasta rawat inap (contoh: Manulife/InHealth VIP) yang dialokasikan berbasis golongan (*grade-based allocation*, misal: Dokter Spesialis, Pejabat Struktural, dan Manajer); (3) **Lapisan 3 (Fasilitas Subsidi Berobat Internal RS):** Kuota plafon rawat jalan dan diskon tindakan/obat di RS Quilvian sendiri bagi seluruh staf dan keluarganya dengan pencatatan mutasi kredit/debet saldo tahunan (*HrdBenefitBalanceMovement*). |
| Implikasi Arsitektur | 1. Entitas master `MstBenefitPlan` menampung jenis provider (`BPJS_Kesehatan`, `BPJS_Ketenagakerjaan`, `PrivateInsurance`, `InHouseHospitalClinic`).<br>2. Relasi konfigurasi kelayakan grade `HrdBenefitGradeEligibility` memetakan batas plafon dan kelas perawatan kamar hak staf.<br>3. Integrasi pencatatan nomor kartu/polis digital pegawai pada `TrxEmployeeInsuranceEnrollment`. |

#### `HRD-DEC-135` — Batasan Tanggungan Keluarga Sah: 1 Pasangan + 3 Anak (Hingga Usia 21/25 Tahun Kuliah Aktif)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-138` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Batasan Tanggungan Keluarga Inti BPJS PPU (Maksimal 5 Jiwa: Pekerja + Pasangan + 3 Anak) |
| Ringkasan | Tanggungan keluarga sah (*eligible dependents*) yang berhak didaftarkan fasilitas benefit asuransi dan subsidi pengobatan rumah sakit dibatasi ketat pada keluarga inti: **1 pasangan sah (suami/istri)** berdasarkan Buku Nikah/Akta Perkawinan resmi Catatan Sipil, serta **maksimal 3 orang anak sah (kandung atau adopsi legal)**. Batas usia pertanggungan anak adalah tepat **hingga usia 21 tahun**, atau dapat diperpanjang **hingga usia 25 tahun** selama anak belum menikah, belum bekerja, dan melampirkan Surat Keterangan Mahasiswa Aktif dari perguruan tinggi yang diverifikasi ulang setiap tahun takwim. Anggota keluarga di luar kriteria tersebut (orang tua, mertua, anak ke-4 dst.) tidak ditanggung subsidi RS namun dapat didaftarkan sebagai peserta tambahan mandiri atas biaya pribadi pegawai. |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeBenefitDependent` mencatat NIK, nama, hubungan keluarga, tanggal lahir, dan batas kedaluwarsa pertanggungan.<br>2. Scheduler otomatis `DependentAgeAuditJob` menonaktifkan status anak yang telah mencapai usia 21 tahun kecuali memiliki unggahan surat keterangan kuliah aktif yang sah.<br>3. Guard validasi sistem menolak pendaftaran anak ke-4 atau lebih dari 1 pasangan aktif. |

#### `HRD-DEC-136` — Alur Berobat Internal Nakes di RS Sendiri & Integrasi Billing SIMRS (`INT-HR-61`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-139` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Layanan Kesehatan Khusus Staf Medis (*Employee Health Service*); SIMRS Billing Integration |
| Ringkasan | Pelayanan kesehatan staf rumah sakit dan tanggungan keluarganya saat berobat di RS Quilvian sendiri (IGD, Poliklinik Rawat Jalan, atau Rawat Inap) dikelola melalui integrasi langsung real-time dengan modul Admission & Billing SIMRS (`INT-HR-61`). Petugas registrasi SIMRS menginput NIP pegawai / NIK tanggungan; sistem memverifikasi status kepesertaan aktif, kelas rawat hak kamar (Kelas 1, VIP, VVIP), dan sisa saldo plafon rawat jalan tahunan staf. Billing SIMRS otomatis memotong biaya tindakan/obat dari saldo plafon via entitas buku besar `HrdBenefitBalanceMovement` dan menerapkan diskon nakes resmi RS. Jika tagihan perawatan melampaui plafon (*excess bill*), selisih biaya dapat dibayar tunai langsung di kasir atau secara otomatis dialihkan menjadi instruksi pemotongan slip gaji bulan berjalan (`TrxPayrollDeductionSchedule` via Sub-Modul 11 `S-B6`). |
| Implikasi Arsitektur | 1. Kontrak integrasi `INT-HR-61`: `POST /api/v1/corporate/hrd/benefits/eligibility-check` dan callback penagihan `POST /api/v1/corporate/hrd/benefits/inhouse-billing-settlement`.<br>2. Transaksi buku besar atomik `HrdBenefitBalanceMovement` mencatat mutasi debet/kredit saldo plafon per kunjungan medis.<br>3. Mencegah nakes mengeluarkan uang pribadi di faskes tempat kerjanya sendiri tanpa birokrasi reimbursement manual yang lambat. |

#### `HRD-DEC-137` — Koordinasi Manfaat (COB): BPJS Kesehatan Penjamin Primer & Asuransi RS Penjamin Sekunder

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-140` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Ketentuan Koordinasi Manfaat Kemenkes RI & BPJS Kesehatan (*Coordination of Benefits* - COB) |
| Ringkasan | Sistem menegakkan kepatuhan aturan *Coordination of Benefits* (COB) secara ketat: untuk seluruh kasus rawat inap atau tindakan medis terencana, **BPJS Kesehatan wajib difungsikan sebagai Penjamin Utama / Primer (*Primary Payer*)** dengan penerbitan Surat Eligibilitas Peserta (SEP). Asuransi swasta atau fasilitas subsidi RS hanya bertindak sebagai **Penjamin Tambahan / Sekunder (*Secondary Payer*)** yang meng-cover selisih biaya (*cost-sharing*) akibat kenaikan kelas rawat (misal dari hak BPJS Kelas 1 naik ke kamar VIP hak asuransi RS) atau obat-obatan non-formularium nasional BPJS yang diresepkan dokter spesialis. Klaim asuransi swasta tanpa SEP BPJS hanya diizinkan untuk kasus kegawatdaruratan medis ekstrem di mana faskes rujukan BPJS penuh atau atas rekomendasi tertulis Direktur Pelayanan Medik. |
| Implikasi Arsitektur | 1. Kolom `sep_number` (Surat Eligibilitas Peserta BPJS) wajib terisi pada entitas penyelesaian klaim COB `TrxBenefitClaim`.<br>2. Mesin validasi billing memisahkan porsi tagihan klaim BPJS (tarif INA-CBGs) dan porsi ekses klaim sekunder.<br>3. Menghindari inefisiensi pengeluaran anggaran rumah sakit atas biaya yang sebenarnya dijamin oleh BPJS Kesehatan. |

#### `HRD-DEC-138` — Masa Tunggu Aktivasi Bertahap: BPJS TK H+0 & BPJS Kesehatan/Swasta Pasca-Lulus Percobaan 3 Bulan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-141` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Perlindungan Keselamatan Kerja Nakes (K3RS / JKK) & Tata Kelola Anggaran Masa Percobaan (`S-C4-ONB`) |
| Ringkasan | Hak aktivasi paket manfaat bagi pegawai baru rumah sakit diatur secara bertahap: (1) **Hari Pertama Kerja (H+0 Onboarding):** Program jaminan risiko kecelakaan kerja dan kematian BPJS Ketenagakerjaan (JKK & JKM) wajib langsung diaktifkan seketika guna melindungi tenaga kesehatan dari risiko biologis/kecelakaan kerja sejak hari pertama bertugas di lingkungan rumah sakit; (2) **Pasca-Lulus Masa Percobaan 3 Bulan:** BPJS Kesehatan PPU, Asuransi Swasta Tambahan, serta Fasilitas Subsidi Berobat Keluarga RS baru diaktifkan setelah pegawai dinyatakan resmi lulus masa percobaan 3 bulan (`ProbationPassed`) dan menandatangani SK Pengangkatan PKWT/PKWTT (`S-C4-ONB`). Selama masa percobaan 3 bulan, kebutuhan rawat jalan darurat nakes difasilitasi melalui Klinik K3RS Rumah Sakit. |
| Implikasi Arsitektur | 1. Event listener `OnEmployeeOnboardingCompleted` memicu pendaftaran instan BPJS Ketenagakerjaan (JKK & JKM).<br>2. Event listener `OnProbationPassed` dari Sub-Modul 05 mengaktifkan paket lengkap `MstBenefitPlan` dan membuka hak pendaftaran tanggungan keluarga.<br>3. Mencegah kerugian finansial premi asuransi komersial tahunan bagi pegawai yang gugur pada masa evaluasi awal. |

#### `HRD-DEC-139` — Terminasi Hak Benefit Otomatis pada Tanggal Keluar & Portabilitas BPJS via Exit Clearance Sub-20

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-142` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Siklus Penutupan Kepegawaian (Exit Clearance Sub-Modul 20); Prosedur Mutasi BPJS Kesehatan |
| Ringkasan | Saat seorang pegawai mengajukan pengunduran diri (*resign*), habis masa kontrak, atau PHK, sistem secara otomatis menonaktifkan seluruh fasilitas asuransi komersial dan hak subsidi plafon berobat internal tepat pada tanggal efektif pemutusan hubungan kerja (*Effective Termination Date*). Modul HRD menghentikan alokasi premi pada slip gaji penutupan, menerbitkan Surat Keterangan Penonaktifan BPJS PPU agar mantan pegawai dapat melakukan mutasi portabilitas mandiri, serta mengirimkan konfirmasi bebas tagihan medis (*Medical Billing Clearance*) ke checklist formulir Exit Clearance Sub-Modul 20. Jika masih terdapat sisa tagihan medis ekses rawat inap yang belum terbayar, tagihan tersebut dikonsolidasikan ke pemotongan pesangon akhir penutupan (Sub-Modul 11 `S-B6`). |
| Implikasi Arsitektur | 1. Integrasi dengan Sub-Modul 20: Checklist Exit Clearance memvalidasi flag `BenefitObligationsCleared == true`.<br>2. Otomasi penonaktifan kepesertaan `TrxEmployeeInsuranceEnrollment.status = 'Terminated'`.<br>3. Mencegah risiko tagihan medis rumah sakit tak tertagih atas pegawai yang sudah meninggalkan fasilitas rumah sakit. |

---

### 42.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-35` | Tarif diskon pelayanan kesehatan internal rumah sakit bagi pegawai dan keluarga diatur melalui konfigurasi parameter terpusat (contoh: 20% s.d. 50% dari tarif umum) | Menjaga konsistensi tarif penagihan kasir SIMRS dan perlindungan margin operasional rumah sakit | Dapat disesuaikan per jenis tindakan (rawat jalan vs rawat inap vs obat) melalui setting sistem |
| `HRD-ASM-36` | Batas usia 25 tahun bagi anak kuliah aktif diverifikasi setahun sekali melalui surat keterangan dekanat perguruan tinggi | Menghindari kelanjutan subsidi asuransi bagi anak yang telah lulus atau berhenti kuliah | Sistem memblokir otomatis pertanggungan jika surat keterangan baru belum diunggah per 31 Agustus |
| `HRD-ASM-37` | Seluruh data tanggungan keluarga diverifikasi kesesuaiannya terhadap database kependudukan nasional (NIK/KK) | Mencegah penipuan pendaftaran tanggungan fiktif atau keluarga jauh | Membutuhkan lampiran scan Kartu Keluarga asli saat input di portal ESS |
| `HRD-ASM-38` | Sisa plafon subsidi berobat internal RS yang tidak terpakai dalam satu tahun takwim otomatis hangus (tidak dapat diuangkan atau di-carry forward) | Sifat subsidi kesehatan rumah sakit adalah proteksi risiko medis (*contingency benefit*), bukan tabungan tunai | Saldo plafon di-reset otomatis setiap 1 Januari pukul 00:00 WIB |


---

## 43. Pass Wawancara 13: Sub-Modul 13 HR Service Management & Request (Layanan Administrasi, Helpdesk Tiket SDM & Penerbitan Dokumen Kepegawaian Rumah Sakit, Slice S-D4)

- **Tanggal Wawancara:** 5 November 2026
- **Status Sesi:** `approved` — seluruh rekomendasi pada pertanyaan `HRD-Q-143` s.d. `HRD-Q-148` disetujui penuh oleh Pengguna selaku pemilik teknis dan produk (`HRD-DEC-015`).
- **Target Slice:** `S-D4` (membuka blocker `S-D4` dari status `BLOCKED` menjadi `READY FOR DESIGN`).
- **Fokus Bisnis:** Penataan helpdesk tiket layanan SDM, SLA berjenjang kebutuhan cito nakes, penerbitan dokumen resmi ber-QR Code publik dan ber-PIN finansial, standarisasi penomoran surat terpusat, serta pengarsipan digital e-Dossier pegawai rumah sakit.

---

### 43.1 Pertanyaan dan Status Penutupan

#### `HRD-Q-143` — Otentikasi & Verifikasi Keaslian Dokumen Publik via QR Code
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-140`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Dokumen PDF diterbitkan dengan QR Code unik yang mengarah ke portal verifikasi publik resmi RS Quilvian (`/verify/document/{hash}`). Pihak luar yang men-scan QR hanya melihat metadata validitas (Nomor Surat, Nama Pegawai, Tanggal Terbit, Masa Berlaku, Penandatangan, dan Status Sah/Dicabut). Khusus Surat Keterangan Penghasilan, rincian angka nominal gaji disamarkan (*masked*) dan hanya dapat dibuka jika pihak pemeriksa memasukkan 4-digit PIN verifikasi yang dipegang resmi oleh pegawai bersangkutan.

#### `HRD-Q-144` — Standar Service Level Agreement (SLA) Layanan & Eskalasi Keterlambatan
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-141`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Sistem membagi SLA ke dalam 3 tier berjenjang: (1) *Layanan Cito / Darurat Medis* (SLA maks 4 jam kerja, wajib justifikasi Kepala Ruangan / Komite Medik); (2) *Layanan Standar* (Surat Keterangan Kerja/Aktif, rekomendasi paspor/visa, SLA maks 24 jam kerja); (3) *Layanan Khusus / Otorisasi Pimpinan* (Salary certificate, surat rekomendasi beasiswa spesialis Direksi, SLA maks 72 jam kerja). Jika tiket mencapai 75% batas waktu SLA tanpa tindak lanjut, sistem memicu notifikasi peringatan (*warning*) ke HR Supervisor. Jika melewati batas 100% SLA (*overdue*), tiket otomatis dieskalasi ke Manajer SDM dan tercatat sebagai rapor merah pada KPI layanan internal HR.

#### `HRD-Q-145` — Kerahasiaan & Otorisasi Surat Keterangan Penghasilan (Salary Certificate)
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-142`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Sistem mengunci bahwa rincian nominal gaji pada draf surat **wajib ditarik otomatis dari riwayat slip gaji resmi yang telah difinalisasi di Sub-Modul 10 Payroll Processing (`S-B5`)** (rata-rata 3 bulan terakhir atau bulan berjalan; pembuat surat dilarang mengetik nominal bebas). Penerbitan draf surat ini wajib disetujui minimal oleh **Kompensasi & Benefit Supervisor atau Manajer SDM** sebelum dokumen dapat ditandatangani dan diterbitkan.

#### `HRD-Q-146` — Alur Permohonan Pemutakhiran Data Pribadi & Rekening Bank
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-143`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Pegawai mengajukan tiket permohonan pemutakhiran data di portal ESS dengan melampirkan scan berkas pendukung asli (buku tabungan untuk rekening payroll baru, buku nikah untuk status perkawinan, KTP untuk domisili). Petugas HR Service memverifikasi keabsahan dokumen; setelah tiket disetujui, **sistem otomatis memperbarui data master kepegawaian di Sub-Modul 02 (`MstWorkforceProfile`)** dengan pencatatan jejak audit (*Audit Trail*), sehingga pegawai tidak perlu mengisi form kertas manual terpisah.

#### `HRD-Q-147` — Format Penomoran Surat Resmi & Manajemen Template Dokumen Terpusat
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-144`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Sistem menerapkan **mesin penomoran surat otomatis terpusat (*Centralized Auto-Numbering Engine*)** dengan format standar rumah sakit (contoh: `[KODE_SURAT]/RSQ-SDM/[BULAN_ROMAWI]/[TAHUN]/[NO_URUT]`) yang menghasilkan nomor seri unik anti-lompat (*gapless sequence*). Template dokumen dirancang berbasis sistem variabel dinamis token (`{{NamaPegawai}}`, `{{NIP}}`, `{{Jabatan}}`, `{{UnitKerja}}`, `{{TanggalMulaiKerja}}`, `{{TujuanSurat}}`) yang dikelola terpusat oleh HR Administrator; petugas dilarang mengedit format surat di Microsoft Word secara lepas.

#### `HRD-Q-148` — Penyimpanan Arsip Digital (E-Dossier) & Akses Riwayat Mandiri di ESS
- **Status:** `CLOSED`
- **Ditutup oleh:** `HRD-DEC-145`
- **Pilihan Terpilih:** **Opsi A (Direkomendasikan)** — Seluruh surat dan dokumen yang telah disetujui, ditandatangani digital, dan ber-QR Code otomatis diarsipkan secara permanen ke repositori dokumen digital pegawai (**`Employee E-Dossier` di Sub-Modul 02 `Workforce Core`**). Pegawai dapat melihat dan mengunduh ulang salinan dokumen PDF resmi kapan saja melalui portal ESS pada tab *"Dokumen Saya"*. Dokumen yang telah terbit bersifat abadi (*immutable archive*); jika terjadi kekeliruan administratif, surat tidak dihapus melainkan dicabut keabsahannya dengan status `Revoked` disertai alasan resmi.

---

### 43.2 Keputusan Desain Bisnis yang Disetujui

#### `HRD-DEC-140` — Otentikasi QR Code Publik & Proteksi PIN 4-Digit untuk Data Finansial

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-143` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Validasi Legal Dokumen Rumah Sakit; Standar Kepatuhan UU ITE & Perlindungan Data Pribadi |
| Ringkasan | Setiap dokumen resmi kepegawaian yang diterbitkan sistem wajib menyematkan kode QR verifikasi dinamis pada lembar kaki dokumen. Ketika dipindai oleh pihak eksternal (bank, kedutaan, lembaga pemerintah), pemindai diarahkan ke endpoint verifikasi publik resmi RS Quilvian (`/verify/document/{documentHash}`). Halaman verifikasi hanya menampilkan metadata legalitas dokumen (Nomor Surat Resmi, Tanggal Terbit, Nama Staf, Masa Berlaku, dan Nama Pejabat Penandatangan). Khusus dokumen yang mengandung informasi finansial (Surat Keterangan Gaji / Salary Certificate), rincian nominal disamarkan (*masked*) dan hanya dapat dilihat jika pihak verifikator menginputkan 4-digit PIN pengaman yang diberikan secara privat oleh pegawai pemilik dokumen. |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeDocumentIssuance` menyimpan kolom `verification_hash`, `qr_code_image_path`, dan `security_pin_hash`.<br>2. Endpoint publik tanpa otentikasi sesi: `GET /api/v1/public/documents/verify/{hash}` dan `POST /api/v1/public/documents/verify/{hash}/reveal-salary`.<br>3. Menjamin dokumen bebas dari pemalsuan cap stempel fisik dan melindungi privasi nominal penghasilan staf medis. |

#### `HRD-DEC-141` — Standar SLA 3-Tier (Cito 4 Jam, Standar 24 Jam, Khusus 72 Jam) & Eskalasi Otomatis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-144` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Standar Pelayanan Minimal (SPM) Rumah Sakit; Tata Kelola Respons Cepat Tenaga Medis 24/7 |
| Ringkasan | Sistem menetapkan target Service Level Agreement (SLA) operasional yang dibagi menjadi 3 tingkatan prioritas: (1) **Tier Cito / Darurat Medis (SLA maks 4 jam kerja):** Khusus surat tugas darurat klinis, surat izin mendadak luar kota, atau panggilan tugas kebencanaan, wajib dilengkapi justifikasi Kepala Ruangan / Komite Medik; (2) **Tier Standar (SLA maks 24 jam kerja):** Surat Keterangan Kerja biasa, paklaring, pengantar visa/paspor, dan permohonan pemutakhiran data pribadi; (3) **Tier Khusus / Pimpinan (SLA maks 72 jam kerja):** Surat keterangan penghasilan, rekomendasi beasiswa spesialis Direksi, atau dokumen hukum kepegawaian. Timer SLA berjalan otomatis saat tiket masuk status `Submitted`. Peringatan dini dikirimkan ke HR Supervisor pada 75% durasi SLA, dan jika mencapai 100% tanpa penyelesaian, tiket otomatis berstatus `Overdue`, dieskalasi ke Manajer SDM, serta mengurangi skor KPI tim HR Service. |
| Implikasi Arsitektur | 1. Kolom `sla_target_hours`, `sla_deadline`, `is_overdue`, dan `priority_level` pada `TrxHrServiceRequest`.<br>2. Background worker berjalan berkala setiap 15 menit mengecek tiket mendekati SLA.<br>3. Menghilangkan bottleneck birokrasi surat yang dapat mengganggu mobilitas dan kesiapan tugas nakes. |

#### `HRD-DEC-142` — Penarikan Nominal Gaji Otomatis dari Payroll Finalized Sub-10 & Approval Supervisor C&B

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-145` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Tata Kelola Penggajian Terkunci (`HRD-DEC-009`); Pencegahan Fraud Pinjaman Perbankan |
| Ringkasan | Pembuatan Surat Keterangan Penghasilan (Salary Certificate) untuk keperluan pengajuan KPR perbankan, visa, atau kredit multiguna dilarang keras menggunakan input nominal bebas oleh pemohon maupun operator HR. Sistem secara otomatis menarik nominal penghasilan riil (rata-rata gaji bruto/netto 3 bulan terakhir atau bulan berjalan) dari entitas slip gaji yang telah disahkan dan berstatus finalized pada Sub-Modul 10 Payroll Processing (`TrxPayrollPayslip` via `INT-HR-56`). Dokumen draf yang dihasilkan wajib melewati gerbang persetujuan (*approval gate*) oleh Supervisor Kompensasi & Benefit atau Manajer SDM sebelum dokumen dapat dibubuhi tanda tangan digital. |
| Implikasi Arsitektur | 1. Integrasi read-only dengan Sub-Modul 10: `IPayrollHistoryQueryService` membaca data slip gaji final pegawai.<br>2. Workflow approval 2-tier: Pemohon (ESS) -> Reviewer C&B -> Approval Manajer SDM.<br>3. Mencegah manipulasi angka slip gaji untuk pengajuan kredit fiktif dan melindungi kredibilitas legal institusi RS. |

#### `HRD-DEC-143` — Pemutakhiran Data Master Profil Otomatis Pasca-Verifikasi Berkas Sah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-146` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Manajemen Data Induk Kepegawaian (Sub-Modul 02 `WorkforceCore`); Single Source of Truth |
| Ringkasan | Untuk permohonan pemutakhiran data pribadi non-transaksional (perubahan nomor rekening bank payroll, status pernikahan, alamat domisili KTP, kontak darurat), staf nakes mengajukan tiket permohonan pemutakhiran di portal ESS dengan wajib melampirkan berkas dokumen digital asli yang sah (scan buku rekening bank, buku nikah, KTP). Petugas HR Service memvalidasi keabsahan fisik/digital dokumen tersebut. Tepat setelah tiket disetujui (`Approved`), sistem secara otomatis mengeksekusi pembaruan data pada entitas induk profil kepegawaian Sub-Modul 02 (`MstWorkforceProfile` dan `TrxEmployeeBankDetail`) tanpa memerlukan pengetikan ulang manual oleh operator HR, lengkap dengan pencatatan audit trail sebelum dan sesudah perubahan. |
| Implikasi Arsitektur | 1. Event listener `OnHrServiceDataCorrectionApproved` memicu update data profil kepegawaian Sub-02.<br>2. Riwayat data lama disimpan ke tabel log `HrdProfileChangeHistory`.<br>3. Menghindari kesalahan pengetikan nomor rekening bank yang berisiko fatal pada saat transfer penggajian bulanan. |

#### `HRD-DEC-144` — Mesin Penomoran Surat Terpusat (Gapless Auto-Numbering) & Template Token Dinamis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-147` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Standar Tata Naskah Dinas Rumah Sakit; Kerapihan Tata Kelola Arsip Legal |
| Ringkasan | Seluruh dokumen dan surat kepegawaian yang diterbitkan sistem wajib menggunakan mesin penomoran otomatis terpusat (*Centralized Auto-Numbering Engine*) yang menjamin urutan nomor surat resmi rumah sakit bersifat unik, berurutan tanpa lompatan (*gapless sequence*), dan terhindar dari nomor surat ganda akibat pembatalan. Format penomoran dikonfigurasi terpusat: `[KODE_DOKUMEN]/RSQ-SDM/[BULAN_ROMAWI]/[TAHUN]/[NO_URUT_4_DIGIT]`. Template dokumen dirancang menggunakan format token variabel dinamis (`{{NamaLengkap}}`, `{{NIP}}`, `{{Jabatan}}`, `{{UnitKerja}}`, `{{MasaKerja}}`, `{{TujuanPermohonan}}`, `{{PejabatPenandatangan}}`). Format draf dokumen dihasilkan secara otomatis oleh sistem tanpa intervensi editor eksternal terpisah (Microsoft Word) guna menjamin konsistensi tata naskah dinas rumah sakit. |
| Implikasi Arsitektur | 1. Tabel master `MstEmployeeDocumentType` menyimpan template HTML/Liquid beserta variabel token yang didukung.<br>2. Komponen `DocumentAutoNumberingService` mengunci baris counter nomor surat dengan transaksi database atomik.<br>3. Standarisasi 100% tata naskah dinas resmi rumah sakit di mata pihak eksternal. |

#### `HRD-DEC-145` — Pengarsipan Abadi E-Dossier Sub-02, Riwayat ESS & Protokol Revokasi Dokumen Sah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-148` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Retensi Arsip Kepegawaian Rumah Sakit; Lingkungan Kerja Nirkertas (*Paperless Hospital*) |
| Ringkasan | Seluruh dokumen kepegawaian yang telah berstatus `Issued` (ditandatangani secara digital dan ber-QR Code) secara otomatis disimpan permanen ke dalam berkas elektronik pegawai (**`Employee E-Dossier` di Sub-Modul 02 `Workforce Core`**) dan langsung dapat diakses/diunduh ulang oleh pegawai bersangkutan di portal ESS pada menu *"Dokumen Saya"*. Dokumen yang telah diterbitkan bersifat kekal (*immutable archive*) dan tidak dapat dihapus dari basis data. Jika di kemudian hari ditemukan kekeliruan administratif atau pemalsuan data pemohon, dokumen tersebut tidak dihapus melainkan dicabut keabsahannya dengan status `Revoked`, di mana pemindaian QR Code publik akan memunculkan banner merah peringatan: *"Dokumen ini telah DICABUT/TIDAK BERLAKU"* beserta tanggal dan alasan pencabutan resmi. |
| Implikasi Arsitektur | 1. Integrasi repositori file: `TrxEmployeeDocumentIssuance` mengaitkan path file PDF ke `MstWorkforceProfileDocument`.<br>2. Fitur pencabutan status dokumen: `POST /api/v1/corporate/hrd/services/documents/{id}/revoke` dengan mandatory catatan alasan pembatalan.<br>3. Menjamin transparansi rekam jejak berkas kepegawaian dan kepatuhan audit hukum. |

---

### 43.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-39` | Format penomoran surat resmi menggunakan format standar `[KODE]/RSQ-SDM/[BULAN_ROMAWI]/[TAHUN]/[NO_URUT]` | Menjaga konsistensi tata naskah dinas rumah sakit | Format dapat disesuaikan per jenis dokumen melalui konfigurasi master dokumen |
| `HRD-ASM-40` | Masa berlaku standar dokumen surat keterangan kerja atau rekomendasi adalah 3 bulan sejak tanggal terbit | Batas waktu wajar kepatuhan administrasi pihak ketiga (Bank/Kedutaan) | Setelah 3 bulan, status dokumen pada halaman verifikasi publik otomatis menampilkan `Expired` |
| `HRD-ASM-41` | PIN 4-digit verifikasi surat penghasilan digenerate otomatis dan dikirimkan secara privat ke akun ESS pegawai pemohon | Menjaga kerahasiaan nominal gaji saat dokumen diserahkan ke pihak luar | Pegawai dapat mengganti atau me-reset PIN jika diperlukan melalui portal ESS |
| `HRD-ASM-42` | Tanda tangan digital pejabat berwenang menggunakan sertifikat elektronik internal rumah sakit atau e-Sign berintegritas hash SHA-256 | Memenuhi keabsahan dokumen elektronik tanpa ketergantungan wajib pada vendor berbayar luar | Mendukung verifikasi integritas berkas terhadap perubahan (*tamper-evident*) |


---

## 44. Pass Wawancara 14: Sub-modul 14 Credentialing, License & Clinical Privilege (Slice `S-C1`)

Pass ini dibuka pada **5 November 2026** untuk merumuskan tata kelola kredensialing tenaga medis dan tenaga kesehatan rumah sakit, verifikasi keabsahan dokumen primer (*Primary Source Verification* - PSV), struktur 3 komite klinis independen, mekanisme rekomendasi Mitra Bestari (*Peer Review*), pengesahan Surat Penugasan Klinis (SPK) dan Rincian Kewenangan Klinis (RKK) oleh Direktur Utama, integrasi penegakan batas kewenangan klinis ke SIMRS/EMR (`INT-HR-69`), tata kelola kewenangan klinis darurat & sementara, serta resolusi final posisi sementara `HRD-DEC-005` menjadi *approved*.

### 44.1 Batas Scope Sub-modul 14

- **Di dalam Scope (`IN-SCOPE`):**
  1. Tata kelola kredensialing terpisah untuk 3 pilar komite profesi rumah sakit: **Komite Medik**, **Komite Keperawatan**, dan **Komite Tenaga Kesehatan Lainnya**.
  2. Verifikasi Keabsahan Sumber Primer (*Primary Source Verification* - PSV) terhadap dokumen legalitas: **STR Seumur Hidup** (KKI / SatuSehat SDMK Kemenkes) dan **SIP 5 Tahunan** (Dinkes/DPMPTSP, maks 3 tempat praktik).
  3. Mekanisme pengajuan kewenangan klinis (*Clinical Privilege*), penilaian kompetensi oleh panel **Mitra Bestari (*Peer Review*)**, dan rapat pleno komite.
  4. Hierarki penerbitan dan pengesahan resmi **Surat Penugasan Klinis (SPK)** dan **Rincian Kewenangan Klinis (RKK)** oleh **Direktur Utama Rumah Sakit**.
  5. Klasifikasi derajat kewenangan klinis: **Mandiri (Level 4)**, **Di Bawah Supervisi (Level 3)**, dan **Tidak Diberikan Kewenangan (Level 1-2)**.
  6. Penegakan batas kewenangan klinis ke sistem pelayanan medis SIMRS/EMR (**`INT-HR-69`**) dengan proteksi *Hard-Stop* dan audit bypass darurat (*emergency override*).
  7. Tata kelola kewenangan khusus: **Kewenangan Sementara (*Temporary Privilege*)** untuk dokter konsultan tamu dan **Kewenangan Darurat (*Emergency Privilege*)** untuk situasi cito kebencanaan.
  8. Siklus masa berlaku SPK/RKK (3 tahun), peringatan dini H-90 kedaluwarsa SIP, serta transisi otomatis ke proses Rekredensialing.

- **Di luar Scope (`OUT-OF-SCOPE`):**
  - Evaluasi Praktik Profesional Berkelanjutan (OPPE) dan Terfokus (FPPE) tahunan (*dikelola di Sub-Modul 15 Performance Management*).
  - Penempatan unit kerja bangsal dan kontrak kerja administratif pegawai (*dikelola di Sub-Modul 05 Onboarding & Lifecycle*).
  - Penghitungan dan pembagian jasa medis tarif tindakan (*dikelola di Sub-Modul 10 Payroll & Jasa Medis*).
  - Eksekusi rekam medis elektronik pasien di ruang rawat (*dikelola di modul EMR Rawat Jalan / Rawat Inap / Bedah Sentral*).

---

### 44.2 Pertanyaan dan Keputusan Approved

#### `HRD-DEC-146` — Verifikasi PSV STR Seumur Hidup KKI/SatuSehat SDMK & Radar Pemantau SIP 5 Tahun H-90 s.d. Fail-Closed H-0

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-149` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | UU No. 17 Tahun 2023 tentang Kesehatan; Standar Akreditasi KARS/STARKES 2024 (KPS 10-12); Tata Kelola Dokumen Praktik Tenaga Medis |
| Ringkasan | Sesuai UU 17/2023, Surat Tanda Registrasi (STR) nakes berlaku seumur hidup dan divalidasi keabsahannya oleh petugas kredensialing melalui mekanisme *Primary Source Verification* (PSV) via portal Konsil Kedokteran Indonesia (KKI) atau SatuSehat SDMK Kemenkes, lengkap dengan pencatatan tautan URL bukti verifikasi dan stempel tanggal audit. Sebaliknya, Surat Izin Praktik (SIP) memiliki masa berlaku 5 tahun dan terikat pada faskes RS. Sistem memasang mesin audit background yang memantau sisa masa berlaku SIP dengan notifikasi berjenjang: H-90, H-60, H-30, dan H-7. Tepat pada tanggal kedaluwarsa SIP (H-0 pukul 00:00), sistem secara otomatis mengeksekusi *fail-closed action*: memblokir penugasan dinas/jaga nakes pada Sub-Modul 06 Roster Scheduling dan menonaktifkan akun order peresepan/tindakan di SIMRS/EMR guna menghindari risiko pidana malpraktik faskes tanpa izin. |
| Implikasi Arsitektur | 1. Kolom `is_psv_verified`, `psv_source_url`, `psv_verified_at`, `psv_verified_by` pada `WfpCredentialLicense`.<br>2. Scheduler `SipExpirationMonitorJob` berjalan harian memicu event `OnSipExpired`.<br>3. Integrasi sync status aktif nakes ke Sub-06 Scheduling (`INT-HR-31`) dan SIMRS IAM (`INT-HR-69`). |

#### `HRD-DEC-147` — Pemisahan Tata Kelola 3 Komite Kredensial Mandiri & Panel Mitra Bestari (*Peer Review*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-150` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Permenkes No. 6 Tahun 2026 tentang Rumah Sakit; Standar Tata Kelola Klinis (*Clinical Governance*) |
| Ringkasan | Sistem memisahkan secara tegas arsitektur alur pengajuan, penelaahan, dan rekomendasi kredensial ke dalam 3 komite mandiri: (1) **Komite Medik:** Dokter Umum, Dokter Gigi, Dokter Spesialis, dan Subspesialis; (2) **Komite Keperawatan:** Tenaga Perawat (Jenjang Karir PK I s.d. PK V) dan Bidan; (3) **Komite Tenaga Kesehatan Lainnya:** Apoteker, TTK, Radiografer, Analis Laboratorium, Fisioterapis, Nutrisionis, dsb. Setiap komite mengelola buku putih (*whitebook*) kompetensi masing-masing. Untuk setiap permohonan kredensial baru atau peningkatan kewenangan klinis, Subkomite Kredensial wajib membentuk panel **Mitra Bestari (*Peer Review*)** beranggotakan minimal 2 orang sejawat seprofesi/subspesialisasi yang sama (internal RS atau pakar kolegium eksternal) untuk memberikan asesmen teknis dan rekomendasi tertulis independen sebelum berkas dibawa ke Rapat Pleno Komite. |
| Implikasi Arsitektur | 1. Tabel master `MstCredentialingCommittee` dengan kode `MEDIK`, `KEPERAWATAN`, `NAKES_LAIN`.<br>2. Model `TrxClinicalPrivilegeAssessment` mencatat panel peer review minimal 2 reviewer.<br>3. Pemisahan hak akses menu dan alur review berbasis role komite masing-masing. |

#### `HRD-DEC-148` — Hierarki Pengesahan SPK & RKK oleh Direktur Utama serta 3 Derajat Supervisi Klinis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-151` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | *Hospital Bylaws*; Tanggung Jawab Hukum Pemilik Faskes; Standar KARS KPS 11 |
| Ringkasan | Kewenangan klinis dokter dan nakes di rumah sakit bersumber dari mandat penugasan Direktur Utama. Penerbitan Surat Penugasan Klinis (SPK) beserta lampiran Rincian Kewenangan Klinis (RKK) wajib disahkan secara tunggal oleh **Direktur Utama Rumah Sakit** berdasarkan surat rekomendasi resmi Ketua Komite terkait. Setiap butir tindakan klinis dalam lampiran RKK diklasifikasikan secara tegas ke dalam 3 derajat kewenangan: (1) **Level 4 — Mandiri (Kewenangan Penuh):** Tenaga medis berwenang melakukan tindakan mandiri tanpa asistensi; (2) **Level 3 — Di Bawah Supervisi:** Tenaga medis berwenang melakukan tindakan hanya dengan pendampingan langsung/tidak langsung dari supervisor yang ditunjuk dalam SPK; (3) **Level 1-2 — Tidak Berwenang (Ditolak):** Tenaga medis dilarang keras melakukan tindakan tersebut di lingkungan rumah sakit. |
| Implikasi Arsitektur | 1. Model `WfpClinicalPrivilege` mencatat `supervision_level` enum (`Independent`, `UnderSupervision`, `Denied`).<br>2. Workflow pengesahan SPK/RKK berjenjang: Pengusul -> Subkomite -> Ketua Komite -> Direktur Pelayanan -> Disahkan Direktur Utama.<br>3. Mencegah tindakan medis berisiko tinggi tanpa pengawasan supervisor yang kompeten. |

#### `HRD-DEC-149` — Resolusi Final `HRD-DEC-005`: Penegakan Hard-Stop Bertingkat di SIMRS EMR (`INT-HR-69`) & Life-Saving Override

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-152`, menutup tuntas posisi sementara `HRD-DEC-005` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Penuntasan Posisi Sementara `HRD-DEC-005`; Keselamatan Pasien (*Patient Safety Invariant*); Standar Pelayanan Medis STARKES 2024 |
| Ringkasan | Keputusan `HRD-DEC-005` yang semula berstatus *draft/fail-open* kini **DITUTUP DAN DISETUJUI SECARA FINAL** menjadi protokol penegakan wewenang klinis bertingkat (*Tiered Clinical Gate*) via integrasi API real-time `INT-HR-69`: (1) **Tindakan Tidak Berwenang:** Sistem SIMRS/EMR menerapkan **Hard-Stop (Blokir Keras)** — tombol simpan/order dinonaktifkan dengan peringatan penolakan; (2) **Tindakan Di Bawah Supervisi:** Sistem mengizinkan permohonan order, namun status order berstatus *Pending Co-Signature* dan wajib disetujui digital oleh dokter supervisor dalam kurun waktu 24 jam sebelum tindakan elektif invasif dijalankan; (3) **Pengecualian Darurat (*Life-Saving Emergency Override*):** Tersedia tombol bypass darurat khusus dengan wajib mengisi teks justifikasi medis klinis cito; audit trail otomatis dibubuhkan dan notifikasi peringatan insiden seketika dikirimkan ke Ketua Komite Medik dan Komite Mutu & Keselamatan Pasien (KMKP) untuk diaudit dalam tempo 24 jam. |
| Implikasi Arsitektur | 1. Status `HRD-DEC-005` dinaikkan menjadi `approved`.<br>2. Endpoint performa tinggi `POST /api/v1/corporate/hrd/clinical-privileges/validate-gate` (latensi < 50ms, response ber-cache Redis).<br>3. Tabel log `TrxClinicalPrivilegeEmergencyOverrideLog` mencatat seluruh kejadian bypass darurat. |

#### `HRD-DEC-150` — Tata Kelola Kewenangan Klinis Sementara (*Temporary Privilege*) & Kewenangan Darurat (*Emergency Privilege*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-153` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Penanganan Darurat Bencana Medis; Kunjungan Dokter Ahli Konsultan Luar Kota (*Proctoring*) |
| Ringkasan | Rumah sakit menyediakan 2 jalur cepat resmi penugasan klinis: (1) **Temporary Clinical Privilege (Kewenangan Sementara):** Diberikan kepada dokter konsultan tamu/proctoring dari luar faskes yang memiliki STR dan SIP aktif faskes asal. Draf RKK diverifikasi oleh Ketua Komite Medik dan disahkan Direktur Utama untuk masa berlaku spesifik (maksimal 3 bulan, dapat diperpanjang 1 kali untuk 3 bulan); (2) **Emergency Clinical Privilege (Kewenangan Darurat):** Diberikan dalam situasi bencana massal, lonjakan wabah luar biasa (KLB), atau kondisi darurat cito. Diberikan instan oleh Direktur Pelayanan Medik atas persetujuan darurat dengan masa berlaku maksimal **48 s.d. 72 jam**, terbatas khusus untuk tindakan medis penyelamatan nyawa (*life-saving*), dan wajib dilaporkan secara administratif ke Komite Medik dalam kurun waktu 7 hari kerja. |
| Implikasi Arsitektur | 1. Kolom `privilege_nature` enum (`Regular`, `Temporary`, `Emergency`) pada `WfpClinicalPrivilege`.<br>2. Alur bypass rapat komite untuk tipe `Emergency` dengan otorisasi tunggal Direktur Pelayanan Medik.<br>3. Masa kedaluwarsa otomatis terkunci 72 jam untuk emergency privilege. |

#### `HRD-DEC-151` — Siklus SPK/RKK 3 Tahun, Radar Rekredensialing H-90, dan Penangguhan Otomatis (*Suspended*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-154` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 5 November 2026 |
| Evidence | Standar Akreditasi KARS KPS 11 (Evaluasi Praktik Profesional & Rekredensialing Berkala); Siklus Kewenangan 3 Tahunan |
| Ringkasan | Masa berlaku Surat Penugasan Klinis (SPK) dan Rincian Kewenangan Klinis (RKK) dikunci standar selama **3 tahun** sejak tanggal pengesahan Direktur Utama. Sistem mengirimkan peringatan otomatis kepada nakes dan sekretariat komite pada **H-90, H-60, dan H-30** sebelum kedaluwarsa. Pada H-60, sistem otomatis menginisiasi draf *Recredentialing Application* di portal staf medis dengan menarik riwayat RKK aktif serta ringkasan evaluasi kinerja klinis OPPE dari Sub-Modul 15 (`INT-HR-70`). Apabila hingga tanggal jatuh tempo (H-0 pukul 00:00) SPK/RKK baru belum disahkan Direktur Utama, status kewenangan klinis nakes otomatis berubah menjadi **`Suspended` (Ditangguhkan)**; dokter tidak dapat memberikan pelayanan mandiri dan seluruh order klinis wajib didampingi supervisor hingga SPK/RKK baru disahkan. |
| Implikasi Arsitektur | 1. Kolom `effective_start_date`, `effective_end_date`, `is_suspended` pada `WfpClinicalPrivilege`.<br>2. Worker otomatis `RecredentialingReminderJob` membuat draf `TrxRecredentialingApplication`.<br>3. Mencegah terjadinya kekosongan hukum penugasan klinis yang dapat menggugurkan klaim BPJS/Asuransi. |

---

### 44.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-43` | Masa berlaku STR seumur hidup dicatat dengan nilai `valid_until = NULL` atau tanggal infinity `9999-12-31` | Mengakomodasi ketentuan UU 17/2023 tanpa merusak skema tanggal not-null | Kolom `is_lifetime` boolean menjadi filter utama pengecekan kedaluwarsa |
| `HRD-ASM-44` | Panel Mitra Bestari terdiri dari minimal 2 anggota reviewer untuk tindakan bedah/spesialistik | Standar baku peer review kredensial komite medik rumah sakit | Jumlah reviewer dapat disesuaikan pada buku putih tindakan berisiko rendah |
| `HRD-ASM-45` | Response API penegakan kewenangan klinis `INT-HR-69` disimpan di distributed cache (Redis) dengan TTL 15 menit dan invalidasi instan saat SPK/RKK berubah | Memenuhi batas latensi < 50ms saat dipanggil ratusan kali per menit oleh SIMRS/EMR | Jika cache down, fallback langsung melakukan query database dengan index komposit |
| `HRD-ASM-46` | Penangguhan (*Suspension*) kewenangan klinis pada H-0 tidak serta merta memutus hubungan kerja pegawai administratif | Membedakan antara relasi kepegawaian administratif (Sub-05) dengan izin pelayanan medis klinis | Nakes tetap berstatus karyawan namun dialihkan ke tugas administratif non-pelayanan klinis |


---

## 45. Pass Wawancara 15: Sub-modul 15 OPPE, FPPE & Recredentialing (Slice `S-C1-OPPE`)

Pass ini dibuka pada **6 November 2026** untuk merumuskan arsitektur dan tata kelola evaluasi praktik profesional tenaga medis rumah sakit, mencakup evaluasi berkala berkelanjutan (*Ongoing Professional Practice Evaluation* - OPPE), evaluasi terfokus intensif (*Focused Professional Practice Evaluation* - FPPE), kerahasiaan rekam jejak telaah sejawat (*Peer Review Privilege*), serta agregasi rapor 3 tahun menuju proses Rekredensialing berkala penugasan klinis Direktur Utama.

### 45.1 Batas Scope Sub-modul 15

- **Di dalam Scope (`IN-SCOPE`):**
  1. **OPPE (*Ongoing Professional Practice Evaluation*)**: Evaluasi Praktik Profesional Berkelanjutan secara periodik (tahunan dengan tinjauan antara per semester) berbasis 6 pilar kompetensi: *Patient Care*, *Medical Knowledge*, *Practice-Based Learning & Improvement*, *Interpersonal Skills*, *Professionalism*, dan *Systems-Based Practice*.
  2. Integrasi penarikan indikator mutu praktik klinis dari data operasional SIMRS/EMR dan Komite Mutu & Keselamatan Pasien (KMKP): volume kasus, kepatuhan *Clinical Pathway*, kelengkapan resume medis 1x24 jam, angka komplikasi bedah, kejadian tidak diharapkan (KTD/KNC), dan kepatuhan formularium obat.
  3. **FPPE (*Focused Professional Practice Evaluation*)**: Evaluasi Praktik Profesional Terfokus dengan jangka waktu dan target spesifik, baik untuk staf medis/perawat baru, dokter yang mengajukan penambahan prosedur baru (*proctoring*), maupun dokter yang mengalami pemicu insiden (*red flag triggers* / komplikasi abnormal).
  4. Tata kelola kerahasiaan data rekam kinerja klinis (*Peer Review Confidentiality*) yang terlindung dari akses publik maupun staf administratif non-medis.
  5. **Rekredensialing Berkala (Siklus 3 Tahunan)**: Agregasi rapor kumulatif OPPE tahun 1–3, rekomendasi evaluasi FPPE, status kelayakan kesehatan fisik/mental (*Medical Fitness*), dan persidangan komite profesi sebelum perpanjangan SPK/RKK disahkan oleh Direktur Utama RS.
  6. Pembaruan otomatis status kewenangan klinis pasca-rekredensialing (Perpanjang Mandiri, Diberikan Supervisi/Restricted, atau Dicabut) ke registri wewenang Sub-14 dan gerbang SIMRS/EMR (`INT-HR-69`).

- **Di luar Scope (`OUT-OF-SCOPE`):**
  - Penilaian KPI tahunan kinerja administratif kepegawaian umum (*dikelola di Sub-Modul 17 Performance Management*).
  - Verifikasi keabsahan primer (PSV) dokumen legalitas STR seumur hidup dan SIP 5 tahun (*dikelola di Sub-Modul 14*).
  - Investigasi pelanggaran disiplin kerja umum dan surat peringatan ketenagakerjaan SP1–SP3 (*dikelola di Sub-Modul 19 Employee Relation*).
  - Penghitungan remunerasi dan jasa medis tarif tindakan dokter (*dikelola di Sub-Modul 10 Payroll & Jasa Medis*).

---

### 45.2 Pertanyaan dan Keputusan Approved

#### `HRD-DEC-152` — Siklus Evaluasi OPPE Tahunan / Semesteran Berbasis 60% Data SIMRS/KMKP + 40% Kualitatif SMF

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-155` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Akreditasi KARS STARKES 2024 (KPS 12); Permenkes No. 6 Tahun 2026; 6 Pilar Kompetensi ACGME/KARS |
| Ringkasan | Evaluasi Praktik Profesional Berkelanjutan (OPPE) diselenggarakan dalam siklus tahunan resmi, didampingi tinjauan antara (*interim checkpoint*) per semester. Sistem menerapkan model penilaian semi-otomatis hibrida dengan pembobotan baku: **60% Indikator Kuantitatif Terintegrasi SIMRS/KMKP** dan **40% Evaluasi Kualitatif Peer Review SMF/Komite**. Data kuantitatif ditarik otomatis dari modul pelayanan klinis (volume tindakan, kepatuhan *Clinical Pathway*, kelengkapan resume medis EMR 1x24 jam, kepatuhan resep formularium RS, dan angka insiden keselamatan KTD/KNC). Data kualitatif dinilai oleh Kepala Kelompok Staf Medis (KSM) dan Ketua Subkomite Mutu Profesi mencakup etika profesionalisme, kerjasama tim asuhan interprofesional, dan partisipasi audit medis/mortalitas. |
| Implikasi Arsitektur | 1. Model `MstOppeMetricCatalog` dan `TrxOppeStaffEvaluationDetail`.<br>2. Integrasi background bus `INT-HR-73` dengan SIMRS & KMKP.<br>3. Mencegah subjektivitas penilaian kinerja tenaga medis dengan bukti data empiris pelayanan riil. |

#### `HRD-DEC-153` — Ambang Pemicu Kritis (*Triggers & Red Flags*) Otomatis untuk Pelaksanaan FPPE

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-156` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Manajemen Risiko Klinis Rumah Sakit; Standar KARS KPS 12.1 (Evaluasi Terfokus); Keselamatan Pasien |
| Ringkasan | Sistem memasang alarm pemantau otomatis yang secara seketika memicu status **FPPE Triggered** bagi tenaga medis apabila memenuhi salah satu dari 4 kondisi batas kritis: (1) **Insiden Sentinel Keselamatan Pasien:** Terjadi 1 kali insiden sentinel (kematian tidak terduga, cedera permanen, operasi salah sisi/pasien); (2) **Lonjakan Komplikasi Tindakan Bedah:** Angka komplikasi tindakan bedah/prosedur invasif melampaui 2 standar deviasi (> 2 SD) dari rata-rata rekan sejawat di SMF yang sama dalam 3 bulan berturut-turut; (3) **Keterlambatan Dokumentasi EMR Kronis:** Persentase resume medis pasien pulang yang belum lengkap dalam > 48 jam mencapai > 20% selama 2 bulan berturut-turut; (4) **Rekomendasi Etik/Disiplin:** Laporan resmi hasil sidang Subkomite Etik & Disiplin Profesi. Ketika pemicu aktif, sistem menerbitkan notifikasi rahasia ke Ketua Komite Medik dan Direktur Pelayanan Medik untuk menetapkan rencana FPPE dalam 7 hari kerja. |
| Implikasi Arsitektur | 1. Worker `FppeTriggerDetectionJob` berjalan mingguan mengevaluasi metrik komplikasi.<br>2. Model `TrxFppeEngagement` dengan kolom `trigger_source` enum.<br>3. Memberikan intervensi cepat sebelum terjadinya malpraktik medis berulang. |

#### `HRD-DEC-154` — Protokol FPPE Proctoring Dokter Baru (3 Bulan / 10 Kasus) & Prosedur Baru (6 Bulan / 5 Kasus)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-157` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Kredensial KARS KPS 10-12; Tata Kelola Pendampingan Klinis (*Proctoring / Clinical Mentoring*) |
| Ringkasan | Pelaksanaan FPPE non-insiden (adaptasi dan perluasan wewenang) diatur dengan kriteria ganda (batas waktu dan kuota kasus): (1) **Dokter Spesialis Baru (Initial FPPE):** Diberikan masa adaptasi klinis selama **3 bulan** dengan kewajiban minimal mengevaluasi **10 kasus klinis pertama** di bawah supervisi dokter senior yang ditunjuk KSM; (2) **Permohonan Prosedur Klinis Baru (New Privilege FPPE):** Dokter diberikan kewenangan klinis sementara berstatus Level 3 (Supervisi/Proctoring) selama **minimal 6 bulan atau minimal 5 kasus mandiri terdokumentasi** didampingi dokter proctor senior bersertifikat. Tepat setelah kuota kasus tercapai dan masa pemantauan selesai, dokter supervisor mengunggah lembar evaluasi proctoring, dan Ketua Komite menyidangkan pengesahan peningkatan wewenang menjadi Mandiri Penuh (Level 4). |
| Implikasi Arsitektur | 1. Model `TrxFppeCaseLog` mencatat setiap kasus yang diawasi proctor lengkap dengan no rekam medis.<br>2. Transisi wewenang otomatis memanggil endpoint promosi Level 4 pada Sub-14.<br>3. Menjamin dokter menguasai teknologi/teknik operasi baru secara aman di fasilitas rumah sakit. |

#### `HRD-DEC-155` — Sistem Rapor Komposit 3 Tahun Rekredensialing (25%-35%-40%) & Kategori Hijau/Kuning/Merah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-158` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Siklus Penugasan Klinis 3 Tahunan; Standar KARS KPS 13 (Rekredensialing); Evaluasi Kinerja Berbobot Waktu |
| Ringkasan | Pada H-60 sebelum masa berlaku SPK 3 tahun berakhir, sistem mengagregasikan seluruh nilai evaluasi OPPE menjadi **Skor Komposit Rekredensialing (0–100)** dengan pembobotan progresif: Tahun ke-1 (25%), Tahun ke-2 (35%), dan Tahun ke-3 (40%) guna merefleksikan mutu performa klinis terkini. Hasilnya dikelompokkan ke dalam 3 kategori kelayakan: (1) **Kategori Hijau (Skor >= 80 & Bebas Kasus Sentinel/FPPE Aktif):** Berkas dinyatakan *Fast-Track*, langsung direkomendasikan perpanjangan penuh 3 tahun tanpa sidang khusus; (2) **Kategori Kuning (Skor 65–79 atau Ada Catatan Kepatuhan EMR/CP):** Dokter wajib menjalani wawancara klarifikasi dengan Subkomite Kredensial dan dapat diperpanjang dengan catatan pembinaan kompetensi; (3) **Kategori Merah (Skor < 65 atau Gagal FPPE / Sanksi Etik):** Berkas dialihkan ke Sidang Pleno Khusus Komite Medik untuk diputuskan pembatasan wewenang (*restricted*), supervisi ulang, atau penolakan perpanjangan SPK. |
| Implikasi Arsitektur | 1. Service `RecredentialingEligibilityCalculator` menghitung skor komposit terbobot.<br>2. Kolom `composite_score` dan `eligibility_tier` pada `TrxRecredentialingApplication`.<br>3. Mencegah perpanjangan otomatis (*rubber-stamping*) tanpa evaluasi performa klinis yang sahih. |

#### `HRD-DEC-156` — Kerahasiaan Ketat Mutu Klinis (*Peer Review Privilege*), Akses Terisolasi & Read-Audit Logging

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-159` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Prinsip Kerahasiaan Audit Medis (*Peer Review Privilege*); Perlindungan Data Medis Sensitif UU 17/2023; Budaya Keselamatan (*Just Culture*) |
| Ringkasan | Seluruh dokumen dan data evaluasi OPPE, kasus FPPE, komplikasi bedah, insiden KTD, dan catatan telaah sejawat dinyatakan sebagai dokumen rahasia tata kelola mutu rumah sakit (*Confidential Peer Review Records*) dan **DILARANG KERAS DIAKSES** oleh staf umum HRD, staf keuangan, maupun rekan sejawat di luar struktur komite penilai. Hak akses dibatasi eksklusif hanya untuk: (1) Dokter bersangkutan (hanya melihat rapor miliknya sendiri via ESS); (2) Kepala SMF/KSM terkait; (3) Anggota Subkomite Mutu Profesi & Kredensial Komite Terkait; (4) Direktur Pelayanan Medik & Direktur Utama RS. Setiap pemanggilan API pembacaan data rapor klinis (*GET request*) wajib dicatat dalam tabel audit keamanan permanen `HrdClinicalPeerReviewAuditLog` (*tamper-proof*) dengan mencatat User ID, IP Address, waktu akses, dan alasan pembacaan. |
| Implikasi Arsitektur | 1. Atribut otorisasi ketat `[AccessPermission("Clinical_PeerReview", "ViewSensitive")]`.<br>2. Middleware audit `ClinicalPeerReviewAuditFilter` mencatat setiap aksi pembacaan data OPPE/FPPE.<br>3. Menjamin keterbukaan pelaporan insiden medis tanpa ketakutan ancaman hukum yang keliru. |

#### `HRD-DEC-157` — Otomasi 4 Putusan Rekredensialing ke Status RKK Sub-14 & Gerbang SIMRS (`INT-HR-69`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-160` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Integrasi Tata Kelola Kredensial & SIMRS; Real-Time Hospital Clinical Governance |
| Ringkasan | Sistem mendukung 4 variasi putusan akhir sidang rekredensialing yang secara otomatis menyinkronkan status kewenangan di Sub-14 dan gerbang SIMRS EMR via `INT-HR-69` tepat setelah SPK baru disahkan Direktur Utama: (1) **Perpanjangan Penuh (Renewed As-Is):** Masa berlaku SPK diperpanjang 3 tahun, seluruh wewenang mandiri Level 4 tetap aktif di SIMRS; (2) **Peningkatan Kewenangan (Upgraded Privilege):** Tindakan yang lulus masa FPPE proctoring dinaikkan menjadi Level 4 Mandiri, izin order SIMRS seketika terbuka penuh; (3) **Pembatasan Kewenangan (Restricted / Downgraded to Supervised):** Butir tindakan yang mutunya bermasalah diturunkan menjadi Level 3 Supervisi; SIMRS seketika menahan order tindakan tersebut dan mewajibkan co-signature supervisor dalam 24 jam; (4) **Pencabutan Kewenangan (Revoked / Terminated Privilege):** Butir tindakan yang membahayakan pasien dicabut (Level 1-2); SIMRS seketika menerapkan *Hard-Stop* (Blokir Mutlak) untuk order tindakan tersebut. |
| Implikasi Arsitektur | 1. Event listener `OnRecredentialingFinalizedIntegrationEvent` memicu pembaruan `wfp_clinical_privileges`.<br>2. Invalidasi cache Redis gate SIMRS (`INT-HR-69`) secara instan.<br>3. Menghilangkan ketergantungan pada instruksi memo kertas manual ke tim IT rumah sakit. |

---

### 45.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-47` | Indikator kuantitatif OPPE dihitung secara agregat bulanan oleh worker latar belakang untuk mengurangi beban komputasi saat query rapor tahunan | Mencegah pembacaan langsung jutaan baris rekam medis EMR pada saat sidang pleno komite | Data agregat diperbarui setiap tanggal 1 bulan berikutnya |
| `HRD-ASM-48` | Batas minimal kepatuhan resume medis EMR 1x24 jam adalah 85% untuk memenuhi kategori Hijau rekredensialing | Standar Akreditasi KARS STARKES dan Pelayanan Minimal RS | Dokter dengan kepatuhan < 85% masuk kategori Kuning untuk pembinaan |
| `HRD-ASM-49` | Masa berlaku status FPPE dibatasi maksimal 6 bulan; jika dalam 6 bulan target kasus belum tercapai, komite wajib mengevaluasi kelanjutan proctoring | Mencegah status gantung penugasan klinis dokter yang tidak tuntas | Jika masa habis tanpa perpanjangan resmi, tindakan terkait otomatis beralih ke Ditolak |
| `HRD-ASM-50` | Pemeriksaan kesehatan fisik dan mental (*Medical Fitness*) wajib dilampirkan dari hasil Medical Check-Up (MCU) berkala K3RS Sub-18 sebelum berkas rekredensialing disahkan | Standar keselamatan pasien: dokter yang berpraktik wajib sehat jasmani dan rohani | Bila ada keterbatasan kesehatan medis tertentu, wewenang klinis disesuaikan |

---

## 46. Pass Wawancara 16: Sub-Modul 16 Learning, Training & Competency (`S-C2`)

### 46.1 Batasan Ruang Lingkup (Scope Boundaries)
- **Di dalam Scope (`S-C2`):**
  1. Standar Pelatihan Wajib Akreditasi RS (KARS / STARKES 2024: KPS 8 & 8.1): BHD/BLS, PPI, Patient Safety (SKP), K3RS & Code Red, serta Komunikasi Efektif (SBAR) bagi 100% staf dengan siklus resertifikasi berkala.
  2. Pelatihan Klinis Khusus Unit Berisiko Tinggi (ICU/NICU/PICU: Ventilator, CVC, ACLS; OK: Perioperatif; IGD: ATLS, Triase ATS/ESI; Hemodialisis: Dialisis bersertifikat Pernefri).
  3. Pemisahan tegas jam presensi kehadiran diklat (*attendance*) dengan kelulusan asesmen kompetensi klinis (*competency achieved*) via pre-test, post-test, dan simulasi keterampilan langsung (*OSCE*).
  4. Radar kedaluwarsa sertifikat kompetensi (H-90, H-60, H-30) dan protokol pengamanan dinas bagi nakes dengan sertifikat kritis kedaluwarsa.
  5. Training Needs Analysis (TNA), Rencana Pelatihan Tahunan Diklat RS, pengajuan pelatihan eksternal via ESS, kontrol anggaran Diklat (`TrxTrainingBudget`), dan komitmen ikatan dinas.
  6. Modul pencatatan portofolio perolehan Satuan Kredit Profesi (SKP) Kemenkes terhubung Plataran Sehat / SatuSehat SDMK untuk kesiapan perpanjangan SIP 5 tahun.
- **Di luar Scope (Modul Lain):**
  1. Audit keabsahan primer (PSV) STR seumur hidup & SIP 5 tahun (milik Sub-14 Credentialing `S-C1`).
  2. Evaluasi praktik klinis langsung terhadap rekam medis & audit sentinel (milik Sub-15 OPPE/FPPE `S-C1-OPPE`).
  3. Penilaian KPI kinerja tahunan umum karyawan non-klinis (milik Sub-17 Performance Management `S-C3`).
  4. Penggajian / honorarium instruktur diklat internal/eksternal (milik Sub-10 Payroll / Sub-11 Restitusi & Finance).
  5. Pemeriksaan kesehatan berkala (MCU) dan imunisasi nakes (milik Sub-18 K3RS).

---

### 46.2 Keputusan Bisnis yang Disetujui (Approved Decisions)

#### `HRD-DEC-158` — Kebijakan Pelatihan Wajib Akreditasi RS 100% Staf & Siklus Resertifikasi 2 Tahun

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-161` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Akreditasi RS KARS STARKES 2024 (KPS 8 & 8.1); Regulasi Keselamatan Pasien & K3RS |
| Ringkasan | Seluruh pegawai rumah sakit (100% staf: tenaga medis, keperawatan, penunjang klinis, administrasi, hingga tenaga alih daya/outsourcing) diwajibkan mengikuti dan lulus 5 materi Pelatihan Wajib Akreditasi RS: (1) Bantuan Hidup Dasar (BHD/BLS); (2) Pencegahan & Pengendalian Infeksi (PPI); (3) Keselamatan Pasien Rumah Sakit (SKP); (4) K3RS & Penanggulangan Kebakaran (Fire Safety / Code Red); (5) Komunikasi Efektif (SBAR). Masa berlaku sertifikasi dikunci tepat **2 tahun (24 bulan)** sejak tanggal kelulusan. Sistem secara otomatis mengaktifkan radar pemantau kedaluwarsa pada **H-90, H-60, dan H-30** sebelum tanggal jatuh tempo untuk menerbitkan notifikasi ke pegawai, Kepala Unit, dan Bagian Diklat guna menjadwalkan keikutsertaan pelatihan penyegaran (*refresher retraining*). |
| Implikasi Arsitektur | 1. Konfigurasi `MstMandatoryTrainingRule` menetapkan `ValidityMonths = 24` dan `TargetStaffScope = ALL_EMPLOYEES`.<br>2. Scheduler `MandatoryTrainingExpirationJob` memindai tanggal kedaluwarsa sertifikat setiap hari pukul 02:00.<br>3. Mencegah temuan mayor ketidakpatuhan survei akreditasi rumah sakit. |

#### `HRD-DEC-159` — Pemisahan Jam Kehadiran Diklat vs Kelulusan Asesmen Keterampilan Klinis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-162` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Mutu Pendidikan & Pelatihan Tenaga Medis; Evaluasi Praktik Simulasi Klinis (OSCE) |
| Ringkasan | Sistem memisahkan secara tegas antara data kehadiran (*Attendance*) dengan status kelulusan kompetensi (*Competency Achieved*). Kehadiran 100% pada sesi kelas/workshop tidak otomatis meluluskan kompetensi pegawai. Sertifikat kompetensi dan pembaruan profil keahlian pegawai hanya dapat disahkan apabila memenuhi dua syarat kumulatif: (1) **Presensi Kehadiran:** Minimal 80% untuk diklat umum dan 100% untuk pelatihan klinis spesifik; DAN (2) **Kelulusan Asesmen:** Lulus ujian tertulis post-test dengan skor minimal 75.0 (non-klinis) atau 80.0 (klinis) serta lulus ujian simulasi keterampilan klinis langsung (*OSCE / Clinical Skill Simulation*) yang dinilai dan ditandatangani secara digital oleh Trainer/Assessor internal tersertifikasi. |
| Implikasi Arsitektur | 1. Entitas `TrxTrainingAttendance` mencatat log kehadiran fisik/virtual peserta.<br>2. Entitas `TrxTrainingAssessment` mencatat nilai pre-test, post-test, dan rubrik skor simulasi OSCE.<br>3. Status sertifikat `TrxTrainingCertificate` hanya terbit jika `IsAttendanceQualified == true` dan `IsAssessmentPassed == true`. |

#### `HRD-DEC-160` — Pengamanan Operasional Shift Dinas Saat Sertifikat Pelatihan Wajib Kedaluwarsa

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-163` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Mitigasi Risiko Malpraktik & Keselamatan Pasien; Kontinuitas Pelayanan Rawat Inap RS |
| Ringkasan | Penerapan pengamanan operasional bertingkat (*Conditional Safeguard*) terhadap sertifikat pelatihan wajib yang kedaluwarsa: (1) **Fase Peringatan Dini (H-30):** Sistem menerbitkan peringatan keras prioritas tinggi ke portal ESS nakes dan dashboard Kepala Ruangan/KSM; (2) **Fase Kedaluwarsa (H-0):** Jika hingga jam 00:00 tanggal jatuh tempo sertifikat kritis (BHD, ACLS, PPI) belum diperbarui, status kerja nakes di-flag *Overdue Mandatory Training*. Sistem **TIDAK** memblokir total kehadiran nakes (demi mencegah kekosongan tenaga medis mendadak), melainkan menerapkan pengamanan bersyarat: nakes dilarang bertugas secara mandiri dan wajib didampingi perawat/dokter senior bersertifikat aktif (*buddy system*), jadwal roster di Sub-06 (`S-B4`) menampilkan indikator kuning pendampingan wajib, serta notifikasi eskalasi dikirimkan ke Subkomite Kredensial untuk peninjauan kewenangan klinis. |
| Implikasi Arsitektur | 1. Event `OnMandatoryTrainingExpiredIntegrationEvent` dikirimkan ke Sub-06 Scheduling.<br>2. Penanda status `IsMandatoryTrainingCompliant` pada profil kepegawaian nakes.<br>3. Melindungi rumah sakit dari risiko hukum malpraktik tanpa melumpuhkan jadwal dinas IGD/ICU. |

#### `HRD-DEC-161` — Integrasi Prasyarat Kompetensi Diklat ke Modul Kredensialing Sub-14 & OPPE Sub-15

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-164` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Kredensial KARS KPS 10-12; Integrasi Portofolio Berkelanjutan e-Dossier |
| Ringkasan | Modul Diklat Sub-16 terintegrasi langsung dengan modul Kredensialing Sub-14 (`S-C1`) dan Kinerja Klinis OPPE Sub-15 (`S-C1-OPPE`): (1) **Prerequisite Gate Kredensialing:** Setiap permohonan Rincian Kewenangan Klinis (RKK) di Sub-14 yang mensyaratkan pelatihan spesifik (misal sertifikat hemodialisis Pernefri, sertifikat bronkoskopi, sertifikat kemoterapi) secara otomatis divalidasi keaktifan sertifikatnya terhadap pangkalan data Diklat Sub-16; (2) **Auto-Arsip e-Dossier:** Setiap sertifikat kompetensi yang disahkan otomatis masuk ke repositori e-Dossier abadi pegawai di Sub-02 (`mst_workforce_profile_documents`); (3) **Input Rapor OPPE Sub-15:** Kelulusan pelatihan dan partisipasi CPD otomatis menyumbang poin pemenuhan kompetensi pada pilar *Medical Knowledge* evaluasi praktik profesional berkelanjutan. |
| Implikasi Arsitektur | 1. Service `ICompetencyPrerequisiteGateService` dipanggil oleh modul Kredensialing saat evaluasi checklist RKK.<br>2. Integrasi penyediaan data pelatihan via `IOppePerformanceQueryService` ke Sub-15.<br>3. Meniadakan proses manual scan dan upload berulang dokumen sertifikat oleh tenaga medis. |

#### `HRD-DEC-162` — Tata Kelola Pengajuan Pelatihan Eksternal, Anggaran Diklat & Ikatan Dinas

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-165` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Efisiensi Anggaran Operasional Rumah Sakit; Kebijakan Retensi SDM Medis & Ikatan Dinas |
| Ringkasan | Pengajuan pelatihan/fellowship eksternal yang dibiayai rumah sakit diatur secara transparan dengan alur berjenjang: (1) Pegawai mengajukan proposal via portal ESS; (2) Sistem memvalidasi ketersediaan pagu anggaran unit Diklat (`TrxTrainingBudget`); (3) Verifikasi kesiapan substitusi jadwal dinas oleh Kepala Ruangan/KSM dan persetujuan Direktur SDM; (4) **Otomasi Ikatan Dinas:** Untuk pelatihan eksternal dengan nilai investasi tinggi (biaya pendaftaran & akomodasi > Rp 10.000.000 ATAU durasi meninggalkan dinas > 1 bulan), sistem secara otomatis menerbitkan dokumen **Perjanjian Ikatan Dinas / Retensi Kerja** (durasi 1 hingga 2 tahun) yang disahkan melalui tanda tangan digital dan terintegrasi langsung ke masa kontrak kerja pegawai di Sub-05 (`S-C4-ONB`). Apabila pegawai mengajukan resign sebelum masa ikatan dinas berakhir, modul Offboarding Sub-20 otomatis menghitung kewajiban penalti ganti rugi biaya diklat. |
| Implikasi Arsitektur | 1. Entitas `TrxTrainingEnrollmentRequest` mencakup kolom anggaran yang diajukan dan persetujuan komite diklat.<br>2. Relasi ke `HrdEmploymentContract` untuk pencatatan klausul adendum ikatan dinas.<br>3. Mencegah kebocoran anggaran pelatihan dan melindungi investasi modal manusia (*human capital*) rumah sakit. |

#### `HRD-DEC-163` — Pencatatan Portofolio Satuan Kredit Profesi (SKP) Kemenkes Terintegrasi Plataran Sehat

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-166` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | UU Kesehatan No. 17 Tahun 2023; Permenkes 13 Tahun 2025; Platform LMS Kemenkes Plataran Sehat |
| Ringkasan | Sistem menyediakan modul pencatatan dan pelacakan perolehan Satuan Kredit Profesi (SKP) bagi seluruh profesi nakes (Dokter, Dokter Gigi, Perawat, Bidan, Apoteker, ATLM, dll.): (1) **Kategori SKP Kemenkes:** Pencatatan dikelompokkan ke dalam 3 ranah resmi: SKP Pembelajaran (kursus/workshop/webinar), SKP Pelayanan (asuhan klinis harian), dan SKP Pengabdian Masyarakat/Profesi; (2) **Pelacakan Target SKP 5 Tahun:** Dashboard portal nakes menyajikan visualisasi progres ketercapaian target SKP (misal: 25/50 SKP terpenuhi) menjelang siklus perpanjangan SIP 5 tahun di Sub-14; (3) **Verifikasi Sertifikat Plataran Sehat:** Setiap kegiatan diklat eksternal/internal mencatat Nomor SK Kemenkes/Kolegium, jumlah perolehan SKP resmi, dan URL/ID verifikasi sertifikat digital Plataran Sehat Kemenkes. |
| Implikasi Arsitektur | 1. Kolom `skp_points`, `skp_category`, `kemenkes_accreditation_number`, dan `plataran_sehat_certificate_id` pada `TrxTrainingCertificate`.<br>2. Dashboard visual tracker SKP di ESS portal tenaga medis.<br>3. Menjamin nakes selalu siap dan memenuhi syarat administratif saat jadwal perpanjangan SIP tiba. |

---

### 46.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-51` | Nilai ambang batas minimal kelulusan post-test tertulis untuk pelatihan klinis rumah sakit adalah 80.0, sedangkan pelatihan umum non-klinis adalah 75.0 | Standar akreditasi keselamatan asuhan klinis menuntut pemahaman teori yang lebih tinggi bagi tenaga medis | Peserta dengan nilai di bawah ambang batas wajib mengikuti remedial test |
| `HRD-ASM-52` | Masa berlaku sertifikat pelatihan klinis spesifik (seperti BHD, ACLS, ATLS, PPI) dibatasi 2 tahun, sedangkan orientasi umum karyawan berlaku seumur hidup selama bekerja di RS | Protokol resertifikasi KARS/AHA/Kemenkes mewajibkan penyegaran berkala tindakan resusitasi dan pengendalian infeksi | Sertifikat klinis yang tidak diperbarui dalam 2 tahun akan kehilangan validitasnya di sistem |
| `HRD-ASM-53` | Rasio pendampingan pelatih klinis (trainer/assessor) terhadap peserta praktikum simulasi klinis maksimal 1:5 | Efektivitas observasi keterampilan tindakan medis langsung (*OSCE*) menuntut pengawasan ketat | Jika rasio melebihi 1:5, sesi simulasi praktikum dibagi menjadi kelompok gelombang terpisah |
| `HRD-ASM-54` | Pelatihan eksternal yang dibiayai mandiri oleh nakes (tanpa subsidi dana rumah sakit) tidak dikenakan klausul ikatan dinas, tetapi sertifikat dan perolehan SKP-nya tetap diakui sah di sistem | Menghormati hak inisiatif pengembangan profesional mandiri pegawai tanpa membebani kewajiban retensi tambahan | Nakes dapat bebas mengunggah bukti kelulusan mandiri untuk diakreditasi Diklat |


## 47. Keputusan Wawancara Sub-Modul 17: Performance Management & Clinical Career (Slice `S-C3`)

Dokumen ini merekam hasil wawancara penggalian kebutuhan bisnis (*grill-me*) pass 17 untuk **Sub-Modul 17: Performance Management & Clinical Career (Slice `S-C3`)** yang telah disetujui penuh oleh Pengguna pada tanggal 6 November 2026.

### 47.1 Batas Ruang Lingkup Sub-Modul 17

* **Di Dalam Ruang Lingkup (In-Scope):**
  1. **Siklus Penilaian Kinerja Rumah Sakit:** Pengaturan periode penilaian (Tahunan / Semesteran), cascading target unit ke individu, check-in berkala, dan penilaian akhir.
  2. **Komposisi Penilaian Ganda Terstandar:** Pembobotan baku 60% KPI Hasil Kerja (Unit & Individu) + 40% Perilaku Kerja (Core Values ASN BerAKHLAK / Budaya Mutu RS).
  3. **Penilaian Berjenjang Resmi:** Penilaian mandiri (*self-assessment*), penilaian atasan langsung (Karu/Supervisor), dan penelaahan atasan kedua (Kabid/Manajer).
  4. **Sidang Pleno Kalibrasi Manajemen (*Calibration Session*):** Penyelarasan distribusi nilai antar departemen dengan pedoman distribusi fleksibel (*Guiding Distribution*) berbasis bukti untuk mencegah *leniency bias*.
  5. **Program Peningkatan Kinerja (*Performance Improvement Plan* - PIP):** Tata kelola pembinaan formal bagi staf berkinerja rendah (skor < 65) selama 60 hari kalender dengan rencana aksi terukur, monitoring mingguan, dan 3 pilihan putusan akhir.
  6. **Integrasi Jenjang Karier Klinis Nakes (*Clinical Ladder*):** Nilai kinerja tahunan (minimal >= 75) sebagai prasyarat administratif kenaikan jenjang klinis (PK I s.d. PK V), dengan wewenang kenaikan tetap melalui uji portofolio logbook, kompetensi Sub-16, dan rekomendasi Komite Keperawatan/Nakes.
  7. **Alur Banding / Sanggah Nilai Kinerja (*Appraisal Dispute*):** Mekanisme pengajuan banding resmi maksimal 7 hari pasca rilis nilai, mediasi HR Performance, dan putusan final Komite Kalibrasi/Direktur SDM dalam 14 hari kalender.

* **Di Luar Ruang Lingkup (Out-of-Scope):**
  * Evaluasi praktik profesional berkelanjutan dokter berbasis rekam medis dan 6 pilar ACGME (wewenang Sub-Modul 15 OPPE/FPPE).
  * Ujian simulasi klinis langsung (OSCE) dan sertifikasi kompetensi STARKES (wewenang Sub-Modul 16).
  * Kalkulasi nominal insentif remunerasi, bonus tahunan, dan pencairan gaji (wewenang Sub-Modul 10 Payroll).
  * Proses persidangan disiplin etik berat dan pemutusan hubungan kerja definitif (wewenang Sub-Modul 19 Hubungan Industrial / Legal SDM).

---

### 47.2 Keputusan Otoritas Bisnis yang Disetujui

#### `HRD-DEC-164` — Komposisi Baku Penilaian Kinerja Rumah Sakit (60% KPI Hasil Kerja + 40% Perilaku Core Values)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-167` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Permenkes Standar Tata Kelola RS; PermenPAN-RB No. 6 Tahun 2022 tentang Pengelolaan Kinerja Pegawai; Standar Mutu KARS |
| Ringkasan | Sistem menetapkan komposisi baku penilaian evaluasi kinerja seluruh pegawai rumah sakit (medis, keperawatan, penunjang, dan administrasi): (1) **60% KPI Hasil Kerja Kuantitatif:** Pencapaian target kinerja terukur yang diturunkan (*cascading*) dari target instalasi/unit (efisiensi, mutu output, kecepatan layanan, dan akurasi administrasi); (2) **40% Perilaku Kerja / Core Values:** Evaluasi penerapan nilai budaya kerja ASN BerAKHLAK / Nilai Budaya Rumah Sakit (Berorientasi Pelayanan, Akuntabel, Kompeten, Harmonis, Loyal, Adaptif, dan Kolaboratif) berpedoman pada rubrik indikator perilaku operasional konkret; (3) **Kalkulasi Komposit Terpadu:** Nilai komposit akhir dihitung otomatis dengan formula: `(Skor_KPI * 0.60) + (Skor_Perilaku * 0.40)`. |
| Implikasi Arsitektur | 1. Entitas `TrxPerformanceAppraisal` memisahkan kolom `kpi_score`, `behavior_score`, dan `composite_score`.<br>2. Entitas detail `TrxPerformanceAppraisalDetail` mencatat butir evaluasi metrik KPI dan butir rubrik perilaku.<br>3. Mencegah orientasi semata-mata pada angka target dengan tetap menjunjung tinggi etika dan keselamatan pasien. |

#### `HRD-DEC-165` — Sidang Pleno Kalibrasi Manajemen dengan Pedoman Distribusi Fleksibel (*Guiding Distribution*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-168` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Praktik Terbaik Tata Kelola SDM RS; Penyelarasan Anggaran Insentif & Pencegahan Leniency Bias |
| Ringkasan | Seluruh skor evaluasi kinerja yang diserahkan atasan langsung tidak bersifat final secara seketika, melainkan wajib melalui Sidang Pleno Kalibrasi Manajemen: (1) **Pedoman Distribusi Fleksibel (*Guiding Distribution*):** Ditargetkan rentang sebaran nilai: 10-15% Istimewa (Sangat Baik / A), 70-80% Baik / Sesuai Standar (B), dan 5-10% Kurang / Butuh Pembinaan (C/D); (2) **Bukan Kurva Kaku Mutlak:** Distribusi bersifat pedoman kendali mutu, di mana komite dapat mempertahankan skor tinggi di unit berkinerja luar biasa jika didukung data bukti objektif (*evidence review*); (3) **Wewenang Penyesuaian Skor:** Komite Kalibrasi (Direksi, HR Manager, dan Kepala Bidang) berhak menyesuaikan skor dengan mencatat nota justifikasi resmi (*calibration override notes*). |
| Implikasi Arsitektur | 1. Entitas `TrxPerformanceCalibrationSession` untuk mencatat sidang pleno, peserta komite, dan risalah.<br>2. Kolom `pre_calibration_score`, `post_calibration_score`, dan `calibration_notes` pada lembar evaluasi.<br>3. Mencegah disparitas penilaian subjektif antar kepala ruangan dan menjaga keadilan anggaran insentif. |

#### `HRD-DEC-166` — Alur Penilaian Berjenjang Resmi (Self-Assessment, Karu, Kabid) dengan Umpan Balik Sejawat Opsional

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-169` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Pola Hierarki Akuntabilitas Pelayanan Rumah Sakit |
| Ringkasan | Sistem menerapkan alur penilaian kinerja berjenjang resmi dengan pemisahan tugas yang tegas: (1) **Self-Assessment (Mandiri):** Pegawai menginput refleksi capaian kinerja dan mengunggah dokumen bukti portofolio via portal ESS; (2) **Penilaian Atasan Langsung (Karu / Supervisor):** Atasan langsung menilai capaian target dan perilaku harian dengan membubuhkan skor resmi; (3) **Penelaahan & Pengesahan Atasan Kedua (Kabid / Manajer):** Atasan tidak langsung meninjau konsistensi dan mengesahkan berkas sebelum dibawa ke sidang kalibrasi; (4) **Umpan Balik Rekan Sejawat (*Peer Feedback*):** Tersedia opsional bagi staf pelayanan untuk tujuan pengembangan diri pribadi (*Individual Development Plan* - IDP), namun skor resminya tidak dihitung ke nilai komposit kinerja pegawai guna mencegah politisasi kerja. |
| Implikasi Arsitektur | 1. State machine `PerformanceAppraisalStatus`: `Draft` -> `SelfSubmitted` -> `ManagerAssessed` -> `SecondLineReviewed` -> `InCalibration` -> `FinalApproved`.<br>2. Hak akses bertingkat: `Appraisal:SelfAssess`, `Appraisal:ManagerAssess`, `Appraisal:SecondLineReview`.<br>3. Menjamin akuntabilitas garis komando dan menyederhanakan beban administrasi nakes. |

#### `HRD-DEC-167` — Tata Kelola Program Peningkatan Kinerja (*Performance Improvement Plan* - PIP) 60 Hari Kalender

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-170` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | UU Ketenagakerjaan No. 13 Tahun 2003 jo. UU Cipta Kerja; Standar Kepatuhan Audit KARS KPS |
| Ringkasan | Pegawai yang memperoleh skor evaluasi akhir kinerja dengan predikat "Kurang" (skor < 65) secara otomatis diwajibkan mengikuti Program Peningkatan Kinerja (PIP): (1) **Durasi Baku 60 Hari Kalender:** Dilengkapi dokumen kontrak PIP yang memuat sasaran perbaikan terukur, rencana aksi spesifik, dan penunjukan mentor pembimbing; (2) **Monitoring Logbook Mingguan:** Atasan dan mentor wajib mengisi evaluasi mingguan di sistem; (3) **Tiga Putusan Akhir PIP:** Sidang evaluasi pasca 60 hari menetapkan: (a) `Lulus / Selesai` (kinerja kembali normal), (b) `Perpanjangan Terbatas` (maksimal 30 hari kalender tambahan jika ada tren perbaikan positif), atau (c) `Gagal / Eskalasi` (penyerahan berkas ke HR Legal / Komite Etik untuk mutasi, demosi, atau evaluasi kelanjutan ikatan kerja). |
| Implikasi Arsitektur | 1. Entitas `TrxPerformanceImprovementPlan` dan `TrxPerformancePipActionLog`.<br>2. Background worker `PipDeadlineMonitoringWorker` untuk peringatan sisa masa pembinaan.<br>3. Menjamin perlindungan hak pegawai dan kepatuhan hukum pembinaan tenaga kerja rumah sakit. |

#### `HRD-DEC-168` — Integrasi Skor Kinerja Tahunan Sebagai Prasyarat Kenaikan Jenjang Karier Klinis Nakes (*Clinical Ladder*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-171` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Permenkes No. 40 Tahun 2017 tentang Pengembangan Jenjang Karir Profesional Perawat Klinis; Pedoman Kredensial Komite Keperawatan |
| Ringkasan | Sistem memisahkan secara tegas wewenang penilaian kinerja umum dengan kenaikan jenjang karier klinis tenaga keperawatan dan nakes (*Clinical Ladder* PK I s.d. PK V): (1) **Prasyarat Administratif Minimal:** Skor evaluasi kinerja tahunan berfungsi sebagai *eligibility gate* (wajib berpredikat minimal "Baik" / skor >= 75) untuk dapat mengajukan asesmen jenjang klinis; (2) **Uji Portofolio & Wewenang Komite Keperawatan:** Kenaikan jenjang klinis tidak terjadi otomatis dari nilai KPI, melainkan wajib melalui verifikasi masa kerja klinis, logbook tindakan mandiri, sertifikasi kompetensi Sub-16, bebas insiden keselamatan pasien Sub-15, dan rekomendasi resmi sidang Komite Keperawatan / Tenaga Kesehatan; (3) **Sinkronisasi Otomatis:** Kenaikan jenjang klinis yang disahkan Komite otomatis memperbarui level kepegawaian di Sub-02 dan kewenangan RKK di Sub-14 (`INT-HR-83`). |
| Implikasi Arsitektur | 1. Entitas `TrxClinicalCareerLadderReview` mencatat permohonan, verifikasi prasyarat, dan rekomendasi sidang komite.<br>2. Service gate `IClinicalCareerEligibilityGate` memvalidasi kelayakan skor kinerja sebelum permohonan dibuka.<br>3. Menjaga prinsip keselamatan pasien bahwa kompetensi klinis dinilai oleh sesama profesi klinis. |

#### `HRD-DEC-169` — Prosedur Banding Nilai Kinerja (*Appraisal Dispute & Grievance Mechanism*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-172` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Akuntabilitas & Keadilan Organisasi Rumah Sakit; Good Corporate Governance (GCG) |
| Ringkasan | Menjamin keadilan prosedural bagi pegawai melalui saluran banding resmi (*Appraisal Dispute Mechanism*): (1) **Batas Waktu Pengajuan:** Pegawai yang tidak menyetujui skor akhir kinerja berhak mengajukan sanggahan resmi maksimal 7 hari kalender sejak nilai dirilis ke portal ESS; (2) **Kewajiban Bukti Pembanding:** Form sanggahan wajib melampirkan berkas dokumen bukti capaian kerja atau logbook yang dianggap diabaikan penilai; (3) **Mediasi HR Performance:** Tim HR Performance memfasilitasi klarifikasi antara penilai dan pemohon dalam 7 hari kerja; (4) **Putusan Final Mengikat:** Komite Kalibrasi / Direktur SDM menerbitkan putusan final dalam maksimal 14 hari kalender berupa: `Nilai Tetap`, `Nilai Disesuaikan`, atau `Penugasan Penilai Alternatif` yang bersifat mengikat dan menutup sengketa. |
| Implikasi Arsitektur | 1. Entitas `TrxPerformanceAppraisalDispute` mencatat nomor register sanggahan, alasan, berkas bukti, dan putusan.<br>2. Batas waktu (*time-boxed SLA*) 7 dan 14 hari mencegah penundaan siklus pencairan insentif tahunan.<br>3. Meningkatkan rasa keadilan pegawai dan kepatuhan terhadap prinsip keterbukaan evaluasi kerja. |

---

### 47.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-55` | Standar skala penilaian perilaku Core Values menggunakan skala likert 1 s.d. 5 dengan deskriptor operasional baku rumah sakit | Mempermudah penilai memberikan skor objektif dengan indikator nyata | Penilai akan menggunakan interpretasi bebas yang berisiko bias personal |
| `HRD-ASM-56` | Batas minimal kehadiran kerja (presensi Sub-07) untuk dapat menerima skor kinerja penuh adalah 90% jam kerja efektif dalam periode penilaian | Pegawai dengan absensi buruk tidak dapat dinilai kinerjanya secara adil terhadap rekan kerja lain | Jika absensi < 90% tanpa izin dinas sah, skor akhir dikenakan faktor pengurang proporsional |
| `HRD-ASM-57` | Seluruh data catatan evaluasi dan risalah sidang kalibrasi bersifat rahasia (*confidential*) dan hanya dapat dilihat oleh pegawai bersangkutan, penilai, komite, dan HR Performance | Melindungi privasi dan moral pegawai dari perbandingan negatif antar rekan sejawat | Akses publik terhadap skor detail pegawai lain dapat memicu disharmoni lingkungan kerja |
| `HRD-ASM-58` | Tindak lanjut hasil evaluasi akhir kinerja otomatis terhubung ke perhitungan insentif tahunan Sub-10 dan Rencana Pengembangan Individu (IDP) Sub-16 | Penilaian kinerja tidak boleh berhenti sebagai arsip, melainkan menjadi basis penghargaan dan pengembangan karier | Pegawai merasa evaluasi kerja tidak bermakna bagi kemajuan karier profesionalnya |


---

## 48. Pass Wawancara 18 — Sub-Modul 18: Hubungan Industrial & Terminasi (Disciplinary, Grievance, Bipartite & Exit Clearance, Slice `S-C5`)

Sesi wawancara dibuka pada tanggal 6 November 2026 untuk mengunci batas wewenang hukum ketenagakerjaan, prinsip tata tertib rumah sakit berbasis *Just Culture*, mediasi keluhan kerja dan perlindungan pelapor (*whistleblower*), tata kelola skorsing investigasi, otomasi kalkulator pesangon PHK sesuai PP No. 35 Tahun 2021, serta prosedur gerbang digital *exit clearance* multi-departemen sebelum pencairan hak keuangan akhir.

### 48.1 Batasan Scope & Tanggung Jawab Modul

| Kategori | Batasan Sub-Modul 18 | Penanggung Jawab / Titik Sentuh |
|---|---|---|
| **Di dalam scope** | 1. Penegakan disiplin bertingkat: Surat Peringatan (Teguran Lisan, SP 1, SP 2, SP 3) dengan masa kedaluwarsa 6 bulan kalender.<br>2. Penerapan prinsip *Just Culture* RS: pemisahan human error (pembinaan) vs reckless misconduct (sanksi disiplin).<br>3. Kanal pengaduan ganda (Dual-Mode): keluhan terbuka ESS & whistleblower rahasia terenkripsi anti-retaliasi.<br>4. Tata kelola skorsing masa investigasi (*paid suspension* 100% upah pokok & tunjangan tetap) dengan penonaktifan akses SSO SIMRS & fisik.<br>5. Dokumentasi perundingan perselisihan hak/kepentingan forum Bipartit (LKS Bipartit / Serikat Pekerja).<br>6. Pemutusan Hubungan Kerja (PHK) & kalkulator pesangon otomatis berdasar alasan PHK sesuai PP 35/2021.<br>7. Pusat kendali digital *Exit Clearance* 5 departemen (Unit, Umum/Aset, Farmasi/Alkes, Keuangan, IT) dengan *hard-block* rilis payroll akhir. | HR Relations, Tim Kepatuhan/Internal Audit, Direktur SDM, Direktur Keuangan |
| **Di luar scope** | 1. Sidang pelanggaran etik profesi murni dokter/perawat (dikelola independen oleh Komite Medik/Keperawatan Sub-14 & Sub-15).<br>2. Penanganan klinis kecelakaan kerja & keselamatan fisik nakes (dikelola Sub-18 OHS / K3RS).<br>3. Eksekusi transfer perbankan pencairan pesangon (domain Modul Finance & Sub-10 Payroll `INT-HR-21`).<br>4. Mediasi Tripartit Disnaker dan proses persidangan Pengadilan Hubungan Industrial (PHI). | Komite Medik/Keperawatan, K3RS, Finance Modul, Instansi Luar (Disnaker/PHI) |

---

### 48.2 Keputusan Otoritas Bisnis yang Disetujui (`HRD-DEC-170` s.d. `HRD-DEC-175`)

#### `HRD-DEC-170` — Tata Kelola Tingkat Sanksi Disiplin (Surat Peringatan / SP) & Masa Berlaku Sesuai PP 35/2021

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-173` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | UU No. 13 Tahun 2003 jo. UU No. 6 Tahun 2023 tentang Cipta Kerja; PP No. 35 Tahun 2021 Pasal 52 |
| Ringkasan | Sistem menetapkan sanksi disiplin bertingkat dengan batas kedaluwarsa ketat sesuai hukum perburuhan nasional: (1) **Tingkatan Sanksi Baku:** Teguran Lisan (maks 1 kali), SP 1, SP 2, dan SP 3; (2) **Masa Kedaluwarsa 6 Bulan:** Masing-masing tingkat SP berlaku aktif selama **6 bulan kalender** sejak tanggal diterbitkan. Jika pegawai melakukan pelanggaran disiplin sebelum masa 6 bulan berakhir, sanksi meningkat ke jenjang berikutnya. Setelah melewati 6 bulan tanpa pelanggaran, status disiplin kembali bersih (rekam jejak tetap diarsipkan permanen di e-Dossier Sub-02); (3) **Bypass Jalur Cepat Pelanggaran Berat/Mendesak:** Untuk pelanggaran berat (pencurian obat/narkotika, pemalsuan data medis, pelecehan seksual, kekerasan fisik), sistem mengizinkan penerbitan langsung SP 3 atau usulan PHK mendesak tanpa kewajiban melalui SP 1 dan SP 2 setelah Berita Acara Pemeriksaan (BAP) disahkan Direktur SDM. |
| Implikasi Arsitektur | 1. Entitas `TrxDisciplinarySanction` mencatat level sanksi, tanggal terbit, dan tanggal kedaluwarsa (`ValidUntil = IssuedDate + 6 Months`).<br>2. Background worker `SpExpirationWorker` otomatis memperbarui status SP menjadi `Expired` pada H+180.<br>3. Mencegah sengketa hukum perburuhan akibat penjatuhan sanksi yang bertentangan dengan PP 35/2021. |

#### `HRD-DEC-171` — Penerapan Prinsip *Just Culture* & Pemisahan Etik Klinis vs Pelanggaran Hubungan Kerja

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-174` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Standar Akreditasi Kemenkes RI (STARKES); Pedoman Komite Mutu & Keselamatan Pasien (KMKP); WHO Patient Safety Just Culture Guidelines |
| Ringkasan | Menegakkan keadilan lingkungan kerja medis rumah sakit dengan memisahkan penanganan insiden klinis dari sanksi perburuhan (*Just Culture*): (1) **Klasifikasi Tripartit Pelanggaran:** Setiap insiden wajib diklasifikasikan menjadi: (a) *Human Error* (ketidaksengajaan/faktor kelelahan sistemik) diarahkan ke pembinaan/diklat Sub-16; (b) *At-Risk Behavior* (penyimpangan minor SOP tanpa niat jahat) diarahkan ke konseling & mentoring atasan; (c) *Reckless Misconduct* (kesengajaan sadar mengabaikan SOP keselamatan pasien yang fatal) diarahkan ke sidang disiplin perburuhan; (2) **Prasyarat Rekomendasi Komite:** HR **dilarang menerbitkan SP langsung** untuk kasus yang menyangkut pelayanan medis sebelum menerima hasil audit klinis resmi dari Komite Medik, Komite Keperawatan, atau KMKP Sub-15; (3) **Bukti Terpadu BAP:** Rekomendasi sidang etik komite dilampirkan sebagai barang bukti resmi dalam Berita Acara Pemeriksaan (BAP) Disiplin oleh HR Legal. |
| Implikasi Arsitektur | 1. Entitas `TrxDisciplinaryIncidentReport` memuat field `JustCultureClassification` (HumanError, AtRiskBehavior, RecklessMisconduct).<br>2. Validasi `VR-EMP-02`: Penerbitan sanksi atas kategori klinis mewajibkan adanya `KmKpAuditReferenceNumber` yang terverifikasi.<br>3. Melindungi budaya keselamatan pasien agar nakes tidak takut melaporkan kejadian tidak diharapkan (KTD). |

#### `HRD-DEC-172` — Saluran Pelaporan Keluhan (*Grievance*) & Kanal Whistleblower Rahasia Anti-Retaliasi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-175` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Good Corporate Governance (GCG) Rumah Sakit; Standar ISO 37002 Whistleblowing Management Systems |
| Ringkasan | Menyediakan sarana komunikasi keluhan dan pelaporan dugaan pelanggaran hukum/kecurangan yang aman melalui dua kanal terpisah (*Dual-Mode Channel*): (1) **Kanal Grievance Terbuka di ESS:** Disediakan bagi perselisihan hubungan kerja harian (jadwal shift, hubungan interpersonal, pembagian tugas). Alur berjenjang: Supervisor -> Kepala Ruangan -> Mediasi HR Relations dengan batas SLA tanggapan maksimal 14 hari kerja; (2) **Kanal Whistleblower Terenkripsi Rahasia:** Disediakan bagi pelaporan kasus kritis (fraud pengadaan obat/alkes, gratifikasi, pelecehan seksual, manipulasi rekam medis, pelanggaran hukum). Laporan diarahkan langsung ke kotak masuk Tim Kepatuhan / Direktur SDM tanpa dapat diakses atasan langsung terlapor; (3) **Proteksi Pelapor & Anonimitas:** Pelapor dapat memilih identitas `Anonim` atau `Rahasia (Confidential)`. Sistem memberikan enkripsi kunci privat pada data pengadu dan menerapkan kebijakan tegas *zero tolerance* anti-retaliasi. |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeGrievance` memuat field `IsWhistleblowerCase`, `IsAnonymous`, dan `EncryptedReportPayload`.<br>2. Kontrol akses ketat: Tiket whistleblower hanya dapat dibaca oleh pengguna dengan wewenang `Hrd.Disciplinary.WhistleblowerReview`.<br>3. Memberikan rasa aman maksimal bagi staf untuk membongkar kecurangan dan pelanggaran berat di lingkungan rumah sakit. |

#### `HRD-DEC-173` — Tata Kelola Skorsing Masa Investigasi (*Paid Suspension*) & Pembekuan Akses Rumah Sakit

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-176` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Pasal 157A UU No. 13/2003 jo. UU No. 6/2023 Cipta Kerja; Standar Keamanan Data Pasien & Aset Rumah Sakit |
| Ringkasan | Menegakkan kepatuhan hukum perburuhan nasional sekaligus melindungi keamanan operasional dan rekam medis rumah sakit selama pemeriksaan pelanggaran berat: (1) **Jaminan Upah Penuh (*Paid Suspension*):** Selama pegawai menjalani masa skorsing investigasi (maksimal 6 bulan kalender hingga penetapan putusan berkekuatan hukum tetap), pegawai **wajib tetap menerima upah pokok beserta tunjangan tetap 100%** yang diproses normal di Sub-10 Payroll; (2) **Pembekuan Akses Digital Seketika:** Sistem otomatis memicu event penonaktifan akun login SSO SIMRS, EMR, PACS, dan email korporat (`INT-HR-88`); (3) **Pembekuan Akses Fisik & Otoritas:** Kartu tanda pengenal (*smart card*) pegawai dinonaktifkan dari pintu akses fisik ruang rawat, laboratorium, dan depo farmasi/narkotika, serta seluruh kewenangan verifikasi/approval dokumen kepegawaian dinonaktifkan sementara. |
| Implikasi Arsitektur | 1. Entitas `TrxDisciplinarySuspension` mencatat tanggal mulai, perkiraan selesai, status hak upah (`PaidFull`), dan status pemblokiran akses.<br>2. Service event `ISuspensionAccessControlService` menerbitkan sinyal pencabutan sesi token SIMRS secara real-time.<br>3. Mencegah tuntutan upah tertunggak di Pengadilan Hubungan Industrial sembari menutup celah sabotase data rekam medis. |

#### `HRD-DEC-174` — Mesin Otomasi Kalkulator Hak Pesangon Sesuai Matriks Regulasi PP No. 35 Tahun 2021

| Field | Isi |
| --- | --- |
| Type | Decision |
| **Amandemen 15 Desember 2026** | Pengali pensiun dan SP 3, serta pejabat pengesah, pada ringkasan di bawah **tidak berlaku lagi**. Yang berlaku: UU 27/2026 dan pengesahan oleh Manajer Finance; lihat [PLAN-REPAIR-045](docs/plan-repair/plan-repair-045-pesangon-uu-27-2026-dan-pemisahan-pengesahan.md) (disetujui pengguna) |
| Menutup | `HRD-Q-177` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | PP No. 35 Tahun 2021 tentang PKWT, Alih Daya, Waktu Kerja dan Waktu Istirahat, dan Pemutusan Hubungan Kerja (Pasal 40 s.d. 59) |
| Ringkasan | Menyediakan kalkulator kompensasi PHK terstandarisasi yang menghitung hak keuangan pekerja secara transparan berdasarkan alasan terminasi dan masa kerja efektif: (1) **Komponen Hak Normatif:** Uang Pesangon (UP, Pasal 40 ayat 2), Uang Penghargaan Masa Kerja (UPMK, Pasal 40 ayat 3), Uang Penggantian Hak (UPH: sisa cuti tahunan belum gugur, ongkos pulang jika ada, Pasal 40 ayat 4), dan Uang Pisah (sesuai Peraturan Perusahaan/PKB); (2) **Matriks Pengali Berbasis Alasan PHK:**<br>• *Pengunduran Diri Sukarela (Resign):* Hak UPH + Uang Pisah (tanpa UP dan UPMK);<br>• *Berakhir Kontrak PKWT:* Uang Kompensasi PKWT dihitung proporsional `(Masa Kerja Bulan / 12) x 1 Bulan Upah Terakhir`;<br>• *Mencapai Usia Pensiun Normal:* 1.75x UP + 1x UPMK + 1x UPH;<br>• *Pelanggaran Disiplin SP 3:* 0.5x UP + 1x UPMK + 1x UPH;<br>• *Pelanggaran Mendesak / Berat:* Hak UPH + Uang Pisah (tanpa UP dan UPMK);<br>• *Meninggal Dunia:* 2x UP + 1x UPMK + 1x UPH (dibayarkan ke ahli waris sah);<br>(3) **Validasi Finansial Berjenjang:** Hasil lembar hitung pesangon (*severance breakdown sheet*) dikunci ke database dan wajib disetujui Manajer C&B dan Direktur Keuangan sebelum disinkronkan ke payroll akhir Sub-10. |
| Implikasi Arsitektur | 1. Entitas `TrxSeveranceCalculation` mencatat parameter upah dasar, masa kerja, faktor pengali UP/UPMK, rincian UPH, dan nilai total neto.<br>2. Engine kalkulasi `SeveranceCalculationEngine` menerapkan formula deterministik berbasis enum `SeparationReasonType`.<br>3. Menghilangkan sengketa salah hitung pesangon dan menjamin kepatuhan audit Kemenaker/BPJS Ketenagakerjaan. |

#### `HRD-DEC-175` — Gerbang Digital *Exit Clearance* Multi-Departemen dengan *Hard-Block* Payroll Sub-10

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-178` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 6 November 2026 |
| Evidence | Prosedur Operasional Baku (SOP) Offboarding Rumah Sakit; Standar Keamanan Sistem Informasi Medis ISO 27001 |
| Ringkasan | Mencegah kerugian aset rumah sakit, penyalahgunaan akses SIMRS pasca-kerja, dan utang piutang tak tertagih melalui gerbang kliring digital 5 departemen: (1) **Checklist Kliring Multi-Departemen:** Staf yang mengakhiri hubungan kerja wajib memperoleh persetujuan digital dari: (a) *Unit Kerja / Atasan Langsung:* Serah terima pekerjaan (*handover notes*) dan berkas fisik; (b) *Bagian Umum & Aset:* Pengembalian seragam dinas, ID card staf, kunci ruangan, laptop/ponsel dinas; (c) *Farmasi & Alat Medis (Khusus Nakes):* Pengembalian stetoskop dinas/alkes RS, resep, dan bebas tanggungan obat; (d) *Keuangan & Koperasi RS:* Pelunasan sisa pinjaman koperasi, kasbon kerja, atau ganti rugi aset; (e) *Teknologi Informasi (IT):* Penonaktifan akun SIMRS, EMR, PACS, e-Prescription, serta pencabutan tanda tangan elektronik (TTE); (2) **Hard-Block Rilis Payroll Sub-10:** Slip gaji terakhir dan transfer pesangon di Sub-10 Payroll **terkunci otomatis dan dilarang dirilis (*hard-blocked*)** sebelum seluruh checklist dari 5 departemen berstatus `Approved / Completed` di modul Exit Clearance. |
| Implikasi Arsitektur | 1. Entitas `TrxExitClearanceProcess` dan `TrxExitClearanceChecklist` mengontrol status per departemen.<br>2. Integrasi `INT-HR-87`: Service gate `IExitClearanceStatusProvider` memblokir mutasi payroll final di Sub-10 bila ada departemen yang berstatus `Pending` atau `Rejected`.<br>3. Menjamin zero asset loss dan penutupan 100% celah keamanan sistem informasi klinis rumah sakit. |

---

### 48.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-59` | Masa kerja yang digunakan untuk kalkulator pesangon dihitung dari tanggal mulai bekerja sah (`HireDate`) di `MstWorkforceProfile` Sub-02 hingga tanggal efektif terminasi | Memberikan kepastian perhitungan masa kerja yang objektif sesuai database kepegawaian | Jika tanggal tidak sinkron, nilai pesangon UPMK/UP berisiko meleset dari ketentuan PP 35/2021 |
| `HRD-ASM-60` | Seluruh berkas Berita Acara Pemeriksaan (BAP) disiplin dan tiket Whistleblowing disimpan dengan enkripsi data pada level aplikasi (*application-level encryption*) | Melindungi kerahasiaan dokumen sensitif dan keselamatan pelapor/terperiksa dari kebocoran internal | Kebocoran data kasus dapat memicu pencemaran nama baik dan retaliasasi kekerasan di tempat kerja |
| `HRD-ASM-61` | Sistem mengirimkan peringatan otomatis masa kedaluwarsa sanksi SP pada H-14 sebelum genap 6 bulan kalender kepada atasan langsung dan staf bersangkutan | Memberikan transparansi status pembinaan disiplin dan memicu pembaruan status sistem tepat waktu | Pegawai mengira sanksi masih aktif padahal sudah gugur secara hukum |
| `HRD-ASM-62` | Penonaktifan akun SIMRS saat skorsing maupun terminasi dilakukan melalui mekanisme pencabutan token aktif secara instan (*instant token revocation*) | Menutup risiko eksfiltrasi data pasien atau pengisian rekam medis ilegal pada detik terjadinya skorsing/terminasi | Pegawai yang diskorsing masih dapat mengakses data medis sensitif selama masa berlaku token JWT belum habis |


---

## 49. Pass Wawancara 19 — Sub-Modul 19: Occupational Health & Staff Safety (K3RS & Medical Check-Up, Slice `S-C6`)

Sesi wawancara dibuka pada tanggal 9 November 2026 untuk mengunci batas wewenang perlindungan kesehatan dan keselamatan kerja staf rumah sakit (K3RS), penapisan risiko kesehatan kerja, tata kelola Medical Check-Up (MCU) berkala, protokol darurat insiden tertusuk jarum (*needle-stick injury*) dan pajanan okupasional cito, pemantauan titer vaksinasi nakes, penetapan surat pembatasan kerja (*work restriction*) yang terintegrasi ke sistem jadwal dinas, pelaporan kecelakaan kerja (KAK/PAK) klaim BPJS Jaminan Kecelakaan Kerja (JKK), serta secara resmi mengesahkan resolusi kebijakan privasi rekam medis staf (**`HRD-DEC-010`**) menjadi `approved` melalui **`HRD-DEC-176`** sesuai **Permenkes No. 66 Tahun 2016**, **UU No. 17 Tahun 2023 tentang Kesehatan**, **UU No. 27 Tahun 2022 tentang Pelindungan Data Pribadi (PDP)**, dan **Standar Akreditasi STARKES KPS**.

### 49.1 Batasan Scope & Tanggung Jawab Modul

| Kategori | Batasan Sub-Modul 19 (K3RS & Staff Safety) | Penanggung Jawab / Titik Sentuh |
|---|---|---|
| **Di dalam scope** | 1. Pemisahan hak akses data medis staf (*Field-Level Access Separation*): data klinis lengkap (ICD-10, lab, rontgen) terenkripsi khusus Dokter K3RS & staf bersangkutan di ESS; HR Admin & Atasan hanya melihat kesimpulan operasional status *Fitness to Work* (`Fit / Fit with Restriction / Unfit`) tanpa diagnosis medis (`HRD-DEC-176` resolusi `HRD-DEC-010`).<br>2. Alur cito penanganan pajanan okupasional & tertusuk jarum (*needle-stick injury*): tombol darurat ESS, notifikasi instan K3RS/PPI, target pemberian Profilaksis Pasca Pajanan (PPP / PEP) < 4 jam, pencatatan pasien sumber pajanan, dan radar pemantauan serologi berkala (Bulan ke-1, 3, dan 6).<br>3. Medical Check-Up (MCU) berbasis profil risiko kerja unit: penapisan radiasi TLD & hematologi (Radiologi), serologi Hepatitis/HIV (Bedah/Lab/Hemodialisa), rontgen toraks/IGRA (Paru/TB), spirometri/audiometri (CSSD/Linen), serta dasbor kepatuhan MCU tahunan STARKES KPS.<br>4. Radar imunisasi & vaksinasi wajib nakes: pencatatan batch vaksin, pelacakan titer antibodi protektif (anti-HBs >= 10 mIU/mL), dan reminder otomatis booster ke ESS.<br>5. Tata kelola surat pembatasan kerja (*work restriction*) dengan validasi *hard-stop* pencegah penugasan shift malam/unit risiko pada jadwal dinas Sub-06 (`INT-HR-89`), serta asesmen resmi kembali bekerja (*Return-to-Work*).<br>6. Registrasi insiden kecelakaan kerja (KAK/PAK), investigasi akar masalah keselamatan (CAPA K3RS), pencatatan hari kerja hilang (*Lost Time Injury*), serta generator otomatis formulir klaim BPJS Ketenagakerjaan JKK Tahap I (1x24 jam) dan Tahap II (`INT-HR-90`). | Komite K3RS, Dokter Pemeriksa Kesehatan Kerja, PPI RS, Fisika Medis, Bagian Kepegawaian & BPJS Sub-12 |
| **Di luar scope** | 1. Pelayanan medis kuratif umum staf rawat jalan/inap yang bukan penyakit/kecelakaan akibat kerja (diproses melalui SIMRS umum dan asuransi Sub-12).<br>2. Investigasi keselamatan pasien klinis KMKP (diproses di Sub-15 OPPE/KMKP).<br>3. Proses hukum pidana di luar rumah sakit atas kekerasan fisik di tempat kerja (diproses kepolisian dan HR Legal Sub-18). | Instalasi Rawat Jalan/Inap SIMRS, KMKP, Kepolisian RI |

---

### 49.2 Keputusan Otoritas Bisnis yang Disetujui (`HRD-DEC-176` s.d. `HRD-DEC-181`)

#### `HRD-DEC-176` — Tata Kelola Kerahasiaan Data Rekam Medis K3RS vs Status Kelayakan Kerja Staf (Resolusi Resmi `HRD-DEC-010`)

| Field | Isi |
| --- | --- |
| Type | Decision (Resolusi Resmi & Pengesahan `HRD-DEC-010`) |
| Menutup | `HRD-Q-179` & `HRD-DEC-010` (status naik dari `draft` menjadi `approved`) |
| Owner | Pengguna & Otoritas K3RS (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | UU No. 27 Tahun 2022 tentang Pelindungan Data Pribadi (PDP) Pasal 4 & 5 (Data Kesehatan Pribadi Spesifik); Permenkes No. 66 Tahun 2016 tentang K3RS; UU No. 17 Tahun 2023 tentang Kesehatan |
| Ringkasan | Menuntaskan status `draft` pada `HRD-DEC-010` dengan memberlakukan pemisahan hak akses per-field (*Field-Level Access Separation*) berbasis enkripsi: (1) **Lapisan Rekam Medis Klinis Tertutup:** Seluruh diagnosis medis (ICD-10), hasil laboratorium darah, serologi hepatitis/HIV, citra dan ekspertise rontgen toraks MCU, serta catatan konsultasi dokter spesialis **hanya dapat diakses** oleh Dokter K3RS, perawat klinik K3RS yang ditunjuk, dan pegawai bersangkutan melalui menu rekam medis pribadi di portal ESS. Data disimpan dalam bentuk terenkripsi asimetris pada level aplikasi (*application-level encryption*); (2) **Lapisan Status Operasional Terbuka:** HR Admin, Manajer SDM, dan Atasan Langsung (Kepala Ruangan/Kabid) **hanya diizinkan melihat kesimpulan status kelaikan kerja (*Fitness to Work*)**: `Fit` (Layak Kerja), `Fit with Restriction` (Layak dengan Pembatasan Tertentu), atau `Unfit` (Tidak Layak Kerja Sementara / Cuti Medis) **tanpa menampilkan nama diagnosis medis atau hasil angka laboratorium**; (3) **Deskripsi Operasional Pembatasan:** Keterangan restriksi yang ditampilkan ke atasan murni bersifat instruksi penugasan kerja (misal: "Bebas dinas malam hingga 30 Nov", "Bebas angkat beban berat > 10 kg", "Wajib menggunakan masker respirator N95") untuk melindungi keselamatan pegawai tanpa mengekspos kondisi klinis spesifik. |
| Implikasi Arsitektur | 1. Entitas `WfpHealthRecord` dan `TrxEmployeeMedicalExamination` memuat field terenkripsi `EncryptedClinicalFindingsJson`.<br>2. DTO terpisah: `MedicalRecordClinicalDetailDto` (khusus role K3RS) dan `EmployeeFitnessSummaryDto` (untuk HR & Atasan).<br>3. Menjamin 100% kepatuhan hukum privasi medis dan mencegah diskriminasi pegawai di rumah sakit. |

#### `HRD-DEC-177` — Protokol Darurat Insiden Tertusuk Jarum (*Needle-Stick Injury*) & Pajanan Okupasional (*Emergency PEP SLA < 4 Jam*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-180` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Permenkes No. 27 Tahun 2017 tentang Pedoman PPI di Fasyankes; WHO Post-Exposure Prophylaxis (PEP) Guidelines; Standar STARKES Bab KPS |
| Ringkasan | Menegakkan tanggap darurat keselamatan tenaga medis atas insiden tertusuk jarum suntik bekas pakai atau cipratan cairan tubuh infeksius: (1) **Tombol Cito di ESS Nakes:** Disediakan tombol darurat *"Lapor Tertusuk Jarum / Pajanan"* di portal ESS yang dapat diakses instan 24/7; (2) **Notifikasi Seketika Tim K3RS & PPI:** Pengiriman laporan cito seketika memicu notifikasi prioritas tinggi (SMS, WhatsApp API RS, dan Push Notification) kepada Dokter Jaga K3RS dan Tim Pencegahan & Pengendalian Infeksi (PPI); (3) **Target Emas PEP < 4 Jam:** Menegakkan batas waktu baku inisiasi Profilaksis Pasca Pajanan (PPP / PEP obat ARV atau Imunoglobulin Hepatitis B) dalam waktu kurang dari 4 jam (maksimal 24 jam) sejak insiden; (4) **Pelacakan Pasien Sumber Pajanan:** Mencatat nomor rekam medis (*Medical Record Number*) pasien sumber pajanan untuk uji serologi darurat; (5) **Radar Pemantauan Serologi Serial (Bulan ke-1, 3, dan 6):** Sistem otomatis mendaftarkan jadwal pemeriksaan laboratorium serial (*Serial Serology Radar*) pada Bulan ke-1, Bulan ke-3, dan Bulan ke-6 pasca-pajanan untuk mendeteksi dini ada/tidaknya serokonversi virus. |
| Implikasi Arsitektur | 1. Entitas `TrxNeedleStickIncident` dan `TrxOccupationalExposure` mencatat kronologi, data alat, status PEP, dan nomor RM sumber.<br>2. Worker `NeedleStickSerialSerologyRadarWorker` (`OHS-W3`) memantau dan mengirim undangan tes darah pada bulan ke-1, 3, dan 6.<br>3. Menjamin perlindungan nyawa nakes dari penularan infeksi mematikan (HIV, Hepatitis B/C) di fasyankes. |

#### `HRD-DEC-178` — Segmentasi Paket Medical Check-Up (MCU) Berkala Berbasis Profil Risiko Bahaya Unit Kerja (*Risk-Based MCU*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-181` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Permenkes No. 66 Tahun 2016 tentang K3RS; Standar KARS/STARKES Elemen Penilaian KPS 14 (Pemeriksaan Kesehatan Staf Berkala) |
| Ringkasan | Mengoptimalkan perlindungan kesehatan kerja dan efisiensi biaya rumah sakit melalui segmentasi paket pemeriksaan kesehatan berkala: (1) **Paket MCU Tersegmentasi Profil Risiko Unit:**<br>• *Unit Radiologi & Kedokteran Nuklir:* Pemantauan dosis radiasi TLD bulanan, pemeriksaan hematologi lengkap, dan evaluasi mutasi darah berkala;<br>• *Unit Laboratorium, Kamar Operasi & Hemodialisa:* Skrining serologi berkala Hepatitis B (HBsAg & anti-HBs), Hepatitis C (anti-HCV), dan fungsi hati (SGOT/SGPT);<br>• *Unit Rawat Inap Paru & Isolasi Airborne:* Rontgen toraks berkala dan penapisan tuberkulosis (tes Mantoux / IGRA tahunan);<br>• *Unit CSSD, Linen & Farmasi Sitotoksika:* Uji spirometri paru, audiometri kebisingan, dan pemantauan paparan uap etilen oksida / obat kemoterapi;<br>• *Staf Administrasi & Manajemen:* Paket MCU standar (tanda vital, profil lipid, glukosa darah, asam urat, visus mata);<br>(2) **Radar Undangan MCU Tahunan & Reminder H-30/H-7:** Sistem secara otomatis memetakan jadwal jatuh tempo MCU staf per unit dan mengirimkan notifikasi reservasi jadwal ke ESS pegawai pada H-30 dan H-7;<br>(3) **Dasbor Kepatuhan KPS Institusi:** Manajemen rumah sakit dan K3RS dapat memantau persentase kepatuhan MCU per ruangan secara real-time untuk audit STARKES. |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeMedicalExamination` dan konfigurasi master `MstOccupationalRiskProfile`.<br>2. Worker `McuAnnualRecallWorker` (`OHS-W1`) memindai jadwal jatuh tempo MCU dan menerbitkan undangan otomatis.<br>3. Memenuhi standar akreditasi rumah sakit dan mendeteksi dini penyakit akibat kerja spesifik unit. |

#### `HRD-DEC-179` — Radar Imunisasi & Vaksinasi Wajib Tenaga Kesehatan Rumah Sakit (*Immunity Radar*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-182` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Permenkes No. 27 Tahun 2017 tentang PPI; KMK Petunjuk Teknis Imunisasi Hepatitis B Tenaga Medis; Standar STARKES KPS |
| Ringkasan | Memastikan seluruh tenaga kesehatan rumah sakit memiliki status kekebalan aktif terhadap penyakit menular berisiko tinggi: (1) **Pencatatan Riwayat Vaksinasi Terstandar:** Sistem mencatat jenis vaksin (Hepatitis B, Influenza tahunan, Varisela, MMR, DTP/Tdap), tanggal pemberian, nomor batch vaksin, tanggal kedaluwarsa vaksin, dan fasyankes pemberi; (2) **Pelacakan Titer Antibodi Protektif:** Khusus Hepatitis B, sistem mencatat hasil titer antibodi kuantitatif (anti-HBs). Nakes dengan titer < 10 mIU/mL diklasifikasikan sebagai *Non-Responder / Low Immunity* dan otomatis dijadwalkan vaksinasi ulang (seri booster 3 dosis); (3) **Radar Peringatan Booster Otomatis:** Sistem secara proaktif memantau masa aktif proteksi vaksin (misal: vaksin influenza berulang setiap 1 tahun) dan menerbitkan alert jadwal booster ke ESS pegawai dan dasbor K3RS; (4) **Proteksi Penempatan Unit Kritis:** Sistem memberikan peringatan visual jika nakes yang belum memiliki titer protektif Hepatitis B dijadwalkan bertugas di unit berisiko tinggi (kamar bedah, IGD, hemodialisa). |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeVaccination` dan `TrxEmployeeHealthSurveillance` mencatat tanggal, batch, dan titer antibodi.<br>2. Worker `VaccinationBoosterRadarWorker` (`OHS-W2`) memindai kedaluwarsa imunitas vaksin influenza dan hepatitis.<br>3. Mencegah penularan penyakit infeksius nosokomial dari pasien ke nakes maupun sebaliknya. |

#### `HRD-DEC-180` — Tata Kelola Surat Pembatasan Kerja (*Work Restriction*) dengan Integrasi Hard-Stop Jadwal Dinas Sub-06 (`INT-HR-89`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-183` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Permenkes No. 66 Tahun 2016 tentang K3RS; Standar Keselamatan dan Ergonomi Kerja Rumah Sakit |
| Ringkasan | Menegakkan kepatuhan operasional atas rekomendasi medis pembatasan penugasan staf: (1) **Penerbitan Surat Pembatasan Kerja Medis:** Dokter K3RS berwenang menerbitkan surat rekomendasi pembatasan dinas (*Work Restriction Certificate*) yang memuat parameter: jenis pembatasan (larangan dinas malam, pembatasan angkat beban berat > 10 kg, larangan kontak ruang isolasi infeksius/radiasi bagi staf hamil/imunokompromais), tanggal mulai, dan batas akhir restriksi; (2) **Integrasi Hard-Stop ke Modul Roster Sub-06 (`INT-HR-89`):** Sistem penugasan jadwal kerja Sub-06 secara otomatis memvalidasi status pembatasan kerja pegawai. Kepala Ruangan yang mencoba menjadwalkan perawat berstatus restriksi dinas malam pada shift malam akan **diblokir (*hard-stop error*)** oleh sistem; (3) **Asesmen Resmi Kembali Bekerja (*Return-to-Work Assessment*):** Pencabutan status restriksi tidak dapat dilakukan secara sepihak oleh atasan atau staf, melainkan wajib melalui pemeriksaan fisik ulang oleh Dokter K3RS untuk mengonfirmasi pemulihan kelayakan kerja penuh. |
| Implikasi Arsitektur | 1. Entitas `TrxWorkRestriction` dan `TrxReturnToWorkAssessment`.<br>2. Integrasi `INT-HR-89`: Service contract `IWorkRestrictionValidationService` bertindak sebagai guard validator pada modul Penjadwalan Sub-06.<br>3. Mencegah perburukan cedera kerja atau komplikasi kehamilan nakes akibat kelalaian penjadwalan dinas. |

#### `HRD-DEC-181` — Pelaporan Kecelakaan Akibat Kerja (KAK) & Penyakit Akibat Kerja (PAK) Terpadu dengan Alur Investigasi CAPA K3RS & Generator Berkas JKK BPJS Ketenagakerjaan Tahap I & II (`INT-HR-90`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-184` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | PP No. 44 Tahun 2015 tentang Penyelenggaraan Program Jaminan Kecelakaan Kerja dan Jaminan Kematian; Permenaker No. 5 Tahun 2021; Permenkes 66/2016 |
| Ringkasan | Menjamin penanganan terpadu insiden kecelakaan kerja dan kepatuhan klaim jaminan asuransi ketenagakerjaan: (1) **Pencatatan Komprehensif Insiden KAK/PAK:** Formulir mencatat waktu kejadian, lokasi, uraian kronologis kecelakaan, bagian tubuh yang mengalami cedera, peralatan/bahan pemicu insiden, saksi kejadian, dan perhitungan hari kerja hilang (*Lost Time Injury* - LTI); (2) **Investigasi Akar Masalah & Tindakan CAPA:** Tim K3RS menyelenggarakan investigasi akar masalah keselamatan (*Incident Root Cause Analysis*) dan merumuskan rencana tindakan korektif dan preventif (*Corrective and Preventive Action* - CAPA); (3) **Generator Berkas JKK BPJS Ketenagakerjaan Otomatis:** Sistem secara otomatis menghasilkan draf formulir pelaporan resmi: **Formulir 3a (Laporan Kecelakaan Kerja Tahap I, wajib dilaporkan 2x24 jam)** dan **Formulir 3b (Laporan Tahap II pasca pengobatan tuntas/penetapan cacat)** yang diteruskan ke Sub-12 Manajemen Benefit & Asuransi (`INT-HR-90`); (4) **Worker Pemantau Deadline 2x24 Jam:** Background worker `BpjsJkkReportingDeadlineWorker` (`OHS-W6`) memantau batas waktu pelaporan Tahap I agar klaim biaya pengobatan tidak kedaluwarsa. |
| Implikasi Arsitektur | 1. Entitas `TrxEmployeeInjury` mencatat data kecelakaan, analisis CAPA, dan referensi klaim BPJS.<br>2. Integrasi `INT-HR-90`: Penyerahan berkas klaim dan koordinasi jaminan perawatan dengan Sub-12 Benefit Management.<br>3. Menghindari kerugian finansial rumah sakit atas biaya pengobatan kecelakaan kerja nakes. |

---

### 49.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-63` | Seluruh data rekam medis klinis (diagnosis ICD-10, hasil lab serologi, rontgen) disimpan dengan enkripsi data pada level aplikasi (*application-level encryption*) menggunakan kunci terpisah dari database umum | Memenuhi mandat UU Pelindungan Data Pribadi No. 27/2022 atas Data Pribadi Spesifik | Kebocoran data rekam medis staf dapat memicu gugatan hukum pidana/perdata dan sanksi berat |
| `HRD-ASM-64` | Standar ambang batas aman dosis radiasi bagi staf radiologi dan kedokteran nuklir berpedoman pada regulasi BAPETEN (maksimal 20 mSv per tahun rata-rata dalam 5 tahun) | Standar keselamatan proteksi radiasi nasional untuk fasilitas kesehatan | Jika ambang batas tidak dipantau, staf berisiko tinggi menderita penyakit akibat radiasi tanpa mitigasi |
| `HRD-ASM-65` | Identitas pasien sumber pajanan pada kasus tertusuk jarum dihubungkan melalui nomor rekam medis SIMRS dengan persetujuan protokol informed consent darurat PPI | Mempercepat konfirmasi status infeksius sumber pajanan untuk ketepatan jenis profilaksis PEP | Tanpa data sumber pajanan, nakes terpaksa mengonsumsi regimen obat profilaksis keras yang mungkin tidak diperlukan |
| `HRD-ASM-66` | Hari kerja hilang (*Lost Time Injury* - LTI) dihitung otomatis secara berkesinambungan berdasarkan durasi surat istirahat medis (*sick leave*) terbitan Dokter K3RS | Menjamin akurasi indikator statistik keselamatan K3RS (Frekuensi & Keparahan Kecelakaan Kerja) | Data keparahan cedera kerja menjadi bias jika dicatat manual secara terpisah dari absensi Sub-07 |


---

## 50. Sub-Modul 21: Employee Self-Service (ESS) & Unified Approval Inbox (V2 Hardening) — Slice `S-A7-V2`

Wawancara bisnis disetujui pada **9 November 2026** melalui `/grill-me`. Pemilik produk menyetujui seluruh rekomendasi pada pertanyaan `HRD-Q-185` s.d. `HRD-Q-190` untuk mengunci arsitektur workflow persetujuan terpadu lintas modul HRD, matriks alur dinamis, pencegahan self-approval, pendelegasian wewenang berbatas waktu (*acting approver*), penegakan SLA & auto-eskalasi berjenjang, opsi perbaikan draf (*return for revision*), serta persetujuan massal bersyarat (*conditional bulk approval*).

### 50.1 Pertanyaan dan Hasil Keputusan

#### `HRD-Q-185`: Mekanisme Penentuan Rantai Persetujuan (*Approval Routing Matrix*) Lintas Jenis Permohonan HRD
* **Pilihan Disajikan:**
  * A. Matriks Persetujuan Dinamis Berbasis Tipe Permohonan & Konfigurasi Hirarki Organisasi (*Dynamic Policy-Driven Matrix*) — **(Direkomendasikan)**
  * B. Hirarki Tunggal Atasan Langsung Garis Lurus (*Strict Line-Manager Single Hierarchy*)
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-182`.

#### `HRD-Q-186`: Kebijakan Pencegahan *Self-Approval* (Prinsip 4-Mata / *Separation of Duties*) bagi Pejabat Struktural & Kepala Ruangan
* **Pilihan Disajikan:**
  * A. Hard-Block *Self-Approval* & Eskalasi Otomatis ke Atasan Satu Tingkat di Atasnya (*Skip-Level Routing*) — **(Direkomendasikan)**
  * B. Persetujuan Mandiri Diizinkan Khusus Jabatan Tertinggi / Direksi dengan Penanda Audit Khusus
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-183`.

#### `HRD-Q-187`: Kebijakan Pendelegasian Wewenang Persetujuan (*Delegation of Authority / Acting Approver*) Saat Atasan Berhalangan
* **Pilihan Disajikan:**
  * A. Pendelegasian Wewenang Digital Berbatas Waktu (*Time-Bound Digital Delegation*) dengan Verifikasi Pejabat Pengganti yang Sah — **(Direkomendasikan)**
  * B. Pengalihan Otomatis ke Atasan Pejabat Tersebut (*Auto-Fallback to Superior*) Tanpa Sistem Wakil
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-184`.

#### `HRD-Q-188`: Penegakan Batas Waktu Layanan (*SLA*) Persetujuan & Perilaku Saat Melewati Batas Waktu (*Overdue / Timeout Action*)
* **Pilihan Disajikan:**
  * A. Notifikasi Eskalasi Berjenjang Otomatis (*Auto-Escalate to Higher Superior*) Tanpa Persetujuan Otomatis — **(Direkomendasikan)**
  * B. Persetujuan Otomatis (*Auto-Approve on Timeout*) Khusus Permohonan Administratif Berisiko Rendah
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-185`.

#### `HRD-Q-189`: Opsi Tindakan Keputusan Approver: Persetujuan, Penolakan, dan Permintaan Revisi/Klarifikasi (*Revision Request*)
* **Pilihan Disajikan:**
  * A. Mendukung 3 Aksi Utama: *Approve*, *Reject* (dengan Alasan Wajib), dan *Return for Revision* (Koreksi Data) — **(Direkomendasikan)**
  * B. Hanya Mendukung 2 Aksi Biner (*Approve* atau *Reject*)
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-186`.

#### `HRD-Q-190`: Tata Kelola Fitur Persetujuan Massal (*Bulk Approval*) pada Dasbor *Unified Approval Inbox*
* **Pilihan Disajikan:**
  * A. Persetujuan Massal Bersyarat (*Conditional Bulk Approval*) Khusus Permohonan Sejenis Berisiko Rendah dengan Indikator Validasi Hijau — **(Direkomendasikan)**
  * B. Dilarang Persetujuan Massal (*Strict Single Approval Only*)
  * C. Other
* **Pilihan Pengguna:** **A (Disetujui)**
* **Keputusan Terkunci:** Menjadi `HRD-DEC-187`.

---

### 50.2 Rincian Keputusan Bisnis yang Mengikat

#### `HRD-DEC-182` — Matriks Alur Persetujuan Dinamis Berbasis Jenis Permohonan, Unit Kerja, dan Hirarki Profesi Medis / Manajerial

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-185` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Kebijakan Tata Kelola Workflow Rumah Sakit Quilvian; Standar Akreditasi STARKES Tata Kelola RS |
| Ringkasan | Sistem menetapkan alur rantai persetujuan dinamis (*Dynamic Approval Routing Matrix*): (1) **Pemetaan Matriks Multi-Dimensi:** Alur persetujuan ditentukan berdasarkan kombinasi parameter: `RequestType` (Cuti, Lembur, Tukar Shift, Koreksi Presensi, Restitusi, Pinjaman, Resign, Pelatihan, Surat), `DepartmentId`, `JobLevel`, dan `NominalAmount` (khusus klaim finansial); (2) **Rantai Bertingkat Fleksibel:** Mendukung 1 hingga 4 tahapan persetujuan (Step 1: Supervisor/Karu, Step 2: Kabid/Manajer, Step 3: Komite Profesi Medik/Keperawatan untuk staf klinis, Step 4: Direksi); (3) **Resolusi Dinamis Tanpa Hardcoding:** Sistem mengevaluasi pohon hierarki posisi aktif Sub-02 saat tiket dibuat. Jika ada perubahan pejabat struktural di rumah sakit, tiket baru otomatis mengikuti pejabat aktif tanpa perlu redeploy kode. |
| Implikasi Arsitektur | 1. Entitas `TrxWorkflowInstance`, `TrxWorkflowStepInstance`, dan `TrxWorkflowApproverAssignment`.<br>2. Service `WorkflowRoutingMatrixEngine` mengevaluasi aturan rute persetujuan.<br>3. Mencegah tiket tersasar ke pejabat yang salah atau terhenti karena perubahan struktur organisasi. |

#### `HRD-DEC-183` — Hard-Block Persetujuan Mandiri (*Anti Self-Approval*) & Alur Eskalasi Lewat-Tingkat (*Skip-Level Routing*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-186` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Prinsip Good Corporate & Clinical Governance; Pemisahan Wewenang (Separation of Duties / 4-Eyes Principle) |
| Ringkasan | Menegakkan pencegahan konflik kepentingan bagi seluruh pemegang jabatan di rumah sakit: (1) **Hard-Block Tombol Otorisasi:** Sistem secara mutlak memblokir dan menonaktifkan aksi persetujuan jika identitas pemohon sama dengan penerima persetujuan (`ApplicantEmployeeId == ApproverEmployeeId`); (2) **Eskalasi Lewat-Tingkat Otomatis (*Skip-Level Routing*):** Saat Kepala Ruangan, Kepala Instalasi, atau Manajer mengajukan permohonan, penugasan tiket persetujuan secara otomatis melompati dirinya dan dialihkan ke atasan langsung satu tingkat di atasnya (misal: pengajuan Karu dialihkan ke Kepala Bidang; pengajuan Direktur dialihkan ke Direktur Utama); (3) **Pengajuan Direktur Utama:** Permohonan administratif Direktur Utama dialihkan ke Ketua Dewan Pengawas / Pengurus Yayasan dengan penanda jejak audit khusus. |
| Implikasi Arsitektur | 1. Aturan validasi `VR-WF-02`: Eksepsi fatal `SelfApprovalProhibitedException` dilempar jika payload memuat ID pemohon yang sama dengan approver.<br>2. Penugasan step approver memfilter identitas pemohon dari daftar calon approver valid.<br>3. Menjamin akuntabilitas audit internal rumah sakit. |

#### `HRD-DEC-184` — Pendelegasian Wewenang Digital Berbatas Waktu (*Time-Bound Digital Delegation / Acting Approver*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-187` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Permenkes tentang Tata Kelola Rumah Sakit; Standar Administrasi Delegasi Pelaksana Harian (Plh/Plt) |
| Ringkasan | Menyediakan kepastian layanan persetujuan saat pejabat berwenang berhalangan hadir: (1) **Registrasi Delegasi Terjadwal:** Pejabat struktural dapat mendaftarkan pendelegasian wewenang persetujuan kepada pejabat setara atau Pelaksana Harian (Plh / misal: Wakil Karu / Senior Shift Coordinator) dengan menetapkan `StartDate`, `EndDate`, dan `DelegatedRequestTypes` (semua atau permohonan tertentu); (2) **Aktivasi Otomatis via Status Cuti Sub-08:** Jika atasan mengambil cuti tahunan di Sub-08 dan belum mendaftarkan delegasi manual, sistem menampilkan prompt wajib menunjuk Plh sebelum cuti disahkan; (3) **Jejak Audit Bertanda Ganda (*Dual-Identity Audit Trail*):** Keputusan persetujuan yang dieksekusi oleh Plh mencatat dua identitas: pejabat definitif pemberi wewenang dan pegawai aktual penerima delegasi (`ApprovedByDelegatedId = PlhUserId, OnBehalfOfId = PrincipalUserId`). |
| Implikasi Arsitektur | 1. Entitas `TrxApprovalDelegation` dengan relasi ke pemberi wewenang dan penerima delegasi.<br>2. Resolver inbox menyertakan filter tiket delegasi aktif (`IncludeDelegatedRequests = true`).<br>3. Mencegah kemacetan operasional bangsal rawat inap saat kepala ruangan cuti. |

#### `HRD-DEC-185` — Penegakan Batas Waktu Layanan (*SLA*) Persetujuan & Penolakan Auto-Approve Demi Keselamatan Pasien

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-188` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Standar Pelayanan Minimal Rumah Sakit; Patient Safety & Staffing Continuity Policy |
| Ringkasan | Menegakkan disiplin SLA pelayanan permohonan kepegawaian tanpa mengorbankan keselamatan kerja: (1) **Konfigurasi SLA Spesifik per Jenis Request:** Waktu tanggap ditetapkan: 24 jam untuk Tukar Shift & Cuti Darurat; 48 jam untuk Lembur Terjadwal & Cuti Tahunan; 72 jam untuk Klaim Reimbursement & SPPD; (2) **Penolakan Auto-Approve Secara Mutlak (*No Auto-Approve*):** Sistem dilarang secara keras melakukan persetujuan otomatis saat SLA habis, karena persetujuan jadwal/cuti tanpa tinjauan manusia dapat melumpuhkan kuota minimal perawat bangsal dan mengancam keselamatan pasien; (3) **Eskalasi Otomatis ke Atasan Lebih Tinggi (*Auto-Escalation Worker*):** Background worker `WorkflowSlaEscalationWorker` (`WF-W1`) memindai tiket pending yang mendekati H-4 jam batas SLA untuk mengirimkan notifikasi darurat, dan memindahkan kepemilikan persetujuan ke atasan tingkat di atasnya jika batas SLA terlampaui. |
| Implikasi Arsitektur | 1. Background worker `WF-W1` berjalan periodik setiap 15 menit memantau `SlaDeadline`.<br>2. Log status `TrxWorkflowStatusHistory` mencatat status `EscalatedDueToTimeout`.<br>3. Menjamin transparansi kinerja manajerial kepala ruangan dalam memproses request staf. |

#### `HRD-DEC-186` — Tri-State Action Approval: Persetujuan, Penolakan dengan Alasan Wajib, dan Pengembalian Revisi (*Return for Revision*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-189` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Praktik Kolaboratif Manajemen SDM Rumah Sakit; Efisiensi Alur Kerja Administrasi Digital |
| Ringkasan | Menyediakan 3 opsi tindakan keputusan yang manusiawi dan efisien bagi approver: (1) **Persetujuan (*Approve*):** Meneruskan permohonan ke tahapan persetujuan berikutnya atau mengeksekusi aksi final ke domain hilir; (2) **Penolakan Final (*Reject*):** Menghentikan alur permohonan secara permanen dengan **kewajiban mengisi alasan penolakan tertulis minimal 15 karakter** (`VR-WF-05`); (3) **Pengembalian untuk Revisi (*Return for Revision*):** Mengembalikan tiket ke staf pemohon dengan status `ReturnedForRevision` disertai catatan perbaikan (misal: minta geser tanggal dinas atau unggah ulang lampiran surat dokter yang buram). Staf dapat menyunting dan mengajukan ulang draf tanpa kehilangan riwayat permohonan atau mengulang pengisian formulir dari awal. |
| Implikasi Arsitektur | 1. State machine mendukung transisi `Submitted` -> `ReturnedForRevision` -> `Resubmitted`.<br>2. Entitas `TrxWorkflowComment` menyimpan thread riwayat komunikasi revisi antara atasan dan staf.<br>3. Menghindari kelelahan administratif staf medis akibat formulir yang sering ditolak mutlak. |

#### `HRD-DEC-187` — Persetujuan Massal Bersyarat (*Conditional Bulk Approval*) Khusus Permohonan Berisiko Rendah & Indikator Validasi Bersih

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-190` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Efisiensi Operasional Manajerial Rumah Sakit; Kontrol Internal Otomatis (Automated Safeguards) |
| Ringkasan | Memberikan kemudahan bagi atasan dengan ratusan bawahan tanpa menurunkan standar kehati-hatian: (1) **Kriteria Persetujuan Massal Diizinkan:** Fitur centang banyak (*bulk select & approve*) hanya aktif untuk jenis permohonan berisiko rendah (permohonan lembur rutin akhir bulan, cuti tahunan yang kuotanya cukup, dan surat keterangan kerja) di mana sistem telah memvalidasi seluruh syarat indikator berwarna **HIJAU** (saldo cukup, tidak bentrok roster, tidak melewati batas maksimal jam lembur regulasi); (2) **Pengecualian Mutlak (*Strict Single Approval Required*):** Permohonan tukar shift kritis nakes rawat inap/IGD, permohonan klaim uang di atas plafon tertentu, pengunduran diri, atau permohonan yang memiliki tanda peringatan (*warning/conflict badge*) **DILARANG disetujui massal** dan wajib dibuka lembar detailnya satu per satu; (3) **Otorisasi Konfirmasi PIN / Tanda Tangan Digital:** Eksekusi persetujuan massal mensyaratkan 1 kali konfirmasi dialog modal keamanan dengan memasukkan PIN atau verifikasi biometrik. |
| Implikasi Arsitektur | 1. Endpoint `POST /api/v1/hrd/workflow/approvals/bulk-approve` memvalidasi kelayakan tiap item dalam batch.<br>2. Item yang memiliki konflik atau bertanda restriksi otomatis diskip dan dikembalikan sebagai ringkasan penolakan batch.<br>3. Menghemat 70% waktu administrasi atasan perawat dan dokter spesialis. |

---

### 50.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-67` | Engine workflow di backend bertindak sebagai orkestrator sentral terpadu yang memicu domain-service hilir via domain events / service interfaces | Menjamin konsistensi status dan isolasi tanggung jawab (Single Responsibility Principle) | Jika workflow mengeksekusi langsung database domain lain, terjadi tightly-coupled architecture yang rapuh |
| `HRD-ASM-68` | Waktu SLA dihitung berdasarkan jam kerja operasional untuk staf non-shift (Senin-Jumat) dan jam kalender 24/7 untuk staf pelayanan medis shift | Menyesuaikan realitas operasional pelayanan rumah sakit gawat darurat | Perhitungan SLA menjadi bias jika staf gawat darurat diperlakukan memakai hari libur kantor |
| `HRD-ASM-69` | Delegasi wewenang yang berakhir masa berlakunya otomatis dicabut hak aksesnya oleh worker sistem pada tengah malam tanggal berakhir | Menghindari penyalahgunaan wewenang persetujuan oleh Pelaksana Harian pasca atasan aktif kembali | Mantan Plh tetap bisa menyetujui request staf setelah kepala ruangan resmi masuk dinas |
| `HRD-ASM-70` | Persetujuan massal mengeksekusi transaksi database secara berurutan (*batch transactional*) dengan pola partial success dan ringkasan eksekusi | Menghindari kegagalan seluruh batch hanya karena 1 tiket permohonan mengalami perubahan kondisi | Beban database melonjak dan timeout jika satu batch memproses ribuan data secara paralel tak terkontrol |


---

## 51. Keputusan Bisnis Sub-Modul 13: Perjalanan Dinas & Manajemen Biaya Operasional (Business Travel & Expense Management) — Slice `S-D5`

Tanggal Wawancara: 9 November 2026  
Status Scope: **APPROVED** — Menutup status `DEFERRED` dari Slice `S-D5` dan mengunci tata kelola perjalanan dinas nakes dan pengeluaran operasional non-trip rumah sakit.  
Dasar Referensi: Praktik Rumah Sakit Indonesia (Siloam RS-10), Standar Akreditasi Kemenkes STARKES, dan Peraturan Pemerintah Pengupahan (PP 36/2021 & PP 49/2025).

### 51.1 Batas Ruang Lingkup (Scope Boundaries)

* **Di dalam scope:**
  1. Pengajuan dan persetujuan Surat Perintah Perjalanan Dinas (SPPD) untuk nakes dan staf rumah sakit (seminar ilmiah/CME, studi banding akreditasi, workshop Kemenkes, pendampingan pasien rujukan, dan tugas manajerial antar-cabang).
  2. Pengajuan klaim penggantian biaya operasional non-perjalanan dinas (*Non-Trip Expense Claim*) untuk kebutuhan mendesak lokal (pembelian reagen/kasa darurat di apotek rekanan, konsumsi rapat komite medik cito, ongkos kurir sampel darah lab).
  3. Tata kelola uang muka kerja (*Travel Cash Advance*) maksimal 80% dari estimasi disetujui, alur persetujuan atasan & Finance, serta pencairan via kasir/transfer.
  4. Standarisasi uang harian (*Per Diem Allowance*) berbasis sistem lumpsum baku multi-dimensi (zonasi wilayah lokal/nasional/internasional dan grade jabatan nakes Golongan I s.d. V).
  5. Rekonsiliasi penyelesaian selisih (*Expense Settlement*) dengan batas SLA 7 hari kalender, pengembalian sisa dana kas, dan penegakan pemotongan otomatis via payroll Sub-10 jika menunggak > 30 hari (`INT-HR-55`).
  6. Validasi bukti pengeluaran sah (invoice hotel ber-NPWP, boarding pass) dan penanganan khusus deklarasi darurat tanpa bukti kuitansi (*Declaration of Missing Receipts*) maksimal Rp 150.000 / 10% total klaim.
  7. Integrasi otomatis pencatatan kehadiran "Hadir Dinas Luar" pada modul Presensi Sub-07 dan gembok validasi ketat (*hard-stop*) penjadwalan dinas pada modul Roster Sub-06 (`INT-HR-97`).

* **Di luar scope:**
  1. Jurnal pembukuan akuntansi kas besar/bank (General Ledger & AP Journal) milik Departemen Keuangan/Finance RS.
  2. Kontrak korporat kerjasama tahunan tiket pesawat/hotel skala besar milik Bagian Umum/Procurement RS.
  3. Klaim restitusi biaya berobat pegawai/keluarga (milik Sub-11 Restitusi Medis dan Sub-12 Manajemen Benefit).

---

### 51.2 Keputusan Bisnis yang Dikunci (`HRD-DEC-188` s.d. `HRD-DEC-193`)

#### `HRD-DEC-188` — Pemisahan Alur Surat Perintah Perjalanan Dinas (SPPD) vs Penggantian Biaya Operasional Non-Trip (*Expense Claim*)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-191` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Praktik Tata Kelola Keuangan Rumah Sakit; Standar Audit Kepatuhan Akreditasi |
| Ringkasan | Sistem memisahkan secara tegas dua jenis transaksi pengeluaran operasional: (1) **Surat Perintah Perjalanan Dinas (SPPD / Business Travel):** Formulir penugasan luar kota/fasilitas yang memuat kota tujuan, tanggal dinas, moda transportasi, akomodasi, uang harian, dan surat tugas resmi; (2) **Klaim Pengeluaran Operasional Non-Trip (Expense Claim):** Formulir penggantian biaya langsung operasional lokal tanpa bepergian (misal: pembelian reagen cito di apotek luar, konsumsi rapat akreditasi, biaya transportasi kurir spesimen lab) yang hanya memerlukan tanggal transaksi, kategori beban, nota kuitansi, dan deskripsi kebutuhan. Keduanya bermuara pada antarmuka persetujuan atasan terpadu (`Unified Approval Inbox` Sub-21). |
| Implikasi Arsitektur | 1. Bounded context `BusinessTravelManagement` menangani entitas `TrxBusinessTravelRequest` dan entitas pendukung perjalanannya.<br>2. Bounded context `ExpenseManagement` menangani entitas `TrxExpenseClaim` dan `TrxExpenseClaimItem` secara mandiri tanpa memaksakan pembuatan SPPD fiktif.<br>3. Mencegah birokrasi berbelit dan menjaga akuntabilitas audit keuangan. |

#### `HRD-DEC-189` — Kebijakan Pencairan Uang Muka Perjalanan Dinas (*Travel Advance*) Maksimal 80% & Verifikasi 2-Pintu

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-192` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Kebijakan Manajemen Likuiditas Kas Korporat Rumah Sakit; Mitigasi Piutang Karyawan |
| Ringkasan | Staf yang ditugaskan perjalanan dinas berhak mengajukan Uang Muka Kerja (*Travel Advance*) dengan ketentuan: (1) **Plafon Maksimal 80%:** Uang muka dibatasi maksimal **80% dari total estimasi biaya yang disetujui** (tiket, hotel, dan uang saku harian) guna mencegah kelebihan pembayaran (*excess advance*) yang sulit ditagih; (2) **Alur Persetujuan 2-Pintu:** Wajib disetujui oleh Atasan Langsung (urgensi kedinasan) dan Finance/Treasury Manager (verifikasi ketersediaan dana kas); (3) **Kanal Pencairan:** Ditransfer ke rekening bank payroll pegawai atau dicairkan via voucher kasir RS (`TrxTravelAdvancePayment`); (4) **Dispensasi Khusus Cito:** Tugas darurat mendadak (< 24 jam, misal: evakuasi pasien rujukan kritis) diizinkan meminta uang muka 100% dengan dispensasi Direktur Keuangan. Sisa 20% biaya riil dicairkan saat settlement disahkan. |
| Implikasi Arsitektur | 1. Entitas `TrxTravelAdvanceRequest` mencatat `RequestedAmount`, `ApprovedAmount`, dan relasi ke `TrxBusinessTravelRequest`.<br>2. Status advance dipantau: `Draft`, `Submitted`, `ManagerApproved`, `FinanceApproved`, `Paid`, `Settled`.<br>3. Mencegah uang muka gantung yang membebani neraca keuangan rumah sakit. |

#### `HRD-DEC-190` — Standarisasi Uang Harian (*Per Diem Allowance*) Berbasis Sistem Lumpsum Matriks Zonasi Wilayah & Grade Nakes

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-193` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Standar Praktik Perjalanan Dinas BUMN/RS Swasta Modern (Siloam RS-10); Efisiensi Verifikasi Audit |
| Ringkasan | Uang harian (*per diem allowance*) untuk makan, transportasi lokal dalam kota, dan uang saku diberikan dalam bentuk **lumpsum tetap per hari tanpa kewajiban melampirkan struk makan/ojek receh**. Besaran tarif ditentukan otomatis oleh sistem melalui tabel master `MstTravelAllowanceRate` berdasarkan dua dimensi: (1) **Zonasi Tujuan:** Zona 1 (Lokal/Dalam Provinsi), Zona 2 (Luar Provinsi/Nasional), Zona 3 (Internasional); dan (2) **Golongan/Grade Nakes:** Golongan I-II (Pelaksana/Perawat Pelaksana), Golongan III (Karu/Dokter Umum/Supervisor), Golongan IV-V (Dokter Spesialis/Manajer/Direksi). Biaya transportasi antar-kota (pesawat/kereta) dan hotel tetap mengikuti sistem *at-cost* (sesuai invoice resmi penyedia). |
| Implikasi Arsitektur | 1. Engine backend menghitung otomatis `EstimatedAllowanceAmount = TravelDayCount * RatePerDiem`.<br>2. Bagian verifikasi keuangan terbebas dari memeriksa ribuan kuitansi makan warung yang rawan manipulasi.<br>3. Menjamin keadilan hak kompensasi dinas nakes secara transparan. |

#### `HRD-DEC-191` — Batas Waktu Pertanggungjawaban (*Settlement SLA*) 7 Hari & Penegakan Otomatis Pemotongan Payroll Jika Menunggak > 30 Hari

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-194` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Standar Akuntansi Keuangan Rumah Sakit; Ketetapan Penggajian PP 36/2021 & PP 49/2025 (`HRD-DEC-009`) |
| Ringkasan | Penegakan disiplin tutup buku kas pertanggungjawaban dinas (*Expense Settlement*): (1) **SLA Penyerahan 7 Hari Kalender:** Pegawai wajib menyerahkan laporan pengeluaran riil dan dokumen bukti di portal ESS maksimal 7 hari kalender pasca kepulangan; (2) **Penyelesaian Selisih Kas:** Jika aktual > uang muka, Kasir RS membayarkan selisih kurang dalam 3 hari kerja; jika uang muka > aktual, pegawai wajib mengembalikan sisa dana (*refund*) dalam 3 hari kerja; (3) **Pembekuan Hak SPPD Baru (H+14 Hari):** Pegawai yang belum menyelesaikan settlement > 14 hari diblokir otomatis dari pengajuan SPPD berikutnya (*freeze travel privilege*); (4) **Otomasi Pemotongan Payroll (H+30 Hari):** Jika settlement menunggak > 30 hari hingga akhir bulan, sistem secara otomatis meneruskan sisa piutang uang muka yang belum dipertanggungjawabkan ke modul Penggajian Sub-10 (`S-B5`) sebagai potongan gaji bulanan resmi (`HRD-DEC-009`, `INT-HR-55`). |
| Implikasi Arsitektur | 1. Background worker `TravelSettlementOverdueWorker` (`TRV-W2`) memantau keterlambatan penyerahan settlement.<br>2. Integrasi ke `TrxEmployeeDeductionSchedule` pada Sub-11 dan `TrxPayrollItemDetail` pada Sub-10 via event `TravelAdvanceDefaulted`.<br>3. Menjamin zero piutang macet perjalanan dinas pegawai. |

#### `HRD-DEC-192` — Kebijakan Validasi Kuitansi Sah & Deklarasi Biaya Darurat Tanpa Nota (*Declaration of Missing Receipts*) Maksimal 10%

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-195` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Prosedur Pengendalian Internal (Internal Control) Keuangan Rumah Sakit; Mitigasi Kondisi Darurat Medis |
| Ringkasan | Pengendalian keabsahan bukti pembayaran pengeluaran: (1) **Kewajiban Bukti Sah At-Cost:** Seluruh pengeluaran tiket antar-kota, sewa ambulans rujukan, dan hotel wajib melampirkan invoice resmi ber-NPWP / boarding pass sah; (2) **Formulir Deklarasi Biaya Tanpa Kuitansi (*Declaration of Missing Receipts*):** Khusus pengeluaran darurat lapangan yang mustahil mendapatkan kuitansi formal (misal: ojek darurat antar sampel darah di daerah terpencil, sewa perahu penyeberangan evakuasi pasien, tips porter darurat), sistem menyediakan formulir deklarasi tertulis; (3) **Plafon Pengaman (*Safety Guardrail*):** Dibatasi maksimal **Rp 150.000 per transaksi** dan total akumulasi maksimal **10% dari total klaim perjalanan dinas** (`VR-TRV-15`), wajib mencantumkan kronologi alasan darurat dan ditandatangani persetujuan atasan langsung. |
| Implikasi Arsitektur | 1. Model `TrxTravelExpenseItem` dan `TrxExpenseClaimItem` memiliki field `IsMissingReceiptDeclared`, `MissingReceiptReason`, dan `MissingReceiptApprovedBy`.<br>2. Validasi menolak klaim jika total deklarasi melebihi batas 10% tanpa otorisasi Direktur Keuangan.<br>3. Melindungi staf medis dari kerugian pribadi saat menghadapi kedaruratan di lapangan. |

#### `HRD-DEC-193` — Integrasi Status Presensi "Hadir Dinas Luar" (Sub-07) & Gembok Hard-Stop Roster Medis (Sub-06)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-196` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 9 November 2026 |
| Evidence | Keselamatan Pasien (Patient Safety); Kepastian Rasio Ketenagaan Nakes Standar Akreditasi Kemenkes |
| Ringkasan | Menghubungkan persetujuan perjalanan dinas dengan kesinambungan pelayanan medis rumah sakit: (1) **Sinkronisasi Presensi Otomatis (Sub-07):** Saat status SPPD berubah menjadi `Approved`, sistem otomatis mencatat rekam presensi pegawai pada rentang tanggal dinas sebagai **Hadir Bertugas Dinas Luar (*Official Business Duty*)** (`INT-HR-97`), sehingga pegawai tidak ditandai alpa/terlambat dan tunjangan kehadiran tetap dihitung sah; (2) **Gembok Validasi Ketat (*Hard-Stop*) Roster Medis (Sub-06):** Sistem secara otomatis memasang status proteksi jadwal (*roster restriction lock*) pada modul Penjadwalan Kerja Sub-06 (`INT-HR-97`, `VR-TRV-06`). Kepala Ruangan/Supervisor dicegah secara keras menjadwalkan dokter atau perawat tersebut pada shift jaga bangsal atau jaga malam selama tanggal perjalanan dinas untuk menghindari jadwal fiktif (*ghost shift*) dan kekosongan tenaga medis. |
| Implikasi Arsitektur | 1. Event `Hrd.BusinessTravel.TravelApproved` memicu webhook internal ke modul presensi Sub-07 dan modul roster Sub-06.<br>2. Jika jadwal dinas sudah terlanjur dibuat sebelum SPPD terbit, sistem memicu notifikasi peringatan pergantian staf pengganti (*substitute nurse*) kepada Kepala Ruangan.<br>3. Mencegah malpraktik akibat kekurangan perawat jaga di bangsal rawat inap. |

---

### 51.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-71` | Seluruh perhitungan selisih settlement uang muka vs aktual diproses secara transaksional di database HRD dan diteruskan salinannya ke Kasir/Finance | Menjaga konsistensi data riwayat perjalanan staf sebelum proses pencairan/pengembalian fisik | Terjadi diskrepansi saldo uang muka antara pembukuan kasir dan catatan pegawai |
| `HRD-ASM-72` | Nilai tukar mata uang asing (*Currency Exchange Rate*) untuk perjalanan dinas internasional menggunakan kurs tengah Bank Indonesia pada tanggal transaksi | Menjamin kepastian konversi biaya dinas luar negeri nakes ke Rupiah secara objektif | Selisih kurs memicu sengketa nilai penggantian biaya antara rumah sakit dan pegawai |
| `HRD-ASM-73` | Penyimpanan berkas foto kuitansi/boarding pass menggunakan format terkompresi PDF/JPG aman terisolasi di server penyimpanan internal RS | Memenuhi syarat audit pajak dan akreditasi rumah sakit tanpa menghabiskan kuota storage | Berkas kuitansi hilang atau tidak dapat diaudit oleh KAP independen |
| `HRD-ASM-74` | Integrasi pemotongan payroll untuk settlement menunggak > 30 hari mematuhi aturan batas maksimal pemotongan upah 50% PP 36/2021 | Kepatuhan hukum ketenagakerjaan Republik Indonesia dan perlindungan hak dasar pegawai | Terjadi pelanggaran regulasi ketenagakerjaan jika gaji staf terpotong habis hingga minus |

---

## 52. Amendment Pass — Penyelarasan PRD "Penjadwalan & Kehadiran" (12 menu Notion) dengan Slice `S-B4` dan `S-B1`

| Field | Isi |
| --- | --- |
| Jenis pass | **Amendment pass**. Blueprint sudah disetujui; bagian ini menambah revisi keputusan tanpa menghapus histori |
| Revision decision log | `36` (melanjutkan `decision_revision: 35` pada manifest) |
| Status bagian | Wawancara **selesai** 12 November 2026. Keputusan `HRD-DEC-194` s.d. `HRD-DEC-214` `approved` oleh pengguna; asumsi `HRD-ASM-75` s.d. `HRD-ASM-82` masih `draft` (lihat 52.7) — **seluruhnya disetujui pengguna pada bagian 53.3** |
| Tanggal dibuka | 12 November 2026 |
| Pemicu | `PRD-HRD-PK-001` versi 1.0 "Penjadwalan & Kehadiran", disusun dari tiga tangkapan layar Notion (12 menu, 58 submenu) yang diserahkan pengguna pada 12 November 2026 |
| Pemilik keputusan | Pengguna (`HRD-DEC-015`) |
| Backend yang dibaca | `NewQuilvianSystemBackend` commit `a437ae42` (branch `yoga`) |
| Frontend yang dibaca | `QuilvianSystemFrontendDev` commit `6a5658269` (branch `YogaV2`) |
| Peta kemampuan | `01-existing-capability-map.md` masih diaudit pada `BE@ecdc135` / `FE@2a1cea7`, sehingga **berpotensi basi**. Fakta kode pada bagian ini berasal dari pembacaan langsung pada commit di atas; `/qv-trace` mode *impact scan* disarankan sesudah pass ini |
| Dampak ke manifest | Sidik jari (*hash*) berkas ini berubah. `input_revision_hash` pada `blueprint-manifest.md` perlu disegarkan pada pass desain berikutnya |

### 52.1 Batas scope — disetujui pengguna 12 November 2026

**Satu kalimat batas scope:** pass ini menyelaraskan susunan 12 menu "Penjadwalan & Kehadiran"
dengan keputusan `S-B4` dan `S-B1` yang sudah disetujui, lalu menetapkan aturan bisnis untuk
celah yang belum pernah diputuskan.

**Di dalam scope:**

1. Enam pertentangan antara PRD dan keputusan yang sudah `approved` (bagian 52.3).
2. Aturan bisnis untuk celah baru:
   - laporan dan ekspor (menu M12);
   - dashboard kehadiran (M01);
   - master hari libur, aturan presensi, toleransi, dan perangkat absen (M02, M06);
   - dispensasi dan tugas belajar, **sebatas dampaknya ke jadwal dan kehadiran** (M08);
   - kegagalan perangkat absen (M07);
   - eskalasi dan petugas cadangan siaga (M05);
   - Jadwal Saya di layanan mandiri pegawai (ESS);
   - arti submenu "Realisasi Jenis Tambahan" (M09).
3. Kedudukan 12 menu Notion sebagai susunan navigasi.

**Di luar scope — untuk modul lain (cukup titik sentuhnya):**

| Hal | Pemilik | Titik sentuh yang boleh dibahas |
| --- | --- | --- |
| Aturan internal cuti: saldo, carry-forward, recall | `S-B2` (`HRD-DEC-110` s.d. `115`) | Cuti yang disetujui memblokir jadwal (`B2`) dan tidak dihitung alpa |
| Aturan internal lembur: kuota, cuti pengganti lembur, cut-off | `S-B3` (`HRD-DEC-116` s.d. `121`) | Menu M09 menunjuk ke layar lembur yang sudah ada |
| Standar ketenagaan dan hitungan kebutuhan tenaga | `S-D1` | Menu M10 membaca standar dan gap tenaga |
| Kewenangan klinis dan STR/SIP | `S-C1` | Peringatan `W5` pada roster |
| Diklat, pelatihan eksternal, ikatan dinas | `S-C2` | Dampak tugas belajar ke jadwal |
| Perhitungan rupiah gaji | `S-B5` | Serah terima data kehadiran |
| Jadwal praktik dokter | Health Services (`HRD-DEC-006`) | Tidak disentuh |
| Kontrak siaga sisi Laboratorium | Modul Laboratorium (`LAB-DEC-111`) | Kosakata status `TrxOnCallAssignment` (`INT-HR-39`) |
| Layar `S-B1`, `S-D1`, dan layar lembur `S-B3` yang masih berisi data contoh | Delivery, bukan keputusan | Tidak ditanyakan ulang |

### 52.2 Fakta dari kode (bukan keputusan)

Fakta berikut dibaca langsung dari kode. Fakta tidak ditanyakan kepada pengguna.

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-058` | Sebagian besar isi 12 menu sudah punya backend: periode roster (buat, isi pegawai otomatis, salin periode lalu, terapkan pola, periksa, terbitkan, tutup), tukar shift, ubah jadwal, ganti petugas, siaga dan pemanggilan, log mesin absen, rekap harian, koreksi, izin pulang cepat, dinas luar, tutup dan buka kembali periode kehadiran, cuti, lembur, dan kebutuhan tenaga | `BE@a437ae42` `Areas/Corporate/HumanResource/SchedulingManagement/Controllers/RosterPeriodController.cs`, `AttendanceManagement/Controllers/*`, `LeaveManagement/Controllers/*`, `OvertimeManagement/Controllers/*`, `WorkforcePlanning/Controllers/*` |
| `HRD-TF-059` | Model `MstHoliday`, `MstAttendancePolicy`, `MstGracePeriodPolicy`, `MstAttendanceDevice`, `MstAttendanceLocation`, `MstMinimumRestPolicy`, dan `MstRosterPolicy` ada, tetapi **tidak punya controller**. Hari libur hanya disinggung saat menghapus kalender kerja | `BE@a437ae42` `MasterData/AttendanceAndSchedule/Models/*`; `WorkCalendarController.cs:193` |
| `HRD-TF-060` | Toleransi terlambat saat ini satu angka untuk seluruh rumah sakit (`GracePeriodMinutes`), dan konversi absen tidak lengkap menjadi `Absent` bisa dinyalakan atau dimatikan lewat setelan (`AutoConvertIncompleteToAbsent`) | `BE@a437ae42` `AttendanceManagement/Models/HrdAttendanceSetting.cs:23`, `:38` |
| `HRD-TF-061` | Tidak ada endpoint laporan atau ekspor untuk shift, kehadiran, cuti, keterlambatan, lembur, maupun rekap per unit | Pencarian route ber-`report` pada `Areas/Corporate/HumanResource` untuk area tersebut tidak menemukan hasil, `BE@a437ae42` |
| `HRD-TF-062` | Layar Jadwal Saya sudah ada, tetapi fungsi pengambil datanya sengaja melempar galat "Daftar jadwal kerja milik sendiri belum tersedia di server", karena server belum punya endpoint jadwal milik sendiri | `FE@6a5658269` `src/lib/services/hr/employee-self-service.js:88` |
| `HRD-TF-063` | Pemberitahuan pada Ganti Petugas hanya berupa teks di respons, belum benar-benar dikirim. Pengirim pemberitahuan bergantung pada `BE-HRD-314` yang baru sebagian (lonceng dalam aplikasi) | `BE@a437ae42` `SchedulingManagement/Services/ShiftReplacementService.cs:414`; `roadmap/backend-unfinished-work.md` kelompok A |
| `HRD-TF-064` | Penugasan siaga menyimpan `IsCalledIn`, `ExpectedResponseMinutes`, `ResponseMinutes`, `IsSlaMet`, dan `CalledByUnitId`. Belum ada daftar cadangan, tingkat eskalasi, maupun status "diterima/ditolak/kedaluwarsa" | `BE@a437ae42` `SchedulingManagement/Models/TrxOnCallAssignment.cs:25-68` |
| `HRD-TF-065` | Konsep dispensasi kehadiran, tugas belajar, dan kejadian gangguan perangkat absen tidak ditemukan di kode. Kata "dispensasi" hanya muncul pada pesan batas cuti 12 hari | `BE@a437ae42` `LeaveManagement/Services/LeaveRequestCalculationService.cs:586` |
| `HRD-TF-066` | Periode **kehadiran** sudah bisa dibuka kembali (`POST /{id}/reopen`, `HRD-DEC-108`), sedangkan periode **roster** yang `Closed` terkunci mutlak (`HRD-DEC-102`) | `BE@a437ae42` `AttendanceManagement/Controllers/AttendancePeriodController.cs:162` |

### 52.3 Pertentangan yang harus diputuskan

| ID | Isi PRD | Keputusan yang berlaku | Contoh dampak |
| --- | --- | --- | --- |
| `HRD-CF-01` | FR-03.04 dan bagian 7: roster melewati `InReview` dan disetujui sebelum terbit | `HRD-DEC-098`: Kepala Unit langsung menerbitkan, Kepala Bidang hanya diberi tahu | Roster ICU Februari 2027 yang selesai disusun Sari tanggal 25 Januari: menurut keputusan lama langsung terbit; menurut PRD menunggu Kepala Bidang |
| `HRD-CF-02` | Bagian 4.1 dan BR-10: setiap perubahan sesudah terbit disetujui dulu dan membuat versi roster baru | `HRD-DEC-101`: Ganti Petugas oleh Kepala Unit langsung berlaku, status tetap `Published` | Budi sakit pukul 21.00 untuk Shift Malam pukul 21.00: menurut keputusan lama Tono langsung tercatat; menurut PRD menunggu persetujuan |
| `HRD-CF-03` | FR-02.05: toleransi terlambat berbeda per unit, shift, atau kelompok | `HRD-DEC-105`: satu toleransi 10 menit untuk seluruh rumah sakit | IGD ingin 5 menit, kantor 15 menit: keputusan lama tidak memungkinkan |
| `HRD-CF-04` | FR-01.04: pegawai tanpa bukti hadir ditandai "menunggu verifikasi" sebelum final | `HRD-DEC-106`: absen tidak lengkap otomatis menjadi `Absent` saat periode ditutup | Rina hanya scan masuk pada 10 Februari: menurut keputusan lama otomatis `Absent` saat tutup periode |
| `HRD-CF-05` | Bagian 7: status panggilan siaga `Queued/Sent/Acknowledged/Declined/Expired/Resolved` | `HRD-DEC-103`: status penugasan siaga tetap `Active` saat dipanggil, demi kontrak Lab `INT-HR-39` | Bila status penugasan diubah menjadi `Acknowledged`, Lab bisa menganggap analis siaga tidak aktif |
| `HRD-CF-06` | FR-11.04 dan BR-16: periode terkunci dapat dibuka lewat prosedur resmi | `HRD-DEC-102`: roster `Closed` terkunci mutlak; `HRD-DEC-108`: periode kehadiran boleh dibuka darurat | Salah jadwal Januari ditemukan 5 Februari sesudah roster ditutup |

### 52.4 Daftar pertanyaan pass ini

Pertanyaan diajukan satu per satu. Kolom status diperbarui setiap kali pengguna menjawab.

| ID | Pertanyaan | Memblokir | Status |
| --- | --- | --- | --- |
| `HRD-Q-197` | Batas scope pass ini | `DESIGN` | `resolved` — disetujui pengguna 12 November 2026 (bagian 52.1) |
| `HRD-Q-198` | `HRD-CF-01`: perlu persetujuan sebelum roster terbit? | `DESIGN` | `resolved` — `HRD-DEC-194` |
| `HRD-Q-199` | `HRD-CF-02`: perubahan sesudah terbit langsung berlaku atau disetujui dulu, dan apakah membuat versi baru? | `DESIGN` | `resolved` — `HRD-DEC-195` |
| `HRD-Q-200` | `HRD-CF-03`: toleransi terlambat tunggal atau berbeda per unit/shift? | `DESIGN` | `resolved` — `HRD-DEC-196` |
| `HRD-Q-201` | `HRD-CF-04`: absen tanpa bukti saat tutup periode | `DESIGN` | `resolved` — `HRD-DEC-197` (sub-butir nol scan dipindah ke `HRD-Q-214`) |
| `HRD-Q-202` | `HRD-CF-05`: status panggilan siaga | `DESIGN` | `resolved` — `HRD-DEC-198` |
| `HRD-Q-203` | `HRD-CF-06`: buka kembali periode roster | `DESIGN` | `resolved` — `HRD-DEC-199` |
| `HRD-Q-204` | Arti dan pemilik dispensasi kehadiran | `DESIGN` | `resolved` — `HRD-DEC-200` (rincian pengajuan pada `HRD-ASM-76` `draft`) |
| `HRD-Q-205` | Tugas belajar: pemilik dan dampaknya ke jadwal | `DESIGN` | `resolved` — `HRD-DEC-201` |
| `HRD-Q-206` | Kegagalan perangkat absen: siapa mencatat dan apa akibatnya | `DESIGN` | `resolved` — `HRD-DEC-202` (batas jam pada `HRD-ASM-77` `draft`) |
| `HRD-Q-207` | Arti submenu "Realisasi Jenis Tambahan" | `DESIGN` | `resolved` — `HRD-DEC-203` |
| `HRD-Q-208` | Eskalasi dan petugas cadangan siaga | `DESIGN` | `resolved` — `HRD-DEC-204`, `HRD-DEC-205` (cadangan vs Lab pada `HRD-ASM-78` `draft`) |
| `HRD-Q-209` | Laporan dan ekspor: siapa boleh, format, dan perlindungan data | `DESIGN` | `resolved` — `HRD-DEC-206` (peran lain pada `HRD-ASM-79` `draft`) |
| `HRD-Q-210` | Dashboard kehadiran: pengguna dan cakupan data | `DESIGN` | `resolved` — `HRD-DEC-208` |
| `HRD-Q-211` | Jadwal Saya: apa yang boleh dilihat pegawai | `DESIGN` | `resolved` — `HRD-DEC-209` (rentang pada `HRD-ASM-80` `draft`) |
| `HRD-Q-212` | Master hari libur: pemilik dan dampaknya ke roster serta kehadiran | `DESIGN` | `resolved` — `HRD-DEC-210` |
| `HRD-Q-213` | Kedudukan 12 menu Notion terhadap menu SDM yang sudah ada | `DESIGN` | `resolved` — `HRD-DEC-214` |
| `HRD-Q-214` | Pegawai terjadwal yang sama sekali tidak scan, termasuk saat data mesin belum masuk: tampil sebagai apa sebelum tutup periode? (turunan `HRD-DEC-197`) | `DESIGN` | `resolved` — `HRD-DEC-207` |
| `HRD-Q-215` | Penugasan Tambahan (M09, FR-09.04): pegawai ditugaskan sementara ke unit lain — siapa menugaskan dan siapa menjadwalkannya di unit tujuan | `DESIGN` | `resolved` — `HRD-DEC-213` (pemberitahuan unit asal pada `HRD-ASM-82` `draft`) |
| `HRD-Q-216` | Aturan Presensi (M02, FR-02.06): jendela scan yang diterima dan perlakuan scan di luar jendela | `DESIGN` | `resolved` — `HRD-DEC-211` |
| `HRD-Q-217` | Perangkat absen (M06, FR-06.03): siapa mendaftarkan mesin dan perlakuan scan dari mesin yang tidak terdaftar | `DESIGN` | `resolved` — `HRD-DEC-212` (pratinjau tutup pada `HRD-ASM-81` `draft`) |

### 52.5 Keputusan pass ini

#### `HRD-DEC-194` — Roster tetap terbit langsung oleh Kepala Unit; status `InReview` pada PRD tidak dipakai

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-198`, pertentangan `HRD-CF-01` |
| Hubungan | **Menegaskan ulang** `HRD-DEC-098` tanpa perubahan. Tidak ada keputusan yang digantikan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Tetap langsung terbit" |
| Evidence | `HRD-DEC-098`, `HRD-DEC-027`; `BE@a437ae42` `RosterPeriodController.cs:161` (`POST /{id}/publish`) |

**Isi keputusan:**

1. Kepala Unit bergiliran menerbitkan roster unitnya sendiri. Tidak ada langkah persetujuan
   sebelum terbit.
2. Frasa "pejabat berwenang" pada PRD FR-03.04 dibaca sebagai **Kepala Unit pemilik roster**.
3. Status `InReview` pada PRD bagian 7 **tidak dipakai** untuk periode roster. Urutan status
   tetap `Draft` → `Published` → `Closed`.
4. Pemeriksaan ulang saat **Terbitkan** tetap wajib: blokir `B1`–`B7` menolak terbit, dan
   peringatan `W1`–`W7` wajib diberi alasan (`HRD-DEC-099`, `HRD-DEC-100`).
5. Kepala Bidang tetap diberi tahu saat roster terbit dan dapat melihat roster beserta
   peringatan dan alasannya, tanpa bisa mengubah.

**Contoh.** Sari menyelesaikan roster ICU Februari 2027 pada 25 Januari, menekan **Periksa**,
memberi alasan untuk satu peringatan `W1`, lalu menekan **Terbitkan**. Roster langsung berstatus
`Published` dan perawat ICU dapat melihatnya. Pak Dodi, Kepala Bidang Keperawatan, menerima
pemberitahuan dan dapat membuka roster itu, tetapi permintaan ubah darinya ditolak (kode 403).

**Uji keputusan:** (a) tidak ada endpoint maupun tombol "Ajukan persetujuan roster"; (b) roster
yang lolos pemeriksaan langsung `Published` tanpa menunggu pihak lain; (c) Kepala Bidang yang
mencoba mengubah roster ditolak dengan kode 403.

#### `HRD-DEC-195` — Perubahan sesudah terbit oleh Kepala Unit tetap langsung berlaku; setiap perubahan wajib masuk Riwayat Revisi tanpa menaikkan versi roster

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-199`, pertentangan `HRD-CF-02` |
| Hubungan | **Menegaskan ulang** `HRD-DEC-101` dan **menambah** kewajiban Riwayat Revisi (PRD FR-04.05). Tidak ada keputusan yang digantikan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Langsung berlaku + riwayat" |
| Evidence | `HRD-DEC-101`, `HRD-DEC-102`; `BE@a437ae42` `ShiftReplacementController.cs` (`POST /{id}/replace`, `POST /{id}/retroactive-correct`) |

**Isi keputusan:**

1. Ganti Petugas, tambah shift, dan hapus shift oleh Kepala Unit pada roster `Published`
   **langsung berlaku**, dengan alasan wajib dan pemeriksaan keamanan yang sama seperti saat
   terbit (`HRD-DEC-099` butir 6).
2. Status roster tetap `Published`, dan **nomor versi roster tidak naik** karena perubahan
   harian ini.
3. Setiap perubahan **wajib** tercatat sebagai satu baris Riwayat Revisi per shift yang memuat:
   tanggal dan shift, petugas sebelum, petugas sesudah (atau jam sebelum/sesudah), alasan,
   pelaku, dan waktu perubahan. Riwayat hanya bisa ditambah, tidak bisa diubah atau dihapus.
4. Tukar shift dan ubah jadwal yang **diajukan pegawai sendiri** tetap melewati alur persetujuan
   yang sudah ada. Keputusan ini tidak mengubahnya.
5. Menu PRD "Riwayat Revisi" (FR-04.05) menampilkan riwayat butir 3. Menu "Realisasi Jadwal"
   (FR-04.04) menampilkan rencana awal saat terbit dibanding kondisi akhir sesudah perubahan.

**Contoh.** Roster ICU Februari 2027 terbit 25 Januari. Pada 14 Februari pukul 19.00 Budi
menelepon sakit. Sari mencatat Tono sebagai pengganti Shift Malam 21.00–07.00 dengan alasan
`Sakit Mendadak`. Tono langsung tercatat bertugas dan absennya dibaca dari jadwal baru. Riwayat
Revisi menampilkan satu baris: "14 Feb 2027, Malam: Budi → Tono, alasan Sakit Mendadak, oleh Sari,
14 Feb 2027 19.04". Roster tetap `Published` dengan nomor versi yang sama.

**Uji keputusan:** (a) Ganti Petugas tidak menunggu persetujuan siapa pun; (b) nomor versi
roster sama sebelum dan sesudah Ganti Petugas; (c) Riwayat Revisi memuat petugas lama, petugas
baru, alasan, pelaku, dan waktu; (d) baris riwayat tidak dapat diubah atau dihapus lewat API.

**Bahan audit `/qv-trace`:** apakah `TrxShiftAssignment.OriginalEmployeeId` dan
`TrxShiftReplacement` sudah menyimpan seluruh isi butir 3, atau perlu tambahan.

#### `HRD-DEC-196` — Toleransi terlambat tetap satu angka untuk seluruh rumah sakit

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-200`, pertentangan `HRD-CF-03` |
| Hubungan | **Menegaskan ulang** `HRD-DEC-105`. PRD FR-02.05 (toleransi per unit, shift, atau kelompok) **tidak diambil** |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Tetap satu angka RS" |
| Evidence | `HRD-DEC-105`; `BE@a437ae42` `HrdAttendanceSetting.cs:23` (`GracePeriodMinutes`), `AttendanceSettingController.cs` |

**Isi keputusan:**

1. Rumah sakit memakai **satu** toleransi terlambat untuk semua pegawai, disimpan pada setelan
   kehadiran (`GracePeriodMinutes`). Angkanya ditetapkan HRD; nilai saat keputusan ini adalah
   10 menit (`HRD-DEC-105`).
2. Submenu PRD "Toleransi Keterlambatan" menunjuk ke layar setelan kehadiran yang sama, bukan
   ke master kebijakan baru.
3. Model `MstGracePeriodPolicy` yang ada tanpa controller (`HRD-TF-059`) **tidak diaktifkan**
   untuk keperluan ini. Model itu tidak dihapus, sehingga keputusan dapat ditinjau ulang kelak.
4. Perubahan angka toleransi berlaku ke depan dan tercatat siapa yang mengubah dan kapan.
   Rekap harian yang sudah diproses tidak dihitung ulang kecuali HRD memproses ulang periode yang
   masih terbuka.

**Contoh.** Toleransi 10 menit. Shift Pagi IGD mulai 07.00. Rina scan masuk 07.09, tercatat tepat
waktu. Andi di bagian keuangan, jadwal 08.00, scan 08.12, tercatat terlambat 12 menit. Tidak ada
unit yang mendapat angka berbeda.

**Uji keputusan:** (a) hanya ada satu nilai toleransi aktif; (b) scan 07.09 untuk shift 07.00
tidak terlambat, scan 07.11 terlambat 11 menit; (c) tidak ada endpoint maupun layar toleransi per
unit atau per shift.

#### `HRD-DEC-197` — Absen tidak lengkap tampil "Belum Lengkap" selama periode terbuka, dan baru menjadi `Absent` saat HRD menutup periode

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-201`, pertentangan `HRD-CF-04` |
| Hubungan | **Memperjelas** `HRD-DEC-106` tanpa menggantikannya: konversi otomatis tetap terjadi saat tutup periode; yang ditambahkan adalah tampilan sebelum tutup dan daftar pratinjau |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Tunggu dulu, jadi Absent saat tutup" |
| Evidence | `HRD-DEC-106`, `HRD-DEC-108`; `BE@a437ae42` `HrdAttendanceSetting.cs:38` (`AutoConvertIncompleteToAbsent`), `AttendancePeriodController.cs:125` (`GET /{id}/close-preview`) |

**Isi keputusan:**

1. Selama periode kehadiran masih terbuka, hari dengan absen tidak lengkap (hanya scan masuk
   atau hanya scan pulang) **tidak** ditampilkan sebagai Alpa/`Absent`. Statusnya tampil
   **"Belum Lengkap"** di dashboard, rekap harian, dan laporan.
2. Pegawai masih dapat mengajukan koreksi selama periode terbuka, mengikuti batas koreksi yang
   berlaku.
3. Pratinjau tutup periode wajib menampilkan **daftar hari "Belum Lengkap" yang akan berubah
   menjadi `Absent`**, lengkap dengan nama pegawai, tanggal, dan unit, sebelum HRD menekan
   **Tutup**.
4. Saat HRD menutup periode, hari "Belum Lengkap" yang tersisa **otomatis menjadi `Absent`**
   sesuai `HRD-DEC-106`~~, selama setelan `AutoConvertIncompleteToAbsent` menyala~~ (frasa
   syarat setelan dicabut `HRD-DEC-216`: konversi selalu terjadi).
5. Bila sesudah tutup ternyata ada kekeliruan, jalurnya adalah buka kembali darurat periode
   kehadiran (`HRD-DEC-108`), bukan mengubah data langsung.

**Contoh.** Rina hanya scan masuk pada 10 Februari 2027. Sampai 19 Februari, dashboard dan
rekap menampilkan 10 Februari sebagai "Belum Lengkap". Pada 20 Februari, petugas HRD membuka
pratinjau tutup periode dan melihat "Rina — ICU — 10 Feb 2027 — akan menjadi Absent". Rina tidak
mengajukan koreksi, sehingga saat HRD menekan **Tutup**, 10 Februari menjadi `Absent`.

**Uji keputusan:** (a) sebelum tutup periode, hari dengan satu scan tidak dihitung Alpa pada
dashboard maupun laporan; (b) pratinjau tutup memuat setiap hari "Belum Lengkap"; (c) sesudah
tutup, hari itu berstatus `Absent`; (d) koreksi yang disetujui sebelum tutup mencegah konversi.

**Masih terbuka (`HRD-Q-214`):** perlakuan pegawai terjadwal yang **sama sekali tidak scan**,
termasuk saat data mesin absen belum masuk. Dibahas bersama Dashboard (`HRD-Q-210`).

**Bahan audit `/qv-trace`:** label status harian apa yang sekarang dihasilkan pemrosesan untuk
satu scan dan nol scan sebelum tutup periode, dan apakah `close-preview` sudah memuat daftar
butir 3.

#### `HRD-DEC-198` — Setiap pemanggilan siaga dicatat sebagai catatan panggilan terpisah; status penugasan siaga tidak berubah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-202`, pertentangan `HRD-CF-05` |
| Hubungan | **Menjaga** `HRD-DEC-103` butir `LAB_CONTRACT_STATUS_ALIGNMENT` dan kontrak `INT-HR-39` dengan modul Laboratorium. **Menambah** catatan panggilan untuk PRD FR-05.04 |
| Owner | Pengguna (`HRD-DEC-015`); pengguna juga pemilik modul Laboratorium |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Catatan panggilan terpisah" |
| Evidence | `HRD-DEC-103`, `INT-HR-39`, `INT-HR-40`; `BE@a437ae42` `TrxOnCallAssignment.cs:39-48`, `OnCallAssignmentController.cs:120` (`POST /{id}/call-in`) |

**Isi keputusan:**

1. Status penugasan siaga (`TrxOnCallAssignment.AssignmentStatus`) **tidak berubah** karena
   pemanggilan. Penugasan yang sedang berjalan tetap `Active`, sehingga Laboratorium tetap
   membaca petugas siaga dengan benar.
2. Setiap pemanggilan dicatat sebagai **satu catatan panggilan tersendiri** yang terhubung ke
   penugasan siaga. Satu penugasan dapat memiliki lebih dari satu panggilan dalam satu malam.
3. Catatan panggilan memiliki status: `Dikirim`, `Diterima`, `Ditolak`, `Kedaluwarsa`, dan
   `Selesai`, masing-masing dengan jam kejadiannya.
4. Setiap catatan menyimpan: siapa yang memanggil, unit pemanggil, alasan panggilan, jam
   panggil, jam dijawab, jam tiba, dan menit respons.
5. "Dipanggil" tidak otomatis berarti hadir atau berhak lembur (PRD BR-14). Kehadiran tetap
   dibaca dari presensi, dan kompensasi tetap mengikuti serah terima `INT-HR-40`.

**Tabel perubahan status catatan panggilan:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Panggil | `Dikirim` | Petugas unit pemanggil | Penugasan siaga sedang `Active` |
| `Dikirim` | Jawab bersedia | `Diterima` | ~~Petugas siaga yang dipanggil~~ Petugas unit pemanggil, mencatat jawaban telepon (diubah `HRD-DEC-204`) | Belum lewat batas jawab |
| `Dikirim` | Jawab tidak bisa | `Ditolak` | ~~Petugas siaga yang dipanggil~~ Petugas unit pemanggil, mencatat jawaban telepon (diubah `HRD-DEC-204`) | Alasan wajib |
| `Dikirim` | Batas jawab lewat | `Kedaluwarsa` | Sistem | Ditetapkan pada `HRD-Q-208` |
| `Diterima` | Catat tiba / tangani selesai | `Selesai` | Petugas unit pemanggil | Jam tiba diisi |

**Contoh.** dr. Andi siaga bedah malam 14 Februari 2027 (penugasan `Active`). Pukul 02.10 IGD
memanggil dengan alasan "apendisitis perforasi" — catatan panggilan `Dikirim`. Pukul 02.14
dr. Andi menjawab bersedia — `Diterima`. Pukul 02.35 IGD mencatat dr. Andi tiba — `Selesai`,
menit respons 25. Sepanjang kejadian, penugasan siaga dr. Andi tetap `Active`. Pukul 04.40 IGD
memanggil lagi untuk pasien lain; itu catatan panggilan kedua pada penugasan yang sama.

**Uji keputusan:** (a) status penugasan siaga sama sebelum dan sesudah panggilan; (b) satu
penugasan dapat memiliki dua catatan panggilan; (c) penolakan tanpa alasan ditolak; (d) kontrak
`INT-HR-39` tidak berubah.

**Asumsi terkait — `HRD-ASM-75` (`draft`, perlu dipastikan saat desain):** ruas ringkasan yang
sudah ada pada penugasan (`IsCalledIn`, `ResponseMinutes`, `IsSlaMet`) tetap diisi dari catatan
panggilan yang `Diterima` pertama, supaya serah terima `INT-HR-40` dan layar yang sudah ada tetap
bekerja. Bila salah, serah terima kompensasi siaga dan layar riwayat panggilan perlu diubah.

**Diteruskan ke `HRD-Q-208`:** siapa yang menjawab panggilan dan lewat kanal apa, berapa batas
jawab sebelum `Kedaluwarsa`, dan apa yang terjadi sesudah `Ditolak` atau `Kedaluwarsa`.

#### `HRD-DEC-199` — Roster `Closed` tetap terkunci mutlak; "buka kembali" pada PRD hanya berlaku untuk periode kehadiran

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-203`, pertentangan `HRD-CF-06` |
| Hubungan | **Menegaskan ulang** `HRD-DEC-102` (roster) dan `HRD-DEC-108` (kehadiran). PRD FR-11.04 dan BR-16 dibaca sebagai aturan untuk **periode kehadiran** |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Roster tetap terkunci" |
| Evidence | `HRD-DEC-102`, `HRD-DEC-108`; `BE@a437ae42` `RosterPeriodController.cs:176` (`POST /{id}/close`), `AttendancePeriodController.cs:162` (`POST /{id}/reopen`) |

**Isi keputusan:**

1. Periode roster yang `Closed` tidak dapat dibuka kembali oleh siapa pun. Tidak ada endpoint
   maupun tombol "buka kembali roster".
2. Kekeliruan kehadiran yang ditemukan sesudah tutup diselesaikan lewat **buka kembali darurat
   periode kehadiran** oleh HR Manager (`HRD-DEC-108`).
3. Selisih uang yang timbul (tunjangan shift, lembur) diselesaikan lewat **penyesuaian payroll
   bulan berikutnya** (`HRD-DEC-102` butir `FINANCIAL_ADJUSTMENT_POST_CLOSE`).
4. Menu PRD "Penguncian Periode" (M11) menampilkan penutupan dan buka kembali **periode
   kehadiran**, serta status tutup roster yang hanya bisa dibaca.

**Contoh.** Roster ICU Februari 2027 ditutup HRD Payroll pada 20 Februari. Pada 5 Maret diketahui
Tono sebenarnya dinas malam 28 Februari menggantikan Budi, tetapi Ganti Petugas lupa dicatat.
Roster Februari tidak dibuka. HR Manager membuka kembali periode kehadiran Februari dengan alasan,
koreksi kehadiran Tono dan Budi diproses, lalu selisih tunjangan malam Tono dibayarkan pada
payroll Maret.

**Uji keputusan:** (a) permintaan ubah atau buka kembali pada roster `Closed` ditolak (kode 409
atau 403); (b) periode kehadiran yang sama tetap dapat dibuka kembali oleh HR Manager dengan
alasan; (c) menu "Penguncian Periode" tidak menyediakan aksi buka kembali roster.

#### `HRD-DEC-200` — Dispensasi adalah pembebasan terlambat atau pulang cepat untuk satu pegawai pada tanggal dan jam tertentu, disetujui Kepala Unit

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-204` |
| Hubungan | Konsep baru untuk PRD FR-08.04. Berbeda dari izin pulang cepat (`HRD-DEC-107`) dan dari cuti khusus (`S-B2`) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Pembebasan per orang" |
| Evidence | `HRD-TF-065` (konsep belum ada di kode); PRD FR-08.04 |

**Isi keputusan:**

1. Dispensasi berlaku untuk **satu pegawai** pada **satu tanggal dan rentang jam tertentu**.
2. Dispensasi membebaskan **keterlambatan** atau **pulang lebih awal** pada rentang itu: menitnya
   tidak dihitung pelanggaran dan tidak menimbulkan potongan.
3. Dispensasi **wajib** beralasan dan **disetujui Kepala Unit** pegawai tersebut.
4. Dispensasi **tidak** mengubah log mesin absen. Yang berubah hanya hasil perhitungan harian.
5. Dispensasi **tidak** dipakai untuk tidak masuk sehari penuh. Itu jalur cuti atau izin
   (`S-B2`).
6. Kejadian massal (misalnya banjir yang membuat banyak pegawai terlambat) **tidak** dicakup
   keputusan ini. Bila dibutuhkan kelak, diputuskan terpisah.

**Contoh.** Sari mengantar pasien rujukan ke RS lain sampai pukul 05.30, lalu masuk Shift Pagi
3 Februari 2027 pukul 07.40, terlambat 40 menit. Sari mengajukan dispensasi 07.00–07.40 dengan
alasan "mengantar rujukan pasien". Kepala Unit menyetujui. Rekap harian Sari 3 Februari
berubah dari "terlambat 40 menit" menjadi "tepat waktu — dispensasi". Log mesin tetap mencatat
07.40.

**Uji keputusan:** (a) dispensasi yang disetujui menghapus status terlambat untuk rentang jam
itu saja; (b) keterlambatan di luar rentang tetap dihitung; (c) log mesin absen tidak berubah;
(d) dispensasi tanpa alasan ditolak.

**Asumsi terkait — `HRD-ASM-76` (`draft`, perlu dikonfirmasi pengguna):**

- Dispensasi dapat diajukan pegawai lewat layanan mandiri atau dicatat Kepala Unit atas nama
  pegawai.
- Batas pengajuan mundur sama dengan batas koreksi presensi (`MaxBackdatedCorrectionDays`) dan
  tidak bisa diajukan untuk periode kehadiran yang sudah ditutup.
- Kepala Unit tidak boleh menyetujui dispensasinya sendiri. Dispensasi untuk Kepala Unit
  disetujui atasannya (PRD BR-11).

#### `HRD-DEC-201` — Tugas belajar penuh waktu dicatat Admin HRD dari SK dan memblokir penjadwalan selama masanya

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-205` |
| Hubungan | Konsep baru untuk PRD FR-08.06. **Menambah** satu pemeriksaan blokir pada roster di samping `B1`–`B7` (`HRD-DEC-099`, `HRD-DEC-100`). Urusan diklat dan ikatan dinas tetap milik `S-C2` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Penuh: diblokir dari roster" |
| Evidence | `HRD-TF-065` (konsep belum ada di kode); PRD FR-08.06 |

**Isi keputusan:**

1. Tugas belajar yang dicakup hanya **penuh waktu**: pegawai dibebaskan dari pekerjaan selama
   masa studi berdasarkan Surat Keputusan (SK).
2. **Admin HRD** mencatat nomor SK, lembaga pendidikan, tanggal mulai, dan tanggal selesai.
3. Selama masa tugas belajar, pegawai **tidak dapat dijadwalkan** pada roster. Pemeriksaan ini
   bersifat blokir (usulan kode `B8`), dan seperti `B1`–`B7` **tidak boleh** diturunkan
   menjadi peringatan.
4. Hari kerja selama masa itu tampil **"Tugas Belajar"** pada rekap dan laporan, bukan Alpa,
   dan tidak memotong saldo cuti.
5. Bila pegawai kembali lebih cepat atau masa studi diperpanjang, Admin HRD mengubah tanggal
   selesai dengan alasan. Perubahan tercatat siapa dan kapan.
6. Izin belajar paruh waktu (pegawai tetap bekerja dan kuliah di luar jam kerja) **tidak**
   dicakup keputusan ini.

**Contoh.** Dewi, perawat ICU, mendapat SK tugas belajar S1 Keperawatan 1 Agustus 2027 –
31 Juli 2029. Admin HRD mencatatnya pada 20 Juli 2027. Saat Sari menyusun roster Agustus 2027,
Dewi tidak termasuk daftar yang bisa dijadwalkan. Bila Sari tetap memasukkan Dewi, **Periksa**
dan **Terbitkan** menolak dengan pesan "Dewi sedang tugas belajar 1 Agustus 2027 – 31 Juli 2029".
Rekap Agustus menampilkan Dewi "Tugas Belajar" setiap hari kerja.

**Uji keputusan:** (a) roster yang memuat pegawai tugas belajar pada tanggal studinya ditolak
saat terbit; (b) hari kerja selama masa itu tidak dihitung Alpa; (c) saldo cuti tidak berkurang;
(d) mengubah tanggal selesai tanpa alasan ditolak.

**Titik sentuh `S-C2`:** bila kelak pengajuan diklat atau ikatan dinas di `S-C2` menghasilkan SK
tugas belajar, pencatatan butir 2 dapat diisi dari sana. Aturan internal `S-C2` tidak diubah.

#### `HRD-DEC-202` — Gangguan mesin absen dicatat sekali sebagai kejadian; pegawai terdampak tetap mengajukan koreksi per orang dengan merujuk kejadian itu

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-206` |
| Hubungan | Konsep baru untuk PRD FR-07.02. Memakai alur koreksi presensi yang sudah ada (`AttendanceCorrection`) sebagai jalur keputusan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Catat gangguan + koreksi per orang" |
| Evidence | `HRD-TF-065`; PRD FR-07.02, BR-07; `BE@a437ae42` `AttendanceCorrectionController.cs`, `HrdAttendanceSetting.cs:33` (`RequireAttachmentForCorrection`) |

**Isi keputusan:**

1. **Petugas IT atau Admin HRD** mencatat satu **kejadian gangguan perangkat**: mesin absen yang
   terganggu, jam mulai, jam selesai, dan uraian singkat.
2. Sistem **tidak pernah** membuat scan buatan dari kejadian gangguan. Log mesin tetap apa adanya.
3. Pegawai terdampak mengajukan **koreksi presensi biasa** dan memilih kejadian gangguan sebagai
   alasannya. Satu kejadian dapat menjadi rujukan banyak koreksi.
4. Koreksi yang merujuk kejadian gangguan **tidak wajib melampirkan bukti**, karena kejadian itu
   sendiri sudah menjadi bukti bersama. Koreksi tanpa rujukan kejadian tetap mengikuti setelan
   lampiran yang berlaku.
5. Koreksi tetap **disetujui atasan** seperti koreksi lain. Kejadian gangguan tidak membebaskan
   siapa pun secara otomatis.
6. HRD dapat melihat riwayat gangguan per mesin.

**Contoh.** Mesin absen pintu IGD mati 3 Februari 2027 pukul 06.30–09.00. Petugas IT mencatat
kejadian "Mesin IGD-01 mati listrik, 06.30–09.00". Empat belas pegawai Shift Pagi IGD masing-
masing mengajukan koreksi jam masuk dan memilih kejadian itu. Kepala Unit IGD menyetujui 13
koreksi. Satu koreksi ditolak karena kamera CCTV menunjukkan pegawai tersebut baru datang 10.15.

**Uji keputusan:** (a) mencatat kejadian gangguan tidak menambah satu pun baris log mesin;
(b) koreksi yang merujuk kejadian dapat diajukan tanpa lampiran; (c) koreksi tetap berstatus
menunggu sampai atasan memutuskan; (d) satu kejadian dapat dirujuk lebih dari satu koreksi.

**Asumsi terkait — `HRD-ASM-77` (`draft`, perlu dikonfirmasi pengguna):** jam yang diajukan dalam
koreksi yang merujuk kejadian gangguan harus berada di dalam rentang kejadian itu. Bila di luar
rentang, koreksi diperlakukan sebagai koreksi biasa dan mengikuti setelan lampiran.

#### `HRD-DEC-203` — "Realisasi Jenis Tambahan" berarti realisasi jam lembur dan menunjuk ke layar realisasi lembur yang sudah ada

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-207`; menjawab PRD DEC-01 |
| Hubungan | Tidak menambah konsep baru. Aturan realisasi dan verifikasi lembur tetap milik `S-B3` (`HRD-DEC-116` s.d. `121`) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Realisasi jam lembur" |
| Evidence | PRD M09 dan FR-09.03; `BE@a437ae42` `OvertimeRealizationController.cs` (`api/v1/corporate/human-resource/overtime-management/realizations`), `OvertimeVerificationController.cs` |

**Isi keputusan:**

1. Nama submenu pada Notion dibaca sebagai **"Realisasi Jam Tambahan"**: jam lembur yang benar-
   benar dikerjakan sesudah perintah lembur disetujui.
2. Submenu ini menunjuk ke layar realisasi dan verifikasi lembur `S-B3`. Tidak ada entitas
   "kegiatan tambahan" baru.
3. Label menu pada aplikasi memakai nama yang dipilih pada keputusan susunan menu
   (`HRD-Q-213`). Keputusan ini hanya menetapkan artinya.

**Contoh.** Kepala Unit ICU memerintahkan lembur Tono 14 Februari 2027 pukul 07.00–10.00 dan
disetujui. Tono pulang pukul 09.40. Pada submenu ini tercatat jam lembur realisasi 2 jam 40
menit, terpisah dari 3 jam yang diperintahkan, dan mengikuti aturan verifikasi `S-B3`.

**Uji keputusan:** (a) submenu membuka daftar realisasi lembur yang sudah ada; (b) jam
diperintahkan dan jam realisasi tampil terpisah (PRD BR-15).

#### `HRD-DEC-204` — Jawaban panggilan siaga dicatat oleh petugas unit pemanggil berdasarkan telepon

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Sebagian `HRD-Q-208` (siapa yang mencatat jawaban) |
| Hubungan | **Mengubah** kolom "Siapa yang boleh" pada tabel status `HRD-DEC-198` untuk tindakan "Jawab bersedia" dan "Jawab tidak bisa". Isi lama dicoret, tidak dihapus. Butir lain `HRD-DEC-198` tetap berlaku |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Petugas pemanggil mencatat" |
| Evidence | `HRD-TF-063` (pemberitahuan baru berupa lonceng dalam aplikasi, `BE-HRD-314` 🟡) |

**Isi keputusan:**

1. Panggilan siaga dilakukan lewat telepon di luar sistem. Sistem tidak dianggap sebagai kanal
   panggilan.
2. **Petugas unit pemanggil** mencatat panggilan dan jawabannya: `Diterima` atau `Ditolak`
   beserta jam jawab. Penolakan wajib diberi alasan yang disampaikan petugas siaga.
3. Petugas siaga **tidak wajib** membuka aplikasi untuk menjawab.
4. Setiap pencatatan menyimpan nama petugas yang mencatat dan waktunya, sehingga dapat ditelusuri
   siapa yang menyatakan jawaban itu.

**Contoh.** Perawat IGD Lina menelepon dr. Andi pukul 02.10. dr. Andi menjawab "menuju RS". Lina
mencatat panggilan pukul 02.10 dan jawaban `Diterima` pukul 02.11. Riwayat menampilkan "dicatat
oleh Lina (IGD)". dr. Andi tidak menyentuh aplikasi.

**Uji keputusan:** (a) petugas unit pemanggil dapat mencatat `Diterima` atau `Ditolak`;
(b) pencatatan `Ditolak` tanpa alasan ditolak; (c) setiap jawaban menyimpan nama pencatat dan
waktu.

**Bila kelak kanal pemberitahuan ke HP tersedia** (`BE-HRD-314` lanjutan), jawaban langsung dari
petugas siaga dapat dibahas sebagai keputusan baru.

#### `HRD-DEC-205` — Jadwal siaga memuat daftar cadangan berurutan; panggilan yang tidak dijawab dalam batas menit jenis siaga dapat ditandai `Kedaluwarsa`

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Sisa `HRD-Q-208` (cadangan dan kedaluwarsa) |
| Hubungan | Melengkapi `HRD-DEC-198` dan `HRD-DEC-204`. Penyusun jadwal siaga tetap mengikuti `HRD-DEC-103` butir `SPLIT_ONCALL_AUTHORITY` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Daftar cadangan berurutan" |
| Evidence | `HRD-TF-064`; `BE@a437ae42` `TrxOnCallAssignment.cs:42` (`ExpectedResponseMinutes`), `MstOnCallType` |

**Isi keputusan:**

1. Saat menyusun jadwal siaga, penyusun menetapkan **siaga utama** dan **cadangan berurutan**
   (cadangan 1, cadangan 2, dan seterusnya) untuk setiap slot siaga.
2. **Batas jawab** ditetapkan per **jenis siaga** pada master jenis siaga, dalam menit, oleh
   Admin HRD.
3. Petugas unit pemanggil hanya dapat menandai panggilan `Kedaluwarsa` **sesudah** batas jawab
   lewat sejak jam panggil. Sebelum batas lewat, tombol itu ditolak.
4. Sesudah panggilan `Ditolak` atau `Kedaluwarsa`, sistem menampilkan **cadangan berikutnya**
   beserta nomor kontak dinasnya. Petugas pemanggil menelepon cadangan itu dan mencatatnya
   sebagai catatan panggilan baru.
5. Bila seluruh cadangan habis, sistem menampilkan pesan agar petugas menghubungi Kepala Unit
   pemilik jadwal siaga. Penanganan selanjutnya di luar sistem dan dicatat sebagai catatan bebas.
6. Nomor kontak dinas petugas siaga hanya terlihat oleh petugas unit pemanggil dan penyusun
   jadwal siaga (PRD FR-05.03).

**Contoh.** Jenis siaga "Siaga Dokter Bedah" punya batas jawab 10 menit. Malam 14 Februari 2027
siaga utama dr. Andi, cadangan 1 dr. Budi, cadangan 2 dr. Citra. IGD menelepon dr. Andi pukul
02.10, tidak diangkat. Pukul 02.20 perawat Lina menandai `Kedaluwarsa`. Sistem menampilkan
"Cadangan berikutnya: dr. Budi". Lina menelepon dr. Budi pukul 02.21, dr. Budi menjawab bersedia,
dan tercatat `Diterima`.

**Uji keputusan:** (a) menandai `Kedaluwarsa` sebelum batas jawab lewat ditolak; (b) sesudah
`Ditolak` atau `Kedaluwarsa`, cadangan berikutnya sesuai urutan ditampilkan; (c) bila cadangan
habis, muncul pesan menghubungi Kepala Unit; (d) pengguna di luar unit pemanggil dan penyusun
tidak dapat melihat nomor kontak dinas.

**Asumsi terkait — `HRD-ASM-78` (`draft`, perlu dikonfirmasi pengguna sebagai pemilik modul
Laboratorium):** petugas cadangan **tidak** dikirim ke Laboratorium sebagai petugas siaga aktif
melalui `INT-HR-39`. Hanya siaga utama yang terbaca aktif, sehingga kontrak Lab tidak berubah.
Bila salah, kontrak `INT-HR-39` perlu revisi bersama modul Laboratorium.

#### `HRD-DEC-206` — Laporan kehadiran dapat diekspor ke Excel sesuai cakupan unit pengguna, dan setiap ekspor dicatat

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-209` |
| Hubungan | Konsep baru untuk PRD M12 (FR-12.01 s.d. FR-12.07), BR-19, NFR-02, NFR-10. Tampilan status mengikuti `HRD-DEC-197` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Excel + cakupan unit + log" |
| Evidence | `HRD-TF-061` (belum ada endpoint laporan/ekspor); `HRD-DEC-112` (privasi surat dokter); `HRD-DEC-098` butir 6 (Kepala Bidang membaca unit di bawahnya) |

**Isi keputusan:**

1. Tujuh laporan M12 dapat ditampilkan di layar dan **diekspor ke Excel (`.xlsx`)**. Format
   lain (PDF, CSV) tidak disediakan pada keputusan ini.
2. **Cakupan data mengikuti pengguna**, sama untuk tampilan layar dan ekspor:

   | Peran | Data yang boleh dilihat dan diekspor |
   | --- | --- |
   | Kepala Unit | Unitnya sendiri |
   | Kepala Bidang / Manajer Pelayanan | Unit-unit di bawahnya |
   | Admin HRD | Semua unit |
   | Pegawai biasa | Tidak dapat membuka laporan M12 maupun mengekspor |

3. Hasil ekspor **sama persis** dengan filter yang sedang dipakai di layar (unit, periode,
   status). Ekspor tidak boleh menembus cakupan unit.
4. **Setiap ekspor dicatat**: siapa, kapan, laporan apa, dan filter yang dipakai.
5. Lampiran, surat dokter, diagnosis, dan alasan sakit **tidak pernah** ikut dalam ekspor
   maupun tampilan laporan. Untuk cuti sakit, laporan hanya menulis kategori "Sakit".
6. Laporan menandai apakah datanya dari **periode yang sudah ditutup** (final) atau **masih
   terbuka** (dapat berubah, termasuk status "Belum Lengkap" dari `HRD-DEC-197`).

**Contoh.** Sari, Kepala Unit ICU, membuka Laporan Keterlambatan Februari 2027, memfilter "ICU",
lalu menekan **Ekspor**. Berkas `.xlsx` berisi 18 perawat ICU saja, dengan tanda "periode masih
terbuka". Log mencatat "Sari, 21 Feb 2027 10.15, Laporan Keterlambatan, ICU, Feb 2027". Bila Sari
mengganti filter menjadi "IGD", sistem menolak (kode 403). Laporan Ketidakhadiran menampilkan
"Rina — 5 Feb — Sakit" tanpa isi surat dokter.

**Uji keputusan:** (a) ekspor Kepala Unit hanya memuat unitnya; (b) permintaan ekspor unit lain
ditolak dengan kode 403, termasuk bila dikirim langsung ke API; (c) setiap ekspor menghasilkan
satu baris log; (d) berkas ekspor tidak memuat kolom lampiran atau diagnosis; (e) jumlah baris
ekspor sama dengan jumlah baris tabel di layar untuk filter yang sama.

**Asumsi terkait — `HRD-ASM-79` (`draft`, perlu dikonfirmasi pengguna):** peran lain yang
disebut PRD (auditor, petugas payroll, direksi) dapat diberi hak membuka dan mengekspor laporan
lewat pengaturan hak akses per departemen dan jabatan, tetap dengan aturan butir 3–6.

#### `HRD-DEC-207` — Pegawai terjadwal tanpa scan sama sekali tampil "Belum Hadir" lalu "Tidak Ada Scan", bukan Alpa, sampai periode ditutup

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-214` |
| Hubungan | Turunan `HRD-DEC-197`; perlakuan saat tutup periode sama dengan `HRD-DEC-106` dan `HRD-DEC-197` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "'Tidak Ada Scan' sampai tutup" |
| Evidence | PRD FR-01.02, FR-01.04, BR-09; `HRD-DEC-104` (shift malam dikunci pada tanggal masuk) |

**Isi keputusan:**

1. Pegawai yang punya jadwal pada suatu tanggal, tanpa scan, dan tanpa cuti, izin, dinas luar,
   tugas belajar, atau dispensasi yang menutup hari itu, ditampilkan:
   - **"Belum Hadir"** selama shift masih berjalan;
   - **"Tidak Ada Scan"** sesudah jam selesai shift lewat.
2. Shift lintas tengah malam dianggap masih berjalan sampai jam selesai sebenarnya pada hari
   berikutnya (`HRD-DEC-104`).
3. Selama periode terbuka, "Tidak Ada Scan" **tidak** dihitung Alpa di dashboard maupun laporan.
4. Bila scan dari mesin masuk terlambat atau koreksi disetujui, status dihitung ulang dengan
   sendirinya.
5. Hari "Tidak Ada Scan" ikut muncul pada pratinjau tutup periode (`HRD-DEC-197` butir 3), dan
   saat HRD menutup periode yang tersisa menjadi `Absent`.

**Contoh.** Budi dijadwalkan Shift Pagi 10 Februari 2027, 07.00–14.00. Pukul 09.00 dashboard
menampilkan Budi "Belum Hadir". Pukul 14.05 statusnya "Tidak Ada Scan". Pukul 16.00 data mesin
IGD-01 yang sempat tertunda masuk dan memuat scan Budi 06.55 dan 14.02, sehingga status berubah
menjadi "Hadir". Untuk Andi, shift Malam 10 Februari 21.00–07.00: pukul 02.00 tanggal 11 Andi
masih dihitung shift berjalan, sehingga tampil "Belum Hadir", bukan "Tidak Ada Scan".

**Uji keputusan:** (a) sebelum jam selesai shift, pegawai tanpa scan berstatus "Belum Hadir";
(b) sesudahnya berstatus "Tidak Ada Scan" dan tidak dihitung Alpa; (c) scan yang masuk terlambat
mengubah status tanpa campur tangan petugas; (d) saat tutup periode, sisa "Tidak Ada Scan" menjadi
`Absent`.

#### `HRD-DEC-208` — Dashboard Kehadiran per peran dengan cakupan unit, dihitung saat dibuka, dan setiap angka dapat ditelusuri sampai nama pegawai

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-210` |
| Hubungan | Konsep baru untuk PRD M01 (FR-01.01 s.d. FR-01.05). Cakupan sama dengan `HRD-DEC-206`. Status pegawai mengikuti `HRD-DEC-197` dan `HRD-DEC-207` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Per peran, segar saat dibuka" |
| Evidence | `HRD-TF-058` (ringkasan per modul sudah ada, dashboard gabungan belum); `HRD-DEC-099`, `HRD-DEC-100` (`W6`, `W7`) |

**Isi keputusan:**

1. Dashboard dapat dibuka oleh Kepala Unit (unitnya), Kepala Bidang atau Manajer Pelayanan
   (unit di bawahnya), dan Admin HRD (semua unit). Pegawai biasa tidak dapat membukanya.
2. Angka dihitung **saat halaman dibuka** atau saat tombol **Muat Ulang** ditekan, dengan jam
   hitung ditampilkan. Dashboard tidak memperbarui diri terus-menerus.
3. Setiap angka dapat diklik untuk melihat daftar pegawai di baliknya. Daftar itu tetap mengikuti
   cakupan unit pengguna.
4. Isi lima kartu:

   | Kartu | Isi |
   | --- | --- |
   | Kehadiran Hari Ini | Jumlah terjadwal, Hadir, Terlambat, Belum Hadir, Tidak Ada Scan, serta Cuti/Izin/Dinas Luar/Tugas Belajar pada tanggal yang dipilih |
   | Pegawai Bertugas | Pegawai yang shiftnya sedang berjalan pada jam hitung, termasuk petugas pengganti hasil Ganti Petugas dan siaga utama yang aktif |
   | Keterlambatan | Pegawai terlambat beserta menitnya, sesudah toleransi (`HRD-DEC-196`) dan dispensasi (`HRD-DEC-200`) |
   | Ketidakhadiran | Dipisah per kategori: Tidak Ada Scan, Belum Lengkap, Cuti, Sakit, Izin, Dinas Luar, Tugas Belajar; dan Alpa hanya dari periode yang sudah ditutup |
   | Jadwal Belum Lengkap | Roster periode berjalan atau berikutnya yang belum terbit, serta shift terbit yang membawa peringatan kuota (`W6`) atau kualifikasi (`W7`) |

5. Data sakit hanya tampil sebagai kategori "Sakit", tanpa isi surat dokter (`HRD-DEC-112`).

**Contoh.** Pukul 09.00, 10 Februari 2027, Sari membuka dashboard ICU. Kartu Kehadiran Hari Ini:
terjadwal 6, Hadir 4, Terlambat 1, Belum Hadir 0, Cuti 1. Sari mengklik "Terlambat 1" dan melihat
"Tono — Pagi — 12 menit". Kartu Pegawai Bertugas menampilkan 5 perawat Shift Pagi dan siaga dokter
utama dr. Andi. Pak Dodi, Kepala Bidang, membuka dashboard yang sama dan melihat ICU, HCU, dan
Bangsal Anak. Rina, perawat pelaksana, tidak menemukan menu dashboard.

**Uji keputusan:** (a) angka per kartu sama dengan jumlah baris pada daftar rinciannya; (b)
Kepala Unit tidak dapat memilih unit lain (kode 403); (c) jam hitung tampil di layar; (d) shift
malam yang berjalan pukul 02.00 masuk "Pegawai Bertugas"; (e) pegawai biasa ditolak (kode 403).

#### `HRD-DEC-209` — Jadwal Saya menampilkan jadwal terbit milik pegawai secara rinci dan roster terbit unitnya tanpa alasan ketidakhadiran rekan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-211` |
| Hubungan | Mengisi celah `HRD-TF-062`. Mengikuti `HRD-DEC-097` (unit jam kantor memakai jadwal tetap), `HRD-DEC-195` (tanda perubahan), dan PRD BR-01, FR-09 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Sendiri + roster unitnya" |
| Evidence | `FE@6a5658269` `src/lib/services/hr/employee-self-service.js:88`; `src/app/self-services/human-resource/schedule/page.jsx` |

**Isi keputusan:**

1. Pegawai hanya melihat jadwal yang **sudah terbit**. Roster `Draft` tidak pernah tampil di
   Jadwal Saya.
2. **Jadwal sendiri** tampil rinci: tanggal, shift, jam mulai–selesai, unit, lokasi, jadwal
   siaga miliknya, dan status hari (Cuti, Sakit, Izin, Dinas Luar, Tugas Belajar, Libur).
3. Perubahan sesudah terbit (Ganti Petugas, tukar shift yang disetujui) ditandai **"Berubah"**
   beserta jadwal sebelumnya.
4. **Roster unit sendiri** tampil berisi nama rekan dan kode shift saja. Hari rekan yang cuti,
   sakit, izin, dinas luar, atau tugas belajar tampil **"Libur"** tanpa alasan.
5. Pegawai tidak dapat melihat roster unit lain.
6. Pegawai unit jam kantor melihat jadwal kerja tetapnya (misalnya Senin–Jumat 08.00–16.00).
7. Identitas pegawai diambil dari sesi login. Pegawai tidak dapat meminta jadwal orang lain
   dengan mengganti nomor pegawai pada permintaan ke server.

**Contoh.** Rina, perawat ICU, membuka Jadwal Saya pada 2 Februari 2027. Tab "Jadwal Saya"
menampilkan Pagi 15 Februari 07.00–14.00 dan Malam 18 Februari bertanda "Berubah — sebelumnya
Siang". Tab "Roster ICU" menampilkan Tono "P" pada 15 Februari dan Budi "Libur" pada 15 Februari,
tanpa keterangan bahwa Budi sedang cuti. Rina memilih Tono sebagai rekan tukar shift. Roster ICU
Maret yang masih `Draft` tidak tampil.

**Uji keputusan:** (a) roster `Draft` tidak tampil; (b) hari cuti atau sakit rekan tampil
"Libur" tanpa alasan; (c) permintaan jadwal pegawai lain lewat API ditolak (kode 403); (d)
pegawai unit jam kantor melihat jadwal tetap meski tidak ada roster; (e) perubahan sesudah terbit
bertanda "Berubah".

**Asumsi terkait — `HRD-ASM-80` (`draft`, perlu dikonfirmasi pengguna):** rentang yang dapat
dilihat adalah bulan berjalan, bulan berikutnya bila rosternya sudah terbit, dan 3 bulan ke
belakang.

#### `HRD-DEC-210` — Admin HRD mengelola hari libur rumah sakit; unit jam kantor tidak wajib masuk, unit bergiliran tetap mengikuti roster

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-212` |
| Hubungan | Mengisi celah `HRD-TF-059` (`MstHoliday` tanpa controller). Sejalan dengan `HRD-DEC-097` (roster hanya untuk unit bergiliran) dan PRD BR-05 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "HRD kelola; unit kantor libur" |
| Evidence | `BE@a437ae42` `MasterData/AttendanceAndSchedule/Models/MstHoliday.cs`, `WorkCalendarController.cs:193` |

**Isi keputusan:**

1. **Admin HRD** mengelola daftar hari libur rumah sakit: libur nasional, cuti bersama, dan
   libur internal rumah sakit. Setiap tambah, ubah, atau hapus tercatat siapa dan kapan.
2. Untuk pegawai **unit jam kantor** (jadwal kerja tetap), hari libur berarti **tidak wajib
   masuk**: hari itu tidak menghasilkan status "Belum Hadir" maupun "Tidak Ada Scan".
3. Untuk pegawai **unit bergiliran**, hari libur hanya ditampilkan sebagai tanda pada roster dan
   Jadwal Saya. Jadwal yang sudah disusun **tetap berlaku**, karena layanan berjalan 24 jam.
4. Aturan uang atau tunjangan dinas pada hari libur **bukan** bagian keputusan ini. Aturan itu
   tetap milik lembur (`S-B3`) dan payroll (`S-B5`).
5. Hari libur yang ditambahkan sesudah roster terbit **tidak** mengubah roster yang sudah terbit.

**Contoh.** Admin HRD mencatat "17 Agustus 2027 — Hari Kemerdekaan RI". Andi di bagian keuangan
(jadwal Senin–Jumat) tidak dijadwalkan masuk hari Selasa itu, dan rekapnya tertulis "Libur
Nasional". Sari di ICU tetap dinas Pagi 17 Agustus sesuai roster, dan rosternya menampilkan tanda
"Libur Nasional" pada tanggal itu.

**Uji keputusan:** (a) pegawai jadwal tetap tidak berstatus "Tidak Ada Scan" pada hari libur;
(b) pegawai unit bergiliran yang dijadwalkan pada hari libur tetap diharapkan hadir; (c)
menambah hari libur tidak mengubah roster yang sudah terbit; (d) perubahan daftar hari libur
tercatat pelaku dan waktunya.

#### `HRD-DEC-211` — Satu jendela scan untuk seluruh rumah sakit; scan di luar jendela masuk daftar pengecualian, tidak dibuang dan tidak dipasangkan otomatis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-216` |
| Hubungan | Sejalan dengan `HRD-DEC-196` (satu aturan untuk seluruh rumah sakit). Memenuhi PRD FR-02.06, BR-07, BR-09 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Satu jendela RS + pengecualian" |
| Evidence | `HRD-TF-059` (`MstAttendancePolicy` tanpa controller), `HRD-TF-060` (setelan kehadiran) |

**Isi keputusan:**

1. Rumah sakit memakai **satu jendela scan** yang disimpan pada setelan kehadiran:
   - scan masuk diterima mulai **X jam sebelum** jam mulai shift;
   - scan pulang diterima sampai **Y jam sesudah** jam selesai shift.
   Angka X dan Y ditetapkan HRD lewat setelan, bukan ditulis mati di program.
2. Scan di luar jendela **tidak dibuang** dari log mesin dan **tidak dipasangkan otomatis** ke
   shift terdekat. Scan itu masuk **daftar pengecualian** dan dapat dipakai lewat koreksi
   presensi.
3. Model `MstAttendancePolicy` tidak diaktifkan untuk keperluan ini (sama seperti
   `HRD-DEC-196` butir 3) dan tidak dihapus.
4. Perubahan angka jendela berlaku ke depan dan tercatat siapa yang mengubah dan kapan.

**Contoh.** HRD menetapkan X = 2 jam dan Y = 4 jam. Shift Pagi Tono 07.00–14.00, sehingga scan
masuk diterima mulai 05.00 dan scan pulang sampai 18.00. Tono scan 04.30 dan 20.00. Kedua scan
tetap ada di log mesin, tetapi tidak dipakai untuk shift Pagi. Rekap harian Tono menjadi "Tidak
Ada Scan", dan dua scan itu tampil di daftar pengecualian. Tono mengajukan koreksi dengan alasan
"datang lebih awal untuk serah terima pasien", lalu atasan memutuskan.

**Uji keputusan:** (a) scan di dalam jendela dipasangkan ke shift; (b) scan di luar jendela
tidak dipasangkan dan muncul di daftar pengecualian; (c) jumlah baris log mesin tidak berkurang;
(d) mengubah X atau Y tercatat pelaku dan waktunya.

**Bahan audit `/qv-trace`:** bagaimana `AttendanceProcessingService` sekarang memasangkan scan ke
shift, apakah sudah ada jendela tertanam di kode, dan apakah daftar pengecualian
(`HrdAttendanceException`) sudah menampung scan di luar jendela.

#### `HRD-DEC-212` — Petugas IT mengelola daftar mesin absen; scan dari mesin tak terdaftar atau nonaktif disimpan tetapi ditahan sampai mesinnya didaftarkan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-217` |
| Hubungan | Mengisi celah `HRD-TF-059` (`MstAttendanceDevice` tanpa controller). Memenuhi PRD FR-06.03, BR-07, BR-08 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "IT daftarkan; scan asing ditahan" |
| Evidence | `BE@a437ae42` `AttendanceRawLogController.cs:198` (`POST /batch`), `:239` (`POST /{id}/retry`); `AttendanceRawLogService.cs` (penanda `IsDuplicate`) |

**Isi keputusan:**

1. **Petugas IT** mendaftarkan, mengubah, dan menonaktifkan mesin absen: kode mesin, nama,
   lokasi, dan status aktif. Setiap perubahan tercatat siapa dan kapan.
2. Scan dari mesin yang **tidak terdaftar** atau **nonaktif** tetap **disimpan** di log mesin,
   tetapi berstatus **"Menunggu Pendaftaran Mesin"** dan **tidak dipakai** untuk menghitung
   kehadiran.
3. Begitu mesin didaftarkan dan diaktifkan, scan yang tertahan **diproses ulang** dan dihitung
   seperti scan biasa.
4. Kiriman ganda dari mesin tetap dikenali dan tidak dihitung dua kali (perilaku yang sudah ada).
5. Petugas IT hanya mengurus mesin dan data teknis. Petugas IT **tidak** menyetujui koreksi
   presensi pegawai (PRD bagian 3).

**Contoh.** Mesin baru "GDB-01" di Gedung B mulai mengirim scan 3 Februari 2027 pukul 06.00
sebelum didaftarkan. Lima puluh scan tersimpan dengan status "Menunggu Pendaftaran Mesin", dan
pegawai Gedung B sementara tampil "Belum Hadir". Pukul 10.00 petugas IT mendaftarkan GDB-01. Lima
puluh scan diproses ulang, dan status pegawai berubah menjadi "Hadir" atau "Terlambat" sesuai jam
scan masing-masing.

**Uji keputusan:** (a) scan dari mesin tak terdaftar tersimpan tetapi tidak mengubah status
kehadiran; (b) sesudah mesin didaftarkan, scan itu ikut dihitung tanpa dikirim ulang; (c) scan
dari mesin nonaktif diperlakukan sama dengan mesin tak terdaftar; (d) pegawai biasa tidak dapat
mendaftarkan mesin (kode 403).

**Asumsi terkait — `HRD-ASM-81` (`draft`, perlu dikonfirmasi pengguna):** pratinjau tutup periode
(`HRD-DEC-197` butir 3) menampilkan jumlah scan yang masih "Menunggu Pendaftaran Mesin" pada
periode itu, agar HRD tidak menutup periode sebelum scan tersebut diselesaikan.

#### `HRD-DEC-213` — Penugasan Tambahan adalah penempatan sementara ke unit lain yang dicatat Admin HRD; selama masanya pegawai dijadwalkan oleh unit tujuan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-215` |
| Hubungan | Konsep untuk PRD FR-09.04. **Tidak** membuka kembali permintaan tenaga darurat lintas unit yang ditunda `HRD-DEC-097` butir 5. Pemeriksaan `B3` (`HRD-DEC-099`) tetap berlaku |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Penempatan sementara oleh HRD" |
| Evidence | `HRD-DEC-097`, `HRD-DEC-099` (`B3`); `BE@a437ae42` `WfpWorkScheduleAssignment.cs:46` (`IsTemporary`), `AttendanceScheduleResolverService.cs:323` (`AdditionalAssignments`) |

**Isi keputusan:**

1. **Admin HRD** mencatat penugasan sementara: pegawai, unit asal, unit tujuan, tanggal mulai,
   tanggal selesai, dan nomor surat tugas sebagai dasar.
2. Selama masa penugasan, pegawai **masuk daftar roster unit tujuan** dan dijadwalkan oleh
   Kepala Unit tujuan.
3. Selama masa itu pegawai **tidak dapat dijadwalkan** di unit asal. Pemeriksaan `B3` menolak
   roster unit asal yang memuatnya.
4. Peminjaman mendadak per shift antar Kepala Unit **tidak** dicakup. Kekurangan mendadak tetap
   ditutup lewat Ganti Petugas atau lembur (`HRD-DEC-097` butir 5).
5. Perubahan atau pembatalan penugasan dicatat Admin HRD dengan alasan, lengkap dengan pelaku
   dan waktu.

**Contoh.** HCU kekurangan perawat pada awal Maret 2027. Admin HRD mencatat penugasan Tono dari
ICU ke HCU 1–14 Maret 2027 berdasarkan surat tugas Kepala Bidang. Saat Kepala Unit HCU menyusun
roster Maret, Tono muncul di daftar dan diberi shift 1–14 Maret. Saat Sari menyusun roster ICU
Maret, Tono hanya bisa dijadwalkan mulai 15 Maret. Bila Sari tetap memasukkan Tono pada 5 Maret,
**Terbitkan** ditolak dengan pesan "Tono ditempatkan di HCU 1–14 Maret 2027".

**Uji keputusan:** (a) pegawai bertugas tambahan muncul di daftar roster unit tujuan pada
rentang tanggalnya; (b) roster unit asal yang menjadwalkannya pada rentang itu ditolak (`B3`);
(c) Kepala Unit tidak dapat mencatat penugasan tambahan (hanya Admin HRD); (d) pembatalan tanpa
alasan ditolak.

**Asumsi terkait — `HRD-ASM-82` (`draft`, perlu dikonfirmasi pengguna):** bila penugasan dicatat
sesudah roster unit asal terbit dan pegawai sudah terjadwal di sana, sistem memberi tahu Kepala
Unit asal untuk melakukan Ganti Petugas. Roster yang sudah terbit tidak berubah otomatis.

**Bahan audit `/qv-trace`:** apakah penempatan sementara cukup memakai `WfpWorkScheduleAssignment`
bertanda `IsTemporary` dan penugasan organisasi milik sub-modul 02, atau perlu catatan baru;
dan apakah pemeriksaan `B3` sudah membaca penempatan sementara.

#### `HRD-DEC-214` — Dua belas menu Notion menjadi satu grup "Penjadwalan & Kehadiran" yang menggantikan entri menu lama yang setara, tanpa mengubah alamat halaman

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-213` |
| Hubungan | Menetapkan PRD bagian 2 (12 menu, 58 submenu) sebagai susunan navigasi. Arti submenu M09 mengikuti `HRD-DEC-203` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Satu grup, gantikan menu lama" |
| Evidence | `FE@6a5658269` `src/app/hr/scheduling/**`, `src/app/hr/attendance/**`, `src/app/hr/leave/**`, `src/app/hr/overtime/**`, `src/app/hr/master-data/**`, `src/app/self-services/human-resource/**` |

**Isi keputusan:**

1. Sidebar SDM memuat satu grup **"Penjadwalan & Kehadiran"** berisi 12 menu dan 58 submenu
   sesuai PRD bagian 2.
2. Entri menu lama yang menuju layar yang sama **dihapus dari sidebar**, sehingga setiap layar
   hanya punya satu pintu masuk. Layar dan halamannya sendiri tidak dihapus.
3. **Alamat halaman (route) yang sudah ada tidak diubah.** Submenu cukup menunjuk ke halaman
   yang sudah ada.
4. Dua label dibetulkan:

   | Notion | Label di aplikasi |
   | --- | --- |
   | Kekurangan Personal | Kekurangan Personel |
   | Realisasi Jenis Tambahan | Realisasi Jam Lembur |

   Label lain mengikuti Notion apa adanya.
5. Submenu yang layarnya belum ada tampil dengan tanda **"Segera hadir"** dan tidak bisa dibuka.
6. Setiap menu dan submenu hanya tampil bagi pengguna yang punya hak aksesnya. Menyembunyikan
   menu bukan pengganti pemeriksaan hak akses di server.

**Contoh.** Sari membuka sidebar SDM dan menemukan grup "Penjadwalan & Kehadiran". Di dalamnya
"Rencana Jadwal Dinas → Jadwal Bulanan" membuka halaman `/hr/scheduling/roster` yang sama seperti
sebelumnya. Entri lama "Roster" di luar grup sudah tidak tampil. Submenu "Laporan Kehadiran →
Laporan Shift" bertanda "Segera hadir" karena layarnya belum dibuat. Rina, perawat pelaksana,
tidak melihat "Dashboard Kehadiran" karena tidak punya hak aksesnya.

**Uji keputusan:** (a) grup berisi 12 menu dan 58 submenu; (b) tidak ada layar yang punya dua
entri sidebar; (c) seluruh route yang ada sebelum perubahan tetap bisa dibuka; (d) dua label
tertulis sesuai tabel butir 4; (e) submenu tanpa layar tidak bisa diklik.

### 52.6 Kewenangan keputusan frontend

| Decision ID | Area | Owner | Status | Allowed range | Evidence |
| --- | --- | --- | --- | --- | --- |
| `HRD-DEC-214` | Susunan grup menu, label, penanda "Segera hadir" | Pengguna | `approved` | Sesuai butir 1–6 | Keputusan di atas |
| `HRD-DEC-214` | Route halaman | Pengguna | `approved` | Route yang ada tidak diubah | Keputusan di atas |
| `HRD-DEC-208` | Isi lima kartu dashboard dan cakupan per peran | Pengguna | `approved` | Sesuai tabel butir 4 | Keputusan `HRD-DEC-208` |
| `HRD-DEC-209` | Isi Jadwal Saya dan roster unit | Pengguna | `approved` | Alasan ketidakhadiran rekan tidak pernah tampil | Keputusan `HRD-DEC-209` |
| `HRD-DEC-206` | Kolom ekspor | Pengguna | `approved` | Lampiran, surat dokter, diagnosis, dan alasan sakit dilarang | Keputusan `HRD-DEC-206` |
| `DEV_DISCRETION` | Tata letak kartu dashboard, bentuk tab/kalender Jadwal Saya, urutan kolom laporan | Developer | `DEV_DISCRETION` | Wajib memakai base component dan konvensi proyek; tidak boleh melanggar butir keamanan dan privasi di atas | `AGENTS.md` frontend, `FE-HRD-R38` |

### 52.7 Penutup pass

**Status pass:** wawancara selesai 12 November 2026. Seluruh pertanyaan `HRD-Q-197` s.d.
`HRD-Q-217` berstatus `resolved`.

**Keputusan baru atau berubah (semuanya `approved` oleh pengguna):**

| Keputusan | Ringkasan | Hubungan dengan keputusan lama |
| --- | --- | --- |
| `HRD-DEC-194` | Roster terbit langsung oleh Kepala Unit | Menegaskan `HRD-DEC-098` |
| `HRD-DEC-195` | Ganti Petugas langsung berlaku + Riwayat Revisi wajib, versi tidak naik | Menegaskan `HRD-DEC-101`, menambah riwayat |
| `HRD-DEC-196` | Toleransi terlambat satu angka RS | Menegaskan `HRD-DEC-105` |
| `HRD-DEC-197` | "Belum Lengkap" sampai tutup, lalu `Absent` | Memperjelas `HRD-DEC-106` |
| `HRD-DEC-198` | Catatan panggilan siaga terpisah; status penugasan tetap | Menjaga `HRD-DEC-103`, `INT-HR-39` |
| `HRD-DEC-199` | Roster `Closed` tetap terkunci | Menegaskan `HRD-DEC-102`, `HRD-DEC-108` |
| `HRD-DEC-200` | Dispensasi per orang oleh Kepala Unit | Baru |
| `HRD-DEC-201` | Tugas belajar penuh waktu memblokir roster (`B8`) | Baru, menambah blokir |
| `HRD-DEC-202` | Kejadian gangguan mesin + koreksi per orang | Baru |
| `HRD-DEC-203` | "Realisasi Jenis Tambahan" = realisasi jam lembur | Baru, tanpa entitas baru |
| `HRD-DEC-204` | Jawaban panggilan dicatat petugas pemanggil | Mengubah satu kolom tabel `HRD-DEC-198` |
| `HRD-DEC-205` | Cadangan siaga berurutan + batas jawab per jenis siaga | Baru |
| `HRD-DEC-206` | Laporan + ekspor Excel per cakupan unit + log | Baru |
| `HRD-DEC-207` | Nol scan: "Belum Hadir" → "Tidak Ada Scan" → `Absent` saat tutup | Turunan `HRD-DEC-197` |
| `HRD-DEC-208` | Dashboard per peran, dihitung saat dibuka | Baru |
| `HRD-DEC-209` | Jadwal Saya + roster unit tanpa alasan rekan | Baru |
| `HRD-DEC-210` | Hari libur dikelola HRD; unit kantor libur | Baru |
| `HRD-DEC-211` | Satu jendela scan RS + daftar pengecualian | Baru |
| `HRD-DEC-212` | Daftar mesin oleh IT; scan mesin asing ditahan | Baru |
| `HRD-DEC-213` | Penugasan tambahan = penempatan sementara oleh HRD | Baru, tidak membuka `HRD-DEC-097` butir 5 |
| `HRD-DEC-214` | 12 menu jadi satu grup sidebar | Baru |

Tidak ada keputusan lama yang berstatus `superseded` pada pass ini.

**Asumsi yang masih `draft` dan perlu dikonfirmasi pengguna sebelum desain final:**

| Asumsi | Isi singkat | Memblokir |
| --- | --- | --- |
| `HRD-ASM-75` | Ruas ringkasan siaga lama diisi dari panggilan `Diterima` pertama | `DESIGN` untuk serah terima siaga |
| `HRD-ASM-76` | Dispensasi: pengaju, batas mundur, larangan setujui sendiri | `DESIGN` dispensasi |
| `HRD-ASM-77` | Jam koreksi gangguan mesin harus dalam rentang kejadian | `DESIGN` kegagalan perangkat |
| `HRD-ASM-78` | Cadangan siaga tidak dikirim ke Lab sebagai siaga aktif | `DESIGN` siaga; menyentuh kontrak Lab |
| `HRD-ASM-79` | Auditor, payroll, direksi diberi akses laporan lewat hak akses | `DESIGN` laporan |
| `HRD-ASM-80` | Rentang Jadwal Saya: bulan ini, bulan depan bila terbit, 3 bulan ke belakang | `DESIGN` Jadwal Saya |
| `HRD-ASM-81` | Pratinjau tutup periode menampilkan scan mesin yang tertahan | `DESIGN` tutup periode |
| `HRD-ASM-82` | Penugasan tambahan sesudah roster asal terbit hanya memberi tahu Kepala Unit asal | `DESIGN` penugasan tambahan |

**Acceptance criteria yang sudah dapat diuji:** seluruh baris "Uji keputusan" pada `HRD-DEC-194`
s.d. `HRD-DEC-214`.

**Ketergantungan yang diketahui:** pemberitahuan pada `HRD-DEC-195`, `HRD-DEC-205`, dan
`HRD-ASM-82` bergantung pada `BE-HRD-314` yang baru sebagian (`HRD-TF-063`).

**Bahan audit untuk `/qv-trace` mode *impact scan*:**

1. Isi riwayat Ganti Petugas yang sudah tersimpan (`HRD-DEC-195`).
2. Label status harian untuk satu scan dan nol scan, serta isi `close-preview` (`HRD-DEC-197`,
   `HRD-DEC-207`).
3. Cara pemrosesan memasangkan scan ke shift dan menampung scan di luar jendela (`HRD-DEC-211`).
4. Kecukupan `WfpWorkScheduleAssignment.IsTemporary` dan pemeriksaan `B3` untuk penempatan
   sementara (`HRD-DEC-213`).
5. Perilaku `AttendanceRawLogService` untuk scan dari mesin tak terdaftar (`HRD-DEC-212`).
6. Penyegaran `01-existing-capability-map.md` dari `BE@ecdc135` / `FE@2a1cea7` ke
   `BE@a437ae42` / `FE@6a5658269`.

**Sengaja ditinggalkan karena di luar scope:** aturan internal cuti (`S-B2`), lembur (`S-B3`),
standar ketenagaan (`S-D1`), kewenangan klinis (`S-C1`), diklat (`S-C2`), rupiah gaji (`S-B5`),
jadwal praktik dokter (Health Services), kontrak siaga sisi Laboratorium, dispensasi massal
(`HRD-DEC-200` butir 6), dan izin belajar paruh waktu (`HRD-DEC-201` butir 6).

**Catatan manifest:** `input_revision_hash` dan `decision_revision` pada `blueprint-manifest.md`
belum disegarkan oleh pass ini. Penyegaran dilakukan pada pass desain berikutnya.

---

## 53. Closure Pass — Penutupan pertanyaan impact scan bagian 16 capability map dan asumsi bagian 52

| Field | Isi |
| --- | --- |
| Jenis pass | **Closure pass** lanjutan bagian 52. Batas scope sama dengan 52.1 (disetujui pengguna 12 November 2026) |
| Revision decision log | `37` |
| Status bagian | Wawancara **selesai** 12 November 2026. Keputusan `HRD-DEC-215` s.d. `HRD-DEC-217` dan asumsi `HRD-ASM-75` s.d. `HRD-ASM-83` `approved` oleh pengguna (lihat 53.4) |
| Tanggal dibuka | 12 November 2026 |
| Capability map | `01-existing-capability-map.md` revisi `1.4` bagian 16, SHA-256 `d260d20f1995e43286e095ff22fc393371d92a38dc9635cd2d1047f2966958c5`, BE `a437ae42` / FE `6a5658269`. SHA kedua repository saat pass dibuka masih sama, sehingga peta berlaku |
| Yang ditutup | `HRD-CQ-01` s.d. `HRD-CQ-04`, konfirmasi `HRD-ASM-75` s.d. `HRD-ASM-82` |
| Pemilik keputusan | Pengguna (`HRD-DEC-015`) |

### 53.1 Izin dan fakta database (`HRD-CQ-04`)

**Izin.** Pengguna mengizinkan kueri **SELECT baca-saja** ke database devYoga
(`QuilvianNewDevYoga`) pada 12 November 2026. Ini izin teknis, bukan keputusan bisnis. Sesi
dibuka dengan `default_transaction_read_only=on`, dan hasil kueri `current_setting` menunjukkan
`on`. Tidak ada `INSERT`, `UPDATE`, maupun `DELETE`. Server dev bersama **tidak** diperiksa.

| ID | Fakta (devYoga, 12 November 2026) | Akibat |
| --- | --- | --- |
| `HRD-TF-067` | `HrdAttendanceSetting` berisi satu baris RSMMC: toleransi 10 menit, batas koreksi mundur 3 hari, lampiran koreksi wajib, konversi otomatis menyala | Nilai setelan sudah sesuai `HRD-DEC-105`/`106`, meski pemrosesan tidak membacanya (`HRD-CAP-75`) |
| `HRD-TF-068` | `MstAttendancePolicy` dan `MstGracePeriodPolicy` masing-masing **0 baris** | Toleransi yang dipakai pemrosesan selama ini adalah angka cadangan 10 di kode. Tidak ada data kebijakan per jadwal kerja yang perlu dipindahkan |
| `HRD-TF-069` | `MstAttendanceDevice` **0 baris** dan `MstHoliday` **0 baris** | Setiap scan sumber `Device` pasti ditolak (kode 404). Belum ada hari libur yang tercatat |
| `HRD-TF-070` | `HrdAttendanceRawLog` hanya berisi 12 scan sumber `WebLogin` (2 `Matched`, 10 `Processed`); tidak ada scan sumber `Device` | Integrasi mesin absen belum pernah berjalan di devYoga |
| `HRD-TF-071` | `HrdAttendanceDaily` berisi 2 baris: satu `Late`, satu `Incomplete` | Ada nilai status lama `Incomplete` di samping `IncompletePunch`; dicatat untuk desain, tidak ditanyakan |

`HRD-CQ-04` **ditutup**.

### 53.2 Keputusan pass ini

#### `HRD-DEC-215` — Setelan kehadiran menjadi satu-satunya sumber toleransi terlambat dan jendela scan; kebijakan per jadwal kerja tidak dipakai untuk kedua angka itu

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-01`; menyelesaikan `Conflict` `HRD-CAP-75` |
| Hubungan | Menerapkan `HRD-DEC-196` dan `HRD-DEC-211` pada kode yang ada. Tidak ada keputusan yang digantikan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Setelan satu-satunya" |
| Evidence | `HRD-TF-067`, `HRD-TF-068`; capability map 16.2 butir 3; `BE@a437ae42 AttendanceManagement/Services/AttendanceProcessingService.cs:20-21`, `:986`, `:1516-1545`; `AttendanceScheduleResolverService.cs:472-545` |

**Isi keputusan:**

1. Pemrosesan kehadiran membaca **toleransi terlambat** dan **jendela scan** (X jam sebelum,
   Y jam sesudah shift) **hanya** dari setelan kehadiran rumah sakit.
2. Toleransi dan jendela dari `MstGracePeriodPolicy` / `MstAttendancePolicy` **tidak dipakai**
   untuk kedua angka itu. Tabelnya dibiarkan apa adanya dan tidak dihapus.
3. Angka yang ditulis mati di kode (cadangan toleransi 10 menit, jendela 240 dan 480 menit)
   **tidak boleh** menjadi sumber.
4. Kolom lain pada kebijakan presensi (wajib scan masuk/pulang, jam kerja maksimum, ambang
   lembur, wajib lokasi, batas koreksi) **di luar** keputusan ini.
5. Tidak ada data yang perlu dipindahkan, karena tabel kebijakan di devYoga kosong
   (`HRD-TF-068`). Server dev bersama belum diperiksa; bila ternyata berisi data, hal itu dicatat
   saat desain dan tidak mengubah keputusan ini.

**Contoh.** Admin HRD mengubah toleransi dari 10 menjadi 15 menit pada 1 Maret 2027 pukul 08.00.
Rina scan 07.12 untuk shift 07.00 tanggal 2 Maret. Rekap Rina "tepat waktu", karena pemrosesan
membaca 15 menit dari setelan.

**Uji keputusan:** (a) mengubah toleransi di setelan mengubah hasil pemrosesan berikutnya;
(b) mengubah jendela di setelan mengubah scan mana yang dipasangkan; (c) data di
`MstGracePeriodPolicy` tidak memengaruhi hasil.

**Asumsi terkait — `HRD-ASM-83` (`draft`, perlu dikonfirmasi pengguna):** bila setelan kehadiran
tidak dapat dibaca (misalnya basis data terputus), pemrosesan tanggal itu gagal, dicatat untuk
diproses ulang, dan tidak memakai angka cadangan.

#### `HRD-DEC-216` — Setelan on/off konversi dihapus; saat tutup periode, hari "Belum Lengkap" dan "Tidak Ada Scan" yang tersisa selalu menjadi `Absent`

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-02` |
| Hubungan | **Mengubah** `HRD-DEC-197` butir 4: frasa "selama setelan `AutoConvertIncompleteToAbsent` menyala" dicabut (dicoret, tidak dihapus). Menegaskan `HRD-DEC-106` dan `HRD-DEC-207` butir 5 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Hapus setelan, selalu konversi" |
| Evidence | `HRD-TF-067`; capability map 16.2 butir 2; `BE@a437ae42 AttendanceManagement/Services/AttendancePeriodService.cs:363-371`, `Models/HrdAttendanceSetting.cs:38` |

**Isi keputusan:**

1. Tidak ada lagi pilihan on/off untuk konversi otomatis. Setelan
   `AutoConvertIncompleteToAbsent` **tidak ditampilkan** di layar setelan dan **tidak dipakai**
   sebagai syarat.
2. Saat HRD menutup periode kehadiran, setiap hari yang masih **"Belum Lengkap"**
   (`IncompletePunch`) atau **"Tidak Ada Scan"** **selalu** menjadi `Absent`.
3. Pratinjau tutup periode tetap menampilkan daftar hari yang akan dikonversi
   (`HRD-DEC-197` butir 3), sehingga HRD tahu dampaknya sebelum menekan **Tutup**.
4. Jalan keluar bila ada kekeliruan sesudah tutup tetap buka kembali darurat periode kehadiran
   (`HRD-DEC-108`).

**Contoh.** Periode Februari 2027 ditutup 20 Februari. Rina masih "Belum Lengkap" untuk
10 Februari, dan Budi "Tidak Ada Scan" untuk 12 Februari. Keduanya muncul di pratinjau. Saat HRD
menekan **Tutup**, keduanya menjadi `Absent`. Tidak ada pilihan untuk menunda konversi.

**Uji keputusan:** (a) layar setelan tidak lagi memuat pilihan konversi; (b) tutup periode selalu
mengubah "Belum Lengkap" dan "Tidak Ada Scan" menjadi `Absent`; (c) nilai kolom setelan lama di
basis data tidak memengaruhi hasil.

#### `HRD-DEC-217` — Koreksi mundur jadwal wajib masuk Riwayat Revisi dengan nilai sebelum dan sesudah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-03` |
| Hubungan | **Memperluas** `HRD-DEC-195` butir 3 ke koreksi mundur (`HRD-DEC-102`). Tidak ada keputusan yang digantikan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 12 November 2026 — memilih opsi "Ya, wajib masuk riwayat" |
| Evidence | Capability map 16.2 butir 1; `BE@a437ae42 SchedulingManagement/Services/ShiftReplacementService.cs:502-534` (koreksi mundur menimpa shift, hanya menulis `OverrideReason`) |

**Isi keputusan:**

1. Setiap koreksi mundur jadwal tercatat sebagai satu baris Riwayat Revisi bertanda
   **"Koreksi Mundur"**.
2. Baris itu memuat: tanggal shift, petugas, shift dan jam **sebelum**, shift dan jam
   **sesudah**, kategori alasan, catatan, pelaku, dan waktu koreksi.
3. Baris riwayat hanya bisa ditambah, tidak bisa diubah atau dihapus (sama seperti
   `HRD-DEC-195` butir 3).
4. Batas 3 hari, alasan wajib, dan hitung ulang kehadiran (`HRD-DEC-102`) tetap berlaku.

**Contoh.** Pada 16 Februari 2027 Sari mengoreksi jadwal Andi tanggal 14 Februari dari Malam
21.00–07.00 menjadi Siang 14.00–21.00 dengan alasan "Salah catat". Riwayat Revisi menampilkan
"14 Feb 2027, Andi: Malam 21.00–07.00 → Siang 14.00–21.00, Koreksi Mundur, alasan Salah catat,
oleh Sari, 16 Feb 2027 09.10". Kehadiran Andi 14 Februari dihitung ulang terhadap shift Siang.

**Uji keputusan:** (a) setiap koreksi mundur menghasilkan satu baris riwayat dengan nilai lama
dan baru; (b) baris riwayat tidak dapat diubah lewat API; (c) koreksi mundur lebih dari 3 hari
tetap ditolak.

### 53.3 Konfirmasi asumsi bagian 52 dan 53

Asumsi yang disetujui pengguna berubah status dari `draft` menjadi `approved` dan berlaku
seperti keputusan. Teks asumsi pada bagian 52 dan 53.2 tidak diubah.

#### Asumsi siaga — `HRD-ASM-75` dan `HRD-ASM-78`

| Asumsi | Isi | Status | Approved by/at |
| --- | --- | --- | --- |
| `HRD-ASM-75` | Kolom ringkasan penugasan siaga (`IsCalledIn`, `ResponseMinutes`, `IsSlaMet`) diisi dari catatan panggilan `Diterima` pertama, agar serah terima `INT-HR-40` dan layar lama tetap bekerja | `approved` | Pengguna, 12 November 2026 — "Setujui keduanya" |
| `HRD-ASM-78` | Petugas cadangan **tidak** dikirim ke Laboratorium sebagai siaga aktif lewat `INT-HR-39`; Lab hanya membaca siaga utama. Kontrak Lab tidak berubah | `approved` | Pengguna (juga pemilik modul Laboratorium), 12 November 2026 — "Setujui keduanya" |

**Contoh.** Malam 14 Februari 2027 siaga utama dr. Andi tidak mengangkat; dr. Budi (cadangan 1)
menerima pukul 02.21 dan tiba 02.46. Ringkasan siaga malam itu: dipanggil = ya, menit respons
25, SLA sesuai batas jenis siaga. Laboratorium tetap membaca dr. Andi sebagai siaga aktif.

#### Asumsi dispensasi dan gangguan mesin — `HRD-ASM-76` dan `HRD-ASM-77`

| Asumsi | Isi | Status | Approved by/at |
| --- | --- | --- | --- |
| `HRD-ASM-76` | Dispensasi: (a) diajukan pegawai lewat layanan mandiri atau dicatat Kepala Unit atas nama pegawai; (b) batas pengajuan mundur = batas koreksi pada **setelan kehadiran** (`MaxBackdatedCorrectionDays`, saat ini 3 hari) dan tidak bisa untuk periode yang sudah ditutup; (c) Kepala Unit tidak menyetujui dispensasinya sendiri, melainkan atasannya | `approved` | Pengguna, 12 November 2026 — "Setujui keduanya" |
| `HRD-ASM-77` | Jam koreksi yang merujuk kejadian gangguan harus berada di dalam rentang gangguan; di luar rentang diperlakukan sebagai koreksi biasa dan mengikuti setelan lampiran | `approved` | Pengguna, 12 November 2026 — "Setujui keduanya" |

**Contoh.** Mesin IGD-01 mati 06.30–09.00 pada 3 Februari 2027. Tono mengajukan koreksi jam
masuk 06.50 dengan merujuk kejadian itu: sah tanpa lampiran. Andi mengajukan jam masuk 09.30 dengan
rujukan yang sama: diperlakukan sebagai koreksi biasa dan wajib lampiran. Dispensasi Sari tanggal
3 Februari masih bisa diajukan sampai 6 Februari (batas 3 hari), selama periode Februari belum
ditutup.

**Catatan sumber batas koreksi.** Batas yang dipakai adalah kolom setelan kehadiran, bukan
`MstAttendancePolicy.CorrectionRequestLimitDays` (kebijakan per jadwal kerja, kosong di devYoga
`HRD-TF-068`). Pilihan sumber untuk koreksi presensi biasa mengikuti cara yang sama saat desain.

#### Asumsi laporan dan Jadwal Saya — `HRD-ASM-79` dan `HRD-ASM-80`

| Asumsi | Isi | Status | Approved by/at |
| --- | --- | --- | --- |
| `HRD-ASM-79` | Auditor, petugas payroll, dan direksi dapat diberi hak membuka dan mengekspor laporan kehadiran lewat pengaturan hak akses per departemen dan jabatan, tetap tunduk pada cakupan unit, log ekspor, dan larangan data sakit (`HRD-DEC-206` butir 3–6) | `approved` | Pengguna, 12 November 2026 — "Setujui keduanya" |
| `HRD-ASM-80` | Jadwal Saya menampilkan bulan berjalan, bulan berikutnya bila rosternya sudah terbit, dan 3 bulan ke belakang | `approved` | Pengguna, 12 November 2026 — "Setujui keduanya" |

**Contoh.** Pada 2 Februari 2027, Rina melihat jadwal November 2026 s.d. Februari 2027, ditambah
Maret 2027 bila roster Maret sudah terbit. Jadwal Oktober 2026 tidak tampil. Petugas payroll yang
diberi hak `Read` dan `Export` laporan oleh Admin HRD dapat mengekspor Laporan Kehadiran untuk
unit dalam cakupan haknya, dan setiap ekspornya tercatat. Kolom sakit tetap hanya bertuliskan "Sakit".

#### Asumsi tutup periode, penugasan tambahan, dan setelan — `HRD-ASM-81` s.d. `HRD-ASM-83`

| Asumsi | Isi | Status | Approved by/at |
| --- | --- | --- | --- |
| `HRD-ASM-81` | Pratinjau tutup periode menampilkan jumlah scan berstatus "Menunggu Pendaftaran Mesin" pada periode itu. Jumlah ini **ditampilkan**, tidak memblokir tutup | `approved` | Pengguna, 12 November 2026 — "Setujui ketiganya" |
| `HRD-ASM-82` | Bila penugasan tambahan dicatat sesudah roster unit asal terbit dan pegawai sudah terjadwal di sana, sistem memberi tahu Kepala Unit asal untuk Ganti Petugas; roster terbit tidak berubah otomatis | `approved` | Pengguna, 12 November 2026 — "Setujui ketiganya" |
| `HRD-ASM-83` | Bila setelan kehadiran tidak dapat dibaca, pemrosesan tanggal itu gagal, dicatat untuk diproses ulang, dan tidak memakai angka cadangan | `approved` | Pengguna, 12 November 2026 — "Setujui ketiganya" |

**Contoh.** Pada 20 Februari 2027 pratinjau tutup periode menampilkan "50 scan menunggu
pendaftaran mesin GDB-01". HRD tetap dapat menutup, tetapi melihat peringatan itu lebih dulu.
Admin HRD mencatat Tono bertugas di HCU 1–14 Maret pada 25 Februari, padahal roster ICU Maret
sudah terbit dan Tono terjadwal 3 Maret; Sari menerima pemberitahuan dan melakukan Ganti Petugas
sendiri.

### 53.4 Penutup pass

**Status pass:** Closure Pass selesai 12 November 2026. `HRD-CQ-01` s.d. `HRD-CQ-04` ditutup;
`HRD-ASM-75` s.d. `HRD-ASM-83` seluruhnya `approved`.

**Keputusan baru atau berubah:**

| Keputusan | Ringkasan | Hubungan |
| --- | --- | --- |
| `HRD-DEC-215` | Setelan kehadiran satu-satunya sumber toleransi dan jendela scan | Menerapkan `HRD-DEC-196`, `211`; menutup `Conflict` `HRD-CAP-75` |
| `HRD-DEC-216` | Setelan on/off konversi dihapus; konversi selalu terjadi saat tutup | Mencabut frasa syarat di `HRD-DEC-197` butir 4 (dicoret) |
| `HRD-DEC-217` | Koreksi mundur wajib masuk Riwayat Revisi | Memperluas `HRD-DEC-195` |

Tidak ada keputusan yang berstatus `superseded` secara utuh.

**Pertanyaan terbuka yang tersisa:** tidak ada untuk bagian 52 dan 53.

**Catatan untuk desain (bukan keputusan baru):**

- Nilai status lama `Incomplete` masih ada di data (`HRD-TF-071`) di samping `IncompletePunch`.
- Server dev bersama belum diperiksa isinya (`HRD-DEC-215` butir 5).
- Kolom kebijakan presensi lain (`HRD-DEC-215` butir 4) tetap pada perilaku kode sekarang.
- Ketergantungan pemberitahuan pada `BE-HRD-314` tetap berlaku.
- Temuan `Repair` capability map 16.4 (Ganti Petugas tanpa pemeriksaan lengkap, nol scan
  langsung `Absent`, hari libur untuk pegawai roster, scan mesin asing hilang) sudah punya
  keputusan rujukan dan menjadi bahan desain.

**Acceptance criteria yang dapat diuji:** seluruh "Uji keputusan" `HRD-DEC-194` s.d.
`HRD-DEC-217` dan contoh pada 53.3.

**Catatan manifest:** `input_revision_hash`, `decision_revision`, dan `capability_map_hash`
pada `blueprint-manifest.md` belum disegarkan. Penyegaran dilakukan pada pass desain.

---

---

## 54. Keputusan Bisnis Slice `S-A8`: Data Penggajian Pegawai (HRD) — Karyawan, Perawat, dan Dokter

Tanggal Wawancara: 16 November 2026
Mode pass: **Closure pass** — mendaftarkan keputusan yang sudah dikonfirmasi pemilik. Tidak ada pertanyaan baru yang diajukan karena seluruh hal yang menentukan sudah dijawab.
Status Scope: **APPROVED** untuk keenam keputusan. **Kontrak API v27 belum ada** (gerbang G1 pada roadmap bagian 25).
Dasar: pemilik teknis dan produk mengonfirmasi keenam keputusan pada sesi kerja 16 November 2026. Source sudah ditulis di luar siklus task dan belum di-build maupun diuji.

### 54.1 Batas Ruang Lingkup (Scope Boundaries)

* **Di dalam scope:**
  1. Daftar kelengkapan data penggajian karyawan, perawat, dan dokter aktif (sumber Master Karyawan dan Master Dokter) beserta ringkasannya.
  2. Ubah per orang atas penetapan gaji utama (`WfpSalaryAssignment`) dan rekening payroll (`WfpBankAccount`).
  3. Persetujuan penetapan gaji dan verifikasi rekening lewat halaman yang sama, hanya bagi pemegang hak yang sesuai.
  4. Pilihan struktur gaji dan bank pada formulir, diambil dari master.

* **Di luar scope:**
  1. Profil payroll (`PrlPayroll`: PPh, BPJS, Cost Center) — milik modul Payroll, diisi lewat halaman Payroll Kelengkapan Data.
  2. Perhitungan gaji, payroll run, dan slip — milik modul Payroll.
  3. Impor massal berkas CSV pada halaman HR — dihentikan (`HRD-DEC-223`); dapat dibangun ulang bila pemilik meminta.
  4. Riwayat versi gaji (kenaikan gaji sebagai penetapan baru) — pertanyaan terbuka `HRD-Q-218`.
  5. Master perawat tersendiri — tidak ada; lihat `HRD-DEC-222`.
  6. Pembuatan dan pemeliharaan master struktur gaji, grade, dan bank — milik master data masing-masing.

* **Titik sentuh dengan modul lain:** modul Payroll **membaca** penetapan gaji dan rekening ini untuk membuat profil payroll; Master Karyawan, Master Dokter, dan Master Profesi menjadi sumber daftar orang.

---

### 54.2 Keputusan Bisnis yang Dikunci (`HRD-DEC-218` s.d. `HRD-DEC-223`)

#### `HRD-DEC-218` — Perubahan atas Penetapan Gaji yang Sudah Disetujui atau Rekening yang Sudah Terverifikasi Mencabut Persetujuan atau Verifikasinya

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs` |
| Ringkasan | Penetapan gaji utama yang sudah **Disetujui**, atau rekening payroll yang sudah **Terverifikasi**, tidak boleh berubah isinya tanpa pemeriksaan ulang. Bila isinya berubah, persetujuan atau verifikasinya **dicabut** dan statusnya kembali **Menunggu Persetujuan** atau **Belum Terverifikasi**, **kecuali** pengubah memegang hak yang berwenang dan memilih menyetujui atau memverifikasi sekaligus. Hak setuju adalah `WfpSalaryAssignment : Update` dan hak verifikasi adalah `WorkforceBankAccount : Update` (hak yang sudah ada pada endpoint HRD), karena hak ubah halaman ini (`WorkforcePayrollData : Update`) terpisah dari hak setuju dan verifikasi. **Contoh:** gaji pokok Budi Rp 12.000.000 sudah disetujui. Staf HR tanpa hak setuju mengubahnya menjadi Rp 12.500.000: statusnya kembali Menunggu Persetujuan. Bila yang mengubah adalah manajer HR pemegang hak setuju dan ia mencentang "Setujui penetapan gaji", statusnya tetap Disetujui atas nama manajer. Mengubah nomor rekening Sari yang sudah terverifikasi mencabut verifikasinya dengan cara yang sama. Mengirim isian yang sama persis tidak mencabut apa pun. |
| Implikasi Arsitektur | 1. `WorkforcePayrollDataService.SaveAsync` membandingkan isian baru dengan yang tersimpan; hanya perubahan nyata yang mencabut `ApprovedAt` / `ApprovedByUserId` atau `IsVerified` / `VerifiedAt` / `VerifiedByUserId`.<br>2. Opsi `ApproveSalaryAssignment` dan `MarkBankAccountVerified` pada permintaan simpan dijaga controller dengan `AccessPermissionService`; tanpa hak, kode 403.<br>3. Tidak ada izin baru untuk setuju dan verifikasi; hak endpoint HRD yang sudah ada dipakai ulang.<br>4. Hasil simpan memberi peringatan bila persetujuan atau verifikasi dicabut. |

#### `HRD-DEC-219` — Gaji Pokok dan Nomor Rekening Lengkap Hanya untuk Pemegang Hak Ubah; Daftar Tanpa Nominal dan Nomor Rekening Disamarkan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs` |
| Ringkasan | Daftar data penggajian (hak `WorkforcePayrollData : Read`) **tidak memuat gaji pokok** dan hanya menampilkan **empat karakter terakhir** nomor rekening. Detail yang memuat gaji pokok dan nomor rekening lengkap hanya dimuat oleh pemegang `WorkforcePayrollData : Update`, karena detail dimuat untuk diubah. **Contoh:** staf dengan hak Read melihat "Bank X ****7890" dan status "Disetujui", tetapi tidak melihat nominal gaji; manajer HR dengan hak Update membuka formulir ubah dan melihat nominal serta nomor rekening lengkap. |
| Implikasi Arsitektur | 1. `GET /` dan `GET /summary` memakai `WorkforcePayrollData : Read`; `GET /{workforceProfileId}` dan `PUT /{workforceProfileId}` memakai `WorkforcePayrollData : Update`.<br>2. DTO daftar tidak memuat gaji pokok dan memuat `AccountNumberMasked`.<br>3. Log audit tidak memuat gaji pokok maupun nomor rekening. |

#### `HRD-DEC-220` — Penetapan Gaji Diubah di Tempat, Tanpa Riwayat Versi Gaji

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs` |
| Ringkasan | Mengubah gaji pokok, struktur gaji, atau tanggal mulai berlaku **menimpa** penetapan gaji utama yang sedang dipakai; tidak dibuat penetapan baru dan tidak ada riwayat versi gaji pada layar ini. Perilaku ini sama dengan endpoint penetapan gaji HRD yang sudah ada. Riwayat kenaikan gaji sebagai penetapan baru adalah keputusan bisnis terpisah (`HRD-Q-218`). **Contoh:** gaji Budi dinaikkan dari Rp 12.000.000 menjadi Rp 12.500.000 mulai 01/01/2027: nilai lama tertimpa; yang tercatat hanya pelaku dan waktu ubah pada log audit. |
| Implikasi Arsitektur | 1. `WfpSalaryAssignment` yang aktif, utama, dan bertanggal mulai terbaru diperbarui pada barisnya.<br>2. Penetapan baru hanya dibuat bila orang itu belum punya penetapan gaji utama aktif.<br>3. Periode dengan struktur dan grade yang sama yang beririsan tetap ditolak. |

#### `HRD-DEC-221` — Pilihan Struktur Gaji dan Bank pada Formulir Memakai Endpoint Pilihan Master

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs` |
| Ringkasan | Formulir ubah memilih struktur gaji dan bank dari daftar master, bukan mengetik kode atau id. Daftar pilihan diambil dari endpoint `options` masing-masing master, sehingga pengguna formulir membutuhkan hak `SalaryStructure : Read` dan `Bank : Read`. Tanpa hak itu daftar pilihan kosong; Backend tetap menolak id yang tidak sah. **Contoh:** manajer HR tanpa `Bank : Read` membuka formulir dan daftar Bank kosong; ia meminta admin menambahkan hak itu pada role melalui Akses Role. |
| Implikasi Arsitektur | 1. Frontend memakai `GET .../salary-structures/options` dan `GET /v1/administrator/master-data/banks/options`.<br>2. Pengguna tidak pernah mengetik atau melihat id; nilai pilihan adalah id yang dikirim ke Backend.<br>3. Master bank dapat memuat nama yang sama dengan kode berbeda, sehingga kode ikut tampil pada label. |

#### `HRD-DEC-222` — Perawat Dikenali sebagai Karyawan yang Profesinya Perawat; Tanpa Master Perawat

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs`; `InpatientClinicalContextService.MapCpptProfessionType` (aturan teks yang sama) |
| Ringkasan | Tidak ada master perawat. Pada daftar, **Perawat** adalah karyawan (dari Master Karyawan) yang **profesinya** memuat teks "perawat" atau "nurs" pada kode, nama, atau kelompok profesi; **bidan bukan perawat**. Aturan teks ini sama dengan pemetaan profesi CPPT yang sudah dipakai sistem. Orang yang tercatat sebagai karyawan sekaligus dokter dihitung sekali, sebagai karyawan. Klasifikasi ini hanya **label dan filter** pada layar; tidak menentukan hak akses. **Contoh:** karyawan berprofesi "Perawat Pelaksana" tampil sebagai Perawat; karyawan berprofesi "Bidan" tampil sebagai Karyawan. |
| Implikasi Arsitektur | 1. Jenis orang dihitung di `WorkforcePayrollDataService.LoadPeopleAsync` dari `MstEmployee.Profession`.<br>2. Filter Jenis: Karyawan, Perawat, Dokter.<br>3. Kebenaran klasifikasi bergantung pada data Master Profesi (`HRD-ASM-84`). |

#### `HRD-DEC-223` — Impor CSV pada Halaman HR Dihentikan; Impor Profil Payroll pada Halaman Payroll Tidak Berubah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | — (keputusan langsung pemilik; tidak ada `HRD-Q` sebelumnya) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 16 November 2026 (konfirmasi: "Iya saya konfirmasi") |
| Evidence | Sesi kerja 16 November 2026; source `WorkforcePayrollDataService.cs`, `WorkforcePayrollDataController.cs` |
| Ringkasan | Halaman Data Penggajian Pegawai (HR) tidak lagi memuat impor berkas CSV; fitur dan layanannya dihapus. Data diisi dan diubah per orang lewat formulir. Impor CSV profil payroll pada halaman **Payroll Kelengkapan Data** (`PayrollDataReadinessController`) **tetap ada** dan tidak berubah. Impor massal HR dapat dibangun ulang bila pemilik meminta. |
| Implikasi Arsitektur | 1. Endpoint `POST .../payroll-data/import` pada Workforce Core dihapus dari source.<br>2. Hak akses `WorkforcePayrollData : Import` tidak ada lagi; hak yang berlaku adalah Read dan Update.<br>3. Batas kepemilikan tetap: Payroll hanya membaca data HRD dan hanya menulis profil payrollnya sendiri. |

---

### 54.3 Asumsi Rekayasa yang Disepakati

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-84` | Data Master Profesi karyawan perawat memuat teks "perawat" atau "nurs" pada kode, nama, atau kelompok profesinya | Aturan teks yang sama dipakai pemetaan profesi CPPT; belum dicocokkan dengan isi Master Profesi yang sebenarnya | Perawat tampil sebagai Karyawan (atau sebaliknya) pada daftar dan filter; hanya label yang salah, hak akses tidak terpengaruh. Dicek dengan query baca-saja atas `MstProfession` |
| `HRD-ASM-85` | Simpan memakai satu transaksi database dan **simpan terakhir menang** (tanpa token versi), sama dengan endpoint penetapan gaji dan rekening HRD yang sudah ada | Konsistensi dengan endpoint HRD yang sudah ada; jumlah petugas HR yang mengubah orang yang sama pada waktu bersamaan kecil | Dua petugas yang mengubah orang yang sama hampir bersamaan dapat saling menimpa tanpa peringatan (`HRD-Q-219`) |
| `HRD-ASM-86` | Hak setuju dan verifikasi memakai hak endpoint HRD yang sudah ada (`WfpSalaryAssignment : Update`, `WorkforceBankAccount : Update`), bukan izin baru | Tidak menambah izin yang harus diatur admin; kewenangan menyetujui tetap satu sumber | Pemegang hak ubah halaman ini yang tidak memegang hak setuju tidak dapat menyetujui; perlu role tambahan |
| `HRD-ASM-87` | Penetapan gaji yang dinilai dan diubah adalah penetapan utama aktif dengan tanggal mulai terbaru; rekening yang dinilai dan diubah adalah rekening payroll aktif (terverifikasi didahulukan, lalu rekening utama, lalu yang terbaru) | Sama dengan yang dibaca modul Payroll saat membuat profil payroll, sehingga status "lengkap" di sini sama dengan yang dilihat Payroll | Status lengkap di halaman HR berbeda dari pembacaan Payroll bila aturan pemilihan salah satunya berubah |

---

### 54.4 Pertanyaan Terbuka

| ID | Pertanyaan | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-218` | Apakah kenaikan gaji harus tercatat sebagai penetapan gaji **baru** (riwayat versi) alih-alih menimpa nilai lama? | Pemilik HR dan Finance | `LATER SLICE` — tidak memblokir S-A8 sebagaimana diputuskan (`HRD-DEC-220`) |
| `HRD-Q-219` | Apakah perubahan oleh dua petugas pada orang yang sama perlu dijaga dengan token versi (konflik 409), atau cukup simpan terakhir menang? | Pemilik teknis | `LATER SLICE` — tidak memblokir S-A8 (`HRD-ASM-85`) |
| `HRD-Q-220` | Apakah gaji pokok di luar rentang grade tetap hanya peringatan, atau ditolak? (`DEC-PRL-002` milik modul Payroll; dicatat di sini hanya sebagai titik sentuh) | Pemilik Payroll | `LATER SLICE` — layar HR menampilkan peringatan sampai diputuskan |

---

### 54.5 Ringkasan Pass

* **Keputusan baru:** `HRD-DEC-218` s.d. `HRD-DEC-223`, seluruhnya `approved` oleh Pengguna (`HRD-DEC-015`) pada 16 November 2026.
* **Asumsi yang ditetapkan tanpa ditanyakan:** `HRD-ASM-84` s.d. `HRD-ASM-87`; `HRD-ASM-84` perlu dicocokkan dengan data profesi sebenarnya.
* **Pertanyaan terbuka:** `HRD-Q-218` s.d. `HRD-Q-220`; tidak ada yang memblokir desain slice ini.
* **Blocker desain yang tersisa:** kontrak API v27 beserta matriks pendampingnya belum ada (gerbang G1 pada `roadmap/backend-roadmap.md` bagian 25).
* **Bentuk blueprint:** tetap `SINGLE`; slice ini tidak menambah sub-modul.
* **Di luar scope — untuk modul lain:** profil payroll (`PrlPayroll`) dan perhitungan gaji dicatat sebagai milik modul Payroll.

---

## 55. Amendment Pass — Persetujuan SPPD lewat Workflow Persetujuan Umum dan Kelengkapan Event Audit (Slice `S-D5`)

Tanggal Wawancara: 18 November 2026
Mode pass: **Amendment pass** atas bagian 51 (`HRD-DEC-188` s.d. `HRD-DEC-193`, approved 9 November 2026). Revisi decision log: `39`. Bagian 51 tidak diubah; keputusan di bawah menambah aturan yang belum pernah dikunci.
Status Scope: **APPROVED** untuk kelima keputusan (`HRD-DEC-224` s.d. `HRD-DEC-228`).
Pemicu: verifikasi `BE-HRD-333` (18 November 2026) menemukan dua celah — (1) SPPD tidak pernah disetujui: tidak ada endpoint maupun sambungan workflow, hak `Hrd.BusinessTravel.Request.Approve` tidak terpakai, dan uang muka dapat diajukan untuk SPPD yang belum disahkan; (2) 5 dari 12 event audit `HRD_TRV_*` belum dicatat dan sebagian namanya berbeda dari matriks.
Capability map: wawancara memakai fakta source yang diperiksa langsung pada `d7d4eb3b` (branch `yoga`), bukan capability map baru — lihat 55.2.

### 55.1 Batas Ruang Lingkup (dikonfirmasi pengguna 18 November 2026)

* **Di dalam scope:**
  1. Persetujuan SPPD lewat workflow persetujuan umum (Workflow V2), termasuk pengajuan, pengembalian untuk revisi, penolakan, dan penarikan.
  2. Status SPPD yang mengikuti hasil workflow.
  3. Gerbang proses lanjutan terhadap SPPD yang sudah disetujui: uang muka, settlement, presensi "Hadir Dinas Luar", dan gembok roster.
  4. Kelengkapan dan penamaan 12 event audit `HRD_TRV_*` menurut matriks izin & audit.
* **Di luar scope:**
  1. Aturan internal engine workflow (milik slice `S-A7-V2`); disentuh hanya lewat penyambung `IWorkflowReferenceLifecycleHandler`.
  2. Alur persetujuan uang muka 2-pintu yang sudah ada (`HRD-DEC-189`).
  3. Klaim pengeluaran non-trip (`HRD-DEC-188` butir 2).

### 55.2 Fakta source yang dipakai (tanpa ditanyakan)

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-072` | Membuat SPPD langsung memberi status `Submitted`; tidak ada transisi ke `Approved`. `ApprovedBudgetAmount` diisi total estimasi saat dibuat | `BusinessTravelRequestService.cs` baris 198 dan 203 |
| `HRD-TF-073` | Entity `TrxBusinessTravelApproval` ada dan dibaca jejak audit, tetapi tidak ada kode yang menulisnya | `TravelAuditTrailService.cs`; pencarian penulis kosong |
| `HRD-TF-074` | Pengajuan uang muka hanya menolak SPPD `Cancelled`/`Rejected` | `TravelAdvanceRequestService.cs` baris 72 |
| `HRD-TF-075` | Workflow V2 menyediakan penyambung modul `IWorkflowReferenceLifecycleHandler` (dipakai Procurement), dan `WorkflowRoutingMatrixService` sudah mengenal jenis `TRAVEL` dengan SLA 48 jam | `ProcurementWorkflowLifecycleHandler.cs`; `WorkflowRoutingMatrixService.cs` baris 43–59 |
| `HRD-TF-076` | Jejak audit menurunkan 10 event dari cap waktu tabel; nama `REQUEST_CREATED`, `REQUEST_APPROVAL`, `ADVANCE_SUBMITTED` berbeda dari matriks; `MISSING_RECEIPT_DECLARED`, `SPPD_FROZEN_OVERDUE`, `PAYROLL_DEDUCTION_TRIGGERED`, `ATTENDANCE_SYNCED`, `ROSTER_LOCK_APPLIED` tidak ada | `TravelAuditTrailService.cs`; `contracts/permission-audit-matrix.md` baris 1591–1602 |
| `HRD-TF-077` | `ITravelAttendanceAndRosterLockService.SyncAttendanceAndLockRosterAsync` (presensi "Hadir Dinas Luar" dan gembok roster) tidak pernah dipanggil kode mana pun; `ReleaseRosterLockAsync` hanya dipanggil worker. Keduanya menulis `CreateBy`/`UpdateBy = Guid.Empty`. *Ditambahkan saat desain kontrak `v28`.* | `TravelAttendanceAndRosterLockService.cs` baris 25, 55–98; `BusinessTravelWorkers.cs` baris 444 |
| `HRD-TF-078` | Sumber data kelima event audit yang belum dicatat sudah ada: `TrxTravelExpenseItem.IsMissingReceiptDeclared`, `TrxTravelSettlement.DefaultedAt` (diisi worker tunggakan), `TrxPayrollDeductionSchedule.ExternalReferenceId = "TRV-ADV-{id}"`, `TrxTravelAttendanceLink.SyncedAt`, dan `TrxBusinessTravelRequest.HasScheduleConflict`. Tidak perlu tabel audit baru. *Ditambahkan saat desain kontrak `v28`.* | `MissingReceiptDeclarationService.cs`; `BusinessTravelWorkers.cs` baris 154 dan 200; `TravelAttendanceAndRosterLockService.cs` baris 74 |
| `HRD-TF-079` | Frontend: layar daftar dan formulir SPPD memakai data contoh Redux (`MOCK_TRAVEL_REQUESTS`) dan tidak memanggil API; `businessTravelService` belum dipakai layar mana pun dan `submitTravelRequest` melempar "belum tersedia". *Ditambahkan saat desain kontrak `v28`.* | FE `e01411158`: `businessTravelSlice.js` baris 14; `unified-travel-create-view.jsx` baris 118; `business-travel-service.js` |

### 55.3 Keputusan yang Dikunci (`HRD-DEC-224` s.d. `HRD-DEC-228`)

#### `HRD-DEC-224` — Persetujuan SPPD lewat Workflow Persetujuan Umum, Rantai Diatur di Master Workflow

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 18 November 2026 |
| Evidence | Celah `BE-HRD-333`; `HRD-TF-072`, `HRD-TF-073`, `HRD-TF-075` |
| Ringkasan | SPPD disetujui lewat workflow persetujuan umum, bukan endpoint khusus. Tahapan dan penyetujunya diatur Admin HR di Master Workflow (definisi "Perjalanan Dinas"), dengan bawaan awal satu tahap **Atasan Langsung**; menambah Manajer atau Direksi tidak memerlukan rilis baru. SPPD dibuat sebagai **Draft** dan masih dapat diubah; tombol **Ajukan** memulai workflow. Selama menunggu persetujuan isi SPPD **terkunci**; perubahan hanya pada Draft atau sesudah dikembalikan untuk revisi. Plh dan kotak masuk persetujuan mengikuti perilaku Workflow V2 yang sudah ada |
| Contoh | Perawat Sari menyimpan SPPD seminar ke Surabaya sebagai Draft, memperbaiki tanggal, lalu menekan Ajukan. Kepala Ruang menerima tugas di kotak masuk persetujuan. Selama menunggu, Sari tidak dapat mengubah tujuan atau biaya |
| Implikasi Arsitektur | 1. Reference type workflow baru untuk SPPD dan penangan `IWorkflowReferenceLifecycleHandler` milik `BusinessTravelManagement`.<br>2. Pembuatan SPPD berhenti di `Draft`; aksi ajukan memulai workflow.<br>3. Hak `Hrd.BusinessTravel.Request.Approve` diwujudkan lewat penugasan approver workflow, bukan endpoint modul |

#### `HRD-DEC-225` — Status SPPD Mengikuti Hasil Workflow

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 18 November 2026 |
| Ringkasan | Status SPPD: **Draft** → **Menunggu Persetujuan** (sesudah Ajukan) → **Disetujui**. Dari Menunggu Persetujuan: **Dikembalikan untuk revisi** → SPPD kembali dapat diubah lalu diajukan ulang; **Ditolak** → final, tidak dapat diajukan ulang (pemohon membuat SPPD baru); **Dibatalkan** oleh pemohon → workflow ditarik. Persetujuan susulan sesudah tanggal berangkat **diizinkan** (tugas mendadak seperti pendampingan pasien rujukan sering berangkat lebih dulu) |
| Contoh | SPPD Budi ditolak karena seminar tidak relevan: Budi tidak dapat mengajukannya lagi. SPPD Rina dikembalikan karena hotel terlalu mahal: Rina mengganti hotel dan mengajukan ulang. SPPD rujukan pasien yang berangkat Senin disetujui Selasa: sah |
| Implikasi Arsitektur | Penangan workflow memetakan status workflow ke status SPPD; setiap perubahan tercatat untuk jejak audit |

#### `HRD-DEC-226` — Gerbang Proses Lanjutan dan Anggaran Disetujui

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 18 November 2026 |
| Evidence | `HRD-TF-074`; `HRD-DEC-189` (plafon 80% dari estimasi yang **disetujui**) |
| Ringkasan | Uang muka, settlement, presensi "Hadir Dinas Luar", dan gembok roster hanya berlaku untuk SPPD berstatus **Disetujui**. Anggaran yang disetujui sama dengan total estimasi yang diajukan; bila penyetuju ingin memangkas, SPPD dikembalikan untuk revisi (workflow umum tidak membawa isian nominal) |
| Contoh | SPPD Rp 5.000.000 masih menunggu persetujuan: pengajuan uang muka ditolak dengan pesan bahwa SPPD belum disetujui. Sesudah disetujui, uang muka paling banyak Rp 4.000.000 (80%) |
| Implikasi Arsitektur | Validasi status "Disetujui" pada pengajuan uang muka, settlement, sinkron presensi, dan gembok roster |

#### `HRD-DEC-227` — Perlakuan SPPD dan Uang Muka yang Dibuat sebelum Workflow

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 18 November 2026 |
| Ringkasan | SPPD lama berstatus `Submitted` diperlakukan **belum disetujui**: pemohon wajib menekan Ajukan lewat workflow sebelum dapat mengajukan uang muka baru. Tidak ada perubahan data otomatis. Uang muka yang sudah terlanjur diajukan atau dicairkan **dibiarkan** agar kas yang sudah keluar tetap tercatat dan dapat di-settle; gerbang `HRD-DEC-226` berlaku untuk pengajuan uang muka baru |
| Implikasi Arsitektur | Status `Submitted` lama dapat diajukan (diperlakukan setara Draft untuk aksi ajukan); tanpa migration data |

#### `HRD-DEC-228` — Event Audit `HRD_TRV_*` Mengikuti Matriks Izin & Audit

| Field | Isi |
| --- | --- |
| Type | Decision |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 18 November 2026 |
| Evidence | `HRD-TF-076` |
| Ringkasan | Nama dan kelengkapan event audit perjalanan dinas mengikuti 12 event pada `contracts/permission-audit-matrix.md`: nama di source diselaraskan (`REQUEST_SUBMITTED`, `REQUEST_APPROVED`, `ADVANCE_REQUESTED`, dst.) dan kelima event yang belum ada ditambahkan (`MISSING_RECEIPT_DECLARED`, `SPPD_FROZEN_OVERDUE`, `PAYROLL_DEDUCTION_TRIGGERED`, `ATTENDANCE_SYNCED`, `ROSTER_LOCK_APPLIED`) |
| Implikasi Arsitektur | Jejak audit perjalanan dinas memuat 12 event dengan nama matriks; laporan audit akreditasi memakai nama yang sama |

### 55.4 Penutup Pass

* **Keputusan baru:** `HRD-DEC-224` s.d. `HRD-DEC-228` (semua `approved`). Fakta source baru: `HRD-TF-072` s.d. `HRD-TF-076`; `HRD-TF-077` s.d. `HRD-TF-079` ditambahkan saat desain kontrak `v28`.
* **Pertanyaan terbuka:** tidak ada yang memblokir desain. Saat desain kontrak `v28` lahir `HRD-Q-221` (penyambungan layar SPPD ke API) dan `HRD-Q-222` (definisi workflow ditanam aktif atau nonaktif); keduanya tidak memblokir backend (`04-prd-to-mvp.md` 41.12).
* **Acceptance criteria yang sudah dapat diuji:**
  1. SPPD baru berstatus Draft; Ajukan memulai workflow dan status menjadi Menunggu Persetujuan; isi tidak dapat diubah selama menunggu.
  2. Persetujuan final → Disetujui; dikembalikan → dapat diubah dan diajukan ulang; ditolak → final; dibatalkan → workflow ditarik.
  3. Pengajuan uang muka, settlement, sinkron presensi, dan gembok roster ditolak untuk SPPD yang belum Disetujui; uang muka paling banyak 80% dari estimasi.
  4. SPPD lama `Submitted` dapat diajukan lewat workflow; uang muka lama tidak terganggu.
  5. Jejak audit memuat 12 event dengan nama matriks.
* **Untuk pass blueprint:** header revisi decision log dan hash `00-interview-decisions.md` pada `blueprint-manifest.md` perlu disegarkan (revisi `39`); kontrak API v25 (status SPPD dan aksi ajukan), state transition, integration contract (reference type workflow SPPD), dan validation matrix perlu diamandemen sebelum task delivery dibuat.
* **Langkah berikutnya:** `/design-business-module` — amandemen kontrak dan desain slice `S-D5` atas dasar kelima keputusan ini, lalu `/plan-module-delivery` untuk task backend dan frontend.

---

## 56. Amendment Pass — Penyatuan Kotak Masuk Persetujuan Terpadu (V2) dengan Engine Workflow (`WorkflowService`) — Slice `S-A7-V2`

Tanggal Wawancara: 20 November 2026
Mode pass: **Amendment pass** atas bagian 50 (`HRD-DEC-182` s.d. `HRD-DEC-187`, approved 9 November 2026). Revisi decision log: `40`. Bagian 50 tidak diubah; keputusan di bawah menetapkan cara keputusan bagian 50 dijalankan di atas satu engine.
Status Scope: **APPROVED** untuk kedelapan keputusan (`HRD-DEC-229` s.d. `HRD-DEC-236`).
Pemicu: verifikasi `FE-HRD-340` (20 November 2026). SPPD yang menunggu atasan tidak tampil di menu "Kotak Masuk Persetujuan Terpadu (V2)". Penelusuran menunjukkan menu itu berjalan di atas engine terpisah yang tidak membaca, dan tidak memutuskan, permohonan HR yang nyata.
Capability map: wawancara memakai fakta source yang diperiksa langsung pada backend `815ce085` (branch `yoga`) dan frontend `564365595` (branch `YogaV2`), bukan capability map baru. `01-existing-capability-map.md` (27 Agustus 2026) sudah basi untuk area ini.

### 56.1 Batas Ruang Lingkup (dikonfirmasi pengguna 20 November 2026)

* **Di dalam scope:**
  1. Antrean dan ringkasan Kotak Masuk Terpadu V2 membaca penugasan persetujuan yang dibuat engine `WorkflowService`.
  2. Aksi Setujui, Tolak, dan Kembalikan dari kotak V2 (termasuk persetujuan massal) diteruskan ke `WorkflowService`, sehingga status modul ikut berubah.
  3. Nasib kotak masuk lama `/hr/workflow/approval-inbox` sesudah penyatuan.
  4. Titik sentuh fitur V2 terhadap engine: PIN, persetujuan massal, Pelaksana Harian (Plh), eskalasi SLA, kirim ulang revisi, dan tiket engine lama.
* **Di luar scope:**
  1. Aturan bisnis tiap modul pemilik permohonan (Cuti, Lembur, Presensi, Lifecycle, Penjadwalan, WorkforceCore, Perencanaan, SPPD). Modul tetap memiliki status dan aturannya lewat penangan masing-masing (`HRD-DEC-018`).
  2. Isi Master Workflow (tahapan, penyetuju) dan isi master alasan penolakan; diatur Admin HR.
  3. Kotak masuk Procurement (memakai engine yang sama, tetapi layar dan aturannya milik modul Procurement).

### 56.2 Fakta source yang dipakai (tanpa ditanyakan)

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-080` | Antrean dan ringkasan kotak V2 hanya membaca penugasan berstatus `Pending` yang `ApproverEmployeeId`-nya sama dengan pegawai login (atau principal Plh-nya) | `ApprovalInboxQueryService.GetInboxAsync` (`AssignmentStatus == "Pending"`, `ApproverEmployeeId == employeeId`) |
| `HRD-TF-081` | Delapan modul HR membuat persetujuan lewat `WorkflowService.CreateAsync`: Presensi, Perjalanan Dinas, Cuti, Lifecycle, Lembur, Penjadwalan, WorkforceCore, Perencanaan Tenaga Kerja. Penugasannya berstatus `Available` dengan `AssignedApproverUserId` terisi dan `ApproverEmployeeId` kosong. Pembuat instance engine V2 (`WorkflowInstanceCreationService`) hanya dipanggil endpoint generik `POST /api/v1/hrd/workflow/instances`, tidak oleh modul mana pun | Pencarian pemanggil; data devYoga SPPD `0009` |
| `HRD-TF-082` | Aksi kotak V2 (`WorkflowApprovalActionService`, per `stepInstanceId`) mengubah status tahap dan penugasan langsung serta membuat penugasan tahap berikut sendiri. Ia tidak memanggil `WorkflowService`, sehingga `IWorkflowReferenceLifecycleHandler` milik modul tidak pernah terpanggil | `WorkflowApprovalActionService.cs` baris 87–134, 230–238, 314 |
| `HRD-TF-083` | PIN pada Setujui/Tolak kotak V2 tidak diverifikasi ke PIN tersimpan mana pun. Isian apa saja diterima, lalu di-hash bersama id pegawai, tahap, aksi, dan tanggal ke log aksi. PIN tidak pernah diputuskan di decision log; ia hanya muncul di kontrak API bagian 30.2 | `ComputeSignatureHash` di `WorkflowApprovalActionService.cs` |
| `HRD-TF-084` | Worker eskalasi SLA (`WorkflowSlaEscalationWorker` → `WorkflowSlaEnforcementService`) hanya menangani penugasan `Pending` dan memindahkan `ApproverEmployeeId` ke atasan. Penugasan `WorkflowService` tidak pernah dieskalasi, walaupun `DueAt` sudah dihitung engine dari `EscalationAfterHours` | `WorkflowSlaEnforcementService.cs` baris 63–70; `WorkflowService.cs` baris 1911–1932 |
| `HRD-TF-085` | Delegasi (Plh) di kedua engine memakai tabel yang sama `TrxApprovalDelegation`, tetapi dengan kunci berbeda: engine memakai `DelegatorUserId`/`DelegateUserId` (layar `/api/v1/corporate/human-resource/approval-delegations`), kotak V2 memakai `PrincipalEmployeeId`/`DelegateEmployeeId` (layar `/api/v1/hrd/workflow/delegations`) | `ApprovalDelegationService.cs`; `ApprovalDelegationV2Service.cs`; `TrxApprovalDelegation.cs` |
| `HRD-TF-086` | Kotak masuk lama (`ApprovalInboxController` → `WorkflowService`) menampilkan dan memutuskan permohonan modul dengan benar sejak perbaikan frontend `FE-HRD-393`; Tolak memakai alasan berkode dari detail penugasan | Laporan `FE-HRD-393` dan `FE-HRD-340` |
| `HRD-TF-087` | Per 20 November 2026 devYoga hanya punya satu penugasan aktif (SPPD `0009`, engine `WorkflowService`); tidak ada tiket engine V2 lama yang terbuka | Kueri baca-saja `TrxWorkflowApproverAssignment` |

Catatan: asumsi `HRD-ASM-67` (bagian 50.3) sudah menyatakan engine workflow sebagai orkestrator sentral tunggal yang memicu layanan domain. Dua engine yang berjalan saat ini menyimpang dari asumsi itu; keputusan di bawah mengembalikannya.

### 56.3 Pertanyaan dan Pilihan Pengguna

| Pertanyaan | Pilihan disajikan | Pilihan pengguna | Menjadi |
| --- | --- | --- | --- |
| `HRD-Q-223` Arah penyatuan | A. Kotak V2 menjadi tampilan atas `WorkflowService` **(Direkomendasikan)**; B. Kotak V2 membaca dua engine, aksi dirutekan per asal; C. Pensiunkan kotak V2 | **A** | `HRD-DEC-229` |
| `HRD-Q-224` PIN tanda tangan | A. Hapus PIN **(Direkomendasikan)**; B. PIN sungguhan di semua pintu; C. PIN kosmetik dipertahankan | **A** | `HRD-DEC-230` |
| `HRD-Q-225` Kotak masuk lama | A. Pensiunkan setelah kotak V2 terbukti **(Direkomendasikan)**; B. Pertahankan keduanya; C. Pensiunkan segera | **A** | `HRD-DEC-231` |
| `HRD-Q-226` Eskalasi SLA | A. Atasan satu tingkat ditambahkan sebagai penyetuju **(Direkomendasikan)**; B. Penyetuju diganti; C. Notifikasi saja | **A** | `HRD-DEC-232` |
| `HRD-Q-227` Persetujuan massal | A. Hanya jenis bertanda "boleh massal" **(Direkomendasikan)**; B. Semua jenis bila hijau; C. Matikan dulu | **A** | `HRD-DEC-233` |
| `HRD-Q-228` Pelaksana Harian | A. Satu registri, satu layar **(Direkomendasikan)**; B. Dua layar tetap | **A** | `HRD-DEC-234` |
| `HRD-Q-229` Kirim ulang revisi | A. Arahkan ke layar modul **(Direkomendasikan)**; B. Kirim ulang generik lewat engine | **A** | `HRD-DEC-235` |
| `HRD-Q-230` Tiket engine lama saat rilis | A. Cek pra-rilis, tahan bila ada **(Direkomendasikan)**; B. Batalkan otomatis dan beri tahu; C. Migrasikan ke engine | **A** | `HRD-DEC-236` |

### 56.4 Keputusan yang Dikunci (`HRD-DEC-229` s.d. `HRD-DEC-236`)

Semua keputusan: Type `Decision`, Owner pengguna (`HRD-DEC-015`), Status `approved`, Approved by/at pengguna — 20 November 2026.

#### `HRD-DEC-229` — Kotak Masuk Terpadu V2 Menjadi Tampilan atas Engine `WorkflowService`

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-223` |
| Evidence | `HRD-TF-080` s.d. `HRD-TF-082`; `HRD-ASM-67` |
| Ringkasan | Hanya ada satu sumber status persetujuan: engine `WorkflowService`. Antrean, ringkasan, dan detail Kotak Masuk Terpadu V2 membaca penugasan engine yang masih menunggu keputusan pengguna login: penugasan aktif yang `AssignedApproverUserId`-nya pengguna itu, atau yang didelegasikan kepadanya (`HRD-DEC-234`). Setujui, Tolak, dan Kembalikan dari kotak V2 diteruskan ke `WorkflowService` (approve, reject dengan alasan berkode, request-revision), sehingga penangan modul selalu berjalan. Engine aksi V2 lama (`WorkflowApprovalActionService` dan pembuat instance generiknya) berhenti dipakai untuk aksi |
| Contoh | Kepala Ruang membuka menu Kotak Masuk Persetujuan Terpadu dan melihat SPPD perawat Sari bersama cuti dan lembur stafnya. Ia menekan Setujui pada SPPD; engine menutup tahap, dan penangan SPPD mengubah status SPPD menjadi Disetujui serta mencatat presensi Dinas Luar. Hasilnya sama persis dengan menyetujui dari kotak masuk lama |
| Implikasi Arsitektur | 1. Kueri antrean, ringkasan, dan detail V2 diganti ke penugasan engine (status aktif engine, `AssignedApproverUserId`, delegasi aktif).<br>2. Endpoint aksi V2 meneruskan ke `WorkflowService`; tanggapan dan galatnya mengikuti engine, termasuk `RejectionReasonId` wajib (`HRD-DEC-186`).<br>3. Kontrak API bagian 30 direvisi: identitas aksi (penugasan, bukan hanya tahap), isi permintaan Tolak (alasan berkode), dan penghapusan PIN.<br>4. `POST /api/v1/hrd/workflow/instances` (pembuat instance generik V2) tidak lagi dipakai untuk membuat permohonan; nasibnya ditetapkan saat desain |

#### `HRD-DEC-230` — PIN Tanda Tangan Dihapus dari Aksi Persetujuan

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-224` |
| Evidence | `HRD-TF-083` |
| Ringkasan | Setujui dan Tolak tidak lagi meminta PIN di layar mana pun. Pelaku dan waktu aksi tetap dicatat engine dari sesi login yang sah, sehingga akuntabilitas tetap terjaga. Bila kelak dibutuhkan tanda tangan elektronik sungguhan (PIN tersimpan, verifikasi, reset), itu dibuat sebagai amandemen tersendiri |
| Contoh | Kepala Ruang menekan Setujui pada cuti tahunan staf. Tidak ada isian PIN; jejak aksi mencatat "Disetujui oleh Ns. Rina, 20 Nov 2026 09.14" |
| Implikasi Arsitektur | 1. Ruas `pinSignature` keluar dari kontrak permintaan aksi V2.<br>2. Isian PIN dihapus dari modal Setujui, Tolak, dan Setujui Massal.<br>3. Hash tanda tangan pada log aksi lama tetap disimpan apa adanya (data historis) |

#### `HRD-DEC-231` — Kotak Masuk Lama Dipensiunkan sesudah Kotak V2 Terbukti

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-225` |
| Evidence | `HRD-TF-086` |
| Ringkasan | Kotak masuk lama `/hr/workflow/approval-inbox` tetap berjalan sampai uji ujung-ke-ujung kotak V2 lulus untuk SPPD dan sekurang-kurangnya satu modul lain. Sesudah itu rute lama diarahkan ke kotak V2 dan dihapus dari menu; endpoint `approval-inbox` backend tetap ada sampai tidak ada pemanggil |
| Contoh | Selama masa transisi atasan boleh memakai kedua kotak; sesudah uji lulus, membuka alamat lama langsung membawa atasan ke Kotak Masuk Persetujuan Terpadu |
| Implikasi Arsitektur | 1. Task frontend pengalihan rute dan menu, bergantung pada uji ujung-ke-ujung kotak V2.<br>2. Keputusan menghapus endpoint backend lama ditunda sampai pemanggilnya nol |

#### `HRD-DEC-232` — Eskalasi SLA Menambahkan Atasan Satu Tingkat sebagai Penyetuju

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-226` |
| Evidence | `HRD-TF-084`; `HRD-DEC-185` |
| Ringkasan | Penugasan engine yang melewati batas waktu (`DueAt`) dieskalasi: atasan satu tingkat dari penyetuju ditambahkan sebagai penyetuju pada tahap yang sama, dan keduanya diberi notifikasi. Penyetuju awal tetap boleh memutuskan; siapa pun yang memutuskan lebih dulu menutup tahap. Tidak ada persetujuan otomatis (`HRD-DEC-185`). Eskalasi satu tahap hanya terjadi sekali per tingkat |
| Contoh | Cuti tahunan perawat menunggu Kepala Ruang lebih dari 48 jam. Kepala Instalasi ditambahkan sebagai penyetuju dan menerima notifikasi; Kepala Ruang yang kembali dari libur masih dapat menyetujuinya sendiri |
| Implikasi Arsitektur | 1. Worker eskalasi membaca penugasan engine, bukan penugasan `Pending` engine lama.<br>2. Penambahan penugasan atasan dicatat sebagai aksi sistem di jejak workflow.<br>3. Bila atasan satu tingkat tidak ditemukan, tiket tidak diubah dan Admin HR diberi notifikasi (`HRD-ASM-88`) |

#### `HRD-DEC-233` — Persetujuan Massal Hanya untuk Jenis Bertanda "Boleh Massal"

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-227` |
| Evidence | `HRD-DEC-187` |
| Ringkasan | Persetujuan massal hanya menerima permohonan yang jenisnya ditandai "boleh massal" oleh Admin HR di Master Workflow, dan indikator risikonya hijau (`HRD-DEC-187`). SPPD bawaan **tidak** boleh massal karena menyangkut anggaran, presensi, dan gembok roster. Setiap butir diputuskan lewat `WorkflowService` satu per satu; butir yang tidak memenuhi syarat atau gagal dilewati dan dilaporkan pada ringkasan hasil |
| Contoh | Kepala Ruang mencentang 12 lembur rutin dan 1 SPPD lalu menekan Setujui Massal. Kedua belas lembur disetujui; SPPD dilewati dengan keterangan "Jenis ini harus disetujui satu per satu" |
| Implikasi Arsitektur | 1. Penanda "boleh massal" per definisi atau jenis permohonan di Master Workflow.<br>2. Persetujuan massal memanggil engine per butir dengan hasil parsial (`HRD-ASM-70`) |

#### `HRD-DEC-234` — Satu Registri dan Satu Layar Pelaksana Harian (Plh)

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-228` |
| Evidence | `HRD-TF-085`; `HRD-DEC-184` |
| Ringkasan | Plh didaftarkan dari layar Delegasi pada Kotak Masuk Terpadu. Setiap delegasi menyimpan kedua kunci (akun dan pegawai) dan berlaku untuk semua penugasan engine. Delegasi yang sudah ada dilengkapi kuncinya. Layar delegasi lama ikut dipensiunkan bersama kotak masuk lama (`HRD-DEC-231`) |
| Contoh | Kepala Ruang yang cuti 3 hari mendaftarkan Wakil Karu sebagai Plh. Selama 3 hari itu SPPD, cuti, dan lembur staf muncul di kotak Wakil Karu bertanda "Plh Kepala Ruang", dan Wakil Karu dapat memutuskannya |
| Implikasi Arsitektur | 1. Registri delegasi dibaca engine dengan kunci akun; layar V2 mengisi kunci akun dan pegawai.<br>2. Pelengkapan kunci untuk delegasi lama (perubahan data; butuh izin eksekusi terpisah) |

#### `HRD-DEC-235` — Kirim Ulang Revisi Dilakukan dari Layar Modul

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-229` |
| Evidence | `HRD-TF-081`, `HRD-TF-082` |
| Ringkasan | Permohonan yang dikembalikan untuk revisi diperbaiki dan diajukan ulang dari layar modul pemilik data (SPPD, Cuti, dan seterusnya), yang memanggil engine. Layar ESS "Permohonan Saya" tetap menampilkan permohonan engine beserta statusnya, tetapi tombol kirim ulang generik diganti tautan ke layar modul |
| Contoh | SPPD Sari dikembalikan karena hotel terlalu mahal. Di "Permohonan Saya", Sari menekan "Perbaiki di Formulir SPPD", mengganti hotel, lalu menekan Ajukan; workflow yang sama berlanjut |
| Implikasi Arsitektur | 1. ESS membaca instance engine.<br>2. Peta jenis permohonan ke rute layar modul.<br>3. Endpoint kirim ulang generik V2 tidak lagi dipakai untuk permohonan engine |

#### `HRD-DEC-236` — Tiket Engine Lama: Pemeriksaan Pra-Rilis, Rilis Ditahan bila Ada

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-230` |
| Evidence | `HRD-TF-087` |
| Ringkasan | Sebelum penyatuan dirilis ke sebuah lingkungan, dijalankan pemeriksaan tiket engine V2 lama yang masih terbuka. Bila ada, rilis ditahan sampai tiket itu diputuskan lewat jalur lama atau pemiliknya memutuskan perlakuannya. Tidak ada migrasi data |
| Contoh | Pemeriksaan di produksi menemukan 2 tiket engine lama yang masih menunggu; tim menunda rilis satu hari sampai kedua tiket diputuskan, lalu merilis |
| Implikasi Arsitektur | 1. Kueri pemeriksaan pra-rilis (baca-saja) masuk ke langkah rilis.<br>2. Fail-closed: hasil tidak nol berarti rilis tertahan |

### 56.5 Asumsi Rekayasa

| ID Asumsi | Isi Asumsi | Dasar / Rasional | Konsekuensi bila Salah |
| --- | --- | --- | --- |
| `HRD-ASM-88` | "Atasan satu tingkat" pada eskalasi ditentukan dari atasan langsung penyetuju di data organisasi (`WfpManagerAssignment` aktif); bila tidak ada, tiket tidak diubah dan Admin HR diberi notifikasi | Sumber atasan yang sama dengan penentuan penyetuju "Atasan Langsung" | Bila rumah sakit memakai hierarki lain untuk eskalasi, penyetuju tambahan bisa salah orang |
| `HRD-ASM-89` | "Modul lain" pada bukti `HRD-DEC-231` adalah Cuti (volume tertinggi, sudah memakai engine) | Mewakili permohonan non-anggaran | Bila Cuti tidak punya data uji, modul pengganti dipilih saat verifikasi |
| `HRD-ASM-90` | Penanda "boleh massal" bawaan: aktif untuk lembur rutin dan cuti tahunan (contoh di `HRD-DEC-187`), nonaktif untuk jenis lain termasuk SPPD, sampai Admin HR mengubahnya | Mengikuti contoh keputusan bagian 50 | Atasan perlu menyetujui satu per satu sampai Admin HR menandai jenis lain |

### 56.6 Di luar scope — untuk modul lain

| Hal | Alasan | Pemilik |
| --- | --- | --- |
| Kotak masuk Procurement | Memakai engine yang sama; layar dan aturan milik Procurement | Modul Procurement |
| Isi master alasan penolakan per jenis (devYoga hanya `UJI_376_TOLAK` untuk SPPD) | Data konfigurasi | Admin HR / admin workflow |

### 56.7 Penutup Pass

* **Keputusan baru:** `HRD-DEC-229` s.d. `HRD-DEC-236` (semua `approved`). Fakta source baru: `HRD-TF-080` s.d. `HRD-TF-087`. Asumsi baru: `HRD-ASM-88` s.d. `HRD-ASM-90`.
* **Pertanyaan terbuka:** tidak ada yang memblokir desain.
* **Acceptance criteria yang sudah dapat diuji:**
  1. SPPD, cuti, dan lembur yang menunggu atasan tampil di Kotak Masuk Terpadu V2 atasan tersebut (dan Plh-nya), dengan angka ringkasan yang sama dengan isi antrean.
  2. Setujui/Tolak/Kembalikan dari kotak V2 mengubah status permohonan di modulnya sama persis dengan aksi dari kotak lama; Tolak mewajibkan alasan berkode.
  3. Tidak ada isian PIN di layar persetujuan mana pun.
  4. Persetujuan massal menolak SPPD dan jenis yang tidak bertanda, dengan ringkasan butir yang dilewati.
  5. Penugasan yang lewat `DueAt` menambahkan atasan satu tingkat tanpa menghapus penyetuju awal, tanpa persetujuan otomatis.
  6. Plh yang didaftarkan di layar Delegasi V2 dapat memutuskan permohonan engine.
  7. "Permohonan Saya" menampilkan permohonan engine dan mengarahkan revisi ke layar modul.
  8. Rilis tertahan bila pemeriksaan pra-rilis menemukan tiket engine lama yang terbuka.
  9. Kotak masuk lama dialihkan ke kotak V2 hanya sesudah kriteria 1–2 lulus untuk SPPD dan Cuti.
* **Untuk pass blueprint:** header revisi decision log dan hash `00-interview-decisions.md` di `blueprint-manifest.md` perlu disegarkan (revisi `40`). Kontrak API bagian 30 (antrean, aksi, PIN, kirim ulang, delegasi), state transition, integration contract (aksi kotak V2 → engine), permission matrix, dan desain frontend kotak V2/ESS/delegasi perlu diamandemen sebelum task delivery dibuat.
* **Langkah berikutnya:** `/design-business-module` — amandemen kontrak dan desain slice `S-A7-V2` atas dasar kedelapan keputusan ini, lalu `/plan-module-delivery` untuk task backend dan frontend.

---

## 57. Amendment Pass — Paket B Penyesuaian Menu SDM: Lima Entry Point

> **Penomoran ulang saat merge, 23 November 2026.** Bagian ini semula bernomor 56 (revisi decision log `40`–`42`) dengan `HRD-DEC-229`–`239`, `HRD-TF-080`–`083`, `HRD-ASM-88`–`95`, `HRD-Q-223`–`226`, dan kontrak `v29`. Nomor-nomor itu sudah dipakai amandemen `S-A7-V2` (bagian 56) yang lebih dulu masuk `QuilvianIntegrationBackend` (PR #367), sehingga bagian ini digeser menjadi `HRD-DEC-237`–`247`, `HRD-TF-088`–`091`, `HRD-ASM-91`–`98`, `HRD-Q-231`–`234`, kontrak `v30`, dan revisi `41`–`43`. Isi keputusan tidak berubah.

Tanggal Wawancara: 22 November 2026
Mode pass: **Amendment pass** atas planning `docs/PLANNING_PENYESUAIAN_MENU_SDM_BERDASARKAN_ANALISIS_BISNIS.md` bagian 13 (keputusan yang masih diperlukan untuk Paket B). Revisi decision log: `41`. Bagian sebelumnya tidak diubah.
Status Scope: **APPROVED** (`HRD-DEC-237`). Keputusan per entry point `HRD-DEC-238` s.d. `HRD-DEC-243` **APPROVED** (lihat 57.4).
Bentuk blueprint: tetap `SINGLE` (sudah tercatat pada planning; Paket B adalah amandemen navigasi di dalam blueprint `HRD-BP-001`, bukan modul baru). Tidak ditanyakan ulang.
Keputusan lama yang dipakai tanpa ditanyakan ulang: `HRD-DEC-076` (Seleksi Administrasi), `HRD-DEC-077` (wawancara HR dan uji klinis/teknis sebagai dua penilaian terpisah), `HRD-DEC-170` s.d. `HRD-DEC-175` (disiplin, SP, *Just Culture*, whistleblower, skorsing, arsip riwayat).
Capability map: berpotensi basi. Audit terakhir memakai BE `a437ae42`/`26066c76` dan FE `6a5658269`; source saat wawancara BE `b164edc1`, FE `573b7429c`. Fakta 57.2 diperiksa langsung pada SHA saat wawancara. Impact scan `trace-existing-capabilities` direkomendasikan sesudah pass ini.

### 57.1 Batas Ruang Lingkup (dikonfirmasi pengguna 22 November 2026)

* **Di dalam scope:**
  1. Dashboard SDM: definisi angka ringkasan dan siapa yang melihatnya.
  2. Entry point Seleksi Administrasi (bentuk worklist atau filter/tab).
  3. Entry point Tes/Wawancara (bentuk worklist atau filter/tab).
  4. Bentuk Riwayat Penyelesaian kasus pembinaan/disiplin.
  5. Tindak Disiplin: entry point (daftar global atau hanya profil pegawai), akses data disiplin yang sensitif, dan penyelesaian konflik kontrak frontend/backend.
* **Di luar scope:**
  1. Aturan internal disiplin, SP, skorsing, dan whistleblower — sudah dikunci `HRD-DEC-170` s.d. `HRD-DEC-175`; disentuh hanya sebagai sumber data entry point.
  2. Aturan seleksi dan penilaian rekrutmen — sudah dikunci `HRD-DEC-076` dan `HRD-DEC-077`.
  3. Verifikasi Paket A (live browser dan permission runtime) — jalur `live-browser-testing` terpisah.

#### `HRD-DEC-237` — Paket B mencakup lima entry point, termasuk Tindak Disiplin

| Field | Isi |
| --- | --- |
| Type | Decision (scope) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (jawaban "B") |
| Evidence | `MODULE-STATUS.md` 9.2 (Paket B `DEFERRED`, Tindak Disiplin `CONFLICT`); `blueprint-manifest.md` `not_covered` |
| Ringkasan | Paket B tidak hanya menutup empat entry point (Dashboard SDM, Seleksi Administrasi, Tes/Wawancara, Riwayat Penyelesaian), tetapi juga Tindak Disiplin: bentuk entry point, akses data sensitif, dan konflik kontrak frontend/backend diputuskan dalam pass yang sama |
| Konsekuensi | Cakupan lebih besar; keputusan Tindak Disiplin memerlukan fakta source tambahan (57.2) dan impact scan sebelum desain ditutup |

### 57.2 Fakta source yang dipakai (tanpa ditanyakan)

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-088` | Backend punya alur disiplin global sesuai `HRD-DEC-170` s.d. `HRD-DEC-173` di `api/v1/hrd/disciplinary`: laporan insiden, investigasi/BAP, sanksi (daftar global `GET sanctions` dan per pegawai `GET sanctions/employee/{employeeId}`), banding, serta skorsing. Hak akses resource `EmployeeDisciplinary` (`ViewIncidents`, `ViewSanctions`, `IssueSanction`, `ManageSuspension`, dst.) | BE `b164edc1`: `EmployeeRelationManagement/Controllers/EmployeeDisciplinaryController.cs` baris 23–299 |
| `HRD-TF-089` | Backend juga punya catatan tindakan disiplin per profil pegawai di `api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/disciplinary-actions` (daftar, ringkasan, detail, buat, ubah, ubah status, acknowledge) dengan resource hak akses terpisah `WorkforceDisciplinaryAction`. Tidak ada daftar lintas pegawai | BE `b164edc1`: `WfpDisciplinaryActionController.cs` baris 18–341 |
| `HRD-TF-090` | Halaman frontend `/hr/employee-relations/disciplinary-actions` memanggil `/v1/hr/workforce-profile/disciplinary-actions`, alamat yang tidak ada di backend | FE `573b7429c`: `lib/services/hr/employee-relations-service.js` baris 6; `components/view/hr/employee-relations/disciplinary-action-view.jsx` baris 20, 39 |
| `HRD-TF-091` | Frontend sudah punya layar alur global yang memakai `/v1/hrd/disciplinary`: Insiden, Sanksi, dan Skorsing di `/hrd/relations/*` dan `/corporate/hrd/relations/*` | FE `573b7429c`: `lib/services/hr/employee-relation-service.js` baris 7; `app/(dashboard)/hrd/relations/{incidents,sanctions,suspensions}/page.jsx` |

### 57.3 Pertentangan

| ID | Pertentangan | Status |
| --- | --- | --- |
| `HRD-CF-07` | Data disiplin tersimpan di dua tempat dengan hak akses berbeda: sanksi alur global (`EmployeeDisciplinary`, `HRD-TF-088`) dan tindakan disiplin per profil (`WorkforceDisciplinaryAction`, `HRD-TF-089`). Menu Tindak Disiplin harus menunjuk satu sumber yang sah agar riwayat SP tidak terbelah | `RESOLVED` — ditutup `HRD-DEC-238`; perlakuan data lama tersisa di `HRD-Q-231` |

### 57.4 Keputusan yang Dikunci (`HRD-DEC-238` s.d. `HRD-DEC-243`)

Pengguna menjawab Pertanyaan 2 dan seluruh pertanyaan sisanya dengan "semua pertanyaan dijawab dengan rekomendasi" (22 November 2026). Setiap keputusan di bawah adalah opsi rekomendasi pada pertanyaannya dan dicatat `approved` oleh pemilik produk (`HRD-DEC-015`).

#### `HRD-DEC-238` — Menu Tindak Disiplin menunjuk alur disiplin resmi; catatan disiplin profil hanya dibaca

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CF-07` (pada tingkat keputusan; perlakuan data lama lihat `HRD-Q-231`) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (opsi A, Pertanyaan 2) |
| Evidence | `HRD-TF-088` s.d. `HRD-TF-091`; `HRD-DEC-170`, `HRD-DEC-171`, `HRD-DEC-172` |
| Ringkasan | 1. Menu **Tindak Disiplin** membuka daftar sanksi seluruh pegawai dari alur resmi (`api/v1/hrd/disciplinary`), memakai layar Sanksi yang sudah ada. Insiden dan Skorsing tetap satu grup.<br>2. Halaman `/hr/employee-relations/disciplinary-actions` yang memanggil alamat tidak ada **dipensiunkan**; item sidebar diarahkan ke layar Sanksi.<br>3. Tab disiplin di profil pegawai (Employee 360) menampilkan sanksi dari alur resmi. Catatan disiplin profil lama (`WorkforceDisciplinaryAction`) tetap terlihat sebagai riwayat **baca-saja** dan tidak dipakai menerbitkan sanksi baru.<br>4. Daftar global hanya untuk pemegang hak `EmployeeDisciplinary.ViewSanctions` (HR Relations dan Manajer SDM). Atasan dan pegawai tidak melihat daftar global. Kasus whistleblower tetap terpisah sesuai `HRD-DEC-172` |
| Contoh | SP 1 Budi terbit 3 Desember 2026 lewat alur resmi. Sari (HR Relations) membuka Tindak Disiplin dan melihat SP 1 Budi aktif sampai 3 Juni 2027, sehingga pelanggaran berikutnya naik ke SP 2. Teguran lama di catatan profil Budi tetap terlihat di tab profil sebagai riwayat |
| Implikasi Arsitektur | 1. Satu sumber kebenaran sanksi: `TrxDisciplinarySanction`.<br>2. Tab Employee 360 membaca `GET sanctions/employee/{employeeId}`; endpoint tulis `WorkforceDisciplinaryAction` tidak dipakai layar baru.<br>3. Tidak ada endpoint daftar global baru untuk catatan profil |

#### `HRD-DEC-239` — Istilah BA tampil sebagai label menu yang menunjuk layar pemilik yang sudah ada

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Planning bagian 13 butir 1 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Ringkasan | Label BA Paket B (Dashboard SDM, Seleksi Administrasi, Tes/Wawancara, Riwayat Penyelesaian, Tindak Disiplin) tampil **persis** sebagai item menu agar petugas mengenali istilahnya. Setiap item menunjuk layar pemilik yang sudah ada (bila perlu dengan filter bawaan), bukan halaman tiruan atau parent kedua. Item tanpa layar yang siap tidak dipublikasikan dan tidak diarahkan ke placeholder (planning bagian 9 butir 10) |
| Implikasi Arsitektur | Perubahan `menu-items.jsx` dan filter bawaan lewat parameter alamat; tanpa duplikasi workflow |

#### `HRD-DEC-240` — Seleksi Administrasi adalah Bank Pelamar dengan filter bawaan tahap penapisan

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Planning bagian 13 butir 2 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `superseded` oleh `HRD-DEC-244` (22 November 2026) — bentuk "Bank Pelamar berfilter" diganti daftar penapisan per lamaran; aturan `HRD-DEC-076` tidak berubah |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | `HRD-DEC-076`; route existing `/hr/recruitment/candidates` |
| Ringkasan | Menu **Seleksi Administrasi** membuka Bank Pelamar dengan filter bawaan "menunggu penapisan berkas". Recruiter memeriksa berkas lalu menandai Lolos Administrasi atau Gugur Administrasi. Pelamar klinis tanpa STR atau dengan STR kedaluwarsa tampil sudah **Gugur Administrasi** otomatis (`HRD-DEC-076` butir 3); pelamar dengan surat keterangan proses perpanjangan STR tampil "perlu verifikasi manual" (`HRD-DEC-076` butir 4). Tidak ada halaman worklist baru |
| Contoh | 25 November 2026, Dodi (Recruiter) membuka Seleksi Administrasi dan melihat 14 pelamar perawat menunggu penapisan; 3 sudah gugur otomatis karena STR habis; 1 perlu verifikasi surat perpanjangan |
| Implikasi Arsitektur | Filter tahap pada daftar kandidat; ketersediaan filter backend dipastikan impact scan (`HRD-Q-233`) |

#### `HRD-DEC-241` — Tes/Wawancara adalah satu daftar gabungan dengan dua jalur penilaian terpisah

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Planning bagian 13 butir 3 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | `HRD-DEC-077`; route detail existing `/hr/recruitment/evaluations/hr/[id]` dan `/hr/recruitment/evaluations/clinical/[id]` |
| Ringkasan | Menu **Tes/Wawancara** membuka satu halaman daftar evaluasi kandidat yang dipisah menjadi jalur **Wawancara HR** dan **Uji Klinis/Teknis**. Setiap baris membuka formulir detail yang sudah ada. HR melihat kedua jalur; Kepala Unit/Asesor hanya melihat uji klinis/teknis yang ditugaskan kepadanya. Veto klinis tetap mutlak (`HRD-DEC-077` butir 3–4) dan ditampilkan sebagai status "Gagal Asesmen" |
| Contoh | Rina (HR) melihat 6 wawancara HR terjadwal dan 4 uji klinis menunggu nilai. Sari (Kepala Ruang ICU) hanya melihat 2 uji klinis kandidat perawat ICU yang ditugaskan kepadanya |
| Implikasi Arsitektur | Satu halaman daftar baru di atas data evaluasi existing; nama route dan bentuk pemisah jalur (tab atau filter) `DEV_DISCRETION`; endpoint daftar dan cakupan per penilai dipastikan impact scan (`HRD-Q-233`) |

#### `HRD-DEC-242` — Riwayat Penyelesaian adalah filter "Selesai" pada layar Sanksi alur resmi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Planning bagian 13 butir 6 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | `HRD-DEC-170` (SP kedaluwarsa 6 bulan, arsip permanen); `HRD-DEC-238` |
| Ringkasan | Menu **Riwayat Penyelesaian** membuka layar Sanksi dengan filter bawaan **Selesai**. "Selesai" berarti salah satu dari: (1) sanksi melewati masa berlaku 6 bulan (`Expired`); (2) sanksi dicabut lewat banding; (3) insiden ditutup tanpa sanksi (dialihkan ke pembinaan atau konseling sesuai *Just Culture*). Data baca-saja dan diarsip permanen. Akses sama dengan `HRD-DEC-238` butir 4. Tidak ada daftar kasus kedua |
| Contoh | 10 Juni 2027, Sari membuka Riwayat Penyelesaian dan menemukan SP 1 Budi berstatus Selesai (kedaluwarsa 3 Juni 2027), lengkap dengan BAP-nya |
| Implikasi Arsitektur | Filter status pada daftar sanksi/insiden existing; definisi "Selesai" dipetakan ke status backend saat desain |

#### `HRD-DEC-243` — Dashboard SDM: satu halaman lima panel untuk HR, angka dihitung backend dan dapat ditelusuri sampai nama

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | Planning bagian 13 butir 4 dan 5 |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | Planning 5.1; `HRD-DEC-146` (STR seumur hidup, SIP H-90), `HRD-DEC-151` (SPK/RKK H-90), `HRD-DEC-158` (sertifikat wajib), `HRD-DEC-208` (pola dashboard yang dapat ditelusuri) |
| Ringkasan | Satu halaman **Dashboard SDM** untuk Manajer SDM dan Admin HRD, cakupan seluruh rumah sakit, berisi lima panel:<br>1. **Ringkasan Data Pegawai** — total pegawai aktif, pegawai baru, dan pegawai keluar bulan berjalan.<br>2. **Distribusi Profesi** — jumlah pegawai aktif per profesi master.<br>3. **Pegawai Aktif/Nonaktif** — memakai status kepegawaian backend, bukan label frontend; pegawai yang sedang skorsing tetap dihitung aktif (masih terikat hubungan kerja, `HRD-DEC-173`).<br>4. **Kontrak Berakhir** — PKWT yang berakhir dalam 90 hari, dikelompokkan ≤30, 31–60, dan 61–90 hari.<br>5. **Dokumen Kedaluwarsa** — hanya dokumen bermasa berlaku yang berakibat pada izin kerja: SIP, SPK/RKK, sertifikat pelatihan wajib, dan STR yang tidak seumur hidup. KTP dan dokumen personal lain tidak dihitung. Kelompok: Sudah kedaluwarsa, ≤30, 31–60, dan 61–90 hari (selaras horizon H-90 keputusan kredensial).<br>Setiap angka dapat diklik untuk melihat daftar nama. Angka dihitung backend saat halaman dibuka, bukan di browser. Dashboard tidak memuat gaji, data disiplin, atau data kesehatan |
| Contoh | 20 Desember 2026, Rina membuka Dashboard SDM: 326 pegawai aktif, 12 kontrak berakhir (4 di antaranya ≤30 hari), 8 dokumen kedaluwarsa (2 SIP sudah habis). Rina mengklik "2 SIP sudah habis" dan langsung melihat nama dr. Dodi dan perawat Sari |
| Implikasi Arsitektur | Endpoint agregat ringkasan HR baru atau reuse bila sudah ada (`HRD-Q-232`); permission baca dashboard tersendiri; route halaman `DEV_DISCRETION` (planning menyarankan `/hr/dashboard`) |

### 57.5 Default yang ditetapkan tanpa ditanyakan (`Assumption`)

| ID | Asumsi | Dasar | Status |
| --- | --- | --- | --- |
| `HRD-ASM-91` | Dashboard SDM rilis pertama hanya untuk HR tingkat rumah sakit; Kepala Unit memakai dashboard unit yang sudah ada (mis. Dashboard Kehadiran `HRD-DEC-208`) | Prinsip sederhana; lazim di rumah sakit umum swasta sekelas RS MMC | `approved` (ikut rekomendasi) |
| `HRD-ASM-92` | Angka dashboard dihitung saat dibuka, tanpa snapshot harian | Pola `HRD-DEC-208` | `approved` |
| `HRD-ASM-93` | Pegawai yang sedang skorsing dihitung aktif pada dashboard | `HRD-DEC-173` (upah tetap dibayar penuh) | `approved` |
| `HRD-ASM-94` | Atasan langsung tidak mendapat akses daftar disiplin global; akses atasan ke sanksi bawahan memerlukan keputusan terpisah | Privasi data disiplin; `HRD-DEC-172` | `approved` |
| `HRD-ASM-95` | Halaman lama Tindak Disiplin dipensiunkan, bukan diperbaiki | `HRD-DEC-238` | `approved` |

### 57.6 Pertanyaan terbuka (dijawab impact scan, bukan pengguna)

| ID | Pertanyaan | Owner | Memblokir |
| --- | --- | --- | --- |
| `HRD-Q-231` | Apakah ada data pada `WorkforceDisciplinaryAction`? Bila ada, apakah cukup ditampilkan baca-saja atau perlu dipetakan ke alur resmi agar kenaikan SP tidak terlewat? | `trace-existing-capabilities`, lalu pengguna | `IMPLEMENTATION` tab Employee 360 |
| `HRD-Q-232` | Endpoint agregat apa yang sudah ada untuk kelima panel Dashboard SDM (status pegawai, profesi, kontrak, SIP/SPK/sertifikat)? | `trace-existing-capabilities` | `DESIGN` kontrak dashboard |
| `HRD-Q-233` | Apakah daftar kandidat sudah mendukung filter tahap penapisan, dan apakah ada endpoint daftar evaluasi lintas kandidat dengan cakupan per penilai? | `trace-existing-capabilities` | `DESIGN` Seleksi Administrasi dan Tes/Wawancara |

### 57.7 Penutup Pass

* **Keputusan baru:** `HRD-DEC-237` s.d. `HRD-DEC-243` (semua `approved`). Fakta source `HRD-TF-088` s.d. `HRD-TF-091`. Pertentangan `HRD-CF-07` ditutup pada tingkat keputusan oleh `HRD-DEC-238`.
* **Bentuk blueprint:** tetap `SINGLE`.
* **Acceptance criteria yang sudah dapat diuji:**
  1. Menu Tindak Disiplin membuka daftar sanksi alur resmi; halaman lama tidak lagi dapat diakses dari sidebar; pengguna tanpa `ViewSanctions` tidak melihat item menu dan mendapat 403 dari API.
  2. Tab disiplin Employee 360 menampilkan sanksi alur resmi; catatan profil lama tampil baca-saja tanpa tombol buat atau ubah.
  3. Riwayat Penyelesaian hanya memuat sanksi kedaluwarsa, sanksi yang dicabut lewat banding, atau insiden yang ditutup tanpa sanksi.
  4. Seleksi Administrasi membuka Bank Pelamar terfilter tahap penapisan; pelamar klinis tanpa STR berlaku tampil Gugur Administrasi.
  5. Tes/Wawancara menampilkan dua jalur; asesor hanya melihat uji yang ditugaskan kepadanya; kandidat dengan veto klinis tampil Gagal Asesmen dan tidak dapat dibawa ke penawaran.
  6. Dashboard SDM menampilkan lima panel sesuai definisi 57.4; setiap angka dapat ditelusuri ke daftar nama; jumlahnya sama dengan hasil kueri backend; tidak ada gaji, disiplin, atau data kesehatan.
* **Di luar scope:** aturan disiplin dan rekrutmen (sudah dikunci), verifikasi Paket A, akses atasan ke sanksi bawahan (`HRD-ASM-94`).
* **Untuk pass blueprint:** hash `00-interview-decisions.md` dan `decision_revision` pada `blueprint-manifest.md` perlu disegarkan (revisi `40`); planning bagian 13 dapat ditandai tertutup oleh bagian 57.
* **Langkah berikutnya:** `trace-existing-capabilities` mode impact scan (BE `b164edc1`, FE `573b7429c`) untuk menjawab `HRD-Q-231` s.d. `HRD-Q-233`, lalu `design-business-module` untuk amandemen kontrak Paket B.

### 57.8 Closure Pass — Pertanyaan penutup impact scan capability map bagian 17 (22 November 2026)

Revisi decision log: `42`. Masukan: capability map revisi `1.5` bagian 17 (BE `b164edc1`, FE `573b7429c`), `HRD-CAP-92` s.d. `HRD-CAP-104`, pertanyaan penutup `HRD-CQ-05` s.d. `HRD-CQ-07`. Pengguna menjawab "jawab semua dengan rekomendasi"; ketiga keputusan di bawah adalah opsi rekomendasi dan dicatat `approved` oleh pemilik produk (`HRD-DEC-015`).

#### `HRD-DEC-244` — Seleksi Administrasi adalah daftar penapisan per lamaran (menggantikan bentuk `HRD-DEC-240`)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-05`; `HRD-Q-233` bagian Seleksi Administrasi |
| Supersedes | `HRD-DEC-240` (bentuk saja) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (opsi A) |
| Evidence | `HRD-CAP-102`; capability map 17.3 butir 1–2 |
| Ringkasan | Menu **Seleksi Administrasi** membuka daftar penapisan **per lamaran** dari semua lowongan, dengan filter bawaan status **Menunggu**. Recruiter dapat menyaring per lowongan, status (Menunggu, Lolos, Gugur), dan hasil cek STR, lalu membuka satu baris dan menandai Lolos atau Gugur lewat formulir penapisan yang sudah ada. Aturan `HRD-DEC-076` tetap berlaku: pelamar klinis tanpa STR berlaku gugur otomatis; surat proses perpanjangan STR diverifikasi manual. Status pelamar di Bank Pelamar tidak diubah artinya |
| Contoh | Sari melamar perawat ICU dan perawat IGD. Dodi melihat dua baris: lamaran ICU **Lolos**, lamaran IGD **Menunggu** karena sertifikat BTCLS belum diunggah |
| Implikasi Arsitektur | Reuse `GET recruitment/screenings` dan formulir penapisan existing; satu halaman daftar frontend baru (route `DEV_DISCRETION`); hak akses `CandidateScreening.Read` |

#### `HRD-DEC-245` — Panel Kontrak Berakhir mengikuti tahapan perpanjangan kontrak yang sudah berjalan (mengubah `HRD-DEC-243` panel 4)

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-06` |
| Mengubah | `HRD-DEC-243` panel 4 (kelompok 30/60/90 hari tidak dipakai); panel lain `HRD-DEC-243` tidak berubah |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | `HRD-CAP-98`; capability map 17.2 (`ExpiringSoonCount` 60 hari; `renewal-summary` H-60/H-14/H-7/menunggu keputusan/lewat) |
| Ringkasan | Dashboard SDM memakai definisi yang sama dengan layar Kontrak agar HR hanya melihat satu angka: **Kontrak Berakhir = kontrak berjalan yang berakhir dalam 60 hari**, dikelompokkan menurut tahapan perpanjangan yang sudah berjalan: **H-60** (pengingat), **H-14** (eskalasi), **H-7** (pemberitahuan), **Menunggu keputusan**, dan **Lewat jatuh tempo**. Setiap angka dapat diklik ke daftar nama |
| Contoh | 20 Desember 2026: Dashboard SDM dan layar Kontrak sama-sama menunjukkan 12 kontrak berakhir; 3 di antaranya sudah masuk H-14 dan perlu keputusan perpanjangan dari Rina |
| Implikasi Arsitektur | Agregat dashboard memakai ulang logika `HrdEmploymentContractService` (ringkasan dan renewal-summary), bukan hitungan baru |

#### `HRD-DEC-246` — Catatan disiplin profil lama: kueri baca-saja diizinkan, tanpa migrasi otomatis

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-CQ-07`; `HRD-Q-231` pada tingkat keputusan |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 22 November 2026 (rekomendasi) |
| Evidence | `HRD-CAP-94`; capability map 17.1 butir 2–3; preseden `HRD-CQ-04` (kueri baca-saja devYoga atas izin pengguna) |
| Ringkasan | 1. Agen **diizinkan** menjalankan kueri **baca-saja** di database lingkungan pengembangan untuk menghitung baris `WfpDisciplinaryAction` dan jenis `ActionType`-nya. Sesuai `CLAUDE.md`, eksekusi tetap meminta konfirmasi terpisah pada saat dijalankan; tidak ada penulisan data.<br>2. Apa pun hasilnya, **tidak ada migrasi otomatis** ke alur resmi. Catatan lama tampil baca-saja di tab Employee 360 sebagai riwayat (`HRD-DEC-238` butir 3).<br>3. Bila ada catatan berjenis SP/teguran dengan tanggal dalam 6 bulan terakhir, HR Relations memasukkannya ulang secara manual lewat alur resmi agar kenaikan SP tetap benar (`HRD-DEC-170`).<br>4. Tab disiplin Employee 360 hanya tampil bagi pemegang `EmployeeDisciplinary.ViewSanctions` (menegaskan `HRD-DEC-238` butir 4 untuk temuan `HRD-CAP-94`) |
| Contoh | Kueri menemukan 5 catatan lama; satu berupa SP 1 untuk Budi tertanggal 1 Oktober 2026. Sari menerbitkan ulang SP 1 itu lewat alur resmi dengan tanggal aslinya, sehingga masa berlakunya tetap sampai 1 April 2027 |
| Implikasi Arsitektur | Tanpa migration data; `HrdEmployee360Service` membaca sanksi alur resmi plus catatan lama sebagai riwayat; izin tab mengikuti `ViewSanctions` |

#### Asumsi tambahan

| ID | Asumsi | Dasar | Status |
| --- | --- | --- | --- |
| `HRD-ASM-96` | Evaluasi jenis `UserInterview` masuk jalur **Uji Klinis/Teknis** pada daftar Tes/Wawancara | Diterima `submit-clinical` (capability map 17.3 butir 3); `HRD-DEC-077` | `approved` |
| `HRD-ASM-97` | Filter "Selesai" pada Riwayat Penyelesaian boleh diwujudkan dengan filter multi-status di backend atau beberapa permintaan di frontend; pilihannya diserahkan ke desain | `HRD-CAP-95` | `approved` |
| `HRD-ASM-98` | Pembatasan asesor (`HRD-DEC-241`) mencakup baca **dan** kirim nilai: asesor hanya dapat mengirim nilai untuk evaluasi yang `EvaluatorUserId`-nya miliknya | `HRD-CAP-104`; `HRD-DEC-077` | `approved` |

#### Penutup closure pass

* **Keputusan baru:** `HRD-DEC-244` s.d. `HRD-DEC-246` (`approved`). `HRD-DEC-240` → `superseded`; `HRD-DEC-243` panel 4 diubah `HRD-DEC-245`.
* **Pertanyaan tertutup:** `HRD-Q-231` (tingkat keputusan; jumlah data menunggu kueri), `HRD-Q-232`, `HRD-Q-233`, `HRD-CQ-05` s.d. `HRD-CQ-07`.
* **Blocker desain:** tidak ada. Hasil kueri `HRD-DEC-246` butir 1 hanya menentukan beban input ulang manual HR, bukan desain.
* **Acceptance criteria tambahan:**
  1. Seleksi Administrasi menampilkan satu baris per lamaran dengan status Menunggu/Lolos/Gugur; pelamar dengan dua lamaran tampil dua baris.
  2. Angka Kontrak Berakhir di Dashboard SDM sama dengan layar Kontrak, dengan kelompok H-60/H-14/H-7/Menunggu keputusan/Lewat jatuh tempo.
  3. Tab disiplin Employee 360 tidak tampil bagi pengguna tanpa `ViewSanctions`; catatan lama tampil baca-saja.
  4. Asesor yang mengirim nilai untuk evaluasi milik penilai lain ditolak.
* **Langkah berikutnya:** `design-business-module` — amandemen arsitektur dan kontrak Paket B (bagian 57), lalu `plan-module-delivery`.

### 57.9 Pertanyaan yang lahir saat desain kontrak `v30` (22 November 2026)

| ID | Pertanyaan | Rekomendasi desain | Owner | Memblokir |
| --- | --- | --- | --- | --- |
| `HRD-Q-234` | Butir menu **Teguran** (Paket A) sudah membuka layar Sanksi, sedangkan `HRD-DEC-238` meminta **Tindak Disiplin** membuka layar yang sama; invariant Paket A melarang dua butir menuju alamat yang sama. Label mana yang dipakai? | Ganti label butir yang ada menjadi **Tindak Disiplin**; "Teguran" menjadi filter tingkat sanksi di dalam layar (diizinkan planning 5.11) | Pengguna (`HRD-DEC-015`) | Hanya `FR-PKB-20` (`04-prd-to-mvp.md` 43.5); sampai dijawab butir tetap berlabel Teguran |

> **Ditutup 23 November 2026** oleh `HRD-DEC-247` (bagian 57.10): rekomendasi desain dipakai.

### 57.10 Persetujuan kontrak `v30` dan jawaban `HRD-Q-234` (23 November 2026)

Revisi decision log: `43`. Agen desain sebelumnya meminta pengguna menyetujui kontrak `v30` dan menjawab `HRD-Q-234`. Pada 23 November 2026, sesudah penjelasan opsi di percakapan (A: ganti label "Teguran" menjadi "Tindak Disiplin"; B: label "Teguran" dipertahankan), pengguna menjawab: **"1. ya setujui 2. A"** — kontrak `v30` disetujui beserta tiga usulan detailnya, dan `HRD-Q-234` memakai opsi A (rekomendasi).

#### `HRD-DEC-247` — Butir menu disiplin berlabel "Tindak Disiplin"; "Teguran" menjadi filter tingkat sanksi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-234` |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 23 November 2026 (jawaban "2. A") |
| Evidence | `03-frontend-architecture.md` 35.1 (konflik label); frontend `573b7429c`: `src/utils/menu-sidebar/menu-items.jsx` baris 1885–1888 (butir "Teguran" menuju `/hrd/relations/sanctions`), `src/lib/constants/hr/relations/relations-constants.js` baris 88–95 (filter Tingkat sudah memuat pilihan "Teguran Lisan") |
| Ringkasan | Butir menu Paket A yang kini berlabel **Teguran** diganti labelnya menjadi **Tindak Disiplin**. Alamatnya tetap `/hrd/relations/sanctions` dan tidak ada butir kedua, sehingga aturan Paket A "satu fungsi, satu pintu sidebar" tetap terjaga. Teguran tetap mudah dicari lewat filter **Tingkat** di dalam layar (pilihan "Teguran Lisan" yang sudah ada) |
| Contoh | Sari (HR Relations) membuka Hubungan Industrial & Terminasi → **Tindak Disiplin** dan melihat seluruh sanksi alur resmi. Untuk melihat teguran saja, Sari memilih Tingkat = Teguran Lisan |
| Implikasi Arsitektur | Hanya perubahan label sidebar dan uji anti-duplikasi menu (`FR-PKB-20`, `AT-HRD-PKB-23`, `AT-HRD-PKB-25`). Tanpa perubahan backend, route, maupun hak akses |

#### Persetujuan kontrak `v30`

| Butir | Isi |
| --- | --- |
| Yang disetujui | Kontrak `v30`: API 36, State 34, Validation 35, Integration 27, Permission 34, Acceptance 39, Data 31; desain `02-backend-architecture.md` 38, `03-frontend-architecture.md` 35, `04-prd-to-mvp.md` 43; flowchart `dashboard-sdm-dan-worklist-paket-b.md` |
| Usulan desain yang ikut disetujui | (1) Nomor lisensi pada daftar nama dashboard hanya menampilkan 4 karakter terakhir. (2) Target waktu muat `GET /workforce-dashboard/summary` ≤ 2 detik untuk ±500 pegawai, diverifikasi saat build. (3) Batas kelompok hari radar lisensi dan sertifikat mengikuti radar sumber dan diverifikasi saat implementasi (kamus data 31.2) |
| Requirement completeness gate | Tidak dijalankan — preseden amandemen `A52`, `S-A8`, dan `S-D5`; alasannya tercatat di `02-backend-architecture.md` 38 |
| Tetap terbuka, tidak memblokir | Kueri baca-saja jumlah `WfpDisciplinaryAction` (`HRD-DEC-246` butir 1) — eksekusinya tetap meminta konfirmasi terpisah; akses atasan langsung ke sanksi bawahan (`HRD-ASM-94`) |

* **Keputusan baru:** `HRD-DEC-247` (`approved`). **Pertanyaan tertutup:** `HRD-Q-234`.
* **Akibat pada PRD:** `FR-PKB-20` tidak lagi tertahan dan dijadwalkan pada `MVP-76` bersama butir menu Paket B.
* **Langkah berikutnya:** `plan-module-delivery` — roadmap backend bagian 31 (`BE-HRD-453` s.d. `BE-HRD-462`) dan roadmap frontend bagian 31 (`FE-HRD-401` s.d. `FE-HRD-409`).

## 58. Amendment Pass — Pembuka Task Tertahan Penjadwalan & Kehadiran (Amandemen `A52`, PRD-HRD-PK-001)

Tanggal Wawancara: 24 November 2026
Mode pass: **Amendment pass** atas bagian 52 (`HRD-DEC-194` s.d. `HRD-DEC-217`) dan pertanyaan desain `DSG-Q-01` s.d. `DSG-Q-04` (`04-prd-to-mvp.md` 40.20). Revisi decision log: `44`. Bagian 52 tidak diubah; keputusan di bawah menambah aturan dan membuka task yang tertahan.
Status Scope: **APPROVED** untuk kedelapan keputusan (`HRD-DEC-248` s.d. `HRD-DEC-255`).
Pemicu: permintaan pengguna 24 November 2026 agar seluruh task backend dan frontend PRD Penjadwalan & Kehadiran yang belum selesai dituntaskan, serta temuan verifikasi browser `FE-HRD-316` (laporan `task/report/frontend/FE-HRD-316.md`).
Capability map: wawancara memakai fakta source yang diperiksa langsung pada backend `4d2c0162` (branch `yoga`) dan frontend `004524f4c` + working tree (branch `YogaV2`). `01-existing-capability-map.md` (27 Agustus 2026) sudah basi untuk area ini.

### 58.1 Batas Ruang Lingkup (dikonfirmasi pengguna 24 November 2026)

* **Di dalam scope:**
  1. Tampilan petugas pengganti pada kisi roster terbit (temuan `T1`).
  2. Pemblokir tutup periode kehadiran untuk hari yang dikonversi menjadi Alpa (temuan `T2`).
  3. Struktur grup menu "Penjadwalan & Kehadiran" untuk 58 submenu Notion (`DSG-Q-01`).
  4. Daftar penempatan sementara lintas pegawai untuk submenu "Penugasan Tambahan" (`DSG-Q-02`).
  5. Pengajuan izin pulang cepat dan surat tugas dinas luar dari Layanan Mandiri (task `FE-HRD-100`).
  6. Layar daftar HR untuk Perubahan Shift dan Tukar Dinas (PRD M04).
  7. Pemberian izin permanen PRD 40.14 ke jabatan.
  8. Status kontrak hak akses `v10` dan batas rentang laporan (`DSG-Q-03`, `DSG-Q-04`).
* **Di luar scope:**
  1. Aturan internal Lembur (slice `S-B3`) dan Ketenagaan (slice `S-D1`); PRD M09/M10 hanya disentuh lewat menu.
  2. Slice HR lain (helpdesk, kredensial, OPPE, pelatihan, kinerja, hubungan industrial, K3RS).

### 58.2 Fakta source yang dipakai (tanpa ditanyakan)

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-092` | Detail roster `GET roster-periods/{id}` mengelompokkan `shiftAssignments` per `TrxRosterAssignment` (baris petugas awal). Butir shift tidak membawa `workforceProfileId` maupun nama petugas saat ini. Ganti Petugas menulis petugas baru langsung ke `TrxShiftAssignment.WorkforceProfileId` | Respons API devYoga `ROST-202611-0002`; `ShiftReplacementService.cs`; temuan `T1` laporan `FE-HRD-316` |
| `HRD-TF-093` | `AttendancePeriodService` menolak tutup bila ada `HrdAttendanceException` `IsPayrollBlocking` berstatus `Open`/`UnderReview`; setiap hari `IncompletePunch` membawa `MissingCheckOut` (Severity `High`, memblokir payroll) | `AttendancePeriodService.cs` baris 675–683, 801; data devYoga `ATP-202611-0001`; temuan `T2` |
| `HRD-TF-094` | Sisi HR sudah punya `GET`/detail/workflow/`apply` untuk `scheduling-management/schedule-change-requests` dan `shift-swap-requests`; frontend belum punya layar daftarnya | `ScheduleChangeController.cs`, `ShiftSwapController.cs` |
| `HRD-TF-095` | Layanan Mandiri presensi hanya punya `attendance` (check-in/out), `attendance-corrections`, dan `attendance-dispensations`; belum ada endpoint self-service izin pulang cepat dan surat tugas dinas luar | `Areas/SelfServices/HumanResource/Controllers/` |
| `HRD-TF-096` | Endpoint koreksi atas nama kini punya unggah bukti `POST attendance/correction-requests/on-behalf/attachments`; penghalang `FE-HRD-096` di laporan `FE-HRD-R28` tidak berlaku lagi | `AttendanceCorrectionController.cs` baris 198–224 |
| `HRD-TF-097` | Resource A52 (`RosterPeriod`, `ShiftReplacement`, `AttendanceReport`, `AttendanceDashboard`, `Holiday`, `MySchedule`, `AttendanceDevice`, dll.) terdaftar saat startup tetapi belum diberikan ke jabatan mana pun di devYoga | Verifikasi `FE-HRD-316` bagian 4 |

### 58.3 Pertanyaan dan Pilihan Pengguna

| Pertanyaan | Pilihan disajikan | Pilihan pengguna | Menjadi |
| --- | --- | --- | --- |
| `HRD-Q-235` Kisi roster sesudah Ganti Petugas (`T1`) | A. Pindah ke baris pengganti **(Direkomendasikan)**; B. Tetap di baris lama dengan nama pengganti | **A** | `HRD-DEC-248` |
| `HRD-Q-236` Pemblokir tutup periode (`T2`) | A. Tidak memblokir; selesai saat tutup **(Direkomendasikan)**; B. Tetap memblokir | **A** | `HRD-DEC-249` |
| `HRD-Q-237` Submenu berbagi layar (`DSG-Q-01`) | A. Entri berbeda ke layar sama **(Direkomendasikan)**; B. Sembunyikan submenu turunan; C. Layar terpisah tiap submenu | **A** | `HRD-DEC-250` |
| `HRD-Q-238` Penugasan Tambahan (`DSG-Q-02`) | A. Endpoint daftar baca baru **(Direkomendasikan)**; B. Arahkan ke Surat Perintah Personel | **A** | `HRD-DEC-251` |
| `HRD-Q-239` Izin pulang cepat & dinas luar dari ESS | A. Buat endpoint ESS + layar **(Direkomendasikan)**; B. Hanya lewat HR, tutup `FE-HRD-100` | **A** | `HRD-DEC-252` |
| `HRD-Q-240` Layar HR Perubahan Shift & Tukar Dinas | A. Buat dua layar daftar HR **(Direkomendasikan)**; B. Cukup kotak masuk persetujuan | **A** | `HRD-DEC-253` |
| `HRD-Q-241` Izin permanen 40.14 | A. Tunda ke admin sistem **(Direkomendasikan)**; B. Berikan sekarang di devYoga | **A** | `HRD-DEC-254` |
| `HRD-Q-242` Kontrak `v10` dan batas 92 hari (`DSG-Q-03`, `DSG-Q-04`) | A. Superseded + 92 hari diterima **(Direkomendasikan)**; B. Superseded + ubah batas hari | **A** | `HRD-DEC-255` |

### 58.4 Keputusan yang Dikunci (`HRD-DEC-248` s.d. `HRD-DEC-255`)

Semua keputusan: Type `Decision`, Owner pengguna (`HRD-DEC-015`), Status `approved`, Approved by/at pengguna — 24 November 2026.

#### `HRD-DEC-248` — Kisi Roster Menampilkan Shift di Baris Petugas yang Bertugas Sekarang

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-235` (temuan `T1` `FE-HRD-316`) |
| Evidence | `HRD-TF-092`; `HRD-DEC-195` |
| Ringkasan | Sesudah Ganti Petugas, shift tampil di baris petugas pengganti dengan tanda "Pengganti", dan sel di baris petugas awal kosong. Bila pengganti belum punya baris pada roster itu, barisnya ditambahkan pada tampilan. Jejak siapa yang digantikan tetap dari Riwayat Revisi |
| Contoh | Pagi 16 Feb Indra diganti Raka. Kisi: baris Raka menampilkan "PA" bertanda Pengganti pada 16 Feb; baris Indra kosong pada tanggal itu. Kepala Unit mengeklik sel Raka untuk mengganti lagi; server menerima karena petugas yang diharapkan = Raka |
| Implikasi Arsitektur | 1. Butir shift pada detail roster membawa petugas saat ini (`workforceProfileId`, nama, kode) dan penanda pengganti; detail roster menampilkan petugas yang hanya ada sebagai pengganti.<br>2. Kisi frontend menempatkan shift berdasarkan petugas saat ini dan mengirim `expectedWorkforceProfileId` = petugas saat ini.<br>3. Uji ulang `UAT-PK-03` dengan data asli |

#### `HRD-DEC-249` — Pengecualian Hari Calon Alpa Tidak Memblokir Tutup Periode

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-236` (temuan `T2` `FE-HRD-316`) |
| Evidence | `HRD-TF-093`; `HRD-DEC-216`; `HRD-DEC-197` |
| Ringkasan | Pengecualian scan hilang atau kurang (`MissingCheckIn`, `MissingCheckOut`, dan sejenisnya) milik hari yang akan dikonversi menjadi Alpa saat tutup tidak dihitung sebagai pemblokir. Saat periode ditutup, pengecualian itu ditandai selesai oleh penutupan dan tercatat di audit. Pengecualian lain yang memblokir payroll tetap memblokir |
| Contoh | Periode ICU Februari: Rina "Belum Lengkap" 10 Feb (scan masuk saja). Pratinjau menyebut Rina akan menjadi Alpa; HRD menekan Tutup; periode tertutup, Rina Alpa, pengecualian "belum scan pulang" Rina berstatus selesai oleh penutupan |
| Implikasi Arsitektur | 1. Penghitung pemblokir tutup mengecualikan pengecualian milik calon konversi.<br>2. Transaksi tutup menandai pengecualian itu selesai (pelaku = penutup, alasan tetap) bersama konversi.<br>3. Uji ulang `UAT-PK-09` dengan data asli |

#### `HRD-DEC-250` — Submenu yang Berbagi Layar Tetap Tampil sebagai Entri Berbeda

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-237` (`DSG-Q-01`) |
| Evidence | `03-frontend-architecture.md` 31.1 (14 submenu bertanda "layar sama"/"aksi") |
| Ringkasan | Grup menu "Penjadwalan & Kehadiran" menampilkan 12 menu dan 58 submenu sesuai Notion. Submenu yang berbagi layar membuka layar itu dengan tab, filter, atau bagian yang sesuai. Tidak dibuat layar baru hanya untuk menyamakan jumlah submenu |
| Contoh | "Penguncian Periode" membuka Periode Presensi dengan filter periode siap ditutup; "Publikasi Jadwal" membuka daftar roster bertab "Siap terbit"; "Check-Out" membuka halaman presensi mandiri yang sama dengan "Check-In" |
| Implikasi Arsitektur | 1. `FE-HRD-324` dibuka.<br>2. Layar tujuan menerima parameter tab/filter dari alamat menu agar entri berbeda memang membuka keadaan berbeda.<br>3. Uji keterjangkauan 58 submenu |

#### `HRD-DEC-251` — Daftar Penempatan Sementara Lintas Pegawai (Baca Saja)

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-238` (`DSG-Q-02`) |
| Evidence | `HRD-DEC-213`; `BE-HRD-359` ⛔ |
| Ringkasan | Dibuat API daftar penempatan sementara lintas pegawai yang hanya membaca, bercakupan unit sama dengan laporan (`VR-PK-27`), beserta layar daftar untuk submenu "Penugasan Tambahan". Pencatatan dan perubahan penempatan tetap di Profil Pegawai 360 |
| Contoh | Kepala Bidang membuka Penugasan Tambahan dan melihat Raka (IGD 1–14 Mar 2027, asal ICU) beserta tanggal dan unit asal/tujuan; Kepala Unit ICU hanya melihat penempatan yang menyentuh ICU |
| Implikasi Arsitektur | 1. `BE-HRD-359` dibuka; kontrak endpoint daftar ditambahkan (penyegaran kontrak).<br>2. Task frontend layar daftar |

#### `HRD-DEC-252` — Pegawai Mengajukan Izin Pulang Cepat dan Dinas Luar dari Layanan Mandiri

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-239` |
| Evidence | `HRD-TF-095`; PRD FR-08.02, FR-08.05 (aktor Pegawai); `FE-HRD-100` ⛔ |
| Ringkasan | Dibuat endpoint self-service bagi pegawai untuk mengajukan, melihat, dan membatalkan izin pulang cepat dan surat tugas dinas luar miliknya. Identitas dari sesi; persetujuan lewat kotak masuk terpadu (engine `WorkflowService`, `HRD-DEC-229`). Pencatatan atas nama oleh HR tetap ada |
| Contoh | Perawat Sari mengajukan izin pulang pukul 12.00 karena anak sakit dari menu Layanan Mandiri; Kepala Ruang menyetujui di kotak masuk; rekap harian Sari memakai izin itu |
| Implikasi Arsitektur | 1. Task backend endpoint self-service (pola `AttendanceCorrectionSelfServiceController`).<br>2. `FE-HRD-100` dibuka sesudah endpoint tersedia.<br>3. Penyegaran kontrak API |

#### `HRD-DEC-253` — Layar Daftar HR untuk Perubahan Shift dan Tukar Dinas

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-240` |
| Evidence | `HRD-TF-094`; PRD FR-04.01, FR-04.02 |
| Ringkasan | Dibuat dua layar daftar HR: pengajuan ubah jadwal dan tukar dinas per cakupan unit, dengan filter status, detail dan riwayat workflow, serta aksi Terapkan untuk pengajuan yang sudah disetujui tetapi belum diterapkan. Persetujuan tetap di kotak masuk terpadu |
| Contoh | Kepala Unit ICU membuka Tukar Dinas, menyaring "Disetujui — belum diterapkan", lalu menekan Terapkan pada tukar dinas Ani–Bayu 20 Feb |
| Implikasi Arsitektur | 1. Dua task frontend; tanpa task backend (endpoint sudah ada).<br>2. Menjadi tujuan submenu "Perubahan Shift" dan "Tukar Dinas" pada grup menu `HRD-DEC-250` |

#### `HRD-DEC-254` — Izin Permanen 40.14 Diberikan Admin Sistem

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-241` |
| Evidence | `HRD-TF-097`; `04-prd-to-mvp.md` 40.14, 40.19 |
| Ringkasan | Pemberian izin per peran (Kepala Unit, Kepala Bidang, Admin HRD, Petugas IT, Pegawai) dilakukan admin sistem lewat layar Akses Role saat jabatan tiap rumah sakit sudah pasti. Tim delivery menyediakan daftar periksa izin per peran. Butir DoD 40.19 "hak akses sudah diberikan" tetap terbuka sampai admin melakukannya; uji memakai izin sementara yang dipulihkan |
| Contoh | Admin sistem RSMMC memberi jabatan "Kepala Ruang ICU" izin `RosterPeriod : Read/Create/Update/RemoveShift`, `ShiftReplacement : Update`, `AttendanceReport : Read/Export`, `AttendanceDashboard : Read`, `MySchedule : Read` sesuai daftar periksa |
| Implikasi Arsitektur | Daftar periksa izin per peran dilampirkan pada laporan verifikasi; tanpa perubahan kode |

#### `HRD-DEC-255` — Kontrak Hak Akses `v10` Superseded; Batas Laporan 92 Hari Diterima

| Field | Isi |
| --- | --- |
| Menutup | `HRD-Q-242` (`DSG-Q-03`, `DSG-Q-04`) |
| Evidence | `04-prd-to-mvp.md` 40.20; `VR-PK-28` |
| Ringkasan | String hak akses kontrak `v10` (`HrdScheduling`, `HrdOnCall`) ditandai `superseded` oleh `v26` (dokumen saja). Batas rentang laporan dan ekspor 92 hari tetap seperti yang sudah diterapkan |
| Contoh | Pembaca kontrak melihat catatan "superseded oleh v26" pada bagian hak akses `v10`; laporan rentang 1 Jan–3 Apr ditolak "Rentang laporan paling lama 92 hari" |
| Implikasi Arsitektur | Penyegaran dokumen kontrak pada pass blueprint; tanpa perubahan kode |

### 58.5 Ringkasan Pass

* **Keputusan baru:** `HRD-DEC-248` s.d. `HRD-DEC-255` (approved). `DSG-Q-01` s.d. `DSG-Q-04` terjawab; `EPIC HRD-120` tidak lagi terblokir.
* **Open question:** tidak ada yang memblokir.
* **Acceptance criteria yang sudah dapat diuji:**
  1. Sesudah Ganti Petugas, sel shift ada di baris pengganti bertanda "Pengganti" dan Ganti Petugas berikutnya diterima server (`UAT-PK-03` ulang).
  2. Periode dengan hari "Belum Lengkap" dapat ditutup; hari itu menjadi Alpa dan pengecualiannya selesai oleh penutupan; pengecualian lain yang memblokir payroll tetap memblokir (`UAT-PK-09` ulang).
  3. Ke-58 submenu dapat dijangkau dan submenu berbagi layar membuka tab/filter yang sesuai.
  4. Daftar penempatan sementara hanya memuat penempatan dalam cakupan unit pengguna.
  5. Pegawai dapat mengajukan dan membatalkan izin pulang cepat serta dinas luar miliknya; parameter pegawai lain diabaikan.
  6. Layar Perubahan Shift dan Tukar Dinas menampilkan pengajuan per cakupan dan Terapkan hanya untuk yang sudah disetujui.
* **Di luar scope:** aturan internal `S-B3` dan `S-D1`.
* **Untuk pass blueprint:** header revisi decision log dan hash `00-interview-decisions.md` di `blueprint-manifest.md` perlu disegarkan (revisi `44`). Kontrak API bagian 32 (butir shift detail roster, endpoint daftar penempatan sementara, endpoint self-service izin dan dinas luar, `attendance-devices/filters/metadata`, `v10` superseded), state transition tutup periode, dan desain frontend (grup menu, kisi roster, layar baru) perlu diamandemen sebelum task delivery dibuat.
* **Langkah berikutnya:** `/design-business-module` — amandemen desain dan kontrak `A52` atas dasar keputusan ini, lalu `/plan-module-delivery` untuk task backend dan frontend baru (`T1`, `T2`, daftar penempatan sementara, ESS izin/dinas luar, dua layar M04) serta membuka `FE-HRD-096`, `FE-HRD-100`, `FE-HRD-324`, dan `BE-HRD-359`.

### 58.6 Klarifikasi saat desain (24 November 2026)

Saat amandemen desain `A52-B` disusun, ditemukan fakta yang membuat rincian persetujuan pada `HRD-DEC-252` tidak dapat dijalankan apa adanya. Pertanyaan diajukan ulang dan dijawab pengguna pada hari yang sama.

| ID | Fakta | Bukti |
| --- | --- | --- |
| `HRD-TF-098` | Izin pulang cepat (`HrdEarlyLeavePermission`) dan surat tugas dinas luar (`HrdOfficialDutyRequest`) tidak memakai engine `WorkflowService`. Keduanya disetujui atau ditolak langsung oleh pengguna berhak lewat `POST …/{id}/approve` dan `…/{id}/reject` (status `Submitted` → `Approved`/`Rejected`). Belum ada aksi batal | `EarlyLeavePermissionService.cs` baris 267, 303–409; `OfficialDutyRequestService.cs` baris 269–452; hanya `AttendanceCorrectionService` yang memakai `WorkflowService` |
| `HRD-TF-099` | Daftar HR Perubahan Shift dan Tukar Dinas (`ScheduleChangeService.GetPagedAsync`, `ShiftSwapService.GetPagedAsync`) tidak dibatasi cakupan unit | Tidak ada pemakaian `HrdUnitScopeService` pada kedua service |

| Pertanyaan | Pilihan disajikan | Pilihan pengguna | Menjadi |
| --- | --- | --- | --- |
| `HRD-Q-243` Cara menyetujui izin pulang cepat dan dinas luar yang diajukan dari ESS | A. Lewat layar HR yang ada (endpoint approve/reject) **(Direkomendasikan)**; B. Integrasikan ke engine workflow dan kotak masuk terpadu | **A** | `HRD-DEC-256` |

#### `HRD-DEC-256` — Persetujuan Pengajuan ESS Izin Pulang Cepat dan Dinas Luar Lewat Layar HR yang Ada

| Field | Isi |
| --- | --- |
| Type | Decision |
| Menutup | `HRD-Q-243` |
| Menggantikan | Bagian "persetujuan lewat kotak masuk terpadu" pada `HRD-DEC-252` (status bagian itu `superseded`); sisa `HRD-DEC-252` tetap berlaku |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna, 24 November 2026 |
| Evidence | `HRD-TF-098` |
| Ringkasan | Pegawai mengajukan, melihat, dan membatalkan sendiri izin pulang cepat dan surat tugas dinas luar dari Layanan Mandiri. Pengajuan itu masuk daftar yang sama dengan pencatatan HR dan disetujui atau ditolak Kepala Unit/HR di layar Izin Pulang Cepat dan Dinas Luar memakai endpoint approve/reject yang sudah ada. Pemindahan kedua jenis pengajuan ke engine workflow dan kotak masuk terpadu dapat dibuat sebagai amandemen tersendiri |
| Contoh | Perawat Sari mengajukan izin pulang pukul 12.00 dari ESS. Kepala Ruang membuka Presensi & Kehadiran → Izin Pulang Cepat, melihat pengajuan Sari berstatus "Diajukan", lalu menyetujuinya. Rekap harian Sari memakai izin itu |
| Implikasi Arsitektur | 1. Endpoint ESS memakai service yang sama dengan layar HR (`CreateAsync` dengan identitas dari sesi); aksi batal baru hanya untuk pengajuan berstatus `Submitted` milik sendiri.<br>2. Tanpa definisi workflow baru dan tanpa perubahan layar persetujuan |

---

## 59. Amendment Pass — Menu Organisasi: Unit Organisasi Digabung ke Struktur Organisasi (`ISSUE-HRD-008`)

> **Penomoran ulang saat merge `origin/QuilvianIntegrationBackEnd` (27 November 2026):** Bagian ini semula bagian 58 (revisi `44`) dengan keputusan `HRD-DEC-248` s.d. `HRD-DEC-250`. Nomor bagian dan keputusan tersebut sudah dipakai amandemen `A52-B` (`QuilvianIntegrationBackEnd`), sehingga amandemen Menu Organisasi dinomori ulang menjadi bagian 59 (revisi `45`) dengan `HRD-DEC-257` s.d. `HRD-DEC-259`; task menjadi `BE-HRD-469`, `BE-HRD-470`, dan `FE-HRD-418` s.d. `FE-HRD-422`. Isi keputusan tidak berubah.

Revisi decision log: `45`. Sumber: masukan analis bisnis yang diteruskan pengguna pada 24 November
2026, dianalisis oleh `diagnose-module-issue` menjadi
[`ISSUE-HRD-008`](./docs/issue/issue-008-gabung-unit-organisasi-ke-struktur-organisasi.md) dan
[`PLAN-REPAIR-HRD-008`](./docs/plan-repair/plan-repair-008-gabung-unit-organisasi-ke-struktur-organisasi.md).
Source acuan: backend `3ef27c96` (`MHamzah`), frontend `fe8aebf2f` (`HamzahV2`).

### 59.1 Latar

Masukan analis, kata per kata:

1. "unit organisasi ini kayaknya gak usah dipake menunya"
2. "isinya pindahin ke menu struktur organisasi"
3. "untuk nambahin departement, posisi itu di masternya masing-masing"

Sebelum amandemen ini, petugas HR melihat pohon unit di menu **Struktur Organisasi** (mode
Hierarki, hanya baca), tetapi menambah atau mengubah unit di menu lain, yaitu **Unit
Organisasi**. Menu Struktur Organisasi sendiri berisi tab **Departemen** dan **Posisi** beserta
tombol tambahnya. Susunan itu sesuai desain Menu 05 yang disetujui 16 November 2026
(`DEC-M05-01`, `DEC-M05-03`), jadi amandemen ini adalah perubahan desain, bukan perbaikan bug.

### 59.2 Keputusan yang Dikunci (`HRD-DEC-257` s.d. `HRD-DEC-259`)

#### `HRD-DEC-257` — Unit Organisasi digabung ke Struktur Organisasi; Departemen dan Posisi menjadi menu sendiri

| Field | Isi |
| --- | --- |
| Type | Decision |
| Nomor lama | `HRD-DEC-248` (sebelum merge `origin/QuilvianIntegrationBackEnd` 27 November 2026) |
| Owner | Pengguna (`HRD-DEC-015`), atas masukan analis bisnis |
| Status | `approved` |
| Approved by/at | Pengguna — 24 November 2026. Opsi A dipilih ("oke pakai opsi A, buatkan rencana perbaikannya"), lalu rencananya disetujui ("oke saya setujui kerjakan semua dan selesaikan") |
| Mengubah | Desain Menu 05 `DEC-M05-03` (bagian "mode daftar existing tetap dipertahankan") dan peta layar Menu 05; tabel `03-frontend-architecture.md` 34.2 baris "Struktur Organisasi & Jabatan" (`UNCHANGED / REUSED` → `AMENDED`) |
| Evidence | Frontend `fe8aebf2f`: `src/utils/menu-sidebar/menu-items.jsx` baris 233–256 (dua butir untuk satu data), `master-data-organization-view.jsx` baris 364–423 (tab Departemen/Posisi dan mode Hierarki), `organization-hierarchy-view.jsx` baris 10–11 dan 178–183 (pohon memakai data dan menu Unit Organisasi). Backend `3ef27c96`: `OrganizationController.cs` baris 26–36 (hak `Organization`), `OrganizationUnitController.cs` baris 22–31 (hak `OrganizationUnit`) |
| Ringkasan | (1) Menu **Struktur Organisasi** memakai halaman unit yang sudah ada (`/hr/master-data/organization-unit`): daftar unit, tambah/ubah unit, dan tombol `Daftar \| Hierarki`. (2) **Departemen** dan **Posisi** masing-masing mendapat menu sendiri di `/hr/master-data/organization/departments` dan `/hr/master-data/organization/positions`, memakai layar daftar, tambah, detail, dan ubah yang sudah ada. (3) Butir menu **Unit Organisasi** dihapus dari sidebar. (4) Alamat lama `/hr/master-data/organization` dialihkan menurut `?type=`. (5) Form unit hanya **memilih** departemen dari master; departemen baru dibuat di menu Departemen |
| Contoh | Rumah sakit membuka Instalasi Gizi. Sari (Admin HR) menambah departemen "Gizi Klinik" di menu **Departemen**, lalu membuka **Struktur Organisasi**, menambah unit "Instalasi Gizi" dengan unit induk "Direktorat Penunjang Medis" dan memilih departemen "Gizi Klinik". Ia menekan `Hierarki` dan langsung melihat Instalasi Gizi di bawah induknya, tanpa berpindah menu |
| Implikasi Arsitektur | Frontend: perubahan sidebar, satu halaman daftar baru `organization/[type]/page.jsx`, mode Hierarki pindah ke halaman unit, halaman pengalih. Backend: tanpa endpoint baru, tanpa migration; dua perbaikan kecil dari temuan tambahan (`BE-HRD-469` [nomor lama `BE-HRD-463`] ruas nama pada detail unit, `BE-HRD-470` [nomor lama `BE-HRD-464`] validasi departemen). Setiap halaman kini dijaga satu hak akses: Struktur Organisasi = `OrganizationUnit`, Departemen/Posisi = `Organization`. Data `MstOrganizationUnit`, `MstDepartment`, dan `MstPosition` tidak berubah (`DEC-M05-02`, `DEC-M05-04` tetap berlaku) |

#### `HRD-DEC-258` — Label hak akses di layar Akses Role tidak diganti pada amandemen ini

| Field | Isi |
| --- | --- |
| Type | Decision |
| Nomor lama | `HRD-DEC-249` (sebelum merge `origin/QuilvianIntegrationBackEnd` 27 November 2026) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 24 November 2026, lewat persetujuan rencana `PLAN-REPAIR-HRD-008` yang memuat rekomendasi K-01 (a) |
| Ringkasan | Hak akses tetap tampil sebagai "Organization" (dipakai menu Departemen dan Posisi) dan "Organization Unit" (dipakai menu Struktur Organisasi). Pemetaan ini dicatat di panduan pengguna Master Data. Penggantian label atribut `[AccessController]` diperiksa dalam task tersendiri bila kelak diminta |
| Contoh | Admin aplikasi ingin memberi petugas akses ke menu Struktur Organisasi. Ia memberikan hak **Organization Unit : Read**, bukan "Organization" |
| Implikasi Arsitektur | Tanpa perubahan backend. Risiko rilis: peran yang hanya memegang `Organization : Read` akan melihat "akses ditolak" di menu Struktur Organisasi; admin memeriksa peran itu sebelum rilis |

#### `HRD-DEC-259` — Tipe unit "Departemen" tetap tersedia di Struktur Organisasi

| Field | Isi |
| --- | --- |
| Type | Decision |
| Nomor lama | `HRD-DEC-250` (sebelum merge `origin/QuilvianIntegrationBackEnd` 27 November 2026) |
| Owner | Pengguna (`HRD-DEC-015`) |
| Status | `approved` |
| Approved by/at | Pengguna — 24 November 2026, lewat persetujuan rencana `PLAN-REPAIR-HRD-008` yang memuat rekomendasi K-02 (a) |
| Ringkasan | Pilihan tipe unit tetap Direktorat, Divisi, Instalasi, Departemen, Seksi, Tim, dan Unit. Unit bertipe Departemen boleh dihubungkan ke master Departemen lewat isian "Departemen Terkait". Kebingungan dua arti kata "Departemen" diatasi dengan petunjuk di form, bukan dengan menghapus tipe |
| Contoh | Unit "Departemen Keperawatan" bertipe Departemen dan dihubungkan ke master departemen "Keperawatan" |
| Implikasi Arsitektur | Tanpa perubahan data atau backend |

### 59.3 Penutup Pass

* **Keputusan baru:** `HRD-DEC-257`, `HRD-DEC-258`, `HRD-DEC-259` (`approved`; nomor lama `HRD-DEC-248` s.d. `250`). Tidak ada pertanyaan terbuka baru.
* **Kontrak:** tetap `v30` pada saat amandemen ini diputuskan (24 November 2026, sebelum `A52-B` `v31`). Master organisasi (`organization`, `organization-units`) tidak diatur `api-contract.md`; dua perubahan backend bersifat aditif (ruas respons baru, pesan `400` baru) dan dicatat pada kartu `BE-HRD-469` dan `BE-HRD-470`.
* **Requirement completeness gate:** tidak dijalankan — perubahan navigasi atas data dan aturan yang sudah ada, preseden Paket A (`03-frontend-architecture.md` 34).
* **Langkah berikutnya:** roadmap backend bagian 33 (`BE-HRD-469`, `BE-HRD-470`) dan roadmap frontend bagian 33 (`FE-HRD-418` s.d. `FE-HRD-422`).
