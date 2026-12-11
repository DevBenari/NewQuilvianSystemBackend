# Kontrak & Pelaksanaan — Matriks Perubahan Status

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-STATE` · `last_changed_in: 1.0` · status **`approved`** |
| Pemilik | Pengguna sesi · `approved_by` pengguna sesi · `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `PBJ-DEC-111`, `116`, `119`..`122`, `126`, `130`; `02-backend-architecture.md` (approved) |
| Kompatibilitas | Kosakata status baru; tidak mengubah status paket (`ORDERED` tetap status akhir `pemilihan-penyedia`, `D-KP-01`) |

Status yang tidak tercantum sebagai asal pada sebuah aksi menolak aksi itu dengan 409 `PBJ-VAL-160`.

## 1. Kontrak (`PrcContract.Status`)

| Dari | Aksi | Ke | Pelaku | Syarat |
| --- | --- | --- | --- | --- |
| — | Buat | `DRAFT` | `ProcurementContract : Create` | Paket `ORDERED` tanpa kontrak hidup (`PBJ-DEC-111`, `122`) |
| `DRAFT`, `RETURNED` | Ubah | sama | `ProcurementContract : Update` | Versi data cocok |
| `DRAFT`, `RETURNED` | Ajukan | `PENDING_APPROVAL` | `ProcurementContract : Submit` | Data minimum lengkap (`PBJ-DEC-128`); jadwal dan termin cocok; `PBJ-KTR` aktif (selain itu 409 `PBJ-VAL-091`); nomor `KTR`/`SPK` saat pertama |
| `PENDING_APPROVAL` | Tarik | `DRAFT` | Pemohon instance | — |
| `PENDING_APPROVAL` | `Wfl` setuju | `ACTIVE` | Penyetuju | Pengaju ≠ penyetuju |
| `PENDING_APPROVAL` | `Wfl` kembalikan | `RETURNED` | Penyetuju | — |
| `PENDING_APPROVAL` | `Wfl` tolak | `REJECTED` (final) | Penyetuju | Paket tetap `ORDERED` tanpa kontrak hidup; kontrak baru boleh dibuat (`PBJ-DEC-130`) |
| `ACTIVE` | Selesaikan, tanpa NCR kritis terbuka | `COMPLETED` (final) | `ProcurementContract : Complete` | Seluruh kuantitas/tahap ber-BAST; tidak ada addendum berjalan; alasan (`PBJ-DEC-121`) |
| `ACTIVE` | Selesaikan, ada NCR kritis terbuka | `COMPLETION_PENDING_APPROVAL` | `ProcurementContract : Complete` | Sama, ditambah persetujuan pengecualian `PBJ-KTR-SELESAI` (`PBJ-DEC-120`) |
| `COMPLETION_PENDING_APPROVAL` | `Wfl` setuju | `COMPLETED` | Penyetuju | — |
| `COMPLETION_PENDING_APPROVAL` | `Wfl` tolak / kembalikan / tarik | `ACTIVE` | Penyetuju / pemohon | — |
| `ACTIVE` | Putuskan | `TERMINATION_PENDING_APPROVAL` | `ProcurementContract : Terminate` | Alasan; tidak ada addendum berjalan; `PBJ-KTR-PUTUS` aktif (`PBJ-DEC-126`) |
| `TERMINATION_PENDING_APPROVAL` | `Wfl` setuju | `TERMINATED` (final) | Penyetuju | Komitmen = nilai ber-BAST; termin belum terpenuhi → `NOT_APPLICABLE` |
| `TERMINATION_PENDING_APPROVAL` | `Wfl` tolak / kembalikan / tarik | `ACTIVE` | Penyetuju / pemohon | — |

`COMPLETED`, `TERMINATED`, dan `REJECTED` tidak dapat dibuka ulang (`PBJ-DEC-121`, `126`).

**Contoh:** KTR-000003 `ACTIVE`, 15/15 kursi roda ber-BAST, satu NCR kritis (2 unit retur) masih terbuka → "Selesaikan" membuat
`COMPLETION_PENDING_APPROVAL`; bila NCR itu ditutup dulu, "Selesaikan" langsung `COMPLETED`.

## 2. Addendum (`PrcContractAddendum.Status`)

