# Laporan Perubahan Backend — `BE-LAB-109`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-109` |
| Judul | Validasi, rilis, dan *Kembalikan* laporan PA; penjaga simpan dan buka kembali; stempel rilis |
| Slice | `S4e` validasi dan rilis Patologi Anatomi — gelombang `MVP-19a` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ay.2 |
| Trace | `FR-24.1`..`FR-24.4`; `LAB-DEC-174`, `319`, `320`, `324`; BR-160 butir 2–6; `02-backend-architecture.md` 36.5, 36.10 butir 1, 3, 4, 5, 8; `INV-36`, `INV-87` |
| Contract version | `LAB-API-v1` **`r52`** 47.2–47.3; `LAB-VAL-v1` `r24` (`VAL-181`..`VAL-188`); `LAB-STATE-v1` `r14` 16; `LAB-PERM-v1` rev 21; `LAB-INT-v1` `r8` `INT-08` — seluruhnya **`approved` 2026-12-10** (Yoga Aji Pratama) |
| Dependency | `BE-LAB-108` — selesai di working tree yang sama |
| Klasifikasi | `HEAVY` — logika empat mata dua lapis, atomisitas rilis lintas tabel, pendaftaran rekam medis, tiga endpoint baru |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab; laporan, roadmap, traceability. **Tanpa** commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — build lulus; harness SQLite S4e **19/19**; kontrol negatif tertangkap (empat mata, stempel); UAT HTTP dua akun Sp.PA asli di devYoga lulus 2026-12-10 (bagian 6) |

---

## 1. Masalah yang diperbaiki

Sebelum `S4e` laporan PA berhenti di *Selesaikan*: tidak ada jalan sah untuk memvalidasi dan merilisnya, sehingga hasil PA
tidak pernah sampai ke dokter pemesan, rekam medis, maupun pasien. Endpoint per pemeriksaan PK/Mikro tidak cocok untuk PA,
karena laporan PA satu per pesanan (`INV-36`), bukan satu per pemeriksaan.

