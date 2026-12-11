# Laporan Perubahan Backend — `PAY-BE-25`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `PAY-BE-25` |
| Judul | Satu aturan kandidat jasa pegawai dipakai klaim otomatis, klaim manual, dan daftar kandidat |
| Slice | Jasa tenaga medis pegawai masuk run otomatis — gelombang `MVP-J2` |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/roadmap/backend-roadmap.md`, bagian *Amandemen 3 Desember 2026* |
| Trace | `FR-PGJ-062`, `FR-PGJ-065`, `FR-PGJ-066`; `PRL-DEC-51`, `PRL-DEC-53`, `MF-DEC-019`, `MF-DEC-021`; `PAY-DES-002`, `PAY-DES-003`, `PAY-DES-004`; validation-matrix J.1–J.4; api-contract amandemen (Penerimaan Jasa Medis) |
| Contract version | Amandemen kontrak payroll-gaji 3 Desember 2026 — `approved` oleh Yasmin |
| Dependency | `BE-MDF-020` ✅ (kolom `PaymentRoute` dan status `Withdrawn` ada di model dan database) |
| Klasifikasi | `MEDIUM` — skor 6: dua modul dibaca (0, satu repository), berkas diperiksa ±15 (1), berkas diubah 2 (0), logika sedang (1), kontrak berubah (2), perilaku query (1), keamanan 0, UI 1 (layar kandidat ikut berubah isinya) |
| Task mode | `BACKEND` (perintah pemilik: "lanjutkan PAY-BE-25 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`), ditambah perubahan `BE-MDF-020`..`025` yang belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. `AutoClaimForRunAsync` belum dipanggil siapa pun sampai `PAY-BE-26`; UAT belum |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `Corporate` / `PayrollManagement` |
| Pemilik / prefix registry | Payroll / `Prl`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — layanan dan DTO intake jasa medis yang sudah ada (`PAY-BE-07`) |
| QBE ID yang berlaku | `QBE-SVC-001` (aturan di Module Service), `QBE-API-001`, `QBE-VAL-001`, `QBE-TXN-001` (penarikan otomatis ikut transaksi pemanggil), `QBE-DTO-001`. Tidak ada entity, konfigurasi, atau tabel baru, jadi `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` tidak berlaku. Tabel Medical Fee hanya dibaca |
| Hak akses | Tidak berubah. Tidak ada controller yang disentuh: daftar `PayrollMedicalFeeIntake:Read`, klaim `PayrollMedicalFeeIntake:Claim` |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sejak Medical Fee menetapkan jalur bayar (`BE-MDF-023`), jasa pegawai tidak lagi diserahkan ke Finance dan berhenti di
status `Approved` dengan jalur `PAYROLL` atau `HELD`. Payroll belum mengenali jalur itu:

- **Klaim manual** menolak setiap hasil jasa yang punya catatan penyerahan, **termasuk yang sudah ditarik** lewat
  Alihkan Jasa Pegawai ke Payroll (`BE-MDF-024`). Jasa pegawai lama yang ditarik tidak bisa dibayar lewat gaji.
- **Klaim manual juga menerima** hasil jasa tanpa penyerahan apa pun, tanpa melihat jalurnya. Jasa mitra berjalur
  `FINANCE_AP` yang kebetulan belum punya penyerahan dapat ikut terbayar dua kali.
- **Layar kandidat** menampilkan jasa pegawai sebagai "Belum memiliki jalur bayar", padahal jalurnya sudah ditetapkan.
- **Catatan pajak** "PPh 21 atas jasa medis belum dihitung otomatis (NEEDS CONFIRMATION)" tidak lagi benar sejak
  `PRL-DEC-51` disetujui.
- **Penarikan otomatis** saat run dihitung (`PAY-DES-001`) belum ada.

## 2. Proses bisnis

### 2.1 Aturan kandidat (PAY-DES-002)

Satu hasil jasa boleh diambil Payroll ke sebuah run bila **seluruh** syarat ini terpenuhi:

