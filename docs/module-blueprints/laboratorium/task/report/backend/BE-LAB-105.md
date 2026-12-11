# Laporan Perubahan Backend — `BE-LAB-105`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-105` |
| Judul | Isi dokumen hasil pasien, templat PDF, dan *Preview* |
| Slice | `S17-1` penyerahan hasil kepada pasien — gelombang `MVP-17b` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6aw.2 |
| Trace | `FR-22.3`; `LAB-DEC-284`, `287`, `288`; `LAB-DC-082`; `02-backend-architecture.md` 34.4, 34.9, 34.11 |
| Contract version | `LAB-API-v1` **`r51`** 46.2 (`GET …/preview`); `LAB-PERM-v1` **revision 19** 21.3; `LAB-VAL-v1` **`r23`** `VAL-180` — **`approved` 2026-11-27** (Yoga Aji Pratama) |
| Dependency | `BE-LAB-104` — selesai 2026-11-27 |
| Klasifikasi | `HEAVY` — repository 0, berkas diperiksa 2 (±30), berkas diubah 2 (4 baru, 2 diubah), logika 2 (rujukan saat hasil, susunan dua templat), kontrak API 1 (satu endpoint baru), database 0 (nol skema, nol tulis), keamanan 2 (isi hasil pasien, kunci pengeditan PDF) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab, `Program.cs`; laporan, lampiran PDF, roadmap, traceability. **Tanpa** migration, **tanpa** menulis basis data, **tanpa** commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `5eb38bcb` (branch `yoga`) — di atas SHA roadmap `693941d5`; selisihnya di modul Lab hanya `BE-LAB-104` |
| Tanggal | 2026-11-30 |
| Status | ✅ **Selesai** (naik 2026-12-03, bagian 8): tampilan diterima pemilik modul apa adanya; *Preview* HTTP devYoga lulus 2026-12-02. Semula **Selesai — batas verifikasi**: build lulus; harness SQLite **61/61**; enam contoh PDF terlampir |

### Gerbang masukan

| Butir | Hasil |
| --- | --- |
| Status task | `SIAP DIKERJAKAN` — `BE-LAB-104` selesai 2026-11-27 |
| Kontrak | Empat kontrak `approved` 2026-11-27; nol perubahan kontrak pada task ini |
| Hash masukan | 13 berkas pada tabel *Hash masukan* traceability `MVP-17` dihitung ulang (`tr -d '\r' \| sha256sum`) — **13/13 sama** |
| Source | `git diff 693941d5..HEAD` pada `Areas/HealthServices/LaboratoryManagement` = hanya berkas `BE-LAB-104` — tidak basi. Working tree bersih saat mulai |

### Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Governance terbaca | `AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`; `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Lab` — **`ACTIVE`** (registry baris 31) |
| Keberlakuan | `LabPatientResultContentReader`, `LabPatientResultPdfRenderer`, `LabPatientResultDocumentService`, `LabPatientResultController` = **`NEW CODE`**; `LabExaminationService.cs`, `Program.cs` = **`TOUCHED LEGACY`** (aditif) |
| QBE yang berlaku | `QBE-MOD-001` (di bawah `LaboratoryManagement`), `QBE-SVC-001` (controller → service, controller tanpa `DbContext`), `QBE-API-001` (`ApiResponse` untuk galat, `404/409` ber-`code`), `QBE-PERM-001` (`[AccessAction]` + `[AccessPermission]`), `QBE-DTO-001` (nol entity ke luar — respons berkas), `QBE-VAL-001` (`VAL-180`) |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*` — nol entity baru; `QBE-CODE-*` — nol nomor bisnis (nomor dokumen = `BE-LAB-106`); `QBE-LOG-001` — *Preview* tidak mengubah keadaan dan tidak dicatat (PERM 21.3); `QBE-TXN-001` — nol tulis; `QBE-DB-*` — bukan `LEGACY MIGRATION` |
| Wewenang migration | Tidak diperlukan — nol perubahan skema |
| Pengecualian | Nol QBE. Satu penyimpangan pola reuse, bukan QBE: `LockForEditing` tidak memakai API publik `DocumentOperation.Encrypt` seperti Payroll (bagian 7) |

---

## 1. Masalah yang diperbaiki

Sebelum task ini, Laboratorium **tidak punya lembar hasil untuk pasien** yang dibangkitkan server. Petugas tidak dapat
melihat bagaimana dokumen yang kelak dikirim atau dicetak akan tampak, dan `BE-LAB-106` (terbit versi) tidak punya
pembangkit PDF maupun pembaca isi.

Task ini membangun **isi dokumen** (hanya hasil yang sudah dirilis), **templat PDF** Patologi Klinik dan Mikrobiologi
mengikuti lembar lapangan `LAB-EVD-005`/`006`, **pengunci pengeditan**, dan endpoint **Preview** bertanda air untuk petugas.

## 2. Proses bisnis

**Jalur normal — memeriksa isi sebelum hasil diserahkan.**

1. Order PK `LAB-RSMMC-900040` (samaran) berisi Hemoglobin, Hematokrit, Protein Urin, dan Gula Darah Puasa. Tiga sudah
   dirilis, Gula Darah Puasa belum.
2. Petugas pemegang `LabExamination : Read` membuka *Preview Hasil*:
   `GET /lab-patient-results/by-order/{id}/preview` → `200 application/pdf`, dibuka di tab peramban.
3. PDF berisi kop rumah sakit, blok identitas, tabel hasil berkelompok **hanya tiga hasil yang dirilis** (`H 16,3`,
   `L 37,7`, `* +2`), keterangan *1 pemeriksaan lain belum dirilis*, pengesah *Otorisasi oleh* / *Validasi oleh*, dan
   **tanda air *BELUM FINAL — bukan untuk pasien*** di setiap halaman. Tanpa QR, tanpa nomor dokumen.
4. *Preview* tidak menulis apa pun, tidak menerbitkan versi, dan tidak melewati gerbang penyerahan — boleh dibuka sebelum
   order *Selesai* dan sebelum disiplin diaktifkan (`LAB-DEC-287`).

**Jalur tidak normal.**

| Keadaan | Hasil |
| --- | --- |
| Order Patologi Anatomi | `409` `DisciplineNotSupported` *Penyerahan hasil Patologi Anatomi belum tersedia.* |
| Order lama berdisiplin kosong | `409` `DisciplineNotSupported` *Disiplin order ini belum ditetapkan; hasil tidak dapat diserahkan.* (fail-closed, sama dengan gerbang 34.4 urutan 1) |
| Belum ada hasil dirilis | `409` `NothingReleased` *Belum ada hasil yang dirilis pada order ini.* |
| Order tidak ada | `404` *Pesanan laboratorium tidak ditemukan.* |
| Tanpa `LabExamination : Read` | `403` |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`LabMedicalRecordDocumentSource.cs` (aturan "hasil dirilis"), `LabExaminationService.cs` (proyeksi formulir hasil,
rujukan saat hasil disimpan, penanda), `LabMicrobiologyResultService.cs` (isolat, antibiogram, nama pengesah, setelan
disiplin), `LabOrderService.cs` (kartu info: unit, kamar, dokter), `LabMonitoringService.cs` (pola sub-kueri pasien),
`PayrollPayslipDistributionService.cs` (`EncryptPdf`, tanda air), `AssetLabelDocumentService.cs` (QR),
`HospitalSiteProfileQueryService.cs` (kop), `PatientIdentityDocumentController.cs` (berkas `inline` + `no-store`),
`LabPatientDeliverySettingController.cs`/`Service.cs` (`LabPatientResultConflictException`), `PermissionRegistryDescriptor.cs`,
`AccessPermissionFilter.cs`, model `LabOrder`, `LabExamination`, `LabSpecimen`, `LabMicrobiologyIsolate`,
`LabIsolateSusceptibility`, `LabDisciplineSetting`, `MstPatient`, `RegPatientEncounter`, `MstProcedure`; bukti
`evidence/2026-09-21-cetakan-tiga-disiplin.md`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPatientResultContentReader.cs` | **Baru** — isi dokumen per order dari hasil **dirilis** (tidak batal/gugur); kepala order + pasien + setelan disiplin dalam satu kueri; isolat dan antibiogram satu kueri; nama pengesah satu kueri; kop dari profil situs utama HR. Kelas isi dokumen (bukan DTO API) di berkas yang sama |
| `…/Services/LabPatientResultPdfRenderer.cs` | **Baru** — `RenderPreview`, `RenderFinal` (QR wajib, alamat verifikasi kosong ditolak), `LockForEditing(pdf, userPassword?)`; templat PK (tabel berkelompok, penanda huruf, dua baris pengesah) dan Mikrobiologi (label bakteri/jamur, tabel difusi cakram lima kolom atau daftar MIC bersatuan, Catatan) |
| `…/Services/LabPatientResultDocumentService.cs` | **Baru** — `GetPreviewAsync` (`VAL-180`, fail-closed disiplin kosong); `LabPatientResultFile` |
| `…/Controllers/LabPatientResultController.cs` | **Baru** — `GET by-order/{labOrderId:guid}/preview`, `LabExamination : Read`; `Cache-Control: no-store`, `inline`, nama berkas tanpa nama pasien |
| `…/Services/LabExaminationService.cs` | **Diperbarui (aditif)** — `internal ReadReferenceAtResultAsync` + record `LabResultReferenceAtResult`: rentang dan penanda **saat hasil disimpan** memakai `LoadNormalRangesAtResultAsync` dan `ResolveReferenceFlag` yang sudah ada — satu aturan dengan halaman hasil |
| `Program.cs` | DI `LabPatientResultContentReader` (scoped), `LabPatientResultPdfRenderer` (singleton, tanpa keadaan), `LabPatientResultDocumentService` (scoped) |
| `docs/…/task/report/backend/BE-LAB-105-lampiran/*.pdf` | **Baru** — enam contoh PDF dari harness (data samaran) |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Satu endpoint baru `r51` 46.2 (*Preview*). Nol perubahan pada endpoint yang ada. Bentuk sesuai kontrak; tambahan: PDF *Preview* ikut dikunci dari pengeditan (tanpa sandi) |
| Database | **Nol** skema, **nol** tulis. Membaca tabel yang ada; tabel `AGG-LAB-04` tidak disentuh |
| Keamanan/Auth | `[Authorize]` + `LabExamination : Read` (PERM 21.3). Resource `LabPatientResult` **belum** lahir — tidak ada aksi palsu `LabPatientResult : Read`; registry tetap memberi nama tampilan `LabExamination` milik `LabExaminationController`. Respons `no-store` + `nosniff`; nama berkas `Preview-{No. Lab}.pdf`; metadata PDF tanpa data pasien. Tidak ada log (konvensi `GET`, PERM 21.3) |

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Patient Result

