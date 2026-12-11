# PLAN-REPAIR-016 — Kompensasi & Kesejahteraan siap go-live

| Field | Nilai |
| --- | --- |
| Tanggal | 2 Desember 2026 |
| Modul | Sumber Daya Manusia › Kompensasi & Kesejahteraan — Data Penggajian Pegawai + Manajemen Manfaat (Benefits), 10 layar |
| Ditemukan saat | Uji go-live atas permintaan pengguna ("lakukan testing pada menu Kompensasi & Kesejahteraan untuk kesiapan go live dan digunakan client") |
| Planning asal | — (uji layar yang sudah berjalan); test case: [TEST_CASE_KOMPENSASI_KESEJAHTERAAN.md](../../testing/TEST_CASE_KOMPENSASI_KESEJAHTERAAN.md) |
| Repository terdampak | QuilvianSystemFrontendDev (`HamzahV2`, HEAD `4e033d7c5`), NewQuilvianSystemBackend (`MHamzah`, HEAD `bbe157da`) |
| Status | **Selesai, lulus uji ulang 2 Desember 2026** (putaran 1: M1–M10, M12; putaran 2: M11, M13, M14 atas keputusan pengguna). M4/M9/M11 backend terbukti lewat unit test **dan** di backend `:7184` yang dibangun ulang pengguna (DLL 2 Des 13.54, proses 14.11): B01 PASS, API 30/30 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Semua penyebab di bawah **sudah ada di HEAD** (belum ada perubahan kode sebelum uji).

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Enrollment Benefit Pegawai › tab Tanggungan › **Daftarkan Tanggungan**: memilih anggota keluarga memicu galat JavaScript `setDependentFormErrors is not defined` | P0 | Hook mengembalikan fungsi penghapus galat isian; tampilan memakainya | ✅ |
| M2 | Katalog Paket: diskon tarif staf **12,5% tersimpan 100%**; plafon di atas Rp1 miliar lolos layar lalu ditolak server tanpa penjelasan | P0 | Isian diskon memakai `hrDecimalField` (2 desimal) + pesan 0–100; plafon paket & plafon khusus golongan diberi batas Rp1.000.000.000 seperti DTO | ✅ |
| M3 | Dasbor Analitik Manfaat menghitung kepesertaan dari tabel lama `TrxEmployeeInsuranceEnrollment` yang tidak pernah diisi kode mana pun → **selalu 0** walau HR sudah mendaftarkan pegawai; kartu "Serapan Plafon — Belum tersedia di server" | P1 | Kartu kepesertaan memakai ringkasan `employee-benefit-enrollments/summary` (sumber layar Enrollment Benefit Pegawai); kartu "server" dihapus | ✅ |
| M4 | Buku Besar & Hak Berobat: pegawai yang **belum terdaftar** tetap tampil plafon Rp15.000.000, sisa Rp15.000.000, "Kelas 1", diskon 30%; enrollment yang dibaca diambil sembarang (bisa yang dibatalkan); tanggungan memakai nama paket/kelas/diskon tetap | P1 | Backend memilih enrollment Aktif → Disetujui → terbaru (tanpa Dibatalkan/Berakhir); tanpa enrollment → angka 0 dan teks kosong; kelas kamar dari aturan golongan paket bila seragam, selain itu kosong; tanggungan mengikuti paket enrollment induknya; layar menyembunyikan kartu plafon bila pegawai belum terdaftar | ✅ |
| M5 | Verifikasi Tanggungan: alasan tolak "Tidak sah" (9 karakter) bisa dikirim, padahal server mewajibkan ≥15 karakter | P2 | Validasi 15 karakter + hitungan karakter di modal | ✅ |
| M6 | Pesan galat dari 6 layar benefit lama (`/api/hr-benefits/*`) tidak disaring dari kode aturan internal ("(VR-BEN-25)") | P2 | Tambah pola `/hr-benefits/` ke `HR_API_PATTERNS` | ✅ |
| M7 | 13 modal form di menu ini 430 px dengan label rata tengah; kalimat penjelasan (`message`) hilang karena modal berisi form — termasuk penjelasan "benefit aktif otomatis pada tanggal mulai" saat Setujui | P4 | `modalClassName={hrStyles.formModal / formModalWide}` + teks pengantar `modalIntro` di dalam isi modal | ✅ |
| M8 | Teks: eyebrow/breadcrumb 5 versi ("Administrasi Kepegawaian", "Benefit Karyawan", "Human Resource", "Human Resource — Benefit Management"); judul Dasbor & Buku Besar ≠ label menu; catatan Payroll menunjuk "Administrasi Kepegawaian > Data Penggajian Pegawai"; status Inggris "'Active'" di alasan tidak berhak | P4 | Eyebrow seragam "Sumber Daya Manusia › Kompensasi & Kesejahteraan"; judul mengikuti label menu; path di catatan Payroll diperbarui; status diterjemahkan | ✅ |
| M9 | Verifikasi Tanggungan: kolom **Unit** selalu "-" (backend mengisi `"-"` tetap) | P4 | Backend mengisi dari `WorkforceProfile.PrimaryDepartment.DepartmentName` | ✅ |
| M10 | Verifikasi Tanggungan: plafon tanggungan dikosongkan ("Kosongkan untuk mengikuti paket pegawai") ternyata disimpan **Rp10.000.000 tetap** oleh server | P1 | Plafon tanggungan wajib diisi (> 0) di layar, keterangan menyesatkan dihapus (sama dengan layar Enrollment v1 yang sudah mewajibkan plafon) | ✅ |

