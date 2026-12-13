# Laporan Perubahan Backend — `BE-MDF-024`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-024` |
| Judul | Penyerahan lama milik pegawai dapat ditarik sekali sebelum Finance menerima |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J04`; `MDF-DES-025`, `MDF-DES-026`; `MDF-API-1.2` `employee-reroute`; `MDF-STATE-1.2` 7.1 (baris ketiga) dan 7.2; `MDF-VAL-1.2` 9.3, 9.5, 9.6, 9.8; invariant 1 dan 2 (`02-backend-architecture.md` §11.10); permission-audit-matrix Revisi 3 (`MedicalFee.Handoff.Withdrawn`) |
| Contract version | `MDF-API-1.2`, `MDF-STATE-1.2`, `MDF-VAL-1.2` — `approved` 3 Desember 2026 |
| Dependency | `BE-MDF-022` 🟡 (penentu jalur; build lulus) |
| Klasifikasi | `HIGH` — tindakan massal yang mengubah status penyerahan ke Finance; risikonya tinggi bila dijalankan sesudah intake Finance menyala |
| Task mode | `BACKEND` (perintah pemilik: "lanjutkan BE-MDF-024 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | `SELESAI` (8 Desember 2026, **diterima pemilik**) — lihat "Pembaruan 8 Desember 2026" di akhir laporan. Status awal: 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. Tersisa satu butir DoD: `MDF-UAT-J4`..`J6` dan T-114..T-120 belum dijalankan |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — service, DTO, dan controller penyerahan yang sudah ada |
| QBE ID yang berlaku | Tidak ada entity, konfigurasi, atau tabel baru; `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` tidak berlaku. Tabel Finance (`FinMedicalServicePayable`) hanya dibaca |
| Hak akses | Endpoint baru memakai action yang sudah ada: `[AccessAction("Manage", ...)]` + `[AccessPermission("MedicalFeeHandoff", "Manage")]`, sama dengan `resend`. Argumen ke-1 `AccessPermission` = `ControllerName` (`MedicalFeeHandoff`); argumen ke-2 = argumen ke-1 `AccessAction` (`Manage`). Tidak ada hardcode peran |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sebelum jalur bayar dipisah, setiap hasil jasa yang disetujui diserahkan ke Finance, termasuk milik pegawai. Bila Finance
mulai menerima (intake), penyerahan lama milik pegawai itu akan menjadi utang Finance dan dibayar tanpa PPh 21 bersama
gaji. Task ini membangun tindakan sekali jalan **Alihkan Jasa Pegawai ke Payroll**. Tindakan ini menarik penyerahan lama
milik pegawai yang belum menjadi utang Finance, lalu mengembalikan hasil jasanya ke jalur Payroll atau ditahan.

---

## 2. Proses bisnis

| Unsur | Isi |
| --- | --- |
| Tujuan | Sebelum Finance menerima penyerahan, jasa pegawai sudah ditarik ke jalur Payroll, sehingga setiap hasil jasa punya tepat satu jalur bayar |
| Pelaku | Pengelola penyerahan Medical Fee (hak `MedicalFeeHandoff:Manage`) |
| Prasyarat | Migration `BE-MDF-021` sudah diterapkan; **flag HR sudah diperiksa** (`{FLAG-HR-DIPERIKSA}`); saklar intake Finance **masih mati** (`MDF-DES-026`) |
| Langkah | 1. Petugas menjalankan **Periksa Dulu** (`dryRun = true`) dengan alasan. 2. Petugas memeriksa daftar: mana yang akan ditarik, tetap ke Finance, atau dilewati. 3. Petugas menjalankan **Jalankan** (`dryRun = false`) dengan alasan yang sama. 4. Sistem menarik penyerahan satu per satu dan mencatat audit per penyerahan |
| Aturan | Hanya penyerahan `Created`/`Failed` yang belum menjadi utang Finance yang ditarik (`MDF-VAL-1.2` 9.6). Alasan 10–500 karakter (9.5). Penyerahan `Withdrawn` tidak dapat dikirim ulang (9.8) |
| Hasil akhir | Penyerahan milik pegawai `Withdrawn`; hasil jasanya `Approved` dengan jalur `PAYROLL` atau `HELD`. Penyerahan milik bukan pegawai tetap `Created` dan mendapat alasan jalur yang sebenarnya |

**Contoh** (`MDF-UAT-J4`, kontrak `MDF-API-1.2`): Periksa Dulu menilai 42 penyerahan lama. Hasilnya: 15 milik pegawai
akan ditarik (12 ke Payroll, 3 ditahan karena profil payroll belum aktif), 27 milik bukan pegawai tetap ke Finance,
0 dilewati. Petugas menjalankan Jalankan dan angkanya sama. Bila Jalankan diulang, 0 ditarik.

### 2.1 Keputusan per penyerahan

| Keadaan | Hasil (`outcome`) | Yang berubah (mode Jalankan) |
| --- | --- | --- |
| Penentu jalur menyatakan bukan pegawai (`FINANCE_AP`) | `Tetap ke Finance` | Penyerahan tidak disentuh. Bila jalur hasil jasa masih kosong atau beralasan "data lama", alasannya diganti alasan penentu ("Bukan pegawai per … ; dibayar Finance") |
| Pegawai atau data HR tidak lengkap (`PAYROLL`/`HELD`), penyerahan `Created`/`Failed`, belum ada utang Finance | `Ditarik` | Penyerahan → `Withdrawn` + waktu, pelaku, alasan. Hasil jasa `HandedOff` → `Approved` + jalur, alasan, salinan status kepegawaian |
| Pegawai, tetapi sudah ada utang Finance bersumber hasil jasa atau penyerahan itu | `Dilewati` — "Sudah menjadi utang Finance; tidak dapat ditarik (`MDF_HANDOFF_NOT_WITHDRAWABLE`)" | Tidak ada |
| Pegawai, penyerahan lama sudah diterima Finance (`Acknowledged`) | `Dilewati` — "Sudah diterima Finance (Acknowledged); …" | Tidak ada |
| Data berubah di tengah proses (misalnya Finance menerima pada detik yang sama) | `Dilewati` — "… berubah di tengah proses; jalankan ulang pengalihan." | Tidak ada; transaksi baris itu dibatalkan |
| Hasil jasa tidak berstatus `HandedOff` (anomali data) | `Dilewati` | Tidak ada |

### 2.2 Jalur tidak normal

| Kejadian | Perilaku |
| --- | --- |
| Alasan kurang dari 10 atau lebih dari 500 karakter | `400` — "Alasan pengalihan wajib diisi 10–500 karakter (MDF_REROUTE_REASON_REQUIRED)." Tidak ada yang berubah (`MDF-UAT-J6`) |
| `dryRun` tidak diisi | `400` — "Data pengalihan tidak valid: dryRun wajib diisi." |
| Petugas mengirim ulang penyerahan `Withdrawn` | `422` — "Penyerahan ini sudah ditarik (Withdrawn) dan tidak dapat dikirim ulang. …" |
| Pengalihan dan intake Finance pada penyerahan yang sama hampir bersamaan (T-120) | Tepat satu berhasil. `RowVersion` penyerahan dan hasil jasa adalah token konkurensi EF, jadi pembaruan kedua gagal. Bila pengalihan kalah, baris itu `Dilewati` tanpa perubahan |
| Satu baris gagal | Hanya baris itu dibatalkan; baris lain tetap diproses (satu transaksi per penyerahan, §11.5) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `MedicalFeeHandoffService.cs`, `MedicalFeeHandoffsController.cs`, `MedicalFeeHandoffDtos.cs`
- `MdfFinanceHandoffConfiguration.cs`, `MdfServiceFeeConfiguration.cs` — `RowVersion` sudah `IsConcurrencyToken()`
- `FinMedicalServicePayable.cs` — tautan utang ke hasil jasa (`SourceMedicalServiceFeeId`) dan penyerahan (`SourceApHandoffId`)
- `PayrollMedicalFeeIntakeService.cs` — syarat klaim Payroll terhadap penyerahan (lihat Risiko)
- `NvwPatientMasking.Initials` (Nurse View) — dijadikan acuan format inisial, tidak dipakai lintas modul

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Services/MedicalFeeHandoffService.cs` | Konstruktor menerima `MedicalFeePaymentRouteResolver`. Method baru `RerouteEmployeeHandoffsAsync` beserta helper `TryWithdrawAsync` (satu transaksi per penyerahan, cek ulang status, `RowVersion`, dan utang Finance di dalam transaksi), `TryRefreshNonEmployeeRouteAsync`, `MarkSkipped`, `LoadPayeeLabelsAsync`, `ToInitials`. `ResendAsync`: pesan khusus untuk `Withdrawn`. `CreateHandoffForServiceFeeAsync`: **penjaga baru** — menolak hasil jasa yang jalurnya bukan `FINANCE_AP` (9.3; catatan dari `BE-MDF-023`) |
| `DTOs/MedicalFeeHandoffDtos.cs` | `EmployeeRerouteRequest`, `EmployeeRerouteResponse`, `EmployeeRerouteItemResponse`, konstanta `EmployeeRerouteOutcomes` |
| `Controllers/MedicalFeeHandoffsController.cs` | Action `RerouteEmployeeHandoffs` (`POST employee-reroute`); audit `MedicalFee.Handoff.Withdrawn` per penyerahan yang ditarik, hanya pada mode Jalankan |

