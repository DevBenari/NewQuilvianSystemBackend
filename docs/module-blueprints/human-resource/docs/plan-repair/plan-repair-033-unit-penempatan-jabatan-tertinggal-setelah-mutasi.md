# PLAN-REPAIR-033 — Sinkronisasi unit penempatan jabatan saat SK Mutasi, Rotasi, dan Promosi diterapkan

```yaml
plan_id: PLAN-REPAIR-HRD-033
issue: ../issue/issue-033-unit-penempatan-jabatan-tertinggal-setelah-mutasi.md
status_rencana: SELESAI
tanggal_rencana: "2026-12-11"
diputuskan_oleh: "Pengguna"
tanggal_keputusan: "2026-12-11"
basis_source_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
basis_source_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
```

---

## 1. Register status pengerjaan

| ID perbaikan | Menutup | Ringkasan | Area | Prioritas | Task ID | Status | Bukti |
| --- | --- | --- | --- | :---: | --- | --- | --- |
| `FIX-HRD-033-01` | `ISS-HRD-033-01`, `ISS-HRD-033-02` | Sinkronkan unit & departemen `WfpPositionAssignment` dengan penempatan organisasi aktif/baru saat SK diterapkan | BE | 1 | `PLAN-REPAIR-033` | ✅ SELESAI | `HrdPersonnelActionOrderService.cs` (`ApplyOrderAssignmentsAsync`), `dotnet build` 0 error, xUnit `PlanRepair033_SkMutasiUnit_MemperbaruiUnitPenempatanJabatan_DanTanggalTutupTidakTerbalik` PASS, QBE PASS (0 violation) |
| `FIX-HRD-033-02` | `ISS-HRD-033-T1` | Jaga batas bawah `EffectiveEndDate` saat penutupan penempatan di hari yang sama & rapikan tie-breaker urutan Uraian Tugas | BE | 2 | `PLAN-REPAIR-033` | ✅ SELESAI | `HrdPersonnelActionOrderService.cs` (`ComputeClosedEndDate`), `WorkforceCoreCrossEmployeeQueryService.cs` (`GetEmployeeEffectiveJobDescriptionAsync`), xUnit PASS, QBE PASS |

**Ringkasan: 2 dari 2 perbaikan selesai (`K-033-01` = Opsi 1, berlaku maju). Catatan: `VISUAL CHECK: NOT FEASIBLE` (server lokal tidak aktif saat validasi).**

---

## 2. Solusi terpilih per temuan

### ISS-HRD-033-01 & ISS-HRD-033-02 — Unit penempatan jabatan tertinggal setelah mutasi dan terbawa ke SK berikutnya

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Perbaiki `ApplyOrderAssignmentsAsync` di `HrdPersonnelActionOrderService.cs`: (1) resolusi `targetDeptId` & `targetOrgUnitId` satu kali dari target SK + turunan departemen unit + `activeOrg`; (2) saat Mutasi mengubah unit/departemen tanpa ganti jabatan dan `activePos != null`, tutup `activePos` dan buat baris `WfpPositionAssignment` baru dengan jabatan tetap dan unit/departemen baru; (3) saat jabatan berubah, pakai `resolvedOrgUnitId` & `resolvedDeptId` dari penempatan organisasi aktif/baru (bukan `activePos`). | Data `WfpPositionAssignment` dan `WfpOrganizationAssignment` selalu konsisten pada setiap titik sejarah; `GetEmployeeEffectiveJobDescriptionAsync` dan Employee 360 otomatis menampilkan unit yang benar tanpa query tambahan; tanpa perubahan skema database. | Menambah satu baris riwayat `WfpPositionAssignment` ketika pegawai dimutasi antar unit dengan jabatan tetap (ini justru mencerminkan riwayat lokasi jabatan yang akurat). |
| B | Biarkan `WfpPositionAssignment` apa adanya, lalu ubah `WorkforceCoreCrossEmployeeQueryService.GetEmployeeEffectiveJobDescriptionAsync` agar membaca unit dari `WfpOrganizationAssignment`. | Tidak membuat baris baru di `WfpPositionAssignment`. | Menambal gejala di satu layar saja; tabel `WfpPositionAssignment`, layar Penempatan Jabatan, dan Employee 360 tetap menyimpan unit usang (IGD), dan SK Rotasi/Promosi tetap mewarisi unit salah. |

