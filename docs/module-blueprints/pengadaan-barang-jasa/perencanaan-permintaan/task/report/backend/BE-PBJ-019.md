# Laporan Perubahan Backend — `BE-PBJ-019`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-019` |
| Judul | Sebab penolakan unggah untuk dokumen sub-modul lain |
| Slice | Lampiran 13 jenis dokumen `kontrak-pelaksanaan` (7), `pemilihan-penyedia` (3), dan `manajemen-vendor` (3), roadmap backend revisi 5 |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task, grafik blok 5, gelombang 5, kartu `BE-PBJ-019` |
| Trace | `PBJ-DEC-152` a–d (approved 2026-12-14); `PBJ-ASM-010` (approved 2026-12-15); `PBJ-AC-050` bagian kontrak; temuan `kontrak-pelaksanaan` G-09 (`FE-PBJ-KP-010` P7, P8); jendela unggah `PBJ-DEC-142`, `143` (tidak berubah) |
| Contract version | `PBJ-PP-API` 1.7 §Common / Attachment; `PBJ-PP-VAL` 1.4 baris `PBJ-VAL-084` dan bagian 3.1 baris `pemilihan-penyedia`, `manajemen-vendor`, `kontrak-pelaksanaan`; `PBJ-PP-TEST` 1.6 `AT-PP-89`..`92`; `02-backend-architecture.md` amandemen 14 Desember 2026 (tabel sebab baris yang sama, catatan 3: pemeriksaan `CANCELLED` = `DocumentFinal`). Semua `approved` 2026-12-15. Task ini mewujudkan kontrak itu; kontrak tidak diubah. Satu delta tampilan dicatat di bagian 7 |
| Dependency | `BE-PBJ-018` ✅ (16 Desember 2026) |
| Klasifikasi | `MEDIUM` — skor 6: satu repository untuk source (0), berkas diperiksa 9–20 (1), berkas kode diubah 5 (1), logika sedang (1), memakai kontrak yang sudah disetujui (1), hanya query status yang sudah ada (1), berkaitan dengan otorisasi tetapi izin tidak berubah (1), tanpa perubahan UI (0) |
| Task mode | `CROSS-REPO` — backend sebagai target tulis; frontend hanya dibaca dan diuji lewat Playwright, source-nya tidak disentuh |
| Target tulis | Lima berkas service di `Areas/Corporate/ProcurementManagement/` (bagian 3.2); laporan ini, roadmap, dan traceability `perencanaan-permintaan` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `14a8e3177` (branch `sukmagp`, perubahan belum di-commit). Frontend `51ec9ca78` (branch `sukmagpV2`, tidak diubah oleh task ini; dua berkas `FE-PBJ-013` milik task lain belum di-commit) |
| Tanggal | 16–17 Desember 2026 |
| Status | ✅ Selesai — build pengguna berhasil; uji API 26/26 `PASS`; uji layar Playwright `AT-PP-92` 2/2 `PASS`; konfigurasi Wfl uji dan policy aktor dikembalikan. Delta tampilan notifikasi `AT-PP-92` diterima pengguna 17 Desember 2026 (bagian 7). Data uji dihapus lunak 17 Desember 2026 sesudah konfirmasi pengguna |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement`, Submodule `Contract` (Kontrak dan
Pelaksanaan), `Sourcing` (Pemilihan Penyedia), dan `Vendor` (Manajemen Vendor); prefix `Prc` `ACTIVE` di
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`; keberlakuan `NEW CODE` (seluruh berkas yang disentuh adalah kode
Pengadaan sendiri); tanpa entity dan tanpa migration, sehingga `QBE-MOD-002` tidak terpicu. QBE yang berlaku: `QBE-SVC-001`
(aturan sebab ditentukan di service penyedia, bukan di controller), `QBE-API-001` (bentuk respons dan kode status tetap
dari controller `Common` yang dibangun `BE-PBJ-018`), `QBE-PERM-001` (`[AccessController]`, `[AccessAction]`,
`[AccessPermission]` tidak berubah), `QBE-VAL-001` (kode galat dibawa exception service `Common`), `QBE-MOD-001` (setiap
berkas tetap di sub-modul pemiliknya). Aturan operasional dibaca dari suite `quilvian-engineering-skills` 1.18.0
`rules/backend/`; repository backend tidak menyimpan `agents/rules/`.

---

## 1. Masalah yang diperbaiki

`BE-PBJ-018` membangun mekanisme sebab di `Common` dan menerapkannya pada empat jenis dokumen `perencanaan-permintaan`.
Tiga belas jenis dokumen sub-modul lain masih memakai implementasi bawaan: setiap penolakan ubah lampiran yang bukan masalah
berkas dijawab 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah." Kalimat itu salah pada dua keadaan:

- Pengguna yang boleh membaca dokumen yang masih terbuka, tetapi tidak memegang izin ubahnya. Dokumennya belum final, yang
  kurang adalah haknya.
