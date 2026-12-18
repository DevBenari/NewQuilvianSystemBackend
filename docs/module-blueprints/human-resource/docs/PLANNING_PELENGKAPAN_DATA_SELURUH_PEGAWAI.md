# Planning — Pelengkapan Data Seluruh Pegawai (kontrak, akun, jadwal, atasan, RS & unit penempatan)

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengelolaan Tenaga Kerja (Workforce Core), layar Kesiapan Data Pegawai |
| Repository terdampak | `NewQuilvianSystemBackend` (aturan atasan pimpinan tertinggi + 2 endpoint Lengkapi RS & Unit + opsional form Tambah Pegawai) dan `QuilvianSystemFrontendDev` (modal Lengkapi RS & Unit + tautan Lengkapi). Sebagian besar pekerjaan adalah **pengisian data lewat menu resmi**, bukan kode |
| Status | Sebagian selesai (11 Desember 2026) — Fase 2, 3, 4, 6 & Fase 1 non-approval selesai; menunggu persetujuan Bu Hartini (`ICB-2026-000001` & `ICB-2026-000002`) serta restart backend/frontend untuk Fase 5 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |
| Dokumen terkait | `PLANNING_KESIAPAN_DATA_PEGAWAI.md` (layar ini), `plan-repair/plan-repair-029-kesiapan-data-pegawai-tautan-lengkapi.md` |

---

## 1. Latar belakang

Layar **Kesiapan Data Pegawai** (`/hr/workforce-core/data-readiness`) menilai 8 butir per pegawai aktif
(`HrdWorkforceDataReadinessService.cs:541-566`). Per 11 Desember 2026 hasilnya: **51 pegawai aktif, baru 4
lengkap** (Hartini, Yudha, Endang, Novi), 47 belum. Pemilik ingin seluruh pegawai tercatat kontraknya dan
data lainnya terisi.

Analisis membaca DB dev `QuilvianNewDevHamzah` (baca-saja) dengan aturan yang sama persis dengan penilai
backend.

### 1.1 Kondisi per butir

| Butir | Belum beres | Siapa | Penyebab di data |
| --- | ---: | --- | --- |
| Kontrak / SK berlaku | **44** | 40 pegawai (semua departemen) | Kontrak sudah disiapkan di **Batch Kontrak Awal `ICB-2026-000001`** (40 baris, semua valid: 28 PKWTT + 12 PKWT), diajukan 10 Des oleh Yudha, **masih menunggu persetujuan Kepala Bagian SDM (Hartini)**. Sebelum disetujui, kontraknya belum dibuat |
| | | Galih, Rizky | Perpanjangan sudah disetujui (`CDA-2026-000001/000002`), kontrak lanjutan `…-R1` dibuat tetapi masih **Draf**. Kontrak lama berakhir 10 Des / 5 Des. Penjadwal hanya mengaktifkan kontrak berstatus **Signed** (`HrdEmploymentLifecycleSchedulerService.cs:102-111`), jadi kontrak baru tidak pernah aktif sampai tanda tangannya dicatat |
| | | Desi, Siska | Kontrak berakhir 30 Nov / 20 Nov dengan status **Berakhir Tanpa Keputusan**. Perpanjangan Desi ditolak 2× (`CDA-2026-000003/000004`). Keputusan baru tidak bisa dibuat untuk kontrak yang sudah lewat (`HrdEmploymentContractService.cs:671-677`, VR-ONB-35) |
| Akun login | **7** | Desi, Galih, Bagas, Rosa, Rizky, Siska, Taufan (perawat rawat inap) | Pegawai uji skenario kontrak 25 Nov dibuat tanpa akun |
| Jadwal | **12** | 5 kepala unit baru (Wulan/Farmasi, Rahmat/Pendaftaran, Teguh/Penunjang, Ratih/Rekam Medis, Andi/TI) + 7 perawat di atas | Kepala unit diangkat 10 Des **sesudah** roster terbit; 7 perawat tidak dimasukkan roster trial Keperawatan. Semua roster lain berlaku s.d. **31 Jan 2027** |
| Atasan langsung | **1** | Direktur Utama (dr. Hendra) | Pimpinan tertinggi memang tidak punya atasan di dalam RS, tetapi penilai selalu menganggap "Belum ada" (`HrdWorkforceDataReadinessService.cs:655-660`) |
| Saldo cuti 2026 | **1** | Galih | Masa kerjanya genap 12 bulan **hari ini** (TMT 11 Des 2025), periode hak cuti 2026 dibuka sebelum itu |
| Penempatan: RS & unit | **50** (tanda "!") | 41 "RS & unit belum diisi", 8 "Unit belum diisi", 1 "RS belum diisi" (Siti/IGD). Hanya Mira yang lengkap | Lihat 1.2 |
| TMT | 0 | — | Sudah dirapikan 10 Des |
| STR/SIP | — | Semua "Tidak wajib" | Aturan STR/SIP per jabatan masih 0 baris (`MstCredentialingRequirement`), data izin 0 baris |