| M11 | Buku Besar › **Penyesuaian Saldo selalu gagal saat disimpan**: baris mutasi `ManualAdjustment` / `EMPLOYEE` melanggar CHECK DB (`MovementType` hanya `USE`/`RETURN`, `BenefitPersonKind` hanya `ENROLLMENT`/`DEPENDENT`, `Amount > 0`) | P1 | Keputusan K4: tombol & modal dihapus, catatan koreksi lewat Billing, server menolak dengan 400 + pesan jelas (putaran 2) | ✅ |
| M12 | Mutasi buku besar dari kasir (`USE`/`RETURN`) tampil kode mentah di Buku Besar; di Enrollment › Buku Mutasi Plafon pemakaian tampil **+Rp** (seharusnya −Rp), pemakaian pegawai tertulis "Tanggungan", saringan "Pemakaian" mengirim `USAGE` sehingga selalu kosong | P1 | Peta label & tanda nominal memakai `USE`/`RETURN` dan `ENROLLMENT`/`DEPENDENT`; opsi saringan hanya Pemakaian/Pengembalian | ✅ |

**Ringkasan: 14 dari 14 perbaikan selesai (M13–M14 = putaran 2, bagian 5).**

Keputusan yang **menunggu pengguna** (tidak dikerjakan di putaran ini):

| No | Keputusan | Rekomendasi |
| --- | --- | --- |
| K1 | Menu "Kepesertaan Asuransi Pegawai" membaca tabel `TrxEmployeeInsuranceEnrollment` yang tidak pernah diisi; layar ini akan selalu kosong dan membingungkan di samping "Enrollment Benefit Pegawai" | Sembunyikan dari menu; alamat lama dialihkan ke Enrollment Benefit Pegawai |
| K2 | Label menu "Enrollment Benefit Pegawai" berbahasa campuran | Ganti menjadi "Kepesertaan Benefit Pegawai" bila K1 disetujui |
| K3 | Data dasar RS: Katalog Paket 0 baris, penetapan gaji 0/65 pegawai, rekening terverifikasi 0 | Diisi HR sebelum go-live (bukan perubahan kode) |
| K4 | M11 Penyesuaian Saldo tidak cocok dengan skema buku besar baru (hanya `USE`/`RETURN`) | Untuk go-live: nonaktifkan tombol + pesan jelas di server; koreksi tagihan lewat retur/pembatalan di Billing (otomatis `RETURN`). Alternatif: migration menambah jenis `ADJUSTMENT` (butuh izin migration) |
| K5 | `YearEndBenefitExpiryWorker` menulis `YearEndExpiryReset`/`AnnualAllocation`/`EMPLOYEE` → akan gagal CHECK yang sama pada pergantian tahun (1 Jan 2027); `DeductBalanceAsync` (`HospitalCareUsage`) juga, tetapi tidak dipakai layar | Plan & Repair terpisah sebelum 31 Desember 2026 (di luar menu ini) |

---

## 2. Rincian masalah

### M1 — Daftarkan Tanggungan crash

