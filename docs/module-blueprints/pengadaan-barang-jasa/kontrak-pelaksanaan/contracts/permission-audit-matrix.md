# Kontrak & Pelaksanaan — Matriks Hak Akses dan Audit

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-PERM` · `last_changed_in: 1.3` · status 1.3 **`approved`** (`PBJ-DEC-153`, Pengguna sesi, 2026-12-17). Isi sampai 1.2 **`approved`** (`PBJ-DEC-150`, Pengguna sesi, 2026-12-14). Versi 1.1 `approved` (`PBJ-DEC-148`, Pengguna sesi, 2026-12-11) |
| Pemilik | Pengguna sesi · keamanan: **belum ditetapkan** (sama dengan sub-modul lain). Versi 1.0: `approved_by` pengguna sesi, `approved_at` 2026-12-03 (`PBJ-DEC-140`). Versi 1.1: `approved_by` pengguna sesi, `approved_at` 2026-12-11 (`PBJ-DEC-148`). Versi 1.2: `approved_by` pengguna sesi, `approved_at` 2026-12-14 (`PBJ-DEC-150`). Versi 1.3: `approved_by` pengguna sesi, `approved_at` 2026-12-17 (`PBJ-DEC-153`) |
| Masukan | **1.3:** versi 1.2; `PBJ-DEC-152`, `PBJ-ASM-010`; `PBJ-PP-API` 1.7 §Common / Attachment; `PBJ-PP-VAL` 1.4 bagian 3.1 baris `kontrak-pelaksanaan`; `02-backend-architecture.md` `perencanaan-permintaan` amandemen 14 Desember 2026 (tabel sebab, catatan 3); laporan `BE-PBJ-019` (`perencanaan-permintaan`, 17 Desember 2026) dan source `ProcurementContractAccessProvider` sesudahnya. **1.2:** versi 1.1; laporan `BE-PBJ-017` (`perencanaan-permintaan`, D-2); `PBJ-DEC-149`. **1.1:** versi 1.0; `PBJ-DEC-142`, `143`, `144`; laporan `BE-PBJ-KP-005` (D-1..D-6) dan `BE-PBJ-KP-008` (D-15); source `ProcurementContractAccessProvider` dan `ProcurementContractAttachmentCategoryPolicy` di `a0aa1f32`; `testing/readiness-report.md` (11 Desember 2026, syarat `K-6`). **1.0:** `PBJ-DEC-007`, `079`, `122`, `125`, `126`, `131`; `PBJ-KP-API` 1.0 |
| Kompatibilitas | Tidak ada resource, action, penanda data, atau bundel peran yang berubah. Versi 1.1 hanya menuliskan jendela unggah lampiran yang sudah ditegakkan server. Versi 1.2 hanya menyamakan satu baris "Akibat yang terlihat pengguna" di bagian 4.1 dengan jawaban server sesudah `BE-PBJ-017`, dan menunjuk letak panelnya di layar. Versi 1.3 hanya merinci tabel "Akibat yang terlihat pengguna" di bagian 4.1 menurut sebab penolakan sesudah `BE-PBJ-019`; jendela unggah dan siapa yang mendapat hak ubah tidak berubah |

## Riwayat versi

| Versi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| 1.0 | 3 Desember 2026 | `approved` (`PBJ-DEC-140`) | Matriks awal: resource, action, bundel peran, kewenangan di luar mesin izin, audit, kolom sensitif |
| 1.3 | 17 Desember 2026 | `approved` (`PBJ-DEC-153`, 17 Desember 2026) | Bagian 4.1 "Akibat yang terlihat pengguna": satu baris 409 dipecah menurut sebab — 403 `PBJ-VAL-084` bagi pembaca tanpa hak ubah di dalam jendela; 409 `PBJ-VAL-083` dengan pesan per jenis untuk dokumen yang menunggu persetujuan atau tidak menerima lampiran; pesan final untuk dokumen yang sudah diputuskan; urutan dua sebab (`PBJ-ASM-010`). Contoh di bawah tabel ditambah satu kalimat. Bagian lain tidak berubah |
| 1.2 | 11 Desember 2026 | `approved` (`PBJ-DEC-150`, 14 Desember 2026) | Bagian 4.1: unggah ke pemeriksaan `CANCELLED` kini 409 `PBJ-VAL-083` (`BE-PBJ-017` ✅); kalimat penutup menunjuk letak panel di layar (`03-frontend-architecture.md` bagian 4.4, `PBJ-DEC-149`). Bagian lain tidak berubah |
| 1.1 | 11 Desember 2026 | `approved` (`PBJ-DEC-148`) | Bagian 4.1 baru: jendela unggah dan kategori lampiran per jenis dokumen (`PBJ-DEC-142`, `143`; `BE-PBJ-KP-005` D-1..D-6). Baris "Nilai tertutup" di bagian 4 menyebut kategori bawaan addendum. Bagian 1, 2, 3, 5, dan 6 tidak berubah |

## 1. Cara kerja hak akses

Setiap endpoint memakai `[AccessAction]` (muncul di Pengaturan → Manajemen Role → Akses Role) dan `[AccessPermission]`
(ditegakkan saat request). Admin mencentang izin per unit × jabatan. Kode tidak memakai nama peran, unit, atau jabatan. Modul akses:
`CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`.

## 2. Daftar resource dan action

| Resource | Action | Penanda data (`AccessExplicitPermission`) |
| --- | --- | --- |
| `ProcurementContract` | `Read`, `Create`, `Update`, `Submit`, `Monitor`, `Complete`, `Terminate` | `ReadAllUnits`, `ReadPrice` |
| `ProcurementContractAddendum` | `Read`, `Create`, `Update`, `Submit` | — |
| `ProcurementInspection` | `Read`, `Create`, `Cancel` | — |
| `ProcurementNonConformance` | `Read`, `Create`, `Close` | — |
| `ProcurementContractTypeRule` | `Read`, `Create`, `Update`, `Delete` | — |
| `ApprovalInbox` (sudah ada) | `Read`, `Approve`, `Reject`, `Return`, `RequestRevision` | — |
| `ProcurementAttachment` (sudah ada) | `Read`, `Upload` | — |

## 3. Peta peran ke izin — bundel peran (disetujui `PBJ-DEC-139`; diterapkan admin di Akses Role)

| Peran (diterapkan admin) | Izin |
| --- | --- |
| Tim Pengadaan | `ProcurementContract : Read, Create, Update, Submit, Monitor, ReadAllUnits, ReadPrice`; `ProcurementContractAddendum : Read, Create, Update, Submit`; `ProcurementInspection : Read`; `ProcurementNonConformance : Read`; `ProcurementAttachment : Read, Upload` |
| Manajer Pengadaan | Semua izin Tim Pengadaan + `ProcurementContract : Complete, Terminate`; `ProcurementContractTypeRule : Read, Create, Update, Delete` |
| Pemeriksa (teknisi, apoteker, petugas unit pemakai) | `ProcurementContract : Read`; `ProcurementInspection : Read, Create, Cancel`; `ProcurementNonConformance : Read, Create, Close`; `ProcurementAttachment : Read, Upload`. **Tanpa** `ReadPrice` |
| Penyetuju (sesuai matriks) | `ProcurementContract : Read, ReadAllUnits, ReadPrice`; `ProcurementContractAddendum : Read`; `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision` |
| Keuangan | `ProcurementContract : Read, ReadAllUnits, ReadPrice` (termin) |
| Unit Peminta | `ProcurementContract : Read` (cakupan unitnya, tanpa nilai) |

## 4. Kewenangan yang tidak dapat dijaga mesin izin

| Penjaga aturan bisnis | Letak | Yang tidak dijaganya | Risiko |
| --- | --- | --- | --- |
| Pemeriksa ≠ pencatat kontrak (`PBJ-DEC-122`) | `ProcurementInspectionService` (403 `PBJ-VAL-171`) | Dua orang yang bersekongkol | Ditangani riwayat dan evaluasi vendor |
| Pengaju ≠ penyetuju (`PBJ-DEC-007`) | `Wfl` `AllowSelfApproval = false` | — | — |
| Nilai tertutup (`PBJ-DEC-131`) | Penyaring DTO + kategori lampiran tertutup harga (`KONTRAK`, `JAMINAN`, `ADDENDUM`) | Berkas kontrak yang diunggah dengan kategori salah | Kategori dipilih dari daftar tetap; kategori kosong menjadi `KONTRAK` untuk `PBJ_CONTRACT` dan `ADDENDUM` untuk `PBJ_CONTRACT_ADDENDUM` (`BE-PBJ-KP-005` D-4), sehingga berkas bernilai yang lupa diberi kategori tetap tertutup |
| Cakupan unit | `PrcContractUnit` + `ProcurementDataScopeService` (404) | Pengguna yang diberi `ReadAllUnits` oleh admin | Admin mengikuti bundel |
| Pemutusan dan pengecualian NCR kritis | `Wfl` `PBJ-KTR-PUTUS`, `PBJ-KTR-SELESAI` | — | Matriks wajib diisi (`PBJ-OQ-019`) |

### 4.1 Jendela unggah lampiran (`PBJ-DEC-142`, `143`)

Mesin izin hanya menjawab "boleh mengunggah atau tidak" (`ProcurementAttachment : Upload`). Kapan sebuah dokumen kontrak masih
boleh ditambah berkas ditentukan `ProcurementContractAccessProvider` dari status dokumen dan izin resource-nya. Di luar jendela
itu lampiran tetap terbaca, tetapi unggah dan tarik ditolak. Membaca lampiran butuh `ProcurementAttachment : Read`, izin `Read`
resource dokumennya, dan dokumen berada dalam cakupan unit (bagian 4 baris "Cakupan unit"); bila salah satunya tidak terpenuhi,
daftar kosong dan unduhan 404.

| Jenis dokumen | Unggah dan tarik dibuka saat | Izin tambahan selain `ProcurementAttachment : Upload` | Kategori (bawaan bila kosong) | Sumber |
| --- | --- | --- | --- | --- |
| `PBJ_CONTRACT` (arsip kontrak) | Kontrak `DRAFT`, `RETURNED`, atau `ACTIVE`. Hanya baca saat menunggu persetujuan dan sesudah `COMPLETED`, `TERMINATED`, `REJECTED` | `ProcurementContract : Update` | `KONTRAK`, `JAMINAN`, `LAINNYA` (bawaan `KONTRAK`) | `PBJ-DEC-142`; `BE-PBJ-KP-005` D-1 |
| `PBJ_CONTRACT_ADDENDUM` | Addendum `DRAFT` atau `RETURNED` **dan** kontraknya `ACTIVE` | `ProcurementContractAddendum : Update` | `ADDENDUM`, `LAINNYA` (bawaan `ADDENDUM`) | `BE-PBJ-KP-005` D-3, D-4 |
| `PBJ_INSPECTION` (foto, BAST bertanda tangan) | Pemeriksaan `RECORDED` dan kontrak belum final (`COMPLETED`, `TERMINATED`, `REJECTED`) | `ProcurementInspection : Create` | `BAST`, `FOTO`, `LAINNYA` (tanpa bawaan, wajib memilih) | `PBJ-DEC-143`; `BE-PBJ-KP-005` D-2 |
| `PBJ_NCR` | NCR `OPEN` dan kontrak belum final | `ProcurementNonConformance : Create` | `FOTO`, `LAINNYA` (tanpa bawaan, wajib memilih) | `PBJ-DEC-143`; `BE-PBJ-KP-005` D-2 |
| `PBJ_BAST` | Tidak pernah; hanya riwayat yang terbaca. Berkas BAST bertanda tangan diunggah ke pemeriksaannya | Baca: `ProcurementInspection : Read` | Tanpa lampiran | `BE-PBJ-KP-005` D-5 |
| `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION` | Tidak pernah; hanya linimasa persetujuan yang terbaca. Nomor dokumennya = id kontrak | Baca: `ProcurementContract : Read` | Tanpa lampiran | `BE-PBJ-KP-005` D-5 |

Akibat yang terlihat pengguna:

| Keadaan | Jawaban server |
| --- | --- |
| Kategori kosong pada pemeriksaan atau NCR, atau kategori di luar daftar | 422 `PBJ-VAL-080`, pesan menyebut kategori yang boleh |
| Pengguna tanpa `ProcurementContract : ReadPrice` | Kategori `KONTRAK`, `JAMINAN`, `ADDENDUM` tidak muncul di daftar lampiran dan unduhannya 404 |
| Unggah, ganti versi, atau tarik oleh pembaca dokumen yang masih **di dalam** jendela (kolom kedua), tetapi tanpa izin tambahan pada kolom ketiga. Contoh: pemeriksa tanpa `ProcurementContract : Update` ke arsip SPK `DRAFT` atau `ACTIVE`; Tim Pengadaan tanpa `ProcurementInspection : Create` ke pemeriksaan `RECORDED`; tanpa `ProcurementNonConformance : Create` ke NCR `OPEN`; tanpa `ProcurementContractAddendum : Update` ke addendum `DRAFT` pada kontrak `ACTIVE` | 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen ini." (1.3; sejak `BE-PBJ-019` ✅, 17 Desember 2026, `PBJ-DEC-152` a) |
| Arsip kontrak saat kontrak `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, atau `TERMINATION_PENDING_APPROVAL` | 409 `PBJ-VAL-083` "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." (1.3) |
| Lampiran addendum saat addendum `PENDING_APPROVAL`, atau saat kontraknya menunggu persetujuan penyelesaian atau pemutusan | 409 `PBJ-VAL-083` "Lampiran addendum hanya dapat diubah saat addendum Draf atau Dikembalikan dan kontraknya Aktif." (1.3) |
| Unggah ke BAST | 409 `PBJ-VAL-083` "BAST tidak menerima lampiran. Unggah berkas BAST bertanda tangan ke pemeriksaannya." (1.3) |
| Unggah ke penyelesaian atau pemutusan | 409 `PBJ-VAL-083` "Dokumen ini tidak menerima lampiran." (1.3) |
| Dokumen yang sudah diputuskan: kontrak `COMPLETED`, `TERMINATED`, `REJECTED`; addendum `APPROVED` atau `REJECTED`; pemeriksaan `CANCELLED`; NCR `CLOSED`; atau addendum, pemeriksaan, dan NCR pada kontrak yang sudah final | 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah." Pemeriksaan `CANCELLED` termasuk di sini (catatan 3 tabel sebab `02-backend-architecture.md` `perencanaan-permintaan`) |
| Dua sebab sekaligus: dokumen di luar jendela **dan** pengguna juga tanpa izin tambahan | 409 `PBJ-VAL-083` dengan pesan keadaan dokumen, bukan 403. Keadaan dokumen diperiksa lebih dulu (`PBJ-ASM-010`) |
| Riwayat baris ini | Sampai 1.1 tercatat 409 tanpa `errors.code` (`BE-PBJ-KP-008` D-15, temuan F-1). Sejak `BE-PBJ-017` ✅ (1.2) 409 membawa `PBJ-VAL-083`. Sampai 1.2 semua sebab berbunyi "sudah final", termasuk bagi pengguna tanpa hak ubah pada dokumen draf (temuan F-2) |

