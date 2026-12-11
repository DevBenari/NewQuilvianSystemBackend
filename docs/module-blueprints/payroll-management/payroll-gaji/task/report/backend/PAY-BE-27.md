# Laporan Perubahan Backend — `PAY-BE-27`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `PAY-BE-27` |
| Judul | Jalur Payroll aktif di lingkungan dengan komponen yang benar |
| Slice | Jasa tenaga medis pegawai masuk run otomatis — gelombang `MVP-J2` |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/roadmap/backend-roadmap.md`, bagian *Amandemen 3 Desember 2026* |
| Trace | `PRL-DEC-51`; `PAY-DES-003`, `PAY-DES-004`; `02-backend-architecture.md` §12.3; urutan nyala `MDF-DES-026` |
| Dependency | `PAY-BE-26` 🟡 (build lulus); `BE-MDF-021` ✅ (kolom jalur ada di database lokal pemilik) |
| Klasifikasi | `LIGHT` — skor 3: konfigurasi satu lingkungan (1), keterangan kode (0), data master lewat pemilik (1), keputusan rilis (1) |
| Task mode | `BACKEND` (perintah pemilik: "lanjutkan PAY-BE-27 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`), ditambah perubahan slice yang belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — saklar menyala di konfigurasi lingkungan uji lokal; keterangan saklar diperbarui. Belum terpenuhi: komponen `MEDICAL_SERVICE_FEE` dipastikan aktif, `Earning`, dan kena pajak oleh pemilik (jalur layar atau SQL di bagian 4), dan konfirmasi pemilik |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `Corporate` / `PayrollManagement` |
| Pemilik / prefix registry | Payroll / `Prl`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — `PayrollPolicyOptions` (hanya keterangan) dan konfigurasi `Payroll:Policy` |
| QBE ID yang berlaku | Tidak ada perilaku kode yang berubah; QBE Strict dijalankan pada berkas opsi |
| Wewenang | Konfigurasi lingkungan uji: ya. Eksekusi database (DML komponen): **tidak** — SQL diserahkan ke pemilik. Build: tidak |

---

## 1. Masalah yang diperbaiki

`PAY-BE-25` dan `PAY-BE-26` sudah membangun penarikan otomatis, tetapi saklar `MedicalFeePayrollPathEnabled` bawaannya
`false` dan tidak ada di berkas konfigurasi mana pun. Selama mati, jasa pegawai tidak pernah masuk run. Selain itu,
penarikan menolak seluruh perhitungan run (`422`) bila komponen `MEDICAL_SERVICE_FEE` belum aktif dan kena pajak, jadi
komponen itu wajib benar **sebelum** saklar dipakai.

## 2. Proses bisnis

### 2.1 Urutan menyalakan per lingkungan (`MDF-DES-026`)

| No | Langkah | Lingkungan uji lokal | Staging/produksi |
| ---: | --- | --- | --- |
| 1 | Flag HR (status dan tipe kepegawaian) diperiksa | Pemilik | Pemilik |
| 2 | Migration jalur Medical Fee (`BE-MDF-021`) diterapkan | ✅ diterapkan pemilik 3 Desember 2026 | Belum |
| 3 | Alihkan Jasa Pegawai ke Payroll (`BE-MDF-024`): Periksa Dulu lalu Jalankan | Belum (UAT J4–J6) | Belum |
| 4 | Komponen `MEDICAL_SERVICE_FEE` aktif, `Earning`, kena pajak | **Belum** — bagian 4 | Belum |
| 5 | Saklar `Payroll:Policy:MedicalFeePayrollPathEnabled = true` | ✅ task ini | Belum — sengaja |
| 6 | Migration dan intake Finance | Belum | Belum |

Langkah 3 dan 4 sebaiknya diselesaikan sebelum menghitung run pertama sesudah saklar menyala. Saklar yang menyala lebih
dulu dari langkah 3 **tidak** menyebabkan pembayaran ganda: penyerahan lama milik pegawai masih aktif, jadi bukan
kandidat. Namun bila langkah 4 belum, setiap perhitungan run yang punya kandidat ditolak `422`.