- Dokumen yang belum diputuskan tetapi sedang diproses, misalnya kontrak yang menunggu persetujuan. Dokumennya juga belum
  final, hanya jendela unggahnya sedang tertutup.

**Contoh:** Pak Andi, pemeriksa barang, boleh membaca SPK tetapi tidak boleh mengubahnya. Dulu ketika ia mencoba mengunggah
ke SPK draf, ia membaca "Dokumen sudah final", padahal SPK itu masih draf. Sekarang ia menerima 403 `PBJ-VAL-084` "Anda tidak
berhak mengubah lampiran dokumen ini." Bu Sari dari Tim Pengadaan memegang izin ubah kontrak. Saat kontrak menunggu
persetujuan, ia menerima 409 `PBJ-VAL-083` "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif."
Sesudah kontrak selesai, barulah ia menerima "Dokumen sudah final; …".

---

## 2. Proses bisnis

Alur unggah, ganti versi, dan tarik lampiran tidak berubah. Siapa yang boleh mengubah lampiran juga tidak berubah. Yang
berubah hanya cara server menjelaskan penolakan pada 13 jenis dokumen.

1. Pengguna membuka dokumen lalu memilih unggah, ganti versi, atau tarik lampiran.
2. Server menanyakan hak pengguna atas dokumen induk kepada penyedia akses jenis dokumen itu.
3. Dokumen tidak ada atau di luar cakupan baca → **404 tanpa kode** (tidak berubah).
4. Pengguna punya hak ubah → aturan kategori, berkas, versi, dan penarikan berjalan seperti sebelumnya.
5. Pengguna hanya punya hak baca → server menanyakan **sebab** kepada penyedia yang sama:
   - dokumen sudah diputuskan → **409** `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah.";
   - dokumen sedang diproses, atau memang tidak menerima lampiran → **409** `PBJ-VAL-083` dengan pesan per jenis dokumen;
   - dokumen masih di jendela unggah tetapi pengguna tidak memegang izin ubahnya → **403** `PBJ-VAL-084`
     "Anda tidak berhak mengubah lampiran dokumen ini.".
6. Bila dua sebab terjadi sekaligus, sebab keadaan dokumen yang dipakai (`PBJ-ASM-010`). Keadaan dokumen selalu diperiksa
   lebih dulu. Status yang tidak dikenal jatuh ke pesan final, sama dengan perilaku sebelum task ini.

Sebab per jenis dokumen sesudah task ini:

| Jenis dokumen | Tidak berhak (403) | Sedang diproses atau tanpa lampiran (409, pesan sendiri) | Sudah final (409) |
| --- | --- | --- | --- |
| `PBJ_CONTRACT` (arsip kontrak) | `DRAFT`, `RETURNED`, `ACTIVE` tanpa `ProcurementContract : Update` | `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL` — "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." | `COMPLETED`, `TERMINATED`, `REJECTED` |
| `PBJ_CONTRACT_ADDENDUM` | Addendum `DRAFT`/`RETURNED` pada kontrak `ACTIVE` tanpa `ProcurementContractAddendum : Update` | Addendum `PENDING_APPROVAL`, atau addendum draf pada kontrak yang tidak `ACTIVE` dan belum final — "Lampiran addendum hanya dapat diubah saat addendum Draf atau Dikembalikan dan kontraknya Aktif." | Addendum `APPROVED`/`REJECTED`, atau kontrak final |
| `PBJ_INSPECTION` | `RECORDED` pada kontrak belum final tanpa `ProcurementInspection : Create` | Tidak ada (catatan 3) | `CANCELLED`, atau kontrak final |
| `PBJ_NCR` | `OPEN` pada kontrak belum final tanpa `ProcurementNonConformance : Create` | Tidak ada | `CLOSED`, atau kontrak final |
| `PBJ_BAST` | Tidak pernah | Selalu — "BAST tidak menerima lampiran. Unggah berkas BAST bertanda tangan ke pemeriksaannya." | Tidak pernah |
| `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION` | Tidak pernah | Selalu — "Dokumen ini tidak menerima lampiran." | Tidak pernah |
| `PBJ_PACKAGE` | `DRAFT`/`PREPARATION_RETURNED` tanpa `ProcurementPackage : Update`, termasuk evaluator yang ditugaskan | `PREPARATION_PENDING_APPROVAL`, `READY_FOR_RFQ`, `RFQ_OPEN`, `EVALUATION`, `AWARD_PENDING_APPROVAL` — "Dokumen persiapan paket hanya dapat diubah saat paket Draf atau Dikembalikan." | `AWARDED`, `ORDERED`, `REJECTED`, `CANCELLED` |
| `PBJ_RFQ` | RFQ `DRAFT`/`SENT`/`CLOSED` pada paket `READY_FOR_RFQ`/`RFQ_OPEN`/`EVALUATION` tanpa hak ubah RFQ/penawaran | RFQ `DRAFT`/`SENT`/`CLOSED` pada paket lain yang belum diputuskan — "Lampiran RFQ hanya dapat diubah selama paket berada di tahap RFQ atau evaluasi." | RFQ `FAILED`/`CANCELLED`, atau paket sudah diputuskan |
| `PBJ_PACKAGE_AWARD` | Tidak pernah | Selalu — "Penetapan pemenang tidak menerima lampiran." | Tidak pernah |
| `PBJ_VENDOR_DOCUMENT` | `PENDING` dan pengguna bukan pengunggahnya | Tidak ada | `VERIFIED`, `REJECTED`, `CANCELLED` |
| `PBJ_VENDOR_EVALUATION` | `DRAFT` tanpa `ProcurementVendorEvaluation : Update` | Tidak ada | `FINAL`, `SUPERSEDED`, `CANCELLED` |
| `PBJ_VENDOR_STATUS` | `DRAFT`/`RETURNED` dan pengguna bukan pengusulnya | `PENDING_APPROVAL` — "Pengajuan perubahan status vendor sedang menunggu persetujuan; lampiran hanya dapat diubah saat pengajuan Draf atau Dikembalikan." | `APPROVED`, `REJECTED`, `CANCELLED` |

Seluruh 17 penyedia akses lampiran Pengadaan kini menimpa `GetEditDenialAsync`: empat dari `BE-PBJ-018` dan 13 dari task ini.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Common/Services/IProcurementDocumentAccessProvider.cs` (record `ProcurementAttachmentEditDenial`, pabrik `Final`,
  `NotPermitted`, `OutsideWindow`), `Common/Services/ProcurementAttachmentService.cs` (`RequireAccessAsync`),
  `Common/Controllers/ProcurementAttachmentsController.cs` — dibaca, tidak diubah.
