# INT-DISC-001/002 — hasil SQL baca-saja (18 Des 2026)

Sumber: tangkapan layar hasil `INT-DISC-readonly-queries.sql` yang dijalankan pemilik. Saya tidak menjalankan apa pun di database. Basis data yang dikueri belum disebut pemilik (dev/staging/produksi) — **perlu dikonfirmasi**.

## A. Migration terapan
| Cek | Hasil |
|---|---|
| A1 — migration terakhir | `20261216040727_AddPayrollFundingAllowanceRateAndMdfSharingPayer` (terbaru). Tidak ada migration setelah itu. |
| A2 — empat migration yang dibutuhkan | `AddPayrollBpjsAndDoctorServiceTaxGross`, `AddMdfDoctorReviewAndDispute`, `AddCrmFoundationComplaintSurvey`, `AddPayrollFundingAllowanceRateAndMdfSharingPayer` — **semuanya Applied = true**. |

Kesimpulan: DB sudah di titik 16 Des 2026. Migration `IdempotencyKey` (MDF-SAFE-001) dan kolom `MdfServiceFeeAdjustmentId` (H1/H2) **belum ada** — sesuai harapan.

## B. Indeks & kolom
- B2: 0 baris → `IdempotencyKey` / `IdempotencyRequestHash` belum ada di `MdfServiceFeeAdjustment`. Sesuai harapan; DDL wajib diterapkan sebelum BE baru dijalankan.
- B1 (indeks aktual ada, 25 baris):
  - `FinMedicalServicePayable`: `IX_..._SourceFee` unik pada `SourceMedicalServiceFeeId` WHERE `IsDelete=false` (**tidak mengecualikan CANCELLED**: utang yang dibatalkan tetap memblokir utang baru untuk fee yang sama); `IX_..._PayableNumber` unik.
  - `MdfFinanceHandoff`: `HandoffKey` unik, `ServiceFeeId` unik (keduanya WHERE `IsDelete=false`).
  - `MdfServiceFee`: `FeeNumber`, `PeriodId+PayeeType+PayeeReferenceId` unik WHERE `IsDelete=false` → satu fee per periode per penerima.
  - `MdfServiceFeeAdjustment`: `AdjustmentNumber` unik.
  - `UX_PrlPayrollVariableInput_MedicalFeeClaim` **ada**, unik pada `SourceId`, filter memuat `IsDelete=false` dan `SourceType='MdfServiceFee'`; ekor filter (`InputStatus`) terpotong di tangkapan → **belum terbaca**.
- Perlu dicek ulang dari teks `indexdef`: `IX_MdfFinanceHandoff_PeriodCode_PayeeType` di tangkapan tampak unik, padahal source (`MdfFinanceHandoffConfiguration.cs:55`) non-unik. Bila benar unik, itu drift DB↔source dan melarang lebih dari satu handoff per periode+jenis penerima.

## C. Profil data & konflik jalur — SEMUA KOSONG
C1–C7 mengembalikan **0 baris**. Karena C1 (sebaran status × jalur) kosong, artinya **tidak ada satu pun `MdfServiceFee` aktif** di database ini. Maka "0 baris" pada C2–C7 adalah **kosong karena tidak ada data, bukan bukti bahwa rekonsiliasi REC-05/07/09/10 benar**. Rekonsiliasi tersebut belum terbukti pada data nyata.

## D. Trace invoice
| Cek | Hasil |
|---|---|
| D1 — invoice FINAL/CLOSED beda bulan UTC vs WIB | 0 baris → tidak ada sampel nyata untuk uji batas 31 Jan/1 Feb; uji DEC-10 harus pakai data fixture. |
| D2 — multi-penerima jasa per baris tagihan | 0 baris (tidak ada `MdfServiceFeeDetail`). |
| D3 — invoice multi-kategori | 7 invoice (5, 3, 3, 2, 2, 2, 2 kategori) → invoice FINAL/CLOSED ada; sampel multi-kategori tersedia. |
| D4 — fee Approved/HandedOff per jalur | 0 baris. |
| D5 — trace satu invoice | 0 baris (UUID penanda/tidak ada rincian jasa). |

