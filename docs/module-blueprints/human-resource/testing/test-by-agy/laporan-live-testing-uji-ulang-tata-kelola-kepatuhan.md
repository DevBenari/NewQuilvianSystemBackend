# Laporan Live Browser Testing — Uji Ulang Tata Kelola & Kepatuhan (Antigravity Built-in Browser)

| Field | Nilai |
| --- | --- |
| Tanggal Pengujian | 18 Desember 2026 |
| Modul | Sumber Daya Manusia — Tata Kelola & Kepatuhan (K3RS, Hubungan Industrial, Kompetensi & Kredensial, Pemantauan Kinerja Klinis) |
| Lingkungan Uji | Frontend `http://localhost:3000` (`HamzahV2`, commit `3a24c8bf6` + `PLAN-REPAIR-052`), Backend `https://localhost:7184` (`MHamzah`, commit `3efdbd16` + `PLAN-REPAIR-052`, dibangun dengan `dotnet build -p:SkipMigrationMetadata=true` tanpa migrasi), Database Dev `QuilvianNewDevHamzah` |
| Metode Pengujian | Live Browser Testing visual & interaktif lewat **Browser Bawaan Antigravity** (ditampilkan langsung di layar), diikuti rekonsiliasi & verifikasi enkripsi baca-saja (`SELECT`) pada PostgreSQL |
| Dokumen Rujukan | [PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md](../../docs/PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md), [plan-repair-051](../../docs/plan-repair/plan-repair-051-uji-create-tata-kelola-kepatuhan.md), & [plan-repair-052](../../docs/plan-repair/plan-repair-052-rekredensial-spk-rkk-dan-temuan-uji-ulang.md) |
| Status Keseluruhan | **LULUS 30/30 LANGKAH (pasca-perbaikan & uji ulang [plan-repair-052](../../docs/plan-repair/plan-repair-052-rekredensial-spk-rkk-dan-temuan-uji-ulang.md) pada 18 Desember 2026)** — M1 (`KK-07b`/`KK-08`), M2 (`KN-06`), dan M3 (`KN-04`) seluruhnya **PASS** |

---

## 1. Ringkasan Eksekutif

Pengujian ulang (*live browser re-test*) ini membuktikan bahwa seluruh **33 perbaikan pada `plan-repair-051`** yang sebelumnya diuji pada backend terpisah `:7185` kini **benar-benar berjalan pada backend utama `:7184` dan frontend `:3000`** dengan data nyata dan akun operasional rumah sakit.

| Kelompok | Kode Langkah | Hasil | Catatan Utama & Bukti Dokumen |
| --- | --- | :---: | --- |
| **D. K3RS** | `K3-01` s.d. `K3-08` | **PASS (8/8)** | `NS-20261218-19D7`, `EXP-20261218-4F22`, `MCU-20261218-BCE6`, `VAC-20261218-A519`, `TTR-20261218-0001`, `RST-20261218-36D5`, `RTW-20261218-A6C3`, `RAD-202612-0003`, `KAK-20261218-167B`. Seluruh 8 catatan klinis baru terenkripsi `DP1:` di DB. |
| **C. Hubungan Industrial** | `HI-01` s.d. `HI-08` | **PASS (8/8)** | `INC-202612-0003` & `0004`, `BAP-HRD-2026-0005` & `0006`, `SP1/HRD/12/2026/0003`, `SKORS/HRD/202612/0003` (dipulihkan), `GRV-202612-0003` (1.462 huruf utuh), `WB-202612-0002` (terenkripsi `DP1:`, tanpa kebocoran), `BIP-2026-0002` (`Sepakat`). Proteksi M24 menolak skorsing insiden Novi (`HTTP 422`). |
| **A. Kompetensi & Kredensial** | `KK-01` s.d. `KK-08` | **PASS (8/8 pasca `PLAN-REPAIR-052`)** | `SIP-DR-2026-18101` (pilihan dokter M25 lulus), `SIP-PRW-2026-18102` → `SIP-PRW-2026-18199`, `APP-CRED-202612-0003` (filter profesi M27 lulus), `BAP/KOMKEP/XII/2026/003`, `SPK/RSQ-DIRUT/XII/2026/0003`. Sempat gagal `HTTP 409` di putaran awal `KK-07b`; setelah perbaikan M1 di [plan-repair-052](../../docs/plan-repair/plan-repair-052-rekredensial-spk-rkk-dan-temuan-uji-ulang.md), tanda tangan Dirut (`HTTP 200`), *upsert* tunggal `CPC-RSMMC-00003` (`2026-12-18` s.d. `2029-12-18`), unduh PDF SPK & RKK `0003` (`HTTP 200`), dan verifikasi QR publik semuanya **PASS**. |
| **B. Pemantauan Kinerja Klinis** | `KN-01` s.d. `KN-06` | **PASS (6/6)** | `OPPE-2027-S1` (tepat **12 dokter aktif**), rapor dr. Bagus disahkan (Peer Review `32`, Komposit `80`, Grade `B`, terkunci), `FPPE-202612-0002` (pilihan 12 dokter M31 lulus!, 2 kasus tersamarkan `PSEUDO-...`, putusan `Lolos — Mandiri` oleh dr. Hendra), Rapor Komposit & Konsol SIMRS M33 lulus. |
| **E. Sapuan, M28, Dasbor, & Ponsel** | `S-01` + `M28` | **PASS** | `28/28` rute bebas `5xx`/`404`/blank/`AxiosError`; angka 2 dasbor (HI & K3RS) **100% cocok dengan DB**; M33 booster tampil manusiawi; M28 email login Bima tetap utuh; `11/11` layar + `7/7` modal ponsel `390 px` tanpa horizontal overflow. |