- **Gejala:** V07 — memilih "Salsa Santoso" di dialog Daftarkan Tanggungan → `pageerror: setDependentFormErrors is not defined`.
- **Penyebab:** `employee-benefit-enrollment-detail-view.jsx:656` memanggil `setDependentFormErrors`, tetapi hook `use-employee-benefit-enrollment-detail.js:97` hanya mengembalikan `dependentFormErrors` (setter tidak diekspor, tidak didestrukturisasi di view baris 101).
- **Contoh di rumah sakit:** perawat baru menikah minta suaminya ditanggung; HR memilih nama suami → layar galat, tanggungan tidak bisa didaftarkan.
- **Perbaikan:** hook mengekspor `clearDependentFormError(field)`; view memanggilnya.
- **Berkas:** `src/lib/hooks/hr/benefit/use-employee-benefit-enrollment-detail.js`, `src/components/view/hr/benefit/employee-benefit-enrollment-detail-view.jsx`.

### M2 — Diskon desimal & batas plafon

- **Gejala:** K04 — ketik `12.5` di Diskon Tarif Staf → isian menjadi `100`.
- **Penyebab:** `BenefitPlanFormModal.jsx:132` memakai `BaseInputField type:"number"` (normalizer bilangan bulat lalu dijepit `max:100`; jebakan yang sama dengan PLAN-REPAIR-014 M5). DTO `BenefitPlanDtos.cs:53,56` menerima desimal 0–100 dan plafon `Range(0, 1000000000)`; layar tidak punya batas atas plafon (`BenefitPlanFormModal.jsx:131`, `GradeEligibilityDrawer.jsx` plafon khusus).
- **Contoh di rumah sakit:** HR menetapkan diskon staf 12,5% untuk rawat jalan → tersimpan 100%, kasir menggratiskan semua tagihan staf.
- **Perbaikan:** `hrDecimalField` + `parseHrDecimal` untuk diskon; pesan "Diskon harus 0–100%"; plafon > 1.000.000.000 → pesan "Plafon maksimal Rp1.000.000.000".
- **Berkas:** `src/components/features/hr/benefits/BenefitPlanFormModal.jsx`, `src/components/features/hr/benefits/GradeEligibilityDrawer.jsx`.

### M3 — Dasbor menghitung tabel yang salah

- **Gejala:** D01 — 5 enrollment (3 aktif) di layar Enrollment Benefit Pegawai, dasbor tetap 0 / 0.
- **Penyebab:** `benefits-dashboard-view.jsx:31-37` memanggil `benefitsService.getEnrollments` (`GET /hr-benefits/enrollments` → `BenefitEnrollmentService.cs:62` `TrxEmployeeInsuranceEnrollments`). Tabel itu tidak pernah di-`Add` di seluruh backend (grep `TrxEmployeeInsuranceEnrollment` di luar Migrations: hanya baca). Data kepesertaan nyata ada di `TrxEmployeeBenefitEnrollment` (`EmployeeBenefitEnrollmentController` `GET summary` → `{ total, byStatus[] }`). Kartu "Serapan Plafon Tahunan — Belum tersedia di server" (baris 81) placeholder.
- **Perbaikan:** kartu Total / Aktif / Menunggu Persetujuan / Disetujui (menunggu tanggal mulai) dari `EmployeeBenefitEnrollmentService.getSummary` dengan izin `EmployeeBenefitEnrollment : Read`; kartu serapan dihapus; menu Dasbor juga terbuka untuk izin `EmployeeBenefitEnrollment : Read`.
- **Berkas:** `src/components/view/hr/benefits/benefits-dashboard-view.jsx`, `src/lib/constants/hr/benefits/benefits-constants.js` (izin), `src/utils/menu-sidebar/menu-items.jsx` (izin menu Dasbor).

### M4 — Hak berobat dengan angka karangan

