# Fase 7 — Payroll Medical Fee End-to-End (PAY-BE-01..11, PAY-FE-01..08)

Tanggal: 18 Desember 2026. Status keseluruhan: **🟡 selesai di source; BE NOT BUILT, tes BE NOT RUN, layar FE belum dilihat di browser.**
Tanpa migration dan tanpa perubahan skema (tidak ada DDL baru di fase ini).

Gerbang fase: nilai jasa masuk bruto + pajak + net **satu kali**; tanpa klaim ganda; status bayar andal.

## Keputusan pemilik (18 Des 2026)

| Butir | Keputusan |
|---|---|
| PAY-BE-05 | Klaim dan nilai jasa Medical Fee berbeda → **run diblokir** per jasa (nomor jasa, nilai klaim, koreksi, nilai akhir). Tidak ada penyegaran nominal otomatis. Run Approved/Paid tidak pernah disentuh. |
| PAY-BE-11 | Jasa pegawai yang sudah berhenti **tetap Ditahan dan diputuskan manual**. Tidak ada run final khusus. Jalur keluar: Medical Fee > Jasa Ditahan > Putuskan Jalur (Fase 6) agar dibayar Finance AP. |

## Matriks status

| Task | Status | Bukti / catatan |
|---|---|---|
| PAY-BE-01 Preflight | 🟡 | `PayrollMedicalFeeReadinessService` + `GET /medical-fee-intake/readiness` (izin `PayrollMedicalFeeIntake:Read`). Memeriksa: saklar, komponen `MEDICAL_SERVICE_FEE` (aktif, Earning, kena pajak), komponen koreksi, jasa Approved tanpa jalur, klaim aktif ganda, indeks unik (`pg_indexes`, UNKNOWN di non-PostgreSQL), periode (status 3 bisnis, tahun fiskal wajar), jasa ditahan per penyebab, jasa tanpa profil payroll. Izin per peran **tidak** dapat diperiksa dari aplikasi → baris UNKNOWN berisi petunjuk manual. |
| PAY-BE-02 Klaim unik per sumber | 🟡 | Indeks unik klaim sudah ada. Baru: input **manual dan impor** atas komponen jasa medis ditolak (`PayrollVariableInputService`), karena indeks unik tidak mencakup `SourceType` manual. |
| PAY-BE-03 AutoClaim dalam transaksi run | 🟡 | Sudah ada. Baru: HELD hanya diambil bila penyebab `PAYROLL_PROFILE_INACTIVE` atau data lama tanpa penyebab; HELD karena HR/Finance/pemilik **tidak** diambil walau penerima ada di run (konsekuensi keputusan Fase 6). Posisi baru `HELD_OWNER_ACTION`. |
| PAY-BE-04 Carry-forward | 🟡 | Respons kandidat memuat `payrollPeriodCode`, `claimedAt`, `claimReason`, `isCarryForward` (periode Medical Fee berakhir sebelum periode Payroll tujuan dimulai), `claimRunStatus`. `serviceDate` dan periode jasa tidak disentuh (diuji). |
| PAY-BE-05 Selisih sebelum kunci | 🟡 | `FindClaimMismatchBlockersAsync` dipanggil di `PayrollRunService.CalculateAsync`; blocker masuk ringkasan validasi sehingga run tidak dapat diajukan. Rumus sama dengan `PAYROLL_CLAIM_MISMATCH` jejak pembayaran (klaim + koreksi aktif ≠ nilai akhir). |
| PAY-BE-06 Batal / reversal | 🟡 sebagian | Run belum final: klaim dilepas saat batal (sudah ada). Run Approved/Paid: `CancelAsync` menolak run final; **perubahan nilai** sesudah klaim ditangani delta H3. **Pembalikan seluruh jasa yang sudah dibayar = NEEDS DECISION, tidak dibangun** (tidak ada pelepasan klaim yang tidak aman). |
| PAY-BE-07 Pajak karyawan | 🟡 (sudah ada, diperkuat) | Jasa lewat komponen kena pajak satu kali di mesin; koreksi pengurang menurunkan bruto kena pajak; input manual atas komponen yang sama kini ditolak. |
| PAY-BE-08 Pelacakan | 🟡 | Tahap diturunkan BE: `NOT_ELIGIBLE`, `READY_TO_CLAIM`, `CLAIMED`, `CALCULATED`, `APPROVED`, `SENT`, `PAID` dari klaim → run → instruksi bayar (resolver bersama `PayrollSalaryPaymentStatusResolver`) → slip. Dasar bruto/pajak/net penerima **hanya** bagi pemegang `PayrollRun:ReadEmployeeDetail` (mengandung gaji pokok); selain itu null. |
| PAY-BE-09 Audit default false | 🟡 | `MedicalFeePayrollPathEnabled` bawaan false (diuji); AutoClaim saat mati hanya menghitung "menunggu". |
| PAY-BE-10 Regresi periode | 🟡 | Tes murni: 8 status internal → 3 status bisnis; periode 2026/2027 termasuk 21 Des 2026–20 Jan 2027 lolos aturan kalender; FY 2000 untuk tanggal 2026 ditolak. Kesiapan menandai periode FY < 2020 dan FY tidak cocok kalender. |
| PAY-BE-11 Jasa terlambat / pegawai berhenti | 🟡 | Posisi `HELD_NO_PAYROLL_PROFILE` kini membawa pemilik "Payroll" dan petunjuk Putuskan Jalur; hitungan masuk panel kesiapan (`STRANDED_FEES`). Tanpa run final khusus (keputusan pemilik). |
| PAY-FE-01 Intake + modal klaim | 🟡 | Dipakai ulang; kolom Pelacakan, Klaim (asal→tujuan, alasan, nomor bayar/slip), Dasar di Payroll. |
| PAY-FE-02 Persiapan Penggajian dipulihkan | 🟡 | Tombol "Buka Payroll Run" dan panel kesiapan data HRD tetap; dikunci tes (bukan Coming Soon). |
| PAY-FE-03 Status | 🟡 | Belum layak, siap diklaim, diklaim, terhitung di run, disahkan, pembayaran berjalan, terbayar, carry-forward, HELD (owner action) — semua dari BE; kontrak dikunci tes terhadap DTO BE. |
| PAY-FE-04 Panel kesiapan opsional | 🟡 | `PayrollMedicalFeeReadinessPanel` di Persiapan Penggajian dan Integrasi Jasa Medis; tanpa izin baca tidak tampil; galat hanya peringatan; tidak memblokir. |
| PAY-FE-05..08 Detail penerima, sumber slip, laporan | ⚪ sebagian | Nomor jasa, run, instruksi bayar, slip, periode asal/tujuan tampil di Integrasi Jasa Medis. **Belum**: baris sumber jasa di dalam detail penerima run, di slip itu sendiri, dan laporan khusus — butuh perubahan BE (snapshot slip/endpoint laporan) dan tidak dikerjakan. |

