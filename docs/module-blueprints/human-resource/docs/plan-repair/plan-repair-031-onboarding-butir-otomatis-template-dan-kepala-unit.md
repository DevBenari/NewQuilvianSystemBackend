# PLAN-REPAIR-031 — Onboarding tidak bisa "Siap Kerja": butir otomatis template tak dinilai dan kepala unit belum ada

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Penerimaan & Onboarding › Onboarding Pegawai |
| Ditemukan saat | Uji create berurutan Siklus Kepegawaian, langkah S-10/S-14 (ONB-2026-000001..000003) |
| Planning asal | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) |
| Repository terdampak | NewQuilvianSystemBackend (M1); data dev (M2, M3) |
| Status | Selesai, lulus uji ulang 11 Desember 2026 — M1 kode; M2–M4 data/izin dev atas persetujuan pengguna |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Butir "Hasil MCU pra-kerja dinyatakan laik kerja" dan "Perjanjian kerja ditandatangani" (template TPL-ONB-GEN) tidak pernah selesai walau MCU Laik dan kontrak sah; butir otomatis tidak boleh dicentang manual → kasus tidak bisa "Siap Kerja" | P0 | "Periksa Butir Otomatis" menilai semua butir otomatis menurut sumbernya (ContractSigned / FitnessClearance), bukan hanya butir bawaan sistem | ✅ |
| M2 | Butir peran Kepala Unit (atasan langsung, preceptor, orientasi unit, SOP, kompetensi) tidak bisa dikerjakan siapa pun untuk kasus IGD dan Farmasi | P0 (data) | Penempatan kepala unit (Secondary, managerial) ditambahkan: apt. Wulan Sari Dewi → Departemen Farmasi; Ns. Endang Purwanti → IGD (merangkap sementara) | ✅ |
| M3 | Kepala Ruangan dan Kepala Instalasi Farmasi tidak punya izin `WorkforceOnboardingCase` sama sekali, sehingga kepala unit tidak bisa membuka kasus | P0 (konfigurasi) | Tambah izin `WorkforceOnboardingCase: Read, CompleteItem` untuk kedua jabatan lewat Akses Role | ✅ |
| M4 | Butir "pilih pegawai" (atasan langsung, preceptor) menampilkan "Anda tidak memiliki akses…" untuk kepala unit: dropdown memakai `master-data/employees/options` yang butuh `Employee:Read` | P0 (konfigurasi) | Tambah `Employee:Read` ke Kepala Ruangan & Kepala Instalasi Farmasi (disetujui pengguna). Saran lanjutan: daftar pegawai khusus butir onboarding agar kepala unit tidak perlu akses master pegawai | ✅ |

**Ringkasan: 4 dari 4 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Butir otomatis dari template tidak pernah dinilai

- **Gejala:** sesudah MCU Laik (S-07) dan kontrak Aktif + pindaian (S-13), dua butir template tetap "Belum" di ketiga kasus, sementara butir sistem yang setara sudah selesai.
- **Bukti:** query `HrdOnboardingCaseItem` ONB-2026-000001: `Hasil MCU pra-kerja…` ItemKind 3 (Otomatis), AutomaticSource 2, SystemItemCode `null`, status 1; `Pemeriksaan Kelaikan Medis / MCU Pra-Kerja` SystemItemCode `FITNESS_CLEARANCE`, status 2.
- **Penyebab:** `LifecycleManagement/Services/HrdOnboardingCaseService.cs` `CheckAutomaticItemsAsync` (HEAD baris ±1197 dan ±1231) memakai `FirstOrDefault(i => i.SystemItemCode == …)`, jadi hanya butir sistem yang dinilai. Butir otomatis buatan layar Template Onboarding (sumber "Kontrak ditandatangani"/"Hasil kelaikan kerja (MCU)") tidak punya `SystemItemCode`, dan `CompleteItemAsync` menolak butir otomatis dicentang manual (VR-ONB-06). Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat baru sudah hadir, kontrak sudah ditandatangani, MCU laik — tetapi SDM tidak pernah bisa mengesahkan "Siap Kerja" karena dua butir otomatis menggantung.
- **Perbaikan:** penilaian kontrak dan MCU berlaku untuk setiap butir yang `SystemItemCode`-nya cocok **atau** `ItemKind = Automatic` dengan `AutomaticSource` yang sesuai; data kontrak/MCU dibaca sekali lalu diterapkan ke semua butir terkait.
- **Berkas:** `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdOnboardingCaseService.cs`.

### M2 — Unit IGD dan Farmasi tanpa kepala unit

- **Gejala:** butir peran Kepala Unit tampil terkunci; aturan "tanpa bypass HRD" (`HrdOnboardingCaseService.cs:946-951`, HRD-DEC-086) hanya mengizinkan kepala unit dari unit kasus.
- **Bukti:** `WfpOrganizationAssignment` managerial aktif hanya ada untuk Instalasi Rawat Inap (Endang, dr. Rendy).
- **Penyebab:** data master — kepala unit ditentukan dari penempatan `IsManagerialAssignment` (`ResolveManagerialUnitScopeAsync`), dan IGD/Farmasi belum punya.
- **Perbaikan (disetujui pengguna 11 Des):** dua penempatan Secondary managerial dibuat lewat endpoint Penempatan Organisasi: `935b85a3-…` (Wulan Sari Dewi, Departemen Farmasi, mulai 1 Des 2026) dan `30bbeb4a-…` (Endang, IGD, mulai 10 Des 2026). Bisa dicabut lewat penonaktifan penempatan.

### M3 — Kepala unit tanpa izin kasus onboarding

- **Bukti:** `SysAccessPolicy` Kepala Ruangan (Keperawatan) & Kepala Instalasi Farmasi (Farmasi): tidak ada `WorkforceOnboardingCase`; hanya `WorkforceProbation: Read, Submit`.
- **Perbaikan (disetujui pengguna 11 Des):** daftar izin lama dibaca dari DB lalu digabung dan disimpan lewat `POST administrator/setting/role-access/policies`: Kepala Ruangan 42→44→45, Kepala Instalasi Farmasi 32→34→35 (termasuk `Employee:Read` untuk M4). Berlaku juga untuk Kepala Ruangan lain (mis. Ns. Rina Marlina).

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Periksa Butir Otomatis ONB-2026-000001..3 (backend `%TEMP%\qbe-skc-1211b`) | 4 butir otomatis selesai per kasus | **3/3 PASS** — "Hasil MCU pra-kerja…" & "Perjanjian kerja ditandatangani" kini Selesai dengan catatan hasil |
| 2 | Build backend cepat | 0 error | **Lulus** (3 mnt 3 dtk) |
| 3 | Butir Kepala Unit oleh Endang (IGD) & apt. Wulan Sari Dewi (Farmasi) | 19/19 butir per kasus | **3/3 PASS** (atasan: Endang / Wulan Sari Dewi; preceptor: Dimas Kurniawan / Inez Fatiha) |
| 4 | S-14 Nyatakan Siap Kerja (yudha) | Status Siap Kerja | **3/3 PASS** — ONB-2026-000001..3 Siap Kerja |

Catatan minor terkait: label dialog butir template "Penunjukan preceptor" tertulis "Pegawai / Atasan Langsung" (label preceptor hanya untuk butir sistem `PRECEPTOR_ASSIGNED`).
