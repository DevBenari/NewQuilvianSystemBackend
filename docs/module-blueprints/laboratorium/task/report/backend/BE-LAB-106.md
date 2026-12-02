# Laporan Perubahan Backend — `BE-LAB-106`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-106` |
| Judul | Terbit versi dokumen, arsip privat, gerbang, ringkasan, cetak dan unduh |
| Slice | `S17-1` penyerahan hasil kepada pasien — gelombang `MVP-17b` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6aw.3 |
| Trace | `FR-22.1`, `FR-22.2`, `FR-22.4`, `FR-22.5`; `LAB-DEC-139`, `140`, `185`, `284`, `289`, `291`, `293`..`297`; `02-backend-architecture.md` 34.1, 34.4, 34.10 no. 1, 5, 6, 7, 10, 34.11; `INV-70`..`INV-73`, `INV-79`, `INV-81` |
| Contract version | `LAB-API-v1` **`r51`** 46.2 (ringkasan, berkas versi); `LAB-VAL-v1` **`r23`** `VAL-167`, `VAL-170`; `LAB-STATE-v1` **`r13`** 15.2 (versi); `LAB-PERM-v1` **revision 19** 21.3 — **`approved` 2026-11-27** (Yoga Aji Pratama) |
| Dependency | `BE-LAB-105` — selesai 2026-11-30 |
| Klasifikasi | `HEAVY` — repository 0, berkas diperiksa 2 (±25), berkas diubah 2 (2 baru, 5 diubah), logika 2 (gerbang lima kode, terbit idempoten di luar transaksi), kontrak API 1 (dua endpoint baru), database 1 (menulis dua tabel `AGG-LAB-04`, nol skema), keamanan 2 (arsip berkas hasil pasien, token verifikasi) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab, `Program.cs`; laporan, roadmap, traceability. **Tanpa** migration, **tanpa** menulis basis data bersama, **tanpa** commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `5eb38bcb` (branch `yoga`); `BE-LAB-105` masih di working tree |
| Tanggal | 2026-11-30 (kode) — 2026-12-01 (verifikasi) |
| Status | ✅ **Selesai — batas verifikasi**: build lulus; harness SQLite **68/68**; kontrol negatif **2/2** tertangkap. **Sisa:** uji HTTP di devYoga (menunggu migration `BE-LAB-104` diterapkan, `MVP-17e` no. 1) dan `FileStorage:PrivateRootPath` server (`MVP-17e` no. 4) |

### Gerbang masukan

| Butir | Hasil |
| --- | --- |
| Status task | `SIAP DIKERJAKAN` — `BE-LAB-105` selesai 2026-11-30 |
| Kontrak | Empat kontrak `approved` 2026-11-27; nol perubahan kontrak pada task ini |
| Hash masukan | 13 berkas pada tabel *Hash masukan* traceability `MVP-17` dihitung ulang (`tr -d '\r' \| sha256sum`) — **13/13 sama** |
| Source | Di atas `5eb38bcb`; selisih modul Lab hanya berkas `BE-LAB-105` (working tree) — tidak basi |

### Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Governance terbaca | `AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`; `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Lab` — **`ACTIVE`** |
| Keberlakuan | `LabPatientDeliveryGate`, `LabPatientResultFileStore` = **`NEW CODE`**; `LabPatientResultDocumentService`, `LabPatientResultController`, `LabPatientResultDtos` = **`NEW CODE`** (diperluas dari `BE-LAB-105`/`104`); `LabOrderService.cs`, `Program.cs` = **`TOUCHED LEGACY`** (aditif) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-SVC-001` (controller → service, tanpa `DbContext`), `QBE-API-001` (`ApiResponse`; `404/409/422`; `409` ber-`code`), `QBE-PERM-001` (`[AccessAction]` + `[AccessPermission]`), `QBE-DTO-001` (respons DTO, nol entity), `QBE-VAL-001` (`VAL-167`, `VAL-170`), `QBE-LOG-001` (cetak/unduh dicatat, isi di teks pesan), `QBE-TXN-001` (dokumen + versi satu `SaveChanges`; terbit **di luar** transaksi `complete`) |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*` — nol entity/konfigurasi baru (milik `BE-LAB-104`); `QBE-DB-*` — nol migration |
| Wewenang migration | Tidak diperlukan — nol perubahan skema |
| Pengecualian | Nol |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-LAB-105`, petugas hanya dapat melihat *Preview* bertanda air. Belum ada **dokumen resmi** yang berversi,
terarsip, dan bertoken verifikasi; belum ada **satu rumus gerbang** yang memutuskan kapan hasil boleh diserahkan; dan
belum ada jalan mencetak atau mengunduh PDF final.

Task ini membangun: terbit **versi 1** otomatis sesudah order *Selesai* (dan pemulihan saat dibuka), **arsip privat**
ber-SHA-256, **gerbang** lima kode yang dipakai bersama ringkasan dan setiap tindakan penyerahan, **ringkasan** dokumen
per order, serta **cetak/unduh** PDF arsip yang terbuka tanpa sandi tetapi menolak penyuntingan.

## 2. Proses bisnis

**Jalur normal.**

1. Analis menyelesaikan order PK `26000200` (samaran): `PUT …/lab-orders/{id}/complete` → `200`, bentuk respons tidak
   berubah.
2. **Sesudah** commit penyelesaian, backend menerbitkan dokumen versi 1: nomor `26000200-V1`, token verifikasi 32 byte acak,
   PDF final ber-QR (`{VerificationBaseUrl}/{token}`) dikunci dari pengeditan, disimpan di
   `lab-patient-results/2026/12/{guid}.pdf` di folder **privat** beserta SHA-256 dan ukurannya.
3. Petugas pemegang `LabExamination : Read` membuka ringkasan `GET …/lab-patient-results/by-order/{id}` → versi berlaku,
   daftar versi, gerbang, angka *Terkirim*, *Perlu kirim ulang*, riwayat kirim (nomor tersamar) dan persetujuan. **Token
   tidak pernah dikirim.**
4. Hari ini gerbang **tertutup**: *Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Klinik.* — keadaan yang benar
   sampai nota `LAB-OPEN-057` dijawab.
5. Bila Kepala Instalasi mengaktifkan PK (dan order tidak memuat pemeriksaan sensitif, atau sudah disetujui), pemegang
   `LabPatientResult : Print` memanggil `GET …/versions/1/file?purpose=print` (dibuka di tab, `inline`) atau
   `purpose=download` (`attachment`) → berkas arsip **apa adanya**, `Cache-Control: no-store`, tercatat di log audit.

**Jalur tidak normal.**

| Keadaan | Hasil |
| --- | --- |
| Pembangkitan PDF/penyimpanan gagal saat `complete` | `complete` tetap `200`; galat dicatat; ringkasan `DocumentNotReady`; pembacaan berikut menerbitkan |
| `VerificationBaseUrl` kosong | Tidak terbit (QR tanpa alamat tetap tidak boleh beredar, 34.10 no. 12); peringatan dicatat; terbit pada pembacaan pertama sesudah diisi |
| `FileStorage:PrivateRootPath` kosong, atau berada di dalam folder publik | Tidak terbit; tidak ada berkas tertulis di folder publik; `DocumentNotReady` |
| Commit gagal sesudah berkas ditulis | Berkas dihapus; nol baris |
| Dua permintaan menerbitkan bersamaan | Kunci unik tersaring `LabOrderId` menolak yang kalah; berkasnya dihapus; keduanya melaporkan versi ada |
| Order lama yang sudah *Selesai* sebelum fitur ini | Versi 1 terbit saat pertama dibuka; tanpa nomor cetak → `{OrderNumber}-V1` |
| Order Patologi Anatomi | Tidak pernah terbit; gerbang `DisciplineNotSupported` |
| Gerbang tertutup pada berkas | `409` dengan kode dan pesan **sama persis** dengan ringkasan |
| Versi lama yang sudah digantikan | `409` `VersionSuperseded` *Versi 1 sudah digantikan versi 2. Gunakan versi terbaru.* |
| `purpose` kosong/tidak dikenal | `422` *Pilih tujuan berkas: print atau download.* |
| Order/versi tidak ada | `404` (order diperiksa lebih dulu dari `purpose`) |
| Berkas arsip hilang dari disk | Galat server tercatat — tidak pernah PDF kosong |
| Tanpa `LabPatientResult : Print` | `403` (ringkasan tetap `200` bagi pemegang `LabExamination : Read`) |

**Gerbang — satu rumus, urutan 34.4** (`LabPatientDeliveryGate.Evaluate`, dipakai ringkasan dan berkas; daftar pantau
`BE-LAB-41` memakai pembaca potret yang sama):

| Urutan | Kode | Pesan |
| ---: | --- | --- |
| 1 | `DisciplineNotSupported` | *Penyerahan hasil Patologi Anatomi belum tersedia.* / *Disiplin order ini belum ditetapkan; hasil tidak dapat diserahkan.* |
| 2 | `OrderNotCompleted` | *Hasil baru dapat diserahkan sesudah seluruh pemeriksaan dirilis dan order berstatus Selesai.* |
| 3 | `DocumentNotReady` | *Dokumen hasil sedang disiapkan. Coba lagi beberapa saat.* |
| 4 | `DeliveryNotActivated` | *Penyerahan hasil ke pasien belum diaktifkan untuk {disiplin}.* |
| 5 | `SensitiveApprovalPending` / `SensitiveApprovalRejected` | *Menunggu persetujuan penyerahan hasil sensitif.* / *Penyerahan hasil sensitif ditolak: {alasan}.* |

Daftar sensitif dibaca **saat dinilai**, tidak dibekukan pada versi — pemeriksaan yang ditandai sensitif sesudah versi terbit
tetap menahan (fail-closed).

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`RadOrderImageService.cs` (`TryResolvePrivateRoot`), `LabOrderService.cs` (`CompleteAsync`, `MoveOrderStatusAsync`),
`LabReportOutputLogger.cs` (pola log cetak), `LabRescheduleSnapshotReader` (pola pembaca potret), `LabFilterMetadataFactory`
(label disiplin), `LabPatientDeliverySettingService.cs` (kunci `VerificationBaseUrl`, aktivasi terbaru), model dan
konfigurasi `LabPatientResultDocument`/`Version`/`Delivery`/`Approval`, `LabSensitiveProcedure`,
`LabPatientDeliveryActivation`, `LabPatientResultPermissionSeeder.cs`, `LoggerService.cs`, `PermissionRegistryDescriptor.cs`,
`AccessPermissionFilter.cs`, berkas `BE-LAB-105` (renderer, pembaca isi, service, controller).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPatientDeliveryGate.cs` | **Baru** — `LabPatientDeliveryGate.Evaluate` (lima kode, urutan 34.4, disiplin kosong fail-closed), `LabPatientDeliveryVerdict`, `LabPatientDeliverySnapshot`, `LabPatientDeliverySnapshotReader` (satu kueri untuk sekumpulan order: versi berlaku, aktivasi terbaru per disiplin, pemeriksaan sensitif tak-batal, keputusan persetujuan terbaru versi berlaku) |
| `…/Services/LabPatientResultFileStore.cs` | **Baru** — arsip privat: jalur relatif `lab-patient-results/{yyyy}/{MM}/{guid}.pdf`, `FileMode.CreateNew`, SHA-256, ukuran; menolak folder privat di dalam folder publik dan jalur yang keluar dari folder privat; `Delete` tanpa melempar |
| `…/Services/LabPatientResultDocumentService.cs` | **Diperluas** — `TryIssueFirstVersionAsync`, `EnsureIssuedAsync` (idempoten, bentrok bersamaan diterima, berkas dihapus bila commit gagal, nol pelaku), `GetSummaryAsync`, `GetVersionFileAsync`, `MaskPhone`; `EnsureDisciplineSupported` *Preview* kini memakai gerbang yang sama |
| `…/Controllers/LabPatientResultController.cs` | **Diperluas** — `GET by-order/{labOrderId:guid}` (`LabExamination : Read`), `GET by-order/{labOrderId:guid}/versions/{versionNumber:int}/file?purpose=` (`LabPatientResult : Print`); `422` untuk `purpose`; `Content-Disposition` `inline`/`attachment` |
| `…/DTOs/LabPatientResultDtos.cs` | **Diperluas** — `LabPatientResultSummaryResponse`, `LabPatientResultVersionResponse`, `LabPatientDeliveryGateResponse`, `LabPatientResultDeliveryResponse`, `LabPatientResultApprovalResponse` (bentuk `r51` 46.2) |
| `…/Services/LabOrderService.cs` | **Diperbarui (aditif)** — `CompleteAsync` memanggil `TryIssueFirstVersionAsync` **sesudah** commit; respons tidak berubah; konstruktor menerima `LabPatientResultDocumentService` |
| `Program.cs` | DI `LabPatientResultFileStore` (scoped) |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint baru `r51` 46.2 (ringkasan, berkas versi), bentuk sesuai kontrak. `PUT complete` tidak berubah. Ringkasan adalah `GET` yang **dapat menulis** (terbit versi 1) — disengaja dan tertulis di kontrak |
| Database | **Nol** skema. Menulis `LabPatientResultDocument` + `LabPatientResultVersion` (satu `SaveChanges`). Idempoten bergantung pada index unik tersaring `BE-LAB-104` (`LabOrderId`; `(DocumentId, VersionNumber)`; `VerificationToken`) |
| Keamanan/Auth | Berkas versi: `[Authorize]` + `LabPatientResult : Print` — aksi `Print` **lahir** di registry (`AccessType` Read); seeder `BE-LAB-104` kini memberikannya kepada pemegang `LabOrder : Hold`. Ringkasan: `LabExamination : Read`. Arsip hanya di `FileStorage:PrivateRootPath`, ditolak bila di dalam `wwwroot`/folder unggahan publik; jalur relatif tanpa nama pasien. Respons berkas `no-store` + `nosniff`. Token tidak pernah di respons maupun log. Log cetak/unduh: nomor order, versi, tujuan, pelaku — tanpa nama pasien, No. RM, nomor telepon, token |

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Patient Result