### 2.2 Keputusan penempatan saklar

Saklar dinyalakan hanya di `appsettings.Development.json`. `appsettings.json` dan nilai bawaan kelas tetap `false`.

| Pilihan | Akibat |
| --- | --- |
| **A. Hanya konfigurasi lingkungan uji lokal — dipakai** | Produksi tidak berubah saat dideploy. Tiap lingkungan dinyalakan sesudah langkah 2–4 selesai di lingkungan itu, lewat `appsettings.<Lingkungan>.json` atau variabel lingkungan `Payroll__Policy__MedicalFeePayrollPathEnabled=true` |
| B. `appsettings.json` dasar | Menyala di semua lingkungan begitu dideploy, mendahului langkah 3–4. Bila komponen belum benar, hitung run di lingkungan itu langsung tertahan `422` |
| C. Nilai bawaan kelas `true` | Sama dengan B, dan lebih sulit dimatikan sebagai pemutus darurat |

`appsettings.Development.json` tidak dilacak Git (`.gitignore` baris 376). Perubahan ini hanya ada di komputer
pemilik; developer lain dan server tidak menerimanya lewat Git.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `PayrollPolicyOptions.cs`, `Program.cs` baris 445 | Nama bagian konfigurasi `Payroll:Policy` dan nilai bawaan |
| `appsettings.json`, `appsettings.Development.json` | **Hanya** objek `Payroll` yang dibaca; isi lain (termasuk connection string) tidak ditampilkan |
| `MstPayrollComponent.cs`, `MstPayrollComponentCategory.cs`, `IdentityModel.cs`, snapshot migration | Kolom wajib dan indeks unik kode untuk SQL |
| `PayrollComponentController.cs`, `PayrollComponentDtos.cs` | Cara layar membuat komponen: kode dibuat otomatis `PCO-RSMMC-#####` |
| Frontend `menu-items.jsx` | Letak menu Komponen Penggajian |

### 3.2 Berkas yang berubah

| Berkas | Perubahan | Dilacak Git |
| --- | --- | --- |
| `appsettings.Development.json` | `Payroll:Policy` ditambah `"MedicalFeePayrollPathEnabled": true`. Disisipkan oleh skrip tanpa menampilkan isi berkas; JSON divalidasi sesudahnya; CRLF dipertahankan | Tidak |
| `Areas/Corporate/PayrollManagement/Options/PayrollPolicyOptions.cs` | Keterangan saklar dan kode komponen diperbarui: "NEEDS CONFIRMATION" diganti keputusan `PRL-DEC-51`, peran pemutus darurat, urutan nyala, dan syarat kena pajak. **Nilai bawaan tidak berubah** (`false`) | Ya (+7/−4) |

Isi bagian `Payroll` sesudah perubahan (lingkungan uji):

```json
{
  "Policy": {
    "EnableBpjsInPayroll": false,
    "PayslipPublishTrigger": "RunApproved",
    "MedicalFeePayrollPathEnabled": true
  }
}
```

## 4. Komponen `MEDICAL_SERVICE_FEE` — dikerjakan pemilik

Kode komponen yang dibaca Payroll diatur `Payroll:Policy:MedicalFeeComponentCode`, bawaan `MEDICAL_SERVICE_FEE`. Layar
Komponen Penggajian **membuat kode otomatis** (`PCO-RSMMC-#####`) dan tidak mengizinkan kode diketik. Karena itu ada
dua jalur yang sah.

### 4.1 Jalur layar

1. Buka **Payroll › Data Induk › Kategori Komponen** (`/payroll/master-data/payroll-component-category`). Pastikan ada
   kategori aktif bergolongan penghasilan (`Earning`). Bila belum, buat satu, misalnya "Penghasilan Variabel".