Catatan: butir berstatus "Sebagian" (tanda "!", misalnya RS & unit) tetap dihitung terisi pada kolom
**Lengkap**, sehingga Hendra tampil 5/7. Tanda "!" tetap muncul sampai RS dan unit benar-benar terisi.

### 1.2 Temuan yang menghalangi pengisian

| No | Temuan | Bukti | Jenis |
| ---: | --- | --- | --- |
| T1 | **RS & unit penempatan tidak punya jalur isi.** Penempatan utama aktif tidak boleh diubah langsung ("Mutasi unit wajib melalui SK"), Batch Penempatan Awal menolak pegawai yang sudah punya penempatan, dan SK Kepegawaian hanya untuk satu pegawai per dokumen. Untuk 50 pegawai berarti 50 SK mutasi palsu hanya untuk mengisi kolom kosong | `WfpOrganizationAssignmentController.cs:278-281`, `HrdInitialPlacementBatchService.cs:162,373`, `HrdPersonnelActionOrder.cs:23` | Rusak (tidak ada jalan) |
| T2 | **Akar masalah RS & unit:** form Tambah/Ubah Pegawai hanya punya Departemen + Jabatan; penempatan utama dibuat tanpa RS dan unit, jadi setiap pegawai baru pasti "RS & unit belum diisi" | `EmployeeController.cs:2374-2440` (`EnsureWorkforcePrimaryOrganizationAssignmentAsync`), DTO hanya `PrimaryDepartmentId`/`PrimaryPositionId` | Kurang ideal |
| T3 | **Tombol "Lengkapi" Penempatan** membuka tab Penempatan Organisasi; menyimpan perubahan penempatan utama ditolak server (T1) | `workforce-data-readiness-constants.js:106` | Rusak |
| T4 | **Tombol "Lengkapi" Kontrak** membuka tab Riwayat Kontrak; tambah kontrak di sana sengaja ditolak 409 `CONTRACT_MANAGED_BY_LIFECYCLE` | `workforce-data-readiness-constants.js:109`, `WfpContractHistoryController.cs:409` | Rusak |
| T5 | Master unit belum mencakup semua tempat kerja: **tidak ada unit Direksi, unit Finance, dan Instalasi Rawat Jalan** (Perawat Rawat Jalan tidak punya ruangan). "Unit Makan" tercatat milik departemen Finance padahal di bawah Instalasi Rawat Inap | `MstOrganizationUnit` 13 baris | Data |
| T6 | Direktur Utama selalu dihitung "Atasan belum ada" | `HrdWorkforceDataReadinessService.cs:655` | Kurang ideal |

### 1.3 Contoh di rumah sakit

**Hari ini:** Bu Hartini membuka Kesiapan Data Pegawai menjelang go-live dan melihat 47 dari 51 pegawai
merah. Ia klik "Lengkapi" pada kontrak Inez (Apoteker) dan masuk ke tab Riwayat Kontrak yang menolak
penyimpanan. Ia klik "Lengkapi" pada penempatan dan mendapat pesan "wajib melalui SK Mutasi", padahal
Inez tidak pindah ke mana pun, hanya ruangannya belum dicatat.

**Sesudah:** Bu Hartini menyetujui satu batch kontrak di Kotak Masuk Persetujuan, sehingga 40 kontrak
tercatat sekaligus. Ia klik **Lengkapi RS & Unit**, pilih *Farmasi → RS Metropolitan Medical Centre →
Departemen Farmasi*, lalu tiga apoteker terisi dalam satu klik. Daftar akhirnya menunjukkan 51/51 lengkap.

---

## 2. Tujuan

Seluruh 51 pegawai aktif berstatus **lengkap tanpa tanda "!"** di Kesiapan Data Pegawai, dengan
pengisian lewat menu resmi (berjejak di aplikasi). Pegawai baru berikutnya juga tidak lagi lahir dengan
RS dan unit kosong.

---

## 3. Gambaran layar

Tombol baru di kepala layar Kesiapan Data Pegawai (tampil bila memegang `WfpOrganizationAssignment:Update`):

