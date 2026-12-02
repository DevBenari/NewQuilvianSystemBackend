# Laporan Perubahan Backend — `BE-HRD-472`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-HRD-472` |
| Judul | Catatan panggilan siaga membawa batas jawab |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-115` (celah kontrak saat memulai `FE-HRD-317`) |
| Roadmap | `roadmap/backend-roadmap.md` bagian 38, kartu `BE-HRD-472` |
| Trace | `FR-PK-020`; `HRD-DEC-198`, `HRD-DEC-205`; `VR-PK-10`; `AT-HRD-PK-16` |
| Contract version | `v26` On-Call `calls` — perubahan **additive** (dua ruas respons); tabel kontrak terkunci hash tidak disunting, penyegaran dicatat untuk pass blueprint |
| Dependency | `BE-HRD-352` ✅ |
| Klasifikasi | `SMALL` — dua ruas DTO, pemetaan service, satu uji; tanpa entity, kolom, endpoint, maupun migration |
| Task mode | `BACKEND` (keputusan pengguna 2 Desember 2026: "Tambah ruas di backend", saat AC `FE-HRD-317` tidak dapat dipenuhi) |
| Model | Claude Opus 5.5 |
| Source acuan | Backend `5eb38bcb` (branch `yoga`) + working tree `BE-HRD-471` |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — 3/3 acceptance criteria terpenuhi |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `HumanResource` / `SchedulingManagement` |
| Keberlakuan | `TOUCHED LEGACY` — `OnCallCallDtos.OnCallCallResponse`, `OnCallCallService.MapAsync` |
| QBE yang berlaku | `QBE-SVC-001` (nilai dihitung di service), `QBE-API-001` (bentuk `ApiResponse` tetap). Tanpa entity/controller baru |
| Wewenang terpisah | Source ✅; migration ✖ (tidak perlu); eksekusi database langsung ✖ |

---

## 1. Masalah dan cara kerja sesudah perubahan

Kartu `FE-HRD-317` (desain `03` 31.2) meminta tombol **Kedaluwarsa** nonaktif sampai batas jawab lewat. Batas jawab disimpan di
`MstOnCallType.AnswerTimeoutMinutes`, tetapi tidak dikirim oleh `OnCallAssignmentResponse`, `OnCallCallResponse`, maupun
`OnCallTypeResponse`, sehingga layar tidak dapat menghitungnya.

Contoh: dr. Andi siaga bedah (batas jawab 10 menit); IGD memanggil pukul 02.10. Setiap catatan panggilan kini membawa
`answerTimeoutMinutes = 10` dan `answerDeadlineAt = 02.20` (UTC di respons). Layar menonaktifkan tombol sampai 02.20; server tetap
menolak lebih awal dengan `422` (`VR-PK-10`, tidak berubah). Jenis siaga tanpa batas jawab (≤ 0) → kedua ruas `null`.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/SchedulingManagement/DTOs/OnCallCallDtos.cs` | `OnCallCallResponse.AnswerTimeoutMinutes` (int?) dan `AnswerDeadlineAt` (DateTime?) |
| `Areas/Corporate/HumanResource/SchedulingManagement/Services/OnCallCallService.cs` | `MapAsync` membaca batas jawab jenis siaga per penugasan (satu kueri untuk semua catatan) dan mengisi kedua ruas; helper `AnswerTimeout`. Berlaku pada daftar dan semua respons pencatatan (catat, bersedia, tidak bisa, kedaluwarsa, tiba) |
| `Tests/QuilvianSystemBackend.HumanResourceTests/OnCallCallTests.cs` | Uji `Respons_panggilan_membawa_batas_jawab_dari_jenis_siaga` |

## 3. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Build salinan proyek uji HR (ikut membangun backend) | 0 error | `PASS` |
| `OnCallCallTests` | 10/10 lulus (9 uji `BE-HRD-352` + 1 baru) | `PASS` (AC1–AC3) |
| Kontrol negatif: (1) batas jawab selalu `null`, (2) tenggat = jam panggil | Masing-masing 1 uji gagal; sumber dipulihkan dengan mtime baru, hash sama (`db350960…`), 10/10 lagi | `PASS` |
| Regresi penuh proyek uji HR | 526/529; tiga gagal = uji Workflow yang sudah gagal di `HEAD` (dibuktikan di `BE-HRD-471`) | `PASS` (tanpa regresi baru) |
| QBE `Strict` atas 3 berkas | 0 violation, 0 review (kontrol probe checker terbukti pada hari yang sama di `BE-HRD-471`) | `PASS` |
| API backend lokal ke devYoga (`GET …/on-call-assignments/{id}/calls`, penugasan uji `UJI-A52-317`) | Empat catatan: `answerTimeoutMinutes` 10, `answerDeadlineAt` = `calledAt` + 10 menit (mis. `03:45Z` → `03:55Z`) | `PASS` |
| Pemakaian layar | `FE-HRD-317`: tombol Kedaluwarsa nonaktif dengan petunjuk "Dapat ditandai kedaluwarsa mulai 11.11 WIB (batas jawab 10 menit)"; aktif untuk panggilan yang lewat batas | `PASS` |

### Acceptance criteria

| AC | Status |
| --- | --- |
| 1. Daftar dan respons pencatatan memuat batas jawab dan tenggat | ✅ |
| 2. Jenis siaga tanpa batas jawab → kedua ruas `null`, tanpa galat | ✅ |
| 3. Uji siaga yang ada tetap lulus; ruas lain tidak berubah | ✅ |

## 4. Catatan penutup

| Hal | Isi |
| --- | --- |
| Penyegaran blueprint | Kontrak `v26` API On-Call `calls` dan tabel `OnCallCallResponse` di desain perlu ditambah dua ruas ini |
| Tidak dijalankan | Build dengan analyzer (memakai `-p:RunAnalyzers=False`); proyek uji HR asli tidak terkompilasi karena `WorkforcePayrollData*Tests.cs`, jadi uji pada salinan scratchpad |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berubah: `OnCallCallDtos.cs`, `OnCallCallService.cs`, `OnCallCallTests.cs`; baru: laporan ini |
| Perubahan sampingan | `NONE` |