Base URL: `api/v1/health-services/laboratory-management/lab-patient-results`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/by-order/{labOrderId:guid}` | Ringkasan dokumen hasil pasien: versi, gerbang, angka terkirim, *Perlu kirim ulang*, riwayat kirim dan persetujuan. Menerbitkan versi 1 bila order *Selesai* dan belum ada | `LabExamination : Read` |
| `GET` | `/by-order/{labOrderId:guid}/preview` | (`BE-LAB-105`) PDF *Preview* bertanda air | `LabExamination : Read` |
| `GET` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/file?purpose=print\|download` | PDF versi dari arsip — tanpa sandi, dikunci dari pengeditan | `LabPatientResult : Print` |

Ringkasan `200` selalu bagi order yang ada (gerbang tertutup dinyatakan di `gate`); `404` order tidak ada.
Berkas `200 application/pdf`, `Content-Disposition: inline; filename=26000302-V1.pdf` (`print`) atau `attachment; …`
(`download`), `Cache-Control: no-store`; `404` order/versi; `409` ber-`errors.code` (lima kode gerbang, `VersionSuperseded`);
`422` `purpose`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -p:RunAnalyzers=False` (server lokal BE/FE mati, nol proses `dotnet` lain) | Berhasil, 4 m 27 d | `PASS` | *0 Error(s)*; 615 warning = baseline |
| Harness `T-S17-01` terbit versi 1 (23 kasus) | `complete` → satu dokumen + versi 1 `26000200-V1`, `Current`; token 43 karakter base64url; jalur relatif tanpa nama pasien; SHA-256 + ukuran cocok dengan berkas; arsip = final (QR 1 gambar, tanpa tanda air, `/P -1340`); nol pelaku; log terbit sekali tanpa token; dua ringkasan → tetap 1/1 dan satu berkas. PDF gagal → `complete` tetap berhasil, nol dokumen, galat dicatat, `DocumentNotReady`, pulih → terbit. Folder privat di dalam folder publik → tidak terbit, nol berkas publik. Commit gagal → berkas dihapus, nol baris. **Bentrok bersamaan** (pesaing menerbitkan tepat sebelum simpan) → tetap 1/1, berkas pihak kalah dihapus. Order lama → versi 1 saat dibuka, nomor cadangan `{OrderNumber}-V1`. `VerificationBaseUrl` kosong → nol versi + peringatan, terbit sesudah diisi (garis miring akhir dibuang). PA → tidak pernah terbit | `PASS` | 23/23 |
| Harness `T-S17-02` ringkasan (12 kasus) | Disiplin, versi berlaku, daftar versi; `DeliveryNotActivated`, angka 0; JSON tanpa token, tanpa ruas `Token`/`StoragePath`; `404`; gerbang tertutup `200`; `sentCount` = jumlah *Terkirim*; riwayat terbaru di atas, nomor tersamar `6281****7890`, nama pencatat; versi 2 **buatan harness** → *Perlu kirim ulang*, angka tidak berkurang; *Terkirim* atas versi 2 → penanda hilang; riwayat persetujuan (keputusan, alasan, nama) | `PASS` | 12/12 |
| Harness `T-S17-04` gerbang (13 kasus) | Untuk **kelima** kode (PA, disiplin kosong, belum *Selesai*, versi belum terbit, PK nonaktif, Mikrobiologi nonaktif, sensitif menunggu, sensitif ditolak, dinonaktifkan lagi sesudah terbuka): ringkasan dan `409` berkas memberi **kode dan pesan sama**. PK aktif tanpa sensitif → terbuka; sensitif ditambah **sesudah** terbit → menahan; Disetujui → terbuka; menonaktifkan tidak mengubah versi/arsip | `PASS` | 13/13 |
| Harness `T-S17-05` cetak/unduh (13 kasus) | `print` → `200`, isi = berkas arsip byte demi byte; terbuka tanpa sandi, `/P -1340`; `inline`, `26000302-V1.pdf`, `no-store`; `download` → `attachment`; log 2× *dicetak* + 1× *diunduh* tanpa nama pasien/No. RM/token/nomor; `purpose` kosong/tak dikenal `422`; versi tidak ada `404`; order tidak ada `404` lebih dulu dari `purpose`; versi digantikan `409 VersionSuperseded`; berkas arsip hilang → galat tercatat, bukan PDF kosong; **filter izin sungguhan**: pembaca tanpa `Print` → ringkasan `200`, berkas `403`; Analis (Print dari seeder) lolos | `PASS` | 13/13 |
| Harness atribut, registry, seeder (7 kasus) | Tiga endpoint `GET` dengan template dan izin kontrak; `PermissionRegistryValidator` lulus; resource `LabPatientResult` lahir dengan **hanya** `Print` (`Send`/`Approve` menunggu `BE-LAB-41`/`107`); nama tampilan *Lab Patient Result*; seeder `BE-LAB-104` memberi `Print` kepada pemegang `Hold` | `PASS` | 7/7 — total **68/68** |
| **Kontrol negatif M1** — gerbang melewatkan syarat aktivasi (`if (false && !snapshot.DisciplineActivated)`) | **Tertangkap** — 64 lulus, 4 gagal: ringkasan PK nonaktif tidak lagi `DeliveryNotActivated`; berkas PK/Mikrobiologi nonaktif dan PK yang dinonaktifkan lagi menjawab `200` | `PASS` (mutan mati) | Build 4 m 46 d, *0 Error(s)* |
| **Kontrol negatif M2** — berkas versi melewati gerbang urutan 4–5 (`if (false && !verdict.CanDeliver)`) | **Tertangkap** — 63 lulus, 5 gagal: ringkasan tetap menutup, tetapi berkas `200` untuk disiplin nonaktif, sensitif menunggu, dan sensitif ditolak — ketidaksamaan ringkasan ↔ berkas terdeteksi | `PASS` (mutan mati) | Build 2 m 0 d, *0 Error(s)* |
| Pemulihan sesudah mutan | Berkas dipulihkan dari cadangan dengan `writeFileSync` (mtime baru); SHA-256 kedua berkas **sama** dengan sebelum mutasi; build ulang + harness | `PASS` | Build 2 m 12 d, **68/68** |
| HTTP devYoga | Tidak dijalankan — tabel `AGG-LAB-04` belum ada di devYoga (migration `BE-LAB-104` menunggu instruksi pemilik, `MVP-17e` no. 1) | `NOT RUN` | Bagian 7 |

Harness: proyek konsol di scratchpad sesi (`be106h`), SQLite in-memory, FK nonaktif, PdfPig untuk teks/gambar/izin PDF,
arsip ke folder scratchpad. Index unik tersaring yang dicabut harness ditegakkan ulang secara manual
(`UX_Uji_DokumenPerOrder`) supaya uji bentrok bermakna. Basis data bersama tidak disentuh.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-366`: order PK/Mikrobiologi dirilis seluruhnya menerbitkan tepat satu versi 1 *berlaku*; tidak ada endpoint yang menerbitkan versi 2; *Perlu kirim ulang* tidak tampil tanpa koreksi | Terpenuhi (harness) | `T-S17-01`; nol jalur kode yang membuat versi ≥ 2 |
| `AC-357` (sisi gerbang): aksi penyerahan ditolak beralasan, API langsung ditolak tanpa tulis | Terpenuhi (harness) | `T-S17-04`; `409` sebelum log/baca berkas |
| `AC-365`: PA → nonaktif beralasan; tidak ada PDF final PA | Terpenuhi (harness) | Order PA *Selesai* nol dokumen; `DisciplineNotSupported` |
| `AC-368` (sisi terbit): QR berisi token acak tanpa nomor cetak/No. RM/ID order; dua versi bertoken berbeda | **Sebagian** | Token 32 byte acak (`RandomNumberGenerator`), index unik token; dua versi nyata menunggu `S6` (versi 2 harness bertoken buatan) |
| `AC-370` (sisi gerbang): disiplin belum aktif → cetak/unduh ditolak beralasan, tanpa tulis; *Preview* tetap terbuka | Terpenuhi (harness) | `T-S17-04` urutan 4; *Preview* tidak melewati gerbang (`BE-LAB-105`) |
| `T-S17-01`, `02`, `04`, `05` lulus | Terpenuhi (harness) | 68/68. Bagian *daftar pantau* pada `T-S17-04` milik `BE-LAB-41` (proyeksi 46.4) — pembacanya sudah tersedia |
| Kontrol negatif: mutan yang melewatkan syarat aktivasi tertangkap | Terpenuhi | M1 (4 gagal) dan M2 (5 gagal) — bagian 5 |
| Laporan ini | Terpenuhi | — |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | (1) **Ringkasan adalah `GET` yang dapat menulis** (terbit versi 1) — sesuai kontrak; jangan di-*cache* perantara. (2) Sebelum rilis, `FileStorage:PrivateRootPath` server **wajib** menunjuk folder di luar folder publik (`MVP-17e` no. 4); tanpanya setiap order menjawab `DocumentNotReady`. (3) `LabPatientResult:VerificationBaseUrl` tetap kosong di `appsettings.json` — selama kosong **tidak ada dokumen yang terbit** (disengaja, 34.10 no. 12) |
| Masalah yang diketahui | (1) Konstruktor `LabOrderService` bertambah satu parameter — harness/uji lain yang membangun layanan ini secara manual perlu menyuplai `LabPatientResultDocumentService`. (2) Kontrak 46.3 menulis `AnatomicPathology`; nama enum `AnatomicalPathology` (dicatat sejak `BE-LAB-104`). (3) `destinationMasked` nomor pasien kini selalu `null` sampai `LabWhatsAppNumberNormalizer` (`BE-LAB-41`) ada — tidak ditebak |
| Penyegaran kontrak untuk pass blueprint | Kontrak terkunci hash, **tidak disunting**: baris ringkasan, *Preview*, dan berkas versi di `api-contract.md` 46.2 masih berstatus *Rencana (belum tersedia)* — kini **tersedia** (ringkasan dan berkas versi `BE-LAB-106`, *Preview* `BE-LAB-105`) |
| Risiko tersisa | Sedang: perilaku bentrok bersamaan dibuktikan di SQLite dengan kunci manual; index PostgreSQL yang sesungguhnya (`BE-LAB-104`) belum diuji dengan dua permintaan nyata. Rendah: berkas yatim bila proses mati di antara tulis berkas dan commit (tidak pernah dilayani — tanpa baris versi) |
| Perubahan sampingan | Nol |
| Interupsi | Sesi pertama terhenti batas pemakaian sesudah harness ditulis; dilanjutkan 2026-12-01. Dua perbaikan harness (bukan kode produk): nama variabel bentrok, `UserCode` data uji ganda |
| Status Git | Baru: `LabPatientDeliveryGate.cs`, `LabPatientResultFileStore.cs`, laporan ini. Diubah (di atas berkas `BE-LAB-105` yang belum di-commit): `LabPatientResultDocumentService.cs`, `LabPatientResultController.cs`, `LabPatientResultDtos.cs`, `LabOrderService.cs`, `Program.cs`, `roadmap/backend-roadmap.md`, `roadmap/traceability.md`. Tanpa commit |
| Langkah berikutnya | `BE-LAB-41` — persiapan dan salinan WhatsApp, catat kirim, angka daftar pantau — memakai `LabPatientDeliverySnapshotReader`/`Gate` dan ringkasan ini. Migration `BE-LAB-104` ke devYoga dan `PrivateRootPath` server menunggu instruksi pemilik (`MVP-17e` no. 1, 4) |
