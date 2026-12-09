# Laporan Perubahan Backend — `PAY-BE-26`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `PAY-BE-26` |
| Judul | Hitung run mengambil jasa pegawai otomatis dan menolak bila komponen tidak kena pajak |
| Slice | Jasa tenaga medis pegawai masuk run otomatis — gelombang `MVP-J2` |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/roadmap/backend-roadmap.md`, bagian *Amandemen 3 Desember 2026* |
| Trace | `FR-PGJ-062`, `FR-PGJ-063`, `FR-PGJ-064`; `PRL-DEC-51`, `PRL-DEC-53`; `PAY-DES-001`, `PAY-DES-003`, `PAY-DES-004`; invariant 1–5 (`02-backend-architecture.md` §12.4); validation-matrix J.1; api-contract amandemen (`POST payroll-runs/{id}/calculate`) |
| Contract version | Amandemen kontrak payroll-gaji 3 Desember 2026 — `approved` oleh Yasmin |
| Dependency | `PAY-BE-25` 🟡 (aturan kandidat dan `AutoClaimForRunAsync`; build lulus) |
| Klasifikasi | `MEDIUM` — skor 6: berkas diperiksa ±12 (1), berkas diubah 3 (0), logika sedang (1), kontrak berubah (2), perilaku query/persistensi (1), UI satu layar (1) |
| Task mode | `BACKEND` (perintah pemilik: "lanjutkan PAY-BE-26 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`), ditambah perubahan slice yang belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. `UAT-23`..`UAT-25` dan `UAT-27` belum dijalankan |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `Corporate` / `PayrollManagement` |
| Pemilik / prefix registry | Payroll / `Prl`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — `PayrollRunService` (hitung dan batal run) dan DTO detail run yang sudah ada |
| QBE ID yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-TXN-001` (penarikan dan pelepasan klaim di transaksi run), `QBE-LOG-001` (audit hitung dan batal membawa jumlah jasa), `QBE-DTO-001`. Tidak ada entity, konfigurasi, atau tabel baru |
| Hak akses | Tidak berubah: `PayrollRun:Calculate` dan aksi batal run yang sudah ada |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sesudah `PAY-BE-25`, aturan kandidat dan penarikan otomatis sudah ada, tetapi belum ada yang memanggilnya. Jasa pegawai
berjalur Payroll tetap tidak masuk gaji kecuali petugas mengklaimnya satu per satu.

Ada pula cacat lama yang ditemukan saat `PAY-BE-25`: membatalkan run hanya membatalkan input yang diketik petugas.
Klaim jasa medis pada run yang dibatalkan tetap aktif, sehingga jasanya tidak pernah terambil run berikutnya. `UAT-27`
pasti gagal tanpa perbaikan ini.

## 2. Proses bisnis

### 2.1 Menghitung run

**Contoh:** petugas Payroll menekan **Hitung** pada run November 2027 tanggal 20 November.

1. Run diperiksa (versi, status menerima input, periode tidak terkunci) — tidak berubah.
2. Profil payroll baru dibuat otomatis, baris karyawan run dilengkapi, angsuran Finance ditarik — tidak berubah.
3. **Baru:** jasa tenaga medis pegawai diambil otomatis (`AutoClaimForRunAsync`). Jasa Oktober dr. Sari Rp 25.000.000
   (`PAYROLL`) dan dr. Dodi Rp 9.000.000 (`HELD`, profil aktif sejak 10 November) menjadi dua input `MFI-…`.
4. Penghasilan dan PPh 21 dihitung. Kedua jasa ikut sebagai penghasilan variabel kena pajak. Slip dr. Sari:
   gaji Rp 15.000.000 + jasa Rp 25.000.000, PPh 21 dihitung atas Rp 40.000.000.
5. Respons membawa `medicalFeeAutoClaim`: `claimedCount = 2`, `claimedAmount = 34000000`,
   `pendingWhilePathDisabledCount = 0`.

Langkah 3 berada di dalam transaksi perhitungan yang sama dengan langkah 2 dan 4. Bila perhitungan gagal di mana pun,
input jasa ikut batal.

**Jalur tidak normal:**

| Kejadian | Yang terjadi |
| --- | --- |
| Komponen `MEDICAL_SERVICE_FEE` nonaktif, bukan penghasilan, atau tidak kena pajak, dan ada kandidat | `422` "Komponen jasa tenaga medis (MEDICAL_SERVICE_FEE) harus aktif, bertipe penghasilan, dan kena pajak sebelum run dihitung." Seluruh perhitungan batal, tidak ada perubahan (`UAT-25`) |
| Komponen bermasalah tetapi tidak ada kandidat | Perhitungan berjalan biasa; komponen tidak diperiksa |
| Saklar jalur Payroll mati | Tidak ada yang diambil. Peringatan run: "N jasa tenaga medis pegawai menunggu jalur Payroll: saklar … sedang dimatikan, jadi jasa itu tidak ikut run ini."; `pendingWhilePathDisabledCount = N` |
| Hitung ulang run yang sama | Jasa yang sudah diklaim bukan kandidat lagi; tidak ada input kedua (`UAT-24`). `claimedCount` pada respons hitung ulang = 0 |
| Dua run berbeda menghitung penerima yang sama bersamaan | Indeks unik klaim aktif menolak klaim kedua; perhitungan itu batal dan cukup diulang |

### 2.2 Membatalkan run

**Contoh:** run November dibatalkan sebelum disahkan karena salah periode.

1. Input manual yang belum diterapkan dibatalkan — tidak berubah.
2. **Baru:** klaim jasa medis run itu ikut dibatalkan (`InputStatus = Cancelled`, alasan "Run dibatalkan") di
   transaksi yang sama.
3. Saat run pengganti dihitung, jasa dr. Sari dan dr. Dodi menjadi kandidat lagi dan diklaim dengan nomor
   `MFI-…-2`, karena nomor dasarnya masih terpakai klaim yang dibatalkan (`UAT-27`).

Run yang sudah disahkan tidak dapat dibatalkan; pembalikannya tidak melepas klaim (lihat bagian 7).

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `payroll-gaji/02-backend-architecture.md` §12, `contracts/api-contract.md` dan `validation-matrix.md` (amandemen), `04-prd-to-mvp.md` UAT-23..27, `frontend-roadmap.md` `FE-PGJ-12`, `03-frontend-architecture.md` amandemen | Desain, kontrak, dan kebutuhan layar |
| `PayrollRunService.cs` (`CalculateAsync`, `CancelAsync`, `SeedEmployeesAsync`, `InTransactionAsync`) | Titik panggil dan transaksi |
| `PayrollCalculationService.cs` | Memastikan input `MdfServiceFee` berstatus `Approved` dihitung sebagai penghasilan kena pajak, dan input `Cancelled` tidak |
| `PayrollControllerSupport.cs`, `PayrollRunsController.cs`, `Program.cs` | Pemetaan `422`, pemanggil, dan registrasi DI |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/PayrollManagement/Services/PayrollRunService.cs` | Konstruktor menerima `PayrollMedicalFeeIntakeService`. `CalculateAsync`: memanggil `AutoClaimForRunAsync` sesudah baris karyawan dan angsuran tersimpan, sebelum `CalculateRunAsync`; peringatan saklar mati; audit `PayrollRun.Calculated` membawa jumlah, nilai, dan kandidat tertunda; respons diisi `MedicalFeeAutoClaim`. `CancelAsync`: melepas klaim jasa medis run; audit `PayrollRun.Cancelled` membawa `ReleasedMedicalFeeClaims` |
| `Areas/Corporate/PayrollManagement/Services/PayrollMedicalFeeIntakeService.cs` | Metode baru `ReleaseClaimsOfCancelledRunAsync` (tidak menyimpan sendiri; disimpan transaksi pembatalan) |
| `Areas/Corporate/PayrollManagement/DTOs/PayrollRunDtos.cs` | `PayrollRunDetailResponse.MedicalFeeAutoClaim` (`PayrollMedicalFeeAutoClaimResponse?`), aditif |