```text
┌ Kesiapan Data Pegawai ───────────────────────────── [Lengkapi RS & Unit] ┐
│ 51 pegawai aktif · 4 lengkap · 47 belum                                  │
└──────────────────────────────────────────────────────────────────────────┘
```

Modal (lebar seperti modal detail yang sudah ada; di ponsel menjadi satu kolom):

```text
┌ Lengkapi RS & Unit Penempatan ──────────────────────────────────────── ✕ ┐
│ Hanya mengisi RS/unit yang masih kosong. Pindah unit tetap lewat SK.     │
│                                                                          │
│ Departemen *     [ Keperawatan (22 belum lengkap)              ▾ ]       │
│ Rumah sakit *    [ Metropolitan Medical Centre Hospital        ▾ ]       │
│ Unit / ruangan * [ Instalasi Rawat Inap                        ▾ ]       │
│                                                                          │
│ Pegawai yang diisi                                       [✓] Pilih semua │
│ [✓] Ns. Contoh Perawat A      Perawat Rawat Inap    RS & unit kosong     │
│ [✓] Contoh Bidan B            Bidan                 RS & unit kosong     │
│ [ ] Contoh Perawat C          Perawat IGD           RS & unit kosong     │
│ [ ] Contoh Perawat D          Perawat Rawat Jalan   RS & unit kosong     │
│                                                                          │
│                                     [Batal]  [Simpan untuk 2 pegawai]    │
└──────────────────────────────────────────────────────────────────────────┘
```

- Pilihan pegawai otomatis tercentang untuk jabatan yang paling banyak; centang lain bisa diatur.
  Departemen campuran (Keperawatan) cukup diisi beberapa kali dengan unit yang berbeda.
- Sesudah simpan: toast "2 pegawai dilengkapi, 0 dilewati" lalu daftar dimuat ulang.
- Tombol **Lengkapi** pada butir Penempatan di modal detail pegawai membuka modal ini dengan departemen
  pegawai itu sudah terpilih.

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Kontrak 40 pegawai | **Bu Hartini sendiri** menyetujui `ICB-2026-000001` di Kotak Masuk Persetujuan (aturan pembuat–pemeriksa; agen tidak boleh menyetujui atas nama Hartini). Sesudah itu agen memeriksa 40 kontrak benar-benar tercipta | Pengguna memberi izin eksplisit agar agen login sebagai Hartini (sebelumnya ditolak penjaga keamanan) |
| 2 | Galih & Rizky (perpanjangan disetujui, kontrak `-R1` masih Draf) | **Catat tanda tangan** (`record-signed`) dengan berkas PDF contoh di menu Kontrak Kerja, sehingga status Signed lalu aktif | Biarkan sebagai data skenario "lupa tanda tangan" (tetap merah) |
| 3 | Desi & Siska (kontrak habis tanpa keputusan) | **Batch Kontrak Awal kedua `ICB-2026-000002`** berisi 2 baris PKWT 1 tahun yang melanjutkan seri (Desi mulai 1 Des 2026, Siska 21 Nov 2026), disetujui Hartini. Paling sederhana untuk data dev | (a) Desi diakhiri hubungan kerjanya lewat Pemisahan Pegawai karena perpanjangan sudah ditolak 2×, yang lebih sesuai praktik RS; (b) hapus keduanya sebagai data uji |
| 4 | Akun 7 perawat | Tombol **Buat Akun Login** yang sudah ada (sandi awal = tanggal lahir, wajib ganti saat login pertama) | — |
| 5 | Jadwal 5 kepala unit baru | **Jadwal tetap "Jadwal Default RSMMC"** (jam kantor, tanpa shift), mulai 11 Des 2026 | Masukkan ke roster kantor departemennya masing-masing |
| 6 | Jadwal 7 perawat rawat inap | Tambahkan ke **roster Keperawatan** (pola yang sama dengan trial) s.d. 31 Jan 2027 lewat layar Roster; bila roster terbit tidak bisa ditambah anggota, buat roster susulan untuk 7 orang | Jadwal tetap sementara (kurang tepat untuk perawat shift) |
| 7 | Atasan Direktur Utama | **Aturan baru di penilai:** pegawai tanpa atasan yang berada di puncak pohon atasan (membawahi paling banyak pegawai, hanya satu orang) dinilai **"Tidak berlaku — pimpinan tertinggi"**. Tanpa migration, tanpa master baru | Tambah penanda "jabatan puncak" di master Jabatan (perlu migration) |
| 8 | Cara mengisi RS & unit (T1) | **Fitur baru "Lengkapi RS & Unit"** (bagian 3): hanya mengisi kolom RS/unit yang **kosong** pada penempatan utama, tidak mengubah departemen, jabatan, atau tanggal, dan tercatat di log. Ini pelengkapan data, bukan mutasi, sehingga **tidak menggantikan HRD-DEC-047/048**: pindah unit tetap wajib SK | (a) 50 SK Mutasi satu per satu; (b) SQL langsung ke DB (cepat tetapi tidak ada jejak di aplikasi dan tidak bisa dipakai klien) |
| 9 | Unit yang belum ada (T5) | Tambah 3 unit lewat menu **Struktur Organisasi**: *Direksi* (Direktorat, tingkat 1), *Departemen Finance*, *Instalasi Rawat Jalan* (di bawah Departemen Keperawatan). "Unit Makan" tidak diubah | Direktur ditempatkan di Direktorat Pelayanan Medis; Perawat Rawat Jalan dimasukkan Instalasi Rawat Inap |
| 10 | RS untuk semua pegawai | **Metropolitan Medical Centre Hospital (SITE-MMC-001)**, satu-satunya RS operasional yang dipakai unit | — |
| 11 | Pemetaan unit | Tabel 5.2 | Disesuaikan pengguna sebelum Fase 5 |
| 12 | Tombol "Lengkapi" Kontrak (T4) | Buka **Kontrak Kerja** (`/hr/lifecycle/employment-contracts`) | Buka Batch Kontrak Awal |
| 13 | Akar masalah T2 (pegawai baru) | **Ya, dikerjakan (Fase 6):** pilihan *Rumah sakit* dan *Unit/ruangan* (opsional) di form Tambah Pegawai, diisi ke penempatan utama saat pegawai **dibuat** | Tunda; pegawai baru dilengkapi lewat fitur keputusan 8 |
| 14 | Saldo cuti Galih | Tombol **Buka Periode** 2026 sekali lagi (idempoten, hanya menambah yang belum punya saldo) | — |
| 15 | STR/SIP | **Tidak diaktifkan pada tahap ini.** Begitu aturan dibuat, ±25 tenaga klinis langsung merah sampai nomor & masa berlaku izin asli diisi; data asli belum ada | Buat aturan + isi izin contoh sekarang |

