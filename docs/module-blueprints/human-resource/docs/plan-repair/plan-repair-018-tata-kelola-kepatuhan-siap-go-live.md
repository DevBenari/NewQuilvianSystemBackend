# PLAN-REPAIR-018 — Tata Kelola & Kepatuhan siap go-live

| Field | Nilai |
| --- | --- |
| Tanggal | 2 Desember 2026 |
| Modul | Sumber Daya Manusia › Tata Kelola & Kepatuhan — Kompetensi & Kredensial, Pemantauan Kinerja Klinis, Hubungan Industrial & Terminasi, K3RS (29 layar) |
| Ditemukan saat | Uji go-live atas permintaan pengguna ("lakukan testing pada menu menu yang ada di Tata Kelola & Kepatuhan, untuk kesiapan go live di gunakan client") |
| Planning asal | — (uji layar yang sudah berjalan); test case: [TEST_CASE_TATA_KELOLA_KEPATUHAN.md](../../testing/TEST_CASE_TATA_KELOLA_KEPATUHAN.md) |
| Repository terdampak | QuilvianSystemFrontendDev (`HamzahV2`, HEAD `e74de8cab`), NewQuilvianSystemBackend (`MHamzah`, HEAD `3583d289`) |
| Status | **Selesai, lulus uji ulang 3 Desember 2026** (putaran 1: M1–M10, A1–A6, K1; putaran 2: M11–M13). Backend dibangun ulang & dijalankan agen di `:7184` atas permintaan pengguna: API **90/90**, sapuan 0 FAIL, unit test backend 18/18. Putaran 2 belum di-commit |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Semua penyebab di bawah **sudah ada di HEAD** (belum ada perubahan kode sebelum uji). Menu Kompetensi & Kredensial
dilaporkan selesai oleh agent lain 19 Nov 2026 dengan catatan "LIVE UAT BLOCKED" — uji ini adalah uji nyata pertamanya.

---

## 1. Register

### 1a. Putaran 1 — dikerjakan tanpa menunggu (perbaikan perilaku endpoint/layar yang sudah ada)

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Membuka **rapor OPPE**, menghitung ulang dari SIMRS, dan membuka **penugasan FPPE** selalu 500 walau datanya ada (EF mencari kolom `HrdOppeStaffEvaluationId` / `HrdFppeEngagementId` yang tidak ada di DB) | P0 | Relasi `HasOne(...).WithMany(e => e.EvaluationDetails / CaseLogs)` agar EF tidak membuat FK bayangan kedua; tanpa migration (kolom memang tidak ada) | ✅ |
| M2 | K3RS: **setiap penolakan menjadi 500 "Terjadi kesalahan pada server"** — pegawai/data tidak ditemukan (14 aksi), aturan bisnis (vaksin kedaluwarsa, PEP > 72 jam, tanggal pembatasan terbalik, Hiperkes kosong); tab **Kesehatan Saya** 500 untuk akun tanpa data pegawai; **Cek Kunci Jadwal** 500 (DateTime tanpa zona) | P1 | Filter galat domain HR (`HrSafeError.IsDomain`) di 6 controller K3RS → 404/400/403 dengan pesan; pesan khusus "akun belum terhubung dengan data pegawai" di `my-health` & lapor CITO; tanggal shift dinormalkan UTC per hari; awalan "[HARD-STOP K3RS INT-HR-89]:" dibuang dari pesan | ✅ |
| M3 | **Tindak Disiplin: SP tanpa BAP dan tanpa persetujuan direktur tetap tersimpan**, untuk pegawai yang tidak ada sekalipun (API-72 → 201); BAP acak lolos sampai gagal FK | P1 | Backend: pegawai wajib ada; tanpa BAP wajib `IsDirectorApprovedBypass`; BAP wajib ada & milik pegawai yang sama → 400/404 | ✅ |
| M4 | Kalkulator Rapor Komposit: profil yang tidak ada tetap dapat rapor ("Dokter Terkait") dan **putusan sidang tersimpan** (API-56 → 201, nama "Dokter Target"); kirim ulang SIMRS untuk putusan yang tidak ada → 500 | P1 | Rapor & putusan: profil wajib ada → 404; dispatch: tidak ditemukan → 404 | ✅ |
| M5 | Form menerima isian yang pasti ditolak server: uraian insiden < 50 karakter, waktu insiden di masa depan, tim pemeriksa 1 orang, skorsing > 180 hari, resign < 30 hari pemberitahuan, PB bukan PDF, nomor praktik SIP teks bebas (server hanya SIP-1/2/3), vaksin kedaluwarsa | P2 | Aturan backend disalin ke validasi form (pesan sama), "Nomor Praktik di Faskes" jadi pilihan SIP-1/SIP-2/SIP-3 | ✅ |
| M6 | 16 modal form 430 px dengan label rata tengah (F-M01–F-M16) | P4 | `modalClassName={hrStyles.formModal}` (pola PLAN-REPAIR-014 M11) + teks pengantar `modalIntro` | ✅ |
| M7 | 7 layar kosong (hanya judul) untuk akun tanpa izin: Dashboard OPPE, Tindak Disiplin, Skorsing, Exit Clearance, Pembatasan Tugas, Imunisasi, KAK/PAK | P4 | Pesan "Anda belum memiliki hak …" saat izin termuat dan tidak ada | ✅ |
| M8 | Judul layar ≠ label menu di 21 layar ("Verifikasi Sumber Primer (PSV)" vs "Data STR/ SIP", "Surat Peringatan" vs "Tindak Disiplin", …); eyebrow 8 versi; info "belum tersedia di server" | P4 | Judul ikut label menu (prop `title` dari `page.jsx`, view dipakai juga rute /admin & /portal); eyebrow "Sumber Daya Manusia › Tata Kelola & Kepatuhan"; kalimat "server" diganti | ✅ |
| M9 | Pesan server memuat kode aturan di tengah kalimat ("… sesuai aturan VR-EMP-04.") — util lama hanya membuang kode dalam kurung | P4 | Pola "sesuai (aturan|ketentuan) <kode>" ikut dibuang di `stripInternalRuleCodes` & `stripInternalRuleCode` | ✅ |
| M10 | **Lapor tertusuk jarum CITO selalu gagal untuk semua pengguna**: controller mengirim ID akun sebagai ID pegawai (`NeedleStickEmergencyController.cs:69-70`), pencarian `MstEmployee` selalu kosong → 500 (ditemukan saat mengerjakan M2) | P0 | Pelapor = `User.ResolveEmployeeId()` (klaim `employee_id`); akun tanpa data pegawai → 404 dengan pesan | ✅ |