Base URL: `api/v1/health-services/laboratory-management/lab-patient-results`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/by-order/{labOrderId:guid}/preview` | PDF *Preview* hasil untuk pasien: hanya hasil dirilis, tanda air *BELUM FINAL — bukan untuk pasien*, tanpa QR | `LabExamination : Read` |

Respons `200`: `application/pdf`, `Content-Disposition: inline; filename=Preview-26000123.pdf`, `Cache-Control: no-store`.
Galat: `ApiResponse<object>`; `409` membawa `errors.code` (`DisciplineNotSupported`, `NothingReleased`).

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -p:RunAnalyzers=False` (server lokal BE/FE mati, nol proses `dotnet` lain saat mulai) | Berhasil, 3 m 27 d | `PASS` | *0 Error(s)* |
| Build ulang sesudah perbaikan (dipaksa kompilasi, keluaran ke folder scratchpad karena `bin` dikunci proses backend yang dijalankan pihak lain pukul 09.52) | Berhasil | `PASS` | *0 Error(s)*, 615 warning = baseline, **nol** warning pada berkas task ini |
| Harness `T-S17-03` *Preview* (14 kasus) | PK sebagian dirilis → PDF hanya hasil dirilis + keterangan tertunda; tanda air; nol gambar (tanpa QR); tanpa nomor dokumen; nol baris dokumen/versi; header `no-store`/`inline`; nol rilis `409 NothingReleased`; PA `409`; disiplin kosong `409`; order tidak ada `404` | `PASS` | 14/14 |
| Harness isi PK (15 kasus) | Hemoglobin 16,3 dengan rujukan **saat hasil disimpan** `13 - 16` (hari ini 13–17) → `H`; Hematokrit `L`; hasil pilihan `+2` → `*`, rujukan = pilihan normal; kelompok/subkelompok; pengesah = pemvalidasi dan perilis, bukan analis; jam `07:30` (bukan `07.30`) | `PASS` | 15/15 |
| Harness Mikrobiologi (8 kasus) | Bakteri: `DEFINITIF`, `IDENTITAS`, kode R/I/S, tabel lima kolom, zona `0` → `R` tercetak, Catatan = kalimat baku + catatan isolat; jamur: `HASIL BIAKAN JAMUR`, `HASIL RESISTENSI ANTIJAMUR`, `Nystatin 1,25 ug/mL ( Sensitive)`, tanpa label bakteri | `PASS` | 8/8 |
| Harness dokumen final (5 kasus) | QR = 1 gambar (PK dan Mikrobiologi), nomor dokumen + versi di kaki, tanpa tanda air, token tidak tercetak, alamat verifikasi kosong ditolak | `PASS` | 5/5 |
| Harness `LockForEditing` (6 kasus) | Tanpa sandi: terbuka, terenkripsi, `/P -1340` — cetak ya; ubah, salin, anotasi, isi formulir, susun **tidak**. Bersandi `04031978`: tanpa sandi ditolak, dengan sandi terbuka. Berkas temporer 0 tersisa. **Kontrol negatif:** pola publik `DocumentOperation.Encrypt` (Payroll) → `/P -1332`, bit ubah menyala | `PASS` | 6/6 |
| Harness tanpa N+1 + dua halaman (5 kasus) | Pembaca: 8 kueri untuk 3 hasil, 7 untuk 70 hasil; Mikrobiologi 5 kueri. 70 baris → 2 halaman; kop, identitas, tanda air di tiap halaman; judul kolom berulang; `Halaman : 2 / 2`; pengesah hanya di halaman terakhir | `PASS` | 5/5 |
| Harness atribut, registry, filter izin sungguhan (8 kasus) | Route, tag, `GET` template, `LabExamination : Read`, `[Authorize]`; `PermissionRegistryValidator` lulus; tidak ada aksi `LabPatientResult`; `AccessPermissionFilter` + `AccessPermissionService` sungguhan: tanpa kebijakan `403`, berkebijakan lolos | `PASS` | 8/8 — total **61/61** |
| Pemeriksaan visual PDF (dibaca sebagai gambar halaman) | Tata letak PK, Mikrobiologi, final ber-QR terbaca; tanda air tidak menutupi data | `PASS` (pelaksana) | Lampiran |
| Kecocokan tampilan dengan lembar lapangan `LAB-EVD-005` | Menunggu pemilik modul | `NOT RUN` | Bagian 6 |
| HTTP devYoga | Tidak dijalankan — backend yang sedang berjalan (PID 6792, dijalankan 09.52 dari `bin` 09.47) bukan milik sesi ini dan memuat versi awal task ini sebelum perbaikan qpdf | `NOT RUN` | Bagian 7 |