*Contoh.* dr. A menulis dan menyelesaikan laporan biopsi. dr. A boleh memvalidasinya sendiri (`LAB-DEC-319`). Rilis wajib
oleh Sp.PA **lain** yang bukan penulis dan bukan pemvalidasi (`VAL-186`). Saat dr. C merilis, seluruh pemeriksaan
terhitung pada pesanan itu distempel dengan pelaku dan waktu yang sama dalam satu `SaveChanges`. Laporan lalu terdaftar
sekali sebagai dokumen `PathologyAnatomyResult` di rekam medis.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Services/LabPathologyReportSignOffService.cs` (baru) | `ValidateAsync`, `ReleaseAsync`, `ReturnAsync`. Lapis jabatan lewat filter `[AccessPermission]`; lapis orang lewat `LabClinicalPrivilegeResolver` (`LAB-VAL-PA`/`LAB-REL-PA`). Aturan `VAL-183`..`186`, `VAL-182`/`134`, baris riwayat, stempel pemeriksaan terhitung (bukan `Voided`/`Cancelled`, `INV-87`), pendaftaran `MrcClinicalDocumentIntegrity` jenis `PathologyAnatomyResult` (`DocumentId` = `report.Id`, penanda tangan = perilis). Konflik `Version` → `409` |
| `Services/LabPathologyReportService.cs` | Penjaga `EnsureNotSignedOff` pada *Simpan* dan *Buka Kembali* (`VAL-181`/`182`); `DeriveReportStatus` (dari `ReleasedAt` → `ValidatedAt` → `FinalizedAt` → `CreateDateTime`, tanpa kolom status); ruas nama; daftar ruas turunan server yang ditolak di badan permintaan diperluas; `IsReleasedPathologyOrderAsync` + pesan `VAL-188` |
| `DTOs/LabPathologyReportDtos.cs` | Ruas 47.3: `ResultStatus`, `FinalizedByName`, `IsValidated`, `ValidatedAt/ByUserId/ByName/ByPositionName`, `IsReleased`, `ReleasedAt/ByUserId/ByName/ByPositionName` |
| `Controllers/LabPathologyReportController.cs` | `POST {labOrderId}/pathology-report/validate` (`Validate`), `/release` (`Release`; meneruskan UserAgent dan IP), `/return` (`Return`, badan `LabResultReturnRequest?`). `LabExaminationForbiddenException` → `403`, `LabPrivilegeReadException` → `503`. Tanpa `<summary>` pada action |
| `Program.cs` | Registrasi `LabPathologyReportSignOffService` |
| `Services/LabExaminationService.cs`, `Services/LabSpecimenService.cs` | `VAL-188` — menambah pemeriksaan ke pesanan PA yang laporannya sudah dirilis ditolak `409` (`LAB-DEC-324`) |

**Dampak.** Tiga endpoint baru, tanpa izin baru (memakai `LabExaminationResult : Validate/Release/Return`). Kolom
database ada di `BE-LAB-108`.

## 3. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Build `dotnet build -p:RunAnalyzers=False` | Lulus, 0 error |
| Harness SQLite S4e (`S4eHarness`, scratchpad sesi) | **19/19**. Untuk task ini: `AC393` ×2 (penulis memvalidasi sendiri; Sp.PA lain memvalidasi, analis tanpa kode `403`), validasi laporan belum final ditolak + ganda `409`, `AC394` ×2 (empat mata ketat; laporan tanpa penulis tercatat `422`), `AC395` ×2 (kembalikan; kembalikan laporan dirilis `409`), `AC396` ×2 (simpan/buka kembali terkunci; stempel seluruh pemeriksaan terhitung, pelaku dan waktu sama), `AC397` ×2 (tepat satu dokumen rekam medis; pendaftaran gagal → laporan tetap tervalidasi, nol pemeriksaan berubah), `VAL188` |
| Kontrol negatif | Mutan empat mata dimatikan → `AC394` gagal; mutan stempel tanpa penyaring `Cancelled` → `AC396` stempel gagal. Berkas dipulihkan (`writeFileSync`, `cmp` identik), build ulang, 19/19 lagi |
| HTTP aplikasi berjalan | **Belum** — butuh dua akun Sp.PA berkode `LAB-VAL-PA`/`LAB-REL-PA` dan Role Access (`MVP-19e` no. 1, 2, 6) |

## 4. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-393` validasi | ✅ harness |
| `AC-394` empat mata rilis | ✅ harness + kontrol negatif |
| `AC-395` kembalikan ke penulis | ✅ harness |
| `AC-396` kunci dan stempel | ✅ harness + kontrol negatif |
| `AC-397` pendaftaran rekam medis atomik | ✅ harness (jalur gagal dengan pasien tak valid → `422`) |

## 5. Sisa

- ~~UAT `T-S4E-01`..`09` dengan dua akun Sp.PA nyata (`MVP-19e` no. 6).~~ Dijalankan 2026-12-10 — bagian 6.
- Urutan penilaian (izin jabatan → keadaan → lapis orang → empat mata) mengikuti PK/Mikro; tidak ada perubahan kontrak.

## 6. UAT devYoga 2026-12-10

UAT `T-S4E-01`..`05`, `07`, `09` di devYoga 2026-12-10 pada `LAB-RSMMC-000009` dengan akun asli dr. Citra Maharani, Sp.PA (penulis + pemvalidasi), dr. Rina Kusuma, Sp.PA (perilis), dan Gilang (analis). Login lewat layar; sandi tidak dicatat.

| Kasus | Hasil |
|---|---|
| `T-S4E-01` penulis memvalidasi | `200`; *Rilis* nonaktif beralasan bagi dr. Citra |
| `T-S4E-02` penulis/pemvalidasi merilis lewat API | `422` — "Laporan ini Anda tulis atau validasi sendiri; rilis harus oleh Sp.PA lain." |
| `T-S4E-05` analis `validate`/`release` | `403` / `403` |
| `T-S4E-04` *Kembalikan* oleh dr. Rina (`SAMPEL-TERTUKAR`) | `200`; Draft; baris riwayat validasi tetap terbaca |
| `T-S4E-03` rilis oleh dr. Rina | `200`; laporan + 1 pemeriksaan tercap `Released*` (jabatan Sp.PA, kredensial `LAB-REL-PA`); tepat satu `MrcClinicalDocumentIntegrity` |

Rincian dan kasus lain: `roadmap/backend-roadmap.md` 6ay.6.
