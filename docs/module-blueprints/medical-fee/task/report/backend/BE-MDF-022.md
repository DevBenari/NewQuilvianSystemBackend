# Laporan Perubahan Backend — `BE-MDF-022`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-022` |
| Judul | Sistem menentukan pegawai/bukan pegawai dan jalur bayar dari data HR per tanggal akhir periode |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J01`, `FR-MDF-J03`; `MF-DEC-021`; `MDF-DES-024`; `02-backend-architecture.md` §11.3 (contoh) dan §11.10 invariant 3 dan 5; `MDF-VAL-1.2` 9.4; `MDF-INTEGRATION-1.2` (HR → Medical Fee, Payroll → Medical Fee) |
| Contract version | `MDF-VAL-1.2`, `MDF-INTEGRATION-1.2` — `approved` 3 Desember 2026 |
| Dependency | `BE-MDF-020` ✅ |
| Klasifikasi | `MEDIUM` — logika keputusan baru yang membaca tiga modul (HR, Payroll, Medical Fee); belum dipanggil |
| Task mode | `BACKEND` (perintah pemilik: "mulai BE-MDF-022 tanpa build dotnet automatis") |
| Target tulis | Satu service baru, satu baris registrasi `Program.cs`, laporan ini, baris status roadmap |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | `SELESAI` (8 Desember 2026, **diterima pemilik**) — lihat "Pembaruan 8 Desember 2026" di akhir laporan. Status awal: 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. Satu butir DoD tersisa: pembuktian pada data uji. Sejak `BE-MDF-023` (3 Desember 2026, build lulus oleh pemilik) resolver dipanggil persetujuan periode; buktinya ikut `MDF-UAT-J1`..`J3` di sana. `BE-MDF-023` juga menambah class `MedicalFeePaymentRouteException` ke berkas resolver |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `NEW CODE` (service baru) + `TOUCHED LEGACY` (`Program.cs`, satu baris) |
| QBE ID yang berlaku | Tidak ada entity atau konfigurasi baru, jadi `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` tidak berlaku. Pembacaan lintas modul baca-saja sesuai `MDF-INTEGRATION-1.2` |
| Hak akses | `NOT APPLICABLE` — tidak ada endpoint |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sebelum task ini, Medical Fee tidak punya cara menentukan apakah penerima jasa adalah pegawai yang dibayar bersama gaji
atau bukan pegawai yang dibayar Finance. Akibatnya semua jasa diserahkan ke Finance, dan jasa pegawai tidak pernah
dipotong PPh 21 bersama gajinya. Task ini membangun **penentu jalur** (`MedicalFeePaymentRouteResolver`). Penentu ini
membaca data HR dan Payroll per tanggal akhir periode, lalu menghasilkan jalur `PAYROLL`, `FINANCE_AP`, atau `HELD`
beserta alasannya. Penentu ini belum dipanggil: persetujuan periode (`BE-MDF-023`) dan pengalihan penyerahan lama
(`BE-MDF-024`) yang akan memakainya.

---

## 2. Proses bisnis

| Unsur | Isi |
| --- | --- |
| Tujuan | Setiap hasil jasa mendapat tepat satu jalur bayar yang sesuai status kepegawaian penerimanya **pada tanggal akhir periode**, bukan pada hari periode disetujui |
| Pelaku | Sistem (dipanggil saat persetujuan periode); HR menyiapkan data kepegawaian dan riwayatnya |
| Prasyarat | Flag `IsActiveEmployment` (Status Kepegawaian) dan `IsPayrollEligible` (Tipe Kepegawaian) di master HR benar; perubahan status/tipe dicatat sebagai riwayat kepegawaian bertanggal |
| Aturan | Lihat tabel keputusan di bawah |
| Hasil akhir | Jalur, alasan, dan salinan id status/tipe kepegawaian yang dipakai. Belum disimpan oleh task ini |

### 2.1 Tabel keputusan

Urutan pemeriksaan per hasil jasa. Pemeriksaan pertama yang cocok menentukan jalurnya.

| # | Kondisi | Jalur | Alasan yang dihasilkan |
|---:|---|---|---|
| 1 | Penerima tidak ditemukan di data HR | `HELD` | "Penerima tidak ditemukan di data HR; ditahan sampai data HR dilengkapi" |
| 2 | Status kepegawaian per tanggal akhir periode kosong atau tidak ada di master | `HELD` | "Status kepegawaian per 31 Okt 2027 tidak ditemukan di data HR; ditahan sampai data HR dilengkapi" |
| 3 | Status bukan hubungan kerja aktif (`IsActiveEmployment = false`) | `FINANCE_AP` | "Bukan pegawai per 31 Okt 2027; dibayar Finance" |
| 4 | Tipe kepegawaian kosong atau tidak ada di master | `HELD` | "Tipe kepegawaian per 31 Okt 2027 tidak ditemukan di data HR; ditahan sampai data HR dilengkapi" |
| 5 | Tipe tidak berhak digaji (`IsPayrollEligible = false`) | `FINANCE_AP` | "Bukan pegawai per 31 Okt 2027; dibayar Finance" |
| 6 | Pegawai, profil payroll aktif | `PAYROLL` | "Pegawai per 31 Okt 2027; dibayar bersama gaji" |
| 7 | Pegawai, profil payroll belum aktif | `HELD` | "Pegawai per 31 Okt 2027; profil payroll belum aktif" |

Bila status atau tipe diambil dari riwayat HR, alasan diberi keterangan sumber, misalnya
"Pegawai per 31 Okt 2027 (riwayat HR 15 Okt 2027); dibayar bersama gaji".

### 2.2 Cara membaca status dan tipe per tanggal akhir periode

Status dan tipe dibaca **terpisah**, masing-masing dengan urutan berikut:

| Urutan | Sumber | Contoh (periode berakhir 31 Oktober 2027) |
|---:|---|---|
| a | Baris riwayat kepegawaian terakhir bertanggal ≤ 31 Oktober yang mengisi nilai baru | Rina diangkat pegawai 15 Oktober → status dan tipe dari baris 15 Oktober |
| b | Bila tidak ada: nilai **lama** pada baris riwayat pertama sesudah 31 Oktober | Dodi berubah dari pegawai menjadi mitra 10 November, tanpa riwayat sebelumnya → status lama (pegawai) dari baris 10 November |
| c | Bila tidak ada keduanya: data HR saat ini (master dokter/karyawan) | Sari tidak punya riwayat → data master saat ini |

Baris riwayat yang dihapus, dibatalkan, atau dinonaktifkan tidak dipakai.

### 2.3 Jalur tidak normal

| Kejadian | Perilaku |
| --- | --- |
| Data HR penerima tidak ada atau tidak lengkap | `HELD` — tidak pernah `FINANCE_AP` (`MDF-VAL-1.2` 9.4). Petugas HR melengkapi data, lalu jasa diselesaikan lewat jalur yang ditetapkan `BE-MDF-023`/klaim Payroll |
| Data ganda di master HR untuk satu profil tenaga kerja (anomali) | Dipilih yang aktif, lalu yang terbaru, agar hasil stabil |
| Daftar hasil jasa kosong | Hasil kosong, tanpa kueri ke database |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/PayrollManagement/Services/PayrollMedicalFeeIntakeService.cs` — syarat profil payroll aktif dan cara memetakan penerima ke profil tenaga kerja
- `Areas/Corporate/HumanResource/WorkforceCore/Models/WfpEmploymentHistory.cs` dan konfigurasinya (`EffectiveDate` bertipe kolom `date`)
- `Areas/Corporate/HumanResource/WorkforceCore/Controllers/WfpEmploymentHistoryController.cs` dan `Services/HrdPersonnelActionOrderService.cs` — penulis riwayat (tidak ada yang menonaktifkan baris lama secara otomatis; `IsActive = false` berarti baris dibatalkan manual)
- `MstDoctor`, `MstEmployee`, `MstEmploymentStatus`, `MstEmploymentType`, `PrlPayroll`
- `MdfServiceFee`, `MdfFeePeriod` (`PeriodEnd` bertipe `DateOnly`), `MdfPayeeTypes`
- `MedicalFeeUnresolvedPayeeResolver.cs` (gaya service resolver yang sudah ada)

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Services/MedicalFeePaymentRouteResolver.cs` | **Baru.** Record masukan `MedicalFeePaymentRouteRequest`, record hasil `MedicalFeePaymentRouteResult` (dengan `ApplyTo(fee, waktu)` untuk menyalin lima kolom jalur ke hasil jasa), dan class `MedicalFeePaymentRouteResolver` dengan dua bentuk `ResolveAsync`: per periode (`fees`, `periodEnd`, sesuai class diagram §11.4) dan per baris dengan tanggal akhir periode masing-masing (untuk `BE-MDF-024`, yang penyerahannya bisa berasal dari beberapa periode) |
| `Program.cs` | **Diperbarui.** `builder.Services.AddScoped<MedicalFeePaymentRouteResolver>();` setelah `MedicalFeeUnresolvedPayeeResolver` |

Berkas baru memakai LF tanpa BOM, sama dengan service Medical Fee di folder yang sama; `Program.cs` tetap CRLF.

### 3.3 Kueri yang dijalankan resolver

Jumlah kueri tetap, berapa pun jumlah hasil jasanya. Semuanya `AsNoTracking` dan hanya memilih kolom yang dipakai.

| # | Sumber | Isi | Dilewati bila |
|---:|---|---|---|
| 1 | `MstDoctor` | Dokter menurut `Id` (penerima `Doctor`) atau `WorkforceProfileId` (penerima `Workforce`) | — |
| 2 | `MstEmployee` | Karyawan menurut `WorkforceProfileId` | Tidak ada penerima `Workforce` |
| 3 | `WfpEmploymentHistory` | Riwayat aktif yang mengubah status atau tipe | Tidak ada penerima ditemukan |
| 4 | `MstEmploymentStatus` | `Id`, `IsActiveEmployment` | Tidak ada id status |
| 5 | `MstEmploymentType` | `Id`, `IsPayrollEligible` | Tidak ada id tipe |
| 6 | `PrlPayroll` | Profil aktif: `!IsDelete && IsActive && IsPayrollEligible && PayrollStatus == "Active"` (disalin persis dari `PayrollMedicalFeeIntakeService`) | Tidak ada penerima ditemukan |

### 3.4 Delta terhadap desain

| # | Desain | Yang dibangun | Alasan |
|---:|---|---|---|
| D1 | §11.3 `MDF-DES-024`: riwayat ≤ `PeriodEnd`, "bila tidak ada dari data HR saat ini" | Ditambah langkah **b**: nilai lama pada riwayat pertama sesudah `PeriodEnd`, sebelum jatuh ke data saat ini | Menegakkan invariant 3 (§11.10: jalur dari data per `PeriodEnd`) untuk pegawai yang datanya diimpor tanpa riwayat awal lalu berubah sesudah periode. Tanpa langkah ini, kasus T-111 dengan pola data itu akan salah jalur. Tidak menambah aturan bisnis baru |
| D2 | 9.4: penerima tidak ditemukan → `HELD` | Juga `HELD` bila status atau tipe per tanggal akhir periode kosong atau tidak ada di master | Gagal-tertutup dengan semangat 9.4. Alternatifnya, menganggap data kosong sebagai "bukan pegawai", akan memotong pajak pegawai sebagai bukan pegawai, persis kesalahan yang ingin dicegah slice ini |
| D3 | Contoh Rina §11.3: "Pegawai per 31 Okt 2027 (riwayat HR 15 Okt 2027)" | "Pegawai per 31 Okt 2027 (riwayat HR 15 Okt 2027); dibayar bersama gaji" | Satu pola alasan untuk semua penerima jalur Payroll; tiga contoh lain cocok persis |
| D4 | — | Bila status dan tipe berasal dari sumber berbeda, keterangan ditulis "(status: …; tipe: …)" | Supaya alasan tetap dapat ditelusuri |
| D5 | "Disalin persis, satu sumber bila dapat dipakai bersama" | **Disalin**, bukan dipakai bersama | Memakai satu sumber berarti mengubah berkas Payroll, di luar target tulis task ini. Risiko: dua salinan dapat berbeda bila salah satunya diubah. Keduanya diberi komentar rujukan |

Tidak ada delta kontrak API (task ini tidak menyentuh endpoint).

### 3.5 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `NOT APPLICABLE` |
| Database | Tidak ada perubahan skema; hanya kueri baca |
| Keamanan/Auth | `NOT APPLICABLE`. Alasan tidak memuat nama orang (kamus data §11.1 `PaymentRouteReason` tidak sensitif); id status/tipe kepegawaian yang dikembalikan bertanda sensitif di kamus data dan tidak ditulis ke log |
| Perilaku runtime | Tidak berubah — resolver belum dipanggil di mana pun (pencarian pemakaian hanya menemukan registrasi DI) |

---

## 4. Dokumentasi endpoint

`NOT APPLICABLE` — task ini tidak menyentuh endpoint.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (resolver, `Program.cs`) | `Files evaluated: 2`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` | Keluaran checker, 3 Desember 2026 (dijalankan ulang sesudah perbaikan proyeksi kolom) |
| Keseimbangan kurung C# berkas baru | `{}` 49/49, `()` seimbang, `[]` 8/8 | `PASS` | Pemindai lokal |
| Review diff dan scope | `Program.cs` +1 baris; satu berkas baru; tidak ada model, konfigurasi, DTO, controller, atau migration | `PASS` | `git diff --stat` |
| Pencarian pemanggil `MedicalFeePaymentRouteResolver` | Hanya registrasi di `Program.cs` | `PASS` — tanpa perubahan perilaku | `git grep` |
| Penelusuran contoh §11.3 dan T-108..T-112 | Lihat tabel di bawah | `PASS` (penelusuran kode, bukan eksekusi) | Review kode |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil. Keluaran build tidak dilampirkan, jadi jumlah warning tidak tercatat |
| Uji pada data | Tidak dapat dijalankan: resolver belum punya pemanggil | `NOT RUN` | Dibuktikan lewat `MDF-UAT-J1`..`J3` di `BE-MDF-023` |