- **Gejala:** B01 — Amanda Fitriani (belum terdaftar): "Tidak berhak", tetapi Plafon Rp15.000.000, Sisa Rp15.000.000, Hak Kelas Kamar "Kelas 1", Diskon 30%, paket "Subsidi Berobat Internal RS Quilvian". API-20: profil acak → `inpatientRoomClass: "Kelas 1"`.
- **Penyebab:** `BenefitInHouseService.cs:120-127` `FirstOrDefaultAsync` tanpa saring status/urutan dan nilai cadangan `15000000m`, `30.00m`, nama paket tetap; `:140` `InpatientRoomClass = "Kelas 1"`; cabang tanggungan `:55,68-70` (10 jt, "Kelas 1", 30%, nama tetap); DTO default `BenefitInHouseAndClaimDtos.cs:27` `"Kelas 1"`. Penyesuaian saldo `:293` juga mengambil enrollment sembarang.
- **Contoh di rumah sakit:** HR mengecek hak berobat perawat yang belum didaftarkan dan melihat plafon Rp15 juta — mengira sudah berhak lalu memberi tahu pegawai.
- **Perbaikan:** satu fungsi pemilih enrollment (Aktif → Disetujui → Diajukan/Draf terbaru; Dibatalkan/Berakhir diabaikan) dipakai inquiry dan penyesuaian saldo; tanpa enrollment → 0 dan null; kelas kamar dari `HrdBenefitGradeEligibility` aktif paket bila hanya satu kelas, selain itu null ("Mengikuti golongan"); tanggungan memakai paket & diskon enrollment induk, plafon miliknya sendiri; status diterjemahkan. Layar: kartu plafon & info paket hanya tampil bila pegawai punya paket. Pemotongan saldo kasir (`DeductBalanceAsync`) tidak disentuh (tidak dipakai layar menu ini) — dicatat sebagai sisa.
- **Berkas:** `Areas/Corporate/HumanResource/BenefitManagement/Services/BenefitInHouseService.cs`, `.../DTOs/BenefitInHouseAndClaimDtos.cs`, `src/components/view/hr/benefits/benefit-inhouse-ledger-view.jsx`.

### M5 — Alasan tolak tanggungan

- **Gejala:** T03 — "Tidak sah" → tombol Tolak aktif, POST terkirim (server akan 400).
- **Penyebab:** `DependentVerificationModal.jsx:35` hanya cek tidak kosong; server `BenefitEnrollmentService.cs:583` `reason.Length < 15`.
- **Perbaikan:** konstanta `MIN_DEPENDENT_REJECTION_REASON = 15`, pesan "Tulis alasan minimal 15 karakter (sekarang n)".
- **Berkas:** `src/components/features/hr/benefits/DependentVerificationModal.jsx`, `src/lib/constants/hr/benefits/benefits-constants.js`.

### M6 — Kode aturan internal di pesan `/hr-benefits`

- **Penyebab:** `utils/hr/internal-rule-code-utils.js:63-67` hanya mengenal `/v1/corporate/human-resource/`, `/v1/corporate/hrd/`, `/v1/hrd/`; layar benefit lama memanggil `/hr-benefits/*` (`benefits-service.js:12-14`), sehingga pesan seperti "… (VR-BEN-25)" tampil apa adanya.
- **Perbaikan:** tambah `/\/hr-benefits\//`.
- **Berkas:** `src/utils/hr/internal-rule-code-utils.js`.

### M7 — Modal sempit & kalimat penjelasan hilang

- **Gejala:** K02 430 px rata tengah; E01 430/430/430; V06/V07 430 px tanpa teks pengantar; V04 isi modal Setujui hanya "Catatan (Opsional)" tanpa penjelasan tanggal mulai; C01 rincian klaim 430 px.
- **Penyebab:** `size="lg/xl"` tidak berlaku karena `.region-confirm-modal .modal-dialog` (jebakan ConfirmModal); `confirm-modal.jsx:183` `children ?? message` → `message` tidak tampil bila ada isi.
- **Perbaikan:** `hrStyles.formModal` (640 px) untuk form pendek, `formModalWide` (880 px) untuk form/tabel lebar; `message` dipindah ke `<p className={hrStyles.modalIntro}>`.
- **Berkas:** `BenefitPlanFormModal.jsx`, `GradeEligibilityDrawer.jsx`, `DependentVerificationModal.jsx`, `ManualBalanceAdjustmentModal.jsx`, `PolicyNumberModal.jsx`, `ClaimSettlementDrawer.jsx`, `benefit-enrollments-view.jsx`, `cob-claims-workstation-view.jsx`, `employee-benefit-enrollment-detail-view.jsx`.

### M8 — Teks layar

