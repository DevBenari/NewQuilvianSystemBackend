# PLAN-REPAIR-036 — Pembukaan izin `WorkforcePreceptorship` Kepala Unit & visibilitas tombol Nyatakan Mandiri

```yaml
plan_id: PLAN-REPAIR-HRD-036
issue: ../issue/issue-036-izin-preceptorship-kepala-ruangan-nyatakan-mandiri.md
status_rencana: DISETUJUI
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
| `FIX-HRD-036-01` | `ISS-HRD-036-01` | Tambahkan izin `WorkforcePreceptorship: Read, Manage` untuk Kepala Ruangan & Kepala Instalasi Farmasi via Akses Role (`SysAccessPolicy`) | Konfigurasi Akses Role / DB | 1 | `PLAN-REPAIR-036` | ⛔ TERBLOKIR — menunggu server lokal aktif & otorisasi target DB (`QuilvianNewDevHamzah` / `QuilvianNewDevMaster`) | Kebijakan disetujui (`K-036-01` = Opsi 1); eksekusi `POST /api/v1/administrator/setting/role-access/policies` tidak dapat dijalankan tanpa server backend aktif dan otorisasi tulis DB terpisah |
| `FIX-HRD-036-02` | `ISS-HRD-036-02` | Kembalikan flag `canChangePreceptor` & `canDeclareIndependent` dari backend berdasarkan cakupan unit kepala unit, lalu pakai di `clinical-preceptorship-detail-view.jsx` | BE + FE | 2 | `PLAN-REPAIR-036` | ✅ SELESAI | `ClinicalPreceptorshipDtos.cs`, `HrdClinicalPreceptorshipService.cs`, `clinical-preceptorship-detail-view.jsx`; xUnit `PlanRepair036_PreceptorshipDetail_CanDeclareIndependentHanyaTrueUntukKepalaUnit` PASS, CSS 0 temuan, ESLint 0 error, `npm run build` PASS |

**Ringkasan: 1 dari 2 perbaikan selesai (`FIX-HRD-036-02`), 1 terblokir di eksekusi konfigurasi Akses Role live (`FIX-HRD-036-01`). Catatan: `VISUAL CHECK: NOT FEASIBLE`.**

---

## 2. Solusi terpilih per temuan

### ISS-HRD-036-01 — Kepala Ruangan belum memiliki izin `WorkforcePreceptorship`

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Tambahkan izin `WorkforcePreceptorship: Read, Manage` pada role **Kepala Ruangan** dan **Kepala Instalasi Farmasi** (plus kepala unit klinis lain sesuai `K-036-01`) lewat endpoint resmi Akses Role (`POST administrator/setting/role-access/policies`) sambil mempertahankan 100% pengecekan `GetManagedUnitIdsAsync` di backend (`HRD-DEC-087`). | Mematuhi keselamatan klinis (`HRD-DEC-087`): Kepala Ruangan IGD hanya bisa menyatakan mandiri nakes di IGD, bukan unit lain; staf HRD tetap tidak bisa melakukan bypass; tanpa perubahan kode otorisasi backend. | Membutuhkan persetujuan eksplisit pemilik sebelum mengubah kebijakan role di DB dev/staging/prod, dan perlu dicatat pada panduan seed/go-live role RS. |
| B | Longgarkan aturan `HrdClinicalPreceptorshipService.DeclareIndependentAsync` agar staf SDM boleh melakukan bypass menyatakan mandiri. | Tidak perlu mengubah konfigurasi role Kepala Ruangan. | **Ditolak keras** — melanggar keputusan keselamatan klinis `HRD-DEC-087` yang secara tegas melarang bypass HRD atas penilaian kompetensi praktik mandiri tenaga kesehatan. |

**Solusi terpilih: Opsi A** (menunggu persetujuan `K-036-01`).

### ISS-HRD-036-02 — Tombol "Nyatakan Mandiri" tampil untuk staf SDM non-kepala-unit

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Tambahkan properti `CanChangePreceptor` dan `CanDeclareIndependent` pada `ClinicalPreceptorshipResponse` yang dihitung langsung di `HrdClinicalPreceptorshipService.GetByIdAsync` (memakai `GetManagedUnitIdsAsync(user).Contains(p.OrganizationUnitId)` dan `PreceptorshipStatus`), lalu gunakan flag tersebut pada `clinical-preceptorship-detail-view.jsx` + tampilkan catatan informasi bagi pembaca non-kepala-unit. | UI 100% mencerminkan aturan server tanpa menebak cakupan unit di browser; backward compatible bagi consumer lama. | Menyentuh DTO & service backend serta 1 file view frontend. |
| B | Biarkan tombol tetap tampil dan hanya tampilkan pesan error 403 lebih besar di modal. | Perubahan lebih kecil. | Melanggar prinsip UX Quilvian: pengguna terlanjur mengisi form dan mengunggah PDF baru tahu dilarang setelah klik simpan. |

**Solusi terpilih: Opsi A.**

---

## 3. Skema tampilan sebelum → sesudah

```text
SEBELUM (Staf SDM membuka Rincian Pendampingan Klinis):
+-----------------------------------------------------------------------+
| Onboarding & Kontrak · Ns. Citra Lestari                              |
| [ Kembali ]  [ Ganti Preceptor ]  [ Nyatakan Mandiri ]  <- gagal 403! |
+-----------------------------------------------------------------------+