## Perilaku yang berubah (butuh kesadaran operasional)

1. Jasa HELD dengan penyebab HR/Finance/pemilik **tidak lagi** ikut run walau penerimanya punya profil payroll. Mereka harus diselesaikan di Medical Fee (nilai ulang atau Putuskan Jalur).
2. Run yang memuat klaim berselisih nilai kini punya blocker; harus diselesaikan sebelum diajukan. Hitung ulang tidak mengubah nominal klaim.
3. Input manual/impor dengan komponen `MEDICAL_SERVICE_FEE` kini ditolak (400). Pakai klaim dari Medical Fee.
4. Endpoint daftar kandidat memerlukan `PayrollRun:ReadEmployeeDetail` untuk melihat bruto/pajak/net; tanpa itu kolom "Dasar di Payroll" menampilkan keterangan, bukan angka.

## DDL

Tidak ada. Prasyarat dari fase sebelumnya tetap berlaku (DDL Fase 6 untuk tiga kolom `MdfServiceFee` + CHECK; izin `MedicalFeeHandoff:DecideHeldRoute`).

## Audit baca-saja (aman diulang)

```sql
-- 1) Klaim aktif ganda per hasil jasa (harus 0 baris)
SELECT "SourceId", COUNT(*) FROM public."PrlPayrollVariableInput"
WHERE NOT "IsDelete" AND "SourceType" = 'MdfServiceFee' AND "SourceId" IS NOT NULL
  AND "InputStatus" NOT IN ('Cancelled','Rejected')
GROUP BY "SourceId" HAVING COUNT(*) > 1;

-- 2) Indeks pengaman klaim dan koreksi (harus 2 baris)
SELECT indexname FROM pg_indexes WHERE schemaname='public'
  AND indexname IN ('UX_PrlPayrollVariableInput_MedicalFeeClaim','UX_PrlPayrollVariableInput_MedicalFeeCorrection');

-- 3) Klaim aktif yang nilainya berbeda dari nilai akhir jasa (sebelum koreksi)
SELECT f."FeeNumber", f."FinalAmount", i."Amount" AS "NilaiKlaim", i."InputNumber"
FROM public."PrlPayrollVariableInput" i
JOIN public."MdfServiceFee" f ON f."Id" = i."SourceId"
WHERE NOT i."IsDelete" AND i."SourceType" = 'MdfServiceFee'
  AND i."InputStatus" NOT IN ('Cancelled','Rejected') AND i."Amount" <> f."FinalAmount";

-- 4) Jasa Approved tanpa jalur bayar (harus 0 sebelum saklar dinyalakan)
SELECT COUNT(*) FROM public."MdfServiceFee"
WHERE NOT "IsDelete" AND "Status" = 'Approved' AND "PaymentRoute" IS NULL;

-- 5) Jasa ditahan per penyebab
SELECT "PaymentRouteCause", COUNT(*) FROM public."MdfServiceFee"
WHERE NOT "IsDelete" AND "Status" = 'Approved' AND "PaymentRoute" = 'HELD'
GROUP BY "PaymentRouteCause" ORDER BY 2 DESC;

-- 6) Periode Payroll dengan tahun fiskal tidak wajar
SELECT "PayrollPeriodCode","FiscalYear","StartDate","EndDate","PayrollPeriodStatus"
FROM public."MstPayrollPeriod"
WHERE NOT "IsDelete" AND "IsActive" AND ("FiscalYear" < 2020
   OR "FiscalYear" < EXTRACT(YEAR FROM "StartDate") - 1 OR "FiscalYear" > EXTRACT(YEAR FROM "EndDate") + 1);
```