- **Bukti:** TX01–TX10 (`test-with-agy/screenshots/kk-1202/08-teks/hasil.json`).
- **Perbaikan:** eyebrow "Sumber Daya Manusia › Kompensasi & Kesejahteraan" di 10 layar + 3 halaman rincian; judul Dasbor "Dasbor Analitik Manfaat", Buku Besar "Buku Besar & Hak Berobat RS"; `payroll-constants.js:151`, `payroll-data-readiness-constants.js:102` → "Sumber Daya Manusia > Kompensasi & Kesejahteraan > Data Penggajian Pegawai".

### M9 — Kolom Unit kosong

- **Penyebab:** `BenefitEnrollmentService.cs:521` `DepartmentName = "-"`.
- **Perbaikan:** `x.WorkforceProfile.PrimaryDepartment.DepartmentName` (sudah dipakai `WorkforceBenefitOwnerResolver.cs:146`).

### M11 — Penyesuaian Saldo selalu gagal (menunggu keputusan)

- **Gejala:** unit test `Penyesuaian_saldo_mengenai_enrollment_aktif…` → `DbUpdateException: CHECK constraint failed: CK_HrdBenefitBalanceMovement_Balance`. Constraint yang sama ada di DB dev (dibaca dengan `pg_get_constraintdef`, `test-with-agy/scripts/kk-1202-db-ck.sql`): Type `USE|RETURN`, Kind `ENROLLMENT|DEPENDENT`, Amount `> 0`, Reverses wajib untuk `RETURN`.
- **Penyebab:** `BenefitInHouseService.cs` `AdjustLedgerBalanceAsync` menulis `MovementType = "ManualAdjustment"`, `BenefitPersonKind = "EMPLOYEE"`, `Amount` bisa negatif — semantik buku besar lama; skema `HrdBenefitBalanceMovementConfiguration.cs:15-31` sudah diganti ke model pemakaian/retur billing (`EmployeeBenefitBalanceService`). Sudah ada di HEAD.
- **Contoh di rumah sakit:** HR ingin mengembalikan Rp250.000 yang terpotong ganda di kasir → tombol Simpan berujung galat server; saldo tidak berubah.
- **Perbaikan (putaran 2, keputusan K4):** fitur dinonaktifkan — lihat bagian 5.

### M12 — Kode mutasi buku besar tidak dikenali layar

- **Gejala:** V09 (sebelum perbaikan, dari kode): `movement-table-columns.jsx:71` `isDeduction = movementType === "USAGE"` → mutasi `USE` diberi tanda `+`; `:61` `benefitPersonKind === "EMPLOYEE"` → `ENROLLMENT` tertulis "Tanggungan"; `employee-benefit-enrollment-detail-view.jsx:49-55` saringan `ALLOCATION/USAGE/ADJUSTMENT`; `benefits-constants.js` `LEDGER_MOVEMENT` tanpa `USE`/`RETURN`.
- **Penyebab:** backend `HrBenefitConstants.cs:96-108` `BenefitPersonKinds { ENROLLMENT, DEPENDENT }`, `BenefitMovementTypes { USE, RETURN }`.
- **Perbaikan:** `MOVEMENT_TYPE_BADGE_MAP.use`, tanda nominal `USE|USAGE`, label pemilik `ENROLLMENT|EMPLOYEE`, saringan `USE`/`RETURN`, `LEDGER_MOVEMENT.USE/RETURN`.
- **Berkas:** `movement-table-columns.jsx`, `employee-benefit-enrollment-constants.js`, `employee-benefit-enrollment-detail-view.jsx`, `benefits-constants.js`.

### M10 — Plafon tanggungan 10 jt diam-diam

- **Penyebab:** `DependentVerificationModal.jsx:83` "Kosongkan untuk mengikuti paket pegawai" mengirim `null`; server `BenefitEnrollmentService.cs:609` `request.CoverageLimitAmount ?? 10000000m`.
- **Perbaikan:** plafon wajib > 0 saat menyetujui (pesan "Isi plafon tanggungan"); keterangan menyesatkan dihapus. Alternatif (tidak dipilih): server menyalin plafon enrollment induk — mengubah aturan bisnis.

---

## 3. Sebelum → sesudah