| No | Syarat | Contoh yang ditolak |
| ---: | --- | --- |
| 1 | Jalur `PAYROLL` atau `HELD` | Jasa dr. Budi (mitra) berjalur `FINANCE_AP` → "Jasa ini dibayar lewat Finance." |
| 2 | Tidak punya penyerahan Finance aktif; penyerahan `Withdrawn` atau terhapus tidak menghalangi | Penyerahan lama `Created` yang belum ditarik |
| 3 | Status `Approved` | Hasil jasa `HandedOff` |
| 4 | Disetujui sebelum batas waktu perhitungan | — |
| 5 | Nilai akhir lebih dari Rp 0 | Hasil jasa Rp 0 setelah koreksi |
| 6 | Belum punya klaim aktif (bukan `Cancelled`/`Rejected`) | Jasa yang sudah masuk run November |
| 7 | Penerimanya (`WorkforceProfileId`) adalah penerima run itu | Pegawai yang belum punya profil payroll aktif |

**Contoh:** run November 2027 dihitung 20 November. Jasa Oktober dr. Sari Rp 25.000.000 (`PAYROLL`) dan jasa Oktober
dr. Dodi Rp 9.000.000 (`HELD`, profil payroll aktif sejak 10 November) memenuhi ketujuh syarat. Keduanya menjadi input
`MFI-SF-202710-DOC-0007` dan `MFI-SF-202710-DOC-0011` berstatus `Approved`. Jasa dr. Budi (`FINANCE_AP`) tidak diambil.

Aturan yang sama dipakai di tiga tempat:

| Pemakai | Cara memakai |
| --- | --- |
| Penarikan otomatis `AutoClaimForRunAsync` (dipanggil `PAY-BE-26`) | Kueri database dengan syarat 1–6, lalu syarat 7 per penerima run |
| Klaim manual `ClaimAsync` (koreksi) | Pemeriksaan per baris `GetCandidateRejection` (syarat 1–5), ditambah klaim yang ada dan penerima run |
| Daftar kandidat `GetCandidatesAsync` | `pathState` dan `canClaim` diturunkan dari aturan yang sama |

### 2.2 Penarikan otomatis

`AutoClaimForRunAsync(run, aktor)`:

1. Menolak dipanggil di luar transaksi (`InvalidOperationException`), karena wajib berjalan di dalam transaksi
   perhitungan run.
2. Mengumpulkan kandidat milik penerima run. Tanpa kandidat: selesai, komponen tidak diperiksa.
3. Saklar `MedicalFeePayrollPathEnabled` mati: tidak ada yang diambil. Jumlah kandidat dikembalikan sebagai
   `PendingWhilePathDisabledCount`, dasar peringatan di detail run (`PAY-BE-26`).
4. Komponen `MEDICAL_SERVICE_FEE` diperiksa: harus ada, aktif, `Earning`, dan kena pajak. Bila tidak:
   `422` "Komponen jasa tenaga medis (MEDICAL_SERVICE_FEE) harus aktif, bertipe penghasilan, dan kena pajak sebelum run
   dihitung." (J.1). Seluruh perhitungan batal, tidak ada perubahan.
5. Satu input `MFI-…` per kandidat, disimpan di transaksi pemanggil supaya terbaca oleh perhitungan penghasilan
   sesudahnya.
6. Hasil: jumlah dan nilai yang diambil.

**Aman diulang:** hitung ulang run yang sama tidak menggandakan, karena jasa yang sudah punya klaim aktif bukan
kandidat lagi (syarat 6), dan indeks unik klaim aktif per hasil jasa menjadi penjaga terakhir (`UAT-24`).

### 2.3 Posisi jalur di daftar kandidat

Ditentukan berurutan; yang pertama cocok dipakai:

