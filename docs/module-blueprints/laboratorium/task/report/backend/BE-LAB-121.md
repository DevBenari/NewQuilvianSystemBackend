# Laporan Perubahan Backend — `BE-LAB-121`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-121` |
| Judul | Pilihan penerima setelan batas waktu kritis (`GET …/lab-critical-sla-versions/recipient-options`) |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20b` (susulan) |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.8a |
| Trace | `FR-25.12`; `F23-6`; `LAB-DEC-339` (decisions rev 157), `LAB-DEC-327` |
| Contract version | `LAB-API-v1` **`r54`** bagian 49 — `approved` 2026-12-14 |
| Dependency | `BE-LAB-115` (setelan batas waktu berversi, pemeriksaan keberadaan penerima saat pengajuan `VAL-198`) |
| Klasifikasi | `LIGHT` — satu endpoint baca aditif, tanpa migration, tanpa izin baru |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`: `LabCriticalSlaDtos.cs`, `LabCriticalSlaService.cs`, `LabCriticalSlaController.cs`; dokumen blueprint `laboratorium` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `e0f4ee63` (branch `yoga`) + working tree |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai**. Build lulus, harness 12/12, empat mutasi kontrol negatif tertangkap (9 uji gagal saat terpasang), source dipulihkan identik; HTTP devYoga lulus 2026-12-14 lewat UAT layar `FE-LAB-73` dengan akun asli (bagian 5) |

---

## 1. Masalah yang diperbaiki

`r53` 48.3 meminta pemilih penerima setelan memakai *endpoint pilihan admin berizin yang sudah ada*. Saat `FE-LAB-73`
dikerjakan ternyata tidak ada endpoint seperti itu yang dapat dipakai pengusul setelan: pilihan departemen/jabatan HR
dijaga `Organization : Read` (di devYoga hanya Manajer HR dan Manajer Finance), dan tidak ada pilihan yang mengembalikan
id akun pengguna. Pemilik modul memilih *"Endpoint pilihan Lab (Recommended)"* (`LAB-DEC-339`) — Laboratorium
menyediakan pilihannya sendiri, sehingga data HR tidak dibuka ke jabatan Lab.

## 2. Proses bisnis

Pengusul setelan (`LabCriticalSla : Update`) mengisi penerima tiap tingkat eskalasi. Untuk itu layar meminta
`GET …/recipient-options?kind=Position|User&search=…`:

1. **Jabatan** — jabatan aktif dan tidak terhapus yang departemennya aktif dan tidak terhapus; nama `Departemen — Jabatan`.
2. **Pengguna** — akun aktif; nama tampilan, atau nama pengguna bila nama tampilan kosong.

Nama itu sama persis dengan nama yang disalin `ProposeAsync` saat pengajuan, dan aturan saringnya sama dengan pemeriksaan
keberadaan `VAL-198`, sehingga pilihan apa pun yang ditawarkan pasti lolos saat diajukan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`LabCriticalSlaService.ProposeAsync` (penyalinan nama dan pemeriksaan keberadaan penerima), `LabCriticalSlaController`
(pola atribut izin), `MstPosition`/`MstDepartment` (`IsActive`, `IsDelete`), `ApplicationUser` (`IsActive`, `DisplayName`),
pilihan organisasi HR (`Organization : Read`) dan pilihan karyawan/dokter (id pegawai, bukan id akun).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `DTOs/LabCriticalSlaDtos.cs` | `LabCriticalSlaRecipientOptionQuery` (`Kind?`, `Search?`, `PageNumber = 1`, `PageSize = 25`); `LabCriticalSlaRecipientOptionResponse` (`Kind`, `DepartmentId?`, `PositionId?`, `UserId?`, `Name`, `DepartmentName?`, `PositionName?`, `UserName?`) |
| `Services/LabCriticalSlaService.cs` | `GetRecipientOptionsAsync`: `kind` wajib (`422` *"Pilih jenis penerima."*), normalisasi halaman (di luar 1..100 → 25), cari tanpa beda huruf besar-kecil, urut nama lalu id, `PagedResult` |
| `Controllers/LabCriticalSlaController.cs` | `[HttpGet("recipient-options")]` sesudah `GetById`, `[AccessPermission("LabCriticalSla", "Update")]`; `422` dari `LabCriticalBoundValidationException`; komentar biasa, tanpa `<summary>` (aturan Swagger repository) |

### 3.3 Aturan yang dikodekan