| Dari | Aksi | Ke | Pelaku | Syarat |
| --- | --- | --- | --- | --- |
| — | Buat | `DRAFT` | `ProcurementContractAddendum : Create` | Kontrak `ACTIVE`; tidak ada addendum berjalan (disetujui `PBJ-DEC-137`) |
| `DRAFT`, `RETURNED` | Ubah | sama | `ProcurementContractAddendum : Update` | — |
| `DRAFT`, `RETURNED` | Ajukan | `PENDING_APPROVAL` | `ProcurementContractAddendum : Submit` | Sekurang-kurangnya satu jenis perubahan; termin usulan Σ = nilai usulan; kuantitas baru ≥ ber-BAST; `IsOverBudget` dihitung (`PBJ-DEC-116`); nomor `ADD` saat pertama |
| `PENDING_APPROVAL` | Tarik | `DRAFT` | Pemohon instance | — |
| `PENDING_APPROVAL` | `Wfl` setuju | `APPROVED` (final) | Penyetuju | Diterapkan ke kontrak dan komitmen; bila garis pagu tidak ada, status tetap `PENDING_APPROVAL` dengan galat sinkron (pola `PBJ-DEC-094`) |
| `PENDING_APPROVAL` | `Wfl` kembalikan | `RETURNED` | Penyetuju | — |
| `PENDING_APPROVAL` | `Wfl` tolak | `REJECTED` (final) | Penyetuju | Kontrak tidak berubah |

Selama addendum berjalan, kontrak tetap `ACTIVE`: pemeriksaan dan BAST boleh dicatat; penyelesaian dan pemutusan ditolak 409
`PBJ-VAL-168`.

## 3. Termin (`PrcContractTerm.Status`)

| Dari | Pemicu | Ke |
| --- | --- | --- |
| `PLANNED` | Jumlah BAST berlaku ≥ `ConditionBastCount` (`BAST_COUNT`), atau tanggal tercapai (`DATE`) | `CONDITION_MET` |
| `CONDITION_MET` | BAST dibatalkan sehingga jumlah BAST berlaku < syarat | `PLANNED` |
| `PLANNED` | Kontrak `TERMINATED` | `NOT_APPLICABLE` (final) |
| `PLANNED`, `CONDITION_MET` | Addendum disetujui | Diganti himpunan termin usulan |

## 4. Pemeriksaan, BAST, NCR, kendala

| Objek | Dari | Aksi | Ke | Syarat |
| --- | --- | --- | --- | --- |
| Pemeriksaan + BAST | — | Catat | `RECORDED` | Kontrak `ACTIVE`; pemeriksa ≠ pencatat kontrak (`PBJ-DEC-122`); BAST hanya bila ada yang diterima (`D-KP-03`) |
| Pemeriksaan + BAST | `RECORDED` | Batalkan | `CANCELLED` (final) | Alasan; kontrak `ACTIVE`; NCR dari pemeriksaan ini sudah `CLOSED` (`D-KP-05`) |
| NCR | — | Catat | `OPEN` | Pemeriksaan `RECORDED` |
| NCR | `OPEN` | Tutup | `CLOSED` (final) | Catatan tindak lanjut (`PBJ-DEC-120`) |
| Kendala | — | Catat | `OPEN` | Kontrak `ACTIVE` |
| Kendala | `OPEN` | Selesaikan | `RESOLVED` | Tindak lanjut terisi |

## 5. Pengaruh ke modul lain

| Kejadian | Pengaruh | Lewat |
| --- | --- | --- |
| Kontrak `ACTIVE` | Tidak ada (komitmen sudah senilai penetapan) | — |
| Addendum `APPROVED` dengan perubahan nilai | Komitmen penetapan per unit = nilai barang baru (`PBJ-DEC-117`) | `ProcurementAwardService.ReallocateCommitmentAsync` |
| Kontrak `TERMINATED` | Komitmen penetapan per unit = nilai ber-BAST (`PBJ-DEC-126`); baris PR **tidak** kembali (`PBJ-DEC-127`) | Sama |
| Kontrak `COMPLETED`/`TERMINATED` | Data keterlambatan dan NCR tersedia untuk evaluasi vendor per kontrak (`PBJ-DEC-044`) | Baca oleh `manajemen-vendor` (`S-V7`) |