| Urutan | Keadaan | `pathState` | Penjelasan di layar |
| ---: | --- | --- | --- |
| 1 | Ada klaim aktif | `PAYROLL_PATH_CLAIMED` | Dibayar bersama gaji |
| 2 | Penyerahan Finance aktif `Failed` | `AP_PATH_FAILED` | Ditolak Finance; bila pegawai, tarik lewat Medical Fee |
| 2 | Penyerahan Finance aktif lainnya | `AP_PATH_ACTIVE` | Sudah diserahkan ke Finance |
| 3 | Jalur `FINANCE_AP` tanpa penyerahan aktif | `FINANCE_AP_ROUTE` **baru** | Dibayar Finance (bukan pegawai) |
| 4 | Jalur `PAYROLL`/`HELD`, penerima punya profil payroll aktif | `NO_PATH_YET` | Diambil otomatis saat run gaji penerima dihitung |
| 5 | Jalur `PAYROLL`/`HELD`, penerima tanpa profil payroll aktif | `HELD_NO_PAYROLL_PROFILE` **baru** | Ditahan sampai profil payroll aktif |
| 6 | Tanpa jalur dan tanpa penyerahan aktif | `NO_PATH_NOT_PAYROLL_PAYEE` | Belum memiliki jalur bayar dari Medical Fee |