**Hasil Pemeriksaan Error Fatal:** **0 galat HTTP `5xx`**, **0 blank screen**, dan **0 kebocoran pesan `Request failed with status code` / `Network Error`** di seluruh rangkaian uji.

---

## 2. Alur Proses Bisnis dan Contoh Konkret Rumah Sakit yang Terbukti

### 2.1 K3RS — Perawat Tertusuk Jarum hingga Kembali Bekerja (RTW)
1. **Trigger (Pajanan Cito):** Perawat (`Rani Uji Siklus`) melapor tertusuk jarum pukul 08.00 melalui **Layanan Saya › Tombol Darurat Tertusuk Jarum** (`/portal/health/panic`). Sistem menerbitkan `NS-20261218-19D7` dan mengirim notifikasi nyata ke 2 petugas K3RS.
2. **Pemberian Obat Pencegahan (PPP):** Dokter K3RS membuka Konsol Tertusuk Jarum (`/hrd/occupational-health/needlestick`). Jam pemberian sebelum kejadian (`07.00`) ditolak form; jam valid (`09.00`) tersimpan dengan regimen ARV dan catatan medis terenkripsi `DP1:`.
3. **Pemantauan Serologi & Privasi Medis:** Dokter mencatat hasil serologi bulan ke-1 (`Non-Reaktif`) untuk `EXP-20261218-4F22`; jadwal kontrol otomatis bergeser ke bulan ke-3 (`18 Mar 2027`). Saat Kepala Bagian SDM (`Hartini`) membuka layar yang sama, kolom hasil klinis tidak muncul sama sekali.
4. **Pembatasan Shift Malam & Kunci Roster:** SDM menerbitkan surat pembatasan `RST-20261218-36D5` (dilarang shift malam s.d. 1 Jan 2027). Pemeriksaan kelayakan jadwal malam untuk 21 Des 2026 menolak penjadwalan dengan menyebut nomor `RST-20261218-36D5`.
5. **Return to Work (RTW):** Dokter menyatakan perawat `Laik Tugas Penuh` (`RTW-20261218-A6C3`), catatan fisik tersimpan terenkripsi pada rekam klinis, status surat berubah menjadi `Dicabut`, dan pemeriksaan shift malam kembali `Boleh Dijadwalkan`.

### 2.2 Hubungan Industrial — Insiden, BAP, SP 1, Banding, hingga Skorsing & Pemulihan
1. **Pelaporan Insiden:** Staf SDM (`Yudha`) melaporkan insiden perilaku berisiko `Bima Uji Siklus` (`INC-202612-0003`) dan insiden *Human Error* `Novi Ariyanti` dengan nomor audit KMKP (`INC-202612-0004`).
2. **Investigasi & BAP:** Kepala Bagian SDM (`Hartini`) membentuk tim pemeriksa minimal 2 orang (`Hartini` + `Endang`) dan mencatat BAP `BAP-HRD-2026-0005` (rekomendasi `SP 1`) dan `BAP-HRD-2026-0006` (rekomendasi `Pembinaan` → `Selesai Tanpa Sanksi`).
3. **Penerbitan SP & Just Culture:** Percobaan memberi SP pada insiden *Human Error* Novi dan percobaan menerbitkan `SP 3` tanpa `SP 2` keduanya ditolak dengan `HTTP 422`. `SP1/HRD/12/2026/0003` terbit sah berlaku 6 bulan (`18 Jun 2027`).
4. **Banding Pegawai & Putusan Direktur:** Bima membaca SP di **Layanan Saya › Pengaduan**, mengajukan banding, lalu Direktur Utama (`dr. Hendra`) memutus tolak banding. Alasan putusan beserta nama pemutus tampil kembali di layar Bima.
5. **Skorsing & Proteksi M24:** Percobaan menskors Novi atas insiden tanpa sanksi ditolak `HTTP 422`. Skorsing hanya diterbitkan untuk Bima (`SKORS/HRD/202612/0003`), skorsing ganda ditolak `HTTP 422`, lalu Bima dipulihkan (`Dipulihkan`) sehingga tidak ada akun terkunci tertinggal.