---

## 5. Isi

| No | Bagian | Isi | Sumber layar / endpoint | Izin |
| ---: | --- | --- | --- | --- |
| 1 | Persetujuan batch kontrak | Setujui `ICB-2026-000001` (dan `-000002` bila keputusan 3 disetujui) | Kotak Masuk Persetujuan `/hr/workflow/approval-inbox` | Hak penyetuju langkah `T18_SDM` (Kepala Bagian SDM) |
| 2 | Batch kontrak kedua | Buat batch, 2 baris, ajukan (Yudha) | `/hr/lifecycle/initial-contract-batches` | `HrdInitialContractBatch` Create/Submit |
| 3 | Tanda tangan kontrak `-R1` | Catat tanda tangan Galih & Rizky | `/hr/lifecycle/employment-contracts` → `POST …/employment-contracts/{id}/record-signed` | izin Kontrak Kerja yang sudah ada |
| 4 | Akun login | 7 perawat | Tombol Buat Akun Login → `POST master-data/employees/{id}/user-account` | `Employee:Update` |
| 5 | Jadwal | 5 jadwal tetap + 7 anggota roster | Penugasan Jadwal Kerja / Roster | izin penjadwalan yang sudah ada |
| 6 | Aturan pimpinan tertinggi | Penilai atasan | `HrdWorkforceDataReadinessService` | — (baca-saja) |
| 7 | Lengkapi RS & Unit | Modal + 2 endpoint baru | bagian 7, Fase 3 | `HrdWorkforceDataReadiness:Read` (opsi), `WfpOrganizationAssignment:Update` (simpan) |
| 8 | Unit baru | 3 unit | Struktur Organisasi | izin master organisasi |
| 9 | Form Tambah Pegawai | 2 pilihan opsional | Master Data Pegawai | `Employee:Create` |

### 5.1 Aturan Lengkapi RS & Unit (backend, ditiru di form)