`canClaim` hanya `true` bila saklar menyala, keadaannya `NO_PATH_YET`, dan baris itu lolos aturan kandidat.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `payroll-gaji/02-backend-architecture.md` §12, `contracts/api-contract.md` dan `validation-matrix.md` (amandemen), `04-prd-to-mvp.md` UAT-23..27 | Desain dan kontrak |
| `PayrollMedicalFeeIntakeService.cs`, `PayrollMedicalFeeDtos.cs`, `PayrollMedicalFeeIntakeController.cs` | Perilaku yang ada |
| `PayrollRunService.cs` (`CalculateAsync`, `CancelAsync`, `MoveManualInputsAsync`), `PayrollTransactionRunner.cs`, `PayrollControllerSupport.cs` | Titik panggil `PAY-BE-26`, transaksi, pemetaan `PayrollRunValidationException` → `422` |
| `MstPayrollComponent.cs`, `PrlPayrollVariableInput.cs` + konfigurasinya, `PrlPayrollRunEmployee.cs`, `PayrollPolicyOptions.cs` | Kolom komponen, indeks unik, panjang `InputNumber` |
| `MdfServiceFee.cs`, `MdfFinanceHandoff.cs` (konstanta jalur dan status) | Rujukan baca-saja ke Medical Fee |
| Frontend `payroll-medical-fee-view.jsx`, `payroll-medical-fee-claim-modal.jsx`, `payroll-medical-fee-utils.js` | Dampak penghapusan `taxNote` dan isi `policyNote` |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/PayrollManagement/Services/PayrollMedicalFeeIntakeService.cs` | Aturan kandidat bersama (`CandidateFeesQuery`, `GetCandidateRejection`, `HasActiveFinanceHandoff`); `AutoClaimForRunAsync` baru; `ClaimAsync` memakai aturan itu (menolak `FINANCE_AP`, menerima `Withdrawn`); `ResolvePathState` untuk daftar kandidat; pemeriksaan komponen kena pajak bersama (`LoadTaxableMedicalFeeComponentIdAsync`); penomoran klaim `NextClaimNumber`; `TaxNote` dihapus; `PolicyNote` diperbarui dan `ActivePathNote` baru |
| `Areas/Corporate/PayrollManagement/DTOs/PayrollMedicalFeeDtos.cs` | `PayrollMedicalFeePathStates.HeldNoPayrollProfile` dan `FinanceApRoute`; `PayrollMedicalFeeIntakeResponse.TaxNote` dihapus; DTO baru `PayrollMedicalFeeAutoClaimResponse` (`ClaimedCount`, `ClaimedAmount`, `PendingWhilePathDisabledCount`) untuk `PAY-BE-26`; keterangan diperbarui |

Kedua berkas tetap CRLF seperti semula.

### 3.3 Delta terhadap kontrak

| No | Delta | Alasan |
| --- | --- | --- |
| D1 | Pemeriksaan komponen kena pajak (J.1) ditempatkan di layanan intake, bukan di `PayrollRunService` | Komponen dibutuhkan untuk membuat input; satu pemeriksa dipakai penarikan otomatis dan klaim manual. Klaim manual kini juga menolak komponen yang tidak kena pajak (invariant 3: jasa tidak pernah dibayar tanpa PPh 21). `PAY-BE-26` cukup memanggil; `422` sudah dipetakan `PayrollControllerSupport` |
| D2 | Nomor klaim diberi akhiran `-2`, `-3`, … bila `MFI-<nomor jasa>` sudah dipakai klaim yang dibatalkan | Indeks unik `InputNumber` juga mencakup baris `Cancelled`, sehingga klaim ulang dengan nomor sama akan gagal |
| D3 | `policyNote` berisi `ActivePathNote` saat saklar menyala, `PolicyNote` saat mati; tidak ada lagi teks "NEEDS CONFIRMATION" | Layar Payroll menampilkan `policyNote` pada kedua keadaan dan jatuh ke pesan "NEEDS CONFIRMATION" bila kosong |
| D4 | `taxNote` dihapus dari respons **klaim** (`POST`), bukan dari daftar | Kontrak menyebut daftar kandidat, tetapi field itu hanya ada pada respons klaim. Frontend membacanya secara opsional, jadi tidak ada yang rusak |
| D5 | Hasil jasa tanpa jalur tidak lagi dapat diklaim | Mengikuti syarat 1 `PAY-DES-002`; sebelumnya klaim manual menerimanya |
| D6 | Penarikan otomatis tidak menulis audit sendiri | Audit sesudah komit menjadi tanggung jawab `PAY-BE-26` (jumlah dan nilai dimasukkan ke audit perhitungan run), supaya tidak ada catatan "diambil" untuk perhitungan yang batal |

### 3.4 Dampak database dan keamanan

| Hal | Isi |
| --- | --- |
| Database | Tanpa perubahan skema, tanpa migration. Menulis `PrlPayrollVariableInput` seperti klaim manual yang sudah ada. Indeks unik klaim aktif per `SourceId` tetap penjaga satu jalur |
| Batas modul | Medical Fee hanya dibaca (`MdfServiceFee`, `MdfFinanceHandoff`); Payroll tidak menulis tabelnya |
| Keamanan/Auth | Tidak berubah |
| Data sensitif | Nominal jasa pada DTO baru bersifat sensitif, sama seperti DTO intake lain |

## 4. Dokumentasi endpoint

Tidak ada endpoint baru. Dua endpoint yang ada berubah isinya.

### `[Tags("Corporate / Payroll Management / Medical Fee Intake")]`

Base URL: `api/v1/corporate/payroll-management/medical-fee-intake`

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar kandidat: `pathState` bertambah `HELD_NO_PAYROLL_PROFILE` dan `FINANCE_AP_ROUTE`; `canClaim` mengikuti aturan kandidat; `policyNote` diperbarui | `PayrollMedicalFeeIntake : Read` |
| `POST` | `/` | Klaim manual: baris `FINANCE_AP` ditolak "Jasa ini dibayar lewat Finance."; penyerahan `Withdrawn` tidak lagi menghalangi; hasil jasa tanpa jalur ditolak; komponen tidak kena pajak → `422`; `taxNote` dihapus dari respons | `PayrollMedicalFeeIntake : Claim` |

Kode status klaim: `200` (baris ditolak tetap `200` dengan `outcome = Ditolak` per baris, seperti sebelumnya); `400`
run tidak lagi menerima input; `404` run tidak ditemukan; `409` saklar jalur Payroll mati; `422` komponen jasa medis
tidak memenuhi syarat.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (2 berkas) | `Files evaluated: 2`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` | Keluaran checker, dijalankan dua kali (sesudah penulisan dan sesudah suntingan `ActivePathNote`) |
| Keseimbangan kurung | `()` seimbang; `{}` 44/44 (layanan), 50/50 (DTO) | `PASS` | Pemindai lokal |
| Review diff dan scope | 2 berkas: layanan +310/−95 (sebagian besar penyusunan ulang klaim manual), DTO +37. Tidak ada controller, model, atau konfigurasi yang berubah | `PASS` | `git diff --stat` |
| Pemakai `TaxNote` | Tidak ada lagi di backend; frontend membaca `taxNote` opsional | `PASS` | `grep` kedua repository |
| Penelusuran kriteria 1 | `AutoClaimForRunAsync` membuat satu input per kandidat, menolak berjalan tanpa transaksi, menyimpan di transaksi pemanggil | `PASS` (penelusuran kode) | Bagian 2.2 |
| Penelusuran `UAT-24` | Hitung ulang: kandidat mengecualikan klaim aktif → tidak ada input kedua | `PASS` (penelusuran kode) | `CandidateFeesQuery` syarat 6 |
| Penelusuran `UAT-26` | Klaim manual jasa `FINANCE_AP` → baris ditolak "Jasa ini dibayar lewat Finance." | `PASS` (penelusuran kode) | `GetCandidateRejection` baris pertama |
| Penelusuran kriteria 2 (Withdrawn) | Penyerahan `Withdrawn` tidak dihitung aktif → lolos | `PASS` (penelusuran kode) | `HasActiveFinanceHandoff` |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil; keluaran tidak dilampirkan, jadi jumlah warning tidak tercatat |
| UAT-23..27 di lingkungan uji | Tidak dijalankan | `NOT RUN` | Penarikan otomatis baru tersambung di `PAY-BE-26` |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** UAT. `dotnet build` dijalankan pemilik sendiri, bukan agent.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AutoClaimForRunAsync` membuat satu input `MFI-…` per kandidat `PAY-DES-002`, tanpa membuka transaksi sendiri | Terpenuhi di kode | Bagian 2.2; belum dipanggil sampai `PAY-BE-26` |
| (2) Klaim manual menolak `FINANCE_AP` dan menerima penyerahan `Withdrawn` | Terpenuhi di kode | `GetCandidateRejection`, `HasActiveFinanceHandoff` |
| (3) `pathState` `HELD_NO_PAYROLL_PROFILE`, `FINANCE_AP_ROUTE` | Terpenuhi di kode | `PayrollMedicalFeePathStates`, `ResolvePathState` |
| (4) `TaxNote` dihapus | Terpenuhi | Konstanta dan properti DTO dihapus; D4 |
| DoD: kriteria terbukti | **Belum terpenuhi** | Penelusuran kode saja; UAT belum |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui — **penting untuk `PAY-BE-26`** | **Run yang dibatalkan tidak melepas klaim jasa medisnya.** `PayrollRunService.CancelAsync` hanya membatalkan input bersumber *input manual* (`MoveManualInputsAsync` → `ManualInputsOfRun`). Klaim jasa medis pada run itu tetap `Approved`, sehingga jasa tersebut tetap terhitung "sudah diklaim" dan **tidak akan pernah terambil run berikutnya**. Invariant 5 ("perilaku pembatalan input yang sudah ada") dan `UAT-27` bertumpu pada anggapan yang keliru. Saran: `PAY-BE-26` (yang memang menyentuh `PayrollRunService`) ikut membatalkan klaim `MdfServiceFee` milik run saat `CancelAsync`, dengan alasan "Run dibatalkan". Penomoran `-2` pada D2 sudah menyiapkan klaim ulangnya |
| Masalah yang diketahui | Run yang sudah disahkan lalu **dibalik** (reversal) juga tidak melepas klaim. Apakah jasa itu dibayar ulang di run lain adalah keputusan bisnis yang belum ada (**NEEDS BUSINESS DECISION**) |
| Risiko tersisa | Dua run berbeda yang dihitung bersamaan untuk penerima yang sama dapat berebut hasil jasa yang sama. Indeks unik klaim aktif menolak yang kedua (simpanan gagal, seluruh perhitungan itu batal), jadi tidak ada pembayaran ganda; petugas cukup menghitung ulang |
| Dampak frontend | `FE-PGJ-11` perlu label untuk `HELD_NO_PAYROLL_PROFILE` dan `FINANCE_AP_ROUTE`, serta judul peringatan layar yang masih berbunyi "NEEDS CONFIRMATION" |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` layanan dan DTO intake Payroll; ditambah perubahan slice Medical Fee yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) `PAY-BE-26`: panggil `AutoClaimForRunAsync` di `CalculateAsync` sesudah `SeedEmployeesAsync`, pasang `medicalFeeAutoClaim` di detail run, audit sesudah komit, dan lepaskan klaim jasa medis saat run dibatalkan. (3) `PAY-BE-27`: nyalakan saklar dan pastikan komponen kena pajak |
