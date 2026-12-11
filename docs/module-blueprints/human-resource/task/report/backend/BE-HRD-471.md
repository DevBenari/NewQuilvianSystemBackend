# Laporan Perubahan Backend — `BE-HRD-471`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-HRD-471` |
| Judul | Daftar dinas luar dengan batas tanggal tidak lagi `500` |
| Slice | `A52-B` / `MVP-77` · `EPIC HRD-133` (perbaikan temuan T1 `FE-HRD-417`) |
| Roadmap | `roadmap/backend-roadmap.md` bagian 38, kartu `BE-HRD-471` |
| Trace | `FR-PK-036`; `HRD-DEC-252`; `AT-HRD-PK-50`, `AT-HRD-PK-55` |
| Contract version | `v31` — API 37.5 dan daftar HR dinas luar; tanpa perubahan bentuk request/response |
| Dependency | Kontrak `v31` ✅ |
| Klasifikasi | `SMALL` — satu method service (batas tanggal), satu kelas uji baru; tanpa entity, kolom, endpoint, maupun migration |
| Task mode | `BACKEND` (keputusan pengguna 2 Desember 2026: tindak lanjut T1/T2 dibuatkan task lewat pass blueprint, "lanjutkan sampai selesai") |
| Model | Claude Opus 5.5 |
| Source acuan | Backend `5eb38bcb` (branch `yoga`); `OfficialDutyRequestService.cs` tidak berubah sejak `4d2c0162` (manifest) — impact scan bersih |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — 3/3 acceptance criteria terpenuhi (harness + API backend lokal ke devYoga) |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `HumanResource` / `AttendanceManagement` |
| Keberlakuan | `TOUCHED LEGACY` — `OfficialDutyRequestService.GetPagedAsync` (batas tanggal) |
| QBE yang berlaku | `QBE-SVC-001` (aturan tetap di service). Tanpa entity/tabel/controller baru, sehingga `QBE-NAM-001`, `QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002`, `QBE-PERM-001` tidak tersentuh |
| Sumber governance | `AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`; `CLAUDE.md` backend |
| Wewenang terpisah | Implementasi source ✅; migration ✖ (tidak diperlukan); eksekusi database langsung ✖ (data uji ditulis lewat layar/API atas izin `FE-HRD-417`) |

---

## 1. Cara kerja sesudah perubahan

Contoh: Gilang membuka Layanan Mandiri → Dinas Luar. Layar meminta daftar bulan ini (`fromDate=2026-12-01`, `toDate=2026-12-31`).

| Sebelum | Sesudah |
| --- | --- |
| Server membentuk batas `2026-12-01 00:00` dan `2026-12-31 23:59:59.9999999` tanpa zona (`DateTimeKind.Unspecified`). Npgsql menolak nilai itu untuk kolom `timestamp with time zone` → `500`. Daftar ESS selalu gagal; daftar HR gagal begitu tanggal diisi | Tanggal dibaca sebagai tanggal kalender WIB. Batas awal = 1 Des 00.00 WIB = 30 Nov 17.00 UTC; batas akhir eksklusif = 1 Jan 00.00 WIB = 31 Des 17.00 UTC, keduanya `DateTimeKind.Utc` → `200` |
| Seandainya tidak gagal, batasnya berpatokan tengah malam UTC: surat tugas 1 Jan 2027 05.00 WIB ikut terhitung Desember; surat tugas yang berakhir 1 Des 06.00 WIB tidak masuk Desember | Surat tugas tampil bila rentangnya beririsan dengan rentang tanggal WIB yang diminta |

