# Fase 6 — HR: rute pembayaran dan kelayakan (HR-BE-01..04, HR-FE-01..02)

Tanggal: 18 Des 2026. Permintaan pemilik: "fase 6". Semua perubahan **di source saja**: BE **NOT BUILT**, tes BE **NOT RUN**, tanpa migration, tanpa eksekusi SQL oleh saya. Layar **belum dilihat di peramban**.

Gerbang rencana: *tidak ada intake AP untuk pegawai yang hanya kurang kelayakan payroll tanpa keputusan pemilik.* Tiga keputusan pemilik diambil lewat pertanyaan terpisah (semua pilihan yang direkomendasikan):

1. **Kategori RS / Luar RS** diturunkan dari data HR yang ada: `MstDoctor.WorkerSourceId → MstWorkerSource.IsExternal`. Tanpa kolom baru dan tanpa riwayat (dibaca **saat ini**).
2. **Aturan jalur:** pegawai **aktif** bertipe tanpa payroll → **HELD**. Finance AP otomatis **hanya** bila kategori Luar RS **dan** ada `MdfSharingAgreement` Active yang mencakup akhir periode dengan kontrak sumber belum berakhir; selain itu HELD dengan penyebab dan pemilik tindakan.
3. **Jalan keluar HELD:** penilaian ulang idempoten (HELD → PAYROLL otomatis saat profil payroll aktif) **dan** aksi manual "Putuskan Jalur" ke Finance AP (alasan wajib, izin tersendiri, jejak pemutus). Tidak menyentuh hasil jasa yang sudah punya penyerahan Finance atau klaim Payroll.

## 1. Status per task

| Task | Status | Isi |
|---|---|---|
| HR-BE-01 klasifikasi RS/Luar RS terpisah dari jalur | 🟡 source | Kolom baru `MdfServiceFee.AdministrativeDoctorCategory` (HOSPITAL / EXTERNAL / UNCLASSIFIED / NOT_APPLICABLE), `PaymentRouteCause` (penyebab terstruktur), `PaymentRouteDecidedBy`. Resolver menyimpan kategori **terpisah** dari jalur. `EmploymentStatusIdAtPeriodEnd`/`EmploymentTypeIdAtPeriodEnd` sudah ada; `payrollEligibleAtPeriodEnd` dihitung resolver dan dipakai keputusan, **tidak** disimpan sebagai kolom (tipe kepegawaian per akhir periode sudah tersimpan, kelayakannya ditentukan master tipe). |
| HR-BE-02 validasi konflik identitas | 🟡 source, sebagian | Dihitung per penerima: tidak ditemukan → `PERSON_NOT_FOUND`; profil tenaga kerja kosong → `IDENTITY_INCOMPLETE`; status/tipe tidak ada di master → `STATUS_MISSING`/`TYPE_MISSING`; lebih dari satu baris dokter/pegawai **aktif** untuk satu profil → `IDENTITY_CONFLICT`. Semuanya HELD. **Catatan:** `MstDoctor.WorkforceProfileId` sudah dijaga **indeks unik**, jadi duplikat dokter tidak mungkin terjadi selama indeks itu ada; pemeriksaan duplikat adalah pertahanan berlapis dan **tidak dapat diuji di basis uji**. Konflik **lintas jenis** (satu profil sekaligus dokter dan pegawai berstatus/tipe berbeda) **belum** diperiksa. "Perubahan setelah periode ditutup": hasil jasa Approved menyimpan salinan jalur; perubahan HR sesudahnya hanya terlihat sebagai `HasChangedSinceDetermined` di layar kesiapan dan **tidak** mengubah jalur tanpa Nilai Ulang. |
| HR-BE-03 fail-closed | 🟡 source | Identitas tidak lengkap → HELD; tipe tanpa payroll **tidak otomatis** dokter luar: hanya `EXTERNAL_DOCTOR_VALIDATED` (kategori Luar RS + kesepakatan Active mencakup akhir periode + kontrak belum berakhir) yang menuju Finance AP. Dokter RS bertipe tanpa payroll → `HOSPITAL_NON_PAYROLL_TYPE`; sumber tenaga kerja kosong → `CATEGORY_UNCLASSIFIED`; Luar RS tanpa kontrak berlaku → `EXTERNAL_CONTRACT_INVALID`; bukan dokter → `NON_PAYROLL_UNVALIDATED`. Status **tidak aktif** tetap Finance AP (`NOT_EMPLOYEE`, tidak berubah dari sebelumnya). |
| HR-BE-04 reroute aman terhadap AP | 🟡 source | `MedicalFeeHeldRouteService.ReassessAsync`: idempoten, hanya HELD → PAYROLL atau penyegaran penyebab; **tidak pernah** ke Finance AP (hanya mengusulkan, `SUGGEST_FINANCE_AP`). Hasil jasa dengan penyerahan Finance aktif (Created/Acknowledged/Failed) atau klaim Payroll aktif (bukan Cancelled/Rejected) **dilewati**. `employee-reroute` yang sudah ada **melewati** hasil jasa berpenyebab `OWNER_DECISION` (keputusan manual tidak dinilai ulang). `DecideFinanceApAsync`: transaksi Serializable + kunci penasihat `FIN_MSP_INTAKE_<id>` yang sama dengan intake utang dan penarikan penyerahan; menghidupkan lagi penyerahan **Withdrawn** (HandoffKey tetap, indeks unik `ServiceFeeId` hanya memberi satu baris) atau membuat baru; hasil jasa → HandedOff. |
| HR-FE-01 kesiapan per penerima | 🟡 source | Tombol "Jasa Ditahan" di halaman Penyerahan Jasa Medis ke Finance membuka modal: penyebab, pemilik tindakan, rujukan HR (nama status/tipe kepegawaian, kategori), langkah berikutnya, filter penyebab/cari, Periksa Dulu → Terapkan Penilaian Ulang (hanya `Manage`), Putuskan Jalur dengan alasan 10–250 karakter (hanya `DecideHeldRoute`). |
| HR-FE-02 masking & tampilan lintas peran minimal | 🟡 source | Layar dan respons API **tidak memuat** NIP, nomor identitas, atau identitas pajak (dikunci tes bentuk DTO dan tes sumber FE). Nama penerima tampil hanya untuk pemegang `MedicalFeeHandoff:View`; nominal **tidak** ditampilkan di layar ini. Peran terbatas (hanya data sendiri) tidak mendapat layar ini. Pemisahan wewenang: `View` (lihat), `Manage` (Nilai Ulang), `DecideHeldRoute` (putuskan) — izin ketiga harus diberikan lewat Akses Role. |

