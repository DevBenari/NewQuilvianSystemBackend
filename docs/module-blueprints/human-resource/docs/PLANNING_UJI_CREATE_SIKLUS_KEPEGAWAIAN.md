# Planning — Uji Create Berurutan Siklus Kepegawaian (Rekrutmen sampai Pemberhentian & Pensiun, data nyata)

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian (6 grup, 39 layar) |
| Repository terdampak | Tidak ada perubahan kode yang direncanakan. Kode hanya diubah bila uji menemukan masalah (lewat Plan & Repair). Skrip uji di `QuilvianSystemFrontendDev/test-with-agy/` (di-gitignore) |
| Lingkungan | Frontend `http://localhost:3000` (branch `HamzahV2`, HEAD `5268080e0`), backend `https://localhost:7184` (branch `MHamzah`, HEAD `a3abb51c`, proses `bin\Debug` milik pengguna), DB dev `QuilvianNewDevHamzah` |
| Status | Selesai — 40 dari 40 langkah PASS (bagian 10.6) dan uji lanjutan pilihan form yang belum tercakup PASS pada 15 Desember 2026 (bagian 10.7) |
| Alur kerja | Analisis → Planning → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Uji 1 Desember 2026 ([TEST_CASE_SIKLUS_KEPEGAWAIAN.md](../testing/TEST_CASE_SIKLUS_KEPEGAWAIAN.md), PLAN-REPAIR-012)
sudah membuktikan 39 layar Siklus Kepegawaian bisa dibuka, form menolak isian kosong, dan izin per peran
benar. Namun **setiap simpan/kirim di uji itu dicegat** (tidak menulis DB), jadi belum pernah terbukti
bahwa satu orang pelamar benar-benar bisa dibawa dari Permintaan Rekrutmen sampai keluar dari rumah sakit.

Uji ini menutup celah tersebut: **membuat data sungguhan lewat layar, berurutan mengikuti siklus**,
sampai setiap tahap berhasil.

Kondisi DB dev hari ini (dibaca 11 Des 2026, baca-saja):

| Data | Kondisi |
| --- | --- |
| Pengajuan Kebutuhan Tenaga | `REQ-000001` Perawat IGD (Terpenuhi Sebagian): kursi #1 **terbuka** 0,5 FTE, kursi #2 sudah terisi Siti Nurhaliza. `REQ-000002` Apoteker (Siap Direkrut): 2 kursi terbuka, sudah dipakai seluruhnya oleh `JRQ-000001` |
| Permintaan Rekrutmen / Lowongan | `JRQ-000001` Disetujui (2 kursi) → `VAC-000001` "Apoteker", klinis, kuota 2, **Draf**, tutup 23 Des 2026 |
| Pelamar, lamaran, seleksi, tes, penawaran, serah terima, talent pool, onboarding, akses IT, pendampingan klinis, clearance | **0 baris** (kosong) |
| Jenis kontrak | `PKWT` (wajib tanggal akhir, tanpa masa percobaan) dan `PKWTT` (dengan masa percobaan) |
| Alur persetujuan (workflow) | T15 Penilaian Masa Percobaan, T16 Keputusan Kontrak, T17 Koreksi, T18 Batch Data Awal (1 langkah: Kepala Bagian SDM), `RESIGNATION_REQUEST` (2 langkah), `PROFILE_CHANGE` (1 langkah) |
| Pengaturan | Usia pensiun normal 56; template onboarding `TPL-ONB-GEN` (8 butir) dan `TPL-ONB-CLN` (6 butir) — data contoh 1 Des |
| Batch | `ICB-2026-000001` (40 baris) menunggu persetujuan Hartini — **tidak disentuh** |
| Pekerjaan paralel | [PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI.md](PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI.md) (11 Des) menyentuh 51 pegawai lama. Uji ini hanya memakai tokoh uji baru, jadi tidak bentrok; nomor plan-repair diambil dari isi folder saat dokumen dibuat |

### 1.1 Temuan analisis: data yang tercipta otomatis dari tahap sebelumnya

Beberapa layar tidak punya tombol "Buat" sendiri; datanya lahir dari tahap sebelumnya. Urutan uji harus
mengikuti rantai ini, kalau tidak langkah berikutnya pasti ditolak.

| Tahap | Syarat / akibat di backend | Bukti |
| --- | --- | --- |
| Permintaan Rekrutmen | Wajib menunjuk Pengajuan Kebutuhan Tenaga berstatus Siap Direkrut/Terpenuhi Sebagian yang masih punya kursi eksternal; tombol Ajukan langsung menjadikannya **Disetujui** | `RecruitmentManagement/Services/JobRequisitionService.cs:161-189`, `:304` |
| Lowongan | Hanya dari Permintaan Rekrutmen yang Disetujui; kuota ≤ sisa kursi | `JobVacancyService.cs:170-190`, `:299-317` |
| Pelamar | Ijazah pendidikan terakhir wajib; lowongan klinis memerlukan STR | `RecruitmentJourneyPolicy.cs:78-110` |
| Penawaran | Seleksi administrasi Lulus, hasil Wawancara HR terkirim dan direkomendasikan, lowongan klinis wajib Asesmen Klinis lulus; kuota belum penuh | `RecruitmentJourneyPolicy.cs:212-284`, `JobOfferService.cs:282` |
| Penawaran — lama kontrak | PKWT wajib 1–60 bulan; PKWTT tidak boleh diisi | `JobOfferService.cs:314-321` |
| Persetujuan penawaran | 2 langkah (Kepala Unit, Manajer SDM); **pembuat penawaran dilarang menyetujui** (403) | `JobOfferApprovalService.cs:104-108`, `:255-262` |
| MCU Pra-Kerja | Hanya sesudah kandidat Setuju Bersyarat; tanggal rencana ≥ hari ini; hasil **Laik (FIT) otomatis menjadikan penawaran Final Diterima** | `McuClearanceService.cs:248`, `:262`, `:400` |
| Talent Pool | Kandidat lulus semua tahap tanpa penawaran, **kuota lowongan sudah penuh** | `RecruitmentJourneyPolicy.cs:494-543` |
| Serah Terima Onboarding | MCU Laik + penawaran Final Diterima; konfirmasi serah terima **membentuk kasus onboarding** dan **draf kontrak pertama** | `RecruitmentJourneyPolicy.cs:303-343`, `HiringHandoffService.cs:477`, `HrdOnboardingCaseService.cs:285`, `:453` |
| Onboarding | Tanggal hadir hari pertama tidak boleh sebelum rencana tanggal masuk; butir kontrak otomatis selesai bila kontrak sah + pindaian | `HrdOnboardingCaseService.cs:736`, `:1216` |
| Masa Percobaan | Terbentuk otomatis saat kontrak **PKWTT** disahkan (PKWT dilarang masa percobaan) | `LifecycleManagement/Services/HrdProbationService.cs:66-100` |
| Keputusan kontrak (Perpanjangan / Perubahan Status) | Hanya untuk kontrak aktif bertanda tangan, satu keputusan aktif per kontrak; disetujui lewat T16 di Kotak Persetujuan | `HrdEmploymentContractService.cs:653-690` |
| SK (Mutasi, Rotasi, Promosi, Perubahan Atasan, umum) | Pindaian SK bertanda tangan wajib sebelum diajukan; pembuat/pengaju dilarang menyetujui; tanggal efektif tidak boleh di periode absensi tertutup | `WorkforceCore/Services/HrdPersonnelActionOrderService.cs:415-465` |
| Pengunduran Diri | Hari terakhir kerja harus sesudah hari ini; sesudah disetujui, **handoff membentuk Pemberhentian + Serah Terima Pekerjaan + Clearance** | `ResignationRequestService.cs:559`, `ResignationLifecycleHandoffService.cs:63-209` |
| Pensiun | Sesudah disetujui, **handoff membentuk Pemberhentian (Disetujui) + Clearance draf** | `RetirementService.cs:378-422`, `:536-583` |
| Pemberhentian (PHK) | Satu proses aktif per pegawai; resign sukarela wajib pemberitahuan ≥ 30 hari; membentuk **clearance 5 bagian** (unit, umum, farmasi, keuangan, TI) | `EmployeeRelationManagement/Services/EmployeeSeparationService.cs:43-104` |
| Serah Terima Pekerjaan | Tugas diserahkan oleh penanggung jawabnya, diverifikasi atasan/petugas berhak, **penyerah tidak boleh memverifikasi sendiri** | `OffboardingHandoverService.cs:338`, `:411-419` |
| Clearance | Selesai bila semua aspek tuntas dan Finance menyatakan bebas tanggungan | `ExitClearanceService.cs:428-457` |

