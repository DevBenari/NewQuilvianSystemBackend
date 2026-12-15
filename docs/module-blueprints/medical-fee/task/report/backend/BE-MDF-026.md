# Laporan Perubahan Backend — `BE-MDF-026`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-026` (nomor diberikan saat pengerjaan; belum ada di roadmap) |
| Judul | Persentase jasa dokter berbeda per penjamin |
| Slice | Aturan tarif sharing (`MdfSharingRule`) mendapat dimensi penjamin; perhitungan periode memilih aturan menurut penjamin tiap baris tagihan |
| Roadmap | `roadmap/01-backend-roadmap.md` (belum diperbarui) |
| Trace | `MF-DEC-004`, `MF-DEC-010`, `MDF-DES-009`, `MDF-DES-020` |
| Contract version | Penambahan opsional pada kontrak aturan tarif; request lama tetap sah |
| Dependency | Penanggung per baris tagihan Billing (`BilInvoiceItemPayerAssignment`), sudah ada |
| Klasifikasi | `HEAVY`, skor 11: repository 2 (backend dan frontend), diperiksa 1, diubah 1, logika 2, kontrak 2, database 2, keamanan 0, alur kerja 1 |
| Task mode | `BACKEND` (dan frontend atas permintaan pemilik) |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `74e00bb8` (branch `Yasmina`, belum di-commit) |
| Tanggal | 15 Desember 2026 |
| Status | Selesai di source. `dotnet build` `NOT RUN`. Skema database **belum diterapkan** |

---

## 1. Masalah yang diperbaiki

Satu aturan persentase berlaku sama untuk pasien umum, asuransi, dan perusahaan penjamin. Rumah sakit tidak bisa menetapkan, misalnya, jasa dokter 40% untuk pasien umum tetapi 30% untuk Asuransi A.

## 2. Proses bisnis

**Kontrak HR tidak diubah.** Kesepakatan jasa tetap menunjuk satu kontrak HR (nomor dan masa berlaku), sama seperti untuk tunai. Persentasenya ada di baris aturan kesepakatan itu, jadi aturan asuransi ikut kontrak yang sama.

1. Di kesepakatan, tiap baris aturan boleh dibatasi ke: **Semua Penjamin** (bawaan, seperti aturan lama), **Pasien Umum (Tunai)**, **Asuransi** (semua perusahaan, atau satu perusahaan tertentu), atau **Perusahaan Penjamin**.
2. Saat periode dihitung, sistem membaca penanggung aktif tiap baris tagihan dari Billing (hanya membaca).
3. Untuk tiap peran, aturan dipilih dengan urutan: **perusahaan asuransi tertentu → jenis penjamin → semua penjamin**. Dalam tingkat yang sama, tarif spesifik mengalahkan kategori, lalu bawaan peran.
4. Persentase yang terpilih disalin ke rincian jasa (`SharingPercentage`) dan aturannya tercatat (`SharingRuleId`), jadi dapat ditelusuri.

**Contoh.** Aturan peran DPJP: Semua Penjamin 40%, Asuransi A 30%. Layanan Rp1.000.000:

| Penjamin layanan | Aturan terpilih | Jasa dokter |
| --- | --- | ---: |
| Pasien umum | Semua Penjamin 40% | 400.000 |
| Asuransi A | Asuransi A 30% | 300.000 |
| Asuransi B | Semua Penjamin 40% | 400.000 |

**Jalur tidak normal:**