Tambahan: `GET service-fees/{id}/payment-trace` kini memuat `paymentRouteCause`; modal Jejak Pembayaran memakai penyebab terstruktur (bila ada) untuk petunjuk HELD, dan tetap membaca teks alasan untuk data lama.

## 2. Perilaku yang BERUBAH (baca sebelum rilis)

- Pegawai **aktif** bertipe tanpa payroll yang dulu otomatis ke **Finance AP** kini **HELD** (kecuali dokter Luar RS valid). Ini disengaja (keputusan 2) tetapi mengubah hasil persetujuan periode berikutnya. Hasil jasa **yang sudah disetujui sebelumnya tidak diubah.**
- Hasil jasa HELD **lama** punya `PaymentRouteCause = NULL`. Layar menampilkan "Penyebab belum tercatat"; tombol Nilai Ulang mengisi penyebabnya. Tidak ada backfill otomatis.
- `employee-reroute` (alihkan jasa pegawai ke Payroll) memakai resolver baru, sehingga penyerahan Created/Failed milik pegawai aktif bertipe tanpa payroll akan **ditarik menjadi HELD** (bukan lagi dibiarkan di Finance), kecuali penyebabnya `OWNER_DECISION`. Jalankan `dryRun` dulu.
- Dokter RS bertipe tanpa payroll **tidak lagi** otomatis dibayar Finance. Bila itu memang praktik RS, pemilik harus memutuskan per jasa (Putuskan Jalur) atau mengubah tipe/sumber tenaga kerja di HR.

## 3. DDL (jalankan oleh pemilik SEBELUM BE berjalan; aman diulang)