### 1b. Disetujui pengguna 2 Desember 2026 (endpoint/DTO baru, format surat, penulisan DB)

| No | Masalah | Perbaikan | Status |
| --- | --- | --- | :---: |
| A1 | **Pemantauan Proctoring FPPE** dan **Sidang Pleno FPPE** buntu bila dibuka dari menu: tidak ada daftar penugasan; layar hanya bisa dibuka dengan `?engagementId=` dari tautan | Endpoint baru `GET fppe/engagements?search&status&pageNumber&pageSize` (izin `FppeFocusedEvaluation : Read`) + tabel penugasan di kedua layar; klik baris membuka rincian | ✅ |
| A2 | **Dashboard OPPE** untuk komite hanya menampilkan "evaluasi yang ditugaskan kepada saya"; komite tidak bisa melihat rapor seluruh dokter dalam satu periode | Endpoint baru `GET oppe/staff-evaluations?periodId&search&status&pageNumber&pageSize` + tabel rapor per periode | ✅ |
| A3 | **Data STR/ SIP** tidak punya daftar lintas pegawai; HR harus memilih tenaga kesehatan satu per satu | Endpoint baru `GET credentialing/licenses?search&licenseType&psvStatus&pageNumber&pageSize` + tabel seluruh STR/SIP; panel per pegawai tetap | ✅ |
| A4 | **Pelanggaran**: daftar tanpa kolom pegawai karena DTO insiden tidak membawa nama | Tambah `EmployeeName`, `EmployeeCode` di DTO daftar & rincian insiden + kolom Pegawai | ✅ |
| A5 | **Status Kredensial** membuka Meja Kerja Mitra Bestari; petugas SDM dengan izin menu (`SpkRkkIssuance : Read`) yang bukan Mitra Bestari hanya melihat "tidak memiliki hak menilai" | Tambah tabel "Status Permohonan Kredensial" memakai endpoint yang **sudah ada** `GET credentialing/applications`; worklist penilaian tetap untuk Mitra Bestari | ✅ |
| A6 | Nomor Teguran Lisan tercetak "VerbalWarning/HRD/11/2026/0002" | Awalan "TL/HRD/…" untuk Teguran Lisan; SP 1–3 tetap "SP1/HRD/…" (nomor lama tidak diubah) | ✅ |
| K1 | Uji API tanpa sengaja menyimpan 2 baris (karena bug M3/M4): putusan rekredensial `0cc4842b-45b8-4a37-ad6a-a402740c5da6` (profil fiktif) dan SP `cf4ab674-60eb-4614-b13d-dd5e95bb8655` "SP1/HRD/12/2026/0001" (pegawai fiktif) | Hapus kedua baris (skrip `tkk-1202-hapus-sampah.py --dry/--yes`) | ✅ |
| K2 | Putusan banding SP belum ada di backend (banding hanya tercatat) | Di luar cakupan go-live ini; Plan & Repair terpisah bila klien memakai banding | ⛔ |