Akhir baris tiap berkas dipertahankan (`PayrollRunService.cs` LF; dua berkas lain CRLF).

### 3.3 Delta terhadap kontrak

| No | Delta | Alasan |
| --- | --- | --- |
| D1 | `medicalFeeAutoClaim` hanya terisi pada respons `POST calculate`, `null` pada `GET` detail | Angkanya bermakna "ditambahkan pada perhitungan ini" (`FE-PGJ-12`: "N jasa … ditambahkan otomatis"). Jasa yang sudah masuk run tetap terlihat sebagai input variabel, dan peringatan saklar mati tersimpan di peringatan run |
| D2 | Pembatalan run melepas klaim jasa medis | Tidak tertulis sebagai kriteria `PAY-BE-26`, tetapi `UAT-27` ada di daftar verifikasi task ini dan invariant 5 bertumpu padanya. Tanpa ini jasa tertahan selamanya di run yang batal |
| D3 | Pemeriksaan komponen kena pajak berada di `PayrollMedicalFeeIntakeService` (dibangun di `PAY-BE-25`, D1 laporan itu) | `PayrollRunService` cukup memanggil; `422` sudah dipetakan `PayrollControllerSupport` |

### 3.4 Dampak database dan keamanan

| Hal | Isi |
| --- | --- |
| Database | Tanpa perubahan skema, tanpa migration. Hitung run menulis `PrlPayrollVariableInput` (input `MFI-…`); batal run mengubah status klaim menjadi `Cancelled`. Tabel Medical Fee hanya dibaca (invariant 4) |
| Transaksi | Keduanya di dalam transaksi `Serializable` + advisory lock per run yang sudah ada |
| Keamanan/Auth | Tidak berubah |
| Data sensitif | `claimedAmount` sensitif seperti nominal run lain |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Payroll Management / Payroll Run")]`