**Solusi terpilih: Opsi A.**

1. Mempertahankan `WfpPositionAssignment` sebagai sumber kebenaran efektif per tanggal acuan sesuai `HRD-DEC-047`.
2. Menutup kedua akar masalah sekaligus (`ISS-HRD-033-01` dan `ISS-HRD-033-02`) di satu metode transaksi tanpa perlu migration database.

**Kenapa bukan opsi lain.** Opsi B hanya menutupi gejala pada satu endpoint query sementara data persisten di `WfpPositionAssignment` tetap salah dan mencemari layar lain.

### ISS-HRD-033-T1 — Tanggal selesai lebih awal dari tanggal mulai pada pergantian di hari yang sama

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Batasi `EffectiveEndDate = effectiveDate > active.EffectiveStartDate ? effectiveDate.AddDays(-1) : active.EffectiveStartDate` pada penutupan `activeOrg`, `activePos`, dan `activeMgr`, serta tambahkan tie-breaker `.ThenByDescending(x => x.IsActive).ThenByDescending(x => x.CreateDateTime)` pada query efektif. | Rentang tanggal selalu valid (`start <= end`); tidak memutus tampilan tanggal; baris terbaru yang aktif selalu dipilih saat dua peristiwa terjadi pada tanggal efektif yang sama. | Dua baris pada tanggal yang sama memiliki tanggal tumpang-tindih 1 hari (tetapi dibedakan tegas oleh `IsActive` dan `CreateDateTime`). |
| B | Larang dua SK memiliki `EffectiveDate` yang sama. | Tidak pernah ada tumpang-tindih hari. | Mengubah aturan bisnis tanpa persetujuan pemilik (`DESIGN_CHANGE`); di rumah sakit, mutasi unit dan penunjukan jabatan memang bisa berlaku pada tanggal SK yang sama (mis. 1 Januari). |

**Solusi terpilih: Opsi A.** Menjaga validitas rentang tanggal tanpa membatasi fleksibilitas tanggal efektif SK rumah sakit.

---

## 3. Skema tampilan sebelum → sesudah

Tidak ada perubahan tata letak komponen UI. Perubahan terjadi pada kebenaran data unit yang tampil di layar **Uraian Tugas Pegawai** dan **Penempatan Jabatan**:

```text
SEBELUM (sesudah SK Mutasi IGD -> Instalasi Rawat Inap, lalu SK Promosi -> Kepala Ruangan):
+-------------------------------------------------------------------+
| Uraian Tugas Pegawai — Ns. Citra Lestari                          |
| Jabatan Efektif : Kepala Ruangan                                  |
| Unit Kerja      : Instalasi Gawat Darurat (IGD)   ⚠ SALAH         |
+-------------------------------------------------------------------+

SESUDAH:
+-------------------------------------------------------------------+
| Uraian Tugas Pegawai — Ns. Citra Lestari                          |
| Jabatan Efektif : Kepala Ruangan                                  |
| Unit Kerja      : Instalasi Rawat Inap                            |
+-------------------------------------------------------------------+
```