✅ selesai & teruji · ⛔ di luar cakupan

---

## 2. Rincian masalah

### M1 — Rapor OPPE & penugasan FPPE selalu 500

- **Gejala:** API-32 `GET oppe/staff-evaluations/{id}`, API-62 `aggregate-simrs`, API-34 `GET fppe/engagements/{id}` → 500. Log: `42703: column h1.HrdOppeStaffEvaluationId does not exist` (12× sejak Nov) dan `column h0.HrdFppeEngagementId does not exist` (6×).
- **Penyebab:** `Repositories/Configurations/.../HrdOppeStaffEvaluationDetailConfiguration.cs:27-28` dan `HrdFppeCaseLogConfiguration.cs:34-35` memakai `.WithMany()` tanpa navigasi, padahal induk punya koleksi `EvaluationDetails` / `CaseLogs`. EF membuat relasi kedua untuk koleksi itu dengan FK bayangan; `Include(x => x.EvaluationDetails)` membaca kolom yang tidak ada.
- **Contoh di rumah sakit:** Ketua KSM Bedah membuka rapor OPPE dr. A untuk difinalkan → galat; proctor FPPE membuka penugasan dokter baru → galat. Seluruh alur OPPE/FPPE tidak bisa dipakai.
- **Perbaikan:** `.WithMany(e => e.EvaluationDetails)` dan `.WithMany(e => e.CaseLogs)`. DB tidak berubah.

### M2 — K3RS: penolakan menjadi 500

- **Gejala:** API-38–40, 43, 90–101 → 500 "Terjadi kesalahan pada server."; sapuan: tab Kesehatan Saya 500.
- **Penyebab:** 6 controller `OccupationalHealthManagement/Controllers/*.cs` tidak punya `catch` (0 dari 20 `throw new KeyNotFoundException`, juga `InvalidOperationException`/`ArgumentException` di service); `GlobalExceptionMiddleware.Describe` menjawab semua itu 500. `WorkRestrictionService.cs:138` membandingkan `shiftDate` (Kind Unspecified dari query) dengan kolom `timestamptz` → Npgsql menolak.
- **Contoh:** perawat K3RS mencatat vaksin dengan ED yang sudah lewat → "kesalahan pada server", padahal maksudnya "vaksin sudah kedaluwarsa".
- **Perbaikan:** `HrDomainExceptionFilterAttribute` (Shared/HumanResource/Helpers) memetakan galat domain (`HrSafeError.IsDomain`) ke 404 (`KeyNotFoundException`), 403 (`UnauthorizedAccessException`), 400 (lainnya); dipasang di 6 controller K3RS. `my-health` & `report-cito` menjawab 404 "Akun Anda belum terhubung dengan data pegawai …" bila pegawai tidak ada. `ValidateScheduleAsync` memakai rentang hari UTC.

### M3 — SP tanpa BAP / pegawai fiktif tersimpan

- **Bukti:** API-72 `POST disciplinary/sanctions {employeeId: acak, investigationId: null, isDirectorApprovedBypass: false}` → 201, baris `cf4ab674-…` tersimpan.
- **Penyebab:** `DisciplinarySanctionService.cs:20-108` hanya memeriksa Just Culture bila BAP ada; tidak memeriksa pegawai, keberadaan BAP, kepemilikan BAP, maupun aturan "tanpa BAP wajib persetujuan direktur" (aturan ini hanya ada di layar, `relations-sanctions-view.jsx:110-116`).
- **Perbaikan:** pegawai wajib ada (`MstEmployee`); `InvestigationId` kosong → wajib `IsDirectorApprovedBypass`; BAP diisi → wajib ada dan insidennya milik pegawai yang sama.

### M4 — Rapor komposit & putusan untuk profil fiktif

- **Bukti:** API-31 200 "Dokter Terkait"; API-56 201 putusan `0cc4842b-…` "Dokter Target"; API-57 500 "Terjadi kegagalan saat transmisi ke SIMRS: Putusan … tidak ditemukan".
- **Penyebab:** `RecredentialingQualityService.cs:57-63, 265-271` memakai nama cadangan bila profil tidak ada; `RecredentialingQualityController.cs:191-194` membungkus galat domain dispatch menjadi 500.
- **Perbaikan:** profil tidak ada → `KeyNotFoundException` → 404; dispatch `KeyNotFoundException` → 404.