| Aturan | Pesan |
| --- | --- |
| Rumah sakit dan unit wajib dipilih | "Rumah sakit dan unit wajib dipilih." |
| Rumah sakit aktif; unit aktif dan milik rumah sakit tersebut | "Unit tidak berada di rumah sakit yang dipilih." |
| 1–200 pegawai per simpan, tidak boleh ganda | "Pilih 1 sampai 200 pegawai." |
| Hanya penempatan **utama yang berlaku hari ini**; pegawai tanpa penempatan dilewati | dilewati: "Tidak ada penempatan utama berlaku." |
| Kolom yang **sudah terisi tidak ditimpa** (RS terisi → hanya unit yang diisi, dan sebaliknya). Bila keduanya sudah terisi, dilewati | dilewati: "Sudah lengkap; pindah unit lewat SK Mutasi." |
| Bila RS sudah terisi dan berbeda dari RS unit yang dipilih → dilewati | dilewati: "RS penempatan berbeda dengan RS unit." |
| Departemen dan jabatan tidak diubah; unit boleh dari departemen lain (contoh: Perawat IGD departemen Keperawatan di Instalasi Gawat Darurat yang milik departemen Medis, sama seperti hasil SK Siti) | — |
| Satu transaksi; tiap baris yang diubah dicatat `UpdateBy/UpdateDateTime` + log `WfpOrganizationAssignment.CompleteSiteUnit` | — |

### 5.2 Pemetaan unit yang diusulkan (data dev, 51 pegawai)

| Departemen | Jabatan | Unit | Jumlah |
| --- | --- | --- | ---: |
| Direksi | Direktur Utama | **Direksi** (baru) | 1 |
| Farmasi | semua | Departemen Farmasi | 3 |
| Finance | semua | **Departemen Finance** (baru) | 2 |
| Human Resource | semua | Departemen Human Resource | 9 |
| Keperawatan | Kepala Keperawatan | Departemen Keperawatan | 1 |
| Keperawatan | Kepala Ruangan, Perawat Rawat Inap, Bidan | Instalasi Rawat Inap | 15 |
| Keperawatan | Perawat IGD | Instalasi Gawat Darurat (Siti sudah, tinggal RS) | 3 |
| Keperawatan | Perawat Rawat Jalan | **Instalasi Rawat Jalan** (baru); Mira tetap Instalasi Rawat Inap sesuai SK | 3 (+1) |
| Pendaftaran | semua | Departemen Pendaftaran | 3 |
| Penunjang Medis | semua | Departemen Penunjang Medis | 5 |
| Rekam Medis | semua | Departemen Rekam Medis | 3 |
| Teknologi Informasi | semua | Departemen Teknologi Informasi | 2 |
| | | **Total** | **51** |

### 5.3 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Tidak memegang `WfpOrganizationAssignment:Update` | Tombol Lengkapi RS & Unit dan tombol Lengkapi pada butir Penempatan disembunyikan |
| Departemen tanpa pegawai yang RS/unitnya kosong | Tidak muncul di pilihan departemen |
| Direktur Utama tanpa atasan | Butir Atasan "Tidak berlaku", tidak dihitung pada kolom Lengkap (6/6) |
| Ada pegawai lain tanpa atasan | Pegawai itu tetap "Belum ada"; hanya satu orang di puncak yang "Tidak berlaku" |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/DTOs/WorkforcePlacementCompletionDtos.cs` | Request/response opsi dan simpan |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/Services/WorkforcePlacementCompletionService.cs` | Aturan 5.1 |
| `NewQuilvianSystemBackend/Tests/…/WorkforcePlacementCompletionTests.cs` | Uji aturan 5.1 + pimpinan tertinggi |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-placement-modal.jsx` | Modal bagian 3 |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/Services/HrdWorkforceDataReadinessService.cs` | `EvaluateManager`: status Tidak berlaku untuk pimpinan tertinggi (keputusan 7) |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/Controllers/HrdWorkforceDataReadinessController.cs` | 2 endpoint baru (Fase 3) |
| `NewQuilvianSystemBackend/Program.cs` | Daftarkan service baru (+1 baris) |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/MasterData/Workforce/{DTOs,Controllers/EmployeeController.cs}` | Fase 6: `HospitalSiteId`/`OrganizationUnitId` opsional pada tambah pegawai, diteruskan ke penempatan utama **hanya saat dibuat** |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-view.jsx` | Tombol kepala + modal |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-detail-modal.jsx` | Lengkapi Penempatan membuka modal |
| `QuilvianSystemFrontendDev/src/lib/constants/hr/workforce-core/workforce-data-readiness-constants.js` | Aksi Penempatan → `quickAction`, Kontrak → `path /hr/lifecycle/employment-contracts` |
| `QuilvianSystemFrontendDev/src/lib/services/hr/workforce-data-readiness-service.js` | 2 fungsi service |
| `QuilvianSystemFrontendDev/src/style/hr/workforce-core/workforce-data-readiness.module.css` | Gaya daftar centang modal |
| Form Tambah Pegawai (Fase 6, berkas dipastikan saat implementasi) | 2 pilihan opsional |
| `QuilvianSystemFrontendDev/tests/unit/workforce-data-readiness.test.mjs` | Disesuaikan: aksi Penempatan dan Kontrak berubah |