```text
Hak Berobat — pegawai belum terdaftar
Sebelum                                   Sesudah
Amanda Fitriani        [Tidak Berhak]     Amanda Fitriani             [Tidak Berhak]
Plafon Rp15.000.000  Sisa Rp15.000.000    ⓘ Pegawai belum terdaftar pada paket berobat RS.
Kelas 1 · Diskon 30%                        Daftarkan lewat Enrollment Benefit Pegawai.

Dasbor Analitik Manfaat (5 enrollment, 3 aktif)
Sebelum: Total 0 · Aktif 0 · Menunggu Aktivasi 0 · Serapan Plafon "- Belum tersedia di server"
Sesudah: Total 5 · Aktif 3 · Menunggu Persetujuan 1 · Disetujui 1 (menunggu tanggal mulai)
```

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Kasus yang tadi gagal (K02, K04, T03, E01, D01, V06, V07, C01-lebar, TX02) | PASS | **9/9 PASS** |
| 1b | B01 (pegawai nyata belum terdaftar, backend `:7184`) | PASS sesudah backend dijalankan ulang | **Masih FAIL** — `:7184` berjalan dari build lama (`dotnet run --no-build` milik pengguna). Jawaban backend baru ditiru di **B01m: PASS**; logika backend dibuktikan unit test (baris 6) |
| 2 | Kasus baru M12: V09 (Buku Mutasi Plafon), B05 (Buku Besar) | PASS | **2/2 PASS** |
| 3 | Kasus lain di berkas yang sama | PASS | Benefit lama 18/19 (hanya B01), Enrollment 9/9, Angsuran/Piutang/Penggajian/COB 6/6, sapuan superadmin 12/12, izin `bukanAtasan_nonAdmin` 11/11, teks 10/10, ponsel 390 px 10/10, API 30/30 (sebelum perbaikan; tidak menulis DB) |
| 4 | ESLint + pemeriksa CSS untuk berkas berubah | Tanpa temuan baru | ESLint **0 error / 0 warning** (27 berkas); pemeriksa CSS **0 temuan** (20 JSX) |
| 5 | Unit test FE dibanding HEAD | Tidak ada regresi | Sekarang 5.814 test: 5.656 lulus / 158 gagal; HEAD: 5.653 / 161. **0 test gagal sekarang yang lulus di HEAD** (3 selisih = berkas akar `next.config.js`/`version.json` tidak ikut salinan HEAD) |
| 6 | Unit test backend baru `BenefitInHouseCoverageTests` (SQLite memori) | PASS | **6/6 PASS** (pegawai tanpa paket, enrollment Aktif vs Dibatalkan, kelas kamar seragam/beragam, tanggungan ikut paket induk, penyesuaian tanpa paket ditolak, unit di antrean tanggungan) |
| 7 | `npm run build` | Berhasil | **✓ Compiled successfully**, exit 0 |
| 8 | Build backend ke `%TEMP%\qbe-kk-1202` | Berhasil | **Build succeeded**, 0 galat (27 menit) |

---

## 5. Putaran 2 — keputusan pengguna (2 Desember 2026)

Pengguna: "ikuti rekomendasi Anda untuk K1, K2, K4, K5". Putaran 1 sudah di-commit pengguna (FE `a18ed0d9e`, BE `548bc6fe`). K5 dikerjakan di [PLAN-REPAIR-017](plan-repair-017-reset-plafon-benefit-akhir-tahun.md).

| No | Keputusan | Perbaikan | Status |
| --- | --- | --- | :---: |
| M13 (K1) | Sembunyikan "Kepesertaan Asuransi Pegawai" | Butir menu `corporateBenefitEnrollments` dihapus; `/corporate/hrd/benefits/enrollments` menjadi pengalih ke `/hr/benefit/enrollments` (pola PLAN-REPAIR-012 M15); view `benefit-enrollments-view.jsx` & `PolicyNumberModal.jsx` dihapus karena tidak dipakai lagi; `BENEFIT_ROUTES.enrollments` menunjuk alamat baru; test menu 206→205 butir, 204→203 alamat, Kompensasi 10→9, manifest 141→140; test BPJS tidak lagi mendaftar dua berkas yang dihapus | ✅ |
| M14 (K2) | Label "Kepesertaan Benefit Pegawai" | Label menu, judul layar & rincian, tombol, teks konfirmasi/toast/kosong: "Enrollment" → "Kepesertaan" (key menu, alamat, dan kontrak API tidak berubah) | ✅ |
| M11 (K4) | Nonaktifkan Penyesuaian Saldo | Tombol & `ManualBalanceAdjustmentModal.jsx` dihapus dari Buku Besar; layar memberi catatan koreksi lewat pembatalan/retur tagihan di Billing; backend `AdjustLedgerBalanceAsync` menolak dengan 400 + pesan jelas (bukan 500 karena CHECK); unit test disesuaikan | ✅ |