### M5 — Validasi form ≠ aturan backend

| Layar / form | Aturan backend | Berkas FE |
| --- | --- | --- |
| Pelanggaran › Laporkan | uraian ≥ 50 karakter; tanggal tidak di masa depan (`DisciplinaryIncidentService.cs:25-33`) | `relations-incidents-view.jsx:135-141` |
| Pelanggaran › Mulai Investigasi | ≥ 2 pemeriksa, dipisah koma (`DisciplinaryInvestigationService.cs:30-34`) | `relations-incidents-view.jsx:142-145` |
| Skorsing | ≤ 180 hari (`DisciplinarySuspensionService.cs:24-28`) | `relations-suspensions-view.jsx:74-81` |
| PHK | resign sukarela: pemberitahuan ≥ 30 hari (`EmployeeSeparationService.cs:39-45`) | `relations-separations-view.jsx:147-155` |
| Bipartit › Kesepakatan | tautan berakhiran `.pdf` (`BipartiteForumService.cs:131-134`) | `relations-bipartite-view.jsx:113` |
| Data STR/ SIP › Daftarkan | `SipFaskesPracticeNumber` ∈ SIP-1/2/3 (`CredentialLicenseDtos.cs:37`) | `credentialing-psv-dashboard-view.jsx:261` |
| Imunisasi › Catat Vaksinasi | ED tidak boleh sebelum tanggal pemberian (`StaffVaccinationService.cs:41`) | `ohs-vaccinations-view.jsx:155-161` |

### M6–M9 — tampilan & bahasa

- **M6:** baseline F-M01–F-M16 lebar 430 px, label `center` (`modal-confirm.css` mengunci 430 px; `size="lg"` tidak berpengaruh).
- **M7:** view tidak punya cabang "izin termuat & tidak berhak" (`relations-sanctions-view.jsx`, `relations-suspensions-view.jsx`, `clinical-oppe-dashboard-view.jsx`, `exit-clearance-list-view.jsx`, `ohs-work-restrictions-view.jsx`, `ohs-vaccinations-view.jsx`, `ohs-injuries-view.jsx`).
- **M8:** judul diketik tetap di view; beberapa view dipakai juga di `/admin/*` dan `/portal/*`, jadi judul dikirim lewat prop dari `page.jsx` menu ini.
- **M9:** `internal-rule-code-utils.js` dan `hr-api-utils.js` hanya membuang kode di dalam kurung / di awal kalimat.

---

## 3. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata (2 Des 2026) |
| ---: | --- | --- | --- |
| 1 | API langsung (`TKK_FIXED_BACKEND=1 tkk-1202-02-api.mjs`) terhadap backend hasil build perbaikan | Tanpa 500; tanpa 201 untuk data fiktif | Putaran 1: **87/90**; sesudah putaran 2: **90/90 PASS** (8 kasus baru endpoint A1–A4 termasuk). DB dev dicek: 0 baris uji tersimpan |
| 2 | Form (`tkk-1202-04-form.mjs`) | F-M 17/17, F-V semua PASS | **25/25 PASS** (baseline 1/23) |
| 3 | Izin (`tkk-1202-03-izin.mjs bukanAtasan_nonAdmin 1`) | 30/30 | **30/30 PASS** (baseline 23/30; skrip kini menunggu layar siap) |
| 4 | Daftar baru A1–A5 (`tkk-1202-06-daftar.mjs`, GET ditiru) + ponsel 390 px (`tkk-1202-05-mobile.mjs`) | Semua PASS | Daftar **6/6 PASS** (D01 Proctoring, D02 antrean Pleno `readyForPlenary=true`, D03 rapor OPPE per periode, D04 STR/SIP + saring SIP, D05 kolom Pegawai, D06 Status Permohonan Kredensial); ponsel **29/29 PASS** (diuji setelah galat sidebar sesi lain dibereskan 16.48) |
| 5 | ESLint + pemeriksa CSS berkas berubah | Tanpa temuan baru | ESLint **0 galat, 0 peringatan** (70+ berkas FE) |
| 6 | Unit test FE dibanding HEAD | Tidak ada regresi | Sekarang 156 gagal vs HEAD 195; 6 "calon regresi" bukan dari perubahan ini (4 berkas uji sidebar gagal dimuat oleh galat sidebar sesi lain; 2 uji membaca berkas backend yang tidak ada di salinan HEAD) |
| 7 | Build backend ke folder scratch + unit test backend | Berhasil | Build **0 galat** (25 menit, `%TEMP%\qbe-tkk-1202`); unit test **17/17 PASS** (`TataKelolaKepatuhanRepair018Tests` 8 + `RecredentialingSimrsDispatchTests` 6 + `RadiationDoseThresholdTests` 3) |
| 8 | `npm run build` frontend | Berhasil | **`✓ Compiled successfully`**, exit 0 |

