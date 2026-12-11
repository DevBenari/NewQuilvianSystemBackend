# ISSUE-035 — Berkas Serah Terima Pekerjaan (S-37) tidak pernah terbentuk karena Master Template Offboarding kosong dan belum punya layar pengelola

```yaml
issue_id: ISSUE-HRD-035
module_id: human-resource
submodule: null
layar: "Pemberhentian & Pensiun — Serah Terima Pekerjaan (Handover) dan Pengunduran Diri (Handoff)"
sumber_laporan: "PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md bagian 10.1 langkah S-37 dan bagian 10.3 butir C (11 Desember 2026)"
tanggal_issue: "2026-12-11"
status: TERBUKA
keparahan_tertinggi: Blocker
source_sha_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
source_sha_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
rencana_perbaikan: ../plan-repair/plan-repair-035-serah-terima-pekerjaan-tidak-terbentuk-template-kosong.md
```

---

## 1. Ringkasan

Layar **Serah Terima Pekerjaan** (`HandoverListView`) selalu kosong dan tidak dapat diuji pada langkah S-37 meskipun pengunduran diri pegawai sudah disetujui dan dilakukan handoff. Akar penyebabnya adalah proses handoff hanya membentuk berkas serah terima (`WfpOffboardingChecklist`) bila menemukan template aktif pada tabel `MstOffboardingTemplate`, padahal tabel tersebut kosong dan aplikasi belum memiliki endpoint maupun layar untuk mengelola **Master Template Offboarding**. Selain itu, pada jalur **Pensiun** dan **PHK**, proses handoff/inisiasi belum pernah membuat berkas serah terima pekerjaan sama sekali. Perbaikan membutuhkan keputusan pemilik apakah sistem memakai **Master Template Offboarding** (CRUD backend + frontend), **checklist serah terima bawaan** ketika template kosong, atau keduanya secara bertahap.

---

## 2. Laporan asli

| No. laporan | Keluhan pelapor | Lampiran / rujukan |
| --- | --- | --- |
| 10.3-C | Serah Terima Pekerjaan (S-37) tidak pernah terbentuk: `ResignationLifecycleHandoffService` hanya membuat checklist bila ada `MstOffboardingTemplate`, tetapi tabel tersebut kosong dan tidak ada layar maupun endpoint pengelolanya. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` bagian 10.1 langkah S-37 dan bagian 10.3 butir C |

---

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-035-01` | 10.3-C | Handoff pengunduran diri melewati pembuatan berkas serah terima saat `MstOffboardingTemplate` kosong | `BUG` | Backend | Blocker | `SUDAH-VERIFIKASI` | `FIX-HRD-035-01` |
| `ISS-HRD-035-02` | 10.3-C | Entitas `MstOffboardingTemplate` dan `MstOffboardingTemplateTask` belum memiliki controller API maupun layar master di frontend | `MISSING` (`DESIGN_CHANGE` / kelengkapan modul) | Backend + Frontend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-035-02`, `FIX-HRD-035-03` |
| `ISS-HRD-035-T1` | Tambahan | Jalur Pensiun (`RetirementService.HandoffAsync`) dan PHK (`EmployeeSeparationService.InitiateSeparationAsync`) belum pernah membuat `WfpOffboardingChecklist` | `BUG` / `PERLU_KONFIRMASI` | Backend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-035-04` |

---

## 4. Rincian per temuan

### ISS-HRD-035-01 — Handoff pengunduran diri melewati pembuatan berkas serah terima saat `MstOffboardingTemplate` kosong

| | |
| --- | --- |
| **No. laporan** | 10.3-C (bagian pertama) |
| **Jenis** | `BUG` |
| **Area** | Backend (`LifecycleManagement`) |
| **Keparahan** | Blocker |
| **Status bukti** | `SUDAH-VERIFIKASI` pada source backend commit `c619a867` |
| **Perbaikan** | `FIX-HRD-035-01` |

**Apa yang terjadi.** Petugas SDM menjalankan handoff atas pengunduran diri pegawai yang sudah disetujui. Sistem membalas sukses dan membuat data Pemisahan Pegawai (`SEP-...`) serta Exit Clearance (`EXC-...`), tetapi diam-diam **tidak membuat berkas Serah Terima Pekerjaan** (`OFB-...`). Ketika petugas atau atasan membuka menu **Serah Terima Pekerjaan**, daftarnya tetap kosong sehingga tugas serah terima tidak bisa ditambahkan, diserahkan, maupun diverifikasi.

**Kenapa terjadi.**