```sql
ALTER TABLE public."MdfServiceFee"
  ADD COLUMN IF NOT EXISTS "PaymentRouteCause" varchar(40) NULL,
  ADD COLUMN IF NOT EXISTS "AdministrativeDoctorCategory" varchar(20) NULL,
  ADD COLUMN IF NOT EXISTS "PaymentRouteDecidedBy" uuid NULL;

ALTER TABLE public."MdfServiceFee" DROP CONSTRAINT IF EXISTS "CK_MdfServiceFee_DoctorCategory";
ALTER TABLE public."MdfServiceFee"
  ADD CONSTRAINT "CK_MdfServiceFee_DoctorCategory"
  CHECK ("AdministrativeDoctorCategory" IS NULL
      OR "AdministrativeDoctorCategory" IN ('HOSPITAL','EXTERNAL','UNCLASSIFIED','NOT_APPLICABLE'));
```

Tanpa DDL ini, setiap kueri `MdfServiceFee` gagal (kolom tidak ada). Tidak ada migration yang saya buat; bila pemilik memilih migration EF, sumbernya ada di `MdfServiceFee.cs` dan `MdfServiceFeeConfiguration.cs`.

**Izin baru:** `MedicalFeeHandoff : DecideHeldRoute`. Jalankan sinkronisasi izin modul, lalu berikan ke peran yang berhak (Akses Role). Tanpa itu, tombol Putuskan Jalur tidak tampil (diharapkan).

## 4. Audit data (baca-saja, aman diulang)

```sql
-- 4.1 Dokter aktif tanpa sumber tenaga kerja (akan jadi CATEGORY_UNCLASSIFIED bila tipenya tanpa payroll)
SELECT d."Id", d."DoctorCode", d."EmploymentTypeId"
FROM public."MstDoctor" d
WHERE NOT d."IsDelete" AND d."IsActive" AND d."WorkerSourceId" IS NULL;

-- 4.2 Dokter/pegawai aktif dengan profil ganda (diharapkan 0 baris selama indeks unik MstDoctor ada)
SELECT "WorkforceProfileId", COUNT(*) FROM public."MstDoctor"
WHERE NOT "IsDelete" AND "IsActive" GROUP BY 1 HAVING COUNT(*) > 1;
SELECT "WorkforceProfileId", COUNT(*) FROM public."MstEmployee"
WHERE NOT "IsDelete" AND "IsActive" GROUP BY 1 HAVING COUNT(*) > 1;

-- 4.3 Profil yang aktif sebagai dokter DAN pegawai (konflik lintas jenis; belum diperiksa kode)
SELECT d."WorkforceProfileId"
FROM public."MstDoctor" d JOIN public."MstEmployee" e ON e."WorkforceProfileId" = d."WorkforceProfileId"
WHERE NOT d."IsDelete" AND d."IsActive" AND NOT e."IsDelete" AND e."IsActive";

-- 4.4 Hasil jasa HELD menurut penyebab (NULL = dibuat sebelum Fase 6)
SELECT "PaymentRouteCause", COUNT(*) FROM public."MdfServiceFee"
WHERE NOT "IsDelete" AND "Status" = 'Approved' AND "PaymentRoute" = 'HELD' GROUP BY 1 ORDER BY 2 DESC;

-- 4.5 Dokter bertipe tanpa payroll yang akan HELD: sumber Luar RS tetapi tanpa kesepakatan Active
SELECT d."Id", d."DoctorCode"
FROM public."MstDoctor" d
JOIN public."MstWorkerSource" s ON s."Id" = d."WorkerSourceId" AND s."IsExternal"
JOIN public."MstEmploymentType" t ON t."Id" = d."EmploymentTypeId" AND NOT t."IsPayrollEligible"
WHERE NOT d."IsDelete" AND d."IsActive"
  AND NOT EXISTS (SELECT 1 FROM public."MdfSharingAgreement" a
                  WHERE NOT a."IsDelete" AND a."Status" = 'Active'
                    AND a."PayeeType" = 'Doctor' AND a."PayeeReferenceId" = d."Id");
```

Jalur UI untuk melengkapi data: **HR > Dokter** (Sumber Tenaga Kerja, tipe/status kepegawaian), **HR > Kontrak Kerja** + **Medical Fee > Kesepakatan Bagi Hasil** (kontrak berlaku), **Payroll > Detail Profil Penggajian** (aktifkan profil).