### 2.3 Kompetensi & Kredensial — Perjalanan STR/SIP hingga Rekredensial 3-Tahunan
1. **STR/SIP & PSV:** Yudha mendaftarkan SIP untuk dokter `dr. Bambang Sudiro, Sp.PD` (`SIP-DR-2026-18101` — membuktikan M25 pada `:7184`) dan `Rani Uji Siklus` (`SIP-PRW-2026-18102`), lalu Hartini memverifikasi PSV dan memperpanjang SIP Rani menjadi `SIP-PRW-2026-18199`.
2. **Pengajuan Mandiri & Filter Profesi (M27):** Bima yang belum punya SIP ditahan di form. Novi mengajukan `Rekredensial` ke Komite Keperawatan (`APP-CRED-202612-0003`) dan hanya melihat butir keperawatan (`CPC-RSMMC-00003`), bukan butir dokter.
3. **Panel Mitra Bestari & Sidang Pleno:** Yudha menunjuk `Endang` dan `Rani` (percobaan menunjuk diri sendiri atau apoteker ditolak `HTTP 422`). Saat baru 1 penilaian masuk, tombol sahkan pleno milik Kepala Keperawatan (`Cahyo`) terkunci (`disabled`). Setelah 2 penilaian masuk, Cahyo mengesahkan pleno `BAP/KOMKEP/XII/2026/003`.
4. **SPK-RKK & Temuan Bug Baru (`KK-07b`):** Hartini menyusun draf `SPK/RSQ-DIRUT/XII/2026/0003`. Namun saat `dr. Hendra` mengklik **Tandatangani**, backend mengembalikan **`HTTP 409 Conflict`** karena perawat Novi sudah memiliki baris aktif `CPC-RSMMC-00003` di tabel `WfpClinicalPrivilege`. Dampak klinis di rumah sakit: **semua proses Rekredensial 3-tahunan nakes yang memperpanjang kewenangan lama akan gagal ditandatangani Direktur Utama** sebelum perbaikan dilakukan (rincian di Bagian 4).

### 2.4 Pemantauan Kinerja Klinis — OPPE, FPPE, dan Rapor Komposit Rekredensial
1. **OPPE Semester I 2027:** Hartini membuka periode `OPPE-2027-S1` (`60%` SIMRS + `40%` Peer Review) dan menyiapkan rapor tepat bagi **12 dokter aktif**. `dr. Bambang` menghitung ulang SIMRS, membuka lembar *peer review* dengan audit kerahasiaan `HTTP 200` (M30), memberi nilai `4 — Baik` (skor `32`), dan memfinalisasi rapor `dr. Bagus` (Skor Komposit `80`, Grade `B`, terkunci).
2. **FPPE & Proctoring:** Hartini memilih `dr. Bagus` dan proctor senior `dr. Bambang` dari daftar 12 dokter (M31 lulus!), menerbitkan `FPPE-202612-0002`. Dua kasus dicatat dengan nomor RM tersamarkan (`PSEUDO-01DFD9EB-20261218` & `PSEUDO-A9DDA275-20261218`), diverifikasi `2/2` oleh `dr. Bambang`, dan disahkan `Lolos — Mandiri` oleh `dr. Hendra`.

---

## 3. Rincian Hasil Uji per Test Case (Hierarki Risiko P0–P5)