2. Buka **Payroll › Data Induk › Komponen Penggajian** (`/payroll/master-data/payroll-component`), lalu tambah komponen:
   - nama "Jasa Tenaga Medis";
   - kategori dari langkah 1;
   - **Kena Pajak** dan **Tampil di Slip Gaji** dicentang; **Berulang** dan **Dihitung Prorata** tidak dicentang; aktif.
3. Catat kode yang terbentuk, misalnya `PCO-RSMMC-00042`.
4. Isi konfigurasi lingkungan itu dengan `"MedicalFeeComponentCode": "PCO-RSMMC-00042"` di bagian `Payroll:Policy`, lalu
   jalankan ulang aplikasi.

Hak akses yang dibutuhkan: `PayrollComponentCategory` dan `PayrollComponent` (Create/Update).

### 4.2 Jalur SQL (aman diulang)

Tidak perlu mengubah konfigurasi, karena kodenya sama dengan bawaan. Jalankan berurutan; bagian A hanya membaca.

```sql
-- A. Periksa (baca-saja)
SELECT c."PayrollComponentCode", c."PayrollComponentName", c."ComponentType", c."IsTaxable", c."IsActive", c."IsDelete",
       k."ComponentCategoryName", k."ComponentGroup"
FROM public."MstPayrollComponent" c
JOIN public."MstPayrollComponentCategory" k ON k."Id" = c."PayrollComponentCategoryId"
WHERE c."PayrollComponentCode" = 'MEDICAL_SERVICE_FEE';

SELECT "ComponentCategoryCode", "ComponentCategoryName", "ComponentGroup", "AffectsTaxableIncome", "SortOrder"
FROM public."MstPayrollComponentCategory"
WHERE "IsDelete" = false AND "IsActive" = true AND "ComponentGroup" = 'Earning'
ORDER BY "SortOrder", "ComponentCategoryName";

-- B. Buat komponen bila belum ada. Kategori = kategori Earning aktif pertama yang memengaruhi penghasilan kena pajak.
--    Bila bagian A tidak menampilkan kategori seperti itu, B tidak menyisipkan apa pun: buat kategorinya dulu lewat layar.
INSERT INTO public."MstPayrollComponent" (
    "Id", "PayrollComponentCategoryId", "BaseComponentId", "PayrollComponentCode", "PayrollComponentName", "ComponentType",
    "CalculationMethod", "FormulaExpression", "DefaultAmount", "DefaultPercentage", "IsRecurring", "IsTaxable", "IsProrated",
    "IsAttendanceBased", "IsOvertimeBased", "IsBenefitBased", "IsEmployerContribution", "IsEmployeeContribution",
    "IsDisplayedOnPayslip", "IsEditableDuringPayroll", "EffectiveStartDate", "EffectiveEndDate", "Description", "SortOrder",
    "IsActive", "CreateDateTime", "CreateBy", "UpdateDateTime", "UpdateBy", "DeleteDateTime", "DeleteBy",
    "CancelDateTime", "CancelBy", "IsCancel", "IsDelete")
SELECT gen_random_uuid(), k."Id", NULL, 'MEDICAL_SERVICE_FEE', 'Jasa Tenaga Medis', 'Earning',
       'Fixed', NULL, 0, 0, false, true, false,
       false, false, false, false, false,
       true, false, NULL, NULL, 'Jasa tenaga medis pegawai yang diambil otomatis dari Medical Fee (PRL-DEC-51); kena PPh 21.', 0,
       true, now(), '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000', NULL,
       '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000', false, false
FROM (
    SELECT "Id" FROM public."MstPayrollComponentCategory"
    WHERE "IsDelete" = false AND "IsActive" = true AND "ComponentGroup" = 'Earning' AND "AffectsTaxableIncome" = true
    ORDER BY "SortOrder", "ComponentCategoryName"
    LIMIT 1
) k
WHERE NOT EXISTS (
    SELECT 1 FROM public."MstPayrollComponent" WHERE "PayrollComponentCode" = 'MEDICAL_SERVICE_FEE' AND "IsDelete" = false
);

-- C. Bila komponen sudah ada: pastikan aktif dan kena pajak.
UPDATE public."MstPayrollComponent"
SET "IsActive" = true, "IsTaxable" = true, "UpdateDateTime" = now()
WHERE "PayrollComponentCode" = 'MEDICAL_SERVICE_FEE' AND "IsDelete" = false
  AND ("IsActive" = false OR "IsTaxable" = false);

-- D. Ulangi bagian A. Harapan: satu baris, ComponentType = Earning, IsTaxable = true, IsActive = true,
--    ComponentGroup kategori = Earning. Bila ComponentType bukan Earning, ganti kategorinya lewat layar
--    (tipe komponen diturunkan dari kategori), jangan diubah lewat SQL.
```

