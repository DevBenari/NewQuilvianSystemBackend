# Kontrak & Pelaksanaan — Matriks Hak Akses dan Audit

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-PERM` · `last_changed_in: 1.0` · status **`approved`** |
| Pemilik | Pengguna sesi · keamanan: **belum ditetapkan** (sama dengan sub-modul lain) · `approved_by` pengguna sesi · `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `PBJ-DEC-007`, `079`, `122`, `125`, `126`, `131`; `PBJ-KP-API` 1.0 |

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
| Nilai tertutup (`PBJ-DEC-131`) | Penyaring DTO + kategori lampiran tertutup harga | Berkas kontrak yang diunggah dengan kategori salah | Kategori dipilih dari daftar tetap; `KONTRAK` bawaan untuk `PBJ_CONTRACT` |
| Cakupan unit | `PrcContractUnit` + `ProcurementDataScopeService` (404) | Pengguna yang diberi `ReadAllUnits` oleh admin | Admin mengikuti bundel |
| Pemutusan dan pengecualian NCR kritis | `Wfl` `PBJ-KTR-PUTUS`, `PBJ-KTR-SELESAI` | — | Matriks wajib diisi (`PBJ-OQ-019`) |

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
