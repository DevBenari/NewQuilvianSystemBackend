# Laporan Perubahan Backend — `BE-FIN-151`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-151` |
| Judul | Saldo utang jasa medis yang dikirim ke Accounting adalah posisi per tanggal dari buku mutasi |
| Slice | `MVP-J3` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-288`; `FIN-DES-091`, `FIN-DES-145`; `FIN-DEC-122`; integrasi X; `FIN-VAL-181` |
| Contract version | Integrasi X (Revisi 24) — "saldo `UTANG-JASA-MEDIS` dari mutasi" |
| Dependency | `BE-FIN-150` 🟡 (penulis mutasi `PENGAKUAN` ada di source, belum di-build) |
| Klasifikasi | `MEDIUM` — dua berkas service diubah, tanpa endpoint, DTO, atau skema baru. Kalkulator posisi juga dipakai endpoint posisi subledger yang sudah ada |
| Task mode | `BACKEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`..`150` dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–2 terpenuhi menurut review. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). **Belum:** pembandingan angka pada data uji (butuh `BE-FIN-149` diterapkan dan intake `BE-FIN-150` dijalankan) |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `AccountingIntegration` |
| Pemilik dan prefix | `Fin`, `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 14) |
| Keberlakuan | `TOUCHED LEGACY` — `FinanceSubledgerSnapshotService`, `FinanceSubledgerBalanceCalculator` |
| QBE yang berlaku | `QBE-MOD-001`; tidak ada endpoint, entity, atau migration |
| Hak akses | Tidak ada endpoint yang dibuat atau diubah |
| Wewenang | Source: dipakai. Migration, database, deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

Setiap akhir bulan Finance mengirim **saldo subledger** ke Accounting (kejadian `SALDO-SUBLEDGER`, satu per akun
control). Accounting mencocokkannya dengan saldo akun kontrol di buku besar. Sampai task ini, kelompok "Utang Jasa
Medis" selalu dikirim **Rp 0**, karena belum ada buku mutasinya (`FIN-DEC-122`). Kini angkanya adalah posisi utang jasa
medis per akhir periode, dihitung dari buku mutasi yang ditulis intake (`BE-FIN-150`) dan nantinya pembayaran (`BE-FIN-154`).

**Contoh** (`JM-UAT-01`/`04`, tanggal kewajiban mengikuti keputusan pemilik 4 Desember 2026):

| Mutasi | Tanggal bisnis | Penerima | Saldo sebelum → sesudah |
| --- | --- | --- | --- |
| `PENGAKUAN` dr. Budi | 31 Juli 2027 | `DOCTOR` | 0 → 20.000.000 |
| `PENGAKUAN` dr. Andi | 31 Juli 2027 | `DOCTOR` | 0 → 8.000.000 |
| `PEMBAYARAN-DOKUMEN` dr. Budi (`BE-FIN-154`) | 5 Agustus 2027 | `DOCTOR` | 20.000.000 → 8.000.000 |