Temuan sampingan (tidak diuji tulis, hanya dicatat): validasi kursi Permintaan Rekrutmen menghitung
**semua** kursi eksternal termasuk yang sudah terisi (`JobRequisitionService.cs:173`), sehingga
`REQ-000001` tampak masih punya 2 kursi padahal hanya kursi #1 yang terbuka. Uji ini sengaja meminta
1 kursi. Bila ingin diperbaiki, dibuat Plan & Repair terpisah.

### 1.2 Contoh di rumah sakit

Hari ini: IGD kekurangan setengah formasi perawat dan Farmasi butuh 2 apoteker. Bagian SDM belum pernah
membuktikan di sistem bahwa calon perawat bisa diproses dari lowongan, tes, penawaran, MCU, hari pertama
kerja, kontrak, masa percobaan, mutasi ke Rawat Inap, sampai suatu hari mengundurkan diri dan
menyelesaikan clearance.

Sesudah uji: ada jejak lengkap satu perawat ("Rani") dan dua apoteker ("Wulan", "Hadi") yang
masing-masing melewati jalur keluar berbeda — resign, PHK, dan pensiun — sehingga SDM tahu seluruh
siklus jalan, dan setiap layar yang macet tercatat beserta perbaikannya.

---

## 2. Tujuan

Membuktikan, dengan data sungguhan di DB dev, bahwa setiap aksi "buat/ajukan/setujui" di 39 layar
Siklus Kepegawaian berhasil bila dijalankan berurutan mengikuti siklus pegawai, dan memperbaiki setiap
kegagalan sampai rantai tuntas.

---

## 3. Gambaran alur uji

```text
REKRUTMEN & SELEKSI
REQ-000001 Perawat IGD ─▶ JRQ-000002 (1 kursi) ─▶ VAC-000002 (kuota 1) ─┬▶ Rani  ─▶ seleksi ─▶ tes ─▶ penawaran PKWTT ─▶ MCU Laik
                                                                        ├▶ Bima  ─▶ lulus, kuota penuh ─▶ TALENT POOL (cadangan)
                                                                        └▶ Dodi  ─▶ Tidak Lulus seleksi administrasi (uji negatif)
REQ-000002 Apoteker ──▶ JRQ-000001 (ada) ──▶ VAC-000001 (ada, Draf→Tayang) ─┬▶ Wulan ─▶ ... ─▶ penawaran PKWT 12 bln ─▶ MCU Laik
                                                                            └▶ Hadi  ─▶ ... ─▶ penawaran PKWT 12 bln ─▶ MCU Laik
PENERIMAAN & ONBOARDING
Rani/Wulan/Hadi ─▶ Serah Terima ─▶ Kasus Onboarding + draf kontrak ─▶ hadir hari-1, checklist, akses IT, preceptor ─▶ SIAP KERJA

KONTRAK & MASA KERJA          PENEMPATAN & ADMINISTRASI                         PEMBERHENTIAN & PENSIUN
Rani  PKWTT ─▶ percobaan Lulus ─▶ mutasi IGD→Rawat Inap, rotasi, promosi,      ─▶ Pengunduran Diri ─▶ Serah Terima Pekerjaan ─▶ Clearance
                                  atasan baru, SK, Surat Tugas, Surat
                                  Keterangan, Perubahan Data
Wulan PKWT  ─▶ Perpanjangan Kontrak (T16)                                      ─▶ Pemberhentian (PHK) ─▶ Clearance 5 bagian
Hadi  PKWT  ─▶ Perubahan Status PKWT→PKWTT (T16)                               ─▶ Pensiun ─▶ Clearance
```

Pelaku: **Y** = `yudha` (Staf Administrasi Kepegawaian, pembuat), **H** = `hartini` (Kepala Bagian SDM,
penyetuju), **SA** = `superadmin` (hanya untuk langkah yang izinnya tidak dimiliki Y/H — dicatat sebagai
temuan izin).

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Penulisan data | **Menulis data sungguhan ke DB dev**, seluruhnya lewat layar di Chrome headed (tanpa SQL tulis). DB hanya dibaca untuk memeriksa hasil | Mencegat semua kiriman seperti uji 1 Des — tidak membuktikan "berhasil" |
| 2 | Akun dan pemisahan tugas | Agen login sebagai akun uji **Y (pembuat)** dan **H (penyetuju)**; SA hanya bila Y/H tidak punya izin. Aturan anti setuju-sendiri (penawaran, SK, serah terima) memang menuntut dua orang berbeda | Semua dengan superadmin — penawaran dan SK akan ditolak 403 karena pembuat = penyetuju |
| 3 | Tokoh uji | 5 pelamar fiktif berakhiran **"Uji Siklus"** (Rani, Bima, Dodi = Perawat IGD; Wulan, Hadi = Apoteker), NIK berawalan `9999`, surel `@uji-siklus.test`, berkas PDF tiruan | Memakai pegawai lama — mengubah 51 data pegawai yang sudah dirapikan 10 Des, tidak disarankan |
| 4 | Lowongan | Pakai `VAC-000001` Apoteker yang sudah ada (ditayangkan) + buat `JRQ-000002`/`VAC-000002` dari **kursi #1 `REQ-000001`** (1 kursi) | Membuat Pengajuan Kebutuhan Tenaga baru di Perencanaan Strategis — di luar menu Siklus |
| 5 | Tanggal masuk | **11 Des 2026 (hari uji)** agar hadir hari pertama bisa dicatat (tanggal hadir tidak boleh sebelum rencana masuk) | Tanggal ke depan — onboarding berhenti di "menunggu hadir" |
| 6 | Menu Data Awal | Batch Data Awal Kontrak: buat draf + 1 baris pegawai uji (diharapkan **ditolak** karena sudah berkontrak) lalu **Batalkan**. Batch Penempatan Awal: **validasi tanpa simpan** (tidak ada endpoint batal). `ICB-2026-000001` tidak disentuh | Menjalankan batch penuh — menggandakan kontrak/penempatan pegawai uji |
| 7 | Pengaturan | Template Onboarding: buat template uji sesudah onboarding selesai, lalu hapus. Pengaturan Lifecycle: simpan ulang nilai yang sama | Tidak diuji — dua menu tanpa bukti simpan |
| 8 | Usia Hadi | Lahir 1970 (56 th = usia pensiun normal RS) agar jalur Pensiun Normal dan tab Calon Pensiun teruji. Bila sistem menolak pelamar seusia itu, pakai jenis Pensiun Dini dan catat sebagai temuan | Pensiun Dini sejak awal — tab Calon Pensiun tidak teruji |
| 9 | Data sesudah uji | **Dibiarkan** sebagai jejak (3 pegawai uji berakhir berstatus keluar, Bima di Talent Pool, Dodi gagal). Skrip pembersih disiapkan, **dijalankan hanya atas izin Anda**. Nomor dokumen yang terpakai (JRQ/VAC/SK/SPT …) tidak bisa dipakai ulang | Dihapus langsung sesudah uji |
| 10 | Server | Agen menyalakan frontend `npm run dev` di :3000 (sekarang mati). Backend :7184 milik Anda (`bin\Debug`, menyala sejak 10.18) dipakai apa adanya. Bila perbaikan backend butuh restart → tanya dulu | Anda yang menyalakan frontend |
| 11 | Bila ada masalah | Plan & Repair mulai nomor **030**, perbaikan kode tanpa commit, maks 2 putaran per masalah, lalu lanjut dari langkah yang gagal. Perbaikan yang butuh migration/penulisan konfigurasi DB (mis. langkah workflow) → tanya dulu | Berhenti dan lapor di setiap kegagalan |