**Penelusuran contoh dan kasus uji** (periode berakhir 31 Oktober 2027):

| Kasus | Data | Jalur | Alasan yang dihasilkan | Sesuai? |
| --- | --- | --- | --- | --- |
| §11.3 dr. Sari / T-108 | Status Aktif, tipe PKWTT dari master; profil payroll aktif | `PAYROLL` | "Pegawai per 31 Okt 2027; dibayar bersama gaji" | Ya, persis |
| §11.3 dr. Dodi / T-109 | Sama, tanpa profil payroll | `HELD` | "Pegawai per 31 Okt 2027; profil payroll belum aktif" | Ya, persis |
| §11.3 dr. Budi / T-110 | Status Mitra (`IsActiveEmployment = false`) | `FINANCE_AP` | "Bukan pegawai per 31 Okt 2027; dibayar Finance" | Ya, persis |
| §11.3 Perawat Rina | Riwayat 15 Okt: status Aktif, tipe PKWTT; profil aktif | `PAYROLL` | "Pegawai per 31 Okt 2027 (riwayat HR 15 Okt 2027); dibayar bersama gaji" | Ya, dengan akhiran D3 |
| T-111 | Riwayat 1 Jan 2027 → Aktif; riwayat 10 Nov 2027 → Mitra; master saat ini Mitra | `PAYROLL` | "Pegawai per 31 Okt 2027 (riwayat HR 1 Jan 2027); dibayar bersama gaji" | Ya |
| T-111 (tanpa riwayat awal) | Hanya riwayat 10 Nov 2027: lama Aktif → baru Mitra | `PAYROLL` | "Pegawai per 31 Okt 2027 (status: riwayat HR sebelum perubahan 10 Nov 2027); dibayar bersama gaji" | Ya (D1) |
| T-112 / 9.4 | Penerima tidak ada di master dokter/karyawan | `HELD` | "Penerima tidak ditemukan di data HR; ditahan sampai data HR dilengkapi" | Ya |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** uji pada data (resolver belum dipanggil). `dotnet build` dijalankan pemilik sendiri, bukan agent.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Empat contoh §11.3 menghasilkan jalur dan alasan yang tertulis | Terpenuhi, dengan delta D3 | Penelusuran di bagian 5: tiga persis, Rina dengan akhiran "; dibayar bersama gaji" |
| (2) Riwayat HR ≤ `PeriodEnd` didahulukan atas data saat ini | Terpenuhi | `ResolveAttribute` langkah a → b → c |
| (3) Penerima tak ditemukan → `HELD` | Terpenuhi | `Decide` pemeriksaan pertama; tidak ada cabang yang menghasilkan `FINANCE_AP` tanpa flag HR yang terbaca (D2) |
| (4) Satu kueri per sumber untuk seluruh hasil jasa; `AsNoTracking` | Terpenuhi | Bagian 3.3: paling banyak enam kueri, semuanya `AsNoTracking` |
| DoD: kriteria terbukti pada data uji | **Belum terpenuhi** | Resolver belum dipanggil; pembuktian lewat UAT `BE-MDF-023` |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Flag HR yang salah menghasilkan jalur salah tanpa galat. Gerbang `{FLAG-HR-DIPERIKSA}` masih terbuka (SQL baca-saja di [laporan BE-MDF-021](BE-MDF-021.md) bagian 5) |
| Masalah yang diketahui | **Mantan pegawai tanpa riwayat HR.** Bila HR mengubah status pegawai menjadi keluar langsung di master tanpa mencatat riwayat, data per tanggal akhir periode tidak dapat dipulihkan. Resolver lalu memakai status saat ini dan menjalurkannya `FINANCE_AP` sebagai bukan pegawai. Perlakuan mantan pegawai masih terbuka (`MF-OQ-014`); sampai itu diputuskan, HR perlu selalu mencatat perubahan status sebagai riwayat kepegawaian |
| Risiko tersisa | Syarat profil payroll tersalin di dua tempat (D5) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M Program.cs`; `?? .../Services/MedicalFeePaymentRouteResolver.cs`; ditambah perubahan `BE-MDF-020`/`021` dan dokumen blueprint yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) `BE-MDF-023`: persetujuan periode memanggil resolver, menyimpan jalur lewat `ApplyTo`, dan hanya menyerahkan jalur `FINANCE_AP`. Bukti pada data untuk task ini ikut UAT J1–J3 di sana. (3) `BE-MDF-025` dapat paralel |

## Pembaruan 8 Desember 2026 — status

| Butir | Hasil | Keterangan |
|---|---|---|
| `dotnet build` | `PASS` (dilaporkan pemilik) | *Build succeeded with 626 warning(s) in 306,6s* (8 Desember 2026), dilaporkan pemilik. Agent tidak menjalankan build. Keluaran yang ditempel ke percakapan hanya memuat peringatan CS1573 pada `DTOs/Auth/EffectivePermissionResponse.cs` dan `Filters/AccessPermissionFilter.cs`, yang bukan berkas task ini; jumlah error dan konfigurasi build tidak disebut selain "succeeded". |
| Validasi yang dituntut task dan belum dijalankan | `NOT RUN` | pembuktian pada data uji (`T-108`..`T-112`). Tetap `NOT RUN` sesudah status naik; tidak ada hasil yang dicatat sebagai `PASS` untuk butir ini. |

Status task ini **naik ke ✅ (8 Desember 2026) atas penerimaan pemilik** (permintaan pemilik 8 Desember 2026: "update status task kuning lain di Medical Fee juga"). Ini **bukan** hasil eksekusi validasi yang disebut belum dijalankan: build lulus (laporan pemilik) dan kriteria penerimaan terpenuhi menurut penelusuran source, tetapi pembuktian pada data uji (`T-108`..`T-112`) tetap `NOT RUN`. Bagian di atas yang menyebut `dotnet build` `NOT RUN`, "kode belum dikompilasi", atau status `SEBAGIAN` mencerminkan keadaan saat laporan ini ditulis dan digantikan oleh pembaruan ini.