Rantai sebab:
- Layar **Serah Terima Pekerjaan** (`src/components/view/hr/separation/handover-list-view.jsx`) membaca data dari `GET api/v1/corporate/human-resource/lifecycle-management/handovers` (`OffboardingHandoverController.cs:43`), yang menarik data dari tabel `WfpOffboardingChecklist` (`OffboardingHandoverService.cs:53`).
- ← Sebab langsung: satu-satunya kode yang menambahkan baris ke `_dbContext.WfpOffboardingChecklists` adalah `Areas/Corporate/HumanResource/LifecycleManagement/Services/ResignationLifecycleHandoffService.cs:96-174`. Pada baris 110, pembuatan `WfpOffboardingChecklist` dibungkus `if (template != null)`. Jika `ResolveTemplateAsync` mengembalikan `null`, seluruh blok dilewati begitu saja dan pesan hanya mencatat *"Checklist belum dibuat karena template tidak tersedia atau tidak dipilih"* (baris 243).
- ← Fakta penting skema: pada `WfpOffboardingChecklist.cs:14` (`public Guid? OffboardingTemplateId { get; set; }`) dan `WfpOffboardingTask.cs:13` (`public Guid? OffboardingTemplateTaskId { get; set; }`), keduanya **sudah nullable** sehingga pembuatan checklist tanpa template sebenarnya tidak membutuhkan perubahan skema database (tanpa migration).
- ← Akar: penulis `ResignationLifecycleHandoffService` mengasumsikan `MstOffboardingTemplate` sudah selalu terisi, tetapi tidak menyediakan fallback checklist standar ketika template belum dibuat.

Potongan kode (`Areas/Corporate/HumanResource/LifecycleManagement/Services/ResignationLifecycleHandoffService.cs:96-114`):

```csharp
if (request.CreateOffboardingChecklist)
{
    var template = await ResolveTemplateAsync(
        resignation,
        request.OffboardingTemplateId,
        cancellationToken);

    if (request.OffboardingTemplateId.HasValue && template == null)
    {
        return ResignationServiceResult<ResignationHandoffResponse>.Fail(
            StatusCodes.Status400BadRequest,
            "Offboarding template tidak ditemukan atau tidak aktif.");
    }

    if (template != null)
    {
```

**Apakah ini menyimpang dari desain?** Ya (`BUG` operasional). Modul Serah Terima Pekerjaan sudah memiliki layar lengkap (tambah tugas, serahkan tugas, verifikasi atasan, dan selesaikan checklist di `OffboardingHandoverController.cs`), tetapi alur operasional tidak pernah bisa dimasuki.

**Dampak nyata.** Contoh: seorang Kepala Ruangan mengundurkan diri per 11 Januari 2027. Rumah sakit perlu memastikan serah terima jadwal dinas, berkas pasien rawat inap, kunci lemari obat/ruangan, dan laporan unit tercatat rapi sebelum hari terakhir kerja. Tanpa berkas serah terima, kepala instalasi tidak punya tempat memverifikasi penyerahan pekerjaan di sistem.

**Rekomendasi.** Sediakan fallback checklist serah terima bawaan di `ResignationLifecycleHandoffService` (dengan butir standar seperti serah terima tugas unit, dokumen kerja, dan inventaris unit, plus tetap bisa ditambah manual lewat `POST handovers/{id}/tasks`) apabila `MstOffboardingTemplate` tidak ditemukan — dan kombinasikan dengan layar Master Template Offboarding (lihat `ISS-HRD-035-02`) sesuai keputusan pemilik `K-035-01`.

---

### ISS-HRD-035-02 — Entitas `MstOffboardingTemplate` dan `MstOffboardingTemplateTask` belum memiliki API maupun layar master

| | |
| --- | --- |
| **No. laporan** | 10.3-C (bagian kedua) |
| **Jenis** | `MISSING` (kelengkapan fitur sesuai tabel yang sudah dibuat di DB) |
| **Area** | Backend + Frontend |
| **Keparahan** | High |
| **Status bukti** | `SUDAH-VERIFIKASI` pada seluruh source backend `c619a867` dan frontend `2bd11a4f3` |
| **Perbaikan** | `FIX-HRD-035-02`, `FIX-HRD-035-03` |

**Apa yang terjadi.** Model dan tabel database `MstOffboardingTemplate` (`LifecycleManagement/Models/MstOffboardingTemplate.cs`) serta `MstOffboardingTemplateTask` (`MstOffboardingTemplateTask.cs`) sudah ada di database dan sudah dibaca oleh `ResignationLifecycleHandoffService.cs:279`, tetapi pencarian di seluruh repository backend maupun frontend memastikan **tidak ada satu pun controller, service CRUD, atau halaman UI** untuk membuat, mengubah, atau mengaktifkan template offboarding.

**Kenapa terjadi.** Model tabel sudah dibuat pada fase awal skema `LifecycleManagement`, tetapi task controller dan layar masternya tertinggal (berbeda dengan **Template Onboarding** yang sudah punya `HrdOnboardingTemplateController` dan layar UI).

**Apakah ini menyimpang dari desain?** Ya — tabel master dan resolver-nya sudah dirancang untuk dipakai SDM agar butir serah terima dapat dibedakan menurut jenis pemberhentian (`Resignation`, `Retirement`, `Termination`, `General`) dan unit kerja (mis. unit klinis vs non-klinis).