Tidak ada migration: semua kolom (`HospitalSiteId`, `OrganizationUnitId`) sudah ada di `WfpOrganizationAssignment`.

---

## 7. Urutan pengerjaan

### Fase 1 — Data lewat menu resmi, tanpa kode (bisa mulai hari ini)

Setiap penulisan ke DB dev dilakukan lewat API/layar aplikasi dengan izin pengguna.

1. **Pengguna (sebagai Hartini)** menyetujui `ICB-2026-000001` → agen memeriksa 40 kontrak tercipta dan
   menjalankan ulang hitungan Kesiapan Data.
2. Agen membuat akun login 7 perawat (keputusan 4).
3. Agen mencatat tanda tangan kontrak `-R1` Galih & Rizky (keputusan 2), lalu memeriksa apakah kontrak
   langsung aktif atau menunggu penjadwal harian.
4. Agen membuat `ICB-2026-000002` untuk Desi & Siska dan mengajukannya sebagai Yudha; **pengguna (sebagai
   Hartini)** menyetujui (keputusan 3).
5. Agen memberi jadwal tetap 5 kepala unit dan memasukkan 7 perawat ke roster Keperawatan (keputusan 5–6).
6. Agen menekan Buka Periode 2026 untuk Galih (keputusan 14).
7. Agen menambah 3 unit di Struktur Organisasi (keputusan 9).

Hasil yang diharapkan: tinggal tanda "!" RS & unit (50 pegawai) dan Direktur tanpa atasan.

### Fase 2 — Aturan pimpinan tertinggi (backend)

1. `EvaluateManager` menerima himpunan "pimpinan tertinggi". Satu orang dipilih dari pegawai **tanpa**
   relasi atasan yang membawahi (langsung/tidak langsung) pegawai terbanyak; seri → tidak ada yang dipilih.
2. Status `NotApplicable`, nilai "Tidak berlaku", keterangan "Pimpinan tertinggi; pengajuannya disetujui
   di luar atasan langsung."
3. Uji: Direktur → Tidak berlaku; kepala unit tanpa atasan → tetap Belum ada.

### Fase 3 — Lengkapi RS & Unit (perlu backend baru)

#### Corporate / Human Resource / Workforce Core / Workforce Data Readiness

Base URL: `api/v1/corporate/human-resource/workforce-data-readiness`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `placement-completion/options` | Departemen yang punya pegawai dengan RS/unit kosong (beserta jumlah), daftar RS aktif, unit aktif per RS, dan pegawai per departemen (nama, jabatan, kolom yang kosong) | `HrdWorkforceDataReadiness:Read` |
| POST | `placement-completion` | Body `{ hospitalSiteId, organizationUnitId, employeeIds[] }` → mengisi kolom kosong sesuai 5.1; respons `{ updatedCount, skipped[{ employeeId, fullName, reason }] }` | `WfpOrganizationAssignment:Update` |

Endpoint yang sudah ada dan dipakai apa adanya: `GET summary`, `GET /`, `GET {employeeId}` (grup yang sama).

1. DTO + service + 2 action + registrasi.
2. Uji backend aturan 5.1 (kolom terisi tidak ditimpa, unit beda RS ditolak, penempatan tidak berlaku
   dilewati, batas 200).
3. Modal frontend + service + tombol kepala + aksi Lengkapi Penempatan.

### Fase 4 — Tautan Lengkapi Kontrak

1. Aksi Kontrak → `path: "/hr/lifecycle/employment-contracts"`, label "Buka Kontrak Kerja".
2. Sesuaikan unit test.

### Fase 5 — Isi RS & unit 51 pegawai memakai fitur Fase 3

1. Isi sesuai tabel 5.2, departemen demi departemen (12 kali simpan).
2. Periksa layar: target **51/51 lengkap, tanpa tanda "!"**.

### Fase 6 — Form Tambah Pegawai (mencegah kekosongan berulang)

