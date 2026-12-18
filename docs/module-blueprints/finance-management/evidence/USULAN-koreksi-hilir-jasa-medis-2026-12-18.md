# USULAN — Koreksi hilir jasa medis (DEC-14/15 → rancangan)

**Status:** usulan untuk diputuskan; belum ada kode. **Tanggal:** 18 Desember 2026. **Pemutus:** pemilik Finance, Payroll, Medical Fee.
**Konteks:** koreksi nilai jasa yang sudah diserahkan/diklaim/diakui kini ditolak 409 (`MedicalFeeAdjustmentService.ApproveAdjustmentAsync`). Dokumen ini merancang jalur resmi penggantinya, sesuai keputusan "penyesuaian di hilir, nilai fee asal tidak diedit".

## 1. Fakta source yang membatasi rancangan

| # | Fakta | Bukti |
|---|---|---|
| F1 | **Jalur penyesuaian utang untuk jasa medis belum ada.** `FinPayableAdjustment` punya kolom `MedicalServicePayableId`, tetapi satu-satunya service (`FinanceSupplierPayableService.DecideAdjustmentAsync`) menolak tipe selain SUPPLIER ("belum didukung"); controller Finance AP jasa medis tidak punya endpoint koreksi. Rencana induk menyebut "reuse" — itu hanya benar untuk tabel dan kejadian akuntansi, bukan untuk logika. | `FinanceSupplierPayableService.cs:576`; `FinanceMedicalServicePayablesController` |
| F2 | Tabel/kejadian yang sudah siap dipakai: `FinPayableAdjustment` (maker-checker di DB: `CK_FinPayableAdjustment_MakerChecker`; arah DEBIT mengurangi utang, CREDIT menambah), mutasi subledger tipe `PENYESUAIAN`, kejadian `PENYESUAIAN-HUTANG`, invarian `Original = Outstanding + Paid + Adjusted`. | model & konfigurasi AP |
| F3 | Koreksi DEBIT tidak boleh melebihi **sisa utang** (`OutstandingAmount`). Bila sebagian sudah dibayar dan pengurangan melebihi sisa, tidak ada tempat menampungnya (kelebihan bayar). | `FinanceSupplierPayableService.cs:594` (pola) |
| F4 | PPh 21 jasa nonpegawai dihitung **saat pembayaran** dari bruto pajak yang dibaca dari Medical Fee (`MedicalFeeTaxGrossReader`, termasuk `TaxGrossAmount` per koreksi), bukan saat utang diakui. Jadi koreksi pada bagian yang belum dibayar ikut ke pajak otomatis bila bruto pajak koreksinya terisi; pembayaran koreksi tanpa bruto pajak ditahan (PAY-FIX-049). | `FinanceMedicalServiceTaxService`, `MdfServiceFeeAdjustment.TaxGrossAmount` |
| F5 | Pajak pada pembayaran yang **sudah dibayar** dikoreksi lewat `FinancePaymentTaxCorrectionService` (pembalik + pengganti, catatan lama tidak diubah). Kejadian akuntansinya **ditahan (HELD)** sampai Accounting memutuskan kode (FIN-OQ-151). | `FinancePaymentTaxCorrectionService.cs` |
| F6 | Payroll punya `PrlPayrollAdjustment` dengan `SourceType`/`SourceId`, dan preseden penyesuaian otomatis ke run periode tujuan atau berikutnya bila run sudah tidak menerima (`PayrollRestitutionService`). Yang terlihat di source baru tipe `Add`; dukungan tipe pengurang **[VERIFIKASI]**. | `PayrollRestitutionService.cs:118-150` |
| F7 | Klaim Payroll membeku pada `FinalAmount` saat diklaim; run yang menerima input hanya `Draft`/`CollectingInput`/`Calculated`, selebihnya final. | `PayrollMedicalFeeIntakeService`, `PayrollRunStatuses` |

## 2. Prinsip (diturunkan dari keputusan Anda)

1. Nilai `MdfServiceFee` asal tidak diedit setelah handoff/klaim; koreksi menjadi **peristiwa baru** yang tertaut ke koreksi Medical Fee yang disetujui.
2. Satu koreksi Medical Fee menghasilkan **paling banyak satu** tindak lanjut hilir (idempoten, dijaga indeks unik).
3. Medical Fee tetap pemilik hak jasa; Finance/Payroll tetap pemilik uang, pajak, dan pembukuan. Tidak ada approval baru di Medical Fee untuk hal hilir.
4. Ketidakpastian → tidak diselesaikan otomatis: jadi pengecualian dengan pemilik (bukan tebakan).

## 3. Matriks tindakan per keadaan saat koreksi disetujui

`Tambah` = Addition (jasa naik), `Kurang` = Deduction (jasa turun).

