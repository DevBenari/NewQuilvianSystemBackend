# Fase 10 — Rekonsiliasi lintas modul jasa medis + akuntansi (18 Des 2026)

Sumber: master plan §4.9 (ACC-BE-01..05, ACC-FE-01) dan §9.1/§9.2 (REC-01..14). Status: **di source, belum dibuild, tes BE belum dijalankan, layar belum dilihat di browser.**

## 1. Keputusan pemilik (18 Des 2026)

| Keputusan | Pilihan |
|---|---|
| Cakupan REC | Rantai jasa medis + akuntansi: REC-04..11, 13, 14. **REC-01, 02, 03, 12 tampil "Belum Dicakup"** (bukan lulus). REC-12 menunggu keputusan lima kategori (DEC-08). |
| Penyesuaian utang AP yang disetujui (R-2) tanpa kejadian `PENYESUAIAN-HUTANG` | **Hanya dilaporkan** sebagai pengecualian `ACCOUNTING_EVENT_NOT_EMITTED`. Tidak ada kejadian baru yang ditulis, payload/arah DEBIT-CREDIT tidak diubah. Kontrak kejadian tetap menunggu Accounting (lihat `USULAN-kontrak-kejadian-penyesuaian-utang-jasa-medis-2026-12-18.md`). |
| Layar | Konsol baca-saja baru `/finance/service-fee-reconciliation`. Tanpa tombol posting ulang, tanpa perbaikan nilai. |

## 2. Temuan yang mendasari keputusan kedua

`FinanceMedicalServicePayableAdjustmentService` tidak menulis kejadian `PENYESUAIAN-HUTANG`; jalur pemasok juga tidak. Konsekuensi: utang jasa yang disesuaikan setelah diakui membuat saldo subledger AP berbeda dari jurnal Accounting sampai kontrak kejadian disahkan. Konsol sekarang menampilkan selisih itu apa adanya.

## 3. Yang dibangun

### Backend (`Areas/Corporate/FinanceManagement/ServiceFeeReports/`)
- `GET api/v1/corporate/finance-management/service-fee-reconciliation` — izin `FinanceServiceFeeReconciliation:Read` (satu aksi, hanya GET). Parameter: `periodCode`, `code`, `owner`, `maxRows` (1–500, bawaan 200). Salah → 400.
- `ServiceFeeReconciliationService` — baca-saja, batch: satu query hasil jasa (pindai ≤5.000, `Truncated` bila terpotong) lalu satu query per sumber pembanding berbatas himpunan Id; selebihnya di memori.
- Perubahan berkas lama: `ServiceFeeReportService` — `FeeTrace`, `LoadFeeTracesAsync`, `FeeExceptions` dibuat `internal` agar jalur bayar dan selisih utang AP **memakai fungsi yang sama** dengan laporan FIN-02 (satu definisi, bukan salinan). Registrasi DI di `BillingManagementServiceCollectionExtensions.cs`.
- Tanpa tabel/kolom baru. **Tanpa migration. Tanpa DDL.**
- Respons tidak memuat nama pasien atau penerima; telusur lewat nomor hasil jasa, utang, pembayaran, kejadian.

### Matriks REC

| Butir | Kode pengecualian | Pemilik | Sumber |
|---|---|---|---|
| REC-01/02/03 | — | — | **Belum dicakup** |
| REC-04 | `UNIT_DUPLICATION` | Billing | rincian jasa ganda (SourceDomain+SourceDetailId+Role) dan baris invoice aktif ganda per invoice |
| REC-05 | `MEDICAL_FEE_TOTAL_MISMATCH` | Medical Fee | gross vs jumlah rincian; koreksi vs koreksi Approved; final = gross + koreksi |
| REC-06 | `SHARING_RULE_UNRESOLVED` | Medical Fee | aturan ada, peran sama, tanggal layanan dalam masa berlaku (satu baris per hasil jasa) |
| REC-07 | `PAYMENT_ROUTE_CONFLICT`, `PAYMENT_ROUTE_MISMATCH`, `FEE_NOT_ROUTED` | Medical Fee | fungsi bersama `FeeExceptions` |
| REC-08 | `PAYROLL_CLAIM_MISMATCH` | Payroll | klaim asal + input koreksi aktif vs nilai akhir |
| REC-09 | `AP_PAYABLE_MISMATCH` | Finance AP | fungsi bersama `FeeExceptions` |
| REC-10 | `AP_BALANCE_MISMATCH` | Finance AP | awal = sisa + dibayar + disesuaikan |
| REC-11 | `PAYMENT_STATUS_MISMATCH` | Finance AP | status vs angka; terbayar vs alokasi pembayaran Paid (bersih pembalikan) |
| REC-12 | — | — | **Belum dicakup** (DEC-08) |
| REC-13 | `ACCOUNTING_EVENT_MISSING/PENDING/FAILED/AMOUNT_MISMATCH/DATE_MISMATCH/DUPLICATE/NOT_EMITTED` | Integrasi Akuntansi | kotak keluar Finance (`FinAccountingEventOutbox`) |
| REC-14 | `TAX_GROSS_MISSING` | Pajak (Payroll) | `MedicalFeeTaxGrossReader` untuk hasil jasa dokter Approved/HandedOff |