| Kode | Prioritas | Skenario Uji | Uji Tolak / Data Ngasal | Status | Bukti Aktual |
| --- | :---: | --- | --- | :---: | --- |
| `K3-01a` | P0 | Lapor tertusuk jarum (`raniUji`) | Form kosong → tombol `disabled` | **PASS** | `NS-20261218-19D7` (`HTTP 201`), pesan menyebut 2 petugas K3RS diberi tahu |
| `K3-01b` | P0 | Pemberian PPP dokter (`superadmin`) | Jam `07:00` (< `08:00`) → `disabled` + validasi | **PASS** | `HTTP 200`, jam `09:00` persisten pasca-reload |
| `K3-02` | P0/P1 | Serologi bulan 1 & privasi SDM | Kolom/teks klinis tersembunyi bagi `hartini` | **PASS** | `EXP-20261218-4F22` (`Non-Reaktif`), jadwal berikut `18 Mar 2027` |
| `K3-03a` | P0/P1 | Jadwal MCU & filter profil risiko (`hartini`) | Form kosong `disabled`; `hartini` 0 tombol hasil | **PASS** | `MCU-20261218-BCE6` (`Bima Uji Siklus`), filter Darah vs Radiasi bekerja |
| `K3-03b` | P0 | Hasil MCU panjang 1.506 huruf (`superadmin`) | Pasca-simpan tombol `Catat Hasil` hilang (anti-ganda) | **PASS** | `HTTP 200`, `FTW-MCU-20261218-EB21` terenkripsi `DP1:` |
| `K3-04a` | P0 | Pengesahan kelaikan kerja (`superadmin`) | Tanpa No. Reg Hiperkes → tombol `disabled` | **PASS** | `HTTP 200`, `FTW-20261218-B055` (`DP1:`), dokter baca `profilaksis ARV` |
| `K3-04b` | P1 | Privasi rekam kesehatan SDM (`hartini`) | 0 tombol `Sahkan`, 0 teks `profilaksis ARV` | **PASS** | Hanya status `Laik dengan Pembatasan` & banner pembatasan tampil |
| `K3-05` | P0/P1 | Vaksin Hep B & Titer 6 (`hartini` → `raniUji`) | Vaksin ED lampau / tanpa batch → `disabled` | **PASS** | `VAC-20261218-A519`, `TTR-20261218-0001`; portal tampil `6 mIU/mL` (bukan 150) |
| `K3-06a` | P0/P1 | Pembatasan shift malam & cek roster (`hartini`) | >180 hari & tanggal terbalik → `disabled` | **PASS** | `RST-20261218-36D5`; cek shift malam menolak dengan nomor surat |
| `K3-06b` | P0/P1 | Asesmen RTW & pencabutan (`superadmin`) | Cek shift malam kembali `Boleh Dijadwalkan` | **PASS** | `RTW-20261218-A6C3`, catatan fisik tersimpan `DP1:` (M22) |
| `K3-07` | P0/P1 | Dosis radiasi TLD (`hartini`) | `101 mSv` tidak terpotong ke 100 (M32); periode ganda `HTTP 400` | **PASS** | `RAD-202612-0003` (`3 mSv`), akumulasi `9 mSv` (`Lewat Batas Kuartal`) |
| `K3-08` | P0 | Kecelakaan kerja KAK/PAK (`yudha`) | Baru 1 investigator → `disabled` | **PASS** | `KAK-20261218-167B` (`DP1:`), `Rincian` tampil utuh pasca-reload (M5) |
| `HI-01` | P0 | Pelaporan 2 insiden (`yudha`) | 49 huruf `disabled`; tanpa KMKP `disabled` | **PASS** | `INC-202612-0003` (Bima), `INC-202612-0004` (Novi) |
| `HI-02` | P0/P1 | Investigasi & BAP (`hartini`) | 1 pemeriksa `disabled`; tanpa pembelaan `disabled` | **PASS** | `BAP-HRD-2026-0005` (`SP 1`), `BAP-HRD-2026-0006` (`Pembinaan`), terkunci |
| `HI-03` | P0/P1 | Penerbitan SP 1 (`hartini`) | Human Error Novi `HTTP 422`; SP 3 tanpa SP 2 `HTTP 422` | **PASS** | `SP1/HRD/12/2026/0003`, berlaku 6 bulan s.d. `18 Jun 2027` |
| `HI-04a/b/c` | P0/P1 | Baca SP, Banding, Putusan Dirut, Baca Hasil | Alasan banding & putusan kosong → `disabled` | **PASS** | Putusan tolak oleh `dr. Hendra Kusuma, MARS` terbaca di portal Bima |
| `HI-05` | P0/P1 | Skorsing Bima & Pemulihan (`hartini`) | Insiden Novi tanpa sanksi `HTTP 422` (M24); 181 hari `disabled`; ganda `HTTP 422` | **PASS** | `SKORS/HRD/202612/0003` terbit lalu langsung `Dipulihkan` |
| `HI-06a/b/c` | P0/P1 | Keluhan 1.500 huruf & mediasi 2x | Kosong `disabled`; Yudha 0 tab Keluhan Pegawai | **PASS** | `GRV-202612-0003` (1.462 huruf utuh), 2 mediasi terbaca Novi |
| `HI-07a/b` | P0/P1 | Whistleblowing rahasia (`novi` → `direkturUtama`) | Pendek `disabled`; Yudha 0 tab; nama Novi tersembunyi | **PASS** | `WB-202612-0002` (`DP1:`, tanpa kebocoran teks), jejak buka `dr. Hendra` |
| `HI-08a/b` | P0 | Forum Bipartit, Notulen, Perjanjian Bersama | Tanpa serikat/daftar hadir/`.docx` → `disabled` | **PASS** | `BIP-2026-0002` (`Notulen Tercatat` → `Sepakat`), daftar hadir utuh |
| `KK-01a/b` | P0 | Data STR/SIP dokter (M25) & PSV (M26) | Duplikat `HTTP 400`; non-URL `disabled` | **PASS** | `SIP-DR-2026-18101` (`dr. Bambang`) & `SIP-PRW-2026-18102` terverifikasi |
| `KK-02` | P0/P1 | Perpanjangan SIP & PSV ulang (`hartini`) | Tanggal terbalik `disabled`; STR seumur hidup 0 tombol | **PASS** | `SIP-PRW-2026-18199` (berlaku s.d. `14 Des 2031`) terverifikasi |
| `KK-03` | P0/P1 | Pengajuan kredensial mandiri & M27 | Bima tanpa SIP ditahan; etik belum dicentang `disabled` | **PASS** | `APP-CRED-202612-0003`; hanya butir perawat (`CPC-RSMMC-00003`) tampil |
| `KK-04` | P0/P1 | Penunjukan Mitra Bestari (`yudha`) | 1 penilai `disabled`; diri sendiri/apoteker `HTTP 422` | **PASS** | `Endang` + `Rani` ditunjuk (`Ditelaah Mitra Bestari`) |
| `KK-05` | P0/P1 | Penilaian sejawat & proteksi pleno dini | Baru 1 nilai → tombol `Sahkan Berita Acara` `disabled` | **PASS** | `Endang` (`Mandiri`) & `Rani` (`Di bawah supervisi`) tersimpan |
| `KK-06` | P0/P1 | Sidang Pleno (`kepalaKeperawatan`) | `hartini` 0 tab Sidang Pleno | **PASS** | `BAP/KOMKEP/XII/2026/003` (`Selesai Pleno`) |
| `KK-07a` | P0/P1 | Draf SPK-RKK (`hartini`) | `hartini` 0 tombol `Tandatangani` | **PASS** | `SPK/RSQ-DIRUT/XII/2026/0003` & `RKK/RSQ-DIRUT/XII/2026/0003` |
| `KK-07b` | **P0/P1** | Tanda tangan Dirut (`direkturUtama`) pada Rekredensial | Putaran awal gagal `HTTP 409`; diperbaiki via `PLAN-REPAIR-052` M1 | **PASS** *(uji ulang)* | `HTTP 200`, `SPK/RSQ-DIRUT/XII/2026/0003` `Active` s.d. `2029-12-18`, `CPC-RSMMC-00003` tunggal di DB |
| `KK-08` | P1 | Unduh PDF SPK/RKK & QR Publik | `0002` & `0003` keduanya teruji | **PASS** *(uji ulang)* | Unduh `SPK` & `RKK` `0002` dan `0003` semuanya `HTTP 200`; `/verify/clinical-privilege/...` `SAH` |
| `KN-01` | P0 | Indikator & Periode OPPE (`hartini`) | Kode `IDO` ganda `HTTP 400`; bobot 90% `disabled` | **PASS** | `OPPE-2027-S1` menghasilkan tepat **12 rapor dokter aktif** |
| `KN-02` | P0/P1 | Dasbor OPPE, SIMRS, Peer Review M30, Finalisasi | Skor 2 tanpa catatan `disabled`; finalisasi dini ditahan | **PASS** | `dr. Bagus` (`OPPE-2027-S1`): Peer `32`, Komposit `80`, Grade `B`, terkunci |
| `KN-03` | P0 | Penugasan FPPE & pilihan dokter M31 (`hartini`) | Proctor diri sendiri `disabled` + validasi M17 | **PASS** | `FPPE-202612-0002`, dropdown memuat 12 dokter tanpa 403 |
| `KN-04` | P0 | Proctoring FPPE (`superadmin` → `drBambang`) | Nomor RM tersamarkan `PSEUDO-...` | **PASS** | `2 dari 2` kasus terverifikasi (`100%`) |
| `KN-05` | P0 | Putusan Pleno FPPE (`direkturUtama`) | — | **PASS** | `Lolos — Mandiri` oleh `dr. Hendra`, persisten pasca-reload |
| `KN-06` | P0/P1 | Rapor Komposit & Konsol SIMRS (`direkturUtama`) | Justifikasi diskresi <20 huruf `disabled` | **PASS** | Dropdown 12 dokter `HTTP 200`, kartu rapi (M33); lihat Temuan #2 |
| `S-01` | P0–P5 | Sapuan 28 rute, 2 dasbor, M28, & ponsel `390 px` | Sidebar `novi` tanpa Konsol Jarum; M28 email Bima tetap | **PASS** | `28/28` rute 0 `5xx`; angka 2 dasbor cocok DB; `11/11` layar + `7/7` modal `390 px` pas |