## Dampak pada INT-DISC
- **INT-DISC-001:** migration terapan + indeks aktual **terverifikasi** (🟢 untuk bagian ini); sisa: ekor filter indeks Payroll, status unik `PeriodCode_PayeeType`, daftar endpoint/izin.
- **INT-DISC-002 (≥10 invoice trace):** tidak ada trace (hanya D3, 7 invoice tanpa fee). **Diterima pemilik 18 Des 2026**: database memang tidak berisi hasil jasa, data uji tidak dibuat. Risiko residual: REC-05/07/09/10 belum terbukti pada data nyata; dijaga tes otomatis di Fase 1.
- **Fase 0 dinyatakan selesai oleh pemilik (18 Des 2026)**; lanjut Fase 1 (lihat bagian di bawah).

---

# Fase 1 — audit izin Medical Fee dan tes (18 Des 2026) — BUILD & TES NOT RUN

## Audit izin (8 controller, 84 endpoint, dibaca dari source)
- Seluruh controller: `[Authorize]` di kelas, `[AccessController]` modul `MEDICAL_FEE_MANAGEMENT`, tanpa `[AllowAnonymous]`; setiap endpoint punya tepat satu `[AccessPermission]` atas sumber daya controllernya sendiri.
- Aksi sensitif sudah punya izin sendiri: `RequestAdjustment` ≠ `ApproveAdjustment` (juga dipakai penolakan), `SetTaxGross`, `Verify`, `Approve`/`Close` periode, `Acknowledge` vs `Manage` (resend, reroute pegawai), `Waive`, `GrantException`, `ResolveDispute`, `ManageSetting`.
- Jejak pembayaran lintas modul (`payment-trace`) hanya memakai `View`; tanpa identitas penerima; pembatasan data tenaga medis lewat `MedicalFeeDataRestrictionPolicy`.
- **Temuan 1 (keputusan pemilik):** `POST periods/{id}/reopen` memakai izin `MedicalFeePeriods:Calculate`, tidak ada izin `Reopen` sendiri. Membuka kembali periode yang sudah dihitung/diverifikasi setara kewenangannya dengan menghitung. Tidak diubah (mengubah nama izin = perubahan registry/Akses Role).
- **Temuan 2:** peran baca-saja yang punya `MedicalFeeServiceFees:View` dapat melihat jejak Finance/Payroll/AP per fee. Belum dinilai terhadap pemetaan peran lingkungan.
- Belum diaudit: izin pada sisi Finance (`FinMedicalServicePayable*`) dan Payroll (klaim/variabel input) untuk data jasa medis.

## Tes yang ditulis (belum dijalankan)
- `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeePermissionMatrixTests.cs` — refleksi: login, tanpa anonymous, satu izin per endpoint, sumber daya sendiri, non-GET tidak memakai izin baca, GET tidak memakai izin tulis, pemisahan ajukan/setujui/bruto-pajak/verifikasi/periode/handoff, jumlah 8 controller / 84 endpoint.
- `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeeAdjustmentGuardTests.cs` — SQLite dalam memori: idempotency (tanpa key, key >100, ulang sama = satu baris, setelah "restart" konteks, muatan beda = konflik, pengaju beda terpisah), maker-checker (setujui/tolak sendiri, setujui dua kali), gerbang hilir (klaim Payroll aktif 409; Cancelled/Rejected tidak memblokir; penyerahan Created/Failed 409; Withdrawn tidak; HandedOff tanpa jejak 409; utang tanpa ACK 409; utang+ACK membuat `FinPayableAdjustment` REQUESTED dan saldo utang tak berubah; utang CANCELLED tidak dihitung; tolak tidak mengubah nilai).
- **Tidak dibuktikan oleh tes ini** (hanya bisa di PostgreSQL): dua permintaan serentak sungguhan, indeks unik tersaring, isolasi Serializable, advisory lock intake AP. Tidak ada tes FE.