---

## 4. Putaran 2 (3 Desember 2026, atas permintaan pengguna "anda yang jalankan saja uji ulang dan lakukan perbaikan")

Backend dibangun ulang di tempat (`bin/Debug`, DLL 3 Des 09.17) dan dijalankan agen di `:7184` (`dotnet run --no-build`); frontend `next dev` `:3000`. Kedua repo sudah di-commit pengguna sebelum putaran ini (BE `ec4f47b8`, FE `c80215f2a`).

Uji ulang putaran 1 terhadap backend nyata: API **87/90 PASS** (baseline 55/82) — tidak ada lagi 500, tidak ada data fiktif tersimpan (API-56/72 ditolak 404), endpoint A1–A3 200, daftar & rincian insiden membawa nama pegawai (A4). Sapuan superadmin 41 pemeriksaan **0 FAIL** (tab Kesehatan Saya kini 404 dengan pesan, bukan 500). Tiga sisa API bukan 500 dan tidak menyimpan data, tetapi kodenya keliru → putaran 2:

| No | Masalah (yang terlihat) | Prioritas | Penyebab | Perbaikan | Status |
| --- | --- | :---: | --- | --- | :---: |
| M11 | Inisialisasi staf periode OPPE & hitung ulang SIMRS untuk data yang tidak ada → 400 (seharusnya 404) | P4 | `OppeOngoingEvaluationController.cs` memetakan semua galat domain (termasuk `KeyNotFoundException`) ke 400 di 7 aksi | `catch (KeyNotFoundException)` → 404 sebelum penangkap umum di 7 aksi | ✅ |
| M12 | Ajukan PHK untuk pegawai yang tidak ada → 409 "merujuk data lain yang tidak ada" (pesan umum basis data) | P4 | `EmployeeSeparationService.InitiateSeparationAsync` tidak memeriksa pegawai; baru FK yang menolak | Pegawai wajib ada → 404 "Pegawai yang dipilih tidak ditemukan…"; controller memetakan ke 404 | ✅ |
| M13 | Tab Kesehatan Saya untuk akun tanpa data pegawai tampil sebagai kotak merah (galat) | P5 | `ohs-health-records-view.jsx` memakai varian `danger` untuk semua pesan | Pesan "belum terhubung" ditampilkan sebagai peringatan (kuning) | ✅ |

Catatan sesuai desain (bukan masalah): judul "Sertifikasi Kompetensi" dan "Persyaratan Jabatan" mengikuti menu lain yang memakai alamat sama (Pengembangan & Kinerja › Registri Portofolio e-Sertifikat; Master Data › Kompetensi).

### Uji ulang putaran 2

| No | Pemeriksaan | Hasil nyata (3 Des 2026) |
| ---: | --- | --- |
| 1 | Build backend di tempat (`bin/Debug`) | 0 galat (14 menit), DLL 09.54; backend `:7184` dijalankan agen |
| 2 | Unit test backend (`TkkHrTests`: Repair018 9 + Recredentialing 6 + RadiationDose 3) | **18/18 PASS** (uji baru M12) |
| 3 | API langsung | **90/90 PASS** (API-61/62 kini 404; API-80 kini 404 "Pegawai yang dipilih tidak ditemukan") |
| 4 | Sapuan superadmin 29 layar, backend nyata | **41 pemeriksaan, 0 FAIL** |
| 5 | Daftar baru A1–A5 (`tkk-1202-06-daftar.mjs`) | **6/6 PASS** |
| 6 | Kesehatan Saya akun tanpa data pegawai (`tkk-1202-07-kesehatan-saya.mjs`) | **PASS** — peringatan kuning (`role="status"`) |
| 7 | ESLint `ohs-health-records-view.jsx` | 0 masalah |

Catatan: jalur sukses lapor CITO (M10) dengan akun berdata pegawai tidak dijalankan di DB dev karena akan menulis insiden nyata; perbaikan dibuktikan lewat kode, jalur 404, dan unit test filter.
