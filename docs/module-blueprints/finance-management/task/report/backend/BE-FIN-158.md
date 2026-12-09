# Laporan Perubahan Backend — `BE-FIN-158`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-158` |
| Judul | Skema database memuat tabel register setoran pajak |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FR-FIN-295`; `FIN-DES-151`; `A-FIN-PJK-08`; DoD Revisi 25 butir 2; `Y.T17` |
| Contract version | `data/data-dictionary.md` bagian Y.1; `02-backend-architecture.md` bagian Y.6 (Blueprint Revisi 25, **approved** Yasmin 9 Desember 2026) |
| Dependency | `BE-FIN-157` 🟡 (model ada, belum di-build); `{WEWENANG-MIGRATION}` — **pembuatan berkas** diberikan, **penerapan** belum |
| Klasifikasi | `MEDIUM` — satu migration aditif (1 tabel baru), snapshot ±7 MB, Designer ditulis manual |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `0fd66f63` (working tree memuat `BE-FIN-157` dan dokumen Revisi 25/REV-26 yang belum di-commit) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ — berkas migration, Designer, dan snapshot selesai; kriteria 1–3 terpenuhi menurut review dan pemeriksaan silang; checker QBE Strict **PASS**; `dotnet build` **PASS** dan migration **diterapkan** oleh pemilik (9 Desember 2026), memenuhi kriteria 4 dan DoD kartu. Di luar kolom Verifikasi kartu dan **belum** dijalankan: uji mundur `Y.T17` dan migration `Probe` kosong (langkah 5–6) |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Tax` |
| Pemilik dan prefix | `Fin`, "Corporate / Finance — FinanceManagement / Tax / Pajak", `ACTIVE` (registry backend baris 23, ditambahkan `BE-FIN-157`) |
| Keberlakuan | `NEW CODE` (migration baru); `TOUCHED LEGACY` pada `ApplicationDbContextModelSnapshot.cs` (sisipan saja) |
| QBE yang berlaku | `QBE-NAM-001`/`002` (tabel dan constraint berprefiks `Fin`), `QBE-CFG-001` (snapshot = konfigurasi), `QBE-CODE-004` (unique `DepositNumber`). `QBE-DB-001`/`002` tidak berlaku (bukan rename) |
| Hak akses | Tidak ada endpoint |
| Wewenang membuat migration | **Dipakai.** Dasarnya: perintah pemilik "lanjut build-module-backend untuk BE-FIN-158 tanpa build dotnet automatis" (task ini hanya berisi pembuatan migration), ditambah preferensi pemilik di `AGENTS.md` baris 167 (berkas migration, Designer, dan snapshot disertakan; pemilik menjalankan `dotnet ef database update` sendiri). Preseden: `BE-FIN-149` |
| Wewenang menjalankan migration | **Tidak dipakai.** Tidak ada perintah ke database mana pun |
| Hasil | Checker QBE Strict: `PASS`, 3 berkas dievaluasi, 0 temuan |

## 1. Proses bisnis