---

## 4. Temuan Masalah Baru dari Uji Ulang (Status Pasca `PLAN-REPAIR-052`: M1–M3 Selesai ✅)

### Temuan #1 — [P0 / P1 — Bug Aplikasi Backend] Pengesahan SPK-RKK Rekredensial Gagal `HTTP 409` & Meninggalkan Berkas PDF/QR Yatim

- **Lokasi Sumber:** `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/CredentialingManagement/Services/SpkRkkIssuanceService.cs` baris `248` dan `276–312`.
- **Gejala di Layar (`KK-07b`):** Saat Direktur Utama (`dr. Hendra`) menandatangani draf `SPK/RSQ-DIRUT/XII/2026/0003` milik `Novi Ariyanti, A.Md.Kep.` (pengajuan jenis **Rekredensial** untuk kewenangan `CPC-RSMMC-00003` yang sudah pernah aktif dari `SPK/RSQ-DIRUT/XII/2026/0002`), endpoint `POST /api/v1/corporate/hrd/credentialing/spk-rkk/{id}/sign-dirut` gagal dengan **`HTTP 409 Conflict`**: *"Data tidak dapat disimpan karena data yang sama sudah tercatat. Periksa kembali isian Anda."*
- **Bukti Log Backend (`quilvian-backend-20261218.json`):**
  - `Npgsql.PostgresException (0x80004005): 23505: duplicate key value violates unique constraint "IX_WfpClinicalPrivilege_WorkforceProfileId_PrivilegeCode"`