**Alur Proses Bisnis (ringkas):**
1. **Tujuan:** Memastikan unit kerja dan departemen pada penempatan jabatan selalu selaras dengan penempatan organisasi saat SK Kepegawaian berlaku.
2. **Pelaku:** Petugas SDM (pembuat draf SK), Pejabat Penyetuju SDM/Direktur (pengesah SK), dan Scheduler SK otomatis (`PersonnelActionOrderScheduledApplyWorker`).
3. **Pemicu:** SK Kepegawaian disahkan dan langsung berlaku (`EffectiveDate <= hari bisnis RS`), atau masuk tanggal efektif lewat worker terjadwal.
4. **Langkah utama:**
   1. Sistem membaca penempatan organisasi aktif (`activeOrg`) dan penempatan jabatan aktif (`activePos`) pegawai.
   2. Sistem menghitung `resolvedOrgUnitId` dan `resolvedDeptId` dari target SK (bila hanya `TargetOrganizationUnitId` yang diisi, `DepartmentId` diambil dari `MstOrganizationUnit.DepartmentId`; bila target unit/departemen kosong, diambil dari `activeOrg`).
   3. Bila SK mengubah unit atau departemen, sistem menutup `activeOrg` dan menambahkan `newOrg`.
   4. Bila SK mengubah jabatan (`TargetPositionId.HasValue`) **atau** mengubah unit/departemen sementara `activePos != null`, sistem menutup `activePos` dan menambahkan `newPos` dengan `PositionId = order.TargetPositionId ?? activePos.PositionId`, `OrganizationUnitId = resolvedOrgUnitId`, dan `DepartmentId = resolvedDeptId`.
   5. Sistem menyinkronkan `MstWorkforceProfile` mirror dan mencatat `WfpEmploymentHistory`.
5. **Perubahan status:** Tidak mengubah status SK (`Draft` → `PendingApproval` → `Scheduled` / `Applied`).

**Endpoint terdampak (gaya Swagger — tanpa perubahan kontrak path/DTO):**

### Corporate / Human Resource / Workforce Core / Personnel Action Order
Base URL: `api/v1/corporate/human-resource/personnel-action-orders`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/approve` | Mengesahkan SK dan langsung menerapkan penempatan bila tanggal efektif ≤ hari ini | `PersonnelActionOrder : Approve` | `ApprovePersonnelActionOrderRequest` | `ApiResponse<PersonnelActionOrderDetailResponse>` |

### Corporate / Human Resource / Workforce Core / Cross-Employee
Base URL: `api/v1/corporate/human-resource/workforce-core`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/employees/{workforceProfileId}/effective-job-description` | Membaca jabatan, unit kerja, dan uraian tugas efektif pegawai per tanggal acuan | `WorkforceCoreCrossEmployee : Read` | Query `asOfDate` (opsional) | `ApiResponse<EmployeeEffectiveJobDescriptionResponse>` |

---

## 4. Rincian perbaikan