## Pemeriksaan yang dijalankan

- UI GATE: reuse `DataTable`, `StatusBadge`, `InformationAlert`, `BaseButton`, `PayrollSection`/`PayrollInfoGrid`; tanpa komponen dasar baru; tanpa warna literal, `!important`, atau elemen mentah. css-check: "OK — 4 berkas diperiksa, 0 temuan". ESLint 9 berkas: exit 0 (satu peringatan `set-state-in-effect` pada hook baru, pola yang sama dengan hook intake yang sudah ada).
- AUTOMATED TEST (FE): `payroll-medical-fee-phase7.test.mjs` + `payroll-medical-fee-path.test.mjs` = 22 lulus / 0 gagal. Suite `payroll-*.test.mjs` penuh: 788 tes, 716 lulus, 72 gagal; tidak ada yang menyangkut berkas/kontrak jasa medis (kegagalan berada di tes baca-source modul tunjangan, kategori komponen, PPh, dan tata letak Payroll Run yang sudah ada); pembanding sebelum-sesudah tidak dijalankan.
- AUTOMATED TEST (BE): `PayrollMedicalFeePhase7Tests` (18 fakta + 3 teori dengan 24 baris data: kelayakan HELD per penyebab, carry-forward, tahap pelacakan, penyembunyian nominal, blokir selisih, kesiapan, regresi periode, saklar mati) dan asersi `GetReadiness` di `MedicalFeeDownstreamPermissionTests` — **NOT RUN, BE NOT BUILT**.
- MANUAL TEST: NOT RUN.
- VISUAL CHECK: NOT RUN (layar belum dilihat di browser).

## Yang tidak dibuktikan

- Dua run yang berebut jasa yang sama secara serentak dan keunikan indeks (hanya PostgreSQL; SQLite melepas indeks tersaring).
- Pemeriksaan indeks lewat `pg_indexes` (di SQLite berstatus UNKNOWN).
- Kinerja `GetCandidatesAsync` pada volume besar (memuat semua jasa Approved/HandedOff lalu menyaring di memori — pola lama, kini ditambah beberapa kueri).