---

## 5. Isi — langkah uji berurutan

Setiap langkah dianggap **berhasil** bila: toast sukses tampil, tidak ada 5xx/galat halaman/teks
"Request failed", status data di layar sesuai kolom "Berhasil bila", dan hasilnya terkonfirmasi lewat
pembacaan API/DB. Screenshot diambil di setiap langkah.

### Fase 1 — Rekrutmen & Seleksi (8 layar)

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-01 | Permintaan Rekrutmen | Buat dari `REQ-000001` (Perawat IGD, IGD, 1 kursi) → Ajukan | Y | `JRQ-000002` berstatus Disetujui, kursi disetujui 1 |
| S-02 | Lowongan Kerja | Buat `VAC-000002` "Perawat IGD" (klinis, kuota 1, tutup 31 Des 2026) → Tayangkan; tayangkan juga `VAC-000001` Apoteker | Y | Keduanya Tayang; kartu "Tayang" = 2 |
| S-03 | Pelamar | Daftarkan 5 pelamar + unggah ijazah (dan STR untuk klinis) → lamarkan: Rani, Bima, Dodi → VAC-000002; Wulan, Hadi → VAC-000001 | Y | 5 pelamar, 5 lamaran aktif |
| S-04 | Seleksi Administrasi | Rani, Bima, Wulan, Hadi = Lulus; Dodi = Tidak Lulus (ijazah tidak sesuai) | Y | 4 Lulus, 1 gugur; Dodi tidak muncul di daftar layak penawaran |
| S-05 | Tes/Wawancara | Jadwalkan → kirim hasil Wawancara HR (Direkomendasikan) dan Asesmen Klinis (Lulus) untuk 4 pelamar | Y | 4 pelamar layak penawaran |
| S-06 | Surat Penawaran | Buat penawaran Rani (PKWTT), Wulan dan Hadi (PKWT 12 bln), masuk 11 Des 2026 → **H** setujui 2 langkah → Y kirim bersyarat → catat respons "Setuju Bersyarat" | Y, H | 3 penawaran Setuju Bersyarat; percobaan menyetujui oleh pembuat ditolak (uji negatif, tanpa simpan) |
| S-07 | Pemantauan MCU Pra-Kerja | Rujuk MCU (tanggal hari ini) → catat hasil Laik + unggah sertifikat | Y | 3 rujukan Laik; penawaran otomatis Final Diterima |
| S-08 | Talent Pool Cadangan | Daftarkan Bima (lulus semua tahap, kuota VAC-000002 sudah terisi Rani) | Y | Bima tercatat di Talent Pool |