### FIX-HRD-033-01 — Sinkronkan unit & departemen `WfpPositionAssignment` dengan penempatan organisasi aktif/baru

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-033-01`, `ISS-HRD-033-02` |
| **Area** | Backend |
| **Jenis perubahan** | Source backend + unit test layanan (tanpa migration) |
| **Berkas yang diubah** | `Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs` (`ApplyOrderAssignmentsAsync`, baris 663–830) |
| **Radius dampak** | Seluruh layar pembaca `WfpPositionAssignment`: Uraian Tugas Pegawai, Penempatan Jabatan, Employee 360, dan worker penerapan SK terjadwal (`PersonnelActionOrderScheduledApplyWorker.cs`). Tidak menyentuh modul di luar HRD. |
| **Bergantung pada** | Tidak ada |

**Langkah.**

1. Di `ApplyOrderAssignmentsAsync`, setelah membaca `activeOrg` dan `activePos`, selesaikan `resolvedOrgUnitId` dan `resolvedDeptId`:
   - Jika `order.TargetOrganizationUnitId.HasValue` dan `!order.TargetDepartmentId.HasValue`, ambil `DepartmentId` dari `MstOrganizationUnits` agar `resolvedDeptId` tidak tertinggal di departemen lama saat mutasi lintas departemen.
   - `resolvedOrgUnitId = order.TargetOrganizationUnitId ?? activeOrg?.OrganizationUnitId ?? activePos?.OrganizationUnitId`.
   - `resolvedDeptId = order.TargetDepartmentId ?? derivedUnitDepartmentId ?? activeOrg?.DepartmentId ?? activePos?.DepartmentId`.
2. Pada blok `1. Organization Assignment`, pakai `resolvedOrgUnitId` dan `resolvedDeptId ?? Guid.Empty` untuk `newOrg`.
3. Pada blok `2. Position Assignment`, perluas kondisi menjadi:
   `var orgChanged = order.TargetOrganizationUnitId.HasValue || order.TargetDepartmentId.HasValue;`
   `if (order.TargetPositionId.HasValue || (orgChanged && activePos != null))`
   - Tutup `activePos` bila tidak `null`.
   - Buat `newPos` dengan `PositionId = order.TargetPositionId ?? activePos!.PositionId`, `OrganizationUnitId = resolvedOrgUnitId`, `DepartmentId = resolvedDeptId`, dan `AssignmentType = activePos?.AssignmentType ?? "Substantive"` (jika hanya mutasi unit) atau `"Substantive"` (jika penetapan jabatan baru).
4. Pastikan blok `6. Sinkronisasi mirror pada MstWorkforceProfile` tidak melakukan query `MstOrganizationUnits` ganda dengan memakai ulang `derivedUnitDepartmentId`.
5. Tambahkan unit test pada project test HRD untuk 3 skenario: Mutasi unit tanpa ganti jabatan, Mutasi unit lalu Promosi tanpa isi ulang unit, dan Mutasi lintas departemen yang hanya mengisi `TargetOrganizationUnitId`.

**Acceptance criteria.**

1. **Mutasi unit saja:** Pegawai A aktif di `IGD` jabatan `Perawat IGD`. Diterapkan SK Mutasi ke `Instalasi Rawat Inap` tanpa mengubah jabatan. Hasil: `WfpOrganizationAssignment` aktif ber-unit `Instalasi Rawat Inap`, `WfpPositionAssignment` lama menjadi `IsActive = false`, dan `WfpPositionAssignment` baru aktif dengan jabatan `Perawat IGD` serta `OrganizationUnitId = Instalasi Rawat Inap`.
2. **Promosi setelah mutasi:** Pegawai A dari kriteria #1 menerima SK Promosi menjadi `Kepala Ruangan` tanpa mengisi field unit tujuan. Hasil: `WfpPositionAssignment` baru tetap ber-unit `Instalasi Rawat Inap` (bukan `IGD`), dan `GET .../effective-job-description` mengembalikan `PositionName = "Kepala Ruangan"` dan `OrganizationUnitName = "Instalasi Rawat Inap"`.
3. **Perubahan atasan saja (`ManagerChange`):** Pegawai A menerima SK Perubahan Atasan. Hasil: `WfpOrganizationAssignment` dan `WfpPositionAssignment` tidak berubah dan tidak bertambah baris baru.

**Verifikasi.** `dotnet build` (0 error), `dotnet test` untuk unit test `HrdPersonnelActionOrderService`, dan uji manual 1 alur Mutasi → Promosi → buka layar Uraian Tugas Pegawai.

**Risiko.** Jika pegawai sudah mempunyai penempatan jabatan sekunder (`IsPrimary = false`), pastikan query `activePos` tetap memfilter `x.IsPrimary` (sudah ada di baris 673) agar penugasan rangkap tidak ikut tertutup.

---

### FIX-HRD-033-02 — Jaga batas bawah `EffectiveEndDate` dan tie-breaker Uraian Tugas pada pergantian hari yang sama

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-033-T1` |
| **Area** | Backend |
| **Jenis perubahan** | Source backend + unit test |
| **Berkas yang diubah** | `Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs` (baris 681, 711, 745) dan `Areas/Corporate/HumanResource/WorkforceCore/Services/WorkforceCoreCrossEmployeeQueryService.cs` (baris 758–768) |
| **Radius dampak** | Riwayat Penempatan Organisasi, Penempatan Jabatan, Relasi Atasan, dan Uraian Tugas Pegawai. |
| **Bergantung pada** | `FIX-HRD-033-01` (menyentuh metode yang sama) |