Register setoran pajak (`BE-FIN-157`) baru berupa model di kode. Task ini menyiapkan perubahan database-nya: satu tabel
`FinTaxDeposit` yang kosong. Setelah pemilik menerapkannya, layanan pencatatan `BE-FIN-159` dapat dijalankan tanpa galat
503. Contoh baris yang kelak tersimpan: `SPJ…0001`, PPh 21 masa Juli 2027, setor 10 Agustus 2027, NTPN `0A1B2C3D4E5F6G7H`,
Rp 15.000.000.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Migrations/20261209090000_AddFinTaxDeposit.cs` | Baru | `Up`: `CreateTable FinTaxDeposit` (23 kolom, PK, 5 check, 2 FK `Restrict`) + 5 `CreateIndex`; `Down`: `DropTable` |
| `Migrations/20261209090000_AddFinTaxDeposit.Designer.cs` | Baru | `[Migration("20261209090000_AddFinTaxDeposit")]` + `BuildTargetModel` = isi `BuildModel` snapshot baru (identik, perbandingan string penuh) |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | Diperbarui | +141 baris, 0 dihapus, di dua tempat: blok entity (+122, sesudah `FinReceivableWriteOffProposalItem`, sebelum `HrdAttendance`) dan blok relasi (+19, posisi yang sama pada putaran relasi) |

`Migrations/MigrationMetadata.g.cs` tidak diubah (preseden `BE-FIN-149`).

**Cara pembuatan.** Berkas ditulis manual, bukan oleh `dotnet ef migrations add`, karena build dilarang pada task ini.
Timestamp bulat `20261209090000` mengikuti preseden migration tulis-tangan Finance dan lebih baru dari migration terakhir
(`20261208082920_AddProfitPercentageToMstTariff`).

**Dasar snapshot.** Designer migration terakhir **tidak** identik dengan snapshot: snapshot memuat 24 blok Accounting
tambahan (`AccAccountGroupLock*`, `AccCostAllocation*`, `AccRevenueAccountMapping`, `AccJournalApprovalRound`/`Rule`, dan
perubahan `AccJournal`/`AccJournalApproval`) dari merge `QuilvianIntegrationBackend` → `Yasmina` (`680acc36`, 9 Desember 2026).
Setiap blok itu punya migration di folder (`20261203022621_AddAccountGroupLock`, `20261203075314_AddCostAllocation`,
`20261207080958_AddJournalApprovalLevels`), tidak ada blok Finance yang berbeda, dan tidak ada blok yang hanya ada di
Designer. Jadi snapshot adalah gabungan sah dari semua migration dan dipakai sebagai dasar.

## 3. Pencocokan

| Pemeriksaan | Hasil | Cara |
| --- | --- | --- |
| Kolom migration = properti snapshot (nama, tipe kolom, null) | `PASS` — 23 = 23 | Skrip pembanding |
| Check migration = snapshot = konfigurasi (nama dan teks SQL) | `PASS` — 5 check | Skrip pembanding |
| Index migration = snapshot = konfigurasi (nama) | `PASS` — `IX_FinTaxDeposit_DepositDate`, `UX_FinTaxDeposit_Number`, `IX_FinTaxDeposit_SourceBankAccountId`, `IX_FinTaxDeposit_Period`, `UX_FinTaxDeposit_ActiveNtpn` | Skrip pembanding |
| Filter unique parsial sama di tiga tempat dan sama dengan kamus data Y.1 | `PASS` — `"IsCancel" = false AND "IsDelete" = false` | Skrip pembanding |
| `BuildTargetModel` Designer = `BuildModel` snapshot baru | `PASS` (identik, 7.000.514 karakter) | Perbandingan string penuh |
| Diff snapshot hanya sisipan blok `FinTaxDeposit` | `PASS` — 2 hunk, +141/−0 | `git diff -U0` |
| Urutan isi snapshot mengikuti cara EF | `PASS` menurut review — properti urut abjad ordinal (Id di depan); index urut jumlah kolom lalu nama (dibuktikan pada blok `FinCrossEntry`); check urut nama; FK dan navigasi urut nama; blok disisipkan menurut urutan nama tipe pada putaran entity dan putaran relasi | Pembandingan dengan blok hasil EF |
| FK | `FK_FinTaxDeposit_MstBankAccount_SourceBankAccountId` (51 karakter) dan `FK_FinTaxDeposit_MstLegalEntity_LegalEntityId` (45), keduanya `Restrict`, tabel induk `public.MstBankAccount` dan `public.MstLegalEntity` | Review |
| Panjang nama | Semua nama ≤ 63 karakter (batas PostgreSQL); tidak ada yang bentrok dengan nama di snapshot | Review |

## 4. Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| Index kelima `IX_FinTaxDeposit_SourceBankAccountId` | Sudah dicatat di `BE-FIN-157` bagian 4; konvensi EF untuk FK |
| Anomali urutan snapshot di luar task | Blok `AccJournalApprovalRule` berada di luar urutan abjad pada putaran entity dan relasi (sisa merge cabang Accounting). Tidak disentuh: tidak mengubah model, dan EF akan mengurutkan ulang saat migration berikutnya dibangkitkan dengan `dotnet ef` |

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Satu migration menambah tabel beserta empat index dan seluruh check Y.1; tidak menyentuh tabel lama | Terpenuhi menurut review | Bagian 2 dan 3; `Up` hanya `CreateTable` + `CreateIndex` pada `FinTaxDeposit` |
| (2) Unique parsial dengan filter sama dengan kamus data | Terpenuhi | Bagian 3 |
| (3) `Down` menghapus tabel tanpa menyentuh tabel lain | Terpenuhi pada source | `Down` = satu `DropTable`. Bukti runtime `Y.T17` **NOT RUN** |
| (4) Diterapkan ke database uji oleh pemilik sebelum build `BE-FIN-159` dijalankan | Terpenuhi | Dilaporkan pemilik 9 Desember 2026: "migration sudah saya terapkan" (Yasmin). Belum ada kode `BE-FIN-159`, jadi urutannya benar |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus (bagian Preflight) |
| Checker QBE resmi | **PASS** — `-Mode Strict -Path <migration, Designer, snapshot>` via `-Command`: "Files evaluated: 3", VIOLATION 0, REVIEW 0, INFO 0 |
| Review diff dan scope | 2 berkas baru, 1 berkas diperbarui (+141/−0), semuanya di `Migrations/`; tidak ada perubahan source lain |
| Line ending | Migration dan Designer CRLF; Designer dan snapshot mempertahankan BOM UTF-8 seperti berkas sejenis |
| `dotnet build` | **PASS** — dilaporkan pemilik 9 Desember 2026; angka error/warning tidak disampaikan |
| `dotnet ef database update` | **PASS** — diterapkan pemilik 9 Desember 2026 (keluaran perintah tidak disampaikan) |
| `Y.T17` (mundur di database uji) | **NOT RUN** — opsional, tidak termasuk kolom Verifikasi kartu |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah pemilik (urut):**

1. `dotnet build` project aplikasi — membuktikan `BE-FIN-157` dan berkas migration ini terkompilasi.
2. `dotnet ef migrations list` — `20261209090000_AddFinTaxDeposit` muncul sebagai *Pending*.
3. `dotnet ef database update` pada database uji. Hasil yang diharapkan: `Applying migration '20261209090000_AddFinTaxDeposit'. Done.`
4. Pemeriksaan baca-saja:
   ```sql
   SELECT conname FROM pg_constraint WHERE conrelid = 'public."FinTaxDeposit"'::regclass ORDER BY conname;
   SELECT indexname, indexdef FROM pg_indexes WHERE schemaname = 'public' AND tablename = 'FinTaxDeposit' ORDER BY indexname;
   ```
   Diharapkan 8 constraint (PK, 5 check, 2 FK) dan 6 index (PK + 5).
5. Opsional `Y.T17`: `dotnet ef database update 20261208082920_AddProfitPercentageToMstTariff` di database uji → tabel
   `FinTaxDeposit` hilang, tabel lain utuh; lalu terapkan ulang.
6. `dotnet ef migrations add Probe` (lalu dibuang tanpa diterapkan) harus menghasilkan migration **kosong** untuk
   `FinTaxDeposit` — bukti snapshot tulisan manual cocok dengan model. Bila muncul operasi lain, catat; anomali urutan
   `AccJournalApprovalRule` hanya mengubah urutan teks, bukan operasi.

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| Build `BE-FIN-159` dijalankan ke database tanpa tabel | Endpoint register akan 503 | Terapkan migration ini lebih dulu (aturan rilis REV-26) |
| Snapshot ditulis manual | Selisih kecil dengan hasil EF akan muncul sebagai operasi tak terduga pada migration berikutnya | Langkah pemilik 6 |
| Beban kompilasi | Designer baru ±7 MB ikut dikompilasi (latar `OutOfMemoryException`, `MigrationMetadata.g.cs`) | Bila build berat, `tooling\migrations\Update-MigrationHistory.ps1` dapat mengarsipkan Designer lama |
| `Down` membuang setoran | Tabel dihapus beserta isinya | Mundur hanya sebelum go-live atau setelah data diekspor |
| `FIN-OQ-157` | Bila jawabannya mempersempit anti-ganda NTPN, index unik berubah | Bila migration belum diterapkan, ubah berkas ini; bila sudah, migration baru |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Interupsi | Skrip penyisip snapshot berhenti dua kali sebelum menulis (deteksi putaran snapshot); tidak ada berkas setengah jadi — diperiksa dengan `git status` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-26: YAML status, legenda, grafik (garis diratakan ulang), tabel gelombang, gerbang `{WEWENANG-MIGRATION}`, tabel task, register status, traceability `FR-FIN-295` |
| Task berikutnya | `BE-FIN-159` (menunggu migration ini diterapkan dan `{ACC-LAMPIRAN-A}`); `BE-FIN-156` menunggu `{ACC-LAMPIRAN-A}` |
