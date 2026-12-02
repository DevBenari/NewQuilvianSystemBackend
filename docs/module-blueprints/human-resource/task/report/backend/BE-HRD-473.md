# Laporan Perubahan Backend — `BE-HRD-473`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-HRD-473` |
| Judul | Metadata layanan mandiri dispensasi (batas hari mundur untuk pegawai) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-116` (celah kontrak saat memulai `FE-HRD-318`) |
| Roadmap | `roadmap/backend-roadmap.md` bagian 38, kartu `BE-HRD-473` |
| Trace | `FR-PK-023`; `HRD-DEC-200`, `HRD-ASM-76`; `VR-PK-14`; `AT-HRD-PK-34` |
| Contract version | `v26` Self Services Attendance Dispensation — endpoint **additive**; tabel kontrak terkunci hash tidak disunting, penyegaran dicatat untuk pass blueprint |
| Dependency | `BE-HRD-353` ✅ |
| Klasifikasi | `SMALL` — satu action controller, satu uji; tanpa entity, DTO baru, maupun migration |
| Task mode | `BACKEND` (keputusan pengguna 2 Desember 2026: "Tambah endpoint ESS") |
| Model | Claude Opus 5.5 |
| Source acuan | Backend `5eb38bcb` (branch `yoga`) + working tree `BE-HRD-471`/`472` |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — 3/3 acceptance criteria terpenuhi |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `SelfServices` / `HumanResource` (controller ESS) — service `Corporate/HumanResource/AttendanceManagement` dipakai ulang |
| Keberlakuan | `TOUCHED LEGACY` — `AttendanceDispensationSelfServiceController` |
| QBE yang berlaku | `QBE-PERM-001` (`[AccessAction]` + `[AccessPermission("MyAttendanceDispensation", "Read")]`, resource dan aksi yang sudah ada), `QBE-API-001` (`ApiResponse`). Tanpa `<summary>` pada action; `filters/metadata` dideklarasikan tepat sesudah konstruktor |
| Wewenang terpisah | Source ✅; migration ✖; eksekusi database langsung: satu hapus-lunak baris uji atas izin pengguna (bagian 4) |

---

## 1. Masalah dan cara kerja sesudah perubahan

Kartu `FE-HRD-318` (desain `03` 31.2) meminta layar layanan mandiri menampilkan batas pengajuan mundur sebelum pegawai mengirim.
Angka itu (`MaxBackdatedCorrectionDays`, bawaan 3) hanya dikirim `GET attendance/dispensations/filters/metadata` yang dijaga
`AttendanceDispensation : Read` (hak HR). Pegawai kini memanggil
`GET api/v1/self-services/human-resource/attendance-dispensations/filters/metadata` (`MyAttendanceDispensation : Read`) dan menerima
`DispensationFilterMetadataResponse` yang sama: status, jenis, ukuran halaman, `maxBackdatedDays`. Tidak ada data pegawai.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Areas/SelfServices/HumanResource/Controllers/AttendanceDispensationSelfServiceController.cs` | Action `GetFilterMetadata` (`[HttpGet("filters/metadata")]`, aksi `Read` resource `MyAttendanceDispensation` yang sudah terdaftar) memanggil `AttendanceDispensationService.GetMetadataAsync` |
| `Tests/QuilvianSystemBackend.HumanResourceTests/AttendanceDispensationTests.cs` | Uji `BE_HRD_473_metadata_layanan_mandiri_membawa_batas_hari_mundur`: isi metadata, perubahan setelan terbaca (3 → 7), atribut izin dan rute |

## 3. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Build salinan proyek uji HR | 0 error | `PASS` |
| Uji dispensasi + `A52PermissionRegistryTests` | 123/123 (registri: validator bersih untuk controller A52 termasuk endpoint baru; tiga aksi `MyAttendanceDispensation` tetap) | `PASS` (AC2, AC3) |
| Kontrol negatif: (1) izin diganti `AttendanceDispensation : Read`, (2) rute `metadata` | Masing-masing 1 uji gagal; sumber dipulihkan dengan mtime baru, hash sama (`6621069d…`), 9/9 lagi | `PASS` |
| Regresi penuh proyek uji HR | 528/531; tiga gagal = uji Workflow yang juga gagal di `HEAD` (dibuktikan di `BE-HRD-471`) | `PASS` (tanpa regresi baru) |
| QBE `Strict` atas 2 berkas | 0 violation, 0 review | `PASS` |
| API backend lokal ke devYoga, akun gilang | Sebelum diberi hak: `403` "Anda tidak memiliki akses ke menu atau fitur ini."; sesudah diberi `MyAttendanceDispensation : Read` sementara: `200`, `maxBackdatedDays` 3, dua jenis, empat status | `PASS` (AC1, AC2) |
| Pemakaian layar | `FE-HRD-318`: formulir ESS menampilkan "Dispensasi hanya bisa diajukan sampai 3 hari ke belakang (paling awal 29 November 2026)." | `PASS` |

### Acceptance criteria

| AC | Status |
| --- | --- |
| 1. Pegawai berhak mendapat `maxBackdatedDays` + jenis + status | ✅ |
| 2. Tanpa hak `403`; terdaftar di registri tanpa aksi baru | ✅ |
| 3. Endpoint ESS lain tidak berubah | ✅ |

## 4. Catatan penutup

| Hal | Isi |
| --- | --- |
| Penyegaran blueprint | Kontrak `v26` Self Services Attendance Dispensation perlu baris `GET /filters/metadata` |
| Data uji | Lihat laporan `FE-HRD-318` bagian 5 (hak sementara dipulihkan identik; atasan sementara dihapus-lunak via DB atas izin pengguna) |
| Tidak dijalankan | Build dengan analyzer (`-p:RunAnalyzers=False`); proyek uji HR asli tidak terkompilasi (`WorkforcePayrollData*Tests.cs`), uji pada salinan scratchpad |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berubah: `AttendanceDispensationSelfServiceController.cs`, `AttendanceDispensationTests.cs`; baru: laporan ini |
| Perubahan sampingan | `NONE` |