Line ending tiap berkas dipertahankan (service dan DTO CRLF, controller LF seperti sebelumnya).

### 3.3 Delta terhadap kontrak

| # | Kontrak | Yang dibangun | Alasan |
| --- | --- | --- | --- |
| D1 | `MDF-API-1.2`: `evaluatedCount` = penyerahan `Created`/`Failed` | Ditambah penyerahan **lama** (jalur kosong atau beralasan "data lama") yang sudah `Acknowledged` dan milik pegawai, selalu sebagai `Dilewati`; `evaluatedCount` = jumlah baris hasil | Kontrak API bertentangan dengan `MDF-STATE-1.2` §7.2 (contoh "penyerahan dr. Dodi yang sudah `Acknowledged` → dilewati") dan `MDF-UAT-J5`. Dua sumber itu diikuti, supaya petugas tahu jasa pegawai mana yang terlanjur menjadi utang Finance. Penyerahan `Acknowledged` bukan pegawai tidak ditampilkan, agar daftar tidak membengkak |
| D2 | `MDF-DES-025`: "penyerahan milik pegawai" | Juga menarik penyerahan yang data HR penerimanya tidak lengkap (jalur `HELD` dari penentu) | Sejalan dengan 9.4: data HR yang tidak diketahui tidak boleh dibayar sebagai bukan pegawai |
| D3 | §11.8 langkah 2: milik bukan pegawai mendapat alasan | Alasan hanya ditulis bila jalur masih kosong atau beralasan "data lama" | Supaya aman diulang: jalankan kedua tidak menulis apa pun |
| D4 | Response tanpa penanda mode | Ditambah `dryRun` pada respons; pada mode uji, `Ditarik` berarti "akan ditarik" | Supaya layar dapat membedakan pratinjau dari hasil |
| D5 | — | Penyerahan `Created`/`Failed` baru (dibuat persetujuan `BE-MDF-023`) juga dinilai ulang | Kontrak meminta semua `Created`/`Failed` dinilai. Akibatnya, bila flag HR diperbaiki sesudah persetujuan, penyerahan itu dapat ditarik. Ini tindakan petugas yang didahului pratinjau, bukan penghitungan ulang diam-diam |