**Langkah.**

1. Buat helper kecil `ComputeClosedEndDate(DateTime existingStartDate, DateTime newEffectiveDate)`:
   kembalikan `newEffectiveDate > existingStartDate ? newEffectiveDate.AddDays(-1) : existingStartDate`.
2. Pakai helper tersebut saat menutup `activeOrg`, `activePos`, dan `activeMgr` di `ApplyOrderAssignmentsAsync`.
3. Di `WorkforceCoreCrossEmployeeQueryService.GetEmployeeEffectiveJobDescriptionAsync` (baris 767), tambahkan `.ThenByDescending(x => x.IsActive).ThenByDescending(x => x.CreateDateTime)` setelah `.OrderByDescending(x => x.EffectiveStartDate)`.

**Acceptance criteria.**

1. Dua SK diterapkan dengan `EffectiveDate` yang sama (`2026-12-11`): baris penempatan lama berakhir pada `2026-12-11` (bukan `2026-12-10`), sehingga `EffectiveStartDate <= EffectiveEndDate` selalu terpenuhi.
2. `GET .../effective-job-description?asOfDate=2026-12-11` selalu mengembalikan jabatan dan unit dari SK yang lebih baru (`IsActive = true`).

**Verifikasi.** `dotnet build`, unit test kasus same-day SK, dan pemeriksaan layar Penempatan Organisasi & Uraian Tugas.

**Risiko.** Rendah; tidak mengubah data historis yang sudah tersimpan sebelumnya.

---

## 5. Urutan pengerjaan

```text
FIX-HRD-033-01   BELUM DIKERJAKAN — tanpa dependency
└── FIX-HRD-033-02   BELUM DIKERJAKAN — di file & metode yang sama
```

---

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-033-01 | Koreksi data eksisting DB dev atau berlaku maju saja | (1) Berlaku maju / (2) Berlaku maju + skrip koreksi data | **Opsi (1)** untuk implementasi kode sekarang | Tidak menahan `FIX-HRD-033-01` / `FIX-HRD-033-02` |

---

## 7. Dokumen hulu yang ikut direvisi

Tidak ada — perbaikan ini merupakan `BUG` agar source kembali sesuai dengan `HRD-DEC-047`.

---

## 8. Verifikasi menyeluruh

1. Buat pegawai uji aktif di unit IGD dengan jabatan Perawat IGD.
2. Buat dan sahkan SK Mutasi ke Instalasi Rawat Inap (tanpa ubah jabatan) → cek Penempatan Organisasi, Penempatan Jabatan, dan Uraian Tugas Pegawai: ketiganya menampilkan Instalasi Rawat Inap.
3. Buat dan sahkan SK Promosi menjadi Kepala Ruangan pada hari yang sama tanpa mengisi ulang unit → cek Uraian Tugas Pegawai menampilkan `Kepala Ruangan — Instalasi Rawat Inap`, dan rentang tanggal penempatan lama tidak terbalik (`11 Des 2026 – 11 Des 2026`).

---

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Rencana dibuat, 2 perbaikan, menunggu persetujuan pemilik | `diagnose-module-issue` |
| 2026-12-11 | Disetujui pemilik (`K-033-01` = Opsi 1) dan seluruh perbaikan (`FIX-HRD-033-01`, `FIX-HRD-033-02`) diimplementasikan & diverifikasi (`dotnet build` 0 error, xUnit PASS, QBE PASS) | `build-module-backend` |