1. Backend: `HospitalSiteId`, `OrganizationUnitId` opsional pada request tambah pegawai; divalidasi
   seperti 5.1; diteruskan ke penempatan utama **hanya saat pegawai dibuat**. Ubah pegawai tidak menyentuh
   kedua kolom, sehingga hasil SK tidak tertimpa (jebakan 10 Des: sinkronisasi penempatan saat ubah
   pegawai).
2. Frontend: dua pilihan di form Tambah Pegawai; Unit difilter menurut RS.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | Build backend cepat (scratch OutDir) + uji `WorkforceDataReadinessTests` dan uji baru | Lulus |
| 2 | ESLint file FE yang berubah | Tanpa error baru |
| 3 | Unit test FE dibanding HEAD | Tidak ada test baru yang gagal; `workforce-data-readiness.test.mjs` disesuaikan |
| 4 | `npm run build` | Berhasil |
| 5 | Uji browser headed (superadmin + Yudha) | Modal: pilih departemen → simpan → toast + baris hilang dari daftar belum lengkap; kolom terisi tidak ditimpa; tombol tersembunyi untuk akun tanpa izin |
| 6 | Lebar ponsel 390 px | Modal satu kolom, tanpa scroll horizontal |
| 7 | Hitung ulang DB (baca-saja) sesudah Fase 5 | 51 pegawai: kontrak berlaku 51 (Novi "segera berakhir" 31 Des tetap dianggap terisi), akun 51, jadwal 51, RS+unit 51, atasan 50 + 1 tidak berlaku |
| 8 | Regresi | Tambah/Ubah Pegawai (Fase 6) tidak mengubah penempatan hasil SK (Mira, Siti); layar Payroll Kelengkapan Data tidak terpengaruh |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Aturan & data STR/SIP | Keputusan 15: tunggu data izin asli |
| Data gaji (butir opsional "Data gaji") | Bukan butir wajib layar ini; menyangkut nominal gaji asli |
| Roster Februari 2027 dst. | Pekerjaan operasional bulanan; semua roster berlaku s.d. 31 Jan 2027 dan akan bertanda "Segera habis" mulai 18 Jan 2027 |
| Periode hak cuti 2027 | Pengaturan sekali isi di panel layar yang sama; dibuka akhir Desember |
| Penyetuju pengajuan Direktur Utama | Keputusan 7 hanya mengubah penilaian kelengkapan; alur persetujuan cuti Direktur tetap seperti sekarang |
| Perpanjangan kontrak Novi (berakhir 31 Des 2026) | Skenario uji perpanjangan yang masih berjalan |
| Merapikan "Unit Makan" (departemen Finance di bawah Rawat Inap) | Tidak memengaruhi kelengkapan; perlu konfirmasi pemilik data |

---

## 10. Hasil implementasi (11 Desember 2026)

### 10.1 Status per fase

| Fase | Status | Ringkasan hasil |
| --- | --- | --- |
| Fase 1 (data lewat API resmi) | **Sebagian selesai** | 7 akun login perawat dibuat (200); 5 jadwal tetap kepala unit dibuat mulai 11 Des 2026 (200); Periode Hak Cuti 2026 dibuka untuk Galih (`totalGranted = 1`); 3 unit baru (`Direksi`, `Departemen Finance`, `Instalasi Rawat Jalan`) dibuat (200); kontrak Rizky `-R1` ditandatangani dan langsung `Active` (200); batch kedua `ICB-2026-000002` (Desi & Siska) dibuat dan diajukan oleh Yudha (200); roster susulan Keperawatan (`11 Des 2026–31 Jan 2027`) diterbitkan dengan shift untuk Bagas, Rosa, Rizky, Taufan (201). **Tertahan menunggu tindakan pengguna/restart:** persetujuan Bu Hartini atas `ICB-2026-000001` (40 pegawai) & `ICB-2026-000002` (Desi & Siska), `record-signed` Galih `-R1` (terkena bug urutan `UPDATE IsCurrent` di `WfpContractHistoryWriteService.cs`, sudah diperbaiki di kode dan menunggu restart backend), serta penambahan shift Desi, Siska, Galih setelah kontrak aktif (tertahan VR-SCH-05). |
| Fase 2 (pimpinan tertinggi) | **Selesai (kode + uji)** | `HrdWorkforceDataReadinessService.ResolveTopLeaderProfileIdsAsync` + `EvaluateManager` mengembalikan `NotApplicable` ("Tidak berlaku") untuk satu pimpinan puncak tanpa atasan; kasus seri tetap `Missing`. |
| Fase 3 (Lengkapi RS & Unit) | **Selesai (kode + uji)** | DTO `WorkforcePlacementCompletionDtos.cs`, service `WorkforcePlacementCompletionService.cs` (aturan 5.1 + transaksi + log `WfpOrganizationAssignment.CompleteSiteUnit`), 2 endpoint di `HrdWorkforceDataReadinessController.cs`, registrasi di `Program.cs`, serta modal frontend `workforce-data-readiness-placement-modal.jsx` + tombol kepala + aksi detail. |
| Fase 4 (tautan Kontrak) | **Selesai (kode + uji)** | Aksi butir Kontrak diarahkan ke `/hr/lifecycle/employment-contracts` dengan label "Buka Kontrak Kerja"; unit test `workforce-data-readiness.test.mjs` diperbarui. |
| Fase 5 (isi RS & unit 51 pegawai) | **Menunggu restart server** | Server backend (`dotnet run --no-build`) dan frontend standalone (`node .next/standalone/server.js` di port 3710) milik pengguna tidak dimatikan. Setelah server dijalankan ulang dengan kode baru, Fase 5 dapat langsung dijalankan memakai fitur Fase 3. |
| Fase 6 (Form Tambah Pegawai) | **Selesai (kode + uji)** | `CreateEmployeeRequest` & `EmployeeController.CreateEmployee` menerima `HospitalSiteId` dan `OrganizationUnitId` opsional (diteruskan ke penempatan utama hanya saat dibuat; `UpdateEmployee` tidak menyentuh keduanya). Frontend `employee-editor-utils.jsx` & `use-master-data-employee-editor.jsx` menambahkan pilihan RS & Unit (terfilter menurut RS) khusus mode Tambah. |