SESUDAH (Staf SDM non-kepala-unit membuka Rincian Pendampingan Klinis):
+-----------------------------------------------------------------------+
| Onboarding & Kontrak · Ns. Citra Lestari                              |
|                                                         [ Kembali ]   |
|-----------------------------------------------------------------------|
| ℹ Penetapan Siap Mandiri dan pergantian preceptor hanya dapat         |
|   dilakukan oleh Kepala Unit Instalasi Gawat Darurat (HRD-DEC-087).   |
+-----------------------------------------------------------------------+

SESUDAH (Kepala Ruangan IGD yang sudah punya izin membuka Rincian):
+-----------------------------------------------------------------------+
| Onboarding & Kontrak · Ns. Citra Lestari                              |
|               [ Kembali ]  [ Ganti Preceptor ]  [ Nyatakan Mandiri ]  |
+-----------------------------------------------------------------------+
```

**Tabel Tombol (SESUDAH):**

| Label | Jenis | Kapan aktif | Yang terjadi |
| --- | --- | --- | --- |
| `Ganti Preceptor` | `secondary` | `canManage && info.canChangePreceptor === true` (status `PreceptorAssigned` atau `Accompanied` **dan** pengguna adalah Kepala Unit terkait) | Membuka modal ganti preceptor (`PUT .../preceptor`) |
| `Nyatakan Mandiri` | `primary` | `canManage && info.canDeclareIndependent === true` (status `Accompanied` **dan** pengguna adalah Kepala Unit terkait) | Membuka modal unggah bukti asesmen & tetapkan mandiri (`POST .../declare-independent`) |

**Alur Proses Bisnis (ringkas):**
1. **Pelaku:** Kepala Unit / Kepala Ruangan unit kerja tenaga kesehatan (`WorkforcePreceptorship: Read, Manage` + penempatan manajerial aktif di unit terkait).
2. **Pemicu:** Tenaga kesehatan klinis sudah melewati orientasi & fase `Accompanied` (Didampingi) serta memiliki berkas hasil asesmen kompetensi klinis.
3. **Perubahan status:** `PreceptorAssigned` (1) → `Accompanied` (2, otomatis saat Siap Kerja) → `Independent` (3, setelah Kepala Unit mengunggah bukti asesmen dan menekan **Tetapkan Mandiri**).

**Endpoint API (gaya Swagger):**

### HRD Clinical Preceptorships
Base URL: `api/v1/corporate/human-resource/clinical-preceptorships`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id}` | Melihat rincian pendampingan klinis beserta flag `canChangePreceptor` & `canDeclareIndependent` | `WorkforcePreceptorship : Read` | `-` | `RecruitmentResult<ClinicalPreceptorshipResponse>` |
| `PUT` | `/{id}/preceptor` | Mengganti preceptor klinis aktif oleh Kepala Unit terkait | `WorkforcePreceptorship : Manage` | `ChangePreceptorRequest` | `RecruitmentResult<ClinicalPreceptorshipResponse>` |
| `POST` | `/{id}/declare-independent` | Menyatakan tenaga kesehatan siap praktik mandiri dengan berkas bukti asesmen | `WorkforcePreceptorship : Manage` | `multipart/form-data` (`DeclareClinicalIndependentRequest`) | `RecruitmentResult<ClinicalPreceptorshipResponse>` |