## Audit izin Finance dan Payroll (18 Des 2026, lanjutan) — BUILD & TES NOT RUN
Dibaca dari source: `FinanceMedicalServicePayablesController` (7 endpoint), `FinancePaymentsController` (14), `PayrollMedicalFeeIntakeController` (2), `PayrollVariableInputsController` (12), `PayrollReportsController` (15). Semua: `[Authorize]`, tanpa anonim, jumlah `[AccessPermission]` = jumlah endpoint, sumber daya = `ControllerName`.

**Sudah baik**
- Finance: `Read` / `Intake` / `ApproveAdjustment` (setujui dan tolak memakai izin sama). Izin ini **berbeda** dari `MedicalFeeServiceFees:ApproveAdjustment`, jadi maker-checker AP berdiri terpisah dari Medical Fee. Nama penerima di daftar utang tersamar kecuali pemegang `ReadPayeeIdentity`.
- Pembayaran: buat/ajukan/setujui/tandai-dibayar/batal/koreksi-pajak punya izin sendiri-sendiri; maker-checker pembayaran + jenjang persetujuan di service (`FinancePaymentService` baris ±450).
- Payroll: klaim jasa medis `Read` vs `Claim`. Input variabel manual hanya menyentuh baris `SourceType = PayrollManualInput` (`ManualInputs(runId)` di `PayrollVariableInputService`), jadi klaim jasa medis (`MdfServiceFee`) tidak dapat diubah, disetujui, atau dibatalkan lewat endpoint input variabel.
- Laporan `service-fees` dan `service-fee-lines` menuntut izin khusus `ViewMedicalFeeAmount`; `remuneration-details` menyembunyikan kolom jasa medis tanpa izin itu.

**Temuan**
- **F-1 (sedang):** `GET remuneration-approvals` (izin `PayrollReport:ViewAmount`) mengembalikan `MedicalServiceFee` (total jasa medis per run) tanpa memeriksa `ViewMedicalFeeAmount`, padahal `remuneration-details` memeriksanya. Total per run, bukan per penerima; pada run berpegawai satu orang sama dengan nominal individu. Belum diubah: butuh keputusan pemilik (sembunyikan kolom tanpa izin, seperti `remuneration-details`, atau terima sebagai ringkasan).
- **F-2 (rendah/desain):** pembayaran utang jasa medis memakai izin `FinancePayment` yang sama dengan pembayaran pemasok; tidak ada izin khusus utang jasa medis. Pemisahan tugas bergantung pada Submit/Approve/MarkPaid dan maker-checker di service. Dikunci tes agar perubahan terlihat; bukan ditandai sebagai kekurangan yang pasti.
- **F-3 (rendah):** `GET variable-inputs/correctable-earnings` memakai izin `Create` (GET tetapi izin tulis). Disengaja (dipakai form koreksi) — dikecualikan dari tes "GET hanya izin baca".
- Tidak ada temuan kritis: tidak ada endpoint hilir jasa medis tanpa izin.

**Tes:** `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeeDownstreamPermissionTests.cs` (refleksi; `TheoryData<Type>` tampil sebagai satu entri per teori di penjelajah tes).
**Belum diaudit:** izin Akunting (kejadian PENYESUAIAN-HUTANG belum ada), worker intake AP (`FinanceMedicalServicePayableIntakeWorker`, berjalan tanpa pengguna), SignalR hub bisnis, dan pemetaan peran-ke-izin di lingkungan.

## F-1/F-2/F-3 — keputusan pemilik dan penerapan (18 Des 2026) — BUILD & TES NOT RUN, TANPA MIGRATION
**F-1 (P1) diterapkan di backend saja:**
- `PayrollRemunerationApprovalItemResponse.MedicalServiceFee` kini `decimal?` (null = tanpa izin, nol = memang nol).
- `PayrollReportsController.GetRemunerationApprovals` memeriksa `PayrollReport:ViewMedicalFeeAmount`; `PayrollInsightService.GetRemunerationApprovalsAsync(query, includeMedicalFee, ct)` memakai nilai sebenarnya untuk rumus (Gaji & Tunjangan) dan hanya mengirim nominal bila berizin.
- Jalur dashboard (`GetDashboard` → `FillRemunerationAsync`) juga: baris sumber "Jasa tenaga medis" pada rincian penghasilan bernilai null tanpa izin itu (temuan tambahan dari analisis pemilik, terverifikasi di source).
- FE tidak diubah: `formatAmountOrHidden` menampilkan teks "tidak ditampilkan" untuk null (`amountColumn` di `payroll-insight-pages.jsx`).
- Tes: `PayrollInsightMedicalFeeMaskingTests.cs` (null tanpa izin, nominal dengan izin, nol sungguhan, rumus lain tak berubah, izin endpoint tetap `ViewAmount`).