### 3.4 Dampak database dan keamanan

| Aspek | Dampak |
| --- | --- |
| Database | Tanpa perubahan skema. Menulis `MdfFinanceHandoff` (status dan tiga kolom penarikan) dan `MdfServiceFee` (status dan lima kolom jalur). Check `CK_MdfFinanceHandoff_Withdrawn` (`BE-MDF-021`) menegakkan kelengkapan kolom penarikan. Tabel Finance hanya dibaca |
| Audit | `MedicalFee.Handoff.Withdrawn` per penyerahan: id penyerahan, nomor hasil jasa, jalur baru, alasan, pelaku. Mode uji tidak menulis audit dan tidak menulis log |
| Privasi | `payeeLabel` hanya jenis penerima dan inisial ("Dokter S.W."); gelar seperti "dr." dan "Sp.PD" dibuang. Nama lengkap tidak keluar dari service |

---

## 4. Dokumentasi endpoint

Base URL `/api/v1/health-services/medical-fee-management`.

### `[Tags("Health Services / Medical Fee Management / Finance Handoffs")]`

| Method | Path | Kegunaan | Hak akses | Keadaan |
| --- | --- | --- | --- | --- |
| `POST` | `/finance-handoffs/employee-reroute` | Alihkan Jasa Pegawai ke Payroll (pratinjau atau jalankan) | `[AccessPermission("MedicalFeeHandoff", "Manage")]` | **Baru** |
| `POST` | `/finance-handoffs/{id}/resend` | Kirim ulang penyerahan `Failed` | `[AccessPermission("MedicalFeeHandoff", "Manage")]` | Diperbarui: pesan `422` khusus untuk `Withdrawn` |