| Keadaan hasil jasa | Tambah | Kurang |
|---|---|---|
| Belum diserahkan/diklaim | Seperti sekarang: ubah `FinalAmount` | Seperti sekarang |
| **AP**, utang belum dibayar | Penyesuaian utang **CREDIT** (utang naik) | Penyesuaian utang **DEBIT** (utang turun) |
| **AP**, sebagian dibayar | CREDIT (sisa naik) | DEBIT bila `≤ sisa`; bila `> sisa` → **pengecualian kelebihan bayar** (F3), tidak otomatis |
| **AP**, lunas | CREDIT membuka sisa baru, status kembali PARTIAL/OUTSTANDING **[VERIFIKASI perilaku status]** | **Pengecualian kelebihan bayar** (tidak ada sisa) |
| **Payroll**, klaim di run `Draft`/`CollectingInput`/`Calculated` | Segarkan nominal klaim terkendali, sebelum run dihitung ulang (PAY-BE-05) | Sama |
| **Payroll**, run sudah `Submitted`+ atau dibayar | Penyesuaian `Add` ke run periode berikutnya (preseden F6) | Penyesuaian pengurang run berikutnya **[VERIFIKASI tipe]**, atau pengecualian bila belum didukung |

Pajak: pada baris AP/Payroll yang belum dibayar, pajak ikut otomatis lewat bruto pajak koreksi (F4). Pada bagian yang sudah dibayar, selisih pajak = koreksi pajak manual Finance (F5).

## 4. Empat keputusan yang diminta

### K1. Siapa yang membuat penyesuaian AP?
- **A (usulan):** sistem membuat otomatis permohonan `FinPayableAdjustment` berstatus `REQUESTED` begitu koreksi Medical Fee disetujui di fee yang sudah punya utang; `RequestedBy` = penyetuju koreksi Medical Fee. Finance hanya memutuskan.
- B: Finance membuat manual dengan merujuk koreksi (risiko lupa; fee dan utang berselisih tanpa peringatan — walau jejak pembayaran sudah menandainya `DOWNSTREAM_CORRECTION_PENDING`).

### K2. Apakah persetujuan Finance berdiri sendiri (maker-checker AP)?
- **A (usulan):** ya. Aturan FIN-DEC-012 berlaku apa adanya: pengaju (penyetuju koreksi Medical Fee) ≠ penyetuju penyesuaian AP. Dua kontrol terpisah: hak jasa (Medical Fee) dan nilai utang (Finance).
- B: persetujuan koreksi Medical Fee cukup; AP otomatis `APPROVED`. Lebih cepat tetapi mengubah utang dan pembukuan tanpa mata Finance — **tidak disarankan**.

### K3. Perlakuan kelebihan bayar (Kurang > sisa utang, atau utang lunas)
- **A (usulan):** tidak otomatis. Koreksi tetap tersimpan tetapi hilir menjadi **pengecualian** `OVERPAYMENT_REVIEW` untuk Finance (pulihkan lewat potongan pembayaran berikutnya atau penagihan, di luar sistem untuk sekarang). Tidak ada saldo negatif.
- B: bangun piutang pegawai/dokter otomatis — membutuhkan keputusan akuntansi baru (akun, pajak) dan tidak ada tempatnya di skema sekarang.

### K4. Penautan koreksi → tindak lanjut hilir (menentukan perlu migration atau tidak)
- **A (usulan):** AP: tambah kolom nullable `MdfServiceFeeAdjustmentId` pada `FinPayableAdjustment` + indeks unik parsial (satu tindak lanjut per koreksi) — **butuh 1 migration kecil**. Payroll: pakai `SourceType = "MdfServiceFeeAdjustment"` / `SourceId` yang sudah ada di `PrlPayrollAdjustment` — **tanpa migration**.
- B: tanpa kolom baru; tautan hanya di teks `Reason`. Tidak ada jaminan idempoten di database dan tidak bisa direkonsiliasi — **tidak disarankan**.

## 5. Rencana kerja BE bila usulan disetujui (urutan)

| Tahap | Isi | Migration | Dependensi |
|---|---|---|---|
| H0 | Rekonsiliasi: perluas `exceptionCodes` jejak pembayaran dengan `OVERPAYMENT_REVIEW` | — | K3 |
| H1 | AP: `Request/Approve/Reject` penyesuaian utang jasa medis (menerapkan F2: saldo, mutasi `PENYESUAIAN`, kejadian `PENYESUAIAN-HUTANG`, maker-checker, kunci per utang), validasi DEBIT ≤ sisa | kolom K4-A | K2, K4 |
| H2 | Medical Fee: bila koreksi disetujui pada fee terkunci → buat tindak lanjut hilir (AP `REQUESTED`, atau Payroll sesuai matriks) dalam transaksi yang sama; `FinalAmount` fee diperbarui hanya bersama tindak lanjut itu | — | H1, K1 |
| H3 | Payroll: tindak lanjut ke `PrlPayrollAdjustment` / segarkan klaim run terbuka | — | F6 diverifikasi |
| H4 | Pajak: pastikan bruto pajak koreksi wajib terisi sebelum pembayaran koreksi; bagian sudah dibayar → arahkan ke koreksi pajak manual | — | FIN-OQ-151 untuk jurnal |
| H5 | Setelah H2 aktif, lepas gerbang 409 hanya untuk keadaan yang punya jalur (matriks §3); sisanya tetap 409 | — | H1–H4 teruji |

## 6. Yang tetap terbuka di luar keputusan ini
- **FIN-OQ-151** (kode kejadian akuntansi koreksi pajak) menahan jurnal koreksi pajak; tidak bisa diselesaikan dari sisi kode.
- Perilaku status utang yang lunas lalu dibuka lagi oleh CREDIT dan dukungan tipe pengurang Payroll belum diverifikasi di source.
- Semua tahap butuh build dan tes oleh Anda; tidak ada yang dijalankan.