**Belum ditutup (prioritas 2, butuh keputusan):** inferensi nominal dari total. `GrossPay`/`NetPay` pada approvals dan `RemunerationTotal` pada dashboard masih memuat jasa medis, jadi nominal tersembunyi dapat dihitung dengan pengurangan (pasti pada run satu pegawai). Tes `Run_satu_pegawai_masih_membuka_nominal_lewat_aritmetika_bruto_DIKETAHUI` mendokumentasikannya. Opsi: ambang agregat minimum, atau menyembunyikan bruto/netto/total tanpa izin.

**F-2 (P3) dipertahankan:** `FinancePayment` bersama; `ApproveAsync` memeriksa penyetuju ≠ pengaju + jenjang. Terverifikasi: `MarkPaid` mensyaratkan status Approved tetapi **tidak** melarang pelaksana pembayaran = penyetuju. Keputusan kebijakan terbuka (pengaju/penyetuju/pelaksana harus berbeda?) dan izin khusus pembayaran jasa medis.
**F-3 (P3) dipertahankan:** `correctable-earnings` memakai `PayrollVariableInput:Create` DAN, di dalam aksi, `PayrollReport:ViewEmployeeAmount` (403 bila tidak punya). Tidak diubah; kedua syarat perlu dijaga tes regresi (belum ada tes HTTP untuk 403 ini).

## Pengaman FE untuk 409 koreksi jasa medis (18 Des 2026) — FE saja, layar BELUM DILIHAT di browser
Sebelum: semua 409 jatuh ke toast umum "Gagal Memproses"; modal Setujui tetap terbuka sehingga mudah dikirim ulang, dan data tidak dimuat ulang.
Sekarang (`fee-period-utils.jsx` → `classifyAdjustmentConflict`, dipasang di efek galat `use-medical-fee-period-workspace.jsx`): 409 pada ajukan/setujui/tolak koreksi dibedakan dari isi pesan BE (BE tidak mengirim kode galat):
- data basi (rowVersion) → "Data Koreksi Sudah Berubah";
- Idempotency-Key bentrok → "Pengajuan Sudah Pernah Tercatat", modal ditutup (kunci baru lahir saat dibuka lagi), pengguna diarahkan memeriksa daftar;
- pengajuan bersamaan → modal tetap terbuka (aman dikirim ulang, tidak ada yang tersimpan);
- persetujuan ditolak karena jalur hilir (klaim Payroll, penyerahan Finance, utang AP) → "Koreksi Belum Dapat Disetujui", pesan server + "Nilai jasa tidak berubah dan koreksi tetap menunggu keputusan"; modal setuju ditutup.
Setiap kasus memuat ulang daftar koreksi dan hasil jasa. Tanpa komponen baru dan tanpa perubahan BE.
Tes: `tests/unit/medical-fee-adjustment-conflict.test.mjs` (12 tes) + tes koreksi yang sudah ada = 22 lulus (dijalankan 18 Des). Lint: 0 error; 2 peringatan `set-state-in-effect` lama pada hook yang sama.
**Keterbatasan:** pembedaan memakai teks pesan BE, jadi rapuh bila redaksi BE diubah (tes mengunci redaksi saat ini); sebaiknya BE kelak menambah kode galat. **Belum dicakup:** layar Finance untuk antrean `FinPayableAdjustment` (REQUESTED/OVERPAYMENT_REVIEW) belum ada sama sekali di FE; halaman klaim Payroll jasa medis tidak diperiksa; 409 pada aksi periode/handoff lain tetap lewat toast umum.