| Snapshot | Akun tanpa segmen | Segmen `DOCTOR` | Segmen `NURSE` | Segmen `OTHER_PRACTITIONER` |
| --- | --- | --- | --- | --- |
| Periode 2027-07 (per 31 Juli) | 28.000.000 | 28.000.000 | 0 | 0 |
| Periode 2027-08 (per 31 Agustus) | 16.000.000 | 16.000.000 | 0 | 0 |
| Periode sebelum ada utang | 0 | 0 | 0 | 0 |

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerSnapshotService.cs` | Diperbarui (+16/−3) | Cabang `UTANG-JASA-MEDIS` membaca kelompok dari kalkulator; pemetaan tanpa segmen memakai posisi kelompok, pemetaan bersegmen memakai posisi per jenis penerima (pola Piutang) |
| `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerBalanceCalculator.cs` | Diperbarui (+36/−9) | Kelompok `UTANG-JASA-MEDIS` dihitung dari `FinMedicalServicePayableMovement` bertanggal ≤ tanggal posisi, per jenis penerima |

## 3. Cara hitung

| Butir | Isi |
| --- | --- |
| Sumber | `FinMedicalServicePayableMovement` (`IsDelete = false`, `BusinessDate ≤ tanggal posisi`). `OutstandingAmount` utang tidak dibaca (invariant kalkulator) |
| Saldo awal | 0 — saldo awal cutover kelompok ini wajib nol (`FIN-VAL-181`), rinciannya datang dari migrasi item |
| Perubahan per mutasi | `BalanceAfter − BalanceBefore`. Mutasi jasa medis menyimpan `Amount` selalu positif dan arahnya dari jenis mutasi; `PENYESUAIAN` bisa menambah atau mengurangi. Selisih saldo dijamin sama dengan ±`Amount` oleh `CK_FinMedicalServicePayableMovement_Balance` |
| Segmen | Dikelompokkan menurut `FinMedicalServicePayable.PayeeType` (`DOCTOR`, `NURSE`, `OTHER_PRACTITIONER`) — sama dengan daftar segmen sah pemetaan akun control |
| `TotalIn` / `TotalOut` | Jumlah kenaikan / penurunan utang (sebelumnya 0). Utang supplier tetap mengisi 0 untuk kedua kolom ini; tidak diubah |
| Efisiensi | Satu query agregat `GROUP BY PayeeType` di SQL lewat index `IX_FinMedicalServicePayableMovement_BusinessDate`; tidak memuat baris mutasi ke memori |
| Penerbitan | Tetap jalur yang ada: nilai sama dengan versi terakhir → tidak terbit versi baru; berubah → versi baru (`FIN-DEC-114`) |

## 4. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Kelompok `UTANG-JASA-MEDIS` dari mutasi per tanggal | Terpenuhi menurut review | Bagian 3; snapshot memanggil `CalculatePositionAsync(periodEndDate)` |
| (2) Saldo nol saat belum ada utang (perilaku lama terjaga) | Terpenuhi menurut review | Tanpa mutasi, agregat kosong → kelompok dan ketiga segmen bernilai 0,00; nilai sama dengan versi terakhir → tidak terbit versi baru |

## 5. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| Review diff dan scope | 2 berkas (+52/−12); tanpa endpoint, DTO, entity, migration |
| Tempat lain yang masih menulis nol tetap untuk kelompok ini | Tidak ada (grep `FIN-DEC-122`/`MedicalServicePayables`) |
| Pemakai kalkulator | `FinanceSubledgerSnapshotService` dan endpoint posisi di `FinanceAccountingEventsController` (baris 132) — keduanya kini menampilkan posisi utang jasa medis yang sama |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| Pembandingan angka data uji | **NOT RUN** — butuh build, `BE-FIN-149` diterapkan, dan intake `BE-FIN-150` |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji pemilik:** jalankan intake (`JM-UAT-01`), panggil endpoint posisi subledger per akhir periode jasa, lalu
bandingkan kelompok "Utang Jasa Medis" dengan kueri baca-saja berikut. Angka keduanya harus sama.

```sql
SELECT p."PayeeType", SUM(m."BalanceAfter" - m."BalanceBefore") AS posisi
FROM public."FinMedicalServicePayableMovement" m
JOIN public."FinMedicalServicePayable" p ON p."Id" = m."MedicalServicePayableId"
WHERE m."IsDelete" = false AND m."BusinessDate" <= DATE '2027-07-31'
GROUP BY p."PayeeType";
```

## 6. Risiko

| Risiko | Penjelasan | Pemilik |
| --- | --- | --- |
| Pengakuan terlambat mengubah posisi bulan lalu | Dengan tanggal kewajiban = akhir periode jasa, utang Juli yang baru diterima 5 Agustus mengubah posisi per 31 Juli. Snapshot Juli yang sudah terkirim perlu dibuat ulang (jalur pernyataan ulang `FIN-DEC-114` menerbitkan versi baru). Bila periode Juli di Accounting sudah tertutup, berlaku prosedur penyesuaian Accounting | Finance + Accounting |
| Selisih subledger vs buku besar | Jurnal pengakuan untuk periode tertutup dipindah Accounting ke periode terbuka berikutnya, sementara subledger memuatnya di periode jasa | Accounting (rekonsiliasi akun kontrol) |
| Pemetaan akun control | Bila kelompok ini dipetakan bersegmen, ketiga segmen wajib dipetakan (gagal tertutup sudah ada, `FIN-VAL-178`) | Admin Finance |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Delta terhadap kartu | Kartu menyebut hanya `FinanceSubledgerSnapshotService.cs`. Kalkulator ikut diubah karena snapshot mengambil angka "murni dari `FinanceSubledgerBalanceCalculator`"; menghitung di snapshot saja akan membuat endpoint posisi dan snapshot berbeda |
| Migration / database | Tidak ada |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik, tabel gelombang, tabel task, register, traceability `FR-FIN-288` |
| Langkah berikutnya | Pemilik: build, terapkan `BE-FIN-149`, jalankan intake, lalu bandingkan angka (bagian 5). Task berikutnya: `BE-FIN-152`/`153` (gelombang 2, `MVP-J4`) dan `FE-FIN-108` |