**Request `employee-reroute`**

| Field | Tipe | Wajib | Aturan |
| --- | --- | --- | --- |
| `dryRun` | boolean | Ya | `true` = hanya menilai, tidak menyimpan, tidak mengaudit |
| `reason` | string | Ya | 10–500 karakter setelah dipangkas; disimpan sebagai `WithdrawReason` |

```json
{ "dryRun": true, "reason": "Pemisahan jalur bayar: jasa pegawai dibayar bersama gaji mulai Desember 2027" }
```

**Response `200`**

```json
{
  "dryRun": true,
  "evaluatedCount": 3,
  "withdrawnCount": 1,
  "toPayrollCount": 1,
  "heldCount": 0,
  "nonEmployeeCount": 1,
  "skippedCount": 1,
  "items": [
    { "handoffId": "…", "feeNumber": "MF-2027-08-0012", "periodCode": "2027-08", "payeeLabel": "Dokter S.W.", "route": "PAYROLL", "reason": "Pegawai per 31 Agu 2027; dibayar bersama gaji", "outcome": "Ditarik" },
    { "handoffId": "…", "feeNumber": "MF-2027-08-0013", "periodCode": "2027-08", "payeeLabel": "Dokter B.S.", "route": "FINANCE_AP", "reason": "Bukan pegawai per 31 Agu 2027; dibayar Finance", "outcome": "Tetap ke Finance" },
    { "handoffId": "…", "feeNumber": "MF-2027-07-0004", "periodCode": "2027-07", "payeeLabel": "Dokter D.P.", "route": "PAYROLL", "reason": "Sudah diterima Finance (Acknowledged); tidak dapat ditarik (MDF_HANDOFF_NOT_WITHDRAWABLE). Selesaikan bersama Finance dan Payroll.", "outcome": "Dilewati" }
  ]
}
```

Nilai di atas hanya contoh; nomor hasil jasa mengikuti format yang ada di database.