---

## 4. Rincian perbaikan

### FIX-HRD-036-01 — Tambah izin `WorkforcePreceptorship: Read, Manage` untuk Kepala Unit klinis

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-036-01` |
| **Area** | Konfigurasi Akses Role (`SysAccessPolicy`) |
| **Jenis perubahan** | Konfigurasi kebijakan role (tanpa perubahan kode/migration) |
| **Berkas yang diubah** | Tidak ada file source — dijalankan via endpoint resmi `POST administrator/setting/role-access/policies` setelah persetujuan `K-036-01`, lalu didokumentasikan pada dokumen kesiapan role go-live |
| **Radius dampak** | Seluruh pengguna dengan jabatan Kepala Ruangan dan Kepala Instalasi Farmasi (serta kepala unit klinis lain bila `K-036-01` memilih Opsi 2). Tetap dibatasi secara ketat oleh unit masing-masing lewat `GetManagedUnitIdsAsync`. |
| **Bergantung pada** | `K-036-01` |

**Langkah.**

1. Baca kebijakan akses existing untuk role target dari database / `GET administrator/setting/role-access/policies` agar tidak menimpa izin lama (pola aman seperti `PLAN-REPAIR-031` M3).
2. Gabungkan izin `WorkforcePreceptorship: Read` dan `WorkforcePreceptorship: Manage` ke daftar izin role target dan simpan via `POST administrator/setting/role-access/policies`.
3. Catat daftar role yang diperbarui beserta jumlah izin sebelum → sesudah pada bukti eksekusi.

**Acceptance criteria.**

1. Akun Kepala Ruangan IGD dapat membuka menu **Pendampingan Klinis**, melihat tenaga kesehatan di unit IGD, mengunggah PDF bukti asesmen, dan menekan **Nyatakan Mandiri** → status berubah menjadi **Mandiri** (`Independent`).
2. Akun Kepala Ruangan IGD mencoba memanggil `POST .../declare-independent` untuk nakes di unit **Farmasi** → server tetap menolak `403 Forbidden` (isolasi unit `HRD-DEC-087` tetap utuh).

**Verifikasi.** Uji live browser langkah S-12 memakai akun Kepala Ruangan (IGD) + uji negatif lintas unit.

**Risiko.** Hati-hati agar pembaruan policy bersifat *merge* (gabung), bukan menimpa izin lama role Kepala Ruangan.

---

### FIX-HRD-036-02 — Tambah flag kapabilitas aksi kontekstual di backend & terapkan di UI Pendampingan Klinis

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-036-02` |
| **Area** | Backend + Frontend |
| **Jenis perubahan** | Source backend (`DTO` + `Service`) & source frontend (`view`) |
| **Berkas yang diubah** | BE: `LifecycleManagement/DTOs/ClinicalPreceptorshipDtos.cs`, `LifecycleManagement/Services/HrdClinicalPreceptorshipService.cs` (`GetByIdAsync`); FE: `src/components/view/hr/lifecycle/clinical-preceptorship-detail-view.jsx` |
| **Radius dampak** | Layar Detail Pendampingan Klinis (`FE-HRD` Lifecycle). Backward compatible (hanya menambah field boolean baru pada response DTO). |
| **Bergantung pada** | Tidak ada (dapat dikerjakan paralel dengan `FIX-HRD-036-01`) |

**Langkah.**