### 10.2 Penyimpangan / temuan tambahan saat eksekusi

1. **Bug `WfpContractHistoryWriteService.ActivateContractAsync` (temuan nyata saat Fase 1.3):** mencatat tanda tangan Galih `-R1` gagal 400 (`DbUpdateException`) karena EF Core menonaktifkan `IsCurrent = false` pada kontrak lama dan mengaktifkan `IsCurrent = true` pada kontrak baru dalam satu `SaveChangesAsync()` sehingga urutan `UPDATE` bisa membentur unique partial index PostgreSQL. Sudah diperbaiki dengan flush `SaveChangesAsync()` sebelum mengaktifkan kontrak baru.

### 10.3 Hasil pengujian

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build` backend (scratch OutDir, `-p:SkipMigrationMetadata=true`) | **Lulus** — 0 error |
| Unit test backend (`WorkforceDataReadinessTests` + `WorkforcePlacementCompletionTests`) | **Lulus** — 15/15 PASS, 0 gagal |
| ESLint seluruh file frontend yang berubah | **Lulus** — 0 error (0 warning pada file baru `workforce-data-readiness-placement-modal.jsx`) |
| Pemeriksa CSS (`check-css-usage.mjs`) pada 3 file JSX Kesiapan Data | **Lulus** — 0 temuan |
| Unit test frontend `workforce-data-readiness.test.mjs` | **Lulus** — 10/10 PASS |
| Live browser testing di tab Antigravity (`http://localhost:3000`, akun Yudha, 14 Des 2026) | **Lulus — 6/6 TC PASS**: TC-01 muat & ringkasan (54 aktif · 8 lengkap · 46 belum), TC-02 `dr. Hendra Kusuma, MARS` Atasan langsung = `Tidak berlaku` (skor `5/6`), TC-03 aksi Kontrak (`Buka Kontrak Kerja`) & Penempatan (`Lengkapi` → modal terbuka dengan departemen terpilih), TC-04 modal Lengkapi RS & Unit (`200 OK`, 9 departemen, 3 RS, 16 unit termasuk 3 unit baru, auto-centang jabatan terbanyak, validasi P2 kosong unit tanpa POST), TC-05 responsif ponsel `390×844` (1 kolom, tanpa overflow horizontal), TC-06 Form Tambah Pegawai bagian `04 Penempatan Organisasi` memuat RS & Unit/Ruangan terfilter |
| Kondisi live DB dev per 11 Des 2026 (sebelum persetujuan Hartini & restart server) | 51 aktif · 8 lengkap (naik dari 4) · Akun kurang 0 (turun dari 7) · Saldo cuti 2026 kurang 0 (turun dari 1) · Jadwal kurang 3 (turun dari 12; sisa Desi, Siska, Galih menunggu kontrak aktif) · Kontrak kurang 43 (turun dari 44) |