| Keadaan | Hasil |
| --- | --- |
| Peran hanya punya aturan khusus penjamin lain | Layanan masuk "Belum Terhitung" (`RULE_MISSING`) dengan pesan menyebut penjamin |
| Baris tagihan tanpa penanggung aktif | Penjamin dianggap tidak diketahui; hanya aturan Semua Penjamin yang cocok |
| Dua aturan sama persis (peran, cakupan, penjamin, masa berlaku) | Ditolak 422 `MDF_RULE_OVERLAP` |
| Total persentase seluruh peran pada satu cakupan dan satu penjamin melebihi 100% | Ditolak 422 `MDF_RULE_PERCENTAGE_EXCEEDED` (dihitung per penjamin, tidak lintas penjamin) |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`MdfSharingRule.cs`, `MdfSharingRuleConfiguration.cs`, `MedicalFeeSharingRuleMatcher.cs`, `MedicalFeeSharingService.cs`, `MedicalFeeSharingDtos.cs`, `MedicalFeeCalculationService.cs`, `MedicalFeeDoctorShareResolver.cs`, `MedicalFeeInsuranceTraceReader.cs`, `BilInvoiceItemPayerAssignment.cs`, `WfpContractHistoryController.cs`, `MedicalFeeSharingAgreementsController.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `MasterData/Models/MdfSharingRule.cs` | Kolom `PayerKind` dan `InsuranceProviderId`; konstanta `MdfSharingPayerKinds` |
| `Repositories/Configurations/.../MdfSharingRuleConfiguration.cs` | Panjang kolom, dua check constraint, indeks, relasi ke `MstInsuranceProvider` |
| `MasterData/Services/MedicalFeeSharingRuleMatcher.cs` | Pencocokan menimbang penjamin lebih dulu, lalu cakupan tarif; pesan khusus bila aturan hanya untuk penjamin lain |
| `MasterData/Services/MedicalFeeSharingService.cs` | Validasi penjamin; cek tumpang-tindih dan batas 100% per penjamin; Supersede dan hapus versi mempertahankan penjamin; pratinjau menerima penjamin |
| `MasterData/DTOs/MedicalFeeSharingDtos.cs` | Isian penjamin pada request dan respons aturan, query dan hasil pratinjau |
| `FeeCalculation/Services/MedicalFeePayerScopeReader.cs` (baru) | Membaca penjamin per baris tagihan, baca-saja |
| `FeeCalculation/Services/MedicalFeeCalculationService.cs` | Memakai penjamin saat mencocokkan aturan |
| `Program.cs` | Mendaftarkan `MedicalFeePayerScopeReader` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tambahan opsional: `payerKind`, `insuranceProviderId` pada tambah aturan dan kesepakatan baru; `payerKind`, `payerLabel`, `insuranceProviderId`, `insuranceProviderName`, `payerScopeLabel` pada respons aturan; `payerKind`, `insuranceProviderId` pada query pratinjau |
| Database | Dua kolom baru di `MdfSharingRule`. **Migration tidak dibuat**; DDL di bawah untuk pemilik |
| Keamanan/Auth | `NOT APPLICABLE` — hak akses tidak berubah |

**DDL (aman diulang, belum dijalankan):**

```sql
ALTER TABLE public."MdfSharingRule" ADD COLUMN IF NOT EXISTS "PayerKind" varchar(30) NULL;
ALTER TABLE public."MdfSharingRule" ADD COLUMN IF NOT EXISTS "InsuranceProviderId" uuid NULL;

DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_MdfSharingRule_PayerKind') THEN
    ALTER TABLE public."MdfSharingRule" ADD CONSTRAINT "CK_MdfSharingRule_PayerKind"
      CHECK ("PayerKind" IS NULL OR "PayerKind" IN ('CASH', 'INSURANCE', 'COMPANY_GUARANTOR'));
  END IF;
  IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_MdfSharingRule_InsuranceProvider') THEN
    ALTER TABLE public."MdfSharingRule" ADD CONSTRAINT "CK_MdfSharingRule_InsuranceProvider"
      CHECK ("InsuranceProviderId" IS NULL OR "PayerKind" = 'INSURANCE');
  END IF;
  IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_MdfSharingRule_MstInsuranceProvider_InsuranceProviderId') THEN
    ALTER TABLE public."MdfSharingRule" ADD CONSTRAINT "FK_MdfSharingRule_MstInsuranceProvider_InsuranceProviderId"
      FOREIGN KEY ("InsuranceProviderId") REFERENCES public."MstInsuranceProvider" ("Id") ON DELETE RESTRICT;
  END IF;