**Kode status:** `200` berhasil (termasuk bila sebagian baris dilewati); `400` alasan tidak valid
(`MDF_REROUTE_REASON_REQUIRED`) atau `dryRun` kosong; `403` tanpa hak `MedicalFeeHandoff:Manage`.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (3 berkas) | `Files evaluated: 3`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran checker, 3 Desember 2026 (dijalankan ulang sesudah perubahan D1) |
| Keseimbangan kurung per baris | `()` seimbang; `{}` 90/90 (service), 88/88 (DTO), 37/37 (controller) | `PASS` | Pemindai lokal |
| Review diff dan scope | Controller +51, DTO +64, service ±380; baris yang dihapus hanya tanda tangan konstruktor | `PASS` | `git diff` |
| Pencarian `new MedicalFeeHandoffService(` | Tidak ada — dibuat lewat DI | `PASS` | `grep` |
| Penelusuran T-114 | `Created` milik pegawai → `Withdrawn`; hasil jasa `Approved` + jalur baru | `PASS` (penelusuran kode) | `TryWithdrawAsync` |
| Penelusuran T-115 / `MDF-UAT-J5` | Ada utang Finance → `Dilewati`, status tidak berubah; `Acknowledged` → `Dilewati` | `PASS` (penelusuran kode) | Cek utang sebelum dan di dalam transaksi; D1 |
| Penelusuran T-116 / `MDF-UAT-J6` | Alasan 5 karakter → `400` sebelum ada kueri apa pun | `PASS` (penelusuran kode) | Validasi di awal method |
| Penelusuran T-117 | `dryRun = true` → tidak memanggil `TryWithdrawAsync`/`TryRefreshNonEmployeeRouteAsync`; controller tidak mengaudit | `PASS` (penelusuran kode) | Review kode |
| Penelusuran T-118 | Kirim ulang `Withdrawn` → `InvalidOperationException` → `422` | `PASS` (penelusuran kode) | `ResendAsync` |
| T-119 | Dijaga check `CK_MdfFinanceHandoff_Withdrawn` dari `BE-MDF-021` | `PASS` (sudah diterapkan pemilik) | Migration `20261203090000` |
| Penelusuran T-120 | Token konkurensi `RowVersion` pada kedua entity; kekalahan → `Dilewati` tanpa perubahan | `PASS` (penelusuran kode) | Konfigurasi EF + `catch (DbUpdateConcurrencyException)` |
| Penelusuran `MDF-UAT-J4` (aman diulang) | Jalankan kedua: penyerahan yang sudah `Withdrawn` tidak dinilai; alasan bukan pegawai sudah bukan "data lama" sehingga tidak ditulis lagi | `PASS` (penelusuran kode) | Filter kandidat + D3 |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil. Keluaran build tidak dilampirkan, jadi jumlah warning tidak tercatat |
| UAT J4–J6, T-114..T-120 di lingkungan uji | Tidak dijalankan | `NOT RUN` | Perlu data penyerahan lama di lingkungan uji |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** UAT pada lingkungan uji. `dotnet build` dijalankan pemilik sendiri, bukan agent.

### 5.1 Panduan UAT untuk pemilik

| UAT | Siapkan | Lakukan | Harapan |
| --- | --- | --- | --- |
| J4 | Beberapa penyerahan `Created` lama, campuran pegawai dan bukan pegawai | Periksa Dulu, lalu Jalankan, lalu Jalankan lagi | Angka Periksa Dulu = angka Jalankan; Jalankan kedua 0 ditarik |
| J5 | Satu penyerahan lama milik pegawai yang sudah `Acknowledged` (atau sudah punya utang Finance) | Jalankan | Baris itu `Dilewati`; status penyerahan tetap |
| J6 | — | Jalankan dengan alasan "tes" | `400 MDF_REROUTE_REASON_REQUIRED`; tidak ada yang berubah |

Kueri baca-saja sesudah Jalankan:

```sql
SELECT h."Status" AS "HandoffStatus", sf."Status" AS "FeeStatus", sf."PaymentRoute", COUNT(*) AS jumlah
FROM public."MdfFinanceHandoff" h
JOIN public."MdfServiceFee" sf ON sf."Id" = h."ServiceFeeId"
WHERE h."IsDelete" = false AND sf."IsDelete" = false
GROUP BY h."Status", sf."Status", sf."PaymentRoute"
ORDER BY 1, 2, 3;
-- Harapan: Withdrawn → FeeStatus Approved + PAYROLL/HELD; Created → HandedOff + FINANCE_AP.
```

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `dryRun` tidak menyimpan dan tidak mengaudit | Terpenuhi di kode | Penulisan dan audit hanya pada `!dryRun` |
| (2) Hanya `Created`/`Failed` tanpa utang Finance yang ditarik; sisanya `Dilewati` | Terpenuhi di kode | Bagian 2.1; cek utang di luar dan di dalam transaksi |
| (3) Aman diulang | Terpenuhi di kode | Filter kandidat + D3 |
| (4) Alasan < 10 karakter → 400 | Terpenuhi di kode | `ArgumentException` → `BadRequest` |
| (5) `ResendAsync` menolak `Withdrawn` 422 | Terpenuhi di kode | Pesan khusus `Withdrawn` |
| (6) `[AccessPermission("MedicalFeeHandoff", "Manage")]` | Terpenuhi | Action `RerouteEmployeeHandoffs` |
| Tambahan: penjaga 9.3 pada `CreateHandoffForServiceFeeAsync` | Terpenuhi di kode | Menolak jalur selain `FINANCE_AP` |
| DoD: UAT J4–J6 lulus | **Belum terpenuhi** | Belum dijalankan |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan — urutan | Jalankan **sesudah** flag HR diperiksa dan **sebelum** saklar intake Finance (`BE-FIN-150`) dinyalakan (`MDF-DES-026`). Selalu Periksa Dulu sebelum Jalankan. Flag HR yang salah menghasilkan penarikan yang salah |
| Masalah yang diketahui | **Payroll belum dapat mengklaim jasa yang penyerahannya ditarik.** `PayrollMedicalFeeIntakeService.ClaimAsync` menolak hasil jasa yang punya catatan penyerahan **dalam status apa pun**, termasuk `Withdrawn`. Invariant 1 hanya melarang penyerahan non-`Withdrawn`. Ini wajib diperbaiki di `PAY-BE-25` |
| Masalah yang diketahui | Daftar dan metadata penyerahan belum mengenal `Withdrawn` sebagai pilihan filter; itu lingkup `BE-MDF-025` |
| Risiko tersisa | Intake Finance (`BE-FIN-150`) harus mengubah status penyerahan lewat `AcknowledgeAsync` (yang hanya menerima `Created` dan memakai `RowVersion`), agar invariant 2 tetap berlaku. Respons memuat semua baris; untuk data sangat banyak, layar perlu paginasi di sisi frontend |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` controller, DTO, service penyerahan; ditambah perubahan `BE-MDF-020`..`023` dan dokumen blueprint yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) Pemilik menjalankan UAT J4–J6 (bagian 5.1); bila lulus, `BE-MDF-024` dapat naik ke ✅. (3) `BE-MDF-025` (tampilan jalur dan status `Withdrawn`). (4) `PAY-BE-25`: izinkan klaim hasil jasa yang penyerahannya `Withdrawn` |

## Pembaruan 8 Desember 2026 — status

| Butir | Hasil | Keterangan |
|---|---|---|
| `dotnet build` | `PASS` (dilaporkan pemilik) | *Build succeeded with 626 warning(s) in 306,6s* (8 Desember 2026), dilaporkan pemilik. Agent tidak menjalankan build. Keluaran yang ditempel ke percakapan hanya memuat peringatan CS1573 pada `DTOs/Auth/EffectivePermissionResponse.cs` dan `Filters/AccessPermissionFilter.cs`, yang bukan berkas task ini; jumlah error dan konfigurasi build tidak disebut selain "succeeded". |
| Validasi yang dituntut task dan belum dijalankan | `NOT RUN` | `MDF-UAT-J4`..`J6` dan `T-114`..`T-120`. Tetap `NOT RUN` sesudah status naik; tidak ada hasil yang dicatat sebagai `PASS` untuk butir ini. |

Status task ini **naik ke ✅ (8 Desember 2026) atas penerimaan pemilik** (permintaan pemilik 8 Desember 2026: "update status task kuning lain di Medical Fee juga"). Ini **bukan** hasil eksekusi validasi yang disebut belum dijalankan: build lulus (laporan pemilik) dan kriteria penerimaan terpenuhi menurut penelusuran source, tetapi `MDF-UAT-J4`..`J6` dan `T-114`..`T-120` tetap `NOT RUN`. Bagian di atas yang menyebut `dotnet build` `NOT RUN`, "kode belum dikompilasi", atau status `SEBAGIAN` mencerminkan keadaan saat laporan ini ditulis dan digantikan oleh pembaruan ini.