**Dampak nyata.** Admin SDM rumah sakit tidak dapat menyusun daftar serah terima standar untuk unit klinis (mis. serah terima logbook kompetensi/pasien) versus unit keuangan (mis. serah terima kas kecil) tanpa akses langsung ke database.

**Rekomendasi.** Bangun controller + service CRUD `OffboardingTemplate` (mengikuti pola `HrdOnboardingTemplateController`) dan layar master **Template Offboarding** di bawah menu Master Data / Pemberhentian & Pensiun (bergantung keputusan `K-035-01`).

---

## 5. Tanya-jawab pelapor

> **T:** Untuk temuan C (Serah Terima Pekerjaan), pilih buat layar master Template Offboarding atau checklist serah terima bawaan bila template kosong?
>
> **J:** Rekomendasi terbaik adalah **menggabungkan keduanya secara bertahap (Opsi A)**:
> 1. **Tahap 1 (`FIX-HRD-035-01`, cepat, tanpa migration):** tambahkan checklist serah terima bawaan saat template kosong + endpoint inisiasi manual dari pemisahan aktif, supaya alur Serah Terima Pekerjaan (S-37) **langsung bisa dipakai tanpa blokir** meskipun admin belum mengisi master template.
> 2. **Tahap 2 (`FIX-HRD-035-02` & `FIX-HRD-035-03`):** sediakan API & layar **Master Template Offboarding** agar RS bisa mengkustomisasi daftar tugas serah terima per jenis pemberhentian dan per unit (sehingga bila template aktif tersedia, sistem otomatis memakai template RS dan tidak lagi memakai daftar bawaan).

---

## 6. Temuan tambahan

### ISS-HRD-035-T1 — Jalur Pensiun dan PHK belum membentuk berkas Serah Terima Pekerjaan

| | |
| --- | --- |
| **No. laporan** | Tambahan (ditemukan saat menelusuri `RetirementService.cs:512-605` dan `EmployeeSeparationService.cs:22-123`) |
| **Jenis** | `BUG` / `PERLU_KONFIRMASI` |
| **Area** | Backend (`LifecycleManagement` & `EmployeeRelationManagement`) |
| **Keparahan** | Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `RetirementService.cs:551-602` dan `EmployeeSeparationService.cs:75-120` |
| **Perbaikan** | `FIX-HRD-035-04` |
| **Kenapa dicantumkan** | Hanya `ResignationLifecycleHandoffService` yang memanggil pembuatan `WfpOffboardingChecklist`. Pegawai yang pensiun (mis. Apoteker Penanggung Jawab) atau di-PHK juga dapat memerlukan serah terima pekerjaan sebelum hari terakhir bekerja. |

---

## 7. Pertanyaan dan keputusan yang dibutuhkan

**Untuk pelapor:** Tidak ada.

**Untuk pemilik:**

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-035-01 | Cara penyelesaian Serah Terima Pekerjaan ketika `MstOffboardingTemplate` kosong | **(A) Keduanya bertahap** (checklist bawaan saat kosong + layar Master Template Offboarding) / **(B) Hanya layar Master Template** / **(C) Hanya checklist bawaan** | **Opsi (A)** — checklist bawaan langsung membuka blokir S-37, dan layar Master Template memberi fleksibilitas operasional RS untuk go-live | `FIX-HRD-035-01`, `FIX-HRD-035-02`, `FIX-HRD-035-03` |
| K-035-02 | Apakah jalur **Pensiun** dan **PHK** juga otomatis membuat berkas Serah Terima Pekerjaan (atau opsional lewat tombol "Buka Serah Terima" di layar Handover)? | (1) Otomatis untuk Resign & Pensiun, opsional tombol manual untuk PHK / (2) Otomatis untuk ketiganya / (3) Hanya Resign | **Opsi (1)** — Pensiun hampir selalu punya serah terima jabatan/pekerjaan, sedangkan pada PHK mendadak (mis. pelanggaran berat) serah terima bisa dibuat opsional sesuai kebutuhan HR | `FIX-HRD-035-04` |

---

## 8. Catatan pola

- Pola berulang: tabel master sudah dibuat di EF Core (`MstOffboardingTemplate`), lalu dipakai oleh service transaksi (`ResignationLifecycleHandoffService`), tetapi endpoint CRUD dan layar UI masternya lupa didaftarkan — kondisi yang sama pernah terjadi pada data master lain saat uji operasional.
- Pencegahan: setiap kali service transaksi bergantung pada tabel `Mst*`, pastikan minimal (a) endpoint & layar CRUD masternya tersedia, atau (b) ada jalur fallback operasional yang terdokumentasi dan diuji.

---

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Dokumen issue dibuat dari temuan S-37 / 10.3 butir C dan verifikasi source BE+FE | `diagnose-module-issue` |