Aturan REC-13: pengakuan = kejadian `PENGAKUAN-HUTANG-DOKTER` per utang (nilai = nilai awal utang; tanggal akuntansi = akhir periode jasa); pembayaran = `PEMBAYARAN-HUTANG-DOKTER` per pembayaran MEDICAL_SERVICE berstatus Paid (nilai = total − deposit; ≤0 tidak menuntut kejadian). `PENDING/HELD_FOR_FINALIZATION/SENT` = WARNING; `HELD/FAILED` = ERROR. Nomor jurnal yang sama pada >1 kejadian = jurnal ganda. Status dibaca dari kotak keluar Finance; jurnal di Accounting tidak dibuka.

Lima pencocokan dua sumber (tie-out) selalu dikembalikan: rincian vs gross; nilai akhir jasa vs utang efektif; utang vs kejadian pengakuan; terbayar vs alokasi; pembayaran vs kejadian pembayaran.

### Frontend
- Route `/finance/service-fee-reconciliation`; menu "Rekonsiliasi Jasa Medis" (grup Cash Monitoring, izin `FinanceServiceFeeReconciliation:Read`, tambahan satu butir pada `menu-items.jsx`).
- Komposisi base component yang ada (Hero, DataFilter, SummaryGrid, DataTable, BaseDetailSection, InformationAlert); tanpa CSS atau komponen baru.
- Isi: kartu ringkasan (hasil jasa, pengecualian, pencocokan belum cocok, kejadian terposting/menunggu/bermasalah, butir belum dicakup); tabel 14 butir REC (OK / Ada Pengecualian / Belum Dicakup); tabel pencocokan dua sumber; status kejadian akuntansi; tabel pengecualian dengan pemilik, rujukan, status kejadian, seharusnya/sebenarnya.
- Filter: kode periode (TTTT-BB, divalidasi), pemilik modul, kode pengecualian, batas baris.
- Keadaan: memuat, kosong, galat + Coba Lagi, tanpa izin (AccessDeniedGate), terpotong (Truncated), daftar dipotong batas baris.
- Satu-satunya tombol adalah "Coba Lagi" (memuat ulang laporan). Tidak ada aksi tulis; dijaga tes.

## 4. Yang TIDAK dilakukan / batasan jujur

- Jasa yang dibayar lewat Payroll dijurnal oleh run Payroll; **sisi akuntansinya tidak diperiksa** di konsol ini (hanya klaim vs nilai akhir, REC-08).
- Gerbang master plan "tanpa jurnal ganda": konsol **mendeteksi** kejadian ganda per fakta dan nomor jurnal ganda; pencegahan tetap oleh unique index outbox (EventNumber; Module+SourceTransactionId+EventType+SourceVersion). Tidak ada perubahan pada penulis kejadian.
- Tes paritas satu-per-satu terhadap `MedicalFeePaymentTraceReader` **belum ditulis**: kode jalur dan selisih utang memakai fungsi bersama dengan laporan FIN-02, bukan salinan; paritas dengan pembaca jejak Medical Fee belum dibuktikan oleh tes.
- Performa pada ≥5.000 hasil jasa dan terjemahan query pada PostgreSQL belum dibuktikan (tes memakai SQLite).
- "Contoh rekonsiliasi yang ditandatangani" (gerbang Fase 10) adalah langkah manusia: lihat §6.

## 5. Bukti

UI GATE: REUSE seluruhnya (Hero, DataFilter, FilterSelect, SummaryGrid, DataTable, BaseDetailSection, InformationAlert, StatusBadge, FinanceBreadcrumb, AccessDeniedGate); NEW hanya view/kolom/hook/utils/konstanta/service domain; tanpa CSS baru. css-check: 0 temuan (2 berkas view).
AUTOMATED TEST (FE): `finance-service-fee-reconciliation-phase10.test.mjs` 15/15 lulus; bersama tes Fase 9 31/31. ESLint exit 0 dengan 1 peringatan `react-hooks/set-state-in-effect` pada hook (pola yang sama dengan hook Finance yang sudah ada).
AUTOMATED TEST (BE): `ServiceFeeReconciliationPhase10Tests.cs` (40 metode, ±48 kasus dengan Theory: tiap kode REC dengan data cacat, data sehat tanpa pengecualian + semua tie-out cocok, 14 butir dan 4 NOT_COVERED, filter kode/pemilik/periode, batas baris + ERROR didahulukan, validasi 400, baca-saja lewat snapshot sebelum/sesudah, tanpa identitas) dan satu kasus matriks izin di `MedicalFeeDownstreamPermissionTests.cs` — **NOT RUN** (BE belum dibuild).
MANUAL TEST: NOT RUN.
VISUAL CHECK: NOT RUN (belum dilihat di browser).
BE build: **NOT BUILT.** Catatan carry-over: proyek tes Pharmacy mungkin tidak terkompilasi karena beberapa tes Billing lama memakai properti yang tidak ada di model (belum diverifikasi, tidak terkait berkas Fase 10).

