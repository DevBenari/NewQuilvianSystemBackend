# INT-DISC-003..005 — Register keputusan Fase 0 (18 Desember 2026)

Sumber keputusan: pemilik Finance/HR/Billing/Payroll/Medical Fee, dijawab langsung di sesi ini. Fakta source: branch `Yasmina` @ `7e80b527` + perubahan P0 tanggal sama (belum dibuild).

## 1. Diputuskan

| ID | Keputusan | Dampak pada pekerjaan |
|---|---|---|
| **DEC-10** | Periode jasa memakai **hari WIB (Asia/Jakarta)** dari `BilInvoice.InvoiceDate`. Saat ini adapter memakai tengah malam **UTC** (`MedicalFeeServiceSourceAdapter.ExtractServicesForPeriodAsync`, `periodStart.ToDateTime(..., Utc)`), sehingga tagihan final 00:00–07:00 WIB tanggal 1 masuk bulan sebelumnya. Periode `Closed` tidak dihitung ulang. | **Perubahan kode P0** (INT-SAFE-002): konversi batas periode ke WIB + tes batas 31 Jan/1 Feb. Dampak ke data: hanya hitung ulang periode yang belum Approved. |
| **DEC-14/15** | Koreksi pasca-handoff lewat **penyesuaian di hilir**: AP via `FinPayableAdjustment` (pajak ikut dikoreksi), Payroll via run berikutnya; nilai fee asal tidak diedit. Sementara: persetujuan koreksi ditolak 409 (sudah di source). | Dibangun **setelah P0** (MDF-BE-09, AP-BE-04/05, PAY-BE-06). |
| **DEC-11/12** | Pegawai aktif tanpa profil payroll aktif = **HELD + antrean pemilik**; tidak pernah otomatis ke AP. Klasifikasi Dokter RS/Luar RS = atribut administratif kontrak/HR **terpisah** dari jalur bayar. | HR-BE-01..04 (Fase 6). Perilaku resolver sekarang sudah sesuai (gagal-tertutup). |
| **DEC-08** | Lima kategori alokasi **ditunda**. FIN-02 tab Rekap menampilkan: Pendapatan, Jasa Dokter (dari rincian jasa), **Belum Dialokasikan**. Tidak ada "sisa otomatis jadi RS". Lima kategori menunggu aturan alokasi tertulis. | Memengaruhi desain FIN-02 (Fase 9); tidak memblokir P0. |

## 2. Usulan default — BELUM disahkan (ditanyakan sebelum Fase terkait)

| ID | Usulan | Alasan / fakta source |
|---|---|---|
| DEC-07 | Untuk tarif yang ada: basis sharing tetap **bruto baris tagihan × persentase aturan** (`BaseAmount`, `MedicalFeeCalculationService`), diskon hanya yang ditanggung dokter penerima (MF-DEC-013/014 sudah ada). Basis komponen baru ditentukan saat Fase 2. | Sudah diputuskan lebih dulu untuk tarif eksisting; baru relevan bila `COMPONENT_BASED` dibangun. |
| DEC-09 | Fee tetap berbasis **tagihan final**, bukan pembayaran masuk. | Perilaku sekarang (MF-DEC-010). |
| DEC-13 | Persetujuan fee setelah cutoff Payroll **dibawa ke run berikutnya** (carry-forward), periode asal tidak digeser. | Rencana §9.3; belum diperiksa terhadap `PayrollMedicalFeeIntakeService`. |
| DEC-16 | Radiologi tetap di pendapatan FIN-02; jasanya **tidak** dihitung sampai ruang lingkup disetujui. | Adapter sekarang mengabaikan Radiologi sepenuhnya, bukan nol. |

## 3. Temuan baru dari pemeriksaan kode (menambah daftar INT-DISC-001)

- **N-04 (terkait DEC-10):** tanggal layanan sudah dikonversi ke WIB (`AsiaJakartaTimeZone`, baris 727–734) sedangkan jendela periode memakai UTC — dua acuan waktu dalam satu adapter.
- **N-05:** filter adapter hanya `FINAL`/`CLOSED`. Status `SETTLED_BY_WRITE_OFF` (`BillingInvoiceStatuses`) tidak tercakup, jadi jasa dari tagihan yang dilunasi lewat write-off tidak pernah ditarik. Perlu keputusan bisnis (DEC-20/E-18); belum diubah.
- **N-06:** `InvoiceDate` diisi `??= now` saat finalisasi (`BillingFinalizationService.cs:1029`) — itu **instan finalisasi**, bukan tanggal bisnis terpisah; DEC-10 di atas memakainya sebagai dasar.

## 4. Status INT-DISC

| Task | Status |
|---|---|
| INT-DISC-001 | ✅ Hasil SQL diterima 18 Des 2026 (`INT-DISC-001-002-hasil-sql-2026-12-18.md`): migration terapan dan indeks aktual terverifikasi. |
| INT-DISC-002 | ✅ Diterima pemilik 18 Des 2026 tanpa trace 10 invoice: database tidak berisi hasil jasa (MdfServiceFee kosong), pemilik memutuskan data uji tidak perlu dibuat. Rekonsiliasi REC-05/07/09/10 **belum terbukti pada data nyata** — dicatat sebagai risiko residual, diuji lewat tes otomatis di Fase 1. |
| INT-DISC-003 | ✅ DEC-07/08/09/10/13/16 diputuskan/disahkan pemilik. |
| INT-DISC-004 | ✅ DEC-11/12/14/15 diputuskan (HR classification, route, lifecycle koreksi). |
| INT-DISC-005 | ✅ Fase 0 ditutup oleh pemilik 18 Des 2026; lanjut Fase 1. |

**FASE 0 SELESAI (18 Des 2026, atas keputusan pemilik).** Sisa catatan terbuka yang dibawa ke Fase 1: ekor filter indeks `UX_PrlPayrollVariableInput_MedicalFeeClaim` terpotong di tangkapan; `IX_MdfFinanceHandoff_PeriodCode_PayeeType` tampak unik di DB padahal non-unik di source; `IX_FinMedicalServicePayable_SourceFee` tidak mengecualikan CANCELLED.

Tidak ada kode, migration, build, atau query database yang dijalankan dalam penyusunan dokumen ini.