## 5. Perubahan source

BE: `MdfServiceFee.cs` (+`MdfRouteCauses`, `MdfDoctorCategories`, 3 kolom), `MdfServiceFeeConfiguration.cs`, `MedicalFeePaymentRouteResolver.cs` (ditulis ulang `Decide`), `MedicalFeeHandoffService.cs` (lewati `OWNER_DECISION`), baru `MedicalFeeHeldRouteService.cs` + `MedicalFeeHeldRouteDtos.cs`, 3 endpoint di `MedicalFeeHandoffsController.cs` (`GET held-routes`, `POST held-routes/reassess`, `POST held-routes/{id}/decision`), `MedicalFeePaymentTraceDtos.cs` + `MedicalFeePaymentTraceReader.cs` (`paymentRouteCause`), DI di `Program.cs`. Tes: baru `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeePhase6Tests.cs` (matriks resolver, penilaian ulang, keputusan manual, daftar kesiapan); `MedicalFeePermissionMatrixTests` (85 → 88 endpoint + 3 asersi aksi izin).

FE: baru `held-route-constants.js`, `held-route-utils.js`, `held-route-service.js`, `use-held-route-readiness.js`, `medical-fee-held-route-modal.jsx`, `tests/unit/medical-fee-held-route.test.mjs`. Diubah (penambahan): `medical-fee-handoff-list-view.jsx` (tombol + modal), `medical-fee-trace-utils.js` (`getHeldGuidance(reason, cause)`, `paymentRouteCause`), `medical-fee-payment-trace-modal.jsx` (1 argumen). Tidak menyentuh `use-medical-fee-period-workspace.jsx` dan `fee-period-utils.jsx`. Tanpa CSS baru (memakai `medical-fee-trace.module.css`).

## 6. Verifikasi

- BUILD: **NOT RUN** (BE). Risiko kompilasi yang perlu dicek saat build: `HrPerson` dengan ekspresi `with`, `a.SourceContractHistory.EndDate` bertipe `DateTime?`, `MstEmployee.IsActive`, `PagedResult<T>.Items`.
- AUTOMATED TEST (BE): **NOT RUN** — `MedicalFeePhase6Tests`, `MedicalFeePermissionMatrixTests`. Penguncian lewat advisory lock hanya berlaku di PostgreSQL; tes SQLite melewatinya, jadi kebersamaan keputusan vs intake Finance **belum diuji** (butuh tes PostgreSQL).
- AUTOMATED TEST (FE): `medical-fee-held-route.test.mjs` dijalankan bersama 10 berkas `medical-fee-*.test.mjs` dan `billing-price-basis.test.mjs`: **193 lulus, 0 gagal**.
- LINT: ESLint pada 9 berkas FE tersentuh = 0 temuan. `check-css-usage` pada modal baru: OK, 0 temuan.
- UI GATE: REUSE `BaseButton`, `ConfirmModal`, `DataTable`, `FilterSelect`, `InformationAlert`, `Pagination`, `StatusBadge`, `BaseTextAreaField`, modul CSS jejak; tanpa komponen dasar baru, tanpa warna/!important/elemen mentah.
- MANUAL TEST / VISUAL CHECK: **NOT RUN** — layar belum dilihat di peramban; status paling tinggi 🟡.

## 7. Batas dan hal terbuka

- Kategori RS/Luar RS dibaca dari HR **saat ini** (tidak ada riwayat sumber tenaga kerja); dokter yang berpindah sumber tampil dengan kategori terbaru.
- Konflik lintas jenis dokter/pegawai (4.3) belum menahan jalur; bila ingin fail-closed, butuh keputusan pemilik (dapat membuat dokter-pegawai ganda ikut tertahan).
- DEC-17 (SLA antrean pemilik, eskalasi, notifikasi) **belum** dibangun: layar hanya menampilkan pemilik tindakan; tidak ada jam SLA atau pengingat.
- Pemetaan "pemilik tindakan" (HR / Payroll / HR + Finance) adalah usulan saya per penyebab; perlu dikonfirmasi pemilik proses.
- Keputusan manual belum punya alur pembatalan (kembali ke HELD); setelah penyerahan dibuat, penanganannya lewat alur penyerahan yang ada.