### Uji ulang putaran 2

| No | Pemeriksaan | Hasil nyata |
| ---: | --- | --- |
| 1 | E01 alamat lama `/corporate/hrd/benefits/enrollments` → mendarat di `/hr/benefit/enrollments`, judul "Kepesertaan Benefit Pegawai", tautan & label menu lama tidak ada | **PASS** |
| 2 | B03 Buku Besar tanpa tombol Penyesuaian Saldo + catatan koreksi lewat Billing | **PASS** |
| 3 | Skenario Benefit lama (K01–K06, T01–T04, B01m, B02, B05, D01) | **15/16 PASS** — B01 masih FAIL hanya karena backend `:7184` berjalan dari `bin` 1 Des 22.29 (direstart 10.01 tanpa build ulang); T01 sempat FAIL karena halaman belum selesai dimuat saat CPU dipakai build backend, ulang: PASS |
| 4 | Kepesertaan Benefit Pegawai V01–V09 (tombol "+ Tambah Kepesertaan Benefit Pegawai") | **9/9 PASS** |
| 5 | Sapuan P0 superadmin (9 menu + modal/rincian) | **11/11 PASS** |
| 6 | Izin `bukanAtasan_nonAdmin` (sidebar + 9 alamat langsung) | **10/10 PASS** |
| 7 | Teks 9 layar (judul = label menu, eyebrow seragam, tanpa server/kode aturan) | **9/9 PASS** |
| 8 | Ponsel 390 px CSS (akun superadmin) | **9/9 PASS**. **Koreksi:** angka putaran 1 ("10/10") tidak sah — diukur pada lebar 750 px karena profil Chrome uji memakai zoom 90% dan emulasi tidak berlaku; skrip kini mengoreksi lebar dengan `devicePixelRatio` dan selalu login superadmin |
| 9 | Unit test FE penuh dibanding HEAD `a18ed0d9e` | 5.814 test: 5.656 lulus / 158 gagal — **identik dengan HEAD, 0 regresi**. Test yang diubah sengaja: `hr-master-data-sidebar-grouping` (206→205 butir, 204→203 alamat, Kompensasi 10→9, manifest 141→140), `bpjs-feature-deactivation` (dua berkas yang dihapus tidak lagi didaftar) |
| 10 | ESLint (18 berkas) · pemeriksa CSS (9 JSX) | **0 · 0 temuan** |
| 11 | `npm run build` | **✓ Compiled successfully**, rute pengalih `/corporate/hrd/benefits/enrollments` ada |
| 12 | Build backend `%TEMP%\qbe-kk-1202` + unit test (`BenefitInHouseCoverageTests` + `YearEndBenefitResetTests`) | **Build succeeded**; **16/16 PASS** (termasuk "penyesuaian saldo manual ditolak jelas tanpa mengubah saldo atau buku besar") |

### Uji ulang sesudah backend dibangun & dijalankan ulang pengguna (2 Desember 2026, 14.11)

Putaran 2 sudah di-commit pengguna (FE `e74de8cab`, BE `ca2cd85b`).

| No | Pemeriksaan | Hasil nyata |
| ---: | --- | --- |
| 1 | API Hak Berobat Amanda Fitriani (belum terdaftar) | `benefitPlanName: null`, `annualQuotaLimit: 0`, `inpatientRoomClass: null`, diskon 0, alasan "Pegawai belum terdaftar pada paket berobat RS." |
| 2 | API Penyesuaian Saldo | **400** "Penyesuaian saldo manual tidak tersedia… lewat pembatalan atau retur tagihan di Billing" (dulu 500 CHECK) |
| 3 | B01 di browser (pegawai nyata belum terdaftar) | **PASS** — peringatan "Belum ada paket berobat", tanpa plafon/kelas/diskon karangan |
| 4 | Suite API `kk-1202-02-api.mjs` | **30/30 PASS** (API-24 diperbarui ke perilaku K4: 400 + pesan Billing) |
| 5 | Sapuan P0 superadmin | **11/11 PASS** |