### Fase 2 — Penerimaan & Onboarding (7 layar) + kontrak pertama

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-09 | Serah Terima Onboarding | Buat serah terima Rani (kursi #1 `REQ-000001`), Wulan, Hadi (kursi `REQ-000002`) → Konfirmasi serah terima | Y | 3 serah terima terkirim; 3 kasus onboarding + 3 draf kontrak terbentuk; kursi formasi tertaut |
| S-10 | Onboarding Pegawai | Catat hadir hari pertama (11 Des), tetapkan koordinator, selesaikan butir checklist (unggah bukti bila wajib), cek butir otomatis | Y | Semua butir manual selesai; butir kontrak menunggu S-13 |
| S-11 | Permintaan Akses IT | Selesaikan permintaan akses tiap pegawai baru | Y/SA | 3 permintaan Selesai |
| S-12 | Pendampingan Klinis | Tetapkan preceptor (perawat senior IGD / apoteker senior) untuk 3 pegawai; Rani dinyatakan mandiri | Y | 3 pendampingan berjalan, 1 Mandiri |
| S-13 | Perjanjian Kerja *(grup Kontrak)* | Catat kontrak ditandatangani + unggah pindaian untuk 3 draf kontrak | Y | 3 kontrak Aktif; Masa Percobaan Rani terbentuk otomatis (PKWTT) |
| S-14 | Onboarding Pegawai | Cek butir otomatis lagi → **Nyatakan Siap Kerja** | Y | 3 kasus Siap Kerja |
| S-15 | Perlu Tindakan | Buka daftar | Y | Tugas pegawai baru tampil / berkurang sesuai progres, tanpa galat |
| S-16 | Template Onboarding | Buat template uji "Uji Siklus 1211" (2 butir) → simpan → hapus | Y/SA | Tersimpan lalu hilang dari daftar |
| S-17 | Pengaturan Lifecycle | Simpan ulang nilai yang sama | SA | Toast sukses, nilai tidak berubah |

### Fase 3 — Kontrak & Masa Kerja (5 layar)

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-18 | Masa Percobaan | Rani: buat penilaian "Lulus" → diajukan (T15) → **H** setujui di Kotak Persetujuan | Y, H | Masa percobaan Rani Lulus |
| S-19 | Perpanjangan Kontrak | Wulan: keputusan "Perpanjang PKWT 12 bulan" (tombol Keputusan Kontrak, layar Akhir Kontrak) → T16 → **H** setujui → catat kontrak lanjutan `-R1` ditandatangani | Y, H | Keputusan Disetujui; kontrak `-R1` tercatat |
| S-20 | Perubahan Status Kerja | Hadi: keputusan "Angkat menjadi PKWTT" → T16 → **H** setujui → catat kontrak PKWTT ditandatangani | Y, H | Kontrak PKWTT Hadi tercatat |
| S-21 | Batch Data Awal Kontrak | Buat batch draf → tambah baris Rani → lihat validasi → Batalkan | Y | Baris Rani ditolak (sudah berkontrak); batch Dibatalkan |

### Fase 4 — Penempatan, Mutasi & Promosi (5 layar)

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-22 | Perpindahan Unit | SK Mutasi Rani IGD → Instalasi Rawat Inap, efektif 11 Des, unggah pindaian → Ajukan → **H** setujui | Y, H | SK Diterapkan; penempatan utama Rani = Rawat Inap |
| S-23 | Rotasi & Promosi | SK Rotasi (tab Rotasi) lalu SK Promosi (tab Promosi) Rani, jabatan tujuan dari master yang ada → **H** setujui | Y, H | Dua SK Diterapkan; jabatan Rani berubah |
| S-24 | Atasan Langsung | Ajukan Perubahan Atasan Rani → Endang (Kepala Ruangan Rawat Inap) → **H** setujui | Y, H | Atasan Rani = Endang |
| S-25 | Uraian Tugas | Buka uraian tugas jabatan Rani | Y | Tampil tanpa galat (master uraian tugas ada di Master Data, di luar cakupan) |
| S-26 | Batch Penempatan Awal | Validasi 1 baris Rani tanpa menyimpan | Y | Ditolak/diperingatkan karena sudah punya penempatan; tidak ada batch baru |

### Fase 5 — Administrasi Kepegawaian (8 layar)

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-27 | Surat Keputusan | SK kategori umum yang tersedia di form (selain Mutasi/Rotasi/Promosi/Atasan) untuk Hadi → pindaian → Ajukan → **H** setujui | Y, H | SK Disetujui/Diterapkan |
| S-28 | Surat Tugas | Rani: tugas pelatihan BTCLS 2 hari di luar RS → Ajukan → **H** setujui | Y, H | Nomor `SPT-00000N` otomatis, status Disetujui |
| S-29 | Surat Keterangan | Permohonan Surat Keterangan Kerja Rani → persetujuan C&B → otorisasi terbit | Y, H | Surat Terbit |
| S-30 | Pengajuan Perubahan Data | Atas nama Rani (nomor HP/alamat) → mulai verifikasi → keputusan verifikasi → setujui → terapkan | Y, H | Data profil Rani berubah |
| S-31 | Dokumen Administrasi | Buka daftar | Y | SK, Surat Tugas, Surat Keterangan Rani/Hadi tampil |
| S-32 | Penempatan Organisasi | Buka daftar, cari Rani | Y | Riwayat IGD → Rawat Inap tampil |
| S-33 | Penempatan Jabatan | Buka daftar, cari Rani | Y | Riwayat jabatan sesudah rotasi/promosi tampil |
| S-34 | Riwayat Kepegawaian | Buka daftar, cari Rani | Y | Peristiwa mutasi/promosi tercatat |

### Fase 6 — Pemberhentian & Pensiun (6 layar)

| No | Layar | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| S-35 | Akhir Kontrak | Buka daftar (keputusan Wulan/Hadi sudah dibuat dari sini di S-19/S-20) | Y | Kontrak dan keputusan Wulan/Hadi tampil dengan status benar |
| S-36 | Pengunduran Diri | Rani: buat atas nama, hari terakhir 11 Jan 2027 → **H** setujui → Serahkan (handoff) | Y, H | Pemberhentian + Serah Terima Pekerjaan + Clearance terbentuk |
| S-37 | Serah Terima Pekerjaan | Tambah 2 tugas (penanggung jawab Y) → Y kirim → **H** verifikasi → Selesaikan | Y, H | Serah terima Selesai |
| S-38 | Pensiun | Hadi: buat kasus Normal (usia 56) → **H** setujui → handoff | Y, H | Pemberhentian Disetujui + Clearance draf terbentuk |
| S-39 | Pemberhentian | Wulan: PHK (alasan bukan resign sukarela) → hitung pesangon → **H** setujui pesangon | Y, H | Proses Disetujui; clearance 5 bagian terbentuk |
| S-40 | Clearance Pegawai Keluar | Rani dan Hadi: isi checklist → verifikasi Finance → Selesaikan. Wulan: tanda tangan 5 checklist bagian → Selesaikan | Y, H | 3 clearance Selesai |

### 5.1 Aturan jalan uji

| Kondisi | Yang dilakukan |
| --- | --- |
| Langkah gagal karena skrip uji salah | Perbaiki skrip, ulangi — tanpa dokumen |
| Langkah gagal karena aplikasi (5xx, payload tidak cocok DTO, validasi salah, tombol tidak ada) | Plan & Repair 030+, perbaiki, uji ulang, lanjut |
| Akun Y/H tidak punya izin untuk aksi yang wajar dikerjakan perannya | Lanjut dengan SA, catat di "Yang perlu Anda lakukan" (Akses Role) |
| Perbaikan butuh migration, konfigurasi workflow di DB, atau restart backend Anda | Berhenti dan tanya |
| Akhir setiap fase | Ringkasan satu paragraf di chat (lulus/gagal, nomor dokumen yang terbentuk) |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` | Dokumen ini; bagian 10 diisi hasil uji |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/skc-1211-*.mjs` | Skrip uji per fase (CDP, Chrome headed) — di-gitignore |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/skc-1211-data.json` | ID dan nomor dokumen yang terbentuk — di-gitignore |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/skc-1211-cleanup.sql` | Pembersih data uji (disiapkan, **tidak dijalankan** tanpa izin) |
| `QuilvianSystemFrontendDev/test-with-agy/fixtures/skc-1211/*.pdf` | PDF tiruan: ijazah, STR, sertifikat MCU, kontrak bertanda tangan, pindaian SK, bukti checklist |
| `QuilvianSystemFrontendDev/test-with-agy/screenshots/skc-1211/` | Screenshot per langkah |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-030-…md` dst. | Hanya bila uji menemukan masalah aplikasi |

### 6.2 File yang diubah

Tidak ada yang direncanakan. File frontend/backend hanya diubah sebagai perbaikan Plan & Repair.

---

## 7. Urutan pengerjaan

### Fase 0 — Persiapan (tanpa menulis data)

1. Nyalakan frontend `npm run dev` (:3000); cek backend :7184 menjawab.
2. Buat PDF tiruan di `fixtures/skc-1211/`.
3. Buka Chrome uji (CDP, profil `skc-1211`), cek login SA, Y, H.
4. Catat jumlah baris awal tabel siklus (baca-saja) sebagai pembanding akhir.

### Fase 1–6 — sesuai tabel bagian 5

Satu skrip per fase; setiap fase dijalankan sampai lulus sebelum fase berikutnya. Ringkasan di chat
pada akhir setiap fase.

### Fase 7 — Laporan

Isi bagian 10 dokumen ini, siapkan `skc-1211-cleanup.sql`, laporan akhir di chat.

### Endpoint yang dipakai

#### Corporate / Human Resource / Recruitment Management / Job Requisition

Base URL: `api/v1/corporate/human-resource/recruitment/requisitions`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Buat permintaan rekrutmen | `JobRequisition:Create` |
| POST | `/{id}/submit` | Ajukan (langsung Disetujui) | `JobRequisition:Submit` |

#### Corporate / Human Resource / Recruitment Management / Job Vacancy

Base URL: `api/v1/corporate/human-resource/recruitment/vacancies`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Buat lowongan | `JobVacancy:Create` |
| POST | `/{id}/publish` | Tayangkan | `JobVacancy:Publish` |

#### Corporate / Human Resource / Recruitment Management / Candidate

Base URL: `api/v1/corporate/human-resource/recruitment/candidates`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Daftarkan pelamar | `Candidate:Create` |
| POST | `/{id}/documents` | Unggah ijazah/STR | `Candidate:UploadDocument` |
| POST | `/{id}/apply` | Lamarkan ke lowongan | `Candidate:Update` |

#### Corporate / Human Resource / Recruitment Management / Candidate Screening · Candidate Evaluation

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/recruitment/screenings/evaluate` | Putuskan seleksi administrasi | `CandidateScreening:Evaluate` |
| POST | `…/recruitment/evaluations/schedule` | Jadwalkan tes/wawancara | `CandidateEvaluation:Evaluate` |
| POST | `…/recruitment/evaluations/{id}/submit-hr` | Kirim hasil Wawancara HR | `CandidateEvaluation:Evaluate` |
| POST | `…/recruitment/evaluations/{id}/submit-clinical` | Kirim hasil Asesmen Klinis | `CandidateEvaluation:EvaluateClinical` |

#### Corporate / Human Resource / Recruitment Management / Job Offer · Job Offer Approval · MCU Clearance · Talent Pool

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/recruitment/offers` | Buat penawaran | `JobOffer:Create` |
| POST | `…/recruitment/offers/{offerId}/approvals/approve` | Setujui langkah (bukan pembuat) | `JobOfferApproval:Approve` |
| POST | `…/recruitment/offers/{id}/send-conditional` | Kirim penawaran bersyarat | `JobOffer:Update` |
| POST | `…/recruitment/offers/{id}/candidate-respond` | Catat respons kandidat | `JobOffer:Update` |
| POST | `…/recruitment/mcu-clearance/register` | Rujuk MCU | `OccupationalHealthClearance:Create` |
| POST | `…/recruitment/mcu-clearance/{id}/record-result` | Catat hasil MCU | `OccupationalHealthClearance:Evaluate` |
| POST | `…/recruitment/talent-pool/enroll` | Masukkan ke Talent Pool | `TalentPool:Create` |

#### Corporate / Human Resource / Recruitment Management / Hiring Handoff · HRD Onboarding Cases · Onboarding Access Request · HRD Clinical Preceptorships · Onboarding Templates · Settings

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/recruitment/handoffs/generate` | Buat serah terima | `HiringHandoff:Execute` |
| POST | `…/recruitment/handoffs/{id}/confirm-transfer` | Konfirmasi → kasus onboarding + draf kontrak | `HiringHandoff:Execute` |
| POST | `…/onboarding-cases/{id}/first-day-attendance` | Catat hadir hari pertama | `WorkforceOnboardingCase:CompleteItem` |
| POST | `…/onboarding-cases/{id}/items/{itemId}/complete` | Selesaikan butir | `WorkforceOnboardingCase:CompleteItem` |
| PUT | `…/onboarding-cases/{id}/coordinator` | Tetapkan koordinator | `WorkforceOnboardingCase:Reassign` |
| POST | `…/onboarding-cases/{id}/declare-ready` | Nyatakan Siap Kerja | `WorkforceOnboardingCase:DeclareReady` |
| POST | `…/onboarding-access-requests/{id}/complete` | Selesaikan akses IT | `WorkforceOnboardingAccessRequest:Complete` |
| PUT | `…/clinical-preceptorships/{id}/preceptor` | Tetapkan preceptor | `WorkforcePreceptorship:Manage` |
| POST | `…/clinical-preceptorships/{id}/declare-independent` | Nyatakan mandiri | `WorkforcePreceptorship:Manage` |
| POST / DELETE | `…/onboarding-templates`, `…/onboarding-templates/{id}` | Buat / hapus template uji | `WorkforceOnboardingTemplate:Create/Delete` |
| PUT | `…/lifecycle-settings` | Simpan pengaturan | `WorkforceLifecycleSetting:Update` |

#### Corporate / Human Resource / Lifecycle Management / Employment Contracts · Probation · Initial Contract Batch

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/employment-contracts/{id}/record-signed` | Catat kontrak ditandatangani + pindaian | `WorkforceEmploymentContract:MarkSigned` |
| POST | `…/employment-contracts/{id}/decisions` | Ajukan keputusan perpanjang/ubah status (T16) | `WorkforceEmploymentContract:SubmitDecision` |
| POST | `…/probations/{id}/assessments` | Ajukan penilaian masa percobaan (T15) | `WorkforceProbation:Submit` |
| POST | `…/initial-contract-batches`, `/{id}/rows`, `/{id}/cancel` | Draf batch, tambah baris, batalkan | `WorkforceInitialContractBatch:Create` / `Update` / `Cancel` |

Persetujuan T15/T16: layar Kotak Persetujuan (`/hr/workflow/approval-inbox`), izin `ApprovalInbox:Approve`.

#### Corporate / Human Resource / Workforce Core / Personnel Action Order · Initial Placement Batch · Employee Profile Change Administration

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/personnel-action-orders` | Buat SK (Mutasi/Rotasi/Promosi/Perubahan Atasan/umum) | `HrdPersonnelActionOrder:Create` |
| POST | `…/personnel-action-orders/{id}/attachments` | Unggah pindaian SK | `HrdPersonnelActionOrder:Update` |
| POST | `…/personnel-action-orders/{id}/submit` | Ajukan | `HrdPersonnelActionOrder:Update` |
| POST | `…/personnel-action-orders/{id}/approve` | Setujui (bukan pembuat/pengaju) | `HrdPersonnelActionOrder:Approve` |
| POST | `…/workforce-core/initial-batches/validate` | Validasi batch tanpa simpan | `HrdInitialPlacementBatch:Read` |
| POST | `…/employee-profile-changes/on-behalf` | Ajukan perubahan data atas nama pegawai | `EmployeeProfileChange:Create` |
| POST | `…/employee-profile-changes/{id}/start-verification`, `/verifications/{vid}/decision`, `/approve`, `/apply` | Verifikasi → setujui → terapkan | `EmployeeProfileChange:Update` |

#### HR Attendance - Official Duty · HR Services - Document Issuance & Verification

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `api/v1/corporate/human-resource/attendance-management/official-duties` | Ajukan Surat Tugas | `OfficialDutyRequest:Create` |
| POST | `…/official-duties/{id}/approve` | Setujui Surat Tugas | `OfficialDutyRequest:Approve` |
| POST | `api/v1/corporate/hrd/services/documents/request` | Mohon Surat Keterangan | `EmployeeDocumentIssuance:Request` |
| POST | `…/documents/{id}/cb-approve`, `…/{id}/authorize-issue` | Persetujuan C&B, otorisasi terbit | `EmployeeDocumentIssuance:ApproveDraft` / `Issue` |

#### Corporate / Human Resource / Lifecycle Management / Resignation Administration · Retirement Administration · Offboarding Handover · Exit Clearance

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/lifecycle-management/resignation-requests` | Buat pengunduran diri atas nama pegawai | `ResignationRequest:Create` |
| POST | `…/resignation-requests/{id}/approve`, `/{id}/handoff` | Setujui, serahkan ke pemberhentian | `ResignationRequest:Approve/Handoff` |
| POST | `…/lifecycle-management/retirements`, `/{id}/approve`, `/{id}/handoff` | Kasus pensiun, setujui, serahkan | `RetirementAdministration:Create` / `Approve` / `Handoff` |
| POST / PUT | `…/handovers/{id}/tasks`, `/tasks/{taskId}/submit`, `/tasks/{taskId}/verify`, `/{id}/complete` | Tugas serah terima pekerjaan | `OffboardingHandoverAdministration:ManageTasks` / `SubmitTask` / `VerifyTask` / `Finalize` |
| PUT / POST | `…/exit-clearances/{id}/checklist`, `/{id}/verify-finance`, `/{id}/complete` | Clearance pegawai keluar | `ExitClearance:Update` / `Update` / `Complete` |

#### Corporate - HRD Employee Separation & PP35 Severance · Corporate - HRD Multi-Department Exit Clearance & Asset Handover

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `api/v1/hrd/separations` | Buat pemberhentian (PHK) | `EmployeeSeparation:Initiate` |
| POST | `…/separations/{separationId}/calculate-severance`, `/approve-severance` | Hitung dan setujui pesangon | `EmployeeSeparation:CalculateSeverance` / `ApproveSeveranceFinance` |
| PUT | `api/v1/hrd/exit-clearance/checklists/{checklistId}/signoff` | Tanda tangan checklist bagian | `MultiDeptExitClearance:SignoffChecklist` |
| POST | `api/v1/hrd/exit-clearance/{clearanceProcessId}/complete` | Selesaikan clearance 5 bagian | `MultiDeptExitClearance:Finalize` |

Nama izin dibaca dari atribut `[AccessPermission]` tiap controller pada 11 Des 2026.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | 40 langkah S-01–S-40 di Chrome headed | Semua berhasil sesuai kolom "Berhasil bila" |
| 2 | Galat selama uji | 0 respons 5xx, 0 galat JavaScript halaman, 0 teks "Request failed with status code" |
| 3 | Uji negatif di dalam rantai | Dodi gugur seleksi; pembuat penawaran tidak bisa menyetujui; baris batch untuk pegawai berkontrak ditolak |
| 4 | Pemeriksaan DB baca-saja di akhir | Per tabel: +5 pelamar, +5 lamaran, +3 penawaran, +3 MCU, +1 talent pool, +3 serah terima, +3 onboarding, +5 kontrak (3 awal + R1 + PKWTT), +1 masa percobaan, ≥5 SK, +1 surat tugas, +1 surat keterangan, +3 pemberhentian, +3 clearance |
| 5 | Bila ada perbaikan kode | ESLint file berubah, unit test dibanding HEAD, `npm run build` (frontend) / build cepat (backend), uji ulang langkah yang gagal |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Perencanaan Strategis SDM (membuat Pengajuan Kebutuhan Tenaga baru) | Grup menu lain; `REQ-000001` kursi #1 dan `REQ-000002` sudah cukup |
| Fast-track Talent Pool ke lowongan baru | Tidak ada kursi formasi Perawat IGD yang tersisa sesudah Rani |
| Isi master uraian tugas, golongan gaji, jabatan | Master Data, bukan Siklus Kepegawaian |
| Penolakan (Tolak) di setiap persetujuan | Uji ini membuktikan jalur sukses; jalur tolak sudah diuji 25 Nov (CDA-2026-000003/4) |
| Tampilan ponsel 390 px | Sudah lulus 1 Des; diulang hanya bila ada perubahan tampilan |
| Persetujuan `ICB-2026-000001` | Keputusan Hartini (maker-checker data nyata), bukan data uji |
| Perbaikan perhitungan kursi Permintaan Rekrutmen (`JobRequisitionService.cs:173`) | Dicatat sebagai temuan; diperbaiki bila Anda minta |

---

## 10. Hasil implementasi

Dijalankan 11 Desember 2026 di Chrome headed (CDP 9344) dengan akun nyata yudha (pembuat), hartini (penyetuju), endang/kepala unit, dan superadmin (wawancara klinis dan petugas bagian clearance, karena belum ada akun uji per bagian). Backend :7184 diganti agen beberapa kali dengan build berisi perbaikan (terakhir `%TEMP%\qbe-skc-1211g`).

### 10.1 Hasil per langkah

| Langkah | Hasil | Bukti (data nyata di DB dev) |
| --- | :---: | --- |
| S-01–S-08 Rekrutmen & Seleksi | PASS 8/8 | JRQ-000002 (kursi #1 REQ-000001), VAC-000002 + VAC-000001 terbit, CAN-20261211-0001..0005, 4 lolos seleksi/Dodi gugur, wawancara HR + klinis, OFR-20261211-0001..0003 disetujui hartini 2 tahap (persetujuan sendiri ditolak 403), MCU-20261211-0001..0003 Laik, Bima ke Talent Pool |
| S-09 Serah terima | PASS sesudah [PLAN-REPAIR-030](plan-repair/plan-repair-030-serah-terima-onboarding-gagal-akun-departemen-kosong.md) | ONB-2026-000001..3, CTR-2026-000001..3 |
| S-10 Butir onboarding | PASS 19/19 sesudah [PLAN-REPAIR-031](plan-repair/plan-repair-031-onboarding-butir-otomatis-template-dan-kepala-unit.md) | Kepala unit IGD/Farmasi + izin onboarding (disetujui pengguna) |
| S-11 Akses, preceptor, daftar kerja | PASS | — |
| S-12 Nyatakan Mandiri | **Terblokir** | Hanya Kepala Unit (HRD-DEC-087); Kepala Ruangan belum punya izin `WorkforcePreceptorship` — menunggu persetujuan izin |
| S-13 Kontrak pertama | PASS | 3 kontrak Aktif + pindaian; masa percobaan Rani s.d. 10 Mar 2027 |
| S-14 Siap Kerja | PASS | 3 kasus Siap Kerja; data master pegawai EMP-RSMMC-00061..00063 lewat [PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING.md](PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING.md) |
| S-15–S-17 | PASS | Template TPL-UJI-1211 dibuat + 2 butir lalu dinonaktifkan |
| S-18 Masa percobaan | PASS | PBA-2026-000002, Rani Lulus |
| S-19 / S-20 Keputusan kontrak | PASS | CDA-2026-000005 → CTR-2026-000002-R1 (Wulan perpanjang); CDA-2026-000006 → CTR-2026-000003-R1 (Hadi diangkat PKWTT) |
| S-21 Batch kontrak awal | PASS | Draf + batal ICB-2026-000003 |
| S-22 Perpindahan Unit | PASS | SK-RSMMC-20261211-0001 Diterapkan: Rani IGD → Instalasi Rawat Inap |
| S-23 Rotasi & Promosi | PASS | SK-…-0002 Rotasi (Perawat IGD → Perawat Rawat Inap), SK-…-0003 Promosi (→ Kepala Ruangan) |
| S-24 Atasan Langsung | PASS | SK-…-0004 Perubahan Atasan Rani → Cahyo Pamungkas (Kepala Keperawatan; Endang sudah atasan sebelumnya); layar Atasan Langsung menampilkan relasi baru |
| S-25 Uraian Tugas | PASS sesudah [PLAN-REPAIR-032](plan-repair/plan-repair-032-pemilih-pegawai-25-pertama-dan-uraian-tugas-500.md) M1/M2 | Jabatan efektif tampil; master uraian tugas Kepala Ruangan memang belum ada |
| S-26 Batch Penempatan Awal | PASS | Rani/Wulan/Hadi "Dilewati – sudah memiliki jabatan aktif"; batch tetap 2 |
| S-27 SK umum | PASS | SK-…-0005 Penugasan Sementara (Plt) Hadi Diterapkan |
| S-28 Surat Tugas | PASS sesudah PLAN-REPAIR-032 M1 | SPT-000001 Disahkan (14 Des 08.00 – 15 Des 16.00 WIB) |
| S-29 Surat Keterangan | PASS sesudah PLAN-REPAIR-032 M3 | SK-AKTIF/RSQ-SDM/XII/2026/00002 Terbit + PDF |
| S-30 Perubahan Data | **Terblokir** | EPC-RSMMC-20261211-0001 tersimpan **Draft**; tombol "Mulai Verifikasi HRD" hanya untuk status Diajukan; aksi keputusan verifikasi/setujui/terapkan belum ada di layar (lihat 10.3 B) |
| S-31 Dokumen Administrasi | PASS (temuan minor) | SK, Surat Tugas, Surat Keterangan tampil; nomor SK tertulis "Draf SK (belum bernomor)" |
| S-32 Penempatan Organisasi | PASS (catatan) | Riwayat tampil; daftar tidak punya kolom unit sehingga IGD → Rawat Inap tidak terlihat |
| S-33 / S-34 | PASS | Riwayat jabatan dan peristiwa mutasi/rotasi/promosi tercatat |
| S-35 Akhir Kontrak | PASS | Kontrak & keputusan Wulan/Hadi tampil |
| S-36 Pengunduran Diri | PASS | RES-20261211101048-… Handoff Selesai → SEP-20261211101119-… (Resignation, efektif 11 Jan 2027) + EXC draf |
| S-37 Serah Terima Pekerjaan | **Terblokir** | Berkas serah terima hanya terbentuk dari Template Offboarding; master itu kosong dan tidak punya layar/endpoint (lihat 10.3 C) |
| S-38 Pensiun | PASS | RET-202612-0001 Handoff Selesai → SEP-202612-0003 (Retirement, efektif 31 Jan 2027) + EXC-202612-0001 |
| S-39 PHK | PASS sesudah PLAN-REPAIR-032 M4 | SEP-202612-0005 (PHK setelah SP 3, efektif 10 Jan 2027), clearance 5 bagian, pesangon Rp 6.678.571,43 disahkan keuangan |
| S-40 Clearance | PASS 3/3 | Wulan (matriks 5 tanda tangan bagian → Selesai, kunci payroll terbuka), Rani & Hadi (aspek departemen → disahkan hartini → Selesai). Penandatanganan oleh akun tanpa hak bagian ditolak 403 (aturan benar) |

**Ringkasan: 37 PASS, 3 terblokir, 0 gagal terbuka.** Status pegawai Rani/Wulan/Hadi masih ACTIVE karena tanggal efektif pemberhentian Januari 2027 — perubahan status pada tanggal efektif belum bisa diverifikasi hari ini.

### 10.2 Masalah yang diperbaiki selama uji

| Masalah | Penyebab | Perbaikan | Hasil uji ulang |
| --- | --- | --- | --- |
| Serah terima onboarding 409 | Akun pegawai baru dibuat dengan departemen `Guid.Empty` | [PLAN-REPAIR-030](plan-repair/plan-repair-030-serah-terima-onboarding-gagal-akun-departemen-kosong.md) | 3/3 PASS |
| Onboarding tidak bisa Siap Kerja | Butir otomatis template tidak dinilai; unit tanpa kepala unit/izin | [PLAN-REPAIR-031](plan-repair/plan-repair-031-onboarding-butir-otomatis-template-dan-kepala-unit.md) | 19/19 PASS |
| Pegawai baru tidak muncul di form SK/Resign/Pensiun/PHK | Rekrutmen tidak pernah membuat data master pegawai | [PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING.md](PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING.md) (disetujui pengguna) | Lihat bagian 10 dokumen itu |
| Pegawai baru tidak bisa dipilih di Surat Tugas / Uraian Tugas / Surat Keterangan | Pemilih hanya memuat 25 pegawai pertama, tanpa pencarian server | PLAN-REPAIR-032 M1 | S-25, S-28, S-29 PASS |
| Uraian Tugas 500 | Tanggal acuan Kind Unspecified ke kolom timestamptz | PLAN-REPAIR-032 M2 | S-25 PASS |
| Surat Keterangan tidak bisa terbit (500) | HTML disimpan ke kolom `jsonb` | PLAN-REPAIR-032 M3 | S-29 PASS |
| PHK tidak bisa diajukan (500) | Tanggal Kind Unspecified ke timestamptz; `WorkforceProfileId` diisi ID pegawai | PLAN-REPAIR-032 M4 | S-39 PASS |

### 10.3 Temuan sedang (belum diperbaiki — perlu keputusan pengguna)

| No | Temuan | Penyebab | Usulan |
| --- | --- | --- | --- |
| A | Sesudah SK Mutasi, penempatan **jabatan** Rani tetap ber-unit IGD (Uraian Tugas menampilkan IGD); SK Rotasi/Promosi menyalin unit lama itu | `WorkforceCore/Services/HrdPersonnelActionOrderService.cs:721` memakai `activePos.OrganizationUnitId` sebagai cadangan, bukan unit penempatan organisasi aktif; SK Mutasi tidak memperbarui penempatan jabatan. Sudah ada di HEAD | Plan & Repair: unit/departemen penempatan jabatan baru mengikuti penempatan organisasi aktif/baru; Mutasi tanpa perubahan jabatan ikut menutup & membuka penempatan jabatan dengan unit baru |
| B | Perubahan Data atas nama pegawai tersimpan Draft dan tidak bisa dilanjutkan dari layar SDM | `EmployeeProfileChangeService.CreateOnBehalfDraftAsync` menyimpan `Draft`; layar hanya punya "Mulai Verifikasi HRD", padahal HRD-DEC-052 / `PROFILE_CHANGE_IS_TRANSACTION_PAGE` meminta Verifikasi, Setujui, Tolak, Minta Revisi, Terapkan | Plan & Repair: on-behalf langsung diajukan lewat integrasi workflow + aksi transaksi di modal rincian (endpoint backend sudah ada) |
| C | Serah Terima Pekerjaan tidak pernah terbentuk | `ResignationLifecycleHandoffService` hanya membuat checklist bila ada `MstOffboardingTemplate`; tabel kosong dan tidak ada layar/endpoint pengelolanya | Pilih: (1) layar master Template Offboarding, atau (2) checklist bawaan saat template tidak ada |
| D | S-12 Nyatakan Mandiri | Kepala Ruangan tidak punya izin `WorkforcePreceptorship` | Tambah izin lewat Akses Role (butuh persetujuan pengguna) |

### 10.4 Temuan minor (dicatat, uji tetap berjalan)

1. Opsi Permintaan Rekrutmen di form lowongan tidak menampilkan nomor JRQ.
2. Teks "skema rubrik backend tertunda" dan kode "(VR-REC-16 …)" tampil ke pengguna.
3. Tombol Setujui offer tampil untuk pembuatnya (server menolak 403); nama penyetuju tersimpan sebagai email; dua tahap persetujuan offer bisa oleh orang yang sama.
4. Toast "FitDenganCatatan" dan "Pendampingan klinis: NotAssigned" (nilai enum mentah).
5. Tanggal akhir PKWT kontrak +1 hari dibanding offer (2027-12-11 vs 2027-12-10).
6. Label butir preceptor template "Pegawai / Atasan Langsung"; template onboarding tidak bisa dihapus; "Nyatakan Mandiri" tampil untuk SDM padahal ditolak server.
7. `JobRequisitionService.cs:173` menghitung kursi terisi; Batal Bergabung hanya sebelum hadir (keputusan 10 planning pegawai otomatis tidak berlaku).
8. SK Penugasan Sementara (Plt) tanpa unit/jabatan tujuan tetap diterima dan "Diterapkan" tanpa perubahan apa pun.
9. Dokumen Administrasi: SK bernomor tampil "Draf SK (belum bernomor)", NIK "-", judul "Penempatan" — `administrative-documents-view.jsx:124` membaca `orderNumber`/`employeeCode`/`targetPositionTitle`, DTO mengirim `actionOrderNumber`/`profileCode`/`targetPositionName`.
10. Penempatan Organisasi tanpa kolom unit; penempatan yang diganti di hari yang sama tampil "11 Des 2026 – 10 Des 2026".
11. Riwayat Kepegawaian menampilkan "TemporaryAssignment"/"ManagerChange" dan "Perubahan Status: Tidak tercatat"; Surat Tugas menampilkan status "Cancelled".
12. Nomor Surat Keterangan …/00001 dan SEP-202612-0004 terpakai oleh percobaan yang gagal sebelum perbaikan (nomor dinaikkan di luar transaksi).
13. Nomor resign/pemberhentian/clearance jalur resign berbentuk `RES-/SEP-/EXC-yyyyMMddHHmmss-<guid>`, berbeda dengan jalur pensiun/PHK (`SEP-202612-0003`).
14. Tanggal pensiun normal di form terisi 11 Mar 2026 padahal daftar calon 12 Mar 2026 (konversi `toISOString` UTC).
15. Inisiasi PHK oleh akun tanpa izin (yudha) ditolak 403 tanpa pesan apa pun di modal; alasan "PHK Setelah SP 3" tidak memeriksa adanya SP 3.
16. Daftar PHK: kolom Pegawai/NIP "-" (API daftar pemisahan tidak mengirim nama); status persetujuan PHK tetap "Menunggu" walau pesangon disahkan dan clearance selesai; tombol Clearance di daftar PHK tidak memilih berkas yang diklik.
17. Banner "Gembok Payroll: TERBUKA – clearance selesai 100%" tampil sebelum clearance selesai; ada dua sistem clearance (matriks PHK dan Exit Clearance Karyawan) dengan aturan berbeda.

### 10.5 Perubahan data, izin, dan server selama uji

- **Izin (disetujui pengguna):** Kepala Ruangan & Kepala Instalasi Farmasi + `WorkforceOnboardingCase: Read, CompleteItem` dan `Employee: Read`.
- **Data penempatan (disetujui pengguna):** penempatan kepala unit apt. Wulan Sari Dewi → Departemen Farmasi; Ns. Endang Purwanti → IGD.
- **Data uji di DB dev** (semua ber-nama "Uji Siklus"/nomor 11 Des 2026): lowongan VAC-000002, 5 pelamar, 3 offer/MCU, 3 kasus onboarding, 3 profil + pegawai EMP-RSMMC-00061..00063 beserta salinan STR/dokumen/MCU/alamat, kontrak & keputusan, SK-RSMMC-20261211-0001..0005, SPT-000001, surat keterangan, EPC-RSMMC-20261211-0001 (Draft), resign/pensiun/PHK + clearance, template TPL-UJI-1211 (nonaktif). Pembersihan perlu rencana dan izin tulis DB terpisah sebelum go-live.
- **Berkas unggahan uji:** `Storage/uploads/human-resource/workforce/…`, `uploads/human-resource/lifecycle/…`, `App_Data/human-resource-attachments/…` (tidak dilacak git; sebaiknya ditambahkan ke `.gitignore`, bukan dihapus manual).
- **Server milik agen:** backend :7184 dari `%TEMP%\qbe-skc-1211g`, frontend `npm run dev` :3000.

### 10.6 Uji ulang langkah terblokir (14 Desember 2026)

Temuan A–D dan 17 temuan minor diperbaiki lewat PLAN-REPAIR-033 s.d. 037, lalu diuji ulang live. Rincian: [PLAN-REPAIR-038](plan-repair/plan-repair-038-uji-ulang-live-perbaikan-033-037.md).

| Langkah | Hasil |
| --- | --- |
| S-30 Perubahan Data | PASS — diajukan, diverifikasi, disetujui, dan langsung Diterapkan |
| S-37 Serah Terima Pekerjaan | PASS — OFB-202612-0001 Selesai 100%; petugas SDM menyerahkan atas nama Rani, hartini memverifikasi |
| S-12 Nyatakan Mandiri | PASS — Rani (oleh endang) dan Wulan (oleh kepala instalasi farmasi) Siap Mandiri |

**Seluruh 40 langkah kini PASS.**

### 10.7 Uji lanjutan pilihan form yang belum tercakup (15 Desember 2026)

Dijalankan di Chrome headed dengan 12 pegawai uji baru (EMP-RSMMC-00065 s.d. 00076, tanpa akun login) dan satu pegawai hasil rekrutmen baru (Yoga). Pembuat yudha, penyetuju hartini, penilai endang. Skrip `test-with-agy/scripts/skc-1215-*.mjs`.

| Menu | Yang diuji | Hasil | Bukti |
| --- | --- | :---: | --- |
| Batch Penempatan Awal | Buat → ajukan → setujui → eksekusi; pembuat tidak bisa menyetujui | PASS sesudah M1 | BATCH-INIT-20261215-0002 |
| Batch Data Awal Kontrak | Buat → ajukan → setujui sampai kontrak terbentuk; pegawai berkontrak, pegawai di batch lain, dan baris ganda ditolak | PASS sesudah M2–M4 | ICB-2026-000004, ICB-2026-000005 |
| Perjanjian Kerja | Koreksi Kontrak sampai diterapkan; koreksi tidak sah ditolak | PASS sesudah M5 | CCA-2026-000002 |
| Akhir Kontrak | Tidak Diperpanjang sampai pemberhentian dan clearance selesai | PASS sesudah M6 | CDA-2026-000007, SEP-202612-0008, EXC-202612-0003 |
| Masa Percobaan | Tidak Lulus sampai pemberhentian; tanpa bukti ditolak | PASS | PBA-2026-000003, SEP-202612-0017 |
| Surat Keputusan | Demosi sampai diterapkan | PASS | SK-RSMMC-20261215-0001 |
| Pensiun | Dini, Medis, Khusus sampai handoff | PASS sesudah M9 | RET-202612-0002 s.d. 0004 |
| Pemberhentian | Mengundurkan Diri, Kontrak Berakhir, Pensiun, Pelanggaran Berat, Meninggal Dunia: inisiasi → pesangon → otorisasi; pemberitahuan < 30 hari dan pemberhentian ganda ditolak | PASS sesudah M6–M8 | SEP-202612-0010 s.d. 0014 |

M1–M9 merujuk ke [PLAN-REPAIR-044](plan-repair/plan-repair-044-uji-create-lanjutan-batch-kontrak-clearance-pesangon.md).

**Catatan jalannya uji:** koreksi pertama Dina (CCA-2026-000001, PKWT tanpa tanggal berakhir) adalah uji tolak yang ternyata diterima, lalu ikut disetujui oleh skrip. Kontraknya sudah dikembalikan lewat CCA-2026-000002.