Dokumen yang tidak ada atau di luar cakupan unit tetap 404 tanpa kode. Membaca dan mengunduh lampiran tidak berubah.

Contoh: Tim Pengadaan memegang `ProcurementContract : Update` dan `ProcurementAttachment : Upload`. Saat kontrak SPK-000004
masih `PENDING_APPROVAL`, tombol unggah arsip tertutup. Sesudah disetujui (`ACTIVE`), jaminan pelaksanaan yang baru datang
boleh diunggah dengan kategori `JAMINAN`. Sesudah kontrak `COMPLETED`, arsip hanya dapat dibaca. Pemeriksa yang tidak memegang
`ReadPrice` melihat arsip itu hanya bila kategorinya `LAINNYA`. Bila pemeriksa yang sama, yang hanya memegang
`ProcurementContract : Read`, mencoba mengunggah ke arsip SPK-000004 yang `ACTIVE`, server menjawab 403 `PBJ-VAL-084`. Bila
SPK itu sedang menunggu persetujuan, pemeriksa menerima 409 dengan pesan jendela arsip kontrak (1.3).

Letak panel lampiran di layar (1.2): arsip kontrak di tab Lampiran Detail Kontrak; addendum di Detail Addendum; pemeriksaan
dari baris pemeriksaan tab Pemeriksaan & BAST Detail Kontrak dan dari Detail BAST (`PBJ-DEC-149`); NCR di Detail NCR
(`03-frontend-architecture.md` bagian 4.1 dan 4.4). Layar hanya menyembunyikan tombol di luar jendela; server tetap yang
memutuskan.