Tanpa tanggal, kueri tidak berubah.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/AttendanceManagement/Services/OfficialDutyRequestService.cs` | `WibOffset` + `WibMidnightUtc(DateOnly)` (pola `AttendanceDeviceIncidentService`); `GetPagedAsync`: `EndAt >= WibMidnightUtc(StartDate)` dan `StartAt < WibMidnightUtc(EndDate + 1)`. Berlaku untuk daftar HR dan ESS (`GetPagedForSelfAsync` memanggil `GetPagedAsync`) |
| `Tests/QuilvianSystemBackend.HumanResourceTests/AcceptanceTestIndex.md` | Baris kelas `OfficialDutyDateRangeTests` |
| `Tests/QuilvianSystemBackend.HumanResourceTests/OfficialDutyDateRangeTests.cs` (baru) | Empat uji: rentang Desember WIB memuat surat beririsan dan menolak yang di luar; batas akhir eksklusif tengah malam WIB; satu batas atau tanpa batas; daftar ESS memakai batas yang sama |

Line ending CRLF berkas service dipertahankan (754/754 baris).

## 3. Verifikasi

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Build salinan proyek uji HR (ikut membangun `QuilvianSystemBackend.csproj`) | 0 error, 616 warning (tidak ada dari berkas yang disentuh), 3 menit 22 detik | `PASS` | `build471.log` di scratchpad sesi |
| `OfficialDutyDateRangeTests` + `OfficialDutySelfServiceTests` | 11/11 lulus (4 baru + 7 uji ESS `BE-HRD-467` yang juga menyaring tanggal) | `PASS` (AC2, AC3 sisi harness) | keluaran `dotnet test` |
| Kontrol negatif: batas diganti tengah malam UTC (perilaku lama tanpa penolakan Npgsql) | 2/4 uji baru gagal (rentang Desember, daftar ESS); sumber dipulihkan dengan mtime baru, hash SHA-256 sama (`9dd2ddbb…`), build ulang, 11/11 lulus lagi (diulang lagi sesudah uji baseline regresi: 11/11) | `PASS` | keluaran `dotnet test` |
| Regresi penuh proyek uji HR | 525/528 lulus (baseline `BE-HRD-468` 480 + uji yang ditambahkan sesudahnya + 4 uji baru), 20 menit 6 detik. Tiga gagal: `WorkflowEscalationAndBulkFlagSchemaTests.Migration_hanya_menambah_dua_kolom_fk_dan_index_dengan_down_yang_membalik`, `WorkflowGenericEndpointGuardTests.Permohonan_saya_mencocokkan_akun_pemohon_dan_menandai_milik_modul`, `WorkflowGenericEndpointGuardTests.Detail_memuat_isModuleManaged` — ketiganya **juga gagal pada source `HEAD` tanpa perubahan task ini** (dijalankan ulang sesudah `OfficialDutyRequestService.cs` dikembalikan ke `HEAD`: 0/3 lulus), tidak menyentuh dinas luar; berasal dari perubahan workflow di luar task | `PASS` (tanpa regresi baru) | `regresi471.log` di scratchpad sesi |
| QBE `Strict` atas 2 berkas | 0 violation, 0 review, `PASS`. Probe `TrxZzzQbeProbe471` (ber-`[Table]`) terdeteksi `QBE-NAM-001` lalu dihapus | `PASS` | keluaran checker |
| API backend lokal (build ini) ke devYoga, superadmin: `GET …/attendance-management/official-duties` tanpa tanggal, `startDate=2026-12-01&endDate=2026-12-31`, `startDate=endDate=2026-12-01`, hanya `startDate=2026-11-01`, hanya `endDate=2026-11-30` | Semua `200`; `UJI-A52-417/ST/001` (1 Des 08.00–12.30 WIB) tampil pada empat saringan pertama dan tidak pada `endDate=2026-11-30`. Sebelum perbaikan, kueri yang sama `500` (`FE-HRD-417` T1) | `PASS` (AC1 HR, AC3 Npgsql nyata) | keluaran `t1.mjs` |
| Layar ESS Dinas Luar (gilang, dev 3710, data asli) | Daftar bulan ini tampil tanpa galat API; ajukan `UJI-A52-471/ST/002` (3 Des) + lampiran, unduh `lampiran-attendance-official-duty.pdf` (29 bita), batal dengan alasan → "Dibatalkan" (DB `Cancelled`, `IsCancel`) | `PASS` (AC1 ESS) | laporan `FE-HRD-423` bagian 6; `bukti/55-ess-dinas-luar-*.png` |

Startup backend lokal memakai `Seeders__ContinueOnFailure=true` (seeder Pengadaan gagal `42P01`, migration modul lain tertunda); "Permission registry valid" tetap tercatat.

### Acceptance criteria

| AC | Status | Bukti |
| --- | --- | --- |
| 1. Daftar HR dan ESS dengan tanggal → `200` pada PostgreSQL | ✅ | API devYoga (HR) dan layar ESS gilang |
| 2. Batas mengikuti tanggal WIB | ✅ | `OfficialDutyDateRangeTests` + kontrol negatif |
| 3. Parameter ber-`DateTimeKind.Utc`; tanpa tanggal tidak berubah | ✅ | Npgsql nyata menerima kueri (`200`); uji "tanpa batas" |

## 4. Temuan

| ID | Temuan | Dampak | Tindak lanjut |
| --- | --- | --- | --- |
| F1 | `CreateAsync` dan `CreateForSelfAsync` menurunkan tanggal pemeriksaan periode tertutup dari `StartAt`/`EndAt` UTC (`DateOnly.FromDateTime(request.StartAt)`) — surat tugas yang mulai sebelum 07.00 WIB diperiksa terhadap tanggal sehari sebelumnya | Rendah: hanya batas periode tertutup pada dinas yang dimulai dini hari | Di luar cakupan kartu; dicatat untuk pass blueprint |

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Tidak dijalankan | Build dengan analyzer (memakai `-p:RunAnalyzers=False`, sesuai instruksi tetap). Proyek uji HR asli tidak terkompilasi karena empat berkas `WorkforcePayrollData*Tests.cs` (sejak `815ce085`), jadi uji dijalankan pada salinan scratchpad tanpa berkas itu |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berubah: `OfficialDutyRequestService.cs`, `AcceptanceTestIndex.md`; baru (tidak diabaikan gitignore, belum di-stage): `OfficialDutyDateRangeTests.cs`, laporan ini |
| Perubahan sampingan | `NONE` |
