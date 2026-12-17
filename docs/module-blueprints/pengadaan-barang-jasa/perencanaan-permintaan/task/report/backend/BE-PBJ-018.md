# Laporan Perubahan Backend — `BE-PBJ-018`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-018` |
| Judul | Sebab penolakan unggah yang tepat (`Common` dan dokumen perencanaan-permintaan) |
| Slice | Lampiran dokumen Pengadaan (`Common`) dan empat jenis dokumen `perencanaan-permintaan`, roadmap backend revisi 5 |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task, grafik blok 5, gelombang 4, kartu `BE-PBJ-018` |
| Trace | `PBJ-DEC-144` temuan F-2; `PBJ-DEC-152` a–d (approved 2026-12-14); `PBJ-ASM-010` (approved 2026-12-15); `PBJ-AC-050` bagian PR; FR-PBJ-020..021 |
| Contract version | `PBJ-PP-API` 1.7 §Common / Attachment (Amendment 1.7); `PBJ-PP-VAL` 1.4 baris `PBJ-VAL-084` dan bagian 3.1; `PBJ-PP-TEST` 1.6 `AT-PP-88`..`91`; `02-backend-architecture.md` amandemen 14 Desember 2026 (alur `RequireAccessAsync`, tabel sebab baris perencanaan-permintaan, catatan 1 dan 2). Semua `approved` 2026-12-15. Task ini mewujudkan kontrak itu; kontrak tidak diubah |
| Dependency | `{PBJ-DEC-144 F-2}` ✅ (dibuka 2026-12-15), `BE-PBJ-017` ✅ |
| Klasifikasi | `MEDIUM` — skor 6: satu repository (0), berkas diperiksa 9–20 (1), berkas kode diubah 7 (1), logika sedang (1), memakai kontrak yang sudah disetujui (1), hanya query status yang sudah ada (1), berkaitan dengan otorisasi tetapi izin tidak berubah (1), tanpa UI (0) |
| Task mode | `CROSS-REPO` — backend sebagai target tulis; frontend tidak disentuh |
| Target tulis | Tujuh berkas di `Areas/Corporate/ProcurementManagement/` (bagian 3.2); laporan ini, roadmap, dan traceability `perencanaan-permintaan` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `a9c1ca71e` (branch `sukmagp`, perubahan belum di-commit). Frontend `51ec9ca78` (branch `sukmagpV2`, tidak diubah) |
| Tanggal | 16 Desember 2026 |
| Status | ✅ Selesai — build pengguna berhasil; uji API 18/18 `PASS`, uji rencana kebutuhan dan rencana paket 6/6 `PASS`; konfigurasi Wfl uji dikembalikan; data uji dihapus lunak 16 Desember 2026 sesudah konfirmasi pengguna |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement`, Submodule `Common` (Dokumen Bersama
Pengadaan), `Request`, dan `Planning`; prefix `Prc` `ACTIVE` di `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`;
keberlakuan `NEW CODE` (seluruh berkas yang disentuh adalah kode Pengadaan sendiri); tanpa entity dan tanpa migration, sehingga
`QBE-MOD-002` tidak terpicu. QBE yang berlaku: `QBE-SVC-001` (aturan sebab ditentukan di service penyedia, bukan di
controller), `QBE-API-001` (bentuk respons `ApiResponse<object>.Fail` dan kode status mengikuti pola controller yang sama),
`QBE-PERM-001` (`[AccessController]`, `[AccessAction]`, `[AccessPermission]` tidak berubah), `QBE-VAL-001` (kode galat dibawa
exception service), `QBE-MOD-001` (setiap berkas tetap di sub-modul pemiliknya). Aturan operasional dibaca dari suite
`quilvian-engineering-skills` 1.18.0 `rules/backend/`; repository backend tidak menyimpan `agents/rules/`.

---

## 1. Masalah yang diperbaiki

Sebelum task ini, setiap penolakan ubah lampiran yang bukan masalah berkas dijawab sama: 409 `PBJ-VAL-083` "Dokumen sudah
final; lampiran tidak dapat diubah." Kalimat itu salah pada dua keadaan (temuan F-2):

- Pengguna yang boleh membaca dokumen draf tetapi bukan pemegang hak ubahnya. Dokumennya belum final, yang kurang adalah
  haknya.
- Dokumen yang belum diputuskan tetapi sedang diproses, misalnya PR yang menunggu persetujuan. Dokumennya juga belum final,
  hanya jendela unggahnya sedang tertutup.

**Contoh:** Budi, rekan satu unit Rina, membuka PR draf milik Rina lalu mencoba mengunggah. Dulu Budi membaca "Dokumen sudah
final", padahal PR itu masih draf. Sekarang Budi menerima 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen
ini." Rina sendiri, sesudah mengajukan PR, menerima 409 `PBJ-VAL-083` "Pengajuan sedang diproses; lampiran hanya dapat diubah
saat pengajuan Draf atau Dikembalikan." Sesudah PR disetujui, barulah Rina menerima "Dokumen sudah final; …".

---

## 2. Proses bisnis

Alur unggah, ganti versi, dan tarik lampiran tidak berubah. Siapa yang boleh mengubah lampiran juga tidak berubah. Yang
berubah hanya cara server menjelaskan penolakan.

1. Pengguna membuka dokumen lalu memilih unggah, ganti versi, atau tarik lampiran.
2. Server menanyakan hak pengguna atas dokumen induk kepada penyedia akses jenis dokumen itu.
3. Dokumen tidak ada atau di luar cakupan baca → **404 tanpa kode** (tidak berubah).
4. Pengguna punya hak ubah → aturan berkas, versi, dan penarikan berjalan seperti sebelumnya.
5. Pengguna hanya punya hak baca → server menanyakan **sebab** kepada penyedia yang sama:
   - dokumen sudah diputuskan (disetujui, ditolak, dibatalkan, selesai, digantikan) → **409** `PBJ-VAL-083`
     "Dokumen sudah final; lampiran tidak dapat diubah.";
   - dokumen sedang diproses → **409** `PBJ-VAL-083` dengan pesan per jenis dokumen;
   - dokumen masih di jendela unggah tetapi pengguna bukan pemegang hak ubahnya → **403** `PBJ-VAL-084`
     "Anda tidak berhak mengubah lampiran dokumen ini.".
6. Bila dua sebab terjadi sekaligus (dokumen sedang diproses dan pengguna juga tidak berhak), sebab keadaan dokumen yang
   dipakai (`PBJ-ASM-010`). Keadaan dokumen diperiksa lebih dulu.

Sebab per jenis dokumen `perencanaan-permintaan`:

| Jenis dokumen | Sedang diproses (409, pesan sendiri) | Tidak berhak (403) | Sudah final (409) |
| --- | --- | --- | --- |
| `PBJ_PR` | `SUBMITTED`, `PENDING_APPROVAL` — "Pengajuan sedang diproses; …" | `DRAFT`/`RETURNED` dan pengguna bukan pengusul | Keadaan lain: `APPROVED`, `CONVERTED_TO_PACKAGE`, `FULFILLED_FROM_STOCK`, `REJECTED`, `CANCELLED` (catatan 2) |
| `PBJ_NEED_PLAN` | `PENDING_APPROVAL` — "Rencana kebutuhan sedang menunggu persetujuan; …" | Tidak pernah (catatan 1) | Keadaan lain |
| `PBJ_PACKAGE_PLAN` | `PENDING_APPROVAL` — "Rencana paket sedang menunggu persetujuan; …" | Tidak pernah (catatan 1) | Keadaan lain |
| `PBJ_BUDGET` | `PENDING_APPROVAL` — "Pagu sedang menunggu persetujuan; …" | Tidak pernah (catatan 1) | Keadaan lain |

Jenis dokumen sub-modul lain (kontrak, addendum, pemeriksaan, NCR, BAST, penyelesaian, pemutusan, paket, RFQ, penetapan
pemenang, dokumen vendor, penilaian vendor, pengajuan status vendor) belum menimpa sebab, sehingga tetap memakai implementasi
bawaan "sudah final" sampai `BE-PBJ-019`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Common/Services/IProcurementDocumentAccessProvider.cs`, `Common/Services/ProcurementAttachmentService.cs` (alur
  `RequireAccessAsync`, `UploadAsync`, `DeactivateAsync`), `Common/Controllers/ProcurementAttachmentsController.cs`,
  `Responses/ApiResponse.cs`.