- **Akar Penyebab:**
  1. `SignSpkRkkByDirectorGeneralAsync` pada baris `286–309` selalu melakukan `_context.WfpClinicalPrivileges.Add(privilege)` tanpa memeriksa apakah pasangan `(WorkforceProfileId, PrivilegeCode)` sudah ada pada `WfpClinicalPrivilege` (sehingga setiap **Rekredensial 3-tahunan** atau pembaruan kewenangan yang sama selalu membentur unique index).
  2. `EnsurePhysicalFilesCreated(...)` pada baris `248` menulis berkas fisik PDF & PNG QR ke `Storage/uploads/storage/` **sebelum** `SaveChangesAsync()` (baris `312`), sehingga ketika transaksi DB rollback akibat `23505`, berkas PDF & QR tetap tertinggal di disk (terlihat 4 berkas untracked di `Storage/uploads/storage/`).
- **Rekomendasi Perbaikan (untuk `plan-repair` berikutnya setelah disetujui):**
  - Lakukan **upsert** pada `WfpClinicalPrivilege` untuk pasangan `(WorkforceProfileId, PrivilegeCode)` (perbarui `EffectiveStartDate`, `EffectiveEndDate`, `PrivilegeStatus`, `IsSupervisionRequired`, `ApprovalNotes`, `UpdateBy`, `UpdateDateTime` bila baris sudah ada, atau `Add` bila baru), serta pindahkan penulisan berkas fisik atau lakukan pembersihan berkas pada blok `catch` bila penyimpanan DB gagal.

### Temuan #2 — [P2 — UX / RBAC Ringan] Tombol `Konsol Sinkronisasi SIMRS` Tampil untuk Direktur Utama meski Akses Baca Log Dibatasi
- **Layar:** `/corporate/hrd/credentialing/recred-composite-scorecard` → `/corporate/hrd/credentialing/recred-simrs-sync` (`direkturUtama`).
- **Observasi:** Tombol navigasi `Konsol Sinkronisasi SIMRS` tampil pada akun `direkturUtama`, namun saat dibuka halaman menampilkan *"Anda belum punya hak untuk melihat log sinkronisasi SIMRS."* (berfungsi normal pada `superadmin`).
- **Rekomendasi:** Selaraskan visibilitas tombol dengan izin baca log sinkronisasi SIMRS, atau tambahkan izin baca log sinkronisasi SIMRS untuk `Direktur Utama` bila memang perlu memantau hasil dispatch.

### Temuan #3 — [P4 — Visual Minor] Pembungkusan Teks Label Kartu di Pemantauan Proctoring FPPE
- **Layar:** `/corporate/hrd/performance/fppe-proctoring`.
- **Observasi:** Judul kartu `SISA MASA OBSERVASI` terpotong di tengah kata menjadi `OBSERV` / `ASI`.

### Temuan #4 — [P3 — Minor Non-TKK] Toast `Options gagal dimuat` (HTTP 403) pada Dropdown Wilayah di Master Karyawan Edit
- **Layar:** `/hr/master-data/employee/{id}/edit` (`hartini`).
- **Observasi:** Saat `hartini` membuka edit karyawan (diuji pada M28), panggilan opsi wilayah (`regions/countries/provinces/cities/districts`) mengembalikan `HTTP 403` dan memunculkan toast, walau penyimpanan Nomor WhatsApp tetap berhasil `HTTP 200` dan email login Bima tetap aman.

---

## 5. Verifikasi Enkripsi & Rekonsiliasi Database (Baca-Saja `SELECT`)

Seluruh pemeriksaan berikut dijalankan secara baca-saja terhadap `QuilvianNewDevHamzah`:

1. **Enkripsi Data Medis & Whistleblowing (`DP1:`):**
   - **8/8 baris K3RS baru (18 Des 2026)** (`NS-20261218-19D7`, `SRV-SER-202612-0003`, `TTR-20261218-0001`, `RAD-202612-0003`, `FTW-MCU-20261218-EB21`, `FTW-20261218-B055`, `FTW-RTW-20261218-A6C3`, `KAK-20261218-167B`) seluruhnya berawalan `DP1:CfDJ8PK53DOL...` (`enc = true`).
   - **Laporan Rahasia `WB-202612-0002`** berawalan `DP1:CfDJ8PK53DOL...` (`enc = true`), tidak mengandung kata plaintext `pemasok` (`leak = false`).
2. **Rekonsiliasi Angka Dasbor vs Database:**
   - Insiden Disiplin: Dasbor `6` = DB `6` ✅
   - Skorsing Aktif: Dasbor `0` = DB `0` ✅ (`SKORS/HRD/202612/0003` berstatus `CompletedReinstated`)
   - Keluhan Pegawai Terbuka: DB `0` ✅ (`GRV-202612-0003` berstatus `Resolved`, 1.462 huruf tersimpan utuh)
   - Insiden Tertusuk Jarum: Dasbor `3` = DB `3` ✅
   - Kecelakaan Kerja (KAK/PAK): Dasbor `2` = DB `2` ✅
   - Pembatasan Tugas Aktif: Dasbor `0` = DB `0` ✅
   - MCU Selesai: Dasbor `3` = DB `3` ✅
   - Rapor OPPE `OPPE-2027-S1`: UI `12` = DB `12` ✅
   - Kasus FPPE `FPPE-202612-0002` terverifikasi: UI `2/2` = DB `2` ✅