Base URL: `api/v1/corporate/payroll-management/payroll-runs` (alias lama `api/v1/corporate/human-resource/payroll-runs`)

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/{id}/calculate` | Mengambil jasa tenaga medis pegawai sebelum menghitung. Respons ditambah `medicalFeeAutoClaim` { `claimedCount`, `claimedAmount`, `pendingWhilePathDisabledCount` }. Kode baru `422` bila komponen jasa medis tidak memenuhi syarat | `PayrollRun : Calculate` (tidak berubah) |
| `POST` | `/{id}/cancel` | Klaim jasa medis run ikut dilepas; bentuk respons tidak berubah | `PayrollRun : Cancel` (tidak berubah) |

Contoh bagian respons hitung (nomor run samaran):

```json
{
  "runNumber": "PRL-2027-11-001",
  "runStatus": "Calculated",
  "medicalFeeAutoClaim": {
    "claimedCount": 2,
    "claimedAmount": 34000000,
    "pendingWhilePathDisabledCount": 0
  }
}
```

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (4 berkas: run service, DTO run, layanan intake, DTO intake) | `Files evaluated: 4`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran checker |
| Keseimbangan kurung | Seimbang pada ketiga berkas yang berubah | `PASS` | Pemindai lokal |
| Review diff dan scope | `PayrollRunService.cs` +38/−4, `PayrollRunDtos.cs` +7, layanan intake +31 | `PASS` | `git diff --stat` |
| Registrasi DI | `PayrollRunService` dan `PayrollMedicalFeeIntakeService` sama-sama `Scoped`; layanan intake tidak bergantung pada `PayrollRunService`, jadi tidak ada siklus; tidak ada `new PayrollRunService(` | `PASS` | `Program.cs` baris 459 dan 468; `grep` |
| Penelusuran kriteria 1 | `AutoClaimForRunAsync` dipanggil sesudah `SeedEmployeesAsync`/sinkron angsuran dan sebelum `CalculateRunAsync`, di dalam `InTransactionAsync` | `PASS` (penelusuran kode) | `CalculateAsync` |
| Penelusuran `UAT-23` | Input `MFI-…` berstatus `Approved` dengan komponen `Earning` kena pajak masuk `variableEarningLines` dan dasar PPh | `PASS` (penelusuran kode) | `PayrollCalculationService` baris 728–746 (`CountableInputStatuses` memuat `Approved`) |
| Penelusuran `UAT-24` | Hitung ulang: kandidat mengecualikan klaim aktif | `PASS` (penelusuran kode) | `CandidateFeesQuery` (`PAY-BE-25`) |
| Penelusuran `UAT-25` | Komponen tidak kena pajak → `PayrollRunValidationException` di dalam transaksi → rollback → `422` | `PASS` (penelusuran kode) | `PayrollControllerSupport` baris 43 |
| Penelusuran `UAT-27` | Batal run → klaim `Cancelled` (tidak dihitung, tidak menghalangi kandidat) → run berikutnya mengklaim dengan nomor `-2` | `PASS` (penelusuran kode) | `ReleaseClaimsOfCancelledRunAsync`, `NextClaimNumber` |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil; keluaran tidak dilampirkan, jadi jumlah warning tidak tercatat |
| UAT-23..25, UAT-27 pada data uji | Tidak dijalankan | `NOT RUN` | Perlu saklar menyala (`PAY-BE-27`) dan komponen kena pajak |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** UAT. `dotnet build` dijalankan pemilik sendiri, bukan agent.

### 5.1 Panduan UAT untuk pemilik (data uji)

| UAT | Siapkan | Lakukan | Harapan |
| --- | --- | --- | --- |
| 23 | Periode jasa disetujui berisi pegawai berjalur `PAYROLL`; saklar menyala; komponen kena pajak | Hitung run | `medicalFeeAutoClaim.claimedCount` sesuai; slip memuat jasa; PPh 21 atas gaji + jasa |
| 24 | Sesudah UAT-23 | Hitung ulang | `claimedCount = 0`; jumlah input `MFI-…` tidak bertambah |
| 25 | Tandai komponen `MEDICAL_SERVICE_FEE` tidak kena pajak; ada kandidat | Hitung run | `422` dengan pesan komponen; status dan angka run tidak berubah |
| 27 | Sesudah UAT-23 | Batalkan run, buat run baru periode sama, hitung | Jasa terambil di run baru dengan nomor `MFI-…-2` |

Kueri baca-saja untuk memeriksa:

```sql
SELECT r."RunNumber", r."RunStatus", vi."InputNumber", vi."InputStatus", vi."Amount", sf."FeeNumber", sf."PaymentRoute"
FROM public."PrlPayrollVariableInput" vi
JOIN public."PrlPayrollRunEmployee" re ON re."Id" = vi."PayrollRunEmployeeId"
JOIN public."PrlPayrollRun" r ON r."Id" = re."PayrollRunId"
JOIN public."MdfServiceFee" sf ON sf."Id" = vi."SourceId"
WHERE vi."IsDelete" = false AND vi."SourceType" = 'MdfServiceFee'
ORDER BY sf."FeeNumber", vi."CreateDateTime";
-- Harapan: satu baris aktif (bukan Cancelled/Rejected) per hasil jasa; baris run batal berstatus Cancelled.
```

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Penarikan sebelum penghasilan dihitung, dalam transaksi yang sama | Terpenuhi di kode | Bagian 2.1 langkah 3 |
| (2) Kandidat ada + komponen bermasalah → 422 pesan komponen, tanpa perubahan | Terpenuhi di kode | Penelusuran `UAT-25` |
| (3) `medicalFeeAutoClaim` pada respons | Terpenuhi di kode | `PayrollRunDetailResponse.MedicalFeeAutoClaim`; D1 |
| (4) Saklar mati → tanpa penarikan, peringatan berisi jumlah | Terpenuhi di kode | Peringatan run + `pendingWhilePathDisabledCount` |
| (5) Hitung ulang tidak menggandakan | Terpenuhi di kode | Penelusuran `UAT-24` |
| Tambahan: run batal melepas klaim (`UAT-27`) | Terpenuhi di kode | D2 |
| DoD: UAT lulus pada data uji | **Belum terpenuhi** | Saklar belum menyala (`PAY-BE-27`) |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan — urutan rilis | Begitu kode ini aktif dan saklar menyala (`PAY-BE-27`), setiap perhitungan run mengambil jasa pegawai. Pastikan Alihkan Jasa Pegawai ke Payroll (`BE-MDF-024`) sudah dijalankan dan komponen `MEDICAL_SERVICE_FEE` sudah kena pajak, kalau tidak setiap hitung run yang punya kandidat akan ditolak `422` |
| Masalah yang diketahui | **Pembalikan run yang sudah disahkan tidak melepas klaim jasa medis.** Apakah jasa yang sudah dibayar lalu dibalik dibayar ulang di run lain belum diputuskan (**NEEDS BUSINESS DECISION**) |
| Masalah yang diketahui | Penanda "perlu hitung ulang" (`NeedsRecalculation`) tidak mendeteksi jasa medis yang baru disetujui sesudah run dihitung. Jasa itu tidak hilang: terambil saat run dihitung ulang, atau oleh run berikutnya |
| Risiko tersisa | Dua run terbuka yang memuat penerima yang sama dan dihitung bersamaan: klaim kedua ditolak indeks unik dan perhitungan itu batal. Tidak ada pembayaran ganda |
| Dampak frontend | `FE-PGJ-12` membaca `medicalFeeAutoClaim` dari respons hitung dan menampilkan pesan `422` di dekat tombol Hitung |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` `PayrollRunService.cs`, `PayrollRunDtos.cs`, layanan dan DTO intake; ditambah perubahan slice lain yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) `PAY-BE-27`: nyalakan saklar di lingkungan uji dan pastikan komponen kena pajak (SQL aman-ulang di laporan task itu). (3) UAT-23..25, UAT-27 bersama `PAY-BE-25`. (4) Frontend `FE-PGJ-11`, `FE-PGJ-12` |