END $$;

CREATE INDEX IF NOT EXISTS "IX_MdfSharingRule_InsuranceProviderId" ON public."MdfSharingRule" ("InsuranceProviderId");
```

Semua aturan lama otomatis menjadi "Semua Penjamin", sehingga hasil perhitungan yang sudah ada tidak berubah.

## 4. Dokumentasi endpoint

#### Medical Fee / Master Data / Sharing Agreements

Tidak ada endpoint baru. Endpoint berikut menerima atau mengembalikan isian penjamin (path di bawah `master-data/sharing-agreements`).

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/` | Kesepakatan baru beserta aturan awal, kini dengan penjamin | `MedicalFeeSharingAgreements : Create` |
| `POST` | `/{id}/rules` | Tambah aturan dengan penjamin | `MedicalFeeSharingAgreements : Update` |
| `GET` | `/{id}` | Detail; tiap aturan memuat penjamin | `MedicalFeeSharingAgreements : Read` |
| `GET` | `/preview` | Simulasi jasa menurut penjamin layanan | `MedicalFeeSharingAgreements : Read` |

Hak akses dua baris `POST` saya baca dari pola yang ada; belum saya cocokkan satu per satu dengan atribut controller.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Pemeriksaan QBE (7 berkas) | 0 pelanggaran | `PASS` | Keluaran checker |
| `dotnet build` | Tidak dijalankan | `NOT RUN` | — |
| Uji jalan (hitung periode, pratinjau, tambah aturan) | Tidak dijalankan | `NOT RUN` | — |

Uji manual: `REQUIRED`. Setelah DDL diterapkan dan backend berjalan:

1. Aturan peran DPJP: Semua Penjamin 40%, Asuransi A 30%. Pratinjau penjamin Asuransi A harus 30%, Asuransi B dan Tunai 40%.
2. Hitung periode berisi tagihan Asuransi A, lalu cek `SharingPercentage` di rincian.
3. Tambah dua aturan identik untuk Asuransi A: harus ditolak.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Persentase dapat dibedakan per jenis penjamin dan per perusahaan asuransi | Terpenuhi di source | Matcher dan validasi |
| Aturan lama tetap berlaku untuk semua penjamin | Terpenuhi di source | Kolom boleh kosong |
| Perhitungan periode memakai penjamin per baris tagihan | Terpenuhi di source | `MedicalFeePayerScopeReader` |
| Build dan uji jalan | Belum terpenuhi | `NOT RUN` |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Backend **tidak boleh dijalankan sebelum DDL diterapkan**: semua kueri aturan tarif akan gagal karena kolom belum ada |
| Masalah yang diketahui | 1. Estimasi di sisi Billing (`MedicalFeeDoctorShareResolver`) belum mengenal penjamin: ia hanya memakai aturan Semua Penjamin, dan bila peran hanya punya aturan khusus penjamin ia mengembalikan "tidak ada aturan". 2. Penjamin dibaca dari penanggung per baris (`BilInvoiceItemPayerAssignment`); baris tanpa penanggung dianggap penjamin tidak diketahui. |
| Risiko tersisa | Urutan "penjamin dulu, baru tarif" adalah pilihan saya. Contoh: aturan tarif khusus di Semua Penjamin kalah dari aturan bawaan peran milik Asuransi A. Perlu persetujuan pemilik Jasa Medis |
| Perubahan sampingan | `Program.cs` yang berakhiran baris campuran kini seragam CRLF; `git diff` tetap hanya menampilkan satu baris tambahan |
| Interupsi | `NONE` |
| Status Git | Belum ada commit. Pohon kerja sudah berisi perubahan lain yang belum di-commit |
| Langkah berikutnya | Terapkan DDL, build, jalankan skenario bagian 5; putuskan urutan penjamin vs tarif |