3. **Verifikasi M28 Email Login Bima:**
   - `AspNetUsers.Email` = `wfp-20261214-0001@quilvian.local` (tetap utuh, terpisah dari `MstEmployee.Email` = `bima.ujisiklus@uji-siklus.test`), `WhatsAppNumber` kembali ke `081299000102`, `IsActive = true`.

---

## 6. Spesifikasi Endpoint Bergaya Swagger yang Terverifikasi

### `[Tags("Corporate - HRD Occupational Health & Medical Privacy / MCU / Needle-Stick / Vaccination / Restrictions & Injury")]`
Base URL: `api/v1/hrd/occupational-health`

| Method | Path | Deskripsi | Auth / Hak Akses | Request / Response Teruji |
| --- | --- | --- | --- | --- |
| `POST` | `/needle-stick/report-cito` | Laporan darurat tertusuk jarum dari Layanan Saya | `NeedleStickEmergency:ReportNeedleStickEmergency` | Req: waktu, lokasi, alat, bagian tubuh → Res: `201` (`NS-20261218-19D7`) |
| `POST` | `/needle-stick/{id}/administer-pep` | Pencatatan pemberian PPP oleh dokter K3RS | `NeedleStickEmergency:PrescribePep` | Req: regimen, No. Reg Hiperkes, jam PPP → Res: `200` (jam sebelum kejadian tertahan di form) |
| `POST` | `/exposures/{id}/serial-serology` | Pencatatan serologi berkala bulan 1/3/6 | `NeedleStickEmergency:ManageSerialSurveillance` | Req: bulan, hasil, catatan klinis → Res: `200` (`EXP-20261218-4F22`) |
| `POST` | `/mcu/schedule` & `/mcu/{id}/results` | Penjadwalan MCU & pencatatan hasil klinis terenkripsi | `ScheduleMcu` / `UploadMcuResults` | Req: jadwal / hasil ±1.500 huruf → Res: `201` (`MCU-20261218-BCE6`) & `200` |
| `PUT` | `/records/{employeeId}/fitness-status` | Pengesahan status kelaikan kerja | `OccupationalHealthRecord:AssessFitnessToWork` | Req: status, berlaku s.d., No. Reg, catatan klinis → Res: `200` |
| `POST` | `/vaccinations` & `/vaccinations/titer-assessment` | Pencatatan vaksin & nilai titer anti-HBs | `StaffVaccination:RecordVaccination` | Req: jenis, batch, ED / nilai titer `6` → Res: `201` (`VAC-...`, `TTR-...`) |
| `POST` | `/restrictions` & `/restrictions/{id}/return-to-work` | Penerbitan pembatasan shift & asesmen RTW | `IssueWorkRestriction` / `AssessReturnToWork` | Req: arahan, durasi ≤180 hari / hasil fisik → Res: `201` (`RST-...`) & `200` (`RTW-...`) |
| `POST` | `/surveillance/radiation-dose` | Pencatatan dosis TLD radiasi | `OccupationalMedicalExamination:RecordHazardSurveillance` | Req: periode, dosis 0–100 mSv, badge → Res: `201` (`RAD-202612-0003`); periode ganda `400` |
| `POST` / `GET` | `/injuries` & `/injuries/{id}` | Laporan kecelakaan kerja KAK/PAK & rinciannya | `ReportOccupationalInjury` / `Read` | Req: ≥2 investigator, lokasi, akar masalah, CAPA → Res: `201` (`KAK-...`) & `200` |

### `[Tags("Corporate - HRD Employee Disciplinary, Grievance & Bipartite")]`
Base URL: `api/v1/hrd/disciplinary`, `api/v1/hrd/grievances`, `api/v1/hrd/bipartite/forums`

| Method | Path | Deskripsi | Auth / Hak Akses | Request / Response Teruji |
| --- | --- | --- | --- | --- |
| `POST` | `/disciplinary/incidents` | Pelaporan insiden disiplin & Just Culture | `EmployeeDisciplinary:CreateIncident` | Req: pegawai, klasifikasi, uraian ≥50 huruf, KMKP → Res: `201` (`INC-202612-0003/0004`) |
| `POST` / `PUT` | `/disciplinary/investigations` & `/{id}/findings` | Inisiasi sidang & pencatatan BAP terkunci | `EmployeeDisciplinary:ConductInvestigation` | Req: ≥2 pemeriksa, temuan, pembelaan, rekomendasi → Res: `201` & `200`/`204` (`BAP-HRD-2026-0005/0006`) |
| `POST` | `/disciplinary/sanctions` | Penerbitan SP 1/2/3 | `EmployeeDisciplinary:IssueSanction` | Res: `201` (`SP1/HRD/12/2026/0003`); Human Error & SP 3 tanpa SP 2 → `422` |
| `GET` / `POST` | `/disciplinary/my-sanctions`, `/{id}/appeal`, `/sanctions/{id}/appeal-decision` | Baca SP sendiri, banding, & putusan Direktur | `ViewOwnSanction` / `AppealOwnSanction` / `DecideAppeal` | Res: `200` & `204` |
| `POST` | `/disciplinary/suspensions` & `/{id}/reinstate` | Skorsing investigasi & pemulihan pegawai | `IssueSuspension` / `ManageSuspension` | Res: `201` (`SKORS/HRD/202612/0003`) & `200`; insiden tanpa sanksi / ganda → `422` |
| `POST` / `GET` / `PUT` | `/grievances`, `/grievances/whistleblower`, `/whistleblower/{id}/open`, `/{id}/mediation` | Keluhan 1.500 huruf, mediasi, & whistleblowing terenkripsi | `Submit` / `Mediate` / `SubmitWhistleblower` / `WhistleblowerReview` | Res: `201` (`GRV-202612-0003`, `WB-202612-0002`) & `200` |
| `POST` / `PUT` | `/bipartite/forums`, `/{id}/minutes`, `/{id}/joint-agreement` | Jadwal perundingan, notulen + daftar hadir, & Perjanjian Bersama PDF | `Schedule` / `RecordMinutes` / `UploadAgreement` | Res: `201` (`BIP-2026-0002`) & `200` |

