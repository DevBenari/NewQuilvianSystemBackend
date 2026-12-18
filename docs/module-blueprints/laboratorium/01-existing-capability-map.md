# Laboratorium — Peta Kemampuan Existing

| Field | Value |
|---|---|
| Blueprint ID | `laboratorium` |
| Revision | `14` — impact scan 2026-12-16 atas BE `b1bc9449..120cceed` (+ working tree) / FE `ca4d2335e..e822eaef3` (+ working tree), terbatas pada permukaan amendment pass putaran 43 (`S6-1` koreksi ganti nilai sesudah rilis, `LAB-DEC-340`..`348`, `AUD-P43-01`..`09`). Sebelumnya `13` — impact scan 2026-12-10 atas BE `1a112875..b1bc9449` (+ working tree `S4e`) / FE `583d7e3a1..ca4d2335e` (+ working tree), terbatas pada permukaan amendment pass putaran 41 (`S5` nilai kritis dan pelaporannya, `LAB-DEC-326`..`333`). Sebelumnya `12` — impact scan 2026-12-08 atas BE `cce1dbf5..1a112875` / FE `11b3aaece..583d7e3a1`, terbatas pada permukaan amendment pass putaran 37 (pendaftaran pasien baru dari Penerimaan Sampling/Specimen, `LAB-DEC-299`..`306`). Sebelumnya `11` — impact scan 2026-11-27 atas BE `4d2c0162..cce1dbf5` / FE `004524f4c..11b3aaece`, terbatas pada permukaan amendment pass putaran 34 (pengiriman hasil ke pasien, `BE-LAB-41`). Sebelumnya `10` — impact scan 2026-11-25 atas BE `4d3e4f98..4d2c0162` / FE `7fb1e1d3e..004524f4c`, terbatas pada permukaan amendment pass putaran 32 (reschedule pemeriksaan Lab, BR-157). Sebelumnya `9` — impact scan 2026-10-20 atas BE `f4e79c4e..4d3e4f98` / FE `f6f23352e..7fb1e1d3e`, terbatas pada permukaan amendment pass putaran 30 (Menu Laporan v2, BR-142..BR-152). Sebelumnya `8` — impact scan 2026-10-08 atas kedua rentang snapshot manifest (BE `4a94628a..f4e79c4e`, FE `696a906a6..f6f23352e`), berfokus pada alur Lab putaran 26 dan titik sentuh Billing/Rawat Inap; `LAB-CONFLICT-018` dibuka. Sebelumnya `7` — impact scan terbatas 2026-10-07 atas sembilan butir bahan audit amendment pass putaran 22 (aksi alur kerja dan menu daftar pasien lab). Sebelumnya `6` |
| Status | `draft` — **peta revision 1-2 `STALE`; sebagian revision 3 dan 4 juga `STALE`**, lihat Impact Scan Revision 5 bagian A |
| Jenis audit | Revision 1: audit penuh. Revision 2: *impact scan* terbatas. Revision 3: *impact scan* terbatas atas kemampuan yang terdampak `LAB-DEC-037`..`LAB-DEC-045`. Revision 4: *impact scan* terbatas atas permukaan yang disentuh `LAB-DEC-095`..`LAB-DEC-110`. **Revision 5: *impact scan* terbatas atas permukaan yang disentuh `LAB-DEC-133`..`LAB-DEC-145` serta `LAB-FE-015`/`LAB-FE-016`**. Revision 6: dokumen klinis pasien dan kunjungan MCU. **Revision 7: *impact scan* terbatas atas `LAB-DEC-188`..`LAB-DEC-192`, `LAB-FE-030`/`LAB-FE-031`, ditambah sembilan kueri baca-saja ke basis data pengembangan** |
| Sifat audit | **Read-only.** Tidak ada satu baris source aplikasi yang diubah |
| Product/domain owner | Yoga Aji Pratama (`yogaaji452@gmail.com`) |
| Backend SHA | Diaudit pada `466a7127` (branch `yoga`). Revision 1-2 diaudit pada `c87d9c0`; **298 commit** di antaranya. **`HEAD` bergeser ke `9067fa73` saat sesi 2026-09-14 berjalan** — `git diff 466a7127..9067fa73` atas `Areas/HealthServices/LaboratoryManagement`, `MstReferralInstitution.cs`, `ReferralInstitutionController.cs`, `EncounterPaymentType.cs`, dan `RegPatientEncounterGuarantor.cs` **kosong**, sehingga seluruh temuan di bawah tetap sahih |
| Frontend SHA | `9cd4cd03f` — `HEAD` pada 2026-09-14. Revision 1-2 diaudit pada `688daff90`; **155 commit** di antaranya |
| Masukan | Revision 1-2: `00-interview-decisions.md` revision 7. **Revision 3: revision 23**, keputusan `LAB-DEC-037` sampai `LAB-DEC-045` |
| Tanggal audit | Revision 1: 2026-09-01. Revision 2: 2026-09-02. Revision 3: 2026-09-14. **Revision 4: 2026-09-21** |
| Backend SHA revision 4 | `981e002c` (branch `yoga`). **149 commit** sejak `466a7127` |
| Frontend SHA revision 4 | `ebef7ebe5`. **111 commit** sejak `9cd4cd03f` |
| Masukan revision 4 | `00-interview-decisions.md` **revision 49**, keputusan `LAB-DEC-095` sampai `LAB-DEC-110` (amendment pass putaran 9, halaman Hasil Mikrobiologi) |
| Backend SHA revision 5 | `ddeb5ed8` (branch `yoga`). **136 commit** sejak `981e002c` |
| Frontend SHA revision 5 | `72607a087` (branch `YogaV2`). **39 commit** sejak `ebef7ebe5` |
| Masukan revision 5 | `00-interview-decisions.md` **revision 67**, keputusan `LAB-DEC-133` sampai `LAB-DEC-145` serta `LAB-FE-015`/`LAB-FE-016` (amendment pass putaran 14, PRD Hasil Pemeriksaan Patologi Klinik & Mikrobiologi `LAB-EVD-008`). Kontrak yang dibaca: `LAB-PERM-v1` (header `7`), `LAB-API-v1` (header `r25`), `LAB-VAL-v1` (header `r8`) — **ketiga header tertinggal dari isinya**, lihat bagian E |
| Tanggal audit revision 5 | 2026-09-24 |
| Backend SHA revision 6 | `cfafad8d` (branch `yoga`) |
| Frontend SHA revision 6 | `0bcd15724` (branch `YogaV2`) |
| Masukan revision 6 | `00-interview-decisions.md` **revision 80** (`LAB-DEC-157`..`LAB-DEC-164`); `LAB-RCG-001-r11` |
| Tanggal audit revision 6 | 2026-09-25 |
| Backend SHA revision 7 | `171dc314` (branch `yoga`). Working tree bersih di luar `docs/` |
| Frontend SHA revision 7 | `5427ddbe4` (branch `YogaV2`). Working tree bersih |
| Masukan revision 7 | `00-interview-decisions.md` **revision 87** (sha256 metode manifest `tr -d '\r'` = `a0e61a0c…2c029c074a`; berkas mentah CRLF = `275ea723…8fb9f1`), keputusan `LAB-DEC-188`..`LAB-DEC-192`, `LAB-FE-030`/`LAB-FE-031`, BR-136, BR-137, `AC-276`..`AC-282`. Kontrak yang dibaca: `LAB-API-v1` `r39`, `LAB-STATE-v1` `r7`, `LAB-PERM-v1` `r12`, `LAB-VAL-v1` `r16` — keempatnya `approved` |
| Basis data revision 7 | `QuilvianNewDevYoga`, sesi `default_transaction_read_only=on` (diperiksa: `on`). Sembilan kueri `SELECT`, **nol penulisan**. Connection string tidak dicetak |
| Tanggal audit revision 7 | 2026-10-07 |
| Backend SHA revision 8 | `f4e79c4e` (branch `yoga`) **ditambah working tree** `LabOrderService.cs` (`Confirmed` di status aktif kiosk, belum di-commit). 25 commit sejak `171dc314`; 216 sejak `4a94628a` |
| Frontend SHA revision 8 | `f6f23352e` (branch `YogaV2`). Working tree bersih. 16 commit sejak `5427ddbe4`; 125 sejak `696a906a6` |
| Masukan revision 8 | `00-interview-decisions.md` **revision 91** (`LAB-DEC-212`..`LAB-DEC-221`, BR-141); kontrak `LAB-API-v1` `r42`, `LAB-PERM-v1` rev 15, `LAB-STATE-v1` `r9`, `LAB-VAL-v1` `r18`, `LAB-INT-v1` `r6` — kelimanya `approved` 2026-10-08 (`LAB-REQ-019`) |
| Basis data revision 8 | `QuilvianNewDevYoga` lewat endpoint `GET` backend lokal sebagai superadmin; **nol penulisan**. Kredensial dibaca dari konfigurasi lokal dan tidak dicetak |
| Tanggal audit revision 8 | 2026-10-08 |
| Backend SHA revision 9 | `4d3e4f98` (branch `yoga`). 262 commit sejak `f4e79c4e`; working tree bersih di `LaboratoryManagement` |
| Frontend SHA revision 9 | `7fb1e1d3e` (branch `YogaV2`). 228 commit sejak `f6f23352e`; working tree hanya berubah di Radiologi |
| Masukan revision 9 | `00-interview-decisions.md` **revision 111** (sha256 `tr -d '\r'` = `c0bb6450…54b26f`; berkas mentah CRLF = `743a20b1…91bbab`), `LAB-DEC-230`..`LAB-DEC-245`, BR-142..BR-152, `LAB-EVD-014` |
| Basis data revision 9 | `QuilvianNewDevYoga`, konsol Npgsql `default_transaction_read_only=on` (diperiksa: `on`); 18 kueri `SELECT`, **nol penulisan** |
| Tanggal audit revision 9 | 2026-10-20 |
| Backend SHA revision 10 | `4d2c0162` (branch `yoga`). 490 commit sejak `4d3e4f98`; working tree bersih di `LaboratoryManagement` (perubahan belum di-commit hanya di SDM dan `Program.cs`, milik pekerjaan lain) |
| Frontend SHA revision 10 | `004524f4c` (branch `YogaV2`). 377 commit sejak `7fb1e1d3e`; working tree hanya berubah di SDM |
| Masukan revision 10 | `00-interview-decisions.md` **revision 135** (sha256 `tr -d '\r'` = `23f19e9c…3c5d66f`; berkas mentah CRLF = `638d868e…40bbcc`), `LAB-DEC-251`..`LAB-DEC-269`, BR-157, `AC-338`..`AC-352` |
| Basis data revision 10 | `QuilvianNewDevYoga`, konsol Npgsql `default_transaction_read_only=on` (diperiksa: `on`); 2 kueri `SELECT` atas pemegang izin, **nol penulisan** |
| Tanggal audit revision 10 | 2026-11-25 |

> **Cara membaca dokumen ini.**
> Dokumen ini menjawab pertanyaan "apa yang sudah ada di sistem", bukan "aturan bisnisnya
> bagaimana". Setiap baris membawa bukti berupa lokasi berkas dan nama simbol pada commit
> tertentu, supaya siapa pun bisa memeriksa ulang. Dokumen ini **tidak** merancang arsitektur
> dan **tidak** memberi izin menulis kode.

---

## Impact Scan Revision 14 — 2026-12-16

**Pemicu.** Amendment pass putaran 43 (`00-interview-decisions.md` revision 158, `LAB-DEC-340`..`LAB-DEC-348`, `BR-162`,
`AC-417`..`AC-425`, fakta `F43-1`..`F43-5`, bahan audit `AUD-P43-01`..`09`) membuka **`S6-1` koreksi ganti nilai sesudah
rilis** di atas peta revision 13 yang basi: BE `b1bc9449` → `HEAD` `120cceed` (72 commit, 66 berkas Laboratorium — seluruh
`S5` kini terbangun), FE `ca4d2335e` → `HEAD` `e822eaef3` (75 commit). Fakta `F43-*` dibaca langsung dari source saat
wawancara; scan ini memastikannya, menjawab sembilan bahan audit, dan mencari bahan pakai ulang sebelum arsitektur domain.

*Koreksi ganti nilai* di sini berarti mengganti angka atau temuan pada hasil yang **sudah dirilis** kepada dokter. Contoh:
Kalium dirilis 4,6 mmol/L, lalu analis sadar angka alat sebenarnya 6,9 — hasil 4,6 tidak dihapus, melainkan diganti oleh
versi baru 6,9 yang disetujui pemegang kewenangan rilis.

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `b1bc9449..120cceed` + working tree | Model hasil PK/MB/PA dan anak-anaknya; daftar alasan koreksi dan alasan rangkap; titik rilis dan *Kembalikan*; aggregate kejadian kritis (`S5`) beserta seluruh pembacanya; penjaga penyelesaian order; gerbang dan penerbitan dokumen hasil pasien (`S17-1`); pembaca rekam medis Lab/PA dan layanan keutuhan + addendum Rekam Medis; Beranda; laporan yang membaca `ReleasedAt`. Working tree Lab hanya berisi perbaikan `SqlState 23505` (2026-12-16) — tidak menyentuh permukaan ini | `rg`, baca kode |
| FE `ca4d2335e..e822eaef3` + working tree | Bilah tombol hasil v1, lencana kritis, aturan gerbang penyerahan, kartu Beranda, penanda *Perlu kirim ulang*. Working tree memuat daftar pantau kritis `FE-LAB-70`/`71` yang belum di-commit — dibaca, tidak menyentuh koreksi | Baca kode; **nol layar dijalankan** |
| Kontrak | `LAB-STATE-v1` `r15` bagian 15 (versi dokumen) dan 17.2 (keadaan kejadian kritis) | Baca |
| Basis data | `QuilvianNewDevYoga`, konsol Npgsql dengan `BEGIN READ ONLY` per kueri (diperiksa: `transaction_read_only = on`); 14 kueri `SELECT`, **nol penulisan**. Connection string tidak dicetak | Kueri baca-saja |

**Masukan.** `00-interview-decisions.md` revision 158 (sha256 `tr -d '\r'` = `e1e74aaf…5109d9f2`; berkas mentah =
`f9e0eb87…ff6075186`). Kontrak as-is: `LAB-API-v1` `r54`, `LAB-VAL-v1` `r25`, `LAB-STATE-v1` `r15`, `LAB-PERM-v1`
revision 22, `LAB-INT-v1` `r9` — seluruhnya `approved`; **`S6` belum punya kontrak**. Blueprint Rekam Medis revision 23
(`RM-DEC-057`, `RM-DEC-063`, `RM-DEC-084`) dibaca sebagai titik sentuh.

**Tidak diaudit:** layar yang berjalan; perilaku peramban; jumlah pemegang kewenangan di server selain devYoga.

> ### Kesimpulan pendek
>
> **Bahan pendukung koreksi sebagian besar sudah ada — daftar alasan, kode kewenangan, pengecualian empat mata, pembuka
> kejadian kritis, penerima pemberitahuan, gerbang penyerahan, penanda *Perlu kirim ulang*. Inti `S6-1` — versi hasil,
> pengajuan dan persetujuan koreksi, terbit dokumen versi 2 — nol. Dua pertentangan perlu diputus sebelum desain.**
>
> 1. **Rekam medis tidak dapat menerima koreksi Lab lewat addendum (`CAP-P43-23`).** `LAB-DEC-020` menyebut *addendum
>    bila kunjungan ditutup*, tetapi addendum Rekam Medis berupa **teks bebas** yang hanya boleh ditulis **penulis asli**
>    (di Lab = perilis), sedangkan penyetuju koreksi boleh orang lain (`LAB-DEC-346`). Jalan lain — *koreksi lewat versi
>    baru di modul pemilik* — hanya terbuka bagi dua jenis dokumen Optik dan **butuh keputusan `RM-DEC` tersendiri**.
>    Sementara itu pembaca rekam medis membaca nilai **langsung dari kolom hasil** dengan *pernah diralat* = `false`
>    tertulis mati, dan `RM-DEC-057` melarang `S6` dirilis sebelum penanda itu tersambung (`CAP-P43-22`).
> 2. **Koreksi PK dan Mikrobiologi tidak dapat disetujui siapa pun di devYoga (`CAP-P43-05`).** Kode validasi dan rilis
>    PK dipegang **satu orang yang sama**, begitu pula MB; 7 dari 7 rilis PK dan 2 dari 2 rilis MB dilakukan dirangkap
>    beralasan. `LAB-DEC-346` menahan koreksi PK/MB tetap dua orang sampai `LAB-SIGN-002` — dengan satu pemegang, koreksi
>    tertahan seluruhnya.
> 3. **Kunci *satu kejadian per sumber* tersebar, bukan satu tempat (`CAP-P43-10`..`12`).** Indeks unik, pembuka
>    kejadian, pembaca penanda (memilih kejadian **tertua**), dan syarat *belum tuntas = belum ada laporan baca ulang*
>    yang ditulis ulang di **sedikitnya lima** tempat (pembaca per order, penjaga penyelesaian, pekerja eskalasi, daftar pantau,
>    ringkasan daftar pantau). Keadaan *Ditutup — dikoreksi* sudah dipesan kontrak `r15` 17.2, tetapi belum ada kolomnya.
> 4. **Dokumen pasien siap berversi, tetapi hanya versi 1 yang pernah diterbitkan (`CAP-P43-18`).** Tabel, indeks unik
>    `(DocumentId, VersionNumber)`, status `Superseded`, dan `TokenRevokedAt` sudah ada; **nol baris kode** yang menulis
>    `Superseded` atau mencabut token. Penanda *Perlu kirim ulang* sudah dihitung (`CAP-P43-19`).
> 5. **`ReleasedAt` dipakai laporan, linimasa rekam medis, dan antrean** (`CAP-P43-25`) — koreksi wajib menyimpan waktu
>    persetujuannya di tempat lain supaya waktu tunggu `S16a` dan urutan linimasa tidak bergeser.

### A. Kemampuan yang disentuh putaran 43

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P43-01` | Daftar alasan koreksi terkendali (`LAB-DEC-082`, BR-162 butir 2; `AUD-P43-03`) | Laboratorium | BE `Models/LabResultCorrectionReason.cs` (kode tak dapat diubah, nol hapus, `RequiresNote`, `IsActive`); `Controllers/LabResultCorrectionReasonController.cs` rute `api/v1/health-services/laboratory-management/lab-result-correction-reasons`, izin `Read`/`Create`/`Update`/`SystemFlag`; devYoga: 2 alasan aktif (`SAMPEL-TERTUKAR`, `SALAH-KETIK`), `Read` dipegang 4 pasangan departemen-jabatan, `Create`/`Update`/`SystemFlag` masing-masing 1@120cceed | `Ready to reuse` | Pemakai `S6` belum ada. Deskripsi controller *"…pengembalian dan koreksi hasil"* sudah mencakup koreksi; deskripsi izin `Read`/`Update` hanya menyebut *pengembalian* | Isi alasan belum ditetapkan (`LAB-OPEN-061`) |
| `CAP-P43-02` | Kode alasan tersimpan pada riwayat koreksi (`LAB-DEC-348`) | Laboratorium | Pola *Kembalikan*: `Services/LabResultValidationService.cs#ReturnToAnalystAsync:366` (alasan aktif `:417`, `RequiresNote` `:428`) dan `LabPathologyReportSignOffService.cs:360` menulis **kode** ke `LabTransitionHistory.ReasonCode` (teks); devYoga: 3 pengembalian, seluruhnya `SAMPEL-TERTUKAR`@120cceed | `Reuse with adapter` | Validasi alasan dapat ditiru utuh. `LabTransitionHistory` hanya mencatat perpindahan status; data koreksi `LAB-DEC-348` (versi lama/baru, pengaju, penyetuju/penolak, keputusan, rangkap) butuh catatan pengajuan sendiri | — |
| `CAP-P43-03` | Pengaju = pemegang kode validasi, penyetuju = pemegang kode rilis disiplin (`LAB-DEC-178`; `AUD-P43-04`) | Laboratorium + Human Resource (data) | `Constants/LabClinicalPrivilegeCodes.cs` — `LAB-VAL-PK`/`LAB-REL-PK`, `-MB`, `-PA`, `#For(discipline, kind)`; `LabClinicalPrivilegeResolver` membaca `WfpClinicalPrivilege` (kode, status, masa berlaku); `LabResultValidationService#ReleaseAsync:207` memanggil `EnsureAppointedAsync` → `403` beralasan, `503` bila data kewenangan tak terbaca@120cceed | `Ready to reuse` | — | — |
| `CAP-P43-04` | Rangkap beralasan bagi PK/MB, ditolak bagi PA (`LAB-DEC-346`) | Laboratorium | PK/MB: `LabResultValidationService.cs#ResolveFourEyesExceptionAsync:585` (`merangkap` → alasan wajib dari `LabFourEyesExceptionReason` aktif; alasan dilarang bila tidak merangkap), dipanggil rilis `:243`; PA: sign-off menolak rilis oleh penulis (`LabPathologyReportSignOffService`, BR-160); devYoga: 1 alasan aktif `SHIFT-TUNGGAL`@120cceed | `Reuse with adapter` | Metode `private` di layanan validasi — perlu diangkat agar dipakai persetujuan koreksi. Penanda *rangkap* + kode alasan wajib ikut catatan koreksi (`LAB-DEC-348`) | — |
| `CAP-P43-05` | Dua orang berbeda tersedia untuk koreksi PK/MB sampai `LAB-SIGN-002` (`LAB-DEC-346`) | Kepala Instalasi (penunjukan) | devYoga `WfpClinicalPrivilege` aktif: `LAB-VAL-PK` dan `LAB-REL-PK` dipegang **satu profil yang sama**; `LAB-VAL-MB` dan `LAB-REL-MB` juga satu profil yang sama; PA 2 profil memegang keduanya. Rilis devYoga: PK 7 dari 7 dan MB 2 dari 2 dirangkap beralasan (`ReleaseExceptionReasonId` terisi)@120cceed | `Conflict` | Sebelum `LAB-SIGN-002`, koreksi PK/MB di devYoga **tidak dapat disetujui siapa pun**. Jumlah pemegang di produksi tidak diketahui (`UNK-P43-02`). `Q-P43-02` | Hasil yang diketahui keliru tertahan berstatus *sedang diajukan* tanpa batas (`LAB-DEC-345`), cetak/kirim tertahan (`LAB-DEC-341`) |
| `CAP-P43-06` | Versi hasil PK/MB bernomor, versi lama `Superseded` tetap terbaca (`LAB-DEC-178`, BR-162 butir 5; `AUD-P43-09`) | Laboratorium | `Models/LabExamination.cs` — hasil langsung di kolom `ResultNumeric:128`, `ResultOptionId:137`, `ResultValueBoundId:146`, `ResultUnitSnapshot:156`, `MicrobiologyFinding:215`, `ResultQualifier:225`; MB: `LabMicrobiologyIsolate` (per pemeriksaan) dan `LabIsolateSusceptibility` (per isolat, nilai terhitung + `IsResultOverridden`) — **tanpa nomor versi**; `Version:105` hanya token konkurensi@120cceed | `Missing` | Konsep versi hasil baru. MB menyalin **himpunan** isolat + kepekaan, bukan satu angka | Bila nilai ditimpa di kolom yang sama, nilai lama hilang dan seluruh pembaca langsung (`CAP-P43-21`, `22`) ikut berubah tanpa jejak |
| `CAP-P43-07` | Versi isi laporan PA (`LAB-DEC-340`) | Laboratorium | `Models/LabPathologyReportValue.cs` — satu baris per ruas per laporan (`Value`, `ParameterNameSnapshot`), tanpa versi; `LabPathologyReportCriticalCondition` per laporan@120cceed | `Missing` | Sama dengan `CAP-P43-06`, termasuk kondisi kritis dan tingkat temuan yang ikut dinilai ulang | — |
| `CAP-P43-08` | Hasil terrilis tidak tersentuh di luar jalur koreksi (`LAB-DEC-179`) | Laboratorium | PK/MB: `LabExaminationService.cs:290` menolak batal sesudah rilis (*"hanya dapat diperbaiki lewat koreksi"*); *Kembalikan* sesudah rilis ditolak (`VAL-134`, `LAB-STATE-v1` `r15` baris 343); PA: `LabPathologyReportService.cs:939` `VAL-182`/`VAL-181`@120cceed | `Ready to reuse` | Jalur koreksi berdiri **di samping** penjaga ini, tidak melonggarkannya | — |
| `CAP-P43-09` | Jejak nilai lama → baru per ruas | Laboratorium | `Models/LabFieldChangeLog.cs` (`EntityName`, `EntityId`, `FieldName`, `OldValue`, `NewValue`, pelaku, waktu; `LAB-DEC-112`)@120cceed | `Reuse with adapter` | Cocok sebagai jejak audit tambahan; **bukan** pengganti versi hasil (tanpa nomor versi, tanpa isi lengkap per versi) | — |
| `CAP-P43-10` | Satu kejadian kritis **per versi hasil** (`LAB-DEC-342`; `AUD-P43-05`) | Laboratorium | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabCriticalEventConfiguration.cs` — indeks unik tersaring `LabExaminationId` dan `LabPathologyReportId` (`INV-89`), `CK_LabCriticalEvent_OneSource`; `Services/LabCriticalEventOpener.cs#OpenForExaminationAsync:78` dan `#OpenForPathologyReportAsync` menolak bila **sudah ada kejadian apa pun** untuk sumber itu; terbukti menolak kejadian kedua di PostgreSQL devYoga 2026-12-16 (`BE-LAB-115` 5a)@120cceed | `Extend` | Kunci menjadi sumber + versi; pembuka dipanggil saat koreksi disetujui. Butuh migration (dicatat `LAB-DEC-342`) | Lupa mengubah salah satu (indeks atau pemeriksaan di pembuka) → kejadian versi koreksi tertolak `409` dan angka kritis tidak pernah dibacakan |
| `CAP-P43-11` | Penanda kejadian pada hasil menunjuk kejadian **versi berlaku** | Laboratorium | `LabCriticalEventOpener.cs#LabCriticalEventReader.ReadByExaminationsAsync` (kelas mulai `:323`) dan `#ReadByPathologyReportAsync` memilih kejadian **tertua** (`OrderBy(OpenedAt).First()`); DTO hasil `LabExaminationResultDtos.cs:100`, `:200` membawa satu `CriticalEvent`; FE memuat kejadian **per order** lewat `useLabCriticalEvents` (`lab-clinical-pathology-result-view.jsx:235`, `lab-pathology-report-view.jsx:183`) ke `LabCriticalEventPanel`@120cceed/e822eaef3 | `Extend` | Penanda per hasil memilih kejadian versi berlaku; panel per order akan menampilkan kejadian lama dan baru berdampingan — perlu penanda versi pada tiap butir | Tanpa perubahan, layar menunjuk kejadian lama yang sudah *tuntas* sementara kejadian versi koreksi menunggu laporan |
| `CAP-P43-12` | Keadaan *Ditutup — digantikan koreksi* bagi kejadian lama yang belum dilaporkan (`LAB-DEC-342`) | Laboratorium | `Models/LabCriticalEvent.cs` — keadaan **tidak disimpan**, diturunkan dari ada-tidaknya laporan baca ulang; syarat *belum tuntas* ditulis ulang di `LabCriticalEventReader#ReadByOrderAsync` dan `#ReadUnresolvedForCompletionAsync` (`VAL-202`), `LabCriticalNotificationDispatcher.cs#EscalateDueAsync:462`, `LabCriticalEventService.cs#Unresolved:886` (daftar pantau dan ringkasannya); kontrak `LAB-STATE-v1` `r15` 17.2: *"Ditutup — dikoreksi milik `S6`, di luar `r15`"*@120cceed | `Extend` | Penanda tutup-karena-koreksi + satu penyaring *aktif* yang dipakai **semua** pembaca; percobaan pemberitahuan tertunda (`SendDueAsync:171`) ikut berhenti | **Tinggi:** satu pembaca terlewat → kejadian yang sudah digantikan tetap dieskalasi, atau tetap menahan penyelesaian order |
| `CAP-P43-13` | Penilaian ulang kritis atas versi koreksi (`LAB-DEC-342`) | Laboratorium | `Services/LabCriticalFlagEvaluator.cs:98` (PK) dan `:148` (MB) **kembali `false` bila `ReleasedAt` terisi** — penanda dibekukan sejak rilis (`INV-101`); batas dibaca *saat simpan* lewat riwayat batas nilai@120cceed | `Extend` | Jalur nilai untuk versi koreksi dengan aturan yang berlaku saat persetujuan; penanda versi lama tetap beku | — |
| `CAP-P43-14` | Kejadian baru dibuka saat koreksi disetujui, satu unit kerja | Laboratorium | Pola rilis: `LabResultValidationService.cs:297` memanggil pembuka **di dalam** unit kerja rilis, satu `SaveChangesAsync` bersama riwayat dan rekam medis, lalu `AuditOpenedAsync`@120cceed | `Reuse with adapter` | Ditiru pada persetujuan koreksi PK/MB dan PA | — |
| `CAP-P43-15` | Lonceng koreksi tidak kritis ke dokter pemesan + DPJP (`LAB-DEC-343`) | Laboratorium + Human Resource | `Services/LabCriticalRecipientResolver.cs#ResolvePrimaryAsync(order):60` (urutan `LAB-DEC-338`, DPJP aktif); `LabCriticalNotificationDispatcher` mengirim lewat `IHrdNotificationService` di pekerja, `DedupKey` per percobaan@120cceed | `Reuse with adapter` | Penerima dan saluran dipakai ulang; isi tanpa nilai, tautan ke hasil. Lonceng belum terbaca dokter sampai `LAB-COORD-026` | Go-live pemberitahuan koreksi tidak kritis bergantung HR |
| `CAP-P43-16` | Pengajuan terbuka menahan penyelesaian order (`LAB-DEC-344`; `AUD-P43-07`) | Laboratorium | `Services/LabOrderService.cs#ReadCompletionBlockersAsync:1784` — daftar penahan berjenis (`NotReleased`, `CriticalEventUnreported` `:1844`–`1865`) → `409` `LAB_ORDER_COMPLETION_BLOCKED`; FE `lab-order-process-rules.js` menampilkan daftar@120cceed | `Extend` | Tambah jenis penahan *sedang diajukan koreksi* pada daftar yang sama | — |
| `CAP-P43-17` | Cetak, unduh, dan kirim ditahan selama pengajuan terbuka (`LAB-DEC-341`; `AUD-P43-02`) | Laboratorium | `Services/LabPatientDeliveryGate.cs#Evaluate` — satu rumus untuk cetak, unduh, kirim, ringkasan, dan daftar pantau; enam kode berurutan (`DisciplineNotSupported` … `SensitiveApprovalRejected`); FE `lab-patient-result-rules.js:18` mendaftar keenamnya, kode lain jatuh ke *"Status penyerahan belum dapat dimuat."*@120cceed/e822eaef3 | `Extend` | Kode ketujuh (mis. *sedang diajukan koreksi*) + label FE. **Dokumen pasien satu per ORDER** (`LabPatientResultDocument` unik `LabOrderId`) — penahanan satu pemeriksaan menahan dokumen seluruh order (`Q-P43-05`) | Tanpa label FE, petugas melihat pesan gagal muat |
| `CAP-P43-18` | Terbit dokumen versi n+1 sesudah koreksi; versi n `Superseded`, token dicabut (`LAB-DEC-347`, `LAB-DEC-298`) | Laboratorium | `Services/LabPatientResultDocumentService.cs#EnsureIssuedAsync:173` hanya menerbitkan versi 1 (`const int versionNumber = 1` `:222`; keluar bila dokumen sudah ada); `rg` atas `Status = …Superseded`, `SupersededAt =`, `TokenRevokedAt =`: **nol penulis**; struktur siap: indeks unik `(DocumentId, VersionNumber)` dan `VerificationToken`; `LAB-STATE-v1` `r15` 15: *"Terbit versi n+1 dari koreksi `S6` — belum ada pemicu"*; devYoga 2 dokumen, seluruhnya versi 1 `Current`, 0 token dicabut@120cceed | `Missing` | Penerbit versi n+1 + nomor `…-V{n}`. Halaman verifikasi QR publik belum ada (`S17-2`, `LAB-COORD-015`) — pencabutan token baru berdampak sesudah itu | — |
| `CAP-P43-19` | Penanda *Perlu kirim ulang* (`LAB-DEC-298`) | Laboratorium | `LabPatientDeliveryGate.cs:195`–`229` — ada `Sent` atas versi `Superseded` dan nol `Sent` atas versi `Current`; FE `lab-patient-result-panel.jsx:105`, `lab-monitoring-table-columns.jsx:871`; devYoga 2 `Sent`, 1 `Failed`@120cceed/e822eaef3 | `Ready to reuse` | Menyala dengan sendirinya begitu versi 2 terbit | — |
| `CAP-P43-20` | Persetujuan penyerahan hasil sensitif atas versi koreksi | Laboratorium | Persetujuan per versi (`LabPatientResultApproval.VersionId`); `LAB-STATE-v1` `r15` 15: *"persetujuan versi n tidak berpindah"*@120cceed | `Ready to reuse` | Akibat yang perlu diketahui: order sensitif yang dikoreksi **kembali menunggu persetujuan** untuk versi barunya | Penyerahan order sensitif tertahan lagi sesudah koreksi — sesuai kontrak |
| `CAP-P43-21` | Isi PDF versi koreksi + keterangan *Hasil revisi* (`LAB-DEC-347`) | Laboratorium | `Services/LabPatientResultContentReader.cs#ReadAsync:56` membaca nilai **langsung dari kolom pemeriksaan** yang dirilis (`:131`–`139`); `LabPatientResultPdfRenderer#RenderFinal` menerima nomor dokumen dan versi; nol ruas keterangan revisi@120cceed | `Extend` | Baca dari versi berlaku; tambah baris *Hasil revisi* + tanggal + nomor dokumen yang digantikan | — |
| `CAP-P43-22` | Rekam medis menampilkan versi koreksi bertanda *pernah diralat* (`LAB-DEC-020`, `RM-DEC-057`; `AUD-P43-01`) | Laboratorium (pembaca, `RM-DEC-063`) | `Services/LabMedicalRecordDocumentSource.cs` — komentar `:34`–`36` *"`S6` tidak boleh dirilis sebelum penanda ini disambungkan (`RM-DEC-057`)"*; `IsCorrected = false` tertulis mati pada daftar dan detail PK/MB (`:127`, `:193`) serta PA (`:306`, `:385`); `#ReadDetailAsync:135` membaca nilai **langsung** dari kolom pemeriksaan; PA (`BE-LAB-111`) dari `LabPathologyReportValue`; `IsProvisional = false` juga tertulis mati@120cceed | `Extend` | Pembaca membaca versi berlaku dan mengisi `IsCorrected`. Syarat rilis `S6` yang mengikat | **Tinggi:** tanpa ini hasil yang diralat tampil di berkas tanpa tanda — pelanggaran `RM-DEC-057` |
| `CAP-P43-23` | Jalur rekam medis bila kunjungan sudah ditutup (`LAB-DEC-020`) | Rekam Medis | `MedicalRecordManagement/Services/ClinicalDocumentIntegrityService.cs#RegisterSignedAsync:236` — satu baris keutuhan per `(DocumentKind, DocumentId)`, penulis = penanda tangan = **perilis**; panggilan ulang atas dokumen terkunci dikembalikan apa adanya **tanpa tanda tangan kedua**. `ClinicalNoteAddendumService#ResolveAuthorityAsync:56` — addendum teks bebas, hanya penulis asli atau pengganti sah; `#KoreksiLewatRevisi:86` — hanya `OpticalRefraction`/`OpticalPrescription`, *"modul lain … memerlukan keputusan `RM-DEC` tersendiri"*; devYoga: 9 dokumen `LaboratoryResult` + 3 `PathologyAnatomyResult` berstatus `Signed`, 0 addendum@120cceed | `Conflict` | Addendum tidak cocok dengan koreksi Lab: isinya teks bebas (bukan versi nilai) dan penyetuju koreksi bukan penulis asli. Pola Optik (*koreksi lewat versi baru di modul pemilik*) cocok, tetapi butuh `RM-DEC` baru. Tanda tangan versi koreksi tidak tercatat di Rekam Medis. `Q-P43-01` | Desain jalur rekam medis tertahan sampai pilihan diputuskan bersama pemilik Rekam Medis |
| `CAP-P43-24` | Jumlah *koreksi menunggu* di Beranda bagi pemegang kewenangan rilis disiplin itu (`LAB-DEC-345`; `AUD-P43-06`) | Laboratorium | `Services/LabDashboardService.cs#GetTodayAsync:54` — `AwaitingValidationCount` dari `LabWorklistService#CountAwaitingValidationAsync:510` atas **seluruh** disiplin (`ResolveQueueDisciplines(null)` `:669`), **tanpa** saringan kewenangan pengguna; FE `laboratory-dashboard-rules.js:79`@120cceed/e822eaef3 | `Extend` | Kartu baru meniru pola itu. *Bagi pemegang kewenangan rilis* = saringan per pengguna yang belum pernah ada di Beranda (`Q-P43-04`) | — |
| `CAP-P43-25` | Waktu rilis pertama tetap utuh (`LAB-DEC-344`; `AUD-P43-08`) | Laboratorium + Rekam Medis | `Services/LabOperationalReportService.cs` — volume per `ReleasedAt` (`:70`–`72`), waktu tunggu `ChargeEligibleAt → ReleasedAt` (`:298`–`316`, `:434`), cito terlambat `ReleasedAt > tenggat` (`:416`); linimasa rekam medis menyaring dan mengurutkan menurut `ReleasedAt` (`LabMedicalRecordDocumentSource.cs:82`–`94`); status hasil turunan `DeriveResultStatus(ReleasedAt, …)` (`LabWorklistService.cs:450`); `LabPatientResultContentReader.cs:182`@120cceed | `Ready to reuse` | Syarat desain: waktu persetujuan koreksi disimpan **terpisah**; `ReleasedAt` tidak diubah | Bila ditimpa, waktu tunggu `S16a` memanjang dan hasil pindah tempat di linimasa |
| `CAP-P43-26` | Daftar *Koreksi menunggu persetujuan* dengan lama menunggu (`LAB-DEC-345`) | Laboratorium | Pola: `LabWorklistService#GetValidationQueueAsync:226` (tahap, disiplin, lama menunggu) dan daftar pantau kritis `LabCriticalEventService`; data pengajuan nol@120cceed | `Missing` | Data pengajuan belum ada; bentuk daftar dapat meniru antrean validasi | — |
| `CAP-P43-27` | Layar mengajukan, menyetujui, menolak, menarik koreksi; riwayat versi (`LAB-DEC-341`..`347`) | Laboratorium (FE) | FE `lab-result-v1-layout.jsx:243`–`289` bilah tombol hasil (Lapor Kritis, Preview/Unduh/Cetak, tombol nonaktif); `rg "koreksi\|ralat\|revisi"` atas berkas Lab: nol aksi koreksi hasil (hanya *Simpan Koreksi Specimen*); FE v1 tidak punya tombol koreksi hasil (`LAB-EVD-013`)@e822eaef3 | `Missing` | Tempat dan bentuk tombol `DEV_DISCRETION` dalam pola v1 | — |
| `CAP-P43-28` | Data koreksi dapat dikueri untuk laporan nanti (`LAB-DEC-348`) | Laboratorium | Nol tabel pengajuan koreksi; pola laporan `S16a` (`LabOperationalReportService`, `LabReportCsvWriter`, `LabReportXlsxWriter`)@120cceed | `Missing` | Ruas `LAB-DEC-348` masuk catatan pengajuan; laporannya slice lain | — |

### B. Fakta putaran 43 dipastikan

| Fakta | Hasil scan |
|---|---|
| `F43-1` daftar alasan sudah ada, satu daftar untuk *Kembalikan* dan koreksi | **Benar** (`CAP-P43-01`). devYoga baru berisi 2 alasan |
| `F43-2` hasil PK/MB di kolom pemeriksaan, tanpa tabel versi | **Benar**, dan lebih luas: MB menyimpan isolat + kepekaan di dua tabel anak tanpa versi (`CAP-P43-06`) |
| `F43-3` PA satu laporan per order | **Benar** (`CAP-P43-07`) |
| `F43-4` kejadian kritis satu per pemeriksaan/laporan | **Benar**, tetapi kuncinya tersebar ke pembuka, pembaca penanda, dan lima penyaring *belum tuntas* (`CAP-P43-10`..`12`) |
| `F43-5` dokumen pasien berversi | **Benar secara struktur**, tetapi belum pernah menerbitkan versi 2 (`CAP-P43-18`) |

### C. Jawaban bahan audit `AUD-P43-01`..`09`

| Bahan | Jawaban | `CAP` |
|---|---|---|
| `AUD-P43-01` rekam medis dan addendum | Pembaca membaca nilai langsung, *pernah diralat* tertulis mati `false`, dan `RM-DEC-057` mengikat. Addendum Rekam Medis tidak cocok bagi koreksi Lab; jalur *versi baru di modul pemilik* butuh `RM-DEC` | `22`, `23` |
| `AUD-P43-02` dokumen `S17-1` dan gerbang | Satu rumus gerbang untuk semua tindakan — tinggal menambah kode. Terbit versi 2 belum ada; *Perlu kirim ulang* siap. Dokumen satu per order | `17`..`21` |
| `AUD-P43-03` alasan koreksi | Siap; 2 alasan, izin terpasang | `01`, `02` |
| `AUD-P43-04` kode kewenangan dan rangkap | Siap dipakai; **satu pemegang** untuk PK dan MB di devYoga | `03`..`05` |
| `AUD-P43-05` kunci kejadian per versi | Indeks, pembuka, pembaca penanda, lima penyaring *belum tuntas*, evaluator beku | `10`..`14` |
| `AUD-P43-06` Beranda | Kartu *menunggu validasi* tanpa saringan pengguna | `24` |
| `AUD-P43-07` penjaga penyelesaian | Satu daftar penahan berjenis | `16` |
| `AUD-P43-08` `ReleasedAt` | Laporan, linimasa, status turunan — jangan diubah | `25` |
| `AUD-P43-09` versi MB/PA | Nol versi; MB berupa himpunan anak | `06`, `07` |

### D. Data uji di devYoga (baca-saja, 2026-12-16)

| Data | Isi |
|---|---|
| Hasil dirilis | PK 7 pemeriksaan (5 kritis), MB 2 (1 kritis), PA 3 laporan (2 bertingkat Kritis) |
| Kejadian kritis | 7, **seluruhnya tuntas**; 7 order berkejadian seluruhnya `Completed` |
| Dokumen pasien | 2 dokumen versi 1 `Current`; 2 pengiriman `Sent`, 1 `Failed` |
| Rekam medis | 9 `LaboratoryResult` + 3 `PathologyAnatomyResult` `Signed`, 0 addendum |

Uji koreksi normal → kritis dan kritis → normal dapat memakai hasil yang ada. Uji *kejadian lama belum dilaporkan ditutup
karena koreksi* butuh kejadian baru yang belum dilaporkan; uji dua orang PK/MB butuh pemegang kedua (`CAP-P43-05`).

### E. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| `Q-P43-01` | **Jalur rekam medis bagi koreksi Lab** (`CAP-P43-22`, `23`): (1) koreksi lewat **versi baru di modul Laboratorium** — rekam medis menampilkan versi berlaku bertanda *pernah diralat* dan riwayatnya dibaca dari Lab; tanpa addendum; perlu `RM-DEC` baru yang menambah `LaboratoryResult` dan `PathologyAnatomyResult` ke pola Optik (`RM-DEC-084`); `LAB-DEC-020` diamandemen; (2) tetap addendum — Laboratorium menulis teks addendum otomatis atas nama perilis asli; bertentangan dengan aturan penulis Rekam Medis; (3) lainnya | Keputusan lintas modul; pemilik Rekam Medis (`Clinical governance owner`) ikut memutus | **`DESIGN`** |
| `Q-P43-02` | **Satu pemegang kewenangan PK dan MB** (`CAP-P43-05`): sebelum `LAB-SIGN-002`, koreksi PK/MB yang wajib dua orang tidak dapat disetujui. (1) `LAB-SIGN-002` atas `LAB-DEC-346` menjadi **syarat go-live `S6-1`** bagi PK/MB; sampai itu koreksi PK/MB lewat prosedur manual `LAB-DEC-315`; (2) Kepala Instalasi menunjuk pemegang kode kedua sebelum go-live; (3) lainnya | Penunjukan dan konfirmasi klinis; jumlah pemegang di produksi tidak terbaca dari devYoga | `GO-LIVE` (desain tidak tertahan) |
| `Q-P43-03` | **Koreksi sebelum order Selesai** (dokumen pasien belum terbit): versi 1 yang terbit kemudian sudah memuat nilai koreksi. Apakah versi 1 itu tetap mencetak keterangan *Hasil revisi* (`LAB-DEC-347`)? (1) ya — setiap hasil yang pernah dikoreksi sesudah rilis bertanda, apa pun nomor dokumennya; (2) tidak — keterangan hanya pada dokumen yang menggantikan dokumen lain; (3) lainnya | Arti klinis keterangan revisi | `CONTRACT` |
| `Q-P43-04` | **Saringan kartu Beranda** (`CAP-P43-24`): (1) jumlah koreksi menunggu **hanya disiplin yang kode rilisnya dipegang pengguna** — saringan per pengguna pertama di Beranda; (2) seluruh disiplin bagi siapa pun yang membuka Beranda, seperti kartu *menunggu validasi*; (3) lainnya | Bunyi `LAB-DEC-345` vs pola Beranda yang ada | `CONTRACT` |
| `Q-P43-05` | **Cakupan penahanan cetak/kirim** (`CAP-P43-17`): dokumen pasien satu per order, sehingga koreksi satu pemeriksaan menahan dokumen seluruh order (mis. Kalium dikoreksi → Darah Lengkap di order yang sama ikut tertahan). (1) terima — tahan seluruh dokumen order; (2) lainnya | Akibat `LAB-DEC-341` pada struktur dokumen | `CONTRACT` |

### F. Unknown

| ID | Hal | Pemilik | Memblokir |
|---|---|---|---|
| `UNK-P43-01` | Kesediaan pemilik Rekam Medis menambah jenis dokumen Lab ke pola *koreksi lewat revisi* | Pemilik `rekam-medis` | Bagian dari `Q-P43-01` |
| `UNK-P43-02` | Jumlah pemegang `LAB-VAL-*`/`LAB-REL-*` di produksi | Kepala Instalasi | Bagian dari `Q-P43-02` |

**Pemicu impact scan berikutnya:** perubahan `LabCriticalEventConfiguration`, `LabCriticalEventOpener`/`LabCriticalEventReader`,
`LabCriticalNotificationDispatcher`, `LabCriticalEventService`, `LabCriticalFlagEvaluator`; `LabPatientResultDocumentService`,
`LabPatientDeliveryGate`, `LabPatientResultContentReader`; `LabMedicalRecordDocumentSource`; `ClinicalDocumentIntegrityService`,
`ClinicalNoteAddendumService#KoreksiLewatRevisi`; `LabOrderService#ReadCompletionBlockersAsync`; `LabDashboardService`;
`LabOperationalReportService`; model hasil PK/MB/PA; keputusan `RM-DEC` baru atas koreksi Lab.

---

## Impact Scan Revision 13 — 2026-12-10

**Pemicu.** Amendment pass putaran 41 (`00-interview-decisions.md` revision 155, `LAB-DEC-326`..`LAB-DEC-333`, `BR-161`,
`AC-402`..`AC-411`, fakta `F41-1`..`F41-8`, `LAB-OPEN-059`/`060`, `LAB-COORD-026`) membuka **`S5` nilai kritis dan
pelaporannya** di atas peta revision 12 yang basi: BE `1a112875` → `HEAD` `b1bc9449` (29 commit), FE `583d7e3a1` → `HEAD`
`ca4d2335e` (2 commit). Fakta `F41-*` dibaca langsung dari source saat wawancara; scan ini memastikannya dan mencari
bahan yang dapat dipakai ulang sebelum arsitektur domain.

*Nilai kritis* di sini berarti hasil yang mengancam jiwa dan wajib segera dikabarkan kepada dokter. Contoh: Kalium
7,2 mmol/L ketika batas kritis atasnya 6,5; biakan darah tumbuh MRSA; laporan PA berisi keganasan yang tak terduga.

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `1a112875..b1bc9449` + working tree | Working tree memuat perubahan `S4e` yang **belum di-commit** (`BE-LAB-108`..`112`: laporan PA, sign-off, worklist, rekam medis) — ikut dibaca karena titik rilis PA ada di sana. Dibaca pada working tree: batas nilai dan persetujuan batas kritis, penanda rujukan hasil PK, aturan kritis Mikrobiologi dan pemakaiannya, tingkat temuan PA, Antrean Validasi, titik rilis PK/MB/PA, penjaga penyelesaian order, Dokter Konfirmator, pusat pemberitahuan Human Resource, pekerja latar, DPJP rawat inap | `rg`, baca kode |
| FE `583d7e3a1..ca4d2335e` + working tree | Kolom hasil PK, formulir dan panel Mikrobiologi, bilah tombol v1, Antrean Validasi, layar persetujuan batas kritis, data induk Lab, lonceng navbar, aturan WhatsApp `S17-1` | Baca kode; **nol layar dijalankan untuk scan ini** |
| Basis data | `QuilvianNewDevYoga`, konsol Npgsql dengan `SET SESSION CHARACTERISTICS AS TRANSACTION READ ONLY`; 14 kueri `SELECT`, **nol penulisan**. Connection string tidak dicetak | Kueri baca-saja |

**Masukan.** `00-interview-decisions.md` revision 155 (sha256 `tr -d '\r'` = `94fcf0ae…0fb161e4`; berkas mentah CRLF =
`4719cb3c…bcceea14`). Kontrak `LAB-*-v1` tidak dibaca ulang — `S5` belum punya kontrak; kontrak yang berlaku
(`LAB-API-v1` `r52`, `LAB-VAL-v1` `r24`, `LAB-STATE-v1` `r14`, `LAB-PERM-v1` revision 21, `LAB-INT-v1` `r8`) dipakai
sebagai kontrak as-is.

**Tidak diaudit:** perilaku berjalan SignalR (`HrNotificationHub`) di peramban; isi pemberitahuan HR yang ada; layar FE
v1 sebagai rujukan tombol *Konfirmasi DPJP* (v1 hanya placeholder, `LAB-EVD-013`).

> ### Kesimpulan pendek
>
> **Bahan pemicu dan pemberitahuan sebagian besar sudah ada; inti `S5` — kejadian kritis, laporan baca ulang,
> eskalasi, daftar pantau — nol. Dua pertentangan dan satu celah besar di luar Laboratorium perlu diputus.**
>
> 1. **Lonceng tidak terbaca siapa pun (`CAP-P41-15`).** Pusat pemberitahuan HR dapat **mengirim** (`CAP-P41-14`),
>    tetapi izin membacanya (`HrdNotification : ViewOwn`) dipegang **nol jabatan** di devYoga, dan lonceng navbar FE
>    **tidak punya sumber data** — tidak memanggil API dan tidak mendengar SignalR. Tanpa keduanya, keputusan
>    `LAB-DEC-328` *lonceng* tidak sampai ke mata dokter. Ini milik Human Resource/platform, bukan Laboratorium.
> 2. **Batas kritis awal tidak lewat persetujuan (`CAP-P41-03`).** Batas kritis yang diisi saat **membuat** batas
>    nilai langsung berlaku; persetujuan hanya menjaga **perubahan**. Di devYoga 8 dari 10 batas berisi batas kritis
>    dan **nol** pengajuan pernah dibuat. `AC-403` (*batas yang belum disetujui tidak memicu penanda*) bertentangan.
> 3. **Persetujuan berlaku seketika, tanpa tanggal mulai berlaku (`CAP-P41-04`)**, padahal `LAB-DEC-175` dan
>    `LAB-DEC-327` menyebut *berlaku sejak tanggal mulai berlaku*.
> 4. **Penanda PK dapat menumpang mesin penanda rujukan (`CAP-P41-02`)**: penanda rujukan sudah dihitung dari batas
>    yang berlaku **saat hasil disimpan** lewat riwayat batas nilai, dan riwayat yang sama sudah mencatat
>    `CriticalLow`, `CriticalHigh`, dan `CriticalOptions` saat persetujuan.
> 5. **Penerima dapat dijangkau tanpa jembatan baru**: dokter → akun lewat `WorkforceProfileId` (19 dari 19 dokter
>    devYoga berakun), `NotifyWorkforceProfileAsync` mengirim langsung per dokter, dan pola DPJP aktif sudah dipakai
>    Rawat Inap.
> 6. **Pekerja latar belum ada di Laboratorium**, tetapi polanya ada (`CAP-P41-21`): pekerja reaksi transfusi Clinical
>    Management — putaran tiap menit, kunci baris `FOR UPDATE`, hitung percobaan, kirim di cakupan terpisah.

### A. Kemampuan yang disentuh putaran 41

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P41-01` | Batas kritis PK tersimpan per pemeriksaan, jenis kelamin, kelompok umur (`F41-1`) | Laboratorium | `Models/LabValueBound.cs#CriticalLow`, `#CriticalHigh`; `Models/LabValueOption.cs#IsCritical`; devYoga: 8 dari 10 batas berbatas kritis angka, 5 pilihan bertanda kritis@b1bc9449 | `Ready to reuse` | — | Lihat `CAP-P41-03` |
| `CAP-P41-02` | Penanda kritis PK **sejak hasil diisi**, memakai batas yang berlaku saat itu (`LAB-DEC-331`, `AC-403`) | Laboratorium | `Services/LabExaminationService.cs#ResolveReferenceFlagsAsync:1244`, `#LoadNormalRangesAtResultAsync` (membaca `LabValueBoundHistories` + `TryValueAtResult`); riwayat batas kritis ditulis saat persetujuan (`LabCriticalBoundApprovalService.cs#AppendHistory` untuk `CriticalLow`, `CriticalHigh`, `"CriticalOptions"`); `LabExaminationService.cs:1124` *"IsCritical sengaja tidak ikut"*; DTO `LabExaminationResultDtos.cs:218` *"Bukan penanda nilai kritis"*@b1bc9449 | `Extend` | Tambah ruas penanda kritis di samping `ReferenceFlag`, dihitung dengan mesin yang sama atas `CriticalLow`/`CriticalHigh`/`CriticalOptions`. Untuk mengurutkan antrean, penanda perlu **disimpan** saat hasil disimpan (`CAP-P41-10`) | Riwayat `CriticalOptions` berbentuk teks kode gabungan — perlu pembaca tersendiri |
| `CAP-P41-03` | Hanya batas kritis **yang disetujui** yang memicu penanda (`LAB-DEC-175`, `AC-403`) | Laboratorium | `LabValueBoundService.cs` jalur buat batas: `CriticalLow`/`CriticalHigh` dan pilihan `IsCritical` diterima langsung (`:338`, `:369`, `:386`); `#EnsureNoCriticalBoundChange:618` hanya menjaga **ubah**; devYoga: `LabValueBoundChangeRequest` **0 baris**@b1bc9449 | `Conflict` | Batas kritis awal berlaku tanpa penyetuju. Pilihan: anggap sah sebagai data awal, wajibkan pengajuan pertama, atau tandai *belum disetujui* — `Q-P41-01` | Pengusul tunggal dapat menanam batas kritis sembarang saat membuat batas nilai baru |
| `CAP-P41-04` | Nilai baru berlaku **sejak tanggal mulai berlaku** (`LAB-DEC-175`, `LAB-DEC-327`, `AC-410`) | Laboratorium | `LabCriticalBoundApprovalService.cs:232` *"mulai berlaku tepat di sini"* — diterapkan saat `approve`; `LabValueBoundChangeRequest` tanpa ruas tanggal berlaku@b1bc9449 | `Conflict` | Berlaku seketika saat disetujui. `Q-P41-02` | Setelan SLA/aturan MB/PA yang meniru pola ini akan mewarisi selisih yang sama |
| `CAP-P41-05` | Penanda kritis Mikrobiologi dari aturan aktif (`F41-2`, `LAB-DEC-103`) | Laboratorium | `Services/LabMicrobiologyCriticalRuleService.cs#IsCritical(organismId, antibioticId, result)`; `LabMicrobiologyResultService.cs:416-452` menilai **per baris kepekaan** saat dibaca; FE `lab-microbiology-result-form.jsx:486` lencana *Kritis*, `:141` peringatan *Aturan nilai kritis belum disetel*; devYoga 1 aturan aktif@b1bc9449/ca4d2335e | `Reuse with adapter` | (1) aturan **hanya kuman** (mis. MRSA, —, —) tidak menyala pada isolat tanpa uji kepekaan — penilai hanya dipanggil per baris kepekaan (`Q-P41-03`); (2) dinilai dengan aturan **saat dibaca**, bukan saat hasil disimpan — penanda perlu dibekukan saat rilis | Perubahan aturan sesudah rilis mengubah tampilan penanda hasil lama |
| `CAP-P41-06` | Perubahan aturan kritis MB lewat usulan-persetujuan (`LAB-DEC-327`) | Laboratorium | `Controllers/LabMicrobiologyCriticalRuleController.cs` `POST`/`PUT`/`DELETE` langsung, `[AccessPermission("LabMicrobiologyCriticalRule", "Create"/"Update"/"Delete")]`; devYoga: ketiganya dipegang *Dokter Penanggung Jawab Laboratorium*@b1bc9449 | `Extend` | Ubah langsung → pengajuan + persetujuan; templat `LabValueBoundChangeRequest` (`VAL-31`..`35`) | Sampai diubah, satu dokter dapat melonggarkan aturan sendirian |
| `CAP-P41-07` | Layar data induk aturan kritis MB | Laboratorium (FE) | `rg "microbiology-critical"` atas `src`: **nol** konsumen; menu data induk Lab tidak memuatnya@ca4d2335e | `Missing` | Layar daftar/usul/setujui | Isi `LAB-OPEN-041` tidak dapat diisi pengguna |
| `CAP-P41-08` | Pemicu PA = tingkat temuan *Kritis* (`F41-3`, BR-161 butir 1) | Laboratorium | `Models/LabPathologyReport.cs#FindingStatus`; `Enums/LaboratoryEnums.cs#LabPathologyFindingStatus.Critical = 3` (komentar `:605` *"milik S5"*); devYoga 1 laporan PA bertingkat Kritis@b1bc9449 | `Ready to reuse` | — | Diisi bebas patolog; tidak lewat empat mata |
| `CAP-P41-09` | Daftar kondisi kritis PA (`LAB-OPEN-046`) | Laboratorium | Nol model/ruas kondisi@b1bc9449 | `Missing` | Data induk + pilihan pada laporan PA | Isi menunggu `DR-LAB-003` |
| `CAP-P41-10` | Antrean Validasi mendahulukan hasil kritis (`LAB-DEC-331`) | Laboratorium | `Services/LabWorklistService.cs:311-312` urut `IsCito` lalu `WaitingSince`; `LabExamination` tanpa ruas penanda kritis@b1bc9449 | `Extend` | Simpan penanda saat hasil disimpan; urutan *kritis → cito → lama menunggu* | Menghitung penanda saat membaca antrean akan memuat batas per baris |
| `CAP-P41-11` | Kejadian dibuka saat rilis, sekali (`AC-404`) | Laboratorium | Titik rilis PK/MB: `Services/LabResultValidationService.cs:279` (`ReleasedAt = now`, satu `SaveChangesAsync` bersama riwayat dan dokumen rekam medis, `:294`); PA: `Services/LabPathologyReportSignOffService.cs:220`, `:250` (laporan + seluruh pemeriksaan, satu `SaveChangesAsync`)@b1bc9449 (+ working tree `S4e`) | `Extend` | Tambahkan baris kejadian pada unit kerja yang sama di kedua titik | Dua titik rilis — keduanya wajib, kalau tidak PA atau PK terlewat |
| `CAP-P41-12` | Kejadian kritis, percobaan pemberitahuan, laporan baca ulang, catatan tambahan, eskalasi (BR-161 butir 2–8) | Laboratorium | Nol tabel/ruas; `LabTransitionHistory` hanya riwayat status order@b1bc9449 | `Missing` | Konsep baru — bahan arsitektur domain | — |
| `CAP-P41-13` | Order tak bisa Selesai selama ada kejadian belum tuntas (`LAB-DEC-330`, `AC-402`) | Laboratorium | `Services/LabOrderService.cs#ReadCompletionBlockersAsync:1767` (pemeriksaan terhitung belum rilis + keadaan laporan PA) → `409` `LAB_ORDER_COMPLETION_BLOCKED` beserta daftar@b1bc9449 | `Extend` | Tambah jenis penahan *kejadian kritis belum dilaporkan* pada daftar yang sama | Penyerahan hasil ke pasien ikut tertahan (gerbang `OrderNotCompleted`) — sesuai keputusan |
| `CAP-P41-14` | Mengirim pemberitahuan dalam aplikasi kepada dokter (`LAB-DEC-328`) | Human Resource | `HrServiceManagement/Services/IHrdNotificationService.cs` — `NotifyUserAsync`, `NotifyUsersAsync`, **`NotifyWorkforceProfileAsync`**, `NotifyPermissionHoldersAsync`; `HrdNotificationRequest` (judul, isi, `Category` teks bebas ≤60, prioritas, `DeepLinkUrl`, `SourceModule`, `ReferenceType`/`ReferenceId`, **`DedupKey`** berindeks unik); simpan ke `HrdNotification` + SignalR `HrNotificationHub`; mengembalikan jumlah terkirim (0 = tanpa akun aktif). Gerbang `IUnifiedNotificationGatewayService#SendInstantNotificationToUserAsync` mematok kategori `WORKFLOW` dan tautan bawaan kotak persetujuan HR; **nol** pemakai di luar HR; devYoga 9 pemberitahuan, seluruhnya HR@b1bc9449 | `Reuse with adapter` | Pakai `IHrdNotificationService` langsung (bukan gerbang). Layanan memanggil `SaveChangesAsync` pada `ApplicationDbContext` **bersama** → jangan dipanggil di dalam transaksi rilis; kirim sesudah rilis tersimpan lewat pekerja (`CAP-P41-21`). Izin pemilik `LAB-COORD-026` | Bila dipanggil di tengah rilis, perubahan Lab tersimpan sebagian |
| `CAP-P41-15` | Dokter **membaca** pemberitahuan (`LAB-DEC-328`, `AC-405`) | Human Resource / platform FE | BE `HrdNotificationController` `GET api/v1/self-service/hr/notifications`, `unread-count`, `read` — `[AccessPermission("HrdNotification", "ViewOwn"/"MarkRead")]`; devYoga: `ViewOwn` dipegang **0 dari 38 jabatan**. FE `src/components/features/navbars/navbars.jsx` lonceng membaca `state.Notification…unreadCount` yang **tidak diisi slice mana pun**; klik hanya memancarkan `navbar-notification-click` tanpa pendengar; `rg "notifications"` atas `src/lib`: nol layanan@b1bc9449/ca4d2335e | `Missing` | Butuh (1) pemberian `ViewOwn`/`MarkRead` ke jabatan dokter, (2) lonceng FE berisi daftar + tautan, (3) klien SignalR. Seluruhnya di luar Laboratorium — perlu masuk `LAB-COORD-026` (`Q-P41-04`) | **Tinggi:** tanpa ini pemberitahuan tersimpan tetapi tak terlihat; eskalasi tetap berjalan dan beban jatuh ke telepon |
| `CAP-P41-16` | Dokter → akun pengguna | Human Resource (data) | `ApplicationUser.WorkforceProfileId` ↔ `MstDoctor.WorkforceProfileId`; dipakai `LabClinicalPrivilegeResolver.cs:97-101` dan `LabConfirmingDoctorResolver`; devYoga 19 dari 19 dokter aktif berakun aktif@b1bc9449 | `Ready to reuse` | — | Dokter perujuk luar (`MstReferralDoctor`) tidak berakun — sesuai `LAB-DEC-332` |
| `CAP-P41-17` | Menentukan *dokter pemesan* (`LAB-OPEN-059`) | Laboratorium + Pendaftaran | `LabOrderService.cs:592-598` `ReferringDoctorName` = dokter kunjungan, bila kosong dokter perujuk; `LabOrder#InstructingDoctorId` (pesanan rawat inap oleh perawat, `RWI-DEC-153`), `#RequestedByUserId`; devYoga: 33 order, 0 berdokter instruksi, 0 rawat inap@b1bc9449 | `Reuse with adapter` | Urutan yang ada (**kunjungan → perujuk**) berbeda dengan arah `LAB-OPEN-059` (**instruksi → penginput → kunjungan**) — `Q-P41-05` | Dua layar dapat menyebut "dokter pengirim" berbeda dari penerima pemberitahuan |
| `CAP-P41-18` | DPJP episode aktif (`LAB-OPEN-060`) | Rawat Inap | `InPatientManagement/Services/InpAdmissionSourceReader.cs:136-139` — DPJP = `AssignmentRole == Dpjp`, `EndDateTime == null`, `!IsDelete`, urut `SequenceNumber` turun; `InpEpisodeStatus` `Admitted`/`DischargePending` = berjalan; `LabOrder#InpEpisodeId`; `EncounterStatus` `Completed`/`Cancelled`/`NoShow`@b1bc9449 | `Reuse with adapter` | Salin aturan baca DPJP (baca-saja, `ApplicationDbContext` yang sama) | Data uji rawat inap di devYoga nol — uji butuh episode buatan |
| `CAP-P41-19` | Memilih penerima laporan dari daftar (`LAB-DEC-332`) | Laboratorium | `GET lab-examinations/{id}/confirming-doctor-options` `[AccessPermission("LabExamination","Read")]` — `LabConfirmingDoctorResolver`: dokter jaga aktif (`TrxOnCallAssignment`) lalu jalur jatuh daftar dokter aktif berbatas, membawa `WhatsAppNumber`@b1bc9449 | `Reuse with adapter` | Tambah dokter pemesan/DPJP kejadian di atas daftar; tenaga non-dokter (perawat ruangan) tidak ada → isian ketik | — |
| `CAP-P41-20` | WhatsApp manual berbantu tanpa data klinis (`LAB-DEC-328`) | Laboratorium | Pola `S17-1`: `lab-patient-delivery-rules.js` (persiapan WhatsApp, hasil kirim manual); nomor dokter dari `LabConfirmingDoctorResolver`; tempat tombol: `lab-result-v1-layout.jsx:184-241` tombol nonaktif *Konfirmasi DPJP / Dokter Lantai* bertuliskan *"Belum tersedia"*@ca4d2335e | `Reuse with adapter` | Teks tetap tanpa nilai; tombol v1 yang ada menjadi pintu *Lapor Kritis* | — |
| `CAP-P41-21` | Pekerjaan latar eskalasi dan pengiriman ulang (`LAB-DEC-329`, `AC-406`) | Platform (pola) | `ClinicalManagement/Services/CliTransfusionReactionNoticeWorker.cs` (`BackgroundService`, `PeriodicTimer` 1 menit, ambil 100) + `CliTransfusionReactionDeliveryService.cs` (transaksi, `SELECT … FOR UPDATE`, `NoticeAttemptCount++`, cakupan terpisah, status `Failed` lalu dicoba ulang); `Program.cs:153` `runBackgroundJobs` (peran `All`/`Worker`) dipakai pekerja HR; Laboratorium **nol** pekerja@b1bc9449 | `Reuse with adapter` | Pekerja Lab baru mengikuti pola itu dan bendera `runBackgroundJobs`; kunci baris mencegah eskalasi ganda | Pekerja transfusi didaftarkan **tanpa** bendera — jangan ditiru |
| `CAP-P41-22` | Setelan batas waktu dan penerima eskalasi per disiplin per tingkat (`LAB-DEC-329`, `LAB-OPEN-047`) | Laboratorium | `Models/LabDisciplineSetting.cs` hanya label konsultan, catatan, format nomor laporan; nol ruas batas waktu/tingkat@b1bc9449 | `Missing` | Setelan baru berpengajuan (`CAP-P41-06` templat). Penerima *jabatan* di sistem ini = pasangan **departemen + jabatan** (`SysAccessPolicy`) | — |
| `CAP-P41-23` | Daftar pantau kejadian belum tuntas (BR-161 butir 6, `AC-411`) | Laboratorium | Pola: `GET lab-worklists/cito-overdue` (`LabWorklistService.cs#GetCitoOverdueAsync:108`, menit lewat batas dari kebijakan per pemeriksaan)@b1bc9449 | `Missing` | Data kejadian belum ada; bentuk daftar dapat meniru cito-overdue | — |
| `CAP-P41-24` | Izin pelaporan kritis dan pembacanya (`LAB-DEC-332`) | Laboratorium | Pola `[AccessPermission]` + registri `SysActionAccess`; devYoga: `LabCriticalBound : Read/Approve` dipegang **0 jabatan** (hanya superadmin)@b1bc9449 | `Missing` | Sumber daya izin baru; pemberian ke Analis/Dokter Lab dan Kepala Instalasi = data uji | Uji persetujuan batas kritis butuh pemberian izin dulu |
| `CAP-P41-25` | Penanda KRITIS di layar isi hasil PK (`LAB-DEC-331`) | Laboratorium (FE) | `lab-clinical-pathology-result-columns.jsx:98` *"penanda kritis — milik S5"*; `lab-worklist-rules.js:380` sama; MB sudah menampilkan lencana per baris kepekaan (`CAP-P41-05`); PA memilih tingkat temuan di formulir laporan@ca4d2335e | `Extend` | Kolom/lencana PK + lencana antrean; MB dan PA cukup membaca penanda dari backend | — |

**Fakta tambahan (bukan kebutuhan putaran 41).** Working tree backend dan frontend masih memuat pekerjaan `S4e` yang
belum di-commit (`BE-LAB-108`..`112`, `FE-LAB-65`..`67`); SHA di atas belum mencakupnya.

### B. Ketidakcocokan dengan decision log

| Butir | Yang tertulis | Yang ada di source | Akibat |
|---|---|---|---|
| `F41-1` | Batas kritis dan pilihan kritis *"keduanya lewat usulan-persetujuan"* | Hanya **perubahan** lewat persetujuan; nilai awal saat batas dibuat langsung berlaku (`CAP-P41-03`) | `F41-1` dipertajam; `Q-P41-01` |
| `LAB-DEC-175`, `LAB-DEC-327`, `AC-410` | Berlaku sejak tanggal mulai berlaku | Berlaku seketika saat disetujui (`CAP-P41-04`) | `Q-P41-02` |
| `F41-2`, BR-161 butir 1 | Kombinasi organisme–antibiotik–interpretasi yang cocok aturan | Penilai hanya per baris kepekaan; aturan *hanya kuman* tidak menyala pada isolat tanpa uji kepekaan (`CAP-P41-05`) | `Q-P41-03` |
| `F41-4`, `LAB-DEC-328` | Lonceng sampai ke dokter | Pengiriman ada; pembacaan tidak (izin nol jabatan, lonceng FE kosong) — `CAP-P41-15` | `LAB-COORD-026` perlu diperluas; `Q-P41-04` |
| `LAB-OPEN-059` | Arah: instruksi → penginput → kunjungan | Layar yang ada menyebut *dokter pengirim* = kunjungan → perujuk (`CAP-P41-17`) | `Q-P41-05` |

### C. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| `Q-P41-01` | Batas kritis yang diisi saat **membuat** batas nilai (`CAP-P41-03`): (1) wajib lewat pengajuan pertama — batas baru tersimpan tanpa batas kritis, lalu diajukan; batas lama di devYoga dianggap *belum disetujui* sampai diajukan ulang; (2) batas awal dianggap sah dan hanya perubahan yang diajukan (apa adanya); (3) lainnya | Keputusan keselamatan dan beban kerja Kepala Instalasi | **`DESIGN`** (sumber penanda PK) |
| `Q-P41-02` | Tanggal mulai berlaku (`CAP-P41-04`): (1) tambah ruas *berlaku mulai* pada pengajuan batas kritis, SLA, aturan MB, kondisi PA — sesuai bunyi `LAB-DEC-175`; (2) berlaku saat disetujui, bunyi keputusan diamandemen; (3) lainnya | Bunyi keputusan vs perilaku terbangun | `CONTRACT` |
| `Q-P41-03` | Aturan MB *hanya kuman* pada isolat tanpa uji kepekaan (`CAP-P41-05`): ikut memicu penanda per isolat, atau hanya kombinasi berbaris kepekaan? | Arti klinis aturan; `DR-LAB-002` | `DESIGN` |
| `Q-P41-04` | Lonceng yang tak terbaca (`CAP-P41-15`): (1) perluas `LAB-COORD-026` — HR memberi `ViewOwn`/`MarkRead` ke jabatan dokter dan menyediakan lonceng FE berisi daftar; `S5` tetap dibangun dan go-live pemberitahuan menunggu; (2) Laboratorium membuat daftar pemberitahuan sendiri di layar Lab; (3) lainnya | Pembagian kerja lintas modul | `IMPLEMENTATION` bagian pemberitahuan; desain tidak tertahan |
| `Q-P41-05` | Penerima *dokter pemesan* (`CAP-P41-17`): ikuti arah `LAB-OPEN-059` (instruksi → penginput → kunjungan → perujuk), atau samakan dengan *dokter pengirim* yang sudah tampil (kunjungan → perujuk)? | Keputusan pemilik modul; keduanya sah dari source | `CONTRACT` (menutup `LAB-OPEN-059`) |

### D. Unknown

| ID | Hal | Pemilik | Memblokir |
|---|---|---|---|
| `UNK-P41-01` | Perilaku SignalR `HrNotificationHub` bagi akun dokter (hub berjalan, tetapi tidak ada klien FE untuk diamati) | Pemilik `human-resource` | Tidak bagi desain; bagian dari `Q-P41-04` |
| `UNK-P41-02` | Apakah `NotifyWorkforceProfileAsync` boleh dipanggil oleh modul lain tanpa kategori baru terdaftar (kategori teks bebas, tanpa daftar yang ditegakkan) | Pemilik `human-resource` | `IMPLEMENTATION`; masuk `LAB-COORD-026` |

**Pemicu impact scan berikutnya:** perubahan `LabValueBoundService`/`LabCriticalBoundApprovalService`,
`LabExaminationService#ResolveReferenceFlagsAsync`, `LabMicrobiologyCriticalRuleService`, `LabResultValidationService`
dan `LabPathologyReportSignOffService` (titik rilis), `LabOrderService#ReadCompletionBlockersAsync`,
`LabWorklistService` (urutan antrean); perubahan `IHrdNotificationService`, `HrdNotificationController`, lonceng navbar
FE; perubahan `InpDoctorAssignment`/`InpEpisodeStatus`; commit pekerjaan `S4e` yang kini di working tree.

---

## Impact Scan Revision 12 — 2026-12-08

**Pemicu.** Amendment pass putaran 37 (`00-interview-decisions.md` revision 148, `LAB-DEC-299`..`LAB-DEC-306`, `BR-158`,
`LAB-FE-037`, `LAB-COORD-024`) menambah **jalan pintas pendaftaran pasien baru dari menu Penerimaan Sampling/Specimen**
di atas peta revision 11 yang basi: BE `cce1dbf5` → `HEAD` `1a112875` (185 commit), FE `11b3aaece` → `HEAD` `583d7e3a1`
(161 commit). Pemilik modul memilih impact scan sebelum desain (langkah berikutnya putaran 37).

*Jalan pintas* di sini berarti: petugas mencari pasien di Penerimaan, tidak menemukannya, menekan **Daftarkan Pasien
Baru**, melengkapi data di halaman Tambah Pasien milik Manajemen Pasien, lalu kembali ke Penerimaan dengan pasien baru
terpilih. Contoh: pencarian *Rina Kartika*, NIK `3174055203900002` kosong → Tambah Pasien terbuka berisi nama, NIK, dan
tanggal lahir → Simpan → kembali ke Penerimaan, Rina terpilih dengan No. RM barunya.

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `cce1dbf5..1a112875` | `PatientController.cs`, layanan pasien `MasterData`, `LabPatientRegistrationController`/`Service`: **nol perubahan** dalam rentang ini. Perubahan Lab lain di rentang (dokumen hasil pasien, reschedule) di luar permukaan putaran 37. Dibaca pada `HEAD`: aksi buat pasien (`POST /patients`, `POST /patients/admin`), validasi identitas ganda, alokasi No. RM, kebijakan `KioskRead` (`Program.cs`), penegakan `AccessPermission` | `git diff --stat`, baca kode |
| FE `11b3aaece..583d7e3a1` | Layar dan hook Penerimaan, pencarian pasien, editor Tambah Pasien, utilitas isian awal: **nol perubahan** dalam rentang ini. Dibaca pada `HEAD`: `usePermission`/`permission-slice`, `master-data-patient-slice`, `use-master-data-patient-editor`, `patient-prefill-utils`, `use-lab-specimen-reception`, `use-lab-reception-patient-lookup`, `use-lab-patient-registration-form`, konsumen `/patients/admin` | Baca kode; **nol layar dijalankan untuk scan ini** (tangkapan layar putaran 37 sebagai pendukung) |
| Basis data | Tidak ada kueri baru; fakta izin `F37-4` diambil dari kueri baca-saja putaran 37 (2026-12-08) | — |

**Masukan.** `00-interview-decisions.md` revision 148 (sha256 `tr -d '\r'` = `626c2066…8b25fd4a`; berkas mentah CRLF =
`e0b85631…7d291d224`). Kontrak `LAB-*-v1` tidak dibaca ulang — putaran 37 tidak menyentuh kontrak backend Laboratorium.

**Tidak diaudit:** perilaku berjalan dengan akun non-superadmin (tidak ada sandi akun pemegang `Patient : Create` di
sesi ini); aturan internal formulir Tambah Pasien di luar penolakan identitas ganda.

> ### Kesimpulan pendek
>
> **Hampir seluruh bahan sudah ada. Satu pertentangan menahan `LAB-DEC-301`: halaman Tambah Pasien tidak memakai izin
> `Patient : Create`.**
>
> 1. **Pertentangan izin (`CAP-P37-03`).** Tambah Pasien mengirim ke `POST …/patients`, yang dijaga kebijakan `KioskRead`:
>    hanya **SuperAdmin, Administrator, dan akun kiosk** yang lolos. Izin `Patient : Create` hanya menjaga
>    `POST …/patients/admin` — jalur yang dipakai Rawat Inap dan IGD, **bukan** halaman Tambah Pasien. Akibatnya,
>    petugas Lab yang kelak diberi `Patient : Create` tetap ditolak `403` saat menyimpan, sedangkan tombol
>    `LAB-DEC-301` akan aktif baginya. Hal yang sama sudah berlaku hari ini bagi Dokter Umum dan petugas check-in MCU.
> 2. **Pemilihan otomatis hampir tersedia (`CAP-P37-07`).** Penerimaan **sudah** membaca `patientId` dan
>    `medicalRecordNumber` dari alamat halaman (jalur Daftar Pasien OTC) lalu memilih pasien yang cocok. Respons simpan
>    pasien sudah memuat `Id` dan `MedicalRecordNumber`. Yang kurang hanya alamat kembali dari Tambah Pasien
>    (`LAB-COORD-024`).
> 3. **Izin di layar wajib memakai keputusan ketat (`CAP-P37-01`).** `usePermission` menjawab *boleh* selama daftar izin
>    belum termuat; pemakaian apa adanya membuat tombol sempat aktif bagi yang tidak berhak.
> 4. **Penolakan pasien ganda hanya lewat nomor identitas (`CAP-P37-08`)**: `409` *"Nomor identitas sudah digunakan oleh
>    patient lain."* Tidak ada pencocokan nama + tanggal lahir.

### A. Kemampuan yang disentuh putaran 37

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P37-01` | Layar tahu apakah pengguna memegang `Patient : Create` (`LAB-DEC-301`, bahan trace a) | Platform (FE auth) | `QuilvianSystemFrontendDev/src/lib/state/slice/auth/permission-slice.jsx#selectPermissionDecision`, `#resolvePermissionDecision` (keputusan ketat: `allowed`/`denied`/`unknown`; `unknown` selama memuat atau gagal); `src/lib/hooks/auth/use-permission.jsx#useEffectivePermissions().decide`; sumber `GET /v1/auth/permissions`@583d7e3a1 | `Ready to reuse` | Pakai keputusan ketat dan perlakukan `unknown` sebagai **nonaktif**. **Jangan** `usePermission` apa adanya: `#selectHasPermission` menjawab `true` selama daftar belum termuat (sengaja, untuk aksi non-peka) | Tombol sempat aktif bagi yang tidak berhak bila salah memilih hook |
| `CAP-P37-02` | Pasangan `Patient : Create` terdaftar dan dapat diberikan per jabatan | Administrator (registri), Manajemen Pasien | `PatientController.cs#CreatePatientForAdmin:818-827` `[AccessPermission("Patient","Create")]`; `#CreateNewbornPatient` `[AccessAction("Create")]`; kueri baca-saja 2026-12-08: dipegang Medis / Dokter Umum (`F37-4`)@1a112875 | `Ready to reuse` | Pemberian ke jabatan penerimaan Lab = keputusan admin/RS (di luar putaran) | — |
| `CAP-P37-03` | Halaman Tambah Pasien menyimpan atas nama pemegang `Patient : Create` | Manajemen Pasien | FE `src/lib/state/slice/health-services/patient-management/master-data/master-data-patient-slice.jsx#createPatient:99-100` → `POST /v1/health-services/patient-management/master-data/patients`; BE `PatientController.cs#CreatePatient:494-509` `[HttpPost]`+`[HttpPost("kiosk")]`+`[Authorize(Policy = KioskReadPolicy)]`, **tanpa** `[AccessPermission]`; `Program.cs:2063-2083` `KioskRead` = peran `SuperAdmin`/`Administrator`/`Kiosk` atau klaim kiosk; `[AccessAction]` hanya metadata registri (`Services/Security/PermissionRegistryDescriptor.cs`), penegak izin = `Filters/AccessPermissionFilter.cs`. Pembanding: Rawat Inap `inpatient-admission-patient.service.js:28` dan IGD `emergency-registration.service.js:25` memakai `…/patients/admin`@1a112875/583d7e3a1 | `Conflict` | Tambah Pasien perlu memakai `POST …/patients/admin` (dijaga `Patient : Create`) bagi pengguna staf. Perubahan milik Manajemen Pasien — bahan `Q-P37-01` | **Tinggi:** tanpa ini tombol aktif `LAB-DEC-301` berakhir `403` bagi setiap petugas non-admin; ikut memengaruhi check-in MCU (`FE-MCU-009`) |
| `CAP-P37-04` | Isian awal nama, NIK + jenis identitas *KTP*, tanggal lahir lewat token (`LAB-DEC-303`) | Manajemen Pasien (pola) | `src/utils/health-services/patient-management/master-data/patient/patient-prefill-utils.js#storePatientPrefill`, `#takePatientPrefill` (`PATIENT_PREFILL_FIELDS`, `sessionStorage`, sekali baca, TTL 30 menit, tanggal `YYYY-MM-DD`, `returnTo` path internal); `KTP` = nilai bawaan formulir pasien (`patient-constants.jsx:42`); pemakai `use-mcu-walk-in.jsx:193-195`@583d7e3a1 | `Ready to reuse` | Lab memetakan filter ke `fullName`, `identityNumber`, `identityType`, `birthDate` | Token tidak terbawa ke tab lain (per tab) — sudah tercatat `BR-158` |
| `CAP-P37-05` | Kembali ke Penerimaan sesudah Simpan/Batal, membawa pasien baru (`LAB-DEC-304`, `LAB-COORD-024`) | Manajemen Pasien | `use-master-data-patient-editor.jsx#handleCancel:126-137` (Batal → `returnTo`), `#handleSubmit:150-157` (Simpan → `router.push(returnTo)` **tanpa** ID; ID dan slug baru tersedia di `item`)@583d7e3a1 | `Extend` | Tambahkan data pasien baru ke alamat kembali, opsional (MCU tak terganggu). Bentuk yang langsung cocok dengan `CAP-P37-07`: `patientId` + `medicalRecordNumber` | No. RM masuk alamat halaman — lihat `Q-P37-02` |
| `CAP-P37-06` | No. RM dan ID pasien terbit saat Simpan (bahan trace c) | Manajemen Pasien | `PatientController.cs#CreatePatient:548-573` `_identifierAllocationService.AllocateAsync()` di dalam transaksi; respons `:704-720` memuat `Id`, `PatientCode`, `MedicalRecordNumber`@1a112875 | `Ready to reuse` | — | Di Staging tanpa guard sah → `503` `PATIENT_RESERVATION_GUARD_CONFIG_INVALID` (bukan urusan Lab) |
| `CAP-P37-07` | Penerimaan memilih pasien dari parameter alamat (`LAB-DEC-304`) | Laboratorium (FE) | `use-lab-specimen-reception.jsx:99-110` membaca `patientId`, `patientName`, `medicalRecordNumber`, `encounterId` dari alamat; `use-lab-reception-patient-lookup.jsx:107-132` mencari No. RM sekali lalu memilih yang `patientId`-nya cocok; mode kiosk hanya bila ada `encounterId` (`lab-specimen-reception-view.jsx:145`)@583d7e3a1 | `Reuse with adapter` | Jalur ini **memerlukan No. RM**; `patientId` saja tidak memicu apa pun. Tanpa `encounterId` layar tetap mode non-kiosk (benar untuk putaran 37). Perlu penanda pesan *Pasien belum dipilih — cari kembali* bila pencocokan gagal | Pencarian No. RM gagal diam-diam (`catch` kosong) — pesan `LAB-DEC-304` harus ditambahkan |
| `CAP-P37-08` | Tambah Pasien menolak pasien ganda (bahan trace b) | Manajemen Pasien | `PatientController.cs#ValidateRequestAsync:2607-2627` — nomor identitas sama (tanpa melihat jenis identitas, abaikan huruf besar-kecil, kecuali data terhapus) → `409` `PATIENT_IDENTITY_ALREADY_EXISTS` *"Nomor identitas sudah digunakan oleh patient lain."*; FE `use-master-data-patient-editor.jsx:157` toast *Gagal menyimpan* + pesan itu, tetap di halaman@1a112875/583d7e3a1 | `Ready to reuse` | — | Tanpa NIK (bayi, WNA tanpa paspor) atau ejaan nama berbeda → tidak ada penolakan; sesuai `BR-158` jalur tidak normal |
| `CAP-P37-09` | Konfirmasi sebelum isian hilang (`LAB-DEC-302`, bahan trace d) | Laboratorium (FE) | Isian yang terhitung: `use-lab-patient-registration-form.jsx#EMPTY_FORM:39-49` (`paymentMethodId`, `patientInsuranceId`, `referralNumber`, `referralInstitutionId`, `referralDoctorId`, `notes` = *Diagnosa Awal*); `use-lab-specimen-reception.jsx:161-188` (`discipline` = *Kategori Lab*, `selection.rows` = pemeriksaan, `citoIds`, `materialForm` — `lab-reception-rules.js#EMPTY_MATERIAL_FORM:24-31`: jenis, volume, satuan, *Tanggal Sampling*, keterangan specimen —, `receptionNote` = *Keterangan*); komponen `ConfirmModal` V2@583d7e3a1 | `Reuse with adapter` | Fungsi "ada isian" membandingkan ruas di atas dengan nilai kosongnya. **Tidak** dihitung: filter pencarian, `patientType` bawaan, `paymentType` bawaan Tunai, `serviceUnitId` (diisi sistem) | Ruas baru kelak lupa ditambahkan ke fungsi itu |
| `CAP-P37-10` | Tombol *Daftarkan Pasien Baru* dan teks peringatan `LAB-DEC-306` | Laboratorium (FE) | `lab-specimen-reception-view.jsx:372-377` — peringatan tanpa tombol, teks lama *"belum dapat didaftarkan dari form ini"*; `notFound` dari `use-lab-reception-patient-lookup.jsx:55`@583d7e3a1 | `Extend` | Tambah tombol + teks baru di blok yang sama; hanya non-kiosk | — |
| `CAP-P37-11` | Cari ulang manual dengan NIK selama `LAB-COORD-024` belum ada (`LAB-DEC-305`) | Laboratorium (FE) | Catatan layar Penerimaan: No. RM/NIK langsung memilih pasien yang cocok (`F37-6`)@583d7e3a1 | `Ready to reuse` | — | — |
| `CAP-P37-12` | Laboratorium tidak menulis data pasien (`AC-45`, `AC-383`) | Laboratorium | `rg` atas layanan/hook/view/slice Lab FE: nol `patients` tulis, nol `createPatient`; BE `Areas/HealthServices/LaboratoryManagement`: nol `Add`/`Update` `MstPatient`@1a112875/583d7e3a1 | `Ready to reuse` | Pertahankan — tombol hanya navigasi | — |

**Fakta tambahan (bukan kebutuhan putaran 37).** Jalur Daftar Pasien OTC membawa **nama pasien** di alamat halaman
(`patientName`, `use-lab-specimen-reception.jsx:104`), berbeda dengan pola `FE-MCU-009` yang sengaja menjauhkan data
pribadi dari alamat halaman. Dicatat untuk pemilik modul; tidak diubah putaran ini.

### B. Ketidakcocokan dengan decision log

| Butir | Yang tertulis | Yang ada di source | Akibat |
|---|---|---|---|
| `LAB-DEC-301`, `BR-158` aturan 2, `AC-378` | Tombol aktif bagi pemegang `Patient : Create` | Tambah Pasien menyimpan lewat `KioskRead` — `Patient : Create` tidak berpengaruh (`CAP-P37-03`) | Pemegang izin tetap ditolak `403`; `Q-P37-01` |
| `F37-4` | *"tombol yang dibuka analis hari ini akan berakhir dengan penolakan `403`"* — dikaitkan dengan ketiadaan `Patient : Create` | Penolakan terjadi **untuk semua non-admin**, termasuk Dokter Umum yang memegang izin itu | Fakta `F37-4` perlu dipertajam pada pass berikutnya; arah keputusan tidak berubah |
| `LAB-DEC-304`, `LAB-COORD-024` | Manajemen Pasien mengembalikan **ID** pasien baru | Jalur pilih-otomatis Penerimaan yang sudah ada memerlukan **No. RM** (`CAP-P37-07`) | Isi alamat kembali = `patientId` + `medicalRecordNumber`, atau Lab menambah pencarian per ID — `Q-P37-02` |

### C. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| `Q-P37-01` | `CAP-P37-03`: (1) ajukan ke pemegang Manajemen Pasien agar Tambah Pasien memakai `POST …/patients/admin` bagi pengguna staf — digabung ke `LAB-COORD-024` atau butir koordinasi tersendiri —, dan selama belum ada, tombol **aktif hanya bagi pengguna yang lolos penjaga simpan yang sebenarnya**; (2) biarkan `LAB-DEC-301` apa adanya dan terima `403` bagi non-admin; (3) lainnya | Perubahan milik modul lain; sikap tombol keputusan pemilik modul | **`DESIGN`** (syarat aktif tombol) |
| `Q-P37-02` | Isi alamat kembali `LAB-COORD-024`: `patientId` + `medicalRecordNumber` (cocok dengan jalur pilih-otomatis yang ada; No. RM tampil di alamat halaman), atau `patientId` saja dengan Lab menambah pembacaan per ID (nol data identitas di alamat), atau lewat `sessionStorage` seperti isian awal? | Keputusan privasi dan pembagian kerja; source menyediakan ketiganya | `DESIGN` |

### D. Unknown

| ID | Hal | Pemilik | Memblokir |
|---|---|---|---|
| `UNK-P37-01` | Bukti berjalan bahwa pemegang `Patient : Create` non-admin ditolak `403` di Tambah Pasien — dibuktikan dari kode, belum dijalankan (tidak ada sandi akun Dokter Umum di sesi ini) | Yoga Aji Pratama (sandi akun uji) | Tidak bagi desain; dianjurkan sebelum `Q-P37-01` diputus |

**Pemicu impact scan berikutnya:** perubahan `PatientController` (aksi buat pasien, kebijakan `KioskRead`, validasi
identitas), `master-data-patient-slice#createPatient`, `use-master-data-patient-editor` (alamat kembali),
`patient-prefill-utils`; perubahan `permission-slice`/`usePermission`; perubahan jalur prefill Penerimaan
(`use-lab-specimen-reception`, `use-lab-reception-patient-lookup`).

---

## Impact Scan Revision 11 — 2026-11-27

**Pemicu.** Amendment pass putaran 34 (`00-interview-decisions.md` revision 144, `LAB-DEC-278`..`LAB-DEC-288`) membuka
penahan `BE-LAB-41` — **pengiriman hasil final Lab ke pasien** — di atas peta revision 10 yang basi: BE `4d2c0162` →
`HEAD` `cce1dbf5` (60 commit), FE `004524f4c` → `HEAD` `11b3aaece` (18 commit). Pemilik modul memilih impact scan
sebelum desain (langkah berikutnya putaran 34).

*Pengiriman hasil ke pasien* di sini berarti: hasil satu nomor order yang **seluruhnya dirilis** diterbitkan sebagai
**PDF hasil final** (bernomor, berversi, ber-QR), lalu petugas mengirim berkas itu ke WhatsApp pasien dan mencatat
*Terkirim* atau *Gagal*. Contoh: Gula Darah Puasa dan Kolesterol pada `LAB-RSMMC-000040` dirilis dr. Aditya; Gilang
mengunduh PDF versi 1, mengirimnya dari WhatsApp resmi rumah sakit ke `0812…`, lalu memilih *Terkirim*.

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `4d2c0162..cce1dbf5` | 5 berkas `LaboratoryManagement` berubah (+137) — seluruhnya `BE-LAB-101` (sudah di-commit). Working tree Lab = `BE-LAB-102`/`103` dan susulan `VAL-160`. **Permukaan putaran 34 dibaca pada `HEAD`**, termasuk yang tidak berubah: rilis/validasi, penyelesaian order, `DeliveryBlockedReason`, sumber rekam medis Lab | `git diff --stat`, baca kode |
| Modul tetangga (titik sentuh) | Pembangkit PDF dan pola dokumen: Keuangan, Aset, Payroll (`PayrollPayslipDistributionService`); penerbitan dokumen ber-QR dan verifikasi publik: SDM (`EmployeeDocumentIssuanceService`, `HrPublicDocumentVerificationController`); penyimpanan privat: Pasien, Radiologi; nomor WhatsApp: Manajemen Pasien, Registrasi (Reservasi Prioritas) | Baca kode titik sentuh; aturan internal modul itu tidak dinilai |
| FE `004524f4c..11b3aaece` | Hasil dan Riwayat (kolom, aksi), bilah aksi halaman hasil, pola unduh *blob*, utilitas `wa.me`, rute `app/api/email/send-pdf` | Baca kode; **nol layar dijalankan** |
| FE v1 | Sudah dibaca putaran 34 (F34-6) | — |
| Basis data | `QuilvianNewDevYoga`, transaksi `READ ONLY`; **4 kueri `SELECT`** (nomor WA/tanggal lahir pasien, awalan nomor, order selesai/dirilis per disiplin, jabatan/akun *Prof*), **nol penulisan**; connection string tidak dicetak | `pg` |

**Masukan.** `00-interview-decisions.md` revision 144 (sha256 `tr -d '\r'` = `2f1786e9…7bc3e2f2`; berkas mentah CRLF =
`2ee85c5d…5c3ee9da`). Kontrak tidak dibaca ulang kecuali `deliveryBlockedReason` (`LAB-API-v1`) dan rancangan
`LabResultDelivery` (`02-backend-architecture.md` bagian 13).

**Tidak diaudit:** perilaku berjalan endpoint (backend tidak dinyalakan untuk scan ini); kelayakan lisensi QuestPDF
(urusan platform/hukum); isi bukti cetak `LAB-EVD-005` (sudah menjadi `LAB-DEC-114`..`121`).

> ### Kesimpulan pendek
>
> **Hampir seluruh bahan putaran 34 sudah ada sebagai pola di modul lain; yang benar-benar belum ada hanya milik
> Laboratorium sendiri — dokumen final berversi, templat lembar hasil, log pengiriman, dan persetujuan Profesor.**
>
> 1. **PDF siap dipakai.** `QuestPDF` berlisensi global di `Program.cs:140` (Community) dan dipakai 16 layanan. Payroll
>    bahkan sudah **mengunci PDF** (AES-256, tidak dapat diedit/disalin) dengan sandi pembuka **tanggal lahir** — bahan
>    langsung untuk syarat *tidak dapat diedit pasien* (`LAB-DEC-067`).
> 2. **Dokumen ber-QR dan verifikasi publik sudah berdiri di SDM** — nomor resmi, versi, hash verifikasi, pencabutan,
>    pembatas laju, endpoint tanpa login. Polanya **tidak dapat disalin apa adanya**: hashnya diturunkan dari nomor dan
>    salt tetap (bukan token acak `LAB-DEC-140`) dan halamannya menampilkan nama tersamar (dilarang `LAB-DEC-140`).
> 3. **`LAB-DEC-285` belum punya pemicu.** Hasil PK/Mikrobiologi yang dirilis **dikunci** (`VAL-143`); koreksi sesudah
>    rilis (`S6`) tidak ada dan diserahkan ke `clinical-management` (`LAB-COORD-018`). Hari ini dokumen hanya mungkin
>    versi 1.
> 4. **Nomor WhatsApp pasien bercampur format** (`+62…` dan `08…`) dan backend hanya memangkas spasi; normalisasi
>    `628…` sudah ada di **frontend** Registrasi.
> 5. **Gerbang sebagian sudah ada:** order *Selesai* = seluruh pemeriksaan dirilis; `deliveryBlockedReason` per
>    pemeriksaan sudah dikirim API tetapi **nol konsumen** frontend dan belum memuat syarat Profesor.

### A. Kemampuan yang disentuh putaran 34

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P34-01` | Pembangkit PDF (`LAB-DEC-284`) | Platform | `NewQuilvianSystemBackend/QuilvianSystemBackend.csproj` `QuestPDF 2026.7.1`; `Program.cs:137-140` `Settings.License = Community` (global); 16 pemakai, mis. `Areas/Corporate/FinanceManagement/Collection/Services/FinanceReceiptService.cs`, `Areas/Corporate/PayrollManagement/Services/PayrollPayslipDocuments.cs` `GeneratePdf()`@cce1dbf5 | `Ready to reuse` | Nol konfigurasi baru | Kelayakan lisensi Community (`UNK-P34-01`) |
| `CAP-P34-02` | PDF tidak dapat diedit pasien (`LAB-DEC-067`) | Payroll (pola) | `Areas/Corporate/PayrollManagement/Services/PayrollPayslipDistributionService.cs#EncryptPdf:568-597` — `DocumentOperation.Encrypt(Encryption256Bit)`, sandi pemilik acak, `AllowContentExtraction/Annotation/Assembly = false`; sandi pembuka `BirthDate.ToString("ddMMyyyy")`, fail-closed bila kosong (`:425-437`)@cce1dbf5 | `Reuse with adapter` | Metode `private static` — disalin/diangkat ke pembantu Lab; pakai sandi pembuka atau tidak = keputusan (`Q-P34-02`) | Berkas temporer di `Path.GetTempPath()` dihapus `finally` — pertahankan |
| `CAP-P34-03` | Isi dokumen: hasil PK/Mikrobiologi yang dirilis | Laboratorium | `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs:1150-1185` (respons formulir: nilai, flag rujukan, pemvalidasi, perilis, snapshot jabatan, penanda pengecualian); `Services/LabMedicalRecordDocumentSource.cs` (pembaca hasil **dirilis** PK/Mikro untuk berkas RM, PA dikecualikan)@cce1dbf5 | `Reuse with adapter` | Dirakit per nomor order; kueri yang ada per pemeriksaan/halaman | N+1 bila dirakit per baris |
| `CAP-P34-04` | Templat lembar hasil untuk pasien (`LAB-DEC-114`..`121`, `LAB-EVD-005`) | Laboratorium | Bukti: `evidence/2026-09-21-cetakan-tiga-disiplin.md`; FE `lab-result-v1-layout.jsx#LabResultV1ActionBar` — *Preview Hasil*/*Print Hasil* nonaktif; nol templat cetak hasil di BE maupun FE@11b3aaece | `Missing` | Dibangun dari nol (QuestPDF) | Terbesar dari sisi kerja |
| `CAP-P34-05` | Gerbang: order *Selesai* = seluruh pemeriksaan dirilis (`LAB-DEC-139`) | Laboratorium | `Services/LabOrderService.cs#CompleteAsync:1707` + `#ReadCompletionBlockersAsync` — penahan = pemeriksaan terhitung dengan `ReleasedAt == null`@cce1dbf5 | `Ready to reuse` | — | — |
| `CAP-P34-06` | Alasan gerbang di respons (`LAB-DEC-139`, `287`) | Laboratorium (BE), Lab (FE) | `DTOs/LabExaminationResultDtos.cs:205, 395` `DeliveryBlockedReason`; `LabExaminationService.cs:1981` *"Hasil ini belum dirilis, sehingga belum boleh dikirim kepada pasien."*; `rg deliveryBlockedReason` FE = **0**@cce1dbf5/11b3aaece | `Extend` | Per pemeriksaan, bukan per order; tanpa syarat Profesor, nomor WA, disiplin PA | Dua rumus gerbang bila dihitung ulang di layar |
| `CAP-P34-07` | Persetujuan Profesor (`LAB-DEC-280`, `LAB-OPEN-029`) | Klinis (dr. Bima) | Kueri devYoga: jabatan berawalan *Prof* = 0, akun = 0; nol aksi/izin/kolom persetujuan di source | `Missing` | Menunggu `LAB-OPEN-057` | Gerbang tertutup sampai dijawab — fitur terbangun tetapi tak terpakai |
| `CAP-P34-08` | Dokumen final berversi: nomor, versi, status *digantikan*, token QR, arsip (`LAB-DEC-183`, `140`, `284`) | Laboratorium | Nol entity dokumen Lab; `02-backend-architecture.md` bagian 13 hanya merancang `LabResultDelivery`. Pola: SDM `TrxEmployeeDocumentIssuance` (`OfficialDocumentNumber`, `VersionNumber`, `VerificationHash`, `IsRevoked`) — `Areas/Corporate/HumanResource/HrServiceManagement/Services/EmployeeDocumentIssuanceService.cs:182-412`@cce1dbf5 | `Missing` | Entity + migration baru milik Lab | Rancangan belum ada sama sekali |
| `CAP-P34-09` | Penomoran dokumen | SDM (pola), Lab | SDM `_numberingService.GenerateOfficialDocumentNumberAsync` (gapless, `EmployeeDocumentIssuanceService.cs:340`); Lab: nomor order `LAB-DEC-072`@cce1dbf5 | `Reuse with adapter` | Pola penomoran per QBE kode bisnis; bisa juga turunan nomor order + versi | Bentuk nomor = desain |
| `CAP-P34-10` | QR dan verifikasi publik (`LAB-DEC-140`) | SDM (pola), keamanan (`LAB-COORD-015`) | `QRCoder` (5 pemakai, mis. `AssetLabelDocumentService.cs`); `HrPublicDocumentVerificationController.cs` `[AllowAnonymous] GET verify/document/{hash}` + `IPinRateLimiterService`; hash = SHA-256 dari nomor + id + ticks + **salt tetap** (`:342-345`); respons memuat **nama tersamar** (`:500-515`)@cce1dbf5 | `Reuse with adapter` | Token **acak** (`RandomNumberGenerator`), respons tanpa identitas pasien | Preseden endpoint anonim ada, persetujuan keamanan untuk Lab belum (`Q-P34-03`) |
| `CAP-P34-11` | Arsip PDF privat per versi (`LAB-DEC-284`) | Pola Radiologi/Pasien | `Areas/HealthServices/RadiologyManagement/Services/RadOrderImageService.cs#TryResolvePrivateRoot:333-357` (menolak folder privat di dalam folder publik), `StoragePath` relatif; `PatientIdentityDocumentFileService.cs:321`; konfigurasi `appsettings.json:89` `Storage/private`@cce1dbf5 | `Reuse with adapter` | Tidak ada layanan bersama — tiga salinan pola; tambah sidik SHA-256 berkas | Kapasitas/masa simpan (`LAB-OPEN-058`) |
| `CAP-P34-12` | Nomor tujuan dari data induk + normalisasi (`LAB-DEC-282`) | Manajemen Pasien (data), Registrasi (pola FE) | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatient.cs:61` `WhatsAppNumber`, `:41` `BirthDate`; `PatientController.cs:596, 1026` hanya `NormalizeNullableString`; FE `src/utils/health-services/registration-management/priority-reservation/priority-reservation.utils.js#normalizeWhatsAppPhone` (`08`/`8`/`+62` → `628…`, panjang 10–15, selain `628` → kosong). devYoga: 17 dari 18 pasien bernomor WA — 15 `+62`, 2 `08`; 18/18 bertanggal lahir@cce1dbf5/11b3aaece | `Reuse with adapter` | Normalisasi disalin ke backend (snapshot berformat sama) | Nomor tidak lolos normalisasi (`Q-P34-04`) |
| `CAP-P34-13` | Membuka WhatsApp ke nomor pasien (`LAB-DEC-279`) | Registrasi (pola FE) | `priority-reservation.utils.js#buildWhatsAppUrl` → `https://wa.me/{628…}?text=…`; dipakai `priority-reservation-issued-panel.jsx` (`RJ-PRI-DEC-011`)@11b3aaece | `Reuse with adapter` | `wa.me` **hanya membawa teks** — PDF wajib diunduh lalu dilampirkan petugas | Petugas lupa melampirkan → tetap tercatat *Terkirim* (risiko yang diterima `LAB-DEC-279`) |
| `CAP-P34-14` | Log pengiriman + angka *Terkirim ke Pasien* (`LAB-DEC-283`) | Laboratorium | Rancangan `02-backend-architecture.md` 13.2: `LabResultDelivery` (`LabOrderId`, `Channel`, `DestinationSnapshot`, `Status` Sent/Failed, `AttemptedAt`, `FailureReason`, `RequestedByUserId`); nol source | `Missing` | Rancangan perlu: rujukan versi dokumen, saluran *WhatsApp manual*, alasan pilihan petugas (`B`) | Peringatan FK `RequestedByUserId` (`BE-EXT-05`) tetap |
| `CAP-P34-15` | Izin aksi kirim tersendiri (`LAB-DEC-286`) | Administrator (registri), Lab (atribut) | Pola `[AccessAction]` + `[AccessPermission]` + seeder salin-izin — `CAP-P32-03`; preseden `BE-LAB-102` (`LabOrderReschedulePermissionSeeder`) | `Ready to reuse` | Pemberian ke Analis: seeder atau langkah rilis | — |
| `CAP-P34-16` | Kolom *Terkirim ke Pasien* dan aksi *Kirim Hasil ke Pasien* (`LAB-DEC-283`, `285`) | Laboratorium (FE) | `lab-monitoring-table-columns.jsx#buildLabResultHistoryColumns` — kolom statis *Belum Terkirim* (`:845-855`), aksi `disabled` *"Belum tersedia: V2 belum memiliki layanan pengiriman WhatsApp."* (`:906-915`)@11b3aaece | `Extend` | Isi dari angka log; aksi bergerbang; penanda *Perlu kirim ulang* | — |
| `CAP-P34-17` | *Preview Hasil*/*Print Hasil* dan unduh (`LAB-DEC-287`) | Laboratorium (FE) | `lab-result-v1-layout.jsx#LabResultV1ActionBar` (nonaktif beralasan); pola unduh *blob*: `src/lib/hooks/finance/receivable/use-ar-payment-report.jsx` dkk.@11b3aaece | `Extend` | Tombol diaktifkan dengan gerbang; tanda air *BELUM FINAL* dibuat server | — |
| `CAP-P34-18` | Versi baru saat hasil dikoreksi sesudah terkirim (`LAB-DEC-285`) | `clinical-management` (`LAB-COORD-018`) | `LabExaminationService.cs:279-287` `VAL-143` — hasil dirilis tidak dapat dibatalkan, *"hanya dapat diperbaiki lewat koreksi"*; koreksi sesudah rilis (`S6`, `DEC-LAB-014`/`019`) tidak ada; master `LabResultCorrectionReason` hanya data induk@cce1dbf5 | `Conflict` | Pemicu versi 2 belum ada — `Q-P34-01` | Penanda *Perlu kirim ulang* tidak pernah muncul |

**Fakta tambahan (bukan kemampuan yang dibutuhkan putaran 34).** Platform punya **dua jalur email**: backend
`Services/Notification/SmtpEmailSender.cs` (teks polos, tanpa lampiran, dipakai pendaftaran online) dan frontend
`src/app/api/email/send-pdf/route.js` (PDF lewat layanan email eksternal `EMAIL_API_BASE_URL`, nol pemakai selain
`emailSlice`). Keduanya tidak dipakai karena `LAB-DEC-279` memilih WhatsApp.

### B. Ketidakcocokan dengan decision log dan rancangan

| Butir | Yang tertulis | Yang ada di source/data | Akibat |
|---|---|---|---|
| `LAB-DEC-285`, `AC-363` | Koreksi sesudah terkirim → versi baru + *Perlu kirim ulang* | Hasil dirilis dikunci (`VAL-143`); koreksi sesudah rilis belum ada, milik `LAB-COORD-018` | Tak teruji hari ini — `Q-P34-01` |
| `02-backend-architecture.md` 13.2 `LabResultDelivery` | `Channel = WhatsApp`, `FailureReason` = alasan dari gerbang, tanpa versi dokumen | `LAB-DEC-279` saluran manual sementara; `LAB-DEC-283` alasan pilihan petugas + keterangan; `LAB-DEC-284` log menunjuk versi | Rancangan wajib diamandemen pada `/design-business-module` |
| `LAB-DEC-183`, `LAB-DEC-284` | PDF bernomor, berversi, ber-QR | Nol entity dokumen dan nol rancangan entity-nya | Desain baru (`CAP-P34-08`) |
| `LAB-DEC-140` | Token QR acak, halaman publik tanpa identitas pasien | Pola SDM: hash turunan + salt tetap, nama tersamar | Adapter wajib — jangan salin pola SDM apa adanya |
| `LAB-DEC-282`, `AC-359` | Nomor dari data induk | Format campuran `+62`/`08`; backend tanpa normalisasi | Snapshot perlu normalisasi seragam — `Q-P34-04` |
| `LAB-API-v1` `deliveryBlockedReason` | Kosong bila dirilis | Tidak menimbang syarat Profesor/nomor/PA; nol konsumen FE | Perluasan kontrak di desain (`CAP-P34-06`) |

### C. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| `Q-P34-01` | `LAB-DEC-285` tanpa koreksi sesudah rilis: (1) model versi dan penanda *Perlu kirim ulang* tetap dirancang, tetapi hari ini hanya versi 1 yang dapat terbit — penanda aktif ketika `S6` berdiri; (2) tunda `LAB-DEC-285` seluruhnya ke `S6`; (3) lainnya | Pemicu milik `clinical-management`; urutan pembangunan milik pemilik modul | **`DESIGN`** (bentuk entity versi) |
| `Q-P34-02` | PDF yang dikirim lewat WhatsApp dikunci **sandi pembuka** (pola slip gaji: tanggal lahir pasien `DDMMYYYY`), atau hanya dikunci dari pengeditan tanpa sandi? | Keputusan privasi; source menyediakan kedua jalan | **`DESIGN`** |
| `Q-P34-03` | Halaman verifikasi QR publik: dibangun dengan pola SDM (endpoint tanpa login + pembatas laju) bertoken acak sekarang, atau QR dicetak tetapi halamannya menunggu `LAB-COORD-015`? Siapa yang menyetujui — pemilik modul atau pemilik keamanan? | Persetujuan keamanan, bukan fakta source | `IMPLEMENTATION` (halaman verifikasi saja) |
| `Q-P34-04` | Nomor WA yang ada tetapi tidak lolos normalisasi (bukan `628…`, terlalu pendek/panjang): diperlakukan sama dengan kosong (aksi nonaktif beralasan, perbaiki di data pasien)? | Aturan bisnis; `LAB-DEC-282` hanya menyebut kosong | `DESIGN` |

### D. Unknown

| ID | Hal | Pemilik | Memblokir |
|---|---|---|---|
| `UNK-P34-01` | Kelayakan **lisensi QuestPDF Community** bagi rumah sakit (syarat di `Program.cs:137-139`: pendapatan kotor < USD 1 juta, bukan sektor publik). Sudah dipakai 16 layanan modul lain — keputusan platform, bukan Laboratorium | Pemilik platform | Tidak bagi desain; risiko produksi bersama |

**Pemicu impact scan berikutnya:** perubahan `LabExaminationService` (rilis, `VAL-143`, respons hasil),
`LabOrderService.CompleteAsync`, `LabMedicalRecordDocumentSource`, `DeliveryBlockedReason`; pembangunan `S6` koreksi
sesudah rilis (`LAB-COORD-018`); perubahan `MstPatient.WhatsAppNumber`/normalisasinya; penggantian lisensi atau versi
QuestPDF; perubahan pola verifikasi publik SDM; layanan bersama penyimpanan privat; gerbang WhatsApp platform; kolom dan
aksi Hasil dan Riwayat di frontend.

---

## Impact Scan Revision 10 — 2026-11-25

**Pemicu.** Amendment pass putaran 32 (`00-interview-decisions.md` revision 135, `LAB-DEC-251`..`LAB-DEC-269`, BR-157)
menetapkan **penjadwalan ulang (reschedule) pemeriksaan Laboratorium** di atas peta revision 9 yang **basi**:
BE `4d3e4f98` → `HEAD` `4d2c0162` (490 commit), FE `7fb1e1d3e` → `HEAD` `004524f4c` (377 commit). Pemilik modul memilih
impact scan sebelum desain (langkah berikutnya putaran 32).

*Reschedule* di sini berarti memindahkan **tanggal rencana pemeriksaan** sebuah pesanan Lab ke hari lain tanpa
membatalkannya, misalnya Gula Darah Puasa dari Senin ke Selasa karena pasien belum puasa.

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `4d3e4f98..4d2c0162` | 24 berkas `LaboratoryManagement` berubah (+2.668/−58) — dibaca diff `LabOrder.cs`, `LaboratoryEnums.cs`, `LabOrderDtos.cs`, konfigurasi riwayat. Sisanya laporan `S16b` dan integrasi MCU; **hanya** permukaan BR-157 yang dibaca pada `HEAD`: pembuatan pesanan, Tahan/Batal, transisi status pesanan, riwayat transisi, urgensi, daftar pantau, kiosk, izin | `git diff --stat`, `rg`, baca implementasi |
| BE working tree | `LaboratoryManagement` bersih; perubahan belum di-commit hanya di SDM (`AttendanceManagement`, `SchedulingManagement`) dan `Program.cs` — milik pekerjaan lain, tidak dibaca | `git status` |
| FE `7fb1e1d3e..004524f4c` | Hanya titik sentuh BR-157: daftar pantau Lab, aturan pembatalan, kiosk pasien lama, layar pemesan Lab di antrean dokter/IGD/Rawat Inap. Working tree berubah hanya di SDM | Baca kode; **nol layar dijalankan**, **nol uji dijalankan** |
| Modul tetangga | MCU (`McuExaminationService` jadwal ulang komponen dan pemesanan Lab), Registrasi (`EncounterStatus`), Administrator (registri izin dan seeder izin) | Baca kode titik sentuh; aturan internal tidak dinilai |
| Basis data | `QuilvianNewDevYoga`, konsol Npgsql `default_transaction_read_only=on` (diperiksa: `on`); **1 kueri `SELECT`** (pemegang aksi `LabOrder`/`LabMonitoring` per jabatan), **nol penulisan**; connection string tidak dicetak | Npgsql |

**Masukan.** `00-interview-decisions.md` revision 135 (sha256 `tr -d '\r'` = `23f19e9c…3c5d66f`; berkas mentah CRLF =
`638d868e…40bbcc`). Kontrak tidak dibaca ulang; amandemennya urusan `/design-business-module`.

**Tidak diaudit:** perilaku berjalan endpoint (backend tidak dinyalakan); FE v1 (sudah dibaca putaran 32, F32-5); diff
berkas di luar titik sentuh di atas.

> ### Kesimpulan pendek
>
> **Seluruh bahan BR-157 dapat dibangun di atas pola yang sudah ada, kecuali tiga keputusan yang ternyata
> bertentangan dengan source dan wajib diputuskan ulang pada closure.**
>
> 1. **Jendela status `LAB-DEC-255` salah sasaran.** `Accepted` baru tercapai **sesudah** sampel pertama dinyatakan
>    layak, jadi sampelnya pasti sudah diambil. Sebaliknya `Confirmed` (dikonfirmasi analis, **sebelum** sampel)
>    justru tertolak. Daftar status pada pertanyaan Q4 putaran 32 keliru (`CAP-P32-04`).
> 2. **CITO pada permintaan tidak bisa dicabut.** Sebelum wadah direncanakan, CITO hanya ada pada permintaan
>    (`LabOrderedProcedure.Urgency`), dan tidak ada endpoint untuk mengubahnya. Dengan `LAB-DEC-262`, pesanan CITO
>    tanpa wadah **tidak akan pernah** bisa dijadwalkan ulang (`CAP-P32-08`).
> 3. **Penanda MCU `LAB-DEC-265` tidak menangkap semua pesanan MCU.** `CoveringMcuOrderId` hanya terisi pada
>    komponen yang ditanggung paket. Komponen MCU di luar paket memesan Lab tanpa penanda itu (`CAP-P32-09`).
>
> **Bahan trace putaran 32 terjawab:**
> (a) pengerjaan pesanan yang sudah ada **tidak terhalang** kunjungan selesai — tidak ada penjaga status kunjungan
> selain `VAL-67` saat memesan;
> (b) jadwal ulang komponen MCU **tidak menyentuh** pesanan Lab — MCU menolak menjadwal ulang komponen yang sudah
> dipesan ke Lab;
> (c) `LabOrder.Version` adalah token konkurensi yang berjalan;
> (d) izin baru terdaftar otomatis lewat atribut, dan pemberian bawaan punya preseden seeder salin-izin.
>
> **Lab tidak memakai `AvailableActions`.** Layar memutuskan tombol dari aturan status di frontend ditambah
> `usePermission`, padahal tiga keputusan putaran 32 menulis *aksi tidak tampil di `AvailableActions`* (`CAP-P32-11`).

### A. Kemampuan yang disentuh BR-157

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P32-01` | Tanggal rencana pemeriksaan pada pesanan (`LAB-DEC-252`, `253`, `263`) | Laboratorium (BE) | `NewQuilvianSystemBackend/Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs@4d2c0162` — kolom waktu hanya `RequestedAt`, `CompletedAt`, `ConfirmedAt`, `InstructionVerifiedAt`; pola tanggal murni: `MedicalCheckupManagement/Models/McuOrderComponent.cs:65` `DateOnly ScheduledDate`, `McuDailySchedule.cs:21`; hari operasional: `McuExaminationService.cs:1574` `DateOnly.FromDateTime(AppDateTimeHelper.OperationalDate())` | `Missing` | Kolom baru + migration + isi awal pesanan lama dari `RequestedAt` WIB. Pola `DateOnly` + `AppDateTimeHelper` siap dipakai ulang | Sedang — isi awal salah zona menggeser tanggal satu hari (jebakan 17 jam) |
| `CAP-P32-02` | Riwayat jadwal ulang: tanggal lama, tanggal baru, alasan, pelaku, waktu (`LAB-DEC-252`, `268`) | Laboratorium (BE) | `Models/LabTransitionHistory.cs@4d2c0162` — `Action`, `FromStatus`, `ToStatus` (**wajib**), `ReasonCode`, `ReasonNote`, `ActorUserId`, `OccurredAt`, `CorrelationId`; pembantu `LabSpecimenService.AppendHistory`, `LabExaminationService.cs:637` | `Extend` | Tidak ada ruas tanggal lama/baru. Jadwal ulang tidak mengubah status, sehingga `FromStatus` = `ToStatus`. Pilihan desain: ruas tambahan pada riwayat atau tabel riwayat tersendiri | Rendah |
| `CAP-P32-03` | Aksi izin `LabOrder : Reschedule` beserta pemberian bawaan (`LAB-DEC-254`) | Administrator (registri), Laboratorium (atribut) | Pola atribut: `Controllers/LabOrderController.cs:546-547` (`[AccessAction("Hold", …, AccessType = AccessTypes.Update)]` + `[AccessPermission("LabOrder", "Hold")]`); registri diambil dari atribut dan diperiksa saat startup (`Services/Security/PermissionRegistryValidator.cs`); preseden pemberian bawaan sekali jalan: `OperatingRoomManagement/Seeders/OperatingRoomHandoverPermissionSeeder.cs` (menyalin pemberian aksi lama ke aksi baru pada departemen-posisi yang sama). **Data:** `LabOrder : Hold` hanya dipegang *Analis Laboratorium*; *Kepala Instalasi Laboratorium* dan *Dokter Penanggung Jawab Laboratorium* hanya `Read`; *Dokter Umum* `Create`/`Read`/`Update` | `Reuse with adapter` | Menyalin dari `Hold` hanya menjangkau Analis. Kepala Instalasi butuh pemberian tersendiri — Q-P32-05 | Rendah |
| `CAP-P32-04` | Jendela status: hanya sebelum sampel diambil (`LAB-DEC-255`) | Laboratorium (BE) | `Enums/LaboratoryEnums.cs:61-76@4d2c0162` — `Confirmed` berdiri **antara** `Requested` dan `Accepted`; `Services/LabSpecimenService.cs:752-772` — pesanan menjadi `Accepted` **saat sampel pertama dinyatakan layak** (`Specimen.Accept`), dari `Draft`/`Requested`/`Confirmed`; `LabOrderService.cs#HoldAsync:1786-1807` — Tahan sah dari status apa pun kecuali `OnHold`/`Cancelled`/`Completed` dan menyimpan `StatusBeforeHold` | `Conflict` | `Accepted` + wadah `Planned` praktis mustahil. Status pra-sampel yang sebenarnya `Requested` dan `Confirmed`. `OnHold` bisa berasal dari `InProcess`, sehingga penjaganya wajib membaca `StatusBeforeHold` — Q-P32-01 | **Tinggi** — tanpa koreksi, pesanan `Confirmed` (yang paling sering menunggu pasien) tidak bisa dijadwalkan ulang |
| `CAP-P32-05` | Alasan wajib teks bebas (`LAB-DEC-256`) | Laboratorium (BE) | `LabOrderService.cs#CancelAsync:1915-1920` — `"Alasan pembatalan wajib diisi."` sebagai `LabOrderValidationException` → `422` (`LabOrderController.cs:620-624`); `DTOs/LabOrderDtos.cs:226-238` `CancelLabOrderRequest` `[MaxLength(1000)]` tanpa `[Required]`. Pembanding: Tahan memakai `ArgumentException` (`"Alasan penahanan wajib diisi."`) | `Ready to reuse` | Pola Batal menjadi acuan. Tahan berbeda jalur kesalahan — tidak disentuh | Rendah |
| `CAP-P32-06` | Dua petugas menjadwalkan ulang bersamaan (asumsi BR-157) | Laboratorium (BE) | `Repositories/Configurations/HealthServices/LabOrderConfiguration.cs:83-84` `Version.IsConcurrencyToken()`; `LabOrderService.cs:821-832` `Version++` lalu `DbUpdateConcurrencyException` → *"Pesanan ini baru saja diubah petugas lain. Muat ulang lalu coba lagi."*; `LabConcurrencyException` → `409` | `Ready to reuse` | Permintaan aksi **tidak** membawa `Version` dari layar, jadi penjaga hanya menangkap balapan di server, bukan layar yang basi | Rendah |
| `CAP-P32-07` | Tolak bila kunjungan asal selesai (`LAB-DEC-261`) dan bahan trace (a) | Registrasi (status), Laboratorium (penjaga) | `LabOrderService.cs#CreateByExaminationsCoreAsync:1233-1240` (`VAL-67`: `Completed`/`Cancelled`/`NoShow`); `LabOrderService.cs#CreateAsync:913-933` hanya memeriksa kunjungan ada; `rg EncounterStatus` atas layanan Lab: **nol** penjaga lain | `Reuse with adapter` | Penjaga `VAL-67` dipakai ulang untuk jadwal ulang. **Jawaban (a):** pengerjaan pesanan yang sudah ada **tidak** terhalang kunjungan selesai. **Temuan di luar scope:** `POST /lab-orders` (dipakai IGD dan Rawat Inap) tidak menjalankan `VAL-67` | Sedang — celah `VAL-67` pada `CreateAsync` sudah ada sebelum putaran ini |
| `CAP-P32-08` | Tolak selama ada CITO; dokter mencabut CITO lebih dulu (`LAB-DEC-262`) | Laboratorium (BE) | Permintaan: `Models/LabOrderedProcedure.cs:71` `Urgency` — **nol** penulisan sesudah pesanan lahir (`rg "\.Urgency\s*="` hanya `LabExaminationService.cs:483`); pemeriksaan: `Controllers/LabExaminationController.cs:125-137` `PUT /lab-examinations/{id}/urgency` (`LabExamination : Update`, hanya dokter pemesan `VAL-03`); daftar pantau `LabMonitoringService.cs:122-124` `HasCito` hanya dari pemeriksaan | `Conflict` | Pesanan CITO yang belum berwadah tidak punya jalan mencabut CITO, jadi `LAB-DEC-262` + `LAB-DEC-255` membuatnya **tak pernah** bisa dijadwalkan ulang — Q-P32-02. `HasCito` juga buta terhadap CITO permintaan | **Tinggi** — keputusan keselamatan klinis |
| `CAP-P32-09` | Pesanan berpaket MCU tidak dijadwalkan ulang dari Lab (`LAB-DEC-265`) dan bahan trace (b) | MCU (jadwal), Laboratorium (penjaga) | `MedicalCheckupManagement/Services/McuExaminationService.cs#PlaceOrdersAsync:1505-1536` — komponen Lab berpaket → `CreateForMcuAsync` (mengisi `CoveringMcuOrderId`); di luar paket → `CreateByExaminationsAsync` (**tanpa** penanda); keduanya menautkan `McuOrderComponent.LabOrderId`. Jadwal ulang komponen (`:500-545`) **menolak** komponen `Ordered` (*"Komponen sudah dipesan ke modul pelaksana dan tidak dapat dijadwal ulang"*) dan hanya pada order `CheckedIn`/`InExamination` | `Conflict` | **Jawaban (b):** jadwal ulang MCU tidak pernah menyentuh pesanan Lab yang sudah ada, sehingga `LAB-COORD-022` menyempit. Penjaga yang menunjuk `CoveringMcuOrderId` saja meloloskan pesanan Lab dari komponen MCU di luar paket — Q-P32-03 | Sedang |
| `CAP-P32-10` | Kolom dan periode *Tanggal Rencana* sebagai bawaan Daftar Pasien Lab (`LAB-DEC-258`) | Laboratorium (BE+FE) | BE `Enums/LabDateCategory.cs` (`OrderDate`, `SamplingDate`, `ExaminationDate`); `DTOs/LabMonitoringDtos.cs:44-58` (kosong = `OrderDate`); `Services/LabMonitoringService.cs:321-378`. FE `src/lib/constants/health-services/laboratory-management/lab-monitoring-constants.jsx:56@004524f4c` `dateCategory: "OrderDate"` — konstanta **bersama** dipakai `LabMonitoringView` mode `worklist` **dan** `results` (`lab-monitoring-view.jsx:50-56`; halaman `lab-result-history/*` memanggil `mode="results"`); `lab-monitoring-rules.js:77-80` | `Extend` | Nilai `LabDateCategory` baru + kolom. Bawaan layar dapat dibedakan per `mode`, jadi Hasil dan Riwayat tetap `OrderDate` — **mendukung tafsir `LAB-DEC-258`** | Rendah |
| `CAP-P32-11` | Penanda *Terlewat* dan ketersediaan aksi jadwal ulang per baris (`LAB-DEC-260`, `254`, `265`, `267`) | Laboratorium (BE+FE) | Baris `DTOs/LabMonitoringDtos.cs:103-279` memuat `OrderStatus`, `SpecimenCount`, `HasCito`, `OrderedProcedures` (`Urgency`, `IsCoveredByMcuPackage`) — **tanpa** status per wadah, status kunjungan, dan tanggal rencana. `rg AvailableActions` atas DTO/layanan/FE Lab: **nol**. Pola tombol: FE `src/lib/hooks/health-services/laboratory-management/lab-cancellation-rules.js:17-31` (`STATUS_DAPAT_DIBATALKAN`, `canCancelOrder`) + `usePermission` (`lab-monitoring-table-columns.jsx:286-291`) | `Missing` | Frontend tidak bisa menghitung kelayakan jadwal ulang dari baris yang ada (wadah, kunjungan, CITO permintaan, MCU). Perlu penanda dari backend per baris, atau aturan frontend di atas ruas baru — Q-P32-04. Penulisan *`AvailableActions`* pada `LAB-DEC-254`/`265`/`267` tidak cocok dengan pola Lab | Sedang |
| `CAP-P32-12` | Aksi di detail pesanan (`LAB-DEC-267`) | Laboratorium (FE) | Rute `src/app/health-services/laboratory-management/lab-orders/[slug]/page.jsx@004524f4c`; dialog Batal beralasan `lab-monitoring-slice.jsx:169-171` (`submitLabOrderCancellation`) | `Reuse with adapter` | Halaman dan pola dialog ada; aksi dan tabel riwayat baru | Rendah |
| `CAP-P32-13` | Kiosk menampilkan tanggal rencana, tetap menerima (`LAB-DEC-266`) | Laboratorium (BE), Kiosk (FE) | BE `LabOrderController.cs:286-300` `GET kiosk/pending-by-patient/{patientId}` (`KioskReadPolicy`); `LabOrderService.cs:278-292` status aktif `Requested`, `Confirmed`, `Accepted`, `InProcess`, `OnHold`; `DTOs/LabOrderDtos.cs:595-622` grup (`RequestedAt`, klinik, dokter) dan butir (`OrderNumber`, `DisciplineLabel`, `ProcedureName`, `OrderStatus`) — **tanpa** tanggal rencana. FE `src/lib/services/kiosk/registration/kiosk-old-patient-registration.service.js:42`, `src/lib/hooks/kiosk/registration/use-kiosk-old-patient-registration.jsx:520-555` | `Reuse with adapter` | Ruas tanggal rencana + penanda pada butir; nol tulis tetap | Rendah |
| `CAP-P32-14` | Pilihan tanggal pada layar pemesan dokter (`LAB-DEC-269`, `LAB-COORD-023`) | Registrasi/antrean dokter, IGD, Rawat Inap (FE); Laboratorium (kontrak) | Poli: `src/lib/hooks/health-services/registration-management/doctor-queue/use-doctor-supporting-orders.js:154`, `use-doctor-supporting-service.js:364` → `POST lab-orders/by-examinations`. IGD: `emergency-physician/use-emergency-physician-supporting-service.jsx:319`, `emergency-assessment-lab-panel.jsx:202` → `POST lab-orders`. Rawat Inap: `inpatient-management/use-inpatient-supporting-service.jsx` → `POST lab-orders`. Pemanggil internal: `McuExaminationService.cs:1522-1523` | `Reuse with adapter` | Ruas opsional pada `CreateLabOrderRequest` dan `CreateLabOrderByExaminationsRequest`. Pemanggil yang tidak mengirimnya memperoleh hari ini, jadi rilis pertama tidak memecah layar mana pun | Rendah |
| `CAP-P32-15` | Jadwal ulang bukan pembatalan (`LAB-DEC-268`) | Laboratorium (BE) | `Services/LabCancellationReportService.cs:26-27, 71-72, 115` — laporan hanya membaca `Action` `Order.Cancel` dan `Examination.Cancel`; index `LabTransitionHistoryConfiguration.cs` (`Action`, `OccurredAt`) | `Ready to reuse` | Aksi riwayat baru tidak bocor ke Laporan Pembatalan | Rendah |

### B. Ketidakcocokan dengan decision log

| Butir decision log | Yang tertulis | Yang ada di source/data | Akibat |
|---|---|---|---|
| `LAB-DEC-255`, `AC-341`, BR-157 aturan 5 | Boleh pada `Requested`/`Accepted`/`OnHold`; `Confirmed` ditolak | `Accepted` = sampel pertama sudah layak; `Confirmed` = pra-sampel | Jendela salah sasaran — Q-P32-01 |
| `LAB-DEC-262`, `AC-348` | Dokter mencabut CITO lewat mekanisme yang sudah ada | Pencabutan hanya untuk pemeriksaan; CITO permintaan tidak dapat diubah | Pesanan CITO tanpa wadah terkunci selamanya — Q-P32-02 |
| `LAB-DEC-265`, `AC-350` | Penanda MCU = `CoveringMcuOrderId` | Komponen MCU di luar paket tanpa penanda itu; tautan lengkap = `McuOrderComponent.LabOrderId` | Pesanan MCU di luar paket lolos — Q-P32-03 |
| `LAB-DEC-254`, `265`, `267`, `AC-340`, `AC-344`, `AC-350` | Aksi disembunyikan lewat `AvailableActions` | Lab tidak punya `AvailableActions`; tombol dari aturan status FE + `usePermission` | Perlu mekanisme ketersediaan aksi — Q-P32-04 |
| `LAB-DEC-254` | Bawaan: petugas penerimaan/Analis dan Kepala Instalasi | Tidak ada jabatan *petugas penerimaan* terpisah di data; Kepala Instalasi hanya memegang `Read` dan tidak memegang `LabMonitoring : Read` (tidak bisa membuka Daftar Pasien Lab) | Kepala Instalasi hanya dapat memakai aksi dari detail pesanan, kecuali diberi izin daftar — Q-P32-05 |
| F32-9 | Apakah pengerjaan terhalang sesudah kunjungan selesai: belum diperiksa | Tidak terhalang | Tertutup |
| F32-10, `LAB-COORD-022` | Kaitan jadwal ulang MCU dengan pesanan Lab belum diperiksa | MCU menolak menjadwal ulang komponen yang sudah dipesan | `LAB-COORD-022` menyempit menjadi *tidak ada yang perlu diselaraskan selama kedua penjaga berlaku* |
| `LAB-DEC-258` (tafsir) | Bawaan diganti di layar saja | Konstanta bawaan dipakai bersama dua mode layar; backend kosong = `OrderDate` | Tafsir didukung bukti; tetap menunggu konfirmasi |

### C. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| Q-P32-01 | Jendela status jadwal ulang: `Requested` dan `Confirmed` (ditambah `OnHold` yang status sebelum ditahannya salah satu dari keduanya), dengan `Accepted` dikeluarkan? | Maksud *sebelum sampel diambil* jelas, tetapi daftar statusnya milik pemilik modul | **`DESIGN`** `LAB-VAL-v1`/`LAB-STATE-v1` |
| Q-P32-02 | Pesanan CITO yang CITO-nya hanya ada pada permintaan: (1) tetap ditolak, jalan keluarnya batal lalu pesan ulang; (2) buka pencabutan CITO permintaan oleh dokter pemesan; atau (3) lainnya? | Keputusan keselamatan klinis; source tidak menyediakan jalan | **`DESIGN`** |
| Q-P32-03 | Penanda MCU: hanya `CoveringMcuOrderId`, atau setiap pesanan Lab yang ditautkan komponen MCU (`McuOrderComponent.LabOrderId`)? | Pilihan cakupan milik pemilik modul `lab` dan `mcu` | **`DESIGN`** |
| Q-P32-04 | Ketersediaan aksi per baris: backend mengirim penanda boleh-jadwal-ulang beserta alasannya, atau frontend menghitung dari ruas baru? | Pola Lab saat ini aturan FE; kelayakan BR-157 butuh data yang tidak ada di baris | **`DESIGN`** `LAB-API-v1` |
| Q-P32-05 | Pemberian bawaan `LabOrder : Reschedule`: salin dari pemegang `LabOrder : Hold` (Analis) lewat seeder sekali jalan dan beri Kepala Instalasi sebagai langkah rilis, atau seluruhnya langkah rilis lewat Role Access? | Siapa pemegang bawaan sudah diputuskan; caranya pilihan rilis | `IMPLEMENTATION` |
| Q-P32-06 | Konfirmasi dua tafsir penulis putaran 32: wadah `Cancelled` diabaikan dan wadah `OnHold` dinilai dari `StatusBeforeHold` (`LAB-DEC-255`); bawaan *Tanggal Rencana* hanya di layar mode daftar kerja (`LAB-DEC-258`) | Tafsir, bukan keputusan pemilik | `DESIGN` |

**Temuan di luar scope (dilaporkan, tidak dikejar):** `POST /lab-orders` (`CreateAsync`) tidak menjalankan `VAL-67`,
sehingga IGD dan Rawat Inap dapat memesan Lab pada kunjungan yang sudah selesai (`CAP-P32-07`).

**Pemicu impact scan berikutnya:** setiap commit yang menyentuh `LabOrder` (model/konfigurasi), `LabOrderService`
(`CreateAsync`, `CreateByExaminationsCoreAsync`, `HoldAsync`, `CancelAsync`), transisi `Accepted` di `LabSpecimenService`,
`LabTransitionHistory`, `LabOrderedProcedure.Urgency`, `LabExaminationController.SetUrgency`, `LabMonitoringService`/DTO,
endpoint kiosk Lab, `McuExaminationService` (`PlaceOrdersAsync`, jadwal ulang komponen), konstanta daftar pantau FE, dan
ketiga layar pemesan Lab; merge yang membawa migration Lab.

---

## Impact Scan Revision 9 — 2026-10-20

**Pemicu.** Amendment pass putaran 30 (`00-interview-decisions.md` revision 111, `LAB-DEC-230`..`LAB-DEC-245`,
BR-142..BR-152) mendefinisikan dua laporan `S16b` — **Laporan Pembatalan Order & Pemeriksaan** (BR-151) dan **Statistik
Pesanan Laboratorium** (BR-152) — di atas peta revision 8 yang **basi**: BE `f4e79c4e` → `HEAD` `4d3e4f98` (262 commit),
FE `f6f23352e` → `HEAD` `7fb1e1d3e` (228 commit). Pemilik modul memilih impact scan sebelum desain (putaran 30 Q17).

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `f4e79c4e..4d3e4f98` | 27 berkas `LaboratoryManagement` berubah (+1.261/−326) — **hanya** permukaan yang disentuh BR-142..BR-152: pembatalan order/pemeriksaan/wadah, `LabDashboardService`, `LabOperationalReportService`/controller, `LabTransitionHistory`, jalur baca kunjungan | `rg` lalu baca implementasi pada `HEAD`; diff berkas lain **tidak** dibaca ulang |
| BE working tree | Bersih di `LaboratoryManagement`; perubahan belum di-commit hanya di Radiologi | `git status` |
| FE `f6f23352e..7fb1e1d3e` | 16 berkas Lab berubah (+3.302/−1.479) — hanya layar laporan operasional, aturan pembatalan, konstanta wadah, dan pustaka cetak | Baca kode; **nol layar dijalankan**, **nol uji unit dijalankan** pada revision ini |
| Basis data | `QuilvianNewDevYoga`, konsol Npgsql dengan `default_transaction_read_only=on` (diperiksa: `on`); 18 kueri `SELECT`, **nol penulisan**; connection string tidak dicetak | Npgsql |
| Modul tetangga | Hanya titik sentuh sisa katalog `S16b`: Billing (`BilInvoiceItem`), Registrasi (`RegPatientEncounter`, `RegPatientEncounterGuarantor`), Clinical Management (`TrxPatientDiagnosis`), Master Data (`MstProcedure`, `MstDiagnosisGroup`, `MstServiceUnit`) | Baca model; tidak menilai aturan internalnya |

**Tidak diaudit:** perilaku berjalan endpoint (backend tidak dinyalakan); FE v1; isi berkas di luar rentang di atas.

> ### Kesimpulan pendek
>
> **Kedua laporan BR-151/BR-152 dapat dibangun dari data yang sudah ada — dengan satu pertentangan yang wajib
> diputuskan dulu.** Beranda **mengecualikan** pemeriksaan gugur (`Voided`) dari hitungan per disiplin, padahal
> BR-152 butir 8 menulis *gugur tetap dihitung, sama dengan Beranda*. Kalimat itu tidak dapat benar dua-duanya
> (`CAP-P30-07`, Q-P30-01). Fakta F30-20 decision log yang menjadi dasarnya **keliru** — dibaca dari potongan kode.
>
> **F30-18 terbukti**, dari kode **dan** data: membatalkan order tidak mengubah status pemeriksaan maupun
> permintaannya; kode Beranda menyatakannya sendiri (`LabDashboardService.cs:228-229`). BR-149 (satu baris per
> peristiwa) aman terhadapnya.
>
> **Kategori pemeriksaan sudah berisi** di `ProcedureCategoryName` (15 nilai pada 30 prosedur Lab);
> `ProcedureGroupName` seragam *Laboratorium* sehingga tidak berguna sebagai kategori — `LAB-COORD-021` dapat
> menunjuk ruasnya.
>
> **BR-148 butir 5 menunjuk layar yang tidak ada:** FE sengaja **tidak** punya aksi batal pemeriksaan maupun wadah
> (`VAL-13`). `LAB-DEC-237` menjadi perubahan **backend saja**.

### A. Kemampuan yang disentuh putaran 30

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P30-01` | Pembatalan order beralasan wajib, berjejak (BR-151 sumber baris *Order*) | Laboratorium (BE) | `NewQuilvianSystemBackend/Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs#CancelAsync@4d3e4f98` (`VAL-75` hanya `Requested`/`Confirmed`, `VAL-74` alasan wajib, `AppendHistory` `Order.Cancel` dengan `ReasonNote`, `ReasonCode` `null`); FE `src/lib/hooks/health-services/laboratory-management/lab-cancellation-rules.js#canSubmitCancellation@7fb1e1d3e` | `Ready to reuse` | — | Rendah |
| `CAP-P30-02` | Pembatalan pemeriksaan beralasan wajib (`LAB-DEC-237`) | Laboratorium (BE) | `LabExaminationService.cs#CancelAsync@4d3e4f98` — penjaga `Voided`, `Cancelled`, `ReleasedAt` (pesan rilis), lalu alasan **opsional** (`string.IsNullOrWhiteSpace(request.Reason) ? null`); `DTOs/LabExaminationDtos.cs#CancelLabExaminationRequest` `[MaxLength(1000)] string? Reason` | `Repair` | Penjaga alasan **sesudah** penjaga keadaan (BR-148 butir 2) — urutannya sudah memungkinkan; kode status disamakan dengan `VAL-74` | Rendah |
| `CAP-P30-03` | Pembatalan wadah beralasan wajib (`LAB-DEC-237`) | Laboratorium (BE) | `LabSpecimenService.cs#CancelAsync@4d3e4f98` (alasan opsional); `DTOs/LabSpecimenDtos.cs#CancelLabSpecimenRequest`; jalur ikut-order `CancelAllForOrderInMemoryAsync` meneruskan alasan order | `Repair` | Jalur ikut-order **sudah** beralasan; hanya `POST` wadah langsung yang perlu penjaga | Rendah |
| `CAP-P30-04` | Layar batal pemeriksaan/wadah (BR-148 butir 5) | Laboratorium (FE) | `src/lib/constants/health-services/laboratory-management/lab-specimen-constants.jsx:15-19@7fb1e1d3e` — *"Tidak ada satu pun aksi pembatalan pemeriksaan di layar ini, dan ketiadaan itu disengaja"* (`VAL-13`); `rg` atas service FE Lab: hanya `cancelLabOrder` | `Conflict` | BR-148 butir 5 mengandaikan layar yang tidak ada — lihat Q-P30-02 | Rendah |
| `CAP-P30-05` | Status pemeriksaan/permintaan pada order dibatalkan (F30-18) | Laboratorium (BE) | `LabSpecimenService.cs#CancelSpecimenInMemory@4d3e4f98` (hanya wadah); satu-satunya penulisan `ExaminationStatus = Cancelled` di `LabExaminationService.cs:293`; komentar `LabDashboardService.cs:228-229`. **Data:** satu order `Cancelled` di devYoga — nol pemeriksaan, satu permintaan tetap `Ordered` | `Ready to reuse` | Fakta terbukti. Konsumen wajib mensyaratkan `OrderStatus != Cancelled` sendiri — pola Beranda | Sedang — laporan yang lupa syarat itu menghitung permintaan dari order batal |
| `CAP-P30-06` | Riwayat pembatalan sebagai sumber Laporan Pembatalan (BR-149, BR-151) | Laboratorium (BE) | `Models/LabTransitionHistory.cs` (`Action`, `FromStatus`, `ReasonNote`, `ActorUserId`, `OccurredAt`, `LabExaminationId`); index `Repositories/Configurations/HealthServices/LaboratoryManagement/LabTransitionHistoryConfiguration.cs:22-25` (`LabOrderId+OccurredAt`, `LabSpecimenId`, `LabExaminationId`, `EncounterId`). **Data:** `Order.Cancel` 1, `Examination.Cancel` 1, `Specimen.Cancel` 0 (satu-satunya order batal tidak berwadah); alasan kosong 0; satu-satu cocok dengan status | `Reuse with adapter` | Tidak ada index `Action`/`OccurredAt` — saringan periode memindai tabel; *Sudah layak tagih* dibaca dari `FromStatus` `ChargeEligible` | Rendah — tabel kecil; keputusan index milik desain |
| `CAP-P30-07` | Definisi hitung *sama dengan Beranda* (BR-152 butir 5, 7, 8) | Laboratorium (BE) | `LabDashboardService.cs#GetYearlyAsync@4d3e4f98`: pemeriksaan **tanpa `Voided` dan `Cancelled`** (baris 236-237) + permintaan `Ordered` yang belum masuk wadah, pada order bukan `Cancelled`, menurut `RequestedAt ?? CreateDateTime` WIB; tren bulanan tanpa `Cancelled`/`Draft`; disiplin = order, lalu katalog (`VAL-126`). **Data:** 2 pemeriksaan `Voided` di devYoga | `Conflict` | BR-152 butir 8 (*gugur tetap dihitung*) bertentangan dengan butir 5/7 (*sama dengan Beranda*) — Q-P30-01 | **Tinggi** bagi kebenaran laporan — dua angka yang dijanjikan sama akan berselisih tepat sebanyak pemeriksaan gugur |
| `CAP-P30-08` | Jenis kunjungan dan unit layanan per order (BR-152 butir 4) | Registrasi (data), Laboratorium (baca) | `LabMonitoringService.cs:157`, `LabOrderService.cs:531` (`Encounter.ServiceUnit`); `RegistrationManagement/Models/RegPatientEncounter.cs` (`ServiceUnitId` **wajib**, `EncounterType`). **Data:** 23 order aktif seluruhnya `Outpatient`; unit *Rawat Jalan* 16, *Laboratorium Klinik* 6, *Medical Check Up* 1; unit LABOR bernama **Kamar Bersalin** (`SU-MAT-001`) | `Ready to reuse` | *Unit tidak tercatat* hanya muncul bila unit induknya terhapus (`ServiceUnitId` wajib). **Data uji** Rawat Inap/IGD/Kamar Bersalin belum ada | Rendah; uji butuh data baru |
| `CAP-P30-09` | Kategori pemeriksaan (`LAB-DEC-235`, `LAB-COORD-021`) | Master Data | `HealthServices/MasterData/Models/MstProcedure.cs:22-25@4d3e4f98`. **Data:** 30 prosedur Lab aktif; `ProcedureGroupName` = *Laboratorium* untuk **seluruhnya**; `ProcedureCategoryName` 15 nilai — Kultur Mikrobiologi 5, Hematologi 4, Kimia Klinik 4, Histopatologi 3, Imunohistokimia 3, Sitologi Ginekologi 2, dan sembilan nilai bertotal satu: Mikrobiologi Molekuler, Elektrolit, Uji Kepekaan Antimikroba, Sitologi, Mikologi, **Mikrobiologi**, Mikroskopi Mikrobiologi, Urinalisis, **Patologi Anatomi** | `Reuse with adapter` | Ruas = `ProcedureCategoryName`. Masih teks bebas; dua nilai adalah nama disiplin (persis pertentangan BR-147 butir 3); *Urinalisis* vs *Urinalisa* artifact | Sedang — milik Master Data |
| `CAP-P30-10` | Pola laporan operasional: periode, unduhan, izin, layar | Laboratorium (BE+FE) | BE `LabOperationalReportController.cs` (`[AccessPermission("LabOperationalReport","Read"/"Export")]`), `LabOperationalReportService.cs#ResolvePeriod`, `LabReportCsvWriter`; FE `lab-operational-report-view.jsx`, `use-lab-operational-report-export.jsx` (`usePermission` atas `Export`), menu `requiredPermission` | `Ready to reuse` | Izin per laporan (`LAB-DEC-231`) = resource baru per laporan; `PermissionRegistryValidator` (`Services/Security/PermissionRegistryValidator.cs`) memeriksanya saat startup | Rendah |
| `CAP-P30-11` | Unduhan `.xlsx` (`LAB-DEC-233`) | Platform (pustaka) | `QuilvianSystemBackend.csproj:255` `ClosedXML` 0.105.1 (masuk `81e87b211`, 2026-10-09); pola `FinanceReceivableAgingReportService.cs:255-372` (`XLWorkbook` → `SaveAs(stream)`) | `Reuse with adapter` | Belum ada penulis `.xlsx` di Lab; `LabReportCsvWriter` menjadi pola isi, `ClosedXML` pola berkas | Rendah |
| `CAP-P30-12` | Cetak dan Print Preview dari layar (`LAB-DEC-233`) | Frontend (pustaka) | `package.json` `react-to-print` ^3.1.1; `src/components/features/print/print-resep/print-resep-component.jsx#useReactToPrint` | `Reuse with adapter` | Pencatatan cetak (BR-145 butir 3) butuh endpoint log — **tidak ada** sekarang; cetak di peramban tidak melewati backend | Sedang — lihat Q-P30-03 |

### B. Titik sentuh sisa katalog `S16b` (bahan putaran 31)

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
| --- | --- | --- | --- | --- | --- | --- |
| `CAP-P30-13` | Harga pemeriksaan (Biaya Lab, *Jumlah Rupiah*) | Laboratorium (snapshot), Billing (nilai tagih) | `LabExamination.cs:60-70` `TariffId`, `TariffCodeSnapshot`, `UnitPriceSnapshot` = `tariff.NormalPrice` saat pemeriksaan lahir (`LabExaminationService.cs:210`, `LabSpecimenService.cs:364`); `BilInvoiceItem` (`SourceDomain`, `SourceDetailId`) — devYoga: 1 baris `LABORATORY` | `Unknown` | *Harga* artifact = harga normal katalog atau nilai yang ditagihkan per penjamin? Keputusan pemilik modul + `billing-kasir` | Sedang |
| `CAP-P30-14` | Share Dokter | Billing / `medical-fee` | `BillingManagement/Billing/Models/BilInvoiceItem.cs:29` `DoctorShare` | `Unknown` | Nilai ada pada item tagihan, bukan di Lab; rumus milik pemilik fee (di luar scope `LAB-DEC-231`) | Sedang |
| `CAP-P30-15` | Status bayar per pemeriksaan | Billing | `LabMonitoringService.cs` — jalur baca Lunas sementara (`LAB-DEC-220`, `LAB-OPEN-053`) | `Reuse with adapter` | Sementara; berisiko simpang dari rumus Billing | Sedang |
| `CAP-P30-16` | Diagnosis dan kelompok penyakit (Group Diseases) | Clinical Management (diagnosis), Master Data (kelompok) | `ClinicalManagement/Models/TrxPatientDiagnosis.cs` (`EncounterId`, `DiagnosisId`, `IsPrimary`, `DiagnosisStatus`); `MasterData/Models/MstDiagnosis.cs:18` `DiagnosisGroupId` → `MstDiagnosisGroup` (`DtdNumber`, `GroupName`). **Data:** 528 kelompok DTD; 18.079 dari 23.169 diagnosis berkelompok; **nol** order Lab yang kunjungannya berdiagnosis | `Reuse with adapter` | Pengelompokan yang ada = **DTD Kemenkes 528 kelompok** (mis. *001.0 Kolera*), bukan enam kelompok besar artifact §8 (*Cardiovascular Disease* …) | Sedang — keputusan isi kelompok |
| `CAP-P30-17` | Penjamin perusahaan (Rekap Pasien Perusahaan) | Registrasi | `RegPatientEncounterGuarantor.cs` (`PaymentType`, `CompanyGuarantorId`, `PatientCompanyGuarantorId`, snapshot kode). **Data:** 24 order Lab, seluruh kunjungannya `PaymentType` = 1 | `Reuse with adapter` | *Per Payment* (tanggal bayar) milik Billing — `Unknown` | Sedang |

### C. Ketidakcocokan dengan decision log

| Butir decision log | Yang tertulis | Yang ada di source/data | Akibat |
|---|---|---|---|
| F30-20 | Beranda mengecualikan order `Cancelled`/`Draft` dan pemeriksaan batal | Beranda **juga** mengecualikan pemeriksaan `Voided` (`LabDashboardService.cs:236`) | F30-20 tidak lengkap; BR-152 butir 8 dan `AC-335` (*gugur tetap terhitung*) bertentangan dengan `AC-334` (*sama dengan Beranda*) |
| BR-148 butir 5 | *layar batal pemeriksaan/wadah (isian wajib)* | Tidak ada layar batal pemeriksaan/wadah, disengaja (`VAL-13`) | `LAB-DEC-237` = backend saja |
| BR-152 butir 4 | *Kunjungan tanpa unit tampil "Unit tidak tercatat"* | `ServiceUnitId` wajib | Baris itu praktis tidak muncul; aturan tetap aman sebagai penjaga |
| `LAB-DEC-243` | *LABOR tampil apa adanya sebagai unit layanan Ruang Bersalin* | Nama unit di data induk **Kamar Bersalin** (`SU-MAT-001`) | Label laporan mengikuti data induk — sesuai keputusan; contoh BR-152 menulis nama yang berbeda |
| BR-145 butir 3 | Cetak *dicatat seperti unduhan* | Cetak `react-to-print` berjalan di peramban; tidak ada endpoint log cetak | Perlu jalur pencatatan — Q-P30-03 |

### D. Pertanyaan penutup untuk `/grill-me` (closure)

| ID | Pertanyaan | Mengapa tidak dapat dijawab source | Memblokir |
|---|---|---|---|
| Q-P30-01 | Pemeriksaan **gugur** dihitung atau tidak di Statistik Pesanan — ikut Beranda (tidak dihitung) atau tetap dihitung (berbeda dari Beranda)? | Dua kalimat BR-152 bertentangan; pilihan makna milik pemilik modul | **`DESIGN`** BR-152 |
| Q-P30-02 | BR-148 butir 5 dicabut (perubahan backend saja), atau layar batal pemeriksaan/wadah memang hendak dibuka? | `VAL-13` sengaja menutupnya | `DESIGN` `LAB-DEC-237` (rendah) |
| Q-P30-03 | Cetak dicatat lewat panggilan log terpisah dari layar sebelum mencetak, cukup dicatat bila cetak berasal dari berkas server, atau cetak tidak dicatat? | Cetak peramban tidak melewati backend | `DESIGN` BR-145 |
| Q-P30-04 | `LAB-COORD-021` menunjuk `ProcedureCategoryName` — setuju? | Pilihan ruas milik pemilik Master Data; data menunjuk satu ruas | `LATER SLICE` |

**Pemicu impact scan berikutnya:** setiap commit yang menyentuh `LabDashboardService`, `LabOrderService#CancelAsync`,
`LabExaminationService#CancelAsync`, `LabSpecimenService#CancelAsync`, `LabTransitionHistory`, `LabOperationalReport*`,
atau `MstProcedure.ProcedureCategoryName`; merge yang membawa migration Lab; dan perubahan `lab-specimen-constants.jsx`
yang membuka aksi batal pemeriksaan.

---

## Impact Scan Revision 8 — 2026-10-08

**Pemicu.** Manifest rev 103 menandai snapshot sumber `STALE`: `backend_commit_sha` `4a94628a` tertinggal 216
commit dari `HEAD` `f4e79c4e`, `frontend_commit_sha` `696a906a6` tertinggal 125 commit dari `HEAD` `f6f23352e`.
Snapshot itu tidak boleh dimajukan tanpa pemindaian dampak. Revision ini memindai kedua rentang, dengan fokus pada
alur Lab dari kiosk sampai hasil yang dibangun putaran 26 (`LAB-DEC-212`..`LAB-DEC-221`, BR-141) dan kontrak yang
baru disetujui lewat `LAB-REQ-019` (`LAB-API-v1` `r42`, `LAB-PERM-v1` rev 15, `LAB-STATE-v1` `r9`, `LAB-VAL-v1`
`r18`, `LAB-INT-v1` `r6`).

**Batas audit.**

| Rentang | Yang dipindai | Cara |
|---|---|---|
| BE `171dc314..f4e79c4e` (25 commit) | Seluruh 11 berkas `LaboratoryManagement` yang berubah; setiap berkas di luar Lab yang diff-nya menyebut `LabOrder`/`LabSpecimen`/`Laboratory`; snapshot migration | Baca diff dan implementasi |
| BE working tree | `LabOrderService.cs` — `Confirmed` masuk status aktif kiosk (butir 6 `LAB-REQ-019`), **belum di-commit** | Build lolos; uji HTTP baca |
| BE `4a94628a..171dc314` (191 commit) | Lima commit Lab (36 berkas, dua migration Lab) — dicocokkan ke laporan task dan kontrak approved, **tidak** dibaca ulang baris demi baris | Pencocokan commit → laporan |
| FE `5427ddbe4..f6f23352e` (16 commit) | Seluruh berkas Lab dan kiosk pasien lama; commit modul lain yang menyentuh `menu-items.jsx` atau komponen dasar | Baca diff; 555 uji unit Lab |
| FE `696a906a6..5427ddbe4` (109 commit) | Lima commit Lab — dicocokkan ke laporan `FE-LAB-*` | Pencocokan commit → laporan |
| Basis data | `QuilvianNewDevYoga`, **hanya lewat endpoint `GET`** backend lokal sebagai superadmin. Nol penulisan | HTTP |

**Tidak diaudit:** perilaku internal Rawat Inap, Kamar Operasi, Bank Darah, Gizi, dan IGD (hanya titik sentuhnya);
FE v1; layar di peramban (nol layar dijalankan pada revision ini — klaim layar adalah bacaan kode ditambah 555 uji unit).

> ### Kesimpulan pendek
>
> **Alur Lab putaran 26 berdiri sesuai kontrak yang baru disetujui.** Dua bacaan baru (kiosk dan OTC), ruas
> pembayaran, `procedureId`, pengambil sampel, dan kunci Lunas Proses ada di kode dengan izin yang tertulis di
> kontrak. Cacat `Confirmed` di kiosk sudah diperbaiki di working tree dan terbukti lewat HTTP: pasien pemilik
> `LAB-RSMMC-000013` kini mendapat `000013` dan `000006` (*Dikonfirmasi*) di daftar kiosk.
>
> **Satu pertentangan baru yang perlu keputusan pemilik modul: kunci Lunas menahan pasien rawat inap dan IGD
> Tunai** (`LAB-CONFLICT-018`). `start-process` tidak membedakan jenis kunjungan. Sejak `BE-RWI-155` (masuk rentang
> ini) tagihan Lab rawat inap terbit ke invoice RANAP yang lazimnya dilunasi saat pasien pulang, sehingga pesanan Lab
> rawat inap Tunai tertahan *Belum Lunas* selama pasien dirawat. Untuk **IGD** lebih berat: jembatan Billing menolak
> kunjungan IGD (*NotApplicable*), tagihan Lab IGD tidak pernah terbit, sehingga pesanan Lab IGD Tunai tertahan
> *Belum Ditagih* **selamanya**. Di devYoga belum terjadi: dari 23 pesanan Lab nol berpenanda rawat inap, dan
> 21 baris di tiga daftar pantau seluruhnya kunjungan rawat jalan Tunai.
>
> **Perubahan modul lain tidak menggeser aturan Lab:** rumus pelunasan Billing yang disalin (`INT-09`) tidak
> berubah; tautan invoice RANAP ke kunjungan asal tidak memindahkan baris tagihan Lab; enum jenis bayar dan endpoint
> kiosk Registrasi tidak berubah; skema tabel Lab tidak tersentuh migration modul lain.

### Bagian A — Rentang commit dan hasil pencocokan

**Backend, rentang baru `171dc314..f4e79c4e`:**

| Commit | Isi untuk Lab | Tercakup oleh |
|---|---|---|
| `f17cb984`, `bc5608cf` | Putaran 23–24: Konfirmasi juga sah pada `Accepted` tanpa berpindah status (`LAB-DEC-195`), Proses wajib terkonfirmasi (`VAL-151`), `GET lab-orders/examiner-doctor-options` (`LabOrder : Confirm`), jejak konfirmasi pada rincian | `LAB-API-v1` `r40`/`r41`, `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, `LAB-PERM-v1` rev 13/14 — approved 2026-10-07 |
| `ebc748b1` | Beranda Lab — hanya dokumen di repo backend | — |
| `6564e04d`, `f4e79c4e` | Putaran 26 (alur v1) dan format rupiah `id-ID` | `r42` dkk. — approved 2026-10-08 (`LAB-REQ-019`) |
| Working tree | `Confirmed` di status aktif kiosk | Butir 6 `LAB-REQ-019` |

**Backend, titik sentuh di luar Lab dalam rentang yang sama:**

| Berkas | Perubahan | Dampak bagi Lab |
|---|---|---|
| `BillingManagement/Billing/Services/BillingInvoiceService.cs` | 224 baris tambahan, seluruhnya pada baris 1524 ke atas | **Nihil.** `GetPaymentHistoryAsync` (baris 331) — sumber rumus `LabPaymentClearanceRules` — tidak berubah |
| `BillingManagement/Billing/Models/BilInvoiceEncounterLink.cs` (baru), `BillingInpatientEventReceiver.cs#EnsureEncounterLinksAsync` | Invoice RANAP ditautkan ke kunjungan asal rujukan rawat inap | **Nihil.** `PatientBillingSummaryService.Breakdown.cs:100-128` hanya menampilkan baris kelompok bedah dari kunjungan tertaut; invoice kunjungan asal tetap miliknya, sehingga status Lunas Lab kunjungan rawat jalan tetap dibaca dari invoice kunjungan itu |
| `BillingManagement/Billing/Services/BillingClinicalChargeBridgeService.cs:135-140` | `BE-RWI-155`: kunjungan **rawat inap** kini dijembatani; tagihan Lab terbit saat spesimen diterima ke invoice kunjungan itu sendiri (RANAP). Kunjungan **IGD** tetap ditolak `NotApplicable` (*"bukan Rawat Jalan maupun Rawat Inap"*) — penolakan ini sudah ada sebelum rentang | **Ada** — lihat `LAB-CONFLICT-018` |
| `InPatientManagement/Services/InpAncillaryOrderAdapter.cs:46, :213` (baru) | Cek izin `LabOrder : Create` untuk memutuskan perkiraan harga pemeriksaan Lab boleh ditampilkan | Konsumen baru izin Lab, **baca saja**; tidak menulis tabel Lab. `LAB-PERM-v1` belum mencatat konsumen ini |
| `Migrations/*` (lima migration modul lain) | Tidak satu pun menyebut tabel Lab; snapshot berubah 0 baris Lab | **Nihil** |
| `RegistrationManagement/**`, `EncounterPaymentType.cs` | Tidak berubah | **Nihil** (`INT-10` dan aturan *Asuransi / Penjamin* tetap) |

**Backend, rentang lama `4a94628a..171dc314`:** lima commit Lab — `b23556b2` (`BE-LAB-68`), `e13e0b62`
(`BE-LAB-84`, migration `AddLabResultValidationAndRelease` dan `AddLabSpecimenDecidedAtIndex`), `e7dd33f1`
(validasi dan rilis Mikrobiologi `S4d-1` serta laporan operasional `S16a` — `BE-LAB-78`..`86`; SHA ini tidak dirujuk
laporan mana pun, isinya cocok dengan kontrak `r35`/`r37`), `64d709c1` (`BE-LAB-87`), `171dc314` (dasar
revision 7). Seluruhnya berada di bawah kontrak yang sudah approved dan laporan berstatus `SELESAI`.

**Frontend:** rentang baru berisi `70dd4d4e0`, `c51a5a69e` (putaran 23–25) dan `f6f23352e` (putaran 26); commit
modul lain hanya menyentuh `menu-items.jsx` (menu Pendaftaran Pasien rawat jalan) dan gaya komponen data dasar —
grup menu Laboratorium tetap utuh. Rentang lama berisi lima commit Lab yang dilaporkan `FE-LAB-3x`..`45`. **Uji unit
Lab: 555 lulus, 0 gagal** pada `f6f23352e`. Working tree frontend bersih.

### Bagian B — Tabel kemampuan

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-P26-01` | Kiosk membaca pesanan Lab aktif pasien (`AC-302`, `LAB-DEC-213`) | Laboratorium (BE) | `LabOrderController.cs#GetKioskPendingByPatient:226-227` `[Authorize(Policy = "KioskRead")]`; `LabOrderService.cs#GetKioskPendingByPatientAsync:255` — status aktif `Requested`, `Confirmed`, `Accepted`, `InProcess`, `OnHold`, 30 hari, 200 baris @`f4e79c4e`+working tree. HTTP 2026-10-08: `000013:Confirmed`, `000006:Confirmed` tampil | Ready to reuse | Perbaikan `Confirmed` belum di-commit | Rendah |
| `CAP-P26-02` | Kiosk mengarahkan pasien ke Konfirmasi Kehadiran atau pendaftaran (`AC-302`..`AC-304`) | Laboratorium (FE) | `kiosk-old-patient-step-lab-attendance.jsx`; `use-kiosk-old-patient-registration.jsx` (`labMode`); `kiosk-old-patient-registration.service.js` @`f6f23352e`. Layar tidak membaca nilai `orderStatus` | Ready to reuse | `AC-304` (bacaan gagal → pendaftaran) belum diuji di peramban | Rendah |
| `CAP-P26-03` | Daftar Pasien OTC dari kunjungan kiosk (`AC-305`) | Laboratorium | `LabPatientRegistrationController.cs#GetKioskEncounters:67-70` `[AccessPermission("LabPatientRegistration", "Read")]`; `LabPatientRegistrationService.cs#GetKioskEncountersAsync:131`, penyaring `isReferral:149`; FE `lab-otc-patient-view.jsx`, `use-lab-otc-patients.jsx` | Ready to reuse | Status pembayaran OTC belum ditampilkan (DoD 27) | Rendah |
| `CAP-P26-04` | Kolom Pembayaran per baris daftar pantau (`AC-309`) | Laboratorium membaca Billing | `LabMonitoringService.cs:168-184` → `LabPaymentClearanceRules.cs#ReadAsync`; rumus = `BillingInvoiceService.cs#GetPaymentHistoryAsync:331` (tidak berubah dalam rentang) | Reuse with adapter | Adapter **sementara** `INT-09` sampai `LAB-REQ-008`; simpangan rumus = `LAB-OPEN-053` | Sedang |
| `CAP-P26-05` | Kunci Lunas pada Proses Pemeriksaan (`AC-310`, `AC-311`, `VAL-152`, `VAL-153`) | Laboratorium | `LabOrderService.cs#StartProcessAsync:1356-1374` — membaca `RegPatientEncounter.PaymentType`, tanpa membedakan jenis kunjungan | Conflict | Lihat `LAB-CONFLICT-018` | **Tinggi** bagi rawat inap |
| `CAP-P26-06` | `orderedProcedures[].procedureId` pada rincian pesanan | Laboratorium | `LabOrderService.cs:411, :446, :561` | Ready to reuse | — | Rendah |
| `CAP-P26-07` | Pengambil sampel pada wadah dan penolakan empat mata (`VAL-09`, `AC-308`) | Laboratorium | `LabSpecimenService.cs:591-593` (pengambil = penilai → tolak), proyeksi `:1259` | Ready to reuse | Penilaian Layak butuh akun kedua (dicatat `LAB-EVD-013`) | Rendah |
| `CAP-P26-08` | Konfirmasi pesanan dan pilihan dokter pemeriksa (putaran 23–24) | Laboratorium | `LabOrderController.cs:205` `[AccessPermission("LabOrder", "Confirm")]`; `bc5608cf` | Ready to reuse | — | Rendah |
| `CAP-P26-09` | Tagihan Lab pasien rawat inap dan IGD | Billing | `BillingClinicalChargeBridgeService.cs:135-140` (`BE-RWI-155`): rawat inap dijembatani; IGD `NotApplicable` | Missing | Tagihan Lab IGD tidak terbit lewat jembatan; milik Billing. Lab hanya pembaca | **Tinggi** bagi IGD |
| `CAP-P26-10` | Rawat Inap memakai izin `LabOrder : Create` untuk perkiraan harga | Rawat Inap (konsumen izin Lab) | `InpAncillaryOrderAdapter.cs#GetCoverageStatusAsync:46`, `#PermissionResource:213` | Ready to reuse | `LAB-PERM-v1` belum mencatat konsumen ini; mengganti nama aksi `Create` akan memutus Rawat Inap tanpa galat | Rendah |
| `CAP-P26-11` | Menu dan layar Hasil dan Riwayat ×3, Penerimaan satu Simpan (`AC-306`, `AC-307`, `AC-313`) | Laboratorium (FE) | `lab-result-history/*/page.jsx` (`mode="results"`), `lab-specimen-reception-view.jsx`, `use-lab-specimen-reception.jsx`, `menu-items.jsx` @`f6f23352e`; `lab-menu-br137.test.mjs`, `lab-v1-parity-rules.test.mjs` lulus | Ready to reuse | — | Rendah |

Ringkasan: **11 kemampuan** — 8 `Ready to reuse`, 1 `Reuse with adapter`, 1 `Conflict`, 1 `Missing` (titik sentuh
milik Billing yang memicu pertentangan).

### Bagian C — Pertentangan

| ID | Pertentangan | Keputusan yang bertentangan | Pemilik |
|---|---|---|---|
| `LAB-CONFLICT-018` | **Kunci Lunas menahan Proses Pemeriksaan pasien rawat inap dan IGD Tunai.** `LAB-DEC-218` berbunyi "pasien Tunai wajib lunas" tanpa batas jenis kunjungan, dan `StartProcessAsync` menegakkannya apa adanya. **Rawat inap:** sebelum `BE-RWI-155` statusnya selalu *Belum Ditagih* (`VAL-153`); sesudahnya tagihan terbit ke invoice RANAP sehingga *Belum Lunas* (`VAL-152`) sampai pasien membayar — lazimnya saat pulang. **IGD:** jembatan Billing menolak kunjungan IGD, tagihan Lab tidak pernah terbit, sehingga *Belum Ditagih* selamanya — pesanan tidak pernah dapat diproses | `LAB-DEC-218` (lingkup kunci) ↔ kebiasaan rawat inap membayar di akhir perawatan (`RWI-DEC-192`/`RWI-DEC-195`, milik Rawat Inap/Billing) | Yoga Aji Pratama (lingkup kunci Lab); pemilik Billing/Rawat Inap untuk titik bayarnya |

**Contoh `LAB-CONFLICT-018`:**

> Pasien Umum (Tunai) dirawat di bangsal. Dokter bangsal memesan Darah Lengkap, sampel diambil dan dinilai Layak, lalu
> Billing menerbitkan baris tagihan Rp 85.000 ke invoice RANAP-nya. Analis membuka Daftar Pasien Patologi Klinik:
> kolom Pembayaran *Belum Lunas*, tombol Proses Pemeriksaan nonaktif, dan bila dipaksa lewat API `start-process`
> menjawab `409` *"pembayaran belum lunas (sisa Rp 85.000)"*. Pasien baru melunasi saat pulang lima hari kemudian,
> sehingga hasil Darah Lengkap tertahan selama perawatan.

### Bagian D — Unknown

| ID | Yang tidak diketahui | Kenapa tidak dapat dijawab dari source | Pemilik |
|---|---|---|---|
| `LAB-UNK-P26-01` | Bagaimana v1 memperlakukan pasien rawat inap dan IGD Tunai pada kunci Lunas | Penelusuran v1 putaran 26 hanya memakai pasien rawat jalan/kiosk; source v1 Lab sebagian besar placeholder | Yoga Aji Pratama |

### Bagian E — Closure question untuk `/grill-me`

**`Q-LAB-P26-01` — Kunci Lunas Proses Pemeriksaan berlaku untuk siapa?**

- **A. Hanya rawat jalan dan kiosk; rawat inap dan IGD lolos seperti pasien berpenjamin (Direkomendasikan)** —
  pasien rawat inap membayar di akhir perawatan dan rumah sakit sudah memegang jaminannya lewat episode; hasil tidak
  tertahan. Konsekuensinya satu penjaga jenis kunjungan pada `LabPaymentClearanceRules` (label baru, misalnya
  *Rawat Inap — ditagih saat pulang*) dan amandemen kecil `LAB-VAL-v1`/`LAB-API-v1`.
- **B. Berlaku untuk semua, termasuk rawat inap** — konsisten secara aturan, tetapi pemeriksaan pasien bangsal
  tertahan sampai keluarga membayar di kasir di tengah perawatan.
- **C. Rawat inap lolos hanya bila ada deposit yang cukup** — paling ketat bagi keuangan, tetapi butuh jalur baca
  deposit dari Billing yang belum ada (memperluas `LAB-REQ-008`).
- **Other** — tuliskan aturan lain.

Memblokir: **IMPLEMENTATION** alur rawat inap dan IGD ke Lab (bukan alur rawat jalan/kiosk yang sudah berjalan).
Apa pun jawabannya, penagihan Lab IGD (`CAP-P26-09`) adalah urusan Billing dan diteruskan sebagai catatan koordinasi,
bukan diputuskan di sini.

### Bagian F — Kontrak as-is yang disentuh

Seluruh endpoint putaran 26 sudah tertulis di `LAB-API-v1` `r42` bagian 37 dan kini `approved`; revision ini tidak
menemukan selisih antara kode dan bagian itu selain `LAB-CONFLICT-018` (lingkup kunci, bukan bentuk endpoint).

#### `[Tags("Health Services / Laboratory Management / Lab Order")]`

| Method | Path | Hak akses | Catatan as-is @`f4e79c4e`+working tree |
|---|---|---|---|
| `GET` | `/api/v1/health-services/laboratory-management/lab-orders/kiosk/pending-by-patient/{patientId}` | `KioskRead` (superadmin lolos) | Memuat `Confirmed` sejak working tree 2026-10-08 |
| `GET` | `/api/v1/health-services/laboratory-management/lab-orders/examiner-doctor-options` | `LabOrder : Confirm` | Putaran 24 |
| `PUT` | `/api/v1/health-services/laboratory-management/lab-orders/{id}/start-process` | `LabOrder : Process` | `409` untuk status bukan `Accepted`, `VAL-151`, `VAL-152`, `VAL-153`; **tanpa pengecualian jenis kunjungan** |

#### `[Tags("Health Services / Laboratory Management / Lab Patient Registration")]` — titik sentuh saja

| Method | Path | Hak akses | Catatan |
|---|---|---|---|
| `GET` | `/api/v1/health-services/laboratory-management/lab-patient-registrations/kiosk-encounters` | `LabPatientRegistration : Read` | Penyaring `isReferral` |

### Bagian G — Pemicu impact scan berikutnya

- Jawaban `Q-LAB-P26-01` (mengubah `LabPaymentClearanceRules` atau `StartProcessAsync`).
- Jawaban `LAB-REQ-008` — adapter `INT-09` diganti jalur resmi Billing.
- Perubahan pada `BillingInvoiceService.GetPaymentHistoryAsync`, `BillingClinicalChargeBridgeService`, atau
  `EncounterPaymentType`.
- Modul lain yang menambah pemeriksaan izin `LabOrder : *` (seperti `CAP-P26-10`).
- Commit perbaikan `Confirmed` — SHA-nya dicatat di manifest saat pemilik modul meng-commit.

---

## Impact Scan Revision 7 — 2026-10-07

**Pemicu.** Amendment pass putaran 22 (decision log revision 87) memutuskan lima hal tentang daftar
pasien lab — `LAB-DEC-188`..`LAB-DEC-192` — dan sengaja **tidak** menanyakan sembilan hal yang dapat
dijawab dari source (*Bahan audit untuk `/trace-existing-capabilities`*). Revision ini menjawab
kesembilannya, lalu memeriksa apakah kemampuan yang dibutuhkan BR-136 dan BR-137 benar-benar ada.

**Batas audit.** Empat klaster saja: *Workflow/Status* (aksi status pesanan dari daftar),
*Order/Result* (`resultProgress` dan penjaga penyelesaian `VAL-146`), *Authorization/Audit* (izin
`LabOrder`/`LabSpecimen` dan penyaring menu), serta *Frontend* (menu, judul halaman, jalan ke layar
Wadah). Backend **`171dc314`** (branch `yoga`), frontend **`5427ddbe4`** (branch `YogaV2`); kedua
working tree bersih di luar `docs/`. Basis data pengembangan dibaca lewat sesi **read-only**.

**Tidak diaudit:** jalur baca status Lunas milik Billing (`LAB-COORD-010`); FE v1; **perilaku di
peramban** — nol layar dijalankan pada revision ini, sehingga setiap klaim tentang layar adalah
bacaan kode, bukan pengamatan.

> ### Kesimpulan pendek
>
> **Backend siap untuk ketiga aksi tanpa satu baris pun berubah.** `start-process` dan `complete`
> sudah ada, penjaga `VAL-146` mengirim rincian per pemeriksaan, jawaban `200`-nya cukup untuk
> memperbarui baris di tempat, dan jabatan *Analis Laboratorium* memegang `LabOrder : Process`
> beserta seluruh aksi wadah.
>
> **Satu cacat lama menghalangi *Terima Sampling*: layar Wadah tidak menerjemahkan token alamat.**
> Daftar dan detail pesanan menyembunyikan ID pesanan di balik token seperti
> `hemoglobin-k3f9x2a7q1zm`; layar Wadah meneruskan token itu apa adanya ke backend, yang hanya
> menerima GUID. Jalan Detail Pesanan → Wadah yang ada hari ini pun terkena — dan memang belum pernah
> diverifikasi manual sejak `FE-LAB-07`. Perbaikannya cukup di frontend (`CAP-P22-10`).
>
> **Tiga hal lain perlu diketahui sebelum task disusun:** (1) `start-process` menolak status yang
> salah dengan `400`, padahal `LAB-STATE-v1` menulis `409`; (2) daftar **nol** membaca izin, sehingga
> *Dokter Umum* — yang dapat membuka daftar (`LabMonitoring : Read`) tetapi tidak memegang
> `LabOrder : Process` — akan melihat tombol yang berujung `403`; (3) baris `LabOrder : Update` milik jabatan Analis **terhapus
> 2026-10-01**, sehingga analis hari ini tidak dapat Konfirmasi maupun Batalkan.
>
> **Satu pertentangan baru, `LAB-CONFLICT-017`:** `AC-278` mensyaratkan `AllReleased`, padahal pesanan
> `InProcess` yang seluruh pemeriksaannya batal tidak punya `resultProgress` sama sekali — layar akan
> menahannya selamanya, persis yang dihindari backend.
>
> **Penggantian label aman dari sisi uji:** nol uji mengunci label menu maupun judul lama. Tetapi
> judul halaman tersebar di enam tempat, dan **subjudul Nota cetak diambil dari judul halaman**.

### Bagian A — Jawaban sembilan butir bahan audit

| No | Pertanyaan (decision log rev 87) | Jawaban dari source | Bukti (`repo/path#symbol@SHA`) | `CAP` |
|---:|---|---|---|---|
| 1 | Apakah baris membawa penunjuk pesanan untuk `buildLabSpecimenRoute`, dan bagaimana *Buka Hasil* membangun rutenya | **Ya.** Setiap baris membawa `labOrderId`. *Buka Hasil* mendaftarkan **token privat** (`scope` milik pesanan) lalu membuka `<rute disiplin>/<token>`; halaman tujuan menerjemahkan token kembali menjadi ID. `buildLabSpecimenRoute(orderToken)` sudah ada, **tetapi layar Wadah tidak menerjemahkan token** — lihat `CAP-P22-10` | BE `DTOs/LabMonitoringDtos.cs#LabMonitoringItemResponse.LabOrderId:105@171dc314`; FE `lab-monitoring-table-columns.jsx#getLabMonitoringRowId:68`, `use-lab-monitoring.jsx#openClinicalPathologyResult:363-381`, `lab-specimen-constants.jsx#buildLabSpecimenRoute:24@5427ddbe4` | `CAP-P22-09`, `CAP-P22-10` |
| 2 | Pola aksi yang belum sah pada `RowActionMenu`; apakah layar membaca `LabOrder : Process` | Konfirmasi **dinonaktifkan** dengan alasan yang tampil sebagai teks kecil di bawah butirnya; Batalkan **disembunyikan**. `RowActionMenu` membuang butir bernilai kosong dan menampilkan `title` sebagai petunjuk bila `disabled`. **Daftar nol membaca izin apa pun** — Konfirmasi dan Batalkan tampil bagi semua orang dan ditahan `403` backend. `usePermission` tersedia dan sudah dipakai enam hook Laboratorium lain | FE `lab-monitoring-table-columns.jsx:308-334`; `row-action-menu.jsx:28,41-57`; `use-lab-monitoring.jsx` (nol `usePermission`); `use-permission.jsx#usePermission:28`; `use-lab-pathology-context.jsx:38` | `CAP-P22-08`, `CAP-P22-12` |
| 3 | Uji yang mengunci label menu dan judul halaman lama | **Nol.** Pencarian *Ringkasan Laboratorium*, *Pemeriksaan Patologi …*, *Pemeriksaan Mikrobiologi*, *Monitoring …*, dan `buildTitle` pada `tests/unit` dan `tests/e2e` tidak menemukan satu pun penegasan. Uji e2e memilih aksi baris berdasarkan **nama persis** (`getByRole("button", { name, exact: true })`), sehingga menambah aksi tidak mematahkannya. Sebaliknya, **nol uji** yang kelak membuktikan `AC-282` | FE `tests/e2e/lab-label-print.spec.mjs:128-135`; `tests/unit/menu-permission-filter.test.mjs` (tidak menyentuh menu Laboratorium) | `CAP-P22-18` |
| 4 | Rujukan `LAB-DEC-025` pada komentar kode | **Rujukannya kurang tepat, bukan salah total.** `LAB-DEC-025` menetapkan **cakupan tiga disiplin** — akar BR-21 → `AC-41`. Bentuk **tiga menu sejajar** lahir dari `FR-10.1`/`FE-LAB-09`, dan **labelnya** dari `LAB-DEC-048` (kini `LAB-DEC-192`). Empat berkas menyebutnya | FE `menu-items.jsx:1621`, `lab-monitoring-constants.jsx:9`, `lab-monitoring.service.js:7`, `lab-monitoring-view.jsx:46`; `04-prd-to-mvp.md` `FR-10.1`; `roadmap/frontend-roadmap.md` `FE-LAB-09` | `CAP-P22-20` |
| 5 | Bentuk `errors.details` penolakan `409` `complete` (`VAL-146`) | `errors` = `{ code: "LAB_ORDER_COMPLETION_BLOCKED", details: [ { examinationId, procedureName, resultStatus, status } ] }`, berisi **setiap** pemeriksaan yang menahan, urut pemesanan. `status` sudah berupa label manusia (*Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi*). **Frontend belum dapat membacanya:** `readServerFailure` hanya mengambil `message` | BE `Controllers/LabOrderController.cs#ExecuteAsync:563-570`; `Services/LabOrderService.cs#ReadCompletionBlockersAsync`, `#CompletionBlockedLabel`; `DTOs/LabOrderDtos.cs#LabOrderCompletionBlockedItem:480-492`; FE `lab-monitoring-slice.jsx#readServerFailure:22-32` | `CAP-P22-02`, `CAP-P22-05` |
| 6 | Cukupkah `LabOrderDetailResponse` untuk memperbarui baris | **Cukup.** Jawaban `200` kedua aksi adalah detail pesanan lengkap: `id`, `orderStatus`, `completedAt`, `version`, **dan `resultProgress`** (diisi bagi Patologi Klinik dan Mikrobiologi). Pola pembaruan baris di tempat sudah ada pada reducer konfirmasi — mencocokkan `order.id` dengan `labOrderId` baris. Daftar tidak perlu dimuat ulang | BE `LabOrderService.cs#GetDetailAsync:424-435`, `#GetDetailOrThrowAsync:1545`; FE `lab-monitoring-slice.jsx:200-227` | `CAP-P22-06` |
| 7 | Apakah penyaring menu membaca `requiredPermission` pada `subItems` | **Ya, pada setiap kedalaman.** Penyaring mengenali anak dari **properti apa pun** yang berisi daftar butir ber-`key` — `subMenu`, `subItems`, dan lainnya — lalu membuang grup tanpa halaman yang seluruh anaknya tersaring. Dipasang di sidebar, dan diuji (`M7` memakai `subItems`) | FE `utils/menu-sidebar/permission/filter-menu-items-by-permission.jsx#filterNode`; `left-sidebar-items-virtualized.jsx:281-290`; `tests/unit/menu-permission-filter.test.mjs` `M7` | `CAP-P22-16` |
| 8 | Apakah peran analis memegang `LabOrder : Process` | **Ya.** Jabatan *Penunjang Medis / Analis Laboratorium* (dua akun aktif) memegang `Hold`, `Process`, `Read`. Jabatan lain yang memegang aksi `LabOrder`: *Dokter Umum* (`Create`, `Read`, `Update`), *Kepala Instalasi Laboratorium* dan *Dokter Penanggung Jawab Laboratorium* (`Read` saja). **Temuan sampingan:** baris `LabOrder : Update` milik Analis berstatus terhapus sejak **2026-10-01 03:31:04 UTC** | Basis data, sesi read-only: `SysAccessPolicy` ⨝ `SysActionAccess` ⨝ `SysControllerAccess` (`ControllerName = 'LabOrder'`) | `CAP-P22-13`, `CAP-P22-15` |
| 9 | Letak judul halaman | **Tersebar, enam tempat.** Judul Hero ketiga daftar dibentuk **satu** fungsi `LAB_MONITORING_COPY.buildTitle` (`Pemeriksaan ${label}`). Judul Hero Beranda ditulis langsung di view. Judul tab peramban ada di `metadata` empat `page.jsx` — tiga di antaranya masih *Monitoring …*, sisa sebelum `LAB-DEC-048`. **Subjudul Nota cetak memakai judul halaman** | FE `lab-monitoring-constants.jsx:153`; `use-lab-monitoring.jsx:494`; `laboratory-overview-view.jsx:62`; `app/.../lab-monitoring/{clinical-pathology,anatomic-pathology,microbiology}/page.jsx:4`; `app/.../overview/page.jsx:4`; `lab-monitoring-view.jsx:587` → `lab-order-print-document.jsx:89` | `CAP-P22-19` |

### Bagian B — Tabel kemampuan

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-P22-01` | Memindahkan pesanan `Accepted` → `InProcess` (BR-136 butir 1, `AC-276`) | Laboratorium (BE) | `LabOrderController.cs#StartProcess:379-390` `[AccessPermission("LabOrder", "Process")]`; `LabOrderService.cs#StartProcessAsync:1090` → `#MoveOrderStatusAsync:1489` (menaikkan `Version`, mencatat riwayat `Order.StartProcess`) @`171dc314` | `Ready to reuse` | Kode penolakan lihat `CAP-P22-03` | Rendah |
| `CAP-P22-02` | Menyelesaikan pesanan hanya bila semua dirilis, dengan rincian penahan (BR-136 butir 3–4, `AC-279`) | Laboratorium (BE) | `LabOrderController.cs#Complete:392-407`; `LabOrderService.cs#CompleteAsync:1129`, `#ReadCompletionBlockersAsync`; `#ExecuteAsync:563-570`. Laporan `BE-LAB-81`: `409` + rincian terbukti lewat HTTP | `Ready to reuse` | **Jalur yang diterima (`200`) belum pernah dijalankan lewat HTTP** — dev saat itu nol order yang memenuhi (`BE-LAB-81` *Tidak dijalankan*) | Rendah |
| `CAP-P22-03` | Penolakan `start-process` pada status selain `Accepted` = **`409`** (`LAB-STATE-v1` bagian 1) | Laboratorium (BE) | `MoveOrderStatusAsync:1499-1503` melempar `InvalidOperationException` → `ExecuteAsync:586-591` → **`400`**. Diketahui dan sengaja dibiarkan `BE-LAB-81` (laporan, tabel regresi) | `Repair` | Layar dapat menampung `400` maupun `409` sebagai *status sudah berubah, muat ulang*. Penyelarasan backend menunggu `Q-P22-02` | Rendah |
| `CAP-P22-04` | Pemanggil frontend `start-process` dan `complete` | Laboratorium (FE) | `lab-order.service.js` — nol fungsi; pencarian `start-process`/`complete` pada `src` nol hasil @`5427ddbe4`. Pola tiruan siap: `confirmLabOrder` + `submitLabOrderConfirmation` + reducer pembaruan baris | `Missing` | Dua fungsi service, dua thunk, dua cabang reducer — mengikuti pola konfirmasi | Rendah |
| `CAP-P22-05` | Menampilkan pemeriksaan yang menahan dari `409` (`AC-279`) | Laboratorium (FE) | `lab-monitoring-slice.jsx#readServerFailure:22-32` hanya mengambil `message`/`title`; `confirmErrorStatus`/`cancelErrorStatus` diisi `action.payload?.statusCode` yang **tidak pernah dikirim**, sehingga selalu `null` | `Extend` | Pembaca galat ikut mengambil status HTTP dan `errors.details[]` | Sedang — tanpa itu petugas hanya membaca kalimat umum, tanpa tahu pemeriksaan mana yang menahan |
| `CAP-P22-06` | Status baris berubah **hanya** dari jawaban `200` (BR-136 butir 4) | Laboratorium (BE + FE) | Respons `LabOrderDetailResponse` membawa `orderStatus`, `completedAt`, `resultProgress` (`LabOrderService.cs:424-435`); reducer konfirmasi sudah memperbarui baris dari jawaban server, tidak menebak (`lab-monitoring-slice.jsx:200-227`) | `Ready to reuse` | — | Rendah |
| `CAP-P22-07` | `resultProgress` per baris untuk menentukan Selesaikan dapat ditekan (`AC-278`) | Laboratorium (BE + FE) | `LabMonitoringService.cs:147-164` mengisinya bagi Patologi Klinik dan Mikrobiologi (`LabReleasableDisciplines`), kosong bagi Patologi Anatomi; nilai `InProgress`/`AllReleased`; FE `readOrderProgressBadge`. Kolom *Keadaan Order* **hanya dipasang** daftar Mikrobiologi (`lab-monitoring-view.jsx:170`) | `Ready to reuse` | Datanya sudah ada pada baris Patologi Klinik walau kolomnya tidak tampil. Menampilkan kolom itu di PK adalah `DEV_DISCRETION` `LAB-FE-030`, bukan prasyarat | Rendah |
| `CAP-P22-08` | Aksi nonaktif beralasan dan aksi tersembunyi (`LAB-FE-030`, pola `FE-LAB-15`/`FE-LAB-16`) | Frontend (base) | `row-action-menu.jsx:28` (butir kosong dibuang), `:41-57` (`disabled` + `title` tampil sebagai petunjuk) | `Ready to reuse` | — | Rendah |
| `CAP-P22-09` | Penunjuk pesanan pada baris dan token alamat privat | Laboratorium (FE) | `getLabMonitoringRowId:68`; `registerPrivateRouteToken` dengan `LAB_ORDER_ROUTE_TOKEN` pada `openDetail`, `openResultWorkspace`, `openClinicalPathologyResult`, `openPathologyReport` (`use-lab-monitoring.jsx:309-406`) | `Ready to reuse` | — | Rendah |
| `CAP-P22-10` | Layar Wadah dibuka untuk pesanan baris itu (`AC-280`) | Laboratorium (FE) | `app/.../lab-orders/[slug]/specimens/page.jsx` → `resolveLabOrderRouteToken` **hanya memeriksa bentuk** token (`route-token.js`); `LabSpecimenWorkspaceView` → `useLabSpecimenWorkspace` → `getLabSpecimensByOrder(token)` **tanpa** `resolvePrivateRouteToken`. Backend: `LabSpecimenController.cs` `by-order/{labOrderId:guid}:131`. Bandingkan detail pesanan yang menerjemahkannya (`use-lab-order-detail.jsx:93-111`) | `Repair` | Layar Wadah menerjemahkan token seperti detail pesanan (`allowUuidFallback`). Tombol *Kembali* layar Wadah memakai nilai yang sama dan tetap benar | **Tinggi** — `AC-280` tidak dapat lulus, dan jalan Detail → Wadah hari ini rusak |
| `CAP-P22-11` | Siklus wadah `Planned` → `Collected` → `Received` → `Accepted`/`Rejected` di layar Wadah (BR-136 butir 5) | Laboratorium (FE + BE) | FE `use-lab-specimen-workspace.jsx` (`plan`, `collect`, `receive`, `accept`, `reject`, `request-recollection`, `hold`, `resume`); BE `LabSpecimenController.cs:157-294`. Laporan `FE-LAB-07`: verifikasi manual **belum dijalankan** | `Unknown` | Kodenya lengkap dan teruji pada tingkat aturan; **nol bukti berjalan di layar**. Cacat `CAP-P22-10` menunjukkan jalannya memang belum pernah dilalui | Sedang |
| `CAP-P22-12` | Layar membaca `LabOrder : Process` untuk menampilkan aksi | Laboratorium (FE) | `use-lab-monitoring.jsx` nol `usePermission`; `usePermission` memulangkan `allowed = true` **selama daftar izin belum termuat** (`use-permission.jsx:17-26`) | `Reuse with adapter` | `usePermission("LabOrder", "Process")` pada hook daftar | Sedang — tanpa itu *Dokter Umum*, satu-satunya jabatan lain yang memegang `LabMonitoring : Read`, melihat Proses/Selesaikan yang berujung `403` |
| `CAP-P22-13` | Pemegang `LabOrder : Process` di dev — prasyarat uji nyata | Platform (izin) | Basis data: *Analis Laboratorium* — `Hold`, `Process`, `Read` berlaku; dua akun aktif. Aksi `Process` terdaftar aktif, bukan *system-only* | `Ready to reuse` | — | Rendah |
| `CAP-P22-14` | Pemegang aksi wadah bagi analis | Platform (izin) | Basis data: *Analis Laboratorium* — `LabSpecimen` `Plan`, `Collect`, `Receive`, `Accept`, `Hold`, `Cancel`, `Read` (tanpa `Update`, yaitu koreksi wadah) | `Ready to reuse` | — | Rendah |
| `CAP-P22-15` | Konfirmasi dan Batalkan oleh analis (`LabOrder : Update`) — temuan sampingan, di luar BR-136 | Platform (izin) | Basis data: baris `LabOrder : Update` Analis `IsAllowed = false`, `IsActive = false`, `IsDelete = true`, terhapus **2026-10-01 03:31:04 UTC** — detik yang sama dengan pembaruan tiga baris `LabOrder` lain jabatan itu. Pemegang `Update` yang tersisa hanya *Dokter Umum* | `Unknown` | Sengaja atau tidak — `Q-P22-03` | Sedang — analis hari ini menerima `403` saat Konfirmasi dan Batalkan |
| `CAP-P22-16` | Penyaring menu membaca `requiredPermission` di dalam grup (BR-137 butir 2) | Frontend (platform) | `filter-menu-items-by-permission.jsx#filterNode`; dipasang `left-sidebar-items-virtualized.jsx:281-290`; uji `M7` | `Ready to reuse` | Grup *Laporan* tidak akan hilang bagi analis: *Laporan Penerimaan* tanpa izin tetap tinggal | Rendah |
| `CAP-P22-17` | Grup menu baru tanpa mengubah route, key, dan izin lama (BR-137 butir 1–2) | Frontend | `menu-items.jsx:1699-1795`. Konsumen tunggal `menu-items.jsx` adalah sidebar; `filterMenuItemsByRole` tidak menyentuh grup Laboratorium; nol berkas lain membaca key `healthServicesLab*` | `Ready to reuse` | Grup *Laporan* butuh **satu key baru**; seluruh key lama tetap | Rendah |
| `CAP-P22-18` | Uji yang membuktikan susunan menu BR-137 (`AC-282`) | Frontend (uji) | Nol uji atas menu Laboratorium di `tests/unit` maupun `tests/e2e` | `Missing` | Uji unit atas `menu-items.jsx`: urutan, label, `key`, `pathname`, `requiredPermission` | Rendah |
| `CAP-P22-19` | Judul halaman mengikuti label menu (BR-137 butir 3) | Laboratorium (FE) | Enam tempat — lihat Bagian A butir 9. Nota cetak memakai `disciplineTitle={title}` | `Extend` | Ganti di enam tempat; **lepaskan subjudul Nota dari judul halaman** — lihat Bagian E, catatan rekomendasi | Sedang — tanpa itu kertas Nota ikut berbunyi *Daftar Pasien Lab …* tanpa keputusan |
| `CAP-P22-20` | Rujukan keputusan pada komentar kode tiga menu | Laboratorium (FE) | Empat berkas, Bagian A butir 4 | `Repair` | Menyebut `FR-10.1` (tiga menu sejajar) dan `LAB-DEC-192` (label) | Rendah |
| `CAP-P22-21` | Selesaikan bagi pesanan `InProcess` **tanpa** pemeriksaan terhitung | Laboratorium (BE + FE) | BE menerimanya (`CompleteAsync`, rancangan 22.7 butir 3: *menolaknya mengunci pesanan itu selamanya*); `resultProgress` kosong bila nol pemeriksaan terhitung (`LabOrderResultProgressRules.cs:12-13`); `AC-278` menuntut `AllReleased`; batal pesanan hanya sah pada `Requested`/`Confirmed` (`VAL-75`); batal **pemeriksaan** tanpa penjaga status pesanan (`LabExaminationService.cs#CancelAsync:269-284`) | `Conflict` | `LAB-CONFLICT-017`, `Q-P22-01` | Rendah hari ini — nol layar membatalkan satu pemeriksaan; naik bila layar itu kelak ada |
| `CAP-P22-22` | Nol aksi Tahan/Lanjutkan pesanan (`AC-281`) | Laboratorium (FE) | Nol pemanggil `PUT /lab-orders/{id}/hold`/`resume`. `submitLabSpecimenHold`/`Resume` di `lab-specimen-slice` adalah tahan **wadah**, bukan pesanan | `Ready to reuse` | Keadaan hari ini sudah memenuhi; jangan menyamakan tahan wadah dengan tahan pesanan | Rendah |
| `CAP-P22-23` | Proses Pemeriksaan tanpa kunci Lunas (`AC-277`) | Laboratorium (BE) | `StartProcessAsync` tidak membaca pembayaran; baris hanya membawa `paymentType` (`LabMonitoringDtos.cs:180`) | `Ready to reuse` | Kepastian bayar pasien Tunai dipegang manual — `LAB-OPEN-051` | Sedang — menahan go-live, bukan task |

**Rangkuman status, 23 kemampuan:** 12 `Ready to reuse`, 1 `Reuse with adapter`, 2 `Extend`,
3 `Repair`, 2 `Missing`, 1 `Conflict`, 2 `Unknown`.

**Contoh `CAP-P22-10` — kenapa *Terima Sampling* akan membuka layar kosong:**

> 1. Petugas membuka pesanan Hemoglobin dari daftar Patologi Klinik. Layar mendaftarkan token, dan
>    alamatnya menjadi `/lab-orders/hemoglobin-k3f9x2a7q1zm`.
> 2. Ia menekan tombol Wadah. Alamat berikutnya `/lab-orders/hemoglobin-k3f9x2a7q1zm/specimens`.
> 3. Layar Wadah meminta `GET /lab-specimens/by-order/hemoglobin-k3f9x2a7q1zm`. Backend hanya menerima
>    GUID di posisi itu, sehingga rutenya tidak cocok dan jawabannya `404`.
> 4. Layar menulis *"Data wadah gagal dimuat."* Petugas tidak dapat merencanakan, menerima, maupun
>    menolak wadah.
>
> Token hanya turun menjadi GUID bila penyimpanan sesi peramban tidak tersedia — keadaan yang jarang.
> Aksi *Terima Sampling* yang memakai `buildLabSpecimenRoute` dengan token akan jatuh ke lubang yang sama.

### Bagian C — Pertentangan

| ID | Pertentangan | Keputusan yang bertentangan | Pemilik |
|---|---|---|---|
| `LAB-CONFLICT-017` | **Pesanan `InProcess` tanpa pemeriksaan terhitung tidak dapat diselesaikan dari layar.** `AC-278` membuat Selesaikan dapat ditekan hanya bila `resultProgress` = `AllReleased`. Pesanan yang seluruh pemeriksaannya batal atau gugur tidak punya `resultProgress` sama sekali. Backend sengaja **menerima** penyelesaian pesanan semacam itu, dan pembatalan pesanan tidak sah pada `InProcess` | `LAB-DEC-190` / `AC-278` lawan rancangan backend 22.7 butir 3 (`BE-LAB-81`) | Pemilik modul — `Q-P22-01` |

**Contoh `LAB-CONFLICT-017`:**

> Pesanan Patologi Klinik berisi satu pemeriksaan Glukosa Puasa dan sudah *Sedang Dikerjakan*. Dokter
> pemesan membatalkan Glukosa lewat `POST /lab-examinations/{id}/cancel` — backend mengizinkannya
> karena penjaganya hanya melihat status pemeriksaan. Kini `resultProgress` kosong. `complete` akan
> menjawab `200`, tetapi Selesaikan di layar nonaktif karena bukan `AllReleased`, dan Batalkan pesanan
> ditolak `409` karena statusnya `InProcess`. Pesanan itu tertinggal *Sedang Dikerjakan* di daftar
> tanpa satu pun jalan keluar dari layar.

### Bagian D — Unknown

| ID | Hal | Yang dibutuhkan untuk menjawab |
|---|---|---|
| `UNK-P22-01` | **Ketiga aksi baru dan layar Wadah berjalan sungguhan.** Revision ini nol menjalankan layar | Sesudah task frontend: uji di peramban dengan akun analis. **Menekan Proses atau Selesaikan menulis ke basis data bersama** — butuh izin pemilik modul per sesi. Data dev hari ini: Patologi Klinik 2 pesanan `Accepted` (termasuk `LAB-RSMMC-000001`: 5 pemeriksaan, 1 dirilis; 2 wadah `Accepted`, 1 `RecollectionRequired`), 1 `InProcess`, 1 `Confirmed`; Patologi Anatomi dan Mikrobiologi seluruhnya `Requested` |
| `UNK-P22-02` | Pencabutan `LabOrder : Update` dari jabatan Analis pada 2026-10-01 disengaja atau tidak (`CAP-P22-15`) | Jawaban pemilik modul — `Q-P22-03` |
| `UNK-P22-03` | **Hasil dirilis pada pesanan yang belum diterima.** `LAB-RSMMC-000014` (Mikrobiologi) masih `Requested` dengan wadah `Planned` dan `Received` — nol yang `Accepted` — tetapi satu pemeriksaannya sudah dirilis. `LabMicrobiologyResultService` hanya menolak pemeriksaan yang batal atau gugur; nol penjaga status pesanan maupun wadah | **Di luar `LAB-DEC-188`; tidak ditanyakan sekarang.** Dicatat karena mengubah cara membaca BR-136: *Proses Pemeriksaan* **bukan** gerbang pengisian hasil. Pesanan yang hasilnya sudah dirilis seluruhnya tetap harus melewati Terima Sampling → Proses → Selesaikan |

### Bagian E — Closure question untuk `/grill-me`

| ID | Pertanyaan | Kenapa perlu | Rekomendasi |
|---|---|---|---|
| `Q-P22-01` | Untuk `LAB-CONFLICT-017`: bolehkah Selesaikan ditekan pada pesanan `InProcess` yang `resultProgress`-nya **kosong** (seluruh pemeriksaan batal atau gugur)? | Bila tidak, pesanan semacam itu tertahan selamanya di layar | **Boleh** — menyamai backend 22.7 butir 3. Mengamandemen bunyi `AC-278`; nol perubahan kontrak |
| `Q-P22-02` | `start-process` menjawab `400` untuk status yang salah, kontrak menulis `409`. Diselaraskan lewat task backend kecil, atau kontraknya yang mengikuti kode? | `LAB-DEC-188` membatasi putaran ini ke frontend; task backend berarti melebarkan scope | **Layar menampung keduanya sekarang**; satu task backend menyusul untuk menyamakan ke `409`, **tidak memblokir** putaran 22 |
| `Q-P22-03` | Apakah analis memang **tidak** boleh Konfirmasi dan Batalkan pesanan? Baris `LabOrder : Update` mereka terhapus 2026-10-01 | Konfirmasi dan Batalkan berada di daftar yang sama dengan aksi baru; hari ini tidak ada satu jabatan Laboratorium pun yang memegangnya | Tanyakan; **tidak memblokir** BR-136 karena Proses, Selesaikan, dan Terima Sampling tidak memakai `Update` |

**Catatan rekomendasi, bukan pertanyaan — subjudul Nota cetak.** Layar meneruskan judul halaman ke
dokumen Nota (`disciplineTitle={title}`). Bila judul berganti menjadi *Daftar Pasien Lab Patologi
Klinik*, kertas Nota ikut berbunyi demikian. Dokumen cetak berada di luar `LAB-DEC-188`, sehingga
rekomendasinya: **subjudul Nota tetap *Pemeriksaan Patologi Klinik***, dilepas dari judul halaman.
Pemilik modul dapat membalikkannya.

### Bagian F — Kontrak as-is yang disentuh

#### `[Tags("Health Services / Laboratory Management / Lab Order")]`

Base URL: `api/v1/health-services/laboratory-management/lab-orders`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/{id}` | Detail satu pesanan | `LabOrder : Read` | - | `LabOrderDetailResponse` |
| `PUT` | `/{id}/start-process` | Petugas mulai mengerjakan pesanan yang wadahnya sudah layak | `LabOrder : Process` | - | `LabOrderDetailResponse` |
| `PUT` | `/{id}/complete` | Petugas menandai pesanan selesai; ditolak bila masih ada pemeriksaan belum dirilis | `LabOrder : Process` | - | `LabOrderDetailResponse` |
| `POST` | `/{id}/confirm` | Konfirmasi pesanan beserta dokter pemeriksa | `LabOrder : Update` | `ConfirmLabOrderRequest` | `LabOrderDetailResponse` |
| `PUT` | `/{id}/cancel` | Membatalkan pesanan beralasan | `LabOrder : Update` | Alasan pembatalan | `LabOrderCancellationResult` |
| `PUT` | `/{id}/hold`, `/{id}/resume` | Menahan dan melanjutkan pesanan — **sengaja tanpa pemanggil** (`LAB-DEC-190`) | `LabOrder : Hold` | `HoldLabRequest` / `ResumeLabRequest` | `LabOrderDetailResponse` |

**Kode status yang terlihat pada `start-process` dan `complete`:**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Berhasil; baris diperbarui dari jawaban ini | Pesanan `Accepted` menjadi *Sedang Dikerjakan* |
| `400` | **`start-process` saja:** status pesanan sudah bukan *Diterima* — misalnya petugas lain baru saja memprosesnya (`CAP-P22-03`) | *"Pesanan berstatus InProcess tidak dapat dipindahkan ke InProcess."* |
| `409` | **`complete`:** status bukan *Sedang Dikerjakan*, atau masih ada pemeriksaan belum dirilis (`VAL-146`, berikut rinciannya). **Keduanya:** pesanan diubah orang lain pada detik yang sama | Lihat contoh di bawah |
| `403` | Jabatan pengguna tidak memegang `LabOrder : Process` | Dokter Umum membuka daftar lalu menekan Proses |
| `404` | Pesanan tidak ditemukan | Pesanan dihapus sesudah daftar dimuat |

Contoh jawaban `409` `VAL-146` (data samaran):

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis.",
  "data": null,
  "errors": {
    "code": "LAB_ORDER_COMPLETION_BLOCKED",
    "details": [
      { "examinationId": "3f2b…", "procedureName": "Glukosa Puasa", "resultStatus": "Final", "status": "Menunggu Validasi" },
      { "examinationId": "8c41…", "procedureName": "Kolesterol Total", "resultStatus": "NotEntered", "status": "Menunggu Hasil" }
    ]
  }
}
```

#### `[Tags("Health Services / Laboratory Management / Lab Specimen")]` — titik sentuh saja

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId:guid}` | Wadah satu pesanan — **hanya menerima GUID** (`CAP-P22-10`) | `LabSpecimen : Read` | - | Daftar wadah |
| `POST` | `/by-order/{labOrderId:guid}` | Merencanakan wadah | `LabSpecimen : Plan` | Rencana wadah (`VAL-51`) | Wadah |
| `POST` | `/{id}/collect`, `/{id}/receive` | Sampel diambil, sampel diterima | `LabSpecimen : Collect` / `Receive` | - | Wadah |
| `POST` | `/{id}/accept`, `/{id}/reject`, `/{id}/request-recollection` | Keputusan kelayakan wadah | `LabSpecimen : Accept` | Alasan bila menolak | Wadah |

#### `[Tags("Health Services / Laboratory Management / Lab Monitoring")]` — titik sentuh saja

Base URL: `api/v1/health-services/laboratory-management/lab-monitoring`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/clinical-pathology`, `/anatomic-pathology`, `/microbiology` | Tiga daftar pasien lab | `LabMonitoring : Read` | `LabMonitoringQuery` | `PagedResult<LabMonitoringItemResponse>` — termasuk `labOrderId`, `orderStatus`, `paymentType`, `resultProgress` |

### Bagian G — Alur kerja yang diaudit, seperti yang **dapat** berjalan hari ini

**Tujuan.** Petugas lab memindahkan satu pesanan dari *diterima* sampai *selesai* langsung dari daftar
pasien lab, tanpa membuka layar lain kecuali layar Wadah.

**Pelaku menurut data izin dev.**

| Jabatan | Membuka daftar (`LabMonitoring : Read`) | Proses / Selesaikan | Siklus wadah | Konfirmasi / Batalkan |
|---|---|---|---|---|
| Analis Laboratorium (2 akun) | Ya | Ya | Ya | **Tidak** — `CAP-P22-15` |
| Dokter Umum (2 akun) | Ya | Tidak | Tidak | Ya |
| Kepala Instalasi Laboratorium (1 akun) | **Tidak** | Tidak | Tidak | Tidak |
| Dokter Penanggung Jawab Laboratorium (3 akun) | **Tidak** | Tidak | Tidak | Tidak |

Contoh: Kepala Instalasi yang membuka *Daftar Pasien Lab Patologi Klinik* hari ini mendapat layar
*Akses Ditolak*, bukan daftar tanpa tombol — ia hanya memegang `LabOrder : Read` dan
`LabExamination : Read`.

**Pemicu dan prasyarat.** Pesanan tampil di daftar disiplinnya; untuk Proses, minimal satu wadahnya
sudah dinyatakan layak sehingga pesanan `Accepted`.

**Langkah utama.**

1. Petugas menekan *Terima Sampling* → layar Wadah pesanan itu terbuka (**butuh `CAP-P22-10`**).
2. Di layar Wadah, petugas menjalankan rencana → ambil → terima → layak. Wadah layak pertama memindahkan
   pesanan ke `Accepted` secara otomatis.
3. Kembali ke daftar, petugas menekan *Proses Pemeriksaan* → `InProcess`.
4. Analis mengisi hasil; dokter memvalidasi dan merilis (layar hasil, di luar audit ini).
5. Ketika *Keadaan Order* menjadi *Selesai*, petugas menekan *Selesaikan* → `Completed`.

**Perubahan status pesanan.**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
|---|---|---|---|---|
| `Requested` / `Confirmed` | Wadah pertama dinyatakan layak (layar Wadah) | `Accepted` | Pemegang `LabSpecimen : Accept` | Wadah `Received` |
| `Accepted` | Proses Pemeriksaan | `InProcess` | Pemegang `LabOrder : Process` | Tidak membaca pembayaran (`LAB-DEC-189`) |
| `InProcess` | Selesaikan | `Completed` | Pemegang `LabOrder : Process` | Setiap pemeriksaan terhitung sudah dirilis (`VAL-146`) |

**Jalur tidak normal.** Status sudah diubah orang lain → `400`/`409`, baris tidak berubah, petugas
memuat ulang. Pemeriksaan masih menahan → `409` beserta daftarnya. Pesanan tanpa pemeriksaan
terhitung → tertahan di layar (`LAB-CONFLICT-017`). Pasien Tunai belum membayar → tidak ada penjaga
sistem; prosedur manual `LAB-OPEN-051`.

**Hasil akhir.** Pesanan `Completed` dengan `CompletedAt` dan riwayat `Order.Complete`. **Nol fakta
tagih baru** — kelayakan tagih sudah terbentuk saat wadah dinyatakan layak.

### Bagian H — Komentar kode yang basi (untuk task yang menyentuh berkasnya)

| Berkas | Bunyi | Keadaan sebenarnya |
|---|---|---|
| FE `menu-items.jsx:1632-1633` | *"Penyaringan menu per izin belum ditegakkan"* | Sudah ditegakkan sejak `FE-LAB-44` (`requiredPermission` pada Laporan Operasional dan tiga butir Master Data) |
| FE `menu-items.jsx:1718-1720` | Pesanan dokter *"masuk lewat menu Pesanan Laboratorium"* | Butir itu dicabut `LAB-DEC-048` |
| FE `menu-items.jsx:1613-1634` | Blok komentar Laboratorium | Berdiri di atas blok **Radiologi**, bukan di atas Laboratorium |
| FE `lab-monitoring-view.jsx:238` | *"Dua pilihan, bukan tiga"* | Tiga pilihan sejak `r23` |
| BE `DTOs/LabOrderDtos.cs:423-425` | `ResultProgress` *"hanya bagi order Patologi Klinik"* | Juga Mikrobiologi sejak `BE-LAB-79` |

### Bagian I — Pemicu impact scan berikutnya

`LabOrderController.cs`, `LabOrderService.CompleteAsync`/`MoveOrderStatusAsync`, `LabMonitoringDtos.cs`,
atau `LabOrderResultProgressRules.cs` berubah; layar Wadah mulai menerjemahkan token; layar
pembatalan **per pemeriksaan** lahir (menaikkan risiko `LAB-CONFLICT-017`); jalur baca status Lunas
Billing tersedia (`LAB-COORD-010`); atau kebijakan izin jabatan Laboratorium diubah.

---

## Impact Scan Revision 6 — 2026-09-25

**Pemicu.** Gerbang `LAB-RCG-001-r10`/`r11` dan amendment pass putaran 19 bersandar pada dua fakta
kode yang **belum pernah ber-`CAP`**: dokumen klinis pasien milik Clinical Management (`S18`,
`LAB-DEC-157`/`158`, `LAB-COORD-018`) dan pemesanan Lab dari kunjungan MCU (`S19`, `LAB-DEC-164`).
Peta revision 5 dikunci pada BE `ddeb5ed8` + FE `72607a087`.

**Batas audit.** Hanya dua klaster itu — *Documentation/Record* dan *Order/Result* pada titik
kunjungan MCU. Backend **`cfafad8d`** (branch `yoga`), frontend **`0bcd15724`** (branch `YogaV2`).
**Tidak diaudit:** kemampuan Laboratorium lain; perilaku berjalan pada basis data (lihat Bagian D).

> ### Kesimpulan pendek
>
> **Dokumen klinis pasien sudah ada sejak 2026-06-02 dan cocok sebagai wadah data `S18` —
> tetapi tiga hal bertentangan dengan `LAB-DEC-158`.** (1) Seluruh tindakan keadaan — review,
> verifikasi, approve, arsip, batal — memakai **satu** kode izin `PatientClinicalDocument : Update`,
> sehingga *"pengunggah atau kepala instalasi"* tidak dapat dibedakan dari pemegang `Update` lain;
> pola yang sama dengan `LAB-CONFLICT-012`. (2) Pembuat dokumen dapat mengirim `IsVerified` dan
> `IsApproved` **bernilai benar pada saat membuat** — memverifikasi unggahannya sendiri. (3) Ada
> `DELETE`, dan status `EnteredInError` hanya dapat dicapai lewat `PUT` umum **tanpa ruas alasan**;
> yang beralasan justru *batal* (`Cancelled` + `CancelReason`).
>
> **Unggah berkas: nol di seluruh Health Services** — `POST` hanya menerima `FilePath` teks.
> **Konsumen frontend: nol.**
>
> **Jalur pesanan Lab siap menerima kunjungan MCU** — ia hanya memeriksa status kunjungan, bukan
> jenisnya — dan backend Registrasi menerima `EncounterType = MedicalCheckup`. **Tetapi nol layar
> frontend yang membuat kunjungan MCU.** Dari aplikasi, kunjungan MCU hari ini tidak dapat lahir.

### Bagian A — Koreksi atas catatan sebelumnya

| Catatan lama | Koreksi | Bukti |
|---|---|---|
| Gerbang r10 dan decision log rev 78 menulis dokumen klinis pasien *"berdiri sejak `58c61a5b` (2026-09-10)"* | Berdiri sejak **`9d38d30a` (2026-06-02)**, DevBenari — *"PatientVitalSign, PatientClinicalDocument, PatientConsent"*. `58c61a5b` (yasmina04) hanya mengganti nama tabel ke awalan `Trx`. Kedua dokumen sudah dikoreksi | `git log -- Areas/HealthServices/ClinicalManagement/Controllers/PatientClinicalDocumentController.cs@cfafad8d` |

### Bagian B — Tabel kemampuan

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-P19-01` | Satu data dokumen hasil lab eksternal — jenis `LaboratoryResult`, sumber `ExternalHospital`, penyedia dan dokter eksternal, nomor dokumen eksternal (`LAB-DEC-157`) | Clinical Management | `backend/Areas/HealthServices/ClinicalManagement/Models/TrxPatientClinicalDocument.cs@cfafad8d` (ruas `ExternalProviderName`, `ExternalDoctorName`, `ExternalDocumentNumber`, `IsExternalDocument`, `IsPartOfMedicalRecord`); enum `PatientClinicalDocumentType.LaboratoryResult = 1`, `PatientClinicalDocumentSource.ExternalHospital = 2`; `Controllers/PatientClinicalDocumentController.cs#CreateClinicalDocument:310-446` | `Reuse with adapter` | Adapternya layar Laboratorium yang memanggil `POST` milik Clinical Management — butuh `LAB-COORD-018`. Nol perubahan data yang dibutuhkan untuk menyimpan metadata | Rendah untuk metadata |
| `CAP-P19-02` | Tautan ke pasien **dan** kunjungan, dengan kunjungan terbukti milik pasien itu (`LAB-DEC-158` butir 1) | Clinical Management | `PatientClinicalDocumentController.cs#ResolveClinicalContextAsync:975` — kunjungan dibaca lalu `encounter.PatientId != patientId` ditolak `:1097-1104` | `Ready to reuse` | — | Rendah |
| `CAP-P19-03` | **Unggah dan simpan berkas PDF** | Belum ada pemilik | `POST` menerima `FilePath` dan `FileName` **teks** (`:381`, wajib `:955`); nol `IFormFile` di seluruh `Areas/HealthServices@cfafad8d`. Ruas metadata penyimpanan **sudah ada** — `StorageProvider`, `FileHash`, `MimeType`, `FileSizeBytes`, `PreviewPath` | `Missing` | Menunggu `DEC-LAB-016`. Penyimpanan berkas per modul yang ada hanya milik Human Resource (`WfpCertificationFileStorageService`, `WorkflowFileStorageService`) | **Tinggi** — privasi berkas klinis |
| `CAP-P19-04` | Pengunggah mencocokkan **dua identitas pasien** sebelum menyimpan (`LAB-DEC-158` butir 2) | Laboratorium (layar) | Nol ruas konfirmasi pada `CreatePatientClinicalDocumentRequest` | `Missing` | Konfirmasi di layar Laboratorium; perlu tidaknya ruas pada permintaan diputuskan bersama `LAB-COORD-018` | Sedang — salah pasien |
| `CAP-P19-05` | Berkas salah pasien ditandai **salah input beralasan**, **tidak dihapus** (`LAB-DEC-158` butir 3) | Clinical Management | `EnteredInError` hanya lewat `PUT` umum `#UpdateClinicalDocument:454`, `entity.DocumentStatus = request.DocumentStatus` `:525`, **tanpa ruas alasan khusus**; `PATCH /{id}/cancel` `:731` **beralasan** tetapi berstatus `Cancelled`; `DELETE /{id}` `:771` menandai `IsDelete` (baris tetap ada, hilang dari tampilan) | `Conflict` | Tiga jalan keluar dengan arti berbeda; `LAB-DEC-158` meminta satu — salah input beralasan dan tidak dihapus | Sedang |
| `CAP-P19-06` | Hanya **pengunggah atau kepala instalasi** yang menandai salah input (`LAB-DEC-158` butir 3) | Platform (izin) + Clinical Management | `PatientClinicalDocumentController.cs:592,624,656,692,730` — review, verify, approve, archive, cancel **seluruhnya** `[AccessPermission("PatientClinicalDocument", "Update")]` dengan `AccessAction` bernama sama `Update` | `Conflict` | Pemegang `Update` mana pun dapat menandai dokumen siapa pun. Pola yang sama dengan `LAB-CONFLICT-012` | Sedang |
| `CAP-P19-07` | Verifikasi dokumen **bukan** oleh pengunggahnya sendiri | Clinical Management | `CreatePatientClinicalDocumentRequest` menerima `IsVerified`, `IsApproved`, dan `DocumentStatus`; saat benar, `VerifiedByUserId`/`ApprovedByUserId` = **pengunggah** (`:406-411`) | `Conflict` | Arti `Verified`/`Approved` bagi berkas eksternal adalah butir 3 `LAB-COORD-018` | Sedang |
| `CAP-P19-08` | Berkas tampil pada linimasa rekam medis | Rekam Medis | `MedicalRecordManagement/Services/MedicalRecordTimelineService.cs:398-405` — `ClinicalDocumentKind.ClinicalDocument` membaca `TrxPatientClinicalDocument`; label *"Dokumen Klinis"* `:1445` | `Ready to reuse` | — | Rendah |
| `CAP-P19-09` | Layar dokumen klinis pasien | Clinical Management | Pencarian `patient-clinical-documents` dan `PatientClinicalDocument` pada `QuilvianSystemFrontendDev/src@0bcd15724`: **nol** service dan layar. `ClinicalDocumentMeta.jsx` hanya komponen atribusi rawat inap (`FE-RWI-053`), tidak memanggil API ini | `Missing` | Pintu Laboratorium (`LAB-DEC-157`) akan menjadi layar **pertama** yang memakai API ini | Sedang — kontrak belum pernah diuji konsumen |
| `CAP-P19-10` | Pemesanan Lab dari kunjungan **jenis apa pun** yang masih terbuka (`LAB-DEC-164`) | Laboratorium | `LaboratoryManagement/Services/LabOrderService.cs#CreateByExaminationsAsync:741` — kunjungan dibaca `:766`, yang ditolak hanya status `Completed`/`Cancelled`/`NoShow` (`VAL-67`, `:774-780`); `#CreateAsync:565` — keberadaan kunjungan `:580`. **Nol** pemeriksaan `EncounterType` | `Ready to reuse` | — | Rendah |
| `CAP-P19-11` | Pembuatan kunjungan berjenis `MedicalCheckup` | Registrasi | Backend: `RegistrationManagement/Controllers/PatientEncounterController.cs` `POST` `:406`, `EncounterType = request.EncounterType` `:591`, hanya `Enum.IsDefined` `:1296`. Frontend: **nol** layar mengirim `encounterType = 4`; nilai itu hanya ada pada konstanta Radiologi, IGD, dan Billing | `Missing` — **di frontend** | Di luar Laboratorium: milik `registration-management` atau layanan MCU kelak | Sedang — `S19` tidak dapat dibuktikan lewat layar |
| `CAP-P19-12` | Penyaringan daftar Pemeriksaan per jenis kunjungan | Laboratorium | `LabMonitoringService.cs:266-269` — penyaring `EncounterType`; ruas `EncounterType` pada item `:108` | `Ready to reuse` | — | Rendah |
| `CAP-P19-13` | Tagihan pemeriksaan Lab dari kunjungan MCU | Billing | `BillingManagement/Billing/Services/BillingInvoiceService.cs:2023` memberi label *"MCU"* pada `EncounterType.MedicalCheckup`; fakta tagih Lab (`INT-01`) tidak membedakan jenis kunjungan | `Unknown` | Belum dijalankan sungguhan | Rendah bagi Laboratorium |

### Bagian C — Pertentangan

| ID | Pertentangan | Keputusan yang bertentangan | Pemilik |
|---|---|---|---|
| `LAB-CONFLICT-015` | **Jalan keluar berkas salah pasien.** Dokumen klinis pasien punya tiga jalan — `PUT` ke `EnteredInError` tanpa alasan, batal beralasan (`Cancelled`), dan hapus (`IsDelete`) — sedangkan `LAB-DEC-158` meminta satu: *salah input beralasan, tidak dihapus* | `LAB-DEC-158` butir 3 lawan `CAP-P19-05` | Pemilik `clinical-management` lewat `LAB-COORD-018` |
| `LAB-CONFLICT-016` | **Kewenangan atas keadaan dokumen.** Satu kode izin `Update` membuka review, verify, approve, arsip, dan batal bagi pemegang mana pun; pembuat dapat memverifikasi unggahannya sendiri saat membuat | `LAB-DEC-158` butir 3 (*pengunggah atau kepala instalasi*) lawan `CAP-P19-06`, `CAP-P19-07` | Pemilik `clinical-management` lewat `LAB-COORD-018`; pola `LAB-CONFLICT-012` |

**Contoh `LAB-CONFLICT-016`:**

> Perawat poli yang memegang `PatientClinicalDocument : Update` untuk mengunggah surat rujukan dapat
> membatalkan PDF HbA1c yang diunggah petugas lab kemarin — tanpa pernah membuka Laboratorium dan
> tanpa menjadi pengunggahnya maupun kepala instalasi.

### Bagian D — Unknown

| ID | Hal | Yang dibutuhkan untuk menjawab |
|---|---|---|
| `UNK-P19-01` | **Pemesanan dari kunjungan MCU berjalan sungguhan** — syarat penutupan `S19` (`LAB-DEC-164`) | Membuat satu kunjungan `MedicalCheckup` lewat API lalu memesan satu pemeriksaan. **Itu penulisan ke basis data pengembangan yang dipakai bersama** — butuh izin pemilik modul. Tanpa layar pembuat kunjungan MCU (`CAP-P19-11`), bukti lewat layar tidak mungkin |
| `UNK-P19-02` | Jabatan mana yang hari ini memegang `PatientClinicalDocument : Create/Update/Delete` | Membaca `SysAccessPolicies` pada basis data — baca saja |
| `UNK-P19-03` | Payload log `PatientClinicalDocument.CreateClinicalDocument` memuat seluruh respons (`:435-440`), termasuk ringkasan klinis bila terisi | Pemilik `clinical-management` — bukan wewenang Laboratorium; dicatat karena Laboratorium akan menulis lewat jalur itu |

### Bagian E — Closure question untuk `/grill-me`

| ID | Pertanyaan | Kenapa perlu |
|---|---|---|
| `Q-P19-01` | **Apakah bukti kode dan satu panggilan API cukup** untuk menutup `S19` (`LAB-DEC-164`), atau `S19` menunggu layar pendaftaran MCU yang bukan milik Laboratorium? | Bila menunggu layar, penutupan `S19` bergantung modul lain tanpa batas waktu |
| `Q-P19-02` | Untuk `LAB-COORD-018`: apa yang diminta Laboratorium kepada pemilik `clinical-management` atas `LAB-CONFLICT-015` dan `LAB-CONFLICT-016` — tindakan *salah input* beralasan tersendiri, izin terpisah bagi verifikasi dan penandaan, dan larangan verifikasi-sendiri? | Tanpa itu, `LAB-DEC-158` tidak dapat ditegakkan walau layar Laboratorium dibangun |

### Bagian F — Kontrak as-is yang disentuh

#### `[Tags("Health Services / Clinical Management / Patient Clinical Document")]`

Base URL: `api/v1/health-services/clinical-management/patient-clinical-documents`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Metadata penyaring | `PatientClinicalDocument : Read` | - | Metadata |
| `GET` | `/` | Daftar dokumen | `PatientClinicalDocument : Read` | Query | Daftar berhalaman |
| `GET` | `/options` | Pilihan dokumen | `PatientClinicalDocument : Read` | Query | Pilihan |
| `GET` | `/{id}` | Detail | `PatientClinicalDocument : Read` | - | Detail |
| `POST` | `/` | Membuat dokumen — **metadata dan `FilePath` teks, bukan berkas** | `PatientClinicalDocument : Create` | `CreatePatientClinicalDocumentRequest` | `PatientClinicalDocumentCreateResponse` |
| `PUT` | `/{id}` | Mengubah dokumen, termasuk statusnya | `PatientClinicalDocument : Update` | `UpdatePatientClinicalDocumentRequest` | Respons ubah |
| `PATCH` | `/{id}/review`, `/verify`, `/approve`, `/archive`, `/cancel` | Tindakan keadaan | **Kelimanya** `PatientClinicalDocument : Update` | Request per tindakan; `cancel` beralasan | `object` |
| `DELETE` | `/{id}` | Menandai terhapus | `PatientClinicalDocument : Delete` | - | `object` |

**Kode status yang terlihat:** `400` untuk isian tidak sah, konteks yang tidak cocok (misalnya kunjungan
milik pasien lain), dan dokumen yang sudah `Cancelled`/`EnteredInError` saat diubah; `404` bila dokumen
tidak ada.

#### `[Tags("Health Services / Registration Management / Patient Encounter")]` — titik sentuh saja

`POST /` menerima `EncounterType` bernilai apa pun yang terdefinisi, termasuk `MedicalCheckup = 4`.

### Bagian G — Pemicu impact scan berikutnya

`PatientClinicalDocumentController.cs` atau `TrxPatientClinicalDocument.cs` berubah; unggah berkas
muncul di Health Services; layar pendaftaran mulai mengirim `encounterType = 4`; atau validasi jenis
kunjungan ditambahkan pada `LabOrderService`.

---

## Impact Scan Revision 5 — 2026-09-24

**Pemicu.** Amendment pass putaran 14 mengambil tiga belas keputusan (`LAB-DEC-133`..`LAB-DEC-145`)
dan dua keputusan tampilan (`LAB-FE-015`, `LAB-FE-016`) di atas peta revision 4 yang dikunci
pada BE `981e002c` + FE `ebef7ebe5`. Decision log sendiri menandai peta itu berpotensi basi
dan menganjurkan scan ini sebelum desain.

**Besar pergeserannya.** Backend **136 commit**; area `Areas/HealthServices/LaboratoryManagement`
bertambah **+10.916 baris pada 61 berkas** (`git diff --shortstat 981e002c..ddeb5ed8`).
Frontend **39 commit**, menyentuh 428 berkas di `src/`.

**Batas audit.** Hanya kemampuan yang disentuh putaran 14: pengisian hasil Patologi Klinik,
Draft/Final/Reopen, validasi dan rilis, pengembalian kepada analis, konsultasi, kewenangan per
orang per disiplin, pelaporan nilai kritis, WhatsApp, penyerahan hasil kepada pasien, QR
verifikasi, penanda rendah/tinggi/kritis, isian tanpa modal, empat butir Mikrobiologi yang
ditegaskan ulang, serta Nomor Transaksi/Mutasi. **Tidak diaudit:** Patologi Anatomi, penerimaan
specimen (`S2`), Billing, pendaftaran, dan data induk di luar yang disebut.

> ### Kesimpulan pendek
>
> **Satu pertentangan baru yang menyentuh keselamatan — `LAB-CONFLICT-012`.** Hak akses
> dicocokkan per **kode aksi**, dan seluruh tindakan atas pemeriksaan — mengisi hasil, Final,
> Reopen, konsultasi, batal, cito, duplo — memakai kode yang sama, `LabExamination : Update`.
> Dokter pemesan **wajib** memegangnya untuk menandai cito (`VAL-03`), sehingga ia secara teknis
> juga dapat mengisi hasil laboratorium. `LAB-DEC-134` — analis mengisi, Petugas Lab tidak
> mengubah — **tidak dapat ditegakkan** dengan hak akses yang ada.
>
> **Satu perbaikan pada yang sudah dibangun — `Repair`.** Hasil Mikrobiologi yang sudah
> **Final masih dapat ditimpa** tanpa Reopen, dan konsultasi masih dapat dicatat. Patologi
> Anatomi punya penjaga `VAL-96`; Mikrobiologi tidak. Celah yang sama akan terbawa ke
> Patologi Klinik begitu `LAB-DEC-135` dibangun.
>
> **Satu kandidat pakai ulang yang besar.** Kewenangan klinis per tenaga kerja **sudah ada**
> di Human Resource (`WfpClinicalPrivilege`) — lengkap dengan masa berlaku, grant, suspend,
> dan revoke — dan **sudah dipakai** modul Kamar Operasi. Ini calon wadah penunjukan
> `LAB-DEC-142`/`LAB-DEC-143`, dan sekaligus menyentuh pertanyaan `DEC-LAB-011`.
>
> **Satu pertentangan tampilan — `LAB-CONFLICT-013`.** Isian hasil Patologi Klinik berada di
> **dialog modal** pada Daftar Kerja, dan **tidak ada** halaman detail hasil Patologi Klinik
> per order. `LAB-FE-016` melarang modal untuk isian hasil utama.
>
> **Yang benar-benar nol:** validasi dan rilis, pengembalian kepada analis, versi koreksi,
> formulir pelaporan kritis Patologi Klinik, gerbang WhatsApp, pembangkit PDF, cetak dokumen
> final, pengiriman beserta counter-nya, dan halaman verifikasi QR.

### Bagian A — Fakta revision 4 yang kini basi

Seluruhnya **sudah dikerjakan** sejak `981e002c`, sehingga baris revision 4 bagian B yang
bersangkutan tidak lagi berlaku.

| Fakta revision 4 | Keadaan pada `ddeb5ed8` |
|---|---|
| `LabExamination` nol `FinalizedAt` (`LAB-DEC-096`/`LAB-DEC-097` → `Missing`) | `Models/LabExamination.cs:252` `FinalizedAt`, `:261` `FinalizedByUserId`, beserta `ReopenCount` |
| Nol ruas konsultasi (`LAB-DEC-106` → `Missing`) | `Models/LabExamination.cs:281-294` `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt` |
| Nol tabel isolat dan antibiogram (`LAB-DEC-101` → `Missing`) | `Models/LabMicrobiologyIsolate.cs`, `Models/LabIsolateSusceptibility.cs`, `Services/LabMicrobiologyResultService.cs` |
| Nol tabel aturan kritis Mikrobiologi (`LAB-DEC-103` → `Missing`) | `Models/LabMicrobiologyCriticalRule.cs`, `Controllers/LabMicrobiologyCriticalRuleController.cs` |
| Nol endpoint koreksi specimen (`LAB-DEC-107` → `Missing`) | `Services/LabSpecimenCorrectionService.cs`, beserta jejak ruas `Models/LabFieldChangeLog.cs` (`LAB-DEC-112`) |
| Specimen satu tingkat (`LAB-DEC-098` → `Extend`) | `Models/LabSpecimenDetailType.cs` dan 1.767 baris `Seeders/Data/lab-specimen-detail-types.csv` |

### Bagian B — Tabel kemampuan putaran 14

| ID | Kebutuhan | Pemilik | Bukti (`repo/path#symbol@SHA`) | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-P14-01` | Analis mengisi hasil Patologi Klinik; pengisi tercatat otomatis (`LAB-DEC-134`) | Laboratorium | `backend/Areas/HealthServices/LaboratoryManagement/Controllers/LabExaminationController.cs#SetResult:194@ddeb5ed8`; `Services/LabExaminationService.cs#SetResultAsync:655` mengisi `ResultEnteredByUserId` dari pengguna yang login | `Ready to reuse` | Data dan alurnya siap. **Siapa yang boleh memanggilnya** tidak siap — lihat `CAP-P14-02` | — |
| `CAP-P14-02` | Hanya analis yang mengisi hasil; Petugas Lab dan dokter pemesan tidak (`LAB-DEC-134`) | Platform (hak akses) + Laboratorium | `backend/Services/Security/AccessPermissionService.cs#HasAccessAsync:117-132@ddeb5ed8` mencocokkan `ActionName`; `LabExaminationController.cs:103,125,143,200,300,337,369,414` — delapan endpoint, satu kode `Update`; `contracts/permission-audit-matrix.md` baris 71, 72, 76 dan bagian 10.1 | `Conflict` | Butuh kode aksi terpisah untuk tindakan atas hasil, atau pemeriksaan per orang di service. **`LAB-CONFLICT-012`** | **Tinggi** — dokter pemesan dapat mengirim hasil laboratorium lewat API |
| `CAP-P14-03` | Draft/Final/Reopen per pemeriksaan untuk Patologi Klinik (`LAB-DEC-135`) | Laboratorium | `Services/LabExaminationService.cs#FinalizeMicrobiologyResultAsync:977` — syaratnya hanya `ResultEnteredAt` terisi, **nol pemeriksaan disiplin**; `#ReopenMicrobiologyResultAsync:1024` — alasan teks bebas ≤ 500, `ReopenCount`, `LabTransitionHistory` | `Reuse with adapter` | Logikanya generik, tetapi rutenya bernama `/result/microbiology/finalize` dan `/reopen`. Frontend Patologi Klinik nol tombol Final | Rute bernama disiplin lain membingungkan pemelihara |
| `CAP-P14-04` | Hasil yang sudah Final tidak dapat ditimpa tanpa Reopen (`LAB-DEC-097`, `LAB-DEC-135` butir 4, `LAB-DEC-141` butir 4) | Laboratorium | `Services/LabExaminationService.cs#SetResultAsync:655-760`, `Services/LabMicrobiologyResultService.cs#SetResultAsync:53-100`, dan `LabExaminationService.cs#RecordConsultationAsync:1112-1160` — **nol pemeriksaan `FinalizedAt`**. Pembanding: `Services/LabSpecimenCorrectionService.cs:63-67` (`VAL-109`) dan `VAL-96` milik Patologi Anatomi **menjaganya** | `Repair` | Butuh aturan setara `VAL-96` untuk hasil pemeriksaan | **Tinggi** — angka yang dinyatakan selesai dapat berubah diam-diam, tanpa `ReopenCount` naik |
| `CAP-P14-05` | Label turunan order *Dalam Pemeriksaan*/*Selesai* (`LAB-DEC-135`) | Laboratorium | `Models/LabExamination.cs:197` — komentar menyatakan nol `ValidatedAt`/`ReleasedAt` | `Missing` | Bergantung rilis (`S4`) | — |
| `CAP-P14-06` | Validasi, rilis, antrean validasi, dan *Kembalikan ke analis* (`LAB-DEC-135`, `LAB-DEC-138`) | Laboratorium | Nol `ValidatedAt`, `ReleasedAt`, `ValidatedByUserId` di seluruh `LaboratoryManagement`. Jejaknya dapat menumpang `Models/LabTransitionHistory.cs` dan `Models/LabFieldChangeLog.cs` | `Missing` | Tertahan `DEC-LAB-011` | — |
| `CAP-P14-07` | Daftar alasan terkendali untuk koreksi dan pengembalian (`LAB-DEC-082`, `LAB-DEC-138`) | Laboratorium | Nol `CorrectionReason` di `LaboratoryManagement`. Pola data induk alasan terkendali sudah berdiri: `MstLabRejectionReason` (`Models/LabSpecimen.cs:170`, `LAB-DEC-019`) | `Missing` | Pola `Ready to reuse`; tabelnya belum ada | — |
| `CAP-P14-08` | Konsultasi Patologi Klinik sebagai fakta opsional (`LAB-DEC-141`) | Laboratorium | Kolom `Models/LabExamination.cs:281-294`; `LabExaminationService.cs#RecordConsultationAsync:1112` **nol pemeriksaan disiplin**; rute `PUT /result/microbiology/consultation` | `Reuse with adapter` | Sama dengan `CAP-P14-03`; ditambah penjaga Final dari `CAP-P14-04` | — |
| `CAP-P14-09` | Penunjukan per orang, per jenis kewenangan, per disiplin (`LAB-DEC-142`, `LAB-DEC-143`) | **Human Resource** (kandidat) | `backend/Areas/Corporate/HumanResource/CredentialingManagement/Models/WfpClinicalPrivilege.cs@ddeb5ed8` — `WorkforceProfileId`, `ClinicalPrivilegeCatalogId`, `PrivilegeCode`, `EffectiveStartDate`/`EffectiveEndDate`, `PrivilegeStatus`, `CredentialingDecisionId`; `Controllers/WfpClinicalPrivilegeController.cs` — `grant:475`, `reject:523`, `suspend:559`, `revoke:597`; katalog `MstClinicalPrivilegeCatalog`; **preseden** `Areas/HealthServices/OperatingRoomManagement/Services/OperatingRoomCredentialResolver.cs:15-42`; jembatan `Models/ApplicationUser.cs:16` `WorkforceProfileId` | `Reuse with adapter` | Kode kewenangan Laboratorium per disiplin dan per jenis belum ada di katalog; resolver Kamar Operasi hanya memeriksa status dan tanggal, **bukan kode**. Tabelnya milik Human Resource | Kepemilikan lintas modul; lihat `LAB-CLOSE-015` |
| `CAP-P14-10` | Lapis jabatan untuk calon pemvalidasi (`LAB-DEC-142` butir 1) | Platform | `AccessPermissionService.cs#HasAccessAsync:41-172` — kebijakan per (`DepartmentId`, `PositionId`) | `Ready to reuse` | Siap, **dengan batas granularitas** `CAP-P14-02` | — |
| `CAP-P14-11` | Formulir pelaporan kritis Patologi Klinik: lima isian, waktu kirim WhatsApp terpisah (`LAB-DEC-004`, `LAB-DEC-136`) | Laboratorium | Nol tabel dan endpoint. Penanda kritis Patologi Klinik **sengaja tidak dihitung**: `LabExaminationService.cs#ResolveOutOfNormalRange:942-960`; `DTOs/LabExaminationResultDtos.cs:136-142` | `Missing` | Slice `S5`, tertahan `LAB-P0-004`/`LAB-OPEN-014`. **Alasan di komentar kode sudah basi** — menyebut `LAB-SIGN-001`, yang ditutup 2026-09-17 | Pembaca kode mengira penahannya tanda tangan klinis |
| `CAP-P14-12` | Penanda kritis Mikrobiologi dan keadaan aturan kosong (`LAB-DEC-103`, koreksi PRD 35) | Laboratorium | `Services/LabMicrobiologyResultService.cs:392-396` `CriticalRuleAvailable`; frontend `lab-microbiology-result-form.jsx:124-127` peringatan *"Aturan nilai kritis belum disetel"*, `:436-437` lencana teks **Kritis** | `Ready to reuse` | — | — |
| `CAP-P14-13` | Dokter Konfirmator beserta nomor WhatsApp-nya (`LAB-DEC-136`) | Laboratorium | `Services/LabConfirmingDoctorResolver.cs`; `DTOs/LabConfirmingDoctorDtos.cs:16-64` — `WhatsAppNumber` boleh kosong, `FallbackDoctors`, `FallbackNote`; `GET /{id}/confirming-doctor-options` | `Ready to reuse` | — | — |
| `CAP-P14-14` | Gerbang WhatsApp, pembentuk pesan tanpa data klinis, pembangkit PDF (`LAB-DEC-137`, `LAB-DEC-139`) | **Platform** | `QuilvianSystemBackend.csproj:190` hanya `QRCoder 1.8.0`; nol `IWhatsApp`, `Fonnte`, `Twilio`, `Wablas`, `Qontak`, dan nol pustaka PDF | `Missing` | `LAB-COORD-011` | — |
| `CAP-P14-15` | Penyerahan dokumen final kepada pasien — cetak, unduh, kirim, counter, dan gerbangnya (`LAB-DEC-139`, `LAB-DEC-066`) | Laboratorium | Backend nol `SentToPatient`/`PatientDelivery`/pencetakan hasil. Frontend hanya `lab-order-print-document.jsx` (Nota Lab) dan `lab-label-print-document.jsx` (Label). **Nomor cetak per disiplin sudah berdiri:** `Services/LabReportNumberService.cs:86-150`, `Models/LabOrder.cs:56` `LabReportNumber`, `Models/LabDisciplineSetting.cs` | `Missing` | Nomor cetak `Ready to reuse`; sisanya belum ada | — |
| `CAP-P14-16` | Halaman verifikasi QR publik, token acak per versi dokumen (`LAB-DEC-140`) | Laboratorium + **Platform** | `QRCoder` ada. Endpoint tanpa login hanya lima controller — `AuthController`, `VersionController`, `KioskDeviceController`, `QueueDisplayDeviceController`, dan webhook `InpatientDischargeClearanceController.cs:53` — **nol halaman verifikasi dokumen**. `Services/Security/PermissionRegistryValidator.cs:127` menolak endpoint tanpa `[AccessPermission]`, `[AllowAnonymous]`, atau policy yang disetujui. Versi dokumen koreksi nol | `Missing` | `LAB-COORD-015`; bergantung versi koreksi `S6` | — |
| `CAP-P14-17` | Penanda `L`/`H`/`KRITIS` berhuruf (`LAB-FE-015`) | Laboratorium | Backend `ResolveOutOfNormalRange:942-960` mengembalikan **ya/tidak tanpa arah**; untuk hasil angka `NormalLow`/`NormalHigh` ikut dalam respons (`LabExaminationService.cs:852-853`). Frontend `lab-worklist-view.jsx:327-340` hanya menampilkan teks rentang rujukan — **nol huruf `L`/`H`** | `Extend` | Arah rendah/tinggi dapat diturunkan dari batas yang sudah dikirim, atau backend mengirim arah. `KRITIS` bergantung `CAP-P14-11` | Warna saja tidak terbaca pada cetak hitam-putih |
| `CAP-P14-18` | Isian hasil utama tidak di modal (`LAB-FE-016`) | Laboratorium | Patologi Klinik: `frontend/src/components/view/health-services/laboratory-management/lab-worklists/lab-worklist-view.jsx:253-370@72607a087` — *"Dialog pengisian hasil — slice S4a"* di dalam `ConfirmModal`. Mikrobiologi: `lab-monitoring/microbiology/lab-microbiology-workspace-view.jsx` — halaman penuh, nol modal. Route Laboratorium **nol** `lab-monitoring/clinical-pathology/[slug]` | `Conflict` | **`LAB-CONFLICT-013`** | Nilai yang sedang diketik hilang bila dialog tertutup |
| `CAP-P14-19` | Empat penolakan Mikrobiologi yang ditegaskan ulang (`LAB-DEC-144`) | Laboratorium | Hasil per pemeriksaan: rute `/{id}/result/microbiology`. `Lainnya` ke daftar pantau: `Controllers/LabSpecimenTypeController.cs:118-129` `GET other-usage`, dan `LabSpecimenDetailTypeController.cs:16-18` hanya kepala instalasi yang menaikkan nilai. Analis diturunkan: `DTOs/LabMicrobiologyResultDtos.cs:117-130` `AnalystName`. Subbakteri: `Models/LabOrganism.cs` nol kolom induk | `Ready to reuse` | — | — |
| `CAP-P14-20` | Nomor Transaksi dan Nomor Mutasi pada detail Patologi Klinik (`PRD1-OPEN-01`) | Tidak diketahui | Nol ruas bernama `MutationNumber`/`TransactionNumber` di `Areas/HealthServices`. Kata *mutasi* hanya muncul sebagai **mutasi kamar rawat inap** (`Areas/HealthServices/InPatientManagement/Services/InpBedOccupancyService.cs:992`) | `Unknown` | Butuh jawaban pemilik modul tentang arti keduanya | — |

### Bagian C — Pertentangan yang ditemukan scan ini

#### `LAB-CONFLICT-012` — Satu kode aksi membuka seluruh tindakan atas pemeriksaan

**`LAB-DEC-134` tidak dapat ditegakkan dengan hak akses yang ada.**

Cara kerjanya hari ini: `AccessPermissionService.HasAccessAsync` mencari baris
`SysActionAccess` menurut **nama controller dan nama aksi** (`:117-132`), lalu mencocokkan
kebijakan per departemen dan jabatan (`:171-172`). Nama aksi diambil dari
`[AccessPermission("LabExamination", "Update")]` — dan kedelapan endpoint berikut memakai
nama yang **sama**:

| Endpoint | Tindakan | Siapa yang memang membutuhkannya |
|---|---|---|
| `POST /{id}/cancel` | Membatalkan pemeriksaan | Petugas lab |
| `PUT /{id}/urgency` | Menandai cito | **Dokter pemesan** (`VAL-03`) |
| `PUT /{id}/duplo` | Menandai duplo | Petugas lab |
| `PUT /{id}/result` | **Mengisi hasil Patologi Klinik** | Analis |
| `PUT /{id}/result/microbiology` | **Mengisi hasil Mikrobiologi** | Analis |
| `POST /{id}/result/microbiology/finalize` | Final | Analis |
| `POST /{id}/result/microbiology/reopen` | Reopen | Analis |
| `PUT /{id}/result/microbiology/consultation` | Konsultasi | Analis |

**Contoh akibatnya:**

> dr. Rina, dokter pemesan di poliklinik, perlu menandai Kalium pasiennya sebagai cito. Supaya
> bisa, jabatannya diberi `LabExamination : Update`. Sejak detik itu, satu panggilan
> `PUT /lab-examinations/{id}/result` dari akunnya **diterima** — tidak ada pemeriksaan siapa
> pemanggilnya di `SetResultAsync`. Layar memang tidak menyediakan tombolnya, tetapi layar
> bukan penjaga.

**Yang tidak diketahui scan ini:** apakah data kebijakan di basis data **hari ini** memang
memberi `LabExamination : Update` kepada jabatan dokter pemesan atau Petugas Lab. Itu
membutuhkan akses basis data (lihat `UNK-P14-01`). Pertentangannya tetap nyata pada tingkat
**kontrak**: `LAB-PERM-v1` baris 71 menetapkan cito memakai hak yang sama dengan pengisian
hasil.

**Kesimpulan scan.** Audit tidak memutuskan cara menegakkannya. Diajukan sebagai
`LAB-CLOSE-013`.

#### `LAB-CONFLICT-013` — Isian hasil Patologi Klinik berada di dialog modal

`LAB-DEC-145` butir 3 / `LAB-FE-016` menetapkan isian hasil utama **di halaman**, bukan di
modal. Pada `72607a087`, isian hasil Patologi Klinik adalah dialog `ConfirmModal` pada Daftar
Kerja (`lab-worklist-view.jsx:253-370`), dan **tidak ada** halaman detail hasil Patologi Klinik
per order — padahal PRD `FR-PK-001` meminta detail dibuka per No. Order. Mikrobiologi sudah
sesuai: halaman penuh `lab-monitoring/microbiology/[slug]`.

Keputusan tampilan diambil **sesudah** dialog itu dibangun di bawah `DEV_DISCRETION`
(`LAB-FE-002`), sehingga ini bukan kesalahan pembangunnya. Yang perlu diputuskan: di mana isian
hasil Patologi Klinik tinggal. Diajukan sebagai `LAB-CLOSE-016`.

### Bagian D — Unknown

| ID | Pertanyaan | Kenapa audit tidak dapat menjawab | Pemilik |
|---|---|---|---|
| `UNK-P14-01` | Jabatan mana yang **hari ini** memegang `LabExamination : Update` pada data kebijakan | Butuh membaca `SysAccessPolicies` pada basis data yang dipakai; audit ini tidak menjalankan perintah basis data | Pemilik lingkungan / admin sistem |
| `UNK-P14-02` | Arti dan sumber Nomor Transaksi dan Nomor Mutasi (`CAP-P14-20`) | Tidak ada ruasnya di source; butuh keterangan lapangan | Yoga Aji Pratama (`PRD1-OPEN-01`) |

### Bagian E — Closure question untuk `/grill-me`

Keempatnya **tidak dijawab** oleh audit ini.

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `LAB-CLOSE-013` | **Bagaimana `LAB-DEC-134` ditegakkan, sesudah terbukti satu kode aksi membuka seluruh tindakan atas pemeriksaan?** Pilihan yang terlihat dari source: kode aksi terpisah untuk tindakan atas hasil (isi, Final, Reopen, konsultasi); pemeriksaan per orang di service; atau memindahkan cito ke kode aksi tersendiri. Menuntut amandemen `LAB-PERM-v1` | Yoga Aji Pratama, bersama pemilik hak akses platform | Desain perluasan `S4a`, dan `S4b` yang sudah berdiri |
| `LAB-CLOSE-014` | **Hasil pemeriksaan yang sudah Final ditolak bila disimpan ulang — dikukuhkan sebagai aturan validasi setara `VAL-96`?** Keputusannya sudah tersirat pada `LAB-DEC-097` dan BR-60 butir 3, tetapi kontraknya nol dan kodenya tidak menjaga. Bila dikukuhkan, `S4b` yang sudah dibangun memerlukan perbaikan | Yoga Aji Pratama | Perbaikan `S4b`; desain `LAB-DEC-135` |
| `LAB-CLOSE-015` | **Penunjukan per orang per disiplin disimpan di mana?** Memakai kewenangan klinis Human Resource (`WfpClinicalPrivilege`) — yang sudah punya masa berlaku, grant/suspend/revoke, keputusan kredensial, dan preseden Kamar Operasi — atau daftar milik Laboratorium sendiri. **Pilihan pertama dapat sekaligus menjawab sebagian `DEC-LAB-011`**: siapa yang menetapkan menjadi proses kredensial rumah sakit | Yoga Aji Pratama, pemilik `human-resource`, dan dr. Bima Prasetya, Sp.PK (`DEC-LAB-011`) | Desain `S4`/`S4d`/`S4e` |
| `LAB-CLOSE-016` | **Isian hasil Patologi Klinik tinggal di mana, sesudah `LAB-FE-016` melarang modal?** Halaman detail hasil per order sesuai PRD `FR-PK-001`, atau tetap di Daftar Kerja dalam bentuk yang bukan modal | Yoga Aji Pratama | Frontend perluasan `S4a` |

### Bagian F — Kontrak as-is yang disentuh putaran 14

#### `[Tags("Health Services / Laboratory Management / Lab Examination")]`

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/{id}/result` | Membaca bentuk hasil dan hasil Patologi Klinik yang sudah terisi | `LabExamination : Read` | - | `LabExaminationResultFormResponse` |
| `PUT` | `/{id}/result` | Mengisi hasil Patologi Klinik | `LabExamination : Update` | `LabExaminationResultRequest` | `LabExaminationResultResponse` |
| `GET` | `/{id}/result/microbiology` | Membaca hasil Mikrobiologi beserta isolat, antibiogram, dan penanda kritisnya | `LabExamination : Read` | - | `LabMicrobiologyResultResponse` |
| `PUT` | `/{id}/result/microbiology` | Mengisi hasil Mikrobiologi | `LabExamination : Update` | `LabMicrobiologyResultRequest` | `LabMicrobiologyResultResponse` |
| `POST` | `/{id}/result/microbiology/finalize` | Menyatakan penulisan hasil selesai — **bukan rilis**; nol pemeriksaan disiplin | `LabExamination : Update` | - | `LabExaminationCompletionResponse` |
| `POST` | `/{id}/result/microbiology/reopen` | Membuka kembali penulisan, alasan wajib | `LabExamination : Update` | `LabReopenRequest` | `LabExaminationCompletionResponse` |
| `PUT` | `/{id}/result/microbiology/consultation` | Mencatat siapa mengonsultasikan, kepada siapa, kapan | `LabExamination : Update` | `LabConsultationRequest` | `LabExaminationCompletionResponse` |
| `GET` | `/{id}/confirming-doctor-options` | Pilihan Dokter Konfirmator: DPJP, dokter jaga, atau daftar cadangan | `LabExamination : Read` | - | Pilihan dokter beserta `WhatsAppNumber` |

Kode status yang mungkin muncul: `200` berhasil; `404` pemeriksaan tidak ditemukan; `409`
pemeriksaan sudah batal/gugur, atau sudah Final ketika Final ditekan lagi; `422` isian tidak
lengkap atau tidak sah — misalnya Reopen tanpa alasan, atau waktu konsultasi di masa depan.
**Yang tidak ada:** `409` ketika hasil yang sudah Final disimpan ulang (`CAP-P14-04`).

### Bagian G — Catatan pembukuan

- **Header ketiga kontrak tertinggal dari isinya.** `LAB-PERM-v1` tertulis revision `7`,
  tetapi bagian 10 memuat amandemen Mikrobiologi yang dirujuk kode sebagai *"rev 8 bagian
  10.1"* (`LabExaminationController.cs:290`). `LAB-API-v1` tertulis `r25` padahal `r26` sudah
  disetujui 2026-09-21. `LAB-VAL-v1` tertulis `r8` padahal isinya sudah sampai `r10` dan `VAL-119`. *(Dikoreksi 2026-09-24 saat desain: semula tertulis `VAL-111`, sebab scan hanya membaca tabel keterlacakan `r9`, bukan bagian 12 `r10`.)*
  Audit tidak menyuntingnya — itu wewenang pemilik kontrak.
- **Komentar kode yang menyebut `LAB-SIGN-001` sebagai penahan nilai kritis sudah basi**
  (`DTOs/LabExaminationResultDtos.cs:36,69,140`; `frontend/.../lab-worklist-view.jsx:256,329`).
  `LAB-SIGN-001` ditutup 2026-09-17 (`LAB-DEC-079`); penahan validasi dan rilis kini
  `DEC-LAB-011`, dan penahan nilai kritis `S5`. Kelimanya **komentar**, bukan teks yang tampil
  kepada petugas — tidak berdampak pada perilaku, tetapi menyesatkan pembaca kode.
- Peta ini **tidak** mengaudit ulang bagian di luar permukaan putaran 14. Bagian revision 1-4
  yang tidak disebut di sini **tetap berpotensi basi**.

### Bagian H — Pemicu impact scan berikutnya

Scan ulang wajib sebelum peta ini dipakai bila salah satu terjadi:

1. `S4` validasi dan rilis mulai dibangun — `CAP-P14-05`, `-06`, dan `-17` berubah.
2. `LAB-PERM-v1` diamandemen untuk `LAB-CLOSE-013`.
3. Modul Human Resource mengubah `WfpClinicalPrivilege` atau katalognya, atau `LAB-CLOSE-015`
   memilih kandidat itu.
4. Gerbang WhatsApp atau pembangkit PDF muncul di platform (`LAB-COORD-011`).
5. Commit backend menyentuh `LabExaminationService.cs`, `LabMicrobiologyResultService.cs`, atau
   `AccessPermissionService.cs`.

---

## Impact Scan Revision 4 — 2026-09-21

**Pemicu.** Amendment pass putaran 9 mengambil enam belas keputusan (`LAB-DEC-095`..`LAB-DEC-110`)
di atas peta yang dikunci pada BE `466a7127` + FE `9cd4cd03f`. Wawancara itu sendiri sudah
menandai peta berpotensi basi dan meminta scan ini dijalankan sebelum butir mana pun turun
menjadi task.

**Besar pergeserannya.** Backend **149 commit**, frontend **111 commit**. Area
`Areas/HealthServices/LaboratoryManagement` sendiri bertambah **+9.800 baris pada 55 berkas**
(`git diff --stat 466a7127..981e002c`).

> ### Kesimpulan pendek
>
> **Satu fakta dasar peta revision 1-3 sekarang SALAH TOTAL.** `F5` menyatakan *"frontend belum
> punya modul Laboratorium sama sekali"*. Hari ini frontend punya **17 route** dan **159 berkas**
> Laboratorium, termasuk route `lab-monitoring/microbiology`.
>
> **Satu keputusan putaran 9 berdiri di atas fakta yang salah dan harus dibuka ulang:**
> `LAB-DEC-108` memilih `MstDoctorSchedule` sebagai sumber "dokter yang sedang bertugas".
> Tabel itu **jadwal praktik poliklinik**, bukan daftar dokter jaga. Dibuka sebagai
> `LAB-CONFLICT-010`.
>
> **Satu keputusan justru lebih mudah dari dugaan:** `LAB-DEC-100` membutuhkan satuan baru pada
> `MstMeasurement`, dan tabel itu **punya endpoint tulis lengkap** — tidak mengulang jalan buntu
> `LAB-COORD-006` maupun `MST-POS-WRITE`.
>
> **Empat belas keputusan sisanya terbukti berdiri di atas fakta yang masih benar.**

### Bagian A — Fakta peta lama yang kini basi

| Fakta lama | Keadaan pada `981e002c` / `ebef7ebe5` | Status |
|---|---|---|
| `F5` — frontend nol modul Laboratorium | **17 route** di bawah `src/app/health-services/laboratory-management/`, **159 berkas** `src/**/*lab*`. Route `lab-monitoring/microbiology/page.jsx` memakai `components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-view` | ❌ **STALE — salah total** |
| Revision 3 butir 2 — `LabSpecimen` hanya punya `SpecimenDescription` teks bebas | `Models/LabSpecimen.cs:65` `SpecimenTypeId`, `:74` `SpecimenTypeOtherNote`, `:85` `VolumeAmount`, `:96` `VolumeUnitId`, `:137` `PhysicallyReceivedAt` — seluruhnya sudah dibangun | ❌ **STALE — sudah dikerjakan** |
| `LabOrder` nol kolom nomor order (`LAB-DEC-072`) | `Models/LabOrder.cs:38` `OrderNumber`, dialokasikan `Services/LabOrderNumberService.cs` | ❌ **STALE — sudah dikerjakan** |
| Data induk jenis specimen belum ada (`LAB-DEC-040`) | `Models/LabSpecimenType.cs` berdiri; `Seeders/LabSpecimenTypeSeeder.cs:37-43` mengisi **tepat tujuh nilai** — `BLOOD`, `URINE`, `BODYFLUID`, `SPUTUM`, `PUS`, `TISSUE`, dan `OTHER` bertanda `IsOtherBucket` | ❌ **STALE — sudah dikerjakan persis sesuai keputusan** |

### Bagian B — Verifikasi enam belas keputusan putaran 9

| Keputusan | Yang diandaikan | Keadaan pada `HEAD` | Klasifikasi |
|---|---|---|---|
| `LAB-DEC-095` hasil per pemeriksaan | `LabExamination` menjadi tempat hasil Mikrobiologi | `Models/LabExamination.cs:128-186` punya `ResultNumeric`, `ResultOptionId`, `ResultValueBoundId`, `ResultUnitSnapshot`, `ExaminedAt`, `ResultEnteredAt`, `ResultEnteredByUserId`. Tempatnya ada; **bentuk hasil Mikrobiologi belum** | `Extend` |
| `LAB-DEC-096` Waktu Efektif dari `CollectedAt` | Kolomnya sudah ada | `Models/LabSpecimen.cs:102` `CollectedAt` | `Ready to reuse` |
| `LAB-DEC-096` Waktu Issued dari `FinalizedAt` | Kolomnya sudah ada pada pembawa hasil Mikrobiologi | `FinalizedAt` **hanya ada pada `Models/LabPathologyReport.cs:79`** — itu per **order** milik Patologi Anatomi. `LabExamination` **nol** `FinalizedAt` | `Missing` |
| `LAB-DEC-097` Final ≠ rilis | `FinalizedAt`, `FinalizedByUserId`, dan jejak `Reopen` pada pembawa hasil Mikrobiologi | Polanya sudah terbukti di `LabPathologyReport.cs:79,85,96` (`ReopenCount`), tetapi **nol pada `LabExamination`** | `Missing` — pola `Ready to reuse`, kolomnya belum ada |
| `LAB-DEC-097` rilis tetap `S4d` | `ValidatedAt`/`ReleasedAt` belum dibangun | **Nol kemunculan** `ValidatedAt`, `ReleasedAt`, maupun `ValidatedByUserId` di seluruh `LaboratoryManagement` | `Missing` — sesuai dugaan `LAB-DEC-080` |
| `LAB-DEC-098` tingkat kedua specimen | `LabSpecimenType` satu tingkat dan `LabSpecimen` menunjuk satu jenis | `Models/LabSpecimenType.cs` nol kolom induk; `Models/LabSpecimen.cs:65` `SpecimenTypeId` **tunggal**, bukan koleksi | `Extend` — induknya siap, anak dan relasi banyak belum ada |
| `LAB-DEC-099` isi awal disaring | Dataset 1.767 entri tersedia untuk diperiksa | **Nol kemunculan** dataset itu di repository maupun blueprint | `Unknown` — bertaut `LAB-OPEN-040` |
| `LAB-DEC-100` satuan volume baru | `VolumeUnitId` menunjuk data induk yang dapat ditambah | `Models/LabSpecimen.cs:183` menunjuk `MstMeasurement`; `MasterData/Models/MstMeasurement.cs:40` punya penanda `IsForLaboratory`; `MasterData/Controllers/MeasurementController.cs:301,384,492` menyediakan **POST, PUT, dan DELETE** | `Ready to reuse` — **tidak mengulang `LAB-COORD-006`/`MST-POS-WRITE`** |
| `LAB-DEC-101` baris kepekaan | Tabel isolat dan antibiogram | **Nol kemunculan** `Isolate`, `Antibiogram`, maupun `Susceptibility` di seluruh `LaboratoryManagement` | `Missing` — inilah pekerjaan inti `S4b` |
| `LAB-DEC-101` antibiotik terkendali | `LabAntibiotic` berdiri | `Models/LabAntibiotic.cs`, migration `20260918085707_AddLabMicrobiologyMasterData`, layanan `Services/LabMicrobiologyMasterDataService.cs` (529 baris), controller `Controllers/LabAntibioticController.cs` | `Ready to reuse` |
| `LAB-DEC-102` nol subbakteri | `LabOrganism` cukup menampung spesies sebagai baris | `Models/LabOrganism.cs` punya `OrganismCode`, `OrganismName`, `IsActive` — nol kolom induk, dan memang tidak dibutuhkan | `Ready to reuse` |
| `LAB-DEC-103` data induk aturan kritis | Tabel aturan kritis Mikrobiologi | **Nol tabel.** `Models/LabValueBound.cs` yang ada bersumbu **angka** — batas bawah/atas — dan tidak dapat menampung kombinasi organisme + antibiotik + interpretasi | `Missing` |
| `LAB-DEC-104` kewajiban bergantung isi | Lapis validasi tersedia | `Services/LabExaminationService.cs` (320 baris) berdiri sebagai tempatnya; aturan bersyarat Mikrobiologi belum ada | `Extend` |
| `LAB-DEC-105` Analis diturunkan | `ResultEnteredByUserId` dicatat sistem | `Models/LabExamination.cs:186` | `Ready to reuse` |
| `LAB-DEC-106` `Definitif` sebagai fakta | Kolom siapa/kepada siapa/kapan | **Nol kolom.** `LabExamination` tidak punya satu pun ruas konsultasi | `Missing` |
| `LAB-DEC-107` specimen dapat disunting | Endpoint koreksi ruas specimen | `Controllers/LabSpecimenController.cs` hanya punya `POST by-order` dan **delapan aksi siklus hidup** — `collect`, `receive`, `accept`, `reject`, `request-recollection`, `hold`, `resume`, `cancel`. **Nol `PUT`, nol `PATCH`** | `Missing` |
| `LAB-DEC-107` perubahan berjejak | Jejak nilai lama tersedia | `Models/LabTransitionHistory.cs:40-59` mencatat `Action`, `FromStatus`, `ToStatus`, `ActorUserId`, `OccurredAt` — ia jejak **status**, bukan jejak **nilai ruas**. Nilai lama sebuah kolom tidak punya tempat | `Reuse with adapter` |
| `LAB-DEC-108` sumber dokter bertugas | `MstDoctorSchedule` memuat dokter yang sedang bertugas | **Lihat `LAB-CONFLICT-010` di bawah** | `Conflict` |
| `LAB-DEC-109` nol ruas HL7 | `HL7` nol di backend | `grep -ril "hl7"` atas seluruh `*.cs` dan `*.csproj` → **nol berkas**. Diverifikasi ulang pada `981e002c` | `Ready to reuse` — keputusan cocok dengan keadaan |
| `LAB-DEC-110` template cetak | Pembangkit berkas cetak | Nol pustaka PDF pada `.csproj`; tetap `LAB-COORD-011` | `Missing` |

### Bagian C — Pertentangan yang ditemukan scan ini

#### `LAB-CONFLICT-010` — `MstDoctorSchedule` bukan daftar dokter jaga

**`LAB-DEC-108` memilih tabel yang menjawab pertanyaan berbeda.**

Bukti: `Areas/HealthServices/MasterData/Models/MstDoctorSchedule.cs@981e002c`.

| Ruas | Nilainya | Artinya |
|---|---|---|
| `ClinicId` (baris 31) | **Wajib** | Setiap baris terikat pada satu poliklinik |
| `PracticeDay`, `StartTime`, `EndTime` | Hari dan jam praktik | Jadwal buka praktik, bukan penugasan jaga |
| `MaxPatientQuota`, `MaxAppointmentQuota`, `MaxWalkInQuota` | Kuota pasien | Ini alat pengaturan antrean poliklinik |
| `IsAllowKioskRegistration`, `IsTelemedicineAvailable` | Penanda pendaftaran | Seluruhnya urusan rawat jalan |
| `ScheduleType` | `WeeklyRecurring`, `SpecificDate`, `Temporary` | Nol nilai yang berarti "sedang jaga" |

**Kenapa ini penting dan bukan sekadar kerapian.**

> Hasil kritis paling sering muncul pukul dua pagi. Yang dicari petugas saat itu adalah dokter
> yang **sedang berjaga di bangsal**, bukan dokter yang **membuka praktik di Poli Penyakit
> Dalam setiap Selasa pukul 09.00**. `MstDoctorSchedule` hanya dapat menjawab pertanyaan
> kedua. Memakainya untuk pertanyaan pertama menghasilkan daftar nama yang **tidak ada di
> rumah sakit** pada jam hasil kritis itu keluar.

**Kandidat pengganti yang ditemukan scan ini — dan kenapa belum tentu cocok:**

| Kandidat | Bukti | Kelebihan | Hambatannya |
|---|---|---|---|
| `TrxOnCallAssignment` | `Areas/Corporate/HumanResource/SchedulingManagement/Models/TrxOnCallAssignment.cs` — `StartAt`, `EndAt`, `OnCallRole` (`Primary`), `AssignmentStatus`, `ExpectedResponseMinutes`, `ActivatedAt` | Ini **benar-benar** penugasan jaga bertenggat waktu | Menunjuk `WorkforceProfileId`, **bukan** `DoctorId`. Perlu jembatan dari profil ketenagakerjaan ke identitas dokter, dan tabelnya **milik Human Resource**, bukan Laboratorium |
| `TrxRosterAssignment` | Berkas sekerabat — `ProfessionId`, `SpecializationId`, `ShiftGroupId` | Dapat disaring per profesi/spesialisasi | Bersumbu **perencanaan** roster, bukan "siapa yang sedang jaga menit ini" |

**Kesimpulan scan.** `LAB-DEC-108` **tidak dicabut** oleh dokumen ini — mencabut keputusan bukan
wewenang audit. Yang dinyatakan: **fakta pendukungnya tidak berlaku**, dan keputusan itu perlu
dibuka ulang oleh pemilik modul. Bagian pertamanya — DPJP diambil dari pesanan — **tetap
sahih** dan tidak terdampak.

### Bagian D — Closure question untuk `/grill-me`

Ketiganya **tidak dijawab** oleh audit ini.

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `LAB-CLOSE-010` | **Dari mana daftar "dokter yang sedang bertugas" diambil, sesudah `MstDoctorSchedule` terbukti jadwal praktik poliklinik?** Pilihan yang terlihat dari source: menumpang `TrxOnCallAssignment` milik Human Resource beserta jembatan profil-ke-dokter, atau kembali ke DPJP saja, atau mendirikan penugasan jaga milik Laboratorium sendiri | Yoga Aji Pratama, bersama pemilik `human-resource` bila kandidat pertama dipilih | Kolom Dokter Konfirmator. Membuka ulang `LAB-DEC-108` |
| `LAB-CLOSE-011` | **Jejak perubahan ruas specimen disimpan di mana?** `LabTransitionHistory` mencatat perpindahan **status**, sedangkan `LAB-DEC-107` menuntut nilai lama sebuah **ruas** tetap terbaca. Apakah jejak ruas ditumpangkan ke tabel itu dengan penyesuaian, atau berdiri sendiri | Yoga Aji Pratama | `LAB-DEC-107`. Tidak memblokir penyuntingannya, memblokir bentuk jejaknya |
| `LAB-CLOSE-012` | **Status temuan Mikrobiologi memakai daftar nilai yang mana?** `LabPathologyFindingStatus` yang sudah berdiri berisi `Normal`/`NeedsAttention`/`Critical`, sedangkan BR-56 menetapkan `Normal`/`Positif`/`Negatif` untuk tingkat isolat Mikrobiologi. Dipakai ulang dengan penyesuaian, atau daftar tersendiri | Yoga Aji Pratama + `DR-LAB-002` | Bentuk isolat pada `S4b` |

### Bagian E — Catatan pembukuan

- `LabResultForm` pada `Enums/LaboratoryEnums.cs:222` hanya mengenal **dua** bentuk, `Numeric`
  dan `Choice`, sedangkan BR-23 menetapkan **empat**. Patologi Anatomi menyelesaikannya dengan
  **tabel tersendiri** (`LabPathologyReport`), bukan dengan menambah nilai enum. Mikrobiologi
  kemungkinan mengikuti pola yang sama; itu keputusan arsitektur, bukan temuan audit.
- `LabDiscipline` pada baris 15 sudah memuat `Microbiology = 3`, sehingga penyaringan per
  disiplin **sudah berdiri** dan tidak perlu dibangun ulang.
- Peta ini **tidak** mengaudit ulang bagian di luar permukaan putaran 9. Bagian revision 1-3
  yang tidak disebut di sini **tetap berpotensi basi** mengingat besar pergeserannya.

---

## Impact Scan Revision 3 — 2026-09-14

**Pemicu.** `LAB-OPEN-022` dan `LAB-OPEN-023`, dibuka Amendment Pass putaran 2 pada decision log
revision 23. Peta ini dikunci pada BE `c87d9c0` + FE `688daff90`; `HEAD` sudah bergeser jauh.

**Besar pergeserannya.** Backend **298 commit**, frontend **155 commit**. Ini bukan pergeseran
kecil seperti revision 2, dan hasilnya **tidak** seperti revision 2 yang menemukan nol
perubahan.

> **Kesimpulan pendek.** Sembilan keputusan `LAB-DEC-037` sampai `LAB-DEC-045` diperiksa
> terhadap source pada `HEAD`. **Tujuh terbukti berdiri di atas fakta yang masih benar.**
> **Satu ternyata sudah dikerjakan kode dan bukan aturan baru** (`LAB-DEC-039`). **Satu berdiri
> di atas fakta yang salah dan harus dibuka ulang** (`LAB-DEC-044`).

### Verifikasi tujuh fakta dasar amendment

| # | Klaim yang dipakai amendment | Keadaan pada `HEAD` | Hasil |
|---:|---|---|---|
| 1 | `LabExamination` tidak punya kolom Qty, hanya `IsDuplo` | `Models/LabExamination.cs:99` punya `IsDuplo`; tidak ada `Qty`/`Quantity` di model maupun `DTOs/LabExaminationDtos.cs` | ✅ **Benar** |
| 2 | `LabSpecimen` hanya punya `SpecimenDescription` teks bebas | `Models/LabSpecimen.cs:45` `SpecimenDescription`; tidak ada `SpecimenType` maupun `Volume` di model maupun `DTOs/LabSpecimenDtos.cs` | ✅ **Benar** |
| 3 | `ReceivedAt` diisi server, tidak ada waktu penerimaan fisik terpisah | `Models/LabSpecimen.cs:55` `ReceivedAt` + `ReceivedByUserId`; tidak ada kolom waktu fisik kedua | ✅ **Benar** |
| 4 | `MstReferralInstitution`/`MstReferralDoctor` belum punya status menunggu persetujuan | Keduanya **sudah ada**; hanya punya `IsActive`. Tidak ada `ApprovalStatus`, `IsApproved`, maupun `ProposedBy` | ✅ **Benar**, dengan temuan tambahan di bawah |
| 5 | Belum ada endpoint Billing yang menjawab metode pembayaran per kunjungan | **Fakta jauh berbeda dari dugaan** — lihat `CONF-02` | ❌ **Salah** |
| 6 | `AC-20` mengunci daftar pemeriksaan pada `Collected` | Kode mengunci pada `Accepted or Rejected`, bukan `Collected` — lihat di bawah | ⚠️ **Sudah benar, tapi bukan aturan baru** |
| 7 | Frontend punya tiga layar lab yang akan berdampingan dengan menu baru | Seluruh modul Laboratorium frontend **dibangun dari nol** sejak `688daff90`: 3.751 baris pada 31 berkas | ✅ **Benar**, dan `F5` kini **usang total** |

### Temuan 6 — `LAB-DEC-039` bukan aturan baru, melainkan pembetulan catatan

**Bukti.** `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs:120-127`
pada `466a7127`:

```csharp
// VAL-18. Wadah yang sudah diputuskan tidak boleh bertambah isinya: kelayakan
// tagihnya sudah terbit, dan menambah pemeriksaan sesudahnya berarti menagihkan
// sesuatu yang tidak pernah ikut dinilai layak.
if (specimen.SpecimenStatus is LabSpecimenStatus.Accepted or LabSpecimenStatus.Rejected)
```

Kode **sudah** mengunci pada penetapan kelayakan, bukan pada `Collected`. Alasan yang ditulis di
comment-nya sama persis dengan alasan yang dipakai `LAB-DEC-039`. Tidak ada satu pun rujukan
`Collected` di `LabOrderService.cs` maupun `LabExaminationService.cs`.

**Artinya.** `AC-20` sudah tidak sesuai kode **sejak sebelum** amendment ini. `LAB-DEC-039`
tidak mengubah perilaku apa pun — ia menyamakan catatan dengan kenyataan yang sudah berjalan,
dan memberi `VAL-18` dasar keputusannya. Status: **`Ready to reuse`**, bukan `Extend`.

### Temuan 4 — data induk perujuk ada, tetapi tidak ada cara mengisinya

| Yang diperiksa | Keadaan pada `HEAD` |
|---|---|
| `MstReferralInstitution` | Ada — `Areas/HealthServices/MasterData/Models/MstReferralInstitution.cs`, terdaftar `ApplicationDbContext.cs:626`, tabel `MstReferralInstitution` |
| `MstReferralDoctor` | Ada — tertaut ke instansinya lewat `ReferralInstitutionId` |
| Kunjungan menunjuk ke sana | Ada — `RegPatientEncounter.cs:223` `ReferralInstitution` |
| Endpoint tulis | **Tidak ada satu pun.** `ReferralInstitutionController.cs` hanya punya `GET /options` |
| Service tulis | **Tidak ada.** `ReferralMasterDataService.cs` hanya punya `GetInstitutionOptionsAsync` dan `GetDoctorOptionsAsync` |
| Pengisi daftar saat ini | `Areas/HealthServices/LaboratoryManagement/Seeders/LabDummyDataSeeder.cs:498,513` |

**Yang perlu disadari.** `VAL-43` menyuruh petugas *"hubungi bagian data induk untuk
menambahkannya"* — padahal **bagian data induk pun tidak punya layarnya**. Satu-satunya yang
mengisi tabel itu hari ini adalah seeder data contoh, dan seeder itu **berada di folder
Laboratorium**, bukan Master Data.

`LAB-DEC-043` karena itu **lebih besar dari yang diperkirakan**: yang kurang bukan sekadar
status menunggu persetujuan, melainkan seluruh kemampuan pengelolaan data induknya. Status:
**`Missing`**, bukan `Extend`. `LAB-COORD-006` perlu menyebutkan ini apa adanya.

Catatan batas: seeder data induk global yang tinggal di folder Laboratorium adalah utang teknis
terhadap `AC-49`. Dicatat, tidak diperbaiki — audit ini read-only.

### Rangkuman status kemampuan yang terdampak

| Kemampuan | Status | Bukti |
|---|---|---|
| Qty pada baris pemeriksaan (`LAB-DEC-038`) | `Missing` | `Models/LabExamination.cs@466a7127` — tidak ada kolomnya |
| Jenis specimen terstruktur (`LAB-DEC-040`) | `Missing` | `Models/LabSpecimen.cs@466a7127` — hanya `SpecimenDescription` |
| Volume specimen (`LAB-DEC-041`) | `Missing` | `Models/LabSpecimen.cs@466a7127` — tidak ada kolomnya |
| Waktu penerimaan fisik (`LAB-DEC-042`) | `Extend` | `Models/LabSpecimen.cs:55@466a7127` — `ReceivedAt` ada, kolom kedua belum |
| Titik kunci pada kelayakan (`LAB-DEC-039`) | `Ready to reuse` | `Services/LabExaminationService.cs:123@466a7127` — sudah berjalan sebagai `VAL-18` |
| Data induk instansi perujuk (`LAB-DEC-043`) | `Missing` | `Controllers/ReferralInstitutionController.cs@466a7127` — hanya `GET /options` |
| Metode pembayaran per kunjungan (`LAB-DEC-044`) | `Conflict` | Lihat `CONF-02` |
| Menu baru berdampingan layar lama (`LAB-DEC-045`) | `Ready to reuse` | 31 berkas frontend lab pada `9cd4cd03f` |

### Perubahan penamaan yang membuat rujukan lama tidak lagi ditemukan

| Rujukan pada peta revision 1-2 dan decision log | Nama pada `466a7127` |
|---|---|
| `TrxPatientEncounter` | **`RegPatientEncounter`** |
| `TrxPatientEncounterGuarantor` | **`RegPatientEncounterGuarantor`** |
| `TrxLabSpecimen` | `LabSpecimen` |
| `TrxLabTransitionHistory` | `LabTransitionHistory` |

`BR-28` dan `BR-31` pada decision log masih menulis `TrxPatientEncounter@c87d9c0`. Buktinya
tetap sahih, tetapi **nama simbolnya sudah berubah** dan pencarian dengan nama lama akan
mengembalikan nol hasil.

### `F5` dicabut — frontend Laboratorium sudah berdiri penuh

Peta revision 1 mencatat *"Frontend belum punya modul Laboratorium sama sekali"* pada
`c79bb6ee4`. Pada `9cd4cd03f` yang berdiri:

| Route | Berkas |
|---|---|
| `laboratory-management/overview` | `laboratory-overview-view.jsx` |
| `laboratory-management/lab-orders` + `create` + `[slug]` + `[slug]/specimens` | `lab-order-list-view.jsx`, `lab-order-form-view.jsx`, `lab-order-detail-view.jsx`, `lab-specimen-workspace-view.jsx` |
| `laboratory-management/lab-patient-registrations` + `walk-in` + `external-referral` | `lab-patient-search-view.jsx`, `lab-patient-registration-form-view.jsx` |
| `laboratory-management/lab-worklists` + `cito-overdue` | `lab-worklist-view.jsx` |
| `laboratory-management/lab-monitoring/{clinical-pathology,anatomic-pathology,microbiology}` | `lab-monitoring-view.jsx` |
| `laboratory-management/lab-tariffs` | `lab-tariff-view.jsx` |

**Tidak ada route `lab-specimens` tersendiri.** `lab-specimen-workspace-view.jsx` hanya dipakai
`lab-orders/[slug]/specimens/page.jsx` — menguatkan dasar `LAB-DEC-045`, karena hari ini
penanganan wadah memang hanya dapat dicapai lewat sebuah pesanan yang sudah ada.

### Pembukuan manifest — menutup `LAB-OPEN-023`

Hash ulang dengan metode manifest (`tr -d '\r' | sha256sum`) pada 2026-09-14:

| Berkas | Hash manifest | Hash sekarang | Hasil |
|---|---|---|---|
| `00-interview-decisions.md` | `6504b18a…` | `37424863bd618ecac785136e8835ad5bbc5da4e5addf26e5f2785b2057c9df6b` | ❌ Berubah — revision 23 |
| `01-existing-capability-map.md` | `703a8dff…` | `703a8dffe23971ecc09f416a516e4d83e26cd834cae277a7875fab8c484f6117` | ✅ Sama (sebelum revision 3 ini ditulis) |
| `02-requirement-completeness-assessment.md` | `3de86c82…` | `3de86c8242a313a5a864a1eaa1cfffdb21149658789f01095d0ec847a9c072d1` | ✅ Sama |
| `03-domain-architecture.md` | `3279c0ef…` | `3279c0ef2309b52feab77d870f782f4ce02134b2457fa46bfd09d868d98493de` | ✅ Sama |

`LAB-OPEN-023` karena itu **lebih sempit** dari dugaan: hanya baris `decisions`, hash decision
log, hash capability map, dan kedua `*_commit_sha` pada manifest yang perlu diperbarui. Dua
masukan lain tidak tersentuh.

---

## Impact Scan Revision 2 — 2026-09-02

`blueprint-manifest.md` menandai peta ini `STALE` pada `CAP-11` dan bagian utang teknis, dan
mensyaratkan impact scan ulang sebelum peta dipakai menyusun roadmap. Scan itu dijalankan
2026-09-02. **Hasilnya: tidak ada satu status kemampuan pun yang berubah.** Penanda `STALE`
dicabut.

### Yang diperiksa dan hasilnya

| Yang diperiksa | Klaim revision 1 | Keadaan pada `HEAD` | Hasil |
|---|---|---|---|
| `CAP-11` — berkas producer | `Areas/HealthServices/ClinicalManagement/Services/ClinicalMilestoneFactProducer.cs` | Ada di path yang sama | ✅ Tetap |
| `CAP-11` — nilai enum | `ClinicalMilestoneKind` bernilai `ChargeEligibility` dan `ClinicalCancellation` | `ChargeEligibility = 1`, `ClinicalCancellation = 2` pada `Enums/ClinicalMilestoneFactEnums.cs:11-18` | ✅ Tetap |
| `CAP-11` — pemanggilan dari Lab | Dipanggil dari `LabSpecimenService` | `LabSpecimenService.cs:193` dan `LabOrderService.cs:355` | ✅ Tetap |
| Utang teknis — configuration di `Areas/` | `LaboratoryManagementConfigurations.cs` sudah dihapus | Tidak ditemukan di seluruh repository | ✅ Benar |
| Utang teknis — tiga configuration pindah | Berada di `Repositories/Configurations/HealthServices/LaboratoryManagement/` | Ada tiga: `MstLabRejectionReasonConfiguration.cs`, `TrxLabSpecimenConfiguration.cs`, `TrxLabTransitionHistoryConfiguration.cs` | ✅ Benar |
| Utang teknis — `LabOrderConfiguration.cs` masih longgar | Masih langsung di bawah `HealthServices/` | Benar, masih di sana | ⚠️ Tetap terbuka |
| Frontend SHA | `688daff90` | `HEAD` frontend memang `688daff90` | ✅ Tidak bergeser |

**Kenapa penggantian nama `TrxClinicalMilestoneFact` → `CliClinicalMilestoneFact` tidak
membatalkan `CAP-11`.** Migration `RenameClinicalMilestoneFactToCliPrefix` mengubah nama
**model dan tabelnya**. Bukti yang dikutip `CAP-11` seluruhnya menunjuk **service, enum, dan
method** — `ClinicalMilestoneFactProducer`, `ClinicalMilestoneKind`, `EmitChargeEligibilityAsync`,
`EmitClinicalCancellationAsync` — dan tidak satu pun dari nama itu ikut berubah. Karena itu
statusnya tetap `Ready to reuse`.

### Verifikasi silang atas kemampuan berisiko tinggi

Sekalian diperiksa ulang kemampuan yang paling menentukan besarnya pekerjaan roadmap:

| Kemampuan | Status revision 1 | Bukti pada `HEAD` | Hasil |
|---|---|---|---|
| `CAP-03` hasil pemeriksaan | `Missing` | `Areas/HealthServices/LaboratoryManagement/` hanya berisi 11 berkas: controller/DTO/service untuk LabOrder dan LabSpecimen, `LaboratoryEnums.cs`, dan empat model. Tidak ada model, service, maupun controller hasil | ✅ Tetap `Missing` |
| `CAP-07` batas nilai | `Missing` | Tidak ada model batas nilai di folder tersebut | ✅ Tetap `Missing` |
| `CAP-05` alasan penolakan | `Reuse with adapter` | `LabSpecimenController.cs:46` hanya `[HttpGet("rejection-reasons")]`. Tidak ada `HttpPost`, `HttpPut`, maupun `HttpDelete` untuk data induk ini | ✅ Tetap |
| `CAP-18` pemberitahuan | `Missing` | Tidak ada berkas `*Notification*.cs` dan tidak ada `DbSet<...Notification...>` di seluruh repository. Dua kecocokan teks yang muncul hanyalah komentar pada `MstWorkflowStep.cs:29` dan konstanta jenis langkah `WorkflowValueConstants.cs:53` — bukan kemampuan pemberitahuan | ✅ Tetap `Missing` |
| `CAP-21` frontend Laboratorium | `Missing` | Pencarian `laboratory-management`, `labOrder`, `labSpecimen`, `lab-order` pada `QuilvianSystemFrontendDev/src@688daff90` tetap nihil | ✅ Tetap `Missing` |
| `CAP-01` kesegeraan | `Extend` | `LabOrder.cs` tidak memuat `Urgency`, `Cito`, `Priority`, maupun `IsUrgent` | ✅ Tetap `Extend` |
| `CAP-02` migration sampel | `Ready to reuse` | `Migrations/20260815103436_initializeLabOrder.cs` dan `20260824091610_AddLaboratorySpecimenLifecycle.cs` ada | ✅ Tetap |
| `CAP-13`, `CAP-14`, `CAP-19` | `Ready to reuse` / `Reuse with adapter` | `Attributes/AccessPermissionAttribute.cs`, `Filters/AccessPermissionFilter.cs`, `Services/Security/AccessPermissionService.cs`, `Seeders/AccessMenuSeeder.cs`, dan `Hubs/QueueHub.cs` seluruhnya ada | ✅ Tetap |

### Dua koreksi faktual yang ditemukan scan ini

**Koreksi 1 — jumlah pengujian keliru satu.** `CAP-24` menyebut
`LaboratorySpecimenLifecycleTests.cs` berisi **19** pengujian. Hitungan sebenarnya pada `HEAD`
adalah **18** — 18 atribut `[Fact]`, nol `[Theory]`. Berkas itu memuat 19 method publik, satu
di antaranya method bantu, bukan pengujian. `LaboratoryAuthorityTests.cs` benar berisi 12.

Jadi total pengujian Laboratorium adalah **30, bukan 31**. Angka 31 juga dikutip
`approval-requests/2026-09-01-permintaan-koordinasi-lintas-modul.md` bagian 3.3 dan perlu ikut
diperbaiki. Koreksi ini tidak mengubah status `CAP-24` yang tetap `Ready to reuse`.

**Koreksi 2 — tanggal audit tidak mungkin benar.** Revision 1 menyatakan audit dijalankan
2026-09-01 pada backend `c87d9c0`. Menurut reflog, commit `c87d9c0` **baru dibuat 2026-09-02
pukul 08:51:14** oleh `pull --tags origin yoga`; sebelum itu `HEAD` berada di `c0b8549`.

| Fakta | Nilai |
|---|---|
| `c87d9c0` dibuat | 2026-09-02 08:51:14 +0700, hasil merge dari pull |
| `HEAD` sebelumnya | `c0b8549`, 2026-09-02 08:51:05 |
| Artefak blueprint terakhir ditulis | 2026-09-02 08:54–08:55 |

Karena artefaknya ditulis **setelah** commit itu ada, seluruh jangkar bukti `@c87d9c0`
**tetap sahih**. Yang keliru hanya label tanggalnya. Tidak ada bukti yang perlu dicabut, tetapi
tanggal audit pada revision 1 sebaiknya dibaca sebagai 2026-09-02.

Hal yang sama menutup pertanyaan pada `approval-requests/...` bagian 3.2: pernyataan "checkout
lokal 7 commit tertinggal" memang benar sebelum pukul 08:48, dan sudah tidak berlaku sesudahnya.

---

## Peringatan: SHA frontend sudah berubah

Decision log revision 7 mencatat frontend SHA `c79bb6ee4`. Saat audit ini dijalankan, frontend
sudah berada di `688daff90`.

| Repository | SHA di decision log | SHA saat audit | Keterangan |
|---|---|---|---|
| `NewQuilvianSystemBackend` | `c87d9c0` | `c87d9c0` | Sama, tidak ada pergeseran |
| `QuilvianSystemFrontendDev` | `c79bb6ee4` | `688daff90` | **Berubah** |

Audit ini memakai SHA terkini. Temuan pokok frontend tidak berubah: pada kedua SHA, modul
Laboratorium sama-sama **tidak ada sama sekali**. Jadi pergeseran ini tidak membatalkan
keputusan mana pun, tetapi angka SHA di decision log perlu diperbarui saat revisi berikutnya.

---

## Batas Audit

### Yang diaudit

Kemampuan yang dibutuhkan Rilis 1 menurut `LAB-DEC-001` sampai `LAB-DEC-014`, dikelompokkan
menjadi sepuluh klaster:

| Klaster | Yang dicari |
|---|---|
| Order/Result | Pesanan lab, sampel, hasil pemeriksaan |
| Identity/Master Owner | Katalog pemeriksaan, batas nilai, alasan penolakan |
| Episode/Transaction Owner | Kunjungan pasien dari Rawat Jalan, Rawat Inap, dan IGD |
| Actor/Workforce | Identitas petugas yang melakukan tindakan |
| Workflow/Status | Perpindahan status, riwayat, konkurensi |
| Documentation/Record | Penyajian dan penyimpanan hasil |
| Financial | Pengiriman fakta kelayakan tagih ke Billing |
| Authorization/Audit | Permission per aksi, jejak audit |
| External Integration | Pemberitahuan kepada dokter |
| Frontend consumer | Route, menu, layar, state, API service |

### Yang tidak diaudit

Mikrobiologi, Patologi Anatomi, Bank Darah, stok reagen, dan Radiologi — seluruhnya berada di
luar scope menurut `LAB-DEC-002` dan `LAB-DEC-014`.

---

## Ringkasan Hasil

| Status | Jumlah | Arti singkat |
|---|---:|---|
| `Ready to reuse` | 11 | Sudah ada, terbukti jalan, bisa langsung dipakai |
| `Reuse with adapter` | 3 | Sudah ada, tetapi perlu penyesuaian kecil |
| `Extend` | 1 | Sudah ada, tetapi perlu tambahan kolom atau perilaku |
| `Missing` | 6 | Belum ada sama sekali |
| `Conflict` | 1 | Ada pertentangan antara kode dan keputusan terkunci |
| `Unknown` | 2 | Belum bisa dipastikan tanpa keputusan manusia |

**Kesimpulan singkat:** separuh perjalanan Laboratorium sudah dibangun dan terbukti dengan
pengujian, yaitu dari pesanan sampai sampel dinyatakan layak beserta pengiriman fakta tagihan.
Yang belum ada adalah **seluruh bagian hasil pemeriksaan**, **pemberitahuan kepada dokter**,
dan **seluruh tampilan frontend**.

---

## Tabel Kemampuan

Format bukti: `repository/path#simbol@SHA`.

### Klaster Order dan Result

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-01` | Pesanan laboratorium beserta siklus hidupnya | Laboratorium | `NewQuilvianSystemBackend/Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs#LabOrder@c87d9c0`; `Services/LabOrderService.cs@c87d9c0`; `Controllers/LabOrderController.cs@c87d9c0`; migration `Migrations/20260815103436_initializeLabOrder.cs@c87d9c0` | `Extend` | Tidak ada kolom tingkat kesegeraan. `LAB-DEC-013` mewajibkan penanda cito dan batas waktunya | Sedang. Penambahan kolom memerlukan migration baru pada tabel yang sudah berisi data |
| `CAP-02` | Siklus hidup sampel: rencana, ambil, terima, layak/tolak, ambil ulang | Laboratorium | `Models/TrxLabSpecimen.cs#TrxLabSpecimen@c87d9c0`; `Services/LabSpecimenService.cs@c87d9c0`; `Controllers/LabSpecimenController.cs@c87d9c0`; migration `Migrations/20260824091610_AddLaboratorySpecimenLifecycle.cs@c87d9c0` | `Ready to reuse` | Tidak ada | Rendah. Sudah lengkap dan teruji |
| `CAP-03` | Hasil pemeriksaan: isi nilai, verifikasi, validasi, rilis, koreksi | Laboratorium | Tidak ditemukan model, service, controller, enum, maupun migration mana pun yang menyimpan nilai hasil pada `Areas/HealthServices/LaboratoryManagement/@c87d9c0` | `Missing` | Seluruhnya harus dibangun. Ini inti Rilis 1 menurut `LAB-DEC-001` | Tinggi. Bagian terbesar pekerjaan Rilis 1 |
| `CAP-04` | Riwayat perpindahan status yang tidak bisa diubah | Laboratorium | `Models/TrxLabTransitionHistory.cs#TrxLabTransitionHistory@c87d9c0` — memuat `Scope`, `Action`, `FromStatus`, `ToStatus`, `ReasonCode`, `ReasonNote`, `ActorUserId`, `OccurredAt`, `CorrelationId` | `Ready to reuse` | Tidak ada. `LabTransitionScope` cukup ditambah nilai baru untuk hasil bila diperlukan | Rendah. Sudah memenuhi seluruh isian yang diminta `LAB-INH-013` |

**Penjelasan `CAP-01` untuk pembaca non-teknis.** Pesanan lab sudah bisa dibuat, ditahan,
dilanjutkan, dan dibatalkan. Yang belum ada hanyalah cara menandai sebuah pesanan sebagai
"cito" alias segera. Karena `LAB-DEC-013` mewajibkan penandaan itu, tabel pesanan perlu
ditambah kolom, dan itulah sebabnya statusnya `Extend` dan bukan `Ready to reuse`.

### Klaster Identity dan Master Owner

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-05` | Daftar alasan penolakan sampel yang terkendali | Laboratorium | `Models/MstLabRejectionReason.cs#MstLabRejectionReason@c87d9c0` — punya `ReasonCode`, `IsInternalHospitalError`, `RequiresNote`; dibaca lewat `Controllers/LabSpecimenController.cs#GetRejectionReasons@c87d9c0` | `Reuse with adapter` | Hanya tersedia endpoint baca. **Tidak ada** endpoint tambah, ubah, atau nonaktifkan, dan tidak ditemukan seeder yang mengisinya | Sedang. Bila tabel kosong di lingkungan baru, petugas tidak bisa menolak sampel sama sekali |
| `CAP-06` | Katalog jenis pemeriksaan laboratorium | `master-data` | `Areas/HealthServices/MasterData/Models/MstProcedure.cs#IsLaboratory@c87d9c0`; dipakai sebagai komponen pemeriksaan di `TrxLabSpecimen.ProcedureId@c87d9c0` | `Reuse with adapter` | Berfungsi sebagai katalog, tetapi tidak punya satuan hasil, jenis sampel, wadah, volume minimal, maupun metode. `LAB-DEC-001` memang menunda sisa katalog ke Rilis 2 | Rendah untuk Rilis 1, karena penundaannya sudah disetujui |
| `CAP-07` | Tabel batas nilai: satuan, batas normal, batas kritis, batas waktu cito | Laboratorium | Tidak ditemukan kolom maupun tabel penyimpan batas nilai di seluruh `Areas/@c87d9c0` | `Missing` | Seluruhnya harus dibangun. Diwajibkan `LAB-DEC-006` dan `LAB-DEC-013` | Tinggi. Tanpa ini, `LAB-DEC-004` tidak bisa dijalankan — sistem tidak akan tahu sebuah angka itu kritis |

### Klaster Episode dan Identitas Pasien

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-08` | Kunjungan pasien dari Rawat Jalan, Rawat Inap, dan IGD | `registration-management` | `Areas/HealthServices/RegistrationManagement/Models/TrxPatientEncounter.cs#EncounterType@c87d9c0`; `Enums/EncounterType.cs@c87d9c0` bernilai `Outpatient = 1`, `Emergency = 2`, `Inpatient = 3`, `MedicalCheckup = 4`, `Telemedicine = 5`. `LabOrder.EncounterId` menunjuk ke entity ini | `Ready to reuse` | Tidak ada | Rendah. `LAB-DEC-009` sudah terpenuhi di tingkat data tanpa perubahan apa pun |
| `CAP-09` | Identitas pasien dan dokter | `master-data` / `patient-management` | Diakses lewat `TrxPatientEncounter.PatientId` dan `TrxPatientEncounter.DoctorId@c87d9c0` | `Ready to reuse` | Tidak ada. Laboratorium cukup menempel pada kunjungan | Rendah |
| `CAP-10` | Tarif pemeriksaan beserta salinannya | `master-data` / `billing-kasir` | `Services/LabSpecimenService.cs#ResolveTariffAsync@c87d9c0`; salinan disimpan pada `TrxLabSpecimen.TariffId`, `TariffCodeSnapshot`, `UnitPriceSnapshot@c87d9c0` | `Ready to reuse` | Tidak ada | Rendah. Pola salinan tarif sudah benar: harga saat itu ikut tersimpan sehingga tidak berubah bila tarif induk diubah kemudian |

**Contoh kenapa `CAP-08` penting.** `LAB-DEC-009` memutuskan Laboratorium melayani ketiga unit
sekaligus. Sering kali keputusan seperti ini mahal karena data kunjungan tiap unit terpisah.
Di sini ternyata tidak: satu tabel `TrxPatientEncounter` sudah menampung ketiganya lewat kolom
`EncounterType`. Jadi keputusan itu bisa dijalankan tanpa tambahan pekerjaan data.

### Klaster Financial — batas kewenangan

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-11` | Pengiriman fakta kelayakan tagih dan pembatalan klinis ke Billing | `billing-kasir` (penerima), Laboratorium (pengirim) | `Areas/HealthServices/ClinicalManagement/Services/ClinicalMilestoneFactProducer.cs@c87d9c0`; dipanggil dari `LabSpecimenService.cs#EmitChargeEligibilityAsync` dan `#EmitClinicalCancellationAsync@c87d9c0`; jenis fakta di `Enums/ClinicalMilestoneFactEnums.cs#ClinicalMilestoneKind@c87d9c0` bernilai `ChargeEligibility` dan `ClinicalCancellation` | `Ready to reuse` | Tidak ada | Rendah. Sudah terpasang, terhubung, dan teruji |
| `CAP-12` | Laboratorium tidak boleh punya kolom atau method finansial | Laboratorium | Diuji otomatis oleh `Tests/QuilvianSystemBackend.BillingTests/Laboratory/LaboratoryAuthorityTests.cs#ModelLaboratorium_TidakMemilikiPropertiFinansialApaPun@c87d9c0` dan `#ServiceLaboratorium_TidakMemilikiMethodKewenanganFinansial@c87d9c0` | `Ready to reuse` | Tidak ada | Rendah. `AC-13` sudah dijaga pengujian otomatis, bukan sekadar niat |

**Penjelasan `CAP-11` dengan contoh.** Saat petugas menyatakan sampel layak periksa, sistem
otomatis mengirim satu "fakta" ke Billing yang berbunyi kira-kira: pemeriksaan ini sudah sah
untuk ditagihkan, kodenya sekian, harga saat itu sekian. Billing yang memutuskan apa yang
terjadi dengan uangnya. Laboratorium tidak pernah menyentuh angka tagihan. Mekanisme ini sudah
berjalan, jadi `AC-12` tidak perlu dibangun ulang.

### Klaster Authorization dan Audit

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-13` | Kewenangan berbeda untuk tiap tindakan lab | Platform | `Attributes/AccessPermissionAttribute.cs@c87d9c0`; `Filters/AccessPermissionFilter.cs@c87d9c0`; `Services/Security/AccessPermissionService.cs#HasAccessAsync@c87d9c0`. Lab memakai `[AccessPermission("LabSpecimen","Collect")]`, `("LabSpecimen","Receive")`, `("LabSpecimen","Accept")`, dan seterusnya pada `Controllers/LabSpecimenController.cs@c87d9c0` | `Ready to reuse` | Tidak ada | Rendah |
| `CAP-14` | Pendaftaran otomatis permission ke basis data | Platform | `Seeders/AccessMenuSeeder.cs@c87d9c0`, dijalankan saat aplikasi mulai lewat `Program.cs:974@c87d9c0`. Controller lab sudah membawa `[AccessController(...)]` dan `[AccessAction(...)]` sehingga ikut terdaftar sendiri | `Ready to reuse` | Tidak ada | Rendah. Permission untuk endpoint hasil yang baru akan terdaftar otomatis asalkan atributnya dipasang |
| `CAP-15` | Identitas petugas pelaku tindakan | Platform | `Services/LabSpecimenService.cs#GetCurrentUserId@c87d9c0` lewat `IHttpContextAccessor`; tersimpan pada `TrxLabSpecimen.CollectedByUserId`, `ReceivedByUserId`, `DecidedByUserId@c87d9c0` | `Ready to reuse` | Tidak ada | Rendah |
| `CAP-16` | Penegakan prinsip empat mata: pengisi hasil tidak boleh memvalidasi hasil yang sama | Laboratorium | Tidak ditemukan. Sistem permission bekerja per aksi, **bukan** per orang pada satu baris data. `AccessPermissionService.HasAccessAsync@c87d9c0` hanya menjawab "boleh atau tidak", tidak pernah membandingkan pelaku sebelumnya | `Missing` | Harus dibangun sebagai aturan di dalam service hasil, bukan lewat permission | **Tinggi.** Ini invariant keselamatan `LAB-DEC-003`. Bila keliru dianggap bisa ditutup permission, `AC-01` tidak akan terpenuhi |
| `CAP-17` | Perlindungan dua petugas bertindak bersamaan | Laboratorium | `LabOrder.Version` dan `TrxLabSpecimen.Version@c87d9c0`; diuji oleh `LaboratorySpecimenLifecycleTests.cs#DuaPetugasMenetapkanLayakBersamaan_SalahSatuDitolak@c87d9c0` | `Ready to reuse` | Tidak ada. Pola yang sama tinggal diterapkan pada tabel hasil | Rendah |

**Penjelasan `CAP-16`, temuan paling penting dalam audit ini.** Sistem izin yang ada menjawab
pertanyaan "apakah orang ini boleh memvalidasi hasil?". Ia tidak bisa menjawab "apakah orang
ini yang tadi mengetik hasilnya?". Padahal `LAB-DEC-003` justru menuntut pertanyaan kedua.
Artinya prinsip empat mata harus ditulis sebagai aturan di dalam layanan hasil, dengan
membandingkan pengisi dan validator pada baris hasil yang sama. Ini juga berarti jalur
pengecualian beserta penandanya harus disimpan di tabel hasil, bukan di tabel izin.

### Klaster Notifikasi dan Integrasi Eksternal

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-18` | Pemberitahuan tersimpan untuk dokter, dengan status sudah dibaca | Platform | Tidak ditemukan layanan notifikasi umum, tabel notifikasi, surel, SMS, maupun WhatsApp di seluruh `NewQuilvianSystemBackend@c87d9c0` | `Missing` | Seluruhnya harus dibangun. Diwajibkan `LAB-DEC-012` | **Tinggi.** Ini kemampuan milik platform, bukan khusus Laboratorium. Membangunnya di dalam modul Laboratorium berisiko menjadi duplikasi ketika modul lain membutuhkan hal yang sama |
| `CAP-19` | Pengiriman seketika ke pengguna yang sedang online | Platform | `Hubs/QueueHub.cs@c87d9c0` dipetakan ke `/hubs/queues` oleh `Program.cs:1091@c87d9c0`; pengelompokan peserta per *nurse station cluster* lewat `QueueHub#JoinNurseStationCluster@c87d9c0` | `Reuse with adapter` | Hub yang ada khusus antrean dan mengelompokkan peserta berdasarkan nurse station, bukan berdasarkan dokter. Perlu hub baru atau perluasan pengelompokan | Sedang. Teknologinya sudah terbukti jalan, tinggal pola pengelompokannya yang berbeda |
| `CAP-20` | Klien realtime di sisi frontend | Platform | `QuilvianSystemFrontendDev/src/lib/signalr/signalrHubClient.jsx@688daff90` (klien umum) dan `src/lib/realtime/queue-realtime-client.js@688daff90` (khusus antrean) | `Ready to reuse` | Tidak ada. Klien umumnya sudah terpisah dari kebutuhan antrean | Rendah |

### Klaster Frontend

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-21` | Seluruh tampilan Laboratorium | Frontend | Pencarian `laboratory-management`, `lab-order`, `labOrder`, dan `labSpecimen` pada `QuilvianSystemFrontendDev/src@688daff90` **tidak menghasilkan satu berkas pun**. Tidak ada route `src/app/health-services/laboratory-*` | `Missing` | Seluruhnya dibangun dari nol: route, layar, state, API service, dan konstanta | **Tinggi.** Porsi pekerjaan frontend Rilis 1 adalah seratus persen |
| `CAP-22` | Pola berlapis untuk membangun modul baru | Frontend | Modul `pharmacy-management@688daff90` memakai tujuh lapis konsisten: `src/app/health-services/pharmacy-management/`, `src/components/features/health-services/pharmacy-management/`, `src/components/view/health-services/pharmacy-management/`, `src/lib/constants/health-services/pharmacy-management/`, `src/lib/hooks/health-services/pharmacy-management/`, `src/lib/services/health-services/pharmacy-management/`, `src/style/health-services/pharmacy-management/` | `Ready to reuse` | Tidak ada | Rendah. `LAB-DEC-010` memang memerintahkan mengikuti pola modul sejenis, dan polanya jelas |
| `CAP-23` | Pemanggilan API dan pengelolaan state | Frontend | `src/lib/axiosInstance@688daff90`; potongan state Redux di `src/lib/state/slice/@688daff90` | `Ready to reuse` | Tidak ada | Rendah |

### Klaster Pengujian

| ID | Kebutuhan | Pemilik | Bukti | Status | Gap/adapter | Risiko |
|---|---|---|---|---|---|---|
| `CAP-24` | Bukti otomatis bahwa aturan sampel dan batas kewenangan ditegakkan | Laboratorium | `Tests/QuilvianSystemBackend.BillingTests/Laboratory/LaboratorySpecimenLifecycleTests.cs@c87d9c0` berisi 18 pengujian (dikoreksi dari 19 pada impact scan 2026-09-02), antara lain `#SebelumDinyatakanLayak_TidakAdaTagihanYangTerbentuk`, `#PengambilanUlangKesalahanInternal_HanyaMenghasilkanSatuTagihan`, `#PembatalanSetelahLayak_TidakMenghapusTagihanDanMemakaiRevisiBaru`, `#SampelDitolak_TidakMenerbitkanFaktaApaPun`. `LaboratoryAuthorityTests.cs@c87d9c0` berisi 12 pengujian batas kewenangan | `Ready to reuse` | Tidak ada. Pengujian hasil pemeriksaan harus ditambahkan sendiri | Rendah. Justru menjadi contoh gaya pengujian yang bisa ditiru untuk slice hasil |

---

## Conflict

### `CONF-01` — Status `Draft` pada pesanan lab tidak pernah bisa tercapai

| Field | Isi |
|---|---|
| Status | `Conflict` |
| Tingkat | Sedang |
| Memblokir | `DESIGN` bagian pembuatan pesanan |

**Apa yang ditemukan.** `LAB-INH-001` — keputusan terkunci dari `RJ-BIL-GATE-DEC-003` —
menyatakan alur pesanan dimulai dari `Draft`, lalu ke `Requested`. Di dalam kode, nilai `Draft`
memang ada pada `Enums/LaboratoryEnums.cs#LabOrderStatus.Draft@c87d9c0`, tetapi:

1. Pembuatan pesanan **selalu** langsung berstatus `Requested`, lihat
   `Services/LabOrderService.cs:136#OrderStatus = LabOrderStatus.Requested@c87d9c0`.
2. Tidak ada satu pun endpoint atau method yang menetapkan status menjadi `Draft`.
3. Satu-satunya tempat `Draft` disebut adalah pemeriksaan penjagaan di
   `Services/LabSpecimenService.cs:228@c87d9c0`, yaitu baris yang berbunyi
   "jika status pesanan `Draft` atau `Requested`". Baris itu tidak pernah benar-benar bertemu
   nilai `Draft` karena tidak ada yang membuatnya.

**Kenapa ini penting.** `LAB-INH-006` menyatakan dokter boleh mengubah pesanan secara langsung
**sampai** status `Requested`. Bila `Draft` tidak pernah ada, maka praktis dokter tidak punya
ruang menyunting sama sekali: begitu pesanan dibuat, ia langsung terkunci. Pertanyaannya
menjadi keputusan bisnis, bukan keputusan teknis.

**Contoh nyata.** dr. Rina sedang menyusun pesanan berisi lima pemeriksaan untuk pasien Andi.
Di tengah pengisian ia sadar salah memilih satu pemeriksaan. Dengan keadaan kode saat ini,
pesanan sudah berstatus `Requested` sejak tombol Simpan ditekan, sehingga koreksi harus lewat
jalur pembatalan — bukan sekadar menyunting draf.

**Yang perlu diputuskan manusia:** lihat pertanyaan penutup `Q-LAB-01`.

### `CONF-02` — `LAB-DEC-044` berdiri di atas fakta yang salah (ditemukan revision 3)

> **Ditutup 2026-09-14** oleh `LAB-DEC-046` dan `LAB-DEC-047` pada decision log revision 25.
> Uraian di bawah dipertahankan apa adanya sebagai catatan temuan; jangan dihapus.

**Apa yang ditulis keputusan itu.** `LAB-DEC-044` menetapkan Laboratorium *"memanggil Billing
dengan penunjuk kunjungan, menerima jawaban `Piutang Mitra` atau `Tunai`"*, dan membuka
`LAB-COORD-007` untuk meminta endpoint baca baru kepada pemilik `billing-kasir`.

**Tiga hal yang ditemukan scan ini membantahnya.**

**Pertama, metode pembayaran per kunjungan sudah ada dan bukan milik Billing.**
`Areas/HealthServices/RegistrationManagement/Models/RegPatientEncounterGuarantor.cs@466a7127`
menyimpan `PaymentType`, `PaymentMethodId`, `InsuranceProviderId`, `CompanyGuarantorId`,
`IsPrimary`, `Priority`, beserta belasan kolom salinan. Penjamin kunjungan adalah milik
**Registrasi**, ditetapkan saat pendaftaran — bukan sesuatu yang perlu ditanyakan ke Billing.

**Kedua, Laboratorium sudah mengirim metode pembayaran, bukan membacanya.**
`DTOs/LabPatientRegistrationDtos.cs:80,83` dan `:120,122` pada `466a7127` **sudah memuat**
`EncounterPaymentType PaymentType` dan `PaymentMethodId` sebagai bagian permintaan pendaftaran.
Artinya arah datanya berlawanan dengan yang diasumsikan `LAB-DEC-044`: layar Laboratorium
**menyodorkan** metode pembayaran kepada Registrasi, dan Registrasi yang menyimpannya.

**Ketiga, `Piutang Mitra` tidak ada.**
`Areas/HealthServices/RegistrationManagement/Enums/EncounterPaymentType.cs@466a7127` hanya
mengenal tiga nilai:

| Nilai | Label |
|---|---|
| `Cash = 1` | Tunai |
| `Insurance = 2` | Asuransi |
| `CompanyGuarantor = 3` | Penjamin Perusahaan |

Tidak ada nilai untuk piutang mitra rumah sakit perujuk. Yang paling mirip, `CompanyGuarantor`,
comment-nya menyebut *"hubungan pasien dengan perusahaan"* — yaitu tempat pasien bekerja, bukan
rumah sakit yang merujuknya. Keduanya bukan hal yang sama, dan menumpangkan satu pada yang lain
akan membuat laporan penjamin perusahaan memuat rumah sakit perujuk.

Comment yang sama juga memperingatkan: *"nilai `Cash` dan `Insurance` tidak boleh bergeser"* —
enum itu punya tata kelolanya sendiri (`RWI-ENC-PAYER-001`), sehingga menambah nilai baru bukan
perubahan sepele.

**Akibatnya.** `LAB-DEC-044` tidak dapat dipakai apa adanya, dan `LAB-COORD-007` ditujukan ke
modul yang salah. Yang sebenarnya terbuka bukan "minta endpoint baca ke Billing", melainkan:
apakah **`Piutang Mitra` menjadi nilai keempat** pada `EncounterPaymentType` milik Registrasi,
atau statusnya diturunkan dari kerja sama rumah sakit perujuk lewat jalan lain.

**Yang perlu diputuskan manusia:** lihat pertanyaan penutup `Q-LAB-06` dan `Q-LAB-07`.

---

## Unknown

### `UNK-01` — Apakah hasil laboratorium harus masuk ke dokumen rekam medis

| Field | Isi |
|---|---|
| Status | `Unknown` |
| Memblokir | `DESIGN` bagian penyajian hasil |

Modul `rekam-medis` ada dan aktif di `Areas/HealthServices/MedicalRecordManagement/@c87d9c0`.
Decision log Laboratorium menempatkan penyimpanan dokumen rekam medis **di luar scope**, dan
menyebut Laboratorium hanya "menyerahkan hasil sebagai isi rekam medis". Namun tidak ada
keputusan yang menyatakan bentuk penyerahan itu: apakah hasil lab cukup dibaca lewat layar
Laboratorium, ataukah harus tersalin menjadi dokumen di rekam medis. Audit tidak boleh
menebaknya. Lihat `Q-LAB-03`.

### `UNK-02` — Siapa pemilik kemampuan pemberitahuan tersimpan

| Field | Isi |
|---|---|
| Status | `Unknown` |
| Memblokir | `DESIGN` bagian pemberitahuan |

`LAB-DEC-012` mewajibkan pemberitahuan tersimpan dibangun pada Rilis 1. Audit membuktikan
kemampuan itu belum ada di mana pun (`CAP-18`). Yang belum jelas adalah siapa yang memilikinya:
bila dibangun di dalam modul Laboratorium, modul lain yang kelak membutuhkan pemberitahuan akan
membangun versinya sendiri dan terjadi duplikasi. Ini pertanyaan kepemilikan modul, bukan
pertanyaan teknis. Lihat `Q-LAB-02`.

---

## Kontrak As-Is

Endpoint yang benar-benar ada pada `c87d9c0`, disajikan seperti tampilan Swagger.

### `[Tags("Health Services / Laboratory Management / Lab Order")]`

Base route: `api/v1/health-services/laboratory-management/lab-orders`
Seluruh endpoint memerlukan login (`[Authorize]`).

| Method | Path | Permission | Ringkasan |
|---|---|---|---|
| `GET` | `/` | `LabOrder / Read` | Menampilkan daftar pesanan lab |
| `GET` | `/{id}` | `LabOrder / Read` | Menampilkan satu pesanan lab |
| `POST` | `/` | `LabOrder / Create` | Membuat pesanan lab baru, langsung berstatus `Requested` |
| `PUT` | `/{id}/start-process` | `LabOrder / Process` | Menandai pesanan mulai dikerjakan |
| `PUT` | `/{id}/complete` | `LabOrder / Process` | Menandai pesanan selesai |
| `PUT` | `/{id}/hold` | `LabOrder / Hold` | Menahan sementara pesanan |
| `PUT` | `/{id}/resume` | `LabOrder / Hold` | Melanjutkan pesanan yang ditahan |
| `PUT` | `/{id}/cancel` | `LabOrder / Update` | Membatalkan pesanan |

### `[Tags("Health Services / Laboratory Management / Lab Specimen")]`

Base route: `api/v1/health-services/laboratory-management/lab-specimens`
Seluruh endpoint memerlukan login (`[Authorize]`).

| Method | Path | Permission | Ringkasan |
|---|---|---|---|
| `GET` | `/rejection-reasons` | `LabSpecimen / Read` | Daftar alasan penolakan sampel |
| `GET` | `/by-order/{labOrderId}` | `LabSpecimen / Read` | Daftar sampel milik satu pesanan |
| `GET` | `/by-order/{labOrderId}/history` | `LabSpecimen / Read` | Riwayat perpindahan status |
| `POST` | `/by-order/{labOrderId}` | `LabSpecimen / Plan` | Menambah sampel pada pesanan |
| `POST` | `/{id}/collect` | `LabSpecimen / Collect` | Mencatat pengambilan sampel |
| `POST` | `/{id}/receive` | `LabSpecimen / Receive` | Mencatat sampel tiba di lab |
| `POST` | `/{id}/accept` | `LabSpecimen / Accept` | Menyatakan sampel layak periksa |
| `POST` | `/{id}/reject` | `LabSpecimen / Accept` | Menolak sampel dengan alasan terkendali |
| `POST` | `/{id}/request-recollection` | `LabSpecimen / Accept` | Meminta pengambilan ulang sampel |
| `POST` | `/{id}/hold` | `LabSpecimen / Hold` | Menahan sampel sementara |
| `POST` | `/{id}/resume` | `LabSpecimen / Hold` | Melanjutkan sampel yang ditahan |
| `POST` | `/{id}/cancel` | `LabSpecimen / Update` | Membatalkan sampel |

**Catatan kontrak.** Menolak sampel dan meminta pengambilan ulang memakai permission yang sama
dengan menyatakan layak, yaitu `LabSpecimen / Accept`. Ini **sesuai** `LAB-INH-007`, yang
memang menyebut "penerimaan/penolakan" sebagai satu kewenangan. Yang dipisah tegas adalah
pengambilan dan penetapan layak — dan pemisahan itu dijaga pengujian
`LaboratoryAuthorityTests.cs#PermissionPengambilanDanPenetapanLayak_TidakBolehSama@c87d9c0`.

### Tabel basis data yang sudah ada

| Tabel | Model | Migration |
|---|---|---|
| `LabOrder` | `LabOrder` | `20260815103436_initializeLabOrder` |
| `TrxLabSpecimen` | `TrxLabSpecimen` | `20260824091610_AddLaboratorySpecimenLifecycle` |
| `TrxLabTransitionHistory` | `TrxLabTransitionHistory` | `20260824091610_AddLaboratorySpecimenLifecycle` |
| `MstLabRejectionReason` | `MstLabRejectionReason` | `20260824091610_AddLaboratorySpecimenLifecycle` |

Terdaftar di `Repositories/ApplicationDbContext.cs:648-654@c87d9c0`.
Layanan terdaftar di `Program.cs:285-286@c87d9c0`.

---

## Ketidakcocokan Frontend dan Backend

| Temuan | Keterangan |
|---|---|
| Seluruh 20 endpoint Laboratorium **tidak punya satu pun pemakai di frontend** | Backend Laboratorium sudah berjalan selama beberapa bulan tanpa layar. Artinya alur pesanan dan sampel selama ini hanya bisa dijalankan lewat pemanggilan API langsung, bukan oleh petugas lab lewat aplikasi |
| Tidak ada menu Laboratorium | Permission `LabOrder` dan `LabSpecimen` terdaftar otomatis lewat `AccessMenuSeeder`, tetapi tidak ada menu yang menampilkannya kepada pengguna |

Ini bukan kerusakan, melainkan konsekuensi wajar dari urutan pengerjaan: backend dibangun lebih
dulu sebagai bagian dari pekerjaan Billing. Tetapi konsekuensinya perlu dicatat: **belum ada
bukti sama sekali bahwa alur ini pernah dipakai petugas sungguhan.**

---

## Pemicu Impact Scan

Peta ini menjadi basi dan wajib dipindai ulang secara terbatas bila salah satu terjadi:

| Pemicu | Yang perlu diperiksa ulang |
|---|---|
| Backend bergerak dari `c87d9c0` | `CAP-01` sampai `CAP-07`, `CAP-11` sampai `CAP-19`, `CAP-24`, dan seluruh kontrak as-is |
| Frontend bergerak dari `688daff90` | `CAP-20` sampai `CAP-23` |
| Ada migration baru menyentuh tabel berawalan `Lab` | `CAP-01` sampai `CAP-05` dan tabel basis data |
| `ClinicalMilestoneFactProducer` berubah | `CAP-11` dan pengujian `CAP-24` |
| `AccessMenuSeeder` atau `AccessPermissionService` berubah | `CAP-13` dan `CAP-14` |
| Blueprint `rawat-jalan` menerbitkan amendment baru menyentuh Laboratorium | Seluruh keputusan warisan `LAB-INH-001` sampai `LAB-INH-013` |

---

## Pertanyaan Penutup untuk `/grill-me`

Pertanyaan berikut **tidak dijawab oleh audit ini**. Semuanya memerlukan keputusan Yoga Aji
Pratama sebagai pemilik modul, sebagian bersama pihak lain.

### `Q-LAB-01` — Apakah pesanan lab perlu tahap draf?

**Latar:** `CONF-01`. Keputusan terkunci `LAB-INH-001` menyebut alur dimulai dari `Draft`,
tetapi kode tidak pernah membuat status itu, sehingga pesanan langsung terkunci begitu dibuat.

**Yang harus diputuskan:** apakah dokter diberi tahap draf untuk menyusun pesanan sebelum
dikirim ke lab, atau alur langsung `Requested` seperti sekarang diterima sebagai perilaku sah
dan `LAB-INH-001` yang perlu diamandemen.

**Pemilik keputusan:** Yoga Aji Pratama, dengan rujukan ke pemilik blueprint `rawat-jalan`
karena `LAB-INH-001` diwarisi dari sana.

### `Q-LAB-02` — Pemberitahuan tersimpan dibangun sebagai milik siapa?

**Latar:** `CAP-18` dan `UNK-02`. Kemampuan ini belum ada di mana pun, sedangkan `LAB-DEC-012`
mewajibkannya di Rilis 1.

**Yang harus diputuskan:** apakah pemberitahuan tersimpan dibangun sebagai kemampuan platform
yang bisa dipakai semua modul, atau dibangun khusus untuk Laboratorium lebih dulu dengan risiko
duplikasi di kemudian hari.

**Pemilik keputusan:** Yoga Aji Pratama bersama pemilik platform.

### `Q-LAB-03` — Apakah hasil lab harus tersalin ke rekam medis?

**Latar:** `UNK-01`. Modul `rekam-medis` sudah ada, tetapi bentuk penyerahan hasil belum pernah
diputuskan.

**Yang harus diputuskan:** apakah hasil laboratorium cukup dibaca dari layar Laboratorium, atau
harus menjadi dokumen tersimpan di rekam medis pasien.

**Pemilik keputusan:** Yoga Aji Pratama bersama pemilik modul `rekam-medis`.

### `Q-LAB-04` — Siapa yang mengisi daftar alasan penolakan sampel?

**Latar:** `CAP-05`. Tabel alasan penolakan hanya punya endpoint baca. Tidak ada layar
pengelolaan dan tidak ditemukan pengisian awal.

**Yang harus diputuskan:** apakah daftar alasan diisi sekali oleh tim teknis sebagai data awal
yang tetap, atau perlu layar pengelolaan agar kepala instalasi bisa menambah dan menonaktifkan
alasan sendiri.

**Pemilik keputusan:** Yoga Aji Pratama.

### `Q-LAB-05` — Di mana batas nilai dan batas waktu cito disimpan?

**Latar:** `CAP-06` dan `CAP-07`. Katalog pemeriksaan saat ini menumpang `MstProcedure` milik
`master-data`, sedangkan tabel batas nilai yang diwajibkan `LAB-DEC-006` dan `LAB-DEC-013`
belum ada.

**Yang harus diputuskan:** apakah batas nilai ditambahkan sebagai kolom pada `MstProcedure`
milik `master-data`, atau menjadi tabel tersendiri milik Laboratorium yang menunjuk ke
`MstProcedure`.

**Pemilik keputusan:** Yoga Aji Pratama bersama pemilik `master-data`.

### `Q-LAB-06` — `Piutang Mitra` menjadi nilai keempat, atau diturunkan lewat jalan lain?

> **Dijawab 2026-09-14** oleh `LAB-DEC-046`: nilai keempat, ditambahkan secara aditif.
> Berstatus `draft` sampai pemilik `registration-management` menyetujui.

**Kenapa ditanyakan.** `EncounterPaymentType@466a7127` hanya mengenal `Cash`, `Insurance`, dan
`CompanyGuarantor`. `LAB-EVD-001` meminta `Piutang Mitra` untuk rumah sakit perujuk berstatus
PKS, dan nilai itu tidak ada. `CompanyGuarantor` bukan penggantinya — comment-nya menyatakan
nilai itu untuk hubungan pasien dengan **tempatnya bekerja**, bukan rumah sakit yang merujuk.

**Yang harus diputuskan:** apakah `EncounterPaymentType` bertambah satu nilai `PartnerReceivable`
milik Registrasi, atau piutang mitra diperlakukan sebagai bentuk khusus dari penjamin yang sudah
ada, atau rumah sakit memang tidak mengenal skema ini dan `RULE-012` pada `LAB-EVD-001`
ditolak.

**Yang perlu disadari:** enum itu punya tata kelola sendiri (`RWI-ENC-PAYER-001`) dan comment-nya
melarang nilai lama bergeser. Menambah nilai bukan perubahan sepele, dan berdampak ke seluruh
modul yang membaca penjamin kunjungan.

**Pemilik keputusan:** Yoga Aji Pratama bersama pemilik `registration-management` dan
`billing-kasir`.

### `Q-LAB-07` — Metode pembayaran di layar penerimaan: dibaca, atau tetap disodorkan?

> **Dijawab 2026-09-14** oleh `LAB-DEC-047`: dibedakan menurut jalur masuk — diturunkan untuk
> rujukan luar, dinyatakan petugas untuk datang langsung.

**Kenapa ditanyakan.** `LAB-DEC-044` menetapkan Laboratorium **membaca** metode pembayaran dari
Billing dan menampilkannya baca-saja. Tetapi `LabPatientRegistrationDtos.cs:80,83,120,122`
menunjukkan Laboratorium hari ini justru **mengirimkannya** ke Registrasi sebagai bagian
pendaftaran. Arah datanya berlawanan, dan keduanya tidak dapat berlaku bersamaan.

**Yang harus diputuskan:** apakah petugas lab tetap boleh memilih metode pembayaran saat
mendaftarkan pasien — sebagaimana kode berjalan hari ini — atau kemampuan itu dicabut dan
diganti tampilan baca-saja sebagaimana `LAB-DEC-044`.

**Yang perlu disadari:** bila kemampuan memilih dicabut, `RegisterLabWalkInRequest` dan
`RegisterLabExternalReferralRequest` yang sudah dipakai `FE-LAB-05` harus berubah, dan pasien
datang langsung yang membayar tunai kehilangan cara menyatakannya di titik pendaftaran.
Bila dipertahankan, `BR-25` perlu diperiksa ulang — memilih metode pembayaran lebih dekat ke
*memutuskan apakah pasien membayar* daripada sekadar menampilkan.

**Pemilik keputusan:** Yoga Aji Pratama bersama pemilik `billing-kasir`.

---

## Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 14 | 2026-12-16 | *Impact scan* terbatas atas permukaan putaran 43 (`S6-1` koreksi ganti nilai sesudah rilis, `LAB-DEC-340`..`348`, `BR-162`), BE `120cceed` / FE `e822eaef3` beserta working tree, ditambah 14 kueri baca-saja devYoga. `CAP-P43-01`..`CAP-P43-28`: 6 `Ready to reuse`, 5 `Reuse with adapter`, 9 `Extend`, 6 `Missing`, 2 `Conflict`. `F43-1`..`F43-5` benar; `AUD-P43-01`..`09` terjawab. **Pertentangan:** rekam medis tidak dapat menerima koreksi Lab lewat addendum (teks bebas, hanya penulis asli; pola versi baru hanya Optik dan butuh `RM-DEC`) sementara `RM-DEC-057` mengikat penanda *pernah diralat*; PK dan MB masing-masing **satu** pemegang kode validasi+rilis sehingga koreksi dua orang tidak dapat disetujui sebelum `LAB-SIGN-002`. Kunci kejadian kritis tersebar ke pembuka, pembaca penanda, dan sedikitnya lima penyaring *belum tuntas*; dokumen pasien belum pernah menerbitkan versi 2. `Q-P43-01`..`05`, `UNK-P43-01`/`02` | `draft` |
| 13 | 2026-12-10 | *Impact scan* terbatas atas permukaan putaran 41 (`S5` nilai kritis, `LAB-DEC-326`..`333`, `BR-161`), BE `b1bc9449` / FE `ca4d2335e` beserta working tree `S4e`, ditambah 14 kueri baca-saja devYoga. `CAP-P41-01`..`CAP-P41-25`: 3 `Ready to reuse`, 7 `Reuse with adapter`, 6 `Extend`, 7 `Missing`, 2 `Conflict`. **Lonceng tidak terbaca** (`HrdNotification : ViewOwn` nol jabatan, lonceng FE tanpa sumber data); **batas kritis awal tanpa persetujuan** dan **persetujuan tanpa tanggal berlaku**; penanda PK dapat menumpang mesin penanda rujukan; pola pekerja latar dari Clinical Management. `Q-P41-01`..`05`, `UNK-P41-01`/`02` | `draft` |
| 12 | 2026-12-08 | *Impact scan* terbatas atas permukaan putaran 37 (jalan pintas *Daftarkan Pasien Baru* dari Penerimaan ke Tambah Pasien, `LAB-DEC-299`..`306`, `BR-158`), BE `1a112875` / FE `583d7e3a1`; berkas inti tidak berubah sejak revision 11; nol kueri baru. `CAP-P37-01`..`CAP-P37-12`: 7 `Ready to reuse`, 2 `Reuse with adapter`, 2 `Extend`, 1 `Conflict`. **Pertentangan:** halaman Tambah Pasien menyimpan lewat `POST …/patients` berkebijakan `KioskRead` (SuperAdmin/Administrator/kiosk), bukan `Patient : Create` — tombol aktif `LAB-DEC-301` akan berakhir `403` bagi petugas non-admin. Jalur pilih-otomatis Penerimaan sudah ada tetapi memerlukan No. RM. Dua pertanyaan penutup (`Q-P37-01`, `Q-P37-02`), satu unknown | `draft` |
| 11 | 2026-11-27 | *Impact scan* terbatas atas permukaan putaran 34 (pengiriman hasil ke pasien, `LAB-DEC-278`..`288`), BE `cce1dbf5` / FE `11b3aaece`, ditambah 4 kueri baca-saja devYoga. `CAP-P34-01`..`CAP-P34-18`: 3 `Ready to reuse`, 7 `Reuse with adapter`, 3 `Extend`, 4 `Missing`, 1 `Conflict`. **Pola PDF terkunci (Payroll) dan dokumen ber-QR + verifikasi publik (SDM) sudah ada**; yang belum ada milik Lab: dokumen final berversi, templat lembar hasil, log pengiriman, persetujuan Profesor. **Pertentangan:** `LAB-DEC-285` tanpa pemicu karena koreksi sesudah rilis belum ada (`LAB-COORD-018`). Pertanyaan penutup `Q-P34-01`..`04`; `UNK-P34-01` lisensi QuestPDF | `draft` |
| 10 | 2026-11-25 | *Impact scan* terbatas atas permukaan putaran 32 (reschedule pemeriksaan Lab, BR-157), BE `4d2c0162` / FE `004524f4c`, ditambah 2 kueri baca-saja devYoga. `CAP-P32-01`..`CAP-P32-15`: 3 `Ready to reuse`, 5 `Reuse with adapter`, 2 `Extend`, 2 `Missing`, 3 `Conflict`. **Pertentangan baru:** jendela status `LAB-DEC-255` (`Accepted` = sesudah sampel layak; `Confirmed` pra-sampel tertolak), CITO permintaan tak dapat dicabut (`LAB-DEC-262`), penanda MCU tidak menangkap komponen di luar paket (`LAB-DEC-265`); Lab tanpa `AvailableActions`. Bahan trace (a)–(d) terjawab; `LAB-COORD-022` menyempit. Q-P32-01..06 untuk closure. Temuan di luar scope: `CreateAsync` tanpa `VAL-67` | `draft` |
| 9 | 2026-10-20 | *Impact scan* terbatas atas permukaan putaran 30 (BR-142..BR-152), BE `4d3e4f98` / FE `7fb1e1d3e`, ditambah 18 kueri baca-saja devYoga. `CAP-P30-01`..`CAP-P30-17`. **F30-18 terbukti** (kode dan data). **Pertentangan baru:** Beranda mengecualikan pemeriksaan gugur, BR-152 butir 8 menghitungnya (`CAP-P30-07`, F30-20 keliru). BR-148 butir 5 menunjuk layar yang tidak ada (`CAP-P30-04`). Kategori ada di `ProcedureCategoryName` (15 nilai). Kelompok penyakit yang tersedia = DTD 528 kelompok. Empat pertanyaan penutup Q-P30-01..04 | `draft` |
| 8 | 2026-10-08 | *Impact scan* atas kedua rentang snapshot manifest yang `STALE` — BE `4a94628a..f4e79c4e` (+ working tree `Confirmed`), FE `696a906a6..f6f23352e`. Rentang baru dibaca diff-nya (Lab dan titik sentuh), rentang lama dicocokkan ke laporan task dan kontrak approved. **11 kemampuan** (`CAP-P26-01`..`11`): 8 `Ready to reuse`, 1 `Reuse with adapter`, 1 `Conflict`, 1 `Missing`. **`LAB-CONFLICT-018`**: kunci Lunas menahan pesanan Lab rawat inap dan IGD Tunai — closure question `Q-LAB-P26-01`. Rumus pelunasan Billing, Registrasi, enum jenis bayar, dan skema tabel Lab tidak berubah. 555 uji unit Lab lulus | `draft` |
| 7 | 2026-10-07 | *Impact scan* terbatas atas sembilan butir bahan audit amendment pass putaran 22 (`LAB-DEC-188`..`LAB-DEC-192`), pada BE `171dc314` + FE `5427ddbe4`, ditambah sembilan kueri baca-saja ke `QuilvianNewDevYoga`. **23 kemampuan:** 12 `Ready to reuse`, 1 `Reuse with adapter`, 2 `Extend`, 3 `Repair`, 2 `Missing`, 1 `Conflict`, 2 `Unknown`. **Backend siap tanpa perubahan** — `start-process`, `complete` beserta rincian `VAL-146`, dan jawaban `200` yang cukup memperbarui baris; Analis memegang `LabOrder : Process` dan seluruh aksi wadah. **`Repair` terpenting: layar Wadah tidak menerjemahkan token alamat** (`CAP-P22-10`), sehingga *Terima Sampling* — dan jalan Detail → Wadah hari ini — berakhir `404`. `Repair` lain: `start-process` menjawab `400` alih-alih `409` (`CAP-P22-03`); rujukan `LAB-DEC-025` pada empat komentar (`CAP-P22-20`). **Satu conflict baru `LAB-CONFLICT-017`:** `AC-278` menahan selamanya pesanan `InProcess` tanpa pemeriksaan terhitung, yang justru diterima backend. **Temuan izin:** baris `LabOrder : Update` Analis terhapus 2026-10-01 (`CAP-P22-15`); Kepala Instalasi dan DPJP Lab tidak dapat membuka daftar sama sekali. Nol uji mengunci label lama; judul halaman di enam tempat dan subjudul Nota memakai judul halaman. Tiga closure question `Q-P22-01`..`Q-P22-03`; tiga unknown `UNK-P22-01`..`03` | `draft` |
| 6 | 2026-09-25 | *Impact scan* terbatas atas dua fakta kode yang dipakai gerbang r10/r11 dan putaran 19 tanpa `CAP`. **Dokumen klinis pasien** (`CAP-P19-01`..`09`): wadah data `S18` siap dipakai dengan adapter, **tetapi** unggah berkas nol, konsumen frontend nol, dan tiga pertentangan dengan `LAB-DEC-158` — `LAB-CONFLICT-015` (tiga jalan keluar berkas salah) dan `LAB-CONFLICT-016` (satu kode izin `Update`; verifikasi-sendiri saat membuat). **Kunjungan MCU** (`CAP-P19-10`..`13`): jalur pesanan Lab siap; backend Registrasi menerima `MedicalCheckup`; **nol layar yang membuatnya**, sehingga `S19` belum dapat dibuktikan lewat layar (`UNK-P19-01`). **Satu koreksi:** asal kemampuan dokumen klinis pasien adalah `9d38d30a` (2026-06-02), bukan `58c61a5b` | `draft` |
| 5 | 2026-09-24 | *Impact scan* terbatas atas permukaan yang disentuh amendment pass putaran 14 (`LAB-DEC-133`..`LAB-DEC-145`, `LAB-FE-015`/`LAB-FE-016`), pada BE `ddeb5ed8` (136 commit sejak `981e002c`) dan FE `72607a087` (39 commit sejak `ebef7ebe5`). **20 kemampuan diklasifikasikan:** 5 `Ready to reuse`, 3 `Reuse with adapter`, 1 `Extend`, 1 `Repair`, 7 `Missing`, 2 `Conflict`, 1 `Unknown`. **Dua conflict baru:** `LAB-CONFLICT-012` — satu kode aksi `LabExamination : Update` membuka isi hasil, Final, Reopen, konsultasi, batal, cito, dan duplo sekaligus, sehingga `LAB-DEC-134` tidak dapat ditegakkan; `LAB-CONFLICT-013` — isian hasil Patologi Klinik berada di dialog modal, bertentangan dengan `LAB-FE-016`. **Satu `Repair`:** hasil Mikrobiologi yang sudah Final masih dapat ditimpa tanpa Reopen. **Satu kandidat pakai ulang besar:** `WfpClinicalPrivilege` milik Human Resource beserta preseden Kamar Operasi. Enam fakta revision 4 dinyatakan basi karena sudah dikerjakan. Empat closure question `LAB-CLOSE-013`..`LAB-CLOSE-016` dan dua unknown dibuka. **Catatan pembukuan:** baris riwayat revision 4 (2026-09-21) tidak pernah ditulis pada tabel ini; isinya ada pada bagian *Impact Scan Revision 4* | `draft` |
| 1 | 2026-09-01 | Audit penuh pertama pada backend `c87d9c0` dan frontend `688daff90`. 24 kemampuan diklasifikasikan, 1 conflict dan 2 unknown dicatat, 5 pertanyaan penutup diajukan | `draft` |
| 3 | 2026-09-14 | *Impact scan* terbatas atas kemampuan yang terdampak `LAB-DEC-037`..`LAB-DEC-045`, menutup `LAB-OPEN-022` dan `LAB-OPEN-023`. Pergeseran **jauh lebih besar** dari revision 2: BE 298 commit, FE 155 commit. Tujuh dari sembilan keputusan amendment terbukti berdiri di atas fakta yang masih benar. **`LAB-DEC-039` ternyata sudah dikerjakan kode** sebagai `VAL-18` — bukan aturan baru, melainkan pembetulan `AC-20` yang sudah lama tidak sesuai kode. **`LAB-DEC-044` berdiri di atas fakta yang salah** dan dibuka sebagai `CONF-02`: metode pembayaran per kunjungan sudah ada pada `RegPatientEncounterGuarantor` milik Registrasi, Laboratorium justru sudah mengirimkannya lewat `LabPatientRegistrationDtos`, dan `Piutang Mitra` tidak ada pada `EncounterPaymentType`. `LAB-DEC-043` naik dari `Extend` menjadi `Missing` — data induk perujuk **tidak punya endpoint tulis sama sekali**, dan satu-satunya pengisinya adalah `LabDummyDataSeeder`. `F5` dicabut: frontend Laboratorium kini berdiri penuh, 31 berkas. Empat entity berganti nama, `TrxPatientEncounter` menjadi `RegPatientEncounter`. Dua pertanyaan penutup baru `Q-LAB-06` dan `Q-LAB-07` | `draft` |
| 2 | 2026-09-02 | *Impact scan* terbatas atas `CAP-11` dan bagian utang teknis, sesuai penanda `STALE` pada manifest. **Tidak ada status kemampuan yang berubah**; `STALE` dicabut. Sepuluh kemampuan berisiko tinggi diverifikasi silang. Dua koreksi faktual: jumlah pengujian `CAP-24` 19 → 18, dan tanggal audit revision 1 yang tidak mungkin benar karena `c87d9c0` baru dibuat 2026-09-02 | `draft` |