Harness: proyek konsol di scratchpad sesi (`be105h`), SQLite in-memory, FK nonaktif, PdfPig untuk membaca teks/gambar/
izin PDF. Basis data bersama tidak disentuh.

## 6. Acceptance criteria, Definition of Done, dan butir pemeriksaan tampilan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-358`: *Preview Hasil* dapat dibuka petugas sebelum gerbang terbuka; bertanda air *BELUM FINAL — bukan untuk pasien*; tidak tersedia untuk dikirim | Terpenuhi (harness) | Tidak melewati gerbang; tanda air tiap halaman; tanpa QR/nomor; tidak disimpan |
| `VAL-180` | Terpenuhi | `409` `DisciplineNotSupported` / `NothingReleased` dengan pesan kontrak |
| `T-S17-03` lulus | Terpenuhi (harness) | 14/14 |
| Contoh PDF *Preview* PK dan Mikrobiologi dilampirkan | Terpenuhi | [`BE-LAB-105-lampiran/`](BE-LAB-105-lampiran/) |
| Kecocokan tampilan dengan lembar lapangan | **Terpenuhi** 2026-12-03 — diterima pemilik modul apa adanya (bagian 8) | Daftar di bawah |

**Lampiran** (data samaran, dibangkitkan harness):

| Berkas | Isi |
| --- | --- |
| `BE-LAB-105-preview-patologi-klinik.pdf` | PK sebagian dirilis — `H`, `L`, `*`, satu pemeriksaan tertunda |
| `BE-LAB-105-preview-mikrobiologi-bakteri.pdf` | Bakteri, difusi cakram, zona `0` |
| `BE-LAB-105-preview-mikrobiologi-jamur.pdf` | Jamur, MIC bersatuan |
| `BE-LAB-105-preview-dua-halaman.pdf` | 70 baris — kop dan identitas berulang |
| `BE-LAB-105-final-contoh-patologi-klinik.pdf`, `…-mikrobiologi.pdf` | Bentuk final ber-QR yang akan dipakai `BE-LAB-106` |