### `[Tags("HR Credentialing & Clinical Performance (OPPE / FPPE / Recredentialing)")]`
Base URL: `api/v1/corporate/hrd/credentialing` & `api/v1/corporate/hrd/clinical-performance`

| Method | Path | Deskripsi | Auth / Hak Akses | Request / Response Teruji |
| --- | --- | --- | --- | --- |
| `GET` / `POST` | `/licenses/staff/options`, `/licenses`, `/{id}/verify-psv`, `/{id}/renew` | Opsi nakes + dokter (M25), daftar STR/SIP, PSV, & perpanjangan | `ProfessionalLicense:*` | Res: `200`/`201` (`SIP-DR-2026-18101`, `SIP-PRW-2026-18199`); duplikat `400` |
| `POST` | `/applications`, `/{id}/assign-reviewers`, `/{id}/assessments`, `/{id}/plenary-session` | Pengajuan kredensial, panel Mitra Bestari, penilaian, & pleno | `SpkRkkIssuance:*` | Res: `201`/`204` (`APP-CRED-202612-0003`); panel tidak sah `422` |
| `POST` / `GET` | `/spk-rkk/issue-draft`, `/spk-rkk/{id}/sign-dirut`, `/spk-rkk/{id}/files` | Draf SPK-RKK, tanda tangan Dirut, & unduh PDF | `ParafDirector` / `SignDirector` / `Read` | `issue-draft` `204`; **`sign-dirut` rekredensial `409` (Temuan #1)**; `files` `0002` `200` |
| `POST` | `/oppe/metric-catalogs`, `/oppe/periods`, `/oppe/periods/{id}/initiate-staff`, `/oppe/peer-reviews/{id}/submit`, `/oppe/staff-evaluations/{id}/finalize` | Manajemen periode OPPE, 12 rapor dokter, *peer review* M30, & finalisasi | `OppeOngoingEvaluation:*` | Res: `200`/`201` (`OPPE-2027-S1`); indikator duplikat `400` |
| `GET` / `POST` / `PUT` | `/fppe/doctors/options`, `/fppe/engagements`, `/{id}/case-logs`, `/case-logs/{id}/verify`, `/{id}/conclude` | Pilihan 12 dokter (M31), penugasan FPPE, logbook tersamarkan, verifikasi, & putusan | `FppeFocusedEvaluation:*` | Res: `200`/`201` (`FPPE-202612-0002`) |
| `GET` | `/recredentialing/doctors/options`, `/recredentialing/simrs-sync/audit-logs` | Pilihan dokter Rapor Komposit & audit sinkronisasi SIMRS | `RecredentialingQuality:*` | `doctors/options` `200`; `audit-logs` `200` (`superadmin`) |

---

## 7. Data Uji Tambahan di Database Dev (18 Desember 2026)

Seluruh data dibuat melalui form aplikasi dan API resmi (tanpa SQL DML langsung):
- **K3RS:** `NS-20261218-19D7`, `EXP-20261218-4F22`, `MCU-20261218-BCE6`, `FTW-MCU-20261218-EB21`, `FTW-20261218-B055`, `VAC-20261218-A519`, `TTR-20261218-0001`, `RST-20261218-36D5` (dicabut), `RTW-20261218-A6C3`, `RAD-202612-0003`, `KAK-20261218-167B`.
- **Hubungan Industrial:** `INC-202612-0003`, `INC-202612-0004`, `BAP-HRD-2026-0005`, `BAP-HRD-2026-0006`, `SP1/HRD/12/2026/0003`, `SKORS/HRD/202612/0003` (dipulihkan), `GRV-202612-0003`, `WB-202612-0002`, `BIP-2026-0002`.
- **Kompetensi & Kredensial:** `SIP-DR-2026-18101`, `SIP-PRW-2026-18102` → `SIP-PRW-2026-18199`, `APP-CRED-202612-0003`, `BAP/KOMKEP/XII/2026/003`, `SPK/RSQ-DIRUT/XII/2026/0003` (Draft).
- **Pemantauan Kinerja Klinis:** `OPPE-2027-S1` (12 rapor dokter), `FPPE-202612-0002` (2 kasus terverifikasi, `Lolos — Mandiri`).