| Aturan | Kode |
| --- | --- |
| Jabatan aktif di departemen aktif | `p.IsActive && !p.IsDelete && p.Department.IsActive && !p.Department.IsDelete` — sama dengan `VAL-198` |
| Pengguna aktif | `u.IsActive` |
| Nama sama dengan salinan pengajuan | `Truncate($"{DepartmentName} — {PositionName}")`; pengguna `DisplayName ?? UserName ?? Id` |
| Jenis wajib | `Kind` kosong atau di luar `Position`/`User` → `LabCriticalBoundValidationException` → `422` |

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| Kontrak | `r54` bagian 49 — aditif; status endpoint di tabel 49.2 kini **Tersedia** |
| Database | Nol migration, nol tulis |
| Izin | Aksi `LabCriticalSla : Update` yang sudah ada; `LAB-PERM-v1` rev 22 tidak berubah. Pembaca setelan tidak memerlukannya — nama penerima ada di respons versi |
| Data yang terbuka | Hanya nama jabatan/departemen dan nama tampilan/nama pengguna akun aktif; tanpa email di respons |

### 3.5 Delta terhadap rancangan

Tidak ada. Endpoint dirancang dalam opsi yang dipilih pemilik modul; bentuknya ditulis lebih dulu di `r54` bagian 49
sebelum kode.

## 4. Dokumentasi endpoint

`GET api/v1/health-services/laboratory-management/lab-critical-sla-versions/recipient-options` — kueri `kind`, `search?`,
`pageNumber`, `pageSize`; respons `ApiResponse<PagedResult<LabCriticalSlaRecipientOptionResponse>>`; `200`, `401`, `403`,
`422`. Rincian di `api-contract.md` bagian 49.2.

## 5. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Build backend (`-p:RunAnalyzers=False`) | Lulus, 0 error; nol warning dari berkas `LabCriticalSla*` |
| Harness S121 (xUnit + SQLite, scratchpad) | **12/12** — jabatan aktif di departemen aktif dengan nama dan urutan; pengguna aktif dengan cadangan nama pengguna; cari tanpa beda huruf ×5; pengguna nonaktif tidak muncul di pencarian; `kind` kosong/tak sah ditolak; halaman 500 → 25; **setiap opsi lolos `ProposeAsync` dengan nama tersimpan identik**; controller `200`/`422` + atribut izin `LabCriticalSla`/`Update` dan rute `recipient-options` |
| Kontrol negatif | M1 saring departemen dicabut, M2 `IsActive` pengguna dicabut, M3 format nama diubah, M4 pemeriksaan jenis dimatikan → **9 uji gagal** (3 uji cari pengguna tetap lulus, sesuai harapan). Dipulihkan dengan `writeFileSync`: `cmp` identik, nol penanda `MUT-`, build ulang lulus, harness 12/12 |
| Konsumen layar | `FE-LAB-73` E2E 7/7 terhadap API tiruan berbentuk DTO ini (`kind=Position` dan `kind=User` terkirim, badan pengajuan memuat id dari opsi) |
| HTTP devYoga 2026-12-14 (backend lokal `Runtime__Role=Web`, `Seeders__ContinueOnFailure=true` karena tabel Pengadaan `MstProcurementContractTypeRule` belum ada di devYoga — bukan Lab) | **Lulus** lewat layar `FE-LAB-73`, akun dr. Nabila (DPJP Lab, sesudah +`LabCriticalSla` Read/Update) dan dr. Bima (Kepala Instalasi): `kind=Position` dan `kind=User` `200`; `search=kepala instalasi` → 2 butir (Laboratorium, Radiologi); `search=bima` → 1 butir (*dr. Bima Prasetya, Sp.PK*). Penerima tersimpan: jabatan dengan `DepartmentId`+`PositionId`, pengguna dengan `UserId`, `NameSnapshot` identik dengan nama opsi |

## 6. Risiko dan catatan untuk task berikutnya

- Pengguna aktif mencakup seluruh akun aktif rumah sakit, bukan hanya staf Lab — sesuai `PenerimaUser` di `r53` 48.3
  (dokter pemesan dan penanggung jawab bisa dari unit lain).
- Bila kelak HR membuka pilihan organisasi berizin yang setara, endpoint ini boleh tetap dipakai; keputusan penggantian
  ada di pemilik modul.

## 7. Handoff

`FE-LAB-73` memakai endpoint ini lewat registri `useSelectResource` (`labCriticalSlaPositionRecipients`,
`labCriticalSlaUserRecipients`). Tidak ada sisa verifikasi.