1. Tambahkan properti `public bool CanChangePreceptor { get; set; }` dan `public bool CanDeclareIndependent { get; set; }` pada `ClinicalPreceptorshipResponse`.
2. Di `HrdClinicalPreceptorshipService.GetByIdAsync`, hitung `isUnitHead = (await GetManagedUnitIdsAsync(user, cancellationToken)).Contains(p.OrganizationUnitId)`; set `CanChangePreceptor = isUnitHead && (p.PreceptorshipStatus is PreceptorAssigned or Accompanied)` dan `CanDeclareIndependent = isUnitHead && p.PreceptorshipStatus == Accompanied`.
3. Di `clinical-preceptorship-detail-view.jsx:12`, ubah kondisi tombol agar memakai `Boolean(info?.canChangePreceptor)` dan `Boolean(info?.canDeclareIndependent)`, dan bila `canManage && info?.preceptorshipStatus === 2 && !info?.canDeclareIndependent`, tampilkan `InformationAlert` informatif bahwa penetapan Mandiri merupakan wewenang Kepala Unit terkait.

**Acceptance criteria.**

1. Staf SDM membuka detail Pendampingan Klinis berstatus `Didampingi` → tombol **Nyatakan Mandiri** dan **Ganti Preceptor** tidak tampil; muncul informasi bahwa tindakan hanya dapat dilakukan oleh Kepala Unit terkait.
2. Kepala Ruangan IGD membuka detail nakes IGD berstatus `Didampingi` → kedua tombol tampil dan berfungsi penuh.

**Verifikasi.** `dotnet build`, unit test `HrdClinicalPreceptorshipService`, `npm run lint:errors`, `npm run build`, dan uji browser dengan 2 akun (SDM vs Kepala Ruangan).

**Risiko.** Rendah.

---

## 5. Urutan pengerjaan

```text
K-036-01 (persetujuan penambahan izin WorkforcePreceptorship)
└── FIX-HRD-036-01   ⛔ TERBLOKIR — menunggu K-036-01

FIX-HRD-036-02   BELUM DIKERJAKAN — boleh dikerjakan sekarang (tanpa dependency)
```

---

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-036-01 | Daftar jabatan kepala unit yang diberi izin `WorkforcePreceptorship: Read, Manage` | (1) Kepala Ruangan & Kepala Instalasi Farmasi / (2) Seluruh kepala unit klinis / (3) Hanya Kepala Ruangan | **Opsi (1)** atau **(2)** | `FIX-HRD-036-01` |

---

## 7. Dokumen hulu yang ikut direvisi

| Dokumen | Bagian | Sekarang | Menjadi |
| --- | --- | --- | --- |
| `contracts/permission-audit-matrix.md` | Pemetaan izin per jabatan | Kepala Ruangan belum tercatat memiliki `WorkforcePreceptorship` | Cantumkan `WorkforcePreceptorship: Read, Manage` untuk Kepala Ruangan / Kepala Unit Klinis sesuai `K-036-01` |

---

## 8. Verifikasi menyeluruh

1. Login sebagai Staf SDM (`yudha`) → buka detail Pendampingan Klinis → pastikan hanya mode baca dan info wewenang Kepala Unit yang tampil (tidak ada tombol yang gagal 403).
2. Login sebagai Kepala Ruangan IGD (`endang`) → buka detail Pendampingan Klinis nakes IGD berstatus `Didampingi` → unggah PDF bukti asesmen & klik **Tetapkan Mandiri** → status berubah menjadi `Mandiri`, riwayat preceptor tertutup rapi pada tanggal mandiri (S-12 PASS).

---

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Rencana dibuat, 2 perbaikan (`FIX-HRD-036-01` menunggu `K-036-01`) | `diagnose-module-issue` |
| 2026-12-11 | Disetujui pemilik (`K-036-01` = Opsi 1); `FIX-HRD-036-02` (BE+FE) selesai & lulus unit test/build; `FIX-HRD-036-01` menunggu server lokal aktif / otorisasi tulis Akses Role DB | `build-module-backend` & `build-module-frontend` |