- Lima berkas penyedia pada bagian 3.2, termasuk `GetAccessLevelAsync`/`Get…AccessAsync` yang sudah ada sebagai sumber
  himpunan jendela unggah.
- `Common/Constants/ProcurementStatuses.cs` (nilai status kontrak, addendum, pemeriksaan, NCR, paket, RFQ, vendor),
  `ProcurementContractAttachmentCategoryPolicy` (dipastikan tidak tersentuh).
- Frontend (baca saja, untuk `AT-PP-92`): `src/lib/axiosInstance/InstanceAxios.jsx` (`notifyAccessDenied`, baris
  1102–1112 dan 1310–1315), `src/components/providers/app-notification-provider.jsx`,
  `src/lib/hooks/corporate/procurement/use-procurement-attachments.jsx`,
  `src/components/view/corporate/procurement/contract/contract-detail-view.jsx`.
- Kontrak: `PBJ-PP-API` 1.7, `PBJ-PP-VAL` 1.4 bagian 3.1, `PBJ-PP-TEST` 1.6 `AT-PP-89`..`92`, `02-backend-architecture.md`
  amandemen 14 Desember 2026.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Contract/Services/ProcurementContractAccessProvider.cs` | Himpunan `PendingStatuses`; konstanta pesan `ContractOutsideWindowMessage`, `AddendumOutsideWindowMessage`, `BastNoAttachmentMessage`, `NoAttachmentMessage`; method `GetContractEditDenialAsync`, `GetAddendumEditDenialAsync`, `GetInspectionEditDenialAsync`, `GetNonConformanceEditDenialAsync`; tujuh penyedia (`ContractAttachmentAccessProvider`, `ContractAddendumAttachmentAccessProvider`, `ContractCompletionAccessProvider`, `ContractTerminationAccessProvider`, `InspectionAttachmentAccessProvider`, `BastAccessProvider`, `NonConformanceAttachmentAccessProvider`) menimpa `GetEditDenialAsync`. +124 |
| `Sourcing/Services/ProcurementSourcingAccessProvider.cs` | Himpunan `PackageDecidedStatuses`, `PackageInProcessStatuses`; konstanta `PackageOutsideWindowMessage`, `RfqOutsideWindowMessage`, `AwardNoAttachmentMessage`; method `GetPackageEditDenialAsync`, `GetRfqEditDenialAsync`; tiga penyedia (`PackageAttachmentAccessProvider`, `RfqAttachmentAccessProvider`, `AwardApprovalAccessProvider`) menimpa `GetEditDenialAsync`. +83 |
| `Vendor/Services/ProcurementVendorDocumentService.cs` | `GetAttachmentEditDenialAsync`; `VendorDocumentAttachmentAccessProvider` menimpa `GetEditDenialAsync`. +21 |
| `Vendor/Services/ProcurementVendorEvaluationService.cs` | `GetAttachmentEditDenialAsync`; `VendorEvaluationAttachmentAccessProvider` menimpa `GetEditDenialAsync`. +20 |
| `Vendor/Services/ProcurementVendorStatusService.cs` | Konstanta `AttachmentPendingApprovalMessage`; `GetAttachmentEditDenialAsync`; `VendorStatusRequestAccessProvider` menimpa `GetEditDenialAsync`. +28 |

Jumlah: 5 berkas, +276/−0. Tidak ada baris lama yang diubah: `Get…AccessAsync`, himpunan jendela yang sudah ada, dan
registrasi DI tetap. Akhir baris LF dipertahankan seperti semula.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `POST /attachments` dan `POST /attachments/{id}/deactivate` untuk 13 jenis dokumen di atas kini dapat menjawab **403** `PBJ-VAL-084` dan 409 `PBJ-VAL-083` dengan pesan per sebab, sesuai `PBJ-PP-API` 1.7 dan `PBJ-PP-VAL` 1.4 bagian 3.1. Jawaban 201, 422, 404, dan dua pesan 409 lama (ganti versi bukan berlaku, tarik lampiran tidak berlaku) tidak berubah. Tanpa endpoint, DTO, atau izin baru |
| Database | Tanpa entity dan migration. Sebab dibaca dari kolom `Status`/`VerificationStatus` dokumen dan status kontrak atau paket induk yang sudah ada. Query baru hanya dijalankan pada jalur penolakan |
| Keamanan/Auth | Izin dan siapa yang mendapat `Edit` tidak berubah. Sebab hanya ditanyakan sesudah `GetAccessAsync` menjawab `Read`, sehingga pengguna di luar cakupan tetap 404 dan keberadaan dokumen tidak bocor |

---

## 4. Dokumentasi endpoint

#### Corporate / Procurement Management / Common / Attachment

Base URL: `api/v1/corporate/procurement-management/attachments`

| Method | Path | Kegunaan | Hak akses | Kode status sesudah task ini |
| --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar lampiran dokumen | `ProcurementAttachment : Read` dan hak baca dokumen induk | Tidak berubah: 200; 404 tanpa kode; 422 `PBJ-VAL-080` |
| `POST` | `/` | Unggah (multipart), `ReplacesAttachmentId` untuk versi baru | `ProcurementAttachment : Upload` dan hak ubah dokumen induk | 201; 404 tanpa kode; **403 `PBJ-VAL-084`**; 409 `PBJ-VAL-083` dengan pesan per sebab untuk 17 jenis dokumen; 422 `PBJ-VAL-080`/`081`/`082` |
| `GET` | `/{id}/download` | Unduh | `ProcurementAttachment : Read` dan hak baca dokumen induk | Tidak berubah: 200 berkas; 404 tanpa kode |
| `POST` | `/{id}/deactivate` | Tarik lampiran | `ProcurementAttachment : Upload` dan hak ubah dokumen induk | 200; 404 tanpa kode; **403 `PBJ-VAL-084`**; 409 `PBJ-VAL-083` dengan pesan per sebab |

Contoh jawaban baru pada arsip kontrak:

```json
{
  "success": false,
  "statusCode": 403,
  "message": "Anda tidak berhak mengubah lampiran dokumen ini.",
  "data": null,
  "errors": { "code": "PBJ-VAL-084" },
  "timestamp": "2026-12-17T10:02:12"
}
```

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif.",
  "data": null,
  "errors": { "code": "PBJ-VAL-083" },
  "timestamp": "2026-12-17T10:02:15"
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Diagnostik editor (VS Code, tingkat Warning ke atas) atas lima berkas | Kosong. Bukan bukti kompilasi | Informasi | `getDiagnostics` sesi |
| `dotnet build` | Dijalankan pengguna; DLL 17 Desember 2026 09.58, sesudah perubahan source terakhir (16 Desember 2026 15.00). Backend dijalankan pengguna di `https://localhost:7184` (proses mulai 09.59) | `PASS` | Laporan pengguna; cap waktu `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API `be019_rt.py`, run pertama | Berhenti sebelum membuat data: `ConnectionRefusedError` pada port 7184 karena backend belum selesai menyala. Tidak ada fixture yang tercipta | Galat lingkungan | `be019_rt.run1.log` (scratchpad sesi) |
| Uji API `be019_rt.py`, run `20261217100105` | **26/26 `PASS`**, rincian 5.1 | `PASS` | `be019.results.json`, `be019_rt.run2.log` |
| Uji layar Playwright `be019_pw.cjs` (`AT-PP-92`) | **2/2 `PASS`**, rincian 5.2 | `PASS` | `be019.pw.results.json`, `be019_pw.run1.log`, `shots/BE019-G1-403-panel.png`, `shots/BE019-G2-409-kontrak.png` |
| Pengembalian Wfl | Sesudah run: tujuh definisi (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`, `PBJ-KTR-ADD`, `PBJ-VND-BLOKIR`) kembali `IsActive` false, status `Draft`, 0 matriks aktif | `PASS` | `SELECT` sesudah uji |
| Pengembalian policy aktor | `ProcurementContract : Update` Tim Pengadaan dicabut untuk `AT-PP-92-403`, lalu dipulihkan (`http` 200, daftar aksi kembali memuat `Update`) | `PASS` | `be019.pw.results.json` |
| Pembersihan data uji | Dijalankan 17 Desember 2026 sesudah konfirmasi pengguna: `cleanup_be019.py` untuk fixture `be019.fixture.json` (run `20261217100105`), dry run, apply, dry run ulang 0 baris hidup. Hapus lunak: 6 paket beserta 4 RFQ, 8 undangan RFQ, 8 penawaran dan barisnya, 4 penetapan, 6 butir checklist, 6 butir paket dan sumbernya; 3 kontrak beserta termin, tahap, butir, unit, 1 addendum, 3 pemeriksaan, 3 BAST, 1 NCR; 1 PR dan 6 barisnya (dilepas dari paket); 1 pagu dan 3 komitmen; 21 lampiran; 6 barang katalog; 3 supplier beserta profil vendor, kategori, 2 dokumen vendor, 1 penilaian dan 3 skornya, 1 pengajuan status; 97 policy Akses Role; 6 penempatan organisasi, 6 relasi pengguna–unit, 6 pegawai, 6 jabatan, 2 unit (kode diberi akhiran `-DEL-20261217100105`); 6 akun dinonaktifkan dan dikunci. Diperiksa lewat `SELECT`: 0 unit, paket, kontrak, pagu, supplier, policy, dan lampiran akun uji yang hidup; 0 akun aktif. Berkas fisik di `App_Data/procurement-attachments`, riwayat dokumen, dan instance Wfl dibiarkan sebagai jejak | `PASS` | `cleanup_be019.dry.log`, `cleanup_be019.apply.log`, `cleanup_be019.dry2.log` (scratchpad sesi) |

Semua aktor uji non-SuperAdmin, dibuat lewat API di unit `TEST-PBJ BE019 IGD` dan `TEST-PBJ BE019 Pengadaan`: pengusul IGD,
verifikator, penyetuju, Tim Pengadaan (`proc`), pemeriksa (`insp`), dan peninjau (`rev`). Policy Akses Role dipasang per
jabatan:

| Aktor | Izin yang relevan untuk uji ini |
| --- | --- |
| `proc` (Tim Pengadaan) | `ProcurementAttachment : Read, Upload`; `ProcurementPackage`, `ProcurementRfq`, `ProcurementQuotation` termasuk `Update`; `ProcurementContract : Read, Create, Update, Submit, Monitor, ReadAllUnits, ReadPrice`; `ProcurementContractAddendum` termasuk `Update`; `ProcurementInspection : Read` dan `ProcurementNonConformance : Read` saja; `ProcurementVendorDocument : Read, Create`; `ProcurementVendorEvaluation` termasuk `Update`; `ProcurementVendorStatusRequest : Read, Create` |
| `insp` (pemeriksa) | `ProcurementAttachment : Read, Upload`; `ProcurementContract : Read` saja; `ProcurementInspection : Read, Create, Cancel`; `ProcurementNonConformance : Read, Create` |
| `rev` (peninjau) | `ProcurementAttachment : Read, Upload`; `ProcurementPackage : Read, ReadAllUnits`; `ProcurementRfq`, `ProcurementQuotation`, `ProcurementVendorDocument`, `ProcurementVendorEvaluation`, `ProcurementVendorStatusRequest` : `Read` saja |

Fixture run `20261217100105`: enam paket (tiga `ORDERED` beserta kontrak, satu `READY_FOR_RFQ`, satu
`AWARD_PENDING_APPROVAL`, satu `DRAFT`), kontrak `SPK-000044` `ACTIVE` dengan addendum, kontrak `PENDING_APPROVAL`, SPK
`DRAFT`, tiga pemeriksaan (satu dibatalkan, satu dengan NCR dan BAST, satu `PMR-000056` untuk Playwright), dokumen vendor NIB
(`PENDING`) dan NPWP (`VERIFIED`), penilaian vendor `DRAFT`, dan pengajuan status vendor. Basis data `QuilvianNewDevSukma`;
SQL dari agent hanya `SELECT`. Approval uji memakai matriks `SpecificUser` fallback bertanda "bukan nilai SOP" yang dicabut
di akhir run. Setiap penolakan diperiksa dengan jumlah berkas di `App_Data/procurement-attachments` dan baris
`PrcAttachment` sebelum dan sesudahnya; seluruh penolakan menunjukkan selisih berkas 0 dan jumlah baris tetap.

### 5.1 Rincian uji API (`be019_rt.py`)

| ID | Skenario | Hasil |
| --- | --- | --- |
| `PS-PKG-403` | Paket `DRAFT`: peninjau (baca paket tanpa `Update`, memegang `Upload`) unggah | 403 `PBJ-VAL-084` pesan tetap; berkas +0, baris 1 → 1 |
| `REG-PS-PKG` | Paket `DRAFT`: Tim Pengadaan unggah `KAK_TOR` dan `DASAR_HPS` | 201 ×2 |
| `PS-PKG-READY` | Paket `READY_FOR_RFQ`: Tim Pengadaan unggah dan tarik; peninjau unggah | 409 `PBJ-VAL-083` "Dokumen persiapan paket hanya dapat diubah saat paket Draf atau Dikembalikan." ×3 (peninjau mendapat 409, bukan 403: `PBJ-ASM-010`); tanpa perubahan |
| `PS-RFQ-403` | RFQ `SENT` pada paket `RFQ_OPEN`: peninjau unggah | 403 `PBJ-VAL-084`; tanpa berkas tersimpan |
| `REG-PS-RFQ` | RFQ `SENT`: Tim Pengadaan unggah `SURAT_PENAWARAN_HARGA` | 201 |
| `PS-RFQ-OUTSIDE` | RFQ `CLOSED` pada paket `AWARD_PENDING_APPROVAL`: unggah dan tarik; unggah ke paketnya | 409 `PBJ-VAL-083` "Lampiran RFQ hanya dapat diubah selama paket berada di tahap RFQ atau evaluasi." ×2; paket 409 pesan paket; tanpa perubahan |
| `PS-AWARD` | Penetapan pemenang menunggu persetujuan dan sudah disetujui: unggah | 409 `PBJ-VAL-083` "Penetapan pemenang tidak menerima lampiran." ×2 |
| `PS-FINAL` | Paket `ORDERED` dan RFQ-nya: unggah | 409 `PBJ-VAL-083` pesan final ×2 |
| `AT-PP-89-SPK` | Pemeriksa (`ProcurementContract : Read` tanpa `Update`, memegang `Upload`) unggah, ganti versi, dan tarik lampiran SPK `DRAFT` | 403 `PBJ-VAL-084` pesan tetap ×3; berkas +0, baris 2 → 2; lampiran tetap berlaku; daftar 200, unduh 200 |
| `AT-PP-90-KTR` | Tim Pengadaan pemegang `ProcurementContract : Update` unggah dan tarik pada kontrak `PENDING_APPROVAL` | 409 `PBJ-VAL-083` "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." ×2; tanpa perubahan |
| `AT-PP-91-KTR` | Pemeriksa tanpa `Update` unggah ke kontrak `PENDING_APPROVAL` | 409 `PBJ-VAL-083` pesan arsip kontrak, bukan 403 |
| `KTR-ACTIVE-403` | Kontrak `ACTIVE` (jendela `PBJ-DEC-142`): pemeriksa tanpa `Update` unggah | 403 `PBJ-VAL-084` |
| `D-1` | Arsip kontrak `DRAFT` (tiga kontrak, kategori `KONTRAK` dan `LAINNYA`); kontrak `ACTIVE` kategori `JAMINAN` | 201 semua |
| `KTR-NCR-403` | NCR `OPEN` pada kontrak `ACTIVE`: Tim Pengadaan tanpa `ProcurementNonConformance : Create` unggah dan tarik | 403 `PBJ-VAL-084` ×2; tanpa perubahan |
| `KTR-INSP-403` | Pemeriksaan `RECORDED` pada kontrak `ACTIVE`: Tim Pengadaan tanpa `ProcurementInspection : Create` unggah | 403 `PBJ-VAL-084`; tanpa perubahan |
| `KTR-INSP-CANCELLED` | Pemeriksaan `CANCELLED`: pemeriksa pemegang `Create` unggah dan tarik | 409 `PBJ-VAL-083` pesan final ×2 (catatan 3); tanpa perubahan |
| `D-2` | Pemeriksaan `RECORDED` dan NCR `OPEN`: pemeriksa unggah `FOTO` | 201 ×2 |
| `KTR-NO-ATTACHMENT` | BAST, penyelesaian, pemutusan: unggah | 409 `PBJ-VAL-083`: "BAST tidak menerima lampiran. Unggah berkas BAST bertanda tangan ke pemeriksaannya."; "Dokumen ini tidak menerima lampiran." ×2 |
| `D-3/D-4` | Addendum `DRAFT` pada kontrak `ACTIVE`: kategori `ADDENDUM`; tanpa kategori | 201; 201 dengan kategori `ADDENDUM` |
| `KTR-ADD-PENDING` | Addendum `PENDING_APPROVAL`: pemegang `ProcurementContractAddendum : Update` unggah dan tarik | 409 `PBJ-VAL-083` "Lampiran addendum hanya dapat diubah saat addendum Draf atau Dikembalikan dan kontraknya Aktif." ×2; tanpa perubahan |
| `VD-DOC-403` | Dokumen vendor `PENDING`: bukan pengunggah (baca dan `Upload`) unggah dan tarik | 403 `PBJ-VAL-084` ×2; tanpa perubahan |
| `VD-DOC-FINAL` | Dokumen vendor `VERIFIED`: pengunggah unggah dan tarik | 409 `PBJ-VAL-083` pesan final ×2 |
| `VD-EVAL-403` | Penilaian vendor `DRAFT`: peninjau tanpa `ProcurementVendorEvaluation : Update` unggah | 403 `PBJ-VAL-084`; tanpa perubahan |
| `VD-STATUS-403` | Pengajuan status vendor `DRAFT`: bukan pengusul unggah | 403 `PBJ-VAL-084`; tanpa perubahan |
| `VD-STATUS-PENDING` | Pengajuan status vendor `PENDING_APPROVAL`: pengusul unggah dan tarik; peninjau unggah | 409 `PBJ-VAL-083` "Pengajuan perubahan status vendor sedang menunggu persetujuan; …" ×3; tanpa perubahan |
| `REG-VD` | Pengunggah dokumen `PENDING` (NIB, NPWP sebelum diverifikasi), pemegang `Update` penilaian `DRAFT`, pengusul status `DRAFT` | 201 ×4 |

### 5.2 Rincian uji layar `AT-PP-92` (`be019_pw.cjs`)

Aktor `proc` membuka detail kontrak `SPK-000044` (`ACTIVE`) di layar Kontrak dan Pelaksanaan. Source frontend tidak diubah.

| ID | Skenario | Hasil |
| --- | --- | --- |
| `AT-PP-92-403` | Sebelum dicabut: detail 200, tombol unggah tampil, pilihan kategori "Kontrak / SPK bertanda tangan", "Jaminan", "Lainnya", 2 baris lampiran. `ProcurementContract : Update` dicabut lewat API Akses Role selagi layar terbuka, lalu pengguna mengunggah | Unggah 403 `PBJ-VAL-084`; panel lampiran menampilkan pesan server "Anda tidak berhak mengubah lampiran dokumen ini."; kontrak tidak dimuat ulang (0 panggilan); `InstanceAxios` mengirim satu event `quilvian:access-denied` (status 403, pesan sama); tidak ada dialog peramban; teks "Akses Ditolak" yang terlihat 0; baris lampiran tetap 2. Izin dipulihkan (`http` 200) |
| `AT-PP-92-409` | Pemeriksaan `PMR-000056` dibatalkan dari tab lain (200), lalu pengguna mengunggah ke pemeriksaan itu dari layar yang masih terbuka | Unggah 409 `PBJ-VAL-083`; panel menampilkan "Dokumen sudah final; lampiran tidak dapat diubah."; kontrak dimuat ulang satu kali (200); baris pemeriksaan berstatus Dibatalkan; panel menjadi hanya baca (tombol unggah, ganti versi, tarik, dan pilihan kategori hilang); tanpa event akses ditolak; tanpa dialog |

Tangkapan layar `BE019-G1-403-panel.png` memperlihatkan peringatan merah di panel lampiran berisi pesan server dan tidak ada
notifikasi global.

**Tidak dijalankan:** uji unit otomatis (repository backend tidak memakai proyek test, sesuai pola Bank Darah); `dotnet ef`
tidak relevan (tanpa perubahan model).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PP-89` bagian SPK: pemeriksa (`ProcurementContract : Read` tanpa `Update`) mengunggah ke SPK `DRAFT` → 403 `PBJ-VAL-084`, tanpa berkas tersimpan | Terpenuhi | `AT-PP-89-SPK` (unggah, ganti versi, tarik); `GetContractEditDenialAsync` |
| (2) `AT-PP-90` bagian kontrak: pemegang `ProcurementContract : Update` mengunggah ke kontrak `PENDING_APPROVAL` → 409 `PBJ-VAL-083` dengan pesan arsip kontrak | Terpenuhi | `AT-PP-90-KTR` |
| (3) `AT-PP-91` bagian kontrak: pemeriksa yang sama mengunggah ke kontrak `PENDING_APPROVAL` → 409, bukan 403 | Terpenuhi | `AT-PP-91-KTR`; juga `PS-PKG-READY` dan `VD-STATUS-PENDING` (peninjau) |
| (4) Setiap baris tabel sebab lain punya sekurang-kurangnya satu skenario runtime | Terpenuhi, tanpa skenario yang dikecualikan | Addendum `PENDING_APPROVAL`: `KTR-ADD-PENDING`. Pemeriksaan `CANCELLED`: `KTR-INSP-CANCELLED`. NCR `OPEN` tanpa `Create`: `KTR-NCR-403`. BAST, penyelesaian, pemutusan: `KTR-NO-ATTACHMENT`. Penetapan pemenang: `PS-AWARD`. Paket `READY_FOR_RFQ`: `PS-PKG-READY`. Paket draf tanpa `Update`: `PS-PKG-403`. RFQ di luar tahap: `PS-RFQ-OUTSIDE`. Dokumen vendor `PENDING` dan `VERIFIED`: `VD-DOC-403`, `VD-DOC-FINAL`. Penilaian `DRAFT` tanpa `Update`: `VD-EVAL-403`. Pengajuan status `PENDING_APPROVAL`: `VD-STATUS-PENDING`. Tambahan: `KTR-ACTIVE-403`, `KTR-INSP-403`, `PS-RFQ-403`, `VD-STATUS-403`, `PS-FINAL` |
| (5) Regresi: jendela unggah sah tetap 201 (`D-1`..`D-4`, satu unggahan sah per sub-modul) | Terpenuhi | `D-1`, `D-2`, `D-3/D-4` (kontrak-pelaksanaan); `REG-PS-PKG`, `REG-PS-RFQ` (pemilihan-penyedia); `REG-VD` (manajemen-vendor) |
| (6) `AT-PP-92` lewat Playwright tanpa mengubah source frontend: 403 menampilkan pesan server di panel dan notifikasi Akses Ditolak, dokumen induk tidak dimuat ulang; 409 di layar `kontrak-pelaksanaan` memuat ulang dokumen induk | Terpenuhi dengan satu delta tampilan yang diterima pengguna 17 Desember 2026 | `AT-PP-92-403`, `AT-PP-92-409`. Pesan panel, tanpa muat ulang pada 403, dan muat ulang pada 409 terbukti. Notifikasi Akses Ditolak global tidak terlihat walaupun event-nya dikirim; lihat bagian 7 |
| DoD: laporan, tanda roadmap, traceability | Terpenuhi | Laporan ini; `backend-roadmap.md` (judul kartu, baris Status, grafik, tabel task) dan `requirement-traceability.md` ditandai ✅ |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Delta kontrak yang diterima | Kontrak menyebut 403 memicu "notifikasi Akses Ditolak global" (`PBJ-PP-API` 1.7 `contracts/api-contract.md` baris 337, hasil yang diharapkan `AT-PP-92`, dan baris risiko kartu `BE-PBJ-018` di roadmap). Kenyataannya di frontend `51ec9ca78`: `InstanceAxios.jsx` mengirim event `quilvian:access-denied`, tetapi `AccessDeniedListener` di `app-notification-provider.jsx` tidak dipasang di layout mana pun, sehingga tidak ada notifikasi yang terlihat. Pengguna sudah melihat pesan yang benar di panel lampiran. Pengguna memilih menerima perilaku ini dan menandai ✅ (17 Desember 2026). Source frontend tidak diubah. Kalimat kontrak dan roadmap itu dikoreksi kemudian lewat `design-business-module`, bersama tindak lanjut `kontrak-pelaksanaan` di bawah |
| Tindak lanjut di luar cakupan | Sesudah task ini, kalimat F-2 di kontrak `kontrak-pelaksanaan` sudah menjadi riwayat dan perlu diamandemen lewat `design-business-module` `kontrak-pelaksanaan`: `PBJ-KP-PERM` 1.2 bagian 4.1, `03-frontend-architecture.md` `kontrak-pelaksanaan` bagian 4.4.1 butir 2, dan baris F-2 `PBJ-KP-API` 1.2 |
| Masalah yang diketahui | BAST, penyelesaian, pemutusan, dan penetapan pemenang tidak pernah memberi `Edit`, sehingga setiap pembacanya yang mencoba mengunggah selalu menerima pesan "tidak menerima lampiran". Itu sesuai tabel sebab. Pemeriksaan dan NCR tidak punya keadaan "sedang diproses" (catatan 3) |
| Risiko tersisa | Permukaan regresi terbesar di rantai ini: 13 penyedia di tiga sub-modul. Diredam dengan tidak mengubah `Get…AccessAsync` sama sekali (siapa yang mendapat `Edit` tetap) dan dengan satu skenario per baris tabel sebab beserta regresi jendela unggah per sub-modul. Klien lain yang menganggap semua penolakan lampiran sebagai 409 akan menerima 403; konsumen lain selain frontend `51ec9ca78` tidak ditemukan |
| Perubahan sampingan | `NONE` |
| Interupsi | Run pertama uji API gagal tersambung karena backend belum selesai menyala; tidak ada data yang tercipta. Source backend tidak berubah di antara run |
| Pembersihan data uji | Selesai 17 Desember 2026 sesudah konfirmasi pengguna; rincian di bagian 5. Skrip `cleanup_be019.py` memakai pola `cleanup_be018.py`, ditambah dokumen vendor, penilaian vendor beserta skornya, `WfpOrganizationAssignment`, `AspNetUserOrganization`, dan lampiran dokumen vendor |
| Status Git | Kode, laporan, roadmap, dan traceability belum di-commit. Commit dilakukan pengguna |
| Langkah berikutnya | Amandemen kontrak `kontrak-pelaksanaan` dan koreksi kalimat "notifikasi Akses Ditolak" lewat `design-business-module`; penyegaran metadata sub-modul lewat `manage-module-blueprint` |