**Butir yang perlu dicocokkan pemilik modul dengan lembar lapangan** — seluruhnya pilihan tampilan pelaksana, bukan
keputusan kontrak; mengubahnya cukup di renderer:

| No | Pilihan saat ini | Lembar lapangan |
| ---: | --- | --- |
| 1 | PK memakai tata letak modern berhuruf proporsional | PK bergaya matriks titik |
| 2 | Angka berkoma desimal `id-ID`, nol di belakang dibuang (`16,3`, rujukan `13 - 16`) | PK `16.3` (titik); Mikrobiologi `1,25` (koma) |
| 3 | `NO. TRANS.` dan `NO. MUTASI` **tidak** dicetak | Ada di PK — artinya belum diputuskan (`PRD1-OPEN-01`) |
| 4 | Kop: nama, alamat, telepon, surel dari master situs utama HR; **tanpa logo dan tanpa lambang KARS** (tidak ada sumber berkas logo di master) | Logo kiri, lambang akreditasi kanan |
| 5 | Hasil pilihan di luar rujukan ditandai `*`, dengan baris legenda `H`/`L`/`*` | Lapangan hanya memperlihatkan `H` |
| 6 | Kalimat anjuran Mikrobiologi: *Bila ada hal yang perlu ditanyakan mengenai hasil ini, mohon menghubungi kembali dokter pengirim.* — **bunyi karangan** | Bunyi persisnya tidak tercatat di `LAB-EVD-005` |
| 7 | Blok identitas Mikrobiologi ikut memuat *Tgl. Lahir* | Tidak ada di Mikrobiologi |
| 8 | Biakan tanpa isolat: *HASIL BIAKAN : Negatif — tidak ada pertumbuhan* | Varian kultur steril belum pernah dilihat (`LAB-OPEN-039`) |
| 9 | QR di kop dokumen **final** kedua disiplin (`LAB-DEC-140`, `284`) | Lapangan: QR hanya di PK |
| 10 | Tanggal Terima = penerimaan fisik paling awal (`LAB-DEC-118`); Tanggal Selesai = selesai order, atau sebelum *Selesai* = pernyataan selesai hasil terakhir; jam `HH:mm` WIB | Sesuai `LAB-EVD-006` |
| 11 | Unit: `Rawat Inap (VVIP / VVIP 907)`; dokter: dokter kunjungan, cadangan dokter perujuk | `RAWAT INAP, (VVIP/ VVIP 907)` |
| 12 | PK: kotak kanan memuat *Tgl. Cetak* + label dan nama konsultan; baris *Konsultan:* juga di bawah kop | Lapangan: baris konsultan di bawah kop; stempel dan tanda tangan basah |
| 13 | Nilai kritis tidak ditandai | Tertahan `LAB-SIGN-001` (`S5`) |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | **Temuan keamanan pada pola reuse.** Opsi 256-bit publik QuestPDF 2026.7.1 tidak memuat izin *modify*; qpdf lalu membiarkan bit "ubah dokumen" menyala (`/P -1332`) — PDF yang "dikunci" pola Payroll **tetap dapat disunting**. `LockForEditing` karena itu memanggil mesin qpdf bawaan QuestPDF (`QuestPDF.Qpdf.QpdfAPI.ExecuteJob`, internal, lewat refleksi) dengan `"modify": "none"` → `/P -1340`. Fail-closed: bila API itu hilang pada versi paket lain, penguncian **gagal**, tidak pernah menyajikan berkas tanpa kunci; uji harness memeriksa bit izinnya. **Slip gaji Payroll memiliki celah yang sama** — di luar scope, tidak disentuh; perlu disampaikan ke pemilik Payroll |
| Masalah yang diketahui | (1) **Backend yang sedang berjalan** (PID 6792, dijalankan 09.52 dari `bin` hasil build 09.47) memuat versi awal task ini: *Preview* di sana akan `500` (`qpdf` menolak sandi `null`). Build berikutnya sesudah proses itu berhenti memperbarui `bin`. (2) Kontrak 46.3 menulis `AnatomicPathology`; nama enum `AnatomicalPathology` (sudah dicatat `BE-LAB-104`). (3) Rujukan pilihan diambil dari pilihan normal yang **masih ada** pada batas itu — pilihan normal yang dihapus sesudah hasil disimpan tidak tercetak (pilihan yang dipakai hasil tetap terbaca) |
| Risiko tersisa | Sedang: tampilan belum dicocokkan pemilik modul (bagian 6). Rendah: refleksi ke API internal QuestPDF terkunci pada versi paket di csproj |
| Perubahan sampingan | Nol |
| Interupsi | `NONE`. Build harness sempat gagal karena (a) berkas `Logs/…20261106.json` hilang di tengah salin konten, lalu (b) `bin/…/QuilvianSystemBackend.dll` dikunci PID 6792 — diatasi dengan `-p:BuildProjectReferences=false` + DLL dari `obj`, dan build verifikasi ke folder keluaran scratchpad. Proses itu **tidak** dihentikan |
| Status Git | Baru: `LabPatientResultContentReader.cs`, `LabPatientResultPdfRenderer.cs`, `LabPatientResultDocumentService.cs`, `LabPatientResultController.cs`, laporan ini, `BE-LAB-105-lampiran/` (6 PDF). Diubah: `LabExaminationService.cs`, `Program.cs`, `roadmap/backend-roadmap.md`, `roadmap/traceability.md`. Tanpa commit |
| Langkah berikutnya | (1) Pemilik modul mencocokkan lampiran dengan lembar lapangan (bagian 6). (2) `BE-LAB-106` — terbit versi, arsip privat, gerbang, ringkasan, cetak/unduh — memakai `RenderFinal`, `LockForEditing`, dan `LabPatientResultContentReader`. Migration `BE-LAB-104` ke devYoga tetap menunggu instruksi pemilik (`MVP-17e` no. 1) |

## 8. Susulan 2026-12-03 — keputusan pemilik modul atas tampilan

Yoga Aji Pratama selaku pemilik modul memilih **"Terima apa adanya"** atas ke-13 butir pilihan tampilan pada bagian 6
(ditanyakan 2026-12-03 bersama daftar butir dan letak lampiran). Seluruh butir tetap seperti sekarang; butir yang menunggu
keputusan lain tetap mengikuti penahannya sendiri — `NO. TRANS.`/`NO. MUTASI` (`PRD1-OPEN-01`), varian kultur steril
(`LAB-OPEN-039`), dan penanda nilai kritis (`LAB-SIGN-001`). Bunyi kalimat anjuran Mikrobiologi (butir 6) diterima sebagaimana
tertulis. *Preview* HTTP terhadap devYoga sudah lulus 2026-12-02 (`backend-roadmap.md` 6aw.6). Nol perubahan kode; status naik
ke **Selesai**.