### 4.3 Memastikan saklar terbaca

Sesudah aplikasi dijalankan ulang, buka **Payroll › Remunerasi Dokter › Integrasi Jasa Medis**
(`/payroll/medical-fee-intake`): respons daftar kandidat harus berisi
`payrollPathEnabled = true`, dengan catatan "Jasa tenaga medis pegawai … diambil otomatis saat run dihitung…".

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| JSON `appsettings.Development.json` sesudah penyisipan | Valid; `Payroll.Policy.MedicalFeePayrollPathEnabled = true`; 64 baris CRLF | `PASS` | Skrip `JSON.parse` |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (`PayrollPolicyOptions.cs`) | `Files evaluated: 1`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` | Keluaran checker |
| `appsettings.json` tidak berubah | Tidak ada di `git status` | `PASS` | `git status --short` |
| Kolom jalur ada di database lokal (syarat 3) | Diterapkan pemilik lewat migration `20261203090000_AddMdfServiceFeePaymentRoute` | `PASS` (dilaporkan pemilik, `BE-MDF-021`) | Laporan `BE-MDF-021` |
| Komponen `MEDICAL_SERVICE_FEE` | Belum diperiksa | `NOT RUN` | Eksekusi database adalah wewenang pemilik; SQL di bagian 4.2 |
| Saklar terbaca aplikasi | Belum diperiksa | `NOT RUN` | Perlu aplikasi dijalankan ulang (bagian 4.3) |
| `dotnet build` | Tidak dijalankan | `NOT RUN` | Instruksi pemilik; perubahan kode hanya keterangan |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Saklar menyala | Terpenuhi untuk lingkungan uji lokal | Bagian 3.2. Staging/produksi sengaja belum (2.2) |
| (2) Komponen aktif, `Earning`, kena pajak (jalur UI dan SQL) | **Belum terpenuhi** — jalur disiapkan | Bagian 4.1 dan 4.2; menunggu pemilik |
| (3) Tidak dinyalakan sebelum kolom jalur ada di database | Terpenuhi untuk lingkungan uji lokal | Migration `BE-MDF-021` sudah diterapkan sebelum saklar menyala |
| DoD: pemilik mengonfirmasi | **Belum terpenuhi** | Menunggu hasil bagian 4 dan 4.3 |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Selama komponen belum benar, **setiap** perhitungan run lokal yang punya jasa pegawai kandidat ditolak `422`. Untuk sementara menghitung run tanpa jasa medis, matikan lagi saklarnya |
| Masalah yang diketahui | Layar Komponen Penggajian tidak mengizinkan kode diketik, sehingga jalur layar membutuhkan perubahan `MedicalFeeComponentCode` di konfigurasi tiap lingkungan |
| Risiko tersisa | `appsettings.Development.json` tidak dilacak Git; pemutus darurat di lingkungan lain harus dicatat di prosedur rilis, bukan diandalkan dari repository |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` `PayrollPolicyOptions.cs`; perubahan `appsettings.Development.json` tidak tercatat Git. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik menyiapkan komponen (4.1 atau 4.2) dan memastikan saklar terbaca (4.3). (2) UAT J1–J6 Medical Fee dan UAT-23..27 Payroll. (3) Frontend `FE-PGJ-11`, `FE-PGJ-12`. (4) Finance `BE-FIN-148`..`151` |