- Penyedia akses: `Request/Services/ProcurementPurchaseRequestService.cs` (`GetAccessLevelAsync`, `IsEditableStatus`,
  `ScopedAsync`), `Planning/Services/ProcurementNeedPlanService.cs` (`ResolveReaderAsync`, `Visible`,
  `CanReadValuesAsync`), `ProcurementPackagePlanService.cs`, `ProcurementBudgetService.cs`,
  `Contract/Services/ProcurementContractAccessProvider.cs` (dibaca untuk membuktikan bawaan, tidak diubah).
- `Common/Constants/ProcurementStatuses.cs`, `Common/Services/ProcurementDataScopeService.cs`, middleware dan
  `AccessPermissionFilter` (memastikan tidak ada yang menulis ulang jawaban 403 dari controller).
- Kontrak: `PBJ-PP-API` 1.7 §Common / Attachment, `PBJ-PP-VAL` 1.4 bagian 3.1, `PBJ-PP-TEST` 1.6, `02-backend-architecture.md`
  amandemen 14 Desember 2026.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Common/Services/IProcurementDocumentAccessProvider.cs` | Enum `ProcurementAttachmentEditDenialReason` (`DocumentFinal` = 1, `OutsideUploadWindow` = 2, `NotPermitted` = 3); record `ProcurementAttachmentEditDenial(Reason, Message)` dengan konstanta pesan dan pabrik `Final`, `NotPermitted`, `OutsideWindow(message)`; anggota interface `GetEditDenialAsync` dengan implementasi bawaan `Final`. +53 |
| `Common/Services/ProcurementAttachmentService.cs` | `ProcurementAttachmentForbiddenException(code, message)`; `RequireAccessAsync` menanyakan sebab hanya bila butuh `Edit` tetapi mendapat `Read`: `NotPermitted` → 403 `PBJ-VAL-084`, sebab lain → 409 `PBJ-VAL-083` dengan pesan penyedia (kosong atau `null` → pesan final). +26/−4 |
| `Common/Controllers/ProcurementAttachmentsController.cs` | Tangkap `ProcurementAttachmentForbiddenException` → `StatusCode(403, ApiResponse<object>.Fail(403, message, new { code }))`; `[ProducesResponseType]` 403 pada unggah dan tarik. Atribut akses tidak berubah. +5 |
| `Request/Services/ProcurementPurchaseRequestService.cs` | Konstanta `AttachmentInProcessMessage`; `GetAttachmentEditDenialAsync` (status dibaca lewat `ScopedAsync`); `PurchaseRequestAttachmentAccessProvider` menimpa `GetEditDenialAsync`. `GetAccessLevelAsync` tidak berubah. +23 |
| `Planning/Services/ProcurementNeedPlanService.cs` | Konstanta `AttachmentPendingApprovalMessage`; `GetAttachmentEditDenialAsync` (lewat `ResolveReaderAsync` + `Visible`); `NeedPlanAttachmentAccessProvider` menimpa `GetEditDenialAsync`. `CanReadAttachmentsAsync` tetap. +20 |
| `Planning/Services/ProcurementPackagePlanService.cs` | Pola sama dengan pesan rencana paket; `PackagePlanAttachmentAccessProvider` menimpa `GetEditDenialAsync`. +20 |
| `Planning/Services/ProcurementBudgetService.cs` | Pola sama dengan pesan pagu; `BudgetAttachmentAccessProvider` menimpa `GetEditDenialAsync`. +20 |

Jumlah: 7 berkas, +167/−4. Akhir baris tiap berkas dipertahankan seperti semula (empat CRLF, tiga LF).

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `POST /attachments` dan `POST /attachments/{id}/deactivate` dapat menjawab **403** `PBJ-VAL-084` (baru, sesuai `PBJ-PP-API` 1.7). Pesan 409 `PBJ-VAL-083` berbeda per sebab untuk PR, rencana kebutuhan, rencana paket, dan pagu. Jawaban 201, 422, 404, dan dua pesan 409 lama (ganti versi bukan berlaku, tarik lampiran tidak berlaku) tidak berubah. Tanpa endpoint, DTO, atau izin baru |
| Database | Tanpa entity dan migration. Sebab dibaca dari kolom `Status` dokumen yang sudah ada, dengan query cakupan yang sama dengan penentu hak akses |
| Keamanan/Auth | Izin dan siapa yang mendapat `Edit` tidak berubah. 403 hanya diberikan kepada pengguna yang sudah boleh membaca dokumen, sehingga keberadaan dokumen tidak bocor ke pengguna di luar cakupan (mereka tetap 404) |

---

## 4. Dokumentasi endpoint

#### Corporate / Procurement Management / Common / Attachment

Base URL: `api/v1/corporate/procurement-management/attachments`

| Method | Path | Kegunaan | Hak akses | Kode status sesudah task ini |
| --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar lampiran dokumen | `ProcurementAttachment : Read` dan hak baca dokumen induk | Tidak berubah: 200; 404 tanpa kode; 422 `PBJ-VAL-080` |
| `POST` | `/` | Unggah (multipart), `ReplacesAttachmentId` untuk versi baru | `ProcurementAttachment : Upload` dan hak ubah dokumen induk | 201; 404 tanpa kode; **403 `PBJ-VAL-084`**; 409 `PBJ-VAL-083` dengan pesan per sebab; 422 `PBJ-VAL-080`/`081`/`082` |
| `GET` | `/{id}/download` | Unduh | `ProcurementAttachment : Read` dan hak baca dokumen induk | Tidak berubah: 200 berkas; 404 tanpa kode |
| `POST` | `/{id}/deactivate` | Tarik lampiran | `ProcurementAttachment : Upload` dan hak ubah dokumen induk | 200; 404 tanpa kode; **403 `PBJ-VAL-084`**; 409 `PBJ-VAL-083` dengan pesan per sebab |

Contoh jawaban baru:

```json
{
  "success": false,
  "statusCode": 403,
  "message": "Anda tidak berhak mengubah lampiran dokumen ini.",
  "data": null,
  "errors": { "code": "PBJ-VAL-084" },
  "timestamp": "2026-12-16T14:02:31"
}
```

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Pengajuan sedang diproses; lampiran hanya dapat diubah saat pengajuan Draf atau Dikembalikan.",
  "data": null,
  "errors": { "code": "PBJ-VAL-083" },
  "timestamp": "2026-12-16T14:02:44"
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` | Dijalankan pengguna; DLL 16 Desember 2026 13.10. Backend dijalankan pengguna di `https://localhost:7184` (proses mulai 13.58) | `PASS` | Laporan pengguna; cap waktu `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API `be018_rt.py`, run `20261216135919` | 16/18. Dua `FAIL` berasal dari asersi skrip, bukan backend: (a) `AT-PP-89-PR` membandingkan jumlah baris daftar default (hanya versi berlaku, 1) dengan seluruh baris DB (3), padahal semua kriteria lain terpenuhi; (b) `AT-PP-90-PR-CONVERTED` memaketkan satu dari tiga baris PR, sehingga PR tetap `APPROVED` sesuai aturan yang sudah ada. Skrip diperbaiki, lalu uji diulang penuh | Asersi skrip | `be018.results.run1.json`, `be018_rt.run1.log` (scratchpad sesi) |
| Uji API `be018_rt.py`, run `20261216140139` | **18/18 `PASS`**, rincian 5.1 | `PASS` | `be018.results.json`, `be018_rt.run2.log` |
| Uji rencana `be018_rkb.py`, run `20261216140230` | Berhenti sesudah 2 cek `PASS` karena konsol Windows tidak dapat mencetak karakter "→" di judul cek. Konfigurasi Wfl dikembalikan oleh blok `finally`, diperiksa lewat `SELECT` | Galat skrip | `be018_rkb.run1.log` |
| Uji rencana `be018_rkb.py`, run `20261216140312` | **6/6 `PASS`**, rincian 5.2 | `PASS` | `be018_rkb.results.json`, `be018_rkb.run2.log` |
| Pengembalian Wfl | Sesudah kedua run terakhir: 0 definisi `PBJ-*` aktif, 0 definisi selain `Draft`, 0 matriks `PBJ-*` aktif, langkah `PBJ-RKB-03` kembali nonaktif | `PASS` | `SELECT` sesudah uji |
| Pembersihan data uji | Dijalankan 16 Desember 2026 sesudah konfirmasi pengguna: `cleanup_be018.py` dan `cleanup_be018_rkb.py` untuk empat fixture (`be018.fixture.run1.json`, `be018.fixture.json`, `be018_rkb.fixture.run1.json`, `be018_rkb.fixture.json`), dry run, apply, dry run ulang 0 baris hidup. Hapus lunak: 2 PR beserta barisnya, 3 paket beserta RFQ, penawaran, dan penetapan, 2 kontrak beserta 4 pemeriksaan, 4 BAST, 2 NCR, 2 addendum, 2 pagu beserta komitmen, 6 rencana kebutuhan, 1 rencana paket, 25 lampiran, 8 barang katalog, 4 supplier beserta profil vendor, 342 policy Akses Role, 32 pegawai dan jabatan, 18 unit (kode diberi akhiran `-DEL-<run>`); 32 akun dinonaktifkan dan dikunci (diperiksa lewat `SELECT`: 0 aktif, 0 unit hidup). Berkas fisik di `App_Data/procurement-attachments`, riwayat dokumen, dan instance Wfl dibiarkan sebagai jejak. Koreksi 17 Desember 2026: 2 lampiran pagu tertinggal aktif karena daftar dokumen di `cleanup_be018.py` tidak memuat ID pagu; keduanya dihapus lunak 17 Desember 2026 atas izin pengguna (readiness-report bagian 12.11) | `PASS` (sesudah koreksi 17 Desember 2026) | `cleanup_be018.apply.log`, `cleanup_be018_rkb.apply.log`, `cleanup_be018_pagu.apply.log` (scratchpad sesi) |

Semua aktor uji non-SuperAdmin, dibuat lewat API: unit `TEST-PBJ BE018 IGD/Farmasi/Pengadaan` (tujuh akun: pengusul Rina,
rekan Budi, pengusul unit lain, verifikator, penyetuju, Tim Pengadaan, pemeriksa) dan unit `TEST-PBJ BE018 RKB` (sembilan
akun: pengusul dan Kepala Departemen tiga unit, Keuangan, Direktur, pembaca Pengadaan, penyusun rencana paket). Policy Akses
Role dipasang per jabatan. Basis data `QuilvianNewDevSukma`; SQL dari agent hanya `SELECT`. Approval uji memakai matriks
`SpecificUser` fallback (PR, pagu, paket, kontrak, rencana paket) dan matriks jabatan per unit (`PBJ-RKB`), semuanya bertanda
"bukan nilai SOP" dan dicabut di akhir run. Setiap penolakan diperiksa dengan jumlah berkas di
`App_Data/procurement-attachments` dan baris `PrcAttachment` (id, `IsCurrent`, `IsCancel`) sebelum dan sesudahnya.

### 5.1 Rincian uji API (`be018_rt.py`)

| ID | Skenario | Hasil |
| --- | --- | --- |
| `AT-PP-90-PAGU` | Pagu: unggah saat `DRAFT`; unggah dan tarik saat `PENDING_APPROVAL`; unggah sesudah `APPROVED` | 201; 409 `PBJ-VAL-083` "Pagu sedang menunggu persetujuan; …" ×2; 409 `PBJ-VAL-083` pesan final; berkas dan baris tidak bertambah |
| `AT-PP-88a` | Unggah PDF sah ke PR draf oleh pengusul | 201; amplop dan 14 field `ProcurementAttachmentResponse` sama; versi 1 |
| `AT-PP-88b` | `.html`; `.pdf` berisi HTML; `.exe` berganti nama; `.exe`; 11 MB | 422 `PBJ-VAL-080`, `081`, `081`, `080`, `082`; tanpa berkas tersimpan |
| `AT-PP-55` | Unggah pengganti | 201; versi 2 berlaku, versi 1 tetap ada, kategori `SPESIFIKASI` diwarisi |
| `AT-PP-88c` | Ganti versi 1 yang sudah diganti; tarik versi 2 dua kali | 409 `PBJ-VAL-083` "Lampiran yang akan diganti bukan versi yang berlaku."; 200; 409 `PBJ-VAL-083` "Lampiran ini sudah tidak berlaku." |
| `AT-PP-89-PR` | Budi (rekan satu unit, `ProcurementAttachment : Upload`, `ProcurementRequest : Read/Create/Update`) unggah, ganti versi, dan tarik lampiran PR draf milik Rina | Baca PR 200; 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen ini." ×3; berkas +0, baris 3 → 3; lampiran yang hendak ditarik tetap berlaku; daftar 200 (1 versi berlaku, sama dengan DB), unduh 200 |
| `AT-PP-56` | Pengguna Farmasi: daftar, unduh, unggah, tarik lampiran PR IGD | 404 semua; `errors` null |
| `AT-PP-88d` | Dokumen acak; lampiran acak; ganti lampiran acak | 404 semua; `errors` null |
| `AT-PP-90-PR-SUBMITTED` | PR `SUBMITTED`: Rina unggah dan tarik; Budi unggah | 409 `PBJ-VAL-083` "Pengajuan sedang diproses; …" ×3 (Budi mendapat 409, bukan 403: `PBJ-ASM-010`); tanpa perubahan; daftar dan unduh 200 |
| `AT-PP-90-PR-PENDING` | PR `PENDING_APPROVAL`: Rina unggah | 409 `PBJ-VAL-083` "Pengajuan sedang diproses; …" |
| `AT-PP-90-PR-APPROVED` | PR `APPROVED`: Rina unggah dan tarik | 409 `PBJ-VAL-083` pesan final ×2; tanpa perubahan |
| `AT-PP-91-PR` | PR `APPROVED`: Budi unggah | 409 `PBJ-VAL-083` pesan final, bukan 403 |
| `REG-PKT` | Paket `DRAFT`: unggah `DASAR_HPS` oleh Tim Pengadaan | 201 |
| `AT-PP-90-PR-CONVERTED` | Semua baris PR dipaketkan → `CONVERTED_TO_PACKAGE`; Rina unggah dan tarik; Budi unggah | 409 `PBJ-VAL-083` pesan final ×3 (catatan 2); tanpa perubahan |
| `KRIT-5` | Bawaan: Tim Pengadaan (pemegang `ProcurementContract : Update`) unggah ke kontrak `PENDING_APPROVAL`; pemeriksa tanpa `Update` unggah ke SPK `DRAFT` dan `PENDING_APPROVAL` | 409 `PBJ-VAL-083` "Dokumen sudah final; …" ×3, sama dengan perilaku sebelum task ini; tanpa perubahan |
| `D-1` | Arsip kontrak `DRAFT` tanpa kategori; kontrak `ACTIVE` | 201 (kategori menjadi `KONTRAK`); 201 |
| `D-2` | Pemeriksaan `RECORDED` dan NCR `OPEN` unggah `FOTO`; pemeriksaan dibatalkan | 201; 201; 409 `PBJ-VAL-083` pesan final |
| `D-3/D-4` | Addendum `DRAFT` pada kontrak `ACTIVE`: kategori `ADDENDUM`; tanpa kategori | 201; 201 dengan kategori `ADDENDUM` |

### 5.2 Rincian uji rencana kebutuhan dan rencana paket (`be018_rkb.py`)

| ID | Skenario | Hasil |
| --- | --- | --- |
| `AT-PP-80` | Rencana unit A1 dan A2 diajukan; unit A3 tanpa baris matriks diajukan | Tugas langkah 01 jatuh ke jabatan Kepala Departemen A1 dan A2; A3 → 409 `PBJ-VAL-091`, rencana tetap `DRAFT` |
| `AT-PP-90-RKB-PENDING` | Rencana A1 `PENDING_APPROVAL`: pengusul dan Kepala Departemen A1 (pembaca satu unit) unggah, ganti versi, tarik; pengusul unit A2 unggah | Unggah saat draf 201; 409 `PBJ-VAL-083` "Rencana kebutuhan sedang menunggu persetujuan; …" ×6; tanpa perubahan; unit lain 404 tanpa kode; lampiran tetap berlaku |
| `AT-PP-79` | Pembaca Pengadaan tanpa `ReadAmount` saat tahap Keuangan; sesudah `APPROVED` | Daftar kosong, unduh 404, tab Persetujuan 200; Keuangan melihat 1 lampiran dan dapat mengoreksi; sesudah `APPROVED`: daftar 1, unduh 200 |
| `AT-PP-90-RKB-APPROVED` | Rencana A1 `APPROVED`: pengusul dan pembaca semua unit unggah, ganti versi, tarik | 409 `PBJ-VAL-083` pesan final ×6; tanpa perubahan; unduh 200 |
| `AT-PP-90-RPK-PENDING` | Rencana paket dari baris rencana A1 (lewat `GET /plan-consolidations`): unggah saat `DRAFT`; diajukan; penyusun unggah, ganti versi, tarik; pengguna unit A2 tanpa izin rencana paket unggah | 201; 409 `PBJ-VAL-083` "Rencana paket sedang menunggu persetujuan; …" ×3; tanpa perubahan; 404 tanpa kode |
| `AT-PP-90-RPK-APPROVED` | Rencana paket `APPROVED`: penyusun unggah, ganti versi, tarik | 409 `PBJ-VAL-083` pesan final ×3; tanpa perubahan; unduh 200 |

**Tidak dijalankan:** uji unit otomatis (repository backend tidak memakai proyek test, sesuai pola Bank Darah); `dotnet ef`
tidak relevan (tanpa perubahan model); uji layar tidak diminta kartu task (source frontend tidak berubah; panel membaca pesan
server lewat `readApiError` untuk semua status).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PP-89` bagian PR: rekan satu unit pemegang `Upload` → 403 `PBJ-VAL-084`, pesan tetap; `PrcAttachment` tidak bertambah, lampiran tetap berlaku; daftar dan unduh 200 | Terpenuhi | `AT-PP-89-PR` (unggah, ganti versi, dan tarik) |
| (2) `AT-PP-90` bagian perencanaan-permintaan: PR `SUBMITTED` → pesan PR diproses; PR `APPROVED` → pesan final; rencana kebutuhan, rencana paket, pagu `PENDING_APPROVAL` → pesan masing-masing; ketiganya `APPROVED` → pesan final | Terpenuhi | `AT-PP-90-PR-SUBMITTED`, `-PENDING`, `-APPROVED`, `-CONVERTED`; `AT-PP-90-PAGU`; `AT-PP-90-RKB-PENDING`, `-APPROVED`; `AT-PP-90-RPK-PENDING`, `-APPROVED` |
| (3) `AT-PP-91` bagian PR: rekan satu unit ke PR `APPROVED` → 409, bukan 403; unit lain → 404 tanpa kode | Terpenuhi | `AT-PP-91-PR`, `AT-PP-90-PR-SUBMITTED` (Budi), `AT-PP-56` |
| (4) `AT-PP-88` diulang: 201, 422 `080`..`082`, 409 ganti versi dan tarik dengan pesan lama, 404 tanpa kode | Terpenuhi | `AT-PP-88a`..`d` |
| (5) Implementasi bawaan: pemegang `ProcurementContract : Update` ke kontrak `PENDING_APPROVAL` tetap 409 "Dokumen sudah final; …" | Terpenuhi | `KRIT-5` |
| (6) Regresi `AT-PP-55`, `56`, `79`, `80` | Terpenuhi | 5.1 dan 5.2; ditambah jendela unggah kontrak `D-1`..`D-4` dan paket `REG-PKT` |
| DoD: laporan, tanda roadmap, traceability | Terpenuhi | Laporan ini; `backend-roadmap.md` (judul kartu, baris Status, grafik, tabel task, gelombang) dan `requirement-traceability.md` ditandai ✅ |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | 403 baru memicu notifikasi Akses Ditolak global di frontend (`InstanceAxios`) selain pesan di panel lampiran. Konsekuensi ini diterima `PBJ-DEC-152`; tampilan layar divalidasi di `BE-PBJ-019` (`AT-PP-92`) |
| Masalah yang diketahui | (a) Rencana kebutuhan, rencana paket, dan pagu tidak pernah menjawab 403: penyedianya memberi `Edit` kepada siapa pun yang dapat membaca dokumen `DRAFT`/`RETURNED` (catatan 1). Itu aturan yang sudah ada dan di luar `PBJ-DEC-152`. (b) 13 jenis dokumen sub-modul lain masih menjawab "sudah final" untuk semua sebab sampai `BE-PBJ-019` (`KRIT-5`). (c) Kalimat F-2 di kontrak `kontrak-pelaksanaan` (`PBJ-KP-PERM` 1.2 bagian 4.1, `03-frontend-architecture.md` bagian 4.4.1 butir 2) baru menjadi riwayat sesudah `BE-PBJ-019` |
| Risiko tersisa | Klien yang menganggap semua penolakan ubah lampiran sebagai 409 akan menerima 403 untuk pengguna tanpa hak ubah. Frontend `51ec9ca78` membaca pesan server untuk semua status; konsumen lain tidak ditemukan |
| Perubahan sampingan | `NONE` |
| Interupsi | Dua percobaan uji diulang: asersi skrip `be018_rt.py` (dua cek) dan galat cetak konsol `be018_rkb.py`. Keduanya diperbaiki di skrip; source backend tidak berubah di antara run |
| Status Git | Kode, laporan, roadmap, dan traceability di-commit pengguna di `14a8e3177` (branch `sukmagp`). Pembaruan baris pembersihan data uji di laporan, roadmap, dan traceability sesudahnya belum di-commit |
| Langkah berikutnya | `FE-PBJ-013` (validasi `PBJ-DEC-151`, `AT-PP-86`, `AT-PP-87`); `BE-PBJ-019` (13 penyedia sub-modul lain); sesudahnya amandemen kalimat kontrak `kontrak-pelaksanaan` lewat `design-business-module` |