## 5. Audit

| Kejadian | Kode aksi riwayat | Data tambahan |
| --- | --- | --- |
| Buat, ubah, ajukan, tarik kontrak | `CREATE`, `UPDATE`, `SUBMIT`, `WITHDRAW` | Ringkasan perubahan tahap dan termin (tanpa nilai) |
| Setuju, kembalikan, tolak (kontrak, addendum, pemutusan, pengecualian) | `APPROVE`, `RETURN`, `REJECT` | Instance `Wfl` |
| Geser jadwal | `RESCHEDULE` | Tahap, tanggal lama/baru, alasan |
| Catat progres, kendala | `PROGRESS`, `ISSUE` | — |
| Catat dan batalkan pemeriksaan/BAST | `INSPECT`, `CANCEL` | Nomor GR, kuantitas, alasan |
| Catat dan tutup NCR | `NCR_OPEN`, `NCR_CLOSE` | Tingkat, tindak lanjut |
| Selesai, putus | `COMPLETE`, `TERMINATE` | Alasan; nilai ber-BAST hanya di data, bukan di log |
| Galat penerapan komitmen | `APPLY_FAILED` | Garis pagu yang hilang |

## 6. Kolom sensitif dan masa simpan

| Kolom | Perlakuan |
| --- | --- |
| Nilai kontrak, harga satuan, nilai tahap, termin, nilai addendum | Tertutup tanpa `ReadPrice`; tidak masuk payload log |
| Nama penanda tangan, penerima BAST | Tampil bagi pembaca kontrak; bukan data pasien |
| Arsip kontrak | Tidak dihapus otomatis sampai retensi diputuskan (`PBJ-OQ-015`, `G-K16`) |
