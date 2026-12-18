-- INT-SAFE (Fase 1) — audit indeks unik aktual. BACA-SAJA (hanya SELECT). Saya tidak menjalankannya; jalankan di DB yang sama
-- dengan INT-DISC-001 lalu tempel hasilnya utuh (kolom indexdef jangan dipotong).

-- S1. Teks lengkap indeks yang dipertanyakan (ekor filter UX_PrlPayrollVariableInput_MedicalFeeClaim dan keunikan handoff).
SELECT schemaname, tablename, indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND indexname IN (
    'UX_PrlPayrollVariableInput_MedicalFeeClaim',
    'UX_PrlPayrollVariableInput_MedicalFeeCorrection',
    'IX_MdfFinanceHandoff_PeriodCode_PayeeType',
    'UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId',
    'UX_MdfServiceFeeAdjustment_RequestedBy_IdempotencyKey')
ORDER BY indexname;

-- S2. Semua indeks unik pada tiga tabel jalur bayar (cek tidak ada drift DB vs source).
SELECT tablename, indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND tablename IN ('MdfFinanceHandoff', 'FinMedicalServicePayable', 'PrlPayrollVariableInput', 'FinPayableAdjustment')
  AND indexdef ILIKE '%UNIQUE%'
ORDER BY tablename, indexname;

-- S3. Bila IX_MdfFinanceHandoff_PeriodCode_PayeeType unik: apakah ada periode+jenis penerima yang sudah punya >1 handoff aktif
-- (jika unik, hasil harus 0 baris; jika non-unik dan ada baris, itu data ganda yang perlu dibahas).
SELECT "PeriodCode", "PayeeType", COUNT(*) AS jumlah
FROM public."MdfFinanceHandoff"
WHERE "IsDelete" = false
GROUP BY "PeriodCode", "PayeeType"
HAVING COUNT(*) > 1;