## 6. SQL baca-saja untuk contoh rekonsiliasi (tanda tangan)

Aman diulang; tidak mengubah data. Nama tabel dan kolom diambil dari model C# dan **belum dijalankan** (saya tidak menjalankan SQL). Ganti `'2027-01'` dengan periode yang dipilih.

```sql
-- A. Rincian vs gross hasil jasa (harus sama)
SELECT p."PeriodCode",
       (SELECT COALESCE(SUM(d."CalculatedAmount"),0) FROM public."MdfServiceFeeDetail" d
          JOIN public."MdfServiceFee" f2 ON f2."Id" = d."ServiceFeeId"
         WHERE NOT d."IsDelete" AND NOT f2."IsDelete" AND f2."PeriodId" = p."Id") AS rincian,
       COALESCE(SUM(f."GrossAmount"),0) AS gross_hasil_jasa
  FROM public."MdfFeePeriod" p
  JOIN public."MdfServiceFee" f ON f."PeriodId" = p."Id" AND NOT f."IsDelete"
 WHERE p."PeriodCode" = '2027-01'
 GROUP BY p."Id", p."PeriodCode";

-- B. Nilai akhir hasil jasa vs utang efektif (awal - disesuaikan), hanya hasil jasa yang punya utang
SELECT COALESCE(SUM(f."FinalAmount"),0) AS final_hasil_jasa,
       COALESCE(SUM(pay."OriginalAmount" - pay."AdjustedAmount"),0) AS utang_efektif
  FROM public."MdfFeePeriod" p
  JOIN public."MdfServiceFee" f ON f."PeriodId" = p."Id" AND NOT f."IsDelete"
  JOIN public."FinMedicalServicePayable" pay ON pay."SourceMedicalServiceFeeId" = f."Id"
       AND NOT pay."IsDelete" AND pay."Status" <> 'CANCELLED'
 WHERE p."PeriodCode" = '2027-01';

-- C. Utang diakui vs kejadian pengakuan di kotak keluar Finance
SELECT COALESCE(SUM(pay."OriginalAmount"),0) AS utang_awal,
       COALESCE(SUM(e."Amount"),0) AS kejadian_pengakuan,
       COUNT(*) FILTER (WHERE e."Id" IS NULL) AS utang_tanpa_kejadian
  FROM public."MdfFeePeriod" p
  JOIN public."MdfServiceFee" f ON f."PeriodId" = p."Id" AND NOT f."IsDelete"
  JOIN public."FinMedicalServicePayable" pay ON pay."SourceMedicalServiceFeeId" = f."Id"
       AND NOT pay."IsDelete" AND pay."Status" <> 'CANCELLED'
  LEFT JOIN public."FinAccountingEventOutbox" e ON e."SourceTransactionId" = pay."PayableNumber"
       AND e."EventTypeCode" = 'PENGAKUAN-HUTANG-DOKTER' AND NOT e."IsDelete"
 WHERE p."PeriodCode" = '2027-01';

-- D. Sebaran status kejadian utang jasa
SELECT e."EventTypeCode", e."DeliveryStatus", COUNT(*) AS jumlah, SUM(e."Amount") AS nilai
  FROM public."FinAccountingEventOutbox" e
 WHERE NOT e."IsDelete"
   AND e."EventTypeCode" IN ('PENGAKUAN-HUTANG-DOKTER','PEMBAYARAN-HUTANG-DOKTER','PENYESUAIAN-HUTANG')
 GROUP BY 1,2 ORDER BY 1,2;

-- E. Nomor jurnal yang dipakai lebih dari satu kejadian (harus kosong)
SELECT e."AccountingJournalNumber", COUNT(*) AS kejadian
  FROM public."FinAccountingEventOutbox" e
 WHERE NOT e."IsDelete" AND e."AccountingJournalNumber" IS NOT NULL
 GROUP BY 1 HAVING COUNT(*) > 1;
```

Langkah tanda tangan: (1) pilih satu periode yang sudah ditutup; (2) buka `/finance/service-fee-reconciliation` dengan periode itu dan catat kartu, pencocokan, dan pengecualian; (3) jalankan A–E dan cocokkan angkanya dengan layar; (4) pemilik Finance dan perwakilan Accounting menandatangani bahwa angka cocok atau selisihnya dijelaskan.

| Periode | Tanggal | Hasil jasa | Pengecualian di layar | Selisih dijelaskan | Finance | Accounting |
|---|---|---|---|---|---|---|
| | | | | | | |

## 7. Urutan rilis

Tidak ada DDL Fase 10. Izin baru `FinanceServiceFeeReconciliation:Read` perlu diberikan ke peran Finance/Accounting (didaftarkan otomatis lewat atribut pengendali, seperti `FinanceServiceFeeReport`). BE dulu, lalu FE.
